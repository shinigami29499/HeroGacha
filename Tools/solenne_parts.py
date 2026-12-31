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
    return .55 - f * (.50 * g_(x, 0, .0045) * step(1.072, 1.095, z) * step(1.150, 1.125, z) + .26 * g_(abs(x), .012 + .30 * max(0, z - 1.10), .010) * step(1.09, 1.11, z) * step(1.18, 1.14, z) + .26 * g_(z, 1.243, .006) * step(.02, .05, abs(x)) * step(.10, .07, abs(x))) - .34 * step(1.248, 1.262, z) - (1 - f) * (.26 * g_(abs(a), math.pi, .10) * step(1.22, 1.17, z) + .12 * g_(abs(a), 2.35, .22) * g_(z, 1.165, .03)) - .30 * g_(abs(a), 1.35, .20) * g_(z, 1.13, .040)
surface([[around(z, a) for a in ANGLES] for z in ZV], "skin", trunk, skin_light, "SKIN")
hips_ = there(pelvis, "trunk"); ZH = np.r_[np.arange(.965, .765, -.014 if LOW else -.009), .757, .750]
surface([[around(z, a) for a in ANGLES] for z in ZH], "skin", hips_, lambda i, j: .58 - .25 * g_(abs(math.sin(j * math.tau)), 0, .16) * step(.5, .9, i), "SKIN")
# under the skirt short white cloth, never to be seen while she stands; it keeps her decent in kicks and falls
def brief(a, t, off): c = math.cos(a); low = float(np.interp(abs(turned(a)), (0, .22, .42, .62, 1.2, 1.7, 2.4, math.pi), (.752, .765, .830, .905, .918, .905, .800, .752))); return around(.955 + (low - .955) * t, a, off)
surface([[brief(a, t, o) for a in ANGLES] for t, o in ((0, -.003), (0, .0022), (.25, .0024), (.5, .0026), (.75, .0026), (.97, .0024), (1, -.003))], "white", hips_, lambda i, j: .46)

# ---------------------------------------------------------------- the top of the dress: two pieces that hang from the rosettes, cross under the breast and are gathered in the belt; back and sides stay bare
TOPZ = (1.028, 1.036, 1.044, 1.054, 1.066, 1.080, 1.096, 1.112, 1.128, 1.142, 1.155, 1.165, 1.1735)
def inner(s, z): return _c(z, (1.028, 1.050, 1.080, 1.112, 1.140, 1.160, 1.1735), (-.040 if s > 0 else -.030, -.024 if s > 0 else -.018, .0005, .0225, .0425, .0575, .0660))
def outer(z): return _c(z, (1.028, 1.044, 1.060, 1.080, 1.100, 1.120, 1.140, 1.160, 1.1735), (.024, .012, -.006, -.029, -.042, -.050, -.0545, -.0575, -.0600))
def bodice(s, u, z, off=0):
    """u: 0 at the edge of the neck opening, 1 at the bare side."""
    a0, a1 = angle(inner(s, z), z), angle_y(outer(z), z)
    if z > 1.15: a1 = a1 + (angle(.0880, z) - a1) * step(1.150, 1.170, z)
    puff = .0075 * g_(z, 1.050, .012); fold_ = .0011 * math.cos(math.tau * 5.5 * u) * (step(1.13, 1.16, z) + step(1.075, 1.045, z)); p = around(z, a0 + (a1 - a0) * u, .0042 + puff + fold_ + (.0022 if s > 0 else 0) * step(1.085, 1.06, z) + off); return Vector((p.x * s if a0 >= 0 or s > 0 else -p.x, p.y, p.z))
def bodice_light(s, u, z):
    x = u; down = (1.1735 - z) / .145; ray = .5 + .5 * math.cos(math.tau * (4.2 * u + .15 + .6 * (1 - down) * (u - .4)))
    return .80 - .66 * step(1.098, 1.074, z + .010 * math.cos(math.tau * 2.3 * u)) + .34 * ray ** 2 * step(1.09, 1.06, z) - .38 * (ray ** 6) * step(1.115, 1.165, z) - .26 * step(.80, 1, u) - .16 * g_(z, 1.034, .008) + .10 * g_(u, .35, .2) * g_(z, 1.125, .025)
NU = 14 if LOW else 26
for s in (-1, 1):                                        # her left piece lies over the right one
    zs = np.interp(np.linspace(0, 1, 15 if LOW else 26), np.linspace(0, 1, len(TOPZ)), TOPZ)[::-1]; us = np.linspace(0, 1, NU)
    surface([[bodice(s, u, z) for u in us] for z in zs], "white", trunk, lambda i, j, s=s: bodice_light(s, j, float(np.interp(i, np.linspace(0, 1, len(zs)), zs))), thick=.0040)
    line([bodice(s, 0, z, .0002) for z in zs[1:]], .0009, "line", trunk, sides=3); line([bodice(s, 1, z, .0002) for z in zs[1:-3]], .0009, "line", trunk, sides=3)
    for u0, u1 in ((.18, .10), (.42, .34), (.66, .62), (.86, .90)): line([bodice(s, u0 + (u1 - u0) * t, 1.166 - .030 * t, .0006 - .0012 * t) for t in np.linspace(0, 1, 5)], .0006, "line", trunk, sides=3)          # gathered at the rosette
on_front = lambda x, y, off=0: front(x, y, off)
# straps from the choker, crossed in front, to a rosette on each side
def bar(pts, r, over=0, weight=trunk):
    ribbon(on_front, smooth(pts, 3), r, "gold", weight, up=.0050 + over, thick=.0050, light=lambda t: .48 + .24 * math.sin(7 * t)); ribbon(on_front, smooth(pts, 3), r * .30, "carve", weight, up=.0056 + over, thick=.003)
for s in (1, -1): bar([(s * .0365, 1.2635), (s * .019, 1.2480), (0, 1.2325), (-s * .030, 1.2080), (-s * .068, 1.1755)], .0031, .0026 if s > 0 else 0)
@whole
def rosette(s):
    c = lambda x, y, off=0: front(s * .0765 + x, 1.1670 + y, off); n = 18; rings = [[c(math.cos(q) * r * .0172 * (1 + .05 * math.cos(9 * q)), math.sin(q) * r * .0135 * (1 + .05 * math.cos(9 * q)), h) for q in np.linspace(0, math.tau, n, False)] for r, h in ((.95, .002), (1, .0065), (.86, .0100), (.66, .0092), (.52, .0116), (.25, .0132))]
    first = len(V); loft(rings, "gold", trunk)
    for i in range(6):
        for q in range(n): TONE[first + i * n + q] = (.20, .42, .78, .22, .70, .92)[i] + .16 * math.cos(math.tau * q / n - 1.9)
    for i in range(7): q = math.tau * i / 7; ribbon(c, [(math.cos(q) * .0066, math.sin(q) * .0050), (math.cos(q + .5) * .0135, math.sin(q + .5) * .0105)], .0011, "carve", trunk, up=.0118, thick=.003)
