"""healer_parts.py: hood, short cape, long teal tails, long cream dress, braids, belt, satchel and boots of the new healer, after the owner's sheet of 31 December 2026. Run by make_healer.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Heights of the grown body: chin 1.45, belt 1.07 to 1.02, hem of the over-dress about .47, of the under-dress .40, boots up to .35 (raised so that her walk reads from the camera of the fight)."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 28 if LOW else 40; ANGLES = np.linspace(0, math.tau, ROUND, False)
def wrap(a): return (a + math.pi) % math.tau - math.pi
def jewel(c, wide, high, deep, colour, weight, out=(0, -1, 0)):
    """A cut stone with four points, its face along out."""
    global WHOLE
    c, out = U(c), U(out).normalized(); side = out.cross(U((0, 0, -1))).normalized(); up = side.cross(out)
    if up.z < 0: up = -up
    v_ = [c + out * deep, c + up * high, c + side * wide, c - up * high, c - side * wide]; f = [(0, 1, 2), (0, 2, 3), (0, 3, 4), (0, 4, 1), (4, 3, 2, 1)]
    if (v_[1] - v_[0]).cross(v_[2] - v_[0]).dot(v_[0] - c) < 0: f = [tuple(reversed(q)) for q in f]
    old, WHOLE = WHOLE, True; add(v_, f, colour, weight, smooth=False); WHOLE = old
def stone(c, wide, high, weight, out=(0, -1, 0)):
    """A blue stone in a gold mount."""
    out = U(out).normalized(); jewel(c, wide * 1.55, high * 1.35, wide * .35, "gold", weight, out); jewel(U(c) + out * wide * .45, wide, high, wide * .8, "gem", weight, out)
def line(pts, r, colour, weight, sides=4, whole=False):
    global WHOLE
    old, WHOLE = WHOLE, whole or WHOLE; tube(pts, lambda t: r, colour, weight, sides=sides); WHOLE = old
def fleur(on, out, weight, size, colour="gold"):
    """A small drawn ornament: a point between two curls. on(x, y): a place x aside and y up of its foot; out: not used by the shape, the strokes lie on the cloth."""
    # a tall point with two small leaves at its foot and a low scallop under them, as the gold on her hems
    for way, r in (([(0, 0), (0, .45), (0, 1.25)], .0034), ([(0, .18), (-.24, .34), (-.30, .66), (0, .48)], .0030), ([(0, .18), (.24, .34), (.30, .66), (0, .48)], .0030), ([(-.75, .28), (-.42, 0), (0, .08), (.42, 0), (.75, .28)], .0030)):
        line([on(x * size, y * size) for x, y in way], r, colour, weight, sides=3, whole=True)

# ---------------------------------------------------------------- trunk: bare throat, the cream bodice
loft([[around(z, a) for a in ANGLES] for z in (1.17, 1.20, 1.23, 1.26, 1.28, 1.30, 1.32, 1.34, 1.355, 1.368, 1.382)], "skin", trunk, "SKIN")
def top(a):
    d = abs(wrap(a)); return float(np.interp(d, [0, .25, .60, 1.2, math.pi], [1.292, 1.330, 1.352, 1.350, 1.356]))
FR = (0, .10, .22, .34, .46, .58, .70, .82, .91, 1)
def bodice(t, a, off=.0050): return around(1.00 + (top(a) - 1.00) * t, a, off)
loft([[bodice(t, a) for a in ANGLES] for t in FR], "white", trunk)
tube([bodice(1.0, a, .0065) for a in np.linspace(0, math.tau, 40 if LOW else 72, False)], .0036, "ivory", trunk, sides=4, closed=True)
for way in (((.004, 1.296), (.040, 1.240), (.030, 1.150), (.034, 1.070)), ((.070, 1.300), (.075, 1.200), (.064, 1.090))):
    for s in (1, -1): line([front(s * x, z, .0068) for x, z in way], .0024, "ivory", trunk)
jewel(front(0, 1.255, .010), .016, .026, .006, "gem", there(trunk, "trunk"))
line([neck_ for neck_ in (U((math.sin(a) * .052, .030 - math.cos(a) * .052, 1.402)) for a in np.linspace(0, math.tau, 20, False))] + [U((0, -.022, 1.402))], .0055, "ivory", trunk, sides=5)          # the lace at her throat

# ---------------------------------------------------------------- the long dress: an under-skirt and an over-skirt, one shape, so neither looks through the other
def small_skirt(p):
    top_, low = small_trunk(U((0, 0, SKTOP))).z, small_leg(U((.09, 0, .40))).z; t = (SKTOP - p.z) / (SKTOP - .40)
    return U((p.x * mix(t, .915, .96), .012 + (p.y - .012) * mix(t, .93, .96), top_ + (low - top_) * t))
def on_skirt(a, z):
    """Weights of a point of the skirt: the trunk at the top, further down the two nearest chains."""
    d = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); own = step(.03, .22, d); p = skirt(a, z)
    w = {n: x * (1 - own) for n, x in trunk(p).items()}; c = (a / math.tau * SKC) % SKC; i = int(c); f = c - i; r = d * (SKR - 1) - .5; j = max(0, min(SKR - 2, math.floor(r))); g = min(1, max(0, r - j)); n = min(SKR - 2, j + 1)
    for chain_, x in ((i % SKC, 1 - f), ((i + 1) % SKC, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    return best4(w)
def skirt_way(off=0): return there(lambda p: on_skirt(math.atan2(p[0], -(p[1] - .006)), p[2]), small_skirt)
SA = np.linspace(-math.pi, math.pi, 56 if LOW else 96, False)
def layer(off, hem, colour, inner, rows):
    ts = np.r_[np.linspace(0, .88, rows), .95, 1]
    def height(a, t): return sash_z(a) + (hem(a) - sash_z(a)) * t
    outer = [[skirt(a, height(a, t), off + .0045) for a in SA] for t in ts]
    under = [[skirt(a, height(a, t), off) for a in SA] for t in (1, .86, .6, .3, 0)]
    ties = [on_skirt(a, height(a, t)) for t in list(ts) + [1, .86, .6, .3, 0] for a in SA]
    ties_region[0] = small_skirt; first = len(V)
    ring(outer, under, [colour] * (len(ts) - 2) + ["ivory"] * 2 + [inner] * 5, ties)
    for i, t in enumerate(ts):
        for j, a in enumerate(SA): TONE[first + i * len(SA) + j] = max(0, min(1, .60 + .26 * math.cos(FOLDS * a) * min(1, .3 + t) - .40 * max(0, 1 - t / .30)))
    for i in range(len(under) * len(SA)): TONE[first + len(ts) * len(SA) + i] = .10
under_hem = lambda a: .400 + .008 * math.cos(FOLDS * 2 * a)
over_hem = lambda a: .532 - .065 * abs(math.cos(a)) ** 6 - .030 * abs(math.sin(a)) ** 8          # a point in front, at the back and at each side
layer(.000, under_hem, "white", "shade", 9 if LOW else 14)
layer(.012, over_hem, "white", "shade", 8 if LOW else 12)
line([skirt(a, over_hem(a) + .030, .019) for a in np.linspace(-math.pi, math.pi, 64 if LOW else 160)], .0018, "ivory", skirt_way())
if not LOW:
    line([skirt(a, under_hem(a) + .030, .008) for a in np.linspace(-math.pi, math.pi, 160)], .0024, "ivory", skirt_way())
for c_ in (.55, -.55, math.pi - .55, -math.pi + .55):          # the drawn leaves and a green stone near the hem
    for s in (1, -1):
        line([skirt(c_ + s * x, over_hem(c_) + y, .021) for x, y in ((0, .045), (.10, .075), (.24, .085), (.30, .062), (.22, .058))], .0016, "ivory", skirt_way(), sides=3, whole=True)
        line([skirt(c_ + s * x, over_hem(c_) + y, .021) for x, y in ((0, .075), (.08, .130), (.20, .150), (.24, .125))], .0016, "ivory", skirt_way(), sides=3, whole=True)
    jewel(skirt(c_, over_hem(c_) + .150, .021), .013, .028, .006, "gem", skirt_way(), out=(math.sin(c_), -math.cos(c_), 0))
    jewel(skirt(c_, over_hem(c_) + .150, .019), .019, .038, .004, "gold", skirt_way(), out=(math.sin(c_), -math.cos(c_), 0))

# ---------------------------------------------------------------- belt: two brown straps, a knot with two ends, charms, the strap to the satchel
AS = np.linspace(-math.pi, math.pi, 40 if LOW else 64, False)
def belt(a, dz, off): z = sash_z(a) + dz; return skirt(a, z, off) if z < SKTOP else around(z, a, off + .006)
def band_(low_, high_, off, colour):
    rows = np.linspace(high_, low_, 4); outer = [[belt(a, d, off) for a in AS] for d in rows]; inner = [[belt(a, d, off - .010) for a in AS] for d in reversed(rows)]
    ties_region[0] = small_skirt; ring(outer, inner, [colour] * 8, [trunk(p) for r in outer + inner for p in r])
band_(-.004, .036, .026, "brown"); band_(-.040, -.016, .030, "dark")
at = belt(.10, .012, .036); ball(at, (.022, .014, .017), "dark", there(trunk, small_skirt), n=10, m=8)
for i in range(4):
    name = f"Ribbon_charm_{i}"; pts = CHARMS[name]; w = there(along(name, pts), small_skirt)
    if i < 2: strip(pts, lambda u: .016, (0, -1, 0), "dark", w)
    else:
        line(pts, .0035, "brown", w, whole=True); tip = pts[-1]
        jewel(tip + U((0, -.006, -.014)), .014, .022, .008, "gem", w); ball(tip, (.008,) * 3, "gold", w, n=8, m=6)
# the strap from her right hip across to the satchel on her left
line([skirt(a, z, .040) for a, z in zip(np.linspace(-.95, 1.20, 16), np.linspace(1.045, .880, 16))], .0100, "brown", skirt_way(), sides=5)
line([around(z, a, .016) for a, z in zip(np.linspace(math.pi + .9, math.pi - .2, 6), np.linspace(1.055, 1.20, 6))], .0080, "brown", trunk, sides=5)
line([skirt(a, z, .034) for a, z in zip(np.linspace(math.pi - .15, 1.55, 12), np.linspace(1.045, .915, 12))], .0095, "brown", skirt_way(), sides=5)          # behind, down to the satchel
# satchel and bottle, at her left hip
BAG = skirt(1.42, .875, .075); OUT = U((math.sin(1.42), -math.cos(1.42), 0)); ACROSS = U((-OUT.y, OUT.x, 0))
bagw = there(lambda p: on_skirt(1.42, .93), small_skirt)
def bag_at(x, y, z): return BAG + ACROSS * x + OUT * y + U((0, 0, z))
def slabbox(wide, deep, z0, z1, colour, x0=0, y0=0, round_=.35, n=14):
    loft([[bag_at(x0 + math.copysign(abs(math.cos(a)) ** round_, math.cos(a)) * wide, y0 + math.copysign(abs(math.sin(a)) ** round_, math.sin(a)) * deep, z) for a in np.linspace(0, math.tau, n, False)] for z in np.linspace(z0, z1, 4)], colour, bagw)
WHOLE = True
slabbox(.070, .030, -.075, .035, "brown"); slabbox(.074, .034, .005, .045, "dark"); slabbox(.022, .006, -.050, -.005, "gem", y0=.032)
slabbox(.027, .027, .020, .135, "glass", x0=.035, y0=.012, round_=1); slabbox(.012, .012, .135, .165, "glass", x0=.035, y0=.012, round_=1); slabbox(.014, .014, .165, .188, "dark", x0=.035, y0=.012, round_=1)
WHOLE = False

# ---------------------------------------------------------------- arms: short wide cream sleeves, long brown ones under them down to the hand
def radius(x): return float(np.interp(x, [.060, .085, .105, .125, .155, .19, .23, .30, .36, .40, .45, .50, .55], [.037, .041, .042, .040, .0335, .031, .030, .0285, .0262, .027, .027, .0235, .0205]))
def height_(x): return float(np.interp(x, [.060, .105, .155], [1.313, 1.322, 1.330]))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    def round_(x, off=0, n=20 if LOW else 24): r = radius(x) + off; return [U((s * x, .022 + r * math.cos(a), height_(x) + r * math.sin(a))) for a in np.linspace(0, math.tau, n, False)]
    loft([round_(x) for x in (.060, .078, .092, .105, .120, .138, .158, .180, .205, .232, .262)], "skin", w, "SKIN")
    loft([round_(x, .0030) for x in (.230, .268, .305, .340, .368, .385, .405, .425, .450, .485, .520, .550)], "brown", w)
    N = 28 if LOW else 42; A = np.linspace(0, math.tau, N, False)
    def tie(p, v, a):
        own = step(.45, .95, v) * .8; u = a / math.tau * 8; c = int(u) % 8; f = u - int(u); r = (v - .30) / .35 - .5; j = max(0, min(1, math.floor(r))); g = min(1, max(0, r - j)); n = min(1, j + 1)
        out_ = {m: x * (1 - own) for m, x in w(p).items()}
        for i, x in ((c, 1 - f), ((c + 1) % 8, f)):
            for row, y in ((j, 1 - g), (n, g)): out_[f"Cloth_Sleeve{k}_{i}_{row}"] = out_.get(f"Cloth_Sleeve{k}_{i}_{row}", 0) + x * y * own
        return best4(out_)
    vs = np.linspace(0, 1, 6); rows = [(v, .003) for v in vs] + [(v, -.002) for v in reversed(vs)]
    rings = [[frill_(s, v, a, off) for a in A] for v, off in rows]; ways = [tie(p, v, a) for (v, _), r in zip(rows, rings) for a, p in zip(A, r)]
    ways += [w(np.mean([tuple(p) for p in rings[i]], axis=0)) for i in (0, -1)]; it = iter(ways); f = lambda p: next(it); f.region = "arm"
    first = len(V); bands(rings, ["white"] * 4 + ["ivory"] + ["shade"] * 6, f)
    for i, (v, _) in enumerate(rows):
        for j, a in enumerate(A): TONE[first + i * N + j] = max(0, min(1, .62 + .28 * math.cos(6 * a) * min(1, .3 + v))) if i < 6 else .10
    def hoop_(x, off, edge_=0, n=4): return [U((s * (x + edge_ * (1 - wave(a, n * 2))), .022 + math.sin(a) * (radius(x) + off), height_(x) + math.cos(a) * (radius(x) + off))) for a in A]
    bands([hoop_(.380, .0040, -.030, 2), hoop_(.410, .0066), hoop_(.470, .0066), hoop_(.522, .0046)], ["dark"] * 3, w)
    tube(hoop_(.380, .0052, -.030, 2), .0030, "ivory", w, sides=4, closed=True)
    for turn_ in (0, math.pi / 2, math.pi, -math.pi / 2):          # the diamond on the cuff
        line([U((s * x, .022 + math.sin(turn_ + d) * (radius(x) + .009), height_(x) + math.cos(turn_ + d) * (radius(x) + .009))) for x, d in ((.420, 0), (.448, .5), (.480, 0), (.448, -.5), (.420, 0))], .0022, "gold", w, sides=3, whole=True)
    slab([[U((s * x, .022 + dy, 1.331 + radius(.55) * .80 - (x - .55) * .12)) for dy in np.linspace(-half_, half_, 3)] for x, half_ in ((.548, .019), (.572, .013), (.600, .004))], .003, "dark", w)

# ---------------------------------------------------------------- legs under the dress and tall brown boots, laced, with a turned cuff
def limb(s, z, a, off):
    off -= .010 * step(.72, .84, z)
    x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); A = np.linspace(-math.pi, math.pi, 24 if LOW else 36, False)
    loft([[limb(s, z, a, 0) for a in A] for z in np.linspace(.84, .42, 10)], "skin", w, "SKIN")
    loft([[limb(s, z, a, .0030) for a in A] for z in np.linspace(.46, .31, 5)], "shade", w)
    loft([[limb(s, z, a, .0055) for a in A] for z in np.r_[np.linspace(.33, .22, 5), np.linspace(.18, .10, 4)]], "brown", w)
    bands([[limb(s, z, a, o) for a in A] for z, o in ((.280, .0085), (.297, .0150), (.346, .0170), (.353, .0085))], ["dark", "dark", "brown"], w)
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    for i, z in enumerate((.135, .160, .185, .210)):          # the lacing
        for way in (1, -1): line([limb(s, z + (.022 if q * way > 0 else 0), q, .0095) for q in np.linspace(-.42, .42, 4)], .0022, "ivory", w, sides=3, whole=True)
    bands([[limb(s, z, a, o) for a in A] for z, o in ((.128, .0080), (.122, .0110), (.104, .0110), (.098, .0060))], ["dark"] * 3, fw)
    def hoop2(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.070, .020, .050, .114), (.064, .034, .030, .126), (.042, .040, .022, .116), (.012, .040, .016, .114), (-.014, .040, .012, .102), (-.038, .041, .008, .090), (-.064, .041, .005, .074), (-.088, .036, .004, .060), (-.106, .025, .005, .048), (-.119, .008, .012, .034)]
    bands([hoop2(*r) for r in shoe], ["brown"] * (len(shoe) - 1), fw)
    half = lambda y: float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))
    def block(ys, z0, z1, narrow=.98, colour="dark"):
        loft([[U((s * X + sx * (half(y) * narrow), y, z)) for sx, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z in (z0, (z0 + z1) / 2, z1)], colour, fw)
    block((.030, .050, .066, .072), 0, .036); block((-.024, -.048, -.072, -.092, -.107, -.116), 0, .016, 1.04)

# ---------------------------------------------------------------- the short cape: from the neck to above the elbows, open in front in a narrow wedge
def cape_pt(a, v, off=0):
    """a: round her, 0 the front; v: from the neck (0) to the hem (1)."""
    s, c = math.sin(a), math.cos(a); side = s * s
    top_ = U((s * .062, .030 - c * .062, 1.400))
    z = mix(v, 1.400, 1.355, 1.290, 1.215, 1.160) if side > .5 else mix(v, 1.400, 1.345, 1.280, 1.225, 1.185)
    low = U((s * (.262 + off), .026 - c * (.150 if c > 0 else .158), z))
    x_ = mix(v, .062, .150, .215, .245, .262) + off; y_ = mix(v, .062, .105, .130, .145, .150 if c > 0 else .160) + off
    return U((math.copysign(abs(s) ** .85, s) * x_, .028 - math.copysign(abs(c) ** .85, c) * y_, z + (.026 * math.sin(math.pi * min(1, v * 1.4)) * side)))
def cape_w(p):
    x = abs(p[0]); k = "L" if p[0] > 0 else "R"; w = dict(trunk(p)); arm_ = step(.095, .235, x)
    w = {n: q * (1 - arm_) for n, q in w.items()}
    for n, q in ((f"Fix_{k}_Deltoid", .45), (f"J_Bip_{k}_UpperArm", .40), (f"J_Bip_{k}_Shoulder", .15)): w[n] = w.get(n, 0) + q * arm_
    return best4(w)
cape_w.region = "trunk"
def open_(v): return .10 + .30 * v ** 1.6
NA, NV = (33, 7) if LOW else (57, 11)
g_ = [[cape_pt(open_(v) + (math.tau - 2 * open_(v)) * u, v, .004) for u in np.linspace(0, 1, NA)] for v in np.linspace(0, 1, NV)]
first = len(V); slab(g_, .007, "green", cape_w)
if len(V) > first:
    for i, v in enumerate(np.linspace(0, 1, NV)):
        for j, u in enumerate(np.linspace(0, 1, NA)): TONE[first + i * NA + j] = max(0, min(1, .64 + .18 * math.cos(u * 38) * v - .25 * max(0, .25 - v) * 4))
for v_, r_ in ((.985, .0045), (.86, .0022)):
    line([cape_pt(open_(v_) + (math.tau - 2 * open_(v_)) * u, v_, .011) for u in np.linspace(0, 1, 33 if LOW else 90)], r_, "ivory", cape_w)
for s in (1, -1):
    line([cape_pt(s * open_(v), v, .010) for v in np.linspace(.05, 1, 10)], .0040, "ivory", cape_w)
    a0 = s * 1.45          # the crossed stitches on the shoulder
    for d in (1, -1): line([cape_pt(a0 + d * t * .22, .60 + t * .20, .013) for t in np.linspace(-1, 1, 5)], .0030, "gold", cape_w, whole=True)
    line([cape_pt(a0 + x, v, .013) for x, v in ((0, .34), (.20, .44), (0, .54), (-.20, .44), (0, .34))], .0026, "ivory", cape_w, sides=3, whole=True)
line([cape_pt(math.pi + x, v, .013) for x, v in ((0, .62), (.30, .80), (0, .94), (-.30, .80), (0, .62))], .0028, "ivory", cape_w, sides=3, whole=True)
for s in (1, -1): line([cape_pt(math.pi + s * x, v, .013) for x, v in ((.04, .80), (.45, .90), (.80, .84))], .0026, "ivory", cape_w, sides=3, whole=True)
jewel(U((0, -.098, 1.318)), .024, .024, .008, "gold", there(trunk, "trunk")); jewel(U((0, -.106, 1.318)), .011, .011, .006, "gem", there(trunk, "trunk"))
for s in (1, -1): line([U((0, -.098, 1.310)), U((s * .022, -.102, 1.262)), U((s * .016, -.108, 1.215))], .0042, "green", trunk)

# ---------------------------------------------------------------- the long teal ends of the cape, behind her, torn into points
TW = 33 if LOW else 57; TR = 9 if LOW else 14
def tail_low(u): return .590 + .09 * abs(math.sin(u * math.pi * 6)) ** .6 + .50 * step(.62, .18, abs(2 * u - 1))
def tail_pt(u, v):
    z = 1.205 + (tail_low(u) - 1.205) * v
    return U(((2 * u - 1) * mix(v, .155, .175, .200, .225, .245), mix(v, .140, .165, .198, .230, .248) - .060 * abs(2 * u - 1) ** 2.2, z))
def tail_w(p):
    u = max(0, min(1, p[0] / (2 * max(.19, mix(max(0, min(1, (1.205 - p[2]) / .65)), .155, .175, .200, .225, .245))) + .5)); v = max(0, min(1, (1.205 - p[2]) / .65))
    c = u * (TC - 1); i = min(TC - 2, int(c)); f = c - i; r = v * TP - .5; j = max(0, min(TP - 1, math.floor(r))); g = min(1, max(0, r - j)); n = min(TP - 1, j + 1); own = step(0, .14, v)
    w = {m: q * (1 - own) for m, q in trunk(p).items()}
    for c_, x in ((i, 1 - f), (i + 1, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Cloak_{c_}_{row}"] = w.get(f"Cloth_Cloak_{c_}_{row}", 0) + x * y * own
    return best4(w)
def small_tail(p): top_, low = small_trunk(U((0, 0, 1.205))).z, small_leg(U((.09, 0, .55))).z; t = (1.205 - p.z) / .655; return U((p.x * .94, .012 + (p.y - .012) * .95, top_ + (low - top_) * t))
tail_w.region = small_tail
g_ = [[tail_pt(u, v) for u in np.linspace(0, 1, TW)] for v in np.linspace(0, 1, TR)]
first = len(V); slab(g_, .005, "teal", tail_w)
if len(V) > first:
    for i, v in enumerate(np.linspace(0, 1, TR)):
        for j, u in enumerate(np.linspace(0, 1, TW)): TONE[first + i * TW + j] = max(0, min(1, .50 + .22 * v + .20 * math.cos(u * 44)))

# ---------------------------------------------------------------- the hood: round her head, its rim an oval about her face, falling into the cape behind
def hood_pt(th, ph, off=0):
    """th: from the way forward; ph: round that way, 0 up, positive to her left."""
    back_ = step(1.6, 2.6, th); up = max(0, math.cos(ph))
    peak = math.exp(-((th - 2.15) / .45) ** 2) * up ** 2
    p = MID + U((math.sin(th) * math.sin(ph) * (SIZE.x + .030 + off), -math.cos(th) * (SIZE.y + .026 + off) + .030 * peak, math.sin(th) * math.cos(ph) * (SIZE.z + .024 + off) + .012 * peak))
    low = step(1.530, 1.415, p.z)
    if low > 0: p = U((p.x * (1 + .06 * low), p.y + .014 * low, max(1.372, p.z - .020 * low)))
    return p
def rim(ph): return float(np.interp(abs(ph), [0, .7, 1.4, 2.0, 2.65], [deg(56), deg(58), deg(62), deg(72), deg(100)]))
def hood_w(p):
    low = step(1.520, 1.400, p[2]); return best4({"J_Bip_C_Head": 1 - low, "J_Bip_C_Neck": low * .45, "J_Bip_C_UpperChest": low * .55})
hood_w.region = None
PH = np.linspace(-2.65, 2.65, 33 if LOW else 57); HR = 12 if LOW else 20
g_ = [[hood_pt(rim(ph) + (deg(178) - rim(ph)) * t, ph * (1 + (math.pi / 2.65 - 1) * step(.25, .75, t))) for ph in PH] for t in np.linspace(0, 1, HR)]
first = len(V); slab(g_, .008, "green", hood_w)
if len(V) > first:
    for i, t in enumerate(np.linspace(0, 1, HR)):
        for j, ph in enumerate(PH): TONE[first + i * len(PH) + j] = max(0, min(1, .66 + .16 * math.cos(ph * 9) * t - .20 * step(.7, 1, t)))
    n_ = len(PH) * HR
    for j in range(n_): TONE[first + n_ + j] = .08          # the inside is in her shadow
line([hood_pt(rim(ph) + .02, ph, .004) for ph in np.linspace(-2.6, 2.6, 30 if LOW else 80)], .0040, "ivory", hood_w)
line([hood_pt(rim(ph) + .22, ph, .006) for ph in np.linspace(-2.2, 2.2, 30 if LOW else 80)], .0028, "ivory", hood_w)
loft([[U((math.sin(a) * r, y - math.cos(a) * r * .9, z)) for a in np.linspace(0, math.tau, 24 if LOW else 36, False)] for z, r, y in ((1.372, .108, .052), (1.402, .096, .048), (1.430, .070, .044))], "green", trunk) if False else None

def drape_pt(a, t):
    top_ = U((math.sin(a) * .100, .048 - math.cos(a) * .100, 1.510))
    low = cape_pt(a, .46 + .16 * max(0, -math.cos(a)) ** 2, .016)
    p = top_.lerp(low, t); return p + U((math.sin(a), -math.cos(a), 0)) * .006 * math.sin(math.pi * t)
AD = np.linspace(1.05, math.tau - 1.05, 29 if LOW else 49)
g_ = [[drape_pt(a, t) for a in AD] for t in np.linspace(0, 1, 5 if LOW else 8)]
first = len(V); slab(g_, .006, "green", hood_w)
if len(V) > first:
    n_ = len(g_) * len(AD)
    for i in range(len(g_)):
        for j, a in enumerate(AD): TONE[first + i * len(AD) + j] = .52 + .18 * math.sin(math.pi * i / (len(g_) - 1)) + .08 * math.cos(a * 11)
line([drape_pt(a, 1.0) + U((math.sin(a), -math.cos(a), 0)) * .006 for a in AD], .0030, "ivory", hood_w)

# ---------------------------------------------------------------- black hair: a fringe parted a little to her right, long strands at the cheeks, two braids down her front
def line_(az):
    return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
M_ = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, M_, False)
loft([[skull(az, line_(az), -.016) for az in A]] + [[skull(az, line_(az) + (deg(85) - line_(az)) * t, .004) for az in A] for t in np.linspace(0, 1, 11)], "hair", HEADW, "HAIR")
FRW = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2")]
for pts, wide, lift_, dark, side, i in (
        (((-12, 1.704), (-34, 1.690), (-54, 1.650), (-68, 1.592), (-76, 1.530), (-86, 1.490)), .032, .016, .02, 1, 0),
        (((-12, 1.706), (-28, 1.688), (-40, 1.654), (-48, 1.608), (-56, 1.550)), .028, .0120, 0, 1, 0),
        (((-11, 1.706), (-18, 1.680), (-27, 1.648), (-34, 1.610), (-40, 1.575)), .022, .0075, .03, 1, 0),
        (((-12, 1.706), (-2, 1.686), (6, 1.652), (9, 1.614), (6, 1.578)), .020, .0100, 0, -1, 1),
        (((-10, 1.706), (10, 1.690), (23, 1.660), (31, 1.622), (33, 1.586)), .026, .0060, .02, -1, 1),
        (((-10, 1.706), (22, 1.692), (42, 1.658), (52, 1.610), (58, 1.550)), .030, .0130, 0, -1, 2),
        (((-10, 1.704), (32, 1.690), (58, 1.650), (72, 1.592), (80, 1.530), (90, 1.492)), .032, .0170, .02, -1, 2)):
    sweep(pts, wide * 1.22, FRW[i], lift_, end=.0005, dark=dark, side=side)
fall = lambda u: min(1, .04 + 2.6 * u) * (1 - max(0, (u - .45) / .55) ** 1.3)
for s, k in ((1, "L"), (-1, "R")):
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name])
    lock([skull(s * deg(56), deg(46), -.010), skull(s * deg(72), deg(22), .014), U((s * .130, -.022, 1.545)), U((s * .128, -.030, 1.480)), U((s * .120, -.048, 1.420)), U((s * .112, -.070, 1.372)), U((s * .122, -.092, 1.335))], .016, weight=w, shape=fall, n=16 if LOW else 24)
    # the braid: a soft core and lobes that lean into each other
    name = f"Hair_braid{k}"; pts = LOCKS[name]; tied = along(name, pts, "J_Bip_C_Head"); zz = [-p.z for p in pts]
    def mid(z): return U((float(np.interp(-z, zz, [p.x for p in pts])), float(np.interp(-z, zz, [p.y for p in pts])), z))
    lock([skull(s * deg(100), deg(12), -.012), skull(s * deg(92), deg(-20), .000), mid(1.475), mid(1.440)], .030, weight=tied, shape=lambda u: .8, n=8)
    z0, z1 = 1.455, pts[-1].z + .055
    lock([mid(z) for z in np.linspace(z0 + .01, z1, 16)], .016, "deep", .80, tied, U((0, .05, 1.2)), lambda u: 1 - .40 * u, 16 if LOW else 28)
    count = 8 if LOW else 10
    for i in range(count * 2):
        t = i / (count * 2 - 1); z = z0 - t * (z0 - z1); d = 1 if i % 2 else -1; wide = .022 - .007 * t; c = mid(z); half = .032 - .009 * t
        start, stop = c + U((d * wide * .85, .002, half)), c + U((-d * wide * .35, -.005, -half))
        tube([start.lerp(stop, u) + U((d * .006 * math.sin(u * math.pi), -.004 * math.sin(u * math.pi), 0)) for u in np.linspace(0, 1, 9)], lambda u: wide * .78 * (1.10 if LOW else 1) * math.sin(math.pi * min(1, .08 + u * .88)) ** .75 + .0015, "hair" if d > 0 else "mid", tied, "HAIR", 8)
    end = mid(z1 - .004); WHOLE = True
    tube([mid(z1 + .010), end, mid(z1 - .014)], lambda u: .0115, "gold", tied, "CLOTH", 8); WHOLE = False
    for x, dz in ((0, 0), (.014, .012), (-.013, .020)):
        lock([mid(z1 - .010), mid(z1 - .032) + U((x, 0, 0)), mid(z1 - .060) + U((x * 2.2, -.003, dz))], .011, "hair", .6, tied, U((0, .05, 1.0)), lambda u: math.sin(min(1, .25 + u * 1.2) * math.pi / 2) * (1 - max(0, (u - .4) / .6) ** 1.6))
for s in (1, -1):          # green drops at her ears
    ear = U((s * .122, -.004, 1.492)); line([ear, ear + U((0, 0, -.020))], .0014, "gold", HEADW, sides=3); jewel(ear + U((0, 0, -.036)), .0085, .018, .005, "gem", HEADW)
