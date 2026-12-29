"""Builds the hero the owner designed (Design/ref/sheet.png) on the skeleton, face, hands and legs of our own VRoid hero.
blender -b --factory-startup -P Tools/make_red.py -- hero.vrm Assets/Design [review folder]
First Tools/vrm2fbx.py does the import and the lists, then this reshapes the body and adds hair, clothes and armour.
Metres, Z up, she looks to -Y, her left is +X. Sizes are measured in the sheet: one pixel of the front view (1290 high) is .001439 m."""
import os
here = os.path.dirname(os.path.abspath(__file__))
FORM = 2
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
ASSETS = "Design"; exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# loose strands of the head: name, points, width, colour. Each hangs on bones of its own, so it swings (Assets/Game/Sway.cs).
LOOSE = []
# The fringe (owner, 27 December 2026): short, above the brows, thin strands in two layers from a parting a little to her left. Seven chains of bones carry it.
PARTING = 6
FRINGE = (-14, 16, -34, 36, -58, 58)                                                   # where the chains end, in degrees
for i, az in enumerate(FRINGE):
    LOOSE.append((f"Hair_lock_front{i}", 2, [skull(deg(PARTING + (az - PARTING) * t), deg(66 - (62 if abs(az) < 50 else 78) * t), .006) for t in np.linspace(0, 1, 8)], 0, "hair"))
#          way from the parting to the tip (angle, height); half width, lift, how much deeper, side in the shade
STRANDS = ((((4, 1.700), (-30, 1.688), (-58, 1.640), (-73, 1.565), (-76, 1.490)), .029, .0200, .02, 1), (((5, 1.704), (-24, 1.688), (-48, 1.642), (-61, 1.585), (-67, 1.520)), .028, .0155, 0, 1), (((5, 1.704), (-16, 1.686), (-34, 1.642), (-44, 1.596), (-50, 1.564)), .026, .0110, .06, 1),
           (((5, 1.704), (-9, 1.684), (-21, 1.638), (-29, 1.604), (-38, 1.572)), .029, .0145, 0, 1), (((6, 1.702), (-2, 1.678), (-10, 1.634), (-14, 1.604), (-19, 1.580)), .023, .0080, .06, 1), (((6, 1.702), (3, 1.678), (-1, 1.630), (-3, 1.592), (1, 1.546)), .027, .0125, 0, 1),
           (((7, 1.702), (12, 1.678), (17, 1.634), (21, 1.604), (26, 1.580)), .024, .0070, .06, -1), (((7, 1.704), (20, 1.684), (32, 1.638), (39, 1.600), (46, 1.568)), .029, .0135, 0, -1), (((7, 1.704), (27, 1.686), (44, 1.642), (54, 1.592), (59, 1.548)), .026, .0105, .06, -1),
           (((8, 1.704), (34, 1.688), (56, 1.642), (69, 1.580), (74, 1.514)), .028, .0155, 0, -1), (((8, 1.700), (40, 1.688), (66, 1.640), (80, 1.562), (83, 1.484)), .029, .0200, .02, -1))          # long and short in turn: one tuft between the eyes, thin tips over the brows
for s, k in ((1, "L"), (-1, "R")):
    # long strands in front of the ears, down to the collar; flicks to the outside at eye height
    LOOSE += [(f"Hair_lock_long{k}", 4, [skull(s * deg(62), deg(50), -.010), skull(s * deg(76), deg(22), .014), Vector((s * .127, -.026, 1.555)), Vector((s * .118, -.036, 1.490)), Vector((s * .098, -.052, 1.425)), Vector((s * .100, -.078, 1.370)), Vector((s * .084, -.092, 1.325))], .023, "hair"),
              (f"Hair_lock_under{k}", 3, [skull(s * deg(70), deg(40), -.010), skull(s * deg(78), deg(12), .012), Vector((s * .129, .006, 1.545)), Vector((s * .121, -.002, 1.485)), Vector((s * .112, -.010, 1.440))], .014, "deep"),
              (f"Hair_lock_flick{k}", 2, [skull(s * deg(58), deg(46), -.010), skull(s * deg(74), deg(20), .016), Vector((s * .146, -.020, 1.578)), Vector((s * .172, -.022, 1.572))], .016, "hair"),
              (f"Hair_lock_back{k}", 2, [skull(s * deg(88), deg(36), -.010), skull(s * deg(98), deg(8), .012), Vector((s * .143, .030, 1.545)), Vector((s * .158, .034, 1.520))], .013, "hair")]
