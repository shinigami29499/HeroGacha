"""celestia_shape.py: what was measured on Celestia's sheet (work/celestia-owner-2027-01-01/sheet.webp): colours, trunk, skirt, shoulder cape, streamers, sleeves and hair, as places of the fight body in metres. Run by make_celestia.py after the ways into the grown body (T, L, A, H, G, UC).
One pixel of the sheet is 2.39 mm, the floor lies at row 731. Middles of the figures: front 201, left view 464.5, right view 704.5, back 972.5."""
PX = .00239
def Xf(px): return (px - 201) * PX          # front view: her left is positive
def Xb(px): return (972.5 - px) * PX          # back view
def Yl(px): return (px - 464.5) * PX          # left view: behind her is positive
def Zy(px): return (731 - px) * PX
# ---------------------------------------------------------------- colours: plain, shade, light. The light of the game makes pale colours brighter, so white and hair are a step darker than on the sheet.
SHADED = dict(skin=("fde0d2", "e8b7a8", "fff0e5"), white=("e4e0df", "b2aab4", "f5f2ef"), lining=("f0e7d9", "d3c7b6", "fbf5ea"), veil=("e6e0e0", "b9b0ba", "f3efee"), gold=("b98d52", "754f2c", "f7dca6"), carve=("8a6234", "5a3c20", "b08650"), pale=("a9d3c4", "6fa293", "e4f5ec"),
              hair=("e7c78b", "bd8c54", "fae9bb"), mid=("d9b278", "a97a48", "eecf98"), deep=("c2945c", "8c6138", "d6ae76"), line=("75686c", "564a50", "988a90"), turq=("2fa0ae", "17606f", "9fe4e2"), tassel=("2c7ea0", "1a4f6c", "62b4cc"), sole=("a67c48", "6a4a2a", "c99d64"), amber=("e8701c", "a52c0c", "ffd24a"), pearl=("eae4da", "b7ab9f", "fbf7ee"), feather=("c0935a", "7c5531", "ecd0a0"))
TIPS = dict(veil=("f3dcd2", "d4b6b0", "f9e9e2"), hair=("e0b67c", "b88550", "f0d09a"))          # what a field runs into: the sleeve where the arm shows through, the hair at its ends
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS); SPOT, LENGTH = {}, {}
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])
_c = lambda z, zs, xs: float(np.interp(z, zs, xs))
g_ = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
def flow(points, n):
    """A strand through all its points, its rings evenly far apart, so that a curl at the end stays round and is not cut short."""
    P = np.array([tuple(p) for p in points], float); t = np.linspace(0, len(P) - 1, 24 * len(P)); i = np.minimum(t.astype(int), len(P) - 2); u = (t - i)[:, None]; g = lambda k: P[np.clip(i + k, 0, len(P) - 1)]; a, b, c, d = g(-1), g(0), g(1), g(2)
    q = .5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3); far = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]; e = np.linspace(0, far[-1], n); return np.stack([np.interp(e, far, q[:, k]) for k in range(q.shape[1])], 1)
def even(zs, xs):
    """A smooth way through measured values, without corners."""
    zs, xs = np.array(zs, float), np.array(xs, float); d = np.diff(xs) / np.diff(zs); m = np.r_[d[0], [0 if a * b <= 0 else 2 * a * b / (a + b) for a, b in zip(d, d[1:])], d[-1]]
    def f(z):
        z = min(max(float(z), zs[0]), zs[-1]); i = min(len(zs) - 2, int(np.searchsorted(zs, z, "right")) - 1); i = max(0, i); h = zs[i + 1] - zs[i]; t = (z - zs[i]) / h
        return float((2 * t ** 3 - 3 * t * t + 1) * xs[i] + (t ** 3 - 2 * t * t + t) * h * m[i] + (3 * t * t - 2 * t ** 3) * xs[i + 1] + (t ** 3 - t * t) * h * m[i + 1])
    return f

# ---------------------------------------------------------------- trunk: height, front, back, half width
TRUNK = [(.700, -.074, .074, .124), (.74, -.080, .078, .130), (.78, -.084, .082, .133), (.82, -.087, .083, .131), (.86, -.090, .078, .125), (.90, -.093, .068, .115), (.93, -.095, .058, .104), (.955, -.096, .050, .0930), (.975, -.096, .046, .0830), (.992, -.095, .0445, .0755), (1.01, -.095, .0445, .0722), (1.025, -.097, .045, .0740),
         (1.04, -.103, .0465, .0790), (1.06, -.1135, .049, .0865), (1.08, -.1285, .054, .0945), (1.10, -.1390, .059, .1025), (1.12, -.1400, .065, .1080), (1.14, -.132, .070, .1095), (1.16, -.1150, .073, .1090), (1.18, -.094, .074, .1075), (1.20, -.073, .073, .1060), (1.222, -.053, .069, .102), (1.238, -.041, .060, .094), (1.248, -.0345, .053, .080), (1.256, -.031, .047, .056), (1.263, -.0275, .042, .0365), (1.275, -.0255, .0395, .0325), (1.296, -.0250, .0380, .0305)]
