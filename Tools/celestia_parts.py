"""celestia_parts.py: body, dress, gold, sandals, hair and staff of Celestia after the owner's four-view sheet of 1 January 2027 (work/celestia-owner-2027-01-01). Run by make_celestia.py, twice: LOW = False for the grown body, LOW = True for the one of the fight. The common makers come from solenne_parts.py.
Places are those of the fight body, measured on the sheet; the shapes of trunk, skirt, cape, streamers, sleeves and hair stand in celestia_shape.py."""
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
def dress_end(z): a1 = angle_y(side_y(z), z); return a1 if z < 1.150 else min(a1, angle(top_edge(min(z, 1.2159)), z)) if z < 1.216 else 0
def skin_at(z, a): return around(z, a, -.0060 * step(.010, .05, dress_end(z) - abs(turned(a))) * step(1.222, 1.212, z))
surface([[skin_at(z, a) for a in ANGLES] for z in ZV], "skin", trunk, lambda i, j: (lambda z, a: .55 - .30 * step(1.244, 1.256, z) - step(.3, 0, math.cos(a)) * (.26 * g_(abs(a), math.pi, .10) * step(1.22, 1.17, z) + .12 * g_(abs(a), 2.35, .22) * g_(z, 1.165, .03)))(float(np.interp(i, np.linspace(0, 1, len(ZV)), ZV)), turned(j * math.tau)), "SKIN")
hips_ = there(pelvis, "trunk"); ZH = np.r_[np.arange(.965, .765, -.014 if LOW else -.009), .780, .772]
surface([[around(z, a, -.004 * step(.960, .935, z)) for a in ANGLES] for z in ZH], "white", hips_, lambda i, j: .46)          # white too: when she sits down in the air her belly came through the shorts for a moment
# plain closed white shorts under the skirt, just so short that they never show while she stands
def brief_low(a): d = math.degrees(turned(a)) % 360; d = d if d >= 38 else d + 360; return max(.752, min(.812, _hem(d) + .006)) if d < 60 or d > 380 else .752
LOW_A = [max(brief_low(a + k) for k in (-.05, 0, .05)) for a in ANGLES]
def gusset(k, down):
    """The closed lower side of the shorts between her legs, a little round."""
    q = [Vector(around(LOW_A[j], a, .0028)) for j, a in enumerate(ANGLES)]; m = sum(q, Vector()) / len(q); low = min(p.z for p in q); return [Vector((m.x + (p.x - m.x) * k, m.y + (p.y - m.y) * k, p.z + (low - down - p.z) * (1 - k) ** .5)) for p in q]
surface([[around(.955 + (LOW_A[j] - .955) * t, a, o) for j, a in enumerate(ANGLES)] for t, o in ((0, -.003), (0, .0022), (.17, .0026), (.34, .0030), (.5, .0032), (.67, .0032), (.84, .0032), (1, .0028))] + [gusset(k, d) for k, d in ((.90, .004), (.70, .010), (.40, .014), (.05, .016))], "white", hips_, lambda i, j: .46)

# ---------------------------------------------------------------- the top: one closed cloth from side to side; its neckline is painted
TS = np.linspace(-1, 1, 39 if LOW else 65); zs = np.interp(np.linspace(1, 0, 19 if LOW else 32), np.linspace(0, 1, len(TOPZ)), TOPZ)
it_ = iter([best4(trunk(bodice(t, z, flat=True))) for z in zs for t in TS] * 2); same = lambda p: next(it_); same.region = "trunk"; first = len(V)          # the weights of the skin below, so that the edge never leaves it
surface([[bodice(t, z) for t in TS] for z in zs], "white", same, lambda i, j: .7, thick=.0042)
spots(first, [on_top(t, z) for z in zs for t in TS])
# ---------------------------------------------------------------- the corset and the collar
CA = np.linspace(-math.pi, math.pi, 60 if LOW else 96, False); CT = ((0, -.008), (0, 0), (.06, .0014), (.25, .0012), (.45, .0008), (.65, .0008), (.84, .0012), (.94, .0014), (1, 0), (1, -.008)); first = len(V)
surface([[T(*corset_xyz(a, t, o)) for a in CA] for t, o in CT], "gold", trunk, lambda i, j: .5); spots(first, [on_corset(a, t) for t, _ in CT for a in CA] + [on_corset(0, .5)] * 2)
for t in (.02, .98): line([T(*corset_xyz(a, t, .0014)) for a in CA], .0019, "gold", trunk, closed=True)
AN = np.linspace(-math.pi, math.pi, 28 if LOW else 44, False); NT = ((0, -.005), (0, 0), (.12, .0014), (.5, .0018), (.88, .0014), (1, 0), (1, -.005)); first = len(V)
surface([[T(*collar_xyz(a, t, o)) for a in AN] for t, o in NT], "gold", trunk, lambda i, j: .5); spots(first, [on_collar(a, t) for t, _ in NT for a in AN] + [on_collar(0, .5)] * 2)
for t in (.03, .97): line([T(*collar_xyz(a, t, .0008)) for a in AN], .0015, "gold", trunk, closed=True)
# ---------------------------------------------------------------- necklace: strings of gold beads, a large stone in the middle, one on each shoulder where the cape is held
FINE = "GOLD_CLOTH"
on_front = lambda x, y, off=0: front(x, y, off); FW = (0, -.86, .50); k0 = len(V); beads = lambda n: (lambda t: .46 + .46 * math.cos(math.tau * n * t))
for s in (1, -1):
    way = np.array(smooth([(s * .0575, 1.2590), (s * .0545, 1.2450), (s * .0455, 1.2315), (s * .0345, 1.2225), (s * .0215, 1.2175)], 8)); far_ = np.r_[0, np.cumsum(np.linalg.norm(np.diff(way, axis=0), axis=1))]
    for i in range(11):          # flowers and beads in turn, growing towards the stone
        x, z = (float(np.interp(far_[-1] * i / 10, far_, way[:, q])) for q in (0, 1)); r = (.0062 + .00025 * i) if i % 2 == 0 else .0036; disc(front(x, z, .0050), FW, r, r, trunk, "rosette" if i % 2 == 0 else None, .0044, n=10, edge=(lambda a: 1 + .12 * math.cos(6 * a)) if i % 2 == 0 else (lambda a: 1), tone=lambda a, k: .9 - .5 * (k > .95) - .25 * math.cos(a) * 0)
    ribbon(on_front, smooth([(s * .0480, 1.2290), (s * .0620, 1.2190), (s * .0850, 1.2020), (s * .1000, 1.1900)], 4), .0019, "gold", trunk, up=.0050, thick=.0070, light=beads(6))
sunk(k0)
# the large stone in a flower of gold with a ring of beads, and under it a pointed drop of filigree
c_ = front(0, 1.2165, .0040); disc(c_, FW, .0245, .0235, trunk, "rosette", .0050, n=32, edge=lambda a: 1 + .13 * abs(math.cos(4 * a)) - .05)
for i in range(16): a = math.tau * (i + .5) / 16; q = Vector(front(.0188 * math.sin(a), 1.2165 + .0182 * math.cos(a), .0090)); gem(q, FW, .0030, .0030, trunk, "gold", .0030, n=8)
gem(front(0, 1.2165, .0098), FW, .0138, .0138, trunk, deep=.0065)
FD = (0, -.97, .22); disc(front(0, 1.1925, .0042), FD, .0125, .0105, trunk, "rosette", .0042, n=24, edge=lambda a: 1 + .16 * math.cos(5 * a + math.pi)); disc(front(0, 1.1800, .0042), FD, .0072, .0085, trunk, None, .0040, n=16, edge=lambda a: 1 + .16 * math.cos(4 * a), tone=lambda a, k: .80 - .55 * (k > .95) - .5 * (k < .3))
for x, z, r in ((-.0098, 1.1880, .0030), (.0098, 1.1880, .0030), (-.0055, 1.1800, .0024), (.0055, 1.1800, .0024)): gem(front(x, z, .0064), FD, r, r, trunk, "gold", .0026, n=8)
gem(front(0, 1.1690, .0042), FD, .0034, .0090, trunk, "gold", .0032, up=(0, 0, -1), drop=.4)
for s in (1, -1): w_ = fixed({"J_Bip_C_UpperChest": 1}); c = UC(s * .1120, -.0235, 1.1835); o = (s * .35, -.90, .15); disc(c, o, .0125, .0125, w_, "rosette", .0040, far=.008); gem(c + U(o).normalized() * .0040, o, .0086, .0086, w_, deep=.0055)

