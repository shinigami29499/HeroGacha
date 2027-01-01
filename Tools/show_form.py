"""show_form.py : builds a hero and draws the body of the fight in real poses of the game, from the angle of its camera, and the head close up. To compare an old build with a new one.
blender -b --factory-startup -P Tools/show_form.py -- <builder.py> <hero.vrm> <folder for the files> <folder for the pictures> [female|male]"""
import os, sys, math
args_ = sys.argv[sys.argv.index("--") + 1:]; builder, source_, out_, pics = args_[:4]; standard = args_[4] if len(args_) > 4 else None
if standard not in (None, "female", "male"): raise SystemExit("standard must be female or male")
me_ = os.path.dirname(os.path.abspath(__file__)); os.makedirs(pics, exist_ok=True); os.makedirs(out_, exist_ok=True)
sys.argv = sys.argv[:sys.argv.index("--") + 1] + [source_, out_] + (["-"] if os.path.basename(builder) in ("make_solenne.py", "make_evamor.py") else [])          # these two want to be told that they draw nothing
g = {"__name__": "__main__", "__file__": os.path.abspath(builder), "STANDARD": standard}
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
body.pose(g["idle"](0)); g["fists"](body, 1., 1.); body.place(); got = put(body.frame()); g["stage"]((700, 700)); g["shot"](os.path.join(pics, "stand-game30.png"), game(-30), (0, 0, .78), 2.05, False); away(got)          # the face more towards the camera
head = g["SMALL"]["J_Bip_C_Head"][0].z + .13; got = put(g["frame_of"](rest, True)); g["stage"]((700, 900))
g["shot"](os.path.join(pics, "whole.png"), (-.35, -.93, .10), (0, 0, .80), 1.78)
for name, way in (("front", (0, -1, .02)), ("left", (1, 0, .02)), ("back", (0, 1, .02)), ("right", (-1, 0, .02))): g["shot"](os.path.join(pics, "turn-" + name + ".png"), way, (0, 0, .80), 1.78)          # to lay beside a design sheet
g["stage"]((800, 800))
for name, way in (("face", (0, -1, .04)), ("face3", (-.62, -.78, .10)), ("face-game", (-.35, -.62, .70)), ("side", (-1, -.02, 0))): g["shot"](os.path.join(pics, name + ".png"), way, (0, 0, head), .56)
away(got)
def jaw(share):                                          # the bow of full_jaw() taken off (-1) or put back (1), for a picture before and after
    f = g["face"]; turn_ = f.matrix_world.inverted().to_3x3()
    for i, a in enumerate(g["JAW_AHEAD"]):
        if abs(a) < 1e-6: continue
        for k in f.data.shape_keys.key_blocks: k.data[i].co += turn_ @ mathutils.Vector((0, -a * share, 0))
        f.data.vertices[i].co = f.data.shape_keys.key_blocks[0].data[i].co
turned = (-.75 * math.cos(s_), -.66 * math.cos(s_), math.sin(s_))
for tag, share in (("before", -1), ("after", 1)) if "JAW_AHEAD" in g else (("after", 0),):
    if share: jaw(share)
    got = put(g["frame_of"](rest, True))
    for name, way in (("turned", turned), ("near", game(-30)), ("side", (-1, -.02, 0)), ("front", (0, -1, .04))): g["shot"](os.path.join(pics, f"jaw-{name}-{tag}.png"), way, (0, 0, head - .03), .46)
    away(got)
at = g["skinned"](g["simple"], g["frame_of"](rest, True)); chin = min(v.z for v, p in zip(g["skinned"](g["face"], g["frame_of"](rest, True), {"Round": 1}), g["face"].data.vertices)); high = max(p.z for p in at); print("FORM head joint %.3f chin %.3f top %.3f, %.2f heads from the chin to the top of the hair" % (g["SMALL"]["J_Bip_C_Head"][0].z, chin, high, high / (high - chin)))
