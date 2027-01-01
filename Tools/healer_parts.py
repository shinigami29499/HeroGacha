"""healer_parts.py: hood, short cape, torn teal cloak, long cream dress with gold leaves, braids, belt, satchel and boots of Tansy, after the owner's sheet of 1 January 2027 (work/tansy-owner-2027-01-01). Run by make_healer.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
One pixel of the sheet is .00257 of the fight body (627 pixels from the tip of the hood to the floor). Places named small are those of the fight body; T() gives the place of the grown one."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 28 if LOW else 40; ANGLES = np.linspace(0, math.tau, ROUND, False)
def wrap(a): return (a + math.pi) % math.tau - math.pi
def way_(x, xs, ys): return float(np.interp(x, xs, ys))
def T(x, y, z):
    """The place of the grown trunk that stands at x, y, z in the fight."""
    lo, hi = .80, 1.45
    for _ in range(22):
        mid = (lo + hi) / 2
        if small_trunk(U((0, 0, mid))).z < z: lo = mid
        else: hi = mid
    q = small_trunk(U((1, 1.012, lo))); return U((x / q.x, .012 + (y - .012) / (q.y - .012), lo))
def whole(f):
    """Also the small things, in both bodies."""
    def g(*a, **k):
        global WHOLE
        old, WHOLE = WHOLE, True; f(*a, **k); WHOLE = old
    return g
def line(pts, r, colour, weight, sides=4): tube(pts, lambda t: r, colour, weight, sides=sides)
line = whole(line)
@whole
def ribbon(on, pts, wide, colour, weight, closed=False, up=.0016, thick=.0035):
    """A flat drawn stroke on a cloth. on(x, y, off): the place x aside and y up on it."""
    P = np.array(pts, float); n = len(P); g = []
    for i in range(n + (1 if closed else 0)):
        a, b = (P[(i - 1) % n], P[(i + 1) % n]) if closed else (P[max(i - 1, 0)], P[min(i + 1, n - 1)]); c = P[i % n]
        d1, d2 = c - a, b - c; d1 = d1 / (np.linalg.norm(d1) or 1); d2 = d2 / (np.linalg.norm(d2) or 1); d1 = d2 if not d1.any() else d1; d2 = d1 if not d2.any() else d2
        t = d1 + d2; t /= np.linalg.norm(t) or 1; m = np.array([-t[1], t[0]]) * wide / max(.5, abs(float(np.dot(t, d1)))); g.append([on(*(c + m * k), up) for k in (-1, 1)])
    slab(g, thick, colour, weight)
@whole
def plate(on, x, y, wide, high, colour, weight, up=.003, thick=.005, dome=0):
    """A diamond that lies on a cloth."""
    slab([[on(x + wide * max(.02, 1 - abs(t)) * k, y + high * t, up + dome * (1 - abs(t)) * (1 - abs(k))) for k in (-1, 0, 1)] for t in np.linspace(-1, 1, 5)], thick, colour, weight)
def smooth(pts, n=4):
    """A round way through the points of a drawn curl."""
    P = [np.array(p, float) for p in pts]; P = [2 * P[0] - P[1]] + P + [2 * P[-1] - P[-2]]; out = []
    for a, b, c, d in zip(P, P[1:], P[2:], P[3:]): out += [tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)) for t in np.arange(n) / n]
    return out + [tuple(P[-2])]
diamond = lambda x, y, w, h: [(x, y - h), (x + w, y), (x, y + h), (x - w, y)]
def lined(grid, thick, colour, inner, weight, light=None, dim=.10):
    """A sheet with a lining of another colour. light(row, column from 0 to 1): the painted light outside."""
    first, k = len(V), len(C); slab(grid, thick, colour, weight)
    if len(V) == first: return
    R, N = len(grid), len(grid[0])
    for i in range((R - 1) * (N - 1)): C[k + 2 * i + 1] = inner
    for i in range(R):
        for j in range(N):
            if light: TONE[first + i * N + j] = max(0, min(1, light(i / (R - 1), j / (N - 1))))
            TONE[first + R * N + i * N + j] = dim
def mirrored(on): return lambda x, y, off=0: on(-x, y, off)
def drop(c, wide, high, colour, weight): crystal(U(c) + U((0, 0, high)), U(c) - U((0, 0, high * .75)), wide, colour, weight, sides=6, waist=.62)
drop = whole(drop)
@whole
def tassel(top_, low, wide, colour, weight, cap="gold"):
    top_, low = U(top_), U(low); n = 10
    ring_ = lambda t, r: [top_.lerp(low, t) + U((math.cos(a), math.sin(a), 0)) * wide * r for a in np.linspace(0, math.tau, n, False)]
    first = len(V); loft([ring_(t, r) for t, r in ((.16, .45), (.30, .70), (.65, .90), (1, 1.0))], colour, weight)
    for i in range(4):
        for j in range(n): TONE[first + i * n + j] = .75 if j % 2 else .25
    loft([ring_(t, r) for t, r in ((0, .22), (.05, .5), (.13, .55), (.20, .42))], cap, weight)

# ---------------------------------------------------------------- trunk: bare throat, the loose cream bodice
loft([[around(z, a) for a in ANGLES] for z in (1.17, 1.20, 1.23, 1.26, 1.28, 1.30, 1.32, 1.34, 1.355, 1.368, 1.382)], "skin", trunk, "SKIN")
def top(a): return way_(abs(wrap(a)), [0, .25, .60, 1.2, math.pi], [1.312, 1.326, 1.350, 1.350, 1.356])
FR = (0, .10, .16, .24, .34, .46, .58, .70, .82, .91, 1)
def bodice(t, a, off=.0050):
    z = 1.06 + (top(a) - 1.06) * t; return around(z, a, off + .016 * math.exp(-((z - 1.128) / .022) ** 2) + .0022 * math.cos(11 * a) * math.exp(-((z - 1.13) / .05) ** 2))
first = len(V); loft([[bodice(t, a) for a in ANGLES] for t in FR], "white", trunk)
tube([bodice(1.0, a, .0065) for a in np.linspace(0, math.tau, 40 if LOW else 72, False)], .0032, "gild", trunk, sides=4, closed=True)
CH = [[U((math.sin(a) * r, .030 - math.cos(a) * r, z)) for a in np.linspace(0, math.tau, 20, False)] for z, r in ((1.390, .0480), (1.393, .0515), (1.412, .0505), (1.415, .0470))]
old_, WHOLE = WHOLE, True; loft(CH, "white", trunk); WHOLE = old_          # the plain band at her throat

# ---------------------------------------------------------------- the long dress: an under-skirt and an over-skirt cut at four places, one shape, so neither looks through the other
SMTOP, SMLOW = small_trunk(U((0, 0, SKTOP))).z, small_leg(U((.09, 0, SKLOW))).z; print("DRESS from %.3f to %.3f" % (SMTOP, SMLOW))
def small_skirt(p): t = (SKTOP - p.z) / (SKTOP - SKLOW); return U((p.x * mix(t, .915, .97), .012 + (p.y - .012) * mix(t, .93, .97), SMTOP + (SMLOW - SMTOP) * t))
def high_(z): return SKTOP - (SMTOP - z) / (SMTOP - SMLOW) * (SKTOP - SKLOW)          # small height of the skirt: its grown one
def on_skirt(a, z):
    """Weights of a point of the skirt: the trunk at the top, further down the two nearest chains."""
    d = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); own = step(.03, .22, d); p = skirt(a, z)
    w = {n: x * (1 - own) for n, x in trunk(p).items()}; c = (a / math.tau * SKC) % SKC; i = int(c); f = c - i; r = d * (SKR - 1) - .5; j = max(0, min(SKR - 2, math.floor(r))); g = min(1, max(0, r - j)); n = min(SKR - 2, j + 1)
    for chain_, x in ((i % SKC, 1 - f), ((i + 1) % SKC, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    return best4(w)
def turn_of(p):
    """The angle of the skirt that a place belongs to; it is wider than deep."""
    z = min(SKTOP, max(SKLOW, p[2])); wide = skirt(math.pi / 2, z).x; deep = abs(skirt(0 if p[1] < .014 else math.pi, z).y - .014); return math.atan2(p[0] / wide, -(p[1] - .014) / deep)
skirtw = there(lambda p: on_skirt(turn_of(p), p[2]), small_skirt)
CUT, CUTB = .56, math.pi - .52                           # where the over-skirt is open: beside the front and beside the back
SA = np.sort(np.r_[np.linspace(-math.pi, math.pi, 56 if LOW else 96, False), [s * c + d for s in (1, -1) for c in (CUT, CUTB) for d in (-.012, .012)]])
def flap(a): b = abs(wrap(a)); return 1 if b < CUT or b > CUTB else 0          # the front and the back lie over the sides
def layer(off, hem, colour, rows, edge=None):
    band = .020 if edge else .010
    def height(a, t): return sash_z(a) + (hem(a) - sash_z(a)) * t
    ts = np.r_[np.linspace(0, .90, rows), 1 - band / .72, 1]; o = lambda a: off + (.009 * flap(a) if edge else 0)
    outer = [[skirt(a, height(a, t), o(a) * min(1, .3 + t) + .0045) for a in SA] for t in ts]; back_ = (1, .86, .6, .3, 0)
    under = [[skirt(a, height(a, t), o(a) * min(1, .3 + t)) for a in SA] for t in back_]; ties = [on_skirt(a, height(a, t)) for t in list(ts) + list(back_) for a in SA]
    ties_region[0] = small_skirt; first = len(V); ring(outer, under, [colour] * (len(ts) - 2) + [edge or colour] * 2 + [colour] * 5, ties)
    for i, t in enumerate(ts):
        for j, a in enumerate(SA): TONE[first + i * len(SA) + j] = max(0, min(1, .64 + .22 * math.cos(FOLDS * a) * min(1, .3 + t) - .30 * max(0, 1 - t / .16) - (.18 if edge and not flap(a) else 0)))
    for i in range(len(under) * len(SA)): TONE[first + len(ts) * len(SA) + i] = .10
under_hem = lambda a: SKLOW + .004 + .005 * math.cos(8 * a)
over_hem = lambda a: high_((.291 if flap(a) else .318) + .004 * math.cos(FOLDS * a))
layer(.000, under_hem, "white", 10 if LOW else 14)
layer(.012, over_hem, "white", 10 if LOW else 14, "gild")
def on_dress(a0, up=0, turned=1):
    """x aside and y up from the hem of the over-skirt at a0."""
    def f(x, y, off=0): z = over_hem(a0) + y; a = a0 + turned * x / (.13 + .15 * max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW)))); return skirt(a, z, .012 + .009 * flap(a0) * min(1, .3 + (SKTOP - z) / .75) + .0045 + off)
    return f
for s in (1, -1):                                        # the cuts, as a line of shade
    for c in (CUT, CUTB): line([skirt(s * c, z, .0175) for z in np.linspace(over_hem(s * c * 1.02), high_(.66 if c == CUT else .55), 12)], .0018, "glove", skirtw, sides=3)
curl = smooth([(.004, .008), (.020, .032), (.042, .048), (.060, .040), (.060, .022), (.046, .020), (.045, .029)])
for a0 in (0, math.pi):                                  # the gold leaf in the middle of the front and of the back
    for d in (1, -1):
        on = on_dress(a0, turned=d); ribbon(on, curl, .0034, "gild", skirtw); ribbon(on, smooth([(.004, .010), (.018, .030), (.004, .054)]), .0032, "gild", skirtw); ribbon(on, smooth([(.020, .010), (.040, .024), (.036, .008)]), .0028, "gild", skirtw)
    ribbon(on_dress(a0), diamond(0, .084, .018, .034), .0036, "gild", skirtw, closed=True)
for s in (1, -1):                                        # the tall points beside the two front cuts, each with two small stones over it
    on = on_dress(s * (CUT + .035), turned=s); ribbon(on, [(.000, .010), (.000, .060), (.004, .110), (.002, .165), (.004, .225)], .0036, "gild", skirtw)
    ribbon(on, [(.004, .225), (.022, .165), (.034, .128), (.022, .075), (.012, .030)], .0036, "gild", skirtw)
    plate(on, .004, .254, .006, .015, "gild", skirtw, .0012, .003); plate(on, .003, .281, .0035, .007, "gild", skirtw, .0012, .003)
    at_ = lambda x, y, off=0, on=on: on(x + .022, y, off)
    ribbon(at_, curl, .0034, "gild", skirtw); ribbon(at_, smooth([(.044, .006), (.062, .022), (.080, .030), (.094, .020), (.090, .009)]), .0032, "gild", skirtw); ribbon(at_, smooth([(.012, .036), (.032, .062), (.040, .082), (.028, .092), (.019, .082), (.026, .075)]), .0032, "gild", skirtw)

# ---------------------------------------------------------------- belt with its buckle, the slanting strap with the ring, chains and tassels, satchel and flask
AS = np.linspace(-math.pi, math.pi, 40 if LOW else 64, False)
def belt(a, dz, off): z = sash_z(a) + dz; return skirt(a, z, off) if z < SKTOP else around(z, a, off + .006)
rows_ = np.linspace(.026, -.020, 4); ties_region[0] = small_skirt; hoop1 = [[belt(a, d, .026) for a in AS] for d in rows_] + [[belt(a, d, .014) for a in AS] for d in rows_[::-1]]
ring(hoop1[:4], hoop1[4:], ["brown"] * 8, [trunk(p) for r in hoop1 for p in r]); beltw = there(trunk, small_skirt)
on_belt = lambda x, y, off=0: belt(x / .115, y + .003, .026 + off)
ribbon(on_belt, [(-.021, -.024), (.021, -.024), (.021, .024), (-.021, .024)], .0038, "gold", beltw, closed=True, up=.006, thick=.008); ribbon(on_belt, [(-.021, 0), (.012, 0)], .0024, "gold", beltw, up=.007, thick=.006)
for x in (-.066, .072, .098): ribbon(on_belt, [(x, .026), (x, -.024)], .0060, "dark" if x < 0 else "gold", beltw, up=.004, thick=.006)          # the loops the chains hang from
on_strap = lambda x, y, off=0: skirt(x, y, .030 + off)
def strap(ends, wide, n):
    (a0, z0), (a1, z1) = ends; k = np.linspace(0, 1, n); mid_ = [(a0 + (a1 - a0) * t, z0 + (z1 - z0) * t) for t in k]
    ribs = [[skirt(a, z + d * wide, .034 - .003 * abs(d)) for d in (-1, 0, 1)] for a, z in mid_]; slab(ribs, .008, "brown", skirtw); return mid_
RING = (.62, .918)
front_ = strap(((-.46, 1.066), (RING[0] - .06, RING[1] + .010)), .020, 14); strap(((RING[0] + .06, RING[1] - .012), (.98, .892)), .016, 5)
strap(((math.tau - 2.75, 1.066), (1.75, .910)), .018, 14)          # behind her, down to the satchel
stud = skirt(*front_[7], .036); ball(stud, (.018, .007, .018), "dark", skirtw, n=10, m=7)
hoop_at = skirt(*RING, .044); out_ = U((math.sin(RING[0]), -math.cos(RING[0]), 0)); side_ = U((out_.y, -out_.x, 0)) * -1
old_, WHOLE = WHOLE, True; tube([hoop_at + side_ * math.cos(q) * .019 + U((0, 0, math.sin(q) * .019)) for q in np.linspace(0, math.tau, 14, False)], .0040, "gold", skirtw, sides=5, closed=True); WHOLE = old_
hung = {i: there(along(f"Ribbon_charm_{i}", CHARMS[f"Ribbon_charm_{i}"]), small_skirt) for i in range(4)}
pts = CHARMS["Ribbon_charm_0"]; place_ = lambda t, pts=pts: U(tuple(np.interp(t * 3, range(4), [p[k] for p in pts]) for k in range(3)))
old_, WHOLE = WHOLE, True
for t, r in ((.10, .0115), (.27, .0125), (.43, .0115)):
    c = place_(t); tube([c + U((math.cos(q) * r, 0, math.sin(q) * r)) for q in np.linspace(0, math.tau, 12, False)], .0034, "gold", hung[0], sides=5, closed=True)
WHOLE = old_
tassel(place_(.50), place_(1), .0125, "dark", hung[0])
for i in (1, 2): q = CHARMS[f"Ribbon_charm_{i}"]; tassel(q[0], q[3], .0160, "tassel", hung[i])
q = CHARMS["Ribbon_charm_3"]; line([q[0] + U((0, 0, -.012)), q[1], q[2]], .0022, "gold", hung[3]); drop(q[3] + U((0, 0, .004)), .0105, .022, "gem", hung[3])
BA = 1.12; BAG = skirt(BA, .845, .046); OUT = U((math.sin(BA), -math.cos(BA), 0)); ACROSS = U((-OUT.y, OUT.x, 0)) * -1          # ACROSS: to the front of her
if ACROSS.y > 0: ACROSS = -ACROSS
bagw = there(lambda p: on_skirt(BA, .90), small_skirt)
def bag_at(x, y, z): return BAG + ACROSS * x + OUT * (y - .10 * z) + U((0, 0, z))
@whole
def slabbox(wide, deep, z0, z1, colour, x0=0, y0=0, round_=.35, n=14, taper=0):
    loft([[bag_at(x0 + math.copysign(abs(math.cos(a)) ** round_, math.cos(a)) * (wide - taper * (z1 - z) / (z1 - z0)), y0 + math.copysign(abs(math.sin(a)) ** round_, math.sin(a)) * deep, z) for a in np.linspace(0, math.tau, n, False)] for z in np.linspace(z0, z1, 4)], colour, bagw)
slabbox(.066, .030, -.085, .070, "brown", taper=.004); slabbox(.070, .034, -.004, .076, "dark"); slabbox(.044, .010, -.070, -.012, "brown", y0=.030); slabbox(.009, .005, -.050, .030, "dark", y0=.040); slabbox(.012, .006, -.012, .004, "gold", y0=.042)
def flask(z, r): return [bag_at(.046 + math.cos(a) * r, .040 + math.sin(a) * r, z) for a in np.linspace(0, math.tau, 12, False)]
flask_ = whole(loft); flask_([flask(z, r) for z, r in ((.026, .010), (.032, .021), (.046, .0275), (.060, .0265))], "blue", bagw); flask_([flask(z, r) for z, r in ((.060, .0268), (.072, .021), (.083, .0115), (.112, .0105), (.116, .0130), (.120, .0125))], "glass", bagw); flask_([flask(z, r) for z, r in ((.119, .0090), (.126, .0100), (.139, .0095))], "tassel", bagw)

# ---------------------------------------------------------------- arms: short wide cream sleeves with gold, long mauve gloves with a cut-out on the back of the hand
def radius(x): return way_(x, [.060, .085, .105, .125, .155, .19, .23, .30, .36, .40, .45, .50, .55], [.037, .041, .042, .040, .0335, .031, .030, .0285, .0262, .027, .027, .0235, .0205])
def height_(x): return way_(x, [.060, .105, .155], [1.313, 1.322, 1.330])
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    def round_(x, off=0, n=20 if LOW else 24): r = radius(x) + off; return [U((s * x, .022 + r * math.cos(a), height_(x) + r * math.sin(a))) for a in np.linspace(0, math.tau, n, False)]
    loft([round_(x) for x in (.060, .078, .092, .105, .120, .138, .158, .180, .205, .232, .262)], "skin", w, "SKIN")
    first = len(V); n_ = 20 if LOW else 24; xs = (.200, .235, .268, .305, .335, .352, .368, .385, .405, .425, .450, .485, .520, .552); loft([round_(x, .0032 + .0012 * (i % 2)) for i, x in enumerate(xs)], "glove", w)
    on_arm_ = lambda x, y, off=0, s=s: U((s * x, .022 + math.sin(y / (radius(x) + .004)) * (radius(x) + .0034 + off), height_(x) + math.cos(y / (radius(x) + .004)) * (radius(x) + .0034 + off)))
    ribbon(on_arm_, [(.553, -.014), (.553, .014)], .003, "glove", w); slab([[on_arm_(x, half_ * j, .0012) for j in (-1, 0, 1)] for x, half_ in ((.545, .020), (.565, .015), (.585, .008), (.600, .001))], .004, "glove", w)
    plate(on_arm_, .548, 0, .024, .0125, "skin", w, .0032, .004); ribbon(on_arm_, diamond(.548, 0, .025, .0135), .0014, "dark", w, closed=True, up=.0036)
    N = 28 if LOW else 42; A = np.linspace(0, math.tau, N, False)
    def tie(p, v, a):
        own = step(.45, .95, v) * .8; u = (a % math.tau) / math.tau * 8; c = int(u) % 8; f = u - int(u); r = (v - .30) / .35 - .5; j = max(0, min(1, math.floor(r))); g = min(1, max(0, r - j)); n = min(1, j + 1)
        got = {m: x * (1 - own) for m, x in w(p).items()}
        for i, x in ((c, 1 - f), ((c + 1) % 8, f)):
            for row, y in ((j, 1 - g), (n, g)): got[f"Cloth_Sleeve{k}_{i}_{row}"] = got.get(f"Cloth_Sleeve{k}_{i}_{row}", 0) + x * y * own
        return best4(got)
    vs = np.r_[np.linspace(0, .90, 6), .945, 1]; rows = [(v, .003) for v in vs] + [(v, -.002) for v in reversed(vs)]; R_ = len(vs)
    rings = [[frill_(s, v, a, off) for a in A] for v, off in rows]; ways = [tie(p, v, a) for (v, _), r in zip(rows, rings) for a, p in zip(A, r)]
    ways += [w(np.mean([tuple(p) for p in rings[i]], axis=0)) for i in (0, -1)]; it = iter(ways); f = lambda p: next(it); f.region = "arm"
    first = len(V); bands(rings, ["white"] * (R_ - 2) + ["gild"] + ["white"] * R_, f)
    for i, (v, _) in enumerate(rows):
        for j, a in enumerate(A): TONE[first + i * N + j] = max(0, min(1, .66 + .22 * math.cos(6 * a) * min(1, .3 + v))) if i < R_ else .10
    on_sleeve = lambda x, y, off=0, s=s: frill_(s, x, y / .060, .003 + off)
    def sleeve_way(p, s=s): v = (abs(p[0]) - .120) / .215; return tie(U(p), v, math.atan2(p[1] - .022, p[2] - 1.329))
    sleevew = there(sleeve_way, "arm"); ribbon(on_sleeve, diamond(.66, 0, .17, .017), .0026, "gild", sleevew, closed=True) if False else None
    dia = [(.86, 0), (.68, .018), (.46, 0), (.68, -.018)]; ribbon(lambda x, y, off=0: on_sleeve(x / .18, y, off), [(x * .18, y) for x, y in dia], .0026, "gild", sleevew, closed=True)
    for d in (1, -1): ribbon(lambda x, y, off=0, d=d: on_sleeve(x / .18, d * y, off), [(.90 * .18, .008), (.80 * .18, .026), (.62 * .18, .036), (.56 * .18, .050), (.68 * .18, .056), (.74 * .18, .046)], .0026, "gild", sleevew)

# ---------------------------------------------------------------- bare legs under the dress, plain brown boots with a turned cuff
def limb(s, z, a, off):
    off -= .010 * step(.72, .84, z)
    x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); A = np.linspace(-math.pi, math.pi, 24 if LOW else 36, False)
    loft([[limb(s, z, a, 0) for a in A] for z in np.r_[np.linspace(.84, .54, 7), .515, .482, .45, np.linspace(.42, .22, 6)]], "skin", w, "SKIN")
    loft([[limb(s, z, a, .0075 + b) for a in A] for z, b in ((.284, .002), (.235, .002), (.210, .002), (.190, .0030), (.172, .0012), (.155, .0030), (.138, .0010), (.120, .0030), (.100, .003))], "brown", w)
    bands([[limb(s, z + .006 * math.cos(2 * a) * (o > .012), a, o) for a in A] for z, o in ((.206, .0095), (.209, .0165), (.280, .0190), (.286, .0095))], ["dark"] * 3, w)
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1]))
    def hoop2(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.086, .020, .044, .122), (.080, .035, .028, .150), (.046, .043, .020, .152), (.012, .043, .016, .142), (-.014, .042, .012, .124), (-.038, .043, .008, .107), (-.064, .044, .005, .093), (-.088, .042, .004, .081), (-.106, .035, .005, .067), (-.119, .023, .008, .051), (-.126, .010, .014, .036)]
    bands([hoop2(*r) for r in shoe], ["brown"] * (len(shoe) - 1), fw)
    half = lambda y: float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))
    def block(ys, z0, z1, narrow=.98, colour="dark"):
        loft([[U((s * X + sx * (half(y) * narrow), y, z)) for sx, y in [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]] for z in (z0, (z0 + z1) / 2, z1)], colour, fw)
    block((.030, .050, .070, .084), 0, .036); block((-.024, -.048, -.072, -.092, -.107, -.116), 0, .014, 1.03)

# ---------------------------------------------------------------- the short cape. It is drawn as it hangs with her arms lowered and then taken back to the pose of the file, so that it lies on the shoulder and falls round the arm
LOWERED = math.radians(52)
def cape_ways(p, a):
    side = abs(math.sin(a)) ** 1.5; x = abs(p[0]); k = "L" if p[0] > 0 else "R"; much = .92 * step(.075, .235, x) * side; w = {n: q * (1 - much) for n, q in trunk(p).items()}
    for n, q in ((f"Fix_{k}_Deltoid", .40), (f"J_Bip_{k}_UpperArm", .60)): w[n] = w.get(n, 0) + q * much
    return best4(w)
def hung_back(p, w):
    s = 1 if p.x > 0 else -1; k = "L" if s > 0 else "R"; J = JOINT[f"J_Bip_{k}_UpperArm"]; M = np.zeros((4, 4))
    for n, q in w.items():
        t = LOWERED * (1 if n.endswith("UpperArm") else .5 if n.endswith("Deltoid") else 0); M += q * np.array(Matrix.Translation(J) @ Matrix.Rotation(s * t, 4, "Y") @ Matrix.Translation(-J))
    return U(tuple((np.linalg.inv(M) @ np.array([*p, 1]))[:3]))
CV = (0, .25, .5, .75, 1)
def cape_hangs(a, v, off=0):
    """a: round her, 0 the front; v: from the neck (0) to the hem (1). As it hangs, in the grown body."""
    s, c = math.sin(a), math.cos(a); f = lambda *q: float(np.interp(v, CV, q)); x = f(.066, .140, .192, .230, .256) + off
    deep = (f(.060, .100, .126, .142, .152) if c > 0 else f(.058, .096, .118, .134, .146)) + off; side = s * s; z = f(1.243, 1.212, 1.178, 1.142, 1.108) * side + (f(1.222, 1.186, 1.146, 1.100, 1.052) if c > 0 else f(1.240, 1.200, 1.156, 1.104, 1.050)) * (1 - side)
    wavy = 1 + .030 * v ** 2 * math.cos(10 * a); return T(math.copysign(abs(s) ** .88, s) * x * wavy, .020 - math.copysign(abs(c) ** .88, c) * deep * wavy, z)
CAPE = {}
def cape_pt(a, v, off=0):
    p = cape_hangs(a, v, off); w = cape_ways(p, a); q = hung_back(p, w); CAPE[tuple(round(c, 5) for c in q)] = w; return q
def cape_w(p):
    q = CAPE.get(tuple(round(float(c), 5) for c in p))
    if q: return q
    near = min(CAPE, key=lambda k: (k[0] - p[0]) ** 2 + (k[1] - p[1]) ** 2 + (k[2] - p[2]) ** 2); return CAPE[near]
cape_w.region = None
def open_(v): return way_(v, [0, .22, .30, .55, 1], [.62, .10, .10, .22, .34])
NA, NV = (41, 9) if LOW else (65, 13)
lined([[cape_pt(open_(v) + (math.tau - 2 * open_(v)) * u, v, .004) for u in np.linspace(0, 1, NA)] for v in np.linspace(0, 1, NV)], .006, "green", "teal", cape_w, lambda v, u: .62 + .20 * math.cos(u * 10 * math.tau) * v)
on_cape = lambda a0: (lambda x, y, off=0: cape_pt(a0 + x / .20, y, .004 + off))
for s in (1, -1):
    ribbon(on_cape(0), [((s * (open_(v) + .030)) * .20, v) for v in np.linspace(.32, .94, 7)], .0020, "white", cape_w)
    on = on_cape(s * 1.50); high = .20
    plate(on, 0, .44, .036, .235, "gold", cape_w, .0050, .006); ribbon(on, diamond(0, .44, .030, .195), .0022, "gild", cape_w, closed=True, up=.0065) if False else None
    plate(on, 0, .44, .025, .165, "gild", cape_w, .0068, .004); plate(on, 0, .44, .014, .100, "teal", cape_w, .0085, .004, .005); plate(on, 0, .44, .008, .060, "gem", cape_w, .0100, .004, .005)
hem_ = [(open_(.93) + .03 + (math.tau - 2 * open_(.93) - .06) * u) for u in np.linspace(0, 1, 61 if LOW else 121)]
@whole
def lace():
    g = [[cape_pt(a, .945, .0062), cape_pt(a, .915 - (.030 if i % 2 else 0), .0062)] for i, a in enumerate(hem_)]; slab(g, .003, "white", cape_w)
lace()
# the cowl: two soft folds of the hood that lie round her neck and meet under the brooch
def fold(way, r, light=.62):
    pts = [T(*p) for p in eased(way, 21 if LOW else 31)]; n = len(pts); first = len(V)
    tube(pts, lambda t: r * (.42 + .58 * math.sin(math.pi * t) ** .6), "green", trunk, sides=10)
    if len(V) > first:
        for i in range(n):
            for j in range(10): TONE[first + i * 10 + j] = light - .25 * (j in (5, 6, 7)) + .08 * math.cos(i * 1.7)
fold(((.010, -.118, 1.200), (.055, -.090, 1.226), (.100, -.030, 1.246), (.105, .050, 1.262), (.060, .108, 1.262), (0, .122, 1.256), (-.060, .108, 1.262), (-.105, .050, 1.262), (-.100, -.030, 1.246), (-.055, -.090, 1.226), (-.010, -.118, 1.200)), .030)
fold(((.012, -.122, 1.196), (.070, -.096, 1.210), (.128, -.030, 1.222), (.136, .050, 1.226), (.080, .122, 1.214), (0, .146, 1.200), (-.080, .122, 1.214), (-.136, .050, 1.226), (-.128, -.030, 1.222), (-.070, -.096, 1.210), (-.012, -.122, 1.196)), .026, .52)
# the brooch: a round green stone, under it a large drop, both in gold
at = T(0, -.146, 1.200); flat_ = there(trunk, "trunk")
@whole
def oval(c, rx, rz, deep, colour, n=14):
    c = U(c); first = len(V); loft([[c + U((math.cos(a) * rx * k, -deep * h, math.sin(a) * rz * k)) for a in np.linspace(0, math.tau, n, False)] for k, h in ((1, -.6), (1, .2), (.72, .8), (.3, 1))], colour, flat_)
    for i in range(4 * n): TONE[first + i] = .85 if math.sin(math.tau * (i % n) / n + .6) > .3 else .40
oval(at, .019, .019, .006, "gold"); oval(at + U((0, -.005, 0)), .012, .012, .006, "gem"); low_ = at + U((0, -.003, -.058)); oval(low_, .024, .032, .007, "gold"); oval(low_ + U((0, -.006, 0)), .016, .023, .008, "gem")
line([at + U((0, -.002, -.016)), low_ + U((0, -.002, .030))], .0045, "gold", flat_); drop(low_ + U((0, -.001, -.036)), .007, .012, "gold", flat_)
for s in (1, -1): line([low_ + U((s * .020, .002, .018)), low_ + U((s * .040, .010, .030)), at + U((s * .050, .020, -.012))], .0022, "gold", flat_)

# ---------------------------------------------------------------- the torn teal cloak: two long pieces behind her, apart in the middle
def small_tail(p): top_, low = small_trunk(U((0, 0, TTOP))).z, small_leg(U((.09, 0, TLOW))).z; t = (TTOP - p.z) / (TTOP - TLOW); return U((p.x * .96, .012 + (p.y - .012) * .97, top_ + (low - top_) * t))
def tail_w(p):
    v = max(0, min(1, (TTOP - p[2]) / (TTOP - TLOW))); u = max(0, min(1, p[0] / (2 * tail_at(1, v).x) + .5)); c = u * (TC - 1); i = min(TC - 2, int(c)); f = c - i; r = v * TP - .5; j = max(0, min(TP - 1, math.floor(r))); g = min(1, max(0, r - j)); n = min(TP - 1, j + 1); own = step(0, .14, v)
    w = {m: q * (1 - own) for m, q in trunk(p).items()}
    for c_, x in ((i, 1 - f), (i + 1, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Cloak_{c_}_{row}"] = w.get(f"Cloth_Cloak_{c_}_{row}", 0) + x * y * own
    return best4(w)
tail_w.region = small_tail
EDGE = ((0, .86), (.18, .85), (.33, .82), (.38, .74), (.43, .86), (.62, .86), (.74, .85), (.79, .77), (.84, .88), (.93, .93), (1, 1.0))          # how far each part of a piece reaches down, from the inner edge to the outer one
us_ = np.unique(np.r_[[q[0] for q in EDGE], np.linspace(0, 1, 9 if LOW else 25)]); TR = 10 if LOW else 16
for s in (1, -1):
    def tail_pt(q, v): v = v * way_(q, *zip(*EDGE)); inner_ = mix(v, .50, .36, .30, .28); return tail_at(.5 + s * .5 * (inner_ + (1 - inner_) * q), v) + U((0, .010 * math.cos(q * 13) * v, 0))
    g = [[tail_pt(q, v) for q in (us_ if s > 0 else us_[::-1])] for v in np.linspace(0, 1, TR)]; lined(g, .005, "teal", "teal", tail_w, lambda v, u: .60 + .18 * math.cos((u if s > 0 else 1 - u) * 13) - .20 * max(0, 1 - v * 4), .22)

# ---------------------------------------------------------------- the hood: two halves with a seam over the head and a point at the top; its rim leans back past the ears
def through(points, q): t = np.linspace(0, 1, len(points)); return np.array([np.interp(q, t, [p[k] for p in points]) for k in range(3)])
def soft(points):
    p = eased(points, 40); return p
RIM_ = soft(((.0005, -.098, 1.729), (.056, -.076, 1.692), (.104, -.030, 1.640), (.131, .018, 1.580), (.142, .052, 1.515), (.148, .074, 1.450), (.118, .084, 1.396)))
MIDS = soft(((.0004, -.094, 1.732), (.064, -.010, 1.742), (.120, .050, 1.696), (.146, .092, 1.622), (.153, .118, 1.545), (.160, .130, 1.455), (.126, .116, 1.394)))
SEAM = soft(((0, -.090, 1.734), (0, .014, 1.768), (0, .112, 1.754), (0, .176, 1.706), (0, .170, 1.634), (0, .184, 1.550), (0, .194, 1.484), (0, .168, 1.430), (0, .136, 1.390)))
def hood_pt(q, t, off=0, s=1):
    """q: from the top (0) down to the neck (1); t: from the rim (0) to the seam (1); s: her left or her right half."""
    r, m_, e = (np.array(through(k, q)) for k in (RIM_, MIDS, SEAM)); c2 = np.array([m_[0] * .78, e[1], e[2] * .7 + m_[2] * .3]); c1 = (8 * m_ - r - e - 3 * c2) / 3; p = r * (1 - t) ** 3 + 3 * c1 * t * (1 - t) ** 2 + 3 * c2 * t * t * (1 - t) + e * t ** 3
    p = p + np.array([0, .004, 0]) * math.sin(q * 15 + t * 4) * t * (1 - t) * 4 * (q > .3); p = U(tuple(p)); d = p - U((0, .03, 1.57)); p += d.normalized() * off; p.x *= s; return p
def hood_w(p): low = step(1.470, 1.395, p[2]); return best4({"J_Bip_C_Head": 1 - .75 * low, "J_Bip_C_Neck": low * .45, "J_Bip_C_UpperChest": low * .30})
hood_w.region = None
HQ, HT = (17, 9) if LOW else (30, 15); ts = np.linspace(0, 1, HT)
lined([[hood_pt(q, t, 0, 1) for t in ts] + [hood_pt(q, t, 0, -1) for t in ts[-2::-1]] for q in np.linspace(0, 1, HQ)], .007, "green", "teal", hood_w, lambda q, u: .64 + .10 * math.sin(q * 9 + abs(u - .5) * 12) - .30 * step(.05, .0, abs(u - .5)) - .22 * step(.8, 1, q), .06)
@whole
def rim_lace(s):
    n = 34 if LOW else 60; g = []
    for i, q in enumerate(np.linspace(.0, 1, n)): g.append([hood_pt(q, -.004, .0015, s), hood_pt(q, .060, .0030, s), hood_pt(q, .092 + (.034 if i % 2 else 0), .0030, s)])
    slab(g, .004, "white", hood_w)
for s in (1, -1): rim_lace(s)

# ---------------------------------------------------------------- dark brown hair parted in the middle, its two halves swept to the cheeks, two thick braids down her front
def line_(az): return deg(way_(abs(math.degrees(az)), [0, 14, 40, 62, 82, 100, 125, 180], [44, 38, 34, 20, 8, -6, -34, -48]))
M_ = 40 if LOW else 56; A = np.linspace(-math.pi, math.pi, M_, False)
loft([[skull(az, line_(az), -.016) for az in A]] + [[skull(az, line_(az) + (deg(85) - line_(az)) * t, .004) for az in A] for t in np.linspace(0, 1, 11)], "hair", HEADW, "HAIR")
FRW = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2")]
for s, i in ((-1, 0), (1, 2)):
    for pts, wide, lift_, dark in (
            (((3, 1.708), (30, 1.694), (54, 1.654), (70, 1.600), (80, 1.545), (92, 1.510)), .040, .018, .03),
            (((2, 1.708), (18, 1.690), (33, 1.650), (46, 1.602), (57, 1.560), (70, 1.536)), .032, .0140, 0),
            (((1, 1.706), (12, 1.682), (24, 1.652), (36, 1.622), (47, 1.594), (58, 1.578)), .024, .0095, .02)):
        sweep([(s * az, z) for az, z in pts], wide, FRW[i], lift_, end=.004, dark=dark, side=-s)
sweep([(-3, 1.700), (-13, 1.668), (-20, 1.630), (-20, 1.590), (-12, 1.552)], .0060, FRW[1], .007, end=.002, side=1)          # the one fine strand that falls between her eyes
for s, i in ((-1, 0), (1, 2)):                          # the ends that turn outwards beside her eyes
    for z, wide, far in ((1.578, .016, 0), (1.560, .012, -4)): lock([skull(s * deg(a_ + far), math.asin((z_ + z - 1.578 - MID.z) / .15), o_) for a_, z_, o_ in ((38, 1.640, .012), (50, 1.590, .018), (60, 1.560, .024), (68, 1.548, .036), (74, 1.556, .050))], wide, weight=FRW[i])
fall = lambda u: min(1, .04 + 2.6 * u) * (1 - max(0, (u - .45) / .55) ** 1.3)
for s, k in ((1, "L"), (-1, "R")):
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name])
    lock([skull(s * deg(60), deg(40), -.006), skull(s * deg(74), deg(18), .012), U((s * .126, -.008, 1.545)), U((s * .122, -.024, 1.490)), U((s * .114, -.052, 1.440)), U((s * .108, -.082, 1.395)), U((s * .116, -.094, 1.365))], .015, weight=w, shape=fall, n=16 if LOW else 24)
    for az, x, y in ((104, .124, .034), (128, .100, .072)): lock([skull(s * deg(az), deg(20), -.004), skull(s * deg(az), deg(-14), .006), U((s * x, y, 1.480)), U((s * (x - .004), y - .034, 1.438)), U((s * .104, y - .080, 1.405))], .044, "mid", .45, HEADW, shape=lambda u: 1 - .35 * u, n=9)          # behind the ear down into the braid, so that no neck shows under the hood
    name = f"Hair_braid{k}"; pts = LOCKS[name]; tied = along(name, pts, "J_Bip_C_Head"); zz = [-p.z for p in pts]
    def mid(z): return U((way_(-z, zz, [p.x for p in pts]), way_(-z, zz, [p.y for p in pts]), z))
    lock([skull(s * deg(92), deg(16), -.010), skull(s * deg(88), deg(-12), .004), mid(1.480) + U((0, -.010, 0)), mid(1.440), mid(1.405)], .040, weight=tied, shape=lambda u: 1 - .30 * u, n=10, thick=.60)
    z0, z1 = 1.440, pts[-1].z + .092
    lock([mid(z) for z in np.linspace(z0 + .01, z1, 12)], .017, "deep", .80, tied, U((0, .05, 1.2)), lambda u: 1 - .30 * u, 12 if LOW else 22)
    count = 4
    for i in range(count * 2):                           # the lobes lean into each other
        t = i / (count * 2 - 1); z = z0 - .012 - t * (z0 - z1 - .022); d = 1 if i % 2 else -1; wide = .030 - .009 * t; c = mid(z); half = .046 - .013 * t
        start, stop = c + U((d * wide * .92, .004, half)), c + U((-d * wide * .30, -.008, -half * .8)); first = len(V)
        tube([start.lerp(stop, u) + U((d * .008 * math.sin(u * math.pi), -.006 * math.sin(u * math.pi), 0)) for u in np.linspace(0, 1, 9)], lambda u: wide * .66 * math.sin(math.pi * min(1, .08 + u * .88)) ** .70 + .0015, "hair" if d > 0 else "mid", tied, "CLOTH", 8)
    WHOLE = True; tube([mid(z1 + .010), mid(z1), mid(z1 - .012)], lambda u: .0125, "green", tied, "CLOTH", 8); WHOLE = False
    for x, dz, wide in ((0, 0, .018), (.020, .022, .013), (-.019, .030, .013), (.008, .012, .010)):
        lock([mid(z1 - .004), mid(z1 - .030) + U((x * .8, -.004, 0)), mid(z1 - .062) + U((x * 1.5, -.007, dz * .4)), mid(z1 - .092) + U((x * 2.3, -.004, dz))], wide, "hair", .6, tied, U((0, .05, 1.0)), lambda u: math.sin(min(1, .25 + u * 1.2) * math.pi / 2) * (1 - max(0, (u - .35) / .65) ** 1.5))
for s in (1, -1):                                        # long green drops at her ears
    ear = U((s * .136, -.048, 1.512)); line([ear, ear + U((0, 0, -.022))], .0022, "gold", HEADW); ball(ear + U((0, 0, -.012)), (.006, .006, .006), "gold", HEADW, n=8, m=6) if not LOW else None; drop(ear + U((0, 0, -.050)), .0105, .030, "gem", HEADW)