FINE = None
# ---------------------------------------------------------------- legs and feet
FINE = "GOLD_CLOTH"
DY = lambda z: -.0105 * step(.74, .56, z) * (1 - .25 * step(.12, .03, z))          # her legs stand a little further forwards than Solenne's (left view)
LEG = [(.066, .0550, .0275, -.012, .0620), (.085, .0550, .0265, -.012, .0595), (.100, .0550, .0245, -.0085, .0550), (.115, .0553, .0240, -.0045, .0530), (.130, .0555, .0248, -.0010, .0525), (.150, .0570, .0232, .0, .0525), (.170, .0585, .0226, .0002, .0530), (.200, .0610, .0240, .0004, .0570), (.230, .0630, .0275, -.0005, .0625), (.260, .0665, .0315, -.0030, .0675), (.290, .0690, .0360, -.0060, .0720), (.320, .0692, .0400, -.0085, .0755),
       (.350, .0692, .0428, -.0110, .0770), (.380, .0697, .0435, -.0145, .0755), (.405, .0705, .0425, -.0190, .0700), (.425, .0705, .0418, -.0235, .0630), (.445, .0690, .0412, -.0300, .0560), (.465, .0655, .0408, -.0375, .0500), (.485, .0635, .0408, -.0410, .0465), (.505, .0632, .0415, -.0422, .0455), (.530, .0650, .0440, -.0450, .0470), (.560, .0685, .0480, -.0500, .0500), (.600, .0735, .0530, -.0590, .0550), (.640, .0765, .0555, -.0680, .0600), (.680, .0770, .0578, -.0745, .0650), (.720, .0765, .0592, -.0790, .0700), (.760, .0740, .0605, -.0815, .0760), (.790, .0700, .0600, -.0825, .0800)]
