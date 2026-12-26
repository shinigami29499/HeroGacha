"""Builds the hero the owner designed (Design/ref/sheet.png) on the skeleton, face, hands and legs of our own VRoid hero.
blender -b --factory-startup -P Tools/make_red.py -- hero.vrm Assets/Design [review folder]
First Tools/vrm2fbx.py does the import and the lists, then this reshapes the body and adds hair, clothes and armour.
Metres, Z up, she looks to -Y, her left is +X. Sizes are measured in the sheet: one pixel of the front view (1290 high) is .001439 m."""
import math, os, sys
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix

args = sys.argv[sys.argv.index("--") + 1:]
source, folder = args[0], os.path.abspath(args[1])
review = os.path.abspath(args[2]) if len(args) > 2 else None
here = os.path.dirname(os.path.abspath(__file__))
sys.argv = [sys.argv[0], "--", source, folder]
exec(compile(open(os.path.join(here, "vrm2fbx.py"), encoding="utf-8").read(), "vrm2fbx.py", "exec"))

# ---------------------------------------------------------------- body in the proportions of the sheet
rig = next(o for o in bpy.data.objects if o.type == "ARMATURE")
body, face = bpy.data.objects["Body"], bpy.data.objects["Face"]
bpy.data.objects.remove(bpy.data.objects["Hair"])

OLD = [0, .113, .586, .963, 1.01, 1.049, 1.10, 1.211, 1.317, 1.41, 1.446, 1.495, 1.72]
NEW = [0, .113, .482, .820, .870, .905, .965, 1.10, 1.21, 1.331, 1.365, 1.432, 1.72]
HEAD, ARM = 1.26, 1.15

def on_body(p): return Vector((p.x * 1.15, p.y * 1.08, float(np.interp(p.z, OLD, NEW))))
def on_head(p): return cute(Vector((p.x * HEAD, .008 + (p.y - .02) * HEAD, 1.432 + (p.z - 1.495) * HEAD)))

def cute(q):
    """A short round face with big eyes: chin up, jaw and cheeks full, eyes taller. The neck and the back of the head stay. Expressions pass through the same change, so they fit."""
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(min(1, max(0, (x - a) / (b - a))))
    hill = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
    front = ease(.045, -.03, q.y); x, z = q.x, q.z
    x *= 1 + front * (.40 * hill(q.z, 1.431, .017) + .10 * hill(q.z, 1.466, .022))
    if q.z < 1.522: z += (1.522 - q.z) * .24 * front * ease(1.402, 1.430, q.z)
    eye = front * hill(abs(q.x), .050, .045); d = q.z - 1.538
    z += d * .36 * math.exp(-(d / .042) ** 2) * eye; x += math.copysign(abs(q.x) - .050, q.x) * .10 * eye
    return Vector((x, q.y, z))
def on_arm(p):
    s = 1 if p.x > 0 else -1
    return Vector((s * (.105 + (abs(p.x) - .09) * ARM), .022 + (p.y - .024) * ARM, 1.331 + (p.z - 1.41) * ARM))

def group(name):
    if any(k in name for k in ("Arm", "Hand", "Thumb", "Index", "Middle", "Ring", "Little", "Sleeve")): return on_arm
    if any(k in name for k in ("Head", "Eye", "Hair")): return on_head
    return on_body

# expressions that Assets/Game/Mood.cs plays; the others are left out
MOODS = {"Fcl_" + n for n in ("EYE_Close EYE_Angry EYE_Joy EYE_Sorrow EYE_Surprised EYE_Iris_Hide EYE_Highlight_Hide BRW_Angry BRW_Joy BRW_Sorrow BRW_Surprised MTH_A MTH_I MTH_O MTH_Angry MTH_Joy MTH_Sorrow").split()}
if body.data.shape_keys: body.shape_key_clear()
for k in list(face.data.shape_keys.key_blocks)[1:]:
    if k.name not in MOODS: face.shape_key_remove(k)
    else: k.value = 0
for o in (body, face):
    names = [g.name for g in o.vertex_groups]
    m, back = o.matrix_world.copy(), o.matrix_world.inverted()
    for v in o.data.vertices:
        ties = [(group(names[g.group]), g.weight) for g in v.groups]; total = sum(w for _, w in ties)
        def moved(co):
            p = m @ co
            return back @ (sum((f(p) * w for f, w in ties), Vector()) / total if total > 0 else on_body(p))
        if o.data.shape_keys:
            for k in o.data.shape_keys.key_blocks: k.data[v.index].co = moved(k.data[v.index].co)
        v.co = moved(v.co)

MID, SIZE = Vector((0, .020, 1.588)), Vector((.127, .139, .131))
def skull(az, el, off=0):
    """az = 0 is the front, positive to her left; el in radians above the ears."""
    return MID + Vector((math.sin(az) * math.cos(el) * (SIZE.x + off), -math.cos(az) * math.cos(el) * (SIZE.y + off), math.sin(el) * (SIZE.z + off)))

deg = math.radians

def eased(points, n=14):
    P = np.array([tuple(p) for p in points], float); t = np.linspace(0, len(P) - 1, n)
    q = np.stack([np.interp(t, range(len(P)), P[:, i]) for i in range(3)], 1)
    for _ in range(4): q[1:-1] = (q[:-2] + q[1:-1] * 2 + q[2:]) / 4
    return q

# loose strands of the head: name, points, width, colour. Each hangs on bones of its own, so it swings (Assets/Game/Sway.cs).
LOOSE = []
# The fringe of the drawing: one long pointed lock down between the eyes, a shorter one on each side of it, then an open notch over each eye, then wide locks that sweep out past the eyes.
# start and end angle, height of the tip, width
FRINGE = ((3, 8, 1.536, .040), (-5, -9, 1.560, .034), (12, 21, 1.566, .030), (-21, -50, 1.549, .043), (23, 51, 1.549, .043), (-37, -66, 1.548, .036), (38, 66, 1.548, .036))
def fringe(i, t, off, top=66):
    az0, az1, tip, _ = FRINGE[i]; e = math.asin((tip - MID.z) / (SIZE.z + .012))
    return skull(deg(az0) + deg(az1 - az0) * t ** (.8 if i < 3 else 1.25), deg(top) + (e - deg(top)) * t, off)
