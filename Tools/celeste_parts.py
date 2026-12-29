"""celeste_parts.py: clothes, hair, halo and staff of Celeste. Run by make_celeste.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Heights in the sheet: chin 1.45, collar 1.42 to 1.38, brooch 1.32, hem of the cape 1.08 to 1.15, belt 1.13 to 1.05, hem of the robe .20, boots up to .17."""
U = Vector
def bands(rings, colours, weight, kind="CLOTH", shape=None):
    """Like loft, with a colour of its own for every band between two rings."""
    k = len(C); n = len(rings[0]); loft(rings, colours[0], weight, kind)
    if len(C) == k: return
    for a, c in enumerate(colours):
        for i in range(n): C[k + a * n + i] = c
    for i in range(n): C[k + len(colours) * n + n + i] = colours[-1]
    if shape: P[-(n * len(rings) + 2):] = [shape] * (n * len(rings) + 2)

def hang(name, us, rows):
    """Weights for a surface that hangs on chains: the two nearest chains, the two nearest pieces."""
    def f(u, v):
        c = min(len(us) - 2, max(0, int(np.searchsorted(us, u)) - 1)); x = min(1, max(0, (u - us[c]) / (us[c + 1] - us[c]))); w = {}
        t = v * rows - .5; i = max(0, min(rows - 1, math.floor(t))); y = min(1, max(0, t - i)) if rows > 1 else 0; n = min(i + 1, rows - 1)
        for a, p in ((c, 1 - x), (c + 1, x)):
            for r, q in ((i, 1 - y), (n, y)): w[f"Cloth_{name}_{a}_{r}"] = w.get(f"Cloth_{name}_{a}_{r}", 0) + p * q
        return w
    return f

def cloth(point, vs, cols, thick, tie, out, inner, shape, trim=.018, hem=True, sides=True, middle=None, trim_colour="bronze"):
    """A cut of cloth with its lining and a flat border of the same width everywhere. point(u, v); tie(u, v, p) gives the weights; out may be a function of u; middle: a point inside, to know the outer side."""
    rows = list(vs); at_u = out if callable(out) else lambda u, only=out: only; out = at_u(0); fine = np.linspace(0, 1, 61); grid, uv = [], []
    if hem:
        a, b = point(.5, 1), point(.5, .97); rows = [v for v in rows if v < 1 - .05] + [1 - .03 * trim / (a - b).length, 1]
    for v in rows:
        q = np.array([tuple(point(u, v)) for u in fine]); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]; at = [0, *np.linspace(trim, L[-1] - trim, cols), L[-1]] if sides else np.linspace(0, L[-1], cols + 2)
        us = np.interp(at, L, fine); uv.append([(u, v) for u in us]); grid.append([tuple(point(u, v)) for u in us])
    g = np.array(grid); R, N = g.shape[:2]; n = np.cross(np.gradient(g, axis=1), np.gradient(g, axis=0)); n /= np.linalg.norm(n, axis=2, keepdims=True) + 1e-9
    if ((g - np.array(tuple(middle))) * n).sum() < 0: n = -n
    v_ = list(g.reshape(-1, 3)) + list((g - n * thick).reshape(-1, 3)); o = R * N; f, c = [], []
    border = lambda a, b: (hem and a == R - 2) or (sides and b in (0, N - 2))
    for a in range(R - 1):
        for b in range(N - 1):
            q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]; c += [trim_colour if border(a, b) else at_u(b / (N - 1)), inner]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]
    f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; c += [trim_colour if hem or sides else out] * len(rim)
    flat = [q for r in uv for q in r]; ways = iter([tie(u, v, U(p)) for (u, v), p in zip(flat + flat, v_)]); w = lambda p: next(ways); w.region = shape
    k = len(C); add(v_, f, out, w); C[k:] = c

class Skin:
    """The outer side of a shape that has just been made (from corner v0, face f0 on), to lay ornaments on it: where a point meets it, and the weights there."""
    def __init__(self, v0, f0):
        from mathutils.bvhtree import BVHTree
        self.tri = [(f[0], f[i], f[i + 1]) for f in F[f0:] for i in range(1, len(f) - 1)]; self.tree = BVHTree.FromPolygons([U(q) for q in V], self.tri); self.shape = P[v0] if len(P) > v0 else None
    def at(self, p, out):
        """p: a point close to the surface; out: roughly outwards. Gives the place, the normal and the weights."""
        q, n, i, _ = self.tree.find_nearest(p + out * .012); a, b, c = self.tri[i]; A_, B_, C_ = U(V[a]), U(V[b]), U(V[c]); d = (B_ - A_).cross(C_ - A_); k = d.dot(d) or 1
        x, y = (C_ - B_).cross(q - B_).dot(d) / k, (A_ - C_).cross(q - C_).dot(d) / k; w = {}
        for j, s in ((a, x), (b, y), (c, 1 - x - y)):
            for m, h in W[j].items(): w[m] = w.get(m, 0) + max(0, s) * h
        best = sorted(w.items(), key=lambda e: -e[1])[:4]; total = sum(h for _, h in best) or 1; return q, (n if n.dot(out) > 0 else -n), {m: h / total for m, h in best}
