"""suyin_parts.py: body, dress, hat, cords, sword and hair of Suyin after the owner's four-view sheet of 1 January 2027 (work/suyin-owner-2027-01-01). Run by make_suyin.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Places are those of the fight body, measured on the sheet; the shapes stand in suyin_shape.py, patterns and folds are painted (suyin_paint.py)."""
U = Vector; SPOT.clear(); LENGTH.clear(); SMOOTHED = {}
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
def made_of(first, kind):
    """The plain cloth made since first gets another kind of material: WHITE_CLOTH for her white things, VEIL_CLOTH for what is sheer or very small."""
    K[first:] = [kind if k == "CLOTH" else k for k in K[first:]]
def whole(f):
    """Also the small things, in both bodies."""
    def g(*a, **k):
        global WHOLE
        old, WHOLE = WHOLE, True; f(*a, **k); WHOLE = old
    return g
@whole
def line(pts, r, colour, weight, sides=4, closed=False, kind="CLOTH"):
    if not closed: tube(pts, lambda t: r, colour, weight, kind, sides); return
    P_ = [U(p) for p in pts]; n = len(P_); mid = sum(P_, U()) / n; v = []
    for i in range(n):
        t = (P_[(i + 1) % n] - P_[i - 1]).normalized(); a = P_[i] - mid; a = (a - t * a.dot(t)).normalized(); b = t.cross(a); v += [P_[i] + (a * math.cos(q * math.tau / sides) + b * math.sin(q * math.tau / sides)) * r for q in range(sides)]
    first = len(V); add(v, [(i * sides + q, i * sides + (q + 1) % sides, (i + 1) % n * sides + (q + 1) % sides, (i + 1) % n * sides + q) for i in range(n) for q in range(sides)], colour, weight, kind)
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
def hoop(rows, spots, colour, weight, kind="CLOTH"):
    """A closed ring of cloth or straw: the last row of corners joins the first one again, so nothing closes its middle."""
    k, n = len(rows), len(rows[0]); first = len(V); add([p for r in rows for p in r], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, weight, kind)
    if len(V) > first and spots: spotted(first, [q for r in spots for q in r])
    return first
def to_(name): return bound(name)
def evenly(first, count, way):
    """The light lies on count corners from first as way(i) says: tights and bandages get one even tone instead of hard patches."""
    SMOOTHED.update({first + i: tuple(Vector(way(i)).normalized()) for i in range(count)})
ROUND = 48 if LOW else 76; ANGLES = np.linspace(-math.pi, math.pi, ROUND, False)
@whole
def rope(pts, r, tie, to=None, closed=False, start=0., deep=1.0, sides=None, out=None):
    """A braided cord along places: one round body with a wavy outline, its lobes are painted on it (paint_rope)."""
    to = to or (lambda p: U(p)); q = np.array([tuple(p) for p in pts], float); q = np.r_[q, q[:1]] if closed else q; rough = flow(q, 8 * len(q)); far = float(np.linalg.norm(np.diff(rough, axis=0), axis=1).sum()); pitch = 2.75 * r; n = max(4, int(far / pitch * (2.2 if LOW else 4)) + 1); P = flow(q, n); m = sides or (6 if LOW else 8)
    at = [start + far / pitch * i / (n - 1) for i in range(n)]; rows = []
    for i in range(n):          # where the field ends its pattern begins again: two rings at one place
        if i and math.floor(at[i] / PLAITS) != math.floor(at[i - 1] / PLAITS): rows += [(i, math.floor(at[i] / PLAITS) * PLAITS, 1.), (i, math.floor(at[i] / PLAITS) * PLAITS, 0.)]
        rows.append((i, at[i], None))
    rings, spots = [], []; fr = frames([tuple(p) for p in P]); side0 = None
    for i, k, edge in rows:
        p, a, b = fr[i]
        if out is not None: d = a.cross(b); o = U(out(p)) if callable(out) else U(out); b = (o - d * o.dot(d)).normalized(); a = b.cross(d)
        f = edge if edge is not None else k / PLAITS % 1; bump = .93 + .10 * math.cos(math.tau * k); ring_ = []; sp_ = []
        for g in np.linspace(0, math.tau, m, False): c, s = math.cos(g), math.sin(g); w = .93 + .10 * math.cos(math.tau * (k + (.5 if c > 0 else 0))); ring_.append(to(p + (a * c * w + b * s * deep * bump) * r)); sp_.append(spot_in("rope", .5 + .5 * c, f))
        rings.append(ring_); spots.append(sp_)
    rings_on(rings, spots, "cord", tie)
@whole
def tassel(pts, r, tie, to=None):
    """A black tassel along a chain of places: a knot, then threads that open downwards in a torn end."""
    q = flow(pts, 6 if LOW else 9); n = len(q); m = 10 if LOW else 14; rings = []; to = to or (lambda p: U(p)); wide = lambda t: r * (.40 + .42 * step(0, .30, t) + .18 * t); fr = frames([tuple(p) for p in q])
    for i, (p, a, b) in enumerate(fr):
        t = i / (n - 1); d = a.cross(b); rings.append([to(p + (a * math.cos(g) + b * math.sin(g)) * wide(t) * (1 + .09 * math.cos(5 * g) * t) + (d if d.z < 0 else -d) * (.20 * r * math.cos(5 * g) * (i == n - 1))) for g in np.linspace(0, math.tau, m, False)])
    first = len(V); loft(rings, "cord", tie)
    if len(V) > first: tone(first, [m] * n, lambda i, u: .46 + .34 * math.cos(math.tau * 5 * u) - .10 * (i < 1))
    p0 = q[0]; far = (to(p0 + U((r * .62, 0, 0))) - to(p0)).length; ball(to(p0), (far, far, far * .9), "cord", tie, n=8, m=6)
@whole
def raised(outline, at, tie, high=.0045, colour="gold", back_=-.002, kind="CLOTH", rise=.6, t0=.34, t1=.86):
    """A small raised ornament. outline: round points (column, row); at(column, row, off): the place on her body."""
    q = np.array(outline, float); c = q.mean(0); first = len(V); rows_ = [(1.0, back_, .10), (1.0, high * .5, t0), (rise, high, t1)]; loft([[at(*(c + (p - c) * k), o) for p in q] for k, o, _ in rows_], colour, tie, kind)
    if len(V) > first:
        for i, (_, _, t) in enumerate(rows_):
            for j in range(len(q)): TONE[first + i * len(q) + j] = t
        TONE[first + 3 * len(q) + 1] = t1
def oval(cx, cy, rx, ry, n=12): return [(cx + rx * math.cos(a), cy + ry * math.sin(a)) for a in np.linspace(0, math.tau, n, False)]
Xp = lambda px: (px - 204) * PX
on_front = lambda px, py, off=0: front(Xp(px), Zy(py), off)

