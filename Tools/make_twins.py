"""The sisters Eva (black, the big one) and Mor (white, the little one) as plain grey models, to judge build, size and clothes before anything is painted. After the second sheet, with the owner's dresses as drawn: Design/cards/TWINS.md, Teams/confirmed/twins.md.
blender -b --factory-startup -P Tools/make_twins.py -- <folder of a hero with painted eyes> <out folder> <folder for pictures> [lin.blend: Lin as she stands in the fight]
Everything is built in Mor's sizes, read from the sheet. Eva gets the same body through tall(), with longer legs, and the same head a little larger through head(). SIZE makes metres of it.
Always: solid cloth, opaque tights, a skirt that is closed underneath (closed() checks it), plain poses, level or high views. Their weapons are light and smoke and come from the VFX lead."""
import math, os, sys
import bpy, bmesh
import numpy as np
from mathutils import Matrix, Vector
args = sys.argv[sys.argv.index("--") + 1:]; faces_from, out, review = (os.path.abspath(a) for a in args[:3]); beside = args[3] if len(args) > 3 else None
TALL = dict(Eva=1.18, Mor=1.02)                         # metres, with the band
TOP, CHIN = 1.1995, .708; SIZE = TALL["Mor"] / TOP     # top of the band and chin in Mor's sizes
TAU, PI = math.tau, math.pi
sin, cos = math.sin, math.cos
GREY = dict(skin=.90, white=.95, eva=.40, eva2=.33, mor=.80, mor2=.72, black=.34, black2=.29, pale=.88, pale2=.80, dark=.22, tights_eva=.27, tights_mor=.93, edge=.24)

def smooth(xs, ys):
    """A soft way through the points, without overshoot."""
    d = np.diff(ys) / np.diff(xs); g = np.r_[d[0], [0 if a * b <= 0 else 2 * a * b / (a + b) for a, b in zip(d, d[1:])], d[-1]]
    def f(x):
        x = min(max(x, xs[0]), xs[-1]); i = min(len(xs) - 2, max(0, int(np.searchsorted(xs, x, "right")) - 1)); h = xs[i + 1] - xs[i]; u = (x - xs[i]) / h
        return ((1 + 2 * u) * (1 - u) ** 2 * ys[i] + u * (1 - u) ** 2 * h * g[i] + u * u * (3 - 2 * u) * ys[i + 1] + u * u * (u - 1) * h * g[i + 1])
    return f
def way(points, n):
    """n points at even steps along a curve through the given ones."""
    p = np.array([tuple(q) for q in points], float); t = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; f = [smooth(t, p[:, k]) for k in range(3)]
    return [Vector((f[0](x), f[1](x), f[2](x))) for x in np.linspace(0, t[-1], n)]

# ---------------------------------------------------------------- shapes, collected in one list for each part
class Part:
    def __init__(self): self.V, self.F, self.C = [], [], []
    def add(self, v, f, colour): n = len(self.V); self.V += [Vector(q) for q in v]; self.F += [tuple(n + i for i in q) for q in f]; self.C += [colour] * len(f)
    def loft(self, rings, colour, ends=True):
        n = len(rings[0]); v = [p for r in rings for p in r]; f = [(a * n + i, a * n + (i + 1) % n, (a + 1) * n + (i + 1) % n, (a + 1) * n + i) for a in range(len(rings) - 1) for i in range(n)]
        if ends:
            for k, r in ((0, rings[0]), (len(rings) - 1, rings[-1])): v.append(sum((Vector(p) for p in r), Vector()) / n); f += [(k * n + i, k * n + (i + 1) % n, len(v) - 1) for i in range(n)]
        self.add(v, f, colour)
    def ball(self, c, r, colour, m=None, n=16, k=10):
        m = m or Matrix.Identity(3); c = Vector(c); self.loft([[c + m @ Vector((r[0] * sin(t) * cos(a), r[1] * sin(t) * sin(a), r[2] * cos(t))) for a in np.linspace(0, TAU, n, False)] for t in np.linspace(.08, PI - .08, k)], colour)
    def tube(self, points, r, colour, sides=8, flat=1, closed=False, out_=None):
        """r: radius or a function along the tube; flat: thickness against width; out_: the way the flat side looks."""
        p = [Vector(q) for q in points]; n = len(p); rad = r if callable(r) else lambda u: r; rings = []; side = None
        for i in range(n):
            t = (p[(i + 1) % n] - p[i - 1]) if closed else (p[min(i + 1, n - 1)] - p[max(i - 1, 0)]); t.normalize()
            if out_: o = out_(p[i]); o = (o - t * o.dot(t)).normalized()
            else:
                if side is None: side = t.cross(Vector((0, 0, 1)) if abs(t.z) < .9 else Vector((0, 1, 0)))
                side = (side - t * side.dot(t)).normalized(); o = side
            a = t.cross(o); x = max(.0006, rad(i / (n - 1))); rings.append([p[i] + a * cos(g) * x + o * sin(g) * x * flat for g in np.linspace(0, TAU, sides, False)])
        if closed: self.loft(rings + [rings[0]], colour, False)
        else: self.loft(rings, colour)
    def sheet(self, grid, thick, colour, wrap=False):
        """A cloth with thickness; grid[row][column]. wrap: the columns close to a ring."""
        g = np.array([[tuple(p) for p in r] for r in grid], float); R, N = g.shape[:2]; du = (np.roll(g, -1, 1) - np.roll(g, 1, 1)) if wrap else np.gradient(g, axis=1)
        n = np.cross(du, np.gradient(g, axis=0)); n /= np.linalg.norm(n, axis=2, keepdims=True) + 1e-9; v = list((g + n * thick / 2).reshape(-1, 3)) + list((g - n * thick / 2).reshape(-1, 3)); o = R * N; f = []
        for a in range(R - 1):
            for b in range(N if wrap else N - 1): c = (b + 1) % N; q = (a * N + b, a * N + c, (a + 1) * N + c, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]
        rims = [[b for b in range(N)], [(R - 1) * N + b for b in range(N)]] if wrap else [[b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]]
        for rim in rims: f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]
        self.add(v, f, colour)

