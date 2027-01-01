"""suyin_paint.py: Suyin's picture (palette.png, 2048 wide). The lower left corner holds the plain fields of sixteen colours; everything else is painted: the woven hat, the folds of the white dress, the waves on the sash, lace, bandages, braided cords and hair.
Nothing is copied from the sheet: every fold and every line was read off it in its own pixels and is drawn here as a shape in the colours of suyin_shape.py. So no paper and no outline of the sheet gets onto her, and no thin tubes are needed, which the outline of the game would turn into black bars.
Run by make_suyin.py after suyin_shape.py. Row 0 of every field is its lower edge in the picture."""
WIDE_ = 2048; CELL = 64          # one plain field
FIELD = dict(hat=(0, 1536, 2048, 512), under=(0, 1408, 1024, 128), blouse=(0, 1024, 1024, 384), frontp=(1024, 1024, 320, 512), backp=(1344, 1024, 320, 512), drape=(1664, 1024, 384, 512),
             tube=(0, 768, 512, 256), hips=(512, 768, 512, 256), sash=(0, 640, 1024, 128), leg=(1024, 512, 256, 512), boot=(1280, 768, 384, 256), arm=(1536, 0, 448, 512), crown=(1664, 640, 384, 384), lining=(1664, 512, 320, 128),
             topbun=(1280, 512, 256, 128), napebun=(1536, 512, 128, 128), sidelock=(0, 512, 128, 128), collar=(128, 512, 512, 64), rope=(1984, 0, 64, 640),
             piece0=(256, 256, 128, 256), piece1=(384, 256, 128, 256), piece2=(512, 256, 128, 256), piece3=(640, 256, 128, 256), piece4=(768, 256, 128, 256), piece5=(256, 0, 128, 256), grip=(896, 256, 128, 256), steel=(1024, 0, 64, 512), saya=(1088, 0, 64, 512), hatband=(1152, 0, 128, 512), gourd=(1280, 256, 256, 256))          # left, lower edge, width, height
ROUNDS = {n: .03 for n in ("hat", "under", "blouse", "sash", "tube", "hips", "leg", "boot", "arm", "crown", "topbun", "napebun", "collar", "gourd")}          # these run once round her: how much of the beginning is painted again behind the end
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
around_ = lambda a: (a + math.pi) % math.tau - math.pi
def inks(name, tone, warm=0):
    """The colour of a tone (0 shade, .5 the plain colour, 1 light). warm: how much of the skin shines through."""
    t = np.clip(.8 * np.clip(tone, 0, 1) + .12, 0, 1) * 1.08 - .04; ramp = lambda c: np.stack([np.interp(t, [0, .46, .60, 1], [c[1][k], c[0][k], c[0][k], c[2][k]]) for k in range(3)], -1); a = ramp([rgb(q) for q in SHADED[name]])
    return a * (1 - warm[..., None]) + ramp([rgb(q) for q in SHADED["skin"]]) * warm[..., None] if np.ndim(warm) else a
def over(a, mask, b): return a * (1 - mask[..., None]) + (rgb(b) if isinstance(b, str) else b) * mask[..., None]
def strokes(ways, x, y, soft=.45):
    """Lines of changing width through (x, y, half width); they do not add up. ways: list of (points, strength)."""
    out = np.zeros(x.shape)
    for way, much in ways:
        for (ax, ay, aw), (bx, by, bw) in zip(way, way[1:]):
            w = max(aw, bw) * 1.3; on = (x > min(ax, bx) - w) & (x < max(ax, bx) + w) & (y > min(ay, by) - w) & (y < max(ay, by) + w)
            if not on.any(): continue
            px, py = x[on], y[on]; dx, dy = bx - ax, by - ay; t = np.clip(((px - ax) * dx + (py - ay) * dy) / (dx * dx + dy * dy + 1e-12), 0, 1); away = np.hypot(ax + dx * t - px, ay + dy * t - py); out[on] = np.maximum(out[on], much * st(1.12, 1.12 - soft, away / (aw + (bw - aw) * t + 1e-9)))
    return out
def line_(points, wide, n=14, thin=.3):
    """A drawn line, pointed at both ends."""
    q = flow([(x, 0, y) for x, y in points], n); return [(float(p[0]), float(p[2]), max(wide * thin, wide * min(1, 4 * i / (n - 1), 4 * (1 - i / (n - 1))))) for i, p in enumerate(q)]
def patch(points, x, y, soft=.8, curved=True):
    """A fold as an area with a nearly hard edge, as the sheet draws it. points: its outline (column, row)."""
    q = np.array(points, float)
    if curved: r = flow([(p[0], 0, p[1]) for p in points] + [(points[0][0], 0, points[0][1])], 5 * len(points)); q = r[:-1, [0, 2]]
    inside = np.zeros(x.shape, bool); near = np.full(x.shape, 1e9)
    for (ax, ay), (bx, by) in zip(q, np.roll(q, -1, 0)):
        dx, dy = bx - ax, by - ay; t = np.clip(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy + 1e-12), 0, 1); near = np.minimum(near, np.hypot(ax + dx * t - x, ay + dy * t - y)); inside ^= ((ay > y) != (by > y)) & (x < (bx - ax) * (y - ay) / (by - ay + 1e-12) + ax)
    return st(-soft, soft, np.where(inside, near, -near))
