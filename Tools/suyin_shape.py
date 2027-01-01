"""suyin_shape.py: what was measured on the owner's sheet of Suyin (work/suyin-owner-2027-01-01/sheet.webp): colours, trunk, panels, legs, sleeves, hat and the ways of her hair, as places of the fight body in metres. Run by make_suyin.py after the ways into the grown body (T, L, A, H, G).
Everything is read in pixels of the sheet (1344 x 756). One pixel is PX metres; the floor is row 724, the middle of the front view column 204, that of the back view 978.5. In the left view column 481 is depth 0, in the right view column 690: there the arm, the knee and the heel of the sheet lie on the joints of the body."""
# ---------------------------------------------------------------- colours: plain, shade, light. The first sixteen are also plain fields of the picture.
SHADED = dict(skin=("fbe3d6", "e0ab9f", "ffefe6"), hair=("34333e", "1c1b23", "85838f"), white=("eceaea", "c8c4cc", "faf9f6"), sheer=("f1eeed", "d5d0d5", "fdfcfa"),
              band=("c9dbe4", "9ab1c2", "ebf4f8"), cord=("29282e", "131217", "56545d"), straw=("bb9868", "836545", "dcc496"), under=("8a6a52", "5b4335", "a58667"),
              gold=("b9965c", "6f5433", "efdcae"), tights=("604c44", "3c2e2b", "82695d"), boot=("38373d", "1e1d22", "57565e"), sole=("86817b", "55514c", "a8a39c"),
              gourd=("4d2d28", "281411", "8b5c4e"), red=("931f26", "500e15", "c44c4a"), steel=("b6bcc8", "79808f", "f2f5f8"), sheath=("c6c9d3", "8c91a3", "eceef3"),
              sash=("2b2a30", "17161b", "4a4950"), lace=("33272a", "1c1417", "5c4840"), line=("8c8b93", "5d5c65", "b3b2b8"), wrap=("e6e3e4", "bfb9c0", "f8f6f4"), patch=("f8d6c5", "e0a795", "fce4d7"))
TIPS, LENGTH, deg = {}, {}, math.radians
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)[:16]; SPOT = {}
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])
PX = .00235; X = lambda px: (px - 204) * PX; Zy = lambda py: (724 - py) * PX; row = lambda z: 724 - z / PX
def _c(x, xs, ys): return float(np.interp(x, xs, ys))
g_ = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
def flow(points, n):
    """A strand through all its points, its rings evenly far apart, so that a curl at the end stays round."""
    P = np.array([tuple(p) for p in points], float); t = np.linspace(0, len(P) - 1, max(60, 12 * len(P))); i = np.minimum(t.astype(int), len(P) - 2); u = (t - i)[:, None]; g = lambda k: P[np.clip(i + k, 0, len(P) - 1)]; a, b, c, d = g(-1), g(0), g(1), g(2)
    q = .5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3); far = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]; e = np.linspace(0, far[-1], n); return np.stack([np.interp(e, far, q[:, k]) for k in range(3)], 1)
def even(xs, ys):
    """A smooth way through measured values, without corners."""
    q = np.linspace(xs[0], xs[-1], 400); t = np.array([curve(float(z), list(xs), list(ys)) for z in q]); return lambda z: float(np.interp(z, q, t))
turned = lambda a: (a + math.pi) % math.tau - math.pi

# ---------------------------------------------------------------- trunk: row on the sheet, front, back, half width, in pixels from the middle
TRUNK = [(425, -33, 27, 58), (408, -35, 31, 62), (390, -37, 36, 63.5), (375, -40, 38, 62.5), (360, -43, 37, 59.5), (345, -46, 31, 55.5), (333, -48, 24, 50.5), (320, -49, 15.5, 44), (307, -48.5, 10.5, 38.5), (298, -49, 10, 36), (288, -51, 11, 37.5), (280, -55, 15.5, 41.5), (272, -57.5, 17.5, 42.5), (263, -61, 20, 46), (256, -62.5, 23, 47.6),
         (249, -62.8, 25.5, 48.5), (243, -61.6, 27, 48.2), (237, -58.6, 28.3, 47.2), (231, -54, 29, 46), (226, -48.8, 29.1, 45.4), (221, -42.5, 29, 45), (216, -36.2, 28.5, 45), (211, -30.5, 27.5, 45), (203, -22.5, 25, 42.5), (197, -18, 22.5, 36), (192, -15, 20, 25), (187, -12.5, 18, 18), (180, -9.5, 15.5, 15), (172, -9, 12, 13)]
