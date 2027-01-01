"""solenne_parts.py: body, dress, gold, sandals and hair of Solenne after the owner's four-view sheet of 1 January 2027 (work/mage-owner-2027-01-01). Run by make_solenne.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Places are those of the fight body, measured on the sheet; the shapes of trunk, skirt, sleeves and hair stand in solenne_shape.py."""
U = Vector; SPOT.clear(); LENGTH.clear()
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
turned = lambda a: (a + math.pi) % math.tau - math.pi
def bright(a, mid, half, soft=.09): return step(half + soft, half - soft * .3, abs(a - mid))
def metal(a, z=0):
    """Light of polished gold round a limb: clear stripes, a broad bright one in front, dark ones beside it, thin ones further round."""
    a = turned(a); return .34 + .62 * bright(a, .06, .24) + .22 * bright(a, .06, .42, .06) - .24 * bright(a, .74, .12) - .20 * bright(a, -.66, .12) + .42 * bright(a, -1.12, .09) + .40 * bright(a, 1.32, .11) - .14 * bright(abs(a), 1.75, .14) + .34 * bright(abs(a), 2.6, .20)
def hoop(on, z0, z1, off, weight, n, rim=.0013, dip=lambda a: 0, light=metal):
    """A closed band of gold round a limb between two heights, with a raised rim at both edges. on(a, z, off)."""
    A_ = np.linspace(0, math.tau, n, False); surface([[on(a, z + dip(a), o) for a in A_] for z, o in ((z0, off - .005), (z0, off), (z0 + (z1 - z0) * .18, off + .0006), ((z0 + z1) / 2, off + .0008), (z1 - (z1 - z0) * .18, off + .0006), (z1, off), (z1, off - .005))], "gold", weight, lambda i, j: light(j * math.tau))
    for z in (z0, z1): line([on(a, z + dip(a), off + .0004) for a in A_], rim, "carve", weight, closed=True)

# ---------------------------------------------------------------- trunk: bare shoulders, sides and back; what the dress covers lies just under it
ROUND = 48 if LOW else 80; ANGLES = np.linspace(0, math.tau, ROUND, False)
ZV = np.r_[np.arange(.945, 1.245, .0125 if LOW else .008), 1.248, 1.258, 1.268, 1.278, 1.287, 1.295]
def skin_light(i, j):
    z = float(np.interp(i, np.linspace(0, 1, len(ZV)), ZV)); a = turned(j * math.tau); x = math.sin(a) * list(trunk_at(z))[2]; f = step(0, .3, math.cos(a))
    return .55 - .34 * step(1.248, 1.262, z) - (1 - f) * (.26 * g_(abs(a), math.pi, .10) * step(1.22, 1.17, z) + .12 * g_(abs(a), 2.35, .22) * g_(z, 1.165, .03))
def skin_at(z, a): x = math.sin(a) * list(trunk_at(z))[2]; return around(z, a, -.0055 * step(.006, .018, under_top(x, turned(a), z)))
surface([[skin_at(z, a) for a in ANGLES] for z in ZV], "skin", trunk, skin_light, "SKIN")
hips_ = there(pelvis, "trunk"); ZH = np.r_[np.arange(.965, .765, -.014 if LOW else -.009), .757, .750]
surface([[around(z, a) for a in ANGLES] for z in ZH], "skin", hips_, lambda i, j: .58 - .25 * g_(abs(math.sin(j * math.tau)), 0, .16) * step(.5, .9, i), "SKIN")
# under the skirt short white cloth, never to be seen while she stands; it keeps her decent in kicks and falls
def covered_to(a):
    """How far down the white cloth reaches: below the hips all round, and up beside the slit of the skirt, so that no bare hip shows when the skirt swings open."""
    a = turned(a); low = .766 if abs(a) > .25 and abs(a) < 2.9 else .752
    for z in np.arange(.840, low, -.005):          # from the top of the slit down to here the cloth closes it: in her stance the skirt swings aside and would bare the hip
        if angle(float(_fx(z)), z) - .02 < a < (lambda x, y: math.atan2(x, -y))(float(_rx(z)) / .15, (float(_ry(z)) + .005) / .107) - .02: return float(z) + .005
    return low
LOW_A = {round(a, 5): covered_to(a) for a in ANGLES}
def brief(a, t, off): k = list(LOW_A).index(round(a, 5)); q = list(LOW_A.values()); low = (q[k - 1] + 2 * q[k] + q[(k + 1) % len(q)]) / 4; return around(.955 + (low - .955) * t, a, off)
surface([[brief(a, t, o) for a in ANGLES] for t, o in ((0, -.003), (0, .0022), (.17, .0026), (.34, .0030), (.5, .0032), (.67, .0032), (.84, .0032), (.98, .0028), (1, -.003))], "white", hips_, lambda i, j: .46)

# ---------------------------------------------------------------- the top of the dress: two pieces that hang from the rosettes, cross under the breast and are gathered in the belt; back and sides stay bare
NU = 14 if LOW else 26
for s in (-1, 1):                                        # her left piece lies over the right one
    zs = np.interp(np.linspace(0, 1, 15 if LOW else 26), np.linspace(0, 1, len(TOPZ)), TOPZ)[::-1]; us = np.linspace(0, 1, NU)
    it_ = iter([best4(trunk(bodice(s, u, z, flat=True))) for z in zs for u in us] * 2); same = lambda p: next(it_); same.region = "trunk"          # the weights of the skin below, so that the edge never leaves it
    first = len(V); surface([[bodice(s, u, z) for u in us] for z in zs], "white", same, lambda i, j: .7, thick=.0040)
    for i, z in enumerate(zs):
        for j, u in enumerate(us): SPOT[first + i * NU + j] = on_top(s, u, z)
# under both pieces one closed layer of white cloth from side to side, its upper edge just under that of the neck opening: whatever the top does in a move, below its edge there is only cloth
def lined(t, h, off=0):
    """t: from her right side (-1) to her left (1), h: from the belt (0) to the upper edge (1)."""
    at = lambda z: angle_y(bare_edge(z), z) * .97 * t; x_at = lambda z: abs(math.sin(at(z))) ** ROUNDED * list(trunk_at(z))[2]; top = next((z for z in np.arange(1.148, VLOW - .008, -.001) if x_at(z) > neck_edge(-1, z) + .003), VLOW - .008); z = 1.029 + (float(top) - 1.029) * h; return around(z, at(z), off)
LT, LH = np.linspace(-1, 1, 33 if LOW else 57), np.linspace(1, 0, 10 if LOW else 18); it_ = iter([best4(trunk(lined(t, h))) for h in LH for t in LT] * 2); same = lambda p: next(it_); same.region = "trunk"
surface([[lined(t, h, .0012) for t in LT] for h in LH], "white", same, lambda i, j: .62, thick=.0030)
on_front = lambda x, y, off=0: front(x, y, off)
# straps from the choker, crossed in front, to a rosette on each side
SMOOTHED = {}          # corners that face otherwise than they are built: sunk() for the small gold, one_light() for the hair, sleeve_light() for the sleeves
def sunk(first):
    """Small gold on her breast: only its front looks forwards, all the rest into her. So the wide outline of the game stays narrow and behind it, and does not cover it."""
    for i in range(first, len(V)): SMOOTHED[i] = "sunk"
def sunk_on(first, near):
    """The same for a strap round a leg. near: places on it with the way out of the leg."""
    for i in range(first, len(V)): SMOOTHED[i] = min(near, key=lambda q: (Vector(V[i]) - q[0]).length_squared)[1]
