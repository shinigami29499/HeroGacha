"""Builds the Unquiet, the enemies, on the skeleton of our hero. Shapes and colours: unquiet_parts.py. Look: Design/unquiet/UNQUIET.md.
blender -b --factory-startup -P Tools/make_unquiet.py -- Assets/Design/Hero.fbx Assets/Unquiet [folder for pictures]
Makes one folder for each (parts.KINDS; or only those named after the folder for pictures) that loads like any other body (Vrm.Of): Hero.fbx with one mesh "Body", bones.txt, materials.txt, palette.png.
One material each, no face, no hair, no cloth bones. The picture has 16 fields side by side, each from shadow (below) over the plain colour to light (above), as on the heroes.
Field 6 is their cold light and has to glow in the game; fields 9 to 15 are the seven lights in the chest of the Lantern Eater."""
import math, os, shutil, sys
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here); sys.dont_write_bytecode = True
import unquiet_parts as parts

args = sys.argv[sys.argv.index("--") + 1:]
source, home = os.path.abspath(args[0]), os.path.abspath(args[1]); review = os.path.abspath(args[2]) if len(args) > 2 else None


def soften(body):
    """One step finer and rounder, so the edges are as soft as those of the heroes."""
    bpy.context.view_layer.objects.active = body; m = body.modifiers.new("Soft", "SUBSURF"); m.levels = m.render_levels = 1; m.uv_smooth = "NONE"; m.boundary_smooth = "PRESERVE_CORNERS"
    bpy.ops.object.modifier_apply(modifier="Soft"); me = body.data
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    for v in me.vertices:                              # the game takes four bones for a corner
        g = sorted(v.groups, key=lambda q: -q.weight); [body.vertex_groups[q.group].remove([v.index]) for q in g[4:]]; total = sum(q.weight for q in v.groups)
        for q in v.groups: q.weight /= total

def paint(body):
    """Painted light: what looks up is light, what looks down and what lies close under something else is dark."""
    from mathutils.bvhtree import BVHTree
    me = body.data; tree = BVHTree.FromPolygons([v.co for v in me.vertices], [p.vertices for p in me.polygons]); tall = max(v.co.z for v in me.vertices); light = []
    ways = [Vector(q).normalized() for q in ((0, 0, 1), (.7, 0, .7), (-.7, 0, .7), (0, .7, .7), (0, -.7, .7), (0, -1, .15), (.9, -.3, .1), (-.9, -.3, .1))]
    for v in me.vertices:
        n = v.normal; free = [tree.ray_cast(v.co + n * .006, w, .22)[0] is None for w in ways if w.dot(n) > .05]; open_ = sum(free) / len(free) if free else .5
        light.append(min(.96, max(.04, .16 + .30 * (n.z * .5 + .5) + .42 * open_ + .12 * v.co.z / tall)))
    uv = me.uv_layers.active.data
    for p in me.polygons:
        for l in p.loop_indices: uv[l].uv.y = light[me.loops[l].vertex_index]

def build(kind):
    folder = os.path.join(home, kind); os.makedirs(folder, exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=source, ignore_leaf_bones=False, automatic_bone_orientation=False)
    rig = next(o for o in bpy.data.objects if o.type == "ARMATURE")
    for o in [o for o in bpy.data.objects if o is not rig]: bpy.data.objects.remove(o)
    # hair, skirt and tassels have nothing to carry here
    bpy.context.view_layer.objects.active = rig; rig.select_set(True); bpy.ops.object.mode_set(mode="EDIT")
    for b in [b for b in rig.data.edit_bones if not b.name.startswith(("J_Bip_", "J_Adj_", "Fix_"))]:
        if not any(c.name.startswith("J_Bip_") for c in b.children_recursive): rig.data.edit_bones.remove(b)
    bpy.ops.object.mode_set(mode="OBJECT")
    joints = {b.name[6:]: tuple(rig.matrix_world @ b.head_local) for b in rig.data.bones if b.name.startswith("J_Bip_")}
    s = parts.MAKE[kind](joints)

    me = bpy.data.meshes.new("Body"); me.from_pydata(s.grown(), [], s.F); me.update()
    uv = me.uv_layers.new(name="UVMap")
    for p, c in zip(me.polygons, s.C):
        p.use_smooth = True
        for l in p.loop_indices: uv.data[l].uv = ((c + .5) / 16, .5)
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
    body = bpy.data.objects.new("Body", me); bpy.context.scene.collection.objects.link(body); body.parent = rig; body.matrix_parent_inverse = rig.matrix_world.inverted()
    groups = {n: body.vertex_groups.new(name="J_Bip_" + n) for n in sorted({n for w in s.W for n in w})}
    for i, w in enumerate(s.W):
        for n, v in w.items(): groups[n].add([i], v, "REPLACE")
    soften(body); paint(body); body.modifiers.new("Armature", "ARMATURE").object = rig

    im = bpy.data.images.new("palette", 128, 64, alpha=True); px = np.ones((64, 128, 4), np.float32); up = np.linspace(0, 1, 64)
    for c, h in enumerate(parts.COLOURS):
        base = np.array([int(h[k:k + 2], 16) / 255 for k in (0, 2, 4)]); dark, light = (base, base) if c in parts.PLAIN else (base * (.56, .52, .64), np.clip(base * (1.24, 1.24, 1.20) + .03, 0, 1))
        for ch in range(3): px[:, c * 8:c * 8 + 8, ch] = np.interp(up, [0, .42, .60, 1], [dark[ch], base[ch], base[ch], light[ch]])[:, None]
    im.pixels.foreach_set(px.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save()
    m = bpy.data.materials.new("N00_Unquiet_PLAIN"); m.use_nodes = True
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = im; t.interpolation = "Linear"
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); m.node_tree.links.new(t.outputs[0], b.inputs[0]); m.node_tree.nodes.active = t; me.materials.append(m)
    with open(os.path.join(folder, "materials.txt"), "w", encoding="utf-8") as f: f.write("N00_Unquiet_PLAIN=palette.png")
    shutil.copy(os.path.join(os.path.dirname(source), "bones.txt"), os.path.join(folder, "bones.txt"))
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, "Hero.fbx"), object_types={"ARMATURE", "MESH"}, add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False,
                             mesh_smooth_type="OFF", path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)
    print("UNQUIET", kind, len(me.polygons), "triangles", len(rig.data.bones), "bones")
    if review: show(kind, rig, joints)

