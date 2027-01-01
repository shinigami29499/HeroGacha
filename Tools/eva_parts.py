"""eva_parts.py: body, dress, boots, horns and hair of Eva, the black sister of the twin hero, after the owner's sheet of 1 January 2027 (work/twins-owner-2027-01-01/sheet-black.webp). Run by make_eva.py, twice: LOW = False for the grown body, LOW = True for the one of the fight. The common makers are those of celestia_parts.py (copied here).
Places are those of the fight body, measured on the sheet; the shapes of trunk, skirt, ruffle, sleeves and hair stand in eva_shape.py."""
U = Vector; SPOT.clear(); LENGTH.clear(); FINE = None
if "plain_add" not in globals(): plain_add = add
def add(verts, faces, colour, weight, kind="CLOTH", smooth=True):
    """While FINE is set, small gold, stones and tassels go into that material: with the outline of the cloth they drowned in brown."""
    plain_add(verts, faces, colour, weight, FINE if FINE and kind == "CLOTH" and colour in ("gold", "carve", "turq", "pale", "pearl", "tassel") else kind, smooth)
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
def whole(f):
    """Also the small things, in both bodies."""
    def g(*a, **k):
        global WHOLE
        old, WHOLE = WHOLE, True; f(*a, **k); WHOLE = old
    return g
@whole
def line(pts, r, colour, weight, sides=4, closed=False):
    if not closed: tube(pts, lambda t: r, colour, weight, sides=sides); return
    P_ = [U(p) for p in pts]; n = len(P_); mid = sum(P_, U()) / n; v = []
    for i in range(n):
        t = (P_[(i + 1) % n] - P_[i - 1]).normalized(); a = P_[i] - mid; a = (a - t * a.dot(t)).normalized(); b = t.cross(a); v += [P_[i] + (a * math.cos(q * math.tau / sides) + b * math.sin(q * math.tau / sides)) * r for q in range(sides)]
    add(v, [(i * sides + q, i * sides + (q + 1) % sides, (i + 1) % n * sides + (q + 1) % sides, (i + 1) % n * sides + q) for i in range(n) for q in range(sides)], colour, weight)
@whole
def ribbon(on, pts, wide, colour, weight, closed=False, up=.0016, thick=.0035, light=None):
    """A flat stroke on a surface. on(x, y, off): the place x aside and y up on it. light(t): painted light along it."""
    P = np.array(pts, float); n = len(P); g = []
    for i in range(n + (1 if closed else 0)):
        a, b = (P[(i - 1) % n], P[(i + 1) % n]) if closed else (P[max(i - 1, 0)], P[min(i + 1, n - 1)]); c = P[i % n]
        d1, d2 = c - a, b - c; d1 = d1 / (np.linalg.norm(d1) or 1); d2 = d2 / (np.linalg.norm(d2) or 1); d1 = d2 if not d1.any() else d1; d2 = d1 if not d2.any() else d2
        t = d1 + d2; t /= np.linalg.norm(t) or 1; m = np.array([-t[1], t[0]]) * wide / max(.5, abs(float(np.dot(t, d1)))); g.append([on(*(c + m * k), up) for k in (-1, 1)])
    first = len(V); slab(g, thick, colour, weight)
    if light and len(V) > first: R = len(g); TONE.update({first + o * 2 * R + i * 2 + j: light(i / (R - 1)) for o in (0, 1) for i in range(R) for j in (0, 1)})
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
def pale_lining(first):
    """The cream lining goes into the material of the thin white cloth: with the shade of the thick cloth it looked like dirty grey in the evening."""
    for i in range(first, len(K)):
        if C[i] == "lining" and K[i] == "CLOTH": K[i] = "VEIL_CLOTH"
turned = lambda a: (a + math.pi) % math.tau - math.pi
def bright(a, mid, half, soft=.09): return step(half + soft, half - soft * .3, abs(a - mid))
def metal(a, z=0):
    """Light of polished gold round a limb: clear stripes, a broad bright one in front, dark ones beside it, thin ones further round."""
    a = turned(a); return .34 + .62 * bright(a, .06, .24) + .22 * bright(a, .06, .42, .06) - .24 * bright(a, .74, .12) - .20 * bright(a, -.66, .12) + .42 * bright(a, -1.12, .09) + .40 * bright(a, 1.32, .11) - .14 * bright(abs(a), 1.75, .14) + .34 * bright(abs(a), 2.6, .20)
def hoop(on, z0, z1, off, weight, n, rim=.0013, dip=lambda a: 0, light=metal):
    """A closed band of gold round a limb between two heights, with a raised rim at both edges. on(a, z, off)."""
    A_ = np.linspace(0, math.tau, n, False); surface([[on(a, z + dip(a), o) for a in A_] for z, o in ((z0, off - .005), (z0, off), (z0 + (z1 - z0) * .18, off + .0006), ((z0 + z1) / 2, off + .0008), (z1 - (z1 - z0) * .18, off + .0006), (z1, off), (z1, off - .005))], "gold", weight, lambda i, j: light(j * math.tau))
    for z in (z0, z1): line([on(a, z + dip(a), off + .0004) for a in A_], rim, "carve", weight, closed=True)

