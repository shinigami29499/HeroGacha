"""Builds Lielle, the water rapier fighter, on the skeleton, face and hands of our own VRoid hero, like make_celeste.py builds Celestia.
blender -b --factory-startup -P Tools/make_lielle.py -- hero.vrm <out folder> [folder for pictures] [--grown: also pictures of the grown body]
Common parts: hero_base.py. Hair, clothes, lily and rapier: lielle_parts.py. Pictures: hero_view.py, the views stand at the end of this file.
Her look is the card (rapier/draft/rapier2-hush-24.png); the draft sheet only says what the card does not show (back and boots).
Neutral stand only: no attacks, skills or effects. Her eyes are open and light water blue (the owner's picture of her face, 29 December 2026), closed when she smiles or wins. There is no scabbard."""
import os
here = os.path.dirname(os.path.abspath(__file__))
MARK = "Lielle"
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))

# ---------------------------------------------------------------- colours, each with its shade
SHADED = dict(skin=("fbe6da", "dcaea6"), white=("f7f9fc", "9db0d3"), pale=("c6d5ea", "8aa0c9"), blue=("3b6bbd", "284a8c"), navy=("2f4d80", "223760"), hair=("e8f4fb", "9cc0e0"), deep=("b4d2ea", "7fa4cd"),
              lace=("eef2f8", "bfcadf"), silver=("d7e0ee", "93a2c0"), steel=("7e92b5", "58698e"), gold=("e3bf62", "b38c3c"), petal=("fefeff", "ccd5e9"), pearl=("c9d9ee", "93a9cc"))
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
SKTOP, SKLOW = 1.060, .740
FOLDS, FOLD = 9, .017                                  # few deep folds, as on the card
def sash_z(a): return 1.047 + .030 * math.sin(a)          # lower on her right hip, higher on her left, as on the card
def skirt(a, z, off=0):
    """A point of the skirt at angle a and height z; off: how far this layer lies over the innermost one."""
    t = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); s, c = math.sin(a), math.cos(a); top = around(SKTOP, a, .006)
    low = Vector((s * .236, .006 - c * (.184 if c > 0 else .212), z)); k = t ** .78; p = top.lerp(low, k); p.z = z
    out = Vector((s, -c, 0)).normalized(); return p + out * (off + FOLD * t ** 1.3 * math.cos(FOLDS * a) + .014 * math.sin(math.pi * min(1, t * .8)))

# ---------------------------------------------------------------- sleeves: apart from the dress, from the upper arm to the middle of the forearm
SLEEVE = (.232, .500)
def sleeve(s, v, a, off=0):
    """Round the arm; a = 0 is up, the wide part hangs down from the arm. The hem is cut in bows."""
    x = SLEEVE[0] + (SLEEVE[1] - SLEEVE[0]) * v; r = mix(v, .037, .041, .050, .064, .078) + off; deep = mix(v, .040, .052, .080, .115, .142) + off; up = math.cos(a); k = 1 + .13 * v ** 1.5 * math.cos(6 * a); r, deep = r * k, deep * k
    far = .020 * v * max(0, -up) + .018 * abs(math.sin(a * 4)) * step(.93, 1, v)
    return Vector((s * (x + far), .022 + math.sin(a) * r * (1 - .15 * v * max(0, -up)), 1.331 + up * (r * .9 if up > 0 else deep)))

# ---------------------------------------------------------------- long hair behind her
HAIRROW = [(1.600, .146), (1.470, .156), (1.290, .190), (1.040, .238), (.780, .262), (.540, .236)]       # in the fight the tips hang about at her knees
def mane(u, v, off=0):
    """The long hair as one mantle; u from her right (0) to her left (1), v from the crown to the tips. It waves more towards the tips."""
    s = 2 * u - 1; z = mix(v, *[q[0] for q in HAIRROW]); y = mix(v, *[q[1] for q in HAIRROW]); wide = mix(v, .120, .132, .168, .238, .286, .236) + off
    bow = mix(v, .110, .095, .080, .080, .080, .050); wave = .028 * math.sin(v * 14 + u * 9) * step(.2, .5, v)
    return Vector((wide * math.sin(s * 1.35) / math.sin(1.35) + wave * .8, y - bow * abs(s) ** 2.2 + off + wave * .6, z))
def fall_(u, v, off=0):
    """The long hair from the crown on: down to v = OVER it lies on the back of the head, then it is mane()."""
    if v >= OVER: return mane(u, v, off)
    q = v / OVER; s = 2 * u - 1; p = skull(math.pi - s * deg(108), deg(88 - 112 * q ** .9), .003 + .008 * step(0, .30, q) + off); return p.lerp(mane(u, OVER, off), step(.72, 1, q) * .999)
OVER = .24
MANE = (.06, .28, .46, .64, .82, 1)                     # where the pieces of the long hair meet; the first is the one bone all of it hangs from