# ---------------------------------------------------------------- head: middle of the round hair, half sizes; the face of our own heroes, larger and rounder
MID, WIDE, FRONT, BACK, HIGH = Vector((0, .045, .935)), .202, .192, .205, .205
def skull(az, el, off=0):
    """az in degrees from the front to her left, el from the middle up."""
    a, e = math.radians(az), math.radians(el); y = -cos(a) * cos(e); return MID + Vector((sin(a) * cos(e) * (WIDE + off), y * ((FRONT if y < 0 else BACK) + off), sin(e) * (HIGH + off)))
def face_place(p):
    x, y, z = p.x * 1.45, p.y * 1.38 - .024, .711 + (p.z - 1.431) * 1.43
    e = max(0, 1 - ((abs(x) - .066) / .075) ** 2) * max(0, 1 - ((z - .846) / .085) ** 2); z += (z - .846) * .55 * e; x += math.copysign((abs(x) - .066) * .24 * e, x)      # larger eyes
    x *= 1 + .07 * math.exp(-((z - .765) / .040) ** 2)                                                          # full cheeks, small chin
    return Vector((x, y, z))

# ---------------------------------------------------------------- Eva is no larger copy of Mor: longer legs, a head smaller for her height
LEGS = smooth([-.2, 0, .06, .242, .475, .598, CHIN, 1.0], [-.216, 0, .066, .320, .630, .755, .838, 1.15])
def tall(p): return Vector((p[0] * 1.06, p[1] * 1.06, LEGS(p[2])))
HEAD = (TALL["Eva"] / SIZE - .838) / (TOP - CHIN)
def head(p): return Vector((p[0] * HEAD, p[1] * HEAD, .838 + (p[2] - CHIN) * HEAD))
def grown(part, who, how):
    if who == "Eva": part.V = [how(v) for v in part.V]
    return part

# ---------------------------------------------------------------- dress: from the ruffled edge over the chest to the hem, gathered under the bow; bare shoulders above it
TRUNK = [(.255, .240, .216), (.30, .222, .199), (.36, .190, .168), (.42, .150, .131), (.455, .122, .104), (.480, .107, .089), (.505, .107, .087), (.55, .109, .086), (.600, .106, .080)]
RX, RY = smooth([r[0] for r in TRUNK], [r[1] for r in TRUNK]), smooth([r[0] for r in TRUNK], [r[2] for r in TRUNK]); WAIST, HEM, EDGE = .478, .255, .595
BARE = [(.54, .100, .077), (.60, .099, .073), (.635, .094, .064), (.660, .078, .053), (.680, .058, .046), (.700, .043, .041), (.735, .038, .038)]
SX, SY = smooth([r[0] for r in BARE], [r[1] for r in BARE]), smooth([r[0] for r in BARE], [r[2] for r in BARE])
def dress(a, z, off=0):
    """a = 0 is the front, positive to her left."""
    t = max(0, min(1, (WAIST - z) / (WAIST - HEM))); k = off + .014 * t * cos(13 * a) + .004 * t * cos(7 * a + 1) + .0025 * (z < WAIST) * cos(26 * a) * max(0, 1 - 3 * t); return Vector((sin(a) * (RX(z) + k), .012 - cos(a) * (RY(z) + k), z))
def normal(p, z0=0): return Vector((p.x, p.y - .012, 0)).normalized()

