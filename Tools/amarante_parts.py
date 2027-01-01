"""amarante_parts.py: body, clothes, gold, sword and hair of Amarante after the owner's four-view sheet of 1 January 2027 (work/redblade-owner-2027-01-01). Run by make_amarante.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Places are those of the fight body, measured on the sheet; the shapes stand in amarante_shape.py, patterns and folds are painted (amarante_paint.py)."""
U = Vector; SPOT.clear(); LENGTH.clear(); SMOOTHED = {}
import random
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

def spotted(first, ups): SPOT.update({first + i: q for i, q in enumerate(ups)})
def rings_on(grid, spots, colour, weight, kind="CLOTH", thick=0, light=lambda i, j: .5):
    """A surface whose corners lie in a painted field. spots: the same rows of places in the picture."""
    first = len(V); surface(grid, colour, weight, light, kind, thick)
    if len(V) > first: flat_ = [q for r in spots for q in r]; spotted(first, flat_ + (flat_ if thick else [spots[0][0], spots[-1][0]]))
def same(points, tie, region):
    """The weights of other places, one for each corner in turn: what lies on a body never leaves it."""
    it = iter([best4(tie(p)) for p in points] * 2 + [best4(tie(points[0]))] * 9); f = lambda p: next(it); f.region = region; return f
ROUND = 44 if LOW else 76; ANGLES = np.linspace(-math.pi, math.pi, ROUND, False)

# ---------------------------------------------------------------- trunk: white blouse with red shoulders, closed below by the cloth of the shorts
ZV = [1.283, 1.276, 1.268, 1.260, 1.250, 1.240, 1.228, 1.216, 1.204, 1.190, 1.176, 1.162, 1.148, 1.134, 1.120, 1.105, 1.090, 1.075, 1.060, 1.045]
rings_on([[around(z, a) for a in ANGLES] for z in ZV], [[on_blouse(a, z) for a in ANGLES] for z in ZV], "white", trunk)
hips_ = there(pelvis, "trunk"); SB = lambda a, v: spot_in("shorts", (turned(a) + math.pi) / math.tau, v)
ZH = [1.060, 1.030, 1.00, .975, .950, .925, .900, .880, .860, .840, .820, .800, .788, .778, .769, .763, .760]
surface([[(lambda p: p if z > .78 else around(z, a, -.014 * (.78 - z) / .02))(around(z, a, .0012)) for a in ANGLES] for z in ZH], "lace", hips_, lambda i, j: .42); k0 = len(V) - len(ZH) * ROUND - 2
for i, z in enumerate(ZH):
    for j, a in enumerate(ANGLES):
        SPOT[k0 + i * ROUND + j] = SB(a, .34 + .61 * (z - .75) / .31)
        if z < .83: SMOOTHED[k0 + i * ROUND + j] = tuple(Vector((math.sin(a), -math.cos(a), 0)).normalized())
# collar: open in front in a small notch, a little higher behind
def neck(t, a, off=0):
    b = (1 - math.cos(a)) / 2; top = .0430 - .0300 * max(0, 1 - abs(turned(a)) / .26) ** .9 - .004 * b; rx, f, k = .0440 - .0060 * t + off, -.0375 + .0105 * t - off, .0490 - .0040 * t + off; return T(math.sin(a) * rx, (f + k) / 2 - math.cos(a) * (k - f) / 2, 1.2480 + .0160 * b + top * t)
AN = np.linspace(-math.pi, math.pi, 28 if LOW else 44, False); CT = ((0, -.006), (0, .001), (.33, .0015), (.66, .0012), (1, .0008), (1, -.0030), (.6, -.0040))
rings_on([[neck(t, a, o) for a in AN] for t, o in CT], [[spot_in("collar", (a + math.pi) / math.tau, t) for a in AN] for t, _ in CT], "red", trunk)

# ---------------------------------------------------------------- ornaments cut out of the sheet: outline in pixels, a little raised, its drawing from the same place of the sheet
@whole
def ornament(stamp, outline, at, tie, high=.0045, colour="gold", back_=-.002, kind="CLOTH", rise=.65, px=None):
    """outline: round points (column, row); at(column, row, off): the place on her body."""
    q = np.array(outline, float); c = q.mean(0); rings = [(1.0, back_), (1.0, high * .55), (rise, high)]; flip = px or (lambda x, y: (x, y)); first = len(V)
    loft([[at(*(c + (p - c) * k), o) for p in q] for k, o in rings], colour, tie, kind)
    if len(V) > first: spotted(first, [on_stamp(stamp, *flip(*(c + (p - c) * min(k, .97)))) for k, o in rings for p in q] + [on_stamp(stamp, *flip(*c))] * 2)
def oval(cx, cy, rx, ry, n=12): return [(cx + rx * math.cos(a), cy + ry * math.sin(a)) for a in np.linspace(0, math.tau, n, False)]
def petals(cx, cy, r, lobes, n=24, deep=.38, turn_=0): return [(cx + r[0] * math.sin(a) * k, cy - r[1] * math.cos(a) * k) for a in np.linspace(0, math.tau, n, False) for k in [1 - deep * (.5 - .5 * math.cos(lobes * (a - turn_)))]]
@whole
def tassel(pts, r, tie, colour="cord", to=None, cap="gold", knob=.45):
    """A tassel along a chain of places: knob, then threads that open downwards. to: into the grown body."""
    q = flow(pts, 7 if LOW else 11); n = len(q); m = 8 if LOW else 12; rings = []; to = to or (lambda p: U(p)); wide = lambda t: r * (.34 + .50 * step(0, .22, t) + .20 * t - .10 * step(.9, 1, t))
    fr = frames([tuple(p) for p in q])
    for i, (p, a, b) in enumerate(fr): t = i / (n - 1); rings.append([to(p + (a * math.cos(g) + b * math.sin(g)) * wide(t) * (1 + .10 * math.cos(4 * g) * t)) for g in np.linspace(0, math.tau, m, False)])
    first = len(V); loft(rings, colour, tie)
    if len(V) > first: tone(first, [m] * n, lambda i, u: .50 + .26 * math.cos(math.tau * 4 * u) - .14 * (i < 2))
    p0 = q[0]; first = len(V); ball(to(p0), tuple((to(p0 + U((r * knob * 1.5, 0, 0)) ) - to(p0)).length for _ in range(3)), cap, tie, n=8, m=6)
def cord(pts, r, tie, to=None, colour="cord"): global WHOLE; old, WHOLE = WHOLE, True; to = to or (lambda p: U(p)); tube([to(p) for p in flow(pts, 5 if LOW else 9)], lambda t: r, colour, tie, sides=5); WHOLE = old
def to_(name): return bound(name)
on_front = lambda px, py, off=0: front((px - 229.5) * PX, Zy(py), off)
ornament("clasp", petals(229.5, 193.5, (14.0, 7.6), 6, 30, .16, math.pi / 2), lambda x, y, o: on_front(x, y, o + .0035), trunk, .0060)
KN = petals(199, 455.5, (12.5, 11.0), 4, 24, .42)          # the knot of red cord: three loops
KN2 = petals(199, 455.5, (14.5, 9.5), 2, 24, .50, math.pi / 2)          # on the boots: two loops
def red_knot(at, tie, k=1.0, form=KN): ornament("rknot", form, lambda x, y, o: at((x - 199) * k * PX, -(y - 456) * k * PX, o * k), tie, .0070, "cord", rise=.55)

# ---------------------------------------------------------------- sash and belts
SR = [(262, -.006), (262, .0045), (265, .0062), (272, .0066), (280, .0064), (290, .0064), (298, .0066), (304, .0074), (307, .0068), (307, -.004)]
rings_on([[around(Zy(r + (1.5 * math.cos(a) if r > 300 else 0)), a, o) for a in ANGLES] for r, o in SR], [[on_sash(a, (SASH0 - r) / (SASH0 - SASH1)) for a in ANGLES] for r, o in SR], "red", hips_)
def belt(row_, off, high, colour="leather", thick=.0045, tie=hips_):
    """A band of leather round her; row_(a): the row of the sheet on which its middle lies."""
    first = len(V); R_ = ((-.5, -.004), (-.5, thick * .6), (-.36, thick), (.36, thick), (.5, thick * .6), (.5, -.004)); surface([[around(Zy(row_(a) + h * high), a, off + o) for a in ANGLES] for h, o in R_], colour, tie, lambda i, j: .46 + .24 * (abs(i - .5) < .2) + .10 * math.cos(j * math.tau * 3))
