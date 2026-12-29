"""red_parts.py : clothes, armour and hair of the hero. Run by make_red.py, twice: LOW = False for the full body, LOW = True for the simple one shown in fights."""
# ---------------------------------------------------------------- trunk
#        z     front  back  half width
TRUNK = [(.80, -.090, .095, .150), (.86, -.104, .108, .148), (.92, -.106, .104, .149), (.98, -.104, .072, .134), (1.02, -.100, .052, .116), (1.045, -.097, .045, .101), (1.07, -.096, .042, .096),
         (1.12, -.106, .050, .106), (1.17, -.126, .066, .124), (1.22, -.143, .078, .132), (1.255, -.134, .084, .132), (1.30, -.098, .085, .124), (1.335, -.055, .082, .104), (1.365, -.024, .078, .072), (1.40, -.018, .072, .056)]
TRUNK = [(*r[:3], r[3] * (1 + .055 * math.exp(-((r[0] - 1.28) / .06) ** 2)), *r[4:]) for r in TRUNK]          # broader back
Z = [r[0] for r in TRUNK]

def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
    mid, deep = (f + b) / 2, (b - f) / 2
    s, c = math.sin(a), math.cos(a); e = .88
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))

def front(x, z, off=0):
    """Point on the front (or, with a wide x, the side) of the trunk at x."""
    w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off
    s = max(-1, min(1, x / w)); return around(z, math.copysign(math.asin(abs(s) ** (1 / .88)), s), off)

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

# corset, belts
peak = lambda a, w: math.exp(-(a / w) ** 2)
top = lambda a: 1.155 + .020 * peak(a, .42)
low = lambda a: 1.012 - .052 * peak(a, .55) - .010 * peak(abs(a) - math.pi, .6)
wrap(top, low, .0085, "brown", rows=8)
cord(top, .009, .0034, "gold"); cord(low, .009, .0036, "gold")
wrap(lambda a: 1.094, lambda a: 1.052, .0145, "dark", rows=3)
for s in (1, -1):
    tube([front(s * x, z, .0095) for x, z in ((.022, 1.168), (.030, 1.150), (.042, 1.130), (.060, 1.112), (.078, 1.100))], .0026, "gold", trunk, sides=5)
    tube([front(s * x, z, .0095) for x, z in ((.020, 1.050), (.028, 1.02), (.040, .992))], .0026, "gold", trunk, sides=5)
    p = front(s * .040, 1.073, .018); box(p, (.018, .008, .034), "gold", trunk); box(p + Vector((0, -.003, 0)), (.008, .008, .020), "dark", trunk)
box(front(0, 1.073, .018), (.040, .008, .024), "metal", trunk); box(front(0, 1.073, .021), (.028, .008, .012), "dark", trunk)

# sash: from her left collar to the right waist, a short piece tucked under it from the other side
def sash(path, wide, off):
    P = np.array(path, float); t = np.linspace(0, len(P) - 1, 18); q = np.stack([np.interp(t, range(len(P)), P[:, k]) for k in (0, 1)], 1)
    for _ in range(3): q[1:-1] = (q[:-2] + q[1:-1] * 2 + q[2:]) / 4
    d = np.gradient(q, axis=0); d /= np.linalg.norm(d, axis=1, keepdims=True); n = np.stack([-d[:, 1], d[:, 0]], 1)
    slab([[front(x + nx * wide * u, z + nz * wide * u, off) for u in np.linspace(-1, 1, 5)] for (x, z), (nx, nz) in zip(q, n)], .004, "red", trunk, edge="gold", edge_r=.0026)
sash([(-.050, 1.388), (-.034, 1.352), (-.004, 1.315)], .015, .004)
sash([(.052, 1.390), (.030, 1.345), (-.006, 1.300), (-.050, 1.262), (-.078, 1.225), (-.076, 1.165)], .020, .0075)
for i in range(2):
    c = front(-.052 - i * .012, 1.312 - i * .022, .008)
    for d in (-1, 1): ball(c + Vector((d * .012, 0, d * .005)), (.008, .004, .005), "gold", trunk, n=8, m=6)
    ball(c, (.005, .006, .005), "gold", trunk, n=8, m=6)