def limb(s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    x, r, f, b = (_c(z, [q[0] for q in LEG], [q[k] for q in LEG]) for k in (1, 2, 3, 4)); n, c = math.sin(a), math.cos(a); e = .94; return L(s * (x + math.copysign(abs(n) ** e, n) * (r + off)), (f + b) / 2 - math.copysign(abs(c) ** e, c) * ((b - f) / 2 + off) + DY(z), z)
N_ = 22 if LOW else 32; AL = np.linspace(-math.pi, math.pi, N_, False)
# the foot: distance along it, half width, sole, top. The heel stands on a low block.
FOOT = [(.0580, .0150, .0375, .066), (.0540, .0225, .0335, .084), (.0440, .0262, .0315, .097), (.0300, .0272, .0305, .102), (.0140, .0270, .0290, .105), (-.0020, .0266, .0265, .1050), (-.0150, .0268, .0240, .0955), (-.0280, .0288, .0205, .0825), (-.0420, .0316, .0180, .0690), (-.0560, .0340, .0145, .0575), (-.0700, .0345, .0110, .0470), (-.0790, .0330, .0098, .0365), (-.0860, .0300, .0098, .0240)]
YF = [-q[0] for q in FOOT]; AF = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
def foot(s, d, a, off=0):
    r, z0, z1 = (float(np.interp(-d, YF, [q[k] for q in FOOT])) for k in (1, 2, 3)); c, h = (z0 + z1) / 2, (z1 - z0) / 2; m_ = lambda v: math.copysign(abs(v) ** .84, v)
    return L(s * (.0550 + .0005 * step(0, -.07, d) + m_(math.sin(a)) * (r + off)), d, c + m_(math.cos(a)) * (h + off))          # a = 0 is the top, positive to the outside
TOES = ((-.0210, -.0800, -.1150, .0118), (-.0023, -.0800, -.1125, .0080), (.0110, -.0790, -.1085, .0074), (.0219, -.0760, -.1030, .0067), (.0305, -.0710, -.0965, .0058))          # middle aside of the foot, root, tip, radius
def sole_edge(s, d): r = float(np.interp(-d, YF[:-2] + [.079, .088, .097, .110, .118], [q[1] for q in FOOT[:-2]] + [.0340, .0335, .0325, .0262, .0120])); return max(r, .024 if d < .048 else 0) + .0034
def front_map():
    """Where the front view sees leg and foot: for places (aside of the middle of the foot, height) either (1, height, angle) on the leg or (0, along the foot, angle)."""
    global L
    L_, L = L, lambda x, y, z: Vector((x, y, z)); xs, zs = np.linspace(-.032, .032, 65), np.linspace(.034, .252, 219); got = np.zeros((len(zs), len(xs), 3)); best = np.full((len(zs), len(xs)), 9.)
    for j, x in enumerate(xs):
        rows = []
        for d in np.linspace(.002, -.0855, 90): r = float(np.interp(-d, YF, [q[1] for q in FOOT])); a = math.copysign(math.asin(min(.985, (abs(x) / r)) ** (1 / .84)), x); rows.append((foot(1, d, a).z, d, a))
        rows.sort(); rz = [q[0] for q in rows]
        for i, z in enumerate(zs):
            if z < .118:
                d, a = (float(np.interp(z, rz, [q[k] for q in rows])) for k in (1, 2)); y = foot(1, d, a).y
                if y < best[i, j]: best[i, j] = y; got[i, j] = (0, d, a)
            if z > .096:
                mid = _c(z, [q[0] for q in LEG], [q[1] for q in LEG]) - .055; r = _c(z, [q[0] for q in LEG], [q[2] for q in LEG]); a = math.copysign(math.asin(min(.985, abs(x - mid) / r) ** (1 / .94)), x - mid); y = limb(1, z, a).y
                if y < best[i, j]: best[i, j] = y; got[i, j] = (1, z, a)
    L = L_; return xs, zs, got
_fm = front_map(); _fy = Vector(L(.055, -.040, .06)).y
def on_instep(s, x, z, off=0):
    xs, zs, got = _fm; u, v = np.clip((x - xs[0]) / (xs[1] - xs[0]), 0, len(xs) - 1.001), np.clip((z - zs[0]) / (zs[1] - zs[0]), 0, len(zs) - 1.001); i, j = int(v), int(u); p = Vector((0, 0, 0))
    for a, wa in ((i, 1 - v + i), (i + 1, v - i)):
        for b, wb in ((j, 1 - u + j), (j + 1, u - j)): kind, e, g = got[a, b]; p = p + Vector(limb(s, e, g, off) if kind else foot(s, e, g, off)) * (wa * wb)
    return p
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg"); ZL = np.r_[np.linspace(.785, .54, 11 if LOW else 17), np.linspace(.522, .39, 9 if LOW else 14), np.linspace(.365, .070, 13 if LOW else 22)]
    surface([[limb(s, z, a, -.012 * step(.750, .785, z) - .007 * step(.104, .090, z) * step(.9, 1.6, abs(a))) for a in AL] for z in ZL], "skin", w, lambda i, j: (lambda z, a: .58 - .22 * g_(z, .447, .014) * g_(a, 0, .60) + .05 * g_(z, .475, .016) * g_(a, 0, .5) - .12 * g_(z, .470, .035) * g_(abs(a), .95, .20) - .17 * step(-.2, -.8, math.cos(a)) - .11 * step(.45, .95, -math.sin(a)) - .10 * step(.70, .76, z))(float(np.interp(i, np.linspace(0, 1, len(ZL)), ZL)), turned(j * math.tau - math.pi)), "SKIN")
    # the legs of the shorts: white cloth on the upper thighs, so that under a lifted skirt nothing but white is seen; its edge stays just under the hem of the sheet
    edge_s = (lambda a: float(np.interp(a, (-math.pi, -1.9, -1.45, -.95, -.50, -.10, .95, 1.25, 1.55, 1.9, math.pi), (.708, .708, .716, .738, .760, .788, .788, .770, .742, .715, .708)))) if s > 0 else (lambda a: .700)
    surface([[limb(s, .792 + (edge_s(a) - .792) * t, a, -.006 + (o + .006) * step(.006, .024, .792 - edge_s(a))) for a in AL] for t, o in ((0, -.004), (.04, .0030), (.3, .0036), (.6, .0038), (.94, .0034), (1, .0024), (1, -.004))], "white", w, lambda i, j: .52 - .22 * (i > .8))
    fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.040, -.085, p[1])), "leg")
    DS = [q[0] for q in FOOT] if LOW else list(np.interp(np.linspace(0, 1, 22), np.linspace(0, 1, len(FOOT)), [q[0] for q in FOOT]))
    surface([[foot(s, d, a, -.006 * step(.004, .018, d) * step(.5, 1.2, abs(a))) for a in AF] for d in DS], "skin", fw, lambda i, j: .58 - .15 * max(0, -math.cos(turned(j * math.tau - math.pi))) - .17 * step(.24, .04, i), "SKIN")
    for x, d0, d1, r in TOES:
        n, m_ = (8, 6) if LOW else (10, 8); q = []
        for t in np.linspace(0, 1, m_): e = math.sqrt(max(.03, 1 - max(0, (t - .55) / .45) ** 2)); d = d0 + .012 + (d1 - d0 - .012) * t; h = .0095 + r * .95 + .0090 * (1 - t) ** 1.5; q.append([L(s * (.0550 + x + math.cos(b) * r * e), d, h + math.sin(b) * r * .98 * e) for b in np.linspace(0, math.tau, n, False)])
        WHOLE = True; first = len(V); surface(q, "skin", fw, lambda i, j: .64 - .60 * abs(math.cos(math.tau * j)) ** 3 - .22 * max(0, -math.sin(math.tau * j)) + .14 * g_(i, .85, .12) * max(0, math.sin(math.tau * j)), "SKIN"); WHOLE = False; sunk(first, (0, -.50, .86))          # no thick outline between the toes, only their painted edges
    # ---- the sandal: a sole of one piece, thin in front, with a low block under the heel
    def sole(ds, z0, z1, k0=.84):
        way = [(e * sole_edge(s, d), d) for e, q in ((1, ds), (-1, ds[::-1])) for d in q]; surface([[L(s * (.0550 + x * k_), d + (.002 * (1 - t) if d < -.10 else 0), z0(d) + (z1(d) - z0(d)) * t) for x, d in way] for t, k_ in ((0, .02), (0, k0), (.18, k0 + (1 - k0) * .72), (.45, 1), (.86, 1), (1, .97))], "sole", fw, lambda i, j: .26 + .50 * step(.2, .7, i) + .16 * math.cos(math.tau * 2 * j))
    top_ = lambda d: float(np.interp(-d, (-.058, -.03, .0, .02, .045, .070, .118), (.0345, .0315, .0275, .0235, .0165, .0122, .0098)))
    sole([-.120, -.116, -.108, -.096, -.082, -.066, -.050, -.034, -.018, -.004, .010, .024, .038, .050, .0565], lambda d: float(np.interp(-d, (-.058, .0, .02, .045, .092, .120), (.0262, .0200, .0145, .0065, .0034, .0058))), top_)
    sole([.0100, .0130, .022, .032, .043, .051, .0565], lambda d: .0034, lambda d: .0290, .93)
    # ---- straps read from the front view: bands at three heights, between them curves that meet in the middle, a stone wherever they part
    on = lambda a, z, off=0, s=s: limb(s, z, a, off); face_ = lambda a: metal(a * 1.05); ankle = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"J_Bip_{k}_Foot": t})(step(.150, .100, p[2])), "leg")
    def strap(pts, wide, tie, over=0, tone=None, colour="gold"):
        """pts: (angle, height) on the leg."""
        q = np.array(smooth(pts, 3), float); g = []; n = len(q)
        for i in range(n):
            d = q[min(i + 1, n - 1)] - q[max(i - 1, 0)]; d = d * (.030, 1); d /= np.linalg.norm(d); a, z = q[i]; g.append([on(a - d[1] * wide * h / .030, z + d[0] * wide * h, .0028 + over) for h in (-1, 0, 1)])
        first = len(V); surface(g, colour, tie, tone or (lambda i, j: .56 + .30 * g_(i, .5, .16) - .14 * abs(2 * j - 1)), thick=.0036); sunk_on(first, [(Vector(r[1]), tuple((Vector(on(a, z, .02)) - Vector(on(a, z))).normalized())) for r, (a, z) in zip(g, q)])
    def round_(z0, z1, a0, tie):                          # a band from one side round behind to the other
        q = [(a, (z0 + z1) / 2) for a in np.linspace(a0, math.tau - a0, 17)]; strap(q, (z1 - z0) / 2, tie, .0004, lambda i, j: metal((a0 + (math.tau - 2 * a0) * i) * 1.05) - .12 * abs(2 * j - 1))
    hoop(on, .2330, .2480, .0032, shin, N_, light=face_); round_(.1785, .1890, 1.15, shin); round_(.1250, .1370, .42, ankle)
    def fx(x, z, off=0, s=s, e=.0015):
        p = on_instep(s, x, z)
        return p + fo(x, z, s, e) * off
    def fo(x, z, s=s, e=.0015): n_ = (on_instep(s, x + e, z) - on_instep(s, x - e, z)).cross(on_instep(s, x, z + e) - on_instep(s, x, z - e)).normalized(); return n_ if n_.y < 0 else -n_
    both_ = lambda p: (ankle if p[1] > _fy else fw)(p); both_.region = "leg"
    def over_(pts, wide, up_=0):
        """A strap as the front view shows it. pts: (aside of the middle of the foot, height)."""
        q = smooth(pts, 4); first = len(V); ribbon(fx, q, wide, "gold", both_, up=.0026 + up_, thick=.0036, light=lambda t: .60 + .30 * g_(t, .5, .2)); near = [(Vector(fx(*c)), tuple(fo(*c))) for c in q]; sunk_on(first, near)
    for q in (1, -1):
        over_([(q * .0272, .2335), (q * .0190, .2270), (q * .0090, .2160), (q * .0034, .2060), (q * .0078, .1965), (q * .0165, .1885), (q * .0252, .1845)], .0031)
        over_([(q * .0252, .1830), (q * .0165, .1765), (q * .0080, .1660), (q * .0032, .1560), (q * .0052, .1490), (q * .0066, .1430)], .0029, .0004)
        over_([(q * .0245, .1260), (q * .0165, .1205), (q * .0080, .1130), (q * .0034, .1065), (q * .0080, .0985), (q * .0165, .0885), (q * .0255, .0800), (q * .0300, .0740)], .0029)
        path = [foot(s, -.0330, q * 1.02, .0032), foot(s, -.0300, q * 1.25, .0030), foot(s, -.0210, q * 1.60, .0028), foot(s, -.0110, q * 1.95, .0026)]          # from there round the side to the sole
        for pts, wd, up_ in ((path, .0036, 0),):
            P_ = [U(p) for p in flow(pts, 11)]; mid = L(s * .055, -.010, .050); g = []
            for i, p in enumerate(P_): t_ = (P_[min(i + 1, 10)] - P_[max(i - 1, 0)]).normalized(); o = p - mid; o.x *= 1.6; o = (o - t_ * o.dot(t_)).normalized(); a = t_.cross(o); g.append([p - a * wd + o * up_, p + o * (.0008 + up_), p + a * wd + o * up_])
            first = len(V); surface(g, "gold", fw, lambda i, j: .56 + .24 * g_(i, .4, .2) - .14 * abs(2 * j - 1), thick=.0034); sunk_on(first, [(Vector(r[1]), tuple((p - mid).normalized())) for r, p in zip(g, P_)])
        over_([(q * .0090, .0585), (q * .0180, .0580), (q * .0270, .0525)], .0024, .0006)
    strap([(math.pi, .2340), (math.pi, .2000), (math.pi, .1600), (math.pi, .1180), (math.pi, .0960)], .0060, ankle, .0014)
    def stone(a, z, rx, rz, tie, colour, rim=1.55): c = Vector(on(a, z, .0040)); o = tuple((Vector(on(a, z, .02)) - Vector(on(a, z))).normalized()); k_ = lambda b: 1 / (abs(math.sin(b)) + abs(math.cos(b))) ** .9; disc(c, o, rx * rim, rz * rim, tie, None, .0040, "gold", n=16, edge=k_, tone=lambda b, k: .70 - .22 * (k > .95) - .2 * math.cos(b)); gem(c + Vector(o) * .0036, o, rx, rz, tie, colour, .0040, n=12)
    stone(0, .2405, .0068, .0140, shin, "pale", 1.62)
    def stone_at(z, rx, rz, tie, rim):
        """A diamond of gold with a small stone on the instep, rz: half its height in the front view."""
        c = Vector(fx(0, z, .0046)); o = fo(0, z); k_ = lambda b: 1 / (abs(math.sin(b)) + abs(math.cos(b))) ** .9; rz_ = rz / max(.55, -o.y); disc(c, tuple(o), rx * rim, rz_ * rim, tie, None, .0036, "gold", n=16, edge=k_, tone=lambda b, k: .74 - .26 * (k > .95) - .2 * math.cos(b)); gem(c + o * .0032, tuple(o), rx, rz_, tie, "pearl", .0032, n=12)
    stone_at(.1315, .0068, .0098, ankle, 1.60); stone_at(.0895, .0042, .0082, both_, 1.62); stone_at(.0560, .0052, .0078, fw, 1.75)
    # the white band over the toes with a gold line at both edges and a gold diamond in the middle; the white cap of the heel
    AT = np.linspace(-2.20, 2.20, 17 if LOW else 25); band = lambda a, h, off=.0032: foot(s, -.0660 + .0110 * abs(a) ** 1.25 + h * (.0085 + .0016 * abs(a)), a, off); surface([[band(a, h) for a in AT] for h in (-1, -.3, .4, 1)], "white", fw, lambda i, j: .74 - .34 * step(.3, 1, abs(2 * j - 1)), thick=.0044)
    for h in (-1, 1): first = len(V); line([band(a, h, .0036) for a in AT], .0016, "gold", fw); sunk_on(first, [(Vector(band(a, h)), tuple((Vector(band(a, h, .02)) - Vector(band(a, h))).normalized())) for a in AT])
    heel_ = there(rigid(f"J_Bip_{k}_Foot"), "leg"); BH = np.linspace(-1, 1, 11 if LOW else 17); top_h = lambda h: .0330 + .0590 * math.cos(h * 1.50) ** .75
    def cap(h, t, off=.0062):
        a = h * 2.05; z = .0310 + (top_h(h) - .0310) * t; wd = float(np.interp(z, (.035, .055, .075, .098), (.0275, .0285, .0262, .0215))) + off; y0 = .0180; deep_ = float(np.interp(z, (.035, .050, .065, .080, .098), (.0410, .0440, .0410, .0345, .0285))) + off; return L(s * (.0550 + math.sin(a) * wd), y0 + math.cos(a) * deep_, z)
    surface([[cap(h, t) for h in BH] for t in (0, .25, .5, .75, 1)], "white", heel_, lambda i, j: .72 - .42 * g_(j, .5, .03) - .26 * step(.35, .0, .5 - abs(j - .5)) - .2 * (1 - i), thick=.0040)
    first = len(V); line([cap(h, 1, .0066) for h in BH], .0021, "gold", heel_); sunk_on(first, [(Vector(cap(h, 1)), (s * math.sin(h * 2.05), math.cos(h * 2.05), .2)) for h in BH])
