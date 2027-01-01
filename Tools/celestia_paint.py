"""celestia_paint.py: Celestia's picture (palette.png, 2048 wide). The lower left corner holds the plain fields of all colours; the rest is painted: skirt, streamers, cape, top with its narrow V, sleeves, all engraved gold, lace, crown and hair. So folds, ornament and strands stay sharp however few corners the mesh has, and no thin tubes are needed, which the outline of the game would turn into black bars.
Run by make_celestia.py after celestia_shape.py. Row 0 of every field is its lower edge in the picture. The way of painting comes from solenne_paint.py."""
WIDE_ = 2048; CELL = 64          # one plain field
FIELD = dict(skirt=(0, 1408, 2048, 640), skirtin=(0, 1248, 2048, 160), tiara=(0, 1152, 256, 96), medal=(256, 1152, 96, 96), rosette=(352, 1152, 96, 96), streamin=(1536, 1152, 512, 96), plate=(448, 1152, 192, 96), lace=(640, 1152, 640, 96), loop=(1280, 1152, 256, 96), stream=(0, 1024, 1024, 128), sleeve=(1024, 896, 512, 256), bow=(1536, 896, 512, 256),
             corset=(0, 768, 1024, 256), cape=(1024, 512, 1024, 384), crown=(0, 512, 1024, 256), guard=(0, 384, 256, 128), collar=(0, 256, 256, 128), swoop=(256, 0, 256, 512), wall=(512, 0, 768, 512), strand=(1280, 0, 256, 512), top=(1536, 0, 512, 512))          # left, lower edge, width, height
ROUNDS = dict(sleeve=.03, crown=.03, corset=.03, guard=.03, collar=.03, lace=.03)          # these run once round her: how much of the beginning is painted again behind the end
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

# ---------------------------------------------------------------- the skirt
def on_skirt(u, v): return spot_in("skirt", u / OVERLAP, 1 - v)
def on_lining(u, v): return spot_in("skirtin", u / OVERLAP, 1 - v)
_edge = None
def skirt_edge():
    """For a grid over the skirt: how far every place is from the edge, and where along it (metres from the rear edge above her thigh)."""
    global _edge
    if _edge is None:
        us, vs = np.linspace(0, OVERLAP, 241), np.linspace(1, 0, 81); g = np.array([[skirt(p, z_(p, q)) for p in us] for q in vs]); rim = np.array([skirt(p, z_(p, 1)) for p in np.linspace(0, OVERLAP, 900)] + [skirt(OVERLAP, z_(OVERLAP, q)) for q in np.linspace(1, .25, 30)[1:]]); way = np.r_[0, np.cumsum(np.linalg.norm(np.diff(rim, axis=0), axis=1))]
        d = np.zeros(g.shape[:2]); s = np.zeros(g.shape[:2])
        for i in range(len(vs)): e = np.linalg.norm(g[i][:, None] - rim[None], axis=-1); k = e.argmin(1); d[i] = e.min(1); s[i] = way[k]
        _edge = g, d, s, way
    return _edge
