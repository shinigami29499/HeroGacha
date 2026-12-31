"""solenne_shape.py: what was measured on Solenne's sheet: colours, trunk, skirt, sleeves and the ways of her hair, as places of the fight body in metres. Run by make_solenne.py after the ways into the grown body (T, L, A, H, G, SV)."""
# ---------------------------------------------------------------- colours: plain, shade, light. The light of the game makes pale colours brighter (measured on Reinhart), so white and hair are a step darker than on the sheet.
SHADED = dict(skin=("fdeadc", "e6b3a3", "ffefe2"), white=("e0dcdf", "a39fb7", "f1eeed"), lining=("bab6c4", "948e9f", "cbc8d2"), veil=("dfdbdf", "aea6b9", "eeebec"), gold=("ae834d", "704a2d", "f2d49c"), carve=("80582f", "54361f", "a87c48"),
              hair=("ec7c4c", "b9492f", "fca66e"), mid=("dd6a40", "a83e2a", "f0875a"), deep=("bf5034", "83301f", "d96a45"), peach=("efa56e", "cd7a4c", "fbc592"), line=("7d6a72", "5c4a54", "9c8a92"), petal=("ecebee", "bdb8c8", "f8f7f8"), sole=("9a6d42", "5f3f28", "b98a58"), flush=("f3cfc2", "dba596", "f8dcd0"))
TIPS = dict(hair=("f29db4", "cf6f93", "fbbecd"), mid=("eb93ae", "c4688d", "f5adc1"), deep=("d0718f", "9c4a6c", "e08ca6"), peach=("f0b29c", "d58d80", "f8cbb8"), veil=("eed8d1", "cdb0ae", "f5e5df"))          # what a field runs into: hair at its ends, the sleeve where the arm shows through
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS); SPOT, LENGTH = {}, {}
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])
_c = lambda z, zs, xs: float(np.interp(z, zs, xs))
g_ = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
def flow(points, n):
    """A strand through all its points, its rings evenly far apart, so that a curl at the end stays round and is not cut short."""
    P = np.array([tuple(p) for p in points], float); t = np.linspace(0, len(P) - 1, 24 * len(P)); i = np.minimum(t.astype(int), len(P) - 2); u = (t - i)[:, None]; g = lambda k: P[np.clip(i + k, 0, len(P) - 1)]; a, b, c, d = g(-1), g(0), g(1), g(2)
    q = .5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3); far = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]; e = np.linspace(0, far[-1], n); return np.stack([np.interp(e, far, q[:, k]) for k in range(3)], 1)
def even(zs, xs):
    """A smooth way through measured values, without corners."""
    q = np.linspace(zs[0], zs[-1], 400); t = np.array([curve(float(z), list(zs), list(xs)) for z in q]); return lambda z: float(np.interp(z, q, t))

# ---------------------------------------------------------------- trunk: height, front, back, half width
TRUNK = [(.700, -.076, .074, .122), (.74, -.082, .078, .128), (.78, -.086, .082, .132), (.82, -.089, .083, .132), (.86, -.092, .079, .127), (.90, -.095, .069, .116), (.93, -.096, .060, .105), (.96, -.096, .051, .092), (.985, -.096, .047, .0835), (1.00, -.096, .046, .0815), (1.02, -.098, .046, .083),
         (1.04, -.106, .048, .089), (1.06, -.122, .051, .0965), (1.08, -.134, .055, .104), (1.10, -.1405, .060, .110), (1.12, -.1395, .065, .1135), (1.14, -.129, .070, .1135), (1.16, -.1115, .073, .1115), (1.18, -.092, .074, .109), (1.20, -.072, .073, .107), (1.222, -.052, .069, .102), (1.238, -.040, .060, .094), (1.248, -.0345, .053, .080), (1.256, -.031, .047, .056), (1.263, -.0275, .042, .0365), (1.275, -.0255, .0395, .0325), (1.296, -.0250, .0380, .0305)]
