"""celeste_film.py: Celeste's own moves outside Unity, as stills of every key pose or as a film.
blender -b --factory-startup -P Tools/celeste_film.py -- hero.vrm <folder> [poses | film | faces] [python with PIL]
faces: no pictures; counts the moments in which the staff or a hand covers her face, seen by the game's camera (celeste_faces.py).
FILMVIEW=game: the film as the game's own camera sees her (FollowCam.cs: 44 degrees down, 4.7 m high, 16:9), into <folder>/celeste-moves-game.mp4.
Builds her into <folder>/model, draws into <folder>/poses or <folder>/film, and writes <folder>/poses.png or <folder>/celeste-moves.mp4 (needs ffmpeg). Moves: play_moves.py and healer_moves.py."""
import os, sys, math, glob, json, subprocess
_all = sys.argv[sys.argv.index("--") + 1:]; _source, _out = _all[0], os.path.abspath(_all[1]); _mode = _all[2] if len(_all) > 2 else "poses"; _py = _all[3] if len(_all) > 3 else "D:/AnimeArt/env/Scripts/python.exe"
sys.argv = sys.argv[:sys.argv.index("--") + 1] + [_source, os.path.join(_out, "model")]
_tools = os.path.dirname(os.path.abspath(__file__)); __file__ = os.path.join(_tools, "make_celeste.py"); exec(compile(open(__file__, encoding="utf-8").read(), "make_celeste.py", "exec"))
for _n in ("play_moves.py", "healer_moves.py"): exec(compile(open(os.environ.get("PLAYMOVES" if _n == "play_moves.py" else "", os.path.join(_tools, _n)), encoding="utf-8").read(), _n, "exec"))          # PLAYMOVES: another version of the solver, to compare

# her painted eyes and mouth on the pictures of the source
_skin = os.path.join(folder, "face.png")
subprocess.run([_py, os.path.join(_tools, "paint_eyes.py"), folder], check=True); subprocess.run([_py, os.path.join(_tools, "paint_face.py"), "celeste", _skin], check=True)
_files = dict(l.split("=") for l in open(os.path.join(folder, "materials.txt"), encoding="utf-8").read().split("\n") if l)
for m in face.data.materials:
    for k, f in _files.items():
        if m.name.startswith(k):
            for n in m.node_tree.nodes:
                if n.type == "TEX_IMAGE": n.image = bpy.data.images.load(_skin if "SKIN" in k else os.path.join(folder, f), check_existing=False)
for o in bpy.data.objects:
    if o.type == "MESH": o.hide_render = True

BODY = Body(True); BODY.fell = 0; BODY.lying = 0; cuts = Cuts(simple)
_g = simple.vertex_groups["Staff"].index; _q = np.array([tuple(simple.matrix_world @ v.co - JOINT["Staff"]) for v in simple.data.vertices if v.groups and v.groups[0].group == _g]); _e = _q @ np.array(STAFF_UP); STAFF_ENDS = (_e.min(), _e.max())
_r = _q[_e > .45]; _r = _r - _r.mean(0); _r = _r - np.outer(_r @ np.array(STAFF_UP), np.array(STAFF_UP)); STAFF_FLAT = tuple(np.linalg.svd(_r, full_matrices=False)[2][1])
ON = lambda v: vec(v[1], 0, v[0])                       # (to the enemy, to the viewer) into her space
DT = 1 / 60; SIDE = math.radians(44)
SAD = {"Fcl_EYE_Sorrow": 1, "Fcl_BRW_Sorrow": 1, "Fcl_MTH_Sorrow": 1}; HURT = SAD | {"Fcl_EYE_Close": .75}; DOWN = {"Fcl_EYE_Close": 1, "Fcl_BRW_Sorrow": .7, "Fcl_MTH_Sorrow": .6}

