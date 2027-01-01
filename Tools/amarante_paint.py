"""amarante_paint.py: Amarante's picture (palette.png, 2048 wide). The lower left corner holds the plain fields of all colours; everything else is painted. Folds, gold vines, engraving and strands of hair are taken from the owner's sheet: every painted place knows where it lies on her body, looks up the views of the sheet that show it from the front, and takes from there how light it is and whether gold lies on it. The colours themselves are those of amarante_shape.py, so that nothing of the sheet's paper or outlines gets onto her. So no thin tubes are needed, which the outline of the game would turn into black bars.
Run by make_amarante.py after amarante_shape.py. Row 0 of every field is its lower edge in the picture."""
WIDE_ = 2048; CELL = 64          # one plain field
FIELD = dict(coat=(0, 1280, 1280, 768), hilt=(1280, 1280, 256, 768), blade=(1536, 1280, 128, 768), apron=(1664, 1648, 384, 400), plate=(1664, 1280, 384, 368), blouse=(0, 896, 1024, 384), crown=(1024, 896, 1024, 384), mane=(1024, 384, 640, 512), piece4=(1664, 640, 128, 256), piece5=(1792, 640, 128, 256), piece6=(1920, 640, 128, 256), lining=(1664, 512, 384, 128), sash=(0, 768, 1024, 128), cape=(0, 512, 512, 256), shorts=(512, 512, 512, 256), cuff=(512, 384, 512, 128), leg=(256, 0, 256, 512), boot=(0, 256, 256, 256), braid=(512, 128, 128, 256),
             piece0=(640, 128, 128, 256), piece1=(768, 128, 128, 256), piece2=(896, 128, 128, 256), piece3=(1024, 128, 128, 256), sidelock=(1152, 256, 128, 128), longlock=(1152, 128, 128, 128), sleeve=(512, 0, 512, 128), collar=(1280, 0, 384, 64),
             clasp=(1280, 320, 128, 64), chain=(1408, 320, 192, 64), knot=(1280, 128, 128, 192), rknot=(1408, 192, 96, 128), wing=(1504, 96, 160, 224), guard=(1664, 160, 128, 224), bow=(1792, 128, 256, 256), bun=(1792, 0, 256, 128))          # left, lower edge, width, height
ROUNDS = {n: .03 for n in ("blouse", "crown", "sash", "cape", "sleeve", "cuff", "leg", "boot", "shorts", "collar", "bun")}          # these run once round her: how much of the beginning is painted again behind the end
turned = lambda a: (a + math.pi) % math.tau - math.pi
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


# ---------------------------------------------------------------- the sheet
with np.load(os.path.join(here, "amarante_marks.npz")) as q_: SHEET, SHEETAT = q_["sheet"].astype(np.float32), q_["at"]
def read_sheet(px, py):
    """The colour of the sheet at places between its points, smooth and without steps (Catmull-Rom)."""
    x, y = np.clip(np.asarray(px, float) - SHEETAT[0], 1, SHEET.shape[1] - 3), np.clip(np.asarray(py, float) - SHEETAT[1], 1, SHEET.shape[0] - 3); i, j = np.floor(y).astype(int), np.floor(x).astype(int); fy, fx = y - i, x - j
    w = lambda t: (-.5 * t ** 3 + t * t - .5 * t, 1.5 * t ** 3 - 2.5 * t * t + 1, -1.5 * t ** 3 + 2 * t * t + .5 * t, .5 * t ** 3 - .5 * t * t); wy, wx = w(fy), w(fx)
    return np.clip(sum((wy[a] * wx[b])[..., None] * SHEET[i + a - 1, j + b - 1] for a in range(4) for b in range(4)), 0, 255)
VIEWS = dict(front=((0, -1, 0), lambda x, y: 229.5 + x / PX), left=((1, 0, 0), lambda x, y: 490 + y / PX), right=((-1, 0, 0), lambda x, y: 711 - y / PX), back=((0, 1, 0), lambda x, y: 968 - x / PX))
ramp_ = lambda v, *q: np.interp(v, q[::2], q[1::2])
def is_gold(c): return st(78, 112, c[..., 1]) * st(8, 30, c[..., 0] - c[..., 2]) * st(-4, 10, c[..., 0] - c[..., 1])
def is_red(c): return st(70, 105, c[..., 0]) * (1 - st(52, 80, c[..., 1])) * st(30, 60, c[..., 0] - c[..., 1])
def is_white(c): return st(140, 175, c.min(-1)) * st(40, 24, c[..., 0] - c[..., 2])
def is_hair(c): return st(175, 145, c[..., 0]) * st(20, 34, c[..., 0]) * st(58, 40, c[..., 0] - c[..., 1])
def is_dark(c): return st(150, 120, c[..., 0]) * st(18, 30, c[..., 0]) * st(50, 34, c[..., 0] - c[..., 1])
bright_ = lambda c: c.mean(-1)
TONES = dict(red=lambda c: ramp_(c[..., 0], 95, .04, 140, .20, 175, .40, 198, .53, 215, .60, 232, .85), gold=lambda c: ramp_(bright_(c), 70, .05, 110, .26, 145, .48, 175, .60, 205, .82, 232, 1), white=lambda c: ramp_(bright_(c), 140, .08, 175, .26, 205, .46, 226, .60, 242, .86, 252, .96), hair=lambda c: ramp_(bright_(c), 34, .04, 52, .28, 66, .48, 78, .58, 98, .82, 125, 1), dark=lambda c: ramp_(bright_(c), 34, .05, 52, .28, 72, .46, 86, .58, 110, .85, 135, 1))
IS = dict(red=is_red, gold=is_gold, white=is_white, hair=is_hair, dark=is_dark)
def places(f, a, b, na=97, nb=65, centre=None):
    """Places and directions of a painted field. f(a, b): a place of her body as it stands on the sheet; centre: what the surface looks away from."""
    global T, L, A, H, G
    old = T, L, A, H, G; T = L = A = H = G = lambda x, y, z: (x, y, z); g = np.array([[tuple(map(float, f(p, q))) for p in np.linspace(0, 1, na)] for q in np.linspace(0, 1, nb)]); T, L, A, H, G = old
    n = np.cross(np.gradient(g, axis=1), np.gradient(g, axis=0)); n /= np.linalg.norm(n, axis=2, keepdims=True) + 1e-9; c = np.array([[(0, .012, p[2]) for p in r] for r in g]) if centre is None else np.array([[centre(*p) for p in r] for r in g]); n = n * np.where(((g - c) * n).sum(-1) < 0, -1, 1)[..., None]
    return np.stack([larger(g[..., k], a, b) for k in range(3)], -1), np.stack([larger(n[..., k], a, b) for k in range(3)], -1)