def bar(pts, r, over=0, weight=trunk):
    first = len(V)
    ribbon(on_front, smooth(pts, 3), r, "gold", weight, up=.0050 + over, thick=.0085, light=lambda t: .50 + .22 * math.sin(7 * t)); sunk(first)
for s in (1, -1): bar([(s * .0365, 1.2635), (s * .019, 1.2480), (0, 1.2325), (-s * .030, 1.2080), (-s * .068, 1.1755)], .0018, .0026 if s > 0 else 0)
@whole
def rosette(s):
    c = lambda x, y, off=0: front(s * .0765 + x, 1.1670 + y, off); n = 18; rings = [[c(math.cos(q) * r * .0172 * (1 + .05 * math.cos(9 * q)), math.sin(q) * r * .0135 * (1 + .05 * math.cos(9 * q)), h) for q in np.linspace(0, math.tau, n, False)] for r, h in ((1.13, -.0015), (1.10, .0022), (1, .0062), (.86, .0100), (.66, .0092), (.52, .0116), (.25, .0132))]
    first = len(V); loft(rings, "gold", trunk)
    for i in range(7):
        for q in range(n): TONE[first + i * n + q] = (-.4, -.4, .50, .74, .16, .66, .92)[i] + .14 * math.cos(math.tau * q / n - 1.9) - (.42 if q % 2 and i in (2, 3, 5) else 0); TONE[first + i * n + q] = max(.03, min(1, TONE[first + i * n + q]))
k0 = len(V)
for s in (1, -1): rosette(s)
# the pendant under the crossing: a small lily of one piece, its leaves and its drop are light painted on it. As five small balls it was nearly all outline.
LILY = ((.0190, .0010), (.0165, .0036), (.0130, .0058), (.0095, .0056), (.0068, .0050), (.0046, .0090), (.0024, .0145), (.0002, .0162), (-.0024, .0140), (-.0046, .0092), (-.0066, .0070), (-.0086, .0066), (-.0106, .0058), (-.0126, .0042), (-.0144, .0014))          # height above its middle, half width
surface([[front(h * w, 1.2085 + z - .0022 * abs(h) * (w > .009), .0074 + .0022 * (1 - h * h)) for h in np.linspace(-1, 1, 9)] for z, w in LILY], "gold", trunk, lambda i, j: .46 + .46 * g_(j, .5, .16) + .30 * g_(i, .48, .07) * g_(abs(j - .5), .32, .12) - .34 * g_(i, .31, .035) - .30 * g_(i, .70, .035), thick=.0030); sunk(k0)
# choker: a broad gold band, a little higher behind, engraved like the belt
def neck(t, a, off=0):
    """t: from the lower edge (0) to the upper (1)."""
    b = (1 - math.cos(a)) / 2; rx, f, k = .0385 - .0065 * t + off, -.0285 + .0010 * t - off, .0445 - .0030 * t + off; return T(math.sin(a) * rx, (f + k) / 2 - math.cos(a) * (k - f) / 2, 1.2500 + .0185 * b + (.0385 - .002 * b) * t)
AN = np.linspace(0, math.tau, 26 if LOW else 40, False)
k0 = len(V); rows_ = (0, 0, .12, .5, .88, 1, 1); surface([[neck(t, a, o) for a in AN] for t, o in ((0, -.005), (0, 0), (.12, .0016), (.5, .0020), (.88, .0016), (1, 0), (1, -.005))], "gold", trunk, lambda i, j: metal(j * math.tau) + .10 - .08 * abs(2 * i - 1))
for i, t in enumerate(rows_):
    for j, a in enumerate(AN): SPOT[k0 + i * len(AN) + j] = on_belt_(a, t)
for t in (.03, .97): line([neck(t, a, .0008) for a in AN], .0013, "carve", trunk, closed=True)

# ---------------------------------------------------------------- the belt: broad, engraved, with a point below in the middle
def belt(a, t, off=0):
    """t: from the lower edge (0) to the upper (1)."""
    x = abs(turned(a)); lo = float(np.interp(x, (0, .10, .30, .8, 1.5, math.pi), (.9465, .953, .9575, .9665, .9715, .972))); hi = float(np.interp(x, (0, .16, .34, .8, 1.5, math.pi), (1.0385, 1.0375, 1.0335, 1.0325, 1.034, 1.034))); z = lo + (hi - lo) * t
    w, f, b = _c(z, (.945, .972, .985, 1.00, 1.02, 1.04), (.0985, .0945, .0905, .0880, .0880, .0915)), _c(z, (.945, .97, 1.00, 1.02, 1.04), (-.1070, -.1040, -.1035, -.1060, -.1110)), _c(z, (.945, .97, 1.00, 1.04), (.0620, .0550, .0520, .0530))
    s, c = math.sin(a), math.cos(a); return T(math.copysign(abs(s) ** ROUNDED, s) * (w + off), (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off), z)
def belt_light(i, j): a = turned(j * math.tau); return .36 + .34 * g_(a, 0, .34) + .24 * bright(a, .02, .13) + .20 * g_(abs(a), .62, .14) + .44 * bright(abs(a), 1.28, .13) - .20 * g_(abs(a), .95, .12) + .24 * bright(abs(a), 2.6, .25) + .10 * math.sin(17 * a) - .12 * (2 * i - 1)
surface([[belt(a, t, o) for a in ANGLES] for t, o in ((0, -.008), (0, 0), (.08, .0012), (.3, .0014), (.5, .0014), (.7, .0014), (.92, .0012), (1, 0), (1, -.008))], "gold", trunk, belt_light); k0 = len(V) - 9 * len(ANGLES) - 2
for i, t in enumerate((0, 0, .08, .3, .5, .7, .92, 1, 1)):
    for j, a in enumerate(ANGLES): SPOT[k0 + i * len(ANGLES) + j] = on_belt_(a, t)
on_belt = lambda x, y, off=0: belt(x, y, off)            # x: the angle, y: from the lower to the upper edge
for t in (.045, .955): line([on_belt(a, t, .0010) for a in ANGLES], .0017, "carve", trunk, closed=True)
# ---------------------------------------------------------------- legs and feet, bare
LEG = [(.066, .0550, .0275, -.012, .0620), (.085, .0550, .0265, -.012, .0595), (.100, .0550, .0245, -.0085, .0550), (.115, .0553, .0240, -.0045, .0530), (.130, .0555, .0248, -.0010, .0525), (.150, .0570, .0232, .0, .0525), (.170, .0585, .0226, .0002, .0530), (.200, .0610, .0240, .0004, .0570), (.230, .0630, .0275, -.0005, .0625), (.260, .0665, .0315, -.0030, .0675), (.290, .0690, .0360, -.0060, .0720), (.320, .0692, .0400, -.0085, .0755),
       (.350, .0692, .0428, -.0110, .0770), (.380, .0697, .0435, -.0145, .0755), (.405, .0705, .0425, -.0190, .0700), (.425, .0705, .0418, -.0235, .0630), (.445, .0690, .0412, -.0300, .0560), (.465, .0655, .0408, -.0375, .0500), (.485, .0635, .0408, -.0410, .0465), (.505, .0632, .0415, -.0422, .0455), (.530, .0650, .0440, -.0450, .0470), (.560, .0685, .0480, -.0500, .0500), (.600, .0735, .0530, -.0590, .0550), (.640, .0765, .0555, -.0680, .0600), (.680, .0770, .0578, -.0745, .0650), (.720, .0765, .0592, -.0790, .0700), (.760, .0740, .0605, -.0815, .0760), (.790, .0700, .0600, -.0825, .0800)]
