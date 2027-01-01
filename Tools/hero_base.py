"""What the builders of the heroes share (make_red.py, make_celeste.py): import of our own VRoid hero, body and face in our proportions, skeleton with helper bones, weights, shapes, the chibi build of the fight, painted light, export and pictures.
Each builder runs this file in its own space with exec, then calls skeleton(), parts(), cut(), fight_build(), both(), save(), show() in this order. Its colours stand in COLOURS and NAMES; it may put its own tones() and seen() in place of the ones here, name more materials in OWN_KINDS, set MARK before, and add its bones to SIZES before fight_build().
Metres, Z up, she looks to -Y, her left is +X."""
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
    """The owner's choice of 27 December 2026 ("B1 a"): below the eyes the outline is a circle with a small soft chin, no sharp cheek. Goes into the face itself and into every expression, the same in both builds."""
    m, back = face.matrix_world.copy(), face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks; at = [m @ k.co for k in keys[0].data]
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(min(1, max(0, (x - a) / (b - a))))
    MIDDLE, HALF, FULL, SOFT, LONG, DOWN, OUT = 1.532, .101, 1.97, 1.84, 1.075, .0060, .002             # widest height, half width, fullness of the cheeks, roundness, length of the lower face, chin down and forward
    chin = min(p.z for p in at); skin = [p for p in face.data.polygons if "_Face_00_SKIN" in face.data.materials[p.material_index].name]
    # corners that lie on each other count as one, so that no seam opens
    one, spots, own = {}, [], {}
    for i in sorted({i for p in skin for i in p.vertices}):
        k = tuple(round(c, 5) for c in at[i])
        if k not in one: one[k] = len(spots); spots.append(at[i])
        own[i] = one[k]
    count = {}
    for p in skin:
        for a, b in p.edge_keys:
            e = tuple(sorted((own[a], own[b])))
            if e[0] != e[1]: count[e] = count.get(e, 0) + 1
    near = [[] for _ in spots]
    for a, b in count: near[a].append(b); near[b].append(a)
    rim = {i for e, n in count.items() if n == 1 for i in e}
    ear = lambda p: ease(.0, .02, p.y) * ease(.092, .104, abs(p.x))
    rows = np.arange(chin + .0005, 1.566, .002)
    def outline(q):
        """Half width of the face at every height, cut through its edges."""
        wide = np.full(len(rows), .004)
        for a, b in count:
            u, v = sorted((q[a], q[b]), key=lambda p: p.z)
            if max(u.y, v.y) > .01 or v.z - u.z < 1e-6: continue
            for n in np.nonzero((rows >= u.z) & (rows <= v.z))[0]: wide[n] = max(wide[n], abs(u.lerp(v, (rows[n] - u.z) / (v.z - u.z)).x))
        return wide
    def widen(p, wide):
        now = float(np.interp(p.z, rows, wide)); t = min(1, max(0, (MIDDLE - p.z) / (MIDDLE - chin))); want = max(.004, HALF * (1 - t ** FULL) ** (1 / SOFT))
        return 1 + (want / now - 1) * ease(1.535, 1.518, p.z) * ease(.10, .95, abs(p.x) / now)
    bump = lambda x, middle, wide: math.exp(-((x - middle) / wide) ** 2)
    def fuller(p, q):
        """What the outline from the front cannot say (owner, 27 December 2026: rounder from the side, no snout from above). p: the place in the source, q: the shaped one."""
        s = 1 if p.x > 0 else -1; x = abs(p.x); front = ease(.0, -.03, p.y); free = 1 - ear(p)
        cheek = (.0060 * bump(x, .056, .026) * bump(p.z, 1.490, .026) + .0016 * bump(x, .038, .024) * bump(p.z, 1.464, .018)) * front * ease(1.520, 1.506, p.z)                                      # soft cheeks beside and below the nose
        jaw = .0060 * bump(p.y, -.034, .046) * ease(1.495, 1.455, p.z) * ease(.0, .040, x) * free                                        # the line from the ear to the chin hangs in a bow
        line = -.0815 - .0070 * ease(1.448, 1.515, p.z)                                                                                     # a soft line from the chin to the bridge of the nose; what stands before it goes back by half
        snout = max(0, line - p.y) * .52 * ease(.046, .016, x) * ease(1.445, 1.458, p.z) * ease(1.530, 1.512, p.z)
        rise = .0042 * ease(.050, .022, x) * ease(1.503, 1.476, p.z) * ease(1.446, 1.466, p.z) * ease(-.03, -.06, p.y)                      # the mouth lies nearer to the nose
        return q + Vector((s * cheek * .62, -cheek * .78 + snout, rise - jaw))
    first = outline(spots)
    def shaped(p):
        if p.z > 1.545: return p.copy()
        e = ear(p); g = 1 + (widen(p, first) - 1) * (1 - e * ease(1.47, 1.485, p.z)); d = max(0, MIDDLE - p.z)
        c = math.exp(-(p.x / .024) ** 2) * ease(1.468, 1.448, p.z) * ease(.0, -.05, p.y)
        return fuller(p, Vector((p.x * g, p.y - OUT * c, p.z - d * (LONG - 1) * (1 - e) + e * .35 * d - DOWN * c)))
    way = [shaped(p) - p for p in at]; new = [shaped(p) for p in spots]
    # the few large faces of cheek and jaw made corners: the surface itself is smoothed there, mouth, nose, eyes and ears stay
    soft = [0 if i in rim else ease(.034, .052, abs(p.x)) * ease(1.522, 1.506, p.z) * (1 - ear(p)) for i, p in enumerate(spots)]
    for i in range(24):
        new = [q if not s else q + (sum((new[j] for j in near[n]), Vector()) / len(near[n]) - q) * (.55 if i % 2 == 0 else -.45) * s for n, (q, s) in enumerate(zip(new, soft))]
    # the closed lips stood open by a hair and showed the teeth as a white line: both edges meet, of the skin and of the inside
    lips = [n for n in rim if abs(spots[n].x) < .022 and spots[n].y < -.085 and 1.45 < spots[n].z < 1.50]; mid = sum(spots[n].z for n in lips) / len(lips); up = [n for n in lips if spots[n].z > mid]; low = [n for n in lips if n not in up]
    print("LIPS", len(up), len(low), "open by", round(max(spots[n].z for n in up) - min(spots[n].z for n in low), 5))
    to = {n: min(low if n in up else up, key=lambda j: abs(spots[j].x - spots[n].x)) for n in lips}; met = {n: (new[n] + new[to[n]]) / 2 for n in lips}
    for n in lips: new[n] = met[min(n, to[n])] if to[to[n]] == n else met[n]
    for i, n in own.items(): way[i] = new[n] - at[i]
    for i, p in enumerate(at):
        n = one.get(tuple(round(c, 5) for c in p))
        if n in to: way[i] = new[n] - p
    turn = back.to_3x3()
    for k in keys:
        for q, d in zip(k.data, way): q.co += turn @ d
    for v, k in zip(face.data.vertices, keys[0].data): v.co = k.co
    print("ROUND chin", round(min(q.z for q in new), 4), "half width", round(float(outline(new).max()), 4))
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


def chain(name, parent, points):
    up = parent
    for i, p in enumerate(points[:-1]):
        b = bones.new(f"{name}_{i}"); b.head = back @ Vector(p); b.tail = back @ Vector(points[i + 1]); b.parent = bones[up]; up = b.name
    b = bones.new(f"{name}_end"); b.head = back @ Vector(points[-1]); b.tail = b.head + (bones[up].tail - bones[up].head) * .3; b.parent = bones[up]

def skeleton(grow):
    """Bones in the new proportions. grow() adds the chains of this hero, with chain()."""
    global m, back, bones, JOINT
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

    grow()
    # Helpers that keep the flesh of a joint: each stands in the joint and Assets/Game/Joints.cs turns it only half as far as the limb.
    for k in "LR":
        for name, parent, at in ((f"Fix_{k}_Deltoid", f"J_Bip_{k}_Shoulder", "UpperArm"), (f"Fix_{k}_ArmTop", f"J_Bip_{k}_UpperArm", "UpperArm"), (f"Fix_{k}_Elbow", f"J_Bip_{k}_UpperArm", "LowerArm"),
                                 (f"Fix_{k}_Hip", "J_Bip_C_Hips", "UpperLeg"), (f"Fix_{k}_Knee", f"J_Bip_{k}_UpperLeg", "LowerLeg")):
            like = bones[f"J_Bip_{k}_{at}"]; b = bones.new(name); b.head = like.head; b.tail = like.tail; b.roll = like.roll; b.parent = bones[parent]
    rig_bones()
    JOINT = {b.name: m @ b.head for b in bones}
    print("JOINTS", {n: tuple(round(c, 3) for c in JOINT[f"J_Bip_L_{n}"]) for n in ("Shoulder", "UpperArm", "LowerArm", "Hand", "UpperLeg", "LowerLeg", "Foot")})
    bpy.ops.object.mode_set(mode="OBJECT")