for s in (1, -1): rosette(s)
# the pendant under the crossing: a small lily
WHOLE = True
for pts, r in (([(0, 1.229), (0, 1.214)], .0046), ([(0, 1.214), (0, 1.2025)], .0062)): ribbon(on_front, pts, r, "gold", trunk, up=.0095, thick=.005)
for s in (1, -1): ribbon(on_front, smooth([(0, 1.2145), (s * .0065, 1.2130), (s * .0125, 1.2085), (s * .0155, 1.2040)], 3), .0030, "gold", trunk, up=.0088, thick=.005); ribbon(on_front, smooth([(0, 1.2055), (s * .0050, 1.2070), (s * .0105, 1.2045)], 2), .0016, "carve", trunk, up=.0098, thick=.003)
p = front(0, 1.1970, .0065); ball(p, (.0032, .0030, .0046), "gold", trunk, n=8, m=6); WHOLE = False
# choker: a broad gold band, a little higher behind
def neck(t, a, off=0):
    """t: from the lower edge (0) to the upper (1)."""
    b = (1 - math.cos(a)) / 2; rx, f, k = .0385 - .0065 * t + off, -.0285 + .0010 * t - off, .0445 - .0030 * t + off; return T(math.sin(a) * rx, (f + k) / 2 - math.cos(a) * (k - f) / 2, 1.2525 + .0185 * b + (.0325 - .002 * b) * t)
AN = np.linspace(0, math.tau, 26 if LOW else 40, False)
surface([[neck(t, a, o) for a in AN] for t, o in ((0, -.005), (0, 0), (.12, .0016), (.5, .0020), (.88, .0016), (1, 0), (1, -.005))], "gold", trunk, lambda i, j: metal(j * math.tau) - .08 * abs(2 * i - 1))
for t in (.03, .97): line([neck(t, a, .0008) for a in AN], .0013, "carve", trunk, closed=True)

# ---------------------------------------------------------------- the belt: broad, engraved, with a point below in the middle
def belt(a, t, off=0):
    """t: from the lower edge (0) to the upper (1)."""
    x = abs(turned(a)); lo = float(np.interp(x, (0, .10, .30, .8, 1.5, math.pi), (.9465, .953, .9575, .9665, .9715, .972))); hi = float(np.interp(x, (0, .16, .34, .8, 1.5, math.pi), (1.0385, 1.0375, 1.0335, 1.0325, 1.034, 1.034))); z = lo + (hi - lo) * t
    w, f, b = _c(z, (.945, .972, .985, 1.00, 1.02, 1.04), (.0985, .0945, .0905, .0880, .0880, .0915)), _c(z, (.945, .97, 1.00, 1.02, 1.04), (-.1070, -.1040, -.1035, -.1060, -.1110)), _c(z, (.945, .97, 1.00, 1.04), (.0620, .0550, .0520, .0530))
    s, c = math.sin(a), math.cos(a); return T(math.copysign(abs(s) ** ROUNDED, s) * (w + off), (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off), z)
def belt_light(i, j): a = turned(j * math.tau); return .36 + .34 * g_(a, 0, .34) + .24 * bright(a, .02, .13) + .20 * g_(abs(a), .62, .14) + .44 * bright(abs(a), 1.28, .13) - .20 * g_(abs(a), .95, .12) + .24 * bright(abs(a), 2.6, .25) + .10 * math.sin(17 * a) - .12 * (2 * i - 1)
surface([[belt(a, t, o) for a in ANGLES] for t, o in ((0, -.008), (0, 0), (.08, .0012), (.3, .0014), (.5, .0014), (.7, .0014), (.92, .0012), (1, 0), (1, -.008))], "gold", trunk, belt_light)
on_belt = lambda x, y, off=0: belt(x, y, off)            # x: the angle, y: from the lower to the upper edge
for t in (.045, .955): line([on_belt(a, t, .0010) for a in ANGLES], .0017, "carve", trunk, closed=True)
for t in (.12, .88): line([on_belt(a, t, .0010) for a in ANGLES], .0007, "carve", trunk, sides=3, closed=True)
cut_ = dict(colour="carve", weight=trunk, up=.0022, thick=.003)
for k in (1, .80): ribbon(on_belt, [(.43 * k, .5), (0, .5 + .43 * k), (-.43 * k, .5), (0, .5 - .43 * k)], .0095 if k == 1 else .006, closed=True, **cut_)
scroll = lambda cx, cy, r, turns, dir_=1, n=13: [(cx + dir_ * .012 * r * (1 - .72 * t) * math.cos(math.tau * turns * t), cy + .0135 * r * (1 - .72 * t) * math.sin(math.tau * turns * t)) for t in np.linspace(0, 1, n)]
for s in (1, -1):
    ribbon(on_belt, [(s * .43, .5), (s * .66, .86), (s * .90, .5), (s * .66, .14)], .008, closed=True, **cut_)
    for x_, y_ in ((.66, .5), (.30, .78), (.30, .22)): ribbon(on_belt, scroll(s * x_, y_, 10 if x_ == .66 else 7, 1.6, s), .006, **cut_)
    ribbon(on_belt, scroll(s * 1.28, .5, 19, 2.3, s, 24), .007, **cut_)
    for y_ in (.16, .84): ribbon(on_belt, [(s * (1.02 + .52 * t), y_ + .06 * math.sin(math.tau * 1.5 * t)) for t in np.linspace(0, 1, 9)], .006, **cut_)
ribbon(on_belt, smooth([(-.13, .5), (0, .66), (.13, .5), (0, .34), (-.13, .5)], 3), .006, **cut_)
for q in range(4): c_, n_ = math.cos(math.tau * q / 4), math.sin(math.tau * q / 4); ribbon(on_belt, [(.05 * c_, .5 + .07 * n_), (.17 * c_, .5 + .22 * n_)], .006, **cut_)

# ---------------------------------------------------------------- legs and feet, bare
LEG = [(.066, .0550, .0275, -.012, .0620), (.085, .0550, .0265, -.012, .0595), (.100, .0550, .0245, -.0085, .0550), (.115, .0553, .0240, -.0045, .0530), (.130, .0555, .0248, -.0010, .0525), (.150, .0570, .0232, .0, .0525), (.170, .0585, .0226, .0002, .0530), (.200, .0610, .0240, .0004, .0570), (.230, .0630, .0275, -.0005, .0625), (.260, .0665, .0315, -.0030, .0675), (.290, .0690, .0360, -.0060, .0720), (.320, .0692, .0400, -.0085, .0755),
       (.350, .0692, .0428, -.0110, .0770), (.380, .0697, .0435, -.0145, .0755), (.405, .0705, .0425, -.0190, .0700), (.425, .0705, .0418, -.0235, .0630), (.445, .0690, .0412, -.0300, .0560), (.465, .0655, .0408, -.0375, .0500), (.485, .0635, .0408, -.0410, .0465), (.505, .0632, .0415, -.0422, .0455), (.530, .0650, .0440, -.0450, .0470), (.560, .0685, .0480, -.0500, .0500), (.600, .0735, .0530, -.0590, .0550), (.640, .0765, .0555, -.0680, .0600), (.680, .0770, .0578, -.0745, .0650), (.720, .0765, .0592, -.0790, .0700), (.760, .0740, .0605, -.0815, .0760), (.790, .0700, .0600, -.0825, .0800)]
