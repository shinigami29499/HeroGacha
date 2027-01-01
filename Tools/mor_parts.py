"""mor_parts.py: body, dress with its frills and sleeves, choker, boots, hair, halo and scythe of Mor, the white sister, after the owner's sheet of 1 January 2027 (work/twins-owner-2027-01-01/sheet-white.webp). Run by make_mor.py, twice: LOW = False for the grown body, LOW = True for the one of the fight. The common makers come from solenne_parts.py.
Places are those of the fight body, measured on the sheet; the shapes of trunk, skirt, frills, sleeves, hair and scythe stand in mor_shape.py. Built after celestia_parts.py."""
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
OWNER = lambda n: "J_Bip_C_Hips" if n.startswith("Cloth_Skirt") else n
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
def skin_at(z, a): return around(z, a, -.0060 * step(1.160, 1.140, z))
surface([[skin_at(z, a) for a in ANGLES] for z in ZV], "skin", trunk, lambda i, j: (lambda z, a: .55 - .30 * step(1.244, 1.256, z) - step(.3, 0, math.cos(a)) * (.26 * g_(abs(a), math.pi, .10) * step(1.22, 1.17, z) + .12 * g_(abs(a), 2.35, .22) * g_(z, 1.165, .03)))(float(np.interp(i, np.linspace(0, 1, len(ZV)), ZV)), turned(j * math.tau)), "SKIN")
hips_ = there(pelvis, "trunk"); ZH = np.r_[np.arange(.965, .765, -.014 if LOW else -.009), .780, .772]
surface([[around(z, a, -.004 * step(.960, .935, z)) for a in ANGLES] for z in ZH], "black", hips_, lambda i, j: .46)          # black too: when she sits down in the air her belly came through the shorts for a moment
# plain closed black shorts under the skirt, just so short that they never show while she stands
def brief_low(a): return .752
LOW_A = [max(brief_low(a + k) for k in (-.05, 0, .05)) for a in ANGLES]
def gusset(k, down):
    """The closed lower side of the shorts between her legs, a little round."""
    q = [Vector(around(LOW_A[j], a, .0028)) for j, a in enumerate(ANGLES)]; m = sum(q, Vector()) / len(q); low = min(p.z for p in q); return [Vector((m.x + (p.x - m.x) * k, m.y + (p.y - m.y) * k, p.z + (low - down - p.z) * (1 - k) ** .5)) for p in q]
surface([[around(.955 + (LOW_A[j] - .955) * t, a, o) for j, a in enumerate(ANGLES)] for t, o in ((0, -.003), (0, .0022), (.17, .0026), (.34, .0030), (.5, .0032), (.67, .0032), (.84, .0032), (1, .0028))] + [gusset(k, d) for k, d in ((.90, .004), (.70, .010), (.40, .014), (.05, .016))], "black", hips_, lambda i, j: .46)

# ---------------------------------------------------------------- the top: black cloth round the trunk from the waist up to the frills, the ribbon round the waist with its knot, two frills, the choker with its pendant. Above the frills she is bare.
AR = np.linspace(0, math.tau, 56 if LOW else 96, False); ZB = np.linspace(TOPZ0, 1.165, 8 if LOW else 13); first = len(V)
surface([[around(z, a, .0035 + .0020 * step(1.10, 1.15, z)) for a in AR] for z in ZB], "black", trunk, lambda i, j: .52 + .16 * math.cos(math.tau * 9 * j + .6) * step(0, .3, i) + .16 * step(.75, 1, i))
spots(first, [on_top(a, z) for z in ZB for a in AR])
def belt_(a, t): z = BELT[0] + (BELT[1] - BELT[0]) * t; return around(z, a, .0055 + .0035 * math.sin(math.pi * t) ** .6)
AB = np.linspace(-math.pi, math.pi, 56 if LOW else 96, False); surface([[belt_(a, t) for a in AB] for t in (0, .08, .5, .92, 1)], "black", trunk, lambda i, j: (.78, .68, .72, .62, .58)[int(i * 4 + .5)])          # a band a little lighter than the cloth, with a lit edge
FW = (0, -.95, .3); KNOT = front(0, 1.030, .0085); bow(Vector(KNOT), (1, 0, 0), (0, 0, 1), (0, -1, 0), .030, .016, .011, "black", trunk)
for big in (False, True):          # the small frill lies on the dress, the big one below it
    n = 40 if LOW else 72; A_ = np.linspace(0, math.tau, n + 1); TS_ = np.linspace(0, 1, 5 if LOW else 8); k_ = 22 if big else 17
    surface([[(lambda zo, a=a: around(zo[0], a, zo[1]))(frill_at(a, t, big)) for a in A_] for t in TS_], "black", trunk, lambda i, j, big=big, k_=k_: .30 + .50 * (.5 + .5 * math.cos(math.tau * j * k_ + (.4 if big else 0))) ** 1.2 * (.55 + .45 * i) + .20 * i, thick=.0030)
