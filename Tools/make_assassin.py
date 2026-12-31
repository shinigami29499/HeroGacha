"""Builds the new assassin (cone hat, white robe, straight sword) on the skeleton, face and hands of our own VRoid hero, like make_lielle.py.
blender -b --factory-startup -P Tools/make_assassin.py -- hero.vrm <out folder> [folder for pictures]
Common parts: hero_base.py. Hat, hair, robe, gourds, sword and scabbard: assassin_parts.py. The resting face and the pictures are Lielle's (taken from make_lielle.py).
Her look is the owner's four-view sheet and second card of 31 December 2026 (work/assassin-owner-2026-12-31); the sheet wins where they differ."""
import os
here = os.path.dirname(os.path.abspath(__file__))
MARK = "Assassin"; FORM = 2
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))
exec(compile(open(os.path.join(here, "hero_face.py"), encoding="utf-8").read(), "hero_face.py", "exec"))
SISTER = open(os.path.join(here, "make_lielle.py"), encoding="utf-8").read()
def borrow(start, end=None): exec(compile(SISTER[SISTER.index(start):SISTER.index(end) if end else len(SISTER)], "make_lielle.py", "exec"), globals())

# ---------------------------------------------------------------- colours, each with its shade
SHADED = dict(skin=("fbe3d6", "d9a79c"), white=("eef0f4", "a9aec4"), pale=("cdd1de", "8b90a8"), dark=("40424c", "272833"), hair=("2a2c3a", "151621"), deep=("20212c", "101119"),
              olive=("474c3c", "2a2e24"), rope=("7a6440", "4e3d27"), straw=("8a785c", "57493a"), tights=("706050", "4a3f35"), wrap=("c9c9cc", "8c8b96"), gourd=("26272f", "121218"),
              gold=("b79a52", "7d6330"), steel=("dfe4ee", "8d96ad"), leather=("4a4636", "2b281e"), sole=("8b7551", "5b4a32"))
COLOURS = {n: c for n, (c, _) in SHADED.items()}
NAMES = list(COLOURS)
def tones(name, base):
    c = SHADED[name][1]; return np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)]), np.clip(base * (1.03 if base.mean() > .5 else 1.35) + .005, 0, 1)

mix = lambda t, *q: float(np.interp(t, np.linspace(0, 1, len(q)), q))
# ---------------------------------------------------------------- trunk (the figure of the sheet): height, front, back, half width
borrow("TRUNK = [", "# ---------------------------------------------------------------- skirt:")

# ---------------------------------------------------------------- the long robe: one shape for its panels
SKTOP, SKLOW = 1.050, .250
# an open coat, as the sheet shows it open over her right leg: chains only where cloth is, so that Cloth.cs takes it for a coat (a closed ring balled up into a lump when she ran)
SKC, SKR = 30, 6                                         # thirty strips of five pieces (owner: "add more bone so it sly naturally"); Cloth.cs knows her robe by the thirty
SKA0, SKA1 = -.16, 4.75                                  # the angles of the first and the last chain: the outer cuts of the panels
def sash_z(a): return 1.045 + .012 * math.sin(a)
def skirt(a, z, off=0):
    t = max(0, min(1, (SKTOP - z) / (SKTOP - SKLOW))); s, c = math.sin(a), math.cos(a); top = around(SKTOP, a, .008)
    low = Vector((s * .255, .010 - c * (.170 if c > 0 else .230), z)); k = t ** .62; p = top.lerp(low, k); p.z = z
    out = Vector((s, -c, 0)).normalized(); return p + out * (off + .012 * t ** 1.3 * math.cos(9 * a) + .016 * math.sin(math.pi * min(1, t * .8)))

# ---------------------------------------------------------------- sleeves: short wide wings from the upper arm, deep at their ends
SLEEVE = (.175, .395)
def sleeve(s, v, a, off=0):
    x = SLEEVE[0] + (SLEEVE[1] - SLEEVE[0]) * v; up = math.cos(a); r = mix(v, .040, .050, .062, .070) + off; deep = mix(v, .048, .120, .215, .285) + off
    far = .028 * v * max(0, -up)
    return Vector((s * (x + far), .024 + math.sin(a) * r * (1 - .35 * v * max(0, -up)), 1.331 + up * (r * .85 if up > 0 else deep)))

# ---------------------------------------------------------------- hat, hair, ribbons, sword
APEX = Vector((0, .070, 1.795)); RIM = .285
def brim(a, t=1, lift=0):
    """A point of the cone hat: a = 0 front, t from the apex (0) to the rim (1). The hat sits a little back, so that the face is free."""
    edge = Vector((math.sin(a) * RIM, APEX.y - math.cos(a) * RIM, 1.645 + .095 * math.cos(a)))
    p = APEX.lerp(edge, t); p.z += .016 * math.sin(math.pi * t) + lift; return p
LOCKS = {"Hair_lock_front0": [skull(deg(-14), deg(62), .010), skull(deg(12), deg(30), .022), skull(deg(30), deg(6), .022), skull(deg(46), deg(-14), .012)],
         "Hair_lock_front1": [skull(deg(-18), deg(62), .012), skull(deg(-36), deg(30), .018), skull(deg(-52), deg(4), .016), skull(deg(-58), deg(-24), .012)]}
for s, k in ((1, "L"), (-1, "R")):
    LOCKS[f"Hair_lock_long{k}"] = [skull(s * deg(58), deg(36), .014), Vector((s * .124, -.050, 1.570)), Vector((s * .122, -.050, 1.505)), Vector((s * .112, -.062, 1.460)), Vector((s * .100, -.076, 1.425)), Vector((s * .094, -.082, 1.395))]