FRONTFOLDS = [([(176, 342, 2), (190, 372, 5), (214, 392, 7), (233, 372, 3)], .50), ([(168, 352, 2), (178, 376, 4), (198, 398, 6), (212, 394, 3)], .34), ([(196, 398, 3), (203, 418, 10), (200, 440, 5)], .46), ([(165, 350, 1), (176, 400, 4), (186, 428, 7), (180, 452, 10)], .28), ([(160, 352, 1), (152, 400, 4), (140, 460, 8), (128, 505, 10)], .30), ([(146, 400, 1), (137, 440, 3), (140, 462, 2)], .55), ([(171, 352, 1), (160, 420, 3), (147, 475, 5)], .24), ([(240, 356, 2), (252, 395, 5), (268, 445, 9)], .34)]
BACKFOLDS = [([(972, 345, 2), (970, 372, 8), (972, 392, 4)], .22), ([(960, 394, 5), (980, 398, 12), (1003, 392, 5)], .40), ([(962, 400, 3), (975, 430, 10), (995, 480, 16), (1010, 520, 14)], .46), ([(985, 400, 2), (1000, 440, 8), (1012, 500, 12), (1018, 545, 9)], .36), ([(1028, 372, 2), (1032, 430, 6), (1046, 500, 10), (1062, 560, 12)], .44), ([(1020, 420, 2), (1030, 470, 6), (1045, 540, 8)], .34), ([(915, 372, 2), (912, 420, 8), (906, 448, 7)], .46), ([(930, 400, 1), (938, 440, 4), (948, 482, 8)], .24)]
SIDEFOLDS = [([(470, 360, 1), (492, 400, 5), (503, 450, 11), (510, 485, 8)], .42), ([(450, 350, 2), (470, 352, 4), (488, 348, 2)], .30), ([(440, 335, 1), (456, 330, 3), (470, 336, 2)], .30), ([(480, 400, 1), (492, 430, 4), (497, 460, 5)], .26)]
HIPFOLDS = [([(168, 334, 1.5), (178, 346, 1.6), (186, 340, 1.0)], .5), ([(148, 352, 1.0), (160, 346, 1.4), (170, 352, 1.0)], .5)]
def on_sheet(x, y, z, view): return (201 + x / PX if view == "front" else 972.5 - x / PX if view == "back" else 464.5 + y / PX), 731 - z / PX
def paint_skirt():
    a, b = across("skirt"); u, v = a * OVERLAP, 1 - b; g, d, s, way = skirt_edge(); x, y, z = (larger(g[..., k], a, b) for k in range(3)); d, s = larger(d, a, b), larger(s, a, b); turn = np.interp(u, np.linspace(0, OVERLAP, 200), [turn_of(q) for q in np.linspace(0, OVERLAP, 200)]); c = np.cos(np.radians(turn)); n = np.sin(np.radians(turn))
    dark = strokes(rounder(FRONTFOLDS + HIPFOLDS), *on_sheet(x, y, z, "front")) * st(.10, .30, c); dark = np.maximum(dark, strokes(rounder(BACKFOLDS), *on_sheet(x, y, z, "back")) * st(.10, .30, -c)); dark = np.maximum(dark, strokes(rounder(SIDEFOLDS), *on_sheet(x, y, z, "side")) * st(.72, .90, n))
    right = [([(px, py, w) for px, py, w in q], m) for q, m in (([(672, 372, 1), (668, 430, 6), (656, 490, 12), (640, 560, 14)], .42), ([(700, 420, 1), (685, 450, 3), (668, 500, 5), (660, 515, 3)], .34), ([(735, 400, 1), (722, 430, 4), (706, 460, 6)], .22), ([(655, 520, 2), (646, 560, 6), (640, 600, 7)], .30))]
    dark = np.maximum(dark, strokes(rounder(right), 704.5 - y / PX, 731 - z / PX) * st(.72, .90, -n))
    fine = .5 + .5 * np.cos(math.tau * (26 * u + .4 * np.sin(math.tau * 4 * u))); up = .93 - 1.05 * dark - .30 * st(.10, .02, v) - .22 * fine ** 4 * st(.14, .03, v) - .10 * st(.75, 1.0, np.abs(x) / .165) * (z > .6)
    warm = .55 * bell(x, -.115, .030) * bell(z, .70, .075) * st(.1, .4, c) + .45 * bell(x, -.060, .018) * bell(z, .75, .06) * st(.1, .4, c) + .35 * bell(np.abs(x), .10, .03) * bell(z, .72, .08) * st(.1, .4, -c)          # the sheet lets the legs shine through a little; here it is only a warmer white, the cloth is solid
    out = inks("white", up); out = out * (1 - .30 * warm[..., None]) + rgb("f6d9cc") * (.30 * warm[..., None]) * np.clip(up + .25, 0, 1)[..., None]
    h = d - .0105; ways = []; total = way[-1]; free = lambda q: q > .05 and q < total - .11
    spots = [(q, k) for q, k in ((.10, .0075), (.20, .0110), (.315, .0105), (.43, .0125), (.545, .0105), (.66, .0125), (.78, .0110), (1.245, .0110), (1.36, .0125), (1.485, .0130), (1.60, .0110), (1.69, .0075)) if k and free(q)]
    for q, k in spots: ways += sprig(q, .001, k, 1 if q < .95 else -1)
    for q in np.arange(.06, total - .10, .030):
        if all(abs(q - p) > 2.6 * k for p, k in spots): ways += [curl(q, .0042, .0036, 1.5, 1 if int(q * 100) % 2 else -1, 1.0, 10)]
    thread = threads(ways, .00115, s, h); tip_ = ((x + .245) ** 2 + (y - .165) ** 2 + (z - .315) ** 2) ** .5          # the spray in the long point, as from her right side
    X, Y = 704.5 - y / PX, 731 - z / PX; spray = [[(631, 556), (633, 572), (640, 592), (649, 612), (655, 624)]] + blossom(637, 580, 6.2, .4) + blossom(645, 600, 6.6, 0) + blossom(632.5, 566, 4.2, 1) + blossom(652, 617, 4.6, .8) + leafy(641, 589, 652, 584) + leafy(639, 590, 629, 597) + leafy(648, 608, 660, 604) + leafy(645, 608, 637, 614) + leafy(632, 561, 630, 551) + leafy(636, 572, 644, 566)
    thread = np.maximum(thread, threads(spray, .72, X, Y) * (n < -.3) * (z < .46) * (d > .012)); out = drawn_over(out, .95 * thread, THREAD)
    lean = np.interp(z, [.800, .840, .900, .940, .978], [404, 403, 399, 397, 396]); beside = np.radians(lean - turn) * .158 * ((z > .828) & (turn > 350)) + 9. * ((z <= .828) | (turn <= 350)); under = (beside < 0); d = np.where(under, 9., np.minimum(d, beside)); out = out * (1 - (.16 * st(-.0005, -.0010, beside) + .22 * st(-.016, -.001, beside) * under)[..., None])          # right of that edge lies the under layer of the wrap
    gold, m, line_ = border(d); return drawn_over(mixed(out, gold, m), line_ * (1 - m), "7c6a60")
