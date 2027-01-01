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
OVAL = ((0, .045, .09, .17, .247, .325, .40, .48, .64, .80, 1.0, 1.25, 1.6), (.0080, .0190, .0290, .0418, .0503, .0585, .0645, .0705, .0765, .0800, .0825, .0850, .0900))          # the edge of a grown, long face, measured on the target face of Severine; heights as in JAW_LINE
def fine_map(at, skin, iris, open_=.92, wide=1.19, tilt=-.10, iris_=(1.05, .85), round_=.22, brow=.0060, thin=.62, flat=.45, up=.0060, down=.0060, apart=.0021, lid=.0012, oval=OVAL):
    """The last corrections after the Design lead's comparison with the sheet (30 December 2026), on the face that card_face() has shaped; Tools/drafts can show it without Blender. Gives a function from places to places; metres of the grown face, she looks to -y.
    One smooth line from the temple to the chin: the lobes of the ears ended at the height of the mouth and stood out there as a step. Eyes taller and rounder (round_: more between the middle and the corners), a larger iris; brows lower, thinner and flatter. up, down: the eyes go up and the chin down by this, what lies between goes along: the face of the sheet is longer below the eyes, and that makes her look grown. apart: the eyes a little further apart; the outline is measured on the Design lead's target face (severine-face-target.png), a long oval."""
    at = np.asarray(at, float); ex, ez = float(np.abs(at[iris, 0]).mean()), float(at[iris, 2].mean()); low = float(at[skin, 2].min()); H = ez - low; ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
    line = lambda h: np.interp(h, (0, .1, .2, .3, .4, .5, .6, .7, .8, .9, 1.0), (.0118, .0330, .0519, .0650, .0735, .0797, .0843, .0880, .0912, .0942, .0965))
    # the outline as it is, after the ears are laid back: the widest place at every height
    q = at[skin]; h_ = (q[:, 2] - low) / H; a_ = np.minimum(np.abs(q[:, 0]), line(h_) - .010 * ease(-.012, .008, q[:, 1]) * ease(1.0, .75, h_)); steps = np.array((0, .1, .2, .3, .4, .5, .6, .7, .8, .9, 1.0, 1.25)); mine = np.array([a_[(np.abs(h_ - k) < .025) & (q[:, 1] < .05)].max() for k in steps]); print("OUTLINE", mine.round(4).tolist())
    def moved(p, eye=(), lines=()):
        p = np.array(p, float); x, y, z = p[:, 0].copy(), p[:, 1].copy(), p[:, 2].copy(); s = np.sign(x); a = np.abs(x); special = np.zeros(len(p), bool); special[list(lines)] = True; ball = np.zeros(len(p), bool); ball[list(eye)] = True
        dx, dz = a - ex, z - ez; t = ease(1.75, .85, np.hypot(dx / .032, dz / .026)) * ease(.0, -.035, y) * ease(.004, .016, a) * ~special
        more = round_ * np.where(dz > 0, 1, .2) * np.exp(-((np.abs(dx) - .014) / .007) ** 2); nx = np.where(ball, dx * iris_[0], dx * (1 + (wide - 1) * t)); nz = np.where(ball, dz * iris_[1] + lid * .3, dz * (1 + (open_ - 1 + more) * t) - lid * (dz > 0) * t + tilt * np.clip(dx, -.016, .026) * t); a2, z2 = ex + nx, ez + nz
        if special.any(): curve = np.polyfit(a[special], z[special], 2); on = np.polyval(curve, a); mid = float(np.polyval(curve, ex)); z2 = np.where(special, mid + (on - mid) * flat + (z - on) * thin - brow, z2); a2 = np.where(special, a, a2)
        h = (z - low) / H; edge = line(h) - .010 * ease(-.012, .008, y) * ease(1.0, .75, h); out = ~special & ~ball & (a2 > edge) & (h < 1.25); a2 = np.where(out, a2 + (edge + (a2 - edge) * .06 - a2) * ease(1.25, .95, h), a2)
        # the long oval of the target: the edge goes in to OVAL, the middle stays, the iris moves as a whole
        own = np.interp(h, steps, mine); want = np.interp(h, *oval)
        slim_ = lambda a_, own_, want_: a_ - (own_ - want_) * np.clip(a_ / own_, 0, 1.25) ** 4 + apart * np.exp(-((a_ - ex) / .030) ** 2) * ease(.004, .020, a_)
        a2 = np.where(ball, a2 + float(slim_(ex, np.interp(1, steps, mine), np.interp(1, *oval))) - ex, np.where(special, a2 + apart, slim_(a2, own, want) * (h < 1.6) + a2 * (h >= 1.6)))
        front = ease(.030, -.030, y); z2 = z2 + up * ease(2.1, 1.15, h) * ease(.0, 1.0, h) * np.maximum(front, ease(.70, 1.0, h) * front) - down * ease(1.0, .0, h) * front + np.where(special | ball, 0, np.minimum(16 * a2 ** 2, .0011) * ease(.05, .0, h) * front)          # the last term rounds the tip of the chin, which ended in a flat edge
        return np.stack([s * a2, y, z2], 1)
    return moved
