"""The shapes of the Unquiet, the enemies (Design/unquiet/UNQUIET.md): fighter, shield, caster, giant. Plain Python, no Blender: make_unquiet.py turns them into models.
They stand on the skeleton of our heroes, so all motion works. Everything here is drawn in the build of the fight (large head, short limbs; Assets/Game/Joints.cs) and then
calculated back to the grown skeleton of the file, so the game shows exactly these sizes. Metres, z up, the front looks to -y, their left is +x, the ground is at 0."""
import math
from collections import defaultdict

STONE, EDGE, DARK, CLOTH, DEEP, EMPTY, LIGHT, MOSS, ROOT = range(9)
WARM = 9                                               # from here seven colours, one for each light the Lantern Eater has swallowed: the game makes them bright one after the other
COLOURS = ["5a5e76", "7f86a3", "3b3e52", "453d58", "2f293e", "0b0b12", "d6fff7", "5d6f52", "4b4038"] + ["ffc56e"] * 7
PLAIN = {EMPTY, LIGHT, *range(WARM, WARM + 7)}         # no painted light and shade on these
# A stance of their own for the two broad ones (fields of Pose in Poses.cs, instead of those of Guard and Sink): the boxer's guard would hold the fists inside their caps and hide the light.
STANCE = dict(shield=dict(lead=(.62, -.42, -.02), leadElbow=(-.2, -.6, -1), rear=(.10, -.72, .30), rearElbow=(-.6, -.3, 1), pelvis=6, chest=14, turn=40, twist=34),
              giant=dict(lead=(.34, -.72, -.42), leadElbow=(-.5, -.1, -1), rear=(.30, -.74, .46), rearElbow=(-.5, -.1, 1), pelvis=8, chest=20, turn=30, twist=24))
STANCE["soldier"] = dict(STANCE["shield"], rear=(.34, -.52, .36), rearElbow=(-.5, -.6, 1)); STANCE["spearman"] = dict(lead=(.42, -.62, -.10), leadElbow=(-.3, -.6, -1), rear=(.44, -.40, .36), rearElbow=(-.4, -.8, 1), pelvis=6, chest=12, turn=34, twist=20)
STANCE["captain"] = dict(STANCE["spearman"], rear=(.40, -.46, .40))
STANCE["eldest"] = STANCE["giant"]; STANCE["eater"] = dict(STANCE["giant"], lead=(.20, -.74, -.56), rear=(.14, -.74, .60))      # arms wide, so that the seven lights are seen
KINDS = ("fighter", "shield", "caster", "giant", "eldest", "eater")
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
        self.V, self.W, self.F, self.C, self.rough = [], [], [], [], set(); self.size = SIZE; self.gloves = set()      # rough: faces that stay as they are, the rest gets softer edges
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
        s = sum(v * self.size[b] for b, v in w.items()); o = (0, 0, 0)
        for b, v in w.items(): o = add(o, mul(sub(self.fight[b], mul(self.rest[b], self.size[b])), v))
        return mul(sub(p, o), 1 / s)
    def grown(self): return [self.back(p, w) for p, w in zip(self.V, self.W)]
    def turned(self):
        """The same body with left and right exchanged. All shapes here are made for an enemy that looks to the right of the screen, its left hand leading. In the game
        enemies nearly always look to the left and their right hand leads: turned round, they look there as they do on the pictures (shield in front, the Eldest's stump behind)."""
        side = lambda n: {"L": "R", "R": "L"}.get(n[0], n[0]) + n[1:]
        self.V = [(-x, y, z) for x, y, z in self.V]; self.W = [{side(b): v for b, v in w.items()} for w in self.W]; self.F = [tuple(f)[::-1] for f in self.F]; return self
    def glove_(self, *a, **k):
        """A pipe that is a glove: tall() makes it smaller, and leaves the size of what the hand holds."""
        first = len(self.V); self.pipe(*a, **k); self.gloves |= set(range(first, len(self.V)))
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
    def cap(self, axis, radii, opening, high, light=True, colours=(STONE, DARK), rows=9, weight=None, glow=.052, flat=1.0, tilt=.26, out=.52):
        """The candle snuffer. axis: places of the middle line from the rim to the tip; radii: half width there; opening: half angle of the opening in front; high: how far up it goes (0 to 1).
        Inside it is empty and black, with one small light. flat: depth against width.
        out: how far in front the light sits (0 the middle, 1 the rim); it stays inside, but the side view of the game still has to show it.
        tilt: how far the whole cap is tipped back (radians): the camera of the game looks down at 44 degrees, so the opening and its light have to look up a little."""
        weight = weight or self.only("C_Head"); fine = 40; line = curve(axis, fine); wide = [ramp(i / (fine - 1), *((k / (len(radii) - 1), r) for k, r in enumerate(radii))) for i in range(fine)]
        front, rear = 11, 9; angles = [-opening + 2 * opening * k / (front - 1) for k in range(front)] + [opening + (math.tau - 2 * opening) * k / (rear + 1) for k in range(1, rear + 1)]
        y0, z0, co, si = axis[0][1], axis[0][2] + radii[0] * .5, math.cos(tilt), math.sin(tilt)
        def tip(p): return (p[0], y0 + (p[1] - y0) * co + (p[2] - z0) * si, z0 + (p[2] - z0) * co - (p[1] - y0) * si)
        def spot(a, t, shrink=1.0):
            x = t * (fine - 1); k = min(int(x), fine - 2); f = x - k; p = lerp(line[k], line[k + 1], f); r = (wide[k] + (wide[k + 1] - wide[k]) * f) * shrink
            d = unit(sub(line[min(k + 2, fine - 1)], line[max(k - 1, 0)])); fore = unit(cross((1, 0, 0), d))            # ahead, square to the middle line
            return tip(add(p, add((math.sin(a) * r, 0, 0), mul(fore, math.cos(a) * r * flat))))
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
        lip = [self.corner(p, weight(p)) for p in [spot(a, start(a) + .012, .90) for a in angles]]; deep = [self.corner(p, weight(p)) for p in [spot(a, start(a) * .8 + .10, .62) for a in angles]]; end = tip(add(line[int(fine * .22)], (0, .02, 0))); e = self.corner(end, weight(end))
        for q in range(n):
            r = (q + 1) % n; self.face([rows_[0][r], rows_[0][q], lip[q], lip[r]], EDGE); self.face([lip[r], lip[q], deep[q], deep[r]], EMPTY); self.face([deep[r], deep[q], e], EMPTY)
        if light: self.ball(spot(0, high * .56, out), glow, LIGHT, weight, n=10, m=6)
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
    s.cap([(0, .0, 1.07), (0, .0, 1.24), (0, .055, 1.40), (0, .20, 1.54), (0, .40, 1.625), (0, .56, 1.700)], [.150, .172, .150, .104, .052, .003], 1.22, .44)
    for k, m in (("L", 1), ("R", -1)):
        h, n, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(h, 0, .02), .062, .066), (x(h, 0, -.08), .064, .068), (lerp(h, n, .7), .050, .054), (n, .045, .050), (lerp(n, f, .30), .046, .052), (lerp(n, f, .75), .034, .038), (x(f, 0, -.02), .036, .040), (x(f, 0, -.085), .036, .040)], [DARK, DARK, DARK, STONE, STONE, STONE, STONE], s.leg(k), n=10, up=(0, 1, 0))
        s.block([(n[0] - .034, n[1] - .058, n[2] - .055), (n[0] + .034, n[1] - .058, n[2] - .055), (n[0] + .040, n[1] - .010, n[2] - .055), (n[0] - .040, n[1] - .010, n[2] - .055), (n[0] - .022, n[1] - .072, n[2] + .070), (n[0] + .022, n[1] - .072, n[2] + .070), (n[0] + .030, n[1] - .020, n[2] + .070), (n[0] - .030, n[1] - .020, n[2] + .070)], STONE, s.only(f"{k}_LowerLeg"), .012)
        s.foot(k, .052, .19, .098, STONE)
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand"))
        s.pipe([(x(a, -.02), .044, .046), (x(a, .06), .042, .044), (x(e, -.02), .033, .034), (x(e, .03), .036, .036)], CLOTH, s.arm(k), n=8)
        s.pipe([(x(e, -.035), .030, .030), (x(e, .0), .060, .046), (x(e, .09), .072, .040), (x(w, .02), .062, .026), (x(w, .16), .036, .015), (x(w, .33, 0, -.03), .003, .002)], [EDGE, STONE, STONE, EDGE, EDGE], s.arm(k), n=8)
        s.strip(curve([(m * .045, .080, .80), (m * .070, .150, .62), (m * .095, .225, .42), (m * .125, .300, .20)], 7), [.050, .056, .062, .064, .056, .036, .004], CLOTH if m > 0 else DEEP, s.cloth(.35), .008)
    return s