belt(lambda a: 285, .0080, 8.5); LOWBELT = lambda a: 310.5 - 9.5 * math.sin(a) + 2 * math.cos(a); HIGHBELT = lambda a: (lambda k: LOWBELT(a) * k + (309 + 8.0 * math.sin(a) + math.cos(a)) * (1 - k))(step(-.35, .45, math.cos(a)))          # in front both lie one upon the other, behind they cross
belt(HIGHBELT, .0110, 6.5); belt(LOWBELT, .0160, 7.5)
on_sash_front = lambda px, py, o=0: front((px - 229.5) * PX, Zy(py), .0125 + o)
ornament("chain", petals(229.5, 285, (11.5, 9.0), 4, 24, .30), on_sash_front, hips_, .0060); ornament("chain", petals(258.5, 285, (9.0, 10.0), 4, 24, .25), on_sash_front, hips_, .0070)
for x, rx, ry in ((214, 4.4, 3.6), (206, 3.8, 3.0), (199, 3.6, 2.8), (244, 4.4, 3.4)): ornament("chain", oval(x, 285, rx, ry, 10), on_sash_front, hips_, .0050)
def hip_spot(a, row_, off): return around(Zy(row_), a, off)
def frame_at(a, row_, off):
    """Middle, to the side, up and out at a place of the hips, for what is buckled on there."""
    c, d = U(around(Zy(row_), a, off)), U(around(Zy(row_), a + .05, off)); s_ = (d - c).normalized(); u_ = (U(around(Zy(row_ - 3), a, off)) - c).normalized(); return c, s_, u_, s_.cross(u_).normalized()
@whole
def buckle(a, row_, off, w, h, colour="gold", r=.0024):
    c, s_, u_, o_ = frame_at(a, row_, off); line([c + s_ * w * math.copysign(abs(math.cos(t)) ** .6, math.cos(t)) + u_ * h * math.copysign(abs(math.sin(t)) ** .6, math.sin(t)) for t in np.linspace(0, math.tau, 14, False)], r, colour, hips_, closed=True)
buckle(-.62, LOWBELT(-.62), .0230, .0060, .0125, r=.0030); buckle(math.pi - .78, HIGHBELT(math.pi - .78), .0200, .0095, .0125, r=.0030)
# the small case at her left: dark leather with a gold rim
WHOLE = True; c_, s_, u_, o_ = frame_at(1.16, 310, .030); tilt = Matrix.Rotation(.30, 3, o_); s2, u2 = tilt @ s_, tilt @ u_
case = lambda x, y, d: c_ + s2 * x + u2 * y + o_ * d; sq = lambda t, w, h: (w * math.copysign(abs(math.cos(t)) ** .75, math.cos(t)), h * math.copysign(abs(math.sin(t)) ** .75, math.sin(t)))
surface([[case(*(q * k for q in sq(t, .0185, .0290)), d) for t in np.linspace(0, math.tau, 16, False)] for k, d in ((.75, -.020), (1, -.016), (1.04, -.004), (1.0, .006), (.80, .009), (.3, .0095))], "leather", hips_, lambda i, j: .40 + .2 * i)
line([case(*sq(t, .0165, .0265), .0078) for t in np.linspace(0, math.tau, 16, False)], .0034, "gold", hips_, 5, True); WHOLE = False
# the strap that hangs behind her left hip, on the coat and moving with it
def on_back(x, py, off=0):
    """A place on the outer side of the coat seen from behind."""
    s = 1 if x > 0 else -1; ws = np.linspace(0, 1, 60); xs = [coat(s, w, py)[0] * s for w in ws]; k = int(np.argmax(xs)); w = float(np.interp(-abs(x), [-q for q in xs[k:]], ws[k:])); return s, w, coat(s, w, py, off)

# ---------------------------------------------------------------- the coat tail with its fur, and the apron
def tie_coat(s, w, v, p):
    own = step(.02, .14, v); got = {b: x * (1 - own) for b, x in pelvis(p).items()} if own < 1 else {}; c = 8 * w; i = min(7, int(c)); x = c - i; t = max(0, v) * ROWS - .5; r = max(0, min(ROWS - 1, math.floor(t))); y = min(1, max(0, t - r)); n = min(r + 1, ROWS - 1); num = (lambda k: k) if s > 0 else (lambda k: 17 - k)
    for a, q in ((i, 1 - x), (i + 1, x)):
        for b, z in ((r, 1 - y), (n, y)): m = f"Cloth_Skirt_{num(a)}_{b}"; got[m] = got.get(m, 0) + q * z * own
    return best4(got)
