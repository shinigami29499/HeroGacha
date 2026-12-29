"""Purpose: run a heavy job (Unity, Blender, a render, a build) as soon as there is room, without watching for it by hand.

Job: waits for a free slot of the three and for enough free memory, takes the slot, runs the command, gives the slot
back also when the command fails. Ends with the command's exit code. Run it in the background.
If it fails: make the folder D:/AnimeArt/HeroGacha/work/heavy.lock (or -2, -3) by hand with who.txt in it, run the
command, remove the folder.

    python -I .claude/scripts/heavy.py "fight lead: films" [--need 5] -- bash Tools/film.sh ...
"""
import os, shutil, subprocess, sys, time

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from watch import memory

WORK = os.environ.get('HEAVY_DIR', 'D:/AnimeArt/HeroGacha/work')
SLOTS = [os.path.join(WORK, name) for name in ('heavy.lock', 'heavy-2.lock', 'heavy-3.lock')]


def main():
    args = sys.argv[1:]
    if '--' not in args or args.index('--') == 0:
        sys.exit(__doc__)
    cut = args.index('--')
    who, options, command = args[0], args[1:cut], args[cut + 1:]
    need = float(options[options.index('--need') + 1]) if '--need' in options else 5
    said, slot = 0, None
    while not slot:
        free = min(memory())
        if free >= need:
            for path in SLOTS:
                try:
                    os.mkdir(path)
                    slot = path
                    break
                except FileExistsError:
                    pass
        if not slot:
            if time.time() - said > 600:
                said = time.time()
                print('waiting: %.1f GB free, %g needed, slots taken: %d' % (free, need, sum(os.path.isdir(p) for p in SLOTS)), flush=True)
            time.sleep(20)
    try:
        with open(os.path.join(slot, 'who.txt'), 'w', encoding='utf-8') as f:
            f.write('%s, %s\n' % (who, time.strftime('%Y-%m-%d %H:%M:%S')))
        print('slot %s, started' % os.path.basename(slot), flush=True)
        # On Windows "bash" alone can be the one of WSL, which does not see the project.
        program = shutil.which(command[0]) or command[0]
        code = subprocess.run([program] + command[1:]).returncode
    finally:
        shutil.rmtree(slot, ignore_errors=True)
    sys.exit(code)


main()