# ---- the choker
AN = np.linspace(-math.pi, math.pi, 28 if LOW else 44, False); NT = ((0, -.004), (0, 0), (.12, .0012), (.5, .0016), (.88, .0012), (1, 0), (1, -.004))
surface([[T(*collar_xyz(a, t, o)) for a in AN] for t, o in NT], "black", trunk, lambda i, j: .55 + .25 * math.cos(turned(j * math.tau - math.pi) - .3) * (.5 + .5 * (i > .3)))
WHOLE = True; gem(front(0, 1.2235, .0040), FW, .0042, .0085, trunk, "pendant", .0040, drop=.3, n=10); WHOLE = False

# ---------------------------------------------------------------- legs and feet
FINE = "GOLD_CLOTH"
DY = lambda z: -.0105 * step(.74, .56, z) * (1 - .25 * step(.12, .03, z))          # her legs stand a little further forwards than Solenne's (left view)
LEG = [(.066, .0550, .0275, -.012, .0620), (.085, .0550, .0265, -.012, .0595), (.100, .0550, .0245, -.0085, .0550), (.115, .0553, .0240, -.0045, .0530), (.130, .0555, .0248, -.0010, .0525), (.150, .0570, .0232, .0, .0525), (.170, .0585, .0226, .0002, .0530), (.200, .0610, .0240, .0004, .0570), (.230, .0630, .0275, -.0005, .0625), (.260, .0665, .0315, -.0030, .0675), (.290, .0690, .0360, -.0060, .0720), (.320, .0692, .0400, -.0085, .0755),
       (.350, .0692, .0428, -.0110, .0770), (.380, .0697, .0435, -.0145, .0755), (.405, .0705, .0425, -.0190, .0700), (.425, .0705, .0418, -.0235, .0630), (.445, .0690, .0412, -.0300, .0560), (.465, .0655, .0408, -.0375, .0500), (.485, .0635, .0408, -.0410, .0465), (.505, .0632, .0415, -.0422, .0455), (.530, .0650, .0440, -.0450, .0470), (.560, .0685, .0480, -.0500, .0500), (.600, .0735, .0530, -.0590, .0550), (.640, .0765, .0555, -.0680, .0600), (.680, .0770, .0578, -.0745, .0650), (.720, .0765, .0592, -.0790, .0700), (.760, .0740, .0605, -.0815, .0760), (.790, .0700, .0600, -.0825, .0800)]