VS = np.r_[0, .03, .07, .12, np.linspace(.18, 1, 11 if LOW else 18)]
for s in (1, -1):
    k_first = len(F); cloth(lambda u, v, s=s: (lambda q, u=u, v=v: G(q[0] - s * (.0035 * step(.90, 1, u) if coat_row(u, v) < 364 else 0), q[1], q[2]))(coat(s, u, coat_row(u, v))), VS, 34 if LOW else 60, .0042, lambda u, v, p, s=s: tie_coat(s, u, v, p), "red", "lining", small_skirt, .0085, "gold", tuple(G(0, .02, .60)), light=lambda u, v: .5, uv_out=lambda u, v, s=s: on_coat(s, u, v), uv_in=lambda u, v: spot_in("lining", u, 1 - v), under=lambda u, v: .46 + .16 * math.cos(math.tau * 2.6 * u + .9) - .22 * step(.35, .05, v) - .10 * step(.9, 1, v))
    for i in range(k_first, len(F)):          # above the slit both halves meet in one seam: no gold border there
        p = [V[j] for j in F[i]]
        if C[i] == "gold" and np.mean([q[1] for q in p]) > 0 and max(abs(q[0]) for q in p) < .016 and np.mean([q[2] for q in p]) > Zy(366): C[i] = "red"
    # fur along the hem: a soft roll, and on it tufts of their own, each with its length and its direction. Its normals all look outwards from the hem: so the light lies on it as on one soft thing, and the dark line of the game, which follows the normals, stays thin and does not draw every tuft
    random.seed(7 + s); K_ = 61 if LOW else 97; M_ = 10 if LOW else 12
    def hem_frame(w_):
        """A place of the hem, the way outwards, the way along and how thick the fur is there."""
        p, q = np.array(coat(s, w_, coat_hem(w_))), np.array(coat(s, w_, coat_hem(w_), .01)); o = q - p; o[2] = 0; o /= np.linalg.norm(o); return p + o * .0035 + np.array((0, 0, -.0165 + .004 * w_)), o, np.array((-o[1], o[0], 0)) * s, .0470 - .0065 * w_
    def furry(first, ways):
        for i, (o, n) in enumerate(ways): q = Vector(tuple(o + n + np.array((0, 0, .10)))).normalized(); SMOOTHED[first + i] = tuple(q)
    rings, tints, ties_, ways_ = [], [], [], []
    def on_roll(w, g_a, lift=1.0):
        """A place on the roll and the way out of it."""
        w_ = min(1, max(0, w)); c, o, along_, big = hem_frame(w_); end = math.sqrt(max(.16, 1 - max(0, abs(2 * w_ - 1) - .92) / .085)); n = o * math.cos(g_a) * .72 - np.array((0, 0, 1)) * math.sin(g_a); n = n / np.linalg.norm(n); return c + along_ * (w - w_) * .8 + o * math.cos(g_a) * big * end * .70 * lift - np.array((0, 0, 1)) * math.sin(g_a) * big * end * .86 * lift, n, o, along_, w_
    for i, w in enumerate(np.linspace(-.014, 1.014, K_)):
        r = []; tt = []; bump = 1 + .05 * math.sin(i * 1.9) + .05 * math.sin(i * .83 + 1); far_i = i * 96 / (K_ - 1)
        for k in range(M_): g_a = math.tau * k / M_; p, n, o, along_, w_ = on_roll(w, g_a, bump + .04 * math.sin(2.3 * i + 2 * k)); r.append(G(*p)); streak = math.sin(far_i * 1.45 + .55 * k + 1.3 * math.sin(far_i * .31)) + .5 * math.sin(far_i * 2.6 - .4 * k); ways_.append((o * .35 + along_ * .10 * streak, n)); tt.append(min(.95, .66 + .22 * max(0, math.cos(g_a + .25)) ** 1.5 - .26 * max(0, math.sin(g_a)) + .06 * streak))
        rings.append(r); tints.append(tt); ties_ += [tie_coat(s, w_, 1, None)] * M_
    it = iter(ties_ + [ties_[0], ties_[-1]]); tie = lambda p: next(it); tie.region = small_skirt; first = len(V); loft(rings, "fur", tie); tone(first, [M_] * K_, lambda i, u: tints[i][int(u * M_ + .5) % M_])
    if len(V) > first: e0, e1 = on_roll(-.014, 0), on_roll(1.014, 0); furry(first, ways_ + [(e0[2], -e0[3]), (e1[2], e1[3])])
    def tuft(w, g_a, long_, wide, lean, rise, t0, t1, drop=.30):
        """One tuft: a flat leaf that begins in the roll, leans along the hem and bends down towards its tip. rise: how far it stands off, t0 and t1: how light its root and its tip are."""
        p, n, o, along_, w_ = on_roll(w, g_a, .90); over = np.cross(along_ * s, n); over = over if over[2] < 0 else -over; over = over if math.sin(g_a) > -.45 else -over; d = n * rise + over * (1 - rise) + along_ * lean; d /= np.linalg.norm(d); side = np.cross(d, n); side /= np.linalg.norm(side); up_ = np.cross(side, d); up_ = up_ if up_ @ n > 0 else -up_; rows = []
        for t, k in ((0, 1.0), (.36, .82), (.72, .40)) if not LOW else ((0, 1.0), (.5, .62)): c = p + d * long_ * t + np.array((0, 0, -1)) * long_ * drop * t * t; rows.append([G(*(c + side * wide * k)), G(*(c + up_ * wide * .50 * k)), G(*(c - side * wide * k)), G(*(c - up_ * wide * .30 * k))])
        R_ = len(rows); tip = G(*(p + d * long_ + along_ * lean * long_ * .18 + np.array((0, 0, -1)) * long_ * drop)); f = [(3, 2, 1, 0)] + [(a * 4 + b, a * 4 + (b + 1) % 4, a * 4 + 4 + (b + 1) % 4, a * 4 + 4 + b) for a in range(R_ - 1) for b in range(4)] + [((R_ - 1) * 4 + b, (R_ - 1) * 4 + (b + 1) % 4, R_ * 4) for b in range(4)]
        q = [v for r in rows for v in r] + [tip]; c0 = sum((U(v) for v in rows[0]), U()) / 4; a_, b_, c_2 = (U(q[x]) for x in f[1][:3])
        if (b_ - a_).cross(c_2 - a_).dot(a_ - c0) < 0: f = [x[::-1] for x in f]
        tie = fixed(tie_coat(s, w_, 1, None)); tie.region = small_skirt; first = len(V); add(q, f, "fur", tie)
        if len(V) > first:
            for x in range(len(q)): t = min(1, (x // 4) / R_) if x < R_ * 4 else 1; m = (n + o * .35 + np.array((0, 0, .10))) * (1 - .55 * t) + d * .75 * t; SMOOTHED[first + x] = tuple(Vector(tuple(m)).normalized())          # a tuft takes the light of the roll it grows out of, and only its tip looks where it points. So the wide grey outline of the game runs on beyond the tip: the fur is light inside, calm grey at its rim, and the rim is torn, not the fur
            for x in range(len(q)): t = min(1, (x // 4) / R_) if x < R_ * 4 else 1; TONE[first + x] = max(.05, min(.98, t0 + (t1 - t0) * t))
    R = random.uniform; many = .55 if LOW else 1
    def tufts(n, g0, g1, l0, l1, w0, w1, lean, rise, t0, t1, drop=.30):
        n = int(n * many); big_ = 1 if many == 1 else 1.35
        for i in range(n): tuft((i + R(.1, .9)) / n, R(g0, g1), R(l0, l1) * R(.7, 1), R(w0, w1) * big_, R(-lean, lean), R(*rise), R(*t0), R(*t1), drop)
    # only the outline is torn, as on the sheet: tufts along the lower and the upper edge. Over the middle there are none, they lay on it like paper teeth; there the streaks are painted on the roll
    tufts(58, .95, 1.60, .013, .025, .0100, .0140, .60, (.35, .65), (.42, .50), (.34, .44), .30)          # the lower edge, in shade
    tufts(30, 1.75, 2.40, .008, .015, .0100, .0135, .50, (.35, .60), (.44, .52), (.36, .44), .25)          # seen from inside
    tufts(58, -1.50, -.95, .008, .015, .0095, .0130, .60, (.30, .60), (.66, .76), (.58, .68), .05)          # the upper edge
    for e in (0, 1):          # both ends: a fan of tufts to all sides
        for i in range(7 if LOW else 13): g_a = -1.2 + 3.2 * i / (6 if LOW else 12) + R(-.15, .15); tuft(e + (.012 - .024 * e) * R(0, 2.2), g_a, R(.009, .016), R(.0100, .0140), (1 if e else -1) * R(.4, 1.0), R(.35, .7), R(.62, .76) - .18 * max(0, math.sin(g_a)), (.66 if g_a < .2 else .56 if g_a < .8 else .42) * R(.9, 1.05), .12)
def tie_apron(u, v, p):
    own = step(.02, .16, v); got = {b: x * (1 - own) for b, x in pelvis(p).items()} if own < 1 else {}; c = min(ACHAINS - 1, max(0, (2 * u - 1 + .88) / 1.76 * (ACHAINS - 1))); i = min(ACHAINS - 2, int(c)); x = c - i; t = max(0, v) * AROWS - .5; r = max(0, min(AROWS - 1, math.floor(t))); y = min(1, max(0, t - r)); n = min(r + 1, AROWS - 1)
    for a, q in ((i, 1 - x), (i + 1, x)):
        for b, z in ((r, 1 - y), (n, y)): m = f"Cloth_Apron_{a}_{b}"; got[m] = got.get(m, 0) + q * z * own
    return best4(got)
cloth(lambda u, v: G(*apron(2 * u - 1, v)), np.r_[0, .04, .09, np.linspace(.16, 1, 9 if LOW else 15)], 12 if LOW else 22, .0038, tie_apron, "red", "lining", small_skirt, .0080, "gold", tuple(G(0, .02, .85)), light=lambda u, v: .5, uv_out=lambda u, v: spot_in("apron", u, 1 - v), under=lambda u, v: .40)
WHOLE = True                                            # the strap, its gold end and the loop of red cord beside it
st_ = [on_back((968 - 926.5) * PX, r, .0060) for r in np.linspace(315, 358, 6)]; way_ = [(s, w, (r - CTOP) / (coat_hem(w) - CTOP)) for (s, w, _), r in zip(st_, np.linspace(315, 358, 6))]
side_ = (np.array(on_back((968 - 922) * PX, 340, .006)[2]) - np.array(on_back((968 - 931) * PX, 340, .006)[2])); side_ /= np.linalg.norm(side_); it = iter([tie_coat(*w, U(G(*q[2]))) for q, w in zip(st_, way_) for _ in range(3)] * 2); tie = lambda p: next(it); tie.region = small_skirt
surface([[G(*(np.array(q[2]) + side_ * h * .0088)) for h in (-1, 0, 1)] for q in st_], "leather", tie, lambda i, j: .44 + .16 * (j == .5), thick=.0035)
e_ = np.array(st_[-1][2]); tie = fixed(tie_coat(*way_[-1], None)); tie.region = small_skirt; add([G(*(e_ + side_ * x * .0098 + np.array((0, .0016 * o + .001, 0)) + np.array((0, 0, z)))) for o in (1.8, -2.2) for x, z in ((-1, .008), (1, .008), (1, -.010), (0, -.021), (-1, -.010))], [(0, 1, 2, 3, 4), (9, 8, 7, 6, 5), (0, 5, 6, 1), (1, 6, 7, 2), (2, 7, 8, 3), (3, 8, 9, 4), (4, 9, 5, 0)], "gold", tie, smooth=False)
# the loop of red cord beside the strap: it comes out from under the belts and hangs over the coat
q_ = [on_back((968 - 938.8 + 3.0 * math.sin(g)) * PX, 327 - 7.5 * math.cos(g), .0060) for g in np.linspace(0, math.tau, 16, False)]; tie = fixed(tie_coat(q_[0][0], q_[0][1], (327 - CTOP) / (coat_hem(q_[0][1]) - CTOP), U(G(*q_[0][2])))); tie.region = small_skirt; line([G(*q[2]) for q in q_], .0021, "cord", tie, 5, True)
x_ = (968 - 938.8) * PX; cord([front(x_, Zy(r), o, True) for r, o in ((299, .0090), (304, .0240), (311, .0250), (318, .0235), (320.5, .0160))], .0024, hips_, to=lambda p: U(p))
WHOLE = False

# ---------------------------------------------------------------- legs: skin, stockings (painted), shorts
N_ = 22 if LOW else 34; AL = np.linspace(-math.pi, math.pi, N_, False)
ZL = np.r_[np.linspace(.812, .54, 13 if LOW else 20), np.linspace(.522, .40, 8 if LOW else 12), np.linspace(.380, .285, 5 if LOW else 8)]
FA = np.linspace(-math.pi, math.pi, 20 if LOW else 30, False)
def sole_edge(d): return float(np.interp(-d, YF, [q[1] for q in FOOT])) * .95
for s, k in ((1, "L"), (-1, "R")):
    w = leg(s); k_leg = len(V); rings_on([[limb(s, z, a, -.010 * step(.780, .812, z)) for a in AL] for z in ZL], [[on_leg(a, z) for a in AL] for z in ZL], "skin", w, "SKIN")
    if len(V) > k_leg: SMOOTHED.update({k_leg + i * N_ + j: tuple(Vector((s * 1.9 * math.sin(a), -math.cos(a), 0)).normalized()) for i, z in enumerate(ZL) if z < Zy(440) for j, a in enumerate(AL)})          # the stockings face the side they lie on more than they do: one even tone in the game, without the hard patches of shade and sun
    # at the back, where the coat covers it on the sheet, the hem lies deeper: a raised thigh pulls it up, and nothing above the leg may show from behind or below
    hem_ = lambda a: Zy(385) - .038 * step(.1, -.9, math.sin(a)) - .034 * step(.10, -.75, math.cos(a)) * (1 - .5 * step(.1, -.9, math.sin(a))) + .0105 * abs(math.sin(5 * a)) ** .85; AS_ = np.linspace(-math.pi, math.pi, 40 if LOW else 80, False); SV_ = ((0, -.006), (0, .0030), (.07, .0032), (.35, .0028), (.60, .0006), (.80, -.0050), (1, -.0140)); up_ = there(pelvis, "pelvis"); upper = there(lambda p, f=leg(s): (lambda t: best4({**{b: x * t for b, x in pelvis(p).items()}, **{b: x * (1 - t) + t * pelvis(p).get(b, 0) for b, x in f(p).items()}}))(step(.84, .90, p[2])), "leg")
    k_short = len(V)
    rings_on([[limb(s, hem_(a) + (.840 - hem_(a)) * t, a, o) for a in AS_] for t, o in SV_], [[SB(a, .30 * t) for a in AS_] for t, _ in SV_], "lace", upper)
    if len(V) > k_short: SMOOTHED.update({k_short + i * len(AS_) + j: tuple(Vector((s * math.sin(a), -math.cos(a), 0)).normalized()) for i in range(len(SV_)) for j, a in enumerate(AS_)})          # even light down to the hem, without a dark patch where the cloth turns under
    # boots: shaft with a notch, foot with a black toe and heel, gold sole and block heel, gold band with a wing over the ankle
    shin = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"J_Bip_{k}_Foot": t})(step(.150, .095, p[2])), "leg"); fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1])), "leg")
    SZ_ = [(0, -.0060), (0, .0005), (.05, .0014), (.15, .0008), (.30, 0), (.44, 0), (.56, 0), (.64, .0032), (.71, -.0016), (.78, .0038), (.85, -.0014), (.91, .0026), (1, .0004)]; low_ = Zy(676); sz = lambda a, t: boot_top(a) + (low_ - boot_top(a)) * t
    rings_on([[shaft(s, sz(a, t), a, o) for a in FA] for t, o in SZ_], [[on_boot(a, .5 + .5 * min(1, max(0, (sz(a, t) - Zy(673)) / (Zy(588) - Zy(673))))) for a in FA] for t, _ in SZ_], "red", shin)
    DS = list(np.interp(np.linspace(0, 1, 13 if LOW else 22), np.linspace(0, 1, len(FOOT)), [q[0] for q in FOOT])); rings_on([[foot(s, d, a) for a in FA] for d in DS], [[on_boot(a, (d + .121) / .193 / 2.04) for a in FA] for d in DS], "red", fw)
    WHOLE = True; z0 = lambda d: float(np.interp(-d, YF, [q[2] for q in FOOT]))
    ds = [.066, .050, .030, .010, -.010, -.030, -.048, -.066, -.084, -.100, -.113, -.121]; edge_ = [(e * sole_edge(d), d) for e, q in ((1, ds), (-1, ds[::-1])) for d in q]; surface([[L(s * (.0565 + x * k_), d, max(.0006 if d < -.03 else 0, z0(d) + h)) for x, d in edge_] for h, k_ in ((-.0075, .93), (-.0055, .97), (-.0010, 1), (.0004, .97))], "gold", fw, lambda i, j: .02 + .62 * (i > .5))
    hl = lambda t: [(x * (.0230 - .0095 * t), .0480 - .0060 * t + y * (.0250 - .0110 * t)) for x, y in ((-1, -.75), (-.6, -1), (.6, -1), (1, -.75), (1, .5), (.65, 1), (-.65, 1), (-1, .5))]; surface([[L(s * (.0565 + x), y, z) for x, y in hl(t)] for z, t in ((.0555, 0), (.040, .5), (.018, .85), (.004, .95), (.0005, .92))], "gold", there(rigid(f"J_Bip_{k}_Foot"), "leg"), lambda i, j: .52 + .36 * math.cos(math.tau * j + .8))
    WHOLE = False; foot_ = there(rigid(f"J_Bip_{k}_Foot"), "leg")
    def band(a, h, off=0):
        """The gold band over the instep: it points up in front and runs back to the disc at the outer ankle."""
        q = min(1, abs(a) / 1.75); d = -.0330 + .046 * q ** 1.25 + h * (.0270 if h > 0 else .0190) * (1 - .74 * q) + .0120 * max(0, h) * max(0, 1 - abs(a) / .6); return foot(s, d, a, .0075 + off)
    AB = np.linspace(-1.75, 1.75, 15 if LOW else 25)
    surface([[band(a, h, .0016 * (abs(h) < .9)) for a in AB] for h in (-1, -.6, 0, .6, 1)], "gold", foot_, lambda i, j: .46 + .40 * g_(abs(2 * j - 1), .0, .10) + .20 * g_(abs(2 * j - 1), .45, .10) - .30 * (abs(2 * i - 1) > .9), thick=.0075)
    ank = lambda px, py, o=0: L(s * (.0565 + .0345 + o), (px - 490) * PX + .004, Zy(py)); ornament("wing", oval(500.5, 686, 7.2, 7.2, 14), ank, foot_, .0080)
    ornament("wing", [(503, 689), (510, 690), (517, 687), (522, 680), (523, 671), (525.5, 661), (525.5, 650), (522, 655), (518, 663), (512, 668), (506, 672), (501, 679)], lambda x, y, o: ank(x, y, o - .002 + (.10 * max(0, 680 - y) + .010 * max(0, 680 - y) ** 1.9 * .55) * PX), foot_, .0050, rise=.5)
    red_knot(lambda x, y, o: (lambda z: shaft(s, z, 0, .0035 + o * .8))(Zy(617) + y) + U((x * 1.0 / .97, 0, 0)), shin, .72, KN2)
    for q in (1, -1): WHOLE = True; surface([[shaft(s, Zy(r), 0, .0045 + .002 * (o > 0)) + U(((q * (1.0 + .11 * (r - 620)) + o * (1.1 + .05 * (r - 620))) * PX, 0, 0)) for o in (-1, 0, 1)] for r in (622, 628, 634, 640)], "cord", shin, lambda i, j: .62 - .3 * abs(2 * j - 1), thick=.0035); WHOLE = False
    # the knot of red cord on the thigh with two short tails
    nm = "Thigh_ribbon" if s < 0 else "Thigh_band"; pts = DROP[nm][1]; to = bound(f"J_Bip_{k}_UpperLeg"); th = fixed({f"{nm}_0": 1}); red_knot(lambda x, y, o: to((s * 30.5 * PX + x, pts[0][1] - .0010 - o, Zy(456) + y)), th)
    tie = there(follow(nm, [to(p) for p in pts]), None)
    for q in (1, -1): tassel([(s * 30.5 * PX + q * x * PX, y - .004, Zy(r)) for x, y, r in ((1.5, pts[1][1], 463), (3.0, pts[2][1], 471), (4.5, pts[3][1], 482))], .0072, tie, to=to, cap="cord")

