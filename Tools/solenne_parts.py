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
    return .82 - .44 * step(1.098, 1.074, z + .010 * math.cos(math.tau * 2.3 * u)) + .34 * ray ** 2 * step(1.09, 1.06, z) - .38 * (ray ** 6) * step(1.115, 1.165, z) - .26 * step(.80, 1, u) - .16 * g_(z, 1.034, .008) + .10 * g_(u, .35, .2) * g_(z, 1.125, .025)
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
lit_ = dict(colour="gold", weight=trunk, up=.0026, thick=.0032, light=lambda t: .97)          # raised edges that catch the light
scroll = lambda cx, cy, r, turns, dir_=1, n=13: [(cx + dir_ * .012 * r * (1 - .72 * t) * math.cos(math.tau * turns * t), cy + .0135 * r * (1 - .72 * t) * math.sin(math.tau * turns * t)) for t in np.linspace(0, 1, n)]
rhomb = lambda k: [(.43 * k, .5), (0, .5 + .43 * k), (-.43 * k, .5), (0, .5 - .43 * k)]
for k, w in ((1.03, .010), (.80, .008), (.58, .005)): ribbon(on_belt, rhomb(k), w, closed=True, **cut_)
for k, w in ((.915, .0085), (.69, .005)): ribbon(on_belt, rhomb(k), w, closed=True, **lit_)
ribbon(on_belt, [(.040, .5), (0, .60), (-.040, .5), (0, .40)], .016, closed=True, **lit_)          # the ornament in the middle: a small bright stone setting with four leaves
for q in (1, -1):
    ribbon(on_belt, smooth([(0, .5 + q * .15), (q * .028, .5 + q * .20), (0, .5 + q * .29)], 3), .010, **lit_); ribbon(on_belt, smooth([(q * .075, .5), (q * .12, .55), (q * .20, .5), (q * .12, .45), (q * .075, .5)], 3), .008, **lit_)
    for p_ in (1, -1): ribbon(on_belt, smooth([(q * .05, .5 + p_ * .10), (q * .12, .5 + p_ * .15), (q * .13, .5 + p_ * .23)], 3), .006, **cut_)
for s in (1, -1):
    for p_ in (1, -1):          # leaves that spring from the corners of the rhomb
        ribbon(on_belt, smooth([(s * .45, .5 + p_ * .02), (s * .54, .5 + p_ * .24), (s * .72, .5 + p_ * .35), (s * .96, .5 + p_ * .20)], 4), .008, **cut_); ribbon(on_belt, smooth([(s * .50, .5 + p_ * .05), (s * .58, .5 + p_ * .19), (s * .72, .5 + p_ * .27), (s * .88, .5 + p_ * .16)], 4), .0065, **lit_)
        ribbon(on_belt, scroll(s * .30, .5 + p_ * .31, 6, 1.4, s), .0055, **cut_); ribbon(on_belt, smooth([(s * 1.00, .5 + p_ * .30), (s * 1.14, .5 + p_ * .36), (s * 1.30, .5 + p_ * .32), (s * 1.52, .5 + p_ * .36)], 4), .006, **cut_)
    ribbon(on_belt, scroll(s * .70, .5, 11, 1.6, s), .007, **cut_); ribbon(on_belt, scroll(s * .70, .5, 8.5, 1.2, s), .0045, **lit_); ribbon(on_belt, scroll(s * 1.28, .5, 19, 2.3, s, 24), .007, **cut_); ribbon(on_belt, scroll(s * 1.28, .5, 16.5, 1.9, s, 20), .0045, **lit_)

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
        path = [L(s * (.0550 + q * x), y, z) for x, y, z in ((0, .0640, .0860), (.0130, .0635, .0830), (.0240, .0580, .0720), (.0310, .0480, .0580), (.0345, .0370, .0460), (.0350, .0285, .0360), (.0345, .0245, .0310))]; P_ = [U(p) for p in eased(path, 15)]; mid = L(s * .055, .030, .060); g = []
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
    M_ = 63 if LOW else 117; RV = np.r_[0, .03, np.linspace(.10, 1, 11 if LOW else 18)]; ring_us = np.linspace(0, 1, M_, False); first = len(V); on_sleeve = lambda u, v: None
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
        p = np.array(hung(u, v)); d = p - sh; l = float(d @ ax); near = np.linalg.norm(d - ax * l); arm_ = step(.105, .045, near) * step(.40, .33, l) * .85
        fold = .5 + .5 * math.cos(math.tau * (FALLS * u + .1)); LENGTH[first + i] = .95 * arm_; TONE[first + i] = max(0, min(1, .88 - .40 * fold ** 4 * step(.10, .5, v) - .34 * step(.16, .02, v) * (.5 + .5 * math.cos(math.tau * 14 * u)) - .30 * step(.35, .8, (.5 + .5 * math.cos(math.tau * (FALLS * u / 3 + .4)))) * step(.4, .8, v))); LENGTH[first + o + i] = .35 * arm_; TONE[first + o + i] = .46 - .20 * fold * v
    edge = [(u, 1) for u in ring_us] if not LOW else [(u, 1) for u in ring_us]; es = 3; ways2 = iter([tie_sleeve(u, v) for u, v in edge for _ in range(es)]); tie2 = lambda p: next(ways2); tie2.region = small_sleeve
    line([SV(s, turned_back(s, hung(u, 1))) for u, v in edge], .0010, "line", tie2, sides=es, closed=True)