def inlay(skin, on, path, wide, colour, middle, tone=None, thick=0, lift=.0028, piece=None):
    """A ribbon that lies on the cloth and moves with it. path: points of the plane that on(x, y) puts on the surface; wide: metres, or a function along the ribbon. Without thickness it is one open sheet, so it gets no outline: vines and drawn folds."""
    global WHOLE
    piece = piece or (.040 if LOW else .018); q = []
    for a, b in zip(path, path[1:]):
        n = max(1, math.ceil((on(*b) - on(*a)).length / piece)); q += [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(n)]
    c = [on(*p) for p in q + [path[-1]]]; n = len(c); mid = U(middle); v_, ways, under = [], [], []
    for i, p in enumerate(c):
        out = U((p.x - mid.x, p.y - mid.y, (p.z - mid.z) * (abs(p.z - mid.z) < .2))).normalized(); a, b = (p - c[i - 1]).normalized() if i else None, (c[i + 1] - p).normalized() if i < n - 1 else None
        t = ((a or b) + (b or a)).normalized(); _, m, _ = skin.at(p, out); side = m.cross(t).normalized(); far = 1 / max(.5, (a or b).dot(t)); h = max(.0003, (wide(i / (n - 1)) if callable(wide) else wide) / 2 * far)
        for s in (-1, 1): e, m2, w = skin.at(p + side * s * h, out); v_.append(e + m2 * lift); under.append(e + m2 * (lift - thick)); ways.append(w)
    f = [(2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2) for i in range(n - 1)]; a, b, d = (U(v_[k]) for k in f[len(f) // 2][:3]); p = c[len(f) // 2]
    if (b - a).cross(d - a).dot(U((p.x - mid.x, p.y - mid.y, 0))) < 0: f = [tuple(reversed(k)) for k in f]
    if thick:
        o = 2 * n; rim = [2 * i for i in range(n)] + [2 * i + 1 for i in range(n - 1, -1, -1)]; f += [tuple(o + i for i in reversed(k)) for k in f] + [(rim[i], rim[(i + 1) % o], o + rim[(i + 1) % o], o + rim[i]) for i in range(o)]; v_ += under; ways += ways
    it = iter(ways); w = lambda p: next(it); w.region = skin.shape; first, face0 = len(V), len(F); old, WHOLE = WHOLE, True; add(v_, f, colour, w); WHOLE = old
    if not thick: FLAT.update(range(face0, len(F)))
    if tone is not None: TONE.update({i: tone for i in range(first, len(V))})
fold = lambda u: math.sin(math.pi * min(1, u ** .8)) ** 1.2                            # a drawn fold: pointed at both ends
# how her wide clothes get into the small build
def small_robe(p):
    top, low = small_trunk(U((0, 0, BELT))).z, .150; t = (BELT - p.z) / (BELT - HEM); return U((p.x * mix(t, .98, .93), .010 + (p.y - .010) * mix(t, 1.0, .92), top + (low - top) * t))
def small_cape(p):
    z = small_trunk(U((0, 0, p.z))).z; k = mix((1.392 - p.z) / .3, .86, .98, .95, .92); return U((p.x * k, .018 + (p.y - .022) * mix((1.392 - p.z) / .3, .84, 1.0, .98, .96), z - .010))

# ---------------------------------------------------------------- dress over the body
TRUNK = [(.80, -.088, .092, .146), (.86, -.098, .104, .147), (.92, -.100, .100, .145), (.98, -.098, .076, .133), (1.02, -.095, .060, .119), (1.06, -.094, .050, .108), (1.10, -.098, .050, .106),
         (1.14, -.108, .054, .112), (1.18, -.121, .062, .119), (1.22, -.132, .070, .124), (1.26, -.126, .078, .124), (1.30, -.098, .082, .119), (1.335, -.060, .080, .102), (1.365, -.028, .076, .074), (1.40, -.020, .072, .058)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .90
    return U((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0):
    w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; s = max(-1, min(1, x / w)); return around(z, math.copysign(math.asin(abs(s) ** (1 / .90)), s), off)
ROUND = 28 if LOW else 40; ANGLES = np.linspace(0, math.tau, ROUND, False)
loft([[around(z, a) for a in ANGLES] for z in (1.03, 1.06, 1.10, 1.14, 1.17, 1.20, 1.225, 1.25, 1.275, 1.30, 1.32, 1.34, 1.355, 1.368, 1.382)], "robe", trunk)
loft([[around(z, a) for a in ANGLES] for z in (1.05, 1.0, .96, .92, .88, .85, .83)], "navy", pelvis)
for s in (1, -1):
    def hoop(z, x, rx, ry): return [U((s * x + rx * math.cos(a), .002 + ry * math.sin(a), z)) for a in np.linspace(0, math.tau, 24, False)]
    loft([hoop(*r) for r in ((.90, .066, .064, .080), (.86, .076, .064, .084), (.82, .082, .060, .080), (.80, .083, .050, .070))], "navy", pelvis)

# belt: navy between two bronze rims, bronze zigzag in front, a point below
def ring_band(z0, z1, off, colour, rim=None, dip=0, rows=4):
    r = [[around(z0 + (z1 - z0) * t - dip * t * math.exp(-(((a + math.pi) % math.tau - math.pi) / .32) ** 2), a, o) for a in ANGLES] for t, o in [(0, off - .008)] + [(t, off) for t in ([0, .13] + list(np.linspace(.13, .87, rows)[1:-1]) + [.87, 1])] + [(1, off - .008)]]
    bands(r, [rim or colour, rim or colour] + [colour] * (rows - 1) + [rim or colour] * 2, trunk)
v0, f0 = len(V), len(F); ring_band(1.118, 1.046, .010, "navy", "bronze", .010); belt = Skin(v0, f0); on_belt = lambda x, z: front(x, z, .010)
for way in [((-.044, 1.122), (0, 1.082), (.044, 1.122))] + [q for s in (1, -1) for q in (((s * .046, 1.060), (s * .016, 1.090)), ((s * .073, 1.122), (s * .052, 1.092), (s * .078, 1.060)))]: inlay(belt, on_belt, way, .0085, "bronze", (0, .0, 1.09), thick=.003, piece=.06)
ring_band(1.052, 1.038, .021, "bronze", rows=2)        # the lower rim lies over the top of the robe
# high collar: white, navy rim that runs down in front
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
A = np.linspace(0, math.tau, 28, False); dip = lambda a: .016 * math.exp(-(((a + math.pi) % math.tau - math.pi) / .34) ** 2)
bands([[neck(1.360, .068, a) for a in A], [neck(1.385, .0575, a) for a in A], [neck(1.417 - dip(a), .0545, a) for a in A], [neck(1.429 - dip(a), .0550, a) for a in A], [neck(1.429 - dip(a), .0490, a) for a in A], [neck(1.38, .050, a) for a in A]], ["robe", "robe", "navy", "navy", "navy"], trunk)
tube([neck(z, r, 0) + U((0, -.002, 0)) for z, r in ((1.414, .0550), (1.395, .057), (1.372, .064))], .0055, "navy", trunk, sides=5)

# ---------------------------------------------------------------- robe
def on_robe(a, v):
    """Weights: the trunk under the belt, further down the two nearest chains and the two nearest pieces."""
    own = step(.02, .16, v); w = {n: x * (1 - own) for n, x in trunk(robe(a, v)).items()} if own < 1 else {}
    c = (a / math.tau * CHAINS_) % CHAINS_; i = int(c); f = c - i; r = v * PIECES - .5; j = max(0, min(PIECES - 1, math.floor(r))); g = min(1, max(0, r - j)); n = min(PIECES - 1, j + 1)
    for chain_, x in ((i % CHAINS_, 1 - f), ((i + 1) % CHAINS_, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    best = sorted(w.items(), key=lambda e: -e[1])[:4]; total = sum(x for _, x in best); return {n: x / total for n, x in best if x > 0}
RA = np.linspace(0, math.tau, 88 if LOW else 176, False); EDGE = .024; rings, ways, col, lit = [], [], [], []
def ring(v, off, colour, light): rings.append([robe(a, v, off) for a in RA]); ways.extend(on_robe(a, v) for a in RA); col.append(colour); lit.append(light)
pale = lambda v: lambda a: .58 + (.10 + .40 * v) * math.cos(PLEATS * a + .5) - .10 * math.cos(3 * a + 1.1) * v          # the folds, painted as well as shaped: light on the ridge, soft violet between
DOWN = list(np.linspace(0, 1 - EDGE, 9 if LOW else 17))
for v in DOWN: ring(v, 0, "robe", pale(v))
col[-1] = "bronze"; ring(1, .001, "bronze", lambda a: .55); ring(1, -.009, "lining", lambda a: .45)
for v in DOWN[::-1]: ring(v, -.009, "lining", lambda a, v=v: .20 + .25 * v)          # the lining has the same corners and weights as the robe, else it cuts through the folds when she walks
ways += [on_robe(0, 0), {"J_Bip_C_Hips": 1.0}]; it = iter(ways); hangs = lambda p: next(it); hangs.region = small_robe; v0, f0 = len(V), len(F)
bands(rings, col[:-1], hangs); skirt_ = Skin(v0, f0)
for i, l in enumerate(lit):
    for j, a in enumerate(RA): TONE[v0 + i * len(RA) + j] = max(0, min(1, l(a)))
def on_front(x, z):
    v = (BELT - z) / (BELT - HEM); s = max(-1, min(1, x / mix(v, .126, .161, .192, .238, .304))); return robe(math.copysign(math.asin(abs(s) ** (1 / .94)), s), v)
IN = (0, .1, .6)
# the wrap over it: open over her left hip, its gold edge falls from there in steps
def on_wrap(u, v): a = SPLIT + .05 + (math.tau - .10) * u; return on_robe(a % math.tau, v * wrap_low(a))
v0, f0 = len(V), len(F); cloth(wrap_robe, np.linspace(0, 1, 6 if LOW else 10), 64 if LOW else 120, .004, lambda u, v, p: on_wrap(u, v), "robe", "lining", small_robe, trim=.014, middle=(0, .02, .8)); over = Skin(v0, f0)
for k in range(v0, len(V)): p = V[k]; a = math.atan2(p[0], -(p[1] - .005)); v = (BELT - p[2]) / (BELT - HEM); TONE[k] = max(0, min(1, pale(.35 + v)(a)))
on_over = lambda x, z: on_front(x, z) + U((0, -.012, 0))
for s in (1, -1): inlay(over, on_over, ((s * .052, 1.042), (s * .076, 1.012), (s * .100, 1.042)), .0085, "bronze", IN, thick=.003); inlay(over, on_over, ((s * .076, 1.044), (s * .076, 1.018)), lambda u: .044 * (1 - u), "navy", IN, lift=.0022)       # the pointed tabs that carry the tassels

# ---------------------------------------------------------------- cape with round collar and brooch
tie_cape = hang("Cape", HANGS["Cape"][1], HANGS["Cape"][2])
def on_cape(u, v, p):
    t = step(.12, .50, v); w = {n: x * (1 - t) for n, x in trunk(p).items()}
    for n, x in tie_cape(u, max(0, (v - .25) / .75)).items(): w[n] = w.get(n, 0) + x * t
    best = sorted(w.items(), key=lambda q: -q[1])[:4]; total = sum(x for _, x in best); return {n: x / total for n, x in best}
v0, f0 = len(V), len(F); cloth(cape, np.linspace(0, 1, 9 if LOW else 14), 30 if LOW else 48, .005, on_cape, "robe", "lining", small_cape, trim=.020, middle=(0, .02, 1.1)); wrap = Skin(v0, f0); IN = (0, .02, 1.1)
for u0, u1, wide in ((.10, .125, .016), (.205, .19, .022), (.30, .33, .020), (.42, .40, .018)):
    for m in (0, 1): inlay(wrap, cape, [(abs(m - q), v) for q, v in ((u0, .38), ((u0 + u1) / 2, .62), (u1, .86))], lambda u, w=wide: w * fold(u ** 1.2), "robe", IN, tone=0, lift=.0018)
# the vine over the hem: a wave with curling tendrils and small leaves, from the front edge round to the back
hem_u = np.linspace(0, .5, 61); hem_l = np.r_[0, np.cumsum([(cape(b, .9) - cape(a, .9)).length for a, b in zip(hem_u, hem_u[1:])])]
def on_hem(m):
    def f(x, y): u = float(np.interp(x, hem_l, hem_u)); return cape(1 - u if m else u, 1 - y / ((cape(u, 1) - cape(u, .7)).length / .3))
    return f
stem = lambda x: .046 + .010 * math.sin(math.tau * (x - .045) / .112)
def tendril(x, y, way, turn_, long_=.046, k0=30, k1=330, n=12):
    p = [(x, y)]; ds = long_ / n
    for i in range(n): way += turn_ * mix(i / n, k0, k1) * ds; x += math.cos(way) * ds; y += math.sin(way) * ds; p.append((x, y))
    return p
END = min(.40, hem_l[-1] - .02); thin = .0052 if LOW else .0030
for m in (0, 1):
    on = on_hem(m); put = lambda way, wide: inlay(wrap, on, way, wide, "bronze", IN, lift=.0026, piece=.05)
    put([(x, stem(x)) for x in np.linspace(.050, END, 22 if LOW else 44)], lambda u: thin * (1.15 - .4 * u))
    put(tendril(.050, stem(.050), math.pi + .55, 1, .050, 25, 240, 7 if LOW else 12), lambda u: thin * (1.1 - .4 * u))              # the curl it begins with
    for i, x in enumerate(np.arange(.100, END - .03, .056)):   # up out of every hollow, down from every crest
        up = -1 if i % 2 else 1; slope = lambda x: math.atan(.010 * math.tau / .112 * math.cos(math.tau * (x - .045) / .112))
        put(tendril(x, stem(x), slope(x) + up * .25, up, .058, 15, 175, 8 if LOW else 14), lambda u: thin * (1 - .45 * u))
        if up > 0: continue
        for a, far in ((1.45, .020),) if LOW else ((.85, .017), (1.75, .020)):      # two leaves stand on the crest
            q = x + .012; w = slope(q) + a; put([(q + math.cos(w) * r * far, stem(q) + math.sin(w) * r * far) for r in (0, .25, .5, .75, 1)], lambda u: (.0095 if LOW else .0070) * math.sin(math.pi * min(1, .1 + .9 * u)) + .0004)
def fixed(region):
    f = lambda p: trunk((0, p[1], 1.30)); f.region = region; return f
pin = fixed(small_cape)
for s_ in (1, -1): slab([[front(s_ * x, z, .016) for x in (.002, w * .5, w)] for z, w in ((1.385, .046), (1.350, .036), (1.310, .020), (1.270, .006))], .004, "navy", trunk, edge="bronze", edge_r=.0022)
GEM = front(0, 1.352, .024); WHOLE = True
ball(GEM, (.011, .008, .013), "bronze", pin, n=8, m=6); ball(GEM + U((0, -.006, 0)), (.0065, .006, .0085), "crystal", pin, n=8, m=6)
WHOLE = False

# ---------------------------------------------------------------- sleeves
N = 20 if LOW else 28; A = np.linspace(0, math.tau, N, False)
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    def cuff(x, r, z=1.329): return [U((s * x, .022 + math.sin(a) * r, z + math.cos(a) * r)) for a in A]
    loft([cuff(x, r, z) for x, r, z in ((.055, .030, 1.306), (.080, .036, 1.310), (.105, .039, 1.314), (.140, .042, 1.320), (.20, .046, 1.328), (.26, .048, 1.33), (.31, .048, 1.33), (.36, .049, 1.33), (.42, .040, 1.33))], "robe", w)
    def tie(p, v, a):
        own = step(.10, .60, v); u = a / math.tau * 3; c = int(u) % 3; f = u - int(u); out = {n: x * (1 - own) for n, x in w(p).items()}
        for i, x in ((c, 1 - f), ((c + 1) % 3, f)): out[f"Cloth_Sleeve{k}_{i}_0"] = x * own
        best = sorted(out.items(), key=lambda q: -q[1])[:4]; total = sum(x for _, x in best); return {n: x / total for n, x in best}
    vs = [0, .10, .22, .36, .50, .64, .78, .915, 1] ; rows = [(v, 0) for v in vs] + [(1, -.006), (.915, -.006), (.78, -.0063), (.64, -.0066), (.50, -.007), (.36, -.008), (.22, -.009)]          # the lining has the rows of the outside, so both bend alike and the white never comes through
    rings = [[sleeve(s, v, a, off) for a in A] for v, off in rows]; ways = [tie(p, v, a) for (v, _), r in zip(rows, rings) for a, p in zip(A, r)]
    ways += [w(np.mean([tuple(p) for p in rings[i]], axis=0)) for i in (0, -1)]; it = iter(ways); f = lambda p: next(it); f.region = "arm"
    v0, f0 = len(V), len(F); bands(rings, ["robe"] * 7 + ["bronze"] * 2 + ["bronze"] + ["lining"] * 5, f); cuff_ = Skin(v0, f0); on = lambda a, v: sleeve(s, v, a)
    for way, wide in ((((1.35, .02), (1.75, .22), (2.35, .50)), .018), (((4.95, .02), (4.55, .24), (3.95, .52)), .018), (((1.0, .30), (1.35, .50), (1.75, .78)), .014), (((5.3, .30), (4.95, .52), (4.55, .80)), .014)): inlay(cuff_, on, way, lambda u, w=wide: w * fold(u), "robe", (s * .44, .022, 1.30), tone=0, lift=.0018)

# ---------------------------------------------------------------- tassels
for s, tx in ((1, .092), (-1, .056)):                    # two gold tassels together at her left, as on the card
    k = "L" if s > 0 else "R"; pts = [(tx, -.128, 1.030), (tx, -.150, .815)]; tw = along(f"Tassel_tail_{k}", pts); tw.region = None; WHOLE = True
    at = lambda z: U((tx, float(np.interp(-z, [-1.03, -.905, -.815], [-.128, -.146, -.150])) - .006, z))
    tube([at(z) for z in (1.010, 1.0, .96, .935)], .0030, "bronze", tw, sides=4)
    for z, r, h in ((1.002, .008, .009), (.975, .016, .026), (.944, .009, .009)): loft([[at(z + dz) + U((math.cos(a) * q, math.sin(a) * q * .8, 0)) for a in np.linspace(0, math.tau, 4 if r > .01 else 6, False)] for dz, q in ((h, .001), (0, r), (-h, .001))], "bronze", tw)
    ball(at(.927), (.012, .012, .012), "gold", tw, n=8, m=6)
    tube([at(z) for z in (.922, .912, .880, .820)], lambda t: float(np.interp(t, [0, .2, .6, 1], [.009, .013, .016, .019])), "gold", tw, sides=9); tube([at(.914), at(.907)], .0135, "bronze", tw, sides=8); WHOLE = False

# ---------------------------------------------------------------- legs and boots
def limb(s, z, a, off):
    off -= .012 * step(.70, .84, z)                        # slim under the robe
    x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); A = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
    loft([[limb(s, z, a, .001) for a in A] for z in np.r_[np.linspace(.84, .53, 8), np.linspace(.51, .43, 5), np.linspace(.40, .12, 7)]], "navy", w)
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    lift = lambda a: -.030 * max(0, 1 - abs(a) / .48); cuffz = lambda z, a, off: limb(s, z + lift(a), a, off)
    v0, f0 = len(V), len(F)
    bands([[cuffz(.190, a, .003) for a in A], [cuffz(.190, a, .0130) for a in A], [cuffz(.174, a, .0130) for a in A], [cuffz(.173, a, .0095) for a in A], [limb(s, .128, a, .0095) for a in A], [limb(s, .108, a, .0095) for a in A], [limb(s, .085, a, .002) for a in A]], ["bronze", "bronze", "bronze", "robe", "robe", "robe"], fw)
    def hoop2(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.074, .018, .050, .112), (.068, .031, .040, .135), (.045, .037, .034, .150), (.012, .038, .030, .148), (-.018, .039, .024, .124), (-.048, .041, .014, .098), (-.082, .043, .006, .077), (-.112, .039, .004, .062), (-.134, .028, .006, .048), (-.146, .013, .010, .034)]
    dark = 6; bands([hoop2(*r) for r in shoe], ["robe"] * dark + ["navy"] * (len(shoe) - 1 - dark), fw)
    if not LOW:                                            # the seam down the middle, from the cuff to the toe cap
        seam = [limb(s, .141, 0, .0095), limb(s, .122, 0, .0095), U((s * X, -.048, .099)), U((s * X, -.078, .080))]
        inlay(Skin(v0, f0), lambda i, _: seam[int(i)].lerp(seam[min(3, int(i) + 1)], i - int(i)), [(q, 0) for q in range(4)], .0016, "robe", (s * X, .03, .05), tone=0, lift=.0008)
    def sole(y0, y1, z0, z1, grow=0): return [[U((s * X + sx * (float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe])) * .93 + grow), y, z)) for sx, y in ((1, y0), (1, (y0 + y1) / 2), (1, y1), (-1, y1), (-1, (y0 + y1) / 2), (-1, y0))] for z in (z0, z1)]
    loft(sole(.026, .066, 0, .048), "navy", fw)
    half = lambda y: float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe])) * .97 + .002
    toe = (-.03, -.06, -.09, -.115, -.135, -.147); loft([[U((s * X + sx * half(y), y, z + .010 * step(-.055, -.03, y))) for sx, y in [(1, y) for y in toe] + [(-1, y) for y in reversed(toe)]] for z in (0, .013)], "navy", fw)

