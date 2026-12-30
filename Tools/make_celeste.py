"""Builds Celestia, the healer, on the skeleton, face and hands of our own VRoid hero, like make_lielle.py builds Lielle.
blender -b --factory-startup -P Tools/make_celeste.py -- hero.vrm <out folder>   (pictures: Tools/show_form.py)
Common parts: hero_base.py, hero_face.py. Hair, clothes and staff: celeste_parts.py.
Her look is the owner's four-view sheet of 31 December 2026 with the staff drawn beside it (work/celestia-owner-2026-12-31); the card gives the face."""
import os
here = os.path.dirname(os.path.abspath(__file__))
MARK = "Celeste"; FORM = 2                             # five and a half heads, as the other new bodies; see hero_base.py
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours of the sheet, each with its shade
SHADED = dict(skin=("fbe6da", "dcaea6"), white=("f6f5f8", "b6bbd6"), gold=("dcb968", "a07a38"), black=("40333a", "271e27"), navy=("2d3650", "1b2136"), hair=("e4e2e1", "b6b4bc"), deep=("d0cfd2", "a19fab"),
              gem=("79cbe9", "3c80b4"), silver=("d3d9e6", "8b96b0"), steel=("7a849a", "4c5468"), shaft=("34354a", "1f2032"), shade=("e4e2ec", "a9aac6"))
COLOURS = {n: c for n, (c, _) in SHADED.items()}
NAMES = list(COLOURS)
def tones(name, base):
    c = SHADED[name][1]; return np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]), np.clip(base * 1.03 + .005, 0, 1)