SMOOTHED = {}          # corners that face otherwise than they are built, see hair_light() in make_celestia.py
def sunk(first, way="sunk"):
    """Small gold: only its front looks outwards, all the rest into her. So the wide outline of the game stays narrow and behind it, and does not cover it. way: the way out, when it is not the front."""
    for i in range(first, len(V)): SMOOTHED[i] = way
def sunk_on(first, near):
    """The same for a strap round a leg. near: places on it with the way out of the leg."""
    for i in range(first, len(V)): SMOOTHED[i] = min(near, key=lambda q: (Vector(V[i]) - q[0]).length_squared)[1]
OWNER = lambda n: "J_Bip_C_Hips" if n.startswith(("Cloth_Skirt", "Cloth_Bow", "Hang_tassel", "Hang_sun", "Hang_loop")) else "J_Bip_C_UpperChest" if n.startswith(("Cloth_Mantle", "Cloth_Stream")) else n
def worn_at(q, w):
    """Where a corner must be in the grown file so that it stands at q in the fight; a chain has the size of the bone it hangs from."""
    w_ = {}
    for n, x in w.items(): w_[OWNER(n)] = w_.get(OWNER(n), 0) + x
    return undo(Vector(q), list(w_.items()))
def told(ws, more=9):
    """One weight for each corner in turn, twice for a sheet with two sides."""
    it = iter([best4(w) for w in ws] * 2 + [best4(ws[0])] * more); f = lambda p: next(it); f.region = None; return f
def spots(first, at):
    for i, q in enumerate(at): SPOT[first + i] = q
def frame(out, up=(0, 0, 1)):
    o = U(out).normalized(); b = U(up); b = (b - o * b.dot(o)).normalized(); return b.cross(o).normalized() * -1, b, o
@whole
def disc(c, out, rx, rz, tie, field=None, deep=.006, colour="gold", up=(0, 0, 1), n=None, edge=lambda a: 1, tone=None, far=.004):
    """A round plate that lies on her, its drawing from a field of the picture. c: its middle in the grown file, rx, rz: half width and height there."""
    a_, b_, o_ = frame(out, up); n = n or (14 if LOW else 22); c = U(c); rows = ((1.0, -far), (1.0, deep * .35), (.90, deep * .75), (.55, deep), (.20, deep * 1.08)); A = np.linspace(0, math.tau, n, False); first = len(V)
    loft([[c + a_ * math.sin(a) * rx * k * edge(a) * (1 - SLIM_ * (.5 + .5 * math.cos(a)) ** 1.3) + b_ * math.cos(a) * rz * k * edge(a) + o_ * h for a in A] for k, h in rows], colour, tie); sunk(first, tuple(o_))
    if field: spots(first, [spot_in(field, .5 + .5 * min(k, .97) * math.sin(a), .5 + .5 * min(k, .97) * math.cos(a)) for k, h in rows for a in A] + [spot_in(field, .5, .5)] * 2)
    else:
        for i, (k, h) in enumerate(rows):
            for j, a in enumerate(A): TONE[first + i * n + j] = tone(a, k) if tone else .5
        TONE[first + 5 * n] = TONE[first + 5 * n + 1] = tone(0, 0) if tone else .6
def gem(c, out, rx, rz, tie, colour="turq", deep=.006, up=(0, 0, 1), drop=0, n=None, slim=0):
    """A polished stone: dark above, lit below and one white spark. drop: how much narrower it is above."""
    global SLIM_
    SLIM_ = slim; e = lambda a: 1 - drop * max(0, math.cos(a)) ** 2 * abs(math.sin(a)) ** .5; disc(c, out, rx, rz, tie, None, deep, colour, up, n, e, lambda a, k: max(0, min(1, .50 - .34 * k * math.cos(a) + .55 * math.exp(-((a - 5.6) / .5) ** 2) * (.35 < k < .8) - .22 * (k > .95)))); SLIM_ = 0
SLIM_ = 0

@whole
def tassel(pts, r, tie, colour="cord", to=None, cap="gold", knob=.45):
    """A tassel along a chain of places: knob, then threads that open downwards. to: into the grown body."""
    q = flow(pts, 7 if LOW else 11); n = len(q); m = 8 if LOW else 12; rings = []; to = to or (lambda p: U(p)); wide = lambda t: r * (.24 + .34 * step(0, .16, t) - .06 * step(.16, .30, t) + .50 * t ** 1.3)
    fr = frames([tuple(p) for p in q])
    for i, (p, a, b) in enumerate(fr): t = i / (n - 1); rings.append([to(p + (a * math.cos(g) + b * math.sin(g)) * wide(t) * (1 + .10 * math.cos(4 * g) * t)) for g in np.linspace(0, math.tau, m, False)])
    first = len(V); loft(rings, colour, tie)
    if len(V) > first: tone(first, [m] * n, lambda i, u: .52 + .36 * math.cos(math.tau * 4 * u) - .24 * (i < 2))
    p0 = q[0]; first = len(V); ball(to(p0), tuple((to(p0 + U((r * knob * 1.5, 0, 0)) ) - to(p0)).length for _ in range(3)), cap, tie, n=8, m=6)
