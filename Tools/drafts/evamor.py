"""draft.py <worktree> <eva|mor> <out.jpg>   the clothes and hair of a sister without Blender: the grown body with arms out, four views, light from TONE. Only for finding mistakes early."""
import ast, math, sys, os
import numpy as np, cv2
R, WHO, OUT = sys.argv[1:4]; here = R + "/Tools"
class Vector:
    __slots__ = ("v",)
    def __init__(s, v=(0, 0, 0)): s.v = np.array([float(c) for c in v])
    x = property(lambda s: float(s.v[0]), lambda s, a: s.v.__setitem__(0, a)); y = property(lambda s: float(s.v[1]), lambda s, a: s.v.__setitem__(1, a)); z = property(lambda s: float(s.v[2]), lambda s, a: s.v.__setitem__(2, a))
    def __iter__(s): return iter(s.v)
    def __getitem__(s, i): return float(s.v[i])
    def __len__(s): return 3
    def __add__(s, o): return Vector(s.v + np.array(tuple(o)))
    __radd__ = lambda s, o: s if o == 0 else Vector(s.v + np.array(tuple(o)))
    def __sub__(s, o): return Vector(s.v - np.array(tuple(o)))
    def __mul__(s, k): return Vector(s.v * k)
    __rmul__ = __mul__
    def __truediv__(s, k): return Vector(s.v / k)
    def __neg__(s): return Vector(-s.v)
    def dot(s, o): return float(s.v @ o.v)
    def cross(s, o): return Vector(np.cross(s.v, o.v))
    length = property(lambda s: float(np.linalg.norm(s.v)))
    def normalized(s): n = np.linalg.norm(s.v); return Vector(s.v / n if n else s.v)
    def lerp(s, o, t): return Vector(s.v + (o.v - s.v) * t)
    def copy(s): return Vector(s.v)
class Matrix:
    @staticmethod
    def Identity(n): return Matrix()
    def __matmul__(s, v): return v
G = dict(FORM=2, math=math, np=np, os=os, Vector=Vector, Matrix=Matrix, here=here)
def take(file, names=None, skip=()):
    for n in ast.parse(open(f"{here}/{file}", encoding="utf-8").read()).body:
        have = [n.name] if isinstance(n, (ast.FunctionDef, ast.ClassDef)) else [t.id for q in getattr(n, "targets", []) for t in (q.elts if isinstance(q, ast.Tuple) else [q]) if isinstance(t, ast.Name)]
        if have and any(h in names for h in have): exec(compile(ast.Module([n], []), file, "exec"), G)
take("hero_base.py", "MID SIZE skull deg eased step SPINE trunk pelvis between arm leg rigid along HEADW V F C K W S P add loft FLAT TONE shade onhead sweep strand sharp frames tube slab ball box LOW WHOLE SIZES LESS longer curve small_trunk small_leg small_arm".split())
J = dict(Shoulder=(.024, .026, 1.341), UpperArm=(.105, .023, 1.331), LowerArm=(.352, .023, 1.331), Hand=(.583, .022, 1.331), UpperLeg=(.083, 0, .87), LowerLeg=(.083, .011, .482), Foot=(.083, .04, .113)); Q = dict(Shoulder=(.022, .02, 1.09), UpperArm=(.092, .019, 1.081), LowerArm=(.297, .019, 1.081), Hand=(.489, .019, 1.081), UpperLeg=(.078, -.001, .68), LowerLeg=(.078, .008, .386), Foot=(.078, .03, .105))
G["JOINT"] = {f"J_Bip_{k}_{n}": Vector((s * x, y, z)) for s, k in ((1, "L"), (-1, "R")) for n, (x, y, z) in J.items()}
low_ = {f"J_Bip_{k}_{n}": Vector((s * x, y, z)) for s, k in ((1, "L"), (-1, "R")) for n, (x, y, z) in Q.items()}; G["stand"] = lambda n: low_["J_Bip_" + n]; G["SMALL"] = {n: (p, .83) for n, p in low_.items()}
G["TZ"], G["SZ"] = [.87, .985, 1.10, 1.21, 1.385, 1.432], [.68, .79, .88, .972, 1.112, 1.194]
G["heights"] = np.linspace(.12, .77, 27); h = G["heights"]; G["table"] = np.stack([h * 0 + .083, h * 0 + .012, np.interp(h, [.12, .30, .48, .62, .77], [.030, .047, .045, .058, .071]), np.interp(h, [.12, .30, .48, .62, .77], [.036, .054, .049, .066, .082])], 1)
EVA = WHO != "mor"; ANGEL = WHO == "angel"; G.update(EVA=EVA, ANGEL=ANGEL, WHO=WHO, SCALE=1 if EVA else .892)
take("make_evamor.py", "SHADED COLOURS NAMES mix Z around front SKTOP FOLDS FOLD skirt cloth_line curl mane HAIRROW WIDE_ OVER fall_ MANE LOCKS CHEST RIBBONS FIST ARMX CUT SKLOW RUFFLE HEMW HEMF HEMB SPIRITS SPIRIT spirit WING wing QUILLS FANS".split() + ["TRUNK"])
if ANGEL: exec(next(l for l in open(f"{here}/make_evamor.py", encoding="utf-8").read().split("\n") if l.startswith("if ANGEL: SHADED")), G)
src = open(f"{here}/make_evamor.py", encoding="utf-8").read()
if not EVA: exec(next(l for l in src.split("\n") if l.startswith("if not EVA: TRUNK")), G); G["Z"] = [r[0] for r in G["TRUNK"]]; take("make_evamor.py", ["CHEST", "RIBBONS"])
for l in src.split("\n"):
    if l.startswith("for s, k in") and "Hair_lock_long" in l: exec(l, G)
