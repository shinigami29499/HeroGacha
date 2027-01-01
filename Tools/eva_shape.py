"""eva_shape.py: what was measured on Eva's sheet (work/twins-owner-2027-01-01/sheet-black.webp): colours, trunk, skirt, ruffle, sleeves, boots, horns and hair, as places of the fight body in metres. Run by make_eva.py after the ways into the grown body (T, L, A, H, G, UC).
One pixel of the sheet is 2.54 mm (chin at row 205, floor at row 714, the same scale as Anselm's sheet), so the head is 6.8 to the body. Middle of the front figure: column 176.
The dress is white: a ruffled off-shoulder top, a black ribbon under the breast, a full skirt to above the knee with black flowers along the hem, bell sleeves. Black choker with crossed straps, black horns, long wavy black hair with blue ends, white lace-up boots with a heel."""
PX = .00254
def Xf(px): return (px - 176) * PX
def Zy(px): return (714 - px) * PX
# ---------------------------------------------------------------- colours: plain, shade, light. The light of the game makes pale colours brighter, so white is a step darker than on the sheet.
SHADED = dict(skin=("fde0d4", "e8b7ac", "fff0e8"), white=("e8e6ec", "b3adc2", "f8f7fc"), lining=("dedbe6", "a9a3b8", "f2f0f8"), black=("2a2a34", "121218", "55566a"), ribbon=("20202a", "0d0d13", "494a5e"),
              hair=("1f2236", "0b0c18", "434c6c"), mid=("282c44", "10121f", "4e5a7e"), deep=("161829", "07080f", "2c3350"), horn=("30303c", "13131b", "666880"), sole=("d6d2dc", "9e98ae", "eeecf4"),
              flower=("25252d", "121216", "4a4a58"), leaf=("5d6166", "3a3e43", "8a9096"))
TIPS = dict(hair=("3d6588", "25405a", "7aa0be"), mid=("456d90", "2a455f", "84aac8"), deep=("335a7c", "1f3850", "6f96b4"))          # the hair runs into blue at its ends
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS); SPOT, LENGTH = {}, {}
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])
_c = lambda z, zs, xs: float(np.interp(z, zs, xs))
g_ = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
def flow(points, n):
    """A strand through all its points, its rings evenly far apart."""
    P = np.array([tuple(p) for p in points], float); t = np.linspace(0, len(P) - 1, 24 * len(P)); i = np.minimum(t.astype(int), len(P) - 2); u = (t - i)[:, None]; g = lambda k: P[np.clip(i + k, 0, len(P) - 1)]; a, b, c, d = g(-1), g(0), g(1), g(2)
    q = .5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3); far = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]; e = np.linspace(0, far[-1], n); return np.stack([np.interp(e, far, q[:, k]) for k in range(q.shape[1])], 1)
def even(zs, xs):
    """A smooth way through measured values, without corners."""
    zs, xs = np.array(zs, float), np.array(xs, float); d = np.diff(xs) / np.diff(zs); m = np.r_[d[0], [0 if a * b <= 0 else 2 * a * b / (a + b) for a, b in zip(d, d[1:])], d[-1]]
    def f(z):
        z = min(max(float(z), zs[0]), zs[-1]); i = min(len(zs) - 2, int(np.searchsorted(zs, z, "right")) - 1); i = max(0, i); h = zs[i + 1] - zs[i]; t = (z - zs[i]) / h
        return float((2 * t ** 3 - 3 * t * t + 1) * xs[i] + (t ** 3 - 2 * t * t + t) * h * m[i] + (3 * t * t - 2 * t ** 3) * xs[i + 1] + (t ** 3 - t * t) * h * m[i + 1])
    return f

# ---------------------------------------------------------------- trunk: height, front, back, half width (the common body, a little slimmer at the waist)
TRUNK = [(.700, -.074, .074, .124), (.74, -.080, .078, .130), (.78, -.084, .082, .133), (.82, -.087, .083, .131), (.86, -.090, .078, .125), (.90, -.093, .068, .115), (.93, -.095, .058, .104), (.955, -.096, .050, .0930), (.975, -.096, .046, .0830), (.992, -.095, .0445, .0755), (1.01, -.095, .0445, .0722), (1.025, -.097, .045, .0740),
         (1.04, -.103, .0465, .0790), (1.06, -.1135, .049, .0865), (1.08, -.1285, .054, .0945), (1.10, -.1390, .059, .1025), (1.12, -.1400, .065, .1080), (1.14, -.132, .070, .1095), (1.16, -.1150, .073, .1090), (1.18, -.094, .074, .1075), (1.20, -.073, .073, .1060), (1.222, -.053, .069, .102), (1.238, -.041, .060, .094), (1.248, -.0345, .053, .080), (1.256, -.031, .047, .056), (1.263, -.0275, .042, .0365), (1.275, -.0255, .0395, .0325), (1.296, -.0250, .0380, .0305)]
