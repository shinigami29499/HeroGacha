"""reinhart_parts.py: armour, clothes, hair, greatsword and shield of Reinhart after the owner's sheet of 1 January 2027 (work/reinhart-owner-2027-01-01/sheet.webp). Run by make_reinhart.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Everything is drawn in the fight body, read off the sheet: one pixel of it (1344 wide) is PX metres, the floor is row 688, his middle column 192; add() takes each place back to the grown body. Head, sword and shield hang on one bone each and are drawn in the grown file."""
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
def line(pts, r, colour, weight, sides=3, closed=False):
    if r < .002 and not closed: r *= .3                     # a drawn line: the outline of the game makes it wider
    if closed: tube(pts, r if r > .0029 else .0030, colour, weight, sides=4, closed=True)
    else: tube(pts, lambda t: r, colour, weight, sides=sides)
def smooth_(pts, n=4):
    P_ = [np.array(p, float) for p in pts]; P_ = [2 * P_[0] - P_[1]] + P_ + [2 * P_[-1] - P_[-2]]; out = []
    for a, b, c, d in zip(P_, P_[1:], P_[2:], P_[3:]): out += [tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)) for t in np.arange(n) / n]
    return out + [tuple(P_[-2])]
def ribbon(on, pts, wide, colour, weight, closed=False, up=.0016, thick=.0035):
    """A flat drawn stroke on a cloth. on(x, y, off): the place x aside and y up on it."""
    P_ = np.array(pts, float); n = len(P_); g = []
    for i in range(n + (1 if closed else 0)):
        a, b = (P_[(i - 1) % n], P_[(i + 1) % n]) if closed else (P_[max(i - 1, 0)], P_[min(i + 1, n - 1)]); c = P_[i % n]
        d1, d2 = c - a, b - c; d1 = d1 / (np.linalg.norm(d1) or 1); d2 = d2 / (np.linalg.norm(d2) or 1); d1 = d2 if not d1.any() else d1; d2 = d1 if not d2.any() else d2
        t = d1 + d2; t /= np.linalg.norm(t) or 1; m_ = np.array([-t[1], t[0]]) * wide / max(.5, abs(float(np.dot(t, d1)))); g.append([on(*(c + m_ * k), up) for k in (-1, 1)])
    slab(g, thick, colour, weight)
def rivet(p, weight, r=.0055, colour="silver"): ball(p, (r, r, r), colour, weight, n=6, m=4)
def frame(c, right, up, w, h, r, colour, weight, sides=4):
    """A buckle: a frame of wire."""
    c, right, up = U(c), U(right).normalized(), U(up).normalized(); line([c + right * w * x + up * h * y for x, y in ((-1, -.8), (-1, .8), (-.8, 1), (.8, 1), (1, .8), (1, -.8), (.8, -1), (-.8, -1))], r, colour, weight, closed=True)
def onbody(p): return pelvis(p) if p[2] < 1.0 else trunk(p)
onbody.region = "trunk"

# ---------------------------------------------------------------- the trunk in the fight: height, front, back, half width
SHIRT = [(.86, -.104, .090, .121), (.90, -.103, .088, .119), (.945, -.102, .084, .117), (.965, -.113, .089, .1245), (.99, -.112, .089, .123), (1.02, -.106, .090, .117), (1.06, -.107, .098, .120), (1.12, -.108, .108, .124), (1.18, -.095, .108, .116), (1.215, -.075, .100, .100), (1.24, -.052, .085, .088), (1.262, -.032, .062, .080), (1.275, -.024, .050, .060)]
PLATE = [(1.01, -.109, .110, .1195), (1.03, -.111, .113, .122), (1.06, -.115, .119, .130), (1.10, -.121, .124, .1385), (1.125, -.124, .126, .1415), (1.15, -.119, .127, .1415), (1.18, -.105, .125, .137), (1.205, -.087, .118, .125), (1.225, -.072, .108, .108), (1.245, -.058, .096, .092)]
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

# dark vest: what shows in the arm holes and under the straps
hull(shirt, rise([0, 25, 38, 60, 120, 142, 155, 180], [1.215, 1.222, 1.262, 1.272, 1.272, 1.262, 1.228, 1.222]), lambda a: 1.03, .002, .006, "dark", trunk, 9 if LOW else 16, 32 if LOW else 56, lambda z, a: .35)
# the cream shirt, blown out a little over the belt
def folds(z, a): return .0030 * math.sin(3 * a + 1.2 + 26 * (z - .96)) * bump(z, .975, .035) + .0016 * math.sin(7 * a + 40 * z) * bump(z, 1.0, .04)
A_ = np.linspace(-math.pi, math.pi, N_, False); zs = np.r_[.885, .925, .944, .952, .962, np.linspace(.975, 1.075, 6 if LOW else 11)]; first = len(V)
loft([[shirt(z, a, .004 + folds(z, a)) for a in A_] for z in zs], "cream", onbody)
tone(first, [N_] * len(zs), lambda i, u: .78 - .64 * step(-.45, -.75, math.sin(math.tau * 3 * u + 1.2 + 26 * (zs[i] - .96))) * bump(zs[i], .985, .040) - .50 * step(.80, .95, math.sin(math.tau * 5 * u + 40 * zs[i])) * bump(zs[i], 1.01, .030) - .34 * step(1.035, 1.075, zs[i]) - .20 * bump(zs[i], .952, .010))
for s in (() if LOW else (1, -1)): line([at_x(shirt, s * x, z, .0062) for x, z in ((.070, 1.045), (.068, 1.01), (.066, .985), (.072, .965), (.074, .950))], .0010, "leather", onbody)
LOW or line([shirt(z, math.pi, .0062) for z in np.linspace(.95, 1.075, 7)], .0010, "leather", onbody)

# ---------------------------------------------------------------- cuirass: one shell of light steel. Front: a facet line like a flat V and a deep point; back: a V at the top, a round arch below
topline = rise([0, 20, 38, 44, 50, 57, 66, 90, 112, 122, 130, 136, 144, 160, 180], [1.234, 1.238, 1.244, 1.243, 1.214, 1.158, 1.108, 1.088, 1.108, 1.155, 1.215, 1.243, 1.245, 1.241, 1.238])
def lowline(a): d = degs(a); return float(np.interp(d, [0, 33, 37, 56, 90, 122, 132, 150, 180], [1.016, 1.050, 1.050, 1.027, 1.030, 1.036, 1.027, 1.050, 1.060]))
facet = lambda a: 1.121 + .034 * min(1, abs(math.sin(a)) / .80)          # height of the crease over the chest
def ridge(z, a): return .010 * bump(turned(a), 0, .16) * step(1.215, 1.16, z)
def cuirass(z, a, off=0):
    d = degs(a); deep = .0055 * bump(z, facet(a), .012) * step(75, 55, d); p = plate(z, a, off + deep); p.y -= ridge(z, a); return p
cuirass.wide = plate.wide
def steel(z, a):
    t = turned(a); d = abs(t); s = 1 if t > 0 else -1
    if d < 1.5: return (.94 if z > facet(a) else .24) - .20 * (t > 0) + .16 * bump(t, -.42, .16) * (z > facet(a)) + .34 * bump(t, .30, .08) * step(1.10, 1.03, z) + .22 * bump(t, -.60, .10) * (z < facet(a)) - .22 * bump(d, 1.25, .25)
    return .56 + .36 * bump(d, 2.55, .22) - .20 * bump(d, math.pi, .16) - .34 * step(1.12, 1.04, z) + .18 * bump(z, 1.17, .03)