def fine_normals(p, n, ez, low):
    """Even light on cheeks, mouth and chin, as on the target: the normals of the source made a pale patch on the chin and a shade under the mouth. The nearer to the chin, the more the light follows a plain oval."""
    ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1)); p, n = np.asarray(p, float), np.asarray(n, float); h = (p[:, 2] - low) / (ez - low)
    e = np.stack([p[:, 0] / .088 ** 2, (p[:, 1] - .02) / .125 ** 2, (p[:, 2] - ez - .01) / .180 ** 2], 1); e /= np.linalg.norm(e, axis=1, keepdims=True); w = (ease(1.35, .75, h) * ease(.02, -.02, p[:, 1]) * .94)[:, None] * (n[:, 1:2] < .3)
    o = n * (1 - w) + e * w; return o / (np.linalg.norm(o, axis=1, keepdims=True) + 1e-9)
def fine_face(**way):
    of = lambda part: sorted({i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}); m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks
    mid = np.array([0, .02, 1.432]); grown = lambda k: mid + (np.array([m @ q.co for q in k.data]) - mid) / HEADSIZE; eye, lines = of("EyeIris") + of("EyeHighlight"), of("FaceBrow"); move = fine_map(grown(keys[0]), of("_Face_00_SKIN"), of("EyeIris"), **way)
    for k in keys:
        for q, p in zip(k.data, mid + (move(grown(k), eye, lines) - mid) * HEADSIZE): q.co = back @ Vector(p)
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
    me = face.data; me.update(); at = grown(keys[0]); skin = set(of("_Face_00_SKIN")); mouth_ = set(of("FaceMouth")); turn_ = np.array(m.to_3x3().normalized()); n = np.array([tuple(q.vector) for q in me.corner_normals]) @ turn_.T; at_ = np.array([l.vertex_index for l in me.loops])
    new = fine_normals(at[at_], n, float(at[of("EyeIris"), 2].mean()), float(at[sorted(skin), 2].min())); use = np.array([i in skin and i not in mouth_ for i in at_]); new = np.where(use[:, None], new, n) @ turn_; me.normals_split_custom_set([tuple(q) for q in new])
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
        file = next((v for k, v in names_.items() if m.name.startswith(k)), None); path = os.path.join(own, file or "none"); draft = os.path.join(os.environ.get("PICTURES", "none"), os.path.basename(own), file or "none"); path = draft if os.path.exists(draft) else path          # PICTURES: a folder with pictures that are not accepted yet, <folder>/Design/picture3.png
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
JAW_LINE = ((0, .04, .085, .185, .285, .36, .435, .535, .635, .835, .92), (.0115, .0190, .0280, .0475, .0635, .0725, .0790, .0860, .0898, .095, .097))          # the edge of the face in the owner's drawing (30 December 2026, lower row of owner-correction.webp): height from the chin (0) to the eyes (1), half the width in metres of the grown face
def card_map(at, skin, iris, mouth_, chin=.0105, open_=.72, wide=.88, tilt=.17, iris_=.93, brow=.0085, stern=.16, thick=1.5, flat=.45, back_=.0030, muzzle=.0085, near=0):
    """Lin's face: narrow angular eyes and low sharp brows after her card, jaw and nose after the owner's drawing over the model (30 December 2026: a round, smooth jaw and no point, the chin higher so that the neck shows, a small simple nose). Gives a function from places to places for card_face() and Tools/drafts/face.py; metres of the grown face, she looks to -y.
    near: each eye moves to the nose by this; chin: the chin goes up by this, the mouth stays; the outline from the front follows JAW_LINE; open_, wide: height and width of the eyes; tilt: outer corners up; iris_: size of the iris; brow, stern: brows down, their inner ends more; thick: height of the brows; flat: the tip of the nose goes back by this part of what it stands out; back_: the tip of the chin back by this; muzzle: what stands out beside the mouth and over the chin back by this."""
    at = np.asarray(at, float); ex, ez = float(np.abs(at[iris, 0]).mean()), float(at[iris, 2].mean()); low = float(at[skin, 2].min()); H = ez - low; ease = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1)); hill = lambda x, mid, w: np.exp(-((x - mid) / w) ** 2)
    raised = lambda z, y, a: z + chin * ease(.46, .04, (z - low) / H) * ease(.07, .0, y) * (1 - .6 * ease(.018, .070, a)); high = lambda z: (z - low - chin) / (H - chin)
    q = at[skin]; h_, a_ = high(raised(q[:, 2], q[:, 1], np.abs(q[:, 0]))), np.abs(q[:, 0]); jaw = (q[:, 1] < .05) & (a_ < .104); steps = np.linspace(0, .92, 24); own = np.array([a_[jaw & (np.abs(h_ - h) < .045)].max() for h in steps])
    for _ in range(3): own[1:-1] = (own[:-2] + 2 * own[1:-1] + own[2:]) / 4
    want = np.interp(steps, *JAW_LINE) / own; print("JAW from", own[::4].round(3), "times", want[::4].round(2))
    def moved(p, eye=(), lines=()):
        p = np.array(p, float); x, y, z = p[:, 0].copy(), p[:, 1].copy(), p[:, 2].copy(); s = np.sign(x); a = np.abs(x); special = np.zeros(len(p), bool); special[list(lines)] = True; round_ = np.zeros(len(p), bool); round_[list(eye)] = True; front = ease(.080, .045, y)
        # eyes: lower and a little longer, the outer end up; the iris stays round
        dx, dz = a - ex, z - ez; t = ease(1.75, .85, np.hypot(dx / .032, dz / .028)) * ease(.0, -.035, y) * ease(.004, .016, a) * ~special
        lid = np.where(dz > 0, open_ - .04, open_ + .06); nx = np.where(round_, dx * iris_, dx * (1 + (wide - 1) * t)); nz = np.where(round_, dz * iris_, dz * (1 + (lid - 1) * t) + tilt * np.clip(dx, -.016, .026) * t)
        a2, z2 = ex + nx - near * np.where(round_, 1, t), ez + nz; a2 = np.where(a < .004, a, a2)
        # brows: down to the eye, the inner end lower
        if special.any(): fit = np.polyfit(a[special], z[special], 2); z = np.where(special, np.polyval(fit, a) + (z - np.polyval(fit, a)) * thick, z)
        z2 = np.where(special, z - brow + stern * np.clip(a - ex, -.026, .020), z2); y2 = y - np.where(special, .0008, 0)
        # the chin up, and the outline on the line of the owner; what lies in the middle moves less than the edge
        z2 = np.where(special, z2, z2 + raised(z, y, a) - z); h = high(raised(z, y, a)); edge = np.interp(h, steps, own)
        a2 = a2 * (1 + (np.interp(h, steps, want) - 1) * front * ease(.112, .100, a) * ease(.90, .55, h) * (.25 + .75 * np.clip(a / edge, 0, 1) ** 1.5) * ~special)
        # the nose: a small tip without a ridge
        nose = hill((z - low) / H, .52, .11) * hill(a, 0, .011) * ease(-.05, -.08, y) * ~special; y2 = y2 + flat * .0085 * nose + (back_ * hill(h, .06, .16) * hill(a, 0, .030) + muzzle * hill(h, .36, .15) * hill(a, .042, .022)) * front * ~special
        return np.stack([s * a2, y2, z2], 1)
    return moved
