"""nashira_parts.py: clothes, horns and hair of Nashira. Run by make_nashira.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Heights of the grown body: chin 1.45, collar 1.42 to 1.36, clasps 1.315, belts 1.05 to .97, hem of the coat .385 (front points .33), boots up to .52, hem of the cloak .28."""
U = Vector; SPOT.clear(); LENGTH.clear()
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 28 if LOW else 44; ANGLES = np.linspace(0, math.tau, ROUND, False)

# ---------------------------------------------------------------- the coat above the belt: violet, black star panels in front with silver edges, high collar
PW = lambda z: float(np.interp(z, [.96, 1.06, 1.16, 1.24, 1.30, 1.345], [.052, .046, .052, .060, .058, .050]))              # half width of the black panels
loft([[around(z, a) for a in ANGLES] for z in ((1.00, 1.05, 1.09, 1.13, 1.17, 1.21, 1.25, 1.285, 1.315, 1.34, 1.362, 1.385) if LOW else np.linspace(1.00, 1.385, 20))], "violet", trunk)
PZ = np.linspace(1.352, 1.005, 9 if LOW else 18); down = lambda z: (1.352 - z) / (1.352 - .33)                             # way along the painted panel, from collar to hem
for s in (1, -1):
    first = len(V); g = [[front(s * PW(z) * x, z, .0045) for x in (0, .5, 1)] for z in PZ]; slab(g, .0045, "panel", trunk)
    for j in range(2):
        for i, z in enumerate(PZ):
            for k, x in enumerate((0, .5, 1)): SPOT[first + j * 3 * len(PZ) + i * 3 + k] = (down(z), (.25 + (.23 * x - .115) * 2) + (.5 if s > 0 else 0))
    tube([front(s * PW(z), z, .0055) for z in PZ], .0036, "silver", trunk, sides=4)
    tube([front(s * x, z, .0075) for x, z in ((.074, 1.332), (.040, 1.308), (0, 1.288))], .0036, "silver", trunk, sides=4)     # the pointed line under the collar
tube([front(0, z, .0070) for z in PZ], .0040, "silver", trunk, sides=4)
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
A = np.linspace(0, math.tau, 24 if LOW else 40, False); dip = lambda a: .016 * math.exp(-(((a + math.pi) % math.tau - math.pi) / .30) ** 2)
bands([[neck(1.352, .072, a) for a in A], [neck(1.385, .0590, a) for a in A], [neck(1.412 - dip(a), .0560, a) for a in A], [neck(1.422 - dip(a), .0575, a) for a in A], [neck(1.422 - dip(a), .0505, a) for a in A], [neck(1.38, .050, a) for a in A]], ["black", "black", "silver", "silver", "black"], trunk)
tube([neck(z, r, 0) + U((0, -.002, 0)) for z, r in ((1.404, .0565), (1.385, .060), (1.352, .074))], .0040, "silver", trunk, sides=4)

# ---------------------------------------------------------------- the coat below the belt, in one piece with its rose lining
def small_coat(p):
    top, low = small_trunk(U((0, 0, COATTOP))).z, small_leg(U((.09, 0, COATHEM))).z; t = (COATTOP - p.z) / (COATTOP - COATHEM); return U((p.x * .97, .012 + (p.y - .012) * .97, top + (low - top) * t))
tie_coat = hang("Skirt", COATU, 3)
def on_coat(u, v, p):
    own = step(.04, .30, v); w = {n: x * (1 - own) for n, x in trunk((p.x, p.y, max(p.z, .90))).items()}
    for n, x in tie_coat(u, (v - .08) / .92).items(): w[n] = w.get(n, 0) + x * own
    return best4(w)
FRONTS = .150                                            # so much of the way round belongs to a black panel on each side
def panel_uv(u, v): left = u > .5; q = (1 - u if left else u) / FRONTS; return (down(coat(u, v).z), .02 + .46 * min(1, q) + (.5 if left else 0))
cloth(coat, np.linspace(0, 1, 9 if LOW else 16), 32 if LOW else 60, .006, on_coat, lambda u, v: "panel" if min(u, 1 - u) < FRONTS else "violet", "lining", small_coat, .013, "silver", (0, .01, .75), lambda u, v: .52 + .30 * math.cos(6 * math.tau * u + math.pi) * min(1, v * 1.6), panel_uv, marks=(FRONTS, 1 - FRONTS))
for s in (0, 1):                                         # the silver line between panel and side
    pts = [coat(FRONTS if not s else 1 - FRONTS, v, .0025) for v in np.linspace(.02, .985, 8 if LOW else 18)]; w = lambda p, s=s: on_coat(FRONTS if not s else 1 - FRONTS, min(1, max(0, (COATTOP - p[2]) / (COATTOP - COATHEM))), U(p)); w.region = small_coat; tube(pts, .0040, "silver", w, sides=4)
