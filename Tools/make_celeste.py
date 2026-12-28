"""Builds Celeste, the healer (Design/celeste/model-sheet.png), on the skeleton, face and hands of our own VRoid hero, like make_red.py builds Lin.
blender -b --factory-startup -P Tools/make_celeste.py -- hero.vrm Assets/Celeste [folder for pictures]
Common parts: hero_base.py. Hair, clothes, halo and staff: celeste_parts.py. Pictures: hero_view.py.
Sizes are measured in the sheet (2752 x 1536): one pixel there is .001413 m, her soles stand at 1428, the middle of the front view is at 423."""
import os
here = os.path.dirname(os.path.abspath(__file__))
MARK = "Celeste"
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))

# ---------------------------------------------------------------- colours: the 16 of the sheet (Design/celeste/board.py), each with its shade
SHADED = dict(skin=("fbe6da", "dcaea6"), robe=("f6f6f8", "b9bcd8"), bronze=("b0835a", "7d573c"), lining=("4a5078", "34385a"), navy=("34344e", "232338"), hair=("f5e7cb", "d6b699"), deep=("e4cda9", "c29c82"),
              halo=("fff3cc", "f0d48e"), crystal=("fff6da", "efd59a"), rose=("d9647c", "a8425e"), tassel=("94405c", "682a42"), petal=("eb8d9e", "bf5670"), gold=("d3aa70", "9e7646"), wood=("5b4a45", "3b2f2f"))
COLOURS = {n: c for n, (c, _) in SHADED.items()}
NAMES = list(COLOURS)
def tones(name, base):
    c = SHADED[name][1]; return np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]), np.clip(base * 1.03 + .005, 0, 1)

# ---------------------------------------------------------------- cloth that hangs: surfaces P(u, v), u across, v from the fixed edge (0) to the hem (1). The bones of the springs lie on the same surfaces.
mix = lambda t, *q: float(np.interp(t, np.linspace(0, 1, len(q)), q))
BELT, HEM = 1.050, .195
def robe_front(u, v):
    s = 2 * u - 1; z = BELT + (HEM + .012 - BELT) * v - .012 * (1 - s * s) * v ** 3; half = mix(v, .121, .117, .104, .089, .076)
    return Vector((s * half, mix(v, -.110, -.128, -.138, -.143, -.146) + abs(s) ** 2.6 * mix(v, .060, .058, .052, .046, .040), z))
def robe_back(u, v):
    a0 = math.radians(mix(v, 64, 43, 45, 44, 41)); a = a0 + (math.tau - 2 * a0) * u; s, c = math.sin(a), math.cos(a); e = .92
    wide, mid, front, back = mix(v, .126, .188, .224, .263, .300), mix(v, -.012, .004, .020, .036, .050), mix(v, .092, .116, .104, .090, .080), mix(v, .088, .118, .150, .180, .212)
    fold = .011 * v ** 1.2 * math.cos(9 * (a - math.pi))
    return Vector((math.copysign(abs(s) ** e, s) * (wide + fold * .7), mid - math.copysign(abs(c) ** e, c) * ((front if c > 0 else back) + fold), BELT + (HEM + .035 * abs(s) ** 2 * (1 if c > -.5 else .6) - BELT) * v))
def cape(u, v, off=0):
    """Hangs over lowered arms: from the neck over the shoulders to the elbows."""
    a0 = math.radians(mix(v, 26, 32, 28, 24, 21)); a = a0 + (math.tau - 2 * a0) * u; s, c = math.sin(a), math.cos(a); side = abs(s) ** 1.4
    wide = mix(v, .066, .158, .216, .258, .296) + off; front, back = mix(v, .062, .120, .150, .156, .150) + off, mix(v, .058, .098, .128, .150, .166) + off
    low = 1.082 + .066 * side if c > 0 else 1.108 + .040 * side; top = 1.392
    drop = mix(v, 0, .13, .38, .68, 1) * (1 - side) + mix(v, 0, .10, .34, .66, 1) * side
    fold = .006 * v ** 1.5 * math.cos(7 * (a - math.pi))
    return Vector((s * (wide + fold), .022 - c * ((front if c > 0 else back) + fold), top + (low - top) * drop + off))