def stills():
    os.makedirs(os.path.join(_out, "poses"), exist_ok=True); [os.remove(f) for f in glob.glob(os.path.join(_out, "poses", "*.png"))]; stage((420, 480))
    def still(n, name, p=None, way=None, mood=None):
        d = Dress(BODY); w = Walk()
        for k in range(75 if way is None else 110):
            q = p if way is None else w.step(CALM["stand"], way, DT)
            BODY.pose(q); d.move(BODY, DT, vec(0, 0, 0) if way is None else ON(w.way) * DT)
        fr = BODY.frame(); pl = skinned(simple, fr); print("CHECK", name, "grip %.3f" % BODY.gap, cuts.all(pl))
        got = drawn(simple, pl) + drawn(face, skinned(face, fr, mood)); m = Vector(TO @ vec(0, .45 if BODY.lying else .66, BODY.at[B_("C_Hips")][2] if BODY.lying else 0))
        for view, way_ in (("side", (-1, -.25, .12)), ("game", (-math.cos(SIDE), -.25, math.sin(SIDE)))): shot(os.path.join(_out, "poses", f"{n:02}-{name}-{view}.png"), way_, m, 1.85)
        for o in got: bpy.data.objects.remove(o)
    n = 0
    for name in ("stand", "shy", "draw", "send", "hug", "push", "gather", "lift", "shrink", "lean", "kneel", "tip", "lie"):
        still(n, name, CALM[name], mood=HURT if name in ("shrink", "lean") else DOWN if name in ("kneel", "tip", "lie") else None); n += 1
    for name, way in (("walk-ahead", (1.1, 0)), ("walk-back", (-.9, 0)), ("walk-near", (0, .9)), ("walk-far", (0, -.9)), ("hurry-away", (-1.7, 0)), ("hurry-2.2", (-2.2, 0)), ("hurry-far", (-1.2, -1.2))):
        still(n, name, way=way); n += 1
    board = "import glob,os,sys\nfrom PIL import Image,ImageDraw\nf=sorted(glob.glob(os.path.join(sys.argv[1],'*-side.png')));w,h=Image.open(f[0]).size;c=5;r=-(-len(f)//c);im=Image.new('RGB',(w*c,h*2*r))\nfor i,p in enumerate(f):\n    for j,q in enumerate((p,p.replace('-side','-game'))): im.paste(Image.open(q).convert('RGB'),(i%c*w,(i//c*2+j)*h))\n    ImageDraw.Draw(im).text((i%c*w+5,i//c*2*h+4),os.path.basename(p)[3:-9],fill='black')\nim.save(sys.argv[2])"
    subprocess.run([_py, "-c", board, os.path.join(_out, "poses"), os.path.join(_out, "poses.png")], check=True)

