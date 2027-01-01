"""amarante_shape.py: what was measured on the owner's sheet of Amarante: colours, trunk, coat tail, apron, legs and the ways of her hair, as places of the fight body in metres. Run by make_amarante.py after the ways into the grown body (T, L, A, H, G).
Everything is read in pixels of the sheet (1344 x 756). One pixel is S metres; the floor is row 718, the middle of the front view column 230, that of the back view 968. In the left view column 490 is depth 0, in the right view column 711."""
# ---------------------------------------------------------------- colours: plain, shade, light. The light of the game makes red and pale colours brighter, so they are a step darker than on the sheet.
SHADED = dict(skin=("fbe3d6", "e0ab9f", "ffefe6"), hair=("56403f", "2f2126", "7d625d"), mid=("4c3838", "291d22", "6e5551"), deep=("3b2b2e", "20161b", "55413f"),
              white=("e6e2e8", "a9a2b8", "f6f3f5"), fur=("e9e5ea", "b0a7bd", "faf8f9"), red=("b5292d", "6c1524", "d5504a"), cord=("a01e27", "55101c", "cc4643"),
              lining=("7c3340", "4a1c2c", "99505a"), gold=("bd935a", "715030", "f0d6a0"), bronze=("85613c", "4b3423", "b8925f"), leather=("49322f", "281b1c", "745650"),
              lace=("3d302f", "211819", "5c4b48"), stocking=("58474a", "35292e", "79635f"), black=("2e2a31", "17151b", "5d5864"), blade=("30323c", "181920", "757b8c"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS); SPOT = {}
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])
S = .00235; X = lambda px: (px - 230) * S; Zy = lambda py: (718 - py) * S; row = lambda z: 718 - z / S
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
         (213, -43, 31, 46), (205, -35, 31, 45.5), (197, -28, 30.5, 44.5), (190, -21, 28, 41), (184, -17, 25, 31), (180, -15, 22, 22.5), (173, -12, 19, 16), (166, -11, 17, 14)]