# ---------------------------------------------------------------- trunk; what the dress covers lies just under it
ROUND = 48 if LOW else 80; ANGLES = np.linspace(0, math.tau, ROUND, False)
ZV = np.r_[np.arange(.945, 1.245, .0125 if LOW else .008), 1.248, 1.258, 1.268, 1.278, 1.287, 1.295]
def skin_at(z, a): return around(z, a, -.0055 * step(1.190, 1.168, z))
surface([[skin_at(z, a) for a in ANGLES] for z in ZV], "skin", trunk, lambda i, j: (lambda z, a: .55 - .30 * step(1.244, 1.256, z) - step(.3, 0, math.cos(a)) * (.26 * g_(abs(a), math.pi, .10) * step(1.22, 1.17, z)))(float(np.interp(i, np.linspace(0, 1, len(ZV)), ZV)), turned(j * math.tau)), "SKIN")
hips_ = there(pelvis, "trunk"); ZH = np.r_[np.arange(.965, .765, -.014 if LOW else -.009), .780, .772]
surface([[around(z, a, -.004 * step(.960, .935, z)) for a in ANGLES] for z in ZH], "white", hips_, lambda i, j: .46)          # plain closed white shorts under the skirt, so short that they never show while she stands
LOW_A = [.752] * len(ANGLES)
def gusset(k, down):
    """The closed lower side of the shorts between her legs, a little round."""
    q = [Vector(around(LOW_A[j], a, .0028)) for j, a in enumerate(ANGLES)]; m = sum(q, Vector()) / len(q); low = min(p.z for p in q); return [Vector((m.x + (p.x - m.x) * k, m.y + (p.y - m.y) * k, p.z + (low - down - p.z) * (1 - k) ** .5)) for p in q]
surface([[around(.955 + (LOW_A[j] - .955) * t, a, o) for j, a in enumerate(ANGLES)] for t, o in ((0, -.003), (0, .0022), (.17, .0026), (.34, .0030), (.5, .0032), (.67, .0032), (.84, .0032), (1, .0028))] + [gusset(k, d) for k, d in ((.90, .004), (.70, .010), (.40, .014), (.05, .016))], "white", hips_, lambda i, j: .46)
# ---------------------------------------------------------------- legs and the boots
DY = lambda z: -.0105 * step(.74, .56, z) * (1 - .25 * step(.12, .03, z))          # her legs stand a little further forwards than Solenne's (left view)
LEG = [(.066, .0550, .0275, -.012, .0620), (.085, .0550, .0265, -.012, .0595), (.100, .0550, .0245, -.0085, .0550), (.115, .0553, .0240, -.0045, .0530), (.130, .0555, .0248, -.0010, .0525), (.150, .0570, .0232, .0, .0525), (.170, .0585, .0226, .0002, .0530), (.200, .0610, .0240, .0004, .0570), (.230, .0630, .0275, -.0005, .0625), (.260, .0665, .0315, -.0030, .0675), (.290, .0690, .0360, -.0060, .0720), (.320, .0692, .0400, -.0085, .0755),
       (.350, .0692, .0428, -.0110, .0770), (.380, .0697, .0435, -.0145, .0755), (.405, .0705, .0425, -.0190, .0700), (.425, .0705, .0418, -.0235, .0630), (.445, .0690, .0412, -.0300, .0560), (.465, .0655, .0408, -.0375, .0500), (.485, .0635, .0408, -.0410, .0465), (.505, .0632, .0415, -.0422, .0455), (.530, .0650, .0440, -.0450, .0470), (.560, .0685, .0480, -.0500, .0500), (.600, .0735, .0530, -.0590, .0550), (.640, .0765, .0555, -.0680, .0600), (.680, .0770, .0578, -.0745, .0650), (.720, .0765, .0592, -.0790, .0700), (.760, .0740, .0605, -.0815, .0760), (.790, .0700, .0600, -.0825, .0800)]