def paint_lining():
    a, b = across("skirtin"); u, v = a * OVERLAP, 1 - b; g, d, s, way = skirt_edge(); d = larger(d, a, b); fold = .5 + .5 * np.cos(math.tau * (9 * u + .3 * np.sin(7 * u)))
    gold, m, line_ = border(d); return drawn_over(mixed(inks("lining", .68 - .30 * fold ** 2 * st(.1, .6, v) - .22 * st(.3, 0, v)), gold * .88, m), line_ * (1 - m), "6a5a60")

# ---------------------------------------------------------------- streamers and bow ends: a runs down the cloth, b from its outer edge (1) to its inner one (0)
def on_stream(t, v): return spot_in("stream", v, 1 - t)
def on_streamin(t, v): return spot_in("streamin", v, 1 - t)
def paint_streamin(): return paint_stream("streamin")
def paint_stream(field="stream"):
    """Both sides of a streamer. Inside it is the warm grey of the lining, only its end is white with the ornament, as in the front view."""
    a, b = across(field); v, t = a, 1 - b; ts, vs = np.linspace(0, 1, 17), np.linspace(0, 1, 121); g = np.array([[stream(1, p, q) for q in vs] for p in ts[::-1]]); wide = np.linalg.norm(g[0] - g[-1], axis=-1); w = np.interp(v, vs, wide); end = (1 - v) * SLEN * 1.05; z = 1.205 - SLEN * v; x = larger(g[..., 0], a, b)
    dark = strokes(rounder([([(p0, .2, .0), (p1, .5, w0), (p2, .8, .02)], m) for p0, p1, p2, w0, m in ((.05, .25, .45, .10, .5), (.30, .48, .62, .12, .42), (.55, .66, .76, .10, .30))]), v, t); up = .92 - .95 * dark - .34 * st(.20, .0, v) - .12 * np.cos(math.tau * (1.3 * t + .2)) * st(.15, .4, v)
    inner, outer = (1 - t) * w, t * w; slant = np.minimum(end * .42, 9); d = np.where(z < .93, inner, 9); d = np.minimum(d, np.where(z < .70, outer, 9)); d = np.minimum(d, slant)
    X, Y = 972.5 - x / PX, 731 - z / PX; vine = [[(827, 452), (819, 476), (822, 494), (829, 512), (834, 530)], [(829, 512), (841, 502), (844, 490)], [(846, 522), (841, 508), (843, 494), (839, 484)]] + blossom(824, 498, 6.6, .3) + blossom(831, 512, 5.4, .9) + blossom(818, 484, 4.6, 0) + blossom(821, 470, 3.6, 1) + blossom(825, 458, 2.8, .5) + leafy(826, 491, 833, 478, .34) + leafy(829, 505, 839, 495, .32) + leafy(819, 504, 815, 514, .30) + leafy(832, 519, 829, 535, .26) + leafy(834, 519, 837, 536, .26) + leafy(822, 477, 829, 468, .30)
    base = inks("white", up) if field == "stream" else mixed(inks("lining", up - .06), inks("white", up), st(.66, .76, v)); out = drawn_over(base, .95 * threads(vine, .72, X, Y) * (d > .010), THREAD); gold, m, line_ = border(d, wide=.0085); return drawn_over(mixed(out, gold, m), line_ * (1 - m), "7c6a60")
def on_bow(t, v): return spot_in("bow", v, 1 - t)
def paint_bow():
    a, b = across("bow"); v, t = a, 1 - b; X = np.zeros(a.shape); g = np.array([[bow_end(1, p, q) for q in np.linspace(0, 1, 41)] for p in np.linspace(1, 0, 9)]); x, z = larger(g[..., 0], a, b), larger(g[..., 2], a, b); X, Y = 972.5 - x / PX, 731 - z / PX
    dark = strokes(rounder([([(.0, .3, .05), (.3, .45, .09), (.7, .55, .03)], .5), ([(.0, .75, .05), (.35, .78, .07), (.6, .7, .02)], .4), ([(.25, .15, .01), (.5, .22, .05), (.8, .30, .02)], .25)]), v, t); up = .92 - dark - .35 * st(.12, 0, v)
    lace = blossom(938.5, 416, 4.2, .4) + blossom(944.5, 426, 4.4, 0) + blossom(949.5, 434, 3.2, .7) + leafy(937, 411, 934.5, 403) + leafy(942, 419, 949, 413) + leafy(941, 429, 936, 432) + leafy(948, 428, 953, 421) + [[(934, 424), (940, 431), (946, 437), (951, 440)]]
    return drawn_over(inks("white", up), .95 * threads(lace, .62, X, Y), THREAD)