def bow(s, c, n, wide, colour, tails=.09, up=Vector((0, 0, 1)), knot=None):
    """Two loops, a knot and two tails; n: the way it looks."""
    n = Vector(n).normalized(); side = up.cross(n).normalized(); u = n.cross(side); c = Vector(c)
    for k in (1, -1):
        rings = []
        for t in np.linspace(0, 1, 9):
            h = wide * (.13 + .52 * sin(PI * min(1, t * .80 + .06)) ** 1.1) * (1 if t < .97 else .75); m = c + side * k * wide * t + u * wide * .10 * t + n * wide * .30 * sin(PI * t) ** .8
            rings.append([m + u * cos(g) * h + n * sin(g) * h * .42 * (1 - .4 * t) for g in np.linspace(0, TAU, 12, False)])
        s.loft(rings, colour)
        if tails: s.sheet([[c + side * (k * (wide * .10 + t * tails * .42) + q * wide * (.10 + .17 * t)) - u * (tails * t * (1 - .13 * (1 - abs(q) if t == 1 else 0))) + n * (.004 + .016 * sin(t * 5)) for q in (-1, 0, 1)] for t in np.linspace(0, 1, 6)], .006, colour)
    s.ball(c + n * wide * .10, (wide * .17, wide * .17, wide * .20), knot or colour, Matrix((side, n, u)).transposed(), 10, 7)

def arm_line(s, elbow, wrist): return way([Vector((s * .070, .012, .640)), Vector((s * .112, .012, .630)), Vector(elbow), Vector(wrist)], 14)
def hand(b, wrist, along, palm, curl, s):
    """A small hand; along: way of the fingers, palm: way the palm looks, curl: 0 open to 1 closed; two numbers: the first finger, then the rest."""
    first, curl = curl if isinstance(curl, tuple) else (curl, curl)
    x = Vector(along).normalized(); n = Vector(palm); n = (n - x * n.dot(x)).normalized(); w = x.cross(n) * s; o = Vector(wrist); m = Matrix((x, w, n)).transposed()
    b.ball(o + x * .024, (.034, .027, .0165), "skin", m)
    for i in range(4):
        q = o + x * .046 + w * (.0195 - .013 * i); d = x; pts = [q - x * .012, q]; step_ = (.0165, .013, .010)
        for k in range(3): g = (first if i == 0 else curl) * (1.45, 1.55, 1.0)[k] + .10; d = (d * cos(g) + n * sin(g)).normalized(); q = q + d * step_[k] * (.86 if i in (0, 3) else 1); pts.append(q)
        b.tube(way(pts, 9), lambda u: .0082 * (1 - .25 * u) * (1 if u < .95 else .7), "skin", 8)
    t = [o + x * .010 + w * .020, o + x * .026 + w * (.036 - .006 * curl) + n * .006, o + x * (.044 - .008 * curl) + w * (.040 - .018 * curl) + n * (.010 + .022 * curl)]; b.tube(way(t, 7), lambda u: .0092 * (1 - .22 * u), "skin", 8)