def taken(P, N, kinds, prior, views=("front", "left", "right", "back"), sharp=5, much=.10, where=None):
    """What the sheet shows at the places P. kinds: colours that may lie there; prior: for each how much of it and how light where no view shows it. Returns for each (share, light)."""
    share = {k: much * np.broadcast_to(prior[k][0], P.shape[:2]).astype(float) for k in kinds}; light = {k: share[k] * prior[k][1] for k in kinds}
    for v in views:
        n, col = VIEWS[v]; w = np.clip(N @ np.array(n), 0, 1) ** sharp
        if where and v in where: w = w * where[v](P)
        c = read_sheet(col(P[..., 0], P[..., 1]), 718 - P[..., 2] / PX)
        for k in kinds: m_ = w * IS[k](c); share[k] = share[k] + m_; light[k] = light[k] + m_ * TONES[k](c)
    total = sum(share.values()) + 1e-6; return {k: (share[k] / total, light[k] / (share[k] + 1e-6)) for k in kinds}
def mixed(got, names=None): return sum(inks((names or {}).get(k, k), t) * s_[..., None] for k, (s_, t) in got.items())

# ---------------------------------------------------------------- cloth
def coat_at(a, b): s, w = (1, 2 * a) if a < .5 else (-1, 2 - 2 * a); return coat(s, min(1, max(0, w)), coat_row(min(1, max(0, w)), 1 - b))
def on_coat(s, w, v): return spot_in("coat", w / 2 if s > 0 else 1 - w / 2, 1 - v)
def front_vine(x, y):
    """The gold spray of the front corner of the coat, as the front and the left view show it: it grows out of the corner, climbs a little beside the edge with a small curl at its top, and carries round blossoms, rings and broad leaves; along the hem smaller sprays follow. x: metres from the front edge, y: metres above the fur."""
    ways = []; stem = lambda q, w=.0017, n=26: ways.append((tapered(q, w, n), 1)); disc = lambda cx, cy, r: ways.append(([(cx - .0004, cy, r), (cx + .0004, cy, r)], 1))
    def ring(cx, cy, r, w=.0013): ways.append(([(cx + r * math.cos(g), cy + r * math.sin(g), w) for g in np.linspace(0, math.tau, 17)], 1))
    def leaf(x0, y0, x1, y1, w=.0055): ways.append(([(x0, y0, .0006), ((x0 * .55 + x1 * .45), (y0 * .55 + y1 * .45), w), (x1, y1, .0004)], 1))
    def blossom(cx, cy, r):          # a round bud: a full half moon in a thin ring
        ring(cx, cy, r * .86, .0011); disc(cx - r * .18, cy + r * .12, r * .52)
    stem([(.016, .000), (.030, .022), (.040, .046), (.034, .072), (.022, .094), (.019, .118), (.026, .134)]); stem([(.034, .030), (.054, .046), (.078, .050), (.100, .068), (.106, .088)]); stem([(.018, .004), (.050, .016), (.085, .012), (.120, .020)])
    for q in ((.0285, .140, .0042), (.0155, .126, .0036), (.048, .084, .0085), (.060, .064, .0080), (.082, .070, .0090), (.110, .096, .0070), (.068, .032, .0100), (.096, .038, .0085)): blossom(*q)
    for q in ((.0245, .058, .0075), (.046, .030, .0070), (.114, .052, .0090)): ring(*q)
    for q in ((.018, .003, .046, .016, .0060), (.030, .020, .020, .038, .0045), (.050, .014, .078, .020, .0062), (.086, .012, .108, .026, .0055), (.022, .096, .012, .110, .0036), (.034, .072, .046, .070, .0036), (.100, .066, .092, .088, .0042), (.120, .018, .134, .036, .0050)): leaf(*q)
    for k, h in enumerate((.150, .196, .242, .288)):          # the sprays along the hem, each other one turned round
        d = 1 if k % 2 else -1; stem([(h - .030, .012), (h - .010, .022), (h + .010, .012), (h + .028, .016)]); stem([(h - .006, .020), (h + d * .004, .040), (h + d * .014, .054)]); blossom(h + d * .016, .058, .0070); blossom(h - d * .008, .044, .0075); ring(h + d * .012, .030, .0060); leaf(h - .024, .010, h - .006, .030); leaf(h + .006, .010, h + .024, .026)
    return strokes(ways, x, y)[0]
