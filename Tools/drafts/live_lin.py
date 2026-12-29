"""live_lin.py : Lin in a visible Blender window for the owner to watch, in two steps, because the builder resets Blender and a window does not survive that.
1. blender -b --factory-startup -P Tools/drafts/live_lin.py -- <builder.py> <hero.vrm> <folder for the files> <folder for the pictures>
   builds and renders like show_form.py and saves live.blend beside the pictures.
2. blender <folder for the pictures>/live.blend -P Tools/drafts/live_lin.py
   shows her standing in the viewport, seen from the three-quarter angle of face3.png."""
import os, sys
import bpy
from mathutils import Vector
if bpy.app.background:
    here = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    ns = {"__name__": "__main__", "__file__": os.path.join(here, "show_form.py")}
    exec(compile(open(ns["__file__"], encoding="utf-8").read(), ns["__file__"], "exec"), ns)
    g = ns["g"]; got = ns["put"](g["frame_of"](ns["rest"], True))          # play_moves puts its own REST over the builder's
    for o in got: o.hide_viewport = False; o.hide_set(False)
    for o in bpy.data.objects:                                            # the rig and the builder's own meshes would stand inside the posed copy
        if o not in got and o.type in {"MESH", "ARMATURE", "EMPTY"}: o.hide_set(True)
    bpy.context.scene["head"] = ns["head"]
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(os.path.abspath(ns["pics"]), "live.blend"))
else:
    def show():
        head = bpy.context.scene["head"]; way = Vector((-.62, -.78, .10)).normalized()
        for w in bpy.context.window_manager.windows:
            for a in w.screen.areas:
                if a.type != "VIEW_3D": continue
                s = a.spaces.active; s.shading.type = "MATERIAL"; s.overlay.show_floor = False; s.overlay.show_axis_x = s.overlay.show_axis_y = False
                r = s.region_3d; r.view_perspective = "PERSP"; r.view_location = Vector((0, 0, head)); r.view_rotation = (-way).to_track_quat("-Z", "Y"); r.view_distance = .9
        print("LIVE Lin shown in the 3D view, three-quarter close-up", flush=True)
    bpy.app.timers.register(show, first_interval=1.0)
