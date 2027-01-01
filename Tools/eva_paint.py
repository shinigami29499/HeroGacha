"""eva_paint.py: Eva's picture (palette.png, 2048 wide). The lower left corner holds the plain fields of all colours; the rest is painted: the skirt with the black flowers along its hem, the hair. Painted folds and strands stay sharp however few corners the mesh has.
Run by make_eva.py after eva_shape.py. Row 0 of every field is its lower edge in the picture. The way of painting comes from celestia_paint.py."""
WIDE_ = 2048; CELL = 64          # one plain field
FIELD = dict(skirt=(0, 1408, 2048, 640), skirtin=(0, 1248, 2048, 160), crown=(0, 512, 1024, 256), wall=(512, 0, 768, 512), strand=(1280, 0, 256, 512))          # left, lower edge, width, height
ROUNDS = dict(crown=.03)          # these run once round her: how much of the beginning is painted again behind the end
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

# ---------------------------------------------------------------- the skirt: white cloth with soft folds, black flowers with leaves along the hem
def on_skirt(u, v): return spot_in("skirt", u / OVERLAP, 1 - v)
def on_lining(u, v): return spot_in("skirtin", u / OVERLAP, 1 - v)
def leaf_mask(x, y, x0, y0, x1, y1, w):
    """A pointed leaf from its foot (x0, y0) to its tip (x1, y1); w: its half width in pixels."""
    dx, dy = x1 - x0, y1 - y0; L2 = dx * dx + dy * dy; t = np.clip(((x - x0) * dx + (y - y0) * dy) / L2, 0, 1); d = np.hypot(x0 + dx * t - x, y0 + dy * t - y); return st(1.2, -.4, d - w * np.sin(np.pi * t) ** .8)
FLOWERS = [(k / 11 + (.012 if k % 2 else -.008), .060 if k % 3 != 1 else .040, k * 1.7) for k in range(11)]          # place round the hem (u), size in metres, turn
def paint_skirt():
    a, b = across("skirt"); u, v = a * OVERLAP, 1 - b; x, y = a * 2044, b * 636
    fold = .5 + .5 * np.cos(math.tau * (15 * u + .35 * np.sin(math.tau * 3 * u) + .2 * np.sin(math.tau * 7 * u))); big = .5 + .5 * np.cos(math.tau * (5 * u + .3))
    up = .86 - .20 * fold ** 1.5 * st(.05, .6, v) - .10 * big * st(.3, .9, v) - .22 * st(.10, .0, v) + .05 * st(.9, 1.0, v)
    out = inks("white", up); out = out * (1 - .10 * big[..., None] * st(.6, 1, v)[..., None]) + rgb("dcd6e6") * (.10 * big[..., None] * st(.6, 1, v)[..., None])
    for k, (fu, size, turn_) in enumerate(FLOWERS):
        px = 1.26; R = size * 1000 * px; xc = fu * 2044 / OVERLAP; yc = R + 24 + 10 * math.sin(k * 2.3)
        for shift in (0, -2044 / OVERLAP * 1.0, 2044 / OVERLAP * 1.0):
            xs = xc + shift
            if xs + 3 * R < 0 or xs - 3 * R > 2044: continue
            dx, dy = x - xs, y - yc; r = np.hypot(dx, dy); th = np.arctan2(dy, dx)
            for la, ld, lw in ((2.55, 1.9, .22), (.62, 1.8, .20), (-.30, 1.8, .18), (1.35, 1.75, .18)):
                ang = la + turn_ * .3; x1, y1 = xs + math.cos(ang) * R * ld, yc + math.sin(ang) * R * ld * .85; out = drawn_over(out, .88 * leaf_mask(x, y, xs + math.cos(ang) * R * .8, yc + math.sin(ang) * R * .8, x1, y1, R * lw), "5a5e64")
            petal = R * (.60 + .40 * np.abs(np.cos(2.5 * (th + turn_))) ** .5); inside = st(1.5, -1.0, r - petal)
            flower = inks("flower", .50 + .30 * np.clip(r / R, 0, 1.2) - .20 * st(.5, 1.0, np.abs(np.sin(5 * (th + turn_))) ** 2) * (r > .25 * R))
            out = out * (1 - inside[..., None]) + flower * inside[..., None]
            out = drawn_over(out, st(1.5, -1.0, r - .18 * R), "d8d4cc"); out = drawn_over(out, st(1.2, -.8, np.abs(r - .30 * R)) * .55 * (r > .2 * R), "9a9386")
    return out
def paint_lining():
    a, b = across("skirtin"); u = a * OVERLAP; fold = .5 + .5 * np.cos(math.tau * (9 * u + .3 * np.sin(7 * u))); return inks("lining", .66 - .24 * fold ** 2 - .16 * st(.3, 0, b))

