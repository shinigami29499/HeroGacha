"""Builds Severine, the tank with the black katana, on the skeleton, face, hands and legs of our own VRoid hero.
blender -b --factory-startup -P Tools/make_severine.py -- hero.vrm <out folder> <folder for pictures or ->
Her look is the owner's sheet of 30 December 2026: Design/ref/katana-tank-body.webp and katana-tank-katana.webp (Teams/confirmed/katana-tank.md). Cap, hair, straps, boots and katana as drawn there; closed top, shorts and opaque leggings instead of the bare parts, because this body looks young.
Common parts: hero_base.py, hero_face.py, hero_dress.py; clothes, hair, cap, katana and scabbard: severine_parts.py; pictures: hero_view.py, show_form.py.
Bones: Hair_tail_0 and Hair_tail_L/M/R_0..3 the long hair as on Lielle, Cloth_Skirt_0..3_0..3 the torn cloth at her left hip, Thigh_ribbon_0..2 on the right leg, Katana in the right fist with Charm_0..3 at its end, Scabbard at the left hip.
Metres, Z up, she looks to -Y, her left is +X."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Severine"; FORM = 2
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours: plain, shade, light. All of it is black on the sheet: cloth, leather and hair differ in warmth and in how much they shine
SHADED = dict(skin=("fae3d6", "d9a298", "fff1e8"), hair=("38373f", "1b1a20", "777583"), deep=("55535f", "33313b", "74727f"), cloth=("37373f", "1c1c23", "5b5c68"), leather=("26262c", "121217", "6a6c78"),
              steel=("777b87", "3a3d48", "c6cad6"), iron=("4b4e58", "26282f", "8b8f9c"), stocking=("35323a", "1c1a20", "5d5964"), veil=("44444f", "24242d", "6c6d7c"), boot=("2a2a31", "141419", "737683"),
              tan=("a8703c", "6d4224", "d9a468"), gold=("cfa869", "94703c", "f3dca4"), red=("9a3230", "5c1a1e", "d2625a"), blade=("3f424d", "1f2129", "7b808f"), edge=("aab0be", "6c7282", "f2f5fb"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])

# ---------------------------------------------------------------- trunk: height, front, back, half width
TRUNK = [(.80, -.090, .094, .148), (.86, -.102, .106, .147), (.92, -.103, .102, .146), (.98, -.099, .073, .131), (1.02, -.094, .054, .112), (1.045, -.092, .045, .099), (1.07, -.092, .043, .094),
         (1.12, -.101, .049, .103), (1.17, -.116, .062, .114), (1.22, -.129, .073, .120), (1.255, -.122, .079, .119), (1.30, -.094, .081, .112), (1.335, -.056, .079, .099), (1.365, -.026, .076, .073), (1.40, -.018, .070, .056)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .88
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0): w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; return around(z, math.copysign(math.asin(min(1, abs(x) / w) ** (1 / .88)), x), off)

# ---------------------------------------------------------------- the torn cloth: falls from her left hip to the floor
VEILTOP = .955; TORN = ((0, .16, .34, .52, .70, .86, 1), (.36, .22, .11, .055, .10, .050, .16))
def veil(u, v, off=0):
    """u from the front of her left hip (0) to behind it (1), v from the belt to the torn hem."""
    low = float(np.interp(u, *TORN)); z = VEILTOP + (low - VEILTOP) * v; a = deg(58 + 66 * u); s, c = math.sin(a), math.cos(a); top = around(VEILTOP, a, .010); p = top.lerp(Vector((.090 + s * .150, .020 - c * .150, z)), min(1, (VEILTOP - z) / .30) ** .9); p.z = z
    return p + Vector((s, -c, 0)) * (off + .011 * min(1, 1.8 * v) * math.cos(3.2 * math.tau * u + .5) + .012 * v)
VEILU = (.06, .36, .66, .95)

# ---------------------------------------------------------------- long straight hair behind her
HAIRROW = [(1.600, .146), (1.480, .160), (1.360, .182), (1.235, .198), (1.110, .204), (.990, .206)]
def mix(v, *q): return float(np.interp(v, np.linspace(0, 1, len(q)), q))
def mane(u, v, off=0):
    s = 2 * u - 1; z = mix(v, *[q[0] for q in HAIRROW]); y = mix(v, *[q[1] for q in HAIRROW]); wide = mix(v, .120, .134, .150, .164, .172, .172) + off
    return Vector((wide * math.sin(s * 1.35) / math.sin(1.35), y - mix(v, .110, .095, .085, .080, .074, .066) * abs(s) ** 2.2 + off, z))
OVER = .24
def fall_(u, v, off=0):
    if v >= OVER: return mane(u, v, off)
    q = v / OVER; s = 2 * u - 1; p = skull(math.pi - s * deg(108), deg(88 - 112 * q ** .9), .003 + .008 * step(0, .30, q) + off); return p.lerp(mane(u, OVER, off), step(.72, 1, q) * .999)
MANE = (.06, .28, .46, .64, .82, 1)
LOCKS = {f"Hair_lock_front{i}": [skull(deg(az * t), deg(66 - 54 * t), .008) for t in (.05, .5, 1)] for i, az in enumerate((-34, -11, 11, 34))}
SIDE = {}
for s, k in ((1, "L"), (-1, "R")):
    SIDE[k] = [skull(s * deg(56), deg(50), -.008), skull(s * deg(62), deg(20), .010), Vector((s * .1000, -.074, 1.545)), Vector((s * .0960, -.088, 1.470)), Vector((s * .0980, -.096, 1.370)), Vector((s * .108, -.126, 1.235)), Vector((s * .102, -.126, 1.105))]          # in around the cheek, as on the sheet
    LOCKS[f"Hair_lock_long{k}"] = SIDE[k][1:]

# ---------------------------------------------------------------- the cap: a ring round the head, higher in front; a = 0 is the front
BAND = Vector((0, .034, 1.631)); TILT, ROLL = deg(21), deg(8); BACKWARD, UPWARD = Vector((0, math.cos(TILT), -math.sin(TILT))), Vector((0, math.sin(TILT), math.cos(TILT)))
SIDEWARD = Vector((math.cos(ROLL), 0, math.sin(ROLL))); UPWARD = (UPWARD * math.cos(ROLL) - Vector((math.sin(ROLL), 0, 0))).normalized()          # lower on her right, as she wears it
def cap(a, h, k=1.0, more=0): return BAND + SIDEWARD * (math.sin(a) * (.139 * k + more)) - BACKWARD * (math.cos(a) * (.148 * k + more)) + UPWARD * h

# ---------------------------------------------------------------- katana and scabbard. t: metres along the blade from the middle of the fist towards the point
GRIP = Vector((-.668, -.004, 1.296)); POMMEL, GUARD, TIP = -.128, .112, .860
def bend(t): return .058 * max(0, (t - .10) / .76) ** 2 + .016 * max(0, (.02 - t) / .15) ** 2          # both ends rise, the edge lies outside of the bow
def blade_at(t, up=0, x=0): return GRIP + Vector((x, -t, bend(t) + up))
CHARM = [blade_at(POMMEL - .004, -.012) + Vector((0, 0, -d)) for d in (0, .045, .105, .160, .290)]
MOUTH, SHEATH_ = Vector((.176, -.050, .985)), Vector((.17, .86, -.40)).normalized(); LONG_ = TIP - GUARD + .012
UPSIDE = (Vector((0, 0, 1)) - SHEATH_ * SHEATH_.z).normalized(); ACROSS = SHEATH_.cross(UPSIDE)
def sheath(d, up=0, x=0): return MOUTH + SHEATH_ * d + UPSIDE * (.058 * (d / .76) ** 2 + up) + ACROSS * x
RIBBON = [Vector((-.176, .010, .600)), Vector((-.186, .014, .490)), Vector((-.190, .020, .380)), Vector((-.186, .030, .285))]
def grow():
    for c, u in enumerate(VEILU): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [veil(u, .06 + .94 * r / 3) for r in range(4)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    chain("Hair_tail", "J_Bip_C_Head", [mane(.5, v) for v in MANE[:2]])
    for k, u in (("R", .14), ("M", .5), ("L", .86)): chain(f"Hair_tail_{k}", "Hair_tail_0", [mane(.5, MANE[1])] + [mane(u, v) for v in MANE[2:]])
    chain("Thigh_ribbon", "J_Bip_R_UpperLeg", RIBBON); single("Katana", "J_Bip_R_Hand", GRIP, (0, -.1, 0)); chain("Charm", "Katana", CHARM); single("Scabbard", "J_Bip_C_Hips", MOUTH, SHEATH_ * .1)
skeleton(grow)

# trained legs like Isveig's
for i, z in enumerate(heights): more = .0045 * math.exp(-((z - .62) / .085) ** 2) + .0040 * math.exp(-((z - .325) / .055) ** 2); table[i, 2] += more; table[i, 3] += more * 1.15
# her wrists as they are in the source, measured on the skin alone, because the source wears wide sleeves
bare = {i for p in body.data.polygons if "Body_00_SKIN" in body.data.materials[p.material_index].name for i in p.vertices}
hand_ = np.array([tuple(mw @ body.data.vertices[i].co) for i in sorted(bare)]); hand_ = hand_[(hand_[:, 0] > .36) & (hand_[:, 0] < .60)]; WRISTX = np.linspace(.40, .57, 12)
WRIST = np.array([[(q.max(0)[k] + q.min(0)[k]) / 2 for k in (1, 2)] + [(q.max(0)[k] - q.min(0)[k]) / 2 for k in (1, 2)] for x in WRISTX for q in [hand_[np.abs(hand_[:, 0] - x) < .016]]])

slim(.020, .070); large_eyes(1.10, .0010, 1.08, 1.06); lift_brows(.0030, .02)
parts("severine_parts.py")
GLOVE = {"J_Bip_%s_%s" % (k, n) for k in "LR" for n in ("Hand", "LowerArm", "Index1", "Middle1", "Ring1", "Little1", "Thumb1", "Thumb2")}
def gloved():
    """Middles of the faces of the hand that wear the glove: whole rings up to the first joint of each finger, so that its edge is clean."""
    names = [g.name for g in body.vertex_groups]; main = [names[max(v.groups, key=lambda g: g.weight).group] if v.groups else "" for v in body.data.vertices]
    return [mw @ (sum((body.data.vertices[i].co for i in p.vertices), Vector()) / len(p.vertices)) for p in body.data.polygons if all(main[i] in GLOVE for i in p.vertices)]
from mathutils.kdtree import KDTree
near = gloved(); near = [c for c in near if abs(c.x) > .5]; TREE = KDTree(len(near)); [TREE.insert(c, i) for i, c in enumerate(near)]; TREE.balance()
def kept(c, name):
    """Of the old body only neck, hands, legs down into the boots and the scalp stay; gloves leave the fingers free."""
    if "HairBack" in name: return ("HAIR", "hair") if c.z > 1.478 and c.y > .02 else None
    if "Body_00_SKIN" not in name: return None
    if abs(c.x) > .545: return ("CLOTH", "leather") if TREE.find(c)[2] < 1e-5 else ("SKIN", "skin")
    if c.z > 1.352 and abs(c.x) < (.058 if c.z < 1.385 else .075): return "SKIN", "skin"
    if .15 < c.z < .815 and abs(c.x) < .3: return "CLOTH", "stocking"
SIZES |= {f"Hair_tail_{k}_0": .90 for k in "LMR"}                                      # Builds.cs, "hair"
cut(kept); fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.70, .71, .84); SHADES["HAIR"] = (.74, .73, .80)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(.0040, .0018)
# the jaw as the owner drew it for Lin: slimmer than Isveig's, a grown face (JAW_LINE of hero_face.py)
def ears_back():
    """The lobes of the ears ended where the jaw begins and made a step at the cheeks (Design lead). They lie on the line of the face now, under the hair, in every expression."""
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}; m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks; k0 = [m @ q.co for q in keys[0].data]
    skin = of("_Face_00_SKIN"); low = min(k0[i].z for i in skin); eye = float(np.mean([k0[i].z for i in of("EyeIris")])); n = 0
    for i in skin:
        h = (k0[i].z - low) / (eye - low); line = float(np.interp(h, *JAW_LINE)) * HEADSIZE; a = abs(k0[i].x)
        if h < .30 or a <= line: continue
        t = step(.30, .40, h); n += 1
        for k in keys: q = m @ k.data[i].co; q.x = math.copysign(a + (line + (a - line) * .08 - a) * t, q.x); k.data[i].co = back @ q
        face.data.vertices[i].co = keys[0].data[i].co
    print("EARS laid back, %d corners" % n)
def fine_map(at, skin, iris, open_=.92, wide=1.19, tilt=-.10, iris_=(1.05, .85), round_=.22, brow=.0060, thin=.62, flat=.45, up=.0060, down=.0060, apart=.0021, lid=.0012):
    """The last corrections after the Design lead's comparison with the sheet (30 December 2026), on the face that card_face() has shaped; Tools/drafts can show it without Blender. Gives a function from places to places; metres of the grown face, she looks to -y.
    One smooth line from the temple to the chin: the lobes of the ears ended at the height of the mouth and stood out there as a step. Eyes taller and rounder (round_: more between the middle and the corners), a larger iris; brows lower, thinner and flatter. up, down: the eyes go up and the chin down by this, what lies between goes along: the face of the sheet is longer below the eyes, and that makes her look grown. apart: the eyes a little further apart; the outline is measured on the Design lead's target face (severine-face-target.png), a long oval."""
    at = np.asarray(at, float); ex, ez = float(np.abs(at[iris, 0]).mean()), float(at[iris, 2].mean()); low = float(at[skin, 2].min()); H = ez - low; ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
    line = lambda h: np.interp(h, (0, .1, .2, .3, .4, .5, .6, .7, .8, .9, 1.0), (.0118, .0330, .0519, .0650, .0735, .0797, .0843, .0880, .0912, .0942, .0965))
    def moved(p, eye=(), lines=()):
        p = np.array(p, float); x, y, z = p[:, 0].copy(), p[:, 1].copy(), p[:, 2].copy(); s = np.sign(x); a = np.abs(x); special = np.zeros(len(p), bool); special[list(lines)] = True; ball = np.zeros(len(p), bool); ball[list(eye)] = True
        dx, dz = a - ex, z - ez; t = ease(1.75, .85, np.hypot(dx / .032, dz / .026)) * ease(.0, -.035, y) * ease(.004, .016, a) * ~special
        more = round_ * np.where(dz > 0, 1, .2) * np.exp(-((np.abs(dx) - .014) / .007) ** 2); nx = np.where(ball, dx * iris_[0], dx * (1 + (wide - 1) * t)); nz = np.where(ball, dz * iris_[1] + lid * .3, dz * (1 + (open_ - 1 + more) * t) - lid * (dz > 0) * t + tilt * np.clip(dx, -.016, .026) * t); a2, z2 = ex + nx, ez + nz
        if special.any(): curve = np.polyfit(a[special], z[special], 2); on = np.polyval(curve, a); mid = float(np.polyval(curve, ex)); z2 = np.where(special, mid + (on - mid) * flat + (z - on) * thin - brow, z2); a2 = np.where(special, a, a2)
        h = (z - low) / H; edge = line(h) - .010 * ease(-.012, .008, y) * ease(1.0, .75, h); out = ~special & ~ball & (a2 > edge) & (h < 1.25); a2 = np.where(out, a2 + (edge + (a2 - edge) * .06 - a2) * ease(1.25, .95, h), a2)
        # the long oval of the target: the edge goes in to OVAL, the middle stays, the iris moves as a whole
        own = np.interp(h, (0, .1, .2, .3, .4, .5, .6, .7, .8, .9, 1.0, 1.25), (.0118, .0330, .0519, .0650, .0723, .0743, .0791, .0862, .0915, .0946, .0956, .0975)); want = np.interp(h, (0, .045, .09, .17, .247, .325, .40, .48, .64, .80, 1.0, 1.25, 1.6), (.0080, .0190, .0290, .0418, .0503, .0585, .0645, .0705, .0765, .0800, .0825, .0850, .0900))
        slim_ = lambda a_, own_, want_: a_ - (own_ - want_) * np.clip(a_ / own_, 0, 1.25) ** 4 + apart * np.exp(-((a_ - ex) / .030) ** 2) * ease(.004, .020, a_)
        a2 = np.where(ball, a2 + float(slim_(ex, .0956, .0825)) - ex, np.where(special, a2 + apart, slim_(a2, own, want) * (h < 1.6) + a2 * (h >= 1.6)))
        front = ease(.030, -.030, y); z2 = z2 + up * ease(2.1, 1.15, h) * ease(.0, 1.0, h) * np.maximum(front, ease(.70, 1.0, h) * front) - down * ease(1.0, .0, h) * front + np.where(special | ball, 0, np.minimum(16 * a2 ** 2, .0011) * ease(.05, .0, h) * front)          # the last term rounds the tip of the chin, which ended in a flat edge
        return np.stack([s * a2, y, z2], 1)
    return moved