# ---------------------------------------------------------------- the shield bearer: low and wide
def shield(j):
    s = Shape(j)
    s.body([(.50, .165, .115, .0), (.60, .190, .130, .005), (.75, .180, .122, .010), (.90, .195, .126, .012), (1.02, .185, .118, .014), (1.08, .125, .092, .016)], CLOTH, n=14, square=.75)
    teeth = 14; top = s.ring((0, 0, .70), .205, .145, teeth, .8); low = s.ring((0, 0, .40), .270, .205, teeth, .8); s.loft([top, [lerp(a, b, .55) for a, b in zip(top, low)], [(p[0], p[1], p[2] + (.07 if q % 2 else -.03)) for q, p in enumerate(low)]], DEEP, s.cloth(.55), caps=(True, True))
    s.cap([(0, .035, 1.045), (0, .035, 1.10), (0, .035, 1.17), (0, .038, 1.23), (0, .040, 1.30), (0, .040, 1.39)], [.245, .255, .200, .120, .046, .004], 1.20, .38, glow=.056, flat=.80, tilt=.26, out=.62)
    for k, m in (("L", 1), ("R", -1)):
        h, n, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(h, .015, .0), .095, .100), (x(n, .025, .08), .092, .100), (x(n, .025), .088, .096), (x(f, .020, .10), .096, .104), (x(f, .015, -.02), .100, .110), (x(f, .012, -.080), .094, .100)], [DARK, DARK, STONE, STONE, STONE], s.leg(k), n=10, square=.75, up=(0, 1, 0))
        s.foot(k, .108, .21, .130, DARK)
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand"))
        # two domed shoulder plates with a rim, sloping to the outside (they were square boxes that hid the light in the cap)
        lean = math.radians(20); u, v, up = (math.cos(lean), 0, -m * math.sin(lean)), (0, 1, 0), (m * math.sin(lean), 0, math.cos(lean))
        for mid, big, rim in (((m * .315, .005, .915), .88, .020), ((m * .262, .005, .985), 1.0, .024)):
            row = [(-.045, .118, .146), (-.045, .150, .176), (-.045 + rim, .152, .178), (-.038 + rim, .140, .165), (.030, .134, .156), (.078, .104, .122), (.104, .056, .066), (.110, .012, .014)]
            s.loft([s.ring(add(mid, mul(up, h_ * big)), a_ * big, b_ * big, 14, .72, u, v) for h_, a_, b_ in row], [DARK, EDGE, EDGE, STONE, STONE, STONE, STONE], s.only(f"{k}_Shoulder"))
        s.pipe([(x(a, .0), .070, .070), (x(e, -.05), .064, .064), (x(e, .01), .066, .066)], DARK, s.arm(k), n=8)
        s.pipe([(x(e, -.03), .062, .062), (x(e, .02), .086, .086), (x(w, -.02), .092, .092), (x(w, .05), .092, .086), (x(w, .13), .078, .070), (x(w, .16), .040, .036)], [DARK, DARK, DARK, STONE, STONE], s.arm(k), n=8, square=.75)
    # the shield: on the left forearm. In the pose ShieldBlock the side of the arm that looks back in the T looks at the opponent, so it sits there, tilted a little for the walking guard.
    e, w = s.at("L_LowerArm"), s.at("L_Hand"); cx, cz = (e[0] + w[0]) / 2 + .03, e[2]; only = s.only("L_LowerArm"); rows = []
    line = [(-.30, .115), (-.27, .175), (-.10, .215), (.10, .205), (.25, .130), (.34, .012)]              # along the shield: from the upper edge to the point
    t = math.radians(25); out, long = (0, math.cos(t), math.sin(t)), (0, -math.sin(t), math.cos(t))
    face = lambda u, v, off: add((cx + v, e[1], cz), add(mul(out, .120 + off - .35 * (v * v + .5 * u * u)), mul(long, -u)))      # a little domed
    n = 7; front, rear = [], []
    for u, half in line:
        front.append([face(u, half * (2 * q / (n - 1) - 1), .030) for q in range(n)]); rear.append([face(u, half * (2 * q / (n - 1) - 1), -.012) for q in range(n)])
    loops = [f + r[::-1] for f, r in zip(front, rear)]; s.loft(loops, [EDGE, EDGE, EDGE, EDGE, EDGE], only)
    inset = [[face(u * .80 + .01, half * .74 * (2 * q / (n - 1) - 1), .036) for q in range(n)] + [face(u * .80 + .01, half * .74 * (2 * q / (n - 1) - 1), .010) for q in range(n)][::-1] for u, half in line]; s.loft(inset, STONE, only)
    s.strip([face(u, v, .040) for u, v in ((-.23, .01), (-.12, -.03), (-.02, .035), (.14, -.01))], [.004, .010, .009, .001], EMPTY, only, .003)
    return s

