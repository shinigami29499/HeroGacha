"""The twins Eva (black) and Mor (white) as plain grey models, to judge build and size before anything is painted. The model is the owner's chibi sheet, with closed clothes: Design/cards/TWINS.md.
blender -b --factory-startup -P Tools/make_twins.py -- <folder of a hero with painted eyes> <out folder> <folder for pictures> [lin.blend: Lin as she stands in the fight]
One base body for both (face, trunk, dress, arms, legs, ruffled band); hair and weapons are their own. All sizes are read from the sheet: KX metres for a point of the picture, then SIZE for the height in the fight."""
import math, os, sys
import bpy, bmesh
import numpy as np
from mathutils import Matrix, Vector
args = sys.argv[sys.argv.index("--") + 1:]; faces_from, out, review = (os.path.abspath(a) for a in args[:3]); beside = args[3] if len(args) > 3 else None
SIZE = .85                                             # 1.02 m with the band: up to Lin's chest
TAU, PI = math.tau, math.pi
sin, cos = math.sin, math.cos
GREY = dict(skin=.90, white=.95, eva=.40, eva2=.33, mor=.80, mor2=.72, black=.42, black2=.36, pale=.88, pale2=.80, dark=.30, tights_eva=.36, tights_mor=.93, water=.60, light=.98, smoke=.34, edge=.24, ember=.70)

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
    e = max(0, 1 - ((abs(x) - .066) / .075) ** 2) * max(0, 1 - ((z - .846) / .085) ** 2); z += (z - .846) * .42 * e; x += math.copysign((abs(x) - .066) * .16 * e, x)      # larger eyes
    x *= 1 + .07 * math.exp(-((z - .765) / .040) ** 2)                                                          # full cheeks, small chin
    return Vector((x, y, z))

# ---------------------------------------------------------------- dress: one closed shape from the neck to the knee
TRUNK = [(.225, .250, .226), (.25, .244, .220), (.32, .224, .200), (.40, .190, .166), (.46, .150, .130), (.500, .116, .096), (.525, .104, .085), (.57, .105, .083), (.62, .108, .080), (.655, .100, .071), (.680, .078, .060), (.700, .056, .050), (.722, .050, .046)]
RX, RY = smooth([r[0] for r in TRUNK], [r[1] for r in TRUNK]), smooth([r[0] for r in TRUNK], [r[2] for r in TRUNK]); WAIST, HEM = .525, .225
def dress(a, z, off=0):
    """a = 0 is the front, positive to her left."""
    t = max(0, min(1, (WAIST - .02 - z) / (WAIST - .02 - HEM))); k = off + .016 * t * cos(15 * a) + .004 * t * cos(7 * a + 1); return Vector((sin(a) * (RX(z) + k), .012 - cos(a) * (RY(z) + k), z))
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

def arm_line(s, elbow, wrist): return way([Vector((s * .080, .012, .648)), Vector((s * .118, .012, .634)), Vector(elbow), Vector(wrist)], 14)
def hand(b, wrist, along, palm, curl, s):
    """A small hand; along: way of the fingers, palm: way the palm looks, curl: 0 open to 1 closed."""
    x = Vector(along).normalized(); n = Vector(palm); n = (n - x * n.dot(x)).normalized(); w = x.cross(n) * s; o = Vector(wrist); m = Matrix((x, w, n)).transposed()
    b.ball(o + x * .024, (.034, .027, .0165), "skin", m)
    for i in range(4):
        q = o + x * .046 + w * (.0195 - .013 * i); d = x; pts = [q - x * .012, q]; step_ = (.0165, .013, .010)
        for k in range(3): g = curl * (1.45, 1.55, 1.0)[k] + .10; d = (d * cos(g) + n * sin(g)).normalized(); q = q + d * step_[k] * (.86 if i in (0, 3) else 1); pts.append(q)
        b.tube(way(pts, 9), lambda u: .0082 * (1 - .25 * u) * (1 if u < .95 else .7), "skin", 8)
    t = [o + x * .010 + w * .020, o + x * .026 + w * (.036 - .006 * curl) + n * .006, o + x * (.044 - .008 * curl) + w * (.040 - .018 * curl) + n * (.010 + .022 * curl)]; b.tube(way(t, 7), lambda u: .0092 * (1 - .22 * u), "skin", 8)