# collar
def neck(z, r, a, gap=0): return Vector((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
for s in (1, -1):
    slab([[neck(z - (.016 * peak(a, .35)), r, s * a) for a in np.linspace(.10, math.pi, 14)] for z, r in ((1.424, .054), (1.41, .053), (1.39, .056), (1.370, .061))], .005, "brown", trunk, edge="gold", edge_r=.0026)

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
            r = .0055 * hill(.128, .033) * (.55 + .45 * max(0, up)) + .0095 * hill(.272, .040) * max(0, -back) ** 1.3 + .0095 * hill(.252, .046) * max(0, back * .8 - up * .35) - .0028 * hill(.188, .014) * (1 - .4 * max(0, -up))
            ring.append(Vector((s * x, y0 + (ry + r) * back, z0 + (rz + r) * up)))
        return ring
    loft([muscle(x) for x in (.060, .078, .092, .105, .118, .131, .144, .157, .170, .183, .196, .209, .224, .240, .256, .272, .288, .304, .320, .336, .352, .368, .385, .43)], "skin", w, "SKIN")
    tube([Vector((s * (.104 - .020 * math.sin(a)), .024 + .050 * math.cos(a), 1.315 + .052 * math.sin(a))) for a in np.linspace(0, math.tau, 24, False)], .0045, "gold", trunk, sides=6, closed=True)
    def band(x0, x1, r0, r1, colour, trim=None, weight=w):
        loft([cuff(x0, r0 - .008, r0 - .008), cuff(x0, r0, r0), cuff((x0 + x1) / 2, (r0 + r1) / 2, (r0 + r1) / 2), cuff(x1, r1, r1), cuff(x1, r1 - .008, r1 - .008)], colour, weight)
        if trim: [tube(cuff(x, r + .0005, r + .0005), .0026, trim, weight, sides=5, closed=True) for x, r in ((x0, r0), (x1, r1))]
    band(.206, .240, .0445, .0465, "dark"); band(.217, .229, .0465, .0475, "brown")
    fore = rigid(f"J_Bip_{k}_LowerArm")
    band(.392, .420, .0405, .0410, "dark", None, fore); band(.415, .572, .0425, .0355, "brown", "gold", fore)
    band(.566, .598, .0335, .0315, "dark", None, fore)
    band(.548, .560, .0395, .0385, "dark", None, fore)
    # plate on the outer side, with a point over the elbow
    def plate(u, a):
        x = .385 + .165 * u + .030 * (abs(a) / 1.15) ** 1.3 * (1 - u); r = .0515 - .010 * u + .006 * (1 - u) ** 3
        return Vector((s * x, .022 + math.sin(a) * r, 1.329 + math.cos(a) * r))
    slab([[plate(u, a) for a in np.linspace(-1.15, 1.15, 9)] for u in np.linspace(0, 1, 7)], .004, "tan", fore, edge="gold", edge_r=.0030)

# hip armour and red panels, tassels
for s in (1, -1):
    k = "L" if s > 0 else "R"; chainp = [(s * .165, .02, .93), (s * .195, .02, .85), (s * .222, .02, .78), (s * .240, .02, .72)]
    tie = along(f"Panel_tail_{k}", chainp, "J_Bip_C_Hips")
    def side(u, z, out, half, bow=.052):
        """u from -1 (front) to 1 (back). The sheet stands off the hip more the lower it hangs."""
        t = (1.0 - z) / .30
        return Vector((s * (.142 + .098 * t + out - bow * abs(u) ** 2.2), .012 + u * half * (.90 + .22 * t), z))
    foot = lambda u: .722 + .030 * (u + 1) / 2 + .012 * abs(u) - (.020 if u < -.9 else 0)
    US, TS = np.linspace(-1, 1, 9 if LOW else 25), np.linspace(0, 1, 9 if LOW else 13); hang = lambda u, t: math.sin(u * 7.4 + .6 + .5 * t) * step(.05, .75, t) * (1 - .5 * abs(u) ** 3); first = len(V)
    slab([[side(u, .955 + (foot(u) - .955) * t, .0052 * hang(u, t), .100) for u in US] for t in TS], .004, "red", tie, edge="gold", edge_r=.0042)
    if len(V) > first: TONE.update({first + i * len(US) + j: .50 + (.30 if hang(u, t) > 0 else .34) * hang(u, t) - .12 * (1 - t) for i, t in enumerate(TS) for j, u in enumerate(US)})
    # small gold ornament in the front lower corner
    for q in range(3):
        c = side(-.62 + q * .13, .765 + (q % 2) * .016, .003, .100); ball(c, (.003, .008, .009 - q * .002), "gold", tie, n=8, m=6)
    lower = lambda u: .868 + .034 * abs(u) ** 1.4
    slab([[side(u, 1.0 + (lower(u) - 1.0) * t, .010, .104) for u in np.linspace(-1, 1, 11)] for t in np.linspace(0, 1, 7)], .005, "dark", tie, edge="gold", edge_r=.0036)
    upper = lambda u: .915 + .034 * abs(u) ** 1.4
    slab([[side(u, 1.022 + (upper(u) - 1.022) * t, .020 - .012 * (1 - t), .098) for u in np.linspace(-1, 1, 11)] for t in np.linspace(0, 1, 6)], .005, "brown", tie, edge="gold", edge_r=.0036)
    tp = [(s * .078, -.128, .955), (s * .078, -.134, .905), (s * .078, -.136, .845)]; tw = along(f"Tassel_tail_{k}", tp)
    WHOLE = True
    tube([front(s * .052, 1.02, .012), Vector((s * .068, -.124, .985)), Vector((s * .078, -.128, .950))], .003, "gold", tw, sides=5)
    ball((s * .078, -.129, .944), (.009, .009, .009), "metal", tw, n=10, m=7); ball((s * .078, -.131, .927), (.010, .010, .012), "red", tw, n=10, m=7)
    tube([(s * .078, -.131, .922), (s * .078, -.133, .905), (s * .078, -.134, .880), (s * .078, -.135, .850)], lambda t: .0085 + .0055 * t, "red", tw, sides=8)
    tube([(s * .078, -.1313, .916), (s * .078, -.1315, .910)], .0105, "gold", tw, sides=8)
    WHOLE = False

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
        skin(.786, .690, "skin", "SKIN", 7); skin(.712, .30, "stocking", "CLOTH", 16)
    sock(.718, .628, .0075, "wrap", 7)
    for z0, z1, t in ((.700, .650, 0), (.650, .700, 0), (.640, .672, 1.5)):
        tube([limb(s, z0 + (z1 - z0) * (.5 - .5 * math.cos(a + t)), a, .0085) for a in A], .0024, "dark", w, sides=5, closed=True)
    sock(.392, .10, .0085, "boot", 9, shin)
    sock(.394, .372, .0125, "dark", 3, shin)
    # greave: long plate on the front, a pointed one above it
    def shield(z0, z1, half, off, colour, tip, narrow=1.0, rows=8):
        grid = [[limb(s, (z0 + tip * (1 - (abs(u)) ** 1.2)) * (1 - t) + z1 * t, u * half * (1 + (narrow - 1) * t), off) for u in np.linspace(-1, 1, 9)] for t in np.linspace(0, 1, rows)]
        slab(grid, .004, colour, shin, edge="gold", edge_r=.0030)
    shield(.335, .175, .95, .0135, "tan", .0, .72)
    shield(.372, .335, 1.0, .0205, "tan", .045, 1.0, 5)
    for z, off in ((.345, .0165), (.168, .0150)):
        sock(z + .012, z - .012, off, "dark", 3, shin)
        for a in (-2.4, -1.7, -1.0, 1.0, 1.7, 2.4): ball(limb(s, z, a, off + .001), (.0045,) * 3, "gold", shin, n=6, m=5)
    # shoe
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1]))
    def ring(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2
        return [Vector((s * X + math.copysign(abs(math.cos(a)) ** .75, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .75, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.080, .020, .060, .120), (.074, .031, .052, .150), (.050, .037, .050, .172), (.015, .0375, .046, .168), (-.018, .0365, .040, .139), (-.050, .0375, .032, .107), (-.085, .0390, .026, .087), (-.118, .0345, .024, .073), (-.140, .0245, .024, .060), (-.151, .012, .028, .048)]          # slimmer than the first ones, with a narrower toe
    def at(y, grow=0):
        ys = [-r[0] for r in shoe]; r = [float(np.interp(-y, ys, [q[k2] for q in shoe])) for k2 in (1, 2, 3)]
        return ring(y, r[0] + grow, r[1] - grow * .5, r[2] + grow)
    YS = [q[0] for q in shoe] if LOW else [*np.linspace(.080, .050, 4), *np.linspace(.040, -.095, 22), *np.linspace(-.105, -.151, 7)]; crease = lambda y: sum(math.exp(-((y + c) / .0050) ** 2) - .8 * math.exp(-((y + c + .0085) / .0050) ** 2) for c in (.004, .024, .074)); first = len(V)
    loft([at(y, .0016 * crease(y) * (not LOW)) for y in YS], "boot", fw)
    if len(V) > first: TONE.update({first + i * 18 + j: max(0, min(1, .42 + .16 * math.sin(math.tau * j / 18) + .30 * crease(y) * max(0, math.sin(math.tau * j / 18)))) for i, y in enumerate(YS) for j in range(18)})
    loft([at(-.104, -.004), at(-.104, .003), at(-.120, .003), at(-.138, .003), at(-.150, .003), at(-.153, .001)], "brown", fw)               # toe cap
    loft([at(-.034, -.004), at(-.034, .0045), at(-.062, .0045), at(-.062, -.004)], "tan", fw)                                                  # strap
    loft([at(.050, -.004), at(.050, .003), at(.070, .003), at(.080, .003), at(.083, .001)], "brown", fw)                                       # heel cap
    def sole(ys, z0, z1, colour):
        o = [(y, .004 + float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))) for y in ys]
        path = [(s * X + h, y) for y, h in o] + [(s * X - h, y) for y, h in reversed(o)]
        loft([[Vector((x, y, z)) for x, y in path] for z in (z0, (z0 + z1) / 2, z1)], colour, fw)
    sole((-.154, -.146, -.130, -.10, -.07, -.04, -.015), 0, .031, "sole")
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
    if shape is sharp: shade(first, n, 8, lambda u, g: max(0, .54 + .22 * math.exp(-((u - .35) / .16) ** 2) * (math.sin(g) > .3) - .46 * max(0, math.cos(g)) ** 1.5 - .15 * u))

# cap: hair combed back to the bun; hairline high in front, above the ear at the side, low in the neck
def line(az):
    a = abs(math.degrees(az)); return math.radians(float(np.interp(a, [0, 40, 70, 95, 120, 180], [38, 34, 16, 14, -30, -47])))
N = 48; A = np.linspace(-math.pi, math.pi, N, False)
rings = [[skull(az, line(az) + (math.radians(84) - line(az)) * t) for az in A] for t in np.linspace(0, 1, 12)]
loft([[skull(az, line(az), -.016) for az in A]] + rings, "hair", HEADW, "HAIR")
BUN = Vector((0, .142, 1.671)); TIGHT = .84                            # low at the back of the head, or the head looks too long

def combed(az, el, end, wide, lift, side):
    """A broad strand from the hairline over the head to the bun. It leaves the cap at once and stays a whole step above it, and neighbours lie at two heights, so that no two surfaces cut each other in teeth. side: which edge lies in the shade."""
    a = skull(deg(az), deg(el)); pts = []; n = 12 if LOW else 18
    for t in np.linspace(0, 1, 11): d = (a.lerp(end, t) - MID).normalized(); pts.append(skull(math.atan2(d.x, -d.y), math.asin(max(-1, min(1, d.z))), -.010 + (.010 + lift) * step(0, .16, t)))
    first = len(V); lock(pts, wide, "hair", .17, HEADW, shape=lambda u: (.45 + .55 * step(0, .30, u)) * (1 - .62 * step(.55, 1, u)), n=n)
    shade(first, n, 8, lambda u, g: max(0, .52 + .40 * math.exp(-((u - .34) / .13) ** 2) * (math.sin(g) > .3) + .10 * math.sin(3 * g + 9 * u) - .55 * max(0, side * math.cos(g) + .15) ** .9 - .22 * step(.6, 1, u)))
for i, (az, el, wide) in enumerate(((-172, -38, .036), (-138, -30, .034), (-112, 2, .032), (-88, 26, .030), (-64, 42, .030), (-40, 54, .029), (-16, 62, .029), (8, 65, .029), (30, 62, .029), (52, 52, .029), (74, 38, .030), (96, 20, .030), (120, -8, .032), (146, -34, .034), (172, -38, .034))):
    combed(az, el, BUN, wide, .0085 if i % 2 else .0045, 1 if az > 6 else -1)
BUNW = rigid("Hair_bun_0")
# bun: ball with three twisted strands around it, small loose tip
ball(BUN, (.062 * TIGHT, .060 * TIGHT, .060 * TIGHT), "hair", BUNW, "HAIR", n=18, m=12)
for i in range(4):                                    # a coil that winds up from the root, seen from the side as slanting bands
    turn = Matrix.Rotation(.35, 3, "X") @ Matrix.Rotation(.45 * (-1) ** i, 3, "Y"); h = (-.034, -.008, .018, .040)[i]; r = (.050, .056, .050, .032)[i]
    tube([BUN + turn @ Vector((math.cos(a) * r, math.sin(a) * r, h)) * TIGHT for a in np.linspace(0, math.tau, 24, False)], .0155 * TIGHT, ("mid", "hair", "mid", "hair")[i], BUNW, "HAIR", 8, True)
tube([BUN + Vector((math.cos(a) * .050, -.010 + math.sin(a) * .050, -.044 + .004 * math.sin(3 * a))) * TIGHT for a in np.linspace(0, math.tau, 20, False)], .010, "deep", BUNW, "HAIR", 6, True)
lock([BUN + Vector((-.030, -.01, .030)) * TIGHT, BUN + Vector((-.066, -.012, .020)) * TIGHT, BUN + Vector((-.076, -.014, .050)) * TIGHT], .009, weight=BUNW, centre=BUN)
lock([BUN + Vector((.030, .01, .010)) * TIGHT, BUN + Vector((.066, .008, .006)) * TIGHT, BUN + Vector((.074, .006, .034)) * TIGHT], .008, weight=BUNW, centre=BUN)

# fringe, side strands and flicks
for name, _, points, wide, colour in LOOSE:
    if wide: lock(points, wide, colour, weight=along(name, CHAINS[name]), shape=sharp)
def carried(az):
    name = f"Hair_lock_front{min(range(len(FRINGE)), key=lambda i: abs(FRINGE[i] - az))}"; return along(name, CHAINS[name])
for way, wide, lift, dark, side in STRANDS: sweep(way, wide, carried(way[-1][0]), lift * (.55 if lift > 0 else 1), end=.0005, dark=dark, side=side)          # close to the forehead: standing off it, the fringe hid the eye from the side
for s, k in ((1, "L"), (-1, "R")):                     # a second, thinner strand beside each long one
    name = f"Hair_lock_long{k}"; lock([skull(s * deg(68), deg(48), -.010), skull(s * deg(82), deg(20), .012), Vector((s * .133, -.008, 1.555)), Vector((s * .127, -.018, 1.490)), Vector((s * .112, -.034, 1.430)), Vector((s * .118, -.054, 1.385))], .015, "mid", weight=along(name, CHAINS[name]), shape=sharp)

# braid: two rows of lobes leaning into each other
tied = along("Hair_tail", BRAID)
zz = [-p[2] for p in BRAID]
def mid(z): return Vector((0, float(np.interp(-z, zz, [p[1] for p in BRAID])), z))
lock([BUN + Vector((0, .020, -.030)), Vector((0, .158, 1.650)), Vector((0, .180, 1.590)), Vector((0, .196, 1.545))], .046, thick=.55, weight=tied, centre=Vector((0, 0, 1.6)), shape=lambda u: .75 + .25 * math.sin(u * math.pi))
count, fat = (6, 1.32) if LOW else (7, 1)
for i in range(count * 2):
    t = i / (count * 2 - 1); z = 1.585 - t * .420; s = 1 if i % 2 else -1; wide = .064 - .022 * t; c = mid(z)
    lean = (mid(z - .02) - mid(z + .02)).normalized(); tilt = Matrix.Rotation(math.atan2(lean.y, -lean.z), 3, "X") @ Matrix.Rotation(s * .55, 3, "Y")
    # A drop: thick at the outer upper end, thin where it slips under the next one in the middle.
    axis = tilt @ Vector((0, 0, 1)); half = (.060 - .014 * t) * fat; start, stop = c + Vector((s * wide * .42, 0, 0)) + axis * half, c + Vector((s * wide * .42, 0, 0)) - axis * half
    tube([start.lerp(stop, u) + Vector((s * .010 * math.sin(u * math.pi), 0, 0)) for u in np.linspace(0, 1, 11)], lambda u: wide * .60 * (1.12 if LOW else 1) * math.sin(math.pi * min(1, .06 + u * .92)) ** .75 + .001, "hair" if s > 0 else "mid", tied, "HAIR", 10)
end = mid(1.130)
tube([mid(1.145), end, mid(1.112)], .023, "dark", tied, "CLOTH", 10); tube([mid(1.133), mid(1.126)], .0255, "gold", tied, "CLOTH", 10)
for x, dz, wide, colour in ((0, 0, .030, "hair"), (-.020, .035, .020, "hair"), (.020, .045, .020, "deep")):
    lock([mid(1.115), mid(1.06) + Vector((x * 1.1, 0, 0)), mid(.99) + Vector((x * 1.3, .004, 0)), mid(.925) + Vector((x * .3, .012, dz))], wide, colour, .6, tied, Vector((0, 0, 1.0)), lambda u: math.sin(min(1, .25 + u * 1.2) * math.pi / 2) * (1 - max(0, (u - .4) / .6) ** 1.6))