for i, f in enumerate(FRINGE):
    LOOSE.append((f"Hair_lock_front{i}", 2, [fringe(i, t, .008 + (.016 if i == 0 else .012) * math.sin(t * math.pi) ** .8) for t in np.linspace(0, 1, 8)], f[3], "hair"))
for s, k in ((1, "L"), (-1, "R")):
    # long strands in front of the ears, down to the collar; flicks to the outside at eye height
    LOOSE += [(f"Hair_lock_long{k}", 4, [skull(s * deg(52), deg(48), .008), skull(s * deg(64), deg(22), .014), Vector((s * .122, -.040, 1.560)), Vector((s * .112, -.050, 1.490)), Vector((s * .098, -.056, 1.415))], .024, "hair"),
              (f"Hair_lock_under{k}", 3, [skull(s * deg(70), deg(38), .008), skull(s * deg(78), deg(12), .012), Vector((s * .127, -.012, 1.545)), Vector((s * .119, -.022, 1.485)), Vector((s * .110, -.030, 1.440))], .017, "deep"),
              (f"Hair_lock_flick{k}", 2, [skull(s * deg(58), deg(44), .010), skull(s * deg(74), deg(20), .016), Vector((s * .146, -.020, 1.578)), Vector((s * .172, -.022, 1.572))], .021, "hair"),
              (f"Hair_lock_back{k}", 2, [skull(s * deg(88), deg(34), .008), skull(s * deg(98), deg(8), .012), Vector((s * .143, .030, 1.545)), Vector((s * .158, .034, 1.520))], .016, "hair")]
CHAINS = {name: [tuple(q) for q in eased(p)[np.linspace(0, 13, pieces + 1).round().astype(int)]] for name, pieces, p, _, _ in LOOSE}

bpy.context.view_layer.objects.active = rig
bpy.ops.object.mode_set(mode="EDIT")
m, back = rig.matrix_world.copy(), rig.matrix_world.inverted()
bones = rig.data.edit_bones
for b in bones: b.use_connect = False
places = {b.name: (back @ group(b.name)(m @ b.head), b.tail - b.head) for b in bones}
for b in bones:
    b.head, b.tail = places[b.name][0], places[b.name][0] + places[b.name][1]
for b in [b for b in bones if "J_Sec" in b.name and any(k in b.name for k in ("Hair", "Skirt", "Sleeve", "Tops"))]:
    bones.remove(b)

def chain(name, parent, points):
    up = parent
    for i, p in enumerate(points[:-1]):
        b = bones.new(f"{name}_{i}"); b.head = back @ Vector(p); b.tail = back @ Vector(points[i + 1]); b.parent = bones[up]; up = b.name
    b = bones.new(f"{name}_end"); b.head = back @ Vector(points[-1]); b.tail = b.head + (bones[up].tail - bones[up].head) * .3; b.parent = bones[up]

BRAID = [(0, .150, 1.640), (0, .185, 1.560), (0, .212, 1.470), (0, .230, 1.380), (0, .243, 1.290), (0, .253, 1.200), (0, .262, 1.115), (0, .270, 1.020), (0, .278, .925)]
chain("Hair_tail", "J_Bip_C_Head", BRAID)
chain("Hair_bun", "J_Bip_C_Head", [(0, .112, 1.640), (0, .158, 1.712)])
for name, points in CHAINS.items(): chain(name, "J_Bip_C_Head", points)
for s, k in ((1, "L"), (-1, "R")):
    chain(f"Panel_tail_{k}", f"J_Bip_{k}_UpperLeg", [(s * .165, .02, .93), (s * .195, .02, .85), (s * .222, .02, .78), (s * .240, .02, .72)])
    chain(f"Tassel_tail_{k}", "J_Bip_C_Hips", [(s * .078, -.128, .955), (s * .078, -.134, .905), (s * .078, -.136, .845)])
JOINT = {b.name: m @ b.head for b in bones}
bpy.ops.object.mode_set(mode="OBJECT")

# ---------------------------------------------------------------- colours
COLOURS = dict(skin="f8e3d5", vest="3b363d", red="7e2732", gold="a88c62", brown="5b4a3f", tan="716052", dark="3a2e2b", shorts="4a4853",
               stocking="54483f", wrap="41352f", boot="403a3b", sole="66544a", hair="b52f2f", deep="78222a", metal="8f8272", mid="972a2c")
NAMES = list(COLOURS)

