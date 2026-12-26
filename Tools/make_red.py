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

def round_face():
    """The shape key "Round": the short, round face of the chibi in the fight (Fighter.cs switches it on). The outline below the eyes goes towards half a circle."""
    m, back = face.matrix_world.copy(), face.matrix_world.inverted(); base = face.data.shape_keys.key_blocks[0]; at = [m @ k.co for k in base.data]
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(min(1, max(0, (x - a) / (b - a))))
    middle, chin = 1.530, min(p.z for p in at); wide = max(abs(p.x) for p in at if abs(p.z - middle) < .012); rows = np.linspace(chin, middle, 24)
    now = np.array([max([abs(p.x) for p in at if abs(p.z - z) < .006] or [.01]) for z in rows]); low = chin + .010
    want = np.array([wide * 1.03 * math.sqrt(max(.02, 1 - ((middle - z) / (middle - chin + .004)) ** 2)) for z in rows]); grow = np.clip(want / now, 1, 1.9)
    for _ in range(3): grow[1:-1] = (grow[:-2] + 2 * grow[1:-1] + grow[2:]) / 4
    print("ROUND chin", round(chin, 3), "half width", round(wide, 3), [round(float(x), 2) for x in grow[::4]])
    key = face.shape_key_add(name="Round", from_mix=False)
    for i, p in enumerate(at):
        if p.z >= middle: continue
        # mouth and nose keep their size, only cheeks and jaw fill up
        g = 1 + (float(np.interp(p.z, rows, grow)) - 1) * .85 * ease(.012, .040, abs(p.x)); up = (middle - p.z) * .10
        key.data[i].co = back @ Vector((p.x * g, p.y, p.z + up))
round_face()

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
# Helpers that keep the flesh of a joint: each stands in the joint and Assets/Game/Joints.cs turns it only half as far as the limb.
for k in "LR":
    for name, parent, at in ((f"Fix_{k}_Deltoid", f"J_Bip_{k}_Shoulder", "UpperArm"), (f"Fix_{k}_ArmTop", f"J_Bip_{k}_UpperArm", "UpperArm"), (f"Fix_{k}_Elbow", f"J_Bip_{k}_UpperArm", "LowerArm"),
                             (f"Fix_{k}_Hip", "J_Bip_C_Hips", "UpperLeg"), (f"Fix_{k}_Knee", f"J_Bip_{k}_UpperLeg", "LowerLeg")):
        like = bones[f"J_Bip_{k}_{at}"]; b = bones.new(name); b.head = like.head; b.tail = like.tail; b.roll = like.roll; b.parent = bones[parent]
JOINT = {b.name: m @ b.head for b in bones}
print("JOINTS", {n: tuple(round(c, 3) for c in JOINT[f"J_Bip_L_{n}"]) for n in ("Shoulder", "UpperArm", "LowerArm", "Hand", "UpperLeg", "LowerLeg", "Foot")})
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
    arm = .85 * step(.070, .125, abs(p[0])) * step(1.20, 1.30, z)
    if arm > 0:
        w = {n: v * (1 - arm) for n, v in w.items()}; w[f"J_Bip_{k}_Shoulder"] = arm * .62; w[f"Fix_{k}_Deltoid"] = arm * .38
    return w

def pelvis(p):
    left = step(-.03, .03, p[0]); half = step(.94, .86, p[2]); leg = step(.86, .785, p[2]); w = {n: v * (1 - half) for n, v in trunk(p).items()}
    for k, v in (("L", left), ("R", 1 - left)): w[f"Fix_{k}_Hip"] = v * half * (1 - leg); w[f"J_Bip_{k}_UpperLeg"] = v * half * leg
    return w

def between(places, x):
    """places: (bone, spot). Each point follows the two bones it lies between."""
    for (a, xa), (b, xb) in zip(places, places[1:]):
        if x < xb: t = step(xa, xb, x); return {a: 1} if a == b else {a: 1 - t, b: t}
    return {places[-1][0]: 1}