def places(f, a, b, na=97, nb=65):
    """The places (in metres, of the fight body) of a painted field. f(a, b) gives one."""
    global T, L, A, H, G
    old = T, L, A, H, G; T = L = A = H = G = lambda x, y, z: (x, y, z); g = np.array([[tuple(map(float, f(p, q))) for p in np.linspace(0, 1, na)] for q in np.linspace(0, 1, nb)]); T, L, A, H, G = old
    return [larger(g[..., k], a, b) for k in range(3)]
def grain(x, seed=0): return np.sin(x * 1.0 + seed) * .45 + np.sin(x * 2.37 + 1.3 * seed + 1) * .33 + np.sin(x * 5.1 + .7 * seed + 2) * .22

# ---------------------------------------------------------------- dress
BR0, BR1 = 300, 186          # lowest and highest row of the blouse
def on_blouse(a, z): return spot_in("blouse", (turned(a) + math.pi) / math.tau, (row(z) - BR0) / (BR1 - BR0))
def on_field(field, r0, r1): return lambda a, z: spot_in(field, (turned(a) + math.pi) / math.tau, (row(z) - r0) / (r1 - r0))
def paint_blouse():
    a, b = across("blouse"); x, y, z = places(lambda p, q: bare_around(Zy(BR0 + (BR1 - BR0) * q), p * math.tau - math.pi), a, b, 145, 65); ang = around_(a * math.tau - math.pi); c, r, d = x / PX + 204, BR0 + (BR1 - BR0) * b, y / PX + 481; k = 978.5 - x / PX
    f, e = st(.10, .35, np.cos(ang)), st(.10, .35, -np.cos(ang)); side = 1 - f - e
    dark = lambda v, w, *q: v * np.maximum.reduce([much * patch(pts, *w) for pts, much in q])
    F, B, S = (c, r), (k, r), (d, r); t = np.full(a.shape, .74)
    bust = [(150, 250), (165, 254), (182, 256), (197, 257.5), (206, 256), (199, 263), (214, 259), (230, 252.5), (243, 250), (256, 246), (254, 262), (249, 271), (236, 276), (220, 275), (204, 271.5), (190, 270), (176, 274), (164, 271), (154, 262)]
    waist = [(160, 275), (172, 279), (186, 283), (200, 283.5), (218, 280), (238, 275), (250, 273), (250, 284), (243, 290), (164, 290), (158, 282)]
    backs = [(930, 236), (940, 246), (952, 256.5), (960, 247), (969, 229), (966, 250), (975, 250), (984, 246), (990, 229), (997, 246), (1006, 254), (1016, 246), (1028, 236), (1024, 258), (1018, 270), (1000, 276), (978, 277.5), (956, 275.5), (941, 270), (932, 256)]
    low = [(936, 281), (958, 277.5), (980, 282), (1000, 279), (1022, 274), (1024, 284), (1016, 291), (942, 291)]; neck_ = [(182, 184), (186, 196), (197, 202), (209, 203.5), (224, 199.5), (236, 193), (226, 184)]; nape = [(940, 190), (958, 197), (970, 203), (980, 204), (994, 201.5), (1018, 192), (1000, 184), (958, 184)]
    sides = [(412, 250), (430, 252), (442, 259), (455, 271), (462, 276), (468, 266), (480, 258), (492, 262), (500, 246), (512, 236), (508, 256), (500, 274), (494, 280), (474, 276), (456, 282), (436, 278), (424, 272), (416, 262)]
    m = np.maximum.reduce([dark(f, F, (bust, .92), (waist, .62), (neck_, .66)), dark(e, B, (backs, .92), (low, .66), (nape, .72)), dark(side, S, (sides, .9), ([(424, 281), (450, 285), (475, 280), (498, 277), (498, 290), (428, 290)], .6))]); t = t - .52 * m
    thin = f * strokes([(line_([(170, 250), (185, 253), (205, 252), (222, 247)], .7), .30), (line_([(175, 283), (196, 276), (222, 272), (243, 266)], .9), .5), (line_([(228, 214), (238, 219), (245, 226)], .7), .32), (line_([(230, 219), (239, 224), (246, 232)], .6), .26)], *F) + side * strokes([(line_([(432, 276), (448, 268), (462, 254)], .9), .5), (line_([(470, 283), (474, 268), (482, 253)], .5), .5)], *S)
    light = f * strokes([(line_([(170, 281), (190, 279), (210, 275), (240, 269)], 1.3), .6)], *F) + e * strokes([(line_([(944, 276), (965, 280), (985, 276), (1014, 272)], 1.3), .5)], *B); out = inks("white", np.clip(t - .42 * thin + .5 * light, 0, 1))
    seam = f * strokes([([(177, 223, .45), (170, 234, .45), (167.5, 249, .45), (170, 264, .45), (175, 276, .45), (178, 290, .45)], .75), ([(239, 270, .4), (235, 280, .4), (232, 290, .4)], .6)], *F) + e * strokes([([(978.5, 186, .45), (978.5, 276, .45), (978.5, 290, .45)], .6)], *B); out = over(out, np.clip(seam, 0, 1), inks("line", np.full(a.shape, .55)))
    hole = np.hypot((d - 487) / np.where(d > 487, 13.5, 20.5), (r - 225.5) / 30); arm_ = (np.abs(x) > 28 * PX) * 1.; out = over(out, arm_ * st(1.03, .99, hole), inks("skin", .40 - .2 * st(.6, 1, hole))); out = over(out, arm_ * st(.05, .025, np.abs(hole - 1.03)) * st(214, 226, r) * st(-.35, -.05, np.cos(ang)), inks("gold", .55 + .2 * np.sin(hole * 40))); out = over(out, arm_ * st(.022, .010, np.abs(hole - 1.05)) * st(226, 214, r), inks("line", np.full(a.shape, .55)))
    fr_ = (np.cos(ang) > 0) * 1.; open_ = fr_ * np.maximum(patch(RING_, c, r, .5, False), patch(DROP_, c, r, .5, False)); deep_ = np.maximum(st(213.5, 207, r) * (r < 215.5), st(227, 218, r + .030 * (c - 204.5) ** 2) * (r > 215.5)); out = over(out, open_, inks("patch", .50 - .34 * deep_ + .10 * bell(r, 234, 5)))          # a small closed patch of painted skin, nothing deeper
    rim_ = lambda q: [(x_, y_, 1.) for x_, y_ in q + q[:1]]; gold_ = [rim_(RING_), rim_(DROP_), line_(PIPING, .95, 20, .9), [(204.6, 190., 1.), (204.6, 198., 1.)]]; loops = [[(x_, y_, .62) for x_, y_ in q + q[:1]] for c_ in CLASPS for q in c_[1:]] + [[(*np.mean(c_[0], 0), 2.5)] * 2 for c_ in CLASPS]
    thicker = lambda ways, d: [([(p[0], p[1], p[2] + d) for p in w_], 1.) for w_ in ways]; out = over(out, .80 * fr_ * strokes(thicker(gold_ + loops, .55), c, r, .5), "5a3f26"); out = over(out, fr_ * strokes(thicker(gold_ + loops, -.05), c, r, .4), inks("gold", .46 + .20 * np.sin(c * .55 + r * .4))); out = over(out, .75 * fr_ * strokes([([(p[0] - .2, p[1] - .3, p[2] * .34) for p in w_], 1.) for w_ in gold_ + loops], c, r, .6), "ecd9a6")
    return out
