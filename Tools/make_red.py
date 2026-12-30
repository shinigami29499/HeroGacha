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
COATTOP, COATHEM = 1.000, .540
def coat(u, v, off=0):
    """u from the edge at her right (0) round the back to the edge at her left (1), v from the belt to the hem."""
    gap = .44 + .80 * step(0, 1.25, v) ** .8; a = gap + (math.tau - 2 * gap) * u; s, c = math.sin(a), math.cos(a); top = around(COATTOP, a, .012)
    z = COATTOP + (COATHEM - COATTOP) * v * (1 - .25 * step(.0, .75, c))          # short in front, long at the sides and behind (her legs came through the front in the second attack)
    t = .42 * step(0, .45, v) ** 1.0 * v ** .5 + .58 * v ** 1.15; p = top.lerp(Vector((s * .236, .016 - c * (.150 if c > 0 else .208), z)), t); p.z = z + .070 * v ** 1.5 * max(0, c + .15)
    if p.z > .80:                                       # never inside the hips
        near = around(p.z, a, .030); mid = Vector((0, .004, p.z)); far, own = (near - mid).length, (Vector((p.x, p.y, p.z)) - mid).length
        if own < far: p = mid + (p - mid) * (far / own)
    return p + Vector((s, -c, 0)) * (off + .010 * min(1, v * 1.4) * math.cos(7 * math.tau * (u - .5)))
COATU = np.linspace(.03, .97, 8)
COATROWS = 9                                             # pieces of each strip of the coat, from the belt to the hem
# the tassel that hangs from the gold plate on her left hip (red_parts.py makes it on these places)
_c = around(.958, .62, .040) + Matrix.Rotation(.62, 3, "Z") @ Vector((0, -.006, -.028))
TASSEL = [_c + Vector((0, -.002 * i, -.020 - .024 * i)) for i in range(4)]

# the two sash tails of her sheet hang on bones of their own, so they swing (red_parts.py makes them on these places)
_p = lambda z, a, off: around(z, a, off)
SASHES = ((_p(.950, 1.55, .040), _p(.860, 1.75, .075), Vector((.245, .070, .760)), Vector((.290, .085, .655)), Vector((.350, .095, .590))),
          (_p(.945, 1.75, .038), _p(.850, 2.05, .068), Vector((.215, .140, .740)), Vector((.238, .172, .625)), Vector((.270, .192, .525))))

# loose strands of the head: name, points, width, colour. Each hangs on bones of its own, so it swings (Assets/Game/Sway.cs).
SPOT, LENGTH = {}, {}                                   # hero_dress.py asks for them; she has no painted fields
LOOSE = []
# The fringe of her card (30 December 2026): a parting a little to her right leaves a wedge of the forehead free, the locks fall to both sides past the eyes. From the camera of the fight, which looks down at 44 degrees, a lock hides what lies as far below it as it stands off the face:
# so nothing ends lower than 1.600 over an eye (12 to 42 degrees to each side); only one thin lock goes down between the eyes. Six chains of bones carry it.
PARTING = -7
FRINGE = (-20, 8, -44, 34, -64, 60, -96, 90)                                                    # where the chains end, in degrees
for i, az in enumerate(FRINGE):
    LOOSE.append((f"Hair_lock_front{i}", 4, [skull(deg(PARTING + (az - PARTING) * t), deg(66 - (56 if abs(az) < 50 else 78) * t), .006) for t in np.linspace(0, 1, 8)], 0, "hair"))
#          way from the parting to the tip (angle, height); half width, lift, how much deeper, side in the shade
# Both eyes show at the camera of the fight (Design lead, 30 December 2026): over an eye no lock comes below 1.640, and the outer ones turn aside while still high and then run back behind the cheek.
STRANDS = (# her right: two broad curtain locks out of the parting that sweep down over the outer forehead and end thrown out at the cheek (owner, 30 December 2026: "bald head")
           # bangs across the forehead (owner, 31 December 2026: "bald head"): a broad lock to each side of the parting and one thin one down the middle, as on her sheet; they end above the eyes
           (((-7, 1.704), (-14, 1.698), (-22, 1.678), (-30, 1.656), (-40, 1.636)), .036, .0100, .01, 1), (((-7, 1.704), (4, 1.700), (14, 1.680), (24, 1.660), (34, 1.640)), .034, .0110, 0, -1),
           (((-7, 1.702), (-4, 1.686), (0, 1.664), (3, 1.640), (3, 1.612)), .014, .0090, .03, -1),
           (((-9, 1.700), (-22, 1.678), (-35, 1.645), (-48, 1.604), (-60, 1.560), (-72, 1.520)), .036, .0185, 0, 1), (((-10, 1.704), (-34, 1.690), (-58, 1.650), (-74, 1.600), (-88, 1.548), (-104, 1.510)), .030, .0210, .03, 1),
           (((-8, 1.700), (-15, 1.674), (-22, 1.645), (-30, 1.614), (-40, 1.588)), .017, .0095, .05, 1), (((-7, 1.696), (-8, 1.664), (-11, 1.632), (-13, 1.602), (-17, 1.572)), .0065, .0080, .02, 1),
           # her left, a little lower and no twin of the other side
           (((-6, 1.698), (4, 1.676), (14, 1.652), (24, 1.628), (33, 1.606)), .015, .0085, .05, -1), (((-5, 1.700), (10, 1.682), (24, 1.652), (37, 1.614), (50, 1.566), (64, 1.524)), .034, .0165, 0, -1),
           (((-5, 1.704), (26, 1.694), (50, 1.660), (68, 1.610), (82, 1.556), (96, 1.512)), .031, .0200, .03, -1))
