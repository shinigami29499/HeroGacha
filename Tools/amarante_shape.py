"""amarante_shape.py: what was measured on the owner's sheet of Amarante: colours, trunk, coat tail, apron, legs and the ways of her hair, as places of the fight body in metres. Run by make_amarante.py after the ways into the grown body (T, L, A, H, G).
Everything is read in pixels of the sheet (1344 x 756). One pixel is PX metres; the floor is row 718, the middle of the front view column 230, that of the back view 968. In the left view column 490 is depth 0, in the right view column 711."""
# ---------------------------------------------------------------- colours: plain, shade, light. The light of the game makes red and pale colours brighter, so they are a step darker than on the sheet.
SHADED = dict(skin=("fbe3d6", "e0ab9f", "ffefe6"), hair=("56403f", "2f2126", "7d625d"), mid=("4c3838", "291d22", "6e5551"), deep=("3b2b2e", "20161b", "55413f"),
              white=("e6e2e8", "a9a2b8", "f6f3f5"), fur=("e8e4e2", "cbc1b8", "f6f3f2"), red=("b5292d", "6c1524", "d5504a"), cord=("a01e27", "55101c", "cc4643"),
              lining=("7c3340", "4a1c2c", "99505a"), gold=("c29a62", "73532f", "f3dcae"), bronze=("85613c", "4b3423", "b8925f"), leather=("49322f", "281b1c", "745650"),
              lace=("58463f", "1a1213", "8c7268"), stocking=("6c5b55", "4e403b", "86746a"), black=("2e2a31", "17151b", "5d5864"), blade=("30323c", "181920", "757b8c"))
TIPS, LENGTH, deg = {}, {}, math.radians
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS); SPOT = {}
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])
PX = .00235; X = lambda px: (px - 230) * PX; Zy = lambda py: (718 - py) * PX; row = lambda z: 718 - z / PX
def _c(x, xs, ys): return float(np.interp(x, xs, ys))
g_ = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
def flow(points, n):
    """A strand through all its points, its rings evenly far apart, so that a curl at the end stays round."""
    P = np.array([tuple(p) for p in points], float); t = np.linspace(0, len(P) - 1, max(60, 12 * len(P))); i = np.minimum(t.astype(int), len(P) - 2); u = (t - i)[:, None]; g = lambda k: P[np.clip(i + k, 0, len(P) - 1)]; a, b, c, d = g(-1), g(0), g(1), g(2)
    q = .5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3); far = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]; e = np.linspace(0, far[-1], n); return np.stack([np.interp(e, far, q[:, k]) for k in range(3)], 1)
def even(xs, ys):
    """A smooth way through measured values, without corners."""
    q = np.linspace(xs[0], xs[-1], 400); t = np.array([curve(float(z), list(xs), list(ys)) for z in q]); return lambda z: float(np.interp(z, q, t))

# ---------------------------------------------------------------- trunk: row on the sheet, front, back, half width, in pixels from the middle
TRUNK = [(412, -40, 32, 56), (400, -43, 36, 59), (381, -45, 40, 60), (364, -46, 39, 56), (347, -45, 35, 51), (329, -43, 29, 46), (315, -42, 22, 42), (305, -42, 16, 39), (294, -42, 14, 37), (284, -42.5, 15, 36.5), (273, -43, 17, 37), (264, -44.5, 18.5, 38), (255, -48, 21, 39.5), (244, -52, 24.5, 42), (232, -54, 28, 45), (222, -51, 30, 46),
         (213, -43, 31, 46), (205, -35, 31, 45.5), (197, -28, 30.5, 44.5), (190, -19, 27.5, 37), (184, -12, 24, 24), (180, -10.5, 21, 18.5), (173, -10.5, 18.5, 15.5), (166, -10, 17, 14)]
