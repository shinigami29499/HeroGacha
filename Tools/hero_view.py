"""hero_view.py: poses a built hero in Blender the way the game does (sizes of the fight, helper bones that turn half) and draws her nearly like Toon.shader does. Run by the builders after fight_build()."""
RIGHT = Matrix.Identity(3)
def turn(axis, degrees): return Matrix.Rotation(math.radians(degrees), 3, axis)
def arms(down, forward=0):
    """Both arms lowered by so many degrees."""
    return {f"J_Bip_{k}_UpperArm": turn("Z", -s * forward) @ turn("Y", s * down) for s, k in ((1, "L"), (-1, "R"))}
REST = arms(54)
HALF = {f"Fix_{k}_{n}": f"J_Bip_{k}_{b}" for k in "LR" for n, b in (("Deltoid", "UpperArm"), ("Elbow", "LowerArm"), ("Hip", "UpperLeg"), ("Knee", "LowerLeg"))}

def frame_of(pose, low, fixed=None):
    """Matrix of every bone. pose: turns in the axes of the standing body, each on top of the bone above it. fixed: bones with a matrix of their own (staff on its own, simulated cloth)."""
    out = {}
    def go(b):
        r = pose.get(b.name)
        if b.name in HALF and HALF[b.name] in pose: r = Matrix.Identity(3).to_quaternion().slerp(pose[HALF[b.name]].to_quaternion(), .5).to_matrix()
        j = JOINT[b.name]; size = SMALL[b.name][1] / (SMALL[b.parent.name][1] if b.parent else 1) if low else 1
        own = Matrix.Translation(j) @ (r or RIGHT).to_4x4() @ Matrix.Scale(size, 4) @ Matrix.Translation(-j)
        out[b.name] = (out[b.parent.name] if b.parent else Matrix.Translation((0, 0, -floor_ if low else 0))) @ own
        if fixed and b.name in fixed: out[b.name] = fixed[b.name]
        for c in b.children: go(c)
    for b in rig.data.bones:
        if not b.parent: go(b)
    return out

def skinned(one, frame, mood=None):
    """Places of all corners in a pose. mood: shape keys with their strength."""
    me = one.data; co = np.empty(len(me.vertices) * 3); keys = me.shape_keys
    if keys:
        keys.key_blocks[0].data.foreach_get("co", co); base = co.copy(); one_ = np.empty_like(co)
        for n, x in (mood or {}).items():
            k = keys.key_blocks.get(n)
            if k: k.data.foreach_get("co", one_); co += (one_ - base) * x
    else: me.vertices.foreach_get("co", co)
    co = np.c_[co.reshape(-1, 3), np.ones(len(me.vertices))] @ np.array(one.matrix_world).T; names = [g.name for g in one.vertex_groups]; tab = np.array([np.array(frame[n]) if n in frame else np.eye(4) for n in names])
    out = np.zeros((len(co), 3)); total = np.zeros(len(co)); rows, cols, val = [], [], []
    for v in me.vertices:
        for g in v.groups:
            if names[g.group] in frame and g.weight > 0: rows.append(v.index); cols.append(g.group); val.append(g.weight)
    rows, cols, val = np.array(rows), np.array(cols), np.array(val)
    np.add.at(out, rows, np.einsum("nij,nj->ni", tab[cols][:, :3], co[rows]) * val[:, None]); np.add.at(total, rows, val)
    return [Vector(p) for p in out / np.maximum(total, 1e-9)[:, None]]