Z = [Zy(r[0]) for r in TRUNK]; ROUNDED = .90
_zq = np.linspace(Z[0], Z[-1], 700); _tq = [np.array([curve(float(z), Z, [r[k] for r in TRUNK]) for z in _zq]) for k in (1, 2, 3)]
def trunk_at(z): return (PX * float(np.interp(z, _zq, q)) for q in _tq)          # a smooth outline through the measured rows
def bare_around(z, a, off=0):
    """A place of the trunk in the fight at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = trunk_at(z); s, c = math.sin(a), math.cos(a); x = math.copysign(abs(s) ** ROUNDED, s) * (w + off); y = (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off)
    return x, y, z
def around(z, a, off=0): return T(*bare_around(z, a, off))
def angle(x, z, behind=False, off=0): w = list(trunk_at(z))[2] + off; a = math.asin(min(1, abs(x) / w) ** (1 / ROUNDED)); return math.copysign(math.pi - a if behind else a, x if x else 1)
def front(x, z, off=0, behind=False): return around(z, angle(x, z, behind, off), off)
# the opening on her chest, column and row of the front view: a small ring above, a larger drop below. Then the two clasps, each a knot with loops to both sides, and the piping of the slanted closing
oval = lambda cx, cy, rx, ry, n=12: [(cx + rx * math.cos(a), cy + ry * math.sin(a)) for a in np.linspace(0, math.tau, n, False)]
closed_ = lambda q, n: [(p[0], p[2]) for p in flow([(x, 0, y) for x, y in q + q[:1]], n)][:-1]
RING_ = oval(204.6, 208.6, 6.9, 5.2, 20); DROP_ = closed_([(204.5, 214.4), (209.2, 216.2), (214.6, 221), (218.9, 226), (220.1, 231), (217.6, 236.6), (211.8, 240.2), (204.5, 241.2), (197.2, 240.2), (191.4, 236.6), (188.9, 231), (190.1, 226), (194.4, 221), (199.8, 216.2)], 40)
def clasp(cx, cy, ax, ay, k=1):
    """ax, ay: the way its loops lie."""
    at = lambda along, aside, r0, r1, n=9: [(cx + k * (ax * (along + r0 * math.cos(a)) - ay * (aside + r1 * math.sin(a))), cy + k * (ay * (along + r0 * math.cos(a)) + ax * (aside + r1 * math.sin(a)))) for a in np.linspace(0, math.tau, n, False)]
    return [at(0, 0, 2.3, 2.7)] + [at(s * 5.4, t, 2.9, 1.25) for s in (1, -1) for t in (1.9, -1.9)] + [at(s * 9.9, 0, 1.7, 1.6) for s in (1, -1)]
CLASPS = [clasp(204.6, 198.0, 1, 0), clasp(175.2, 217.6, .56, .83, .86)]; PIPING = [(199.5, 200.6), (190, 207.6), (182, 212.6), (175, 217.4), (168.6, 222.8), (164.6, 228), (162.3, 233)]
def sash_low(a): return 336.5 + 10.5 * math.sin(a)          # the lower edge of the sash runs aslant: deep at her left, high at her right, in front and behind

# ---------------------------------------------------------------- the two long panels. u: from her right edge (-1) to her left (1), v: from under the sash to the hem. Both are open at the sides up to the sash.
PTOP, PHEM = 322, 614
_fc = even((322, 360, 400, 440, 480, 520, 560, 617), (1, 1, 1, .5, 1, 1.5, 1.7, 1.8)); _fw = even((322, 335, 350, 380, 400, 440, 480, 520, 560, 617), (45.5, 48, 47, 42.5, 40, 36.5, 33, 30.5, 30, 29.3)); _fy = even((322, 335, 400, 540, 617), (-50, -50, -49.5, -49.5, -52)); _fe = even((322, 345, 390, 440, 500, 560, 617), (-29, -32, -37.5, -39.5, -38.5, -36.5, -37))
_bc = even((322, 350, 400, 500, 617), (0, 1, 0, 0, .5)); _bw = even((322, 335, 350, 400, 440, 500, 560, 617), (45.5, 49, 50, 47.5, 45, 40.5, 39, 38)); _by = even((322, 335, 360, 390, 430, 480, 520, 600, 617), (19, 27, 40, 43.5, 42.5, 44.5, 48, 56, 57)); _be = even((322, 345, 390, 415, 460, 560, 617), (17, 25, 31, 31.5, 34, 38, 39))
def hem_row(u): return PHEM + 1.8 * math.sin(2.6 * u + .4)
def panel_row(u, v): return PTOP + (hem_row(u) - PTOP) * v
def on_hip(x, q, behind, off):
    """Depth in pixels of a place that lies so far off the hip: up there the panels hug her and meet at the slit, further down they hang free."""
    f, b, w = (c / PX for c in trunk_at(Zy(q))); s = min(1, abs(x) / (w + off)); c = (1 - s ** (2 / ROUNDED)) ** (ROUNDED / 2); return (f + b) / 2 + (1 if behind else -1) * c * ((b - f) / 2 + off)
def lying(q): return 1.0 + 1.6 * step(340, 356, q)          # under the sash the panels lie close, below it they are free of the hip
def front_px(u, v, off=0):
    q = panel_row(u, v); deep = step(.15, .7, v); x = _fc(q) + _fw(q) * u; y = _fy(q) + (_fe(q) - _fy(q)) * abs(u) ** 2.3; h = on_hip(x, q, False, lying(q)); t = step(400, 372, q); y = min(y + (h - y) * max(t * abs(u) ** 1.5, step(345, 330, q)), h); return x, y - off / PX + deep * (1.5 * math.cos(2.2 * math.pi * u + .6) + .5 * math.cos(5.1 * math.pi * u)), q
def back_px(u, v, off=0):
    q = panel_row(u, v); deep = step(.25, .8, v); x = _bc(q) + _bw(q) * u; y = _by(q) + (_be(q) - _by(q)) * abs(u) ** 2.3; h = on_hip(x, q, True, lying(q)); t = step(410, 385, q); y = max(y + (h - y) * max(t * abs(u) ** 1.5, step(360, 335, q)), h); return x, y + off / PX - deep * (1.7 * math.cos(2.0 * math.pi * u - .5) + .5 * math.cos(4.7 * math.pi * u)), q
def front_panel(u, v, off=0): x, y, q = front_px(u, v, off); return x * PX, y * PX, Zy(q)
def back_panel(u, v, off=0): x, y, q = back_px(u, v, off); return x * PX, y * PX, Zy(q)
PCHAINS, PROWS = 7, 9

# ---------------------------------------------------------------- legs: row, middle aside, half width, front, back (pixels)
LEG = [(655, 33.5, 11.4, -4, 19), (640, 33.5, 11.8, -4, 20), (620, 34, 12.9, -5, 23), (600, 35.3, 15.6, -7, 26), (580, 36, 17.4, -9, 28), (560, 35.6, 17.4, -11, 26), (548, 33.6, 16.6, -14.5, 21.5), (535, 31.8, 16.2, -19.5, 18), (520, 31, 16.6, -22, 16.2), (508, 31, 17.8, -23.5, 16.5), (495, 31, 20, -25.5, 18), (480, 31.6, 22.5, -28, 20), (460, 33.6, 26, -32, 23), (440, 36, 28.6, -35, 25), (420, 36.6, 29.4, -35, 27), (400, 36.4, 29.6, -33, 27), (385, 35, 29.5, -32, 26.5), (365, 33, 27, -31, 26)]
_leg = [even([Zy(r[0]) for r in LEG], [r[k] * PX for r in LEG]) for k in (1, 2, 3, 4)]
def bare_limb(s, z, a, off=0):
    x, r, f, b = (q(z) for q in _leg); n, c = math.sin(a), math.cos(a); e = .95; return s * (x + math.copysign(abs(n) ** e, n) * (r + off)), (f + b) / 2 - math.copysign(abs(c) ** e, c) * ((b - f) / 2 + off), z
def limb(s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    return L(*bare_limb(s, z, a, off))

# ---------------------------------------------------------------- hair under the hat. The crown is one round shape from the hair line to the top; its half width, front and rear at each row
_hw = even((90, 92, 95, 99, 104, 110, 120, 130, 140, 150, 158, 166, 172), (2, 13, 22, 30, 36.5, 40, 42.5, 43.2, 42.6, 39, 33.5, 25, 20)); _hf = even((90, 92, 95, 99, 104, 110, 120, 130, 140, 172), (2, 14, 24, 32, 38.5, 43, 46.5, 47, 45, 30)); _hb = even((90, 92, 95, 99, 104, 110, 120, 130, 140, 150, 158, 166, 172), (2, 11, 19, 25.5, 31, 35, 38.5, 39.6, 37, 31, 25.5, 19, 14))
CTOP = 91; CY = 0
def crown_px(az, py, off=0):
    """az: degrees from the front, positive to her left; py: row of the sheet."""
    a = math.radians(az); s, c = math.sin(a), math.cos(a); q = off / PX; return s * (_hw(py) + q), CY - c * ((_hf(py) if c > 0 else _hb(py)) + q), py
def crown(az, py, off=0): x, y, q = crown_px(az, py, off); return x * PX, y * PX, Zy(q)
def low_row(az):
    """The hair line as a row of the sheet: in front high up to the parting, over the temples down to the ear, behind the ear deep to the nape."""
    a = abs(turned(math.radians(az))) * 180 / math.pi; return float(np.interp(a, (0, 12, 30, 48, 62, 76, 86, 97, 104, 112, 124, 150, 180), (107, 107, 109, 113, 120, 131, 138, 139, 149, 158.5, 166.5, 167.5, 167)))
def hood_y(x, py):
    """How far in front (pixels) the fringe lies: out of the crown it comes down close to the skin, a finger's breadth of hair off it and no more. The camera of the game looks down by 44 degrees: when it lay 9 pixels before the eyes, its tips covered them."""
    u = abs(x); top = float(_hf(min(py, 125))) * math.sqrt(max(0, 1 - (u / float(_hw(min(py, 125)))) ** 2)) + .8; skin_ = float(np.interp(u, (0, 8, 16, 24, 28, 32, 38, 43), (45.3, 45, 43.2, 39.5, 36.5, 32.5, 23, 12))); low = float(np.interp(u, (0, 16, 24, 32, 38, 43), (43.5, 40.5, 35.5, 28, 19, 9))); t, q = step(108, 121, py), step(139, 152, py)
    near = (skin_ * (1 - q) + low * q + 1.4)
    if x < 0: near = near * (1 - step(20, 30, u)) + float(np.interp(u, (0, 20, 24, 28, 32, 36, 42), (47, 43, 41, 37.8, 33.5, 23, 5))) * step(20, 30, u)
    return -(top * (1 - t) + near * t)