FINE = None
# the gold lace round her left thigh, painted on her skin
LT = ((0, 0), (.02, .0016), (.25, .0024), (.5, .0026), (.75, .0024), (.98, .0016), (1, 0)); LA = np.linspace(-math.pi, math.pi, N_ + 8, False); first = len(V); surface([[limb(1, .6280 + .0700 * t, a, o) for a in LA] for t, o in LT], "gold", leg(1), lambda i, j: .5, "SKIN"); spots(first, [on_lace(a, t) for t, _ in LT for a in LA] + [on_lace(0, .5)] * 2)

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
_k, _k0 = len(V), len(K); cloth(lambda u, v: G(*skirt(u * OVERLAP, z_(u * OVERLAP, v))), vs_, 120 if LOW else 190, .0046, lambda u, v, p: tie_skirt(u * OVERLAP, v, p), "white", "lining", small_skirt, .0060, "white", tuple(G(0, .01, .60)), light=lambda u, v: .7, uv_out=lambda u, v: on_skirt(u * OVERLAP, v), uv_in=lambda u, v: on_lining(u * OVERLAP, v))
_n = (len(V) - _k) // 2; pale_lining(_k0)
for i in range(_k + _n, len(V)): q = Vector(G(0, .01, .60)) - Vector(V[i]); q.z = 0; SMOOTHED[i] = (q.normalized() * .78 + Vector((0, 0, -.62))).normalized()          # the lining has one calm light, without streaks
# what lies on the skirt follows it: its weights are found from the place
def skirt_uv(p):
    x, y, z = small_skirt(p); w, f, b = _wide(z), _fore(z), _behind(z); d = math.degrees(math.atan2(x / w, -(y - (f + b) / 2) / ((b - f) / 2))) % 360; u = over(d); return u, max(0, (CTOP - z) / (CTOP - hem(u)))
def over(d): d %= 360; return u_of(d + 360 if 38 <= d <= 57 else d)          # where both edges lie on each other: the upper one
def skirt_tie(p): u, v = skirt_uv(p); return tie_skirt(u, v, p)
skirt_tie.region = small_skirt
on_hip = lambda d, z, off=0: G(*skirt(over(d), z, off))
def out_hip(d, z): return (Vector(on_hip(d, z, .02)) - Vector(on_hip(d, z))).normalized()
# the white sash under the corset: it lies in slanting folds over the hips and is tied behind
SA = np.linspace(22, 338, 45 if LOW else 75); low_s = lambda d: float(np.interp(min(d, 360 - d), (22, 40, 62, 90, 115, 140, 160, 180), (.955, .935, .915, .9060, .9150, .9420, .9620, .9660))); ST_ = (0, .12, .3, .5, .7, .88, 1)
def sash(d, t): z = 1.012 + (low_s(d) - 1.012) * t; q = min(d, 360 - d); f = math.cos(math.tau * (1.9 * t + q / 62)); off = .0042 + .0030 * f * step(22, 45, q) * step(.1, .3, t) + .0030 * step(.7, 1, t); k = step(.972, .996, z); return G(*(np.array(skirt(over(d), min(z, .975), off)[:2] + (z,)) * (1 - k) + waist(z, math.radians(d), .0016) * k))
surface([[sash(d, t) for d in SA] for t in ST_], "white", skirt_tie, lambda i, j: (lambda q: .74 - .44 * step(.25, 1, math.cos(math.tau * (1.9 * i + q / 62) + 2.2)) - .12 * i)(min(22 + 316 * j, 338 - 316 * j)), thick=.0042)
# ---------------------------------------------------------------- the belt of gold: strings of blossoms, four round plates, six tassels and a small sun
FINE = "GOLD_CLOTH"
def d_of(x, z, behind=False): ds = np.linspace(90, 270, 361) if behind else np.linspace(-90, 90, 361); return float(ds[np.argmin([abs(skirt(over(d), z)[0] - x) for d in ds])])
WAYF = [(201, 346), (193, 343), (186, 339), (179, 331), (174, 322)]; WAYS = [(162, 350), (157, 357), (150, 363), (143, 367)]
def string(pts, n): ribbon(lambda x, y, off: on_hip(x / .0022, y, off), smooth([(d * .0022, z) for d, z in pts], 4), .0046, "gold", skirt_tie, up=.0095, thick=.0080, light=beads(n))
k0 = len(V)
def bloom(d, z, r, off=.0085): c = on_hip(d, z, off); disc(c, out_hip(d, z), r, r, skirt_tie, "rosette", .0052, n=12 if LOW else 18, edge=lambda a: 1 + .08 * math.cos(6 * a))
for s in (1, -1):
    f_ = [(s * abs(d_of((px - 201) * PX, Zy(y))), Zy(y)) for px, y in WAYF]; f_[0] = (0, Zy(346)); string(f_, 9); a_ = [(s * abs(d_of((px - 201) * PX, Zy(y))), Zy(y)) for px, y in WAYS]; b_ = [(s * d, z) for d, z in ((97, .866), (108, .871), (121, .884), (132, .902), (140, .922))]; string(a_ + b_, 16)
    for d, z in (f_[3], f_[2]): bloom(d, z, .0112)
    bloom(*f_[1], .0060)
    for d, z in (a_[1], a_[3], b_[1], b_[3]): bloom(d, z, .0122)
    for d, z, rx, rz in MEDALS: d_ = s * d; disc(on_hip(d_, z, .0080), out_hip(d_, z), rx / .95, rz / .95, skirt_tie, "medal", .0100, up=(-s * .20 if d < 90 else 0, 0, 1))
    for i in range(3): name = f"Hang_tassel{'L' if s > 0 else 'R'}{i}"; tassel([tuple(G(*p)) for p in HANGS[name][1]], .0165, follow(name, [G(*p) for p in HANGS[name][1]]), "tassel", knob=.22)
bloom(0, Zy(351), .0110)
string([(168, .922), (174, .912), (180, .904), (186, .912), (192, .922)], 7)
tie = follow("Hang_sun", [G(*p) for p in HANGS["Hang_sun"][1]]); c = G(*on_skirt_at(0, Zy(373), .0095)); o = (0, -1, .12); first = len(V); string([(0, Zy(354)), (0, Zy(359)), (0, Zy(365))], 3); first = len(V); spark(c, o, .0240, .0052, "gold", tie, n=8, inner=.46); sunk(first, (0, -.99, .12)); TONE.update({first + i: .95 if i % 2 else .55 for i in range(len(V) - first)}); gem(c + U(o) * .0050, o, .0092, .0092, tie, deep=.0045); first = len(V); WHOLE = True; tube([c + U((0, .001, .038)), c + U((0, .001, .024))], .0022, "gold", tie, sides=5); WHOLE = False; sunk(first)
FINE = None
# ---------------------------------------------------------------- the large bow behind her: knot, two loops that hang, two long ends
for s, k in ((1, "L"), (-1, "R")):
    BT, BV = np.linspace(0, 1, 5 if LOW else 7), np.r_[np.linspace(0, .80, 10 if LOW else 18), .86, .92, .96, 1]; w_ = hang(f"Bow{k}", [.1, .9], BROWS); ws = [{b: x * step(.02, .12, v) for b, x in w_(t, v).items()} | {"J_Bip_C_Hips": 1 - step(.02, .12, v)} for v in BV for t in BT]; first = len(V); surface([[G(*bow_end(s, t, v)) for t in BT] for v in BV], "white", told(ws), lambda i, j: .7, thick=.0036); o = len(BT) * len(BV); spots(first, [on_bow(t, v) for v in BV for t in BT] * 2)
    pts = HANGS[f"Hang_loop{k}"][1]; tie = follow(f"Hang_loop{k}", [G(*p) for p in pts]); q = flow([(s * .006, .078, .990), (s * .022, .098, .982), (s * .040, .113, .958), (s * .054, .119, .930), (s * .0635, .118, .905)], 10 if LOW else 15); n = 16 if LOW else 24; rings = []
    for i, p in enumerate(q):
        t = i / (len(q) - 1); d = U(q[min(i + 1, len(q) - 1)] - q[max(i - 1, 0)]).normalized(); a = d.cross(U((0, 1, 0))).normalized(); b = a.cross(d).normalized(); r, h = .0075 + .0165 * math.sin(math.pi * min(.56, t * .66)) ** .9, .0085 + .0095 * math.sin(math.pi * min(.72, t * .9)); rings.append([G(*(U(p) + a * math.cos(g) * r + b * math.sin(g) * h * (1 + .10 * math.cos(3 * g)))) for g in np.linspace(0, math.tau, n, False)])
    first = len(V); surface(rings, "white", tie, lambda i, j: .8); spots(first, [on_loop(i / (len(q) - 1), math.cos(g)) for i in range(len(q)) for g in np.linspace(0, math.tau, n, False)] + [on_loop(0, 0), on_loop(1, 0)])
    first = len(V); last = rings[-1]; m_ = sum((U(p) for p in last), U()) / n; d = (m_ - sum((U(p) for p in rings[-2]), U()) / n).normalized(); WHOLE = True; loft([[m_ + (U(p) - m_) * r + d * h for p in last] for r, h in ((.96, -.001), (.84, .0010), (.5, .0012))], "lining", tie); WHOLE = False
    for i in range(first, len(V)): TONE[i] = .12