Z = [r[0] for r in TRUNK]; ROUNDED = .88
def trunk_at(z): return (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = trunk_at(z); s, c = math.sin(a), math.cos(a); x = math.copysign(abs(s) ** ROUNDED, s) * (w + off); y = (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off)
    return T(x, y, z)
def angle(x, z, behind=False, off=0): w = list(trunk_at(z))[2] + off; a = math.asin(min(1, abs(x) / w) ** (1 / ROUNDED)); return math.copysign(math.pi - a if behind else a, x if x else 1)
def front(x, z, off=0, behind=False): return around(z, angle(x, z, behind, off), off)

# ---------------------------------------------------------------- the skirt: one full round of cloth from the waist (under the black ribbon) to above the knee, wider at the hem than the trunk by a cone, a little flared, a wavy hem
CTOP, ROWS, CHAINS = 1.030, 6, 20
OVERLAP = 1.04                                           # so far the front edge reaches past the rear one (u of 1 is the seam, behind her)
def turn_of(u): return 180 + 360 * u                      # degrees round her: 0 in front, 90 at her left, 180 behind
def hem(u):
    a = math.radians(turn_of(u)); return .572 + .020 * math.cos(5 * a + .6) + .013 * math.cos(9 * a + 2.0) - .006 * math.cos(a)
def wx(z): return .090 + .490 * (CTOP - z) + .020 * step(.70, .55, z)
def wy(z): return .098 + .270 * (CTOP - z) + .012 * step(.70, .55, z)
def skirt(u, z, off=0):
    """A place of the skirt. u: 0 at its rear edge, round her to 1 and a little further at its front edge."""
    a = math.radians(turn_of(u)); s, c = math.sin(a), math.cos(a); f, b, w = trunk_at(max(z, .74)); yc = (f + b) / 2
    wave = (.0060 * math.cos(math.tau * 9 * u + .9) + .0040 * math.cos(math.tau * 5 * u)) * step(.95, .60, z)
    rx, ry = max(wx(z), w + .008) + wave + off, max(wy(z), (b - f) / 2 + .010) + wave + off
    return float(s * rx), float(yc - c * ry), z
z_ = lambda u, v: CTOP + (hem(u) - CTOP) * v
def u_of(d):
    """The place along the skirt at so many degrees round her."""
    return ((d - 180) % 360) / 360

# ---------------------------------------------------------------- top of the dress: a closed ring of white cloth round the trunk from under the black ribbon up to the ruffle
BODZ = (1.030, 1.050, 1.070, 1.090, 1.110, 1.130, 1.150)
def bodice(a, z, off=0): return around(z, a, .0042 + off)
# the ruffle: a band that runs over both shoulders and the upper arms, wider than the trunk; rows from its top edge down to its frilled lower edge
RUF = [(1.176, .0300, .005), (1.168, .0340, .007), (1.150, .0380, .010), (1.128, .0400, .012), (1.105, .0420, .020), (1.088, .0400, .028)]          # height, how much wider than the trunk, how far it stands off the trunk
def ruffle(a, r, off=0, k=None):
    z, ex, out = RUF[r]; f, b, w = trunk_at(z); s, c = math.sin(a), math.cos(a); x = math.copysign(abs(s) ** ROUNDED, s) * (w + .005 + out + ex * abs(s) ** 1.5); y = (f + b) / 2 - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + .005 + out * .8)
    z += .0075 * math.cos(16 * a) * step(1.13, 1.088, z) * (k if k is not None else 1) + .004 * math.cos(23 * a) * step(1.160, 1.176, z)
    return T(x, y, z)
# ---------------------------------------------------------------- the black ribbon under the breast, its bow in front and the two long ends
RIBZ = (1.030, 1.066); RIBOFF = .0085
BOWC = (0, -.1135, 1.050)                                # knot of the bow in front
TAILS = [(1.040, .0060, -.111), (1.010, .0130, -.114), (.975, .0190, -.119), (.940, .0230, -.121), (.900, .0250, -.124), (.862, .0260, -.125)]          # the two ends: height, aside, depth (mirrored)
def tail(s, t, v, off=0):
    """t: across the end (0 to 1), v: from the knot (0) down to its cut end (1)."""
    z = 1.040 - (1.040 - .862) * v; a = float(np.interp(-z, [-q[0] for q in TAILS], [q[1] for q in TAILS])); d = float(np.interp(-z, [-q[0] for q in TAILS], [q[2] for q in TAILS]))
    d = min(d, -(wy(z) + .024)); return (s * (a + (t - .5) * .0150 * (1 + .25 * v)), d - off, z)