# ---------------------------------------------------------------- the caster: a bell with a bent cap
def caster(j):
    s = Shape(j); n = 24; back = (2, n - 3)              # two deep folds run down the back of the robe
    rows = [(1.09, .080, .066), (1.03, .130, .092), (.92, .128, .096), (.78, .140, .112), (.60, .185, .160), (.40, .245, .220), (.20, .305, .280), (.05, .350, .325)]; rings = []
    for i, (z, w, d) in enumerate(rows):
        fold = .10 * max(0, (.95 - z)); deep = lambda q: 1 + fold * math.cos(6 * math.tau * (q + .5) / n) - (min(.20, .5 * max(0, .98 - z)) if q in back else 0)
        rings.append([(p[0] * deep(q), p[1] * deep(q), p[2] + (.035 * math.cos(6 * math.tau * (q + .5) / n) if i == len(rows) - 1 else 0)) for q, p in enumerate(s.ring((0, .01, z), w, d, n))])
    robe = s.cloth(.62, .30); at = len(s.F); s.loft(rings, [CLOTH] * 6 + [DEEP], lambda p: s.trunk(p) if p[2] > .70 else robe(p))
    for i in range(2, 6):
        for q in (back[0], back[1] - 1): s.C[at + i * n + q] = DEEP              # the shaded side of the fold
    s.body([(.965, .070, .110, .0), (1.02, .150, .118, .0), (1.085, .150, .110, .004), (1.13, .090, .078, .010), (1.20, .052, .048, .014)], [STONE, EDGE, STONE, DARK], n=12)
    s.cap([(0, .0, 1.10), (0, .0, 1.34), (0, .0, 1.58), (0, -.045, 1.78), (0, -.190, 1.915), (0, -.360, 1.900), (0, -.470, 1.770)], [.178, .205, .178, .142, .106, .064, .004], 1.15, .33, rows=11, glow=.056, tilt=.20, out=.58)
    for k, m in (("L", 1), ("R", -1)):
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(a, -.02), .052, .056), (x(a, .08, -.004), .056, .062), (x(e, -.02, -.016), .060, .080), (x(e, .06, -.045), .064, .118), (x(w, -.03, -.085), .070, .165), (x(w, .0, -.080), .050, .130)], [CLOTH, CLOTH, CLOTH, CLOTH, EMPTY], s.arm(k), n=10)
        s.pipe([(x(w, -.05), .020, .020), (x(w, .02), .026, .018), (x(w, .06), .034, .016), (x(w, .085), .028, .013)], DARK, s.only(f"{k}_Hand"), n=6)
        for y, far in ((-.026, .17), (.0, .20), (.026, .175)): s.pipe([(x(w, .07, 0, y), .011, .011), (x(w, .13, -.004, y * 1.4), .010, .010), (x(w, far, -.022, y * 1.6), .002, .002)], DARK, s.only(f"{k}_Hand"), n=5)
        s.pipe([(x(w, .015, 0, -.02), .012, .011), (x(w, .06, -.012, -.062), .009, .009), (x(w, .10, -.028, -.075), .002, .002)], DARK, s.only(f"{k}_Hand"), n=5)
    return s

# ---------------------------------------------------------------- the giant (the game shows it 1.45 times as large): a hill of stone
def rough(seed):
    """Even noise that is the same every time: -1 to 1."""
    x = math.sin(seed * 127.1 + 11.7) * 43758.5453; return 2 * (x - math.floor(x)) - 1
def boulder(s, c, rx, ry, rz, seed, colour, weight, n=9, m=6, wild=.10, lean=0.0):
    """A broken round stone. colour: its body; the upper part takes the light colour."""
    rows = []
    for i in range(m):
        t = math.pi * (i + .45) / (m - .1); z, r = -math.cos(t), math.sin(t) ** .72; row = []
        for q in range(n):
            a = math.tau * (q + .5 * (i % 2)) / n; k = 1 + wild * rough(seed * 31 + i * 7 + q * 3); row.append(add(c, (math.sin(a) * r * rx * k + lean * z * rx, math.cos(a) * r * ry * k, z * rz * (1 + wild * .5 * rough(seed + i * 5 + q)))))
        rows.append(row)
    a = len(s.F); out = s.loft(rows, colour, weight); s.rough |= set(range(a, len(s.F))); return out