hull(cuirass, topline, lowline, 0, .008, "steel", trunk, 17 if LOW else 26, N_ + 24, steel)
AE = np.linspace(-math.pi, math.pi, N_ + 24, False)
line([cuirass(topline(a), a, .0012) for a in AE], .0042, "steel", trunk, closed=True); line([cuirass(lowline(a), a, .0012) for a in AE], .0042, "steel", trunk, closed=True)
def drawn_on(f, pts, r=.0013, colour="iron", w=trunk, back=False, off=.0010, n=4):
    """A thin dark line on the steel. pts: aside from the middle, height."""
    q = [(x0 + (x1 - x0) * t, z0 + (z1 - z0) * t) for (x0, z0), (x1, z1) in zip(pts, pts[1:]) for t in np.arange(n) / n] + [pts[-1]]; out = []
    for x, z in q: p = at_x(f, x, z, off, back); p.y -= 0 if back else ridge(z, math.atan2(x, -p.y + .01)); out.append(p)
    line(out, r, colour, w)
for s in (1, -1):
    drawn_on(cuirass, [(s * .001, 1.176), (s * .030, 1.196), (s * .062, 1.206), (s * .068, 1.214), (s * .092, 1.217)])                     # the V under the neck
    drawn_on(cuirass, [(s * .001, 1.027), (s * .060, 1.058)]); drawn_on(cuirass, [(s * .072, 1.057), (s * .100, 1.036), (s * .112, 1.036)])
    line([cuirass(z, s * a, .0015) for a, z in ((deg(35), 1.050), (deg(44), 1.075), (deg(56), 1.100), (deg(66), 1.110))], .0026, "steel", trunk, sides=4); line([cuirass(z, s * a, .0012) for a, z in ((deg(38), 1.050), (deg(47), 1.072), (deg(59), 1.093), (deg(69), 1.101))], .0012, "iron", trunk)
    drawn_on(cuirass, [(s * .001, 1.196), (s * .030, 1.208), (s * .062, 1.218), (s * .068, 1.212), (s * .092, 1.214)], back=True)
    drawn_on(cuirass, [(s * .001, 1.074), (s * .05, 1.066), (s * .090, 1.046), (s * .112, 1.038)], back=True)
    for x, z in ((.060, 1.10), (.074, 1.075), (.088, 1.09)): drawn_on(cuirass, [(s * x, z), (s * (x + .018), z - .030)], .0008, back=True, n=2)
    # brown straps over the shoulders
    g = []
    for y, z in ((-.055, 1.238), (-.030, 1.258), (.000, 1.271), (.034, 1.270), (.064, 1.256), (.088, 1.236), (.106, 1.208)): g.append([U((s * x, y, z + dz)) for x, dz in ((.073, .003), (.085, .004), (.097, .000))])
    slab(g, .007, "dleather", trunk); rivet(U((s * .084, .102, 1.224)), trunk, .0045)
line([cuirass(z, 0, .0010) for z in np.linspace(1.022, 1.21, 14)], .0011, "iron", trunk); line([cuirass(z, math.pi, .0010) for z in np.linspace(1.064, 1.236, 9)], .0009, "iron", trunk)

# ---------------------------------------------------------------- standing collar of the shirt, open in a V, red along its edge
def collar(a, t, off=0):
    d = abs(turned(a)); top_ = float(np.interp(d, [0, .16, .30, .80, 1.6, math.pi], [1.240, 1.262, 1.286, 1.292, 1.300, 1.312])); z = 1.212 + (top_ - 1.212) * t; r = .058 + .034 * (1 - t) ** 3 + off
    return U((math.sin(a) * r, .016 - math.cos(a) * (r - .004), z))
NC = 40 if LOW else 64; A = np.sort(np.r_[np.linspace(.35, math.tau - .35, NC - 8), 0, .08, .16, .24, math.tau - .24, math.tau - .16, math.tau - .08, math.tau - 1e-3 - .02]); m_ = len(A); red_ = lambda a: float(np.interp(abs(turned(a)), [0, .30, .50], [.40, .62, .86]))
rows = [[collar(a, 0) for a in A], [collar(a, .2) for a in A], [collar(a, red_(a)) for a in A], [collar(a, red_(a) + .01, .0022) for a in A], [collar(a, 1, .0022) for a in A], [collar(a, 1, -.004) for a in A], [collar(a, .3, -.005) for a in A]]; first = len(V)
bands(rows, ["cream", "cream", "red", "red", "red", "lining"], trunk); tone(first, [m_] * 7, lambda i, u: (.40, .56, .66, .5, .7, .55, .15)[i] - .12 * bump(u, .5, .10))

# ---------------------------------------------------------------- arms: they lie along X; t: how far from the shoulder, ang: 0 up (the outer side when the arm hangs), positive to the front
SHO = .131
def onarm(s, t, ang, r): return U((s * (SHO + t), .019 - r * math.sin(ang), 1.195 + r * math.cos(ang)))
AN = 18 if LOW else 30; AA = np.linspace(-math.pi, math.pi, AN, False)
def hose(s, rows, colour, w, light=None, wob=0):
    first = len(V); loft([[onarm(s, t, a, r + wob * math.sin(3 * a + 70 * t)) for a in AA] for t, r in rows], colour, w)
    tone(first, [AN] * len(rows), light or (lambda i, u: .58 + .22 * math.cos(math.tau * (u - .42)) + .10 * math.sin(3 * math.tau * u + 70 * rows[i][0])))
def scale_(s, rows, half, colour, w, light, thick=.004, cols=None, rim=True):
    """A bent plate on the outer side of an arm. rows: (t, radius) along it; half: how far it reaches round, front and back, as a function of the row (0 to 1) or a number."""
    cols = cols or (9 if LOW else 17); h = half if callable(half) else lambda u: half; k = len(rows)
    g = [[onarm(s, t, h(i / (k - 1)) * q, r) for q in np.linspace(-1, 1, cols)] for i, (t, r) in enumerate(rows)]; first = len(V); slab(g, thick, colour, w)
    for i in range(k):
        for j in range(cols): TONE[first + i * cols + j] = max(0, min(1, light(i / (k - 1), j / (cols - 1) * 2 - 1))); TONE[first + (k + i) * cols + j] = .15
    if rim: line([g[0][j] for j in range(cols)] + [g[i][-1] for i in range(1, k)] + [g[-1][j] for j in range(cols - 2, -1, -1)] + [g[i][0] for i in range(k - 2, 0, -1)], .0032, colour, w, closed=True)