# the knot: a raised band over the middle, tied to the loops and not to her hips, so that she does not come to lie on it
KA = np.linspace(0, math.tau, 16 if LOW else 24, False); knot_ = fixed({"Hang_loopL_0": .5, "Hang_loopR_0": .5}); WHOLE = True; first = len(V); KR = ((-1, .35), (-.86, .80), (-.55, 1.0), (-.15, .93), (.25, .95), (.62, 1.02), (.88, .80), (1, .35))
surface([[G(math.sin(a) * .0158 * k, .1000 - math.cos(a) * .0190 * k, .9860 + .0205 * h) for a in KA] for h, k in KR], "white", knot_, lambda i, j: max(.05, .90 - .62 * max(0, math.cos(math.tau * 5 * j + .6 * math.sin(6 * i))) ** 3 - .30 * abs(2 * i - 1) ** 3)); WHOLE = False

# ---------------------------------------------------------------- the short cape and the two streamers that come out from under it
for s, k in ((1, "L"), (-1, "R")):
    w_ = hang(f"Mantle{k}", np.linspace(0, 1, CAPES), CROWS)
    def tie_cape(u, v, p, w_=w_): own = step(.02, .22, v); return best4({b: x * own for b, x in w_(u, v).items()} | {"J_Bip_C_UpperChest": 1 - own})
    _k0 = len(K); cloth(lambda u, v, s=s: UC(*cape(s, u, v)), np.r_[0, .08, np.linspace(.18, 1, 9 if LOW else 15)], 40 if LOW else 64, .0042, tie_cape, "white", "lining", None, .0030, "white", tuple(UC(s * .06, .03, 1.10)), light=lambda u, v: .7, uv_out=on_cape, under=lambda u, v: .62 - .2 * math.cos(math.tau * 5 * u)); pale_lining(_k0)
    TT, TV = np.linspace(0, 1, 6 if LOW else 9), np.r_[np.linspace(0, .84, 20 if LOW else 34), .88, .92, .95, .975, 1]; w_ = hang(f"Stream{k}", [.04, .5, .96], SROWS); ws = [{b: x * step(.0, .07, v) for b, x in w_(t, v).items()} | {"J_Bip_C_UpperChest": 1 - step(.0, .07, v)} for v in TV for t in TT]; first = len(V)
    surface([[UC(*stream(s, t, v)) for t in TT] for v in TV], "white", told(ws), lambda i, j: .7, "VEIL_CLOTH", thick=.0036); n_ = len(TV) * len(TT); inside = sum(V[first + i][1] for i in range(n_)) < sum(V[first + n_ + i][1] for i in range(n_)); spots(first, [f(t, v) for f in ((on_streamin, on_stream) if inside else (on_stream, on_streamin)) for v in TV for t in TT])
    p = U(stream(s, .5, 1)); tie = fixed({f"Cloth_Stream{k}_1_{SROWS - 1}": 1}); tassel([tuple(UC(*(p + U(q)))) for q in ((0, 0, -.006), (s * .002, .003, -.028), (s * .006, .008, -.070))], .0150, tie, "gold", knob=.34)
p = U(skirt(u_of(240.5), hem(u_of(240.5)))); i = int(round(u_of(240.5) * CHAINS)) % CHAINS; tassel([tuple(G(*(p + U(q)))) for q in ((0, 0, -.004), (-.002, .002, -.030), (-.008, .006, -.072))], .0165, fixed({f"Cloth_Skirt_{i}_{ROWS - 1}": 1}), "gold", knob=.34)          # the gold tassel at the long point of the skirt
# ---------------------------------------------------------------- the epaulettes: a slanting engraved plate, pleated gold hangs from its edge
PLATE = [(.0900, -.0080), (.1150, -.0115), (.1380, -.0080), (.1510, .0110), (.1545, .0350), (.1510, .0590), (.1380, .0780), (.1150, .0830), (.0900, .0780)]
for s, k in ((1, "L"), (-1, "R")):
    zp = lambda x: 1.2610 - .24 * (x - .0900) - 1.6 * max(0, x - .125) ** 2; edge_ = flow([(x, y, 0) for x, y in PLATE], 52 if LOW else 79); n = len(edge_); mid = np.array((.118, .035)); near = lambda u: {f"Cloth_Mantle{k}_{min(CAPES - 1, max(0, round(.10 * (CAPES - 1) + u * .74 * (CAPES - 1))))}_0": 1}; sh_ = f"J_Bip_{k}_Shoulder"; grid = []; ws = []
    for t, out_, down in ((0, .0010, .002), (.06, .0045, .004), (.35, .0110, .017), (.70, .0175, .033), (1, .0230, .0470)):
        row = []
        for i, (x, y, _) in enumerate(edge_):
            u = i / (n - 1); o = np.array((x, y)) - mid; o = o / np.linalg.norm(o) * (1.0, .62); side_ = step(0, .22, min(u, 1 - u)); pl = (-.0018, .0017, .0010)[i % 3] * step(0, .2, t); q = np.array((x, y)) + o * (out_ * (.45 + .55 * side_) + pl); w = {sh_: 1 - .55 * t} | {b: .55 * t * v for b, v in near(u).items()}; ws.append(w); row.append(worn_at((s * q[0], q[1], zp(x) - down - .006 * t * (1 - side_)), w))
        grid.append(row)
    first = len(V); surface(grid, "gold", told(ws), lambda i, j: .5, thick=.0036)
    for r, t in enumerate((.5, .1, .55, .7, .62)):
        for i in range(n): u = i / (n - 1); TONE[first + r * n + i] = max(.02, min(1, t + (-.40, .36, .06)[i % 3] * (r > 1) + .16 * math.sin(7 * u) * (r > 0)))
    w = {sh_: 1}; rows_ = ((1.07, -.0052), (1.08, 0), (1.0, .0042), (.80, .0050), (.5, .0054), (.15, .0056)); loop_ = np.vstack([edge_[::2], [(.0885, .060, 0), (.0880, .035, 0), (.0885, .008, 0)]]); first = len(V); surface([[worn_at((s * (mid[0] + (x - mid[0]) * r), mid[1] + (y - mid[1]) * r, zp(mid[0] + (x - mid[0]) * r) + h), w) for x, y, _ in loop_] for r, h in rows_], "gold", fixed(w), lambda i, j: .5)
    spots(first, [spot_in("plate", min(1, max(0, ((mid[0] + (x - mid[0]) * r) - .084) / .070)), min(1, max(0, .5 + ((y - mid[1]) * r) / .118))) for r, h in rows_ for x, y, _ in loop_] + [spot_in("plate", .5, .5)] * 2); line([worn_at((s * (mid[0] + (x - mid[0]) * 1.09), mid[1] + (y - mid[1]) * 1.09, zp(mid[0] + (x - mid[0]) * 1.09) - .0015), w) for x, y, _ in loop_], .0026, "gold", fixed(w), closed=True)
# ---------------------------------------------------------------- arms: a gold band, a light sleeve over the elbow, a long guard, the hand of the common body
def around_arm(s, x, a, off=0):
    """a: 0 is behind, a quarter turn is up (the outside, once the arm hangs). x: how far from the middle, the arm straight."""
    r = _c(x, (.055, .080, .100, .118, .135, .150, .170, .190, .220, .260, .290, .310, .335, .360, .400, .440, .470, .500), (.0340, .0365, .0380, .0378, .0355, .0332, .0308, .0296, .0288, .0276, .0264, .0258, .0270, .0270, .0252, .0226, .0206, .0202))
    up, back_ = math.sin(a), math.cos(a); r += .0022 * g_(x, .122, .022) * max(0, up); z0 = _c(x, (.055, .085, .11, .15), (1.191, 1.199, 1.201, 1.195)); return A(s * x, _c(x, (.09, .19, .30, .40, .47), (.021, .0275, .0250, .0200, .0185)) + (r + off) * back_, z0 + (r + off) * up)