Z = [r[0] for r in TRUNK]; ROUNDED = .88
def trunk_at(z): return (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = trunk_at(z); s, c = math.sin(a), math.cos(a); x = math.copysign(abs(s) ** ROUNDED, s) * (w + off); y = (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off)
    if c > 0: y += .0018 * g_(x, 0, .018) * g_(z, 1.115, .034) - .0080 * g_(abs(x), .054, .034) * g_(z, 1.100, .040)          # hardly any hollow in the middle: the cloth spans it
    return T(x, y, z)
def angle(x, z, behind=False, off=0): w = list(trunk_at(z))[2] + off; a = math.asin(min(1, abs(x) / w) ** (1 / ROUNDED)); return math.copysign(math.pi - a if behind else a, x if x else 1)
def angle_y(y, z): f, b, w = trunk_at(z); c = ((f + b) / 2 - y) / ((b - f) / 2); return math.acos(max(-1, min(1, math.copysign(abs(c) ** (1 / ROUNDED), c))))
def front(x, z, off=0, behind=False): return around(z, angle(x, z, behind, off), off)

# ---------------------------------------------------------------- the skirt: one wrapped cloth. Its two edges meet over her left thigh; from there the hem runs down both ways to the long point at her right, a little behind her.
CTOP, ROWS, CHAINS = .978, 6, 20
TURN = (38, 58, 78, 98, 117, 136, 154, 171, 187, 202, 216, 228.5, 240.5, 250, 265, 284, 305, 327, 349, 374, 398, 418)          # degrees round her (0 in front, 90 at her left, 180 behind), one chain each; the last two are the first again: there the front edge lies over the rear one
OVERLAP = 1.045                                          # so far the front edge reaches past the rear one, in chains of twenty
HEMA = (38, 46, 58, 74, 92, 108, 124, 142, 160, 176, 186, 194, 203, 214, 223, 230, 236, 240.5, 244, 247.5, 252, 264, 280, 298, 316, 334, 350, 364, 376, 387, 398, 408, 419)
HEMZ_ = (.800, .775, .738, .705, .684, .668, .646, .618, .586, .560, .530, .482, .440, .378, .322, .270, .220, .182, .330, .470, .512, .552, .580, .603, .624, .645, .672, .706, .748, .790, .822, .850, .872)
_hem = even(HEMA, HEMZ_); _turn = even(np.arange(len(TURN)) / CHAINS, TURN); turn_of = lambda u: _turn(u)
def hem(u): return _hem(turn_of(u))
OZ = (.17, .25, .30, .35, .41, .50, .552, .624, .68, .74, .80, .87, .91, .946, .968, .980)
WIDE = (.216, .222, .222, .220, .216, .207, .190, .170, .164, .160, .1555, .147, .135, .113, .101, .093)
FORE = (-.125, -.125, -.125, -.125, -.125, -.125, -.124, -.122, -.120, -.117, -.1135, -.1135, -.112, -.109, -.105, -.100)
BEHIND = (.180, .185, .188, .185, .178, .168, .152, .127, .114, .107, .104, .096, .083, .066, .056, .049)
_wide, _fore, _behind = (even(OZ, q) for q in (WIDE, FORE, BEHIND))
def skirt(u, z, off=0):
    """A place of the skirt. u: 0 at its rear edge, round behind her to 1 and a little further at its front edge."""
    d_ = turn_of(u); a = deg(d_); w, f, b = _wide(z), _fore(z), _behind(z); mid, d = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a)
    puff = .128 * g_(d_, 228, 12.0) * g_(z, .300, .090)          # the long point bellies out behind its front edge, as from all four sides of the sheet
    wave = (.0030 * step(.80, .60, z) + .0070 * step(.62, .42, z)) * math.cos(math.tau * 10 * u + .9) - .012 * step(.70, .50, z) * g_(d_, 190, 7); o = off + wave + (.0070 * step(.985, 1.0, u) if u > .9 else 0) + .0030 * g_(z, .93, .03) * abs(s)
    x, y = s * (w + o + puff), mid - c * (d + o + puff)
    if z > .60:                                          # never inside hips and thighs
        f, b, w_ = trunk_at(max(z, .74)); m_, d_2, o_ = (f + b) / 2, (b - f) / 2, .0045 + off + .003 * step(.93, .80, z) + (.0070 * step(.985, 1.0, u) if u > .9 else 0); h = (abs(x) / (w_ + o_)) ** (2 / ROUNDED) + (abs(y - m_) / (d_2 + o_)) ** (2 / ROUNDED); q = step(.60, .74, z)
        if 0 < h < 1: k = 1 + (h ** (-ROUNDED / 2) - 1) * q; x, y = x * k, m_ + (y - m_) * k
    return float(x), float(y), z