SR0, SR1 = 351, 283
def on_sash(a, z): return spot_in("sash", (turned(a) + math.pi) / math.tau, (row(z) - SR0) / (SR1 - SR0))
# the waves in the silk of the sash: where each fan stands (along the waist, row of the sheet), its size, how far it leans; then the small clouds. In front and at her left as on the sheet, the rest in the same manner, with black silk between them
WAVES = [(-34, 300, 13, .2), (-8, 305, 21, .1), (26, 309, 25, -.45), (1, 329, 14, .3), (45, 349, 20, -.15), (62, 303, 20, 0), (68, 348, 14, .2), (88, 330, 17, -.3), (106, 304, 22, .2), (124, 342, 19, .1), (-126, 306, 20, .35), (-104, 334, 16, -.2), (-86, 300, 15, 0), (-70, 331, 18, .3), (-47, 334, 12, -.3)]
CLOUDS = [(26, 323), (58, 322), (-84, 317), (104, 322), (-120, 326), (-20, 289)]
def paint_sash():
    """Black silk with fans of waves in thin grey lines, none like the next, and a few small clouds with corners."""
    a, b = across("sash"); ang = a * math.tau - math.pi; s, r = ang * 42.0, SR0 + (SR1 - SR0) * b; lay = np.zeros(a.shape); full_ = math.tau * 42
    for i, (c, cy, R, lean) in enumerate(WAVES):
        x = (s - c + full_ / 2) % full_ - full_ / 2; h = np.hypot(x, r - cy); way = np.arctan2(x, cy - r) - lean; on = (h < R) & (np.abs(way) < 1.45 - .15 * (i % 3)); q = np.zeros(a.shape)
        for k in range(4 + i % 2): q = np.maximum(q, st(.60, .26, np.abs(h - (R - .8 - k * (2.7 + .25 * (i % 3))))) * st(1.45, 1.2, np.abs(way) + .10 * k * (i % 2)))
        lay[on] = q[on]
    cloud = strokes([(w_, .9) for c, r0 in CLOUDS for w_ in ([(c - 9, r0 + 3, .42), (c - 2, r0 - 3, .5), (c + 1, r0 - 1.4, .5), (c + 7, r0 - 4, .42)], [(c - 6, r0 + 3.4, .42), (c + 1, r0 + 1, .5), (c + 3, r0 + 2.4, .5), (c + 9, r0 - .4, .42)], [(c - 1, r0 + 5, .4), (c + 7, r0 + 3.2, .4)])], s, r); lay = np.maximum(lay, cloud)
    t = .46 + .10 * np.cos(ang * 2) - .20 * st(287, 284, r) - .18 * bell(r, 306, 9); out = inks("sash", t); return over(out, .70 * np.clip(lay, 0, 1), inks("line", .34 + .25 * st(300, 330, r)))
