"""Builds the hero the owner designed (Design/ref/sheet.png) on the skeleton, face, hands and legs of our own VRoid hero.
blender -b --factory-startup -P Tools/make_red.py -- hero.vrm Assets/Design [review folder]
First Tools/vrm2fbx.py does the import and the lists, then this reshapes the body and adds hair, clothes and armour.
Metres, Z up, she looks to -Y, her left is +X. Sizes are measured in the sheet: one pixel of the front view (1290 high) is .001439 m."""
import os
here = os.path.dirname(os.path.abspath(__file__))
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))

# loose strands of the head: name, points, width, colour. Each hangs on bones of its own, so it swings (Assets/Game/Sway.cs).
LOOSE = []
# The fringe of the drawing: one long pointed lock down between the eyes, a shorter one on each side of it, then an open notch over each eye, then wide locks that sweep out past the eyes.
# start and end angle, height of the tip, width
FRINGE = ((3, 8, 1.536, .040), (-5, -9, 1.560, .034), (12, 21, 1.566, .030), (-21, -50, 1.549, .043), (23, 51, 1.549, .043), (-37, -66, 1.548, .036), (38, 66, 1.548, .036))
def fringe(i, t, off, top=66):
    az0, az1, tip, _ = FRINGE[i]; e = math.asin((tip - MID.z) / (SIZE.z + .012))
    return skull(deg(az0) + deg(az1 - az0) * t ** (.8 if i < 3 else 1.25), deg(top) + (e - deg(top)) * t, off)
for i, f in enumerate(FRINGE):
    LOOSE.append((f"Hair_lock_front{i}", 2, [fringe(i, t, .008 + (.016 if i == 0 else .012) * math.sin(t * math.pi) ** .8) for t in np.linspace(0, 1, 8)], f[3], "hair"))
for s, k in ((1, "L"), (-1, "R")):
    # long strands in front of the ears, down to the collar; flicks to the outside at eye height
    LOOSE += [(f"Hair_lock_long{k}", 4, [skull(s * deg(52), deg(48), .008), skull(s * deg(64), deg(22), .014), Vector((s * .122, -.040, 1.560)), Vector((s * .112, -.050, 1.490)), Vector((s * .098, -.056, 1.415))], .024, "hair"),
              (f"Hair_lock_under{k}", 3, [skull(s * deg(70), deg(38), .008), skull(s * deg(78), deg(12), .012), Vector((s * .127, -.012, 1.545)), Vector((s * .119, -.022, 1.485)), Vector((s * .110, -.030, 1.440))], .017, "deep"),
              (f"Hair_lock_flick{k}", 2, [skull(s * deg(58), deg(44), .010), skull(s * deg(74), deg(20), .016), Vector((s * .146, -.020, 1.578)), Vector((s * .172, -.022, 1.572))], .021, "hair"),
              (f"Hair_lock_back{k}", 2, [skull(s * deg(88), deg(34), .008), skull(s * deg(98), deg(8), .012), Vector((s * .143, .030, 1.545)), Vector((s * .158, .034, 1.520))], .016, "hair")]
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

# strong thighs and calves
for i, z in enumerate(heights):
    more = .0065 * math.exp(-((z - .62) / .085) ** 2) + .0060 * math.exp(-((z - .325) / .055) ** 2); table[i, 2] += more; table[i, 3] += more * 1.15
parts("red_parts.py")

def kept(c, name):
    """Of the old body only neck, forearms with hands, legs down into the boots and the scalp stay."""
    if "HairBack" in name: return "HAIR", "hair"
    if "Body_00_SKIN" in name and (c.z < .815 and c.z > .30 or c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .40): return ("SKIN", "skin") if c.z > .712 else ("CLOTH", "stocking")
cut(kept); fight_build(); both(); smaller_head()

# eyes: red-brown like in the sheet
save(lambda g: np.clip(np.where(g < .55, np.array([.62, .16, .13]) * g / .55 + .03, np.array([.62, .16, .13]) + (g - .55) / .45 * np.array([.36, .45, .36])), 0, 1))
show()
