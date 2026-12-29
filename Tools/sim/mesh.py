"""mesh.py Hero.fbx materials.txt out.bin: reads a hero's model without Blender or Unity, for the pictures of the simulator (Film.cs): corners, triangles, colours, bones and their weights.
Everything counts as in Unity: metres, x to her right, y up, z ahead."""
import sys, os, struct, zlib, numpy as np
from PIL import Image
data = open(sys.argv[1], "rb").read(); version = struct.unpack_from("<I", data, 23)[0]; wide = version >= 7500; head, size = ("<QQQB", 25) if wide else ("<IIIB", 13)
def prop(p):
    t = chr(data[p]); p += 1
    if t in "YCIFDL": f = {"Y": "h", "C": "?", "I": "i", "F": "f", "D": "d", "L": "q"}[t]; return struct.unpack_from("<" + f, data, p)[0], p + struct.calcsize(f)
    if t in "SR": n = struct.unpack_from("<I", data, p)[0]; return data[p + 4:p + 4 + n], p + 4 + n
    n, packed, long_ = struct.unpack_from("<III", data, p); p += 12; raw = data[p:p + long_]; raw = zlib.decompress(raw) if packed else raw
    return np.frombuffer(raw, {"f": "<f4", "d": "<f8", "i": "<i4", "l": "<i8", "b": "i1"}[t], n), p + long_
def node(p):
    end, n, _, name = struct.unpack_from(head, data, p)
    if end == 0: return None, p + size
    p += size; key = data[p:p + name].decode(); p += name; props = []
    for _ in range(n): v, p = prop(p); props.append(v)
    kids = []
    while p < end:
        k, p = node(p)
        if k is None: break
        kids.append(k)
    return (key, props, kids), end
top = {}; p = 27
while True:
    n, p = node(p)
    if n is None: break
    top[n[0]] = n
get = lambda n, k: next((x for x in n[2] if x[0] == k), None); val = lambda n, k: get(n, k)[1][0]
things = {n[1][0]: n for n in top["Objects"][2]}; links = [(c[1][1], c[1][2]) for c in top["Connections"][2] if c[1][0] == b"OO"]
up, down = {}, {}
for a, b in links: up.setdefault(a, []).append(b); down.setdefault(b, []).append(a)
name = lambda n: n[1][1].split(b"\0")[0].decode()
folder = os.path.dirname(sys.argv[1]); looks = dict(l.strip().split("=") for l in open(sys.argv[2]) if "=" in l); pictures = {f: np.array(Image.open(os.path.join(folder, f)).convert("RGBA")) for f in set(looks.values())}
bones, rest = [], []; pts, tris, tints, wi, ww = [], [], [], [], []; start = 0
for gid, g in things.items():
    if g[0] == "Geometry" and any(name(things[b]) == "Full" for b in up.get(gid, []) if b in things): continue          # the fine body of the close-ups
    if g[0] != "Geometry" or get(g, "Vertices") is None or get(g, "PolygonVertexIndex") is None: continue
    v = np.array(val(g, "Vertices"), float).reshape(-1, 3); idx = np.array(val(g, "PolygonVertexIndex")); ends = np.where(idx < 0)[0]; idx = np.where(idx < 0, -idx - 1, idx)
    uvl = get(g, "LayerElementUV"); uv = np.array(val(uvl, "UV")).reshape(-1, 2); ui = get(uvl, "UVIndex"); uv = uv[ui[1][0]] if ui else uv
    ml = get(g, "LayerElementMaterial"); mats = np.array(val(ml, "Materials")); mats = np.repeat(mats, len(ends)) if len(mats) == 1 else mats
    model = next(b for b in up[gid] if b in things and things[b][0] == "Model"); have = [name(things[a]) for a in down.get(model, []) if a in things and things[a][0] == "Material"]
    W = {}
    M = None
    for sk in down.get(gid, []):
        if sk not in things or things[sk][1][2] != b"Skin": continue
        for cl in down.get(sk, []):
            c = things[cl]; b = name(things[next(a for a in down[cl] if a in things and things[a][0] == "Model")]); link = np.array(val(c, "TransformLink")).reshape(4, 4).T; own = np.array(val(c, "Transform")).reshape(4, 4).T
            if M is None: M = link @ own
            if b not in bones: bones.append(b); rest.append(link)
            if get(c, "Indexes"):
                for i, w in zip(val(c, "Indexes"), val(c, "Weights")): W.setdefault(int(i), []).append((float(w), bones.index(b)))
    v = (np.c_[v, np.ones(len(v))] @ M.T)[:, :3]; begin = 0
    for i in range(len(v)):
        q = sorted(W.get(i, [(1, 0)]), reverse=True)[:4]; q += [(0, 0)] * (4 - len(q)); s = sum(x for x, _ in q); wi.append([k for _, k in q]); ww.append([x / s for x, _ in q])
    for f, e in enumerate(ends):
        c = range(begin, e + 1); m = have[mats[f]].split(".")[0]; pic = pictures[looks[m]]; t = uv[list(c)].mean(0) % 1; col = pic[min(pic.shape[0] - 1, int((1 - t[1]) * pic.shape[0])), min(pic.shape[1] - 1, int(t[0] * pic.shape[1]))]
        if col[3] > 100 or "SKIN" in m:
            for k in range(begin + 1, e): tris.append([start + idx[begin], start + idx[k], start + idx[k + 1]]); tints.append(col[:3])
        begin = e + 1
    pts.append(v); start += len(v)
