"""hero_rig.py: the finer bones of a hero (owner, 30 December 2026: about 400 a hero, and a more detailed face). Run by hero_base.py in the space of the builder.
Twist bones and joint helpers are moved by Assets/Game/Joints.cs, the face bones by Assets/Game/FaceRig.cs. The weights come from the body and face of each hero, so no builder has to name a place."""

# ---------------------------------------------------------------- twist: limb, the joint at its far end, where along it the bones stand, where the limb bone itself keeps all
TWIST = [("UpperArm", "LowerArm", (.25, .60), 1.0), ("LowerArm", "Hand", (.30, .55, .80), 0.0), ("UpperLeg", "LowerLeg", (.25, .60), 1.0), ("LowerLeg", "Foot", (.75,), .30)]
# joint helpers: name, parent, the joint it stands in, the side it sits on, how far it reaches, the most it takes
HELP = [("ElbowIn", "UpperArm", "LowerArm", (0, -1, 0), .050, .55), ("KneeFront", "UpperLeg", "LowerLeg", (0, -1, 0), .075, .55), ("Butt", None, "UpperLeg", (0, 1, -.3), .110, .45), ("HipFront", None, "UpperLeg", (0, -1, 0), .095, .45),
        ("Armpit", "Shoulder", "UpperArm", (0, 0, -1), .065, .45), ("Scapula", "Shoulder", "UpperArm", (0, 1, 0), .085, .40), ("Pec", "Shoulder", "UpperArm", (0, -1, 0), .085, .40), ("Wrist", "LowerArm", "Hand", (0, 0, 0), .032, .55)]

def rig_bones():
    """The twist bones and joint helpers, in edit mode, after the Fix_ bones of skeleton()."""
    for k in "LR":
        for limb, end, spots, _ in TWIST:
            a, z = bones[f"J_Bip_{k}_{limb}"], bones[f"J_Bip_{k}_{end}"]
            for i, t in enumerate(spots):
                b = bones.new(f"Twist_{k}_{limb}_{i}"); b.head = a.head.lerp(z.head, t); b.tail = b.head + (a.tail - a.head) * .3; b.roll = a.roll; b.parent = a
        for name, parent, at, _, _, _ in HELP:
            like = bones[f"J_Bip_{k}_{at}"]; b = bones.new(f"Fix_{k}_{name}"); b.head = like.head; b.tail = like.tail; b.roll = like.roll
            b.parent = bones[f"J_Bip_{k}_{parent}" if parent else "J_Bip_C_Hips"]

def top4(w):
    best = sorted(((v, n) for n, v in w.items() if v > .001), reverse=True)[:4]; total = sum(v for v, _ in best) or 1
    return {n: v / total for v, n in best}

def refine(p, w):
    """The weights of a corner at p (grown file), shared out with the finer bones."""
    out = dict(w); p = Vector(p)
    for k in "LR":
        for name, _, at, side, reach, most in HELP:
            joint = JOINT[f"J_Bip_{k}_{at}"]; d = p - joint; r = d.length / reach
            if r >= 1: continue
            near = {n: v for n, v in out.items() if k in n.split("_")[1:2] or n in ("J_Bip_C_Hips", "J_Bip_C_Chest", "J_Bip_C_UpperChest")}          # never the other leg or arm, nor cloth and hair
            have = sum(near.values())
            if have <= 0: continue
            facing = step(-.2, .8, d.normalized().dot(Vector(side).normalized())) if any(side) and d.length > 1e-6 else 1
            share = most * step(1, .25, r) * facing
            if share <= .001: continue
            for n, v in near.items(): out[n] = v * (1 - share)
            out[f"Fix_{k}_{name}"] = out.get(f"Fix_{k}_{name}", 0) + have * share
        for limb, end, spots, own in TWIST:
            base = f"J_Bip_{k}_{limb}"; v = out.get(base, 0)
            if v <= 0: continue
            a, z = JOINT[base], JOINT[f"J_Bip_{k}_{end}"]; t = (p - a).dot(z - a) / (z - a).length_squared
            knots = sorted([(x, f"Twist_{k}_{limb}_{i}") for i, x in enumerate(spots)] + [(own, base)])
            del out[base]
            for n, x in between([(n, x) for x, n in knots], t).items(): out[n] = out.get(n, 0) + v * x
    return top4(out)