def paint_frontp():
    """The front panel: border lines along its edges, one long fold in the middle that ends in a point, blue shade to the hem (front view)."""
    a, b = across("frontp"); u, q = 2 * a - 1, PTOP + (PHEM - PTOP) * (1 - b); fc, fw = (np.interp(q, np.linspace(PTOP, 617, 60), [f(v) for v in np.linspace(PTOP, 617, 60)]) for f in (_fc, _fw)); x = 204 + fc + fw * u; W = (x, q)
    shade_ = [([(160, 322), (250, 340), (249, 352), (232, 356), (219, 366), (210, 378), (204, 366), (192, 350), (160, 334)], .62), ([(184, 366), (193, 380), (205, 388), (217, 379), (224, 368), (222, 390), (206, 402), (188, 392)], .40), ([(216, 398), (210, 440), (206, 490), (203.5, 534), (212, 502), (220, 450), (228, 396)], .50), ([(174, 400), (181, 450), (190, 500), (196, 545), (203, 617), (176, 617), (172, 520)], .40), ([(203, 552), (209, 580), (215, 617), (238, 617), (236, 560), (226, 520), (218, 530)], .66), ([(232, 400), (236, 440), (233, 500), (229, 520), (228, 450)], .42)]
    m = np.maximum.reduce([k * patch(p, *W, 1.0) for p, k in shade_]); t = .76 - .62 * m - .06 * st(480, 614, q); light = strokes([(line_([(206, 400), (203, 450), (202, 500), (203, 536)], 3.0), .5), (line_([(186, 410), (194, 480), (200, 560)], 1.6), .4)], *W); return edged(inks("white", np.clip(t + .3 * light, 0, 1)), a, b, fw, 1)
def paint_backp():
    a, b = across("backp"); u, q = 2 * a - 1, PTOP + (PHEM - PTOP) * (1 - b); fc, fw = (np.interp(q, np.linspace(PTOP, 617, 60), [f(v) for v in np.linspace(PTOP, 617, 60)]) for f in (_bc, _bw)); x = 978.5 - fc - fw * u; W = (x, q)          # column of the back view
    shade_ = [([(928, 322), (1026, 322), (1024, 332), (1008, 338), (990, 342), (976, 352), (962, 346), (928, 350)], .50), ([(934, 388), (960, 394), (980, 393), (1004, 393), (1028, 384), (1026, 402), (1012, 412), (990, 410), (978, 416), (962, 410), (944, 412), (932, 402)], .80), ([(966, 414), (980, 419), (996, 414), (990, 424), (972, 424)], .55), ([(968, 428), (982, 434), (1000, 430), (998, 480), (992, 540), (988, 617), (966, 617), (964, 540), (958, 470)], .46), ([(936, 420), (948, 470), (950, 540), (946, 617), (938, 617), (936, 500)], .44), ([(1020, 430), (1012, 500), (1012, 617), (1020, 617), (1022, 500)], .40)]
    m = np.maximum.reduce([k * patch(p, *W, 1.0) for p, k in shade_]); t = .76 - .62 * m - .06 * st(480, 614, q); thin = strokes([(line_([(1018, 338), (1000, 350), (986, 364)], .9), .5), (line_([(1020, 346), (1006, 360), (996, 376)], .8), .4), (line_([(950, 352), (966, 358), (978, 362)], .8), .35)], *W); return edged(inks("white", np.clip(t - .4 * thin, 0, 1)), a, b, fw, 1)
def edged(out, a, b, wide, hem):
    """The narrow hem of a panel: a thin grey line a little inside of both edges and above the lower one."""
    far = np.minimum(a, 1 - a) * 2 * wide; up = b * (PHEM - PTOP); k = np.maximum(st(.55, .22, np.abs(far - 3.9)), st(.55, .22, np.abs(far - 2.9)) * .55) * st(2, 5, up); k = np.maximum(k, .6 * hem * st(.6, .25, np.abs(up - 3.5)) * (far > 3.9)); return over(out, .62 * k, inks("line", np.full(a.shape, .55)))
def paint_lining():
    """The inner side of the panels: even cool shade with soft folds."""
    a, b = across("lining"); return inks("white", .40 + .10 * np.cos(math.tau * 2.4 * a + .6) + .08 * b)

# ---------------------------------------------------------------- sleeves: a sheet of glass is not possible in the game (nothing is half transparent there), so what one sees through the cloth is painted on it: the warm arm in the upper sleeve, cool folds further down
def paint_tube():
    """a: round the arm (0 above, a quarter in front), b: 1 at the shoulder, 0 at the hem."""
    a, b = across("tube"); g = a * math.tau; streak = np.zeros(a.shape)
    for k in range(9): m = (k + .5) / 9 + .03 * np.sin(5 * b + k * 2.1); d = np.abs(around_(math.tau * (a - m))); streak = np.maximum(streak, st(.16, .05, d) * st(.05 + .09 * (k % 3), .5, b) * (.35 + .65 * ((k * 4) % 5) / 4))
    sees = np.maximum(bell(around_(g - 1.57 - .12 * st(.5, 0, b)), 0, .74), bell(around_(g - 4.71), 0, .74)); arm_ = np.maximum(.84 * sees, .78 * st(.50, .92, b)) * st(1.0, .96, b) * (.80 + .20 * st(.0, .10, b)); skin_ = st(.20, .04, b); warm = np.clip(np.maximum(arm_ * (1 - .58 * streak), skin_), 0, 1); t = .60 - .16 * bell(around_(g - 2.9), 0, .7) + .16 * streak
    out = inks("sheer", t, warm); return over(out, .30 * st(.024, .010, np.abs(b - .965)), inks("line", np.full(a.shape, .7)))
