"""The plain grey base body of the playground ("Common"): a smooth plain figure on the skeleton of our hero, for the moves that are the same for everybody.
blender -b --factory-startup -P Tools/make_base.py -- Assets/Design/Hero.fbx Assets/Base [review folder]
It is modelled grown, as the skeleton in the file is; the game makes the chibi build of the fight by sizing the bones (Assets/Game/Joints.cs), the same as for every hero.
The folder is loaded like any other body (Vrm.Of): Hero.fbx with one mesh "Body", bones.txt, materials.txt, palette.png. No face, so Mood stays off; no cloth and no hair, so Sway and Cloth have nothing to do."""
import math, os, shutil, sys
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix

args = sys.argv[sys.argv.index("--") + 1:]
source, folder = os.path.abspath(args[0]), os.path.abspath(args[1])
review = os.path.abspath(args[2]) if len(args) > 2 else None
os.makedirs(folder, exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=source, ignore_leaf_bones=False, automatic_bone_orientation=False)
rig = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for o in [o for o in bpy.data.objects if o is not rig]: bpy.data.objects.remove(o)

# hair, braid, skirt and tassels have nothing to carry here
bpy.context.view_layer.objects.active = rig; rig.select_set(True); bpy.ops.object.mode_set(mode="EDIT")
for b in [b for b in rig.data.edit_bones if not (b.name.startswith("J_Bip_") or b.name.startswith("J_Adj_") or b.name.startswith("Fix_"))]:
    if not any(c.name.startswith("J_Bip_") for c in b.children_recursive): rig.data.edit_bones.remove(b)
bpy.ops.object.mode_set(mode="OBJECT")

at = {b.name: rig.matrix_world @ b.head_local for b in rig.data.bones}
def J(n): return at["J_Bip_" + n].copy()

V, F, UV, W = [], [], [], []                             # corners, faces, one palette spot per face, bone per corner
LIGHT, DARK = (.25, .5), (.75, .5)

def add(verts, faces, bone, spot):
    first = len(V)
    V.extend(verts); W.extend(["J_Bip_" + bone] * len(verts))
    F.extend([[first + i for i in f] for f in faces]); UV.extend([spot] * len(faces))

def rings(path, bone, spot, sides=16):
    """A closed body through cross sections: (middle, half width along u, half width along v, u, v)."""
    verts, faces = [], []
    for mid, a, b, u, v in path:
        verts += [mid + u * (a * math.cos(q * math.tau / sides)) + v * (b * math.sin(q * math.tau / sides)) for q in range(sides)]
    for i in range(len(path) - 1):
        for q in range(sides):
            faces.append([i * sides + q, i * sides + (q + 1) % sides, (i + 1) * sides + (q + 1) % sides, (i + 1) * sides + q])
    faces.append(list(range(sides - 1, -1, -1))); faces.append([(len(path) - 1) * sides + q for q in range(sides)])
    add(verts, faces, bone, spot)

def frame(d):
    d = d.normalized(); u = d.cross(Vector((0, 1, 0)) if abs(d.y) < .9 else Vector((1, 0, 0))).normalized(); return u, d.cross(u).normalized()

def capsule(a, b, r0, r1, bone, spot=LIGHT, swell=0.0):
    """A rounded limb from a to b. swell: how much fuller it is a third of the way down, as a muscle."""
    d = b - a; u, v = frame(d); n = d.normalized(); path = []
    for k in range(4, 0, -1):
        t = k / 4 * math.pi / 2; path.append((a - n * r0 * math.sin(t) * .8, r0 * math.cos(t) + 1e-4, r0 * math.cos(t) + 1e-4, u, v))
    for i in range(9):
        s = i / 8; r = r0 + (r1 - r0) * s + swell * math.sin(math.pi * min(1, s * 1.35)) ** 2
        path.append((a + d * s, r, r, u, v))
    for k in range(1, 5):
        t = k / 4 * math.pi / 2; path.append((b + n * r1 * math.sin(t) * .8, r1 * math.cos(t) + 1e-4, r1 * math.cos(t) + 1e-4, u, v))
    rings(path, bone, spot)

def egg(c, rx, ry, rz, bone, spot=LIGHT, taper=0.0, sides=20):
    """An ellipsoid; taper narrows the lower half (chin, pelvis)."""
    path = []
    for i in range(13):
        t = -math.pi / 2 + math.pi * i / 12; k = math.cos(t) + 1e-3; s = math.sin(t); g = 1 - taper * max(0, -s)
        path.append((c + Vector((0, 0, rz * s)), rx * k * g, ry * k * g, Vector((1, 0, 0)), Vector((0, 1, 0))))
    rings(path, bone, spot, sides)

def mid(a, b, t=.5): return a.lerp(b, t)