HOLES = np.linspace(0, math.tau, 20 if LOW else 28, False); XS = np.r_[.055, .068, .080, .090, .100, .110, .120, .130, .140, .152, .165, .180, .200, .222, .244, .264, .282, .297, .310, .323, .338, .360, .385, .410, .435, .455, .470, .478]
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); fore = there(rigid(f"J_Bip_{k}_LowerArm"), "arm"); on_arm_ = lambda a, x, off=0, s=s: around_arm(s, x, a + math.pi / 2, off); M_ = 24 if LOW else 34
    surface([[around_arm(s, x, a, -.009 * step(.205, .225, x) * step(.475, .460, x)) for a in HOLES] for x in XS], "skin", w, lambda i, j: .60 + .12 * math.sin(j * math.tau) - .14 * max(0, -math.sin(j * math.tau)), "SKIN")
    hoop(on_arm_, .1710, .2010, .0034, w, M_, .0017)
    GX = ((.4905, -.004), (.4905, .0100), (.4880, .0098), (.4830, .0074), (.4600, .0066), (.4350, .0070), (.4100, .0084), (.3930, .0104), (.3860, .0126), (.3830, .0128), (.3830, .004)); GA = np.linspace(-math.pi, math.pi, M_, False); first = len(V); surface([[on_arm_(s * a, x, o) for a in GA] for x, o in GX], "gold", fore, lambda i, j: .5); spots(first, [on_guard(a, (.4905 - x) / .1075) for x, _ in GX for a in GA] + [on_guard(0, .5)] * 2)
    for x, o, r in ((.4885, .0100, .0021), (.3845, .0130, .0024)): line([on_arm_(a, x, o) for a in GA], r, "gold", fore, closed=True)
    m_ = 40 if LOW else 64; US_ = np.linspace(0, 1, m_, False); XR = np.interp(np.linspace(0, 1, 18 if LOW else 30), np.linspace(0, 1, 7), (.196, .215, .255, .300, .345, .372, .392)); first = len(V); ws = []
    def tie_puff(p, k=k, w=w):
        q = small_arm(Vector(p)); low = step(-.020, -.065, q.z - ARMZ) * step(.25, .315, abs(q.x)) * step(.385, .350, abs(q.x)) * .75; got = {b: x * (1 - low) for b, x in w(p).items()}; n = f"Hang_puff{k}_{1 if q.z < ARMZ - .062 else 0}"; got[n] = got.get(n, 0) + low; return best4(got)
    tie_puff.region = "arm"; surface([[sleeve(s, u, x) for u in US_] for x in XR], "veil", tie_puff, lambda i, j: .8, "VEIL_CLOTH"); spots(first, [on_sleeve(u, x) for x in XR for u in US_] + [on_sleeve(0, .25)] * 2)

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
def flat_piece(name, grid, turn, thick, point=True, tie=None):
    """A closed flat piece that grows thin towards its end. grid: rows of (place, place in the picture). point: the last row is one corner, so that the dark outline ends in a point as well."""
    grid = [r[::-1] for r in grid] if turn else grid; n, m = len(grid), len(grid[0]); tie = tie or there(follow(name, [H(*q) for q in CHAINS_[name]]), None); ends = n - 1 if point else n; top, under, at = [], [], []
    for i in range(ends):
        for p, a in grid[i]: o = np.array((p[0], p[1] - CROWN[1], .6 * (p[2] - CROWN[2]))); o = o / np.linalg.norm(o) * thick * (1 - .75 * step(.55, 1, i / (n - 1))); top.append(H(*p)); under.append(H(*(np.array(p) - o))); at.append(a)
    N_ = len(top); F_ = []
    quad = lambda a, b, c, d: F_.append((a, b, c, d)); ij = lambda i, j: i * m + j
    for i in range(ends - 1):
        for j in range(m - 1): quad(ij(i, j), ij(i + 1, j), ij(i + 1, j + 1), ij(i, j + 1)); quad(N_ + ij(i, j), N_ + ij(i, j + 1), N_ + ij(i + 1, j + 1), N_ + ij(i + 1, j))
        quad(ij(i, 0), N_ + ij(i, 0), N_ + ij(i + 1, 0), ij(i + 1, 0)); quad(ij(i, m - 1), ij(i + 1, m - 1), N_ + ij(i + 1, m - 1), N_ + ij(i, m - 1))
    for j in range(m - 1): quad(ij(0, j), ij(0, j + 1), N_ + ij(0, j + 1), N_ + ij(0, j))
    corners, e = top + under, ends - 1
    if point:
        corners.append(H(*np.mean([p for p, _ in grid[-1]], axis=0))); t = 2 * N_
        for j in range(m - 1): F_.append((ij(e, j), t, ij(e, j + 1))); F_.append((N_ + ij(e, j), N_ + ij(e, j + 1), t))
        F_.append((ij(e, 0), N_ + ij(e, 0), t)); F_.append((ij(e, m - 1), t, N_ + ij(e, m - 1)))
    else:
        for j in range(m - 1): quad(ij(e, j), N_ + ij(e, j), N_ + ij(e, j + 1), ij(e, j + 1))
    a, b, c = (np.array(tuple(corners[k])) for k in (ij(2, 1), ij(3, 1), ij(2, 2))); o = np.array(tuple(top[ij(2, 1)])) - np.array(tuple(under[ij(2, 1)]))
    if np.cross(b - a, c - a) @ o < 0: F_ = [f[::-1] for f in F_]
    first = len(V); add(corners, F_, "hair", tie, "HAIR"); one_light(first, "head")
    for k, q in enumerate(at + at + ([grid[-1][m // 2][1]] if point else [])): SPOT[first + k] = q; TONE[first + k] = .5
# the two broad locks of each side, from the parting and from under the wreath over the temple backwards, one over the other: their strands are painted
for s, k in ((1, "L"), (-1, "R")):
    n, m_ = (15, 6) if LOW else (26, 9); name = f"Hair_lock_temple{k}"; f_ = follow(name, [H(*q) for q in CHAINS_[name]])
    def tie_lock(p, f_=f_): q = SH_ + (Vector(p) - JH) * BIG; own = step(-.066, .006, q.y - NEARER); return best4({b: x * own for b, x in f_(p).items()} | {"J_Bip_C_Head": 1 - own})
    tie_lock.region = None
    for way in (dict(bump=((.07, .33, .85, .12, .25),)), dict(low=OVER_LOW, high=OVER_HIGH, lift=.082, tuck=.65, bump=((.07, .24, 0, .12, .25),))): g = swoop(s, n, m_, **way); WHOLE = True; flat_piece(name, [[(p, spot_in("swoop", b / (m_ - 1), 1 - a / (n - 1))) for b, p in enumerate(r)] for a, r in enumerate(g)], s < 0, .0034, tie=tie_lock); WHOLE = False
# loose locks before and beside her shoulders, each on its own bones
for name, _, points, wide, colour, flat_ in LOOSE:
    thin = wide < .008; pts = [H(*q) for q in CHAINS_[name]]; tie = there(follow(name, pts), None); lock(points, wide, colour, flat_, tie, n=(20 if thin else 22) if LOW else 32, streak=.36, shine=.30, lie="side", centre="axis", shape=(lambda u: min(1, .4 + 2 * u) * (1 - max(0, (u - .55) / .45) ** 1.6)) if thin else (lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .58) / .42) ** 1.35)))
# the warm hair behind them on both sides of her neck, seen from the front between face and shoulder
CURTAIN = ((.0500, .0060, 1.262, .0165), (.0690, .0120, 1.250, .0190), (.0900, .0150, 1.244, .0195), (.1090, .0160, 1.250, .0180))
# the long hair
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
    """The hair behind as one smooth sheet from under the wreath to her shoulders; below, its edge turns in under the curls that come out of it."""
    us = np.linspace(-1, 1, 53 if LOW else 85); zs = [1.425, 1.405, 1.385, 1.365, 1.345, 1.325, 1.305, 1.29, 1.275, 1.262, 1.25, 1.24, 1.23]; low = lambda u: 1.226 + .010 * math.cos(13 * u) + .020 * step(.60, .95, abs(u)); R, N = len(zs), len(us)
    dive = lambda z: -.016 * step(1.285, 1.230, z) - .006 * step(1.395, 1.425, z); at = lambda u, i, off: (lambda z: mane(u, z, off + dive(z) + .0016 * math.cos(math.tau * 7.5 * u) * step(1.38, 1.30, z)))(max(zs[i], low(u) + .003 * (R - 1 - i)) if i < R - 1 else low(u)); out = [at(u, i, 0) for i in range(R) for u in us]; ins = [at(u, i, -.009) for i in range(R) for u in us]; o = R * N; f = []; c = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]; c += ["hair", "mid"]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; c += ["mid"] * len(rim)
    ties_ = [on_mane(u, zs[i]) for i in range(R) for u in us]; it = iter(ties_ + ties_); w = lambda p: next(it); w.region = None; k, first = len(C), len(V); add([H(*p) for p in out + ins], f, "mid", w, "HAIR"); C[k:] = c; one_light(first, "side"); us_ = [u for i in range(R) for u in us]
    for i, p in enumerate(out + ins): TONE[first + i] = .50 + .16 * math.cos(37 * us_[i % o]) - .20 * step(1.30, 1.38, p[2]); SPOT.update({first + i: on_wall(us_[i], p[2])} if i < o else {})
wall()
for s in (1, -1):
    for i_, (x, y, low_, wide) in enumerate(CURTAIN):
        pts = [(s * (x * .78 + .008), y + .016, 1.372), (s * (x * .93), y + .012, 1.345), (s * (x + .006), y + .006, 1.310), (s * (x + .004), y + .002, 1.280), (s * (x - .008), y - .004, low_), (s * (x - .016), y - .006, low_ - .006)]; n = 12 if LOW else 18; q = flow(pts, n); lock(pts, wide, "deep" if i_ % 2 else "mid", .40, long_tie([s * 1.0] * n, [p[2] for p in q], 8, n), centre="axis", n=n, streak=.45, shine=.16, tips=.6, lie="side", shape=lambda u: min(1, .12 + 2.6 * u) * (1 - max(0, (u - .62) / .38) ** 1.3))
def curl_shape(u): return min(1, .10 + 2.0 * u) ** .8 * (1 - max(0, (u - .60) / .40) ** 1.2)
for i_, (u0, u1, low_, wide, turn_, colour) in enumerate(BACK):
    pts = back_way(u0, u1, low_, turn_); n = 20 if LOW else 30; q = flow(pts, n); us = [u0 + (u1 - u0) * step(0, .8, i / (n - 1)) for i in range(n)]; pts = [(x, y - (.007 if colour == "mid" else 0), z) for x, y, z in pts]; lock(pts, wide, colour, .36, long_tie(us, [p[2] for p in q], 8, n), centre="axis", shape=curl_shape, n=n, tips=1, lie="side", calm=.62)
