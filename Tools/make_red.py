"""Builds Lin on the skeleton, face, hands and legs of our own VRoid hero.
blender -b --factory-startup -P Tools/make_red.py -- hero.vrm Assets/Design [review folder]
First Tools/vrm2fbx.py does the import and the lists, then this reshapes the body and adds hair, clothes and armour.
Metres, Z up, she looks to -Y, her left is +X. Hair and clothes follow her card (Assets/Art/lin/card.png, 30 December 2026); what it does not show (boots, back) follows its leather and wraps. Sizes come from the first sheet (Design/ref/sheet.png)."""
import os
here = os.path.dirname(os.path.abspath(__file__))
FORM = 2
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
ASSETS = "Design"; exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- trunk, on which vest, corset and coat lie: height, front, back, half width
TRUNK = [(.80, -.090, .095, .150), (.86, -.104, .108, .148), (.92, -.106, .104, .149), (.98, -.104, .072, .134), (1.02, -.100, .052, .116), (1.045, -.097, .045, .101), (1.07, -.096, .042, .096),
         (1.12, -.106, .050, .106), (1.17, -.126, .066, .124), (1.22, -.143, .078, .132), (1.255, -.134, .084, .132), (1.30, -.098, .085, .124), (1.335, -.055, .082, .104), (1.365, -.024, .078, .072), (1.40, -.018, .072, .056)]
TRUNK = [(*r[:3], r[3] * (1 + .055 * math.exp(-((r[0] - 1.28) / .06) ** 2)), *r[4:]) for r in TRUNK]          # broader back
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
    mid, deep = (f + b) / 2, (b - f) / 2
    s, c = math.sin(a), math.cos(a); e = .88
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0):
    """Point on the front (or, with a wide x, the side) of the trunk at x."""
    w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off
    s = max(-1, min(1, x / w)); return around(z, math.copysign(math.asin(abs(s) ** (1 / .88)), s), off)

# The coat of her card (30 December 2026): red, open in front from the belt on, close at the hips, down to just above the knee and a little longer behind. It hangs on Cloth_Skirt; Cloth.cs sees from the gap in front that it is open.
COATTOP, COATHEM = 1.000, .500
def coat(u, v, off=0):
    """u from the edge at her right (0) round the back to the edge at her left (1), v from the belt to the hem."""
    gap = .46 + .80 * step(0, 1.25, v) ** .8; a = gap + (math.tau - 2 * gap) * u; s, c = math.sin(a), math.cos(a); z = COATTOP + (COATHEM - COATTOP) * v; top = around(COATTOP, a, .012)
    t = .42 * step(0, .45, v) ** 1.0 * v ** .5 + .58 * v ** 1.15; p = top.lerp(Vector((s * .212, .016 - c * (.142 if c > 0 else .196), z)), t); p.z = z + .070 * v ** 1.5 * max(0, c + .15)
    if p.z > .80:                                       # never inside the hips
        near = around(p.z, a, .016); mid = Vector((0, .004, p.z)); far, own = (near - mid).length, (Vector((p.x, p.y, p.z)) - mid).length
        if own < far: p = mid + (p - mid) * (far / own)
    return p + Vector((s, -c, 0)) * (off + .010 * min(1, v * 1.4) * math.cos(7 * math.tau * (u - .5)))
COATU = np.linspace(.03, .97, 8)
COATROWS = 9                                             # pieces of each strip of the coat, from the belt to the hem
# the tassel that hangs from the gold plate on her left hip (red_parts.py makes it on these places)
_c = around(.958, .62, .040) + Matrix.Rotation(.62, 3, "Z") @ Vector((0, -.006, -.028))
TASSEL = [_c + Vector((0, -.002 * i, -.020 - .024 * i)) for i in range(4)]

# loose strands of the head: name, points, width, colour. Each hangs on bones of its own, so it swings (Assets/Game/Sway.cs).
SPOT, LENGTH = {}, {}                                   # hero_dress.py asks for them; she has no painted fields
LOOSE = []
# The fringe of her card (30 December 2026): a parting a little to her right leaves a wedge of the forehead free, the locks fall to both sides past the eyes. From the camera of the fight, which looks down at 44 degrees, a lock hides what lies as far below it as it stands off the face:
# so nothing ends lower than 1.600 over an eye (12 to 42 degrees to each side); only one thin lock goes down between the eyes. Six chains of bones carry it.
PARTING = -7
FRINGE = (-20, 8, -44, 34, -64, 60)                                                    # where the chains end, in degrees
for i, az in enumerate(FRINGE):
    LOOSE.append((f"Hair_lock_front{i}", 4, [skull(deg(PARTING + (az - PARTING) * t), deg(66 - (56 if abs(az) < 50 else 78) * t), .006) for t in np.linspace(0, 1, 8)], 0, "hair"))
