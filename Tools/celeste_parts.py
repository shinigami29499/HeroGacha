"""celeste_parts.py: clothes, hair, laurel and staff of Celestia after the owner's sheet of 31 December 2026. Run by make_celeste.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Heights of the grown body: chin 1.45, collar 1.41 to 1.35, belt 1.07 to 1.02, hems of the skirt .885, .775 and .715, stockings up to .66, shoes up to .12."""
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

# ---------------------------------------------------------------- trunk: bare shoulders and upper back, the white corset
loft([[around(z, a) for a in ANGLES] for z in (1.17, 1.20, 1.23, 1.26, 1.28, 1.30, 1.32, 1.34, 1.355, 1.368, 1.382)], "skin", trunk, "SKIN")
def top(a):
    """The upper edge of the corset: two round cups in front with a dip between them, high at the sides, low over the back."""
    d = abs(wrap(a))
    return float(np.interp(d, [0, .18, .45, .80, 1.15, 1.60, 2.10, 2.50, math.pi], [1.243, 1.262, 1.280, 1.268, 1.240, 1.225, 1.215, 1.190, 1.180]))
FR = (0, .10, .22, .34, .46, .58, .70, .82, .91, 1)
def corset(t, a, off=.0045): return around(1.00 + (top(a) - 1.00) * t, a, off)
k0, v0, f0 = len(C), len(V), len(F)
loft([[corset(t, a) for a in ANGLES] for t in FR], "white", trunk)
if len(C) > k0:                                            # black panels down both sides, as on the sheet
    for b in range(len(FR) - 1):
        for i, a in enumerate(ANGLES):
            d = abs(wrap(a + math.pi / ROUND))
            if 1.02 < d < 1.95 and FR[b] < .80: C[k0 + b * ROUND + i] = "black"
# gold along the upper edge, a black lining that shows above the cups
tube([corset(1.0, a, .0060) for a in np.linspace(0, math.tau, 40 if LOW else 72, False)], .0036, "gold", trunk, sides=4, closed=True)
for s in (1, -1):
    line([around(top(s * d) + .009 * max(0, 1 - abs(d - .45) / .45), s * d, .0048) for d in np.linspace(.12, .95, 8)], .0042, "black", trunk)
    # the seams of the fitted bodice and a drawn curl on each cup
    for way in (((.022, 1.232), (.040, 1.170), (.028, 1.100), (.034, 1.050)), ((.078, 1.250), (.066, 1.180), (.064, 1.100), (.072, 1.050))):
        line([front(s * x, z, .0062) for x, z in way], .0022, "gold", trunk)
    if True:
        for way in (((.020, 1.244), (.038, 1.256), (.062, 1.262), (.080, 1.254), (.072, 1.242), (.060, 1.247)), ((.038, 1.256), (.044, 1.240), (.058, 1.232)), ((.080, 1.254), (.092, 1.246), (.098, 1.232))):
            line([front(s * x, z, .0068) for x, z in way], .0024, "gold", trunk, sides=3, whole=True)
    # the gold edge of the black side panel
    line([corset(t, s * 1.02, .0060) for t in np.linspace(0, .80, 7)], .0026, "gold", trunk); line([corset(t, s * 1.95, .0060) for t in np.linspace(0, .80, 7)], .0026, "gold", trunk)
    for t in (.14, .30, .46, .62):                          # black side lacing
        line([corset(t, s * 1.10, .0062), corset(t + .12, s * 1.85, .0062)], .0022, "black", trunk); line([corset(t + .12, s * 1.10, .0062), corset(t, s * 1.85, .0062)], .0022, "black", trunk)
# the front: a black strip laced crosswise, a blue stone at the neckline and one on the breastbone
line([front(0, z, .0058) for z in np.linspace(1.045, 1.205, 8)], .0085, "black", trunk, sides=5)
for z in (1.052, 1.090, 1.128, 1.166):
    for s in (1, -1): line([front(s * .026, z, .0100), front(0, z + .017, .0150), front(-s * .026, z + .034, .0100)], .0031, "black", trunk)
    for s in (1, -1): jewel(front(s * .028, z, .0110), .0048, .0048, .003, "gold", there(trunk, "trunk"))
stone(front(0, 1.238, .0090), .0085, .0140, there(trunk, "trunk"))
stone(front(0, 1.200, .0100), .0070, .0125, there(trunk, "trunk"))

# ---------------------------------------------------------------- the back: lacing under the low edge
def back_(x, z, off=.008): w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; return around(z, math.pi - math.asin(max(-1, min(1, x / w))), off)
for z in (1.052, 1.082, 1.112, 1.142):
    for s in (1, -1):
        line([back_(s * .026 * (1 - 2 * t), z + .030 * t) for t in np.linspace(0, 1, 4)], .0030, "silver", trunk)
        jewel(back_(s * .028, z, .009), .0042, .0042, .0028, "silver", there(trunk, "trunk"), out=(0, 1, 0))
for s in (1, -1):
    line([back_(s * .034, z, .0075) for z in np.linspace(1.045, 1.178, 6)], .0024, "gold", trunk)
    bow_c = back_(0, 1.176, .012)
bow(bow_c, (1, 0, 0), (0, 0, 1), (0, 1, 0), .030, .010, .0036, "silver", there(trunk, "trunk"))
for i in range(2):
    name = f"Ribbon_lace_{i}"; pts = CHARMS[name]; strip([U((p.x, p.y + .004, p.z)) for p in pts], lambda u: .0034, (0, 1, 0), "silver", there(along(name, pts), None), notch=False)