# ---------------------------------------------------------------- trunk and head
hips, spine, chest, upper, neck, head = (J(n) for n in ("C_Hips", "C_Spine", "C_Chest", "C_UpperChest", "C_Neck", "C_Head"))
# one smooth body from the pelvis to the shoulders; each ring is shared between the two bones it stands between, so it bends without a seam
def trunk(path, sides=24):
    """path: (height, middle back or front, half width, half depth, {bone: share})."""
    first = len(V)
    for z, y, a, b, share in path:
        for q in range(sides):
            V.append(Vector((a * math.cos(q * math.tau / sides), y + b * math.sin(q * math.tau / sides), z)))
            W.append({"J_Bip_" + n: w for n, w in share.items()})
    for i in range(len(path) - 1):
        for q in range(sides):
            F.append([first + i * sides + q, first + i * sides + (q + 1) % sides, first + (i + 1) * sides + (q + 1) % sides, first + (i + 1) * sides + q]); UV.append(LIGHT)
    F.append([first + q for q in range(sides - 1, -1, -1)]); F.append([first + (len(path) - 1) * sides + q for q in range(sides)]); UV.extend([LIGHT, LIGHT])

h, sp, ch, up, nk = (Vector(p) for p in (hips, spine, chest, upper, neck))
trunk([(h.z - .098, h.y, .034, .034, {"C_Hips": 1}),
       (h.z - .072, h.y, .080, .060, {"C_Hips": 1}),
       (h.z - .035, h.y, .110, .077, {"C_Hips": 1}),
       (h.z + .005, h.y, .116, .080, {"C_Hips": 1}),
       (mid(h, sp).z + .012, mid(h, sp).y, .098, .068, {"C_Hips": .5, "C_Spine": .5}),
       (sp.z + .030, sp.y, .082, .060, {"C_Spine": 1}),
       (ch.z, ch.y, .086, .064, {"C_Spine": .5, "C_Chest": .5}),
       (mid(ch, up).z, mid(ch, up).y, .100, .072, {"C_Chest": 1}),
       (up.z + .012, up.y, .114, .078, {"C_Chest": .5, "C_UpperChest": .5}),
       (mid(up, nk, .48).z, mid(up, nk, .48).y, .118, .076, {"C_UpperChest": 1}),
       (mid(up, nk, .72).z, mid(up, nk, .72).y, .098, .063, {"C_UpperChest": 1}),
       (nk.z - .006, nk.y, .050, .040, {"C_UpperChest": 1})])
capsule(neck + Vector((0, 0, -.01)), head + Vector((0, 0, .005)), .036, .033, "C_Neck")
egg(head + Vector((0, -.008, .085)), .082, .090, .105, "C_Head", taper=.20, sides=24)

# ---------------------------------------------------------------- arms and legs, the same on both sides
for k in "LR":
    sh, el, wr = J(f"{k}_UpperArm"), J(f"{k}_LowerArm"), J(f"{k}_Hand")
    hi, kn, an, toe = J(f"{k}_UpperLeg"), J(f"{k}_LowerLeg"), J(f"{k}_Foot"), J(f"{k}_ToeBase")
    out = (wr - el).normalized(); arm = (el - sh).normalized()
    egg(sh, .043, .043, .043, f"{k}_UpperArm", DARK, sides=14)
    capsule(sh + arm * .030, el - arm * .026, .034, .026, f"{k}_UpperArm", swell=.004)
    egg(el, .027, .027, .027, f"{k}_LowerArm", DARK, sides=12)
    capsule(el + out * .028, wr - out * .012, .029, .020, f"{k}_LowerArm", swell=.003)
    # a mitten hand with a thumb
    u, v = frame(out); flat = Vector((0, 0, 1)); side = out.cross(flat).normalized()
    path = [(wr + out * s, a, b, side, flat) for s, a, b in ((0, .018, .014), (.022, .032, .015), (.052, .034, .014), (.078, .028, .011), (.092, .012, .006))]
    rings(path, f"{k}_Hand", LIGHT, 14)
    capsule(wr + out * .016 + side * (.026 if side.y < 0 else -.026), wr + out * .048 + side * (.046 if side.y < 0 else -.046), .011, .009, f"{k}_Hand")
    egg(hi + Vector((0, 0, -.005)), .056, .056, .056, f"{k}_UpperLeg", DARK, sides=14)
    down = (kn - hi).normalized(); shin = (an - kn).normalized()
    capsule(hi + down * .045, kn - down * .032, .060, .038, f"{k}_UpperLeg", swell=.006)
    egg(kn, .037, .037, .037, f"{k}_LowerLeg", DARK, sides=14)
    capsule(kn + shin * .038, an - shin * .012, .040, .026, f"{k}_LowerLeg", swell=.007)
    egg(an, .027, .027, .027, f"{k}_Foot", DARK, sides=12)
    capsule(an, Vector((an.x, an.y, .040)), .025, .029, f"{k}_Foot")          # the instep: the foot bone stands higher than the sole is thick
    # the foot: a rounded wedge from heel to toes, flat below
    fwd = Vector((0, -1, 0)); x = Vector((1, 0, 0)); z = Vector((0, 0, 1)); base = Vector((an.x, an.y, 0))
    path = [(base + fwd * y + z * h, w, h, x, z) for y, w, h in ((-.040, .016, .014), (-.028, .034, .028), (.020, .040, .034), (.072, .043, .026), (.118, .040, .019), (.140, .022, .010))]
    rings(path, f"{k}_Foot", LIGHT, 14)

