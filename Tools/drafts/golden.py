"""golden.py <worktree> <folder for pictures> [sheet.png]   The soldiers of the golden kingdom without Blender: the shapes of golden_parts.py on the skeleton of Assets/Design/Hero.fbx,
posed with the sums of play_moves.py, painted as make_unquiet.py paints them (roughly: no ray casts), with a line round them, beside the same figures of the sheet.
Writes draft-<kind>.jpg and draft-small.jpg (150 pixels high, from the camera of the fight) and prints the checks: edges, weights, triangles, fields, reaches and how far the shield stays
from the body. Only for finding mistakes early."""
import math, os, re, sys, contextlib, io
import numpy as np
from PIL import Image, ImageDraw, ImageOps
R, OUT = sys.argv[1:3]; SHEET = (sys.argv[3:] or ["D:/AnimeArt/HeroGacha/enemies/golden/soldiers-sheet.png"])[0]
sys.argv = ["mesh.py", R + "/Assets/Design/Hero.fbx", R + "/Assets/Design/materials.txt", "-"]; g = {"__name__": "x"}
exec(compile(open(R + "/Tools/sim/mesh.py", encoding="utf-8").read(), "mesh.py", "exec"), g)
at, unit_, parent = g["at"], g["k_"], g["parent"]
sys.path.insert(0, R + "/Tools"); sys.dont_write_bytecode = True
import unquiet_parts as parts, golden_parts as gold

# ---------------------------------------------------------------- the skeleton, as Blender would hand it over: z up, the front looks to -y, their left is +x
JOINT = {n: np.array((at[n][0] * unit_, -at[n][2] * unit_, at[n][1] * unit_), float) for n in at}
def chain(n):
    out = []
    while n: out.append(n); n = parent.get(n)
    return out
names = set().union(*(chain(n) for n in at if n.startswith(("J_Bip_", "J_Adj_", "Fix_"))))
names = [n for n in sorted(names, key=lambda n: (len(chain(n)), n)) if n in JOINT]
class Bone:
    def __init__(self, name, parent_): self.name, self.parent = name, parent_
bones = {}
for n in names: bones[n] = Bone(n, bones.get(parent.get(n)))
class Rig:
    class data: bones = list(bones.values())
joints = {n[6:]: tuple(map(float, JOINT[n])) for n in names if n.startswith("J_Bip_")}
small = {}
for b in Rig.data.bones:
    up = small.get(b.parent.name) if b.parent else None; size = parts.SIZE.get(b.name[6:]) if b.name.startswith("J_Bip_") else None; size = size or (up[1] if up else 1)
    small[b.name] = (up[0] + (JOINT[b.name] - JOINT[b.parent.name]) * up[1] if up else JOINT[b.name].copy(), size)
floor = small["J_Bip_L_Foot"][0][2] - JOINT["J_Bip_L_Foot"][2] * small["J_Bip_L_Foot"][1]
ns = dict(np=np, math=math, os=os, here=R + "/Tools", JOINT=JOINT, SMALL=small, floor_=floor, rig=Rig)
code = open(R + "/Tools/play_moves.py", encoding="utf-8").read(); exec(compile(code[:code.index("# ---------------------------------------------------------------- what swings")], "play_moves.py", "exec"), ns)
TO, body = ns["TO"], ns["Body"](True)

def arrays(d): return {a: np.array(v, float) if isinstance(v, tuple) else v for a, v in d.items()}
def stance(kind, key="Guard"): return dict(ns["STILL"][key], **arrays(parts.STANCE[kind]))
def blocking(hip):
    """The guard's block stance as the game has it (the Soldiers lead's numbers)."""
    return dict(ns["STILL"]["Guard"], **arrays(dict(hip=(-.02, hip), pelvis=6, chest=12, turn=42, twist=34, lead=(.60, -.02, .12), leadElbow=(-.1, -.6, -1), rear=(-.02, -.06, .56), rearElbow=(-1, -.1, .7),
                                                    leadFoot=(.40, 0, -.10), rearFoot=(-.40, 0, .10), rearHeel=14, leadKnee=(1, 0, .2), rearKnee=(.2, 0, 1))))