# ---------------------------------------------------------------- collar: high, white with a gold edge, a gold plate with a large blue stone, points down the front and over the upper back
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
A = np.linspace(0, math.tau, 24 if LOW else 40, False); dip = lambda a: .010 * math.exp(-(wrap(a) / .30) ** 2)
bands([[neck(1.362, .066, a) for a in A], [neck(1.386, .0575, a) for a in A], [neck(1.414 - dip(a), .0548, a) for a in A], [neck(1.424 - dip(a), .0570, a) for a in A], [neck(1.424 - dip(a), .0505, a) for a in A], [neck(1.38, .050, a) for a in A]],
      ["white", "white", "gold", "gold", "white"], trunk)
tube([neck(1.368, .0668, a) for a in np.linspace(0, math.tau, 32, False)], .0032, "gold", trunk, sides=4, closed=True)
def flap(a, v, a_end, drop):
    """A flat point of the collar: v = 0 round the neck, v = 1 on the chest or back."""
    low = around(1.362 - drop * max(0, 1 - abs(wrap(a - (0 if drop < .08 else 0))) / a_end) - .004, a, .010); return neck(1.372, .064, a).lerp(low, v)
for mid_, half_, drop, z_hi in ((0, 1.00, .070, 1.352), (math.pi, 1.20, .082, 1.352)):
    us = np.linspace(-1, 1, 11 if LOW else 17)
    def pt(u, v):
        a = mid_ + u * half_; hi = neck(1.372, .064, a); lo = around(1.352 - drop * (1 - abs(u)) ** 1.1, mid_ + u * half_ * .92, .011); return hi.lerp(lo, v)
    slab([[pt(u, v) for u in us] for v in (0, .5, 1)], .0035, "white", trunk)
    line([pt(u, 1.0) + U((0, -.004 if mid_ == 0 else .004, 0)) for u in us], .0036, "gold", trunk, sides=5)
    line([pt(u * .84, .72) + U((0, -.004 if mid_ == 0 else .004, 0)) for u in us], .0017, "gold", trunk, sides=3)
stone(neck(1.362, .078, 0) + U((0, -.008, -.002)), .0135, .0185, there(trunk, "trunk"))
for s in (1, -1):          # black straps from the collar to the edge of the corset, round the bare chest
    line([front(s * x, z, .0080) for x, z in ((.040, 1.352), (.066, 1.320), (.084, 1.285), (.088, 1.258))], .0062, "black", trunk, sides=5)
    line([front(s * x, z, .0105) for x, z in ((.036, 1.350), (.060, 1.318), (.077, 1.286), (.081, 1.262))], .0022, "gold", trunk)

# ---------------------------------------------------------------- short skirt: a dark under-skirt, a white one with pointed hems, short white panels on top
def small_skirt(p):
    top_, low = small_trunk(U((0, 0, SKTOP))).z, small_leg(U((.09, 0, .75))).z; t = (SKTOP - p.z) / (SKTOP - .75)
    return U((p.x * mix(t, .915, .96), .012 + (p.y - .012) * mix(t, .93, .96), top_ + (low - top_) * t))
