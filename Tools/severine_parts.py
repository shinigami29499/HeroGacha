"""severine_parts.py: clothes, hair, cap, katana and scabbard of Severine. Run by make_severine.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
After the owner's sheet, but covered: the top is closed down to the belt, over opaque leggings she wears shorts. Heights of the grown body: chin 1.44, collar 1.42, belt .985, shorts down to .745, boots up to .23."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 48 if LOW else 88; ANGLES = np.linspace(0, math.tau, ROUND, False); D = math.degrees; turned = lambda a: (a + math.pi) % math.tau - math.pi
bump = lambda x, mid, w: math.exp(-((x - mid) / w) ** 2)
def onbody(p): return pelvis(p) if p[2] < 1.0 else trunk(p)
onbody.region = "trunk"; hipw = lambda p: pelvis(p); hipw.region = "pelvis"
def shell(top, low, off, colour, weight, rows, light=None, thick=.006):
    """A closed layer round the trunk between two edges that rise and fall."""
    T_ = np.linspace(0, 1, rows); r = [[around(top(a) + (low(a) - top(a)) * t, a, off) for a in ANGLES] for t in T_] + [[around(top(a) + (low(a) - top(a)) * t, a, off - thick) for a in ANGLES] for t in T_[::-1]]
    k, n = len(r), ROUND; first = len(V); add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, weight)
    if light and len(V) > first:
        for i, t in enumerate(T_):
            for j, a in enumerate(ANGLES): z = top(a) + (low(a) - top(a)) * t; TONE[first + i * n + j] = max(0, min(1, light(around(z, a).x, z, a)))
gloss = lambda a, at_=.5, w=.22: .34 + .52 * bump(turned(a), at_, w) + .30 * bump(turned(a), -at_ * 1.5, w)          # leather shines in two upright strokes
def belt(z, wide, off, colour, weight, thick=.005): shell(lambda a: z(a) + wide / 2, lambda a: z(a) - wide / 2, off + thick, colour, weight, 3, lambda x, z_, a: gloss(a), thick + .004)
def strap(points, wide, colour, weight, thick=.0042):
    """A flat band over a surface. points: (place, direction away from the body)."""
    q = [U(p) for p in eased([tuple(p) for p, _ in points], 7 if LOW else 13)]; o = [U(p) for p in eased([tuple(n) for _, n in points], len(q))]; g = []
    for i, p in enumerate(q): d = (q[min(i + 1, len(q) - 1)] - q[max(i - 1, 0)]).normalized(); s_ = d.cross(o[i]).normalized(); g.append([p + s_ * wide * k + o[i].normalized() * (.0012 if k == 0 else 0) for k in (-1, 0, 1)])
    first = len(V); slab(g, thick, colour, weight); m_ = len(q)
    if len(V) > first:
        for i in range(m_):
            for j in range(3): TONE[first + i * 3 + j] = .36 + .44 * bump(i / (m_ - 1), .4, .18) - .10 * abs(j - 1)
on = lambda x, z, off=.008: (front(x, z, off), front(x, z, off + .01) - front(x, z, off))
def buckle(c, out, up, w, h, weight, r=.0030, colour="steel"):
    c, out = U(c), U(out).normalized(); up = U(up); up = (up - out * up.dot(out)).normalized(); a = up.cross(out); tube([c + a * x * w + up * y * h + out * .002 for x, y in ((-1, -1), (-1, 1), (1, 1), (1, -1))], r, colour, weight, sides=4, closed=True); tube([c + a * -w * .1 + up * 0 + out * .003, c + a * w + out * .003], r * .8, colour, weight, sides=4)
def pouch(c, size, turn_, colour, weight):
    """A small bag with a flap and a strap over it."""
    m = turn_; w, d, h = size; ring_ = lambda k, z, y=0: [U(c) + m @ U((math.copysign(abs(math.cos(a)) ** .45, math.cos(a)) * w / 2 * k, math.copysign(abs(math.sin(a)) ** .45, math.sin(a)) * d / 2 * k + y, z)) for a in np.linspace(0, math.tau, 12 if LOW else 20, False)]; n = 12 if LOW else 20
    first = len(V); loft([ring_(.82, -h / 2), ring_(1, -h * .42), ring_(1, h * .30), ring_(.96, h * .42)], colour, weight); tone(first, [n] * 4, lambda i, u: (.18, .40, .52, .6)[i] + .2 * bump(u, .80, .08))
    first = len(V); loft([ring_(1.10, h * .12, -.001), ring_(1.12, h * .16, -.001), ring_(1.10, h * .42), ring_(.90, h * .52)], colour, weight); tone(first, [n] * 4, lambda i, u: (.22, .50, .70, .80)[i])
    box(U(c) + m @ U((0, -d * .58, -h * .02)), (w * .24, .006, h * .72), "leather", weight, m); box(U(c) + m @ U((0, -d * .62, h * .02)), (w * .34, .006, h * .13), "steel", weight, m)
facing = lambda a: Matrix.Rotation(a, 3, "Z")            # turns what looks to -Y so that it looks out at the angle a of around()

# ---------------------------------------------------------------- trunk: skin, over it the top, closed from the collar down into the shorts; the shoulders are bare
loft([[around(z, a, -.003) for a in ANGLES] for z in (np.linspace(1.0, 1.385, 16) if LOW else np.linspace(1.0, 1.385, 32))], "skin", trunk, "SKIN")
TOPA = lambda a: float(np.interp(abs(D(turned(a))), [0, 26, 40, 52, 66, 90, 116, 134, 150, 180], [1.386, 1.386, 1.362, 1.322, 1.286, 1.268, 1.284, 1.326, 1.366, 1.386])); HEMT = lambda a: 1.004
def cloth_light(x, z, a): f = max(0, math.cos(a)); return .46 + .30 * bump(z, 1.232, .024) * f * bump(abs(x), .055, .040) - .24 * bump(z, 1.158, .022) * f + .12 * math.sin(16 * x + 60 * z) * bump(z, 1.145, .03) - .14 * step(.8, 1.7, abs(turned(a)))
shell(TOPA, HEMT, .0045, "cloth", onbody, 14 if LOW else 30, cloth_light)
tube([around(TOPA(a), a, .005) for a in ANGLES], .0032, "leather", onbody, sides=5, closed=True); belt(lambda a: 1.108 + .006 * math.cos(a), .022, .005, "leather", onbody)
buckle(front(.060, 1.112, .0110), front(.060, 1.112, .02) - front(.060, 1.112, .01), (0, 0, 1), .014, .014, onbody, .0030)
if not LOW:
    for s in (1, -1): tube([front(s * x, z, .0052) for x, z in ((.052, 1.36), (.066, 1.30), (.074, 1.23), (.068, 1.17), (.062, 1.125))], .0011, "leather", trunk, sides=4)          # seams
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
A = np.linspace(0, math.tau, 24 if LOW else 40, False)
bands([[around(1.381, a, .0052) for a in A], [around(1.381, a, .0052).lerp(neck(1.396, .0560, a), .60) for a in A]] + [[neck(z, r, a) for a in A] for z, r in ((1.396, .0555), (1.399, .0585), (1.421, .0580), (1.424, .0555), (1.424, .0500), (1.38, .050))], ["cloth", "cloth", "leather", "leather", "leather", "leather", "leather"], trunk)
for a in (-1.0, -.5, .5, 1.0): ball(neck(1.410, .0595, a), (.0034, .0034, .0034), "steel", trunk, n=6, m=4)
WHOLE = True; c = neck(1.409, .0600, 0); link(c, (1, 0, 0), (0, 0, 1), .0125, .0120, .0030, "steel", trunk)
# crossed straps over the chest, a ring where they meet, from there round the shoulders to a band on each arm
hub = front(0, 1.329, .011); out = (front(0, 1.329, .03) - front(0, 1.329, .01)).normalized(); ball(hub, (.0125, .0070, .0125), "steel", trunk, n=12, m=6); link(hub + out * .003, (1, 0, 0), U((1, 0, 0)).cross(out), .0130, .0128, .0030, "iron", trunk, 12); WHOLE = False
for s in (1, -1):
    strap([on(s * .044, 1.360), on(s * .022, 1.345), on(0, 1.329, .008 if s > 0 else .0095), on(-s * .034, 1.312), on(-s * .066, 1.294), on(-s * .092, 1.276)], .0080, "leather", trunk)          # from the yoke across the middle to the other side of the top
    strap([on(s * .064, 1.352), on(s * .080, 1.322), on(s * .092, 1.296), on(s * .100, 1.274)], .0100, "leather", trunk)
    WHOLE = True; p, o = on(s * .083, 1.316, .012); buckle(p, o, (-s * .3, 0, 1), .013, .012, trunk, .0034); WHOLE = False

# ---------------------------------------------------------------- arms: left bare with a glove, right in a puffed sleeve that begins under the shoulder
def arm_ring(s, x, off=0, n=20 if LOW else 28):
    y0, z0 = .022, float(np.interp(x, [.06, .085, .105, .125, .155], [1.312, 1.318, 1.322, 1.326, 1.329])); hill = lambda mid, wide: math.exp(-((x - mid) / wide) ** 2)
    ry = float(np.interp(x, [.06, .085, .105, .125, .155, .185, .21, .26, .31, .35, .39, .43, .47], [.038, .0395, .0400, .0390, .0355, .0335, .0350, .0335, .0305, .0295, .0320, .0320, .0300])); rz = ry - float(np.interp(x, [.06, .105, .155, .3], [.004, .002, .001, .001]))
    t = step(.40, .47, x); yw, zw, rw, qw = (float(np.interp(x, WRISTX, WRIST[:, k])) for k in range(4)); y0, z0, ry, rz = y0 + (yw - y0) * t, z0 + (zw - z0) * t, ry + (rw + .0006 - .0024 * step(.515, .556, x) - ry) * t, rz + (qw + .0006 - .0024 * step(.515, .556, x) - rz) * t; o = []
    for a in np.linspace(0, math.tau, n, False):
        b, u = math.cos(a), math.sin(a); r = (off(a) if callable(off) else off) + .0045 * hill(.128, .033) * (.55 + .45 * max(0, u)) + .0070 * hill(.272, .040) * max(0, -b) ** 1.3 + .0070 * hill(.252, .046) * max(0, b * .8 - u * .35) - .0022 * hill(.188, .014) * (1 - .4 * max(0, -u)); o.append(U((s * x, y0 + (ry + r) * b, z0 + (rz + r) * u)))
    return o
AX = (.060, .092, .118, .144, .170, .196, .224, .256, .288, .320, .352, .385, .42, .46, .50, .530) if LOW else (*np.linspace(.060, .24, 16), *np.linspace(.255, .530, 20)); AN = 20 if LOW else 28
def ring_band(s, x0, x1, off, colour, w, light=.4):
    """A leather band round the arm."""
    first = len(V); loft([arm_ring(s, x0, .0006), arm_ring(s, x0, off), arm_ring(s, x1, off), arm_ring(s, x1, .0006)], colour, w); tone(first, [AN] * 4, lambda i, u: light + .40 * bump(u, .30, .07) - .10 * (i in (0, 3)))
for s in (1, -1):
    w = arm(s); loft([arm_ring(s, x) for x in AX], "skin", w, "SKIN"); ring_band(s, .150, .174, .0068, "leather", w)
    first = len(V); xs = np.linspace(.482, .566, 6 if LOW else 10); loft([arm_ring(s, xs[0], .0004)] + [arm_ring(s, x, .0026) for x in xs], "leather", w); tone(first, [AN] * (len(xs) + 1), lambda i, u: .38 + .34 * bump(u, .30, .08))
    ring_band(s, .498, .526, .0085, "leather", w, .46); WHOLE = True; r_ = arm_ring(s, .512, .0100, 24); buckle(r_[5], (0, .25, 1), (s, 0, 0), .010, .010, w); WHOLE = False
    strap([(arm_ring(s, .155, .008, 24)[14], (0, -1, 0)), (front(s * .112, 1.300, .010), (s * .3, -1, .1)), (front(s * .100, 1.286, .010), (s * .2, -1, 0))], .0085, "leather", trunk)
s = -1; w = arm(s); SX = [.176, .180, .200, .235, .275, .315, .350, .385, .415, .440, .458, .470, .478] if LOW else [.176, .179, *np.linspace(.19, .47, 24), .476, .480]
puff = lambda x: float(np.interp(x, [.176, .18, .20, .27, .35, .41, .445, .465, .480], [.001, .010, .021, .027, .036, .043, .036, .020, .004]))
fold = lambda x, a: puff(x) * (1 + .20 * math.cos(5 * a + 14 * x) * step(.18, .26, x) + .16 * math.cos(9 * a - 9 * x) * step(.34, .45, x) + .55 * max(0, -math.sin(a)) ** 1.5)
first = len(V); loft([arm_ring(s, x, lambda a, x=x: fold(x, a), 24 if LOW else 40) for x in SX], "cloth", w); m_ = 24 if LOW else 40
tone(first, [m_] * len(SX), lambda i, u: .44 + .26 * math.cos(5 * math.tau * u + 14 * SX[i]) + .16 * math.cos(9 * math.tau * u - 9 * SX[i]) * step(.34, .45, SX[i]) - .20 * bump(SX[i], .47, .02) - .12 * max(0, -math.sin(math.tau * u)))
ring_band(s, .470, .488, .0105, "leather", w, .5); WHOLE = True
for x in (.534, .546, .558):
    q = arm_ring(s, x, .0050, 24); tube([q[4], q[6] + U((s * .004, 0, .001)), q[8]], .0029, "tan", w, sides=4)          # tan lacing on the back of the wrist
WHOLE = False

# ---------------------------------------------------------------- waist: two crossing belts over the top, the broad belt with its hooks, close short shorts
ZS = np.linspace(1.040, .830, 12 if LOW else 24); first = len(V); crease = lambda x, z: math.sin(38 * z + 26 * abs(x)) * bump(z, .865, .045)
loft([[around(z, a, .0010 + .0016 * crease(around(z, a).x, z)) for a in ANGLES] for z in ZS], "cloth", pelvis); tone(first, [ROUND] * len(ZS), lambda i, u: .40 + .20 * crease(around(ZS[i], math.tau * u).x, ZS[i]) + .18 * bump(abs(math.sin(math.tau * u)), .75, .18))
belt(lambda a: 1.062 - .013 * math.sin(a), .017, .006, "leather", onbody); belt(lambda a: 1.056 + .015 * math.sin(a), .017, .009, "leather", onbody); belt(lambda a: .985 + .003 * math.cos(a), .028, .010, "leather", hipw); strap([on(-.046, 1.050, .010), on(-.047, 1.020, .008), on(-.048, .990, .018)], .0110, "leather", onbody)
WHOLE = True
for x, z, w_, h_, f in ((-.012, 1.060, .017, .012, onbody), (-.004, .987, .010, .016, hipw), (.022, .987, .008, .016, hipw), (-.048, .987, .014, .017, hipw)): buckle(front(x, z, .0125 if f is onbody else .0165), front(x, z, .03) - front(x, z, .01), (0, 0, 1), w_, h_, f, .0032)
for x, low_ in ((-.060, .880), (.062, .888)):            # hooks with a tan drop, two in front and two behind
    z1 = .968; link(front(x, z1, .020), (0, 0, 1), (1, 0, 0), .0120, .0070, .0030, "steel", hipw); link(front(x, z1 - .022, .020), (0, 0, 1), (0, 1, 0), .0120, .0070, .0030, "steel", hipw); tube([front(x, z1 - .034, .020), front(x, z1 - .044, .020), front(x, low_, .012)], .0052, "tan", hipw, sides=6)
for a in (deg(146), deg(-146)): link(around(.962, a, .018), (0, 0, 1), (1, 0, 0), .0120, .0070, .0030, "steel", hipw); link(around(.942, a, .016), (0, 0, 1), (0, 1, 0), .0120, .0070, .0030, "steel", hipw); tube([around(.930, a, .014), around(.910, a, .013), around(.880, a, .012)], .0052, "tan", hipw, sides=6)
WHOLE = False
q = [around(.962 - .062 * math.sin(math.pi * t), deg(-28 - 80 * t), .012 + .006 * math.sin(math.pi * t)) for t in np.linspace(0, 1, 9 if LOW else 17)]; tube(q, .0034, "iron", hipw, sides=5)          # a slack chain at her right
def limb(s, z, a, off=0): x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
LN = 20 if LOW else 28; A = np.linspace(-math.pi, math.pi, LN, False)
def thigh_band(s, z, wide, off, w, colour="leather", tilt=0):
    first = len(V); zz = lambda a: z + tilt * math.sin(a); loft([[limb(s, zz(a) + d_, a, o) for a in A] for d_, o in ((wide / 2, .0010), (wide / 2, off), (-wide / 2, off), (-wide / 2, .0010))], colour, w); tone(first, [LN] * 4, lambda i, u: .36 + .42 * bump((u + .5) % 1, .58, .06) - .1 * (i in (0, 3)))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg")
    def hoop(z, x, rx, ry, off=0): return [U((s * (x + (rx + off) * math.sin(a)), .002 - (ry + off) * math.cos(a), z)) for a in A]
    legw = lambda p, f=w: pelvis(p) if p[2] > .80 else f(p); legw.region = "pelvis"
    first = len(V); hoops = [hoop(*r) for r in ((.90, .066, .070, .086), (.85, .077, .072, .096), (.82, .080, .075, .097), (.79, .083, .077, .095))] + [[limb(s, z, a, .0055) for a in A] for z in (.77, .757, .745)] + [[limb(s, .745, a, -.004) for a in A]]
    loft(hoops, "cloth", legw); tone(first, [LN] * len(hoops), lambda i, u: .40 + .22 * bump((u + .5) % 1, .60, .08)); tube([limb(s, .7455, a, .0050) for a in A], .0030, "leather", w, sides=5, closed=True)
    zs = np.linspace(0, 1, 18 if LOW else 40); first = len(V)          # opaque leggings from under the shorts down into the boots
    loft([[limb(s, .765, a, .0004) for a in A]] + [[limb(s, .765 - .595 * t, a, .0032) for a in A] for t in zs], "stocking", w); tone(first, [LN] * (len(zs) + 1), lambda i, u: .36 + .34 * bump((u + .5) % 1, .57, .075) - .12 * bump(i / len(zs), .50, .03))
    for z, o in (((.714, .0100), (.684, .0100), (.652, .0100)) if s < 0 else ((.708, .0100), (.652, .0100))):
        thigh_band(s, z, .017, o, w, tilt=.004); p = limb(s, z, deg(18), o + .002); WHOLE = True
        if z == .714: [tube([p + U((x * .013, -.002, y * .013)), p - U((x * .013, .002, y * .013))], .0052, "steel", w, sides=5) for x, y in ((1, 0), (0, 1))]          # a small cross of steel on the uppermost
        else: buckle(p, p - limb(s, z, deg(18), 0), (0, 0, 1), .013, .012, w, .0032)
        WHOLE = False
    # boots: two straps round the ankle, one slanting over the instep, one over the toes, a thick platform and a high heel
    BT = np.linspace(.230, .135, 7 if LOW else 12); first = len(V); loft([[limb(s, .227, a, .002) for a in A]] + [[limb(s, z, a, .0085 + .0015 * math.sin(z * 190)) for a in A] for z in BT] + [[limb(s, .133, a, .001) for a in A]], "boot", shin); tone(first, [LN] * (len(BT) + 2), lambda i, u: .34 + .44 * bump((u + .5) % 1, .58, .055) + .10 * math.sin(i * 1.7))
    tube([limb(s, .230, a, .0080) for a in A], .0040, "leather", shin, sides=5, closed=True)
    for z in (.208, .184): thigh_band(s, z, .017, .0155, shin, tilt=.003); WHOLE = True; p = limb(s, z, deg(62), .0175); buckle(p, p - limb(s, z, deg(62), 0), (0, 0, 1), .012, .011, shin, .0032); WHOLE = False
    tube([limb(s, .222, math.pi, .010), limb(s, .244, math.pi, .014), limb(s, .244, math.pi, .006), limb(s, .222, math.pi, .008)], .0034, "leather", shin, sides=5)
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1]))
    shoe = [(.080, .018, .110, .150), (.072, .031, .101, .168), (.046, .0365, .094, .182), (.012, .0370, .080, .174), (-.020, .0360, .064, .146), (-.052, .0370, .055, .122), (-.086, .0390, .053, .108), (-.116, .0360, .053, .097), (-.137, .0270, .053, .086), (-.149, .013, .055, .072)]
    def hoop2(y, half, z0, z1, n=12 if LOW else 18): c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .75, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .75, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    YS = [r[0] for r in shoe] if LOW else np.r_[np.linspace(.080, .050, 5), np.linspace(.035, -.105, 13), np.linspace(-.118, -.149, 5)]; grab = lambda y: [float(np.interp(-y, [-r[0] for r in shoe], [r[j] for r in shoe])) for j in (1, 2, 3)]
    first = len(V); loft([hoop2(y, *grab(y)) for y in YS], "boot", fw); m_ = 12 if LOW else 18; tone(first, [m_] * len(YS), lambda i, u: .36 + .28 * math.sin(math.tau * u) + .30 * bump(YS[i], -.112, .016) * max(0, math.sin(math.tau * u)))
    o_ = [(y, .0045 + grab(y)[0]) for y in (-.152, -.145, -.128, -.10, -.07, -.04, -.022)]; path = [(s * X + h, y) for y, h in o_] + [(s * X - h, y) for y, h in reversed(o_)]; first = len(V); loft([[U((s * X + (x - s * X) * k_, -.085 + (y + .085) * k_, z)) for x, y in path] for z, k_ in ((0, .95), (.004, .98), (.050, 1.0), (.057, .97))], "leather", fw); tone(first, [len(path)] * 4, lambda i, u: (.2, .30, .62, .5)[i] + .3 * bump(u, .12, .06))
    heel = lambda z: (.0105 + .0135 * (z / .112) ** 2.2, .0110 + .0150 * (z / .112) ** 2.2, .058 - .006 * (z / .112) ** 2); first = len(V); HZ = np.linspace(0, .112, 5 if LOW else 10); loft([[U((s * X + math.cos(a) * heel(z)[0], heel(z)[2] + math.sin(a) * heel(z)[1], z)) for a in np.linspace(0, math.tau, 10, False)] for z in HZ], "leather", fw); tone(first, [10] * len(HZ), lambda i, u: .30 + .5 * bump(u, .1, .08))
    first = len(V); loft([[p + (p - U((s * X, y, .09))).normalized() * o for p in hoop2(y, *grab(y))] for y, o in ((-.050, .0005), (-.050, .0052), (-.070, .0052), (-.070, .0005))], "leather", fw); WHOLE = True; g_ = grab(-.060); buckle((s * (X + .020), -.060, g_[2] + .0030), (s * .45, -.3, 1), (0, 1, 0), .010, .011, fw, .0032); WHOLE = False
    for t_ in (1, -1): strap([((s * X + t_ * .040, .010, .118), (t_, 0, .2)), ((s * X + t_ * .030, -.012, .152), (t_ * .7, -.4, .8)), ((s * X, -.026, .152), (0, -.5, 1)), ((s * X - t_ * .031, -.036, .122), (-t_, -.4, .6))], .0080, "leather", fw)          # crossed over the instep
    WHOLE = True; buckle((s * (X + .027), -.018, .160), (s * .6, -.5, .8), (s * .4, .8, .5), .011, .011, fw, .0032); WHOLE = False

pouch(limb(-1, .643, deg(90), .024), (.054, .032, .094), facing(-deg(90)), "cloth", leg(-1)); pouch(around(.905, deg(100), .034), (.056, .038, .104), facing(deg(100)), "cloth", hipw)
WHOLE = True; c_ = limb(1, .822, deg(70), .030); link(c_, (0, 0, 1), (0, 1, 0), .0170, .0090, .0034, "steel", hipw); link(c_ - U((0, 0, .026)), (0, 0, 1), (1, 0, 0), .0110, .0070, .0030, "steel", hipw); tube([c_ - U((0, 0, .036)), c_ - U((0, 0, .100))], .0046, "iron", hipw, sides=6); WHOLE = False          # a snap hook with a small rod
q = RIBBON; rb = follow("Thigh_ribbon", RIBBON); strip(q, .0085, (-1, 0, .1), "veil", rb, .0040)

# ---------------------------------------------------------------- the torn cloth at her left hip
def small_veil(p):
    a, b = small_trunk(U((0, 0, VEILTOP))).z, small_leg(U((.09, 0, .06))).z; return U((p.x * .96, .012 + (p.y - .012) * .96, a + (b - a) * (VEILTOP - p.z) / (VEILTOP - .06)))
tie_veil = hang("Skirt", VEILU, 3)
def on_veil(u, v, p):
    own = step(.02, .22, v); w = {n: x * (1 - own) for n, x in pelvis((p.x, p.y, max(p.z, .87))).items()}
    for n, x in tie_veil(u, (v - .06) / .94).items(): w[n] = w.get(n, 0) + x * own
    return best4(w)
cloth(veil, np.linspace(0, 1, 10 if LOW else 20), 14 if LOW else 34, .005, on_veil, "veil", "veil", small_veil, .006, "cloth", (0, .01, .75), lambda u, v: .44 + .36 * math.cos(3.2 * math.tau * u + .5) * min(1, v * 1.6) + .12 * v - .2 * max(0, 1 - 5 * v), under=lambda u, v: .08 + .2 * v)

for u_, v1, h_ in ((.10, .62, .0095), (.90, .50, .0095), (.55, .80, .0080)):          # single ribbons over it, one with a red-brown end
    q = [veil(u_, v, .012) for v in np.linspace(.03, v1, 6 if LOW else 11)]; a_ = deg(58 + 66 * u_); rw = lambda p, u_=u_: on_veil(u_, min(1, max(0, (VEILTOP - p[2]) / (VEILTOP - float(np.interp(u_, *TORN))))), U(p)); rw.region = small_veil; strip(q, h_, (math.sin(a_), -math.cos(a_), 0), "veil", rw, .0036)
    if u_ == .55: WHOLE = True; box(q[-1] + U((0, 0, .012)), (.006, .012, .018), "tan", rw); WHOLE = False

# ---------------------------------------------------------------- hair: black, straight, from under the cap down to the hips
def edge2(az): return deg(float(np.interp(abs(D(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
n_ = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, n_, False); first = len(V); ups = np.linspace(0, 1, 8 if LOW else 12)
loft([[skull(az, edge2(az), -.016) for az in A]] + [[skull(az, edge2(az) + (deg(86) - edge2(az)) * t, .003) for az in A] for t in ups], "hair", HEADW, "HAIR"); tone(first, [n_] * (len(ups) + 1), lambda i, u: .30 + .22 * bump(i / len(ups), .45, .13)); TONE.update({first + n_ * (len(ups) + 1) + i: .3 for i in range(2)})
mantle(-.012, .95, "deep", 19 if LOW else 35, 9 if LOW else 15, -.004); c = U((0, -.08, 1.15)); long_ = lambda u: min(1, .12 + 4 * u) * (1 - .92 * max(0, (u - .80) / .20) ** 1.7)
for i, (u, v1, wide, off) in enumerate(((.03, .90, .030, .004), (.13, 1.0, .036, .012), (.25, .95, .038, .005), (.375, 1.02, .038, .013), (.5, .97, .038, .005), (.625, 1.02, .038, .013), (.75, .95, .038, .005), (.87, 1.0, .036, .012), (.97, .90, .030, .004))):
    p = [fall_(u, .02 + (v1 - .02) * t, .001 + off * step(.10, .40, t)) + U((.006 * math.sin(t * 6 + i * 2.1) * t, .006 * math.sin(t * 5 + i) * t, 0)) for t in np.r_[np.linspace(0, .28, 9), np.linspace(.28, 1, 8)[1:]]]; p += [p[-1] + U(((u - .5) * .02, .004, -.030))]
    n = 18 if LOW else 34; first = len(V); lock(p, wide, "hair", .26, hanging(u), c, long_, n); shade(first, n, 8, lambda q, g, i=i: max(0, .36 + .42 * bump(q, .52 + .02 * math.sin(3 * g + i), .045) * (math.sin(g) > .2) + .14 * bump(q, .22, .06) - .30 * max(0, math.cos(g)) ** 1.4 + .10 * q))
ends = {n: along(n, [tuple(p) for p in q]) for n, q in LOCKS.items()}
FRONT4 = (-34, -11, 11, 34)
def fringe_w(az):
    """Weights of the fringe at one angle: shared by the two nearest of the four front bones."""
    x = float(np.interp(az, FRONT4, range(4))); i = min(2, int(x)); x -= i; a, b = (ends[f"Hair_lock_front{k}"] for k in (i, i + 1))
    def w(p): m = {}; [m.__setitem__(n, m.get(n, 0) + q * k) for f, k in ((a, 1 - x), (b, x)) for n, q in f(p).items()]; return best4(m)
    w.region = None; return w
# After the sheet: a dense soft fringe of broad flat locks down to the upper lids and over the brows, the middle one longest, a narrow gap beside it over the inner end of each eye. (middle, half the width, height of the end, how far the end leans)
CLUMPS = ((1, 5.6, 1.5580, -1.5), (-8, 5.0, 1.5605, 2.0), (9.5, 4.2, 1.5612, -1.5), (-14, 2.6, 1.5680, 1.0), (14, 2.6, 1.5675, -1.0), (-24, 5.5, 1.5670, 1.0), (25, 5.5, 1.5665, -1.0), (-39, 5.0, 1.5625, 1.0), (40, 5.0, 1.5620, -1.0), (-49, 5.5, 1.5520, 0), (50, 5.5, 1.5510, 0), (-60, 5.5, 1.5350, 0), (60.5, 5.5, 1.5340, 0))
HEM = lambda az: min(tip + .0190 * min(1.5, abs(az - a - lean * .6) / wide_) ** 1.55 for a, wide_, tip, lean in CLUMPS) + .034 * math.exp(-((abs(az + .5) - 17.5) / 2.3) ** 2) + .012 * math.exp(-((abs(az - .5) - 33) / 1.6) ** 2)
elev = lambda z: D(math.asin((z - MID.z) / SIZE.z))
FA = np.linspace(-63, 63, 43 if LOW else 85); g = [[skull(deg(a * (.80 + .20 * t ** .7)), deg(72 + (elev(HEM(a)) - 72) * t), .0045 + .0040 * math.sin(math.pi * t ** .8) - .0075 * t ** 3 * max(0, math.cos(deg(a)))) for a in FA] for t in np.linspace(0, 1, 7 if LOW else 12)]
it = iter([fringe_w(a) for _ in range(2) for _ in g for a in FA]); fw_ = lambda p: next(it)(p); fw_.region = None; first = len(V); slab(g, .0035, "hair", fw_, "HAIR")
def seam(az): a, wide_ = min(((c[0], c[1]) for c in CLUMPS), key=lambda c: abs(az - c[0]) / c[1]); return min(1, abs(az - a) / wide_)
if len(V) > first: TONE.update({first + i * len(FA) + j: max(0, .36 + .34 * bump(i / (len(g) - 1), .50 + .03 * math.sin(a * .35), .075) * (1 - seam(a)) - .26 * seam(a) ** 3 * i / (len(g) - 1)) for i in range(len(g)) for j, a in enumerate(FA)})
def bang(a0, a1, tip, wide, lift, dark=0):
    """A lock that lies on the fringe: thin, straight, the end a soft point."""
    e = elev(tip); q = [skull(deg(a0 + (a1 - a0) * t ** .8), deg(68 + (e - 68) * t), .003 - .0075 * t ** 3 * math.cos(deg(a1)) + lift * (.35 + .65 * math.sin(math.pi * min(1, .1 + .75 * t)))) for t in np.linspace(0, 1, 8)]; n = 10 if LOW else 16; first = len(V)
    lock(q, wide, "hair", .20, fringe_w(a1), shape=lambda u: min(1, .55 + 1.1 * u) * (1 - .97 * max(0, (u - .60) / .40) ** 1.05), n=n); shade(first, n, 8, lambda u, g: max(0, .36 - dark + .40 * bump(u, .50, .07) * (math.sin(g) > .3) - .30 * max(0, math.cos(g) + .1)))
for i, (a1, tip, wide) in enumerate(((1, 1.5590, .0110), (-7, 1.5615, .0100), (-11.5, 1.5660, .0070), (11.5, 1.5655, .0070), (24, 1.5690, .0095), (-25, 1.5690, .0100), (40, 1.5640, .0085), (-40, 1.5640, .0090), (50, 1.5535, .0100), (-50, 1.5540, .0100), (59, 1.5365, .0090))): bang(a1 * .76, a1, tip, wide, (.0075, .0055)[i % 2], (0, .04)[i % 2])
slim_ = lambda u: min(1, .15 + 2.4 * u) * (1 - .95 * max(0, (u - .62) / .38) ** 1.6)
for s, k in ((1, "L"), (-1, "R")):
    w = ends[f"Hair_lock_long{k}"]; n = 16 if LOW else 30; q = SIDE[k]
    first = len(V); lock(q, .0235, "hair", .36, w, shape=slim_, n=n); shade(first, n, 8, lambda u, g: max(0, .36 + .40 * bump(u, .30, .05) * (math.sin(g) > .2) - .28 * max(0, math.cos(g)) + .12 * u))
    lock([p + U((s * .006, .016, 0)) for p in q[:-1]] + [q[-1] + U((s * .012, .020, .050))], .0160, "deep", .36, w, shape=slim_, n=n)
    for d_, end, wide_ in (((-.0035, -.006, 0), [(.0800, -.086, 1.518), (.0640, -.092, 1.488)], .0110), ((.008, -.007, .004), [(.0960, -.094, 1.460), (.0860, -.104, 1.395), (.0880, -.108, 1.345)], .0130)):          # two shorter layers that curl in under the cheek
        r_ = [p + U((s * d_[0], d_[1], d_[2])) for p in q[:3]] + [U((s * a_, b_, c_)) for a_, b_, c_ in end]; first = len(V); lock(r_, wide_, "hair", .30, w, shape=slim_, n=n); shade(first, n, 8, lambda u, g: max(0, .40 + .36 * bump(u, .42, .05) * (math.sin(g) > .2) - .28 * max(0, math.cos(g)) + .10 * u))
    lock([skull(s * deg(78), deg(44), -.004), skull(s * deg(92), deg(14), .010), U((s * .130, .030, 1.510)), U((s * .136, .052, 1.420)), U((s * .142, .064, 1.330)), U((s * .140, .072, 1.260))], .022, "hair", .34, hanging(.03 if s < 0 else .97), c, slim_, n)          # behind the ear, joins the back
    WHOLE = True; e_ = U((s * .0780, -.006, 1.4920)); link(e_, (0, 0, 1), (0, 1, 0), .0050, .0045, .0011, "steel", HEADW); [link(e_ + U((0, 0, -.0072 - .0062 * i)), (0, 0, 1), (0, 1, 0) if i % 2 else (1, 0, 0), .0036, .0024, .0009, "steel", HEADW) for i in range(2)]          # one fine drop, a thin star
    spark(e_ + U((0, 0, -.0265)), U((0, -1, 0)), .0085, .0016, "steel", HEADW, 4, .25); crystal(e_ + U((0, 0, -.0265)), e_ + U((0, 0, -.0470)), .0014, "steel", HEADW, 4); WHOLE = False

# ---------------------------------------------------------------- the cap: band, short peak, high soft crown; chain, badge, hair pin
CN = 28 if LOW else 48; CA = np.linspace(0, math.tau, CN, False); high = lambda h, a, k=1: h * (1 + .24 * min(1, k) * math.cos(a) * step(.02, .08, h)); soft = lambda a, h: 1 + (.030 * math.cos(3 * a + 1) + .018 * math.cos(5 * a)) * step(.03, .07, h)
CROWN = ((.020, 1.0), (.026, 1.03), (.040, 1.12), (.056, 1.20), (.070, 1.225), (.083, 1.19), (.096, 1.05), (.102, .80), (.101, .48), (.099, .16))
first = len(V); loft([[cap(a, high(h, a, k), k * soft(a, h)) for a in CA] for h, k in ((.010, .95),) + CROWN], "cloth", HEADW); tone(first, [CN] * (len(CROWN) + 1), lambda i, u: (.2, .16, .22, .36, .52, .66, .70, .62, .56, .54, .54)[i] + .14 * math.cos(3 * math.tau * u + 1) + .10 * math.cos(math.tau * u - .8)); TONE.update({first + CN * (len(CROWN) + 1) + i: .5 for i in range(2)})
tube([cap(a, high(.070, a), 1.232 * soft(a, .07)) for a in CA], .0028, "leather", HEADW, sides=4, closed=True)
first = len(V); r = [[cap(a, h, 1, o) for a in CA] for h, o in ((-.012, -.004), (-.012, .004), (.000, .0062), (.012, .0062), (.024, .004), (.024, -.004))]; add([p for q in r for p in q], [(a * CN + i, a * CN + (i + 1) % CN, (a + 1) % 6 * CN + (i + 1) % CN, (a + 1) % 6 * CN + i) for a in range(6) for i in range(CN)], "leather", HEADW); tone(first, [CN] * 6, lambda i, u: gloss(math.tau * u, .35, .16))
PA = np.linspace(-deg(66), deg(66), 11 if LOW else 21); reach_ = lambda a: .034 * max(0, math.cos(a * 90 / 68)) ** .65
g = [[cap(a, -.006 - .034 * t ** 1.5, 1, .003 + reach_(a) * t) for a in PA] for t in np.linspace(0, 1, 4 if LOW else 7)]; first = len(V); slab(g, .0050, "leather", HEADW, edge="iron", edge_r=.0026)
if len(V) > first:
    for i in range(len(g)):
        for j, a in enumerate(PA): TONE[first + i * len(PA) + j] = .40 + .60 * bump(a, .28, .20) + .30 * bump(a, -.42, .13)
WHOLE = True
for a in (.95, -.95): p = cap(a, .006, 1, .009); buckle(p, p - cap(a, .006, 1, 0), UPWARD, .012, .013, HEADW, .0030)
ball(cap(-.42, .006, 1, .0075), (.0062, .0034, .0062), "red", HEADW, turn=facing(-.42), n=10, m=6)          # a small red pin in the band
# the badge of the target: a shield with wings and a four-pointed star on the front of the crown
B_ = .10; p = cap(B_, high(.052, B_), 1.19, .004); o = (cap(B_, high(.060, B_), 1.21) - cap(B_, high(.044, B_), 1.155)).normalized(); e1 = SIDEWARD.normalized(); o = o.cross(e1).normalized(); o = o if o.y < 0 else -o; e2 = o.cross(e1).normalized(); e2 = e2 if e2.z > 0 else -e2; on = lambda x, y, d=0: p + e1 * x + e2 * y + o * d
rim_ = [(0, .0250), (.0060, .0190), (.0175, .0150), (.0180, .0020), (.0120, -.0140), (0, -.0250), (-.0120, -.0140), (-.0180, .0020), (-.0175, .0150), (-.0060, .0190)]
first = len(V); add([on(x, y, -.003) for x, y in rim_] + [on(x * .94, y * .94, .0020) for x, y in rim_] + [on(0, 0, .0030), on(0, 0, -.003)], [(i, (i + 1) % 10, 10 + (i + 1) % 10, 10 + i) for i in range(10)] + [(10 + i, 10 + (i + 1) % 10, 20) for i in range(10)] + [((i + 1) % 10, i, 21) for i in range(10)], "iron", HEADW)
tube([on(x, y, .0015) for x, y in rim_], .0024, "steel", HEADW, sides=4, closed=True); spark(on(0, 0, .0035), o, .0165, .0040, "steel", HEADW, 4, .22)
for s in (1, -1):
    for i in range(4): a_, b_ = on(s * (.0165 - .0014 * i), .0045 - .0052 * i, 0), on(s * (.0370 - .0055 * i), .0100 - .0072 * i, -.004); tube([a_, a_.lerp(b_, .5) - e2 * .0010, b_], lambda t: .0026 * (1 - .75 * t), "steel", HEADW, sides=4)
# a small clip with a tag and a ring at her left
q0 = cap(.80, high(.060, .80), 1.21, .003); q1 = cap(.80, high(.014, .80), 1.03, .008); link(q0, (q1 - q0).normalized(), e1, .0075, .0062, .0020, "steel", HEADW); link(q0.lerp(q1, .36), (q1 - q0).normalized(), e1, .0068, .0044, .0022, "iron", HEADW); link(q0.lerp(q1, .68), (q1 - q0).normalized(), e1, .0078, .0040, .0016, "steel", HEADW)
# the chain trim at her right: along the band, then a loop and a loose end beside the temple
def chained(points, long__, wide_, r_):
    ways = [points[i + 1] - points[i] for i in range(len(points) - 1)]
    for i, w_ in enumerate(ways): c_ = points[i].lerp(points[i + 1], .5); link(c_, w_.normalized(), (c_ - MID).normalized() if i % 2 else (c_ - MID).normalized().cross(w_.normalized()), long__, wide_, r_, "steel", HEADW)
chained([cap(-a, -.004 - .010 * math.sin(math.pi * (a - .70) / .80), 1, .012) for a in np.linspace(.70, 1.50, 11)], .0086, .0052, .0022)
hang = [cap(-1.50, -.004, 1, .012).lerp(cap(-2.05, -.004, 1, .012), t) + U((-.010 * math.sin(math.pi * t), 0, -.050 * math.sin(math.pi * t))) for t in np.linspace(0, 1, 12)]; chained(hang, .0086, .0052, .0022)
end_ = cap(-1.50, -.006, 1, .014); chained([end_ + U((-.004 * i ** .5, 0, -.0125 * i)) for i in range(6)], .0086, .0052, .0022); crystal(end_ + U((-.009, 0, -.064)), end_ + U((-.009, 0, -.092)), .0058, "iron", HEADW, 4)
root_ = skull(-deg(128), deg(6), .016); tip_ = U((-.232, .150, 1.532)); tube([root_, root_.lerp(tip_, .34), root_.lerp(tip_, .60), root_.lerp(tip_, .66), tip_], lambda t: .0050 * (1 - t) ** .8 + .0008 + .0045 * bump(t, .58, .045), "iron", HEADW, sides=6)
TURN_ = 1.05 if LOW else 1.5
for a0, a1, dip, r in ((-98, -166, .074, .0068), (-106, -158, .050, .0050)):
    n = 21 if LOW else 31; tw = [skull(deg(a0 + (a1 - a0) * t), deg(25 - 9 * t) - dip * 8 * math.sin(math.pi * t) * .9, .033) for t in np.linspace(0, 1, n)]
    for f_ in (0, math.pi): tube([p + U((0, 0, math.cos(i * TURN_ + f_) * r * .7)) + (p - MID).normalized() * math.sin(i * TURN_ + f_) * r * .7 for i, p in enumerate(tw)], r * .72, "hair" if r > .006 else "iron", HEADW, sides=5)          # a braid and a chain that loop under the cap
WHOLE = False

# ---------------------------------------------------------------- the katana: dark steel with a bright edge, round guard, wound handle, chain, cross and tassel
kw = fixed({"Katana": 1}); hold = lambda w_: w_; WHOLE = True
n = 15 if LOW else 30; TT = np.r_[np.linspace(GUARD + .010, TIP - .050, n - 5), np.linspace(TIP - .050, TIP, 6)[1:]]; k0, first = len(C), len(V); rings = []
for t in TT:
    hi = float(np.interp(t, [GUARD, TIP - .05, TIP], [.0165, .0135, .0130])); p_ = max(0, (t - TIP + .050) / .050); lo = -hi + (2 * hi - .0012) * p_ ** 1.7; mid = lo + (hi - lo) * .42; th = .0040 * (1 - p_) ** .7 + .0003
    rings.append([blade_at(t, hi, th * .75), blade_at(t, mid, th), blade_at(t, lo, 0), blade_at(t, mid, -th), blade_at(t, hi, -th * .75)])
loft(rings, "blade", kw)
for a in range(len(TT) - 1):
    for i in (1, 2): C[k0 + a * 5 + i] = "edge"
for i in range(k0, len(C)): S[i] = False
tone(first, [5] * len(TT), lambda i, u: (.62, .50, .92, .50, .62)[round(u * 5)] + .22 * bump(i / len(TT), .35, .06) + .10 * math.sin(i * 2.2) * (round(u * 5) in (1, 3)))
def across(t, rx, rz, m=10, turn_=0, up=0): d = (blade_at(t + .01) - blade_at(t - .01)).normalized(); v_ = U((1, 0, 0)).cross(d).normalized(); v_ = v_ if v_.z > 0 else -v_; return [blade_at(t) + U((1, 0, 0)) * math.cos(g) * rx + v_ * (math.sin(g) * rz + up) for g in turn_ + np.linspace(0, math.tau, m, False)]
loft([across(t, a, b) for t, a, b in ((GUARD + .006, .0075, .0180), (GUARD + .034, .0066, .0172), (GUARD + .036, .0045, .0150))], "iron", kw)
m = 16 if LOW else 32; lobe = lambda g: 1 + .035 * math.cos(8 * g)
def disc(t, r): q = across(t, 1, 1, m); c_ = blade_at(t); return [c_ + (p - c_) * r * lobe(math.tau * i / m) for i, p in enumerate(q)]
bands([disc(t, r) for t, r in ((GUARD - .004, .026), (GUARD - .005, .036), (GUARD - .001, .039), (GUARD + .003, .036), (GUARD + .002, .026))], ["iron", "steel", "steel", "iron"], kw)
h_ = np.linspace(GUARD - .006, POMMEL + .012, 9 if LOW else 34); m = 8 if LOW else 14; first = len(V); loft([across(t, .0115 * (1 - .10 * math.sin(math.pi * i / len(h_))), .0160 * (1 - .10 * math.sin(math.pi * i / len(h_))), m) for i, t in enumerate(h_)], "leather", kw)
tone(first, [m] * len(h_), lambda i, u: .34 + (0 if LOW else .46 * (abs((i / 3.2 + abs((u * 2) % 1 - .5) * 2) % 1 - .5) < .20)))
for i in range(5 if LOW else 9):                         # diamonds of pale skin between the cords, on both sides
    t = GUARD - .024 - i * (.036 if LOW else .0215)
    for x in (1, -1): c_ = blade_at(t); q = [c_ + U((x * .0112, dy * .0075, dz * .0062)) for dy, dz in ((1, 0), (0, 1), (-1, 0), (0, -1))]; add(q + [c_ + U((x * .0134, 0, 0)), c_ + U((x * .006, 0, 0))], [(j, (j + 1) % 4, 4) for j in range(4)] + [((j + 1) % 4, j, 5) for j in range(4)], "iron", kw, smooth=False)
for t0, t1, a, b in ((GUARD - .006, GUARD - .018, .0130, .0178), (POMMEL + .020, POMMEL, .0132, .0182)): loft([across(t0, a * .9, b * .9), across(t0 + (t1 - t0) * .15, a, b), across(t0 + (t1 - t0) * .85, a, b), across(t1, a * .8, b * .85)], "steel", kw)
eye_ = blade_at(POMMEL - .002, -.010); a_, b_ = eye_, blade_at(GUARD - .010, -.020); N_ = 8 if LOW else 15          # the slack chain along the handle
for i in range(N_): t = (i + .5) / N_; p = a_.lerp(b_, t) + U((0, 0, -.052 * math.sin(math.pi * t))); d = (b_ - a_).normalized() + U((0, 0, -.052 * math.pi * math.cos(math.pi * t) / (b_ - a_).length)); link(p, d, (1, 0, 0) if i % 2 else (0, 0, 1), .0165 if LOW else .0110, .0062, .0030, "steel", kw)
cw = follow("Charm", CHARM); e = CHARM[0]; link(e, (0, 0, 1), (0, 1, 0), .0110, .0100, .0030, "steel", kw)
for i in range(3): link(e + U((0, 0, -.020 - .014 * i)), (0, 0, 1), (1, 0, 0) if i % 2 == 0 else (0, 1, 0), .0095, .0055, .0030, "steel", cw)
c_ = e + U((0, 0, -.084))
for d_, l in (((0, 0, 1), .021), ((0, 0, -1), .033), ((0, 1, 0), .020), ((0, -1, 0), .020)): d_ = U(d_); s_ = d_.cross(U((1, 0, 0))); g = [[c_ + d_ * l * t + s_ * k * w_ + U((.0022, 0, 0)) for k in (-1, 0, 1)] for t, w_ in ((0, .0032), (.52, .0034), (.68, .0078), (.80, .0050), (.88, .0052), (1, .0006))]; slab(g, .0044, "steel", cw)
ball(c_, (.0050, .0050, .0050), "iron", cw, n=8, m=5)          # the cross
ball(e + U((0, 0, -.120)), (.0060, .0060, .0060), "gold", cw, n=8, m=5); bow(e + U((0, 0, -.136)), (0, 1, 0), (0, 0, 1), (1, 0, 0), .026, .010, .0036, "gold", cw); tube([e + U((0, 0, z)) for z in (-.140, -.156)], .0066, "gold", cw, sides=6)
for y, z1, w_ in ((-.005, -.272, .0100), (.006, -.290, .0105)): strip([e + U((0, y * .4, -.150)), e + U((0, y, -.20)), e + U((.002, y * 1.5, z1))], w_, (1, 0, 0), "gold", cw, .0040)
tube([e + U((0, 0, -.150)), e + U((.003, .016, -.21)), e + U((.003, .019, -.262))], .0022 if not LOW else .0030, "gold", cw, sides=4)

# ---------------------------------------------------------------- the scabbard at her left hip: black lacquer, steel mounts, a corded knot
sw = fixed({"Scabbard": 1}); m = 10 if LOW else 18
def pipe(d, a, b, up=0): return [sheath(d, math.sin(g) * b + up, math.cos(g) * a) for g in np.linspace(0, math.tau, m, False)]
ds = np.linspace(.004, LONG_, 10 if LOW else 22); first = len(V); loft([pipe(d, .0120, .0200 - .0025 * d / LONG_) for d in ds], "boot", sw); tone(first, [m] * len(ds), lambda i, u: .30 + .56 * bump(u, .20, .06) + .12 * bump(u, .62, .05))
for d0, d1, o in ((-.002, .016, .0030), (.070, .086, .0035), (.186, .202, .0035), (.500, .512, .0032), (.524, .536, .0032), (LONG_ - .055, LONG_ + .004, .0030)): loft([pipe(d0, .0112, .0185), pipe(d0 + .001, .0120 + o, .0196 + o), pipe(d1 - .001, .0120 + o, .0194 + o), pipe(d1, .0108, .0180)], "steel", sw)
for d in (.078, .194): link(sheath(d, -.032), SHEATH_, UPSIDE, .0100, .0098, .0030, "steel", sw)
for d in np.linspace(.100, .172, 4 if LOW else 7): tube([p for p in pipe(d, .0150, .0228)], .0056 if not LOW else .0085, "leather", sw, sides=5, closed=True)
bow(sheath(.136, .030), SHEATH_, UPSIDE, ACROSS, .070, .020, .0060, "leather", sw); tube([sheath(.140, .012, -.017), sheath(.136, -.004, -.020), sheath(.134, -.020, -.016)], .0055, "leather", sw, sides=6)
WHOLE = False
