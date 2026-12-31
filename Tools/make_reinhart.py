"""Builds Reinhart, the knight with the greatsword and the round shield, on the skeleton, face and hands of our own VRoid hero, made into a man's.
blender -b --factory-startup -P Tools/make_reinhart.py -- hero.vrm <out folder> <folder for pictures or ->
His look is the owner's drawing of 1 January 2027 (work/reinhart-owner-2027-01-01: card.webp, sheet.webp): red hair over shaved sides, light steel over a cream coat with a red hem, dark trousers, steel on the right leg, an ice-blue greatsword, a round steel shield.
Common parts: hero_base.py, hero_face.py, hero_dress.py; armour, clothes, hair, sword and shield: reinhart_parts.py; pictures: hero_view.py, show_form.py.
Bones: Cloth_Skirt_0..17_0..4 the coat, Hair_lock_* the locks, Pouch_R the satchel, Pouch_L the small bag, Pouch_B the knife, Greatsword in the right fist, Shield in the left.
Metres, Z up, he looks to -Y, his left is +X."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Reinhart"; FORM = 2
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours: plain, shade, light
SHADED = dict(skin=("f8d3b4", "d99f7f", "ffe6d0"), hair=("d63b3c", "8c1b2a", "f76f5e"), under=("6b4a43", "4a302d", "8a645a"), steel=("b8c0cd", "777f95", "f2f6fa"), iron=("5f667c", "3a3e50", "8d96ac"),
              cream=("ecdcc9", "b9a493", "fcf4e9"), lining=("cdbfbd", "94858c", "e4d8d3"), red=("cc3b40", "87222f", "e8655c"), leather=("7a4f3b", "482b20", "a87558"), dleather=("4a352f", "2b1e1d", "6c5046"),
              trouser=("463834", "2a2022", "685650"), dark=("3a2f2e", "211a1c", "584844"), blade=("d3e3f6", "93a9d8", "ffffff"), glow=("4ab4ea", "2b7fcb", "b8f6ff"), grip=("29323f", "161b26", "4b586b"), silver=("9fa3b0", "62667a", "dfe3ea"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])

# ---------------------------------------------------------------- a man's trunk: height, front, back, half width
TRUNK = [(.80, -.082, .090, .132), (.86, -.090, .096, .132), (.92, -.091, .090, .128), (.98, -.088, .076, .121), (1.045, -.087, .066, .117), (1.10, -.092, .068, .124),
         (1.17, -.101, .077, .140), (1.23, -.103, .088, .154), (1.29, -.096, .095, .156), (1.335, -.072, .092, .142), (1.365, -.044, .085, .108), (1.40, -.028, .076, .068)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to his left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .86
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0): w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; return around(z, math.copysign(math.asin(min(1, abs(x) / w) ** (1 / .86)), x), off)

# ---------------------------------------------------------------- shoulders wider than on the source
WIDER = .022
_narrow = on_arm
def on_arm(p): q = _narrow(p); return q + Vector((math.copysign(WIDER, p.x), 0, 0))

# ---------------------------------------------------------------- the coat, drawn in the fight body: eighteen chains round the hips from one front edge to the other
CHAINS, ROWS, CTOP = 18, 5, .905
def small_coat(p): return Vector((p.x * .97, .012 + (p.y - .012) * .96, CTOP + (p.z - 1.008) * .9))
def coat_grown(q): return Vector((q.x / .97, .012 + (q.y - .012) / .96, 1.008 + (q.z - CTOP) / .9))
coat_small = small_coat
def hem(a):
    """Lowest height of the coat at an angle (0 the front, positive to his left)."""
    return float(np.interp(math.degrees((a + math.pi) % math.tau - math.pi), [-180, -130, -100, -72, -49, -40, 0, 17, 45, 75, 110, 150, 180], [.448, .468, .455, .400, .335, .36, .43, .428, .458, .490, .485, .462, .448]))
def oval(v): return .121 + .143 * v, -.110 - .050 * v, .092 + .108 * v
def coat(a, v, off=0):
    """v: 0 at the belt, 1 at the hem."""
    w, f, b = oval(v); s, c = math.sin(a), math.cos(a); return Vector((s * (w + off), (f + b) / 2 - c * ((b - f) / 2 + off), CTOP + (hem(a) - CTOP) * v))
def edge(side, v):
    """The angle of a front edge of the coat, open over his right leg: side 1 the one on his left, -1 the one on his right."""
    return deg(-7 + 24 * max(0, v)) if side > 0 else deg(-9 - 40 * max(0, v) ** 1.15)
def strand(c, v): return edge(1, v) + (math.tau + edge(-1, v) - edge(1, v)) * c / (CHAINS - 1)          # the chains go from the one front edge behind him to the other, so Cloth.cs knows the coat as open
def turn_of(q):
    """The angle and the height (0 to 1) on the coat of a place of the fight."""
    a = 0
    for _ in range(3): v = max(-.2, min(1.05, (CTOP - q.z) / (CTOP - hem(a)))); w, f, b = oval(v); a = math.atan2(q.x / w, -(q.y - (f + b) / 2) / ((b - f) / 2))
    return a, v

# ---------------------------------------------------------------- places of the sword and the shield, from the hands (set in grow()), of the bags and the knife, in the fight body
HELD = {}; SATCHEL, SMALLPOUCH, KNIFEAT = (-.150, -.142, .742), (.196, .012, .782), (.176, -.066, .800)
HEADSIZE, NARROW, DEEP = .815, .87, .95                 # the sheet: 5.8 heads high, the head narrower than on our source
def head_at(q):
    """A place on the head as it is in the fight, read off the sheet, taken back to the head of the source."""
    j, o, k = Vector((0, .0120, 1.4693)), Vector((0, .0100, 1.3236)), 1.08 * HEADSIZE; d = Vector(q) - o; return j + Vector((d.x / NARROW, d.y / DEEP, d.z)) / k
HAIRZ = (1.380, 1.44, 1.46, 1.48, 1.50, 1.515, 1.527, 1.535, 1.541)          # the red hair as one mass: half width, front and back at a height
def mass(a, z, off=0):
    """A place on the red hair: degrees from the front (positive to his left), height in the fight."""
    w, f, b = (float(np.interp(z, HAIRZ, c)) for c in ((.080, .090, .0925, .0915, .085, .073, .058, .042, .016), (-.090, -.094, -.0965, -.0985, -.0930, -.0800, -.0620, -.0440, -.0120), (.088, .099, .1020, .1010, .0930, .0810, .0660, .0500, .0260)))
    s_, c_ = math.sin(math.radians(a)), math.cos(math.radians(a)); return Vector((s_ * (w + off), (f + b) / 2 - c_ * ((b - f) / 2 + off), z))
TUFTS = {}                                             # name: (points of the lock in the source's head, half width)
def tuft(name, pts, wide): TUFTS[name] = ([head_at(mass(*p) if len(p) < 3 or p[0] > 1 or p[0] < -1 else p) for p in pts], wide)
def on(a, z, off=.004): return tuple(mass(a, z, off))
# from the hair line over the forehead up and back; the points stand out at the sides and behind, where the sheet has them
tuft("left_0", [on(9, 1.463, -.003), on(15, 1.499), on(40, 1.518, .005), on(72, 1.512, .006), on(100, 1.500, .008), (.112, .072, 1.509)], .0250)
tuft("left_1", [on(21, 1.462, -.003), on(32, 1.490), on(58, 1.497, .006), on(82, 1.479, .008), on(100, 1.459, .012), (.123, .052, 1.451)], .0260)
tuft("left_2", [on(36, 1.459, -.003), on(48, 1.478), on(70, 1.476, .005), on(92, 1.456, .007), (.103, .050, 1.432), (.105, .062, 1.411)], .0230)
tuft("left_3", [on(52, 1.456, -.003), on(68, 1.464, .003), on(96, 1.456, .005), on(116, 1.436, .006), (.088, .088, 1.418), (.086, .098, 1.402)], .0210)
tuft("right_0", [on(-13, 1.463, -.003), on(-22, 1.495), on(-46, 1.508, .006), on(-72, 1.492, .008), on(-92, 1.474, .012), (-.122, .032, 1.473)], .0260)
tuft("right_1", [on(-26, 1.461, -.003), on(-40, 1.484), on(-64, 1.483, .006), on(-88, 1.461, .008), (-.101, .042, 1.435), (-.102, .054, 1.412)], .0250)
tuft("right_2", [on(-42, 1.458, -.003), on(-56, 1.471), on(-82, 1.466, .005), on(-106, 1.446, .006), (-.092, .076, 1.424), (-.088, .092, 1.403)], .0220)
tuft("right_3", [on(-55, 1.455, -.003), on(-74, 1.455, .002), on(-100, 1.446, .003), on(-124, 1.430, .005), (-.066, .104, 1.412), (-.058, .108, 1.399)], .0190)
tuft("top_0", [(-.030, -.092, 1.470), (-.047, -.090, 1.500), (-.045, -.068, 1.527), (-.026, -.034, 1.546), (-.009, -.012, 1.553), (.003, .002, 1.569)], .0190)
tuft("top_1", [(-.012, -.094, 1.470), (-.018, -.090, 1.505), (-.012, -.056, 1.535), (.006, .004, 1.546), (.022, .062, 1.537), (.032, .100, 1.508), (.040, .128, 1.505)], .0270)
tuft("top_2", [(.004, -.094, 1.468), (.010, -.088, 1.508), (.022, -.054, 1.534), (.040, -.004, 1.542), (.054, .040, 1.540), (.068, .074, 1.555)], .0250)
tuft("top_3", [(.018, -.092, 1.470), (.032, -.082, 1.507), (.056, -.044, 1.522), (.076, .006, 1.520), (.080, .056, 1.507), (.072, .100, 1.478), (.074, .124, 1.462)], .0240)
tuft("top_4", [(-.032, -.088, 1.485), (-.052, -.060, 1.522), (-.052, -.012, 1.538), (-.044, .046, 1.532), (-.034, .092, 1.503), (-.034, .116, 1.468), (-.036, .140, 1.450)], .0250)
tuft("top_5", [(-.048, -.074, 1.490), (-.070, -.038, 1.512), (-.076, .012, 1.514), (-.074, .062, 1.500), (-.070, .098, 1.486), (-.072, .126, 1.500)], .0220)
for i, (x, y, z, w) in enumerate(((0, .092, 1.383, .026), (.032, .094, 1.394, .022), (-.032, .094, 1.394, .022), (.060, .090, 1.398, .020), (-.060, .090, 1.398, .020), (.018, .118, 1.412, .021), (-.020, .116, 1.408, .021), (.047, .114, 1.414, .019), (-.047, .113, 1.411, .019))):          # behind, down over the shaved part, a point in the middle
    a = math.degrees(math.atan2(x, .10)); a = 180 - a if x else 180; q = .006 if i > 4 else .001; tuft(f"back_{i}", [(x * .35, .058, 1.530), on(a, 1.506, q), on(a, 1.474, q + .002), on(a, 1.440, q + .001), (x, y + (.006 if i > 4 else .004), z + .022), (x, y, z)], w)
tuft("thin_up", [(-.045, -.090, 1.468), (-.061, -.100, 1.488), (-.066, -.102, 1.512), (-.062, -.092, 1.534), (-.050, -.076, 1.551), (-.031, -.061, 1.563)], .0066)          # the one long curl over his brow
tuft("thin_fall", [(.006, -.094, 1.474), (.018, -.105, 1.485), (.031, -.114, 1.475), (.040, -.118, 1.455), (.043, -.116, 1.436), (.041, -.110, 1.421)], .0070)

def grow():
    wrist = {k: m @ bones[f"J_Bip_{k}_Hand"].head for k in "LR"}
    HELD["grip"] = wrist["R"] + Vector((-.052, -.008, -.014)); HELD["shield"] = wrist["L"] + Vector((-.020, -.006, .070)); HELD["fist"] = wrist["L"] + Vector((.052, -.008, -.014))
    for c in range(CHAINS): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [coat_grown(coat(strand(c, (r + .15) / ROWS), (r + .15) / ROWS)) for r in range(ROWS)])
    for name, (pts, w) in TUFTS.items(): chain(f"Hair_lock_{name}", "J_Bip_C_Head", [Vector(p) for p in eased(pts, 5)])
    for name, at, up in (("Pouch_R", SATCHEL, .12), ("Pouch_L", SMALLPOUCH, .075), ("Pouch_B", KNIFEAT, .0)): single(name, "J_Bip_C_Hips", coat_grown(Vector(at) + Vector((0, 0, up))), (0, 0, -.06))
    single("Greatsword", "J_Bip_R_Hand", HELD["grip"], (0, -.1, 0)); single("Shield", "J_Bip_L_Hand", HELD["shield"], (0, 0, .1))
skeleton(grow)

# trained legs
for i, z in enumerate(heights): more = .006 * math.exp(-((z - .62) / .09) ** 2) + .005 * math.exp(-((z - .325) / .06) ** 2); table[i, 2] += more; table[i, 3] += more * 1.1
# the hands move out with the shoulders, and the neck is a man's
for v in body.data.vertices:
    p = mw @ v.co; main = max(v.groups, key=lambda g: g.weight).group if v.groups else None
    if p.z > 1.20 and abs(p.x) > .10: p.x += math.copysign(WIDER * step(.10, .16, abs(p.x)), p.x)
    elif 1.33 < p.z < 1.47 and abs(p.x) < .07: t = step(1.47, 1.43, p.z); p.x *= 1 + .16 * t; p.y = .030 + (p.y - .030) * (1 + .12 * t)
    v.co = mw.inverted() @ p
# the wrists as they are in the source, measured on the skin alone, because the source wears wide sleeves
bare = {i for p in body.data.polygons if "Body_00_SKIN" in body.data.materials[p.material_index].name for i in p.vertices}
hand_ = np.array([tuple(mw @ body.data.vertices[i].co) for i in sorted(bare)]); hand_ = hand_[(np.abs(hand_[:, 0]) > .36 + WIDER) & (np.abs(hand_[:, 0]) < .60 + WIDER) & (hand_[:, 0] > 0)]; WRISTX = np.linspace(.40, .57, 12) + WIDER
WRIST = np.array([[(q.max(0)[k] + q.min(0)[k]) / 2 for k in (1, 2)] + [(q.max(0)[k] - q.min(0)[k]) / 2 for k in (1, 2)] for x in WRISTX for q in [hand_[np.abs(hand_[:, 0] - x) < .016]]])

# the skin of the head, for the shaved hair that lies on it
from mathutils.bvhtree import BVHTree
def head_tree():
    v, f = [], []
    for o, part in ((face, "_Face_00_SKIN"), (body, "HairBack"), (body, "Body_00_SKIN")):
        for p in o.data.polygons:
            if part in o.data.materials[p.material_index].name: q = [o.matrix_world @ o.data.vertices[i].co for i in p.vertices]
            else: continue
            if min(c.z for c in q) > 1.44: f.append(list(range(len(v), len(v) + len(q)))); v += q
    return BVHTree.FromPolygons(v, f)
slim(.022, .030); large_eyes(1.04, .0006, .96, 1.0)
HEADTREE = head_tree(); parts("reinhart_parts.py")
GLOVE = {"J_Bip_%s_%s" % (k, n) for k in "LR" for n in ("Hand", "LowerArm", "Index1", "Middle1", "Ring1", "Little1", "Thumb1", "Thumb2")}
def gloved():
    names = [g.name for g in body.vertex_groups]; main = [names[max(v.groups, key=lambda g: g.weight).group] if v.groups else "" for v in body.data.vertices]
    return [mw @ (sum((body.data.vertices[i].co for i in p.vertices), Vector()) / len(p.vertices)) for p in body.data.polygons if all(main[i] in GLOVE for i in p.vertices)]
from mathutils.kdtree import KDTree
near = [c for c in gloved() if abs(c.x) > .5]; TREE = KDTree(len(near)); [TREE.insert(c, i) for i, c in enumerate(near)]; TREE.balance()
def kept(c, name):
    """Of the old body only neck and hands stay; gloves leave the fingers free."""
    if "Body_00_SKIN" not in name or c.z > 1.488 and c.y > .015: return None          # the back of the head is the shaved hair of reinhart_parts.py
    if abs(c.x) > .545 + WIDER: return ("CLOTH", "dleather") if TREE.find(c)[2] < 1e-5 else ("SKIN", "skin")
    if c.z > 1.352 and abs(c.x) < (.066 if c.z < 1.385 else .086): return "SKIN", "skin"
cut(kept); fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.76, .73, .79); SHADES["HAIR"] = (.82, .68, .70)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(HEADSIZE, NARROW, DEEP); round_chin(DOWN=.0030, UP=.0016, WIDE=.052); soft_profile(.0022, .0022)
# a man's jaw: longer and straighter to a broader chin, narrow calm eyes, thicker low brows
JAW_LINE = ((0, .04, .085, .185, .285, .36, .435, .535, .635, .835, .92), (.0125, .0170, .0250, .0420, .0548, .0632, .0692, .0738, .0765, .0785, .0790))
def LAST(): card_face(chin=.0000, open_=.63, wide=.89, tilt=.15, iris_=1.14, brow=.0045, stern=.26, thick=2.1, flat=-.20, back_=.0, muzzle=.0060); close_needles()
save(lambda g: np.clip(np.where(g < .5, np.array([.62, .20, .12]) * (.30 + .70 * np.minimum(1, g * 1.9) / .5), np.array([.62, .20, .12]) + (np.minimum(1, g * 1.9) - .5) / .5 * np.array([.40, .46, .34])), 0, 1)); own_face()

thickness("Shield", "Greatsword")
