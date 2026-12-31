"""reinhart_parts.py: armour, clothes, hair, sword and shield of Reinhart. Run by make_reinhart.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
After the owner's sheet. Heights of the grown body: chin 1.44, belt .985, tabard down to .40, knee .48, ankle .11."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 40 if LOW else 80; ANGLES = np.linspace(0, math.tau, ROUND, False); turned = lambda a: (a + math.pi) % math.tau - math.pi
bump = lambda x, mid, w: math.exp(-((x - mid) / w) ** 2)
def onbody(p): return pelvis(p) if p[2] < 1.0 else trunk(p)
onbody.region = "trunk"; hipw = lambda p: pelvis(p); hipw.region = "pelvis"
def shell(top, low, off, colour, weight, rows, light=None, thick=.006):
    """A closed layer round the trunk between two edges that rise and fall."""
    T_ = np.linspace(0, 1, rows); r = [[around(top(a) + (low(a) - top(a)) * t, a, off) for a in ANGLES] for t in T_] + [[around(top(a) + (low(a) - top(a)) * t, a, off - thick) for a in ANGLES] for t in T_[::-1]]
    k, n = len(r), ROUND; first = len(V); add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, weight)
    if light and len(V) > first:
        for i, t in enumerate(T_):
            for j, a in enumerate(ANGLES): TONE[first + i * n + j] = max(0, min(1, light(t, a)))
def edge(points, r, colour, weight, closed=False): tube(points, r, colour, weight, sides=5, closed=closed)
def belt(z, wide, off, colour, weight, thick=.006):
    shell(lambda a: z(a) + wide / 2, lambda a: z(a) - wide / 2, off + thick, colour, weight, 3, lambda t, a: .42 + .35 * bump(turned(a), .5, .25) + .2 * bump(turned(a), -.8, .25), thick + .004)
def strap(points, wide, colour, weight, thick=.0045):
    """A flat band over a surface. points: (place, direction away from the body)."""
    q = [U(p) for p in eased([tuple(p) for p, _ in points], 7 if LOW else 13)]; o = [U(p) for p in eased([tuple(n) for _, n in points], len(q))]; g = []
    for i, p in enumerate(q): d = (q[min(i + 1, len(q) - 1)] - q[max(i - 1, 0)]).normalized(); s_ = d.cross(o[i]).normalized(); g.append([p + s_ * wide * k + o[i].normalized() * (.0014 if k == 0 else 0) for k in (-1, 0, 1)])
    slab(g, thick, colour, weight)
on = lambda x, z, off=.008: (front(x, z, off), front(x, z, off + .01) - front(x, z, off))
def buckle(c, out, up, w, h, weight, r=.0032, colour="gold"):
    c, out = U(c), U(out).normalized(); up = U(up); up = (up - out * up.dot(out)).normalized(); a = up.cross(out); tube([c + a * x * w + up * y * h + out * .002 for x, y in ((-1, -1), (-1, 1), (1, 1), (1, -1))], r, colour, weight, sides=4, closed=True); tube([c + out * .003, c + a * w + out * .003], r * .8, colour, weight, sides=4)
def rivet(p, weight, r=.0045, colour="gold"): ball(p, (r, r, r), colour, weight, n=6, m=4)
facing = lambda a: Matrix.Rotation(a, 3, "Z")

# ---------------------------------------------------------------- under everything: the dark tunic from the collar to the belt
shell(lambda a: 1.392, lambda a: .955, 0, "grey", onbody, 12 if LOW else 26, lambda t, a: .45 + .12 * math.sin(3 * a) * t - .1 * bump(t, .7, .1), .006)
# the cream front of the tunic, under the breastplate
def cream_panel(a0, a1, z0, z1, off, colour, weight, light=.55):
    g = [[around(z0 + (z1 - z0) * t, a0 + (a1 - a0) * u, off) for u in np.linspace(0, 1, 7 if LOW else 15)] for t in np.linspace(0, 1, 6 if LOW else 12)]
    first = len(V); slab(g, .004, colour, weight)
    for k in (0, -1): edge([r[k] for r in g], .0036, "gold", weight)
cream_panel(deg(-42), deg(42), 1.20, .975, .005, "cream", onbody)
cream_panel(deg(148), deg(212), 1.20, .975, .005, "cream", onbody)

# ---------------------------------------------------------------- breastplate and backplate: one steel shell, pointed low in front and behind, with a ridge down the middle
def lowplate(a): d = abs(math.degrees(turned(a))); return float(np.interp(d, [0, 25, 55, 90, 125, 155, 180], [1.115, 1.140, 1.165, 1.185, 1.165, 1.135, 1.120]))
def topplate(a): d = abs(math.degrees(turned(a))); return float(np.interp(d, [0, 30, 60, 90, 120, 150, 180], [1.362, 1.355, 1.322, 1.286, 1.325, 1.358, 1.366]))
def plate_light(t, a):
    d = turned(a); return .50 + .42 * bump(d, -.55, .17) + .22 * bump(d, .85, .12) - .22 * bump(t, .80, .13) + .14 * bump(t, .25, .10) - .18 * step(1.2, 2.0, abs(d)) * step(2.6, 2.0, abs(d))
shell(topplate, lowplate, .016, "steel", trunk, 10 if LOW else 22, plate_light, .010)
for f in (topplate, lowplate): edge([around(f(a), a, .0175) for a in ANGLES], .0046, "steel" if f is topplate else "iron", trunk, True)
edge([around(lowplate(a) + .014, a, .0165) for a in ANGLES], .0030, "gold", trunk, True)
for a0 in (0, math.pi): edge([around(z, a0, .020 + .004 * bump(z, 1.24, .05)) for z in np.linspace(lowplate(a0) + .02, 1.34, 9)], .0040, "steel", trunk)
for s in (1, -1):          # the two curved ribs that run up from the middle, and the gilt leaf at the arm
    edge([front(s * x, z, .0185) for x, z in ((.004, 1.150), (.030, 1.200), (.048, 1.255), (.072, 1.300), (.108, 1.325))], .0030, "iron", trunk)
    g = [[front(s * (.122 + .022 * t + w_ * .7 * k), 1.300 - .034 * t + .016 * k, .021) for k in (-1, 0, 1)] for t, w_ in ((0, .006), (.4, .012), (.75, .006), (1, .001))]; WHOLE = True; slab(g, .004, "gold", trunk); WHOLE = False

# ---------------------------------------------------------------- gorget: two steel rings round the neck
def neck(z, r, a): return U((math.sin(a) * r, .028 - math.cos(a) * r - .30 * max(0, 1.41 - z) * max(0, math.cos(a)), z))
A = np.linspace(0, math.tau, 24 if LOW else 40, False)
first = len(V); bands([[neck(z, r, a) for a in A] for z, r in ((1.350, .104), (1.372, .088), (1.392, .070), (1.397, .066), (1.430, .061), (1.434, .056), (1.380, .052))], ["steel", "steel", "gold", "steel", "steel", "iron"], trunk); tone(first, [len(A)] * 7, lambda i, u: (.34, .62, .40, .46, .72, .5, .3)[i] + .25 * bump(u, .90, .06))

# ---------------------------------------------------------------- arms: dark sleeve, three lames on the shoulder, elbow cop, steel vambrace, leather cuff
AXIS = lambda x: (.022 + (float(np.interp(x, WRISTX, WRIST[:, 0])) - .022) * step(.40, .50, x), 1.331 + (float(np.interp(x, WRISTX, WRIST[:, 1])) - 1.331) * step(.40, .50, x))
def arm_ring(s, x, r, n=16 if LOW else 28, rz=None):
    y0, z0 = AXIS(x); return [U((s * x, y0 + r * math.cos(a), z0 + (rz or r) * math.sin(a))) for a in np.linspace(0, math.tau, n, False)]
AN = 16 if LOW else 28
def sleeve(s, spec, colour, w, light=None):
    first = len(V); loft([arm_ring(s, x, r) for x, r in spec], colour, w); tone(first, [AN] * len(spec), light or (lambda i, u: .45 + .28 * bump(u, .22, .08) - .18 * bump(u, .75, .12)))
for s in (1, -1):
    w = arm(s); k = "L" if s > 0 else "R"; X = lambda x: x + WIDER
    sleeve(s, [(X(x), r) for x, r in ((.075, .048), (.12, .052), (.17, .046), (.22, .040), (.27, .037), (.31, .039), (.36, .040))], "grey", w)
    # shoulder: a domed cap and two lames under it, each with a gilt rim
    def lame(x0, x1, r0, r1, lift):
        def ring_(x, r): y0, z0 = AXIS(x); return [U((s * x, y0 + r * 1.02 * math.cos(a), z0 + lift + r * math.sin(a) * (1.0 if math.sin(a) > 0 else .62))) for a in np.linspace(0, math.tau, AN, False)]
        rows = [(X(x0), r0 - .012), (X(x0 + .004), r0), (X((x0 + x1) / 2), max(r0, r1) + .004), (X(x1), r1), (X(x1 - .006), r1 - .012)]
        first = len(V); loft([ring_(x, r) for x, r in rows], "steel", w); tone(first, [AN] * 5, lambda i, u: (.4, .62, .68, .50, .28)[i] + .30 * bump(u, .30, .07) - .22 * bump(u, .75, .15))
        edge(ring_(X(x1), r1 + .0012), .0034, "gold" if x1 > .15 else "steel", w, True)
    lame(.048, .126, .064, .088, .016); lame(.108, .166, .078, .074, .008); lame(.150, .208, .064, .058, .002)
    WHOLE = True; rivet(U((s * X(.100), -.052, 1.368)), w, .0060, "iron"); WHOLE = False
    # elbow cop with its wing
    lame_ = [(X(x), r) for x, r in ((.280, .038), (.292, .050), (.318, .056), (.342, .049), (.352, .038))]; sleeve(s, lame_, "steel", w, lambda i, u: (.34, .6, .7, .48, .3)[i] + .25 * bump(u, .3, .07))
    c = U((s * X(.318), .030, 1.331)); WHOLE = True; ball(c + U((0, .048, 0)), (.040, .014, .034), "steel", w, n=12, m=6); rivet(c + U((0, .062, 0)), w, .0065, "iron"); WHOLE = False
    for x in (.292, .343): edge(arm_ring(s, X(x), .0520, 24), .0030, "iron", w, True)
    # vambrace: flares towards the elbow, gilt edges, two leather straps under it
    fore = rigid(f"J_Bip_{k}_LowerArm")
    vam = [(X(x), r) for x, r in ((.350, .040), (.362, .0505), (.40, .047), (.44, .040), (.478, .034), (.488, .037), (.496, .030))]; sleeve(s, vam, "steel", w, lambda i, u: (.36, .56, .60, .52, .42, .66, .3)[i] + .32 * bump(u, .28, .06) - .22 * bump(u, .76, .14))
    for x, r in ((.364, .0512), (.482, .0362)): edge(arm_ring(s, X(x), r, 24), .0028, "gold", w, True)
    edge([U((s * X(x), AXIS(X(x))[0] - .002, AXIS(X(x))[1] + r + .001)) for x, r in ((.365, .050), (.40, .047), (.44, .040), (.478, .034))], .0030, "iron", w)
    for x, r in ((.392, .0500), (.446, .0415)): sleeve(s, [(X(x - .008), r - .006), (X(x - .008), r), (X(x + .008), r - .001), (X(x + .008), r - .007)], "dleather", w)
    sleeve(s, [(X(x), r) for x, r in ((.494, .028), (.498, .033), (.522, .0315), (.546, .028), (.560, .0245))], "leather", w)

# ---------------------------------------------------------------- belts: a broad one, two that cross, one low
belt(lambda a: 1.042, .030, .008, "leather", onbody); belt(lambda a: .990 + .020 * math.sin(a), .026, .013, "leather", onbody); belt(lambda a: .978 - .022 * math.sin(a), .022, .016, "dleather", hipw)
WHOLE = True
for x, z, off in ((.0, 1.042, .018), (.062, 1.000, .022), (-.070, .958, .024)): buckle(front(x, z, off), front(x, z, off + .01) - front(x, z, off), (0, 0, 1), .017, .014, onbody, .0034)
for x in (-.085, -.055, .050, .085): box(front(x, 1.042, .0175), (.010, .006, .040), "dleather", onbody)
WHOLE = False
for name, pts in HANGING.items():
    w = follow(name, [U(p) for p in pts]); w.region = hipw.region
    strap([(U(p), U((0, 1 if p[1] > 0 else -1, 0))) for p in pts], .013, "leather", w)
    WHOLE = True; e_ = U(pts[-1]); box(e_ + U((0, 0, .006)), (.028, .010, .020), "gold", w); WHOLE = False
def pouch(name, size, weight):
    """A bag with a flap, a strap over it and a gilt badge."""
    a, z = POUCH[name]; turn_ = facing(a); c = around(z - .045, a, .040); w_, d, h = size; n = 12 if LOW else 20
    ring_ = lambda k, zz, y=0: [c + turn_ @ U((math.copysign(abs(math.cos(q)) ** .45, math.cos(q)) * w_ / 2 * k, math.copysign(abs(math.sin(q)) ** .45, math.sin(q)) * d / 2 * k + y, zz)) for q in np.linspace(0, math.tau, n, False)]
    first = len(V); loft([ring_(.82, -h / 2), ring_(1, -h * .42), ring_(1, h * .30), ring_(.95, h * .44)], "leather", weight); tone(first, [n] * 4, lambda i, u: (.22, .42, .55, .6)[i] + .2 * bump(u, .80, .08))
    first = len(V); loft([ring_(1.10, h * .06, -.002), ring_(1.13, h * .10, -.002), ring_(1.10, h * .44), ring_(.88, h * .54)], "dleather", weight); tone(first, [n] * 4, lambda i, u: (.3, .55, .7, .8)[i])
    WHOLE_ = WHOLE; globals()["WHOLE"] = True
    box(c + turn_ @ U((0, -d * .62, h * .10)), (w_ * .18, .008, h * .60), "leather", weight, turn_)
    spark(c + turn_ @ U((0, -d * .74, -h * .02)), turn_ @ U((0, -1, 0)), .014, .004, "steel", weight, 4, .0, .4); globals()["WHOLE"] = WHOLE_
    for dx in (-.3, .3): tube([c + turn_ @ U((w_ * dx, -.004, h * .5)), around(z + .030, a + dx * .25, .020)], .0055, "leather", weight, sides=4)
pouch("Pouch_R", (.072, .044, .112), fixed({"Pouch_R": 1})); pouch("Pouch_L", (.062, .040, .092), fixed({"Pouch_L": 1})); pouch("Pouch_B", (.058, .036, .082), fixed({"Pouch_B": 1}))

# ---------------------------------------------------------------- coat: cream tabard in front, red under it at the sides, long split tails behind
def coat_w(a, v):
    x = (a % math.tau) / math.tau * CHAINS; c0 = int(math.floor(x)) % CHAINS; f = x - math.floor(x); t = max(0, v) * ROWS - .15; i = max(0, min(ROWS - 2, math.floor(t))); y = min(1, max(0, t - i)); w = {}
    for c, p in ((c0, 1 - f), ((c0 + 1) % CHAINS, f)):
        for r, q in ((i, 1 - y), (i + 1, y)): w[f"Cloth_Skirt_{c}_{r}"] = w.get(f"Cloth_Skirt_{c}_{r}", 0) + p * q
    own = step(.0, .20, v); top = pelvis(tuple(coat(a, v)))
    out = {n: x_ * (1 - own) for n, x_ in top.items()}
    for n, x_ in w.items(): out[n] = out.get(n, 0) + x_ * own
    return best4(out)
def small_coat(p):
    a, b = small_trunk(U((0, 0, TOP))).z, small_leg(U((.09, 0, .40))).z; return U((p.x * .97, .012 + (p.y - .012) * .96, a + (b - a) * (TOP - p.z) / (TOP - .40)))
def panel(a0, a1, colour, off, cols, low=None, trim=.012, light=None):
    """A flap of the coat from angle a0 to a1 (degrees), with a gilt border down both sides and along the hem."""
    R = 12 if LOW else 24; vs = np.linspace(0, 1, R); us = np.linspace(0, 1, cols)
    def at(u, v): a = deg(a0 + (a1 - a0) * u); return coat(a, v, off + .006 * math.sin(u * math.pi * 3) * v, low(u) if low else None), a
    g = [[at(u, v) for u in us] for v in vs]; flat = [x for r in g for x in r]
    def put(points, ties, colour_, thick, light_=None):
        it = iter(ties); w = lambda p: next(it); w.region = small_coat; first = len(V); n_, m_ = len(points), len(points[0])
        grid = points; pts = [p for r in grid for p in r] + [p - U((p.x, p.y, 0)).normalized() * thick for r in grid for p in r]; o = n_ * m_; f = []
        for i in range(n_ - 1):
            for j in range(m_ - 1): q = (i * m_ + j, i * m_ + j + 1, (i + 1) * m_ + j + 1, (i + 1) * m_ + j); f += [q, tuple(o + k for k in reversed(q))]
        rim = [j for j in range(m_)] + [i * m_ + m_ - 1 for i in range(1, n_)] + [(n_ - 1) * m_ + j for j in range(m_ - 2, -1, -1)] + [i * m_ for i in range(n_ - 2, 0, -1)]
        f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; add(pts, f, colour_, w)
        if light_ and len(V) > first: TONE.update({first + i: max(0, min(1, x)) for i, x in enumerate(light_)})
    lit = [(light or (lambda u, v: .55 + .20 * math.cos(u * math.pi * 5) * min(1, v * 2) - .25 * max(0, 1 - 6 * v)))(u, v) for v in vs for u in us]
    put([[p for p, a in r] for r in g], [coat_w(a, vs[i]) for _ in range(2) for i, r in enumerate(g) for p, a in r], colour, .0045, lit + [.25] * len(lit))
    # the border: a flat band of gold laid on the flap
    du = .085 * min(1, 40 / abs(a1 - a0)); dv = .040
    for ua, ub, va, vb in ((0, du, 0, 1), (1 - du, 1, 0, 1), (du, 1 - du, 1 - dv, 1)):
        U_ = np.linspace(ua, ub, 2 if vb - va > .5 else cols); V_ = np.linspace(va, vb, R if vb - va > .5 else 2); gg = [[at(u, v) for u in U_] for v in V_]
        put([[p + U((p.x, p.y, 0)).normalized() * .0022 for p, a in r] for r in gg], [coat_w(a, v) for _ in range(2) for v, r in zip(V_, gg) for p, a in r], "gold", .002)
point = lambda mid, ends: (lambda u: mid + (ends - mid) * abs(2 * u - 1) ** 1.6)
panel(-19, 19, "cream", .012, 7 if LOW else 11, point(.385, .430))          # tabard
panel(-72, -14, "red", .002, 7 if LOW else 13, lambda u: .62 - .12 * step(.3, 1, u)); panel(14, 72, "red", .002, 7 if LOW else 13, lambda u: .50 + .12 * step(.0, .7, u))
panel(96, 178, "cream", .012, 9 if LOW else 17, lambda u: .60 - .21 * step(.0, .85, u)); panel(182, 264, "cream", .012, 9 if LOW else 17, lambda u: .39 + .21 * step(.15, 1, u))
panel(92, 128, "red", .002, 5 if LOW else 7, lambda u: .66 - .16 * u); panel(232, 268, "red", .002, 5 if LOW else 7, lambda u: .50 + .16 * u)

# ---------------------------------------------------------------- legs: wide dark trousers to under the knee, a strap there, greaves, knee plate, pointed steel shoes
LN = 18 if LOW else 30; A = np.linspace(-math.pi, math.pi, LN, False)
def centre(z): return float(np.interp(z, heights, table[:, 0])), float(np.interp(z, heights, table[:, 1])), float(np.interp(z, heights, table[:, 2])), float(np.interp(z, heights, table[:, 3]))
def limb(s, z, a, off=0): x, y, rx, ry = centre(z); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
# seat of the trousers
loft([[around(z, a, -.004) for a in ANGLES] for z in np.linspace(.99, .815, 8 if LOW else 14)], "trouser", pelvis)
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg")
    legw = lambda p, f=w: pelvis(p) if p[2] > .80 else f(p); legw.region = "pelvis"
    def hoop(z, x, rx, ry, y=.006, wr=0): return [U((s * (x + (rx + wr * math.sin(5 * a + 30 * z)) * math.sin(a)), y - (ry + wr * math.cos(4 * a + 26 * z)) * math.cos(a), z)) for a in A]
    spec = ((.90, .064, .066, .086), (.84, .076, .078, .096), (.76, .082, .082, .090), (.68, .084, .082, .088), (.60, .086, .081, .084), (.54, .088, .082, .084), (.50, .086, .074, .076), (.465, .081, .052, .056), (.452, .081, .044, .048))
    hoops = [hoop(z, x, rx, ry, .006, .004 if .46 < z < .80 else 0) for z, x, rx, ry in spec]; first = len(V); loft(hoops, "trouser", legw); tone(first, [LN] * len(hoops), lambda i, u: .44 + .20 * math.cos(5 * math.tau * u + 30 * spec[i][0]) + .16 * bump((u + .5) % 1, .60, .09) - .2 * bump(spec[i][0], .48, .025))
    # the strap under the knee
    first = len(V); loft([[limb(s, z, a, o) for a in A] for z, o in ((.462, .004), (.462, .016), (.428, .015), (.428, .003))], "leather", shin); tone(first, [LN] * 4, lambda i, u: .45 + .35 * bump((u + .5) % 1, .58, .07))
    WHOLE = True; p = limb(s, .445, deg(70), .018); buckle(p, p - limb(s, .445, deg(70), 0), (0, 0, 1), .012, .012, shin); WHOLE = False
    # greave: from the knee to the ankle, its top drawn to a point over the knee, a ridge down the front
    top = lambda a: .428 + .062 * bump(turned(a), 0, .55)
    T_ = np.linspace(0, 1, 10 if LOW else 22); rows = [[limb(s, top(a) + (.110 - top(a)) * t, a, .012 + .004 * bump(t, .28, .22) - .004 * t + .005 * bump(turned(a), 0, .22)) for a in A] for t in T_]
    first = len(V); loft([[limb(s, top(a), a, .002) for a in A]] + rows + [[limb(s, .108, a, .0) for a in A]], "steel", shin); tone(first, [LN] * (len(T_) + 2), lambda i, u: .46 + .44 * bump((u + .5) % 1, .57, .050) - .18 * bump((u + .5) % 1, .38, .07) + .14 * bump((u + .5) % 1, .74, .04))
    edge([limb(s, top(a), a, .0135 + .005 * bump(turned(a), 0, .22)) for a in A], .0034, "steel", shin, True)
    edge([limb(s, z, 0, .0215) for z in np.linspace(.47, .15, 8)], .0032, "iron", shin)
    edge([limb(s, .150 + .004 * math.cos(a), a, .0105) for a in A], .0036, "iron", shin, True)
    WHOLE = True; ball(limb(s, .448, 0, .010), (.040, .022, .044), "steel", shin, n=12, m=7); rivet(limb(s, .452, 0, .031), shin, .0065, "iron"); WHOLE = False
    # shoe: pointed steel with overlapping plates
    X = centre(.12)[0]; fw = lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1]))
    shoe = [(.074, .020, .012, .080), (.062, .034, .004, .110), (.030, .040, .004, .140), (-.010, .041, .004, .128), (-.050, .045, .004, .092), (-.090, .044, .004, .068), (-.125, .033, .004, .052), (-.155, .018, .006, .038), (-.178, .004, .012, .024)]
    n = 12 if LOW else 20
    def hoop2(y, half, z0, z1): c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .75, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .75, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    first = len(V); loft([hoop2(*r) for r in shoe], "steel", fw); tone(first, [n] * len(shoe), lambda i, u: .40 + .30 * math.sin(math.tau * u) + .12 * (i % 2))
    for y in (-.030, -.062, -.094): r = [q for q in shoe]; g_ = [float(np.interp(-y, [-q[0] for q in shoe], [q[j] for q in shoe])) for j in (1, 2, 3)]; edge(hoop2(y, g_[0] + .0015, g_[1], g_[2] + .0015), .0030, "iron", fw, True)
    edge([U((s * X + x, y, .006)) for x, y in [(-.040, .060), (-.044, -.04), (-.040, -.11), (-.006, -.176), (.006, -.176), (.040, -.11), (.044, -.04), (.040, .060)]], .0050, "iron", fw)

# ---------------------------------------------------------------- hair: short, red, spiky
def edge2(az): return deg(float(np.interp(abs(math.degrees(turned(az))), [0, 35, 58, 72, 90, 104, 125, 180], [46, 42, 26, -4, 12, -10, -30, -40])))
n_ = 36 if LOW else 56; A = np.linspace(-math.pi, math.pi, n_, False); first = len(V); ups = np.linspace(0, 1, 8 if LOW else 14)
loft([[skull(az, edge2(az), -.012) for az in A]] + [[skull(az, edge2(az) + (deg(87) - edge2(az)) * t, .006) for az in A] for t in ups], "hair", HEADW, "HAIR"); tone(first, [n_] * (len(ups) + 1), lambda i, u: .34 + .2 * bump(i / len(ups), .6, .14) + .08 * math.cos(9 * math.tau * u)); TONE.update({first + n_ * (len(ups) + 1) + i: .34 for i in range(2)})
def tuft_w(name, pts):
    f = follow(f"Hair_lock_{name}", [U(p) for p in eased(pts, 4)])
    def w(p):
        d = (U(p) - MID).length - SIZE.x; own = step(.008, .040, d); q = {n: v * own for n, v in f(p).items()}; q["J_Bip_C_Head"] = 1 - own; return best4(q)
    w.region = None; return w
for name, (pts, wide) in TUFTS.items():
    w = tuft_w(name, pts); shape = lambda u: min(1, .50 + 2.2 * u) * (1 - .97 * max(0, (u - .38) / .62) ** 1.25); n = 12 if LOW else 20
    fringe = name.startswith("front")
    first = len(V); lock(pts, wide, "hair", .40 if fringe else .46, w, shape=shape, n=n); i = len(name) + ord(name[-1])
    shade(first, n, 8, lambda u, g: max(0, .46 + .42 * bump(u, .42, .11) * (math.sin(g) > .2) - .30 * max(0, math.cos(g)) ** 1.3 + .08 * math.sin(i * 1.7) + .08 * u))
    if not LOW:          # a thinner blade beside every tuft, so that the edges are broken
        side = [p + U((0, 0, .004)) + (p - MID).cross(U((0, 0, 1))).normalized() * wide * .75 * min(1, t * 1.6) for t, p in zip(np.linspace(0, 1, len(pts)), pts)]; side[-1] = side[-1].lerp(side[-2], .25)
        first = len(V); lock(side, wide * .42, "hair", .40, w, shape=shape, n=n); shade(first, n, 8, lambda u, g: max(0, .52 - .28 * max(0, math.cos(g)) + .10 * u))

# ---------------------------------------------------------------- the greatsword in the right fist (owner, 31 December 2026): blade to the front, guard up and down
grip = HELD["grip"]; kw = fixed({"Greatsword": 1}); WHOLE = True
at_ = lambda t, up=0, x=0: grip + U((x, -t, up))
GUARD, TIP, POMMEL = .095, 1.130, -.190
TT = np.r_[np.linspace(GUARD + .006, TIP - .180, 10 if LOW else 24), np.linspace(TIP - .150, TIP, 7)]; k0, first = len(C), len(V); rings = []
for t in TT:
    hi = float(np.interp(t, [GUARD, TIP - .17, TIP - .06, TIP], [.064, .052, .030, .0008])); th = .0095 * (1 if t < TIP - .17 else max(.1, (TIP - t) / .17))
    rings.append([at_(t, hi, 0), at_(t, hi * .45, th * .8), at_(t, 0, th * .45), at_(t, -hi * .45, th * .8), at_(t, -hi, 0), at_(t, -hi * .45, -th * .8), at_(t, 0, -th * .45), at_(t, hi * .45, -th * .8)])
loft(rings, "blade", kw)
for i in range(k0, len(C)): S[i] = False
tone(first, [8] * len(TT), lambda i, u: (.95, .74, .30, .52, .90, .66, .26, .44)[round(u * 8) % 8])
def across(t, rx, rz, m=10): return [at_(t) + U((math.cos(g) * rx, 0, math.sin(g) * rz)) for g in np.linspace(0, math.tau, m, False)]
# crossguard: a bar that thickens to its ends, a little bent towards the blade
m = 10; bar = [(q, .017 + .008 * abs(q) ** 3, .014 + .006 * abs(q) ** 3) for q in np.linspace(-1, 1, 11)]
first = len(V); loft([[at_(GUARD + .026 * q * q, q * .170) + U((math.cos(g) * a, -math.sin(g) * b, 0)) for g in np.linspace(0, math.tau, m, False)] for q, a, b in bar], "steel", kw); tone(first, [m] * len(bar), lambda i, u: .45 + .4 * bump(u, .1, .1))
loft([across(t, a, b) for t, a, b in ((GUARD - .024, .018, .026), (GUARD, .024, .048), (GUARD + .052, .012, .020))], "steel", kw)
m = 10 if LOW else 16; h_ = np.linspace(GUARD - .012, POMMEL + .014, 10 if LOW else 30); first = len(V); loft([across(t, .0125 + .0012 * (i % 2), .0155 + .0012 * (i % 2), m) for i, t in enumerate(h_)], "dleather", kw); tone(first, [m] * len(h_), lambda i, u: .32 + .34 * (i % 2) + .2 * bump(u, .25, .1))
for t0, t1 in ((GUARD - .012, GUARD - .024), (POMMEL + .022, POMMEL + .008)): loft([across(t0, .0150, .0190), across(t1, .0150, .0190)], "steel", kw)
loft([across(t, a, b) for t, a, b in ((POMMEL + .012, .017, .020), (POMMEL, .031, .036), (POMMEL - .022, .028, .033), (POMMEL - .038, .012, .015))], "steel", kw)
rivet(at_(GUARD, 0, .019), kw, .006, "iron"); rivet(at_(GUARD, 0, -.019), kw, .006, "iron")

# ---------------------------------------------------------------- the round shield on the left arm, made small beside the greatsword: planks, iron rim with rivets, boss; strap and steel grip behind
C_ = HELD["shield"]; sw = fixed({"Shield": 1}); R_ = .235; SMALL_ = .74; shield_first = len(V); m = 28 if LOW else 48
def disc(r, z): return [C_ + U((r * math.cos(g), r * math.sin(g), z)) for g in np.linspace(0, math.tau, m, False)]
dome = lambda r: .030 * (1 - (r / R_) ** 2)
first = len(V); loft([disc(r, dome(r) + .006) for r in (.020, .070, .125, .180, R_ - .012)] + [disc(r, dome(r) - .010) for r in (R_ - .012, .180, .125, .070, .020)], "wood", sw)
tone(first, [m] * 10, lambda i, u: (.55 if i < 5 else .58) + .20 * bump(u, .30, .12) - .10 * (i == 4))
for x in (-.150, -.075, 0, .075, .150):          # the seams of the planks, on both faces
    h = math.sqrt((R_ - .016) ** 2 - x * x)
    for z, sgn in ((.0062, 1), (-.0102, -1)): tube([C_ + U((x, y, dome(math.hypot(x, y)) + z + .001 * sgn)) for y in np.linspace(-h, h, 7)], .0030, "dleather", sw, sides=4)
hoop_ = [disc(R_ - .024, .004), disc(R_ - .022, .017), disc(R_ - .004, .015), disc(R_ + .004, .002), disc(R_ - .002, -.014), disc(R_ - .022, -.015), disc(R_ - .024, -.004)]; first = len(V); add([p for r in hoop_ for p in r], [(a * m + i, a * m + (i + 1) % m, (a + 1) % 7 * m + (i + 1) % m, (a + 1) % 7 * m + i) for a in range(7) for i in range(m)], "iron", sw); tone(first, [m] * 7, lambda i, u: (.3, .66, .74, .56, .36, .5, .3)[i] + .26 * bump(u, .32, .08) + .16 * bump(u, .82, .08))
for i in range(12):
    g = math.tau * (i + .5) / 12; p = C_ + U((math.cos(g) * (R_ - .013), math.sin(g) * (R_ - .013), 0)); rivet(p + U((0, 0, .019)), sw, .0075, "steel"); rivet(p + U((0, 0, -.017)), sw, .0060, "steel")
first = len(V); loft([disc(r, z) for r, z in ((.066, dome(.066) + .006), (.064, dome(.064) + .015), (.046, dome(.046) + .017), (.040, .052), (.022, .066), (.004, .070))], "steel", sw); tone(first, [m] * 6, lambda i, u: (.4, .68, .42, .55, .74, .8)[i] + .2 * bump(u, .34, .09))
for i in range(6): g = math.tau * i / 6; rivet(C_ + U((math.cos(g) * .055, math.sin(g) * .055, dome(.055) + .017)), sw, .0055, "iron")
V[shield_first:] = [C_ + (Vector(v) - C_) * SMALL_ for v in V[shield_first:]]
# the grip behind: a steel bar through the fist on two posts, and a leather strap for the forearm
f_ = HELD["fist"]; bar_ = [U((f_.x, f_.y - .075, C_.z + .006)), U((f_.x, f_.y - .058, f_.z)), U((f_.x, f_.y + .058, f_.z)), U((f_.x, f_.y + .075, C_.z + .006))]
tube(bar_, .0095, "steel", sw, sides=8)
sx = C_.x - .075; tube([U((sx, C_.y - .085, C_.z + .004)), U((sx, C_.y - .050, C_.z - .100)), U((sx, C_.y + .050, C_.z - .100)), U((sx, C_.y + .085, C_.z + .004))], .0105, "leather", sw, sides=6)
for x in (f_.x, sx):
    for dy in (-.072, .072): box(U((x, C_.y + dy, C_.z - .004)), (.034, .030, .008), "dleather", sw); rivet(U((x, C_.y + dy, C_.z - .011)), sw, .0055, "steel")
WHOLE = False
