"""red_parts.py : clothes, armour and hair of the hero. Run by make_red.py, twice: LOW = False for the full body, LOW = True for the simple one shown in fights."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
# ---------------------------------------------------------------- trunk: TRUNK, around() and front() stand in make_red.py
# Folds of cloth: lines on a surface (sideways, up; metres), each a soft ridge with a valley at one side; the same numbers move the cloth and paint its light.
def folds(lines, x, z):
    h = 0
    for (x0, z0), (x1, z1), wide, high in lines:
        wide *= 1.5 if LOW else 1          # fewer corners in the fight: broader folds
        dx, dz = x1 - x0, z1 - z0; n = math.hypot(dx, dz); t = ((x - x0) * dx + (z - z0) * dz) / n / n; d = ((x - x0) * dz - (z - z0) * dx) / n
        if -.15 < t < 1.15: h += high * math.sin(math.pi * min(1, max(0, (t + .15) / 1.3))) ** .8 * (math.exp(-(d / wide) ** 2) - .85 * math.exp(-((d - 1.7 * wide) / wide) ** 2))
    return max(-1, min(1, h))
def lit(first, values, base=.52, deep=.34, high=.30):
    """Paints the folds: values, one for every corner from first on."""
    if len(V) > first: TONE.update({first + i: max(0, min(1, base + (high if h > 0 else deep) * h)) for i, h in enumerate(values)})
both_sides = lambda lines: lines + [((-a[0], a[1]), (-b[0], b[1]), w, h) for a, b, w, h in lines]
VEST = both_sides([((.118, 1.292), (.040, 1.262), .0065, .8), ((.126, 1.272), (.062, 1.232), .0060, .7), ((.036, 1.222), (.026, 1.160), .0060, .9), ((.066, 1.218), (.050, 1.158), .0060, .9), ((.098, 1.214), (.078, 1.158), .0065, .9), ((.140, 1.218), (.112, 1.158), .0070, .8),
                   ((.205, 1.262), (.150, 1.200), .0080, .8), ((.265, 1.240), (.215, 1.165), .0085, .8), ((.300, 1.200), (.275, 1.158), .0070, .7), ((.052, 1.345), (.074, 1.300), .0055, .6)])
SHORTS = both_sides([((.008, .868), (.058, .905), .0060, .9), ((.010, .852), (.082, .872), .0060, .9), ((.014, .892), (.044, .945), .0065, .6), ((.150, .960), (.128, .880), .0080, .6), ((.215, .930), (.190, .850), .0080, .7), ((.330, .880), (.262, .858), .0070, .8), ((.325, .905), (.250, .900), .0070, .6)])
across = lambda a: ((a + math.pi) % math.tau - math.pi) * .125                     # how far round the trunk from the middle of the front

ROUND = 56 if LOW else 96                              # the same corners on every layer of the trunk, so none looks through another
ANGLES = np.linspace(0, math.tau, ROUND, False)
def wrap(top, bottom, off, colour, weight=trunk, rows=5, n=ROUND):
    A = np.linspace(-math.pi, math.pi, n, False)
    outer = [[around(top(a) + (bottom(a) - top(a)) * t, a, off) for a in A] for t in np.linspace(0, 1, rows)]
    inner = [[around(top(a) + (bottom(a) - top(a)) * t, a, off - .006) for a in A] for t in np.linspace(1, 0, rows)]
    r = outer + inner; k = len(r)
    v = [p for q in r for p in q]
    add(v, [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, weight)
def cord(z, off, r, colour, weight=trunk, n=ROUND): tube([around(z(a), a, off) for a in np.linspace(-math.pi, math.pi, n, False)], r, colour, weight, sides=5, closed=True)

ZV = (1.0, 1.06, 1.12, *np.arange(1.144, 1.36, .013), 1.366, 1.38) if LOW else (1.0, 1.06, 1.12, *np.arange(1.144, 1.372, .0075), 1.38)
fold = [folds(VEST, across(a), z) for z in ZV for a in ANGLES]; first = len(V); loft([[around(z, a, .0026 * fold[j * ROUND + i]) for i, a in enumerate(ANGLES)] for j, z in enumerate(ZV)], "vest", trunk); lit(first, fold)
# shorts
ZS = (1.05, *np.arange(1.0, .829, -.0142)) if LOW else (1.05, 1.02, *np.arange(1.0, .829, -.0085))
fold = [folds(SHORTS, across(a), z) for z in ZS for a in ANGLES]; first = len(V); loft([[around(z, a, .0030 * fold[j * ROUND + i]) for i, a in enumerate(ANGLES)] for j, z in enumerate(ZS)], "shorts", pelvis); lit(first, fold)
for s in (1, -1):
    rings = [(.90, .066, .070, .086), (.85, .077, .072, .096), (.82, .080, .076, .098), (.79, .084, .079, .097), (.775, .085, .080, .097)]
    def hoop(z, x, rx, ry, off=0): return [Vector((s * x + (rx + off) * math.cos(a), .002 + (ry + off) * math.sin(a), z)) for a in np.linspace(0, math.tau, 24, False)]
    loft([hoop(*r) for r in rings], "shorts", pelvis)
    loft([hoop(.797, .083, .079, .097, -.002), hoop(.797, .083, .079, .097, .0045), hoop(.774, .085, .080, .097, .0045), hoop(.774, .085, .080, .097, -.002)], "shorts", pelvis)
tube([front(0, z, .001) for z in np.linspace(.965, .835, 6)], .0016, "dark", pelvis, sides=4)

# corset of red-brown leather with three belts, close to the waist, no gold on it
peak = lambda a, w: math.exp(-(a / w) ** 2)
top = lambda a: 1.158 - .024 * peak(a + .10, .15) + .006 * peak(abs(a) - .6, .3)
low = lambda a: .996 - .006 * peak(a, .5)
wrap(top, low, .0085, "brown", rows=8); cord(top, .009, .0032, "dark")
for z, half, tilt, bx in ((1.116, .0140, .006, -.030), (1.068, .0145, -.005, -.020), (1.016, .0175, .004, -.028)):
    m_ = lambda a: z + tilt * math.sin(a)
    wrap(lambda a: m_(a) + half, lambda a: m_(a) - half, .0150, "tan", rows=3)
    WHOLE = True; p = front(bx, m_(bx / .11), .0185); box(p, (.052, .009, half * 2.7), "metal", trunk); box(p + Vector((.001, -.0035, 0)), (.028, .007, half * 1.6), "dark", trunk); box(p + Vector((.008, -.007, 0)), (.034, .005, .0065), "metal", trunk); box(p + Vector((.046, -.001, 0)), (.040, .006, half * 1.5), "brown", trunk); WHOLE = False
    if not LOW:
        for i in range(4): ball(front(bx + .040 + .017 * i, m_((bx + .040 + .017 * i) / .11), .0155), (.0022, .0014, .0022), "dark", trunk, n=8, m=5)

# the vest closes with a line of gold from the collar to her right side, vines of gold beside it
def drawn_on(points, r, colour, off=.002, n=20): tube([front(x, z, off) for x, _, z in eased([(x, 0, z) for x, z in points], n)], r, colour, trunk, sides=5)
drawn_on([(.002, 1.384), (-.010, 1.352), (-.040, 1.318), (-.082, 1.286), (-.116, 1.246), (-.126, 1.200)], .0060, "gold")
# One connected ornament under the collar, as on her card (Design lead, 30 December 2026: the loose vines read as letters "C"): a stem, pairs of curls that grow out of it, mirrored, and a tie over to the closing line.
for path, r in ((((-.004, 1.366), (-.022, 1.352), (-.030, 1.336), (-.020, 1.328), (-.012, 1.337)), .0034),
                (((-.040, 1.318), (-.026, 1.300), (-.008, 1.292), (.004, 1.304), (-.006, 1.312)), .0036),
                (((-.040, 1.318), (-.056, 1.336), (-.076, 1.334), (-.078, 1.320), (-.066, 1.316)), .0034),
                (((-.066, 1.299), (-.052, 1.278), (-.030, 1.272), (-.022, 1.286), (-.034, 1.292)), .0036),
                (((-.082, 1.286), (-.102, 1.298), (-.120, 1.290), (-.114, 1.278)), .0032),
                (((-.100, 1.266), (-.086, 1.246), (-.064, 1.244), (-.060, 1.256)), .0032),
                (((-.116, 1.246), (-.132, 1.250), (-.136, 1.236)), .0028)):
    drawn_on(path, r, "gold", .0028, 26)

# harness: a leather strap over each shoulder, from the corset in front to the corset behind; a buckle on her left
def strap(path, wide, off, colour, n=30, thick=.0040):
    q = np.array(path, float); t_ = np.linspace(0, len(q) - 1, n); q = np.stack([np.interp(t_, range(len(q)), q[:, k]) for k in (0, 1)], 1); g = []
    for _ in range(4): q[1:-1] = (q[:-2] + q[1:-1] * 2 + q[2:]) / 4
    P_ = [around(z, a, off) for z, a in q]
    for i, (z, a) in enumerate(q):
        d = (P_[min(i + 1, n - 1)] - P_[max(i - 1, 0)]).normalized(); out = (around(z, a + .02, off) - around(z, a - .02, off)).cross(around(z + .003, a, off) - around(z - .003, a, off)).normalized(); side_ = d.cross(out).normalized(); g.append([P_[i] + side_ * wide * u for u in (-1, -.4, .4, 1)])
    slab(g, thick, colour, trunk, edge="dark", edge_r=.0030); return P_
for s in (1, -1):
    way = [(z, s * a) for z, a in ((1.140, 1.12), (1.200, 1.02), (1.260, .82), (1.310, .72), (1.342, .88), (1.360, 1.35), (1.360, 1.80), (1.345, 2.20), (1.305, 2.45), (1.235, 2.62), (1.150, 2.72))]
    strap(way, .0135, .0085, "brown", 18 if LOW else 34)
    if s > 0:
        for z, a in ((1.262, .82),): WHOLE = True; p = around(z, a, .0125); turn = Matrix.Rotation(.62, 3, "Z"); box(p, (.036, .007, .024), "metal", trunk, turn); box(p + turn @ Vector((0, -.003, 0)), (.022, .006, .013), "dark", trunk, turn); WHOLE = False

# collar: black, high, gold along its edge, a small opening in front
def neck(z, r, a, gap=0): return Vector((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
for s in (1, -1):
    slab([[neck(z - (.014 * peak(a, .30)), r, s * a) for a in np.linspace(.07, math.pi, 14)] for z, r in ((1.426, .0545), (1.41, .0535), (1.39, .056), (1.368, .062))], .005, "vest", trunk, edge="gold", edge_r=.0030)
    if not LOW:
        for a0, z0 in ((.42, 1.402), (.85, 1.404), (1.30, 1.402)): tube([neck(z0 + .009 * math.sin(math.tau * t), .0565 + .0006, s * (a0 + .16 * (t - .5) + .05 * math.cos(math.tau * t))) for t in np.linspace(0, .85, 12)], .0018, "gold", trunk, sides=4)

def wound(point, A_, turns, slant, colour, weight, way=1):
    """Leather wound round a limb: turns that lie over each other, each edge raised and dark under it. point(t, a, off): the limb from its upper end (0) to its lower (1)."""
    n = turns * (4 if LOW else 8) + 1; lies = lambda t, a: (t * turns + slant * way * math.sin(a) + .02) % 1; first = len(V); T_ = np.linspace(0, 1, n)
    loft([[point(t, a, .0036 * (1 - lies(t, a)) ** .7) for a in A_] for t in T_], colour, weight)
    if len(V) > first: tone(first, [len(A_)] * n, lambda i, u: .58 - .46 * step(.70, 1, lies(T_[i], A_[int(round(u * len(A_)))])) + .16 * step(.30, 0, lies(T_[i], A_[int(round(u * len(A_)))])))

# arm holes, shoulders, upper arms, straps, bracers
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    def cuff(x, ry, rz, z=1.329, y=.022, n=20): return [Vector((s * x, y + ry * math.cos(a), z + rz * math.sin(a))) for a in np.linspace(0, math.tau, n, False)]
    # Owner, 28 December 2026: shoulder muscle slightly smaller and more curved: a round cap that tucks in above the arm band.
    # A trained arm: round shoulder muscle that narrows to a point on the upper arm, biceps in front, triceps behind, slim elbow.
    def muscle(x, n=24):
        y0, z0 = .022, float(np.interp(x, [.06, .085, .105, .125, .155], [1.312, 1.318, 1.322, 1.326, 1.329])); hill = lambda mid, wide: math.exp(-((x - mid) / wide) ** 2)
        ry = float(np.interp(x, [.06, .085, .105, .125, .155, .185, .21, .26, .31, .35, .38, .43], [.039, .0405, .0415, .0405, .0370, .0355, .0375, .0355, .0325, .0315, .034, .0335])); rz = ry - float(np.interp(x, [.06, .105, .155, .3], [.004, .002, .001, .001])); ring = []
        for a in np.linspace(0, math.tau, n, False):
            back, up = math.cos(a), math.sin(a)
            r = .0105 * hill(.130, .032) * (.55 + .45 * max(0, up)) + .0120 * hill(.272, .040) * max(0, -back) ** 1.3 + .0115 * hill(.252, .046) * max(0, back * .8 - up * .35) - .0050 * hill(.188, .015) * (1 - .4 * max(0, -up))
            ring.append(Vector((s * x, y0 + (ry + r) * back, z0 + (rz + r) * up)))
        return ring
    loft([muscle(x) for x in (.060, .078, .092, .105, .118, .131, .144, .157, .170, .183, .196, .209, .224, .240, .256, .272, .288, .304, .320, .336, .352, .368, .385, .43)], "skin", w, "SKIN")
    # The armhole of her top (owner, 30 December 2026: "Lin shirt sleeve is bad"): the cloth goes on over the root of the arm and ends in a clean edge, higher on top than under the arm. It takes the weights of the arm, so the arm never comes through it
    # and its round root never lies bare on the shirt in a punch.
    N_ = 24; AROUND = np.linspace(0, math.tau, N_, False); edge_x = lambda a: .112 - .012 * math.sin(a)
    on_arm = lambda x, i: (lambda p: p + (p - Vector((p.x, .022, float(np.interp(abs(p.x), [.06, .085, .105, .125, .155], [1.312, 1.318, 1.322, 1.326, 1.329]))))).normalized() * .0040)(muscle(x, N_)[i])
    loft([[on_arm(.060 + (edge_x(a) - .060) * t, i) for i, a in enumerate(AROUND)] for t in np.linspace(0, 1, 5 if LOW else 9)], "vest", w)
    tube([on_arm(edge_x(a), i) for i, a in enumerate(AROUND)], .0034, "dark", w, sides=6, closed=True)
    def band(x0, x1, r0, r1, colour, trim=None, weight=w):
        loft([cuff(x0, r0 - .008, r0 - .008), cuff(x0, r0, r0), cuff((x0 + x1) / 2, (r0 + r1) / 2, (r0 + r1) / 2), cuff(x1, r1, r1), cuff(x1, r1 - .008, r1 - .008)], colour, weight)
        if trim: [tube(cuff(x, r + .0005, r + .0005), .0026, trim, weight, sides=5, closed=True) for x, r in ((x0, r0), (x1, r1))]
    band(.196, .214, .0438, .0445, "brown", "dark"); band(.222, .240, .0450, .0458, "brown", "dark")          # both arms, as on the sheet
    # bracers: leather wound round the forearm, no plate and no gold, so that the arm stays slim
    fore = rigid(f"J_Bip_{k}_LowerArm"); WA = np.linspace(0, math.tau, 16 if LOW else 26, False)
    wound(lambda t, a, o: Vector((s * (.402 + .176 * t), .022 + (float(np.interp(t, [0, .25, 1], [.0430, .0470, .0345])) + o) * math.cos(a), 1.329 + (float(np.interp(t, [0, .25, 1], [.0430, .0470, .0345])) + o) * math.sin(a))), WA, 2, .22, "stocking", fore, s)
    band(.392, .414, .0450, .0465, "brown", "gold", fore); band(.566, .592, .0375, .0360, "brown", "gold", fore)

# ---------------------------------------------------------------- the coat below the belt, two flaps of leather on it, tassels at their tips
def small_coat(p):
    top_, low_ = small_trunk(U((0, 0, COATTOP))).z, small_leg(U((.09, 0, COATHEM))).z; t = (COATTOP - p.z) / (COATTOP - COATHEM); return U((p.x * .96, .012 + (p.y - .012) * .96, top_ + (low_ - top_) * t))
tie_coat = hang("Skirt", COATU, COATROWS)
def on_coat(u, v, p):
    own = step(.02, .26, v); w = {n: x * (1 - own) for n, x in trunk((p.x, p.y, max(p.z, .90))).items()}
    for n, x in tie_coat(u, (v - .06) / .94).items(): w[n] = w.get(n, 0) + x * own
    return best4(w)
cloth(coat, np.linspace(0, 1, 2 * COATROWS - 1 if LOW else 3 * COATROWS - 2), 30 if LOW else 60, .005, on_coat, "red", "red", small_coat, .024, "gold", (0, .01, .75), lambda u, v: .50 + .34 * math.cos(7 * math.tau * (u - .5)) * min(1, v * 1.6) - .16 * max(0, 1 - v * 5),
      under=lambda u, v: .10 + .34 * v + .16 * v * math.cos(7 * math.tau * (u - .5) + math.pi))          # the lining: deep shade under the belt, lighter to the hem, the folds of the outside turned round
GU, GV = np.linspace(0, 1, 61), np.linspace(-.05, 1.05, 34); GRID = np.array([[tuple(coat(u, max(0, v), .012)) for v in GV] for u in GU])
def lies_on(p):
    """Weights of what lies on the coat: those of the cloth under it."""
    i = int(np.argmin(((GRID - np.array(tuple(p))) ** 2).sum(2))); return on_coat(GU[i // len(GV)], max(0, GV[i % len(GV)]), U(p))
lies_on.region = small_coat
# Two belts slung on the hips, crossing, with a gold plate and a tassel on her left, as on her card (owner, 30 December 2026, on the two wide leather flaps that stood out here: "Not that sleeve the shirt bottom"). They lie close on the body and over the coat where it covers the hips.
def slung(z_, lift, wide, colour):
    A_ = np.linspace(-math.pi, math.pi, 30 if LOW else 60); out = lambda a: .009 + lift + .020 * step(.36, .80, abs(a))
    slab([[around(z_(a) + h, a, out(a)) for a in A_] for h in (wide, 0, -wide)], .0050, colour, pelvis, edge="dark", edge_r=.0030)
slung(lambda a: .974 - .028 * math.sin(a), .004, .0185, "brown")
slung(lambda a: .950 + .026 * math.sin(a), .000, .0150, "tan")
WHOLE = True; q_ = around(.966, -.66, .040); box(q_, (.034, .010, .030), "metal", pelvis, Matrix.Rotation(-.66, 3, "Z")); WHOLE = False
WHOLE = True; at_ = .62; p = around(.958, at_, .040); turn = Matrix.Rotation(at_, 3, "Z"); box(p, (.040, .010, .040), "gold", pelvis, turn); box(p + turn @ Vector((0, -.005, 0)), (.022, .006, .022), "metal", pelvis, turn)
c = p + turn @ Vector((0, -.006, -.028)); ball(c, (.0085,) * 3, "metal", pelvis, n=8, m=5); ball(c + U((0, 0, -.015)), (.0080, .0080, .0095), "gold", pelvis, n=8, m=5)
tube(TASSEL, lambda t: .0070 + .0065 * t, "red", along("Ribbon_tassel", TASSEL), sides=7); WHOLE = False
tube([front(x, z, .004) for x, z in ((-.060, .990), (-.030, .962), (0, .936), (.030, .962), (.060, .990))], .0045, "gold", pelvis, sides=5)          # the point of gold under the belt

# the sash of her sheet: a brown tail that hangs from the belts at her left hip and swings out
def sash(way, wides, name):
    q = eased([tuple(p) for p in way], 18); g = []
    for i in range(len(q)):
        p = Vector(q[i]); d = Vector(q[min(i + 1, len(q) - 1)] - q[max(i - 1, 0)]).normalized(); across_ = d.cross(Vector((p.x, p.y, 0)).normalized()).normalized(); wide = float(np.interp(i / (len(q) - 1), [0, .5, 1], wides))
        g.append([p + across_ * wide * u for u in (-1, -.4, .4, 1)])
    slab(g, .0040, "brown", along(name, way), edge="tan", edge_r=.0030)          # plain: a gold edge and a woven sign on it read as two planks
sash(SASHES[0], (.026, .044, .022), "Ribbon_sash0")
sash(SASHES[1], (.022, .038, .016), "Ribbon_sash1")
# gold on the hem of the coat at her back, curls out of the slit, as on the back view of her sheet
for s_ in (1, -1):
    for path in (((.012, .93), (.035, .80), (.070, .86), (.052, .93), (.038, .89)), ((.020, .955), (.072, .945), (.108, .875), (.090, .84)), ((.108, .875), (.135, .93), (.165, .92))):
        pts = eased([tuple(coat(.5 + s_ * u, v, .018)) for u, v in path], 14); tube([Vector(q) for q in pts], .0030, "gold", lies_on, sides=4)
# gold on the hem of the shorts
for s in (1, -1):
    for path in (((-.9, .800), (-.45, .808), (-.2, .828), (-.45, .838)), ((-.45, .808), (0, .800), (.45, .808), (.7, .826), (.45, .836)), ((0, .800), (.1, .820), (0, .834))):
        tube([Vector((s * .084 + .0868 * math.sin(a * s), .002 - .1020 * math.cos(a * s), z)) for a, z in path], .0022, "gold", pelvis, sides=5)

# ---------------------------------------------------------------- legs: ellipses measured on the reshaped body
def limb(s, z, a, off):
    x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4))
    return Vector((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))       # a = 0 is the front, positive to the outside

for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg")
    A = np.linspace(-math.pi, math.pi, 24, False)
    def sock(z0, z1, off, colour, rows=3, weight=w, trim=None, lift=lambda a: 0):
        zs = np.linspace(z0, z1, rows)
        loft([[limb(s, z0 + lift(a), a, off - .007) for a in A]] + [[limb(s, z + lift(a) * (1 - i / (rows - 1)), a, off) for a in A] for i, z in enumerate(zs)] + [[limb(s, z1, a, off - .007) for a in A]], colour, weight)
        if trim: tube([limb(s, z0 + lift(a), a, off) for a in A], .0028, trim, weight, sides=5, closed=True)
    if LOW:
        def skin(z0, z1, colour, kind, rows): loft([[limb(s, z, a, 0) for a in A] for z in np.linspace(z0, z1, rows)], colour, w, kind)
        skin(.786, .690, "skin", "SKIN", 7)
    # leather wound round the leg from the middle of the thigh down into the boot
    wound(lambda t, a, o: limb(s, .706 - .500 * t, a, .0030 + o), A, 7, .42 * s, "stocking", w, 1)
    sock(.718, .692, .0075, "dark", 3, trim="gold")
    for turn_, from_ in ((1, 0.0), (-1, math.pi)):
        for z0 in np.arange(.688, .300, -.052):
            tube([limb(s, z0 - .040 * t, from_ + turn_ * math.tau * t * .5 - math.pi / 2, .0058) for t in np.linspace(0, 1, 8 if LOW else 16)], .0030, "dark", w, sides=4)
    # boot: soft and slim, a folded edge and two straps
    first = len(V); sock(.232, .10, .0082, "boot", 7, shin)
    if len(V) > first:                                  # shade under the folded edge and under the strap, a light along the outer front
        for i, z in enumerate([.232, *np.linspace(.232, .10, 7), .10]):
            for j, a in enumerate(A): TONE[first + i * len(A) + j] = max(0, min(1, .48 + .34 * math.exp(-((a - .7) / .50) ** 2) - .20 * max(0, -math.cos(a)) - .24 * sum(math.exp(-((z - c) / .016) ** 2) for c in (.208, .140))))
    sock(.240, .214, .0122, "brown", 3, shin)
    sock(.172, .154, .0112, "tan", 3, shin); WHOLE = True; box(limb(s, .163, 1.15, .0140), (.007, .020, .022), "metal", shin); WHOLE = False
    # shoe
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1]))
    def ring(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2
        return [Vector((s * X + math.copysign(abs(math.cos(a)) ** .75, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .75, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.078, .019, .060, .120), (.072, .029, .052, .150), (.050, .0345, .050, .170), (.015, .0350, .046, .166), (-.018, .0340, .040, .136), (-.050, .0345, .032, .102), (-.085, .0355, .026, .082), (-.116, .0310, .024, .068), (-.137, .0215, .024, .055), (-.147, .010, .028, .045)]          # slimmer than the first ones, with a narrower toe
    def at(y, grow=0):
        ys = [-r[0] for r in shoe]; r = [float(np.interp(-y, ys, [q[k2] for q in shoe])) for k2 in (1, 2, 3)]
        return ring(y, r[0] + grow, r[1] - grow * .5, r[2] + grow)
    YS = [q[0] for q in shoe] if LOW else [*np.linspace(.078, .050, 4), *np.linspace(.040, -.095, 22), *np.linspace(-.105, -.147, 7)]; crease = lambda y: sum(math.exp(-((y + c) / .0050) ** 2) - .8 * math.exp(-((y + c + .0085) / .0050) ** 2) for c in (.004, .024, .074)); first = len(V)
    loft([at(y, .0016 * crease(y) * (not LOW)) for y in YS], "boot", fw)
    if len(V) > first: TONE.update({first + i * 18 + j: max(0, min(1, .42 + .16 * math.sin(math.tau * j / 18) + .30 * crease(y) * max(0, math.sin(math.tau * j / 18)))) for i, y in enumerate(YS) for j in range(18)})
    loft([at(-.104, -.004), at(-.104, .003), at(-.120, .003), at(-.134, .003), at(-.146, .003), at(-.149, .001)], "brown", fw)               # toe cap
    loft([at(-.034, -.004), at(-.034, .0045), at(-.062, .0045), at(-.062, -.004)], "tan", fw)                                                  # strap
    loft([at(.050, -.004), at(.050, .003), at(.070, .003), at(.078, .003), at(.081, .001)], "brown", fw)                                       # heel cap
    def sole(ys, z0, z1, colour):
        o = [(y, .004 + float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))) for y in ys]
        path = [(s * X + h, y) for y, h in o] + [(s * X - h, y) for y, h in reversed(o)]
        loft([[Vector((x, y, z)) for x, y in path] for z in (z0, (z0 + z1) / 2, z1)], colour, fw)
    sole((-.150, -.142, -.128, -.10, -.07, -.04, -.015), 0, .031, "sole")
    sole((-.03, 0, .03, .06), .034, .054, "sole"); sole((.022, .045, .070, .084), 0, .060, "sole")

# ---------------------------------------------------------------- hair
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=None, n=14):
    """A strand: flat towards the head, pointed at the end. Points are smoothed."""
    q = eased(points, n)
    shape = shape or (lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .45) / .55) ** 1.5)); rings = []
    for i in range(n):
        u = i / (n - 1); p = Vector(q[i]); d = Vector(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized()
        out = p - (centre or MID); out = (out - d * out.dot(d)).normalized(); a = d.cross(out); r = max(.0008, wide * shape(u))
        rings.append([p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, 8, False)])
    first = len(V); loft(rings, colour, weight, "HAIR")
    if shape is sharp or shape is full or shape is clean: shade(first, n, 8, lambda u, g: max(0, .54 + .22 * math.exp(-((u - .35) / .16) ** 2) * (math.sin(g) > .3) - .46 * max(0, math.cos(g)) ** 1.5 - .15 * u))

# cap under everything: in front it ends under the strands (lower its edge cut into the bare forehead), above the ear at the side, low in the neck
def line(az):
    a = abs(math.degrees(az)); return math.radians(float(np.interp(a, [0, 25, 45, 70, 95, 120, 180], [43, 41, 32, 18, 14, -30, -47])))
N = 48; A = np.linspace(-math.pi, math.pi, N, False)
rings = [[skull(az, line(az) + (math.radians(84) - line(az)) * t) for az in A] for t in np.linspace(0, 1, 12)]
CAP = len(V); loft([[skull(az, line(az), -.016) for az in A]] + rings, "hair", HEADW, "HAIR")
if len(V) > CAP:                                        # seen from above the crown was one flat field: the valley of the parting lies in the shade
    for i in range(len(rings) + 1):
        for j in range(N): TONE[CAP + i * N + j] = .40 - .30 * step(7, 12, i)
    for i in range(CAP + (len(rings) + 1) * N, len(V)): TONE[i] = .10

# one clean point: full soon after the root, then narrower all the way, no step at the end
clean = lambda u: min(1, .30 + 3.2 * u) * (1 - max(0, (u - .30) / .70) ** 1.0)
def laid(places, wide, lift, side, colour="hair"):
    """A broad strand that leaves the parting, lies over the side of the head and runs back into the neck, where the braid begins. places: (angle, height) in degrees; neighbours lie at two heights, so that no two surfaces cut each other. side: which edge lies in the shade."""
    n = 14 if LOW else 22; way = [(skull(deg(a), deg(e)) - MID).normalized() for a, e in places]; q = [Vector(p).normalized() for p in eased([tuple(p) for p in way], 13)]; pts = [skull(math.atan2(p.x, -p.y), math.asin(max(-1, min(1, p.z))), -.008 + (.008 + lift * .45) * step(0, .20, i / 12)) for i, p in enumerate(q)]
    pts += [pts[-1].lerp(GATHER, .55) + Vector((0, .006, 0)), GATHER + Vector((0, .010, -.006))]; first = len(V); lock(pts, wide, colour, .20, HEADW, shape=lambda u: (.50 + .50 * step(0, .30, u)) * (1 - .55 * step(.60, 1, u)), n=n)
    shade(first, n, 8, lambda u, g: max(0, .54 + .40 * math.exp(-((u - .34) / .12) ** 2) * (math.sin(g) > .3) + .08 * math.sin(3 * g + 9 * u) - .55 * max(0, side * math.cos(g) + .15) ** .9 - .20 * step(.6, 1, u)))
for s in (1, -1):
    for i, (e0, a1, e1, a2, e2, a3, e3, wide) in enumerate(((64, 50, 56, 84, 30, 112, 4, .031), (72, 66, 56, 98, 28, 128, -4, .034), (80, 88, 58, 116, 28, 142, -12, .036), (87, 116, 60, 136, 28, 156, -18, .036))):
        laid(((PARTING, e0), (s * a1, e1), (s * a2, e2), (s * a3, e3)), wide, .027 if i % 2 else .019, s)
    laid(((180 + PARTING, 82), (s * 158, 56), (s * 160, 22), (s * 168, -20)), .034, .023, s)
laid(((180 + PARTING, 74), (180, 48), (180, 14), (180, -22)), .032, .020, 1)
def swept(way, wide, colour="hair"):
    """A lock that lies on the ground of strips: leaves it at its own height, curves out and back and ends free. way: (angle, height, off the skull), degrees and metres."""
    lock([skull(deg(a), deg(e), o) for a, e, o in way], wide * 1.15, colour, .42, HEADW, shape=clean, n=14 if LOW else 20)
# the ends of her sheet: at both cheeks a few broad locks turn out and up, so that the head is wide and soft as on it
for s in (1, -1):
    d = 0 if s > 0 else .006
    swept(((s * 62, 50, .006), (s * 80, 22, .026), (s * 86, -4, .030), (s * 88, -16, .048), (s * 90, -16, .078 + d)), .030)
    swept(((s * 76, 36, .004), (s * 94, 6, .028), (s * 96, -26, .026), (s * 92, -38, .040), (s * 92, -38, .072 - d)), .024, "mid")
    swept(((s * 56, 54, .008), (s * 70, 32, .030), (s * 76, 14, .040), (s * 82, 8, .062 + d)), .020)
# the flicked tips of her sheet: at temple, cheek and neck a few ends turn out from the head
for s in (1, -1):
    d = 0 if s > 0 else 6
    swept(((s * 70, 46, .004), (s * 92, 24 + d, .026), (s * 100, 6, .030), (s * 108, -2 + d, .046)), .026)
    swept(((s * 84, 20, .004), (s * 104, -4, .030), (s * 112, -22 - d, .030), (s * 120, -30 - d, .050)), .024, "mid")
    swept(((s * 120, 10, .004), (s * 138, -16, .032), (s * 146, -34, .030), (s * 140, -44 + d, .052)), .024)
# broad and middle ones (the thin locks of her hair are the flicks and strands on bones), roots from the crown down to the ear, no two ends level
for s in (1, -1):
    d = 0 if s > 0 else 5                                 # no two sides alike
    swept(((s * 30, 80, .004), (s * 80, 62 + d, .022), (s * 118, 46, .024), (s * 140, 34 + d, .022), (s * 154, 30 + d, .030)), .034)
    swept(((s * 96, 58 - d, .004), (s * 120, 30, .034), (s * 142, 10, .030), (s * 154, -6 + d, .022), (s * 152, -20 + d, .030)), .022, "mid")
    swept(((s * 140, 70, .002), (s * 160, 46 - d, .024), (s * 166, 20, .028), (s * 158, -4, .024), (s * 144, -14 - d, .030)), .033)
    swept(((s * 130, 30 + d, .004), (s * 150, 8, .030), (s * 160, -14, .024), (s * 170, -32 + d, .026)), .019, "deep")

# behind the neck and ears broad soft locks to the shoulders close the gaps between the thin ends (owner: her hair looked stringy)
for az, name in ((112, "Hair_lock_backL"), (140, "Hair_lock_nape0"), (166, "Hair_lock_nape1"), (-166, "Hair_lock_nape2"), (-140, "Hair_lock_nape3"), (-112, "Hair_lock_backR")):
    s_ = math.sin(deg(az))
    lock([skull(deg(az), deg(40), -.010), skull(deg(az), deg(8), .010), Vector((s_ * .112, .100 - .02 * abs(s_), 1.470)), Vector((s_ * .112, .108 - .03 * abs(s_), 1.405))], .048, "mid", .40, weight=along(name, CHAINS[name]), shape=lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .55) / .45) ** 1.6), n=10 if LOW else 16)

# fringe, side strands and flicks
full = lambda u: min(1, .40 + 2.0 * u) * (1 - max(0, (u - .40) / .60) ** 1.8)          # the broad locks keep their width far down, so that they read as locks and not as spikes
for name, _, points, wide, colour in LOOSE:
    if wide: lock(points, wide * 1.35, colour, .46, weight=along(name, CHAINS[name]), shape=clean, n=18)
def carried(az):
    name = f"Hair_lock_front{min(range(len(FRINGE)), key=lambda i: abs(FRINGE[i] - az))}"; return along(name, CHAINS[name])
for way, wide, lift, dark, side in STRANDS: sweep(way, wide, carried(way[-1][0]), lift * (.55 if lift > 0 else 1), end=.0005, dark=dark, side=side)          # close to the forehead: standing off it, the fringe hid the eye from the side
# bangs across the forehead (owner, 31 December 2026: "bald head"): two broad and two thin ones keep their width to just above the brows and leave a narrow parting; the eyes stay free. (angle, height over the ears) in degrees
bang = lambda u: min(1, .45 + 2.2 * u) * (1 - max(0, (u - .62) / .38) ** 1.3)
for way, wide in ((((-7, 56), (-14, 43), (-22, 31), (-31, 21), (-41, 11)), .030), (((-6, 55), (-8, 42), (-11, 30), (-14, 20), (-19, 11)), .020),
                  (((-5, 56), (2, 43), (11, 32), (22, 22), (34, 12)), .030), (((-5, 54), (-1, 41), (3, 30), (8, 21), (9, 11)), .017)):
    lock([skull(deg(a), deg(e), .006 + .018 * min(1, i / 1.5)) for i, (a, e) in enumerate(way)], wide, "hair", .22, carried(way[-1][0]), shape=bang, n=14 if LOW else 20)
for way, wide, lift in ((((-8, 1.708), (-15, 1.680), (-25, 1.650), (-36, 1.622), (-48, 1.592), (-60, 1.556), (-72, 1.522)), .034, .027), (((-9, 1.712), (-24, 1.696), (-42, 1.666), (-58, 1.624), (-72, 1.576), (-86, 1.530)), .034, .031),
                        (((-6, 1.708), (3, 1.682), (13, 1.658), (24, 1.636), (36, 1.608), (50, 1.570), (64, 1.530)), .032, .027), (((-5, 1.712), (12, 1.696), (30, 1.668), (48, 1.630), (64, 1.582), (78, 1.534)), .034, .031)):
    sweep(way, wide, carried(way[-1][0]), lift, end=.004, dark=.02, side=1 if way[1][0] < -10 else -1)
# two broad swept locks at each side that swing outwards, as on her card, each on bones of its own (make_red.py)
for s, k in ((1, "L"), (-1, "R")):
    for i, wide in enumerate((.034, .022)):
        name, pieces, way, _, colour = next(r for r in LOOSE if r[0] == f"Hair_lock_temple{k}{i}"); lock(way, wide, colour, .30, along(name, CHAINS[name]), shape=clean, n=18)
# thin strands over the broad ones, no two of one width or length; none ends before an eye (z 1.600, 12 to 42 degrees). Only in the grown body: from the camera of the fight they are thinner than a point of the screen
if not LOW:
    for az0, az1, tip, wide, up in ((-9, -31, 1.660, .0050, .0065), (-10, -66, 1.625, .0068, .0085), (-12, -88, 1.570, .0055, .0120), (-3, 45, 1.650, .0060, .0075), (-2, 84, 1.580, .0066, .0070)): strand(az0, az1, tip, wide, "hair", carried(az1), top=72, start=-.003, end=.001, bow=up)
# one thin lock down each temple to the cheek, as on her card: without it the face reads as a tall square, and the edge where skin meets the hair behind is ragged. Placed by x, y, z, on that edge and clear of the eyes
for s in (1, -1):
    lock([skull(s * deg(36), deg(48), .006), skull(s * deg(54), deg(26), .010), Vector((s * .103, -.064, 1.570)), Vector((s * .110, -.052, 1.510)), Vector((s * .092, -.060, 1.462)), Vector((s * (.096 if s > 0 else .100), -.070, 1.434)), Vector((s * .128, -.068, 1.428 if s > 0 else 1.442))], .0185, shape=clean, n=14 if LOW else 22)
# braid: two rows of lobes leaning into each other
tied = along("Hair_tail", BRAID)
zz = [-p[2] for p in BRAID]
def mid(z): return Vector((float(np.interp(-z, zz, [p[0] for p in BRAID])), float(np.interp(-z, zz, [p[1] for p in BRAID])), z))
lock([GATHER + Vector((0, -.050, .050)), GATHER + Vector((0, -.004, .016)), mid(1.480) + Vector((0, .004, 0)), mid(1.440)], .026, thick=.62, weight=tied, centre=Vector((0, 0, 1.5)), shape=lambda u: .70 + .30 * math.sin(u * math.pi))
lock([mid(z) for z in np.linspace(1.450, .615, 24)], .030, "deep", .80, tied, Vector((0, 0, 1.0)), lambda u: 1 - .50 * u, 24 if LOW else 40)
count, fat = (15, 1.56) if LOW else (17, 1.42)
for i in range(count * 2):
    t = i / (count * 2 - 1); z = 1.470 - t * .855; s = 1 if i % 2 else -1; wide = .038 - .016 * t; c = mid(z)
    lean = (mid(z - .02) - mid(z + .02)).normalized(); tilt = Matrix.Rotation(math.atan2(lean.y, -lean.z), 3, "X") @ Matrix.Rotation(s * .55, 3, "Y")
    # A drop: thick at the outer upper end, thin where it slips under the next one in the middle.
    axis = tilt @ Vector((0, 0, 1)); half = (.035 - .012 * t) * fat; start, stop = c + Vector((s * wide * .42, 0, 0)) + axis * half, c + Vector((s * wide * .42, 0, 0)) - axis * half
    tube([start.lerp(stop, u) + Vector((s * .005 * math.sin(u * math.pi), 0, 0)) for u in np.linspace(0, 1, 11)], lambda u: wide * .72 * (1.12 if LOW else 1) * math.sin(math.pi * min(1, .10 + u * .86)) ** .45 + .002, "hair" if s > 0 else "mid", tied, "HAIR", 10)
end = mid(.600)
tube([mid(.618), end, mid(.585)], .0125, "dark", tied, "CLOTH", 10); tube([mid(.606), mid(.598)], .0140, "gold", tied, "CLOTH", 10)
for x, dz, wide, colour in ((0, 0, .017, "hair"), (-.012, .022, .012, "hair"), (.010, .030, .012, "deep")):
    lock([mid(.590), mid(.566) + Vector((x * 1.6, 0, 0)), mid(.545) + Vector((x * 2.0, .003, 0)), Vector((.072 + x * .6, .224, .475 + dz))], wide, colour, .6, tied, Vector((0, 0, 1.0)), lambda u: math.sin(min(1, .25 + u * 1.2) * math.pi / 2) * (1 - max(0, (u - .4) / .6) ** 1.6))