Z = [Zy(r[0]) for r in TRUNK]; ROUNDED = .88
def trunk_at(z): return (PX * float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
def bare_around(z, a, off=0):
    """A place of the trunk in the fight at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = trunk_at(z); s, c = math.sin(a), math.cos(a); x = math.copysign(abs(s) ** ROUNDED, s) * (w + off); y = (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off)
    if c > 0: y += .0030 * g_(x, 0, .020) * g_(z, 1.140, .032)          # nearly no hollow: the cloth spans it
    return x, y, z
def around(z, a, off=0): return T(*bare_around(z, a, off))
def angle(x, z, behind=False, off=0): w = list(trunk_at(z))[2] + off; a = math.asin(min(1, abs(x) / w) ** (1 / ROUNDED)); return math.copysign(math.pi - a if behind else a, x if x else 1)
def front(x, z, off=0, behind=False): return around(z, angle(x, z, behind, off), off)
turned = lambda a: (a + math.pi) % math.tau - math.pi

# ---------------------------------------------------------------- the coat tail: open in front, slit behind. s: side (1 her left), w: from the front edge (0) to the slit behind (1), z: height
CROWS = (296, 305, 322, 335, 352, 372, 390, 407, 422, 442, 457, 477, 500, 517, 552)
_cw = even(CROWS, (41, 46, 54, 59, 65, 71, 77, 85, 91, 100, 106, 115, 123, 129, 137)); _ce = even((296, 308, 325, 350, 400, 450, 500, 552), (38, 41, 45, 52, 69, 77, 86, 97))
_cf = even((296, 308, 325, 350, 380, 400, 450, 500, 552), (-24, -19, -9, 0, 8, 16, 29, 36, 41)); _cb = even((296, 305, 325, 350, 380, 420, 450, 508, 552), (15, 19, 29, 43, 51, 60, 70, 90, 104))
SLITTOP, CTOP, CLOW = 366, 300, 488
def slit_(py): return 20.9 * max(0, (py - SLITTOP) / (CLOW - SLITTOP)) ** .92 - .8
def coat_hem(w): return float(np.interp(w, (0, .18, .36, .55, .75, .90, 1), (552, 541, 527, 511, 498, 490, 487)))          # row of the edge where the fur begins
def coat_px(s, w, py, off=0):
    W, xf, yf, yb = _cw(py), _ce(py), _cf(py), _cb(py); k = math.sqrt(max(.02, 1 - (xf / W) ** 2)); c = (yf + k * yb) / (1 + k); a0, a1 = math.asin(min(.99, xf / W)), math.pi - math.asin(slit_(py) / W); off = off - .0016 * (s < 0) * step(376, 360, py) * step(.9, 1, w)
    a = a0 + (a1 - a0) * w; deep = min(1, max(0, (py - 330) / 150)); fold = off / PX + deep * (2.6 * math.cos(math.tau * 2.6 * w + .9) + 1.0 * math.cos(math.tau * 6 * w))
    return s * math.sin(a) * (W + fold), c - math.cos(a) * ((yb - c) + fold), py
def coat(s, w, py, off=0): x, y, q = coat_px(s, w, py, off); return x * PX, y * PX, Zy(q)
def coat_row(w, v): return CTOP + (coat_hem(w) - CTOP) * v
CHAINS, ROWS, BONETOP = 18, 7, .075          # nine chains on each side, from the front edge at her left round behind her to that at her right, as Cloth.cs wants an open coat
def strand_of(c): return (1, c / 8) if c < 9 else (-1, (17 - c) / 8)
def bone_row(w, r): v = BONETOP + (1.0 - BONETOP) * r / (ROWS - 1) * .985; return coat_row(w, v)

# ---------------------------------------------------------------- the apron. u: from her right edge (-1) to her left (1), v: from under the sash to the hem
ATOP, AHEM = 300, 401
def apron_px(u, v, off=0):
    py = ATOP + (AHEM - ATOP) * v; x = -1.5 + 35.5 * u * (.94 + .06 * v); z = Zy(py); f = trunk_at(z); f0 = next(f) / PX
    y0 = bare_around(z, angle(x * PX, z), .0055)[1] / PX; hang = -(50.5 - 3.0 * step(.5, 1, v)) + 15 * abs(u) ** 2.3; t = step(.18, .62, v); y = y0 * (1 - t) + min(y0, hang) * t
    return x, y - off / PX + .9 * math.cos(2.4 * math.pi * u) * t - 1.8 * step(.10, .45, t), py
def apron(u, v, off=0): x, y, q = apron_px(u, v, off); return x * PX, y * PX, Zy(q)
ACHAINS, AROWS = 4, 5

# ---------------------------------------------------------------- legs: row, middle aside, half width, front, back (pixels)
LEG = [(640, 27, 14, -12, 25), (620, 27.5, 15, -11, 27), (605, 28, 16, -9, 28), (590, 29, 16.5, -6.5, 27), (575, 29, 16.8, -6.5, 27.5), (560, 29, 16.8, -7.5, 27.5), (548, 28.5, 16.5, -9, 26), (538, 27.5, 16, -12, 23.5), (528, 27, 16, -15.5, 20.5), (518, 27, 16.3, -17.5, 17.5), (508, 27.5, 17, -19, 16), (495, 28.5, 18.5, -21.5, 15.5), (480, 30, 20.5, -24.5, 17), (465, 31, 22.5, -27.5, 19.5), (450, 32, 24.5, -30, 21.5), (432, 33, 27, -33, 23.5), (415, 33.5, 28.5, -35.5, 25.5), (400, 33, 29.5, -38, 29), (385, 31.5, 29.5, -40, 33), (370, 30, 29, -41, 35)]
_slim = lambda q: 1 if q < 450 else .93          # the dark outline of the game adds to both sides of a slim leg
_leg = [even([Zy(r[0]) for r in LEG], [(r[k] * _slim(r[0]) if k < 3 else (r[3] + r[4]) / 2 + (r[k] - (r[3] + r[4]) / 2) * _slim(r[0])) * PX if k > 1 else r[1] * PX for r in LEG]) for k in (1, 2, 3, 4)]
def limb(s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    x, r, f, b = (q(z) for q in _leg); n, c = math.sin(a), math.cos(a); e = .95; return L(s * (x + math.copysign(abs(n) ** e, n) * (r + off)), (f + b) / 2 - math.copysign(abs(c) ** e, c) * ((b - f) / 2 + off), z)

# ---------------------------------------------------------------- hair. The crown is one round shape; the half that is combed back runs to the bun, the long hair falls from under it.
CROWN, CSIZE = np.array((0, .002, 1.418)), (.1000, .1130, .1030, .1060)          # middle; half width, front, back, up
def crown(az, el, off=0):
    """az: degrees from the front, positive to her left; el: degrees above the middle."""
    a, e = math.radians(az), math.radians(el); s, c, ce = math.sin(a), math.cos(a), max(0., math.cos(e)); ce = ce ** .90 if e > 0 else ce ** .55
    return (float(s * ce * (CSIZE[0] + off)), float(CROWN[1] - c * ce * ((CSIZE[1] if c > 0 else CSIZE[2]) + off)), float(CROWN[2] + math.sin(e) * (CSIZE[3] + off)))
def crown_y(x, z, back=False, off=0):
    q = max(0, 1 - (max(0, z - CROWN[2]) / CSIZE[3]) ** 2) ** .5; q = q ** .90; k = max(0, 1 - (x / max(1e-6, CSIZE[0] * q)) ** 2) ** .5; return CROWN[1] + (1 if back else -1) * (CSIZE[2 if back else 1] * q * k + off)
def brow_y(x, z): return -.1015 + .0100 * (abs(x) / .05) ** 2 + .020 * max(0, abs(x) - .055) / .025 + .020 * step(1.392, 1.345, z) * step(.030, .060, abs(x))          # the forehead under the fringe
def fringe(x, z, off=0): t = step(1.468, 1.405, z); return (x, crown_y(x, z) * (1 - t) + (brow_y(x, z) - .0062) * t - off, z)
BUN, BUNR = np.array((X(248), 41 * PX, Zy(75.5))), 17.2 * PX          # front and side views and the card show it at her left, the back view in the middle: between both, nearer to the left
MPY = (128, 148, 170, 192, 213, 233, 252, 268); MPZ = [Zy(q) for q in MPY]; MANES = 7; MU = np.linspace(-.9, .9, MANES)
_mw = even((118, 130, 160, 190, 210, 230, 250, 268, 280), [q * PX for q in (40, 41, 41.5, 46, 53, 58, 59, 53, 46)]); _mb = even((118, 130, 150, 180, 200, 215, 232, 250, 268, 280), [q * PX for q in (41.5, 42.5, 45, 51, 60, 67, 71, 68, 61, 56)]); _mf = even((118, 130, 150, 180, 210, 240, 268, 280), [q * PX for q in (12, 11, 13, 25, 33, 34, 37, 38)])
def mane(u, z, off=0):
    """The long hair behind her. u: from her right front edge (-1) to her left (1)."""
    q = row(z); a = u * math.pi / 2; w, b, f = _mw(q), _mb(q), _mf(q); return (math.copysign(abs(math.sin(a)) ** .90, u) * (w + off), f + (b + off - f) * max(0, math.cos(a)) ** .80, z)
def low_edge(az):
    """The hair line, in degrees above the middle of the head: at her right low under the fringe, at her left high over the open forehead, in both halves down before the ear and behind it to the nape."""
    az = (az + 180) % 360 - 180
    return float(np.interp(-az, (0, 30, 44, 60, 74, 84, 92, 104, 125, 180), (20, 15, 10, 4, -6, -14, -6, -18, -40, -46)) if az < 0 else np.interp(az, (0, 10, 20, 34, 48, 62, 74, 83, 87, 92, 104, 118, 130, 180), (20, 22, 21, 6, -5, -11, -16, -30, -24, 0, -12, -34, -41, -46)))

# ---------------------------------------------------------------- arms. l: along the arm from the joint of the shoulder, up: to its outer side; the arm hangs as on the sheet
LOWERED = deg(60); SHOULDER = (.107, .019, 1.195); PLATED = deg(20)          # the shoulder plate turns with the shoulder only so far
def turned_back(s, q, far=LOWERED): x, z = q[0] - SHOULDER[0], q[2] - SHOULDER[2]; c, n = math.cos(far), math.sin(far); return (s * (SHOULDER[0] + x * c - z * n), q[1], SHOULDER[2] + x * n + z * c)
def hanging_arm(l, up, y): c, n = math.cos(LOWERED), math.sin(LOWERED); return (SHOULDER[0] + l * c + up * n, y, SHOULDER[2] - l * n + up * c)
# what lies round the arm: how far along, half thickness outwards, half thickness to front and back, middle outwards, middle in depth. a = 0: outside, a quarter turn: in front
CAPE = [(.000, .040, .040, .000, .021), (.030, .046, .043, .004, .0235), (.070, .0505, .050, .0085, .028), (.110, .0570, .057, .0100, .032), (.150, .0670, .069, .0040, .035), (.180, .0720, .075, .0020, .036)]
SLEEVE = [(.085, .034, .036, .000, .021), (.130, .038, .039, -.001, .023), (.180, .040, .040, -.003, .025), (.230, .042, .041, -.004, .024), (.275, .045, .043, -.003, .022), (.305, .046, .044, .000, .021), (.325, .038, .036, .002, .020)]
CUFF = [(.292, .0670, .0730, -.004, .021), (.308, .0630, .0680, -.002, .021), (.325, .0570, .0610, .001, .020), (.342, .0500, .0530, .004, .019), (.353, .0470, .0495, .005, .019)]
def round_arm(table, l, a, off=0): r, d, m, y = (_c(l, [q[0] for q in table], [q[k] for q in table]) for k in (1, 2, 3, 4)); return hanging_arm(l, m + math.cos(a) * (r + off), y - math.sin(a) * (d + off))
INNER = lambda a: step(1.535, 1.565, abs(turned(a)))          # the red sleeve is two cloths: one over the outside of the arm, and under it one on the side of the body, which hangs a little longer. Where they meet, in front and behind, lies the fold of the sheet
def cape(a, v, off=0):
    """The short red sleeve over the shoulder, v from its root to its hem: it hangs close to the arm and ends in a straight hem."""
    i = INNER(a); return round_arm(CAPE, -.006 + (.160 + .013 * i) * v, a, off + .0042 * (1 - i) * step(.08, .45, v) + .0012 * v ** 2 * math.cos(6 * a + .5))
def cuff(a, v, off=0):
    """The turned-up cuff; v = 0: its upper edge with a notch on the outside, 1: at the hand."""
    notch = .017 * max(0, 1 - abs(turned(a - .12)) / .34) ** 1.2; l = .292 + notch + (.353 - .292 - notch) * v; return round_arm(CUFF, l, a, off)
# the shoulder plate, read on the sheet three times enlarged: a dome over the shoulder with a broad raised flange on the side of the neck. u: front edge (-1) to rear edge (1), v: from the rim of the flange (0) over the valley behind it (.16) down to the lower edge (1)
PV_ = (0, .07, .16, .24, .36, .50, .64, .78, .90, 1)
PTOP = [(.1190, 1.2885), (.1265, 1.2740), (.1385, 1.2580), (.1540, 1.2490), (.1740, 1.2325), (.1870, 1.2125), (.1930, 1.1920), (.1985, 1.1760), (.2070, 1.1650), (.2190, 1.1560)]          # its middle line: the outline of the front view
PLOW = [(.0975, 1.2040), (.0995, 1.2035), (.1020, 1.2030), (.1040, 1.2010), (.1070, 1.1970), (.1110, 1.1920), (.1150, 1.1870), (.1190, 1.1820), (.1230, 1.1780), (.1270, 1.1740)]          # its front and its rear edge
PWIDE = (.0600, .0580, .0555, .0560, .0570, .0575, .0575, .0585, .0605, .0630); PY_ = .034
_plate = [even(PV_, q) for q in ([p[0] for p in PTOP], [p[1] for p in PTOP], [p[0] for p in PLOW], [p[1] for p in PLOW], PWIDE)]
def plate(u, v, off=0):
    """From the side it is a tall round arch, widest in the middle, with a soft keel down its middle."""
    v = min(1, max(0, v)); tx, tz, lx, lz, w = (q(v) for q in _plate); a = u * math.pi / 2; f = max(0, math.cos(a)); k = step(0, .20, v); low = step(.75, 1, v)
    x = lx + (tx - lx) * f ** (2.6 * (1 - k) + .80 * k); z = lz + (tz - lz) * f ** (1.25 * (1 - k) + .95 * k - .35 * low); y = math.sin(a) * w
    o = np.array((x - .128, y * .9, z - 1.172)); o /= np.linalg.norm(o); q = np.array((x, PY_ + y, z)) + o * (off + .0040 * k * max(0, 1 - abs(u) / .16)) + np.array((0, 0, -.0070)) * low * max(0, 1 - abs(u)) ** 1.5
    return tuple(float(c) for c in q)
def leaf_(u, v, off=0):
    """The second, smaller leaf that comes out from under the plate."""
    a = u * math.pi / 2; f = max(0, math.cos(a)); x0, z0, x1, z1 = .2060 + .0275 * v, 1.1680 - .0375 * v, .1600 + .0080 * v, 1.1720 - .0370 * v
    return (x1 + (x0 - x1) * f ** .8 + off, PY_ + math.sin(a) * (.0500 - .0040 * v) * (1 + off * 12), z1 + (z0 - z1) * f - .0060 * v * max(0, 1 - abs(u)) ** 1.5)

# ---------------------------------------------------------------- boots: shaft (row, middle aside, half width, front, back) and foot (depth, half width, sole, top)
SHAFT = [(588, 28.0, 19.0, -10.5, 31.5), (600, 27.8, 17.9, -9.5, 30), (615, 27.4, 15.9, -8.5, 27.3), (630, 26.6, 13.9, -7.5, 24.8), (643, 25.2, 12.4, -6.5, 22.6), (655, 24.3, 12.0, -6.8, 22), (664, 24, 11.6, -9, 22), (673, 24, 12.2, -12, 23)]
SHAFT = SHAFT[::-1]; _shaft = [even([Zy(r[0]) for r in SHAFT], [r[k] * PX for r in SHAFT]) for k in (1, 2, 3, 4)]
def boot_top(a): a = turned(a); return Zy(590) - .040 * max(0, 1 - abs(a) / .36) ** 1.1          # the notch in front
def shaft(s, z, a, off=0): x, r, f, b = (q(z) for q in _shaft); n, c = math.sin(a), math.cos(a); return L(s * (x + n * (r + off)), (f + b) / 2 - c * ((b - f) / 2 + off), z)
FOOT = [(.0720, .0170, .0620, .0900), (.0660, .0245, .0580, .1080), (.0500, .0290, .0540, .1260), (.0300, .0300, .0500, .1330), (.0100, .0300, .0420, .1290), (-.0100, .0305, .0310, .1130), (-.0300, .0330, .0190, .0910), (-.0480, .0362, .0110, .0720), (-.0660, .0375, .0085, .0580), (-.0840, .0325, .0080, .0465), (-.1000, .0225, .0078, .0385), (-.1130, .0125, .0080, .0295), (-.1215, .0050, .0088, .0200)]
YF = [-q[0] for q in FOOT]
def foot(s, d, a, off=0):
    r, z0, z1 = (float(np.interp(-d, YF, [q[k] for q in FOOT])) for k in (1, 2, 3)); c, h = (z0 + z1) / 2, (z1 - z0) / 2; m_ = lambda v: math.copysign(abs(v) ** .84, v)
    return L(s * (.0565 + m_(math.sin(a)) * (r + off)), d, c + m_(math.cos(a)) * (h + off))          # a = 0 is the top, positive to the outside

# ---------------------------------------------------------------- hair in pieces. Places read on the enlarged head of the front view: column 388 is the middle, row 183 the crown
h_ = lambda cx, cy: ((cx - 388) * .000398, 1.5275 - (cy - 183) * .000398)
# the fringe in locks of their own: one edge, the other edge, how far it lies out. Read on the front view five times enlarged: the middle lock to the bridge of the nose, two beside it at her right, one at her left, the swept lock over her left temple to the outer corner of the eye, and the smooth side lock before her right ear with its second point
c_ = lambda cx, cy: ((cx / 12 - 44.5) * PX, (653 - cy / 12) * PX)
def lock_(name, e0, e1, off): return (name, [c_(*q) for q in e0], [c_(*q) for q in e1], off)
PIECES = [lock_("Hair_lock_front0", [(455, 205), (396, 360), (384, 490), (400, 600), (446, 680), (502, 730)], [(590, 205), (655, 360), (662, 490), (640, 590), (582, 680), (512, 730)], .0036),
          lock_("Hair_lock_front1", [(420, 225), (262, 370), (236, 490), (246, 584), (270, 640), (303, 690)], [(480, 210), (404, 360), (388, 480), (362, 575), (334, 635), (309, 690)], .0022),
          lock_("Hair_lock_front2", [(390, 240), (200, 400), (168, 520), (170, 602), (188, 660), (217, 706)], [(440, 225), (284, 390), (256, 510), (246, 592), (238, 650), (223, 706)], .0014),
          lock_("Hair_lock_front3", [(560, 205), (590, 360), (600, 490), (604, 582), (598, 645), (584, 704)], [(625, 200), (694, 360), (700, 480), (686, 578), (650, 645), (590, 704)], .0024),
          lock_("Hair_lock_front4", [(590, 190), (690, 318), (752, 420), (820, 515), (874, 598), (908, 706)], [(680, 170), (850, 330), (950, 470), (985, 590), (974, 665), (910, 716)], .0014),
          lock_("Hair_lock_front5", [(400, 245), (120, 440), (60, 620), (66, 790), (130, 910), (290, 985)], [(460, 225), (230, 420), (214, 600), (188, 770), (206, 890), (290, 985)], .0008),
          lock_("Hair_lock_front6", [(380, 255), (70, 460), (20, 660), (24, 820), (76, 920), (206, 1010)], [(440, 235), (190, 440), (160, 620), (150, 790), (160, 890), (214, 1010)], .0000)]
def smooth_way(q, n): return flow([(x, 0, z) for x, z in q], n)
def piece_grid(i, n, m):
    k_ = i; _, e0, e1, off = PIECES[i]; q0, q1 = smooth_way(e0, n), smooth_way(e1, n); out_ = lambda i, t: (.0016 + off + .0020 * math.sin(math.pi * t) + .0360) * step(0, .22, i / (n - 1)) - .0360 - (.0060 if k_ < 4 else .0038 if k_ == 4 else -.0010) * step(.62, 1, i / (n - 1))
    return [[fringe(float(a[0] + (b[0] - a[0]) * t), float(a[2] + (b[2] - a[2]) * t), out_(i, t)) for t in np.linspace(0, 1, m)] for i, (a, b) in enumerate(zip(q0, q1))]
def on_crown(x, y, off=0): q = (x / CSIZE[0]) ** 2 + ((y - CROWN[1]) / (CSIZE[1] if y < CROWN[1] else CSIZE[2])) ** 2; return (x, y, float(CROWN[2] + CSIZE[3] * math.sqrt(max(0, 1 - q)) + off))
CHAINS_ = {f"Hair_mane{i}": [mane(u, z) for z in MPZ] for i, u in enumerate(MU)}
for n_, e0, e1, off_ in PIECES: CHAINS_[n_] = [fringe((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, .003) for a, b in ((e0[k], e1[k]) for k in (1, 3, 5))]
# the plait at her left: along the temple over the ear, then down before her shoulder; tie and loose end
def on_side(y, z, off): q = 1 - max(0, (z - CROWN[2]) / CSIZE[3]) ** 2 - ((y - CROWN[1]) / CSIZE[1 if y < CROWN[1] else 2]) ** 2; return (CSIZE[0] * math.sqrt(max(.01, q)) + off, y, z)          # a place on her left side
TEMPLE = [on_side(y, z, o) for y, z, o in ((-.046, 1.504, -.016), (-.030, 1.490, -.001), (-.014, 1.470, .001), (.000, 1.450, .001), (.011, 1.430, .001), (.018, 1.411, .000))] + [(.0982, .0240, 1.3930), (.0968, .0260, 1.3820)]
CHAINS_["Hair_braidL"] = [(.0975, .024, 1.390), (.0945, .030, 1.367), (.0890, .027, 1.345), (.0840, .020, 1.324), (.0800, .008, 1.303), (.0775, -.012, 1.282), (.0755, -.036, 1.263), (.0745, -.057, 1.245), (.0755, -.070, 1.224), (.0775, -.080, 1.202)]
SIDE = dict(Hair_lock_longR2=[(-.0900, -.006, 1.440), (-.0985, -.014, 1.390), (-.0965, -.030, 1.335), (-.0885, -.056, 1.280), (-.0820, -.082, 1.235), (-.0735, -.100, 1.185)],          # the long one behind it that falls before her right shoulder
            Hair_lock_flick0=[(-.0880, -.018, 1.442), (-.1020, -.006, 1.4210), (-.1170, .008, 1.4070), (-.1340, .022, 1.4050), (-.1500, .034, 1.4125)],          # the small flick at the temple
            Hair_lock_thinL=[(.0950, .034, 1.385), (.1000, .042, 1.350), (.1050, .052, 1.325), (.1120, .062, 1.308)])
for n_, q_ in SIDE.items(): CHAINS_[n_] = q_[::2] + ([q_[-1]] if len(q_) % 2 == 0 else [])
BOWC = np.array((.040, .1135, 1.4580)); BOWN = np.array((.26, .96, .04)); BOWN = BOWN / np.linalg.norm(BOWN); BOWS = np.array((.9652, -.2614, 0)); BOWK = 1.18 * PX; BOWU = np.cross(BOWN, BOWS); BOWU = BOWU * (1 if BOWU[2] > 0 else -1)          # middle, outwards, to her left, up
def on_bow(px, py, off=0):
    """A place of the bow, read on the back view: column 968, row 96 is the knot."""
    return tuple(BOWC - BOWS * (px - 968) * BOWK - BOWU * (py - 96) * BOWK + BOWN * off)
for s_, n_ in ((1, "L"), (-1, "R")): CHAINS_[f"Ribbon_lock_{n_}"] = [on_bow(968 - s_ * 4, 101, .004), on_bow(968 - s_ * 10, 116, .010), on_bow(968 - s_ * 15, 130, .012), on_bow(968 - s_ * 20, 144, .012)]

# ---------------------------------------------------------------- what hangs: cord and tassel, each a chain of its own. name: bone it hangs from, places from the top down
DROP = {}
def fall(x, y, *rows_): return [(x, y, Zy(q)) for q in rows_]
DROP["Ribbon_hip"] = ("J_Bip_C_Hips", fall(.094, -.1130, 322, 340, 366, 392, 416))
for s_, k_ in ((1, "L"), (-1, "R")):
    DROP[f"Ribbon_hem{k_}"] = (f"Cloth_Skirt_{5 if s_ > 0 else 12}_6", [(s_ * 73 * PX, .158, Zy(q)) for q in (508, 528, 552, 579)])
    DROP["Thigh_ribbon" if s_ < 0 else "Thigh_band"] = (f"J_Bip_{k_}_UpperLeg", [(s_ * 30.5 * PX, _leg[2](Zy(q)) - .0050, Zy(q)) for q in (456, 463, 472, 482)])
# ---------------------------------------------------------------- the sword, drawn in pixels of the sheet: column 1223 is the middle of the grip. In the fist at rest the blade points to the front.
GRIPY = 226; SWX = lambda px: (px - 1223) * PX; SWT = lambda py: (py - GRIPY) * PX
for s_, k_ in ((1, "L"), (-1, "R")):
    DROP[f"Ribbon_cape{k_}"] = (f"J_Bip_{k_}_UpperArm", [(s_ * x, y, z) for x, y, z in ((.2485, .038, Zy(250)), (.2510, .040, Zy(256)), (.2535, .040, Zy(266)), (.2550, .040, Zy(281)))]); DROP[f"Ribbon_chest{k_}"] = ("J_Bip_C_UpperChest", [(s_ * x * PX, bare_around(Zy(max(r_, 226)), angle(x * PX, Zy(max(r_, 226)), False, .006), .006)[1] - .004, Zy(r)) for x, r, r_ in ((39, 217, 222), (39.5, 226, 232), (40, 237, 232), (40.3, 250, 232))])