for s, k in ((1, "L"), (-1, "R")):
    # Locks of three sizes that start at different heights, each curving out and back into one point (Design lead, 30 December 2026). Down to the chin they stay behind y 0, so that the profile shows eye and jaw; only below it may an end come forward, as on her card.
    LOOSE += [(f"Hair_lock_long{k}", 7, [skull(s * deg(84), deg(48), -.006), skull(s * deg(98), deg(22), .030), Vector((s * .182, .040, 1.550)), Vector((s * .166, .040, 1.490)), Vector((s * .128, .008, 1.440)), Vector((s * .140, -.030, 1.404)), Vector((s * (.205 if s > 0 else .186), -.034, 1.398 if s > 0 else 1.426))], .042, "hair"),
              (f"Hair_lock_under{k}", 5, [skull(s * deg(100), deg(22), -.008), skull(s * deg(114), deg(2), .022), Vector((s * .162, .070, 1.520)), Vector((s * .148, .072, 1.460)), Vector((s * .128, .050, 1.428)), Vector((s * .178, .058, 1.404 if s > 0 else 1.384))], .032, "deep"),
              (f"Hair_lock_flick{k}", 4, [skull(s * deg(90), deg(36), -.004), skull(s * deg(106), deg(16), .032), Vector((s * .166, .040, 1.560)), Vector((s * .156, .060, 1.505)), Vector((s * .160, .094, 1.454 if s > 0 else 1.478))], .013, "hair"),
              (f"Hair_lock_back{k}", 4, [skull(s * deg(124), deg(34), -.008), skull(s * deg(134), deg(4), .030), Vector((s * .138, .124, 1.500)), Vector((s * .112, .122, 1.438)), Vector((s * .166, .140, 1.398 if s > 0 else 1.424))], .040, "mid")]
# Finer hair (owner, 30 December 2026, more bones): a strand at each side behind the ear, four short ones low in the neck, and the pointed locks of the temples on bones of their own (width 0: red_parts.py makes them).
for s, k in ((1, "L"), (-1, "R")):
    LOOSE += [(f"Hair_lock_side{k}", 4, [skull(s * deg(104), deg(14), -.006), skull(s * deg(112), deg(-6), .018), Vector((s * .136, .066, 1.480)), Vector((s * .122, .050, 1.420)), Vector((s * .132, .034, 1.352))], .011, "deep"),
              # the swept locks of her card: out of the parting, wide over the temple, back behind the ear and thrown out at the ends, no two sides alike
              (f"Hair_lock_temple{k}0", 3, [skull(deg(PARTING + s * 26), deg(70), .002), skull(s * deg(70), deg(54), .022), skull(s * deg(102), deg(32), .040), Vector((s * .186, .056, 1.556)), Vector((s * .148, .074, 1.500)), Vector((s * (.196 if s > 0 else .180), .100, 1.466 if s > 0 else 1.430))], 0, "hair"),
              (f"Hair_lock_temple{k}1", 3, [skull(s * deg(94), deg(46), .000), skull(s * deg(118), deg(30), .024), skull(s * deg(134), deg(8), .044), Vector((s * .150, .110, 1.514)), Vector((s * .128, .112, 1.462)), Vector((s * (.150 if s > 0 else .140), .140, 1.408 if s > 0 else 1.440))], 0, "mid")]
for i, (az, out, low) in enumerate(((128, .104, 1.375), (150, .070, 1.352), (-150, -.070, 1.358), (-128, -.104, 1.368))):
    LOOSE.append((f"Hair_lock_nape{i}", 3, [skull(deg(az), deg(16), -.008), skull(deg(az), deg(-10), .006), Vector((out * 1.04, .100, 1.430)), Vector((out * 1.16, .092, low))], .017, "deep" if i % 2 else "mid"))
