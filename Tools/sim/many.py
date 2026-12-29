"""Many whole fights, several simulators side by side, every fight kept, so that later runs add to earlier ones.
many.py <store.csv> <jobs.txt> [at once, 4]   runs what is missing, then prints the table; many.py <store.csv> prints the table only.
A job: name | words before the command (COLS=.. PLACES=.. TEAM=..) | chapter or endless | how | level | first seed | fights
It goes down to one simulator while less than 3 GB of memory are free or somebody builds a release (heavy.lock), and works with a copy of Logs/sim/out, so that a build does not disturb it."""
import sys, os, csv, shlex, shutil, subprocess, threading, time, math, ctypes, tempfile
from collections import defaultdict
here = os.path.dirname(os.path.abspath(__file__)); LOCK = 'D:/AnimeArt/HeroGacha/work/heavy.lock/who.txt'
class Mem(ctypes.Structure): _fields_ = [('n', ctypes.c_ulong), ('load', ctypes.c_ulong)] + [(x, ctypes.c_ulonglong) for x in 'total free tp fp tv fv ex'.split()]
def tight():
    m = Mem(); m.n = ctypes.sizeof(m); ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(m))
    try: who = open(LOCK).read()
    except OSError: who = ''
    return m.free < 3 << 30 or 'release' in who
def rows(store): return list(csv.reader(open(store))) if os.path.exists(store) else []
def table(store):
    by = defaultdict(dict)
    for name, chapter, how, level, seed, won, deep, low, fought in rows(store): by[name, chapter, how, level][int(seed)] = (int(won), float(deep), float(low), float(fought))
    for (name, chapter, how, level), f in sorted(by.items(), key=lambda x: (x[0][1], x[0][2], x[0][0])):
        n = len(f); col = lambda i: [v[i] for v in f.values()]; mean = lambda v: sum(v) / len(v)
        if chapter == 'endless': m = mean(col(1)); e = 1.96 * math.sqrt(sum((x - m) ** 2 for x in col(1)) / max(1, n - 1) / n); what = f'round {m:5.2f} +- {e:.2f}'
        else: p = mean(col(0)); what = f'won {100 * p:3.0f} % +- {196 * math.sqrt(max(p * (1 - p), .01) / n):.0f}'
        print(f'{chapter:8} {how:5} level {level:2} {name:28} {n:4} fights  {what}  lowest hero {100 * mean(col(2)):3.0f} %  {mean(col(3)):4.0f} s')
def main():
    store = sys.argv[1]
    if len(sys.argv) > 2:
        have = {tuple(r[:5]) for r in rows(store)}; parts = []
        for line in open(sys.argv[2]):
            if not line.strip() or line[0] == '#': continue
            name, env, chapter, how, level, first, n = [x.strip() for x in line.split('|')]
            missing = [s for s in range(int(first), int(first) + int(n)) if (name, chapter, how, level, str(s)) not in have]
            while missing:
                k = 1
                while k < min(8, len(missing)) and missing[k] == missing[0] + k: k += 1
                parts.append((name, env, chapter, how, level, missing[0], k)); missing = missing[k:]
        exe = tempfile.mkdtemp(prefix='many-'); shutil.copytree(os.path.join(here, '../../Logs/sim/out'), exe + '/out'); most = int(sys.argv[3]) if len(sys.argv) > 3 else 4; busy = []; lock = threading.Lock(); bad = []
        def one(p):
            name, env, chapter, how, level, first, k = p; d = tempfile.mkdtemp(dir=exe)
            out = subprocess.run([exe + '/out/sim.exe', 'fights', chapter, str(k), how, level, str(first - 1)], cwd=d, env={**os.environ, 'RAW': '1', **dict(x.split('=', 1) for x in shlex.split(env))}, capture_output=True, text=True)
            got = [l.split()[1:] for l in out.stdout.splitlines() if l.startswith('RAW ')]
            with lock:
                if len(got) != k: bad.append((p, out.stderr[-300:]))
                with open(store, 'a', newline='') as f: csv.writer(f).writerows([name, chapter, how, level, *g[1:]] for g in got)
        for p in parts:
            while True:
                busy = [t for t in busy if t.is_alive()]
                if len(busy) < (1 if tight() else most): break
                time.sleep(.3)
            t = threading.Thread(target=one, args=(p,)); t.start(); busy.append(t); time.sleep(.2)
        for t in busy: t.join()
        shutil.rmtree(exe, ignore_errors=True)
        for b in bad: print('FAILED', b)
    table(store)
main()