def limb(s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    x, r, f, b = (_c(z, [q[0] for q in LEG], [q[k] for q in LEG]) for k in (1, 2, 3, 4)); n, c = math.sin(a), math.cos(a); e = .94; return L(s * (x + math.copysign(abs(n) ** e, n) * (r + off)), (f + b) / 2 - math.copysign(abs(c) ** e, c) * ((b - f) / 2 + off) + DY(z), z)
N_ = 22 if LOW else 32; AL = np.linspace(-math.pi, math.pi, N_, False)
YF = [-q[0] for q in FOOT]; AF = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
def foot(s, d, a, off=0):
    r, z0, z1 = (float(np.interp(-d, YF, [q[k] for q in FOOT])) for k in (1, 2, 3)); c, h = (z0 + z1) / 2, (z1 - z0) / 2; m_ = lambda v: math.copysign(abs(v) ** .84, v)
    return L(s * (.0550 + .0005 * step(0, -.07, d) + m_(math.sin(a)) * (r + off)), d, c + m_(math.cos(a)) * (h + off))          # a = 0 is the top, positive to the outside

for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg"); ZL = np.r_[np.linspace(.785, .54, 11 if LOW else 17), np.linspace(.522, .39, 9 if LOW else 14), np.linspace(.365, .070, 13 if LOW else 22)]
    surface([[limb(s, z, a, -.012 * step(.750, .785, z) - .007 * step(.104, .090, z) * step(.9, 1.6, abs(a))) for a in AL] for z in ZL], "skin", w, lambda i, j: (lambda z, a: .58 - .22 * g_(z, .447, .014) * g_(a, 0, .60) + .05 * g_(z, .475, .016) * g_(a, 0, .5) - .12 * g_(z, .470, .035) * g_(abs(a), .95, .20) - .17 * step(-.2, -.8, math.cos(a)) - .11 * step(.45, .95, -math.sin(a)) - .10 * step(.70, .76, z))(float(np.interp(i, np.linspace(0, 1, len(ZL)), ZL)), turned(j * math.tau - math.pi)), "SKIN")
    # the legs of the shorts: black cloth on the upper thighs, so that under a lifted skirt nothing but dark cloth is seen; its edge stays just under the hem of the sheet
    edge_s = (lambda a: float(np.interp(a, (-math.pi, -1.9, -1.45, -.95, -.50, -.10, .95, 1.25, 1.55, 1.9, math.pi), (.708, .708, .716, .738, .760, .788, .788, .770, .742, .715, .708)))) if s > 0 else (lambda a: .700)
    surface([[limb(s, .792 + (edge_s(a) - .792) * t, a, -.006 + (o + .006) * step(.006, .024, .792 - edge_s(a))) for a in AL] for t, o in ((0, -.004), (.04, .0030), (.3, .0036), (.6, .0038), (.94, .0034), (1, .0024), (1, -.004))], "black", w, lambda i, j: .52 - .22 * (i > .8))
    fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.040, -.085, p[1])), "leg")
    # ---- the boot: a shaft that follows the leg up to BOOTTOP, a foot with the heel seat high and the toe low, a stiletto heel. All black leather.
    ankle = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"J_Bip_{k}_Foot": t})(step(.150, .100, p[2])), "leg"); heel_ = there(rigid(f"J_Bip_{k}_Foot"), "leg")
    RZ = [(BOOTTOP + .003, .0005), (BOOTTOP + .003, .0072), (BOOTTOP, .0062)] + [(z, .0058 + .0012 * step(.18, .20, z)) for z in np.linspace(BOOTTOP - .006, .085, 9 if LOW else 14)] + [(.080, .0040)]
    surface([[limb(s, z, a, o) for a in AL] for z, o in RZ], "boot", ankle, lambda i, j: (lambda a: .50 + .30 * math.cos(a - .5) * (1 if i > 2 else .5) - .22 * step(.4, .0, i / 3))(turned(j * math.tau - math.pi)))
    DS = [q[0] for q in FOOT] if LOW else list(np.interp(np.linspace(0, 1, 24), np.linspace(0, 1, len(FOOT)), [q[0] for q in FOOT]))
    surface([[foot(s, d, a, .0040 * step(-.112, -.05, d)) for a in AF] for d in DS], "boot", fw, lambda i, j: .46 + .34 * math.cos(turned(j * math.tau - math.pi)) * (1 - .3 * i / (len(DS) - 1)) ** 1)
    tube([L(s * .0550, .0520, .060), L(s * .0550, .0530, .030), L(s * .0550, .0540, .0012)], lambda t: .0112 - .0048 * t, "boot", heel_, sides=6)