HALFWAY = math.radians(17)          # the shoulder plate stands as on the sheet when the arm hangs; in the file the arm is level
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); tie = lambda n: there(lambda p: n, "arm")
    hose(s, [(-.040, .048), (-.010, .056), (.020, .053), (.050, .050)], "dark", w, lambda i, u: .35)
    hose(s, [(.030, .046), (.060, .050), (.090, .047), (.112, .045), (.130, .048), (.150, .051), (.166, .051), (.180, .046), (.190, .040)], "cream", w, wob=.0016)
    hose(s, [(.108, .0465), (.109, .0500), (.123, .0505), (.124, .0470)], "leather", w)          # the strap of the plates
    hose(s, [(.170, .0360), (.20, .0385), (.222, .0385), (.25, .0385), (.30, .0365), (.36, .0320), (.41, .0290), (.440, .0285)], "dleather", w, wob=.0012)
    for t, r in ((.288, .0385), (.326, .0362), (.352, .0346)): hose(s, [(t, r - .002), (t + .001, r + .0016), (t + .014, r + .0010), (t + .015, r - .003)], "leather", w)
    # shoulder: a round plate with a raised guard towards the neck
    shoulder = tie({f"Fix_{k}_Deltoid": .65, f"J_Bip_{k}_Shoulder": .35}); c17, s17 = math.cos(HALFWAY), math.sin(HALFWAY)
    MID0 = smooth_([(-.019, .104), (-.008, .086), (.008, .079), (.030, .078), (.052, .065), (.074, .037), (.090, .002), (.104, -.027)], 2 if LOW else 3)
    KS = np.linspace(0, 1, len(MID0)); FI = np.linspace(-1, 1, 15 if LOW else 27)
    def pad(fi, i, off=0):
        u = KS[i]; c = math.cos(fi * math.pi / 2); e = max(0, c) ** .82; x1, z1 = -.026 + .066 * u, -.034 - .028 * u; x0, z0 = MID0[i]
        if u == 0 or i == 0: e = max(0, c) ** 1.05
        x, z = x1 + (x0 - x1) * e, z1 + (z0 - z1) * e + (.016 * max(0, 1 - abs(fi) / .30) if i == 0 else 0) - (.010 if i == 0 else 0); x -= .010 * (i == 0) * c; y = -math.sin(fi * math.pi / 2) * (.080 - .006 * u + .004 * math.sin(math.pi * u)); n_ = U((math.cos(fi) * .7, -math.sin(fi * 1.4), .5)).normalized() * off; x, y, z = x + n_.x, y + n_.y, z + n_.z
        return U((s * (SHO + x * c17 - z * s17), .022 + y, 1.195 + z * c17 + x * s17))
    g = [[pad(fi, i) for fi in FI] for i in range(len(MID0))]; first = len(V); slab(g, .005, "steel", shoulder); m_, n_ = len(MID0), len(FI)
    for i in range(m_):
        for j, fi in enumerate(FI): u = KS[i]; TONE[first + i * n_ + j] = max(0, min(1, .52 + .50 * bump(fi, .26, .20) * bump(u, .42, .16) - .30 * bump(u, .20, .06) - .30 * step(.45, 1, abs(fi)) + .28 * (u < .1) - .22 * bump(u, .80, .09) + .30 * (u > .95))); TONE[first + (m_ + i) * n_ + j] = .12
    for i, r in ((0, .0042), (m_ - 1, .0040)): line([pad(fi, i, .001) for fi in FI], r, "steel", shoulder, sides=4)
    for e_ in (0, -1): line([g[i][e_] for i in range(m_)], .0036, "steel", shoulder, sides=4)
    low_ = max(2, int(round((m_ - 1) * .16))); line([pad(fi, low_, .0012) for fi in FI[1:-1]], .0012, "iron", shoulder); line([pad(fi, m_ - 2, .0014) for fi in FI], .0011, "iron", shoulder)
    for fi, u in ((.66, .52), (.70, .68), (.56, .74), (-.66, .52), (-.70, .68), (-.56, .74)): rivet(pad(fi, int(u * (m_ - 1)), .002), shoulder, .0042, "iron")
    # two lames under it
    lame = tie({f"Fix_{k}_ArmTop": 1}); shine = lambda u, q: .48 + .50 * bump(q, .30, .16) - .26 * abs(q) + .22 * (u > .7) - .20 * (u < .2)
    scale_(s, [(.066, .056), (.088, .0600), (.101, .0625)], 1.75, "steel", lame, shine); scale_(s, [(.090, .054), (.112, .0570), (.126, .0590)], 1.62, "steel", lame, shine)
    # elbow: a waisted cup that opens to both sides, a ridged dome on its outside
    elbow = tie({f"Fix_{k}_Elbow": 1})
    cup = [(.168, .0500), (.177, .0470), (.190, .0445), (.208, .0435), (.226, .0445), (.241, .0480), (.252, .0545)]; first = len(V)
    def cup_r(t, r, a): return onarm(s, t + (.010 if t > .21 else -.012) * math.cos(2 * a) * abs(t - .208) / .05, a, r + (.004 * math.cos(2 * a)))
    r_ = [[cup_r(t, r, a) for a in AA] for t, r in cup] + [[cup_r(t, r - .005, a) for a in AA] for t, r in cup[::-1]]; q_ = len(r_)
    add([p for q in r_ for p in q], [(a * AN + i, a * AN + (i + 1) % AN, (a + 1) % q_ * AN + (i + 1) % AN, (a + 1) % q_ * AN + i) for a in range(q_) for i in range(AN)], "steel", elbow)
    tone(first, [AN] * q_, lambda i, u: ((.78, .60, .46, .44, .50, .62, .80)[i] + .24 * bump(u, .58, .07) - .16 * bump(u, .85, .12)) if i < 7 else .12)
    for t, r in (cup[0], cup[-1]): line([cup_r(t, r, a) for a in AA], .0034, "steel", elbow, closed=True)
    dome_, first = [], len(V)
    for i, (t, r, half_) in enumerate(((.158, .053, .40), (.170, .060, .74), (.189, .067, .94), (.208, .070, 1.0), (.227, .067, .94), (.244, .060, .74), (.257, .053, .40))): dome_.append([onarm(s, t, half_ * q - .30, r - .020 * abs(q) ** 2.2 + (.006 if j == 4 else 0)) for j, q in enumerate(np.linspace(-1, 1, 9))])
    slab(dome_, .006, "steel", elbow)
    for i in range(7):
        for j in range(9): TONE[first + i * 9 + j] = (.86 if (i < 3) == (j > 4) else .50) if i != 3 and j != 4 else .72; TONE[first + 63 + i * 9 + j] = .12
    line([dome_[i][4] + U((0, 0, .001)) for i in range(7)], .0011, "iron", elbow); line([dome_[3][j] + U((0, 0, .001)) for j in range(9)], .0011, "iron", elbow)
    # forearm: a plate on the outside only, and a flaring cuff over the back of the hand
    fore = w; bright = lambda u, q: .56 + .42 * bump(q, .22, .13) - .20 * (q < 0) - .24 * step(.35, 1, abs(q)) + .12 * bump(u, .1, .1)
    scale_(s, [(.262, .0500), (.272, .0475), (.31, .0445), (.35, .0405), (.385, .0375), (.402, .0370)], lambda u: 1.25 - .10 * u, "steel", fore, bright)
    line([onarm(s, t, .06, r) for t, r in ((.264, .0510), (.31, .0456), (.35, .0416), (.40, .0382))], .0011, "iron", fore)
    scale_(s, [(.392, .0385), (.402, .0400), (.425, .0420), (.446, .0480)], 1.22, "steel", fore, bright); rivet(onarm(s, .276, .55, .049), fore, .0042, "iron"); rivet(onarm(s, .410, .50, .041), fore, .0036, "iron")
    hose(s, [(.428, .0290), (.430, .0320), (.446, .0325), (.448, .0290)], "dleather", w)

# ---------------------------------------------------------------- the coat: open in front over his right leg, split behind, red along every edge
def coat_w(a, v):
    span = math.tau + edge(-1, v) - edge(1, v); x = (a - edge(1, v)) % math.tau; x = min(1, x / span if x < (span + math.tau) / 2 else 0) * (CHAINS - 1); c0 = min(CHAINS - 2, int(x)); f = x - c0; t = max(0, v) * ROWS - .15; i = max(0, min(ROWS - 2, math.floor(t))); y = min(1, max(0, t - i)); w = {}
    for c, p in ((c0, 1 - f), (c0 + 1, f)):
        for r, q in ((i, 1 - y), (i + 1, y)): w[f"Cloth_Skirt_{c}_{r}"] = w.get(f"Cloth_Skirt_{c}_{r}", 0) + p * q
    own = step(.02, .24, v); top_ = pelvis(tuple(coat_grown(coat(a, v)))); out = {n: x_ * (1 - own) for n, x_ in top_.items()}
    for n, x_ in w.items(): out[n] = out.get(n, 0) + x_ * own
    return best4(out)
