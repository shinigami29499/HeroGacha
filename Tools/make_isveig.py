"""Builds Isveig, the horned ice warrior with the twin chained ice axes, on the skeleton, face, hands and legs of our own VRoid hero.
blender -b --factory-startup -P Tools/make_isveig.py -- hero.vrm <out folder> <folder for pictures or ->
Her look is the owner's sheet of 1 January 2027 (work/isveig-owner-2027-01-01: sheet.webp 1344 x 756, card.webp). One pixel of the front view is .0028 m of the grown body (chin at row 200, floor at row 714), .0025 m of the fight body. The axes are drawn enlarged on the sheet: one point of them is .0018 m of the grown body (PX below).
Common parts: hero_base.py, hero_face.py, hero_dress.py; clothes, hair, horns, tail and axes: isveig_parts.py; pictures: hero_view.py, show_form.py.
Bones (the ones of the old model stay, the Motion lead's moves and the code of the axes use them): Drake_0..8 the dragon tail (not "tail", Sway.cs takes that word for hair), Hair_tail_L/R_0..7 the two long white locks before her shoulders, Axe_R/L in the fists, Chain_R/L_0..5 behind the shafts, Charm_0..2 the chain that hangs from her belt.
New: Cloth_Apron_0..6_0..8 the front panel and Cloth_Train_0..6_0..8 the rear one (like Suyin's, the names Cloth.cs knows), Hair_mane0..8_0..6 the long white hair behind her, Hair_lock_* the locks of the black bob.
Metres, Z up, she looks to -Y, her left is +X."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Isveig"; FORM = 2
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours: plain, shade, light; read from the sheet
SHADED = dict(skin=("fae5d9", "dda99f", "fff1e8"), hair=("3a3340", "1e1a24", "5e5565"), deep=("221e2a", "100e15", "3c3646"), white=("eeeef4", "aeb0c8", "ffffff"), tip=("bfe0f2", "7fb3d8", "e6f6ff"),
              navy=("2a2f50", "151830", "4a5380"), silver=("b9bdc9", "6d7384", "eef1f7"), iron=("4b4d5b", "24252f", "7c7f90"), band=("eee3d8", "b0a393", "fffaf0"), tattoo=("3d2340", "1e1022", "5e3a60"),
              horn=("2a2b36", "121319", "4f8fa0"), ice=("7bd3ee", "3892c2", "dcf8ff"), frost=("c6f3fb", "7cd3ec", "ffffff"), haft=("49b9e8", "2279b0", "9fe2f8"), blade=("454a63", "262a3b", "7a809c"), gold=("b9a37e", "7d6a4c", "e0cfa8"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])

# ---------------------------------------------------------------- the sheet: pixels to metres of the grown body (the fight body is .89 of it)
PXM = .0028
FX = lambda px: (px - 163) * PXM                        # the front view: to her left is positive
ZR = lambda row: (714 - row) * PXM                      # height

# ---------------------------------------------------------------- trunk: height, front, back, half width
TRUNK = [(.80, -.090, .094, .148), (.86, -.102, .106, .147), (.92, -.103, .102, .146), (.98, -.099, .073, .131), (1.02, -.094, .054, .111), (1.045, -.092, .045, .097), (1.07, -.092, .043, .092),
         (1.12, -.101, .049, .101), (1.17, -.116, .062, .113), (1.22, -.129, .073, .120), (1.255, -.122, .079, .119), (1.30, -.094, .081, .112), (1.335, -.056, .079, .099), (1.365, -.026, .076, .073), (1.40, -.018, .070, .056)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .88
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0): w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; return around(z, math.copysign(math.asin(min(1, abs(x) / w) ** (1 / .88)), x), off)

# ---------------------------------------------------------------- the two panels of the dress (front and back), hanging from the belt: the way they lie, in the grown body
PANEL_TOP, PANEL_HEM = .995, .437
PCH, PROWS = 7, 9                                                                    # chains and pieces of each panel (the names Cloth.cs knows: Apron before, Train behind)
def front_panel(u, v, off=0):
    """u from her right edge (0) to her left (1), v from the belt (0) to the hem (1)."""
    x = (u - .5) * 2; half = float(np.interp(v, [0, .2, .6, 1], [.086, .092, .100, .106])); z = PANEL_TOP + (PANEL_HEM - PANEL_TOP) * v
    y = -float(np.interp(v, [0, .12, .35, .6, .8, 1], [.128, .128, .122, .118, .118, .122])) - off
    return Vector((.012 + x * half, y - .006 * math.sin(math.pi * x) * v, z))
def back_panel(u, v, off=0):
    x = (u - .5) * 2; half = float(np.interp(v, [0, .2, .6, 1], [.090, .094, .100, .106])); z = PANEL_TOP + (PANEL_HEM - PANEL_TOP) * v
    y = float(np.interp(v, [0, .12, .35, .6, .8, 1], [.122, .122, .126, .130, .134, .140])) + off
    return Vector((x * half, y + .006 * math.sin(math.pi * x) * v, z))

# ---------------------------------------------------------------- hair: the black bob on the head; long white hair behind (nine chains) and two long locks before her shoulders
PARTING = 0; FRINGE = (-24, 10, -56, 48)
KNOTS = {s: Vector((s * .074, .110, 1.405)) for s in (1, -1)}                        # where the strands of the bob end at the nape
MCH, MROWS = 9, 7
MANE_TH = deg(112)                                                                   # the long hair reaches round the back to here from the back, each way
def mane_hem(th): return float(np.interp(abs(th), [0, deg(14), deg(30), deg(52), deg(80), deg(112)], [.98, .88, .68, .60, .62, .70]))
def mane_pt(u, v, off=0):
    """The long hair behind: u across (0 to 1, from her right to her left), v from the crown down to the hem. Round the neck at the top, over the back, falling wide over the hips."""
    th = MANE_TH * (2 * u - 1); hem = mane_hem(th) + .012 * math.sin(7.0 * th + 1.0) - .050 * (1 - abs(((u * 17) % 1) - .5) * 2) ** 1.5; z = 1.47 + (hem - 1.47) * v
    w = float(np.interp(z, [.55, .80, 1.0, 1.15, 1.30, 1.38, 1.47], [.205, .185, .165, .150, .140, .112, .104])) + off
    d = float(np.interp(z, [.55, .80, 1.0, 1.15, 1.30, 1.38, 1.47], [.150, .140, .130, .128, .132, .135, .118])) + off
    s, c = math.sin(th), math.cos(th); return Vector((s * w, .030 + c * d, z))
LONG = {s: [skull(s * deg(88), deg(18), -.004), skull(s * deg(92), deg(4), .008), Vector((s * .120, -.050, 1.470)), Vector((s * .128, -.090, 1.380)), Vector((s * .146, -.112, 1.270)), Vector((s * .156, -.120, 1.150)),
            Vector((s * .166, -.108, 1.010)), Vector((s * .180, -.078, .860)), Vector((s * .196, -.052, .730))] for s in (1, -1)}
LOCKS = {f"Hair_lock_front{i}": [skull(deg(az * t), deg(66 - 56 * t), .008) for t in (.05, .5, 1)] for i, az in enumerate(FRINGE)}
SIDE = {}
for s, k in ((1, "L"), (-1, "R")):
    SIDE[k] = [skull(s * deg(60), deg(48), -.008), skull(s * deg(73), deg(22), .012), Vector((s * .116, -.060, 1.552)), Vector((s * .1150, -.070, 1.500)), Vector((s * .1060, -.080, 1.450)), Vector((s * .0780, -.088, 1.414))]
    LOCKS[f"Hair_lock_long{k}"] = [SIDE[k][1], SIDE[k][2], SIDE[k][3], SIDE[k][4], SIDE[k][5]]
# the back of the bob: layered short locks round the nape, to the jaw
for s, k in ((1, "L"), (-1, "R")):
    for j, az in enumerate((100, 124, 148, 172)):
        p2 = skull(s * deg(az), deg(-34), .020); LOCKS[f"Hair_lock_nape{k}{j}"] = [skull(s * deg(az), deg(42), .004), skull(s * deg(az), deg(4), .012), p2, p2 + Vector((-s * .010, .004, -.040)), p2 + Vector((-s * .022, .006, -.082))]
DRAKE = [Vector(p) for p in ((0, .090, .990), (.002, .150, .962), (.008, .210, .905), (.022, .258, .820), (.044, .292, .716), (.072, .322, .606), (.108, .350, .500), (.146, .382, .404), (.182, .424, .326), (.216, .470, .276))]
GRIP = {s: Vector((s * .668, -.004, 1.296)) for s in (1, -1)}                       # in the closed fist: the shaft runs across the palm, forward (-Y); the edge looks down
PX = .0018                                               # one point of the enlarged sheet of the axes in metres of the grown body (the bone of the hand makes .9 of it in the fight)
FIST = 150                                               # so many points of the sheet from the middle of the head back to the fist
RING_ = (FIST - 222) * PX                                # the ring under the pommel, seen from the fist: negative is behind it
CHAINLONG = .300
CHAIN = {s: [GRIP[s] + Vector((0, -RING_ + .020 + CHAINLONG * t, 0)) for t in np.linspace(0, 1, 7)] for s in (1, -1)}
CHARM = [around(.975, deg(50), .026), around(.900, deg(50), .034), around(.820, deg(50), .040)]
def grow():
    for c, u in enumerate(np.linspace(0, 1, PCH)):
        chain_at(f"Cloth_Apron_{c}", "J_Bip_C_Hips", [front_panel(u, (r + .15) / PROWS) for r in range(PROWS)]); chain_at(f"Cloth_Train_{c}", "J_Bip_C_Hips", [back_panel(u, (r + .15) / PROWS) for r in range(PROWS)])
    for c in range(MCH): chain_at(f"Hair_mane{c}", "J_Bip_C_Head", [mane_pt(c / (MCH - 1), (r + .12) / MROWS) for r in range(MROWS)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    chain("Drake", "J_Bip_C_Hips", DRAKE); chain("Charm", "J_Bip_C_Hips", CHARM)
    for s, k in ((1, "L"), (-1, "R")): chain(f"Hair_tail_{k}", "J_Bip_C_Head", LONG[s]); single(f"Axe_{k}", f"J_Bip_{k}_Hand", GRIP[s], (0, -.1, 0)); chain(f"Chain_{k}", f"Axe_{k}", CHAIN[s])
ARM_OLD = ARM; ARM = 1.01; K_ = ARM / ARM_OLD                                          # the arms of the source are 15 per cent longer than the sheet's: shorter, about the shoulder joint
def O_(x): return .105 + (x - .105) / K_ if x > .105 else x                              # a place of the arm now, in the measure the old tables use
skeleton(grow)
for v in body.data.vertices:
    p = mw @ v.co
    if p.z > 1.20 and abs(p.x) > .105: p = Vector((math.copysign(.105 + (abs(p.x) - .105) * K_, p.x), .022 + (p.y - .022) * K_, 1.331 + (p.z - 1.331) * K_)); v.co = mw.inverted() @ p

# trained legs, a little less than Lin's
for i, z in enumerate(heights): more = .0045 * math.exp(-((z - .62) / .085) ** 2) + .0040 * math.exp(-((z - .325) / .055) ** 2); table[i, 2] += more; table[i, 3] += more * 1.15
# her forearms and wrists as they are in the source: middle and half size at every length
bare = {i for p in body.data.polygons if "Body_00_SKIN" in body.data.materials[p.material_index].name for i in p.vertices}          # skin alone: the source wears wide sleeves
hand_ = np.array([tuple(mw @ body.data.vertices[i].co) for i in sorted(bare)]); hand_ = hand_[(hand_[:, 0] > .30) & (hand_[:, 0] < .56)]; WRISTX = np.linspace(.40, .57, 12); XN_ = lambda x: .105 + (x - .105) * K_
WRIST = np.array([[(q.max(0)[k] + q.min(0)[k]) / 2 for k in (1, 2)] + [(q.max(0)[k] - q.min(0)[k]) / 2 for k in (1, 2)] for x in WRISTX for q in [hand_[np.abs(hand_[:, 0] - XN_(x)) < .014]]]); print("WRIST", WRIST.round(4).tolist())

slim(.020, .070); large_eyes(1.12, .0010, 1.10, 1.08); lift_brows(.0030, .02)
parts("isveig_parts.py")
def kept(c, name):
    """Of the old body only neck, hands, bare legs and feet and the scalp stay."""
    if "HairBack" in name: return ("HAIR", "hair") if c.z > 1.478 and c.y > .02 else None
    if "Body_00_SKIN" not in name: return None
    if abs(c.x) > .49 or c.z > 1.352 and abs(c.x) < (.058 if c.z < 1.385 else .075): return "SKIN", "skin"
    if c.z < .815 and abs(c.x) < .3: return "SKIN", "skin"
SIZES |= {"Hair_tail_L_0": .90, "Hair_tail_R_0": .90}                                 # Builds.cs, "hair"
cut(kept); fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.74, .74, .90); SHADES["HAIR"] = (.77, .79, .88)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(.0040, .0018)
# the round jaw the owner drew for Lin; calm level eyes, lower than those of the source, brows thin and nearly straight
JAW_LINE = (JAW_LINE[0], (.0145, .0245, .0355, .0565, .0705, .0775, .0820, .0868, .0898, .095, .097))          # fuller below than Lin's: with her narrow side locks the same jaw read as a V (Design lead)
FINE = dict(open_=.98, wide=1.18, tilt=-.10, iris_=(1.10, .99), round_=.16, up=.0050, down=.0070, brow=.0040, oval=(OVAL[0], (.0105, .0235, .0330, .0440, .0502, .0578, .0650, .0718, .0810, .0845, .0865, .0885, .0920)))          # grown up, measured on the Design lead's target face (isveig-face-target.png, 30 December 2026)
def LAST(): card_face(open_=.84, wide=.93, tilt=.05, iris_=.98, brow=.0050, stern=-.04, thick=1.0); fine_face(**FINE)
save(lambda g: np.clip(np.where(g < .5, np.array([.40, .06, .36]) * (.4 + .6 * g / .5), np.array([.40, .06, .36]) + (g - .5) / .5 * np.array([.50, .50, .50])), 0, 1)); own_face()
def loose_link():
    """Link.fbx: one link of the chain by itself, along Y, its middle at the origin; for the long chain of a throw."""
    v = []; n, m = 14, 6; P_ = [Vector((math.sin(a) * .0150, math.cos(a) * .0150 + math.copysign(.0140, math.cos(a)) * min(1, abs(math.cos(a)) * 3), 0)) for a in np.linspace(0, math.tau, n, False)]
    for i in range(n): d = (P_[(i + 1) % n] - P_[i - 1]).normalized(); o_ = d.cross(Vector((0, 0, 1))); v += [P_[i] + o_ * math.cos(g) * .0052 + Vector((0, 0, math.sin(g) * .0052)) for g in np.linspace(0, math.tau, m, False)]
    me = bpy.data.meshes.new("Link"); me.from_pydata(v, [], [(i * m + j, i * m + (j + 1) % m, (i + 1) % n * m + (j + 1) % m, (i + 1) % n * m + j) for i in range(n) for j in range(m)]); mat = bpy.data.materials.new("N00_Isveig_Link"); mat.diffuse_color = (*rgb(SHADED["ice"][0]), 1); me.materials.append(mat)
    import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); print("LINK open edges", sum(len(e.link_faces) != 2 for e in bm.edges)); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    o = bpy.data.objects.new("Link", me); bpy.context.scene.collection.objects.link(o); bpy.ops.object.select_all(action="DESELECT"); o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, "Link.fbx"), use_selection=True, object_types={"MESH"}, bake_anim=False, use_mesh_modifiers=False, path_mode="STRIP", apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False); bpy.data.objects.remove(o)
loose_link()
def thickness():
    """For the Motion lead: how far the surface of the fight body lies from the line of a bone, middle and widest, in metres."""
    names = [g.name for g in simple.vertex_groups]; most = {}
    for v, p in zip(simple.data.vertices, seen(simple, True)):                 # as the fight draws it: the file keeps it in the pose of the grown body
        if v.groups: g = max(v.groups, key=lambda g: g.weight); most.setdefault(names[g.group], []).append(Vector(p))
    for n in [f"J_Bip_{k}_{p}" for k in "LR" for p in ("UpperLeg", "LowerLeg")] + [f"Drake_{i}" for i in range(9)]:
        to = {"UpperLeg": n.replace("Upper", "Lower"), "LowerLeg": n.replace("LowerLeg", "Foot")}.get(n[8:]) or (f"Drake_{int(n[-1]) + 1}" if n != "Drake_8" else "Drake_end"); a = SMALL[n][0]; d = SMALL[to][0] - a; far = []
        for p in most.get(n, []):
            t = (p - a).dot(d) / d.dot(d)
            if 0 <= t <= 1: far.append((t, (p - a - d * t).length))
        if far: print("THICK", n, "long %.3f" % d.length, " ".join("%.1f:%.3f/%.3f" % (t0, np.mean([r for t, r in far if abs(t - t0) < .15]), max(r for t, r in far if abs(t - t0) < .15)) for t0 in (.1, .3, .5, .7, .9) if any(abs(t - t0) < .15 for t, r in far)))
thickness()
