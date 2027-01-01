"""mor_shape.py: what was measured on Mor's sheet (work/twins-owner-2027-01-01/sheet-white.webp): colours, trunk, skirt, top with its frills, sleeves, hair, boots, halo and scythe, as places of the fight body in metres. Run by make_mor.py after the ways into the grown body (T, L, A, H, G, UC). Built after celestia_shape.py.
One pixel of the sheet is 2.53 mm (her chin stands at 1.285 m, as Celestia's), the floor lies at row 715.5. Middles of the figures: front 173, left view 411, scythe: see SCY."""
PX = .00253
def Xf(px): return (px - 173) * PX          # front view: her left is positive
def Yl(px): return (px - 411) * PX          # left view: behind her is positive
def Zy(px): return (715.5 - px) * PX
# ---------------------------------------------------------------- colours: plain, shade, light. The light of the game makes pale colours brighter, so white and hair are a step darker than on the sheet.
SHADED = dict(skin=("fde0d2", "e8b7a8", "fff0e5"), black=("2b2932", "15141b", "514e60"), lining=("3b3b5e", "25253f", "5a5a82"), boot=("23222b", "0e0d14", "5a596c"), white=("f0edee", "c2bac3", "ffffff"), petal=("f6f2ee", "c9bfc4", "ffffff"), stem=("8e8358", "5f5837", "bdb283"), heart=("e4bd62", "a9853a", "f8e3a1"),
              hair=("e6e4f3", "a9a5cc", "f8f7ff"), mid=("d4d1ea", "9792bc", "eceaf8"), deep=("bcb8d9", "8783ac", "d3d0e8"), line=("6f6a86", "514d66", "928ea8"), pendant=("8f4c58", "5b2d37", "c78791"), silver=("b9b8c8", "7c7b92", "f1f1fa"),
              blade=("cbc2e6", "8e85b9", "f3eeff"), ink=("5a5286", "3a3563", "8e86b8"), glow=("eafcff", "9bd6e4", "ffffff"), halo=("d9efff", "a8cbe8", "ffffff"), bone=("d7d0ea", "9a92c0", "f4f0ff"))
TIPS = dict(hair=("b4d6ec", "7fa5c9", "e2f2fa"), mid=("a9cbe2", "7697bb", "d6e9f5"), deep=("9fc0da", "6d8db2", "cfe2f0"))          # the blue ends of the hair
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

# ---------------------------------------------------------------- the skirt: a round A-line skirt down to above the knee, wider to her sides than from front to back (front view: hem 2 x .284, left view: .225 ahead and .218 behind). Its two edges meet at her back.
CTOP, ROWS, CHAINS = 1.035, 5, 24
OVERLAP = 1.03                                          # so far the front edge reaches past the rear one, in chains of twenty-four
def hem(u): p = math.pi + math.tau * u; return .545 - .018 * math.cos(2 * p) + .010 * math.cos(12 * p + .6)
z_ = lambda u, v: CTOP + (hem(u) - CTOP) * v
def skirt(u, z, off=0):
    """A place of the skirt. u: 0 at the middle of her back, round her to 1 and a little further; z: height."""
    d = CTOP - z; a, b = .085 + .45 * d, .073 + .32 * d; mid = -.027 * max(0., 1 - d / .47); p = math.pi + math.tau * u; s, c = math.sin(p), math.cos(p)
    fold = .010 * min(1, d / .22) * math.cos(12 * p + .6); o = off + fold + (.0070 * step(.985, 1.0, u) if u > .9 else 0)
    x, y = s * (a + o), mid - c * (b + o)
    if z > .60:                                          # never inside hips and thighs
        f, b_, w_ = trunk_at(max(z, .74)); m_, d_2, o_ = (f + b_) / 2, (b_ - f) / 2, .0045 + off + .003 * step(.93, .80, z) + (.0070 * step(.985, 1.0, u) if u > .9 else 0); h = (abs(x) / (w_ + o_)) ** (2 / ROUNDED) + (abs(y - m_) / (d_2 + o_)) ** (2 / ROUNDED); q = step(.60, .74, z)
        if 0 < h < 1: k = 1 + (h ** (-ROUNDED / 2) - 1) * q; x, y = x * k, m_ + (y - m_) * k
    return float(x), float(y), z
