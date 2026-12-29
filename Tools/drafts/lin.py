"""lin.py <worktree> lin <out.jpg> [two|round|head]   Lin's clothes and hair without Blender: the grown body with arms out, four views, light from TONE; her face comes from the finished Assets/Design/Hero.fbx (its eyes as plain fields of colour). Only for finding mistakes early."""
import ast, math, sys, os, io, contextlib
import numpy as np
from PIL import Image, ImageDraw
R, WHO, OUT = sys.argv[1:4]; WHAT_ = sys.argv[4:]; here = R + "/Tools"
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
    def __init__(s, m): s.m = np.array(m, float)
    @staticmethod
    def Identity(n): return Matrix(np.eye(3))
    @staticmethod
    def Rotation(t, n, axis):
        c, q = math.cos(t), math.sin(t); return Matrix({"X": [[1, 0, 0], [0, c, -q], [0, q, c]], "Y": [[c, 0, q], [0, 1, 0], [-q, 0, c]], "Z": [[c, -q, 0], [q, c, 0], [0, 0, 1]]}[axis])
    def __matmul__(s, o): return Matrix(s.m @ o.m) if isinstance(o, Matrix) else Vector(s.m @ np.array(tuple(o)))
G = dict(FORM=2, math=math, np=np, os=os, Vector=Vector, Matrix=Matrix, here=here)
def take(file, names=None, skip=()):
    for n in ast.parse(open(f"{here}/{file}", encoding="utf-8").read()).body:
        have = [n.name] if isinstance(n, (ast.FunctionDef, ast.ClassDef)) else [t.id for q in getattr(n, "targets", []) for t in (q.elts if isinstance(q, ast.Tuple) else [q]) if isinstance(t, ast.Name)]
        if have and any(h in names for h in have): exec(compile(ast.Module([n], []), file, "exec"), G)
take("hero_face.py", ["chain_at"]); take("hero_base.py", "MID SIZE skull deg eased step SPINE trunk pelvis between arm leg rigid along HEADW V F C K W S P add loft FLAT TONE shade onhead sweep strand sharp frames tube slab ball box LOW WHOLE SIZES LESS longer curve small_trunk small_leg small_arm".split())
J = dict(Shoulder=(.024, .026, 1.341), UpperArm=(.105, .023, 1.331), LowerArm=(.352, .023, 1.331), Hand=(.583, .022, 1.331), UpperLeg=(.083, 0, .87), LowerLeg=(.083, .011, .482), Foot=(.083, .04, .113)); Q = dict(Shoulder=(.022, .02, 1.09), UpperArm=(.092, .019, 1.081), LowerArm=(.297, .019, 1.081), Hand=(.489, .019, 1.081), UpperLeg=(.078, -.001, .68), LowerLeg=(.078, .008, .386), Foot=(.078, .03, .105))
G["JOINT"] = {f"J_Bip_{k}_{n}": Vector((s * x, y, z)) for s, k in ((1, "L"), (-1, "R")) for n, (x, y, z) in J.items()}
low_ = {f"J_Bip_{k}_{n}": Vector((s * x, y, z)) for s, k in ((1, "L"), (-1, "R")) for n, (x, y, z) in Q.items()}; G["stand"] = lambda n: low_["J_Bip_" + n]; G["SMALL"] = {n: (p, .83) for n, p in low_.items()}
G["TZ"], G["SZ"] = [.87, .985, 1.10, 1.21, 1.385, 1.432], [.68, .79, .88, .972, 1.112, 1.194]
G["heights"] = np.linspace(.12, .77, 27); h = G["heights"]; G["table"] = np.stack([h * 0 + .083, h * 0 + .012, np.interp(h, [.12, .30, .48, .62, .77], [.030, .047, .045, .058, .071]), np.interp(h, [.12, .30, .48, .62, .77], [.036, .054, .049, .066, .082])], 1)
take("make_red.py", "SPOT TRUNK Z around front COATTOP COATHEM coat COATU GATHER LOOSE PARTING FRINGE STRANDS CHAINS BRAID COLOURS NAMES LIT".split())
src = ast.parse(open(f"{here}/make_red.py", encoding="utf-8").read())
G["LOOSE"] = []
for n in src.body:
    if isinstance(n, ast.For) and "LOOSE" in ast.unparse(n): exec(compile(ast.Module([n], []), "make_red.py", "exec"), G)
take("make_red.py", ["CHAINS"]); shades = {k: (c, *G["LIT"].get(k, ("%02x%02x%02x" % tuple(int(int(c[i:i + 2], 16) * .6) for i in (0, 2, 4)), "%02x%02x%02x" % tuple(min(255, int(int(c[i:i + 2], 16) * 1.2)) for i in (0, 2, 4))))) for k, c in G["COLOURS"].items()}; G["SHADED"] = shades
G["table"] = np.concatenate([G["table"]], 1); bone = {f"{n}_{i}" for n, p in G["CHAINS"].items() for i in range(len(p) - 1)} | {f"Hair_tail_{i}" for i in range(8)} | {f"Cloth_Skirt_{c}_{r}" for c in range(8) for r in range(4)}
SMALL_ = G["SMALL"]; code = compile(open(f"{here}/red_parts.py", encoding="utf-8").read(), "red_parts.py", "exec")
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
V = np.array(G["V"]); tri = [(f[0], f[i], f[i + 1], c) for f, c in zip(G["F"], G["C"]) for i in range(1, len(f) - 1)]; T = np.array([t[:3] for t in tri]); col = {n: [np.array([int(c[k:k + 2], 16) for k in (0, 2, 4)], float) for c in v] for n, v in G["SHADED"].items()}; tone = np.array([G["TONE"].get(i, .55) for i in range(len(V))])
# the finished face, grown back from the smaller head of the file (smaller_head in hero_base.py), as triangles with one colour each
argv = sys.argv; sys.argv = ["mesh.py", R + "/Assets/Design/Hero.fbx", R + "/Assets/Design/materials.txt", "-"]; g_ = {"__name__": "x"}
with contextlib.redirect_stdout(io.StringIO()): exec(compile("\n".join(open(R + "/Tools/sim/mesh.py", encoding="utf-8").read().split("\n")[:60]), "mesh.py", "exec"), g_)
fp = min(g_["pts"], key=lambda a: np.ptp(a[:, 1])); at_ = 0
for a in g_["pts"]:
    if a is fp: break
    at_ += len(a)