# ---------------------------------------------------------------- colours
MARK = globals().get("MARK", "Red")                    # middle of the material names
def tones(name, base):
    """Shadow and light of a colour of the palette."""
    dark = base * ((.80, .58, .56) if name == "skin" else (.62, .30, .42) if name in ("hair", "mid", "deep", "red") else (.50, .43, .54))
    return dark, np.clip(base * (1.02, 1.03, 1.02) if name == "skin" else base * (1.22, 1.20, 1.12) + (.03, .02, .0), 0, 1)

def picture():
    """Every colour is a field that runs from its shadow (below) over the plain colour to its light (above); paint() chooses the height."""
    size, cell = 512, 128; a = np.ones((size, size, 4), np.float32); up = np.linspace(-.04, 1.04, cell)
    for i, (name, c) in enumerate(COLOURS.items()):
        x, y = i % 4 * cell, i // 4 * cell; base = np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
        dark, light = tones(name, base)
        for ch in range(3): a[y:y + cell, x:x + cell, ch] = np.interp(up, [0, .46, .60, 1], [dark[ch], base[ch], base[ch], light[ch]])[:, None]
    im = bpy.data.images.new("palette", size, size); im.pixels.foreach_set(a.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save()
    return im

def spot(colour, p, light=.6):
    """Place in the palette. Sideways it wanders inside the field, so the dark enemies get cracks; its height is the painted light."""
    i = NAMES.index(colour)
    return ((i % 4 + .5 + .33 * math.sin(p[0] * 9 + p[1] * 7 + p[2] * 8)) / 4, (i // 4 + .08 + .84 * light) / 4)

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

trunk.region = "trunk"

def pelvis(p):
    left = step(-.03, .03, p[0]); half = step(.94, .86, p[2]); leg = step(.86, .785, p[2]); w = {n: v * (1 - half) for n, v in trunk(p).items()}
    for k, v in (("L", left), ("R", 1 - left)): w[f"Fix_{k}_Hip"] = v * half * (1 - leg); w[f"J_Bip_{k}_UpperLeg"] = v * half * leg
    return w

pelvis.region = "pelvis"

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
    f.region = "arm"; return f

def leg(s):
    k = "L" if s > 0 else "R"
    def f(p):
        foot = step(.15, .09, p[2]); toe = step(-.05, -.09, p[1]) * foot; n = JOINT[f"J_Bip_{k}_LowerLeg"].z
        w = between([(f"Fix_{k}_Hip", -.86), (f"J_Bip_{k}_UpperLeg", -.785), (f"J_Bip_{k}_UpperLeg", -n - .065), (f"Fix_{k}_Knee", -n), (f"J_Bip_{k}_LowerLeg", -n + .055)], -p[2])
        w = {b: v * (1 - foot) for b, v in w.items()}; w[f"J_Bip_{k}_Foot"] = foot - toe; w[f"J_Bip_{k}_ToeBase"] = toe
        return w
    f.region = "leg"; return f

def rigid(name):
    f = lambda p: {name: 1}; f.region = "arm" if "LowerArm" in name else "leg" if "LowerLeg" in name else None; return f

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
    f.region = "panel" if "Panel" in name or "Tassel" in name else None; return f

HEADW = rigid("J_Bip_C_Head")
exec(compile(open(os.path.join(here, "hero_rig.py"), encoding="utf-8").read(), "hero_rig.py", "exec"))

# ---------------------------------------------------------------- shapes. Every one is closed, so the drawn outline has an inside.
V, F, C, K, W, S, P = [], [], [], [], [], [], []           # corners, faces, colour, kind of material, weights, smooth, region of the body

def add(verts, faces, colour, weight, kind="CLOTH", smooth=True):
    vs = [tuple(float(c) for c in v) for v in verts]
    if LOW and not WHOLE and np.ptp(np.array(vs), axis=0).max() < .024: return
    n = len(V)
    V.extend(vs); W.extend(weight(v) for v in vs); P.extend([getattr(weight, "region", "leg")] * len(vs))
    for f in faces: F.append([n + i for i in f]); C.append(colour); K.append(kind); S.append(smooth)

def loft(rings, colour, weight, kind="CLOTH"):
    n, v = len(rings[0]), [p for r in rings for p in r]
    f = [(a * n + i, a * n + (i + 1) % n, (a + 1) * n + (i + 1) % n, (a + 1) * n + i) for a in range(len(rings) - 1) for i in range(n)]
    for k, r in ((0, rings[0]), (len(rings) - 1, rings[-1])):
        v.append(np.mean([tuple(p) for p in r], axis=0)); c = len(v) - 1
        f += [(k * n + i, k * n + (i + 1) % n, c) for i in range(n)]
    add(v, f, colour, weight, kind)

FLAT = set()                                           # faces of open sheets that lie on a shape; they keep the side they were made with
TONE = {}                                              # corner of a new shape: its painted light (0 shade, .5 the plain colour, 1 light); without a word paint() finds it alone
def shade(first, rows, sides, light):
    """light(u, g): u along the shape, g the angle around it."""
    if len(V) == first: return                          # too small for the fight body, was left out
    for i in range(rows):
        for q in range(sides): TONE[first + i * sides + q] = light(i / (rows - 1), math.tau * q / sides)
def onhead(az, z, off=0):
    """A point over the skull at an angle (degrees) and a height."""
    return skull(math.radians(az), math.asin(max(-1, min(1, (z - MID.z) / (SIZE.z + off)))), off)
def sweep(points, wide, weight, lift=.010, end=.0035, dark=0, side=1, colour="hair"):
    """A large curved lock of the fringe. points: (angle, height) from the parting to the tip. One edge lies in the shade, so every lock can be told from the next, and the outer ones lie higher, step by step, so that no two share one height; dark: how much deeper the whole lock lies."""
    q = [onhead(az, z) for az, z in points]; n = 14 if LOW else 20; line_ = [Vector(p) for p in eased(q, n)]; out = []
    for i, p in enumerate(line_):
        t = i / (n - 1); d = (p - MID).normalized(); out.append(skull(math.atan2(d.x, -d.y), math.asin(max(-1, min(1, d.z))), -.006 * (1 - t) ** 4 + lift * math.sin(math.pi * min(1, t * 1.05 + .02)) ** .55 * (1 - .5 * t) + end * t ** 2))
    first = len(V); lock(out, wide, colour, .27, weight, shape=lambda u: min(1, .28 + 2.6 * u) * (1 - max(0, (u - .34) / .66) ** 1.12), n=n)
    shade(first, n, 8, lambda u, g: max(0, .58 - dark + .36 * math.exp(-((u - .36) / .10) ** 2) * (math.sin(g) > .3) - .75 * max(0, side * math.cos(g) + .25) ** .8 - .45 * max(0, 1 - u / .20)))
def strand(az0, az1, tip, wide, colour, weight, top=68, start=-.004, end=-.004, bow=.012, bend=.85):
    """A thin lock of the fringe: comes out of the parting (az0, top) and ends in a sharp point at the height tip. It lies close to the forehead there, so that from the camera above it hides neither brows nor eyes. Angles in degrees; lock() stands in the parts of each hero."""
    e = math.degrees(math.asin((tip - MID.z) / (SIZE.z + end)))
    lock([skull(math.radians(az0 + (az1 - az0) * t ** bend), math.radians(top + (e - top) * t), start + (end - start) * t + bow * math.sin(t * math.pi) ** .8) for t in np.linspace(0, 1, 9)], wide, colour, .30, weight, shape=sharp)
def sharp(u): return min(1, .20 + 2.6 * u) * (1 - max(0, (u - .28) / .72) ** 1.2)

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

def parts(file):
    """Compiles the file with clothes, armour and hair of a hero. dress() runs it once for each build."""
    global PARTS
    PARTS = compile(open(os.path.join(here, file), encoding="utf-8").read(), file, "exec")

def dress(low):
    """All parts of one body. The one for fights has none of the small things (studs, thin cords, drawn hairs)."""
    global LOW, V, F, C, K, W, S, P
    LOW, V, F, C, K, W, S, P = low, [], [], [], [], [], [], []; exec(PARTS, globals())
LOW, WHOLE = False, False                              # WHOLE: also the small things of this part, in both bodies

# ---------------------------------------------------------------- put together
def material(kind):
    m = bpy.data.materials.new(f"N00_{MARK}_{kind}"); m.use_nodes = True
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = im
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); m.node_tree.links.new(t.outputs[0], b.inputs[0]); m.node_tree.nodes.active = t
    return m

def even_rim(bm, index):
    """The scalp of the source ends in steps (a see-through picture hid them): its rim becomes an even line."""
    key = lambda v: tuple(round(c, 5) for c in v.co); count, at, near = {}, {}, {}
    for f in bm.faces:
        if f.material_index != index: continue
        for v in f.verts: at.setdefault(key(v), []).append(v)
        for e in f.edges: k = tuple(sorted((key(e.verts[0]), key(e.verts[1])))); count[k] = count.get(k, 0) + 1
    for (a, b), n in count.items():
        if n == 1 and a != b: near.setdefault(a, []).append(b); near.setdefault(b, []).append(a)
    place = {k: Vector(k) for k in near}
    for i in range(30): place = {k: q.lerp(sum((place[j] for j in near[k]), Vector()) / len(near[k]), .5) if len(near[k]) == 2 else q for k, q in place.items()}
    turn = mw.to_3x3().inverted()
    for k, q in place.items():
        p = mw @ q; out = Vector((p.x, p.y - .02, 0)).normalized() * (.004 if p.z < 1.50 and p.y > .02 else 0)           # at the nape it lies over the neck and does not cut through it
        for v in at[k]: v.co = q + turn @ out
def cut(kept):
    """Takes the old body apart. kept(middle of a face, its old material) gives (kind, colour) of what stays, or None."""
    global im, KINDS, mats, STD_CROWN
    STD_CROWN = std_crown_now() if STANDARD else None  # the skin under the hair is about to go: the crown of the head is measured before
    im = picture(); KINDS = ["SKIN", "CLOTH", "HAIR", *globals().get("OWN_KINDS", ())]; mats = {k: material(k) for k in KINDS}
    old = [m.name if m else "" for m in body.data.materials]
    bm = bmesh.new(); bm.from_mesh(body.data); uv = bm.loops.layers.uv.active
    for k in KINDS: body.data.materials.append(mats[k])
    gone = []
    for f in bm.faces:
        c, name = mw @ f.calc_center_median(), old[f.material_index]
        stay = kept(c, name)
        if not stay: gone.append(f); continue
        kind, colour = stay
        f.material_index = len(old) + KINDS.index(kind)
        for l in f.loops: l[uv].uv = spot(colour, mw @ l.vert.co)
    bmesh.ops.delete(bm, geom=gone, context="FACES"); even_rim(bm, len(old) + KINDS.index("HAIR")); bm.to_mesh(body.data); bm.free()
    # the legs that stay follow the same helpers as the clothes over them
    for v in body.data.vertices:
        p = mw @ v.co
        if p.z > .83 or p.z < .28 or abs(p.x) > .3: continue
        for g in list(v.groups): body.vertex_groups[g.group].remove([v.index])
        for name, x in leg(p.x)(p).items():
            if x > .001: (body.vertex_groups.get(name) or body.vertex_groups.new(name=name)).add([v.index], x, "REPLACE")

# ---------------------------------------------------------------- the build of the fight, drawn in its own proportions
# Sizes of the bones there; must be the same as in Assets/Game/Joints.cs (Wake).
SIZES = {"C_Hips": .92, "C_Spine": .74, "C_Chest": .82, "C_UpperChest": .87, "C_Neck": .72, "C_Head": 1.28}
for k in "LR": SIZES |= {f"{k}_Shoulder": .84, f"{k}_UpperArm": .78, f"{k}_LowerArm": .78, f"{k}_Hand": 1.02, f"{k}_UpperLeg": .68, f"{k}_LowerLeg": .68, f"{k}_Foot": .90}
LESS = .25                                             # less chibi (owner, 27 December 2026): so far do trunk and limbs go from the old short build towards the grown one; head, hands and hair stay
def longer(v): return round(v + (1 - v) * LESS, 2)
SIZES = {"J_Bip_" + k: v if k in ("C_Head", "L_Hand", "R_Hand") else longer(v) for k, v in SIZES.items()} | {"Hair_tail_0": .98}
FORM = globals().get("FORM", 1)                         # 2: the form for the PC (owner, 29 December 2026: five and a half heads from the chin to the top of the hair), longer legs, a shorter slim trunk, smaller hands and feet. The builder sets it before it runs this file; Joints.cs needs the same numbers.
if FORM == 2:
    LESS = .62; SIZES = {"J_Bip_C_" + k: v for k, v in dict(Hips=.95, Spine=.86, Chest=.89, UpperChest=.92, Neck=.92, Head=1.08).items()} | {f"J_Bip_{s}_{k}": v for s in "LR" for k, v in dict(Shoulder=1.06, UpperArm=.90, LowerArm=.90, Hand=.90, UpperLeg=.90, LowerLeg=.90, Foot=.88).items()} | {"Hair_tail_0": .98}
                                                                                  # Shoulder 1.06, not .92: the owner found the shoulders too narrow under the smaller upper body (29 December 2026)

def place(b):
    up = b.parent and SMALL[b.parent.name]; at = JOINT[b.name]; size = SIZES.get(b.name, up[1] if up else 1)
    if b.name.startswith("Fix_"):
        k, part = b.name[4], b.name[6:]; limb, over = {"Deltoid": ("UpperArm", "Shoulder"), "Elbow": ("LowerArm", "UpperArm"), "Hip": ("UpperLeg", None), "Knee": ("LowerLeg", "UpperLeg"),
                                                                           "ElbowIn": ("LowerArm", "UpperArm"), "KneeFront": ("LowerLeg", "UpperLeg"), "Butt": ("UpperLeg", None), "HipFront": ("UpperLeg", None),
                                                                           "Armpit": ("UpperArm", "Shoulder"), "Scapula": ("UpperArm", "Shoulder"), "Pec": ("UpperArm", "Shoulder"), "Wrist": ("Hand", "LowerArm")}.get(part, (None, None))
        if limb: size = up[1] * (1 + SIZES[f"J_Bip_{k}_{limb}"] / SIZES[f"J_Bip_{k}_{over}" if over else "J_Bip_C_Hips"]) / 2
    SMALL[b.name] = (up[0] + (at - JOINT[b.parent.name]) * up[1] if up else at.copy(), size)
    for c in b.children: place(c)

def fight_build():
    global SMALL, floor_, TALL, TZ, SZ
    SMALL = {}                                         # bone: its place and size in the fight
    for b in rig.data.bones:
        if not b.parent: place(b)
    floor_ = SMALL["J_Bip_L_Foot"][0].z - JOINT["J_Bip_L_Foot"].z * SIZES["J_Bip_L_Foot"]
    SMALL = {n: (Vector((p.x, p.y, p.z - floor_)), s) for n, (p, s) in SMALL.items()}
    print("SMALL", {n: tuple(round(c, 3) for c in stand(n)) for n in ("C_Hips", "C_Neck", "C_Head", "L_UpperArm", "L_LowerArm", "L_Hand", "L_UpperLeg", "L_LowerLeg", "L_Foot")})
    TALL = ["L_UpperLeg", "C_Spine", "C_Chest", "C_UpperChest", "C_Neck", "C_Head"]
    TZ, SZ = [JOINT["J_Bip_" + n].z for n in TALL], [stand(n).z for n in TALL]
def stand(n): return SMALL["J_Bip_" + n][0]

def curve(x, xs, ys):
    """Smooth way through the points, without overshoot."""
    if x <= xs[0]: return ys[0] + (x - xs[0]) * (ys[1] - ys[0]) / (xs[1] - xs[0])
    if x >= xs[-1]: return ys[-1] + (x - xs[-1]) * (ys[-1] - ys[-2]) / (xs[-1] - xs[-2])
    d = np.diff(ys) / np.diff(xs); g = [d[0]] + [0 if a * b <= 0 else 2 * a * b / (a + b) for a, b in zip(d, d[1:])] + [d[-1]]
    i = min(len(xs) - 2, int(np.searchsorted(xs, x, "right")) - 1); h = xs[i + 1] - xs[i]; u = (x - xs[i]) / h
    return float((1 + 2 * u) * (1 - u) ** 2 * ys[i] + u * (1 - u) ** 2 * h * g[i] + u * u * (3 - 2 * u) * ys[i + 1] + u * u * (u - 1) * h * g[i + 1])
def small_trunk(p):
    z = p.z; wide = curve(z, [.80, .90, 1.07, 1.21, 1.32, 1.42], [1.00, 1.02, .97, .99, .90, .80]); deep = curve(z, [.80, .90, 1.07, 1.21, 1.32, 1.42], [1.0, 1.0, .98, .95, .90, .82])
    if FORM == 2: wide = curve(z, [.80, .90, 1.07, 1.21, 1.32, 1.42], [.97, .97, .90, .94, .91, .84]); deep = curve(z, [.80, .90, 1.07, 1.21, 1.32, 1.42], [.96, .96, .92, .94, .91, .84])
    return Vector((p.x * wide, .012 + (p.y - .012) * deep, curve(z, TZ, SZ)))
def small_leg(p):
    s = 1 if p.x > 0 else -1; J, Q = [JOINT[f"J_Bip_L_{n}"] for n in ("Foot", "LowerLeg", "UpperLeg")], [stand("L_" + n) for n in ("Foot", "LowerLeg", "UpperLeg")]
    z = p.z; zs, qs = [0] + [j.z for j in J], [0] + [q.z for q in Q]
    k = curve(z, [0, .10, .20, .345, .48, .62, .80], [1.14, 1.12, 1.02, .97, .90, .90, .92]); ky = curve(z, [0, .10, .20, .345, .48, .62, .80], [1.0, 1.0, .98, .95, .92, .94, .98])
    if FORM == 2: k = curve(z, [0, .10, .20, .345, .48, .62, .80], [.94, .93, .92, .93, .88, .90, .94]); ky = curve(z, [0, .10, .20, .345, .48, .62, .80], [.90, .90, .91, .92, .90, .93, .98])
    yg, yq = float(np.interp(z, zs, [J[0].y] + [j.y for j in J])), float(np.interp(z, zs, [Q[0].y] + [q.y for q in Q]))
    return Vector((s * (Q[2].x + .006 * step(.70, .35, z) + (abs(p.x) - J[2].x) * k), yq + (p.y - yg) * ky, curve(z, zs, qs)))
def small_arm(p):
    s = 1 if p.x > 0 else -1; J, Q = [JOINT[f"J_Bip_L_{n}"] for n in ("Shoulder", "UpperArm", "LowerArm", "Hand")], [stand("L_" + n) for n in ("Shoulder", "UpperArm", "LowerArm", "Hand")]
    x = abs(p.x); k = curve(x, [.06, .11, .20, .33, .42, .56, .60], [.92, .98, 1.02, 1.00, 1.10, 1.12, 1.06])
    if FORM == 2: k = curve(x, [.06, .11, .20, .33, .42, .56, .60], [.92, .95, .96, .94, .98, .99, .94])
    return Vector((s * curve(x, [j.x for j in J], [q.x for q in Q]), Q[1].y + (p.y - J[1].y) * k, Q[1].z + (p.z - J[1].z) * k))
def small_panel(p):
    top = small_trunk(Vector((p.x, p.y, 1.0))).z; s = 1 if p.x > 0 else -1; x = abs(p.x)
    if x < .10: return Vector((p.x * 1.0, .012 + (p.y - .012) * 1.04, top - (1.0 - p.z) * .82))                       # tassels
    return Vector((s * (.147 + (x - .142) * 1.10), p.y * 1.08, top - (1.0 - p.z) * .92))
def small(p, region):
    p = Vector(p)
    if callable(region): return region(p)                  # a part with a way of its own into the small build
    if region == "trunk": return small_trunk(p)
    if region == "arm": return small_arm(p)
    if region == "panel": return small_panel(p)
    if region == "pelvis": u = step(.91, .84, p.z); return small_trunk(p) * (1 - u) + small_leg(p) * u
    return small_leg(p)

def ties(one):
    names = [g.name for g in one.vertex_groups]
    for v in one.data.vertices:
        w = [(names[g.group], g.weight) for g in v.groups if names[g.group] in SMALL]; total = sum(x for _, x in w) or 1; yield v, [(n, x / total) for n, x in w]
def worn(p, w):
    """Where a corner stands in the fight when the bones take their sizes there."""
    return sum(((SMALL[n][0] + (p - JOINT[n]) * SMALL[n][1]) * x for n, x in w), Vector())
def undo(q, w):
    """The other way round: where a corner must be in the grown file, so that it stands at q in the fight."""
    return (q - sum(((SMALL[n][0] - JOINT[n] * SMALL[n][1]) * x for n, x in w), Vector())) / sum(SMALL[n][1] * x for n, x in w)

def paint(one, at):
    """The painted layer: folds and undersides go into the shadow tone, what looks up and out goes into the light. at: places of the corners as they are seen."""
    from mathutils.bvhtree import BVHTree
    me = one.data; tree = BVHTree.FromPolygons(at, [tuple(p.vertices) for p in me.polygons]); normal = [Vector() for _ in at]
    for p in me.polygons:
        a = [at[i] for i in p.vertices]; n = (a[1] - a[0]).cross(a[2] - a[0]) if len(a) == 3 else (a[2] - a[0]).cross(a[3] - a[1])
        for i in p.vertices: normal[i] += n
    golden = [(math.sqrt(1 - z * z), i * 2.39996, z) for i in range(18) for z in [(i + .5) / 18]]; light = []
    for p, n in zip(at, normal):
        if n.length < 1e-12: light.append(.6); continue
        n = n.normalized(); a = n.orthogonal().normalized(); b = n.cross(a); free = total = 0
        for r, turn, z in golden:
            d = (a * math.cos(turn) + b * math.sin(turn)) * r + n * z; hit = tree.ray_cast(p + n * .0025, d, .13); free += z * (1 if hit[0] is None else min(1, hit[3] / .13) * .7); total += z
        light.append(min(1, max(0, .00 + .70 * (free / total) ** 1.7 + .16 * n.z + .05 * -n.y)))
    uv = me.uv_layers.active.data; names = [m.name if m else "" for m in me.materials]
    near = [[] for _ in at]
    for e in me.edges: near[e.vertices[0]].append(e.vertices[1]); near[e.vertices[1]].append(e.vertices[0])
    light = [(light[i] * 2 + sum(light[j] for j in q)) / (2 + len(q)) for i, q in enumerate(near)]
    first = len(light) - len(V)
    for i, x in TONE.items(): light[first + i] = .80 * x + .20 * light[first + i]
    for p in me.polygons:
        if f"_{MARK}_" not in names[p.material_index]: continue
        for l in p.loop_indices:
            row = int(uv[l].uv.y * 4); uv[l].uv.y = (row + .08 + .84 * light[me.loops[l].vertex_index]) / 4

def seen(one, low):
    """Where the corners stand while the light is painted. A hero with wide clothes sets a function of her own: arms lowered."""
    return [worn(one.matrix_world @ v.co, w) for v, w in ties(one)] if low else [one.matrix_world @ v.co for v in one.data.vertices]

def finish(one, name, low):
    TONE.clear(); FLAT.clear(); dress(low); refine_mesh(one)
    for i, w in enumerate(W): W[i] = refine(V[i], w)
    if low:
        for i, w in enumerate(W):
            if P[i] is None: continue
            best = sorted(((v, n) for n, v in w.items() if v > .001), reverse=True)[:4]; total = sum(v for v, _ in best); V[i] = tuple(undo(small(V[i], P[i]), [(n, v / total) for v, n in best]))
    mesh = bpy.data.meshes.new("Added"); mesh.from_pydata(V, [], F); layer = mesh.uv_layers.new(name=one.data.uv_layers.active.name)
    for k in KINDS: mesh.materials.append(mats[k])
    for p, colour, kind, smooth in zip(mesh.polygons, C, K, S):
        p.material_index = KINDS.index(kind); p.use_smooth = smooth
        for l in p.loop_indices: layer.data[l].uv = spot(colour, V[mesh.loops[l].vertex_index])
    bm = bmesh.new(); bm.from_mesh(mesh); bmesh.ops.recalc_face_normals(bm, faces=[f for f in bm.faces if f.index not in FLAT])
    open_edges = sum(1 for e in bm.edges if len(e.link_faces) != 2 and not any(f.index in FLAT for f in e.link_faces)); bm.to_mesh(mesh); bm.free()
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
    paint(one, seen(one, low))
    print("RED", name, len(one.data.polygons), "faces,", sum(len(p.vertices) - 2 for p in one.data.polygons), "triangles, open edges", open_edges, "materials", [m.name for m in one.data.materials])
    one.name = one.data.name = name

def both():
    """The two builds: "Full" grown for close-ups, "Body" the chibi of the fight."""
    global simple
    simple = body.copy(); simple.data = body.data.copy(); bpy.context.scene.collection.objects.link(simple)
    # the fight body gets legs of its own (red_parts.py), closed and round
    bm = bmesh.new(); bm.from_mesh(simple.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if (mw @ f.calc_center_median()).z < .83 and abs((mw @ f.calc_center_median()).x) < .3], context="FACES"); bm.to_mesh(simple.data); bm.free()
    finish(body, "Full", False); finish(simple, "Body", True)

HEADSIZE = .88                                        # owner, 27 December 2026: "12%" smaller than before, in both builds
def smaller_head(k=HEADSIZE, wide=1, deep=1, ahead=(0, 0, 0)):
    """Head, face and what sits on them shrink around the joint of the head; braid and long hair (Hair_tail) keep their length and only move along. Bones and all corners change alike, so the sizes in Joints.cs stay as they are. Call after both(). wide, deep: a narrower, shallower head. ahead: how far off that joint the still point lies (Lin: her head also comes a little to the front)."""
    at = JOINT["J_Bip_C_Head"] + Vector(ahead); less = Matrix.Translation(at) @ Matrix.Scale(k, 4) @ Matrix.Diagonal((wide, deep, 1, 1)) @ Matrix.Translation(-at); way = {}
    def go(b, m):
        if b.name.startswith("Hair_tail") and not b.parent.name.startswith("Hair_tail"): m = Matrix.Translation(less @ JOINT[b.name] - JOINT[b.name])
        way[b.name] = m
        for c in b.children: go(c, m)
    go(rig.data.bones["J_Bip_C_Head"], less)
    for one in (body, simple, face):
        names = [g.name for g in one.vertex_groups]; m, back = one.matrix_world.copy(), one.matrix_world.inverted(); keys = one.data.shape_keys
        for v in one.data.vertices:
            w = [(names[g.group], g.weight) for g in v.groups if g.weight > 0]; total = sum(x for _, x in w)
            if not any(n in way for n, _ in w): continue
            own = Matrix(np.array(sum(np.array(way.get(n, Matrix.Identity(4))) * (x / total) for n, x in w)).tolist()); own = back @ own @ m
            if keys:
                for q in keys.key_blocks: q.data[v.index].co = own @ q.data[v.index].co
            v.co = own @ v.co
    bpy.ops.object.select_all(action="DESELECT"); bpy.context.view_layer.objects.active = rig; rig.select_set(True); bpy.ops.object.mode_set(mode="EDIT")
    m, back = rig.matrix_world.copy(), rig.matrix_world.inverted(); new = {n: (back @ (w @ (m @ rig.data.edit_bones[n].head)), back @ (w @ (m @ rig.data.edit_bones[n].tail))) for n, w in way.items()}
    for n in way: rig.data.edit_bones[n].use_connect = False
    for n, (a, b) in new.items(): rig.data.edit_bones[n].head, rig.data.edit_bones[n].tail = a, b
    bpy.ops.object.mode_set(mode="OBJECT")
    for n, w in way.items(): JOINT[n] = w @ JOINT[n]
    fight_build(); chin_back()
    global STD_CROWN
    if STD_CROWN: STD_CROWN = way["J_Bip_C_Head"] @ STD_CROWN

def chin_back(far=.006):
    """The owner's choice of 27 December 2026: the chin of both heroes lies 6 mm further back, the jaw follows softly. In the face itself and in every expression."""
    m, turn = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; at = [m @ q.co for q in keys[0].data]
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(min(1, max(0, (x - a) / (b - a)))); low = min(at[i].z for p in face.data.polygons if "_Face_00_SKIN" in face.data.materials[p.material_index].name for i in p.vertices)
    for i, p in enumerate(at):
        d = turn @ Vector((0, far * ease(low + .030, low + .006, p.z) * ease(.075, .012, abs(p.x)) * ease(.02, -.045, p.y), 0))
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co

def round_chin(DOWN=.0047, UP=.0026, WIDE=.049):
    """A rounder chin and more room between mouth and chin (owner, 28 December 2026), in the face itself and in every expression, the same in both builds: more faces on chin and jaw, the chin down in a round bow, the mouth a little up.
    Metres of the grown face; a fight body shows 1.28 of them. Call after smaller_head()."""
    me, m = face.data, face.matrix_world; assert all(abs(m[i][j] - (i == j)) < 1e-6 for i in range(4) for j in range(4))
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(min(1, max(0, (x - a) / (b - a))))
    skin = next(i for i, x in enumerate(me.materials) if "_Face_00_SKIN" in x.name)
    key = lambda p: (round(p[0], 4), round(p[1], 4), round(p[2], 4))
    def rim_and_low():
        count, low = {}, 9
        for p in me.polygons:
            if p.material_index != skin: continue
            for a, b in p.edge_keys:
                e = tuple(sorted((key(me.vertices[a].co), key(me.vertices[b].co))))
                if e[0] != e[1]: count[e] = count.get(e, 0) + 1
            low = min(low, min(me.vertices[i].co.z for i in p.vertices))
        return {k for e, n in count.items() if n == 1 for k in e}, low
    rim, low = rim_and_low()
    lips = [k for k in rim if abs(k[0]) < .020 and k[1] < -.06 and low + .005 < k[2] < low + .075]; mouth = sum(k[2] for k in lips) / len(lips)

    # the normals the artist gave stay where the face stays
    old = me.attributes.new("keep_n", "FLOAT_VECTOR", "CORNER"); old.data.foreach_set("vector", np.array([n.vector for n in me.corner_normals], np.float32).ravel())

    # more faces on chin and jaw; new corners lie on the curve through the old ones
    bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table(); bm.normal_update()
    basis = bm.verts.layers.shape.get(me.shape_keys.key_blocks[0].name)
    normal = {}
    for f in bm.faces:
        if f.material_index != skin: continue
        for v in f.verts: normal[key(v.co)] = normal.get(key(v.co), Vector()) + f.normal * f.calc_area()
    pairs, outside = set(), set()          # outside: edges at the border of the region, their new corners stay on them or a sliver folds
    for f in bm.faces:
        if f.material_index != skin: continue
        c = f.calc_center_median(); own_ = {tuple(sorted((key(e.verts[0].co), key(e.verts[1].co)))) for e in f.edges}
        if c.z < mouth - .006 and c.y < .012 and abs(c.x) < .056: pairs |= own_          # chin and jaw; lips and cheeks are fine as they are
        else: outside |= own_
    edges = [e for e in bm.edges if tuple(sorted((key(e.verts[0].co), key(e.verts[1].co)))) in pairs]
    ends = {}
    for e in edges:
        a, b = e.verts
        ends[key((a.co + b.co) / 2)] = (a.co.copy(), b.co.copy(), tuple(sorted((key(a.co), key(b.co)))))
    there = set(bm.verts)
    bmesh.ops.subdivide_edges(bm, edges=edges, cuts=1, use_grid_fill=True)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 3])
    shapes = [bm.verts.layers.shape[k] for k in bm.verts.layers.shape.keys()]
    bent = 0
    for v in bm.verts:
        if v in there or key(v.co) not in ends: continue
        a, b, pair = ends[key(v.co)]
        if pair in outside or pair[0] in rim and pair[1] in rim: continue
        mid = (a + b) / 2; na, nb = normal.get(key(a)), normal.get(key(b))
        if not na or not nb: continue
        na, nb = na.normalized(), nb.normalized()
        d = -((mid - a).dot(na) * na + (mid - b).dot(nb) * nb) / 2 * .75 * ease(mouth - .004, mouth - .011, mid.z)          # none by the lips
        if d.length > .002: d *= .002 / d.length
        v.co += d
        for s in shapes: v[s] += d
        bent += 1
    bm.to_mesh(me); bm.free(); me.update()

    # the chin comes down in a round bow, the mouth goes up a little
    rim, _ = rim_and_low()
    def moved(p):
        front = ease(-.036, -.056, p.y)
        r = min(1, abs(p.x) / WIDE); bow = (1 - r ** 4) ** 2
        chin = DOWN * bow * ease(mouth - .009, low + .006, p.z) * front
        lift = UP * math.exp(-((p.z - mouth) / .0115) ** 2) * ease(.046, .016, abs(p.x)) * ease(-.035, -.060, p.y)
        return Vector((p.x, p.y, p.z - chin + lift))
    keys = me.shape_keys.key_blocks
    at = [k.co.copy() for k in keys[0].data]; new = [moved(p) for p in at]

    # and the corners of the outline are rounded off (to and fro, so nothing shrinks)
    spot, spots, own = {}, [], {}
    used = sorted({i for p in me.polygons if p.material_index == skin for i in p.vertices})
    for i in used:
        k = key(at[i])
        if k not in spot: spot[k] = len(spots); spots.append(i)
        own[i] = spot[k]
    near = [set() for _ in spots]
    for p in me.polygons:
        if p.material_index != skin: continue
        for a, b in p.edge_keys:
            if own[a] != own[b]: near[own[a]].add(own[b]); near[own[b]].add(own[a])
    soft = [0 if key(at[i]) in rim else ease(mouth - .003, mouth - .013, at[i].z) * ease(.02, .0, at[i].y) for i in spots]
    q = [new[i].copy() for i in spots]
    for turn in range(40):
        step = .55 if turn % 2 == 0 else -.57
        q = [c if not s or not near[n] else c + (sum((q[j] for j in near[n]), Vector()) / len(near[n]) - c) * step * s for n, (c, s) in enumerate(zip(q, soft))]
    for i in used: new[i] = q[own[i]]
    way = [b - a for a, b in zip(at, new)]
    for k in keys:
        for c, d in zip(k.data, way): c.co += d
    for v, k in zip(me.vertices, keys[0].data): v.co = k.co
    me.update()

    # normals: the old ones, and on chin and jaw those of the new round surface
    smooth = {}
    for p in me.polygons:
        if p.material_index != skin: continue
        for i in p.vertices: smooth[key(me.vertices[i].co)] = smooth.get(key(me.vertices[i].co), Vector()) + p.normal * p.area
    kept = np.empty(len(me.loops) * 3, np.float32); me.attributes["keep_n"].data.foreach_get("vector", kept); kept = kept.reshape(-1, 3)
    out = []
    for p in me.polygons:
        for l in p.loop_indices:
            n = Vector(kept[l].tolist()).normalized(); c = me.vertices[me.loops[l].vertex_index].co
            if p.material_index == skin:
                w = .7 * ease(mouth - .001, mouth - .012, c.z) * ease(.015, -.01, c.y)
                if w > 0: n = n.lerp(smooth[key(c)].normalized(), w).normalized()
            out.append(n)
    me.attributes.remove(me.attributes["keep_n"])
    me.normals_split_custom_set(out)
    print("SHAPE mouth %.4f chin %.4f, edges cut %d, new corners bent %d, faces %d" % (mouth, low, len(edges), bent, len(me.polygons)))

