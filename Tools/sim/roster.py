"""How strong every hero is: each team of five different heroes out of all who are built, the same seeds for all, whole story fights on AUTO.
roster.py <store.csv> [seeds, 8] [at once, 4] [VAR=value ...]   runs what is missing, then prints; roster.py <store.csv> prints only.
For each hero: how often teams with her win, how often teams without her, and what she deals and takes. Good balance: "with" lies near the same number for all.
One simulator at a time while a release is built or less than 3 GB of memory are free. It works with a copy of Logs/sim/out."""
import sys, os, csv, shutil, subprocess, threading, time, math, ctypes, tempfile, itertools
from collections import defaultdict
here = os.path.dirname(os.path.abspath(__file__)); LOCK = 'D:/AnimeArt/HeroGacha/work/heavy.lock/who.txt'
HEROES = {'Warrior': ('Lin', 1), 'Frost': ('Isveig', 1), 'Knight': ('Severine', 1), 'Guard': ('Reinhart', 1), 'Assassin': ('Lielle', 2), 'Wanderer': ('Suyin', 2), 'Supporter': ('Evamor', 2), 'Mage': ('Nashira', 3), 'Healer': ('Celestia', 3)}
FIGHTS = [(3, 3), (4, 4), (6, 3), (7, 6)]          # chapter from 0, level: a little under the level a player has there, so that not every fight is won
class Mem(ctypes.Structure): _fields_ = [('n', ctypes.c_ulong), ('load', ctypes.c_ulong)] + [(x, ctypes.c_ulonglong) for x in 'total free tp fp tv fv ex'.split()]
def tight():
    m = Mem(); m.n = ctypes.sizeof(m); ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(m))
    try: who = open(LOCK).read()
    except OSError: who = ''
    return m.free < 3 << 30 or 'release' in who
def rows(store): return list(csv.reader(open(store))) if os.path.exists(store) else []
def share(v): p = sum(v) / max(1, len(v)); return f'{100*p:3.0f} %'
def table(store):
    r = rows(store); n = len(r); print(f'{n} fights, won {share([int(x[3]) for x in r])}: ' + ', '.join(f'chapter {c+1} {share([int(x[3]) for x in r if int(x[1]) == c])}' for c, _ in FIGHTS))
    print(f'{"hero":10}{"with":>7}{"without":>9}{"difference":>12}{"rounds more":>13}{"deals/s":>9}{"takes/s":>9}{"stands":>8}   with her, by chapter')
    for job, (name, _) in HEROES.items():
        a = [x for x in r if job in x[0].split('+')]; b = [x for x in r if job not in x[0].split('+')]
        if not a or not b: continue
        pa, pb = (sum(int(x[3]) for x in q) / len(q) for q in (a, b)); e = 196 * math.sqrt(pa * (1 - pa) / len(a) + pb * (1 - pb) / len(b)); deep = sum(float(x[4]) for x in a) / len(a) - sum(float(x[4]) for x in b) / len(b)
        mine = [w.split(':') + [x[6]] for x in a for w in x[7].split() if w.startswith(job + ':')]; t = sum(float(m[4]) for m in mine)
        print(f'{name:10}{100*pa:5.0f} %{100*pb:7.0f} %{100*(pa-pb):+6.0f} +-{e:2.0f} {deep:+11.2f}{sum(float(m[1]) for m in mine)/t:10.1f}{sum(float(m[2]) for m in mine)/t:9.1f}{100*sum(float(m[3]) for m in mine)/len(mine):6.0f} %   ' + ' '.join(share([int(x[3]) for x in a if int(x[1]) == c]) for c, _ in FIGHTS))
def main():
    store = sys.argv[1]
    if len(sys.argv) > 2:
        seeds, most = int(sys.argv[2]), int(sys.argv[3]) if len(sys.argv) > 3 else 4; env = {**os.environ, 'RAW': '1', 'HEROES': '1', **dict(x.split('=', 1) for x in sys.argv[4:])}
        have = {tuple(x[:3]) for x in rows(store)}; exe = tempfile.mkdtemp(prefix='roster-'); shutil.copytree(os.path.join(here, '../../Logs/sim/out'), exe + '/out'); busy = []; lock = threading.Lock(); bad = []
        def one(team, c, lv, first, k):
            d = tempfile.mkdtemp(dir=exe); out = subprocess.run([exe + '/out/sim.exe', 'fights', str(c), str(k), 'auto', str(lv), str(first - 1)], cwd=d, env={**env, 'TEAM': ','.join(team), 'COLS': ','.join(str(HEROES[j][1]) for j in team)}, capture_output=True, text=True)
            got = [l.split() for l in out.stdout.splitlines() if l.startswith('RAW ')]
            with lock:
                if len(got) != k: bad.append((team, c, first, out.stderr[-300:]))
                with open(store, 'a', newline='') as f: csv.writer(f).writerows(['+'.join(team), c, g[2], g[3], g[4], g[5], g[6], ' '.join(g[7:])] for g in got)
        for first in range(1, seeds + 1, 4):          # four seeds of everything first, so that a run that is stopped early is still even
            for team in itertools.combinations(HEROES, 5):
                for c, lv in FIGHTS:
                    k = min(4, seeds + 1 - first)
                    if ('+'.join(team), str(c), str(first)) in have: continue
                    while len(busy := [t for t in busy if t.is_alive()]) >= (1 if tight() else most): time.sleep(.1)
                    t = threading.Thread(target=one, args=(team, c, lv, first, k)); t.start(); busy.append(t); time.sleep(.05)
        for t in busy: t.join()
        shutil.rmtree(exe, ignore_errors=True)
        for b in bad: print('FAILED', b)
    table(store)
main()