# ---------------------------------------------------------------- hair
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=None, n=None):
    n = n or (10 if LOW else 14); q = eased(points, n); shape = shape or (lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .5) / .5) ** 1.7)); rings = []
    for i in range(n):
        u = i / (n - 1); p = U(q[i]); d = U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); out = p - (centre or MID); out = (out - d * out.dot(d)).normalized(); a = d.cross(out); r = max(.0008, wide * shape(u))
        rings.append([p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, 8, False)])
    first = len(V); loft(rings, colour, weight, "HAIR"); shade(first, n, 8, lambda u, g: max(0, .54 + .22 * math.exp(-((u - .35) / .16) ** 2) * (math.sin(g) > .3) - .46 * max(0, math.cos(g)) ** 1.5 - .15 * u))
def line(az):
    return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [44, 38, 20, 12, -6, -34, -48])))
M_ = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, M_, False)
loft([[skull(az, line(az), -.016) for az in A]] + [[skull(az, line(az) + (deg(85) - line(az)) * t, .003) for az in A] for t in np.linspace(0, 1, 11)], "hair", HEADW, "HAIR")

# the long hair behind her: one mantle that ends in pointed locks, a darker one under it
TAIL = [mane(.5, v).z for v in MANE]
def on_mane(p, u):
    z = p.z; t = float(np.interp(-z, [-q for q in TAIL], range(4))) - .5; i = max(0, min(2, math.floor(t))); y = min(1, max(0, t - i)); n = min(2, i + 1); h = step(TAIL[0] - .05, TAIL[0] + .02, z); c = 0 if u < .5 else 1; x = min(1, max(0, (u - (.14, .5)[c]) / .36)); w = {"J_Bip_C_Head": h}
    for a, q in ((c, 1 - x), (c + 1, x)):
        for r, g in ((i, 1 - y), (n, y)): w[f"Hair_tail_{'RML'[a]}_{r}"] = w.get(f"Hair_tail_{'RML'[a]}_{r}", 0) + q * g * (1 - h)
    best = sorted(w.items(), key=lambda q: -q[1])[:4]; total = sum(q for _, q in best) or 1; return {a: q / total for a, q in best}