def soft_profile(lips_=.0030, chin_=.0016, fold_=.0010):
    """Seen from the side the face ran in one straight line from the nose back to the chin (owner: "when she facing enemy direction horizontal to her. then her head look weird"). Lips and chin get a small bow, the hollow under the lip a small dip; from the front nothing changes.
    In the face and in every expression. Call after round_chin()."""
    me, turn = face.data, face.matrix_world.inverted().to_3x3(); keys = me.shape_keys.key_blocks; at = [face.matrix_world @ k.co for k in keys[0].data]
    skin = {i for p in me.polygons if "_Face_00_SKIN" in me.materials[p.material_index].name for i in p.vertices}; low = min(at[i].z for i in skin)
    inside = {i for p in me.polygons if "FaceMouth" in me.materials[p.material_index].name for i in p.vertices}; rim = [at[i].z for i in skin if abs(at[i].x) < .016 and at[i].y < -.06 and any((at[i] - at[j]).length < .0006 for j in inside)]
    mouth = sum(rim) / len(rim) if rim else low + .040; hill = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
    for i, p in enumerate(at):
        d = (lips_ * hill(p.z, mouth, .0085) - fold_ * hill(p.z, mouth - .0125, .0045)) * hill(p.x, 0, .017) + chin_ * hill(p.z, low + .010, .009) * hill(p.x, 0, .020)
        d = turn @ Vector((0, -d * step(-.03, -.06, p.y), 0))
        for k in keys: k.data[i].co += d
        me.vertices[i].co = keys[0].data[i].co
    print("PROFILE mouth %.4f chin %.4f from %d corners" % (mouth, low, len(rim)))
    if FORM == 2: round_jaw()