# ---------------------------------------------------------------- locks of the head, ribbons and rapier
LOCKS = {"Hair_lock_front0": [skull(deg(-16), deg(64), .012), skull(deg(-40), deg(10), .016)],
         "Hair_lock_front1": [skull(deg(-12), deg(64), .012), skull(deg(0), deg(6), .016)],
         "Hair_lock_front2": [skull(deg(-6), deg(62), .012), skull(deg(38), deg(10), .016)]}
for s, k in ((1, "L"), (-1, "R")):                      # the long strands stay behind the cheek and come forward only under the chin
    LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(70), deg(26), .016), Vector((s * .138, -.016, 1.490)), Vector((s * .110, -.066, 1.375)), Vector((s * .092, -.096, 1.262))]
LILY = skull(deg(-63), deg(31), .008)                   # over her right ear
KNOT = LILY + Vector((-.004, .032, -.018))
RIBBONS = {"Ribbon_lily_0": ("J_Bip_C_Head", [KNOT, KNOT + Vector((-.020, .022, -.085)), KNOT + Vector((-.012, .040, -.180))]),
           "Ribbon_lily_1": ("J_Bip_C_Head", [KNOT, KNOT + Vector((-.004, .050, -.075)), KNOT + Vector((.012, .092, -.150))])}
for s, k in ((1, "L"), (-1, "R")):
    RIBBONS[f"Ribbon_neck{k}"] = ("J_Bip_C_UpperChest", [Vector((s * .004, -.082, 1.362)), front(s * .016, 1.300, .022), front(s * .026, 1.225, .016)])
    at = Vector((s * .262, -.030, 1.336))               # tails along the arm and down, so that they hang when the arm is lowered
    RIBBONS[f"Ribbon_arm{k}_0"] = (f"J_Bip_{k}_UpperArm", [at, at + Vector((s * .055, -.012, -.028)), at + Vector((s * .110, -.014, -.070))])
    RIBBONS[f"Ribbon_arm{k}_1"] = (f"J_Bip_{k}_UpperArm", [at, at + Vector((s * .030, -.008, -.045)), at + Vector((s * .060, -.006, -.100))])
BOW, BACKBOW = .95, 2.75                                # the bow of the sash sits in front of her left hip, a smaller one at the back under the lacing
for i, (da, low) in enumerate(((-.12, .880), (.14, .905))):
    RIBBONS[f"Ribbon_back_{i}"] = ("J_Bip_C_Hips", [skirt(BACKBOW + da * t, sash_z(BACKBOW) + (low - sash_z(BACKBOW)) * t, .032 + .006 * t) for t in (0, .5, 1)])
for i, (da, low, far) in enumerate(((-.13, .815, .046), (.20, .860, .040))):
    RIBBONS[f"Ribbon_sash_{i}"] = ("J_Bip_C_Hips", [skirt(BOW + da * t, sash_z(BOW) + (low - sash_z(BOW)) * t, .030 + (far - .030) * t) for t in (0, .33, .66, 1)])
RAPIER, BLADE = Vector((-.668, -.004, 1.296)), Vector((0, -1, 0))                                       # in her right fist: the grip runs across the palm

def grow():
    for c in range(10): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [skirt(math.tau * c / 10, SKTOP + (SKLOW - SKTOP) * r / 3, .008) for r in range(4)])
    for s, k in ((1, "L"), (-1, "R")):
        for c in range(3): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_LowerArm", [sleeve(s, v, math.tau * c / 3) for v in (.62, .81, 1)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    # All long hair hangs from the one bone "Hair_tail_0", which Assets/Game/Joints.cs already sizes.
    chain("Hair_tail", "J_Bip_C_Head", [mane(.5, v) for v in MANE[:2]])
    for k, u in (("R", .14), ("M", .5), ("L", .86)): chain(f"Hair_tail_{k}", "Hair_tail_0", [mane(.5, MANE[1])] + [mane(u, v) for v in MANE[2:]])
    for name, (parent, points) in RIBBONS.items(): chain(name, parent, points)
    single("Rapier", "J_Bip_R_Hand", RAPIER, BLADE * .1)
def single(name, parent, at, way):
    b = bones.new(name); b.head = back @ Vector(at); b.tail = back @ (Vector(at) + Vector(way)); b.parent = bones[parent]
def chain_at(name, parent, points):
    """A chain for Assets/Game/Cloth.cs: one bone in every point, the last one carries nothing."""
    up = parent
    for i, p in enumerate(points):
        way = points[i + 1] - p if i + 1 < len(points) else (p - points[i - 1]) * .3
        b = bones.new(f"{name}_{i}"); b.head = back @ p; b.tail = back @ (p + way); b.parent = bones[up]; up = b.name
skeleton(grow)