def card_face(**way):
    """Shapes the finished face by card_map(), in the face itself and in every expression. Call it last, after full_jaw()."""
    of = lambda part: sorted({i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}); m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks
    small = HEADSIZE; mid = np.array([0, .02, 1.432]); grown = lambda k: mid + (np.array([m @ q.co for q in k.data]) - mid) / small
    move = card_map(grown(keys[0]), of("_Face_00_SKIN"), of("EyeIris"), of("FaceMouth"), **way); eye, lines = of("EyeIris") + of("EyeHighlight"), of("FaceBrow")
    for k in keys:
        for q, p in zip(k.data, mid + (move(grown(k), eye, lines) - mid) * small): q.co = back @ Vector(p)
    for v, q in zip(face.data.vertices, keys[0].data): v.co = q.co
    print("CARD FACE shaped, %d corners" % len(face.data.vertices))
def close_needles():
    """Where round_chin() cut the cheek, a needle-thin triangle stood out of the skin and drew a dark mark beside her mouth. Its middle corner is joined with the nearer end, in every expression, and the triangle is gone. The list JAW_AHEAD counts the old corners, so it goes too: show_form.py then draws the jaw only as it is."""
    import bmesh
    me = face.data; m = face.matrix_world; at = [m @ q.co for q in me.shape_keys.key_blocks[0].data]; middle = float(np.mean([v.z for v in at])); join = {}
    for p in me.polygons:
        q = list(p.vertices)
        if len(q) != 3 or "_Face_00_SKIN" not in me.materials[p.material_index].name: continue
        c = sum((at[i] for i in q), Vector()) / 3; k = max(range(3), key=lambda k: (at[q[k]] - at[q[k - 1]]).length); a_, b_, tip = q[k - 1], q[k], q[(k + 1) % 3]; d = at[b_] - at[a_]; off = (at[tip] - at[a_]).cross(d).length / d.length
        if off > .06 * d.length or d.length < .002 or c.y > -.04 or abs(c.x) < .02 or c.z > middle + .02: continue
        join[tip] = min((a_, b_), key=lambda i: (at[i] - at[tip]).length)
    b = bmesh.new(); b.from_mesh(me); b.verts.ensure_lookup_table(); bmesh.ops.weld_verts(b, targetmap={b.verts[i]: b.verts[j] for i, j in join.items() if j not in join}); b.to_mesh(me); b.free(); me.update(); globals().pop("JAW_AHEAD", None); print("NEEDLES joined:", len(join), "corners now", len(me.vertices))
