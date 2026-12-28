"""lielle_parts.py: clothes, hair, lily, ribbons and rapier of Lielle. Run by make_lielle.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Heights of the grown body: chin 1.45, collar 1.43 to 1.36, sash 1.07 to 1.02, hems of the skirt .885 to .735, stockings up to .70, boots up to .19."""
U = Vector
ROUND = 28 if LOW else 40; ANGLES = np.linspace(0, math.tau, ROUND, False)
wave = lambda a, n: abs(math.sin(a * n / 2))               # n bows round a full turn
def best4(w):
    best = sorted(w.items(), key=lambda q: -q[1])[:4]; total = sum(x for _, x in best) or 1; return {n: x / total for n, x in best}
def there(f, region):
    """The same weights, with their own way into the small build."""
    g = lambda p: f(p); g.region = region; return g

def bands(rings, colours, weight, kind="CLOTH"):
    """Like loft, with a colour of its own for every band between two rings."""
    k = len(C); n = len(rings[0]); loft(rings, colours[0], weight, kind)
    if len(C) == k: return
    for a, c in enumerate(colours):
        for i in range(n): C[k + a * n + i] = c
    for i in range(n): C[k + len(colours) * n + n + i] = colours[-1]

def ring(outer, inner, colours, ties):
    """A closed hoop of cloth: rows of the outer side from the top down, then rows of the inner side from the bottom up. colours: one for every band, the last closes the top."""
    r = outer + inner; k, n = len(r), len(r[0]); it = iter(ties); w = lambda p: next(it); w.region = ties_region[0]
    j = len(C); add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colours[0], w)
    for a, c in enumerate(colours):
        for i in range(n): C[j + a * n + i] = c
ties_region = [None]

class Skin:
    """The outer side of a shape that has just been made (from corner v0, face f0 on), to lay ornaments on it: where a point meets it, and the weights there."""
    def __init__(self, v0, f0):
        from mathutils.bvhtree import BVHTree
        self.tri = [(f[0], f[i], f[i + 1]) for f in F[f0:] for i in range(1, len(f) - 1)]; self.tree = BVHTree.FromPolygons([U(q) for q in V], self.tri); self.shape = P[v0] if len(P) > v0 else None
    def at(self, p, out):
        q, n, i, _ = self.tree.find_nearest(p + out * .012); a, b, c = self.tri[i]; A_, B_, C_ = U(V[a]), U(V[b]), U(V[c]); d = (B_ - A_).cross(C_ - A_); k = d.dot(d) or 1
        x, y = (C_ - B_).cross(q - B_).dot(d) / k, (A_ - C_).cross(q - C_).dot(d) / k; w = {}
        for j, s in ((a, x), (b, y), (c, 1 - x - y)):
            for m, h in W[j].items(): w[m] = w.get(m, 0) + max(0, s) * h
        return q, (n if n.dot(out) > 0 else -n), best4(w)
