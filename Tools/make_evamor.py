"""Builds the sisters Eva (black, the older one) and Mor (white, the younger one), and the angel, Eva's true form, on the skeleton, face and hands of our own VRoid hero, like make_lielle.py builds Lielle.
blender -b --factory-startup -P Tools/make_evamor.py -- hero.vrm <out folder> <folder for pictures or -> <eva | mor | angel> [--grown: also pictures of the grown body]
Look and rules: Design/cards/TWINS.md, "Second design" (29 December 2026), sheets D:/AnimeArt/HeroGacha/twins/sheet-second-2026-12-29/eva.png and mor.png; faces and hair stay those of the owner's first picture. Common parts: hero_base.py, hero_face.py, hero_dress.py; clothes and hair: evamor_parts.py; pictures: hero_view.py.
The angel has Eva's face, hair and skeleton, a white knight's coat with silver plates, and two wings (Wing_L_0 to _3 with the feathers on Wing_L_Fan_0 to _4, and _R); Spear, Shield and Bow are bones only, the VFX lead draws them.
Both are grown and have the same skeleton, so every move fits both; Mor has no legs, her tail of white flame hangs on the chain Spirit_0 to Spirit_7. Eva stands as tall as Lin; Mor is drawn in the game at SCALE and is slimmer.
Always: solid cloth and a skirt that shows nothing from below: Mor's is closed by a cushion of its own cloth, Eva wears solid trousers under her coat (closed_below() checks both in several poses). Their weapons are light and smoke and come from the VFX lead: only the bones Sword, Sword_L (Eva) and Bow (Mor) mark where they are held."""
REMARKS = ("slit 2 3", "slit 7 8") if sys.argv[sys.argv.index("--") + 4].lower() != "mor" else ()           # for bones.txt: the two chains of the skirt beside each slit of Eva's coat
FORM = 2                                                # the new form of 29 December 2026 (five and a half heads); see hero_base.py
import os, sys
here = os.path.dirname(os.path.abspath(__file__))
WHO = sys.argv[sys.argv.index("--") + 4].lower(); EVA = WHO != "mor"; ANGEL = WHO == "angel"; MARK = "Angel" if ANGEL else "Eva" if EVA else "Mor"; ASSETS = "Eva" if EVA else "Mor"; SCALE = 1 if EVA else .94                   # Mor as tall as .94 of her sister (design lead, 29 December 2026)
if sys.argv[sys.argv.index("--") + 3] == "-": sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours: plain, shade, light
SHADED = dict(skin=("fbe6da", "dcaea6", "fff0e6"), dress=("37363d", "1a1920", "56545f"), frill=("302f36", "16151b", "504e59"), black=("26252c", "121117", "45434f"), silver=("cdd2dc", "888ea2", "ffffff"), glove=("28272e", "131218", "4a4854"), hair=("302f38", "1a1921", "54525f"), deep=("24232b", "13121a", "393843"),
              white=("f7f7fa", "b3b8d2", "ffffff"), legs=("2d2c33", "151419", "4a4853"), shoe=("2a2930", "131217", "55535f")) if EVA else \
         dict(skin=("fbe6da", "dcaea6", "fff0e6"), dress=("f7f7fb", "b0b5d3", "ffffff"), frill=("eeeff7", "a6abcc", "fbfbff"), black=("2b2a33", "17161d", "45444f"), hair=("e0dce9", "aca5c3", "f7f5fb"), deep=("ccc7da", "9a92b4", "e2deec"), ember=("eeecf5", "c3bdd8", "fdfcff"), flame=("fbfbff", "c9c6e6", "ffffff"),
              white=("f7f7fa", "b3b8d2", "ffffff"), legs=("fbfbff", "c9c6e6", "ffffff"))
if ANGEL: SHADED |= dict(dress=("f2f1f7", "a9aecb", "ffffff"), frill=("dcdfea", "8f97b5", "ffffff"), black=("2a2932", "131219", "4a4855"), silver=("bcc4d3", "6d7794", "f8fbff"), glove=("e9e8f1", "a3a7c4", "ffffff"), legs=("e6e5ee", "9c9fbd", "fbfbff"), shoe=("aab3c6", "5c6683", "eef3fb"), feather=("f8f8fd", "b2b8d8", "ffffff"), tip=("2a2832", "121118", "4d4a58"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)
def tones(name, base): return tuple(np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]) for c in SHADED[name][1:])
mix = lambda t, *q: float(np.interp(t, np.linspace(0, 1, len(q)), q))