def round_jaw(tuck=.0028, tip=.0042, full=.0042, broad=.22):
    """The jaw of the common base (owner, 29 December 2026, on the first look at the new Lin: "a bit more inwward chin", "a bit round a chin on right side"): the chin goes back a little, its tip is broader, and the line from the cheek to the chin is a bow instead of a straight edge, also seen from above.
    In the face and in every expression. tuck: chin and jaw to the back; tip: the point of the chin alone; full: how far the bow stands out; broad: the chin wider by this part. Metres of the grown face."""
    me, turn = face.data, face.matrix_world.inverted().to_3x3(); keys = me.shape_keys.key_blocks; at = [face.matrix_world @ k.co for k in keys[0].data]
    low = min(at[i].z for p in me.polygons if "_Face_00_SKIN" in me.materials[p.material_index].name for i in p.vertices); hill = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
    for i, p in enumerate(at):
        x, h = abs(p.x), p.z - low
        if h > .10 or p.y > .02: continue
        front = step(.02, -.045, p.y); bow = full * hill(h, .026, .022) * hill(x, .040, .024) * step(0, -.04, p.y) * step(0, .012, x); wide = broad * hill(h, .006, .016) * math.exp(-(x / .034) ** 4) * front
        d = turn @ Vector((math.copysign(.95 * bow, p.x) + p.x * wide, tuck * step(.040, .004, h) * step(.085, .010, x) * front + .25 * bow + tip * hill(x, 0, .016) * hill(h, .008, .014) * front, 0))
        for k in keys: k.data[i].co += d
        me.vertices[i].co = keys[0].data[i].co
    print("JAW chin %.4f" % low)