def fringe(px, py, off=0): x = px - 204; return x * PX, hood_y(x, py) * PX - off, Zy(py)
# the fringe in locks of their own, each between two edges (column, row of the front view) from the parting to its tip; how far it lies out
PIECES = [("Hair_lock_front0", [(193.5, 104), (194.5, 113), (195.5, 121), (197.5, 128), (200, 134.5), (203.6, 140.2)], [(204, 103), (204.5, 112), (205, 120), (205.2, 128), (205, 134), (204.2, 140.2)], .0008),
          ("Hair_lock_front1", [(197, 104), (198.5, 113), (200, 121), (201.5, 128), (203.8, 134), (207.3, 141)], [(213, 103), (214, 112), (213.5, 120), (211.5, 128), (209.4, 134.5), (207.9, 141)], .0018),
          ("Hair_lock_front2", [(205, 104), (207, 112), (208.5, 120), (209.3, 126.5), (210.2, 132), (212.1, 137)], [(224, 103), (224, 111), (221, 118), (217.5, 125), (214.8, 131.5), (212.7, 137)], .0008),
          ("Hair_lock_front3", [(219, 103), (225, 113), (230, 123), (234.4, 133), (236.2, 143), (234, 150), (229.2, 156.6)], [(238, 105), (242.5, 114), (243.5, 125), (242.8, 136), (240.6, 145), (236, 151), (229.8, 157)], .0016),
          ("Hair_lock_front4", [(194.4, 104), (191, 112), (185.5, 119), (180, 126), (175.5, 132), (172, 138), (170.5, 144)], [(178, 103), (168.5, 112), (163.5, 120), (161.2, 129), (161.8, 136), (164.5, 141), (169.5, 146)], .0006),
          ("Hair_lock_front5", [(232, 104), (239, 114), (242.5, 124), (243.5, 132), (243.6, 139), (242.6, 146), (240.8, 152.5)], [(246, 106), (250, 115), (251, 124), (249.8, 132), (247, 139.5), (244, 146.5), (241, 153)], .0012),
          ("Hair_lock_front6", [(214, 104), (216.5, 112), (218.5, 119), (221, 125), (224.5, 130), (229.6, 134.4)], [(233, 104), (237, 113), (238, 120), (237.2, 126.5), (235, 131), (230.3, 134.8)], .0013)]          # on the sheet the tips differ: two long ones between the eyes, a short one, and the last leans to her left over the lid