z_ = lambda u, v: CTOP + (hem(u) - CTOP) * v
def u_of(d):
    """The place along the skirt at so many degrees round her."""
    us = np.linspace(0, 1.05, 400); return float(np.interp(d if d >= 38 else d + 360, [turn_of(u) for u in us], us))

# ---------------------------------------------------------------- the top of the dress: one closed cloth from side to side. The neckline is only painted on it (celestia_paint.py), as a narrow V.
TOPZ = (1.030, 1.044, 1.056, 1.068, 1.082, 1.096, 1.110, 1.124, 1.138, 1.152, 1.166, 1.180, 1.194, 1.206, 1.216)
VLOW = 1.108
def v_half(z): return _c(z, (VLOW, VLOW + .012, 1.140, 1.165, 1.190, 1.216, 1.24), (0, .0062, .0160, .0205, .0195, .0150, .0120))          # half the width of the painted V
def top_edge(z):
    """Half width of the cloth over her breast: to the sides low down, and up to the necklace in front of her neck."""
    return None if z < 1.150 else _c(z, (1.150, 1.166, 1.180, 1.194, 1.206, 1.216), (.1065, .0930, .0790, .0640, .0500, .0390))
def side_y(z): return _c(z, (1.030, 1.060, 1.100, 1.130, 1.150), (.018, .004, -.014, -.026, -.036))          # how far back it reaches at the sides: further than drawn, so that nothing of the breast shows under a raised arm
def bodice(t, z, off=0, flat=False):
    """t: from her right edge (-1) to her left (1)."""
    e = top_edge(z); a1 = angle_y(side_y(z), z); a1 = a1 if e is None else min(a1, angle(e, z)) if z > 1.155 else a1 + (min(a1, angle(e, z)) - a1) * step(1.150, 1.155, z)
    a = a1 * t; f = .0010 * math.cos(math.tau * 9 * t) * step(1.085, 1.050, z) * step(.10, .25, abs(t)); lies = .0016 + .0036 * step(1, .90, abs(t)) * step(1.216, 1.190, z); puff = .0022 * g_(z, 1.066, .012) * step(1, .9, abs(t))
    return around(z, a, 0 if flat else lies + f + puff + off)

# ---------------------------------------------------------------- the short cape over both shoulders: u from the stone in front round the arm to the slit in the middle behind her, drawn as it hangs over lowered arms
CAPEU = (0, .12, .27, .42, .55, .68, .82, 1.0); CAPES, CROWS = 7, 3
CAPETOP = [(.1060, -.0180, 1.1930), (.1220, -.0120, 1.2120), (.1380, .0040, 1.2240), (.1450, .0300, 1.2280), (.1380, .0560, 1.2280), (.1150, .0800, 1.2290), (.0700, .0870, 1.2390), (.0020, .0850, 1.2460)]
CAPEHEM = [(.1110, -.0230, 1.1760), (.1420, -.0230, 1.1480), (.1980, -.0040, 1.1250), (.2240, .0380, 1.1080), (.2020, .0850, 1.0980), (.1500, .1180, 1.0870), (.0950, .1330, 1.0620), (.0300, .1330, 1.0400)]
_ct, _ch = ([even(CAPEU, [p[k] for p in q]) for k in range(3)] for q in (CAPETOP, CAPEHEM))
def cape(s, u, v, off=0):
    """v: from under the epaulette (0) to the hem (1)."""
    a, b = (np.array([f(u) for f in q]) for q in (_ct, _ch)); p = a + (b - a) * v; out = np.array((p[0] - .05, p[1] - .030, 0)); out /= np.linalg.norm(out) + 1e-9
    if u > .82: out = out * (1 - step(.82, 1, u)) + np.array((0, 1, 0)) * step(.82, 1, u)
    swell = .014 * math.sin(math.pi * min(1, v * .95)) ** 1.5 * step(0, .25, u); fold = (.0055 * math.cos(math.tau * 5.0 * u + .6) * step(.15, 1, v)) * step(0, .2, u) * step(1, .93, u); p = p + out * (swell + fold + off)
    join = step(.72, 1, u); p[0] += ((-.0040 if s > 0 else .0010) * step(.5, .3, v) + .0015 * step(.3, .5, v) + .0285 * max(0, (v - .36) / .64) - b[0] * v - a[0] * (1 - v)) * join; p[1] += .0030 * s * join * step(.6, .3, v)          # above the slit both halves are one cloth: her left one lies over the right one
    return (float(s * p[0]), float(p[1]), float(p[2]))