def paint_drape():
    """a: u of the hanging cloth, b: 1 at the arm, 0 at the hem."""
    a, b = across("drape"); v = 1 - b; t = np.full(a.shape, .60)
    for k in range(11):
        m = (k + .5) / 11 + .030 * np.sin(3.1 * v + 1.9 * k); wide = .020 + .026 * v * (.5 + .5 * ((k * 3) % 4) / 3); d = a - m; t = t - (.40 if k % 2 else .26) * st(wide, wide * .55, np.abs(d)) * st(.06 + .10 * ((k * 5) % 4) / 3, .5, v)
        t = t + .34 * st(.020, .008, np.abs(d - wide * 1.5)) * st(.1, .5, v)
    warm = .46 * st(.22, .0, v) * st(.0, .12, a); t = .62 + (t - .60) * .62; out = inks("sheer", np.clip(t, 0, 1), warm); rim = np.minimum(np.minimum(a, 1 - a) * 1.1, b * 1.2); return over(out, .28 * st(.012, .005, np.abs(rim - .012)), inks("line", np.full(a.shape, .7)))

# ---------------------------------------------------------------- legs, hips and boots
HR0, HR1 = 426, 316; LR0, LR1 = 656, 364
def lace_row(a): return 358.0 + 6.4 * (1 - abs(math.sin(4 * a)))          # the lower edge of the lace, in bows that end in points
def paint_hips():
    """Opaque brown tights that end above in a border of dark lace."""
    a, b = across("hips"); g = a * math.tau - math.pi; r = HR0 + (HR1 - HR0) * b; low = 358.0 + 6.4 * (1 - np.abs(np.sin(4 * g))); out = inks("tights", .42 + .12 * np.abs(np.sin(g)) - .10 * st(375, 360, r)); x = g * 58; k = st(low + .5, low - .5, r)
    lace = inks("lace", np.full(a.shape, .40)); w = math.tau * 58 / 11; dy = low - r; p1, p2 = (x + dy * .8) / 6.2, (x - dy * .8) / 6.2; near = lambda q: np.abs(q - np.round(q)) * 6.2; net = st(.85, .35, np.minimum(near(p1), near(p2))); petal = st(1.5, .8, np.hypot(near(p1 + .5), near(p2 + .5)))          # a net of fine threads with a small flower in every mesh
    p = np.maximum(.75 * net * (dy > 6), petal * (dy > 6)); p = np.maximum.reduce([p, st(.9, .4, np.abs(dy - 1.6)), st(.9, .4, np.abs(dy - 6)), .9 * st(.9, .4, np.abs(np.mod(x, w / 4) - w / 8)) * (dy > 1.6) * (dy < 6)]); return over(out, k, over(lace, .80 * p, "7c6862"))
on_hips = on_field("hips", HR0, HR1)
def on_leg(a, z): return spot_in("leg", (turned(a) + math.pi) / math.tau, (row(z) - LR0) / (LR1 - LR0))
def paint_leg():
    """One tone for the whole leg, a soft light down its front and dark inner sides; the knee is drawn with two short shades."""
    a, b = across("leg"); g = a * math.tau - math.pi; r = LR0 + (LR1 - LR0) * b; t = .36 + .34 * bell(g, .30, .55) * (.75 + .25 * st(560, 430, r)) - .22 * st(-.5, -1.3, g) * st(-2.9, -2.0, g) + .10 * bell(np.abs(g), 2.6, .5); x = g * 17
    knee = strokes([(line_([(-10, 514), (-7, 528), (-1, 538), (7, 535)], 2.2), .5), (line_([(12, 512), (11, 526), (6, 536)], 1.6), .4), (line_([(-9, 545), (-2, 549), (6, 546)], 1.5), .3)], x, r); t = t - .30 * knee + .08 * bell(r, 524, 9) * bell(g, .1, .5); return inks("tights", np.clip(t, 0, 1))
def on_boot(a, v): return spot_in("boot", (turned(a) + math.pi) / math.tau, v)
def paint_boot():
    """Upper half: the shaft; lower half: the foot from the toe (0) to the heel. Soft black leather with a few folds over the ankle."""
    a, b = across("boot"); g = a * math.tau - math.pi; up = b > .5; r = 696 + (634 - 696) * (2 * b - 1); x = g * 13; folds = [([(-30, 676, 1.6), (-16, 681, 2.4), (-4, 678, 1.2)], .9), ([(28, 672, 1.4), (14, 679, 2.4), (3, 682, 1.2)], .9), ([(-22, 668, .8), (-9, 673, 1.8), (3, 671, .6)], .7), ([(34, 683, 1.0), (20, 686, 2.0), (8, 684, .7)], .7), ([(-36, 686, 1.0), (-22, 688, 1.8), (-10, 687, .7)], .6), ([(-5, 676.5, 1.6), (0, 675.5, 2.4), (5, 676.5, 1.6)], 1.0), ([(-28, 655, .5), (-20, 664, 1.5), (-16, 672, .6)], .5)]
    t = .46 + .14 * bell(g, .7, .5) + .10 * bell(g, -.8, .35) - .10 * st(.5, 1, np.abs(g) / math.pi); d = strokes(folds, x, r); s = np.where(up, t - .62 * d + .30 * strokes([([(p[0], p[1] + 3.2, p[2] * .5) for p in w], k) for w, k in folds], x, r), .46 + .20 * bell(g, 0, .5) * st(.05, .18, b) - .12 * bell(b, .0, .05)); foot_ = strokes([(line_([(-.55, .175), (0, .155), (.55, .175)], .010, thin=.5), .7)], g, b); s = s - .32 * foot_ * (~up)
    rim = np.array(637.5 + 2.5 * np.cos(g)) + .0235 / PX * np.clip(1 - np.abs(g) / .42, 0, 1) ** 1.15; line = np.maximum(st(.9, .4, np.abs(r - rim - 2.6)) * up, st(.045, .018, np.abs(g)) * (up | (b > .12)) * .8); return over(inks("boot", np.clip(s, 0, 1)), .50 * line, inks("boot", np.where(up & (np.abs(r - rim - 2.6) < 1), .95, .05)))