def u_of(deg_):
    """The place along the skirt at so many degrees round her (0 in front, positive to her left)."""
    return ((deg_ % 360) - 180) / 360 % 1

# ---------------------------------------------------------------- the top of the dress: one closed cloth round the trunk from the waist up to two frills that run across her chest, over the shoulders and behind her. Above them she is bare.
TOPZ0, TOPZ1 = 1.026, 1.172
def frill_at(a, t, big):
    """t: from the top edge (0) that lies on the dress to the free lower edge (1). big: the lower and wider frill."""
    k = 22 if big else 17; wave = math.cos(a * k + (.4 if big else 0))
    if big: z = 1.150 - .052 * t - .008 * t * (.5 + .5 * wave); off = .0085 + .0100 * math.sin(math.pi * min(1, t * .95)) + .014 * t ** 1.3 + .003 * wave * t
    else: z = 1.172 - .036 * t - .005 * t * (.5 + .5 * wave); off = .0040 + .0090 * math.sin(math.pi * min(1, t * .9)) + .006 * t + .0025 * wave * t
    return z, off
BELT = (1.012, 1.046)                                  # the ribbon round her waist: lower and upper edge

# ---------------------------------------------------------------- sleeves: a loose tube from the frill at the shoulder to the elbow, gathered there, then a bell that ends half way down the forearm. The arm of the file is straight, so x is how far from the middle.
SX = (.106, .118, .134, .160, .195, .235, .275, .300, .313, .328, .344, .360, .375, .386)
SRAD = (.0420, .0500, .0515, .0495, .0475, .0470, .0470, .0440, .0410, .0520, .0640, .0730, .0790, .0810)
_sr = even(SX, SRAD); ARMZ, ARMY = 1.195, lambda x: _c(x, (.09, .19, .30, .40, .47), (.021, .0275, .0250, .0200, .0185))
def sleeve(s, u, x, off=0):
    """u: round the arm, 0 above, a quarter in front."""
    a = math.tau * u; up, fore = math.cos(a), math.sin(a); r = _sr(x) + off + (.0040 * math.cos(11 * a) + .0018 * math.cos(22 * a)) * step(.335, .386, x) + .0035 * math.cos(9 * a) * step(.13, .16, x) * step(.20, .16, x); return A(s * x, ARMY(x) - fore * r, ARMZ + up * r)

