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

# ---------------------------------------------------------------- the coat, drawn in the fight body: eighteen chains round the hips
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
def turn_of(q):
    """The angle and the height (0 to 1) on the coat of a place of the fight."""
    a = 0
    for _ in range(3): v = max(-.2, min(1.05, (CTOP - q.z) / (CTOP - hem(a)))); w, f, b = oval(v); a = math.atan2(q.x / w, -(q.y - (f + b) / 2) / ((b - f) / 2))
    return a, v

# ---------------------------------------------------------------- places of the sword and the shield, from the hands (set in grow()), of the bags and the knife, in the fight body
HELD = {}; SATCHEL, SMALLPOUCH, KNIFEAT = (-.150, -.142, .742), (.196, .012, .782), (.176, -.066, .800)
TUFTS = {}                                             # name: (points of the lock, half width)
def tuft(name, pts, wide): TUFTS[name] = ([skull(deg(a), deg(e), o) for a, e, o in pts], wide)
# from the hair line over the forehead up and back; the tips stand out behind and at the sides
for i, (r, m_, e, z, w) in enumerate(((4, 68, -158, 24, .036), (-10, 60, -140, 17, .038), (-24, 49, -124, 9, .038), (-39, 38, -111, 3, .035), (-53, 28, -101, 0, .030), (-64, 21, -95, -3, .022))):
    tuft(f"right_{i}", [(r, 17 - .4 * i, .003), (r * 1.35 - 4, 17 + (m_ - 17) * .62, .040), ((r + e) / 2 - 8, m_, .048 - .003 * i), (e + 24, z + 15, .036), (e + 10, z + 5, .036), (e, z + (3 if i % 2 else 1), .046)], w)
for i, (r, m_, e, z, w) in enumerate(((12, 64, 154, 23, .036), (25, 53, 136, 15, .038), (38, 42, 120, 8, .036), (52, 31, 107, 2, .032), (64, 21, 96, -2, .022))):
    tuft(f"left_{i}", [(r, 17 - .4 * i, .003), (r * 1.3 + 3, 17 + (m_ - 17) * .62, .038), ((r + e) / 2 + 6, m_, .046 - .003 * i), (e - 24, z + 15, .035), (e - 10, z + 5, .036), (e, z + (1 if i % 2 else 3), .045)], w)
for i, (a, z, o, w) in enumerate(((179, -21, .008, .036), (-163, -16, .012, .034), (161, -17, .012, .034), (-147, -10, .030, .032), (144, -11, .028, .032), (-131, -4, .040, .030), (128, -5, .038, .030), (-117, -3, .026, .026), (113, -3, .026, .026))):          # behind, down to the edge of the shaved part, in points
    tuft(f"back_{i}", [(a * .75, 78, .010), (a * .9, 54, .030), (a, 28, .031), (a - (3 if i % 2 else -3), z + 16, .024), (a + (3 if i % 2 else -3), z, o)], w)
for i, (a0, e0, a1, e1, o, w) in enumerate(((-30, 34, 18, 74, .066, .017), (8, 32, 62, 60, .066, .019), (38, 30, 86, 42, .062, .018), (-44, 32, -86, 44, .062, .018), (60, 60, 150, 50, .066, .019), (-70, 60, -146, 46, .066, .019), (90, 40, 124, 28, .058, .018), (-90, 40, -128, 28, .058, .018))):          # locks that leave the others and stand up from the top
    tuft(f"tip_{i}", [(a0, e0, .024), (a0 + (a1 - a0) * .3, e0 + (e1 - e0) * .4, .044), (a0 + (a1 - a0) * .7, e0 + (e1 - e0) * .8 + 3, .050), (a1, e1, o)], w)
tuft("thin_up", [(-19, 18, .008), (-34, 30, .036), (-40, 46, .050), (-30, 60, .058), (-10, 67, .060)], .0085)          # the one long curl over his brow
tuft("thin_fall", [(17, 27, .020), (23, 21, .046), (27, 9, .050), (26, -3, .036)], .0090)

def grow():
    wrist = {k: m @ bones[f"J_Bip_{k}_Hand"].head for k in "LR"}
    HELD["grip"] = wrist["R"] + Vector((-.052, -.008, -.014)); HELD["shield"] = wrist["L"] + Vector((-.020, -.006, .070)); HELD["fist"] = wrist["L"] + Vector((.052, -.008, -.014))
    for c in range(CHAINS): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [coat_grown(coat(math.tau * c / CHAINS, (r + .15) / ROWS)) for r in range(ROWS)])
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
    """Of the old body only neck, hands and the scalp stay; gloves leave the fingers free."""
    if "HairBack" in name: return ("HAIR", "under") if c.z > 1.50 and c.y > .02 else None
    if "Body_00_SKIN" not in name: return None
    if abs(c.x) > .545 + WIDER: return ("CLOTH", "dleather") if TREE.find(c)[2] < 1e-5 else ("SKIN", "skin")
    if c.z > 1.352 and abs(c.x) < (.066 if c.z < 1.385 else .086): return "SKIN", "skin"
cut(kept); fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.76, .73, .79); SHADES["HAIR"] = (.82, .68, .70)
def seen(one, low): return skinned(one, frame_of(REST, low))
HEADSIZE = .815                                         # the sheet: 5.8 heads high, the head narrower than on our source
both(); smaller_head(HEADSIZE, .87, .88); round_chin(DOWN=.0030, UP=.0016, WIDE=.052); soft_profile(.0022, .0022)
# a man's jaw: longer and straighter to a broader chin, narrow calm eyes, thicker low brows
JAW_LINE = ((0, .04, .085, .185, .285, .36, .435, .535, .635, .835, .92), (.0130, .0225, .0320, .0500, .0640, .0715, .0780, .0845, .0885, .0915, .0925))
def LAST(): card_face(chin=.0000, open_=.70, wide=1.00, tilt=.17, iris_=.98, brow=.0095, stern=.30, thick=2.2, flat=.10, back_=.0, muzzle=.0060); close_needles()
save(lambda g: np.clip(np.where(g < .5, np.array([.62, .20, .12]) * (.30 + .70 * np.minimum(1, g * 1.9) / .5), np.array([.62, .20, .12]) + (np.minimum(1, g * 1.9) - .5) / .5 * np.array([.40, .46, .34])), 0, 1)); own_face()

thickness("Shield", "Greatsword")
