"""The shapes of the Unquiet, the enemies (Design/unquiet/UNQUIET.md): fighter, shield, caster, giant. Plain Python, no Blender: make_unquiet.py turns them into models.
They stand on the skeleton of our heroes, so all motion works. Everything here is drawn in the build of the fight (large head, short limbs; Assets/Game/Joints.cs) and then
calculated back to the grown skeleton of the file, so the game shows exactly these sizes. Metres, z up, the front looks to -y, their left is +x, the ground is at 0."""
import math
from collections import defaultdict

STONE, EDGE, DARK, CLOTH, DEEP, EMPTY, LIGHT = range(7)
COLOURS = ["5a5e76", "777c96", "3b3e52", "453d58", "2f293e", "0b0b12", "d6fff7"]
KINDS = ("fighter", "shield", "caster", "giant")
SIZE = {"C_Hips": .94, "C_Spine": .80, "C_Chest": .86, "C_UpperChest": .90, "C_Neck": .79, "C_Head": 1.28}          # the numbers of Joints.cs
for _k in "LR": SIZE |= {f"{_k}_Shoulder": .88, f"{_k}_UpperArm": .83, f"{_k}_LowerArm": .83, f"{_k}_Hand": 1.02, f"{_k}_UpperLeg": .76, f"{_k}_LowerLeg": .76, f"{_k}_Foot": .93}
PARENT = {"C_Spine": "C_Hips", "C_Chest": "C_Spine", "C_UpperChest": "C_Chest", "C_Neck": "C_UpperChest", "C_Head": "C_Neck"}
for _k in "LR": PARENT |= {f"{_k}_Shoulder": "C_UpperChest", f"{_k}_UpperArm": f"{_k}_Shoulder", f"{_k}_LowerArm": f"{_k}_UpperArm", f"{_k}_Hand": f"{_k}_LowerArm",
                           f"{_k}_UpperLeg": "C_Hips", f"{_k}_LowerLeg": f"{_k}_UpperLeg", f"{_k}_Foot": f"{_k}_LowerLeg"}

def add(a, b): return tuple(p + q for p, q in zip(a, b))
def sub(a, b): return tuple(p - q for p, q in zip(a, b))
def mul(a, s): return tuple(p * s for p in a)
def dot(a, b): return sum(p * q for p, q in zip(a, b))
def cross(a, b): return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])
def unit(a): return mul(a, 1 / (math.sqrt(dot(a, a)) or 1))
def lerp(a, b, t): return tuple(p + (q - p) * t for p, q in zip(a, b))
def ramp(x, *points):
    """Straight lines through (x, y) points."""
    if x <= points[0][0]: return points[0][1]
    for (a, p), (b, q) in zip(points, points[1:]):
        if x <= b: return p + (q - p) * (x - a) / (b - a)
    return points[-1][1]
def curve(points, n):
    """n places on a soft line through the points."""
    P = [sub(mul(points[0], 2), points[1])] + list(points) + [sub(mul(points[-1], 2), points[-2])]; out = []
    for i in range(n):
        s = i / (n - 1) * (len(points) - 1); k = min(int(s), len(points) - 2); t = s - k; a, b, c, d = P[k:k + 4]
        out.append(tuple(.5 * (2 * q + (r - p) * t + (2 * p - 5 * q + 4 * r - s_) * t * t + (3 * q - p - 3 * r + s_) * t ** 3) for p, q, r, s_ in zip(a, b, c, d)))
    return out