def limb(s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    x, r, f, b = (_c(z, [q[0] for q in LEG], [q[k] for q in LEG]) for k in (1, 2, 3, 4)); n, c = math.sin(a), math.cos(a); e = .94; return L(s * (x + math.copysign(abs(n) ** e, n) * (r + off)), (f + b) / 2 - math.copysign(abs(c) ** e, c) * ((b - f) / 2 + off), z)
N_ = 22 if LOW else 32; AL = np.linspace(-math.pi, math.pi, N_, False)
# the foot: distance along it, half width, sole, top. It stands on the sole of the sandal.
FOOT = [(.0660, .0150, .0240, .060), (.0610, .0235, .0210, .082), (.0500, .0268, .0198, .096), (.0340, .0275, .0192, .102), (.0160, .0272, .0198, .106), (.0000, .0270, .0188, .1075), (-.0130, .0272, .0178, .0965), (-.0260, .0290, .0168, .0825), (-.0400, .0318, .0153, .0680), (-.0540, .0342, .0135, .0565), (-.0680, .0355, .0115, .0485), (-.0780, .0350, .0103, .0447), (-.0860, .0335, .0103, .0400)]
YF = [-q[0] for q in FOOT]; AF = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
def foot(s, d, a, off=0):
    r, z0, z1 = (float(np.interp(-d, YF, [q[k] for q in FOOT])) for k in (1, 2, 3)); c, h = (z0 + z1) / 2, (z1 - z0) / 2; m_ = lambda v: math.copysign(abs(v) ** .84, v)
    return L(s * (.0550 + .0005 * step(0, -.07, d) + m_(math.sin(a)) * (r + off)), d, c + m_(math.cos(a)) * (h + off))          # a = 0 is the top, positive to the outside
TOES = ((-.0215, -.0800, -.1125, .0128), (-.0025, -.0810, -.1095, .0092), (.0108, -.0800, -.1055, .0086), (.0220, -.0770, -.1000, .0078), (.0308, -.0720, -.0935, .0068))          # middle aside of the foot, root, tip, radius
def sole_edge(s, d): r = float(np.interp(-d, YF + [.095, .108, .116], [q[1] for q in FOOT] + [.0345, .0270, .0120])); return max(r, .024 if d < .06 else 0) + .0038
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg"); ZL = np.r_[np.linspace(.785, .54, 11 if LOW else 17), np.linspace(.522, .39, 9 if LOW else 14), np.linspace(.365, .070, 13 if LOW else 22)]
    surface([[limb(s, z, a, -.012 * step(.750, .785, z)) for a in AL] for z in ZL], "skin", w, lambda i, j: (lambda z, a: .58 - .22 * g_(z, .447, .014) * g_(a, 0, .60) + .05 * g_(z, .475, .016) * g_(a, 0, .5) - .12 * g_(z, .470, .035) * g_(abs(a), .95, .20) - .17 * step(-.2, -.8, math.cos(a)) - .11 * step(.45, .95, -math.sin(a)) - .10 * step(.70, .76, z))(float(np.interp(i, np.linspace(0, 1, len(ZL)), ZL)), turned(j * math.tau - math.pi)), "SKIN")
    fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.040, -.085, p[1])), "leg")
    DS = [q[0] for q in FOOT] if LOW else list(np.interp(np.linspace(0, 1, 22), np.linspace(0, 1, len(FOOT)), [q[0] for q in FOOT]))
    surface([[foot(s, d, a) for a in AF] for d in DS], "skin", fw, lambda i, j: .58 - .15 * max(0, -math.cos(turned(j * math.tau - math.pi))) - .17 * step(.24, .04, i), "SKIN")
    for x, d0, d1, r in TOES:
        n, m_ = (8, 6) if LOW else (10, 8); q = []
        for t in np.linspace(0, 1, m_): e = math.sqrt(max(.03, 1 - max(0, (t - .55) / .45) ** 2)); d = d0 + .012 + (d1 - d0 - .012) * t; h = .0095 + r * .95 + .0090 * (1 - t) ** 1.5; q.append([L(s * (.0550 + x + math.cos(b) * r * e), d, h + math.sin(b) * r * .98 * e) for b in np.linspace(0, math.tau, n, False)])
        WHOLE = True; surface(q, "skin", fw, lambda i, j: .56 - .50 * abs(math.cos(math.tau * j)) ** 3 - .22 * max(0, -math.sin(math.tau * j)), "SKIN"); WHOLE = False
    # ---- the sandal: a flat sole with a low heel
    def sole(ds, z0, z1):
        way = [(e * sole_edge(s, d), d) for e, q in ((1, ds), (-1, ds[::-1])) for d in q]; surface([[L(s * (.0550 + x * k_), d + (.002 * (1 - t) if d < -.10 else 0), z0(d) + (z1(d) - z0(d)) * t) for x, d in way] for t, k_ in ((0, .95), (.3, 1), (.86, 1), (1, .97))], "sole", fw, lambda i, j: .22 + .52 * step(.2, .7, i))
    top_ = lambda d: float(np.interp(-d, (-.068, -.03, .0, .03, .055, .116), (.0205, .0190, .0176, .0154, .0128, .0092)))
    sole([-.118, -.114, -.106, -.094, -.080, -.064, -.046, -.028, -.010, .008, .024, .040, .054, .064, .0695], lambda d: float(np.interp(-d, (-.07, -.012, .012, .045, .090, .118), (.0125, .0112, .0096, .0050, .0030, .0056))), top_)
    sole([.0130, .0165, .028, .042, .055, .064, .0695], lambda d: .0040, lambda d: .0140)
    # ---- straps: a band under the knee, one over the ankle, crossed ones between them, a broad one over the toes and one round the heel
    on = lambda a, z, off=0, s=s: limb(s, z, a, off); face_ = lambda a: metal(a * 1.05)
    hoop(on, .2575, .2885, .0032, shin, N_, dip=lambda a: .0050 * (1 - math.cos(a)) / 2, light=face_); hoop(on, .1455, .1690, .0030, shin, N_, dip=lambda a: -.0200 * ((1 - math.cos(a)) / 2) , light=face_)
    def strap(pts, wide, tie, over=0):
        """pts: (angle, height) on the leg."""
        q = np.array(smooth(pts, 3), float); g = []; n = len(q)
        for i in range(n):
            d = q[min(i + 1, n - 1)] - q[max(i - 1, 0)]; d = d * (.030, 1); d /= np.linalg.norm(d); a, z = q[i]; g.append([on(a - d[1] * wide * h / .030, z + d[0] * wide * h, .0026 + over) for h in (-1, 0, 1)])
        first = len(V); surface(g, "gold", tie, lambda i, j: .58 + .40 * g_(i, .5, .10) - .14 * abs(2 * j - 1), thick=.0034); sunk_on(first, [(Vector(r[1]), tuple((Vector(on(a, z, .02)) - Vector(on(a, z))).normalized())) for r, (a, z) in zip(g, q)])
    def straight(q, t):                                  # from behind over the front to the other side: a straight line seen from the front and from the side
        a = 2.55 - 5.20 * t; side, turn = math.sin(min(abs(a), math.pi / 2)), 1 - math.cos(a); past = max(0, turn - 1); return (q * a, .2125 + (.0120 * side + .0235 * min(1, turn) + .0135 * past if a > 0 else -.0090 * side - .0175 * min(1, turn) - .0080 * past))          # in front the height goes with the width, so that it is straight from there, and with the depth further round, so that it is straight from the side too. Half and half: with the width alone it was a round bow from the side
    for q in (1, -1): strap([straight(q, t) for t in np.linspace(0, 1, 15)], .0046, shin, .0024 if q > 0 else 0)
    ankle = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"J_Bip_{k}_Foot": t})(step(.150, .100, p[2])), "leg")
    along_ = lambda q, a, d: foot(s, d, q * a, .0024)
    for q in (1, -1):                                    # the second crossing lies where the leg goes over into the foot; its ends run down to the sole
        path = [on(q * 2.5, .1330, .0022), on(q * 2.0, .1345, .0026), on(q * 1.55, .1325, .0032), on(q * .95, .1245, .0036), on(q * .45, .1140, .0042), on(0, .1035, .0048 + (.0022 if q > 0 else 0)), foot(s, -.0215, -q * .38, .0036), foot(s, -.0240, -q * .74, .0032), foot(s, -.0225, -q * 1.35, .0028), foot(s, -.0165, -q * 2.50, .0022)]
        P_ = [U(p) for p in flow(path, 21)]; mid = L(s * .055, .024, .075); g = []
        for i, p in enumerate(P_): t_ = (P_[min(i + 1, 20)] - P_[max(i - 1, 0)]).normalized(); o = p - mid; o = (o - t_ * o.dot(t_)).normalized(); a = t_.cross(o); g.append([p - a * .0050, p + o * .0008, p + a * .0050])
        first = len(V); surface(g, "gold", ankle, lambda i, j: .58 + .40 * g_(i, .5, .09) - .14 * abs(2 * j - 1), thick=.0034); sunk_on(first, [(Vector(r[1]), tuple((p - mid).normalized())) for r, p in zip(g, P_)])
    AT = np.linspace(-2.25, 2.25, 15 if LOW else 23); band = lambda a, h: foot(s, -.0665 + .0050 * abs(a) ** 1.5 + h * (.0115 + .0020 * abs(a)), a, .0032)
    surface([[band(a, h) for a in AT] for h in (-1, 0, 1)], "gold", fw, lambda i, j: .36 + .62 * bright(2 * j - 1, .02, .17, .05) - .14 * bright(abs(2 * j - 1), .42, .08, .05) + .34 * bright(abs(2 * j - 1), .62, .05, .04), thick=.0040)
    for h in (-1, 1): line([band(a, h) for a in AT], .0010, "carve", fw)
    back_ = there(rigid(f"J_Bip_{k}_Foot"), "leg")
    surface([[on(math.pi + h * .26, z, .0030) for h in (-1, 0, 1)] for z in (.1220, .110, .100, .090, .083)], "gold", ankle, lambda i, j: .40, thick=.0034)
    for q in (1, -1):                                    # it forks round the bare heel down to the sole
        path = [L(s * (.0550 + q * x), y, z) for x, y, z in ((0, .0640, .0860), (.0130, .0635, .0830), (.0240, .0580, .0720), (.0310, .0480, .0580), (.0345, .0370, .0420), (.0350, .0275, .0280), (.0345, .0235, .0205))]; P_ = [U(p) for p in flow(path, 15)]; mid = L(s * .055, .030, .060); g = []
        for i, p in enumerate(P_): t_ = (P_[min(i + 1, 14)] - P_[max(i - 1, 0)]).normalized(); o = p - mid; o = (o - t_ * o.dot(t_)).normalized(); a = t_.cross(o); g.append([p - a * .0044, p + o * .0006, p + a * .0044])
        first = len(V); surface(g, "gold", back_, lambda i, j: .56 - .14 * abs(2 * j - 1), thick=.0034); sunk_on(first, [(Vector(r[1]), tuple((p - mid).normalized())) for r, p in zip(g, P_)])
