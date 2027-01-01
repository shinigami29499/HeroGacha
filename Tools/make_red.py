"""Builds Lin on the skeleton, face, hands and legs of our own VRoid hero.
blender -b --factory-startup -P Tools/make_red.py -- hero.vrm Assets/Design [review folder]
First Tools/vrm2fbx.py does the import and the lists, then this reshapes the body and adds hair and clothes (red_parts.py).
Metres, Z up, she looks to -Y, her left is +X. Everything follows the owner's four-view sheet of 1 January 2027 (work/lin-owner-2027-01-01/sheet.webp); its card gives the face.
Sizes are measured on that sheet: 646 pixels from the bun to the floor, one pixel is .00243 m of the fight body. Places are written as those of the fight body (x, depth on the sheet, height); T, L, A, H and B give the places of the grown one."""
import os
here = os.path.dirname(os.path.abspath(__file__))
FORM = 2
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
ASSETS = "Design"; exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- from the fight body, as measured on the sheet, to the grown one
JOINT = {b.name: group(b.name)(rig.matrix_world @ b.head_local) for b in rig.data.bones}; fight_build()
SMALLER = .88                                            # the head of the sheet is 6.4 to the body, that of the common base 5.3: once more smaller than HEADSIZE, at the very end (LAST)
def back_way(f, lo, hi):
    xs = np.linspace(lo, hi, 900); ys = np.array([f(x) for x in xs]); return lambda y: float(np.interp(y, ys, xs))
_tz = back_way(lambda z: small_trunk(Vector((0, 0, z))).z, .30, 1.50); _lz = back_way(lambda z: small_leg(Vector((.083, 0, z))).z, -.03, .95); _ax = back_way(lambda x: small_arm(Vector((x, 0, 1.331))).x, .02, .75)
def T(x, y, z): g = _tz(z); q = small_trunk(Vector((1, 1.012, g))); return Vector((x / q.x, .012 + (y - .012) / (q.y - .012), g))
def L(x, y, z):
    g, jx, s = _lz(z), JOINT["J_Bip_L_UpperLeg"].x, 1 if x > 0 else -1; a, b, c = (small_leg(Vector(q)) for q in ((jx, 0, g), (jx + 1, 0, g), (jx, 1, g)))
    return Vector((s * (jx + (abs(x) - a.x) / (b.x - a.x)), (y - a.y) / (c.y - a.y), g))
def A(x, y, z):
    g, s = _ax(abs(x)), 1 if x > 0 else -1; a, b = small_arm(Vector((g, 0, 0))), small_arm(Vector((g, 1, 1))); return Vector((s * g, (y - a.y) / (b.y - a.y), (z - a.z) / (b.z - a.z)))
JH, SH_, BIG = JOINT["J_Bip_C_Head"].copy(), stand("C_Head").copy(), SIZES["J_Bip_C_Head"] * HEADSIZE * SMALLER
def H(x, d, z): return JH + (Vector((x, d + .030, z)) - SH_) / BIG

# the skull under the hair, lower and slimmer than the common one
def low_crown(z): return z if z < 1.585 else 1.585 + (z - 1.585) * .60
MID, SIZE = Vector((0, .020, 1.588)), Vector((.108, .128, .128))
def skull(az, el, off=0):
    up = el > 0; c = math.cos(el) ** (.72 if up else 1); return MID + Vector((math.sin(az) * c * (SIZE.x + off), -math.cos(az) * c * (SIZE.y + off), math.sin(el) * ((.080 if up else SIZE.z) + off)))
for one in (face, body):
    m, back = one.matrix_world.copy(), one.matrix_world.inverted(); rows_ = [k.data for k in one.data.shape_keys.key_blocks] if one.data.shape_keys else []
    for data in rows_ + [one.data.vertices]:
        for v in data:
            p = m @ v.co
            if p.z > 1.585 and abs(p.x) < .3: v.co = back @ Vector((p.x, p.y, low_crown(p.z)))