def on_loop(t, c): return spot_in("loop", t, .5 + .48 * c)
def paint_loop():
    """A loop of the bow: a from the knot outwards, b across it. Its folds run together into the knot."""
    a, b = across("loop"); folds = [([(.02, .5 + (q - .5) * .45, .03), (l * .5, .5 + (q - .5) * .85, .05), (l, q, .012)], m) for q, l, m in ((.10, .62, .62), (.27, .80, .50), (.42, .50, .58), (.60, .88, .46), (.76, .58, .60), (.91, .75, .50))]
    return inks("white", .97 - .95 * strokes(rounder(folds), a, b, soft=.7) - .34 * st(.16, .0, a) - .30 * st(.80, 1, b) - .12 * st(.88, 1, a))

# ---------------------------------------------------------------- the short cape: a from the stone in front to the slit behind her, b from the hem up
def on_cape(u, v): return spot_in("cape", u, 1 - v)
def paint_cape():
    a, b = across("cape"); u, v = a, 1 - b; us, vs = np.linspace(0, 1, 81), np.linspace(1, 0, 25); g = np.array([[cape(1, p, q) for p in us] for q in vs]); x, y, z = (larger(g[..., k], a, b) for k in range(3)); rim = np.array([cape(1, p, 1) for p in np.linspace(0, 1, 500)] + [cape(1, 1, q) for q in np.linspace(1, .42, 80)[1:]]); way = np.r_[0, np.cumsum(np.linalg.norm(np.diff(rim, axis=0), axis=1))]
    e = np.linalg.norm(g[:, :, None] - rim[None, None], axis=-1); d, s = larger(e.min(2), a, b), larger(way[e.argmin(2)], a, b); corner = way[499]
    dark = strokes(rounder([([(.02, .15, .01), (.14, .45, .03), (.30, .62, .035), (.42, .58, .01)], .50), ([(.0, .5, .01), (.10, .72, .025), (.24, .80, .02)], .40), ([(.46, .05, .01), (.50, .5, .025), (.53, 1, .035)], .42), ([(.62, .15, .005), (.64, .6, .02), (.67, 1, .03)], .46), ([(.76, .10, .005), (.79, .5, .018), (.83, 1, .03)], .40), ([(.86, .05, .03), (.95, .22, .04), (1.0, .30, .03)], .42), ([(.84, .16, .02), (.93, .40, .02), (1.0, .46, .02)], .22)]), u, v)
    up = .93 - dark - .28 * st(.14, .0, v) - .05 * np.cos(math.tau * 9 * u) * v; ways = []
    for q, k in ((corner - .024, .0140), (corner - .074, .0095), (.10, .0070), (.155, .0070), (.215, .0078), (.265, .0070)): ways += sprig(q, .018, k, 1)
    for q in (corner + .022, corner + .052, corner + .080): ways += sprig(q, .016, .0060, -1)
    for q in np.arange(.06, corner - .04, .018): ways += [curl(q, .0215, .0034, 1, 1 if int(q * 1000 / 18) % 2 else -1, 1.0, 10)]
    lines = np.maximum(bell(d, .0125, .0010), .75 * bell(d, .0160, .0007)) * st(.03, .07, s); thread = np.maximum(threads(ways, .00115, s, d), lines)
    return drawn_over(drawn_over(inks("white", up), .95 * thread * st(.012, .035, s), THREAD), .45 * st(.0016, .0, d), "857780")

# ---------------------------------------------------------------- the top: gathered from the necklace down and up from the belt; the neckline a narrow V, flat, closed
def on_top(t, z): return spot_in("top", (t + 1) / 2, float(np.interp(z, TOPZ, np.linspace(0, 1, len(TOPZ)))))
GATHERS = [([(183, 228, 1), (176, 243, 3.2), (163, 262, 4.5), (158, 276, 3)], .30), ([(185, 230, 1), (182, 248, 2.6), (174, 268, 4.2), (172, 284, 3.4)], .36), ([(181, 226, 1), (170, 237, 2.6), (158, 250, 3)], .30), ([(186, 236, .8), (186, 256, 1.8), (189, 272, 2.6), (194, 282, 2)], .34), ([(164, 268, 1), (168, 279, 3), (176, 288, 4)], .44), ([(178, 268, 1), (182, 278, 2.6), (186, 287, 3.4)], .40), ([(189, 270, 1), (193, 278, 2), (197, 285, 2.6)], .34), ([(158, 258, 2), (160, 272, 4), (167, 285, 4)], .30)]
def paint_top():
    global T
    a, b = across("top"); ts, hs = np.linspace(-1, 1, 61), np.linspace(0, 1, 61); at = lambda q: float(np.interp(q, np.linspace(0, 1, len(TOPZ)), TOPZ)); kept_, T = T, lambda x, y, z: Vector((x, y, z)); g = np.array([[tuple(bodice(t, at(q))) for t in ts] for q in hs]); T = kept_
    x, y, z = (larger(g[..., k], a, b) for k in range(3)); X, Y = 201 - np.abs(x) / PX, 731 - z / PX; dark = strokes(rounder(GATHERS), X, Y, soft=.6)
    under = 1.117 - .016 * bell(np.abs(x), .058, .034) + .010 * st(.075, .108, np.abs(x)); up = .95 - 1.0 * dark - .26 * st(under + .004, under - .004, z) * st(1.050, 1.066, z) - .18 * bell(z, 1.040, .010) - .20 * st(-.085, -.045, y) * (np.abs(x) > .07) - .18 * st(.022, .012, np.abs(x)) * st(1.10, 1.07, z)
    out = inks("white", up); half = np.interp(z, [VLOW, VLOW + .012, 1.140, 1.165, 1.190, 1.216, 1.24], [0, .0062, .0160, .0205, .0195, .0150, .0120]); d = (half - np.abs(x)) * (z > VLOW - .004); skin = inks("skin", .56 + 0 * x - .10 * st(1.20, 1.216, z)); m = st(-.0005, .0006, d) * (z > VLOW)
    edge = bell(d, -.0004, .0009) * st(VLOW - .002, VLOW + .002, z); hem_ = np.maximum(st(.012, .004, a), st(.988, .996, a)); return drawn_over(mixed(out, skin, m), np.maximum(.72 * edge, .55 * hem_), "8a6f72")