RIBBONS = {}
for s, k in ((1, "L"), (-1, "R")):
    at = brim(s * deg(96), .97, -.012)
    RIBBONS[f"Ribbon_hat{k}"] = ("J_Bip_C_Head", [at, at + Vector((s * .010, 0, -.14)), at + Vector((s * .016, .006, -.30)), at + Vector((s * .004, .012, -.46))])
BOW = .60
for i, (da, low, far) in enumerate(((-.20, .60, .050), (.04, .50, .056), (.24, .66, .048))):
    RIBBONS[f"Ribbon_sash_{i}"] = ("J_Bip_C_Hips", [skirt(BOW + da * t, sash_z(BOW) + (low - sash_z(BOW)) * t, .030 + (far - .030) * t) for t in (0, .33, .66, 1)])
for n_, (parent_, pts_) in list(RIBBONS.items()):
    RIBBONS[n_] = (parent_, [Vector(q) for q in eased(pts_, 9 if "hat" in n_ else 8)])
RAPIER, BLADE = Vector((-.668, -.004, 1.296)), Vector((0, -1, 0))         # the grip of her sword, under the name the assassin's weapon has in the game

def grow():
    for c in range(SKC): chain_at(f"Cloth_Skirt_{c}", "J_Bip_C_Hips", [skirt(SKA0 + (SKA1 - SKA0) * c / (SKC - 1), SKTOP + (SKLOW - SKTOP) * r / (SKR - 1), .008) for r in range(SKR)])
    for s, k in ((1, "L"), (-1, "R")):
        for c in range(8): chain_at(f"Cloth_Sleeve{k}_{c}", f"J_Bip_{k}_UpperArm", [sleeve(s, v, math.tau * c / 8) for v in (.30, .53, .76, 1)])
    for name, points in LOCKS.items(): chain(name, "J_Bip_C_Head", points)
    for name, (parent, points) in RIBBONS.items(): chain(name, parent, points)
    single("Rapier", "J_Bip_R_Hand", RAPIER, BLADE * .1)
skeleton(grow)

HALF, TILT = .28, .10                                    # calm, half lowered lids
exec(SISTER[SISTER.index("def quiet():"):SISTER.index("\nquiet()")].replace("near * (.0072", "near * (.0026"))          # her mouth is calm, as on the card
quiet()
slim()
large_eyes(1.08)
parts("assassin_parts.py")

def kept(c, name):
    if "HairBack" in name: return "HAIR", "hair"
    if "Body_00_SKIN" in name and (c.z > 1.352 and abs(c.x) < .075 or abs(c.x) > .545): return "SKIN", "skin"
cut(kept)

fight_build()
exec(compile(open(os.path.join(here, "hero_view.py"), encoding="utf-8").read(), "hero_view.py", "exec"))
SHADES["CLOTH"] = (.66, .68, .82); SHADES["HAIR"] = (.62, .64, .80)
def seen(one, low): return skinned(one, frame_of(REST, low))
both(); smaller_head(); round_chin(); soft_profile(chin_=0)
short_chin()
def mole():
    """The mole under her right eye (card): painted on the skin of the face."""
    m = face.matrix_world; me = face.data; uv = me.uv_layers.active.data
    iris = [m @ me.vertices[i].co for p in me.polygons if "EyeIris" in me.materials[p.material_index].name for i in p.vertices]
    ex = float(np.mean([abs(p.x) for p in iris])); ez = float(np.mean([p.z for p in iris])); want = Vector((-ex - .014, 0, ez - .030))
    best = min(((abs((m @ me.vertices[me.loops[l].vertex_index].co).x - want.x) + abs((m @ me.vertices[me.loops[l].vertex_index].co).z - want.z), l, p.material_index)
                for p in me.polygons if "FaceMouth" not in me.materials[p.material_index].name and "SKIN" in me.materials[p.material_index].name and p.center.y < 0 for l in p.loop_indices), default=None)
    if not best: print("FORM mole: no skin found"); return
    name = me.materials[best[2]].name; line_ = next((l for l in open(os.path.join(folder, "materials.txt"), encoding="utf-8").read().split("\n") if l.split("=")[0] == name.split(".")[0]), None)
    if not line_: print("FORM mole: no picture for", name); return
    path = os.path.join(folder, line_.split("=")[1]); im_ = bpy.data.images.load(path, check_existing=True); w, h = im_.size; a = np.empty(w * h * 4, np.float32); im_.pixels.foreach_get(a); a = a.reshape(h, w, 4)
    x, y = uv[best[1]].uv; r = max(3, w // 220); print("FORM mole at", round(x, 3), round(y, 3), w, h, "off", round(best[0], 4))
    for j in range(-r, r + 1):
        for i in range(-r, r + 1):
            if i * i + j * j <= r * r: a[int(y * h + j) % h, int(x * w + i) % w, :3] = (.22, .12, .12)
    im_.pixels.foreach_set(a.ravel()); im_.filepath_raw = path; im_.file_format = "PNG"; im_.save(); print("FORM mole on", name)
def LAST(): card_face(open_=.82, wide=1.0, tilt=.03, iris_=1.0, brow=.004, stern=0, thick=1.0); ears_back(); close_needles(); mole()
print("FORM bones", len(rig.data.bones))
save(lambda g: np.clip(np.where(g < .5, np.array([.22, .23, .27]) * (.3 + .7 * g / .5), np.array([.22, .23, .27]) + (g - .5) / .5 * np.array([.55, .55, .55])), 0, 1))       # dark grey

own_face()
borrow("THUMB = {")
