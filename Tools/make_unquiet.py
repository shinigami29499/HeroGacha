"""Builds the Unquiet, the enemies, on the skeleton of our hero. Shapes and colours: unquiet_parts.py. Look: Design/unquiet/UNQUIET.md.
blender -b --factory-startup -P Tools/make_unquiet.py -- Assets/Design/Hero.fbx Assets/Unquiet [folder for pictures]
Makes one folder for each (parts.KINDS; or only those named after the folder for pictures) that loads like any other body (Vrm.Of): Hero.fbx with one mesh "Body", bones.txt, materials.txt, palette.png.
One material each, no face, no hair, no cloth bones. The picture has 16 fields side by side, each from shadow (below) over the plain colour to light (above), as on the heroes.
Field 6 is their cold light and has to glow in the game; fields 9 to 15 are the seven lights in the chest of the Lantern Eater."""
import math, os, sys
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here); sys.dont_write_bytecode = True
import unquiet_parts as parts
import golden_parts                                  # adds the three soldiers of the golden kingdom to the tables of unquiet_parts
import kingdom_ranged                                # and the mage and the archer of each kingdom
import captain_parts                                 # and the captain of the silver kingdom, a mini boss
import brute_parts                                   # and the Kiln Brute, a demon

args = sys.argv[sys.argv.index("--") + 1:]
source, home = os.path.abspath(args[0]), os.path.abspath(args[1]); review = os.path.abspath(args[2]) if len(args) > 2 and args[2] != "-" else None          # "-": no pictures, but kinds may be named after it


def soften(body, finer, flat=False):
    """One step finer and rounder, so the edges are as soft as those of the heroes."""
    bpy.context.view_layer.objects.active = body; body.select_set(True)
    if finer:
        m = body.modifiers.new("Soft", "SUBSURF"); m.levels = m.render_levels = 1; m.uv_smooth = "NONE"; m.boundary_smooth = "PRESERVE_CORNERS"
        bpy.ops.object.modifier_apply(modifier="Soft")
    me = body.data
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = not flat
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

def build(kind, picture=False):
    """The file for the game carries the body turned round (Shape.turned); the pictures show it looking to the right."""
    folder = os.path.join(home, kind); os.makedirs(folder, exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=source, ignore_leaf_bones=False, automatic_bone_orientation=False)
    rig = next(o for o in bpy.data.objects if o.type == "ARMATURE")
    for o in [o for o in bpy.data.objects if o is not rig]: bpy.data.objects.remove(o)
    # hair, skirt and tassels have nothing to carry here
    bpy.context.view_layer.objects.active = rig; rig.select_set(True); bpy.ops.object.mode_set(mode="EDIT")
    for b in [b for b in rig.data.edit_bones if not b.name.startswith(("J_Bip_", "J_Adj_", "Fix_")) or b.name[6:] in ("ElbowIn", "KneeFront", "Butt", "HipFront", "Armpit", "Scapula", "Pec", "Wrist")]:          # the heroes' finer joint helpers: a soldier does without them
        if not any(c.name.startswith("J_Bip_") for c in b.children_recursive): rig.data.edit_bones.remove(b)
    bpy.ops.object.mode_set(mode="OBJECT")
    joints = {b.name[6:]: tuple(rig.matrix_world @ b.head_local) for b in rig.data.bones if b.name.startswith("J_Bip_")}
    s = parts.MAKE[kind](joints)
    if not picture or kind in parts.AS_GAME: s.turned()

    grown = s.grown(); m = bpy.data.materials.new("N00_Unquiet_PLAIN"); made = []
    for rough in (False, True):                        # the soft pieces and those that stay rough, joined afterwards
        take = [k for k in range(len(s.F)) if (k in s.rough) == rough]; used = sorted({i for k in take for i in s.F[k]}); new = {i: n for n, i in enumerate(used)}
        if not take: continue
        me = bpy.data.meshes.new("Body"); me.from_pydata([grown[i] for i in used], [], [[new[i] for i in s.F[k]] for k in take]); me.update(); me.materials.append(m); uv = me.uv_layers.new(name="UVMap")
        for p, k in zip(me.polygons, take):
            for l in p.loop_indices: uv.data[l].uv = ((s.C[k] + .5) / 16, .5)
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
        o = bpy.data.objects.new("Body", me); bpy.context.scene.collection.objects.link(o); groups = {n: o.vertex_groups.new(name="J_Bip_" + n) for n in sorted({n for i in used for n in s.W[i]})}
        for i in used:
            for n, v in s.W[i].items(): groups[n].add([new[i]], v, "REPLACE")
        soften(o, not rough, kind in parts.FLAT); made.append(o)
    bpy.ops.object.select_all(action="DESELECT")
    for o in made: o.select_set(True)
    body = bpy.context.view_layer.objects.active = made[0]
    if len(made) > 1: bpy.ops.object.join()
    body.name = "Body"; me = body.data; me.name = "Body"; body.parent = rig; body.matrix_parent_inverse = rig.matrix_world.inverted()
    paint(body); body.modifiers.new("Armature", "ARMATURE").object = rig

    im = bpy.data.images.new("palette", 128, 64, alpha=True); px = np.ones((64, 128, 4), np.float32); up = np.linspace(0, 1, 64)
    for c, h in enumerate(parts.PALETTE.get(kind, parts.COLOURS)):
        base = np.array([int(h[k:k + 2], 16) / 255 for k in (0, 2, 4)]); dark, light = (base, base) if c in parts.PLAIN else (base * (.56, .52, .64), np.clip(base * (1.16, 1.16, 1.14) + .015, 0, 1))
        for ch in range(3): px[:, c * 8:c * 8 + 8, ch] = np.interp(up, [0, .42, .60, 1], [dark[ch], base[ch], base[ch], light[ch]])[:, None]
    im.pixels.foreach_set(px.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save()
    m.use_nodes = True
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = im; t.interpolation = "Linear"
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); m.node_tree.links.new(t.outputs[0], b.inputs[0]); m.node_tree.nodes.active = t
    if picture: return show(kind, rig, joints)
    with open(os.path.join(folder, "materials.txt"), "w", encoding="utf-8") as f: f.write("N00_Unquiet_PLAIN=palette.png")
    with open(os.path.join(os.path.dirname(source), "bones.txt"), encoding="utf-8") as f: lines = [l for l in f if not l.startswith("build ")]          # the hero may have a newer build (Joints.cs) than a body here
    if kind in parts.GROWN: lines.append(("" if lines[-1].endswith("\n") else "\n") + "build 2\n")          # the soldiers have the second build (Builds.cs)
    with open(os.path.join(folder, "bones.txt"), "w", encoding="utf-8", newline="\n") as f: f.writelines(lines)
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, "Hero.fbx"), object_types={"ARMATURE", "MESH"}, add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False,
                             mesh_smooth_type="OFF", path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)
    print("UNQUIET", kind, len(me.polygons), "triangles", len(rig.data.bones), "bones")