fp = np.stack([-fp[:, 0], -fp[:, 2], fp[:, 1]], 1); hd = np.array([0, .02, 1.432]); fp = hd + (fp - hd) / .88
FT = np.array([(*np.array(t) - at_, i) for i, t in enumerate(g_["tris"]) if at_ <= t[0] < at_ + len(fp)]); FC = np.array(g_["tints"], float)[FT[:, 3], :3]; FT = FT[:, :3]; print("face", fp.min(0).round(3), fp.max(0).round(3))
VV = np.concatenate([V, fp]); TT = np.concatenate([T, FT + len(V)])
def view(d, up=(0, 0, 1), mid=(0, 0, .98), high=1.75, size=900):
    d = np.array(d, float); d /= np.linalg.norm(d); r = np.cross(up, d); r /= np.linalg.norm(r); u = np.cross(d, r); p = VV - mid; big = size * 2; k = big / high; x = big / 2 + p @ r * k; y = big / 2 - p @ u * k; z = p @ d; im = Image.new("RGB", (big, big), (142, 151, 140)); pen = ImageDraw.Draw(im)
    n = np.cross(VV[TT[:, 1]] - VV[TT[:, 0]], VV[TT[:, 2]] - VV[TT[:, 0]]); n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-12; n *= np.sign(n @ d)[:, None]; lit = n @ (d * .5 + r * .35 + u * .75)
    # a buffer of depth, not a sorted list: long strands would otherwise show through each other
    buf = np.full((big, big), -9., np.float32); px = np.asarray(im).astype(np.float32).copy()
    for i in range(len(TT)):
        a, b, c = TT[i]; xs, ys = x[[a, b, c]], y[[a, b, c]]; x0, x1, y0, y1 = max(0, int(xs.min())), min(big - 1, int(xs.max()) + 1), max(0, int(ys.min())), min(big - 1, int(ys.max()) + 1)
        if x0 > x1 or y0 > y1: continue
        det = (ys[1] - ys[2]) * (xs[0] - xs[2]) + (xs[2] - xs[1]) * (ys[0] - ys[2])
        if abs(det) < 1e-9: continue
        Y, X = np.mgrid[y0:y1 + 1, x0:x1 + 1]; l0 = ((ys[1] - ys[2]) * (X - xs[2]) + (xs[2] - xs[1]) * (Y - ys[2])) / det; l1 = ((ys[2] - ys[0]) * (X - xs[2]) + (xs[0] - xs[2]) * (Y - ys[2])) / det; l2 = 1 - l0 - l1; D = l0 * z[a] + l1 * z[b] + l2 * z[c]
        cut_ = buf[y0:y1 + 1, x0:x1 + 1]; ok = (l0 >= -.001) & (l1 >= -.001) & (l2 >= -.001) & (D > cut_)
        if not ok.any(): continue
        if i < len(T): base, dark, light = col[tri[i][3]]; t = (l0 * tone[a] + l1 * tone[b] + l2 * tone[c]) * .75 + .25 * (lit[i] > .25); q = dark + (base - dark) * np.clip(t / .5, 0, 1)[..., None] + (light - base) * np.clip((t - .6) / .4, 0, 1)[..., None]
        else: q = np.broadcast_to(FC[i - len(T)] * (.86 + .14 * (lit[i] > .25)), (*D.shape, 3))
        cut_[ok] = D[ok]; px[y0:y1 + 1, x0:x1 + 1][ok] = q[ok]
    edge = np.zeros_like(buf, bool)
    for ax in (0, 1): df = np.abs(np.diff(buf, axis=ax)) > .012; edge[(slice(1, None), slice(None)) if ax == 0 else (slice(None), slice(1, None))] |= df
    px[edge] *= .35; return np.asarray(Image.fromarray(np.clip(px, 0, 255).astype(np.uint8)).resize((size, size), Image.LANCZOS))
# which pictures: round (three sides), head (three close views), two (whole, front and game). Each is a run of its own, so that they can be drawn side by side.
WHAT = (WHAT_ or ["two"])[0]; head_ = dict(mid=(0, 0, 1.53), high=.62)
pics = dict(round=lambda: [view((0, -1, 0)), view((1, 0, 0)), view((0, 1, 0))], head=lambda: [view((0, -1, .02), **head_), view((-.62, -.78, .1), **head_), view((-.36, -.62, .70), **head_)],
            two=lambda: [view((0, -1, 0), mid=(0, 0, .86), high=1.85), view((-.36, -.62, .70), mid=(0, 0, .86), high=1.85)])[WHAT]()
Image.fromarray(np.hstack(pics)).save(OUT, quality=92)