AL0, AL1 = -.020, .420; WRAPS = (.272, .417)
def on_arm_(a, l): return spot_in("arm", (a % math.tau) / math.tau, (l - AL0) / (AL1 - AL0))
def paint_arm():
    """Bare skin down to below the elbow, then bandages wound aslant to the wrist."""
    a, b = across("arm"); g = a * math.tau; l = AL0 + (AL1 - AL0) * b; out = inks("skin", .60 - .22 * bell(around_(g - 2.9), 0, 1.0) + .05 * bell(l, .205, .02)); q = l + .007 * np.sin(g + .6); k = st(WRAPS[0] - .0006, WRAPS[0] + .0006, q); p = (q - WRAPS[0]) / .0152 + .35 * np.sin(g * 2 + 1.0 + .9 * np.floor((q - WRAPS[0]) / .0152)) * .30; f = p % 1
    t = .66 - .40 * st(.45, 1, f) - .20 * bell(around_(g - 2.9), 0, 1.0); wrap = over(inks("wrap", t), .95 * np.maximum(st(.13, .05, f), st(.88, .96, f)), inks("line", np.full(a.shape, .62))); return over(out, k, wrap)
def paint_collar():
    """a: round the neck, b: up. The collar of the sheet lies in the shade of her chin."""
    a, b = across("collar"); g = a * math.tau - math.pi; return inks("white", .46 - .16 * bell(g, 0, .9) + .22 * bell(np.abs(g), 1.9, .5) - .12 * st(.7, 1, b))

# ---------------------------------------------------------------- hat, cords, sword
def paint_hat():
    """a: round the hat (.5 in front), b: 0 at the rim, 1 at the gold ring. Sixteen ribs, between them rows of split straw, each strip a little lighter or darker than the next."""
    a, b = across("hat"); g = (a * 16) % 16; rad = HATR + (RINGR - HATR) * b; cell = np.floor(g); f = g - cell; rows_ = (HATR - rad) / 2.05; k = np.floor(rows_); fr = rows_ - k; rnd = lambda p, q, s: np.modf(np.abs(np.sin(p * 127.1 + q * 311.7 + s * 74.7) * 43758.5453))[0]
    strip = rnd(cell % 16, k, 1); cut = rnd(cell % 16, k, 2); t = .58 + .40 * (strip - .5) + .16 * (rnd(cell % 16, k, 3) > .72) * st(.03, .06, np.abs(f - cut)) - .30 * st(.20, .05, fr) * (.5 + .5 * (strip > .4)) - .14 * st(.018, .006, np.abs(f - cut)); t = t - .10 * st(.35, 1.0, b) + .05 * st(.3, .0, b)
    arc = np.minimum(f, 1 - f) * rad * math.tau / 16; rib = st(1.15, .75, arc); t = np.where(rib > 0, t * (1 - rib) + .66 * rib, t); out = inks("straw", np.clip(t, 0, 1)); edge = st(.55, .20, np.abs(arc - 1.25)); half = np.abs(f - .5) * rad * math.tau / 16; out = over(out, .55 * edge, "6b4a2e"); out = over(out, .34 * st(.5, .2, half) * st(.0, .12, b), "7a5836")
    return over(out, .55 * st(.985, 1.0, b) + .35 * st(.030, .0, b), "6b4a2e")
def paint_under():
    """The inner side of the hat, in its own shade: ribs that run to the middle."""
    a, b = across("under"); f = (a * 16) % 1; rad = HATR * (1 - b) + 12; arc = np.minimum(f, 1 - f) * rad * math.tau / 16; t = .50 - .34 * st(.15, .8, b) + .05 * np.sin(b * 150) + .05 * np.sin(a * 210); return over(inks("under", t), .6 * st(.9, .35, arc), "4b3527")
def paint_hatband():
    """A strip of thin pale blue silk that is turned once: the shaded side changes from one edge to the other. b: 1 at the ring, 0 at the end."""
    a, b = across("hatband"); v = 1 - b; line = np.interp(v, [0, .10, .32, .44, .56, .75, 1], [.95, .55, .05, .0, .35, .62, .55]); dark = np.where(v < .44, st(.02, -.02, a - line), st(-.02, .02, a - line)); t = .72 - .58 * dark * np.interp(v, [0, .5, 1], [1, 1, .62]) + .08 * np.sin(math.tau * 1.5 * a + 5 * v); return over(inks("band", t), .5 * st(.055, .030, np.minimum(a, 1 - a)), "7d909e")