def body(who, pose):
    """The same for both but for the grey of the cloth."""
    b = Part(); cloth, dark_ = ("black", "black2") if who == "Eva" else ("pale", "pale2"); trim = "dark"; tights = "tights_eva" if who == "Eva" else "tights_mor"; ring = np.linspace(0, TAU, 90, False)
    b.tube([(0, .030, .66), (0, .026, .70), (0, .020, .745)], .040, "skin", 14)
    b.loft([[dress(a, z) for a in ring] for z in np.linspace(.722, .225, 40)], cloth)
    # hem: a pleated ruffle with its cord, a solid petticoat under it
    b.sheet([[dress(a, .262 - .066 * v, .006 + .024 * v + .011 * v * cos(30 * a)) for a in np.linspace(0, TAU, 240, False)] for v in np.linspace(0, 1, 5)], .008, dark_, True)
    b.tube([dress(a, .259, .009) for a in np.linspace(0, TAU, 100, False)], .0065, cloth, 6, closed=True)
    b.loft([[Vector((dress(a, .24).x * .93, .012 + (dress(a, .24).y - .012) * .93, z)) + normal(dress(a, .24)) * (.006 * cos(36 * a) + .010 * v) for a in np.linspace(0, TAU, 240, False)] for v, z in ((0, .24), (.5, .205), (1, .176))], "pale2" if who == "Mor" else "black")
    b.tube([dress(a, WAIST, .004) for a in ring], .012, dark_, 8, .45, True, normal)
    for s in (1, -1):                                  # collar in two round halves
        b.sheet([[dress(s * (.06 + 3.02 * u), .718 - .056 * v * (.30 + .70 * min(1, 1 - (1 - min(1, u / .16)) ** 2) ** .5), .007 + .010 * v) for u in np.linspace(0, 1, 40) ** 1.5] for v in np.linspace(0, 1, 5)], .006, "white" if who == "Mor" else "black2")
    bow(b, dress(0, .650, .014), (0, -1, .25), .048, trim, .062)
    for z in (.592, .562): b.ball(dress(0, z, .003), (.0075, .005, .0075), trim, None, 10, 6)
    for s in (1, -1): p = dress(s * 1.32, .335, .016); bow(b, p, normal(p) + Vector((0, 0, .18)), .050, trim, .070)
    # legs and shoes
    for s in (1, -1):
        leg = [(.34, .058, .012, .050), (.25, .058, .012, .047), (.20, .058, .010, .044), (.13, .058, .016, .042), (.075, .058, .018, .036), (.030, .058, .014, .034)]
        b.loft([[Vector((s * x + r * cos(a), y + r * 1.04 * sin(a), z)) for a in np.linspace(0, TAU, 18, False)] for z, x, y, r in leg], tights)
        def shoe(a, v): c, q = cos(a), sin(a); long_ = .078 if q < 0 else .050; return Vector((s * .060 + c * .041 * v, .012 + math.copysign(abs(q) ** .85, q) * long_ * v, 0))
        A = np.linspace(0, TAU, 28, False); toe = lambda a: max(0, -sin(a))
        b.loft([[shoe(a, w) + Vector((0, 0, z)) for a in A] for z, w in ((0, .97), (.010, 1.02), (.012, 1.02))], "edge" if who == "Eva" else "pale2")
        b.loft([[shoe(a, w) + Vector((0, -.004 * k, z - .018 * k * toe(a) * (z > .02))) for a in A] for z, w, k in ((.010, .97, 0), (.024, 1.0, 0), (.036, .95, .3), (.046, .84, .7), (.051, .70, .9))], "black2" if who == "Eva" else "white")
        b.tube(way([(s * .060 + .043 * k, .012 - .010 * (1 - k * k), .030 + .036 * (1 - k * k) ** .6) for k in np.linspace(-1, 1, 11)], 13), .0075, "edge" if who == "Eva" else "pale2", 8, .6, out_=lambda p, s=s: p - Vector((s * .060, .012, .02)))
    # arms, puffed sleeves over the shoulders, a ruffle at their end
    for s, k in ((1, "L"), (-1, "R")):
        elbow, wrist, along, palm, curl = pose[k]; line = arm_line(s, elbow, wrist); b.tube(line[4:], lambda u: .031 - .008 * u, "skin", 14)
        hand(b, wrist, along, palm, curl, s); d = (line[6] - line[2]).normalized(); c = line[4]; side = d.cross(Vector((0, 1, 0))).normalized(); up = side.cross(d)
        g_ = np.linspace(0, TAU, 60, False); q = lambda a: side * cos(a) + up * sin(a)
        b.loft([[c + d * x + q(a) * r * (1 + .045 * cos(12 * a) * (r > .04)) for a in g_] for x, r in ((-.052, .030), (-.040, .050), (-.018, .062), (.008, .064), (.028, .055), (.038, .040))], cloth)
        b.sheet([[c + d * (.036 + .026 * v) + q(a) * (.037 + .017 * v + .006 * v * cos(14 * a)) for a in g_] for v in np.linspace(0, 1, 4)], .006, dark_, True)
        b.tube([c + d * .037 + q(a) * .040 for a in g_[::2]], .0055, trim if who == "Mor" else "edge", 6, closed=True)
    # the ruffled band over the head, from ear to ear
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
    else: Z, X, Y = (.28, .40, .52, .66, .80, .935), (.285, .300, .276, .232, .206, .202), (.235, .240, .232, .218, .210, .205)
    fx, fy = smooth(Z, X), smooth(Z, Y)
    def f(az, z, off=0): a = math.radians(az); return Vector((sin(a) * (fx(z) + off), MID.y - cos(a) * (fy(z) + off), z))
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
            lock(h, [skull(s * 66, 56, -.012), skull(s * 74, 36, .002), skull(s * 80, 6, .010), (s * .196, .004, .80), (s * .218, .016, .68), (s * .272, .026, .57), (s * .276, .034, .47), (s * .318, .030, .375)], .044, main, .36, 22)
            bow(h, (s * .216, .010, .945), (s * .80, -.58, .10), .068, "dark", .115)
    return h