# her ears, half under the hair of the temples
for s in (1, -1):
    C_ = U((s * .0735, .0030, 1.3600)); fw_ = U((s * .30, -1, 0)).normalized(); o_ = U((s * 1, .30, 0)).normalized(); up_ = U((0, .22, 1)).normalized()
    shell = lambda a, k, d: H(*(C_ + fw_ * math.cos(a) * k * (.0115 + .0030 * math.sin(a)) + up_ * math.sin(a) * k * .0200 + o_ * d))
    WHOLE = True; surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.010), (.92, -.004), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .10, "SKIN"); WHOLE = False
# ---------------------------------------------------------------- the laurel wreath: a stem, and on it two rows of pointed leaves that lean towards the front
def out_head(d, p): q = Vector(p) - Vector(CROWN); return q.normalized()
@whole
def leaf(s, d, side_, long_, wide, lift):
    """d: degrees from the front where it grows; side_: 1 above the stem, -1 below."""
    lean = float(np.interp(d, (46, 62, 85, 120), (.16, .34, .46, .50))) * (1 if side_ > 0 else 1.12)          # beside the tiara the leaves lie flat along the hair, further back they spread
    root, tip = U(wreath(s * d, .0085 + lift, side_ * .0015)), U(wreath(s * (d - 15.5), .0100 + lift, side_ * long_ * lean)); way = (tip - root).normalized(); tip = root + way * long_; out = out_head(d, root); a = way.cross(out).normalized(); g = []; n = 5 if LOW else 8
    for t in np.linspace(0, 1, n):
        h = wide * (math.sin(math.pi * min(1, .10 + .62 * t ** .8)) ** .9 if t < .45 else max(0, 1 - ((t - .45) / .55) ** 1.6)) + .0003; c = root + way * long_ * t + out * (.0030 * math.sin(math.pi * t) - .0026 * t); g.append([H(*q) for q in (c - a * h - out * h * .22, c - a * h * .5 + out * h * .05, c + out * .0012, c + a * h * .5 + out * h * .05, c + a * h - out * h * .22)])
    first = len(V); up_ = (a.z > 0) == (side_ > 0); surface(g, "gold", CROWNW, lambda i, j: .66 + .32 * ((j > .5) == up_) * (j != .5) - .34 * g_(j, .5, .10) - .44 * step(.25, 0, i) - .08 * ((j < .5) == up_), thick=.0036 / BIG); sunk(first, tuple(out))
FINE = "GOLD_CLOTH"
LEAVES = 15
for s in (1, -1):
    ds = np.linspace(28, 176, 36 if LOW else 63); first = len(V); WHOLE = True; tube([H(*wreath(s * d, .0080)) for d in ds], lambda t: .0042 / BIG, "gold", CROWNW, sides=6); WHOLE = False
    for i in range(first, len(V)): SMOOTHED[i] = tuple(out_head(0, SH_ + (Vector(V[i]) - JH) * BIG - Vector((0, NEARER, 0))))
    for i in range(LEAVES):
        d = 32 + (173 - 32) * (i / (LEAVES - 1)); leaf(s, d, 1, .0375, .0076, .0006); leaf(s, d + 4.0, -1, .0400, .0086, .0022)