def inlay(skin, on, path, wide, colour, middle, tone=0, lift=.0018):
    """A drawn fold that lies on the cloth: one open sheet, so it gets no outline. path: points of the plane that on(x, y) puts on the surface; wide: a function along it; middle(p): the point of the axis beside p."""
    global WHOLE
    piece = .040 if LOW else .018; q = []
    for a, b in zip(path, path[1:]):
        n = max(1, math.ceil((on(*b) - on(*a)).length / piece)); q += [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(n)]
    c = [on(*p) for p in q + [path[-1]]]; n = len(c); v_, ways = [], []
    for i, p in enumerate(c):
        out = (p - middle(p)).normalized(); a, b = (p - c[i - 1]).normalized() if i else None, (c[i + 1] - p).normalized() if i < n - 1 else None
        t = ((a or b) + (b or a)).normalized(); _, m, _ = skin.at(p, out); side = m.cross(t).normalized(); h = max(.0003, wide(i / (n - 1)) / 2)
        for s in (-1, 1): e, m2, w = skin.at(p + side * s * h, out); v_.append(e + m2 * lift); ways.append(w)
    f = [(2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2) for i in range(n - 1)]; a, b, d = (U(v_[k]) for k in f[len(f) // 2][:3]); p = c[len(f) // 2]
    if (b - a).cross(d - a).dot(p - middle(p)) < 0: f = [tuple(reversed(k)) for k in f]
    it = iter(ways); w = lambda p: next(it); w.region = skin.shape; first, face0 = len(V), len(F); old, WHOLE = WHOLE, True; add(v_, f, colour, w); WHOLE = old
    FLAT.update(range(face0, len(F))); TONE.update({i: tone for i in range(first, len(V))})
fold = lambda u: math.sin(math.pi * min(1, u ** .8)) ** 1.2

def jewel(c, wide, high, deep, colour, weight):
    """A small cut stone with four points, its face to the front."""
    global WHOLE
    c = U(c); v_ = [c + U((0, -deep, 0)), c + U((0, 0, high)), c + U((wide, 0, 0)), c + U((0, 0, -high)), c + U((-wide, 0, 0))]
    old, WHOLE = WHOLE, True; add(v_, [(0, 1, 2), (0, 2, 3), (0, 3, 4), (0, 4, 1), (4, 3, 2, 1)], colour, weight, smooth=False); WHOLE = old

def strip(points, wide, way, colour, weight, thick=.0035, notch=True, n=None):
    """A ribbon along points. way: the direction out of its flat side. Its end is cut like a swallow's tail."""
    n = n or (7 if LOW else 11); q = [U(p) for p in eased(points, n)]; way = U(way).normalized(); g = []
    for i, p in enumerate(q):
        d = (q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); a = way.cross(d).normalized(); w_ = wide(i / (n - 1)) if callable(wide) else wide
        g.append([p + a * w_ * x - (d * w_ * .9 * (1 - abs(x)) if notch and i == n - 1 else U((0, 0, 0))) for x in (-1, 0, 1)])
    slab(g, thick, colour, weight)

def bow(c, side, up, out, long_, high, wide, colour, weight):
    """Two loops and a knot. side, up, out: the directions of the bow."""
    global WHOLE
    c, side, up, out = U(c), U(side).normalized(), U(up).normalized(), U(out).normalized(); old, WHOLE = WHOLE, True
    for d in (1, -1):
        p = [c + side * d * long_ * math.sin(math.pi * t) ** .8 + up * high * math.sin(math.tau * t) * .9 * d + out * .006 * math.sin(math.pi * t) for t in np.linspace(0, 1, 9 if LOW else 13)]
        g = []
        for i, q in enumerate(p):
            t_ = (p[min(i + 1, len(p) - 1)] - p[max(i - 1, 0)]).normalized(); a = out.cross(t_).normalized(); g.append([q - a * wide, q, q + a * wide])
        slab(g, .0030, colour, weight)
    ball(c + out * .004, (wide * 1.3,) * 3, colour, weight, n=8, m=6); WHOLE = old

def flower(c, out, n, long_, wide, colour, weight, curl=.6, turn_=0):
    """A flower of n pointed petals that open round the way out and bend back at their tips."""
    global WHOLE
    c, out = U(c), U(out).normalized(); ea = out.cross(U((0, 0, 1))).normalized(); eb = ea.cross(out).normalized(); old, WHOLE = WHOLE, True
    for i in range(n):
        a = turn_ + math.tau * i / n; r = ea * math.cos(a) + eb * math.sin(a); s = out.cross(r).normalized(); high = long_ * (.62 if i % 2 else .50); g = []
        for t in np.linspace(.04, 1, 4 if LOW else 6):
            h = wide * math.sin(math.pi * min(1, t * .88 + .06)) ** .8 * (1 - .5 * step(.75, 1, t)) + .0008
            p = c + r * long_ * t + out * high * (t - curl * t * t)
            g.append([p - s * h + out * h * .35, p, p + s * h + out * h * .35])
        slab(g, .0022, colour, weight)
    WHOLE = old

# ---------------------------------------------------------------- trunk: bare shoulders, white bodice up to a high collar
loft([[around(z, a) for a in ANGLES] for z in (1.24, 1.26, 1.28, 1.30, 1.32, 1.34, 1.355, 1.368, 1.382)], "skin", trunk, "SKIN")
v0, f0 = len(V), len(F)
loft([[around(z, a, .0045) for a in ANGLES] for z in (1.00, 1.03, 1.06, 1.10, 1.14, 1.17, 1.20, 1.225, 1.25, 1.27)] + [[around(1.284 + .006 * wave(a, 14), a, .0045) for a in ANGLES]], "white", trunk)
bodice = Skin(v0, f0)
def half_bib(z): return float(np.interp(z, [1.262, 1.30, 1.335, 1.372], [.092, .070, .052, .042]))
slab([[front(u * half_bib(z), z, .0062) for u in np.linspace(-1, 1, 9)] for z in np.linspace(1.262, 1.374, 7)], .003, "white", trunk)
# drawn seams of the fitted bodice, three cut stones down the middle
for s in (1, -1):
    inlay(bodice, lambda x, z: front(x, z, .0045), ((s * .040, 1.262), (s * .058, 1.200), (s * .040, 1.120), (s * .046, 1.050)), lambda u: .0065 * fold(u), "white", lambda p: U((0, 0, p.z)))
    inlay(bodice, lambda x, z: front(x, z, .0045), ((s * .096, 1.230), (s * .082, 1.160), (s * .078, 1.080)), lambda u: .011 * fold(u), "white", lambda p: U((0, 0, p.z)))
for z in (1.212, 1.166, 1.122): jewel(front(0, z, .0085), .0095, .0165, .006, "pearl", there(trunk, "trunk"))
# blue lacing at the back, as on the draft sheet
def back_(x, z, off=.008): w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; return around(z, math.pi - math.asin(max(-1, min(1, x / w))), off)
for z in (1.065, 1.105, 1.145, 1.185, 1.225):
    for s in (1, -1): tube([back_(s * .024 * (1 - 2 * t), z + .040 * t) for t in np.linspace(0, 1, 4)], .0033, "blue", trunk, sides=4)

# thin cords from the bib to the cut edge of the sleeve, lying on the front of the shoulder
WHOLE = not LOW                                        # from the camera of the fight they would only flicker
for s in (1, -1): None if LOW else tube([front(s * .070, 1.296, .008), U((s * .100, -.040, 1.314)), U((s * .135, -.0235, 1.326)), U((s * .180, -.0145, 1.331)), U((s * .238, -.0190, 1.331))], lambda t: .0026, "white", arm(s), sides=4)
WHOLE = False

# ---------------------------------------------------------------- collars: a flat one with a cut edge on the chest, a high one round the neck
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
def cape_(a, v):
    low = around(1.302 + .040 * abs(math.sin(a)) - .014 * wave(a, 11) + .010, a, .014); high = neck(1.378, .064, a); p = high.lerp(low, v); p.y -= .008 * math.sin(math.pi * v) * max(0, math.cos(a)); return p
slab([[cape_(a, v) for a in np.linspace(-2.15, 2.15, 29 if LOW else 45)] for v in (0, .34, .67, 1)], .0035, "white", trunk)
A = np.linspace(0, math.tau, 24 if LOW else 40, False); dip = lambda a: .010 * math.exp(-(((a + math.pi) % math.tau - math.pi) / .30) ** 2)
bands([[neck(1.360, .068, a) for a in A], [neck(1.385, .0575, a) for a in A], [neck(1.416 - dip(a), .0548, a) for a in A], [neck(1.425 - dip(a) + .007 * wave(a, 12), .0565, a) for a in A],
       [neck(1.425 - dip(a) + .007 * wave(a, 12), .0505, a) for a in A], [neck(1.38, .050, a) for a in A]], ["white", "white", "white", "pale", "pale"], trunk)

# blue ribbon round the neck, tied in front, with two long ends
tube([neck(1.386 - .014 * max(0, math.cos(a)) ** 6, .0605 + .0045 * max(0, math.cos(a)) ** 6, a) for a in np.linspace(0, math.tau, 28, False)], .0042, "blue", trunk, sides=5, closed=True)
bow(U((0, -.080, 1.362)), (1, 0, -.15), (0, 0, 1), (0, -1, 0), .024, .008, .0042, "blue", trunk)
for k in "LR":
    name = f"Ribbon_neck{k}"; pts = RIBBONS[name][1]; WHOLE = True
    strip(pts, lambda u: .0055 + .0030 * u, (0, -1, 0), "blue", there(along(name, pts), "trunk")); WHOLE = False

# ---------------------------------------------------------------- skirt: three layers with hems cut in bows
def small_skirt(p):
    top, low = small_trunk(U((0, 0, SKTOP))).z, small_leg(U((.09, 0, .75))).z; t = (SKTOP - p.z) / (SKTOP - .75)
    return U((p.x * mix(t, .97, .95), .012 + (p.y - .012) * mix(t, .97, .95), top + (low - top) * t))
def on_skirt(a, z):
    """Weights of a point of the skirt: the trunk at the top, further down the two nearest of ten chains."""
    d = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); own = step(.06, .34, d); p = skirt(a, z)
    w = {n: x * (1 - own) for n, x in trunk(p).items()}; c = (a / math.tau * 10) % 10; i = int(c); f = c - i; r = d * 3 - .5; j = max(0, min(2, math.floor(r))); g = min(1, max(0, r - j)); n = min(2, j + 1)
    for chain_, x in ((i, 1 - f), ((i + 1) % 10, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    return best4(w)
SA = np.linspace(-math.pi, math.pi, 48 if LOW else 96, False)
def layer(off, hem, colour, inner, bows, deep, rows):
    ts = np.r_[np.linspace(0, .84, rows), .92, 1]
    def height(a, t): return sash_z(a) + (hem(a) - deep * wave(a, bows) - sash_z(a)) * t
    outer = [[skirt(a, height(a, t), off + .0045) for a in SA] for t in ts]
    under = [[skirt(a, height(a, t), off) for a in SA] for t in (1, .84, .5, .15, 0)]
    ties = [on_skirt(a, height(a, t)) for t in list(ts) + [1, .84, .5, .15, 0] for a in SA]
    ties_region[0] = small_skirt; first = len(V)
    ring(outer, under, [colour] * (len(ts) - 3) + ["pale", colour] + [colour] + [inner] * 5, ties)
    for i, t in enumerate(ts):                             # painted folds: light on the ridges, shade in the valleys and under the layer above
        for j, a in enumerate(SA): TONE[first + i * len(SA) + j] = max(0, min(1, .60 + .42 * math.cos(FOLDS * a + .5) * min(1, .35 + t) - .25 * (1 - t)))
    for i in range(len(under) * len(SA)): TONE[first + len(ts) * len(SA) + i] = .06
layer(.000, lambda a: .758 - .030 * max(0, -math.cos(a)), "pale", "pale", 12, .018, 6 if LOW else 9)
layer(.008, lambda a: .818 - .022 * max(0, -math.cos(a)), "white", "pale", 10, .022, 5 if LOW else 8)
layer(.017, lambda a: .905 - .020 * max(0, -math.cos(a)) - .020 * max(0, -math.sin(a)), "white", "pale", 8, .024, 4 if LOW else 6)
# short white trousers under the skirt
def hoop(s, z, x, rx, ry): return [U((s * x + rx * math.cos(a), .002 + ry * math.sin(a), z)) for a in np.linspace(0, math.tau, 24, False)]
loft([[around(z, a, -.002) for a in ANGLES] for z in (1.03, 1.0, .96, .92, .88, .85, .83)], "white", pelvis)
for s in (1, -1): loft([hoop(s, *r) for r in ((.90, .066, .062, .078), (.86, .075, .062, .080), (.82, .082, .057, .075))], "white", pelvis)

# ---------------------------------------------------------------- broad blue sash, its bow on her left hip
AS = np.linspace(-math.pi, math.pi, 40 if LOW else 64, False)
def belt(a, dz, off): z = sash_z(a) + dz; return skirt(a, z, off) if z < SKTOP else around(z, a, off + .006)
def sash_ring():
    rows = (.028, .016, .0, -.016, -.028); outer = [[belt(a, d, .027) for a in AS] for d in rows]; inner = [[belt(a, d, .014) for a in AS] for d in reversed(rows)]
    ties_region[0] = "trunk"; ring(outer, inner, ["blue"] * 10, [trunk(p) for r in outer + inner for p in r])
sash_ring()
at = belt(BOW, 0, .036); out = U((math.sin(BOW), -math.cos(BOW), 0))
bow(at, out.cross(U((0, 0, -1))) + U((0, 0, .25)), (0, 0, 1), out, .056, .020, .011, "blue", there(trunk, "trunk"))
for i in range(2):
    name = f"Ribbon_sash_{i}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .010 + .008 * u, out, "blue", there(along(name, pts), small_skirt))

at = belt(BACKBOW, 0, .034); out = U((math.sin(BACKBOW), -math.cos(BACKBOW), 0))
bow(at, out.cross(U((0, 0, -1))), (0, 0, 1), out, .042, .016, .009, "blue", there(trunk, "trunk"))
for i in range(2):
    name = f"Ribbon_back_{i}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .008 + .006 * u, out, "blue", there(along(name, pts), small_skirt))

# ---------------------------------------------------------------- arms: bare shoulders and upper arms
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    def round_(x, n=20 if LOW else 24):
        r = float(np.interp(x, [.060, .085, .105, .125, .155, .19, .23, .30, .36, .40, .45], [.037, .041, .042, .040, .0335, .031, .030, .0285, .0262, .027, .027])); z = float(np.interp(x, [.060, .105, .155], [1.313, 1.322, 1.330]))
        return [U((s * x, .022 + r * math.cos(a), z + r * math.sin(a))) for a in np.linspace(0, math.tau, n, False)]
    loft([round_(x) for x in (.060, .078, .092, .105, .120, .138, .158, .180, .205, .232, .268, .305, .340, .368, .385, .405, .425, .450)], "skin", w, "SKIN")

    # ------------------------------------------------------------ sleeves: a cut frill and a bow on the upper arm, a wide bell, a fitted cuff to the wrist
    N = 24 if LOW else 48; A = np.linspace(0, math.tau, N, False)
    def tie(p, v, a):
        own = step(.55, .95, v); u = a / math.tau * 3; c = int(u) % 3; f = u - int(u); r = (v - .62) / .19 - .5; j = max(0, min(1, math.floor(r))); g = min(1, max(0, r - j)); n = min(1, j + 1)
        out_ = {m: x * (1 - own) for m, x in w(p).items()}
        for i, x in ((c, 1 - f), ((c + 1) % 3, f)):
            for row, y in ((j, 1 - g), (n, g)): out_[f"Cloth_Sleeve{k}_{i}_{row}"] = out_.get(f"Cloth_Sleeve{k}_{i}_{row}", 0) + x * y * own
        return best4(out_)
    vs = [0, .12, .25, .40, .55, .70, .82, .91, 1]; rows = [(v, 0) for v in vs] + [(1, -.006), (.91, -.006), (.55, -.007), (.25, -.008), (0, -.006)]
    rings = [[sleeve(s, v, a, off) for a in A] for v, off in rows]; ways = [tie(p, v, a) for (v, _), r in zip(rows, rings) for a, p in zip(A, r)]
    ways += [w(np.mean([tuple(p) for p in rings[i]], axis=0)) for i in (0, -1)]; it = iter(ways); f = lambda p: next(it); f.region = "arm"
    v0, f0 = len(V), len(F); bands(rings, ["white"] * 6 + ["pale", "pale"] + ["pale"] * 5, f); cuff_ = Skin(v0, f0)
    for i, (v, _) in enumerate(rows):
        for j, a in enumerate(A): TONE[v0 + i * N + j] = max(0, min(1, .60 + .42 * math.cos(6 * a + .5) * min(1, .25 + v))) if i < len(vs) else .05
    on = lambda a, v: sleeve(s, v, a)
    for way, wide in ((((1.4, .08), (1.8, .40), (2.3, .82)), .018), (((4.9, .08), (4.5, .42), (4.0, .84)), .018), (((2.8, .35), (2.9, .62), (3.1, .90)), .016), (((.9, .35), (1.1, .60), (1.3, .86)), .012)):
        inlay(cuff_, on, way, lambda u, w_=wide: w_ * fold(u), "white", lambda p: U((p.x, .022, 1.331)))
    def hoop_(x, r, edge=0, n=5): return [U((s * (x + edge * (1 - wave(a, n * 2))), .022 + math.sin(a) * r, 1.331 + math.cos(a) * r)) for a in A]
    bands([hoop_(.236, .0400), hoop_(.218, .0405, -.030, 6), hoop_(.240, .0455), hoop_(.254, .0420)], ["white", "white", "white"], w)
    bands([hoop_(.370, .0300), hoop_(.385, .0355), hoop_(.440, .0362), hoop_(.500, .0340), hoop_(.560, .0322), hoop_(.572, .0335), hoop_(.580, .0338, .016, 4), hoop_(.572, .0290)], ["white"] * 5 + ["pale", "pale"], w)
    tube(hoop_(.262, .0455), .0050, "blue", w, sides=6, closed=True)
    bow(U((s * .262, -.032, 1.338)), (s, 0, 0), (0, 0, 1), (0, -1, .15), .030, .012, .0055, "blue", there(w, "arm"))
    for i in range(2):
        name = f"Ribbon_arm{k}_{i}"; pts = RIBBONS[name][1]; WHOLE = True
        strip([U((p.x, p.y - .010, p.z)) for p in pts], lambda u: .0055 + .0035 * u, (0, -1, 0), "blue", there(along(name, pts), "arm")); WHOLE = False

# ---------------------------------------------------------------- legs: bare above, white stockings with a cut lace top, white ankle boots with blue heels
def limb(s, z, a, off):
    off -= .010 * step(.72, .84, z)                        # slim under the skirt
    x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); A = np.linspace(-math.pi, math.pi, 20 if LOW else 30, False)
    loft([[limb(s, z, a, 0) for a in A] for z in np.linspace(.84, .66, 8)], "skin", w, "SKIN")
    lip = lambda a, z, off: limb(s, z + .014 * wave(a, 10), a, off)
    bands([[lip(a, .690, -.001) for a in A], [lip(a, .692, .0042) for a in A], [limb(s, .662, a, .0042) for a in A], [limb(s, .655, a, .0026) for a in A]]
          + [[limb(s, z, a, .0022) for a in A] for z in np.r_[np.linspace(.62, .52, 4), np.linspace(.49, .43, 4), np.linspace(.39, .14, 7)]], ["pale", "lace", "pale"] + ["white"] * 15, w)
    if not LOW:
        for i in range(10): jewel(limb(s, .676, -math.pi + math.tau * (i + .5) / 10, .006), .006, .008, .002, "pale", there(w, "leg"))
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    top = lambda a: .185 - .030 * max(0, 1 - abs(a) / .55) + .012 * max(0, 1 - abs(abs(a) - .75) / .35)
    bands([[limb(s, top(a), a, .002) for a in A], [limb(s, top(a), a, .0110) for a in A], [limb(s, top(a) - .012, a, .0110) for a in A], [limb(s, .125, a, .0085) for a in A], [limb(s, .100, a, .0085) for a in A], [limb(s, .080, a, .002) for a in A]], ["pale", "pale", "white", "white", "white"], fw)
    def hoop2(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.070, .018, .056, .112), (.064, .030, .048, .134), (.042, .036, .042, .148), (.012, .036, .032, .146), (-.014, .036, .022, .120), (-.038, .037, .012, .092), (-.064, .037, .005, .070), (-.088, .032, .003, .054), (-.106, .021, .004, .041), (-.119, .007, .010, .030)]
    loft([hoop2(*r) for r in shoe], "white", fw)
    half = lambda y: float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))
    def block(ys, z0, z1, narrow=.95, colour="navy"):
        loft([[U((s * X + sx * (half(y) * narrow), y, z)) for sx, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z in (z0, (z0 + z1) / 2, z1)], colour, fw)
    block((.034, .050, .066, .072), 0, .056)                                                        # the heel
    block((-.024, -.048, -.072, -.092, -.107, -.116), 0, .010, 1.02)                                   # the thin sole under the toe
    jewel(limb(s, .135, 0, .012), .007, .013, .005, "pearl", there(fw, "leg"))

# ---------------------------------------------------------------- hair
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=None, n=None):
    n = n or (10 if LOW else 14); q = eased(points, n); shape = shape or (lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .5) / .5) ** 1.7)); rings = []
    for i in range(n):
        u = i / (n - 1); p = U(q[i]); d = U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); out = p - (centre or MID); out = (out - d * out.dot(d)).normalized(); a = d.cross(out); r = max(.0008, wide * shape(u))
        rings.append([p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, 8, False)])
    first = len(V); loft(rings, colour, weight, "HAIR"); shade(first, n, 8, lambda u, g: max(0, .56 + .24 * math.exp(-((u - .35) / .16) ** 2) * (math.sin(g) > .3) - .44 * max(0, math.cos(g)) ** 1.5 - .12 * u))