def giant(j, who="giant"):
    """who: giant; eldest (chapter 4: older, its right arm broken off, moss and roots); eater (the Lantern Eater, chapter 8: seven warm lights in its chest)."""
    s = Shape(j); chest, up, hips = s.only("C_Chest"), s.only("C_UpperChest"), s.only("C_Hips"); old, eater = who == "eldest", who == "eater"
    # the core: narrow waist, heavy shoulders, no straight line anywhere
    rows = []
    for i, (z, w, d, y) in enumerate(((.50, .140, .120, .0), (.60, .200, .165, .005), (.69, .185, .150, .010), (.77, .205, .170, .015), (.88, .275, .215, .030), (1.00, .325, .245, .045), (1.12, .330, .250, .065), (1.23, .275, .215, .085), (1.32, .180, .150, .105), (1.38, .080, .070, .115))):
        rows.append([(p[0] * (1 + .055 * rough(i * 13 + q * 5)), p[1] * (1 + .055 * rough(i * 17 + q * 3)), p[2] + .012 * rough(i * 7 + q)) for q, p in enumerate(s.ring((.012 * rough(i), y, z), w, d, 16, .85))])
    s.loft(rows, [DARK, DARK, DARK, STONE, STONE, STONE, STONE, EDGE, EDGE], s.trunk)
    # plates of stone over it: belly, sides, hips
    for c, rx, ry, rz, seed, col, w in (((-.165, .0, .715), .125, .165, .105, 3, DARK, s.trunk), ((.170, -.005, .705), .125, .160, .110, 5, DARK, s.trunk), ((.0, .150, .800), .200, .115, .140, 15, DARK, s.trunk)): boulder(s, c, rx, ry, rz, seed, col, w)
    n = 14; top = s.ring((0, .01, .66), .225, .190, n, .85); low = s.ring((0, .01, .41), .290, .245, n, .85); s.loft([top, [lerp(a, b, .55) for a, b in zip(top, low)], [(p[0], p[1], p[2] + (.08 if q % 2 else -.03) + .03 * rough(q)) for q, p in enumerate(low)]], DEEP, s.cloth(.5))
    # its cap: small and closed. With an opening it read as a second mouth (coordinator, 29 December 2026); the light in the chest is the one thing to look at.
    s.loft([s.ring((0, y, z), r, r, 11) for y, z, r in ((-.075, 1.17, .098), (-.085, 1.235, .108), (-.090, 1.30, .088), (-.095, 1.375, .050), (-.112, 1.46, .004))], [STONE, STONE, STONE, EDGE], s.only("C_Head"))
    # the hollow in its chest, tipped up: a stone ring, black inside, one large light; the Eater has seven
    big = 1.22; c = (0, -.212, .905); tip = .42
    def inside(x, y, z): return add(c, (x * big, (y * math.cos(tip) + z * math.sin(tip)) * big, (z * math.cos(tip) - y * math.sin(tip)) * big))
    circle = lambda r, y: [inside(r * (1 + .05 * rough(q)) * math.sin(math.tau * q / 14), y, r * (1 + .05 * rough(q)) * math.cos(math.tau * q / 14)) for q in range(14)]
    s.loft([circle(.150, .050), circle(.145, -.016), circle(.120, -.032), circle(.104, -.018), circle(.094, .012), circle(.030, .022)], [STONE, EDGE, DARK, EMPTY, EMPTY], chest)
    if not eater: s.ball(inside(0, -.018, 0), .082, LIGHT, chest, n=12, m=7)
    else:
        s.ball(inside(0, -.012, 0), .026, WARM, chest)
        for q in range(6): s.ball(inside(.060 * math.sin(math.tau * q / 6), -.010, .060 * math.cos(math.tau * q / 6)), .021, WARM + 1 + q, chest, n=7)
        for q in range(4): a = math.tau * (q + .5) / 4; s.pipe([(inside(.128 * math.sin(a), -.020, .128 * math.cos(a)), .012, .012), (inside(.070 * math.sin(a), -.060, .070 * math.cos(a)), .010, .010), (inside(.028 * math.sin(a), -.056, .028 * math.cos(a)), .003, .003)], DARK, chest, n=5)
    # broken slabs on its back, each leaning its own way
    for i, (x, y, z, w, d, h, lx, ly, top_, col) in enumerate(((-.12, .17, 1.08, .15, .085, .40, -.05, .09, .46, STONE), (.13, .18, 1.06, .14, .080, .31, .07, .10, .52, DARK), (.27, .15, .98, .11, .075, .24, .11, .08, .50, STONE), (-.29, .15, .96, .10, .075, .20, -.10, .07, .55, DARK), (.01, .25, .86, .19, .085, .27, .01, .15, .60, DARK))):
        k = .72 if old and i in (0, 2) else 1; s.block(box(x - w, x + w, y - d, y + d, z, z + h * k, .55 if k < 1 else top_, (lx * k, ly * k)), col, up, .016)
    for k, m in (("L", 1), ("R", -1)):
        h, k_, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz); t = 40 if m > 0 else 60
        s.pipe([(x(h, .03, .0), .105, .110), (x(k_, .045, .08), .092, .098), (x(k_, .045), .086, .092), (x(f, .040, .10), .094, .100), (x(f, .035, -.02), .100, .106)], DARK, s.leg(k), n=9, square=.85, up=(0, 1, 0))
        boulder(s, x(h, .045, -.115, -.020), .115, .125, .115, t + 1, STONE if m > 0 else DARK, s.only(f"{k}_UpperLeg")); boulder(s, x(f, .040, .135, -.012), .118, .125, .105, t + 2, STONE, s.only(f"{k}_LowerLeg")); boulder(s, x(f, .035, -.035, -.050), .115, .165, .068, t + 3, DARK, s.only(f"{k}_Foot"))
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand")); up_, fore, hand = s.only(f"{k}_UpperArm"), s.only(f"{k}_LowerArm"), s.only(f"{k}_Hand")
        boulder(s, (m * .285, .030, 1.120), .175, .200, .165, t + 4, STONE, s.only(f"{k}_Shoulder"), wild=.11)
        gone = old and m < 0
        s.pipe([(x(a, .02), .086, .086), (x(e, -.06), .076, .076), (x(e, .01), .070, .070)] if not gone else [(x(a, .02), .086, .086), (x(a, .10), .078, .080), (x(a, .15, .01), .030, .034)], DARK, s.arm(k), n=8)
        if gone:                                       # the stump: splinters of stone and a root that holds it
            for q in range(3): z = (q - 1) * .045; s.block([(a[0] - .10, a[1] - .03 + z, a[2] - .05), (a[0] - .10, a[1] + .02 + z, a[2] - .05), (a[0] - .10, a[1] + .02 + z, a[2] + .05), (a[0] - .10, a[1] - .03 + z, a[2] + .05), (a[0] - .20 - .03 * q, a[1] - .008 + z, a[2] - .012), (a[0] - .20 - .03 * q, a[1] + .004 + z, a[2] - .012), (a[0] - .20 - .03 * q, a[1] + .004 + z, a[2] + .012), (a[0] - .20 - .03 * q, a[1] - .008 + z, a[2] + .012)], STONE, up_, .008)
            continue
        boulder(s, x(e, .110, -.004), .150, .130, .124, t + 7, STONE, fore, wild=.11); boulder(s, x(w, .105, -.012), .135, .140, .125, t + 8, DARK, hand)
        for q in range(2): boulder(s, x(w, .205, -.020, (q - .5) * .125), .070, .066, .076, t + 9 + q, DARK, hand, n=7, m=5)
    if old:                                            # moss on what looks up, roots over chest, back and leg
        for c, rx, ry, rz, seed, w in (((.290, .045, 1.272), .120, .135, .040, 71, s.only("L_Shoulder")), ((-.285, .045, 1.272), .115, .130, .038, 72, s.only("R_Shoulder")), ((.03, .115, 1.375), .120, .100, .040, 73, up), ((.150, -.105, .805), .090, .060, .030, 74, s.trunk)): boulder(s, c, rx, ry, rz, seed, MOSS, w, n=11, m=5, wild=.22)
        for line, thick, w in (([(-.29, -.02, 1.19), (-.24, -.21, 1.08), (-.21, -.25, .93), (-.16, -.215, .78), (-.17, -.17, .62)], .020, s.trunk), ([(-.10, .30, 1.30), (.05, .31, 1.10), (.02, .28, .90), (.10, .20, .72)], .024, s.trunk), ([(.10, -.17, .70), (.17, -.14, .55), (.135, -.12, .40)], .015, s.cloth(.8)), ([(-.24, -.05, 1.12), (-.34, -.06, 1.06), (-.33, -.03, .92)], .016, s.only("R_Shoulder"))):
            P = curve(line, 9); s.pipe([(p, thick * (1 - .75 * i / 8), thick * (1 - .75 * i / 8)) for i, p in enumerate(P)], ROOT, w, n=6, up=(1, .2, .1))
    return s