# weapons that lie beside the body as files of their own (Assets/Eva/Weapons; "bare" as the last word leaves them out): the shape sits on the bone of the same name, upright as the standing body
def weapon(file, bone, colour):
    global data, version, wide, head, size, start
    keep = data, version, wide, head, size; data = open(file, "rb").read(); version = struct.unpack_from("<I", data, 23)[0]; wide = version >= 7500; head, size = ("<QQQB", 25) if wide else ("<IIIB", 13); p, geo = 27, None
    while geo is None:
        n, p = node(p)
        if n[0] == "Objects": geo = next(x for x in n[2] if x[0] == "Geometry")
    v = np.array(val(geo, "Vertices"), float).reshape(-1, 3); idx = np.array(val(geo, "PolygonVertexIndex")); data, version, wide, head, size = keep
    v = np.c_[v[:, 0], v[:, 2], -v[:, 1]] * (1 / k_); b = bones.index(bone); face = []; pts.append(v + at[bone]); wi.extend([[b, 0, 0, 0]] * len(v)); ww.extend([[1, 0, 0, 0]] * len(v))
    for i in idx:
        face.append(start + (i if i >= 0 else -i - 1))
        if i < 0: tris.extend([face[0], face[j], face[j + 1]] for j in range(1, len(face) - 1)); tints.extend([colour] * (len(face) - 2)); face = []
    start += len(v)
# every bone, also those without skin (the ends of the cloth)
at = {b: r[:3, 3] for b, r in zip(bones, rest)}
for i, n in things.items():
    if n[0] == "Pose":
        for q in n[2]:
            if q[0] == "PoseNode":
                b = things.get(val(q, "Node")); 
                if b and name(b) not in at: at[name(b)] = np.array(val(q, "Matrix")).reshape(4, 4).T[:3, 3]; 
parent = {name(things[i]): name(things[b]) for i in things if things[i][0] == "Model" for b in up.get(i, []) if b in things and things[b][0] == "Model"}
k_ = .01 if np.abs(np.concatenate(pts)).max() > 10 else 1
for file in sorted(os.listdir(folder + "/Weapons")) if os.path.isdir(folder + "/Weapons") and "bare" not in sys.argv else []:
    if file.endswith(".fbx"):
        b = file[:-4]
        if b not in bones: bones.append(b); rest.append(None)
        weapon(folder + "/Weapons/" + file, b, (30, 28, 40) if b == "Bow" else (225, 240, 255))
pts = np.concatenate(pts)
if __name__ == "__main__":
    k = .01 if np.abs(pts).max() > 10 else 1; print("version", version, "corners", len(pts), "triangles", len(tris), "bones", len(bones), "scale", k, "low", pts.min(0) * k, "high", pts.max(0) * k)
    for b in ("J_Bip_L_Hand", "J_Bip_C_Head", "J_Bip_L_ToeBase", "Staff"): print(b, at.get(b))
    names = list(at); turn = {b: r for b, r in zip(bones, rest)}; flip = np.array([-1, 1, 1]) * k
    missing = [n for n in parent if n not in at]; print("without a place", missing[:12])
    with open(sys.argv[3], "wb") as f:
        f.write(struct.pack("<iii", len(names), len(pts), len(tris)))
        for n in names:
            for s in (n, parent.get(n, "")): e = s.encode(); f.write(struct.pack("<B", len(e)) + e)
            f.write((at[n] * flip).astype("<f4").tobytes())
        f.write((pts * flip).astype("<f4").tobytes()); f.write(np.array([[names.index(bones[b]) for b in q] for q in wi], "<i4").tobytes()); f.write(np.array(ww, "<f4").tobytes()); f.write(np.array(tris, "<i4").tobytes()); f.write(np.array(tints, "u1").tobytes())
