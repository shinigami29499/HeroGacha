"""The plain shapes under the light of Evamor's weapons: Eva's two equal swords, Mor's bow of twisted smoke. No handle, no guard, no wood (Design/cards/TWINS.md, second design of 29 December 2026; owner: "even more spritual weapon. this is too formed"). The VFX lead lays water, light and smoke over them or replaces them.
blender -b --factory-startup -P Tools/make_evamor_weapons.py -- <out folder>        writes Sword.fbx (for both hands), Bow.fbx and shapes.png
Metres of the game for Eva at 1 and Mor at .94; the origin is the place of the bone of the same name, the axes are those of the standing body: she looks to -Y, her left is +X, Z is up."""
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
    me = bpy.data.meshes.new(name); me.from_pydata(v, [], f); m = bpy.data.materials.new(f"N00_Evamor_{name}"); m.diffuse_color = (*colour, 1); me.materials.append(m); me.validate()
    import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); print("WEAPON", name, "open edges", sum(len(e.link_faces) != 2 for e in bm.edges), "triangles", sum(len(q.verts) - 2 for q in bm.faces)); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = name != "Sword"
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
def rope(points, r, n=6, closed=False):
    p = [U(q) for q in points]; k = len(p); rings = []; side = None
    for i in range(k):
        t = (p[(i + 1) % k] - p[i - 1] if closed else p[min(i + 1, k - 1)] - p[max(i - 1, 0)]).normalized(); side = side or t.cross(U((.3, .2, .9))); side = (side - t * side.dot(t)).normalized(); b = t.cross(side); x = max(.0008, r(i / (k - 1)))
        rings.append([p[i] + side * math.cos(a) * x + b * math.sin(a) * x for a in np.linspace(0, TAU, n, False)])
    return rings, closed
# the blade begins in the fist, is widest a hand further on, keeps its width and ends in a long point: .92 m, so that two of them do not touch the floor
LONG = .92; wide = lambda t: .029 * min(1, .35 + t / .10) ** .8 * min(1, (1 - t) / .22) ** .9 + .0006; along = np.r_[np.linspace(0, .10, 4), np.linspace(.10, .78, 6)[1:], np.linspace(.78, 1, 6)[1:]]
def blade(): return [[U((x * wide(t) * .26, -LONG * t + .045, z * wide(t))) for x, z in ((0, 1), (.55, .42), (.22, 0), (.55, -.42), (0, -1), (-.55, -.42), (-.22, 0), (-.55, .42))] for t in along]          # hollow along the middle, where the pale blue line runs
def core(side): return [[U((side * (.0052 + dx), -LONG * t + .045, dz)) for dx, dz in ((0, .0050 * k), (.0016, 0), (0, -.0050 * k), (-.0030, 0))] for t in np.linspace(.03, .90, 10) for k in [min(1, (.93 - t) / .25)]]
sword = made("Sword", [(blade(), False)], (.93, .98, 1)); line = bpy.data.materials.new("N00_Evamor_Sword_Core"); line.diffuse_color = (.55, .78, .98, 1)
inner = made("Core", [(core(1), False), (core(-1), False)], (.55, .78, .98)); inner.data.materials.clear(); inner.data.materials.append(line); bpy.ops.object.select_all(action="DESELECT"); inner.select_set(True); sword.select_set(True); bpy.context.view_layer.objects.active = sword; bpy.ops.object.join()
# the bow: strands of black smoke twisted round each other, thick round the fist, thin and loose at both open ends, which curl away like horns; a thin dark string
TALL = .60                                              # from the fist to each end
def limb(t, turn, off, wind=11):
    k = 2 * t - 1; h = abs(k); z = k * TALL * (1 - .05 * h ** 3); y = -.02 + .27 * h ** 1.5 - .10 * max(0, h - .80) / .20 * (h - .80) / .20; far = off * (.55 + .9 * math.sin(math.pi * min(1, h * 1.15)) + .5 * h ** 3); return U((math.cos(k * wind + turn) * far, y + math.sin(k * wind + turn) * far, z))
T = np.linspace(0, 1, 40); body_ = lambda u, r: r * (1 - abs(2 * u - 1) ** 1.35) ** .8 + .0010; tip = lambda k: U((0, .205, k * .50)); strands = []
for i in range(4): strands.append(rope([limb(t, i * TAU / 4, .019) for t in T], lambda u, i=i: body_(u, .0190 - .0022 * i), 6))
for k, t0, t1, turn_ in ((1, .60, .84, .4), (1, .74, .97, 2.2), (-1, .40, .15, 1.2), (-1, .26, .03, 3.0)): strands.append(rope([limb(t0 + (t1 - t0) * u, turn_ + 2 * u, .024 + .040 * u ** 2, 7) + U((0, -.020 * u ** 2, k * .015 * u)) for u in np.linspace(0, 1, 12)], lambda u: .0080 * (1 - u) ** .8 * min(1, .3 + 4 * u) + .0008, 5))       # wisps that come loose
strands += [rope([U((0, -.018 + .012 * math.sin(a * 2), z)) for a, z in zip(np.linspace(0, 6, 9), np.linspace(-.085, .085, 9))], lambda u: .0215 * math.sin(math.pi * (.12 + .76 * u)), 8), rope([tip(-1), U((0, .205, 0)), tip(1)], lambda u: .0022, 4)]
bow = made("Bow", strands, (.05, .05, .07))
for o in (sword, bow):
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.ops.export_scene.fbx(filepath=os.path.join(out, o.name + ".fbx"), use_selection=True, object_types={"MESH"}, bake_anim=False, use_mesh_modifiers=False, path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)
sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_object_outline = True; sc.view_settings.view_transform = "Standard"; sc.world = bpy.data.worlds.new("w"); sc.world.color = (.27, .30, .28); sc.render.resolution_x, sc.render.resolution_y = 1500, 700
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.9; cam.location = (5, 0, 0); cam.rotation_euler = U((-1, 0, 0)).to_track_quat("-Z", "Y").to_euler()
sword.location = (0, -.20, 0); bow.location = (0, .55, 0); sc.render.filepath = os.path.join(out, "shapes.png"); bpy.ops.render.render(write_still=True)