def body(who, pose):
    """The same for both but for the grey of the cloth and what the sheet draws for one of them only."""
    b = Part(); eva = who == "Eva"; cloth, dark_ = ("black", "black2") if eva else ("pale", "pale2"); trim = "dark"; tights = "tights_eva" if eva else "tights_mor"; ring = np.linspace(0, TAU, 78, False)
    b.loft([[Vector((sin(a) * SX(z), .012 - cos(a) * SY(z), z)) for a in np.linspace(0, TAU, 28, False)] for z in np.linspace(.54, .735, 14)], "skin")
    b.loft([[dress(a, z) for a in ring] for z in np.linspace(EDGE, HEM, 30)], cloth)                               # closed at both ends
    # hem: a pleated ruffle with its cord
    b.sheet([[dress(a, .284 - .044 * v, .005 + .024 * v + .010 * v * cos(28 * a)) for a in np.linspace(0, TAU, 224, False)] for v in np.linspace(0, 1, 5)], .008, dark_, True)
    b.tube([dress(a, .283, .008) for a in np.linspace(0, TAU, 90, False)], .0055, cloth, 6, closed=True)
    # the petticoat: a solid cushion of pleats that closes the skirt from below; the legs come out of it
    def under(a, z, k): q = dress(a, HEM + .01); return Vector((q.x * k, .012 + (q.y - .012) * k, z))
    b.loft([[under(a, z, k * (1 + .018 * cos(30 * a))) for a in np.linspace(0, TAU, 150, False)] for z, k in ((.300, .86), (.272, .93), (.250, .95), (.246, .90), (.252, .70), (.258, .45), (.260, .15))], dark_)
    # upper edge: a small ruffle that stands up, its cord, the cord under the chest
    b.sheet([[dress(a, EDGE - .012 + .034 * v, .002 + .010 * v + .0045 * v * cos(32 * a)) for a in np.linspace(0, TAU, 224, False)] for v in np.linspace(0, 1, 4)], .006, dark_, True)
    b.tube([dress(a, EDGE - .008, .003) for a in ring], .005, cloth, 6, closed=True); b.tube([dress(a, WAIST, .001) for a in ring], .0065, dark_, 8, .6, True, normal)
    for s in (1, -1):                                  # thin straps over the shoulders, Eva has two on each side
        for x in ((.036, .058) if eva else (.052,)):
            top = next(z for z in np.linspace(.735, .60, 200) if SX(z) > x); zs = EDGE + (top - EDGE) * np.sin(np.linspace(0, PI / 2, 9)); y = lambda z: SY(z) * max(0, 1 - (x / SX(z)) ** 2) ** .5
            pts = [Vector((s * x, .012 - y(z), z)) for z in zs] + [Vector((s * x, .012 + y(z), z)) for z in zs[-2::-1]]; mid = Vector((s * x * .6, .012, .60)); b.tube([p + (p - mid).normalized() * .003 for p in pts], .0062, dark_, 8, .45, out_=lambda p, m=mid: p - m)
    bow(b, dress(0, .572, .012), (0, -1, .12), .044, trim, .078)
    for s in (1, -1): p = dress(s * 1.30, .352, .014); bow(b, p, normal(p) + Vector((0, 0, .30)), .046, trim, .066)
    # legs in opaque tights, plain flat shoes
    for s, k in ((1, "L"), (-1, "R")):
        dx, dy, turn = pose.get("feet", {}).get(k, (0, 0, 0)); go = lambda z: max(0, 1 - z / .30); c_, s_ = cos(turn), sin(turn)
        def foot(p): x, y = p[0] - s * .060, p[1] - .012; return Vector((s * .060 + x * c_ - y * s_ + dx, .012 + x * s_ + y * c_ + dy, p[2]))
        leg = [(.300, .056, .012, .054), (.25, .057, .012, .052), (.20, .058, .010, .048), (.155, .058, .011, .0455), (.115, .058, .016, .0445), (.075, .058, .018, .038), (.045, .058, .015, .034), (.025, .058, .013, .033)]
        b.loft([[Vector((s * x + r * cos(a) + dx * go(z), y + r * 1.04 * sin(a) + dy * go(z), z)) for a in np.linspace(0, TAU, 18, False)] for z, x, y, r in leg], tights)
        def shoe(a, v): c, q = cos(a), sin(a); long_ = .076 if q < 0 else .046; return Vector((s * .060 + c * .040 * v, .012 + math.copysign(abs(q) ** .85, q) * long_ * v, 0))
        A = np.linspace(0, TAU, 28, False); toe = lambda a: max(0, -sin(a))
        b.loft([[foot(shoe(a, w) + Vector((0, 0, z))) for a in A] for z, w in ((0, .97), (.008, 1.01), (.010, 1.01))], "edge" if eva else "pale2")
        b.loft([[foot(shoe(a, w) + Vector((0, -.004 * k, z - .018 * k * toe(a) * (z > .02)))) for a in A] for z, w, k in ((.008, .97, 0), (.022, 1.0, 0), (.034, .95, .3), (.044, .86, .7), (.050, .76, .9))], "black2" if eva else "white")
        b.tube([foot(q) for q in way([(s * .060 + .041 * k, .012 - .010 * (1 - k * k), .030 + .033 * (1 - k * k) ** .6) for k in np.linspace(-1, 1, 11)], 13)], .0060, "edge" if eva else "pale2", 8, .6, out_=lambda p, m=foot((s * .060, .012, .02)): p - m)
    # bare arms, a puffed band with two ruffles on the upper arm
    for s, k in ((1, "L"), (-1, "R")):
        elbow, wrist, along, palm, curl = pose[k]; line = arm_line(s, elbow, wrist); b.tube(line, lambda u: .0335 - .0105 * u, "skin", 14)
        hand(b, wrist, along, palm, curl, s); d = (line[5] - line[3]).normalized(); c = line[4]; side = d.cross(Vector((0, 1, 0))).normalized(); up = side.cross(d)
        g_ = np.linspace(0, TAU, 56, False); q = lambda a: side * cos(a) + up * sin(a); puff = .006 if eva else 0      # Eva's are fuller
        b.loft([[c + d * x + q(a) * (r + puff * (r > .037)) * (1 + .035 * cos(14 * a) * (r > .037)) for a in g_] for x, r in ((-.024, .031), (-.020, .039), (-.008, .043), (.008, .043), (.020, .038), (.024, .030))], cloth)
        for f in (1, -1): b.sheet([[c + d * f * (.020 + .020 * v) + q(a) * (.036 + .013 * v + .0045 * v * cos(14 * a)) for a in g_] for v in np.linspace(0, 1, 4)], .005, dark_, True)
        if not eva: b.tube([c + q(a) * .0445 for a in g_[::2]], .0075, trim, 8, .45, True, lambda p: p - c)          # Mor's black ribbon
    return b