class Shape:
    def __init__(self, joints):
        """joints: bone name without J_Bip_ -> place in the grown skeleton."""
        self.V, self.W, self.F, self.C = [], [], [], []
        self.rest = joints; self.fight = {"C_Hips": joints["C_Hips"]}
        for b, p in PARENT.items(): self.fight[b] = add(self.fight[p], mul(sub(joints[b], joints[p]), SIZE[p]))
        low = self.fight["L_Foot"][2] - SIZE["L_Foot"] * joints["L_Foot"][2]                 # how far the short legs lift the feet
        self.fight = {b: (p[0], p[1], p[2] - low) for b, p in self.fight.items()}
    def at(self, b): return self.fight[b]
    def corner(self, p, w):
        w = dict(sorted(w.items(), key=lambda q: -q[1])[:4]); total = sum(w.values()); self.V.append(tuple(p)); self.W.append({b: v / total for b, v in w.items() if v / total > .004}); return len(self.V) - 1
    def face(self, f, colour):
        f = [i for k, i in enumerate(f) if i != f[k - 1]]
        if len(f) > 2: self.F.append(f); self.C.append(colour)
    def loft(self, rings, colour, weight, caps=(True, True), closed=True):
        """Skin over rows of points. colour: one, or one for each band. weight: the bones of a place."""
        rows = [[self.corner(p, weight(p)) for p in r] for r in rings]; n = len(rows[0]); pick = (lambda i: colour[i]) if isinstance(colour, (list, tuple)) else (lambda i: colour)
        for i, (a, b) in enumerate(zip(rows, rows[1:])):
            for q in range(n if closed else n - 1): self.face([a[q], a[(q + 1) % n], b[(q + 1) % n], b[q]], pick(i))
        if caps[0]: self.face(rows[0][::-1], pick(0))
        if caps[1]: self.face(rows[-1], pick(len(rows) - 2))
        return rows
    def back(self, p, w):
        """From the build of the fight to the grown skeleton of the file."""
        s = sum(v * SIZE[b] for b, v in w.items()); o = (0, 0, 0)
        for b, v in w.items(): o = add(o, mul(sub(self.fight[b], mul(self.rest[b], SIZE[b])), v))
        return mul(sub(p, o), 1 / s)
    def grown(self): return [self.back(p, w) for p, w in zip(self.V, self.W)]
    @property
    def triangles(self): return sum(len(f) - 2 for f in self.F)

    # ------------------------------------------------------------ which bones carry a place
    def only(self, bone): return lambda p: {bone: 1}
    def trunk(self, p):
        order = ("C_Hips", "C_Spine", "C_Chest", "C_UpperChest"); z = [self.at(b)[2] for b in order]; mid = [(a + b) / 2 for a, b in zip(z, z[1:] + [z[-1] + .12])]
        if p[2] <= mid[0]: return {order[0]: 1}
        for k in range(3):
            if p[2] <= mid[k + 1]: t = (p[2] - mid[k]) / (mid[k + 1] - mid[k]); return {order[k]: 1 - t, order[k + 1]: t}
        return {order[3]: 1}
    def limb(self, a, b, c, soft):
        """Three bones in a row; around each joint both share."""
        def w(p):
            A, B, C = self.at(a), self.at(b), self.at(c); d1, d2 = unit(sub(B, A)), unit(sub(C, B)); s = dot(sub(p, B), d1 if dot(sub(p, B), d1) < 0 else d2); e = dot(sub(p, C), d2)
            t = min(1, max(0, (s + soft) / (2 * soft))); u = min(1, max(0, (e + soft * .6) / (1.2 * soft))); return {a: 1 - t + 1e-9, b: t * (1 - u) + 1e-9, c: t * u + 1e-9}
        return w
    def arm(self, k): return self.limb(f"{k}_UpperArm", f"{k}_LowerArm", f"{k}_Hand", .035)
    def leg(self, k): return self.limb(f"{k}_UpperLeg", f"{k}_LowerLeg", f"{k}_Foot", .045)
    def cloth(self, strength, shin=0):
        """Cloth from the hips: the lower, the more the legs take it along, each on its side."""
        def w(p):
            top, knee = self.at("L_UpperLeg")[2], self.at("L_LowerLeg")[2]; k = strength * min(1, max(0, (top - p[2]) / (top - knee))); low = shin * min(1, max(0, (knee - p[2]) / knee))
            left = .5 + .5 * math.tanh(p[0] / .07); out = {"C_Hips": 1 - k}
            for s, side in (("L", left), ("R", 1 - left)): out[f"{s}_UpperLeg"] = k * side * (1 - low); out[f"{s}_LowerLeg"] = k * side * low
            return out
        return w

    # ------------------------------------------------------------ building blocks
    @staticmethod
    def ring(mid, wide, deep, n=14, square=1.0, u=(1, 0, 0), v=(0, 1, 0)):
        """Points around a middle; square below 1 makes it boxier. It starts at the back."""
        out = []
        for q in range(n):
            a = math.tau * (q + .5) / n; s, c = math.sin(a), math.cos(a); out.append(add(mid, add(mul(u, math.copysign(abs(s) ** square, s) * wide), mul(v, math.copysign(abs(c) ** square, c) * deep))))
        return out
    def body(self, rows, colour, weight=None, n=14, square=.85, caps=(True, True)):
        """Upright body: rows of (height, half width, half depth, y of the middle)."""
        return self.loft([self.ring((0, y, z), w, d, n, square) for z, w, d, y in rows], colour, weight or self.trunk, caps)
    def pipe(self, rows, colour, weight, n=10, square=1.0, up=(0, 0, 1)):
        """Limb along a line: rows of (place, half size sideways, half size along up)."""
        out = []
        for i, (p, a, b) in enumerate(rows):
            d = unit(sub(rows[min(i + 1, len(rows) - 1)][0], rows[max(i - 1, 0)][0])); u = unit(cross(up, d)); out.append(self.ring(p, a, b, n, square, u, unit(cross(d, u))))
        return self.loft(out, colour, weight)
    def block(self, corners, colour, weight, bevel=.02, edge=EDGE):
        """Stone slab: eight corners (four below going round, four above) with cut edges, the upper edge in the light colour."""
        low, high = corners[:4], corners[4:]; mid = mul(tuple(map(sum, zip(*corners))), 1 / 8)
        def inner(ps, t): m = mul(tuple(map(sum, zip(*ps))), 1 / 4); return [add(m, mul(sub(p, m), 1 - t)) for p in ps]
        def eight(ps):
            out = []
            for k in range(4):
                for o in (ps[k - 1], ps[(k + 1) % 4]): d = sub(o, ps[k]); out.append(add(ps[k], mul(d, min(.3, bevel / (math.sqrt(dot(d, d)) or 1)))))
            return out
        lo, hi = eight(low), eight(high); t = lambda a, b, s: [lerp(p, q, s) for p, q in zip(a, b)]; tall = math.dist(mul(tuple(map(sum, zip(*high))), .25), mul(tuple(map(sum, zip(*low))), .25))
        s = min(.3, bevel / tall); size = min(math.dist(low[0], low[1]), math.dist(low[1], low[2])); i = min(.35, bevel / size * 1.4)
        return self.loft([inner8(lo, i), t(lo, hi, s), t(lo, hi, 1 - s), inner8(hi, i)], [colour, colour, edge], weight)
    def ball(self, c, r, colour, weight, n=8, m=5):
        return self.loft([self.ring(add(c, (0, 0, -r * math.cos(math.pi * (i + .35) / (m - .3 + 0)))), r * math.sin(math.pi * (i + .35) / (m - .3)), r * math.sin(math.pi * (i + .35) / (m - .3)), n) for i in range(m)], colour, weight)
    def cap(self, axis, radii, opening, high, light=True, colours=(STONE, DARK), rows=9, weight=None, glow=.030, flat=1.0):
        """The candle snuffer. axis: places of the middle line from the rim to the tip; radii: half width there; opening: half angle of the opening in front; high: how far up it goes (0 to 1).
        Inside it is empty and black, with one small light. flat: depth against width."""
        weight = weight or self.only("C_Head"); fine = 40; line = curve(axis, fine); wide = [ramp(i / (fine - 1), *((k / (len(radii) - 1), r) for k, r in enumerate(radii))) for i in range(fine)]
        front, rear = 9, 9; angles = [-opening + 2 * opening * k / (front - 1) for k in range(front)] + [opening + (math.tau - 2 * opening) * k / (rear + 1) for k in range(1, rear + 1)]
        def spot(a, t, shrink=1.0):
            x = t * (fine - 1); k = min(int(x), fine - 2); f = x - k; p = lerp(line[k], line[k + 1], f); r = (wide[k] + (wide[k + 1] - wide[k]) * f) * shrink
            d = unit(sub(line[min(k + 2, fine - 1)], line[max(k - 1, 0)])); fore = unit(cross(d, (1, 0, 0)))            # ahead, square to the middle line
            if fore[1] > 0 and k < fine * .3: fore = mul(fore, -1)
            return add(p, add((math.sin(a) * r, 0, 0), mul(fore, math.cos(a) * r * flat)))
        def start(a):
            a = (a + math.pi) % math.tau - math.pi; return high * math.sqrt(max(0, 1 - (a / opening) ** 2)) if abs(a) < opening else 0
        n = len(angles); grid = [[spot(a, start(a) + (1 - start(a)) * (i / (rows - 1)) ** .9) for a in angles] for i in range(rows)]
        rows_ = [[self.corner(p, weight(p)) for p in r] for r in grid]
        for i in range(rows - 1):
            for q in range(n):
                behind = math.cos((angles[q] + (angles[(q + 1) % n] if q + 1 < n else math.tau - opening)) / 2) < -.35
                self.face([rows_[i][q], rows_[i][(q + 1) % n], rows_[i + 1][(q + 1) % n], rows_[i + 1][q]], colours[1] if behind else colours[0])
        self.face(rows_[-1], colours[0])
        # the rim, then black to a point deep inside
        lip = [self.corner(p, weight(p)) for p in [spot(a, start(a) + .012, .90) for a in angles]]; deep = [self.corner(p, weight(p)) for p in [spot(a, start(a) * .8 + .10, .62) for a in angles]]; end = add(line[int(fine * .22)], (0, .02, 0)); e = self.corner(end, weight(end))
        for q in range(n):
            r = (q + 1) % n; self.face([rows_[0][r], rows_[0][q], lip[q], lip[r]], EDGE); self.face([lip[r], lip[q], deep[q], deep[r]], EMPTY); self.face([deep[r], deep[q], e], EMPTY)
        if light: self.ball(spot(0, high * .52, .60), glow, LIGHT, weight)
    def foot(self, k, wide, long, high, colour):
        a = self.at(f"{k}_Foot"); x = a[0]; rows = [(a[1] + .055, wide * .7, high * .8), (a[1] + .03, wide * .95, high), (a[1] - long * .45, wide, high * .85), (a[1] - long * .85, wide * .75, high * .45), (a[1] - long, wide * .3, high * .2)]
        self.loft([self.ring((x, y, h * .5), w, h * .5, 8, .75, (1, 0, 0), (0, 0, 1)) for y, w, h in rows], colour, self.only(f"{k}_Foot"))
    def strip(self, places, wide, colour, weight, thick=.006, side=(1, 0, 0)):
        """A flat piece of cloth or a crack: a line of places with a width for each."""
        rows = []
        for i, (p, w) in enumerate(zip(places, wide)):
            d = unit(sub(places[min(i + 1, len(places) - 1)], places[max(i - 1, 0)])); u = unit(sub(side, mul(d, dot(side, d)))); n = cross(d, u); rows.append([add(p, add(mul(u, x * w), mul(n, y * thick))) for x, y in ((-1, 0), (-.3, 1), (.3, 1), (1, 0), (.3, -1), (-.3, -1))])
        return self.loft(rows, colour, weight)