# ---------------------------------------------------------------- pictures in the build of the fight: standing with the arms out, on guard, arms down
def turn(rig, bone, axis, degrees):
    pb = rig.pose.bones["J_Bip_" + bone]; M = rig.matrix_world; at = (M @ pb.matrix).translation.copy()
    pb.matrix = M.inverted() @ (Matrix.Translation(at) @ Matrix.Rotation(math.radians(degrees), 4, axis) @ Matrix.Translation(-at)) @ M @ pb.matrix; bpy.context.view_layer.update()

def show(kind, rig, joints):
    os.makedirs(review, exist_ok=True); sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "TEXTURE"; sh.show_object_outline = True
    sc.view_settings.view_transform = "Standard"; world = bpy.data.worlds.new("w"); sc.world = world; world.color = (.55, .57, .62)
    sc.render.resolution_x, sc.render.resolution_y = 520, 620
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.35; sc.collection.objects.link(cam); sc.camera = cam
    def size():
        def go(pb, up):
            v = parts.SIZE.get(pb.name[6:], up) if pb.name.startswith("J_Bip_") else up; pb.scale = (v / up,) * 3
            for c in pb.children: go(c, v)
        for pb in rig.pose.bones:
            pb.matrix_basis.identity()
            if not pb.parent: go(pb, 1)
        bpy.context.view_layer.update()
    ground = rig.location.z
    def down():
        rig.location.z = ground; bpy.context.view_layer.update(); foot = (rig.matrix_world @ rig.pose.bones["J_Bip_L_Foot"].matrix).translation.z; rig.location.z -= foot - joints["L_Foot"][2] * .93; bpy.context.view_layer.update()
    def shots(pose, views):
        for name, d in views:
            d = Vector(d).normalized(); cam.location = Vector((0, 0, 1.02)) + d * 6; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler(); sc.render.filepath = os.path.join(review, f"{kind}-{pose}-{name}.png"); bpy.ops.render.render(write_still=True)
    size(); down(); shots("open", [("front", (0, -1, 0))])
    for k, s in (("L", 1), ("R", -1)): turn(rig, f"{k}_UpperArm", "Y", s * 62)
    shots("rest", [("quarter", (-.65, -.75, .35)), ("back", (.55, .80, .35))])
    # on guard: elbows by the body, forearms ahead
    size(); down()
    for k, s in (("L", 1), ("R", -1)): turn(rig, f"{k}_UpperArm", "Y", s * 50); turn(rig, f"{k}_UpperArm", "Z", -s * 40); turn(rig, f"{k}_LowerArm", "Z", -s * 55); turn(rig, f"{k}_LowerArm", "X", -28)
    turn(rig, "L_UpperLeg", "X", -24); turn(rig, "L_LowerLeg", "X", 26); turn(rig, "R_UpperLeg", "X", 16); turn(rig, "R_LowerLeg", "X", 14)
    shots("guard", [("side", (-1, 0, .12)), ("game", (-.80, -.35, .62))])

for kind in args[3:] or parts.KINDS: build(kind)