def full_jaw(much=.75, lip=.6, spread=38, calm=.10, mouthy=2, loose=.1):
    """Seen from the camera of the fight, the far side of every face was cut straight from the cheek to the tip of the chin (owner, 29 December 2026: "their face look weird from top down", with the missing piece painted in). The skin of jaw and chin comes ahead until the outline
    is a round bow there, from every side she can turn to. Solved for each face by itself, because each has its own chin; from the front nothing changes. In the face and in every expression. save() calls it, after all other changes of the face.
    much: how much of the bow is filled; lip: the upper lip stays back by this part, so that the nose stands before the mouth from the side (it is not on the outline from above); spread: half the turn of the bow in degrees; calm: holds back needless change; mouthy: holds the lips; loose: weight of places that already stand far enough out."""
    m, turn = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; at = np.array([m @ k.co for k in keys[0].data])
    skin = np.array(sorted({i for p in face.data.polygons if "_Face_00_SKIN" in face.data.materials[p.material_index].name for i in p.vertices}))
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1)); normal = lambda k: np.array((math.cos(math.radians(k)), math.sin(math.radians(k))))
    low, X, H, s = at[skin][:, 2].min(), np.arange(0, .0601, .012), np.arange(-.004, .0601, .0105), .0125; nx, nh = len(X), len(H)
    def hills(p):
        """Soft hills over jaw and chin, the same on both sides; none at the eyes, the ears and the neck."""
        x, h = np.abs(p[:, 0]), p[:, 2] - low
        g = [(np.exp(-((x - a) / s) ** 2) + np.exp(-((x + a) / s) ** 2)) / (2 if a == 0 else 1) * np.exp(-((h - b) / s) ** 2) for a in X for b in H]
        return np.array(g).T * (ease(-.01, -.055, p[:, 1]) * ease(.074, .050, h) * ease(.080, .056, x))[:, None]
    q = at[skin]; q = q[(q[:, 1] < .02) & (q[:, 2] - low < .11)]; G = hills(q); h = q[:, 2] - low; views = []
    for up in (36, 44, 52):                              # the camera, and heads that nod
        for a in range(-72, -20, 8):
            a_, e_ = math.radians(a), math.radians(up); d = np.array((math.sin(a_) * math.cos(e_), -math.cos(a_) * math.cos(e_), math.sin(e_))); r = np.cross((0, 0, 1), d); r /= np.linalg.norm(r); u = np.cross(d, r); f = np.c_[q @ r, q @ u]
            chin, cheek = f[np.argmax(np.where(h < .02, f @ normal(-68), -9))], f[np.argmax(np.where(h < .062, f @ normal(-12), -9))]
            w = cheek - chin; long_ = np.linalg.norm(w); out = np.array((w[1], -w[0])) / long_; to = math.degrees(math.atan2(out[1], out[0])); rho = long_ / 2 / math.sin(math.radians(spread)); mid = (chin + cheek) / 2 - out * rho * math.cos(math.radians(spread))
            for k in np.linspace(to - spread * .92, to + spread * .92, 9): n = normal(k); views.append((-(r[1] * n[0] + u[1] * n[1]), mid @ n + rho, f @ n))
    rough = []
    for i in range(nx):
        for j in range(nh):
            row = np.zeros((nx, nh)); row[i, j] = calm * (1 + (3 * mouthy if X[i] < .02 and .026 < H[j] < .056 else 0)); rough.append(row.ravel())
            if i + 1 < nx: row = np.zeros((nx, nh)); row[i, j] -= .44; row[abs(i - 1), j] += .22; row[i + 1, j] += .22; rough.append(row.ravel())
            if 0 < j < nh - 1: row = np.zeros((nx, nh)); row[i, j] -= .44; row[i, j - 1] += .22; row[i, j + 1] += .22; rough.append(row.ravel())
    c = np.zeros(nx * nh); first = None
    for _ in range(30):
        go = G @ c; A, b, gap = [], [], []
        for k, want, was in views:
            now = was + go * k; i = int(np.argmax(now)); goal = was.max() + much * max(0, want - was.max()); miss = goal - now[i]; gap.append(miss); weight = 1 if miss > 0 else loose
            A.append(G[i] * k * weight); b.append((goal - was[i]) * weight)
        first = first or max(gap); c += .5 * (np.linalg.lstsq(np.array(A + rough), np.r_[b, np.zeros(len(rough))], rcond=None)[0] - c)
    global JAW_AHEAD; ahead = JAW_AHEAD = hills(at) @ c * (1 - lip * np.exp(-(at[:, 0] / .018) ** 2 - ((at[:, 2] - low - .054) / .015) ** 2))              # kept so that show_form.py can draw the face without it
    for i, a in enumerate(ahead):
        if abs(a) < 1e-6: continue
        d = turn @ Vector((0, -a, 0))
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
    print("FULL JAW: the outline was short by %.4f, now %.4f; the skin comes ahead by up to %.4f" % (first, max(gap), ahead.max()))