def film(check=None):
    os.makedirs(os.path.join(_out, "film"), exist_ok=True); [os.remove(f) for f in glob.glob(os.path.join(_out, "film", "*.png"))]; game = os.environ.get("FILMVIEW") == "game"; stage((1280, 720) if game else (560, 560))
    body, head = Actor(simple), Actor(face)
    # the floor: small spots that go by as she walks
    mat = bpy.data.materials.new("spot"); mat.use_nodes = True; t = mat.node_tree; t.nodes.clear(); e = t.nodes.new("ShaderNodeEmission"); e.inputs[0].default_value = (.20, .24, .19, 1); o_ = t.nodes.new("ShaderNodeOutputMaterial"); t.links.new(e.outputs[0], o_.inputs[0])
    vs, fs, step_ = [], [], .7
    for i in range(-5, 6):
        for j in range(-5, 6):
            k = len(vs); x, y = i * step_ + (j % 2) * step_ / 2, j * step_; vs += [(x + .045 * math.cos(a), y + .045 * math.sin(a), -.004) for a in np.linspace(0, math.tau, 10, endpoint=False)]; fs.append(list(range(k, k + 10)))
    me = bpy.data.meshes.new("floor"); me.from_pydata(vs, [], fs); me.materials.append(mat); floor = bpy.data.objects.new("floor", me); bpy.context.scene.collection.objects.link(floor)
    if not check and not game: BODY.eye = TO.T @ np.array((-math.cos(SIDE), -.40, math.sin(SIDE))) * 12 + vec(0, .9, 0)          # she gives way to the camera that films her, as in the game to the game's own
    calm = CALM["stand"]; walk = Walk(); dress = Dress(BODY); travel = np.zeros(2); clock = [0.]; count = [0]; labels = []; worst = {}
    def go(label, length, pose, way=(0, 0), mood=None, record=True):
        t = 0.
        while t < length - 1e-9:
            base = pose(t) if pose else stand(clock[0]); p = walk.step(base, way, DT); BODY.clock = clock[0]; BODY.pose(p); dress.move(BODY, DT, ON(walk.way) * DT); travel[:] += walk.way * DT
            t += DT; clock[0] += DT
            if check: check.see(label or "between", BODY, body, head, mood(t) if mood else None, p); continue
            if record and clock[0] * 20 >= count[0]:
                fr = BODY.frame(); pl = body.places(fr); body.show(pl); head.show(head.places(fr, mood(t) if mood else None))
                q = TO @ ON(travel); floor.location = (-(q[0] % step_), -(q[1] % (step_ * 2)), 0)
                if game: up_ = math.radians(44); shot(os.path.join(_out, "film", f"{count[0]:04}.png"), (-math.cos(up_), 0, math.sin(up_)), Vector(TO @ vec(.62, .38, 0)), 4.7, ortho=False)
                lies = BODY.lying; game or shot(os.path.join(_out, "film", f"{count[0]:04}.png"), (-math.cos(SIDE), -.40, math.sin(SIDE)), Vector(TO @ vec(0, .66 - .3 * lies, BODY.at[B_("C_Hips")][2] * lies - .15 * lies)), 2.0 + .2 * lies)
                if count[0] % 5 == 0:
                    for k, v in cuts.all([Vector(x) for x in pl]).items():
                        if v > worst.get(label, {}).get(k, -1): worst.setdefault(label, {})[k] = v
                labels.append(label); count[0] += 1
    back = lambda name, t: act(*ACTS[name], t, stand(0), stand(0))
    go("", 1.0, None, record=False)
    go("standing", 2.0, None)
    go("standing, shy", 1.6, lambda t: blend(calm, CALM["shy"], smooth(t / .5) * (1 - smooth((t - 1.15) / .45))))
    go("walk to the enemy, 1.1 m/s", 2.0, lambda t: calm, (1.1, 0)); go("walk to us, 0.9 m/s", 1.6, lambda t: calm, (0, .9)); go("walk away from us, 0.9 m/s", 1.6, lambda t: calm, (0, -.9)); go("step back, 0.9 m/s", 1.6, lambda t: calm, (-.9, 0))
    go("", .6, None)
    go("hurry, 1.7 m/s", 2.4, lambda t: calm, (-1.7, 0)); go("hurry, 2.2 m/s", 2.4, lambda t: calm, (-2.2, 0)); go("", .9, None)
    for _ in range(2): go("ranged attack", 1.25, lambda t: back("ranged", t))
    go("", .4, None)
    for _ in range(2): go("push with the staff", 1.05, lambda t: back("push", t))
    go("", .4, None)
    go("heal", 2.2, lambda t: back("heal", t))
    go("", .4, None)
    def hit(t):
        if t < .09: return blend(calm, CALM["shrink"], t / .09 * (2 - t / .09))
        p = blend(CALM["shrink"], calm, smooth((t - .55) / .6)); p["hip"] = p["hip"] + vec(.012 * math.exp(-t * 7) * math.sin(t * 60), 0); return p
    for _ in range(2): go("being hit", 1.35, hit, mood=lambda t: HURT if t < .8 else SAD if t < 1.1 else {})
    go("", .5, None)
    fall = [(0, calm), (.20, CALM["shrink"]), (.62, CALM["kneel"]), (.92, CALM["tip"]), (1.30, CALM["lie"])]
    go("lying down", 3.6, lambda t: eased_(fall, t), mood=lambda t: DOWN if t > .15 else HURT)
    if check: check.more(go, stand, calm, back, hit, fall); check.report(); return
    for k, v in worst.items(): print("CHECK worst", k or "between", v)
    json.dump(labels, open(os.path.join(_out, "film", "labels.json"), "w"))
    write = ("import json,os,sys\nfrom PIL import Image,ImageDraw,ImageFont\nd=sys.argv[1];f=ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf',24)\n"
             "for i,t in enumerate(json.load(open(os.path.join(d,'labels.json')))):\n    p=os.path.join(d,f'{i:04}.png');im=Image.open(p).convert('RGB');g=ImageDraw.Draw(im);g.text((14,10),t,font=f,fill=(25,30,30));g.text((im.width-160,im.height-36),'enemy  \\u2192',font=f,fill=(25,30,30));im.save(p)")
    subprocess.run([_py, "-c", write, os.path.join(_out, "film")], check=True)
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-framerate", "20", "-i", os.path.join(_out, "film", "%04d.png"), "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", os.path.join(_out, "celeste-moves-game.mp4" if game else "celeste-moves.mp4")], check=True)
    print("CHECK film", count[0])

def faces():
    exec(compile(open(os.path.join(_tools, "celeste_faces.py"), encoding="utf-8").read(), "celeste_faces.py", "exec"), globals()); film(Faces())

{"poses": stills, "film": film, "faces": faces}[_mode]()