# ---------------------------------------------------------------- the soldiers of the silver kingdom, living people in full plate (owner, 30 December 2026). One body and armour, three outfits
STEEL, SIGN, PLUME = STONE, ROOT, MOSS                 # their own palette lies on the same fields: PALETTE
SOLDIERS = ("soldier", "spearman", "captain")
def soldier(j, who="soldier", leave=(), breast=None):
    """who: soldier (sword and round shield), spearman, captain (plume, long blade). The sign on the shield is the moon on the lake, our own, no cross; the slit of the helmet is plain dark. Every face stays as built, nothing is made finer afterwards.
    For kingdom_ranged.py, which dresses the same body otherwise: leave names parts that are not built ("ridge", "skirt", "gloves", "helmet"), breast gives the six colours of the bands of the breastplate."""
    s = Shape(j); tau = math.tau; hd = s.only("C_Head")
    def oval(z, w, d, y=0.0, n=16, keel=0.0, square=.92):
        """A row that starts in front; keel: how far the middle of the front stands out."""
        out = []
        for q in range(n): a = tau * q / n; si, c = math.sin(a), math.cos(a); out.append((math.copysign(abs(si) ** square, si) * w * 1.12, y - math.copysign(abs(c) ** square, c) * d - keel * max(0, c) ** 5, z))
        return out
    # under the armour, breastplate, belt and the plates below it
    s.loft([oval(.565, .105, .085, n=12), oval(.66, .135, .105, n=12), oval(.755, .130, .100, n=12)], DEEP, s.trunk)
    s.loft([oval(.742, .138, .106), oval(.752, .152, .120, keel=.008), oval(.83, .176, .136, -.004, keel=.020), oval(.92, .194, .146, -.004, keel=.026), oval(1.00, .188, .136, .002, keel=.016), oval(1.055, .150, .112, .010, keel=.006), oval(1.085, .118, .092, .016)], breast or [EDGE, STEEL, STEEL, STEEL, STEEL, DARK], s.trunk)
    ridge = lambda z_: (0, -.170 + 1.4 * (z_ - .925) ** 2, z_)
    if "ridge" not in leave: s.strip([ridge(1.005), ridge(.965), ridge(.900), ridge(.845)], [.002, .006, .006, .002], EDGE, s.trunk, .006)          # polished ridge of the breastplate
    s.loft([oval(1.05, .128, .100, .014), oval(1.10, .120, .098, .012), oval(1.125, .100, .084, .012)], [EDGE, DARK], s.trunk)      # collar
    s.loft([oval(.712, .150, .118), oval(.716, .166, .132), oval(.752, .160, .127), oval(.756, .140, .108)], DARK, s.trunk)            # belt
    skirt = s.cloth(.45)
    for z, w, d, k in (() if "skirt" in leave else ((.700, .158, .126, 0), (.640, .186, .150, 0))): s.loft([oval(z + .020, w - .020, d - .020), oval(z + .012, w, d), oval(z - .052, w + .026, d + .022), oval(z - .062, w + .018, d + .014), oval(z - .050, w - .01, d - .01)], [STEEL, STEEL, EDGE, DARK], skirt)
    for y, low, wide in (() if "skirt" in leave else ((-1, .385, .058), (1, .345, .072))):      # a strip of blue cloth in front and behind
        rows = []                                      # cut to a point in the middle
        for z_, d_, w_, tear in ((.715, .150, .85, 0), (.600, .182, 1, 0), (.490, .196, 1.08, 0), (low + .045, .201, 1.12, 0), (low, .203, 1.0, 1)):
            row_ = [(x_ * wide * w_, y * d_, z_ + tear * h_) for x_, h_ in ((-1, .040), (-.60, .022), (-.20, .004), (.20, .004), (.60, .022), (1, .040))]; rows.append(row_ + [(p[0], p[1] - y * .012, p[2]) for p in row_[::-1]])
        s.loft(rows, CLOTH, s.cloth(.45))
    for k, m in (("L", 1), ("R", -1)):
        h, n, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz); up = (0, 1, 0)
        s.pipe([(x(h, .022, .0), .092, .098), (x(h, .032, -.12), .098, .104), (x(n, .036, .075), .092, .098), (x(n, .036, .06), .074, .080), (x(n, .036, -.07), .072, .078)], [DARK, STEEL, EDGE, DEEP], s.leg(k), n=10, up=up)
        s.pipe([(x(n, .036, -.055), .074, .080), (x(n, .036, -.060), .092, .098), (x(n, .036, -.13), .100, .108), (x(f, .032, .06), .088, .094), (x(f, .028, -.01), .104, .110), (x(f, .028, -.02), .084, .090)], [EDGE, STEEL, STEEL, STEEL, EDGE], s.leg(k), n=10, up=up)
        c = x(n, .036, .002, -.062); s.loft([[(c[0] + a_ * math.sin(tau * q / 8), c[1] + y_, c[2] + a_ * 1.15 * math.cos(tau * q / 8)) for q in range(8)] for y_, a_ in ((.030, .068), (.0, .084), (-.034, .064), (-.054, .020))], [DARK, EDGE, STEEL], s.only(f"{k}_LowerLeg"))      # knee
        s.foot(k, .098, .185, .115, STEEL)
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand")); arm = s.arm(k); half = lambda p: {f"{k}_Shoulder": .6, f"{k}_UpperArm": .4}
        s.pipe([(x(a, .01), .056, .058), (x(e, -.03), .052, .052), (x(e, .03), .050, .050)], DEEP, arm, n=8)
        # two lames over the shoulder, rolled at the edge
        for cx, cz, rx, ry, rz in ((.292, 1.012, .074, .112, .062), (.222, 1.056, .118, .140, .104)):
            rows = [(-.55, .90, DARK), (-.50, 1.03, EDGE), (-.34, 1.04, EDGE), (-.22, 1.0, STEEL), (.25, .95, STEEL), (.65, .74, STEEL), (.92, .38, STEEL)]
            s.loft([[(m * (cx + .10 * u * rx) + r_ * rx * math.sin(tau * q / 12), .012 + r_ * ry * math.cos(tau * q / 12), cz + u * rz) for q in range(12)] for u, r_, _ in rows], [c_ for *_, c_ in rows][:-1], half)
        s.ball(x(e, .004), .070, STEEL, arm, n=8, m=5)
        s.pipe([(x(e, .035), .050, .050), (x(e, .040), .068, .068), (x(e, .10), .072, .072), (x(w, -.045), .064, .064), (x(w, .004), .088, .088), (x(w, .010), .068, .068)], [EDGE, STEEL, STEEL, STEEL, EDGE], arm, n=10)
        if "gloves" not in leave: s.glove_([(x(w, -.01), .046, .046), (x(w, .025), .066, .060), (x(w, .065), .068, .062), (x(w, .098), .050, .048)], DARK, s.only(f"{k}_Hand"), n=8, square=.8)
    if "helmet" not in leave:
        # ---- helmet: closed, tipped back a little for the camera above; it runs up to a blunt point like the caps of the others
        n = 24; tilt = .27; y0, z0 = .012, 1.10; co, si_ = math.cos(tilt), math.sin(tilt)
        def tip(p): return (p[0], y0 + (p[1] - y0) * co + (p[2] - z0) * si_, z0 + (p[2] - z0) * co - (p[1] - y0) * si_)
        WIDE = ((1.035, .162), (1.06, .188), (1.12, .208), (1.20, .218), (1.30, .216), (1.37, .202), (1.43, .172), (1.48, .128), (1.515, .076), (1.535, .024)); w_ = lambda z: ramp(z, *WIDE)
        def on(a, z, off=0.0, shrink=1.0):
            c = math.cos(a); r = w_(z) * shrink + off; keel = .034 * max(0, c) ** 4 * ramp(z, (1.03, .3), (1.10, 1), (1.24, .8), (1.34, .2), (1.45, 0)); lean = ramp(z, (1.40, 0), (1.535, .030)); return tip((math.sin(a) * r, y0 - c * (r * 1.03 + keel) + lean, z))
        A = [tau * q / n for q in range(n)]; wrap = lambda a: (a + math.pi) % tau - math.pi; open_ = 1.30; gap = lambda a: math.sqrt(max(0, 1 - (wrap(a) / open_) ** 4)) if abs(wrap(a)) < open_ else 0
        SLIT = 1.228; low = lambda a: SLIT - .036 * gap(a); high = lambda a: SLIT + .044 * gap(a)
        # one closed skin: rim, face guard, into the slit (dark, nothing inside) and out again, brow, crown
        deep = lambda a, z: on(a, z, 0, 1 - .20 * min(1, .1 + gap(a)))
        s.loft([[on(a, 1.050, 0, .84) for a in A], [on(a, 1.035) for a in A], [on(a, 1.052, .010) for a in A], [on(a, 1.075, .008) for a in A], [on(a, 1.080) for a in A], [on(a, 1.14) for a in A], [on(a, low(a) - .010) for a in A], [on(a, low(a)) for a in A],
                [deep(a, low(a) - .004 * gap(a)) for a in A], [deep(a, high(a) + .010 * gap(a)) for a in A], [on(a, high(a) + .001, .006 * gap(a)) for a in A], [on(a, high(a) + .024, .009 * gap(a)) for a in A], [on(a, high(a) + .030, .002) for a in A], [on(a, 1.34) for a in A]] + [[on(a, z) for a in A] for z in (1.385, 1.43, 1.48, 1.515, 1.535)],
               [DARK, EDGE, EDGE, EDGE, STEEL, STEEL, EDGE, EMPTY, EMPTY, EMPTY, EDGE, DARK] + [STEEL] * 6, hd)
        c = on(0, SLIT + .004, -.030); s.loft([[(c[0] + r_ * .072 * math.sin(tau * q / 10), c[1] - y_ + .10 * (r_ * .072 * math.sin(tau * q / 10)) ** 2 * 10, c[2] + r_ * .036 * math.cos(tau * q / 10)) for q in range(10)] for y_, r_ in ((-.012, .70), (.0, 1.0), (.012, .80), (.020, .35))], EMPTY, hd)      # behind it only the dark: field 6 would glow in the game
        for a in (.34, .56, .78):                          # breathing slots, slanted
            for m in (1, -1): s.strip([on(m * a, 1.155, .001), on(m * (a - .07), 1.098, .001)], [.0065, .0065], EMPTY, hd, .003, side=(math.cos(a), m * math.sin(a), 0))
        s.pipe([(on(b, z, o), .015, .013) for b, z, o in ((0, 1.305, .002), (0, 1.37, .008), (0, 1.43, .012), (0, 1.49, .016), (0, 1.535, .014), (math.pi, 1.515, .014), (math.pi, 1.45, .012), (math.pi, 1.36, .008), (math.pi, 1.24, .004))], EDGE, hd, n=6, up=(1, 0, 0))      # ridge from brow to nape
    # ---- what they carry. In the fist the thumb looks ahead (-y) when the arms are spread; the weapon points between thumb and fingers
    def carried(k, lean):
        m = 1 if k == "L" else -1; w = s.at(f"{k}_Hand"); o = (w[0] + m * .055, w[1], w[2]); d = unit((m * math.sin(lean), -math.cos(lean), 0)); side = (d[1], -d[0], 0); return (lambda u, v=0, t=0: add(o, add(mul(d, u), add(mul(side, v), (0, 0, t))))), s.only(f"{k}_Hand")
    def blade(at, w, start, long, wide, thick, grip):
        s.loft([[at(u, q * r, t_ * r) for q, t_ in ((1, 0), (.7, .7), (0, 1), (-.7, .7), (-1, 0), (-.7, -.7), (0, -1), (.7, -.7))] for u, r in ((-grip, .012), (start, .012))], DEEP, w); s.ball(at(-grip - .012), .020, EDGE, w, n=6, m=4)
        s.loft([[at(start + u, q * wide * 2.6 * k, t_ * .014 * k) for q, t_ in ((1, 0), (.8, 1), (-.8, 1), (-1, 0), (-.8, -1), (.8, -1))] for u, k in ((-.010, .8), (.0, 1), (.012, .8))], DARK, w)
        s.loft([[at(start + u, q * r, t_ * thick * k) for q, t_ in ((1, 0), (.30, 1), (-.30, 1), (-1, 0), (-.30, -1), (.30, -1))] for u, r, k in ((.008, wide, 1), (long * .45, wide * .94, 1), (long * .82, wide * .86, .9), (long, .002, .15))], EDGE, w)
    if who == "soldier":
        at, w = carried("R", 1.0); blade(at, w, .068, .44, .032, .010, .070)
        e, w = s.at("L_LowerArm"), s.at("L_Hand"); mid = ((e[0] + w[0]) / 2 + .04, e[1], e[2]); only = s.only("L_LowerArm"); t = math.radians(25); out, long = (0, math.cos(t), math.sin(t)), (0, -math.sin(t), math.cos(t)); N = 20
        bent = lambda q, r: r
        disc = lambda r0, off: [add((mid[0] + r * math.sin(tau * q / N), mid[1], mid[2]), add(mul(out, .098 + off), mul(long, r * math.cos(tau * q / N)))) for q in range(N) for r in (bent(q, r0),)]
        s.loft([disc(.10, .0), disc(.205, -.030), disc(.222, -.022), disc(.224, -.008), disc(.206, .004), disc(.184, .002), disc(.182, -.006), disc(.12, .016), disc(.060, .025), disc(.012, .028)], [DARK, DARK, EDGE, EDGE, EDGE, DARK, CLOTH, CLOTH, CLOTH], only)
        # the sign: the moon on the lake, a round moon above one wavy line (Design/story/ENEMIES.md); UP turns it upright for the stance behind the shield
        field = lambda r_: ramp(r_, (.012, .028), (.060, .025), (.120, .016), (.182, -.006)); UP = math.radians(0); cu, su = math.cos(UP), math.sin(UP)
        def spot(x_, y_, off): h, v = x_ * cu + y_ * su, y_ * cu - x_ * su; return add((mid[0] + h, mid[1], mid[2]), add(mul(out, .098 + field(math.hypot(h, v)) + off), mul(long, v)))
        s.loft([[spot(r_ * math.sin(tau * q / 16), .052 + r_ * math.cos(tau * q / 16), off) for q in range(16)] for r_, off in ((.068, -.006), (.068, .005), (.058, .009), (.010, .010))], SIGN, only)
        rows = []
        for i in range(21): x_ = -.128 + .256 * i / 20; y_ = -.078 + .018 * math.sin(tau * 2 * i / 20); w_ = .0190 * (1 if 0 < i < 20 else .35); rows.append([spot(x_, y_ - w_, -.006), spot(x_, y_ - w_, .005), spot(x_, y_, .008), spot(x_, y_ + w_, .005), spot(x_, y_ + w_, -.006)])
        s.loft(rows, SIGN, only)
    if who == "spearman":                              # the spear is long enough to strike over the shield of the one in front
        at, w = carried("R", .30); s.loft([[at(u, r * math.sin(tau * q / 6), r * math.cos(tau * q / 6)) for q in range(6)] for u, r in ((-.52, .010), (-.50, .015), (1.10, .014))], [EDGE, DARK], w)
        s.loft([[at(u, r * math.sin(tau * q / 8), r * math.cos(tau * q / 8)) for q in range(8)] for u, r in ((1.055, .015), (1.065, .026), (1.09, .026), (1.115, .016))], DARK, w)
        s.loft([[at(u, q * r, t_ * .012 * k) for q, t_ in ((1, 0), (.25, 1), (-.25, 1), (-1, 0), (-.25, -1), (.25, -1))] for u, r, k in ((1.100, .012, 1), (1.155, .052, 1), (1.20, .045, 1), (1.32, .002, .15))], EDGE, w)
    if who == "captain":
        at, w = carried("R", 1.0); blade(at, w, .075, .74, .046, .013, .150)
        P = curve([(0, .112, 1.470), (0, .128, 1.570), (0, .195, 1.665), (0, .310, 1.650), (0, .400, 1.545), (0, .425, 1.385)], 11); R = (.020, .026, .040, .054, .062, .064, .060, .051, .038, .022, .003)
        s.pipe([(p_, r_, r_ * .62) for p_, r_ in zip(P, R)], PLUME, hd, n=8, up=(1, 0, 0)); s.pipe([(P[0], .030, .030), (lerp(P[0], P[1], .75), .032, .032), (P[1], .024, .024)], DARK, hd, n=8, up=(1, 0, 0))
    s.rough = set(range(len(s.F))); return s