# ---------------------------------------------------------------- hair
SMOOTHED = {}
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
    first = len(V); loft(rings, colour, weight, "HAIR"); one_light(first, lie); LENGTH.update({first + i: t for i, t in enumerate(tint)}); LENGTH.update({first + len(tint): tint[0], first + len(tint) + 1: tint[-1]})
    shade(first, n, 8, lambda u, g: max(0, .56 - dark + shine * math.exp(-((u - streak) / .09) ** 2) * (math.sin(g) > .3) - .42 * max(0, math.cos(g)) ** 1.5 - .10 * u))
# the crown: a closed cap in the shape of the head; the hair line runs high over the forehead, down before the ear and behind it to the nape
def low_edge(az): return float(np.interp(abs(az), (0, 30, 44, 60, 74, 88, 100, 125, 180), (16, 14, 10, 4, -4, -14, -26, -40, -44)))
AZ = np.linspace(-180, 180, 60 if LOW else 100, False); k0 = len(V)
def rows_of(az): lo = low_edge(az); a = max(lo + 6, 5); return np.r_[np.linspace(lo, a, 4 if LOW else 6)[:-1], np.linspace(a, a + 30, 10 if LOW else 15), np.linspace(a + 30, 88, 6 if LOW else 8)[1:]]
E_ = [rows_of(az) for az in AZ]; rows_ = [[crown(az, E_[j][i], 0) for j, az in enumerate(AZ)] for i in range(len(E_[0]))]; flat_ = [[tuple(CROWN + (np.array(p) - CROWN) * .86) for p in rows_[0]]] + rows_
def hair_tone(p): return .47 + .53 * glint(p) - .16 * step(1.430, 1.375, p[2]) - .12 * step(1.500, 1.526, p[2])
surface([[H(*p) for p in r] for r in flat_], "hair", HEADW, lambda i, j: hair_tone(flat_[int(round(i * (len(flat_) - 1)))][int(round(j * len(AZ)))]), "HAIR"); one_light(k0, "head")
def hairline(pts, r=.0007, weight=HEADW, colour="deep", way="head"):
    """A thin dark line between two strands, pointed at both ends."""
    first = len(V); tube([H(*p) for p in pts], lambda t: max(.00015, r * min(1, 5 * t, 5 * (1 - t))) / BIG, colour, weight, "HAIR", 3); one_light(first, way)
# thin lines from the parting to the crown braid: they alone tell the strands of the smooth crown apart
for s in (1, -1):
    for u, x0, y0, r in ((.10, .004, .058, .0007), (.30, .005, .048, .0008), (.49, .006, .036, .0006), (.66, .006, .022, .0008), (.82, .006, .008, .0006), (.95, .007, -.006, .0009)): x, y, z = mane(s * u, braid_z(u)); hairline(combed_way(on_crown(s * x0, y0), (x, y, z + .010), 16 if LOW else 26, .0004), r)