def mantle(off, long_, colour, cols, rows):
    ends = lambda u: ((.56 if colour == "hair" else .66) + .20 * math.sin(math.pi * u) ** .7 + .012 * math.cos(u * 38)) * long_
    us = sorted({round(float(x), 4) for x in np.linspace(0, 1, cols)}); g = [[(u, .02 + (ends(u) - .02) * t) for u in us] for t in np.linspace(0, 1, rows)]
    pts = [[mane(u, v, off) + U((0, .0045 * math.cos(u * 40) * step(0, .5, v), 0)) for u, v in r] for r in g]; G = np.array([[tuple(p) for p in r] for r in pts]); R, N = G.shape[:2]
    nrm = np.cross(np.gradient(G, axis=1), np.gradient(G, axis=0)); nrm /= np.linalg.norm(nrm, axis=2, keepdims=True) + 1e-9; nrm *= 1 if nrm[R // 2, N // 2, 1] > 0 else -1
    fat = np.array([[.016 * (1 - .8 * t) for _ in us] for t in np.linspace(0, 1, R)])[..., None]; v_ = list(G.reshape(-1, 3)) + list((G - nrm * fat).reshape(-1, 3)); o = R * N; f = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]
    flat = [u for r in g for u, _ in r]; it = iter([on_mane(U(p), u) for u, p in zip(flat + flat, v_)]); add(v_, f, colour, lambda p: next(it), "HAIR"); P[-len(v_):] = [None] * len(v_)