def on_skirt(a, z):
    """Weights of a point of the skirt: the trunk at the top, further down the two nearest chains."""
    d = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); own = step(.05, .28, d); p = skirt(a, z)
    w = {n: x * (1 - own) for n, x in trunk(p).items()}; c = (a / math.tau * SKC) % SKC; i = int(c); f = c - i; r = d * (SKR - 1) - .5; j = max(0, min(SKR - 2, math.floor(r))); g = min(1, max(0, r - j)); n = min(SKR - 2, j + 1)
    for chain_, x in ((i % SKC, 1 - f), ((i + 1) % SKC, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    return best4(w)
def skirt_way(off=0): return there(lambda p: on_skirt(math.atan2(p[0], -(p[1] - .006)), p[2]), small_skirt)
SA = np.linspace(-math.pi, math.pi, 64 if LOW else 96, False)
def pointed(a, n, turn_=0):
    """0 between the points of a hem, 1 at a point: sharp tips with round hollows."""
    x = ((a - turn_) / math.tau * n) % 1; return (abs(x - .5) * 2) ** 2.2
def layer(off, hem, colour, inner, rows, open_=0, lit=True):
    ts = np.r_[np.linspace(0, .86, rows), .93, 1]
    def height(a, t): return sash_z(a) + (hem(a) - sash_z(a)) * t
    outer = [[skirt(a, height(a, t), off + .0045) for a in SA] for t in ts]
    under = [[skirt(a, height(a, t), off) for a in SA] for t in (1, .86, .5, .15, 0)]
    ties = [on_skirt(a, height(a, t)) for t in list(ts) + [1, .86, .5, .15, 0] for a in SA]
    ties_region[0] = small_skirt; first = len(V)
    ring(outer, under, [colour] * (len(ts) - 2) + ["gold"] * 2 + [inner] * 5, ties)          # the gold edge is part of the cloth: tubes with outlines turned the small skirt brown
    for i, t in enumerate(ts):
        for j, a in enumerate(SA): TONE[first + i * len(SA) + j] = max(0, min(1, .60 + (.34 if lit else .10) * math.cos(FOLDS * a) * min(1, .35 + t) - .50 * max(0, 1 - t / .40)))
    for i in range(len(under) * len(SA)): TONE[first + len(ts) * len(SA) + i] = .08
def edge(off, hem, r, lift_=0, colour="gold", a0=-math.pi, a1=math.pi, n=None):
    if LOW: return                                       # the fight body has only the gold in the cloth
    n = n or 160
    line([skirt(a, hem(a) + lift_, off + .0062) for a in np.linspace(a0, a1, n)], r, colour, skirt_way())
under_hem = lambda a: .716 + .006 * math.cos(FOLDS * 2 * a)
mid_hem = lambda a: .800 - .030 * pointed(a, 8, math.pi / 8)
top_hem = lambda a: .920 - .062 * pointed(a, 8)
layer(.000, under_hem, "black", "black", 8 if LOW else 11, lit=False)
edge(.000, under_hem, .0024, .016)
if not LOW:
    for i in range(16):
        a = -math.pi + math.tau * (i + .5) / 16
        fleur(lambda x, y: skirt(a + x / .21, .734 + y, .010), None, skirt_way(), .036)
layer(.010, mid_hem, "white", "shade", 7 if LOW else 10)
edge(.010, mid_hem, .0045); edge(.010, mid_hem, .0019, .016)
if not LOW:
    for i in range(16):
        a = -math.pi + math.tau * (i + .5) / 16
        fleur(lambda x, y: skirt(a + x / .20, mid_hem(a) + .020 + y, .0205), None, skirt_way(), .058)
layer(.021, top_hem, "white", "shade", 6 if LOW else 8)
edge(.021, top_hem, .0050); edge(.021, top_hem, .0020, .018)
for i in range(8):          # a small gold leaf above each point
    a = -math.pi + math.tau * i / 8
    jewel(skirt(a, top_hem(a) + .030, .030), .0052, .0125, .003, "gold", skirt_way(), out=(math.sin(a), -math.cos(a), 0))
# the dark tabard down the front, pointed, with a gold edge and drawn gold
TAB = (-.30, .30)
def tab_low(u): return .800 - .045 * (1 - abs(u))
def tab(u, v, off=.041): a = u * (.20 + .14 * v); return skirt(a, sash_z(a) - .012 + (tab_low(u) - sash_z(a) + .012) * v, off)
us = np.linspace(-1, 1, 9); vs = np.linspace(0, 1, 7 if LOW else 10)
g_ = [[tab(u, v) for u in us] for v in vs]; first = len(V); ties_ = skirt_way(); slab(g_, .004, "navy", there(ties_, small_skirt))
for u in (-1, 1): line([tab(u, v, .046) for v in np.linspace(0, 1, 12)], .0046, "gold", skirt_way())
line([tab(u, 1, .046) for u in np.linspace(-1, 1, 13)], .0046, "gold", skirt_way())
if True:
    for u in (-1, 1):
        line([tab(u * .72, v, .047) for v in np.linspace(.05, .88, 12)], .0024, "gold", skirt_way(), sides=3)
    line([tab(u * .72, .88 + .09 * (1 - abs(u)), .047) for u in np.linspace(-1, 1, 9)], .0024, "gold", skirt_way(), sides=3)
    fleur(lambda x, y: tab(x / .060, .82 - y / .20, .048), None, skirt_way(), .085)
    for s in (1, -1): line([tab(s * u, v, .048) for u, v in ((.0, .42), (.30, .34), (.46, .42), (.34, .50), (.0, .62))], .0028, "gold", skirt_way(), sides=3, whole=True)
# short white trousers under the skirt
def hoop(s, z, x, rx, ry): return [U((s * x + rx * math.cos(a), .002 + ry * math.sin(a), z)) for a in np.linspace(0, math.tau, 24, False)]
loft([[around(z, a, -.002) for a in ANGLES] for z in (1.02, 1.0, .96, .92, .88, .85, .83)], "black", pelvis)
for s in (1, -1): loft([hoop(s, *r) for r in ((.90, .066, .062, .078), (.86, .075, .062, .080), (.82, .082, .057, .075))], "black", pelvis)

# ---------------------------------------------------------------- belt: broad and dark with gold, a shield at the front, chains with charms, a second strap slanting to the back
AS = np.linspace(-math.pi, math.pi, 40 if LOW else 64, False)
def belt(a, dz, off): z = sash_z(a) + dz; return skirt(a, z, off) if z < SKTOP else around(z, a, off + .006)
def band_(low_, high_, off, colour):
    rows = np.linspace(high_, low_, 4); outer = [[belt(a, d, off) for a in AS] for d in rows]; inner = [[belt(a, d, off - .012) for a in AS] for d in reversed(rows)]
    ties_region[0] = small_skirt; ring(outer, inner, [colour] * 8, [trunk(p) for r in outer + inner for p in r])
band_(-.026, .030, .036, "navy")
for d in (.031, -.027): tube([belt(a, d, .037) for a in np.linspace(0, math.tau, 48 if LOW else 80, False)], .0036, "gold", there(trunk, small_skirt), sides=4, closed=True)
if not LOW:
    for s in (1, -1):
        for k in range(5):
            a0 = s * (.55 + .50 * k); line([belt(a0 + s * t, .002 + .012 * math.sin(t * 16), .040) for t in np.linspace(0, .36, 10)], .0019, "gold", there(trunk, small_skirt), sides=3, whole=True)
def on_belt(): return there(trunk, small_skirt)
at = belt(0, 0, .044)
jewel(at, .030, .036, .010, "gold", on_belt()); jewel(at + U((0, -.008, .002)), .013, .019, .006, "gold", on_belt())
# the slanting strap: from the shield down to her right hip and round the back
def strap_z(a): d = wrap(a); return sash_z(a) - .030 - .060 * math.exp(-((d - 1.9) / 1.0) ** 2) - .030 * math.exp(-((d + 1.9) / 1.0) ** 2)
line([skirt(a, strap_z(a), .040) for a in np.linspace(.15, math.tau - .15, 40 if LOW else 70)], .0075, "black", skirt_way(), sides=5)
if not LOW: line([skirt(a, strap_z(a) + .007, .045) for a in np.linspace(.15, math.tau - .15, 40 if LOW else 70)], .0018, "gold", skirt_way(), sides=3)
def chain_of(pts, weight, r=.0030):
    """A chain of small links along pts."""
    q = eased(pts, 40); d = [0]
    for a, b in zip(q, q[1:]): d.append(d[-1] + float(np.linalg.norm(b - a)))
    n = max(3, int(d[-1] / (.022 if LOW else .013)))
    for i in range(n):
        s = d[-1] * (i + .5) / n; p = U([float(np.interp(s, d, q[:, k])) for k in range(3)]); way = U([float(np.interp(s + .004, d, q[:, k]) - np.interp(s - .004, d, q[:, k])) for k in range(3)])
        out = U((p.x, p.y - .01, 0)).normalized(); flat = out.cross(way) if i % 2 else out
        global WHOLE
        old, WHOLE = WHOLE, True; link(p, way, flat, .0072, .0038, r * (1.06 if LOW else .75), "gold", weight); WHOLE = old
# two loops of chain across the front, as on the sheet
chain_of([skirt(a, sash_z(a) - .030 - .045 * math.sin(math.pi * t), .052) for t, a in zip(np.linspace(0, 1, 9), np.linspace(-.05, -1.25, 9))], skirt_way())
chain_of([skirt(a, sash_z(a) - .025 - .028 * math.sin(math.pi * t), .052) for t, a in zip(np.linspace(0, 1, 7), np.linspace(.08, .80, 7))], skirt_way())
chain_of([skirt(a, sash_z(a) - .028 - .040 * math.sin(math.pi * t), .050) for t, a in zip(np.linspace(0, 1, 9), np.linspace(2.4, 4.1, 9))], skirt_way())
for i in range(6):
    name = f"Ribbon_charm_{i}"; pts = CHARMS[name]; w = there(along(name, pts), small_skirt); out = U((pts[0].x, pts[0].y, 0)).normalized(); tip = pts[-1]
    chain_of(pts, w, .0030)
    if i in (0, 3, 4):
        crystal(tip + U((0, 0, .004)) + out * .004, tip + U((0, 0, -.052)) + out * .004, .012, "gem", w, sides=6); ball(tip + out * .004, (.0075,) * 3, "gold", w, n=8, m=6)
    else:
        jewel(tip + U((0, 0, -.016)), .011, .024, .004, "gold", w, out=out); line([tip + U((0, 0, -.014)) - out.cross(U((0, 0, 1))) * .016, tip + U((0, 0, -.014)) + out.cross(U((0, 0, 1))) * .016], .0028, "gold", w, whole=True)

# ---------------------------------------------------------------- arms: bare shoulders, a black band and two white frills, long black sleeves to the hand with gold cuffs
def radius(x): return float(np.interp(x, [.060, .085, .105, .125, .155, .19, .23, .30, .36, .40, .45, .50, .55], [.037, .041, .042, .040, .0335, .031, .030, .0285, .0262, .027, .027, .0235, .0205]))
def height_(x): return float(np.interp(x, [.060, .105, .155], [1.313, 1.322, 1.330]))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    def round_(x, off=0, n=20 if LOW else 24): r = radius(x) + off; return [U((s * x, .022 + r * math.cos(a), height_(x) + r * math.sin(a))) for a in np.linspace(0, math.tau, n, False)]
    loft([round_(x) for x in (.060, .078, .092, .105, .120, .138, .158, .180, .205, .232, .262)], "skin", w, "SKIN")
    loft([round_(x, .0016) for x in (.205, .232, .268, .305, .340, .368, .385, .405, .425, .450, .485, .520, .550)], "black", w)
    N = 28 if LOW else 42; A = np.linspace(0, math.tau, N, False)
    def tie(p, v, a):
        own = step(.25, .80, v); u = a / math.tau * 8; c = int(u) % 8; f = u - int(u); r = (v - .30) / .35 - .5; j = max(0, min(1, math.floor(r))); g = min(1, max(0, r - j)); n = min(1, j + 1)
        out_ = {m: x * (1 - own) for m, x in w(p).items()}
        for i, x in ((c, 1 - f), ((c + 1) % 8, f)):
            for row, y in ((j, 1 - g), (n, g)): out_[f"Cloth_Sleeve{k}_{i}_{row}"] = out_.get(f"Cloth_Sleeve{k}_{i}_{row}", 0) + x * y * own
        return best4(out_)
    def ruffle(v0_, v1_, lift_, teeth):
        vs = np.linspace(v0_, v1_, 5); rows = [(v, lift_) for v in vs] + [(v, lift_ - .004) for v in reversed(vs)]
        at_ = lambda v, a, off: frill_(s, v, a, off) + U((s * .010 * (v - v0_) / (v1_ - v0_) * (wave(a, teeth) - .5), 0, 0))
        rings = [[at_(v, a, off) for a in A] for v, off in rows]; ways = [tie(p, v, a) for (v, _), r in zip(rows, rings) for a, p in zip(A, r)]
        ways += [w(np.mean([tuple(p) for p in rings[i]], axis=0)) for i in (0, -1)]; it = iter(ways); f = lambda p: next(it); f.region = "arm"
        first = len(V); bands(rings, ["white"] * 4 + ["shade"] * 5, f)
        for i, (v, _) in enumerate(rows):
            for j, a in enumerate(A): TONE[first + i * N + j] = max(0, min(1, .62 + .36 * math.cos(7 * a) * min(1, .3 + v))) if i < 5 else .06
        for v, r in ((v1_, .0030), (v1_ - .08, .0016)):
            line([at_(v, a, lift_ + .0016) for a in np.linspace(0, math.tau, 24 if LOW else 44)], r, "gold", there(lambda p, v=v: tie(U(p), v, math.atan2(p[1] - .022, p[2] - 1.331) % math.tau), "arm"), sides=4)
    ruffle(0, .66, .007, 12); ruffle(.40, 1.0, .000, 14)
    def hoop_(x, off, edge_=0, n=4): return [U((s * (x + edge_ * (1 - wave(a, n * 2))), .022 + math.sin(a) * (radius(x) + off), height_(x) + math.cos(a) * (radius(x) + off))) for a in A]
    bands([hoop_(.138, .002), hoop_(.146, .022), hoop_(.170, .024), hoop_(.176, .006)], ["black", "black", "black"], w)          # the black band the frills hang from
    tube(hoop_(.150, .024), .0030, "gold", w, sides=4, closed=True); tube(hoop_(.256, .0050), .0040, "gold", w, sides=5, closed=True)
    # the bracer: a little thicker than the sleeve, gold edges, a point towards the elbow
    bands([hoop_(.372, .0026, -.030, 2), hoop_(.400, .0070), hoop_(.455, .0070), hoop_(.500, .0056), hoop_(.522, .0034)], ["black"] * 4, w)
    tube(hoop_(.372, .0040, -.030, 2), .0036, "gold", w, sides=4, closed=True); tube(hoop_(.400, .0082), .0030, "gold", w, sides=4, closed=True); tube(hoop_(.522, .0046), .0036, "gold", w, sides=4, closed=True)
    if not LOW:
        for turn_ in (0, math.pi / 2, math.pi, -math.pi / 2):
            pts = [(.412, 0), (.432, .30), (.452, .08), (.470, -.28), (.492, 0)]
            line([U((s * x, .022 + math.sin(turn_ + d) * (radius(x) + .009), height_(x) + math.cos(turn_ + d) * (radius(x) + .009))) for x, d in pts], .0018, "gold", w, sides=3, whole=True)
    # over the back of the hand a point of the sleeve, held by a loop round the middle finger
    slab([[U((s * x, .022 + dy, 1.331 + radius(.55) * .80 - (x - .55) * .12)) for dy in np.linspace(-half_, half_, 3)] for x, half_ in ((.548, .019), (.572, .013), (.600, .004))], .003, "black", w)
    line([U((s * x, .022 + dy, 1.331 + radius(.55) * .80 - (x - .55) * .12 + .002)) for x, dy in ((.550, -.020), (.575, -.013), (.602, 0), (.575, .013), (.550, .020))], .0020, "gold", w)

# ---------------------------------------------------------------- legs: bare above, dark stockings with gold tops, gold shoes with a dark ankle strap and a block heel
def limb(s, z, a, off):
    off -= .010 * step(.72, .84, z)                        # slim under the skirt
    x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); A = np.linspace(-math.pi, math.pi, 24 if LOW else 36, False)
    loft([[limb(s, z, a, 0) for a in A] for z in np.linspace(.84, .63, 8)], "skin", w, "SKIN")
    top_ = lambda a: .668 + .012 * max(0, math.cos(a)) ** 6
    bands([[limb(s, top_(a), a, -.001) for a in A], [limb(s, top_(a), a, .0038) for a in A]]
          + [[limb(s, z, a, .0032) for a in A] for z in np.r_[np.linspace(.62, .52, 4), np.linspace(.49, .43, 4), np.linspace(.39, .10, 8)]], ["black"] * 17, w)
    line([limb(s, top_(a) - .004, a, .0055) for a in np.linspace(-math.pi, math.pi, 40)], .0040, "gold", w)
    line([limb(s, top_(a) - .022, a, .0050) for a in np.linspace(-math.pi, math.pi, 40)], .0018, "gold", w, sides=3)
    if not LOW:
        for way in ([(0, .640), (0, .612), (0, .590)], [(0, .620), (-.30, .632), (-.55, .645), (-.80, .640)], [(0, .620), (.30, .632), (.55, .645), (.80, .640)], [(-.24, .642), (-.14, .626), (0, .620), (.14, .626), (.24, .642)]):
            line([limb(s, z, a, .0058) for a, z in way], .0022, "gold", w, sides=3, whole=True)
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    bands([[limb(s, .150, a, .0036) for a in A], [limb(s, .146, a, .0100) for a in A], [limb(s, .120, a, .0100) for a in A], [limb(s, .116, a, .0036) for a in A]], ["black", "black", "black"], fw)          # the strap round the ankle
    for z in (.146, .120): tube([limb(s, z, a, .0105) for a in np.linspace(-math.pi, math.pi, 28, False)], .0022, "steel", fw, sides=4, closed=True)
    jewel(limb(s, .133, s * 1.2, .014), .010, .011, .004, "gold", there(fw, "leg"), out=(s, -.4, 0))
    def hoop2(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.070, .018, .056, .112), (.064, .030, .048, .124), (.042, .036, .042, .112), (.012, .036, .032, .112), (-.014, .036, .022, .100), (-.038, .037, .012, .086), (-.064, .037, .005, .068), (-.088, .032, .003, .054), (-.106, .021, .004, .041), (-.119, .007, .010, .030)]
    n_dark = 4; bands([hoop2(*r) for r in shoe], ["gold"] * 2 + ["black"] * n_dark + ["gold"] * (len(shoe) - 3 - n_dark), fw)
    half = lambda y: float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))
    def block(ys, z0, z1, narrow=.95, colour="gold"):
        loft([[U((s * X + sx * (half(y) * narrow), y, z)) for sx, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z in (z0, (z0 + z1) / 2, z1)], colour, fw)
    block((.034, .050, .066, .072), 0, .056)
    block((-.024, -.048, -.072, -.092, -.107, -.116), 0, .010, 1.02, "steel")
    jewel(U((s * X, -.096, .046)), .011, .018, .005, "gold", there(fw, "leg"), out=(0, -.7, .7))

# ---------------------------------------------------------------- hair: silver, to the upper back, straight with pointed tips that flick
def line_(az):
    return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
M_ = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, M_, False)
loft([[skull(az, line_(az), -.016) for az in A]] + [[skull(az, line_(az) + (deg(85) - line_(az)) * t, .004) for az in A] for t in np.linspace(0, 1, 11)], "hair", HEADW, "HAIR")
ZS = [mane(.5, v).z for v in MANE]
MAIN = sorted((u, k) for k, u in SIDE.items()); ALL = sorted(MAIN + [(u, k) for k, (_, u) in BESIDE.items()])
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
def mantle_(off, long_, colour, cols, rows):
    ends = lambda u: long_ * (.90 + .10 * math.sin(math.pi * u) ** .5 - .07 * (round(u * (cols - 1)) % 2))
    us = np.linspace(0, 1, cols); vs = np.r_[np.linspace(0, .30, 8), np.linspace(.30, 1, rows - 7)[1:]]
    pts = [[(fall_ if colour == "hair" else mane)(u, max(ends(u) * t, 0 if colour == "hair" else .03), off) for u in us] for t in vs]; G = np.array([[tuple(p) for p in r] for r in pts]); R, N = G.shape[:2]
    nrm = np.cross(np.gradient(G, axis=1), np.gradient(G, axis=0)); nrm /= np.linalg.norm(nrm, axis=2, keepdims=True) + 1e-9; nrm *= 1 if nrm[R // 2, N // 2, 1] > 0 else -1
    fat = np.array([[.014 * (1 - .8 * t) * (.25 + .75 * min(1, t * 6)) for _ in us] for t in np.linspace(0, 1, R)])[..., None]; v_ = list(G.reshape(-1, 3)) + list((G - nrm * fat).reshape(-1, 3)); o = R * N; f = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]
    it = iter([on_mane(U(p), u) for u, p in zip(list(us) * R * 2, v_)]); first = len(V); add(v_, f, colour, lambda p: next(it), "HAIR"); P[-len(v_):] = [None] * len(v_)
    if len(V) == first + len(v_):
        for i in range(o):
            u, t = float(us[i % N]), float(vs[i // N]); TONE[first + i] = .70 - .08 * math.cos(u * 31) ** 2 + .26 * math.exp(-((t - .20) / .05) ** 2); TONE[first + o + i] = .16
mantle_(-.004, .96, "hair", 33 if LOW else 49, 20 if LOW else 28)
mantle_(-.026, .99, "deep", 21 if LOW else 31, 14 if LOW else 18)
def hanging(u):
    f = lambda p: on_mane(U(p), u); f.region = None; return f
soft = lambda u: min(1, .08 + 2.4 * u) * (1 - max(0, (u - .55) / .45) ** 1.3)
def run(u, v1, off, flick, out):
    """A lock that runs down the hair and ends in a point that turns outwards."""
    pts = [fall_(u, .03 + (v1 - .03) * t, off * step(0, .25, t) - .012 * (1 - step(0, .18, t))) for t in np.linspace(0, 1, 12)]; end = pts[-1]; side = U((out, .35, 0)).normalized()
    return pts + [end + side * flick * .55 + U((0, 0, -.018)), end + side * flick + U((0, 0, -.022))]
for i, (u, v1, wide, off, flick, out) in enumerate(((.02, .84, .026, .008, .034, -1), (.12, .99, .036, .016, .026, -1), (.24, .88, .030, .024, .016, -1), (.36, 1.02, .040, .014, .012, -.6), (.50, .97, .034, .022, .004, 0),
        (.64, 1.02, .040, .014, .012, .6), (.76, .88, .030, .024, .016, 1), (.88, .99, .036, .016, .026, 1), (.98, .84, .026, .008, .034, 1))):
    lock(run(u, v1, off, flick, out), wide, "hair", .30, hanging(u), U((0, -.10, 1.05)), soft, 20 if LOW else 30)
# locks over the sides, before the shoulders, their points turned out
for s, k in ((1, "L"), (-1, "R")):
    name = f"Hair_lock_side{k}"; w = along(name, LOCKS[name])
    lock([skull(s * deg(84), deg(52), -.008), skull(s * deg(96), deg(22), .016), U((s * .146, .026, 1.520)), U((s * .142, .034, 1.440)), U((s * .148, .034, 1.370)), U((s * .166, .028, 1.332)), U((s * .186, .014, 1.320))], .024, weight=w, shape=soft, n=14 if LOW else 22)
    lock([skull(s * deg(106), deg(34), -.008), U((s * .146, .060, 1.500)), U((s * .140, .074, 1.420)), U((s * .146, .074, 1.350)), U((s * .172, .068, 1.310))], .020, "deep", weight=w, shape=soft)
# the crown: flat strands from the parting down both sides, so that it is not a smooth ball
for i, az in enumerate((72, 104, 140, 180, 220, 256, 288)):
    first = len(V); lock([skull(deg(az + (10 if az < 180 else -10 if az > 180 else 0) * (1 - t)), deg(86 + (max(4, math.degrees(line_(deg(az if az <= 180 else az - 360))) + 6) - 86) * t), .0046 + .0064 * math.sin(math.pi * t) ** .6) for t in np.linspace(0, 1, 7)], .034, "hair", .12, shape=lambda u: math.sin(math.pi * min(1, .05 + .93 * u)) ** .8, n=10)
    shade(first, 10, 8, lambda u, g: max(0, .62 + .32 * math.exp(-((u - .42) / .10) ** 2) * (math.sin(g) > .3) - .30 * max(0, math.cos(g) + .2) ** .9 - .10 * u))
# fringe as on the sheet: parted over her right eye, one strand falls between the eyes, long ones frame the face; both eyes stay free
FRW = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2")]
for pts, wide, lift_, dark, side, i in (
        (((-10, 1.704), (-34, 1.688), (-56, 1.646), (-72, 1.590), (-80, 1.530), (-88, 1.494)), .030, .017, .02, 1, 0),
        (((-10, 1.706), (-26, 1.686), (-40, 1.652), (-50, 1.610), (-54, 1.565)), .028, .0125, 0, 1, 0),
        (((-9, 1.706), (-16, 1.682), (-24, 1.648), (-30, 1.612), (-33, 1.584)), .022, .0075, .03, 1, 0),
        (((-10, 1.704), (-7, 1.674), (-4, 1.636), (0, 1.594), (2, 1.548)), .015, .0100, 0, -1, 1),
        (((-8, 1.706), (4, 1.686), (12, 1.652), (15, 1.612), (13, 1.576)), .020, .0050, .03, -1, 1),
        (((-8, 1.706), (12, 1.690), (26, 1.658), (34, 1.622), (36, 1.588)), .024, .0085, 0, -1, 2),
        (((-8, 1.706), (22, 1.692), (44, 1.656), (56, 1.606), (60, 1.552)), .030, .0130, 0, -1, 2),
        (((-9, 1.704), (30, 1.690), (58, 1.650), (74, 1.592), (82, 1.532), (90, 1.498)), .030, .0180, .02, -1, 2)):
    sweep(pts, wide * 1.22, FRW[i], lift_, end=.0005, dark=dark, side=side)
for pts, wide, lift_, side, i in (
        (((-10, 1.702), (-18, 1.682), (-30, 1.650), (-42, 1.622), (-44, 1.592)), .026, .0040, 1, 0),
        (((-9, 1.702), (-9, 1.680), (-12, 1.650), (-14, 1.620), (-12, 1.590)), .022, .0030, 1, 1),
        (((-8, 1.702), (14, 1.684), (22, 1.650), (25, 1.618), (22, 1.586)), .024, .0030, -1, 1),
        (((-8, 1.702), (24, 1.686), (40, 1.650), (46, 1.618), (47, 1.588)), .028, .0038, -1, 2)):
    sweep(pts, wide, FRW[i], lift_, end=.0005, dark=.03, side=side)
fall = lambda u: min(1, .04 + 2.6 * u) * (1 - max(0, (u - .45) / .55) ** 1.3)
for s, k in ((1, "L"), (-1, "R")):                          # the long strands before the ears, to the chest
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name])
    lock([skull(s * deg(56), deg(46), -.010), skull(s * deg(72), deg(22), .014), U((s * .132, -.018, 1.545)), U((s * .130, -.022, 1.480)), U((s * .118, -.042, 1.420)), U((s * .108, -.068, 1.370)), U((s * .110, -.086, 1.325)), U((s * .130, -.092, 1.298))], .021, weight=w, shape=fall, n=18 if LOW else 26)
    lock([skull(s * deg(80), deg(36), -.010), skull(s * deg(86), deg(12), .012), U((s * .140, .000, 1.520)), U((s * .128, -.012, 1.445)), U((s * .130, -.040, 1.385)), U((s * .154, -.052, 1.345))], .015, "deep", weight=w, shape=fall)
