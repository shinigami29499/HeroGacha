"""Builds the new healer (31 December 2026) on the skeleton, face and hands of our own VRoid hero, like make_lielle.py builds Lielle.
blender -b --factory-startup -P Tools/make_healer.py -- hero.vrm <out folder>   (pictures: Tools/show_form.py)
Common parts: hero_base.py, hero_face.py. Hair and clothes: healer_parts.py.
Her look is the owner's four-view sheet of 1 January 2027 (work/tansy-owner-2027-01-01); the card gives the face. She carries no staff: the bones Staff and Lantern stay, empty, in her left hand, because the fight finds them by name."""
import os
here = os.path.dirname(os.path.abspath(__file__))
MARK = "Healer"; ASSETS = "Tansy"; FORM = 2                             # five and a half heads, as the other new bodies; see hero_base.py
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours of the sheet, each with its shade
SHADED = dict(skin=("fbe3d4", "d9a89c"), white=("f6efe2", "cdc2b8"), gild=("d3b172", "9b7842"), gold=("c79a52", "85602c"), green=("a3bb87", "6b8560"), teal=("90b4a8", "567d7d"), brown=("80593f", "4e3427"), dark=("5b4034", "382521"),
              hair=("4b3b39", "291f22"), mid=("423331", "231a1d"), deep=("382b2a", "1d1619"), gem=("2f9a6c", "155240"), glass=("cfe6ee", "8fb2c4"), blue=("4a9bd0", "2b679c"), glove=("8d6d69", "5c4448"), tassel=("e8d09c", "b3925c"))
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

# ---------------------------------------------------------------- long dress to the tops of the boots: one shape for both layers, so none looks through the other
SKTOP, SKLOW = 1.088, .275
SKC, SKR = 24, 6                                       # chains round the skirt, points in each
FOLDS, FOLD = 9, .012
def sash_z(a): return 1.086 + .006 * math.sin(a)
def skirt(a, z, off=0):
    """A point of the skirt at angle a and height z; off: how far this layer lies over the innermost one."""
    t = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); s, c = math.sin(a), math.cos(a); top = around(SKTOP, a, .006)
    low = Vector((s * .292, .014 - c * (.222 + .009 * (1 - c)), z)); p = top.lerp(low, t ** .62); p.z = z
    out = Vector((s, -c, 0)).normalized(); return p + out * (off + FOLD * t * math.cos(FOLDS * a) + .014 * math.sin(math.pi * min(1, t * 1.1)))

# ---------------------------------------------------------------- frills on the upper arms: apart from the dress
def frill_(s, v, a, off=0):
    """The short wide sleeve; a = 0 is up. v: from the shoulder (0) to the hem (1)."""
    x = .120 + .215 * v; r = mix(v, .040, .050, .064) + off; up = math.cos(a); k = 1 + .08 * v * math.cos(6 * a)
    return Vector((s * x, .022 + math.sin(a) * r * k, 1.329 + up * r * k * (.90 if up > 0 else 1.30)))

# ---------------------------------------------------------------- locks, braids, charms of the belt
LOCKS = {"Hair_lock_front0": [skull(deg(-16), deg(64), .012), skull(deg(-40), deg(10), .016)],
         "Hair_lock_front1": [skull(deg(-4), deg(64), .012), skull(deg(2), deg(6), .016)],
         "Hair_lock_front2": [skull(deg(8), deg(62), .012), skull(deg(38), deg(10), .016)]}
for n_ in LOCKS:                                        # four pieces each, on the curve of the forehead
    a_, b_ = LOCKS[n_]; LOCKS[n_] = [a_.lerp(b_, t) + (a_.lerp(b_, t) - Vector((0, .02, 1.56))).normalized() * .014 * math.sin(math.pi * t) for t in (0, .34, .67, 1)]