# ---------------------------------------------------------------- trunk: the white dress without sleeves, sash, and under it the tights
RV = [192.5, 194, 197, 201, 206, 211, 216, 221, 226, 231, 236, 241, 243.5, 246, 248.5, 251, 256, 261, 266, 271, 275, 279, 282, 284.6, 287, 292, 300]; lift_ = lambda r: .0016 * step(276, 281, r) * step(285.6, 284, r) - .0060 * step(284.4, 287.2, r)
c0 = len(K); rings_on([[around(Zy(r), a, lift_(r)) for a in ANGLES] for r in RV], [[on_blouse(a, Zy(r)) for a in ANGLES] for r in RV], "white", trunk); made_of(c0, "WHITE_CLOTH")
hips_ = there(pelvis, "trunk")
ST = [(0, -.0060), (0, .0000), (.03, .0010), (.16, .0012), (.30, .0022), (.44, .0046), (.58, .0070), (.72, .0082), (.86, .0086), (.97, .0086), (1, .0070), (1, -.0060)]; sr = lambda a, t: 285 + (sash_low(a) - 285) * t
rings_on([[around(Zy(sr(a, t)), a, o) for a in ANGLES] for t, o in ST], [[on_sash(a, Zy(sr(a, t))) for a in ANGLES] for t, o in ST], "cord", hips_)
RH = [316, 324, 332, 340, 348, 356, 364, 372, 380, 388, 396, 404, 411, 417, 421, 424, 426]; k0 = len(V)
rings_on([[around(Zy(r), a, -.0030 - .016 * step(417, 426, r)) for a in ANGLES] for r in RH], [[on_hips(a, Zy(r)) for a in ANGLES] for r in RH], "tights", hips_)
if len(V) > k0: evenly(k0, len(RH) * ROUND, lambda i: (1.6 * math.sin(ANGLES[i % ROUND]), -math.cos(ANGLES[i % ROUND]), 0))
# collar: stands up round the neck, highest behind, cut open in front down to the clasp
CRING = [(176, 15.9, -8.0, 15.2), (180, 16.4, -9.4, 16.0), (184, 17.2, -12.0, 17.2), (188, 18.6, -14.2, 18.8), (192, 21.5, -16.5, 20.6), (196, 25.5, -18.6, 22.4)]
def collar_top(a): return min(195.2, 176.4 + 1.9 * step(.95, .40, abs(turned(a))) + 17.4 * max(0, 1 - abs(turned(a)) / 1.10) ** 4.2)          # round to both sides of a narrow cut, as on the sheet
def neck(t, a, off=0):
    """t: 0 at the shoulders, 1 at the upper edge."""
    r = 195.5 + (collar_top(a) - 195.5) * t; w, f, k = (PX * float(np.interp(r, [q[0] for q in CRING], [q[i] for q in CRING])) for i in (1, 2, 3)); return T(math.sin(a) * (w + off), (f + k) / 2 - math.cos(a) * ((k - f) / 2 + off), Zy(r))
AN = [math.copysign(abs(u) ** 1.45, u) * math.pi for u in np.linspace(-1, 1, 36 if LOW else 52, False)]; CT = ((0, -.0060), (0, -.0004), (.25, .0004), (.5, .0006), (.75, .0005), (1, .0003), (1, -.0030), (.5, -.0036))
c0, k0 = len(K), len(V); rings_on([[neck(t, a, o) for a in AN] for t, o in CT], [[spot_in("collar", (a + math.pi) / math.tau, t) for a in AN] for t, _ in CT], "white", trunk); made_of(c0, "WHITE_CLOTH")
if len(V) > k0: evenly(k0, len(CT) * len(AN), lambda i: tuple(U((math.sin(AN[i % len(AN)]), -math.cos(AN[i % len(AN)]), .15)) * (1 if 2 * len(AN) <= i < 6 * len(AN) else -1)))          # outwards and inwards only: along the rim the dark line crossed the narrow cut
k0 = len(V); line([neck(1, a, .0002) for a in AN], .0028, "gold", trunk, 5, True, "VEIL_CLOTH"); TONE.update({i: .72 if (i - k0) % 5 in (0, 1) else .42 for i in range(k0, len(V))}); evenly(k0, len(V) - k0, lambda i: (U(V[k0 + i]) - U((0, V[k0 + i][1] * .2, V[k0 + i][2]))) if i % 5 in (0, 1, 2) else (U((0, V[k0 + i][1] * .2, V[k0 + i][2])) - U(V[k0 + i])))
# her own slender neck: from the collar up into the head; below it goes with the chest, above with the head
NECKS = [(197, 13.5, -18.2, 8), (194, 13.8, -16.2, 9), (190, 13.8, -14.0, 10.5), (186, 13.6, -12.2, 11.8), (182, 13.4, -10.9, 12.6), (178, 13.2, -10.0, 13.0), (174, 13.2, -9.4, 13.2), (170, 13.4, -9.2, 13.6), (166, 14.0, -9.4, 14.2), (160, 15.0, -10, 15), (152, 16, -10, 16)]; stays = lambda r: step(184, 166, r)
def neck_place(r, w, f, b, a): x, y = math.sin(a) * w * PX, ((f + b) / 2 - math.cos(a) * (b - f) / 2) * PX; t = stays(r); return T(x, y, Zy(r)) * (1 - t) + H(x, y, Zy(r)) * t
def neck_tie(p): t = near_row(p); k = step(195, 186, t); h = stays(t); w = {b: x * (1 - k) * (1 - h) for b, x in trunk(p).items()}; w["J_Bip_C_Neck"] = w.get("J_Bip_C_Neck", 0) + k * (1 - h); w["J_Bip_C_Head"] = w.get("J_Bip_C_Head", 0) + h; return best4(w)
NR = [(float(neck_place(r, w, f, b, 0).z), r) for r, w, f, b in NECKS]; near_row = lambda p: float(np.interp(p[2], [q[0] for q in NR], [q[1] for q in NR]))
SEEN = []; NA = np.linspace(-math.pi, math.pi, 20 if LOW else 32, False)
for r_, w_, f_, b_ in NECKS:
    at_ = [(tuple(neck_place(r_, w_, f_, b_, a)), (math.sin(a) * w_ * PX, ((f_ + b_) / 2 - math.cos(a) * (b_ - f_) / 2) * PX, Zy(r_))) for a in NA]; SEEN += [(a, b, stays(r_)) for a, b in at_]; SEEN.append((np.mean([a for a, _ in at_], 0), np.mean([b for _, b in at_], 0), stays(r_)))
def neck_fight(p):
    """Where a corner of the neck must stand in the fight before the head shrinks (smaller_head moves it by its share of the head)."""
    _, q, h = min(SEEN, key=lambda s: sum((a - b) ** 2 for a, b in zip(s[0], p))); k = HEADSIZE * SMALLER; return (Vector(q) - (SH_ * (1 - k) + Vector((0, -NEARER, -LOWER))) * h) / (1 - h + h * k)