Z = [r[0] for r in TRUNK]; ROUNDED = .88
def trunk_at(z): return (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = trunk_at(z); s, c = math.sin(a), math.cos(a); x = math.copysign(abs(s) ** ROUNDED, s) * (w + off); y = (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off)
    if c > 0: y += .006 * g_(x, 0, .018) * g_(z, 1.115, .034) - .0085 * g_(abs(x), .054, .034) * g_(z, 1.096, .040)          # the breasts, with a soft hollow between them
    return T(x, y, z)
def angle(x, z, behind=False, off=0): w = list(trunk_at(z))[2] + off; a = math.asin(min(1, abs(x) / w) ** (1 / ROUNDED)); return math.copysign(math.pi - a if behind else a, x if x else 1)
def angle_y(y, z): f, b, w = trunk_at(z); c = ((f + b) / 2 - y) / ((b - f) / 2); return math.acos(max(-1, min(1, math.copysign(abs(c) ** (1 / ROUNDED), c))))
def front(x, z, off=0, behind=False): return around(z, angle(x, z, behind, off), off)

# ---------------------------------------------------------------- the skirt: open over her left leg. u runs from the rear edge of the slit (0) round behind her to its front edge (1).
CHAINS, ROWS, CTOP = 22, 6, .978
EZ = (.111, .20, .28, .344, .43, .56, .62, .70, .794, .86, .893, .93, .980)
REARX, REARY = (.200, .202, .202, .187, .165, .1515, .144, .135, .115, .100, .087, .080, .076), (.113, .108, .098, .0885, .065, .035, .007, -.015, -.045, -.057, -.064, -.070, -.072)
FROX, FROY = (-.116, -.109, -.105, -.096, -.072, -.012, .012, .034, .067, .078, .084, .078, .074), (-.088, -.0895, -.091, -.0915, -.0895, -.085, -.084, -.083, -.080, -.076, -.066, -.072, -.074)
OZ = (.11, .207, .28, .35, .457, .55, .62, .70, .80, .86, .90, .94, .96, .980)
WIDE, FORE, BEHIND = (.343, .312, .280, .245, .208, .185, .170, .165, .157, .145, .127, .115, .104, .092), (-.190, -.172, -.158, -.146, -.132, -.121, -.118, -.113, -.112, -.112, -.112, -.1065, -.1045, -.100), (.300, .280, .255, .2235, .178, .140, .124, .115, .103, .090, .077, .064, .057, .050)
HEMU = (0, .02, .04, .065, .12, .16, .20, .235, .27, .34, .41, .445, .48, .53, .57, .64, .714, .78, .85, .88, .91, .95, 1); HEMZ = (.106, .118, .140, .180, .172, .150, .128, .117, .134, .110, .134, .117, .128, .155, .172, .190, .197, .188, .170, .157, .130, .124, .120)
hem = even(HEMU, HEMZ); _rx, _ry, _fx, _fy = (even(EZ, q) for q in (REARX, REARY, FROX, FROY)); _wide, _fore, _behind = (even(OZ, q) for q in (WIDE, FORE, BEHIND))
PLEATS = ((.108, -1), (.224, -1), (.456, 1), (.574, 1), (.880, -1))          # where a fold lies over the next: place, and the side its shade falls to
def pleat(u, k=.030):
    """Up to 1 right beside the edge of a fold, in its shade; falls off to the side."""
    return max(max(0, math.exp(-(d * (u - p)) / k) if d * (u - p) >= 0 else 0) for p, d in PLEATS)
# Painted folds, read on the sheet enlarged 3.6 times (a pixel is .625 mm, the floor lies 1.008 m under the top of the cut): place aside, place down, half width; how dark (below 0: light).
FRONTFOLDS = [([(350, 230, 50), (370, 280, 62), (370, 330, 48), (352, 385, 6)], .50), ([(410, 400, 30), (378, 500, 30), (335, 620, 22), (303, 760, 12), (280, 860, 4)], .45), ([(228, 100, 7), (221, 200, 10), (212, 350, 9), (205, 520, 7)], .45), ([(278, 90, 10), (273, 180, 12), (275, 280, 10), (295, 400, 7)], .42),
              ([(125, 330, 12), (135, 500, 28), (138, 640, 36), (160, 720, 12), (172, 790, 3)], .55), ([(140, 740, 10), (95, 900, 30), (60, 1050, 40), (20, 1300, 45)], .60), ([(219, 470, 4), (205, 600, 10), (180, 750, 16), (145, 950, 15), (120, 1100, 8)], .50), ([(245, 850, 8), (175, 960, 16), (85, 1110, 26), (30, 1290, 30)], .50),
              ([(490, 110, 10), (530, 180, 8), (577, 260, 12), (606, 450, 8), (628, 700, 12), (668, 1000, 20), (705, 1300, 20)], .50), ([(337, 90, 8), (342, 180, 8), (330, 250, 5)], .40), ([(388, 90, 6), (378, 190, 5)], .35), ([(440, 90, 9), (432, 190, 9), (428, 320, 5)], .42), ([(470, 110, 6), (440, 260, 8), (415, 430, 10), (370, 620, 9), (330, 740, 6)], .32), ([(288, 300, 6), (318, 355, 7), (352, 398, 8), (400, 352, 6), (430, 300, 5)], -.16)]
BACKFOLDS = [([(-73, 370, 60), (-73, 500, 55), (-68, 650, 35), (-55, 790, 6)], .50), ([(69, 390, 52), (67, 550, 40), (62, 700, 20), (67, 850, 4)], .50), ([(2, 760, 5), (2, 900, 36), (-1, 1000, 22), (-3, 1060, 4)], .42), ([(-95, 860, 5), (-101, 1100, 28), (-97, 1420, 40)], .45), ([(85, 960, 5), (89, 1200, 32), (92, 1420, 46)], .45),
             ([(-231, 420, 14), (-218, 650, 36), (-201, 850, 26), (-193, 970, 6)], .50), ([(-258, 760, 6), (-288, 1000, 26), (-333, 1300, 50)], .60), ([(232, 420, 14), (219, 650, 38), (217, 850, 22), (222, 960, 6)], .50), ([(252, 800, 6), (257, 1050, 26), (287, 1300, 46)], .60), ([(-1, 250, 8), (5, 350, 10), (3, 480, 5)], .35)]
SIDEFOLDS = [([(110, 440, 16), (145, 600, 30), (175, 800, 26), (210, 960, 14), (235, 1060, 4)], .50), ([(118, 850, 6), (175, 1000, 14), (238, 1150, 16), (322, 1350, 14)], .55), ([(198, 620, 6), (250, 800, 22), (330, 1020, 38), (400, 1260, 36)], .55), ([(5, 540, 6), (75, 720, 12), (150, 1000, 12), (190, 1300, 14)], .35), ([(-80, 100, 8), (-55, 220, 8), (-30, 330, 5)], .35)]
def skirt(u, z, off=0):
    w, f, b = _wide(z), _fore(z), _behind(z); mid, d = (f + b) / 2, (b - f) / 2; e0, e1 = (_rx(z), _ry(z)), (_fx(z), _fy(z))
    low = step(.88, .35, z); a0 = math.atan2(e0[0] / w, (mid - e0[1]) / d) - deg(13) * low; a1 = math.atan2(e1[0] / w, (mid - e1[1]) / d) + deg(8) * low; a = a0 + (math.tau + a1 - a0) * u
    wave_ = .0060 * step(.76, .30, z) * math.cos(math.tau * 9 * u + .6) - .0120 * step(.72, .25, z) * pleat(u, .022) + off
    P_ = lambda q, o: np.array((math.sin(q) * (w + o), mid - math.cos(q) * (d + o))); p = P_(a, wave_)
    for e, q, t in ((e0, a0, u), (e1, a1, 1 - u)): n = P_(q, 0) - np.array((0, mid)); n /= np.linalg.norm(n); p = p + (np.array(e) + n * off - P_(q, 0)) * max(0, 1 - t / .11) ** 1.6
    if z > .60:                                          # never inside hips and thighs
        f, b, w_ = trunk_at(max(z, .74)); m_, d_, o = (f + b) / 2, (b - f) / 2, .0045 + off + .003 * step(.93, .80, z); h = (abs(p[0]) / (w_ + o)) ** (2 / ROUNDED) + (abs(p[1] - m_) / (d_ + o)) ** (2 / ROUNDED); q = step(.60, .74, z)
        if 0 < h < 1: k = 1 + (h ** (-ROUNDED / 2) - 1) * q; p = np.array((p[0] * k, m_ + (p[1] - m_) * k))
    return float(p[0]), float(p[1]), z
z_ = lambda u, v: CTOP + (hem(u) - CTOP) * v

# ---------------------------------------------------------------- the top of the dress: two pieces from the rosettes into the belt
TOPZ = (1.028, 1.036, 1.044, 1.054, 1.066, 1.080, 1.096, 1.112, 1.128, 1.142, 1.155, 1.165, 1.1735)
def neck_edge(s, z): return _c(z, (1.028, 1.050, 1.080, 1.112, 1.140, 1.160, 1.1735), (-.040 if s > 0 else -.030, -.024 if s > 0 else -.018, .0005, .0225, .0425, .0575, .0660))
def bare_edge(z): return _c(z, (1.028, 1.044, 1.060, 1.080, 1.100, 1.120, 1.140, 1.160, 1.1735), (.024, .012, -.006, -.029, -.042, -.050, -.0545, -.0575, -.0600))
def bodice(s, u, z, off=0):
    """u: 0 at the edge of the neck opening, 1 at the bare side."""
    a0, a1 = angle(neck_edge(s, z), z), angle_y(bare_edge(z), z)
    if z > 1.15: a1 = a1 + (angle(.0880, z) - a1) * step(1.150, 1.170, z)
    puff = .0075 * g_(z, 1.050, .012); fold_ = .0011 * math.cos(math.tau * 5.5 * u) * (step(1.13, 1.16, z) + step(1.075, 1.045, z)); p = around(z, a0 + (a1 - a0) * u, .0042 + puff + fold_ + (.0022 if s > 0 else 0) * step(1.085, 1.06, z) + off); return Vector((p.x * s if a0 >= 0 or s > 0 else -p.x, p.y, p.z))
# the gathers, read on the sheet enlarged twelve times (a pixel is .1875 mm): from the rosettes down, along the neck opening, and up from the belt
GATHERS = {-1: [([(120, 60, 12), (100, 130, 12), (82, 200, 5)], .50), ([(180, 60, 10), (176, 120, 10), (172, 185, 4)], .50), ([(262, 60, 11), (280, 130, 11), (300, 200, 4)], .50), ([(430, 260, 7), (520, 400, 13), (600, 490, 16)], .42), ([(365, 325, 5), (450, 440, 14), (545, 565, 20)], .52), ([(305, 395, 6), (370, 490, 15), (480, 615, 22)], .48), ([(150, 470, 6), (190, 590, 14), (250, 690, 20)], .52), ([(85, 540, 16), (108, 620, 26), (150, 690, 30)], .50), ([(230, 510, 6), (300, 620, 14), (345, 690, 18)], .48), ([(395, 560, 6), (440, 640, 12), (470, 690, 14)], .40), ([(130, 370, 8), (140, 440, 8)], -.22)],
           1: [([(980, 60, 11), (962, 130, 11), (942, 190, 4)], .50), ([(1048, 60, 10), (1056, 120, 10), (1062, 180, 4)], .50), ([(1112, 60, 11), (1140, 130, 12), (1170, 200, 5)], .50), ([(880, 200, 5), (760, 370, 12), (620, 520, 16), (480, 610, 18)], .40), ([(835, 330, 5), (720, 500, 15), (600, 640, 22)], .54), ([(960, 390, 6), (865, 540, 16), (765, 660, 22)], .50), ([(1085, 410, 7), (1052, 540, 18), (1010, 670, 26)], .46), ([(1130, 540, 10), (1090, 620, 20), (1050, 690, 26)], .52), ([(910, 410, 6), (830, 545, 8), (742, 655, 9)], -.26), ([(1130, 330, 10), (1122, 440, 8)], -.22), ([(700, 420, 6), (640, 500, 9), (560, 575, 10)], -.18)]}

# ---------------------------------------------------------------- the painted cloth. Skirt and top have fields of their own in the picture (2048 wide: the skirt fills the upper half, the top a quarter below it), so that their folds stay sharp however few corners the mesh has.
def on_skirt(u, v): return .002 + .996 * u, .998 - .496 * v
def on_top(s, u, z): return (.502 if s < 0 else .752) + .246 * u, .252 + .246 * float(np.interp(z, TOPZ, np.linspace(0, 1, len(TOPZ))))
def st(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def bell(x, mid, wide): return np.exp(-((x - mid) / wide) ** 2)
def strokes(folds, x, y, facing=1, soft=.42, dark=None, light=None):
    """Paints folds as strokes of changing width: dark ones do not add up, light ones lie on top."""
    dark = np.zeros(x.shape) if dark is None else dark; light = np.zeros(x.shape) if light is None else light
    for way, much in folds:
        far = np.r_[0, np.cumsum([math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(way, way[1:])])]; far = far / far[-1]; grows = .30 if way[0][2] > 11 else 0          # a broad shade comes up softly, a thin fold begins at once
        for ((ax, ay, aw), (bx, by, bw)), f0, f1 in zip(zip(way, way[1:]), far, far[1:]):
            w = max(aw, bw) * 1.3 + 2; on = (x > min(ax, bx) - w) & (x < max(ax, bx) + w) & (y > min(ay, by) - w) & (y < max(ay, by) + w)
            if not on.any(): continue
            px, py = x[on], y[on]; dx, dy = bx - ax, by - ay; t = np.clip(((px - ax) * dx + (py - ay) * dy) / (dx * dx + dy * dy), 0, 1); away = np.hypot(ax + dx * t - px, ay + dy * t - py); k = st(1.12, 1.12 - soft, away / (aw + (bw - aw) * t)) * (facing[on] if np.ndim(facing) else 1) * (st(0, grows, f0 + (f1 - f0) * t) if grows else 1)
            if much > 0: dark[on] = np.maximum(dark[on], much * k)
            else: light[on] = np.minimum(light[on], much * k)
    return dark, light
def larger(g, h, w):
    """A coarse grid of numbers, drawn out to h rows and w columns."""
    g = np.asarray(g, float); y, x = np.linspace(0, g.shape[0] - 1, h), np.linspace(0, g.shape[1] - 1, w); i, j = np.minimum(y.astype(int), g.shape[0] - 2), np.minimum(x.astype(int), g.shape[1] - 2); fy, fx = (y - i)[:, None], (x - j)[None]
    return (g[i][:, j] * (1 - fx) + g[i][:, j + 1] * fx) * (1 - fy) + (g[i + 1][:, j] * (1 - fx) + g[i + 1][:, j + 1] * fx) * fy
CURL = [((px - 365) * .000625, 1.008 - py * .000625) for px, py in ((-90, 1282), (-40, 1291), (0, 1300), (60, 1311), (100, 1324), (112, 1336))]          # the edge of the corner that is turned over at the hem in front
def skirt_tones(h=1024, w=2048):
    """Light and warmth of the skirt, row 0 at the belt, column 0 at the rear edge of the slit."""
    us, vs = np.linspace(0, 1, 161), np.linspace(0, 1, 97); g = np.array([[skirt(u, z_(u, v)) for u in us] for v in vs]); x, y, z = (larger(g[..., k], h, w) for k in range(3)); u, v = np.linspace(0, 1, w)[None].repeat(h, 0), np.linspace(0, 1, h)[:, None].repeat(w, 1)
    zz = np.linspace(.10, .99, 400); wide, fore, behind = (np.interp(z, zz, [q(t) for t in zz]) for q in (_wide, _fore, _behind)); a = np.arctan2(x / wide, ((fore + behind) / 2 - y) / ((behind - fore) / 2)); lead, side = np.cos(a), np.abs(np.sin(a)); down = (1.008 - z) / .000625
    dark, light = strokes(FRONTFOLDS, 365 + x / .000625, down, st(.06, .26, lead)); strokes(BACKFOLDS, -x / .000625, down, st(.06, .26, -lead), dark=dark, light=light); strokes(SIDEFOLDS, y / .000625, down, st(.80, .94, side), dark=dark, light=light)
    crease = np.zeros(x.shape)
    for p, d in PLEATS: q = d * (u - p); crease = np.maximum(crease, np.where(q >= 0, np.exp(-q / (.004 + .020 * v)), 0))
    up = .86 + .04 * np.cos(math.tau * 9 * u + .6) * np.minimum(1, v * 1.8) - .46 * crease * st(.16, .55, v) - 1.25 * dark - light
    up -= .34 * st(.075, .008, v) + .46 * (.5 + .5 * np.cos(math.tau * (23 * u + .35 * np.sin(math.tau * 5 * u)) + 1)) ** 4 * st(.10 + .10 * (.5 + .5 * np.sin(math.tau * 7.3 * u)), .03, v)          # gathered under the belt
    up -= .20 * st(.86, 1.0, np.abs(x) / wide)          # the sides turn away from the light
    q = np.interp(z, (.12, .198, .316, .378, .457), (-.262, -.228, -.189, -.138, -.066)); on = (u > .9) & (z < .47); up += on * (.20 * st(q - .001, q + .003, x) - .50 * st(q - .026, q - .003, x) * (x < q))          # the cloth turned over along the front edge
    up -= .70 * (u > .75) * (z < .24) * st(.0008, -.0008, z - np.interp(x, [c[0] for c in CURL], [c[1] for c in CURL])) * (x < CURL[-1][0] + .001)          # under the turned corner one looks at the inner side
    warm = .22 * bell(365 + x / .000625, 265, 75) * bell(down, 640, 190) * (lead > 0) + .16 * bell(x, -.115, .035) * bell(down, 640, 200) * (lead < 0)          # the legs shine a little through the thin cloth
    return np.clip(up, 0, 1), warm
def top_tones(s, n=512):
    """Light of one piece of the top, row 0 at the belt, column 0 at the neck opening."""
    us, hs = np.linspace(0, 1, 49), np.linspace(0, 1, 65); at = lambda t: float(np.interp(t, np.linspace(0, 1, len(TOPZ)), TOPZ)); g = np.array([[tuple(bodice(s, u, at(t))) for u in us] for t in hs]); x, z = larger(g[..., 0], n, n), larger(g[..., 2], n, n); u = np.linspace(0, 1, n)[None].repeat(n, 0)
    dark, light = strokes(GATHERS[s], 618 + x / .0001875, (1.1655 - z) / .0001875, soft=.55); under = 1.090 + .010 * ((np.abs(x) - .058) / .045) ** 2
    return np.clip(.90 - .26 * st(under + .003, under - .003, z) - .26 * st(.80, 1, u) - .16 * bell(z, 1.034, .008) - 1.05 * dark - light, 0, 1)
def cloth_colour(tone, warm=0):
    c = [rgb(q) for q in SHADED["white"]]; t = .8 * tone + .12; a = np.stack([np.interp(t * 1.08 - .04, [0, .46, .60, 1], [c[1][k], c[0][k], c[0][k], c[2][k]]) for k in range(3)], -1); w = np.asarray(warm, float); w = w[..., None] if w.ndim else w
    return a * (1 - w) + a * rgb("ffdccf") * w
def drawing():
    """The whole picture, row 0 at the bottom, without the plain fields in its lower left quarter."""
    a = np.ones((2048, 2048, 3)); a[1024:] = cloth_colour(*skirt_tones())[::-1]
    for s, x in ((-1, 1024), (1, 1536)): a[512:1024, x:x + 512] = cloth_colour(top_tones(s))
    return a

# ---------------------------------------------------------------- the sleeves: they hang from the band on the upper arm. Drawn as they hang on the sheet, the arms lowered; SV and turned_back() bring them to the straight arm of the file.
LOWERED = deg(55); FALLS, FROWS = 9, 5; SHOULDER = (.107, .019, 1.195)
def turned_back(s, q): x, z = q[0] - SHOULDER[0], q[2] - SHOULDER[2]; c, n = math.cos(LOWERED), math.sin(LOWERED); return Vector((s * (SHOULDER[0] + x * c - z * n), q[1], SHOULDER[2] + x * n + z * c))
def hanging_arm(l, up, y): c, n = math.cos(LOWERED), math.sin(LOWERED); return (SHOULDER[0] + l * c + up * n, y, SHOULDER[2] - l * n + up * c)          # l: along the arm, up: to its outer side
FALL = [            # from the outside of the arm backwards round it: the way of the cloth from the band to its edge. The edges together draw the winding line of the sheet.
    [(.223, .020, 1.099), (.270, .017, 1.034), (.308, .015, .975)],
    [(.195, .062, 1.070), (.232, .080, .995), (.268, .097, .912)],
    [(.182, .080, 1.030), (.205, .106, .955), (.232, .138, .880), (.260, .171, .807)],
    [(.170, .082, 1.010), (.178, .108, .915), (.186, .127, .800), (.191, .121, .682)],
    [(.160, .078, 1.000), (.172, .106, .890), (.216, .150, .775), (.268, .206, .665), (.324, .264, .565)],
    [(.150, .068, .990), (.166, .092, .860), (.184, .116, .730), (.224, .164, .585), (.250, .201, .418)],
    [(.147, .046, .985), (.163, .066, .880), (.178, .096, .790), (.188, .116, .700)],
    [(.150, .010, 1.010), (.176, .016, .930), (.206, .042, .856)],
    [(.182, -.018, 1.040), (.226, -.027, .980), (.266, -.031, .924)]]
_F = np.zeros((FALLS, 21, 3))
for i_, way in enumerate(FALL):
    a_ = math.tau * i_ / FALLS; top_ = hanging_arm(.092, .0345 * math.cos(a_), .019 + .0345 * math.sin(a_)); q_ = np.array([top_] + way, float); t_ = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q_, axis=0), axis=1))]; t_ /= t_[-1]
    e_ = np.linspace(0, 1, 21); q_ = np.stack([np.interp(e_, t_, q_[:, k]) for k in range(3)], 1)
    for _ in range(3): q_[1:-1] = (q_[:-2] + 2 * q_[1:-1] + q_[2:]) / 4
    _F[i_] = q_