def line(az):
    return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
M_ = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, M_, False)
loft([[skull(az, line(az), -.016) for az in A]] + [[skull(az, line(az) + (deg(85) - line(az)) * t, .004) for az in A] for t in np.linspace(0, 1, 11)], "hair", HEADW, "HAIR")

# the long hair behind her: one mantle with a darker one under it, waving locks over both
ZS = [mane(.5, v).z for v in MANE]
def on_mane(p, u):
    """Weights of the long hair: the head at the top, then the one root bone, then the two nearest of three chains."""
    z = p.z; t = float(np.interp(-z, [-q for q in ZS], range(len(ZS)))) - .5; i = max(0, min(len(ZS) - 2, math.floor(t))); y = min(1, max(0, t - i)); n = min(len(ZS) - 2, i + 1)
    h = step(ZS[0] - .10, ZS[0] + .03, z); c = 0 if u < .5 else 1; x = min(1, max(0, (u - (.14, .5)[c]) / .36)); w = {"J_Bip_C_Head": h}
    for chain_, q in ((c, 1 - x), (c + 1, x)):
        for row, g in ((i, 1 - y), (n, y)):
            name = "Hair_tail_0" if row == 0 else f"Hair_tail_{'RML'[chain_]}_{row - 1}"; w[name] = w.get(name, 0) + q * g * (1 - h)
    return best4(w)