# a quiet stand like that of the sheet, only to lay the pictures beside each other
QUIET = dict(ns["STILL"]["Guard"], **arrays(dict(hip=(0, .97), pelvis=0, chest=0, turn=0, twist=0, lead=(.10, -.78, -.56), leadElbow=(-.3, -.3, -1), rear=(.14, -.74, .60), rearElbow=(-.3, -.3, 1),
                                                leadFoot=(0, 0, -.25), rearFoot=(0, 0, .25), leadKnee=(1, 0, -.12), rearKnee=(1, 0, .12), rearHeel=0, leadHeel=0)))

def turned_so(bone, rest, goal):
    """Turns a bone so that two directions of the standing body (the second is squared to the first) look where they should."""
    def basis(a, b): a = a / np.linalg.norm(a); b = b - a * (a @ b); b /= np.linalg.norm(b); return np.stack((a, b, np.cross(a, b)), 1)
    M = basis(*map(np.array, goal)) @ basis(*map(np.array, rest)).T; body.put("J_Bip_" + bone, TO.T @ M @ TO)
def quiet_hands(kind):
    """The sheet's way of holding: the shield upright at his side, sword and mace out to the side and down, the spear upright."""
    if kind == "goldguard":
        turned_so("L_UpperArm", ((1., 0, 0), (0, 0, 1.)), ((.80, .02, -.60), (.60, 0, .80))); turned_so("L_LowerArm", ((1., 0, 0), (0, 0, 1.)), ((.45, -.89, -.05), (0, 0, 1.)))
        turned_so("R_Hand", ((-math.sin(1.0), -math.cos(1.0), 0), (0, 0, 1.)), ((-.90, -.30, -.30), (0, -.7, .7)))
    if kind == "goldspear": turned_so("R_Hand", ((-math.sin(.30), -math.cos(.30), 0), (0, 0, 1.)), ((-.03, -.05, 1.), (0, -1, 0)))
    if kind == "goldcaptain": turned_so("R_Hand", ((-math.sin(1.0), -math.cos(1.0), 0), (0, 0, 1.)), ((-.88, -.30, -.34), (0, -.7, .7)))

def skin(s, V):
    """Where the corners of the file (V) stand in the pose that the body has now, in Blender coordinates."""
    out = np.zeros_like(V)
    for name in sorted({b for w in s.W for b in w}):
        full = "J_Bip_" + name; i = np.array([k for k, w in enumerate(s.W) if name in w]); w = np.array([s.W[k][name] for k in i])
        M = TO @ body.D[full] @ TO.T * body.size[full]; out[i] += ((V[i] - JOINT[full]) @ M.T + TO @ body.at[full]) * w[:, None]
    return out

class Model:
    def __init__(self, kind):
        self.kind = kind; self.s = s = parts.MAKE[kind](joints); self.V = np.array(s.grown()); self.faces = [list(f) for f in s.F]
        # which faces hang together, and all of them looking outwards, as Blender would set them
        edges = {}
        for i, f in enumerate(self.faces):
            for a, b in zip(f, f[1:] + f[:1]): edges.setdefault((min(a, b), max(a, b)), []).append(i)
        self.edges = edges; self.piece = [-1] * len(self.faces); n = 0; fight = np.array(s.V)
        for start in range(len(self.faces)):
            if self.piece[start] >= 0: continue
            todo, have = [start], [start]; self.piece[start] = n
            while todo:
                i = todo.pop(); f = self.faces[i]
                for a, b in zip(f, f[1:] + f[:1]):
                    for k in edges[(min(a, b), max(a, b))]:
                        if self.piece[k] >= 0: continue
                        h = self.faces[k]
                        if (a, b) in zip(h, h[1:] + h[:1]): self.faces[k] = h[::-1]
                        self.piece[k] = n; todo.append(k); have.append(k)
            mid = fight[[c for i in have for c in self.faces[i]]].mean(0)
            if sum(np.dot(fight[f[0]] - mid, np.cross(fight[f[k]] - mid, fight[f[k + 1]] - mid)) for f in (self.faces[i] for i in have) for k in range(1, len(f) - 1)) < 0:
                for i in have: self.faces[i] = self.faces[i][::-1]
            n += 1
        self.T = np.array([(f[0], f[k], f[k + 1]) for f in self.faces for k in range(1, len(f) - 1)]); self.of = np.array([i for i, f in enumerate(self.faces) for k in range(1, len(f) - 1)])
        colours = parts.PALETTE[kind]; self.ramps = []
        for c, h in enumerate(colours):
            base = np.array([int(h[k:k + 2], 16) / 255 for k in (0, 2, 4)]); dark, light = (base, base) if c in parts.PLAIN else (base * (.56, .52, .64), np.clip(base * (1.16, 1.16, 1.14) + .015, 0, 1))
            self.ramps.append(np.stack((dark, base, base, light)))
    def posed(self, pose, hands=False):
        body.pose(pose)
        if hands: quiet_hands(self.kind)
        out = skin(self.s, self.V)
        if hands and self.kind == "goldguard":          # only for the pictures beside the sheet: his arm is too short to hold the shield so far out
            idx = sorted({c for f in shield_of(self) for c in self.s.F[f]}); e, w = np.array(self.s.at("L_LowerArm")), np.array(self.s.at("L_Hand")); mid = (e + w) / 2 + (.04, 0, 0)
            a = math.radians(25); o = np.array((0, math.cos(a), math.sin(a))); up = np.array(gold.UPRIGHT) - o * np.dot(gold.UPRIGHT, o); up /= np.linalg.norm(up); across = np.cross(up, o); q = np.array(self.s.V)[idx] - mid
            face = np.array((.28, -.96, 0)); face /= np.linalg.norm(face); side = np.cross((0, 0, 1.), face)
            out[idx] = np.array((.42, -.06, .60)) + np.outer(q @ across, side) + np.outer(q @ up, (0, 0, 1.)) + np.outer(q @ o - .098, face)
        return out