def paint_coat():
    """Each half of the tail from two views: the front half as the right view shows it, where no arm hangs before it, the rear half from behind."""
    a, b = across("coat"); P, N = places(coat_at, a, b, 129, 65); w = np.where(a < .5, 2 * a, 2 - 2 * a); py = 718 - P[..., 2] / PX; fold = .5 + .5 * np.cos(math.tau * 2.6 * w + .9); prior = .56 - .26 * (1 - fold) ** 2 * st(.9, .2, b)
    g = P[:, :, :2]; far = np.concatenate([np.zeros((a.shape[0], 1)), np.cumsum(np.linalg.norm(np.diff(g, axis=1), axis=2), 1)], 1); half = far[:, a.shape[1] // 2][:, None]; fore = np.where(a < .5, far, far[:, -1:] - far); rear = np.abs(half - far)
    c1, c2 = read_sheet(711 - P[..., 1] / PX, py), read_sheet(968 + np.abs(P[..., 0]) / PX * np.where(py > 400, -1, 1), py); k = st(.56, .46, w); share = gold = light = 0
    up_ = (np.interp(w, np.linspace(0, 1, 65), [coat_hem(q) for q in np.linspace(0, 1, 65)]) - py) * PX; spray = front_vine(fore, up_)          # the vines beside the front edge are drawn: the sheet shows them only aslant, and what was taken from it was smeared
    for c, q in ((c1, k), (c2, 1 - k)): r, g_w = is_red(c) * q, is_gold(c) * q * (c is c2); share = share + r + g_w; gold = gold + g_w; light = light + r * TONES["red"](c)
    gold = np.maximum(gold / (share + .12) * (1 - k) ** 1.0 * st(.62, .50, b) * (b > .012), spray); red = (light + .15 * prior) / (share - gold * (share + .12) + .15 + 1e-6); knot_ = is_gold(c2) * (w > .9) * st(390, 384, py)
    edge = np.maximum(st(.0088, .0076, fore) * (py > 306), st(.0088, .0076, rear) * (py > 366)); gold = np.clip(np.maximum(np.maximum(gold, knot_), edge), 0, 1); return inks("red", np.clip(red, .05, .9)) * (1 - gold[..., None]) + inks("gold", np.where(edge > .5, .60, .50)) * gold[..., None]
def paint_apron():
    a, b = across("apron"); P, N = places(lambda p, q: apron(2 * p - 1, 1 - q), a, b); c = read_sheet(228.5 + (2 * a - 1) * 34.0, 303 + (1 - b) * 98.5); g = np.maximum(is_gold(c) * st(.55, .45, b), np.maximum(st(.046, .039, np.minimum(a, 1 - a)), st(.030, .025, b))); red = is_red(c); t = np.where(red > .5, TONES["red"](c), .50); t = .55 * t + .45 * (.56 - .30 * strokes(rounder([([(.30, .10, .004), (.42, .42, .03), (.50, .60, .05)], 1), ([(.78, .08, .004), (.66, .36, .03), (.52, .62, .04)], 1), ([(.16, .30, .004), (.22, .60, .02)], .8)]), a, 1 - b)[0])
    return inks("red", t) * (1 - g[..., None]) + inks("gold", np.clip(TONES["gold"](c), .4, .8)) * g[..., None]
BZ0, BZ1 = 1.040, 1.285
def on_blouse(a, z): return spot_in("blouse", (turned(a) + math.pi) / math.tau, (z - BZ0) / (BZ1 - BZ0))
def paint_blouse():
    a, b = across("blouse"); P, N = places(lambda p, q: bare_around(BZ0 + (BZ1 - BZ0) * q, math.tau * p - math.pi), a, b, 129, 65); x, z = P[..., 0], P[..., 2]; py = 718 - z / PX; px = 229.5 + x / PX; side = np.abs(x) / PX
    ahead = N[..., 1] < 0; got = taken(P, N, ("white",), dict(white=(1, .66 - .25 * st(228, 244, py) * st(262, 246, py) - .12 * st(.5, .95, np.abs(N[..., 0])))), ("front", "left", "right", "back"), 4, .25, dict(left=lambda p: st(.02, -.01, p[..., 1]))); out = inks("white", got["white"][1])
    yoke = st(-.8, .8, side - np.interp(py, (176, 185, 192, 200, 210, 222, 230), (13, 15, 21, 27, 33, 38, 42))) * st(232, 229, py); back_yoke = st(211, 208.5, py); limit = np.interp(side, (27, 33, 38, 44), (232, 229, 219, 200)); yoke = yoke * st(limit, limit - 1.5, py); red = np.where(ahead, yoke, np.maximum(back_yoke, yoke)); out = out * (1 - red[..., None]) + inks("red", .50 - .22 * st(200, 232, py) - .15 * np.cos(side * .9) ** 4) * red[..., None]
    m = np.abs(px - 229.6); dia = lambda rows, wide: m < np.interp(py, rows, wide, left=-1, right=-1); fill = dia((204, 206, 208.4, 210.2, 210.4), (1, 7, 12.5, 9, -1)) | dia((207.4, 212, 215.5, 218.6, 222, 227, 233, 237), (0, 7, 11, 15.2, 12.6, 8.5, 3.2, 0))
    white_ = strokes([(tapered(w_, k), 1) for w_, k in (([(0, 207.2), (5, 210), (10.5, 212.2)], .75), ([(2, 212.5), (4.2, 213.6), (6.5, 213)], .5), ([(6, 217.6), (9, 218.6), (12, 217.8)], .7), ([(1.5, 222.6), (4, 220.4), (7, 223), (9.5, 221.6)], .8), ([(0, 219), (0, 227)], .7), ([(0, 232.8), (3.2, 230.6)], .7), ([(0, 215.2), (2.4, 217.4)], .6))], m, py)[0]
    thin_ = strokes([(tapered(w_, k, 14), 1) for w_, k in (([(13.5, 217.6), (17, 217.2), (20, 219.4), (18.4, 222), (14.5, 221.6)], .62), ([(17.5, 225.2), (15.5, 228), (11.5, 228.4), (8, 232)], .62), ([(9.6, 230), (6.5, 235), (2.6, 239.5), (0, 246)], .72), ([(5.8, 236.6), (4.4, 239.8)], .6), ([(9, 233), (8.2, 235)], .5))], m, py)[0]
    e = np.maximum(fill * (1 - white_), thin_) * ahead; old_ = lambda: st(40, 78, 0)
    out = drawn_over(out, e, "b8333a")
    wire = lambda way, w: [(tapered(way, w, 26), 1)]; line_ = [(183, 222), (188, 217.5), (196, 213), (206, 207.5), (219, 203), (230, 201.5), (241, 204), (254, 210), (268, 216)]; rim = [(s * p + 229.5, q) for s in (1,) for p, q in ((15, 183), (21, 191), (27, 200))]
    for way in (line_, rim, [(459 - p, q) for p, q in rim]): out = drawn_over(out, strokes(wire([(p, q + .9) for p, q in way], 1.5), px, py, ahead * 1., soft=.5)[0] * .8, "6b4a35"); out = drawn_over(out, strokes(wire(way, 1.15), px, py, ahead * 1., soft=.5)[0], "c39c64")
    return out
SASH0, SASH1 = 307, 262
def on_sash(a, v): return spot_in("sash", (turned(a) + math.pi) / math.tau, v)
def paint_sash():
    a, b = across("sash"); P, N = places(lambda p, q: bare_around(Zy(SASH0 + (SASH1 - SASH0) * q), math.tau * p - math.pi, .005), a, b, 129, 33); got = taken(P, N, ("red", "gold"), dict(red=(1, .50 + .10 * np.cos(math.tau * 2.2 * b + 3 * a)), gold=(0, .5)), ("front", "right", "left"), 4, .10); lines = np.maximum(st(.035, .018, np.abs(b - .90)), .0 * b); dark = .8 * st(.05, .02, np.abs(b - .17 - .05 * np.sin(math.tau * a))) + .6 * st(.05, .02, np.abs(b - .78))
    return drawn_over(inks("red", got["red"][1] - .35 * dark), .75 * lines, "d8694c")          # the upper edge of the sheet is a thin orange light, not gold
def paint_round(field, f, kinds, prior, centre, views=("front", "left", "back"), sharp=4, na=65, nb=33, **more): a, b = across(field); P, N = places(f, a, b, na, nb, centre); return taken(P, N, kinds, {k: (p[0], p[1](a, b) if callable(p[1]) else p[1]) for k, p in prior.items()}, views, sharp, **more)
def arm_axis(x, y, z): d = (x - SHOULDER[0]) * math.cos(LOWERED) - (z - SHOULDER[2]) * math.sin(LOWERED); return hanging_arm(d, 0, .022)
def vine(x, y, far=.030, high=.016, thin=.00085):
    """A fine gold scroll that runs along x (metres): a wave with curls in its bends, small leaves and dots."""
    k = np.floor(x / far); u = x - (k + .5) * far; s_ = np.where(k % 2 == 0, 1, -1); wave = high * .30 * np.sin(math.pi * x / far); line_ = st(thin * 1.5, thin * .6, np.abs(y - wave) * .8)
    r, t = np.hypot(u, y + s_ * high * .22), np.arctan2(y + s_ * high * .22, u); curl = st(thin * 1.5, thin * .6, np.abs(r - high * (.16 + .17 * ((t * s_ / math.tau) % 1)))) * (r < high * .40)
    leaf = st(1.15, .8, np.hypot((u - far * .34) / (high * .26), (y - s_ * high * .42) / (high * .11))); dot = st(1.2, .7, np.hypot((u + far * .05) / (high * .085), (y - s_ * high * .62) / (high * .085))); return np.maximum(np.maximum(line_, curl), np.maximum(leaf, dot))
def paint_lining():
    """Inside the coat: dark red with a faint vine above the hem."""
    a, b = across("lining"); g = vine(a * .46, (b - .17) * .46, .052, .050, .0016) * st(.36, .30, b); t = .46 + .16 * np.cos(math.tau * 2.6 * a + .9) - .22 * st(.65, .95, b) - .10 * st(.1, 0, b); return drawn_over(inks("lining", t), .42 * g, "b06a62")
def paint_cape():
    """The red sleeve: a thin gold hem, over it a chain of small rings that climbs to a point in the middle of the outer cloth and at both its edges, and the shade of the fold where the two cloths meet."""
    a, b = across("cape"); got = paint_round("cape", lambda p, q: cape(math.tau * p, 1 - q), ("red", "gold"), dict(red=(1, lambda a, b: .54 - .16 * (.5 + .5 * np.cos(math.tau * 6 * a + 3.6)) ** 2), gold=(0, .5)), arm_axis, where=dict(front=lambda p: st(.00, .03, .30 - p[..., 0]) * 0 + 1)); t = (a + .5) % 1 - .5; x, y = t * .44, b * .160
    ways = []; ring = lambda cx, cy, r, w=.00085: ways.append(([(cx + r * math.cos(g), cy + r * math.sin(g), w) for g in np.linspace(0, math.tau, 13)], 1)); dot = lambda cx, cy, r: ways.append(([(cx - .0003, cy, r), (cx + .0003, cy, r)], 1))
    for m, far in ((0, .098), (.22, .100), (-.22, .100)):
        for side in (-1, 1):
            for k in range(5): h = .0215 + .0105 * max(0, 1 - k / 1.6) + .0100 * max(0, (k - 3.1) / 1.2); ring(m + side * (.0060 + .0108 * k), h, .0060 if k % 2 == 0 else .0044, .0014); dot(m + side * (.0110 + .0108 * k), h - .0042, .0013)
        ring(m, .0440, .0078, .0015); ring(m, .0440, .0032, .0012); dot(m, .0555, .0024); dot(m - .0105, .0480, .0016); dot(m + .0105, .0480, .0016)
    g = strokes(ways, x, y)[0]; line_ = st(.0042, .0034, np.abs(y - .0066)); fold = np.abs(np.abs(t) * math.tau - 1.56); red = got["red"][1] - .08 * st(.5, .9, b) - .16 * (np.abs(t) * math.tau > 1.55) - .34 * st(.20, .0, np.where(np.abs(t) * math.tau > 1.55, fold, 9)) * st(1, .85, b) + .10 * st(.10, .03, np.where(np.abs(t) * math.tau < 1.56, fold, 9)); g = np.maximum(.9 * g, line_)
    return inks("red", np.clip(red, .04, .95)) * (1 - g[..., None]) + inks("gold", .64 + .10 * (line_ > .5)) * g[..., None]
def paint_sleeve():
    return inks("white", paint_round("sleeve", lambda p, q: round_arm(SLEEVE, .325 - .24 * q, math.tau * p), ("white",), dict(white=(1, lambda a, b: .60 - .20 * np.cos(math.tau * (a + .5)) * .5 - .25 * st(.12, .0, b) * (.5 + .5 * np.cos(math.tau * 9 * a)))), arm_axis, much=.3)["white"][1])
def paint_cuff():
    """The turned-up cuff: gold clouds and curls that hang from its upper edge, as on the enlarged sheet; its lower part is plain."""
    a, b = across("cuff"); got = paint_round("cuff", lambda p, q: cuff(math.tau * p, 1 - q), ("red", "gold"), dict(red=(1, .5), gold=(0, .5)), arm_axis); round_ = .36; x = ((a + .5) % 1) * round_; y = (1 - b) * .061; ways = []; stem = lambda q, w=.0014, n=24: ways.append((tapered(q, w * 1.55, n), 1))          # y: metres below the upper edge
    for k in range(5):
        m = (k + .5) * round_ / 5; d = 1 if k % 2 else -1; P_ = lambda *q: [(m + d * px, .002 + py * .84) for px, py in q]
        stem(P_((-.034, .009), (-.026, .014), (-.020, .024), (-.010, .030), (-.002, .024), (.000, .014), (.009, .010), (.017, .016), (.014, .025), (.007, .024), (.008, .018)), .0016, 40); stem(P_((-.010, .030), (-.006, .042), (.004, .047), (.013, .042), (.012, .034), (.005, .034)), .0015, 30); stem(P_((.017, .016), (.025, .020), (.033, .013), (.036, .009)), .0013); stem(P_((-.026, .014), (-.031, .024), (-.027, .031), (-.022, .028)), .0012)
        for px, py in ((-.014, .016), (.021, .030), (-.018, .040)): ways.append(([(m + d * px, py, .0017), (m + d * px + .0035, py + .0012, .0009)], 1))
    notch = np.array([.017 * max(0, 1 - abs(float(turned(q * math.tau - .12))) / .34) ** 1.2 for q in a[0]])[None]; g = np.maximum(.92 * strokes(ways, x, y + notch * .0)[0], st(.0021, .0014, np.abs(y - .0078)))
    return inks("red", np.clip(got["red"][1] + .05 * st(.16, .04, b), .05, .95)) * (1 - g[..., None]) + inks("gold", np.full(a.shape, .66)) * g[..., None]
def paint_plate():
    """The shoulder plate as the left view shows it: the plain flange on the side of the neck, a keel down the middle, fine scrolls above a brow, under it two large curls round a small flower, and a shield line that runs down to a point above the plain lower edge. The gold stays calm, the lines are thin."""
    a, b = across("plate"); P, N = places(lambda p, q: plate(2 * p - 1, 1 - q), a, b, 49, 49, lambda x, y, z: (.120, .034, 1.165)); lum = taken(P, N, ("gold",), dict(gold=(1, .5)), ("left", "front", "back"), 3, .08)["gold"][1]
    x_, y_ = np.abs(2 * a - 1), 1 - b; way = lambda q, w: (tapered(q, w, 20), 1); bow = lambda f, n=9: [(x, f(x)) for x in np.linspace(0, .97, n)]
    def curl(cx, cy, r, start, turn_, w=.0078): return way([(cx + .80 * r * (1 - .80 * t) * math.cos(start + turn_ * 5.6 * t), cy + .62 * r * (1 - .80 * t) * math.sin(start + turn_ * 5.6 * t)) for t in np.linspace(0, 1, 12)], w)
    valley = lambda x: .165 - .035 * x ** 3; brow_ = lambda x: .55 - .05 * math.sin(math.pi * min(1, x * 1.15)) + .03 * x; shield = lambda x: .865 - .20 * x ** 1.3
    lines = [(tapered(bow(valley), .0100, 24), .8), (tapered(bow(shield), .0095, 24), .9)]
    scrolls = [curl(.15, .275, .090, 2.4, 1), curl(.37, .265, .075, 3.6, -1), curl(.57, .300, .070, 2.6, 1), curl(.16, .400, .085, 4.2, -1), curl(.38, .410, .095, 2.2, 1), curl(.62, .420, .080, 3.5, -1), curl(.80, .360, .050, 1.0, 1),          # above the brow
               curl(.35, .645, .190, 2.3, 1, .0165), curl(.66, .615, .100, 3.5, -1, .0100), curl(.13, .700, .070, 4.2, 1), curl(.78, .560, .055, 2.4, 1), curl(.34, .750, .050, 1.4, -1),          # the two large curls under it, like the eyes of a helmet
               way([(.02, .23), (.12, .225), (.24, .235)], .006), way([(.26, .33), (.34, .345), (.47, .335)], .0055), way([(.05, .46), (.18, .48), (.30, .47)], .0055), way([(.48, .36), (.56, .37), (.70, .345)], .0050), way([(.02, .790), (.10, .775), (.20, .730)], .0055), way([(.46, .67), (.60, .665), (.72, .620)], .0050), (tapered(bow(brow_), .0060, 24), .45)]
    flower_ = [way([(.0, .58), (.060, .55), (.075, .61), (.0, .64)], .006), way([(.0, .65), (.055, .655), (.050, .70), (.0, .69)], .006)]; cut = strokes(lines + scrolls + flower_, x_, y_)[0]; lit = strokes(lines + scrolls, x_, y_ - .012)[0] * (1 - cut); front_ = st(.49, .51, a)          # behind the keel it lies a little darker
    rim = np.maximum(st(.030, .015, y_), st(.965, .980, y_)); t = .55 + .50 * (lum - .5) - .15 * front_ * st(.0, .08, x_) * st(.14, .20, y_) + .10 * st(.15, .06, y_) - .10 * bell(y_, .175, .020) - .12 * st(.45, .95, x_) - .09 * st(.45, .85, y_) * st(1, .88, y_) - .60 * cut + .36 * lit + .18 * bell(x_, .010, .020) * st(.14, .20, y_) + .14 * bell(y_, .34, .07) * bell(x_, .34, .22) + .12 * bell(y_, .90, .035)
    return inks("gold", np.clip(t + .16 * rim, .05, 1))

# ---------------------------------------------------------------- legs, shorts and boots
LZ0, LZ1 = .270, .815
def on_leg(a, z): return spot_in("leg", (turned(a) + math.pi) / math.tau, (z - LZ0) / (LZ1 - LZ0))
def lace_row(a): return 431.5 + 2.2 * np.abs(np.sin(6.5 * a))          # the upper edge of the stocking, in bows
def paint_leg():
    a, b = across("leg"); P, N = places(lambda p, q: limb(1, LZ0 + (LZ1 - LZ0) * q, math.tau * p - math.pi), a, b, 65, 97, lambda x, y, z: (.070, .004, z)); q = math.tau * a - math.pi; py = 718 - P[..., 2] / PX; got = taken(P, N, ("dark",), dict(dark=(1, .50 + .28 * bell(np.cos(q - .35), 1, .35) - .24 * st(-.2, -.9, np.cos(q)))), ("front", "left", "back"), 3, .30, dict(front=lambda p: st(482, 488, py) + st(445, 440, py), left=lambda p: 1.)); t = .52 + .17 * np.maximum.reduce([bell(q, 0, .42), bell(np.abs(q), math.pi / 2, .42), bell(np.abs(q), math.pi, .42)]) * st(446, 462, py) - .10 * bell(py, 516, 7) * st(.3, 1, np.cos(q)) + .06 * (got["dark"][1] - .5)          # even and sheer, a little lighter down the middle from every side, a soft shade only under the knee
    flower_ = np.sin(q * 11 + np.sin(py * .9)) * np.sin(py * 1.15 + 2 * np.sin(q * 5)); band = st(-.5, .5, py - lace_row(q)) * st(451, 450, py); skin_ = inks("skin", .58 - .16 * st(.55, .95, np.abs(np.sin(q))) * st(425, 400, py) - .16 * st(398, 388, py)); out = inks("stocking", t); laced = inks("lace", .40 + .30 * st(.1, .5, flower_) - .15 * st(-.2, -.9, np.cos(q)))
    out = out * (1 - band[..., None]) + laced * band[..., None]; over = st(.5, -.5, py - lace_row(q)); out = out * (1 - over[..., None]) + skin_ * over[..., None]; return drawn_over(drawn_over(out, .8 * st(1.1, .5, np.abs(py - lace_row(q))), "2b1f20"), .7 * st(1.2, .5, np.abs(py - 450.5)), "2b1f20")
def paint_shorts():
    """Lace on dark cloth: darker and lighter flowers, a border of bows along the hem. It is solid cloth, nothing shines through."""
    a, b = across("shorts"); return lace_(a * .66, b * .33, np.abs(np.sin(5 * (math.tau * a - math.pi))) ** .85, st(.20, -.20, np.sin(math.tau * a - math.pi)) * st(.33, .30, b))
def lace_(x, y, bow, inner):
    """Flower lace on solid cloth. x, y in metres, bow: the bows of the hem (0 to 1). Above: small flowers, leaves and fine tendrils, little darker than the cloth. Below: a broad dark border that follows the bows, with a light line, a row of blossoms and a dark edge. inner: the inside of the thigh, where the shorts are plain cloth down to the hem: a dark border there looked like a second garment when seen from below."""
    far = .030; high = far * .84; row_ = np.floor(y / high); u = ((x / far + .5 * (row_ % 2)) % 1 - .5) * far; v = y - (row_ + .5) * high; r, t = np.hypot(u, v), np.arctan2(v, u) + row_; rim = .0070 * (.64 + .36 * np.abs(np.cos(2.5 * t))); petal = np.maximum(st(.0009, .0003, np.abs(r - rim)), np.maximum(.30 * (r < rim), st(.0019, .0013, r))); net = .5 + .5 * np.sin((x + y) * 2400) * np.sin((x - y) * 2400)
    u2 = ((x / far + .5 * (row_ % 2) + .5) % 1 - .5) * far; leaf = st(1.1, .8, np.hypot((u2 + v * .5) / .0048, (v - u2 * .3) / .0015)); tendril = st(.0008, .0003, np.abs(v - .0042 * np.sin(math.tau * x / far))) * (r > rim * 1.1); field = np.maximum(np.maximum(petal, leaf), .7 * tendril)
    h = y - .006 * (bow - 1); top = .0330 + .0050 * np.abs(np.sin(x * 165)); inside = st(top + .0004, top - .0004, h); q = ((x / .0190) % 1 - .5) * .0190; z = h - .0185; r2, t2 = np.hypot(q, z), np.arctan2(z, q); rim2 = .0058 * (.62 + .38 * np.abs(np.cos(2.5 * t2))); drawn_ = np.maximum(st(.0008, .0003, np.abs(r2 - rim2)), st(.0015, .0009, r2)); stem_ = st(.0008, .0003, np.abs(z + .0030 * np.cos(math.tau * x / .0190))) * (r2 > rim2)
    edge = np.maximum(st(.0009, .0004, np.abs(h - top)), st(.0045, .0030, h)); small = .5 + .5 * np.sin(x * 620) * np.sin(h * 620); light_ = st(.0008, .0003, np.abs(h - .0072)); body = .80 - .06 * net - .46 * field
    band = .12 - .05 * small + .42 * np.maximum(drawn_, .8 * stem_) + .26 * light_; return inks("lace", np.clip(np.where(edge > .5, .02, body * (1 - inside) + band * inside) * (1 - inner) + inner * (.74 - .05 * net - .16 * (h < .003)), 0, 1))
def on_boot(a, v): return spot_in("boot", (turned(a) + math.pi) / math.tau, v)
def paint_boot():
    a, b = across("boot"); q = math.tau * a - math.pi; v = np.clip((b - .5) * 2, 0, 1); P, N = places(lambda p, t: shaft(1, Zy(673) + (Zy(588) - Zy(673)) * t, math.tau * p - math.pi), a, v, 65, 49, lambda x, y, z: (.062, .028, z)); py = 718 - P[..., 2] / PX; top = np.interp(np.abs(q), (0, .36), (590 + .040 / PX, 590)); got = taken(P, N, ("red", "gold"), dict(red=(1, .50), gold=(0, .5)), ("front", "left", "back"), 3, .15, dict(front=lambda p: st(638, 646, py) + st(607, 600, py) + st(.35, .55, np.abs(q)), left=lambda p: 1 - st(604, 607, py) * st(646, 642, py) * st(1.7, 1.3, np.abs(q)))); deep_ = (py - top) * PX; g = np.maximum(vine(np.abs(q) * .048, deep_ - .0165, .0250, .017, .0007) * st(.07, .14, np.abs(q)), np.maximum(st(2.6, 1.9, np.abs(py - top - .5)), .8 * st(.0016, .0008, np.abs(deep_ - .0290 + .0040 * np.cos(np.abs(q) * 12))))); up = inks("red", got["red"][1]) * (1 - g[..., None]) + inks("gold", np.clip(got["gold"][1], .5, .8)) * g[..., None]
    saw = lambda u: 2 * np.abs((u % 1) - .5); fold = np.zeros(a.shape); lit_ = np.zeros(a.shape)          # the folds over the ankle as the sheet has them: broad soft shades with one sharp upper edge that runs in a zigzag, and a little light above it
    for row_, high_, turn_, deep__ in ((641, 7.0, .10, .6), (650, 9.0, .58, 1), (661, 6.0, .22, .9)): z_ = row_ + high_ * (saw(q / math.tau * 2 + turn_ + .07 * np.sin(3 * q + row_)) - .5); deep__ = deep__ * (.55 + .45 * np.sin(2 * q + row_ * .9)); far_ = py - z_; fold = np.maximum(fold, deep__ * st(-.5, .5, far_) * st(8, 1.5, far_)); lit_ = np.maximum(lit_, deep__ * st(.3, -.3, far_) * st(-4, -1, far_))
    up = drawn_over(drawn_over(up, .62 * fold, "84202a"), .22 * lit_ * (1 - fold), "d5504a")
    d = -.121 + .193 * np.clip(b * 2.04, 0, 1); cap_ = np.maximum(st(-.001, .001, -.063 + .009 * np.cos(q) - d), st(-.001, .001, d - .030 - .012 * np.cos(q))); seam = st(.0022, .0010, np.abs(d + .063 - .009 * np.cos(q))); low = inks("red", .52 - .30 * st(.1, -.7, np.cos(q)) + .22 * bell(np.cos(q - .5), 1, .12) - .25 * bell(d, -.030, .006) * st(-.2, .6, np.cos(q))) * (1 - cap_[..., None]) + inks("black", .48 - .25 * st(.1, -.7, np.cos(q)) + .5 * bell(q, .35, .28) * bell(d, -.097, .014)) * cap_[..., None]; low = drawn_over(low, .8 * seam, "2a1218"); return np.where((b > .5)[..., None], up, low)
def paint_collar():
    a, b = across("collar"); q = math.tau * a - math.pi; edge = st(.085, .055, 1 - b); leaf = lambda m: .75 * st(.09, .04, np.abs(np.hypot((np.abs(q) - m) / .30, (b - .30) / .62) - .80)) * (np.abs(q) < .8) * (np.abs(q) > .10); return drawn_over(inks("red", .44 + .14 * np.cos(q) - .2 * st(.2, 0, b)), np.maximum(edge, leaf(.34)), "c39c64")
# ---------------------------------------------------------------- ornaments: a small piece of the sheet each, in the colours of the game. left, upper edge, width, height on the sheet; what lies there
STAMP = dict(clasp=(215, 185, 29, 17), chain=(190, 274, 78, 23), knot=(250, 318, 38, 52), rknot=(186, 441, 27, 41), wing=(471, 644, 62, 56), guard=(484, 346, 29, 44), bow=(934, 89, 68, 64), hilt=(1176, 27, 94, 303), blade=(1196, 330, 56, 390))
def on_stamp(name, px, py): x, y, w, h = STAMP[name]; return spot_in(name, (px - x) / w, 1 - (py - y) / h)
def paint_stamp(name):
    a, b = across(name); x, y, w, h = STAMP[name]; px, py = x + w * a, y + h * (1 - b); c = read_sheet(px, py)
    if name in ("rknot",): d_ = np.stack([np.hypot(px - 199 - q, py - 455.5 - r) for q, r in ((7.6, 0), (-7.6, 0), (0, 6.6), (0, -6.6))]).min(0); return inks("cord", .78 - .62 * st(2.6, 1.3, d_) - .25 * np.abs(np.sin(np.arctan2(py - 455.5, px - 199) * 2)) ** 6 + .2 * bell(np.hypot(px - 199, py - 455.5), 0, 2))
    if name == "bow": g = is_gold(c) * (py > 128); t = np.where(is_red(c) > .4, TONES["red"](c), .45); return inks("red", t) * (1 - g[..., None]) + inks("gold", np.full(a.shape, .6)) * g[..., None]
    if name == "hilt":                                   # pommel, grip wound in lozenges, guard with red stones, the root of the blade
        g, r = is_gold(c), is_red(c) * st(.35, .6, (c[..., 0] - c[..., 1]) / 120); dark_ = np.clip(1 - g - r, 0, 1); off = bright_(c) > 200; g = np.where(off, 1, g); dark_ = np.where(off, 0, dark_); grip_ = (py > 84) & (py < 243); loz = np.abs(((py - 88) / 9.0) % 1 - .5) * 2 + np.abs(px - 1222.5) / 7.6; out = inks("gold", np.clip(TONES["gold"](c), .06, 1)) * g[..., None] + inks("red", np.clip(TONES["red"](c) + .1, 0, 1)) * r[..., None] + inks("blade", ramp_(bright_(c), 25, .06, 45, .40, 60, .56, 80, .8)) * dark_[..., None]
        return np.where((grip_ & (np.abs(px - 1222.5) < 12))[..., None], inks("blade", .22 + .34 * st(.95, .70, loz) - .2 * st(.45, .2, loz) * 0 - .25 * st(.10, .03, np.abs(loz - .98))), out / np.maximum(1e-3, (g + r + dark_))[..., None])
    if name == "blade":
        x0, x1 = blade_edge(py); f = (px - x0) / (x1 - x0); r = is_red(c) * st(512, 508, py); steel = .40 + .10 * st(.22, .26, f) - .22 * st(.86, .90, f) + .45 * st(.035, .012, np.abs(f - .80)) + .30 * st(.10, .02, f) + .10 * np.sin(py * .035); steel = steel + .16 * bell((px - 1223) * .9 + (py - 640) * .45, 0, 9); return inks("blade", np.clip(steel, 0, 1)) * (1 - r[..., None]) + inks("red", TONES["red"](c)) * r[..., None]
    if name == "clasp":          # the clasp at the collar: a rim, a small flower in the middle and two scrolls on each side, as far as the sheet lets one see them
        u, v = np.abs(px - 229.5) / 14.0, (py - 193.5) / 7.6; way = lambda q, w: (tapered(q, w, 18), 1); roll = lambda cx, cy, r, g0, k: way([(cx + r * (1 - .78 * t) * math.cos(g0 + k * 5.4 * t), cy + 1.7 * r * (1 - .78 * t) * math.sin(g0 + k * 5.4 * t)) for t in np.linspace(0, 1, 11)], .030)
        lines = [roll(.36, -.18, .17, 2.6, 1), roll(.66, .10, .17, 3.6, -1), roll(.34, .42, .12, 1.2, -1), way([(0, -.62), (.12, -.30), (.0, .0)], .030), way([(0, .62), (.13, .30), (.0, .0)], .030), way([(.50, -.55), (.72, -.42), (.88, -.10)], .026), way([(.50, .66), (.74, .50), (.90, .16)], .026)]
        cut = strokes(lines, u, v)[0]; lit = strokes(lines, u, v - .09)[0] * (1 - cut); return inks("gold", np.clip(.60 - .52 * cut + .26 * lit - .10 * v, .04, 1))
    near = is_gold(c); t = TONES["gold"](c); dark_ = st(95, 70, bright_(c)); return inks("gold", np.clip(1.25 * np.where(bright_(c) > 225, .62, np.where(near + dark_ > .3, t, .45)) - .10, 0, 1))
BLADE = [(330, 1205.5, 1239), (360, 1206, 1238.5), (400, 1207.5, 1237.3), (440, 1208.6, 1236.6), (480, 1209.4, 1236.2), (520, 1210, 1236.2), (560, 1211, 1236.8), (600, 1213, 1238), (630, 1215.2, 1239.8), (655, 1218, 1241.5), (675, 1221.6, 1243), (690, 1226, 1244), (702, 1232, 1245), (712, 1239.5, 1246), (718, 1246.3, 1246.7)]
def blade_edge(py): r = [q[0] for q in BLADE]; return np.interp(py, r, [q[1] for q in BLADE]), np.interp(py, r, [q[2] for q in BLADE])

# ---------------------------------------------------------------- hair
def fine_hair(x): return .030 * np.sin(x / .0013) + .040 * np.sin(x / .0031 + 1) + .03 * np.sin(x / .0072 + 2)          # x in metres across the strands
def on_crown_(az, el): lo = low_edge(az); return spot_in("crown", (az + 180) / 360, (el - lo) / (90 - lo))
def paint_crown():
    a, b = across("crown"); f = lambda p, q: (lambda az: crown(az, low_edge(az) + (90 - low_edge(az)) * q))(360 * p - 180); P, N = places(f, a, b, 145, 65, lambda x, y, z: tuple(CROWN)); t = taken(P, N, ("hair",), dict(hair=(1, .50)), ("front", "left", "right", "back"), 4, .12)["hair"][1]; up = st(.75, .97, N[..., 2]); az = a * 360 - 180
    part = st(.0030, .0012, np.abs(P[..., 0] - .002)) * (P[..., 1] < -.02) * st(.5, .8, N[..., 2]); t = t * (1 - up) + .52 * up
    d_ = np.array((BUN - CROWN)) * (1, 1, .9); d_ = d_ / np.linalg.norm(d_); r_ = P - CROWN; e1 = np.cross(d_, (1., 0, 0)); e1 /= np.linalg.norm(e1); e2 = np.cross(d_, e1); turn_ = np.arctan2(r_ @ e2, r_ @ e1); near_ = (r_ @ d_) / np.linalg.norm(r_, axis=-1); seam_ = np.zeros(a.shape)          # the hair combed back to the bun: all lines run towards it
    for k in range(15): seam_ = np.maximum(seam_, st(.030, .008, np.abs(turned(turn_ - math.tau * (k + .35 * math.sin(k * 2.7)) / 15 - .05 * np.sin(6 * near_ + k)))) * (.45 + .55 * ((k * 7) % 5) / 4) * st(-.35 + .1 * (k % 3), .15, near_))
    sleek = .50 + .05 * np.sin(turn_ * 31) + .04 * np.sin(turn_ * 67 + 1) + .15 * bell(near_, .34 + .07 * np.sin(turn_ * 9), .035 + .02 * np.sin(turn_ * 5) ** 2) * st(.62, .95, .5 + .5 * np.sin(turn_ * 23 + 1)) - .42 * seam_; t = .2 * t + .8 * sleek
    x_, y_ = (P[..., 0] / PX + 44.5) * 12, (653 - P[..., 2] / PX) * 12; bows = strokes([(tapered([(532, 160), (495, 118), (430, 92), (350, 110), (270, 190), (200, 300)], 7, 24), .8), (tapered([(540, 160), (580, 112), (650, 100), (740, 140), (830, 230), (890, 330)], 7, 24), .8), (tapered([(505, 185), (460, 142), (400, 150), (340, 205), (290, 300)], 17, 24), 1), (tapered([(560, 180), (610, 148), (670, 165), (730, 225), (790, 320)], 17, 24), 1)], x_, y_, (P[..., 1] < -.03) * 1.)[0]; t = t - .17 * bows
    return inks("hair", .05 + t + fine_hair(az * .0016 * np.sqrt(np.clip(1 - N[..., 2] ** 2, .1, 1))) * .9 - .35 * part)
def on_mane_(u, z): return spot_in("mane", (u + 1) / 2, (z - 1.020) / .410)
def paint_mane():
    a, b = across("mane"); P, N = places(lambda p, q: mane(2 * p - 1, 1.020 + .410 * q), a, b, 97, 65, lambda x, y, z: (0, .03, z)); t = taken(P, N, ("hair",), dict(hair=(1, .48)), ("left", "right", "back"), 3, .15)["hair"][1]; 
    x, y = 2 * a - 1, 1 - b; seams = np.zeros(a.shape); light = np.zeros(a.shape)          # the seams between the broad waves are painted: long soft S lines that grow towards the ends
    for k in range(11):
        m = -.92 + .184 * k; line_ = m + (.026 + .060 * y) * np.sin(math.tau * (.9 * y + .17 * k)) * (1 if k % 2 else -1); d = x - line_; begin = .10 + .22 * ((k * 5) % 4) / 3; seams = np.maximum(seams, st(begin, begin + .25, y) * (st(.014, .004, np.abs(d)) + .36 * st(.075, .0, d) * (d > 0))); light = np.maximum(light, bell(d, -.045, .030) * st(begin, begin + .3, y))
    shine = bell(y, .50 + .025 * np.sin(x * 17) + .02 * np.sin(x * 41), .050) * st(.1, .7, .5 + .5 * np.sin(x * 29 + 2 * np.sin(x * 7)))
    return inks("hair", .55 * t + .24 + .5 * fine_hair(x * .26) - .80 * np.minimum(1, seams) + .14 * light + .46 * shine)
PLAITS = 8                                              # so many crossings the field of the plait holds, one above the other
def lobe(p, q): return (q - .5 * (p > 0) - .85 * (1 - np.abs(p)) ** 1.15) % 1          # how far along its lobe a place of a plait is. p: across (-1 to 1), q: along, in crossings
def paint_braid():
    a, b = across("braid"); p, q = 2 * a - 1, b * PLAITS; m = .17 * np.sin(math.tau * (q + .10)); d = p - m; p_ = np.where(d > 0, d / (1 - m), d / (1 + m)); f = lobe(p_, q); w = np.abs(p_); edge = np.minimum(f, 1 - f)
    dark = np.maximum(np.maximum(st(.115, .050, edge), st(.085, .03, w)), .7 * st(.93, 1, np.abs(p))); fine = .25 * st(.05, .02, np.abs(f - .36)) * st(.15, .3, w) * st(.95, .7, w) + .18 * st(.05, .02, np.abs(f - .64)) * st(.2, .35, w)
    return drawn_over(inks("hair", .58 - .40 * st(.55, 1, f) - .20 * st(.22, .0, f) + .34 * bell(f, .30, .13) * bell(w, .55, .26) - fine), .9 * dark, "1e1417")
def paint_piece(i):
    a, b = across(f"piece{i}"); g = np.array(piece_grid(i, 33, 17)); x, y, z = (larger(g[..., k], a, b) for k in range(3)); wide = larger(np.linalg.norm(g[:, -1] - g[:, 0], axis=-1)[:, None].repeat(2, 1), a, b); c = read_sheet(229.5 + x / PX, 718 - z / PX); m_ = is_hair(c); t = np.where(m_ > .5, TONES["hair"](c), .48) - .30 * np.maximum(st(.030, .008, np.abs(a - .36 - .05 * b)), st(.030, .008, np.abs(a - .69 - .03 * np.sin(5 * b)))) * st(.25, .6, b); rim = st(.0016, .0006, np.minimum(a, 1 - a) * wide) * st(.10, .30, b)
    gx, gy = (x / PX + 44.5) * 12, (653 - z / PX) * 12; shine = bell(gy, 415 + .00016 * (gx - 540) ** 2 + 22 * np.sin(gx * .085) + 9 * np.sin(gx * .21), 30) * st(.05, .6, .5 + .5 * np.sin(gx * .031 + 2)); m_ = .30 + .11 * (i % 3); seam = np.maximum(st(.022, .006, np.abs(a - m_ - .06 * np.sin(3 * b + i))) * st(.95, .55, b) * st(.03, .25, b), .7 * st(.018, .006, np.abs(a - m_ - .30 + .05 * np.sin(4 * b))) * st(.75, .35, b)) * (wide > .008)
    return inks("hair", .58 + .30 * shine - .42 * seam - .16 * st(1000, 560, gy) * st(.55, .95, b) + .6 * fine_hair(a * wide) - .30 * rim - .10 * st(.30, 0, a) * st(.9, .5, b))          # drawn, no longer taken from the sheet: its lines fell beside the edges of the locks
def paint_lock(seed):
    """A strand seen from its broad side: lines that run along it, lighter in the middle."""
    a, b = across("sidelock"); t = .52 + .16 * bell(a, .42, .22) - .16 * b; d = np.zeros(a.shape)
    for k in range(5): m = .12 + .19 * k + .03 * np.sin(4 * b + k + seed); d = np.maximum(d, st(.030, .010, np.abs(a - m)) * st(.02, .2, b) * st(1, .7, b) * (.4 + .3 * ((k + seed) % 2)))
    return inks("hair", t - .55 * d + .24 * bell(b, .30, .05) * st(.2, .6, np.sin(23 * a + seed)) + .5 * fine_hair(a * .03))
def paint_bun():
    """The knot of hair: strands wind round it in a spiral."""
    a, b = across("bun"); q = math.tau * a; r = 1 - b; s_ = np.sin(2 * q + 15 * r); return inks("hair", .52 + .14 * s_ - .22 * st(.72, .97, np.sin(6 * q + 45 * r + .8 * np.sin(3 * q))) - .55 * st(.88, 1.0, np.sin(2 * q + 15 * r + 1.5)) + .22 * st(.80, .97, np.sin(2 * q + 15 * r - 1.1)) * bell(b, .6, .3) - .25 * st(.25, .0, b))

def drawing():
    """The whole picture without the plain fields, row 0 at the bottom."""
    out = np.ones((WIDE_, WIDE_, 3)); made = dict(coat=paint_coat, apron=paint_apron, blouse=paint_blouse, sash=paint_sash, cape=paint_cape, sleeve=paint_sleeve, cuff=paint_cuff, plate=paint_plate, leg=paint_leg, shorts=paint_shorts, boot=paint_boot, collar=paint_collar, crown=paint_crown, mane=paint_mane, braid=paint_braid, bun=paint_bun, lining=paint_lining, sidelock=lambda: paint_lock(1), longlock=lambda: paint_lock(2), **{f"piece{i}": (lambda i=i: paint_piece(i)) for i in range(len(PIECES))}, **{n: (lambda n=n: paint_stamp(n)) for n in STAMP})
    for n, f in made.items(): x, y, w, h = FIELD[n]; out[y:y + h, x:x + w] = f()
    return np.clip(out, 0, 1)