# ---------------------------------------------------------------- trunk: height, front, back (depth on the sheet), half width
TRUNK = [(.700, -.110, .076, .124), (.74, -.113, .080, .128), (.80, -.116, .086, .131), (.84, -.119, .082, .129), (.88, -.120, .072, .123), (.92, -.121, .058, .108), (.95, -.121, .050, .098), (.975, -.120, .044, .092), (1.00, -.120, .038, .086), (1.03, -.122, .036, .090),
         (1.056, -.126, .038, .097), (1.076, -.141, .042, .107), (1.10, -.155, .046, .115), (1.125, -.157, .051, .118), (1.15, -.146, .056, .115), (1.174, -.121, .057, .110), (1.198, -.097, .055, .106), (1.222, -.078, .050, .101), (1.247, -.062, .044, .092), (1.262, -.053, .039, .071), (1.276, -.047, .033, .046)]
Z = [r[0] for r in TRUNK]; ROUNDED = .86; OFFY = .024      # OFFY: the middle of the sheet's side view lies this far in front of ours
def trunk_at(z): return (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3))
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = trunk_at(z); s, c = math.sin(a), math.cos(a)
    return T(math.copysign(abs(s) ** ROUNDED, s) * (w + off), (f + b) / 2 + OFFY - math.copysign(abs(c) ** ROUNDED, c) * ((b - f) / 2 + off), z)
def angle(x, z, behind=False, off=0): w = list(trunk_at(z))[2] + off; a = math.asin(min(1, abs(x) / w) ** (1 / ROUNDED)); return math.copysign(math.pi - a if behind else a, x if x else 1)
def front(x, z, off=0, behind=False): return around(z, angle(x, z, behind, off), off)

# ---------------------------------------------------------------- the red cloth: at each side a front and a back piece that hang from under the corset, open in front and behind. One shape for both, on five chains of bones a side; Cloth.cs sees from the gap in front that it is open.
COATTOP, COATROWS, SIDECHAINS = .940, 9, 5
_c = lambda z, zs, xs: float(np.interp(z, zs, xs))
def coat(s, w, z, off=0):
    """s: side, w from the front edge (0) to the back edge (1), z: height."""
    W = _c(z, (.46, .55, .60, .65, .70, .75, .80, .85, .88, .909, .945), (.226, .225, .237, .221, .203, .183, .168, .152, .140, .121, .108)); xf = _c(z, (.47, .909, .945), (.157, .074, .068)); xb = _c(z, (.47, .909, .945), (.149, .074, .068))
    F = _c(z, (.46, .70, .909, .945), (.085, .105, .121, .1215)); back_ = _c(z, (.46, .53, .56, .60, .65, .70, .75, .80, .85, .909, .945), (.150, .156, .155, .148, .131, .115, .105, .095, .083, .062, .050))
    a0, a1 = math.asin(xf / W), math.pi - math.asin(xb / W); a = a0 + (a1 - a0) * w; B_ = back_ / -math.cos(a0 + (a1 - a0) * (1 - .16 * step(.70, .55, z))); deep = max(0, min(1, (COATTOP - z) / .42)); wave_ = off + .0075 * min(1, deep * 1.5) * math.cos(3.5 * math.tau * w + .4)
    x, y = math.sin(a) * (W + wave_), -math.cos(a) * ((F if a < math.pi / 2 else B_) + wave_); y -= (.038, .052, .066)[int(os.environ.get("LINR", "0"))] * (max(0, w - .70) / .30) ** 1.7 * step(.70, .55, z)          # the rear piece bends forward towards its inner edge, gently: turned in there it showed a hook and its lining from the side
    if z > .69:                                          # never inside the hips
        f, b, w_ = trunk_at(z); mid, d, o = (f + b) / 2, (b - f) / 2, .0095 - .0050 * step(.900, .925, z) + off; h = (abs(x) / (w_ + o)) ** (2 / ROUNDED) + (abs(y - mid) / (d + o)) ** (2 / ROUNDED)
        if 0 < h < 1: k = h ** (-ROUNDED / 2); x, y = x * k, mid + (y - mid) * k
    return T(s * x, y + OFFY, z)