# ---------------------------------------------------------------- arms: cape sleeve, white sleeve, cuff, plate, guard
HO = np.linspace(0, math.tau, 22 if LOW else 34, False); back_arm = lambda s, q: A(*turned_back(s, q))
for s, k in ((1, "L"), (-1, "R")):
    w = arm(s); fore = there(rigid(f"J_Bip_{k}_LowerArm"), "arm"); hand = there(rigid(f"J_Bip_{k}_Hand"), "arm"); upper = there(rigid(f"J_Bip_{k}_UpperArm"), "arm"); root_ = there(lambda p, f=w: (lambda t: best4({**{b: x * t for b, x in f(p).items()}}))(1), "arm")
    HC = np.array(sorted(set(np.round(HO, 4)) | {1.49, 1.535, 1.565, 1.62, math.tau - 1.62, math.tau - 1.565, math.tau - 1.535, math.tau - 1.49})); VC = [(0, -.012), (0, -.002), (.12, 0), (.28, 0), (.45, 0), (.62, 0), (.78, 0), (.90, 0), (1, 0), (1, -.0034), (.80, -.0036), (.5, -.0036)]
    rings_on([[back_arm(s, cape(a, v, o)) for a in HC] for v, o in VC], [[spot_in("cape", a / math.tau, 1 - v if i < 9 else .55) for a in HC] for i, (v, o) in enumerate(VC)], "red", w)
    LS = [.085, .105, .125, .145, .165, .185, .200, .215, .230, .245, .260, .275, .290, .305, .318, .325]; rings_on([[back_arm(s, round_arm(SLEEVE, l, a, .0016 * math.sin(3 * a + 40 * l))) for a in HO] for l in LS], [[spot_in("sleeve", a / math.tau, (.325 - l) / .24) for a in HO] for l in LS], "white", w)
    CV = [(.9, -.012), (.60, -.0060), (.30, -.0052), (.05, -.0040), (0, -.0030), (0, 0), (.08, .0006), (.3, .0006), (.55, .0002), (.8, 0), (.95, -.0004), (1, -.0020), (1, -.010), (1, -.0200)]
    rings_on([[back_arm(s, cuff(a, v, o)) for a in HO] for v, o in CV], [[spot_in("cuff", a / math.tau, 1 - v if 3 < i < 12 else .08) for a in HO] for i, (v, o) in enumerate(CV)], "red", fore)
    WHOLE = True; wrist = lambda table, colour, light: surface([[back_arm(s, hanging_arm(l, .006 - .009 * step(.372, .392, l) + math.cos(a) * r, .0185 - math.sin(a) * r * 1.05)) for a in HO] for l, r in table], colour, fore, light)
    wrist(((.350, .0215), (.372, .0225), (.386, .0230), (.396, .0215)), "black", lambda i, j: .44 + .12 * math.cos(math.tau * j)); wrist(((.3800, .0240), (.3815, .0292), (.3880, .0300), (.3945, .0294), (.3960, .0240)), "cord", lambda i, j: .50 + .14 * math.cos(9 * i)); WHOLE = False          # the black glove begins under the cuff, a band of red cord lies round the wrist
    PU, PV = np.linspace(-1, 1, 15 if LOW else 25), np.linspace(0, 1, 11 if LOW else 18); sp = lambda q, s=s: SV(s, turned_back(s, q, PLATED)); pw = fixed({f"Fix_{k}_Deltoid": .65, f"J_Bip_{k}_Shoulder": .35}); pw.region = small_sleeve
    # a second, lower leaf comes out from under the plate; a strap hangs over each of its ends
    grid = [[sp(leaf_(u, v)) for u in (PU if s > 0 else PU[::-1])] for v in (0, .5, 1)]; surface(grid, "gold", pw, lambda i, j: .40 + .30 * g_(j, .5, .06) + .16 * i, thick=.0045); rim_ = [(u, 1, 0) for u in np.linspace(-1, 1, 13)]; tube([sp(leaf_(*q)) for q in rim_], lambda t: .0024, "gold", pw, sides=5)
    for q in (-1, 1):
        u0, u1 = .74, .62; g = [[sp(leaf_(q * u, t, .0050)) for u in ((u0, u1) if (q < 0) == (s > 0) else (u1, u0))] for t in (.25, .65, 1.02, 1.20)]; WHOLE = True; surface(g, "gold", pw, lambda i, j: .58 + .22 * g_(i, .9, .12) - .18 * g_(i, .68, .05), thick=.0050); WHOLE = False
    grid = [[sp(plate(u, v)) for u in (PU if s > 0 else PU[::-1])] for v in PV]; rings_on(grid, [[spot_in("plate", (u + 1) / 2, 1 - v) for u in (PU if s > 0 else PU[::-1])] for v in PV], "gold", pw, thick=.0050)
    around_ = lambda rim, r: (lambda first: (tube([sp(plate(u, v, .0006)) for u, v in rim], lambda t: r, "gold", pw, sides=5), TONE.update({i: .76 if (i - first) % 5 in (0, 1) else .50 for i in range(first, len(V))})))(len(V))
    around_([(u, 0) for u in np.linspace(-1, 1, 15 if LOW else 25)], .0032); around_([(u, 1.0) for u in np.linspace(-1, 1, 15 if LOW else 25)], .0034)
    # the flange ends in front and behind in a scroll
    for u in (-1, 1):
        WHOLE = True; c = np.array((.1115, PY_ + u * .0610, 1.1955)); turn_ = lambda t: math.pi * .92 + math.tau * 1.6 * t; far_ = lambda t: .0165 * (1 - t) ** .85 + .0018
        roll_ = [sp(tuple(c + np.array((math.cos(turn_(t)) * far_(t), u * (.0005 + .0065 * t), math.sin(turn_(t)) * far_(t) * 1.02)))) for t in np.linspace(0, 1, 18 if LOW else 30)]; first = len(V); tube(roll_, lambda t: .0058 - .0026 * t, "gold", pw, sides=6); TONE.update({i: .80 if (i - first) % 6 in (0, 1) else .50 for i in range(first, len(V))}); WHOLE = False
    dome_ = lambda px, py: (lambda q: .0062 * max(0, 1 - ((q - .26) / .28) ** 2, 1 - ((q - .78) / .25) ** 2) * (1 - .9 * min(1, abs(px - 498) / 11)))((py - 347.5) / 40); guard_ = lambda px, py, o=0: back_arm(s, hanging_arm((1.195 - Zy(346.5 + (py - 347.5) * .84)) / math.sin(LOWERED) + .012, o + (lambda q: .0235 - .0170 * q + .0062 * q * q)((py - 347.5) / 40) + dome_(px, py) + .0030 * (1 - abs(px - 498) / 11), (px - 490) * PX)); ornament("guard", [(499, 347.5), (502.5, 352.5), (507.5, 358.5), (508, 362), (503.5, 368.5), (504.5, 372), (509, 377.5), (503.5, 381), (498, 387.5), (493, 381.5), (487, 377), (491.5, 371.5), (492, 368), (488, 361.5), (488.5, 358), (494.5, 352)], guard_, hand, .0045, rise=.5)
    # the small tassel at the hem of the cape sleeve, on the outside of the arm, and the knot with a tassel before the armhole
    nm = f"Ribbon_cape{k}"; pts = DROP[nm][1]; to = bound(f"J_Bip_{k}_UpperArm"); tie = there(follow(nm, [to(turned_back(s, (abs(p[0]), p[1], p[2]))) for p in pts]), None); tassel([(abs(p[0]), p[1], p[2]) for p in pts[1:]], .0085, tie, to=lambda p, s=s, to=to: to(turned_back(s, tuple(p))), cap="cord"); cord([(abs(p[0]), p[1], p[2]) for p in pts[:2]], .0022, tie, to=lambda p, s=s, to=to: to(turned_back(s, tuple(p))))
    nm = f"Ribbon_chest{k}"; pts = DROP[nm][1]; to = bound("J_Bip_C_UpperChest"); tie = there(follow(nm, [to(p) for p in pts]), None); red_knot(lambda x, y, o: to((pts[0][0] + x, pts[0][1] - .004 - o, pts[0][2] + y)), tie, .92); tassel(pts[1:], .0100, tie, to=to, cap="cord")