MAKE = dict(fighter=fighter, shield=shield, caster=caster, giant=giant, eldest=lambda j: giant(j, "eldest"), eater=lambda j: giant(j, "eater"), soldier=soldier, spearman=lambda j: soldier(j, "spearman"), captain=lambda j: soldier(j, "captain"))
PALETTE = {k: ["97a3b7", "cdd6e4", "465068", "2a529c", "222b46", "0b0b12", "0b0b12", "3162ba", "dfe6f0"] + ["97a3b7"] * 7 for k in SOLDIERS}      # bright silver plate, blue cloth, plume and shield face; no light in the slit, no gold
TALL = dict.fromkeys(SOLDIERS, .86)                    # how large the game shows them: as large as the heroes (Chibi.SizesForBorrowed)

# ---------------------------------------------------------------- soldiers in the build of the heroes (owner, 30 December 2026: "Smaller scale compare to hero or some what the same, dont do chibi style")
# Their shapes are drawn on the build above and then moved, piece by piece, to the second build of the heroes (FORM 2 in hero_base.py, Builds.cs): five and a half heads, a little smaller than a hero.
SIZE2 = {"C_Hips": .95, "C_Spine": .86, "C_Chest": .89, "C_UpperChest": .92, "C_Neck": .92, "C_Head": 1.08}
for _k in "LR": SIZE2 |= {f"{_k}_Shoulder": 1.06, f"{_k}_UpperArm": .90, f"{_k}_LowerArm": .90, f"{_k}_Hand": .90, f"{_k}_UpperLeg": .90, f"{_k}_LowerLeg": .90, f"{_k}_Foot": .88}
HEAD, TRUNK, LIMB, LEG, FOOT, ARM, PAD, GLOVE, BOARD, SHIELD = .59, .83, .80, .74, .72, .72, .66, .70, .90, 1.00          # how large each part is beside what it was; BOARD: what is carried on the back
SEAT = .045                                            # how far the helmet sits down, or a gap shows at the neck
GROWN = set()                                          # the kinds that are built so
FLAT = set()                                           # the kinds whose plates keep flat faces
AS_GAME = set()                                        # the kinds whose pictures show them turned round, as the game does (great arm and shoulder on the right side)
def sizes(kind): return SIZE2 if kind in GROWN else SIZE