# the one strand that stands up from the crown
pts = LOCKS["Hair_lock_top"]; WHOLE = True
lock(pts, .0065, "hair", .50, along("Hair_lock_top", pts), U((0, -.05, 1.62)), lambda u: min(1, .5 + 2 * u) * (1 - u ** 3), 12); WHOLE = False

# ---------------------------------------------------------------- golden laurel in her hair, on her left, and dark drops at her ears
def laurel(t):
    """The stem: from the top of the head down past her left temple."""
    az = mix(t, 30, 37, 44, 51, 58); el = mix(t, 55, 42, 29, 16, 3); return skull(deg(az), deg(el), .030 + .004 * math.sin(math.pi * t))
WHOLE = True
tube([laurel(t) for t in np.linspace(0, 1, 14)], lambda t: .0030 - .0010 * t, "gold", HEADW, sides=5)
for i, t in enumerate(np.linspace(.0, .84, 7)):
    p = laurel(t); d = (laurel(min(1, t + .08)) - laurel(max(0, t - .02))).normalized(); out = (p - MID).normalized(); side = d.cross(out).normalized()
    for s in (1, -1):
        way = (-d * .75 + side * s * .66).normalized(); long_ = .030 - .006 * t; half_ = way.cross(out).normalized(); g_ = []
        for q in np.linspace(0, 1, 5):
            c = p + way * long_ * q + out * .004 * math.sin(math.pi * q); h = .0068 * math.sin(math.pi * min(1, q * .9 + .08)) + .0003; g_.append([c - half_ * h, c, c + half_ * h])
        slab(g_, .0022, "gold", HEADW)