# ---------------------------------------------------------------- what hangs from belt and coat
pts = DROP["Ribbon_hip"][1]; to = bound("J_Bip_C_Hips"); tie = there(follow("Ribbon_hip", [to(p) for p in pts]), None); kx = .0115; flat_ = lambda px, py, o=0: to((.094 + (px - 269) * PX, float(np.interp(py, (322, 366), (-.1180, -.1130))) - o, Zy(py)))
for q_ in (1, -1): WHOLE = True; line([flat_(269 + q_ * x, y, .0035) for x, y in ((2.5, 334.0), (7.0, 330.2), (12.5, 328.6), (16.6, 331.0), (17.6, 335.4), (15.6, 339.8), (11.0, 341.4), (6.0, 339.2), (2.5, 336.6))], .0034, "gold", tie, 5, True); WHOLE = False          # two open loops, wide to the outside
ornament("knot", petals(269, 328.2, (6.4, 6.4), 5, 20, .22), flat_, tie, .0095); ornament("knot", oval(269, 328.2, 2.6, 2.6, 8), lambda px, py, o=0: flat_(px, py, o + .007), tie, .0050, colour="leather"); ornament("knot", petals(269, 336.8, (5.0, 5.4), 4, 16, .30), flat_, tie, .0090); ornament("knot", petals(269, 344.2, (3.8, 3.8), 4, 16, .25), flat_, tie, .0075)          # above them a small flower, below a bead
for y, r in ((322, 4.2), (350.5, 3.4), (357, 2.8), (363, 3.2)): ornament("knot", oval(269.5, y, r, r, 9), lambda px, py, o=0: flat_(px, py, o + .001), tie, .0070)
tassel([(.0945, -.1130, Zy(r)) for r in (367, 380, 396, 417)], .0155, tie, to=to)
for k in "LR": nm = f"Ribbon_hem{k}"; pts = DROP[nm][1]; x_, y_, _ = pts[0]; tie = there(follow(nm, [to(p) for p in pts]), None); cord(pts[:2], .0036, tie, to); ornament("knot", [(269 + (a - 269) * 1.0, b) for a, b in petals(269, 335.5, (17.5, 13.0), 4, 28, .48)], lambda px, py, o, x_=x_, y_=y_: to((x_ + (px - 269) * PX * .60, y_ + o, Zy(531) - (py - 335.5) * PX * .60)), tie, .0060); tassel([(x_, y_, Zy(r)) for r in (540, 551, 564, 579)], .0135, tie, to=to)