def picture():
    size, cell = 256, 64
    a = np.ones((size, size, 4), np.float32)
    for i, c in enumerate(COLOURS.values()):
        x, y = i % 4 * cell, i // 4 * cell
        a[y:y + cell, x:x + cell, :3] = [int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]
    im = bpy.data.images.new("palette", size, size); im.pixels.foreach_set(a.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save()
    return im

def spot(colour, p):
    """Place in the palette. It wanders a little inside the field, so the dark enemies get cracks."""
    i = NAMES.index(colour)
    return ((i % 4 + .5 + .33 * math.sin(p[0] * 9 + p[1] * 7)) / 4, (i // 4 + .5 + .33 * math.sin(p[2] * 8 + p[1] * 3)) / 4)

# ---------------------------------------------------------------- weights
def step(a, b, x):
    t = min(1, max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t)

SPINE = [("J_Bip_C_Hips", .905), ("J_Bip_C_Spine", .985), ("J_Bip_C_Chest", 1.10), ("J_Bip_C_UpperChest", 1.21), ("J_Bip_C_Neck", 1.385)]

def trunk(p):
    z, w = p[2], {}
    for (a, za), (b, zb) in zip(SPINE, SPINE[1:]):
        if z < zb:
            t = step(za, zb, z); w = {a: 1 - t, b: t}; break
    else: w = {SPINE[-1][0]: 1}
    k = "L" if p[0] > 0 else "R"
    arm = .45 * step(.085, .14, abs(p[0])) * step(1.22, 1.30, z)
    if arm > 0:
        w = {n: v * (1 - arm) for n, v in w.items()}; w[f"J_Bip_{k}_Shoulder"] = arm * .6; w[f"J_Bip_{k}_UpperArm"] = arm * .4
    return w

def pelvis(p):
    leg = step(.92, .80, p[2]); left = step(-.03, .03, p[0]); w = {n: v * (1 - leg) for n, v in trunk(p).items()}
    w["J_Bip_L_UpperLeg"] = leg * left; w["J_Bip_R_UpperLeg"] = leg * (1 - left)
    return w

def arm(s):
    k = "L" if s > 0 else "R"
    def f(p):
        x = abs(p[0]); a, e = step(.075, .135, x), step(.32, .385, x)
        return {f"J_Bip_{k}_Shoulder": 1 - a, f"J_Bip_{k}_UpperArm": a * (1 - e), f"J_Bip_{k}_LowerArm": a * e}
    return f

def leg(s):
    k = "L" if s > 0 else "R"
    def f(p):
        knee, foot = step(.53, .43, p[2]), step(.15, .09, p[2]); toe = step(-.05, -.09, p[1]) * foot
        return {f"J_Bip_{k}_UpperLeg": 1 - knee, f"J_Bip_{k}_LowerLeg": knee * (1 - foot), f"J_Bip_{k}_Foot": foot - toe, f"J_Bip_{k}_ToeBase": toe}
    return f

def rigid(name): return lambda p: {name: 1}

def along(name, points, top=None):
    """Tied to a chain of bones: every point follows the two nearest pieces."""
    z = [q[2] for q in points]
    def f(p):
        t = float(np.interp(-p[2], [-v for v in z], range(len(z)))) - .5
        i = max(0, min(len(z) - 2, math.floor(t))); u = min(1, max(0, t - i)); n = min(i + 1, len(z) - 2)
        w = {f"{name}_{i}": 1 - u}; w[f"{name}_{n}"] = w.get(f"{name}_{n}", 0) + u
        if top:
            h = step(z[0] - .03, z[0] + .02, p[2]); w = {k: v * (1 - h) for k, v in w.items()}; w[top] = h
        return w
    return f

HEADW = rigid("J_Bip_C_Head")

# ---------------------------------------------------------------- shapes. Every one is closed, so the drawn outline has an inside.
V, F, C, K, W, S = [], [], [], [], [], []           # corners, faces, colour, kind of material, weights, smooth

def add(verts, faces, colour, weight, kind="CLOTH", smooth=True):
    n = len(V); vs = [tuple(float(c) for c in v) for v in verts]
    V.extend(vs); W.extend(weight(v) for v in vs)
    for f in faces: F.append([n + i for i in f]); C.append(colour); K.append(kind); S.append(smooth)

def loft(rings, colour, weight, kind="CLOTH"):
    n, v = len(rings[0]), [p for r in rings for p in r]
    f = [(a * n + i, a * n + (i + 1) % n, (a + 1) * n + (i + 1) % n, (a + 1) * n + i) for a in range(len(rings) - 1) for i in range(n)]
    for k, r in ((0, rings[0]), (len(rings) - 1, rings[-1])):
        v.append(np.mean([tuple(p) for p in r], axis=0)); c = len(v) - 1
        f += [(k * n + i, k * n + (i + 1) % n, c) for i in range(n)]
    add(v, f, colour, weight, kind)

def frames(points):
    p = [Vector(q) for q in points]; out = []; side = None
    for i in range(len(p)):
        t = (p[min(i + 1, len(p) - 1)] - p[max(i - 1, 0)]).normalized()
        if side is None: side = t.cross(Vector((0, 0, 1)) if abs(t.z) < .9 else Vector((0, 1, 0))).normalized()
        side = (side - t * side.dot(t)).normalized(); out.append((p[i], side, t.cross(side)))
    return out

def tube(points, r, colour, weight, kind="CLOTH", sides=6, closed=False):
    if closed:
        pts = [Vector(q) for q in points]; n = len(pts); v = []
        for i in range(n):
            t = (pts[(i + 1) % n] - pts[i - 1]).normalized(); mid = sum(pts, Vector()) / n
            a = (pts[i] - mid); a = (a - t * a.dot(t)).normalized(); b = t.cross(a)
            v += [pts[i] + a * math.cos(q * math.tau / sides) * r + b * math.sin(q * math.tau / sides) * r for q in range(sides)]
        add(v, [(i * sides + q, i * sides + (q + 1) % sides, (i + 1) % n * sides + (q + 1) % sides, (i + 1) % n * sides + q) for i in range(n) for q in range(sides)], colour, weight, kind)
        return
    rad = r if callable(r) else lambda t: r
    fr = frames(points)
    loft([[p + a * math.cos(q * math.tau / sides) * rad(i / (len(fr) - 1)) + b * math.sin(q * math.tau / sides) * rad(i / (len(fr) - 1)) for q in range(sides)] for i, (p, a, b) in enumerate(fr)], colour, weight, kind)

def slab(grid, thick, colour, weight, kind="CLOTH", edge=None, edge_r=.0032):
    """A sheet with thickness. grid[row][column]; its thickness grows away from the outer side. edge: colour of a cord around it."""
    g = np.array([[tuple(p) for p in r] for r in grid], float); R, N = g.shape[:2]
    n = np.cross(np.gradient(g, axis=1), np.gradient(g, axis=0)); n /= np.linalg.norm(n, axis=2, keepdims=True) + 1e-9
    mid = g.reshape(-1, 3).mean(0); axis = np.array([0, .01, mid[2]])
    if ((g - axis) * n).sum() < 0: n = -n
    v = list(g.reshape(-1, 3)) + list((g - n * thick).reshape(-1, 3)); o = R * N; f = []
    for a in range(R - 1):
        for b in range(N - 1):
            q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]
    f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]
    add(v, f, colour, weight, kind)
    if edge: tube([v[i] for i in rim], edge_r, edge, weight, kind, 5, True)

def ball(c, r, colour, weight, kind="CLOTH", turn=None, n=12, m=8):
    turn = turn or Matrix.Identity(3); c = Vector(c)
    loft([[c + turn @ Vector((r[0] * math.sin(t) * math.cos(a), r[1] * math.sin(t) * math.sin(a), r[2] * math.cos(t))) for a in np.linspace(0, math.tau, n, False)]
          for t in np.linspace(.12, math.pi - .12, m)], colour, weight, kind)

def box(c, size, colour, weight, turn=None):
    turn = turn or Matrix.Identity(3); c = Vector(c)
    v = [c + turn @ Vector((x * size[0] / 2, y * size[1] / 2, z * size[2] / 2)) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
    add(v, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], colour, weight, smooth=False)

# ---------------------------------------------------------------- trunk
#        z     front  back  half width
TRUNK = [(.80, -.090, .095, .150), (.86, -.104, .108, .148), (.92, -.106, .104, .149), (.98, -.104, .072, .134), (1.02, -.100, .052, .116), (1.045, -.097, .045, .101), (1.07, -.096, .042, .096),
         (1.12, -.106, .050, .106), (1.17, -.126, .066, .124), (1.22, -.143, .078, .132), (1.255, -.134, .084, .132), (1.30, -.098, .085, .124), (1.335, -.055, .082, .104), (1.365, -.024, .078, .072), (1.40, -.018, .072, .056)]
TRUNK = [(*r[:3], r[3] * (1 + .055 * math.exp(-((r[0] - 1.28) / .06) ** 2)), *r[4:]) for r in TRUNK]          # broader back
Z = [r[0] for r in TRUNK]

def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
    mid, deep = (f + b) / 2, (b - f) / 2
    s, c = math.sin(a), math.cos(a); e = .88
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))