def limb(s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    x, r, f, b = (_c(z, [q[0] for q in LEG], [q[k] for q in LEG]) for k in (1, 2, 3, 4)); n, c = math.sin(a), math.cos(a); e = .94; return L(s * (x + math.copysign(abs(n) ** e, n) * (r + off)), (f + b) / 2 - math.copysign(abs(c) ** e, c) * ((b - f) / 2 + off), z)
N_ = 22 if LOW else 32; AL = np.linspace(-math.pi, math.pi, N_, False)
# the foot: distance along it, half width, sole, top. It stands on the sole of the sandal.
FOOT = [(.0660, .0150, .040, .062), (.0610, .0235, .0365, .082), (.0500, .0268, .0350, .096), (.0340, .0275, .0338, .102), (.0160, .0272, .0325, .106), (.0000, .0270, .0305, .1075), (-.0130, .0272, .0285, .0965), (-.0260, .0290, .0265, .0825), (-.0400, .0318, .0235, .0690), (-.0540, .0342, .0205, .0590), (-.0680, .0355, .0165, .0520), (-.0780, .0350, .0145, .0485), (-.0860, .0335, .0145, .0440)]
YF = [-q[0] for q in FOOT]; AF = np.linspace(-math.pi, math.pi, 20 if LOW else 28, False)
def foot(s, d, a, off=0):
    r, z0, z1 = (float(np.interp(-d, YF, [q[k] for q in FOOT])) for k in (1, 2, 3)); c, h = (z0 + z1) / 2, (z1 - z0) / 2; m_ = lambda v: math.copysign(abs(v) ** .84, v)
    return L(s * (.0550 + .0005 * step(0, -.07, d) + m_(math.sin(a)) * (r + off)), d, c + m_(math.cos(a)) * (h + off))          # a = 0 is the top, positive to the outside
TOES = ((-.0215, -.0800, -.1125, .0128), (-.0025, -.0810, -.1095, .0092), (.0108, -.0800, -.1055, .0086), (.0220, -.0770, -.1000, .0078), (.0308, -.0720, -.0935, .0068))          # middle aside of the foot, root, tip, radius
def sole_edge(s, d): r = float(np.interp(-d, YF + [.095, .108, .116], [q[1] for q in FOOT] + [.0345, .0270, .0120])); return max(r, .024 if d < .06 else 0) + .0038
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg"); ZL = np.r_[np.linspace(.785, .54, 11 if LOW else 17), np.linspace(.522, .39, 9 if LOW else 14), np.linspace(.365, .070, 13 if LOW else 22)]
    surface([[limb(s, z, a, -.012 * step(.750, .785, z)) for a in AL] for z in ZL], "skin", w, lambda i, j: (lambda z, a: .56 - .44 * g_(z, .447, .014) * g_(a, 0, .60) + .10 * g_(z, .475, .016) * g_(a, 0, .5) - .24 * g_(z, .470, .035) * g_(abs(a), .95, .20) - .34 * step(-.2, -.8, math.cos(a)) - .22 * step(.45, .95, -math.sin(a)) - .20 * step(.70, .76, z))(float(np.interp(i, np.linspace(0, 1, len(ZL)), ZL)), turned(j * math.tau - math.pi)), "SKIN")
    fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.040, -.085, p[1])), "leg")
    DS = [q[0] for q in FOOT] if LOW else list(np.interp(np.linspace(0, 1, 22), np.linspace(0, 1, len(FOOT)), [q[0] for q in FOOT]))
    surface([[foot(s, d, a) for a in AF] for d in DS], "skin", fw, lambda i, j: .56 - .30 * max(0, -math.cos(turned(j * math.tau - math.pi))) - .34 * step(.24, .04, i), "SKIN")
    for x, d0, d1, r in TOES:
        n, m_ = (8, 6) if LOW else (10, 8); q = []
        for t in np.linspace(0, 1, m_): e = math.sqrt(max(.03, 1 - max(0, (t - .55) / .45) ** 2)); d = d0 + .012 + (d1 - d0 - .012) * t; h = .0135 + r * .95 + .0090 * (1 - t) ** 1.5; q.append([L(s * (.0550 + x + math.cos(b) * r * e), d, h + math.sin(b) * r * .98 * e) for b in np.linspace(0, math.tau, n, False)])
        WHOLE = True; surface(q, "skin", fw, lambda i, j: .56 - .50 * abs(math.cos(math.tau * j)) ** 3 - .22 * max(0, -math.sin(math.tau * j)), "SKIN"); WHOLE = False
    # ---- the sandal: a flat sole with a low heel
    def sole(ds, z0, z1):
        way = [(e * sole_edge(s, d), d) for e, q in ((1, ds), (-1, ds[::-1])) for d in q]; surface([[L(s * (.0550 + x * k_), d + (.002 * (1 - t) if d < -.10 else 0), z0(d) + (z1(d) - z0(d)) * t) for x, d in way] for t, k_ in ((0, .95), (.3, 1), (.86, 1), (1, .97))], "sole", fw, lambda i, j: .22 + .52 * step(.2, .7, i))
    top_ = lambda d: float(np.interp(-d, (-.068, -.03, .0, .03, .055, .116), (.0385, .0345, .0310, .0262, .0205, .0145)))
    sole([-.118, -.114, -.106, -.094, -.080, -.064, -.046, -.028, -.010, .008, .024, .040, .054, .064, .0695], lambda d: float(np.interp(-d, (-.07, -.012, .012, .045, .090, .118), (.022, .0205, .0165, .0035, .0010, .0085))), top_)
    sole([.0130, .0165, .028, .042, .055, .064, .0695], lambda d: .0010, lambda d: .0290)
    # ---- straps: a band under the knee, one over the ankle, crossed ones between them, a broad one over the toes and one round the heel
    on = lambda a, z, off=0, s=s: limb(s, z, a, off); face_ = lambda a: metal(a * 1.05)
    hoop(on, .2575, .2885, .0032, shin, N_, dip=lambda a: .0050 * (1 - math.cos(a)) / 2, light=face_); hoop(on, .1455, .1690, .0030, shin, N_, dip=lambda a: -.0360 * ((1 - math.cos(a)) / 2) ** 1.2, light=face_)
    def strap(pts, wide, tie, over=0):
        """pts: (angle, height) on the leg."""
        q = np.array(smooth(pts, 3), float); g = []; n = len(q)
        for i in range(n):
            d = q[min(i + 1, n - 1)] - q[max(i - 1, 0)]; d = d * (.030, 1); d /= np.linalg.norm(d); a, z = q[i]; g.append([on(a - d[1] * wide * h / .030, z + d[0] * wide * h, .0026 + over) for h in (-1, 0, 1)])
        surface(g, "gold", tie, lambda i, j: .44 + .40 * g_(i, .5, .13) - .16 * abs(2 * j - 1), thick=.0034)
        for h in (0, 2): line([r[h] for r in g], .0006, "carve", tie, sides=3)
    for q in (1, -1): strap([(q * 2.35, .2620), (q * 1.57, .2510), (q * 1.05, .2450), (q * .52, .2300), (0, .2120), (-q * .52, .1985), (-q * 1.05, .1880), (-q * 1.57, .1820), (-q * 2.15, .1660), (-q * 2.60, .1470)], .0050, shin, .0024 if q > 0 else 0)
    ankle = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"J_Bip_{k}_Foot": t})(step(.150, .100, p[2])), "leg")
    along_ = lambda q, a, d: foot(s, d, q * a, .0024)
    for q in (1, -1):                                    # the second crossing lies where the leg goes over into the foot; its ends run down to the sole
        path = [on(q * 2.2, .1240, .0030), on(q * 1.55, .1270, .0032), on(q * .80, .1190, .0036), on(0, .1075, .0048 + (.0022 if q > 0 else 0)), foot(s, -.0150, -q * .62, .0036), foot(s, -.0150, -q * 1.15, .0030), foot(s, -.0120, -q * 1.75, .0030), foot(s, -.0085, -q * 2.15, .0026)]
        P_ = [U(p) for p in eased(path, 17)]; mid = L(s * .055, .024, .075); g = []
        for i, p in enumerate(P_): t_ = (P_[min(i + 1, 16)] - P_[max(i - 1, 0)]).normalized(); o = p - mid; o = (o - t_ * o.dot(t_)).normalized(); a = t_.cross(o); g.append([p - a * .0050, p + o * .0008, p + a * .0050])
        surface(g, "gold", ankle, lambda i, j: .44 + .40 * g_(i, .42, .10) - .16 * abs(2 * j - 1), thick=.0034)
        for h in (0, 2): line([r[h] for r in g], .0006, "carve", ankle, sides=3)
    AT = np.linspace(-2.25, 2.25, 15 if LOW else 23); band = lambda a, h: foot(s, -.0665 + .0050 * abs(a) ** 1.5 + h * (.0115 + .0020 * abs(a)), a, .0032)
    surface([[band(a, h) for a in AT] for h in (-1, 0, 1)], "gold", fw, lambda i, j: .36 + .62 * bright(2 * j - 1, .02, .17, .05) - .14 * bright(abs(2 * j - 1), .42, .08, .05) + .34 * bright(abs(2 * j - 1), .62, .05, .04), thick=.0040)
    for h in (-1, 1): line([band(a, h) for a in AT], .0010, "carve", fw)
    back_ = there(rigid(f"J_Bip_{k}_Foot"), "leg")
    surface([[on(math.pi + h * .26, z, .0030) for h in (-1, 0, 1)] for z in (.1220, .110, .100, .090, .083)], "gold", ankle, lambda i, j: .40, thick=.0034)
    for q in (1, -1):                                    # it forks round the bare heel down to the sole
        path = [L(s * (.0550 + q * x), y, z) for x, y, z in ((0, .0640, .0860), (.0100, .0625, .0830), (.0195, .0565, .0720), (.0265, .0460, .0580), (.0300, .0350, .0460), (.0308, .0270, .0360), (.0305, .0240, .0310))]; P_ = [U(p) for p in eased(path, 15)]; mid = L(s * .055, .030, .060); g = []
        for i, p in enumerate(P_): t_ = (P_[min(i + 1, 14)] - P_[max(i - 1, 0)]).normalized(); o = p - mid; o = (o - t_ * o.dot(t_)).normalized(); a = t_.cross(o); g.append([p - a * .0044, p + o * .0006, p + a * .0044])
        surface(g, "gold", back_, lambda i, j: .52 - .16 * abs(2 * j - 1), thick=.0034)
        for h in (0, 2): line([r[h] for r in g], .0006, "carve", back_, sides=3)
