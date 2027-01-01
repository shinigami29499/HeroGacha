"""mor_paint.py: Mor's picture (palette.png, 2048 wide). The lower left corner holds the plain fields of all colours; the rest is painted: the skirt with its white flowers and the tails of its ribbon, the top, the hair (crown, side locks, the smooth mass behind, single strands with blue ends). Run by make_mor.py after mor_shape.py. Row 0 of every field is its lower edge in the picture. The way of painting comes from celestia_paint.py."""
WIDE_ = 2048; CELL = 64          # one plain field
FIELD = dict(skirt=(0, 1408, 2048, 640), top=(1536, 0, 512, 512), crown=(0, 512, 1024, 256), swoop=(256, 0, 256, 512), wall=(512, 0, 768, 512), strand=(1280, 0, 256, 512))          # left, lower edge, width, height
ROUNDS = dict(top=.03, crown=.03)          # these run once round her: how much of the beginning is painted again behind the end
def spot_in(field, a, b):
    """A place in the picture: a across the field (0 to 1), b up in it. For a field that runs round her also the length of one round."""
    x, y, w, h = FIELD[field]; more = 1 + ROUNDS.get(field, 0); p = ((x + 2 + (w - 4) * min(1, max(0, a / more))) / WIDE_, (y + 2 + (h - 4) * min(1, max(0, b))) / WIDE_)
    return p + ((w - 4) / more / WIDE_,) if field in ROUNDS else p
def placed(ids):
    """The places of the corners of one face, or nothing when the face has a plain colour."""
    at = [SPOT.get(i) for i in ids]
    if None in at: return None
    if len(at[0]) < 3: return at
    far = max(p[0] for p in at); return [(p[0] + p[2] if far - p[0] > p[2] / 2 else p[0], p[1]) for p in at]
def across(field):
    x, y, w, h = FIELD[field]; return np.clip((np.arange(w) - 1.5) / (w - 4), 0, 1)[None].repeat(h, 0) * (1 + ROUNDS.get(field, 0)), np.clip((np.arange(h) - 1.5) / (h - 4), 0, 1)[:, None].repeat(w, 1)
def larger(g, a, b):
    """A coarse grid of numbers (rows along b, columns along a), read at the points a, b."""
    g = np.asarray(g, float); y, x = np.clip(b, 0, 1) * (g.shape[0] - 1), np.clip(a, 0, 1) * (g.shape[1] - 1); i, j = np.minimum(y.astype(int), g.shape[0] - 2), np.minimum(x.astype(int), g.shape[1] - 2); fy, fx = y - i, x - j
    return (g[i, j] * (1 - fx) + g[i, j + 1] * fx) * (1 - fy) + (g[i + 1, j] * (1 - fx) + g[i + 1, j + 1] * fx) * fy