def front(x, z, off=0):
    """Point on the front (or, with a wide x, the side) of the trunk at x."""
    w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off
    s = max(-1, min(1, x / w)); return around(z, math.copysign(math.asin(abs(s) ** (1 / .88)), s), off)

ANGLES = np.linspace(0, math.tau, 40, False)
def wrap(top, bottom, off, colour, weight=trunk, rows=5, n=40):
    A = np.linspace(-math.pi, math.pi, n, False)
    outer = [[around(top(a) + (bottom(a) - top(a)) * t, a, off) for a in A] for t in np.linspace(0, 1, rows)]
    inner = [[around(top(a) + (bottom(a) - top(a)) * t, a, off - .006) for a in A] for t in np.linspace(1, 0, rows)]
    r = outer + inner; k = len(r)
    v = [p for q in r for p in q]
    add(v, [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, weight)
def cord(z, off, r, colour, weight=trunk, n=40): tube([around(z(a), a, off) for a in np.linspace(-math.pi, math.pi, n, False)], r, colour, weight, sides=5, closed=True)

loft([[around(z, a) for a in ANGLES] for z in (1.0, 1.04, 1.08, 1.12, 1.16, 1.19, 1.22, 1.245, 1.27, 1.295, 1.32, 1.34, 1.355, 1.368, 1.38)], "vest", trunk)
# shorts
loft([[around(z, a) for a in ANGLES] for z in (1.05, 1.0, .96, .92, .88, .85, .83)], "shorts", pelvis)
for s in (1, -1):
    rings = [(.90, .066, .070, .086), (.85, .077, .072, .096), (.82, .080, .076, .098), (.79, .084, .079, .097), (.775, .085, .080, .097)]
    def hoop(z, x, rx, ry, off=0): return [Vector((s * x + (rx + off) * math.cos(a), .002 + (ry + off) * math.sin(a), z)) for a in np.linspace(0, math.tau, 24, False)]
    loft([hoop(*r) for r in rings], "shorts", pelvis)
    loft([hoop(.797, .083, .079, .097, -.002), hoop(.797, .083, .079, .097, .0045), hoop(.774, .085, .080, .097, .0045), hoop(.774, .085, .080, .097, -.002)], "shorts", pelvis)
tube([front(0, z, .001) for z in np.linspace(.965, .835, 6)], .0016, "dark", pelvis, sides=4)

# corset, belts
peak = lambda a, w: math.exp(-(a / w) ** 2)
top = lambda a: 1.155 + .020 * peak(a, .42)
low = lambda a: 1.012 - .052 * peak(a, .55) - .010 * peak(abs(a) - math.pi, .6)
wrap(top, low, .0085, "brown", rows=8)
cord(top, .009, .0034, "gold"); cord(low, .009, .0036, "gold")
wrap(lambda a: 1.094, lambda a: 1.052, .0145, "dark", rows=3)
for s in (1, -1):
    tube([front(s * x, z, .0095) for x, z in ((.022, 1.168), (.030, 1.150), (.042, 1.130), (.060, 1.112), (.078, 1.100))], .0026, "gold", trunk, sides=5)
    tube([front(s * x, z, .0095) for x, z in ((.020, 1.050), (.028, 1.02), (.040, .992))], .0026, "gold", trunk, sides=5)
    p = front(s * .040, 1.073, .018); box(p, (.018, .008, .034), "gold", trunk); box(p + Vector((0, -.003, 0)), (.008, .008, .020), "dark", trunk)
box(front(0, 1.073, .018), (.040, .008, .024), "metal", trunk); box(front(0, 1.073, .021), (.028, .008, .012), "dark", trunk)

# sash: from her left collar to the right waist, a short piece tucked under it from the other side
def sash(path, wide, off):
    P = np.array(path, float); t = np.linspace(0, len(P) - 1, 18); q = np.stack([np.interp(t, range(len(P)), P[:, k]) for k in (0, 1)], 1)
    for _ in range(3): q[1:-1] = (q[:-2] + q[1:-1] * 2 + q[2:]) / 4
    d = np.gradient(q, axis=0); d /= np.linalg.norm(d, axis=1, keepdims=True); n = np.stack([-d[:, 1], d[:, 0]], 1)
    slab([[front(x + nx * wide * u, z + nz * wide * u, off) for u in np.linspace(-1, 1, 5)] for (x, z), (nx, nz) in zip(q, n)], .004, "red", trunk, edge="gold", edge_r=.0026)
sash([(-.050, 1.388), (-.034, 1.352), (-.004, 1.315)], .015, .004)
sash([(.052, 1.390), (.030, 1.345), (-.006, 1.300), (-.050, 1.262), (-.078, 1.225), (-.076, 1.165)], .020, .0075)
for i in range(2):
    c = front(-.052 - i * .012, 1.312 - i * .022, .008)
    for d in (-1, 1): ball(c + Vector((d * .012, 0, d * .005)), (.008, .004, .005), "gold", trunk, n=8, m=6)
    ball(c, (.005, .006, .005), "gold", trunk, n=8, m=6)

# collar
def neck(z, r, a, gap=0): return Vector((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
for s in (1, -1):
    slab([[neck(z - (.016 * peak(a, .35)), r, s * a) for a in np.linspace(.10, math.pi, 14)] for z, r in ((1.424, .054), (1.41, .053), (1.39, .056), (1.370, .061))], .005, "brown", trunk, edge="gold", edge_r=.0026)

# arm holes, shoulders, upper arms, straps, bracers
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s)
    def cuff(x, ry, rz, z=1.329, y=.022, n=20): return [Vector((s * x, y + ry * math.cos(a), z + rz * math.sin(a))) for a in np.linspace(0, math.tau, n, False)]
    # A trained arm: round shoulder muscle that narrows to a point on the upper arm, biceps in front, triceps behind, slim elbow.
    def muscle(x, n=24):
        y0, z0 = .022, float(np.interp(x, [.06, .085, .105, .125, .155], [1.312, 1.318, 1.322, 1.326, 1.329])); hill = lambda mid, wide: math.exp(-((x - mid) / wide) ** 2)
        ry = float(np.interp(x, [.06, .085, .105, .125, .155, .20, .26, .31, .35, .38, .43], [.044, .049, .049, .047, .042, .038, .0355, .0325, .0315, .034, .0335])); rz = ry - float(np.interp(x, [.06, .105, .155, .3], [.004, .002, .001, .001])); ring = []
        for a in np.linspace(0, math.tau, n, False):
            back, up = math.cos(a), math.sin(a)
            r = .0165 * hill(.142, .036) * (.42 + .58 * max(0, up)) + .0095 * hill(.272, .040) * max(0, -back) ** 1.3 + .0095 * hill(.252, .046) * max(0, back * .8 - up * .35) - .0028 * hill(.200, .014) * (1 - .4 * max(0, -up))
            ring.append(Vector((s * x, y0 + (ry + r) * back, z0 + (rz + r) * up)))
        return ring
    loft([muscle(x) for x in (.060, .078, .092, .105, .118, .131, .144, .157, .170, .183, .196, .209, .224, .240, .256, .272, .288, .304, .320, .336, .352, .368, .385, .43)], "skin", w, "SKIN")
    tube([Vector((s * (.104 - .020 * math.sin(a)), .024 + .060 * math.cos(a), 1.313 + .060 * math.sin(a))) for a in np.linspace(0, math.tau, 24, False)], .0045, "gold", trunk, sides=6, closed=True)
    def band(x0, x1, r0, r1, colour, trim=None, weight=w):
        loft([cuff(x0, r0 - .008, r0 - .008), cuff(x0, r0, r0), cuff((x0 + x1) / 2, (r0 + r1) / 2, (r0 + r1) / 2), cuff(x1, r1, r1), cuff(x1, r1 - .008, r1 - .008)], colour, weight)
        if trim: [tube(cuff(x, r + .0005, r + .0005), .0026, trim, weight, sides=5, closed=True) for x, r in ((x0, r0), (x1, r1))]
    band(.206, .240, .0445, .0465, "dark"); band(.217, .229, .0465, .0475, "brown")
    fore = rigid(f"J_Bip_{k}_LowerArm")
    band(.392, .420, .0405, .0410, "dark", None, fore); band(.415, .572, .0425, .0355, "brown", "gold", fore)
    band(.566, .598, .0335, .0315, "dark", None, fore)
    band(.548, .560, .0395, .0385, "dark", None, fore)
    # plate on the outer side, with a point over the elbow
    def plate(u, a):
        x = .385 + .165 * u + .030 * (abs(a) / 1.15) ** 1.3 * (1 - u); r = .0515 - .010 * u + .006 * (1 - u) ** 3
        return Vector((s * x, .022 + math.sin(a) * r, 1.329 + math.cos(a) * r))
    slab([[plate(u, a) for a in np.linspace(-1.15, 1.15, 9)] for u in np.linspace(0, 1, 7)], .004, "tan", fore, edge="gold", edge_r=.0030)

# hip armour and red panels, tassels
for s in (1, -1):
    k = "L" if s > 0 else "R"; chainp = [(s * .165, .02, .93), (s * .195, .02, .85), (s * .222, .02, .78), (s * .240, .02, .72)]
    tie = along(f"Panel_tail_{k}", chainp, "J_Bip_C_Hips")
    def side(u, z, out, half, bow=.052):
        """u from -1 (front) to 1 (back). The sheet stands off the hip more the lower it hangs."""
        t = (1.0 - z) / .30
        return Vector((s * (.142 + .098 * t + out - bow * abs(u) ** 2.2), .012 + u * half * (.90 + .22 * t), z))
    foot = lambda u: .722 + .030 * (u + 1) / 2 + .012 * abs(u) - (.020 if u < -.9 else 0)
    slab([[side(u, .955 + (foot(u) - .955) * t, 0, .100) for u in np.linspace(-1, 1, 9)] for t in np.linspace(0, 1, 9)], .004, "red", tie, edge="gold", edge_r=.0042)
    # small gold ornament in the front lower corner
    for q in range(3):
        c = side(-.62 + q * .13, .765 + (q % 2) * .016, .003, .100); ball(c, (.003, .008, .009 - q * .002), "gold", tie, n=8, m=6)
    lower = lambda u: .868 + .034 * abs(u) ** 1.4
    slab([[side(u, 1.0 + (lower(u) - 1.0) * t, .010, .104) for u in np.linspace(-1, 1, 11)] for t in np.linspace(0, 1, 7)], .005, "dark", tie, edge="gold", edge_r=.0036)
    upper = lambda u: .915 + .034 * abs(u) ** 1.4
    slab([[side(u, 1.022 + (upper(u) - 1.022) * t, .020 - .012 * (1 - t), .098) for u in np.linspace(-1, 1, 11)] for t in np.linspace(0, 1, 6)], .005, "brown", tie, edge="gold", edge_r=.0036)
    tp = [(s * .078, -.128, .955), (s * .078, -.134, .905), (s * .078, -.136, .845)]; tw = along(f"Tassel_tail_{k}", tp)
    tube([front(s * .052, 1.02, .012), Vector((s * .068, -.124, .985)), Vector((s * .078, -.128, .950))], .003, "gold", trunk, sides=5)
    ball((s * .078, -.129, .944), (.009, .009, .009), "metal", tw, n=10, m=7); ball((s * .078, -.131, .927), (.010, .010, .012), "red", tw, n=10, m=7)
    tube([(s * .078, -.131, .922), (s * .078, -.133, .905), (s * .078, -.134, .880), (s * .078, -.135, .850)], lambda t: .0085 + .0055 * t, "red", tw, sides=8)
    tube([(s * .078, -.1313, .916), (s * .078, -.1315, .910)], .0105, "gold", tw, sides=8)

# ---------------------------------------------------------------- legs: ellipses measured on the reshaped body
mw = body.matrix_world
legs = np.array([tuple(mw @ v.co) for v in body.data.vertices]); legs = legs[(legs[:, 0] > .012) & (legs[:, 2] < .82) & (np.abs(legs[:, 0]) < .2)]
skinverts = {i for p in body.data.polygons if "Body_00_SKIN" in body.data.materials[p.material_index].name for i in p.vertices}
real = np.array([tuple(mw @ body.data.vertices[i].co) for i in skinverts]); real = real[(real[:, 0] > .004) & (real[:, 2] < .80)]
def calf(z):
    q = real[np.abs(real[:, 2] - z) < .014]
    lo, hi = q.min(0), q.max(0); return (lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (hi[0] - lo[0]) / 2, (hi[1] - lo[1]) / 2
heights = np.linspace(.12, .77, 27); table = np.array([calf(z) for z in heights])
for _ in range(2): table[1:-1] = (table[:-2] + table[1:-1] * 2 + table[2:]) / 4
# strong thighs and calves
for i, z in enumerate(heights):
    more = .0065 * math.exp(-((z - .62) / .085) ** 2) + .0060 * math.exp(-((z - .325) / .055) ** 2); table[i, 2] += more; table[i, 3] += more * 1.15
def limb(s, z, a, off):
    x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4))
    return Vector((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))       # a = 0 is the front, positive to the outside

for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); shin = rigid(f"J_Bip_{k}_LowerLeg")
    A = np.linspace(-math.pi, math.pi, 24, False)
    def sock(z0, z1, off, colour, rows=3, weight=w, trim=None, lift=lambda a: 0):
        zs = np.linspace(z0, z1, rows)
        loft([[limb(s, z0 + lift(a), a, off - .007) for a in A]] + [[limb(s, z + lift(a) * (1 - i / (rows - 1)), a, off) for a in A] for i, z in enumerate(zs)] + [[limb(s, z1, a, off - .007) for a in A]], colour, weight)
        if trim: tube([limb(s, z0 + lift(a), a, off) for a in A], .0028, trim, weight, sides=5, closed=True)
    sock(.718, .628, .0075, "wrap", 7)
    for z0, z1, t in ((.700, .650, 0), (.650, .700, 0), (.640, .672, 1.5)):
        tube([limb(s, z0 + (z1 - z0) * (.5 - .5 * math.cos(a + t)), a, .0085) for a in A], .0024, "dark", w, sides=5, closed=True)
    sock(.392, .10, .0085, "boot", 9, shin)
    sock(.394, .372, .0125, "dark", 3, shin)
    # greave: long plate on the front, a pointed one above it
    def shield(z0, z1, half, off, colour, tip, narrow=1.0, rows=8):
        grid = [[limb(s, (z0 + tip * (1 - (abs(u)) ** 1.2)) * (1 - t) + z1 * t, u * half * (1 + (narrow - 1) * t), off) for u in np.linspace(-1, 1, 9)] for t in np.linspace(0, 1, rows)]
        slab(grid, .004, colour, shin, edge="gold", edge_r=.0030)
    shield(.335, .175, .95, .0135, "tan", .0, .72)
    shield(.372, .335, 1.0, .0205, "tan", .045, 1.0, 5)
    for z, off in ((.345, .0165), (.168, .0150)):
        sock(z + .012, z - .012, off, "dark", 3, shin)
        for a in (-2.4, -1.7, -1.0, 1.0, 1.7, 2.4): ball(limb(s, z, a, off + .001), (.0045,) * 3, "gold", shin, n=6, m=5)
    # shoe
    X = float(np.interp(.12, heights, table[:, 0])); fw = lambda p: (lambda t: {f"J_Bip_{k}_Foot": 1 - t, f"J_Bip_{k}_ToeBase": t})(step(-.045, -.085, p[1]))
    def ring(y, half, z0, z1, n=18):
        c, h = (z0 + z1) / 2, (z1 - z0) / 2
        return [Vector((s * X + math.copysign(abs(math.cos(a)) ** .75, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .75, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.082, .022, .060, .120), (.076, .034, .052, .150), (.050, .041, .050, .172), (.015, .042, .046, .168), (-.018, .042, .040, .142), (-.050, .044, .032, .112), (-.085, .046, .026, .094), (-.118, .042, .024, .080), (-.140, .031, .024, .066), (-.150, .016, .028, .052)]
    def at(y, grow=0):
        ys = [-r[0] for r in shoe]; r = [float(np.interp(-y, ys, [q[k2] for q in shoe])) for k2 in (1, 2, 3)]
        return ring(y, r[0] + grow, r[1] - grow * .5, r[2] + grow)
    loft([ring(*r) for r in shoe], "boot", fw)
    loft([at(-.104, -.004), at(-.104, .003), at(-.120, .003), at(-.138, .003), at(-.150, .003), at(-.153, .001)], "brown", fw)               # toe cap
    loft([at(-.034, -.004), at(-.034, .0045), at(-.062, .0045), at(-.062, -.004)], "tan", fw)                                                  # strap
    loft([at(.050, -.004), at(.050, .003), at(.070, .003), at(.080, .003), at(.083, .001)], "brown", fw)                                       # heel cap
    def sole(ys, z0, z1, colour):
        o = [(y, .004 + float(np.interp(-y, [-r[0] for r in shoe], [r[1] for r in shoe]))) for y in ys]
        path = [(s * X + h, y) for y, h in o] + [(s * X - h, y) for y, h in reversed(o)]
        loft([[Vector((x, y, z)) for x, y in path] for z in (z0, (z0 + z1) / 2, z1)], colour, fw)
    sole((-.154, -.146, -.130, -.10, -.07, -.04, -.015), 0, .031, "sole")
    sole((-.03, 0, .03, .06), .034, .054, "sole"); sole((.022, .045, .070, .084), 0, .060, "sole")

# ---------------------------------------------------------------- hair
def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=None, n=14):
    """A strand: flat towards the head, pointed at the end. Points are smoothed."""
    q = eased(points, n)
    shape = shape or (lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .45) / .55) ** 1.5)); rings = []
    for i in range(n):
        u = i / (n - 1); p = Vector(q[i]); d = Vector(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized()
        out = p - (centre or MID); out = (out - d * out.dot(d)).normalized(); a = d.cross(out); r = max(.0008, wide * shape(u))
        rings.append([p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, 8, False)])
    loft(rings, colour, weight, "HAIR")