# the engraved band on her left thigh
thigh = lambda a, z, off=0: limb(1, z, a, off); hoop(thigh, .6565, .6925, .0036, leg(1), N_ + 8, .0016, light=lambda a: metal(a) * .9 + .08)
on_thigh = lambda x, y, off=0: thigh(x / .058, .6745 + y, .0036 + off)
for i in range(-5, 6): ribbon(on_thigh, [(.0175 * i + .0068 * (1 - .75 * t) * math.cos(8.5 * t + i), .0085 * (1 - .75 * t) * math.sin(8.5 * t + i)) for t in np.linspace(0, 1, 9)], .0010, "carve", leg(1), up=.0022, thick=.003)

# ---------------------------------------------------------------- the skirt
US = np.linspace(0, 1, CHAINS); on_chains = hang("Skirt", US, ROWS); vs_ = np.r_[0, .02, .06, np.linspace(.11, 1, 12 if LOW else 22)]
z_ = lambda u, v: CTOP + (hem(u) - CTOP) * v
def tie_skirt(u, v, p):
    own = step(.03, .13, v); got = {b: x * (1 - own) for b, x in pelvis(p).items()} if own < 1 else {}
    for b, x in on_chains(u, v).items(): got[b] = got.get(b, 0) + x * own
    return best4(got)
FRONTU = lambda x, z: 1 - (x - _c(z, EZ, FROX)) / -.6
def skirt_light(u, v):
    x, y, z = skirt(u, z_(u, v)); up = .84 + .06 * math.cos(math.tau * 9 * u + .6) * min(1, v * 1.8) - .62 * pleat(u, .004 + .034 * v) * step(.16, .55, v) - .95 * wedge(u, z)
    up -= .30 * step(.085, .01, v) + .30 * (.5 + .5 * math.cos(math.tau * 21 * u + 1)) ** 3 * step(.30, .04, v)          # gathered under the belt
    side_ = step(.80, 1.0, abs(x) / _wide(z)); up -= .34 * side_          # the sides turn away from the light
    if y < 0: up -= .34 * step(.030 + .25 * max(0, z - .775), .012, abs(x + .012)) * step(.765, .790, z) * step(.905, .860, z) + .26 * g_(x, -.128, .016) * step(.86, .70, z) * step(.42, .56, z)          # the hollow in the middle of the front and the one beside it
    if u > .9 and z < .47: q = _c(z, (.12, .198, .316, .378, .457), (-.262, -.228, -.189, -.138, -.066)); up += .20 * step(q - .001, q + .003, x) - .55 * step(q - .030, q - .004, x) * (x < q)          # the cloth turned over along the front edge
    return up
cloth(lambda u, v: G(*skirt(u, z_(u, v))), vs_, 88 if LOW else 150, .0040, tie_skirt, "white", "lining", small_skirt, .0045, "white", tuple(G(0, .01, .60)), light=skirt_light, under=lambda u, v: .50 - .26 * math.cos(math.tau * 9 * u + .6) * v - .30 * step(.25, 0, v))
def own_tie(u0, way):
    """Weights of a drawn line on the skirt: those of the cloth under it."""
    it = iter(way); f = lambda p: tie_skirt(*next(it), p); f.region = small_skirt; return f