def inner8(ps, t):
    m = mul(tuple(map(sum, zip(*ps))), 1 / len(ps)); return [add(m, mul(sub(p, m), 1 - t)) for p in ps]
def box(x0, x1, y0, y1, z0, z1, top=1.0, lean=(0, 0)):
    """Eight corners; top: size of the upper face against the lower one; lean: how far it is moved."""
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2; low = [(x0, y0, z0), (x1, y0, z0), (x1, y1, z0), (x0, y1, z0)]
    return low + [(cx + (x - cx) * top + lean[0], cy + (y - cy) * top + lean[1], z1) for x, y, _ in low]

# ---------------------------------------------------------------- the fighter: slim, swept back, blades
def fighter(j):
    s = Shape(j)
    s.body([(.575, .090, .075, .0), (.63, .115, .088, .0), (.72, .098, .078, .005), (.80, .078, .064, .008), (.90, .096, .074, .004), (.985, .122, .084, .0), (1.03, .118, .080, .0)], [CLOTH] * 6)
    s.body([(.925, .108, .084, .0), (.985, .150, .104, .0), (1.045, .158, .106, .004), (1.095, .120, .086, .010), (1.130, .058, .052, .016), (1.20, .050, .046, .016)], [STONE, STONE, EDGE, STONE, DARK], n=12)
    s.cap([(0, .0, 1.07), (0, .0, 1.24), (0, .055, 1.40), (0, .20, 1.54), (0, .40, 1.625), (0, .60, 1.635)], [.150, .172, .150, .104, .052, .003], 1.02, .40)
    for k, m in (("L", 1), ("R", -1)):
        h, n, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(h, 0, .02), .062, .066), (x(h, 0, -.08), .064, .068), (lerp(h, n, .7), .050, .054), (n, .045, .050), (lerp(n, f, .30), .046, .052), (lerp(n, f, .75), .032, .036), (x(f, 0, -.03), .032, .036)], [DARK, DARK, DARK, STONE, STONE, STONE], s.leg(k), n=10, up=(0, 1, 0))
        s.block([(n[0] - .034, n[1] - .058, n[2] - .055), (n[0] + .034, n[1] - .058, n[2] - .055), (n[0] + .040, n[1] - .010, n[2] - .055), (n[0] - .040, n[1] - .010, n[2] - .055), (n[0] - .022, n[1] - .072, n[2] + .070), (n[0] + .022, n[1] - .072, n[2] + .070), (n[0] + .030, n[1] - .020, n[2] + .070), (n[0] - .030, n[1] - .020, n[2] + .070)], STONE, s.only(f"{k}_LowerLeg"), .012)
        s.foot(k, .046, .19, .075, STONE)
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand"))
        s.pipe([(x(a, -.02), .044, .046), (x(a, .06), .042, .044), (x(e, -.02), .033, .034), (x(e, .03), .036, .036)], CLOTH, s.arm(k), n=8)
        s.pipe([(x(e, -.035), .030, .030), (x(e, .0), .060, .046), (x(e, .09), .072, .040), (x(w, .02), .062, .026), (x(w, .16), .036, .015), (x(w, .33, 0, -.03), .003, .002)], [EDGE, STONE, STONE, EDGE, EDGE], s.arm(k), n=8)
        s.strip(curve([(m * .045, .080, .80), (m * .070, .150, .62), (m * .095, .225, .42), (m * .125, .300, .20)], 7), [.050, .056, .062, .064, .056, .036, .004], CLOTH if m > 0 else DEEP, s.cloth(.35), .008)
    return s