# the pointed tiara in front of it with its stone, and the clasp behind
TTOP = ((0, 76), (1.7, 81.5), (3.0, 83.2), (6.6, 82.6), (5.6, 87.5), (9.0, 90.2), (12, 86), (14.2, 91.5), (16.5, 93.5), (18.5, 97)); TLOW = ((0, 103.5), (8, 102), (14, 101.5), (18.5, 102.5))
def tiara_xyz(x, z, off=0): return (x, -.0745 + (z - 1.500) * .24 + 4.2 * x * x - off, z)
tx = sorted({*(q[0] for q in TTOP), 4.5, 7.6, 10.5, 13, 15.4}); tx = [-x for x in tx[:0:-1]] + tx; top_x = lambda x: float(np.interp(abs(x), [q[0] if i != 4 else 7.0 for i, q in enumerate(TTOP)], [q[1] for q in TTOP])); low_x = lambda x: float(np.interp(abs(x), *zip(*TLOW))); TR = np.linspace(0, 1, 5); g = [[(x * PX, Zy(low_x(x) + (top_x(x) - low_x(x)) * t)) for x in tx] for t in TR]; WHOLE = True; first = len(V)
surface([[H(*tiara_xyz(*p)) for p in r] for r in g], "gold", CROWNW, lambda i, j: .55, thick=.0050 / BIG); spots(first, [on_tiara(*p) for r in g for p in r] * 2); sunk(first, (0, -.97, .24)); WHOLE = False
gem(H(*tiara_xyz(0, Zy(93), .0030)), (0, -.97, .24), .0074 / BIG, .0125 / BIG, CROWNW, deep=.0075 / BIG, drop=.35)
for x, y_, r in ((0, 82.5, .0030), (-4.5, 89, .0026), (4.5, 89, .0026), (-12, 90, .0026), (12, 90, .0026)): gem(H(*tiara_xyz(x * PX, Zy(y_), .0024)), (0, -.97, .24), r / BIG, r * 1.5 / BIG, CROWNW, "pearl", .0020 / BIG, n=8)
p = mane(0, Zy(144.5), .006); gem(H(*p), (0, 1, .1), .0085 / BIG, .0045 / BIG, CROWNW, "pearl", .0050 / BIG); p = mane(0, Zy(149.5), .005); disc(H(*p), (0, 1, .1), .0062 / BIG, .0100 / BIG, CROWNW, None, .0042 / BIG, "gold", tone=lambda a, k: .25 if k < .6 else .8)
# ---------------------------------------------------------------- the fine chain over her forehead and the earrings
_sw = np.array([p for r in swoop(1, 90, 17) for p in r]); hair_y = lambda x, z: (lambda d: float(_sw[d.argmin()][1]) if d.min() < .00002 else 9)((_sw[:, 0] - abs(x)) ** 2 + (_sw[:, 2] - z) ** 2)
def on_brow(x, z, off=0): return H(x, min(brow_y(x, z), hair_y(x, z)) - off, z)
way = np.array(smooth([(-.0680, Zy(119.5)), (-.0450, Zy(123.5)), (-.0280, Zy(126.5)), (-.0120, Zy(129.2)), (0, Zy(131.5)), (.0120, Zy(129.2)), (.0280, Zy(126.5)), (.0450, Zy(123.5)), (.0680, Zy(119.5))], 12)); far_ = np.r_[0, np.cumsum(np.linalg.norm(np.diff(way, axis=0), axis=1))]; LINKS = 35
for i in range(LINKS):          # single fine links; the last ones lie under the second lock
    x, z = (float(np.interp(far_[-1] * i / (LINKS - 1), far_, way[:, q])) for q in (0, 1)); o = (x * 4, -1, .12)
    if abs(i - LINKS // 2) > 0: disc(on_brow(x, z, .0008), o, (.0026 if i % 2 else .0017) / BIG, (.0017 if i % 2 else .0023) / BIG, HEADW, None, .0016 / BIG, "gold", n=6, tone=lambda a, k: .92 - .50 * (k > .95) - .35 * (k < .3))
for x, z, r in ((0, 130.6, .0044), (-.0048, 130.6, .0026), (.0048, 130.6, .0026)): gem(on_brow(x, Zy(z), .0005), (0, -1, .05), r / BIG, r / BIG, HEADW, "gold", .0030 / BIG, n=10)
gem(on_brow(0, Zy(135.0), 0), (0, -1, .05), .0036 / BIG, .0092 / BIG, HEADW, "gold", .0030 / BIG, up=(0, 0, -1), drop=.45)
for s, k in ((1, "L"), (-1, "R")):
    pts = HANGS[f"Hang_drop{k}"][1]; tie = follow(f"Hang_drop{k}", [H(*p) for p in pts]); x, y_ = pts[1][:2]; o = U((s * .55, -.83, 0)).normalized(); c = U((x, y_, Zy(179.5))); gem(H(*(c + o * .002)), o, .0078 / BIG, .0165 / BIG, tie, deep=.0055 / BIG, slim=.8); gem(H(*(c - o * .001)), -o, .0078 / BIG, .0165 / BIG, tie, deep=.0045 / BIG, slim=.8); WHOLE = True; first = len(V); tube([H(x, y_, 1.3470), H(x, y_, Zy(173))], lambda t: .0022 / BIG, "gold", tie, sides=5); WHOLE = False; sunk(first)

FINE = None
# ---------------------------------------------------------------- the staff, in the file ahead of her right hand: pixels of the sheet to either side of its middle, rows from its head to its foot
KS = fixed({"Staff": 1}); SP = lambda px, row, deep=0: ST(Sz(row), px * PX, deep); K8 = 1 / .80
def turn_light(g): return .46 + .46 * g_(turned(g - math.pi / 2), .35, .42) + .46 * g_(turned(g + math.pi / 2), .35, .42) - .30 * abs(math.cos(g)) ** 3
SIDES = 10 if LOW else 16; GS = np.linspace(0, math.tau, SIDES, False); first = len(V); surface([[SP(math.cos(g) * r, row, math.sin(g) * r * PX) for g in GS] for row, r in SHAFT], "gold", KS, lambda i, j: .5)
for i, (row, r) in enumerate(SHAFT):
    d = (SHAFT[min(i + 1, len(SHAFT) - 1)][1] - SHAFT[max(i - 1, 0)][1])
    for j, g in enumerate(GS): TONE[first + i * SIDES + j] = max(.03, min(1, turn_light(g) - .05 * d))
@whole
def rod(pts, rs, tone=None, sides=None, flat_=1):
    """A bent bar in the plane of the wings. pts: (pixels aside, row), rs: its half width in pixels at those places."""
    n = (len(pts) - 1) * (3 if LOW else 5) + 1; q = flow([(x, y, r) for (x, y), r in zip(pts, rs)], n); sides = sides or (6 if LOW else 10); rings = []
    for i, (x, y, r) in enumerate(q): a = q[min(i + 1, n - 1)] - q[max(i - 1, 0)]; a = np.array((-a[1], a[0])) / (math.hypot(a[0], a[1]) + 1e-9); rings.append([SP(x + a[0] * math.cos(g) * r, y + a[1] * math.cos(g) * r, math.sin(g) * r * flat_ * PX) for g in np.linspace(0, math.tau, sides, False)])
    surface(rings, "gold", KS, tone or (lambda i, j: .52 + .34 * abs(math.sin(math.tau * j)) ** 2 * math.cos(9 * i) - .20 * abs(math.cos(math.tau * j))))
@whole
def quill(s, tip, root, wide, colour="feather", deep=0, thick=2.0, lit=.55):
    """One gold feather, the same from both sides, with a ridge in its middle."""
    a, b = np.array(root, float), np.array(tip, float); d = b - a; d /= np.linalg.norm(d); o = np.array((-d[1], d[0])); rings = []; m_ = 7 if LOW else 11
    for t in np.linspace(0, 1, m_): h = wide * (min(1, .45 + 1.5 * t)) * math.sqrt(max(.01, 1 - max(0, (t - .55) / .45) ** 2.4)); c = a + (b - a) * t; e = math.sqrt(max(.05, 1 - (t * .9) ** 4)); rings.append([SP(s * (c[0] + o[0] * h * x), c[1] + o[1] * h * x, (deep + thick * y * e) * PX) for x, y in ((1, 0), (.5, .7), (0, 1), (-.5, .7), (-1, 0), (-.5, -.7), (0, -1), (.5, -.7))])
    surface(rings, colour, KS, lambda i, j: lit + .30 * i - .34 * (j in (0, .5)) + .12 * (j in (.125, .875)) - .30 * step(.25, 0, i))
for s in (1, -1):
    for i, (tip, root, wd) in enumerate((((-84, 49.5), (-52, 124), 9.5), ((-88.5, 83), (-50, 130), 8.0), ((-87, 112), (-46, 140), 7.0), ((-80, 134.5), (-42, 148), 6.0), ((-70, 152.5), (-34, 155), 5.2), ((-59, 162), (-26, 161), 4.6), ((-50.5, 168), (-20, 164), 4.4), ((-40, 173), (-17, 167), 4.2))): quill(-s, tip, root, wd, "feather" if i < 5 else "pearl", 0, 2.2 - .1 * i, .52 if i < 5 else .30)
    for side_ in (1, -1):
        for i, (tip, root, wd) in enumerate((((-60, 92.5), (-38, 131), 5.6), ((-65, 110), (-39, 138), 5.0), ((-63, 126), (-37, 144), 4.6), ((-58, 139), (-33, 150), 4.2), ((-51, 150), (-28, 156), 3.8), ((-43, 159), (-22, 161), 3.4))): quill(-s, tip, root, wd, "feather", side_ * (2.9 - .18 * i), 1.5, .40)
    rod([(-s * x, y) for x, y in ((59.5, 92.5), (52, 101), (42, 109), (36, 116), (36, 123), (39, 130), (38, 140), (31, 151), (21, 159), (9, 163.5))], (1.6, 3.2, 4.6, 5.0, 4.6, 4.2, 4.4, 4.4, 4.0, 3.6), flat_=1.15)
    rod([(s * x, y) for x, y in ((11, 171), (21, 170), (30, 176), (31, 185), (25, 191.5), (19, 188), (20, 183.5), (23.5, 184.5))], (3.2, 3.8, 4.0, 3.8, 3.6, 3.2, 2.8, 2.0)); rod([(s * x, y) for x, y in ((3, 193), (12, 196), (20, 203), (20, 212), (12, 221), (10.5, 229), (16, 234), (21.5, 231), (20, 227.5))], (3.6, 4.2, 4.6, 4.6, 4.2, 3.8, 3.2, 2.9, 2.0)); rod([(s * x, y) for x, y in ((7, 158), (13, 164), (13.5, 172), (8, 181), (9.5, 186))], (2.0, 3.0, 3.0, 2.6, 2.2))
    rod([(s * x, y) for x, y in ((3, 668), (10, 667.5), (16, 672), (16.5, 680), (12, 688), (7.5, 694), (8, 701), (4, 708))], (3.0, 3.4, 3.8, 3.8, 3.4, 2.6, 2.6, 2.6)); rod([(s * x, y) for x, y in ((3, 710), (9, 706), (14.5, 701), (14.5, 697), (11, 697.5))], (2.4, 3.2, 2.8, 2.4, 1.8)); rod([(s * x, y) for x, y in ((3, 690), (2.5, 680), (6, 674))], (2.2, 2.4, 2.4))
# the amber orb in its ring, the star with its stone, the stones of the foot
WHOLE = True; n, m_ = (16, 12) if LOW else (26, 18); first = len(V); r = 20.0; surface([[SP(math.sin(t) * math.cos(g) * r, 122 - math.cos(t) * r, math.sin(t) * math.sin(g) * r * PX) for g in np.linspace(0, math.tau, n, False)] for t in np.linspace(.10, math.pi - .10, m_)], "amber", fixed({"Lantern": 1}), lambda i, j: .16 + .90 * step(.42, .86, i) * (.55 + .45 * abs(math.sin(math.tau * j)) ** 2) + .42 * g_(i, .30, .07) * (math.cos(math.tau * j * 2 + 2.6) > .55))
rod([(22.6 * math.sin(a), 122 - 22.6 * math.cos(a)) for a in np.linspace(.05, math.tau - .05, 13)], [2.5] * 13, flat_=1.5)
for s in (1, -1): ball(SP(s * 24.8, 123), (4.0 * PX * K8, 4.6 * PX * K8, 4.0 * PX * K8), "gold", KS, n=8, m=6)
for s in (1, -1):                                         # the star: one plate for each side, so that its rays read from both
    k_ = lambda a: float(np.interp((a / math.tau * 8) % 1, (0, .10, .28, .5, .72, .90, 1), (.96, .80, .50, .66, .50, .80, .96))) * (1 if min(a, math.tau - a) < 1.9 else .82); disc(SP(0, 79.5, 0), (0, 0, s), 17.5 * PX * K8, 17.5 * PX * K8, KS, None, 2.6 * PX * K8, "gold", up=(0, -1, 0), n=48, edge=k_, tone=lambda a, k: .40 + .50 * (k < .95) * abs(math.cos(4 * a)) - .1 * (k < .6), far=.001)
for a in (1, 7, 2, 6, 0): g = math.tau * a / 8 * (1 if a in (0, 1, 7) else 1.10 if a == 2 else 6.10 / 6); r = 20.0 if a == 0 else 17.5; rod([(0, 79.5), (math.sin(g) * r, 79.5 - math.cos(g) * r)], (1.7, 1.5), sides=5)
for a in range(8): g = math.tau * a / 8; g *= 1 if a in (0, 1, 7) else 1.10 if a == 2 else 6.10 / 6 if a == 6 else 1; r = 21.0 if a == 0 else 18.5 if a in (1, 7, 2, 6) else 0; ball(SP(math.sin(g) * r, 79.5 - math.cos(g) * r), tuple(2.5 * PX * K8 for _ in range(3)), "gold", KS, n=7, m=5) if r else None
rod([(0, 104), (0, 97), (0, 90)], (5.5, 2.6, 2.6))
for s in (1, -1): gem(SP(0, 79.5, s * 2.6 * PX), (0, 0, s), 4.4 * PX * K8, 6.6 * PX * K8, KS, "turq", 2.6 * PX * K8, up=(0, -1, 0), drop=.3, n=10); gem(SP(0, 694.5, s * 2.2 * PX), (0, 0, s), 6.2 * PX * K8, 10.5 * PX * K8, KS, "tassel", 3.4 * PX * K8, up=(0, -1, 0), drop=.5, n=14)
first = len(V); ball(SP(0, 720.5), tuple(7.3 * PX * K8 for _ in range(3)), "tassel", KS, n=12, m=9); WHOLE = False
for i in range(first, len(V)): TONE[i] = .62 - .42 * step(0, 1, (i - first) // 12 / 9) + .4 * ((i - first) // 12 == 3)
LIGHTS[LOW] = (len(V), dict(SMOOTHED))