def pleat(a, v): return .010 * max(0, v) ** 1.5 * math.sin(5 * a + .8) + .005 * v * math.sin(9 * a)
def wedges(a, v):
    """The folds as the sheet draws them: clear wedges of shade, a point above, wide at the hem, each with a light edge beside it; between them thin short ones that come out of the belt."""
    q = (5 * a + .8 + .35 * math.sin(2 * a)) % math.tau; mid = 1.5 * math.pi; wide = .95 * step(.18, 1.05, v) ** .8; d = q - mid
    deep = step(wide + .16, wide - .06, abs(d + .25 * wide)) * step(.16, .34, v); lit_ = bump(d, wide * .75 + .32, .20) * step(.2, .5, v)
    q2 = (9 * a + 2.1) % math.tau; short = step(.62 * (1 - v / .55) + .10, .62 * (1 - v / .55) - .10, abs(q2 - math.pi)) * step(.55, .40, v) if v < .55 else 0
    return .80 - .72 * deep + .18 * lit_ - .52 * short * (1 - deep)          # the plain colour is .46 to .60: only below .3 is it seen as shade
def far_(p, pts):
    """How far p is from a drawn line."""
    best = 9
    for a, b in zip(pts, pts[1:]):
        dx, dy = b[0] - a[0], b[1] - a[1]; t = max(0, min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dy) / (dx * dx + dy * dy))); best = min(best, math.hypot(p[0] - a[0] - dx * t, p[1] - a[1] - dy * t))
    return best
KNOT_ = [(smooth_([(.016, .083), (.029, .077), (.037, .066), (.045, .056)], 4), .0042), (smooth_([(.083, .016), (.074, .030), (.062, .040), (.050, .050)], 4), .0042), ([(.014, .014), (.056, .068)], .0050), (smooth_([(.016, .060), (.031, .051), (.043, .038), (.054, .016)], 4), .0040)]
def KNOT(x, y):
    """The red knot of the corners: below 0 inside. Lines that cross with small eyes between them, a square on its point at the end."""
    u, w = (x - .061 + y - .074) * .7071, (x - .061 - y + .074) * .7071; return min(min(far_((x, y), pts) - r for pts, r in KNOT_), (abs(u) + abs(w) * 1.15 - .0165) * .7)
def patch(at, field, cell, weight, up=.0024, thick=.0020, colour="red", low=.016, high=.092):
    """One flat piece of cloth in the shape field(x, y) < 0, with its holes; no strokes that lie on each other and draw outlines over their neighbours."""
    n = int(round((high - low) / cell)); F_ = {(i, j): field(low + i * cell, low + j * cell) for i in range(n + 1) for j in range(n + 1)}; ids, pts, faces_ = {}, [], []
    def corner(key, x, y):
        if key not in ids: ids[key] = len(pts); pts.append((x, y))
        return ids[key]
    for i in range(n):
        for j in range(n):
            q = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]; f = []
            for a, b in zip(q, q[1:] + q[:1]):
                fa, fb = F_[a], F_[b]
                if fa < 0: f.append(corner(a, low + a[0] * cell, low + a[1] * cell))
                if (fa < 0) != (fb < 0): t = min(.92, max(.08, fa / (fa - fb))); f.append(corner((min(a, b), max(a, b)), low + (a[0] + (b[0] - a[0]) * t) * cell, low + (a[1] + (b[1] - a[1]) * t) * cell))
            if len(f) > 2: faces_.append(f)
    top = [U(at(x, y, up)) for x, y in pts]; m = len(pts); f = faces_[0]; out = U(at(*pts[f[0]], up + .01)) - top[f[0]]
    if (top[f[1]] - top[f[0]]).cross(top[f[2]] - top[f[0]]).dot(out) < 0: faces_ = [f[::-1] for f in faces_]
    count = {}
    for f in faces_:
        for a, b in zip(f, f[1:] + f[:1]): count[(a, b)] = 1
    add(top + [U(at(x, y, up - thick)) for x, y in pts], [tuple(f) for f in faces_] + [tuple(m + i for i in f[::-1]) for f in faces_] + [(b, a, m + a, m + b) for a, b in count if (b, a) not in count], colour, weight)
def cut_(side):
    """One half of the coat. u: 0 the front edge, 1 the edge behind; v: 0 the belt, 1 the hem."""
    lead = lambda v: edge(side, v); end = lambda v: side * (math.pi - deg(12) * step(.40, 1, v))
    def place_(u, v): a = lead(v) + (end(v) - lead(v)) * u; return a
    return place_
COATS = {s: cut_(s) for s in (1, -1)}
mid_ = U((0, .02, .70))
for s, way_ in COATS.items():
    point = lambda u, v, way_=way_: (lambda a: coat(a, v, .0050 + pleat(a, v)))(way_(u, v)); cols = 17 if LOW else 34
    lit = lambda u, v, way_=way_: wedges(way_(u, v), v) - .26 * step(.14, .0, v)
    cloth(point, np.linspace(-.04, 1, 12 if LOW else 22), cols, .0045, lambda u, v, p, way_=way_: coat_w(way_(u, v), v), "cream", "lining", small_coat, .022, "red", mid_, light=lit, under=lambda u, v: .55 - .20 * v)
    # the red knot in the two lower corners
    def on(x, y, off=0, s=s, way_=way_, corner=0):
        a = way_(corner, 1); v = 1 - y / (CTOP - hem(a)); a = way_(corner, v) + (1 if (corner == 0) == (s > 0) else -1) * x / .235; return coat(a, v, .0050 + pleat(a, v) + off)
    def knotw(p, s=s): q = coat_small(U(p)); return coat_w(*turn_of(q))
    kw_ = there(knotw, small_coat)
    for corner in (0, 1):
        at = lambda x, y, off=0, corner=corner, on=on: on(x, y, off, corner=corner)
        patch(at, KNOT, .0040 if LOW else .0028, kw_)
g = [[(lambda a, v: coat(a, v, .0072 + pleat(a, v)))(math.pi + q * .235, .43 * t + .085 * abs(q) ** 1.0 * t) for q in (-1, -.5, 0, .5, 1)] for t in np.linspace(0, 1, 6 if LOW else 9)]; first = len(V); slab(g, .0030, "cream", there(lambda p: coat_w(*turn_of(coat_small(U(p)))), small_coat))
for i in range(len(g)):
    for j in range(5): t = i / (len(g) - 1); TONE[first + i * 5 + j] = .72 - .30 * step(.16, 0, .43 * t) + .05 * (j % 2)
line([coat(math.pi, v, .0080) for v in np.linspace(.0, .42, 6)], .0011, "leather", there(lambda p: coat_w(*turn_of(coat_small(U(p)))), small_coat))

g = [[coat(deg(-8) + q * deg(15), v, .0055 + .0033 * step(-.005, .02, v) + pleat(deg(-8) + q * deg(15), v)) for q in (-1, -.5, 0, .5, 1)] for v in ((-.01, .02, .07, .125) if LOW else np.linspace(-.01, .125, 6))]; first = len(V); slab(g, .0030, "cream", there(lambda p: coat_w(*turn_of(coat_small(U(p)))), small_coat)); TONE.update({first + i: .60 for i in range(len(g) * 5)})          # closed in front between the belts

# ---------------------------------------------------------------- belts: a broad one with a loop, two that cross in front and behind
def girth(z, a, off):
    """Over the shirt above, over the coat below."""
    if z >= CTOP: return shirt(z, a, off + .004)
    v = (CTOP - z) / (CTOP - hem(a)); return coat(a, v, .0050 + pleat(a, v) + off)
def hipway(p): q = coat_small(U(p)); a, v = turn_of(q); return coat_w(a, max(0, v)) if v > .02 else pelvis(p)
hipw = there(hipway, small_coat)
def belt(z, wide, off, colour, w, thick=.007, n=None):
    n = n or (44 if LOW else 80); A = np.linspace(-math.pi, math.pi, n, False); r = [[girth(z(a) + d, a, off + thick) for a in A] for d in (wide, wide * .8, 0, -wide * .8, -wide)] + [[girth(z(a) + d, a, off) for a in A] for d in (-wide, wide)]; k = len(r); first = len(V)
    add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, w)
    tone(first, [n] * k, lambda i, u: ((.80, .58, .56, .52, .30)[i] + .20 * bump(u, .42, .05) + .16 * bump(u, .62, .04) - .16 * bump(u, .5, .04)) if i < 5 else .1)