Z = [Zy(r[0]) for r in TRUNK]; ROUNDED = .88
def trunk_at(z): return (S * float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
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
def slit_(py): return 20 * max(0, (py - SLITTOP) / (CLOW - SLITTOP)) ** .92 + .5
def coat_hem(w): return float(np.interp(w, (0, .18, .36, .55, .75, .90, 1), (552, 541, 527, 511, 498, 490, 487)))          # row of the edge where the fur begins
def coat_px(s, w, py, off=0):
    W, xf, yf, yb = _cw(py), _ce(py), _cf(py), _cb(py); k = math.sqrt(max(.02, 1 - (xf / W) ** 2)); c = (yf + k * yb) / (1 + k); a0, a1 = math.asin(min(.99, xf / W)), math.pi - math.asin(slit_(py) / W)
    a = a0 + (a1 - a0) * w; deep = min(1, max(0, (py - 330) / 150)); fold = off / S + deep * (2.6 * math.cos(math.tau * 2.6 * w + .9) + 1.0 * math.cos(math.tau * 6 * w))
    return s * math.sin(a) * (W + fold), c - math.cos(a) * ((yb - c) + fold), py
def coat(s, w, py, off=0): x, y, q = coat_px(s, w, py, off); return x * S, y * S, Zy(q)
def coat_row(w, v): return CTOP + (coat_hem(w) - CTOP) * v
CHAINS, ROWS, BONETOP = 18, 7, .075          # nine chains on each side, from the front edge at her left round behind her to that at her right, as Cloth.cs wants an open coat
def strand_of(c): return (1, c / 8) if c < 9 else (-1, (17 - c) / 8)
def bone_row(w, r): v = BONETOP + (1.0 - BONETOP) * r / (ROWS - 1) * .985; return coat_row(w, v)

# ---------------------------------------------------------------- the apron. u: from her right edge (-1) to her left (1), v: from under the sash to the hem
ATOP, AHEM = 300, 401
def apron_px(u, v, off=0):
    py = ATOP + (AHEM - ATOP) * v; x = -1.5 + 35.5 * u * (.94 + .06 * v); z = Zy(py); f = trunk_at(z); f0 = next(f) / S
    y0 = bare_around(z, angle(x * S, z), .0055)[1] / S; hang = -(50.5 - 3.0 * step(.5, 1, v)) + 15 * abs(u) ** 2.3; t = step(.18, .62, v); y = y0 * (1 - t) + min(y0, hang) * t
    return x, y - off / S + .9 * math.cos(2.4 * math.pi * u) * t, py
def apron(u, v, off=0): x, y, q = apron_px(u, v, off); return x * S, y * S, Zy(q)
ACHAINS, AROWS = 4, 5

# ---------------------------------------------------------------- legs: row, middle aside, half width, front, back (pixels)
LEG = [(640, 27, 14, -12, 25), (620, 27.5, 15, -11, 27), (605, 28, 16, -9, 28), (590, 29, 16.5, -6.5, 27), (575, 29, 16.8, -6.5, 27.5), (560, 29, 16.8, -7.5, 27.5), (548, 28.5, 16.5, -9, 26), (538, 27.5, 16, -12, 23.5), (528, 27, 16, -15.5, 20.5), (518, 27, 16.3, -17.5, 17.5), (508, 27.5, 17, -19, 16), (495, 28.5, 18.5, -21.5, 15.5), (480, 30, 20.5, -24.5, 17), (465, 31, 22.5, -27.5, 19.5), (450, 32, 24.5, -30, 21.5), (432, 33, 27, -33, 23.5), (415, 33.5, 28.5, -35.5, 25.5), (400, 33, 29.5, -38, 29), (385, 31.5, 29.5, -40, 33), (370, 30, 29, -41, 35)]
_leg = [even([Zy(r[0]) for r in LEG], [r[k] * S for r in LEG]) for k in (1, 2, 3, 4)]
def limb(s, z, a, off=0):
    """a = 0 is the front, positive to the outside."""
    x, r, f, b = (q(z) for q in _leg); n, c = math.sin(a), math.cos(a); e = .95; return L(s * (x + math.copysign(abs(n) ** e, n) * (r + off)), (f + b) / 2 - math.copysign(abs(c) ** e, c) * ((b - f) / 2 + off), z)

# ---------------------------------------------------------------- hair. The crown is one round shape; the half that is combed back runs to the bun, the long hair falls from under it.
CROWN, CSIZE = np.array((0, .002, 1.418)), (.1000, .1130, .1030, .1060)          # middle; half width, front, back, up
def crown(az, el, off=0):
    """az: degrees from the front, positive to her left; el: degrees above the middle."""
    a, e = math.radians(az), math.radians(el); s, c, ce = math.sin(a), math.cos(a), math.cos(e); ce = ce ** .90 if e > 0 else ce ** .55
    return (float(s * ce * (CSIZE[0] + off)), float(CROWN[1] - c * ce * ((CSIZE[1] if c > 0 else CSIZE[2]) + off)), float(CROWN[2] + math.sin(e) * (CSIZE[3] + off)))
def crown_y(x, z, back=False, off=0):
    q = max(0, 1 - (max(0, z - CROWN[2]) / CSIZE[3]) ** 2) ** .5; q = q ** .90; k = max(0, 1 - (x / max(1e-6, CSIZE[0] * q)) ** 2) ** .5; return CROWN[1] + (1 if back else -1) * (CSIZE[2 if back else 1] * q * k + off)
def brow_y(x, z): return -.1015 + .0100 * (abs(x) / .05) ** 2 + .035 * max(0, abs(x) - .055) / .025          # the forehead under the fringe
def fringe(x, z, off=0): t = step(1.468, 1.405, z); return (x, crown_y(x, z) * (1 - t) + (brow_y(x, z) - .0062) * t - off, z)
BUN, BUNR = np.array((X(253), 41 * S, Zy(75.5))), 17.2 * S          # front and side views and the card show it at her left, the back view in the middle: between both, nearer to the left
MPY = (128, 148, 170, 192, 213, 233, 252, 268); MPZ = [Zy(q) for q in MPY]; MANES = 7; MU = np.linspace(-.9, .9, MANES)
_mw = even((118, 130, 160, 190, 210, 230, 250, 268, 280), [q * S for q in (40, 41, 41.5, 45, 50, 53, 51, 44, 38)]); _mb = even((118, 130, 150, 180, 200, 215, 232, 250, 268, 280), [q * S for q in (41.5, 42.5, 45, 51, 60, 67, 71, 68, 61, 56)]); _mf = even((118, 130, 150, 180, 210, 240, 268, 280), [q * S for q in (12, 11, 13, 25, 33, 34, 37, 38)])
def mane(u, z, off=0):
    """The long hair behind her. u: from her right front edge (-1) to her left (1)."""
    q = row(z); a = u * math.pi / 2; w, b, f = _mw(q), _mb(q), _mf(q); return (math.copysign(abs(math.sin(a)) ** .90, u) * (w + off), f + (b + off - f) * max(0, math.cos(a)) ** .80, z)