PLAITS = 20                                             # so many crossings the field of the cord holds, one above the other
def lobe(p, q): return (q - .5 * (p > 0) - .85 * (1 - np.abs(p)) ** 1.15) % 1          # how far along its lobe a place of a braid is. p: across (-1 to 1), q: along, in crossings
def paint_rope():
    a, b = across("rope"); p, q = 2 * a - 1, b * PLAITS; m = .17 * np.sin(math.tau * (q + .10)); d = p - m; p_ = np.where(d > 0, d / (1 - m), d / (1 + m)); f = lobe(p_, q); w = np.abs(p_); dark = np.maximum(st(.16, .06, np.minimum(f, 1 - f)), st(.10, .03, w)); fine = .22 * st(.07, .02, np.abs(f - .5)) * st(.15, .3, w)
    return over(inks("cord", .58 - .36 * st(.55, 1, f) + .52 * bell(f, .30, .15) * bell(w, .55, .28) - fine), .88 * dark, "0c0b0f")
def paint_grip():
    """a across, b up (the cap). Black wrapping that leaves a row of pale lozenges."""
    a, b = across("grip"); x, y = (a - .5) * 21, 282 - 101 * b; k = np.round((y - 191) / 10.2); dy = y - 191 - 10.2 * k; d = np.abs(x) / 3.5 + np.abs(dy) / 4.6; out = inks("cord", .46 + .16 * np.cos(x * .4) - .30 * st(.16, .05, np.abs((np.abs(x) / 9 + np.abs(((y - 191) / 10.2) % 1 - .5) * 2) % 1 - .5))); return over(out, st(1.06, .92, d), inks("wrap", .62 - .5 * st(.5, 1, d)))
def paint_steel():
    """a across the blade (0 the back, 1 the edge), b up (1 at the guard)."""
    a, b = across("steel"); py = 636 - 336 * b; t = np.where(a < .44, .24 + .10 * np.sin(py * .03), .76 - .22 * st(.95, .5, b) * (b > .5)); t = t + .5 * st(.07, .02, a) + .30 * st(.05, .02, np.abs(a - .45)) + .18 * bell(a, .62 + .03 * np.sin(py * .5) + .02 * np.sin(py * .23), .05) + .2 * bell(py, 455, 22); return inks("steel", np.clip(t, 0, 1))
def paint_saya():
    """a: across (0 its hollow side, 1 its full side), b: 1 at the mouth, 0 at the end. Pale grey lacquer, black cords wound in crosses, one red band, gold at both ends."""
    a, b = across("saya"); py = 637 - 353 * b; out = inks("sheath", .56 + .36 * bell(a, .24, .08) - .44 * st(.74, .90, a) - .2 * st(.10, .0, a)); wound = np.zeros(a.shape); t = np.full(a.shape, .5)
    for y0, y1 in ((330, 346), (347, 360), (400, 420)):
        on = (py > y0) & (py < y1); m, h = (y0 + y1) / 2, (y1 - y0) / 2; x = 2 * a - 1; q = np.minimum(np.abs((py - m) / h - .62 * x), np.abs((py - m) / h + .62 * x)); wound = np.maximum(wound, on * st(.44, .36, q)); t = np.where(on, .62 - .5 * st(.15, .36, q), t)
    out = over(out, st(.8, .3, np.abs(py - 364.5) - 3.3), inks("red", .55 + .3 * bell(a, .3, .1))); out = over(out, wound, inks("cord", t)); gold = np.maximum(st(294.6, 293.8, py), st(608, 609, py + 7 * (np.abs(a - .5) < .0) - 9 * np.sqrt(np.clip(1 - ((a - .5) / .22) ** 2, 0, 1)))); return over(out, gold, inks("gold", .55 + .35 * bell(a, .28, .12) - .35 * st(.72, .95, a)))
def paint_gourd():
    """Dark polished brown with one bright light on each bulb, for each side one sees it from. a: round it, b: up."""
    a, b = across("gourd"); g = (a * 3) % 1; t = .44 + .14 * bell(g, .45, .25) - .22 * st(.35, .0, b) + .05 * np.sin(a * 60) * .3; out = inks("gourd", np.clip(t, 0, 1)); spot_ = np.maximum(st(1.1, .75, np.hypot((g - .42) / .085, (b - .44) / .050)), st(1.1, .75, np.hypot((g - .42) / .070, (b - .78) / .034))); return over(out, .85 * spot_, "e9c9ba")

