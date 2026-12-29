"""make_wolf.py : builds the dark wolf, Mor's true form, from the numbers of wolf_shape.py: skeleton, one skinned mesh, palette and the FBX.
blender -b --factory-startup -P Tools/make_wolf.py -- <out folder> [folder for pictures]
Writes Hero.fbx (armature with Wolf_Root ... and the mesh "Wolf"), palette.png and materials.txt. It has no humanoid avatar and no bones.txt: Assets/Game/WolfBody.cs moves it by the names of its bones. One unit is one metre, it stands on the floor and looks to -Y (Unity: +Z)."""
import math, os, sys
import bpy, bmesh
import numpy as np
from mathutils import Vector
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here); sys.dont_write_bytecode = True
import wolf_shape as S
args = sys.argv[sys.argv.index("--") + 1:]; folder = os.path.abspath(args[0]); review = os.path.abspath(args[1]) if len(args) > 1 else None; os.makedirs(folder, exist_ok=True); bpy.ops.wm.read_factory_settings(use_empty=True)
skin = S.build(.0105); names = list(S.SHADED)
# ---------------------------------------------------------------- palette: every colour runs from its shade (below) to its light (above), as in hero_base.py
size, cell = 512, 128; a = np.ones((size, size, 4), np.float32); up = np.linspace(-.04, 1.04, cell); rgb = lambda c: [int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]
for i, n in enumerate(names):
    base, dark, light = map(rgb, S.SHADED[n]); x, y = i % 4 * cell, i // 4 * cell
    for ch in range(3): a[y:y + cell, x:x + cell, ch] = np.interp(up, [0, .46, .60, 1], [dark[ch], base[ch], base[ch], light[ch]])[:, None]
im = bpy.data.images.new("palette", size, size); im.pixels.foreach_set(a.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save()
KINDS = ["CLOTH", "HAIR", "EYE"]; mats = []
for k in KINDS:
    m = bpy.data.materials.new(f"N00_Wolf_{k}"); m.use_nodes = True; t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = im; b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); m.node_tree.links.new(t.outputs[0], b.inputs[0]); m.node_tree.nodes.active = t; mats.append(m)
open(os.path.join(folder, "materials.txt"), "w", encoding="utf-8").write("\n".join(f"N00_Wolf_{k}=palette.png" for k in KINDS))
# ---------------------------------------------------------------- skeleton
arm = bpy.data.armatures.new("Wolf_Skeleton"); rig = bpy.data.objects.new("Wolf_Skeleton", arm); bpy.context.scene.collection.objects.link(rig); bpy.context.view_layer.objects.active = rig; bpy.ops.object.mode_set(mode="EDIT")
for n, p in S.J.items():
    kids = [q for q, u in S.UP.items() if u == n]; b = arm.edit_bones.new("Wolf_" + n); b.head = p; to = S.J[kids[0]] if kids else p + (p - S.J[S.UP[n]]) * .6; b.tail = to if np.linalg.norm(to - p) > .01 else p + np.array([0, -.05, 0])
    if S.UP[n]: b.parent = arm.edit_bones["Wolf_" + S.UP[n]]