def band():
    """The ruffled band over the head, from ear to ear."""
    b = Part()
    def arc(phi, r, y): t = math.radians(phi); return MID + Vector((sin(t) * (WIDE + r), y - .018 + .036 * (abs(phi) / 78) ** 2, cos(t) * (HIGH + r)))
    P = np.linspace(-80, 80, 180)
    for f, long_, n in ((-1, .046, 26), (1, .034, 24)):
        end = lambda p: min(1, (81 - abs(p)) / 16) ** .6
        b.sheet([[arc(p, .010 + long_ * end(p) * v ** 1.2 * (.80 + .20 * abs(cos(math.radians(p) * n / 2))), f * (.006 + .050 * v ** .8) + .008 * v * cos(math.radians(p) * n)) for p in P] for v in np.linspace(0, 1, 5)], .007, "white")
    b.tube([arc(p, .012, 0) for p in P[::3]], .011, "white", 8, .6, out_=lambda p: p - MID)
    return b

# ---------------------------------------------------------------- hair
def lock(h, points, wide, colour, thick=.36, n=16, shape=None):
    shape = shape or (lambda u: min(1, .02 + 4.2 * u) ** .7 * (1 - max(0, (u - .45) / .55) ** 1.6))
    h.tube(way(points, n), lambda u: wide * shape(u), colour, 10, thick, out_=lambda p: p - Vector((0, MID.y, min(p.z, MID.z))))
def cap(h, line, colour):
    A = np.linspace(-180, 180, 96, False); h.loft([[skull(a, line(a), -.03) for a in A]] + [[skull(a, line(a) + (88 - line(a)) * t, .0025 * cos(math.radians(a) * 22) * sin(PI * t) ** .5) for a in A] for t in np.linspace(0, 1, 16)], colour)
def curtain(who):
    """The falling hair as a wall round the back: half width and depth at a height."""
    if who == "Eva": Z, X, Y = (.52, .62, .70, .80, .935), (.150, .172, .176, .192, .202), (.165, .172, .176, .196, .205)
    else: Z, X, Y = (.28, .40, .52, .66, .80, .935), (.350, .372, .330, .256, .210, .202), (.262, .280, .262, .226, .210, .205)
    fx, fy = smooth(Z, X), smooth(Z, Y); back = lambda z: .050 * min(1, max(0, (.76 - z) / .14))                 # behind the arms
    def f(az, z, off=0): a = math.radians(az); return Vector((sin(a) * (fx(z) + off), MID.y + back(z) - cos(a) * (fy(z) + off), z))
    return f
def fringe(h, rows, colour):
    for (az0, el0), (az1, z1), wide, lift in rows:
        e = math.degrees(math.asin(max(-1, min(1, (z1 - MID.z) / HIGH)))); pts = [skull(az0 + (az1 - az0) * t ** .8, el0 + (e - el0) * t, lift * sin(PI * min(1, .08 + t * .92)) ** .6 + .004 * (1 - t)) for t in np.linspace(0, 1, 8)]
        lock(h, pts, wide, colour, .30, 14, lambda u: min(1, .35 + 2.2 * u) * (1 - max(0, (u - .50) / .50) ** 1.5))