# ---------------------------------------------------------------- the shield bearer: low and wide
def shield(j):
    s = Shape(j)
    s.body([(.50, .175, .130, .0), (.60, .205, .150, .0), (.75, .205, .150, .0), (.90, .215, .155, .0), (1.02, .200, .140, .0), (1.08, .130, .100, .010)], CLOTH, n=14, square=.75)
    teeth = 14; top = s.ring((0, 0, .70), .215, .160, teeth, .8); low = s.ring((0, 0, .40), .275, .215, teeth, .8); s.loft([top, [lerp(a, b, .55) for a, b in zip(top, low)], [(p[0], p[1], p[2] + (.07 if q % 2 else -.03)) for q, p in enumerate(low)]], DEEP, s.cloth(.55), caps=(True, True))
    s.cap([(0, .0, .985), (0, .0, 1.04), (0, .0, 1.11), (0, .006, 1.17), (0, .010, 1.24), (0, .012, 1.33)], [.262, .272, .210, .125, .046, .004], 1.05, .27, glow=.032, flat=.92)
    for k, m in (("L", 1), ("R", -1)):
        h, n, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(h, .015, .0), .095, .100), (x(n, .025, .08), .092, .100), (x(n, .025), .088, .096), (x(f, .020, .10), .096, .104), (x(f, .015, -.02), .100, .110)], [DARK, DARK, STONE, STONE], s.leg(k), n=10, square=.75, up=(0, 1, 0))
        s.foot(k, .100, .20, .105, DARK)
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand"))
        s.block([(m * .13, -.150, .945), (m * .400, -.165, .925), (m * .400, .165, .925), (m * .13, .150, .945), (m * .12, -.135, 1.135), (m * .375, -.150, 1.160), (m * .375, .150, 1.160), (m * .12, .135, 1.135)], STONE if m > 0 else DARK, s.only(f"{k}_Shoulder"), .022)
        s.pipe([(x(a, .0), .070, .070), (x(e, -.05), .064, .064), (x(e, .01), .066, .066)], DARK, s.arm(k), n=8)
        s.pipe([(x(e, -.03), .062, .062), (x(e, .02), .086, .086), (x(w, -.02), .092, .092), (x(w, .05), .092, .086), (x(w, .13), .078, .070), (x(w, .16), .040, .036)], [STONE, STONE, EDGE, DARK, DARK], s.arm(k), n=8, square=.75)
    # the shield: on the left forearm, its face away from the arm. In the block the forearm stands before the body with the outer side ahead.
    e, w = s.at("L_LowerArm"), s.at("L_Hand"); cx, cz = (e[0] + w[0]) / 2 + .03, e[2]; only = s.only("L_LowerArm"); rows = []
    line = [(-.30, .115), (-.27, .175), (-.10, .215), (.10, .205), (.25, .130), (.34, .012)]              # along the shield: from the upper edge to the point
    face = lambda u, v, off: (cx + v, -(.120 + off - .35 * (v * v + .5 * u * u)), cz - u)                      # a little domed
    n = 7; front, rear = [], []
    for u, half in line:
        front.append([face(u, half * (2 * q / (n - 1) - 1), .030) for q in range(n)]); rear.append([face(u, half * (2 * q / (n - 1) - 1), -.012) for q in range(n)])
    loops = [f + r[::-1] for f, r in zip(front, rear)]; s.loft(loops, [EDGE, STONE, STONE, STONE, STONE], only)
    s.strip([face(u, v, .033) for u, v in ((-.29, .01), (-.12, -.03), (-.02, .035), (.14, -.01))], [.004, .010, .009, .001], EMPTY, only, .003)
    return s