# two crossed belts with star buckles
def hips(a, z, off): p = around(z, a, .010 + off); q = coat(coat_u(a), max(0, (COATTOP - z) / (COATTOP - COATHEM)), off); return q if z < COATTOP and U((q.x, q.y - .01, 0)).length > U((p.x, p.y - .01, 0)).length else p
belted = there(lambda p: trunk((p[0], p[1], max(.93, p[2]))), "trunk"); BA = np.linspace(0, math.tau, 32 if LOW else 60, False)
for s, off in ((1, .006), (-1, .0115)):
    mid_ = lambda a: 1.012 + s * .036 * math.sin(a); frill([[hips(a, mid_(a) + h, off + o) for a in BA] for h, o in ((.0135, .000), (.0125, .005), (-.0125, .005), (-.0135, .000), (0, -.006))], "belt", belted, 0)
for a, z in ((-.62, 1.012 + .036 * math.sin(.62)), (-.62, 1.012 - .036 * math.sin(.62)), (.62, 1.012 - .036 * math.sin(.62))): spark(hips(a, z, .020), (math.sin(a), -math.cos(a), .05), .021, .007, "silver", belted)

# ---------------------------------------------------------------- cloak, hood and clasps
def small_cloak(p):
    a, b = small_trunk(U((0, 0, 1.0))).z, small_leg(U((.09, 0, .28))).z; k = curve(p.z, [.28, 1.0, 1.12, 1.30, 1.38], [.95, .96, .96, .92, .88]); return U((p.x * k, .014 + (p.y - .014) * curve(p.z, [.28, 1.0, 1.30, 1.38], [.95, .98, .96, .90]), small_trunk(U((0, 0, p.z))).z if p.z > 1.0 else a + (b - a) * (1.0 - p.z) / .72))
tie_cloak = hang("Cloak", CLOAKU, 3)
def on_shoulders(p):
    """The upper edge lies on the shoulders: chest bone, and a little of the shoulder at the outside."""
    k = "L" if p[0] > 0 else "R"; x = .45 * step(.085, .160, abs(p[0])); return {"J_Bip_C_UpperChest": 1 - x, f"J_Bip_{k}_Shoulder": x}
def on_cloak(u, v, p):
    own = step(.14, .40, v); w = {n: x * (1 - own) for n, x in on_shoulders(p).items()}
    for n, x in tie_cloak(u, (v - CLOAKTOP) / (1 - CLOAKTOP)).items(): w[n] = w.get(n, 0) + x * own
    return best4(w)
cloth(cloak, (0, .045, .09, .14, .20, .27, .36, .48, .62, .78, .92) if LOW else np.linspace(0, 1, 24), 30 if LOW else 60, .006, on_cloak, "violet", "sky", small_cloak, .014, "silver", (0, -.06, .9), lambda u, v: .50 + .34 * math.cos(5.5 * math.tau * (u - .5)) * step(.12, .6, v) - .10 * v, None, lambda u, v: (u, 1 - v))
HC = lambda t: (.088 * math.sin(math.pi * t) ** .55 * (1 + .45 * math.sin(math.pi * min(t, 1 - t) * 2)), t)
def hood(t, g):
    """The hood that lies down: a roll from one clasp behind the neck to the other. t along it, g round it; at the back it hangs down in a soft point."""
    a = (2 * t - 1) * 2.42; k = math.cos(a / 2); back__ = max(0, math.cos(a * .62)) ** 1.5; rx, ry = .096 + .030 * math.sin(a) ** 2, .082 + .012 * back__ + .070 * step(1.5, 2.42, abs(a)); c = U((math.sin(a) * rx, .022 + math.cos(a) * ry, 1.316 + .076 * step(2.55, 1.05, abs(a)) - .012 * back__)); out = U((math.sin(a), math.cos(a), 0))
    thick = .011 + .020 * step(2.42, 1.5, abs(a)) + .014 * back__; tall = .013 + .020 * step(2.42, 1.4, abs(a)) + .016 * back__; hangs = .072 * back__ ** 2 * max(0, -math.cos(g)) ** 1.5
    return c + out * math.sin(g) * thick + U((0, 0, math.cos(g) * tall - hangs)) + out * (.012 * back__ * max(0, -math.cos(g)))