def drawn(us, vs, r=.0009, off=.0008, colour="line"):
    pts = [(u, v) for u, v in zip(us, vs)]; P_ = [G(*skirt(u, z_(u, v), off)) for u, v in pts]; k = 3; ties_ = [q for q in pts for _ in range(k)] + [pts[0], pts[-1]]; line(P_, r, colour, own_tie(0, ties_), sides=k)
for u, d in PLEATS: drawn([u - .002 * d] * 12, np.linspace({.108: .55, .574: .55}.get(u, .62), .99, 12), .0010, .0012)
zf = np.linspace(.455, .200, 9); drawn([1 - (_c(z, EZ, FROX) - _c(z, (.12, .198, .316, .378, .457), (-.262, -.228, -.189, -.138, -.066))) / .78 for z in zf], [(CTOP - z) / (CTOP - .13) for z in zf], .0010)
for e in (0, 1): drawn([e] * 14, np.linspace(.12, .995, 14), .0011, .0002)
drawn(np.linspace(0, 1, 90 if not LOW else 60), [.998] * (90 if not LOW else 60), .0011, .0002)

# ---------------------------------------------------------------- arms: bare to the band, the sleeve over the forearm, the hand of the common body
def around_arm(s, x, a, off=0):
    """a: 0 is behind, a quarter turn is up (the outside, once the arm hangs). x: how far from the middle, the arm straight."""
    r = _c(x, (.055, .080, .100, .118, .135, .150, .170, .190, .220, .260, .290, .310, .335, .360, .400, .440, .470, .500), (.0340, .0365, .0380, .0378, .0355, .0332, .0308, .0296, .0288, .0276, .0264, .0258, .0270, .0270, .0252, .0226, .0206, .0202))
    up, back_ = math.sin(a), math.cos(a); r += .0022 * g_(x, .122, .022) * max(0, up); z0 = _c(x, (.055, .085, .11, .15), (1.191, 1.199, 1.201, 1.195)); return A(s * x, _c(x, (.09, .19, .30, .40, .47), (.021, .0275, .0250, .0200, .0185)) + (r + off) * back_, z0 + (r + off) * up)
HOLES = np.linspace(0, math.tau, 20 if LOW else 28, False); XS = np.r_[.055, .068, .080, .090, .100, .110, .120, .130, .140, .152, .165, .180, .200, .222, .244, .264, .282, .297, .310, .323, .338, .360, .385, .410, .435, .455, .470, .478]
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); fore = there(rigid(f"J_Bip_{k}_LowerArm"), "arm"); on_arm_ = lambda a, x, off=0, s=s: around_arm(s, x, a + math.pi / 2, off)
    surface([[around_arm(s, x, a) for a in HOLES] for x in XS], "skin", w, lambda i, j: .60 + .12 * math.sin(j * math.tau) - .14 * max(0, -math.sin(j * math.tau)) - .16 * g_(float(np.interp(i, np.linspace(0, 1, len(XS)), XS)), .310, .02) * max(0, -math.cos(j * math.tau)), "SKIN")
    hoop(on_arm_, .1680, .2070, .0030, w, 24 if LOW else 34, .0015); hoop(on_arm_, .4500, .5030, .0040, fore, 24 if LOW else 34, .0015)
    # the sleeve: one closed ring of cloth out of the band. Where the arm lies behind it, it has the colour of skin through thin cloth (TIPS), because the shader of the game cannot draw cloth that is seen through.
    M_ = 45 if LOW else 81; RV = np.r_[0, .03, np.linspace(.10, 1, 11 if LOW else 18)]; ring_us = np.linspace(0, 1, M_, False); first = len(V); on_sleeve = lambda u, v: None
    def tie_sleeve(u, v):
        c = (u % 1) * FALLS; i = int(c) % FALLS; x = c - int(c); x = x * x * (3 - 2 * x); t = max(0, (v - .04) / .92) * (FROWS - 1) ; r = min(FROWS - 1, int(max(0, t - .35))); y = min(1, max(0, t - .35 - r)); n = min(r + 1, FROWS - 1); own = step(.02, .16, v); got = {f"J_Bip_{k}_UpperArm": 1 - own}
        for a, p in ((i, 1 - x), ((i + 1) % FALLS, x)):
            for b, q in ((r, 1 - y), (n, y)): m = f"Cloth_Sleeve{k}_{a}_{b}"; got[m] = got.get(m, 0) + p * q * own
        return best4(got)
    outside = [[SV(s, turned_back(s, hung(u, v, .0012))) for u in ring_us] for v in RV]; inside = [[SV(s, turned_back(s, hung(u, v, -.0012))) for u in ring_us] for v in RV]; flat = [(u, v) for v in RV for u in ring_us]; n = M_; o = n * len(RV); F_ = []
    for a in range(len(RV) - 1):
        for b in range(n): q = (a * n + b, a * n + (b + 1) % n, (a + 1) * n + (b + 1) % n, (a + 1) * n + b); F_ += [q, tuple(o + c for c in reversed(q))]
    last = (len(RV) - 1) * n; F_ += [(last + b, last + (b + 1) % n, o + last + (b + 1) % n, o + last + b) for b in range(n)] + [(b, o + b, o + (b + 1) % n, (b + 1) % n) for b in range(n)]
    ways = iter([tie_sleeve(u, v) for u, v in flat + flat]); tie = lambda p: next(ways); tie.region = small_sleeve; add([p for r in outside for p in r] + [p for r in inside for p in r], F_, "veil", tie)
    ax = np.array([math.cos(LOWERED), 0, -math.sin(LOWERED)]); sh = np.array(SHOULDER)
    for i, (u, v) in enumerate(flat):
        p = np.array(hung(u, v)); d = p - sh; l = float(d @ ax); near = np.linalg.norm(d - ax * l); arm_ = step(.105, .045, near) * step(.40, .33, l)
        fold = .5 + .5 * math.cos(math.tau * (FALLS * u + .1)); LENGTH[first + i] = .95 * arm_; TONE[first + i] = max(0, min(1, .82 - .55 * fold ** 4 * step(.10, .5, v) - .34 * step(.16, .02, v) * (.5 + .5 * math.cos(math.tau * 14 * u)) - .30 * step(.35, .8, (.5 + .5 * math.cos(math.tau * (FALLS * u / 3 + .4)))) * step(.4, .8, v))); LENGTH[first + o + i] = .35 * arm_; TONE[first + o + i] = .30 - .16 * fold * v
    edge = [(u, 1) for u in ring_us] if not LOW else [(u, 1) for u in ring_us]; es = 3; ways2 = iter([tie_sleeve(u, v) for u, v in edge for _ in range(es)]); tie2 = lambda p: next(ways2); tie2.region = small_sleeve
    line([SV(s, turned_back(s, hung(u, 1))) for u, v in edge], .0010, "line", tie2, sides=es, closed=True)