# ---------------------------------------------------------------- sleeves: thin cloth over the arm, which shows through as a warm tone
def on_sleeve(u, x): return spot_in("sleeve", u, (SX[-1] - x) / (SX[-1] - SX[0]))
def paint_sleeve():
    a, b = across("sleeve"); u = a; x = SX[-1] - (SX[-1] - SX[0]) * b; xs = np.linspace(SX[0], SX[-1], 60); up_, low_, deep_ = (np.interp(x, xs, [f(q) for q in xs]) for f in (_su, _sl, _sd)); q = math.tau * u; high = np.cos(q) * np.where(np.cos(q) > 0, up_, low_); aside = np.abs(np.sin(q)) * deep_; arm_ = st(.040, .026, np.abs(high)) * (np.abs(np.cos(q)) < .97); arm_ = np.maximum(arm_, st(.9, 1, np.cos(q)) * .5 * st(.30, .24, x))
    dark = strokes(rounder([([(.06, .215, .006), (.10, .28, .016), (.16, .36, .022)], .40), ([(.20, .215, .005), (.24, .27, .012), (.27, .33, .010)], .30), ([(.36, .24, .004), (.40, .31, .018), (.43, .375, .022)], .46), ([(.50, .25, .004), (.50, .32, .018), (.52, .38, .020)], .44), ([(.62, .24, .004), (.60, .31, .018), (.58, .375, .020)], .46), ([(.78, .215, .005), (.75, .28, .012), (.72, .34, .010)], .30), ([(.92, .215, .005), (.90, .28, .014), (.86, .36, .020)], .38)]), u % 1, x)
    fine = .5 + .5 * np.cos(math.tau * (21 * u + .5 * np.sin(math.tau * 3 * u))); up = .96 - .95 * dark - .42 * st(.6, .95, fine) * np.maximum(st(.224, .200, x), st(.366, .390, x)) - .10 * st(.02, .05, -high) - .16 * st(.212, .197, x)
    rim = bell(np.abs(high), .034, .0035) * .22; out = inks("veil", up - rim, tip=.62 * arm_)
    swag = [[(.10 + .5 * t, .216 + .040 * math.sin(math.pi * t) ** .8) for t in np.linspace(0, 1, 14)]]; th = np.maximum(threads(swag, .0016, u % 1, x), threads([[(p, q + .0055) for p, q in swag[0]]], .0014, u % 1, x)); return drawn_over(out, .85 * th * (x < .30), "b98f4f")          # the thin double chain below the band

# ---------------------------------------------------------------- engraved gold
def engraved(tone, cut, x, y, light=.42, deep=.90):
    """Lines cut into gold: dark, with a bright lower lip. cut: (way, half width)."""
    dark = strokes([([(px, py, w) for px, py in way], 1) for way, w in cut], x, y, soft=.65); lit = strokes([([(px + w * .5, py - w * 1.25, w * .75) for px, py in way], 1) for way, w in cut], x, y, soft=.65); return inks("gold", np.clip(tone, 0, .96) * (1 - deep * dark) + light * lit * (1 - dark))