# ---------------------------------------------------------------- the two long streamers: rows of (height, place aside and depth of the outer edge, of the inner edge). They come out from under the cape.
STREAM = [(1.205, .1330, .0700, .0980, .0830), (1.150, .1470, .0900, .1010, .0920), (1.090, .1590, .1060, .1060, .0990), (.982, .1900, .1290, .1230, .1060), (.910, .2120, .1480, .1375, .1160), (.800, .2560, .1820, .1830, .1460), (.743, .2930, .2050, .2190, .1630), (.672, .3430, .2400, .2580, .1830), (.600, .3780, .2590, .2790, .1960), (.552, .3910, .2640, .2900, .2040), (.520, .3830, .2620, .2955, .2090), (.488, .3645, .2560, .3000, .2140), (.457, .3600, .2530, .3050, .2190), (.420, .3430, .2440, .3110, .2260), (.385, .3205, .2330, .3175, .2320)]
SCH, SROWS = 3, 9                                        # chains and pieces of a streamer
_st = [even([-r[0] for r in STREAM], [r[k] for r in STREAM]) for k in (1, 2, 3, 4)]; SLEN = 1.205 - .385
def stream(s, t, v, off=0):
    """t: 0 the outer edge, 1 the inner one; v: from the shoulder (0) to the point (1)."""
    z = 1.205 - SLEN * v; xo, yo, xi, yi = (f(-z) for f in _st); w = .010 * math.sin(math.pi * t) * math.sin(math.tau * 1.4 * v + .5) * step(.1, .4, v); dx, dy = xi - xo, yi - yo; n = np.array((-dy, dx)); n = n / (np.linalg.norm(n) + 1e-9); n = n if n[1] > 0 else -n
    return (float(s * (xo + dx * t + n[0] * (w + off))), float(yo + dy * t + n[1] * (w + off)), float(z))

# ---------------------------------------------------------------- bow: two loops and two ends behind her
KNOT = (0, .0660, Zy(317)); BCH, BROWS = 2, 5
BOWEND = [(.975, .0170, .0780, .0020, .0780), (.940, .0330, .0940, .0080, .0930), (.900, .0480, .1060, .0160, .1050), (.850, .0640, .1150, .0250, .1150), (.800, .0770, .1200, .0320, .1200), (.744, .0950, .1240, .0395, .1250), (.720, .0850, .1250, .0430, .1260), (.702, .0620, .1260, .0450, .1270), (.690, .0480, .1270, .0464, .1275)]
_be = [even([-r[0] for r in BOWEND], [r[k] for r in BOWEND]) for k in (1, 2, 3, 4)]; BTOP, BLOW = .975, .690
def bow_end(s, t, v, off=0): z = BTOP + (BLOW - BTOP) * v; xo, yo, xi, yi = (f(-z) for f in _be); return (float(s * (xo + (xi - xo) * t)), float(yo + (yi - yo) * t + .004 * math.cos(math.tau * 1.2 * t) * step(.1, .5, v) + off), float(z))

# ---------------------------------------------------------------- sleeves: thin cloth from the gold band to the long guard, on the straight arm of the file. x: how far from the middle; how far the cloth stands off the arm above, below and to the sides
SX = (.196, .215, .240, .270, .300, .330, .352, .370, .384, .394); SUP = (.0350, .0365, .0350, .0355, .0420, .0480, .0470, .0420, .0350, .0290); SLOW = (.0350, .0420, .0500, .0590, .0710, .0830, .0850, .0760, .0560, .0320); SDEEP = (.0350, .0375, .0400, .0440, .0510, .0570, .0580, .0540, .0450, .0310)
_su, _sl, _sd = (even(SX, q) for q in (SUP, SLOW, SDEEP)); ARMZ, ARMY = 1.195, lambda x: _c(x, (.09, .19, .30, .40, .47), (.021, .0275, .0250, .0200, .0185))
def sleeve(s, u, x, off=0):
    """u: round the arm, 0 above, a quarter in front."""
    a = math.tau * u; up, fore = math.cos(a), math.sin(a); r = _su(x) if up > 0 else _sl(x); d = _sd(x); big = step(.21, .32, x) * step(.392, .360, x); k = 1 + .050 * big * math.cos(math.tau * 7 * u + 1) + .045 * step(.345, .385, x) * math.cos(math.tau * 13 * u); return A(s * x, ARMY(x) - fore * (d * k + off), ARMZ + up * (r * k + off))