def save(iris):
    """Lists, eyes and the FBX. iris(grey): colours of the eyes from their light and dark."""
    full_jaw(); globals().get("LAST", lambda: None)()              # LAST: what one hero alone changes on the finished face
    lines = [l for l in open(os.path.join(folder, "materials.txt"), encoding="utf-8").read().split("\n") if "_Face" in l or "_Eye" in l]
    for l in lines:
        if "EyeIris" in l:
            path = os.path.join(folder, l.split("=")[1]); e = bpy.data.images.load(path); a = np.empty(len(e.pixels), np.float32); e.pixels.foreach_get(a); a = a.reshape(-1, 4)
            g = (a[:, :3] @ [.3, .55, .15])[:, None]; a[:, :3] = iris(g)
            e.pixels.foreach_set(a.ravel()); e.filepath_raw = path; e.file_format = "PNG"; e.save()
    rig_face()
    if STANDARD: to_standard()
    keep = {l.split("=")[1] for l in lines} | {"palette.png"}
    for f in os.listdir(folder):
        if f.startswith("picture") and f.endswith(".png") and f not in keep: os.remove(os.path.join(folder, f))         # written by vrm2fbx a moment ago
    with open(os.path.join(folder, "materials.txt"), "w", encoding="utf-8") as f: f.write("\n".join(lines + [f"N00_{MARK}_{k}=palette.png" for k in KINDS]))
    if FORM > 1:                                         # Assets/Editor/Vrm.cs reads which build the body is made for
        with open(os.path.join(folder, "bones.txt"), "a", encoding="utf-8") as f: f.write(f"build {3 if STANDARD else FORM}\n" + "".join(l + "\n" for l in globals().get("REMARKS", ())))
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, "Hero.fbx"), object_types={"ARMATURE", "MESH"}, add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False,
                             mesh_smooth_type="OFF", path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)

