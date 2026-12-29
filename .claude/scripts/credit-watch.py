"""Waits until the credit left gets down to a floor, then ends. No model runs while it waits, so it costs nothing.

    python -I .claude/scripts/credit-watch.py <floor in percent> [--once]

Run it in the background: its end wakes the session. "Left" is 100 minus the fuller of the 5-hour and the
weekly limit, as Orca reports them. Only those numbers are read and printed: the same answer holds account names.
"""
import json, os, shutil, subprocess, sys, time

floor = float(sys.argv[1])
once = '--once' in sys.argv
orca = os.environ.get('ORCA_CLI_COMMAND') or shutil.which('orca')
failed = 0


def read():
    out = subprocess.run([orca, 'account', 'list', '--json'], capture_output=True, timeout=90).stdout
    limits = json.loads(out.decode('utf-8'))['result']['rateLimits']['claude']
    if time.time() * 1000 - limits['updatedAt'] > 30 * 60 * 1000:
        raise ValueError('the reading is older than half an hour')
    return {name: (limits[name]['usedPercent'], limits[name].get('resetDescription')) for name in ('session', 'weekly')}


while True:
    try:
        now = read()
        failed = 0
        left = 100 - max(used for used, _ in now.values())
        line = f"left {left:.0f}% (5-hour {now['session'][0]}% used, resets {now['session'][1]}; week {now['weekly'][0]}% used, resets {now['weekly'][1]})"
        if left <= floor:
            print(f'CRITICAL, floor {floor:.0f}%: {line}. Wrap up now.')
            sys.exit(0)
        if once:
            print(line)
            sys.exit(0)
    except SystemExit:
        raise
    except Exception as problem:
        failed += 1
        if once or failed >= 6:
            print(f'The limits cannot be read ({type(problem).__name__}). Go by the warnings of the tool instead.')
            sys.exit(1)
    time.sleep(300)