KEY = Vector((.5, -.6, .62)).normalized()
def toon(old, shade, ink=False):
    """Colour of the picture, one soft shadow. ink: the thin line around, in a darker tone of the same colour."""
    pic = next((n.image for n in old.node_tree.nodes if n.type == "TEX_IMAGE" and n.image), None)
    if pic and "EyeIris" in old.name: pic = bpy.data.images.load(next(os.path.join(folder, l.split("=")[1]) for l in open(os.path.join(folder, "materials.txt"), encoding="utf-8").read().split("\n") if "EyeIris" in l), check_existing=False)      # save() has painted it
    m = bpy.data.materials.new(old.name + (" line" if ink else " toon")); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); new = t.nodes.new; link = t.links.new
    tex = new("ShaderNodeTexImage"); tex.image = pic; glow = new("ShaderNodeEmission"); out = new("ShaderNodeOutputMaterial"); mul = new("ShaderNodeMix"); mul.data_type = "RGBA"; mul.blend_type = "MULTIPLY"; mul.inputs[0].default_value = 1
    link(tex.outputs[0], mul.inputs[6]); link(mul.outputs[2], glow.inputs[0])
    lin = lambda c: (*[x ** 2.2 for x in c], 1)
    if ink: mul.inputs[7].default_value = lin((.25, .15, .16)); m.use_backface_culling = True
    else:
        geo = new("ShaderNodeNewGeometry"); dot = new("ShaderNodeVectorMath"); dot.operation = "DOT_PRODUCT"; dot.inputs[1].default_value = KEY; ramp = new("ShaderNodeMapRange"); ramp.interpolation_type = "SMOOTHSTEP"; ramp.inputs[1].default_value, ramp.inputs[2].default_value = .04, .08
        tone = new("ShaderNodeMix"); tone.data_type = "RGBA"; tone.inputs[6].default_value = lin(shade); tone.inputs[7].default_value = (1, 1, 1, 1)
        link(geo.outputs["Normal"], dot.inputs[0]); link(dot.outputs["Value"], ramp.inputs[0]); link(ramp.outputs[0], tone.inputs[0]); link(tone.outputs[2], mul.inputs[7])
        if old.name.endswith("HAIR"):          # the band of light on the hair (_Shine in Toon.shader)
            up = new("ShaderNodeSeparateXYZ"); off = new("ShaderNodeMath"); off.operation = "COMPARE"; off.inputs[1].default_value = .55; off.inputs[2].default_value = .06; add = new("ShaderNodeMix"); add.data_type = "RGBA"; add.blend_type = "ADD"; add.inputs[7].default_value = lin((.45, .40, .36))
            link(geo.outputs["Normal"], up.inputs[0]); link(up.outputs[2], off.inputs[0]); link(off.outputs[0], add.inputs[0]); link(mul.outputs[2], add.inputs[6]); link(add.outputs[2], glow.inputs[0])
    cut_ = new("ShaderNodeMath"); cut_.operation = "GREATER_THAN"; cut_.inputs[1].default_value = .4; clear = new("ShaderNodeBsdfTransparent"); both_ = new("ShaderNodeMixShader")
    link(tex.outputs[1], cut_.inputs[0]); link(cut_.outputs[0], both_.inputs[0]); link(clear.outputs[0], both_.inputs[1]); link(glow.outputs[0], both_.inputs[2]); link(both_.outputs[0], out.inputs[0])
    return m

SHADES = {"SKIN": (.90, .77, .71), "CLOTH": (.76, .77, .88), "HAIR": (.88, .79, .78)}
def drawn(one, places, line=.0042):
    """A still copy of a part in a pose, with its line. Returns the objects."""
    me = one.data.copy(); got = []
    if me.shape_keys: o = bpy.data.objects.new("tmp", me); o.shape_key_clear(); bpy.data.objects.remove(o)
    me.vertices.foreach_set("co", np.array([tuple(p) for p in places]).ravel()); me.update()
    is_face = any("_Face" in m.name for m in me.materials); mats_ = list(me.materials)
    for i, m in enumerate(mats_): me.materials[i] = toon(m, (1, 1, 1) if is_face else next((v for k, v in SHADES.items() if m.name.endswith(k)), (.9, .8, .85)))
    o = bpy.data.objects.new("Drawn", me); bpy.context.scene.collection.objects.link(o); got.append(o)
    edge = me.copy(); bm = bmesh.new(); bm.from_mesh(edge)
    if is_face: bmesh.ops.delete(bm, geom=[f for f in bm.faces if "_Face_00_SKIN" not in mats_[f.material_index].name], context="FACES")
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.00005); bm.normal_update()
    lips = [me.vertices[i].co.copy() for p in me.polygons if "FaceMouth" in mats_[p.material_index].name for i in p.vertices] if is_face else []
    if lips: bmesh.ops.delete(bm, geom=[f for f in bm.faces if any((v.co - q).length < .003 for v in f.verts for q in lips)], context="FACES"); bm.verts.ensure_lookup_table()
    for v in bm.verts: v.co += v.normal * line * (.60 if is_face else 1)          # none round the mouth: its shell came through as stripes under the lip
    bmesh.ops.reverse_faces(bm, faces=bm.faces); bm.to_mesh(edge); bm.free()
    for i, m in enumerate(mats_): edge.materials[i] = toon(m, (1, 1, 1), True)
    e = bpy.data.objects.new("Line", edge); bpy.context.scene.collection.objects.link(e); got.append(e)
    return got