mantle(0, 1, "hair", 30 if LOW else 50, 14 if LOW else 22)
mantle(-.020, .96, "deep", 24 if LOW else 36, 10 if LOW else 14)
def hanging(u):
    f = lambda p: on_mane(U(p), u); f.region = None; return f
#          across, from, to, half width, how far the tip bends to the middle: wide soft locks over the mantle, their tips end round like a bow
for i, (u, v0, v1, wide, bend) in enumerate(((.03, .20, .76, .026, .05), (.13, .28, .90, .034, .05), (.25, .24, .98, .038, .04), (.38, .30, 1.0, .038, .02), (.50, .26, 1.03, .038, 0), (.62, .30, 1.0, .038, -.02), (.75, .24, .97, .038, -.04), (.87, .28, .90, .034, -.05), (.97, .20, .77, .026, -.05))):
    lock([mane(u + bend * t * t, v0 + (v1 - v0) * t, -.006 + .013 * math.sin(t * math.pi) ** .6) for t in np.linspace(0, 1, 9)], wide, "hair", .26, hanging(u), U((0, -.10, 1.05)), lambda u: min(1, .15 + 2.2 * u) * (1 - max(0, (u - .57) / .43) ** 1.35), 14 if LOW else 22)
# waves that stream out to both sides, as her hair does on the card
for s_, u in ((1, .96), (-1, .04)):
    for way, wide in ((((.150, 1.520), (.215, 1.400), (.300, 1.330), (.310, 1.230), (.400, 1.150), (.470, 1.170)), .024),
                      (((.140, 1.500), (.170, 1.340), (.250, 1.200), (.230, 1.060), (.310, .940), (.420, .920)), .030),
                      (((.130, 1.480), (.150, 1.250), (.200, 1.040), (.170, .860), (.230, .720), (.310, .660)), .028)):
        lock([mane(u, .12)] + [U((s_ * x, .150 + .02 * (i % 2), z)) for i, (x, z) in enumerate(way)], wide, "hair", .26, hanging(u), U((0, -.10, 1.10)), lambda q: min(1, .20 + 2.0 * q) * (1 - max(0, (q - .55) / .45) ** 1.3), 16 if LOW else 26)