#          way from the parting to the tip (angle, height); half width, lift, how much deeper, side in the shade
STRANDS = ((((-9, 1.704), (-34, 1.692), (-60, 1.650), (-76, 1.580), (-78, 1.490)), .031, .0200, .02, 1), (((-8, 1.706), (-28, 1.692), (-50, 1.650), (-64, 1.592), (-68, 1.515)), .029, .0150, 0, 1), (((-8, 1.706), (-20, 1.690), (-37, 1.654), (-50, 1.612), (-58, 1.562)), .025, .0100, .06, 1),
           (((-8, 1.706), (-14, 1.688), (-25, 1.660), (-37, 1.632), (-47, 1.606)), .019, .0065, .02, 1),
           (((-6, 1.706), (7, 1.690), (17, 1.668), (26, 1.646), (33, 1.624)), .021, .0070, .05, -1), (((-6, 1.706), (12, 1.692), (29, 1.666), (41, 1.638), (49, 1.606)), .025, .0115, 0, -1),
           (((-6, 1.706), (18, 1.694), (38, 1.660), (51, 1.612), (57, 1.556)), .027, .0105, .05, -1), (((-6, 1.706), (24, 1.694), (50, 1.654), (65, 1.592), (69, 1.512)), .029, .0155, 0, -1), (((-5, 1.704), (30, 1.692), (60, 1.650), (77, 1.578), (80, 1.486)), .031, .0200, .02, -1))
for s, k in ((1, "L"), (-1, "R")):
    # The hair of her card has volume and ends that sweep, not two straight curtains (Design lead, 30 December 2026): the locks in front of and behind the ears swell out, turn in and flip out again, each to its own length.
    LOOSE += [(f"Hair_lock_long{k}", 7, [skull(s * deg(70), deg(46), -.008), skull(s * deg(86), deg(20), .024), Vector((s * .162, -.004, 1.552)), Vector((s * .176, -.016, 1.490)), Vector((s * .140, -.040, 1.430)), Vector((s * .126, -.064, 1.375)), Vector((s * (.164 if s > 0 else .146), -.078, 1.296 if s > 0 else 1.362))], .050, "hair"),
              (f"Hair_lock_under{k}", 5, [skull(s * deg(88), deg(34), -.008), skull(s * deg(100), deg(10), .024), Vector((s * .172, .034, 1.530)), Vector((s * .184, .024, 1.465)), Vector((s * .148, .010, 1.405)), Vector((s * .176, -.008, 1.398 if s > 0 else 1.325))], .048, "deep"),
              (f"Hair_lock_flick{k}", 4, [skull(s * deg(70), deg(46), -.008), skull(s * deg(88), deg(22), .022), Vector((s * .164, -.006, 1.565)), Vector((s * .174, -.016, 1.515)), Vector((s * .198, -.030, 1.505))], 0, "hair"),
              (f"Hair_lock_back{k}", 4, [skull(s * deg(116), deg(30), -.008), skull(s * deg(122), deg(2), .024), Vector((s * .150, .092, 1.490)), Vector((s * .140, .090, 1.425)), Vector((s * .166, .080, 1.345 if s > 0 else 1.392))], .042, "hair")]
# Finer hair (owner, 30 December 2026, more bones): a strand at each side behind the ear, four short ones low in the neck, and the pointed locks of the temples on bones of their own (width 0: red_parts.py makes them).
for s, k in ((1, "L"), (-1, "R")):
    LOOSE += [(f"Hair_lock_side{k}", 4, [skull(s * deg(98), deg(30), -.008), skull(s * deg(104), deg(4), .012), Vector((s * .140, .046, 1.485)), Vector((s * .128, .040, 1.415)), Vector((s * .142, .026, 1.362))], .024, "deep"),
              # the swept locks of her card: out of the parting, wide over the temple, and thrown out again at the ends, no two sides alike
              (f"Hair_lock_temple{k}0", 3, [skull(deg(PARTING + s * 22), deg(62), .004), skull(s * deg(66), deg(46), .038), skull(s * deg(94), deg(22), .046), Vector((s * .172, -.020, 1.548)), Vector((s * .152, -.034, 1.490)), Vector((s * (.188 if s > 0 else .178), -.048, 1.458 if s > 0 else 1.404))], 0, "hair"),
              (f"Hair_lock_temple{k}1", 3, [skull(s * deg(70), deg(48), .002), skull(s * deg(100), deg(30), .040), skull(s * deg(116), deg(10), .048), Vector((s * .190, .036, 1.530)), Vector((s * .170, .030, 1.470)), Vector((s * (.212 if s > 0 else .198), .018, 1.388 if s > 0 else 1.442))], 0, "mid")]
for i, (az, out, low) in enumerate(((128, .104, 1.375), (150, .070, 1.352), (-150, -.070, 1.358), (-128, -.104, 1.368))):
    LOOSE.append((f"Hair_lock_nape{i}", 3, [skull(deg(az), deg(16), -.008), skull(deg(az), deg(-10), .006), Vector((out * 1.04, .100, 1.430)), Vector((out * 1.16, .092, low))], .017, "deep" if i % 2 else "mid"))