FINE = None
# ---------------------------------------------------------------- the skirt: a closed round of chains, its front edge lies a little over the rear one at her back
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
_k, _k0 = len(V), len(K); cloth(lambda u, v: G(*skirt(u * OVERLAP, z_(u * OVERLAP, v))), vs_, 120 if LOW else 190, .0046, lambda u, v, p: tie_skirt(u * OVERLAP, v, p), "black", "lining", small_skirt, .0060, "black", tuple(G(0, 0, .75)), light=lambda u, v: .7, uv_out=lambda u, v: on_skirt(u * OVERLAP, v))
_n = (len(V) - _k) // 2
for i in range(_k + _n, len(V)): q = Vector(G(0, 0, .75)) - Vector(V[i]); q.z = 0; SMOOTHED[i] = (q.normalized() * .78 + Vector((0, 0, -.62))).normalized()          # the lining has one calm light, without streaks
# ---------------------------------------------------------------- arms: the bare arm of the common body, and over it the loose sleeve with its bell
def around_arm(s, x, a, off=0):
    """a: 0 is behind, a quarter turn is up (the outside, once the arm hangs). x: how far from the middle, the arm straight."""
    r = _c(x, (.055, .080, .100, .118, .135, .150, .170, .190, .220, .260, .290, .310, .335, .360, .400, .440, .470, .500), (.0340, .0365, .0380, .0378, .0355, .0332, .0308, .0296, .0288, .0276, .0264, .0258, .0270, .0270, .0252, .0226, .0206, .0202))
    up, back_ = math.sin(a), math.cos(a); r += .0022 * g_(x, .122, .022) * max(0, up); z0 = _c(x, (.055, .085, .11, .15), (1.191, 1.199, 1.201, 1.195)); return A(s * x, _c(x, (.09, .19, .30, .40, .47), (.021, .0275, .0250, .0200, .0185)) + (r + off) * back_, z0 + (r + off) * up)
HOLES = np.linspace(0, math.tau, 20 if LOW else 28, False); XS = np.r_[.055, .068, .080, .090, .100, .110, .120, .130, .140, .152, .165, .180, .200, .222, .244, .264, .282, .297, .310, .323, .338, .360, .385, .410, .435, .455, .470, .478]
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    surface([[around_arm(s, x, a, -.009 * step(.205, .225, x) * step(.475, .460, x)) for a in HOLES] for x in XS], "skin", w, lambda i, j: .60 + .12 * math.sin(j * math.tau) - .14 * max(0, -math.sin(j * math.tau)), "SKIN")
    m_ = 40 if LOW else 64; US_ = np.linspace(0, 1, m_, False); XR = np.interp(np.linspace(0, 1, 22 if LOW else 38), np.linspace(0, 1, len(SX)), SX)
    surface([[sleeve(s, u, x) for u in US_] for x in XR], "black", w, lambda i, j: (lambda x: .50 + .22 * math.cos(math.tau * (5 * j + .3)) * (.3 + .7 * step(.30, .386, x)) + .14 * step(.385, .30, x) * math.cos(math.tau * j) - .18 * g_(x, .306, .012))(SX[0] + (SX[-1] - SX[0]) * i))
# ---------------------------------------------------------------- hair
def one_light(first, way):
    """Which way the hair made since first faces the light: "head": what is combed over the head takes the normals of the head, so one band of light runs round it; "side": braids and long hair never face up far enough for it and have only their painted light."""
    for i in range(first, len(V)): SMOOTHED[i] = way
clean = lambda u: min(1, .80 + 1.2 * u) * (1 - max(0, (u - .50) / .50) ** 1.45)
combed = lambda u: min(1, .90 + .8 * u) * (1 - .35 * step(.65, 1, u))
CROWNW = fixed({"Crown": 1})          # what stands out on her head has a bone of its own that never moves: Tumble in Daze.cs lays her down on the points of head and trunk, and not on tiara and leaves
@whole
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=clean, n=None, streak=.36, dark=0, shine=.34, lie="head", tips=.75, drawn=True, calm=0, ufrac=1):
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
    if drawn and colour != "deep" and len(V) > first: SPOT.update({first + i * 8 + j: on_strand(math.cos(math.tau * j / 8), i / (n - 1) * ufrac, colour == "mid") for i in range(n) for j in range(8)} | {first + 8 * n: on_strand(0, 0, colour == "mid"), first + 8 * n + 1: on_strand(0, ufrac, colour == "mid")})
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
    us = np.linspace(-1, 1, 53 if LOW else 85); zs = [1.425, 1.405, 1.385, 1.365, 1.340, 1.310, 1.280, 1.245, 1.205, 1.165, 1.125, 1.085, 1.045, 1.005, .965, .925, .885, .850, .825]; low = lambda u: .815 + .012 * math.cos(13 * u) + .020 * step(.60, .95, abs(u)); R, N = len(zs), len(us)
    dive = lambda z: -.012 * step(1.00, .85, z) - .006 * step(1.395, 1.425, z); at = lambda u, i, off: (lambda z: mane(u, z, off + dive(z) + .0016 * math.cos(math.tau * 7.5 * u) * step(1.38, 1.30, z)))(max(zs[i], low(u) + .003 * (R - 1 - i)) if i < R - 1 else low(u)); out = [at(u, i, 0) for i in range(R) for u in us]; ins = [at(u, i, -.009) for i in range(R) for u in us]; o = R * N; f = []; c = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]; c += ["hair", "mid"]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; c += ["mid"] * len(rim)
    ties_ = [on_mane(u, zs[i]) for i in range(R) for u in us]; it = iter(ties_ + ties_); w = lambda p: next(it); w.region = None; k, first = len(C), len(V); add([H(*p) for p in out + ins], f, "mid", w, "HAIR"); C[k:] = c; one_light(first, "side"); us_ = [u for i in range(R) for u in us]
    for i, p in enumerate(out + ins): TONE[first + i] = .50 + .16 * math.cos(37 * us_[i % o]) - .20 * step(1.30, 1.38, p[2]); SPOT.update({first + i: on_wall(us_[i], p[2])} if i < o else {})