def picture(m, P, way, wide, high, scale, mid, over=2):
    """P: the corners; way: from the body to the one who looks; a picture of wide x high pixels, scale pixels a metre, mid in its middle."""
    d = np.array(way, float); d /= np.linalg.norm(d); r = np.cross(-d, (0, 0, 1)); r /= np.linalg.norm(r); u = np.cross(r, -d); W, H = wide * over, high * over; k = scale * over
    T = m.T; a, b, c = (P[T[:, i]] for i in range(3)); flat = np.cross(b - a, c - a); N = np.zeros_like(P)
    for i in range(3): np.add.at(N, T[:, i], flat)
    N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-12
    q = P - np.array(mid, float); X = W / 2 + q @ r * k; Y = H / 2 - q @ u * k; Z = q @ d
    light = np.clip(.16 + .30 * (N[:, 2] * .5 + .5) + .42 * .62 + .12 * P[:, 2] / 1.6, .04, .96)
    sun = d * .55 - r * .45 + np.array((0, 0, .75)); sun /= np.linalg.norm(sun)
    px = np.zeros((H, W, 3)) + np.array((.925, .925, .925)); depth = np.full((H, W), -1e9); who = np.full((H, W), -1)
    for j, t in enumerate(T):
        x, y, z = X[t], Y[t], Z[t]; x0, x1, y0, y1 = max(0, int(x.min())), min(W - 1, int(x.max()) + 1), max(0, int(y.min())), min(H - 1, int(y.max()) + 1)
        det = (y[1] - y[2]) * (x[0] - x[2]) + (x[2] - x[1]) * (y[0] - y[2])
        if x0 > x1 or y0 > y1 or abs(det) < 1e-9: continue
        gy, gx = np.mgrid[y0:y1 + 1, x0:x1 + 1]; l0 = ((y[1] - y[2]) * (gx - x[2]) + (x[2] - x[1]) * (gy - y[2])) / det; l1 = ((y[2] - y[0]) * (gx - x[2]) + (x[0] - x[2]) * (gy - y[2])) / det; l2 = 1 - l0 - l1
        D = l0 * z[0] + l1 * z[1] + l2 * z[2]; view = depth[y0:y1 + 1, x0:x1 + 1]; ok = (l0 >= -.001) & (l1 >= -.001) & (l2 >= -.001) & (D > view)
        if not ok.any(): continue
        f = m.of[j]; col = m.s.C[f]; lit = l0[ok] * light[t[0]] + l1[ok] * light[t[1]] + l2[ok] * light[t[2]]; ramp_ = m.ramps[col]
        rgb = np.stack([np.interp(lit, (0, .42, .60, 1), ramp_[:, ch]) for ch in range(3)], 1)
        if col not in parts.PLAIN:
            n = l0[ok][:, None] * N[t[0]] + l1[ok][:, None] * N[t[1]] + l2[ok][:, None] * N[t[2]]; rgb = rgb * np.where(n @ sun > .15, 1.0, .80)[:, None]
        px[y0:y1 + 1, x0:x1 + 1][ok] = rgb; view[ok] = D[ok]; who[y0:y1 + 1, x0:x1 + 1][ok] = m.piece[f]
    line = np.zeros((H, W), bool)
    for dy, dx in ((0, 1), (1, 0), (0, 2), (2, 0)):
        a_, b_ = (slice(0, H - dy), slice(0, W - dx)), (slice(dy, H), slice(dx, W))
        near = depth[a_] - depth[b_]; other = who[a_] != who[b_]; rim = (np.abs(near) > .030) | (other & (np.abs(near) > .006))
        if dy + dx == 1: rim |= other & ((who[a_] < 0) | (who[b_] < 0))
        line[a_] |= rim
    px[line] = px[line] * .12
    return Image.fromarray((np.clip(px, 0, 1) * 255).astype(np.uint8)).resize((wide, high), Image.LANCZOS)