def piece(grid, name, thick=.0030, tone=hair_tone, lines=(), way="head"):
    """A broad flat piece of hair, rows from the root to the point, on the bones of name, with thin lines along it."""
    tie = there(follow(name, [H(*q) for q in CHAINS_[name]]), None); first = len(V); R, N = len(grid), len(grid[0]); surface([[H(*p) for p in r] for r in grid], "hair", tie, lambda i, j: tone(grid[int(round(i * (R - 1)))][int(round(j * (N - 1)))]) - .10 * i, "HAIR", thick=thick / BIG); one_light(first, way)
    for t, a, b, r in lines:
        x = t * (N - 1); j = min(N - 2, int(x)); f = x - j; q = [np.array(g[j]) * (1 - f) + np.array(g[j + 1]) * f for g in grid[int(a * (R - 1)):int(b * (R - 1)) + 1]]; c = np.array((0, .02, 1.40)); hairline([tuple(p + (p - c) / np.linalg.norm(p - c) * .0006) for p in q], r, tie, way=way)
# the fringe: broad pieces that overlap, with short points at the brows
for name, e0, e1, off in PIECES:
    n, m = (12, 6) if LOW else (20, 9); q0, q1 = smooth_way(e0, n), smooth_way(e1, n); grid = [[fringe(float(a[0] + (b[0] - a[0]) * t), float(a[2] + (b[2] - a[2]) * t), .0016 + off + .0016 * math.sin(math.pi * t)) for t in np.linspace(0, 1, m)] for a, b in zip(q0, q1)]
    if grid[2][0][0] > grid[2][-1][0]: grid = [r[::-1] for r in grid]
    piece(grid, name, .0024, lines=((.36, .25, .80, .0006), (.68, .40, .92, .0005)) if name[-1] in "01" else ((.5, .35, .85, .0005),))
# one broad lock on each side, over the temple to its point at the jaw
for s, k in ((1, "L"), (-1, "R")):
    grid = side_lock(s, 18 if LOW else 30, 8 if LOW else 13); grid = grid if s < 0 else [r[::-1] for r in grid]; front = lambda t: t if s < 0 else 1 - t
    piece(grid, f"Hair_lock_long{k}", .0032, lines=((front(.30), .30, .93, .0005), (front(.62), .22, .86, .0007), (front(.84), .45, .80, .0005))); tie = there(follow(f"Hair_lock_long{k}", [H(*q) for q in CHAINS_[f"Hair_lock_long{k}"]]), None)
    hairline([tuple(np.array(g[0 if s < 0 else -1]) + np.array((s * .0010, -.0010, 0))) for g in grid[2:-3]], .0010, tie); hairline([tuple(np.array(g[-1 if s < 0 else 0]) + np.array((s * .0012, .0004, 0))) for g in grid[2:-6]], .0009, tie)          # its two edges
    lock([(x, y - .0060, z) for x, y, z in f_((s * .011, 1.5055), (s * .024, 1.5015), (s * .038, 1.4930), (s * .050, 1.4800))], .0030, "deep", .4, shape=lambda u: math.sin(math.pi * min(1, .12 + .88 * u)) ** .8 if u < 1 else .05, shine=0, dark=.35, n=9)          # the dark arc where the parting opens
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
for s in (1, -1): plait(through([(s * .1040, .002, 1.4320), (s * .1105, .022, 1.4240), (s * .1110, .050, 1.4160), (s * .1010, .078, 1.4040), (s * .0850, .1000, 1.3950), (s * .0610, .1180, 1.3840), (s * .0360, .1285, 1.3700), (s * .0110, .1335, 1.3590)]), lambda t: .0225 - .0085 * min(1, 1.35 * t), lambda t: .0125, 3.0, HEADW, lambda c: U((c.x, c.y - .01, .10 * (c.z - 1.38))))
WHOLE = True; k0 = len(V); ball(H(0, .1350, 1.3560), tuple(q / BIG for q in (.0118, .0095, .0112)), "hair", HEADW, "HAIR", n=12, m=8); one_light(k0, "side"); WHOLE = False          # the knot where both braids meet
# fringe, sides, loose strands: each on its own bones
for name, _, points, wide, colour in LOOSE:
    if "braid" in name or not wide: continue
    thin = wide < .008; tie = there(follow(name, [H(*q) for q in CHAINS_[name]]), None); lock(points, wide, colour, .66 if thin else .30, tie, n=(11 if thin else 13) if LOW else 18, streak=.34, shine=.42 if "front" in name else .16, lie="side" if thin else None, shape=(lambda u: min(1, .5 + 2 * u) * (1 - max(0, (u - .55) / .45) ** 1.6)) if thin else clean, centre="axis" if thin else None)
