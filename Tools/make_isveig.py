"""Builds Isveig, the warrior with the twin chained ice axes, on the skeleton, face, hands and legs of our own VRoid hero.
blender -b --factory-startup -P Tools/make_isveig.py -- hero.vrm <out folder> <folder for pictures or ->
Her look is the owner's sheet of 30 December 2026: Design/ref/frost-warrior-body.webp and frost-warrior-axes.webp (Teams/confirmed/frost-warrior.md). Two quieter cuts than there: the opening over the chest is small and high, the shorts reach the waist.
Common parts: hero_base.py, hero_face.py, hero_dress.py; clothes, hair, horns, tail and axes: isveig_parts.py; pictures: hero_view.py, show_form.py.
Bones (settled with the Motion lead): Drake_0..8 the dragon tail (not "tail", Sway.cs takes that word for hair), Hair_tail_L/R_0..6 the two long locks, Cloth_Skirt_0..4_0..3 the cloth at her right hip, Axe_R/L in the fists, Chain_R/L_0..5 behind the shafts, Charm_0..1 the crystal at her left hip.
Metres, Z up, she looks to -Y, her left is +X."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__)); MARK = "Isveig"; FORM = 2
if sys.argv[sys.argv.index("--") + 3:][:1] == ["-"]: sys.argv[sys.argv.index("--") + 3] = ""
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
if len(args) < 3 or not args[2]: review = None
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))

# ---------------------------------------------------------------- colours: plain, shade, light; read from the sheet
SHADED = dict(skin=("fae5d9", "dda99f", "fff1e8"), hair=("dfdfe6", "a2a2b7", "fdfdff"), deep=("bebecb", "86859d", "dddde7"), blue=("8dbfe0", "5480b0", "c0e4f6"),
              trim=("2b313c", "161a22", "535c6b"), legging=("3b3e4d", "20212c", "646879"), sash=("50647f", "2f3d56", "7d94af"), line=("9db3c5", "6f869b", "d3e2ec"),
              boot=("2e2f3a", "17181f", "585b69"), horn=("17605f", "0a3138", "4aa197"), scale=("38494b", "1c282c", "647b7a"), steel=("a2a7b2", "555a68", "edeff4"),
              ice=("7bd3ee", "3892c2", "dcf8ff"), frost=("c6f3fb", "7cd3ec", "ffffff"), band=("ded7ca", "9c9184", "fbf8f0"), haft=("3c7f9f", "1b4461", "7ccbe2"))
COLOURS = {n: c[0] for n, c in SHADED.items()}; NAMES = list(COLOURS)
rgb = lambda c: np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
def tones(name, base): return tuple(rgb(c) for c in SHADED[name][1:])

# ---------------------------------------------------------------- trunk: height, front, back, half width
TRUNK = [(.80, -.090, .094, .148), (.86, -.102, .106, .147), (.92, -.103, .102, .146), (.98, -.099, .073, .131), (1.02, -.094, .054, .111), (1.045, -.092, .045, .097), (1.07, -.092, .043, .092),
         (1.12, -.101, .049, .101), (1.17, -.116, .062, .113), (1.22, -.129, .073, .120), (1.255, -.122, .079, .119), (1.30, -.094, .081, .112), (1.335, -.056, .079, .099), (1.365, -.026, .076, .073), (1.40, -.018, .070, .056)]
Z = [r[0] for r in TRUNK]
def around(z, a, off=0):
    """Point of the trunk at height z; a = 0 is the front, positive angles go to her left."""
    f, b, w = (float(np.interp(z, Z, [r[k] for r in TRUNK])) for k in (1, 2, 3)); mid, deep = (f + b) / 2, (b - f) / 2; s, c = math.sin(a), math.cos(a); e = .88
    return Vector((math.copysign(abs(s) ** e, s) * (w + off), mid - math.copysign(abs(c) ** e, c) * (deep + off), z))
def front(x, z, off=0): w = float(np.interp(z, Z, [r[3] for r in TRUNK])) + off; return around(z, math.copysign(math.asin(min(1, abs(x) / w) ** (1 / .88)), x), off)

# ---------------------------------------------------------------- the cloth that hangs from her right hip, open all the way round the other side
SASHTOP = .930; HEM = ((0, .15, .30, .50, .62, 1), (.40, .30, .33, .44, .50, .53))
def sash(u, v, off=0):
    """u from the front of her right hip (0) round the side to the edge beside the tail (1), v from the hip to the hem, which falls in two points."""
    low = float(np.interp(u, *HEM)); z = SASHTOP + (low - SASHTOP) * v; a = -deg(58 + 98 * u); s, c = math.sin(a), math.cos(a); top = around(SASHTOP, a, .006); deep = min(1, (SASHTOP - z) / .55)
    p = top.lerp(Vector((s * .255, .020 - c * .235, z)), .92 * deep ** 1.25); p.z = z; fold = .013 * min(1, 1.6 * v) * math.cos(4.5 * math.tau * u + .6)
    return p + Vector((s, -c, 0)) * (off + fold + .010 * math.sin(math.pi * min(1, v)))
SASHU = np.linspace(.04, .96, 5)

# ---------------------------------------------------------------- hair, tail, axes: where the chains run
PARTING = 0; FRINGE = (-24, 10, -56, 48)
KNOTS = {s: Vector((s * .036, .096, 1.420)) for s in (1, -1)}
LONG = {s: [KNOTS[s] + Vector((s * x, y, z)) for x, y, z in ((0, 0, 0), (.026, .046, -.100), (.062, .088, -.220), (.106, .124, -.345), (.150, .152, -.465), (.186, .170, -.575), (.198, .176, -.665), (.178, .176, -.735))] for s in (1, -1)}
LOCKS = {f"Hair_lock_front{i}": [skull(deg(az * t), deg(66 - 56 * t), .008) for t in (.05, .5, 1)] for i, az in enumerate(FRINGE)}
SIDE = {}
for s, k in ((1, "L"), (-1, "R")):
    SIDE[k] = [skull(s * deg(60), deg(48), -.008), skull(s * deg(73), deg(22), .012), Vector((s * .116, -.060, 1.552)), Vector((s * .1150, -.070, 1.500)), Vector((s * .1060, -.080, 1.450)), Vector((s * .0780, -.088, 1.414))]          # beside the cheeks, the end turns in under the jaw, as on the target
    LOCKS[f"Hair_lock_long{k}"] = [SIDE[k][1], SIDE[k][2], SIDE[k][3], SIDE[k][4], SIDE[k][5]]
    LOCKS[f"Hair_lock_bow{k}"] = [KNOTS[s] + Vector((s * x, y, z)) for x, y, z in ((.006, .016, 0), (.050, .046, -.040), (.082, .070, -.105))]
CURL = [Vector(p) for p in ((.004, .004, 1.712), (-.016, -.004, 1.748), (-.014, -.004, 1.784), (.014, .006, 1.806), (.052, .020, 1.806))]
LOCKS["Hair_lock_curl"] = [CURL[0], CURL[2], CURL[4]]
DRAKE = [Vector(p) for p in ((0, .060, .958), (.002, .128, .944), (.008, .196, .892), (.022, .250, .806), (.044, .288, .704), (.072, .318, .598), (.108, .346, .494), (.146, .378, .398), (.180, .420, .322), (.214, .470, .276))]
GRIP = {s: Vector((s * .668, -.004, 1.296)) for s in (1, -1)}                       # in the closed fist: the shaft runs across the palm, forward (-Y); the edge looks down
PX = .00165                                              # one point of the enlarged sheet of the axes in metres: .76 m from the point to the pommel
FIST = 250                                               # so many points of the sheet from the middle of the head back to the fist
RING_ = (FIST - 370) * PX                                # the ring, seen from the fist: negative is behind it
CHAINLONG = .330
CHAIN = {s: [GRIP[s] + Vector((0, -RING_ + .030 + CHAINLONG * t, 0)) for t in np.linspace(0, 1, 7)] for s in (1, -1)}
CHARM = [Vector((.150, -.020, .972)), Vector((.160, -.022, .905)), Vector((.164, -.022, .770))]
def grow():
    for c, u in enumerate(SASHU): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [sash(u, .08 + .92 * r / 3) for r in range(4)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    chain("Drake", "J_Bip_C_Hips", DRAKE); chain("Charm", "J_Bip_C_Hips", CHARM)
    for s, k in ((1, "L"), (-1, "R")): chain(f"Hair_tail_{k}", "J_Bip_C_Head", LONG[s]); single(f"Axe_{k}", f"J_Bip_{k}_Hand", GRIP[s], (0, -.1, 0)); chain(f"Chain_{k}", f"Axe_{k}", CHAIN[s])
skeleton(grow)

# trained legs, a little less than Lin's
for i, z in enumerate(heights): more = .0045 * math.exp(-((z - .62) / .085) ** 2) + .0040 * math.exp(-((z - .325) / .055) ** 2); table[i, 2] += more; table[i, 3] += more * 1.15
# her forearms and wrists as they are in the source: middle and half size at every length
bare = {i for p in body.data.polygons if "Body_00_SKIN" in body.data.materials[p.material_index].name for i in p.vertices}          # skin alone: the source wears wide sleeves
hand_ = np.array([tuple(mw @ body.data.vertices[i].co) for i in sorted(bare)]); hand_ = hand_[(hand_[:, 0] > .36) & (hand_[:, 0] < .60)]; WRISTX = np.linspace(.40, .57, 12)
WRIST = np.array([[(q.max(0)[k] + q.min(0)[k]) / 2 for k in (1, 2)] + [(q.max(0)[k] - q.min(0)[k]) / 2 for k in (1, 2)] for x in WRISTX for q in [hand_[np.abs(hand_[:, 0] - x) < .016]]]); print("WRIST", WRIST.round(4).tolist())

slim(.020, .070); large_eyes(1.12, .0010, 1.10, 1.08); lift_brows(.0030, .02)
parts("isveig_parts.py")
def kept(c, name):
    """Of the old body only neck, hands, legs down into the boots and the scalp stay."""
    if "HairBack" in name: return ("HAIR", "hair") if c.z > 1.478 and c.y > .02 else None
    if "Body_00_SKIN" not in name: return None
    if abs(c.x) > .545 or c.z > 1.352 and abs(c.x) < (.058 if c.z < 1.385 else .075): return "SKIN", "skin"
    if .30 < c.z < .815 and abs(c.x) < .3: return ("SKIN", "skin") if c.x > 0 and c.z < .775 else ("CLOTH", "legging")
SIZES |= {"Hair_tail_L_0": .90, "Hair_tail_R_0": .90}                                 # Builds.cs, "hair"
cut(kept); fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.70, .73, .87); SHADES["HAIR"] = (.77, .79, .88)                     # white hair needs a cool shade
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(.0040, .0018)
# the round jaw the owner drew for Lin; calm level eyes, lower than those of the source, brows thin and nearly straight
JAW_LINE = (JAW_LINE[0], (.0145, .0245, .0355, .0565, .0705, .0775, .0820, .0868, .0898, .095, .097))          # fuller below than Lin's: with her narrow side locks the same jaw read as a V (Design lead)
FINE = dict(open_=.98, wide=1.18, tilt=-.10, iris_=(1.10, .99), round_=.16, up=.0050, down=.0070, brow=.0040, oval=(OVAL[0], (.0105, .0235, .0330, .0440, .0502, .0578, .0650, .0718, .0810, .0845, .0865, .0885, .0920)))          # grown up, measured on the Design lead's target face (isveig-face-target.png, 30 December 2026)
def LAST(): card_face(open_=.84, wide=.93, tilt=.05, iris_=.98, brow=.0050, stern=-.04, thick=1.0); fine_face(**FINE)
save(lambda g: np.clip(np.where(g < .5, np.array([.04, .34, .30]) * (.4 + .6 * g / .5), np.array([.04, .34, .30]) + (g - .5) / .5 * np.array([.45, .60, .50])), 0, 1)); own_face()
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
