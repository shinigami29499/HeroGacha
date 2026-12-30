"""lielle_parts.py: clothes, hair, lily, ribbons and rapier of Lielle. Run by make_lielle.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Heights of the grown body: chin 1.45, collar 1.43 to 1.36, sash 1.07 to 1.02, hems of the skirt .90 to .73, stockings up to .70, white strap shoes."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 28 if LOW else 40; ANGLES = np.linspace(0, math.tau, ROUND, False)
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
for z in (1.190, 1.148, 1.106):
    for s in (1, -1): jewel(front(s * .030, z, .0085), .0085, .0155, .006, "steel", there(trunk, "trunk"))          # two rows of cut stones (sheet)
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
    return U((p.x * mix(t, .915, .95), .012 + (p.y - .012) * mix(t, .93, .95), top + (low - top) * t))          # at the waist as slim as the trunk of FORM 2
def on_skirt(a, z):
    """Weights of a point of the skirt: the trunk at the top, further down the two nearest of ten chains."""
    d = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); own = step(.05, .26, d); p = skirt(a, z)
    w = {n: x * (1 - own) for n, x in trunk(p).items()}; c = (a / math.tau * SKC) % SKC; i = int(c); f = c - i; r = d * (SKR - 1) - .5; j = max(0, min(SKR - 2, math.floor(r))); g = min(1, max(0, r - j)); n = min(SKR - 2, j + 1)
    for chain_, x in ((i, 1 - f), ((i + 1) % SKC, f)):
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
    ring(outer, under, [colour] * (len(ts) - 1) + [colour] + [inner] * 5, ties)
    for i, t in enumerate(ts):                             # painted folds: light on the ridges, shade in the valleys and under the layer above
        for j, a in enumerate(SA): TONE[first + i * len(SA) + j] = max(0, min(1, .66 + .42 * math.cos(FOLDS * a + .5) * min(1, .35 + t) - .45 * max(0, 1 - t / .30)))
    for i in range(len(under) * len(SA)): TONE[first + len(ts) * len(SA) + i] = .06
def lace_dot(a, z, off, wide, high):
    """A small diamond of the lace, lying on the cloth of the skirt."""
    global WHOLE
    p = skirt(a, z, off); side = skirt(a + .02, z, off) - p; side.normalize(); up = skirt(a, z + .012, off) - p; up.normalize(); out = side.cross(up)
    if out.dot(U((math.sin(a), -math.cos(a), 0))) < 0: out = -out; side = -side
    p = p + out * .0022; ties_region[0] = small_skirt; face0 = len(F); old, WHOLE = WHOLE, True; add([p + up * high, p + side * wide, p - up * high, p - side * wide], [(0, 3, 2, 1)], "pale" if off < .012 else "steel", lambda q: on_skirt(a, z)); WHOLE = old; FLAT.update(range(face0, len(F)))
# three short ruffled layers, level all round (owner's sheet of 31 December): pale blue under, two white over it, the top one higher on her left
for off, hem, colour, bows, deep, rows in ((.000, lambda a: .752, "pale", 13, .018, 7), (.009, lambda a: .815 + .008 * math.sin(a), "white", 10, .026, 6), (.018, lambda a: .902 + .034 * math.sin(a), "white", 8, .030, 5)):
    layer(off, hem, colour, "pale", bows, deep, rows if LOW else rows + 3)
    for i in range(bows * 2):
        a = -math.pi + math.tau * (i + .5) / (bows * 2); z = hem(a) - deep * wave(a, bows)
        lace_dot(a, z + .020, off + .0050, .0048, .0075)
# short white trousers under the skirt
def hoop(s, z, x, rx, ry): return [U((s * x + rx * math.cos(a), .002 + ry * math.sin(a), z)) for a in np.linspace(0, math.tau, 24, False)]
loft([[around(z, a, -.002) for a in ANGLES] for z in (1.03, 1.0, .96, .92, .88, .85, .83)], "white", pelvis)
for s in (1, -1): loft([hoop(s, *r) for r in ((.90, .066, .062, .078), (.86, .075, .062, .080), (.82, .082, .057, .075))], "white", pelvis)

# ---------------------------------------------------------------- broad blue sash, its bow on her left hip
AS = np.linspace(-math.pi, math.pi, 40 if LOW else 64, False)
def belt(a, dz, off): z = sash_z(a) + dz; return skirt(a, z, off) if z < SKTOP else around(z, a, off + .006)
def sash_ring():
    rows = (.028, .016, .0, -.016, -.028); outer = [[belt(a, d, .027) for a in AS] for d in rows]; inner = [[belt(a, d, .014) for a in AS] for d in reversed(rows)]
    ties_region[0] = small_skirt; ring(outer, inner, ["blue"] * 10, [trunk(p) for r in outer + inner for p in r])
sash_ring()
at = belt(BOW, 0, .036); out = U((math.sin(BOW), -math.cos(BOW), 0))
bow(at, out.cross(U((0, 0, -1))) + U((0, 0, .25)), (0, 0, 1), out, .056, .020, .011, "blue", there(trunk, small_skirt))
for i in range(2):
    name = f"Ribbon_sash_{i}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .010 + .008 * u, out, "blue", there(along(name, pts), small_skirt))

at = belt(BACKBOW, -.014, .050); out = U((math.sin(BACKBOW), -math.cos(BACKBOW), 0))
bow(at, out.cross(U((0, 0, -1))), (0, 0, 1), out, .082, .030, .015, "blue", there(trunk, "trunk"))
for i in range(2):
    name = f"Ribbon_back_{i}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .013 + .010 * u, out, "blue", there(along(name, pts), small_skirt))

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
        own = step(.50, .92, v); u = a / math.tau * 6; c = int(u) % 6; f = u - int(u); r = (v - .58) / .14 - .5; j = max(0, min(2, math.floor(r))); g = min(1, max(0, r - j)); n = min(2, j + 1)
        out_ = {m: x * (1 - own) for m, x in w(p).items()}
        for i, x in ((c, 1 - f), ((c + 1) % 6, f)):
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

# ---------------------------------------------------------------- legs: bare above, white stockings with a cut lace top, white shoes with a strap
def limb(s, z, a, off):
    off -= .010 * step(.72, .84, z)                        # slim under the skirt
    x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); A = np.linspace(-math.pi, math.pi, 20 if LOW else 30, False)
    loft([[limb(s, z, a, 0) for a in A] for z in np.linspace(.84, .66, 8)], "skin", w, "SKIN")
    lip = lambda a, z, off: limb(s, z + .009 * wave(a, 12), a, off)
    bands([[lip(a, .690, -.001) for a in A], [lip(a, .692, .0042) for a in A], [limb(s, .662, a, .0042) for a in A], [limb(s, .655, a, .0026) for a in A]]
          + [[limb(s, z, a, .0022) for a in A] for z in np.r_[np.linspace(.62, .52, 4), np.linspace(.49, .43, 4), np.linspace(.39, .14, 7), .11, .085]], ["pale", "lace", "pale"] + ["white"] * 17, w)
    if not LOW:
        for i in range(10): jewel(limb(s, .676, -math.pi + math.tau * (i + .5) / 10, .006), .006, .008, .002, "pale", there(w, "leg"))
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    def hoop2(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    foot = [(.066, .016, .050, .100), (.058, .027, .040, .122), (.036, .032, .034, .128), (.010, .032, .028, .108), (-.016, .033, .020, .082), (-.040, .034, .012, .066), (-.064, .034, .007, .055), (-.088, .030, .005, .044), (-.106, .019, .006, .033), (-.117, .006, .012, .025)]
    loft([hoop2(*r) for r in foot], "white", fw)          # the foot in its stocking
    # a low white shoe: high at the heel, cut low over the instep, round at the toe, with one strap
    shoe = [(.074, .019, .044, .092), (.064, .031, .036, .090), (.040, .037, .030, .066), (.012, .037, .022, .046), (-.016, .037, .014, .040), (-.040, .038, .008, .046), (-.064, .038, .003, .061), (-.088, .034, .002, .050), (-.108, .023, .003, .039), (-.122, .008, .009, .029)]
    loft([hoop2(*r) for r in shoe], "white", fw)
    half = lambda y: float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))
    def block(ys, z0, z1, narrow=.95, colour="steel"):
        loft([[U((s * X + sx * (half(y) * narrow), y, z)) for sx, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z in (z0, (z0 + z1) / 2, z1)], colour, fw)
    block((.036, .050, .066, .074), 0, .044, .80, "pale")                                              # the heel
    block((-.030, -.052, -.074, -.094, -.110, -.119), 0, .006, 1.02)                                   # the thin sole under the toe
    strap = lambda y, high, wide: [U((s * X + wide * math.cos(t), y, .030 + (high - .030) * math.sin(t) ** .6)) for t in np.linspace(0, math.pi, 9)]
    WHOLE = True
    tube(strap(-.022, .090, .041), .0072, "steel", fw, sides=5)
    tube([U((s * X + .033 * math.cos(t), .050 - .006 * math.sin(t), .088)) for t in np.linspace(0, math.tau, 14, False)], .0030, "pale", fw, sides=4, closed=True)   # the top edge at the heel
    tube([U((s * X + half(y) * side_ * .98, y, float(np.interp(-y, [-r[0] for r in shoe], [r[3] for r in shoe])))) for side_, ys in ((1, (.05, .02, -.02, -.05, -.07)), (-1, (-.07, -.05, -.02, .02, .05))) for y in ys], .0030, "pale", fw, sides=4, closed=True)
    ball((s * (X + .040), -.022, .052), (.0055,) * 3, "silver", fw, n=8, m=6)
    WHOLE = False

# ---------------------------------------------------------------- hair
def line(az):
    return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
M_ = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, M_, False)
loft([[skull(az, line(az), -.016) for az in A]] + [[skull(az, line(az) + (deg(85) - line(az)) * t, .004) for az in A] for t in np.linspace(0, 1, 11)], "hair", HEADW, "HAIR")

# the long hair behind her: one soft mass of waves, as on the sheet, with broad locks on it that follow the same waves
ZS = [mane(.5, v).z for v in MANE]
MAIN = sorted((u, k) for k, u in SIDE.items())
ALL = sorted(MAIN + [(u, k) for k, (_, u) in BESIDE.items()])          # across the hair: place and name
def on_mane(p, u):
    """Weights of the long hair: the head at the top, then the one root bone, then the two nearest of three chains; the tips follow the two nearest of nine."""
    z = p.z; t = float(np.interp(-z, [-q for q in ZS], range(len(ZS)))) - .5; i = max(0, min(len(ZS) - 2, math.floor(t))); y = min(1, max(0, t - i)); n = min(len(ZS) - 2, i + 1)
    h = step(ZS[0] - .10, ZS[0] + .03, z); w = {"J_Bip_C_Head": h}
    for row, g in ((i, 1 - y), (n, y)):
        if row == 0: w["Hair_tail_0"] = w.get("Hair_tail_0", 0) + g * (1 - h); continue
        those = MAIN if row < TIPS else ALL; c = max(0, min(len(those) - 2, sum(1 for q in those if q[0] <= u) - 1)); x = min(1, max(0, (u - those[c][0]) / (those[c + 1][0] - those[c][0])))
        for (_, k), q in ((those[c], 1 - x), (those[c + 1], x)):
            name = f"Hair_tail_{k}_{row - TIPS}" if k in BESIDE else f"Hair_tail_{k}_{row - 1}"; w[name] = w.get(name, 0) + q * g * (1 - h)
    return best4(w)
def mantle(off, long_, colour, cols, rows):
    ends = lambda u: (.90 + .10 * math.sin(math.pi * u) ** .7 + .030 * math.cos(u * 22)) * long_
    us = sorted({round(float(x), 4) for x in np.linspace(0, 1, cols)}); g = [[(u, ends(u) * t) for u in us] for t in np.r_[np.linspace(0, .24, 9), np.linspace(.24, 1, rows - 6)[1:]]]
    pts = [[(fall_ if colour == "hair" else mane)(u, max(v, 0 if colour == "hair" else .03), off) + U((0, .010 * math.cos(u * 25 + 2 * math.sin(v * 9)) * step(.15, .5, v), 0)) for u, v in r] for r in g]; G = np.array([[tuple(p) for p in r] for r in pts]); R, N = G.shape[:2]
    nrm = np.cross(np.gradient(G, axis=1), np.gradient(G, axis=0)); nrm /= np.linalg.norm(nrm, axis=2, keepdims=True) + 1e-9; nrm *= 1 if nrm[R // 2, N // 2, 1] > 0 else -1
    fat = np.array([[.016 * (1 - .8 * t) * (.25 + .75 * min(1, t * 6)) for _ in us] for t in np.linspace(0, 1, R)])[..., None]; v_ = list(G.reshape(-1, 3)) + list((G - nrm * fat).reshape(-1, 3)); o = R * N; f = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]
    flat = [u for r in g for u, _ in r]; vs_ = [v for r in g for _, v in r]; it = iter([on_mane(U(p), u) for u, p in zip(flat + flat, v_)]); first = len(V); add(v_, f, colour, lambda p: next(it), "HAIR"); P[-len(v_):] = [None] * len(v_)
    if len(V) == first + len(v_):          # painted waves: light on each crest, shade under it
        for j, (u, v) in enumerate(zip(flat, vs_)): TONE[first + j] = .76 + .24 * math.sin(v * WAVES + u * 5 + 1.2) * step(.20, .45, v) - .05 * math.cos(u * 25) ** 2; TONE[first + o + j] = .14
mantle(-.004, .96, "hair", 34 if LOW else 56, 24 if LOW else 34)
mantle(-.028, 1.0, "deep", 24 if LOW else 36, 14 if LOW else 20)
def hanging(u):
    f = lambda p: on_mane(U(p), u); f.region = None; return f
def curl(p, way, r, turns=.62, n=5):
    """The end of a lock that rolls outwards and up."""
    way = U(way).normalized(); return [U(p) + way * r * math.sin(a) + U((0, 0, -r * (1 - math.cos(a)) * .9 * (1 if a < math.pi / 2 else .75))) for a in np.linspace(.35, math.tau * turns, n)]
soft = lambda u: min(1, .06 + 2.4 * u) * (1 - max(0, (u - .62) / .38) ** 1.6)
def wavy(u, v0, v1, off, swing, lag=0):
    """A lock that runs down the hair in its waves."""
    return [fall_(u, v0 + (v1 - v0) * t, off * step(0, .25, t) - .012 * (1 - step(0, .18, t))) + U((.9 * swing * math.sin((v0 + (v1 - v0) * t) * WAVES + u * 5 + lag) * step(.15, .45, t), .012 * math.cos((v0 + (v1 - v0) * t) * WAVES + u * 3 + lag) * step(.2, .5, t), 0)) for t in np.linspace(0, 1, 17)]
#          across, from, to, half width, depth, how far it waves, which way its tip rolls
for i, (u, v0, v1, wide, off, swing, roll) in enumerate(((.03, .03, .88, .034, .006, .022, -1), (.15, .02, .99, .048, .012, .024, -.6), (.28, .04, .92, .040, .022, .028, .5), (.40, .02, 1.04, .050, .014, .022, -.4),
        (.52, .10, .95, .042, .026, .030, .5), (.63, .02, 1.05, .050, .014, .022, .4), (.75, .06, .90, .040, .023, .028, -.5), (.86, .02, .99, .048, .012, .024, .6), (.97, .03, .88, .034, .006, .022, 1))):
    p = wavy(u, v0, v1, off, swing, i * .5)
    lock(p + curl(p[-1], (roll, .5, 0), .026, .46, 5)[1:], wide, "hair", .36, hanging(u), U((0, -.10, 1.05)), soft, 24 if LOW else 40)
# thin loose strands that lift from the mass, as on the card
for i, (u, v0, v1, off) in enumerate(((.09, .20, .97, .034), (.34, .30, .90, .040), (.69, .28, .99, .040), (.92, .18, .86, .034))):
    p = wavy(u, v0, v1, off, .040, 1.6 + i)
    lock(p + curl(p[-1], (1 if u > .5 else -1, .4, 0), .022, .50, 5)[1:], .011, "deep" if i % 2 else "hair", .40, hanging(u), U((0, -.10, 1.05)), soft, 20 if LOW else 32)
# strands on the inner side, towards her back: when she lies on the ground one looks at it
for i, (u, v0, v1, wide, beat) in enumerate(((.10, .08, .86, .046, .4), (.30, .24, .98, .050, 1.9), (.50, .10, 1.0, .052, 3.1), (.70, .24, .98, .050, 4.6), (.90, .08, .86, .046, .9))):
    p = [mane(u, v0 + (v1 - v0) * t, -.030 - .013 * (1 - .8 * t)) for t in np.linspace(0, 1, 11)]
    lock(p, wide, "hair" if i % 2 else "deep", .14, hanging(u), U((0, 1.6, 1.05)), lambda u_: min(1, .10 + 3 * u_) * (1 - max(0, (u_ - .70) / .30) ** 1.5), 12 if LOW else 22)
# the crown: a flat strand at each side between the fringe and the long hair
for i, az in enumerate((70, 92, 268, 290)):
    first = len(V); lock([skull(deg(az), deg(84 + (max(4, math.degrees(line(deg(az if az <= 180 else az - 360))) + 8) - 84) * t), .0045 + .0060 * math.sin(math.pi * t) ** .6) for t in np.linspace(0, 1, 7)], .036, "hair", .12, shape=lambda u: math.sin(math.pi * min(1, .05 + .93 * u)) ** .8, n=10)
    shade(first, 10, 8, lambda u, g: max(0, .60 + .30 * math.exp(-((u - .48) / .13) ** 2) * (math.sin(g) > .3) - .30 * max(0, math.cos(g) + .2) ** .9 - .12 * u))

# fringe as on the card: from a parting a little to her right long strands sweep to her left; to the right only two, so that the lily and the ear lie free.
FR = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2")]
for pts, wide, lift, dark, side, i in (
    (((-14, 1.704), (24, 1.694), (56, 1.660), (78, 1.600), (90, 1.540), (94, 1.490)), .028, .017, .02, -1, 2),
    (((-13, 1.706), (16, 1.692), (42, 1.658), (60, 1.605), (68, 1.540)), .030, .0130, 0, -1, 2),
    (((-13, 1.706), (10, 1.690), (30, 1.655), (44, 1.608), (50, 1.562)), .028, .0092, .03, -1, 2),
    (((-13, 1.706), (4, 1.688), (18, 1.652), (28, 1.615), (33, 1.585)), .027, .0058, 0, -1, 2),
    (((-14, 1.704), (-3, 1.678), (6, 1.642), (12, 1.606), (13, 1.580)), .022, .0028, .03, -1, 1),
    (((-15, 1.702), (-11, 1.668), (-6, 1.625), (-3, 1.585), (-3, 1.548)), .017, .0092, 0, 1, 1),
    (((-16, 1.704), (-26, 1.682), (-38, 1.650), (-48, 1.615), (-54, 1.585)), .024, .010, 0, 1, 0),
    (((-15, 1.704), (-40, 1.686), (-62, 1.642), (-76, 1.580), (-84, 1.525)), .032, .018, 0, 1, 0), (((-14, 1.706), (-34, 1.688), (-52, 1.654), (-65, 1.606), (-71, 1.548)), .029, .014, .03, 1, 0)):
    sweep(pts, wide * 1.3, FR[i], lift, end=.0005, dark=dark, side=side)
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
        a = turn_ + .5 + math.tau * i / 3; tip = c + (ea * math.cos(a) + eb * math.sin(a)) * long_ * .18 + OUT * long_ * .46
        tube([c + OUT * .004, c.lerp(tip, .5) + OUT * long_ * .08, tip], lambda t: .0016, "gold", HEADW, sides=3); ball(tip, (.0026,) * 3, "gold", HEADW, n=6, m=5)
    WHOLE = False
lily(LILY + OUT * .003, .066, .3)
lily(LILY + U((.004, -.014, -.052)) + OUT * .002, .044, 1.1)
bow(KNOT, (0, 1, .25), (0, 0, 1), OUT, .058, .022, .012, "blue", HEADW)
for i in range(2):
    name = f"Ribbon_lily_{i}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .009 + .006 * u, (-1, 0, 0), "blue", there(along(name, pts), None))

# ---------------------------------------------------------------- rapier after her sheet (31 December 2026): a wound grip, a pointed pommel, long pointed quillons, a knuckle bow of three bars, a white lily where they meet, a long blade with a ridge
RW = rigid("Rapier")
def pole(h, x=0, z=0): return RAPIER + BLADE * h + U((x, 0, z))
KNUCK, FACE_ = (-.74, -.67), (-.67, .74)                 # across the blade: to the knuckles of the closed fist, and out of its back, where the lily sits. The bar lies along KNUCK, so that it passes above the wrist.
def hilt(h, k, f=0): return pole(h, KNUCK[0] * k + FACE_[0] * f, KNUCK[1] * k + FACE_[1] * f)          # h along the blade, k to the knuckles, f out of the back of the fist
def turned(hs, colour, n=10):
    loft([[pole(h, r * math.cos(a), r * math.sin(a)) for a in np.linspace(0, math.tau, n, False)] for h, r in hs], colour, RW)
WHOLE = True
turned([(-.136, .0006), (-.124, .0075), (-.112, .0092), (-.103, .0058), (-.098, .0130), (-.092, .0130), (-.087, .0092), (-.080, .0100)], "silver")          # pointed pommel, collar
turned([(-.081, .0100), (-.050, .0128), (-.010, .0132), (.030, .0120), (.054, .0106)], "steel")                 # grip, wound with a silver cord
tube([pole(h, .0136 * math.cos(h * 190), .0136 * math.sin(h * 190)) for h in np.linspace(-.076, .046, 30 if LOW else 70)], .0021, "silver", RW, sides=4)
turned([(.050, .0125), (.058, .0160), (.068, .0150), (.078, .0110)], "silver")
# the cross guard: two long flat quillons with a point at each end, rising a little
for s in (1, -1):
    tube([hilt(*q) for q in ((.062, s * .006), (.059, s * .040), (.061, s * .075), (.068, s * .100), (.076, s * .116))], lambda t: .0072 - .0058 * t ** 2, "silver", RW, sides=8)
    tube([hilt(*q) for q in ((.068, s * .014), (.090, s * .030), (.108, s * .032), (.112, s * .022), (.104, s * .017))], .0036, "silver", RW, sides=6)          # a curl beside the blade
# the knuckle bow: three thin bars in one sweep from the guard towards the pommel, the end rolled outwards
for f, far, end in ((.000, .074, -.108), (.008, .064, -.070), (-.008, .056, -.050)):
    way = ((.058, .022), (.030, far - .010), (-.010, far), (-.050, far - .016), (-.085, far - .036), (end, .030 if end < -.09 else .016))
    tube([hilt(h, k, f) for h, k in way] + ([hilt(-.122, .034, f), hilt(-.118, .044, f)] if end < -.09 else []), .0034, "silver", RW, sides=6)
# the lily: six pointed petals, open towards whoever looks at the back of her hand, one on the other side too, so that it shows whichever way she faces
for side_, long_ in ((1, .052), (-1, .046)):
    c = hilt(.064, 0, side_ * .0155); out = hilt(.064, 0, side_) - hilt(.064, 0, 0)
    flower(c, out, 6, long_, long_ * .22, "petal", RW, curl=.35, turn_=0); ball(c + out * .008, (.0050,) * 3, "pearl", RW, n=6, m=5)
WHOLE = False
def section(h, w, t): return [pole(h, 0, w), pole(h, t, 0), pole(h, 0, -w), pole(h, -t, 0)]
first = len(V); loft([section(h, w, t) for h, w, t in ((.070, .0135, .0064), (.108, .0120, .0064), (.130, .0180, .0062), (.146, .0112, .0060), (.20, .0104, .0056), (.55, .0088, .0048), (.82, .0066, .0040), (.90, .0006, .0006))], "silver", RW)
if len(V) > first: tone(first, [4] * 7, lambda i, u: (.62, .95, .30, .70)[int(u * 4 + .5) % 4])          # its ridge parts a light half from a dark one