wall()
for s in (1, -1):
    for i_, (x, y, low_, wide) in enumerate(CURTAIN):
        pts = [(s * (x * .78 + .008), y + .016, 1.372), (s * (x * .93), y + .012, 1.345), (s * (x + .006), y + .006, 1.310), (s * (x + .004), y + .002, 1.280), (s * (x - .008), y - .004, low_), (s * (x - .016), y - .006, low_ - .006)]; n = 12 if LOW else 18; q = flow(pts, n); lock(pts, wide, "deep" if i_ % 2 else "mid", .40, long_tie([s * 1.0] * n, [p[2] for p in q], 8, n), centre="axis", n=n, streak=.45, shine=.16, tips=.6, lie="side", shape=lambda u: min(1, .12 + 2.6 * u) * (1 - max(0, (u - .62) / .38) ** 1.3))
# the fringe: strands from the parting down over the forehead to just above the brows, flat on the skin of the forehead, their painted lines stopping before the blue ends
for i_, (x0, x1, z1, wide) in enumerate(FRINGE):
    a0, a1 = math.degrees(math.asin(max(-1, min(1, x0 / CSIZE[0])))), math.degrees(math.asin(max(-1, min(1, x1 * .75 / CSIZE[0])))); xm = x0 * .5 + x1 * .5; zm = (1.475 + z1) / 2
    pts = [crown(a0, 78, .0012), crown(a0 * .8 + a1 * .2, 55, .0030), (xm, brow_y(xm, 1.475) - .009, 1.475), (x1 * .96, brow_y(x1 * .96, zm) - .008, zm + .010), (x1, brow_y(x1, z1) - .007, z1)]; n = 14 if LOW else 20
    lock(pts, wide, "hair", .30, HEADW, centre=None, n=n, streak=.40, shine=.22, tips=0, lie="head", ufrac=.45, shape=lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .78) / .22) ** 1.5))
def curl_shape(u): return min(1, .10 + 2.0 * u) ** .8 * (1 - max(0, (u - .60) / .40) ** 1.2)
for i_, (u0, u1, low_, wide, turn_, colour) in enumerate(BACK):
    pts = back_way(u0, u1, low_, turn_); n = 28 if LOW else 44; q = flow(pts, n); us = [u0 + (u1 - u0) * step(0, .8, i / (n - 1)) for i in range(n)]; pts = [(x, y - (.007 if colour == "mid" else 0), z) for x, y, z in pts]; lock(pts, wide, colour, .36, long_tie(us, [p[2] for p in q], 8, n), centre="axis", shape=curl_shape, n=n, tips=1, lie="side", calm=.62)
# her ears, half under the hair of the temples
for s in (1, -1):
    C_ = U((s * .0735, .0030, 1.3600)); fw_ = U((s * .30, -1, 0)).normalized(); o_ = U((s * 1, .30, 0)).normalized(); up_ = U((0, .22, 1)).normalized()
    shell = lambda a, k, d: H(*(C_ + fw_ * math.cos(a) * k * (.0115 + .0030 * math.sin(a)) + up_ * math.sin(a) * k * .0200 + o_ * d))
    WHOLE = True; surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.010), (.92, -.004), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .10, "SKIN"); WHOLE = False