def hair(who):
    h = Part(); f = curtain(who); main, deep = ("eva", "eva2") if who == "Eva" else ("mor", "mor2")
    cap(h, lambda a: float(np.interp(abs(a), (0, 40, 62, 80, 100, 180), (14, 13, 4, -4, -14, -20))), main)
    low = .56 if who == "Eva" else .33; start, count = (84, 9) if who == "Eva" else (80, 11)
    h.sheet([[f(az, .97 + (low + .03 * cos(math.radians(az) * 9) - .97) * v, -.022) for az in np.linspace(start, 360 - start, 60)] for v in np.linspace(0, 1, 14)], .020, deep)      # the inner wall, so that nothing shows through
    for i, az in enumerate(np.linspace(start + 6, 354 - start, count)):
        s = 1 if az < 180 else -1; edge = abs(az - 180) / (180 - start); tip = low - (.030 if i % 2 else .062) + (.02 if who == "Eva" else .05) * edge
        wave = (lambda t: 9 * sin(t * 6.0 + i * .9)) if who == "Eva" else (lambda t: 7 * sin(t * 8.5 + i * .8)); o_ = .002 + .009 * (i % 2); pts = [skull(az, 64 - 60 * t, -.012 + (o_ + .012) * t ** .5) for t in np.linspace(0, .9, 5)] + [f(az + wave(t) * t - s * edge * (0 if who == "Eva" else -4) * t, .93 + (tip - .93) * t, o_ + .012 * t * sin(t * 9 + i * .7) + (.045 if who == "Eva" else .034) * (max(0, t - .74) / .26) ** 1.3) for t in np.linspace(.04, 1, 12)]
        lock(h, pts, .050 if who == "Eva" else .062, main, .34, 26, lambda u: min(1, .02 + 3.4 * u) ** .7 * (1 - max(0, (u - .58) / .42) ** 1.8))
    for az in range(100, 280, 20):                     # strands over the crown behind the band
        lock(h, [skull(az, 84 - 74 * t, .002 + .007 * sin(PI * t) ** .6) for t in np.linspace(0, 1, 8)], .034, main, .18, 12, lambda u: sin(PI * min(1, .06 + .92 * u)) ** .8)
    if who == "Eva":
        fringe(h, (((-6, 66), (-52, .872), .040, .014), ((6, 66), (52, .872), .040, .014), ((-4, 68), (-34, .884), .040, .018), ((4, 68), (34, .884), .040, .018), ((-2, 70), (-15, .880), .034, .022), ((2, 70), (17, .884), .034, .022), ((0, 72), (2, .868), .026, .026)), main)
        for s in (1, -1):
            lock(h, [skull(s * 50, 60, -.012), skull(s * 57, 40, .002), skull(s * 66, 12, .012), (s * .176, -.052, .84), (s * .160, -.068, .75), (s * .150, -.080, .67), (s * .172, -.084, .605)], .032, main)
            lock(h, [skull(s * 66, 56, -.012), skull(s * 74, 36, .002), skull(s * 80, 6, .010), (s * .190, -.004, .82), (s * .176, -.016, .72), (s * .200, -.020, .62)], .034, deep)
            a = Vector((s * .206, .030, .952))         # the small side tails, tied with a bow
            for pts, w in ((((0, 0, 0), (.045, -.006, .010), (.082, -.012, -.030), (.086, -.016, -.100), (.062, -.018, -.165), (.050, -.016, -.200), (.066, -.014, -.226)), .032), (((0, .01, 0), (.036, .020, -.004), (.060, .026, -.060), (.052, .026, -.130), (.028, .020, -.180), (.030, .018, -.205)), .030), (((0, -.01, 0), (.030, -.026, -.010), (.044, -.034, -.070), (.030, -.036, -.130), (.036, -.036, -.165)), .022)):
                lock(h, [a + Vector((s * x, y, z)) for x, y, z in pts], w, main, .55, 16)
            bow(h, a + Vector((s * .014, -.010, .004)), (s * .75, -.62, .10), .062, "dark", .050)
    else:
        fringe(h, (((14, 66), (-54, .872), .042, .012), ((20, 66), (54, .872), .042, .014), ((10, 70), (-36, .884), .042, .017), ((18, 68), (37, .882), .036, .018), ((8, 72), (-16, .876), .038, .021), ((14, 72), (18, .892), .030, .022), ((11, 74), (1, .880), .028, .026)), main)
        for s in (1, -1):
            lock(h, [skull(s * 50, 60, -.012), skull(s * 57, 40, .002), skull(s * 66, 12, .012), (s * .178, -.050, .84), (s * .166, -.068, .74), (s * .152, -.084, .645), (s * .176, -.092, .55)], .030, main)
            lock(h, [skull(s * 66, 56, -.012), skull(s * 74, 36, .002), skull(s * 80, 6, .010), (s * .198, .012, .80), (s * .226, .062, .68), (s * .305, .082, .57), (s * .345, .088, .47), (s * .412, .080, .385)], .044, main, .36, 22)
            bow(h, (s * .216, .010, .945), (s * .80, -.58, .10), .068, "dark", .115)
    return h

# ---------------------------------------------------------------- drawing: soft shade, one thin line around
sc = bpy.context.scene
KEY = Vector((.45, -.62, .64)).normalized()
def paint(name, grey, pic=None, ink=False, dim=1):
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); new, link = t.nodes.new, t.links.new; glow, end = new("ShaderNodeEmission"), new("ShaderNodeOutputMaterial"); lin = lambda c: (c ** 2.2,) * 3 + (1,)
    if ink: glow.inputs[0].default_value = lin(max(.10, grey * .42)); m.use_backface_culling = True; link(glow.outputs[0], end.inputs[0]); return m
    geo, dot, ramp, tone, mul = new("ShaderNodeNewGeometry"), new("ShaderNodeVectorMath"), new("ShaderNodeMapRange"), new("ShaderNodeMix"), new("ShaderNodeMix"); dot.operation = "DOT_PRODUCT"; dot.inputs[1].default_value = KEY
    ramp.interpolation_type = "SMOOTHSTEP"; ramp.inputs[1].default_value, ramp.inputs[2].default_value = -.35, .45; tone.data_type = mul.data_type = "RGBA"; tone.inputs[6].default_value = lin(.74); tone.inputs[7].default_value = (1, 1, 1, 1); mul.blend_type = "MULTIPLY"; mul.inputs[0].default_value = 1; mul.inputs[6].default_value = lin(grey)
    link(geo.outputs["Normal"], dot.inputs[0]); link(dot.outputs["Value"], ramp.inputs[0]); link(ramp.outputs[0], tone.inputs[0]); link(tone.outputs[2], mul.inputs[7]); link(mul.outputs[2], glow.inputs[0]); link(glow.outputs[0], end.inputs[0])
    if pic:
        tex, hue, cut, clear, both = new("ShaderNodeTexImage"), new("ShaderNodeHueSaturation"), new("ShaderNodeMath"), new("ShaderNodeBsdfTransparent"), new("ShaderNodeMixShader"); tex.image = bpy.data.images.load(pic, check_existing=True); hue.inputs["Saturation"].default_value = 0; hue.inputs["Value"].default_value = dim
        cut.operation = "GREATER_THAN"; cut.inputs[1].default_value = .4; link(tex.outputs[0], hue.inputs["Color"]); link(hue.outputs[0], mul.inputs[6]); link(tex.outputs[1], cut.inputs[0]); link(cut.outputs[0], both.inputs[0]); link(clear.outputs[0], both.inputs[1]); link(glow.outputs[0], both.inputs[2]); link(both.outputs[0], end.inputs[0]); tone.inputs[6].default_value = lin(.92)
    return m