# ---------------------------------------------------------------- the three weapons, each a part of its own with its grip at the origin
def bow_weapon():
    """Clear water light: a slim curve, x is the way the arrow flies, z is up."""
    w = Part(); half = [(0, 0), (.004, .07), (-.004, .15), (-.045, .245), (-.100, .325), (-.118, .375), (-.104, .410), (-.112, .432)]; pts = [Vector((x, 0, -z)) for x, z in reversed(half)] + [Vector((x, 0, z)) for x, z in half[1:]]
    w.tube(way(pts, 44), lambda u: .0085 + .0085 * sin(PI * u) ** 1.4 + .004 * (abs(u - .5) < .07), "water", 10); w.tube([(-.113, 0, -.385), (-.113, 0, .385)], .0034, "light", 6)
    for s in (1, -1): w.ball((-.108, 0, s * .428), (.014, .013, .017), "light"); w.tube([Vector((-.104 + .017 * cos(a), .017 * sin(a), s * .345)) for a in np.linspace(0, TAU, 14, False)], .0055, "light", 6, closed=True)
    return w
def arrow():
    """An arrow of light; flies along x, the middle of the shaft is the origin."""
    a = Part(); a.tube([(-.20, 0, 0), (.20, 0, 0)], .0070, "light", 8)
    a.loft([[Vector((x, r * cos(g), r * sin(g) * .45)) for g in np.linspace(0, TAU, 8, False)] for x, r in ((.185, .008), (.180, .040), (.215, .030), (.285, .002))], "light")
    for g in (0, TAU / 3, 2 * TAU / 3): d = Vector((0, cos(g), sin(g))); a.sheet([[Vector((x, 0, 0)) + d * r for r in np.linspace(.004, .036 * k, 3)] for x, k in ((-.115, .15), (-.150, 1), (-.205, 1.1), (-.222, .9))], .004, "water")
    return a