def st(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def bell(x, mid, wide): return np.exp(-((x - mid) / wide) ** 2)
def inks(name, tone, tip=0):
    """The colour of a tone (0 shade, 1 light). tip: how far it has run into the second colour (TIPS)."""
    t = np.clip(.8 * np.clip(tone, 0, 1) + .12, 0, 1) * 1.08 - .04; ramp = lambda c: np.stack([np.interp(t, [0, .46, .60, 1], [c[1][k], c[0][k], c[0][k], c[2][k]]) for k in range(3)], -1); a = ramp([rgb(q) for q in SHADED[name]])
    return a * (1 - tip[..., None]) + ramp([rgb(q) for q in TIPS[name]]) * tip[..., None] if np.ndim(tip) else a
def mixed(a, b, m): return a * (1 - m[..., None]) + b * m[..., None]
def drawn_over(a, mask, colour): return a * (1 - mask[..., None]) + rgb(colour) * mask[..., None]
def strokes(folds, x, y, soft=.42):
    """Folds and lines as strokes of changing width; they do not add up. folds: (way of (x, y, half width), how much)."""
    dark = np.zeros(x.shape)
    for way, much in folds:
        for (ax, ay, aw), (bx, by, bw) in zip(way, way[1:]):
            w = max(aw, bw) * 1.3; on = (x > min(ax, bx) - w) & (x < max(ax, bx) + w) & (y > min(ay, by) - w) & (y < max(ay, by) + w)
            if not on.any(): continue
            px, py = x[on], y[on]; dx, dy = bx - ax, by - ay; t = np.clip(((px - ax) * dx + (py - ay) * dy) / (dx * dx + dy * dy + 1e-12), 0, 1); dark[on] = np.maximum(dark[on], much * st(1.12, 1.12 - soft, np.hypot(ax + dx * t - px, ay + dy * t - py) / (aw + (bw - aw) * t + 1e-9)))
    return dark
def flow2(way, n): return [(float(p[0]), float(p[1])) for p in flow([(x, y, 0) for x, y in way], n)]
def tapered(points, wide, n=11):
    """A drawn line that is pointed at both ends."""
    return [(x, y, max(wide * .2, wide * min(1, 4 * i / (n - 1), 4 * (1 - i / (n - 1))))) for i, (x, y) in enumerate(flow2(points, n))]
def rounder(folds, n=12): return [([(x, y, float(np.interp(t, np.linspace(0, 1, len(way)), [q[2] for q in way]))) for t, (x, y) in zip(np.linspace(0, 1, n), flow2([q[:2] for q in way], n))], much) for way, much in folds]
def curl(cx, cy, r, turn_=0, way=1, rounds=1.15, n=16): return [(cx + way * r * (1 - .80 * t) * math.cos(turn_ + math.tau * rounds * t), cy + r * (1 - .80 * t) * math.sin(turn_ + math.tau * rounds * t)) for t in np.linspace(0, 1, n)]

# ---------------------------------------------------------------- ornament of thin gold thread
def blossom(cx, cy, r, turn_=0, n=5):
    """A small open flower: petals round a little curl."""
    at = lambda a, k: (cx + r * k * math.cos(a), cy + r * k * math.sin(a)); w = math.pi / n
    return [[at(a + w * p, k) for p, k in ((-.15, .25), (-.85, .66), (-.62, .97), (0, 1.06), (.62, .97), (.85, .66), (.15, .25))] for a in (turn_ + math.tau * i / n for i in range(n))] + [curl(cx, cy, .26 * r, 0, 1, 1.0, 9)]
def leafy(x0, y0, x1, y1, w=.30):
    """A pointed leaf from its foot to its tip, with a rib."""
    dx, dy = x1 - x0, y1 - y0; at = lambda t, h: (x0 + dx * t - dy * h, y0 + dy * t + dx * h); return [[at(0, 0), at(.25, w * .75), at(.55, w * .80), at(.85, w * .30), at(1, 0)], [at(0, 0), at(.25, -w * .75), at(.55, -w * .80), at(.85, -w * .30), at(1, 0)], [at(.05, 0), at(.4, 0), at(.72, 0)]]
def sprig(cx, cy, k, m=1):
    """A small bush along the hem: a flower, a bud above it and leaves to both sides, pointed above. cx, cy its foot, k its size."""
    p = lambda x, y: (cx + m * x * k, cy + y * k); leaf_ = lambda a, b, w=.30: leafy(*p(*a), *p(*b), w)
    return blossom(*p(0, 1.15), .88 * k, .5) + leaf_((-.75, .65), (-2.35, .95)) + leaf_((.75, .65), (2.35, .75)) + leaf_((-.55, 1.85), (-1.15, 2.75)) + leaf_((.35, 2.0), (.45, 3.05)) + [curl(*p(-2.75, .35), .32 * k, 2.2, -m), curl(*p(2.75, .30), .32 * k, 1.0, m), [p(-2.6, .12), p(-1, .22), p(1, .22), p(2.6, .12)]]
def threads(ways, wide, x, y, much=1): return strokes([(tapered(w, wide, max(8, len(w))), much) for w in ways], x, y, soft=.75)
THREAD = "b88c46"
def border(d, along=None, wide=.0095):
    """A gold band of one width along an edge; d: metres from the edge. Returns colour, mask and the thin dark line beside it."""
    q = d / wide; tone = .50 + .46 * bell(q, .42, .17) - .30 * st(.72, .95, q) - .24 * st(.20, .0, q); return inks("gold", tone), st(wide + .0006, wide - .0004, d), bell(d, wide + .0006, .0009) * .55

# ---------------------------------------------------------------- the top: black cloth with fine gathers, a lighter band at the waist
def on_top(a, z): return spot_in("top", (turned_(a) + math.pi) / math.tau, float(np.interp(z, (TOPZ0, TOPZ1), (0, 1))))
turned_ = lambda a: (a + math.pi) % math.tau - math.pi
def paint_top():
    a, b = across("top"); z = TOPZ0 + (TOPZ1 - TOPZ0) * b; gather = .5 + .5 * np.cos(math.tau * (26 * a + .35 * np.sin(math.tau * 3 * a))); belt = st(BELT[0] - .002, BELT[0] + .002, z) * st(BELT[1] + .002, BELT[1] - .002, z)
    up = .50 + .16 * gather * st(BELT[1], BELT[1] + .012, z) + .05 * st(1.10, 1.165, z) - .16 * st(1.04, 1.026, z) + .22 * belt + .20 * bell(z, BELT[1] - .0015, .0022) - .22 * bell(z, BELT[0] + .001, .002)
    return inks("black", up)
# ---------------------------------------------------------------- the skirt: black, with wide soft folds, a white blossom round the hem with thin stems and leaves between them, and the two tails of the waist ribbon lying on its front
def on_skirt(u, v): return spot_in("skirt", u / OVERLAP, 1 - v)
def blossom_(x, y, cx, cy, R, rot):
    """A white five-petalled blossom with a yellow middle. Returns (petal mask, tone of the petals, middle mask, stamen dots)."""
    dx, dy = x - cx, y - cy; r = np.hypot(dx, dy) / R; th = np.arctan2(dy, dx) - rot; edge = .86 + .13 * np.cos(5 * th); body = st(edge + .05, edge - .05, r); notch = .5 * st(.60, 1.0, -np.cos(5 * th)) * st(.12, .38, r) * st(1.0, .70, r)
    tone = .76 + .20 * (1 - r) - .34 * notch - .22 * st(.80, 1.0, r / np.maximum(edge, .5)) + .08 * np.cos(th * 2.5 + .7); middle = st(.20, .15, r); dots = bell(r, .29, .035) * (np.cos(10 * th) > .55) * st(.42, .30, r)
    return body, tone, middle, dots
def paint_skirt():
    a, b = across("skirt"); u, v = a * OVERLAP, 1 - b; w, h = FIELD["skirt"][2:]; X, Y = a * (w - 4), b * (h - 4); phi = math.pi + math.tau * u; hemz = .545 - .018 * np.cos(2 * phi) + .010 * np.cos(12 * phi + .6); z = CTOP + (hemz - CTOP) * v
    crest = .5 + .5 * np.cos(12 * phi + .6 + .5 * np.sin(5 * phi)); wide = .5 + .5 * np.cos(4 * phi + 1.0)
    up = .50 + .20 * crest * st(.02, .30, v) + .05 * wide - .18 * st(.10, 0.0, v) - .10 * st(.55, 1, v) * (1 - crest) + .10 * bell(v, .995, .006) - .06 * st(.985, 1.0, v)
    out = inks("black", up); ways = []; leaves = []; rs = np.random.RandomState(7); R = .047 / .00077
    spots = []
    for k in range(9):          # big blossoms round the hem, not over the seam at her back
        c = (k + .5) / 9; spots.append((.03 + .94 * c + .012 * math.sin(k * 2.3), .19 + .045 * math.sin(k * 1.7 + .4), R * (.88 + .24 * ((k * 5) % 3) / 2), .6 * k))
    for k in range(9):          # small buds between them
        c = k / 9 + .0; spots.append((.03 + .94 * (c + .052), .26 + .05 * ((k * 7) % 3) / 2, R * .42, .3 * k))
    for cx, cy, r_, rot in spots:
        cxp, cyp = cx * (w - 4), cy * (h - 4)
        if r_ > R * .7:          # a stem with two leaves to either side
            for m in (-1, 1): ways += [[(cxp + m * r_ * .9, cyp - r_ * .1), (cxp + m * r_ * 1.5, cyp - r_ * .55), (cxp + m * r_ * 2.2, cyp - r_ * .35), (cxp + m * r_ * 2.9, cyp + r_ * .15)]]; leaves += leafy(cxp + m * r_ * 1.5, cyp - r_ * .55, cxp + m * r_ * 1.9, cyp - r_ * 1.35, .32) + leafy(cxp + m * r_ * 2.3, cyp - r_ * .32, cxp + m * r_ * 2.55, cyp + r_ * .45, .30)
        else: ways += [[(cxp, cyp - r_ * .6), (cxp + r_ * .7, cyp - r_ * 1.4), (cxp + r_ * 1.4, cyp - r_ * 1.6)]]
    out = drawn_over(out, .92 * threads(ways, 1.6, X, Y), "8e8358"); out = drawn_over(out, .88 * threads(leaves, 1.3, X, Y), "8e8358")
    for cx, cy, r_, rot in spots:
        m_, tn, mid, dots = blossom_(X, Y, cx * (w - 4), cy * (h - 4), r_, rot); out = mixed(out, inks("petal", np.clip(tn, 0, 1)), np.clip(m_, 0, 1)); out = mixed(out, inks("heart", .62 + 0 * X), mid * np.clip(m_, 0, 1)); out = drawn_over(out, .8 * dots, "a9853a")
    # the tails of the ribbon on the front of the skirt
    s_ = np.sin(phi); c_ = np.cos(phi); xm = s_ * (.085 + .45 * (CTOP - z)); t = np.clip((1.030 - z) / .20, 0, 1.2)
    for k in (-1, 1):
        cen = k * (.012 + .045 * t); hw = .0155 + .0035 * t; d = hw - np.abs(xm - cen); mask = st(0, .0015, d) * (c_ > 0) * st(1.04, 1.02, z) * st(.83 + k * .012 - .004, .83 + k * .012 + .004, z)
        edge = bell(d, .0018, .0012) * (c_ > 0); out = mixed(out, inks("black", .72 - .20 * np.abs(xm - cen) / hw * 0 + 0 * X), .92 * mask); out = drawn_over(out, .55 * edge * st(1.04, 1.02, z) * st(.83 + k * .012 - .004, .83 + k * .012 + .004, z), "15141b")
    return out
# ---------------------------------------------------------------- hair: pale gold, few thin drawn lines, light in broken patches and warm shade towards the ends
def fine_hair(x): return .030 * np.sin(x / .0013) + .050 * np.sin(x / .0031 + 1) + .060 * np.sin(x / .0072 + 2) + .070 * np.sin(x / .0125 + .5)          # x in metres across the strands
def on_crown_(az, el): lo = low_edge(az); return spot_in("crown", (az + 180) / 360, (el - lo) / (90 - lo))
def low_edge(az): return float(np.interp(abs(az), (0, 24, 40, 56, 74, 88, 100, 125, 180), (30, 28, 20, 8, -6, -16, -26, -36, -40)))          # the hair line: high over the forehead, down before the ear and behind it to the nape
def paint_crown():
    a, b = across("crown"); az = a * 360 - 180; az = (az + 180) % 360 - 180; lo = np.interp(np.abs(az), (0, 24, 40, 56, 74, 88, 100, 125, 180), (30, 28, 20, 8, -6, -16, -26, -36, -40)); el = lo + (90 - lo) * b; A_ = np.abs(az); X = az * np.cos(np.radians(np.clip(el, 0, 89))) * .00172
    lines = 0 * a                                        # thin lines fan from the parting over the top and run down behind her
    for c0, c1, w, much in ((164, 168, 1.1, .7), (150, 140, .9, .45), (132, 118, 1.1, .6), (100, 92, 1.0, .5), (74, 66, .9, .4)): c = c1 + (c0 - c1) * st(5, 80, el); lines = np.maximum(lines, much * st(w, w * .35, np.abs(A_ - c) * np.maximum(.25, np.cos(np.radians(np.clip(el, 0, 88))))) * st(84, 74, el))
    saw = lambda t: np.abs((t / math.pi) % 2 - 1); shine = bell(el, 21 + 4 * np.sin(np.radians(az) * 5), 6 + 5 * saw(np.radians(az) * 21)) * st(-.55, -.1, np.sin(np.radians(az) * 7 + 1.3)) + .7 * bell(el, 52, 7) * st(.1, .5, np.sin(np.radians(az) * 5 + .4)); part = st(.0030, .0012, np.abs(np.sin(np.radians(az)) * np.cos(np.radians(el)) * .0985)) * (A_ < 90) * st(40, 46, el) + .35 * bell(np.abs(np.sin(np.radians(az)) * np.cos(np.radians(el)) * .0985), 0, .008) * (A_ < 90) * st(44, 60, el)
    return mixed(inks("hair", .60 + .42 * shine + fine_hair(X) - .22 * st(4, -22, el) - .78 * lines - .60 * np.clip(part, 0, 1)), inks("deep", .30 - .18 * st(1, 9, A_)), st(17, 14, A_) * st(50, 44, el))          # under the arch of the parting lies the warm shade of the sheet
def on_swoop(t, u): return spot_in("swoop", t, 1 - u)
def paint_swoop():
    """a from the lower to the upper edge of the large side lock, b from its end (0) to the parting (1)."""
    a, b = across("swoop"); u = 1 - b; lines = [(tapered([(t0, u0), (t0 + k, (u0 + u1) / 2), (t1, u1)], w), m) for t0, t1, u0, u1, k, w, m in ((.10, .16, .06, .97, .01, .012, .62), (.30, .30, .02, .72, .05, .010, .5), (.44, .52, .30, 1.0, .0, .014, .72), (.66, .60, .05, .62, .06, .010, .5), (.72, .80, .40, 1.0, .02, .012, .6), (.88, .92, .12, .8, .0, .010, .5), (.20, .24, .55, 1.0, .02, .010, .5))]
    shine = bell(u, .36 + .04 * np.sin(9 * a), .050 + .035 * np.abs(((a * 9) % 2) - 1)) * st(-.2, .3, np.sin(8 * a + .7)); return inks("hair", .68 + .36 * shine + fine_hair(a * .05) - .80 * strokes(lines, a, u, soft=.7) - .36 * st(.10, .0, a) * st(.05, .2, u) - .30 * st(.12, .0, u) * st(.0, .5, a) - .10 * st(.7, 1, u), tip=.55 * st(.70, 1.0, u))
ZW0 = .80
def on_wall(u, z): return spot_in("wall", (u + 1) / 2, (z - ZW0) / (1.43 - ZW0))
def paint_wall():
    a, b = across("wall"); u, z = 2 * a - 1, ZW0 + (1.43 - ZW0) * b; lines = []
    for k in range(17): u0 = -.96 + .12 * k + .02 * math.sin(k * 3.1); z1 = .86 + .07 * ((k * 5) % 4) / 3; d = .035 * (1 if k % 2 else -1); lines.append((tapered([(u0, 1.40), (u0 + d, (1.40 + z1) / 2), (u0 - d * .3, z1)], .010 + .003 * (k % 3)), .55 + .25 * (k % 2)))
    shine = bell(z, 1.30 + .010 * np.sin(13 * u), .014 + .012 * np.abs(((u * 17) % 2) - 1)) * st(-.3, .2, np.sin(12 * u)) + .7 * bell(z, 1.02 + .02 * np.sin(9 * u), .020 + .012 * np.abs(((u * 11) % 2) - 1)) * st(-.3, .3, np.sin(7 * u + 1))
    return inks("hair", .58 + .38 * shine + fine_hair(u * .2) - .75 * strokes(rounder(lines), u, z, soft=.7) - .22 * st(1.36, 1.40, z) - .12 * st(.95, .80, z), tip=.85 * st(1.05, .84, z))
def on_strand(c, u, dark_=0): return spot_in("strand", (.02 + .46 * (.5 + .5 * c)) + .5 * dark_, 1 - u)
def paint_strand():
    """One lock with fine lines along it, darker at both edges. Left half the light hair, right half the hair behind it."""
    a, b = across("strand"); u = 1 - b; right = a >= .5; c = np.clip(((a - .5 * right) - .02) / .46, 0, 1); lines = [(tapered([(c0, u0), (c0 + d, (u0 + u1) / 2), (c1, u1)], w), m) for c0, c1, u0, u1, d, w, m in ((.30, .40, .02, .90, .05, .030, .60), (.52, .55, .22, .99, -.03, .026, .48), (.72, .66, .0, .86, .05, .032, .58))]
    shine = bell(u, .50 + .05 * np.sin(5 * c), .060 + .045 * np.abs(((c * 7) % 2) - 1)) * st(-.3, .3, np.sin(9 * c + .4)); up = .62 + .36 * shine + fine_hair(c * .030) - .62 * strokes(lines, c, u, soft=.75) - .80 * np.maximum(st(.16, .03, c), .55 * st(.90, 1, c)) - .12 * u; tip_ = .88 * st(.58, .95, u)
    return np.where(right[..., None], inks("mid", up - .10, tip=tip_), inks("hair", up, tip=tip_))



def drawing():
    """The whole picture without the plain fields, row 0 at the bottom."""
    out = np.ones((WIDE_, WIDE_, 3)) * .8; made = dict(skirt=paint_skirt, top=paint_top, crown=paint_crown, swoop=paint_swoop, wall=paint_wall, strand=paint_strand)
    for n, f in made.items(): x, y, w, h = FIELD[n]; out[y:y + h, x:x + w] = f()
    return np.clip(out, 0, 1)
