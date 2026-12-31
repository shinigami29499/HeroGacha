"""Builds Reinhart, the knight with the long sword and the round shield, on the skeleton, face and hands of our own VRoid hero, made into a man's.
blender -b --factory-startup -P Tools/make_reinhart.py -- hero.vrm <out folder> <folder for pictures or ->
His look is the owner's second drawing of 31 December 2026 (card-2.webp, sheet-2.webp; Teams/confirmed/reinhart.md): short red hair, steel plate, cream tabard with gold hem over red, dark trousers, steel greaves.
Common parts: hero_base.py, hero_face.py, hero_dress.py; armour, clothes, hair, sword and shield: reinhart_parts.py; pictures: hero_view.py, show_form.py.
Bones: Cloth_Skirt_0..15_0..4 the coat and tabard, Hair_lock_*_0..2 the tufts, Pouch_*, Strap_*_0..3 the hanging belt ends, Greatsword in the right fist, Shield in the left.
Metres, Z up, he looks to -Y, his left is +X."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Reinhart"; FORM = 2
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours: plain, shade, light
SHADED = dict(skin=("fae6d8", "dca999", "fff2ea"), hair=("c4281f", "7c0f16", "f0603a"), steel=("979aa4", "54545f", "e2e3e8"), iron=("66666e", "393841", "a8a8b0"),
              gold=("c9a35a", "876630", "f0d895"), cream=("dccaa6", "a58b69", "f4e9cf"), red=("9d2a27", "5c1218", "c94c3a"), leather=("73442a", "45261a", "a56f48"),
              dleather=("4b2b1d", "2b170f", "7a4c32"), trouser=("4b362b", "2b1e19", "6d5243"), grey=("51535f", "30313b", "737584"), wood=("8b5a35", "58351d", "b4834f"), blade=("a9b0bc", "7a8296", "f6f8fc"))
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

# ---------------------------------------------------------------- coat and tabard: sixteen chains round the hips
CHAINS, ROWS, TOP = 18, 5, .975
def hem(a):
    """Lowest height of the coat at an angle (0 the front): the tabard in front, the long tails behind, short at the sides."""
    d = abs(math.degrees((a + math.pi) % math.tau - math.pi))
    return float(np.interp(d, [0, 20, 40, 75, 95, 115, 140, 165, 180], [.40, .41, .62, .66, .70, .52, .41, .40, .43]))
def coat(a, v, off=0, low=None):
    """v: 0 at the belt, 1 at the hem."""
    low = hem(a) if low is None else low; z = TOP + (low - TOP) * v; s, c = math.sin(a), math.cos(a); top = around(TOP, a, .014); k = min(1, (TOP - z) / .42) ** .8
    p = top.lerp(Vector((s * .232, .006 - c * .165 + (.014 if c < 0 else 0), z)), k); p.z = z; return p + Vector((s, -c, 0)) * off

# ---------------------------------------------------------------- places of the sword and the shield, from the hands (set in grow())
HELD = {}
HANGING = {"Strap_R": [(-.070, -.108, .955), (-.082, -.120, .875), (-.088, -.124, .800), (-.090, -.126, .730)], "Strap_L": [(.098, -.098, .950), (.108, -.110, .885), (.114, -.114, .820), (.118, -.116, .760)],
           "Strap_B": [(.040, .106, .950), (.050, .128, .880), (.056, .140, .810), (.060, .146, .745)]}
POUCH = {"Pouch_R": (deg(-62), .925), "Pouch_L": (deg(70), .915), "Pouch_B": (deg(128), .925)}
TUFTS = {}                                             # name: (points of the tuft, half width)
def tuft(name, pts, wide): TUFTS[name] = ([skull(deg(a), deg(e), o) for a, e, o in pts], wide)
# the parting stands over his left eye; from it one broad wing sweeps to his right and one to his left, both rising off the forehead
for i, (a, e, o, w) in enumerate(((-12, 21, .030, .030), (-34, 13, .030, .032), (-55, 4, .026, .030), (-72, -8, .018, .024))):
    tuft(f"front_R{i}", [(20 - 6 * i, 70, .002), (-2 - 14 * i, 53 - 6 * i, .058 - .006 * i), (a, e, o)], w)
for i, (a, e, o, w) in enumerate(((32, 24, .028, .026), (50, 14, .028, .028), (66, 4, .022, .026))):
    tuft(f"front_L{i}", [(14 + 8 * i, 72, .000), (28 + 12 * i, 53 - 7 * i, .050), (a, e, o)], w)
for i, a in enumerate((-160, -122, -88, -54, 58, 92, 126, 160)):          # the crown: swept from the front of the top to the back, the tips standing up
    tuft(f"crown_{i}", [(a * .25, 80, .000), (a * .75, 68, .030), (a + (24 if a > 0 else -24) * (abs(a) < 150), 46, .048 + .008 * (i % 3))], .036)
for i, a in enumerate((95, 122, 148, 175, -158, -132, -105)):            # the back of the head, down to the nape
    tuft(f"back_{i}", [(a * .9, 55, .006), (a, 24, .030), (a + (10 if i % 2 else -8), -6 - 8 * (abs(a) > 140), .020 + .006 * (i % 2))], .034)
for i, a in enumerate((110, 145, 180, -145, -110)):                      # the lower layer, close to the neck
    tuft(f"nape_{i}", [(a, 16, .008), (a + 5, -10, .016), (a + 9, -30, .006)], .026)
for s, k in ((1, "L"), (-1, "R")): tuft(f"side_{k}", [(s * 70, 38, .006), (s * 76, 14, .014), (s * 74, -12, .006)], .019)

def grow():
    wrist = {k: m @ bones[f"J_Bip_{k}_Hand"].head for k in "LR"}
    HELD["grip"] = wrist["R"] + Vector((-.052, -.008, -.014)); HELD["shield"] = wrist["L"] + Vector((-.020, -.006, .070)); HELD["fist"] = wrist["L"] + Vector((.052, -.008, -.014))
    for c in range(CHAINS): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [coat(math.tau * c / CHAINS, (r + .15) / ROWS) for r in range(ROWS)])
    for name, (pts, w) in TUFTS.items(): chain(f"Hair_lock_{name}", "J_Bip_C_Head", [Vector(p) for p in eased(pts, 5)])
    for name, pts in HANGING.items(): chain_at(name, "J_Bip_C_Hips", [Vector(p) for p in pts])
    for name, (a, z) in POUCH.items(): single(name, "J_Bip_C_Hips", around(z, a, .030), (0, 0, -.06))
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

slim(.022, .030); large_eyes(1.04, .0006, .96, 1.0)
parts("reinhart_parts.py")
GLOVE = {"J_Bip_%s_%s" % (k, n) for k in "LR" for n in ("Hand", "LowerArm", "Index1", "Middle1", "Ring1", "Little1", "Thumb1", "Thumb2")}
def gloved():
    names = [g.name for g in body.vertex_groups]; main = [names[max(v.groups, key=lambda g: g.weight).group] if v.groups else "" for v in body.data.vertices]
    return [mw @ (sum((body.data.vertices[i].co for i in p.vertices), Vector()) / len(p.vertices)) for p in body.data.polygons if all(main[i] in GLOVE for i in p.vertices)]
from mathutils.kdtree import KDTree
near = [c for c in gloved() if abs(c.x) > .5]; TREE = KDTree(len(near)); [TREE.insert(c, i) for i, c in enumerate(near)]; TREE.balance()
def kept(c, name):
    """Of the old body only neck, hands and the scalp stay; gloves leave the fingers free."""
    if "HairBack" in name: return ("HAIR", "hair") if c.z > 1.50 and c.y > .02 else None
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