# cap: hair combed back to the bun; hairline high in front, above the ear at the side, low in the neck
def line(az):
    a = abs(math.degrees(az)); return math.radians(float(np.interp(a, [0, 40, 70, 95, 120, 180], [38, 34, 16, 14, -30, -47])))
N = 48; A = np.linspace(-math.pi, math.pi, N, False)
def comb(az, t): return .004 * abs(math.sin(az * 8)) * (1 - t)
rings = [[skull(az, line(az) + (math.radians(84) - line(az)) * t, comb(az, t)) for az in A] for t in np.linspace(0, 1, 12)]
loft([[skull(az, line(az), -.016) for az in A]] + rings, "hair", HEADW, "HAIR")
BUN = Vector((0, .142, 1.671)); TIGHT = .84                            # low at the back of the head, or the head looks too long
for az in (-2.6, -1.9, -1.2, 1.2, 1.9, 2.6):                          # drawn lines from the hairline to the bun
    a = skull(az, line(az) + .05, .003); pts = []
    for t in np.linspace(0, .86, 9):
        d = (a.lerp(BUN, t) - MID).normalized(); el, z2 = math.asin(max(-1, min(1, d.z))), math.atan2(d.x, -d.y); pts.append(skull(z2, el, .0045))
    tube(pts, lambda t: .0024 * (1 - t) + .0006, "deep", HEADW, "HAIR", 4)