# the crown of the head behind the braid: flat strands from the middle down, so that it is no smooth ball from above
for i, az in enumerate((78, 104, 130, 156, 182, 208, 234, 260, 286)):
    first = len(V); lock([skull(deg(az), deg(84 + (max(4, math.degrees(line(deg(az if az <= 180 else az - 360))) + 26) - 84) * t), .0030 + .0045 * math.sin(math.pi * t) ** .6) for t in np.linspace(0, 1, 7)], .033, "hair", .12, shape=lambda u: math.sin(math.pi * min(1, .05 + .93 * u)) ** .8, n=10)
    shade(first, 10, 8, lambda u, g: max(0, .60 + .30 * math.exp(-((u - .48) / .13) ** 2) * (math.sin(g) > .3) - .36 * max(0, math.cos(g) + .2) ** .9 - .14 * u))

# fringe parted a little to her left: a wide sweep to her right, a shorter one to her left, long strands before the ears
TO_RIGHT, TO_LEFT = along("Hair_lock_front0", LOCKS["Hair_lock_front0"]), along("Hair_lock_front1", LOCKS["Hair_lock_front1"])
# the great sweep of the sheet: from the parting over her left eye to her right; above the brows, only the outer locks run down beside the eye
for pts, wide, lift, dark, side, w in (
    (((20, 1.690), (9, 1.655), (2, 1.625), (1, 1.603)), .036, -.002, .34, 1, TO_RIGHT), (((16, 1.695), (-14, 1.660), (-28, 1.625), (-33, 1.600)), .040, -.002, .34, 1, TO_RIGHT), (((12, 1.700), (-36, 1.668), (-54, 1.620), (-60, 1.590)), .038, -.002, .34, 1, TO_RIGHT), (((26, 1.692), (44, 1.655), (51, 1.615), (52, 1.580)), .036, -.002, .34, -1, TO_LEFT),
    (((8, 1.704), (-42, 1.684), (-64, 1.632), (-70, 1.560), (-70, 1.505)), .027, .018, 0, 1, TO_RIGHT), (((11, 1.704), (-18, 1.688), (-43, 1.644), (-65, 1.580)), .035, .0145, 0, 1, TO_RIGHT), (((14, 1.700), (-3, 1.678), (-23, 1.638), (-50, 1.594)), .035, .011, 0, 1, TO_RIGHT), (((17, 1.696), (7, 1.668), (-7, 1.633), (-32, 1.592)), .031, .0075, 0, 1, TO_RIGHT), (((20, 1.692), (15, 1.660), (6, 1.630), (-12, 1.600)), .023, .004, 0, 1, TO_RIGHT),
    (((30, 1.700), (60, 1.676), (71, 1.625), (72, 1.545)), .026, .014, 0, -1, TO_LEFT), (((27, 1.697), (47, 1.668), (57, 1.625), (62, 1.586)), .029, .010, 0, -1, TO_LEFT), (((25, 1.692), (34, 1.658), (41, 1.625), (47, 1.590)), .024, .006, 0, -1, TO_LEFT)):
    sweep(pts, wide, w, lift * (.55 if lift > 0 else 1), end=.0005, dark=dark, side=side)          # close to the forehead, as Lin's