# ---------------------------------------------------------------- the caster: a bell with a bent cap
def caster(j):
    s = Shape(j); n = 18
    rows = [(1.09, .080, .066), (1.03, .130, .092), (.92, .128, .096), (.78, .140, .112), (.60, .185, .160), (.40, .245, .220), (.20, .305, .280), (.05, .350, .325)]; rings = []
    for i, (z, w, d) in enumerate(rows):
        fold = .10 * max(0, (.95 - z)) ; rings.append([(p[0] * (1 + fold * math.cos(6 * math.tau * (q + .5) / n)), p[1] * (1 + fold * math.cos(6 * math.tau * (q + .5) / n)), p[2] + (.035 * math.cos(6 * math.tau * (q + .5) / n) if i == len(rows) - 1 else 0)) for q, p in enumerate(s.ring((0, .01, z), w, d, n))])
    robe = s.cloth(.62, .30); s.loft(rings, [CLOTH] * 6 + [DEEP], lambda p: s.trunk(p) if p[2] > .70 else robe(p))
    s.body([(.965, .070, .110, .0), (1.02, .150, .118, .0), (1.085, .150, .110, .004), (1.13, .090, .078, .010), (1.20, .052, .048, .014)], [STONE, EDGE, STONE, DARK], n=12)
    s.cap([(0, .0, 1.10), (0, .005, 1.36), (0, .045, 1.62), (0, .055, 1.82), (0, -.050, 1.965), (0, -.215, 1.985), (0, -.340, 1.880)], [.178, .205, .178, .142, .106, .064, .004], .92, .30, rows=11, glow=.032)
    for k, m in (("L", 1), ("R", -1)):
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(a, -.02), .052, .056), (x(a, .08, -.004), .056, .062), (x(e, -.02, -.016), .060, .080), (x(e, .06, -.045), .064, .118), (x(w, -.03, -.085), .070, .165), (x(w, .0, -.080), .050, .130)], [CLOTH, CLOTH, CLOTH, CLOTH, EMPTY], s.arm(k), n=10)
        s.pipe([(x(w, -.05), .020, .020), (x(w, .02), .026, .018), (x(w, .06), .034, .016), (x(w, .085), .028, .013)], DARK, s.only(f"{k}_Hand"), n=6)
        for y, far in ((-.026, .17), (.0, .20), (.026, .175)): s.pipe([(x(w, .07, 0, y), .011, .011), (x(w, .13, -.004, y * 1.4), .010, .010), (x(w, far, -.022, y * 1.6), .002, .002)], DARK, s.only(f"{k}_Hand"), n=5)
        s.pipe([(x(w, .015, 0, -.02), .012, .011), (x(w, .06, -.012, -.062), .009, .009), (x(w, .10, -.028, -.075), .002, .002)], DARK, s.only(f"{k}_Hand"), n=5)
    return s