def limb(s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    x, r, f, b = (_c(z, [q[0] for q in LEG], [q[k] for q in LEG]) for k in (1, 2, 3, 4)); n, c = math.sin(a), math.cos(a); e = .94; return L(s * (x + math.copysign(abs(n) ** e, n) * (r + off)), (f + b) / 2 - math.copysign(abs(c) ** e, c) * ((b - f) / 2 + off) + DY(z), z)
N_ = 22 if LOW else 32; AL = np.linspace(-math.pi, math.pi, N_, False)
AF = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
# the boot's foot: distance along it (heel behind, toe in front), half width, sole, top. Heel seat raised on a post, the ball of the foot and the toes on the floor.
BOOT = [(.0585, .0160, .0440, .0950), (.0540, .0235, .0430, .1080), (.0440, .0285, .0420, .1130), (.0300, .0300, .0400, .1130), (.0140, .0298, .0355, .1085), (.0000, .0296, .0290, .0990), (-.0140, .0305, .0200, .0880), (-.0280, .0318, .0120, .0780), (-.0420, .0335, .0070, .0660), (-.0560, .0345, .0050, .0550), (-.0700, .0340, .0042, .0450), (-.0800, .0310, .0040, .0350), (-.0870, .0230, .0042, .0260), (-.0900, .0120, .0050, .0200)]
YB = [-q[0] for q in BOOT]
def boot_pt(s, d, a, off=0):
    r, z0, z1 = (float(np.interp(-d, YB, [q[k] for q in BOOT])) for k in (1, 2, 3)); c, h = (z0 + z1) / 2, (z1 - z0) / 2; m_ = lambda v: math.copysign(abs(v) ** .84, v)
    return L(s * (.0550 + m_(math.sin(a)) * (r + off)), d, c + m_(math.cos(a)) * (h + off))          # a = 0 is the top, positive to the outside
BOOTTOP = .178
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg"); ZL = np.r_[np.linspace(.785, .54, 11 if LOW else 17), np.linspace(.522, .39, 9 if LOW else 14), np.linspace(.365, .070, 13 if LOW else 22)]
    surface([[limb(s, z, a, -.012 * step(.750, .785, z)) for a in AL] for z in ZL], "skin", w, lambda i, j: (lambda z, a: .58 - .22 * g_(z, .447, .014) * g_(a, 0, .60) + .05 * g_(z, .475, .016) * g_(a, 0, .5) - .12 * g_(z, .470, .035) * g_(abs(a), .95, .20) - .17 * step(-.2, -.8, math.cos(a)) - .11 * step(.45, .95, -math.sin(a)) - .10 * step(.70, .76, z))(float(np.interp(i, np.linspace(0, 1, len(ZL)), ZL)), turned(j * math.tau - math.pi)), "SKIN")
    # the legs of the shorts: white cloth on the upper thighs, so that under a lifted skirt nothing but white is seen
    surface([[limb(s, .792 + (.700 - .792) * t, a, o) for a in AL] for t, o in ((0, -.004), (.04, .0030), (.3, .0036), (.6, .0038), (.94, .0034), (1, .0024), (1, -.004))], "white", w, lambda i, j: .52 - .22 * (i > .8))
    fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.040, -.085, p[1])), "leg"); ankle = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"J_Bip_{k}_Foot": t})(step(.150, .100, p[2])), "leg")
    both_ = lambda p, a_=ankle, f_=fw: a_(p) if p[1] > -.02 or p[2] > .11 else f_(p)          # the boot in one piece: shaft on the shin and ankle, front of the foot on foot and toes
    both_.region = "leg"
    # ---- the boot: a shaft up to the calf, the foot with its heel seat, a heel post, the laces
    ZB = ((BOOTTOP, -.0025), (BOOTTOP, .0040), (BOOTTOP - .006, .0048), (.160, .0050), (.140, .0050), (.120, .0050), (.105, .0048), (.090, .0044))
    surface([[limb(s, z, a, o) for a in AL] for z, o in ZB], "white", ankle, lambda i, j: .74 - .20 * step(-.2, -.9, math.cos(turned(j * math.tau - math.pi))) - .10 * i)
    DB = list(np.interp(np.linspace(0, 1, 16 if LOW else 24), np.linspace(0, 1, len(BOOT)), [q[0] for q in BOOT]))
    surface([[boot_pt(s, d, a, 0) for a in AF] for d in DB], "white", both_, lambda i, j: .70 - .22 * step(.3, 1, abs(math.sin(j * math.tau))) - .14 * step(0, .2, i))
    heel_ = there(rigid(f"J_Bip_{k}_Foot"), "leg"); HZ = np.linspace(.046, .000, 7)
    tube([L(s * .0550, .044 + .003 * (.046 - z) / .046, z) for z in HZ], lambda t: .0170 - .0062 * t ** .8, "white", heel_, sides=10)
    # the laces: black cord crossing up the front from the toe box to the top of the shaft, a bow at the top
    def front_(t, x, off=.0045):
        """t: 0 at the toe box, 1 at the top of the shaft; x: aside of the middle of the front in metres."""
        if t < .40: d = -.060 + .066 * t / .40; r = float(np.interp(-d, YB, [q[1] for q in BOOT])); return boot_pt(s, d, math.asin(max(-.95, min(.95, x / r))), off)
        z = .108 + (.172 - .108) * (t - .40) / .60; r = _c(z, [q[0] for q in LEG], [q[2] for q in LEG]); return limb(s, z, math.asin(max(-.95, min(.95, x / r))), off)
    TS = (.02, .20, .36, .52, .68, .84)
    for i in range(len(TS) - 1):
        for x0, x1 in ((-.0150, .0150), (.0150, -.0150)): line([front_(t, x0 + (x1 - x0) * t_, .0052) for t_, t in ((0, TS[i]), (.25, TS[i] + (TS[i + 1] - TS[i]) * .25), (.5, (TS[i] + TS[i + 1]) / 2), (.75, TS[i] + (TS[i + 1] - TS[i]) * .75), (1, TS[i + 1]))], .0017, "ribbon", both_, sides=4)
    c_ = U(front_(1.0, 0, .0075)); bow(c_, (s * 1, 0, 0), (0, 0, 1), (0, -1, 0), .0200, .0130, .0042, "ribbon", ankle)
    for q_ in (-1, 1): line([front_(1.0, q_ * .003, .0065), front_(.96, q_ * .012, .0075), L(s * (.0550 + q_ * .022), -.040, .150)], .0014, "ribbon", ankle, sides=4)
