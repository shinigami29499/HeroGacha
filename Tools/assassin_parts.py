"""assassin_parts.py: hat, hair, robe, tights, sash, gourds, sword and scabbard of the new assassin. Run by make_assassin.py, twice (LOW = grown body or the one of the fight)."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 28 if LOW else 40; ANGLES = np.linspace(0, math.tau, ROUND, False)
def ringa(n): return np.linspace(-math.pi, math.pi, n, False)

# ---------------------------------------------------------------- trunk: white wrap bodice to a high collar, one narrow slit under the two clasps, as drawn
loft([[around(z, a) for a in ANGLES] for z in (1.30, 1.32, 1.34, 1.355, 1.368, 1.382)], "skin", trunk, "SKIN")
loft([[around(z, a, .0045) for a in ANGLES] for z in (.99, 1.03, 1.06, 1.10, 1.14, 1.17, 1.20, 1.225, 1.25, 1.28, 1.31, 1.335, 1.355, 1.372)], "white", trunk)
def opening(off, wide, colour, z0, z1):
    """A pointed slit on the front: a strip of rows over the cloth."""
    rows = [[front(u * wide * max(.02, math.sin(math.pi * (z - z0) / (z1 - z0))), z, off) for u in (-1, -.4, .4, 1)] for z in np.linspace(z0, z1, 9)]
    slab(rows, .002, colour, trunk)
opening(.0062, .0185, "pale", 1.168, 1.308)
opening(.0074, .0130, "skin", 1.180, 1.296)
WHOLE = True
for z in (1.336, 1.316):
    tube([front(x, z, .010) for x in np.linspace(-.030, .030, 7)], lambda t: .0020, "rope", trunk, sides=5)
    for x in (-.026, 0, .026): ball(front(x, z, .012), (.0085, .0050, .0075), "gold", trunk, n=8, m=6)
WHOLE = False
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
A = ringa(24 if LOW else 40)
bands([[neck(1.362, .066, a) for a in A], [neck(1.385, .0560, a) for a in A], [neck(1.420, .0540, a) for a in A], [neck(1.422, .0505, a) for a in A], [neck(1.38, .050, a) for a in A]], ["white", "white", "pale", "pale"], trunk)
for s in (1, -1):                                        # the drawn folds of the wrap
    for pts in (((s * .030, 1.300), (s * .085, 1.210), (s * .070, 1.070)), ((s * .070, 1.340), (s * .110, 1.250), (s * .095, 1.150))):
        tube([front(x, z, .0052) for x, z in eased([(a, 0, b) for a, b in pts], 8)[:, (0, 2)]], lambda t: .0010 + .0022 * math.sin(math.pi * t), "pale", trunk, sides=4)

# ---------------------------------------------------------------- the robe: white panels, open over her right leg, a dark lining panel behind
def small_skirt(p):
    top, low = small_trunk(U((0, 0, SKTOP))).z, small_leg(U((.09, 0, .50))).z; t = (SKTOP - p.z) / (SKTOP - .50)
    return U((p.x * mix(min(1, max(0, t)), .915, .95), .012 + (p.y - .012) * mix(min(1, max(0, t)), .93, .95), top + (low - top) * t))
def on_skirt(a, z):
    d = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); own = step(.04, .22, d); p = skirt(a, z)
    w = {n: x * (1 - own) for n, x in trunk(p).items()}; c = (a - SKA0) % math.tau; c = (0 if c > (SKA1 - SKA0 + math.tau) / 2 else min(c, SKA1 - SKA0)) / (SKA1 - SKA0) * (SKC - 1); i = min(SKC - 2, int(c)); f = c - i; r = d * (SKR - 1) - .5; j = max(0, min(SKR - 2, math.floor(r))); g = min(1, max(0, r - j)); n = min(SKR - 2, j + 1)
    for chain_, x in ((i, 1 - f), (i + 1, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    return best4(w)
def panel(a0, a1, hem, colour, off, cut=0, cols=None):
    """One cut of the robe from angle a0 to a1; hem: its lowest height; cut: how far the hem slants up towards a0."""
    n = cols or max(5, int(abs(a1 - a0) * (9 if LOW else 14))); rows = 14 if LOW else 20
    ang = np.linspace(a0, a1, n); ts = np.linspace(0, 1, rows)
    g = [[skirt(a, sash_z(a) + (hem + cut * max(0, 1 - (a - a0) / (a1 - a0) * 1.6) - sash_z(a)) * t, off) for a in ang] for t in ts]
    ties = lambda p: on_skirt(math.atan2(p[0], -(p[1] - .010)), p[2]); ties.region = small_skirt
    first = len(V); slab(g, .0045, colour, ties)
    for i in range(len(V) - first):
        row, col = divmod(i % (rows * n), n); a = ang[col]; t = ts[row]
        TONE[first + i] = max(0, min(1, .62 + .34 * math.cos(9 * a + .6) * min(1, .3 + t) - .45 * max(0, 1 - t / .35))) if i < rows * n else .10
panel(-.16, 2.30, .235, "white", .016, cut=.10)          # her left front and side
panel(2.05, 3.05, .225, "white", .010)                   # her left back
panel(2.86, 4.00, .250, "dark", .002)                    # the dark panel behind
panel(3.86, 4.75, .270, "white", .009, cut=.14)          # her right back, round to the hip

# ---------------------------------------------------------------- tights, the cord round her right thigh, wraps and straw sandals
loft([[around(z, a, .002) for a in ANGLES] for z in (1.02, .98, .94, .90, .87, .845)], "tights", pelvis)
def hoop(s, z, x, rx, ry, n=24): return [U((s * x + rx * math.cos(a), .004 + ry * math.sin(a), z)) for a in np.linspace(0, math.tau, n, False)]
def full(z): return float(np.interp(z, [.20, .40, .50, .62, .77], [.001, .002, .005, .011, .013]))          # the thighs as full as on the card
def limb(s, z, a, off):
    off += full(z); x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
for s in (1, -1):
    w = leg(s); A = ringa(20 if LOW else 30)
    ring_ = lambda z: [limb(s, z, a, .001) for a in A]; top_ = ring_(.80); mid_ = sum(top_, U((0, 0, 0))) / len(top_)          # the hip runs into the leg without a step
    loft([[U((s * .066 + (p.x - mid_.x) * .80, .004 + (p.y - .004) * .90, .90)) for p in top_], [U(((s * .068 + mid_.x) / 2 + (p.x - mid_.x), p.y, .85)) for p in top_], top_], "tights", pelvis)
    # close tights (owner: not trousers): the leg's own shape in one smooth colour, no bag and no folds
    zs = np.linspace(.80, .175, 26); first = len(V); loft([[limb(s, z, a, .001) for a in A] for z in zs], "tights", w)
    for i in range(min(len(V) - first, len(zs) * len(A))): TONE[first + i] = max(0, min(1, .64 - .14 * max(0, math.cos(A[i % len(A)] + s * 1.6))))
    loft([[limb(s, z, a, .008) for a in A] for z in (.195, .175, .14, .12, .095, .075)], "wrap", w)
    for k_, z in enumerate((.182, .158, .134, .110, .088)):
        tube([limb(s, z + .016 * math.sin(a + k_ * 2.2), a, .0105) for a in np.linspace(0, math.tau, 18, False)], .0036, "olive" if k_ % 2 == 0 else "pale", w, closed=True)
    X = float(np.interp(.12, heights, table[:, 0])); k = "L" if s > 0 else "R"
    fw = lambda p, k=k: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    def hoop2(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.064, .026, .030, .112), (.042, .034, .022, .130), (.012, .035, .018, .134), (-.014, .036, .016, .104), (-.038, .038, .014, .078), (-.064, .039, .012, .058), (-.088, .035, .011, .046), (-.108, .024, .012, .034), (-.120, .009, .016, .026)]
    loft([hoop2(*r) for r in shoe], "wrap", fw)
    sole = [(.082, .024), (.064, .038), (.020, .042), (-.040, .046), (-.090, .044), (-.122, .030), (-.134, .010)]
    loft([[U((s * X + sx * h, y, z)) for sx, y, h in [(1, y, h) for y, h in sole] + [(-1, y, h) for y, h in reversed(sole)]] for z in (.0, .010, .020)], "sole", fw)
    for side in (1, -1): tube([U((s * X, -.098, .052)), U((s * X + side * .028, -.062, .062)), U((s * X + side * .040, -.020, .022))], .0042, "olive", fw)
for k_, z in enumerate((.685, .668)):
    tube([limb(-1, z + .006 * math.sin(a * 2 + k_), a, .004) for a in np.linspace(0, math.tau, 24, False)], .0052, "rope", leg(-1), closed=True)
knot_ = limb(-1, .676, -.9, .009)
ball(knot_, (.014, .014, .012), "rope", leg(-1), n=8, m=6)
for dx, dz in ((-.022, -.085), (.012, -.105)): tube([knot_, knot_ + U((dx * .5, -.012, dz * .45)), knot_ + U((dx, -.006, dz))], .0042, "rope", leg(-1))

# ---------------------------------------------------------------- wide sash with two cords, long tails, gourds in a net
AS = np.linspace(-math.pi, math.pi, 40 if LOW else 64, False)
def belt(a, dz, off): z = sash_z(a) + dz; return skirt(a, z, off) if z < SKTOP else around(z, a, off + .008)
def sash_ring():
    rows = (.052, .032, .008, -.016, -.038); outer = [[belt(a, d, .030 + .002 * (i % 2)) for a in AS] for i, d in enumerate(rows)]; inner = [[belt(a, d, .014) for a in AS] for d in reversed(rows)]
    ties_region[0] = small_skirt; ring(outer, inner, ["olive", "leather", "olive", "leather", "olive", "olive", "olive", "olive", "olive", "olive"], [trunk(p) for r in outer + inner for p in r])
sash_ring()
for dz, k_ in ((.020, 0), (-.012, 1)):
    tube([belt(a, dz + .010 * math.sin(a * 3 + k_ * 2), .037) for a in np.linspace(-math.pi, math.pi, 44, False)], .0050, "rope", there(trunk, small_skirt), closed=True)
at = belt(BOW, 0, .040); out = U((math.sin(BOW), -math.cos(BOW), 0))
bow(at, out.cross(U((0, 0, -1))) + U((0, 0, .2)), (0, 0, 1), out, .048, .022, .013, "olive", there(trunk, small_skirt))
for i in range(3):
    name = f"Ribbon_sash_{i}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .011 + .005 * u, out, "olive" if i < 2 else "rope", there(along(name, pts), small_skirt), notch=False)
hip = there(rigid("J_Bip_C_Hips"), small_skirt)
def gourd(at, k):
    at = U(at); ball(at, (.050 * k,) * 3, "gourd", hip, n=14, m=10); ball(at + U((0, 0, .064 * k)), (.030 * k,) * 3, "gourd", hip, n=12, m=8)
    tube([at + U((0, 0, .086 * k)), at + U((0, 0, .118 * k))], lambda t: .009 * k, "leather", hip, sides=8)
    for j in range(4):
        a = j * math.pi / 2 + .5
        tube([at + U((math.cos(a) * .052 * k * math.sin(t), math.sin(a) * .052 * k * math.sin(t), -.052 * k * math.cos(t))) for t in np.linspace(.15, 2.3, 8)], .0032, "rope", hip, sides=4)
    tube([at + U((math.cos(a) * .033 * k, math.sin(a) * .033 * k, .040 * k)) for a in np.linspace(0, math.tau, 16, False)], .0046, "rope", hip, closed=True)
    tube([at + U((0, 0, .11 * k)), U((at.x * .86, at.y * .80, 1.035))], .0034, "rope", hip, sides=4)
gourd(skirt(.72, .935, .085), 1.0)
gourd(skirt(1.16, .885, .085), 1.12)

# ---------------------------------------------------------------- arms: a bare shoulder, the wide sleeve, a bare forearm top and long wraps
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    def round_(x, n=20 if LOW else 24, more=0):
        r = float(np.interp(x, [.060, .085, .105, .125, .155, .19, .23, .30, .36, .40, .45], [.037, .041, .042, .040, .0335, .031, .030, .0285, .0262, .027, .027])) + more; z = float(np.interp(x, [.060, .105, .155], [1.313, 1.322, 1.330]))
        return [U((s * x, .022 + r * math.cos(a), z + r * math.sin(a))) for a in np.linspace(0, math.tau, n, False)]
    loft([round_(x) for x in (.060, .078, .092, .105, .120, .138, .158, .180, .205, .232, .268, .305, .340, .368, .385, .405, .425, .450)], "skin", w, "SKIN")
    loft([round_(x, more=.006) for x in (.066, .085, .100, .112)], "white", w)
    N = 24 if LOW else 40; A = np.linspace(0, math.tau, N, False)
    def tie(p, v, a):
        own = step(.20, .80, v) * step(1.0, .35, math.cos(a) * .5 + .5 - .2); u = a / math.tau * 8; c = int(u) % 8; f = u - int(u); r = (v - .30) / .233 - .5; j = max(0, min(2, math.floor(r))); g = min(1, max(0, r - j)); n = min(2, j + 1)
        out_ = {m: x * (1 - own) for m, x in w(p).items()}
        for i, x in ((c, 1 - f), ((c + 1) % 8, f)):
            for row, y in ((j, 1 - g), (n, g)): out_[f"Cloth_Sleeve{k}_{i}_{row}"] = out_.get(f"Cloth_Sleeve{k}_{i}_{row}", 0) + x * y * own
        return best4(out_)
    vs = [0, .14, .30, .46, .62, .78, .90, 1]; rows = [(v, 0) for v in vs] + [(1, -.006), (.78, -.007), (.46, -.007), (.14, -.008), (0, -.006)]
    rings = [[sleeve(s, v, a, off) for a in A] for v, off in rows]; ways = [tie(p, v, a) for (v, _), r in zip(rows, rings) for a, p in zip(A, r)]
    ways += [w(np.mean([tuple(p) for p in rings[i]], axis=0)) for i in (0, -1)]; it = iter(ways); f = lambda p: next(it); f.region = "arm"
    v0 = len(V); bands(rings, ["white"] * 7 + ["pale"] + ["pale"] * 4, f)
    for i, (v, _) in enumerate(rows):
        for j, a in enumerate(A): TONE[v0 + i * N + j] = max(0, min(1, .64 + .34 * math.cos(5 * a + 2.2 * v) * min(1, .2 + v))) if i < len(vs) else .12
    loft([round_(x, more=.0055) for x in (.372, .390, .420, .460, .500, .540, .565, .580)], "wrap", w)
    for j, x in enumerate((.385, .420, .456, .494, .532)):
        tube([U((s * (x + .016 * math.sin(a + j)), .022 + .034 * math.cos(a), 1.330 + .034 * math.sin(a))) for a in np.linspace(0, math.tau, 18, False)], .0031, "pale", w, closed=True)

# ---------------------------------------------------------------- hair: black, tight to the head, tied up into a knot that shows above the hat
def line(az):
    return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [44, 38, 22, 10, -10, -38, -50])))
M_ = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, M_, False)
loft([[skull(az, line(az), -.014) for az in A]] + [[skull(az, line(az) + (deg(85) - line(az)) * t, .006) for az in A] for t in np.linspace(0, 1, 11)], "hair", HEADW, "HAIR")
for i, az in enumerate((100, 122, 144, 166, 194, 216, 238, 260)):           # swept up from the nape to the knot
    first = len(V); lock([skull(deg(az + (180 - az) * .35 * t), deg(math.degrees(line(deg(az if az <= 180 else az - 360))) - 8 + (78 - math.degrees(line(deg(az if az <= 180 else az - 360)))) * t), .002 + .016 * math.sin(math.pi * t) ** .6) for t in np.linspace(0, 1, 8)], .040, "hair" if i % 2 else "deep", .14, shape=lambda u: math.sin(math.pi * min(1, .10 + .88 * u)) ** .7, n=10)
    shade(first, 10, 8, lambda u, g: max(0, .52 + .30 * math.exp(-((u - .55) / .14) ** 2) * (math.sin(g) > .3) - .30 * max(0, math.cos(g) + .2)))
for s, az in ((1, 150), (-1, 212), (1, 176)):                                # short loose ends at the nape
    lock([skull(deg(az), deg(-30), .004), skull(deg(az + s * 6), deg(-52), .022), skull(deg(az + s * 16), deg(-66), .040)], .020, "hair", .30)
# fringe: from a parting a little to her right, one heavy sweep over her left eye, a slim one to her right
FR = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1")]
for pts, wide, lift, dark, side, i in (
    (((-15, 1.704), (6, 1.668), (19, 1.622), (28, 1.578), (38, 1.525)), .034, .017, 0, -1, 0),
    (((-16, 1.704), (-4, 1.672), (8, 1.632), (15, 1.590), (19, 1.548)), .015, .020, .02, 1, 0),
    (((-14, 1.706), (16, 1.690), (36, 1.648), (50, 1.590), (56, 1.520)), .030, .017, .03, -1, 0),
    (((-14, 1.706), (34, 1.688), (58, 1.640), (72, 1.570), (78, 1.500)), .032, .014, 0, -1, 0),
    (((-17, 1.704), (-28, 1.678), (-44, 1.632), (-54, 1.580), (-56, 1.520)), .024, .013, .02, 1, 1),
    (((-16, 1.706), (-44, 1.690), (-68, 1.636), (-80, 1.565), (-84, 1.500)), .030, .012, 0, 1, 1)):
    sweep(pts, wide, FR[i], lift, end=.0005, dark=dark, side=side)
fall = lambda u: min(1, .10 + 2.6 * u) * (1 - max(0, (u - .45) / .55) ** 1.3)
for s, k in ((1, "L"), (-1, "R")):                       # the two long strands that frame the face
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name])
    lock([skull(s * deg(52), deg(48), -.008)] + LOCKS[name] + [U((s * .098, -.084, 1.370))], .014, weight=w, shape=fall, n=18 if LOW else 26)
    lock([skull(s * deg(76), deg(30), -.008), skull(s * deg(80), deg(6), .016), U((s * .132, -.012, 1.505)), U((s * .124, -.016, 1.450))], .012, "deep", weight=w, shape=fall)

# ---------------------------------------------------------------- the woven cone hat, its knot of hair, pin and two pale ribbons
NA, NT = (40, 8) if LOW else (64, 14)
AH = np.linspace(0, math.tau, NA + 1)
def cone(lift, t0=.05, t1=1.0, n=NT): return [[brim(a, t, lift) for a in AH] for t in np.linspace(t0, t1, n)]
for lift, colour, base in ((.0, "straw", .66), (-.009, "straw", .24)):
    g = cone(lift); v_ = [p for r in g for p in r]; n = len(g[0]); first = len(V)
    add(v_, [(i * n + j, i * n + j + 1, (i + 1) * n + j + 1, (i + 1) * n + j) for i in range(len(g) - 1) for j in range(n - 1)], colour, HEADW)
    FLAT.update(range(len(F) - (len(g) - 1) * (n - 1), len(F)))
    for i in range(len(v_)):
        r, c = divmod(i, n); TONE[first + i] = base + (.16 if (r + c // 2) % 2 else -.10) * (1 if lift == 0 else .4)
if not LOW:
    for t in (.30, .52, .74): tube([brim(a, t, .002) for a in np.linspace(0, math.tau, 48, False)], .0030, "leather", HEADW, closed=True, sides=4)
tube([brim(a, 1.0, -.0045) for a in np.linspace(0, math.tau, 40, False)], .0075, "leather", HEADW, closed=True)
ball(APEX + U((0, 0, -.004)), (.036, .036, .016), "leather", HEADW, n=14, m=6)
ball(APEX + U((0, .004, .038)), (.050, .048, .042), "hair", HEADW, "HAIR", n=16, m=10)
tube([APEX + U((0, .004, .012)) + U((math.cos(a) * .033, math.sin(a) * .033, 0)) for a in np.linspace(0, math.tau, 20, False)], .0060, "leather", HEADW, closed=True)
tube([APEX + U((-.095, -.030, .000)), APEX + U((-.040, -.040, .020)), APEX + U((.030, -.040, .016))], .0044, "gold", HEADW)
for s, k in ((1, "L"), (-1, "R")):
    name = f"Ribbon_hat{k}"; pts = RIBBONS[name][1]; WHOLE = True
    strip(pts, lambda u: .010 + .006 * u, (0, -1, 0), "wrap", there(along(name, pts), None), notch=False); WHOLE = False
    tube([brim(s * deg(96), .97, -.004) + U((math.cos(a) * .012, 0, math.sin(a) * .012 - .008)) for a in np.linspace(0, math.tau, 12, False)], .0032, "gold", HEADW, closed=True)

# ---------------------------------------------------------------- the straight sword in her fist: wrapped grip, ring pommel, small gilt guard, long blade
RW = rigid("Rapier")
def pole(h, x=0, z=0): return RAPIER + BLADE * h + U((x, 0, z))
def turned(hs, colour, n=10): loft([[pole(h, r * math.cos(a), r * math.sin(a)) for a in np.linspace(0, math.tau, n, False)] for h, r in hs], colour, RW)
WHOLE = True
tube([pole(-.132 + .024 * math.cos(a), 0, .024 * math.sin(a)) for a in np.linspace(0, math.tau, 16, False)], .0064, "gold", RW, closed=True, sides=6)
turned([(-.110, .0090), (-.104, .0145), (-.090, .0145), (-.084, .0110)], "gold")
turned([(-.085, .0118), (-.040, .0128), (.030, .0126), (.052, .0120)], "leather")
for h in (-.070, -.046, -.022, .002, .026): tube([pole(h + .010 * math.sin(a), .0132 * math.cos(a), .0132 * math.sin(a)) for a in np.linspace(0, math.tau, 10, False)], .0030, "olive", RW, closed=True, sides=4)
def cross(h, w, t): return [pole(h, 0, w), pole(h, t, 0), pole(h, 0, -w), pole(h, -t, 0)]
loft([cross(h, w, t) for h, w, t in ((.048, .016, .012), (.058, .046, .014), (.070, .040, .014), (.082, .020, .009))], "gold", RW)
first = len(V); loft([cross(h, w, t) for h, w, t in ((.078, .0180, .0058), (.20, .0174, .0055), (.55, .0162, .0048), (.74, .0150, .0040), (.80, .0100, .0028), (.835, .0007, .0007))], "steel", RW)
if len(V) > first: tone(first, [4] * 6, lambda i, u: (.66, .96, .26, .72)[int(u * 4 + .5) % 4])
WHOLE = False

# ---------------------------------------------------------------- the empty scabbard, slung across the back of her hips, mouth to her right
MOUTH, TIP = U((-.225, .215, 1.075)), U((.470, .205, .760))
way = (TIP - MOUTH).normalized(); up = way.cross(U((0, -1, 0))).normalized()
def sheath(u, w, t, more=0):
    c = MOUTH.lerp(TIP, u) + U((0, .016 * math.sin(math.pi * u), 0)); return [c + up * (math.cos(a) * (w + more)) + U((0, math.sin(a) * (t + more), 0)) for a in np.linspace(0, math.tau, 10, False)]
loft([sheath(u, w, .014) for u, w in ((0, .026), (.35, .025), (.70, .023), (.95, .021), (1.0, .014))], "leather", hip)
for u0, u1, colour, more in ((0, .055, "gold", .003), (.90, 1.012, "gold", .002), (.30, .325, "olive", .004), (.52, .545, "olive", .004)):
    loft([sheath(u, .024, .014, more) for u in np.linspace(u0, u1, 3)], colour, hip)
for j in range(5):
    u = .10 + j * .15; tube([MOUTH.lerp(TIP, u) + up * .028 + U((0, .016, 0)), MOUTH.lerp(TIP, u + .11) - up * .028 + U((0, .020, 0))], .0042, "olive", hip)
for u in (.20, .50):
    tube([MOUTH.lerp(TIP, u) + up * .027, U((.01 + (u - .35) * .25, .150, 1.075))], .0050, "rope", hip)