CHAINS = {name: [tuple(q) for q in eased(p)[np.linspace(0, 13, pieces + 1).round().astype(int)]] for name, pieces, p, _, _ in LOOSE}

GATHER = Vector((0, .150, 1.505))                      # low in the neck: here all hair comes together and the braid begins (her card has no bun)
BRAID_ = [(0, .138, 1.525), (.050, .108, 1.448), (.090, .040, 1.392), (.100, -.056, 1.345), (.106, -.134, 1.262), (.104, -.160, 1.190), (.098, -.148, 1.122), (.096, -.138, 1.060), (.094, -.140, 1.000)]          # over her left shoulder as on her card, beside the chest, to the waist (Design lead, 30 December 2026)
BRAID = [q for a, b in zip(BRAID_, BRAID_[1:]) for q in (a, tuple((x + y) / 2 for x, y in zip(a, b)))] + [BRAID_[-1]]          # sixteen pieces
def grow():
    chain("Hair_tail", "J_Bip_C_Head", BRAID)
    for name, points in CHAINS.items(): chain(name, "J_Bip_C_Head", points)
    for c, u in enumerate(COATU): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [coat(u, .06 + .94 * r / COATROWS) for r in range(COATROWS + 1)])
    chain("Ribbon_tassel", "J_Bip_C_Hips", TASSEL)
skeleton(grow)

# after her card, read there: black cloth, red-brown leather, a coat of a warm red, hair of a warm crimson
COLOURS = dict(skin="f8e3d5", vest="322c30", red="8a3230", gold="d9a94a", brown="63433a", tan="75503f", dark="38261f", shorts="302e33",
               stocking="332a2c", wrap="332a2c", boot="3c2c28", sole="2e2220", hair="b52f2f", deep="78222a", metal="a99572", mid="972a2c")
NAMES = list(COLOURS)
plain_tones = tones; LIT = dict(hair=("6c1722", "ee7059"), mid=("58121d", "cf5144"), deep=("4a0f1a", "a83a3a"), vest=("14121d", "5a525a"), shorts=("14131e", "57545c"), brown=("2e1b23", "9a6e59"), tan=("3a2329", "ac7f66"), dark=("1c1218", "5b4238"), stocking=("1a1319", "55454a"), wrap=("1a1319", "55454a"), boot=("1a131a", "68514a"), red=("481722", "bd5648"), gold=("7a4f1c", "ffe49a"), metal=("57452f", "e6d5b2"))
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
    if "HairBack" in name: return ("HAIR", "hair") if c.z > 1.478 and c.y > .02 else None      # lower it showed from the side as a red slab under the ear; its front edge ran over the bare forehead as a thin line, there our own cap covers the head
    if "Body_00_SKIN" in name and (c.z < .815 and c.z > .30 or c.z > 1.352 and abs(c.x) < (.058 if c.z < 1.385 else .075) or abs(c.x) > .40): return ("SKIN", "skin") if c.z > .712 else ("CLOTH", "stocking")
cut(kept); fight_build(); both(); smaller_head(); round_chin(); soft_profile(.0044, .0022)

def flat_lids(keep=.55, low=.86):
    """The upper lid flatter and lower, so that it cuts the top of the iris (Design lead, 30 December 2026). The iris and its lights stay; what lies above the middle of an eye comes down to keep of its height."""
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}; m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks
    at = [m @ q.co for q in keys[0].data]; iris = of("EyeIris") | of("EyeHighlight"); brow = of("FaceBrow"); ex, ez = float(np.mean([abs(at[i].x) for i in of("EyeIris")])), float(np.mean([at[i].z for i in of("EyeIris")])); n = 0
    for i, p in enumerate(at):
        if i in iris or p.y > -.02: continue
        dx, dz = abs(p.x) - ex, p.z - ez; t = step(2.3, 1.5, math.hypot(dx / .034, dz / (.030 if dz > 0 else .012))) * step(.004, .014, abs(p.x))          # below the eye only close to it, or the corners of the mouth rose into a smile
        if t <= 0 and i not in brow: continue
        d = back.to_3x3() @ (Vector((0, -.0016, -.0042)) if i in brow else Vector((0, 0, dz * ((keep if dz > 0 else low) - 1) * t))); n += 1          # the brows come down whole and keep their weight
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
    print("LIDS flat, %d corners, eye at %.4f %.4f" % (n, ex, ez))
LAST = lambda: (card_face(), flat_lids(), ears_back(), close_needles())                                         # her card's face: slim, narrow eyes, a bridge of the nose (owner and Design lead, 30 December 2026)
# eyes: first the red-brown of the sheet, then our own yellow ones (Tools/paint_eyes.py Assets/Design red)
save(lambda g: np.clip(np.where(g < .55, np.array([.62, .16, .13]) * g / .55 + .03, np.array([.62, .16, .13]) + (g - .55) / .45 * np.array([.36, .45, .36])), 0, 1))
own_face()
show()