# The winding edge itself, finer than nine falls can draw it: place round the arm in falls, then where it is.
EDGE = ((0, .308, .015, .975), (.60, .294, .058, .938), (1, .263, .092, .914), (1.45, .223, .092, .868), (2, .262, .171, .807), (2.5, .226, .150, .752), (3, .190, .119, .682), (3.45, .252, .195, .632), (4, .325, .264, .565), (4.33, .278, .221, .505), (4.66, .302, .236, .481), (5, .250, .201, .416), (5.5, .216, .152, .585), (6, .188, .116, .700), (7, .206, .042, .856), (8, .266, -.031, .924), (9, .308, .015, .975))
def edge_at(u):
    c = (u % 1) * FALLS; ks = [q[0] for q in EDGE]; i = max(k for k in range(len(EDGE) - 1) if ks[k] <= c); e = EDGE[:-1]; m = len(e); P_ = [np.array(e[(i + k) % m][1:]) for k in (-1, 0, 1, 2)]; x = (c - ks[i]) / (ks[i + 1] - ks[i]); tight = .85
    m0, m1 = (P_[2] - P_[0]) * .5 * tight, (P_[3] - P_[1]) * .5 * tight; return (2 * x ** 3 - 3 * x * x + 1) * P_[1] + (x ** 3 - 2 * x * x + x) * m0 + (3 * x * x - 2 * x ** 3) * P_[2] + (x ** 3 - x * x) * m1