# ---------------------------------------------------------------- hair
# The mass behind: a bow round her neck from the one ear to the other, long and wavy, down to below her hips. Rows of (height, half width, depth behind, depth of its sides), read on the front, left and back views.
MZ = (.780, .820, .900, .980, 1.060, 1.140, 1.220, 1.260, 1.300, 1.340, 1.380, 1.430)
MW, MB, MF = (.200, .215, .235, .240, .225, .200, .165, .142, .125, .112, .102, .097), (.170, .190, .215, .225, .200, .140, .116, .106, .099, .100, .104, .106), (.062, .062, .062, .060, .056, .050, .046, .042, .036, .028, .024, .022)
_mw, _mb, _mf = (even(MZ, q) for q in (MW, MB, MF))
def mane(u, z, off=0): a = u * math.pi / 2; w, b, f = _mw(z), _mb(z), _mf(z); return (math.copysign(abs(math.sin(a)) ** .92, u) * (w + off) * (1 - .10 * step(.80, 1, abs(u)) * step(1.36, 1.32, z)), f + (b + off - f) * max(0, math.cos(a)) ** .85, z)
MANES = 13; MU = np.linspace(-.96, .96, MANES); MPZ = (1.385, 1.300, 1.220, 1.140, 1.060, .980, .900, .820)          # thirteen chains of eight pieces
CHAINS_ = {f"Hair_mane{i}": [mane(u, z) for z in MPZ] for i, u in enumerate(MU)}
def brow_y(x, z): return -.094 - .175 * min(.045, max(0, z - 1.380)) + 5.15 * x * x          # the forehead, measured on the finished face
# Longer locks before her shoulders. name, pieces, way (places at her left), half width, colour, how round it is. On the sheet the long locks fall in front of both shoulders and over her chest, waving down to her waist.
FRONTL = [(.0980, .0220, 1.3740), (.1160, .0370, 1.3460), (.1290, .0200, 1.3050), (.1340, -.0200, 1.2650), (.1290, -.0650, 1.2250), (.1130, -.1050, 1.1900), (.0880, -.1400, 1.1550), (.0680, -.1550, 1.1150), (.0650, -.1600, 1.0750), (.0800, -.1560, 1.0350), (.0950, -.1450, .9950)]
FRONTR = [(.0980, .0200, 1.3740), (.1160, .0300, 1.3440), (.1300, .0050, 1.3050), (.1400, -.0350, 1.2650), (.1400, -.0800, 1.2250), (.1290, -.1150, 1.1850), (.1160, -.1400, 1.1450), (.1160, -.1500, 1.1050), (.1280, -.1450, 1.0650), (.1300, -.1350, 1.0250), (.1200, -.1250, .9850)]
FRONTL2 = [(.0900, .0170, 1.3620), (.0960, .0250, 1.3360), (.1050, .0100, 1.3050), (.1080, -.0350, 1.2700), (.1000, -.0800, 1.2350), (.0820, -.1200, 1.2000), (.0620, -.1420, 1.1650), (.0500, -.1520, 1.1300), (.0560, -.1540, 1.0950)]
FRONTR2 = [(.0900, .0130, 1.3640), (.0970, .0200, 1.3340), (.1080, .0050, 1.3000), (.1180, -.0350, 1.2600), (.1160, -.0800, 1.2200), (.1080, -.1150, 1.1800), (.1000, -.1350, 1.1400), (.1020, -.1420, 1.1000)]
OUTL = [(.0930, .0040, 1.3880), (.1040, .0060, 1.3600), (.1220, .0060, 1.3380), (.1400, .0020, 1.3250), (.1580, .0000, 1.3210), (.1720, -.0020, 1.3280), (.1760, -.0030, 1.3400)]          # a thin wisp at each ear
OUTR = [(.0930, .0040, 1.3880), (.1030, .0060, 1.3620), (.1200, .0060, 1.3380), (.1380, .0020, 1.3150), (.1440, .0000, 1.2950), (.1350, -.0020, 1.2800), (.1250, -.0030, 1.2850)]
LOOSE = []
for s, k, sets in ((1, "L", (FRONTL, FRONTL2, OUTL)), (-1, "R", (FRONTR, FRONTR2, OUTR))):
    m_ = lambda q, s=s: [(s * x, y, z) for x, y, z in q]
    LOOSE += [(f"Hair_front{k}", 10, m_(sets[0]), .0200, "hair", .40), (f"Hair_inner{k}", 7, m_(sets[1]), .0165, "mid", .40), (f"Hair_wisp{k}", 4, m_(sets[2]), .0068, "hair", .7)]
