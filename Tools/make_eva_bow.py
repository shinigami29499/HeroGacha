"""Eva's bow: thorned black limbs, a long upper one and a shorter lower one, a thin string, and the black ribbon tied round the grip with its two tails (owner's sheet of 1 January 2027, the bow at 1.4 m).
blender -b --factory-startup -P Tools/make_eva_bow.py -- <out folder>        writes Bow.fbx and shapes.png
Metres of the game; the origin is the place of the bone Bow in her left hand, the axes are those of the standing body: she looks to -Y, her left is +X, Z is up. The belly of the bow looks to -Y (the way she shoots), the string is on the +Y side. The game hides this shape while it draws its own light bow, so the ribbon is part of the shape, not a bone."""
import math, os, sys
import bpy
import numpy as np
from mathutils import Vector as U
out = os.path.abspath(sys.argv[sys.argv.index("--") + 1]); os.makedirs(out, exist_ok=True); bpy.ops.wm.read_factory_settings(use_empty=True); TAU = math.tau
def made(name, groups, colour):
    """groups: lists of rings; every one becomes a closed skin."""
    v, f = [], []
    for rings, closed in groups:
        n, o, R = len(rings[0]), len(v), len(rings); v += [tuple(p) for r in rings for p in r]
        f += [tuple(o + i for i in (a * n + b, a * n + (b + 1) % n, (a + 1) % R * n + (b + 1) % n, (a + 1) % R * n + b)) for a in range(R if closed else R - 1) for b in range(n)]
        if not closed: f += [tuple(o + b for b in reversed(range(n))), tuple(o + (R - 1) * n + b for b in range(n))]
    me = bpy.data.meshes.new(name); me.from_pydata(v, [], f); m = bpy.data.materials.new(f"N00_Eva_{name}"); m.diffuse_color = (*colour, 1); me.materials.append(m); me.validate()
    import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); print("WEAPON", name, "open edges", sum(len(e.link_faces) != 2 for e in bm.edges), "triangles", sum(len(q.verts) - 2 for q in bm.faces)); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
def rope(points, r, n=6):
    p = [U(q) for q in points]; k = len(p); rings = []; side = None
    for i in range(k):
        t = (p[min(i + 1, k - 1)] - p[max(i - 1, 0)]).normalized(); side = side or t.cross(U((.3, .2, .9))); side = (side - t * side.dot(t)).normalized(); b = t.cross(side); x = max(.0006, r(i / (k - 1)))
        rings.append([p[i] + side * math.cos(a) * x + b * math.sin(a) * x for a in np.linspace(0, TAU, n, False)])
    return rings, False
def flat(points, wide, thick=.0012):
    """A flat ribbon: four points round every place, wide across x."""
    p = [U(q) for q in points]; k = len(p); rings = []
    for i in range(k):
        w = wide(i / (k - 1)); rings.append([p[i] + U(q) for q in ((w, 0, thick), (-w, 0, thick), (-w, 0, -thick), (w, 0, -thick))])
    return rings, False
UP, DOWN = .90, .50                                       # from the fist to the tips
def spine(z):
    h = z / (UP if z > 0 else DOWN); return U((0, -.035 + .30 * abs(h) ** 1.7 * (1.08 if z > 0 else 1) + (.05 * abs(h) ** 4 if z > 0 else 0), z))
def width(z):
    h = abs(z) / (UP if z > 0 else DOWN); return (.022 + .006 * math.sin(h * 18)) * (1 - h) ** .7 + .0035 if abs(z) > .06 else .024
zs = np.r_[np.linspace(-DOWN, -.06, 14), np.linspace(-.06, .06, 3)[1:-1], np.linspace(.06, UP, 24)]
parts = [rope([spine(z) for z in zs], lambda t: width(zs[min(len(zs) - 1, int(round(t * (len(zs) - 1))))]), 8)]
# the thorns: cones on both sides of the limbs, the long ones at the upper limb, all leaning to the tip
for i, (z, side, ln) in enumerate([(.16, 1, .075), (.24, -1, .060), (.38, 1, .085), (.50, -1, .070), (.63, 1, .075), (.76, -1, .060), (-.14, 1, .060), (-.26, -1, .060), (-.38, 1, .055)]):
    base = spine(z); d = U((side, -.30, .55 if z > 0 else -.55)).normalized(); parts.append(rope([base + d * -.004, base + d * (ln * .45), base + d * ln], lambda t, w=width(z): w * .9 * (1 - t) ** 1.2 + .0008, 6))
tips = (spine(UP) + U((0, .018, .06)), spine(-DOWN) + U((0, .012, -.04)))
parts.append(rope([spine(UP), tips[0]], lambda t: .004 * (1 - t) + .0006, 5)); parts.append(rope([spine(-DOWN), tips[1]], lambda t: .004 * (1 - t) + .0006, 5))
parts.append(rope([tips[0], (tips[0] + tips[1]) / 2 + U((0, -.005, 0)), tips[1]], lambda t: .0016, 4))          # the string
wood = made("Bow", [(r, False) for r, _ in parts], (.07, .07, .12))
# the ribbon round the grip: a knot, two loops, two tails; a soft black of its own
K = U((0, -.062, .075)); loops = [flat([K + U((s * .004, -.002, .004)), K + U((s * .030, -.012, .028)), K + U((s * .062, -.016, .030)), K + U((s * .048, -.010, .002)), K + U((s * .012, -.003, .000))], lambda t: .010 + .006 * math.sin(math.pi * t)) for s in (1, -1)]
tails = [flat([K + U((s * .004 * (1 + j), -.010 * j * .4, -.020 * j)) for j in range(7)], lambda t: .009 * (1 - .3 * t), .0012) for s in (1, -1)]
tails = [flat([K + U((s * (.006 + .012 * j / 6), -.006 - .004 * math.sin(j), -.020 - .048 * j)) for j in range(7)], lambda t: .009 * (1 - .25 * t), .0010) for s in (1, -1)]
knot = rope([K + U((-.012, -.006, 0)), K + U((0, -.012, 0)), K + U((.012, -.006, 0))], lambda t: .0095 * math.sin(math.pi * (.2 + .6 * t)) + .002, 6)
ribbon = made("Ribbon", [(r, False) for r, _ in loops + tails + [knot]], (.05, .05, .08))
bpy.ops.object.select_all(action="DESELECT"); wood.select_set(True); ribbon.select_set(True); bpy.context.view_layer.objects.active = wood; bpy.ops.object.join(); bow = bpy.context.view_layer.objects.active; bow.name = "Bow"; bow.data.name = "Bow"
bpy.ops.object.select_all(action="DESELECT"); bow.select_set(True); bpy.ops.export_scene.fbx(filepath=os.path.join(out, "Bow.fbx"), use_selection=True, object_types={"MESH"}, bake_anim=False, use_mesh_modifiers=False, path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)
sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_object_outline = True; sc.view_settings.view_transform = "Standard"; sc.world = bpy.data.worlds.new("w"); sc.world.color = (.85, .85, .85); sc.render.resolution_x, sc.render.resolution_y = 600, 900
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"; cam.data.ortho_scale = 1.6; cam.location = (5, 0, .2); cam.rotation_euler = U((-1, 0, 0)).to_track_quat("-Z", "Y").to_euler()
sc.render.filepath = os.path.join(out, "shapes.png"); bpy.ops.render.render(write_still=True)
