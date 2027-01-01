"""Measures a body against the proportion standard (Design/MODEL_RULES.md; the numbers stand in Tools/standard.py) and fails when it is outside the tolerances.
blender -b --factory-startup --python-exit-code 1 -P Tools/proportions.py -- <folder of Hero.fbx> [female|male] [--face <folder of the female base>]

The body is measured as the fight shows it: a file of build 1 or 2 is sized bone by bone first, as Assets/Game/Joints.cs does; a file of build 3 (the standard) is the fight body already.
head     chin (lowest point of the face's skin) to crown (top of the skin of the head, without hair). The builder writes the crown into proportions.txt before it cuts the skin under the hair;
         without that file the crown is taken from the skin that is left, and said to be an estimate.
height   floor to crown.  legs: floor to hip joint.  torso: hip joint to neck joint.  neck: neck joint to chin.
floor    the lowest point of what hangs on the feet; it must lie at Z = 0.
face     width at the height of the eyes, eye height above the chin, space between the eyes. With --face the face is also compared corner by corner with that of the female base:
         the same from the mouth up, and below it apart by 1 cm at most.
Exit code 0: inside the standard. 1: outside it (every line that fails says FAIL). 2: nothing could be measured."""
import os, sys
import bpy
from mathutils import Vector

here = os.path.dirname(os.path.abspath(__file__))
exec(compile(open(os.path.join(here, "standard.py"), encoding="utf-8").read(), "standard.py", "exec"))

# the sizes of the bones in the fight, the same numbers as in Assets/Game/Builds.cs (build 3: everything 1)
NAMES_ = ("Hips", "Spine", "Chest", "UpperChest", "Neck", "Head", "Shoulder", "UpperArm", "LowerArm", "Hand", "UpperLeg", "LowerLeg", "Foot")
BUILDS = {1: (.94, .80, .86, .90, .79, 1.28, .88, .83, .83, 1.02, .76, .76, .93), 2: (.95, .86, .89, .92, .92, 1.08, 1.06, .90, .90, .90, .90, .90, .88)}

def load(folder):
    """The body of a folder as the fight shows it: (rig, meshes, joints, facts of proportions.txt, build). Meshes are moved in place."""
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=os.path.join(folder, "Hero.fbx"), ignore_leaf_bones=False, automatic_bone_orientation=False)
    rig = next(o for o in bpy.data.objects if o.type == "ARMATURE")
    for o in [o for o in bpy.data.objects if o.type == "MESH" and o.name == "Full"]: bpy.data.objects.remove(o)          # the grown body of close-ups is not the fight body
    meshes = [o for o in bpy.data.objects if o.type == "MESH"]
    build, facts = 1, {}
    with open(os.path.join(folder, "bones.txt"), encoding="utf-8") as f:
        for line in f:
            if line.startswith("build "): build = int(line[6:])
    if os.path.exists(os.path.join(folder, "proportions.txt")):
        with open(os.path.join(folder, "proportions.txt"), encoding="utf-8") as f: facts = dict(l.split() for l in f if l.strip())
    J = {b.name: rig.matrix_world @ b.head_local for b in rig.data.bones}
    sizes = {}
    if build in BUILDS:
        s = dict(zip(NAMES_, BUILDS[build]))
        sizes = {f"J_Bip_C_{k}": s[k] for k in NAMES_[:6]} | {f"J_Bip_{a}_{k}": s[k] for a in "LR" for k in NAMES_[6:]} | {"Hair_tail_0": .98}
    small = {}
    def place(b):
        up = b.parent and small[b.parent.name]; at = J[b.name]; size = sizes.get(b.name, up[1] if up else 1)
        if b.name.startswith("Fix_"):
            k, part = b.name[4], b.name[6:]; limb, over = {"Deltoid": ("UpperArm", "Shoulder"), "Elbow": ("LowerArm", "UpperArm"), "Hip": ("UpperLeg", None), "Knee": ("LowerLeg", "UpperLeg")}.get(part, (None, None))
            if limb and sizes: size = up[1] * (1 + sizes[f"J_Bip_{k}_{limb}"] / sizes[f"J_Bip_{k}_{over}" if over else "J_Bip_C_Hips"]) / 2
        small[b.name] = (up[0] + (at - J[b.parent.name]) * up[1] if up else at.copy(), size)
        for c in b.children: place(c)
    for b in rig.data.bones:
        if not b.parent: place(b)
    floor_ = small["J_Bip_L_Foot"][0].z - J["J_Bip_L_Foot"].z * small["J_Bip_L_Foot"][1]
    small = {n: (p - Vector((0, 0, floor_)), s) for n, (p, s) in small.items()}
    for one in meshes:
        names = [g.name for g in one.vertex_groups]; m, back = one.matrix_world.copy(), one.matrix_world.inverted(); keys = one.data.shape_keys
        for v in one.data.vertices:
            w = [(names[g.group], g.weight) for g in v.groups if names[g.group] in small and g.weight > 0]; total = sum(x for _, x in w)
            if not total: continue
            def moved(co):
                p = m @ co; return back @ sum(((small[n][0] + (p - J[n]) * small[n][1]) * (x / total) for n, x in w), Vector())
            if keys:
                for k in keys.key_blocks: k.data[v.index].co = moved(k.data[v.index].co)
                v.co = keys.key_blocks[0].data[v.index].co
            else: v.co = moved(v.co)
    return rig, meshes, {n: p for n, (p, s) in small.items()}, facts, build