G["ARMT"] = np.array([(.022, 1.331, .024, .019)] * len(G["ARMX"]))
bone = {f"Cloth_Skirt_{i}_{j}" for i in range(10) for j in range(3)} | {"Hair_tail_0"} | {f"Hair_tail_{k}_{i}" for k in "RML" for i in range(len(G["MANE"]) - 2)} | {f"{n}_{i}" for n, p in G["LOCKS"].items() for i in range(len(p) - 1)} | {f"{n}_{i}" for n, (_, p) in G["RIBBONS"].items() for i in range(len(p) - 1)} | {f"Spirit_{i}" for i in range(8)} | {f"Wing_{k}_{i}" for k in "LR" for i in range(4)} | {f"Wing_{k}_Fan_{i}" for k in "LR" for i in range(5)}
code = compile(open(f"{here}/evamor_parts.py", encoding="utf-8").read(), "evamor_parts.py", "exec")
for low in (False, True):
    for n in "VFCKWSP": G[n] = []
    G["TONE"].clear(); G["LOW"] = low; exec(code, G); print(WHO, "low" if low else "full", "triangles", sum(len(f) - 2 for f in G["F"]), "unknown bones", {b for w in G["W"] for b in w if not b.startswith(("J_Bip", "Fix_")) and b not in bone})
    cnt = {}
    for f in G["F"]:
        for a, b in zip(f, f[1:] + f[:1]): cnt[min(a, b), max(a, b)] = cnt.get((min(a, b), max(a, b)), 0) + 1
    print("  open edges", sum(c != 2 for c in cnt.values()), "corners in the fight", len([1 for p, r in zip(G["V"], G["P"]) if callable(r) and r(Vector(p))]))
    by = {}
    for c, f in zip(G["C"], G["F"]): by[c] = by.get(c, 0) + len(f) - 2
    print("  ", by)
V = np.array(G["V"]); tri = [(f[0], f[i], f[i + 1], c) for f, c in zip(G["F"], G["C"]) for i in range(1, len(f) - 1)]; T = np.array([t[:3] for t in tri]); col = {n: [np.array([int(c[k:k + 2], 16) for k in (4, 2, 0)], float) for c in v] for n, v in G["SHADED"].items()}; tone = np.array([G["TONE"].get(i, .55) for i in range(len(V))])
def view(d, up=(0, 0, 1), mid=(0, 0, .98), high=1.75, size=900):
    d = np.array(d, float); d /= np.linalg.norm(d); r = np.cross(up, d); r /= np.linalg.norm(r); u = np.cross(d, r); p = V - mid; k = size / high; x = size / 2 + p @ r * k; y = size / 2 - p @ u * k; z = p @ d; im = np.full((size, size, 3), (140, 151, 142), np.uint8)
    n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-12; n *= np.sign(n @ d)[:, None]; lit = n @ (d * .5 + r * .35 + u * .75) / 1.0
    for i in np.argsort(z[T].mean(1)):
        a, b, c = T[i]; base, dark, light = col[tri[i][3]]; t = tone[[a, b, c]].mean() * .75 + .25 * (lit[i] > .25); q = dark + (base - dark) * min(1, t / .5) + (light - base) * max(0, (t - .6) / .4); cv2.fillConvexPoly(im, np.int32([[x[j] * 16, y[j] * 16] for j in (a, b, c)]), q.tolist(), cv2.LINE_AA, 4)
    return im
far = 2.6 if ANGEL else 1.75; sheet = np.hstack([view((0, -1, 0), high=far), view((1, 0, 0), high=far), view((0, 1, 0), high=far)]); two = np.hstack([view((0, -1, .02), mid=(0, 0, 1.53), high=.62), view((-.62, -.78, .1), mid=(0, 0, 1.53), high=.62), view((-.35, -.62, .69), high=far)]); cv2.imwrite(OUT, np.vstack([sheet, two]))
