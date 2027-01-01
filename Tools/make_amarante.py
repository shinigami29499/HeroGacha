"""Builds Amarante, the Red Ribbon, who fights with a long single-edged sword, on the skeleton, face and hands of our own VRoid hero.
blender -b --factory-startup -P Tools/make_amarante.py -- hero.vrm <out folder> [folder for pictures or -]
Her look is the owner's four-view sheet of 1 January 2027 (work/redblade-owner-2027-01-01/sheet.webp); the card beside it helps where the sheet is unclear. Measures: amarante_shape.py, painted picture: amarante_paint.py, body, clothes, gold, sword and hair: amarante_parts.py.
Metres, Z up, she looks to -Y, her left is +X. All places are written as those of the fight body, the arms straight to the side; T, L, A, H, G, SV and bound() give the places of the grown one.
Bones: Cloth_Skirt_0..17_0..6 the coat tail, from its front edge at her left round behind her to that at her right, slit between 8 and 9; Cloth_Apron_0..3_0..4 the apron; Hair_mane0..6 the long hair; Hair_braidL the plait; Hair_lock_* fringe and single strands; Ribbon_lock_L/R the ends of the bow; Ribbon_hip, Ribbon_hemL/R, Thigh_ribbon (right thigh) and Thigh_band (left thigh) cords with tassels; Katana the sword in her right hand, Charm the tassel on its pommel, Charm_left and Charm_right its two ribbons."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Amarante"; ASSETS = "Amarante"; FORM = 2
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- the arms of the sheet are a tenth shorter than those of the common body
SHORT = .90
def shorter(p): return Vector((math.copysign(.105 + (abs(p.x) - .105) * SHORT, p.x), p.y, p.z)) if abs(p.x) > .105 else p
_long = on_arm
def on_arm(p): return shorter(_long(p))
for v in body.data.vertices:
    p = mw @ v.co
    if p.z > 1.20 and abs(p.x) > .105: v.co = mw.inverted() @ shorter(p)

# ---------------------------------------------------------------- from the fight body to the grown one
JOINT = {b.name: group(b.name)(rig.matrix_world @ b.head_local) for b in rig.data.bones}; fight_build()
SMALLER = .88                                            # the head of the sheet is 6.5 to the body: once more smaller than HEADSIZE, at the very end (LAST)
def back_way(f, lo, hi):
    xs = np.linspace(lo, hi, 900); ys = np.array([f(x) for x in xs]); return lambda y: float(np.interp(y, ys, xs))
_tz = back_way(lambda z: small_trunk(Vector((0, 0, z))).z, .02, 1.50); _lz = back_way(lambda z: small_leg(Vector((.083, 0, z))).z, -.03, .95); _ax = back_way(lambda x: small_arm(Vector((x, 0, 1.331))).x, .02, .75)
def T(x, y, z): g = _tz(z); q = small_trunk(Vector((1, 1.012, g))); return Vector((x / q.x, .012 + (y - .012) / (q.y - .012), g))
def L(x, y, z):
    g, jx, s = _lz(z), JOINT["J_Bip_L_UpperLeg"].x, 1 if x > 0 else -1; a, b, c = (small_leg(Vector(q)) for q in ((jx, 0, g), (jx + 1, 0, g), (jx, 1, g)))
    return Vector((s * (jx + (abs(x) - a.x) / (b.x - a.x)), (y - a.y) / (c.y - a.y), g))
def A(x, y, z):
    g, s = _ax(abs(x)), 1 if x > 0 else -1; a, b = small_arm(Vector((g, 0, 0))), small_arm(Vector((g, 1, 1))); return Vector((s * g, (y - a.y) / (b.y - a.y), (z - a.z) / (b.z - a.z)))
JH, SH_, BIG = JOINT["J_Bip_C_Head"].copy(), stand("C_Head").copy(), SIZES["J_Bip_C_Head"] * HEADSIZE * SMALLER
AHEAD = -.100; NEARER = -AHEAD * (1 - SMALLER) * SIZES["J_Bip_C_Head"]          # last_size() brings the head this far to the front; H already counts on it
def H(x, y, z): return JH + (Vector((x, y + NEARER, z)) - SH_) / BIG
# skirt and sleeves move with the bone they hang from, so their bones stand in the fight exactly where the cloth is
JP, SP, KP = JOINT["J_Bip_C_Hips"].copy(), stand("C_Hips").copy(), SIZES["J_Bip_C_Hips"]
def G(x, y, z): return JP + (Vector((x, y, z)) - SP) / KP
def small_skirt(p): return SP + (Vector(p) - JP) * KP
JA, SA, KA = {k: JOINT[f"J_Bip_{k}_UpperArm"].copy() for k in "LR"}, {k: stand(k + "_UpperArm").copy() for k in "LR"}, SIZES["J_Bip_L_UpperArm"]
def SV(s, q): k = "L" if s > 0 else "R"; return JA[k] + (Vector(q) - SA[k]) / KA
def small_sleeve(p): k = "L" if p[0] > 0 else "R"; return SA[k] + (Vector(p) - JA[k]) * KA

# the skull under the hair, lower and slimmer than the common one
def low_crown(z): return z if z < 1.585 else 1.585 + (z - 1.585) * .60
MID, SIZE = Vector((0, .020, 1.588)), Vector((.108, .128, .128))
for one in (face, body):
    m, back = one.matrix_world.copy(), one.matrix_world.inverted(); rows_ = [k.data for k in one.data.shape_keys.key_blocks] if one.data.shape_keys else []
    for data in rows_ + [one.data.vertices]:
        for v in data:
            p = m @ v.co
            if p.z > 1.585 and abs(p.x) < .3: v.co = back @ Vector((p.x, p.y, low_crown(p.z)))
exec(compile(open(os.path.join(here, "amarante_shape.py"), encoding="utf-8").read(), "amarante_shape.py", "exec"))
exec(compile(open(os.path.join(here, "amarante_paint.py"), encoding="utf-8").read(), "amarante_paint.py", "exec"))

def bound(name):
    """Places of the fight body to places of the grown one, for what hangs stiffly from one bone."""
    j, q, k = JOINT[name].copy(), SMALL[name][0].copy(), SMALL[name][1]; return lambda p: j + (Vector(p) - q) / k
GRIP = JOINT["J_Bip_R_Hand"] + Vector((-.085, -.027, -.035)); HELD = SMALL["J_Bip_R_Hand"][1]          # the middle of the fist; the sword grows and shrinks with the hand
def sword(px, py, thick=0):
    """A place of the sword in pixels of the sheet: its edge looks down when the arm is level, its point to the front."""
    return GRIP + Vector((thick, -SWT(py), SWX(px))) / HELD
CHARM = {"Charm": [sword(1239, 64), sword(1242, 80), sword(1245, 96), sword(1246, 114), sword(1246, 134)], "Charm_left": [sword(1209, 418, -.012), sword(1204, 444, -.014), sword(1199, 470, -.014), sword(1195, 496, -.014), sword(1195, 520, -.014), sword(1194, 551, -.014)],
         "Charm_right": [sword(1237, 462, .012), sword(1242, 494, .014), sword(1248, 528, .014), sword(1254, 562, .014), sword(1258, 590, .014), sword(1262, 612, .014), sword(1264, 639, .014)]}
def grow():
    for c in range(CHAINS): s, w = strand_of(c); chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [G(*coat(s, w, coat_row(w, (r + .15) / ROWS))) for r in range(ROWS)])
    for c in range(ACHAINS): chain_at(f"Cloth_Apron_{c}", "J_Bip_C_Hips", [G(*apron(-.88 + 1.76 * c / (ACHAINS - 1), (r + .15) / AROWS)) for r in range(AROWS)])
    for name, points in CHAINS_.items(): chain(name, "J_Bip_C_Head", [H(*p) for p in points])
    for name, (bone, points) in DROP.items(): to = bound("J_Bip_C_Hips" if "Cloth" in bone else bone); chain(name, bone, [to(turned_back(math.copysign(1, p[0]), (abs(p[0]), p[1], p[2])) if "cape" in name else p) for p in points])
    single("Katana", "J_Bip_R_Hand", GRIP, (0, -.1, 0))
    for name, points in CHARM.items(): chain(name, "Katana", points)
skeleton(grow)

# ---------------------------------------------------------------- the picture: the plain fields in its lower left quarter, two of them run sideways into a second colour (TIPS); the rest is painted cloth (amarante_paint.py)
def picture():
    size, cell = WIDE_, CELL; a = np.ones((size, size, 4), np.float32); a[..., :3] = drawing(); up = np.linspace(-.04, 1.04, cell); ramp = lambda q: np.stack([np.interp(up, [0, .46, .60, 1], [q[1][c], q[0][c], q[0][c], q[2][c]]) for c in range(3)], 1)
    for i, name in enumerate(NAMES):
        x, y = i % 4 * cell, i // 4 * cell; r = ramp([rgb(c) for c in SHADED[name]])[:, None].repeat(cell, 1)
        if name in TIPS: t = np.linspace(0, 1, cell)[None, :, None]; r = r * (1 - t) + ramp([rgb(c) for c in TIPS[name]])[:, None] * t
        a[y:y + cell, x:x + cell, :3] = r
    im = bpy.data.images.new("palette", size, size); im.pixels.foreach_set(a.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save(); return im
plain_paint = paint
def paint(one, at):
    plain_paint(one, at); uv = one.data.uv_layers.active.data; first = len(at) - len(V); names_ = [m.name if m else "" for m in one.data.materials]
    for p in one.data.polygons:
        if f"_{MARK}_" not in names_[p.material_index]: continue
        q = uv[p.loop_indices[0]].uv; i = min(3, int(q.y * 4)) * 4 + min(3, int(q.x * 4))
        if i < len(NAMES) and NAMES[i] in TIPS:
            for l in p.loop_indices: uv[l].uv.x = (i % 4 + .04 + .92 * min(1, max(0, LENGTH.get(one.data.loops[l].vertex_index - first, 0)))) / 4
        at_ = placed([one.data.loops[l].vertex_index - first for l in p.loop_indices])
        for i, l in enumerate(p.loop_indices): uv[l].uv = at_[i] if at_ else uv[l].uv * (4 * CELL / WIDE_)

slim(.020, .060); large_eyes(1.10, .0012, 1.08, 1.06)
def straight_gloves():
    """The gloves end in a straight line across the fingers: the hand is cut there, or the border runs in teeth along its triangles."""
    m = body.matrix_world.inverted(); bm = bmesh.new(); bm.from_mesh(body.data); skin = {i for i, q in enumerate(body.data.materials) if "Body_00_SKIN" in q.name}
    for s in (1, -1):
        f = [q for q in bm.faces if q.material_index in skin and (body.matrix_world @ q.calc_center_median()).x * s > HANDFROM]; geom = list({v for q in f for v in q.verts}) + list({e for q in f for e in q.edges}) + f
        bmesh.ops.bisect_plane(bm, geom=geom, dist=1e-6, plane_co=m @ Vector((s * GLOVE, 0, 0)), plane_no=m.to_3x3() @ Vector((1, 0, 0)))
    bm.to_mesh(body.data); bm.free(); body.data.update()
HANDFROM = _ax(.455); GLOVE = _ax(.590); straight_gloves()          # black gloves without finger ends
LIGHTS = {}; parts("amarante_parts.py")
def kept(c, name):
    """Of the old body only the neck and the hands stay; trunk, arms, legs, feet and scalp are made in amarante_parts.py."""
    if "Body_00_SKIN" in name and (abs(c.x) > HANDFROM or 1.345 < c.z < 1.56 and abs(c.x) < (.050 if c.z < 1.385 else .105)): return ("SKIN", "skin") if abs(c.x) < .3 or abs(c.x) > GLOVE or fingertip(c) else ("CLOTH", "black")
def fingertip(c): return abs(c.y) > 9
cut(kept); fight_build(); both(); smaller_head(); round_chin(); soft_profile(.0034, .0018)

LEVEL = .30
def hair_light():
    """The hair takes the light of the head as a whole (one_light() in amarante_parts.py): one band runs round it, not two stripes on every strand. The normals go into the FBX and the game takes them from there."""
    for low, one in ((False, body), (True, simple)):
        count, ways = LIGHTS[low]; me = one.data; first = len(me.vertices) - count; mid = JH + Vector((0, .010, .02)); out = [n.vector.copy() for n in me.corner_normals]
        sides = {}          # for every corner the middle of its face, as a way from the middle of the head
        for f in me.polygons:
            c = f.center; c = Vector((c.x - mid.x, c.y - mid.y, (c.z - mid.z) * .68)).normalized()
            for k in f.loop_indices: sides[k] = c
        for l in me.loops:
            way = ways.get(l.vertex_index - first)
            if not way: continue
            p, n = me.vertices[l.vertex_index].co, out[l.index]; d = Vector((p.x - mid.x, p.y - mid.y, (p.z - mid.z) * .68)).normalized()
            if isinstance(way, tuple): out[l.index] = Vector(way); continue          # the stockings
            if way == "head":
                # All hair that is combed over the head has two sides, and each looks one way: to its side and half backwards. The suns of the battle places all stand on the side of the camera, high up, to the right or to the left: of all ways this pair keeps both halves of the crown equally light in nearly every place, whether she faces right, left or the camera (reckoned through for the suns in Scenery.cs and Weather.cs). A half that looks away from the camera and towards the sun took its edge light: half a crown in light brown, with a hard border. The halves meet along the strands over her right temple and behind her head, face by face.
                t = step(-.30, -.05, d.z); c_ = sides[l.index]; az = math.degrees(math.atan2(c_.x, -c_.y)); over = Vector((.57, .81, .06) if -38 < az < 178 else (-.63, .77, .04))
                d = (d * (1 - t) + over * t).normalized(); n = d if t > .5 or n.dot(d) > -.3 else n
            # Nothing of the hair looks up by more than LEVEL: where a normal rises to about .4 the game draws its own straight band, and what looks up takes the light of the sun from behind, which lay on the crown as a light brown cap. So the whole crown looks to the side it lies on, and its light is painted.
            if n.z > LEVEL: flat = Vector((n.x, n.y, 0)); flat = flat.normalized() if flat.length > .08 else Vector((d.x, d.y, 0)).normalized(); n = flat * math.sqrt(1 - LEVEL ** 2) + Vector((0, 0, LEVEL))
            out[l.index] = n
        me.normals_split_custom_set(out)
def last_size():
    """The head in the size of the sheet, after every change of the face, which all count on HEADSIZE."""
    global chin_back
    old, chin_back = chin_back, lambda: None; smaller_head(SMALLER, ahead=(0, AHEAD, 0)); chin_back = old
def brows_off(far=.0014):
    """The brows are painted on clear cards that lay on the skin. At full anger card and skin came to the same depth and fought for the same pixels: two dark specks over the brows, and a brow that could sink into the skin. So the cards stand off the skin, in every expression."""
    ids = sorted({i for p in face.data.polygons if "FaceBrow" in face.data.materials[p.material_index].name for i in p.vertices}); m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks
    for i in ids:
        for k in keys: k.data[i].co = back @ (m @ k.data[i].co + Vector((0, -far, 0)))
        face.data.vertices[i].co = keys[0].data[i].co
    print("BROWS stand off,", len(ids), "corners")
def calm_mouth(much=.20):
    """The angry mouth, which she shows all through a fight, keeps only a little of its bend: the corners hung down, and on the sheet she is calm."""
    keys = face.data.shape_keys.key_blocks; base = keys[0].data
    for k in keys:
        if k.name.endswith(("MTH_Angry", "MTH_I")):          # the clenched one only a little less
            share = much if k.name.endswith("Angry") else .65
            for q, p in zip(k.data, base): q.co = p.co + (q.co - p.co) * share
            print("MOUTH calmer in", k.name)
JAW_LINE = (JAW_LINE[0], (.0105, .0172, .0256, .0436, .0590, .0685, .0758, .0838, .0890, .0950, .0970))
LAST = lambda: (card_face(open_=.61, wide=.92, iris_=.89, brow=.0010, thick=.80, tilt=.16, stern=.16, near=.0030), calm_mouth(), brows_off(), ears_back(), close_needles(), last_size(), hair_light())          # calm, stern eyes under straight thin brows, a small straight mouth, as on the sheet
save(lambda g: np.clip(np.where(g < .5, np.array([.62, .07, .11]) * (.35 + .65 * g / .5), np.array([.62, .07, .11]) + (g - .5) / .5 * np.array([.36, .42, .40])), 0, 1))          # red; Tools/paint_eyes.py Assets/Amarante amarante paints her own
own_face()
show()