def mantle(off, long_, colour, cols, rows):
    ends = lambda u: ((.78 if colour == "hair" else .82) + .19 * math.sin(math.pi * u) ** .7 + .025 * math.cos(u * 34)) * long_
    us = sorted({round(float(x), 4) for x in np.linspace(0, 1, cols)}); g = [[(u, ends(u) * t) for u in us] for t in np.r_[np.linspace(0, .24, 9), np.linspace(.24, 1, rows - 6)[1:]]]
    pts = [[(fall_ if colour == "hair" else mane)(u, max(v, 0 if colour == "hair" else .03), off) + U((0, .006 * math.cos(u * 38) * step(0, .5, v), 0)) for u, v in r] for r in g]; G = np.array([[tuple(p) for p in r] for r in pts]); R, N = G.shape[:2]
    nrm = np.cross(np.gradient(G, axis=1), np.gradient(G, axis=0)); nrm /= np.linalg.norm(nrm, axis=2, keepdims=True) + 1e-9; nrm *= 1 if nrm[R // 2, N // 2, 1] > 0 else -1
    fat = np.array([[.016 * (1 - .8 * t) * (.25 + .75 * min(1, t * 6)) for _ in us] for t in np.linspace(0, 1, R)])[..., None]; v_ = list(G.reshape(-1, 3)) + list((G - nrm * fat).reshape(-1, 3)); o = R * N; f = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]
    flat = [u for r in g for u, _ in r]; it = iter([on_mane(U(p), u) for u, p in zip(flat + flat, v_)]); add(v_, f, colour, lambda p: next(it), "HAIR"); P[-len(v_):] = [None] * len(v_)
