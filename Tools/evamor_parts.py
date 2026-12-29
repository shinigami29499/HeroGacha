"""evamor_parts.py: clothes and hair of the sisters Eva and Mor. Run by make_evamor.py, twice: LOW = False for the grown body, LOW = True for the one of the fight. EVA tells which of the two.
Heights of the grown body: chin 1.45, upper edge of the dress 1.285, waist 1.128, seam of the ruffle .692, hem .616, knee .48, shoes up to .10."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 24 if LOW else 40; ANGLES = np.linspace(0, math.tau, ROUND, False)

# ---------------------------------------------------------------- trunk: bare shoulders, the gathered top with its frill, thin straps
loft([[around(z, a, -.024 * step(1.366, 1.402, z)) for a in ANGLES] for z in ((1.25, 1.29, 1.315, 1.335, 1.352, 1.366, 1.380, 1.392, 1.402) if LOW else (1.24, 1.26, 1.28, 1.30, 1.32, 1.34, 1.355, 1.366, 1.376, 1.386, 1.395, 1.402))], "skin", trunk, "SKIN")
EDGE = lambda a: 1.276 + .009 * max(0, math.cos(a)) - .004 * abs(math.sin(a))
TA = np.linspace(0, math.tau, 40 if LOW else 80, False); first = len(V); zs = [1.085, 1.115, 1.145, 1.18, 1.215, 1.25]
loft([[around(z, a, .007) for a in TA] for z in zs] + [[around(EDGE(a), a, .006) for a in TA]], "dress", trunk)
tone(first, [len(TA)] * 7, lambda i, u: .56 + .36 * math.cos(math.tau * u * (10 if LOW else 20)) * (.4 + .6 * (i in (0, 1, 5, 6))) - .22 * (i < 2))
FA = np.linspace(0, math.tau, 80 if LOW else 160, False); fw_ = 20
frill([[around(EDGE(a) - .013, a, .009) for a in FA], [around(EDGE(a) + .004, a, .013 + .003 * math.cos(fw_ * a)) for a in FA], [around(EDGE(a) + .018, a, .016 + .005 * math.cos(fw_ * a)) for a in FA], [around(EDGE(a) + .016, a, .010 + .005 * math.cos(fw_ * a)) for a in FA], [around(EDGE(a) - .010, a, .004) for a in FA]], "frill", trunk, fw_)
WHOLE = True
for s in (1, -1):
    for x in (.070,):                                   # one strap on each side, as in the owner's first picture
        top = next(z for z in np.linspace(1.42, 1.30, 200) if float(np.interp(z, Z, [r[3] for r in TRUNK])) + .003 > x + .001); up = 1.272 + (top - 1.272) * np.sin(np.linspace(0, math.pi / 2, 8 if LOW else 12))
        tube([front(s * x, z, .0035) for z in up] + [front(s * x, z, .0035, True) for z in up[-2::-1]], .0050, "dress", trunk, sides=4)
WHOLE = False
bow(CHEST, (1, 0, 0), (0, 0, 1), (0, -1, .08), .050, .017, .0085, "black", there(trunk, "trunk"))
for k in "LR": name = f"Ribbon_chest{k}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .0075 + .0050 * u, (0, -1, 0), "black", there(along(name, pts), "trunk"))

# ---------------------------------------------------------------- skirt, ruffle and the cushion that closes them from below: one skin without an opening
def small_skirt(p):
    top, low = small_trunk(U((0, 0, SKTOP))).z, small_leg(U((.09, 0, RUFFLE))).z; t = (SKTOP - p.z) / (SKTOP - RUFFLE); return U((p.x * .97, .012 + (p.y - .012) * .97, top + (low - top) * t))
def on_skirt(a, z, k=1):
    """Weights: the trunk at the top, further down the two nearest of ten chains. k under 1: inside the cushion, where it follows the thighs more and more."""
    d = max(0, min(1, (SKTOP - z) / (SKTOP - RUFFLE))); own = step(.05, .34, d) * step(.10, .80, k); p = cloth_line(a, z); q = U((p.x * k, .012 + (p.y - .012) * k, .80 if k < 1 else z))
    w = {n: x * (1 - own) for n, x in (pelvis(q) if k < 1 else trunk(p)).items()}; c = (a / math.tau * 10) % 10; i = int(c); f = c - i; r = d * 3 - .5; j = max(0, min(2, math.floor(r))); g = min(1, max(0, r - j)); n = min(2, j + 1)
    for chain_, x in ((i % 10, 1 - f), ((i + 1) % 10, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    return best4(w)
SA = np.linspace(0, math.tau, 72 if LOW else 144, False); PL = 16; rows, ways, col, lit = [], [], [], []
def row(f, light, k=1, colour="dress"): rows.append([f(a) for a in SA]); ways.extend(on_skirt(a, rows[-1][j].z, k) for j, a in enumerate(SA)); col.append(colour); lit.append(light)
def inside(z, k): return lambda a: (lambda q: U((q.x * k, .004 + (q.y - .004) * k, z)))(cloth_line(a, RUFFLE))
fold_ = lambda t: lambda a: .56 + .56 * math.cos(FOLDS * a + .4) * min(1, .35 + t) + .26 * math.cos(24 * a) * max(0, 1 - 3 * t) - .30 * (t < .04)
for t in ((0, .06, .20, .38, .58, .80, 1) if LOW else np.linspace(0, 1, 13)): row(lambda a, z=SKTOP + (SKLOW - SKTOP) * t: cloth_line(a, z, .004), fold_(t))
pleat = lambda a, v: math.cos(PL * a) * v; crisp = lambda x: lambda a: x + .46 * math.cos(PL * a + .3)
row(lambda a: cloth_line(a, SKLOW + .004, .013), lambda a: .75, 1, "frill")
row(lambda a: cloth_line(a, (SKLOW + RUFFLE) / 2, .024 + pleat(a, .009)), crisp(.56), 1, "frill")
row(lambda a: cloth_line(a, RUFFLE - .006 * math.cos(PL * a), .040 + pleat(a, .017)), crisp(.62), 1, "frill")
row(lambda a: cloth_line(a, RUFFLE + .004 - .006 * math.cos(PL * a), .029 + pleat(a, .017)), lambda a: .15, 1, "frill")
for z, k in ((.655, .97), (.668, .86), (.684, .60), (.692, .30)): row(inside(z, k), lambda a, k=k: .14 + .10 * math.cos(PL * a) * (k > .8), min(.999, k), "frill")
ways += [trunk((0, -.02, SKTOP)), on_skirt(0, .69, .02)]; it = iter(ways); f_ = lambda p: next(it); f_.region = small_skirt; first = len(V)
bands(rows, col[:-1], f_)
for i, l in enumerate(lit):
    for j, a in enumerate(SA): TONE[first + i * len(SA) + j] = max(0, min(1, l(a)))
frill([[around(z, a, o) for a in TA] for z, o in ((1.139, .010), (1.128, .0150), (1.116, .0125), (1.118, .008), (1.137, .006))], "frill", there(trunk, "trunk"), 0)      # the band under the chest
for s in (1, -1):                                       # two bows on the skirt
    a = s * 1.02; at = cloth_line(a, .884, .026); out = U((math.sin(a), -math.cos(a), .22)).normalized(); w = lambda p, q=on_skirt(a, .862): dict(q); w.region = small_skirt; side = out.cross(U((0, 0, 1))).normalized()
    bow(at, side, (0, 0, 1), out, .052, .019, .0105, "black", w)
    for d in (1, -1): strip([at + side * d * .004, cloth_line(a + d * .075, .839, .028), cloth_line(a + d * .105, .788, .030)], lambda u: .009 + .006 * u, out, "black", w, n=4 if LOW else 9)
# short trousers of the same solid cloth, never seen, above the cushion
BA = np.linspace(0, math.tau, 14 if LOW else 28, False); loft([[around(z, a, -.002) for a in BA] for z in (1.02, .96, .90, .84)], "dress", pelvis)
for s in (1, -1): loft([[U((s * x + rx * math.cos(a), .002 + ry * math.sin(a), z)) for a in BA] for z, x, rx, ry in ((.90, .066, .062, .078), (.85, .076, .063, .080), (.79, .082, .064, .078))], "dress", leg(s))

# ---------------------------------------------------------------- arms: bare, with a ruffled band on the upper arm
def bare_arm(p):
    """Way of the arm into the fight: towards the hand it takes the size of the bone, as the hand of the source does, so both meet."""
    s = 1 if p.x > 0 else -1; J, Q = [JOINT[f"J_Bip_L_{n}"] for n in ("Shoulder", "UpperArm", "LowerArm", "Hand")], [stand("L_" + n) for n in ("Shoulder", "UpperArm", "LowerArm", "Hand")]; x = abs(p.x); fore = SMALL["J_Bip_L_LowerArm"][1]
    k = curve(x, [.06, .11, .20, .33, .42, .47], [.92, .98, 1.00, .93, .88, fore]); k = fore if x > .47 else k; return U((s * float(np.interp(x, [j.x for j in J], [q.x for q in Q])), Q[1].y + (p.y - J[1].y) * k, Q[1].z + (p.z - J[1].z) * k))
THIN = 1 if EVA else .95
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = there(arm(s), bare_arm); N = 16 if LOW else 24; A = np.linspace(0, math.tau, N, False)
    def round_(x):
        t = step(.36, .465, x); y, z, ry, rz = (float(np.interp(x, ARMX, ARMT[:, j])) for j in range(4)); r = float(np.interp(x, [.060, .085, .105, .125, .155, .19, .23, .30, .355, .40, .47], [.037, .041, .042, .040, .0345, .032, .031, .0290, .0272, .0275, .0240])); z0 = float(np.interp(x, [.060, .105, .155], [1.313, 1.322, 1.330]))
        thin = 1 - (1 - THIN) * step(.42, .36, x) + .055 * step(CUT - .050, CUT - .006, x) - .16 * step(CUT + .010, CUT + .036, x); cy, cz, ry, rz = .022 + (y - .022) * t, z0 + (z - z0) * t, (r + (ry - r) * t) * thin, (r + (rz - r) * t) * thin; return [U((s * x, cy + ry * math.cos(a), cz + rz * math.sin(a))) for a in A]
    loft([round_(x) for x in ((.060, .080, .100, .122, .150, .185, .225, .265, .300, .330, .350, .370, .395, .425, .455, .470, .482, .494, .507) if LOW else np.r_[np.linspace(.060, .345, 16), np.linspace(.36, .470, 8), .482, .494, .507])], "skin", w, "SKIN")
    B = np.linspace(0, math.tau, 36 if LOW else 72, False); n_ = 9; puff = 1 if EVA else .93; crimp = lambda a, x: 1 + x * math.cos(n_ * a)
    prof = [(.146, .034, 0), (.134, .049, .09), (.139, .050, .09), (.158, .0425, .02), (.172, .0580, .035), (.198, .0635, .03), (.224, .0585, .035), (.238, .0425, .02), (.258, .0510, .09), (.262, .0490, .09), (.250, .034, 0)]
    first = len(V); loft([[U((s * (x + .020), .022 + math.sin(a) * r * puff * crimp(a, c), 1.330 - .003 * (r > .055) + math.cos(a) * r * puff * crimp(a, c))) for a in B] for x, r, c in prof], "dress", w)
    tone(first, [len(B)] * len(prof), lambda i, u: .56 + .32 * math.cos(math.tau * u * n_ + .3) - (.40 if i in (0, 3, 7, 10) else 0))
    if not EVA:                                         # Mor's black ribbon round the band, with a small bow in front
        frill([[U((s * (x + .020), .022 + math.sin(a) * r, 1.328 + math.cos(a) * r)) for a in B[::2]] for x, r in ((.189, .0598), (.198, .0622), (.207, .0598), (.198, .0560))], "black", w, 0); g = lambda p, q=arm(s)((s * .218, 0, 0)): dict(q); g.region = bare_arm
        bow(U((s * .218, -.042, 1.334)), (s, 0, 0), (0, 0, 1), (0, -1, .15), .026, .010, .0055, "black", g)

# ---------------------------------------------------------------- legs: Eva's bare, Mor's in white tights; black shoes with a low heel
def limb(s, z, a, off=0):                                # a calf and a narrower ankle, as on the sheet
    slim_ = (.94 if not EVA else 1) * float(np.interp(z, [.105, .145, .19, .25, .32, .38, .44, .48, .56], [.90, .86, .90, 1.0, 1.07, 1.06, 1.0, .97, 1.0])); x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx * slim_ + off)), y - math.cos(a) * (ry * slim_ + off), z))
KIND = "SKIN" if EVA else "CLOTH"
for s in (1, -1):
    k = "L" if s > 0 else "R"; A = np.linspace(-math.pi, math.pi, 16 if LOW else 28, False); X = float(np.interp(.12, heights, table[:, 0]))
    loft([[limb(s, z, a) for a in A] for z in ((.80, .74, .67, .60, .545, .505, .475, .445, .40, .34, .27, .20, .145, .115) if LOW else np.linspace(.80, .115, 24))], "legs", leg(s), KIND)
    fw = lambda p: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    def hoop2(y, half, z0, z1, n=12 if LOW else 18): c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    loft([hoop2(*r) for r in ((.060, .016, .060, .118), (.050, .028, .050, .138), (.032, .033, .044, .150), (.008, .033, .034, .146), (-.016, .033, .025, .119), (-.040, .034, .015, .090), (-.064, .033, .010, .066), (-.086, .026, .010, .046))], "legs", fw, KIND)
    shoe = [(.069, .012, .052, .092), (.061, .031, .040, .100), (.038, .0365, .036, .078), (.010, .0370, .024, .062), (-.016, .0385, .016, .052), (-.040, .0395, .008, .052), (-.056, .0395, .003, .062), (-.070, .0385, .001, .068), (-.092, .0325, .002, .055), (-.110, .0215, .004, .040), (-.122, .008, .010, .028)]
    first = len(V); loft([hoop2(*r) for r in shoe], "shoe", fw); half = lambda y: float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))
    ys = (.030, .046, .060, .066); loft([[U((s * X + sx * half(y) * n, y * 1 + (.004 if z < .02 else 0), z)) for sx, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z, n in ((0, .74), (.028, .78), (.058, .98))], "shoe", fw)
    if not EVA:
        WHOLE = True; tube([limb(s, .152 - .006 * math.cos(a), a, .0045) for a in np.linspace(0, math.tau, 14, False)], .0056, "shoe", fw, sides=5, closed=True); WHOLE = False

# ---------------------------------------------------------------- hair: the cap, the long hair behind, fringe and side strands
def line(az): return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
A = np.linspace(-math.pi, math.pi, 28 if LOW else 56, False); loft([[skull(az, line(az), -.016) for az in A]] + [[skull(az, line(az) + (deg(85) - line(az)) * t, .004) for az in A] for t in np.linspace(0, 1, 7 if LOW else 11)], "hair", HEADW, "HAIR")
mantle(-.012, .92, "deep", 19 if LOW else 37, 8 if LOW else 14, -.004)
#        across, from, to, half width, how far the tip swings out, how high it lies
BACK = (((.09, .02, .80, .034, -1.0, .006), (.20, .0, .97, .044, -.7, .011), (.36, .0, .84, .046, -.4, .006), (.50, .0, 1.0, .048, .3, .013), (.65, .0, .87, .046, .5, .006), (.80, .0, .94, .044, .7, .011), (.91, .02, .77, .034, 1.0, .006)) if EVA else
        ((.085, .02, .84, .040, -.8, .006), (.18, .0, .97, .050, -.5, .012), (.34, .0, .86, .054, -.3, .006), (.50, .0, 1.0, .056, .15, .014), (.66, .0, .90, .054, .3, .006), (.82, .0, .95, .050, .5, .012), (.915, .02, .80, .040, .8, .006)))
crown = lambda u: min(1, .12 + 4 * u) * (1 - max(0, (u - .72) / .28) ** 1.6)          # the strands are wide soon after the crown and cover the cap
for i, (u, v0, v1, wide, swing, off) in enumerate(BACK):
    size = .024 if EVA else .028; turn_ = (.0, .9, .2, 1.1, .3, .8, .1)[i]; p = [fall_(u, v0 + (v1 - v0) * t, .003 + off * step(.10, .40, t) + (.009 if .1 < u < .9 else -.004) * step(0, .06, t) * step(.42, .24, t)) + U((size * curl(t, turn_), size * .5 * curl(t, turn_ + 1.2), 0)) for t in np.r_[np.linspace(0, .28, 9), np.linspace(.28, 1, 8)[1:]]]
    p += [p[-1] + U((swing * .016, .012, -.012)), p[-1] + U((swing * .040, .020, -.014 if EVA else -.030))]; first = len(V); rows_ = 24 if LOW else 40; lock(p, wide, "hair", .32, hanging(u), U((0, -.08, 1.15)), crown, rows_)
    for r in range(rows_):                              # the painted light follows the wave
        for q in range(first + r * 8, first + r * 8 + 8): TONE[q] = max(0, min(1, TONE[q] + .30 * curl(r / (rows_ - 1), turn_ + .8)))
def waved(points, turn_, size=.020): return [p + U((size * curl(j / (len(points) - 1), turn_), 0, 0)) for j, p in enumerate(points)]
for s in (1, -1):                                       # looser strands at the sides: Eva's turn up at the tips, Mor's fall wide over the arms
    u = .03 if s < 0 else .97; g = hanging(u); c = U((0, -.08, 1.15))
    lock([skull(s * deg(96), deg(26), -.010), skull(s * deg(97), deg(8), .003), U((s * .137, .046, 1.520)), U((s * .130, .056, 1.440)), U((s * .138, .056, 1.365)), U((s * .150, .046, 1.300)), U((s * .154, .036, 1.255))], .038, "hair", .34, g, c, full, 12 if LOW else 24)          # from behind the ear over the shoulder: joins the front strands and the long hair
    if EVA:
        lock(waved([fall_(u, .10, -.004), fall_(u, .30, .006), U((s * .160, .096, 1.300)), U((s * .178, .100, 1.215)), U((s * .200, .100, 1.165)), U((s * .226, .098, 1.160))], s * .9), .032, "hair", .34, g, c, full, 11 if LOW else 22)
        lock(waved([fall_(u, .14, -.004), U((s * .158, .070, 1.400)), U((s * .164, .072, 1.335)), U((s * .182, .070, 1.290)), U((s * .204, .066, 1.284))], s * .9), .026, "deep", .34, g, c, full, 9 if LOW else 18)
    else:
        lock(waved([fall_(u, .10, -.004), fall_(u, .30, .006), U((s * .172, .104, 1.290)), U((s * .198, .116, 1.200)), U((s * .190, .122, 1.125)), U((s * .206, .122, 1.065)), U((s * .230, .116, 1.040))], s * .9), .038, "hair", .34, g, c, full, 13 if LOW else 26)
        lock(waved([fall_(u, .14, -.004), U((s * .160, .084, 1.400)), U((s * .172, .092, 1.310)), U((s * .196, .098, 1.225)), U((s * .196, .100, 1.160)), U((s * .218, .096, 1.130))], s * .9), .030, "deep", .34, g, c, full, 11 if LOW else 22)

FR = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2")]
FRINGE = ((((-2, 1.704), (-34, 1.688), (-58, 1.640), (-72, 1.575), (-78, 1.512)), .032, .017, .02, 1, 0), (((-2, 1.706), (-24, 1.686), (-42, 1.640), (-52, 1.590), (-56, 1.535)), .032, .013, 0, 1, 0), (((-1, 1.706), (-14, 1.682), (-25, 1.636), (-32, 1.590), (-34, 1.552)), .031, .009, .03, 1, 0),
          (((0, 1.704), (-6, 1.676), (-11, 1.630), (-13, 1.580), (-10, 1.530)), .028, .0055, 0, 1, 1), (((1, 1.704), (6, 1.676), (10, 1.632), (13, 1.588), (17, 1.548)), .029, .0100, .02, -1, 1),
          (((1, 1.706), (15, 1.682), (27, 1.636), (34, 1.588), (35, 1.543)), .031, .0065, 0, -1, 2), (((2, 1.706), (25, 1.686), (44, 1.640), (54, 1.590), (58, 1.532)), .032, .0125, .03, -1, 2), (((2, 1.704), (35, 1.688), (60, 1.640), (74, 1.575), (80, 1.508)), .032, .017, 0, -1, 2)) if EVA else \
         ((((6, 1.704), (-30, 1.688), (-57, 1.642), (-73, 1.578), (-81, 1.505)), .032, .017, 0, 1, 0), (((6, 1.706), (-20, 1.688), (-41, 1.646), (-54, 1.595), (-61, 1.540)), .033, .013, .03, 1, 0), (((7, 1.706), (-10, 1.684), (-24, 1.640), (-32, 1.592), (-34, 1.550)), .032, .009, 0, 1, 0),
          (((7, 1.704), (-1, 1.678), (-8, 1.632), (-11, 1.585), (-8, 1.538)), .029, .0055, .02, 1, 1), (((8, 1.704), (11, 1.676), (14, 1.632), (15, 1.590), (12, 1.552)), .026, .0095, 0, -1, 1),
          (((8, 1.706), (21, 1.684), (32, 1.640), (39, 1.592), (42, 1.545)), .032, .006, .03, -1, 2), (((9, 1.706), (30, 1.688), (48, 1.644), (59, 1.592), (64, 1.535)), .033, .0125, 0, -1, 2), (((9, 1.704), (38, 1.688), (62, 1.642), (76, 1.578), (83, 1.505)), .032, .017, .02, -1, 2))
for pts, wide, lift, dark, side, i in FRINGE: sweep(pts, wide, FR[i], lift, end=.0005, dark=dark, side=side)
long_ = lambda u: min(1, .04 + 2.6 * u) * (1 - max(0, (u - .45) / .55) ** 1.4)
for s, k in ((1, "L"), (-1, "R")):                      # long strands before the ears, down to the chest
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name]); end = [U((s * .092, -.105, 1.262)), U((s * .112, -.102, 1.225))] if EVA else [U((s * .088, -.108, 1.258)), U((s * .104, -.108, 1.205)), U((s * .092, -.106, 1.165))]
    lock([skull(s * deg(58), deg(46), -.010), skull(s * deg(74), deg(22), .014), U((s * .133, -.026, 1.545)), U((s * .134, -.024, 1.490)), U((s * .126, -.048, 1.430)), U((s * .098, -.078, 1.375)), U((s * .106, -.096, 1.318))] + end, .028, weight=w, shape=long_, n=15 if LOW else 28)
    lock([skull(s * deg(80), deg(36), -.010), skull(s * deg(86), deg(12), .012), U((s * .140, .010, 1.520)), U((s * .130, .010, 1.440)), U((s * .128, -.018, 1.370)), U((s * .138, -.034, 1.310))], .030, "deep", weight=w, shape=long_, n=10 if LOW else 18)

# ---------------------------------------------------------------- white ruffled band over the head, a black bow at each side
def over(phi, r, y): t = math.radians(phi); return U((MID.x + math.sin(t) * (SIZE.x + r), MID.y - .022 + y + .030 * (abs(phi) / 80) ** 2, MID.z + math.cos(t) * (SIZE.z + r)))
P_ = np.linspace(-58, 58, 53 if LOW else 121); tall_ = lambda p: min(1, (60 - abs(p)) / 20) ** .6; scallop = lambda p: abs(math.cos(math.radians(p) * 180 / 116 * 6.5))
for way_, high, wide_ in ((-1, .005, .036), (1, .017, .036)):           # the front frill lies on the hair, the one behind it rises a little and leans back
    first = len(V); g = [[over(p, .012 + high * tall_(p) * math.sin(v * math.pi / 2) * (.70 + .30 * scallop(p) ** .7), way_ * (.003 + wide_ * tall_(p) * v * (.74 + .26 * scallop(p) ** .7))) for p in P_] for v in ((0, .55, 1) if LOW else (0, .3, .6, .85, 1))]
    slab(g, .0045, "white", HEADW); n = len(P_); m_ = len(g); [TONE.__setitem__(first + q, .45 + .45 * (q // n) / (m_ - 1) * (.4 + .6 * scallop(P_[q % n]))) for q in range(n * m_)]
tube([over(p, .009, 0) for p in P_[::3 if LOW else 4]], .0080, "white", HEADW, sides=6)
for s in (1, -1):
    c = skull(s * deg(84), deg(17), .029); out = U((s * .93, -.36, .10)).normalized(); side = out.cross(U((0, 0, 1))).normalized(); size = .044 if EVA else .047
    bow(c, side, (0, 0, 1), out, size, .0175, .0105, "black", HEADW)
    for d in (1, -1): strip([c + side * d * .005, c + side * d * .016 + out * .010 + U((0, 0, -.034)), c + side * d * .026 + out * .014 + U((0, 0, -.068 if EVA else -.078))], lambda u: .008 + .005 * u, out, "black", HEADW, n=4 if LOW else 9)