# ---------------------------------------------------------------- the sword
kw = fixed({"Katana": 1}); WHOLE = True
ys = BLADE[0:1] + [(y, *map(float, blade_edge(y))) for y in np.linspace(345, 700, 16 if LOW else 30)] + BLADE[-3:]; rings = []; at = []
for y, x0, x1 in ys:
    w_ = x1 - x0; row_ = [(x0, 0), (x0 + w_ * .25, .0038), (x0 + w_ * .80, .0052), (x1, .0034), (x1, -.0034), (x0 + w_ * .80, -.0052), (x0 + w_ * .25, -.0038)]; th = min(1, w_ / 16); rings.append([sword(x, y, d * th) for x, d in row_]); at += [on_stamp("blade", min(x1 - .4, max(x0 + .4, x)), y) for x, d in row_]
first = len(V); loft(rings, "blade", kw); spotted(first, at + [at[3], at[-4]])
def plate_of(stamp, outline, t, mid=None, rise=.5):
    """A flat piece of the sword, the same on both sides, thicker in its middle. outline: pixels, round."""
    q = np.array(outline, float); c = q.mean(0) if mid is None else np.array(mid, float); rings = [[sword(*(c + (p - c) * k), d) for p in q] for k, d in ((rise, -t), (1, -t * .45), (1, t * .45), (rise, t))]; first = len(V); loft(rings, "gold", kw); spotted(first, [on_stamp(stamp, *(c + (p - c) * min(.97, k))) for k in (rise, 1, 1, rise) for p in q] + [on_stamp(stamp, *c)] * 2)
plate_of("hilt", [(1223, 244), (1229, 252), (1236, 260), (1250, 267), (1264, 279.5), (1257, 290), (1246, 284), (1240, 284), (1223, 294), (1206, 284), (1199, 284), (1189, 290), (1181.5, 279.5), (1195, 267), (1210, 260), (1217, 252)], .0200, (1223, 270), .55)
loft_ = [(284, 1205.5, 1239.5), (296, 1203, 1241.5), (301, 1201.5, 1243), (306, 1204, 1241), (318, 1204.5, 1240), (328, 1205.5, 1239.5), (334, 1205.5, 1239)]; rings = [[sword(x, y, d) for x, d in ((x0, 0), (x0 + 6, .0085), (x1 - 6, .0085), (x1, 0), (x1 - 6, -.0085), (x0 + 6, -.0085))] for y, x0, x1 in loft_]; first = len(V); loft(rings, "gold", kw); spotted(first, [on_stamp("hilt", x, min(y, 329)) for y, x0, x1 in loft_ for x in (x0 + .5, x0 + 6, x1 - 6, x1 - .5, x1 - 6, x0 + 6)] + [on_stamp("hilt", 1223, 290), on_stamp("hilt", 1223, 325)])
NG = 10; GR = [(68, .0135, 8.5), (73, .0135, 8.5), (78, .0125, 8.2), (84, .0115, 7.6), (120, .0110, 7.3), (160, .0110, 7.2), (200, .0112, 7.5), (235, .0120, 7.8), (246, .0130, 8.4)]; rings = [[sword(1222.5 + math.cos(g) * rx, y, math.sin(g) * ry) for g in np.linspace(0, math.tau, NG, False)] for y, ry, rx in GR]; first = len(V); loft(rings, "leather", kw); spotted(first, [on_stamp("hilt", 1222.5 + math.cos(g) * rx * .95, y) for y, ry, rx in GR for g in np.linspace(0, math.tau, NG, False)] + [on_stamp("hilt", 1222.5, 72), on_stamp("hilt", 1222.5, 250)])
def holed(outer, inner, t):
    """A flat ring: the pommel with its round opening."""
    n = len(outer); r = [[sword(*p, d) for p in q] for q, d in ((outer, -t * .5), (outer, t * .5), (inner, t), (inner, -t))]; first = len(V); add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % 4 * n + (i + 1) % n, (a + 1) % 4 * n + i) for a in range(4) for i in range(n)], "gold", kw); spotted(first, [on_stamp("hilt", *(np.array(p) * (.96 if q is outer else 1) + np.array((1223, 54)) * (.04 if q is outer else 0))) for q in (outer, outer, inner, inner) for p in q])
holed([(1223, 30), (1226.5, 37), (1231, 42), (1230, 45), (1236, 50), (1241, 61), (1234, 61), (1230, 66), (1229, 70), (1217, 70), (1216, 66), (1212, 61), (1205, 61), (1210, 50), (1216, 45), (1215, 42), (1219.5, 37)], [(1223 + 6.2 * math.sin(a), 56.5 - 6.2 * math.cos(a)) for a in np.linspace(0, math.tau, 17, False)], .0080)
to = lambda p: U(p)
def on_blade_ribbon(name, n, knot_):
    """A silk ribbon from the bindings of the blade with a gold knot and a tassel."""
    pts = CHARM[name]; tie = follow(name, pts); q = flow(pts[:n], 7 if LOW else 11); wide = lambda t: (5.2 + 1.6 * t) * PX / HELD; surface([[U(p) + U((0, 0, 1)) * wide(i / (len(q) - 1)) * h for h in (-1, 0, 1)] for i, p in enumerate(q)], "red", tie, lambda i, j: .54 - .26 * step(.25, 0, i) + .12 * (2 * j - 1), thick=.0030)
    c = U(pts[n - 1]); ornament("knot", petals(269, 335.5, (17.5, 13.0), 4, 24, .48), lambda px, py, o: c + U((o if knot_ > 0 else -o, -(py - 335.5) * PX * .62 / HELD - .006, (px - 269) * PX * .62 / HELD)), tie, .0120, back_=-.0100); tassel([c + U((0, -.022, 0)), *pts[n:]], .0200, tie)
