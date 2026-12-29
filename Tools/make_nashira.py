"""Builds Nashira, the dark mage, on the skeleton, face and hands of our own VRoid hero, like make_evamor.py builds the sisters.
blender -b --factory-startup -P Tools/make_nashira.py -- hero.vrm <out folder> <folder for pictures or -> [--grown: also pictures of the grown body]
Look: Design/cards/NASHIRA.md and Design/cards/waiting/nashira.jpg (29 December 2026). Common parts: hero_base.py, hero_face.py, hero_dress.py; clothes and hair: nashira_parts.py; pictures: hero_view.py.
Night sky inside the cloak and star lines on the coat are painted into the top row of palette.png (PAINTED). The hair runs from violet to blue inside its own field. No weapon, no glow.
Cloth bones: Cloth_Skirt is the coat (Cloth.cs keeps it off the legs), Cloth_Cloak the cloak. The hood is a fixed roll and hangs on the chest."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Nashira"
if sys.argv[sys.argv.index("--") + 3] == "-": sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours: plain, shade, light
SHADED = dict(skin=("fbe6da", "dcaea6", "fff0e6"), hair=("6a5891", "463870", "9a87c2"), deep=("524576", "352b57", "6f6096"), rose=("f3b4c4", "d2849f", "fddde4"),
              black=("2c2b33", "18171d", "46454f"), violet=("56486c", "3a2f50", "74638e"), lining=("a35a78", "743c58", "c17c96"), silver=("b9bdcb", "777c93", "eef0f6"),
              belt=("6d4a3a", "432b24", "946b55"), white=("f1f1f6", "aeb2cf", "ffffff"), moth=("f0a5b5", "c8708d", "fccfd6"), star=("eef0ff", "c3c8ea", "ffffff"), sky=("2b2958", "1d1c42", "3a3a75"), panel=("26252d", "17161c", "3c3b46"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])
mix = lambda t, *q: float(np.interp(t, np.linspace(0, 1, len(q)), q))

# ---------------------------------------------------------------- the palette with its painted row on top
PAINTED = {"sky": (0, .75, .68, .25), "panel": (.69, .75, .31, .25)}                    # left, below, width, height in the picture
TIPS = {"hair": ("5a69a8", "39457e", "8a9ad2"), "deep": ("47548d", "2d3768", "6473b0")}  # what the hair runs into at its ends
def picture():
    size, cell = 1024, 256; a = np.ones((size, size, 4), np.float32); up = np.linspace(-.04, 1.04, cell); ramp = lambda dark, base, light: np.stack([np.interp(up, [0, .46, .60, 1], [dark[c], base[c], base[c], light[c]]) for c in range(3)], 1)
    for i, name in enumerate(NAMES[:12]):
        x, y = i % 4 * cell, i // 4 * cell; r = ramp(*(rgb(SHADED[name][k]) for k in (1, 0, 2)))[:, None].repeat(cell, 1)
        if name in TIPS: t = np.clip((np.linspace(0, 1, cell) - .38) / .50, 0, 1)[None, :, None]; r = r * (1 - t) + ramp(*(rgb(TIPS[name][k]) for k in (1, 0, 2)))[:, None] * t
        a[y:y + cell, x:x + cell, :3] = r
    dice = np.random.default_rng(7)
    def field(name):
        x, y, w, h = (round(q * size) for q in PAINTED[name]); return a[y:y + h, x:x + w, :3]
    def dot(f, x, y, r, colour, strong=1):
        yy, xx = np.mgrid[:f.shape[0], :f.shape[1]]; t = (np.exp(-((xx - x) ** 2 + (yy - y) ** 2) / r ** 2) * strong)[..., None]; f[:] = f * (1 - t) + np.array(colour) * t
    def cross(f, x, y, long_, colour):
        yy, xx = np.mgrid[:f.shape[0], :f.shape[1]]; dx, dy = np.abs(xx - x), np.abs(yy - y); t = np.maximum(np.clip(1 - dx / long_, 0, 1) * np.exp(-(dy / 1.1) ** 2), np.clip(1 - dy / long_, 0, 1) * np.exp(-(dx / 1.1) ** 2))[..., None]; f[:] = f * (1 - t) + np.array(colour) * t
    a[768:, :, :3] = rgb("26252d")
    s = field("sky"); h, w = s.shape[:2]; s[:] = rgb("1f1d45") + (rgb("36356c") - rgb("1f1d45")) * np.linspace(1, 0, h)[:, None, None]                 # lighter towards the hem
    for i in range(16): t = i / 15; dot(s, w * (.06 + .88 * t), h * (.30 + .34 * t + .07 * math.sin(i * 1.7)), 34 + 12 * math.sin(i * 2.1), rgb("4c4488"), .34)       # one soft band of far light
    for i in range(170): dot(s, dice.uniform(3, w - 3), dice.uniform(3, h - 3), dice.uniform(.8, 1.5), rgb("c9cdf4"), dice.uniform(.35, .9))
    for i in range(16): cross(s, dice.uniform(12, w - 12), dice.uniform(12, h - 12), dice.uniform(5, 9), (1, 1, 1))
    yy, xx = np.mgrid[:h, :w]; cx, cy = w * .842, h * .41; moon = (np.clip(15.5 - np.hypot((xx - cx) / 1.4, yy - cy), 0, 1) * np.clip(np.hypot((xx - cx) / 1.4 - 7, yy - cy - 4) - 13, 0, 1))[..., None]; s[:] = s * (1 - moon) + rgb("dfeaff") * moon
    p = field("panel"); h, w = p.shape[:2]; p[:] = rgb("26252d"); half = h // 2                                                                         # two halves, one for each front; along the picture runs the way from the collar (left) to the hem
    for k in (0, 1):
        q = p[k * half:(k + 1) * half]; across = ((.22, -.10, -.26, .04, .27, .12, -.24, -.16, .20), (-.20, .06, .25, .18, -.12, -.27, .02, .26, -.08))[k]; along_ = ((.03, .13, .29, .37, .50, .65, .72, .88, .97), (.03, .17, .25, .41, .49, .62, .77, .86, .97))[k]; pts = [(w * x, half * (.5 + y)) for x, y in zip(along_, across)]; yy, xx = np.mgrid[:half, :w]        # uneven, as stars stand in the sky
        for i, ((x0, y0), (x1, y1)) in enumerate(zip(pts, pts[1:])):
            if i in (3 + k, 6): continue                                                 # the figures end and begin anew
            t = np.clip(((xx - x0) * (x1 - x0) + (yy - y0) * (y1 - y0)) / ((x1 - x0) ** 2 + (y1 - y0) ** 2), 0, 1); d = np.hypot(xx - x0 - t * (x1 - x0), (yy - y0 - t * (y1 - y0))); m_ = (np.clip(1.7 - d, 0, 1) * .60)[..., None]; q[:] = q * (1 - m_) + rgb("a9adc6") * m_
        for x, y in pts: dot(q, x, y, 3.0, rgb("e9ebfa"), 1)
        for i in range(26): dot(q, dice.uniform(3, w - 3), dice.uniform(4, half - 4), 1.0, rgb("8f93b4"), .6)
    im = bpy.data.images.new("palette", size, size); im.pixels.foreach_set(a.ravel()); im.filepath_raw = os.path.join(folder, "palette.png"); im.file_format = "PNG"; im.save(); return im
SPOT, LENGTH = {}, {}                                    # corner of a new shape: its place in a painted field; how far down the hair it lies
plain_paint = paint
def paint(one, at):
    plain_paint(one, at); uv = one.data.uv_layers.active.data; first = len(at) - len(V); names_ = [m.name if m else "" for m in one.data.materials]
    for p in one.data.polygons:
        if f"_{MARK}_" not in names_[p.material_index]: continue
        q = uv[p.loop_indices[0]].uv; i = min(3, int(q.y * 4)) * 4 + min(3, int(q.x * 4)); name = NAMES[i] if i < len(NAMES) else None
        for l in p.loop_indices:
            k = one.data.loops[l].vertex_index - first
            if name in PAINTED and k in SPOT: x, y, w, h = PAINTED[name]; u, v = SPOT[k]; uv[l].uv = (x + w * (.006 + .988 * u), y + h * (.012 + .976 * v))
            elif name in TIPS: uv[l].uv.x = (i % 4 + .04 + .92 * min(1, max(0, LENGTH.get(k, 0)))) / 4

# ---------------------------------------------------------------- trunk: height, front, back, half width
TRUNK = [(.80, -.090, .092, .146), (.86, -.099, .104, .147), (.92, -.101, .100, .144), (.98, -.097, .075, .131), (1.02, -.093, .058, .116), (1.06, -.091, .047, .104), (1.10, -.094, .047, .102),
         (1.14, -.103, .052, .108), (1.18, -.115, .060, .115), (1.22, -.124, .068, .120), (1.26, -.118, .076, .121), (1.30, -.094, .082, .116), (1.335, -.060, .080, .103), (1.365, -.031, .075, .077), (1.40, -.023, .070, .059)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .90
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0): w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; return around(z, math.copysign(math.asin(min(1, abs(x) / w) ** (1 / .90)), x), off)

# ---------------------------------------------------------------- coat below the belt: open in the middle, longer in front
COATTOP, COATHEM, SLIT = 1.050, .385, .965
def coat(u, v, off=0):
    """u from the edge at her right (0) round the back to the edge at her left (1), v from the belt to the hem."""
    z = COATTOP + (COATHEM - COATTOP) * v; gap = .50 * step(0, 1.15, max(0, (SLIT - z) / (SLIT - COATHEM))) ** .75 + .004; a = gap + (math.tau - 2 * gap) * u; s, c = math.sin(a), math.cos(a); top = around(COATTOP, a, .010); t = v ** .82
    p = top.lerp(Vector((s * .262, .010 - c * (.205 if c > 0 else .205), z)), t); fold = .011 * min(1, v * 1.5) * math.cos(6 * a + math.pi) * step(.35, .75, abs(math.sin(a / 2))); p.z = z - .055 * v ** 2 * max(0, c) ** 2
    return p + Vector((s, -c, 0)) * (off + fold + .016 * math.sin(math.pi * min(1, v * .85)))
def coat_u(a, v=0): return min(1, max(0, (a % math.tau) / math.tau))

# ---------------------------------------------------------------- cloak: pinned at the collarbones, over the shoulders, then behind the arms down to the middle of the lower leg
CLOAK = np.array([(1.392, 2.62, .070, .062, .026, .012), (1.352, 2.56, .116, .096, .018, .040), (1.305, 2.42, .168, .122, .014, .062), (1.225, 2.08, .226, .134, .018, .030), (1.120, 1.68, .258, .142, .024, 0), (1.000, 1.44, .270, .152, .030, 0), (.800, 1.40, .298, .178, .032, 0), (.550, 1.42, .336, .208, .036, 0), (.280, 1.44, .378, .238, .040, 0)])
CLOAKV = np.r_[0, np.cumsum(np.hypot(np.diff(CLOAK[:, 0]), np.diff(CLOAK[:, 3])))]; CLOAKV /= CLOAKV[-1]
def cloak(u, v, off=0):
    """u from her right (0) to her left (1), v from the collar to the hem."""
    z, wide, rx, ry, yc, hump = (curve(v, list(CLOAKV), list(CLOAK[:, k])) for k in range(6)); a = (2 * u - 1) * wide; s, c = math.sin(a), math.cos(a); t = step(.16, .75, v); fold = .015 * t * math.cos(5.5 * math.tau * (u - .5)) + .005 * t * math.cos(23 * u + 1)
    return Vector((s * (rx + off + fold), yc + c * (ry + off + fold), z + max(0, hump) * s * s))

# ---------------------------------------------------------------- long hair behind her, on top of hood and cloak
HAIRROW = [(1.600, .146), (1.480, .162), (1.375, .206), (1.265, .232), (1.160, .222), (1.065, .222)]
def mane(u, v, off=0):
    s = 2 * u - 1; z = mix(v, *[q[0] for q in HAIRROW]); y = mix(v, *[q[1] for q in HAIRROW]); wide = mix(v, .120, .140, .184, .224, .246, .222) + off; bow_ = mix(v, .110, .095, .085, .085, .080, .060); wave_ = .028 * math.sin(v * 12 + u * 9) * step(.2, .5, v)
    return Vector((wide * math.sin(s * 1.35) / math.sin(1.35) + wave_ * .8, y - bow_ * abs(s) ** 2.2 + off + wave_ * .6, z))
OVER = .24
def fall_(u, v, off=0):
    if v >= OVER: return mane(u, v, off)
    q = v / OVER; s = 2 * u - 1; p = skull(math.pi - s * deg(108), deg(88 - 112 * q ** .9), .003 + .008 * step(0, .30, q) + off); return p.lerp(mane(u, OVER, off), step(.72, 1, q) * .999)
MANE = (.06, .30, .52, .76, 1)

LOCKS = {"Hair_lock_front0": [skull(deg(-16), deg(64), .012), skull(deg(-40), deg(10), .016)], "Hair_lock_front1": [skull(deg(-2), deg(64), .012), skull(deg(4), deg(6), .016)], "Hair_lock_front2": [skull(deg(12), deg(62), .012), skull(deg(38), deg(10), .016)]}
for s, k in ((1, "L"), (-1, "R")): LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(66), deg(26), .016), Vector((s * .136, -.022, 1.490)), Vector((s * .112, -.082, 1.395)), Vector((s * .116, -.126, 1.300))]
COATU, CLOAKU = np.linspace(.02, .98, 8), np.linspace(.03, .97, 7)
CLOAKTOP = .24                                          # from here on the cloak hangs free
def grow():
    for c, u in enumerate(COATU): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [coat(u, .08 + .92 * r / 3) for r in range(4)])
    for c, u in enumerate(CLOAKU): chain_at(f"Cloth_Cloak_{c}", "J_Bip_C_UpperChest", [cloak(u, CLOAKTOP + (1 - CLOAKTOP) * r / 3) for r in range(4)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    chain("Hair_tail", "J_Bip_C_Head", [mane(.5, v) for v in MANE[:2]])
    for k, u in (("R", .14), ("M", .5), ("L", .86)): chain(f"Hair_tail_{k}", "Hair_tail_0", [mane(.5, MANE[1])] + [mane(u, v) for v in MANE[2:]])
skeleton(grow)

def at_rest():
    """Calm, awake, the smallest smile. Every expression is moved along."""
    m, inv = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; base = [k.co.copy() for k in keys[0].data]; move = lambda n: [q.co - b for q, b in zip(keys[n].data, base)]
    used = {i for p in face.data.polygons if "FaceMouth" in face.data.materials[p.material_index].name for i in p.vertices}; mouth = float(np.mean([(m @ base[i]).z for i in used if abs((m @ base[i]).x) > .012]))
    d = [Vector() for _ in base]; shut = move("Fcl_EYE_Close"); lids = .12
    for i, q in enumerate(move("Fcl_BRW_Angry")): d[i] += q * .05
    for i, b in enumerate(base):
        p = m @ b; near = math.exp(-((p.z - mouth) / .013) ** 2) * step(.034, .018, abs(p.x)) * step(-.04, -.07, p.y); d[i] += inv @ Vector((0, 0, near * .0036 * (min(1, abs(p.x) / .018) ** 1.8 - .3)))
    for k in keys:
        rest = k.name not in ("Fcl_EYE_Close", "Fcl_EYE_Joy")
        for i, q in enumerate(k.data): q.co += d[i] + (shut[i] * lids if rest else Vector())
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
at_rest(); slim(.045, .120); large_eyes(1.05, .0015)
parts("nashira_parts.py")
def kept(c, name):
    if "HairBack" in name: return ("HAIR", "hair") if c.z < 1.58 and c.y > MID.y else None                   # above that lies the cap of nashira_parts.py
    if "Body_00_SKIN" in name and (c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .545): return "SKIN", "skin"
cut(kept)
fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.72, .70, .84); SHADES["HAIR"] = (.76, .72, .88)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(chin_=0); short_chin(-.0018, .0020)          # a little longer, so that she looks grown (design lead)
save(lambda g: np.repeat(g, 3, 1)); own_face()

# ---------------------------------------------------------------- pictures
stands = reach(L_UpperArm=((.50, .02, -.86), (0, -1, 0)), L_LowerArm=((.40, -.16, -.90), (0, -1, 0)), L_Hand=((.30, -.20, -.93), (0, -1, 0)), R_UpperArm=((-.50, .02, -.86), (0, -1, 0)), R_LowerArm=((-.40, -.16, -.90), (0, -1, 0)), R_Hand=((-.30, -.20, -.93), (0, -1, 0)))
points = reach(R_UpperArm=((-.55, -.80, .05), (0, 0, 1)), R_LowerArm=((-.10, -.95, .30), (.8, 0, .4)), R_Hand=((-.05, -.98, .10), (.9, 0, .4)), L_UpperArm=((.62, .10, -.78), (0, -1, 0)), L_LowerArm=((.62, -.35, -.70), (0, -1, 0)), L_Hand=((.55, -.40, -.70), (0, -1, 0))) | {f"J_Bip_R_{f}{i}": turn("Y", -(74 if i < 3 else 50)) for f in ("Middle", "Ring", "Little") for i in (1, 2, 3)}
walks = stands | {"J_Bip_R_UpperLeg": turn("X", -30), "J_Bip_R_LowerLeg": turn("X", 28), "J_Bip_L_UpperLeg": turn("X", 20), "J_Bip_L_LowerLeg": turn("X", 18)}
at_ = skinned(simple, frame_of(stands, True)); print("SIZE", MARK, "with the horns %.3f m" % (max(p.z for p in at_) - min(p.z for p in at_)))
if review:
    os.makedirs(review, exist_ok=True)
    for o in [o for o in bpy.data.objects if o.type == "MESH"]: o.hide_render = True
    def draw(one, pose, low): fr = frame_of(pose, low); return [q for o in (one, face) for q in drawn(o, skinned(o, fr))]
    def gone(got): [bpy.data.objects.remove(o) for o in got]
    for low, one, high, mid_ in ((False, body, 2.05, .97), (True, simple, 1.80, .80)):
        if not low and "--grown" not in args: continue
        tag = "small" if low else "grown"; got = draw(one, stands, low); stage((900, 900))
        for name, d in (("front", (0, -1, 0)), ("back", (0, 1, 0)), ("quarter", (-.6, -.75, .12)), ("left", (1, 0, 0))): shot(os.path.join(review, f"{tag}-{name}.png"), d, (0, .03, mid_), high)
        head = stand("C_Head").z + .17 if low else 1.62; stage((700, 700))
        for name, d in (("face", (0, -1, 0)), ("face3", (-.62, -.78, .06)), ("profile-left", (1, 0, 0)), ("head-back", (.5, 1, .25))): shot(os.path.join(review, f"{tag}-{name}.png"), d, (0, 0, head), .70)
        if low:
            s_ = math.radians(44); stage((900, 900))
            for name, d in (("game", (0, -math.cos(s_), math.sin(s_))), ("game-back", (0, math.cos(s_), math.sin(s_)))): shot(os.path.join(review, f"{name}.png"), d, (0, 0, .78), 2.0, False)
        gone(got)
    for name, pose in (("points", points), ("walk", walks)):
        got = draw(simple, pose, True); stage((900, 900))
        for side, d in (("front", (.25, -.9, .30)), ("side", (-.9, -.35, .25))): shot(os.path.join(review, f"pose-{name}-{side}.png"), d, (0, -.05, .80), 1.9)
        gone(got)
    got = draw(simple, stands, True); keep_ = []
    for o in got: o.name = f"{MARK} {o.name}"; o.hide_render = False; keep_.append(o)
    bpy.data.libraries.write(os.path.join(os.path.dirname(review), "nashira.blend"), set(keep_), fake_user=True)