# the two thin braids before her shoulders, each with a tie and a loose end
for s, k in ((1, "L"), (-1, "R")):
    pts = CHAINS_[f"Hair_braid{k}"]; tie = there(follow(f"Hair_braid{k}", [H(*q) for q in pts]), None); plait(through(pts[:7]), lambda t: .0190 - .0060 * t, lambda t: .0125 - .0035 * t, 2.7, tie, lambda c, s=s: U((s * .75, -.66, .1)), begin=.8)
    q6, q7, q8 = (np.array(q) for q in pts[6:9]); at = lambda t, a=0, b=0: tuple((q6 * (1 - t) ** 2 + 2 * t * (1 - t) * q7 + t * t * q8) + np.array((s * a, b, .5 * a)))          # the tail lies on the back half of the shoulder and falls over it
    WHOLE = True; tube([H(*at(t)) for t in (-.06, .02, .10)], .0068 / BIG, "deep", tie, "HAIR", 7); WHOLE = False
    for wide, colour, path in ((.0095, "hair", [at(.04), at(.35, .001, -.001), at(.70, .002, -.002), at(1.0, -.003, -.003), at(1.15, -.008, -.003)]), (.0085, "mid", [at(.04, 0, .003), at(.40, .003, .007), at(.75, .004, .010), at(1.02, .001, .012), at(1.12, -.004, .013)]), (.0070, "hair", [at(.04, 0, -.003), at(.35, .002, -.009), at(.65, .004, -.013), at(.88, .002, -.015), at(1.0, -.003, -.015)])): lock(path, wide, colour, .62, tie, n=9 if LOW else 14, streak=.4, shine=.25, lie="side", centre="axis")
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
STREAKS = ((-.88, .030), (-.66, .022), (-.47, .034), (-.27, .020), (-.10, .030), (.09, .018), (.24, .032), (.43, .022), (.61, .034), (.80, .024), (.95, .020))          # narrow shadows between the strands: place, half width
def sheet_tone(u, z):
    d = max(step(w * (.35 + .65 * step(1.36, 1.20, z)), w * .25, abs(u - c - .02 * math.sin(45 * z + 7 * c))) for c, w in STREAKS); m1, m2 = 1.232 + .014 * math.sin(11 * u + 1), 1.168 + .016 * math.sin(9 * u)
    shine = step(.012 + .010 * math.sin(31 * u), .001, abs(z - m1)) * step(-.1, .5, math.sin(13 * u + 2)) + step(.015 + .011 * math.sin(37 * u + 1), .002, abs(z - m2)) * step(-.3, .3, math.sin(11 * u))
    return .50 - .34 * d * step(1.375, 1.335, z) + .46 * min(1, shine) * (1 - .6 * d) - .22 * step(1.335, 1.385, z)
def wall():
    """The long hair as one smooth sheet from the crown braid to the shoulder blades, widening backwards; below, its edge turns in under the curls that come out of it. Its inner side is a lighter peach."""
    us = np.linspace(-1, 1, 49 if LOW else 81); zs = [1.42, 1.40, 1.38, 1.36, 1.34, 1.32, 1.30, 1.28, 1.265, 1.25, 1.235, 1.22, 1.205, 1.19, 1.175, 1.16, 1.145, 1.13, 1.11, 1.09, 1.07, 1.05]; low = lambda u: 1.040 - .020 * math.cos(9 * u); R, N = len(zs), len(us)
    dive = lambda z: -.018 * step(1.135, 1.075, z); at = lambda u, i, off: (lambda z: mane(u, z, off + dive(z)))(min(zs[i], braid_z(u) + .006 - .001 * i) if i < R - 1 else low(u)); out = [at(u, i, 0) for i in range(R) for u in us]; ins = [at(u, i, -.009) for i in range(R) for u in us]; o = R * N; f = []; c = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]; c += ["hair", "peach"]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; c += ["mid"] * len(rim)
    ties_ = [on_mane(u, min(zs[i], braid_z(u))) for i in range(R) for u in us]; it = iter(ties_ + ties_); w = lambda p: next(it); w.region = None; k, first = len(C), len(V); add([H(*p) for p in out + ins], f, "mid", w, "HAIR"); C[k:] = c; one_light(first, "side"); us_ = [u for i in range(R) for u in us]
    for i, p in enumerate(out + ins): LENGTH[first + i] = pinkness(p[0], p[2]) if i < o else 0; TONE[first + i] = max(0, min(1, sheet_tone(us_[i], p[2]))) if i < o else .50 - .16 * step(1.30, 1.38, p[2])
    for u0, z0, z1, r, drift in ((-.93, 1.38, 1.16, .0009, .02), (-.78, 1.385, 1.19, .0007, .03), (-.60, 1.38, 1.14, .0010, -.02), (-.43, 1.33, 1.13, .0007, .03), (-.21, 1.36, 1.13, .0010, -.03), (-.03, 1.31, 1.15, .0007, .02), (.15, 1.35, 1.12, .0010, .03), (.34, 1.37, 1.14, .0008, -.02), (.53, 1.34, 1.13, .0010, .02), (.71, 1.38, 1.15, .0008, -.03), (.88, 1.385, 1.17, .0010, -.02)):
        n = 16 if LOW else 26; z_ = np.linspace(z0, z1, n); u_ = [u0 + drift * math.sin(math.pi * t) for t in np.linspace(0, 1, n)]; hairline([mane(u, z, .0005) for u, z in zip(u_, z_)], r, long_tie(u_, z_, 3, n), way="side")