BCH, BROWS = 2, 4
# ---------------------------------------------------------------- the choker and the crossed straps
def choker_xyz(a, t, off=0):
    z = 1.2435 + .0215 * t; rx, f, b = .0430 + off, -.0400 - off, .0455 + off; return (math.sin(a) * rx, (f + b) / 2 - math.cos(a) * (b - f) / 2, z)
STRAP_F = [(.034, 1.246), (.020, 1.235), (.0, 1.222), (-.022, 1.205), (-.050, 1.187), (-.082, 1.170), (-.096, 1.1600)]          # one strap in front, from the choker over the middle to the ruffle on the other side (x, height)
STRAP_B = [(.034, 1.246), (.048, 1.230), (.064, 1.208), (.080, 1.186), (.092, 1.166)]
# ---------------------------------------------------------------- sleeves: a puff on the upper arm gathered at the ruffle and at the elbow, then a bell that opens wide and ends halfway down the forearm. x: how far from the middle, the arm straight
SX = (.130, .150, .175, .205, .235, .262, .285, .300, .315, .335, .355, .375, .392)
SUP = (.0420, .0560, .0680, .0700, .0690, .0600, .0480, .0420, .0520, .0660, .0760, .0800, .0820)
SLOW = (.0420, .0580, .0700, .0720, .0700, .0620, .0500, .0430, .0580, .0800, .0980, .1080, .1120)
SDEEP = (.0420, .0560, .0680, .0700, .0690, .0600, .0480, .0420, .0540, .0700, .0800, .0840, .0860)
_su, _sl, _sd = (even(SX, q) for q in (SUP, SLOW, SDEEP)); ARMZ, ARMY = 1.195, lambda x: _c(x, (.09, .19, .30, .40, .47), (.021, .0275, .0250, .0200, .0185))
def sleeve(s, u, x, off=0):
    """u: round the arm, 0 above, a quarter in front."""
    a = math.tau * u; up, fore = math.cos(a), math.sin(a); r = _su(x) if up > 0 else _sl(x); d = _sd(x); k = 1 + .050 * step(.30, .39, x) * math.cos(math.tau * 9 * u + 1) + .020 * step(.16, .22, x) * math.cos(math.tau * 6 * u)
    return A(s * x, ARMY(x) - fore * (d * k + off), ARMZ + up * (r * k + off))
PUFF = [(.340, .025, 1.100), (.350, .024, 1.080), (.360, .024, 1.060)]          # the lowest part of each bell hangs on two small bones
# ---------------------------------------------------------------- legs: the common body; boots over them
# ---------------------------------------------------------------- the crown of the head (the skull under the hair) and the horns
CROWN, CSIZE = np.array((0, .003, 1.416)), (.1060, .1150, .1110, .0990)          # middle; half width, front, back, up
def crown(az, el, off=0):
    a, e = deg(az), deg(el); s, c = math.sin(a), math.cos(a); k = 1 if el > 0 else .8; ce = math.cos(e) ** (1 if el > 0 else .4)
    off += step(38, 60, el) * (-.0030 * math.exp(-(s * ce * CSIZE[0] / .0045) ** 2) * step(-.10, .25, c * ce))
    return (float(s * ce * (CSIZE[0] + off)), float(CROWN[1] - c * ce * ((CSIZE[1] if c > 0 else CSIZE[2]) + off)), float(CROWN[2] + math.sin(e) * (CSIZE[3] + off) * k))