belt(lambda a: .9215, .0245, .0015, "leather", onbody, .006)
low1, low2 = lambda a: .834 - .054 * math.sin(a), lambda a: .842 + .050 * math.sin(a)
belt(low1, .0155, .0015, "leather", hipw); belt(low2, .0165, .0085, "leather", hipw)
on_belt = lambda x, y, off=0: at_x(shirt, x, .9215 + y, .0115 + off)
for x in (0, .047): rivet(on_belt(x, 0, .002), onbody, .0050)
line([on_belt(.071, .010, .001), on_belt(.071, -.010, .001)], .0014, "dleather", onbody)
slab([[on_belt(x, y, .004) for x in (-.110, -.099, -.084, -.073)] for y in (.030, .012, -.010, -.026)], .008, "leather", onbody); slab([[on_belt(-.092 + .017 * k * w_, y, .0065 + o) for k in (-1, 0, 1)] for y, w_, o in ((-.018, 1, 0), (-.045, 1, .004), (-.060, .9, .006), (-.072, .35, .007))], .006, "leather", onbody); rivet(on_belt(-.092, -.020, .013), onbody, .0050)
c = girth(low2(deg(-6)), deg(-6), .018); c2 = girth(low2(deg(8)), deg(8), .018); frame(c, c2 - c, (0, 0, 1), .017, .023, .0034, "silver", hipw)
for a in (-17, -21): rivet(girth(low2(deg(a)), deg(a), .019), hipw, .0036)
rivet(girth(low1(deg(42)), deg(42), .012), hipw, .0044, "iron")

# ---------------------------------------------------------------- the big satchel in front of his right hip, the small bag on his left, the knife beside it
def bagshape(name, c, face_, size, w, flap, big=False):
    """size: width, depth, height; face_: the way its front looks, degrees from straight ahead (positive to his left)."""
    c = U(c); r_ = deg(face_); out, side = U((math.sin(r_), -math.cos(r_), 0)), U((math.cos(r_), math.sin(r_), 0)); W_, D, H = size; at = lambda x, y, z: c + side * x + out * y + U((0, 0, z)); n = 16
    def box_(wide, deep, z0, z1, colour, x0=0, y0=0, e=.28, rows=4, light=None):
        first = len(V); loft([[at(x0 + math.copysign(abs(math.cos(a)) ** e, math.cos(a)) * wide * (1 - (.05 if i in (0, rows - 1) else 0)), y0 + math.copysign(abs(math.sin(a)) ** e, math.sin(a)) * deep * (1 - (.10 if i in (0, rows - 1) else 0)), z) for a in np.linspace(0, math.tau, n, False)] for i, z in enumerate((z0, z0 + .006, z1 - .006, z1))], colour, w)
        tone(first, [n] * 4, light or (lambda i, u: (.28, .46, .62, .80)[i] + .14 * bump(u, .30, .06)))
    box_(W_ / 2, D / 2, -H / 2, H * .46, "leather"); fz = H * flap
    box_(W_ / 2 + .004, D / 2 + .004, fz, H / 2 + .004, "leather", light=lambda i, u: (.44, .60, .74, .86)[i] + .16 * bump(u, .32, .05))
    for q in (-1, 1):          # seams along the front
        line([at(q * (W_ / 2 - .010), D / 2 + .0005, -H / 2 + .012), at(q * (W_ / 2 - .010), D / 2 + .0005, fz)], .0010, "dleather", w); line([at(q * (W_ / 2 - .010), D / 2 + .0048, fz + .010), at(q * (W_ / 2 - .010), D / 2 + .0048, H / 2 - .010)], .0010, "dleather", w)
    line([at(-W_ / 2 + .010, D / 2 + .0048, fz + .010), at(W_ / 2 - .010, D / 2 + .0048, fz + .010)], .0010, "dleather", w); line([at(-W_ / 2 + .010, D / 2 + .0005, -H / 2 + .012), at(W_ / 2 - .010, D / 2 + .0005, -H / 2 + .012)], .0010, "dleather", w)
    k = 1 if big else .72
    box_(.011 * k, .006, fz - .032 * k, fz + .020 * k, "leather", y0=D / 2 + .004); frame(at(0, D / 2 + .012, fz - .004 * k), side, (0, 0, 1), .0125 * k, .024 * k, .0036 * k, "silver", w); box_(.0125 * k, .005, fz + .004 * k, fz + .018 * k, "silver", y0=D / 2 + .008)
    if big:          # the pleats of its side and the two straps up to the belt
        for q in (-1, 1):
            for y in (-.018, 0, .018): line([at(q * (W_ / 2 + .0006), y, -H / 2 + .010), at(q * (W_ / 2 + .0006), y, H * .30)], .0014, "dleather", w)
            slab([[at(q * W_ / 2 + q * o, y, z_) for y in (-.015, 0, .015)] for z_, o in ((H * .16, .003), (H * .30, .004), (H * .40, .005))], .004, "leather", w)
    return at
BAGW, SMALLBAG = fixed({"Pouch_R": 1}), fixed({"Pouch_L": 1}); KNIFE = fixed({"Pouch_B": 1})
for f in (BAGW, SMALLBAG, KNIFE): f.region = small_coat
at = bagshape("R", SATCHEL, -34, (.142, .078, .222), BAGW, .010, True)
for q, a in ((-1, -62), (1, -34)):
    top_ = girth(.892, deg(a), .012); low_ = at(q * .060, -.010, .100); slab([[p + U((d, 0, 0)) for d in (-.008, .008)] for p in (top_, top_.lerp(low_, .5) + U((-.006, -.012, .004)), low_ + U((0, 0, .008)), low_ - U((0, 0, .012)))], .0045, "leather", BAGW)
bagshape("L", SMALLPOUCH, 90, (.098, .052, .144), SMALLBAG, -.020)
c = U(KNIFEAT); d_ = U((.20, .05, -1)).normalized(); x_ = d_.cross(U((0, 1, 0))).normalized(); y_ = d_.cross(x_)
def round__(t, a, b, n=12): return [c + d_ * t + x_ * math.cos(q) * a + y_ * math.sin(q) * b for q in np.linspace(0, math.tau, n, False)]
loft([round__(t, a, b) for t, a, b in ((0, .019, .014), (.010, .020, .015), (.05, .018, .013), (.11, .012, .010), (.128, .006, .005))], "leather", KNIFE); loft([round__(t, a, b) for t, a, b in ((-.004, .021, .016), (.012, .0215, .0165))], "dleather", KNIFE)
first = len(V); loft([round__(t, a, b) for t, a, b in ((.004, .013, .010), (-.020, .013, .010), (-.052, .016, .012), (-.064, .015, .011), (-.069, .008, .006))], "steel", KNIFE); tone(first, [12] * 5, lambda i, u: .60 + .36 * bump(u, .30, .12) - .3 * bump(u, .7, .16))