HN = 12 if LOW else 18; HT = np.linspace(.012, .988, 19 if LOW else 41); GA = np.linspace(0, math.tau, HN, False); onw = there(on_shoulders, small_cloak); first = len(V)
loft([[hood(t, g) for g in GA] for t in HT], "violet", onw); tone(first, [HN] * len(HT), lambda i, u: .55 + .30 * math.cos(math.tau * u) + .10 * math.sin(i * 1.9))
tube([hood(t, -.55) + U((0, 0, .003)) for t in HT], .0062, "silver", onw, sides=5)
WHOLE = True
for s in (1, -1): p = hood(.012 if s < 0 else .988, 0); c = U((s * .078, min(p.y, front(s * .078, 1.312, .022).y), 1.312)); ball(c, (.0205, .0095, .0205), "silver", onw, n=10 if LOW else 16, m=5 if LOW else 8); spark(c + U((0, -.008, 0)), (s * .25, -1, .1), .012, .005, "silver", onw, 4)
WHOLE = False

# ---------------------------------------------------------------- arms: black sleeves, silver bracers with a point towards the elbow
for s in (1, -1):
    w = arm(s); B = np.linspace(0, math.tau, 14 if LOW else 24, False); r_ = lambda x: float(np.interp(x, [.055, .085, .110, .16, .23, .30, .35, .40, .47], [.044, .049, .048, .043, .040, .0385, .0390, .0385, .034]))
    first = len(V); xs = (.055, .085, .110, .145, .19, .24, .285, .320, .345, .365, .39, .42, .47) if LOW else np.linspace(.055, .47, 26)
    loft([[U((s * x, .022 + math.sin(a) * r_(x) * (1 + .02 * math.sin(x * 90)), 1.329 + math.cos(a) * r_(x) * (1 + .03 * math.sin(x * 90 + a)))) for a in B] for x in xs], "black", w); tone(first, [len(B)] * len(xs), lambda i, u: .50 + .28 * math.cos(math.tau * u) + .16 * math.sin(i * 2.4))
    top_ = lambda a: .408 - .050 * max(0, math.cos(a)) ** 2; bx = lambda a, t: top_(a) + (.560 - top_(a)) * t; br = lambda t: float(np.interp(t, [0, .3, .7, 1], [.0445, .0412, .0355, .0338])); first = len(V)
    loft([[U((s * bx(a, t), .022 + math.sin(a) * (br(t) + o), 1.331 + math.cos(a) * (br(t) + o))) for a in B] for t, o in ((.03, -.010), (0, 0), (.05, .003), (.10, 0), (.5, 0), (.90, 0), (.95, .003), (1, 0), (.985, -.009))], "silver", w); tone(first, [len(B)] * 9, lambda i, u: .45 + .40 * math.cos(math.tau * u * 2 + .4) - .3 * (i in (0, 3, 5, 8)))
    if not LOW: tube([U((s * x, .022 + y, 1.331 + br(.4) + .001 - y * y * 11)) for x, y in ((.385, 0), (.43, .016), (.47, 0), (.51, -.013), (.545, 0))], .0022, "silver", w, sides=4)

