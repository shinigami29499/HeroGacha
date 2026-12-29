"""Waits until the PC's free memory gets down to a floor, then ends. No model runs while it waits, so it costs nothing.

    python -I .claude/scripts/ram-watch.py <floor in GB> [--once]

Run it in the background: its end wakes the session. It ends after three readings in a row at or under the floor,
so a short peak does not count. It only reports; it stops no program. Windows.
"""
import ctypes, csv, io, subprocess, sys, time

floor = float(sys.argv[1])
once = '--once' in sys.argv


class Memory(ctypes.Structure):
    _fields_ = [('length', ctypes.c_ulong), ('load', ctypes.c_ulong)] + [
        (name, ctypes.c_ulonglong) for name in ('total', 'free', 'commit_total', 'commit_free', 'virtual', 'virtual_free', 'extended')]


def read():
    m = Memory()
    m.length = ctypes.sizeof(m)
    if not ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(m)):
        raise OSError('the memory cannot be read')
    return m.free / 2**30, m.total / 2**30, m.commit_free / 2**30


def biggest():
    """The five programs that hold the most, by name only."""
    out = subprocess.run(['tasklist', '/fo', 'csv', '/nh'], capture_output=True, timeout=60).stdout.decode(errors='replace')
    held = {}
    for row in csv.reader(io.StringIO(out)):
        if len(row) >= 5:
            kb = int(''.join(c for c in row[4] if c.isdigit()) or 0)
            count, total = held.get(row[0], (0, 0))
            held[row[0]] = count + 1, total + kb
    top = sorted(held.items(), key=lambda item: -item[1][1])[:5]
    return ', '.join(f'{name} {total / 2**20:.1f} GB ({count})' for name, (count, total) in top)


low = 0
while True:
    free, total, commit = read()
    line = f'{free:.1f} GB of {total:.0f} GB free ({commit:.1f} GB still to promise)'
    low = low + 1 if min(free, commit) <= floor else 0
    if once or low >= 3:
        start = 'LOW MEMORY' if min(free, commit) <= floor else 'Memory'
        print(f'{start}, floor {floor:.0f} GB: {line}. Biggest: {biggest()}.')
        sys.exit(0)
    time.sleep(60)