# ---------------------------------------------------------------- the top: a closed ring of white cloth round the trunk, the ruffle over shoulders and upper arms, the black ribbon under the breast with its bow
BZ = np.linspace(1.026, 1.150, 9 if LOW else 14)
surface([[bodice(a, z) for a in ANGLES] for z in BZ], "white", trunk, lambda i, j: .74 - .16 * step(.45, 0, i))
def tie_ruffle(s=0):
    def f(p):
        k = step(.105, .165, abs(p[0])); side = arm(1 if p[0] > 0 else -1)(p); got = {b: x * (1 - k) for b, x in trunk(p).items()}
        for b, x in side.items(): got[b] = got.get(b, 0) + x * k
        return best4(got)
    f.region = "trunk"; return f
RANG = np.linspace(-math.pi, math.pi, 64 if LOW else 104, False)
surface([[ruffle(a, r) for a in RANG] for r in range(len(RUF))], "white", tie_ruffle(), lambda i, j: (lambda r, a: .84 - .14 * r ** 2 + .10 * math.cos(16 * a) * r)(i, turned(j * math.tau)))
RIBROWS = ((1.030, .0062), (1.030, .0105), (1.048, .0110), (1.066, .0105), (1.066, .0062))
surface([[around(z, a, o) for a in ANGLES] for z, o in RIBROWS], "ribbon", trunk, lambda i, j: .56 - .08 * abs(2 * i - 1))
bow(U(front(0, 1.048, .0135)), (1, 0, 0), (0, 0, 1), (0, -1, 0), .0300, .0200, .0100, "ribbon", trunk)
# the two long ends of the ribbon hang on cloth chains of their own from the hips
for s, k in ((1, "L"), (-1, "R")):
    BT, BV = np.linspace(0, 1, 4), np.r_[np.linspace(0, .80, 8 if LOW else 14), .86, .92, .96, 1]; w_ = hang(f"Bow{k}", [.1, .9], BROWS); ws = [{b: x * step(.02, .12, v) for b, x in w_(t, v).items()} | {"J_Bip_C_Hips": 1 - step(.02, .12, v)} for v in BV for t in BT]; first = len(V)
    surface([[G(*tail(s, t, v)) for t in BT] for v in BV], "ribbon", told(ws), lambda i, j: .60 - .10 * abs(2 * j - 1), thick=.0032)
# ---------------------------------------------------------------- the choker and the crossed straps
AN = np.linspace(-math.pi, math.pi, 28 if LOW else 44, False); NT = ((0, -.004), (0, 0), (.12, .0016), (.5, .0020), (.88, .0016), (1, 0), (1, -.004))
surface([[T(*choker_xyz(a, t, o)) for a in AN] for t, o in NT], "ribbon", trunk, lambda i, j: .56)
disc(T(*choker_xyz(0, .5, .0050)), (0, -1, 0), .0055, .0055, trunk, None, .0030, "sole", n=10, tone=lambda a, k: .8 - .4 * (k > .95))
on_front = lambda x, y, off=0: front(x, y, off); on_back = lambda x, y, off=0: front(x, y, off, True)
for q in (1, -1):
    ribbon(on_front, smooth([(q * x, z) for x, z in STRAP_F], 4), .0050, "ribbon", trunk, up=.0040, thick=.0040)
    ribbon(on_back, smooth([(q * x, z) for x, z in STRAP_B], 4), .0050, "ribbon", trunk, up=.0040, thick=.0040)
# ---------------------------------------------------------------- the skirt: a closed round of chains, its front edge lies over the rear one
def on_chains(u, v):
    c = u * CHAINS; i = math.floor(c); x = c - i; t = max(0, v) * ROWS - .5; r = max(0, min(ROWS - 1, math.floor(t))); y = min(1, max(0, t - r)); n = min(r + 1, ROWS - 1); w = {}
    for a, p in ((i % CHAINS, 1 - x), ((i + 1) % CHAINS, x)):
        for b, q in ((r, 1 - y), (n, y)): w[f"Cloth_Skirt_{a}_{b}"] = w.get(f"Cloth_Skirt_{a}_{b}", 0) + p * q
    return w
