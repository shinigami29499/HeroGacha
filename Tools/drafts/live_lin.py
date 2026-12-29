"""live_lin.py : builds Lin like show_form.py, in a visible Blender window, renders the same pictures, then leaves her standing in the viewport, seen from the three-quarter angle of face3.png, for the owner to watch.
blender --factory-startup -P Tools/drafts/live_lin.py -- <builder.py> <hero.vrm> <folder for the files> <folder for the pictures>"""
import os, sys, math
import bpy
from mathutils import Vector
here = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ns = {"__name__": "__main__", "__file__": os.path.join(here, "show_form.py")}
exec(compile(open(ns["__file__"], encoding="utf-8").read(), ns["__file__"], "exec"), ns)
g = ns["g"]; got = ns["put"](g["frame_of"](g["REST"], True))
for o in bpy.data.objects:                                                # the rig and the builder's own meshes would stand inside the posed copy
    if o not in got and o.type in {"MESH", "ARMATURE", "EMPTY"}: o.hide_set(True)
head = ns["head"]; way = Vector((-.62, -.78, .10)).normalized()
for w in bpy.context.window_manager.windows:
    for a in w.screen.areas:
        if a.type != "VIEW_3D": continue
        s = a.spaces.active; s.shading.type = "MATERIAL"; s.overlay.show_floor = False; s.overlay.show_axis_x = s.overlay.show_axis_y = False
        r = s.region_3d; r.view_perspective = "PERSP"; r.view_location = Vector((0, 0, head)); r.view_rotation = (-way).to_track_quat("-Z", "Y"); r.view_distance = .9
print("LIVE Lin shown in the 3D view, three-quarter close-up")