# ---------------------------------------------------------------- hair: black with a blue shine and blue ends, soft broken light, few thin lines
def fine_hair(x): return .030 * np.sin(x / .0013) + .050 * np.sin(x / .0031 + 1) + .060 * np.sin(x / .0072 + 2) + .070 * np.sin(x / .0125 + .5)          # x in metres across the strands
def on_crown_(az, el): lo = low_edge(az); return spot_in("crown", (az + 180) / 360, (el - lo) / (90 - lo))
def paint_crown():
    a, b = across("crown"); az = a * 360 - 180; az = (az + 180) % 360 - 180; lo = np.interp(np.abs(az), (0, 20, 40, 56, 74, 88, 100, 125, 180), (-24, -24, -24, -30, -38, -46, -54, -58, -60)); el = lo + (90 - lo) * b; A_ = np.abs(az); X = az * np.cos(np.radians(np.clip(el, 0, 89))) * .00172
    lines = 0 * a
    for c0, c1, w, much in ((170, 172, 1.2, .6), (152, 146, 1.0, .5), (134, 122, 1.2, .55), (112, 100, 1.1, .5), (88, 80, 1.0, .5), (66, 60, .9, .45), (44, 40, .9, .4), (24, 20, .8, .4)): c = c1 + (c0 - c1) * st(5, 80, el); lines = np.maximum(lines, much * st(w, w * .35, np.abs(A_ - c) * np.maximum(.25, np.cos(np.radians(np.clip(el, 0, 88))))) * st(84, 74, el))
    saw = lambda t: np.abs((t / math.pi) % 2 - 1); shine = bell(el, 30 + 4 * np.sin(np.radians(az) * 5), 7 + 5 * saw(np.radians(az) * 21)) * st(-.55, -.1, np.sin(np.radians(az) * 7 + 1.3)) + .6 * bell(el, 55, 7) * st(.1, .5, np.sin(np.radians(az) * 5 + .4))
    part = st(.0030, .0012, np.abs(np.sin(np.radians(az)) * np.cos(np.radians(el)) * .1060)) * (A_ < 90) * st(40, 46, el)
    return inks("hair", .50 + .40 * shine + fine_hair(X) * .8 - .30 * st(-16, -40, el) - .62 * lines - .50 * np.clip(part, 0, 1))
def on_wall(u, z): return spot_in("wall", (u + 1) / 2, (z - .58) / .87)
def paint_wall():
    a, b = across("wall"); u, z = 2 * a - 1, .58 + .87 * b; lines = .5 + .5 * np.cos(math.tau * (23 * u + .6 * np.sin(math.tau * (z * 1.3 + .3 * np.sin(5 * u))))); lines2 = .5 + .5 * np.cos(math.tau * (11 * u + 1.5 * z))
    shine = bell(z, 1.20 + .02 * np.sin(11 * u), .04 + .03 * np.abs(((u * 13) % 2) - 1)) * st(-.3, .2, np.sin(12 * u)) + .6 * bell(z, .86 + .03 * np.sin(9 * u), .05) * st(-.3, .4, np.sin(7 * u + 1))
    return inks("hair", .52 + .30 * shine + fine_hair(u * .2) * .8 - .50 * lines ** 3 - .22 * lines2 ** 2 - .20 * st(1.36, 1.42, z), tip=.95 * st(1.02, .72, z))

def on_strand(c, u, dark_=0): return spot_in("strand", (.02 + .46 * (.5 + .5 * c)) + .5 * dark_, 1 - u)
def paint_strand():
    """One lock with fine lines along it, darker at both edges. Left half the light hair, right half the hair behind it."""
    a, b = across("strand"); u = 1 - b; right = a >= .5; c = np.clip(((a - .5 * right) - .02) / .46, 0, 1); lines = [(tapered([(c0, u0), (c0 + d, (u0 + u1) / 2), (c1, u1)], w), m) for c0, c1, u0, u1, d, w, m in ((.30, .40, .02, .90, .05, .030, .60), (.52, .55, .22, .99, -.03, .026, .48), (.72, .66, .0, .86, .05, .032, .58))]
    shine = bell(u, .50 + .05 * np.sin(5 * c), .060 + .045 * np.abs(((c * 7) % 2) - 1)) * st(-.3, .3, np.sin(9 * c + .4)); up = .62 + .36 * shine + fine_hair(c * .030) - .62 * strokes(lines, c, u, soft=.75) - .80 * np.maximum(st(.16, .03, c), .55 * st(.90, 1, c)) - .12 * u; tip_ = .85 * st(.50, 1, u)
    return np.where(right[..., None], inks("mid", up - .10), inks("hair", up, tip=tip_))

def drawing():
    """The whole picture without the plain fields, row 0 at the bottom."""
    out = np.ones((WIDE_, WIDE_, 3)) * .8; made = dict(skirt=paint_skirt, skirtin=paint_lining, crown=paint_crown, wall=paint_wall, strand=paint_strand)
    for n, f in made.items(): x, y, w, h = FIELD[n]; out[y:y + h, x:x + w] = f()
    return np.clip(out, 0, 1)