def sword():
    """Short, for her size; the blade points along x."""
    s = Part(); s.tube([(-.055, 0, 0), (.050, 0, 0)], .0115, "smoke", 10); s.ball((-.066, 0, 0), (.017, .017, .017), "edge"); s.loft([[Vector((.056 + x, y * k, z * k * .5)) for y, z in ((.070, 0), (.02, .030), (-.02, .030), (-.070, 0), (-.02, -.030), (.02, -.030))] for x, k in ((-.012, .85), (0, 1), (.012, .85))], "edge")
    s.loft([[Vector((x, y * r, z * .009 * (1 if x < .33 else .5))) for y, z in ((1, 0), (.28, 1), (-.28, 1), (-1, 0), (-.28, -1), (.28, -1))] for x, r in ((.062, .030), (.12, .034), (.27, .032), (.32, .026), (.385, .002))], "smoke")
    s.loft([[Vector((x, y * r, z * .0125)) for y, z in ((1, 0), (0, 1), (-1, 0), (0, -1))] for x, r in ((.075, .006), (.20, .007), (.33, .002))], "ember"); return s
def shield():
    """A round disc, domed; x is the way it looks, the grip lies behind it."""
    d = Part(); g = np.linspace(0, TAU, 48, False); R = .215
    d.loft([[Vector((x, r * cos(a), r * sin(a))) for a in g] for x, r in ((.026, R * .985), (.040, R), (.056, R * .93), (.078, R * .70), (.092, R * .40), (.096, R * .08))], "smoke"); d.loft([[Vector((x, r * cos(a), r * sin(a))) for a in g] for x, r in ((.030, R * .96), (.036, R * .80), (.050, R * .1))], "edge")
    d.tube([Vector((.040, R * cos(a), R * sin(a))) for a in g], .013, "edge", 8, closed=True)
    for a0, k, long_ in ((.4, .80, 1.3), (2.3, .74, 1.0), (3.9, .82, 1.4), (5.4, .60, .8), (1.5, .48, .9)): d.tube([Vector((.060 + .034 * (1 - (k + .02 * sin(9 * t)) ** 2) * 1.25, R * k * cos(a0 + long_ * t), R * k * sin(a0 + long_ * t))) for t in np.linspace(0, 1, 12)], lambda u: .0062 * sin(PI * min(1, u + .02)) + .0006, "ember", 6)
    d.tube([(.034, -.05, 0), (0, -.035, 0), (0, .035, 0), (.034, .05, 0)], .009, "edge", 8); return d
def held(part, grip, x, z):
    x = Vector(x).normalized(); z = Vector(z); z = (z - x * z.dot(x)).normalized(); m = Matrix((x, z.cross(x), z)).transposed(); part.V = [Vector(grip) + m @ v for v in part.V]; return part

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
    me = source.data.copy(); o = bpy.data.objects.new(name, me); mw = source.matrix_world.copy()
    if me.shape_keys: o.shape_key_clear()
    for v in me.vertices: v.co = face_place(mw @ v.co) * SIZE
    drop = [i for i, m in enumerate(me.materials) if "Highlight" in m.name]; skin = [i for i, m in enumerate(me.materials) if "_Face_00_SKIN" in m.name]; sc.collection.objects.link(o)
    for i, m in enumerate(me.materials): me.materials[i] = paint(name + m.name, .9, os.path.join(faces_from, next(v for k, v in pics.items() if m.name.startswith(k))), dim=(.34 if name.startswith("Eva") else .62) if "Iris" in m.name else 1)
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in drop], context="FACES"); bm.to_mesh(me); bm.free(); me.update()
    e = lined(me, name, .0016, [INKS["skin"]] * len(me.materials)); bm = bmesh.new(); bm.from_mesh(e.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index not in skin], context="FACES"); bm.to_mesh(e.data); bm.free(); return [o, e]