BUNW = rigid("Hair_bun_0")
# bun: ball with three twisted strands around it, small loose tip
ball(BUN, (.062 * TIGHT, .060 * TIGHT, .060 * TIGHT), "hair", BUNW, "HAIR", n=18, m=12)
for i in range(4):                                    # a coil that winds up from the root, seen from the side as slanting bands
    turn = Matrix.Rotation(.35, 3, "X") @ Matrix.Rotation(.45 * (-1) ** i, 3, "Y"); h = (-.034, -.008, .018, .040)[i]; r = (.050, .056, .050, .032)[i]
    tube([BUN + turn @ Vector((math.cos(a) * r, math.sin(a) * r, h)) * TIGHT for a in np.linspace(0, math.tau, 24, False)], .0155 * TIGHT, ("mid", "hair", "mid", "hair")[i], BUNW, "HAIR", 8, True)
tube([BUN + Vector((math.cos(a) * .050, -.010 + math.sin(a) * .050, -.044 + .004 * math.sin(3 * a))) * TIGHT for a in np.linspace(0, math.tau, 20, False)], .010, "deep", BUNW, "HAIR", 6, True)
lock([BUN + Vector((-.030, -.01, .030)) * TIGHT, BUN + Vector((-.066, -.012, .020)) * TIGHT, BUN + Vector((-.076, -.014, .050)) * TIGHT], .009, weight=BUNW, centre=BUN)
lock([BUN + Vector((.030, .01, .010)) * TIGHT, BUN + Vector((.066, .008, .006)) * TIGHT, BUN + Vector((.074, .006, .034)) * TIGHT], .008, weight=BUNW, centre=BUN)