# the engraved band on her left thigh
thigh = lambda a, z, off=0: limb(1, z, a, off); band_ = len(V); hoop(thigh, .6565, .6925, .0036, leg(1), N_ + 8, .0016, light=lambda a: metal(a) * .9 + .08)
for i, t in enumerate((0, 0, .18, .5, .82, 1, 1)):
    for j, a in enumerate(np.linspace(0, math.tau, N_ + 8, False)): SPOT[band_ + i * (N_ + 8) + j] = on_belt_(turned(a) + 1.27, .10 + .80 * t)

# ---------------------------------------------------------------- the skirt
US = np.linspace(0, 1, CHAINS); on_chains = hang("Skirt", US, ROWS); vs_ = np.r_[0, .02, .05, .08, .11, .145, .18, .22, .27, np.linspace(.33, 1, 10 if LOW else 20)]
def tie_skirt(u, v, p):
    own = step(.03, .13, v); got = {b: x * (1 - own) for b, x in pelvis(p).items()} if own < 1 else {}
    for b, x in on_chains(u, v).items(): got[b] = got.get(b, 0) + x * own
    return best4(got)
FRONTU = lambda x, z: 1 - (x - _c(z, EZ, FROX)) / -.6
cloth(lambda u, v: G(*skirt(u, z_(u, v))), vs_, 112 if LOW else 160, .0046, tie_skirt, "white", "lining", small_skirt, .0045, "white", tuple(G(0, .01, .60)), light=lambda u, v: .7, uv_out=on_skirt, under=lambda u, v: .50 - .26 * math.cos(math.tau * 9 * u + .6) * v - .30 * step(.25, 0, v))
# ---------------------------------------------------------------- arms: bare to the band, the sleeve over the forearm, the hand of the common body
def around_arm(s, x, a, off=0):
    """a: 0 is behind, a quarter turn is up (the outside, once the arm hangs). x: how far from the middle, the arm straight."""
    r = _c(x, (.055, .080, .100, .118, .135, .150, .170, .190, .220, .260, .290, .310, .335, .360, .400, .440, .470, .500), (.0340, .0365, .0380, .0378, .0355, .0332, .0308, .0296, .0288, .0276, .0264, .0258, .0270, .0270, .0252, .0226, .0206, .0202))
    up, back_ = math.sin(a), math.cos(a); r += .0022 * g_(x, .122, .022) * max(0, up); z0 = _c(x, (.055, .085, .11, .15), (1.191, 1.199, 1.201, 1.195)); return A(s * x, _c(x, (.09, .19, .30, .40, .47), (.021, .0275, .0250, .0200, .0185)) + (r + off) * back_, z0 + (r + off) * up)