neck_tie.region = neck_fight
surface([[neck_place(*q, a) for a in NA] for q in NECKS], "skin", neck_tie, lambda i, j: .50, "SKIN")
# gold: the ring of two sizes round the small opening, the slanting border from clasp to clasp, and the two knotted clasps
def gold_line(pts, r, tie, closed=False, sides=5): first = len(V); line(pts, r, "gold", tie, sides, closed); TONE.update({i: .80 if (i - first) % sides in (0, 1) else .44 for i in range(first, len(V))})
c0 = len(K); gold_line([on_front(x, y, .0004) for x, y in RING_], .0015, trunk, True); gold_line([on_front(x, y, .0004) for x, y in DROP_], .0016, trunk, True)          # slim: their colour and their dark edges are painted (paint_blouse)
for c_ in CLASPS:
    for q in c_[1:]: gold_line([on_front(x, y, .0008) for x, y in q], .0013, trunk, True, 4)          # loops of thin cord
    raised(c_[0], lambda x, y, o: on_front(x, y, o), trunk, .0042)
made_of(c0, "VEIL_CLOTH")

# ---------------------------------------------------------------- belt of black rope with its bow, and what hangs from it
def belt_at(r0, off): return [around(Zy(r0 + .9 * math.cos(a)), a, off) for a in np.linspace(-math.pi, math.pi, 28, False)]
outward_ = lambda p: (p.x, p.y + .006, 0)
for r0, off, k in ((302.6, .0095, 0), (309.6, .0105, 2.4)): rope(belt_at(r0, off), .0083, hips_, closed=True, start=k, deep=.82, out=outward_)
fb = lambda px, py, o=0: on_front(px, py, .0195 + o); ahead_ = lambda p: (-.25, -1, 0)
rope([fb(*q) for q in ((196, 306, .002), (201, 299.5, .006), (207, 299.5, .006), (210, 304, .005), (207.5, 310.5, .006), (200, 313.5, .007), (193, 309, .004))], .0082, hips_, out=ahead_); rope([fb(*q) for q in ((186, 306, .002), (180, 300.5, .006), (174.5, 302, .006), (173, 307.5, .005), (176.5, 313, .006), (183, 313.5, .007), (188, 309, .004))], .0082, hips_, out=ahead_)
rope([fb(*q) for q in ((188, 300, .004), (186.5, 306, .0125), (188, 313, .006))], .0078, hips_, out=ahead_); rope([fb(*q) for q in ((193.5, 300, .004), (195, 306, .0120), (193, 314, .006))], .0078, hips_, out=ahead_)
to = to_("J_Bip_C_Hips")
for nm, top in (("Cord_front0", 451), ("Cord_front1", 443), ("Cord_back", 436)):
    pts = DROP[nm][1]; up = bound(DROP[nm][0]); tie = there(follow(nm, [up(p) for p in pts]), None); q = flow(pts, 40); z = Zy(top); body_ = [p for p in q if p[2] > z]; rest_ = [p for p in q if p[2] <= z + .004]; rope(body_[::5] + [body_[-1]], .0082 if nm != "Cord_back" else .0088, tie, up, out=(0, -1 if nm != "Cord_back" else 1, 0)); tassel([rest_[0], rest_[len(rest_) // 2], rest_[-1]], .0150, tie, up)
def tie_panel(name, px_of):
    """Weights of a panel: sewn to the hips above, then the two nearest chains and the two nearest pieces."""
    def f(u, v, p):
        own = step(.015, .10, v); got = {b: x * (1 - own) for b, x in pelvis(p).items()} if own < 1 else {}; c = min(PCHAINS - 1, max(0, (u + .92) / 1.84 * (PCHAINS - 1))); i = min(PCHAINS - 2, int(c)); x = c - i; t = max(0, v) * PROWS - .5; r = max(0, min(PROWS - 1, math.floor(t))); y = min(1, max(0, t - r)); n = min(r + 1, PROWS - 1)
        for a, q in ((i, 1 - x), (i + 1, x)):
            for b, z in ((r, 1 - y), (n, y)): m = f"Cloth_{name}_{a}_{b}"; got[m] = got.get(m, 0) + q * z * own
        return best4(got)
    return f
tie_front, tie_back = tie_panel("Apron", front_px), tie_panel("Train", back_px)
VP = np.r_[0, .03, .06, np.linspace(.10, 1, 15 if LOW else 26)]
for shape_, tie_, field in ((front_panel, tie_front, "frontp"), (back_panel, tie_back, "backp")):
    k0, c0 = len(V), len(K); cloth(lambda u, v, f=shape_: G(*f(2 * u - 1, v)), VP, 16 if LOW else 26, .0036, lambda u, v, p, t=tie_: t(2 * u - 1, v, p), "white", "white", small_skirt, .0060, "white", tuple(G(0, .02, .60)), light=lambda u, v: .5, uv_out=lambda u, v, n=field: spot_in(n, u, 1 - v), uv_in=lambda u, v: spot_in("lining", u, 1 - v)); made_of(c0, "WHITE_CLOTH")
# the short cord with the two gold discs runs from the belt over the front panel to the gourd, a second one from behind
def slung(pts, panel, tie_, mid):
    """Weights of a cord that lies on a panel and ends at the gourd. mid: how far aside (pixels) the panel lets go of it."""
    x0, x1 = (to((x * PX, 0, Zy(360))).x for x in (mid, 66))
    def f(p):
        q = (Vector(p) - JOINT["J_Bip_C_Hips"]) * SMALL["J_Bip_C_Hips"][1] + SMALL["J_Bip_C_Hips"][0]; r = row(q.z); v = (r - PTOP) / (PHEM - PTOP); u = q.x / PX / 44; g = step(x0, x1, p[0]); w = {b: x * (1 - g) for b, x in (tie_(max(-1, min(1, u)), v, U(p)) if v > .012 else {"J_Bip_C_Hips": 1}).items()}; w["Gourd_1"] = w.get("Gourd_1", 0) + g; return best4(w)
    f.region = None; return f
sf = slung(None, "Apron", tie_front, 44); rope(P_((-8, -58.5, 313), (-5, -56, 322), (-1.5, -55.5, 332), (2.5, -55.5, 343), (9, -55, 353), (18, -53.5, 363.5), (28, -50.5, 373.5), (40, -45, 378.5), (52, -36, 380.5), (64, -27, 379), (72, -22, 376)), .0068, sf, to, out=(.2, -1, 0))
sb = slung(None, "Train", tie_back, 46); rope(P_((-17, 17, 309), (-12, 26, 318), (-4, 34, 329), (3, 40, 338), (12, 45, 346), (22, 47.5, 353), (32.5, 47, 360), (43, 43, 365), (54, 36, 369), (66, 27, 371), (76, 20, 370)), .0074, sb, to, out=(.1, 1, 0))
@whole
def disc(c, out, r, tie):
    """A small bell of gold, flat and round: rim, groove and a raised middle."""
    c, o = U(c), U(out).normalized(); a = o.cross(U((0, 0, 1))).normalized(); b = o.cross(a); first = len(V); rows_ = ((.5, -.45, .2), (1, -.18, .30), (1, .12, .55), (.86, .30, .92), (.66, .30, .30), (.50, .42, .62), (.22, .50, .95)); loft([[to(c + (a * math.cos(g) + b * math.sin(g)) * r * k + o * r * h) for g in np.linspace(0, math.tau, 14, False)] for k, h, _ in rows_], "gold", tie)
    if len(V) > first: tone(first, [14] * 7, lambda i, u: rows_[i][2])
disc(P_((1, -58, 339))[0], (.05, -1, .1), 5.9 * PX, sf); disc(P_((28.5, -54, 374.5))[0], (.35, -1, .1), 6.2 * PX, sf); disc(P_((2.5, 43, 338))[0], (0, 1, .15), 6.0 * PX, sb)
# the gourd at her left hip: one dark polished body with two bulbs, a red cord round its waist, a gold stopper
g0, g1 = np.array(P_((53.5, -15, 312))[0]), np.array(P_((94, 4, 391))[0]); gd = g1 - g0; glong = np.linalg.norm(gd) / PX; gd = gd / np.linalg.norm(gd); ga = np.cross(gd, (0, -1, 0)); ga /= np.linalg.norm(ga); gb = np.cross(gd, ga); tg = there(follow("Gourd", [to(p) for p in DROP["Gourd"][1]]), None); gp = lambda d, r, a: to(g0 + (gd * d + (ga * math.cos(a) + gb * math.sin(a)) * r) * PX)
GP = [(-1, 2.6), (2, 3.6), (6, 5.0), (10, 8.0), (14, 11.6), (18, 14.0), (23, 15.6), (28, 15.4), (33, 13.6), (37.5, 10.8), (40, 9.8), (43, 11.2), (47, 15.5), (52, 19.8), (58, 22.8), (64, 23.8), (70, 23.0), (76, 20.4), (81, 16.4), (85, 11.2), (87.5, 5.0)]; scale_ = glong / 88; GA = np.linspace(0, math.tau, 20 if LOW else 30, False)
rings_on([[gp(d * scale_, r, a) for a in GA] for d, r in GP], [[spot_in("gourd", a / math.tau, 1 - (d + 1) / 89) for a in GA] for d, r in GP], "gourd", tg)
for d in (38.4, 41.6): line([gp(d * scale_, 11.0, a) for a in np.linspace(0, math.tau, 18, False)], .0042, "red", tg, 5, True)
WHOLE = True; loft([[gp(d * scale_, r, a) for a in GA] for d, r in ((-8.6, 3.4), (-8.0, 4.6), (-6.4, 5.3), (-2.6, 5.1), (-1.6, 4.6), (1.4, 4.2))], "gold", tg); WHOLE = False
# the cord round her right thigh with two bows and two tassels
wr = leg(-1); THA = np.linspace(-math.pi, math.pi, 20, False); thigh_ = there(lambda p: {"J_Bip_R_UpperLeg": 1}, "leg"); rope([limb(-1, Zy(438), a, .0045) for a in THA], .0066, thigh_, closed=True, deep=.9, out=lambda p: (p.x + .083, p.y, 0))
for nm in ("Thigh_ribbon", "Thigh_band"):
    pts = DROP[nm][1]; up = to_("J_Bip_R_UpperLeg"); tie = there(follow(nm, [up(p) for p in pts]), None); c = np.array(pts[0]); o = np.array((c[0] + 36 * PX, c[1] + 5 * PX, 0)); o /= np.linalg.norm(o); a_ = np.cross(o, (0, 0, 1)); base = there(lambda p: {"J_Bip_R_UpperLeg": 1}, None)
    for s in (1, -1): rope([up(c + o * .005 + a_ * s * x * PX + np.array((0, 0, -y * PX))) for x, y in ((0, 0), (3.0, -3.4), (6.0, -3.6), (7.4, -.6), (5.6, 2.4), (2.6, 2.2), (0, .4))], .0040, base, out=tuple(o))
    tassel([tuple(np.array(p) + o * .006) for p in P_((pts[0][0] / PX, pts[0][1] / PX, 440.5))] + [tuple(np.array(p) + o * .006) for p in pts[2:]], .0125, tie, up)

# ---------------------------------------------------------------- legs in opaque tights, boots
N_ = 24 if LOW else 36; AL = np.linspace(-math.pi, math.pi, N_, False); ZL = [Zy(r) for r in (*np.linspace(364, 388, 4), *np.linspace(398, 500, 9 if LOW else 14), *np.linspace(508, 556, 8 if LOW else 12), *np.linspace(568, 655, 7 if LOW else 11))]; FA = np.array([a - .45 * math.sin(a) for a in np.linspace(-math.pi, math.pi, 24 if LOW else 38, False)])
for s, k in ((1, "L"), (-1, "R")):
    w = there(lambda p, f=leg(s): (lambda t: best4({**{b: x * (1 - t) for b, x in f(p).items()}, **{b: x * t + (1 - t) * f(p).get(b, 0) for b, x in pelvis(p).items()}}) if t > 0 else f(p))(step(.84, .92, p[2])), "leg"); k0 = len(V)
    rings_on([[limb(s, z, a, -.012 * step(Zy(386), Zy(366), z)) for a in AL] for z in ZL], [[on_leg(a, z) for a in AL] for z in ZL], "tights", w)
    if len(V) > k0: evenly(k0, len(ZL) * N_, lambda i, s=s: (s * 1.9 * math.sin(AL[i % N_]), -math.cos(AL[i % N_]), 0))
    shin = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_LowerLeg": 1 - t, f"J_Bip_{k}_Foot": t})(step(.165, .100, p[2])), "leg"); fw = there(lambda p, k=k: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1])), "leg")
    SB = [(0, -.0075), (0, -.0012), (0, .0012), (.06, .0004), (.18, 0), (.32, 0), (.44, 0), (.54, .0006), (.60, .0030), (.66, .0002), (.71, .0028), (.77, .0002), (.84, .0008), (.92, -.0006), (1, -.0045)]; low_ = Zy(694); sz = lambda a, t: boot_top(a) + (low_ - boot_top(a)) * t
    fold_ = lambda a, t: .0016 * math.sin(3 * a + 22 * t) * step(.45, .6, t) * step(.95, .8, t)
    rings_on([[shaft(s, sz(a, t), a, o + fold_(a, t)) for a in FA] for t, o in SB], [[on_boot(a, .5 + .5 * min(1, max(0, (696 - row(sz(a, t))) / 62))) for a in FA] for t, _ in SB], "boot", shin)
    DS = list(np.interp(np.linspace(0, 1, 14 if LOW else 24), np.linspace(0, 1, len(FOOT)), [q[0] for q in FOOT])); rings_on([[foot(s, d, a) for a in FA] for d in DS], [[on_boot(a, max(.006, (d + .131) / .1905 / 2.05)) for a in FA] for d in DS], "boot", fw)
    half = lambda d: float(np.interp(-d, YF, [q[1] for q in FOOT])) + .0022
    for ds, z0, z1, tie in (((.0610, .0560, .0420, .0240, .0060), lambda d: .0006, lambda d: .0235, there(rigid(f"J_Bip_{k}_Foot"), "leg")), ((.0060, -.0060, -.0240, -.0440, -.0640, -.0840, -.1020, -.1160, -.1270, -.1325), lambda d: np.interp(-d, (-.006, .03, .06, .11, .1325), (.0084, .0052, .0030, .0030, .0046)), lambda d: np.interp(-d, (-.006, .044, .084, .107, .1325), (.0210, .0186, .0146, .0118, .0104)), fw)):          # heel and sole are two pieces; the sole runs out thin under the toes and stands a little step above the floor before the heel
        edge_ = [(e * half(d), d) for e, q in ((1, ds), (-1, ds[::-1])) for d in q]; WHOLE = True; surface([[L(s * (FOOTX + x * q_), d, z(d) + up_) for x, d in edge_] for z, up_, q_ in ((z0, 0, .95), (z0, .002, 1), (z1, -.002, 1), (z1, 0, .96))], "sole", tie, lambda i, j: .30 + .40 * i); WHOLE = False

# ---------------------------------------------------------------- arms: bare to below the elbow, bandages to the wrist; the sleeve of thin cloth
AA = np.linspace(0, math.tau, 20 if LOW else 30, False); LA = [-.020, .010, .045, .080, .115, .145, .170, .190, .207, .224, .245, .268, .2725, .276, .290, .305, .320, .335, .350, .365, .380, .395, .408, .416, .4185]
SA_ = np.linspace(0, math.tau, 26 if LOW else 40, False); TV = [(-.034, -.0080), (-.034, -.0010), (-.026, .0006), (-.010, 0), (.010, 0), (.030, 0), (.055, 0), (.080, 0), (.105, 0), (.130, 0), (.150, 0), (.165, 0), (.172, 0), (.1725, -.0040)]          # it runs out on the skin, without an edge
for s, k in ((1, "L"), (-1, "R")):
    w = arm(s); wrap_ = lambda l, a: .0016 * step(-.0016, .0016, l + .007 * math.sin(a + .6) - WRAPS[0]) * step(.4185, .4150, l) + .0026 * step(.385, .404, l)          # thicker at the wrist, or the hand comes through
    c0 = len(K); rings_on([[A(*round_arm(ARMT, s, l, a, wrap_(l, a))) for a in AA] for l in LA], [[on_arm_(a, l) for a in AA] for l in LA], "skin", w); c1, c2 = (c0 + i * len(AA) for i in (LA.index(.268), len(LA) - 1)); K[c0:c1] = ["SKIN"] * (c1 - c0); K[c1:c2] = ["WHITE_CLOTH"] * (c2 - c1)          # the bandages take the shade of white cloth, the bare arm above them that of skin: as cloth its shade was violet
    c0 = len(K); hem_ = lambda l, a: l + .010 * max(0, l - .10) / .072 * math.cos(a - math.pi * .85)          # the hem of the upper sleeve runs a little aslant: longer below
    rings_on([[A(*round_arm(TUBE, s, hem_(l, a), a, o)) for a in SA_] for l, o in TV], [[spot_in("tube", a / math.tau, 1 - (l + .034) / .206) if i < 13 else spot_in("tube", a / math.tau, .06) for a in SA_] for i, (l, o) in enumerate(TV)], "sheer", w)
    hung = hang(f"Sleeve{k}", SU, SROWS)
    def tie_sleeve(u, v, p, k=k, hung=hung): own = step(.0, .09, v); got = {b: x * own for b, x in hung(u, v).items()}; got[f"J_Bip_{k}_UpperArm"] = 1 - own; return best4(got)
    cloth(lambda u, v, s=s: SV(s, drape(s, u, v)), np.r_[0, .04, np.linspace(.09, 1, 12 if LOW else 20)], 22 if LOW else 34, .0030, tie_sleeve, "sheer", "sheer", small_sleeve, .0060, "sheer", tuple(SV(s, drape(s, FOLD, .5)) * .5 + SV(s, drape(s, 1, .5)) * .25 + SV(s, drape(s, 0, .5)) * .25), light=lambda u, v: .5, uv_out=lambda u, v: spot_in("drape", u, 1 - v), uv_in=lambda u, v: spot_in("drape", u, 1 - v)); made_of(c0, "VEIL_CLOTH")

# ---------------------------------------------------------------- the sword and its empty scabbard
kw = fixed({"Rapier": 1}); WHOLE = True; rings = []; at = []
for y in np.r_[np.linspace(302, 590, 16 if LOW else 28), [602, 612, 622, 629, 634]]:
    x0, x1 = map(float, blade_edge(y)); w_ = x1 - x0; th = min(1, w_ / 15) ** .8; row_ = [(0, .0030), (.44, .0044), (1, .0003), (1, -.0003), (.44, -.0044), (0, -.0030)]; rings.append([sword(x0 + w_ * f, y, d * th) for f, d in row_]); at += [spot_in("steel", min(.985, max(.015, f)), (636 - y) / 336) for f, _ in row_]
first = len(V); loft(rings, "steel", kw); spotted(first, at + [at[0], at[-2]])
MIDX = lambda py: float(np.interp(py, (171, 183, 280, 300), (1202, 1202.3, 1209, 1210.5))); NG = 12 if LOW else 18
def round_grip(rows_, colour, light=None, field=None):
    """Rings round the grip: (row, half width on the sheet, half thickness)."""
    g_s = np.linspace(0, math.tau, NG, False); first = len(V); q = [[sword(MIDX(y) + math.copysign(abs(math.cos(g)) ** .8, math.cos(g)) * a, y, math.copysign(abs(math.sin(g)) ** .8, math.sin(g)) * b * PX) for g in g_s] for y, a, b in rows_]
    if field: rings_on(q, [[spot_in(field, .5 + math.cos(g) * .5, (282 - y) / 101) for g in g_s] for y, _, _ in rows_], colour, kw)
    else: surface(q, colour, kw, light)
bright = lambda i, j: .46 + .40 * math.cos(math.tau * (2 * j - .12)) * (.3 + .7 * i)
round_grip([(y, 9.6 + .35 * math.cos((y - 191) / 10.2 * math.tau), 7.0) for y in np.linspace(182, 281, 11 if LOW else 21)], "cord", field="grip"); round_grip([(170.5, 7.6, 5.4), (172, 10, 7.6), (178, 10.4, 7.9), (183.5, 10.2, 7.7), (184, 9.2, 6.6)], "gold", bright); round_grip([(279.5, 9.8, 7.0), (280.5, 10.6, 8.0), (286.5, 10.6, 8.0), (287.5, 9.5, 7)], "gold", bright); round_grip([(294, 9.0, 3.2), (296, 9.6, 3.6), (307, 9.5, 3.4), (308, 8.9, 2.6)], "gold", bright)
GUARD = [(.25, -3.4), (.84, -3.4), (.90, -4.3), (.98, -4.0), (1, 0), (.98, 4.0), (.90, 4.3), (.84, 3.4), (.25, 3.4)]; surface([[sword(1210 + math.cos(g) * 22.6 * r, 291 + h, math.sin(g) * 22.6 * r * PX) for g in np.linspace(0, math.tau, 20 if LOW else 30, False)] for r, h in GUARD], "gold", kw, lambda i, j: (.5, .40, .30, .85, .70, .85, .30, .40, .5)[round(i * 8)] + .12 * math.cos(math.tau * (j * 2)))
WHOLE = True; sh_ = fixed({"Scabbard": 1}); HS = np.linspace(0, math.tau, 12 if LOW else 18, False); rows_ = []
for y, more in ((284.5, -3), (285, 1.4), (294, 1.4), (294.4, 0), (312, 0), (329.6, 0), (330, 1.5), (337, 1.9), (346, 1.5), (346.4, .3), (347, 1.5), (353, 1.9), (360, 1.5), (360.6, .5), (368.4, .5), (369, 0), (384, 0), (399.6, 0), (400, 1.5), (410, 1.9), (420, 1.5), (420.4, 0), (450, 0), (480, 0), (510, 0), (540, 0), (570, 0), (598, 0), (609, .3), (609.4, 1.2), (628, 1.2), (635, -1), (636.5, -6)):
    w_ = float(np.interp(y, (285, 450, 600, 636), (12.4, 12.2, 11.4, 11.0))) + more; rows_.append((y, w_))
c0 = len(K); rings_on([[to(sheath(_sheath(y) + math.cos(g) * w_, y, math.sin(g) * w_ * .66 * PX)) for g in HS] for y, w_ in rows_], [[spot_in("saya", .5 + .5 * math.cos(g), (637 - y) / 353) for g in HS] for y, w_ in rows_], "sheath", sh_); made_of(c0, "WHITE_CLOTH")
mouth_ = lambda k, d: [to(sheath(1279 + math.cos(g) * 9 * k, 284.2 - d, math.sin(g) * 5.5 * k * PX)) for g in HS]; surface([mouth_(1, -1.5), mouth_(1, .6), mouth_(.5, .7)], "cord", sh_, lambda i, j: .05)
for c_, e_ in ((332, 306), (360, 395)): m_ = (c_ + e_) / 2; rope([to(sheath(x, y, .004)) for x, y in ((1268, c_), (1262, c_ + (m_ - c_) * .5), (1256.5, m_), (1256.5, e_ - (e_ - m_) * .35), (1260.5, e_), (1264.5, e_ - (e_ - m_) * .4), (1265, m_), (1268, c_ + (m_ - c_) * .4))], .0044, sh_, out=tuple(SOUT))
def held_by(a, b):
    """The cord between belt and scabbard: its one end stays at the belt, the other goes with the scabbard."""
    def tie(p): t = step(.15, .90, (U(p) - U(a)).dot(U(b) - U(a)) / (U(b) - U(a)).length_squared); return {"Scabbard": 1} if t <= 0 else {"J_Bip_C_Hips": 1} if t >= 1 else {"Scabbard": 1 - t, "J_Bip_C_Hips": t}
    tie.region = None; return tie
for y, px, pr, py_ in ((338, -24, 307, 15), (410, 24, 309, 15)): a_ = np.array(sheath(1290, y, -.006)); b_ = np.array(P_((px, py_, pr))[0]); rope([to(a_), to((a_ + b_) / 2 + np.array((0, .012, .004))), to(b_)], .0062, held_by(to(a_), to(b_)))
WHOLE = False

# ---------------------------------------------------------------- hair
def one_light(first, way):
    """Which way the hair made since first faces the light: "head": what is combed over the head takes the normals of the head; "side": what hangs has only its painted light."""
    for i in range(first, len(V)): SMOOTHED[i] = way
AZ = np.linspace(-180, 180, 52 if LOW else 84, False); k0 = len(V); nr = 14 if LOW else 22; rim_ = lambda p, k, d: (p[0] * k, (p[1] - CY * PX) * k, p[2] + d * PX); rows_ = [[crown(az, low_row(az) + (CTOP - low_row(az)) * t) for az in AZ] for t in np.r_[0, .03, np.linspace(.09, 1, nr)]]
deep_rim = [[rim_(p, .70, 3) for p in rows_[0]], [rim_(p, .93, .8) for p in rows_[0]]]; grid = deep_rim + rows_; ts = [0, 0, 0, .03, *np.linspace(.09, 1, nr)]
def crown_tie(p):
    """The top of her head of hair goes with the hat: where the hat is tipped back it rises towards the opening and into the knot. Tied to the head alone it stayed behind as a flat lid, and the knot hung over it as a ball."""
    t = step(106.5, 94, row(((Vector(p) - JH) * BIG + SH_).z - LOWER)); return {"Hat": 1} if t >= 1 else {"J_Bip_C_Head": 1 - t, "Hat": t} if t > 0 else {"J_Bip_C_Head": 1}
crown_tie.region = None
surface([[H(*p) for p in r] for r in grid], "hair", crown_tie, lambda i, j: .5, "HAIR"); one_light(k0, "head"); spotted(k0, [spot_in("crown", (az + 180) / 360, t) for t in ts for az in AZ] + [spot_in("crown", .5, 0), spot_in("crown", .5, 1)])
def flat_piece(name, grid, field, thick):
    """A lock of the fringe: a closed flat piece that grows thin towards its tip, where it is one corner, so that the dark outline ends in a point as well."""
    n, m = len(grid), len(grid[0]); tie = there(follow(name, [H(*q) for q in CHAINS_[name]]), None); ends = n - 1; top, under_, at = [], [], []
    for i in range(ends):
        for j, p in enumerate(grid[i]): o = np.array((p[0], p[1], .5 * (p[2] - Zy(134)))); o = o / np.linalg.norm(o) * thick * (1 - .75 * step(.55, 1, i / (n - 1))); top.append(H(*p)); under_.append(H(*(np.array(p) - o))); at.append(spot_in(field, j / (m - 1), i / (n - 1)))
    N0 = len(top); F_ = []; ij = lambda i, j: i * m + j; e = ends - 1; t = 2 * N0
    for i in range(ends - 1):
        for j in range(m - 1): F_ += [(ij(i, j), ij(i + 1, j), ij(i + 1, j + 1), ij(i, j + 1)), (N0 + ij(i, j), N0 + ij(i, j + 1), N0 + ij(i + 1, j + 1), N0 + ij(i + 1, j))]
        F_ += [(ij(i, 0), N0 + ij(i, 0), N0 + ij(i + 1, 0), ij(i + 1, 0)), (ij(i, m - 1), ij(i + 1, m - 1), N0 + ij(i + 1, m - 1), N0 + ij(i, m - 1))]
    F_ += [(ij(0, j), ij(0, j + 1), N0 + ij(0, j + 1), N0 + ij(0, j)) for j in range(m - 1)]
    for j in range(m - 1): F_ += [(ij(e, j), t, ij(e, j + 1)), (N0 + ij(e, j), N0 + ij(e, j + 1), t)]
    F_ += [(ij(e, 0), N0 + ij(e, 0), t), (ij(e, m - 1), t, N0 + ij(e, m - 1))]
    first = len(V); add(top + under_ + [H(*np.mean(grid[-1], axis=0))], F_, "hair", tie, "HAIR"); one_light(first, "head"); spotted(first, at + at + [spot_in(field, .5, 1)])
WHOLE = True
for i in range(len(PIECES)): flat_piece(PIECES[i][0], piece_grid(i, *((12, 6) if LOW else (20, 9))), f"piece{i % 6}", .0026)
def low_light(v, most=.30):
    """A way that looks up by no more than this: higher up the game draws its light band across the strand."""
    v = v.normalized(); f = U((v.x, v.y, 0)); f = f.normalized() if f.length > .05 else U((0, 1, 0)); z = max(-.9, min(most, v.z)); return tuple(f * math.sqrt(1 - z * z) + U((0, 0, z)))
def blade_lock(name, pts, wide, thick, root=.5):
    """A single strand: broad and flat towards the head, pointed at its end, with painted lines along it. The dark line of the game follows the normals: in the last piece they all look back up the strand, so the line ends in a point as the strand does. There they are steeper than the band of light on the hair begins; the ring where that changes stands twice, so that no thin light runs across the strand."""
    n = 11 if LOW else 17; q = flow(pts, n); m = 8; rings = []; at = []; shape = lambda u: min(1, root + 1.8 * u) * (1 - max(0, (u - .48) / .52) ** 1.5); gs = np.linspace(0, math.tau, m, False)
    span = float(np.linalg.norm(np.diff(q, axis=0), axis=1).sum()); tail_ = 5 if span > .085 else 8 if LOW else 12; way = lambda i: U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); far = lambda i: step(n - 1 - tail_, n - 2 - (tail_ > 5) * 2, i); turn = next(i for i in range(n) if far(i) > .45); order = [(i, False) for i in range(turn + 1)] + [(i, True) for i in range(turn, n)]
    for i, _ in order:
        u = i / (n - 1); p = U(q[i]); d = way(i); o = U((p.x, p.y + .010, .2 * (p.z - 1.38))); o = (o - d * o.dot(d)).normalized(); a = d.cross(o); r = max(.0005, wide * shape(u)); rings.append([H(*(p + a * math.cos(g) * r + o * math.sin(g) * r * thick)) for g in gs]); at += [spot_in("sidelock", .5 + .5 * math.cos(g), u) for g in gs]
    first = len(V); loft(rings, "hair", there(follow(name, [H(*c) for c in CHAINS_[name]]), None), "HAIR"); spotted(first, at + [spot_in("sidelock", .5, 0), spot_in("sidelock", .5, 1)]); one_light(first, "side"); up_ = lambda d, side: tuple((U((-d.x, -d.y, 0)) * .4 + side * .16 + U((0, 0, 1))).normalized())
    for r_, (i, last) in enumerate(order):
        if i <= n - 1 - tail_: continue
        d, k, p = way(i), far(i), U(q[i]); o = U((p.x, p.y, 0)).normalized(); mid = sum((U(c) for c in rings[r_]), U()) / m
        for j in range(m): side = (U(rings[r_][j]) - mid).normalized(); SMOOTHED[first + r_ * m + j] = up_(d, side) if last and d.z < -.3 else low_light(most=.30 - .45 * k, v=side * (1 - k) * .9 + o * (.3 if j <= m // 2 else -.3) - d * 1.2 * k)
    d = way(n - 1); SMOOTHED[first + len(order) * m + 1] = up_(d, U()) if d.z < -.3 else low_light(U((q[-1][0], q[-1][1], 0)).normalized() * .4 - d, -.14)
for name, (wide, thick) in SWIDE.items(): blade_lock(name, SIDE[name], wide, thick, .45 if name == "Hair_lock_longL" else .25)
HATW = rigid("Hat")
def knot_of_hair(c, r, field, n, m, squat, way, tie=HATW):
    """A round knot of hair. squat: how much narrower it is below."""
    first = len(V); ts_ = np.linspace(.10, math.pi - .10, m); gs = np.linspace(0, math.tau, n, False); rings_on([[H(*(c + np.array((math.sin(g), -math.cos(g), 0)) * r * math.sin(t) ** .86 * (1 - squat * step(.45, 1, t / math.pi)) * (1 + .012 * math.cos(15 * g)) + np.array((0, 0, math.cos(t) * r[2])))) for g in gs] for t in ts_], [[spot_in(field, g / math.tau, 1 - t / math.pi) for g in gs] for t in ts_], "hair", tie, "HAIR"); one_light(first, way)
surface([[H(*(np.array(hat(r, h, g)) * (1 - t) + (TOPBUN + np.array((math.sin(g), -math.cos(g), 0)) * r * PX) * t)) for g in np.linspace(0, math.tau, 20, False)] for r, h, t in ((15, 29, 0), (17.5, 32, 0), (16.5, 37, 0), (13.5, 40, .25), (11, 42, .6))], "hair", HATW, lambda i, j: .22 + .10 * math.cos(math.tau * 5 * j), "HAIR")          # the hair that comes up through the opening into the knot: without it one looked through the hat
knot_of_hair(TOPBUN, TOPR, "topbun", 24 if LOW else 40, 11 if LOW else 17, .22, "side"); knot_of_hair(NAPE, NAPER, "napebun", 20 if LOW else 32, 9 if LOW else 14, .04, "side", HEADW)
# ears
for s in (1, -1):
    C_ = U((s * 30.0 * PX, 4.5 * PX, Zy(148))); fw_ = U((s * .25, -1, 0)).normalized(); o_ = U((s * 1, .25, 0)).normalized(); up_ = U((0, .18, 1)).normalized()
    shell = lambda a, k, d: H(*(C_ + fw_ * math.cos(a) * k * (.0118 + .0030 * math.sin(a)) + up_ * math.sin(a) * k * .0225 + o_ * d)); surface([[shell(a, k, d) for a in np.linspace(0, math.tau, 16, False)] for k, d in ((.55, -.014), (.92, -.006), (1.0, .0010), (.94, .0042), (.80, .0036), (.62, .0006), (.30, .0002))], "skin", HEADW, lambda i, j: .62 if i < .65 else .10, "SKIN")
# the gold leaves behind her right ear: five slender leaves that open to the back
lc = np.array(P_((-42, 18, 146.5))[0]); leafs = ((-50, 24, 131), (-54, 30, 134.5), (-55.5, 34.5, 141), (-52, 32.5, 148), (-44, 13.5, 142.5))
def leaf(a, b, r, colour="gold"): a, b = H(*a), H(*b); first = len(V); crystal(a, b, r / BIG, colour, HEADW, sides=5, waist=.40); TONE.update({i: .62 + .22 * ((i - first) % 2) for i in range(first, len(V))})
for q in leafs: e_ = np.array(P_(q)[0]); leaf(tuple(lc + (e_ - lc) * .05), tuple(e_), .0046)
ball(H(*lc), (.0062 / BIG,) * 3, "gold", HEADW, n=8, m=6)
# the long pin through the upper knot, with a knot of gold at its end
pin = lambda t: np.array(P_((42, 18, 66.4))[0]) * (1 - t) + np.array(P_((-38, 18, 77.8))[0]) * t; tube([H(*pin(t)) for t in np.linspace(0, 1, 8)], lambda t: (.0020 + .0014 * t) / BIG, "gold", HATW, sides=6); pc = np.array(P_((-44.5, 18, 78.7))[0]); flat_ = lambda x, y, d=0: H(*(pc + np.array((x, d, -y)) * PX))
for a in range(4):
    t = a * math.pi / 2; c_, s_ = math.cos(t), math.sin(t); far = (4.0, 3.8, 5.0, 3.8)[a]; gold_line([flat_(c_ * far - s_ * 2.9 * math.sin(g) + c_ * 3.1 * math.cos(g), s_ * far + c_ * 2.9 * math.sin(g) + s_ * 3.1 * math.cos(g), .5 * (a % 2)) for g in np.linspace(0, math.tau, 12, False)], .0024 / BIG, HATW, True, 5)
ball(H(*pc), (.0052 / BIG,) * 3, "gold", HATW, n=8, m=6); ball(flat_(-9.6, 0), (.0042 / BIG,) * 3, "gold", HATW, n=8, m=5); ball(flat_(6.4, .2), (.0044 / BIG,) * 3, "gold", HATW, n=8, m=5)

# ---------------------------------------------------------------- the hat
GH = np.linspace(-math.pi, math.pi, 64 if LOW else 112, False); RO = np.linspace(HATR, RINGR, 8 if LOW else 13); RI = np.linspace(RINGR - 5, HATR - 1.5, 6 if LOW else 9); hp = lambda r, h, g: H(*hat(r, h, g))
k0 = hoop([[hp(r, straw_h(r), g) for g in GH] for r in RO] + [[hp(r, straw_h(min(r, HATR)) - 4.2 + 2.7 * step(78, 95, r), g) for g in GH] for r in RI], [[spot_in("hat", (g + math.pi) / math.tau, (HATR - r) / (HATR - RINGR)) for g in GH] for r in RO] + [[spot_in("under", (g + math.pi) / math.tau, 1 - (r - RINGR + 5) / (HATR - RINGR + 3.5)) for g in GH] for r in RI], "straw", HATW)
first = len(V); rr = 5 if LOW else 8; v_ = [hp(HATR - .4 + 3.0 * math.cos(q), -.4 + 3.0 * math.sin(q), g) for g in GH for q in np.linspace(0, math.tau, rr, False)]; n_ = len(GH); add(v_, [(i * rr + q, i * rr + (q + 1) % rr, (i + 1) % n_ * rr + (q + 1) % rr, (i + 1) % n_ * rr + q) for i in range(n_) for q in range(rr)], "straw", HATW); TONE.update({first + i: .46 + .30 * max(0, math.sin(i % rr * math.tau / rr)) - .36 * max(0, -math.sin(i % rr * math.tau / rr + .4)) for i in range(len(v_))})          # the rolled rim
for i in range(16):          # its bindings, one at each rib
    g0_ = (i * math.tau / 16 + math.pi) % math.tau - math.pi; surface([[hp(HATR - .4 + k * math.cos(q), -.4 + k * math.sin(q), g0_ + d / HATR) for q in np.linspace(0, math.tau, 7, False)] for d, k in ((-1.7, 2.6), (-1.5, 3.9), (1.5, 3.9), (1.7, 2.6))], "straw", HATW, lambda i_, j: .30 + .30 * max(0, math.sin(j * math.tau)))
RG = [(27.0, 34.2, .30), (27.2, 36.0, .42), (25.0, 38.2, .74), (20.5, 40.4, .58), (17.2, 40.0, .30), (16.6, 37.0, .05), (20.0, 33.5, .05)]; GR = np.linspace(-math.pi, math.pi, 32 if LOW else 48, False); first = hoop([[hp(r, h, g) for g in GR] for r, h, _ in RG], None, "gold", HATW); TONE.update({first + i * len(GR) + j: max(0, t - .22 + .46 * math.exp(-(g / .28) ** 2) + .46 * math.exp(-((abs(g) - math.pi) / .28) ** 2) + .30 * math.exp(-((abs(g) - 1.6) / .2) ** 2)) for i, (_, _, t) in enumerate(RG) for j, g in enumerate(GR)})
# the two bands of pale blue silk, each from a small ring at the rim
for s, k in ((1, "L"), (-1, "R")):
    nm = f"Ribbon_hat{k}"; tie = there(follow(nm, [H(*q) for q in CHAINS_[nm]]), None); pts = BANDWAY[k]; n = 20 if LOW else 34; q = flow(pts, n); rows_, sp = [], []
    for i in range(n):
        u = i / (n - 1); d = q[min(i + 1, n - 1)] - q[max(i - 1, 0)]; d = d / np.linalg.norm(d); ang = math.radians(38 + 100 * step(.26, .60, u)); w = np.array((s * math.cos(ang), math.sin(ang), 0)); w = w - d * (w @ d); w /= np.linalg.norm(w); half = np.interp(u, (0, .02, .06, .4, 1), (4.0, 5.6, 6.3, 6.6, 7.8)) * PX; rows_.append([H(*(q[i] + w * x * half + np.array((0, 0, -1)) * (.016 * x * step(.95, 1, u)))) for x in (-1, -.35, .35, 1)]); sp.append([spot_in("hatband", .5 + .5 * x, 1 - u) for x in (-1, -.35, .35, 1)])
    c0 = len(K); rings_on(rows_, sp, "band", tie, thick=.0022 / BIG); made_of(c0, "WHITE_CLOTH"); h0, h1 = hook(s), hook(s, 7.0); tube([H(*h0), H(*h1)], lambda t: .0030 / BIG, "under", HATW, sides=5); fr_ = np.array((s * .70, -.71, 0)); gold_line([H(*(h1 + np.array((0, 0, -2.6 * PX)) + np.array((s * .71, .70, 0)) * math.cos(g) * 2.9 * PX + np.array((0, 0, 1)) * math.sin(g) * 3.5 * PX)) for g in np.linspace(0, math.tau, 12, False)], .0030 / BIG, HATW, True, 5)
WHOLE = False
LIGHTS[LOW] = (len(V), dict(SMOOTHED))