# ---------------------------------------------------------------- hair
SMOOTHED = {}
def one_light(first, way):
    """Which way the hair made since first faces the light: "head": what is combed over the head takes the normals of the head, so one band of light runs round it; "side": braids and long hair never face up far enough for it and have only their painted light."""
    for i in range(first, len(V)): SMOOTHED[i] = way
clean = lambda u: min(1, .80 + 1.2 * u) * (1 - max(0, (u - .42) / .58) ** 1.35)
combed = lambda u: min(1, .90 + .8 * u) * (1 - .35 * step(.65, 1, u))
def long_shape(u): return min(1, .50 + 1.8 * u) * (1 - max(0, (u - .48) / .52) ** 1.45)
@whole
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=clean, n=None, streak=.36, dark=0, shine=.34, lie="head", pink=None):
    """A strand in places of the fight body: flat towards the head, pointed at the end. One bright band across it, one edge in the shade, so that neighbours can be told apart."""
    n = n or (12 if LOW else 17); q = eased(points, n); rings = []; mid = U(CROWN if centre is None or centre == "axis" else centre); tint = []
    for i in range(n):
        u = i / (n - 1); p = U(q[i]); d = U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); out = U((p.x, p.y - .02, 0)) if centre == "axis" else p - mid; out = (out - d * out.dot(d)).normalized(); a = d.cross(out); r = max(.0008, wide * shape(u))
        ring_ = [p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, 8, False)]; tint += [(pink or pinkness)(e.x, e.z) for e in ring_]; rings.append([H(*e) for e in ring_])
    first = len(V); loft(rings, colour, weight, "HAIR"); one_light(first, lie); LENGTH.update({first + i: t for i, t in enumerate(tint)}); LENGTH.update({first + len(tint): tint[0], first + len(tint) + 1: tint[-1]})
    shade(first, n, 8, lambda u, g: max(0, .56 - dark + shine * math.exp(-((u - streak) / .09) ** 2) * (math.sin(g) > .3) - .42 * max(0, math.cos(g)) ** 1.5 - .10 * u))
# the crown: a closed cap in the shape of the head; the hair line runs high over the forehead, down before the ear and behind it to the nape
def low_edge(az): return float(np.interp(abs(az), (0, 30, 44, 60, 74, 88, 100, 125, 180), (16, 14, 10, 4, -4, -14, -26, -40, -44)))
AZ = np.linspace(-180, 180, 40 if LOW else 64, False); k0 = len(V); rows_ = [[crown(az, low_edge(az) + (88 - low_edge(az)) * t, -.0050) for az in AZ] for t in np.linspace(0, 1, 12)]
surface([[H(*(CROWN + (np.array(p) - CROWN) * .86)) for p in rows_[0]]] + [[H(*p) for p in r] for r in rows_], "hair", HEADW, lambda i, j: .30, "HAIR"); one_light(k0, "head")
# combed from the parting back to the crown braid: the strands of the side view
TO_BRAID = ((.1085, .012, 1.4290), (.1085, .036, 1.4190), (.1040, .062, 1.4100), (.0930, .086, 1.4030), (.0740, .1040, 1.3940), (.0480, .1160, 1.3850), (.0180, .1215, 1.3780))
for s in (1, -1):
    for i, (end, y0) in enumerate(zip(TO_BRAID, (-.050, -.036, -.020, -.002, .018, .040, .062))): lock(combed_way(on_crown(s * .005, y0), (s * end[0], end[1], end[2]), 9, .0008 + .0022 * (i % 2)), .0190 - .0012 * (i in (0, 6)), "hair" if i % 2 == 0 else "mid", .20, shape=lambda u: min(1, .42 + 1.1 * u), streak=.52 + .05 * math.sin(2.1 * i), shine=.30, dark=.05 * (i % 2), n=12 if LOW else 18)
# over the roots of the fringe: smooth strands from the crown to the front, with the two dark arcs of the parting between them
over = lambda u: math.sin(min(1, .35 + 1.5 * u) * math.pi / 2) * (1 - max(0, (u - .42) / .58) ** 1.6)
for wide, colour, path in ((.0150, "hair", [(.0, .030, 1.5270), (.0, -.020, 1.5270), (.0, -.058, 1.5140), (.001, -.088, 1.4950), (.0, -.108, 1.4640)]), (.0165, "hair", [(-.010, .020, 1.5265), (-.018, -.030, 1.5220), (-.032, -.066, 1.5020), (-.046, -.086, 1.4700)]), (.0165, "hair", [(.010, .020, 1.5265), (.018, -.030, 1.5220), (.033, -.066, 1.5015), (.047, -.086, 1.4690)])): lock(path, wide, colour, .22, shape=over, streak=.66, shine=.16)
for s in (1, -1): lock([(x, y - .0050, z) for x, y, z in f_((s * .009, 1.5045), (s * .030, 1.5005), (s * .050, 1.4850), (s * .0615, 1.4600), (s * .0660, 1.4300))], .0026, "deep", .5, shape=lambda u: min(1, .3 + 3 * u) * (1 - max(0, (u - .5) / .5) ** 1.5), shine=0, dark=.3)
def plait(way, wide, deep_, turns, weight, outward, fat=.46, swell=.14, rings_=None, begin=.45, colours=("hair", "mid", "hair")):
    """A real braid of three strands, each on its own winding way: from outside over the front to the other side. way(t): the middle; wide(t), deep_(t): half the width and half the depth; turns: windings of one strand."""
    m = rings_ or int(turns * (11 if LOW else 18)); sides = 7 if LOW else 9
    for k in range(3):
        phase = lambda t: math.tau * (turns * t + k / 3); frame_, pts = [], []
        for i in range(m):
            t = i / (m - 1); c = way(t); d = (way(min(1, t + .01)) - way(max(0, t - .01))).normalized(); o = outward(c); out = (o - d * o.dot(d)).normalized(); a = d.cross(out).normalized(); q = phase(t); frame_.append((t, a, out, q)); pts.append(c + a * wide(t) * .54 * math.sin(q) - out * deep_(t) * .52 * math.sin(2 * q))
        rings, tint = [], []
        for i, (t, a, out, q) in enumerate(frame_):
            d = (pts[min(i + 1, m - 1)] - pts[max(i - 1, 0)]).normalized(); b1 = (a - d * a.dot(d)).normalized(); b2 = (out - d * out.dot(d) - b1 * out.dot(b1)).normalized(); f = (1 + swell * math.cos(2 * q + .6)) * min(1, begin + 3 * t) * min(1, .55 + 5 * (1 - t))
            rings.append([H(*(pts[i] + b1 * math.cos(g) * wide(t) * fat * f + b2 * math.sin(g) * deep_(t) * .56 * f)) for g in np.linspace(0, math.tau, sides, False)])
        global WHOLE
        old, WHOLE = WHOLE, True; first = len(V); loft(rings, colours[k], weight, "HAIR"); one_light(first, "side"); WHOLE = old
        for i, (t, a, out, q) in enumerate(frame_):
            for j in range(sides):
                g = math.tau * j / sides; up_, aside = math.sin(g), math.cos(g) * math.sin(q); lit = max(0, up_ * (.95 - .35 * abs(math.sin(q))) + aside * .75); TONE[first + i * sides + j] = max(0, min(1, .02 + .54 * lit ** .8 + .42 * g_(lit, 1, .16) * max(0, -math.sin(2 * q)) - .20 * max(0, math.sin(2 * q))))