MATS = {n: paint(n, g) for n, g in GREY.items()}; INKS = {n: paint(n + " line", g, ink=True) for n, g in GREY.items()}
def lined(me, name, thick, inks):
    edge = me.copy(); bm = bmesh.new(); bm.from_mesh(edge); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.00004); bm.normal_update()
    for v in bm.verts: v.co += v.normal * thick
    bmesh.ops.reverse_faces(bm, faces=bm.faces); bm.to_mesh(edge); bm.free()
    for i, m in enumerate(inks): edge.materials[i] = m
    e = bpy.data.objects.new(name + " line", edge); sc.collection.objects.link(e); return e
def made(part, name):
    names = sorted(set(part.C)); me = bpy.data.meshes.new(name); me.from_pydata([tuple(v * SIZE) for v in part.V], [], part.F)
    for n in names: me.materials.append(MATS[n])
    for p, c in zip(me.polygons, part.C): p.material_index = names.index(c); p.use_smooth = True
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); tri = sum(len(f.verts) - 2 for f in bm.faces); bm.to_mesh(me); bm.free(); me.update()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); print("TWIN", name, "triangles", tri); return [o, lined(me, name, .0028, [INKS[n] for n in names])]
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
MATS = {n: paint(n, g) for n, g in GREY.items()}; INKS = {n: paint(n + " line", g, ink=True) for n, g in GREY.items()}
bpy.ops.import_scene.fbx(filepath=os.path.join(faces_from, "Hero.fbx")); source = bpy.data.objects["Face"]; pics = dict(l.split("=") for l in open(os.path.join(faces_from, "materials.txt"), encoding="utf-8").read().split("\n") if "=" in l)
def face(name):
    grown_face = head if name.startswith("Eva") else lambda p: p
    me = source.data.copy(); o = bpy.data.objects.new(name, me); mw = source.matrix_world.copy()
    if me.shape_keys: o.shape_key_clear()
    for v in me.vertices: v.co = grown_face(face_place(mw @ v.co)) * SIZE
    drop = [i for i, m in enumerate(me.materials) if "Highlight" in m.name]; skin = [i for i, m in enumerate(me.materials) if "_Face_00_SKIN" in m.name]; sc.collection.objects.link(o)
    for i, m in enumerate(me.materials): me.materials[i] = paint(name + m.name, .9, os.path.join(faces_from, next(v for k, v in pics.items() if m.name.startswith(k))), dim=(.34 if name.startswith("Eva") else .62) if "Iris" in m.name else 1)
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in drop], context="FACES"); bm.to_mesh(me); bm.free(); me.update()
    e = lined(me, name, .0016, [INKS["skin"]] * len(me.materials)); bm = bmesh.new(); bm.from_mesh(e.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index not in skin], context="FACES"); bm.to_mesh(e.data); bm.free(); return [o, e]

SHEET = {k: (Vector((s * .255, .006, .600)), Vector((s * .385, .000, .556)), (s, 0, -.22), (0, -.25, -1), .04) for s, k in ((1, "L"), (-1, "R"))}
# as on the card: Eva in front, one arm out for her sister; Mor quiet, a finger at her smile
CARD = {"Eva": {"L": (Vector((.235, -.050, .632)), Vector((.340, -.130, .640)), (.80, -.42, .55), (.42, -.90, .10), .10), "R": (Vector((-.190, .010, .530)), Vector((-.240, -.050, .425)), (-.30, -.30, -1), (.90, -.30, -.2), .75), "feet": {"L": (.045, -.020, .25), "R": (-.045, .030, -.30)}},
        "Mor": {"L": (Vector((.172, .020, .520)), Vector((.196, -.020, .405)), (.10, -.12, -1), (-1, 0, 0), .20), "R": (Vector((-.178, -.055, .525)), Vector((-.090, -.178, .640)), (.35, -.10, .95), (.35, .93, 0), (.12, 1))}}