HALF = .04                                              # how far her lids are down at rest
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
def slim():
    """Her own face: not the round one of the others but narrow towards a small chin, as on the card. In the face and in every expression."""
    m, back = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; at = [m @ k.co for k in keys[0].data]
    for i, p in enumerate(at):
        ear = step(-.025, .025, p.y) * step(.078, .104, abs(p.x)); t = step(1.520, 1.440, p.z) * (1 - ear); d = back @ Vector((-p.x * (.045 * step(1.560, 1.500, p.z) * (1 - ear) + .125 * t), .004 * t * step(.03, .0, p.y), 0))
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
slim()
def large_eyes(grow=1.15, nearer=.0030):
    """Eyes a little larger and closer together (design lead, 29 December 2026, after her face cards). Whites, iris, lids, lashes and the skin round them slide along the curve of the face, in the face and in every expression."""
    m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks; at = [m @ k.co for k in keys[0].data]
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}
    ring_ = [at[i] for i in of("EyeIris")]; ex, ez = float(np.mean([abs(p.x) for p in ring_])), float(np.mean([p.z for p in ring_]))
    near = [at[i] for i in of("_Face_00_SKIN") if abs(abs(at[i].x) - ex) < .045 and abs(at[i].z - ez) < .040 and at[i].y < -.02]; form = lambda x, z: [1, x * x, z, z * z, x * x * z, x ** 4]
    fit = np.linalg.lstsq(np.array([form(p.x, p.z - ez) for p in near]), np.array([p.y for p in near]), rcond=None)[0]; deep = lambda x, z: float(np.dot(fit, form(x, z - ez)))
    def moved(p):
        dx, dz = abs(p.x) - ex, p.z - ez; t = step(1.75, .85, math.hypot(dx / .030, dz / .026)) * step(.0, -.035, p.y) * step(.004, .016, abs(p.x))
        if t <= 0: return p
        x, z = math.copysign(ex + dx * (1 + (grow - 1) * t) - nearer * t, p.x), ez + dz * (1 + (grow - 1) * t); return Vector((x, p.y + deep(x, z) - deep(p.x, p.z), z))
    for k in keys:
        for q in k.data: q.co = back @ moved(m @ q.co)
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
    print("EYES at %.4f %.4f from %d places of skin" % (ex, ez, len(near)))
large_eyes()
parts("lielle_parts.py")

def kept(c, name):
    """Of the old body only neck, hands and the scalp stay; everything else gets new shapes."""
    if "HairBack" in name: return "HAIR", "hair"
    if "Body_00_SKIN" in name and (c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .545): return "SKIN", "skin"
cut(kept)

# No bone gets a size of its own here: her chains take the size of the bone they hang on, as Assets/Game/Joints.cs does it.
fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.66, .71, .87); SHADES["HAIR"] = (.72, .80, .92)                        # white hair needs a cool shade, in the game too
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(chin_=0)
def short_chin(up=.0085, back_=.0050):
    """Her chin ends under the lips and the jaw is a little shorter (design lead, 29 December 2026), in the face and in every expression."""
    m, inv = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; at = [m @ k.co for k in keys[0].data]
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}
    skin, inside = of("_Face_00_SKIN"), of("FaceMouth"); low = min(at[i].z for i in skin); lips = [at[i].z for i in skin if abs(at[i].x) < .016 and at[i].y < -.06 and any((at[i] - at[j]).length < .0006 for j in inside)]; mouth = min(lips) if lips else low + .036
    for i in skin:
        p = at[i]; t = step(mouth - .003, low + .002, p.z) * step(.035, -.02, p.y); d = inv @ Vector((0, back_ * t * step(-.02, -.06, p.y), up * t))
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
    print("CHIN mouth %.4f chin %.4f" % (mouth, low))
short_chin()
save(lambda g: np.clip(np.where(g < .5, np.array([.08, .26, .54]) * (.35 + .65 * g / .5), np.array([.08, .26, .54]) + (g - .5) / .5 * np.array([.55, .60, .42])), 0, 1))       # deep water blue

def own_face():
    """Her eyes, brows, lids and mouth are painted by us: Tools/paint_eyes.py and Tools/paint_face.py write them into Assets/Lielle, and here they replace those of the source."""
    import shutil
    own = os.path.join(os.path.dirname(here), "Assets", "Lielle"); names_ = dict(l.split("=") for l in open(os.path.join(folder, "materials.txt"), encoding="utf-8").read().split("\n") if "=" in l)
    for m in face.data.materials:
        file = next((v for k, v in names_.items() if m.name.startswith(k)), None); path = os.path.join(own, file or "none")
        if not os.path.exists(path): continue
        if os.path.abspath(folder) != os.path.abspath(own): shutil.copy2(path, os.path.join(folder, file))
        for n in m.node_tree.nodes:
            if n.type == "TEX_IMAGE": n.image = bpy.data.images.load(path)
own_face()

# ---------------------------------------------------------------- pictures to compare with the card and the sheet
def reach(**way):
    """Arms by where they point in the room: bone = (way of the arm, way of the thumb)."""
    p, seen_ = {}, {}
    for n, (x, t) in way.items():
        k, part = n.split("_"); x = Vector(x).normalized(); t = Vector(t); t = (t - x * t.dot(x)).normalized(); X = x if k == "L" else -x; Y = -t; r = Matrix((X, Y, X.cross(Y))).transposed()
        up = {"LowerArm": "UpperArm", "Hand": "LowerArm"}.get(part); above = seen_.get(f"{k}_{up}", RIGHT); seen_[n] = r; p[f"J_Bip_{n}"] = above.inverted() @ r
    return p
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