through = lambda P: (lambda t, q=eased(P, 41): U(tuple(np.interp(t * 40, range(41), q[:, k]) for k in range(3))))
for s in (1, -1): plait(through([(s * .1045, .008, 1.4260), (s * .1100, .024, 1.4180), (s * .1095, .052, 1.4090), (s * .1010, .080, 1.4015), (s * .0800, .104, 1.3910), (s * .0520, .1190, 1.3800), (s * .0260, .1265, 1.3730), (s * .0040, .1290, 1.3690)]), lambda t: .0165 - .0020 * t, lambda t: .0105, 2.6, HEADW, lambda c: U((c.x, c.y - .01, .10 * (c.z - 1.38))))
WHOLE = True; k0 = len(V); ball(H(0, .1300, 1.3680), tuple(q / BIG for q in (.0120, .0095, .0110)), "mid", HEADW, "HAIR", n=10, m=7); one_light(k0, "side"); WHOLE = False          # the knot where both braids meet
# fringe, sides, loose strands: each on its own bones
for name, _, points, wide, colour in LOOSE:
    if "braid" in name: continue
    thin = wide < .008; tie = there(follow(name, [H(*q) for q in CHAINS_[name]]), None); lock(points, wide, colour, .66 if thin else .30, tie, n=(11 if thin else 13) if LOW else 18, streak=.34, shine=.30 if "front" in name else .10, lie="side" if thin else None, shape=(lambda u: min(1, .5 + 2 * u) * (1 - max(0, (u - .55) / .45) ** 1.6)) if thin else clean, centre="axis" if thin else None)
# the two thin braids before her shoulders, each with a tie and a loose end
for s, k in ((1, "L"), (-1, "R")):
    pts = CHAINS_[f"Hair_braid{k}"]; tie = there(follow(f"Hair_braid{k}", [H(*q) for q in pts]), None); plait(through(pts[:7]), lambda t: .0148 - .0040 * t, lambda t: .0105 - .0025 * t, 2.9, tie, lambda c, s=s: U((s * .15, -1, .1)), begin=.8)
    WHOLE = True; tube([H(*q) for q in ((s * .0826, -.0512, 1.2375), (s * .0830, -.0520, 1.2340), (s * .0836, -.0528, 1.2300))], .0070 / BIG, "deep", tie, "HAIR", 7); WHOLE = False
    for wide, colour, path in ((.0080, "hair", [(.0830, -.0520, 1.2340), (.0880, -.0590, 1.2180), (.0910, -.0640, 1.2030), (.0860, -.0670, 1.1880)]), (.0070, "mid", [(.0835, -.0500, 1.2330), (.0940, -.0560, 1.2190), (.1000, -.0610, 1.2050), (.1010, -.0640, 1.1950)]), (.0060, "hair", [(.0825, -.0530, 1.2330), (.0820, -.0620, 1.2180), (.0800, -.0670, 1.2060), (.0750, -.0690, 1.1990)])): lock([(s * x, y, z) for x, y, z in path], wide, colour, .62, tie, n=9 if LOW else 13, streak=.4, shine=.2, lie="side", centre="axis")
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
    """The hair behind the strands, a sheet with an inner side in a lighter peach: it closes the view between them."""
    us = np.linspace(-1, 1, 17 if LOW else 25); zs = [1.40, 1.385, 1.37, 1.34, 1.31, 1.28, 1.25, 1.22, 1.19, 1.16, 1.13, 1.10, 1.07, 1.045]; low = lambda u: 1.045 - .030 * math.cos(9 * u) + .03 * abs(u); R, N = len(zs), len(us)
    at = lambda u, i, off: mane(u, min(zs[i], braid_z(u) - .001 * i) if i < R - 1 else low(u), off); out = [at(u, i, -.010) for i in range(R) for u in us]; ins = [at(u, i, -.019) for i in range(R) for u in us]; o = R * N; f = []; c = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]; c += ["mid", "peach"]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; c += ["mid"] * len(rim)
    ties_ = [on_mane(u, zs[i]) for i in range(R) for u in us]; it = iter(ties_ + ties_); w = lambda p: next(it); w.region = None; k, first = len(C), len(V); add([H(*p) for p in out + ins], f, "mid", w, "HAIR"); C[k:] = c; one_light(first, "side")
    for i, p in enumerate(out + ins): LENGTH[first + i] = pinkness(p[0], p[2]) if i < o else 0; TONE[first + i] = .30 if i < o else .50 - .16 * step(1.30, 1.38, p[2])
wall()
# outer strands: place at the braid, at the waist and at the end, height of the end, which way the end curls, half width, colour. The ends are those of the back view.
STRANDS = [(-.95, -.97, -.93, .985, (-.026, .036), .0230, "hair"), (-.82, -.83, -.86, .944, (-.026, .014), .0290, "mid"), (-.67, -.66, -.66, .918, (-.024, .042), .0310, "hair"), (-.51, -.49, -.47, .955, (.024, -.012), .0300, "mid"), (-.36, -.32, -.28, .905, (-.020, .046), .0320, "hair"),
           (-.20, -.15, -.10, .885, (-.026, .018), .0320, "mid"), (-.04, .02, .04, .925, (.022, .048), .0310, "hair"), (.12, .16, .22, .903, (.026, .018), .0320, "mid"), (.28, .32, .38, .930, (-.018, .046), .0310, "hair"), (.44, .49, .55, .913, (.028, -.010), .0310, "mid"), (.60, .65, .68, .938, (.026, .040), .0310, "hair"), (.78, .82, .84, .955, (.028, .012), .0280, "mid"), (.94, .96, .93, .990, (.028, .032), .0230, "hair")]
def long_strand(u0, u1, u2, end, curl, wide, colour, lift, light=.2):
    """A strand of the long hair: straight to the shoulder blades, then in waves, the end rolled up to one side. One name for each: the numbers differ, so no two swing or end alike."""
    top = braid_z(u0); zs = [q for q in (top, 1.350, 1.300, 1.240, 1.180, 1.130, 1.085, 1.045, 1.005, .970) if q > end + .045] + [end + .034]; us = [u0 + (u1 - u0) * step(1.40, 1.18, z) + (u2 - u1) * step(1.18, .95, z) for z in zs]; turn_ = 5.1 * u0 + 1.3; pts = []
    for u, z in zip(us, zs): a = step(1.22, 1.06, z); x, y, _ = mane(u, z, lift - (.0100 + lift) * step(top - .045, top, z)); q = (1.22 - z) * math.tau / .19 + turn_; pts.append((x + .0120 * a * math.sin(q), y + .0100 * a * math.cos(q), z))
    x, y, z = pts[-1]; pts += [(x + curl[0] * k, y + curl[1] * k, end + h) for k, h in ((.18, .014), (.55, .001), (1.05, .001), (1.45, .012), (1.62, .030))]; n = 20 if LOW else 32; q = eased(pts, n); shift = .018 * math.sin(7.7 * u0 + 1)
    lock(pts, wide, colour, .36, long_tie([float(np.interp(-p[2], [-a for a in zs], us)) for p in q], [p[2] for p in q], 8, n), centre="axis", shape=long_shape, n=n, streak=.30 + .06 * math.sin(9 * u0), shine=light, lie="side", pink=lambda x, z: pinkness(x, z + shift))
