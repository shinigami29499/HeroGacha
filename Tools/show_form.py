"""show_form.py : builds a hero and draws the body of the fight in real poses of the game, from the angle of its camera, and the head close up. To compare an old build with a new one.
blender -b --factory-startup -P Tools/show_form.py -- <builder.py, of any version> <hero.vrm> <folder for the files> <folder for the pictures>"""
import os, sys, math
args_ = sys.argv[sys.argv.index("--") + 1:]; builder, source_, out_, pics = args_[:4]; me_ = os.path.dirname(os.path.abspath(__file__)); os.makedirs(pics, exist_ok=True); os.makedirs(out_, exist_ok=True)
sys.argv = sys.argv[:sys.argv.index("--") + 1] + [source_, out_]
g = {"__name__": "__main__", "__file__": os.path.abspath(builder)}
exec(compile(open(builder, encoding="utf-8").read(), builder, "exec"), g)
if "drawn" not in g: exec(compile(open(os.path.join(me_, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"), g)
rest = g["REST"]; import mathutils; g["Quaternion"] = mathutils.Quaternion; g["here"] = me_
exec(compile(open(os.path.join(me_, "play_moves.py"), encoding="utf-8").read(), "play_moves.py", "exec"), g)
import bpy
body = g["BODY"] = g["Body"](True); ones = (g["simple"], g["face"]); s_ = math.radians(44); game = lambda a: (math.sin(math.radians(a)) * math.cos(s_), -math.cos(math.radians(a)) * math.cos(s_), math.sin(s_))
for o in bpy.data.objects:
    if o.type == "MESH": o.hide_render = True
def put(frame): return [q for o in ones for q in g["drawn"](o, g["skinned"](o, frame, {"Round": 1}))]
def away(got): [bpy.data.objects.remove(o) for o in got]
for name, pose in (("stand", g["idle"](0)), ("blow", g["strike"]("hit3", .5, .1, .7, .52)), ("run", g["run"](.1))):
    body.pose(pose); g["fists"](body, 1., 1.); body.place(); got = put(body.frame()); g["stage"]((700, 700)); g["shot"](os.path.join(pics, name + "-game.png"), game(-60), (0, 0, .78), 2.05, False); away(got)
head = g["SMALL"]["J_Bip_C_Head"][0].z + .13; got = put(g["frame_of"](rest, True)); g["stage"]((700, 900))
g["shot"](os.path.join(pics, "whole.png"), (-.35, -.93, .10), (0, 0, .80), 1.78); g["stage"]((800, 800))
for name, way in (("face", (0, -1, .04)), ("face3", (-.62, -.78, .10)), ("face-game", (-.35, -.62, .70)), ("side", (-1, -.02, 0))): g["shot"](os.path.join(pics, name + ".png"), way, (0, 0, head), .56)
away(got); at = g["skinned"](g["simple"], g["frame_of"](rest, True)); chin = min(v.z for v, p in zip(g["skinned"](g["face"], g["frame_of"](rest, True), {"Round": 1}), g["face"].data.vertices)); high = max(p.z for p in at); print("FORM head joint %.3f chin %.3f top %.3f, %.2f heads from the chin to the top of the hair" % (g["SMALL"]["J_Bip_C_Head"][0].z, chin, high, high / (high - chin)))