def tie_skirt(u, v, p):
    own = step(.03, .16, v); got = {b: x * (1 - own) for b, x in pelvis(p).items()} if own < 1 else {}
    for b, x in on_chains(u, v).items(): got[b] = got.get(b, 0) + x * own
    return best4(got)
vs_ = np.r_[0, .03, .07, .11, .15, .20, .26, np.linspace(.33, 1, 13 if LOW else 24)]
_k = len(V); cloth(lambda u, v: G(*skirt(u * OVERLAP, z_(u * OVERLAP, v))), vs_, 120 if LOW else 190, .0046, lambda u, v, p: tie_skirt(u * OVERLAP, v, p), "white", "lining", small_skirt, .0040, "white", tuple(G(0, .01, .60)), light=lambda u, v: .74 - .12 * step(.15, 0, v), uv_out=lambda u, v: on_skirt(u * OVERLAP, v), uv_in=lambda u, v: on_lining(u * OVERLAP, v))
_n = (len(V) - _k) // 2
for i in range(_k + _n, len(V)): q = Vector(G(0, .01, .60)) - Vector(V[i]); q.z = 0; SMOOTHED[i] = (q.normalized() * .78 + Vector((0, 0, -.62))).normalized()          # the lining has one calm light, without streaks
# ---------------------------------------------------------------- arms: bare, with the sleeves over them
def around_arm(s, x, a, off=0):
    """a: 0 is behind, a quarter turn is up (the outside, once the arm hangs). x: how far from the middle, the arm straight."""
    r = _c(x, (.055, .080, .100, .118, .135, .150, .170, .190, .220, .260, .290, .310, .335, .360, .400, .440, .470, .500), (.0340, .0365, .0380, .0378, .0355, .0332, .0308, .0296, .0288, .0276, .0264, .0258, .0270, .0270, .0252, .0226, .0206, .0202))
    up, back_ = math.sin(a), math.cos(a); r += .0022 * g_(x, .122, .022) * max(0, up); z0 = _c(x, (.055, .085, .11, .15), (1.191, 1.199, 1.201, 1.195)); return A(s * x, _c(x, (.09, .19, .30, .40, .47), (.021, .0275, .0250, .0200, .0185)) + (r + off) * back_, z0 + (r + off) * up)
HOLES = np.linspace(0, math.tau, 20 if LOW else 28, False); XS = np.r_[.055, .068, .080, .090, .100, .110, .120, .130, .140, .152, .165, .180, .200, .222, .244, .264, .282, .297, .310, .323, .338, .360, .385, .410, .435, .455, .470, .478]
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    surface([[around_arm(s, x, a, -.009 * step(.205, .225, x) * step(.475, .460, x)) for a in HOLES] for x in XS], "skin", w, lambda i, j: .60 + .12 * math.sin(j * math.tau) - .14 * max(0, -math.sin(j * math.tau)), "SKIN")
    # the sleeve: a puff gathered at the ruffle and again above the elbow, a wide bell below it, open at its lip with a pale lining inside
    US_ = np.linspace(0, 1, 40 if LOW else 64, False); XR = np.interp(np.linspace(0, 1, 20 if LOW else 34), np.linspace(0, 1, len(SX)), SX)
    def tie_puff(p, k=k, w=w):
        q = small_arm(Vector(p)); low = step(-.030, -.085, q.z - ARMZ) * step(.300, .345, abs(q.x)) * .85; got = {b: x * (1 - low) for b, x in w(p).items()}; n = f"Hang_puff{k}_{1 if q.z < ARMZ - .085 else 0}"; got[n] = got.get(n, 0) + low; return best4(got)
    tie_puff.region = "arm"
    def inner(s, u, x, f): a = math.tau * u; up, fore = math.cos(a), math.sin(a); r = _su(x) if up > 0 else _sl(x); d = _sd(x); return A(s * x, ARMY(x) - fore * d * f, ARMZ + up * r * f)
    rows = [[sleeve(s, u, x) for u in US_] for x in XR] + [[inner(s, u, SX[-1] - .004, .90) for u in US_], [inner(s, u, SX[-1] - .016, .72) for u in US_], [inner(s, u, SX[-1] - .040, .50) for u in US_], [inner(s, u, SX[-1] - .062, .36) for u in US_]]
    bands(rows, ["white"] * (len(XR) - 1) + ["white", "lining", "lining", "lining"], tie_puff)
# ---------------------------------------------------------------- hair
def one_light(first, way):
    """Which way the hair made since first faces the light: "head": what is combed over the head takes the normals of the head, so one band of light runs round it; "side": braids and long hair never face up far enough for it and have only their painted light."""
    for i in range(first, len(V)): SMOOTHED[i] = way