# ---------------------------------------------------------------- pictures in the build of the fight: the real moves of the game, line and shading as on the heroes
def show(kind, rig, joints):
    from mathutils import Quaternion
    os.makedirs(review, exist_ok=True); names = {b.name: b for b in rig.data.bones}; J = {n: rig.matrix_world @ b.head_local for n, b in names.items()}; small = {}
    def place(b):
        up = small.get(b.parent.name) if b.parent else None; size = parts.sizes(kind).get(b.name[6:]) if b.name.startswith("J_Bip_") else None; size = size or (up[1] if up else 1)
        small[b.name] = (up[0] + (J[b.name] - J[b.parent.name]) * up[1] if up else J[b.name].copy(), size)
        for c in b.children: place(c)
    for b in rig.data.bones:
        if not b.parent: place(b)
    low = small["J_Bip_L_Foot"][0].z - J["J_Bip_L_Foot"].z * small["J_Bip_L_Foot"][1]; small = {n: (Vector((p.x, p.y, p.z - low)), z) for n, (p, z) in small.items()}
    g = dict(bpy=bpy, bmesh=bmesh, np=np, math=math, os=os, Vector=Vector, Matrix=Matrix, Quaternion=Quaternion, JOINT=J, SMALL=small, SIZES={n: z for n, (_, z) in small.items()}, floor_=low, rig=rig, here=here, folder=os.path.join(home, kind), cam=None)
    for f in ("hero_view.py", "play_moves.py"): exec(compile(open(os.path.join(here, f), encoding="utf-8").read(), f, "exec"), g)
    for k in ("Guard", "Sink"): g["STILL"][k] = dict(g["STILL"][k], **{a: np.array(v, float) if isinstance(v, tuple) else v for a, v in parts.STANCE.get(kind, {}).items()})
    body = g["BODY"] = g["Body"](True); one = bpy.data.objects["Body"]; one.hide_render = True; bpy.context.view_layer.update(); s_ = math.radians(44); game = lambda a: (math.sin(math.radians(a)) * math.cos(s_), -math.cos(math.radians(a)) * math.cos(s_), math.sin(s_))
    def picture(name, pose, views, size=(520, 620)):
        body.pose(pose); got = g["drawn"](one, g["skinned"](one, body.frame())); g["stage"](size)
        for tag, way, high, ortho in views: g["shot"](os.path.join(review, f"{kind}-{name}{tag}.png"), way, (0, 0, 1.08 if kind == "caster" else .95), high, ortho)
        for o in got: bpy.data.objects.remove(o)
    # she looks to -y, the enemy to its left or right on the screen: 90 is the view from its right side
    stand = g["idle"](0); tall = {"fighter": 2.1, "caster": 2.75}.get(kind, 2.35)
    picture("stand", stand, [("-front", (0, -1, .05), tall, True), ("-quarter", (-.7, -.7, .1), tall, True), ("-side", (-1, 0, .05), tall, True), ("-back", (.3, 1, .1), tall, True), ("-game", game(-90), 2.6, False), ("-game-front", game(-35), 2.6, False)])
    picture("stand-real", stand, [("", game(-90), 2.6, False)], (150, 150))
    picture("run", g["run"](.1), [("", game(-90), 2.6, False)])
    if kind == "shield": picture("block", g["STILL"]["ShieldBlock"], [("", game(-90), 2.6, False), ("-front", (0, -1, .05), tall, True)])
    for name, w, h, l in (("hit3", .5, .1, .7), ("hit9", .56, .1, .6), ("hit8", .54, .12, .65), ("hit7", .6, .12, .7)):
        for i, t in enumerate((w * .55, w * .86, w + .02, w + h + l * .4)): picture(f"{name}-{i}", g["strike"](name, w, h, l, t), [("", game(-90), 2.9, False)], (420, 420))

for kind in args[3:] or parts.KINDS:          # the soldiers and the captain only when named
    build(kind)
    if review: build(kind, picture=True)