# Flung far from the head, the side locks hung in the game as separate ropes (owner, 30 December 2026: "weird hair now"): what goes further out than OUT keeps only a third of that, so that they lie together as one mass.
OUT, KEEP = .118, .55
for _, _, points, _, _ in LOOSE:
    for q in points:
        if abs(q[0]) > OUT: q[0] = math.copysign(OUT + (abs(q[0]) - OUT) * KEEP, q[0])
CHAINS = {name: [tuple(q) for q in eased(p)[np.linspace(0, 13, pieces + 1).round().astype(int)]] for name, pieces, p, _, _ in LOOSE}

GATHER = Vector((0, .150, 1.505))                      # low in the neck: here all hair comes together and the braid begins (her card has no bun)
BRAID_ = [(0, .140, 1.525), (.004, .146, 1.440), (.008, .140, 1.340), (.012, .138, 1.240), (.018, .128, 1.140), (.024, .134, 1.060), (.032, .172, .965), (.044, .200, .860), (.056, .214, .750), (.066, .220, .640), (.072, .222, .540)]          # down her back to above the knees (owner's turnaround sheet, 30 December 2026)
BRAID = [q for a, b in zip(BRAID_, BRAID_[1:]) for q in (a, tuple((x + y) / 2 for x, y in zip(a, b)))] + [BRAID_[-1]]          # sixteen pieces
def grow():
    chain("Hair_tail", "J_Bip_C_Head", BRAID)
    for name, points in CHAINS.items(): chain(name, "J_Bip_C_Head", points)
    for c, u in enumerate(COATU): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [coat(u, .06 + .94 * r / COATROWS) for r in range(COATROWS + 1)])
    chain("Ribbon_tassel", "J_Bip_C_Hips", TASSEL)
    for i, way in enumerate(SASHES): chain(f"Ribbon_sash{i}", "J_Bip_C_Hips", way)
skeleton(grow)

# after her card, read there: black cloth, red-brown leather, a coat of a warm red, hair of a warm crimson
COLOURS = dict(skin="f8e3d5", vest="322c30", red="8a3230", gold="d9a94a", brown="63433a", tan="75503f", dark="38261f", shorts="302e33",
               stocking="654638", boot="56382a", bandage="c9ae8a", sole="2e2220", hair="b52f2f", deep="78222a", metal="a99572", mid="972a2c")
NAMES = list(COLOURS)
plain_tones = tones; LIT = dict(hair=("6c1722", "ee7059"), mid=("58121d", "cf5144"), deep=("4a0f1a", "a83a3a"), vest=("14121d", "5a525a"), shorts=("14131e", "57545c"), brown=("2e1b23", "9a6e59"), tan=("3a2329", "ac7f66"), dark=("1c1218", "5b4238"), stocking=("34201f", "9a715c"), boot=("28191c", "8a6450"), bandage=("7a5f52", "ecd9b6"), red=("481722", "bd5648"), gold=("7a4f1c", "ffe49a"), metal=("57452f", "e6d5b2"))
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
    if "Body_00_SKIN" in name and (c.z < .815 and c.z > .30 or c.z > 1.352 and abs(c.x) < (.058 if c.z < 1.385 else .075) or abs(c.x) > .40): return ("SKIN", "bandage" if .578 < abs(c.x) < .652 else "skin") if c.z > .712 else ("CLOTH", "stocking")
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
    # The angry shapes were made for high brows and open lids: on the lowered ones the brows came down over the eyes as dark slabs (seen in Unity, 1.36). Each keeps only a share of its way.
    for name, share in (("BRW_Angry", .30), ("EYE_Angry", .40), ("BRW_Sorrow", .60)):
        for k in keys:
            if k.name.endswith(name):
                for i in range(len(at)): k.data[i].co = keys[0].data[i].co.lerp(k.data[i].co, share)
    print("LIDS flat, %d corners, eye at %.4f %.4f" % (n, ex, ez))
LAST = lambda: (card_face(), flat_lids(), ears_back(), close_needles())                                         # her card's face: slim, narrow eyes, a bridge of the nose (owner and Design lead, 30 December 2026)
# eyes: first the red-brown of the sheet, then our own yellow ones (Tools/paint_eyes.py Assets/Design red)
save(lambda g: np.clip(np.where(g < .55, np.array([.62, .16, .13]) * g / .55 + .03, np.array([.62, .16, .13]) + (g - .55) / .45 * np.array([.36, .45, .36])), 0, 1))
own_face()
show()