SHEET = {k: (Vector((s * .235, .006, .600)), Vector((s * .335, .000, .570)), (s, 0, -.28), (0, -.25, -1), .04) for s, k in ((1, "L"), (-1, "R"))}
GUARD = {"Eva": {"L": (Vector((.205, -.040, .555)), Vector((.225, -.150, .510)), (.05, -1, -.05), (-1, 0, 0), 1), "R": (Vector((-.200, .000, .555)), Vector((-.262, -.070, .490)), (-.45, -.75, -.45), (.55, -.10, -.80), 1)},
         "Mor": {"L": (Vector((.215, -.050, .600)), Vector((.305, -.150, .600)), (.70, -.70, .05), (-.70, -.70, 0), 1), "R": (Vector((-.190, -.010, .545)), Vector((-.205, -.105, .555)), (.20, -.95, .10), (.95, .25, 0), 1)}}
def grip(q, s): e, w, along, palm, _ = q; return Vector(w) + Vector(along).normalized() * .046 + Vector(palm).normalized() * .022
got = {}
for who in ("Eva", "Mor"):
    hair_ = hair(who); got[who, "sheet"] = made(body(who, SHEET), f"{who} body sheet") + made(hair_, f"{who} hair sheet") + face(f"{who} face sheet")
    g = GUARD[who]; got[who, "guard"] = made(body(who, g), f"{who} body") + made(hair_, f"{who} hair") + face(f"{who} face")
    if who == "Eva": got[who, "arms"] = made(held(sword(), grip(g["R"], -1), (-.22, -.62, .75), (1, 0, 0)), "Eva sword") + made(held(shield(), grip(g["L"], 1), (.34, -1, .10), (0, 0, 1)), "Eva shield")
    else: got[who, "arms"] = made(held(bow_weapon(), grip(g["L"], 1), (1, -.40, 0), (.10, 0, 1)), "Mor bow") + made(held(arrow(), grip(g["R"], -1), (-.10, -.25, 1), (1, 0, 0)), "Mor arrow")
for o in list(bpy.data.objects):
    if o not in [q for l in got.values() for q in l]: bpy.data.objects.remove(o)
if beside:
    with bpy.data.libraries.load(os.path.abspath(beside)) as (src, dst): dst.objects = [n for n in src.objects if n.startswith("Lin")]
    got["Lin"] = [o for o in dst.objects if o]; [sc.collection.objects.link(o) for o in got["Lin"]]
print("TWIN height", max(v.co.z for v in got["Eva", "sheet"][0].data.vertices))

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
    for name, d in (("front", (0, -1, 0)), ("back", (0, 1, 0)), ("left", (1, 0, 0)), ("right", (-1, 0, 0)), ("quarter", (-.6, -.75, .12))): shot(f"{who}-{name}", [((who, "sheet"), 0, 0)], d, (0, .03, .52), 1.12, (760, 900))
    shot(f"{who}-face", [((who, "guard"), 0, 0)], (0, -1, 0), (0, 0, .78), .52, (700, 700)); shot(f"{who}-guard", [((who, "guard"), 0, 0), ((who, "arms"), 0, 0)], (.35, -1, .10), (0, 0, .54), 1.16, (900, 900))
for n, d in (("front", (0, -1, .06)), ("game", down)):
    row = [(k, x, 0) for who, x in (("Eva", -.05), ("Mor", .78)) for k in ((who, "guard"), (who, "arms"))] + ([("Lin", -.85, 0)] if beside else []); shot("beside-" + n, row, d, (0, 0, .70), 1.75, (1500, 900), n != "game")
pair = [(("Eva", w), -.16, -.35) for w in ("guard", "arms")] + [(("Mor", w), .34, .30) for w in ("guard", "arms")]
shot("pair", pair, (-.25, -1, .22), (.06, 0, .55), 1.5, (1100, 900)); shot("real", pair + ([("Lin", -.95, 0)] if beside else []), down, (-.2, 0, .6), 4.7 * 500 / 1080, (900, 500), False)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, "twins-grey.blend"))