def tall(s):
    """Moves a finished body to the second build. A piece (faces that hang together) on one bone that is a thing of its own (helmet, shoulder plate, shield, pavise, what a
    hand holds) keeps its form and is moved and made smaller as a whole; everything else follows the joints corner by corner. Weapons keep their size, so reaches and the game's numbers for them hold."""
    old = s.fight; s.size = SIZE2; new = {"C_Hips": s.rest["C_Hips"]}
    for b, p in PARENT.items(): new[b] = add(new[p], mul(sub(s.rest[b], s.rest[p]), SIZE2[p]))
    low = new["L_Foot"][2] - SIZE2["L_Foot"] * s.rest["L_Foot"][2]; new = {b: (p[0], p[1], p[2] - low) for b, p in new.items()}
    zs = [(0, 0)] + [(old[b][2], new[b][2]) for b in ("L_Foot", "L_LowerLeg", "L_UpperLeg", "C_Hips", "C_Spine", "C_Chest", "C_UpperChest", "C_Neck", "C_Head")]
    def height(z): return ramp(z, *zs) if z <= zs[-1][0] else zs[-1][1] + (z - zs[-1][0]) * HEAD
    xs = [(0, 0)] + [(old[f"L_{b}"][0], new[f"L_{b}"][0]) for b in ("Shoulder", "UpperArm", "LowerArm", "Hand")]
    def along(x): return ramp(x, *xs) if x <= xs[-1][0] else xs[-1][1] + (x - xs[-1][0]) * LIMB
    def place(p, bone):
        side, part = bone.split("_", 1); m = -1 if side == "R" else 1
        if part == "Head": return add(sub(new[bone], (0, 0, SEAT)), mul(sub(p, old[bone]), HEAD))
        if part in ("Shoulder", "UpperArm", "LowerArm", "Hand"): a, b = old["L_UpperArm"], new["L_UpperArm"]; return (m * along(m * p[0]), b[1] + (p[1] - a[1]) * ARM, b[2] + (p[2] - a[2]) * ARM)
        if part == "Foot": a, b = old[bone], new[bone]; return (b[0] + (p[0] - a[0]) * FOOT, b[1] + (p[1] - a[1]) * FOOT, p[2] * b[2] / a[2])
        if part in ("UpperLeg", "LowerLeg"): a, b = old[f"{side}_UpperLeg"][0], new[f"{side}_UpperLeg"][0]; return (b + (p[0] - a) * LEG, p[1] * LEG, height(p[2]))
        return (p[0] * TRUNK, p[1] * TRUNK, height(p[2]))
    top = list(range(len(s.V)))
    def root(i):
        while top[i] != i: top[i] = top[top[i]]; i = top[i]
        return i
    for f in s.F:
        for i in f[1:]: top[root(i)] = root(f[0])
    pieces = defaultdict(list)
    for i in range(len(s.V)): pieces[root(i)].append(i)
    out = [None] * len(s.V)
    def whole(ids, a, b, k):
        for i in ids: out[i] = add(b, mul(sub(s.V[i], a), k))
    for ids in pieces.values():
        bones = {b for i in ids for b in s.W[i]}; one = next(iter(bones)) if len(bones) == 1 else None; side = next(iter(bones))[0]
        mid = mul(tuple(map(sum, zip(*(s.V[i] for i in ids)))), 1 / len(ids))
        if all(b.split("_", 1)[1] in ("Shoulder", "UpperArm") for b in bones) and sum(v for i in ids for b, v in s.W[i].items() if b.endswith("Shoulder")) >= .5 * len(ids):
            whole(ids, old[f"{side}_UpperArm"], new[f"{side}_UpperArm"], PAD)
        elif one and one.endswith("Hand"):          # the middle of the fist stays .055 past the wrist: the game holds by these numbers
            m = -1 if side == "R" else 1; whole(ids, add(old[one], (m * .055, 0, 0)), add(new[one], (m * .055, 0, 0)), GLOVE if ids[0] in s.gloves else 1.0)
        elif one and one.endswith("LowerArm") and max(math.hypot(s.V[i][1] - old[one][1], s.V[i][2] - old[one][2]) for i in ids) > .095:          # a shield, and what is painted on it
            whole(ids, lerp(old[one], old[f"{side}_Hand"], .5), lerp(new[one], new[f"{side}_Hand"], .5), SHIELD)
        elif one and one.split("_", 1)[1] in ("Chest", "UpperChest") and mid[1] > .12:          # pavise, tank, quiver: on the back, one anchor for all their pieces
            whole(ids, old[one], new[one], BOARD)
        else:
            for i in ids:
                p = (0, 0, 0)
                for b, v in s.W[i].items(): p = add(p, mul(place(s.V[i], b), v))
                out[i] = p
    s.V = out; s.fight = new; return s

def grow_up(kinds):
    """From now on these kinds are built in the second build."""
    for k in kinds:
        if k not in GROWN: GROWN.add(k); MAKE[k] = (lambda f: lambda j: tall(f(j)))(MAKE[k])
grow_up(SOLDIERS)