hem_front = lambda w: float(np.interp(w, (0, .14, .28, .42, .56, .69), (.522, .535, .550, .572, .602, .632))); hem_back = lambda w: float(np.interp(w, (.63, .70, .85, 1), (.528, .512, .490, .470)))
chain_low = lambda w: float(np.interp(w, (0, .25, .5, .75, 1), (.487, .530, .564, .522, .470)))
WS = np.linspace(.02, .98, SIDECHAINS)
def chain_no(s, i): return i if s > 0 else 2 * SIDECHAINS - 1 - i          # from the front edge at her left round the back to the front edge at her right
# an ornament with a tassel on both front pieces and on the back piece at her left. It hangs from the cloth it lies on.
CHARMS = {}
for i, (s, w, c) in enumerate(((1, .140, 1), (-1, .140, 1), (1, .86, 3))): CHARMS[f"Ribbon_charm_{i}"] = (f"Cloth_Skirt_{chain_no(s, c)}_0", s, w, [coat(s, w + d, z, .012) for d, z in ((0, .904), (.004, .858), (.008, .815), (.012, .772))])

# ---------------------------------------------------------------- hair: names, pieces, points, half width, colour. Each hangs on bones of its own, so it swings (Assets/Game/Sway.cs)
SPOT, LENGTH = {}, {}                                   # hero_dress.py asks for them; she has no painted fields
PART = (.017, -.076, 1.520)                              # where the hair parts, a little to her left
# The fringe lies on her forehead, at most 6 mm off at its ends, and stops at the brows: the camera of the game looks down on her leaning head, and what stood further off hid both eyes (film of 1 January 2027). Two pieces a strand, so that it cannot fall far forward.
LOOSE = [("Hair_lock_front0", 2, [PART, (-.002, -.108, 1.499), (-.012, -.126, 1.460), (-.017, -.1250, 1.428), (-.023, -.1185, 1.398)], .0165, "hair"),
         ("Hair_lock_front1", 2, [PART, (.008, -.108, 1.497), (.006, -.127, 1.460), (-.001, -.1260, 1.434), (-.009, -.1230, 1.412)], .0115, "hair"),
         ("Hair_lock_front2", 2, [PART, (-.018, -.102, 1.502), (-.035, -.119, 1.462), (-.040, -.1180, 1.437), (-.045, -.1120, 1.415)], .0185, "hair"),
         ("Hair_lock_front3", 2, [PART, (-.036, -.094, 1.503), (-.059, -.106, 1.463), (-.066, -.103, 1.438), (-.070, -.095, 1.416)], .0195, "hair"),
         ("Hair_lock_front4", 5, [PART, (-.054, -.084, 1.504), (-.083, -.078, 1.458), (-.094, -.060, 1.410), (-.095, -.054, 1.374), (-.090, -.057, 1.344)], .0160, "hair"),
         ("Hair_lock_front5", 5, [(.004, -.066, 1.524), (-.058, -.058, 1.508), (-.098, -.052, 1.458), (-.110, -.048, 1.414), (-.117, -.046, 1.386), (-.108, -.047, 1.366)], .0140, "hair"),
         ("Hair_lock_front6", 2, [PART, (.034, -.108, 1.499), (.053, -.112, 1.466), (.068, -.096, 1.432), (.079, -.078, 1.398), (.081, -.070, 1.372)], .0165, "hair"),
         ("Hair_lock_front7", 5, [PART, (.048, -.090, 1.505), (.077, -.084, 1.464), (.092, -.059, 1.420), (.095, -.053, 1.374), (.091, -.057, 1.338)], .0190, "hair")]
