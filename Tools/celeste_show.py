"""celeste_show.py: the pictures of Celeste to compare with her sheet. Run by make_celeste.py when a folder for pictures is given."""
def staff_alone(low, x, y=0):
    """The staff on its own beside her, upright on its foot, like in the sheet."""
    k = SIZES["Staff"] if low else 1
    return Matrix.Translation((x, y, GRIP * k)) @ Matrix.Rotation(math.radians(-90), 4, "X") @ Matrix.Scale(k, 4) @ Matrix.Translation(-STAFF)
def reach(**way):
    """Arms by where they point in the room: bone = (way of the arm, way of the thumb)."""
    p, seen_ = {}, {}
    for n, (x, t) in way.items():
        k, part = n.split("_"); x = Vector(x).normalized(); t = Vector(t); t = (t - x * t.dot(x)).normalized(); X = x if k == "L" else -x; Y = -t; r = Matrix((X, Y, X.cross(Y))).transposed()
        up = {"LowerArm": "UpperArm", "Hand": "LowerArm"}.get(part); above = seen_.get(f"{k}_{up}", RIGHT); seen_[n] = r; p[f"J_Bip_{n}"] = above.inverted() @ r
    return p
def hold():
    """Stands and holds the staff in her left hand, the right one is open for the flower."""
    p = reach(L_UpperArm=((.62, .06, -.78), (0, -1, 0)), L_LowerArm=((.42, -.90, .10), (0, .1, 1)), L_Hand=((.10, -1, 0), (0, 0, 1)),
              R_UpperArm=((-.50, -.10, -.86), (0, -1, 0)), R_LowerArm=((-.42, -.86, .22), (-1, 0, .25)), R_Hand=((-.36, -.93, 0), (-1, .3, .1)))
    for f in ("Index", "Middle", "Ring", "Little"):
        for i in (1, 2, 3): p[f"J_Bip_L_{f}{i}"] = turn("Y", 72 if i < 3 else 50)
    return p
if review:
    os.makedirs(review, exist_ok=True); gone_ = [o for o in bpy.data.objects if o.type == "MESH"]
    for o in gone_: o.hide_render = True
    for low, one, high, mid_ in ((False, body, 2.13, .93), (True, simple, 1.86, .80)):
        tag = "small" if low else "grown"; mood = {"Round": 1} if low else {}
        def put(pose, fixed=None):
            fr = frame_of(pose, low, fixed); return [q for o in (one, face) for q in drawn(o, skinned(o, fr, mood))]
        got = put(REST, {"Staff": staff_alone(low, .72 if low else .86)}); stage((1000, 1000))
        for name, d in (("front", (0, -1, 0)), ("back", (0, 1, 0)), ("quarter", (-.6, -.75, .12))): shot(os.path.join(review, f"{tag}-{name}.png"), d, (.12 if name == "front" else -.12 if name == "back" else 0, .05, mid_), high)
        shot(os.path.join(review, f"{tag}-face.png"), (0, -1, 0), (0, 0, 1.24 if low else 1.58), .62)
        shot(os.path.join(review, f"{tag}-face3.png"), (-.62, -.78, .06), (0, 0, 1.24 if low else 1.58), .62)
        for o in got: bpy.data.objects.remove(o)
        got = put(REST, {"Staff": staff_alone(low, 0, .80)}); shot(os.path.join(review, f"{tag}-side.png"), (1, 0, 0), (0, .05, mid_), high)
        for o in got: bpy.data.objects.remove(o)
        if low:
            got = put(hold()); s_ = math.radians(44)
            shot(os.path.join(review, "game.png"), (-.0, -math.cos(s_), math.sin(s_)), (0, 0, .86), 2.2, False); shot(os.path.join(review, "game-turned.png"), (-.75 * math.cos(s_), -.66 * math.cos(s_), math.sin(s_)), (0, 0, .86), 2.2, False)
            stage((400, 400)); shot(os.path.join(review, "game-real.png"), (0, -math.cos(s_), math.sin(s_)), (0, 0, .86), 4.7 * 400 / 1080, False)
            for o in got: bpy.data.objects.remove(o)
