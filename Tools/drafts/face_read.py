import sys, math, io, contextlib, numpy as np, cv2
F, OUT = sys.argv[1:3]; sys.argv = ["mesh.py", F + "/Hero.fbx", F + "/materials.txt", "Logs/chin.bin"]; g = {"__name__": "x"}
with contextlib.redirect_stdout(io.StringIO()): exec(compile("\n".join(open("Tools/sim/mesh.py", encoding="utf-8").read().split("\n")[:60]), "mesh.py", "exec"), g)
P = np.concatenate(g["pts"]); T = np.array(g["tris"]); C = np.array(g["tints"])[:, :3]; P = np.stack([-P[:, 0], -P[:, 2], P[:, 1]], 1)      # as in Blender: she looks to -Y
st = np.cumsum([0] + [len(p) for p in g["pts"]]); face = None
for i in range(len(g["pts"])):
    a = P[st[i]:st[i + 1]]; print("mesh", i, len(a), a.min(0).round(3), a.max(0).round(3))
    if face is None or np.ptp(a[:, 2]) < np.ptp(P[st[face]:st[face + 1], 2]): face = i
lo, hi = st[face], st[face + 1]; f = T[(T[:, 0] >= lo) & (T[:, 0] < hi)] - lo; c = C[(T[:, 0] >= lo) & (T[:, 0] < hi)]; V = P[lo:hi]
np.savez("Logs/face.npz", V=V, f=f, c=c, neck=P[st[1 - face]:st[2 - face]] if len(st) == 3 else P[:0]); print("face", len(V), V.min(0).round(4), V.max(0).round(4))