on_blade_ribbon("Charm_left", 4, -1); on_blade_ribbon("Charm_right", 5, 1)
tie = follow("Charm", CHARM["Charm"]); tube([tuple(p) for p in flow(CHARM["Charm"][:3], 6)], lambda t: .0042, "cord", tie, sides=6); tassel(CHARM["Charm"][2:], .0190, tie, cap="cord"); WHOLE = False

# ---------------------------------------------------------------- hair
def one_light(first, way):
    """Which way the hair made since first faces the light: "head": what is combed over the head takes the normals of the head, so one band of light runs round it; "side": plait and long hair have only their painted light."""
    for i in range(first, len(V)): SMOOTHED[i] = way
AZ = np.linspace(-180, 180, 60 if LOW else 96, False); k0 = len(V)
def rows_of(az): lo = low_edge(az); a = max(lo + 6, 8); return np.r_[np.linspace(lo, a, 4 if LOW else 6)[:-1], np.linspace(a, a + 34, 9 if LOW else 14), np.linspace(a + 34, 88, 5 if LOW else 8)[1:]]
E_ = [rows_of(az) for az in AZ]; rows_ = [[crown(az, E_[j][i], 0) for j, az in enumerate(AZ)] for i in range(len(E_[0]))]; flat_ = [[tuple(CROWN + (np.array(p) - CROWN) * .88) for p in rows_[0]]] + rows_
surface([[H(*p) for p in r] for r in flat_], "hair", HEADW, lambda i, j: .5, "HAIR"); one_light(k0, "head")
for i in range(len(flat_)):
    for j, az in enumerate(AZ): SPOT[k0 + i * len(AZ) + j] = on_crown_(az, E_[j][max(0, i - 1)])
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
for i in range(len(PIECES)): n, m = (12, 6) if LOW else (20, 9); g = piece_grid(i, n, m); flat_piece(PIECES[i][0], [[(p, spot_in(f"piece{i}", b / (m - 1), a / (n - 1))) for b, p in enumerate(r)] for a, r in enumerate(g)], g[2][0][0] > g[2][-1][0], .0024)
def low_light(v, most=.36):
    """A way that looks up by no more than this: higher up the game draws its light band across the strand."""
    v = v.normalized(); f = U((v.x, v.y, 0)); f = f.normalized() if f.length > .05 else U((0, 1, 0)); z = max(-.9, min(most, v.z)); return tuple(f * math.sqrt(1 - z * z) + U((0, 0, z)))