HOLES = np.linspace(0, math.tau, 20 if LOW else 28, False); XS = np.r_[.055, .068, .080, .090, .100, .110, .120, .130, .140, .152, .165, .180, .200, .222, .244, .264, .282, .297, .310, .323, .338, .360, .385, .410, .435, .455, .470, .478]
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); fore = there(rigid(f"J_Bip_{k}_LowerArm"), "arm"); on_arm_ = lambda a, x, off=0, s=s: around_arm(s, x, a + math.pi / 2, off)
    surface([[around_arm(s, x, a) for a in HOLES] for x in XS], "skin", w, lambda i, j: .60 + .12 * math.sin(j * math.tau) - .14 * max(0, -math.sin(j * math.tau)) - .16 * g_(float(np.interp(i, np.linspace(0, 1, len(XS)), XS)), .310, .02) * max(0, -math.cos(j * math.tau)), "SKIN")
    hoop(on_arm_, .1680, .2070, .0030, w, 24 if LOW else 34, .0015); hoop(on_arm_, .4390, .4900, .0060, fore, 24 if LOW else 34, .0015)
    # the sleeve: one closed ring of cloth out of the band. Where the arm lies behind it, it has the colour of skin through thin cloth (TIPS), because the shader of the game cannot draw cloth that is seen through.
    M_ = 99 if LOW else 144; RV = np.r_[0, .03, np.linspace(.10, 1, 11 if LOW else 18)]; ring_us = np.linspace(0, 1, M_, False); first = len(V); on_sleeve = lambda u, v: None
    def tie_sleeve(u, v):
        c = (u % 1) * FALLS; i = int(c) % FALLS; x = c - int(c); x = x * x * (3 - 2 * x); t = max(0, (v - .04) / .92) * (FROWS - 1) ; r = min(FROWS - 1, int(max(0, t - .35))); y = min(1, max(0, t - .35 - r)); n = min(r + 1, FROWS - 1); own = step(.02, .16, v); got = {f"J_Bip_{k}_UpperArm": 1 - own}
        for a, p in ((i, 1 - x), ((i + 1) % FALLS, x)):
            for b, q in ((r, 1 - y), (n, y)): m = f"Cloth_Sleeve{k}_{a}_{b}"; got[m] = got.get(m, 0) + p * q * own
        return best4(got)
    outside = [[SV(s, turned_back(s, hung(u, v, .0012))) for u in ring_us] for v in RV]; inside = [[SV(s, turned_back(s, hung(u, v, -.0012))) for u in ring_us] for v in RV]; flat = [(u, v) for v in RV for u in ring_us]; n = M_; o = n * len(RV); F_ = []
    for a in range(len(RV) - 1):
        for b in range(n): q = (a * n + b, a * n + (b + 1) % n, (a + 1) * n + (b + 1) % n, (a + 1) * n + b); F_ += [q, tuple(o + c for c in reversed(q))]
    last = (len(RV) - 1) * n; F_ += [(last + b, last + (b + 1) % n, o + last + (b + 1) % n, o + last + b) for b in range(n)] + [(b, o + b, o + (b + 1) % n, (b + 1) % n) for b in range(n)]
    ways = iter([tie_sleeve(u, v) for u, v in flat + flat]); tie = lambda p: next(ways); tie.region = small_sleeve; add([p for r in outside for p in r] + [p for r in inside for p in r], F_, "veil", tie, "VEIL_CLOTH")
    SMOOTHED.update({first + q + i: sleeve_light(s, u, v, side) for i, (u, v) in enumerate(flat) for q, side in ((0, 1), (o, -1))})
    ax = np.array([math.cos(LOWERED), 0, -math.sin(LOWERED)]); sh = np.array(SHOULDER)
    for i, (u, v) in enumerate(flat):
        p = np.array(hung(u, v)); d = p - sh; l = float(d @ ax); near = np.linalg.norm(d - ax * l); arm_ = step(.105, .045, near) * step(.40, .33, l) * .85
        fold = .5 + .5 * math.cos(math.tau * (FALLS * u + .1)); SPOT[first + i] = spot_in("sleeve", u, 1 - v); TONE[first + i] = max(0, min(1, .88 - .40 * fold ** 4 * step(.10, .5, v) - .34 * step(.16, .02, v) * (.5 + .5 * math.cos(math.tau * 14 * u)) - .30 * step(.35, .8, (.5 + .5 * math.cos(math.tau * (FALLS * u / 3 + .4)))) * step(.4, .8, v))); LENGTH[first + o + i] = .35 * arm_; TONE[first + o + i] = .86 - .12 * fold * v          # hardly darker than the outside: where the cloth is pressed together one side shows through the other, and in the game that flickered like foil

# ---------------------------------------------------------------- hair
def one_light(first, way):
    """Which way the hair made since first faces the light: "head": what is combed over the head takes the normals of the head, so one band of light runs round it; "side": braids and long hair never face up far enough for it and have only their painted light."""
    for i in range(first, len(V)): SMOOTHED[i] = way
clean = lambda u: min(1, .80 + 1.2 * u) * (1 - max(0, (u - .50) / .50) ** 1.45)
combed = lambda u: min(1, .90 + .8 * u) * (1 - .35 * step(.65, 1, u))
@whole
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=clean, n=None, streak=.36, dark=0, shine=.34, lie="head", pink=None):
    """A strand in places of the fight body: flat towards the head, pointed at the end. One bright band across it, one edge in the shade, so that neighbours can be told apart."""
    n = n or (12 if LOW else 17); q = flow(points, n); rings = []; before = None; mid = U(CROWN if centre is None or centre == "axis" else centre); tint = []
    for i in range(n):
        u = i / (n - 1); p = U(q[i]); d = U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); out = before if before is not None else U((p.x, p.y - .02, 0)) if centre == "axis" else p - mid; out = (out - d * out.dot(d)).normalized(); a = d.cross(out); before = out if centre == "axis" else None; r = max(.0006, wide * shape(u))
        ring_ = [p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, 8, False)]; tint += [(pink or pinkness)(e.x, e.z) for e in ring_]; rings.append([H(*e) for e in ring_])
    first = len(V); loft(rings, colour, weight, "INNER_HAIR" if colour == "peach" else "HAIR"); one_light(first, lie)
    if lie != "head" and len(V) > first:          # towards its point a curl is thinner than the outline of the game, which turned it into a thick dark claw: there the normals look back to its root, so that the outline stays inside the curl
        for i, r in enumerate(rings):
            k = step(.60, .90, i / (n - 1)); m_ = sum((Vector(p) for p in r), Vector((0, 0, 0))) / len(r); d = (Vector(rings[min(i + 1, n - 1)][0]) - Vector(rings[max(i - 1, 0)][0])).normalized()
            if k > .02: SMOOTHED.update({first + i * 8 + j: ((Vector(p) - m_).normalized() * (1 - k) - d * 1.2 * k).normalized() for j, p in enumerate(r)})
        SMOOTHED[first + 8 * n + 1] = -d
    LENGTH.update({first + i: t for i, t in enumerate(tint)}); LENGTH.update({first + len(tint): tint[0], first + len(tint) + 1: tint[-1]})
    shade(first, n, 8, lambda u, g: max(0, .56 - dark + shine * math.exp(-((u - streak) / .09) ** 2) * (math.sin(g) > .3) - .42 * max(0, math.cos(g)) ** 1.5 - .10 * u))
# the crown: a closed cap in the shape of the head; the hair line runs high over the forehead, down before the ear and behind it to the nape
AZ = np.linspace(-180, 180, 60 if LOW else 100, False); k0 = len(V)
def rows_of(az): lo = low_edge(az); a = max(lo + 6, 5); return np.r_[np.linspace(lo, a, 4 if LOW else 6)[:-1], np.linspace(a, a + 30, 10 if LOW else 15), np.linspace(a + 30, 88, 6 if LOW else 8)[1:]]
E_ = [rows_of(az) for az in AZ]; rows_ = [[crown(az, E_[j][i], 0) for j, az in enumerate(AZ)] for i in range(len(E_[0]))]; flat_ = [[tuple(CROWN + (np.array(p) - CROWN) * .86) for p in rows_[0]]] + rows_
surface([[H(*p) for p in r] for r in flat_], "hair", HEADW, lambda i, j: .5, "HAIR"); one_light(k0, "head")
for i in range(len(flat_)):
    for j, az in enumerate(AZ): SPOT[k0 + i * len(AZ) + j] = on_crown_(az, E_[j][max(0, i - 1)])