for s in (1, -1):
    ear = U((s * .124, .012, 1.492)); line([ear, ear + U((0, 0, -.018))], .0014, "steel", HEADW, sides=3); jewel(ear + U((0, 0, -.030)), .0055, .013, .004, "shaft", HEADW)
WHOLE = False

# ---------------------------------------------------------------- the staff as drawn: a dark shaft wound with gold, a blue spike on a silver cup at the top, a silver crescent with a blue crystal at its foot
SW = rigid("Staff")
def pole(h, x=0, z=0): return STAFF + STAFF_UP * h + U((x, 0, z))          # h along the staff from the fist, x across it in the plane that faces the camera
def turned(hs, colour, n=10):
    loft([[pole(h, r * math.cos(a), r * math.sin(a)) for a in np.linspace(0, math.tau, n, False)] for h, r in hs], colour, SW)
WHOLE = True
turned([(-.690, .0130), (-.30, .0130), (.20, .0130), (.586, .0130)], "shaft")
for a0, a1 in ((-.64, -.36), (.26, .56)):                   # the gold that winds round it, two crossing threads near each end
    for turn_, way in ((0, 1), (math.pi, -1)):
        line([pole(h, .0142 * math.cos(turn_ + way * (h - a0) * 22), .0142 * math.sin(turn_ + way * (h - a0) * 22)) for h in np.linspace(a0, a1, 22 if LOW else 40)], .0028, "gold", SW)
