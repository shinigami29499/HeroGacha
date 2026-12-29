"""Builds Nashira, the dark mage and teacher of Lielle, on the skeleton, face and hands of our own VRoid hero.
blender -b --factory-startup -P Tools/make_nashira.py -- hero.vrm <out folder> <folder for pictures or ->
Her look is the sheet of 30 December 2026: Design/cards/NASHIRA.md, D:/AnimeArt/HeroGacha/mage/sheet-2026-12-30/body.png (Teams/work/nashira-model.md has the measures). Fully covered: blouse to the wrists, opaque tights, ankle boots.
Common parts: hero_base.py, hero_face.py, hero_dress.py; clothes, hair, horns, butterfly and lilies: nashira_parts.py; pictures: show_form.py.
The night sky inside the cape is painted into the top row of palette.png (PAINTED). Hair runs from violet to rose, the cape from blue to violet inside its own field (TIPS). No weapon, no glow.
Bones: Cloth_Skirt_0..9_0..3 one closed ring for both skirts as on Lielle (0 in the middle of the front, towards her left), Cloth_Cloak_0..6_0..3 the cape, Cloth_SleeveL/R_0..2_0..2, Hair_tail_0 and Hair_tail_L/M/R_0..3, Hair_lock_front0..3, Hair_lock_longL/R, Ribbon_neckL/R, Ribbon_armL/R_0..1, Ribbon_lily_0..1.
Metres, Z up, she looks to -Y, her left is +X."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Nashira"; FORM = 2
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- shapes: Tools/drafts/nashira.py runs everything from here to "bones" without Blender
# colours: plain, shade, light. navy: capelet, inner skirt and boots; dark: blouse and tights. The first twelve have the lower rows, moth and sash stand beside the sky.
SHADED = dict(skin=("fbe6da", "dcaea6", "fff0e6"), hair=("76689a", "4f4376", "a99acf"), rose=("d77a9f", "9f4c78", "f3b2c8"), dress=("45426a", "2a2845", "656293"), sleeve=("5a517c", "3a3355", "7f75a6"), navy=("393650", "222034", "57547a"),
              dark=("54434a", "33272e", "7a656c"), lining=("5b6aa8", "3c4678", "8391cc"), ribbon=("7a62b4", "4e3b80", "a78fdc"), silver=("b9bdcb", "777c93", "eef0f6"), belt=("6b463c", "432a27", "966a58"), lily=("f8f2de", "d8cdb4", "fffbf0"),
              moth=("f0a0bf", "c4668f", "fcd2e0"), sash=("3a5078", "243452", "5a75a4"), sky=("2b2f66", "1d1f48", "3c4384"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])
mix = lambda t, *q: float(np.interp(t, np.linspace(0, 1, len(q)), q))
PAINTED = {"sky": (.5, .75, .5, .25)}                                        # left, below, width, height in the picture
TIPS = {"hair": ("cf7890", "984a69", "eeaabb"), "lily": ("ecbf57", "c08a35", "f8dc8c"), "dress": ("5a4b80", "3a3058", "7d6ca8")}          # what a field runs into: hair at its ends and at the crown, the lilies in their heart, the cape at its hem
SPOT, LENGTH = {}, {}                                                       # corner of a new shape: its place in a painted field; how far it is on the way of TIPS

# trunk: height, front, back, half width
TRUNK = [(.80, -.090, .094, .148), (.86, -.102, .106, .147), (.92, -.103, .102, .146), (.98, -.098, .074, .131), (1.02, -.093, .055, .113), (1.045, -.091, .046, .101), (1.07, -.091, .044, .097),
         (1.12, -.100, .049, .104), (1.17, -.116, .061, .114), (1.22, -.128, .071, .119), (1.255, -.120, .077, .119), (1.30, -.094, .081, .112), (1.335, -.058, .079, .099), (1.365, -.028, .075, .073), (1.40, -.020, .070, .056)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .89
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0): w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; return around(z, math.copysign(math.asin(min(1, abs(x) / w) ** (1 / .89)), x), off)
away = lambda a: abs((a + math.pi) % math.tau - math.pi)                       # how far from the middle of the front

# both skirts hang from under the belt; the wider of hip and bell counts at every height
SKTOP, SKDEEP = 1.030, .500
def bell(a, z, wide, fore, aft, low, p, off):
    """A bell with these half widths at the height low, never closer than the hips."""
    s, c = math.sin(a), math.cos(a); t = min(1.1, max(0, (SKTOP - z) / (SKTOP - low))) ** p; q = around(SKTOP, a, .004).lerp(Vector((s * wide, .010 - c * (fore if c > 0 else aft), z)), t); h = around(max(z, .87), a, .012)
    k = 1 / (1 + (Vector((q.x, q.y - .01, 0)).length / max(1e-6, Vector((h.x, h.y - .01, 0)).length)) ** 14); q = q.lerp(h, k); q.z = z; return q + Vector((s, -c, 0)) * off
def inner(a, z, off=0): t = min(1, max(0, (SKTOP - z) / .37)); return bell(a, z, .182, .172, .178, .66, .80, off + .008 * t ** 1.3 * math.cos(11 * a))
def outer(a, z, off=0): t = min(1, max(0, (SKTOP - z) / .45)); return bell(a, z, .286, .205, .218, .60, .80, off + .013 * t ** 1.4 * math.cos(8 * a + .6))
INHEM = .672
HEMZ = lambda a: float(np.interp(away(a), [.68, 1.0, 1.3, 1.6, 2.2, math.pi], [.705, .655, .632, .620, .575, .555]))          # hem of the outer skirt
GAP = lambda z: float(np.interp(z, [.70, .74, .80, .86, .92, 1.0], [.66, .56, .40, .25, .14, .05]))                           # half the opening in front
def over(u, v, off=0):
    """The outer skirt: u from her right front edge (0) round the back to the left one (1), v from the belt to the hem. The front edges run in waves, so that the lining shows."""
    ah = .68 + (math.tau - 1.36) * u; z = SKTOP - .012 + (HEMZ(ah) - SKTOP + .012) * v; g = GAP(z); e = min(u, 1 - u); a = g + (math.tau - 2 * g) * u
    return outer(a, z, off + .006 + math.exp(-(e / .055) ** 2) * v * (.012 + .024 * math.sin(16 * v + .8)))
CHAINLOW = lambda a: float(np.interp(away(a), [0, .5, .95, 1.6, 2.2, math.pi], [.665, .665, .640, .600, .530, .505]))
def hung(a, z):
    """Where the chains stand: in front in the inner skirt, from the hips on between the two."""
    return inner(a, z, .004).lerp(outer(a, z), .75 * step(.35, 1.0, away(a)))

# sleeves: apart from the dress, from the upper arm to the hand, as on Lielle
SLEEVE = (.232, .505)
def sleeve(s, v, a, off=0):
    """Round the arm; a = 0 is up, the wide part hangs down from the arm. The hem is cut in bows."""
    x = SLEEVE[0] + (SLEEVE[1] - SLEEVE[0]) * v; r = mix(v, .042, .046, .054, .068, .085) + off; deep = mix(v, .044, .054, .080, .114, .146) + off; up = math.cos(a); k = 1 + .10 * v ** 1.5 * math.cos(6 * a); r, deep = r * k, deep * k
    far = .020 * v * max(0, -up) + .020 * abs(math.sin(a * 3)) * step(.90, 1, v)
    return Vector((s * (x + far), .022 + math.sin(a) * r * (1 - .15 * v * max(0, -up)), 1.331 + up * (r * .9 if up > 0 else deep)))

# cape: from under the capelet, behind the arms. height, half the turn, half widths, middle, how far the shoulders lift it
CLOAK = np.array([(1.366, 1.50, .090, .070, .020, .020), (1.335, 1.42, .124, .086, .016, .026), (1.295, 1.30, .158, .104, .016, .010), (1.215, 1.24, .200, .130, .020, 0), (1.120, 1.26, .232, .148, .026, 0), (1.000, 1.30, .262, .170, .030, 0), (.800, 1.36, .304, .200, .032, 0), (.550, 1.42, .354, .234, .036, 0), (.375, 1.46, .392, .256, .040, 0)])
CLOAKV = np.r_[0, np.cumsum(np.hypot(np.diff(CLOAK[:, 0]), np.diff(CLOAK[:, 3])))]; CLOAKV /= CLOAKV[-1]
def cloak(u, v, off=0):
    """u from her right (0) to her left (1), v from the neck to the hem; at both front edges it ends in a long point."""
    z, wide, rx, ry, yc, hump = (curve(v, list(CLOAKV), list(CLOAK[:, k])) for k in range(6)); a = (2 * u - 1) * wide; s, c = math.sin(a), math.cos(a); t = step(.20, .80, v); e = abs(2 * u - 1); fold = .015 * t * math.cos(4.5 * math.tau * (u - .5)) + .004 * t * math.cos(23 * u + 1)
    return Vector((s * (rx + off + fold), yc + c * (ry + off + fold), z + max(0, hump) * s * s + v ** 4 * (.040 * math.exp(-((e - .74) / .13) ** 2) - .062 * step(.84, 1, e) - .030 * math.exp(-(e / .50) ** 2))))
CLOAKTOP = .20                                           # from here on it hangs free

# long hair behind her, open, over the cape
HAIRROW = [(1.600, .146), (1.480, .160), (1.370, .196), (1.260, .226), (1.150, .244), (1.030, .246)]
def mane(u, v, off=0):
    s = 2 * u - 1; z = mix(v, *[q[0] for q in HAIRROW]); y = mix(v, *[q[1] for q in HAIRROW]); wide = mix(v, .120, .138, .172, .210, .232, .200) + off; bow_ = mix(v, .110, .095, .085, .080, .074, .050); wave_ = .020 * math.sin(v * 11 + u * 8) * step(.25, .6, v)
    return Vector((wide * math.sin(s * 1.35) / math.sin(1.35) + wave_ * .8, y - bow_ * abs(s) ** 2.2 + off + wave_ * .4, z))
OVER = .24
def fall_(u, v, off=0):
    if v >= OVER: return mane(u, v, off)
    q = v / OVER; s = 2 * u - 1; p = skull(math.pi - s * deg(108), deg(88 - 112 * q ** .9), .003 + .008 * step(0, .30, q) + off); return p.lerp(mane(u, OVER, off), step(.72, 1, q) * .999)
MANE = (.06, .28, .46, .64, .82, 1)
LOCKS = {f"Hair_lock_front{i}": [skull(deg(az * t), deg(66 - 54 * t), .008) for t in (.05, .5, 1)] for i, az in enumerate((-34, -11, 11, 34))}
for s, k in ((1, "L"), (-1, "R")): LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(64), deg(22), .014), Vector((s * .131, -.044, 1.565)), Vector((s * .124, -.058, 1.505)), Vector((s * .112, -.062, 1.452))]

# lilies over her right ear, ribbons
LILY = skull(deg(-74), deg(3), .037); OUT = Vector((-.86, -.46, .20)).normalized(); KNOT = skull(deg(-90), deg(-13), .032)
RIBBONS = {"Ribbon_lily_0": ("J_Bip_C_Head", [KNOT, KNOT + Vector((-.026, .004, -.075)), KNOT + Vector((-.022, .012, -.165))]), "Ribbon_lily_1": ("J_Bip_C_Head", [KNOT, KNOT + Vector((-.004, .026, -.070)), KNOT + Vector((.002, .044, -.140))])}
for s, k in ((1, "L"), (-1, "R")):
    RIBBONS[f"Ribbon_neck{k}"] = ("J_Bip_C_UpperChest", [Vector((s * .004, -.092, 1.352)), front(s * .017, 1.290, .026), front(s * .027, 1.215, .014)])
    at = Vector((s * .268, -.016, 1.372))                # on the outside of the arm; the tails run along it, so that they hang when it is lowered
    RIBBONS[f"Ribbon_arm{k}_0"] = (f"J_Bip_{k}_UpperArm", [at, at + Vector((s * .050, -.014, .010)), at + Vector((s * .102, -.026, .016))])
    RIBBONS[f"Ribbon_arm{k}_1"] = (f"J_Bip_{k}_UpperArm", [at, at + Vector((s * .046, .016, .014)), at + Vector((s * .090, .026, .022))])
# ---------------------------------------------------------------- bones
def grow():
    for c in range(10): a = math.tau * c / 10; chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [hung(a, SKTOP + (CHAINLOW(a) - SKTOP) * r / 3) for r in range(4)])
    for c, u in enumerate(np.linspace(.03, .97, 7)): chain_at(f"Cloth_Cloak_{c}", "J_Bip_C_UpperChest", [cloak(u, CLOAKTOP + (1 - CLOAKTOP) * r / 3) for r in range(4)])
    for s, k in ((1, "L"), (-1, "R")):
        for c in range(3): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_LowerArm", [sleeve(s, v, math.tau * c / 3) for v in (.62, .81, 1)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    chain("Hair_tail", "J_Bip_C_Head", [mane(.5, v) for v in MANE[:2]])
    for k, u in (("R", .14), ("M", .5), ("L", .86)): chain(f"Hair_tail_{k}", "Hair_tail_0", [mane(.5, MANE[1])] + [mane(u, v) for v in MANE[2:]])
    for name, (parent, points) in RIBBONS.items(): chain(name, parent, points)
skeleton(grow)

# ---------------------------------------------------------------- the palette with the painted sky in its top row
def picture():
    size, cell = 2048, 512; a = np.ones((size, size, 4), np.float32); up = np.linspace(-.04, 1.04, cell); ramp = lambda dark, base, light: np.stack([np.interp(up, [0, .46, .60, 1], [dark[c], base[c], base[c], light[c]]) for c in range(3)], 1)
    for i, name in enumerate(NAMES):
        x, y = i % 4 * cell, i // 4 * cell; r = ramp(*(rgb(SHADED[name][k]) for k in (1, 0, 2)))[:, None].repeat(cell, 1)
        if name in TIPS: t = np.linspace(0, 1, cell)[None, :, None]; r = r * (1 - t) + ramp(*(rgb(TIPS[name][k]) for k in (1, 0, 2)))[:, None] * t
        a[y:y + cell, x:x + cell, :3] = r
    dice = np.random.default_rng(7); x, y, w, h = (round(q * size) for q in PAINTED["sky"]); s = a[y:y + h, x:x + w, :3]          # u of the cape runs along it, its hem lies below
    s[:] = rgb("23265a") + (rgb("4a5ba0") - rgb("23265a")) * (np.linspace(1, 0, h)[:, None, None] ** 1.3); yy, xx = np.mgrid[:h, :w]
    def lay(m, colour): s[:] = s * (1 - m[..., None]) + rgb(colour) * m[..., None]
    def dot(px, py, r, colour, strong=1): lay(np.exp(-((xx - px) ** 2 + (2 * (yy - py)) ** 2) / r ** 2) * strong, colour)          # the cape is as high as it is wide, the picture half as high: everything is drawn flat
    def star(px, py, r, colour, glow=0):
        """Four thin points."""
        dx, dy = np.abs(xx - px), 2 * np.abs(yy - py); lay(np.clip(1.15 - ((dx / r) ** .55 + (dy / r) ** .55), 0, .25) * 4, colour)
        if glow: dot(px, py, r * .62, "9aa6e0", glow)
    for i in range(16): t = i / 15; dot(w * (.04 + .92 * t), h * (.42 + .22 * t + .08 * math.sin(i * 1.7)), 70 + 24 * math.sin(i * 2.1), "5a5aa6", .26)          # one soft band of far light
    for i in range(210): dot(dice.uniform(4, w - 4), dice.uniform(4, h - 4), dice.uniform(1.6, 3.2), "ccd3f6", dice.uniform(.35, .95))
    for i in range(14): star(dice.uniform(20, w - 20), dice.uniform(24, h - 24), dice.uniform(9, 17), "e6ebff")
    for figure in (((.215, .215), (.240, .165), (.275, .110), (.325, .125), (.345, .180)), ((.655, .090), (.710, .105), (.765, .130), (.725, .200), (.655, .090))):          # two figures of stars, seen beside her legs
        pts = [(w * px, h * py) for px, py in figure]
        for (x0, y0), (x1, y1) in zip(pts, pts[1:]): t = np.clip(((xx - x0) * (x1 - x0) + (yy - y0) * (y1 - y0)) / ((x1 - x0) ** 2 + (y1 - y0) ** 2), 0, 1); lay(np.clip(2.6 - np.hypot(xx - x0 - t * (x1 - x0), yy - y0 - t * (y1 - y0)), 0, 1) * .62, "c3cbf0")
        for px, py in pts: dot(px, py, 6.5, "f2f4ff")
    star(w * .800, h * .165, 52, "ffffff", .55); star(w * .300, h * .055, 26, "e6ebff")          # the large one low at her left
    im = bpy.data.images.new("palette", size, size); im.pixels.foreach_set(a.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save(); return im
plain_paint = paint
def paint(one, at):
    plain_paint(one, at); uv = one.data.uv_layers.active.data; first = len(at) - len(V); names_ = [m.name if m else "" for m in one.data.materials]
    for p in one.data.polygons:
        if f"_{MARK}_" not in names_[p.material_index]: continue
        q = uv[p.loop_indices[0]].uv; i = min(3, int(q.y * 4)) * 4 + min(3, int(q.x * 4)); name = NAMES[i] if i < len(NAMES) else None
        for l in p.loop_indices:
            k = one.data.loops[l].vertex_index - first
            if name in PAINTED: x, y, w, h = PAINTED[name]; u, v = SPOT.get(k, (.5, .9)); uv[l].uv = (x + w * (.006 + .988 * u), y + h * (.012 + .976 * v))
            elif name in TIPS: uv[l].uv.x = (i % 4 + .04 + .92 * min(1, max(0, LENGTH.get(k, 0)))) / 4

def at_rest():
    """A warm small smile, the lids a little lowered. Every expression is moved along."""
    m, inv = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; base = [k.co.copy() for k in keys[0].data]; move = lambda n: [q.co - b for q, b in zip(keys[n].data, base)]
    used = {i for p in face.data.polygons if "FaceMouth" in face.data.materials[p.material_index].name for i in p.vertices}; mouth = float(np.mean([(m @ base[i]).z for i in used if abs((m @ base[i]).x) > .012]))
    d = [Vector() for _ in base]; shut = move("Fcl_EYE_Close"); lids = .04
    for i, b in enumerate(base):
        p = m @ b; near = math.exp(-((p.z - mouth) / .013) ** 2) * step(.034, .018, abs(p.x)) * step(-.04, -.07, p.y); d[i] += inv @ Vector((0, 0, near * .0044 * (min(1, abs(p.x) / .018) ** 1.8 - .3)))
    for k in keys:
        rest = k.name not in ("Fcl_EYE_Close", "Fcl_EYE_Joy")
        for i, q in enumerate(k.data): q.co += d[i] + (shut[i] * lids if rest else Vector())
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
at_rest(); slim(.020, .070); large_eyes(1.10, .0035, 1.08, 1.05); lift_brows(.0030, 0)
parts("nashira_parts.py")
def kept(c, name):
    """Of the old body only neck, hands and the scalp stay."""
    if "HairBack" in name: return ("HAIR", "hair") if c.z > 1.478 and c.y > .02 else None
    if "Body_00_SKIN" in name and (abs(c.x) > .545 or c.z > 1.352 and abs(c.x) < (.050 if c.z < 1.385 else .075)): return "SKIN", "skin"
SIZES |= {f"Hair_tail_{k}_0": .90 for k in "LMR"}                                      # Builds.cs, "hair"
cut(kept); fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.72, .70, .84); SHADES["HAIR"] = (.77, .71, .86)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(.0034, .0014)
# her face after the sheet, a grown woman's: the steps made for Severine after the owner's rejection of 30 December 2026 (long oval, no step at the cheeks); softer than hers: level, rounder eyes filled by the iris
def close_needles():
    """Where round_chin() cut the cheek, a needle-thin triangle stood out of the skin and drew a dark mark beside her mouth. Its middle corner is joined with the nearer end, in every expression, and the triangle is gone. The list JAW_AHEAD counts the old corners, so it goes too: show_form.py then draws the jaw only as it is."""
    import bmesh
    me = face.data; m = face.matrix_world; at = [m @ q.co for q in me.shape_keys.key_blocks[0].data]; middle = float(np.mean([v.z for v in at])); join = {}
    for p in me.polygons:
        q = list(p.vertices)
        if len(q) != 3 or "_Face_00_SKIN" not in me.materials[p.material_index].name: continue
        c = sum((at[i] for i in q), Vector()) / 3; k = max(range(3), key=lambda k: (at[q[k]] - at[q[k - 1]]).length); a_, b_, tip = q[k - 1], q[k], q[(k + 1) % 3]; d = at[b_] - at[a_]; off = (at[tip] - at[a_]).cross(d).length / d.length
        if off > .06 * d.length or d.length < .002 or c.y > -.04 or abs(c.x) < .02 or c.z > middle + .02: continue
        join[tip] = min((a_, b_), key=lambda i: (at[i] - at[tip]).length)
    b = bmesh.new(); b.from_mesh(me); b.verts.ensure_lookup_table(); bmesh.ops.weld_verts(b, targetmap={b.verts[i]: b.verts[j] for i, j in join.items() if j not in join}); b.to_mesh(me); b.free(); me.update(); globals().pop("JAW_AHEAD", None); print("NEEDLES joined:", len(join), "corners now", len(me.vertices))
def LAST(): card_face(open_=.88, wide=.92, tilt=.03, iris_=1.0, brow=.0045, stern=-.03, thick=.95); ears_back(); close_needles(); fine_face(open_=1.02, wide=1.10, tilt=-.12, round_=.26, iris_=(1.09, 1.00), brow=.0030, thin=1.0, down=.0050)
save(lambda g: np.repeat(g, 3, 1)); own_face(); thickness()