fall = lambda u: min(1, .04 + 2.6 * u) * (1 - max(0, (u - .34) / .66) ** 1.35)
for s, k, wide in ((1, "L", .013), (-1, "R", .017)):                                                     # long soft strands before the ears, in an easy curve
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name])
    lock([skull(s * deg(62), deg(50), -.010), skull(s * deg(76), deg(24), .014), U((s * .138, -.012, 1.560)), U((s * .139, -.018, 1.500)), U((s * .124, -.036, 1.430)), U((s * .108, -.066, 1.360)), U((s * .120, -.074, 1.295))], wide, weight=w, shape=fall)
    lock([skull(s * deg(76), deg(42), -.010), skull(s * deg(84), deg(16), .010), U((s * .138, .006, 1.530)), U((s * .130, -.004, 1.460)), U((s * .138, -.018, 1.395))], wide * .85, "deep", weight=w, shape=fall)

# braid round the head like a crown: high over the forehead, low at the back
def crown(az): return deg(float(np.interp(abs(math.degrees(az)), [0, 30, 60, 90, 120, 150, 180], [66, 60, 44, 23, 3, -11, -16])))
ring_ = [skull(az, crown(az), .004) for az in np.linspace(-math.pi, math.pi, 181)]; ring_ = eased(ring_, 181); size_ = np.r_[0, np.cumsum(np.linalg.norm(np.diff(ring_, axis=0), axis=1))]; count = 40 if LOW else 46
on = lambda d: U([float(np.interp(d % size_[-1], size_, ring_[:, i])) for i in range(3)])
for i in range(count):
    d = size_[-1] * i / count; c = on(d); way = (on(d + .01) - on(d - .01)).normalized(); out = (c - MID).normalized(); side = way.cross(out).normalized(); s = 1 if i % 2 else -1; half = size_[-1] / count * 1.75
    a, b = c + side * s * .0125 - way * half, c - side * s * .0015 + way * half; first = len(V)                       # each lobe comes from outside and slips under the next one in the middle: a woven plait
    WHOLE = True; tube([a.lerp(b, t) + side * s * .0045 * math.sin(t * math.pi) + out * .0055 * math.sin(t * math.pi) for t in np.linspace(0, 1, 7)], lambda t: .0098 * math.sin(math.pi * min(1, .10 + t * .86)) ** .65 + .001, "hair", HEADW, "HAIR", 7); WHOLE = False
    shade(first, 7, 7, lambda u, g: .72 - .72 * step(.40, .95, u) - .35 * step(.25, 0, u))

# rose and ribbon over her right ear
OUT = U((-.80, -.58, .12)).normalized(); EA = OUT.cross(U((0, 0, 1))).normalized(); EB = EA.cross(OUT).normalized(); WHOLE = True
def petal(turn_, r, wide, high, open_, colour):
    g = []
    for v in np.linspace(0, 1, 4):
        row = []
        for u in np.linspace(-1, 1, 5):
            a = turn_ + u * wide; q = r * (.30 + .70 * v ** .8) * (1 + open_ * v) * (1 - .10 * u * u * v); row.append(ROSE + (EA * math.cos(a) + EB * math.sin(a)) * q + OUT * (high * v ** 1.2 * (1 - .22 * u * u) - .010))
        g.append(row)
    slab(g, .003, colour, HEADW)
for n, r, wide, high, open_, colour in ((5, .034, .80, .010, .30, "rose"), (5, .028, .78, .021, .16, "petal"), (4, .020, .95, .028, .04, "rose"), (3, .011, 1.2, .031, .0, "petal")):
    for i in range(n): petal(math.tau * i / n + r * 60, r, wide, high, open_, colour)
ball(ROSE, (.012, .012, .012), "rose", HEADW, n=8, m=6)
KNOT = ROSE + U((.000, .004, -.036))
for dx, dy, z1, wide in ((.010, -.026, -.088, .012), (.012, .004, -.118, .014), (.010, .034, -.100, .013)):
    p = [KNOT + EA * dy * t + U((-dx * t, 0, z1 * t)) for t in np.linspace(0, 1, 5)]; slab([[q + EA * wide * x * (.45 + .75 * t) + U((0, 0, -.012 * (1 - abs(x)) * (-1 if t == 1 else 0))) for x in (-1, 0, 1)] for t, q in zip(np.linspace(0, 1, 5), p)], .003, "navy", HEADW)
for d in (-1, 1): ball(KNOT + EA * d * .018 + U((-.002, 0, .004)), (.013, .014, .012), "navy", HEADW, n=8, m=6)
WHOLE = False