turned_ = lambda a: (a + math.pi) % math.tau - math.pi
def clear(x, mid, half, soft=.05): return st(half + soft, half - soft * .3, np.abs(x - mid))
def on_corset(a, t): return spot_in("corset", (turned_(a) + math.pi) / math.tau, t)
def paint_corset():
    a, b = across("corset"); q = turned_(a * math.tau - math.pi); qs = np.linspace(-math.pi, math.pi, 121); g = np.array([[corset_xyz(p, t) for p in qs] for t in np.linspace(0, 1, 21)]); r = (q + math.pi) / math.tau; x, y, z = (larger(g[..., k], r, b) for k in range(3)); X, Y = 201 + x / PX, 731 - z / PX; f = np.cos(q)
    w = lambda way: [(140 + px / 8, 220 + py / 8) for px, py in way]; half = [w(p) for p in ([(482, 520), (420, 563), (350, 625), (285, 668)], [(345, 640), (400, 648), (445, 690), (485, 756)], [(425, 572), (452, 612), (485, 664)], [(434, 738), (408, 778), (384, 818)], [(300, 575), (278, 620), (270, 665)])]
    cut = [(flow2(p, 14), .75) for p in half] + [(flow2([(402 - px, py) for px, py in p], 14), .75) for p in half]; front_ = engraved(0 * x, cut, X, Y)          # only to have its lines
    tone = .46 + .20 * clear(x, -.020, .017, .010) - .10 * clear(x, .020, .017, .010) + .30 * bell(x, -.004, .006) - .22 * bell(x, .004, .005) + .20 * bell(np.abs(x), .052, .008) - .24 * bell(np.abs(x), .066, .010) - .22 * st(.060, .075, np.abs(x)) * (f > 0)
    side = .40 + .44 * bell(y, -.050, .010) - .22 * bell(y, -.030, .010) + .26 * bell(y, -.008, .009) + .10 * np.sin(y / .006); tone = tone * st(.25, .55, f) + side * (1 - st(.25, .55, f)) * (f > -.75) + (.36 + .34 * bell(np.abs(x), .024, .014) - .20 * bell(np.abs(x), .055, .012)) * (f <= -.75); tone += .12 * (b - .5)
    S_ = 464.5 + y / PX; sidecut = [(flow2(p, 12), .55) for p in ([(425, 287), (440, 300), (458, 312)], [(421, 300), (430, 296), (438, 300)], [(424, 312), (428, 302), (424, 292)], [(458, 290), (466, 300), (476, 306)], [(476, 288), (466, 300), (470, 314)])]; fan = [([(972.5 + k * 3, 310), (972.5 + k * 7.5, 298), (972.5 + k * 11.5, 287 - abs(k))], .5) for k in (-3, -2, -1, 1, 2, 3)]
    F_ = lambda c, X_: strokes([([(px, py, w_) for px, py in way], 1) for way, w_ in c], X_, Y, soft=.65); dark = F_(cut, X) * (f > .30) + F_(sidecut, S_) * (np.abs(f) <= .72) * (np.abs(x) > .05) + F_(fan, 972.5 - x / PX) * (f < -.6); lit = F_([([(px + .5, py + 1.1) for px, py in way], w_ * .7) for way, w_ in cut], X) * (f > .30)
    edge = np.maximum(bell(b, .085, .016), bell(b, .915, .016)); return inks("gold", np.clip(tone, 0, .97) * (1 - .88 * np.maximum(dark, .8 * edge)) + .40 * lit * (1 - dark) + .34 * np.maximum(bell(b, .045, .022), bell(b, .955, .022)))
def metal_(q): return .36 + .56 * clear(q, .06, .24) - .20 * clear(q, .74, .12) - .18 * clear(q, -.66, .12) + .36 * clear(q, -1.12, .09) + .34 * clear(q, 1.32, .11) + .28 * clear(np.abs(q), 2.6, .20)
def on_collar(a, t): return spot_in("collar", (turned_(a) + math.pi) / math.tau, t)
def paint_collar():
    a, b = across("collar"); q = turned_(a * math.tau - math.pi); X, Y = q * .038, b * .040; cut = []
    for k in range(-6, 7):
        m = 1 if k % 2 else -1; x0 = k * .0165
        if k: cut += [(curl(x0, .020, .0075, 1.5, m, 1.3, 20), .0007), ([(x0 - .007, .010), (x0, .0065), (x0 + .007, .010)], .0006), ([(x0 - .007, .030), (x0, .0335), (x0 + .007, .030)], .0006), ([(x0 + .0082, .008), (x0 + .0082, .032)], .0006)]
    cut += [(curl(0, .020, .0060, 0, 1, 1.0, 18), .0007), ([(0, .006), (0, .013)], .0008), ([(-.005, .033), (0, .027), (.005, .033)], .0007)] + [([(-.125, y), (.125, y)], .0008) for y in (.0042, .0362)]; return engraved(metal_(q) * .80 + .04 - .1 * (b - .5), cut, X, Y)