def ears_back():
    """The lobes of the ears ended where the jaw begins and made a step at the cheeks (Design lead). They lie on the line of the face now, under the hair, in every expression."""
    of = lambda part: {i for p in face.data.polygons if part in face.data.materials[p.material_index].name for i in p.vertices}; m, back = face.matrix_world, face.matrix_world.inverted(); keys = face.data.shape_keys.key_blocks; k0 = [m @ q.co for q in keys[0].data]
    skin = of("_Face_00_SKIN"); low = min(k0[i].z for i in skin); eye = float(np.mean([k0[i].z for i in of("EyeIris")])); n = 0
    for i in skin:
        h = (k0[i].z - low) / (eye - low); line = float(np.interp(h, *JAW_LINE)) * HEADSIZE; a = abs(k0[i].x)
        edge = line - .0035          # every corner beyond it, not only those beyond the line: else neighbours ended 3.5 mm apart and the outline was notched
        if h < .30 or a <= edge: continue
        t = step(.30, .40, h); n += 1
        for k in keys: q = m @ k.data[i].co; q.x = math.copysign(a + (edge + (a - edge) * .08 - a) * t, q.x); k.data[i].co = back @ q
        face.data.vertices[i].co = keys[0].data[i].co
    # where the ear begins the half width still jumped out, a step low on the jaw by both ears: from a quarter of the way up to the eyes it widens by no more than .85 per metre of height, and every corner near the edge goes in with it
    ids = sorted(skin); E = np.array(sorted({e for p in face.data.polygons if "_Face_00_SKIN" in face.data.materials[p.material_index].name for e in p.edge_keys})); most = 0
    for turn in range(3):          # once did not take it all: every pass looks at the mesh as it then is
        t = np.linspace(0, 1, 20)[:, None, None]; A, B = (np.array([m @ keys[0].data[int(i)].co for i in E[:, k]]) for k in (0, 1)); S = (A * (1 - t) + B * t).reshape(-1, 3)
        d = .001; Z = np.arange(low, eye + d, d); W = np.array([np.abs(S[np.abs(S[:, 2] - z) < d, 0]).max() if (np.abs(S[:, 2] - z) < d).any() else 0 for z in Z]); want = W.copy()
        for j in range(1, len(Z)):
            if Z[j] - low > .25 * (eye - low): want[j] = min(W[j], want[j - 1] + .85 * d)
        for _ in range(12): want[1:-1] = np.where(Z[1:-1] - low > .25 * (eye - low), (want[:-2] + 2 * want[1:-1] + want[2:]) / 4, want[1:-1])
        for i in ids:
            q = m @ keys[0].data[i].co; wide = float(np.interp(q.z, Z, W)); off = float(np.interp(q.z, Z, W - want)) * float(np.clip((abs(q.x) - wide + .02) / .02, 0, 1))
            if abs(off) < 1e-6 or q.z > eye: continue
            for k in keys: q = m @ k.data[i].co; q.x -= math.copysign(off, q.x); k.data[i].co = back @ q
            face.data.vertices[i].co = keys[0].data[i].co
        most = max(most, (W - want).max())
    print("EARS laid back, %d corners, the step taken in by up to %.4f" % (n, most))
