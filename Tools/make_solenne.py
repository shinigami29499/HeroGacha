"""Builds Solenne, who fights with bare hands and light, on the skeleton, face and hands of our own VRoid hero.
blender -b --factory-startup -P Tools/make_solenne.py -- hero.vrm <out folder> [folder for pictures or -]
Her look is the owner's four-view sheet of 1 January 2027 (work/mage-owner-2027-01-01/sheet.webp); the card beside it gives the face. Hair, dress, gold and sandals: solenne_parts.py.
Metres, Z up, she looks to -Y, her left is +X. One pixel of the sheet is .00225 m of the fight body. All places are written as those of the fight body (x, y, height), the arms straight to the side; T, L, A, H, G and SV give the places of the grown one.
Bones: Cloth_Skirt_0..21_0..5 the skirt, from the rear edge of the slit over her left leg round behind her to its front edge; Cloth_SleeveL/R_0..8_0..4 the falls of the sleeves; Hair_mane0..6 the long hair, Hair_braidL/R, Hair_knot0..1 and Hair_loose* the thin strands, Hair_lock_* the fringe and the sides."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Solenne"; ASSETS = "Solenne"; FORM = 2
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
exec(compile(open(os.path.join(here, "solenne_shape.py"), encoding="utf-8").read(), "solenne_shape.py", "exec"))
exec(compile(open(os.path.join(here, "solenne_paint.py"), encoding="utf-8").read(), "solenne_paint.py", "exec"))

def grow():
    for c in range(CHAINS): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [G(*skirt(c / (CHAINS - 1), CTOP + (hem(c / (CHAINS - 1)) - CTOP) * (r + .15) / ROWS)) for r in range(ROWS)])
    for s, k in ((1, "L"), (-1, "R")):
        for c in range(FALLS): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_UpperArm", [SV(s, sleeve(s, c / FALLS, r / (FROWS - 1) * .92 + .04)) for r in range(FROWS)])
    for name, points in CHAINS_.items(): chain(name, "J_Bip_C_Head", [H(*p) for p in points])
skeleton(grow)

# ---------------------------------------------------------------- the picture: the plain fields in its lower left quarter, two of them run sideways into a second colour (TIPS); the rest is painted cloth (solenne_paint.py)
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

def at_rest():
    """A small soft smile: the corners of the mouth a little higher, the mouth a little narrower, in every expression (after make_nashira.py)."""
    m, inv = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; base = [k.co.copy() for k in keys[0].data]
    used = {i for p in face.data.polygons if "FaceMouth" in face.data.materials[p.material_index].name for i in p.vertices}; mouth = float(np.mean([(m @ base[i]).z for i in used if abs((m @ base[i]).x) > .012])); d = []
    for b in base: p = m @ b; near = math.exp(-((p.z - mouth) / .013) ** 2) * step(.034, .018, abs(p.x)) * step(-.04, -.07, p.y); d.append(inv @ Vector((-.05 * p.x * near, 0, near * .0050 * (min(1, abs(p.x) / .018) ** 1.8 - .3))))
    for k in keys:
        for i, q in enumerate(k.data): q.co += d[i]
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
at_rest(); slim(.020, .060); large_eyes(1.00, .0012, 1.16, 1.10)
LIGHTS = {}; OWN_KINDS = ("VEIL_CLOTH", "INNER_HAIR")          # the thin sleeves and the pale hair inside have a shade colour and a thinner outline of their own in Assets/Editor/Vrm.cs: with those of the dress and of the orange hair they turned grey and brown
parts("solenne_parts.py")
def kept(c, name):
    """Of the old body only the neck and the hands stay; trunk, arms, legs, feet and scalp are made in solenne_parts.py."""
    if "Body_00_SKIN" in name and (abs(c.x) > HANDFROM or 1.345 < c.z < 1.56 and abs(c.x) < (.050 if c.z < 1.385 else .105)): return "SKIN", "skin"
HANDFROM = _ax(.472)
cut(kept); fight_build(); both(); smaller_head(); round_chin(); soft_profile(.0034, .0018)

def hair_light():
    """The sleeves have soft light of their own (sleeve_light() in solenne_shape.py). The hair takes the light of the head as a whole (one_light() in solenne_parts.py): one band runs round it, not two stripes on every strand. The normals go into the FBX and the game takes them from there."""
    for low, one in ((False, body), (True, simple)):
        count, ways = LIGHTS[low]; me = one.data; first = len(me.vertices) - count; mid = JH + Vector((0, .010, .02)); out = [n.vector.copy() for n in me.corner_normals]
        for l in me.loops:
            way = ways.get(l.vertex_index - first)
            if not way: continue
            p, n = me.vertices[l.vertex_index].co, out[l.index]; d = Vector((p.x - mid.x, p.y - mid.y, (p.z - mid.z) * .68)).normalized()
            if isinstance(way, Vector): n = way
            elif way == "sunk" or isinstance(way, tuple): f = Vector((0, -.94, .34)) if way == "sunk" else Vector(way); k = n.dot(f); n = (n + f * .6).normalized() if k > .45 else ((n - f * k) * .45 - f * .9).normalized()
            elif way == "inner": f = Vector((.6 if p.x > 0 else -.6, -.8, 0)); k = n.dot(f); n = n if k > .45 else ((n - f * k) * .6 - f * .6).normalized()          # the light hair inside lies strand on strand: their outlines stay behind the next one
            elif way == "head": n = n.lerp(d, .88).normalized() if n.dot(d) > .12 else n          # only what faces outwards: the outline of a back that looked outwards came through the front
            elif way == "petal": n = Vector((-.55, -.60, .40) if n.dot(Vector((-.55, -.60, .40))) > 0 else (.55, .60, .40)).normalized()          # front and back of a petal: with one way for both the white flower lay under its own dark outline
            elif n.z > .42: flat = Vector((n.x, n.y, 0)); flat = flat.normalized() if flat.length > .08 else Vector((d.x, d.y, 0)).normalized(); n = flat * .9075 + Vector((0, 0, .42))
            out[l.index] = n
        for p in me.polygons:                            # the game draws its own straight band where a normal rises to .55; ours is painted, broken as on the sheet, so no face of the head crosses that height
            if ways.get(p.vertices[0] - first) != "head": continue
            high = sum(out[l].z for l in p.loop_indices) / p.loop_total > .55
            for l in p.loop_indices:
                n = out[l]; z = max(n.z, .630) if high else min(n.z, .470)
                if z != n.z: k = math.sqrt((1 - z * z) / max(1e-6, n.x * n.x + n.y * n.y)); out[l] = Vector((n.x * k, n.y * k, z))
        me.normals_split_custom_set(out)
def last_size():
    """The head in the size of the sheet, after every change of the face, which all count on HEADSIZE."""
    global chin_back
    old, chin_back = chin_back, lambda: None; smaller_head(SMALLER, ahead=(0, AHEAD, 0)); chin_back = old
JAW_LINE = (JAW_LINE[0], (.0105, .0172, .0256, .0436, .0590, .0685, .0758, .0838, .0890, .0950, .0970))
LAST = lambda: (card_face(open_=.74, wide=1.00, iris_=.87, brow=.0010, thick=.60, tilt=-.24, stern=-.22), ears_back(), close_needles(), last_size(), hair_light())          # calm open eyes, thin flat brows, a soft mouth, as on the sheet
save(lambda g: np.clip(np.where(g < .5, np.array([.24, .47, .72]) * (.35 + .65 * g / .5), np.array([.24, .47, .72]) + (g - .5) / .5 * np.array([.44, .40, .26])), 0, 1))          # blue; Tools/paint_eyes.py Assets/Solenne solenne paints her own
own_face()
show()