# the fringe, slim pointed locks over it, and three slim locks on each side that leave the cheek free: flat pieces that overlap (piece_grid, slim_lock, side_strip)
def flat_piece(name, grid, turn, thick, point=True):
    """A closed flat piece that grows thin towards its end. grid: rows of (place, place in the picture). point: the last row is one corner, so that the dark outline ends in a point as well."""
    grid = [r[::-1] for r in grid] if turn else grid; n, m = len(grid), len(grid[0]); tie = there(follow(name, [H(*q) for q in CHAINS_[name]]), None); ends = n - 1 if point else n; top, under, at = [], [], []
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
WHOLE = True
for i in range(6): n, m = (12, 6) if LOW else (20, 9); g = piece_grid(i, n, m); flat_piece(PIECES[i][0], [[(p, spot_in(f"piece{i}", b / (m - 1), a / (n - 1))) for b, p in enumerate(r)] for a, r in enumerate(g)], g[2][0][0] > g[2][-1][0], .0024)
WHOLE = True
for name, way, wide, off, i in SLIM: n, m = (11, 4) if LOW else (17, 6); g = slim_lock(way, wide, off, n, m); flat_piece(name, [[(p, spot_in(f"piece{i}", .5 + .16 * h, (1.506 - p[2]) / .128)) for p, h in r] for r in g], g[2][0][0][0] > g[2][-1][0][0], .0020)
for s, k, i in ((1, "L", 6), (-1, "R", 7)):
    n, m = (16, 3) if LOW else (26, 5); flat_piece(f"Hair_lock_long{k}", [[(p, spot_in(f"piece{i}", a, v)) for p, a, v in r] for r in side_points(s, n, m)], False, .0030, point=False)
WHOLE = False
def plait(way, wide, deep_, crossings, weight, outward, begin=.6):
    """A braid as one body with a wavy outline; its lobes are painted on it (paint_braid), because single strands turned into a tangle under the dark outline of the game. crossings: how many lobes lie on each side."""
    m = int(crossings * (6 if LOW else 9)) + 1; sides = 10 if LOW else 14; rings = []; at = []
    for i in range(m):
        t = i / (m - 1); c = way(t); d = (way(min(1, t + .02)) - way(max(0, t - .02))).normalized(); o = outward(c); out = (o - d * o.dot(d)).normalized(); a = d.cross(out).normalized(); q = crossings * t; row = []
        for g in np.linspace(0, math.tau, sides, False):
            p = math.cos(g); k = (.90 + .22 * math.sin(math.pi * float(lobe(math.copysign(1, p), q))) ** .8 * abs(p)) * min(1, begin + 3 * t); row.append(H(*(c + a * p * wide(t) * k + out * math.sin(g) * deep_(t) * min(1, begin + 3 * t)))); at.append(spot_in("braid", .5 + .5 * p, q / PLAITS))
        rings.append(row)
    global WHOLE
    old, WHOLE = WHOLE, True; first = len(V); loft(rings, "hair", weight, "HAIR"); one_light(first, "side"); WHOLE = old
    for i in range(first, len(V)): SPOT[i] = at[i - first] if i - first < len(at) else spot_in("braid", .5, 0 if i == first + len(at) else crossings / PLAITS)
through = lambda P: (lambda t, q=eased(P, 41): U(tuple(np.interp(t * 40, range(41), q[:, k]) for k in range(3))))
for s in (1, -1): plait(through([(s * .1040, .002, 1.4320), (s * .1105, .022, 1.4240), (s * .1110, .050, 1.4160), (s * .1010, .078, 1.4040), (s * .0850, .1000, 1.3950), (s * .0610, .1180, 1.3840), (s * .0360, .1285, 1.3700), (s * .0110, .1335, 1.3590)]), lambda t: .0160 - .0060 * min(1, 1.2 * t), lambda t: .0100 - .0020 * t, 7, HEADW, lambda c: U((c.x, c.y - .01, .10 * (c.z - 1.38))))
WHOLE = True; k0 = len(V); ball(H(0, .1350, 1.3560), tuple(q / BIG for q in (.0118, .0095, .0112)), "hair", HEADW, "HAIR", n=12, m=8); one_light(k0, "side"); WHOLE = False          # the knot where both braids meet
# fringe, sides, loose strands: each on its own bones
for name, _, points, wide, colour in LOOSE:
    if "braid" in name or not wide: continue
    thin = wide < .008; tie = there(follow(name, [H(*q) for q in CHAINS_[name]]), None); lock(points, wide, colour, .66 if thin else .30, tie, n=(17 if thin else 13) if LOW else 20, streak=.34, shine=.42 if "front" in name else .16, lie="side" if thin else None, shape=(lambda u: min(1, .5 + 2 * u) * (1 - max(0, (u - .55) / .45) ** 1.6)) if thin else clean, centre="axis" if thin else None)
# the two thin braids before her shoulders, each with a tie and a loose end
for s, k in ((1, "L"), (-1, "R")):
    pts = CHAINS_[f"Hair_braid{k}"]; tie = there(follow(f"Hair_braid{k}", [H(*q) for q in pts]), None); plait(through(pts[:7]), lambda t: .0155 - .0045 * t, lambda t: .0115 - .0035 * t, 4.5, tie, lambda c, s=s: U((s * .28, -.95, .1)), begin=.8)
    q6, q7, q8 = (np.array(q) for q in pts[6:9]); at = lambda t, a=0, b=0: tuple((q6 * (1 - t) ** 2 + 2 * t * (1 - t) * q7 + t * t * q8) + np.array((s * a, b, .5 * a)))          # the tail lies on the back half of the shoulder and falls over it
    WHOLE = True; tube([H(*at(t)) for t in (-.06, .02, .10)], .0068 / BIG, "deep", tie, "HAIR", 7); WHOLE = False
    for wide, colour, path in ((.0100, "hair", [at(.04), at(.28, .003, -.002), at(.55, .005, -.003), at(.78, .004, -.004), at(.94, .000, -.004)]), (.0085, "mid", [at(.04, 0, .003), at(.30, .007, .006), at(.58, .013, .008), at(.80, .017, .009), at(.90, .017, .010)]), (.0070, "hair", [at(.04, 0, -.003), at(.28, -.001, -.008), at(.52, -.003, -.011), at(.72, -.008, -.012), at(.86, -.015, -.012)])): lock(path, wide, colour, .62, tie, n=9 if LOW else 14, streak=.4, shine=.25, lie="side", centre="axis")
# the long hair
def on_mane(u, z, out=0):
    """Weights at a place of the long hair: the head at the top, further down the two nearest of seven chains and their two nearest pieces."""
    c = min(MANES - 1, max(0, (u - MU[0]) / (MU[1] - MU[0]))); i = min(MANES - 2, int(c)); x = c - i; t = float(np.interp(-z, [-q for q in MPZ], range(len(MPZ)))) - .5; j = max(0, min(len(MPZ) - 2, math.floor(t))); y = min(1, max(0, t - j)); n = min(j + 1, len(MPZ) - 2); h = step(1.330, 1.385, z); got = {"J_Bip_C_Head": h}
    for a, p in ((i, 1 - x), (i + 1, x)):
        for b, q in ((j, 1 - y), (n, y)): m = f"Hair_mane{a}_{b}"; got[m] = got.get(m, 0) + p * q * (1 - h)
    return best4(got)