def thickness(*more):
    """For the Motion lead: how far the surface of the fight body lies from the line of a bone, middle/widest, in metres."""
    names = [g.name for g in simple.vertex_groups]; most = {}
    for v, p in zip(simple.data.vertices, seen(simple, True)):                 # as the fight draws it: the file keeps it in the pose of the grown body
        if v.groups: most.setdefault(names[max(v.groups, key=lambda g: g.weight).group], []).append(Vector(p))
    for a_, b_ in [(f"J_Bip_{k}_{p}", f"J_Bip_{k}_{q}") for k in "LR" for p, q in (("UpperLeg", "LowerLeg"), ("LowerLeg", "Foot"))]:
        a = SMALL[a_][0]; d = SMALL[b_][0] - a; far = [(t, (p - a - d * t).length) for p in most.get(a_, []) for t in [(p - a).dot(d) / d.dot(d)] if 0 <= t <= 1]
        if far: print("THICK", a_, "long %.3f" % d.length, " ".join("%.1f:%.3f/%.3f" % (t0, np.mean(q), max(q)) for t0 in (.1, .3, .5, .7, .9) for q in [[r for t, r in far if abs(t - t0) < .15]] if q))
    for n in more: q = [p for p in most.get(n, [])]; print("THICK", n, "joint %s" % [round(x, 3) for x in SMALL[n][0]], "farthest point %.3f" % max((p - SMALL[n][0]).length for p in q))