def on_guard(a, t): return spot_in("guard", (turned_(a) + math.pi) / math.tau, t)
def paint_guard():
    """One guard for both arms, column middle at the outside of the arm, row 0 at the wrist."""
    a, b = across("guard"); q = turned_(a * math.tau - math.pi); X, Y = q * .028, b * .112; cut = []
    for s in (1, -1): cut += [(flow2([(s * .022, .016), (s * .006, .040), (-s * .012, .070), (-s * .022, .096)], 14), .0008), (flow2([(s * .004, .050), (s * .013, .066), (s * .010, .084), (s * .001, .094)], 12), .0007), (curl(s * .011, .030, .0060, 1, s, 1.3, 18), .0006), (curl(s * .008, .078, .0055, 4, -s, 1.3, 18), .0006), (flow2([(s * .040, .016), (s * .052, .050), (s * .044, .096)], 12), .0007), (flow2([(s * .062, .016), (s * .050, .056), (s * .066, .096)], 12), .0007)]
    cut += [([(-.1, y), (.1, y)], .0010) for y in (.0100, .1020)]; return engraved(metal_(q * .9) * .86 + .05, cut, X, Y)
def paint_medal():
    a, b = across("medal"); x, y = 2 * a - 1, 2 * b - 1; r = np.hypot(x, y); q = np.arctan2(y, x); tone = .56 + .34 * bell(np.hypot(x + .28, y - .34), 0, .34) - .30 * bell(np.hypot(x - .40, y + .46), 0, .40) + .14 * np.sin(13 * x + 3 * np.sin(5 * y)) * np.sin(11 * y + 2 * np.sin(7 * x)) * st(.74, .60, r)
    return inks("gold", tone - .62 * bell(r, .76, .045) + .30 * bell(r, .87, .05) - .5 * st(.95, 1.05, r) - .30 * bell(r, .30, .04) * st(-.2, .4, np.cos(5 * q)))
def paint_rosette():
    a, b = across("rosette"); x, y = 2 * a - 1, 2 * b - 1; r = np.hypot(x, y); q = np.arctan2(y, x); petal = np.cos(6 * q); k = .5 + .5 * petal; tone = .44 + .46 * k * bell(r, .62, .24) + .55 * bell(np.hypot(x + .08, y - .10), 0, .22) - .45 * bell(r, .32, .06) - .45 * (1 - k) ** 2 * st(.35, .6, r) + .16 * bell(y, .5, .3); return inks("gold", tone)
def paint_plate():
    """The upper side of an epaulette, a from her neck outwards."""
    a, b = across("plate"); x, y = a * .090, (b - .5) * .076; d = np.minimum(np.minimum(x, .090 - x), .038 - np.abs(y)); cut = [(curl(.022 + k * .022, 0, .0090, k, 1 if k % 2 else -1, 1.4, 22), .0007) for k in range(3)] + [([(.012, s * .022), (.045, s * .027), (.080, s * .022)], .0007) for s in (1, -1)]
    return engraved(.44 + .30 * bell(a, .62, .18) - .40 * bell(d, .0085, .0012) + .30 * bell(d, .0040, .0025), cut, x, y)
def on_lace(a, t): return spot_in("lace", (turned_(a) + math.pi) / math.tau, t)
def paint_lace():
    """Gold lace on the skin of her thigh: two rows of blossoms in a net, both edges in bows."""
    a, b = across("lace"); q = a * math.tau; X, Y = q * .060, b * .070; n = 13; cell = math.tau * .060 / n; u = (X / cell) % 1 - .5; bow_ = .0060 * np.abs(np.cos(math.pi * X / cell)); inside = np.minimum(Y - (.0060 - bow_), (.0640 + bow_) - Y)
    lace = np.zeros(a.shape); tone = np.full(a.shape, .40)
    for y0, shift, r0 in ((.022, 0, .0115), (.049, .5, .0115), (.035, .5, .0050), (.035, 0, .0050), (.0095, .5, .0045), (.0610, 0, .0045)):
        xx = ((X / cell + shift) % 1 - .5) * cell; r = np.hypot(xx, Y - y0) / r0; w = np.arctan2(Y - y0, xx); petal = .78 + .22 * np.cos(6 * w); body_ = st(petal + .06, petal - .06, r); tone = np.where(r < 1.05, .46 + .42 * bell(r, .55, .2) * (.5 + .5 * np.cos(6 * w)) - .38 * bell(r, .30, .07) + .30 * st(.22, .1, r), tone); lace = np.maximum(lace, body_)
    net = np.maximum(bell((X + Y) % .0066, .0033, .0009), bell((X - Y) % .0066, .0033, .0009)); lace = np.maximum(lace, .80 * net); rim = bell(inside, .0016, .0012); lace = np.maximum(lace, rim) * st(-.0004, .0006, inside); tone = tone + .25 * rim; light = .10 * np.cos(q - 3.1)
    ground = st(-.0004, .0006, inside); return mixed(inks("skin", np.full(a.shape, .54)), mixed(inks("gold", .30 + light), inks("gold", tone + .26 + light), np.clip(lace * 1.05, 0, 1)), ground)