def long_tie(us, zs, sides, n):
    """One weight for every ring of a long strand, so that it keeps its thickness."""
    w = [on_mane(u, z) for u, z in zip(us, zs)]; it = iter([q for q in w for _ in range(sides)] + [w[0], w[-1]]); f = lambda p: next(it); f.region = None; return f
def wall():
    """The long hair as one smooth sheet from the crown braid to the shoulder blades, widening backwards; below, its edge turns in under the curls that come out of it. Its inner side is a lighter peach."""
    us = np.linspace(-1, 1, 49 if LOW else 81); zs = [1.42, 1.40, 1.38, 1.36, 1.34, 1.32, 1.30, 1.28, 1.265, 1.25, 1.235, 1.22, 1.205, 1.19, 1.175, 1.16, 1.145, 1.13, 1.11, 1.09, 1.07, 1.05]; low = lambda u: 1.040 - .020 * math.cos(9 * u) + .075 * step(.45, .80, abs(u)); R, N = len(zs), len(us)
    dive = lambda z: -.018 * step(1.135, 1.075, z); at = lambda u, i, off: (lambda z: mane(u, z, off + dive(z)))(min(max(zs[i], low(u) + .004 * (R - 1 - i)), braid_z(u) + .006 - .001 * i) if i < R - 1 else low(u)); out = [at(u, i, 0) for i in range(R) for u in us]; ins = [at(u, i, -.009) for i in range(R) for u in us]; o = R * N; f = []; c = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]; c += ["hair", "peach"]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; c += ["mid"] * len(rim)
    ties_ = [on_mane(u, min(zs[i], braid_z(u))) for i in range(R) for u in us]; it = iter(ties_ + ties_); w = lambda p: next(it); w.region = None; k, first = len(C), len(V); add([H(*p) for p in out + ins], f, "mid", w, "HAIR"); C[k:] = c; K[k:] = ["INNER_HAIR" if q == "peach" else "HAIR" for q in c]; one_light(first, "side"); us_ = [u for i in range(R) for u in us]
    for i, p in enumerate(out + ins): LENGTH[first + i] = pinkness(p[0], p[2]) if i < o else 0; TONE[first + i] = .50 - .16 * step(1.30, 1.38, p[2]); SPOT.update({first + i: on_wall(us_[i], p[2])} if i < o else {})
wall()
# outer strands, their ways and ends read on the back view (BACK)
soft_root = lambda u: min(1, .02 + 2.3 * u) ** 1.2 * (1 - max(0, (u - .5) / .5) ** 1.5)          # a strand that comes out of the mass, pointed at both ends
def long_shape(u): return min(1, .50 + 1.8 * u) * (1 - max(0, (u - .52) / .48) ** 1.35)
def full_shape(u): return min(1, .50 + 1.8 * u) * (1 - max(0, (u - .66) / .34) ** 1.5)          # for the curls beside her arms, which would be hidden by the sleeves as thin points
def curl_shape(u): return min(1, .50 + 1.8 * u) * (1 - max(0, (u - .46) / .54) ** 1.10)          # broad to the middle of the curl, then evenly to a thin point
for i_, (u0, way, wide, colour, lift, swing) in enumerate(BACK):
    wide *= .96 - .22 * step(.35, .62, abs(u0))
    pts, us = back_way(u0, way, lift + (.005 if colour == "hair" else 0), swing); n = 28 if LOW else 38; q = flow(pts, n); shift = .018 * math.sin(7.7 * u0 + 1); short = len(way) < 7 and abs(u0) < .9
    lock(pts, wide, colour, .34, long_tie(list(flow([(u, 0, 0) for u in us], n)[:, 0]), [p[2] for p in q], 8, n), centre="axis", shape=curl_shape if abs(u0) < .75 else lambda u: curl_shape(u) * step(-.02, .30, u), n=n, streak=.40 + .06 * math.sin(9 * u0), shine=.12, lie="side", pink=lambda x, z, shift=shift: pinkness(x, z + shift))
def rooted(path, s, back=0, top=1.255):
    """The root lies on the long hair and begins as a point, so that a strand parts from it softly; half in and half out of it its outline was torn. Places of her left side, s: the side they are meant for; back: how far behind its first place the root begins, top: how high."""
    out = []; q = flow(path, 24); q = [tuple(q[k]) for k in range(0, 24) if q[k][2] < top][::2] + [path[-1]]
    for x, y, z in q:
        t = step(1.165, 1.235, z)
        y += back * t
        if t > 0: q = min((mane(s * u, z, .0075 - .0125 * step(max(1.255, top) - .030, max(1.255, top) - .004, z) * (top > 1.3)) for u in np.linspace(.35, 1, 80)), key=lambda q: abs(q[1] - y)); x, y = x + (abs(q[0]) - x) * t, y + (q[1] - y) * t
        out.append((x, y, z))
    return out
# at the sides the hair swings out in open loops and ends beside the arms
def side_strand(path, wide, colour, s, shine=.1, back=0, top=1.255, shape=soft_root):
    n = 28 if LOW else 36; path = [(s * x, y, z) for x, y, z in rooted(path, s, back, top)]; q = flow(path, n); lock(path, wide, colour, .42, long_tie([s * .92] * n, [p[2] for p in q], 8, n), centre="axis", shape=shape, n=n, streak=.38, shine=shine, lie="side")
# read on the left view of the sheet: they begin hidden under the crown braid and end in five separate curls, each with its own depth, end and height, none of them turned up far, or its tip stood beside her head like a horn when she bends
for s in (1, -1):
    side_strand([(.092, .100, 1.370), (.104, .112, 1.340), (.122, .131, 1.300), (.150, .161, 1.250), (.190, .206, 1.205), (.226, .240, 1.165), (.246, .258, 1.128), (.246, .254, 1.098), (.240, .241, 1.076), (.250, .242, 1.056), (.270, .254, 1.046)], .0200, "hair", s, top=1.372, shape=long_shape)
    side_strand([(.106, .076, 1.386), (.112, .088, 1.345), (.126, .106, 1.300), (.150, .140, 1.245), (.182, .178, 1.195), (.208, .208, 1.150), (.223, .225, 1.105), (.220, .221, 1.062), (.219, .217, 1.025), (.236, .226, 1.000), (.262, .240, .988)], .0215, "mid", s, top=1.388, shape=long_shape)
    side_strand([(.111, .054, 1.394), (.114, .060, 1.345), (.124, .076, 1.300), (.146, .110, 1.240), (.170, .144, 1.190), (.185, .168, 1.135), (.187, .178, 1.085), (.177, .163, 1.030), (.170, .156, .985), (.177, .166, .950), (.192, .184, .930)], .0210, "hair", s, back=.004, top=1.396, shape=long_shape)
    side_strand([(.111, .036, 1.398), (.113, .038, 1.345), (.121, .050, 1.300), (.140, .080, 1.250), (.166, .110, 1.205), (.194, .132, 1.165), (.212, .142, 1.128), (.218, .138, 1.096), (.230, .124, 1.076), (.252, .112, 1.058), (.284, .104, 1.056), (.314, .098, 1.076)], .0300, "mid", s, back=.004, top=1.400, shape=full_shape)
    side_strand([(.122, .078, 1.280), (.142, .096, 1.240), (.160, .116, 1.190), (.170, .132, 1.130), (.167, .137, 1.070), (.159, .131, 1.020), (.157, .134, .975), (.167, .150, .942), (.184, .172, .926)], .0180, "hair", s, back=.016, top=1.235, shape=lambda u: soft_root(u) * step(-.02, .30, u))
    side_strand([(.120, .094, 1.300), (.142, .114, 1.262), (.170, .138, 1.224), (.200, .158, 1.190), (.224, .180, 1.160), (.242, .198, 1.134), (.252, .208, 1.106)], .0190, "hair", s, back=.004, top=1.285)
    side_strand([(.116, .050, 1.340), (.134, .066, 1.292), (.158, .084, 1.250), (.182, .102, 1.212), (.200, .114, 1.178), (.216, .122, 1.150), (.240, .126, 1.132), (.268, .126, 1.134), (.290, .124, 1.152)], .0280, "mid", s, top=1.335, shape=lambda u: min(1, .02 + 2.3 * u) ** 1.2 * (1 - max(0, (u - .62) / .38) ** 1.5))          # one open curl beside each upper arm, as from the front
    side_strand([(.114, .052, 1.345), (.132, .072, 1.292), (.158, .098, 1.240), (.186, .124, 1.190), (.212, .138, 1.145), (.232, .138, 1.106), (.254, .132, 1.074), (.280, .124, 1.046), (.303, .118, 1.018), (.314, .116, .990), (.306, .118, .962)], .0270, "mid", s, back=.004, top=1.338, shape=full_shape)          # and one down to her elbow, pink from there on