OUTER = 1
def hung(u, v, off=0):
    q = _hung(u, v)
    if off:
        a = hung(u + .012, v) - hung(u - .012, v); b = hung(u, min(1, v + .04)) - hung(u, max(0, v - .04)); n = np.cross(a, b); n /= np.linalg.norm(n) + 1e-9; q = q + n * off * OUTER
    return q
def _hung(u, v):
    """u: round the arm (0 to 1, from the outside backwards), v: from the band (0) to the edge (1), as it hangs at her left."""
    c = (u % 1) * FALLS; i = int(c) % FALLS; x = c - int(c); r = min(19, int(v * 20)); y = v * 20 - r; P_ = [_F[(i + k) % FALLS, r] * (1 - y) + _F[(i + k) % FALLS, r + 1] * y for k in (-1, 0, 1, 2)]; cat = .5 * (2 * P_[1] + (P_[2] - P_[0]) * x + (2 * P_[0] - 5 * P_[1] + 4 * P_[2] - P_[3]) * x * x + (3 * P_[1] - P_[0] - 3 * P_[2] + P_[3]) * x ** 3)
    return cat + (edge_at(u) - _fall_end(c, i, x)) * v ** 2.6
def _fall_end(c, i, x): P_ = [_F[(i + k) % FALLS, 20] for k in (-1, 0, 1, 2)]; return .5 * (2 * P_[1] + (P_[2] - P_[0]) * x + (2 * P_[0] - 5 * P_[1] + 4 * P_[2] - P_[3]) * x * x + (3 * P_[1] - P_[0] - 3 * P_[2] + P_[3]) * x ** 3)
OUTER = 1 if hung(0, .3, .001)[0] > hung(0, .3)[0] else -1
def sleeve(s, u, v): return turned_back(s, hung(u, v))