for s, k in ((1, "L"), (-1, "R")):
    d = 0 if s > 0 else .008                             # no two sides alike
    LOOSE += [(f"Hair_lock_long{k}", 8, [(.012, -.066, 1.5265), (s * .050, -.060, 1.5130), (s * .082, -.053, 1.468), (s * .091, -.046, 1.410), (s * .093, -.041, 1.360), (s * .091, -.042, 1.315), (s * .082, -.052, 1.278), (s * .066, -.068, 1.248 + d)], .0205, "hair"),
              (f"Hair_lock_under{k}", 7, [(.010, -.054, 1.5300), (s * .052, -.044, 1.5180), (s * .088, -.038, 1.472), (s * .098, -.033, 1.400), (s * .099, -.031, 1.355), (s * .096, -.034, 1.318), (s * .086, -.043, 1.288 - d)], .0135, "hair"),
              (f"Hair_lock_frontflick{k}", 4, [(s * .087, -.064, 1.425), (s * .090, -.064, 1.392), (s * .088, -.064, 1.366), (s * .080, -.068, 1.344)], .0075, "hair"),
              (f"Hair_lock_underside{k}", 5, [(s * .087, -.022, 1.420), (s * .088, -.020, 1.365), (s * .082, -.018, 1.315), (s * .072, -.022, 1.272)], .0085, "deep"),
              (f"Hair_lock_fly{k}", 4, [(s * .052, .078, 1.446), (s * .066, .108, 1.402), (s * .064, .126, 1.358), (s * .046, .108, 1.316)], .0045, "mid")]
LOOSE += [("Hair_lock_bun0", 4, [(-.030, .052, 1.516), (-.049, .034, 1.534), (-.052, .028, 1.553), (-.035, .050, 1.573)], .0038, "hair"),
          ("Hair_lock_bun1", 3, [(-.006, .080, 1.480), (-.008, .106, 1.462), (-.012, .125, 1.472)], .0038, "hair")]
# the hair under the crown braid, combed to the neck where the long braid begins: held at the head, it gives only a little
for s, k in ((1, "L"), (-1, "R")):
    LOOSE += [(f"Hair_lock_nape{k}0", 3, [(s * .080, .016, 1.440), (s * .086, .025, 1.390), (s * .073, .038, 1.346), (s * .051, .062, 1.310), (s * .033, .078, 1.280)], .0195, "hair"),
              (f"Hair_lock_nape{k}1", 3, [(s * .074, .038, 1.458), (s * .085, .054, 1.396), (s * .073, .064, 1.350), (s * .047, .084, 1.312), (s * .027, .093, 1.280)], .0235, "mid"),
              (f"Hair_lock_nape{k}2", 3, [(s * .054, .060, 1.474), (s * .067, .080, 1.402), (s * .056, .090, 1.354), (s * .036, .101, 1.314), (s * .018, .105, 1.280)], .0240, "hair"),
              (f"Hair_lock_nape{k}3", 3, [(s * .020, .074, 1.484), (s * .024, .096, 1.408), (s * .021, .103, 1.358), (s * .014, .110, 1.316), (s * .006, .113, 1.280)], .0200, "mid")]
# the strands of the fringe do not all begin in one point: they lie side by side under the smooth strands of the crown (red_parts.py)
LOOSE = [(n, i, [(PART[0] + (p[1][0] - PART[0]) * .42, PART[1] + .010, PART[2] - .002)] + p[1:] if p[0] == PART else p, w, c) for n, i, p, w, c in LOOSE]
LOOSE = [(n, i, [H(*q) for q in p], w / BIG, c) for n, i, p, w, c in LOOSE]
CHAINS = {name: [tuple(q) for q in eased(p)[np.linspace(0, 13, pieces + 1).round().astype(int)]] for name, pieces, p, _, _ in LOOSE}