def closed(part, who, pose):
    """From below nothing but petticoat, tights and shoes may be met, and all of it no higher than the petticoat."""
    from mathutils.bvhtree import BVHTree
    tree = BVHTree.FromPolygons(part.V, part.F); lift = tall if who == "Eva" else Vector; high = lift((0, 0, .262)).z; seen, bad = 0, 0
    for a in np.linspace(0, TAU, 72, False):
        for k in np.linspace(.02, .99, 30):
            q = dress(a, HEM); p = lift((q.x * k, .012 + (q.y - .012) * k, -.05)); hit, n, i, d = tree.ray_cast(p, Vector((0, 0, 1))); seen += 1; bad += hit is None or hit.z > high + .001
    print(f"TWIN {who} {pose}: skirt from below, {seen} looks, open {bad}")
got = {}
for who in ("Eva", "Mor"):
    top_ = grown(hair(who), who, head); band_ = grown(band(), who, head)
    for pose, q in (("sheet", SHEET), ("card", CARD[who])):
        b_ = grown(body(who, q), who, tall); closed(b_, who, pose); got[who, pose] = made(b_, f"{who} body {pose}") + made(band_, f"{who} band {pose}") + made(top_, f"{who} hair {pose}") + face(f"{who} face {pose}")
for o in list(bpy.data.objects):
    if o not in [q for l in got.values() for q in l]: bpy.data.objects.remove(o)
if beside:
    with bpy.data.libraries.load(os.path.abspath(beside)) as (src, dst): dst.objects = [n for n in src.objects if n.startswith("Lin")]
    got["Lin"] = [o for o in dst.objects if o]; [sc.collection.objects.link(o) for o in got["Lin"]]
for who in ("Eva", "Mor"): print("TWIN", who, "height", round(max(v.co.z for o in got[who, "sheet"][::2] for v in o.data.vertices), 4), "chin about", round((.838 if who == "Eva" else CHIN) * SIZE, 3))

sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 16; sc.view_settings.view_transform = "Standard"; sc.world = bpy.data.worlds.new("w"); sc.world.use_nodes = True
bg = next(n for n in sc.world.node_tree.nodes if n.type == "BACKGROUND"); bg.inputs[0].default_value = (.58 ** 2.2, .60 ** 2.2, .62 ** 2.2, 1); cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = "VERTICAL"
def shot(name, seen, d, middle, high, size, ortho=True):
    for o in bpy.data.objects:
        if o.type == "MESH": o.hide_render = True
    for key, x, y in seen:
        for o in got[key]: o.hide_render = False; o.location = (x, y, 0)
    d = Vector(d).normalized(); cam.location = Vector(middle) + d * 12; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler(); cam.data.type = "ORTHO" if ortho else "PERSP"; cam.data.ortho_scale = high; sc.render.resolution_x, sc.render.resolution_y = size
    if not ortho: cam.data.angle = 2 * math.atan(high / 2 / 12)
    sc.render.filepath = os.path.join(review, name + ".png"); bpy.ops.render.render(write_still=True)
os.makedirs(review, exist_ok=True); s_ = math.radians(44); down = (0, -cos(s_), sin(s_))
for who in ("Eva", "Mor"):
    for name, d in (("front", (0, -1, 0)), ("back", (0, 1, 0)), ("left", (1, 0, 0)), ("right", (-1, 0, 0)), ("quarter", (-.6, -.75, .12))): shot(f"{who}-{name}", [((who, "sheet"), 0, 0)], d, (0, .03, .59), 1.26, (760, 900))
    shot(f"{who}-face", [((who, "sheet"), 0, 0)], (0, -1, 0), (0, 0, .92 if who == "Eva" else .78), .56, (700, 700)); shot(f"{who}-card", [((who, "card"), 0, 0)], (.35, -1, .10), (0, 0, .59), 1.26, (760, 900))
for n, d in (("front", (0, -1, .06)), ("game", down)): shot("beside-" + n, [(("Eva", "card"), -.02, 0), (("Mor", "card"), .72, 0)] + ([("Lin", -.85, 0)] if beside else []), d, (0, 0, .70), 1.75, (1500, 900), n != "game")
pair = [(("Eva", "card"), -.12, -.32), (("Mor", "card"), .30, .22)]
shot("pair", pair, (-.25, -1, .22), (.06, 0, .60), 1.5, (1100, 900)); shot("real", pair + ([("Lin", -.95, 0)] if beside else []), down, (-.2, 0, .6), 4.7 * 500 / 1080, (900, 500), False)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, "twins-grey.blend"))
