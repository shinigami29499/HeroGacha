# sum.py <folder>: the parts of trial.sh added up; "against x": fights only this one wins, and only x wins, on the same seeds
import glob, math, os, re, sys, collections
g = collections.defaultdict(dict)
for f in glob.glob(sys.argv[1] + '/*.txt'):
    for l in open(f, encoding='utf-8', errors='replace'):
        if l.startswith('RAW'): w = l.split(); g[re.sub(r'-\d+\.txt$', '', os.path.basename(f))][int(w[2])] = int(w[3])
for n, v in sorted(g.items()):
    k = len(v); p = sum(v.values()) / k; s = f'{n:16} {k:4} fights, won {100*p:3.0f} % give or take {196*math.sqrt(p*(1-p)/k):2.0f}'
    for x in sys.argv[2:]:
        x = x + n[-2:] if x + n[-2:] in g else x
        if x in g and x != n: c = v.keys() & g[x].keys(); s += f' | against {x}: {sum(v[i] > g[x][i] for i in c)} to {sum(v[i] < g[x][i] for i in c)} of {len(c)}'
    print(s)