clean = lambda u: min(1, .80 + 1.2 * u) * (1 - max(0, (u - .50) / .50) ** 1.45)
combed = lambda u: min(1, .90 + .8 * u) * (1 - .35 * step(.65, 1, u))
CROWNW = fixed({"Crown": 1})          # what stands out on her head has a bone of its own that never moves: Tumble in Daze.cs lays her down on the points of head and trunk, and not on tiara and leaves
@whole
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=clean, n=None, streak=.36, dark=0, shine=.34, lie="head", tips=.75, drawn=True, calm=0):
    """A strand in places of the fight body: flat towards the head, pointed at the end. One bright band across it, one edge in the shade, so that neighbours can be told apart."""
    n = n or (12 if LOW else 17); q = flow(points, n); rings = []; before = None; mid = U(CROWN if centre is None or centre == "axis" else centre)
    for i in range(n):
        u = i / (n - 1); p = U(q[i]); d = U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); out = before if before is not None else U((p.x, p.y - .02, 0)) if centre == "axis" else p - mid; out = (out - d * out.dot(d)).normalized(); a = d.cross(out); before = out if centre == "axis" else None; r = max(.0006, wide * shape(u))
        ring_ = [p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, 8, False)]; rings.append([H(*e) for e in ring_])
    first = len(V); loft(rings, colour, weight, "HAIR"); one_light(first, lie)
    if lie != "head" and len(V) > first:          # towards its point a curl is thinner than the outline of the game, which turned it into a thick dark claw: there the normals look back to its root, so that the outline stays inside the curl
        for i, r in enumerate(rings):
            k = step(.60, .90, i / (n - 1)); m_ = sum((Vector(p) for p in r), Vector((0, 0, 0))) / len(r); d = (Vector(rings[min(i + 1, n - 1)][0]) - Vector(rings[max(i - 1, 0)][0])).normalized()
            if k > .02: SMOOTHED.update({first + i * 8 + j: ((Vector(p) - m_).normalized() * (1 - k) - d * 1.2 * k).normalized() for j, p in enumerate(r) if math.sin(j * math.tau / 8) < .5})          # what looks away from her keeps its light: only its back and its sides draw the outline
        SMOOTHED[first + 8 * n + 1] = -d
    for i in range(len(V) - first): LENGTH[first + i] = tips * step(.55, 1, min(i // 8, n - 1) / (n - 1))
    if drawn and colour != "deep" and len(V) > first: SPOT.update({first + i * 8 + j: on_strand(math.cos(math.tau * j / 8), i / (n - 1), colour == "mid") for i in range(n) for j in range(8)} | {first + 8 * n: on_strand(0, 0, colour == "mid"), first + 8 * n + 1: on_strand(0, 1, colour == "mid")})
    if calm and len(V) > first:          # locks that lie side by side: the outline between them stays narrow, the picture draws their edges
        for i, r in enumerate(rings):
            m_ = sum((Vector(p) for p in r), Vector((0, 0, 0))) / len(r); o = Vector(m_) - Vector(H(0, .010, 1.30)); o.z = 0; o = o.normalized()
            for j, p in enumerate(r): SMOOTHED[first + i * 8 + j] = (o * calm + (Vector(p) - m_).normalized() * (1 - calm)).normalized()
    shade(first, n, 8, lambda u, g: max(0, .56 - dark + shine * math.exp(-((u - streak) / .09) ** 2) * (math.sin(g) > .3) - .42 * max(0, math.cos(g)) ** 1.5 - .10 * u))
# the crown: a closed cap in the shape of the head; the hair line runs high over the forehead, down before the ear and behind it to the nape
AZ = np.linspace(-180, 180, 60 if LOW else 100, False); k0 = len(V)
def rows_of(az): lo = low_edge(az); a = max(lo + 6, 5); return np.r_[np.linspace(lo, a, 4 if LOW else 6)[:-1], np.linspace(a, a + 30, 10 if LOW else 15), np.linspace(a + 30, 88, 6 if LOW else 8)[1:]]
E_ = [rows_of(az) for az in AZ]; rows_ = [[crown(az, E_[j][i], 0) for j, az in enumerate(AZ)] for i in range(len(E_[0]))]; flat_ = [[tuple(CROWN + (np.array(p) - CROWN) * .86) for p in rows_[0]]] + rows_
surface([[H(*p) for p in r] for r in flat_], "hair", HEADW, lambda i, j: .5, "HAIR"); one_light(k0, "head")
for i in range(len(flat_)):
    for j, az in enumerate(AZ): SPOT[k0 + i * len(AZ) + j] = on_crown_(az, E_[j][max(0, i - 1)])
def on_mane(u, z, out=0):
    """Weights at a place of the long hair: the head at the top, further down the two nearest of nine chains and their two nearest pieces."""
    c = min(MANES - 1, max(0, (u - MU[0]) / (MU[1] - MU[0]))); i = min(MANES - 2, int(c)); x = c - i; t = float(np.interp(-z, [-q for q in MPZ], range(len(MPZ)))) - .5; j = max(0, min(len(MPZ) - 2, math.floor(t))); y = min(1, max(0, t - j)); n = min(j + 1, len(MPZ) - 2); h = step(1.345, 1.385, z); got = {"J_Bip_C_Head": h}
    for a, p in ((i, 1 - x), (i + 1, x)):
        for b, q in ((j, 1 - y), (n, y)): m = f"Hair_mane{a}_{b}"; got[m] = got.get(m, 0) + p * q * (1 - h)
    return best4(got)
def long_tie(us, zs, sides, n):
    """One weight for every ring of a long strand, so that it keeps its thickness."""
    w = [on_mane(u, z) for u, z in zip(us, zs)]; it = iter([q for q in w for _ in range(sides)] + [w[0], w[-1]]); f = lambda p: next(it); f.region = None; return f
def wall():
    """The hair behind as one smooth sheet from under the crown to her waist; below, its ends are uneven, and the locks lie over it."""
    us = np.linspace(-1, 1, 53 if LOW else 85); zs = [1.425, 1.405, 1.385, 1.360, 1.330, 1.290, 1.240, 1.185, 1.125, 1.065, 1.005, .945, .885, .825, .765, .705, .655]; low = lambda u: .652 + .014 * math.cos(13 * u) + .030 * step(.55, .95, abs(u)); R, N = len(zs), len(us)
    dive = lambda z: -.012 * step(1.33, 1.24, z) - .006 * step(1.395, 1.425, z); at = lambda u, i, off: (lambda z: mane(u, z, off + dive(z) + .0016 * math.cos(math.tau * 7.5 * u) * step(1.38, 1.0, z)))(max(zs[i], low(u) + .0025 * (R - 1 - i)) if i < R - 1 else low(u)); out = [at(u, i, 0) for i in range(R) for u in us]; ins = [at(u, i, -.009) for i in range(R) for u in us]; o = R * N; f = []; c = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]; c += ["hair", "mid"]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; c += ["mid"] * len(rim)
    ties_ = [on_mane(u, zs[i]) for i in range(R) for u in us]; it = iter(ties_ + ties_); w = lambda p: next(it); w.region = None; k, first = len(C), len(V); add([H(*p) for p in out + ins], f, "mid", w, "HAIR"); C[k:] = c; one_light(first, "side"); us_ = [u for i in range(R) for u in us]
    for i, p in enumerate(out + ins): TONE[first + i] = .50 + .16 * math.cos(37 * us_[i % o]) - .20 * step(1.30, 1.38, p[2]); SPOT.update({first + i: on_wall(us_[i], p[2])} if i < o else {})
wall()
def curl_shape(u): return min(1, .10 + 2.0 * u) ** .8 * (1 - max(0, (u - .60) / .40) ** 1.2)
for i_, (u0, u1, low_, wide, turn_, colour, ph) in enumerate(BACK):
    pts = back_way(u0, u1, low_, turn_, ph); n = 22 if LOW else 34; q = flow(pts, n); us = [u0 + (u1 - u0) * i / (n - 1) for i in range(n)]; pts = [(x, y - (.007 if colour == "mid" else 0), z) for x, y, z in pts]
    lock(pts, wide, colour, .36, long_tie(us, [p[2] for p in q], 8, n), centre="axis", shape=curl_shape, n=n, tips=1, lie="side", calm=.62)
# the locks before her shoulders, each on its own bones
for name, _, points, wide, colour, flat_ in LOOSE:
    pts = [H(*q) for q in CHAINS_[name]]; tie = there(follow(name, pts), None)
    lock(points, wide, colour, flat_, tie, n=24 if LOW else 36, streak=.36, shine=.30, lie="side", centre="axis", shape=lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .58) / .42) ** 1.35), tips=1)
# her ears, half under the hair of the temples
for s in (1, -1):
    C_ = U((s * .0735, .0030, 1.3600)); fw_ = U((s * .30, -1, 0)).normalized(); o_ = U((s * 1, .30, 0)).normalized(); up_ = U((0, .22, 1)).normalized()
    shell = lambda a, k, d: H(*(C_ + fw_ * math.cos(a) * k * (.0115 + .0030 * math.sin(a)) + up_ * math.sin(a) * k * .0200 + o_ * d))
    WHOLE = True; surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.010), (.92, -.004), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .10, "SKIN"); WHOLE = False
# ---------------------------------------------------------------- the horns: black, curved out and up from the head and back in to a point
for s in (1, -1):
    q = flow([(s * x, y, z) for x, y, z in HORN], 16); tube([H(*p) for p in q], lambda t: HORNR(t) / BIG, "horn", CROWNW, sides=10)
LIGHTS[LOW] = (len(V), dict(SMOOTHED))