def arm(s):
    k = "L" if s > 0 else "R"
    def f(p):
        a, e = abs(JOINT[f"J_Bip_{k}_UpperArm"].x), abs(JOINT[f"J_Bip_{k}_LowerArm"].x)
        return between([(f"J_Bip_{k}_Shoulder", a - .040), (f"Fix_{k}_Deltoid", a + .012), (f"Fix_{k}_ArmTop", a + .075), (f"J_Bip_{k}_UpperArm", e - .060), (f"Fix_{k}_Elbow", e), (f"J_Bip_{k}_LowerArm", e + .045)], abs(p[0]))
    return f

def leg(s):
    k = "L" if s > 0 else "R"
    def f(p):
        foot = step(.15, .09, p[2]); toe = step(-.05, -.09, p[1]) * foot; n = JOINT[f"J_Bip_{k}_LowerLeg"].z
        w = between([(f"Fix_{k}_Hip", -.86), (f"J_Bip_{k}_UpperLeg", -.785), (f"J_Bip_{k}_UpperLeg", -n - .065), (f"Fix_{k}_Knee", -n), (f"J_Bip_{k}_LowerLeg", -n + .055)], -p[2])
        w = {b: v * (1 - foot) for b, v in w.items()}; w[f"J_Bip_{k}_Foot"] = foot - toe; w[f"J_Bip_{k}_ToeBase"] = toe
        return w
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
    vs = [tuple(float(c) for c in v) for v in verts]
    if LOW and np.ptp(np.array(vs), axis=0).max() < .042: return
    n = len(V)
    V.extend(vs); W.extend(weight(v) for v in vs)
    for f in faces: F.append([n + i for i in f]); C.append(colour); K.append(kind); S.append(smooth)

def fewer(q): return q if len(q) < 7 else list(q[:-1:2]) + [q[-1]]

def loft(rings, colour, weight, kind="CLOTH"):
    if LOW:
        rings = fewer(rings)
        if len(rings[0]) >= 8:                          # fewer corners, a little further out, so nothing below looks through
            rings = [[m + (Vector(q) - m) * 1.03 for q in r[::2]] for r in rings for m in [sum((Vector(q) for q in r), Vector()) / len(r)]]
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
    if LOW and not callable(r):
        if r < .0029: return
        r, sides = r * (1.25 if r < .006 else 1), min(sides, 6)
        if r < .006: sides = 4
    if closed:
        if LOW and len(points) > 22: points = points[::2]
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
    if LOW: grid = fewer([fewer(r) for r in grid])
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

# legs: ellipses measured on the reshaped body, before it is taken apart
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

PARTS = compile(open(os.path.join(here, "red_parts.py"), encoding="utf-8").read(), "red_parts.py", "exec")
def dress(low):
    """All parts of one body. The simple one for fights has half the corners and none of the small things (buttons, studs, thin cords, drawn hairs)."""
    global LOW, V, F, C, K, W, S
    LOW, V, F, C, K, W, S = low, [], [], [], [], [], []; exec(PARTS, globals())
LOW = False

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
# the legs that stay follow the same helpers as the clothes over them
for v in body.data.vertices:
    p = mw @ v.co
    if p.z > .83 or p.z < .28 or abs(p.x) > .3: continue
    for g in list(v.groups): body.vertex_groups[g.group].remove([v.index])
    for name, x in leg(p.x)(p).items():
        if x > .001: (body.vertex_groups.get(name) or body.vertex_groups.new(name=name)).add([v.index], x, "REPLACE")