def stage(size, ground=(.555, .592, .549)):
    global cam
    sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 16; sc.view_settings.view_transform = "Standard"; sc.render.film_transparent = False
    sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.use_nodes = True; bg = next(n for n in sc.world.node_tree.nodes if n.type == "BACKGROUND"); bg.inputs[0].default_value = (*[c ** 2.2 for c in ground], 1)
    sc.render.resolution_x, sc.render.resolution_y = size
    if not sc.camera: cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
def shot(path, way, middle, high, ortho=True, away=12):
    """way: from her to the camera; high: metres that fit into the height of the picture."""
    sc = bpy.context.scene; d = Vector(way).normalized(); cam.location = Vector(middle) + d * away; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler(); cam.data.sensor_fit = "VERTICAL"
    if ortho: cam.data.type = "ORTHO"; cam.data.ortho_scale = high
    else: cam.data.type = "PERSP"; cam.data.angle = 2 * math.atan(high / 2 / away)
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
    under(path, high, ortho, away)

def under(path, high, ortho, away):
    """The thrown shadow and the inner line of Toon.shader (Under, Contour), from a second picture of the depth."""
    sc = bpy.context.scene; seen = [o for o in sc.objects if o.type == "MESH" and not o.hide_render]; kept = {o.name: list(o.data.materials) for o in seen}; made = {}
    bg = next(n for n in sc.world.node_tree.nodes if n.type == "BACKGROUND"); ground = tuple(bg.inputs[0].default_value)
    def deep(old):
        if old.name in made: return made[old.name]
        m = old.copy(); t = m.node_tree; glow = next(n for n in t.nodes if n.type == "EMISSION"); cam_ = t.nodes.new("ShaderNodeCameraData"); put = t.nodes.new("ShaderNodeCombineColor")
        sub_ = t.nodes.new("ShaderNodeMath"); sub_.operation = "MULTIPLY_ADD"; sub_.inputs[1].default_value = .25; sub_.inputs[2].default_value = .5 - .25 * away
        face_ = t.nodes.new("ShaderNodeValue"); face_.outputs[0].default_value = .1 if ("_Face" in old.name and old.name.endswith(" line")) else .9 if "_Face_00_SKIN" in old.name else .1 if ("_Face" in old.name or "_Eye" in old.name) else .65 if "SKIN" in old.name else .45
        t.links.new(cam_.outputs["View Z Depth"], sub_.inputs[0]); t.links.new(sub_.outputs[0], put.inputs[0]); t.links.new(face_.outputs[0], put.inputs[1]); geo_ = t.nodes.new("ShaderNodeNewGeometry"); up_ = t.nodes.new("ShaderNodeSeparateXYZ"); half_ = t.nodes.new("ShaderNodeMath"); half_.operation = "MULTIPLY_ADD"; half_.inputs[1].default_value = .5; half_.inputs[2].default_value = .5; t.links.new(geo_.outputs["Normal"], up_.inputs[0]); t.links.new(up_.outputs[2], half_.inputs[0]); t.links.new(half_.outputs[0], put.inputs[2]); t.links.new(put.outputs[0], glow.inputs[0]); made[old.name] = m; return m
    for o in seen:
        for i, m in enumerate(kept[o.name]): o.data.materials[i] = deep(m)
    bg.inputs[0].default_value = (1, 0, 0, 1); view = sc.view_settings.view_transform; sc.view_settings.view_transform = "Raw"; fmt = sc.render.image_settings
    was = (fmt.file_format, fmt.color_depth); fmt.file_format = "PNG"; fmt.color_depth = "16"; samples = sc.eevee.taa_render_samples; sc.eevee.taa_render_samples = 1
    sc.render.filepath = path + ".depth.png"; bpy.ops.render.render(write_still=True)
    fmt.file_format, fmt.color_depth = was; sc.view_settings.view_transform = view; sc.eevee.taa_render_samples = samples; bg.inputs[0].default_value = ground
    for o in seen:
        for i, m in enumerate(kept[o.name]): o.data.materials[i] = m
    def read(p):
        im = bpy.data.images.load(p, check_existing=False); im.colorspace_settings.name = "Non-Color"; w, h = im.size; a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); bpy.data.images.remove(im); return a.reshape(h, w, 4)
    col = read(path); d = read(path + ".depth.png"); os.remove(path + ".depth.png")
    H, W_ = d.shape[:2]; z = (d[..., 0] - .5) * 4 + away; kind = d[..., 1]; skin, bare, ink_ = kind > .78, (kind > .57) & (kind <= .78), kind < .3; mine = z < away + 1.5          # rows go from the bottom up
    px = .024 * H / (high if ortho else high * z / away); ys, xs = np.mgrid[0:H, 0:W_]; part = 0.
    for k in (-1, -.5, 0, .5, 1):          # as Under() in Toon.shader: looks side by side, none on a face
        gap = z - z[np.clip(np.rint(ys + px + .6 * k).astype(int), 0, H - 1), np.clip(np.rint(xs + .45 * px + 1.4 * k).astype(int), 0, W_ - 1)]
        part = part + ((gap > .018) & (gap < .22)) / 5
    part = part * (mine & ~ink_ & ~skin)
    col[..., :3] *= 1 - part[..., None] * (1 - np.where(bare[..., None], np.array((.90, .77, .71)), np.array((.70, .66, .78))))
    wide = max(1, round(H / 820)); near = [np.roll(z, k * wide, a) for a, k in ((1, -1), (1, 1), (0, -1), (0, 1))]; dd = [z - n for n in near]; dd = [np.where(q < -.12, 0, q) for q in dd]
    jump = np.maximum(np.minimum(dd[0] + dd[1], np.maximum(dd[0], dd[1])), np.minimum(dd[2] + dd[3], np.maximum(dd[2], dd[3]))); step_ = np.where(skin, .025, .02)
    near_ = ink_.copy()          # the layers of eyes and mouth lie over the skin: no line is made out of their edges
    for k in range(1, 3 * wide + 1):
        for a, s_ in ((1, k), (1, -k), (0, k), (0, -k)): near_ |= np.roll(ink_, s_, a)
    far_ = z > away + 1.5
    for k in range(1, 4 * wide + 1):          # at the outer edge of the figure the shell is the line already; a second one inside it made teeth
        for a, s_ in ((1, k), (1, -k), (0, k), (0, -k)): near_ |= np.roll(far_, s_, a) & skin
    mine = mine & ~near_
    t = np.clip((jump - step_) / (step_ * .6), 0, 1) * mine; k = (t * np.where(skin, .75, .65))[..., None]
    col[..., :3] = col[..., :3] * (1 - k) + col[..., :3] * np.array((.26, .15, .15)) * k
    out = bpy.data.images.new("under", W_, H, alpha=True); out.colorspace_settings.name = "sRGB"; out.pixels.foreach_set(col.astype(np.float32).ravel()); out.filepath_raw = path; out.file_format = "PNG"; out.save(); bpy.data.images.remove(out)