# ---------------------------------------------------------------- trunk: height, front, back, half width. The dress is gathered over the chest, so it falls in a soft line; Mor is slimmer
TRUNK = [(.80, -.086, .090, .142), (.86, -.096, .102, .144), (.92, -.098, .098, .141), (.98, -.094, .072, .128), (1.02, -.088, .054, .107), (1.06, -.085, .044, .093), (1.10, -.085, .043, .088),
         (1.14, -.091, .047, .092), (1.18, -.101, .055, .102), (1.22, -.113, .064, .114), (1.26, -.108, .072, .115), (1.30, -.088, .078, .110), (1.335, -.056, .076, .098), (1.365, -.028, .072, .074), (1.40, -.020, .068, .056)]
if not EVA: TRUNK = [(z, .010 + (f - .010) * (1 - .09 * m), .010 + (b - .010) * (1 - .05 * m), w * (1 - .08 * m)) for z, f, b, w in TRUNK for m in [float(np.interp(z, [1.26, 1.335], [1, 0]))]]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """A point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .90
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0, back_=False):
    w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; a = math.asin(max(-1, min(1, abs(x) / w)) ** (1 / .90)); return around(z, math.copysign(math.pi - a if back_ else a, x), off)

# ---------------------------------------------------------------- skirt: Eva's coat ends in the middle of the thigh with a ruffle, Mor's plain wide skirt at the knee
SKTOP = 1.128; SKLOW, RUFFLE = (.765, .700) if EVA else (.665, .622)       # waist, seam of the ruffle, lower edge
FOLDS, FOLD = (6, .005) if EVA else (7, .017)
HEMW, HEMF, HEMB = (.222, .184, .204) if EVA else (.262, .218, .238)       # half width of the hem, its front, its back
def skirt(a, z, off=0):
    t = max(0, min(1.12, (SKTOP - z) / (SKTOP - SKLOW))); s, c = math.sin(a), math.cos(a); top = around(SKTOP, a, .008)
    p = top.lerp(Vector((s * HEMW, .004 - c * (HEMF if c > 0 else HEMB), z)), t ** .94); p.z = z; out = Vector((s, -c, 0)).normalized()
    return p + out * (off + FOLD * min(1, t * 1.4) * math.cos(FOLDS * a) + .004 * t * math.cos(4 * a + 1) + .005 * math.sin(math.pi * min(1, t * .8)))

def cloth_line(a, z, off=0):
    """The dress itself: a straight A from the waist, a little closer over the hips than skirt(), on which the bones stand."""
    t = max(0, min(1.12, (SKTOP - z) / (SKTOP - SKLOW))); loose = t ** .94; close = float(np.interp(t, [0, .06, .12, .18, .25, .34, .48, .65, .80, 1, 1.12], [0, .045, .095, .15, .22, .31, .455, .64, .80, 1, 1.12 ** .94]))
    top = around(SKTOP, a, .008); far = skirt(a, z, off); s, c = math.sin(a), math.cos(a); way = Vector((s * HEMW, .004 - c * (HEMF if c > 0 else HEMB), z)) - top; way.z = 0; p = far - way * (loose - close); p.z = z; return p

# ---------------------------------------------------------------- Mor's tail of white flame: a soft S below her, a little behind her, its tip curls up just above the ground
SPIRITS = 8; SPIRIT = [(0, .930), (-.004, .800), (-.010, .660), (.016, .540), (.066, .420), (.108, .300), (.098, .190), (.026, .112), (-.070, .108), (-.142, .170), (-.128, .262)]          # sideways, height
def spirit(t):
    """The middle of the tail, t from the hips (0) to the tip (1). It swings half to her left and half behind her, so that the S is seen from the front and from the side."""
    x = max(0, min(1, t)) * (len(SPIRIT) - 1); i = min(len(SPIRIT) - 2, int(x)); u = x - i; q = [SPIRIT[max(0, min(len(SPIRIT) - 1, i + k))] for k in (-1, 0, 1, 2)]
    w, z = (.5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3) for a, b, c, d in zip(*q)); return Vector((w * .72, .006 + w * .72 + .030 * math.sin(math.pi * min(1, t * 1.1)), z))

# ---------------------------------------------------------------- long hair behind them: Eva's to the waist, Mor's a hand below it and wider; wide waves in the lower half
HAIRROW = [(1.600, .146), (1.470, .156), (1.370, .180), (1.270, .200), (1.200, .210), (1.125, .214)] if EVA else [(1.600, .146), (1.470, .156), (1.325, .186), (1.185, .212), (1.050, .236), (.925, .252)]
WIDE_ = (.120, .134, .158, .178, .184, .172) if EVA else (.120, .134, .164, .194, .208, .190)
def curl(t, turn_=0): return math.sin(t * 14 + turn_) * step(.30, .62, t)                 # the same wide wave in every strand; t from the crown (0) to the tip (1)
def mane(u, v, off=0):
    """The long hair as one mantle; u from her right (0) to her left (1), v from the crown to the tips."""
    s = 2 * u - 1; z = mix(v, *[q[0] for q in HAIRROW]); y = mix(v, *[q[1] for q in HAIRROW]); wide = mix(v, *WIDE_) + off; bow_ = mix(v, .110, .095, .080, .080, .080, .060); wave_ = .022 * curl(v, u * 1.6)
    return Vector((wide * math.sin(s * 1.35) / math.sin(1.35) + wave_ * .8, y - bow_ * abs(s) ** 2.2 + off + wave_ * .6, z))
OVER = .24
def fall_(u, v, off=0):
    """The long hair from the crown on: down to v = OVER it lies on the back of the head, then it is mane()."""
    if v >= OVER: return mane(u, v, off)
    q = v / OVER; s = 2 * u - 1; p = skull(math.pi - s * deg(108), deg(88 - 112 * q ** .9), .003 + .008 * step(0, .30, q) + off); return p.lerp(mane(u, OVER, off), step(.72, 1, q) * .999)
MANE = (.06, .30, .52, .76, 1)                          # where the pieces of the long hair meet; the first is the one bone all of it hangs from

LOCKS = {"Hair_lock_front0": [skull(deg(-16), deg(64), .012), skull(deg(-40), deg(10), .016)], "Hair_lock_front1": [skull(deg(-6), deg(64), .012), skull(deg(0), deg(6), .016)], "Hair_lock_front2": [skull(deg(12), deg(62), .012), skull(deg(38), deg(10), .016)]}
for s, k in ((1, "L"), (-1, "R")): LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(70), deg(26), .016), Vector((s * .134, -.026, 1.490)), Vector((s * .100, -.080, 1.375)), Vector((s * .094, -.102, 1.262))]
CHEST = front(0, 1.246, .016)
RIBBONS = {f"Ribbon_back{k}": ("Cloth_Skirt_5_0", [around(1.112, math.pi - s * .06, .030), cloth_line(math.pi - s * .13, .975, .022), cloth_line(math.pi - s * .20, .845, .026)]) for s, k in ((1, "L"), (-1, "R"))} if EVA else {f"Ribbon_chest{k}": ("J_Bip_C_UpperChest", [CHEST + Vector((s * .004, 0, -.004)), front(s * .020, 1.195, .020), front(s * .032, 1.112, .024)]) for s, k in ((1, "L"), (-1, "R"))}
FIST = lambda s: Vector((s * .668, -.004, 1.296))       # the grip runs across the palm
# ---------------------------------------------------------------- the angel's wings, spread to the sides and a little back: shoulder, elbow, wrist, tip; five fans of feathers from the body to the tip
WING = [Vector(p) for p in ((.040, .080, 1.275), (.250, .185, 1.475), (.620, .245, 1.620), (.900, .275, 1.560), (1.060, .285, 1.470))]
def wing(t):
    """A place on the arm of the left wing: 0 the back, 1 the elbow, 2 the wrist, 3 the tip, 4 the end."""
    i = min(3, max(0, int(t))); return WING[i].lerp(WING[i + 1], t - i)
QUILLS = [(t, Vector(way).normalized(), long_, fan) for t, way, long_, fan in                                             # where a flight feather grows, where it points, its length, its place among the five fans
          [(.30 + .70 * k / 3, (.02 + .04 * k, .10, -1), .40 + .04 * k, .5 * k / 3) for k in range(4)] + [(1.12 + .85 * k / 7, (.14 + .035 * k, .09, -1), .56 + .022 * k, .8 + 1.4 * k / 7) for k in range(8)] + [(2.06 + 1.90 * k / 9, (.46 + .30 * k ** 1.32 / 3.2, .08, -1 + .066 * k), .76 + .05 * math.sin(math.pi * k / 9), 2.5 + 1.5 * k / 9) for k in range(10)]]
FANS = [(0, .72), (1, 1.32), (1, 1.80), (2, 2.45), (3, 3.45)]                                                            # part of the wing each fan hangs on, and where
def grow():
    for c in range(10): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [skirt(math.tau * c / 10, SKTOP + (RUFFLE - SKTOP) * r / 3, .008) for r in range(4)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    chain("Hair_tail", "J_Bip_C_Head", [mane(.5, v) for v in MANE[:2]])
    for k, u in (("R", .14), ("M", .5), ("L", .86)): chain(f"Hair_tail_{k}", "Hair_tail_0", [mane(.5, MANE[1])] + [mane(u, v) for v in MANE[2:]])
    for name, (parent, points) in RIBBONS.items(): chain(name, parent, points)
    if not EVA: chain("Spirit", "J_Bip_C_Hips", [spirit(i / SPIRITS) for i in range(SPIRITS + 1)])
    if ANGEL:
        single("Spear", "J_Bip_R_Hand", FIST(-1), (0, -.1, 0)); single("Shield", "J_Bip_L_Hand", FIST(1) + Vector((0, 0, -.085)), (0, 0, -.1)); single("Bow", "J_Bip_L_Hand", FIST(1), (0, -.1, 0))
        for s, k in ((1, "L"), (-1, "R")):
            m = lambda p, s=s: Vector((p.x * s, p.y, p.z))
            for i in range(4): single(f"Wing_{k}_{i}", f"Wing_{k}_{i - 1}" if i else "J_Bip_C_UpperChest", m(WING[i]), m(WING[i + 1] - WING[i]))
            for i, (part, t) in enumerate(FANS): way = sum((q[1] for q in QUILLS if abs(q[3] - i) <= .6), Vector()).normalized(); single(f"Wing_{k}_Fan_{i}", f"Wing_{k}_{part}", m(wing(t)), m(way * .3))
    elif EVA: single("Sword", "J_Bip_R_Hand", FIST(-1), (0, -.1, 0)); single("Sword_L", "J_Bip_L_Hand", FIST(1), (0, -.1, 0))             # both blades leave the fist to the front
    else: single("Bow", "J_Bip_L_Hand", FIST(1), (0, -.1, 0))                                                                                               # the upper limb leaves the fist on the side of the thumb
skeleton(grow)

def at_rest():
    """Eva looks straight and firm; Mor smiles with half lowered lids, pure at first sight and cunning at the second. Every expression is moved along."""
    m, inv = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; base = [k.co.copy() for k in keys[0].data]; move = lambda n: [q.co - b for q, b in zip(keys[n].data, base)]
    used = {i for p in face.data.polygons if "FaceMouth" in face.data.materials[p.material_index].name for i in p.vertices}; mouth = float(np.mean([(m @ base[i]).z for i in used if abs((m @ base[i]).x) > .012]))
    d = [Vector() for _ in base]; shut = move("Fcl_EYE_Close"); lids = .05 if EVA else .11
    for n, x in ((("Fcl_BRW_Angry", .95),) if EVA else (("Fcl_BRW_Joy", .35),)):
        for i, q in enumerate(move(n)): d[i] += q * x
    for i, b in enumerate(base):
        p = m @ b; near = math.exp(-((p.z - mouth) / .013) ** 2) * step(.034, .018, abs(p.x)) * step(-.04, -.07, p.y); up = .0002 if EVA else .0074
        d[i] += inv @ Vector((0, 0, near * (up * min(1, abs(p.x) / .018) ** 1.8 - up * .3)))
    for k in keys:
        rest = k.name not in ("Fcl_EYE_Close", "Fcl_EYE_Joy")
        for i, q in enumerate(k.data): q.co += d[i] + (shut[i] * lids if rest else Vector())
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
at_rest(); slim(.045, .130) if EVA else slim(.040, .135); large_eyes(1.12, .0020, 1.02, 1.14)

# ---------------------------------------------------------------- arms: the source has skin only from just before the wrist on. It is measured there, so that the bare forearm meets the hand of the source without a step
def measured():
    ids = {i for p in body.data.polygons if "Body_00_SKIN" in body.data.materials[p.material_index].name for i in p.vertices}; q = np.array([tuple(mw @ body.data.vertices[i].co) for i in ids]); q = q[(q[:, 0] > .40) & (q[:, 2] > 1.2)]; out = []
    for x in ARMX: r = q[np.abs(q[:, 0] - x) < .016]; lo, hi = r.min(0), r.max(0); out.append(((lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2, (hi[1] - lo[1]) / 2, (hi[2] - lo[2]) / 2))
    t = np.array(out); t[1:-1] = (t[:-2] + t[1:-1] * 2 + t[2:]) / 4; return t
ARMX = np.linspace(.46, .52, 7); ARMT = measured(); CUT = .470
parts("evamor_parts.py")
def kept(c, name):
    """Of the old body only neck, forearm with hand, and scalp stay; everything else gets new shapes."""
    if "HairBack" in name: return "HAIR", "hair"
    if "Body_00_SKIN" in name and abs(c.x) > (.545 if EVA else CUT): return ("CLOTH", "glove") if EVA else ("SKIN", "skin")
    if "Body_00_SKIN" in name and c.z > (1.384 if EVA else 1.352) and abs(c.x) < .075: return "SKIN", "skin"
cut(kept)
fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
if EVA: SHADES["CLOTH"] = (.80, .74, .78); SHADES["HAIR"] = (.74, .74, .86)
else: SHADES["CLOTH"] = (.74, .76, .88); SHADES["HAIR"] = (.86, .85, .91)                   # white cloth and pale hair need a cool shade, in the game too
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(HEADSIZE * .97); round_chin(); soft_profile(chin_=0); short_chin(-.0030, .0020)                 # a slightly smaller head and a longer chin than the other heroes, so that they look grown (design lead); the bone of the head keeps its place
save(lambda g: np.repeat(g, 3, 1)); own_face()

# ---------------------------------------------------------------- checks and pictures
def fist(k, bend=72): s = 1 if k == "L" else -1; return {f"J_Bip_{k}_{f}{i}": turn("Y", s * (bend if i < 3 else bend * .7)) for f in ("Index", "Middle", "Ring", "Little") for i in (1, 2, 3)}
stands = reach(L_UpperArm=((.50, .02, -.86), (0, -1, 0)), L_LowerArm=((.42, -.16, -.90), (0, -1, 0)), L_Hand=((.32, -.20, -.93), (0, -1, 0)), R_UpperArm=((-.50, .02, -.86), (0, -1, 0)), R_LowerArm=((-.42, -.16, -.90), (0, -1, 0)), R_Hand=((-.32, -.20, -.93), (0, -1, 0)))
if EVA: shows = reach(L_UpperArm=((.62, -.70, -.25), (0, 0, 1)), L_LowerArm=((.25, -.95, .12), (0, 0, 1)), L_Hand=((.10, -.75, .65), (.6, .3, .7)), R_UpperArm=((-.45, .10, -.88), (0, -1, 0)), R_LowerArm=((-.42, -.35, -.80), (0, -1, 0)), R_Hand=((-.35, -.40, -.80), (.1, -.85, .45))) | fist("R")
else: shows = reach(L_UpperArm=((.80, -.50, -.25), (0, 0, 1)), L_LowerArm=((.75, -.62, .10), (0, 0, 1)), L_Hand=((.75, -.62, .1), (0, 0, 1)), R_UpperArm=((-.70, .10, -.45), (0, 0, 1)), R_LowerArm=((.55, -.80, .28), (0, 0, 1)), R_Hand=((.55, -.80, .28), (0, 0, 1))) | fist("L") | fist("R", 50)
walks = stands | {"J_Bip_R_UpperLeg": turn("X", -34), "J_Bip_R_LowerLeg": turn("X", 30), "J_Bip_L_UpperLeg": turn("X", 24), "J_Bip_L_LowerLeg": turn("X", 18)}
def closed_below(one, name, pose):
    """Straight up from under the hem nothing but cushion and tail may be met (Mor), nothing but coat, trousers and boots (Eva), never skin or an opening."""
    from mathutils.bvhtree import BVHTree
    fr = frame_of(pose, True); at = skinned(one, fr); tree = BVHTree.FromPolygons(at, [tuple(p.vertices) for p in one.data.polygons]); rim = [fr["J_Bip_C_Hips"] @ skirt(a, RUFFLE) for a in np.linspace(0, math.tau, 72, False)]; low = min(p.z for p in at)
    hem = min(p.z for p, v in zip(at, one.data.vertices) if any("Cloth_Skirt" in one.vertex_groups[g.group].name for g in v.groups)); mid = sum(rim, Vector()) / len(rim); bad = 0; top = 0
    for p in rim:
        for k in np.linspace(.03, .86, 24): q = mid.lerp(p, k); q.z = low - .1; hit, _, index, _ = tree.ray_cast(q, Vector((0, 0, 1))); bad += hit is None or (one.data.materials[one.data.polygons[index].material_index].name.endswith("SKIN") if EVA else hit.z > hem + .17); top = max(top, hit.z - hem if hit else 9)
    print(f"BELOW {MARK} {name}: {len(rim) * 24} looks, open {bad}, deepest {top:.3f} over the hem")
closed_below(simple, "stand", stands); closed_below(simple, "walk", walks)
at_ = skinned(simple, frame_of(stands, True)); print("SIZE", MARK, "with the band %.3f m, in the game %.3f m" % (max(p.z for p in at_) - min(p.z for p in at_), SCALE * (max(p.z for p in at_) - min(p.z for p in at_))))
if review:
    os.makedirs(review, exist_ok=True)
    for o in [o for o in bpy.data.objects if o.type == "MESH"]: o.hide_render = True
    def draw(one, pose, low, mood=None): fr = frame_of(pose, low); return [q for o in (one, face) for q in drawn(o, skinned(o, fr, mood))]
    def gone(got): [bpy.data.objects.remove(o) for o in got]
    for low, one, high, mid_ in ((False, body, 1.90, .90), (True, simple, 1.66, .74)):
        if not low and "--grown" not in args: continue
        tag = "small" if low else "grown"; got = draw(one, stands, low); stage((900, 900))
        for name, d in (("front", (0, -1, 0)), ("back", (0, 1, 0)), ("quarter", (-.6, -.75, .12)), ("left", (1, 0, 0))): shot(os.path.join(review, f"{tag}-{name}.png"), d, (0, .03, mid_), high)
        head = stand("C_Head").z + .13 if low else 1.58; stage((700, 700))
        for name, d in (("face", (0, -1, 0)), ("face3", (-.62, -.78, .06)), ("profile-left", (1, 0, 0)), ("head-back", (.3, 1, .15))): shot(os.path.join(review, f"{tag}-{name}.png"), d, (0, 0, head), .60)
        if low:
            s_ = math.radians(44); stage((900, 900))
            for name, d in (("game", (0, -math.cos(s_), math.sin(s_))), ("game-back", (0, math.cos(s_), math.sin(s_)))): shot(os.path.join(review, f"{name}.png"), d, (0, 0, .74), 2.0, False)
        gone(got)
    for name, pose in (("shows", shows), ("walk", walks)):
        got = draw(simple, pose, True); stage((900, 900))
        for side, d in (("front", (.25, -.9, .30)), ("side", (-.9, -.35, .25))): shot(os.path.join(review, f"pose-{name}-{side}.png"), d, (0, -.05, .76), 1.8)
        gone(got)
    got = draw(simple, stands, True); keep_ = []                                          # for a picture of both beside Lin
    for o in got: o.name = f"{MARK} {o.name}"; o.scale = (SCALE,) * 3; o.hide_render = False; keep_.append(o)
    bpy.data.libraries.write(os.path.join(os.path.dirname(review), f"{WHO}.blend"), set(keep_), fake_user=True)