def smooth_way(q, n): return [(p[0], p[2]) for p in flow([(x, 0, y) for x, y in q], n)]
def piece_grid(i, n, m):
    """Rows of places of one lock. It grows out of the crown, swells a little in its middle and bends back to the forehead at its tip."""
    _, e0, e1, off = PIECES[i]; q0, q1 = smooth_way(e0, n), smooth_way(e1, n); rise = lambda k, t: (off + .0012 * math.sin(math.pi * t) + .020) * step(0, .2, k / (n - 1)) - .020 - (.0012 if i < 4 else .0008) * step(.6, 1, k / (n - 1))
    return [[fringe(float(a[0] + (b[0] - a[0]) * t), float(a[1] + (b[1] - a[1]) * t), rise(k, t)) for t in np.linspace(0, 1, m)] for k, (a, b) in enumerate(zip(q0, q1))]
P_ = lambda *q: [(x * PX, y * PX, Zy(r)) for x, y, r in q]          # aside, depth, row
SIDE = dict(Hair_lock_longL=P_((33, -12, 103), (40.5, -16.5, 114), (43, -13, 128), (40.5, -10, 142), (36.5, -9, 155), (33.5, -9.5, 167), (29.5, -13.5, 180), (22.5, -23, 193)), Hair_lock_longL2=P_((36, -11, 152), (32.5, -13, 166), (28, -17, 176), (19.5, -21.5, 183)), Hair_lock_longL3=P_((38, -7, 154), (38.5, -6, 166), (37.5, -5.5, 176), (33.5, -6.5, 184)),
            Hair_lock_fineL=P_((44.5, -17, 140), (43.5, -18, 154), (41.5, -19, 168), (35.5, -22, 181)),
            Hair_lock_curlL=P_((43, -5, 122), (46, -1, 133), (46.5, 0, 143), (44, -.5, 151), (38.5, -3, 155.5)), Hair_lock_nape=P_((-14.5, 17, 165.3), (-19, 19.5, 167.6), (-22.5, 21.6, 171.6), (-23.8, 22.5, 176.4), (-22.4, 22.2, 182)), Hair_lock_thinR=P_((-27.5, -14, 134), (-28.5, -12.5, 144), (-27, -15, 153), (-23.5, -21, 160.5)), Hair_lock_dropR=P_((-29.5, -9, 136), (-29.6, -8, 144), (-28, -6.5, 151)))
