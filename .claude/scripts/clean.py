"""Purpose: free the disk space that finished jobs leave behind.

Job: looks at test output, caches of idle worktrees, finished project copies and old session temp folders.
Without --delete it only reports. With --delete it removes exactly what the report lists, for good.
It never touches: tracked files, Assets, chat histories, D: or the Drive, release builds, downloaded models,
installed programs, a folder a running program names, a locked worktree, or anything changed recently.
If it fails: delete by hand the folders under Logs/ that are older than the running jobs, and the Library/
folders of worktrees nobody is working in (Unity builds them again).

    python -I .claude/scripts/clean.py                report only
    python -I .claude/scripts/clean.py --delete       remove what the report lists
    options: --test-hours 6  --cache-hours 6  --copy-hours 1  --scratch-hours 48
"""
import argparse, glob, os, shutil, stat, subprocess, sys, tempfile, time

HERE = os.path.dirname(os.path.abspath(__file__))


def git(folder, *args):
    out = subprocess.run(['git', '-C', folder] + list(args), capture_output=True, text=True, encoding='utf-8')
    return out.stdout if out.returncode == 0 else None


def norm(path):
    return os.path.normcase(os.path.abspath(path)).replace('\\', '/')


def is_link(entry):
    """A link or a Windows junction: it is never followed, or a delete could reach outside the folder."""
    return entry.is_symlink() or bool(getattr(entry.stat(follow_symlinks=False), 'st_file_attributes', 0) & 0x400)


def measure(path):
    """Bytes under path and the time of the newest change."""
    if os.path.isfile(path):
        s = os.stat(path)
        return s.st_size, s.st_mtime
    total, newest, todo = 0, os.stat(path).st_mtime, [path]
    while todo:
        try:
            with os.scandir(todo.pop()) as entries:
                for e in entries:
                    try:
                        if is_link(e):
                            continue
                        if e.is_dir(follow_symlinks=False):
                            todo.append(e.path)
                        else:
                            s = e.stat(follow_symlinks=False)
                            total, newest = total + s.st_size, max(newest, s.st_mtime)
                    except OSError:
                        pass
        except OSError:
            pass
    return total, newest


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


def remove(path):
    """Deletes a file or a folder without following links. Returns how many items could not be removed."""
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
        try:
            entries = list(os.scandir(folder))
        except OSError:
            return
        for e in entries:
            if is_link(e):
                one(os.rmdir if e.is_dir(follow_symlinks=False) or os.path.isdir(e.path) else os.remove, e.path)
            elif e.is_dir(follow_symlinks=False):
                walk(e.path)
            else:
                one(os.remove, e.path)
        one(os.rmdir, folder)

    if os.path.isdir(path):
        walk(path)
    else:
        one(os.remove, path)
    return failed


def main():
    p = argparse.ArgumentParser()
    p.add_argument('--delete', action='store_true')
    p.add_argument('--test-hours', type=float, default=6)
    p.add_argument('--cache-hours', type=float, default=6)
    p.add_argument('--copy-hours', type=float, default=1)
    p.add_argument('--scratch-hours', type=float, default=48)
    a = p.parse_args()

    common = git(HERE, 'rev-parse', '--path-format=absolute', '--git-common-dir')
    if not common:
        sys.exit('not inside the repository')
    root = os.path.dirname(common.strip())
    running = commands()
    own = norm(os.path.join(HERE, '..', '..'))
    now = time.time()
    plan = []       # (kind, path, bytes)

    def named(folder):
        return running is None or (norm(folder).lower() + '/') in running or (norm(folder).lower() + ' ') in running \
            or (norm(folder).lower() + '"') in running

    def consider(kind, path, hours):
        # A junction is not a link to os.path.islink, and walking into one would empty the folder it points to.
        if not os.path.lexists(path) or os.path.islink(path) or getattr(os.lstat(path), 'st_file_attributes', 0) & 0x400:
            return
        size, newest = measure(path)
        if size and now - newest > hours * 3600:
            plan.append((kind, path, size))

    trees = worktrees(root)
    for tree in [root] + [t for t, _ in trees]:
        logs = os.path.join(tree, 'Logs')
        if os.path.isdir(logs) and git(tree, 'ls-files', '--', 'Logs') == '':
            for name in os.listdir(logs):
                consider('test output', os.path.join(logs, name), a.test_hours)

    for tree, locked in trees:
        if locked or norm(tree) == own or named(tree):
            continue
        for name in ('Library', 'Temp', 'obj'):
            if git(tree, 'ls-files', '--', name) == '':
                consider('cache of an idle worktree', os.path.join(tree, name), a.cache_hours)

    for copy in glob.glob(glob.escape(root) + '-rl*'):
        if os.path.isdir(copy) and not os.path.exists(os.path.join(copy, '.git')) and not named(copy):
            consider('finished project copy', copy, a.copy_hours)

    scratch = os.path.join(tempfile.gettempdir(), 'claude', 's')
    if os.path.isdir(scratch) and running is not None:
        for name in os.listdir(scratch):
            folder = os.path.join(scratch, name)
            if os.path.isdir(folder) and not named(folder):
                consider('old session temp folder', folder, a.scratch_hours)

    if running is None:
        print('Running programs cannot be read: caches, copies and temp folders are left alone.')
    free = shutil.disk_usage(root).free
    for kind in sorted({k for k, _, _ in plan}):
        items = sorted((r for r in plan if r[0] == kind), key=lambda r: -r[2])
        print('%-28s %4d items %7.1f GB   largest: %s' % (kind, len(items), sum(r[2] for r in items) / 2**30, items[0][1]))
    total = sum(r[2] for r in plan) / 2**30
    if not a.delete:
        print('Report only: %.1f GB could be freed. Nothing was deleted.' % total)
        return
    failed = sum(remove(path) for _, path, _ in plan)
    print('Deleted %.1f GB listed; %d items were in use or protected and stay.' % (total, failed))
    print('Free on the project drive: %.1f GB before, %.1f GB now.' % (free / 2**30, shutil.disk_usage(root).free / 2**30))


if __name__ == '__main__':
    main()