# ---------------------------------------------------------------- hair. The crown is one round shape, slimmer than the common one; below the wreath the hair widens to her shoulders
CROWN, CSIZE = np.array((0, .003, 1.420)), (.0985, .1120, .1085, .1075)          # middle; half width, front, back, up
def crown(az, el, off=0):
    a, e = deg(az), deg(el); s, c = math.sin(a), math.cos(a); k = 1 if el > 0 else .8; ce = math.cos(e) ** (1 if el > 0 else .4)
    off += step(38, 60, el) * (-.0040 * math.exp(-(s * ce * CSIZE[0] / .0060) ** 2) * step(-.10, .25, c * ce))          # the parting in the middle, in front only: behind it is one smooth shape
    return (float(s * ce * (CSIZE[0] + off)), float(CROWN[1] - c * ce * ((CSIZE[1] if c > 0 else CSIZE[2]) + off)), float(CROWN[2] + math.sin(e) * (CSIZE[3] + off) * k))
def on_crown(x, y, off=0): q = (x / CSIZE[0]) ** 2 + ((y - CROWN[1]) / (CSIZE[1] if y < CROWN[1] else CSIZE[2])) ** 2; return (x, y, float(CROWN[2] + CSIZE[3] * math.sqrt(max(0, 1 - q)) + off))
ks_ = lambda z: math.sqrt(max(.0004, 1 - (max(0, z - CROWN[2]) / CSIZE[3]) ** 2))
def round_head(p): x, y, z = p; qx, qy = x / CSIZE[0], (y - CROWN[1]) / (CSIZE[1] if y < CROWN[1] else CSIZE[2]); return math.atan2(qx, -qy), math.hypot(qx, qy) / ks_(z), z
def off_head(a, k, z): c = math.cos(a); k *= ks_(z); return (float(k * CSIZE[0] * math.sin(a)), float(CROWN[1] - k * c * (CSIZE[1] if c > 0 else CSIZE[2])), float(z))
# The mass behind: a bow round her neck from the one ear to the other, read on front, back and side views.
MZ = (1.215, 1.240, 1.265, 1.290, 1.315, 1.340, 1.370, 1.400, 1.430)
MW, MB, MF = (.140, .1430, .1420, .1350, .1230, .1110, .1020, .0985, .0970), (.1480, .1530, .1520, .1420, .1290, .1200, .1140, .1115, .1110), (.042, .042, .040, .036, .030, .025, .022, .022, .022)
_mw, _mb, _mf = (even(MZ, q) for q in (MW, MB, MF))
def mane(u, z, off=0): a = u * math.pi / 2; w, b, f = _mw(z), _mb(z), _mf(z); return (math.copysign(abs(math.sin(a)) ** .92, u) * (w + off) * (1 - .10 * step(.80, 1, abs(u)) * step(1.36, 1.32, z)), f + (b + off - f) * max(0, math.cos(a)) ** .85, z)
MANES = 9; MU = np.linspace(-.96, .96, MANES); MPZ = (1.385, 1.345, 1.305, 1.265, 1.225)          # nine chains of four pieces
CHAINS_ = {f"Hair_mane{i}": [mane(u, z) for z in MPZ] for i, u in enumerate(MU)}
def brow_y(x, z): return -.094 - .175 * min(.045, max(0, z - 1.380)) + 5.15 * x * x          # the forehead, measured on the finished face
# The large lock of each side: from the parting over the temple and the upper part of the ear backwards, one broad surface between two edges (front view and left view of the sheet).
SWEEP_LOW = [(.0015, -.0880, 1.4900), (.0100, -.0985, 1.4790), (.0230, -.1010, 1.4630), (.0350, -.0985, 1.4430), (.0500, -.0905, 1.4210), (.0665, -.0775, 1.4010), (.0785, -.0620, 1.3855), (.0880, -.0420, 1.3750), (.0950, -.0200, 1.3700), (.1000, .0020, 1.3670), (.1050, .0240, 1.3640), (.1090, .0440, 1.3660), (.1120, .0620, 1.3720)]
SWEEP_HIGH = [(.0018, -.0680, 1.5080), (.0150, -.0740, 1.5010), (.0340, -.0730, 1.4860), (.0520, -.0650, 1.4650), (.0690, -.0510, 1.4390), (.0830, -.0340, 1.4140), (.0920, -.0140, 1.3960), (.0985, .0060, 1.3830), (.1040, .0250, 1.3740), (.1080, .0440, 1.3710), (.1110, .0620, 1.3730)]
# the second lock lies over its upper edge: from under the wreath over the upper ear, its soft end further back
OVER_LOW = [(.0300, -.0780, 1.4890), (.0470, -.0720, 1.4670), (.0640, -.0580, 1.4400), (.0785, -.0410, 1.4150), (.0885, -.0210, 1.3960), (.0965, .0000, 1.3810), (.1020, .0220, 1.3700), (.1060, .0430, 1.3660), (.1085, .0640, 1.3690)]
OVER_HIGH = [(.0330, -.0560, 1.5050), (.0530, -.0490, 1.4880), (.0710, -.0350, 1.4620), (.0840, -.0190, 1.4360), (.0925, -.0020, 1.4130), (.0985, .0140, 1.3970), (.1030, .0310, 1.3850), (.1065, .0480, 1.3760), (.1085, .0660, 1.3710)]
def swoop(s, n, m, low=SWEEP_LOW, high=SWEEP_HIGH, lift=.045, tuck=0, bump=()):
    """Rows from the parting to the end, each from its lower to its upper edge."""
    f, b = flow(low, n), flow(high, n); out = []
    for i in range(n):
        (a0, k0, z0), (a1, k1, z1) = round_head(f[i]), round_head(b[i]); row = []; u = i / (n - 1)
        for t in np.linspace(0, 1, m): k = k0 + (k1 - k0) * t + (lift * (1 - tuck * t * t) + .050 * math.sin(math.pi * t) * (1 - .5 * u)) * step(0, .12, u) + sum(h * math.exp(-((u - u0) / su) ** 2 - ((t - t0) / st) ** 2) for h, u0, t0, su, st in bump) - .050 * step(.08, 0, u) - .035 * step(.80, 1, u); q = off_head(a0 + (a1 - a0) * t, k, z0 + (z1 - z0) * t); row.append((s * q[0], q[1], q[2]))
        out.append(row)
    return out