mix = lambda t, *q: float(np.interp(t, np.linspace(0, 1, len(q)), q))
# ---------------------------------------------------------------- trunk: height, front, back, half width
TRUNK = [(.80, -.086, .090, .140), (.86, -.096, .100, .142), (.92, -.096, .096, .137), (.98, -.090, .070, .120), (1.02, -.084, .052, .104), (1.06, -.084, .042, .093), (1.10, -.090, .042, .093),
         (1.14, -.100, .048, .100), (1.18, -.118, .056, .109), (1.22, -.132, .064, .115), (1.26, -.122, .072, .114), (1.30, -.092, .078, .109), (1.335, -.056, .076, .097), (1.365, -.028, .072, .074), (1.40, -.020, .068, .056)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """A point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .90
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0):
    w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; s = max(-1, min(1, x / w)); return around(z, math.copysign(math.asin(abs(s) ** (1 / .90)), s), off)

# ---------------------------------------------------------------- short skirt in layers: one shape for all of them, so none looks through another
SKTOP, SKLOW = 1.055, .712                             # the dark under-skirt ends lowest (sheet)
SKC, SKR = 24, 4                                       # chains round the skirt, points in each
FOLDS, FOLD = 8, .010
def sash_z(a): return 1.045 + .010 * math.sin(a)
def skirt(a, z, off=0):
    """A point of the skirt at angle a and height z; off: how far this layer lies over the innermost one."""
    t = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); s, c = math.sin(a), math.cos(a); top = around(SKTOP, a, .006)
    low = Vector((s * .228, .006 - c * (.180 if c > 0 else .215), z)); p = top.lerp(low, t ** .72); p.z = z
    out = Vector((s, -c, 0)).normalized(); return p + out * (off + FOLD * t ** 1.3 * math.cos(FOLDS * a) + .012 * math.sin(math.pi * min(1, t * .8)))

# ---------------------------------------------------------------- frills on the upper arms: apart from the dress
def frill_(s, v, a, off=0):
    """Round the upper arm; a = 0 is up. v: from the black strap (0) to the hem (1)."""
    x = .150 + .100 * v; r = mix(v, .044, .052, .064) + off; up = math.cos(a); k = 1 + .10 * v * math.cos(7 * a)
    return Vector((s * x, .022 + math.sin(a) * r * k, 1.331 + up * r * k * (.92 if up > 0 else 1.18)))

# ---------------------------------------------------------------- hair to the upper back, straight with flicked tips
HAIRROW = [(1.600, .146), (1.505, .162), (1.440, .166), (1.385, .158), (1.330, .150)]
def mane(u, v, off=0):
    """The long hair as one mantle; u from her right (0) to her left (1), v from the crown to the tips."""
    s = 2 * u - 1; z = mix(v, *[q[0] for q in HAIRROW]); y = mix(v, *[q[1] for q in HAIRROW]); wide = mix(v, .124, .144, .166, .178, .166) + off
    bow = mix(v, .110, .094, .084, .076, .060)
    return Vector((wide * math.sin(s * 1.35) / math.sin(1.35), y - bow * abs(s) ** 2.2 + off, z))
def fall_(u, v, off=0):
    """The hair from the crown on: down to v = OVER it lies on the back of the head, then it is mane()."""
    if v >= OVER: return mane(u, v, off)
    q = v / OVER; s = 2 * u - 1; p = skull(math.pi - s * deg(108), deg(88 - 112 * q ** .9), .003 + .008 * step(0, .30, q) + off); return p.lerp(mane(u, OVER, off), step(.72, 1, q) * .999)
OVER = .30
MANE = (.10, .34, .56, .78, 1)                          # where the pieces of the long hair meet; the first is the one bone all of it hangs from
SIDE = dict(R=.14, M=.50, L=.86)
BESIDE = dict(R2=("R", .02), R3=("R", .26), M2=("M", .38), M3=("M", .62), L3=("L", .74), L2=("L", .98))          # short chains beside them, at the tips only
TIPS = 3

# ---------------------------------------------------------------- locks of the head, charms of the belt, staff
LOCKS = {"Hair_lock_front0": [skull(deg(-16), deg(64), .012), skull(deg(-40), deg(10), .016)],
         "Hair_lock_front1": [skull(deg(-4), deg(64), .012), skull(deg(2), deg(6), .016)],
         "Hair_lock_front2": [skull(deg(8), deg(62), .012), skull(deg(38), deg(10), .016)]}
for n_ in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2"):     # four pieces each, on the curve of the forehead
    a_, b_ = LOCKS[n_]; LOCKS[n_] = [a_.lerp(b_, t) + (a_.lerp(b_, t) - Vector((0, .02, 1.56))).normalized() * .014 * math.sin(math.pi * t) for t in (0, .34, .67, 1)]
for s, k in ((1, "L"), (-1, "R")):                      # long strands before the ears, to the chest; shorter ones over the shoulders
    LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(68), deg(26), .016), Vector((s * .136, -.018, 1.540)), Vector((s * .130, -.022, 1.470)), Vector((s * .120, -.040, 1.410)), Vector((s * .110, -.064, 1.362)), Vector((s * .114, -.086, 1.318))]
    LOCKS[f"Hair_lock_side{k}"] = [skull(s * deg(96), deg(30), .012), Vector((s * .148, .030, 1.520)), Vector((s * .146, .036, 1.440)), Vector((s * .150, .034, 1.370)), Vector((s * .172, .024, 1.320))]
CROWN = skull(deg(150), deg(80), .004)
LOCKS["Hair_lock_top"] = [CROWN, CROWN + Vector((.000, -.006, .045)), CROWN + Vector((.022, -.030, .066)), CROWN + Vector((.046, -.048, .052))]          # the one strand that stands up
CHARMS = {}                                             # what hangs from the belt on chains
for i, (a_, long_) in enumerate(((-1.05, .150), (-.60, .095), (.95, .085), (1.55, .115), (2.55, .090), (-1.85, .080))):
    CHARMS[f"Ribbon_charm_{i}"] = [skirt(a_, sash_z(a_) - .030 - long_ * t, .052 + .010 * t) for t in (0, .34, .67, 1)]
for i, a_ in enumerate((2.95, -2.95)):                  # the ends of the lacing at her back
    CHARMS[f"Ribbon_lace_{i}"] = [around(1.168, math.pi, .014), around(1.130, a_, .020), skirt(a_, 1.040, .052)]
STAFF, STAFF_UP = Vector((.668, -.004, 1.296)), Vector((0, -1, 0))                                       # in her left fist: the shaft runs across the palm
TOP, FOOT = .780, 1.000                                 # metres of the grown body from the fist to the tip of the crystal and down to the foot

def grow():
    for c in range(SKC): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [skirt(math.tau * c / SKC, SKTOP + (SKLOW - SKTOP) * r / (SKR - 1), .008) for r in range(SKR)])
    for s, k in ((1, "L"), (-1, "R")):
        for c in range(8): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_UpperArm", [frill_(s, v, math.tau * c / 8) for v in (.30, .65, 1)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    chain("Hair_tail", "J_Bip_C_Head", [mane(.5, v) for v in MANE[:2]])
    for k, u in SIDE.items(): chain(f"Hair_tail_{k}", "Hair_tail_0", [mane(.5, MANE[1])] + [mane(u, v) for v in MANE[2:]])
    for k, (main, u) in BESIDE.items(): chain(f"Hair_tail_{k}", f"Hair_tail_{main}_1", [mane(u, v) for v in MANE[TIPS:]])
    for name, points in CHARMS.items(): chain(name, "J_Bip_C_Hips", points)
    single("Staff", "J_Bip_L_Hand", STAFF, STAFF_UP * .1)
    single("Lantern", "Staff", STAFF + STAFF_UP * .690, STAFF_UP * .1)          # the crystal at the top: her light leaves from here (Holy.Lantern finds it by name)
skeleton(grow)

HALF = 0.00                                             # how far her lids are down at rest
TILT = .30                                              # how far each eye is turned towards a gentle look
def quiet():
    """At rest her eyes are open and calm, with a soft smile. A blink and a smile of joy close them fully: Assets/Game/Mood.cs plays these shapes on top of the rest."""
    m, back = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; base = [k.co.copy() for k in keys[0].data]
    move = lambda n: [q.co - b for q, b in zip(keys[n].data, base)]
    used = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}
    shut = move("Fcl_EYE_Close"); calm = [a * .45 + b * .15 for a, b in zip(move("Fcl_BRW_Joy"), move("Fcl_BRW_Sorrow"))]
    mouth = float(np.mean([(m @ base[i]).z for i in used("FaceMouth") if abs((m @ base[i]).x) > .012]))
    for i, q in enumerate(base):
        p = m @ q; near = math.exp(-((p.z - mouth) / .013) ** 2) * step(.034, .018, abs(p.x)) * step(-.04, -.07, p.y)
        calm[i] += back @ Vector((0, 0, near * (.0072 * min(1, abs(p.x) / .018) ** 1.8 - .0022)))
    # The eyes of the face we start from rise outwards, which looks sly and, from the camera of the fight, angry. Each eye turns a little: inner corner up, outer corner down.
    ring_ = [m @ base[i] for i in used("EyeIris")]; ex, ez = float(np.mean([abs(p.x) for p in ring_])), float(np.mean([p.z for p in ring_]))
    for i, q in enumerate(base):
        p = m @ q; dx = abs(p.x) - ex; near = math.exp(-((p.z - ez) / .024) ** 4) * math.exp(-(dx / .030) ** 4) * step(-.02, -.05, p.y)
        calm[i] += back @ Vector((0, 0, -TILT * dx * near))
    closed = [b + c + d for b, c, d in zip(base, calm, shut)]
    soft = [d * .4 for d in move("Fcl_EYE_Sorrow")]                       # the outer corners a little lower: calm, not sly
    rest = [b + c + d * HALF + e * .35 for b, c, d, e in zip(base, calm, shut, soft)]
    # The game draws the iris a little in front, so at rest it ends under the edge of the upper lid and does not stand over it.
    lid = [m @ rest[i] for i in used("FaceEyeline") if (m.to_3x3() @ shut[i]).z < -.004]
    for i in used("EyeIris") | used("EyeHighlight"):
        p = m @ rest[i]; edge = [q.z for q in lid if q.x * p.x > 0 and abs(q.x - p.x) < .007]
        if edge and p.z > min(edge) + .001: rest[i] += back @ Vector((0, 0, min(edge) + .001 - p.z))
    target = {"Fcl_EYE_Close": closed, "Fcl_EYE_Joy": closed, "Fcl_EYE_Surprised": [b + c + d for b, c, d in zip(base, calm, move("Fcl_EYE_Surprised"))]}
    for n, x in (("Fcl_EYE_Angry", .3), ("Fcl_EYE_Sorrow", .4), ("Fcl_EYE_Iris_Hide", 1), ("Fcl_EYE_Highlight_Hide", 1)):       # her angry and sad eyes stay calm
        target[n] = [r + d * x for r, d in zip(rest, move(n))]
    for k in list(keys)[1:]:
        want = target.get(k.name)
        for i, q in enumerate(k.data): q.co = want[i] if want else q.co + (rest[i] - base[i])
        if k.name in ("Fcl_BRW_Sorrow", "Fcl_BRW_Angry"):
            for i in used("FaceBrow"): k.data[i].co += back @ Vector((0, -.0035, .0050))
    for i, v in enumerate(face.data.vertices): keys[0].data[i].co = rest[i]; v.co = rest[i]
quiet()
slim()
large_eyes()
parts("celeste_parts.py")

def kept(c, name):
    """Of the old body only neck, hands and the scalp stay; everything else gets new shapes."""
    if "HairBack" in name: return "HAIR", "hair"
    if "Body_00_SKIN" in name and (c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .545): return "SKIN", "skin"
cut(kept)

# sizes of her own bones in the fight, as Assets/Game/Joints.cs sets them
SIZES |= {"Staff": .80} | {f"Hair_tail_{k}_0": .90 for k in "LMR"}
fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.76, .76, .86); SHADES["HAIR"] = (.86, .84, .86)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(chin_=0)
short_chin()
def LAST(): card_face(open_=1.24, wide=1.05, tilt=-.02, iris_=1.10, brow=-.001, stern=-.12, thick=.9); ears_back(); close_needles()      # open, soft, hopeful eyes and a small chin, as on the card
save(lambda g: np.clip(np.where(g < .5, np.array([.07, .34, .44]) * (.35 + .65 * g / .5), np.array([.07, .34, .44]) + (g - .5) / .5 * np.array([.55, .58, .46])), 0, 1))       # teal blue

own_face()