# ---------------------------------------------------------------- the giant (the game shows it 1.45 times as large): a hill of stone
def giant(j):
    s = Shape(j)
    s.body([(.50, .170, .140, .0), (.60, .215, .180, .01), (.76, .240, .205, .02), (.92, .280, .230, .03), (1.06, .310, .245, .05), (1.18, .300, .235, .07), (1.29, .225, .180, .10), (1.36, .110, .095, .12)], [STONE] * 5 + [EDGE, EDGE], n=16, square=.78)
    n = 14; top = s.ring((0, .01, .70), .245, .205, n, .8); low = s.ring((0, .01, .42), .290, .245, n, .8); s.loft([top, [lerp(a, b, .55) for a, b in zip(top, low)], [(p[0], p[1], p[2] + (.07 if q % 2 else -.03)) for q, p in enumerate(low)]], DEEP, s.cloth(.5))
    # its small empty cap, low before the hill
    s.cap([(0, -.205, 1.085), (0, -.200, 1.14), (0, -.185, 1.23), (0, -.165, 1.31), (0, -.150, 1.40)], [.135, .140, .100, .046, .004], 1.05, .34, light=False, colours=(DEEP, DEEP), rows=7)
    # the hollow in its chest: a stone ring, black inside, one light
    c = (0, -.198, .905); chest = s.only("C_Chest"); circle = lambda r, y: [add(c, (r * math.sin(math.tau * q / 14), y, r * math.cos(math.tau * q / 14))) for q in range(14)]
    s.loft([circle(.150, .035), circle(.142, -.022), circle(.118, -.034), circle(.104, -.020), circle(.094, .012), circle(.030, .022)], [STONE, EDGE, DARK, EMPTY, EMPTY], chest); s.ball(add(c, (0, -.020, 0)), .046, LIGHT, chest, n=10, m=6)
    # broken slabs on its back, each leaning its own way
    up = s.only("C_UpperChest")
    for x, y, z, w, d, h, lx, ly, top_, col in ((-.10, .17, 1.10, .11, .07, .46, -.05, .10, .12, DARK), (.10, .19, 1.08, .10, .065, .40, .07, .13, .18, STONE), (.24, .16, 1.00, .09, .06, .34, .14, .10, .15, DARK), (-.25, .17, .98, .085, .06, .30, -.13, .10, .2, STONE), (.02, .25, .92, .13, .07, .34, .01, .20, .3, DARK)):
        s.block(box(x - w, x + w, y - d, y + d, z, z + h, top_, (lx, ly)), col, up, .016)
    for k, m in (("L", 1), ("R", -1)):
        h, k_, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(h, .03, .0), .115, .115), (x(k_, .045, .08), .112, .115), (x(k_, .045), .104, .108), (x(f, .040, .10), .116, .120), (x(f, .035, -.02), .122, .128)], [DARK, DARK, STONE, STONE], s.leg(k), n=10, square=.75, up=(0, 1, 0))
        s.foot(k, .115, .22, .115, DARK)
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand"))
        s.block([(m * .19, -.150, .965), (m * .43, -.150, .930), (m * .43, .190, .930), (m * .19, .200, .965), (m * .17, -.100, 1.225), (m * .37, -.105, 1.200), (m * .37, .150, 1.200), (m * .17, .160, 1.225)], STONE if m > 0 else DARK, s.only(f"{k}_Shoulder"), .030)
        s.pipe([(x(a, .02), .092, .092), (x(e, -.06), .086, .086), (x(e, .01), .086, .086)], DARK, s.arm(k), n=8)
        s.pipe([(x(e, -.04), .080, .080), (x(e, .02), .112, .112), (x(w, -.03), .128, .128), (x(w, .04), .122, .122), (x(w, .10), .136, .132), (x(w, .22), .128, .120), (x(w, .29), .070, .066)], [STONE, STONE, EDGE, DARK, STONE, STONE], s.arm(k), n=10, square=.75)
    return s

MAKE = dict(fighter=fighter, shield=shield, caster=caster, giant=giant)