# ---------------------------------------------------------------- the pictures
ROW = dict(goldguard=0, goldspear=1, goldcaptain=2)
# on the sheet (in its own pixels): the lid of the helmet and the soles, for each row; the middle of each figure's body, for each column
HEAD = (82, 525, 948); SOLE = (414, 848, 1281); MIDDLE = ((655, 1590, 2392), (655, 1550, 2390), (668, 1560, 2392))
VIEWS = (("front", (0, -1, .10)), ("three-quarter", (.50, -.85, .14)), ("back", (0, 1, .10)))
FIGHT = (-math.cos(math.radians(44)), 0, math.sin(math.radians(44)))
TALL_ = 640          # pixels of one row
def write(img, at_, text): ImageDraw.Draw(img).text(at_, text, fill=(40, 40, 40))
def compare(m):
    kind = m.kind; row = ROW[kind]; sheet = ImageOps.expand(Image.open(SHEET).convert("RGB"), 400, (236, 236, 236)); lid = 1.666 if kind == "goldcaptain" else 1.522
    per = (SOLE[row] - HEAD[row]) / lid                                  # sheet pixels a metre
    metres = 2.32; scale = TALL_ / metres; k = scale / per; soles = TALL_ - 40; wide = 520
    out = Image.new("RGB", (wide * 2 * 3, TALL_ * 2), (236, 236, 236))
    P = m.posed(QUIET, hands=True); low = P[:, 2].min()
    for i, (name, way) in enumerate(VIEWS):
        cx = MIDDLE[row][i]; box = (int(cx - wide / 2 / k) + 400, int(SOLE[row] - soles / k) + 400, int(cx + wide / 2 / k) + 400, int(SOLE[row] + 40 / k) + 400)
        out.paste(sheet.crop(box).resize((wide, TALL_), Image.LANCZOS), (wide * 2 * i, 0))
        d = np.array(way, float); d /= np.linalg.norm(d); up = d * -d[2] + (0, 0, 1); up /= np.linalg.norm(up); mid = np.array((0, 0, low)) + up * (soles - TALL_ / 2) / scale
        out.paste(picture(m, P, way, wide, TALL_, scale, mid), (wide * 2 * i + wide, 0)); write(out, (wide * 2 * i + 8, 6), "sheet, " + name); write(out, (wide * 2 * i + wide + 8, 6), "draft, " + name)
    # as the game shows him: from the camera of the fight, in his stance
    G = m.posed(stance(kind)); shots = [("fight camera, guard stance", G, FIGHT, (0, -.25, .85)), ("fight camera, from his other side", G, (.45, -.55, .70), (0, -.25, .85)), ("level, from his right", G, (-1, 0, .05), (0, -.30, .95))]
    if kind == "goldguard": shots += [("block stance, from his right", m.posed(blocking(.80)), (-1, 0, .05), (0, -.15, .90)), ("block stance, from the front", m.posed(blocking(.80)), (0, -1, .10), (0, 0, .90)), ("block, fight camera", m.posed(blocking(.77)), FIGHT, (0, -.15, .85))]
    elif kind == "goldspear": shots += [("guard, from the front", G, (0, -1, .10), (0, -.2, .9)), ("guard, from behind", G, (0, 1, .15), (0, -.2, .9)), ("quiet, fight camera", m.posed(QUIET, hands=True), FIGHT, (0, 0, .9))]
    else: shots += [("guard, from the front", G, (0, -1, .10), (0, -.2, .95)), ("guard, from behind", G, (0, 1, .15), (0, -.1, .95)), ("guard, behind and from the side", G, (-.7, .7, .3), (0, -.1, .95))]
    for i, (name, Q, way, mid) in enumerate(shots):
        out.paste(picture(m, Q, way, wide, TALL_, scale * .92, mid), (wide * i, TALL_)); write(out, (wide * i + 8, TALL_ + 6), name)
    os.makedirs(OUT, exist_ok=True); out.save(f"{OUT}/draft-{kind}.jpg", quality=92)