def fine_normals(p, n, ez, low):
    """Even light on cheeks, mouth and chin, as on the target: the normals of the source made a pale patch on the chin and a shade under the mouth. The nearer to the chin, the more the light follows a plain oval."""
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1)); p, n = np.asarray(p, float), np.asarray(n, float); h = (p[:, 2] - low) / (ez - low)
    e = np.stack([p[:, 0] / .088 ** 2, (p[:, 1] - .02) / .125 ** 2, (p[:, 2] - ez - .01) / .180 ** 2], 1); e /= np.linalg.norm(e, axis=1, keepdims=True); w = (ease(1.35, .75, h) * ease(.02, -.02, p[:, 1]) * .94)[:, None] * (n[:, 1:2] < .3)
    o = n * (1 - w) + e * w; return o / (np.linalg.norm(o, axis=1, keepdims=True) + 1e-9)
def fine_face():
    of = lambda part: sorted({i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}); m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks
    mid = np.array([0, .02, 1.432]); grown = lambda k: mid + (np.array([m @ q.co for q in k.data]) - mid) / HEADSIZE; eye, lines = of("EyeIris") + of("EyeHighlight"), of("FaceBrow"); move = fine_map(grown(keys[0]), of("_Face_00_SKIN"), of("EyeIris"))
    for k in keys:
        for q, p in zip(k.data, mid + (move(grown(k), eye, lines) - mid) * HEADSIZE): q.co = back @ Vector(p)
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
    me = face.data; me.update(); at = grown(keys[0]); skin = set(of("_Face_00_SKIN")); mouth_ = set(of("FaceMouth")); turn_ = np.array(m.to_3x3().normalized()); n = np.array([tuple(q.vector) for q in me.corner_normals]) @ turn_.T; at_ = np.array([l.vertex_index for l in me.loops])
    new = fine_normals(at[at_], n, float(at[of("EyeIris"), 2].mean()), float(at[sorted(skin), 2].min())); use = np.array([i in skin and i not in mouth_ for i in at_]); new = np.where(use[:, None], new, n) @ turn_; me.normals_split_custom_set([tuple(q) for q in new])