first = len(V); mantle(-.004, .90, "hair", 30 if LOW else 50, 16 if LOW else 26)
TONE.update({i: .68 - .42 * step(1.60, 1.36, V[i][2]) for i in range(first, len(V)) if i not in TONE})      # in the shade of the strands that lie on it
mantle(-.027, .95, "deep", 24 if LOW else 36, 12 if LOW else 18)
def hanging(u):
    f = lambda p: on_mane(U(p), u); f.region = None; return f
def curl(p, way, r, turns=.62, n=5):
    """The end of a lock that rolls outwards and up."""
    way = U(way).normalized(); return [U(p) + way * r * math.sin(a) + U((0, 0, -r * (1 - math.cos(a)) * .9 * (1 if a < math.pi / 2 else .75))) for a in np.linspace(.35, math.tau * turns, n)]
taper = lambda u: min(1, .04 + 2.2 * u) * (1 - max(0, (u - .60) / .40) ** 1.35)
#          across, from, to, half width, how far the tip swings out, how deep it lies
for i, (u, v0, v1, wide, swing, off) in enumerate(((.02, .02, .84, .030, -.9, -.002), (.12, .0, .95, .038, -.6, -.002), (.24, .01, .99, .042, -.3, -.002), (.37, .0, 1.0, .042, -.5, -.002), (.50, .01, 1.0, .042, .2, -.002), (.63, .0, 1.0, .042, .5, -.002), (.76, .01, .98, .042, .3, -.002), (.88, .0, .94, .038, .6, -.002), (.98, .02, .86, .030, .9, -.002),
                                                   (.07, .10, .92, .026, -1.0, .010), (.31, .30, .94, .028, -.8, .012), (.57, .26, .96, .028, .7, .012), (.93, .10, .92, .026, 1.0, .010))):
    p = [fall_(u, v0 + (v1 - v0) * t, off + .012 * math.sin(t * math.pi) ** .6 - (.016 if v0 > .05 else .003) * (1 - step(0, .18, t))) + U(((.022 + .022 * t) * math.sin(t * 8 + i * 1.7) * step(.15, .5, t), .018 * math.sin(t * 11 + i * 2) * t * step(.2, .5, t), 0)) for t in np.r_[np.linspace(0, .2, 5), np.linspace(.2, 1, 9)[1:]]]
    lock(p + curl(p[-1], (swing, .5, 0), .062, .44, 4)[1:], wide, "deep" if i in (3, 5) else "hair", .32, hanging(u), U((0, -.10, 1.05)), taper, 20 if LOW else 32)