# the long braid: height, depth. It keeps its own size (Hair_tail), so it has its own way into the grown body
TAILZ = (1.312, 1.280, 1.247, 1.222, 1.198, 1.174, 1.149, 1.125, 1.100, 1.076, 1.052, 1.028, 1.004, .979, .955, .931, .905, .880, .850, .810); TAILD = (.096, .100, .104, .110, .120, .129, .137, .1445, .1515, .1555, .158, .160, .1565, .153, .148, .1435, .140, .143, .146, .152)
JT, ST = H(0, TAILD[0] + .004, TAILZ[0]), Vector((0, TAILD[0] + .034, TAILZ[0]))
def B(x, d, z): return JT + (Vector((x, d + .034, z)) - ST) / SIZES["Hair_tail_0"]
def tail_at(z): return float(np.interp(-z, [-q for q in TAILZ], TAILD))
BRAID = [B(0, tail_at(z), z) for z in np.linspace(1.312, .815, 17)]          # sixteen pieces, as Sway.cs counts them

def grow():
    chain("Hair_tail", "J_Bip_C_Head", BRAID)
    for name, points in CHAINS.items(): chain(name, "J_Bip_C_Head", points)
    for s in (1, -1):
        for i, w in enumerate(WS): chain_at(f"Cloth_Skirt_{chain_no(s, i)}", "J_Bip_C_Hips", [coat(s, w, COATTOP - .012 + (chain_low(w) - COATTOP + .012) * r / COATROWS) for r in range(COATROWS + 1)])
    for name, (up, _, _, points) in CHARMS.items(): chain(name, up, points)
skeleton(grow)

# colours read on the sheet, each with its shade
SHADED = dict(skin=("fdeadc", "e9bfae"), vest=("494144", "2b2528"), red=("b93a2e", "842733"), gold=("cba467", "8c6439"), brown=("6b4738", "442b23"), dark=("3b2721", "251713"), hair=("d64e4c", "a02f38"), mid=("c94649", "912b36"),
              deep=("a43843", "6e2231"), lining=("84434f", "5c2e3e"), boot=("453d3a", "2a2423"), sole=("2f2927", "1c1818"), bronze=("a98351", "6f5130"), lace=("a52733", "661824"), collar=("a92c29", "701a22"), tassel=("c42f27", "7e1c22"))
COLOURS = {n: c for n, (c, _) in SHADED.items()}; NAMES = list(COLOURS)
def tones(name, base):
    """Shade and light as drawn there."""
    c = SHADED[name][1]; return np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]), np.clip(base * (1.16 if name in ("hair", "mid", "deep") else 1.10) + .012, 0, 1) if name != "skin" else np.clip(base * 1.02, 0, 1)

# At the size of a fight her eyes were only two dark points (29 December 2026): larger, as in her face cards.
slim(.020, .075); large_eyes(1.20, .0015, 1.18, 1.14); lift_corners(); lift_brows(.0033)          # outer corners up: owner's four pictures, 29 December 2026
LIGHTS = {}; parts("red_parts.py")

def kept(c, name):
    """Of the old body only the neck and the hands stay; trunk, arms, legs and scalp are made in red_parts.py."""
    if "Body_00_SKIN" in name and (abs(c.x) > .45 or 1.345 < c.z < 1.56 and abs(c.x) < (.050 if c.z < 1.385 else .105)): return ("SKIN", "skin")
cut(kept); fight_build(); both(); smaller_head(); round_chin(); soft_profile(.0044, .0022)

