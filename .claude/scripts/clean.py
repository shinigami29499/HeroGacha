"""Purpose: free the disk space that finished jobs leave behind.

Job: looks at test output, caches of idle worktrees, finished project copies, old session temp folders, and leftovers
of headless browsers and loose <id>.tmp files in the temp folder of the PC.
Without --delete it only reports. With --delete it removes exactly what the report lists, for good.
It never touches: tracked files, Assets of a checkout, chat histories, D: or the Drive, release builds (a project copy
with one in Build stays whole), downloaded models, installed programs, hand-written files in the test output (scripts,
patches, .blend, .fbx, .keep), a folder a running program names or a Unity editor has open, a locked worktree,
temp folders of other projects, anything reached through a link or junction, or anything changed recently.
If it fails: delete by hand the folders under Logs/ that are older than the running jobs, and the Library/
folders of worktrees nobody is working in (Unity builds them again).

    python -I .claude/scripts/clean.py                report only
    python -I .claude/scripts/clean.py --delete       remove what the report lists
    options: --test-hours 6  --cache-hours 6  --copy-hours 6  --scratch-hours 48  --temp-hours 48

Only the names in LEFTOVER are taken from the temp folder: what else lies there may be somebody's work.
"""
import argparse, glob, os, re, shutil, stat, subprocess, sys, tempfile, time

HERE = os.path.dirname(os.path.abspath(__file__))
# Written by hand, so no run makes them again: they stay in the test output.
BY_HAND = ('.py', '.sh', '.ps1', '.patch', '.diff', '.blend', '.fbx', '.keep')
# What programs leave in the temp folder and make again: browser profiles and drag folders, and files named by a random id.
LEFTOVER = re.compile(r'^(playwright_chromiumdev_profile-|playwright-artifacts-|scoped_dir\d+_|chrome_drag\d+_)'
                      r'|^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}\.tmp(\.\w+)?$', re.I)


def git(folder, *args):
    out = subprocess.run(['git', '-C', folder] + list(args), capture_output=True, text=True, encoding='utf-8')
    return out.stdout if out.returncode == 0 else None


def norm(path):
    return os.path.normcase(os.path.abspath(path)).replace('\\', '/')


def is_link(entry):
    """A link or a Windows junction: it is never followed, or a delete could reach outside the folder."""
    return entry.is_symlink() or bool(getattr(entry.stat(follow_symlinks=False), 'st_file_attributes', 0) & 0x400)


def through_link(path):
    """True where the path or a folder above it is a link or a junction: deleting there would delete somewhere else."""
    path = os.path.abspath(path)
    while os.path.dirname(path) != path:
        try:
            info = os.lstat(path)
        except FileNotFoundError:   # gone or too long a path: leave it alone
            return True
        if stat.S_ISLNK(info.st_mode) or getattr(info, 'st_file_attributes', 0) & 0x400:
            return True
        path = os.path.dirname(path)
    return False


def touched(info):
    """The later of changed and made: a fresh copy keeps the old change times of its sources."""
    return max(info.st_mtime, getattr(info, 'st_birthtime', info.st_ctime))


def measure(path, keep=()):
    """Bytes under path that would go, and the time of the newest change. What cannot be read counts as just changed."""
    if os.path.isfile(path):
        s = os.stat(path)
        return 0 if path.lower().endswith(keep) else s.st_size, touched(s)
    total, newest, todo = 0, touched(os.stat(path)), [path]
    while todo:
        try:
            with os.scandir(todo.pop()) as entries:
                for e in entries:
                    try:
                        if is_link(e):
                            continue
                        s = e.stat(follow_symlinks=False)
                        newest = max(newest, touched(s))
                        if e.is_dir(follow_symlinks=False):
                            todo.append(e.path)
                        elif not e.name.lower().endswith(keep):
                            total += s.st_size
                    except OSError:
                        newest = time.time()
        except OSError:
            newest = time.time()
    return total, newest