bpy.ops.object.mode_set(mode="OBJECT")
# ---------------------------------------------------------------- mesh: the skin gets fewer corners where it is flat, the locks stay
def mesh(name, first, last, faces):
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in S.V[first:last]], [], [tuple(i - first for i in S.F[f]) for f in faces]); [me.materials.append(m) for m in mats]; uv = me.uv_layers.new(name="UVMap").data
    for p, f in zip(me.polygons, faces):
        p.material_index = KINDS.index(S.KIND[f]); p.use_smooth = True; i = names.index(S.C[f])
        for l in p.loop_indices: v = me.loops[l].vertex_index + first; q = S.V[v]; uv[l].uv = ((i % 4 + .5 + .33 * math.sin(q[0] * 9 + q[1] * 7 + q[2] * 8)) / 4, (i // 4 + .08 + .84 * S.T[v]) / 4)
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    for n in S.J: o.vertex_groups.new(name="Wolf_" + n)
    for v in range(first, last):
        for n, x in S.W[v].items(): o.vertex_groups["Wolf_" + n].add([v - first], x, "REPLACE")
    return o
own = [k for k, f in enumerate(S.F) if f[0] < skin]; rest = [k for k, f in enumerate(S.F) if f[0] >= skin]; one, two = mesh("Wolf", 0, skin, own), mesh("Fur", skin, len(S.V), rest)
d = one.modifiers.new("fewer", "DECIMATE"); d.ratio = .30; d.use_collapse_triangulate = True; bpy.context.view_layer.objects.active = one; bpy.ops.object.modifier_apply(modifier="fewer")
for o in (one, two): o.select_set(True)
bpy.context.view_layer.objects.active = one; bpy.ops.object.join(); one.vertex_groups.active_index = 0; bpy.ops.object.vertex_group_limit_total(group_select_mode="ALL", limit=4); bpy.ops.object.vertex_group_normalize_all(group_select_mode="ALL", lock_active=False)
bm = bmesh.new(); bm.from_mesh(one.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); print("WOLF", len(bm.verts), "corners", sum(len(f.verts) - 2 for f in bm.faces), "triangles, open edges", sum(len(e.link_faces) != 2 for e in bm.edges), "bones", len(arm.bones)); bm.to_mesh(one.data); bm.free()
one.parent = rig; one.modifiers.new("rig", "ARMATURE").object = rig; loose = sum(not v.groups for v in one.data.vertices); print("WOLF corners without a bone", loose)
bpy.ops.object.select_all(action="DESELECT"); rig.select_set(True); one.select_set(True)
bpy.ops.export_scene.fbx(filepath=os.path.join(folder, "Hero.fbx"), use_selection=True, object_types={"ARMATURE", "MESH"}, add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False, mesh_smooth_type="OFF", path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)
if review:
    os.makedirs(review, exist_ok=True); sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "TEXTURE"; sh.show_object_outline = True; sh.object_outline_color = (.06, .04, .09); sc.view_settings.view_transform = "Standard"; sc.world = bpy.data.worlds.new("w"); sc.world.color = (.27, .32, .28); sh.background_type = "WORLD"; sc.display.render_aa = "8"
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"; s_ = math.radians(44)
    def shot(name, way, mid, wide, size=(1100, 900)): sc.render.resolution_x, sc.render.resolution_y = size; way = Vector(way).normalized(); cam.location = Vector(mid) + way * 6; cam.rotation_euler = (-way).to_track_quat("-Z", "Y").to_euler(); cam.data.ortho_scale = wide; sc.render.filepath = os.path.join(review, name + ".png"); bpy.ops.render.render(write_still=True)
    def pose(turns):
        for b in rig.pose.bones: b.rotation_mode = "XYZ"; b.rotation_euler = (0, 0, 0)
        bpy.context.view_layer.update()
        for n, deg_ in turns.items():                     # degrees round the axis through both sides: plus lifts what lies in front
            b = rig.pose.bones["Wolf_" + n]; at = b.head.copy(); from mathutils import Matrix; b.matrix = Matrix.Translation(at) @ Matrix.Rotation(math.radians(-deg_), 4, "X") @ Matrix.Translation(-at) @ b.matrix; bpy.context.view_layer.update()
    shot("side", (1, 0, .03), (0, .15, .70), 2.75, (1400, 900)); shot("front", (.05, -1, .05), (0, 0, .72), 1.75, (700, 900)); shot("back", (.7, .75, .25), (0, .15, .70), 2.2); shot("face", (.75, -.66, .12), (0, -.86, 1.17), .72, (900, 900)); shot("game", (-.5 * math.cos(s_), -.86 * math.cos(s_), math.sin(s_)), (0, 0, .70), 2.6)
    pose(dict(Hips=-14, Spine_1=10, Neck_0=12, Head=-8, Jaw=-26, UpperArm_L=48, LowerArm_L=-20, UpperArm_R=62, LowerArm_R=-34, Thigh_L=-46, Shin_L=18, Hock_L=-24, Thigh_R=-34, Shin_R=10, Hock_R=-20, Tail_0=16, Tail_2=10)); shot("leap", (1, -.25, .25), (0, .15, .80), 3.0, (1400, 900)); shot("leap-face", (.8, -.62, .10), (0, -.90, 1.25), .95, (900, 900))