# five full strands over the back, each with its own length, width and wave (design lead, 29 December 2026: "one flat sheet")
for i, (u, v0, v1, wide, swing, off, beat) in enumerate(((.15, .09, .80, .046, -.8, .020, .3), (.33, .12, .97, .054, -.5, .027, 1.6), (.51, .08, .86, .050, .5, .022, 3.2), (.68, .13, 1.0, .054, .4, .028, 4.4), (.86, .10, .76, .046, .8, .020, 5.9))):
    p = [fall_(u, v0 + (v1 - v0) * t, off * step(0, .30, t) - .022 * (1 - step(0, .22, t))) + U(((.014 + .034 * t) * math.sin(t * 7.5 + beat) * step(.10, .45, t), .020 * math.sin(t * 9 + beat * 1.7) * t, 0)) for t in np.linspace(0, 1, 11)]
    lock(p + curl(p[-1], (swing, .5, 0), .070, .46, 4)[1:], wide, "hair", .40, hanging(u), U((0, -.10, 1.05)), lambda u_: min(1, .04 + 2.6 * u_) * (1 - max(0, (u_ - .55) / .45) ** 1.5), 20 if LOW else 32)
# the wide curls at her sides that spread out, as on the card
for s in (1, -1):
    u = .02 if s < 0 else .98
    for i, (above, path, wide) in enumerate((((.05, .16, .28), ((.150, .150, 1.250), (.196, .155, 1.130), (.246, .155, 1.030), (.276, .150, .950), (.330, .145, .900)), .024),
                                      ((.05, .20, .36, .48), ((.190, .185, 1.090), (.205, .190, .930), (.250, .185, .790), (.280, .180, .690), (.338, .175, .635)), .028),
                                      ((.05, .22, .40, .52), ((.150, .220, .900), (.148, .240, .730), (.182, .240, .590), (.222, .230, .510), (.280, .225, .478)), .030))):
        lock([mane(.06 if s < 0 else .94, v, -.004) for v in above] + [U((s * x, y, z)) for x, y, z in path], wide, "hair" if i != 1 else "deep", .24, hanging(u), U((0, -.10, 1.05)), taper, 18 if LOW else 28)