# top: two silver rings, a dark cup that opens upwards, the crystal
turned([(.560, .0150), (.570, .0240), (.582, .0240), (.590, .0170), (.598, .0230), (.610, .0230), (.618, .0160)], "silver")
turned([(.616, .0170), (.650, .0250), (.680, .0360), (.690, .0340)], "steel")
for i in range(6):
    a = math.tau * i / 6; line([pole(h, r * math.cos(a), r * math.sin(a)) for h, r in ((.620, .019), (.652, .028), (.694, .037))], .0032, "silver", SW)
turned([(.686, .0360), (.694, .0400), (.702, .0300)], "silver")
crystal(pole(TOP), pole(.668), .0270, "gem", SW, sides=4, waist=.72)
# foot: silver collars, a cone that widens downwards, then the crescent
turned([(-.660, .0160), (-.672, .0250), (-.686, .0170), (-.698, .0255), (-.712, .0255), (-.720, .0170), (-.732, .0220), (-.744, .0180)], "silver")
turned([(-.742, .0170), (-.792, .0560), (-.804, .0560), (-.806, .0200)], "steel")
turned([(-.790, .0560), (-.800, .0610), (-.808, .0540)], "silver")
turned([(-.806, .0150), (-.820, .0320), (-.830, .0170), (-.842, .0280), (-.854, .0150), (-.868, .0200)], "silver")
def moon(t):
    """The crescent: from under the collars out to one side, round and down to its lower tip."""
    a = deg(100 - 215 * t); return pole(-.950 + math.sin(a) * .096 - .014 * t, -.010 + math.cos(a) * .092)