# ---------------------------------------------------------------- hair. The crown is one round shape; below it the long hair is a wide bow behind her (u from her right front edge -1 to her left 1).
CROWN, CSIZE = np.array((0, .003, 1.420)), (.1095, .1165, .1215, .108)          # middle; half width, front, back, up
def crown(az, el, off=0):
    a, e = deg(az), deg(el); s, c = math.sin(a), math.cos(a); k = 1 if el > 0 else .8; ce = math.cos(e) ** (1 if el > 0 else .4)
    return (float(s * ce * (CSIZE[0] + off)), float(CROWN[1] - c * ce * ((CSIZE[1] if c > 0 else CSIZE[2]) + off)), float(CROWN[2] + math.sin(e) * (CSIZE[3] + off) * k))
def on_crown(x, y, off=0):
    """The place of the crown straight above (x, y)."""
    q = (x / CSIZE[0]) ** 2 + ((y - CROWN[1]) / (CSIZE[1] if y < CROWN[1] else CSIZE[2])) ** 2; return (x, y, float(CROWN[2] + CSIZE[3] * math.sqrt(max(0, 1 - q)) + off))
def crown_y(x, z, back=False, off=0): q = max(0, 1 - (x / CSIZE[0]) ** 2 - (max(0, z - CROWN[2]) / CSIZE[3]) ** 2); return CROWN[1] + (1 if back else -1) * (CSIZE[2 if back else 1] * math.sqrt(q) + off)
MZ = (.88, .90, .94, .98, 1.02, 1.06, 1.10, 1.14, 1.18, 1.22, 1.24, 1.28, 1.32, 1.36, 1.38, 1.42)
MW, MB, MF = (.130, .155, .200, .222, .243, .242, .226, .216, .198, .163, .148, .129, .121, .1130, .1080, .1070), (.170, .185, .210, .222, .230, .238, .246, .243, .222, .184, .166, .145, .133, .1260, .1235, .1220), (.125, .125, .125, .125, .130, .135, .138, .134, .114, .086, .070, .040, .025, .015, .013, .013)
_mw, _mb, _mf = (even(MZ, q) for q in (MW, MB, MF))
def mane(u, z, off=0): a = u * math.pi / 2; w, b, f = _mw(z), _mb(z), _mf(z); return (math.copysign(abs(math.sin(a)) ** .92, u) * (w + off), f + (b + off - f) * max(0, math.cos(a)) ** .85, z)
def pinkness(x, z): return step(1.145 + .07 * min(1, abs(x) / .25), 1.000 + .06 * min(1, abs(x) / .25), z)
def braid_z(u): return float(np.interp(abs(u), (0, .3, .6, 1), (1.362, 1.382, 1.402, 1.413)))          # the crown braid; the long hair begins under it
def combed_way(a, b, n=9, off=0):
    """The shortest way over the crown between two places on it."""
    c = np.array(CROWN); size = lambda q: np.array((CSIZE[0], CSIZE[1] if q[1] < c[1] else CSIZE[2], CSIZE[3])); n0, n1 = ((np.array(q) - c) / size(q) for q in (a, b)); n0, n1 = n0 / np.linalg.norm(n0), n1 / np.linalg.norm(n1); w = math.acos(max(-1, min(1, float(n0 @ n1)))); out = []
    for t in np.linspace(0, 1, n):
        q = (math.sin((1 - t) * w) * n0 + math.sin(t * w) * n1) / math.sin(w); h = max(0, q[2]); k = math.sqrt(max(0, 1 - h * h)) / (math.hypot(q[0], q[1]) or 1); s_ = np.array((CSIZE[0], CSIZE[1] if q[1] < 0 else CSIZE[2])) + off; out.append((q[0] * k * s_[0], c[1] + q[1] * k * s_[1], c[2] + q[2] * (CSIZE[3] + off)))
    return [tuple(float(v) for v in q) for q in out]