def blade_lock(name, pts, wide, field="sidelock", tie=None, thick=.34, out=None, shape=None, n=None, lie="head", root=.5):
    """A single strand: broad and flat towards the head, pointed at its end, with painted lines along it."""
    n = n or (11 if LOW else 16); q = flow(pts, n); m = 8; rings = []; at = []; shape = shape or (lambda u: min(1, root + 1.8 * u) * (1 - max(0, (u - .50) / .50) ** 1.5))
    for i in range(n):
        u = i / (n - 1); p = U(q[i]); d = U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); o = U(out(p) if out else (p.x, p.y - .01, .4 * (p.z - 1.40))); o = (o - d * o.dot(d)).normalized(); a = d.cross(o); r = max(.0006, wide * shape(u))
        rings.append([H(*(p + a * math.cos(g) * r + o * math.sin(g) * r * thick)) for g in np.linspace(0, math.tau, m, False)]); at += [spot_in(field, .5 + .5 * math.cos(g), u) for g in np.linspace(0, math.tau, m, False)]
    global WHOLE
    old, WHOLE = WHOLE, True; first = len(V); loft(rings, "hair", tie or there(follow(name, [H(*c) for c in CHAINS_[name]]), None), "HAIR"); spotted(first, at + [spot_in(field, .5, 0), spot_in(field, .5, 1)]); one_light(first, lie)
    if len(V) > first:          # the dark line of the game follows the normals: at the tip they look back along the strand, so the line ends in a point as the strand does, not in a blunt club
        for i in range(n - 5, n):
            d = U(q[min(i + 1, n - 1)] - q[i - 1]).normalized(); k = step(n - 6, n - 2, i); p = U(q[i]); o = U((p.x, p.y - .02, 0)).normalized()
            for j in range(m): SMOOTHED[first + i * m + j] = low_light(most=.36 - .50 * k, v=(U(rings[i][j]) - sum((U(c) for c in rings[i]), U()) / m).normalized() * (1 - k) * .9 + o * (.3 if j <= m // 2 else -.3) - d * 1.2 * k)
        SMOOTHED[first + n * m + 1] = low_light(o * .4 - d, -.14)
    WHOLE = old
for name, wide in dict(Hair_lock_longR2=.0230, Hair_lock_flick0=.0082, Hair_lock_thinL=.0060).items(): blade_lock(name, SIDE[name], wide, lie="side" if "thin" in name or "R2" in name else "head", thick=.30 if wide > .01 else .5, root=.5 if name == "Hair_lock_longR" else .06)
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
plait(through(TEMPLE), lambda t: .0125 + .0015 * t, lambda t: .0085, 4.5, HEADW, lambda c: U((c.x, c.y - .01, .9 * (c.z - 1.40))), begin=.5)
pts = CHAINS_["Hair_braidL"]; tie = there(follow("Hair_braidL", [H(*q) for q in pts]), None); plait(through(pts[:8]), lambda t: .0140 - .0030 * t, lambda t: .0105 - .0025 * t, 5, tie, lambda c: U((.45, -.88, .1)), begin=.8)
q7 = np.array(pts[7]); cord([q7 + np.array((0, 0, .004)), q7 + np.array((.0005, -.002, -.006))], .0088, tie, to=lambda p: H(*p)); blade_lock("Hair_braidL", [pts[7], pts[8], pts[9], (.0775, -.093, 1.190)], .0125, tie=tie, thick=.7, out=lambda p: U((.3, -.95, .1)), lie="side", n=8 if LOW else 12)
# the long hair: one sheet whose lower edge is torn into points, and strands over it that part from it
def on_mane(u, z):
    c = min(MANES - 1, max(0, (u - MU[0]) / (MU[1] - MU[0]))); i = min(MANES - 2, int(c)); x = c - i; t = float(np.interp(-z, [-q for q in MPZ], range(len(MPZ)))) - .5; j = max(0, min(len(MPZ) - 2, math.floor(t))); y = min(1, max(0, t - j)); n = min(j + 1, len(MPZ) - 2); h = step(1.330, 1.385, z); got = {"J_Bip_C_Head": h}
    for a, p in ((i, 1 - x), (i + 1, x)):
        for b, q in ((j, 1 - y), (n, y)): m = f"Hair_mane{a}_{b}"; got[m] = got.get(m, 0) + p * q * (1 - h)
    return best4(got)
def wall():
    """The long hair as one body: broad waves pressed into it, its seams painted; only its last quarter parts into soft points that lean to the side."""
    us = np.linspace(-1, 1, 79 if LOW else 131); N = len(us); R = 17 if LOW else 26; TIPS_ = 8; LONG_ = (8, 24, 33, 27, 36, 29, 25, 9); part = lambda u: (u + 1) / 2 * TIPS_ + .30 * math.sin(7 * u) * (1 - u * u); lean = lambda k: (1 if k > TIPS_ // 2 else -1) * (1 if k % 3 else -.8) * (.5 + .5 * min(1, k, TIPS_ - 1 - k))
    peak = lambda k: .5 + .30 * (1 if lean(k) > 0 else -1)
    def low(u):          # a lock is a broad claw: its outer side a long round bow, its inner side hollow and short, so that the tip bends to where it leans
        k = min(TIPS_ - 1, int(part(u))); f = part(u) - k; m = peak(k); x = f / m if f < m else (1 - f) / (1 - m); long_side = (f < m) == (m > .5); return 236 + (11 + LONG_[k]) * (x ** .78 if long_side else x ** 1.8)
    def spot(u, v):
        k = min(TIPS_ - 1, int(part(u))); q = 118 + (low(u) - 118) * v; z = 1.4250 + (Zy(low(u)) - 1.4250) * v; last = step(226, 268, q); wave = .0050 * math.sin(part(u) * math.tau / 1.5 + 2.2 * v) * step(.15, .55, v) * (1 - .6 * last); p = mane(u, z, wave); return (p[0] + lean(k) * 21 * PX * last ** 1.9, p[1] + (.008 + .008 * (k % 2)) * last ** 2, p[2])
    g = [[spot(u, v) for u in us] for v in np.linspace(0, 1, R)]; ins = [[(p[0] * .97, p[1] - .010 * (1 - .75 * i / (R - 1)), p[2]) for p in r] for i, r in enumerate(g)]; o = R * N; f = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]
    flat_ = [(u, p[2]) for r in g for u, p in zip(us, r)]; ties_ = [on_mane(u, z) for u, z in flat_]; it = iter(ties_ * 2); w = lambda p: next(it); w.region = None; first = len(V); add([H(*p) for r in g + ins for p in r], f, "hair", w, "HAIR"); one_light(first, "side"); spotted(first, [on_mane_(u, z) for u, z in flat_]); TONE.update({first + o + i: .35 for i in range(o)})
wall()
# strands that lie on the long hair and end below or beside its edge in a soft bend, each as long as it likes (back view)
def loose(u, z1, sway, wide, z0=1.315):
    """u: where it begins on the long hair, z1: how low it ends, sway: how far its end bends to the side (metres, minus: to her right)."""
    q = []
    for t in np.linspace(0, 1, 7): z = z0 + (z1 - z0) * (t - .05 * max(0, t - .8) / .2); x, y, _ = mane(max(-.97, min(.97, u + .10 * math.sin(math.pi * 1.1 * t) * (-1 if sway > 0 else 1))), max(z, 1.062), -.004 + .0125 * step(0, .30, t)); q.append((x + sway * max(0, t - .45) ** 2 / .3025, y + .012 * max(0, t - .7), z))
    return (u, q, wide)
LOOSE = [loose(-.60, 1.100, -.034, .0190), loose(-.16, 1.062, .030, .0180), loose(.26, 1.072, -.028, .0175), loose(.66, 1.094, .036, .0190)]
# curls that swing out of the long hair, as the side view shows them
UPPER = [(.080, .060, 1.365), (.089, .092, 1.330), (.097, .118, 1.300), (.103, .138, 1.270), (.107, .152, 1.244), (.111, .168, 1.226), (.114, .188, 1.2200), (.116, .207, 1.2330)]; MIDDLE = [(.082, .066, 1.330), (.095, .108, 1.275), (.102, .140, 1.228), (.107, .163, 1.193), (.109, .174, 1.160), (.107, .169, 1.130), (.104, .154, 1.106)]; LOWER = [(.084, .070, 1.300), (.096, .100, 1.250), (.104, .118, 1.205), (.109, .130, 1.165), (.113, .141, 1.130), (.117, .156, 1.105), (.121, .176, 1.0960), (.124, .196, 1.1090)]; mirrored = lambda q, dz: [(-x, y, z + dz) for x, y, z in q]
for u, pts, wide in ((-.86, mirrored(UPPER, .012), .0265), (.86, UPPER, .0265), (-.83, mirrored(MIDDLE, .008), .0230), (.83, MIDDLE, .0230), (-.80, mirrored(LOWER, .010), .0265), (.80, LOWER, .0265), *LOOSE):
    n = 15 if LOW else 22; q = flow(pts, n); w_ = [on_mane(u, p[2]) for p in q]; it = iter([x for x in w_ for _ in range(8)] + [w_[0], w_[-1]]); tie = lambda p: next(it); tie.region = None; blade_lock("", pts, wide, "longlock", tie, .34, lambda p: U((p.x * .6, p.y - .02, .02)), lambda t: min(1, .03 + 1.8 * t) * (1 - max(0, (t - .42) / .58) ** 1.25), n, "side")
# the bun with its band and two loose loops
WHOLE = True; first = len(V); n, m = (16, 9) if LOW else (26, 14); axis = U((.18, .78, .60)).normalized(); ea = axis.cross(U((0, 0, 1))).normalized(); eb = axis.cross(ea); at = []; rings = []
for i in range(m):
    t = .10 + (math.pi * .80 - .10) * i / (m - 1); rings.append([H(*(U(BUN) + (ea * math.cos(a) + eb * math.sin(a)) * BUNR * math.sin(t) * (1 + .035 * math.sin(2 * a + 15 * t / math.pi)) + axis * BUNR * .95 * math.cos(t))) for a in np.linspace(0, math.tau, n, False)]); at += [spot_in("bun", a / math.tau, 1 - t / math.pi) for a in np.linspace(0, math.tau, n, False)]
loft(rings, "hair", HEADW, "HAIR"); spotted(first, at + [spot_in("bun", .5, 1), spot_in("bun", .5, 0)]); one_light(first, "side")
foot_b = U(BUN) - axis * BUNR * .80; line([H(*(foot_b + (ea * math.cos(a) + eb * math.sin(a)) * .0265)) for a in np.linspace(0, math.tau, 16, False)], .0048 / BIG, "red", HEADW, 6, True)
for tilt_, a0, a1, far in ((.9, 2.5, 5.0, 1.42), (-.6, -.4, 1.9, 1.30)):
    w1 = (axis * math.cos(tilt_) + ea * math.sin(tilt_)).normalized(); first = len(V); tube([H(*(U(BUN) + (w1 * math.sin(a) + eb * math.cos(a)) * BUNR * (1.0 + (far - 1) * math.sin(math.pi * (a - a0) / (a1 - a0))))) for a in np.linspace(a0, a1, 9 if LOW else 14)], lambda t: (.0007 + .0013 * math.sin(math.pi * t)) / BIG, "hair", HEADW, "HAIR", 5); one_light(first, "side")
# the bow: two loops, the knot, two ends with gold at the tips
def silk(outline_rows, tie, thick=.0045, belly=0):
    """A piece of the bow. outline_rows: rows of (column, row, off) on the back view."""
    g = [[H(*on_bow(*p)) for p in r] for r in outline_rows]; rings_on(g, [[on_stamp("bow", p[0], p[1]) for p in r] for r in outline_rows], "red", tie, thick=thick / BIG)
for s_, n_ in ((1, "L"), (-1, "R")):
    X_ = lambda q: 968 - s_ * q; rows_b = [[(X_(1 + 28 * q - 10.5 * q * t), 91.5 + 8 * q ** 1.3 + (7.5 + 10.5 * q) * t, .005 + .034 * math.sin(math.pi * min(1, q * 1.05)) ** .7 * (.75 + .45 * t) + .016 * math.sin(math.pi * t) * math.sin(math.pi * (.15 + .7 * q))) for t in np.linspace(0, 1, 6)] for q in np.linspace(0, 1, 7)]; silk(rows_b, HEADW, .010)
    tie = there(follow(f"Ribbon_lock_{n_}", [H(*q) for q in CHAINS_[f"Ribbon_lock_{n_}"]]), None); silk([[(X_((1.2 + 27.4 * q ** 1.1) * (1 - t) + (1.0 + 11.3 * q) * t), (99 + 38 * q) * (1 - t) + (100 + 49.4 * q) * t, .003 + .018 * math.sin(math.pi * .7 * q) + .030 * q * (1 - t) + .006 * math.sin(math.pi * t)) for t in np.linspace(0, 1, 4)] for q in np.linspace(0, 1, 7)], tie, .007)
first = len(V); ball(H(*on_bow(968, 96.5, .011)), (.0090 / BIG, .0080 / BIG, .0100 / BIG), "red", HEADW, n=10, m=7); WHOLE = False
# both ears stand free
for s in (1, -1):
    C_ = U((s * .0810, .0120, 1.3680)); fw_ = U((s * .30, -1, 0)).normalized(); o_ = U((s * 1, .30, 0)).normalized(); up_ = U((0, .22, 1)).normalized()
    shell = lambda a, k, d: H(*(C_ + fw_ * math.cos(a) * k * (.0125 + .0030 * math.sin(a)) + up_ * math.sin(a) * k * .0250 + o_ * d)); WHOLE = True; surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.010), (.92, -.004), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .10, "SKIN"); WHOLE = False
LIGHTS[LOW] = (len(V), dict(SMOOTHED))