def of_material(one, word):
    """The corners of the faces whose material's name holds the word."""
    me = one.data
    return sorted({i for p in me.polygons if me.materials and me.materials[p.material_index] and word in me.materials[p.material_index].name for i in p.vertices})

def places(one, ids): return [one.matrix_world @ one.data.vertices[i].co for i in ids]

def measure(folder):
    rig, meshes, J, facts, build = load(folder)
    face = next((o for o in meshes if o.name == "Face"), None)
    if not face: raise SystemExit("no mesh Face: nothing to measure a head on")
    skin = places(face, of_material(face, "_Face_00_SKIN"))
    chin = min(p.z for p in skin)
    if "crown" in facts: crown, guessed = float(facts["crown"]), False
    else: crown, guessed = max(p.z for one in meshes for p in places(one, of_material(one, "_SKIN"))), True
    feet = []
    for one in meshes:
        names = [g.name for g in one.vertex_groups]
        for v in one.data.vertices:
            if sum(g.weight for g in v.groups if names[g.group].endswith(("_Foot", "_ToeBase"))) > .5: feet.append(one.matrix_world @ v.co)
    hip, neck = J["J_Bip_L_UpperLeg"].z, J["J_Bip_C_Neck"].z
    iris = places(face, of_material(face, "EyeIris"))
    eyes = [sum((p for p in iris if p.x * s > 0), Vector()) / max(1, sum(1 for p in iris if p.x * s > 0)) for s in (1, -1)]          # the middle of each iris
    eye = (eyes[0].z + eyes[1].z) / 2
    level = [p.x for p in skin if abs(p.z - eye) < .006]
    m = dict(head=crown - chin, height=crown, torso=neck - hip, neck=chin - neck, legs=hip, floor=min(p.z for p in feet) if feet else None,
             face_width=max(level) - min(level), eye_height=eye - chin, eye_space=abs(eyes[0].x - eyes[1].x))
    m["heads"] = m["height"] / m["head"]
    lips = [p.z for p in places(face, of_material(face, "FaceMouth"))]
    at = [face.matrix_world @ v.co - J["J_Bip_C_Head"] for v in face.data.vertices]
    thick = {}
    for n, (bone, end, t) in {"upper arm": ("UpperArm", "LowerArm", .55), "forearm": ("LowerArm", "Hand", .35), "thigh": ("UpperLeg", "LowerLeg", .45), "calf": ("LowerLeg", "Foot", .25)}.items():
        a, b = J[f"J_Bip_L_{bone}"], J[f"J_Bip_L_{end}"]; along = (b - a).normalized(); mid = a.lerp(b, t)
        u = along.orthogonal().normalized(); v = along.cross(u); side = []
        for one in meshes:
            names = [g.name for g in one.vertex_groups]
            if one.name == "Face": continue
            from mathutils.bvhtree import BVHTree
            tree = BVHTree.FromPolygons([one.matrix_world @ x.co for x in one.data.vertices], [tuple(p.vertices) for p in one.data.polygons])
            for d in (u, -u, v, -v):
                hit = tree.ray_cast(mid, d, .15)          # from the bone outwards: the first wall is the skin or the cloth on it
                if hit[0] is not None: side.append(hit[3])
        if len(side) >= 4: thick[n] = sum(side[:4]) / 2
    return m, dict(guessed=guessed, build=build, sex=facts.get("sex"), face=at, mouth=(min(lips) - J["J_Bip_C_Head"].z) if lips else 0, thick=thick)

