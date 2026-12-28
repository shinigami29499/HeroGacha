"""The plain shapes under the light of Evamor's weapons: Eva's sword and ring, Mor's bow. No handle, no guard, no wood (Design/cards/TWINS.md; owner: "even more spritual weapon. this is too formed"). The VFX lead lays water, light and smoke over them or replaces them.
blender -b --factory-startup -P Tools/make_evamor_weapons.py -- <out folder>        writes Sword.fbx, Ring.fbx, Bow.fbx and shapes.png
Metres of the game for Eva at 1 and Mor at .892; the origin is the place of the bone of the same name, the axes are those of the standing body: she looks to -Y, her left is +X, Z is up."""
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
# the blade gathers out of the fist, is widest a hand further on and ends in a long point: 1.15 m, longer than a real one (owner: "the sword can be longer")
wide = lambda t: .027 * min(1, t / .16) ** .7 * (1 - max(0, (t - .45) / .55) ** 2.0) + .0008; along = np.r_[np.linspace(0, .16, 5), np.linspace(.16, 1, 12)[1:]]
sword = made("Sword", [([[U((x * wide(t) * .30, -1.15 * t + .05, z * wide(t))) for x, z in ((0, 1), (1, 0), (0, -1), (-1, 0))] for t in along], False)], (.92, .97, 1))
# the ring turns before her open left hand, across the way of the palm: .58 m, thick and thin in turns
A = np.linspace(0, TAU, 48, False); circle = [U((math.cos(a) * .29, math.sin(a) * .29, .010 * math.sin(3 * a))) for a in A]
ring = made("Ring", [rope(circle, lambda u: .0095 + .0045 * math.sin(u * TAU * 2), 6, True), rope([p * (.915 + .03 * math.sin(4 * a)) + U((0, 0, .012 * math.cos(3 * a))) for p, a in zip(circle, A)], lambda u: .0040, 4, True)], (.92, .97, 1))
# the bow: three strands of smoke that wind round each other, thick in the fist, loose at both ends; a thin string
def limb(t, turn, off): z = (t - .5) * 1.18; y = -.02 + .30 * abs(2 * t - 1) ** 1.7 - .05 * max(0, abs(2 * t - 1) - .85) / .15; far = off * (.35 + 1.2 * abs(2 * t - 1) ** 2); return U((math.cos(t * 13 + turn) * far, y + math.sin(t * 13 + turn) * far, z))
T = np.linspace(0, 1, 28); tip = lambda k: U((0, .275, k * .56))
bow = made("Bow", [rope([limb(t, i * TAU / 3, .016) for t in T], lambda u, i=i: .0165 * (1 - abs(2 * u - 1) ** 1.6) + .0015, 5) for i in range(3)] + [rope([tip(-1), U((0, .275, 0)), tip(1)], lambda u: .0022, 4)], (.05, .05, .07))
for o in (sword, ring, bow):
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.ops.export_scene.fbx(filepath=os.path.join(out, o.name + ".fbx"), use_selection=True, object_types={"MESH"}, bake_anim=False, use_mesh_modifiers=False, path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)
sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_object_outline = True; sc.view_settings.view_transform = "Standard"; sc.world = bpy.data.worlds.new("w"); sc.world.color = (.27, .30, .28); sc.render.resolution_x, sc.render.resolution_y = 1500, 700
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.9; cam.location = (5, 0, 0); cam.rotation_euler = U((-1, 0, 0)).to_track_quat("-Z", "Y").to_euler()
sword.location = (0, -.28, 0); ring.location = (0, .30, 0); ring.rotation_euler = (0, math.radians(75), 0); bow.location = (0, .85, 0); sc.render.filepath = os.path.join(out, "shapes.png"); bpy.ops.render.render(write_still=True)
