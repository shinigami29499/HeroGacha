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
    if ink: mul.inputs[7].default_value = lin((.50, .36, .40)); m.use_backface_culling = True
    else:
        geo = new("ShaderNodeNewGeometry"); dot = new("ShaderNodeVectorMath"); dot.operation = "DOT_PRODUCT"; dot.inputs[1].default_value = KEY; ramp = new("ShaderNodeMapRange"); ramp.interpolation_type = "SMOOTHSTEP"; ramp.inputs[1].default_value, ramp.inputs[2].default_value = -.26, .06
        tone = new("ShaderNodeMix"); tone.data_type = "RGBA"; tone.inputs[6].default_value = lin(shade); tone.inputs[7].default_value = (1, 1, 1, 1)
        link(geo.outputs["Normal"], dot.inputs[0]); link(dot.outputs["Value"], ramp.inputs[0]); link(ramp.outputs[0], tone.inputs[0]); link(tone.outputs[2], mul.inputs[7])
    cut_ = new("ShaderNodeMath"); cut_.operation = "GREATER_THAN"; cut_.inputs[1].default_value = .4; clear = new("ShaderNodeBsdfTransparent"); both_ = new("ShaderNodeMixShader")
    link(tex.outputs[1], cut_.inputs[0]); link(cut_.outputs[0], both_.inputs[0]); link(clear.outputs[0], both_.inputs[1]); link(glow.outputs[0], both_.inputs[2]); link(both_.outputs[0], out.inputs[0])
    return m

SHADES = {"SKIN": (.90, .78, .78), "CLOTH": (.76, .77, .88), "HAIR": (.88, .79, .78)}
def drawn(one, places, line=.0030):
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
    for v in bm.verts: v.co += v.normal * line * (.55 if is_face else 1)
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