# ---------------------------------------------------------------- legs: her right white, her left black, metal boots up to the knee
def limb(s, z, a, off=0): x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
loft([[around(z, a, -.002) for a in np.linspace(0, math.tau, 20 if LOW else 32, False)] for z in (1.04, .98, .92, .87, .84)], "black", pelvis)
for s in (1, -1):
    k = "L" if s > 0 else "R"; cloth_ = "black" if s > 0 else "white"; A = np.linspace(-math.pi, math.pi, 16 if LOW else 28, False); X = float(np.interp(.12, heights, table[:, 0]))
    up_ = [[U((s * max(.0005, x + rx * math.sin(a)), .002 - ry * math.cos(a), z)) for a in A] for z, x, rx, ry in ((.955, .062, .064, .098), (.90, .067, .068, .097), (.85, .075, .072, .092), (.81, .081, .072, .088))]
    first = len(V); zs = (.76, .70, .63, .57, .525, .49, .455, .42) if LOW else np.linspace(.77, .42, 16); loft(up_ + [[limb(s, z, a, .005 + .002 * math.sin(z * 70)) for a in A] for z in zs], cloth_, lambda p, f=leg(s): pelvis(p) if p[2] > .84 else f(p)); [P.__setitem__(i, "pelvis" if V[i][2] > .80 else "leg") for i in range(first, len(V))]
    fw = lambda p: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    rim_ = lambda a: .462 + .062 * max(0, math.cos(a)) ** 3; first = len(V); low_ = lambda p: {f"J_Bip_{k}_LowerLeg": 1}; low_.region = "leg"
    shank = lambda a, t, o: limb(s, rim_(a) + (.105 - rim_(a)) * t, a, float(np.interp(t, [0, .10, .30, .60, .85, 1], [.016, .014, .012, .012, .014, .017])) + o)
    ts = ((.02, -.010), (0, 0), (.03, .003), (.07, 0), (.25, 0), (.45, 0), (.65, 0), (.85, 0), (1, 0)); loft([[shank(a, t, o) for a in A] for t, o in ts], "silver", fw); tone(first, [len(A)] * len(ts), lambda i, u: .46 + .36 * math.cos(math.tau * u * 2 + .5) + .10 * math.cos(math.tau * u) - .28 * (i in (0, 3)))
    spark(limb(s, .470, 0, .019), (0, -1, .05), .026, .008, "silver", low_, 4); WHOLE = True
    tube([shank(a, 0, .001) for a in A[::2 if LOW else 1]], .0042, "silver", low_, sides=4, closed=True); WHOLE = False
    def hoop2(y, half, z0, z1, n=12 if LOW else 18): c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.074, .014, .046, .122), (.064, .036, .036, .140), (.036, .0420, .032, .150), (.006, .0425, .022, .146), (-.020, .0430, .014, .124), (-.044, .0430, .007, .098), (-.070, .0410, .002, .078), (-.096, .0340, .002, .060), (-.118, .0215, .004, .044), (-.134, .006, .010, .028)]
    first = len(V); loft([hoop2(*r) for r in shoe], "silver", fw); tone(first, [12 if LOW else 18] * len(shoe), lambda i, u: .42 + .30 * math.sin(math.tau * u) + .22 * (i % 2)); half = lambda y: float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))
    ys = (.026, .044, .060, .068); loft([[U((s * X + sx * half(y) * n, y, z)) for sx, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z, n in ((0, .78), (.026, .82), (.054, .98))], "silver", fw)
    for y0, h in ((-.030, .118), (-.066, .086)): loft([[U((s * X + math.cos(a) * (half(y0 + dy) + o), y0 + dy, .012 + math.sin(a) * (h - .012 + o * .8))) for a in np.linspace(.42, math.pi - .42, 7 if LOW else 12)] for dy, o in ((.016, -.004), (.014, .004), (-.012, .0055), (-.016, -.003))], "silver", fw)      # the plates over the instep

# ---------------------------------------------------------------- hair. grown(): how far down the hair each new corner lies, for the way from violet to blue
def grown(first): LENGTH.update({i: step(1.60, 1.04, V[i][2]) ** .9 for i in range(first, len(V))})
start = len(V)
def line(az): return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
A = np.linspace(-math.pi, math.pi, 28 if LOW else 56, False); n_ = len(A); k0 = len(C); ups = np.linspace(0, 1, 8 if LOW else 12)
loft([[skull(az, line(az), -.016) for az in A]] + [[skull(az, line(az) + (deg(88.5) - line(az)) * t, .005) for az in A] for t in ups], "hair", HEADW, "HAIR")
for i in range(k0, len(C)):                               # rose before a clean line from ear to ear
    q = i - k0; j = q % n_ if q < n_ * len(ups) or q >= n_ * (len(ups) + 1) else 0
    if j < n_ - 1 and abs(A[j] + A[j + 1]) / 2 < deg(90): C[i] = "rose"
tone(start, [n_] * (len(ups) + 1), lambda i, u: .40 + .34 * math.exp(-((i / len(ups) - .62) / .13) ** 2) - .10 * (i < 2)); TONE.update({start + n_ * (len(ups) + 1) + i: .42 for i in range(2)})
mantle(-.012, .92, "deep", 19 if LOW else 37, 8 if LOW else 14, -.003)
#        across, from, to, half width, how far the tip swings out, how high it lies
BACK = ((.05, .02, .86, .038, -1.0, .006), (.18, .025, 1.0, .048, -.7, .012), (.34, .025, .92, .052, -.4, .006), (.50, .025, 1.0, .054, .3, .014), (.66, .025, .94, .052, .5, .006), (.82, .025, 1.0, .048, .7, .012), (.95, .02, .88, .038, 1.0, .006)); c = U((0, -.08, 1.15))
crown = lambda u: min(1, .12 + 4 * u) * (1 - max(0, (u - .72) / .28) ** 1.6)          # wide soon after the crown: the strands cover the cap
for i, (u, v0, v1, wide, swing, off) in enumerate(BACK):
    p = [fall_(u, v0 + (v1 - v0) * t, .002 + off * step(.12, .45, t) + (.006 if .1 < u < .9 else -.002) * step(0, .06, t) * step(.42, .24, t)) + U((.050 * t * math.sin(t * 9.5 + i * 1.9) * step(.15, .5, t), .018 * math.sin(t * 8 + i * 2.3) * t, 0)) for t in np.r_[np.linspace(0, .28, 9), np.linspace(.28, 1, 8)[1:]]]
    p += [p[-1] + U((swing * .020, .014, -.014)), p[-1] + U((swing * .066, .024, -.002))]; lock(p, wide, "hair", .30, hanging(u), c, crown, 20 if LOW else 34)
for s in (1, -1):                                        # loose waves at the sides, turned up at the tips, in front of the shoulders of the cloak
    u = .03 if s < 0 else .97; g = hanging(u); lock([skull(s * deg(94), deg(66), .002), skull(s * deg(93), deg(52), .007), skull(s * deg(92), deg(34), .008), skull(s * deg(92), deg(14), .007), skull(s * deg(94), deg(-6), .004), U((s * .127, .050, 1.520)), U((s * .124, .062, 1.480))], .036, "hair", .30, g, c, crown, 11 if LOW else 20)          # closes the notch behind the horn
    lock([fall_(u, .10, -.004), fall_(u, .30, .008), U((s * .188, .100, 1.330)), U((s * .214, .104, 1.235)), U((s * .232, .110, 1.150)), U((s * .262, .108, 1.100)), U((s * .300, .102, 1.108))], .030, "hair", .36, g, c, full, 13 if LOW else 26)
    lock([fall_(u, .14, -.004), U((s * .160, .070, 1.420)), U((s * .200, .070, 1.355)), U((s * .232, .066, 1.290)), U((s * .246, .066, 1.225)), U((s * .280, .060, 1.205))], .021, "deep", .36, g, c, full, 11 if LOW else 20)
grown(start)
WHOLE = True                                             # a few small stars in the ends
for i, (u, v) in enumerate(((.20, .93), (.33, .80), (.44, .95), (.52, .78), (.60, .90), (.72, .82), (.81, .94))):
    if LOW and i % 2: continue
    p = mane(u, v); spark(p + U((.0, .034, 0)), (0, 1, .1), .0085, .003, "star", hanging(u), 4, inner=.30)
WHOLE = False

FR = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2")]
FRINGE = (((( -3, 1.704), (-34, 1.688), (-58, 1.640), (-72, 1.575), (-79, 1.500)), .033, .017, .02, 1, 0), (((-3, 1.706), (-24, 1.686), (-43, 1.640), (-54, 1.585), (-60, 1.525)), .034, .013, 0, 1, 0), (((-2, 1.706), (-14, 1.682), (-26, 1.636), (-34, 1.588), (-38, 1.545)), .033, .009, .03, 1, 0),
          (((-1, 1.704), (-7, 1.676), (-13, 1.630), (-14, 1.580), (-7, 1.525)), .030, .0055, 0, 1, 1), (((1, 1.704), (5, 1.676), (8, 1.632), (9, 1.588), (5, 1.545)), .026, .0100, .02, -1, 1),
          (((1, 1.706), (15, 1.682), (26, 1.636), (32, 1.586), (31, 1.538)), .033, .0065, 0, -1, 2), (((2, 1.706), (25, 1.686), (44, 1.640), (55, 1.588), (61, 1.525)), .034, .0125, .03, -1, 2), (((2, 1.704), (35, 1.688), (60, 1.640), (74, 1.575), (81, 1.498)), .033, .017, 0, -1, 2))
for pts, wide, lift, dark, side, i in FRINGE: sweep(pts, wide, FR[i], lift, end=.0005, dark=dark, side=side, colour="rose")
long_ = lambda u: min(1, .04 + 2.6 * u) * (1 - max(0, (u - .50) / .50) ** 1.5)
for s, k in ((1, "L"), (-1, "R")):                       # the two rose strands before the ears, down to the chest
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name])
    lock([skull(s * deg(52), deg(50), -.010), skull(s * deg(68), deg(24), .014), U((s * .136, -.026, 1.545)), U((s * .140, -.022, 1.490)), U((s * .130, -.050, 1.430)), U((s * .110, -.086, 1.392)), U((s * .116, -.112, 1.352)), U((s * .130, -.124, 1.318)), U((s * .116, -.130, 1.288)), U((s * .092, -.130, 1.280))], .026, "rose", .36, w, shape=long_, n=16 if LOW else 28)
    lock([skull(s * deg(80), deg(54), .002), skull(s * deg(83), deg(38), .009), skull(s * deg(85), deg(20), .011), skull(s * deg(85), deg(4), .009), skull(s * deg(83), deg(-8), .004)], .024, "rose", .30, HEADW, shape=full, n=7 if LOW else 12)          # over the ear: closes the dark gap between rose and violet
    lock([skull(s * deg(74), deg(38), -.010), skull(s * deg(80), deg(12), .012), U((s * .146, .000, 1.520)), U((s * .140, -.012, 1.450)), U((s * .146, -.050, 1.390)), U((s * .158, -.070, 1.350))], .017, "rose", .36, w, shape=long_, n=10 if LOW else 18)