MANES = 7; MU = np.linspace(-.90, .90, MANES); MPZ = (1.375, 1.315, 1.25, 1.18, 1.11, 1.04, .975, .915)          # seven chains of seven pieces
CHAINS_ = {f"Hair_mane{i}": [mane(u, z) for z in MPZ] for i, u in enumerate(MU)}
def brow_y(x, z): return -.094 - .175 * min(.045, max(0, z - 1.380)) + 5.15 * x * x          # the forehead, measured on the finished face
def fringe(x, z, off=0): t = step(1.468, 1.405, z); return (x, crown_y(x, z) * (1 - t) + (brow_y(x, z) - .0065) * t - off, z)
f_ = lambda *q: [fringe(*p) for p in q]
# name, pieces, points, half width, colour. The fringe lies on her forehead; its ends stay within 6 mm of it, because the camera of the game looks down on her.
LOOSE = [("Hair_lock_front0", 2, f_((-.002, 1.500), (-.006, 1.475), (-.010, 1.445), (-.014, 1.410), (-.0165, 1.378)), 0, "hair"), ("Hair_lock_front1", 2, f_((.006, 1.500), (.013, 1.475), (.017, 1.445), (.013, 1.410), (.0040, 1.378)), 0, "hair")]
for s, k in ((1, "3"), (-1, "4")): LOOSE += [(f"Hair_lock_front{k}", 2, f_((s * .020, 1.496), (s * .044, 1.472), (s * .058, 1.440), (s * .063, 1.412), (s * .066, 1.391)), 0, "hair")]
# Broad pieces of hair between two edges, as drawn: the fringe (pieces that overlap, places x and z on the forehead) and one lock on each side. name, one edge, the other edge, how far it lies out.
def smooth_way(q, n): return flow([(x, 0, z) for x, z in q], n)
PIECES = [("Hair_lock_front1", [(.001, 1.506), (.0000, 1.485), (-.0010, 1.460), (-.0020, 1.436), (-.0015, 1.412), (-.0005, 1.393), (.0036, 1.3765)], [(.011, 1.506), (.023, 1.486), (.0305, 1.460), (.0315, 1.436), (.0265, 1.413), (.0175, 1.394), (.0044, 1.3765)], .0012),
          ("Hair_lock_front0", [(-.011, 1.506), (-.022, 1.486), (-.0300, 1.460), (-.0318, 1.436), (-.0290, 1.415), (-.0240, 1.396), (-.0172, 1.3755)], [(.009, 1.506), (.018, 1.486), (.0240, 1.460), (.0215, 1.436), (.0125, 1.414), (-.0010, 1.395), (-.0164, 1.3755)], .0034)]