for n, pieces, pts, *_ in LOOSE: CHAINS_[n] = [tuple(p) for p in flow(pts, pieces + 1)]
for s, k in ((1, "L"), (-1, "R")): CHAINS_[f"Hair_lock_temple{k}"] = [tuple(p) for p in flow([tuple(np.mean([(s * a[0], a[1], a[2]), (s * b[0], b[1], b[2])], 0)) for a, b in zip(flow(SWEEP_LOW, 9), flow(SWEEP_HIGH, 9))][3:], 4)]
# strands behind her over the smooth mass: where they begin and end across (u), how low they hang, half width, which way the tip turns
BACK = []
for i, u in enumerate(np.linspace(-.97, .97, 15)): BACK.append((u, u * 1.03, .800 + .045 * ((i * 7) % 5) / 4, .0420 - .0080 * step(.8, 1, abs(u)), 1 if i % 2 else -1, "hair"))
BACK += [((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, a[2] + .02, .0400, -a[4], "mid") for a, b in zip(BACK[1:-1], BACK[2:])]          # a second layer behind closes what opens between two ends
def back_way(u0, u1, low, turn_):
    """A strand from the crown down to its tip, in two soft S bends outwards and in again, its tip turned aside and a little away from her."""
    zs = np.linspace(1.394, low, 12); out = []
    for i, z in enumerate(zs): t = i / 11; u = u0 + (u1 - u0) * step(0, .8, t) + .045 * math.sin(math.tau * (t * 2.0 + .02)) * turn_ * step(.05, .4, t) + .08 * turn_ * step(.80, 1, t); p = mane(max(-1.08, min(1.08, u)), z, -.0060 + .0125 * step(0, .20, t) + .012 * math.sin(math.pi * min(1, t * 1.25)) ** 2 - .004 * step(.60, .80, t) + .016 * step(.80, 1, t)); out.append(p)
    return out
# the fringe: strands from the parting down over the forehead, each to a height above the brows. (aside at the root, aside at the end, height at the end, half width)
FRINGE = [(.004, .006, 1.432, .0085), (-.004, -.008, 1.430, .0085), (.012, .022, 1.428, .0085), (-.012, -.024, 1.426, .0085), (.022, .036, 1.424, .0085), (-.022, -.038, 1.422, .0085), (.034, .052, 1.418, .0085), (-.034, -.054, 1.416, .0085), (.046, .068, 1.408, .0085), (-.046, -.070, 1.406, .0085), (.058, .080, 1.390, .0085), (-.058, -.082, 1.388, .0085)]

# ---------------------------------------------------------------- the choker with its small pendant
def collar_xyz(a, t, off=0):
    x = abs((a + math.pi) % math.tau - math.pi); lo = float(np.interp(x, (0, .35, .8, 1.5, math.pi), (1.2400, 1.2430, 1.2480, 1.2500, 1.2490))); hi = lo + .028; rx, f, b = .0430 - .0100 * t + off, -.0405 + .0110 * t - off, .0455 - .0035 * t + off
    return (math.sin(a) * rx, (f + b) / 2 - math.cos(a) * (b - f) / 2, lo + (hi - lo) * t)

# ---------------------------------------------------------------- halo: a double ring that floats behind and above her head, tilted so that its front lies a little higher
HALO_C, HALO_R, HALO_T = (0, .018, 1.558), .118, math.radians(13)
def halo(a, r=HALO_R, off=0): x, y = math.cos(a) * r, math.sin(a) * r; return (x, HALO_C[1] + y * math.cos(HALO_T), HALO_C[2] - y * math.sin(HALO_T) + off)

# ---------------------------------------------------------------- boots: black ankle boots with a stiletto heel. The foot lies tilted: heel seat high, toe low. Rows: (along the foot, half width, sole, top)
FOOT = [(.065, .017, .058, .098), (.059, .025, .052, .112), (.049, .03, .047, .122), (.034, .031, .042, .122), (.019, .0315, .037, .112), (.004, .0315, .032, .095), (-.011, .032, .027, .082), (-.026, .0325, .023, .07), (-.041, .033, .019, .06), (-.056, .031, .0155, .05), (-.071, .027, .0125, .041), (-.083, .021, .0105, .033), (-.093, .013, .01, .026), (-.099, .004, .01, .0195)]          # shifted so that the heel meets the back of the base leg at the ankle
BOOTTOP = .214

# ---------------------------------------------------------------- the scythe. Measured on the sheet (right figure): the shaft leans by 6 degrees in the drawing, here it is straight. SG: the grip (row of the fist, as Celestia's staff). All places are pixels of the sheet.
SG = (1033, 375); SU = (-.102, -.995); SR_ = (.995, -.102)
def sy_(px, py): d = (px - SG[0], py - SG[1]); return (d[0] * SU[0] + d[1] * SU[1]) * PX, (d[0] * SR_[0] + d[1] * SR_[1]) * PX          # metres along the shaft (up) and across (towards the blade)
BLADE_TOP = [(968, 106), (1010, 90), (1040, 80), (1080, 79), (1130, 84), (1180, 95), (1225, 113), (1262, 138), (1292, 172), (1314, 213)]
BLADE_BOT = [(968, 120), (1010, 112), (1040, 140), (1090, 141), (1130, 128), (1175, 121), (1215, 125), (1250, 142), (1282, 170), (1314, 213)]
SHAFT_ROWS = [(716, .0012), (706, .0070), (696, .0135), (690, .0190), (670, .0240), (652, .0205), (642, .0140), (620, .0150), (500, .0170), (400, .0180), (300, .0190), (250, .0195)]