def blade(off_, thick_):
    g_ = []
    for t in np.linspace(0, 1, 14 if LOW else 26):
        p = moon(t); d = (moon(min(1, t + .02)) - moon(max(0, t - .02))).normalized(); side = d.cross(U((0, 1, 0))).normalized()
        if side.dot(p - pole(-.945)) < 0: side = -side
        h = .040 * math.sin(math.pi * min(1, t * .88 + .08)) ** .8 + .0006; g_.append([p - side * h * (1 - off_), p, p + side * h * off_])
    return g_
slab(blade(.55, 0), .012, "silver", SW)
tube([moon(t) for t in np.linspace(.04, .96, 12 if LOW else 22)], lambda t: .0052 * math.sin(math.pi * min(1, t * .9 + .05)) + .001, "steel", SW, sides=6)
# the crystal that hangs inside it, on a small silver claw
c0 = pole(-.915, -.040); c1 = pole(-1.020, -.068)
line([pole(-.860, -.004), pole(-.892, -.028), c0], .0050, "silver", SW, sides=6)
tube([c0 + U((math.cos(a) * .019, math.sin(a) * .019, 0)) for a in np.linspace(0, math.tau, 12, False)], .0038, "silver", SW, sides=5, closed=True)
crystal(c0 + (c0 - c1) * .08, c1, .0240, "gem", SW, sides=6, waist=.28)
tip = moon(1.0); line([tip, tip + (-STAFF_UP) * .042], .0034, "silver", SW); line([tip - STAFF_UP * .022 + U((-.016, 0, 0)), tip - STAFF_UP * .022 + U((.016, 0, 0))], .0034, "silver", SW)
WHOLE = False