# ---------------------------------------------------------------- the proportion standard (owner, 1 January 2027; Design/MODEL_RULES.md)
# A choice of the builder: STANDARD = "female" or "male", set before this file is run, with FORM = 2. Without it nothing here happens and a builder makes what it made before.
# The body is built as before, in the space all parts are written in; save() then moves it into the standard as its last step. The file then holds the body as the fight shows it:
# bones.txt says "build 3", which needs a build with every size 1 in Assets/Game/Builds.cs before such a body goes into the game.
# The builders share one space with this file and have names like HEAD and CROWN of their own: what is added here is called STD, std_ or STANDARD.
STANDARD = globals().get("STANDARD")
STD_CROWN = None                                         # the top of the skin of the head, see cut()
STD = {}; exec(compile(open(os.path.join(here, "standard.py"), encoding="utf-8").read(), "standard.py", "exec"), STD)

# Widths of the joints, lengths of the limbs and thickness of everything, per sex. Lengths in metres; thickness and widths are factors on the shape all parts are written in.
STD_SHAPE = {
    "female": dict(shoulder=.115, hip=.084, ankle=.100, upper=.232, fore=.222,
                   hips=(1.00, .96), spine=(.94, .90), chest=(.96, .92), upperchest=(.98, .94), neck=.94,
                   upperarm=1.10, forearm=1.18, hand=1.10, thigh=1.00, calf=1.13, foot=1.12),
    "male": dict(shoulder=.138, hip=.087, ankle=.105, upper=.248, fore=.236,
                 hips=(.98, .98), spine=(1.04, 1.00), chest=(1.12, 1.04), upperchest=(1.18, 1.06), neck=1.14,
                 upperarm=1.28, forearm=1.34, hand=1.22, thigh=1.05, calf=1.22, foot=1.22),
}
STD_JAW = .0075                                          # a man's jaw line lies at most this far inside the woman's (the standard allows JAW_MOST)

def std_crown_now():
    """The highest point of the skin of head and face, as the body stands now."""
    tops = [one.matrix_world @ one.data.vertices[i].co for one in (body, face) for p in one.data.polygons if "_SKIN" in (one.data.materials[p.material_index].name if one.data.materials[p.material_index] else "") for i in p.vertices]
    return max(tops, key=lambda p: p.z).copy() if tops else None

