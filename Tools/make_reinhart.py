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
SHADED = dict(skin=("f8d3b4", "d99f7f", "ffe6d0"), hair=("d63b3c", "8c1b2a", "f76f5e"), under=("6b4a43", "4a302d", "8a645a"), steel=("b3bfd2", "717d9c", "eef3fa"), iron=("5f667c", "3a3e50", "8d96ac"),
              cream=("ebdac3", "b89f8a", "fbf3e4"), lining=("cdbfbd", "94858c", "e4d8d3"), red=("cc3b40", "87222f", "e8655c"), leather=("7b4b36", "47291f", "a87152"), dleather=("4a352f", "2b1e1d", "6c5046"),
              trouser=("493c36", "2c2324", "6b5a4f"), dark=("3a2f2e", "211a1c", "584844"), blade=("d3e3f6", "93a9d8", "ffffff"), glow=("4ab4ea", "2b7fcb", "b8f6ff"), grip=("29323f", "161b26", "4b586b"), silver=("9fa3b0", "62667a", "dfe3ea"))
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
for i, (r, m_, e, z, w) in enumerate(((6, 66, -152, 26, .034), (-8, 60, -136, 20, .036), (-22, 50, -122, 13, .036), (-37, 40, -110, 9, .034), (-52, 30, -100, 10, .030), (-64, 22, -94, 2, .022))):
    tuft(f"right_{i}", [(r, 17 - .4 * i, .004), (r * 1.35 - 4, 17 + (m_ - 17) * .62, .036), ((r + e) / 2 - 8, m_, .034), (e + 14, z + 14, .028), (e, z, .052 - .004 * (i % 2))], w)
for i, (r, m_, e, z, w) in enumerate(((14, 62, 150, 24, .034), (27, 52, 132, 17, .036), (40, 42, 117, 12, .034), (53, 31, 103, 13, .030), (64, 22, 95, 3, .022))):
    tuft(f"left_{i}", [(r, 17 - .4 * i, .004), (r * 1.3 + 3, 17 + (m_ - 17) * .62, .034), ((r + e) / 2 + 6, m_, .032), (e - 14, z + 14, .026), (e, z, .050 - .004 * (i % 2))], w)
for i, (a, z, w) in enumerate(((176, -8, .034), (-164, -4, .032), (158, -5, .032), (-146, 0, .030), (140, 0, .030), (-128, 3, .028), (122, 4, .028))):          # behind, down to the edge of the shaved part
    tuft(f"back_{i}", [(a * .75, 78, .008), (a * .9, 52, .024), (a, 26, .022), (a + (4 if i % 2 else -4), z, .010 + .012 * (abs(a) < 150))], w)
for i, (a0, e0, a1, e1, o, w) in enumerate(((-14, 58, 24, 74, .046, .020), (30, 60, 66, 60, .050, .020), (-60, 56, -92, 52, .046, .018), (150, 66, 166, 48, .046, .020))):          # short tips that stand up from the top
    tuft(f"tip_{i}", [(a0, e0, .010), ((a0 + a1) / 2, (e0 + e1) / 2 + 4, .032), (a1, e1, o)], w)
tuft("thin_up", [(-19, 18, .008), (-34, 31, .040), (-38, 48, .058), (-26, 62, .070), (-6, 68, .074)], .0095)          # the one long curl over his brow
tuft("thin_fall", [(20, 24, .016), (27, 17, .036), (31, 5, .036), (29, -5, .026)], .0095); tuft("thin_side", [(-26, 22, .018), (-33, 14, .042), (-34, 2, .040), (-31, -7, .030)], .0085)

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
both(); smaller_head(); round_chin(DOWN=.0030, UP=.0016, WIDE=.052); soft_profile(.0022, .0022)
# a man's jaw: longer and straighter to a broader chin, narrow calm eyes, thicker low brows
JAW_LINE = ((0, .04, .085, .185, .285, .36, .435, .535, .635, .835, .92), (.0175, .0270, .0370, .0560, .0700, .0770, .0825, .0870, .0900, .095, .097))
def LAST(): card_face(chin=-.0010, open_=.62, wide=.90, tilt=.05, iris_=.86, brow=.0070, stern=.08, thick=2.1, flat=.15, back_=.0, muzzle=.0060); close_needles()
save(lambda g: np.clip(np.where(g < .5, np.array([.58, .36, .12]) * (.30 + .70 * np.minimum(1, g * 1.9) / .5), np.array([.58, .36, .12]) + (np.minimum(1, g * 1.9) - .5) / .5 * np.array([.40, .46, .34])), 0, 1)); own_face()

thickness("Shield", "Greatsword")