# Longer locks. name, pieces, way (places at her left), half width, colour, how round it is. Read on the sheet: the curl before her right shoulder is the longest, the one at her left is shorter.
FRONTR = [(.0980, .0200, 1.3740), (.1160, .0370, 1.3440), (.1330, .0450, 1.3150), (.1310, .0310, 1.2880), (.1090, -.0080, 1.2680), (.0730, -.0490, 1.2500), (.0550, -.0710, 1.2290), (.0560, -.0790, 1.2080), (.0740, -.0760, 1.1980), (.0920, -.0680, 1.2050)]
FRONTR2 = [(.0900, .0130, 1.3640), (.0970, .0200, 1.3340), (.0960, .0170, 1.3060), (.0820, -.0060, 1.2800), (.0610, -.0360, 1.2590), (.0480, -.0620, 1.2380), (.0450, -.0800, 1.2120), (.0520, -.0860, 1.1880), (.0580, -.0900, 1.1780)]
FRONTL = [(.0980, .0220, 1.3740), (.1160, .0370, 1.3460), (.1310, .0440, 1.3200), (.1260, .0290, 1.2970), (.0980, -.0060, 1.2800), (.0690, -.0380, 1.2640), (.0620, -.0570, 1.2480), (.0700, -.0670, 1.2340), (.0860, -.0680, 1.2320), (.0960, -.0650, 1.2420)]
FRONTL2 = [(.0900, .0170, 1.3620), (.0960, .0250, 1.3360), (.0950, .0280, 1.3100), (.0840, .0200, 1.2870), (.0680, .0000, 1.2680), (.0580, -.0200, 1.2540), (.0620, -.0340, 1.2400)]
OUTR = [(.0930, .0040, 1.3880), (.1030, .0060, 1.3620), (.1200, .0060, 1.3380), (.1380, .0020, 1.3150), (.1440, .0000, 1.2950), (.1350, -.0020, 1.2800), (.1250, -.0030, 1.2850)]          # the thin outer loop at her right
OUTL = [(.0930, .0040, 1.3880), (.1040, .0060, 1.3600), (.1220, .0060, 1.3380), (.1400, .0020, 1.3250), (.1580, .0000, 1.3210), (.1720, -.0020, 1.3280), (.1760, -.0030, 1.3400)]          # and the flick at her left
CURLR = [(.1020, .0140, 1.3600), (.1240, .0140, 1.3200), (.1410, .0100, 1.2900), (.1440, .0060, 1.2650), (.1320, .0020, 1.2450), (.1160, .0000, 1.2400)]; CURLL = [(.1020, .0140, 1.3600), (.1260, .0140, 1.3180), (.1470, .0100, 1.2880), (.1540, .0060, 1.2640), (.1450, .0020, 1.2430), (.1290, .0000, 1.2340)]
LOOSE = []
for s, k, sets in ((1, "L", (FRONTL, FRONTL2, OUTL, CURLL)), (-1, "R", (FRONTR, FRONTR2, OUTR, CURLR))):
    m_ = lambda q, s=s: [(s * x, y, z) for x, y, z in q]
    LOOSE += [(f"Hair_front{k}", 6, m_(sets[0]), .0190, "hair", .40), (f"Hair_inner{k}", 5, m_(sets[1]), .0165, "mid", .40), (f"Hair_wisp{k}", 4, m_(sets[2]), .0068, "hair", .7), (f"Hair_curl{k}", 4, m_(sets[3]), .0185, "hair", .5)]