for i, q in enumerate(STRANDS): long_strand(*q, .0045 if i % 2 == 0 else .0005)
for q in ((-.60, -.58, -.54, 1.050, (-.016, .026), .0190, "hair"), (-.27, -.24, -.20, 1.000, (.018, .024), .0200, "hair"), (.21, .22, .18, .985, (-.018, .024), .0200, "hair"), (.55, .58, .60, 1.050, (.018, .024), .0190, "hair"), (.02, .05, .08, 1.040, (-.018, .022), .0180, "mid"), (-.76, -.76, -.72, 1.010, (-.024, .018), .0190, "mid"), (.74, .74, .70, 1.000, (.026, .016), .0190, "mid")): long_strand(*q, .0120, .28)          # a second layer: shorter strands on top, their ends stand off to the back
# at the sides the hair swings out in open loops and ends beside the arms
def side_strand(path, wide, colour, s, shine=.2):
    n = 16 if LOW else 26; path = [(s * x, y, z) for x, y, z in path]; q = eased(path, n); lock(path, wide, colour, .42, long_tie([s * .92] * n, [p[2] for p in q], 8, n), centre="axis", shape=lambda u: min(1, .35 + 1.9 * u) * (1 - max(0, (u - .5) / .5) ** 1.5), n=n, streak=.38, shine=shine, lie="side")
for s in (1, -1):
    side_strand([(.112, .055, 1.330), (.137, .070, 1.280), (.172, .090, 1.235), (.208, .115, 1.192), (.238, .135, 1.155), (.250, .148, 1.122), (.246, .150, 1.095), (.252, .150, 1.078), (.270, .150, 1.071), (.286, .148, 1.082), (.293, .146, 1.102)], .0150, "hair", s)
    side_strand([(.110, .060, 1.320), (.134, .078, 1.265), (.170, .105, 1.200), (.203, .125, 1.145), (.222, .140, 1.095), (.243, .150, 1.063), (.266, .154, 1.048), (.279, .154, 1.030), (.275, .152, 1.008)], .0200, "mid", s)
    side_strand([(.120, .100, 1.300), (.150, .125, 1.240), (.186, .150, 1.180), (.205, .165, 1.140), (.202, .175, 1.105), (.206, .182, 1.075), (.222, .186, 1.058), (.240, .186, 1.062)], .0160, "hair", s)
side_strand([(.124, .072, 1.300), (.156, .090, 1.252), (.188, .106, 1.216), (.214, .114, 1.199), (.234, .116, 1.199), (.2465, .116, 1.216)], .0100, "hair", 1)
# the lighter hair inside: beside the neck and, further down, beside the belt
for s in (1, -1):
    for x0, x1, y0, y1, end, wide, out in ((.062, .125, .056, .092, .985, .0250, .010), (.050, .142, .066, .098, .930, .0270, .014), (.074, .160, .058, .098, .955, .0260, .016), (.040, .105, .070, .094, 1.010, .0200, -.010), (.086, .180, .058, .104, .990, .0220, .014)):
        path = [(s * x0, y0 - .012, 1.352), (s * (x0 + .016), y0, 1.290), (s * (x0 + (x1 - x0) * .55), y0 + (y1 - y0) * .4, 1.215), (s * (x0 + (x1 - x0) * .9), y0 + (y1 - y0) * .8, 1.130), (s * x1, y1, 1.060), (s * x1, y1 + .004, end + .035), (s * (x1 + out * .6), y1 + .006, end + .006), (s * (x1 + out * 1.8), y1 + .008, end)]; n = 14 if LOW else 21; q = eased(path, n)
        lock(path, wide, "peach", .30, long_tie([s * .93] * n, [p[2] for p in q], 8, n), centre="axis", shape=long_shape, n=n, streak=.42, shine=.16, lie="side", pink=lambda x, z: step(1.05, .95, z))
# her ears stand free behind the hair of the temples
for s in (1, -1):
    C_ = U((s * .0850, .0230, 1.3710)); fw_ = U((s * .30, -1, 0)).normalized(); o_ = U((s * 1, .30, 0)).normalized(); up_ = U((0, .22, 1)).normalized()
    shell = lambda a, k, d: H(*(C_ + fw_ * math.cos(a) * k * (.0125 + .0030 * math.sin(a)) + up_ * math.sin(a) * k * .0255 + o_ * d))
    WHOLE = True; surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.010), (.92, -.004), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .10, "SKIN"); WHOLE = False
    line([shell(a, .52, .0022) for a in np.linspace(-1.6, 1.9, 9)], .0016 / BIG, "skin", HEADW, sides=4)
# the flower at her right temple: five pointed petals round a gold heart
FC, FO = U((-.1050, -.0330, 1.4450)), U((-.76, -.64, .10)).normalized(); fa = FO.cross(U((0, 0, 1))).normalized(); fb = fa.cross(FO).normalized()
@whole
def blossom():
    for i in range(5):
        a = math.radians((78, 18, -48, -128, 152)[i]); long_ = (.0560, .0480, .0430, .0440, .0460)[i]; r = -fa * math.cos(a) + fb * math.sin(a); s = FO.cross(r).normalized(); g = []
        for t in np.linspace(.06, 1, 5 if LOW else 8): h = .0145 * math.sin(math.pi * min(1, t * .80 + .10)) ** .9 * (1 - .96 * step(.55, 1, t)) + .0006; p = FC + r * long_ * t + FO * (.0060 + .0060 * t - .0040 * t * t); g.append([H(*q) for q in (p - s * h + FO * h * .30, p - s * h * .5, p, p + s * h * .5, p + s * h + FO * h * .30)])
        surface(g, "petal", HEADW, lambda i, j: .72 - .42 * step(.40, 0, i) - .22 * g_(j, .5, .10) * step(.95, .3, i), thick=.0020 / BIG)
    for i in range(6): a = math.tau * i / 6; p = FC + (fa * math.cos(a) + fb * math.sin(a)) * .0042 + FO * .0110; ball(H(*p), (.0026 / BIG,) * 3, "gold", HEADW, n=6, m=5)
    ball(H(*(FC + FO * .0110)), (.0036 / BIG,) * 3, "gold", HEADW, n=8, m=6)
blossom()
LIGHTS[LOW] = (len(V), dict(SMOOTHED))