def on_tiara(x, z): return spot_in("tiara", .5 + x / .116, (z - 1.494) / .068)
def paint_tiara():
    """Openwork: bright gold threads over the hair that shows behind them."""
    a, b = across("tiara"); x, z = (a - .5) * .116, 1.494 + .068 * b; X, Y = 201 + np.abs(x) / PX, 731 - z / PX
    way = [[(201, 101), (206, 99), (212, 96), (222, 100)], [(201, 84), (206, 88), (207, 94), (201, 99)], [(201, 80), (207, 84), (211, 90), (209, 97)], curl(212, 92, 3.2, 2, 1), curl(217, 95, 2.8, 1, -1), [(210, 88), (214, 87), (216, 92), (222, 97)], [(201, 77), (203, 80), (206, 83)], curl(206, 83, 1.6, 0, 1), [(201, 76), (201, 84)], [(213, 86), (213, 90)], curl(208, 97, 2.2, 0, 1)]
    t = strokes([([(px, py, 1.0) for px, py in flow2(w, 14)], 1) for w in way], X, Y, soft=.5); lit = strokes([([(px - .3, py - .4, .45) for px, py in flow2(w, 14)], 1) for w in way], X, Y, soft=.8); return mixed(inks("carve", .40 + 0 * a), inks("gold", .62 + .5 * lit), np.clip(t, 0, 1))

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
def on_wall(u, z): return spot_in("wall", (u + 1) / 2, (z - 1.195) / .215)
def paint_wall():
    a, b = across("wall"); u, z = 2 * a - 1, 1.195 + .215 * b; lines = [(tapered([(u0, z0), (u0 + d, (z0 + z1) / 2), (u1, z1)], w), m) for u0, u1, z0, z1, d, w, m in ((-.92, -.98, 1.40, 1.25, .03, .010, .7), (-.80, -.86, 1.39, 1.22, -.03, .012, .8), (-.66, -.70, 1.38, 1.23, .03, .009, .6), (-.52, -.46, 1.39, 1.21, -.03, .012, .8), (-.38, -.30, 1.37, 1.22, .02, .009, .6), (-.24, -.27, 1.39, 1.21, .04, .012, .8), (-.10, -.04, 1.36, 1.22, -.03, .009, .6), (.07, .10, 1.38, 1.21, .03, .012, .8), (.20, .27, 1.37, 1.22, -.02, .009, .6), (.34, .30, 1.39, 1.21, .03, .012, .8), (.47, .52, 1.37, 1.22, -.03, .009, .6), (.61, .57, 1.39, 1.22, .03, .012, .8), (.76, .84, 1.38, 1.23, -.02, .010, .7), (.90, .97, 1.40, 1.25, .0, .010, .7))]
    shine = bell(z, 1.292 + .010 * np.sin(13 * u), .012 + .012 * np.abs(((u * 17) % 2) - 1)) * st(-.3, .2, np.sin(12 * u)); return inks("hair", .58 + .38 * shine + fine_hair(u * .2) - .75 * strokes(lines, u, z, soft=.7) - .22 * st(1.36, 1.40, z), tip=.80 * st(1.290, 1.215, z))

def on_strand(c, u, dark_=0): return spot_in("strand", (.02 + .46 * (.5 + .5 * c)) + .5 * dark_, 1 - u)
def paint_strand():
    """One lock with fine lines along it, darker at both edges. Left half the light hair, right half the hair behind it."""
    a, b = across("strand"); u = 1 - b; right = a >= .5; c = np.clip(((a - .5 * right) - .02) / .46, 0, 1); lines = [(tapered([(c0, u0), (c0 + d, (u0 + u1) / 2), (c1, u1)], w), m) for c0, c1, u0, u1, d, w, m in ((.30, .40, .02, .90, .05, .030, .60), (.52, .55, .22, .99, -.03, .026, .48), (.72, .66, .0, .86, .05, .032, .58))]
    shine = bell(u, .50 + .05 * np.sin(5 * c), .060 + .045 * np.abs(((c * 7) % 2) - 1)) * st(-.3, .3, np.sin(9 * c + .4)); up = .62 + .36 * shine + fine_hair(c * .030) - .62 * strokes(lines, c, u, soft=.75) - .80 * np.maximum(st(.16, .03, c), .55 * st(.90, 1, c)) - .12 * u; tip_ = .85 * st(.50, 1, u)
    return np.where(right[..., None], inks("mid", up - .10), inks("hair", up, tip=tip_))

def drawing():
    """The whole picture without the plain fields, row 0 at the bottom."""
    out = np.ones((WIDE_, WIDE_, 3)) * .8; made = dict(skirt=paint_skirt, skirtin=paint_lining, tiara=paint_tiara, medal=paint_medal, rosette=paint_rosette, plate=paint_plate, lace=paint_lace, stream=paint_stream, streamin=paint_streamin, sleeve=paint_sleeve, bow=paint_bow, corset=paint_corset, cape=paint_cape, crown=paint_crown, guard=paint_guard, collar=paint_collar, swoop=paint_swoop, wall=paint_wall, strand=paint_strand, loop=paint_loop, top=paint_top)
    for n, f in made.items(): x, y, w, h = FIELD[n]; out[y:y + h, x:x + w] = f()
    return np.clip(out, 0, 1)