wall()
# outer strands, their ways and ends read on the back view (BACK)
def long_shape(u): return min(1, .50 + 1.8 * u) * (1 - max(0, (u - .56) / .44) ** 1.7)
for i_, (u0, way, wide, colour, lift, swing) in enumerate(BACK):
    pts, us = back_way(u0, way, lift + (.005 if colour == "hair" else 0), swing); n = 22 if LOW else 34; q = flow(pts, n); shift = .018 * math.sin(7.7 * u0 + 1); short = len(way) < 7 and abs(u0) < .9
    lock(pts, wide, colour, .34, long_tie(list(flow([(u, 0, 0) for u in us], n)[:, 0]), [p[2] for p in q], 8, n), centre="axis", shape=long_shape, n=n, streak=.40 + .06 * math.sin(9 * u0), shine=.30, lie="side", pink=lambda x, z, shift=shift: pinkness(x, z + shift))
# seen from the side, a few tips curl forward out of the mass
for s in (1, -1):
    for path, wide in (([(.128, .085, 1.300), (.158, .118, 1.220), (.184, .140, 1.150), (.196, .146, 1.105), (.190, .134, 1.080), (.180, .114, 1.074), (.176, .098, 1.082)], .0150), ([(.128, .095, 1.290), (.160, .130, 1.210), (.190, .152, 1.130), (.200, .154, 1.080), (.192, .140, 1.050), (.182, .118, 1.042), (.177, .098, 1.050)], .0165)):
        n = 15 if LOW else 24; path = [(s * x, y, z) for x, y, z in path]; lock(path, wide, "hair", .40, long_tie([s * .92] * n, [p[2] for p in flow(path, n)], 8, n), centre="axis", shape=long_shape, n=n, streak=.45, shine=.26, lie="side")
# at the sides the hair swings out in open loops and ends beside the arms
def side_strand(path, wide, colour, s, shine=.2):
    n = 16 if LOW else 26; path = [(s * x, y, z) for x, y, z in path]; q = flow(path, n); lock(path, wide, colour, .42, long_tie([s * .92] * n, [p[2] for p in q], 8, n), centre="axis", shape=lambda u: min(1, .35 + 1.9 * u) * (1 - max(0, (u - .5) / .5) ** 1.5), n=n, streak=.38, shine=shine, lie="side")
for s in (1, -1):
    side_strand([(.122, .070, 1.290), (.146, .100, 1.250), (.178, .150, 1.210), (.210, .200, 1.172), (.236, .238, 1.140), (.247, .252, 1.112), (.243, .244, 1.088), (.249, .240, 1.070), (.268, .254, 1.062), (.286, .272, 1.074), (.292, .276, 1.092)], .0170, "hair", s)
    side_strand([(.122, .080, 1.280), (.146, .110, 1.240), (.176, .165, 1.190), (.202, .215, 1.140), (.219, .232, 1.095), (.240, .216, 1.060), (.262, .206, 1.040), (.279, .226, 1.018), (.281, .252, 1.004), (.274, .272, 1.010)], .0220, "mid", s)
    side_strand([(.128, .090, 1.280), (.154, .125, 1.230), (.184, .165, 1.180), (.204, .190, 1.135), (.204, .194, 1.100), (.208, .196, 1.072), (.224, .206, 1.054), (.242, .216, 1.056)], .0170, "hair", s)
