"""Purpose: keep what a lead's worktree holds outside Git, before the lead is archived and the folder is deleted.

Job: copies every ignored file that can matter (test output, borrowed or generated art that differs from the main
folder) to D:/AnimeArt/HeroGacha/work/retired-leads/<name>/ and checks each copy. Deletes and archives nothing.
If it fails: copy the worktree's Logs folder there by hand, and every file under Assets that `git status --ignored`
lists and the main folder does not hold.

    python -I .claude/scripts/retire.py <worktree folder> <name>
"""
import filecmp, os, shutil, subprocess, sys

OUT = 'D:/AnimeArt/HeroGacha/work/retired-leads'
# Made again by a program, or settings of one person.
SKIP = ('library', 'temp', 'obj', 'bin', 'usersettings', '.impeccable', '.claude', '__pycache__', 'graphify-out')


def git(tree, *args):
    return subprocess.run(['git', '-C', tree] + list(args), capture_output=True, text=True, encoding='utf-8', check=True).stdout


def main():
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    tree, name = os.path.abspath(sys.argv[1]), sys.argv[2]
    main_folder = os.path.dirname(git(tree, 'rev-parse', '--path-format=absolute', '--git-common-dir').strip())
    unsaved = git(tree, 'status', '--porcelain').strip()
    if unsaved:
        sys.exit('unsaved work, commit it first:\n' + unsaved)
    copied = size = same = bad = 0
    for line in git(tree, 'status', '--porcelain', '--ignored', '-z').split('\0'):
        if not line.startswith('!! '):
            continue
        top = os.path.join(tree, line[3:])
        files = [top] if os.path.isfile(top) else []
        for folder, dirs, names in os.walk(top):
            dirs[:] = [d for d in dirs if d.lower() not in SKIP]
            files += [os.path.join(folder, n) for n in names]
        for path in files:
            rel = os.path.relpath(path, tree)
            if any(part.lower() in SKIP for part in rel.split(os.sep)):
                continue
            other = os.path.join(main_folder, rel)
            if not rel.lower().startswith('logs') and os.path.isfile(other) and filecmp.cmp(path, other, shallow=False):
                same += 1
                continue
            target = os.path.join(OUT, name, rel)
            os.makedirs(os.path.dirname(target), exist_ok=True)
            shutil.copy2(path, target)
            copied, size = copied + 1, size + os.path.getsize(path)
            bad += not filecmp.cmp(path, target, shallow=False)
    print('%d files, %d MB copied to %s/%s; %d the main folder has too; %d differ after copy' % (copied, size >> 20, OUT, name, same, bad))
    print('branch %s at %s' % (git(tree, 'branch', '--show-current').strip(), git(tree, 'rev-parse', '--short', 'HEAD').strip()))
    sys.exit(1 if bad else 0)


main()