SLEEVE = (.300, .575)                                  # from above the elbow to the wrist
def sleeve(s, v, a, off=0):
    """Round the arm; a = 0 is up, the wide part hangs down from the arm."""
    x = SLEEVE[0] + (SLEEVE[1] - SLEEVE[0]) * v; r = mix(v, .050, .054, .060, .066, .070) + off; deep = mix(v, .052, .078, .112, .146, .172) + off; up = math.cos(a)
    return Vector((s * (x + .020 * v * max(0, -up)), .022 + math.sin(a) * r * (1 - .18 * v * max(0, -up)), 1.331 + up * (r * .86 if up > 0 else deep)))

HANGS = {"Front": (robe_front, (.06, .5, .94), 3), "Back": (robe_back, (.03, .265, .5, .735, .97), 3), "Cape": (cape, (.05, .275, .5, .725, .95), 2)}
HAIRROW = [(1.590, .146), (1.470, .152), (1.300, .182), (1.080, .232), (.870, .258), (.670, .222)]                        # height and depth of the long hair behind her
def mane(u, v, off=0):
    """The long hair as one mantle; u from her right (0) to her left (1), v from the crown of the braid to the tips."""
    s = 2 * u - 1; z = mix(v, *[q[0] for q in HAIRROW]); y = mix(v, *[q[1] for q in HAIRROW]); wide = mix(v, .122, .128, .158, .232, .262, .170) + off
    bow = mix(v, .110, .092, .078, .080, .075, .040)
    return Vector((wide * math.sin(s * 1.35) / math.sin(1.35), y - bow * abs(s) ** 2.2 + off, z))
MANE = (.14, .42, .70, 1)                             # where the pieces of the long hair meet
LOCKS = {"Hair_lock_front0": [skull(deg(4), deg(62), .012), skull(deg(-36), deg(4), .016)],
         "Hair_lock_front1": [skull(deg(8), deg(62), .012), skull(deg(44), deg(6), .016)]}
for s, k in ((1, "L"), (-1, "R")):
    LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(72), deg(26), .014), Vector((s * .126, -.018, 1.480)), Vector((s * .102, -.060, 1.330))]
ROSE = Vector((-.146, .030, 1.626))                                    # at her right temple, as on her card
STAFF, STAFF_UP = Vector((.668, -.004, 1.296)), Vector((0, -1, 0))                                       # in her left fist: the shaft runs across the palm