# the lighter hair inside: beside the neck and, further down, beside the belt
for s in (1, -1):
    zp = [1.350, 1.320, 1.290, 1.260, 1.230, 1.205, 1.180, 1.160, 1.140]; up_ = np.linspace(.42, 1, 8 if LOW else 14); mf2 = lambda z, s=s: float(np.interp(z, (.98, 1.05, 1.12, 1.20, 1.28, 1.34), (.084, .078, .070, .058, .040, .028))) + (.016 * step(1.375, 1.340, z) * step(1.10, 1.20, z) if s < 0 else 0); inner = lambda u, z: (s * _mw(z) * (.93 - .22 * step(1.12, 1.0, z) - .09 * step(1.15, 1.23, z)) * math.sin(u * math.pi / 2), mf2(z) + (_mb(z) - .035 - mf2(z)) * (1 - math.sin(u * math.pi / 2)), z)
    row_u = up_ if s < 0 else up_[::-1]; grid = [[inner(u, z + .045 * abs(math.sin(9 * u)) * step(1.20, 1.14, z)) for u in row_u] for z in zp]; first = len(V); w_ = [on_mane(s * u, z) for z in zp for u in row_u]; it_ = iter(w_ + w_ + w_); tie = lambda p: next(it_); tie.region = None
    surface([[H(*p) for p in r] for r in grid], "peach", tie, lambda i, j: .55 + .20 * math.sin(23 * j) * step(0, .3, i) - .22 * step(.25, 0, i), "INNER_HAIR", thick=.004 / BIG); one_light(first, "inner"); LENGTH.update({k: step(1.06, .96, grid[(k - first) // len(up_) % len(zp)][0][2]) for k in range(first, len(V))})
    # Loose curls and not one slab: each swings out and in again (turn: to which side first, in metres), and they end at different heights.
    for x0, x1, y0, y1, end, wide, out, turn in ((.066, .120, .066, .090, 1.000, .0300, .030, .014), (.056, .134, .078, .108, .955, .0320, -.026, -.015), (.082, .158, .064, .104, .985, .0300, .034, .016), (.046, .100, .082, .092, 1.030, .0250, -.024, -.012), (.092, .178, .060, .108, 1.010, .0270, .032, -.014), (.074, .146, .072, .098, 1.055, .0250, .028, -.015), (.060, .112, .070, .084, .970, .0240, .026, .014)):
        y0 += 0 if s > 0 else .012; path = [(s * x0, y0 - .012, 1.352), (s * (x0 + .016), y0, 1.290), (s * (x0 + (x1 - x0) * .55 + turn * .5), y0 + (y1 - y0) * .4, 1.220), (s * (x0 + (x1 - x0) * .85 + turn), y0 + (y1 - y0) * .7, 1.160), (s * (x1 - turn * .4), y0 + (y1 - y0) * .9, 1.100), (s * (x1 - turn * 1.1), y1, max(1.050, end + .060)), (s * (x1 - turn * .5), y1 + .003, end + .028), (s * (x1 + out * .45), y1 + .006, end + .004), (s * (x1 + out), y1 + .004, end + .006)]; n = 17 if LOW else 25; q = flow(path, n)
        lock(path, wide, "peach", .30, long_tie([s * .93] * n, [p[2] for p in q], 8, n), centre="axis", shape=full_shape, n=n, streak=.42, shine=.16, lie="inner", pink=lambda x, z: step(1.05, .95, z))
# her ears stand free behind the hair of the temples
for s in (1, -1):
    C_ = U((s * .0850, .0110, 1.3730)); fw_ = U((s * .30, -1, 0)).normalized(); o_ = U((s * 1, .30, 0)).normalized(); up_ = U((0, .22, 1)).normalized()
    shell = lambda a, k, d: H(*(C_ + fw_ * math.cos(a) * k * (.0125 + .0030 * math.sin(a)) + up_ * math.sin(a) * k * .0255 + o_ * d))
    WHOLE = True; surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.010), (.92, -.004), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .10, "SKIN"); WHOLE = False
# the flower at her right temple: five pointed petals round a gold heart
FC, FO = U((-.1195, .0070, 1.4460)), U((-.78, -.62, .10)).normalized(); fa = FO.cross(U((0, 0, 1))).normalized(); fb = fa.cross(FO).normalized()
@whole
def blossom():
    wide_ = lambda t: _c(t, (0, .12, .30, .50, .70, .88, 1), (.0032, .0052, .0100, .0128, .0104, .0046, .0004))
    first = len(V)
    for i in range(5):
        a = math.radians((100, 32, -43, -119, 173)[i]); long_ = (.0470, .0470, .0440, .0420, .0420)[i]; r = -fa * math.cos(a) + fb * math.sin(a); s = FO.cross(r).normalized(); g = []; at = lambda t, o=0: FC + r * long_ * t + FO * (.0040 + .0110 * math.sin(1.9 * t) - .0020 * t + .0012 * (i % 2) + o)
        for t in np.linspace(.04, 1, 7 if LOW else 11): h = wide_(t); g.append([H(*q) for q in (at(t) - s * h + FO * h * .34, at(t) - s * h * .55 + FO * h * .10, at(t), at(t) + s * h * .55 + FO * h * .10, at(t) + s * h + FO * h * .34)])
        surface(g, "petal", HEADW, lambda i, j: .92 - .62 * step(.30, 0, i) - .42 * g_(j, .5, .13) * step(.92, .5, i), thick=.0020 / BIG)
    one_light(first, "petal")
    k0 = len(V); n = 15; loft([[H(*(FC + (fa * math.cos(a) + fb * math.sin(a)) * r * (1 + .22 * math.cos(5 * a)) + FO * d)) for a in np.linspace(0, math.tau, n, False)] for r, d in ((.0078, .0040), (.0080, .0080), (.0050, .0105), (.0020, .0112))], "gold", HEADW)          # the gold heart, a small star
    for i in range(4):
        for q in range(n): TONE[k0 + i * n + q] = (.45, .95, .70, .98)[i]
    one_light(k0, "petal")
blossom()
LIGHTS[LOW] = (len(V), dict(SMOOTHED))
