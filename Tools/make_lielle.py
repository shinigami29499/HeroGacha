"""Builds Lielle, the water rapier fighter, on the skeleton, face and hands of our own VRoid hero, like make_celeste.py builds Celestia.
blender -b --factory-startup -P Tools/make_lielle.py -- hero.vrm <out folder> [folder for pictures] [--grown: also pictures of the grown body]
Common parts: hero_base.py. Hair, clothes, lily and rapier: lielle_parts.py. Pictures: hero_view.py, the views stand at the end of this file.
Her look is the owner's card, four-view sheet and rapier sheet of 1 January 2027 (work/lielle-owner-2027-01-01b, the newer set); the sheet wins where they differ.
Neutral stand only: no attacks, skills or effects. Her eyes are open and light water blue (the owner's picture of her face, 29 December 2026), closed when she smiles or wins. There is no scabbard."""
import os
here = os.path.dirname(os.path.abspath(__file__))
MARK = "Lielle"; FORM = 2                              # five and a half heads (owner, 29 December 2026), as Lin and Nashira; see hero_base.py
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours, each with its shade
SHADED = dict(skin=("fbe6da", "dcaea6"), white=("eceff7", "98a4c6"), pale=("c9d3e8", "8f9cc0"), blue=("aeadc2", "74728f"), navy=("76748e", "4f4d68"), hair=("eeeff6", "b4b6ca"), deep=("cfd3e6", "979cb8"),
              lace=("eef2f8", "bfcadf"), silver=("dde1ea", "969db0"), steel=("a0a7bc", "565d76"), gold=("e8c46a", "b88f3e"), petal=("fefeff", "ccd5e9"), pearl=("c9d9ee", "93a9cc"))
COLOURS = {n: c for n, (c, _) in SHADED.items()}
NAMES = list(COLOURS)
def tones(name, base):
    c = SHADED[name][1]; return np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]), np.clip(base * 1.03 + .005, 0, 1)

