"""amarante_paint.py: Amarante's picture (palette.png, 2048 wide). The lower left corner holds the plain fields of all colours; everything else is painted. Folds, gold vines, engraving and strands of hair are taken from the owner's sheet: every painted place knows where it lies on her body, looks up the views of the sheet that show it from the front, and takes from there how light it is and whether gold lies on it. The colours themselves are those of amarante_shape.py, so that nothing of the sheet's paper or outlines gets onto her. So no thin tubes are needed, which the outline of the game would turn into black bars.
Run by make_amarante.py after amarante_shape.py. Row 0 of every field is its lower edge in the picture."""
WIDE_ = 2048; CELL = 64          # one plain field
FIELD = dict(coat=(0, 1280, 1280, 768), hilt=(1280, 1280, 256, 768), blade=(1536, 1280, 128, 768), apron=(1664, 1648, 384, 400), plate=(1664, 1280, 384, 368), blouse=(0, 896, 1024, 384), crown=(1024, 896, 1024, 384), mane=(1024, 384, 1024, 512), sash=(0, 768, 1024, 128), cape=(0, 512, 512, 256), sleeve=(512, 512, 512, 256), cuff=(512, 384, 512, 128), leg=(256, 0, 256, 512), boot=(0, 256, 256, 256), braid=(512, 128, 128, 256),
             piece0=(640, 128, 128, 256), piece1=(768, 128, 128, 256), piece2=(896, 128, 128, 256), piece3=(1024, 128, 128, 256), sidelock=(1152, 256, 128, 128), longlock=(1152, 128, 128, 128), shorts=(512, 0, 512, 128), collar=(1280, 0, 384, 64),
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
def paint_coat():
    """Each half of the tail from two views: the front half as the right view shows it, where no arm hangs before it, the rear half from behind."""
    a, b = across("coat"); P, N = places(coat_at, a, b, 129, 65); w = np.where(a < .5, 2 * a, 2 - 2 * a); py = 718 - P[..., 2] / PX; fold = .5 + .5 * np.cos(math.tau * 2.6 * w + .9); prior = .56 - .26 * (1 - fold) ** 2 * st(.9, .2, b)
    g = P[:, :, :2]; far = np.concatenate([np.zeros((a.shape[0], 1)), np.cumsum(np.linalg.norm(np.diff(g, axis=1), axis=2), 1)], 1); half = far[:, a.shape[1] // 2][:, None]; fore = np.where(a < .5, far, far[:, -1:] - far); rear = np.abs(half - far)
    c1, c2 = read_sheet(711 - P[..., 1] / PX, py), read_sheet(968 + np.abs(P[..., 0]) / PX * np.where(py > 400, -1, 1), py); k = st(.56, .46, w); share = gold = light = 0
    for c, q in ((c1, k), (c2, 1 - k)): r, g_w = is_red(c) * q, is_gold(c) * q; share = share + r + g_w; gold = gold + g_w; light = light + r * TONES["red"](c)
    gold = gold / (share + .12) * st(.62, .50, b) * (b > .012); red = (light + .15 * prior) / (share - gold * (share + .12) + .15 + 1e-6); knot_ = is_gold(c2) * (w > .9) * st(390, 384, py)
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
    return drawn_over(inks("red", got["red"][1] - .35 * dark), lines, "c39c64")
def paint_round(field, f, kinds, prior, centre, views=("front", "left", "back"), sharp=4, na=65, nb=33, **more): a, b = across(field); P, N = places(f, a, b, na, nb, centre); return taken(P, N, kinds, {k: (p[0], p[1](a, b) if callable(p[1]) else p[1]) for k, p in prior.items()}, views, sharp, **more)
def arm_axis(x, y, z): d = (x - SHOULDER[0]) * math.cos(LOWERED) - (z - SHOULDER[2]) * math.sin(LOWERED); return hanging_arm(d, 0, .022)
def paint_cape():
    a, b = across("cape"); got = paint_round("cape", lambda p, q: cape(math.tau * p, 1 - q), ("red", "gold"), dict(red=(1, lambda a, b: .54 - .20 * (.5 + .5 * np.cos(math.tau * 6 * a + 3.6)) ** 2), gold=(0, .5)), arm_axis, where=dict(front=lambda p: st(.00, .03, .30 - p[..., 0]) * 0 + 1)); g = st(.30, .62, got["gold"][0]) * st(.40, .34, b); edge = st(.045, .032, np.abs(b - .038)); g = np.maximum(g, edge)
    return inks("red", got["red"][1] - .10 * st(.5, .9, b)) * (1 - g[..., None]) + inks("gold", np.clip(got["gold"][1], .45, .75)) * g[..., None]
def paint_sleeve():
    return inks("white", paint_round("sleeve", lambda p, q: round_arm(SLEEVE, .325 - .24 * q, math.tau * p), ("white",), dict(white=(1, lambda a, b: .60 - .20 * np.cos(math.tau * (a + .5)) * .5 - .25 * st(.12, .0, b) * (.5 + .5 * np.cos(math.tau * 9 * a)))), arm_axis, much=.3)["white"][1])
def paint_cuff():
    a, b = across("cuff"); got = paint_round("cuff", lambda p, q: cuff(math.tau * p, 1 - q), ("red", "gold"), dict(red=(1, .5), gold=(0, .5)), arm_axis); g = np.maximum(st(.55, .86, got["gold"][0]) * st(.95, .88, b) * st(.10, .18, b), st(.03, .02, np.abs(b - .955))); return inks("red", got["red"][1]) * (1 - g[..., None]) + inks("gold", np.clip(got["gold"][1], .45, .8)) * g[..., None]
def paint_plate():
    a, b = across("plate"); P, N = places(lambda p, q: plate(2 * p - 1, 1 - q), a, b, 49, 49, lambda x, y, z: (.085, .026, 1.16)); got = taken(P, N, ("gold",), dict(gold=(1, .5)), ("left", "front", "back"), 3, .08); lum = got["gold"][1]; rim = np.maximum(st(.965, .975, 2 * np.abs(a - .5)), np.maximum(st(.035, .020, b), st(.975, .985, b))); return inks("gold", np.clip(1.7 * lum - .36, 0, 1) + .25 * rim - .55 * np.maximum(bell(1 - b, .17 + .05 * np.abs(2 * a - 1), .014), .8 * bell(1 - b, .84, .012)) + .30 * bell(1 - b, .115 + .05 * np.abs(2 * a - 1), .030))

# ---------------------------------------------------------------- legs, shorts and boots
LZ0, LZ1 = .270, .815
def on_leg(a, z): return spot_in("leg", (turned(a) + math.pi) / math.tau, (z - LZ0) / (LZ1 - LZ0))
def lace_row(a): return 431.5 + 2.2 * np.abs(np.sin(6.5 * a))          # the upper edge of the stocking, in bows
def paint_leg():
    a, b = across("leg"); P, N = places(lambda p, q: limb(1, LZ0 + (LZ1 - LZ0) * q, math.tau * p - math.pi), a, b, 65, 97, lambda x, y, z: (.070, .004, z)); q = math.tau * a - math.pi; py = 718 - P[..., 2] / PX; got = taken(P, N, ("dark",), dict(dark=(1, .50 + .28 * bell(np.cos(q - .35), 1, .35) - .24 * st(-.2, -.9, np.cos(q)))), ("front", "left", "back"), 3, .30, dict(front=lambda p: st(482, 488, py) + st(445, 440, py), left=lambda p: 1.)); t = got["dark"][1]
    flower_ = np.sin(q * 11 + np.sin(py * .9)) * np.sin(py * 1.15 + 2 * np.sin(q * 5)); band = st(-.5, .5, py - lace_row(q)) * st(451, 450, py); skin_ = inks("skin", .58 - .16 * st(.55, .95, np.abs(np.sin(q))) * st(425, 400, py) - .16 * st(398, 388, py)); out = inks("stocking", t); laced = inks("lace", .40 + .30 * st(.1, .5, flower_) - .15 * st(-.2, -.9, np.cos(q)))
    out = out * (1 - band[..., None]) + laced * band[..., None]; over = st(.5, -.5, py - lace_row(q)); out = out * (1 - over[..., None]) + skin_ * over[..., None]; return drawn_over(drawn_over(out, .8 * st(1.1, .5, np.abs(py - lace_row(q))), "2b1f20"), .7 * st(1.2, .5, np.abs(py - 450.5)), "2b1f20")
def paint_shorts():
    """Lace on dark cloth: darker and lighter flowers, a border of bows along the hem. It is solid cloth, nothing shines through."""
    a, b = across("shorts"); x, y = a * 20, b * 5.0; r = np.hypot((x % 2) - 1, ((y + (np.floor(x / 2) % 2)) % 2) - 1); t = np.arctan2(((y + (np.floor(x / 2) % 2)) % 2) - 1, (x % 2) - 1); petal = st(.10, -.04, np.abs(r - .52 - .20 * np.cos(5 * t))) + st(.16, .08, r); net = .5 + .5 * np.sin(9.5 * x) * np.sin(9.5 * y); hem_ = st(.05, .03, np.abs(b - .13 - .04 * np.abs(np.sin(math.pi * x)))) + st(.03, .02, np.abs(b - .22)); return inks("lace", np.clip(.80 - .16 * net - .50 * np.minimum(1, petal) - .45 * hem_, 0, 1))
def on_boot(a, v): return spot_in("boot", (turned(a) + math.pi) / math.tau, v)
def paint_boot():
    a, b = across("boot"); q = math.tau * a - math.pi; v = np.clip((b - .5) * 2, 0, 1); P, N = places(lambda p, t: shaft(1, Zy(673) + (Zy(588) - Zy(673)) * t, math.tau * p - math.pi), a, v, 65, 49, lambda x, y, z: (.062, .028, z)); py = 718 - P[..., 2] / PX; top = np.interp(np.abs(q), (0, .36), (590 + .040 / PX, 590)); got = taken(P, N, ("red", "gold"), dict(red=(1, .50), gold=(0, .5)), ("front", "left", "back"), 3, .15, dict(front=lambda p: st(638, 646, py) + st(607, 600, py) + st(.35, .55, np.abs(q)), left=lambda p: 1 - st(604, 607, py) * st(646, 642, py) * st(1.7, 1.3, np.abs(q)))); g = np.maximum(st(.30, .66, got["gold"][0]) * st(612, 604, py), st(2.6, 1.9, np.abs(py - top - .5))); up = inks("red", got["red"][1]) * (1 - g[..., None]) + inks("gold", np.clip(got["gold"][1], .5, .8)) * g[..., None]
    d = -.121 + .193 * np.clip(b * 2.04, 0, 1); cap_ = np.maximum(st(-.001, .001, -.074 + .012 * np.cos(q) - d), st(-.001, .001, d - .030 - .012 * np.cos(q))); seam = st(.0022, .0010, np.abs(d + .074 - .012 * np.cos(q))); low = inks("red", .52 - .30 * st(.1, -.7, np.cos(q)) + .22 * bell(np.cos(q - .5), 1, .12) - .25 * bell(d, -.030, .006) * st(-.2, .6, np.cos(q))) * (1 - cap_[..., None]) + inks("black", .48 - .25 * st(.1, -.7, np.cos(q)) + .5 * bell(q, .35, .28) * bell(d, -.097, .014)) * cap_[..., None]; low = drawn_over(low, .8 * seam, "2a1218"); return np.where((b > .5)[..., None], up, low)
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
    near = is_gold(c); t = TONES["gold"](c); dark_ = st(95, 70, bright_(c)); return inks("gold", np.clip(1.25 * np.where(bright_(c) > 225, .62, np.where(near + dark_ > .3, t, .45)) - .10, 0, 1))
BLADE = [(330, 1205.5, 1239), (360, 1206, 1238.5), (400, 1207.5, 1237.3), (440, 1208.6, 1236.6), (480, 1209.4, 1236.2), (520, 1210, 1236.2), (560, 1211, 1236.8), (600, 1213, 1238), (630, 1215.2, 1239.8), (655, 1218, 1241.5), (675, 1221.6, 1243), (690, 1226, 1244), (702, 1232, 1245), (712, 1239.5, 1246), (718, 1246.3, 1246.7)]
def blade_edge(py): r = [q[0] for q in BLADE]; return np.interp(py, r, [q[1] for q in BLADE]), np.interp(py, r, [q[2] for q in BLADE])

# ---------------------------------------------------------------- hair
def fine_hair(x): return .030 * np.sin(x / .0013) + .040 * np.sin(x / .0031 + 1) + .03 * np.sin(x / .0072 + 2)          # x in metres across the strands
def on_crown_(az, el): lo = low_edge(az); return spot_in("crown", (az + 180) / 360, (el - lo) / (90 - lo))
def paint_crown():
    a, b = across("crown"); f = lambda p, q: (lambda az: crown(az, low_edge(az) + (90 - low_edge(az)) * q))(360 * p - 180); P, N = places(f, a, b, 145, 65, lambda x, y, z: tuple(CROWN)); t = taken(P, N, ("hair",), dict(hair=(1, .50)), ("front", "left", "right", "back"), 4, .12)["hair"][1]; up = st(.75, .97, N[..., 2]); az = a * 360 - 180
    part = st(.0030, .0012, np.abs(P[..., 0] - .002)) * (P[..., 1] < -.02) * st(.5, .8, N[..., 2]); t = t * (1 - up) + .52 * up; return inks("hair", t + fine_hair(az * .0016 * np.sqrt(np.clip(1 - N[..., 2] ** 2, .1, 1))) * .9 - .35 * part)
def on_mane_(u, z): return spot_in("mane", (u + 1) / 2, (z - 1.020) / .410)
def paint_mane():
    a, b = across("mane"); P, N = places(lambda p, q: mane(2 * p - 1, 1.020 + .410 * q), a, b, 97, 65, lambda x, y, z: (0, .03, z)); t = taken(P, N, ("hair",), dict(hair=(1, .48)), ("left", "right", "back"), 3, .15)["hair"][1]; return inks("hair", t + .7 * fine_hair((2 * a - 1) * .26))
PLAITS = 8                                              # so many crossings the field of the plait holds, one above the other
def lobe(p, q): return (q - .5 * (p > 0) - .85 * (1 - np.abs(p)) ** 1.15) % 1          # how far along its lobe a place of a plait is. p: across (-1 to 1), q: along, in crossings
def paint_braid():
    a, b = across("braid"); p, q = 2 * a - 1, b * PLAITS; m = .17 * np.sin(math.tau * (q + .10)); d = p - m; p_ = np.where(d > 0, d / (1 - m), d / (1 + m)); f = lobe(p_, q); w = np.abs(p_); edge = np.minimum(f, 1 - f)
    dark = np.maximum(np.maximum(st(.115, .050, edge), st(.085, .03, w)), .7 * st(.93, 1, np.abs(p))); fine = .25 * st(.05, .02, np.abs(f - .36)) * st(.15, .3, w) * st(.95, .7, w) + .18 * st(.05, .02, np.abs(f - .64)) * st(.2, .35, w)
    return drawn_over(inks("hair", .58 - .40 * st(.55, 1, f) - .20 * st(.22, .0, f) + .34 * bell(f, .30, .13) * bell(w, .55, .26) - fine), .9 * dark, "1e1417")
def paint_piece(i):
    a, b = across(f"piece{i}"); g = np.array(piece_grid(i, 33, 17)); x, y, z = (larger(g[..., k], a, b) for k in range(3)); wide = larger(np.linalg.norm(g[:, -1] - g[:, 0], axis=-1)[:, None].repeat(2, 1), a, b); c = read_sheet(229.5 + x / PX, 718 - z / PX); m_ = is_hair(c); t = np.where(m_ > .5, TONES["hair"](c), .48) - .30 * np.maximum(st(.030, .008, np.abs(a - .36 - .05 * b)), st(.030, .008, np.abs(a - .69 - .03 * np.sin(5 * b)))) * st(.25, .6, b); rim = st(.0016, .0006, np.minimum(a, 1 - a) * wide) * st(.10, .30, b)
    return inks("hair", t + fine_hair(a * wide) - .22 * rim)
def paint_lock(seed):
    """A strand seen from its broad side: lines that run along it, lighter in the middle."""
    a, b = across("sidelock"); t = .52 + .16 * bell(a, .42, .22) - .16 * b; d = np.zeros(a.shape)
    for k in range(5): m = .12 + .19 * k + .03 * np.sin(4 * b + k + seed); d = np.maximum(d, st(.030, .010, np.abs(a - m)) * st(.02, .2, b) * st(1, .7, b) * (.4 + .3 * ((k + seed) % 2)))
    return inks("hair", t - .55 * d + .24 * bell(b, .30, .05) * st(.2, .6, np.sin(23 * a + seed)) + .5 * fine_hair(a * .03))
def paint_bun():
    """The knot of hair: strands wind round it in a spiral."""
    a, b = across("bun"); q = math.tau * a; r = 1 - b; s_ = np.sin(2 * q + 15 * r); return inks("hair", .50 + .16 * s_ - .38 * st(.93, 1.0, np.sin(2 * q + 15 * r + 1.5)) + .22 * st(.80, .97, np.sin(2 * q + 15 * r - 1.1)) * bell(b, .6, .3) - .25 * st(.25, .0, b))

def drawing():
    """The whole picture without the plain fields, row 0 at the bottom."""
    out = np.ones((WIDE_, WIDE_, 3)); made = dict(coat=paint_coat, apron=paint_apron, blouse=paint_blouse, sash=paint_sash, cape=paint_cape, sleeve=paint_sleeve, cuff=paint_cuff, plate=paint_plate, leg=paint_leg, shorts=paint_shorts, boot=paint_boot, collar=paint_collar, crown=paint_crown, mane=paint_mane, braid=paint_braid, bun=paint_bun, sidelock=lambda: paint_lock(1), longlock=lambda: paint_lock(2), **{f"piece{i}": (lambda i=i: paint_piece(i)) for i in range(4)}, **{n: (lambda n=n: paint_stamp(n)) for n in STAMP})
    for n, f in made.items(): x, y, w, h = FIELD[n]; out[y:y + h, x:x + w] = f()
    return np.clip(out, 0, 1)