for s, k in ((1, "L"), (-1, "R")):
    LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(68), deg(26), .016), Vector((s * .132, -.024, 1.540)), Vector((s * .126, -.034, 1.470)), Vector((s * .116, -.056, 1.410)), Vector((s * .112, -.078, 1.362)), Vector((s * .122, -.092, 1.335))]
    # from behind the ear forward over the cape, down the front to the belt (sheet); eight pieces, so that Sway.cs lets it hang as a rope
    LOCKS[f"Hair_braid{k}"] = [Vector(p) for p in ((s * .112, .000, 1.492), (s * .110, -.048, 1.450), (s * .104, -.092, 1.405), (s * .099, -.122, 1.362), (s * .096, -.138, 1.322), (s * .094, -.148, 1.285), (s * .092, -.152, 1.255), (s * .091, -.152, 1.225), (s * .090, -.150, 1.192))]
CHARMS = {}                                             # what hangs from the belt
for i, (a_, z_, long_, off_) in enumerate(((-.58, 1.062, .200, .034), (.62, 1.062, .105, .034), (.86, 1.062, .105, .034), (.62, .905, .075, .040))):          # the chain with the brown tassel, two pale tassels, the green drop under the ring of the strap
    CHARMS[f"Ribbon_charm_{i}"] = [skirt(a_, z_ - long_ * t, off_ + .008 * t) for t in (0, .34, .67, 1)]
STAFF, STAFF_UP = Vector((.668, -.004, 1.296)), Vector((0, -1, 0))                                       # in her left fist

def grow():
    for c in range(SKC): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [skirt(math.tau * c / SKC, SKTOP + (SKLOW - SKTOP) * r / (SKR - 1), .008) for r in range(SKR)])
    for s, k in ((1, "L"), (-1, "R")):
        for c in range(8): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_UpperArm", [frill_(s, v, math.tau * c / 8) for v in (.30, .65, 1)])
    for c in range(TC): chain_at(f"Cloth_Cloak_{c}", "J_Bip_C_UpperChest", [tail_at(c / (TC - 1), r / TP) for r in range(TP + 1)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    for name, points in CHARMS.items(): chain(name, "J_Bip_C_Hips", points)
    single("Staff", "J_Bip_L_Hand", STAFF, STAFF_UP * .1)
    single("Lantern", "Staff", STAFF + STAFF_UP * .020, STAFF_UP * .1)          # her light leaves from her hand (Holy.Lantern finds it by name)
TC, TP = 9, 5                                          # chains of the long ends of the cape, pieces in each
TTOP, TLOW = 1.190, .470
def tail_at(u, v):
    s = 2 * u - 1; return Vector((s * mix(v, .150, .205, .262, .312, .350), mix(v, .150, .185, .222, .262, .296) - .095 * abs(s) ** 2.2, TTOP + (TLOW - TTOP) * v))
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
        calm[i] += back @ Vector((0, 0, near * (.0036 * min(1, abs(p.x) / .018) ** 1.8 - .0022)))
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
large_eyes(1.0)
parts("healer_parts.py")

def kept(c, name):
    """Of the old body only neck, hands and the scalp stay; everything else gets new shapes."""
    if "HairBack" in name: return "HAIR", "hair"
    if "Body_00_SKIN" in name and (c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .545): return "SKIN", "skin"
cut(kept)

# sizes of her own bones in the fight, as Assets/Game/Joints.cs sets them
SIZES |= {"Staff": .80}
fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.76, .76, .86); SHADES["HAIR"] = (.86, .84, .86)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(chin_=0)
short_chin()
def LAST(): card_face(open_=1.18, wide=.90, tilt=.02, iris_=1.10, brow=-.001, stern=-.12, thick=.9); ears_back(); close_needles()      # open, soft, hopeful eyes and a small chin, as on the card
save(lambda g: np.clip(np.where(g < .5, np.array([.80, .27, .04]) * (.35 + .65 * g / .5), np.array([.80, .27, .04]) + (g - .5) / .5 * np.array([.18, .36, .18])), 0, 1))       # amber

own_face()