side_strand([(.124, .072, 1.290), (.156, .100, 1.250), (.188, .120, 1.216), (.214, .128, 1.199), (.234, .128, 1.199), (.2465, .126, 1.216)], .0100, "hair", 1)
# the lighter hair inside: beside the neck and, further down, beside the belt
for s in (1, -1):
    zp = [1.350, 1.320, 1.290, 1.260, 1.230, 1.200, 1.170, 1.140, 1.110, 1.080, 1.050, 1.020, .995]; up_ = np.linspace(.42, 1, 8 if LOW else 14); mf2 = lambda z: float(np.interp(z, (.98, 1.05, 1.12, 1.20, 1.28, 1.34), (.084, .078, .070, .058, .040, .028))); inner = lambda u, z: (s * _mw(z) * (.93 - .22 * step(1.12, 1.0, z)) * math.sin(u * math.pi / 2), mf2(z) + (_mb(z) - .035 - mf2(z)) * (1 - math.sin(u * math.pi / 2)), z)
    row_u = up_ if s < 0 else up_[::-1]; grid = [[inner(u, z + (.030 * abs(math.sin(9 * u)) if z < 1.0 else 0)) for u in row_u] for z in zp]; first = len(V); w_ = [on_mane(s * u, z) for z in zp for u in row_u]; it_ = iter(w_ + w_ + w_); tie = lambda p: next(it_); tie.region = None
    surface([[H(*p) for p in r] for r in grid], "peach", tie, lambda i, j: .55 + .20 * math.sin(23 * j) * step(0, .3, i) - .22 * step(.25, 0, i), "HAIR", thick=.004 / BIG); one_light(first, "side"); LENGTH.update({k: step(1.06, .96, grid[(k - first) // len(up_) % len(zp)][0][2]) for k in range(first, len(V))})
    for x0, x1, y0, y1, end, wide, out in ((.070, .125, .066, .086, .965, .0250, .010), (.058, .142, .074, .094, .925, .0280, .014), (.080, .160, .066, .092, .945, .0270, .016), (.048, .108, .080, .088, .990, .0210, -.010), (.092, .180, .062, .096, .975, .0230, .014)):
        path = [(s * x0, y0 - .012, 1.352), (s * (x0 + .016), y0, 1.290), (s * (x0 + (x1 - x0) * .55), y0 + (y1 - y0) * .4, 1.215), (s * (x0 + (x1 - x0) * .9), y0 + (y1 - y0) * .8, 1.130), (s * x1, y1, 1.060), (s * x1, y1 + .004, end + .035), (s * (x1 + out * .6), y1 + .006, end + .006), (s * (x1 + out * 1.8), y1 + .008, end)]; n = 14 if LOW else 21; q = flow(path, n)
        lock(path, wide, "peach", .30, long_tie([s * .93] * n, [p[2] for p in q], 8, n), centre="axis", shape=long_shape, n=n, streak=.42, shine=.16, lie="side", pink=lambda x, z: step(1.05, .95, z))
# her ears stand free behind the hair of the temples
for s in (1, -1):
    C_ = U((s * .0850, .0230, 1.3710)); fw_ = U((s * .30, -1, 0)).normalized(); o_ = U((s * 1, .30, 0)).normalized(); up_ = U((0, .22, 1)).normalized()
    shell = lambda a, k, d: H(*(C_ + fw_ * math.cos(a) * k * (.0125 + .0030 * math.sin(a)) + up_ * math.sin(a) * k * .0255 + o_ * d))
    WHOLE = True; surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.010), (.92, -.004), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .10, "SKIN"); WHOLE = False
    line([shell(a, .52, .0022) for a in np.linspace(-1.6, 1.9, 9)], .0016 / BIG, "skin", HEADW, sides=4)
# the flower at her right temple: five pointed petals round a gold heart
FC, FO = U((-.1110, -.0410, 1.4450)), U((-.76, -.64, .10)).normalized(); fa = FO.cross(U((0, 0, 1))).normalized(); fb = fa.cross(FO).normalized()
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