def small_(models):
    """150 pixels high from the camera of the fight: gold guard, spearman and captain have to be told apart. Below, the same enlarged."""
    each = [picture(m, m.posed(stance(m.kind)), FIGHT, 170, 150, 150 / 2.3, (0, -.30, .80), over=4) for m in models]
    row = Image.new("RGB", (510, 150), (236, 236, 236))
    for i, p in enumerate(each): row.paste(p, (170 * i, 0))
    big = Image.new("RGB", (1530, 600), (236, 236, 236)); big.paste(row, (510, 0)); big.paste(row.resize((1530, 450), Image.NEAREST), (0, 150))          # at its size above, three times as large below
    big.save(f"{OUT}/draft-small.jpg", quality=95)

# ---------------------------------------------------------------- how far the shield stays from the body
def samples(P, T, fine=.008):
    out = []
    for a, b, c in P[T]:
        n = max(1, int(max(np.linalg.norm(b - a), np.linalg.norm(c - a), np.linalg.norm(c - b)) / fine))
        i, j = np.mgrid[0:n + 1, 0:n + 1]; keep = i + j <= n; u, v = i[keep] / n, j[keep] / n; out.append(a + np.outer(u, b - a) + np.outer(v, c - a))
    return np.concatenate(out)
def crossings(P, E, T):
    """How many of the edges E go through a face of T."""
    a, b, c = (P[T[:, i]] for i in range(3)); e1, e2 = b - a, c - a; hit = 0
    for p, q in P[E]:
        d = q - p; h = np.cross(d, e2); det = (e1 * h).sum(1); ok = np.abs(det) > 1e-12; f = np.where(ok, 1 / np.where(ok, det, 1), 0); s = p - a; u = f * (s * h).sum(1); w = np.cross(s, e1); v = f * (w * d).sum(1); t = f * (e2 * w).sum(1)
        hit += bool((ok & (u >= 0) & (v >= 0) & (u + v <= 1) & (t >= 0) & (t <= 1)).any())
    return hit