def low_edge(az): return float(np.interp(abs(az), (0, 20, 40, 56, 74, 88, 100, 125, 180), (-24, -24, -24, -30, -38, -46, -54, -58, -60)))          # the hair line: a straight fringe low over the forehead, down before the ear and behind it to the nape
HORN = [(.092, -.010, 1.412), (.106, -.012, 1.440), (.114, -.014, 1.470), (.110, -.016, 1.500), (.099, -.019, 1.530), (.084, -.022, 1.560), (.069, -.025, 1.586)]          # middle line of a horn at her left; radius at the base .0215
HORNR = lambda t: .0215 * (1 - t) ** .85 + .0012
# ---------------------------------------------------------------- the long hair. The mass behind: a bow round her neck and back from the one shoulder to the other, read on front, back and side views.
MZ = (1.425, 1.385, 1.340, 1.290, 1.230, 1.160, 1.080, .990, .890, .790, .690, .600)
MW = (.112, .118, .126, .137, .156, .178, .196, .208, .214, .214, .208, .196)
MB = (.118, .126, .138, .150, .166, .182, .194, .204, .212, .214, .210, .200)
MF = (.040, .036, .030, .024, .018, .012, .004, -.004, -.010, -.012, -.010, -.006)
_mw, _mb, _mf = (even(MZ[::-1], q[::-1]) for q in (MW, MB, MF))
def mane(u, z, off=0): a = u * math.pi / 2; w, b, f = _mw(z), _mb(z), _mf(z); return (math.copysign(abs(math.sin(a)) ** .92, u) * (w + off) * (1 - .06 * step(.80, 1, abs(u)) * step(1.36, 1.32, z)), f + (b + off - f) * max(0, math.cos(a)) ** .85, z)
MANES = 13; MU = np.linspace(-.96, .96, MANES); MPZ = (1.385, 1.290, 1.190, 1.090, .990, .890, .790, .690)          # thirteen chains of eight pieces
CHAINS_ = {f"Hair_mane{i}": [mane(u, z) for z in MPZ] for i, u in enumerate(MU)}
# the locks before her shoulders: from behind the ear over the collar bone down her chest, in waves. name, pieces, way (places at her left), half width, colour, how round it is
FRONTL = [(.100, .004, 1.385), (.114, .010, 1.340), (.128, .006, 1.290), (.138, -.012, 1.240), (.140, -.046, 1.200), (.128, -.082, 1.150), (.116, -.108, 1.090), (.130, -.120, 1.030), (.138, -.116, .960), (.124, -.112, .900), (.110, -.108, .850)]
FRONTL2 = [(.096, -.004, 1.380), (.104, -.014, 1.335), (.104, -.036, 1.290), (.108, -.058, 1.245), (.118, -.090, 1.200), (.122, -.112, 1.150), (.108, -.126, 1.095), (.100, -.128, 1.040), (.112, -.124, .990)]
LOOSE = []
for s, k in ((1, "L"), (-1, "R")):
    m_ = lambda q, s=s: [(s * x, y, z) for x, y, z in q]
    LOOSE += [(f"Hair_front{k}", 7, m_(FRONTL), .0230, "hair", .40), (f"Hair_inner{k}", 6, m_(FRONTL2), .0200, "mid", .40)]
for n, pieces, pts, *_ in LOOSE: CHAINS_[n] = [tuple(p) for p in flow(pts, pieces + 1)]
def brow_y(x, z): return -.094 - .175 * min(.045, max(0, z - 1.380)) + 5.15 * x * x
def round_head(p):
    x, y, z = p; ks = math.sqrt(max(.0004, 1 - (max(0, z - CROWN[2]) / CSIZE[3]) ** 2)); qx, qy = x / CSIZE[0], (y - CROWN[1]) / (CSIZE[1] if y < CROWN[1] else CSIZE[2]); return math.atan2(qx, -qy), math.hypot(qx, qy) / ks, z
# strands behind her over the smooth mass: (u0 start across, u1 end across, length low z, half width, turn of the tip, colour); about twenty, wavy
def back_way(u0, u1, low, turn_, phase=0):
    """A wavy strand from under the crown down the mass: it swings from side to side twice on its way and ends in a hook."""
    zs = np.linspace(1.392, low, 13); out = []
    for i, z in enumerate(zs):
        t = i / (len(zs) - 1); u = u0 + (u1 - u0) * step(0, 1.0, t) + .075 * math.sin(math.tau * (t * 2.2 + phase)) * turn_ * step(.05, .35, t) + .12 * turn_ * step(.84, 1, t)
        out.append(mane(max(-1.06, min(1.06, u)), z, -.0060 + .0140 * step(0, .25, t) + .010 * math.sin(math.pi * min(1, t * 1.3)) ** 2 + .006 * math.sin(math.tau * (t * 2.2 + phase + .25)) * step(.1, .5, t) + .014 * step(.80, 1, t)))
    return out
BACK = []
for i in range(19):
    u = -.96 + 1.92 * i / 18; k = 1 if i % 2 == 0 else -1; low = .62 + .04 * math.sin(i * 1.7) + .015 * (i % 3)
    BACK.append((u, u + .05 * k, low, .0300 - .0030 * (i % 3), k * (1 if (i // 2) % 2 == 0 else -1), ("hair", "mid", "deep")[i % 3], (i * .137) % 1))