mix = lambda t, *q: float(np.interp(t, np.linspace(0, 1, len(q)), q))
# ---------------------------------------------------------------- trunk: height, front, back, half width
TRUNK = [(.80, -.086, .090, .142), (.86, -.096, .102, .144), (.92, -.098, .098, .141), (.98, -.094, .072, .128), (1.02, -.090, .054, .112), (1.06, -.088, .042, .098), (1.10, -.092, .042, .096),
         (1.14, -.102, .048, .102), (1.18, -.116, .056, .110), (1.22, -.128, .064, .115), (1.26, -.120, .072, .115), (1.30, -.092, .078, .110), (1.335, -.056, .076, .098), (1.365, -.028, .072, .074), (1.40, -.020, .068, .056)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """A point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .90
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0):
    w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; s = max(-1, min(1, x / w)); return around(z, math.copysign(math.asin(abs(s) ** (1 / .90)), s), off)

# ---------------------------------------------------------------- skirt: one shape for all its layers, so none looks through another
SKTOP, SKLOW = 1.060, .720                             # short in front (owner's sheet of 31 December)
def tail_(a): return max(0, -math.cos(a)) ** 1.6          # 1 in the middle of the back, 0 at the sides and in front
def skirt_low(a): return SKLOW - .320 * tail_(a)          # the long wavy tail to mid-calf behind (owner's sheet-4)
SKC, SKR = 24, 4                                       # chains round the skirt, points in each
FOLDS, FOLD = 9, .017                                  # few deep folds, as on the card
def sash_z(a): return 1.047 + .030 * math.sin(a)          # lower on her right hip, higher on her left, as on the card
def skirt(a, z, off=0):
    """A point of the skirt at angle a and height z; off: how far this layer lies over the innermost one."""
    t = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); s, c = math.sin(a), math.cos(a); top = around(SKTOP, a, .006)
    low = Vector((s * .285, .006 - c * (.230 if c > 0 else .260), z)); k = t ** .78; p = top.lerp(low, k); p.z = z
    out = Vector((s, -c, 0)).normalized(); return p + out * (off + FOLD * t ** 1.3 * math.cos(FOLDS * a) + .014 * math.sin(math.pi * min(1, t * .8)) + .24 * max(0, SKLOW - z) * tail_(a))     # the tail stands off behind her legs

# ---------------------------------------------------------------- sleeves: apart from the dress, from the upper arm to the middle of the forearm
SLEEVE = (.232, .500)
def sleeve(s, v, a, off=0):
    """Round the arm; a = 0 is up, the wide part hangs down from the arm. The hem is cut in bows."""
    x = SLEEVE[0] + (SLEEVE[1] - SLEEVE[0]) * v; r = mix(v, .037, .041, .050, .064, .078) + off; deep = mix(v, .040, .052, .080, .115, .142) + off; up = math.cos(a); k = 1 + .13 * v ** 1.5 * math.cos(6 * a); r, deep = r * k, deep * k
    far = .020 * v * max(0, -up) + .018 * abs(math.sin(a * 4)) * step(.93, 1, v)
    return Vector((s * (x + far), .022 + math.sin(a) * r * (1 - .15 * v * max(0, -up)), 1.331 + up * (r * .9 if up > 0 else deep)))

# ---------------------------------------------------------------- long hair behind her
HAIRROW = [(1.600, .146), (1.470, .164), (1.330, .194), (1.200, .228), (1.160, .256), (1.115, .246)]      # soft waves to just below the sash, as on the sheet
def mane(u, v, off=0, waves=1):
    """The long hair as one mantle; u from her right (0) to her left (1), v from the crown to the tips. It waves more towards the tips."""
    s = 2 * u - 1; z = mix(v, *[q[0] for q in HAIRROW]); y = mix(v, *[q[1] for q in HAIRROW]); wide = mix(v, .120, .132, .172, .250, .300, .262) + off
    bow = mix(v, .110, .095, .080, .080, .080, .050); wave = waves * .054 * math.sin(v * WAVES + u * 5) * step(.22, .55, v)
    return Vector((wide * math.sin(s * 1.35) / math.sin(1.35) + wave * .8, y - bow * abs(s) ** 2.2 + off + wave * .3 + waves * .034 * math.cos(v * WAVES + u * 3) * step(.25, .6, v), z))
def fall_(u, v, off=0):
    """The long hair from the crown on: down to v = OVER it lies on the back of the head, then it is mane()."""
    if v >= OVER: return mane(u, v, off)
    q = v / OVER; s = 2 * u - 1; p = skull(math.pi - s * deg(108), deg(88 - 112 * q ** .9), .003 + .008 * step(0, .30, q) + off); return p.lerp(mane(u, OVER, off), step(.72, 1, q) * .999)
OVER = .24; WAVES = 17; TIPS = 4
MANE = (.06, .28, .46, .64, .82, 1)                     # four pieces a chain, as before: with five the streaming tips curled up like claws; where the pieces of the long hair meet; the first is the one bone all of it hangs from

# ---------------------------------------------------------------- locks of the head, ribbons and rapier
LOCKS = {"Hair_lock_front0": [skull(deg(-16), deg(64), .012), skull(deg(-40), deg(10), .016)],
         "Hair_lock_front1": [skull(deg(-12), deg(64), .012), skull(deg(0), deg(6), .016)],
         "Hair_lock_front2": [skull(deg(-6), deg(62), .012), skull(deg(38), deg(10), .016)]}
for s, k in ((1, "L"), (-1, "R")):                      # the long strands stay behind the cheek and come forward only under the chin
    LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(70), deg(26), .016), Vector((s * .142, -.018, 1.545)), Vector((s * .138, -.016, 1.490)), Vector((s * .126, -.038, 1.430)), Vector((s * .110, -.066, 1.375)), Vector((s * .098, -.082, 1.320)), Vector((s * .092, -.096, 1.262))]
for n_ in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2"):     # four pieces each, on the curve of the forehead
    a_, b_ = LOCKS[n_]; LOCKS[n_] = [a_.lerp(b_, t) + (a_.lerp(b_, t) - Vector((0, .02, 1.56))).normalized() * .014 * math.sin(math.pi * t) for t in (0, .34, .67, 1)]
SIDE = dict(R=.14, M=.50, L=.86)                        # the three main chains of the long hair; the others hang beside them
BESIDE = dict(R2=("R", .02), R3=("R", .26), M2=("M", .38), M3=("M", .62), L3=("L", .74), L2=("L", .98))
LILY = skull(deg(-63), deg(31), .008)                   # over her right ear
KNOT = LILY + Vector((-.004, .032, -.018))
RIBBONS = {"Ribbon_lily_0": ("J_Bip_C_Head", [KNOT, KNOT + Vector((-.020, .022, -.085)), KNOT + Vector((-.012, .040, -.180))]),
           "Ribbon_lily_1": ("J_Bip_C_Head", [KNOT, KNOT + Vector((-.004, .050, -.075)), KNOT + Vector((.012, .092, -.150))])}
for s, k in ((1, "L"), (-1, "R")):
    RIBBONS[f"Ribbon_neck{k}"] = ("J_Bip_C_UpperChest", [Vector((s * .004, -.082, 1.362)), front(s * .016, 1.300, .022), front(s * .026, 1.225, .016)])
    at = Vector((s * .262, -.030, 1.336))               # tails along the arm and down, so that they hang when the arm is lowered
    RIBBONS[f"Ribbon_arm{k}_0"] = (f"J_Bip_{k}_UpperArm", [at, at + Vector((s * .055, -.012, -.028)), at + Vector((s * .110, -.014, -.070))])
    RIBBONS[f"Ribbon_arm{k}_1"] = (f"J_Bip_{k}_UpperArm", [at, at + Vector((s * .030, -.008, -.045)), at + Vector((s * .060, -.006, -.100))])
BOW, BACKBOW = .66, 3.14                                # the silver flower of the chains, in front of her left hip (sheet of 1 January)
for i, (da, low) in enumerate(((-.17, .830), (.19, .850))):
    RIBBONS[f"Ribbon_back_{i}"] = ("J_Bip_C_Hips", [skirt(BACKBOW + da * t, sash_z(BACKBOW) + (low - sash_z(BACKBOW)) * t, .032 + .006 * t) for t in (0, .5, 1)])
for i, (da, low, far) in enumerate(((-.13, .815, .046), (.20, .860, .040))):
    RIBBONS[f"Ribbon_sash_{i}"] = ("J_Bip_C_Hips", [skirt(BOW + da * t, sash_z(BOW) + (low - sash_z(BOW)) * t, .030 + (far - .030) * t) for t in (0, .33, .66, 1)])
for n_, (parent_, pts_) in list(RIBBONS.items()):         # five or six points each, so that a ribbon bends softly
    RIBBONS[n_] = (parent_, [Vector(q) for q in eased(pts_, 6 if "sash" in n_ else 5)])
OPEN = .62                                              # the overskirt is cut up here, on her left in front, and shows the blue frills
RAPIER, BLADE = Vector((-.668, -.004, 1.296)), Vector((0, -1, 0))                                       # in her right fist: the grip runs across the palm

def grow():
    for c in range(SKC): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [skirt(math.tau * c / SKC, SKTOP + (skirt_low(math.tau * c / SKC) - SKTOP) * r / (SKR - 1), .008) for r in range(SKR)])
    for s, k in ((1, "L"), (-1, "R")):
        for c in range(6): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_LowerArm", [sleeve(s, v, math.tau * c / 6) for v in (.58, .72, .86, 1)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    # All long hair hangs from the one bone "Hair_tail_0", which Assets/Game/Joints.cs already sizes.
    bone_ = lambda u, v: mane(u, v, waves=.25)                 # the bones run almost straight: along the waves the streaming hair crumpled
    chain("Hair_tail", "J_Bip_C_Head", [bone_(.5, v) for v in MANE[:2]])
    for k, u in SIDE.items(): chain(f"Hair_tail_{k}", "Hair_tail_0", [bone_(.5, MANE[1])] + [bone_(u, v) for v in MANE[2:]])
    for k, (main, u) in BESIDE.items(): chain(f"Hair_tail_{k}", f"Hair_tail_{main}_2", [bone_(u, v) for v in MANE[TIPS:]])     # the tips only: whole chains beside them crumpled the hair when she ran
    for name, (parent, points) in RIBBONS.items(): chain(name, parent, points)
    single("Rapier", "J_Bip_R_Hand", RAPIER, BLADE * .1)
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
    soft = move("Fcl_EYE_Sorrow")                       # the outer corners a little lower: calm, not sly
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
parts("lielle_parts.py")

def kept(c, name):
    """Of the old body only neck, hands and the scalp stay; everything else gets new shapes."""
    if "HairBack" in name: return "HAIR", "hair"
    if "Body_00_SKIN" in name and .545 < abs(c.x) < .606: return "CLOTH", "lace"          # fingerless gloves (sheet): the palm is lace, the fingers are bare
    if "Body_00_SKIN" in name and (c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .545): return "SKIN", "skin"
cut(kept)

# No bone gets a size of its own here: her chains take the size of the bone they hang on, as Assets/Game/Joints.cs does it.
fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.70, .72, .85); SHADES["HAIR"] = (.77, .78, .87)                        # white hair needs a cool shade, in the game too
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(chin_=0)
short_chin()
def LAST(): card_face(open_=1.02, wide=1.0, tilt=0, iris_=1.05, brow=.002, stern=-.10, thick=1.0); ears_back(); close_needles()      # a grown face with open, gentle eyes and a small chin, as on the sheet
save(lambda g: np.clip(np.where(g < .5, np.array([.36, .37, .58]) * (.35 + .65 * g / .5), np.array([.36, .37, .58]) + (g - .5) / .5 * np.array([.48, .52, .38])), 0, 1))       # soft violet blue (sheet)

own_face()

# ---------------------------------------------------------------- pictures to compare with the card and the sheet
THUMB = {"J_Bip_R_Thumb1": turn("Z", -26) @ turn("X", 24), "J_Bip_R_Thumb2": turn("Z", -30), "J_Bip_R_Thumb3": turn("Z", -26)}          # lies round the grip
def stands():
    """Stands with both arms down, the rapier in her right hand points forward and down."""
    p = reach(L_UpperArm=((.55, .02, -.84), (0, -1, 0)), L_LowerArm=((.40, -.16, -.90), (0, -1, 0)), L_Hand=((.30, -.20, -.93), (0, -1, 0)),
              R_UpperArm=((-.55, .02, -.84), (0, -1, 0)), R_LowerArm=((-.45, -.06, -.89), (0, -1, 0)), R_Hand=((-.35, .35, -.86), (.15, -.85, -.50)))
    for f in ("Index", "Middle", "Ring", "Little"):
        for i in (1, 2, 3): p[f"J_Bip_R_{f}{i}"] = turn("Y", -(72 if i < 3 else 50))
    return p | THUMB
if review:
    os.makedirs(review, exist_ok=True)
    for o in [o for o in bpy.data.objects if o.type == "MESH"]: o.hide_render = True
    for low, one, high, mid_ in ((False, body, 1.90, .90), (True, simple, 1.66, .74)):
        if not low and "--grown" not in args: continue               # the grown body is drawn only when asked for
        tag = "small" if low else "grown"; fr = frame_of(stands(), low)
        got = [q for o in (one, face) for q in drawn(o, skinned(o, fr))]; stage((900, 900))
        for name, d in (("front", (0, -1, 0)), ("back", (0, 1, 0)), ("quarter", (-.6, -.75, .12)), ("right", (-1, 0, 0)), ("left", (1, 0, 0))): shot(os.path.join(review, f"{tag}-{name}.png"), d, (0, .03, mid_), high)
        head = stand("C_Head").z + .13 if low else 1.58; stage((700, 700))
        for name, d in (("face", (0, -1, 0)), ("face3", (-.62, -.78, .06)), ("profile-right", (-1, 0, 0)), ("profile-left", (1, 0, 0))): shot(os.path.join(review, f"{tag}-{name}.png"), d, (0, 0, head), .60)
        hide = {"Fcl_EYE_Iris_Hide": 1, "Fcl_EYE_Highlight_Hide": 1}
        for name, mood in (("face-blink", {"Fcl_EYE_Close": 1} | hide), ("face-joy", {"Fcl_EYE_Joy": 1, "Fcl_BRW_Joy": 1, "Fcl_MTH_Joy": .45} | hide)):
            for o in got: bpy.data.objects.remove(o)
            got = [q for o in (one, face) for q in drawn(o, skinned(o, fr, mood))]; shot(os.path.join(review, f"{tag}-{name}.png"), (0, -1, 0), (0, 0, head), .60)
        for o in got: bpy.data.objects.remove(o)
        got = [q for o in (one, face) for q in drawn(o, skinned(o, fr))]
        if low:
            s_ = math.radians(44); stage((900, 900))
            for name, d in (("game", (0, -math.cos(s_), math.sin(s_))), ("game-right", (-math.cos(s_), 0, math.sin(s_))), ("game-left", (math.cos(s_), 0, math.sin(s_))), ("game-back", (0, math.cos(s_), math.sin(s_)))):
                shot(os.path.join(review, f"{name}.png"), d, (0, 0, .74), 2.0, False)
            stage((400, 400)); shot(os.path.join(review, "game-real.png"), (0, -math.cos(s_), math.sin(s_)), (0, 0, .74), 4.7 * 400 / 1080, False)
        for o in got: bpy.data.objects.remove(o)
    # the hand round the hilt from four sides, then three poses of a fight; skirt and hair hang still here, the game moves them (Cloth.cs, Sway.cs)
    def limbs(**way): return reach(**way) | {f"J_Bip_R_{f}{i}": turn("Y", -(72 if i < 3 else 50)) for f in ("Index", "Middle", "Ring", "Little") for i in (1, 2, 3)} | THUMB | {"Rapier": turn("Z", -35)}          # for a thrust the blade turns 35 degrees in the fist and the wrist bends the rest
    guard = limbs(R_UpperArm=((-.45, -.55, -.70), (0, -.5, .8)), R_LowerArm=((-.10, -.95, .10), (0, 0, 1)), R_Hand=((-.05, -.72, -.50), (0, -.55, .8)), L_UpperArm=((.75, .35, -.55), (0, -1, 0)), L_LowerArm=((.65, .25, .70), (0, -1, 0)), L_Hand=((.5, .1, .85), (0, -1, 0)))
    lunge = limbs(R_UpperArm=((-.20, -.97, .10), (0, 0, 1)), R_LowerArm=((-.05, -1, .05), (0, 0, 1)), R_Hand=((0, -.75, -.60), (0, -.62, .77)), L_UpperArm=((.50, .80, -.20), (0, 0, 1)), L_LowerArm=((.35, .90, -.10), (0, 0, 1)), L_Hand=((.3, .9, -.1), (0, 0, 1))) | {"J_Bip_R_UpperLeg": turn("X", -38), "J_Bip_R_LowerLeg": turn("X", 38), "J_Bip_L_UpperLeg": turn("X", 30), "J_Bip_C_Spine": turn("X", 8)}
    up_ = limbs(R_UpperArm=((-.50, -.15, .85), (0, -1, 0)), R_LowerArm=((-.10, -.30, .95), (0, -1, 0)), R_Hand=((0, -.5, .85), (0, -.8, -.5)), L_UpperArm=((.95, 0, -.10), (0, -1, 0)), L_LowerArm=((.95, -.2, .10), (0, -1, 0)), L_Hand=((.95, -.2, .1), (0, -1, 0)))
    fr = frame_of(stands(), True); got = [q for o in (simple, face) for q in drawn(o, skinned(o, fr))]; at = fr["J_Bip_R_Hand"] @ RAPIER; stage((600, 600))
    for name, d in (("hand-front", (0, -1, .1)), ("hand-right", (-1, 0, .1)), ("hand-left", (.9, -.5, .1)), ("hand-top", (-.3, -.3, 1))): shot(os.path.join(review, f"{name}.png"), d, at, .42)
    for o in got: bpy.data.objects.remove(o)
    stage((900, 900))
    for name, pose in (("guard", guard), ("lunge", lunge), ("up", up_)):
        fr = frame_of(pose, True); got = [q for o in (simple, face) for q in drawn(o, skinned(o, fr))]
        for side, d in (("side", (-.9, -.35, .25)), ("front", (.25, -.8, .55))): shot(os.path.join(review, f"pose-{name}-{side}.png"), d, (0, -.1, .80), 2.0)
        for o in got: bpy.data.objects.remove(o)
