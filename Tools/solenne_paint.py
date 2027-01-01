"""solenne_paint.py: Solenne's picture (palette.png, 2048 wide). The lower left corner holds the plain fields of all colours; the rest is painted: skirt, top, sleeves, belt, crown, fringe with side locks, and the long hair. So folds, engraving and strands of hair stay sharp however few corners the mesh has, and no thin tubes are needed, which the outline of the game would turn into black bars.
Run by make_solenne.py after solenne_shape.py. Row 0 of every field is its lower edge in the picture."""
WIDE_ = 2048; CELL = 64          # one plain field
FIELD = dict(skirt=(0, 1024, 2048, 1024), sleeve=(1024, 768, 1024, 256), topR=(1024, 512, 512, 256), topL=(1536, 512, 512, 256), wall=(1024, 0, 1024, 512), crown=(0, 768, 1024, 256), belt=(0, 512, 1024, 256), braid=(256, 0, 256, 512), **{f"piece{i}": (512 + i % 4 * 128, i // 4 * 256, 128, 256) for i in range(8)})          # left, lower edge, width, height
ROUNDS = dict(sleeve=.03, crown=.03, belt=.03)          # these run once round her: how much of the beginning is painted again behind the end
def spot_in(field, a, b):
    """A place in the picture: a across the field (0 to 1), b up in it. For a field that runs round her also the length of one round."""
    x, y, w, h = FIELD[field]; more = 1 + ROUNDS.get(field, 0); p = ((x + 2 + (w - 4) * a / more) / WIDE_, (y + 2 + (h - 4) * min(1, max(0, b))) / WIDE_)
    return p + ((w - 4) / more / WIDE_,) if field in ROUNDS else p
def placed(ids):
    """The places of the corners of one face, or nothing when the face has a plain colour."""
    at = [SPOT.get(i) for i in ids]
    if None in at: return None
    if len(at[0]) < 3: return at
    far = max(p[0] for p in at); return [(p[0] + p[2] if far - p[0] > p[2] / 2 else p[0], p[1]) for p in at]
def across(field):
    """a and b of every point of a field."""
    x, y, w, h = FIELD[field]; return np.clip((np.arange(w) - 1.5) / (w - 4), 0, 1)[None].repeat(h, 0) * (1 + ROUNDS.get(field, 0)), np.clip((np.arange(h) - 1.5) / (h - 4), 0, 1)[:, None].repeat(w, 1)
def larger(g, a, b):
    """A coarse grid of numbers (rows along b, columns along a), read at the points a, b."""
    g = np.asarray(g, float); y, x = np.clip(b, 0, 1) * (g.shape[0] - 1), np.clip(a, 0, 1) * (g.shape[1] - 1); i, j = np.minimum(y.astype(int), g.shape[0] - 2), np.minimum(x.astype(int), g.shape[1] - 2); fy, fx = y - i, x - j
    return (g[i, j] * (1 - fx) + g[i, j + 1] * fx) * (1 - fy) + (g[i + 1, j] * (1 - fx) + g[i + 1, j + 1] * fx) * fy
def st(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def bell(x, mid, wide): return np.exp(-((x - mid) / wide) ** 2)
def inks(name, tone, warm=0, tip=0):
    """The colour of a tone (0 shade, 1 light). tip: how far it has run into the second colour (TIPS); warm: skin that shines through."""
    t = np.clip(.8 * np.clip(tone, 0, 1) + .12, 0, 1) * 1.08 - .04; ramp = lambda c: np.stack([np.interp(t, [0, .46, .60, 1], [c[1][k], c[0][k], c[0][k], c[2][k]]) for k in range(3)], -1); a = ramp([rgb(q) for q in SHADED[name]])
    if np.ndim(tip): a = a * (1 - tip[..., None]) + ramp([rgb(q) for q in TIPS[name]]) * tip[..., None]
    return a * (1 - warm[..., None]) + a * rgb("ffdccf") * warm[..., None] if np.ndim(warm) else a
def drawn_over(a, mask, colour): return a * (1 - mask[..., None]) + rgb(colour) * mask[..., None]
def strokes(folds, x, y, facing=1, soft=.42, dark=None, light=None):
    """Paints folds and lines as strokes of changing width: dark ones do not add up, light ones lie on top."""
    dark = np.zeros(x.shape) if dark is None else dark; light = np.zeros(x.shape) if light is None else light
    for way, much in folds:
        far = np.r_[0, np.cumsum([math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(way, way[1:])])]; far = far / far[-1]; grows = .30 if way[0][2] > 11 else 0          # a broad shade comes up softly, a thin fold begins at once
        for ((ax, ay, aw), (bx, by, bw)), f0, f1 in zip(zip(way, way[1:]), far, far[1:]):
            w = max(aw, bw) * 1.3; on = (x > min(ax, bx) - w) & (x < max(ax, bx) + w) & (y > min(ay, by) - w) & (y < max(ay, by) + w)
            if not on.any(): continue
            px, py = x[on], y[on]; dx, dy = bx - ax, by - ay; t = np.clip(((px - ax) * dx + (py - ay) * dy) / (dx * dx + dy * dy + 1e-12), 0, 1); away = np.hypot(ax + dx * t - px, ay + dy * t - py); k = st(1.12, 1.12 - soft, away / (aw + (bw - aw) * t + 1e-9)) * (facing[on] if np.ndim(facing) else 1) * (st(0, grows, f0 + (f1 - f0) * t) if grows else 1)
            if much > 0: dark[on] = np.maximum(dark[on], much * k)
            else: light[on] = np.minimum(light[on], much * k)
    return dark, light
def tapered(points, wide, n=9):
    """A drawn line that is pointed at both ends."""
    q = flow([(x, 0, y) for x, y in points], n); return [(float(p[0]), float(p[2]), max(wide * .15, wide * min(1, 4 * i / (n - 1), 4 * (1 - i / (n - 1))))) for i, p in enumerate(q)]
def rounder(folds, n=12): return [([(float(p[0]), float(p[2]), float(np.interp(t, np.linspace(0, 1, len(way)), [q[2] for q in way]))) for t, p in zip(np.linspace(0, 1, n), flow([(q[0], 0, q[1]) for q in way], n))], much) for way, much in folds]

# ---------------------------------------------------------------- cloth
def on_skirt(u, v): return spot_in("skirt", u, 1 - v)
def on_top(s, u, z): return spot_in("topL" if s > 0 else "topR", u, float(np.interp(z, TOPZ, np.linspace(0, 1, len(TOPZ)))))
CURL = [((px - 365) * .000625, 1.008 - py * .000625) for px, py in ((-90, 1282), (-40, 1291), (0, 1300), (60, 1311), (100, 1324), (112, 1336))]          # the edge of the corner that is turned over at the hem in front
ROLL = (.12, .198, .316, .378, .457), (-.262, -.228, -.189, -.138, -.066)          # height and place aside of the line along which the front edge is turned over
def paint_skirt():
    a, b = across("skirt"); u, v = a, 1 - b; us, vs = np.linspace(0, 1, 161), np.linspace(1, 0, 97); g = np.array([[skirt(p, z_(p, q)) for p in us] for q in vs]); x, y, z = (larger(g[..., k], a, b) for k in range(3))
    zz = np.linspace(.10, .99, 400); wide, fore, behind = (np.interp(z, zz, [q(t) for t in zz]) for q in (_wide, _fore, _behind)); turn = np.arctan2(x / wide, ((fore + behind) / 2 - y) / ((behind - fore) / 2)); lead, side = np.cos(turn), np.abs(np.sin(turn)); down = (1.008 - z) / .000625
    dark, light = strokes(rounder(FRONTFOLDS), 365 + x / .000625, down, st(.06, .26, lead)); strokes(rounder(BACKFOLDS), -x / .000625, down, st(.06, .26, -lead), dark=dark, light=light); strokes(rounder(SIDEFOLDS), y / .000625, down, st(.80, .94, side), dark=dark, light=light)
    crease = np.zeros(x.shape)
    for p, d in PLEATS: q = d * (u - p); crease = np.maximum(crease, np.where(q >= 0, np.exp(-q / (.004 + .020 * v)), 0))
    up = (.90 - .46 * crease * st(.16, .55, v) - 1.25 * dark - light)
    up -= .30 * st(.060, .008, v) + .50 * (.5 + .5 * np.cos(math.tau * (23 * u + .35 * np.sin(math.tau * 5 * u)) + 1)) ** 5 * st(.045, .015, v)          # gathered under the belt
    up -= .16 * st(.86, 1.0, np.abs(x) / wide)          # the sides turn away from the light
    up -= .26 * st(.915, .990, u) * st(.06, .22, v) * st(.80, .55, v)          # the front edge over her bent left thigh turns away too: all in the light it stood out like a barrel
    q = np.interp(z, *ROLL); on = (u > .9) & (z < .47); up += on * (.20 * st(q - .001, q + .003, x) - .50 * st(q - .026, q - .003, x) * (x < q))
    up -= .60 * (u > .75) * (z < .24) * st(.0008, -.0008, z - np.interp(x, [c[0] for c in CURL], [c[1] for c in CURL])) * (x < CURL[-1][0] + .001)          # under the turned corner one looks at the inner side
    warm = .22 * bell(365 + x / .000625, 265, 75) * bell(down, 640, 190) * (lead > 0) + .16 * bell(x, -.115, .035) * bell(down, 640, 200) * (lead < 0)          # the legs shine a little through the thin cloth
    near = np.linspace(.70, 1, 301); u_at = lambda x_, z_1: float(near[int(np.argmin([abs(skirt(t, z_1)[0] - x_) for t in near]))]); sheet_ = lambda way: [(u_at(x_, z_1) * 2048, (CTOP - z_1) / (CTOP - hem(u_at(x_, z_1))) * 1024) for x_, z_1 in way]
    lines = [(tapered([((p - .001 * d) * 2048, 1024 * t) for t in np.linspace({.108: .55, .574: .55}.get(p, .62), 1.0, 5)], 2.6), .9) for p, d in PLEATS] + [(tapered(sheet_([(float(np.interp(t, *ROLL)), t) for t in np.linspace(.455, .150, 8)]), 4.0, 14), .95), (tapered(sheet_(CURL + [((q_ - 365) * .000625, 1.008 - w * .000625) for q_, w in ((113, 1347), (98, 1361), (92, 1374), (97, 1386))]), 5.0, 24), 1.0)]
    return drawn_over(inks("white", up, warm), strokes(lines, u * 2048, v * 1024, soft=.7)[0], "756c82")
def paint_top(s):
    """One piece of the top, column 0 at the neck opening."""
    global T
    a, b = across("topL"); us, hs = np.linspace(0, 1, 49), np.linspace(0, 1, 65); at = lambda t: float(np.interp(t, np.linspace(0, 1, len(TOPZ)), TOPZ)); kept_, T = T, lambda x, y, z: Vector((x, y, z)); g = np.array([[tuple(bodice(s, u, at(t))) for u in us] for t in hs]); T = kept_
    x, z = larger(g[..., 0], a, b), larger(g[..., 2], a, b); dark, light = strokes(rounder([([(p[0], p[1], p[2] * 1.3) for p in way], m * 1.1) for way, m in GATHERS[s]]), 618 + x / .0001875, (1.1655 - z) / .0001875, soft=.55); under = 1.090 + .010 * ((np.abs(x) - .058) / .045) ** 2
    edge = np.maximum(st(.022, .012, a), st(.978, .988, a)); return drawn_over(inks("white", .92 - .22 * st(under + .003, under - .003, z) - .22 * st(.84, 1, a) - .12 * bell(z, 1.034, .008) - 1.15 * dark - light), .85 * edge, "7a6f7c")
SLEEVEFOLDS = [([(x0, 30, 3), (x1, 260, w), (x2, 590, 2.2 * w)], m) for x0, x1, x2, w, m in ((905, 890, 868, 9, .50), (830, 800, 770, 10, .52), (968, 962, 950, 7, .40), (120, 135, 150, 9, .46), (230, 250, 262, 10, .50), (330, 352, 372, 11, .50), (440, 470, 500, 12, .50), (590, 585, 578, 11, .46), (700, 690, 672, 10, .46))]          # round the arm in thousandths, from the band (0) to the edge (600)
def paint_sleeve():
    """The cloth of a sleeve, column 0 at the outside of the arm, row 0 at its lower edge. Where the arm lies behind it, it has the colour of skin through thin cloth, because the shader of the game cannot draw cloth that is seen through."""
    a, b = across("sleeve"); u, v = a, 1 - b; ax = np.array([math.cos(LOWERED), 0, -math.sin(LOWERED)]); us, vs = np.linspace(0, 1.03, 150), np.linspace(1, 0, 41); g = np.array([[hung(p % 1, q) for p in us] for q in vs]) - np.array(SHOULDER); l = g @ ax; near = np.linalg.norm(g - l[..., None] * ax, axis=-1); arm_ = larger(st(.105, .045, near) * st(.40, .33, l), a / 1.03, b)
    du, dv = np.gradient(g, axis=1), np.gradient(g, axis=0); nn = np.cross(du, dv); nn /= np.linalg.norm(nn, axis=-1, keepdims=True) + 1e-9; o = g - l[..., None] * ax; aside = np.linalg.norm(o - np.sum(o * nn, -1, keepdims=True) * nn, axis=-1); over = st(.42, .36, l)          # how far beside the arm a point lies for somebody who looks straight at the cloth there
    aside, over = larger(aside, a / 1.03, b), larger(over, a / 1.03, b); arm_ = st(.040, .027, aside) * over; rim = bell(aside, .0345, .0035) * over
    c = .5 + .5 * np.cos(math.tau * (FALLS * u + .1)); fine = .5 + .5 * np.cos(math.tau * (31 * u + .5 * np.sin(math.tau * 4 * u))); long_ = .5 + .5 * np.cos(math.tau * (14 * u + .3 * np.sin(math.tau * 3 * u) + .2))
    dark = np.maximum(.16 * st(.90 - .35 * v, .97 - .30 * v, c) * st(.10, .45, v), .40 * st(.72, .9, fine) * st(.16, .03, v)); drawn = strokes(rounder(SLEEVEFOLDS), (u % 1) * 1000, v * 600, soft=.6)[0]; dark = np.maximum(np.maximum(dark, drawn), .22 * rim)          # a few long folds, drawn; the edges of the arm only just to be seen
    return inks("veil", .94 - 1.1 * dark - .24 * st(.05, .0, v), tip=.95 * arm_)

# ---------------------------------------------------------------- the belt
def on_belt_(a, t): return spot_in("belt", (turned_(a) + math.pi) / math.tau, t)
turned_ = lambda a: (a + math.pi) % math.tau - math.pi
def paint_belt():
    a, b = across("belt"); q = turned_(a * math.tau - math.pi); X, Y = q * .095, b * .078; clear = lambda x, mid, half, soft=.05: st(half + soft, half - soft * .3, np.abs(x - mid))
    tone = .40 + .26 * bell(q, 0, .34) + .16 * clear(q, .02, .13) + .14 * bell(np.abs(q), .62, .14) + .36 * clear(np.abs(q), 1.28, .13) - .18 * bell(np.abs(q), .95, .12) + .24 * clear(np.abs(q), 2.6, .25) + .06 * np.sin(17 * q) - .10 * (2 * b - 1)
    curl_ = lambda cx, cy, r, turns, way=1, n=26: [(cx + way * .00114 * r * (1 - .78 * t) * math.cos(math.tau * turns * t), cy + .00108 * r * (1 - .78 * t) * math.sin(math.tau * turns * t)) for t in np.linspace(0, 1, n)]; cut, lit = [], []; m = lambda way: [(x * .095, y * .078) for x, y in way]
    ring = lambda k: m([(.43 * k, .5), (0, .5 + .43 * k), (-.43 * k, .5), (0, .5 - .43 * k), (.43 * k, .5)]); both = lambda way, w, light=.72: (cut.append((way, w)), lit.append(([(x + w * .5, y - w * 1.15) for x, y in way], w * light)))
    for k, w in ((1.06, .0011), (.90, .0007), (.66, .0009)): both(ring(k), w)
    for s in (1, -1):
        for p in (1, -1):
            for way in ([(.02, .5 + p * .06), (.10, .5 + p * .10), (.17, .5 + p * .03)], [(0, .5 + p * .16), (s * .045, .5 + p * .20), (0, .5 + p * .30)], [(s * .06, .5 + p * .14), (s * .13, .5 + p * .15), (s * .15, .5 + p * .22)], [(s * .45, .5 + p * .02), (s * .54, .5 + p * .24), (s * .72, .5 + p * .35), (s * .96, .5 + p * .20)], [(s * .50, .5 + p * .05), (s * .58, .5 + p * .19), (s * .72, .5 + p * .27), (s * .88, .5 + p * .16)], [(s * 1.00, .5 + p * .30), (s * 1.14, .5 + p * .36), (s * 1.30, .5 + p * .32), (s * 1.52, .5 + p * .36)], [(s * 1.62, .5 + p * .10), (s * 1.75, .5 + p * .30), (s * 1.95, .5 + p * .34), (s * 2.15, .5 + p * .18)], [(s * 2.3, .5 + p * .08), (s * 2.5, .5 + p * .30), (s * 2.8, .5 + p * .30), (s * 3.0, .5 + p * .10)]):
                e = [(float(q_[0]), float(q_[2])) for q_ in flow([(x, 0, y) for x, y in m([(s * abs(x), y) for x, y in way])], 14)]; both(e, .0008)
            both(curl_(s * .30 * .095, (.5 + p * .33) * .078, 5.5, 1.5, s), .0007)
        both(curl_(s * .70 * .095, .039, 11, 1.9, s), .0009); both(curl_(s * 1.28 * .095, .039, 15, 2.2, s, 34), .0010); both(curl_(s * 1.95 * .095, .039, 11, 1.9, s), .0008); both(curl_(s * 2.65 * .095, .039, 12, 2.0, s), .0008)
    cut += [([(-.31, y), (.31, y)], .0008) for y in (.0085, .0695)]; lit += [([(-.31, y), (.31, y)], .0006) for y in (.0070, .0710)]
    wide = lambda way, w: [(x, y, w) for x, y in way]; dark = strokes([(wide(p, w), 1) for p, w in cut], X, Y, soft=.6)[0]; light = strokes([(wide(p, w), 1) for p, w in lit], X, Y, soft=.6)[0]
    inside = st(.0006, -.0006, np.abs(X) / .0409 + np.abs(Y - .039) / .0335 - 1); return inks("gold", np.clip(tone + .10 * inside, 0, .92) * (1 - .92 * dark) + .42 * light * (1 - dark))

# ---------------------------------------------------------------- hair
def glint(x, y, z):
    """The band of light round the head, broken and ragged as drawn: 1 where the hair shines."""
    a = np.arctan2(x, -(y - .003)); mid = 1.4560 + .014 * np.exp(-((np.abs(a) - 1.75) / .55) ** 2) + .003 * np.sin(5 * a); saw = lambda t: np.abs((t / math.pi) % 2 - 1); up, low = .0040 + .0085 * saw(27 * a + .5) * (.5 + .5 * np.sin(7 * a)), .0040 + .0120 * saw(33 * a) * (.55 + .45 * np.sin(5 * a + 1))
    return st(mid - low - .0015, mid - low + .0010, z) * st(mid + up + .0015, mid + up - .0010, z) * st(-.95, -.65, np.sin(4 * a + .9) + .5 * np.sin(11 * a))
def fine_hair(x): return .035 * np.sin(x / .0013) + .045 * np.sin(x / .0031 + 1) + .03 * np.sin(x / .0072 + 2)          # x in metres across the strands
def on_crown_(az, el): lo = low_edge(az); return spot_in("crown", (az + 180) / 360, (el - lo) / (90 - lo))
def low_edge(az): return float(np.interp(abs(az), (0, 30, 44, 60, 74, 88, 100, 125, 180), (16, 14, 10, 4, -4, -14, -26, -40, -44)))          # the hair line: high over the forehead, down before the ear and behind it to the nape
def paint_crown():
    a, b = across("crown"); az = a * 360 - 180; az = (az + 180) % 360 - 180; lo = np.interp(np.abs(az), (0, 30, 44, 60, 74, 88, 100, 125, 180), (16, 14, 10, 4, -4, -14, -26, -40, -44)); el = lo + (90 - lo) * b; g = np.array([[crown(p, low_edge(p) + (90 - low_edge(p)) * t) for p in np.linspace(-180, 180, 181)] for t in np.linspace(0, 1, 49)]); x, y, z = (larger(g[..., k], (az + 180) / 360, b) for k in range(3))
    dark = np.zeros(x.shape); broad = np.zeros(x.shape); ball_ = lambda p: (lambda q: q / np.linalg.norm(q, axis=-1, keepdims=True) * .112)((p - CROWN) / np.stack([np.full(p.shape[:-1], CSIZE[0]), np.where(p[..., 1] < CROWN[1], CSIZE[1], CSIZE[2]), np.full(p.shape[:-1], CSIZE[3])], -1)); P_ = ball_(np.stack([x, y, z], -1))          # measured on a round ball, or a line that lies a little under the hair came out in dashes
    def along_way(a, b, wide, n=22, through=None):
        """How much of a strand that runs from one place of the crown to another lies on each place: pointed at both ends."""
        q = np.array(combed_way(a, b, n) if through is None else combed_way(a, through, n // 2)[:-1] + combed_way(through, b, n - n // 2 + 1)); q[1:-1] = (q[:-2] + 2 * q[1:-1] + q[2:]) / 4; q[1:-1] = (q[:-2] + 2 * q[1:-1] + q[2:]) / 4; q = ball_(q); far = np.full(x.shape, 9.); w_ = np.zeros(x.shape)
        for i in range(n - 1): d = q[i + 1] - q[i]; t = np.clip(((P_ - q[i]) @ d) / (d @ d), 0, 1); r = np.linalg.norm(P_ - q[i] - d * t[..., None], axis=-1); on = r < far; far = np.where(on, r, far); w_ = np.where(on, wide * np.sin(math.pi * np.clip((i + t) / (n - 1) * .90 + .06, 0, 1)) ** .7, w_)
        return st(1.15, .55, far / np.maximum(w_, 1e-6))
    for s in (1, -1):                                    # a few broad strands of unequal width leave the parting and curve back towards the crown braid, only a little darker than the rest
        for y0, (azm, elm), (az1, el1), w, much in ((-.020, (78, 56), (112, 0), .0105, .56), (.000, (104, 57), (133, -14), .0040, .52), (.022, (136, 58), (157, -22), .0072, .50)):
            a0, am, a1 = on_crown(s * .003, y0), crown(s * azm, elm), crown(s * az1, el1); broad = np.maximum(broad, much * along_way(a0, a1, w, through=am))
    for axis, far in ((1, x.shape[1] // 110), (0, x.shape[0] // 45)) * 2: broad = sum(np.roll(broad, k, axis) for k in range(-far, far + 1)) / (2 * far + 1)          # soft edges; the steps of the grid showed in them as hatching
    dark = np.maximum(dark, 1.15 * st(.0024, .0010, np.abs(x)) * st(.046, .030, y) * st(1.487, 1.496, z)); broad = np.maximum(broad, .30 * st(.012, .003, np.abs(x)) * st(.050, .020, y) * st(1.487, 1.500, z))          # the parting
    across_ = az * np.cos(np.radians(el)) * .00195; return inks("hair", .54 + .46 * glint(x, y, z) + fine_hair(across_) * .8 * st(62, 40, el) - .16 * st(1.430, 1.375, z) - .46 * broad - .60 * dark)
def piece_grid(i, n, m):
    """Corners of a broad piece of hair: rows from the root to the point, columns from its first edge to the second. 0 to 5: the fringe (PIECES), 6 and 7: the lock at her left and at her right side."""
    if i > 5: return side_lock(1 if i == 6 else -1, n, m)
    _, e0, e1, off = PIECES[i]; q0, q1 = smooth_way(e0, n), smooth_way(e1, n); out_ = lambda i, t: (.0016 + off + .0016 * math.sin(math.pi * t) + .0200) * step(0, .17, i / (n - 1)) - .0200          # its root lies in the crown, so that it grows out of the parting without an edge
    return [[fringe(float(a[0] + (b[0] - a[0]) * t), float(a[2] + (b[2] - a[2]) * t), out_(i, t)) for t in np.linspace(0, 1, m)] for i, (a, b) in enumerate(zip(q0, q1))]
STRANDS = {0: ((.40, .10, .86, .0006), (.72, .25, .95, .0005)), 1: ((.30, .12, .80, .0005), (.58, .08, .92, .0007), (.82, .30, .90, .0005)), 6: ((.15, .30, .95, .0006), (.50, .16, .80, .0009), (.80, .26, .88, .0006))}; STRANDS[7] = STRANDS[6]          # thin lines in a piece: place across, from, to, half width
def paint_piece(i):
    a, b = across(f"piece{i}"); g = np.array(piece_grid(i, 33, 17)); x, y, z = (larger(g[..., k], a, b) for k in range(3)); wide = larger(np.linalg.norm(g[:, -1] - g[:, 0], axis=-1)[:, None].repeat(2, 1), a, b); dark = np.zeros(x.shape)
    for t, f0, f1, w in STRANDS.get(i, ((.36, .25, .85, .0005), (.68, .20, .92, .0006))): c = t + .03 * np.sin(5 * b); w_ = w * np.minimum(1, np.minimum(5 * (b - f0) / (f1 - f0), 5 * (f1 - b) / (f1 - f0))); dark = np.maximum(dark, .62 * np.where(w_ > 0, st(1.25, .5, np.abs(a - c) * wide / np.maximum(w_, 1e-6)), 0))
    rim = st(.0016, .0006, np.minimum(a, 1 - a) * wide) * st(.10, .30, b); arc = 1.1 * st(.085, .02, a) * st(.03, .09, b) * st(.34, .16, b) if i > 5 else 0          # the lower side of the bow beside the parting
    return inks("hair", .56 + .44 * glint(x, y, z) + fine_hair(a * wide) - .12 * b - .40 * rim - .30 * arc - .60 * dark)
PLAITS = 8                                              # so many crossings the field of the braid holds, one above the other
def lobe(p, q):
    """How far along its lobe a place of a braid is (0 to 1). p: across (-1 to 1), q: along, in crossings. The lobes of the two sides lie half a step apart and run from the outer edge down to the middle."""
    return (q - .5 * (p > 0) - .85 * (1 - np.abs(p)) ** 1.15) % 1
def paint_braid():
    a, b = across("braid"); p, q = 2 * a - 1, b * PLAITS; m = .17 * np.sin(math.tau * (q + .10)); d = p - m; p_ = np.where(d > 0, d / (1 - m), d / (1 + m)); f = lobe(p_, q); w = np.abs(p_); edge = np.minimum(f, 1 - f)
    dark = np.maximum(np.maximum(st(.115, .050, edge), st(.085, .03, w)), .7 * st(.93, 1, np.abs(p))); fine = .30 * st(.05, .02, np.abs(f - .36)) * st(.15, .3, w) * st(.95, .7, w) + .22 * st(.05, .02, np.abs(f - .64)) * st(.2, .35, w)
    return drawn_over(inks("hair", .60 - .46 * st(.55, 1, f) - .22 * st(.22, .0, f) + .40 * bell(f, .30, .13) * bell(w, .55, .26) - .18 * st(.35, .0, w) - fine), .95 * dark, "8e3320")
def on_wall(u, z): return spot_in("wall", (u + 1) / 2, (z - 1.020) / .405)
STREAKS = ((-.88, .030), (-.66, .022), (-.47, .034), (-.27, .020), (-.10, .030), (.09, .018), (.24, .032), (.43, .022), (.61, .034), (.80, .024), (.95, .020))          # narrow shadows between the strands of the long hair: place, half width
def paint_wall():
    a, b = across("wall"); u, z = 2 * a - 1, 1.020 + .405 * b; x = larger(np.array([[mane(p, q)[0] for p in np.linspace(-1, 1, 81)] for q in np.linspace(1.020, 1.425, 41)]), a, b); d = np.zeros(u.shape)
    for c, w in STREAKS: d = np.maximum(d, st(w * (.35 + .65 * st(1.36, 1.20, z)), w * .25, np.abs(u - c - .02 * np.sin(45 * z + 7 * c))))
    saw = lambda t: np.abs((t / math.pi) % 2 - 1); m1, m2 = 1.236 + .014 * np.sin(11 * u + 1), 1.168 + .016 * np.sin(9 * u)
    shine = st(.004 + .016 * saw(47 * u), .001 + .014 * saw(47 * u), np.abs(z - m1)) * st(-.1, .2, np.sin(13 * u + 2)) + st(.006 + .020 * saw(41 * u + 1), .003 + .018 * saw(41 * u + 1), np.abs(z - m2)) * st(-.3, .0, np.sin(11 * u)); pink = st(1.120 + .055 * np.minimum(1, np.abs(x) / .25), .990 + .055 * np.minimum(1, np.abs(x) / .25), z)
    lines = [(tapered([(u0 * .28, z0), ((u0 + drift) * .28, (z0 + z1) / 2), (u0 * 1.02 * .28, z1)], w), much) for u0, z0, z1, w, drift, much in ((-.96, 1.40, 1.12, .0010, .015, .7), (-.86, 1.385, 1.22, .0006, .02, .5), (-.75, 1.40, 1.13, .0010, .03, .7), (-.62, 1.38, 1.16, .0006, -.02, .5), (-.50, 1.39, 1.12, .0010, .02, .7), (-.38, 1.36, 1.18, .0006, .03, .5), (-.24, 1.37, 1.12, .0010, -.03, .7), (-.12, 1.35, 1.19, .0006, .01, .5), (-.02, 1.345, 1.12, .0009, .02, .6), (.10, 1.36, 1.17, .0006, .03, .5), (.21, 1.37, 1.12, .0010, .03, .7), (.35, 1.38, 1.19, .0006, -.02, .5), (.47, 1.39, 1.12, .0010, -.02, .7), (.60, 1.38, 1.18, .0006, .02, .5), (.72, 1.40, 1.12, .0010, -.03, .7), (.84, 1.385, 1.21, .0006, -.02, .5), (.95, 1.40, 1.13, .0010, -.015, .7))]
    return inks("hair", .53 + fine_hair(u * .28) - .26 * d * st(1.375, 1.335, z) + .46 * np.minimum(1, shine) * (1 - .6 * d) - .24 * st(1.345, 1.395, z) - .62 * strokes(lines, u * .28, z, soft=.7)[0], tip=pink)

def drawing():
    """The whole picture without the plain fields, row 0 at the bottom."""
    out = np.ones((WIDE_, WIDE_, 3)); made = dict(skirt=paint_skirt, sleeve=paint_sleeve, topR=lambda: paint_top(-1), topL=lambda: paint_top(1), wall=paint_wall, crown=paint_crown, belt=paint_belt, braid=paint_braid, **{f"piece{i}": (lambda i=i: paint_piece(i)) for i in range(8)})
    for n, f in made.items(): x, y, w, h = FIELD[n]; out[y:y + h, x:x + w] = f()
    return np.clip(out, 0, 1)