def our_temp_folders(root):
    """Number of every temp folder that a chat of this project was given, with the time that chat last wrote.
    The folder of all temp folders is shared by every project on the PC, so only these are ours."""
    found = {}
    home = os.environ.get('CLAUDE_CONFIG_DIR') or os.path.join(os.path.expanduser('~'), '.claude')
    slug = re.sub('[^A-Za-z0-9]', '-', os.path.abspath(root))
    given = re.compile(rb'"scratchpadDirectory":"[^"]*?[\\\\/]+s[\\\\/]+(\d+)[\\\\/]+scratchpad')
    projects = os.path.join(glob.escape(home), 'projects')
    for project in glob.glob(os.path.join(projects, slug)) + glob.glob(os.path.join(projects, slug + '-*')):
        for folder, _, files in os.walk(project):
            for name in files:
                if not name.endswith('.jsonl'):
                    continue
                try:
                    path = os.path.join(folder, name)
                    wrote = os.stat(path).st_mtime
                    with open(path, 'rb') as f:
                        for line in f:
                            if b'"scratchpadDirectory"' in line:
                                for number in given.findall(line):
                                    number = number.decode()
                                    found[number] = max(found.get(number, 0), wrote)
                except OSError:
                    pass
    return found


def commands():
    """What the running programs were started with, or None where that cannot be read."""
    if os.name == 'nt':
        args = ['powershell', '-NoProfile', '-Command', 'Get-CimInstance Win32_Process | ForEach-Object { $_.CommandLine }']
    else:
        args = ['ps', '-A', '-o', 'command=']
    try:
        out = subprocess.run(args, capture_output=True, timeout=120)
    except (OSError, subprocess.TimeoutExpired):
        return None
    if out.returncode != 0:
        return None
    return out.stdout.decode('utf-8', 'replace').replace('\\', '/').lower()


def worktrees(root):
    """(path, locked) of every worktree under .claude/worktrees."""
    found, path, locked = [], None, False
    for line in (git(root, 'worktree', 'list', '--porcelain') or '').splitlines() + ['']:
        if line.startswith('worktree '):
            path = line[9:]
        elif line.startswith('locked'):
            locked = True
        elif not line:
            if path and '/.claude/worktrees/' in norm(path) + '/' and os.path.isdir(path):
                found.append((path, locked))
            path, locked = None, False
    return found


def remove(path, keep=()):
    """Deletes a file or a folder without following links, except files named in keep and the folders that hold them.
    Returns how many items could not be removed."""
    failed = 0

    def one(action, target):
        nonlocal failed
        try:
            action(target)
        except OSError:
            try:
                os.chmod(target, stat.S_IWRITE)
                action(target)
            except OSError:
                failed += 1

    def walk(folder):
        """Returns True where something stays on purpose."""
        try:
            entries = list(os.scandir(folder))
        except OSError:
            nonlocal failed
            failed += 1
            return True
        kept = False
        for e in entries:
            if is_link(e):
                one(os.rmdir if e.is_dir(follow_symlinks=False) or os.path.isdir(e.path) else os.remove, e.path)
            elif e.is_dir(follow_symlinks=False):
                kept = walk(e.path) or kept
            elif e.name.lower().endswith(keep):
                kept = True
            else:
                one(os.remove, e.path)
        if not kept:
            one(os.rmdir, folder)
        return kept

    if through_link(path):
        return 1
    if os.path.isdir(path):
        walk(path)
    elif not path.lower().endswith(keep):
        one(os.remove, path)
    return failed