LEGS = ("UpperLeg", "LowerLeg", "Foot"); BODY_ = ("C_Hips", "C_Spine", "C_Chest", "C_UpperChest", "C_Neck", "C_Head")
def clearance(kind, pose, shield):
    """shield: numbers of the faces that are the shield. Returns for legs and for trunk with head the smallest distance in metres and how many edges go through."""
    m = Model(kind) if isinstance(kind, str) else kind; P = m.posed(pose); s = m.s
    on = np.isin(m.of, list(shield)); St = m.T[on]; A = samples(P, St)
    out = {}
    for name, match in (("legs", lambda b: b.endswith(LEGS)), ("trunk and head", lambda b: b in BODY_)):
        corner = np.array([sum(v for b, v in w.items() if match(b)) > .5 for w in s.W]); T = m.T[corner[m.T].all(1) & ~on]; B = samples(P, T)
        cell = {}
        for p in B: cell.setdefault(tuple((p // .06).astype(int)), []).append(p)
        cell = {k: np.array(v) for k, v in cell.items()}; best = 9.0
        keys = np.array(list(cell)); boxes = (keys * .06, keys * .06 + .06)
        for key in {tuple((p // .03).astype(int)) for p in A}:
            a = A[(np.floor(A / .03).astype(int) == key).all(1)]; lo, hi = a.min(0), a.max(0); gap = np.linalg.norm(np.maximum(0, np.maximum(boxes[0] - hi, lo - boxes[1])), axis=1)
            for i in np.argsort(gap):
                if gap[i] >= best: break
                q = cell[tuple(keys[i])]; best = min(best, float(np.sqrt(((a[:, None, :] - q[None, :, :]) ** 2).sum(2).min())))
        E = lambda X: np.array(sorted({(min(a_, b_), max(a_, b_)) for t in X for a_, b_ in ((t[0], t[1]), (t[1], t[2]), (t[2], t[0]))}))
        out[name] = (round(best, 3), crossings(P, E(St), T) + crossings(P, E(T), St))
    return out

# ---------------------------------------------------------------- the checks
def shield_of(m):
    """Faces of the tower shield: tower() adds them last among what hangs on the left forearm alone, so they are built once more on an empty body and counted back."""
    bare = parts.Shape(joints); gold.tower(bare); n = len(bare.F); first = next(i for i in range(len(m.s.F) - n + 1) if all(len(m.s.F[i + k]) == len(bare.F[k]) and m.s.C[i + k] == bare.C[k] and m.s.W[m.s.F[i + k][0]] == bare.W[bare.F[k][0]] and np.allclose(m.s.V[m.s.F[i + k][0]], bare.V[bare.F[k][0]]) for k in range(n)))
    return set(range(first, first + n))
def checks(m):
    s = m.s; kind = m.kind
    open_ = sum(len(v) != 2 for v in m.edges.values()); bare = sum(not w for w in s.W); most = max(len(w) for w in s.W)
    print(f"{kind}: triangles {s.triangles}, corners {len(s.V)}, open edges {open_}, corners without weight {bare}, most bones at a corner {most}")
    print("  faces of each field 0..15:", [s.C.count(c) for c in range(16)])
    held = [i for i, w in enumerate(s.W) if list(w) == ["R_Hand"]]; some = sum("R_Hand" in w and len(w) > 1 for w in s.W)
    hand = s.at("R_Hand"); lean = .30 if kind == "goldspear" else 1.0; fist = np.array((hand[0] - .055, hand[1], hand[2])); way = np.array((-math.sin(lean), -math.cos(lean), 0))
    u = (np.array(s.V)[held] - fist) @ way
    print(f"  weapon: corners weighted to R_Hand alone {len(held)}, corners that share R_Hand with others {some}; along the weapon from the fist {u.max():.3f} ahead, {-u.min():.3f} behind")
    other = sorted({b for w in s.W for b in w if "R_Hand" in w and len(w) > 1 for b in w})
    if some: print("    shared with", other, "largest share of R_Hand there %.2f" % max(w.get("R_Hand", 0) for w in s.W if len(w) > 1))
def reach(m):
    s = m.s; V = np.array(s.V)
    if m.kind != "goldguard": return
    idx = sorted({c for f in shield_of(m) for c in s.F[f]}); e, w = np.array(s.at("L_LowerArm")), np.array(s.at("L_Hand")); mid = (e + w) / 2 + (.04, 0, 0)
    t = math.radians(25); out = np.array((0, math.cos(t), math.sin(t))); tall = np.array(gold.UPRIGHT) - out * np.dot(gold.UPRIGHT, out); tall /= np.linalg.norm(tall); across = np.cross(tall, out); q = V[idx] - mid
    print(f"  shield: half width {np.abs(q @ across).max():.3f}, half height {np.abs(q @ tall).max():.3f}; off the forearm's line, towards the front of the shield, from {(q @ out).min():.3f} to {(q @ out).max():.3f}; weights {sorted({b for i in idx for b in s.W[i]})}")
    B = m.posed(stance(m.kind)); P = B[idx]; h = body.at["J_Bip_C_Head"]
    for name, pose in (("guard", stance(m.kind)), ("guard breathed out", stance(m.kind, "Sink")), ("block, hip .80", blocking(.80)), ("block, hip .77", blocking(.77))):
        Q = m.posed(pose)[idx]; mid_ = (Q.max(0) + Q.min(0)) / 2
        print(f"  {name}: shield from {Q[:, 2].min():.3f} to {Q[:, 2].max():.3f} above the ground; clearance (metres, edges through):", clearance(m, pose, shield_of(m)))

if __name__ == "__main__":
    models = [Model(k) for k in gold.GOLDEN]
    for m in models: checks(m); reach(m); compare(m)
    small_(models)
    print("pictures in", OUT)
