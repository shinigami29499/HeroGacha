"""Builds Suyin, the wanderer with the straw hat and the katana, on the skeleton, face and hands of our own VRoid hero.
blender -b --factory-startup -P Tools/make_suyin.py -- hero.vrm <out folder> [folder for pictures or -]
Her look is the owner's four-view sheet of 1 January 2027 (work/suyin-owner-2027-01-01/sheet.webp); the card beside it helps where the sheet is unclear. Measures: suyin_shape.py, painted picture: suyin_paint.py, body, dress, hat, cords, sword and hair: suyin_parts.py.
Metres, Z up, she looks to -Y, her left is +X. All places are written as those of the fight body, the arms straight to the side; T, L, A, H, G, SV and bound() give the places of the grown one.
Bones: Cloth_Apron_0..6_0..8 the front panel, Cloth_Train_0..6_0..8 the rear one, from her right edge to her left; Cloth_SleeveL/R_0..7_0..5 the hanging cloth of a sleeve, from the free edge of its front half round her side to that of its rear half; Hat the straw hat with the knot of hair and the pin in its opening, turned by Dangle.cs; Ribbon_hatL/R its blue bands, which hang from it; Hair_lock_* fringe and single strands; Cord_front0, Cord_front1, Cord_back the braided cords with tassels, Gourd the gourd, Thigh_ribbon and Thigh_band the tassels at her right thigh (all Dangle.cs); Rapier the sword in her right hand, under the name the weapon of this class has in the game."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Assassin"; ASSETS = "Suyin"; FORM = 2          # MARK: her materials keep their name, Assets/Editor/Vrm.cs knows her by it
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- the arms of the sheet are a little longer than those of the common body
ARMS_ = 1.04
def longer_(p): return Vector((math.copysign(.105 + (abs(p.x) - .105) * ARMS_, p.x), p.y, p.z)) if abs(p.x) > .105 else p
_plain = on_arm
def on_arm(p): return longer_(_plain(p))
for v in body.data.vertices:
    p = mw @ v.co
    if p.z > 1.20 and abs(p.x) > .105: v.co = mw.inverted() @ longer_(p)

# ---------------------------------------------------------------- from the fight body to the grown one
JOINT = {b.name: group(b.name)(rig.matrix_world @ b.head_local) for b in rig.data.bones}; fight_build()
SMALLER = .79                                            # the head of the sheet is smaller than the common one (eyes 31.5 pixels apart, 34.5 from them to the chin)
LOWER = .0153                                            # and sits lower on a shorter neck: metres of the fight. Both come at the very end (LAST), because every change of the face counts on the common size and place
def back_way(f, lo, hi):
    xs = np.linspace(lo, hi, 900); ys = np.array([f(x) for x in xs]); return lambda y: float(np.interp(y, ys, xs))
_tz = back_way(lambda z: small_trunk(Vector((0, 0, z))).z, .02, 1.50); _lz = back_way(lambda z: small_leg(Vector((.083, 0, z))).z, -.03, .95); _ax = back_way(lambda x: small_arm(Vector((x, 0, 1.331))).x, .02, .80)
def T(x, y, z): g = _tz(z); q = small_trunk(Vector((1, 1.012, g))); return Vector((x / q.x, .012 + (y - .012) / (q.y - .012), g))
def L(x, y, z):
    g, jx, s = _lz(z), JOINT["J_Bip_L_UpperLeg"].x, 1 if x > 0 else -1; a, b, c = (small_leg(Vector(q)) for q in ((jx, 0, g), (jx + 1, 0, g), (jx, 1, g)))
    return Vector((s * (jx + (abs(x) - a.x) / (b.x - a.x)), (y - a.y) / (c.y - a.y), g))
def A(x, y, z):
    g, s = _ax(abs(x)), 1 if x > 0 else -1; a, b = small_arm(Vector((g, 0, 0))), small_arm(Vector((g, 1, 1))); return Vector((s * g, (y - a.y) / (b.y - a.y), (z - a.z) / (b.z - a.z)))
JH, SH_, BIG = JOINT["J_Bip_C_Head"].copy(), stand("C_Head").copy(), SIZES["J_Bip_C_Head"] * HEADSIZE * SMALLER
NEARER = .026; STILL = (0, -NEARER / (1 - SMALLER) / SIZES["J_Bip_C_Neck"], -LOWER / (1 - SMALLER) / SIZES["J_Bip_C_Neck"])          # the point round which the head shrinks at the end: so far off that the joint comes to the front and down by these numbers
def H(x, y, z): return JH + (Vector((x, y + NEARER, z + LOWER)) - SH_) / BIG
# panels and sleeves move with the bone they hang from, so their bones stand in the fight exactly where the cloth is
JP, SP, KP = JOINT["J_Bip_C_Hips"].copy(), stand("C_Hips").copy(), SIZES["J_Bip_C_Hips"]
def G(x, y, z): return JP + (Vector((x, y, z)) - SP) / KP
def small_skirt(p): return SP + (Vector(p) - JP) * KP
JA, SA, KA = {k: JOINT[f"J_Bip_{k}_UpperArm"].copy() for k in "LR"}, {k: stand(k + "_UpperArm").copy() for k in "LR"}, SIZES["J_Bip_L_UpperArm"]
def SV(s, q): k = "L" if s > 0 else "R"; return JA[k] + (Vector(q) - SA[k]) / KA
def small_sleeve(p): k = "L" if p[0] > 0 else "R"; return SA[k] + (Vector(p) - JA[k]) * KA

# the skull under the hair, lower than the common one
def low_crown(z): return z if z < 1.585 else 1.585 + (z - 1.585) * .45
MID, SIZE = Vector((0, .020, 1.588)), Vector((.108, .128, .128))
for one in (face, body):
    m, back = one.matrix_world.copy(), one.matrix_world.inverted(); rows_ = [k.data for k in one.data.shape_keys.key_blocks] if one.data.shape_keys else []
    for data in rows_ + [one.data.vertices]:
        for v in data:
            p = m @ v.co
            if p.z > 1.585 and abs(p.x) < .3: v.co = back @ Vector((p.x, p.y, low_crown(p.z)))
exec(compile(open(os.path.join(here, "suyin_shape.py"), encoding="utf-8").read(), "suyin_shape.py", "exec"))
exec(compile(open(os.path.join(here, "suyin_paint.py"), encoding="utf-8").read(), "suyin_paint.py", "exec"))

def bound(name):
    """Places of the fight body to places of the grown one, for what hangs stiffly from one bone."""
    j, q, k = JOINT[name].copy(), SMALL[name][0].copy(), SMALL[name][1]; return lambda p: j + (Vector(p) - q) / k
GRIP = JOINT["J_Bip_R_Hand"] + Vector((-.085, -.027, -.035)); HELD = SMALL["J_Bip_R_Hand"][1]          # the middle of the fist; the sword grows and shrinks with the hand
def sword(px, py, thick=0):
    """A place of the sword in pixels of the sheet: its edge looks down when the arm is level, its point to the front."""
    return GRIP + Vector((thick, -SWT(py), SWX(px))) / HELD
def grow():
    for c, u in enumerate(np.linspace(-.92, .92, PCHAINS)):
        for name, f in (("Apron", front_panel), ("Train", back_panel)): chain_at(f"Cloth_{name}_{c}", "J_Bip_C_Hips", [G(*f(u, (r + .15) / PROWS)) for r in range(PROWS)])
    for s, k in ((1, "L"), (-1, "R")):
        for c, u in enumerate(SU): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_UpperArm", [SV(s, drape(s, u, (r + .15) / SROWS)) for r in range(SROWS)])
    single("Hat", "J_Bip_C_Head", H(*HATP), (0, -.1, 0))
    for name, points in CHAINS_.items(): chain(name, "Hat" if name.startswith("Ribbon_hat") else "J_Bip_C_Head", [H(*p) for p in points])
    for name, (bone, points) in DROP.items(): to = bound("J_Bip_C_Hips" if "Cloth" in bone else bone); chain(name, bone, [to(p) for p in points])
    single("Rapier", "J_Bip_R_Hand", GRIP, (0, -.1, 0))
    hang = bound("J_Bip_C_Hips"); single("Scabbard", "J_Bip_C_Hips", hang(sheath(*HANGS)), (0, -.1, 0)); single("Scabbard_end", "Scabbard", hang(sheath(*SEND)), (0, -.1, 0))          # the scabbard turns where its two cords hold it to her belt, when she lies (Dangle.cs)
skeleton(grow)

# ---------------------------------------------------------------- the picture: sixteen plain fields in its lower left corner, the rest is painted cloth (suyin_paint.py)
def picture():
    size, cell = WIDE_, CELL; a = np.ones((size, size, 4), np.float32); a[..., :3] = drawing(); up = np.linspace(-.04, 1.04, cell)
    for i, name in enumerate(NAMES):
        x, y = i % 4 * cell, i // 4 * cell; q = [rgb(c) for c in SHADED[name]]; a[y:y + cell, x:x + cell, :3] = np.stack([np.interp(up, [0, .46, .60, 1], [q[1][c], q[0][c], q[0][c], q[2][c]]) for c in range(3)], 1)[:, None]
    im = bpy.data.images.new("palette", size, size); im.pixels.foreach_set(a.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save(); return im
plain_paint = paint
def paint(one, at):
    plain_paint(one, at); uv = one.data.uv_layers.active.data; first = len(at) - len(V); names_ = [m.name if m else "" for m in one.data.materials]
    for p in one.data.polygons:
        if f"_{MARK}_" not in names_[p.material_index]: continue
        at_ = placed([one.data.loops[l].vertex_index - first for l in p.loop_indices])
        for i, l in enumerate(p.loop_indices): uv[l].uv = at_[i] if at_ else uv[l].uv * (4 * CELL / WIDE_)

JAW_LINE = ((0, .04, .085, .185, .285, .36, .435, .535, .635, .835, .92), (.0092, .0160, .0228, .0346, .0448, .0522, .0585, .0662, .0718, .0805, .0850))          # the edge of her face on the sheet: narrow, with a small round chin; heights from the chin (0) to the eyes (1)
slim(.045, .060); large_eyes(1.10, .0012, 1.08, 1.06)
LIGHTS = {}; OWN_KINDS = ("WHITE_CLOTH", "VEIL_CLOTH"); parts("suyin_parts.py"); HANDFROM = _ax(.516)          # her white cloth, and the sheer sleeves with the small gold on her chest: both have a shade colour of their own in Assets/Editor/Vrm.cs, the second one a thin outline as well
def kept(c, name):
    """Of the old body only the hands stay; trunk, neck, arms, legs, feet and hair are made in suyin_parts.py."""
    if "Body_00_SKIN" in name and abs(c.x) > HANDFROM: return "SKIN", "skin"
cut(kept); fight_build(); both(); smaller_head(); round_chin(); soft_profile(.0034, .0018)

LEVEL = .30
def hair_light():
    """Where the hair and the tights take the light from (SMOOTHED in suyin_parts.py); the normals go into the FBX and the game takes them from there. What is combed over the head looks away from its middle on its outer side, and back into the head on its inner side: with both sides looking outwards the centimetre wide outline of the game came through a lock two millimetres thick. Nothing of the hair looks up by more than LEVEL, or the game draws a straight band of light on it."""
    for low, one in ((False, body), (True, simple)):
        count, ways = LIGHTS[low]; me = one.data; first = len(me.vertices) - count; mid = JH + Vector((0, .005, .02)); out = [n.vector.copy() for n in me.corner_normals]; side_of = {i: p.normal for p in me.polygons for i in p.loop_indices}
        for l in me.loops:
            way = ways.get(l.vertex_index - first)
            if not way: continue
            p, n = me.vertices[l.vertex_index].co, out[l.index]; d = Vector((p.x - mid.x, p.y - mid.y, (p.z - mid.z) * .40)).normalized()
            if isinstance(way, tuple): out[l.index] = Vector(way); continue
            if way == "head": q = side_of[l.index]; k = q.dot(d); n = d if k > .35 else -d if k < -.35 else (q * .35 - d).normalized()          # the narrow sides of a lock too: pushed aside, their dark line stood a centimetre beside it on her forehead
            if n.z > LEVEL: flat = Vector((n.x, n.y, 0)); flat = flat.normalized() if flat.length > .08 else Vector((d.x, d.y, 0)).normalized(); n = flat * math.sqrt(1 - LEVEL ** 2) + Vector((0, 0, LEVEL))
            out[l.index] = n
        me.normals_split_custom_set(out)
def last_size():
    """The head in the size and at the place of the sheet, after every change of the face, which all count on HEADSIZE."""
    global chin_back
    old, chin_back = chin_back, lambda: None; smaller_head(SMALLER, ahead=STILL); chin_back = old
def brows_off(far=.0014):
    """The brows are painted on clear cards that lay on the skin; at full anger both came to the same depth and showed dark specks. So the cards stand off the skin, in every expression. Her left brow lies under the fringe and goes into the head: in front of the skin it came through the thin locks."""
    ids = sorted({i for p in face.data.polygons if "FaceBrow" in face.data.materials[p.material_index].name for i in p.vertices}); m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks
    for i in ids:
        for k in keys: p = m @ k.data[i].co; k.data[i].co = back @ (p + Vector((0, .012 if p.x > 0 else -far, 0)))
        face.data.vertices[i].co = keys[0].data[i].co
def whites_back(deep=.010):
    """Her face is narrow: beyond the outer corner the white of the eye came out of the skin as a torn white mark. Out there it goes back into the head, in every expression."""
    of = lambda part: sorted({i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}); m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks; ex = float(np.mean([abs((m @ keys[0].data[i].co).x) for i in of("EyeIris")]))
    for i in of("EyeWhite"):
        t = step(ex + .015, ex + .021, abs((m @ keys[0].data[i].co).x))
        for k in keys: p = m @ k.data[i].co; p.x = math.copysign(min(abs(p.x), ex + .018 + .002 * t), p.x); k.data[i].co = back @ (p + Vector((0, deep * t, 0)))
        face.data.vertices[i].co = keys[0].data[i].co
def calm_mouth(much=.20, eyes=.12):
    """The angry mouth, brows and lids, which she shows all through a fight, keep only a little of their bend: on the sheet and the card she is calm."""
    keys = face.data.shape_keys.key_blocks; base = keys[0].data
    for k in keys:
        if k.name.endswith(("BRW_Angry", "EYE_Angry")):
            for q, p in zip(k.data, base): q.co = p.co + (q.co - p.co) * eyes
        if k.name.endswith(("MTH_Angry", "MTH_I")):
            for q, p in zip(k.data, base): q.co = p.co + (q.co - p.co) * (much if k.name.endswith("Angry") else .65)
PULLED = .85
plain_rig = rig_face
def rig_face():
    """The game pulls the face bones on top of the expressions (Assets/Game/FaceRig.cs): brows and inner lids down, the corners of the mouth down and its middle up, which drew an angry bow on her small mouth. She is calm on sheet and card, so her own angry shapes hold against most of it. The numbers are those of Mood.Features()."""
    plain_rig(); k_, up_ = 1.6 * (JOINT["Face_Brow_L_0"] - JOINT["Face_Brow_L_2"]).length, (JOINT["Face_Brow_L_1"] + JOINT["Face_Brow_R_1"]) / 2 - JOINT["Face_LipUp_C"]; up_.x = 0; up_.normalize(); ahead_ = Vector((0, -up_.z, up_.y)); hinge = JOINT["Face_Jaw"]; pulls = {"BRW_Angry": {}, "EYE_Angry": {}, "MTH_Angry": {}}
    for s, k in ((1, "L"), (-1, "R")):
        for part, inner in ((0, 1), (1, .4), (2, -.2)): pulls["BRW_Angry"][f"Face_Brow_{k}_{part}"] = Vector((-.02 * s * (part == 0), 0, 0)) - up_ * .05 * inner + ahead_ * .012 * inner; pulls["EYE_Angry"][f"Face_LidUp_{k}_{part}"] = -up_ * (.025 if part == 0 else .008); pulls["EYE_Angry"][f"Face_LidLow_{k}_{part}"] = up_ * .030
        pulls["MTH_Angry"][f"Face_Corner_{k}"] = -up_ * .02; pulls["MTH_Angry"][f"Face_LipUp_{k}"] = up_ * .02
    pulls["MTH_Angry"]["Face_LipUp_C"] = up_ * .02; names = {g.index: g.name for g in face.vertex_groups}; back = face.matrix_world.inverted().to_3x3(); rest_ = math.radians(.45) / .3          # her jaw rests a little open, in a fight the angry mouth stands at .3: so it closes it
    for key in face.data.shape_keys.key_blocks:
        mine = next((q for n, q in pulls.items() if key.name.endswith(n)), None)
        if mine is None: continue
        for v in face.data.vertices:
            d, hung = Vector(), 0
            for g in v.groups: n = names[g.group]; d -= mine.get(n, Vector()) * g.weight * k_ * PULLED; hung += g.weight * (n == "Face_Jaw" or n.startswith("Face_LipLow"))
            if hung and key.name.endswith("MTH_Angry"): p = face.matrix_world @ v.co - hinge; d += Vector((0, rest_ * p.z, -rest_ * p.y)) * hung
            if d.length > 1e-7: key.data[v.index].co += back @ d
    print("FACE BONES held against, brow %.4f" % (k_ / 1.6))
def mole():
    """Where the two small moles under her left eye lie in the picture of the face: Tools/paint_face.py paints them there."""
    m = face.matrix_world; me = face.data; uv = me.uv_layers.active.data; iris = [m @ me.vertices[i].co for p in me.polygons if "EyeIris" in me.materials[p.material_index].name for i in p.vertices]; mine = [p for p in iris if p.x > 0]; ex, ez = (sum(p[k] for p in mine) / len(mine) for k in (0, 2)); S_ = PX / BIG * SMALLER
    for name, dx, dz in (("lower", 1.0, -13.5), ("upper", 2.3, -8.0)):
        want = (ex + dx * S_, ez + dz * S_); near = sorted((abs((m @ me.vertices[me.loops[l].vertex_index].co).x - want[0]) + abs((m @ me.vertices[me.loops[l].vertex_index].co).z - want[1]), l) for p in me.polygons if "_Face_00_SKIN" in me.materials[p.material_index].name and p.center.y < 0 for l in p.loop_indices)[:12]
        print("MOLE", name, [tuple(round(c, 4) for c in (1024 * uv[l].uv.x, 1024 * (1 - uv[l].uv.y), d)) for d, l in near[:4]])
LAST = lambda: (card_face(chin=.0140, open_=.74, wide=.86, iris_=1.0, brow=-.0010, thick=.62, tilt=.01, stern=-.04, near=.0020), whites_back(), calm_mouth(), brows_off(), ears_back(), close_needles(), mole(), last_size(), hair_light())          # calm grey eyes under thin brows, a small pale mouth, as on the sheet
save(lambda g: np.clip(np.where(g < .5, np.array([.44, .41, .50]) * (.35 + .65 * g / .5), np.array([.44, .41, .50]) + (g - .5) / .5 * np.array([.44, .44, .40])), 0, 1))          # grey; Tools/paint_eyes.py Assets/Suyin suyin paints her own
own_face()
show()