def refine_mesh(one):
    """The same for a mesh that already has its weights."""
    names = [g.name for g in one.vertex_groups]; m = one.matrix_world
    for v in one.data.vertices:
        old = {names[g.group]: g.weight for g in v.groups}
        new = refine(m @ v.co, old)
        if set(new) == set(old): continue
        for n in old: one.vertex_groups[n].remove([v.index])
        for n, x in new.items(): (one.vertex_groups.get(n) or one.vertex_groups.new(name=n)).add([v.index], x, "REPLACE")

# ---------------------------------------------------------------- face. Its places are read from the expressions: what closes is a lid, what rises with surprise is a brow, what opens is the mouth.
def moved(key):
    keys = face.data.shape_keys.key_blocks; one = next(k for k in keys if k.name.endswith(key)); turn = face.matrix_world.to_3x3()
    return [turn @ (b.co - a.co) for a, b in zip(keys[0].data, one.data)]

def rig_face():
    """Face bones and their weights, on the finished face. Each takes its share from the head."""
    at = [face.matrix_world @ k.co for k in face.data.shape_keys.key_blocks[0].data]; n = len(at); masks = {}
    def strength(d): top = sorted(v.length for v in d)[int(n * .999)] or 1; return [min(1, v.length / top) for v in d]
    def bell(i, c, wide, high): p = at[i]; return math.exp(-((p.x - c[0]) / wide) ** 2 - ((p.z - c[1]) / high) ** 2) * step(.070, .020, p.y - front_)
    def thirds(name, idx, value):
        """Three bones along a brow or lid, from the nose outwards."""
        for s, k in ((1, "L"), (-1, "R")):
            mine = [i for i in idx if at[i].x * s > 0 and value[i] > .3]
            if not mine: raise SystemExit(f"FACE nothing found for {name} {k}")
            x0, x1 = min(abs(at[i].x) for i in mine), max(abs(at[i].x) for i in mine)
            for i in idx:
                if at[i].x * s <= 0 or value[i] <= .02: continue
                for part, v in between([(j, x0 + (x1 - x0) * (.12 + .38 * j)) for j in range(3)], abs(at[i].x)).items(): masks.setdefault(f"Face_{name}_{k}_{part}", {})[i] = value[i] * v
    brow, lid, mouth = moved("BRW_Surprised"), moved("EYE_Close"), moved("MTH_A")
    b_, l_, m_ = strength(brow), strength(lid), strength(mouth)
    lips = [i for i in range(n) if m_[i] > .45 and abs(at[i].x) < .04]
    mz = sum(at[i].z for i in lips) / len(lips); front_ = min(at[i].y for i in lips); half = sorted(abs(at[i].x) for i in lips)[int(len(lips) * .95)]
    lidded = [i for i in range(n) if l_[i] > .5]; ez = sum(at[i].z for i in lidded) / len(lidded); ex = sum(abs(at[i].x) for i in lidded) / len(lidded)
    thirds("Brow", range(n), [v * .85 for v in b_])
    thirds("LidUp", range(n), [v * .80 if lid[i].z < 0 else 0 for i, v in enumerate(l_)])
    rises = [max(0, d.z) if abs(at[i].z - ez) < .03 else 0 for i, d in enumerate(lid)]; top = sorted(rises)[int(n * .999)]
    if top < .0004:                                     # closing may leave the lower lid where it is: then the skin just below the eye
        rises = [bell(i, (ex if at[i].x > 0 else -ex, ez - .014), .018, .006) for i in range(n)]; top = 1
    thirds("LidLow", range(n), [min(1, v / top) * .70 for v in rises])
    low = [m_[i] > .05 and mouth[i].z < 0 and at[i].z < mz + .004 for i in range(n)]
    for i in range(n):
        p = at[i]
        for part, x in (("L", half * .5), ("C", 0), ("R", -half * .5)):
            v = bell(i, (x, mz), half * .45, .0075) * .75
            if v > .02: masks.setdefault(f"Face_Lip{'Low' if low[i] else 'Up'}_{part}", {})[i] = v
        for s, k in ((1, "L"), (-1, "R")):
            for name, c, wide, high, most in ((f"Face_Corner_{k}", (s * half, mz), .0075, .0070, .70), (f"Face_Cheek_{k}_0", (s * half * 1.9, mz + (ez - mz) * .42), .019, .016, .60),
                                              (f"Face_Cheek_{k}_1", (s * ex * 1.45, mz + (ez - mz) * .68), .018, .014, .55), (f"Face_Nose_{k}", (s * .008, mz + (ez - mz) * .36), .0065, .0065, .55)):
                v = bell(i, c, wide, high) * most
                if v > .02 and p.x * s > 0: masks.setdefault(name, {})[i] = v
        jaw = step(mz + .001, mz - .010, p.z) if not low[i] else 1
        v = jaw * step(.075, .020, p.y - front_) * step(.068, .030, abs(p.x)) * step(mz - .075, mz - .050, p.z)
        if v > .02: masks.setdefault("Face_Jaw", {})[i] = v
    # where the bones stand: the middle of what they move; the jaw turns on a hinge below the ears
    place_at = {name: sum((at[i] * v for i, v in w.items()), Vector()) / sum(w.values()) for name, w in masks.items()}
    place_at["Face_Jaw"] = Vector((0, front_ + .072, mz + .026))
    bpy.ops.object.select_all(action="DESELECT"); rig.select_set(True); bpy.context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode="EDIT"); back_ = rig.matrix_world.inverted(); edit = rig.data.edit_bones
    order = sorted(place_at, key=lambda k: k != "Face_Jaw")
    for name in order:
        b = edit.new(name); b.head = back_ @ place_at[name]; b.tail = back_ @ (place_at[name] + Vector((0, -.012, 0)))
        b.parent = edit["Face_Jaw" if name.startswith("Face_LipLow") else "J_Bip_C_Head"]
    bpy.ops.object.mode_set(mode="OBJECT")
    head = "J_Bip_C_Head"; place, size = SMALL[head]
    for name in order: JOINT[name] = place_at[name].copy(); SMALL[name] = (place + (place_at[name] - JOINT[head]) * size, size)
    names = [g.name for g in face.vertex_groups]; taken = {}
    for name, w in masks.items():
        for i, v in w.items(): taken.setdefault(i, {})[name] = v
    for i, mine in taken.items():
        old = {names[g.group]: g.weight for g in face.data.vertices[i].groups}; free = old.get(head, 0)
        if free <= 0: continue
        # the finer a part, the more it counts: what is left of the jaw lies under lips and corners
        jaw = mine.pop("Face_Jaw", 0); total = sum(mine.values())
        if total > 1: mine = {k: v / total for k, v in mine.items()}; total = 1
        if jaw: mine["Face_Jaw"] = jaw * (1 - total); total += jaw * (1 - total)
        new = dict(old); new[head] = free * (1 - total)
        for k, v in mine.items(): new[k] = new.get(k, 0) + free * v
        new = top4(new)
        for k in old: face.vertex_groups[k].remove([i])
        for k, v in new.items(): (face.vertex_groups.get(k) or face.vertex_groups.new(name=k)).add([i], v, "REPLACE")
    print("FACE", len(place_at), "bones, mouth", round(mz, 4), "half", round(half, 4), "eyes", round(ex, 4), round(ez, 4), "corners moved", {k: sum(1 for v in w.values() if v > .3) for k, w in sorted(masks.items())})
    print("BONES", len(rig.data.bones))