# ---------------------------------------------------------------- halo of her card: two whole rings with arches between them, eight long rays and eight short ones
HW = rigid("Halo"); HC = U((0, .215 if LOW else .190, 1.655 if LOW else 1.640)); HK = .196 / 170; tilt = Matrix.Rotation(math.radians(-24 if LOW else 16), 3, "X")      # leans back in the fight, so that the camera above sees the ring
def disc(a, r, y=0): a = math.radians(a); return HC + tilt @ U((r * HK * math.sin(a), y, r * HK * math.cos(a)))
def hoop(r, wide, deep_, n): loft([[disc(g, q, y) for q, y in ((r + wide, 0), (r, -deep_), (r - wide, 0), (r, deep_))] for g in np.linspace(0, 360, n + 1)], "halo", HW)
hoop(166, 4, .004, 40 if LOW else 64); hoop(132, 3, .003, 32 if LOW else 64)
for i in range(16):                                      # the arches: each springs from the inner ring at one ray and meets the outer one at the next
    for d in (-1, 1): tube([disc(22.5 * i + d * 22.5 * t, 132 + 34 * math.sin(t * math.pi / 2)) for t in np.linspace(0, 1, 4 if LOW else 7)], .0019, "halo", HW, sides=4)
for i in range(16):
    g = 22.5 * i; long_, half = (85, 8) if i % 4 == 0 else (55, 7) if i % 2 == 0 else (26, 5); r0, r1 = 162, 170 + long_; m_ = r0 + (r1 - r0) * .22; w_ = math.degrees(half / m_)
    WHOLE = True; v_ = [disc(g, r0), disc(g - w_, m_), disc(g, m_, -.007), disc(g + w_, m_), disc(g, m_, .007), disc(g, r1)]; add(v_, [(0, 1 + i, 1 + (i + 1) % 4) for i in range(4)] + [(5, 1 + (i + 1) % 4, 1 + i) for i in range(4)], "halo", HW, smooth=False); WHOLE = False

# ---------------------------------------------------------------- staff: 1.78 m, held at GRIP above its foot
SW = rigid("Staff"); GRIP = 1.0; pole = lambda h, x=0, y=0: STAFF + STAFF_UP * (h - GRIP) + U((x, 0, y)); n = 8
def turned(hs, colour):
    loft([[pole(h, r * math.cos(a), r * math.sin(a)) for a in np.linspace(0, math.tau, n, False)] for h, r in hs], colour, SW)
turned([(0, .003), (.018, .016), (.032, .021), (.040, .015), (.205, .0165)], "bronze"); turned([(.200, .021), (.224, .021)], "bronze"); turned([(.215, .0145), (.75, .0145), (1.345, .0145)], "wood")
turned([(1.334, .0205), (1.350, .0205)], "bronze"); turned([(1.345, .0165), (1.475, .0165), (1.480, .024), (1.500, .020), (1.516, .014)], "bronze")
TOP = 1.674; tube([pole(TOP + math.cos(a) * .155, math.sin(a) * .155) for a in np.linspace(0, math.tau, 32 if LOW else 44, False)], .0175, "bronze", SW, sides=6, closed=True)
v_ = [pole(TOP + .091)] + [pole(TOP + h, .039 * math.cos(a), .039 * math.sin(a)) for h in (.039, -.042) for a in np.linspace(0, math.tau, 6, False)] + [pole(TOP - .091)]
add(v_, [(0, 1 + i, 1 + (i + 1) % 6) for i in range(6)] + [(1 + i, 7 + i, 7 + (i + 1) % 6, 1 + (i + 1) % 6) for i in range(6)] + [(13, 7 + (i + 1) % 6, 7 + i) for i in range(6)], "crystal", SW, smooth=False)

# ---------------------------------------------------------------- lilies behind her head and a second ribbon, as on her card
def lily(at, way, size, turn_):
    way = way.normalized(); a = way.cross(U((0, 0, 1))).normalized(); b = a.cross(way).normalized()
    for i in range(6):
        g = turn_ + math.tau * i / 6; out = a * math.cos(g) + b * math.sin(g); side = way.cross(out).normalized()
        rows = []
        for t in np.linspace(0, 1, 6):
            c = at + out * size * (.08 + .92 * t) + way * size * (.55 * math.sin(t * math.pi * .62) - .25 * t ** 3); h = size * .22 * math.sin(math.pi * min(1, .10 + .88 * t)) + .0006
            rows.append([c + side * h * x + way * size * .07 * x * x for x in (-1, 0, 1)])
        slab(rows, .0022, "robe", HEADW)
    for i in range(3):
        g = turn_ + 2.1 * i; tip = at + way * size * .72 + (a * math.cos(g) + b * math.sin(g)) * size * .22
        tube([at, at.lerp(tip, .55) + way * size * .08, tip], .0016, "bronze", HEADW, sides=4); ball(tip, (.004, .004, .004), "gold", HEADW, n=6, m=4)
WHOLE = True
for x, y, z, size, turn_ in ((.160, .100, 1.650, .088, .3), (.230, .120, 1.545, .072, .9), (-.175, .105, 1.565, .082, .1), (-.225, .125, 1.675, .064, .7)):
    lily(U((x, y, z)), U((x * 1.6, -1, .15)), size, turn_)
K2 = U((.138, .030, 1.585))
for dx, z1, wide in ((.014, -.085, .012), (.040, -.112, .013)):
    p = [K2 + U((dx * t, -.004 * t, z1 * t)) for t in np.linspace(0, 1, 5)]; slab([[q + U((wide * x * (.45 + .75 * t), 0, 0)) for x in (-1, 0, 1)] for t, q in zip(np.linspace(0, 1, 5), p)], .003, "navy", HEADW)
for d in (-1, 1): ball(K2 + U((0, d * .018, .004)), (.013, .014, .012), "navy", HEADW, n=8, m=6)
WHOLE = False