# ---------------------------------------------------------------- the halo: two thin rings on a bone of their own, behind and above her head. They have a material of their own, without outline (Vrm.cs).
HW = fixed({"Halo": 1}); WHOLE = True
for r_, t_ in ((HALO_R, .0036), (HALO_R - .0200, .0032)):
    tube([H(*halo(a, r_)) for a in np.linspace(0, math.tau, 40 if LOW else 64, False)], t_ / BIG, "halo", HW, "GLOW_CLOTH", 5 if LOW else 6, True)
WHOLE = False
# ---------------------------------------------------------------- the scythe, in the file ahead of her right hand (as Celestia's staff): shaft along the way of the arm, the blade to her right, away from her. Pixels of the sheet into metres: sy_ in mor_shape.py.
KS = fixed({"Staff": 1}); K8 = 1 / .80; SIDES = 10 if LOW else 14; GS = np.linspace(0, math.tau, SIDES, False)
def SY(px, py, deep=0): a, c = sy_(px, py); return ST(a, -c, deep)
def on_shaft(a, r, g): return ST(a, r * math.cos(g), r * math.sin(g))
rows = [((375 - py) * PX / .995, r) for py, r in SHAFT_ROWS][::-1]          # from the foot up
first = len(V); surface([[on_shaft(a, r, g) for g in GS] for a, r in rows], "bone", KS, lambda i, j: .52 + .32 * math.cos(turned(j * math.tau - 1.2)) - .08 * (i < .1))
# the neck between shaft and blade: a knotted bone, thicker in places, with a ring of small knuckles
a0, a1 = rows[-1][0], (375 - 150) * PX / .995; NA = np.linspace(a0, a1, 16 if LOW else 26)
surface([[on_shaft(a, .0195 + .0072 * abs(math.sin(a * 52)) + .0040 * math.sin(a * 97 + 1) + .0040 * step(a1 - .12, a1, a), g) for g in GS] for a in NA], "bone", KS, lambda i, j: .50 + .30 * math.cos(turned(j * math.tau - 1.2)) + .10 * math.sin(i * 19))
WHOLE = True
def spike(pts, r0, colour="bone", r1=.0012):
    q = [SY(*p) for p in flow([(x, y, 0) for x, y in pts], 9)]; tube(q, lambda t: (r0 * (1 - t) ** .8 + r1) * K8, colour, KS, "CLOTH", 5 if LOW else 6)
spike([(1022, 140), (1004, 152), (996, 168), (992, 184), (990, 192)], .0135)          # the hook behind the head, bent down
spike([(1037, 214), (1049, 221), (1063, 213)], .0090)          # the small claw under the blade
spike([(1042, 160), (1057, 165), (1073, 162), (1089, 155)], .0080)          # the jag under the eye of the blade
WHOLE = False
# the blade: one curved plate from the horn behind the head to the point, thick along its back, thin at its edge, with an eye of light near the root
BT, BB = flow([(x, y, 0) for x, y in BLADE_TOP], 26 if LOW else 40), flow([(x, y, 0) for x, y in BLADE_BOT], 26 if LOW else 40); NB = 6
grid = [[SY(t[0] + (b[0] - t[0]) * q, t[1] + (b[1] - t[1]) * q, .0024 * math.sin(math.pi * q) ** .7) for q in np.linspace(0, 1, NB)] for t, b in zip(BT, BB)]
first = len(V); surface(grid, "blade", KS, lambda i, j: .62 + .30 * j - .30 * step(.25, 0, i) + .12 * math.sin(i * 17), thick=.0050)
WHOLE = True; c_ = SY(1053, 128); eye = Vector(c_)
ball(eye, (.0420 * K8, .0420 * K8, .0090 * K8), "glow", KS, "GLOW_CLOTH", n=16 if LOW else 24, m=8)          # the sheet draws an eye of white light with a pale blue rim
tube([SY(1053 + 17.5 * math.cos(a), 128 + 17.5 * math.sin(a), .0060) for a in np.linspace(0, math.tau, 24 if LOW else 36, False)], .0032 * K8, "glow", KS, "GLOW_CLOTH", 5, True)
WHOLE = False
LIGHTS[LOW] = (len(V), dict(SMOOTHED))