# ---------------------------------------------------------------- two silver crescents above the ears, the moth on the one at her left
def horn(s, t):
    b = skull(s * deg(82), deg(24), -.010); a = -.55 + 2.35 * t; r = .098 if s > 0 else .090; c = b + U((-s * .066, .004, .046)); return c + U((s * math.cos(a) * r * .62 + s * .022, -.012 * t, math.sin(a) * r * 1.12))
for s in (1, -1):
    n = 10 if LOW else 18; q = [horn(s, t) for t in np.linspace(0, 1, n)]; fr = frames(q); rings = []; first = len(V)
    for i, (p, a, b) in enumerate(fr): t = i / (n - 1); r = max(.0008, .0215 * min(1, .75 + 1.2 * t) * (1 - t ** 2.2)); out = (p - (q[0] + q[-1]) * .5).normalized(); d = U((0, 1, 0)); rings.append([p + out * math.cos(g) * r + d * math.sin(g) * r * .55 for g in np.linspace(0, math.tau, 8, False)])
    loft(rings, "silver", HEADW); tone(first, [8] * n, lambda i, u: .52 + .40 * math.cos(math.tau * u) + .06 * math.sin(i * 2))
at = horn(1, .52) + U((.026, -.004, .004)); WHOLE = True
for s, up, long_w, wide_w in ((1, .85, .058, .030), (-1, 1.45, .050, .026), (1, -.05, .036, .022), (-1, .55, .030, .018)):          # four wings, half open
    way = U((math.cos(up), -.35 * s, math.sin(up))).normalized(); side = way.cross(U((0, -1, 0))).normalized(); slab([[at + way * long_w * t + side * wide_w * x * (.25 + .75 * math.sin(math.pi * min(1, .2 + t * .72))) for x in (-.5, 0, .5)] for t in (0, .45, .85, 1)], .0022, "moth", HEADW)
ball(at, (.0050, .0050, .0130), "moth", HEADW, n=6, m=5); WHOLE = False