def main():
    p = argparse.ArgumentParser()
    p.add_argument('--delete', action='store_true')
    p.add_argument('--test-hours', type=float, default=6)
    p.add_argument('--cache-hours', type=float, default=6)
    p.add_argument('--copy-hours', type=float, default=6)
    p.add_argument('--scratch-hours', type=float, default=48)
    p.add_argument('--temp-hours', type=float, default=48)
    a = p.parse_args()

    common = git(HERE, 'rev-parse', '--path-format=absolute', '--git-common-dir')
    if not common:
        sys.exit('not inside the repository')
    root = os.path.dirname(common.strip())
    running = commands()
    own = norm(os.path.join(HERE, '..', '..'))
    now = time.time()
    plan = []       # (kind, path, bytes, endings that stay)

    def named(folder):
        if running is None:
            return True
        full = norm(folder).lower()
        forms = [full, re.sub('^([a-z]):', r'/\1', full)]          # also as Git Bash writes it: /e/project
        return any(form + end in running + '\n' for form in forms for end in ('/', ' ', '"', "'", '\n', '\r'))

    def open_in_unity(folder):
        return os.path.exists(os.path.join(folder, 'Temp', 'UnityLockfile'))

    def consider(kind, path, hours, keep=()):
        if not os.path.exists(path) or through_link(path) or (running is not None and named(path)):
            return
        size, newest = measure(path, keep)
        if size and now - newest > hours * 3600:
            plan.append((kind, path, size, keep))

    trees = worktrees(root)
    for tree in [root] + [t for t, _ in trees]:
        logs = os.path.join(tree, 'Logs')
        if os.path.isdir(logs) and git(tree, 'ls-files', '--', 'Logs') == '':
            for name in os.listdir(logs):
                consider('test output', os.path.join(logs, name), a.test_hours, BY_HAND)

    for tree, locked in trees:
        if locked or norm(tree) == own or named(tree) or open_in_unity(tree):
            continue
        for name in ('Library', 'Temp', 'obj'):
            if git(tree, 'ls-files', '--', name) == '':
                consider('cache of an idle worktree', os.path.join(tree, name), a.cache_hours)

    for copy in glob.glob(glob.escape(root) + '-rl*'):
        if not os.path.isdir(copy) or os.path.exists(os.path.join(copy, '.git')) or named(copy) or open_in_unity(copy):
            continue
        built = [f for f in glob.glob(os.path.join(glob.escape(copy), 'Build*', '**', '*'), recursive=True)
                 if f.lower().endswith(('.apk', '.aab', '.zip', '.exe'))]
        if built:
            print('Left alone, it holds a build: %s (%s)' % (copy, os.path.basename(built[0])))
        else:
            consider('finished project copy', copy, a.copy_hours)

    scratch = os.path.join(tempfile.gettempdir(), 'claude', 's')
    if os.path.isdir(scratch) and running is not None:
        ours = our_temp_folders(root)
        for name in os.listdir(scratch):
            folder = os.path.join(scratch, name)
            if os.path.isdir(folder) and name in ours and now - ours[name] > a.scratch_hours * 3600:
                consider('old session temp folder', folder, a.scratch_hours)

    if running is not None:
        for name in os.listdir(tempfile.gettempdir()):
            if LEFTOVER.match(name):
                consider('old temporary leftovers', os.path.join(tempfile.gettempdir(), name), a.temp_hours)

    if running is None:
        print('Running programs cannot be read: only test output is looked at.')
    free = shutil.disk_usage(root).free
    for kind in sorted({r[0] for r in plan}):
        items = sorted((r for r in plan if r[0] == kind), key=lambda r: -r[2])
        print('%-28s %4d items %7.1f GB   largest: %s' % (kind, len(items), sum(r[2] for r in items) / 2**30, items[0][1]))
    total = sum(r[2] for r in plan) / 2**30
    if not a.delete:
        print('Report only: %.1f GB could be freed. Nothing was deleted.' % total)
        return
    failed = sum(remove(path, keep) for _, path, _, keep in plan)
    print('Deleted %.1f GB listed; %d items were in use or protected and stay.' % (total, failed))
    print('Free on the project drive: %.1f GB before, %.1f GB now.' % (free / 2**30, shutil.disk_usage(root).free / 2**30))


if __name__ == '__main__':
    main()
