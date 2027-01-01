"""anselm_parts.py: armour, clothes, cape, hair, spear and sword of Anselm after the owner's sheet of 1 January 2027 (work/knight-owner-2027-01-01/sheet.webp). Run by make_anselm.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Everything is drawn in the fight body, read off the sheet (FX, ZR, SY in make_anselm.py give metres from pixels); add() takes each place back to the grown body. The head is drawn in the grown file, the spear is drawn in the grown file too (it hangs on the bone Staff, .80 in size), the sword hangs on the bone Sword."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
WHOLE = True                                             # nothing is left out; what must be light is made light by LOW itself
turned = lambda a: (a + math.pi) % math.tau - math.pi
bump = lambda x, mid, w: math.exp(-((x - mid) / w) ** 2)
PLAIN = globals().get("PLAIN", add)
def add(verts, faces, colour, weight, kind="CLOTH", smooth=True):
    """The shapes come in places of the fight; the file wants those of the grown body."""
    region = getattr(weight, "region", None)
    if region is not None:
        out = []
        for q in verts:
            q = U(q); p = q.copy()
            for _ in range(12): p += q - small(p, region)
            out.append(p)
        verts = out
    PLAIN(verts, faces, colour, weight, kind, smooth)
    if not globals().get("QUIET_") and any(c != c for q in verts for c in q): print("NAN made in", colour, "at", [sys._getframe(k).f_lineno for k in (1, 2, 3)]); globals()["QUIET_"] = True
def line(pts, r, colour, weight, sides=3, closed=False):
    if r < .002 and not closed: r *= .3                     # a drawn line: the outline of the game makes it wider
    elif r > .002: r *= .72
    if closed: tube(pts, r if r > .0029 else .0030, colour, weight, sides=4, closed=True)
    else: tube(pts, lambda t: r, colour, weight, sides=sides)
def smooth_(pts, n=4):
    P_ = [np.array(p, float) for p in pts]; P_ = [2 * P_[0] - P_[1]] + P_ + [2 * P_[-1] - P_[-2]]; out = []
    for a, b, c, d in zip(P_, P_[1:], P_[2:], P_[3:]): out += [tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)) for t in np.arange(n) / n]
    return out + [tuple(P_[-2])]
def rivet(p, weight, r=.0055, colour="silver"): ball(p, (r, r, r), colour, weight, n=6, m=4)
def frame(c, right, up, w, h, r, colour, weight, sides=4):
    """A buckle: a frame of wire."""
    c, right, up = U(c), U(right).normalized(), U(up).normalized(); line([c + right * w * x + up * h * y for x, y in ((-1, -.8), (-1, .8), (-.8, 1), (.8, 1), (1, .8), (1, -.8), (.8, -1), (-.8, -1))], r, colour, weight, closed=True)
def onbody(p): return pelvis(p) if p[2] < 1.0 else trunk(p)
onbody.region = "trunk"
def fixed_(name, region=None): f = lambda p: {name: 1}; f.region = region; return f
from mathutils.kdtree import KDTree
def on_sheet(point, tie, region, nu=44, nv=26):
    """Weights for something that lies on a cloth: every corner takes the weights of the nearest place of the cloth. point(u, v): the cloth in metres of the fight; tie(u, v, p): its weights."""
    pts = [(u, v, U(point(u, v))) for u in np.linspace(0, 1, nu) for v in np.linspace(0, 1, nv)]; tree = KDTree(len(pts)); [tree.insert(p, i) for i, (_, _, p) in enumerate(pts)]; tree.balance()
    def w(p): q = U(region(U(p))); i = tree.find(q)[1]; u, v, _ = pts[i]; return tie(u, v, q)
    w.region = region; return w

# ---------------------------------------------------------------- the trunk in the fight: height, front, back, half width (the undersuit and the cuirass)
SHIRT = [(.78, -.090, .085, .118), (.86, -.108, .090, .124), (.94, -.114, .088, .124), (1.03, -.118, .088, .130), (1.10, -.124, .092, .138), (1.16, -.125, .094, .140), (1.21, -.114, .090, .136), (1.245, -.094, .078, .118), (1.27, -.072, .062, .096), (1.30, -.050, .050, .066)]
PLATE = [(.95, -.122, .094, .128), (1.03, -.127, .095, .136), (1.10, -.132, .098, .146), (1.16, -.133, .100, .148), (1.20, -.124, .096, .144), (1.235, -.106, .086, .128), (1.262, -.084, .070, .104)]
def ring_of(rows):
    zs = [r[0] for r in rows]; cols = [[r[k] for r in rows] for k in (1, 2, 3)]
    def f(z, a, off=0):
        f_, b, w = (float(np.interp(z, zs, c)) for c in cols); mid, deep = (f_ + b) / 2, (b - f_) / 2; s, c = math.sin(a), math.cos(a); e = .88
        return U((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
    f.wide = lambda z: float(np.interp(z, zs, cols[2])); return f
shirt, plate = ring_of(SHIRT), ring_of(PLATE)
def at_x(f, x, z, off=0, back=False):
    a = math.copysign(math.asin(min(1, abs(x) / (f.wide(z) + off)) ** (1 / .88)), x); return f(z, math.pi - a if back else a, off)
def hull(f, top, low, off, thick, colour, weight, rows, n, light=None):
    """A closed layer between two edges that rise and fall round the body."""
    A = np.linspace(-math.pi, math.pi, n, False); T_ = np.linspace(0, 1, rows); r = [[f(top(a) + (low(a) - top(a)) * t, a, off) for a in A] for t in T_] + [[f(top(a) + (low(a) - top(a)) * t, a, off - thick) for a in A] for t in T_[::-1]]; k = len(r); first = len(V)
    add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, weight)
    for i, t in enumerate(T_):
        for j, a in enumerate(A):
            if light: TONE[first + i * n + j] = max(0, min(1, light(top(a) + (low(a) - top(a)) * t, a)))
            TONE[first + (2 * rows - 1 - i) * n + j] = .12
degs = lambda a: abs(math.degrees(turned(a)))
rise = lambda xs, ys: (lambda a: float(np.interp(degs(a), xs, ys)))
N_ = 48 if LOW else 90

# the dark undersuit: it shows in the arm holes, between the tabard and the knees and under the cape
first = len(V); A_ = np.linspace(-math.pi, math.pi, N_, False); zs = [.80, .84, .90, .96, 1.04, 1.10, 1.16, 1.21, 1.245, 1.27]
loft([[shirt(z, a, .002) for a in A_] for z in zs], "black", onbody); tone(first, [N_] * len(zs), lambda i, u: .42 - .10 * (i < 2))

# ---------------------------------------------------------------- the cuirass: one shell of white steel, the tabard before it. Its top edge is the gorget, a V before
topline = rise([0, 25, 45, 60, 90, 120, 135, 155, 180], [1.250, 1.254, 1.246, 1.236, 1.222, 1.236, 1.246, 1.254, 1.258])
lowline = lambda a: .945 + .012 * bump(turned(a), math.pi, .6)
def cuirass(z, a, off=0): return plate(z, a, off)
cuirass.wide = plate.wide
def steel(z, a):
    t = turned(a); d = abs(t)
    if d < 1.6: return .74 + .18 * bump(t, -.5, .3) - .18 * (t > 0) * step(0, 1.0, t) - .30 * step(1.02, .95, z)
    return .58 + .28 * bump(d, 2.4, .5) - .20 * bump(d, math.pi, .2) + .10 * bump(z, 1.17, .05)
hull(cuirass, topline, lowline, 0, .008, "steel", trunk, 17 if LOW else 26, N_ + 24, steel)
AE = np.linspace(-math.pi, math.pi, N_ + 24, False)
line([cuirass(topline(a), a, .0012) for a in AE], .0042, "gold", trunk, closed=True)
for s in (1, -1):          # the gold V of the gorget, from the medallions to a point in the middle
    line([at_x(plate, s * x, z, .0022) for x, z in ((.118, 1.236), (.090, 1.222), (.060, 1.209), (.030, 1.199), (.0, 1.194))], .0032, "gold", trunk)

# ---------------------------------------------------------------- the chest: cream tabard with gold edges, and the sunburst with the cross
def chest(x, z, off=0): return at_x(plate, x, z, .005 + off)
zs = np.linspace(1.200, .950, 8 if LOW else 12); xs = np.linspace(-.100, .100, 7 if LOW else 9); first = len(V)
slab([[chest(x, z) for x in xs] for z in zs], .005, "cream", trunk)
for i in range(len(zs)):
    for j in range(len(xs)): TONE[first + i * len(xs) + j] = .66 - .16 * step(1.0, .95, zs[i]) + .06 * bump(xs[j], 0, .06); TONE[first + (len(zs) + i) * len(xs) + j] = .12
for s in (1, -1): line([chest(s * .100, z, .003) for z in np.linspace(1.198, .952, 8)], .0026, "gold", trunk); line([chest(s * .088, z, .003) for z in np.linspace(1.190, .958, 8)], .0016, "gold", trunk)
line([chest(x, .952, .003) for x in np.linspace(-.100, .100, 9)], .0026, "gold", trunk)
CZ = 1.105                                                                # the sunburst: rays round a gold heart with a cross
for i in range(28):
    a = math.tau * i / 28; r0, r1 = .044, (.112 if i % 2 == 0 else .086)
    line([chest(math.sin(a) * r0, CZ + math.cos(a) * r0 * .95, .004), chest(math.sin(a) * r1, CZ + math.cos(a) * r1 * .95, .004)], .0016, "gold", trunk)
ball(chest(0, CZ, .005), (.034, .006, .042), "gold", trunk, n=12, m=8)
line([chest(0, z, .0105) for z in np.linspace(1.166, 1.040, 6)], .0075, "gold", trunk, sides=4); line([chest(x, CZ + .022, .0105) for x in np.linspace(-.036, .036, 5)], .0062, "gold", trunk, sides=4)
for q in (1, -1): ball(chest(q * .036, CZ + .022, .0105), (.0075, .005, .0075), "gold", trunk, n=6, m=4)
ball(chest(0, 1.166, .0105), (.0075, .005, .0075), "gold", trunk, n=6, m=4); ball(chest(0, 1.036, .0105), (.0055, .005, .0085), "gold", trunk, n=6, m=4)

# ---------------------------------------------------------------- the stand collar of the gorget: steel outside, gold rim, dark inside
def collar(a, t, off=0):
    z = 1.205 + (1.272 - 1.205) * t; r = .102 - .016 * t ** 1.3 + off
    return U((math.sin(a) * r, .016 - math.cos(a) * (r - .004), z))
NC = 40 if LOW else 64; A = np.linspace(0, math.tau, NC, False)
rows_ = [[collar(a, 0) for a in A], [collar(a, .32) for a in A], [collar(a, .86) for a in A], [collar(a, 1.0, .001) for a in A], [collar(a, 1.02, -.012) for a in A], [collar(a, .95, -.018) for a in A], [collar(a, .30, -.026) for a in A]]; first = len(V)
bands(rows_, ["steel", "steel", "gold", "gold", "black", "black"], trunk); tone(first, [NC] * 7, lambda i, u: (.60, .70, .84, .60, .30, .20, .10)[i] + .12 * bump(turned(math.tau * u), -.6, .5))

# ---------------------------------------------------------------- the two medallions on the front of the shoulders, and the chain between them
HANG = fixed_("Hang_chain")
def medal(s):
    c = U((s * .108, -.140, 1.200)); out = U((s * .30, -.92, .10)).normalized(); side = out.cross(U((0, 0, 1))).normalized(); up = side.cross(out).normalized()
    ring_ = lambda r, d: [c + out * d + (side * math.cos(g) + up * math.sin(g)) * r for g in np.linspace(0, math.tau, 20 if LOW else 28, False)]
    loft([ring_(r, d) for r, d in ((.044, -.008), (.047, .000), (.047, .010), (.039, .012), (.037, .006), (.033, .008), (.030, .010), (.001, .010))], "gold", HANG)
    line([c + out * .0125 + up * z for z in np.linspace(-.032, .032, 5)], .0052, "gold", HANG, sides=4); line([c + out * .0125 + side * x for x in np.linspace(-.032, .032, 5)], .0052, "gold", HANG, sides=4)
for s in (1, -1): medal(s)
chain_ = [U((x, -.138 - .010 * (1 - (x / .10) ** 2) * 0, 1.204 - .050 * (1 - (x / .085) ** 2) ** .8 if abs(x) < .085 else 1.204)) for x in np.linspace(-.085, .085, 22 if LOW else 40)]
chain_ = [U((p.x, float(plate(p.z, 0, .006).y) if abs(p.x) < 1e-6 else at_x(plate, p.x, p.z, .012).y, p.z)) for p in chain_]
line(chain_, .0030, "gold", HANG, sides=4)

# ---------------------------------------------------------------- arms: they lie along X; t: how far from the shoulder, ang: 0 up (the outer side when the arm hangs), positive to the front
SHO = .131 + WIDER - .022
def onarm(s, t, ang, r): return U((s * (SHO + t), .019 - r * math.sin(ang), 1.195 + r * math.cos(ang)))
AN = 18 if LOW else 30; AA = np.linspace(-math.pi, math.pi, AN, False)
def hose(s, rows, colour, w, light=None, wob=0):
    first = len(V); loft([[onarm(s, t, a, r + wob * math.sin(3 * a + 70 * t)) for a in AA] for t, r in rows], colour, w)
    tone(first, [AN] * len(rows), light or (lambda i, u: .58 + .22 * math.cos(math.tau * (u - .42)) + .10 * math.sin(3 * math.tau * u + 70 * rows[i][0])))
def scale_(s, rows, half, colour, w, light, thick=.004, cols=None, rim=True, rim_colour=None):
    """A bent plate on the outer side of an arm. rows: (t, radius) along it; half: how far it reaches round, front and back, as a function of the row (0 to 1) or a number."""
    cols = cols or (9 if LOW else 17); h = half if callable(half) else lambda u: half; k = len(rows)
    g = [[onarm(s, t, h(i / (k - 1)) * q, r) for q in np.linspace(-1, 1, cols)] for i, (t, r) in enumerate(rows)]; first = len(V); slab(g, thick, colour, w)
    for i in range(k):
        for j in range(cols): TONE[first + i * cols + j] = max(0, min(1, light(i / (k - 1), j / (cols - 1) * 2 - 1))); TONE[first + (k + i) * cols + j] = .15
    if rim: line([g[0][j] for j in range(cols)] + [g[i][-1] for i in range(1, k)] + [g[-1][j] for j in range(cols - 2, -1, -1)] + [g[i][0] for i in range(k - 2, 0, -1)], .0032, rim_colour or colour, w, closed=True)
HALFWAY = math.radians(17)          # the shoulder plate stands as on the sheet when the arm hangs; in the file the arm is level
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); tie = lambda n: there(lambda p: n, "arm")
    hose(s, [(-.040, .050), (-.010, .060), (.020, .058), (.050, .054), (.110, .048), (.160, .048)], "black", w, lambda i, u: .36)
    # upper arm: a plate of steel round the outside, a band of gold at its lower edge
    lame = tie({f"Fix_{k}_ArmTop": 1}); shine = lambda u, q: .58 + .36 * bump(q, .26, .18) - .22 * abs(q) + .16 * (u > .7) - .16 * (u < .2)
    scale_(s, [(.060, .058), (.082, .0625), (.110, .0635), (.134, .0600)], 1.95, "steel", lame, shine, rim_colour="gold"); hose(s, [(.128, .0615), (.129, .0655), (.142, .0665), (.143, .0600)], "gold", lame)
    # elbow: a big cup with a raised dome, gold along both rims
    elbow = tie({f"Fix_{k}_Elbow": 1})
    cup = [(.168, .0540), (.177, .0510), (.190, .0485), (.208, .0475), (.226, .0485), (.241, .0520), (.252, .0585)]; first = len(V)
    def cup_r(t, r, a): return onarm(s, t + (.010 if t > .21 else -.012) * math.cos(2 * a) * abs(t - .208) / .05, a, r + (.004 * math.cos(2 * a)))
    r_ = [[cup_r(t, r, a) for a in AA] for t, r in cup] + [[cup_r(t, r - .005, a) for a in AA] for t, r in cup[::-1]]; q_ = len(r_)
    add([p for q in r_ for p in q], [(a * AN + i, a * AN + (i + 1) % AN, (a + 1) % q_ * AN + (i + 1) % AN, (a + 1) % q_ * AN + i) for a in range(q_) for i in range(AN)], "steel", elbow)
    tone(first, [AN] * q_, lambda i, u: ((.80, .62, .50, .48, .54, .66, .82)[i] + .24 * bump(u, .58, .07) - .16 * bump(u, .85, .12)) if i < 7 else .12)
    for t, r in (cup[0], cup[-1]): line([cup_r(t, r, a) for a in AA], .0040, "gold", elbow, closed=True)
    dome_, first = [], len(V)
    for i, (t, r, half_) in enumerate(((.158, .057, .40), (.170, .064, .74), (.189, .072, .94), (.208, .075, 1.0), (.227, .072, .94), (.244, .064, .74), (.257, .057, .40))): dome_.append([onarm(s, t, half_ * q - .30, r - .020 * abs(q) ** 2.2 + (.006 if j == 4 else 0)) for j, q in enumerate(np.linspace(-1, 1, 9))])
    slab(dome_, .006, "steel", elbow)
    for i in range(7):
        for j in range(9): TONE[first + i * 9 + j] = (.88 if (i < 3) == (j > 4) else .56) if i != 3 and j != 4 else .74; TONE[first + 63 + i * 9 + j] = .12
    line([dome_[i][4] + U((0, 0, .001)) for i in range(7)], .0034, "gold", elbow); line([dome_[3][j] + U((0, 0, .001)) for j in range(9)], .0030, "gold", elbow)
    # forearm: the vambrace of steel, two rings of gold, a flaring cuff over the back of the hand
    fore = w; bright = lambda u, q: .62 + .36 * bump(q, .22, .13) - .20 * (q < 0) - .22 * step(.35, 1, abs(q)) + .12 * bump(u, .1, .1)
    scale_(s, [(.262, .0540), (.272, .0515), (.31, .0480), (.35, .0440), (.385, .0410), (.402, .0400)], lambda u: 1.85 - .15 * u, "steel", fore, bright, rim_colour="gold")
    hose(s, [(.284, .0500), (.285, .0545), (.298, .0550), (.299, .0495)], "gold", fore); hose(s, [(.372, .0420), (.373, .0462), (.386, .0468), (.387, .0415)], "gold", fore)
    scale_(s, [(.392, .0420), (.402, .0435), (.425, .0460), (.446, .0520)], 1.80, "steel", fore, bright, rim_colour="gold")
    hose(s, [(.428, .0290), (.430, .0330), (.446, .0335), (.448, .0290)], "dleather", w)
    # the back of the hand: a steel plate over the knuckles, gold along its edge
    scale_(s, [(.452, .0320), (.470, .0335), (.500, .0335), (.528, .0300)], 1.10, "steel", fore, bright, rim_colour="gold", thick=.0035)

# ---------------------------------------------------------------- the pauldrons: a big dome of white steel over each shoulder with a gold edge, a gold cross, and a gold-edged flange that stands up beside the neck
PS = .78          # length of the plate against the first draft
PH = [(-.050, .040), (-.030, .060), (.000, .072), (.040, .076), (.085, .072), (.130, .064), (.160, .048), (.176, .022)]          # along the arm: height of the dome over the axis
def pauldron_pt(s, fi, x, off=0):
    """fi: -1 at the front edge over the top to +1 at the back edge; x along the arm from the shoulder."""
    h = float(np.interp(x, [p[0] for p in PH], [p[1] for p in PH])) + off; ry = .090 * (h / .074) ** .35 + off; th = fi * math.radians(118); x = x * PS
    y, z = -math.sin(th) * ry, math.cos(th) * h; c, sn = math.cos(HALFWAY), math.sin(HALFWAY)
    return U((s * (SHO + x * c - z * sn), .022 + y, 1.215 + z * c + x * sn))
for s in (1, -1):
    k = "L" if s > 0 else "R"; shoulder = there(lambda p, k=k: {f"Fix_{k}_Deltoid": .65, f"J_Bip_{k}_Shoulder": .35}, "arm")
    xs_ = np.linspace(-.050, .176, 13 if LOW else 22); fis = np.linspace(-1, 1, 15 if LOW else 25); g = [[pauldron_pt(s, fi, x) for fi in fis] for x in xs_]; first = len(V); slab(g, .006, "steel", shoulder)
    m_, n_ = len(xs_), len(fis)
    for i in range(m_):
        for j, fi in enumerate(fis): u = i / (m_ - 1); TONE[first + i * n_ + j] = max(0, min(1, .64 + .32 * bump(fi, -.3, .30) * bump(u, .45, .30) - .30 * step(.5, 1, abs(fi)) - .16 * (fi > 0) - .30 * bump(u, 1, .08))); TONE[first + (m_ + i) * n_ + j] = .14
    line([g[-1][j] for j in range(n_)] + [g[i][-1] for i in range(m_ - 2, -1, -1)] + [g[0][j] for j in range(n_ - 2, -1, -1)] + [g[i][0] for i in range(1, m_ - 1)], .0050, "gold", shoulder, closed=True)
    for fi in (-.9, .9): line([pauldron_pt(s, fi, x, .0012) for x in np.linspace(-.04, .17, 10)], .0034, "gold", shoulder)
    line([pauldron_pt(s, fi, .150, .0014) for fi in np.linspace(-1, 1, 14)], .0042, "gold", shoulder)              # the lip at the outer end
    # the gold cross on the outer half of the dome, at the front of its crown
    for a_, b_ in (((.075, -.05), (.075, .62)), ((.105, .16), (.040, .16))): line([pauldron_pt(s, a_[1] + (b_[1] - a_[1]) * t, a_[0] + (b_[0] - a_[0]) * t, .0026) for t in np.linspace(0, 1, 6)], .0058, "gold", shoulder, sides=4)
    for x, fi in ((.075, -.05), (.075, .62), (.105, .16), (.040, .16)): ball(pauldron_pt(s, fi, x, .0026), (.0085, .0085, .0085), "gold", shoulder, n=6, m=4)
    # the flange beside the neck
    cols_ = np.linspace(-1, 1, 5); flg = [[U((s * (.108 + .060 * (1 - t) + .020 * (1 - abs(q)) * t), .014 - q * (.104 - .040 * t), 1.210 + .050 * t - .014 * abs(q) ** 1.5)) for q in cols_] for t in np.linspace(0, 1, 6)]
    first = len(V); slab(flg, .005, "steel", shoulder, edge="gold", edge_r=.0034)
    for i in range(6):
        for j in range(5): TONE[first + i * 5 + j] = .62 + .20 * (1 - i / 5) - .20 * abs(cols_[j]); TONE[first + (6 + i) * 5 + j] = .14

# ---------------------------------------------------------------- the short cape over the upper arm: a sleeve of cream cloth from under the pauldron to the elbow, wavy at the hem. It is fixed to the arm (it turns with it), 1.6 cm clear of the steel, so that the arm never goes through it in a fall
def sleeve_pt(s, t, a, rise):
    r = float(np.interp(t, [.080, .120, .137, .150, .190], [.056, .068, .076, .081, .081])) + .0035 * math.sin(5 * a + 7 * t)
    return onarm(s, t, a, r)
for s in (1, -1):
    k = "L" if s > 0 else "R"; lame_ = there(lambda p, k=k: {f"Fix_{k}_ArmTop": .8, f"Fix_{k}_Deltoid": .2}, "arm"); n_a = 11 if LOW else 19; qs = np.linspace(-1.70, 1.70, n_a); m_ = 6
    hem = lambda q: .176 + .008 * math.cos(2.4 * q) + .004 * math.sin(6 * q)
    g = [[sleeve_pt(s, .080 + (hem(q) - .080) * i / (m_ - 1), q, 0) for q in qs] for i in range(m_)]; first = len(V); slab(g, .005, "cream", lame_, edge="gold", edge_r=.0030)
    for i in range(m_):
        for j in range(n_a): TONE[first + i * n_a + j] = max(0, min(1, .70 + .12 * math.sin(4 * qs[j] + 2 * i / m_) - .20 * (i == 0) - .18 * abs(qs[j]) / 1.7)); TONE[first + (m_ + i) * n_a + j] = .45

# ---------------------------------------------------------------- belts: the broad one with a gold buckle, and the strap for the sword that crosses his hips
def girth(z, a, off): return shirt(z, a, off + .004)
def belt(z, wide, off, colour, w, thick=.007, n=None):
    n = n or (44 if LOW else 80); A = np.linspace(-math.pi, math.pi, n, False); r = [[girth(z(a) + d, a, off + thick) for a in A] for d in (wide, wide * .8, 0, -wide * .8, -wide)] + [[girth(z(a) + d, a, off) for a in A] for d in (-wide, wide)]; k = len(r); first = len(V)
    add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, w)
    tone(first, [n] * k, lambda i, u: ((.80, .60, .56, .52, .30)[i] + .16 * bump(u, .42, .05) - .16 * bump(u, .5, .04)) if i < 5 else .1)
belt(lambda a: .935, .0235, .002, "leather", onbody, .006)
on_belt = lambda x, y=0, off=0: at_x(shirt, x, .935 + y, .0115 + off)
frame(on_belt(-.012, 0, .008), (1, 0, 0), (0, 0, 1), .021, .028, .0036, "gold", onbody); slab([[on_belt(-.012 + q * .016, y, .010) for q in (-1, 0, 1)] for y in (.012, .0, -.012)], .006, "gold", onbody)
line([on_belt(-.012, y, .012) for y in (-.014, .014)], .0022, "dleather", onbody)
def hipway(p): return pelvis(p)
hipw = there(hipway, "pelvis")
hangers = []
for x0, z0, x1, z1 in ((-.105, .930, .112, .842),):          # the strap across the tabard to the sword
    pts = [U((x, -.139 - .004 * math.sin(math.pi * t), z0 + (z1 - z0) * t)) for t in np.linspace(0, 1, 10) for x in [x0 + (x1 - x0) * t]]
    slab([[p + U((0, 0, d)) for d in (-.0105, .0105)] for p in pts], .0055, "leather", hipw)
    frame(pts[7] + U((0, -.004, 0)), (1, 0, .3), (0, 0, 1), .010, .014, .0024, "gold", hipw)
    tail = [pts[-1], U((.150, -.112, .832)), U((.160, -.082, .826)), U((.158, -.052, .832))]
    slab([[p + U((0, 0, d)) for d in (-.0105, .0105)] for p in tail], .0055, "leather", hipw)
    for x, z in ((.108, .845), (.150, .835)): rivet(U((x, -.142 if x < .12 else -.119, z)), hipw, .0036, "gold")

# ---------------------------------------------------------------- the tabard: a long panel of cream before his legs, gold edges, the gold fleur-de-lis near its point
APR = [APRONS, AROWS]; us_a = np.linspace(0, 1, APRONS); hang_a = hang("Apron", us_a, AROWS)
def apron_tie(u, v, p):
    own = step(.0, .20, v); top_ = pelvis(tuple(Hg(p))); out = {n: x_ * (1 - own) for n, x_ in top_.items()}
    for n, x_ in hang_a(u, v).items(): out[n] = out.get(n, 0) + x_ * own
    return best4(out)
def apron_lit(u, v): return .64 + .06 * math.sin(math.tau * (u * 2.2 + .1)) * v - .22 * step(.0, .05, .05 - v) - .10 * step(.80, 1, v)
def apron_out(u, v): return "cream"
cols_a = 7 if LOW else 11
cloth(lambda u, v: apron_pt(u, v, .0), np.linspace(0, 1, 8 if LOW else 14), cols_a, .005, apron_tie, "cream", "lining", Hs, .013, "gold", U((0, .02, .6)), light=apron_lit, under=lambda u, v: .5)
aw = on_sheet(lambda u, v: apron_pt(u, v, .0), apron_tie, Hs)
def on_apron(x, v, off=.004):
    u = .5 + x / (2 * float(np.interp(v, [0, .12, .5, .86, 1], [.105, .094, .078, .076, .076]))); return apron_pt(u, v, off)
for s in (1, -1): line([on_apron(s * .060, v, .004) for v in np.linspace(.06, .90 - .20 * abs(0), 9)], .0020, "gold", aw)
line([on_apron(-.060, .88, .004), on_apron(-.058, .93, .004)], .0018, "gold", aw)
def flour():
    """The fleur-de-lis near the point of the tabard, in gold: a stem, a middle petal and two curls each side."""
    c = (.0, .812)
    for pts, r in (([(0, .60), (0, .66), (0, .72), (0, .78), (0, .84)], .0058), ([(0, .78), (.006, .72), (.010, .66), (.0, .62)], .0040)):
        line([on_apron(x, v, .0065) for x, v in pts], r, "gold", aw, sides=4)
    for s in (1, -1):
        for arc in ([(0, .70), (s * .018, .72), (s * .034, .76), (s * .042, .70), (s * .036, .66), (s * .024, .66)], [(0, .76), (s * .014, .80), (s * .030, .82), (s * .036, .78)], [(0, .66), (s * .010, .62), (s * .022, .60), (s * .034, .62)]):
            line([on_apron(x, v, .0065) for x, v in smooth_(arc, 3)], .0034, "gold", aw, sides=4)
    ball(on_apron(0, .600, .0065), (.0075, .005, .0075), "gold", aw, n=6, m=4)
flour()

# ---------------------------------------------------------------- the hips: steel plates over the outer front of the thighs, pointed below, gold along their edges
def tasset_pt(s, q, t):
    """q: -1 towards the middle of the thigh, 1 to the side; t: 0 at the belt, 1 at the point."""
    a = math.radians(-30 + 125 * (q + 1) / 2); zlow = .700 - .055 * max(0.0, 1 - abs(q + .1) / 1.1) ** 1.2; z = .862 + (zlow - .862) * t; R = .097 + .024 * t ** 1.5
    return U((s * (.082 + math.sin(a) * R), -.004 - math.cos(a) * R, z))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); tw = there(lambda p, w=w: pelvis(p) if p[2] > .84 else w(p), "pelvis"); cols = np.linspace(-1, 1, 8 if LOW else 11); rows_t = np.linspace(0, 1, 6 if LOW else 8)
    g = [[tasset_pt(s, q, t) for q in cols] for t in rows_t]; first = len(V); slab(g, .006, "steel", tw); n_c, n_r = len(cols), len(rows_t)
    for i in range(n_r):
        for j in range(n_c): TONE[first + i * n_c + j] = .62 + .30 * bump(cols[j], .3, .4) - .16 * abs(cols[j] - .3) - .12 * step(.7, 1, rows_t[i]); TONE[first + (n_r + i) * n_c + j] = .14
    line([g[0][j] for j in range(n_c)] + [g[i][-1] for i in range(1, n_r)] + [g[-1][j] for j in range(n_c - 2, -1, -1)] + [g[i][0] for i in range(n_r - 2, 0, -1)], .0038, "gold", tw, closed=True)
    for i in (2, 3, 4, 5): line([g[i][j] for j in range(n_c)], .0022, "gold" if i % 2 else "iron", tw)

# ---------------------------------------------------------------- legs: black trousers, poleyns with a gold cross, three lames, greaves of white steel, gold at the ankle, sabatons of steel
LN = 22 if LOW else 34; A = np.linspace(-math.pi, math.pi, LN, False); LEGX = .082
first = len(V); A_ = np.linspace(-math.pi, math.pi, N_, False); loft([[shirt(max(.86, z), a, -.004 - .010 * step(.86, .76, z)) + U((0, 0, min(0, z - .86))) for a in A_] for z in (.90, .86, .82, .785, .765)], "black", onbody)
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg"); knee = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"Fix_{k}_Knee": t})(step(.36, .45, p[2])), "leg")
    legw = lambda p, f=w: pelvis(p) if p[2] > .84 else f(p); legw.region = "leg"
    TR = [(.86, .056, .058, .086, -.004), (.80, .068, .068, .094, -.004), (.74, .076, .075, .096, -.004), (.66, .080, .078, .092, -.002), (.58, .081, .078, .088, .000), (.52, .082, .079, .088, .002), (.47, .082, .078, .087, .003), (.435, .080, .074, .084, .005), (.408, .074, .064, .072, .008), (.390, .070, .056, .062, .011)]
    if not LOW: TR = [tuple(np.interp(z, [r[0] for r in TR[::-1]], [r[q] for r in TR[::-1]]) if q else z for q in range(5)) for z in np.linspace(.86, .390, 20)]
    first = len(V); loft([[U((s * (x + rx * math.sin(a)), y - ry * math.cos(a), z)) for a in A] for z, x, rx, ry, y in TR], "black", legw)
    tone(first, [LN] * len(TR), lambda i, u: .40 + .12 * bump(u, .40, .06) - .12 * bump(TR[i][0], .84, .05))
    # greave: white steel along the whole shin, its upper edge under the lames; the leg is stiff steel in front and behind
    BOOT = [(.395, .0500, .0600, .012), (.372, .0505, .0625, .013), (.345, .0485, .0625, .015), (.31, .0465, .0600, .018), (.27, .0435, .0575, .022), (.22, .0405, .0545, .027), (.17, .0375, .0520, .032), (.130, .0370, .0530, .035), (.105, .0385, .0545, .035), (.080, .0400, .0570, .031)]
    def shank(z, a, off=0): rx, ry, y = (float(np.interp(z, [r[0] for r in BOOT[::-1]], [r[q] for r in BOOT[::-1]])) for q in (1, 2, 3)); return U((s * (LEGX + (rx + off) * math.sin(a)), y - (ry + off) * math.cos(a), z))
    first = len(V); loft([[shank(r[0], a) for a in A] for r in BOOT], "steel", w); tone(first, [LN] * len(BOOT), lambda i, u: .66 + .26 * bump(u, .42, .07) - .22 * bump(u, .68, .12) - .20 * (i == 0) - .12 * (i > 7))
    line([shank(z, 0, .0010) for z in np.linspace(.36, .13, 9)], .0034, "gold", w); line([shank(z, math.pi / 2 * (1 if s > 0 else -1) * 0 + deg(88), .0010) for z in np.linspace(.36, .13, 6)], .0022, "gold", w)
    for z in (.350, .262, .165):          # three straps of brown leather with a gold stud
        first = len(V); loft([[shank(z + d, a, o_) for a in A] for d, o_ in ((.009, .0005), (.008, .0040), (-.008, .0040), (-.009, .0005))], "leather", shin); tone(first, [LN] * 4, lambda i, u: (.4, .74, .56, .3)[i] + .16 * bump(u, .40, .06))
        rivet(shank(z, deg(104), .0075), shin, .0040, "gold")
    # knee: the poleyn, a pointed plate with a gold cross and a gold hood above it; under it three lames
    def kn(x, z, y): return U((s * (LEGX + x), y, z))
    KN = [(.474, .001, -.132, 0), (.458, .020, -.126, .003), (.438, .040, -.116, .010), (.418, .054, -.110, .024), (.398, .052, -.112, .024), (.378, .048, -.102, .022), (.358, .026, -.088, .010), (.342, .002, -.080, .0)]; g = []
    for z, half_, y, bend in KN: g.append([kn(half_ * q, z + .010 * abs(q) * (1 if z < .42 and z > .37 else 0), y + bend * abs(q) ** 1.5 * 1.3) for q in (-1, -.55, 0, .55, 1)])
    first = len(V); slab(g, .006, "steel", knee)
    for i in range(8):
        for j in range(5): TONE[first + i * 5 + j] = ((.70, .82, .92, .96, .84) if i < 4 else (.50, .60, .68, .72, .62))[j]; TONE[first + 40 + i * 5 + j] = .12
    line([r[0] for r in g] + [r[-1] for r in g[::-1]], .0040, "gold", knee, closed=True)
    line([g[i][2] + U((0, -.0012, 0)) for i in range(1, 7)], .0062, "gold", knee, sides=4); line([g[i][j] + U((0, -.0012, 0)) for j in (0, 1, 2, 3, 4) for i in [3]], .0052, "gold", knee, sides=4)
    hood = [[kn(.062 * q, z0 + .010 * (1 - q * q), -.112 - .022 * (1 - q * q) * 0 - .012 * (z0 - .47) / .03 * 0) for q in (-1, -.5, 0, .5, 1)] for z0 in (.486, .492, .500, .508)]
    first = len(V); slab(hood, .008, "gold", knee)
    for i in range(4):
        for j in range(5): TONE[first + i * 5 + j] = .78 - .10 * i + .10 * bump(j / 4, .3, .2); TONE[first + 20 + i * 5 + j] = .12
    for q in (.5, 1.0, 1.5):          # the lames: three overlapping plates that point down in front
        z0 = .342 - q * .016 + .004; first = len(V); loft([[U((s * (LEGX + (.052 + .002 * q) * math.sin(a)), -.088 - (.056 + .002 * q) * math.cos(a) + .006 * q, z0 - .007 * max(0, -math.cos(a)) * 1.3 + .004)) for a in A] for dz in (.012, .006, -.004, -.010)], "steel", knee)
        tone(first, [LN] * 4, lambda i, u: (.60, .80, .62, .28)[i] + .14 * bump(u, .5, .1))
    # a ring of gold and a flared steel guard over the instep
    first = len(V); loft([[shank(z, a, o) for a in A] for z, o in ((.128, .0005), (.125, .0035), (.110, .0045), (.106, .0005))], "gold", shin); tone(first, [LN] * 4, lambda i, u: (.5, .8, .6, .3)[i] + .12 * bump(u, .3, .08))
    # sabaton
    SHOE = [(.091, .018, .016, .070), (.084, .034, .014, .098), (.060, .0405, .014, .112), (.025, .0420, .014, .108), (-.010, .0425, .014, .096), (-.045, .0460, .014, .076), (-.080, .0490, .014, .062), (-.108, .0440, .014, .052), (-.128, .0310, .014, .042), (-.141, .0140, .018, .032)]
    fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1])), "leg"); n = 14 if LOW else 22; q_ = np.linspace(0, math.tau, n, False)
    look = lambda y, j: float(np.interp(-y, [-r[0] for r in SHOE], [r[j] for r in SHOE]))
    def hoop(y, off=0, low=0): h_, z0, z1 = look(y, 1) + off, look(y, 2) - off * low, look(y, 3) + off; c_, d = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * (LEGX + .003) + math.copysign(abs(math.cos(a)) ** .72, math.cos(a)) * h_, y, c_ + math.copysign(abs(math.sin(a)) ** .72, math.sin(a)) * d)) for a in q_]
    first = len(V); loft([hoop(r[0]) for r in SHOE], "steel", fw); tone(first, [n] * len(SHOE), lambda i, u: .60 + .30 * math.sin(math.tau * u) + .10 * (i < 4))
    def cap(ys, colour="steel", o=.0035):
        first = len(V); rs = [hoop(y, o) for y in ys]; loft(rs, colour, fw); tone(first, [n] * len(ys), lambda i, u: .56 + .34 * math.sin(math.tau * u) + .18 * bump(u, .16, .05)); return rs
    toe = cap((-.070, -.084, -.098, -.112, -.126, -.136, -.1425)); line([p + U((0, .001, 0)) for p in toe[0]], .0034, "gold", fw, closed=True)
    for y in (-.092, -.106, -.120): line([p + U((0, .0008, 0)) for p in hoop(y, .0050)], .0018, "iron", fw, closed=True)
    cap((.050, .066, .080, .088, .0925))
    g = [[U((s * (LEGX + .003) + x * w_, y, z - 9.0 * x * x - (.004 if abs(x) > .03 else 0))) for x in (-.040, -.022, 0, .022, .040)] for y, z, w_ in ((.004, .134, .80), (-.020, .113, .88), (-.046, .088, .98))]; first = len(V); slab(g, .006, "steel", fw)
    for i in range(3):
        for j in range(5): TONE[first + i * 5 + j] = (.66, .80, .92, .76, .56)[j] - .08 * i
    line([p for p in g[0]] + [g[1][-1]] + [p for p in g[2][::-1]] + [g[1][0]], .0036, "gold", fw, closed=True)
    hs = [[U((s * (LEGX + .003) + x * .036, .060 + .006 * math.cos(x * 1.4), z)) for x in (-1, -.5, 0, .5, 1)] for z in (.090, .070, .050, .030, .012)]; slab(hs, .006, "leather", fw)
    def sole(ys, z0, z1, o): loft([[U((s * (LEGX + .003) + q * (look(y, 1) + o), y, z)) for q, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z in (z0, (z0 + z1) / 2, z1)], "dark", fw)
    sole((.094, .080, .055, .034), 0, .020, .0045); sole((.036, .010, -.030, -.070, -.100, -.122, -.138, -.146), .003, .017, .0050)

# ---------------------------------------------------------------- the short cape over the shoulders and the long cape behind: cream outside, warm grey-brown lining, gold edges, a gold band at the hem
def pleat(a, v): return .014 * v ** 1.3 * math.sin(5 * a + .8) + .008 * v * math.sin(9 * a + 1.3)
us_c = np.linspace(0, 1, CLOAKS); hang_c = hang("Cloak", us_c, CROWS)
def cloak_tie(u, v, p):
    own = step(.0, .14, v); top_ = {"J_Bip_C_UpperChest": 1}; out = {n: x_ * (1 - own) for n, x_ in top_.items()}
    for n, x_ in hang_c(u, v).items(): out[n] = out.get(n, 0) + x_ * own
    return best4(out)
def cloak_out(u, v): return "gold" if .935 < v < .952 else "cream"
def cloak_lit(u, v): return .64 + .20 * math.sin(math.tau * (u * 7.5) + 2 * v) * step(.05, .4, v) + .08 * math.sin(math.tau * u * 17 + 3 * v) * v - .16 * step(.86, 1.0, v) * 0 - .22 * step(.10, .0, v)
cloth(lambda u, v: cloak_pt(u, v, pleat(cloak_a(u, v), v)), np.linspace(0, 1, 14 if LOW else 20), 22 if LOW else 40, .006, cloak_tie, cloak_out, "lining", UCs, .011, "gold", U((0, .05, .7)), light=cloak_lit, under=lambda u, v: .56 - .22 * step(.0, .5, v) * 0 - .10 * v)
cw = on_sheet(lambda u, v: cloak_pt(u, v, .0), cloak_tie, UCs)
def on_cloak(u, v, off=.004): return cloak_pt(u, v, off + pleat(cloak_a(u, v), v))
# on the back: a gold cross on the short cape; at the hem two lines and a row of leaves
for v in (.900, .910, .920): line([on_cloak(u, v) for u in np.linspace(.03, .97, 48 if not LOW else 24)], .0042, "gold", cw)
for i in range(22 if not LOW else 12):          # a row of small diamonds above the band, as on the sheet
    u = .06 + .88 * i / (21 if not LOW else 11); line([on_cloak(u, .850), on_cloak(u + .012, .870), on_cloak(u, .890), on_cloak(u - .012, .870), on_cloak(u, .850)], .0028, "gold", cw, sides=4, closed=True)
def leaf(u0, v0, du, dv, r=.0040): line([on_cloak(u0 + du * a, v0 + dv * b) for a, b in ((0, -1), (.5, -.3), (1, 0), (.5, .3), (0, 1), (-.5, .3), (-1, 0), (-.5, -.3))], r, "gold", cw, sides=4, closed=True)
leaf(.5, .72, .030, .085); leaf(.5, .72, .085 * .42, .030)          # the star diamond in the middle of the hem, with a small one inside
for u0, v0, s_ in ((.32, .79, .55), (.68, .79, .55), (.16, .76, .42), (.84, .76, .42)): leaf(u0, v0, .020 * s_ * 2, .062 * s_ * 1.5)          # leaves to both sides
for side, k in ((1, "L"), (-1, "R")):
    us_m = np.linspace(0, 1, MANTLES); hang_m = hang(f"Mantle{k}", us_m, MROWS)
    def mantle_tie(u, v, p, hang_m=hang_m):
        own = step(.0, .22, v); top_ = trunk(tuple(UCg(p))); out = {n: x_ * (1 - own) for n, x_ in top_.items()}
        for n, x_ in hang_m(u, v).items(): out[n] = out.get(n, 0) + x_ * own
        return best4(out)
    mp = lambda u, v, side=side: mantle_pt(mantle_a(side, u, v), v, .0)
    cloth(mp, np.linspace(0, 1, 9 if LOW else 13), 10 if LOW else 17, .006, mantle_tie, lambda u, v: "gold" if .925 < v < .955 else "cream", "lining", UCs, .010, "gold", U((0, .02, 1.1)), light=lambda u, v: .70 + .14 * math.sin(math.tau * u * 3.5 + 3 * v) * v - .20 * step(.14, .0, v), under=lambda u, v: .50)
# the gold cross and the scrolls on the back of the short cape, tied to the chains of the half of the cape they lie on
usm = np.linspace(0, 1, MANTLES); hl_, hr_ = hang("MantleL", usm, MROWS), hang("MantleR", usm, MROWS)
def back_tie(u, v, p):
    own = step(.0, .22, v); top_ = trunk(tuple(UCg(p))); out = {n: x_ * (1 - own) for n, x_ in top_.items()}
    for n, x_ in (hl_ if u < .5 else hr_)(1.0, v).items(): out[n] = out.get(n, 0) + x_ * own
    return best4(out)
MB = lambda x, v, off=.005: mantle_pt(math.pi - math.asin(max(-1, min(1, x / (.124 + .170 * v ** .95)))), v, off)
mw_back = on_sheet(lambda u, v: mantle_pt(math.pi + (.5 - u) * .5, v, 0), back_tie, UCs)
for a_, b_ in (((0, .30), (0, .82)), ((-.052, .56), (.052, .56))): line([MB(a_[0] + (b_[0] - a_[0]) * t, a_[1] + (b_[1] - a_[1]) * t) for t in np.linspace(0, 1, 7)], .0052, "gold", mw_back, sides=4)
for x, v in ((0, .30), (0, .82), (-.052, .56), (.052, .56)): ball(MB(x, v), (.0075, .0075, .0075), "gold", mw_back, n=6, m=4)

# ---------------------------------------------------------------- hair: fair, combed back and up from a parting on the right of his brow, short at the sides and behind
LOWCUT = ((0, 50, 58, 66, 76, 86, 100, 112, 125, 140, 180), (1.650, 1.650, 1.622, 1.598, 1.583, 1.588, 1.578, 1.546, 1.506, 1.482, 1.470))
def el_of(z, off=0): return math.asin(max(-1, min(1, (z - MID.z) / (SIZE.z + off))))
def onskin(az, z, off):
    """A place on the skin of the head as it is, at an angle and a height."""
    a = az; d = U((math.sin(a), -math.cos(a), 0)); top_ = U((0, .020, z)); hit = HEADTREE.ray_cast(top_ + d * .40, -d, .40); r = (hit[0] - top_).length if hit[0] is not None and (hit[0] - top_).dot(d) > 0 else 1
    zf = 1.3236 + .8802 * (z - 1.4693); deep = float(np.interp(zf, (1.320, 1.335, 1.36, 1.38, 1.40, 1.42, 1.50), (.055, .059, .070, .079, .083, .083, .079))) / .836; lim = 1 / math.hypot(math.sin(a) / (.081 / .766), math.cos(a) / deep)
    return top_ + d * (min(r, lim) + off + .0015)
ns = 40 if LOW else 72; AZ = np.linspace(deg(53), math.tau - deg(53), ns); T_ = np.linspace(0, 1, 9 if LOW else 16)
lowz = lambda a: float(np.interp(degs(a), *LOWCUT)); TOP_ = 1.640; rows = [[onskin(a, lowz(a) + (TOP_ - lowz(a)) * t, .0030) for a in AZ] for t in T_]
for _ in range(2):
    for r in rows: r[1:-1] = [(r[i - 1] + r[i] * 2 + r[i + 1]) / 4 for i in range(1, ns - 1)]
first = len(V); slab(rows, .006, "hair", HEADW, "HAIR"); TONE.update({first + i * ns + j: .50 + .14 * math.sin(31 * AZ[j]) * (T_[i] < .8) - .26 * step(.60, .9, T_[i]) + .10 * (T_[i] > .5) for i in range(len(T_)) for j in range(ns)})
# the fair hair as one mass under the locks
CAPLOW = ((-180, -140, -115, -90, -66, -45, -28, -14, -4, 8, 22, 45, 66, 90, 115, 140, 180), (1.384, 1.390, 1.402, 1.424, 1.438, 1.441, 1.444, 1.446, 1.440, 1.444, 1.446, 1.441, 1.438, 1.424, 1.402, 1.390, 1.384)); n_ = 40 if LOW else 80; A = np.linspace(-180, 180, n_, False); capz = lambda a: float(np.interp(a, *CAPLOW)); ups = np.linspace(0, 1, 8 if LOW else 16); first = len(V)
def groove(a, t): return -.0020 * (.5 + .5 * math.cos(math.radians(a) * 13 + 3.2 * t)) * math.sin(math.pi * min(1, .12 + t))
loft([[head_at(mass(a, capz(a), -.012)) for a in A]] + [[head_at(mass(a, capz(a) + (1.497 - capz(a)) * t, groove(a, t))) for a in A] for t in ups], "hair", HEADW, "HAIR"); tone(first, [n_] * (len(ups) + 1), lambda i, u: .42 + .14 * math.cos(math.tau * u * 13 + 3.2 * ups[max(0, i - 1)])); TONE.update({first + n_ * (len(ups) + 1) + i: .3 for i in range(2)})
def tuft_w(name, pts):
    f = follow(f"Hair_lock_{name}", [U(p) for p in eased(pts, 5)])
    def w(p): d = (U(p) - MID).length - SIZE.x; own = step(.018, .055, d); q = {n: v * own for n, v in f(p).items()}; q["J_Bip_C_Head"] = 1 - own; return best4(q)
    w.region = None; return w
for j_, (name, (pts, wide)) in enumerate(TUFTS.items()):
    thin = name.startswith("fringe"); w = tuft_w(name, pts); shape = (lambda u: (.35 + .65 * min(1, 2.4 * u)) * (1 - .98 * max(0, (u - .45) / .55) ** 1.35)) if not thin else (lambda u: (1 - .96 * u ** 1.5)); n = 12 if LOW else 20; first = len(V); lock(pts, wide, "hair", .36 if not thin else .55, w, shape=shape, n=n)
    shade(first, n, 8, lambda u, g: max(0, .56 + .36 * bump(u, .40, .12) * (math.sin(g) > .2) - .30 * max(0, math.cos(g + (j_ % 2) * math.pi)) ** 1.3 + .05 * math.sin(j_ * 1.7) + .06 * u))
# the goatee and the light stubble along the jaw, drawn on the skin of the face
def face_tree():
    v, f = [], []
    for p in face.data.polygons:
        if "_Face_00_SKIN" in face.data.materials[p.material_index].name: q = [face.matrix_world @ face.data.vertices[i].co for i in p.vertices]; f.append(list(range(len(v), len(v) + len(q)))); v += q
    return BVHTree.FromPolygons(v, f)
FACETREE = face_tree()
def on_face(az, z, off=.0020):
    d = U((math.sin(az), -math.cos(az), 0)); top_ = U((0, .030, z)); hit = FACETREE.ray_cast(top_ + d * .30, -d, .30)
    return (hit[0] + hit[1] * off) if hit[0] is not None else top_ + d * .075
def beard(az0, az1, zlow, zhigh, cols, rows_n, off, colour="hair"):
    """A patch on the face: zlow and zhigh are functions of the angle in degrees; the skin is found by a ray, so it follows the chin."""
    AZb = np.radians(np.linspace(az0, az1, cols)); g = [[on_face(a, zlow(math.degrees(a)) + (zhigh(math.degrees(a)) - zlow(math.degrees(a))) * t, off) for a in AZb] for t in np.linspace(0, 1, rows_n)]
    first = len(V); slab(g, .0040, colour, HEADW, "HAIR"); TONE.update({first + i * cols + j: .50 + .12 * math.sin(40 * AZb[j]) - .12 * (i == 0) for i in range(rows_n) for j in range(cols)})
beard(-46, 46, lambda a: 1.4335 + .030 * (abs(a) / 46) ** 2.2, lambda a: 1.472 - .022 * (abs(a) / 46) ** 1.6, 13 if LOW else 21, 5 if LOW else 8, .0022)
beard(34, 96, lambda a: 1.440 + .075 * ((a - 34) / 62) ** 1.3, lambda a: 1.462 + .090 * ((a - 34) / 62) ** 1.1, 6 if LOW else 10, 3 if LOW else 4, .0012)
beard(-96, -34, lambda a: 1.440 + .075 * ((-a - 34) / 62) ** 1.3, lambda a: 1.462 + .090 * ((-a - 34) / 62) ** 1.1, 6 if LOW else 10, 3 if LOW else 4, .0012)

# ---------------------------------------------------------------- the spear in the right fist: a flat blade with a gold middle, a star of gold round a blue stone, a gold neck, a brown shaft, a gold foot. Measured from the sheet in rows (PXM per row); drawn in the grown file on the bone Staff, .80 in size
SP_ = lambda row: (718 - row) * PXM - .860            # metres along the spear from the fist, positive to its point
stf = fixed_("Staff"); _rh = stand("R_Hand"); _grip = U((_rh.x - .0747, _rh.y - .006, _rh.z - .0246)); STAFF_ = JOINT["J_Bip_R_Hand"] + (_grip - _rh) / SIZES["J_Bip_R_Hand"]
def ST(along, aside=0, deep=0): return STAFF_ + U((aside, -along, deep)) / .80
def stf_ring(t, rx, rz, m=12, ox=0): return [ST(t, ox + math.cos(g) * rx, math.sin(g) * rz) for g in np.linspace(0, math.tau, m, False)]
# the blade, flat; the gold middle on both faces
BLD = [(30, 0), (38, 2.6), (50, 6.8), (65, 9.6), (85, 12), (110, 13.4), (130, 14.4), (150, 15.2)]; first = len(V)
loft([stf_ring(SP_(r), w * PXM, w * PXM * .13 + .0010, 10) for r, w in BLD], "silver", stf); tone(first, [10] * len(BLD), lambda i, u: (.95, .75, .55, .35, .52, .95, .55, .35, .55, .8)[round(u * 10) % 10] * (.92 if i > 4 else 1))
for sd in (1, -1):
    g = [[ST(SP_(r), q * w * PXM, sd * (w * PXM * .13 + .0022)) for q in (-1, 0, 1)] for r, w in ((34, .0), (52, 2.6), (75, 3.9), (100, 4.6), (125, 5.0), (150, 5.0))]; first = len(V); slab(g, .0030, "gold", stf); TONE.update({first + i: .66 + .16 * (i % 3 == 1) for i in range(len(g) * 3)})
g = [[ST(SP_(r), q * w * PXM, .0095) for q in (-1, 0, 1)] for r, w in ((124, .4), (132, 1.8), (150, 2.6), (170, 1.6), (176, .4))]; first = len(V); slab(g, .003, "glow", stf); TONE.update({first + i: .95 for i in range(15)})
# the guard: a ring with six points, a bar with a point at each end, the blue stone in its middle
cy = 190; ring_ = [ST(SP_(cy) + math.cos(g) * 36 * PXM, math.sin(g) * 36 * PXM, 0) for g in np.linspace(0, math.tau, 28 if not LOW else 18, False)]
tube(ring_, .0125, "gold", stf, sides=6, closed=True)
for g_ in (30, 150, 210, 330):          # four points on the ring, at the diagonals
    a = math.radians(g_); d = (math.cos(a), math.sin(a)); perp = (-d[1], d[0])
    def pk(r, w): return ST(SP_(cy) + d[0] * r * PXM + perp[0] * w, d[1] * r * PXM + perp[1] * w, 0)
    slab([[pk(r, -w), pk(r, w)] for r, w in ((34, .0115), (44, .0070), (58, .0008))], .0085, "gold", stf)
bar = [(-57, .4), (-45, 6), (-14, 9), (14, 9), (45, 6), (57, .4)]
slab([[ST(SP_(cy) + h * PXM, x * PXM, 0), ST(SP_(cy), x * PXM, 0), ST(SP_(cy) - h * PXM, x * PXM, 0)] for x, h in bar], .010, "gold", stf)
ball(ST(SP_(cy), 0, .0075), (.0235, .0235, .0235), "glow", stf, n=10, m=8)
ball(ST(SP_(165), 0, .0070), (.0075, .0075, .0130), "glow", stf, n=6, m=4)
for x in (-14, 14):          # two small gold loops inside the ring, above and below the stone
    for y in (-16, 16): tube([ST(SP_(cy + y) + math.cos(g) * 6 * PXM, x * PXM + math.sin(g) * 6 * PXM, 0) for g in np.linspace(0, math.tau, 8, False)], .0034, "gold", stf, sides=4, closed=True)
# below the guard: a gold lantern with two loops, then a gold grip, and the shaft
lant = [(212, 3), (218, 10), (226, 17), (236, 22), (244, 18), (252, 10), (258, 5)]
loft([stf_ring(SP_(r), w * PXM, .011, 12) for r, w in lant], "gold", stf); tone(len(V) - 12 * len(lant), [12] * len(lant), lambda i, u: .60 + .24 * math.sin(math.tau * u) + .10 * (i in (2, 3)))
for sd in (-1, 1): tube([ST(SP_(236) + math.cos(g) * 7 * PXM, sd * 10 * PXM + math.sin(g) * 6 * PXM, .012) for g in np.linspace(0, math.tau, 8, False)], .0030, "gold", stf, sides=4, closed=True)
loft([stf_ring(SP_(r), w, w, 10) for r, w in ((254, .0130), (262, .0175), (272, .0178), (276, .0205), (280, .0178), (298, .0172), (302, .0205), (306, .0170), (312, .0160))], "gold", stf)
loft([stf_ring(SP_(r), .0158, .0158, 10) for r in np.linspace(312, 652, 12)], "shaft", stf); tone(len(V) - 120, [10] * 12, lambda i, u: .46 + .20 * math.cos(math.tau * (u - .35)))
loft([stf_ring(SP_(r), w, w, 10) for r, w in ((648, .0160), (652, .0188), (662, .0205), (667, .0175), (674, .0170), (682, .0210), (690, .0300), (694, .0335), (698, .0300), (707, .0175), (718, .0012))], "gold", stf)

# ---------------------------------------------------------------- the sheathed sword on his left hip: a gold pommel, a wrapped grip, a gold guard with a red stone, a brown scabbard with a gold throat and a gold tip
P0, P1 = U((FX(322), -.098, ZR(322))), U((FX(385), .012, ZR(622))); ax = (P1 - P0).normalized(); sw = fixed_("Sword", Hs); SL = (P1 - P0).length
side_ = ax.cross(U((0, 1, 0))).normalized(); depth_ = ax.cross(side_).normalized()
def sd_(t, a=0, b=0): return P0 + ax * t + side_ * a + depth_ * b
def sd_ring(t, ra, rb, m=12): return [sd_(t, math.cos(g) * ra, math.sin(g) * rb) for g in np.linspace(0, math.tau, m, False)]
loft([sd_ring(t, ra, rb) for t, ra, rb in ((-.016, .001, .001), (-.012, .012, .012), (-.002, .015, .015), (.008, .012, .012), (.014, .008, .008))], "gold", sw)
first = len(V); loft([sd_ring(t, .0105 + .0010 * (i % 2), .0105 + .0010 * (i % 2)) for i, t in enumerate(np.linspace(.014, .098, 13))], "dark", sw); tone(first, [12] * 13, lambda i, u: .28 + .30 * (i % 2))
GH = .110; first = len(V); loft([sd_ring(GH + d, a, .012) for d, a in ((0, .004), (.003, .030), (.007, .030), (.011, .010))], "gold", sw)
for q in (-1, 1): slab([[sd_(GH + .0055 + h * f - .014 * (x / .08) ** 2, q * x, 0) for f in (1, 0, -1)] for x, h in ((.016, .0095), (.040, .0088), (.062, .0070), (.082, .0035))], .010, "gold", sw)
ball(sd_(GH + .0055, 0, -.0125), (.0130, .0085, .0130), "ruby", sw, n=8, m=6)
for q in (-1, 1): ball(sd_(GH + .0055 - .010, q * .079, 0), (.0075, .0075, .0075), "gold", sw, n=6, m=4)
first = len(V); loft([sd_ring(t, ra, rb) for t, ra, rb in ((.126, .0100, .0078), (.140, .0150, .0085), (.190, .0165, .0085), (.330, .0155, .0082), (.480, .0135, .0078), (.600, .0115, .0074), (.652, .0095, .0066), (SL - .012, .0075, .0055))], "leather", sw); tone(first, [12] * 8, lambda i, u: .52 + .26 * bump(u, .25, .08) - .20 * bump(u, .75, .1) - .16 * (i == 0))
loft([sd_ring(t, ra, rb) for t, ra, rb in ((.126, .0112, .0088), (.130, .0190, .0115), (.162, .0185, .0112), (.166, .0100, .0078))], "gold", sw)
loft([sd_ring(t, ra, rb) for t, ra, rb in ((SL - .084, .0100, .0075), (SL - .080, .0118, .0086), (SL - .018, .0088, .0066), (SL, .0010, .0010))], "gold", sw)
for t in (.215, .262): loft([sd_ring(t + d, ra, ra * .62) for d, ra in ((0, .0160), (.003, .0185), (.009, .0185), (.012, .0160))], "gold", sw)

bad_ = [i for i, p in enumerate(V) if any(c != c for c in p)]; badt_ = [i for i, x in TONE.items() if x != x]; print("NAN corners", len(bad_), "NAN tones", len(badt_), "of", len(V))
if bad_:
    bounds = [0] + [len(V)]; print("first bad", bad_[:5], [tuple(V[i]) for i in bad_[:2]], "colour", [C[0] for _ in [0]])
WHOLE = False