# ---------------------------------------------------------------- hair
def on_crown_(az, py): lo = low_row(az); return spot_in("crown", (az + 180) / 360, (lo - py) / (lo - CTOP))
def paint_crown():
    """Combed back to the low knot: all lines run towards it. Under the brim lies the shade of the hat, below it a broken light."""
    a, b = across("crown"); az = a * 360 - 180; lo = np.interp(az, np.linspace(-180, 190, 300), [low_row(q) for q in np.linspace(-180, 190, 300)]); r = lo - (lo - CTOP) * b; x, y, _ = places(lambda p, q: (lambda z_: crown(z_, low_row(z_) - (low_row(z_) - CTOP) * q))(360 * p - 180), a, b, 145, 65); x, y = x / PX, y / PX
    up_ = st(116, 106, r); way = np.arctan2(r - 152, np.hypot(x * .55, y - 34) + 4); seam = np.zeros(a.shape); light = np.zeros(a.shape)
    for k in range(13): m = -1.15 + .17 * k; d = way - m - .03 * np.sin(y * .12 + 2 * k); seam = np.maximum(seam, st(.030, .009, np.abs(d)) * (.4 + .6 * ((k * 5) % 7) / 6)); light = np.maximum(light, bell(d, .085, .045) * (.35 + .65 * ((k * 3) % 4) / 3))
    shade_ = st(121 + 5 * st(0, 20, y) + 7 * st(15, 35, y), 112, r); hairs = grain(way * 95, 1); gloss = bell(r, 137 + 3 * np.sin(way * 17), 6.5) * st(-.25, .55, hairs)
    rise = np.radians(az) * 11.5 + .12 * np.sin(r * .3); high_ = np.zeros(a.shape)          # above the line of the brim the hair runs up into the knot
    for k in range(-36, 37, 2): high_ = np.maximum(high_, st(.16, .05, np.abs(rise - k - .5 * math.sin(k * 3.1))) * (.4 + .6 * ((k * 5) % 7) / 6))
    seam = seam * (1 - up_) + .8 * high_ * up_; hairs = hairs * (1 - up_) + grain(rise * 6, 3) * up_; light = light * (1 - up_); t = .50 + .24 * light * st(118, 130, r) + .44 * gloss - .46 * seam + .11 * hairs - .20 * shade_ * (1 - .5 * up_); return inks("hair", np.clip(t, 0, 1))
def paint_piece(i):
    """A lock of the fringe: dark under the brim, then a light that breaks up, and lines that run to its tip."""
    a, b = across(f"piece{i}"); g = np.array(piece_grid(i, 33, 17)); x, z = (larger(g[..., k], a, b) for k in (0, 2)); c, r = x / PX + 204, 724 - z / PX; wide = larger(np.linalg.norm(g[:, -1] - g[:, 0], axis=-1)[:, None].repeat(2, 1), a, b); seam = np.zeros(a.shape)
    for k, m in enumerate((.22, .46, .70)): seam = np.maximum(seam, st(.040, .012, np.abs(a - m - .05 * np.sin(3 * b + i + k))) * st(.0, .25, b) * st(1, .8, b) * (.55 + .45 * ((k + i) % 2)))
    brim = 119.5 - .006 * (c - 204) ** 2; hairs = grain(a * (26 if i != 4 else 20) + .8 * np.sin(3 * b), i + 1); gloss = bell(r, 122.5 + 1.8 * np.sin(c * .5 + i), 5.0) * st(-.35, .45, hairs); t = .45 - .14 * st(brim - 3, brim - 9, r) + .52 * gloss + .12 * hairs + .10 * bell(a, .36, .16) - .36 * seam + .12 * bell(r, 139, 4) * st(0, .5, hairs); return inks("hair", np.clip(t - .22 * st(.0012, .0004, np.minimum(a, 1 - a) * wide), 0, 1))
def paint_lock():
    """A strand seen from its broad side: lines that run along it, lighter in the middle."""
    a, b = across("sidelock"); d = np.zeros(a.shape)
    for k in range(5): m = .12 + .19 * k + .03 * np.sin(4 * b + k); d = np.maximum(d, st(.030, .010, np.abs(a - m)) * st(.02, .2, b) * st(1, .7, b) * (.4 + .3 * (k % 2)))
    return inks("hair", np.clip(.44 + .16 * bell(a, .42, .20) - .44 * d + .46 * (bell(b, .30, .10) + .6 * bell(b, .66, .07)) * st(-.3, .5, grain(a * 24 + .8 * np.sin(4 * b), 2)) + .12 * grain(a * 30 + .8 * np.sin(4 * b), 2), 0, 1))
def paint_knot(field, lines, shine):
    """A knot of hair gathered above and below: seams run over it like the lines of a melon; a light lies high on it, sharp on the smooth one on top."""
    a, b = across(field); f = (a * lines + .10 * np.sin(6 * b)) % 1; t = .42 + .24 * bell(f, .5, .17) - .42 * st(.13, .04, np.minimum(f, 1 - f)) - .14 * st(.30, .0, b) + .06 * grain(a * 90); t = t + .56 * st(.090, .030, np.abs(b - .70 - .025 * np.sin(a * 9 * math.tau))) * st(.1, .5, np.sin(a * math.tau * lines + 1)) * shine; return inks("hair", np.clip(t, 0, 1))

def drawing():
    """The whole picture without the plain fields, row 0 at the bottom."""
    out = np.ones((WIDE_, WIDE_, 3)); made = dict(hat=paint_hat, under=paint_under, blouse=paint_blouse, frontp=paint_frontp, backp=paint_backp, drape=paint_drape, tube=paint_tube, hips=paint_hips, sash=paint_sash, leg=paint_leg, boot=paint_boot, arm=paint_arm, crown=paint_crown, lining=paint_lining, topbun=lambda: paint_knot("topbun", 15, 1), napebun=lambda: paint_knot("napebun", 15, .7), sidelock=paint_lock, collar=paint_collar, rope=paint_rope, grip=paint_grip, steel=paint_steel, saya=paint_saya, hatband=paint_hatband, gourd=paint_gourd, **{f"piece{i}": (lambda i=i: paint_piece(i)) for i in range(len(PIECES))})
    for n, f in made.items(): x, y, w, h = FIELD[n]; out[y:y + h, x:x + w] = f()
    return np.clip(out, 0, 1)