def flat_lids(keep=.55, low=.86):
    """The upper lid flatter and lower, so that it cuts the top of the iris (Design lead, 30 December 2026). The iris and its lights stay; what lies above the middle of an eye comes down to keep of its height."""
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}; m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks
    at = [m @ q.co for q in keys[0].data]; iris = of("EyeIris") | of("EyeHighlight"); brow = of("FaceBrow"); ex, ez = float(np.mean([abs(at[i].x) for i in of("EyeIris")])), float(np.mean([at[i].z for i in of("EyeIris")])); n = 0
    for i, p in enumerate(at):
        if i in iris or p.y > -.02: continue
        dx, dz = abs(p.x) - ex, p.z - ez; t = step(2.3, 1.5, math.hypot(dx / .034, dz / (.030 if dz > 0 else .012))) * step(.004, .014, abs(p.x))          # below the eye only close to it, or the corners of the mouth rose into a smile
        if t <= 0 and i not in brow: continue
        side_ = step(.002, .024, dx) + .5 * step(.004, .020, -dx); d = back.to_3x3() @ (Vector((0, -.0016, -.0042)) if i in brow else Vector((0, 0, dz * ((keep - .10 * side_ if dz > 0 else low - .30 * side_) - 1) * t)))          # least open at the outer end; n += 1          # the brows come down whole and keep their weight
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
    # The angry shapes were made for high brows and open lids: on the lowered ones the brows came down over the eyes as dark slabs (seen in Unity, 1.36). Each keeps only a share of its way.
    for name, share in (("BRW_Angry", .30), ("EYE_Angry", .40), ("BRW_Sorrow", .60)):
        for k in keys:
            if k.name.endswith(name):
                for i in range(len(at)): k.data[i].co = keys[0].data[i].co.lerp(k.data[i].co, share)
    print("LIDS flat, %d corners, eye at %.4f %.4f" % (n, ex, ez))
def hair_light():
    """The normals that one_light() in red_parts.py asks for. They go into the FBX and the game takes them from there."""
    for low, one in ((False, body), (True, simple)):
        count, ways = LIGHTS[low]; me = one.data; first = len(me.vertices) - count; mid = JH + Vector((0, .010, .02)); out = [n.vector.copy() for n in me.corner_normals]
        for l in me.loops:
            way = ways.get(l.vertex_index - first)
            if not way: continue
            p, n = me.vertices[l.vertex_index].co, out[l.index]; d = Vector((p.x - mid.x, p.y - mid.y, (p.z - mid.z) * 1.15)).normalized()
            if way == "head": n = n.lerp(d, .88).normalized() if n.dot(d) > -.2 else n
            elif n.z > .42: flat = Vector((n.x, n.y, 0)); flat = flat.normalized() if flat.length > .08 else Vector((d.x, d.y, 0)).normalized(); n = flat * .9075 + Vector((0, 0, .42))
            out[l.index] = n
        me.normals_split_custom_set(out)
def last_size():
    """The head in the size of the sheet, after every change of the face, which all count on HEADSIZE."""
    global chin_back
    old, chin_back = chin_back, lambda: None; smaller_head(SMALLER, ahead=(0, -.100, 0)); chin_back = old          # and 12 mm further to the front, where the sheet has it over the trunk
# the face of the new card (1 January 2027): taller eyes than on the card before, thin brows, a chin a little narrower
JAW_LINE = (JAW_LINE[0], (.0105, .0172, .0256, .0436, .0590, .0685, .0758, .0838, .0890, .0950, .0970))
LAST = lambda: (card_face(open_=.78, wide=.97, iris_=1.27, brow=.0062, thick=.80, tilt=.13), flat_lids(.78, .90), ears_back(), close_needles(), last_size(), hair_light())                                         # her card's face: slim, narrow eyes, a bridge of the nose (owner and Design lead, 30 December 2026)
# eyes: first the red-brown of the sheet, then our own yellow ones (Tools/paint_eyes.py Assets/Design red)
save(lambda g: np.clip(np.where(g < .55, np.array([.62, .16, .13]) * g / .55 + .03, np.array([.62, .16, .13]) + (g - .55) / .45 * np.array([.36, .45, .36])), 0, 1))
own_face()
show()
