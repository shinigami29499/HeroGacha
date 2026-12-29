"""clip.py recording.fbx out.bin: reads a recording of Assets/Moves (Mixamo skeleton) for the simulator, without Unity or Blender: for each picture (30 a second) how every bone is turned against the pose with the arms out, and how high the hips are, in parts of their height as she stands.
Axes as in Unity: x to the right of the body, y up, z ahead. Draw.cs plays it (fall=out.bin)."""
import sys, struct, zlib, numpy as np
source, out = sys.argv[1], sys.argv[2]
data = open(source, "rb").read(); version = struct.unpack_from("<I", data, 23)[0]; wide = version >= 7500; head, size = ("<QQQB", 25) if wide else ("<IIIB", 13)
def prop(p):
    t = chr(data[p]); p += 1
    if t in "YCIFDL": f = {"Y": "h", "C": "?", "I": "i", "F": "f", "D": "d", "L": "q"}[t]; return struct.unpack_from("<" + f, data, p)[0], p + struct.calcsize("<" + f)
    if t in "SR": n = struct.unpack_from("<I", data, p)[0]; return data[p + 4:p + 4 + n], p + 4 + n
    n, packed, long_ = struct.unpack_from("<III", data, p); p += 12; raw = data[p:p + long_]; raw = zlib.decompress(raw) if packed else raw
    return np.frombuffer(raw, {"f": "<f4", "d": "<f8", "i": "<i4", "l": "<i8", "b": "i1"}[t], n), p + long_
def node(p):
    end, n, _, name = struct.unpack_from(head, data, p)
    if end == 0: return None, p + size
    p += size; key = data[p:p + name].decode(); p += name; props = []; kids = []
    for _ in range(n): v, p = prop(p); props.append(v)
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
get = lambda n, k: next((x for x in n[2] if x[0] == k), None); name = lambda n: n[1][1].split(b"\0")[0].decode().split(":")[-1]
things = {n[1][0]: n for n in top["Objects"][2]}
def values(n):
    d = {}
    for q in (get(n, "Properties70") or (0, 0, []))[2]: d[q[1][0].decode()] = [float(x) for x in q[1][4:] if isinstance(x, (int, float))]
    return d
models = {i: n for i, n in things.items() if n[0] == "Model"}; own = {i: values(n) for i, n in models.items()}; up = {}; curves = {}; holds = {}
for c in top["Connections"][2]:
    kind, a, b = c[1][:3]
    if a in models and b in models: up[a] = b
    if kind == b"OP" and things.get(a, (0,))[0] == "AnimationCurveNode" and b in models: holds[a] = (b, c[1][3].decode())
for c in top["Connections"][2]:
    kind, a, b = c[1][:3]
    if kind == b"OP" and things.get(a, (0,))[0] == "AnimationCurve" and b in holds: curves[holds[b] + (c[1][3].decode()[-1],)] = (np.array(get(things[a], "KeyTime")[1][0]) / 46186158000., np.array(get(things[a], "KeyValueFloat")[1][0], float))
def euler(v):          # x first, then y, then z
    x, y, z = np.radians(v); cx, sx, cy, sy, cz, sz = np.cos(x), np.sin(x), np.cos(y), np.sin(y), np.cos(z), np.sin(z)
    return np.array([[cz, -sz, 0], [sz, cz, 0], [0, 0, 1]]) @ np.array([[cy, 0, sy], [0, 1, 0], [-sy, 0, cy]]) @ np.array([[1, 0, 0], [0, cx, -sx], [0, sx, cx]])
def at(i, what, t, rest): return np.array([np.interp(t, *curves[(i, what, a)]) if t is not None and (i, what, a) in curves else rest[k] for k, a in enumerate("XYZ")])
def world(i, t, memo):
    if i not in models: return np.eye(3), np.zeros(3)
    if i not in memo:
        R, P = world(up.get(i), t, memo); d = own[i]; pre = euler(d.get("PreRotation", [0, 0, 0])); turn = euler(at(i, "Lcl Rotation", t, d.get("Lcl Rotation", [0, 0, 0])) if t is not None else [0, 0, 0])
        memo[i] = (R @ pre @ turn, P + R @ at(i, "Lcl Translation", t, d.get("Lcl Translation", [0, 0, 0])))
    return memo[i]
def quat(m):
    w = np.sqrt(max(0, 1 + m[0, 0] + m[1, 1] + m[2, 2])) / 2; x = np.copysign(np.sqrt(max(0, 1 + m[0, 0] - m[1, 1] - m[2, 2])) / 2, m[2, 1] - m[1, 2]); y = np.copysign(np.sqrt(max(0, 1 - m[0, 0] + m[1, 1] - m[2, 2])) / 2, m[0, 2] - m[2, 0]); z = np.copysign(np.sqrt(max(0, 1 - m[0, 0] - m[1, 1] + m[2, 2])) / 2, m[1, 0] - m[0, 1])
    return x, -y, -z, w          # the side is turned round, as Unity does with these files
bones = {"Hips": "Hips", "Spine": "Spine", "Spine1": "Chest", "Spine2": "UpperChest", "Neck": "Neck", "Head": "Head"}
for s in ("Left", "Right"): bones |= {s + "Shoulder": s + "Shoulder", s + "Arm": s + "UpperArm", s + "ForeArm": s + "LowerArm", s + "Hand": s + "Hand", s + "UpLeg": s + "UpperLeg", s + "Leg": s + "LowerLeg", s + "Foot": s + "Foot", s + "ToeBase": s + "Toes"}
ids = {bones[k]: i for i, n in models.items() for k in [name(n).replace("mixamorig", "")] if k in bones}
end = max(k[0][-1] for k in curves.values()); rest = {}; [world(i, None, rest) for i in ids.values()]; high = rest[ids["Hips"]][1][1]; n = int(round(end * 30)) + 1
print("bones", len(ids), "seconds", round(end, 2), "hips as she stands", round(high, 1)); low = []
with open(out, "wb") as f:
    f.write(struct.pack("<ifi", n, end, len(ids)))
    for k in ids: f.write(struct.pack("<B", len(k)) + k.encode())
    for q in range(n):
        now = {}; [world(i, q / 30, now) for i in ids.values()]; h = now[ids["Hips"]][1][1] / high; low.append(h); f.write(struct.pack("<f", h))
        for i in ids.values(): f.write(struct.pack("<4f", *quat(now[i][0] @ rest[i][0].T)))
print("height of the hips, every fifth of a second", [round(x, 2) for x in low[::6]])
