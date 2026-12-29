"""wolf.py out.bin: a plain stand-in for the dark wolf, until the Model lead's body is there: the bones of Teams/work/evamor-2.md with simple tubes on them, in the format of mesh.py. For the checks and pictures of the simulator only (Wolf.cs)."""
import struct, sys, numpy as np
V = lambda *a: np.array(a, float); B = {}; P = {}
def bone(n, up, *at): B["Wolf_" + n] = V(*at); P["Wolf_" + n] = "Wolf_" + up if up else ""
bone("Root", "", 0, 0, 0); bone("Hips", "Root", 0, .98, -.52); bone("Spine_0", "Hips", 0, 1, -.30); bone("Spine_1", "Spine_0", 0, 1, -.02); bone("Chest", "Spine_1", 0, .98, .22)
bone("Neck_0", "Chest", 0, 1.04, .46); bone("Neck_1", "Neck_0", 0, 1.13, .62); bone("Head", "Neck_1", 0, 1.22, .77); bone("Jaw", "Head", 0, 1.16, .84)
for k, s in (("_L", -1), ("_R", 1)):
    bone("Ear" + k, "Head", .07 * s, 1.31, .80)
    bone("Shoulder" + k, "Chest", .10 * s, 1.04, .32); bone("UpperArm" + k, "Shoulder" + k, .13 * s, .78, .46); bone("LowerArm" + k, "UpperArm" + k, .14 * s, .56, .30); bone("Hand" + k, "LowerArm" + k, .14 * s, .20, .35); bone("Fingers" + k, "Hand" + k, .14 * s, .05, .38)
    bone("Thigh" + k, "Hips", .11 * s, .92, -.50); bone("Shin" + k, "Thigh" + k, .13 * s, .60, -.33); bone("Hock" + k, "Shin" + k, .13 * s, .29, -.63); bone("Toes" + k, "Hock" + k, .13 * s, .05, -.57)
for i in range(6): bone(f"Tail_{i}", f"Tail_{i-1}" if i else "Hips", 0, 1.0 - .035 * i, -.66 - .11 * i)
for c in range(8):
    a = 2 * np.pi * c / 8; out = V(-np.sin(a), np.cos(a), 0)
    for r in range(3): bone(f"Mane_{c}_{r}", f"Mane_{c}_{r-1}" if r else "Neck_0", *(V(0, 1.06, .50) + out * (.13 + .045 * r) + V(0, 0, -.10 * r)))
names = list(B); pts, wi, ww, tris, tint = [], [], [], [], []
def tube(n, a, b, ra, rb, colour, flat=1.0, N=8):
    """round the line from a to b, all of it on the bone n; flat: how wide against how high"""
    a, b = V(*a), V(*b); w = (b - a) / np.linalg.norm(b - a); side = np.cross(w, V(0, 1, 0) if abs(w[1]) < .9 else V(0, 0, 1)); side /= np.linalg.norm(side); up = np.cross(side, w); base = len(pts); rings = [(-.35, .6), (0, 1), (.5, None), (1, 1), (1.0, .6)]
    for t, f in rings:
        r = ra + (rb - ra) * min(1, max(0, t)); r *= 1 if f is None else f; at = a + (b - a) * min(1, max(0, t)) + w * ((-ra * .6) if t < 0 else rb * .6 if t == 1.0 and f == .6 else 0)
        for k in range(N): q = 2 * np.pi * k / N; pts.append(at + side * np.cos(q) * r * flat + up * np.sin(q) * r); wi.append([names.index("Wolf_" + n), 0, 0, 0]); ww.append([1, 0, 0, 0])
    R = len(rings)
    for i in range(R - 1):
        for k in range(N): p, q = base + i * N + k, base + i * N + (k + 1) % N; tris.extend([(p, q, q + N), (p, q + N, p + N)]); tint.extend([colour, colour])
    for i, s in ((0, -1), (R - 1, 1)):
        for k in range(1, N - 1): o = base + i * N; tris.append((o, o + k, o + k + 1)); tint.append(colour)
