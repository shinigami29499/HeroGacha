"""hero_face.py: bones, changes of the face and poses for pictures that Lielle and the sisters share. Run after hero_base.py in the space of the builder."""
def single(name, parent, at, way):
    b = bones.new(name); b.head = back @ Vector(at); b.tail = back @ (Vector(at) + Vector(way)); b.parent = bones[parent]
def chain_at(name, parent, points):
    """A chain for Assets/Game/Cloth.cs: one bone in every point, the last one carries nothing."""
    up = parent
    for i, p in enumerate(points):
        way = points[i + 1] - p if i + 1 < len(points) else (p - points[i - 1]) * .3
        b = bones.new(f"{name}_{i}"); b.head = back @ p; b.tail = back @ (p + way); b.parent = bones[up]; up = b.name
def slim(cheek=.045, jaw=.125):
    """Her own face: not the round one of the others but narrow towards a small chin, as on the card. In the face and in every expression."""
    m, back = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; at = [m @ k.co for k in keys[0].data]
    for i, p in enumerate(at):
        ear = step(-.025, .025, p.y) * step(.078, .104, abs(p.x)); t = step(1.520, 1.440, p.z) * (1 - ear); d = back @ Vector((-p.x * (cheek * step(1.560, 1.500, p.z) * (1 - ear) + jaw * t), .004 * t * step(.03, .0, p.y), 0))
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
def large_eyes(grow=1.15, nearer=.0030, tall=None, iris_=1):
    """Eyes a little larger and closer together (design lead, 29 December 2026, after her face cards). Whites, iris, lids, lashes and the skin round them slide along the curve of the face, in the face and in every expression. tall: the height by itself, for calmer eyes; the iris stays round. iris_: the iris by itself, so that less white shows round it."""
    tall = tall or grow; m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks; at = [m @ k.co for k in keys[0].data]
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}
    ring_ = [at[i] for i in of("EyeIris")]; ex, ez = float(np.mean([abs(p.x) for p in ring_])), float(np.mean([p.z for p in ring_]))
    near = [at[i] for i in of("_Face_00_SKIN") if abs(abs(at[i].x) - ex) < .045 and abs(at[i].z - ez) < .040 and at[i].y < -.02]; form = lambda x, z: [1, x * x, z, z * z, x * x * z, x ** 4]
    fit = np.linalg.lstsq(np.array([form(p.x, p.z - ez) for p in near]), np.array([p.y for p in near]), rcond=None)[0]; deep = lambda x, z: float(np.dot(fit, form(x, z - ez)))
    iris = of("EyeIris")
    def moved(p, wide=grow):
        dx, dz = abs(p.x) - ex, p.z - ez; t = step(1.75, .85, math.hypot(dx / .030, dz / .026)) * step(.0, -.035, p.y) * step(.004, .016, abs(p.x))
        if t <= 0: return p
        x, z = math.copysign(ex + dx * (1 + (wide - 1) * t) - nearer * t, p.x), ez + dz * (1 + (tall - 1) * t); return Vector((x, p.y + deep(x, z) - deep(p.x, p.z), z))
    for k in keys:
        for i, q in enumerate(k.data): q.co = back @ moved(m @ q.co, tall if i in iris else grow)
        if iris_ != 1:
            for i in iris: p = m @ k.data[i].co; x, z = math.copysign(ex - nearer + (abs(p.x) - ex + nearer) * iris_, p.x), ez + (p.z - ez) * iris_; k.data[i].co = back @ Vector((x, p.y + deep(x, z) - deep(p.x, p.z), z))
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
    print("EYES at %.4f %.4f from %d places of skin" % (ex, ez, len(near)))