# fringe, side strands and flicks
for name, _, points, wide, colour in LOOSE: lock(points, wide, colour, weight=along(name, CHAINS[name]))
for i in (0, 3, 4):                                    # few drawn lines, or the head turns dark from afar
    name = f"Hair_lock_front{i}"
    tube([fringe(i, t, .012 + (.016 if i == 0 else .012) * math.sin(t * math.pi) ** .8 + FRINGE[i][3] * .30) for t in np.linspace(.12, .62, 7)], .0011, "deep", along(name, CHAINS[name]), "HAIR", 4)

# braid: two rows of lobes leaning into each other
tied = along("Hair_tail", BRAID)
zz = [-p[2] for p in BRAID]
def mid(z): return Vector((0, float(np.interp(-z, zz, [p[1] for p in BRAID])), z))
lock([BUN + Vector((0, .020, -.030)), Vector((0, .158, 1.650)), Vector((0, .180, 1.590)), Vector((0, .196, 1.545))], .046, thick=.55, weight=tied, centre=Vector((0, 0, 1.6)), shape=lambda u: .75 + .25 * math.sin(u * math.pi))
count = 7
for i in range(count * 2):
    t = i / (count * 2 - 1); z = 1.585 - t * .420; s = 1 if i % 2 else -1; wide = .064 - .022 * t; c = mid(z)
    lean = (mid(z - .02) - mid(z + .02)).normalized(); tilt = Matrix.Rotation(math.atan2(lean.y, -lean.z), 3, "X") @ Matrix.Rotation(s * .55, 3, "Y")
    # A drop: thick at the outer upper end, thin where it slips under the next one in the middle.
    axis = tilt @ Vector((0, 0, 1)); half = .060 - .014 * t; start, stop = c + Vector((s * wide * .42, 0, 0)) + axis * half, c + Vector((s * wide * .42, 0, 0)) - axis * half
    tube([start.lerp(stop, u) + Vector((s * .010 * math.sin(u * math.pi), 0, 0)) for u in np.linspace(0, 1, 11)], lambda u: wide * .60 * math.sin(math.pi * min(1, .06 + u * .92)) ** .75 + .001, "hair" if s > 0 else "mid", tied, "HAIR", 10)
end = mid(1.130)
tube([mid(1.145), end, mid(1.112)], .023, "dark", tied, "CLOTH", 10); tube([mid(1.133), mid(1.126)], .0255, "gold", tied, "CLOTH", 10)
for x, dz, wide, colour in ((0, 0, .030, "hair"), (-.020, .035, .020, "hair"), (.020, .045, .020, "deep")):
    lock([mid(1.115), mid(1.06) + Vector((x * 1.1, 0, 0)), mid(.99) + Vector((x * 1.3, .004, 0)), mid(.925) + Vector((x * .3, .012, dz))], wide, colour, .6, tied, Vector((0, 0, 1.0)), lambda u: math.sin(min(1, .25 + u * 1.2) * math.pi / 2) * (1 - max(0, (u - .4) / .6) ** 1.6))