for n, pieces, pts, *_ in LOOSE: CHAINS_[n] = [tuple(p) for p in flow(pts, pieces + 1)]
for s, k in ((1, "L"), (-1, "R")): CHAINS_[f"Hair_lock_temple{k}"] = [tuple(p) for p in flow([tuple(np.mean([(s * a[0], a[1], a[2]), (s * b[0], b[1], b[2])], 0)) for a, b in zip(flow(SWEEP_LOW, 9), flow(SWEEP_HIGH, 9))][3:], 4)]
# strands behind her over the smooth mass: where they begin and end across (u) and how deep they hang, half width, which way the tip turns
BACK = [(-.97, -1.00, 1.232, .0190, -1, "hair"), (-.85, -.88, 1.218, .0235, -1, "hair"), (-.72, -.74, 1.212, .0235, -1, "hair"), (-.59, -.60, 1.222, .0240, -1, "hair"), (-.46, -.47, 1.205, .0240, -1, "hair"), (-.33, -.33, 1.216, .0225, -1, "hair"), (-.20, -.20, 1.203, .0240, -1, "hair"), (-.07, -.07, 1.220, .0235, -1, "hair"), (.07, .06, 1.198, .0245, -1, "hair"), (.20, .19, 1.217, .0235, 1, "hair"), (.33, .32, 1.206, .0225, 1, "hair"), (.46, .46, 1.222, .0240, 1, "hair"), (.59, .60, 1.205, .0235, 1, "hair"), (.72, .74, 1.217, .0240, 1, "hair"), (.85, .88, 1.214, .0235, 1, "hair"), (.97, 1.00, 1.232, .0190, 1, "hair")]
BACK += [((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, 1.226, .0225, a[4], "mid") for a, b in zip(BACK[1:-2], BACK[2:-1])]          # a second layer behind closes what opens between two ends
def back_way(u0, u1, low, turn_):
    """A strand from under the wreath, in a soft S outwards and in again, its tip turned aside and a little away from her."""
    # each lock leaves the mass in a bow of its own and ends in a hook that stands away from her shoulders, like the wavy ends of the sheet
    zs = np.array([1.394, 1.360, 1.325, 1.295, 1.268, 1.245, 1.228, 1.215]); zs = 1.394 + (zs - 1.394) * (1.394 - low) / .179; out = []
    for i, z in enumerate(zs): t = i / 7; u = u0 + (u1 - u0) * step(0, .8, t) + .062 * math.sin(math.tau * (t * 1.05 + .02)) * turn_ * step(.08, .5, t) + .095 * turn_ * step(.76, 1, t); p = mane(max(-1.08, min(1.08, u)), z, -.0060 + .0125 * step(0, .30, t) + .010 * math.sin(math.pi * min(1, t * 1.25)) ** 2 - .006 * step(.60, .80, t) + .018 * step(.78, 1, t)); out.append(p)
    return out

# ---------------------------------------------------------------- the belt of chain and what hangs from it: (degrees round her, height). It lies on the skirt.
def on_skirt_at(d, z, off=0): u = u_of(d % 360); return skirt(u, z, off)
CHAINWAY = [(0, .921), (9, .923), (18, .931), (27, .945), (35, .952), (45, .938), (57, .902), (70, .880), (84, .864), (97, .858), (110, .866), (122, .888), (133, .915), (143, .938), (154, .945), (165, .926), (180, .906)]
MEDALS = ((42, .934, .0185, .0235), (143, .942, .0175, .0220))          # the large round plates: degrees, height, half width, half height; the same at both sides
TASSELS = ((54, .886, .818), (87, .853, .785), (124, .876, .806))          # where the six turquoise tassels hang: degrees, top, lower end
HANGS = {}
for s, k in ((1, "L"), (-1, "R")):
    for i, (d, z0, z1) in enumerate(TASSELS): p = on_skirt_at(s * d, z0, .010); HANGS[f"Hang_tassel{k}{i}"] = ("hips", [p, (p[0] * 1.02, p[1] * 1.02, (z0 + z1) / 2 + .010), (p[0] * 1.06, p[1] * 1.05, z1)])
HANGS["Hang_sun"] = ("hips", [on_skirt_at(0, .912, .007), on_skirt_at(0, .884, .009), on_skirt_at(0, .832, .010)])
for s, k in ((1, "L"), (-1, "R")):
    HANGS[f"Hang_loop{k}"] = ("hips", [(s * .008, .082, .990), (s * .040, .108, .955), (s * .066, .116, .905)]); HANGS[f"Hang_drop{k}"] = ("head", [(s * .0650, -.0170, 1.3455), (s * .0650, -.0175, 1.3330), (s * .0650, -.0180, 1.3050)])
# ---------------------------------------------------------------- the wreath: a tilted ring round the crown; t: degrees from the front
def wreath(d, off=0, up=0):
    """A place on the ring, up: across the band, in metres."""
    a = abs((d + 180) % 360 - 180); el = float(np.interp(a, (0, 15, 30, 46, 60, 75, 90, 102, 115, 130, 160, 180), (54, 52.5, 49.5, 44, 37, 31, 23.5, 16.5, 9, 4, -2.5, -5))) + math.degrees(up / .110); return crown((d + 180) % 360 - 180, el, off)
# ---------------------------------------------------------------- the corset, the collar, the puffs
def waist(z, a, off=0):
    """The round of her waist under the corset; the sash begins there."""
    f, b, w = trunk_at(z); s_, c = math.sin(a), math.cos(a); return np.array((math.copysign(abs(s_) ** ROUNDED, s_) * (w + off), (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off), z))
def corset_xyz(a, t, off=0):
    """t: from the lower edge (0), which runs to a point in front, to the upper (1)."""
    x = abs((a + math.pi) % math.tau - math.pi); lo = float(np.interp(x, (0, .12, .35, .7, 1.2, 1.6, 2.4, math.pi), (.9500, .9575, .9680, .9795, .9890, .9920, .9975, 1.0035))); hi = float(np.interp(x, (0, .35, .7, 1.2, 1.6, math.pi), (1.0735, 1.0680, 1.0625, 1.0570, 1.0555, 1.0590))); z = lo + (hi - lo) * t
    w, f, b = _c(z, (.949, .970, .990, 1.005, 1.018, 1.030, 1.045, 1.060, 1.074), (.0960, .0890, .0850, .0800, .0782, .0810, .0865, .0935, .0975)), _c(z, (.949, .970, 1.000, 1.030, 1.050, 1.062, 1.074), (-.1080, -.1050, -.1035, -.1085, -.1170, -.1235, -.1290)), _c(z, (.949, .970, .990, 1.020, 1.060), (.0600, .0560, .0535, .0505, .0545)); s, c = math.sin(a), math.cos(a)
    return (math.copysign(abs(s) ** ROUNDED, s) * (w + off), (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off + .0026 * g_(a if abs(a) < 2 else 9, 0, .10)), z)          # a slight ridge down the middle of the front
def collar_xyz(a, t, off=0):
    x = abs((a + math.pi) % math.tau - math.pi); lo = float(np.interp(x, (0, .35, .8, 1.5, math.pi), (1.2445, 1.2530, 1.2620, 1.2660, 1.2640))); hi = float(np.interp(x, (0, .8, 1.5, math.pi), (1.2895, 1.2910, 1.2950, 1.3000))); rx, f, b = .0430 - .0100 * t + off, -.0405 + .0110 * t - off, .0455 - .0035 * t + off
    return (math.sin(a) * rx, (f + b) / 2 - math.cos(a) * (b - f) / 2, lo + (hi - lo) * t)
PUFF = [(.325, .025, 1.165), (.333, .025, 1.135), (.340, .024, 1.105)]          # the lowest part of each puff hangs on two small bones
# ---------------------------------------------------------------- the staff: metres from her grip towards the head, read on the sheet (head of the wings at row 47, foot at row 728)
GRIPROW = 372; Sz = lambda row: (GRIPROW - row) * PX; ORB = Sz(122)
SHAFT = [(101, 3.5), (104, 7), (143, 12.6), (147, 11.8), (150, 12.2), (153, 9.5), (158, 8.0), (163, 9.5), (170, 13.5), (178, 12.0), (184, 9.0), (187, 9.6), (190, 6.5), (198, 5.6), (203, 6.6), (214, 5.0), (222, 6.6), (226, 7.0), (230, 6.2), (236, 9.0), (243, 12.0), (247, 11.0), (256, 7.0), (262, 6.6), (266, 7.4), (270, 5.4), (300, 4.9), (500, 4.6), (596, 4.8), (612, 4.9), (617, 6.0), (621, 5.6), (624, 4.4), (634, 4.8), (640, 7.5), (648, 11.0), (652, 7.5), (658, 5.0), (662, 6.8), (667, 8.6), (672, 7.0), (690, 5.0), (711, 4.4), (714, 6.0)]          # row, half width in pixels
