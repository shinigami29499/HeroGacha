"""Builds Anselm, "The White Rampart": the captain of the high priestess's guard, a tall knight in white steel and gold with a long white cape, a spear in his right hand and a sheathed sword on his left hip, on the skeleton, face and hands of our own VRoid hero, made into a man's.
blender -b --factory-startup -P Tools/make_anselm.py -- hero.vrm <out folder> <folder for pictures or ->
His look is the owner's drawing of 1 January 2027 (work/knight-owner-2027-01-01: card.webp, sheet.webp, 1344 x 756). One pixel of the sheet is .00254 m of the fight body (the same as Reinhart's sheet: chin at row 205, floor at row 718); the middle of the front view is column 270, depth 0 of the left view is column 545.
Common parts: hero_base.py, hero_face.py, hero_dress.py; the measures and all pieces: anselm_parts.py; pictures: hero_view.py, show_form.py.
Bones: Cloth_Cloak_0..12_0..6 the long cape (the name Assets/Game/Cloth.cs knows as a cloak), Cloth_MantleL/R_0..6_0..4 the short cape over the shoulders, Cloth_Apron_0..2_0..5 the tabard before his legs, Hair_lock_* the locks, Staff the spear in the right fist (the bone of a pole in the right hand, which Assets/Game/StaffHand.cs carries upright), Sword the sheathed sword on the left hip, Hang_chain the chain between the two medallions.
Metres, Z up, he looks to -Y, his left is +X."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Anselm"; FORM = 2
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours: plain, shade, light
SHADED = dict(skin=("f6d5bc", "d99d80", "ffe9d6"), hair=("e3c88e", "a88247", "fbecbc"), under=("c8a76a", "8e6d3c", "e2c88e"), steel=("d2d7e0", "8089a3", "ffffff"), iron=("5a6074", "333849", "868ca1"),
              cream=("eee2c9", "bfae8c", "fff8e8"), lining=("c5a98a", "8f7458", "dfc7a6"), gold=("cfa44d", "866425", "f7df8c"), leather=("75482f", "432818", "a06b49"), dleather=("54382a", "2e1d16", "765340"),
              black=("2a2b33", "14141a", "4b4c58"), dark=("3a322e", "1f1a18", "5a4f49"), glow=("49c4d8", "2788a6", "bdf3fa"), ruby=("c4283a", "761224", "f2756f"), shaft=("5b3f32", "33221a", "80604e"), silver=("b3bccb", "737c91", "eef3fa"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])

# ---------------------------------------------------------------- the sheet: pixels to metres of the fight body
PXM = .00254
FX = lambda px: (px - 270) * PXM                        # the front view: to his left is positive
ZR = lambda row: (718 - row) * PXM                      # height
SY = lambda px: (px - 545) * PXM                        # the left view: he looks to the left of the picture, so ahead is negative

# ---------------------------------------------------------------- the skull of the source is tall; his head is 83 pixels from the chin to the top of the hair: what lies above the hairline is pressed down
Z0_, K_ = 1.595, .45
for one in (face, body):
    m_, back_ = one.matrix_world.copy(), one.matrix_world.inverted(); keys_ = [k.data for k in one.data.shape_keys.key_blocks] if one.data.shape_keys else []
    for data in keys_ + [one.data.vertices]:
        for v in data:
            p = m_ @ v.co
            if p.z > Z0_ and abs(p.x) < .3: p = Vector((p.x, p.y, Z0_ + (p.z - Z0_) * K_))
            if p.z > 1.38 and p.y > .03 and abs(p.x) < .3: q_ = min(1, (p.z - 1.38) / .06); p.y = .03 + (p.y - .03) * (1 - .22 * q_ * q_ * (3 - 2 * q_))          # round skull: the back of the head is not so deep
            v.co = back_ @ p

# ---------------------------------------------------------------- shoulders wider than on the source: the pauldrons of the sheet reach from the neck to x = .30
WIDER = .040
_narrow = on_arm
def on_arm(p): q = _narrow(p); return q + Vector((math.copysign(WIDER, p.x), 0, 0))

# ---------------------------------------------------------------- from the fight body to the grown one, for what hangs from one bone (the way Suyin's panels do)
def frame_of_bone(name):
    """Two maps for a part that hangs stiffly from one bone: to the grown file (from the fight) and to the fight (from the grown file)."""
    j, s, k = JOINT[name].copy(), SMALL[name][0].copy(), SMALL[name][1]
    return (lambda q: j + (Vector(q) - s) / k), (lambda p: s + (Vector(p) - j) * k)
SIZES |= {"Staff": .80}; JOINT = {b.name: group(b.name)(rig.matrix_world @ b.head_local) for b in rig.data.bones}; fight_build()          # the spear hangs on a bone of .80 (Assets/Game/Joints.cs, Builds.staff)
UCg, UCs = frame_of_bone("J_Bip_C_UpperChest"); Hg, Hs = frame_of_bone("J_Bip_C_Hips")

# ---------------------------------------------------------------- the long cape and the mantle, in the fight body. a: round the trunk, 0 ahead and positive to his left; v: 0 at the neck, 1 at the hem
CLOAKS, CROWS, MANTLES, MROWS, APRONS, AROWS = 13, 7, 7, 5, 4, 8
def cape_edge(v): return deg(46 - 8 * v)                               # the front edges: over the medallions at the top, at x = .27 at the hem, so that the sword hangs in the opening
def cape_hem(a): return .205 - .032 * math.sin(a) ** 2 + .016 * math.sin(5 * a + 1.0) + .008 * math.sin(9 * a + .4)
def cape_pt(a, v, off=0):
    s, c = math.sin(a), math.cos(a); w = .175 + .245 * v ** 1.55 + .045 * v ** 3 + off; df = .115 + .035 * v + off; db = .100 + .125 * v ** 1.25 + off; yc = .035 + .012 * v
    z = 1.262 + (cape_hem(a) - 1.262) * v
    return Vector((math.copysign(abs(s) ** .88, s) * w, yc - (df if c > 0 else db) * math.copysign(abs(c) ** .88, c), z))
def cloak_a(u, v): e = cape_edge(v); return e + (math.tau - 2 * e) * u
def cloak_pt(u, v, off=0): return cape_pt(cloak_a(u, v), v, off)
def mantle_edge(v): return deg(46)
def mantle_pt(a, v, off=0):
    """The short cape over the shoulders: a dome that begins at the collar and ends at the height of the chest over the arms, lower behind."""
    s, c = math.sin(a), math.cos(a); r = .124 + (.020 + .150 * max(0, -c) ** 1.2) * v ** .95 + off; zh = 1.200 - .170 * max(0, -c) ** 1.2; z = 1.268 + (zh - 1.268) * v ** 1.1
    df = .112 + .045 * v + off; db = .094 + .070 * v + off
    return Vector((math.copysign(abs(s) ** .90, s) * r, .012 - (df if c > 0 else db) * math.copysign(abs(c) ** .90, c), z))
def mantle_a(side, u, v): e = mantle_edge(v); return e + (math.pi - e) * u if side > 0 else -(e + (math.pi - e) * u)
def apron_pt(u, v, off=0):
    """The tabard before his legs: u from his right to his left (0 to 1), v from the belt (0) to the point (1)."""
    x = (u - .5) * 2; half = float(np.interp(v, [0, .12, .5, .86, 1], [.105, .094, .078, .076, .076])); zb = .925; zh = .176 + .059 * abs(x)
    y = -float(np.interp(v, [0, .2, .4, .6, 1], [.128, .136, .146, .142, .124])) - off
    return Vector((x * half, y, zb + (zh - zb) * v))

# ---------------------------------------------------------------- his head: the source is taller than his, so face and hair are read off the sheet
HEADSIZE, NARROW, DEEP = .815, .76, .95
def head_at(q):
    """A place on the head as it is in the fight, taken back to the head of the source."""
    j, o, k = Vector((0, .0120, 1.4693)), Vector((0, .0100, 1.3236)), 1.08 * HEADSIZE; d = Vector(q) - o; return j + Vector((d.x / NARROW, d.y / DEEP, d.z)) / k
HAIRZ = (1.380, 1.418, 1.436, 1.450, 1.462, 1.473, 1.483, 1.491, 1.497)          # the fair hair as one mass: half width, front and back at a height
def mass(a, z, off=0):
    """A place on the hair: degrees from the front (positive to his left), height in the fight."""
    w, f, b = (float(np.interp(z, HAIRZ, c)) for c in ((.074, .081, .082, .081, .076, .067, .054, .038, .015), (-.088, -.094, -.097, -.097, -.092, -.082, -.066, -.045, -.012), (.050, .060, .064, .066, .064, .060, .052, .040, .020)))
    s_, c_ = math.sin(math.radians(a)), math.cos(math.radians(a)); return Vector((s_ * (w + off), (f + b) / 2 - c_ * ((b - f) / 2 + off), z))
TUFTS = {}                                             # name: (points of the lock in the source's head, half width)
def tuft(name, pts, wide): TUFTS[name] = ([head_at(mass(*p) if len(p) < 3 or p[0] > 1 or p[0] < -1 else p) for p in pts], wide)
def on(a, z, off=.004): return tuple(mass(a, z, off))
# combed back and up from a parting on the right of his brow, the big locks sweep over the forehead to his left temple; short at the sides and the nape
tuft("sweep_0", [on(-8, 1.440, -.003), on(2, 1.474), on(24, 1.492, .005), on(52, 1.486, .006), on(78, 1.463, .007), (.104, -.050, 1.442)], .0250)
tuft("sweep_1", [on(-2, 1.440, -.003), on(12, 1.470), on(34, 1.484, .005), on(62, 1.472, .006), on(88, 1.452, .008), (.110, -.030, 1.430)], .0250)
tuft("sweep_2", [on(10, 1.438, -.003), on(26, 1.462), on(48, 1.474, .005), on(74, 1.462, .006), on(98, 1.442, .007), (.104, .004, 1.418)], .0220)
tuft("sweep_3", [on(-18, 1.438, -.003), on(-14, 1.468), on(-4, 1.488, .004), on(18, 1.497, .005), on(40, 1.494, .005), on(68, 1.476, .005)], .0230)
tuft("right_0", [on(-16, 1.440, -.003), on(-30, 1.466), on(-52, 1.478, .005), on(-76, 1.460, .006), on(-98, 1.440, .007), (-.088, .016, 1.420)], .0230)
tuft("right_1", [on(-30, 1.438, -.003), on(-46, 1.458), on(-70, 1.466, .005), on(-94, 1.448, .006), on(-114, 1.428, .006), (-.075, .050, 1.408)], .0200)
for j_, a_ in enumerate((128, 146, 164, 180, 196, 214, 232)):          # short layered locks round the back of the skull, hugging it, ending at the nape
    z0_ = 1.464 - .004 * (j_ % 2); tuft(f"nape_{j_}", [on(a_, z0_, .004), on(a_, z0_ - .028, .006), on(a_, z0_ - .052, .006), on(a_, z0_ - .070 - .010 * (j_ % 2), .005)], .0200)
tuft("top_0", [(-.040, -.082, 1.468), (-.050, -.062, 1.487), (-.042, -.020, 1.496), (-.024, .030, 1.495), (-.010, .048, 1.452)], .0240)
tuft("top_1", [(-.010, -.090, 1.466), (-.014, -.064, 1.490), (.000, -.016, 1.500), (.018, .034, 1.497), (.026, .048, 1.450)], .0260)
tuft("top_2", [(.022, -.088, 1.464), (.030, -.060, 1.486), (.046, -.012, 1.494), (.058, .036, 1.489), (.060, .048, 1.446)], .0250)
tuft("top_3", [(.052, -.074, 1.452), (.068, -.040, 1.470), (.078, .008, 1.474), (.078, .052, 1.462), (.070, .056, 1.430)], .0220)
tuft("top_4", [(-.056, -.070, 1.452), (-.072, -.036, 1.468), (-.078, .010, 1.470), (-.074, .056, 1.458), (-.066, .056, 1.428)], .0220)
tuft("fringe_fall", [(.030, -.096, 1.446), (.044, -.106, 1.452), (.058, -.108, 1.444), (.068, -.104, 1.430), (.070, -.098, 1.418)], .0080)

# ---------------------------------------------------------------- the bones: cloth, hair, spear, sword
def grow():
    _rh = stand("R_Hand"); GRIP = Vector((_rh.x - .0747, _rh.y - .006, _rh.z - .0246)); STAFF = JOINT["J_Bip_R_Hand"] + (GRIP - _rh) / SIZES["J_Bip_R_Hand"]          # the middle of the fist, as for Celestia's staff
    for c in range(CLOAKS): chain_at(f"Cloth_Cloak_{c}", "J_Bip_C_UpperChest", [UCg(cloak_pt(c / (CLOAKS - 1), (r + .22) / CROWS)) for r in range(CROWS)])
    for k, s in (("L", 1), ("R", -1)):
        for c in range(MANTLES): chain_at(f"Cloth_Mantle{k}_{c}", "J_Bip_C_UpperChest", [UCg(mantle_pt(mantle_a(s, c / (MANTLES - 1), (r + .22) / MROWS), (r + .22) / MROWS)) for r in range(MROWS)])
    for c in range(APRONS): chain_at(f"Cloth_Apron_{c}", "J_Bip_C_Hips", [Hg(apron_pt(c / (APRONS - 1), (r + .12) / AROWS)) for r in range(AROWS)])
    for name, (pts, w) in TUFTS.items(): chain(f"Hair_lock_{name}", "J_Bip_C_Head", [Vector(p) for p in eased(pts, 5)])
    single("Staff", "J_Bip_R_Hand", STAFF, (0, -.1, 0))
    # the sheathed sword hangs from the belt on his left hip; it has a bone of its own, so that it turns with the hips and not with the trunk
    single("Sword", "J_Bip_C_Hips", Hg(Vector((.135, -.105, .905))), (.03, .02, -.1))
    single("Hang_chain", "J_Bip_C_UpperChest", UCg(Vector((0, -.125, 1.105))), (0, 0, -.1))
skeleton(grow)

# the hands move out with the shoulders, and the neck is a man's
for v in body.data.vertices:
    p = mw @ v.co
    if p.z > 1.20 and abs(p.x) > .10: p.x += math.copysign(WIDER * step(.10, .16, abs(p.x)), p.x)
    elif 1.33 < p.z < 1.47 and abs(p.x) < .07: t = step(1.47, 1.43, p.z); p.x *= 1 + .16 * t; p.y = .030 + (p.y - .030) * (1 + .12 * t)
    v.co = mw.inverted() @ p
from mathutils.bvhtree import BVHTree
def head_tree():
    v, f = [], []
    for o, part in ((face, "_Face_00_SKIN"), (body, "HairBack"), (body, "Body_00_SKIN")):
        for p in o.data.polygons:
            if part in o.data.materials[p.material_index].name: q = [o.matrix_world @ o.data.vertices[i].co for i in p.vertices]
            else: continue
            if min(c.z for c in q) > 1.44: f.append(list(range(len(v), len(v) + len(q)))); v += q
    return BVHTree.FromPolygons(v, f)
slim(.030, .040); large_eyes(1.04, .0006, .96, 1.0)
HEADTREE = head_tree(); parts("anselm_parts.py")
def kept(c, name):
    """Of the old body only neck and hands stay; the hands wear brown gloves, with the steel on their backs made in anselm_parts.py."""
    if "Body_00_SKIN" not in name or c.z > 1.488 and c.y > .015: return None
    if abs(c.x) > .545 + WIDER: return ("CLOTH", "dleather")
    if c.z > 1.352 and abs(c.x) < (.066 if c.z < 1.385 else .086): return "SKIN", "skin"
cut(kept); fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.78, .76, .80); SHADES["HAIR"] = (.85, .74, .62)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(HEADSIZE, NARROW, DEEP); round_chin(DOWN=.0030, UP=.0016, WIDE=.046); soft_profile(.0020, .0022)
# a man's jaw: long and straight to a square chin, narrow grey eyes under heavy low brows
JAW_LINE = ((0, .04, .085, .185, .285, .36, .435, .535, .635, .835, .92), (.0100, .0140, .0215, .0370, .0480, .0555, .0600, .0630, .0640, .0650, .0650))
def LAST(): card_face(chin=.0000, open_=.54, wide=.86, tilt=.08, iris_=1.10, brow=.0078, stern=.34, thick=1.5, flat=-.20, back_=.0, muzzle=.0060); close_needles()
save(lambda g: np.clip(np.where(g < .5, np.array([.36, .33, .32]) * (.30 + .70 * np.minimum(1, g * 1.9) / .5), np.array([.36, .33, .32]) + (np.minimum(1, g * 1.9) - .5) / .5 * np.array([.42, .44, .42])), 0, 1)); own_face()

thickness("Staff", "Sword")