CHAINS = {name: [tuple(q) for q in eased(p)[np.linspace(0, 13, pieces + 1).round().astype(int)]] for name, pieces, p, _, _ in LOOSE}

BRAID = [(0, .150, 1.640), (0, .185, 1.560), (0, .212, 1.470), (0, .230, 1.380), (0, .243, 1.290), (0, .253, 1.200), (0, .262, 1.115), (0, .270, 1.020), (0, .278, .925)]
def grow():
    chain("Hair_tail", "J_Bip_C_Head", BRAID)
    chain("Hair_bun", "J_Bip_C_Head", [(0, .112, 1.640), (0, .158, 1.712)])
    for name, points in CHAINS.items(): chain(name, "J_Bip_C_Head", points)
    for s, k in ((1, "L"), (-1, "R")):
        chain(f"Panel_tail_{k}", f"J_Bip_{k}_UpperLeg", [(s * .165, .02, .93), (s * .195, .02, .85), (s * .222, .02, .78), (s * .240, .02, .72)])
        chain(f"Tassel_tail_{k}", "J_Bip_C_Hips", [(s * .078, -.128, .955), (s * .078, -.134, .905), (s * .078, -.136, .845)])
skeleton(grow)

COLOURS = dict(skin="f8e3d5", vest="3b363d", red="7e2732", gold="a88c62", brown="5b4a3f", tan="716052", dark="3a2e2b", shorts="4a4853",
               stocking="54483f", wrap="41352f", boot="403a3b", sole="66544a", hair="b52f2f", deep="78222a", metal="8f8272", mid="972a2c")
NAMES = list(COLOURS)
plain_tones = tones; LIT = dict(hair=("6c1722", "ee7059"), mid=("58121d", "cf5144"), deep=("4a0f1a", "a83a3a"), vest=("18161c", "57525f"), shorts=("26252f", "68666f"), brown=("2e2320", "8d705b"), tan=("3d2f2a", "a78a76"), boot=("1f1b1d", "6a5f60"), red=("430f1c", "b8434a"), gold=("5e4629", "e2c793"))
def tones(name, base):
    """Her hair, cloth and leather take a deeper shade and a warmer light than the common ones, as on her card."""
    return tuple(np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]) for c in LIT[name]) if name in LIT else plain_tones(name, base)

# strong thighs and calves
for i, z in enumerate(heights):
    more = .0065 * math.exp(-((z - .62) / .085) ** 2) + .0060 * math.exp(-((z - .325) / .055) ** 2); table[i, 2] += more; table[i, 3] += more * 1.15
# At the size of a fight her eyes were only two dark points (29 December 2026): larger, as in her face cards.
slim(.020, .075); large_eyes(1.20, .0015, 1.18, 1.14); lift_corners(); lift_brows(.0033)          # outer corners up: owner's four pictures, 29 December 2026
parts("red_parts.py")

def kept(c, name):
    """Of the old body only neck, forearms with hands, legs down into the boots and the scalp stay."""
    if "HairBack" in name: return ("HAIR", "hair") if c.z > 1.478 else None      # lower it showed from the side as a red slab under the ear
    if "Body_00_SKIN" in name and (c.z < .815 and c.z > .30 or c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .40): return ("SKIN", "skin") if c.z > .712 else ("CLOTH", "stocking")
cut(kept); fight_build(); both(); smaller_head(); round_chin(); soft_profile(.0044, .0022)

# eyes: first the red-brown of the sheet, then our own amber ones (Tools/paint_eyes.py Assets/Design red)
save(lambda g: np.clip(np.where(g < .55, np.array([.62, .16, .13]) * g / .55 + .03, np.array([.62, .16, .13]) + (g - .55) / .45 * np.array([.36, .45, .36])), 0, 1))
own_face()
show()