# the crown: a flat strand at each side between the fringe and the long hair
for i, az in enumerate((70, 92, 268, 290)):
    first = len(V); lock([skull(deg(az), deg(84 + (max(4, math.degrees(line(deg(az if az <= 180 else az - 360))) + 8) - 84) * t), .0045 + .0060 * math.sin(math.pi * t) ** .6) for t in np.linspace(0, 1, 7)], .036, "hair", .12, shape=lambda u: math.sin(math.pi * min(1, .05 + .93 * u)) ** .8, n=10)
    shade(first, 10, 8, lambda u, g: max(0, .60 + .30 * math.exp(-((u - .48) / .13) ** 2) * (math.sin(g) > .3) - .30 * max(0, math.cos(g) + .2) ** .9 - .12 * u))

# fringe as on the card: from a parting a little to her right long strands sweep to her left; to the right only two, so that the lily and the ear lie free.
FR = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2")]
for pts, wide, lift, dark, side, i in (
    (((-14, 1.704), (24, 1.694), (56, 1.655), (78, 1.592), (90, 1.525), (94, 1.470)), .030, .017, .02, -1, 2),
    (((-13, 1.706), (16, 1.690), (42, 1.650), (60, 1.590), (68, 1.512)), .034, .0130, 0, -1, 2),
    (((-13, 1.706), (10, 1.686), (30, 1.644), (44, 1.590), (50, 1.535)), .034, .0092, .03, -1, 2),
    (((-13, 1.706), (4, 1.682), (18, 1.640), (28, 1.594), (32, 1.553)), .034, .0058, 0, -1, 2),
    (((-14, 1.704), (-3, 1.674), (6, 1.630), (12, 1.586), (13, 1.545)), .031, .0028, .03, -1, 1),
    (((-15, 1.702), (-11, 1.668), (-6, 1.622), (-4, 1.574), (-5, 1.528)), .025, .0092, 0, 1, 1),
    (((-16, 1.704), (-26, 1.678), (-38, 1.640), (-48, 1.600), (-54, 1.568)), .029, .010, 0, 1, 0),
    (((-15, 1.704), (-40, 1.686), (-62, 1.642), (-76, 1.580), (-84, 1.525)), .032, .018, 0, 1, 0), (((-14, 1.706), (-34, 1.688), (-52, 1.654), (-65, 1.606), (-71, 1.548)), .029, .014, .03, 1, 0)):
    sweep(pts, wide, FR[i], lift, end=.0005, dark=dark, side=side)