def lift_corners(up=.0018, reach=.026):
    """The outer corners of the eyes a little higher (owner, 29 December 2026, four pictures of Lin): lids, lashes, whites and the skin round them rise towards the outer end, the inner half stays. In the face and in every expression. up: metres at the outer corner; reach: from the middle of the iris to the outer corner."""
    m, back = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; at = [m @ k.co for k in keys[0].data]
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}
    ring_ = [at[i] for i in of("EyeIris")]; ex, ez = float(np.mean([abs(p.x) for p in ring_])), float(np.mean([p.z for p in ring_])); iris = of("EyeIris") | of("EyeHighlight")
    for i, p in enumerate(at):
        if i in iris or p.y > -.02: continue
        out = (abs(p.x) - ex) / reach; t = step(0, 1, out) * step(1.9, 1.2, out) * step(.034, .016, abs(p.z - ez))
        if t <= 0: continue
        d = back @ Vector((0, 0, up * t))
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
    print("CORNERS up %.4f at %.4f %.4f" % (up, ex, ez))
def lift_brows(up=.003, stern=.16):
    """Brows a little higher, clear of a larger lid, with the inner end lower for a stern look; in the face and in every expression."""
    m, back = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}
    ex = float(np.mean([abs((m @ keys[0].data[i].co).x) for i in of("EyeIris")]))
    for i in of("FaceBrow"):
        d = back @ Vector((0, 0, up + stern * max(-.02, min(.02, abs((m @ keys[0].data[i].co).x) - ex))))
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
def short_chin(up=.0085, back_=.0050):
    """Her chin ends under the lips and the jaw is a little shorter (design lead, 29 December 2026), in the face and in every expression."""
    m, inv = face.matrix_world, face.matrix_world.inverted().to_3x3(); keys = face.data.shape_keys.key_blocks; at = [m @ k.co for k in keys[0].data]
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}
    skin, inside = of("_Face_00_SKIN"), of("FaceMouth"); low = min(at[i].z for i in skin); lips = [at[i].z for i in skin if abs(at[i].x) < .016 and at[i].y < -.06 and any((at[i] - at[j]).length < .0006 for j in inside)]; mouth = min(lips) if lips else low + .036
    for i in skin:
        p = at[i]; t = step(mouth - .003, low + .002, p.z) * step(.035, -.02, p.y); d = inv @ Vector((0, back_ * t * step(-.02, -.06, p.y), up * t))
        for k in keys: k.data[i].co += d
        face.data.vertices[i].co = keys[0].data[i].co
    print("CHIN mouth %.4f chin %.4f" % (mouth, low))
def own_face():
    """Her eyes, brows, lids and mouth are painted by us: Tools/paint_eyes.py and Tools/paint_face.py write them into the asset folder of the hero, and here they replace those of the source."""
    import shutil
    own = os.path.join(os.path.dirname(here), "Assets", globals().get("ASSETS", MARK)); names_ = dict(l.split("=") for l in open(os.path.join(folder, "materials.txt"), encoding="utf-8").read().split("\n") if "=" in l)
    for m in face.data.materials:
        file = next((v for k, v in names_.items() if m.name.startswith(k)), None); path = os.path.join(own, file or "none")
        if not os.path.exists(path): continue
        if os.path.abspath(folder) != os.path.abspath(own): shutil.copy2(path, os.path.join(folder, file))
        for n in m.node_tree.nodes:
            if n.type == "TEX_IMAGE": n.image = bpy.data.images.load(path)
def reach(**way):
    """Arms by where they point in the room: bone = (way of the arm, way of the thumb)."""
    p, seen_ = {}, {}
    for n, (x, t) in way.items():
        k, part = n.split("_"); x = Vector(x).normalized(); t = Vector(t); t = (t - x * t.dot(x)).normalized(); X = x if k == "L" else -x; Y = -t; r = Matrix((X, Y, X.cross(Y))).transposed()
        up = {"LowerArm": "UpperArm", "Hand": "LowerArm"}.get(part); above = seen_.get(f"{k}_{up}", RIGHT); seen_[n] = r; p[f"J_Bip_{n}"] = above.inverted() @ r
    return p
