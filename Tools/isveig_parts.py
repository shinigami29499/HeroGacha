"""isveig_parts.py: clothes, hair, horns, dragon tail and ice axes of Isveig after the owner's sheet of 1 January 2027 (work/isveig-owner-2027-01-01/sheet.webp). Run by make_isveig.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Everything is drawn in the grown body (chin 1.44, collar 1.42, belt 1.00); what hangs from a chain of bones has no region, so the fight body finds its place through its bones. make_isveig.py holds the measures (panels, long hair, tail, axes).
Under the open sides of the dress she wears plain dark briefs (owner's rule: nothing may show in any move)."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 48 if LOW else 88; ANGLES = np.linspace(0, math.tau, ROUND, False); D = math.degrees
turned = lambda a: (a + math.pi) % math.tau - math.pi
def onbody(p): return pelvis(p) if p[2] < 1.0 else trunk(p)
onbody.region = "trunk"
from mathutils.kdtree import KDTree
def on_sheet(point, tie, nu=44, nv=26):
    """Weights for something that lies on a cloth: every corner takes the weights of the nearest place of the cloth. point(u, v): the cloth; tie(u, v, p): its weights."""
    pts = [(u, v, U(point(u, v))) for u in np.linspace(0, 1, nu) for v in np.linspace(0, 1, nv)]; tree = KDTree(len(pts)); [tree.insert(p, i) for i, (_, _, p) in enumerate(pts)]; tree.balance()
    def w(p): i = tree.find(U(p))[1]; u, v, _ = pts[i]; return tie(u, v, U(p))
    w.region = None; return w

# ---------------------------------------------------------------- trunk: skin; over it the bodice of the dress, navy, closed, with a narrow collar piece, a window on each side of the chest, a round window in each side
loft([[around(z, a, -.003) for a in ANGLES] for z in (np.linspace(.945, 1.385, 19) if LOW else np.linspace(.945, 1.385, 38))], "skin", onbody, "SKIN")
TOPA = lambda a: float(np.interp(abs(D(turned(a))), [0, 30, 40, 52, 62, 75, 95, 115, 130, 142, 152, 180], [1.392, 1.392, 1.362, 1.310, 1.258, 1.236, 1.232, 1.245, 1.300, 1.350, 1.385, 1.392]))
LOWA = lambda a: .985
CREASE = [((.095, 1.08), (.030, 1.045), .007, .8), ((.100, 1.055), (.045, 1.020), .007, .7)]
def creases(x, z):
    h = 0
    for (x0, z0), (x1, z1), wide, high in CREASE:
        dx, dz = x1 - x0, z1 - z0; n = math.hypot(dx, dz); t = ((abs(x) - x0) * dx + (z - z0) * dz) / n / n; d_ = ((abs(x) - x0) * dz - (z - z0) * dx) / n
        if -.15 < t < 1.15: h += high * math.sin(math.pi * min(1, max(0, (t + .15) / 1.3))) ** .8 * (math.exp(-(d_ / wide) ** 2) - .85 * math.exp(-((d_ - 1.7 * wide) / wide) ** 2))
    return max(-1, min(1, h))
def shell(top, low, off, colour, weight, rows, light=None, thick=.006):
    """A closed layer round the trunk between two edges that rise and fall."""
    T_ = np.linspace(0, 1, rows); at = lambda a, t, o: around(top(a) + (low(a) - top(a)) * t, a, o); r = [[at(a, t, off + (.0022 * creases(around(1.1, a).x, top(a) + (low(a) - top(a)) * t) if light else 0)) for a in ANGLES] for t in T_] + [[at(a, t, off - thick) for a in ANGLES] for t in T_[::-1]]
    k, n = len(r), ROUND; first = len(V); add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, weight)
    if light and len(V) > first:
        for i, t in enumerate(T_):
            for j, a in enumerate(ANGLES): z = top(a) + (low(a) - top(a)) * t; TONE[first + i * n + j] = max(0, min(1, light(around(z, a).x, z, a)))
shell(TOPA, LOWA, .0045, "navy", onbody, 14 if LOW else 34, lambda x, z, a: .56 + .34 * creases(x, z) - .30 * math.exp(-((z - 1.168) / .024) ** 2) * max(0, math.cos(a)) + .14 * math.exp(-((z - 1.225) / .026) ** 2) * max(0, math.cos(a)) - .14 * step(.6, 1.6, abs(turned(a))))
WHOLE = True
def piping(points, r=.0030, colour="silver", w=onbody, closed=False): tube(points, r, colour, w, sides=4, closed=closed)
for s in (1, -1):                                          # the silver edge of each arm window, from the collar piece round to the back
    piping([around(TOPA(s * a), s * a, .0052) for a in np.linspace(deg(34), deg(150), 22 if LOW else 40)])
# two windows in the chest, one on each side of the narrow piece that holds the chain, and the narrow opening between the cups; the skin is laid over the bodice, with a silver edge
def window(rows, cols, edge, off=.0064, thick=.004, w=onbody):
    slab([[front(x, z, off) for x in np.linspace(x0, x1, cols)] for z, x0, x1 in rows], thick, "skin", w)
    if edge: piping([front(x, z, off + .0008) for z, x in edge], closed=True)
for s in (1, -1):
    lobe = [(1.2715 + .0335 * t, s * (.054 - .042 * math.sqrt(max(0, 1 - t * t))), s * (.054 + .042 * math.sqrt(max(0, 1 - t * t)))) for t in np.linspace(-1, 1, 9)]
    window([(z, min(a, b), max(a, b)) for z, a, b in lobe], 5, [(z, a) for z, a, b in lobe] + [(z, b) for z, a, b in lobe[::-1]][1:-1])
window([(z, -w, w) for z, w in ((1.262, .010), (1.235, .008), (1.200, .006), (1.165, .004), (1.135, .002))], 3, None)          # the cleft
for s in (1, -1):                                          # the V of piping under the cups
    piping([front(s * x, z, .0056) for x, z in ((.084, 1.241), (.060, 1.205), (.036, 1.162), (.014, 1.126), (0, 1.106))])
# the round window in each side of the waist, rimmed with silver
def side_window(s, zc=1.140, r=.040, a0=deg(88)):
    rows = []
    for t in np.linspace(-1, 1, 9): h = r * math.sqrt(max(0, 1 - t * t)); rows.append([around(zc + r * t, s * (a0 + h / .105 * q), .0064) for q in np.linspace(-1, 1, 5)])
    slab(rows, .004, "skin", onbody); piping([around(zc + r * math.cos(t), s * (a0 + r * math.sin(t) / .105), .0072) for t in np.linspace(0, math.tau, 20 if LOW else 28, False)], closed=True)
for s in (1, -1): side_window(s)
WHOLE = False
# collar: navy piece up to an iron ring, a gem hung on a chain
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
A = np.linspace(0, math.tau, 24 if LOW else 40, False)
bands([[around(1.366, a, .0045) for a in A], [around(1.366, a, .0045).lerp(neck(1.390, .0560, a), .62) for a in A]] + [[neck(z, r, a) for a in A] for z, r in ((1.392, .0555), (1.398, .0625), (1.436, .0625), (1.440, .0590), (1.440, .0530), (1.384, .0530))], ["navy", "navy", "iron", "iron", "iron", "iron", "iron"], trunk)
WHOLE = True
GEM = front(0, 1.338, .016)
link(front(0, 1.412, .060) + U((0, 0, .004)), (0, 0, 1), (1, 0, 0), .0140, .0085, .0034, "iron", trunk)          # the ring in the front of the collar
ball(GEM, (.0265, .0115, .0265), "ice", trunk, n=12, m=8); spark(GEM + U((0, -.0105, 0)), (0, -1, 0), .0150, .004, "frost", trunk, 6)
tube([GEM + U((.0290 * math.sin(a), -.0040, .0290 * math.cos(a))) for a in np.linspace(0, math.tau, 16, False)], .0040, "iron", trunk, sides=4, closed=True)
for i, z in enumerate((1.376, 1.296, 1.258)): link(front(0, z, .014) + U((0, 0, 0)), (0, 0, 1), (1, 0, 0) if i % 2 else (0, 1, 0), .0175 if i == 0 else .0135, .0090, .0034, "iron", trunk)
WHOLE = False

# ---------------------------------------------------------------- arms: bare; her left arm is wound from the upper arm to the wrist, her right has a mark on the upper arm and a wrap above the wrist; iron cuffs; both hands wrapped
def arm_ring(s, x, off=0, n=20 if LOW else 28):
    xo = O_(x)                                             # x in the arm as it is now, xo in the old measure of the tables
    y0, z0 = .022, float(np.interp(xo, [.06, .085, .105, .125, .155], [1.312, 1.318, 1.322, 1.326, 1.329])); hill = lambda mid, wide: math.exp(-((xo - mid) / wide) ** 2)
    ry = K_ * float(np.interp(xo, [.06, .085, .105, .125, .155, .185, .21, .26, .31, .35, .39, .43, .47], [.038, .0395, .0400, .0390, .0355, .0335, .0350, .0335, .0305, .0295, .0320, .0320, .0300])); rz = ry - K_ * float(np.interp(xo, [.06, .105, .155, .3], [.004, .002, .001, .001]))
    t = step(.40, .47, xo); yw, zw, rw, qw = (float(np.interp(xo, WRISTX, WRIST[:, k])) for k in range(4)); y0, z0, ry, rz = y0 + (yw - y0) * t, z0 + (zw - z0) * t, ry + (rw + .0006 - .0024 * step(.515, .556, xo) - ry) * t, rz + (qw + .0006 - .0024 * step(.515, .556, xo) - rz) * t; out = []
    for a in np.linspace(0, math.tau, n, False):
        b, u = math.cos(a), math.sin(a); r = off + .0040 * hill(.128, .033) * (.55 + .45 * max(0, u)) - .0022 * hill(.188, .014) * (1 - .4 * max(0, -u)); out.append(U((s * x, y0 + (ry + r) * b, z0 + (rz + r) * u)))
    return out
def on_arm(s, x, a, off):
    r = arm_ring(s, x, off, 36); t = (a % math.tau) / math.tau * 36; i = int(t); return r[i % 36].lerp(r[(i + 1) % 36], t - i)
AX = (.060, .092, .118, .144, .170, .196, .224, .256, .288, .320, .352, .385, .42, .46, .50) if LOW else (*np.linspace(.060, .24, 16), *np.linspace(.255, .50, 20))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); loft([arm_ring(s, x) for x in AX], "skin", w, "SKIN")
    def wound(x0, x1, turns, off=.0040, n_=33):
        first = len(V); n = 13 if LOW else n_; T_ = np.linspace(0, 1, n); lies = lambda t, a: (t * turns + .28 * math.sin(a)) % 1; B = np.linspace(0, math.tau, 20 if LOW else 28, False)
        loft([[on_arm(s, x0 + (x1 - x0) * t, a, off * .55 + off * .45 * (1 - lies(t, a)) ** .7) for a in B] for t in T_], "band", w)
        tone(first, [len(B)] * n, lambda i, u: .66 - .62 * step(.62, .95, lies(T_[i], math.tau * u)) + .14 * step(.3, 0, lies(T_[i], math.tau * u)))
    def cuff(xc, half=.034):
        rows = [(xc - half, .006), (xc - half + .004, .0135), (xc - half * .6, .0150), (xc + half * .6, .0150), (xc + half - .004, .0135), (xc + half, .006)]; m_ = 16 if LOW else 24
        first = len(V); loft([arm_ring(s, x, r, m_) for x, r in rows], "iron", w); tone(first, [m_] * len(rows), lambda i, u: .30 + .30 * math.exp(-((((u + .5) % 1 - .30) / .12) ** 2)) + .20 * (i in (1, 4)))
    XC = .452                                              # the cuff, .35 m of the arm from the shoulder joint
    if s > 0: wound(.165, XC - .040, 7, n_=33)
    else: wound(XC - .100, XC - .040, 3, n_=16)
    cuff(XC); wound(XC + .040, XC + .062, 1.6, .0030, 12)
    WHOLE = True                                           # marks on her right upper arm: a long stroke with short branches (dark violet)
    if s < 0:
        for x0, a0, x1, a1 in ((.150, 4.7, .265, 5.0), (.175, 4.75, .200, 5.6), (.205, 4.85, .232, 3.9), (.232, 4.95, .258, 5.75), (.240, 5.0, .262, 4.30), (.160, 4.7, .140, 4.2)):
            tube([on_arm(s, x0 + (x1 - x0) * t + .006 * math.sin(t * 11), a0 + (a1 - a0) * t, .0012) for t in np.linspace(0, 1, 6)], lambda t: .0034 * (1 - .6 * t), "tattoo", w, sides=4)
    WHOLE = False

# ---------------------------------------------------------------- briefs under the open sides of the dress: plain dark cloth from the belt to the top of the thighs; the legs themselves are bare skin
FOLD = lambda x, z: math.sin(38 * z + 26 * abs(x)) * math.exp(-((z - .865) / .045) ** 2)
ZS = np.linspace(.990, .830, 10 if LOW else 20); first = len(V); loft([[around(z, a, .0010 + .0016 * FOLD(around(z, a).x, z)) for a in ANGLES] for z in ZS], "navy", pelvis); tone(first, [ROUND] * len(ZS), lambda i, u: .40 + .16 * FOLD(around(ZS[i], math.tau * u).x, ZS[i]) + .16 * math.exp(-((abs(math.sin(math.tau * u)) - .75) / .18) ** 2))
tube([around(.985, a, .0034) for a in ANGLES], .0024 if not LOW else .0030, "silver", pelvis, sides=4, closed=True)
def limb(s, z, a, off=0): x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
A6 = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
for s in (1, -1):                                          # the leg openings of the briefs: a band of the same cloth round each thigh
    k = "L" if s > 0 else "R"; w = leg(s)
    def hoop(z, x, rx, ry, off=0): return [U((s * (x + (rx + off) * math.sin(a)), .002 - (ry + off) * math.cos(a), z)) for a in A6]
    legw = lambda p, f=w: pelvis(p) if p[2] > .80 else f(p); legw.region = "pelvis"
    loft([hoop(*r) for r in ((.90, .066, .070, .086), (.85, .077, .072, .096), (.82, .080, .075, .097))] + [[limb(s, .800, a, .0045) for a in A6], [limb(s, .795, a, -.004) for a in A6]], "navy", legw)
    # bandages: her right thigh, her left shin
    if s < 0: first_ = len(V); zt = np.linspace(.815, .655, 14 if LOW else 26); lies = lambda t, a: (t * 11 + .28 * math.sin(a)) % 1; loft([[limb(s, z, a, .0040 + .0032 * (1 - lies((.815 - z) / .16, a)) ** .7) for a in A6] for z in zt], "band", w); tone(first_, [len(A6)] * len(zt), lambda i, u: .66 - .62 * step(.62, .95, lies((.815 - zt[i]) / .16, math.tau * u)) + .14 * step(.3, 0, lies((.815 - zt[i]) / .16, math.tau * u)))
    else: first_ = len(V); zt = np.linspace(.475, .205, 18 if LOW else 34); lies = lambda t, a: (t * 15 + .28 * math.sin(a)) % 1; loft([[limb(s, z, a, .0032 + .0028 * (1 - lies((.475 - z) / .27, a)) ** .7) for a in A6] for z in zt], "band", w); tone(first_, [len(A6)] * len(zt), lambda i, u: .66 - .62 * step(.62, .95, lies((.475 - zt[i]) / .27, math.tau * u)) + .14 * step(.3, 0, lies((.475 - zt[i]) / .27, math.tau * u)))
    WHOLE = True                                           # dark marks: a torn patch on the outer side of her right thigh, a ring of jagged marks round each ankle
    if s < 0:
        for z0, a0, z1, a1 in ((.785, 2.55, .735, 2.35), (.775, 2.45, .790, 2.05), (.765, 2.40, .705, 2.55), (.745, 2.40, .750, 2.00), (.730, 2.45, .700, 2.10), (.790, 2.50, .810, 2.30)):
            tube([limb(s, z0 + (z1 - z0) * t + .008 * math.sin(t * 9), a0 + (a1 - a0) * t, .0010) for t in np.linspace(0, 1, 6)], lambda t: .0036 * (1 - .5 * t), "tattoo", w, sides=4)
    for q in range(7):
        a0 = -1.6 + q * .5; pts = [limb(s, .090 + .010 * ((q + i) % 2) * (1 if i else 0), a0 + .22 * i, .0012) for i in range(4)]; tube(pts, lambda t: .0032, "tattoo", w, sides=4)
    tube([limb(s, .082 - .006 * abs(math.sin(a * 2)), a, .0012) for a in np.linspace(-2.6, 2.6, 22)], .0030, "tattoo", w, sides=4)
    WHOLE = False

# ---------------------------------------------------------------- the two panels of the dress, front and back: navy, a silver edge, the mark of the sheet in silver; the back one is torn at the hem
tie_front, tie_back = hang("Apron", np.linspace(0, 1, PCH), PROWS), hang("Train", np.linspace(0, 1, PCH), PROWS)
def panel_tie(hangs):
    def f(u, v, p):
        own = step(.0, .16, v); top_ = pelvis((p.x, p.y, max(.93, p.z))); out = {n: x_ * (1 - own) for n, x_ in top_.items()}
        for n, x_ in hangs(u, v).items(): out[n] = out.get(n, 0) + x_ * own
        return best4(out)
    return f
front_tie, back_tie = panel_tie(tie_front), panel_tie(tie_back)
def jag(u): return max(0, .62 * math.sin(23 * u + .4) + .38 * math.sin(41 * u + 1.3) + .10)
def back_torn(u, v, off=0): p = back_panel(u, v, off); hem = PANEL_HEM + .085 * jag(u); p.z = PANEL_TOP + (hem - PANEL_TOP) * v; return p
def panel_light(u, v): return .58 + .08 * math.sin(math.tau * (u * 2.6 + .1)) * v - .22 * step(.0, .06, .06 - v) - .06 * step(.82, 1, v)
cloth(lambda u, v: front_panel(u, v), np.linspace(0, 1, 9 if LOW else 16), 7 if LOW else 11, .004, front_tie, "navy", "navy", None, .010, "silver", U((.012, 0, .7)), light=panel_light, under=lambda u, v: .34)
cloth(lambda u, v: back_torn(u, v), np.linspace(0, 1, 9 if LOW else 16), 7 if LOW else 11, .004, back_tie, "navy", "navy", None, .007, "silver", U((0, 0, .7)), light=panel_light, under=lambda u, v: .30)
fw = on_sheet(lambda u, v: front_panel(u, v), front_tie)
def on_front(x, v, off=.0045): h = float(np.interp(v, [0, .2, .6, 1], [.086, .092, .100, .106])); return front_panel(.5 + x / (2 * h), v, off)
WHOLE = True
# the sign in silver at the top of the panel: a skull of curls with thorn-like horns and stems, then a lower mark of three pointed leaves; (x, v) in the panel
def stroke_(pts, r=.0030, closed=False): q = eased([(x, v, 0) for x, v in pts], 5 if LOW else 9); tube([on_front(x, v) for x, v, _ in q], r, "silver", fw, sides=4, closed=closed)
for sg in (1, -1):
    stroke_([(sg * .006, .250), (sg * .020, .214), (sg * .040, .200), (sg * .052, .224), (sg * .058, .262)], .0034)          # the great horns
    stroke_([(sg * .008, .305), (sg * .012, .270), (sg * .016, .240)], .0030)
    stroke_([(sg * .010, .360), (sg * .036, .340), (sg * .056, .352), (sg * .060, .384)], .0030)                              # the jaws
    stroke_([(sg * .006, .420), (sg * .030, .404), (sg * .050, .424)], .0030)
    ball(on_front(sg * .022, .312, .0048), (.0085, .0040, .0115), "silver", fw, n=8, m=5)          # the eyes of the skull
stroke_([(0, .230), (0, .300)], .0030); stroke_([(0, .350), (0, .392)], .0034); ball(on_front(0, .360, .0048), (.0070, .0040, .0100), "silver", fw, n=8, m=5)
for x0, v0, dx, dv in ((0, .735, 0, .12), (-.030, .770, -.026, .075), (.030, .770, .026, .075)):
    stroke_([(x0, v0), (x0 + dx * .6, v0 + dv * .45), (x0 + dx * .4, v0 + dv)], .0032)
stroke_([(0, .700), (.014, .735), (0, .770), (-.014, .735), (0, .700)], .0030, True)
WHOLE = False

# ---------------------------------------------------------------- the chain round her hips, slanting down to her left, and the end that hangs from it
belt = lambda a: 1.015 - .040 * math.sin(a); COUNT = 24 if LOW else 30; waist_ = there(lambda p: trunk((p[0], p[1], max(.93, p[2]))), "trunk")
for i in range(COUNT):
    a = math.pi - math.tau * i / COUNT; c = around(belt(a), a, .014); d_ = around(belt(a - .05), a - .05, .014) - around(belt(a + .05), a + .05, .014); out = U((math.sin(a), -math.cos(a), 0)); WHOLE = True
    link(c, d_, out.cross(d_) + out * (1.1 if i % 2 else -.25) * d_.length, .0225 if LOW else .0200, .0115, .0040, "iron", waist_); WHOLE = False
ch = follow("Charm", CHARM); WHOLE = True
for i, t in enumerate(np.linspace(.0, .94, 5)): link(CHARM[0].lerp(CHARM[2], t) + U((0, 0, -.006)), CHARM[2] - CHARM[0], (0, 1, 0) if i % 2 else (1, 0, 0), .0240, .0120, .0042, "iron", ch)
WHOLE = False

# ---------------------------------------------------------------- dragon tail: black, thin, the end turns into a fin of ice shaped like an arrow head
line_ = [U(p) for p in eased(DRAKE, 26 if LOW else 46)]; dr = follow("Drake", DRAKE); M = len(line_); DN = 8 if LOW else 12
thick_ = lambda t: .0240 * min(1, .70 + 2.2 * t) * (1 - t) ** .55 * (1 - .06 * math.sin(math.pi * t)) + .0040 * (1 - t)
def spine(t):
    x = min(M - 1.001, max(0, t * (M - 1))); i = int(x); p = line_[i].lerp(line_[i + 1], x - i); d_ = (line_[min(M - 1, i + 2)] - line_[max(0, i - 1)]).normalized(); out = U((.05, .9, .75)); out = (out - d_ * out.dot(d_)).normalized(); return p, d_, out, d_.cross(out)
def drake(t, g, off=0): p, d_, out, side = spine(t); r = thick_(t); return p + out * math.cos(g) * (r + off) + side * math.sin(g) * (r + off)
first = len(V); TT_ = np.linspace(0, .90, M); loft([[drake(t, g) for g in np.linspace(0, math.tau, DN, False)] for t in TT_], "horn", dr)
tone(first, [DN] * M, lambda i, u: .42 + .26 * math.cos(math.tau * u) * (1 - .4 * TT_[i]))
WHOLE = True; pe, de, oe, se = spine(.90); tip_ = line_[-1] + de * .050
crystal(pe - de * .010, tip_, .0140, "ice", dr, 4, .40, .4)
for sg in (1, -1): crystal(pe + de * .022, pe + de * .004 + se * sg * .052 + oe * .006, .0100, "ice", dr, 4, .35, .2)          # the two barbs of the arrow
WHOLE = False

# ---------------------------------------------------------------- hair: the black bob on the head; its locks, the long white locks before her shoulders, the long white hair behind her
def edge_(az): return deg(float(np.interp(abs(D(az)), [0, 25, 45, 70, 95, 120, 180], [54, 48, 34, 16, 4, -30, -50])))
N = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, N, False); first = len(V); ups = np.linspace(0, 1, 9 if LOW else 13)
loft([[skull(az, edge_(az), -.016) for az in A]] + [[skull(az, edge_(az) + (deg(86) - edge_(az)) * t) for az in A] for t in ups], "hair", HEADW, "HAIR"); tone(first, [N] * (len(ups) + 1), lambda i, u: .42 - .10 * (i < 2)); TONE.update({first + N * (len(ups) + 1) + i: .45 for i in range(2)})
def laid(places, wide, lift, side, to, colour="hair"):
    """A broad strand from the crown over the side of the head and back to the nape; neighbours lie at two heights. side: which edge lies in the shade."""
    n = 14 if LOW else 24; way = [(skull(deg(a), deg(e)) - MID).normalized() for a, e in places]; q = [U(p).normalized() for p in eased([tuple(p) for p in way], 13)]; pts = [skull(math.atan2(p.x, -p.y), math.asin(max(-1, min(1, p.z))), -.006 + (.006 + lift) * step(0, .20, i / 12)) for i, p in enumerate(q)]
    pts += [pts[-1].lerp(to, .55) + U((0, .010, 0)), to + U((0, .004, .004))]; first = len(V); lock(pts, wide, colour, .24, HEADW, shape=lambda u: (.45 + .55 * step(0, .30, u)) * (1 - .62 * step(.62, 1, u)), n=n)
    shade(first, n, 8, lambda u, g: max(0, .52 + .40 * math.exp(-((u - .32) / .09) ** 2) * (math.sin(g) > .5) + .06 * math.sin(3 * g + 9 * u) - .95 * max(0, side * math.cos(g) + .30) ** .85 - .24 * step(.62, 1, u) - .30 * max(0, 1 - u / .12)))
for s in (1, -1):
    for i, (e0, a1, e1, a2, e2, a3, e3, wide) in enumerate(((66, 58, 54, 86, 30, 116, -4, .034), (74, 78, 56, 104, 28, 132, -14, .036), (82, 104, 58, 124, 26, 146, -22, .037), (87, 134, 60, 146, 26, 160, -28, .036))): laid(((s * 8, e0), (s * a1, e1), (s * a2, e2), (s * a3, e3)), wide, .013 if i % 2 else .008, s, KNOTS[s])
    laid(((180, 84), (s * 164, 58), (s * 166, 22), (s * 170, -24)), .034, .013, s, KNOTS[s])
laid(((180, 78), (180, 50), (180, 14), (180, -34)), .034, .008, 1, U((0, .110, 1.405)), "deep")
for s in (1, -1):          # narrow locks that lie on the broad ones, so that the top of the head is no smooth cap from the camera above
    for a0, a1, e1, a2, e2, a3, e3, lift, colour in ((40, 66, 60, 92, 36, 112, 6, .0185, "hair"), (88, 92, 62, 112, 34, 130, 0, .0195, "deep"), (126, 118, 62, 134, 34, 146, -4, .0190, "hair"), (160, 148, 62, 154, 30, 160, -8, .0195, "deep")): laid(((s * a0, 80), (s * a1, e1), (s * a2, e2), (s * a3, e3)), .015, lift, s, KNOTS[s], colour)
ends = {n: along(n, [tuple(p) for p in q]) for n, q in LOCKS.items() if "front" in n or "long" in n}
def carried(az): return ends[f"Hair_lock_front{min(range(len(FRINGE)), key=lambda i: abs(FRINGE[i] - az))}"]
# The fringe as on the sheet: black bangs with two white locks at the parting; the outer locks reach past the eyes. The middle ones stay narrow and close to the skin, so that the camera of the fight still sees both eyes.
STRANDS = [(((0, 1.706), (-5, 1.690), (-6, 1.660), (-1, 1.605), (11, 1.5380)), .034, .0145, 0, -1, "white"), (((-2, 1.706), (-9, 1.691), (-13, 1.662), (-11, 1.606), (-1, 1.5430)), .024, .0085, .05, -1, "white"),
           (((-2, 1.706), (-12, 1.692), (-22, 1.664), (-29, 1.624), (-31, 1.5720)), .019, .0095, .05, 1, "hair"), (((-1, 1.706), (-16, 1.692), (-31, 1.660), (-39, 1.614), (-40, 1.5640)), .025, .0140, 0, 1, "hair"), (((-1, 1.706), (-22, 1.693), (-40, 1.656), (-49, 1.606), (-49, 1.5500)), .025, .0075, .05, 1, "hair"),
           (((-1, 1.706), (-27, 1.694), (-50, 1.650), (-57, 1.588), (-47, 1.5200)), .028, .0150, 0, 1, "hair"), (((-2, 1.704), (-34, 1.692), (-62, 1.648), (-72, 1.578), (-68, 1.5020)), .026, .0080, .05, 1, "hair"),
           (((1, 1.706), (12, 1.692), (22, 1.662), (29, 1.618), (31, 1.5690)), .025, .0135, 0, -1, "hair"), (((1, 1.706), (18, 1.692), (33, 1.658), (41, 1.610), (43, 1.5560)), .023, .0070, .05, -1, "hair"), (((1, 1.706), (24, 1.694), (45, 1.652), (55, 1.592), (53, 1.5240)), .028, .0150, 0, -1, "hair"), (((2, 1.704), (34, 1.692), (62, 1.648), (74, 1.575), (72, 1.5000)), .026, .0080, .05, -1, "hair")]
STRANDS += [(((2, 1.706), (9, 1.690), (15, 1.660), (19, 1.622), (19, 1.5760)), .022, .0115, .02, -1, "hair"), (((-1, 1.706), (-10, 1.690), (-17, 1.660), (-20, 1.622), (-17, 1.5800)), .022, .0115, .02, 1, "hair")]
# every lock is two that overlap: they part on the way down and meet again behind one point, so that the edge of the fringe stays calm
for k_, (way, wide, lift, dark, side, colour) in enumerate(STRANDS):
    for d_, w_, up_, l_, dk in ((0, .96, 0, 1, 0) if k_ == 0 else (-side * 2.4, .80, 0, 1, 0), (side * 4.0, .74, (.008, .012, .006)[k_ % 3], .55, .06)): q = [(a + d_ * (0, .4, .8, 1, .25)[i], z + up_ * (i / 4) ** 2) for i, (a, z) in enumerate(way)]; sweep(q, wide * w_, carried(way[-1][0]), lift * .8 * l_, end=.0010, dark=dark + dk, side=side, colour=colour)
# darker locks below fill the forehead down to the brows
for way, wide, lift, colour, side in ((((-4, 1.690), (-18, 1.665), (-30, 1.635), (-37, 1.606), (-39, 1.578)), .023, .0035, "deep", 1), (((3, 1.690), (14, 1.665), (25, 1.635), (30, 1.606), (31, 1.580)), .021, .0035, "deep", -1), (((-1, 1.690), (-3, 1.665), (-3, 1.640), (-1, 1.612), (3, 1.575)), .026, .0030, "deep", 1), (((8, 1.690), (26, 1.665), (36, 1.635), (37, 1.606), (36, 1.576)), .022, .0035, "deep", -1), (((-8, 1.690), (-28, 1.665), (-42, 1.635), (-44, 1.606), (-43, 1.570)), .022, .0035, "deep", 1)): sweep([(a, z + (0, 0, .002, .006, .014)[i]) for i, (a, z) in enumerate(way)], wide, carried(way[-1][0]), lift, end=.0008, dark=.04, side=side, colour=colour)
lng = lambda u: min(1, .10 + 2.6 * u) * (1 - max(0, (u - .52) / .48) ** 1.5)
wave = lambda u: min(1, .16 + 2.4 * u) * (1 - .96 * max(0, (u - .70) / .30) ** 1.9)          # the bob: broad down to the jaw, then one soft point
def ombre(call, rows, sides=8, at=.58, colour="tip"):
    """Paints the lower part of a hair shape pale blue: rows of the loft from `at` down."""
    k = len(C); call()
    if len(C) > k:
        for a in range(int(at * (rows - 1)), rows - 1):
            for i in range(sides): C[k + a * sides + i] = colour
for s, k in ((1, "L"), (-1, "R")):
    w = ends[f"Hair_lock_long{k}"]; n = 12 if LOW else 22; lock(SIDE[k], .0265, "hair", .40, w, shape=wave, n=n)          # before the ear down to the jaw
    lock([skull(s * deg(70), deg(42), -.008), skull(s * deg(82), deg(16), .011), U((s * .141, -.014, 1.545)), U((s * .146, -.028, 1.485)), U((s * .118, -.048, 1.424))], .031, "deep", .32, w, shape=wave, n=n)
    r_ = [skull(s * deg(44), deg(52), -.002), skull(s * deg(56), deg(24), .013), U((s * .1010, -.074, 1.548)), U((s * .0870, -.090, 1.518)), U((s * .0620, -.100, 1.496))]; first = len(V); lock(r_, .0215, "hair", .30, w, shape=lng, n=n); shade(first, n, 8, lambda u, g: max(0, .58 + .30 * math.exp(-((u - .34) / .09) ** 2) * (math.sin(g) > .3) - .60 * max(0, s * math.cos(g) + .25) ** .8))
    for j in range(4):                                     # the back of the bob: layered short locks round the nape, each on a chain of its own
        name = f"Hair_lock_nape{k}{j}"; pts = LOCKS[name]; lk = follow(name, pts); lock(pts, .034 - .002 * (j % 2), "hair" if j % 2 == 0 else "deep", .40, lk, U((0, .03, 1.5)), wave, 10 if LOW else 14)
    # the long white lock before her shoulder: a full strand that divides into three points, pale blue at its end
    ht = follow(f"Hair_tail_{k}", LONG[s]); L_ = LONG[s]; m_ = 20 if LOW else 34; body_ = lambda u: min(1, .38 + 1.25 * u) * (1 - max(0, (u - .62) / .38) ** 1.5); mid_ = U((0, .03, 1.1))
    ombre(lambda: lock(L_, .040, "white", .52, ht, mid_, body_, m_), m_)
    ombre(lambda: lock([p + U((s * .012, -.008, .004 * i)) for i, p in enumerate(L_[:-1])] + [L_[-2] + U((s * .040, -.014, -.030))], .028, "white", .50, ht, mid_, body_, m_), m_)
    ombre(lambda: lock([p + U((-s * .014 * min(1, i / 2), .010, 0)) for i, p in enumerate(L_[:-2])] + [L_[-3] + U((-s * .018, .014, -.080)), L_[-3] + U((-s * .044, .012, -.120))], .026, "white", .50, ht, mid_, body_, m_), m_)

# the long hair behind her: one curtain on nine chains, white from the crown, pale blue at the points
def mane_tie(u, v, p):
    c = min(MCH - 2, max(0, int(u * (MCH - 1)))); x = u * (MCH - 1) - c; own = step(.0, .10, v); r = min(MROWS - 1, max(0, v * MROWS - .12)); i = min(MROWS - 2, int(r)); y = r - i; w = {"J_Bip_C_Head": 1 - own}
    for a, pa in ((c, 1 - x), (c + 1, x)):
        for rr, q in ((i, 1 - y), (i + 1, y)): n_ = f"Hair_mane{a}_{rr}"; w[n_] = w.get(n_, 0) + pa * q * own
    return best4(w)
def mane_light(u, v): return .62 + .20 * math.sin(math.tau * u * 17 + v * 2.6) * step(.04, .3, v) + .07 * math.sin(math.tau * u * 41) * v - .26 * step(.0, .18, .18 - v) + .10 * step(.6, 1, v)
k0 = len(K); cloth(lambda u, v: mane_pt(u, v, .0), np.linspace(0, 1, 12 if LOW else 22), 19 if LOW else 40, .005, mane_tie, lambda u, v: "white" if v < .62 else "tip", "white", None, .004, "tip", U((0, .03, .95)), light=mane_light, under=lambda u, v: .30)
for i in range(k0, len(K)): K[i] = "HAIR"

# ---------------------------------------------------------------- horns on a dark band, pointed ears
WHOLE = True
tube([skull(deg(90), deg(el), .022) for el in np.linspace(8, 90, 9)] + [skull(-deg(90), deg(el), .022) for el in np.linspace(80, 8, 9)], .0038, "horn", HEADW, sides=4)
WHOLE = False
for s in (1, -1):
    b = skull(s * deg(88), deg(34), -.012); H = [b, b + U((s * .020, .004, .012)), b + U((s * .036, .008, .038)), b + U((s * .040, .012, .070)), b + U((s * .036, .012, .096)), b + U((s * .030, .008, .116))]; q = [U(p) for p in eased(H, 14 if LOW else 26)]; fr = frames(q); rings = []; first = len(V); hn = 8 if LOW else 12
    for i, (p, a, d_) in enumerate(fr): t = i / (len(fr) - 1); r = .0310 * (1 - t) ** .74 * (1 + .060 * math.sin(t * 22) * (1 - t)) + .0006; rings.append([p + a * math.cos(g) * r + d_ * math.sin(g) * r for g in np.linspace(0, math.tau, hn, False)])
    loft(rings, "horn", HEADW); tone(first, [hn] * len(fr), lambda i, u: .40 + .24 * math.cos(math.tau * u + 1) + .22 * math.sin(i / (len(fr) - 1) * 26) * (1 - i / len(fr)) + .30 * (i / len(fr)) ** 3)
    WHOLE = True; crystal(H[0] + U((s * .004, 0, -.002)), H[0] + U((s * .018, .004, .020)), .0075, "ice", HEADW, 5, .4); WHOLE = False          # a small ice crystal at the foot of the horn
    root_ = U((s * .104, .020, 1.540)); tip = U((s * .174, .050, 1.566)); g = []; first = len(V)
    for t in np.linspace(0, 1, 7 if LOW else 12):
        h = (.034 * (1 - t) ** .85 * (1 + .55 * math.sin(math.pi * min(1, t * 1.5)) * (1 - t)) + .0004); c = root_.lerp(tip, t) + U((0, .004 * math.sin(math.pi * t), .006 * math.sin(math.pi * t))); g.append([c + U((0, .010 * (1 - t), h)), c + U((s * .002, .012 * (1 - t), 0)), c + U((0, 0, -h * .92)), c + U((0, .012 * (1 - t) + .0005, -h * .5)), c + U((0, .020 * (1 - t) + .0005, 0)), c + U((0, .016 * (1 - t) + .0005, h * .6))])
    loft(g, "skin", HEADW, "SKIN"); inner = [[g[i][0].lerp(g[i][2], q) + U((s * .0004, -.0042 - .001 * (1 - q), 0)) for q in (.24, .5, .74)] for i in range(1, len(g) - 2)]
    if not LOW: k0 = len(V); slab(inner, .0012, "skin", HEADW, "SKIN"); TONE.update({i: .10 for i in range(k0, len(V))})

# ---------------------------------------------------------------- the two ice axes. (u, w): points of the enlarged sheet along the shaft towards its point, and out towards the edge, from the middle of the head
OUTER = [(133, 48), (112, 74), (76, 102), (32, 117), (0, 119), (-34, 116), (-76, 101), (-112, 78), (-142, 52)]
INNER = [(133, 46), (110, 52), (88, 44), (66, 56), (46, 36), (-46, 36), (-68, 56), (-88, 44), (-112, 52), (-142, 46)]
def axe(s):
    k = "L" if s > 0 else "R"; w = fixed({f"Axe_{k}": 1}); at = lambda u, w_, x=0: GRIP[s] + U((s * x, -(u + FIST) * PX, -w_ * PX))          # x in metres to her outside
    # the blade: dark steel, a silver bevel along the edge, thick where it leaves the head; a tan plate on both faces
    n = 13 if LOW else 25; T_ = np.linspace(0, 1, n); path = lambda P_: np.stack([np.interp(T_ * (len(P_) - 1), range(len(P_)), [q[j] for q in P_]) for j in (0, 1)], 1); O_, I_ = path(OUTER), path(INNER)
    for X_ in (O_,): X_[1:-1] = (X_[:-2] + 2 * X_[1:-1] + X_[2:]) / 4
    rings = []
    for (uo, wo), (ui, wi), t in zip(O_, I_, T_):
        full_ = math.sin(math.pi * min(1, max(0, t))) ** .55; rx = .30 + .10 * full_; mu, mw = uo + (ui - uo) * rx, wo + (wi - wo) * rx; th = .0095 * full_ + .0006; ti = .0125 * math.exp(-((t - .5) / .20) ** 2) + .0030 * full_ + .0005
        rings.append([at(uo, wo), at(mu, mw, th), at(ui, wi, ti), at(ui, wi, -ti), at(mu, mw, -th)])
    k0, first = len(C), len(V); loft(rings, "blade", w)
    for a in range(n - 1):
        for i in (0, 4): C[k0 + a * 5 + i] = "silver"
    for i in range(k0, len(C)): S[i] = False
    tone(first, [5] * n, lambda i, u: (.95, .62, .34, .34, .62)[round(u * 5)] + .14 * math.sin(i * 1.7))
    for x in (1, -1):                                    # the tan plate: a broad cut shape on each face of the blade, notched at the ends
        g = [[at(u, wq, x * (.0128 - .0010 * abs(wq - 62) / 30)) for wq in np.linspace(34, 96 - 14 * abs(u) / 62, 5)] for u in (66, 40, 14, -14, -40, -66)]; slab(g, .0012, "gold", w)
        g = [[at(u, wq, x * .0120) for wq in np.linspace(34 + 6 * abs(u) / 40, 66, 3)] for u in (-46, -30, -14, 0, 14, 30, 46)]; slab(g, .0010, "iron", w)
    def block(rows, colour, sides=4, turn_=0):
        """Rings across the shaft: (u, half towards the edge, half sideways)."""
        loft([[at(u, a_ * math.cos(g), b_ * PX * math.sin(g)) for g in turn_ + np.linspace(0, math.tau, sides, False)] for u, a_, b_ in rows], colour, w)
    block(((30, 22, 9), (16, 30, 11), (0, 32, 12), (-16, 30, 11), (-30, 22, 9)), "blade", 8, math.pi / 8)          # the dark core of the head
    for x in (1, -1):                                    # the round glowing hub on both faces, in a silver frame
        ball(at(0, 0, x * .0400), (.0085, .0170, .0170), "ice", w, n=10, m=7); spark(at(0, 0, x * .0462), (s * x, 0, 0), .0160, .004, "frost", w, 8)
        tube([at(24 * math.cos(a), 24 * math.sin(a), x * .0385) for a in np.linspace(0, math.tau, 14 if LOW else 20, False)], .0036, "silver", w, sides=4, closed=True)
    # the wedge of ice on the other side of the hub, a cut crystal
    for x in (1, -1):
        add([at(u_, w_, x * .0135) for u_, w_ in ((31, -20), (22, -62), (0, -96), (-24, -62), (-35, -20))] + [at(0, -58, x * .0320), at(0, -58, x * .0040)], [(i, (i + 1) % 5, 5) for i in range(5)] + [((i + 1) % 5, i, 6) for i in range(5)], "ice", w, smooth=False)
    crystal(at(20, 0), at(81, 0), 16 * PX, "ice", w, 6, .52)                                   # the bulb and point over the hub
    block(((18, 11, 11), (22, 14, 14), (27, 14, 14), (32, 9, 9)), "silver", 8)
    block(((-22, 9.5, 9.5), (-26, 13, 13), (-32, 12, 12), (-36, 9.5, 9.5)), "silver", 8)
    m = 8 if LOW else 12; block(((-34, 9, 9), (-80, 9, 9), (-120, 9, 9), (-152, 10, 10)), "haft", m)                 # the shaft of ice
    block(((-146, 11, 11), (-150, 15, 15), (-158, 20, 20), (-170, 17, 17), (-188, 13, 13), (-192, 10, 10)), "iron", m)   # the cup of steel under it
    link(at(-205, 0), (0, 1, 0), (0, 0, 1), .0170, .0150, .0046, "iron", w, 12 if LOW else 20)
    # the short chain that hangs from the ring
    n = 8; P_ = CHAIN[s]; name = f"Chain_{k}"; cf = follow(name, P_)
    for i in range(n): t = (i + .5) / n * 6; j = min(5, int(t)); c = P_[j].lerp(P_[j + 1], t - j); link(c, (0, 1, 0), (1, 0, 0) if i % 2 == 0 else (0, 0, 1), .0250, .0140, .0048, "ice", fixed(cf(c)))
WHOLE = True
for s in (1, -1): axe(s)
WHOLE = False