# ---------------------------------------------------------------- legs: wide dark trousers gathered under the knee, brown boots with two straps; the right leg in steel
LN = 22 if LOW else 34; A = np.linspace(-math.pi, math.pi, LN, False); LEGX = .082
first = len(V); loft([[shirt(max(.86, z), a, -.004 - .010 * step(.86, .76, z)) + U((0, 0, min(0, z - .86))) for a in A_] for z in (.90, .86, .82, .785, .765)], "trouser", onbody)
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg"); knee = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"Fix_{k}_Knee": t})(step(.36, .45, p[2])), "leg")          # its lower end stays on the greave, only the point goes with the thigh: all on the half joint it hung in the air before a bent knee
    legw = lambda p, f=w: pelvis(p) if p[2] > .84 else f(p); legw.region = "leg"
    TR = [(.86, .056, .058, .086, -.004), (.80, .068, .068, .094, -.004), (.74, .076, .075, .096, -.004), (.66, .080, .078, .092, -.002), (.58, .083, .080, .090, .000), (.52, .085, .082, .091, .002), (.47, .086, .083, .092, .003), (.435, .086, .080, .089, .005), (.408, .085, .070, .078, .008), (.390, .084, .058, .062, .011), (.378, .083, .049, .052, .012)]
    if not LOW: TR = [tuple(np.interp(z, [r[0] for r in TR[::-1]], [r[q] for r in TR[::-1]]) if q else z for q in range(5)) for z in np.linspace(.86, .378, 22)]
    crease = lambda z, a: (.0032 * math.sin(4 * a + 46 * z) + .0022 * math.sin(7 * a - 30 * z)) * step(.38, .42, z) * step(.84, .74, z) + .004 * math.sin(9 * a) * bump(z, .400, .014)
    first = len(V); loft([[U((s * (x + (rx + crease(z, a)) * math.sin(a)), y - (ry + crease(z, a)) * math.cos(a), z)) for a in A] for z, x, rx, ry, y in TR], "trouser", legw)
    tone(first, [LN] * len(TR), lambda i, u: .46 + 46 * crease(TR[i][0], math.tau * u - math.pi) + .12 * bump(u, .40, .06) - .24 * bump(TR[i][0], .385, .012) - .12 * bump(TR[i][0], .84, .05))
    BOOT = [(.395, .0450, .0480, .012), (.372, .0485, .0510, .013), (.345, .0490, .0530, .015), (.31, .0465, .0510, .018), (.27, .0425, .0470, .022), (.22, .0375, .0425, .027), (.17, .0340, .0400, .032), (.130, .0340, .0400, .035), (.105, .0365, .0430, .035), (.080, .0390, .0470, .031)]
    def shank(z, a, off=0): rx, ry, y = (float(np.interp(z, [r[0] for r in BOOT[::-1]], [r[q] for r in BOOT[::-1]])) for q in (1, 2, 3)); return U((s * (LEGX + (rx + off) * math.sin(a)), y - (ry + off) * math.cos(a), z))
    first = len(V); loft([[shank(r[0], a) for a in A] for r in BOOT], "leather", w); tone(first, [LN] * len(BOOT), lambda i, u: .54 + .26 * bump(u, .40, .06) - .22 * bump(u, .66, .10) - .24 * (i == 0) - .10 * (i > 7))
    line([shank(z, 0, .0008) for z in np.linspace(.33, .14, 8)], .0010, "dleather", w)
    for z, o in ((.352, .004), (.254, .004)):
        first = len(V); loft([[shank(z + d, a, o_) for a in A] for d, o_ in ((.012, .0005), (.011, o), (-.011, o), (-.012, .0005))], "leather", shin); tone(first, [LN] * 4, lambda i, u: (.4, .74, .56, .3)[i] + .16 * bump(u, .40, .06))
        p = shank(z, deg(100), .0075); frame(p, U((0, 1, 0)), U((0, 0, 1)), .0115, .0110, .0019, "silver", shin)
    if s < 0:
        # greave: a long plate before the shin with a ridge, its lower end flaring over the foot
        GH = lambda u: .98 - .06 * u + .20 * bump(u, 1, .1); rows = [(.375, .020), (.355, .0125), (.32, .0110), (.26, .0105), (.20, .0100), (.15, .0095), (.128, .0130), (.112, .0200)]; cols = 11 if LOW else 19; g = []
        for i, (z, o) in enumerate(rows):
            u = i / (len(rows) - 1); g.append([shank(z + (.026 * (abs(q) ** 1.3) if i == 0 else .012 * abs(q) if i == 7 else 0) * (1 if i == 0 else -1) + (-.030 if i == 0 else 0), q * GH(u), o + .007 * bump(q, 0, .10)) for q in np.linspace(-1, 1, cols)])
        first = len(V); slab(g, .004, "steel", shin)
        for i in range(8):
            for j in range(cols): q = j / (cols - 1) * 2 - 1; TONE[first + i * cols + j] = max(0, min(1, (.44 if q < 0 else .70) + .34 * bump(q, .16, .10) - .26 * step(.4, 1, abs(q)) + .06 * (i == 7))); TONE[first + (8 + i) * cols + j] = .12
        line([p for p in g[0]] + [r[-1] for r in g[1:]] + [p for p in g[-1][-2::-1]] + [r[0] for r in g[-2:0:-1]], .0034, "steel", shin, closed=True); line([r[cols // 2] + U((0, -.0008, 0)) for r in g[1:]], .0011, "iron", shin)
        for z, q in ((.315, .8), (.140, .8)): rivet(shank(z, q * 1.4, .013), shin, .0036, "iron")
        # knee: a pointed plate whose upper tip stands away from the leg, and a small one like a V under it
        def kn(x, z, y): return U((s * (LEGX + x), y, z))
        KN = [(.470, .001, -.134, 0), (.455, .015, -.126, .003), (.436, .034, -.116, .010), (.418, .052, -.111, .024), (.398, .049, -.114, .024), (.378, .046, -.103, .022), (.358, .024, -.088, .010), (.342, .002, -.080, .0)]; g = []
        for z, half_, y, bend in KN: g.append([kn(half_ * q, z + .010 * abs(q) * (1 if z < .42 and z > .37 else 0), y + bend * abs(q) ** 1.5 * 1.3) for q in (-1, -.55, 0, .55, 1)])
        first = len(V); slab(g, .006, "steel", knee)
        for i in range(8):
            for j in range(5): TONE[first + i * 5 + j] = ((.62, .74, .86, .92, .80) if i < 4 else (.42, .50, .60, .66, .56))[j]; TONE[first + 40 + i * 5 + j] = .12
        line([r[0] for r in g] + [r[-1] for r in g[::-1]], .0034, "steel", knee, closed=True); line([r[2] + U((0, -.0012, 0)) for r in g], .0011, "iron", knee); line([p + U((0, -.0012, 0)) for p in g[4]], .0010, "iron", knee)
        slab([[kn(x, z_ - .042 * (1 - abs(x) / .050), y + .42 * abs(x)) for x in (-.050, -.025, 0, .025, .050)] for z_, y in ((.372, -.092), (.350, -.082))], .005, "steel", knee)
    # shoe: brown, steel over the toes, the instep and the heel, a dark sole
    SHOE = [(.091, .018, .016, .070), (.084, .034, .014, .098), (.060, .0405, .014, .112), (.025, .0420, .014, .108), (-.010, .0425, .014, .096), (-.045, .0460, .014, .076), (-.080, .0490, .014, .062), (-.108, .0440, .014, .052), (-.128, .0310, .014, .042), (-.141, .0140, .018, .032)]
    fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1])), "leg"); n = 14 if LOW else 22; q_ = np.linspace(0, math.tau, n, False)
    look = lambda y, j: float(np.interp(-y, [-r[0] for r in SHOE], [r[j] for r in SHOE]))
    def hoop(y, off=0, low=0): h_, z0, z1 = look(y, 1) + off, look(y, 2) - off * low, look(y, 3) + off; c_, d = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * (LEGX + .003) + math.copysign(abs(math.cos(a)) ** .72, math.cos(a)) * h_, y, c_ + math.copysign(abs(math.sin(a)) ** .72, math.sin(a)) * d)) for a in q_]
    first = len(V); loft([hoop(r[0]) for r in SHOE], "leather", fw); tone(first, [n] * len(SHOE), lambda i, u: .46 + .30 * math.sin(math.tau * u))
    def cap(ys, colour="steel", o=.0035):
        first = len(V); rs = [hoop(y, o) for y in ys]; loft(rs, colour, fw); tone(first, [n] * len(ys), lambda i, u: .46 + .36 * math.sin(math.tau * u) + .20 * bump(u, .16, .05)); return rs
    toe = cap((-.082, -.092, -.103, -.115, -.128, -.137, -.1425)); line([p + U((0, .001, 0)) for p in toe[0]], .0030, "steel", fw, closed=True); cap((.050, .066, .080, .088, .0925))
    g = [[U((s * (LEGX + .003) + x * w_, y, z - 9.0 * x * x - (.004 if abs(x) > .03 else 0))) for x in (-.040, -.022, 0, .022, .040)] for y, z, w_ in ((.004, .134, .80), (-.020, .113, .88), (-.046, .088, .98))]; first = len(V); slab(g, .006, "steel", fw)
    for i in range(3):
        for j in range(5): TONE[first + i * 5 + j] = (.60, .74, .88, .70, .50)[j] - .08 * i
    line([p for p in g[0]] + [g[1][-1]] + [p for p in g[2][::-1]] + [g[1][0]], .0030, "steel", fw, closed=True)
    def sole(ys, z0, z1, o): loft([[U((s * (LEGX + .003) + q * (look(y, 1) + o), y, z)) for q, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z in (z0, (z0 + z1) / 2, z1)], "dark", fw)
    sole((.094, .080, .055, .034), 0, .020, .0045); sole((.036, .010, -.030, -.070, -.100, -.122, -.138, -.146), .003, .017, .0050)

# ---------------------------------------------------------------- hair: dark and shaved at the sides and behind, long and red on top, swept up and back
LOWCUT = ((0, 52, 56, 61.5, 71, 78, 83, 88, 100, 108, 115, 126, 140, 180), (1.640, 1.640, 1.617, 1.592, 1.5675, 1.541, 1.546, 1.562, 1.550, 1.514, 1.486, 1.474, 1.471, 1.471))
def el_of(z, off=0): return math.asin(max(-1, min(1, (z - MID.z) / (SIZE.z + off))))
def onskin(az, z, off):
    """A place on the skin of the head as it is, at an angle and a height."""
    a = az; d = U((math.sin(a), -math.cos(a), 0)); top_ = U((0, .020, z)); hit = HEADTREE.ray_cast(top_ + d * .40, -d, .40); r = (hit[0] - top_).length if hit[0] is not None and (hit[0] - top_).dot(d) > 0 else 1
    zf = 1.3236 + .8802 * (z - 1.4693); deep = float(np.interp(zf, (1.320, 1.335, 1.36, 1.38, 1.40, 1.42, 1.50), (.055, .059, .070, .079, .083, .083, .079))) / .836; lim = 1 / math.hypot(math.sin(a) / (.081 / .766), math.cos(a) / deep)          # the sheet: a flat back of the head, drawn in towards the neck
    return top_ + d * (min(r, lim) + off + .0015)
ns = 40 if LOW else 72; AZ = np.linspace(deg(53), math.tau - deg(53), ns); T_ = np.linspace(0, 1, 9 if LOW else 16)
lowz = lambda a: float(np.interp(degs(a), *LOWCUT)); rows = [[onskin(a, lowz(a) + (1.650 - lowz(a)) * t, .0030) for a in AZ] for t in T_]
for _ in range(2):          # even, so that no corner of the skin below shows in it
    for r in rows: r[1:-1] = [(r[i - 1] + r[i] * 2 + r[i + 1]) / 4 for i in range(1, ns - 1)]
first = len(V); slab(rows, .006, "under", HEADW, "HAIR"); TONE.update({first + i * ns + j: .56 + .16 * math.sin(31 * AZ[j]) * (T_[i] < .8) - .30 * step(.60, .9, T_[i]) for i in range(len(T_)) for j in range(ns)})
# the red hair as one mass under the locks
CAPLOW = ((-180, -140, -115, -90, -66, -45, -28, -14, -4, 8, 22, 45, 66, 90, 115, 140, 180), (1.408, 1.414, 1.424, 1.444, 1.455, 1.459, 1.464, 1.468, 1.461, 1.467, 1.465, 1.459, 1.455, 1.444, 1.424, 1.414, 1.408)); n_ = 40 if LOW else 80; A = np.linspace(-180, 180, n_, False); capz = lambda a: float(np.interp(a, *CAPLOW)); ups = np.linspace(0, 1, 8 if LOW else 16); first = len(V)
def groove(a, t): return -.0022 * (.5 + .5 * math.cos(math.radians(a) * 13 + 3.2 * t)) * math.sin(math.pi * min(1, .12 + t))
loft([[head_at(mass(a, capz(a), -.012)) for a in A]] + [[head_at(mass(a, capz(a) + (1.541 - capz(a)) * t, groove(a, t))) for a in A] for t in ups], "hair", HEADW, "HAIR"); tone(first, [n_] * (len(ups) + 1), lambda i, u: .30 + .16 * math.cos(math.tau * u * 13 + 3.2 * ups[max(0, i - 1)])); TONE.update({first + n_ * (len(ups) + 1) + i: .3 for i in range(2)})
def tuft_w(name, pts):
    f = follow(f"Hair_lock_{name}", [U(p) for p in eased(pts, 5)])
    def w(p): d = (U(p) - MID).length - SIZE.x; own = step(.018, .055, d); q = {n: v * own for n, v in f(p).items()}; q["J_Bip_C_Head"] = 1 - own; return best4(q)
    w.region = None; return w
for j_, (name, (pts, wide)) in enumerate(TUFTS.items()):
    thin = name.startswith("thin"); w = tuft_w(name, pts); shape = (lambda u: (.35 + .65 * min(1, 2.4 * u)) * (1 - .98 * max(0, (u - .45) / .55) ** 1.35)) if not thin else (lambda u: (1 - .96 * u ** 1.5)); n = 12 if LOW else 20; first = len(V); lock(pts, wide, "hair", .36 if not thin else .55, w, shape=shape, n=n)
    shade(first, n, 8, lambda u, g: max(0, .50 + .40 * bump(u, .40, .12) * (math.sin(g) > .2) - .34 * max(0, math.cos(g + (j_ % 2) * math.pi)) ** 1.3 + .05 * math.sin(j_ * 1.7) + .06 * u))

# ---------------------------------------------------------------- the greatsword in the right fist: ice-blue blade to the front, blue light in its middle, silver guard, dark blue grip
grip = HELD["grip"]; kw = fixed({"Greatsword": 1}); E_ = .000572          # one pixel of the enlarged sheet in the grown file
at_ = lambda t, up=0, x=0: grip + U((x, -t, up))
GUARD, TIP = .122, 1.227; py = lambda y: GUARD + (y - 580) * E_
BL = [(GUARD + .020, .040), (py(655), .042), (py(690), .050), (py(714), .0680), (py(760), .0668), (py(1000), .0610), (py(1300), .0560), (.80, .0515), (1.02, .0480), (1.095, .0470), (1.165, .0270), (1.205, .0110), (TIP, .0008)]; k0, first = len(C), len(V); rings = []
for t, hi in BL: th = .0100 * min(1, (TIP - t) / .13 + .06); flat_ = .62; rings.append([at_(t, hi, 0), at_(t, hi * flat_, th), at_(t, min(.0006, hi * .3), th * 1.15), at_(t, -min(.0006, hi * .3), th * 1.15), at_(t, -hi * flat_, th), at_(t, -hi, 0), at_(t, -hi * flat_, -th), at_(t, -min(.0006, hi * .3), -th * 1.15), at_(t, min(.0006, hi * .3), -th * 1.15), at_(t, hi * flat_, -th)])
loft(rings, "blade", kw)
for i in range(k0, len(C)): S[i] = False
tone(first, [10] * len(BL), lambda i, u: (1, .90, .80, .30, .22, .55, .22, .30, .80, .90)[round(u * 10) % 10])
for sd in (1, -1):          # the inlay on both faces: light rim, blue field, a spark of light in it
    face_ = lambda t, up, o: at_(t, up, sd * (.0100 * 1.15 + o)); IN = [(py(690), .012), (py(730), .0200), (py(885), .0205), (py(925), .0105), (py(1160), .0075), (py(1200), .0006)]
    slab([[face_(t, q * (h + .0045), .0008) for q in (-1, 0, 1)] for t, h in [(py(676), .006)] + IN[:-1] + [(py(1218), .0004)]], .0045, "silver", kw)
    first = len(V); slab([[face_(t, q * h, .0022) for q in (-1, 0, 1)] for t, h in IN], .004, "glow", kw)
    for i in range(6):
        for j in range(3): TONE[first + i * 3 + j] = (.50, .72, .36)[j] + (.12 if i in (1, 2) else -.10)
    first = len(V); slab([[face_(t, q * h + o, .0034) for q in (-1, 0, 1)] for t, h, o in ((py(752), .001, .002), (py(796), .0090, .000), (py(824), .003, -.003), (py(850), .0042, .001), (py(884), .0005, .000))], .003, "glow", kw); TONE.update({first + i: 1.0 for i in range(15)})
def across(t, rx, rz, m=12): return [at_(t) + U((math.cos(g) * rx, 0, math.sin(g) * rz)) for g in np.linspace(0, math.tau, m, False)]
GB = [(0, -95, 112, 24), (30, -93, 90, 22), (48, -60, 66, 19), (90, -36, 34, 15), (130, -28, 28, 13), (170, -24, 30, 13), (204, -30, 50, 13), (218, -66, 82, 11), (232, -52, 66, 9), (246, -24, 36, 5)]; bar = [(-x, a, b, h) for x, a, b, h in GB[:0:-1]] + GB; first = len(V)
loft([[at_(GUARD + a * E_, x * E_, 0), at_(GUARD + (a * .5 + b * .5) * E_ - .004, x * E_, h * E_), at_(GUARD + b * E_, x * E_, 0), at_(GUARD + (a * .5 + b * .5) * E_ - .004, x * E_, -h * E_)] for x, a, b, h in bar], "silver", kw)
tone(first, [4] * len(bar), lambda i, u: (.86, .62, .34, .62)[round(u * 4) % 4] + .10 * (i in (1, 2, len(bar) - 2, len(bar) - 3)))
for sd in (1, -1):          # the gem in the guard
    d_ = lambda x, y, o: at_(GUARD + (y - 20) * E_, x * E_, sd * (24 * E_ + o)); slab([[d_(x * h, y, .0008) for x in (-1, 0, 1)] for y, h in ((-52, 1), (-14, 34), (0, 74), (30, 34), (92, 1))], .010, "silver", kw)
    first = len(V); slab([[d_(x * h, y, .0032 + (.003 if x == 0 else 0)) for x in (-1, 0, 1)] for y, h in ((-34, 1), (0, 26), (36, 1))], .006, "glow", kw); TONE.update({first + i: x for i, x in enumerate((.6, .8, .5, .7, 1, .4, .5, .7, .3))})
loft([across(py(y), a * E_, b * E_) for y, a, b in ((495, 40, 44), (490, 42, 46), (470, 40, 44), (464, 34, 38))], "silver", kw)
m = 10 if LOW else 14; hs = np.linspace(py(466), py(182), 16 if LOW else 30); first = len(V); loft([across(t, (.0145 + .0012 * (i % 2)), (.0170 + .0012 * (i % 2)), m) for i, t in enumerate(hs)], "grip", kw); tone(first, [m] * len(hs), lambda i, u: .30 + .34 * (i % 2) + .24 * bump(u, .25, .1))
loft([across(py(y), a * E_, b * E_) for y, a, b in ((186, 30, 34), (180, 38, 42), (158, 38, 42), (150, 32, 36), (132, 28, 32), (92, 36, 48), (62, 24, 34), (34, 2, 3))], "silver", kw)
for sd in (1, -1): slab([[at_(py(y), x * h * E_, sd * (30 + o) * E_) for x in (-1, 0, 1)] for y, h, o in ((126, 1, 2), (94, 24, 12), (50, 1, 0))], .006, "glow", kw)

# ---------------------------------------------------------------- the round steel shield on the left arm: a flat rim with rivets, a low cone, a boss; two leather straps behind
C_ = HELD["shield"]; sw = fixed({"Shield": 1}); R_ = .191; m = 32 if LOW else 56
def disc(r, z): return [C_ + U((r * R_ * math.cos(g), r * R_ * math.sin(g), z)) for g in np.linspace(0, math.tau, m, False)]
PRO = [(.02, -.004), (.60, -.004), (.93, -.004), (.985, -.002), (1, .004), (.995, .014), (.97, .018), (.82, .024), (.80, .020), (.785, .0235), (.55, .036), (.37, .044), (.365, .049), (.27, .051), (.26, .050), (.18, .060), (.09, .067), (.01, .069)]; first = len(V)
loft([disc(r, z) for r, z in PRO], "steel", sw)
def shine(i, u):
    base = (.30, .36, .42, .5, .5, .85, .72, .66, .20, .55, .60, .56, .85, .70, .25, .60, .70, .80)[i]; return base + (.26 * bump(u, .32, .08) - .20 * bump(u, .78, .12) + .12 * bump(u, .62, .05)) * (i > 4)
tone(first, [m] * len(PRO), shine)
for i in range(8):
    g = math.tau * i / 8; d_ = U((math.cos(g), math.sin(g), 0)); rivet(C_ + d_ * R_ * .895 + U((0, 0, .024)), sw, .0075); rivet(C_ + d_ * R_ * .315 + U((0, 0, .052)), sw, .0050); rivet(C_ + d_ * R_ * .895 + U((0, 0, -.006)), sw, .0055)
for x0, y0, x1, y1 in ((.42, .52, .52, .66), (-.62, .10, -.60, .24), (.50, -.44, .58, -.52), (-.44, -.42, -.34, -.60)):          # scratches
    line([C_ + U((x0 * R_, y0 * R_, .0405 + .0012)), C_ + U(((x0 + x1) / 2 * R_, (y0 + y1) / 2 * R_, .0345 + .0022)), C_ + U((x1 * R_, y1 * R_, .0285 + .0014))], .0008, "iron", sw)
f_ = HELD["fist"]; bar_ = [U((f_.x, f_.y - .080, C_.z - .003)), U((f_.x, f_.y - .056, f_.z)), U((f_.x, f_.y + .056, f_.z)), U((f_.x, f_.y + .080, C_.z - .003))]
tube(bar_, .0100, "leather", sw, sides=8); sx = C_.x - .085
slab([[U((sx + d, y, z)) for d in (-.013, 0, .013)] for y, z in ((C_.y - .110, C_.z - .005), (C_.y - .072, C_.z - .010), (C_.y - .050, C_.z - .060), (C_.y - .028, C_.z - .108), (C_.y + .028, C_.z - .108), (C_.y + .050, C_.z - .060), (C_.y + .072, C_.z - .010), (C_.y + .110, C_.z - .005))], .005, "leather", sw)
for x in (f_.x, sx):
    for q in (-1, 1): box(U((x, C_.y + q * .098, C_.z - .006)), (.028, .050, .006), "leather", sw); rivet(U((x, C_.y + q * .104, C_.z - .010)), sw, .0055)
WHOLE = False