# ---------------------------------------------------------------- put together
im = picture()
def material(kind):
    m = bpy.data.materials.new(f"N00_Red_{kind}"); m.use_nodes = True
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = im
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); m.node_tree.links.new(t.outputs[0], b.inputs[0]); m.node_tree.nodes.active = t
    return m

KINDS = ["SKIN", "CLOTH", "HAIR"]; mats = {k: material(k) for k in KINDS}

# of the old body only neck, forearms with hands, legs down into the boots and the scalp stay
old = [m.name if m else "" for m in body.data.materials]
bm = bmesh.new(); bm.from_mesh(body.data); uv = bm.loops.layers.uv.active
for k in KINDS: body.data.materials.append(mats[k])
gone = []
for f in bm.faces:
    c, name = mw @ f.calc_center_median(), old[f.material_index]
    if "HairBack" in name: kind, colour = "HAIR", "hair"
    elif "Body_00_SKIN" in name and (c.z < .815 and c.z > .30 or c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .40): kind, colour = "SKIN", "skin" if c.z > .712 else "stocking"
    else: gone.append(f); continue
    if colour == "stocking": kind = "CLOTH"
    f.material_index = len(old) + KINDS.index(kind)
    for l in f.loops: l[uv].uv = spot(colour, mw @ l.vert.co)
bmesh.ops.delete(bm, geom=gone, context="FACES"); bm.to_mesh(body.data); bm.free()

mesh = bpy.data.meshes.new("Added"); mesh.from_pydata(V, [], F); layer = mesh.uv_layers.new(name=body.data.uv_layers.active.name)
for k in KINDS: mesh.materials.append(mats[k])
for p, colour, kind, smooth in zip(mesh.polygons, C, K, S):
    p.material_index = KINDS.index(kind); p.use_smooth = smooth
    for l in p.loop_indices: layer.data[l].uv = spot(colour, V[mesh.loops[l].vertex_index])
bm = bmesh.new(); bm.from_mesh(mesh); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
open_edges = sum(1 for e in bm.edges if len(e.link_faces) != 2); bm.to_mesh(mesh); bm.free()
extra = bpy.data.objects.new("Added", mesh); bpy.context.scene.collection.objects.link(extra); extra.matrix_world = Matrix.Identity(4)
groups = {}
for i, w in enumerate(W):
    best = sorted(((v, n) for n, v in w.items() if v > .001), reverse=True)[:4]; total = sum(v for v, _ in best)
    for v, n in best: groups.setdefault(n, {}).setdefault(round(v / total, 4), []).append(i)
known = {b.name for b in rig.data.bones}
for n, sets in groups.items():
    if n not in known: raise SystemExit(f"no bone {n}")
    g = extra.vertex_groups.new(name=n)
    for v, ids in sets.items(): g.add(ids, v, "REPLACE")
bpy.ops.object.select_all(action="DESELECT"); extra.select_set(True); body.select_set(True); bpy.context.view_layer.objects.active = body
bpy.ops.object.join()
for i in range(len(body.data.materials) - 1, -1, -1):
    if not any(p.material_index == i for p in body.data.polygons): body.data.materials.pop(index=i)
for g in [g for g in body.vertex_groups if g.name not in known]: body.vertex_groups.remove(g)
print("RED", len(body.data.polygons), "faces, open edges", open_edges, "materials", [m.name for m in body.data.materials])

# eyes: red-brown like in the sheet
lines = [l for l in open(os.path.join(folder, "materials.txt"), encoding="utf-8").read().split("\n") if "_Face" in l or "_Eye" in l]
for l in lines:
    if "EyeIris" in l:
        path = os.path.join(folder, l.split("=")[1]); e = bpy.data.images.load(path); a = np.empty(len(e.pixels), np.float32); e.pixels.foreach_get(a); a = a.reshape(-1, 4)
        g = (a[:, :3] @ [.3, .55, .15])[:, None]; a[:, :3] = np.clip(np.where(g < .55, np.array([.62, .16, .13]) * g / .55 + .03, np.array([.62, .16, .13]) + (g - .55) / .45 * np.array([.36, .45, .36])), 0, 1)
        e.pixels.foreach_set(a.ravel()); e.filepath_raw = path; e.file_format = "PNG"; e.save()
keep = {l.split("=")[1] for l in lines} | {"palette.png"}
for f in os.listdir(folder):
    if f.startswith("picture") and f.endswith(".png") and f not in keep: os.remove(os.path.join(folder, f))         # written by vrm2fbx a moment ago
with open(os.path.join(folder, "materials.txt"), "w", encoding="utf-8") as f: f.write("\n".join(lines + [f"N00_Red_{k}=palette.png" for k in KINDS]))
bpy.ops.export_scene.fbx(filepath=os.path.join(folder, "Hero.fbx"), object_types={"ARMATURE", "MESH"}, add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False,
                         mesh_smooth_type="OFF", path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)

# ---------------------------------------------------------------- pictures to compare with the sheet, same frame as Design/ref crops
if review:
    os.makedirs(review, exist_ok=True); sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "TEXTURE"; sh.show_object_outline = True; sh.show_cavity = True; sh.cavity_type = "SCREEN"; sh.curvature_valley_factor = 2
    sc.view_settings.view_transform = "Standard"; sc.render.film_transparent = True; sc.render.resolution_x, sc.render.resolution_y = 940, 1290
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.type = "ORTHO"; cam.data.ortho_scale = 1290 * .001439; sc.collection.objects.link(cam); sc.camera = cam
    for name, d in (("front", (0, -1, 0)), ("left", (1, 0, 0)), ("back", (0, 1, 0)), ("quarter", (-.6, -.75, .1))):
        d = Vector(d).normalized(); cam.location = Vector((0, 0, (1270 - 645) * .001439)) + d * 5; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = os.path.join(review, name + ".png"); bpy.ops.render.render(write_still=True)
