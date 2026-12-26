"""Turns a VRM character into an FBX with pictures beside it, for Unity.
blender -b --factory-startup -P Tools/vrm2fbx.py -- hero.vrm Assets/Hero
Also writes bones.txt (Unity bone = model bone) and materials.txt (material = picture)."""
import json, os, shutil, struct, sys, tempfile
import bpy

source, folder = sys.argv[sys.argv.index("--") + 1:][:2]
folder = os.path.abspath(folder)
os.makedirs(folder, exist_ok=True)

with open(source, "rb") as f:
    f.read(12)
    size, _ = struct.unpack("<II", f.read(8))
    doc = json.loads(f.read(size))
ext = doc["extensions"]
new = "VRMC_vrm" in ext
human = ext["VRMC_vrm"]["humanoid"]["humanBones"] if new else {b["bone"]: b for b in ext["VRM"]["humanoid"]["humanBones"]}
print("TERMS", json.dumps(ext["VRMC_vrm"]["meta"] if new else ext["VRM"]["meta"])[:1500])

bpy.ops.wm.read_factory_settings(use_empty=True)
with tempfile.TemporaryDirectory() as t:
    glb = os.path.join(t, "hero.glb")
    shutil.copy(source, glb)
    bpy.ops.import_scene.gltf(filepath=glb, bone_heuristic="TEMPERANCE")

for o in [o for o in bpy.data.objects if o.type == "MESH" and not o.find_armature()]:
    bpy.data.objects.remove(o)                      # shapes the importer adds to draw the bones

def unity(name):
    # VRM 1.0 calls the thumb bones metacarpal, proximal, distal; Unity proximal, intermediate, distal.
    if new and "Thumb" in name:
        name = name.replace("Proximal", "Intermediate").replace("Metacarpal", "Proximal")
    return name[0].upper() + name[1:]

with open(os.path.join(folder, "bones.txt"), "w") as f:
    for name, b in human.items():
        f.write(f"{unity(name)}={doc['nodes'][b['node']]['name']}\n")

pictures, lines = {}, []
for n, m in enumerate(doc["materials"]):
    ref = m.get("pbrMetallicRoughness", {}).get("baseColorTexture")
    file = ""
    if ref:
        k = doc["textures"][ref["index"]]["source"]
        file = pictures.setdefault(k, f"picture{k}.png")
    lines.append(f"{m['name'].removesuffix(' (Instance)')}={file}")
with open(os.path.join(folder, "materials.txt"), "w") as f:
    f.write("\n".join(lines))
with open(source, "rb") as f:                       # the pictures as they are, without a detour through Blender
    f.seek(20 + size + 8)
    data = f.read()
for k, file in pictures.items():
    v = doc["bufferViews"][doc["images"][k]["bufferView"]]
    a = v.get("byteOffset", 0)
    with open(os.path.join(folder, file), "wb") as f:
        f.write(data[a:a + v["byteLength"]])

for m in bpy.data.materials:
    m.name = m.name.removesuffix(" (Instance)")
bpy.ops.export_scene.fbx(filepath=os.path.join(folder, "Hero.fbx"), object_types={"ARMATURE", "MESH"}, add_leaf_bones=False,
                         bake_anim=False, use_mesh_modifiers=False, mesh_smooth_type="OFF", path_mode="STRIP",
                         apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False)
for o in bpy.data.objects:
    if o.type == "MESH":
        print("PART", o.name, len(o.data.polygons))