for s, k in ((1, "3"), (-1, "4")): PIECES += [(f"Hair_lock_front{k}", [(s * .008, 1.506), (s * .046, 1.490), (s * .074, 1.466), (s * .088, 1.440), (s * .090, 1.415), (s * .082, 1.398), (s * .0672, 1.3865)], [(s * .004, 1.506), (s * .021, 1.487), (s * .0290, 1.460), (s * .0325, 1.437), (s * .0420, 1.419), (s * .0520, 1.403), (s * .0664, 1.3865)], .0004),
          (f"Hair_lock_front{k}", [(s * .014, 1.503), (s * .040, 1.483), (s * .0560, 1.458), (s * .0640, 1.434), (s * .0660, 1.415), (s * .0630, 1.402), (s * .0556, 1.3905)], [(s * .012, 1.503), (s * .024, 1.483), (s * .0310, 1.460), (s * .0340, 1.438), (s * .0400, 1.420), (s * .0470, 1.405), (s * .0548, 1.3905)], .0022)]
ks_ = lambda z: math.sqrt(max(.0004, 1 - (max(0, z - CROWN[2]) / CSIZE[3]) ** 2))
def round_head(p): x, y, z = p; qx, qy = x / CSIZE[0], (y - CROWN[1]) / (CSIZE[1] if y < CROWN[1] else CSIZE[2]); return math.atan2(qx, -qy), math.hypot(qx, qy) / ks_(z), z
def off_head(a, k, z): c = math.cos(a); k *= ks_(z); return (float(k * CSIZE[0] * math.sin(a)), float(CROWN[1] - k * c * (CSIZE[1] if c > 0 else CSIZE[2])), float(z))
SIDE_FRONT = [(.010, -.052, 1.5110), (.038, -.066, 1.5020), (.064, -.070, 1.4800), (.080, -.071, 1.4500), (.0850, -.066, 1.4180), (.0845, -.0600, 1.3920), (.0810, -.0570, 1.3700), (.0705, -.0590, 1.3530), (.0520, -.0665, 1.3365)]
SIDE_BACK = [(.010, -.030, 1.5240), (.052, -.016, 1.5120), (.0880, -.003, 1.4860), (.1060, .011, 1.4480), (.1115, .0165, 1.4100), (.1085, .0160, 1.3850), (.1010, .0070, 1.3640), (.0820, -.0230, 1.3450), (.0530, -.0650, 1.3345)]
def side_lock(s, n, m):
    """One broad flat lock: from the parting over the temple to a slanting lower edge with one point at the jaw, ahead of the ear. Rows from the root to the point, each from its front to its rear edge."""
    f, b = flow(SIDE_FRONT, n), flow(SIDE_BACK, n); out = []
    for i in range(n):
        (a0, k0, z0), (a1, k1, z1) = round_head(f[i]), round_head(b[i]); row = []
        for t in np.linspace(0, 1, m): q = off_head(a0 + (a1 - a0) * t, k0 + (k1 - k0) * t + .034 + .020 * math.sin(math.pi * t), z0 + (z1 - z0) * t); row.append((s * q[0], q[1], q[2]))
        out.append(row)
    return out
def glint(p):
    """The band of light round the head, broken and ragged as drawn: 1 where the hair shines."""
    x, y, z = p; a = math.atan2(x, -(y - .003)); mid = 1.4560 + .014 * math.exp(-((abs(a) - 1.75) / .55) ** 2) + .003 * math.sin(5 * a); up, low = .0075 + .0040 * math.sin(13 * a + .5), .0080 + .0055 * math.sin(21 * a) + .0030 * math.sin(9 * a + 1)
    return step(mid - low - .004, mid - low + .002, z) * step(mid + up + .005, mid + up - .002, z) * (.25 + .75 * step(-.5, .15, math.sin(4 * a + .9) + .5 * math.sin(11 * a)))
for s, k in ((1, "L"), (-1, "R")):
    far = .012 if s > 0 else 0                              # her left braid lies a little further back: from her left the long hair hides it, as on the sheet
    LOOSE += [(f"Hair_lock_long{k}", 4, [tuple(q) for q in np.mean([[(s * x, y, z) for x, y, z in flow(e, 14)] for e in (SIDE_FRONT, SIDE_BACK)], 0)], 0, "hair"),
              (f"Hair_loose{k}", 5, [(s * .086, .096, 1.374), (s * .106, .120, 1.345), (s * .130, .142, 1.314), (s * .155, .165, 1.280), (s * .1735, .184, 1.246), (s * .1770, .188, 1.224), (s * .166, .176, 1.203), (s * .148, .160, 1.190)], .0046, "mid"),
              (f"Hair_braid{k}", 8, [(s * .0900, .026 + far, 1.356), (s * .0790, .036 + far, 1.330), (s * .0735, .041 + far, 1.307), (s * .0725, .043 + far, 1.288), (s * .0750, .044 + far, 1.273), (s * .0800, .044 + far, 1.2625), (s * .0870, .044 + far, 1.2545), (s * .1010, .047 + far * .7, 1.2440), (s * .1130, .052 + far * .5, 1.2240)], .0130, "hair")]