def stout(one):
    """The body for the fight is a chibi one. Joints.cs makes its limbs much shorter, all sizes alike, so here they get thicker around their bones to stay round; the chest gets narrower."""
    lines = {}
    for k in "LR":
        J = lambda n: JOINT[f"J_Bip_{k}_{n}"]
        for names, a, b, f in ((("J_Bip_{}_UpperArm", "Fix_{}_ArmTop"), "UpperArm", "LowerArm", 1.42), (("Fix_{}_Deltoid",), "UpperArm", "LowerArm", 1.30), (("Fix_{}_Elbow",), "UpperArm", "LowerArm", 1.38), (("J_Bip_{}_LowerArm",), "LowerArm", "Hand", 1.30),
                               (("J_Bip_{}_UpperLeg",), "UpperLeg", "LowerLeg", 1.50), (("Fix_{}_Hip",), "UpperLeg", "LowerLeg", 1.34), (("Fix_{}_Knee",), "LowerLeg", "Foot", 1.28), (("J_Bip_{}_LowerLeg",), "LowerLeg", "Foot", 1.50)):
            for n in names: lines[n.format(k)] = (J(a), (J(b) - J(a)).normalized(), f)
    names = [g.name for g in one.vertex_groups]; w2, back = one.matrix_world.copy(), one.matrix_world.inverted()
    for v in one.data.vertices:
        p = w2 @ v.co; q = Vector(); total = 0
        for g in v.groups:
            n = names[g.group]; total += g.weight
            if n in lines: a, d, f = lines[n]; on = a + d * (p - a).dot(d); q += (on + (p - on) * f) * g.weight
            elif n == "J_Bip_C_Spine": q += Vector((p.x * .95, p.y * .98, p.z)) * g.weight          # the waist stays slim between fuller hips and chest
            elif n in ("J_Bip_C_Chest", "J_Bip_C_UpperChest"): q += Vector((p.x * 1.08, p.y * 1.14, p.z)) * g.weight
            elif n == "J_Bip_C_Hips": q += Vector((p.x * 1.14, p.y * 1.10, p.z)) * g.weight
            else: q += p * g.weight
        if total > 0: v.co = back @ (q / total)

def finish(one, name, low):
    dress(low)
    mesh = bpy.data.meshes.new("Added"); mesh.from_pydata(V, [], F); layer = mesh.uv_layers.new(name=one.data.uv_layers.active.name)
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
    bpy.ops.object.select_all(action="DESELECT"); extra.select_set(True); one.select_set(True); bpy.context.view_layer.objects.active = one
    bpy.ops.object.join()
    for i in range(len(one.data.materials) - 1, -1, -1):
        if not any(p.material_index == i for p in one.data.polygons): one.data.materials.pop(index=i)
    for g in [g for g in one.vertex_groups if g.name not in known]: one.vertex_groups.remove(g)
    if low: stout(one)
    print("RED", name, len(one.data.polygons), "faces, open edges", open_edges, "materials", [m.name for m in one.data.materials])
    one.name = one.data.name = name
simple = body.copy(); simple.data = body.data.copy(); bpy.context.scene.collection.objects.link(simple)
finish(body, "Full", False); finish(simple, "Body", True)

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
    body.hide_render = SHOW_LOW = "--low" in args; simple.hide_render = not SHOW_LOW
    os.makedirs(review, exist_ok=True); sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "TEXTURE"; sh.show_object_outline = True; sh.show_cavity = True; sh.cavity_type = "SCREEN"; sh.curvature_valley_factor = 2
    sc.view_settings.view_transform = "Standard"; sc.render.film_transparent = True; sc.render.resolution_x, sc.render.resolution_y = 940, 1290
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.type = "ORTHO"; cam.data.ortho_scale = 1290 * .001439; sc.collection.objects.link(cam); sc.camera = cam
    for name, d in (("front", (0, -1, 0)), ("left", (1, 0, 0)), ("back", (0, 1, 0)), ("quarter", (-.6, -.75, .1))):
        d = Vector(d).normalized(); cam.location = Vector((0, 0, (1270 - 645) * .001439)) + d * 5; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = os.path.join(review, name + ".png"); bpy.ops.render.render(write_still=True)