dark, mid, pale = (54, 48, 66), (78, 70, 96), (150, 130, 190); at = lambda n: B["Wolf_" + n]
tube("Hips", at("Hips") + V(0, -.04, -.12), at("Spine_0"), .15, .16, dark); tube("Spine_0", at("Spine_0") - V(0, .02, 0), at("Spine_1"), .155, .17, dark); tube("Spine_1", at("Spine_1") - V(0, .03, 0), at("Chest"), .17, .20, dark); tube("Chest", at("Chest") - V(0, .05, .02), at("Neck_0") - V(0, .03, 0), .205, .16, dark)
tube("Neck_0", at("Neck_0"), at("Neck_1"), .14, .115, mid); tube("Neck_1", at("Neck_1"), at("Head"), .115, .10, mid); tube("Head", at("Head") - V(0, 0, .03), at("Head") + V(0, 0, .12), .105, .08, dark); tube("Head", at("Head") + V(0, -.02, .12), at("Head") + V(0, -.06, .34), .055, .035, mid); tube("Jaw", at("Jaw"), at("Jaw") + V(0, -.04, .24), .035, .022, pale)
for s in (-1, 1): tube("Head", at("Head") + V(.06 * s, .03, .11), at("Head") + V(.07 * s, .03, .13), .016, .016, (240, 60, 90))
for k in ("_L", "_R"):
    tube("Ear" + k, at("Ear" + k) - V(0, .03, 0), at("Ear" + k) + V(0, .11, -.01), .04, .008, mid); c = dark if k == "_L" else mid
    tube("Shoulder" + k, at("Shoulder" + k) - V(0, .06, 0), at("UpperArm" + k), .10, .08, c, .7); tube("UpperArm" + k, at("UpperArm" + k), at("LowerArm" + k), .08, .055, c); tube("LowerArm" + k, at("LowerArm" + k), at("Hand" + k), .055, .035, c); tube("Hand" + k, at("Hand" + k), at("Fingers" + k), .036, .036, c); tube("Fingers" + k, at("Fingers" + k) - V(0, .01, .02), at("Fingers" + k) + V(0, -.015, .08), .042, .03, pale)
    tube("Thigh" + k, at("Thigh" + k), at("Shin" + k), .12, .07, c, .7); tube("Shin" + k, at("Shin" + k), at("Hock" + k), .065, .035, c); tube("Hock" + k, at("Hock" + k), at("Toes" + k), .034, .034, c); tube("Toes" + k, at("Toes" + k) - V(0, .01, .02), at("Toes" + k) + V(0, -.015, .08), .04, .03, pale)
for i in range(6): tube(f"Tail_{i}", at(f"Tail_{i}"), at(f"Tail_{i}") + V(0, -.035, -.11), .04 + .012 * min(i, 3), .045 + .012 * min(i + 1, 3) - .05 * (i == 5), mid, 1, 6)
for c in range(8):
    for r in range(3): a = at(f"Mane_{c}_{r}"); b = at(f"Mane_{c}_{r+1}") if r < 2 else a + (a - at(f"Mane_{c}_1")); tube(f"Mane_{c}_{r}", a, b, .055 - .012 * r, .043 - .016 * r, mid, 1, 5)
S = lambda s: bytes([len(s)]) + s.encode(); o = struct.pack("<iii", len(names), len(pts), len(tris))
for n in names: o += S(n) + S(P[n]) + struct.pack("<3f", *B[n])
open(sys.argv[1], "wb").write(o + np.array(pts, "<f4").tobytes() + np.array(wi, "<i4").tobytes() + np.array(ww, "<f4").tobytes() + np.array(tris, "<i4").tobytes() + np.array(tint, "u1").tobytes()); print(len(names), "bones,", len(tris), "triangles")