def check(m, extra, sex):
    """Prints every measure with its target; True when all are inside."""
    want, good = BODY[sex], True
    def line(name, value, target, tol, unit="cm", scale=100):
        nonlocal good
        ok = value is not None and abs(value - target) <= tol + 1e-6; good &= ok
        print("  %-8s %7.2f %-3s target %7.2f +- %.2f  %s" % (name, value * scale, unit, target * scale, tol * scale, "ok" if ok else "FAIL"))
    line("head", m["head"], HEAD, HEAD_TOL)
    line("height", m["height"], want["height"], HEIGHT_TOL)
    line("heads", m["heads"], want["heads"], HEADS_TOL, "", 1)
    line("torso", m["torso"], want["torso"], TORSO_TOL)
    line("neck", m["neck"], NECK, NECK_TOL)
    line("legs", m["legs"], want["legs"], LEGS_TOL)
    line("floor", m["floor"], 0, FLOOR_TOL)
    print("  face     width %.2f cm at eye level, eyes %.2f cm above the chin, %.2f cm apart" % (m["face_width"] * 100, m["eye_height"] * 100, m["eye_space"] * 100))
    print("  limbs    " + ", ".join("%s %.1f cm" % (n, v * 100) for n, v in extra["thick"].items()) + " across (no target in the standard)")
    return good

def compare_face(mine, female):
    """Corner by corner against the face of the female base, both placed at the head joint."""
    a, b = mine[1]["face"], female[1]["face"]
    if len(a) != len(b): print("  faces    %d corners against %d: not the same face  FAIL" % (len(a), len(b))); return False
    mouth = female[1]["mouth"]
    above = max((a[i] - b[i]).length for i in range(len(a)) if b[i].z >= mouth)
    most = max((a[i] - b[i]).length for i in range(len(a)))
    ok = above <= FACE_SAME and most <= JAW_MOST and abs(mine[0]["head"] - female[0]["head"]) <= FACE_SAME
    print("  faces    against the female base: from the mouth up %.3f cm apart at most (allowed %.2f), anywhere %.2f cm (allowed %.2f), head %.3f cm apart  %s"
          % (above * 100, FACE_SAME * 100, most * 100, JAW_MOST * 100, abs(mine[0]["head"] - female[0]["head"]) * 100, "ok" if ok else "FAIL"))
    return ok

if __name__ == "__main__":
    args = sys.argv[sys.argv.index("--") + 1:]
    other = None
    if "--face" in args: i = args.index("--face"); other = args[i + 1]; args = args[:i] + args[i + 2:]
    try:
        female = measure(os.path.abspath(other)) if other else None
        m, extra = measure(os.path.abspath(args[0]))
    except (Exception, SystemExit) as e:
        print("PROPORTIONS could not measure:", e); sys.stdout.flush(); sys.exit(2)
    sex = args[1] if len(args) > 1 else extra["sex"]
    if sex not in BODY: print("PROPORTIONS say female or male"); sys.stdout.flush(); sys.exit(2)
    print("PROPORTIONS %s as %s, build %d%s" % (args[0], sex, extra["build"], ", crown estimated from the skin that is left" if extra["guessed"] else ""))
    good = check(m, extra, sex)
    if female: good &= compare_face((m, extra), female)
    print("PROPORTIONS", "ok" if good else "FAIL"); sys.stdout.flush()
    sys.exit(0 if good else 1)