LOOSE += [("Hair_knot0", 5, [(.006, .132, 1.352), (.020, .143, 1.325), (.032, .154, 1.300), (.0385, .172, 1.262), (.036, .200, 1.218), (.024, .224, 1.184)], .0052, "mid"),
          ("Hair_knot1", 5, [(-.006, .132, 1.352), (-.028, .148, 1.303), (-.044, .170, 1.257), (-.051, .200, 1.215), (-.044, .229, 1.180), (-.020, .252, 1.140), (-.002, .256, 1.115)], .0048, "mid")]
for name, n_, pts, _, _ in LOOSE: CHAINS_[name] = [tuple(q) for q in eased(pts)[np.linspace(0, 13, n_ + 1).round().astype(int)]] if n_ != 8 else [tuple(p) for p in pts]

# ---------------------------------------------------------------- the ends of the long hair, read on the back view (enlarged six times: a pixel is .375 mm, the middle at 645, the top at z 1.2668): place under the braid, way, half width, colour, how far it lies out, how far the tip swings backwards.
BACK = [(-.97, [(1120, 260), (1205, 400), (1246, 540), (1262, 640), (1285, 700), (1330, 715), (1362, 690)], .0244, "mid", .000, (0.120, 0.145)),
        (-.86, [(1015, 300), (1100, 420), (1150, 560), (1120, 690), (1075, 770), (1105, 835), (1190, 852)], .0310, "hair", .004, (0.130, 0.190)),
        (-.72, [(960, 300), (1015, 440), (1050, 580), (1000, 720), (940, 810), (960, 890), (1010, 922), (1082, 918)], .0422, "mid", .001, (0.165, 0.222)),
        (-.55, [(900, 300), (940, 440), (965, 580), (940, 700), (880, 800), (866, 880), (884, 920), (916, 926)], .0382, "hair", .005, (0.190, 0.172)),
        (-.40, [(840, 300), (860, 420), (868, 560), (820, 680), (764, 790), (780, 890), (825, 940), (884, 946)], .0396, "mid", .002, (0.185, 0.238)),
        (-.24, [(770, 290), (800, 420), (812, 550), (760, 680), (680, 790), (655, 890), (690, 985), (765, 1016)], .0435, "hair", .006, (0.192, 0.205)),
        (-.08, [(720, 290), (736, 400), (700, 530), (690, 660), (640, 770), (590, 860), (545, 930), (468, 958)], .0409, "mid", .001, (0.190, 0.246)),
        (.06, [(610, 270), (520, 370), (470, 470), (500, 590), (570, 690), (610, 760), (600, 830), (560, 880)], .0382, "hair", .003, (0.200, 0.218)),
        (.20, [(520, 260), (455, 340), (440, 430), (510, 520), (610, 590), (672, 650), (658, 715), (586, 770)], .0316, "hair", .015, (0.205, 0.274)),
        (.30, [(470, 300), (400, 420), (360, 540), (375, 660), (420, 760), (438, 850), (420, 910), (384, 944)], .0396, "mid", .001, (0.185, 0.192)),
        (.45, [(410, 300), (340, 420), (290, 540), (310, 660), (358, 770), (366, 860), (335, 920), (272, 926)], .0409, "hair", .006, (0.170, 0.228)),
        (.62, [(350, 300), (265, 420), (200, 540), (205, 660), (240, 750), (225, 830), (180, 872), (118, 856)], .0409, "mid", .002, (0.145, 0.195)),
        (.80, [(290, 290), (195, 410), (120, 520), (90, 620), (120, 700), (175, 760), (240, 782)], .0316, "hair", .005, (0.135, 0.168)),
        (.95, [(205, 280), (105, 400), (35, 520), (5, 620), (15, 700), (75, 742)], .0250, "mid", .000, (0.115, 0.150)),
        (-.31, [(830, 180), (770, 280), (745, 370), (690, 450), (610, 500)], .0224, "hair", .017, (0.230, 0.264)),
        (.38, [(440, 360), (330, 480), (300, 620), (340, 730), (330, 820), (290, 850)], .0224, "hair", .013, (0.215, 0.250)),
        (-.62, [(950, 380), (1010, 520), (1000, 640), (950, 720), (955, 790), (1010, 815)], .0237, "hair", .013, (0.200, 0.256)),
        (-.12, [(760, 430), (770, 560), (730, 660), (735, 750), (790, 790)], .0211, "hair", .015, (0.225, 0.272))]
def back_way(u0, way, lift, deep):
    """The points of one strand: hidden under the smooth sheet of the long hair, coming out of it where the waves begin, then the way read on the sheet. deep: how far behind her it is before the curl and at its tip. And where each point lies across the hair (u), for its bones."""
    w = [((645 - x) * .000375, 1.2668 - z * .000375) for x, z in way]; across = lambda x, z: math.asin(max(-.97, min(.97, x / _mw(z)))) * 2 / math.pi; u1 = across(*w[0]); pts, us = [], []; under = lambda z: lift - (.017 + lift) * step(1.120, 1.190, z)
    for z in (1.275, 1.225):
        if z < w[0][1] + .030: break
        u = u0 + (u1 - u0) * step(1.36, w[0][1], z); pts.append(mane(u, z, under(z))); us.append(u)
    for i, (x, z) in enumerate(w):
        u = across(x, z); t = i / (len(w) - 1); y = mane(u, z, under(z))[1]; a, b = step(.30, .68, t), step(.66, 1, t); pts.append((x, (y * (1 - a) + deep[0] * a) * (1 - b) + deep[1] * b, z)); us.append(u)
    return pts, us
