"""isveig_parts.py: clothes, hair, horns, dragon tail and ice axes of Isveig. Run by make_isveig.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Heights of the grown body: chin 1.44, collar 1.42, opening over the chest 1.33 to 1.285, waist 1.06, shorts 1.03 to .745, boots up to .385."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 48 if LOW else 88; ANGLES = np.linspace(0, math.tau, ROUND, False); D = math.degrees
def follow(name, pts):
    """Tied to a chain in any direction: every point follows the two nearest pieces."""
    q = np.array([tuple(p) for p in pts], float); d = q[1:] - q[:-1]; n = len(d)
    def f(p):
        t = np.clip(((np.array(tuple(p)) - q[:-1]) * d).sum(1) / (d * d).sum(1), 0, 1); i = int(np.argmin(np.linalg.norm(q[:-1] + d * t[:, None] - np.array(tuple(p)), axis=1))); x = i + float(t[i]) - .5; a = max(0, min(n - 1, math.floor(x))); u = min(1, max(0, x - a)); b = min(a + 1, n - 1); w = {f"{name}_{a}": 1 - u}; w[f"{name}_{b}"] = w.get(f"{name}_{b}", 0) + u; return w
    f.region = None; return f
def fixed(w): f = lambda p: w; f.region = None; return f
def link(c, way, flat, long_, wide, r, colour, weight, n=None):
    """One link of a chain. way: along the chain, flat: across it, in the plane of the link."""
    n = n or (8 if LOW else 14); c, way = U(c), U(way).normalized(); flat = U(flat); flat = (flat - way * flat.dot(way)).normalized(); pts = []
    for a in np.linspace(0, math.tau, n, False): s, k = math.sin(a), math.cos(a); pts.append(c + way * (k * wide + math.copysign(max(0, long_ - wide), k) * min(1, abs(k) * 3)) + flat * s * wide)
    first = len(V); tube(pts, r, colour, weight, sides=4 if LOW else 6, closed=True); m = (len(V) - first) // len(pts)
    if m: tone(first, [m] * len(pts), lambda i, u: .52 + .40 * math.cos(math.tau * u + .8))
def crystal(top, tip, r, colour, weight, sides=6, waist=.30, turn_=0):
    """A cut crystal with a point at both ends; flat faces."""
    top, tip = U(top), U(tip); d = (tip - top).normalized(); a = d.cross(U((.2, 1, .1))).normalized(); b = d.cross(a); mid = top.lerp(tip, waist); ring_ = [mid + (a * math.cos(turn_ + math.tau * i / sides) + b * math.sin(turn_ + math.tau * i / sides)) * r for i in range(sides)]; first = len(V)
    add(ring_ + [top, tip], [(i, (i + 1) % sides, sides) for i in range(sides)] + [((i + 1) % sides, i, sides + 1) for i in range(sides)], colour, weight, smooth=False)
    if len(V) > first: TONE.update({first + i: x for i, x in enumerate([(1, .15, .75, .10, .90, .30)[i % 6] for i in range(sides)] + [.70, .45])})

# ---------------------------------------------------------------- trunk: skin, over it the blue bodice with a bare back, cut away round the shoulders
loft([[around(z, a, -.003) for a in ANGLES] for z in (np.linspace(1.02, 1.385, 16) if LOW else np.linspace(1.02, 1.385, 32))], "skin", trunk, "SKIN")
TOPA = lambda a: float(np.interp(abs(D((a + math.pi) % math.tau - math.pi)), [0, 21, 32, 44, 57, 74, 95, 120, 150, 180], [1.380, 1.380, 1.348, 1.312, 1.279, 1.250, 1.226, 1.200, 1.180, 1.176]))
LOWA = lambda a: float(np.interp(abs(D((a + math.pi) % math.tau - math.pi)), [0, 12, 30, 60, 90, 130, 168, 180], [.930, .944, .976, 1.008, 1.018, 1.000, .966, .956]))
CREASE = [((.030, 1.215), (.022, 1.10), .008, .6), ((.070, 1.205), (.050, 1.09), .008, .8), ((.095, 1.08), (.030, 1.045), .007, .8), ((.100, 1.055), (.045, 1.020), .007, .7), ((.118, 1.215), (.092, 1.135), .008, .7)]
def creases(x, z):
    h = 0
    for (x0, z0), (x1, z1), wide, high in CREASE:
        dx, dz = x1 - x0, z1 - z0; n = math.hypot(dx, dz); t = ((abs(x) - x0) * dx + (z - z0) * dz) / n / n; d_ = ((abs(x) - x0) * dz - (z - z0) * dx) / n
        if -.15 < t < 1.15: h += high * math.sin(math.pi * min(1, max(0, (t + .15) / 1.3))) ** .8 * (math.exp(-(d_ / wide) ** 2) - .85 * math.exp(-((d_ - 1.7 * wide) / wide) ** 2))
    return max(-1, min(1, h))
def onbody(p): return pelvis(p) if p[2] < 1.0 else trunk(p)
onbody.region = "trunk"
def shell(top, low, off, colour, weight, rows, light=None, thick=.006):
    """A closed layer round the trunk between two edges that rise and fall."""
    T_ = np.linspace(0, 1, rows); at = lambda a, t, o: around(top(a) + (low(a) - top(a)) * t, a, o); r = [[at(a, t, off + (.0022 * creases(around(1.1, a).x, top(a) + (low(a) - top(a)) * t) if light else 0)) for a in ANGLES] for t in T_] + [[at(a, t, off - thick) for a in ANGLES] for t in T_[::-1]]
    k, n = len(r), ROUND; first = len(V); add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, weight)
    if light and len(V) > first:
        for i, t in enumerate(T_):
            for j, a in enumerate(ANGLES): z = top(a) + (low(a) - top(a)) * t; TONE[first + i * n + j] = max(0, min(1, light(around(z, a).x, z, a)))
shell(TOPA, LOWA, .0045, "blue", onbody, 14 if LOW else 34, lambda x, z, a: .54 + .34 * creases(x, z) - .22 * math.exp(-((z - 1.165) / .030) ** 2) * max(0, math.cos(a)) + .16 * math.exp(-((z - 1.225) / .026) ** 2) * max(0, math.cos(a)) - .16 * step(.6, 1.6, abs((a + math.pi) % math.tau - math.pi)))
hem = lambda edge, r, colour, off=.0050, w=onbody: tube([around(edge(a), a, off) for a in ANGLES], r, colour, w, sides=5, closed=True)
hem(TOPA, .0034, "trim"); hem(LOWA, .0032, "trim")
# the opening: small and high, a field of skin with a dark cord round it, and from it a cord to each arm hole
OPEN = [(0, 1.330), (.036, 1.306), (0, 1.284), (-.036, 1.306)]
rim = [front(x, z, .0062) for (x0, z0), (x1, z1) in zip(OPEN, OPEN[1:] + OPEN[:1]) for t in (0, .33, .67) for x, z in [(x0 + (x1 - x0) * t, z0 + (z1 - z0) * t)]]; mid_ = front(0, 1.307, .0066); low_ = [p + (U((0, .02, 1.307)) - U((0, 0, p.z - 1.307)) - p).normalized() * .004 for p in rim]; n_ = len(rim)
add(rim + low_ + [mid_, mid_ + U((0, .005, 0))], [(i, (i + 1) % n_, 2 * n_) for i in range(n_)] + [((i + 1) % n_, i, n_ + i, n_ + (i + 1) % n_) for i in range(n_)] + [(n_ + (i + 1) % n_, n_ + i, 2 * n_ + 1) for i in range(n_)], "skin", trunk, "SKIN"); tube(rim, .0038, "trim", trunk, sides=5, closed=True)
for s in (1, -1): tube([front(s * x, z, .0055) for x, z in ((.036, 1.306), (.060, 1.294), (.080, 1.2895), (.0925, 1.2885))], .0034, "trim", trunk, sides=5)
if not LOW: tube([front(0, z, .0046) for z in np.linspace(1.262, .955, 14)], .0008, "blue", onbody, sides=4)

# collar: blue up to a band of dark steel, a cut drop of steel in front
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
A = np.linspace(0, math.tau, 24 if LOW else 40, False)
bands([[around(1.366, a, .0045) for a in A], [around(1.366, a, .0045).lerp(neck(1.397, .0560, a), .62) for a in A]] + [[neck(z, r, a) for a in A] for z, r in ((1.397, .0555), (1.400, .0575), (1.419, .0575), (1.422, .0550), (1.422, .0500), (1.38, .050))], ["blue", "blue", "trim", "trim", "steel", "trim", "trim"], trunk)
WHOLE = True; drop = neck(1.398, .0625, 0); crystal(drop, drop + U((0, -.012, -.048)), .0115, "steel", trunk, 4, .42); WHOLE = False

# ---------------------------------------------------------------- arms: bare, a bandage on her left upper arm, dark marks on both forearms
def arm_ring(s, x, off=0, n=20 if LOW else 28):
    y0, z0 = .022, float(np.interp(x, [.06, .085, .105, .125, .155], [1.312, 1.318, 1.322, 1.326, 1.329])); hill = lambda mid, wide: math.exp(-((x - mid) / wide) ** 2)
    ry = float(np.interp(x, [.06, .085, .105, .125, .155, .185, .21, .26, .31, .35, .39, .43, .47], [.038, .0395, .0400, .0390, .0355, .0335, .0350, .0335, .0305, .0295, .0320, .0320, .0300])); rz = ry - float(np.interp(x, [.06, .105, .155, .3], [.004, .002, .001, .001]))
    t = step(.40, .47, x); yw, zw, rw, qw = (float(np.interp(x, WRISTX, WRIST[:, k])) for k in range(4)); y0, z0, ry, rz = y0 + (yw - y0) * t, z0 + (zw - z0) * t, ry + (rw + .0006 - .0024 * step(.515, .556, x) - ry) * t, rz + (qw + .0006 - .0024 * step(.515, .556, x) - rz) * t; out = []
    for a in np.linspace(0, math.tau, n, False):
        b, u = math.cos(a), math.sin(a); r = off + .0045 * hill(.128, .033) * (.55 + .45 * max(0, u)) + .0070 * hill(.272, .040) * max(0, -b) ** 1.3 + .0070 * hill(.252, .046) * max(0, b * .8 - u * .35) - .0022 * hill(.188, .014) * (1 - .4 * max(0, -u)); out.append(U((s * x, y0 + (ry + r) * b, z0 + (rz + r) * u)))
    return out
def on_arm(s, x, a, off):
    r = arm_ring(s, x, off, 36); t = (a % math.tau) / math.tau * 36; i = int(t); return r[i % 36].lerp(r[(i + 1) % 36], t - i)
AX = (.060, .092, .118, .144, .170, .196, .224, .256, .288, .320, .352, .385, .42, .46, .50, .535, .556) if LOW else (*np.linspace(.060, .24, 16), *np.linspace(.255, .556, 21))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); loft([arm_ring(s, x) for x in AX], "skin", w, "SKIN")
    if s > 0:                                            # wound cloth: turns that lie over each other, a dark gap between
        first = len(V); n = 13 if LOW else 33; T_ = np.linspace(0, 1, n); lies = lambda t, a: (t * 4 + .28 * math.sin(a)) % 1; B = np.linspace(0, math.tau, 20 if LOW else 28, False)
        loft([[on_arm(s, .196 + .078 * t, a, .0035 + .0035 * (1 - lies(t, a)) ** .7) for a in B] for t in T_], "band", w)
        tone(first, [len(B)] * n, lambda i, u: .66 - .66 * step(.62, .95, lies(T_[i], math.tau * u)) + .14 * step(.3, 0, lies(T_[i], math.tau * u)))
    WHOLE = True                                         # three strokes round the outer side, one on the back of the wrist
    for x0, x1, a0, a1, wide in ((.420, .462, 2.75, .75, .0085), (.448, .490, 2.55, .85, .0080), (.476, .512, 2.35, 1.00, .0070)):
        g = [[on_arm(s, x0 + (x1 - x0) * t + q * wide * math.sin(math.pi * min(1, .04 + .96 * t)) ** .7, a0 + (a1 - a0) * t, .0012) for q in (-1, 0, 1)] for t in np.linspace(0, 1, 6 if LOW else 11)]; slab(g, .0030, "trim", w)
    WHOLE = False

# ---------------------------------------------------------------- shorts up to the waist; her right leg covered down into the boot, her left bare from the middle of the thigh
FOLD = lambda x, z: math.sin(38 * z + 26 * abs(x)) * math.exp(-((z - .865) / .045) ** 2)
ZS = np.linspace(1.030, .830, 12 if LOW else 24); first = len(V); loft([[around(z, a, .0010 + .0016 * FOLD(around(z, a).x, z)) for a in ANGLES] for z in ZS], "legging", pelvis); tone(first, [ROUND] * len(ZS), lambda i, u: .46 + .20 * FOLD(around(ZS[i], math.tau * u).x, ZS[i]) + .16 * math.exp(-((abs(math.sin(math.tau * u)) - .75) / .18) ** 2))
def limb(s, z, a, off=0): x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg"); A = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
    def hoop(z, x, rx, ry, off=0): return [U((s * (x + (rx + off) * math.sin(a)), .002 - (ry + off) * math.cos(a), z)) for a in A]
    legw = lambda p, f=w: pelvis(p) if p[2] > .80 else f(p); legw.region = "pelvis"
    loft([hoop(*r) for r in ((.90, .066, .070, .086), (.85, .077, .072, .096), (.82, .080, .075, .097), (.79, .083, .077, .095))] + [limb_ for limb_ in [[limb(s, z, a, .0055) for a in A] for z in (.77, .755, .742)]] + [[limb(s, .742, a, -.004) for a in A]], "legging", legw)
    if s > 0: tube([limb(s, .7425, a, .0050) for a in A], .0034, "trim", w, sides=5, closed=True)
    zs = np.linspace(.785, .345, 14 if LOW else 26)
    if LOW or s < 0:
        first = len(V); off = .0030 if s < 0 else 0; loft([[limb(s, z, a, off) for a in A] for z in zs], "legging" if s < 0 else "skin", w, "CLOTH" if s < 0 else "SKIN")
        if s < 0: tone(first, [len(A)] * len(zs), lambda i, u: .44 + .34 * math.exp(-((((u + .5) % 1 - .60) / .07) ** 2)) - .16 * math.exp(-((zs[i] - .487) / .02) ** 2))

    # boot: smooth, up under the knee, a turned edge with a pointed line in front, a low heel
    top_ = lambda a: .385 + .006 * math.cos(a); BT = np.linspace(0, 1, 9 if LOW else 16); first = len(V)
    loft([[limb(s, top_(a) - .010, a, .001) for a in A]] + [[limb(s, top_(a) + (.105 - top_(a)) * t, a, .0095 - .0035 * t + .0020 * math.exp(-((t - .93) / .05) ** 2)) for a in A] for t in BT] + [[limb(s, .100, a, .001) for a in A]], "boot", shin)
    tone(first, [len(A)] * (len(BT) + 2), lambda i, u: .42 + .40 * math.exp(-((((u + .5) % 1 - .58) / .055) ** 2)) - .22 * math.exp(-((i - 1) / 1.4) ** 2) - .2 * math.exp(-((i - len(BT) * .92) / 1.2) ** 2))
    tube([limb(s, top_(a), a, .0085) for a in A], .0040, "trim", shin, sides=5, closed=True)
    for d_, r in ((.026, .0026), (.040, .0024)): tube([limb(s, top_(a) - d_ - .052 * max(0, math.cos(a)) ** 6, a, .0098) for a in A], r if not LOW else .0030, "trim", shin, sides=4, closed=True)
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1]))
    shoe = [(.080, .017, .062, .118), (.074, .029, .054, .148), (.050, .0345, .050, .172), (.015, .0350, .045, .166), (-.018, .0335, .036, .134), (-.050, .0340, .026, .100), (-.085, .0350, .020, .080), (-.116, .0300, .018, .064), (-.137, .0205, .018, .050), (-.147, .009, .022, .040)]
    def hoop2(y, half, z0, z1, n=12 if LOW else 18): c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .75, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .75, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    YS = [r[0] for r in shoe] if LOW else np.r_[np.linspace(.080, .050, 5), np.linspace(.035, -.105, 13), np.linspace(-.118, -.147, 5)]; grab = lambda y: [float(np.interp(-y, [-r[0] for r in shoe], [r[j] for r in shoe])) for j in (1, 2, 3)]
    first = len(V); loft([hoop2(y, *grab(y)) for y in YS], "boot", fw); m_ = 12 if LOW else 18; tone(first, [m_] * len(YS), lambda i, u: .42 + .26 * math.sin(math.tau * u) + .10 * math.exp(-((YS[i] + .10) / .02) ** 2))
    def sole(ys, z0, z1): o = [(y, .0035 + grab(y)[0]) for y in ys]; path = [(s * X + h, y) for y, h in o] + [(s * X - h, y) for y, h in reversed(o)]; loft([[U((x, y, z)) for x, y in path] for z in (z0, (z0 + z1) / 2, z1)], "trim", fw)
    sole((-.149, -.142, -.128, -.10, -.07, -.04, -.018), 0, .026); sole((.022, .045, .066, .080), 0, .062); sole((-.03, 0, .03), .030, .052)

# ---------------------------------------------------------------- the cloth: laid round her right hip in folds, from there it hangs behind the leg
def small_sash(p):
    a, b = small_trunk(U((0, 0, SASHTOP))).z, small_leg(U((.09, 0, .30))).z; return U((p.x * .96, .012 + (p.y - .012) * .96, a + (b - a) * (SASHTOP - p.z) / (SASHTOP - .30)))
tie_sash = hang("Skirt", SASHU, 3)
def on_sash(u, v, p):
    own = step(.02, .26, v); w = {n: x * (1 - own) for n, x in pelvis((p.x, p.y, max(p.z, .87))).items()}
    for n, x in tie_sash(u, (v - .08) / .92).items(): w[n] = w.get(n, 0) + x * own
    return best4(w)
cloth(sash, np.linspace(0, 1, 9 if LOW else 18), 18 if LOW else 40, .005, on_sash, "sash", "sash", small_sash, .010, "line", (0, .01, .75), lambda u, v: .50 + .36 * math.cos(4.5 * math.tau * u + .6) * min(1, v * 1.6) - .18 * max(0, 1 - 5 * v), under=lambda u, v: .10 + .22 * v)
def drape(q, r):
    """q round the hip from the front, a little to her left (0), to beside the root of the tail (1); r from the upper edge to the lower."""
    a = deg(24 - 186 * q); hang_ = math.sin(math.pi * min(1, q * 1.12)) ** 1.1; hi = 1.002 - .050 * hang_; lo = hi - (.020 + .135 * math.sin(math.pi * min(1, .06 + q * 1.02)) ** .9); z = hi + (lo - hi) * r; ply = r * 3.2 + .5 * math.sin(q * 4); full_ = .010 * math.sin(math.pi * min(1, max(0, q * 1.05))) ** .5
    return around(max(z, .80), a, .0100 + .024 * r * step(0, .18, q) * step(1, .82, q) + full_ * (.55 + .45 * math.cos(math.tau * ply)) * (1 - .4 * abs(2 * r - 1)))
Q, R_ = np.linspace(0, 1, 26 if LOW else 52), np.linspace(0, 1, 9 if LOW else 19); first = len(V); hipw = lambda p: pelvis(p); hipw.region = "pelvis"
slab([[drape(q, r) for q in Q] for r in R_], .0050, "sash", hipw, edge="line", edge_r=.0026)
if len(V) > first:
    for i, r in enumerate(R_):
        for j, q in enumerate(Q): TONE[first + i * len(Q) + j] = max(0, min(1, .50 + .40 * math.cos(math.tau * (r * 3.2 + .5 * math.sin(q * 4)) - .7)))
lay = lambda u, v: sash(u, v, .0045)
def on_lay(p, G_=[(u, v) for u in np.linspace(0, 1, 31) for v in np.linspace(0, 1, 25)], C_=[]):
    if not C_: C_.append(np.array([tuple(sash(u, v)) for u, v in G_]))
    i = int(np.argmin(((C_[0] - np.array(tuple(p))) ** 2).sum(1))); return on_sash(*G_[i], U(p))
on_lay.region = small_sash
for pts, r in ((((.64, .60), (.74, .70), (.80, .82), (.72, .93)), .0032), (((.72, .93), (.84, .86), (.94, .88)), .0030), (((.80, .82), (.88, .70), (.92, .54)), .0028), (((.16, .66), (.20, .80), (.16, .92)), .0030), (((.20, .80), (.27, .72), (.30, .58)), .0028), (((.44, .20), (.52, .32), (.50, .48)), .0028)):          # pale signs in the cloth, thin at both ends
    q = eased([(u, v, 0) for u, v in pts], 8 if LOW else 14); tube([lay(u, v) for u, v, _ in q], lambda t, r=r: r * math.sin(math.pi * (.06 + .88 * t)) ** .7 + .0004, "line", on_lay, sides=4)

# ---------------------------------------------------------------- the chain round her hips, a crystal on her left
belt = lambda a: .995 - .014 * math.sin(a) - .006 * math.cos(a); COUNT = 24 if LOW else 30; waist_ = there(lambda p: trunk((p[0], p[1], max(.93, p[2]))), "trunk")
off_ = lambda a: .013 + .010 * step(deg(28), deg(5), D(a) * math.pi / 180) * step(deg(-190), deg(-160), D(a) * math.pi / 180)
for i in range(COUNT):
    a = math.pi - math.tau * i / COUNT; c = around(belt(a), a, off_(a)); d_ = around(belt(a - .05), a - .05, off_(a)) - around(belt(a + .05), a + .05, off_(a)); out = U((math.sin(a), -math.cos(a), 0)); WHOLE = True
    link(c, d_, out.cross(d_) + out * (1.1 if i % 2 else -.25) * d_.length, .0225 if LOW else .0185, .0110, .0036, "steel", waist_); WHOLE = False
ch = follow("Charm", CHARM); WHOLE = True
for i, t in enumerate(np.linspace(.12, .92, 4)): link(CHARM[0].lerp(CHARM[1], t) + U((.010, 0, 0)), CHARM[1] - CHARM[0], (0, 1, 0) if i % 2 else (1, 0, 0), .0125, .0070, .0030, "steel", ch)
c = CHARM[1] + U((.010, 0, 0)); crystal(c + U((0, 0, .008)), c + U((0, 0, -.030)), .0125, "steel", ch, 6, .5); crystal(c + U((0, 0, -.014)), CHARM[2] + U((.008, 0, 0)), .0190, "ice", ch, 6, .24)
for s in (1, -1): tube([c + U((0, 0, -.018)), c + U((0, s * .016, -.026)), c + U((0, s * .024, -.014))], lambda t: .0042 * (1 - t) + .0006, "steel", ch, sides=5)
WHOLE = False

# ---------------------------------------------------------------- dragon tail: dark scales, five broad plates over its upper side
line_ = [U(p) for p in eased(DRAKE, 26 if LOW else 46)]; dr = follow("Drake", DRAKE); M = len(line_); DN = 10 if LOW else 18
thick_ = lambda t: .0560 * min(1, .82 + 2.2 * t) * (1 - t) ** .80 * (1 - .10 * math.sin(math.pi * t)) + .0008
def spine(t):
    x = min(M - 1.001, max(0, t * (M - 1))); i = int(x); p = line_[i].lerp(line_[i + 1], x - i); d_ = (line_[min(M - 1, i + 2)] - line_[max(0, i - 1)]).normalized(); out = U((.05, .9, .75)); out = (out - d_ * out.dot(d_)).normalized(); return p, d_, out, d_.cross(out)
def drake(t, g, off=0): p, d_, out, side = spine(t); r = thick_(t); return p + out * math.cos(g) * (r * .92 + off) + side * math.sin(g) * (r + off)
first = len(V); TT_ = np.linspace(0, 1, M); loft([[drake(t, g) for g in np.linspace(0, math.tau, DN, False)] for t in TT_], "scale", dr)
tone(first, [DN] * M, lambda i, u: .44 + .30 * math.cos(math.tau * u) * (1 - .4 * TT_[i]) + (0 if LOW else .10 * math.sin(i * 2.1) * max(0, -math.cos(math.tau * u))))
for i in range(6):
    t0, t1 = .015 + .078 * i, .015 + .078 * i + .125; wide = 1.75 - .10 * i; GQ = np.linspace(-1, 1, 7 if LOW else 13); RQ = np.linspace(0, 1, 5 if LOW else 9); first = len(V)
    slab([[drake(t0 + (t1 - .045 * abs(q) ** 1.1 - t0) * r, q * wide, .0015 + .0105 * r ** 1.2 + .0050 * r * (1 - abs(q))) for q in GQ] for r in RQ], .0045, "scale", dr, edge="trim", edge_r=.0030)
    if len(V) > first:
        for a, r in enumerate(RQ):
            for b, q in enumerate(GQ): TONE[first + a * len(GQ) + b] = max(0, min(1, .30 + .46 * r - .22 * abs(q) + .16 * (abs(q) < .1)))

# ---------------------------------------------------------------- hair: a white bob, all of it from the crown, behind it drawn together into two long locks
def edge_(az): return deg(float(np.interp(abs(D(az)), [0, 25, 45, 70, 95, 120, 180], [54, 48, 34, 16, 4, -30, -50])))
N = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, N, False); first = len(V); ups = np.linspace(0, 1, 9 if LOW else 13)
loft([[skull(az, edge_(az), -.016) for az in A]] + [[skull(az, edge_(az) + (deg(86) - edge_(az)) * t) for az in A] for t in ups], "hair", HEADW, "HAIR"); tone(first, [N] * (len(ups) + 1), lambda i, u: .42 - .10 * (i < 2)); TONE.update({first + N * (len(ups) + 1) + i: .45 for i in range(2)})
def laid(places, wide, lift, side, to, colour="hair"):
    """A broad strand from the crown over the side of the head and back into a tie; neighbours lie at two heights. side: which edge lies in the shade."""
    n = 14 if LOW else 24; way = [(skull(deg(a), deg(e)) - MID).normalized() for a, e in places]; q = [U(p).normalized() for p in eased([tuple(p) for p in way], 13)]; pts = [skull(math.atan2(p.x, -p.y), math.asin(max(-1, min(1, p.z))), -.006 + (.006 + lift) * step(0, .20, i / 12)) for i, p in enumerate(q)]
    pts += [pts[-1].lerp(to, .55) + U((0, .010, 0)), to + U((0, .004, .004))]; first = len(V); lock(pts, wide, colour, .24, HEADW, shape=lambda u: (.45 + .55 * step(0, .30, u)) * (1 - .62 * step(.62, 1, u)), n=n)
    shade(first, n, 8, lambda u, g: max(0, .58 + .36 * math.exp(-((u - .32) / .11) ** 2) * (math.sin(g) > .3) + .06 * math.sin(3 * g + 9 * u) - .50 * max(0, side * math.cos(g) + .15) ** .9 - .24 * step(.62, 1, u)))
for s in (1, -1):
    for i, (e0, a1, e1, a2, e2, a3, e3, wide) in enumerate(((66, 58, 54, 86, 30, 116, -4, .034), (74, 78, 56, 104, 28, 132, -14, .036), (82, 104, 58, 124, 26, 146, -22, .037), (87, 134, 60, 146, 26, 160, -28, .036))): laid(((s * 8, e0), (s * a1, e1), (s * a2, e2), (s * a3, e3)), wide, .013 if i % 2 else .008, s, KNOTS[s])
    laid(((180, 84), (s * 164, 58), (s * 166, 22), (s * 170, -24)), .034, .013, s, KNOTS[s])
laid(((180, 78), (180, 50), (180, 14), (180, -34)), .034, .008, 1, U((0, .086, 1.440)), "deep")
ends = {n: along(n, [tuple(p) for p in q]) for n, q in LOCKS.items() if "front" in n or "long" in n}
def carried(az): return ends[f"Hair_lock_front{min(range(len(FRINGE)), key=lambda i: abs(FRINGE[i] - az))}"]
# The camera of the fight looks from 44 degrees above and 30 to the side: a lock between the eyes then lies over the far eye. So the middle one is short, thin and close to the forehead,
# and nothing ends lower than 1.612 over an eye (12 to 42 degrees to each side).
#          way from the crown to the tip (angle, height); half width, lift, how much deeper, side in the shade
STRANDS = [(((-3, 1.706), (-7, 1.690), (-9, 1.665), (-7, 1.634), (0, 1.600)), .023, .0135, 0, -1), (((1, 1.706), (5, 1.690), (10, 1.667), (13, 1.645), (12, 1.624)), .023, .0045, .05, -1)]
for s in (1, -1): STRANDS += [(((s * 1, 1.706), (s * 10, 1.692), (s * 21, 1.666), (s * 28, 1.640), (s * 30, 1.618)), .025, .0120 if s > 0 else .0050, .04 * (s < 0), -s), (((s * 1, 1.706), (s * 18, 1.692), (s * 35, 1.658), (s * 45, 1.622), (s * 48, 1.584)), .027, .0050 if s > 0 else .0140, .04 * (s > 0), -s),
                              (((s * 1, 1.706), (s * 25, 1.694), (s * 48, 1.652), (s * 59, 1.592), (s * 59, 1.520)), .028, .0150 if s > 0 else .0060, .04 * (s < 0), -s), (((s * 2, 1.704), (s * 32, 1.692), (s * 60, 1.648), (s * 74, 1.575), (s * 77, 1.490)), .027, .0070 if s > 0 else .0160, .04 * (s > 0), -s)]
for way, wide, lift, dark, side in STRANDS: sweep(way, wide, carried(way[-1][0]), lift * .7, end=.0005, dark=dark, side=side)
lng = lambda u: min(1, .10 + 2.6 * u) * (1 - max(0, (u - .52) / .48) ** 1.5)
for s, k in ((1, "L"), (-1, "R")):
    w = ends[f"Hair_lock_long{k}"]; n = 12 if LOW else 22; lock(SIDE[k], .0225, "hair", .40, w, shape=lng, n=n)          # before the ear down to the collar
    lock([skull(s * deg(70), deg(42), -.008), skull(s * deg(82), deg(16), .011), U((s * .135, -.018, 1.545)), U((s * .134, -.034, 1.480)), U((s * .124, -.052, 1.425))], .021, "deep", .32, w, shape=lng, n=n)
    # the bob behind the ear: round, its ends turn in to the ties
    for (a0, e0), (a1, e1), tail_, wide, colour in (((96, 44), (104, 14), ((.132, .046, 1.525), (.134, .054, 1.472), (.124, .060, 1.428)), .032, "hair"), ((116, 40), (122, 8), ((.118, .088, 1.500), (.112, .098, 1.455), (.090, .104, 1.420)), .032, "deep"), ((136, 40), (140, 6), ((.092, .120, 1.492), (.078, .122, 1.452), (.050, .112, 1.420)), .032, "hair")):
        lock([skull(s * deg(a0), deg(e0), .002), skull(s * deg(a1), deg(e1), .014)] + [U((s * x, y, z)) for x, y, z in tail_], wide, colour, .32, HEADW, shape=lng, n=n)
    # the long lock: a full strand that divides into three points
    ht = follow(f"Hair_tail_{k}", LONG[s]); L_ = LONG[s]; tied_ = fixed({f"Hair_tail_{k}_0": 1}); m_ = 20 if LOW else 34; body_ = lambda u: min(1, .38 + 1.25 * u) * (1 - max(0, (u - .60) / .40) ** 1.6); mid_ = U((0, -.05, 1.1))
    lock(L_, .044, "hair", .52, ht, mid_, body_, m_)
    lock([p + U((s * .014, -.006, .004 * i)) for i, p in enumerate(L_[:-1])] + [L_[-2] + U((s * .046, -.014, -.030))], .030, "deep", .50, ht, mid_, body_, m_); lock([p + U((-s * .016 * min(1, i / 2), .010, 0)) for i, p in enumerate(L_[:-2])] + [L_[-3] + U((-s * .020, .014, -.080)), L_[-3] + U((-s * .052, .012, -.120))], .028, "hair", .50, ht, mid_, body_, m_)
    tube([KNOTS[s] + U((s * -.002, -.006, .014)), KNOTS[s], KNOTS[s] + U((s * .004, .010, -.016))], .0180, "trim", tied_, sides=10)
    bw = follow(f"Hair_lock_bow{k}", LOCKS[f"Hair_lock_bow{k}"]); hold = fixed({f"Hair_lock_bow{k}_0": 1}); c = KNOTS[s] + U((s * .030, .022, 0)); bow(c, (s * 1, .25, .10), (0, 0, 1), (s * .15, 1, .1), .074, .024, .0050, "trim", hold)
    WHOLE = True
    for x, y, z in ((.082, .070, -.105), (.040, .092, -.088)): strip([c, c + U((s * x * .5, y * .55 - .01, z * .30)), KNOTS[s] + U((s * x, y, z * .8)), KNOTS[s] + U((s * (x + .026), y + .016, z))], .0062, (s * .3, 1, .4), "trim", bw, .0030)
    WHOLE = False
WHOLE = True; cw = follow("Hair_lock_curl", LOCKS["Hair_lock_curl"]); lock(CURL, .0105, "hair", .55, cw, U((.04, .2, 1.76)), lambda u: min(1, .75 + u) * (1 - max(0, (u - .25) / .75) ** 1.3), 12 if LOW else 20); WHOLE = False

# ---------------------------------------------------------------- horns, pointed ears, the clip on her left
for s in (1, -1):
    b = skull(s * deg(80), deg(33), -.012); H = [b, b + U((s * .036, .004, .006)), b + U((s * .064, .010, .024)), b + U((s * .074, .014, .054)), b + U((s * .070, .010, .086)), b + U((s * .058, .004, .116))]; q = [U(p) for p in eased(H, 14 if LOW else 26)]; fr = frames(q); rings = []; first = len(V); hn = 8 if LOW else 12
    for i, (p, a, d_) in enumerate(fr): t = i / (len(fr) - 1); r = .0325 * (1 - t) ** .74 * (1 + .085 * math.sin(t * 22) * (1 - t)) + .0006; rings.append([p + a * math.cos(g) * r + d_ * math.sin(g) * r for g in np.linspace(0, math.tau, hn, False)])
    loft(rings, "horn", HEADW); tone(first, [hn] * len(fr), lambda i, u: .40 + .24 * math.cos(math.tau * u + 1) + .22 * math.sin(i / (len(fr) - 1) * 26) * (1 - i / len(fr)) + .30 * (i / len(fr)) ** 3)
    # pale cracks in the horn, on the side that looks forward
    for t0, t1, g0 in ((.14, .46, .35), (.36, .70, -.45), (.60, .84, .15)):
        i0, i1 = int(t0 * (len(rings) - 1)), int(t1 * (len(rings) - 1)); pts = []
        for j, i in enumerate(range(i0, i1 + 1)): c = sum(rings[i], U((0, 0, 0))) / hn; r = (rings[i][0] - c).length; o = (U((0, -1, 0)) + U((s * g0, 0, g0 * .6 + (0, .16, -.06, .10, .24, .05, -.12, .02)[j % 8]))).normalized(); d_ = fr[i][1].cross(fr[i][2]).normalized(); o = (o - d_ * o.dot(d_)).normalized(); pts.append(c + o * (r * 1.0 + .0006))
        tube(pts, lambda t: .0016 * math.sin(math.pi * (.08 + .84 * t)) ** .7 + .0003, "line", HEADW, sides=4)
    root_ = U((s * .104, .020, 1.540)); tip = U((s * .206, .062, 1.572)); g = []; first = len(V)
    for t in np.linspace(0, 1, 7 if LOW else 12):
        h = (.034 * (1 - t) ** .85 * (1 + .55 * math.sin(math.pi * min(1, t * 1.5)) * (1 - t)) + .0004); c = root_.lerp(tip, t) + U((0, .004 * math.sin(math.pi * t), .006 * math.sin(math.pi * t))); g.append([c + U((0, .010 * (1 - t), h)), c + U((s * .002, .012 * (1 - t), 0)), c + U((0, 0, -h * .92)), c + U((0, .012 * (1 - t) + .0005, -h * .5)), c + U((0, .020 * (1 - t) + .0005, 0)), c + U((0, .016 * (1 - t) + .0005, h * .6))])
    loft(g, "skin", HEADW, "SKIN"); inner = [[g[i][0].lerp(g[i][2], q) + U((s * .0004, -.0042 - .001 * (1 - q), 0)) for q in (.24, .5, .74)] for i in range(1, len(g) - 2)]
    if not LOW: k0 = len(V); slab(inner, .0012, "skin", HEADW, "SKIN"); TONE.update({i: .10 for i in range(k0, len(V))})
WHOLE = True; c = skull(deg(50), deg(20), .027); out = (c - MID).normalized(); e1 = out.cross(U((0, 0, 1))).normalized(); e2 = e1.cross(out).normalized(); at = lambda x, y, o=0: c + e1 * -x + e2 * y + out * o
tube([at(.030 * math.sin(a), .030 * math.cos(a), -.002) for a in np.linspace(-2.2, 1.6, 9 if LOW else 16)], lambda t: .0052 * math.sin(math.pi * (.08 + .84 * t)) ** .6, "steel", HEADW, sides=5); spark(at(0, 0, .002), out, .031, .0080, "steel", HEADW, 4, .35, .40); spark(at(0, 0, .0045), out, .016, .0060, "frost", HEADW, 4)
for x, y in ((-.020, -.046), (0, -.056), (.018, -.044)): tube([at(0, -.014, .001), at(x * .4, -.030, .002), at(x, y, -.004)], lambda t: .0046 * (1 - t) ** .6 + .0005, "line", HEADW, sides=5)
WHOLE = False

# ---------------------------------------------------------------- the two ice axes. (u, w): points of the enlarged sheet along the shaft towards its point, and out towards the edge, from the middle of the head
OUTER = [(175, 87), (140, 118), (100, 143), (50, 164), (5, 172), (-45, 168), (-95, 154), (-150, 132), (-210, 107)]
INNER = [(172, 84), (128, 82), (104, 80), (70, 70), (38, 46), (-32, 46), (-62, 66), (-110, 82), (-205, 105)]
def axe(s):
    k = "L" if s > 0 else "R"; w = fixed({f"Axe_{k}": 1}); at = lambda u, w_, x=0: GRIP[s] + U((s * x, -(u + FIST) * PX, -w_ * PX))          # x in metres to her outside
    # the blade: ice, a bright bevel along the edge, thick where it leaves the head
    n = 13 if LOW else 25; T_ = np.linspace(0, 1, n); path = lambda P_: np.stack([np.interp(T_ * (len(P_) - 1), range(len(P_)), [q[j] for q in P_]) for j in (0, 1)], 1); O_, I_ = path(OUTER), path(INNER)
    for X_ in (O_,): X_[1:-1] = (X_[:-2] + 2 * X_[1:-1] + X_[2:]) / 4
    rings = []
    for (uo, wo), (ui, wi), t in zip(O_, I_, T_):
        full_ = math.sin(math.pi * min(1, max(0, t))) ** .55; rx = .30 + .10 * full_; mu, mw = uo + (ui - uo) * rx, wo + (wi - wo) * rx; th = .0105 * full_ + .0006; ti = .0125 * math.exp(-((t - .5) / .20) ** 2) + .0030 * full_ + .0005
        rings.append([at(uo, wo), at(mu, mw, th), at(ui, wi, ti), at(ui, wi, -ti), at(mu, mw, -th)])
    k0, first = len(C), len(V); loft(rings, "ice", w)
    for a in range(n - 1):
        for i in (0, 4): C[k0 + a * 5 + i] = "frost"
    for i in range(k0, len(C)): S[i] = False
    tone(first, [5] * n, lambda i, u: (.95, .62, .20, .20, .62)[round(u * 5)] + .16 * math.sin(i * 1.7))
    # pale veins that run through the ice towards the head
    for pts in (((120, 104), (70, 108), (24, 74)), ((40, 134), (10, 112), (4, 70)), ((-100, 124), (-54, 112), (-18, 74)), ((-160, 118), (-104, 112), (-60, 92))):
        for x in (1, -1):
            q = eased([(u, v, 0) for u, v in pts], 6 if LOW else 10); tube([at(u, v, x * (.0108 - .0012 * abs(v - 110) / 40)) for u, v, _ in q], lambda t: .0034 * math.sin(math.pi * (.08 + .84 * t)) ** .7 + .0004, "frost", w, sides=4)
    def block(rows, colour, sides=4, turn_=0):
        """Rings across the shaft: (u, half towards the edge, half sideways)."""
        loft([[at(u, a_ * math.cos(g), b_ * PX * math.sin(g)) for g in turn_ + np.linspace(0, math.tau, sides, False)] for u, a_, b_ in rows], colour, w)
    fl = len(S); block(((58, 14, 12), (44, 22, 17), (14, 42, 23), (0, 46, 24), (-14, 42, 23), (-46, 22, 18), (-62, 30, 19), (-78, 24, 17), (-104, 17, 15)), "trim", 8, math.pi / 8)
    for x in (1, -1):                                    # a cut stone in a frame on both sides, a small one under it
        for u0, lu, lw, colour, h in ((0, 50, 30, "steel", .0500), (0, 37, 20, "ice", .0545), (-64, 26, 16, "steel", .0420), (-64, 17, 9, "ice", .0450)):
            c = [at(u0 + lu, 0, x * h * .82), at(u0, lw, x * h * .82), at(u0 - lu, 0, x * h * .82), at(u0, -lw, x * h * .82)]; add(c + [at(u0, 0, x * (h + .009)), at(u0, 0, x * h * .5)], [(i, (i + 1) % 4, 4) for i in range(4)] + [((i + 1) % 4, i, 5) for i in range(4)], colour, w, smooth=False)
        c = [at(0, 108, x * .0135), at(17, 82, x * .017), at(8, 44, x * .024), at(-8, 44, x * .024), at(-17, 82, x * .017)]; add(c + [at(0, 78, x * .0225), at(0, 74, x * .008)], [(i, (i + 1) % 5, 5) for i in range(5)] + [((i + 1) % 5, i, 6) for i in range(5)], "steel", w, smooth=False)          # the point that holds the blade
        c = [at(0, 97, x * .0190), at(9, 82, x * .0205), at(0, 66, x * .0225), at(-9, 82, x * .0205)]; add(c + [at(0, 82, x * .0260), at(0, 82, x * .012)], [(i, (i + 1) % 4, 4) for i in range(4)] + [((i + 1) % 4, i, 5) for i in range(4)], "ice", w, smooth=False)
    block(((52, 13, 12), (58, 17, 16), (64, 17, 16), (70, 11, 11)), "steel", 8); block(((62, 11, 10), (72, 13, 12), (82, 16, 13), (122, .8, .8)), "ice", 4)          # the point of ice in front
    loft([[at(b_ * math.cos(g), v, b_ * PX * .62 * math.sin(g)) for g in np.linspace(0, math.tau, 4, False)] for v, b_ in ((-28, 15), (-52, 11), (-66, 17), (-84, 13), (-128, .8))], "steel", w)                                                     # the spike at the back
    for du, dw in ((1, 1), (1, -1), (-1, 1), (-1, -1)):   # four claws of steel round the head
        q = eased([(du * 14, dw * 34, 0), (du * 20, dw * 52, 0), (du * 34, dw * 58, 0), (du * 48, dw * 50, 0)], 6 if LOW else 10); tube([at(u, v) for u, v, _ in q], lambda t: .0145 * (1 - t) ** .8 + .0006, "steel", w, sides=6)
    m = 8 if LOW else 12; block(((-100, 17, 17), (-104, 19, 19), (-114, 19, 19), (-118, 15, 15)), "steel", m); first = len(V); block(((-112, 12, 12), (-140, 12, 12), (-180, 12, 12), (-222, 12, 12)), "haft", m); block(((-215, 14, 14), (-218, 16, 16), (-226, 16, 16), (-229, 14, 14)), "steel", m); block(((-224, 12.5, 12.5), (-260, 12.5, 12.5), (-300, 12.5, 12.5), (-325, 12.5, 12.5)), "ice", m)
    block(((-318, 14, 14), (-322, 18, 18), (-332, 18, 18), (-338, 13, 13), (-348, 10, 10)), "steel", m)
    link(at(-370, 0), (0, 1, 0), (0, 0, 1), .0375, .0370, .0065, "ice", w, 12 if LOW else 20)
    c = at(-112, -20); link(c + U((0, 0, .006)), (0, 0, 1), (0, 1, 0), .0110, .0062, .0030, "steel", w); link(c + U((0, .002, .024)), (0, 0, 1), (1, 0, 0), .0110, .0062, .0030, "steel", w); crystal(c + U((0, .004, .034)), c + U((0, .010, .104)), .0125, "ice", w, 6, .28)          # the small crystal on the collar
    # the chain
    n = 8; P_ = CHAIN[s]; name = f"Chain_{k}"; cf = follow(name, P_)
    for i in range(n): t = (i + .5) / n * 6; j = min(5, int(t)); c = P_[j].lerp(P_[j + 1], t - j); link(c, (0, 1, 0), (1, 0, 0) if i % 2 == 0 else (0, 0, 1), .0290, .0150, .0052, "ice", fixed(cf(c)))
WHOLE = True
for s in (1, -1): axe(s)
WHOLE = False
