"""blender -b -P view.py -- <worktree> <out folder> <kind>: the finished file (turned as in the game), arms lowered, front, both three quarters, side, back, head close."""
import bpy, math, sys
from mathutils import Matrix, Vector
R, out, kind = sys.argv[sys.argv.index("--") + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True); scene = bpy.context.scene; folder = f"{R}/Assets/Unquiet/{kind}"
bpy.ops.import_scene.fbx(filepath=folder + "/Hero.fbx", ignore_leaf_bones=False, automatic_bone_orientation=False)
rig = next(o for o in bpy.data.objects if o.type == "ARMATURE"); meshes = [o for o in bpy.data.objects if o.type == "MESH"]
for o in meshes:
    for slot in o.material_slots:
        m = slot.material; m.use_nodes = True; t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(folder + "/palette.png"); m.node_tree.nodes.active = t
def world(n): bpy.context.view_layer.update(); return rig.matrix_world @ rig.pose.bones[n].head
def aim(bone, child, to):
    pb = rig.pose.bones[bone]; head = world(bone); d = (world(child) - head).normalized(); q = d.rotation_difference(Vector(to).normalized())
    pb.matrix = rig.matrix_world.inverted() @ Matrix.Translation(head) @ q.to_matrix().to_4x4() @ Matrix.Translation(-head) @ rig.matrix_world @ pb.matrix
for s in "LR":
    m = 1 if world(f"J_Bip_{s}_UpperArm").x > 0 else -1
    big = kind == "kilnbrute" and m < 0
    if kind == "kilnbrute":
        aim(f"J_Bip_{s}_UpperArm", f"J_Bip_{s}_LowerArm", (m * (.66 if big else .55), .05, -.75)); aim(f"J_Bip_{s}_LowerArm", f"J_Bip_{s}_Hand", (m * (.24 if big else .05), -.30 if big else -.75, -.92 if big else -.45))
    else: aim(f"J_Bip_{s}_UpperArm", f"J_Bip_{s}_LowerArm", (m * .5, .0, -.86))
bpy.context.view_layer.update(); deps = bpy.context.evaluated_depsgraph_get(); pts = []
for o in meshes:
    e = o.evaluated_get(deps); me = e.to_mesh(); pts += [e.matrix_world @ v.co for v in me.vertices]; e.to_mesh_clear()
low = min(p.z for p in pts); high = max(p.z for p in pts) - low; rig.location.z -= low; print("HIGH", round(high, 3), "WIDE", round(max(p.x for p in pts) - min(p.x for p in pts), 3))
scene.render.engine = "BLENDER_WORKBENCH"; d = scene.display.shading; d.light = "FLAT"; d.color_type = "TEXTURE"; d.show_object_outline = True; d.object_outline_color = (0, 0, 0); d.show_cavity = True; d.cavity_type = "SCREEN"; d.curvature_ridge_factor = 0; d.curvature_valley_factor = 1.4
scene.view_settings.view_transform = "Standard"; scene.render.resolution_x, scene.render.resolution_y = 800, 900
world_ = bpy.data.worlds.new("w"); scene.world = world_; world_.color = (.6, .6, .62)
cam = bpy.data.cameras.new("c"); cam.type = "ORTHO"; c = bpy.data.objects.new("c", cam); scene.collection.objects.link(c); scene.camera = c
for name, way, at, size in (("q", (.55, -.83, .10), .5, 1.12), ("front", (0, -1, .05), .5, 1.12), ("q2", (-.65, -.76, .12), .5, 1.12), ("side", (-1, -.05, .05), .5, 1.12), ("back", (.25, 1, .15), .5, 1.12), ("head", (.35, -.93, .02), .83, .34)):
    way = Vector(way).normalized(); cam.ortho_scale = high * size; c.location = Vector((0, 0, high * at)) + way * 10; c.rotation_euler = way.to_track_quat("Z", "Y").to_euler()
    scene.render.filepath = f"{out}/{kind}-{name}.png"; bpy.ops.render.render(write_still=True)