def to_standard():
    """Moves the finished body into the standard. Every bone gets a new place and a size of its own along each axis; every corner follows the bones it hangs on, as the game does with the sizes of Builds.cs.
    The head and the face only grow as a whole, so that one face stays one face. A man differs from a woman in the widths of the body and, a little, in the line of the jaw."""
    global STD_CROWN, SIZES
    assert FORM == 2, "the standard is built from the form 2 shape"
    want, shape = STD["BODY"][STANDARD], STD_SHAPE[STANDARD]
    meshes = [o for o in bpy.data.objects if o.type == "MESH"]
    J = {b.name: rig.matrix_world @ b.head_local for b in rig.data.bones}
    j = lambda n: J["J_Bip_" + n]
    chin = min((face.matrix_world @ face.data.vertices[i].co).z for p in face.data.polygons if "_Face_00_SKIN" in face.data.materials[p.material_index].name for i in p.vertices)
    grow_head = STD["HEAD"] / (STD_CROWN.z - chin)
    chin_to = want["height"] - STD["HEAD"]
    hip_to, neck_to, ankle_to = want["legs"], chin_to - STD["NECK"], shape["ankle"]
    knee_to = ankle_to + (hip_to - ankle_to) * (j("L_LowerLeg").z - j("L_Foot").z) / (j("L_UpperLeg").z - j("L_Foot").z)
    long_ = (neck_to - hip_to) / (j("C_Neck").z - j("L_UpperLeg").z)                    # the torso, all its pieces alike
    up = lambda p: hip_to + (p.z - j("L_UpperLeg").z) * long_
    head_to = chin_to + (j("C_Head").z - chin) * grow_head
    to, size = {}, {}
    def put(n, place, sx, sy, sz): to["J_Bip_" + n], size["J_Bip_" + n] = Vector(place), Vector((sx, sy, sz))
    for n, k in (("C_Hips", "hips"), ("C_Spine", "spine"), ("C_Chest", "chest"), ("C_UpperChest", "upperchest")):
        put(n, (0, j(n).y, up(j(n))), *shape[k], long_)
    put("C_Neck", (0, j("C_Neck").y, neck_to), shape["neck"], shape["neck"], (head_to - neck_to) / (j("C_Head").z - j("C_Neck").z))
    put("C_Head", (0, j("C_Head").y, head_to), grow_head, grow_head, grow_head)
    for k, s in (("L", 1), ("R", -1)):
        sh, ua, la, hand = (j(f"{k}_{n}") for n in ("Shoulder", "UpperArm", "LowerArm", "Hand"))
        at = Vector((s * .022, sh.y, up(sh))); arm = Vector((s * shape["shoulder"], ua.y, up(ua)))
        elbow = arm + Vector((s * shape["upper"], la.y - ua.y, 0)); wrist = elbow + Vector((s * shape["fore"], hand.y - la.y, 0))
        put(f"{k}_Shoulder", at, abs((arm.x - at.x) / (ua.x - sh.x)), shape["chest"][1], long_)
        put(f"{k}_UpperArm", arm, shape["upper"] / abs(la.x - ua.x), shape["upperarm"], shape["upperarm"])
        put(f"{k}_LowerArm", elbow, shape["fore"] / abs(hand.x - la.x), shape["forearm"], shape["forearm"])
        put(f"{k}_Hand", wrist, shape["hand"], shape["hand"], shape["hand"])
        hi, kn, an = (j(f"{k}_{n}") for n in ("UpperLeg", "LowerLeg", "Foot"))
        x = s * shape["hip"]
        put(f"{k}_UpperLeg", (x, hi.y, hip_to), shape["thigh"], shape["thigh"], (hip_to - knee_to) / (hi.z - kn.z))
        put(f"{k}_LowerLeg", (x, kn.y, knee_to), shape["calf"], shape["calf"], (knee_to - ankle_to) / (kn.z - an.z))
        put(f"{k}_Foot", (x, an.y, ankle_to), shape["foot"], shape["foot"], ankle_to / an.z)
    # every other bone keeps its place against the bone it hangs on, in the size of that one; a helper stands in its joint, with the middle of the two sizes
    PAIR = {"Deltoid": ("UpperArm", "Shoulder"), "ArmTop": ("UpperArm", "UpperArm"), "Elbow": ("LowerArm", "UpperArm"), "ElbowIn": ("LowerArm", "UpperArm"), "Armpit": ("UpperArm", "Shoulder"),
            "Scapula": ("UpperArm", "Shoulder"), "Pec": ("UpperArm", "Shoulder"), "Wrist": ("Hand", "LowerArm"), "Hip": ("UpperLeg", None), "Butt": ("UpperLeg", None), "HipFront": ("UpperLeg", None),
            "Knee": ("LowerLeg", "UpperLeg"), "KneeFront": ("LowerLeg", "UpperLeg")}
    new = {}
    def go(b):
        up_ = b.parent.name if b.parent else None
        if b.name in to: new[b.name] = (to[b.name], size[b.name])
        elif b.name.startswith("Fix_") and b.name[6:] in PAIR:
            k, (limb, over) = b.name[4], PAIR[b.name[6:]]; a = f"J_Bip_{k}_{limb}"; o = f"J_Bip_{k}_{over}" if over else "J_Bip_C_Hips"
            s_ = (size[a] + size[o]) / 2; d = J[b.name] - J[a]; new[b.name] = (to[a] + Vector((d.x * s_.x, d.y * s_.y, d.z * s_.z)), s_)
        elif up_: place_, s_ = new[up_]; d = J[b.name] - J[up_]; new[b.name] = (place_ + Vector((d.x * s_.x, d.y * s_.y, d.z * s_.z)), s_)
        else: new[b.name] = (J[b.name].copy(), Vector((1, 1, 1)))
        for c in b.children: go(c)
    for b in rig.data.bones:
        if not b.parent: go(b)

    def moved(p, ties_):
        out = Vector((0, 0, 0))
        for n, w in ties_:
            place_, s_ = new[n]; d = p - J[n]; out += (place_ + Vector((d.x * s_.x, d.y * s_.y, d.z * s_.z))) * w
        return out
    for one in meshes:
        names = [g.name for g in one.vertex_groups]; m, back = one.matrix_world.copy(), one.matrix_world.inverted(); keys = one.data.shape_keys
        for v in one.data.vertices:
            w = [(names[g.group], g.weight) for g in v.groups if names[g.group] in new and g.weight > 0]; total = sum(x for _, x in w)
            if not total: raise SystemExit(f"STANDARD: a corner of {one.name} hangs on no bone")
            w = [(n, x / total) for n, x in w]
            if keys:
                for k in keys.key_blocks: k.data[v.index].co = back @ moved(m @ k.data[v.index].co, w)
                v.co = keys.key_blocks[0].data[v.index].co
            else: v.co = back @ moved(m @ v.co, w)
    STD_CROWN = moved(STD_CROWN, [("J_Bip_C_Head", 1)])

    bpy.ops.object.select_all(action="DESELECT"); bpy.context.view_layer.objects.active = rig; rig.select_set(True); bpy.ops.object.mode_set(mode="EDIT")
    m, back = rig.matrix_world.copy(), rig.matrix_world.inverted()
    for b in rig.data.edit_bones: b.use_connect = False
    ends = {}
    for b in rig.data.edit_bones:
        place_, s_ = new[b.name]; d = (m @ b.tail) - (m @ b.head); ends[b.name] = (back @ place_, back @ (place_ + Vector((d.x * s_.x, d.y * s_.y, d.z * s_.z))))
    for b in rig.data.edit_bones: b.head, b.tail = ends[b.name]
    bpy.ops.object.mode_set(mode="OBJECT")

    jaw = std_male_jaw() if STANDARD == "male" else 0
    # from here on the body in the file is the body of the fight: the game sizes nothing, and show() draws it as it stands
    for n in new: JOINT[n] = new[n][0].copy()
    SIZES = {n: 1 for n in SIZES}; fight_build()
    with open(os.path.join(folder, "proportions.txt"), "w", encoding="utf-8", newline="\n") as f:
        f.write(f"sex {STANDARD}\nchin {chin_to:.4f}\ncrown {STD_CROWN.z:.4f}\n")
    print("STANDARD %s: head grown by %.3f, chin %.4f, crown %.4f, neck joint %.4f, hip joint %.4f, jaw moved at most %.4f" % (STANDARD, grow_head, chin_to, STD_CROWN.z, neck_to, hip_to, jaw))

def std_male_jaw():
    """The one difference in a man's face: below the mouth the line from the ear to the chin bows out less, so it reads straighter and a little sharper. The chin keeps its height and everything from the mouth up stays as it is."""
    m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks
    at = [m @ q.co for q in keys[0].data]
    lips = [at[i].z for p in face.data.polygons if "FaceMouth" in face.data.materials[p.material_index].name for i in p.vertices]
    top = min(lips) - .002
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(min(1, max(0, (x - a) / (b - a))))
    most = 0
    for i, p in enumerate(at):
        if p.z >= top: continue
        bow = math.exp(-((abs(p.x) - .050) / .024) ** 2) * ease(top, top - .018, p.z) * ease(.010, .040, abs(p.x))
        d = STD_JAW * bow
        if d < 1e-5: continue
        most = max(most, d); step_ = back.to_3x3() @ Vector((-math.copysign(d, p.x), 0, 0))
        for k in keys: k.data[i].co += step_
        face.data.vertices[i].co = keys[0].data[i].co
    return most

# ---------------------------------------------------------------- pictures to compare with the sheet, same frame as Design/ref crops
def show():
    if not review: return
    body.hide_render = SHOW_LOW = "--low" in args; simple.hide_render = not SHOW_LOW
    if SHOW_LOW:
        face.shape_key_clear() if face.data.shape_keys else None
        for one in (simple, face):
            m, back = one.matrix_world.copy(), one.matrix_world.inverted()
            for v, w in list(ties(one)): v.co = back @ worn(m @ v.co, w)
    os.makedirs(review, exist_ok=True); sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "TEXTURE"; sh.show_object_outline = True; sh.show_cavity = True; sh.cavity_type = "SCREEN"; sh.curvature_valley_factor = 2
    sc.view_settings.view_transform = "Standard"; sc.render.film_transparent = True; sc.render.resolution_x, sc.render.resolution_y = 940, 1290
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.type = "ORTHO"; cam.data.ortho_scale = 1.62 if SHOW_LOW else 1290 * .001439; sc.collection.objects.link(cam); sc.camera = cam
    for name, d in (("front", (0, -1, 0)), ("left", (1, 0, 0)), ("back", (0, 1, 0)), ("quarter", (-.6, -.75, .1))):
        d = Vector(d).normalized(); cam.location = Vector((0, 0, .76 if SHOW_LOW else (1270 - 645) * .001439)) + d * 5; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = os.path.join(review, name + ".png"); bpy.ops.render.render(write_still=True)