SWIDE = dict(Hair_lock_longL=(.0165, .48), Hair_lock_longL2=(.0068, .5), Hair_lock_longL3=(.0062, .5), Hair_lock_fineL=(.0032, .6), Hair_lock_curlL=(.0032, .6), Hair_lock_nape=(.0038, .6), Hair_lock_thinR=(.0032, .6), Hair_lock_dropR=(.0044, .5))
CHAINS_ = {n: [fringe((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, .003) for a, b in ((e0[k], e1[k]) for k in (1, 3, len(e0) - 1))] for n, e0, e1, _ in PIECES}
for n_, q_ in SIDE.items(): CHAINS_[n_] = [tuple(p) for p in (flow(q_, 6) if n_ == "Hair_lock_longL" else q_[::2] + ([q_[-1]] if len(q_) % 2 == 0 else []))]
TOPBUN, TOPR = np.array((0, 13 * PX, Zy(66))), np.array((18.2, 17.6, 18.2)) * PX          # the knot of hair through the crown of the hat
NAPE, NAPER = np.array((.5 * PX, 31 * PX, Zy(153.5))), np.array((19.5, 12.5, 18)) * PX          # the low knot at the nape

# ---------------------------------------------------------------- the hat. It leans back by 11 degrees; its places are counted from the middle of the rim: r out, h up along its axis, g the angle (0 in front, positive to her left)
LEAN = math.radians(11.0); HATC = np.array((0, -1.5 * PX, Zy(121))); HATR, RINGR, RINGH = 97.5, 26.0, 35.5
def hat(r, h, g): a, b = r * math.sin(g) * PX, -r * math.cos(g) * PX; u = h * PX; return tuple(float(c) for c in HATC + np.array((a, b * math.cos(LEAN) + u * math.sin(LEAN), -b * math.sin(LEAN) + u * math.cos(LEAN))))
HATP = hat(RINGR, RINGH, math.pi)          # the bone of the hat stands here, at the rear edge of the opening for the knot: tipped back about this place the hat rises off the crown in front and never cuts into it
def straw_h(r): t = (HATR - r) / (HATR - RINGR); return 1.5 + (RINGH - 1.5) * (t + .06 * math.sin(math.pi * t))          # the outline: nearly straight, a little full
HOOK = math.atan2(91, -45)          # where the blue bands hang: the angle on the rim of the one at her left
hook = lambda s, more=0: np.array(hat(HATR - 1, -2.5 - more, s * HOOK))
BANDWAY = {}
for s_, k_ in ((1, "L"), (-1, "R")):
    h_ = hook(s_, 7.5); BANDWAY[k_] = [tuple(h_ + np.array((s_ * x, y, 0)) * PX) [:2] + (float(h_[2]) - d * PX,) for x, y, d in ((0, 0, -4), (0, .5, 18), (1, 2, 40), (4.5, 4, 62), (10, 6.5, 84), (15, 9.5, 106), (18, 12.5, 128), (18.8, 15.5, 150), (18.2, 17.5, 172), (17, 18.5, 194), (15.5, 19, 216), (14, 19.5, 242))]
    CHAINS_[f"Ribbon_hat{k_}"] = BANDWAY[k_]

# ---------------------------------------------------------------- arms and sleeves. l: along the arm from the joint of the shoulder, metres; the arm of the sheet hangs at 51 degrees
LOWERED = deg(51); SHOULDER = (.107, .019, 1.195)
def turned_back(s, q, far=LOWERED): x, z = q[0] - SHOULDER[0], q[2] - SHOULDER[2]; c, n = math.cos(far), math.sin(far); return (s * (SHOULDER[0] + x * c - z * n), q[1], SHOULDER[2] + x * n + z * c)
def hanging_arm(l, up, y): c, n = math.cos(LOWERED), math.sin(LOWERED); return (SHOULDER[0] + l * c + up * n, y, SHOULDER[2] - l * n + up * c)
ARMT = [(-.020, .0300, .0330), (.020, .0320, .0335), (.060, .0302, .0315), (.110, .0284, .0296), (.160, .0266, .0272), (.205, .0262, .0262), (.245, .0262, .0262), (.290, .0248, .0246), (.330, .0220, .0218), (.370, .0188, .0190), (.400, .0180, .0192), (.418, .0180, .0205)]          # along, half thickness up and down, half to front and back
TUBE = [(-.034, .0330, .0410, -.002), (-.020, .0375, .0410, 0), (.000, .0385, .0400, 0), (.030, .0382, .0385, .0005), (.070, .0380, .0372, .0010), (.110, .0352, .0348, .0010), (.140, .0318, .0318, .0006), (.160, .0290, .0294, .0002), (.172, .0272, .0274, 0)]          # the upper sleeve lies round the arm: along, half up and down, half to front and back, its middle outwards
def round_arm(table, s, l, a, off=0):
    """A place round the stretched arm: a = 0 is above, a quarter turn in front."""
    q = [t[0] for t in table]; r, d = _c(l, q, [t[1] for t in table]), _c(l, q, [t[2] for t in table]); m = _c(l, q, [t[3] for t in table]) if len(table[0]) > 3 else 0
    return (s * (SHOULDER[0] + l), SHOULDER[1] + .002 - math.sin(a) * (d + off), SHOULDER[2] + m + math.cos(a) * (r + off))
# what hangs from the sleeve: one wide cloth, laid round like a bag. u: 0 the free edge of its front half (the opening for the arm), FOLD the fold at her side, 1 the free edge of its rear half; v: from the arm (0) to the hem (1)
FOLD = .42; SCHAINS, SROWS = 8, 6; SU = [0, .14, .28, .42, .565, .71, .855, 1.0]
_out = lambda q, pts: (_c(q, [p[2] for p in pts], [p[0] for p in pts]), _c(q, [p[2] for p in pts], [p[1] for p in pts]))
INEDGE = [(150, 238, 0), (155.5, 268, .15), (156.5, 300, .32), (156, 345, .55), (154, 395, .80), (150, 430, 1)]; OUTBACK = [(107, 264, 0), (105, 298, .15), (109, 330, .32), (110, 372, .55), (100, 424, .80), (93, 468, 1)]; OUTFRONT = [(121, 284, 0), (126.5, 311, .15), (122, 338, .32), (112, 375, .55), (101, 424, .80), (94, 467, 1)]
def drape_px(u, v):
    """Column, row and depth (pixels) on the front view at her right."""
    ix, iy = _out(v, INEDGE); rear = u > FOLD; t = (u - FOLD) / (1 - FOLD) if rear else (FOLD - u) / FOLD; ox, oy = _out(v, OUTBACK if rear else OUTFRONT); hemline = (-7 * math.sin(math.pi * t) + 9 * math.sin(math.pi * t) * t) * step(.6, 1, v)
    wave = (1.1 + 3.2 * v) * math.cos(math.tau * (1.5 * t + (.12 if rear else .45))) * step(.04, .35, v); yb, yf = 21 + 15 * v, 3 + 21 * step(0, .6, v) + 2 * v; k = step(0, .22, t); mid = (yb + yf) / 2; y = mid + ((yb if rear else yf) - mid) * k ** .7 + wave * k
    return ix + (ox - ix) * t, iy + (oy - iy) * t + hemline, y
def drape(s, u, v):
    x, r, y = drape_px(u, v); return turned_back(s, ((204 - x) * PX, y * PX, Zy(r)))

# ---------------------------------------------------------------- boots: shaft (row, middle aside, half width, front, back) and foot (depth, half width, sole, top)
SHAFT = [(634, 34.8, 17.4, -12, 27), (642, 34.6, 16.3, -12, 26.2), (652, 33.9, 14.2, -11, 23.6), (661, 33.5, 12.9, -9.6, 22), (669, 33.2, 12.4, -9.8, 21.6), (675, 33.1, 13, -11.8, 22.6), (681, 33.1, 12.6, -12.0, 22), (688, 33.2, 13.0, -13.5, 22.6), (694, 33.3, 13.2, -15, 23)]
SHAFT = SHAFT[::-1]; _shaft = [even([Zy(r[0]) for r in SHAFT], [r[k] * PX for r in SHAFT]) for k in (1, 2, 3, 4)]
def boot_top(a): a = abs(turned(a)); return Zy(637.5 + 2.5 * math.cos(a)) - .0235 * max(0, 1 - a / .42) ** 1.15          # the cut in front
def shaft(s, z, a, off=0): x, r, f, b = (q(z) for q in _shaft); n, c = math.sin(a), math.cos(a); return L(s * (x + n * (r + off)), (f + b) / 2 - c * ((b - f) / 2 + off), z)
FOOT = [(.0595, .0190, .0200, .0420), (.0570, .0270, .0190, .0680), (.0460, .0325, .0185, .0860), (.0300, .0335, .0180, .0960), (.0120, .0330, .0165, .1010), (-.0060, .0325, .0150, .1030), (-.0190, .0322, .0150, .1000), (-.0290, .0322, .0150, .0940), (-.0440, .0340, .0150, .0790), (-.0600, .0362, .0145, .0650), (-.0760, .0374, .0140, .0530), (-.0920, .0366, .0112, .0470), (-.1070, .0325, .0096, .0415), (-.1190, .0255, .0086, .0365), (-.1275, .0165, .0084, .0300), (-.1315, .0080, .0084, .0225), (-.1325, .0025, .0095, .0140)]          # depth, half width, sole, upper outline; the instep runs up into the shaft without a step
YF = [-q[0] for q in FOOT]; FOOTX = 34.5 * PX
def foot(s, d, a, off=0):
    r, z0, z1 = (float(np.interp(-d, YF, [q[k] for q in FOOT])) for k in (1, 2, 3)); c, h = (z0 + z1) / 2, (z1 - z0) / 2; m_ = lambda v: math.copysign(abs(v) ** .92, v)
    return L(s * (FOOTX + m_(math.sin(a)) * (r + off)), d, c + m_(math.cos(a)) * (h + off))          # a = 0 is the top, positive to the outside

# ---------------------------------------------------------------- what hangs: each a chain of its own. name: bone it hangs from, places from the top down (aside, depth, row in pixels)
DROP = {"Cord_front0": ("J_Bip_C_Hips", P_((-30, -55, 316), (-30.5, -58, 343), (-30.5, -61, 370), (-30, -64, 398), (-28.5, -66.5, 426), (-27, -68, 452), (-26.5, -68.5, 480))),
        "Cord_front1": ("J_Bip_C_Hips", P_((-21, -56, 318), (-20, -57, 343), (-16.5, -57, 370), (-12.5, -57, 396), (-9, -57, 420), (-6.5, -57.5, 445), (-6, -58, 474))),
        "Cord_back": ("J_Bip_C_Hips", P_((32.5, 43, 357), (32.5, 47.5, 378), (32.5, 48.5, 400), (32.5, 48.5, 418), (32.5, 48.5, 436), (32.5, 49, 469))),
        "Gourd": ("J_Bip_C_Hips", P_((54, -15, 311), (67, -9, 335), (86, 1, 390))),
        "Thigh_ribbon": ("J_Bip_R_UpperLeg", P_((-63.5, -6, 438), (-64.5, -6.5, 446), (-64, -6.5, 455), (-63.5, -6.5, 463.5))), "Thigh_band": ("J_Bip_R_UpperLeg", P_((-51.5, -31, 438), (-52, -32.5, 446), (-51.5, -32.5, 455), (-51, -32, 463.5)))}
# ---------------------------------------------------------------- the sword, drawn in pixels of the sheet; column 1209 is the middle of the grip. In the fist at rest the blade points to the front, its edge looks down.
GRIPY = 243; SWX = lambda px: -(px - 1209) * PX; SWT = lambda py: (py - GRIPY) * PX
BLADE = [(302, 1202.5, 1219.5), (330, 1203, 1220), (380, 1203.3, 1220.2), (420, 1202.6, 1219.8), (450, 1201.5, 1219), (500, 1198.8, 1215.8), (540, 1194.8, 1211.6), (570, 1191, 1207.3), (590, 1187.6, 1203.4), (602, 1185.2, 1200.3), (612, 1183.2, 1196), (622, 1181, 1189.5), (629, 1179.4, 1183.6), (634, 1178.0, 1178.4)]
def blade_edge(py): r = [q[0] for q in BLADE]; return np.interp(py, r, [q[1] for q in BLADE]), np.interp(py, r, [q[2] for q in BLADE])
# the empty scabbard lies across the back of her hips, as the card shows it: mouth behind her right hip, end to her left and down
_sheath = even((285, 330, 380, 420, 450, 490, 520, 560, 590, 610, 636), (1279, 1280, 1280.4, 1280, 1278.3, 1275.2, 1272, 1266.4, 1262.3, 1259.2, 1255.4))
SMOUTH, SWAY_ = np.array((-.212, .150, 1.052)), np.array((.905, .035, -.424)); SWAY_ = SWAY_ / np.linalg.norm(SWAY_); SUP = np.cross(SWAY_, (0, -1, 0)); SUP = SUP / np.linalg.norm(SUP); SUP = SUP * (1 if SUP[2] > 0 else -1); SOUT = np.cross(SWAY_, SUP); SOUT = SOUT * (1 if SOUT[1] > 0 else -1)
HANGS, SEND = (1280, 374), (1255.4, 636)          # between its two cords, where it turns; its end
def sheath(px, py, out=0): return tuple(float(c) for c in SMOUTH + SWAY_ * (py - 285) * PX + SUP * (px - 1279) * PX + SOUT * out)