def LAST(): card_face(open_=.72, wide=.92, tilt=.07, iris_=.95, brow=.0055, stern=.02, thick=1.0); ears_back(); fine_face()
save(lambda g: np.clip(np.where(g < .5, np.array([.34, .08, .07]) * (.4 + .6 * g / .5), np.array([.34, .08, .07]) + (g - .5) / .5 * np.array([.56, .38, .32])), 0, 1)); own_face()

def thickness():
    """For the Motion lead: how far the surface of the fight body lies from the line of a bone, middle/widest, in metres."""
    names = [g.name for g in simple.vertex_groups]; most = {}
    for v, p in zip(simple.data.vertices, seen(simple, True)):                 # as the fight draws it: the file keeps it in the pose of the grown body
        if v.groups: most.setdefault(names[max(v.groups, key=lambda g: g.weight).group], []).append(Vector(p))
    for a_, b_ in [(f"J_Bip_{k}_{p}", f"J_Bip_{k}_{q}") for k in "LR" for p, q in (("UpperLeg", "LowerLeg"), ("LowerLeg", "Foot"))]:
        a = SMALL[a_][0]; d = SMALL[b_][0] - a; far = [(t, (p - a - d * t).length) for p in most.get(a_, []) for t in [(p - a).dot(d) / d.dot(d)] if 0 <= t <= 1]
        if far: print("THICK", a_, "long %.3f" % d.length, " ".join("%.1f:%.3f/%.3f" % (t0, np.mean(q), max(q)) for t0 in (.1, .3, .5, .7, .9) for q in [[r for t, r in far if abs(t - t0) < .15]] if q))
    for n in ("Scabbard", "Katana"): q = [p for p in most.get(n, [])]; print("THICK", n, "joint %s" % [round(x, 3) for x in SMALL[n][0]], "farthest point %.3f" % max((p - SMALL[n][0]).length for p in q))
thickness()