# ---------------------------------------------------------------- mesh, weights, palette
me = bpy.data.meshes.new("Body"); me.from_pydata([tuple(p) for p in V], [], F); me.update()
bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
for p in me.polygons: p.use_smooth = True
uv = me.uv_layers.new(name="UVMap")
for p, spot in zip(me.polygons, UV):
    for l in p.loop_indices: uv.data[l].uv = spot
body = bpy.data.objects.new("Body", me); bpy.context.scene.collection.objects.link(body)
body.parent = rig; body.matrix_parent_inverse = rig.matrix_world.inverted()
shares = [w if isinstance(w, dict) else {w: 1} for w in W]
for name in sorted({n for w in shares for n in w}):
    group = body.vertex_groups.new(name=name)
    for i, w in enumerate(shares):
        if name in w: group.add([i], w[name], "REPLACE")
body.modifiers.new("Armature", "ARMATURE").object = rig

# the palette: light grey for the pieces, barely darker joints, as the plain figure in the owner's playground drawing
im = bpy.data.images.new("palette", 8, 8, alpha=True)
px = np.ones((8, 8, 4), np.float32); px[:, :4, :3] = (.82, .83, .86); px[:, 4:, :3] = (.74, .75, .79)
im.pixels.foreach_set(px.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save()
m = bpy.data.materials.new("N00_Base_PLAIN"); m.use_nodes = True
t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = im; t.interpolation = "Closest"
b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); m.node_tree.links.new(t.outputs[0], b.inputs[0]); m.node_tree.nodes.active = t
me.materials.append(m)

with open(os.path.join(folder, "materials.txt"), "w", encoding="utf-8") as f: f.write("N00_Base_PLAIN=palette.png")
shutil.copy(os.path.join(os.path.dirname(source), "bones.txt"), os.path.join(folder, "bones.txt"))
bpy.ops.export_scene.fbx(filepath=os.path.join(folder, "Hero.fbx"), object_types={"ARMATURE", "MESH"}, add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False,
                         mesh_smooth_type="OFF", path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)
print("BASE", len(me.polygons), "faces,", len(rig.data.bones), "bones")

# ---------------------------------------------------------------- pictures: grown, and sized like the fight build
if review:
    os.makedirs(review, exist_ok=True); sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "TEXTURE"; sh.show_object_outline = True
    sc.view_settings.view_transform = "Standard"; sc.render.film_transparent = False
    world = bpy.data.worlds.new("w"); sc.world = world; world.color = (.16, .18, .22)
    sc.render.resolution_x, sc.render.resolution_y = 700, 960
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.type = "ORTHO"; cam.data.ortho_scale = 1.95; sc.collection.objects.link(cam); sc.camera = cam
    def shots(label):
        for name, d in (("front", (0, -1, 0)), ("side", (1, 0, 0)), ("quarter", (-.6, -.75, .25))):
            d = Vector(d).normalized(); cam.location = Vector((0, 0, .86)) + d * 5; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
            sc.render.filepath = os.path.join(review, f"{label}-{name}.png"); bpy.ops.render.render(write_still=True)
    shots("grown")
    # the same numbers as in Assets/Game/Joints.cs
    size = {"C_Hips": .94, "C_Spine": .80, "C_Chest": .86, "C_UpperChest": .90, "C_Neck": .79, "C_Head": 1.28}
    for k in "LR": size |= {f"{k}_Shoulder": .88, f"{k}_UpperArm": .83, f"{k}_LowerArm": .83, f"{k}_Hand": 1.02, f"{k}_UpperLeg": .76, f"{k}_LowerLeg": .76, f"{k}_Foot": .93}
    size = {"J_Bip_" + n: s for n, s in size.items()}
    def go(pb, up):
        s = size.get(pb.name, up); pb.scale = (s / up,) * 3
        for c in pb.children: go(c, s)
    for pb in rig.pose.bones:
        if not pb.parent: go(pb, 1)
    bpy.context.view_layer.update()
    feet = min((rig.matrix_world @ rig.pose.bones[f"J_Bip_{k}_Foot"].head).z - at[f"J_Bip_{k}_Foot"].z * .93 for k in "LR")
    rig.location.z -= feet
    shots("fight")
