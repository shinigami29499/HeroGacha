"""blender -b --factory-startup -P Tools/drafts/lineup.py -- <worktree> <picture.png> <body> [<body> ...]
Bodies from their finished files side by side at the size the game shows them beside each other: each with the bones of its build (bones.txt, Builds.cs), arms lowered,
painted with its own pictures. A body is a folder under Assets ("Design" is Lin, "Unquiet/soldier"). Flat light and a line, only to judge sizes and dress."""
import bpy, math, os, sys
from mathutils import Matrix, Vector
args = sys.argv[sys.argv.index("--") + 1:]; R, out, bodies = args[0], args[1], args[2:]
sys.path.insert(0, R + "/Tools"); sys.dont_write_bytecode = True
import unquiet_parts as P
bpy.ops.wm.read_factory_settings(use_empty=True); scene = bpy.context.scene

def stand(name, x):
    folder = f"{R}/Assets/{name}"; before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=folder + "/Hero.fbx", ignore_leaf_bones=False, automatic_bone_orientation=False)
    got = [o for o in bpy.data.objects if o not in before]; rig = next(o for o in got if o.type == "ARMATURE"); meshes = [o for o in got if o.type == "MESH"]
    pictures = dict(l.strip().split("=", 1) for l in open(folder + "/materials.txt", encoding="utf-8-sig") if "=" in l)
    for o in meshes:
        for slot in o.material_slots:
            m = slot.material; png = pictures.get(m.name.split(".0")[0]) if m else None
            if not png or not os.path.exists(f"{folder}/{png}"): continue
            m.use_nodes = True; t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(f"{folder}/{png}"); m.node_tree.nodes.active = t
    built = 2 if any(l.strip() == "build 2" for l in open(folder + "/bones.txt", encoding="utf-8-sig")) else 1; table = P.SIZE2 if built == 2 else P.SIZE
    size = {}
    def walk(pb, up):
        own = table.get(pb.name[6:], up) if pb.name.startswith("J_Bip_") else up; size[pb.name] = own; pb.scale = (own / up,) * 3
        for c in pb.children: walk(c, own)
    for pb in rig.pose.bones:
        if not pb.parent: walk(pb, 1)
    bpy.context.view_layer.update()
    for k in "LR":
        pb = rig.pose.bones[f"J_Bip_{k}_UpperArm"]; head = rig.matrix_world @ pb.head; side = 1 if head.x > 0 else -1
        turn = Matrix.Translation(head) @ Matrix.Rotation(side * math.radians(62), 4, "Y") @ Matrix.Translation(-head)
        pb.matrix = rig.matrix_world.inverted() @ turn @ rig.matrix_world @ pb.matrix; bpy.context.view_layer.update()
    deps = bpy.context.evaluated_depsgraph_get(); low = high = None
    for o in meshes:
        e = o.evaluated_get(deps); me = e.to_mesh()
        for v in me.vertices:
            z = (e.matrix_world @ v.co).z; low = z if low is None else min(low, z); high = z if high is None else max(high, z)
        e.to_mesh_clear()
    rig.location.z -= low; rig.location.x += x; print("TALL", name, round(high - low, 3))

step = 1.15
for i, name in enumerate(bodies): stand(name, (i - (len(bodies) - 1) / 2) * step)
scene.render.engine = "BLENDER_WORKBENCH"; d = scene.display.shading
d.light = "STUDIO"; d.color_type = "TEXTURE"; d.show_object_outline = True; d.object_outline_color = (0, 0, 0)
scene.view_settings.view_transform = "Standard"
scene.world = bpy.data.worlds.new("w"); scene.world.color = (.82, .82, .84)
wide = len(bodies) * step + .2; high = 2.5
cam = bpy.data.cameras.new("c"); cam.type = "ORTHO"; cam.ortho_scale = wide
c = bpy.data.objects.new("c", cam); scene.collection.objects.link(c); scene.camera = c
way = Vector((-.22, -1, .24)).normalized(); c.location = Vector((0, 0, .95)) + way * 10; c.rotation_euler = way.to_track_quat("Z", "Y").to_euler()
scene.render.resolution_x = 2400; scene.render.resolution_y = int(2400 * high / wide); scene.render.filepath = out
bpy.ops.render.render(write_still=True); print("PICTURE", out)