def grow():
    for name, (P, us, rows) in HANGS.items():
        for c, u in enumerate(us): chain_at(f"Cloth_{name}_{c}", "J_Bip_C_UpperChest" if name == "Cape" else "J_Bip_C_Hips", [P(u, .25 + .75 * r / rows if name == "Cape" else r / rows) for r in range(rows + 1)])
    for s, k in ((1, "L"), (-1, "R")):
        for c in range(3): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_LowerArm", [sleeve(s, v, math.tau * c / 3) for v in (.25, 1)])
        chain(f"Tassel_tail_{k}", "J_Bip_C_Hips", [(s * .076, -.128, 1.030), (s * .076, -.150, .815)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    for k, u in (("R", .14), ("M", .5), ("L", .86)): chain(f"Hair_tail_{k}", "J_Bip_C_Head", [mane(u, v) for v in MANE])
    single("Halo", "J_Bip_C_Head", (0, .19, 1.640), (0, 0, .1)); single("Staff", "J_Bip_L_Hand", STAFF, STAFF_UP * .1)
    single("Lantern", "Staff", STAFF + STAFF_UP * .84, STAFF_UP * .1)           # the head of the staff: her light leaves from here (Holy.Lantern finds it by name)
def single(name, parent, at, way):
    b = bones.new(name); b.head = back @ Vector(at); b.tail = back @ (Vector(at) + Vector(way)); b.parent = bones[parent]
def chain_at(name, parent, points):
    """A chain for Assets/Game/Cloth.cs: one bone in every point, the last one carries nothing."""
    up = parent
    for i, p in enumerate(points):
        way = points[i + 1] - p if i + 1 < len(points) else (p - points[i - 1]) * .3
        b = bones.new(f"{name}_{i}"); b.head = back @ p; b.tail = back @ (p + way); b.parent = bones[up]; up = b.name
skeleton(grow)

def soften():
    """Her quiet face is tender, not stern: brows and lids a little of the soft expressions, wider irises, corners of the mouth up. It goes into the face itself, and so into every expression."""
    m, back = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; base = [k.co.copy() for k in keys[0].data]; add_ = [Vector() for _ in base]
    for n, x in (("Fcl_BRW_Sorrow", .22), ("Fcl_BRW_Joy", .75), ("Fcl_EYE_Close", -.10), ("Fcl_EYE_Sorrow", .22)):
        for i, q in enumerate(keys[n].data): add_[i] += (q.co - base[i]) * x
    brow = {i for p in face.data.polygons if "FaceBrow" in face.data.materials[p.material_index].name for i in p.vertices}
    iris = {i for p in face.data.polygons if "EyeIris" in face.data.materials[p.material_index].name for i in p.vertices}; put = lambda i, d: add_[i].__iadd__(back @ d)
    for i, q in enumerate(base):
        p = m @ q
        if i in iris: s = 1 if p.x > 0 else -1; put(i, Vector(((p.x - s * .0502) * .24, 0, (p.z - 1.536) * .05)))
        z = MOUTH; near = math.exp(-((p.z - z) / .013) ** 2) * step(.034, .018, abs(p.x)) * step(-.04, -.07, p.y); put(i, Vector((0, 0, near * (.0072 * min(1, abs(p.x) / .018) ** 1.8 - .0022))))
    for k in keys:
        for q, d in zip(k.data, add_): q.co += d
        if k.name in ("Fcl_BRW_Sorrow", "Fcl_BRW_Angry"):            # her brows are longer and rounder than those of the source: keep them off the lids
            for i in brow: k.data[i].co += back @ Vector((0, -.0035, .0050))
    for v, k in zip(face.data.vertices, keys[0].data): v.co = k.co
MOUTH = float(np.mean([(face.matrix_world @ face.data.vertices[i].co).z for p in face.data.polygons if "FaceMouth" in face.data.materials[p.material_index].name for i in p.vertices if abs((face.matrix_world @ face.data.vertices[i].co).x) > .012]))
soften()
parts("celeste_parts.py")

def kept(c, name):
    """Of the old body only neck, hands and the scalp stay; everything else is under cloth and gets new shapes."""
    if "HairBack" in name: return "HAIR", "hair"
    if "Body_00_SKIN" in name and (c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .46): return "SKIN", "skin"
cut(kept)

# sizes of her own bones in the fight, against the grown body; the same numbers must stand in Assets/Game/Joints.cs
SIZES |= {f"Cloth_{n}_{c}_0": longer(.74) for n in ("Front", "Back") for c in range(6)} | {f"Cloth_Cape_{c}_0": longer(.80) for c in range(6)} | {f"Hair_tail_{k}_0": .90 for k in "LMR"} | {"Halo": 1.12, "Staff": .80} | {f"Tassel_tail_{k}_0": longer(.80) for k in "LR"}
SIZES = {n: v for n, v in SIZES.items() if n in JOINT}
fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); soft_profile(.0036, .0018)
save(lambda g: np.clip(np.where(g < .45, np.array([.70, .37, .71]) * (.45 + .55 * g / .45) + .03, np.array([.73, .40, .74]) + (g - .45) / .55 * np.array([.26, .50, .25])), 0, 1))
exec(compile(open(os.path.join(here, "celeste_show.py"), encoding="utf-8").read(), "celeste_show.py", "exec"))
