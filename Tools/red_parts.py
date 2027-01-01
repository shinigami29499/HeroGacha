"""red_parts.py: clothes, boots and hair of Lin after the owner's four-view sheet of 1 January 2027 (work/lin-owner-2027-01-01). Run by make_red.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Places are those of the fight body, measured on the sheet (one pixel is .00243 m): x, depth on the sheet, height. The ways into the grown body (T, L, A, H, B) and the shapes of trunk and cloth stand in make_red.py."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
def whole(f):
    """Also the small things, in both bodies."""
    def g(*a, **k):
        global WHOLE
        old, WHOLE = WHOLE, True; f(*a, **k); WHOLE = old
    return g
@whole
def line(pts, r, colour, weight, sides=4, closed=False):
    """A drawn line. tube() leaves thin closed ones out of the fight body, so these are made here."""
    if not closed: tube(pts, lambda t: r, colour, weight, sides=sides); return
    P_ = [U(p) for p in pts]; n = len(P_); mid = sum(P_, U()) / n; v = []
    for i in range(n):
        t = (P_[(i + 1) % n] - P_[i - 1]).normalized(); a = P_[i] - mid; a = (a - t * a.dot(t)).normalized(); b = t.cross(a); v += [P_[i] + (a * math.cos(q * math.tau / sides) + b * math.sin(q * math.tau / sides)) * r for q in range(sides)]
    add(v, [(i * sides + q, i * sides + (q + 1) % sides, (i + 1) % n * sides + (q + 1) % sides, (i + 1) % n * sides + q) for i in range(n) for q in range(sides)], colour, weight)
@whole
def ribbon(on, pts, wide, colour, weight, closed=False, up=.0016, thick=.0035):
    """A flat stroke on a surface. on(x, y, off): the place x aside and y up on it."""
    P = np.array(pts, float); n = len(P); g = []
    for i in range(n + (1 if closed else 0)):
        a, b = (P[(i - 1) % n], P[(i + 1) % n]) if closed else (P[max(i - 1, 0)], P[min(i + 1, n - 1)]); c = P[i % n]
        d1, d2 = c - a, b - c; d1 = d1 / (np.linalg.norm(d1) or 1); d2 = d2 / (np.linalg.norm(d2) or 1); d1 = d2 if not d1.any() else d1; d2 = d1 if not d2.any() else d2
        t = d1 + d2; t /= np.linalg.norm(t) or 1; m = np.array([-t[1], t[0]]) * wide / max(.5, abs(float(np.dot(t, d1)))); g.append([on(*(c + m * k), up) for k in (-1, 1)])
    slab(g, thick, colour, weight)
def smooth(pts, n=4):
    P = [np.array(p, float) for p in pts]; P = [2 * P[0] - P[1]] + P + [2 * P[-1] - P[-2]]; out = []
    for a, b, c, d in zip(P, P[1:], P[2:], P[3:]): out += [tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)) for t in np.arange(n) / n]
    return out + [tuple(P[-2])]
def surface(grid, colour, weight, light, kind="CLOTH", thick=0):
    """A closed sleeve of rings (thick 0) or a sheet, with painted light: light(row from 0 to 1, column from 0 to 1)."""
    first = len(V); R, N = len(grid), len(grid[0])
    if thick: slab(grid, thick, colour, weight, kind)
    else: loft(grid, colour, weight, kind)
    if len(V) == first: return
    for i in range(R):
        for j in range(N): TONE[first + i * N + j] = max(0, min(1, light(i / (R - 1), j / (N - 1 if thick else N))))
def leather(grid, thick, colour, weight, edge=None, r=.0010, light=lambda i, j: .55):
    """A piece of leather with a dark drawn edge."""
    surface(grid, colour, weight, light, thick=thick); R, N = len(grid), len(grid[0])
    if edge: line([grid[0][j] for j in range(N)] + [grid[i][-1] for i in range(1, R)] + [grid[-1][j] for j in range(N - 2, -1, -1)] + [grid[i][0] for i in range(R - 2, 0, -1)], r, edge, weight, closed=True)
def buckle(on, x, y, wide, high, weight, up=.004, bar=.0012):
    """A frame of dull gold with the leather in its middle."""
    c = .22; w, h = wide, high; ribbon(on, [(x - w, y - h * (1 - c)), (x - w * (1 - c), y - h), (x + w * (1 - c), y - h), (x + w, y - h * (1 - c)), (x + w, y + h * (1 - c)), (x + w * (1 - c), y + h), (x - w * (1 - c), y + h), (x - w, y + h * (1 - c))], bar, "bronze", weight, closed=True, up=up + .0015, thick=.0035)
g_ = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
turned = lambda a: (a + math.pi) % math.tau - math.pi

# ---------------------------------------------------------------- trunk: the black top, its neck opening and its closing line
ROUND = 48 if LOW else 80; ANGLES = np.linspace(0, math.tau, ROUND, False)
hips_ = there(pelvis, "trunk")
ZV = np.r_[np.arange(.905, 1.255, .0125 if LOW else .008), 1.256, 1.264, 1.271, 1.276]
def top_light(i, j):
    z = float(np.interp(i, np.linspace(0, 1, len(ZV)), ZV)); a = turned(j * math.tau); f = max(0, math.cos(a))
    return .50 + .30 * f * step(1.100, 1.112, z) * step(1.20, 1.15, z) - .26 * f * step(1.104, 1.096, z) * step(1.03, 1.06, z) + .10 * step(1.19, 1.22, z) + .16 * g_(abs(a), 2.5, .35) * step(1.06, 1.12, z) - .14 * g_(abs(a), math.pi, .30)
surface([[around(z, a) for a in ANGLES] for z in ZV], "vest", trunk, top_light)
for s in (1, -1): line([front(s * x, z, .0006) for x, z in smooth([(.074, 1.168), (.082, 1.135), (.081, 1.10), (.072, 1.066)])], .0007, "sole", trunk, sides=3)          # the seams over the bust
on_front = lambda x, y, off=0: front(x, y, off)
# the opening under the breast strap: bare skin with a gold edge
def opening(off, k=1): return [[front(.042 * k * u * t, 1.1455 + .0245 * t, off) for u in (-1, -.5, 0, .5, 1)] for t in np.linspace(.03, 1, 5)]
WHOLE = True; surface(opening(.0022), "skin", trunk, lambda i, j: .55 - .35 * g_(j, .5, .06) * i, "SKIN", .003); WHOLE = False
ribbon(on_front, [(-.044, 1.171), (0, 1.1452), (.044, 1.171)], .0016, "gold", trunk, up=.0032)
# the slanting closing line with its knot
ribbon(on_front, smooth([(.004, 1.237), (-.020, 1.219), (-.048, 1.202), (-.078, 1.184)]), .0018, "gold", trunk, up=.0030)
for d in (1, -1): ribbon(on_front, [(-.040 - .0018 * d, 1.2065 + .0026 * d), (-.040 - .0085 * d, 1.2065 + .0125 * d)], .0036, "gold", trunk, up=.0052, thick=.005)
ribbon(on_front, [(-.0405, 1.2060), (-.0385, 1.2075)], .0050, "bronze", trunk, up=.0070, thick=.006)

# ---------------------------------------------------------------- collar: red, high, gold on every edge, open in a V under the chin
def neck(t, a, off=0):
    """t: from the lower edge (0) to the upper (1)."""
    f = max(0, math.cos(a)); lo, hi = 1.262 - .020 * f, 1.296 - .006 * f; r = .0505 - .0055 * t + off; return T(math.sin(a) * r, -.012 + .0285 - math.cos(a) * r * 1.04 - .004 * (1 - t) * f, lo + (hi - lo) * t)
for s in (1, -1):
    open_ = lambda t: .03 + .40 * max(0, t - .12) ** 1.6; A_ = lambda t: np.linspace(open_(t), math.pi, 9 if LOW else 14)
    surface([[neck(t, s * a) for a in A_(t)] for t in np.linspace(1, 0, 5)], "collar", trunk, lambda i, j: .72 - .30 * i - .25 * step(.5, 1, j), thick=.004)
    line([neck(1, s * a, .0010) for a in A_(1)][::-1] + [neck(t, s * open_(t), .0012) for t in np.linspace(.85, 0, 7)], .0021, "gold", trunk)
    line([neck(.02, s * a, .0010) for a in A_(0)], .0015, "gold", trunk)
    for d, r in ((.0085, .0042), (.0165, .0036)): p = front(s * d, 1.2415, .0050); WHOLE = True; ball(p, (r, r * .7, r), "bronze", trunk, n=8, m=5); WHOLE = False

# ---------------------------------------------------------------- harness: one strap over each shoulder, crossing on the back, and a belt over the breast
def strap(pts, wide, off, n, colour="brown", tip=False):
    """pts: (height, angle) on the trunk."""
    q = np.array(smooth(pts, 5), float); t_ = np.r_[0, np.cumsum(np.hypot(np.diff(q[:, 0]), np.diff(q[:, 1]) * .1))]; k = np.linspace(0, t_[-1], n); q = np.stack([np.interp(k, t_, q[:, i]) for i in (0, 1)], 1); P_ = [around(z, a, off) for z, a in q]; g = []
    for i, (z, a) in enumerate(q):
        d = (P_[min(i + 1, n - 1)] - P_[max(i - 1, 0)]).normalized(); out = (around(z, a + .03, off) - around(z, a - .03, off)).cross(around(z + .003, a, off) - around(z - .003, a, off)).normalized(); side_ = d.cross(out).normalized(); w = wide * (.45 if tip and i == n - 1 else 1); g.append([P_[i] + side_ * w * u for u in (-1, 0, 1)])
    leather(g, .0034, colour, trunk, light=lambda i, j: .50 + .16 * math.sin(9 * i))
Fr = lambda x, z: (z, angle(x, z)); K_ = lambda x, z: (z, angle(x, z, True))
def unrolled(p, sign):
    """Angles that grow in one direction, so that a strap may cross the middle of the back."""
    out = [p[0]]
    for z, a in p[1:]:
        while a - out[-1][1] > math.pi: a -= math.tau
        while a - out[-1][1] < -math.pi: a += math.tau
        out.append((z, a))
    return out
for s in (1, -1):
    way = [Fr(s * .1110, 1.142), Fr(s * .1020, 1.172), Fr(s * .092, 1.200), Fr(s * .081, 1.228), (1.250, s * 1.10), (1.2545, s * 1.62), (1.246, s * 2.00), K_(s * .070, 1.229), K_(s * .050, 1.205), K_(s * .026, 1.179), K_(s * .002, 1.153), K_(-s * .032, 1.125), K_(-s * .068, 1.097), K_(-s * .100, 1.071)]
    strap(unrolled(way, s), .0112, .0034 + (.0022 if s > 0 else 0), 24 if LOW else 44)
    strap([K_(s * .100, 1.071), (1.081, s * 1.95), (1.108, s * 1.70), Fr(s * .1110, 1.142)], .0108, .0032, 11 if LOW else 16)
    strap([Fr(s * .0910, 1.196), Fr(s * .0965, 1.176), Fr(s * .1010, 1.152)], .0080, .0070, 5, tip=True)
    on_strap = lambda x, y, off=0, s=s: front(s * (.0915 + x - y * .22), 1.2035 + y, .0068 + off)
    buckle(on_strap, 0, 0, .0116, .0128, trunk, up=.0030)
belt_ = lambda x, y, off=0: front(x, 1.177 + .0015 * math.cos(x * 20) + y, .0048 + off)
leather([[belt_(x, y) for x in np.linspace(-.104, .104, 16 if LOW else 26)] for y in (.0100, 0, -.0100)], .0038, "brown", trunk, light=lambda i, j: .60 - .15 * i)
buckle(belt_, .052, 0, .0105, .0112, trunk, up=.0030); ribbon(belt_, [(.0690, -.0108), (.0690, .0108)], .0018, "bronze", trunk, up=.0040, thick=.004)

# ---------------------------------------------------------------- corset: two halves of brown leather, laced in red in front and behind
OPEN = lambda z: angle(.0265, z); TOPZ = lambda a: 1.0575 - .0015 * math.cos(2 * a); LOWZ = lambda a: float(np.interp(abs(a), (0, .22, .55, 1.0, math.pi / 2, 2.2, 2.75, math.pi), (.901, .901, .905, .920, .932, .930, .921, .921)))
def corset(s, a, t, off=0): z = TOPZ(a) + (LOWZ(a) - TOPZ(a)) * t; return around(z, s * a, .0062 + .0105 * step(.62, 1, t) * step(.15, .5, min(a, math.pi - a)) + off)
SEAMS = (.62, .74, 1.42, 2.36, 2.48)
for s in (1, -1):
    A_ = np.linspace(OPEN(.98), math.pi - OPEN(.98), 26 if LOW else 44)
    def warm(i, j): a = A_[0] + (A_[-1] - A_[0]) * j; return .54 + .16 * g_(a, .95, .22) + .14 * g_(a, 2.0, .25) - .26 * g_(i, .47, .10) * (.4 + .6 * g_(a, 1.45, .7)) - .14 * step(.86, 1, i) + .12 * step(.10, 0, i)
    leather([[corset(s, a, t) for a in A_] for t in np.linspace(0, 1, 10 if LOW else 15)], .0055, "brown", trunk, "dark", .0012, light=warm)
    for a in SEAMS: line([corset(s, a, t, .0004) for t in np.linspace(.02, .98, 9)], .0010, "dark", trunk, sides=3)
    line([corset(s, a, .045, .0004) for a in A_[1:-1]], .0009, "dark", trunk, sides=3)
LACES = (1.047, 1.024, .996, .968, .942)
for behind in (False, True):
    for z0, z1 in zip(LACES, LACES[1:]):
        for s in (1, -1): line([front(s * x, z, .0095 + .0010 * s, behind) for x, z in ((-.031, z0), (-.0265, z0 - .003), (0, (z0 + z1) / 2), (.0265, z1 + .003), (.031, z1))], .0016, "lace", trunk)
    for z in (LACES[0], LACES[-1]): line([front(x, z, .0092, behind) for x in (-.031, -.015, 0, .015, .031)], .0016, "lace", trunk)
    for z in LACES:
        for s in (1, -1): WHOLE = True; ball(front(s * .0325, z, .0090, behind), (.0038, .0032, .0038), "bronze", trunk, n=7, m=4); WHOLE = False

# ---------------------------------------------------------------- legs, measured on the sheet: height, middle, half width, front, back
LEG = [(.330, .069, .0440, -.040, .058), (.350, .0695, .0470, -.044, .058), (.377, .070, .0470, -.046, .056), (.406, .0685, .0445, -.051, .049), (.435, .0645, .0430, -.060, .039), (.464, .0610, .0445, -.069, .032), (.493, .0620, .0455, -.073, .028), (.522, .0655, .0470, -.078, .029), (.552, .0660, .0480, -.085, .034), (.60, .0655, .0515, -.095, .039), (.64, .0650, .0535, -.101, .044), (.69, .0650, .0560, -.106, .052), (.74, .0650, .0585, -.108, .060)]
BOOT = [(.060, .062, .0290, -.050, .033), (.085, .060, .0275, -.048, .031), (.104, .0595, .0248, -.041, .030), (.131, .0595, .0240, -.032, .030), (.150, .060, .0254, -.031, .032), (.173, .0610, .0270, -.030, .034), (.202, .063, .0303, -.032, .038), (.231, .0645, .0343, -.035, .043), (.260, .0665, .0385, -.038, .048), (.285, .0690, .0415, -.041, .051), (.318, .0695, .0450, -.044, .055), (.352, .0695, .0480, -.047, .061)]
def limb(rows, s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    x, r, f, b = (float(np.interp(z, [q[0] for q in rows], [q[k] for q in rows])) for k in (1, 2, 3, 4)); yo = float(np.interp(z, (.15, .45), (.030, .024)))
    return L(s * (x + math.sin(a) * (r + off)), (f + b) / 2 + yo - math.cos(a) * ((b - f) / 2 + off), z)
N_ = 22 if LOW else 32; AL = np.linspace(-math.pi, math.pi, N_, False)

# shorts: black, two short legs with a turned-up hem
ZS = np.r_[np.arange(.952, .752, -.0125 if LOW else -.008), .745, .738]
def crease(x, z):
    """Creases of the shorts, painted as soft shade: from between the legs up and out, below it a short one, and from the side in."""
    dark = 0
    for x0, z0, x1, z1, much in ((.012, .776, .092, .800, .60), (.014, .768, .056, .752, .45), (.118, .826, .074, .812, .45), (.116, .776, .080, .768, .36)):
        t = max(0, min(1, ((abs(x) - x0) * (x1 - x0) + (z - z0) * (z1 - z0)) / ((x1 - x0) ** 2 + (z1 - z0) ** 2))); d = math.hypot(abs(x) - x0 - (x1 - x0) * t, z - z0 - (z1 - z0) * t); dark = max(dark, much * (1 - .6 * t) * math.exp(-(d / .0065) ** 2))
    return dark
def creased(i, j): a = turned(j * math.tau); z = float(np.interp(i, np.linspace(0, 1, len(ZS)), ZS)); return crease(math.sin(a) * list(trunk_at(z))[2], z) if math.cos(a) > 0 else .6 * crease(math.sin(a) * list(trunk_at(z))[2], z)
surface([[around(z, a, .0022) for a in ANGLES] for z in ZS], "vest", hips_, lambda i, j: .42 + .16 * max(0, math.cos(turned(j * math.tau))) * step(1, .4, i) + .10 * g_(abs(turned(j * math.tau)), 2.5, .4) - .28 * g_(abs(math.sin(j * math.tau)), 0, .10) * step(.5, .9, i) - creased(i, j))
SHORT = [(.684, .0650, .0600, -.119, .062), (.712, .0650, .0600, -.118, .068), (.74, .0648, .0605, -.1165, .076), (.78, .0650, .0620, -.115, .083), (.81, .066, .058, -.110, .080)]
def short_leg(p): return pelvis(p)
for s in (1, -1):
    surface([[limb(SHORT, s, z, a) for a in AL] for z in (.808, .785, .765, .745, .728, .714, .700, .687)], "vest", hips_, lambda i, j: .40 + .16 * g_(turned(j * math.tau - math.pi), .3, .7) - .12 * g_(i, .35, .15))
    surface([[limb(SHORT, s, z, a, o) for a in AL] for z, o in ((.713, -.002), (.7125, .0032), (.700, .0038), (.6855, .0036), (.6845, -.004))], "vest", hips_, lambda i, j: .46 - .10 * i)
    line([limb(SHORT, s, .7135, a, .0014) for a in AL], .0012, "sole", hips_, closed=True)
    line([front(s * .068, z, .0026) for z in np.linspace(.905, .735, 8)], .0009, "sole", hips_, sides=3)
for s in (1, -1):                                        # and a fine drawn line in the depth of each, which sinks into the cloth at its end
    for x0, z0, x1, z1 in ((.012, .776, .084, .797), (.014, .768, .048, .755), (.116, .824, .082, .813)): line([front(s * (x0 + (x1 - x0) * t), z0 + (z1 - z0) * t - .003 * math.sin(math.pi * t), .0027 - .0022 * t ** 2) for t in np.linspace(0, 1, 7)], .0010, "sole", hips_, sides=3)
line([front(0, z, .0028) for z in np.linspace(.90, .75, 7)], .0011, "sole", hips_, sides=3); line([front(.0001, z, .0028, True) for z in np.linspace(.92, .75, 8)], .0011, "sole", hips_, sides=3)

for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg")
    # bare legs: no stocking, only the shade under the shorts and at the knee
    ZL = np.r_[np.linspace(.742, .55, 9 if LOW else 14), np.linspace(.53, .346, 10 if LOW else 16)]
    surface([[limb(LEG, s, z, a) for a in AL] for z in ZL], "skin", w, lambda i, j: (lambda z, a: .66 - .5 * step(.655, .690, z) - .30 * g_(z, .428, .016) * g_(a, 0, .55) - .16 * max(0, -math.cos(a)) - .10 * max(0, math.sin(-a)))(float(np.interp(i, np.linspace(0, 1, len(ZL)), ZL)), turned(j * math.tau - math.pi)), "SKIN")
    # ---- boots: a black shaft, brown leather in front, cuff, belts and crossed straps
    on = lambda a, z, off=0, s=s: limb(BOOT, s, z, a, off)
    zb = (.352, .347, .335, .318, .30, .285, .26, .231, .202, .173, .15, .131, .104, .085, .064)
    surface([[on(a, .351, -.004) for a in AL]] + [[on(a, z - .010 * max(0, math.cos(a)) * (z > .34)) for a in AL] for z in zb], "boot", shin, lambda i, j: .48 + .22 * g_(abs(turned(j * math.tau - math.pi)), 2.3, .35) - .10 * step(.6, 1, i))
    line([on(a, .352 - .010 * max(0, math.cos(a)), .0004) for a in AL], .0016, "sole", shin, closed=True)
    half = lambda z: float(np.interp(z, (.085, .13, .25, .272, .285, .335, .345, .351), (.72, .82, .82, .78, .60, .58, .53, .40)))
    leather([[on(half(z) * u, z + .0012 * (1 - u * u), .0010 + .0016 * step(.275, .30, z)) for u in np.linspace(-1, 1, 15)] for z in (.351, .345, .335, .315, .29, .26, .23, .20, .17, .14, .115, .090)], .0026, "brown", shin, light=lambda i, j: .62 - .20 * abs(2 * j - 1) - .14 * step(.5, 1, i) - step(.35, .42, i) * (.46 if round(j * 14) in (4, 10) else .24 if round(j * 14) in (1, 13) else -.14 if round(j * 14) in (5, 9) else 0))          # the long piece in front, up to its round tongue
    AC = np.linspace(.62, math.tau - .62, 20 if LOW else 30); lift_ = lambda a: (lambda b, t: .006 * step(2.2, 1.1, b) + .024 * (1 - math.sqrt(1 - t * t)))(min(a, math.tau - a), max(0, min(1, (1.05 - min(a, math.tau - a)) / .44)))
    leather([[on(a, .3300 - lift_(a) * (1 - t) - (.3300 - .295) * t, .0050) for a in AC] for t in (0, .5, 1)], .0045, "brown", shin, light=lambda i, j: .66 - .18 * i)
    line([on(math.pi, z, .0056) for z in (.328, .312, .298)], .0011, "dark", shin, sides=3); line([on(math.pi, z, .0008) for z in np.linspace(.262, .136, 7)], .0011, "sole", shin, sides=3)
    def hoop_(z0, z1, off, colour="brown"):
        surface([[on(a, z, o) for a in AL] for z, o in ((z0 - .0008, off - .006), (z0, off), ((z0 + z1) / 2, off + .0010), (z1, off), (z1 + .0008, off - .006))], colour, shin, lambda i, j: .62 - .20 * i)
        for z in (z0, z1): line([on(a, z, off + .0002) for a in AL], .0008, "dark", shin, closed=True)
    for d in (1, -1):                                    # crossed: from the upper belt behind the leg over the shin and back
        q = [(d * a, z) for a, z in ((-2.7, .288), (-2.3, .283), (-2.05, .277), (-1.55, .262), (-1.0, .246), (-.5, .236), (0, .2265), (.5, .217), (1.0, .208), (1.55, .198), (2.05, .191), (2.3, .188), (2.7, .183))]; q = [v_ for a_, b_ in zip(q, q[1:]) for v_ in (a_, ((a_[0] + b_[0]) / 2, (a_[1] + b_[1]) / 2))] + q[-1:]; g = []
        for i, (a, z) in enumerate(q): g.append([on(a, z + h, .0018 + (.0014 if d * s > 0 else 0) - .0012 * step(.95, 1.25, abs(a)) - .0150 * step(2.34, 2.62, abs(a))) for h in (.0084, .0056, 0, -.0056, -.0084)])
        edged = len(C); leather(g, .0030, "brown", shin, light=lambda i, j: .74 - .16 * j if .1 < j < .9 else 0)
        for i in range(len(g) - 1): C[edged + 8 * i] = C[edged + 8 * i + 6] = "sole"          # a painted edge, so that they stand out from the brown leather under them
    hoop_(.2975, .2715, .0062); hoop_(.1310, .1080, .0038)
    side_ = lambda z0, f0, s=s: (lambda x, y, off=0: on(math.pi / 2 - x / .048, z0 + y, f0 + off))
    buckle(side_(.2845, .0062), .002, 0, .0108, .0135, shin, up=.0030); buckle(side_(.1195, .0038), .002, 0, .0112, .0118, shin, up=.0030)
    # ---- the foot: black, with a brown toe cap, a heel cap and a slanting strap
    fw = there(lambda p: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1])), "leg")
    SHOE = [(.0440, .018, .030, .060), (.0425, .0245, .029, .072), (.0400, .0290, .029, .083), (.0330, .0322, .029, .0975), (.016, .0335, .029, .116), (-.010, .0345, .026, .118), (-.034, .0355, .019, .106), (-.055, .0370, .014, .0870), (-.075, .0385, .012, .0680), (-.097, .0398, .012, .0580), (-.118, .0390, .012, .0535), (-.135, .0345, .012, .0465), (-.147, .0245, .013, .0370), (-.152, .0125, .015, .0290)]
    YF = [-q[0] for q in SHOE]
    def foot(d, a, grow=0):
        r, z0, z1 = (float(np.interp(-d, YF, [q[k2] for q in SHOE])) for k2 in (1, 2, 3)); c, h = (z0 + z1) / 2, (z1 - z0) / 2; m_ = lambda v: math.copysign(abs(v) ** .78, v); x_ = .062 + .004 * step(0, -.08, d)
        return L(s * (x_ + m_(math.sin(a)) * (r + grow)), d + .030, c + m_(math.cos(a)) * (h + grow))          # a = 0 is the top, positive to the outside
    AF = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
    DS = [.0440, .0425, .0405, .015, .013, -.010, -.034, -.055, -.0745, -.0910, -.0920, -.0930, -.105, -.118, -.135, -.147, -.152] if LOW else [.0440, .0425, .0405, .015, .013, *np.linspace(.004, -.064, 7), -.0745, -.083, -.0910, -.0920, -.0930, -.102, -.112, -.123, -.133, -.141, -.147, -.152]
    tilt_ = lambda d, a: .0230 * math.cos(a) * g_(d, .014, .004)          # the cap of the heel ends in a slant
    k0 = len(C); surface([[foot(d + tilt_(d, a), a, .0016 * step(-.0915, -.0930, d) * step(-.152, -.130, d) + .0014 * step(.0135, .015, d) * step(.044, .038, d)) for a in AF] for d in DS], "boot", fw, lambda i, j: (lambda d, up: .40 + .20 * up if d > -.0925 else .46 + .16 * up + .26 * g_(d, -.120, .010) * step(.75, .95, up))(float(np.interp(i, np.linspace(0, 1, len(DS)), DS)), max(0, math.cos(turned(j * math.tau - math.pi)))))
    if len(C) > k0:                                      # the cap of the toes
        for i, d in enumerate(DS[:-1]):
            if d < -.0915 or d > .0145:
                for j in range(len(AF)): C[k0 + i * len(AF) + j] = "brown"
        for j in range(2 * len(AF)): C[k0 + len(DS[:-1]) * len(AF) + j] = "brown"
    line([foot(-.0920, a, .0009) for a in np.linspace(-1.9, 1.9, 13)], .0010, "dark", fw); line([foot(.014 + tilt_(.014, a), a, .0010) for a in np.linspace(-2.2, 2.2, 13)], .0010, "dark", fw)
    leather([[foot(d, u * (.62 + 4 * max(0, d + .050)), .0014) for u in np.linspace(-1, 1, 9)] for d in (-.016, -.026, -.036, -.047, -.058)], .0024, "brown", fw, light=lambda i, j: .58 - (.46 if round(j * 8) in (2, 6) else 0))
    # the strap over the instep, down to the sole at both sides
    along_ = lambda t, h, off: foot(-.060 + .036 * abs(t) ** 1.3 + h * (1 - .2 * abs(t)), 2.3 * t, off)
    leather([[along_(t, h, .0042) for h in (-.0115, 0, .0115)] for t in np.linspace(-1, 1, 13 if LOW else 19)], .0040, "brown", fw, light=lambda i, j: .64 - .20 * abs(2 * i - 1))
    buckle(lambda x, y, off=0: along_(.70 - y / .110, x, .0042 + off), 0, 0, .0104, .0108, fw, up=.0022)
    # sole: flat in front, a heel, an arch between them
    edge_ = lambda d: float(np.interp(-d, YF, [q[1] for q in SHOE])) + .0045
    def sole(ds, z0, z1):
        way = lambda t: [(.062 + .004 * step(0, -.08, d) + e * (edge_(d) - .0055 * (1 - t) ** 2), d + .004 * (1 - t) ** 2 * step(-.13, -.15, d)) for e, ds_ in ((1, ds), (-1, list(reversed(ds)))) for d in ds_]; rings = [[L(s * x, d + .030, z0(d) + (z1(d) - z0(d)) * t) for x, d in way(t)] for t in (0, .35, 1)]; surface(rings, "sole", fw, lambda i, j: .40 + .3 * i)
    sole((.0480, .044, .036, .024, .006, -.006), lambda d: 0, lambda d: .0310)
    sole((-.002, -.012, -.030, -.055, -.080, -.100, -.120, -.138, -.150, -.157), lambda d: .017 * step(-.045, -.004, d) + .003 * step(-.13, -.157, d), lambda d: float(np.interp(-d, (.0, .035, .08, .157), (.0300, .0210, .0142, .0152))))

# ---------------------------------------------------------------- the red cloth at her hips
def on_coat(s, w_, z):
    """Weights of a point of the cloth: the hips at the top, further down the two nearest chains and pieces."""
    low = chain_low(w_); own = step(COATTOP - .012, COATTOP - .080, z); c = min(SIDECHAINS - 1, max(0, (w_ - WS[0]) / (WS[1] - WS[0]))); i = min(SIDECHAINS - 2, int(c)); x = c - i
    r = max(0, (COATTOP - .012 - z) / (COATTOP - .012 - low)) * COATROWS - .5; j = max(0, min(COATROWS - 1, math.floor(r))); y = min(1, max(0, r - j)); n = min(j + 1, COATROWS - 1); p = coat(s, w_, z); got = {b: v * (1 - own) for b, v in trunk((p.x, p.y, max(p.z, .90))).items()}
    for a, f in ((i, 1 - x), (i + 1, x)):
        for row, h in ((j, 1 - y), (n, y)): b = f"Cloth_Skirt_{chain_no(s, a)}_{row}"; got[b] = got.get(b, 0) + f * h * own
    return best4(got)
def piece(s, w0, w1, hem, off, cols, gold):
    """One piece of cloth between two places of the side. gold: which edges are gold beside the hem."""
    at = lambda u: w0 + (w1 - w0) * u; z_ = lambda u, v: COATTOP + (hem(at(u)) - COATTOP) * v; k, first = len(C), len(V); long_ = 12 if LOW else 20
    folds_ = lambda u: math.cos(3.5 * math.tau * at(u) + .4)
    cloth(lambda u, v: coat(s, at(u), z_(u, v), off), np.linspace(0, 1, long_), cols, .0042, lambda u, v, p: on_coat(s, at(u), z_(u, v)), "red", "lining", "trunk", .0125, "gold", (0, .02, .80),
          light=lambda u, v: .55 + .30 * folds_(u) * min(1, v * 1.6) - .22 * max(0, 1 - v * 6), under=lambda u, v: .50 - .25 * folds_(u) * v)
    N = cols + 2; faces = (len(C) - k)
    for q in range(0, faces, 2):                         # an edge without gold
        b = (q // 2) % (N - 1); a = (q // 2) // (N - 1)
        if q // 2 < (N - 1) * (sum(1 for v in np.linspace(0, 1, long_) if v < .955) + 1) and a < sum(1 for v in np.linspace(0, 1, long_) if v < .955):
            if b == 0 and not gold[0] or b == N - 2 and not gold[1]: C[k + q] = "red"
coatw = lambda s: there(lambda p: on_coat(s, *nearest(s, p)), "trunk")
PLACES = {s: np.array([[tuple(coat(s, w_, z, .008)) for z in np.linspace(COATTOP, .475, 40)] for w_ in np.linspace(0, 1, 50)]) for s in (1, -1)}
def nearest(s, p): i = int(np.argmin(((PLACES[s] - np.array(tuple(p))) ** 2).sum(2))); return i // 40 / 49, COATTOP + (.475 - COATTOP) * (i % 40) / 39
SIGNX = .0128
for s in (1, -1):
    piece(s, .63, 1, hem_back, -.0035, 12 if LOW else 22, (True, True))          # the longer piece behind: its front edge shows under the hem of the other
    piece(s, 0, .69, hem_front, .0060, 15 if LOW else 26, (True, False))
    # the lattice sign in the lower front corner: woven into the cloth, so it is a patch of golden and red fields without an outline of its own. Its strokes grow out of the gold border, as on the sheet.
    SIGN = ("..#..#...", "..#..#...", "..####...", "....#....", "########.", "....#..#.", "....#..#.", "########.", "....#....", "....#....")
    rows_, cols_ = len(SIGN), len(SIGN[0]); first, k = len(V), len(C)
    def on_sign(i, j, s=s): w_ = .036 + max(-1.3, min(cols_ + .9, j if j <= cols_ else j + .3)) * SIGNX; rim = i < 0 or j < 0 or i > rows_ or j > cols_; return coat(s, w_, hem_front(w_) + .0115 + (rows_ - max(-.9, min(rows_ + .9, i))) * .0036, .0042 if rim else .0079)
    surface([[on_sign(i, j) for j in range(-1, cols_ + 2)] for i in range(-1, rows_ + 2)], "red", coatw(s), lambda i, j: .62, thick=.0012)
    for i in range(rows_):
        for j in range(cols_):
            if SIGN[i][j] == "#": C[k + 2 * ((i + 1) * (cols_ + 2) + j + 1)] = "gold"
# ornaments: a cord out of the corset, a clover of gold wire, a bead and a red tassel
for name, (_, s, w0, points) in CHARMS.items():
    tied = there(follow(name, points), "trunk"); lay = .0105; at = lambda x, z, off=0, s=s, w0=w0: coat(s, w0 + x / .30, z, lay + off)
    def wire(pts, r, tone, closed=False): first = len(V); line(pts, r, "gold", tied, closed=closed); TONE.update({i: tone for i in range(first, len(V))})
    wire([at(x, z) for x, z in smooth([(-.0125, .926), (-.0115, .912), (-.006, .901), (0, .8965), (.006, .901), (.0115, .912), (.0125, .926)], 3)], .0016, 1)
    # the knot: a cord laid in five loops, one up, two aside, two down, woven in the middle. It is stiff and lies flat, turned a little to the front or to the back: on the sheet it is as broad from there as from the side.
    c0, aside = at(0, .8755, .0045), (at(.012, .8755) - at(-.012, .8755)).normalized(); aside = (aside + U((math.copysign(.34, aside.x), 0, 0))).normalized(); tall = (at(0, .890) - at(0, .861)).normalized(); off_ = aside.cross(tall); off_ = off_ if off_.dot(U((aside.y, -aside.x, 0)) * (1 if c0.x * aside.y > 0 else -1)) > 0 else -off_; big_ = (at(.012, .8755) - at(-.012, .8755)).length / .024 * 1.08; flat_ = lambda x, z, o=0: c0 + (aside * x + tall * (z - .8755) + off_ * o) * big_
    for turn_, long_, wide in ((90, .0200, .0060), (170, .0215, .0080), (10, .0215, .0080), (236, .0200, .0066), (304, .0200, .0066), (170, .0150, .0042), (10, .0150, .0042)):
        c_, s_ = math.cos(math.radians(turn_)), math.sin(math.radians(turn_)); wire([flat_(c_ * u - s_ * v, .8755 + s_ * u + c_ * v, .0012 * math.sin(q)) for q in np.linspace(0, math.tau, 11 if LOW else 16, False) for u, v in ((-.002 + (long_ + .002) * (1 - math.cos(q)) / 2, wide * math.sin(q) * (1 - .35 * math.cos(q))),)], .00135, .55, True)
    wire([flat_(.0052 * math.cos(q), .8755 + .0052 * math.sin(q), .0022) for q in np.linspace(0, math.tau, 8, False)], .0012, .85, True)
    WHOLE = True; first = len(V); ball(at(0, .8510, .001), (.0054,) * 3, "gold", tied, n=8, m=5); TONE.update({i: .9 for i in range(first, len(V))}); top_, low_ = at(0, .8465, .003), at(.006, .7660, .006); n = 14
    first = len(V); loft([[top_.lerp(low_, t) + U((math.cos(q), math.sin(q), 0)) * r for q in np.linspace(0, math.tau, n, False)] for t, r in ((0, .0034), (.08, .0066), (.30, .0096), (.65, .0128), (.90, .0136), (.975, .0120), (1, .0070))], "tassel", tied)
    for i in range(7):
        for j in range(n): TONE[first + i * n + j] = (.85 if j % 2 else .22) - (.2 if i in (0, 5, 6) else 0)
    WHOLE = False

# ---------------------------------------------------------------- arms: bare, lightly trained; a belt on the upper arm, long bracers of leather
def around_arm(s, x, a, off=0):
    """a: 0 is behind, a quarter turn is up (the outside, once the arm hangs)."""
    r = float(np.interp(x, (.055, .080, .100, .118, .135, .155, .175, .20, .23, .26, .29, .315, .335, .36, .385), (.0355, .0385, .0405, .0410, .0395, .0365, .0335, .0315, .0315, .0310, .0290, .0275, .0275, .0290, .0305)))
    up, back_ = math.sin(a), math.cos(a); r += .0025 * g_(x, .124, .022) * max(0, up) + .0022 * g_(x, .245, .035) * max(0, -back_) + .0018 * g_(x, .222, .035) * max(0, back_)
    z0 = float(np.interp(x, (.055, .085, .11, .15), (1.190, 1.199, 1.202, 1.195))); return A(s * x, .019 + (r + off) * back_, z0 + (r + off) * up)
BRACER = [(.366, .0338), (.392, .0330), (.430, .0314), (.470, .0284), (.500, .0260), (.536, .0245), (.560, .0255), (.580, .0275), (.600, .0290)]
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); fore = there(rigid(f"J_Bip_{k}_LowerArm"), "arm"); AA = np.linspace(0, math.tau, 20 if LOW else 28, False)
    XS = (.055, .068, .080, .090, .100, .110, .120, .130, .140, .152, .165, .180, .196, .213, .230, .247, .264, .281, .296, .310, .322, .334, .346, .360, .376)
    surface([[around_arm(s, x, a) for a in AA] for x in XS], "skin", w, lambda i, j: .62 + .12 * math.sin(j * math.tau) - .10 * max(0, -math.cos(j * math.tau)), "SKIN")
    # The armhole: the cloth goes on over the root of the arm with the weights of the arm, so the round root never lies bare on the top in a punch (owner, 30 December 2026: "Lin shirt sleeve is bad").
    edge_x = lambda a: .100 - .006 * math.sin(a)
    surface([[around_arm(s, .055 + (edge_x(a) - .055) * t, a, .0036) for a in AA] for t in np.linspace(0, 1, 5 if LOW else 8)], "vest", w, lambda i, j: .45)
    line([around_arm(s, edge_x(a), a, .0036) for a in AA], .0020, "sole", w, closed=True)
    def cuff_(x0, x1, r, off, colour="brown", weight=fore):
        """A closed hoop of leather between x0 and x1; r(x, a): the limb under it."""
        surface([[r(x, a, o) for a in AA] for x, o in ((x0, -.004), (x0, off), ((x0 + x1) / 2, off + .0006), (x1, off), (x1, -.004))], colour, weight, lambda i, j: .52 + .14 * math.sin(j * math.tau))
        for x in (x0, x1): line([r(x, a, off + .0002) for a in AA], .0008, "dark", weight, closed=True)
    on_arm_ = lambda x, a, off=0, s=s: around_arm(s, x, a, off)
    cuff_(.1780, .2025, on_arm_, .0040, weight=w); outside = lambda x0, r, f0: (lambda x, y, off=0: r(x0 - y, math.pi / 2 + x / .034, f0 + off))
    buckle(outside(.1902, on_arm_, .0050), 0, 0, .0120, .0140, w, up=.0035)
    def on_fore(x, a, off=0, s=s): r = float(np.interp(x, [q[0] for q in BRACER], [q[1] for q in BRACER])) + off; return A(s * x, .019 + r * math.cos(a), 1.195 + r * math.sin(a))
    AB = np.linspace(0, math.tau, 44, False)           # four columns a rib: the upright ribs are painted
    surface([[on_fore(.3665, a, -.005) for a in AB]] + [[on_fore(x - .006 * max(0, math.sin(a)) * (x < .37), a, -.0003) for a in AB] for x in (.3665, .380, .400, .430, .460, .490, .515, .538)] + [[on_fore(.538, a, -.006) for a in AB]], "brown", fore, lambda i, j: .50 + .16 * g_(j, .25, .12) - .12 * g_(j, .75, .2) + (-.50, .06, .30, .06)[round(j * 43) % 4] * (1 if i > .25 else .25))
    line([on_fore(.3665 - .006 * max(0, math.sin(a)), a, .0002) for a in AA], .0018, "dark", fore, closed=True)
    leather([[on_fore(x, math.pi / 2 + u * h, .0040) for u in np.linspace(-1, 1, 7)] for x, h in ((.3720, .20), (.3755, .42), (.383, .56), (.396, .60))], .0040, "brown", fore, light=lambda i, j: .66)          # the round tab over the belt
    cuff_(.3960, .4270, on_fore, .0048); cuff_(.4900, .5120, on_fore, .0038); cuff_(.5170, .5400, lambda x, a, off=0: on_fore(x + .0045 * max(0, math.cos(2 * a + math.pi)) ** 2 * (x > .53), a, off + .0030 * step(.525, .540, x)), .0026)
    buckle(outside(.4115, on_fore, .0060), 0, 0, .0125, .0155, fore, up=.0040)
    leather([[on_fore(x, math.pi / 2 + u * h, .0010 + .0009 * i) for u in np.linspace(-1, 1, 9)] for i, (x, h) in enumerate(((.534, 1.15), (.552, 1.04), (.565, .84), (.575, .60), (.583, .34), (.587, .10)))], .0040, "brown", there(lambda p, k=k: {f"J_Bip_{k}_LowerArm": .75, f"J_Bip_{k}_Hand": .25}, "arm"), light=lambda i, j: .62 - .2 * i)          # the flap on the back of the hand

# ---------------------------------------------------------------- hair
SMOOTHED = {}
def one_light(first, way):
    """Which way the hair made since first faces the light. Every strand that lies flat drew two white stripes of its own (the band of light in Toon.shader goes by the height of the normal): what is combed over the head takes the normals of the head ("head"), so one band runs round it; bun, braids and nape never face up far enough for it ("side") and have only their painted light."""
    for i in range(first, len(V)): SMOOTHED[i] = way
clean = lambda u: min(1, .80 + 1.2 * u) * (1 - max(0, (u - .42) / .58) ** 1.35)          # full soon after the root, then narrower all the way to one clean point
combed = lambda u: min(1, .90 + .8 * u) * (1 - .35 * step(.65, 1, u))
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=clean, n=None, streak=.36, dark=0, shine=.34, fine=0):
    """A strand: flat towards the head, pointed at the end. One bright band across it, one edge in the shade, so that neighbours can be told apart."""
    n = n or (12 if LOW else 17); q = eased(points, n); rings = []
    for i in range(n):
        u = i / (n - 1); p = U(q[i]); d = U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); out = p - (centre or MID); out = (out - d * out.dot(d)).normalized(); a = d.cross(out); r = max(.0008, wide * shape(u))
        rings.append([p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, fine or 8, False)])
    first = len(V); loft(rings, colour, weight, "HAIR"); one_light(first, LIE); shade(first, n, fine or 8, lambda u, g: max(0, (.28 * math.cos(g * fine / 2) * min(1, 3 * u) if fine else 0) + .56 - dark + shine * math.exp(-((u - streak) / .09) ** 2) * (math.sin(g) > .3) - .42 * max(0, math.cos(g)) ** 1.5 - .12 * u))
lock = whole(lock); LIE = "head"
N = 40 if LOW else 56; AZ = np.linspace(-math.pi, math.pi, N, False)
def hairline(az): return math.radians(float(np.interp(abs(math.degrees(az)), (0, 30, 50, 68, 82, 104, 125, 180), (40, 38, 27, 10, 2, -4, -30, -44))))
k0 = len(V); capped = [[skull(az, hairline(az) + (math.radians(87) - hairline(az)) * t) for az in AZ] for t in np.linspace(0, 1, 12)]
surface([[skull(az, hairline(az), -.016) for az in AZ]] + capped, "mid", HEADW, lambda i, j: .34, "HAIR"); one_light(k0, "head")
# combed back from the fringe to the bun and to the crown braid
h_ = lambda pts: [H(*p) for p in pts]
for s in (1, -1):
    for i, (pts, wide, colour) in enumerate((([(.012, -.088, 1.508), (.012, -.020, 1.5335), (.010, .026, 1.524), (0, .052, 1.506)], .0150, "hair"), ([(.034, -.080, 1.502), (.038, -.008, 1.5290), (.028, .036, 1.5170), (.006, .058, 1.500)], .0170, "mid"),
                                             ([(.058, -.070, 1.484), (.064, .000, 1.5145), (.050, .042, 1.5050), (.014, .064, 1.492)], .0180, "hair"), ([(.074, -.060, 1.462), (.084, .006, 1.4920), (.068, .048, 1.4880), (.020, .074, 1.480)], .0180, "mid"),
                                             ([(.084, -.050, 1.440), (.0955, .010, 1.4660), (.080, .050, 1.4690), (.028, .080, 1.468)], .0170, "hair"), ([(.087, -.042, 1.418), (.0975, .010, 1.4420), (.085, .046, 1.4540), (.034, .084, 1.460)], .0120, "mid"))):
        lock([p for p in h_([(s * x, d, z) for x, d, z in pts])], wide / BIG, colour, .34, shape=combed, streak=.40 + .05 * (i % 2), shine=.02, dark=.12, fine=12)
def plait(way, wide, deep_, turns, weight, fat=.46, swell=.14, rings_=None, begin=.45):
    """A real braid of three strands, each on its own winding way: from outside over the front to the other side. way(t): the middle; wide(t), deep_(t): half the width and half the depth; turns: windings of one strand."""
    m = rings_ or int(turns * (15 if LOW else 22)); sides = 8 if LOW else 10
    for k in range(3):
        phase = lambda t: math.tau * (turns * t + k / 3); place, frame_, pts = [], [], []
        for i in range(m):
            t = i / (m - 1); c = way(t); d = (way(min(1, t + .01)) - way(max(0, t - .01))).normalized(); out = weight_out(c, d); a = d.cross(out).normalized(); q = phase(t); frame_.append((t, a, out, q)); pts.append(c + a * wide(t) * .54 * math.sin(q) - out * deep_(t) * .52 * math.sin(2 * q))
        rings = []
        for i, (t, a, out, q) in enumerate(frame_):
            d = (pts[min(i + 1, m - 1)] - pts[max(i - 1, 0)]).normalized(); b1 = (a - d * a.dot(d)).normalized(); b2 = (out - d * out.dot(d) - b1 * out.dot(b1)).normalized(); f = (1 + swell * math.cos(2 * q + .6)) * min(1, begin + 3 * t) * min(1, .55 + 5 * (1 - t))
            rings.append([pts[i] + b1 * math.cos(g) * wide(t) * fat * f + b2 * math.sin(g) * deep_(t) * .56 * f for g in np.linspace(0, math.tau, sides, False)])
        first = len(V); loft(rings, ("hair", "mid", "hair")[k], weight.tie, "HAIR"); one_light(first, "side")
        for i, (t, a, out, q) in enumerate(frame_):
            for j in range(sides):
                g = math.tau * j / sides; up_, aside = math.sin(g), math.cos(g) * math.sin(q); lit = max(0, up_ * (.95 - .35 * abs(math.sin(q))) + aside * .75); TONE[first + i * sides + j] = max(0, min(1, .02 + .54 * lit ** .8 + .42 * g_(lit, 1, .16) * max(0, -math.sin(2 * q)) - .20 * max(0, math.sin(2 * q))))
class Out:
    """Which way a braid faces, and what it is tied to."""
    def __init__(self, tie, away): self.tie, self.away = tie, away
def weight_out(c, d): o = OUTWARD(c); return (o - d * o.dot(d)).normalized()
OUTWARD = lambda c: c - MID
through = lambda P: (lambda t, q=eased(P, 41): U(tuple(np.interp(t * 40, range(41), q[:, k]) for k in range(3))))
for s in (1, -1): plait(through(h_([(s * x, d, z) for x, d, z in ((.0905, -.018, 1.413), (.0985, .010, 1.4235), (.0980, .034, 1.4375), (.086, .062, 1.4525), (.058, .084, 1.4650), (.026, .092, 1.4760))])), lambda t: .0152 / BIG * (1 - .12 * t), lambda t: .0100 / BIG, 2.2, Out(HEADW, None))
for s in (1, -1):                                        # from the parting over the temple: they cover the roots of the combed hair and of the crown braid
    lock(h_([(.008, -.040, 1.5320), (s * .050, -.030, 1.5225), (s * .084, -.026, 1.480), (s * .0955, -.026, 1.440), (s * .0950, -.028, 1.400)]), .0190 / BIG, "hair", .28, streak=.45, shine=.08, fine=12)
lock(h_([(.014, -.054, 1.5300), (.052, -.050, 1.5190), (.083, -.045, 1.480), (.0945, -.043, 1.440), (.0945, -.040, 1.400)]), .0190 / BIG, "hair", .26, streak=.45, shine=.08, fine=12)          # at her left one more, between that one and the fringe
LIE = "side"
# over the roots of the fringe: smooth strands from the crown to the front
over = lambda u: math.sin(min(1, .35 + 1.5 * u) * math.pi / 2) * (1 - max(0, (u - .40) / .60) ** 1.6)
for wide, path in ((.0175, [(.012, .012, 1.5330), (.014, -.030, 1.5385), (.012, -.070, 1.5315), (.002, -.102, 1.5120), (-.009, -.122, 1.4800), (-.014, -.1305, 1.4520)]),
                   (.0150, [(.020, .008, 1.5320), (.026, -.034, 1.5365), (.033, -.070, 1.5270), (.043, -.099, 1.5050), (.055, -.112, 1.4730)]),
                   (.0165, [(.002, .008, 1.5320), (-.004, -.034, 1.5365), (-.016, -.070, 1.5280), (-.032, -.098, 1.5060), (-.047, -.115, 1.4720)])):
    lock(h_(path), wide / BIG, "hair", .24, shape=over, streak=.62, shine=.10, fine=12)
# the hollow behind the neck, then the locks that run together there
lock(h_([(0, .080, 1.475), (0, .097, 1.408), (0, .107, 1.355), (0, .113, 1.306)]), .030 / BIG, "mid", .30, shape=lambda u: 1 - .5 * u)
# the bun: a ball out of strands that wind into its middle
BC, BX = H(-.001, .0745, 1.5150), U((0, .80, .60)).normalized(); E1 = U((1, 0, 0)); E2 = BX.cross(E1); BR_ = U((.0462 / BIG, .0425 / BIG, .0385 / BIG))
bun = lambda turn_, open_, k=1: BC + E1 * math.sin(open_) * math.cos(turn_) * BR_.x * k + E2 * math.sin(open_) * math.sin(turn_) * BR_.y * k + BX * math.cos(open_) * BR_.z * k * .92
kb = len(V); surface([[bun(q, o, .93) for q in np.linspace(0, math.tau, 16, False)] for o in np.linspace(.15, 3.0, 9)], "deep", HEADW, lambda i, j: .30, "HAIR")
for i in range(7):
    a0 = math.tau * i / 7; lock([bun(a0 + 1.75 * t, 2.35 - 2.15 * t ** .9, .99 + .05 * math.sin(math.pi * t)) for t in np.linspace(0, 1, 9)], .0225 / BIG, ("hair", "mid")[i % 2], .42, centre=BC, shape=lambda u: math.sin(math.pi * min(1, .18 + .74 * u)) ** .6 * (1 - .50 * u), streak=.40, shine=.36, dark=.06, fine=12)
WHOLE = True; tube([bun(q, 2.25, 1.0) for q in np.linspace(0, math.tau, 18, False)], .0060, "deep", HEADW, "HAIR", 6, True); WHOLE = False          # where it stands on the head
one_light(kb, "side")
# fringe, side locks, the hair at the neck, loose ends: each on its own bones
for name, _, points, wide, colour in LOOSE:
    nape = "nape" in name; LIE = "side" if nape or "bun" in name or "fly" in name else None; thin = wide < .010; tie = along(name, CHAINS[name]) if "bun" not in name else there(follow(name, CHAINS[name]), None)
    if nape: rooted, tie_ = tie, None; tie = lambda p, r=rooted, top=points[0].z, low=points[-1].z: (lambda k: best4({n: v * k for n, v in r(p).items()} | {"J_Bip_C_Head": 1 - k}))(.75 * step(top, top - .05, p[2]) * step(low, low + .05, p[2]))
    lock(points, wide, colour, .62 if thin else .34 if nape else .30, tie, shape=(lambda u: min(1, .5 + 2 * u) * (1 - .30 * step(.55, 1, u))) if nape else clean, n=(10 if thin else 13) if LOW else 18, streak=.40 if nape else .34, shine=.34 if "front" in name and name[-1] not in "57" else .04, fine=0 if thin else 12)
# small points of the fringe between the larger ones, above the brows; they hang on the strands beside them
LIE = None
for beside, points, wide in (("Hair_lock_front1", [(.012, -.104, 1.500), (.014, -.1235, 1.462), (.010, -.1240, 1.438), (.005, -.1215, 1.420)], .0095), ("Hair_lock_front2", [(-.024, -.108, 1.492), (-.029, -.1225, 1.460), (-.031, -.1215, 1.440), (-.034, -.1180, 1.425)], .0095),
                             ("Hair_lock_front3", [(-.056, -.082, 1.494), (-.072, -.0940, 1.460), (-.078, -.0890, 1.432), (-.081, -.0800, 1.408)], .0110),
                             ("Hair_lock_front6", [(.056, -.100, 1.488), (.071, -.0925, 1.452), (.078, -.0830, 1.424), (.082, -.0740, 1.400)], .0090), ("Hair_lock_front4", [(-.068, -.078, 1.492), (-.087, -.0780, 1.452), (-.0930, -.0680, 1.418), (-.0930, -.0620, 1.388)], .0090)):
    lock(h_(points), wide / BIG, "hair", .34, along(beside, CHAINS[beside]), n=9 if LOW else 14, streak=.34, shine=.20)
LIE = "side"
# ears stand free behind the side locks, with a round gold pendant
for s in (1, -1):
    C_ = H(s * .0850, .0010, 1.3785); fw_ = U((s * .30, -1, 0)).normalized(); o_ = U((s * 1, .30, 0)).normalized(); up_ = U((0, .22, 1)).normalized()
    shell = lambda a, k, d: C_ + fw_ * math.cos(a) * k * (.0135 + .0030 * math.sin(a)) / BIG + up_ * math.sin(a) * k * .0255 / BIG + o_ * d / BIG
    WHOLE = True; surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.010), (.92, -.004), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .08, "SKIN"); WHOLE = False
    line([shell(a, .52, .0022) for a in np.linspace(-1.6, 1.9, 9)], .0016 / BIG, "skin", HEADW, sides=4)
    E_ = H(s * .0800, -.0070, 1.3390); line([H(s * .0835, -.0040, 1.3560), H(s * .0815, -.0060, 1.3500)], .0012 / BIG, "bronze", HEADW)
    WHOLE = True; first = len(V); loft([[E_ + (fw_ * math.cos(a) + U((0, 0, 1)) * math.sin(a)) * r / BIG + o_ * d / BIG for a in np.linspace(0, math.tau, 14, False)] for r, d in ((.0070, -.0022), (.0100, -.0012), (.0100, .0012), (.0075, .0022))], "gold", HEADW); WHOLE = False
    line([E_ + (fw_ * math.cos(a) + U((0, 0, 1)) * math.sin(a)) * .0058 / BIG + o_ * .0026 / BIG for a in np.linspace(0, math.tau, 10, False)], .0010 / BIG, "bronze", HEADW, closed=True)
# the long braid, its tie and its end
tied = along("Hair_tail", BRAID); OUTWARD = lambda c: U((0, 1, .12)); tail_way = lambda t: B(0, tail_at(1.306 - .368 * t), 1.306 - .368 * t); tail_wide = lambda t: float(np.interp(t, (0, .07, .29, .5, .72, .86, .95, 1), (.0420, .0415, .0345, .0318, .0265, .0200, .0140, .0100)))
def leaves(way, wide, deep, pitch, span, weight):
    """The long braid as the sheet shows it from behind and from both sides: round, full leaves that overlap and run down in pairs into the seam in the middle of every view. At each of the four corners of the braid two leaves begin side by side with a round head, one for each seam beside it, and end there in a point. Their strands are painted, not made.
    way(t): the middle; wide, deep: half the width and half the depth; pitch(t): from one leaf to the next below it, in parts of the length; span: the length in metres."""
    m, sides = (8, 10) if LOW else (13, 14); core = np.linspace(0, 1, 14 if LOW else 24)
    def frame_at(t): t = min(1, max(-.12, t)); d = (way(min(1, t + .01)) - way(max(-.12, t - .01))).normalized(); out = weight_out(way(t), d); return way(t), d, out, d.cross(out).normalized()
    def on(t, a, k=1): c, d, out, side = frame_at(t); x, y = math.sin(a), math.cos(a); return c + side * math.copysign(abs(x) ** .65, x) * wide(t) * k + out * math.copysign(abs(y) ** .65, y) * wide(t) * deep * k
    first = len(V); loft([[on(t, a, .62) for a in np.linspace(0, math.tau, 8, False)] for t in core], "deep", weight, "HAIR"); one_light(first, "side"); shade(first, len(core), 8, lambda u, g: .25)
    for corner in range(4):
        t0 = (corner % 2 - 1) * .5 * pitch(0)
        while t0 + 1.05 * pitch(t0) < 1.01:
            long_ = pitch(t0)
            for way_ in (1, -1):
                place = lambda u: on(t0 + 1.14 * long_ * u, math.pi / 4 + corner * math.pi / 2 + way_ * math.radians(-2 + 48 * u), .88 - .26 * u ** 1.4); rings = []
                for u in np.linspace(0, 1, m):
                    c, d, out, side = frame_at(t0 + 1.14 * long_ * u); mid = place(u); along_ = (place(min(1, u + .04)) - place(max(0, u - .04))).normalized(); ray = mid - c; ray = (ray - along_ * ray.dot(along_)).normalized(); low = along_.cross(ray); low = low if low.dot(d) > 0 else -low
                    full = .34 + .66 * math.sin(u / .36 * math.pi / 2) if u < .36 else max(.06, 1 - ((u - .36) / .64) ** 1.55)
                    rings.append([mid + ray * math.cos(g) * .31 * wide(t0 + long_ * u) * full + low * math.sin(g) * .43 * long_ * span * full * SWELL for g in np.linspace(0, math.tau, sides, False)])
                first = len(V); loft(rings, "hair", weight, "HAIR"); one_light(first, "side")
                for i, u in enumerate(np.linspace(0, 1, m)):
                    for j in range(sides):
                        g = math.tau * j / sides; up_ = max(0, math.cos(g)); TONE[first + i * sides + j] = max(0, min(1, .02 + .56 * up_ ** 1.5 - .16 * max(0, math.sin(g)) - .55 * u ** 2.2 - .35 * max(0, .22 - u) / .22 + (.30 if j % 2 else -.16) * up_ ** .4 * (1 - u ** 3) + .34 * g_(u, .42, .17) * (j % 2) * up_))
            t0 += long_
SWELL = 1 / SIZES["Hair_tail_0"]
leaves(tail_way, tail_wide, .74, lambda t: (.052 - .015 * min(1, max(0, t))) / .368, .368, tied)
WHOLE = True; tube([B(0, tail_at(z), z) for z in (.939, .932, .925)], .0100, "dark", tied, "CLOTH", 8); WHOLE = False
# the end: one full tuft that runs out into a long point, and single points that flick away from it
tuft = lambda u: math.sin(min(1, .22 + u * 1.9) * math.pi / 2) * (1 - max(0, (u - .36) / .64) ** 1.15)
for wide, colour, thick, path in ((.0235, "hair", .95, [(0, .1435, .934), (.001, .142, .905), (.002, .142, .872), (-.002, .150, .842), (-.010, .164, .818), (-.024, .180, .803)]),
                                  (.0120, "hair", .80, [(-.002, .147, .925), (-.006, .156, .895), (-.008, .166, .874), (-.011, .179, .863), (-.016, .194, .866)]),
                                  (.0120, "mid", .80, [(.002, .139, .925), (.008, .128, .893), (.011, .122, .862), (.010, .122, .838), (.004, .129, .818)]),
                                  (.0115, "mid", .80, [(.003, .143, .920), (.014, .143, .888), (.018, .146, .858), (.015, .152, .832), (.006, .160, .812)])):
    lock([B(*q) for q in path], wide, colour, thick, tied, U((0, 0, 1.0)), tuft, n=14 if LOW else 20, streak=.34, shine=.26, fine=12 if wide > .02 else 0)
LIGHTS[LOW] = (len(V), dict(SMOOTHED))