# the long strands before the ears: behind the cheek, forward only under the chin, ending in a wave
fall = lambda u: min(1, .04 + 2.6 * u) * (1 - max(0, (u - .40) / .60) ** 1.35)
for s, k in ((1, "L"), (-1, "R")):
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name])
    lock([skull(s * deg(58), deg(46), -.010), skull(s * deg(74), deg(22), .014), U((s * .136, -.018, 1.545)), U((s * .140, -.012, 1.490)), U((s * .130, -.028, 1.430)), U((s * .108, -.068, 1.375)), U((s * .098, -.080, 1.320)), U((s * .092, -.096, 1.262)), U((s * .114, -.090, 1.232))], .016, weight=w, shape=fall, n=18 if LOW else 26)
    lock([skull(s * deg(80), deg(36), -.010), skull(s * deg(86), deg(12), .012), U((s * .142, .006, 1.520)), U((s * .130, -.004, 1.440)), U((s * .140, -.026, 1.370)), U((s * .158, -.030, 1.335))], .014, "deep", weight=w, shape=fall)

# ---------------------------------------------------------------- white lilies with gold stamens and a blue bow over her right ear
OUT = U((-.84, -.36, .40)).normalized()
def lily(c, long_, turn_):
    global WHOLE
    flower(c, OUT, 6, long_, long_ * .25, "petal", HEADW, curl=.55, turn_=turn_); ea = OUT.cross(U((0, 0, 1))).normalized(); eb = ea.cross(OUT).normalized(); WHOLE = True
    for i in range(3):
        a = turn_ + .5 + math.tau * i / 3; tip = c + (ea * math.cos(a) + eb * math.sin(a)) * long_ * .34 + OUT * long_ * .66
        tube([c + OUT * .004, c.lerp(tip, .5) + OUT * long_ * .14, tip], lambda t: .0020, "gold", HEADW, sides=3); ball(tip, (.0030,) * 3, "gold", HEADW, n=6, m=5)
    WHOLE = False
lily(LILY + OUT * .003, .066, .3)
lily(LILY + U((.004, -.014, -.052)) + OUT * .002, .044, 1.1)
bow(KNOT, (0, 1, .25), (0, 0, 1), OUT, .058, .022, .012, "blue", HEADW)
for i in range(2):
    name = f"Ribbon_lily_{i}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .009 + .006 * u, (-1, 0, 0), "blue", there(along(name, pts), None))

# ---------------------------------------------------------------- rapier: silver blue, a hilt of swept loops with a small white flower, a long thin blade
RW = rigid("Rapier")
def pole(h, x=0, z=0): return RAPIER + BLADE * h + U((x, 0, z))
def turned(hs, colour, n=8):
    loft([[pole(h, r * math.cos(a), r * math.sin(a)) for a in np.linspace(0, math.tau, n, False)] for h, r in hs], colour, RW)
WHOLE = True
turned([(-.112, .0015), (-.096, .013), (-.082, .009), (-.072, .013)], "silver", 6)                 # pommel
turned([(-.074, .0105), (.0, .0120), (.052, .0105)], "steel")                                        # grip
if not LOW:
    for h in np.linspace(-.056, .034, 6): tube([pole(h + .006 * math.sin(a), .0128 * math.cos(a), .0128 * math.sin(a)) for a in np.linspace(0, math.tau, 12, False)], .0030, "silver", RW, sides=4, closed=True)
turned([(.050, .012), (.058, .020), (.072, .016), (.084, .009)], "silver")
# the cross bar with curled ends, up and down
for s in (1, -1): tube([pole(.060), pole(.062, 0, s * .040), pole(.070, -.004, s * .068), pole(.090, -.008, s * .080), pole(.102, -.008, s * .068), pole(.093, -.008, s * .060)], .0056, "silver", RW, sides=6)
# the loops over the knuckles, which lie on the outer side of the fist
for dz, far, high in ((0, -.078, -.038), (1, -.060, .034)):
    tube([pole(.060), pole(.050, far * .72, high * .60), pole(.008, far, high), pole(-.045, far * .80, high * .70), pole(-.082, -.010, .002 * dz)], .0042, "silver", RW, sides=6)
for h, r in ((.100, .030), (.072, .044)):
    tube([pole(h + .010 * math.cos(a), r * math.cos(a), r * math.sin(a)) for a in np.linspace(0, math.tau, 24, False)], .0040, "silver", RW, sides=6, closed=True)
jewel(pole(.064, 0, 0) + U((-.020, 0, 0)), .012, .020, .006, "pearl", there(RW, None))
flower(pole(.074, -.016, .040), (-.55, -.2, .8), 5, .030, .010, "petal", RW, curl=.25)
ball(pole(.074, -.019, .045), (.006,) * 3, "gold", RW, n=6, m=5)
WHOLE = False
def section(h, w, t): return [pole(h, 0, w), pole(h, t, 0), pole(h, 0, -w), pole(h, -t, 0)]
loft([section(h, w, t) for h, w, t in ((.075, .0120, .0058), (.20, .0100, .0052), (.55, .0085, .0046), (.82, .0064, .0038), (.90, .0006, .0006))], "silver", RW)
