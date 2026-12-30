"""wolf_shape.py : the body of the dark wolf, Mor's true form, as numbers: one smooth skin grown from soft shapes round the bones, with locks of fur, mane, tail, white streak, ribbon, eyes, teeth and claws. Needs only numpy, so it can be drawn and checked without Blender:
python Tools/wolf_shape.py draft <out.jpg>          six views, the triangles and the weights (needs cv2)
python Tools/wolf_shape.py legs <out.jpg>           the hind legs at rest, folded, swung back and swung forward
python Tools/wolf_shape.py sim <out.bin>            the body for the motion lead's simulator (Tools/sim/run.sh wolf <out.bin>)
Tools/make_wolf.py builds the model from it. Look: Design/cards/TWINS.md, second design (29 December 2026): a real wolf, lean and long-legged, dark violet black, mane and tail run out into black smoke, one white streak like a flame from the forehead along the spine, Mor's violet eyes, a narrow white ribbon with a bow at the neck. No mask, no armour, no blood.
Metres as in Blender: it looks to -Y, its left is +X, Z is up. The joints are those of the motion lead (Teams/work/evamor-2.md, Tools/sim/wolf.py)."""
import math, struct, sys
import numpy as np
A3 = lambda *p: np.array(p, float)
at = lambda x, up, fwd: A3(x, -fwd, up)
# ---------------------------------------------------------------- joints
J, UP = {}, {}
def joint(n, up, *p): J[n] = at(*p); UP[n] = up
joint("Root", "", 0, 0, 0); joint("Hips", "Root", 0, .98, -.52); joint("Spine_0", "Hips", 0, 1.0, -.30); joint("Spine_1", "Spine_0", 0, 1.0, -.02); joint("Chest", "Spine_1", 0, .98, .22)
joint("Neck_0", "Chest", 0, 1.04, .46); joint("Neck_1", "Neck_0", 0, 1.13, .62); joint("Head", "Neck_1", 0, 1.22, .77); joint("Jaw", "Head", 0, 1.16, .84)
for k, s in (("_L", 1), ("_R", -1)):
    joint("Ear" + k, "Head", .07 * s, 1.31, .80); joint("Shoulder" + k, "Chest", .10 * s, 1.04, .32); joint("UpperArm" + k, "Shoulder" + k, .13 * s, .78, .46); joint("LowerArm" + k, "UpperArm" + k, .14 * s, .56, .30); joint("Hand" + k, "LowerArm" + k, .14 * s, .20, .35); joint("Fingers" + k, "Hand" + k, .14 * s, .05, .40)
    joint("Thigh" + k, "Hips", .11 * s, .92, -.50); joint("Shin" + k, "Thigh" + k, .13 * s, .60, -.33); joint("Hock" + k, "Shin" + k, .13 * s, .29, -.63); joint("Toes" + k, "Hock" + k, .13 * s, .05, -.57)
for i in range(6): joint(f"Tail_{i}", f"Tail_{i - 1}" if i else "Hips", 0, 1.0 - .035 * i, -.66 - .11 * i)
for c in range(8):
    a = math.tau * c / 8
    for r in range(3): joint(f"Mane_{c}_{r}", f"Mane_{c}_{r - 1}" if r else "Neck_0", math.sin(a) * (.13 + .045 * r), 1.06 + math.cos(a) * (.13 + .045 * r), .50 - .10 * r)
NAMES_ = list(J)
# ---------------------------------------------------------------- soft shapes: signed distances, joined softly
def cone(p, a, b, ra, rb, flat=1.0):
    """A limb from a to b with two radii; flat: its width sideways against its depth."""
    a, b = a.copy(), b.copy(); q = p.copy(); q[:, 0] = (q[:, 0] - a[0]) / flat + a[0]; b[0] = (b[0] - a[0]) / flat + a[0]; d = b - a; t = np.clip(((q - a) @ d) / (d @ d), 0, 1); return (np.linalg.norm(q - a - t[:, None] * d, axis=1) - (ra + (rb - ra) * t)) * min(1, flat)
def egg(p, c, r, tilt=0):
    """An ellipsoid; tilt: nose up, degrees."""
    q = p - c; t = math.radians(tilt); y, z = q[:, 1] * math.cos(t) + q[:, 2] * math.sin(t), -q[:, 1] * math.sin(t) + q[:, 2] * math.cos(t); m = np.stack([q[:, 0] / r[0], y / r[1], z / r[2]], 1); n = np.linalg.norm(m, axis=1); g = np.linalg.norm(m / np.array(r), axis=1) + 1e-9; return n * (n - 1) / g
def soft(a, b, k): h = np.clip(.5 + .5 * (b - a) / k, 0, 1); return b * (1 - h) + a * h - k * h * (1 - h)
def torso(p):
    d = egg(p, at(0, .905, .22), (.200, .300, .245), -6)                                          # the deep chest
    d = soft(d, cone(p, at(0, .985, .10), at(0, .985, -.40), .170, .130, .90), .10)                # loins, drawn in behind the ribs
    d = soft(d, egg(p, at(0, .955, -.50), (.148, .195, .160), 8), .08)                             # the croup
    d = soft(d, egg(p, at(0, 1.095, .27), (.108, .180, .082)), .08)                                 # withers
    d = soft(d, cone(p, at(0, .985, .38), at(0, 1.175, .70), .200, .125, .90), .10)                # neck
    d = soft(d, cone(p, at(0, .83, .44), at(0, 1.05, .64), .122, .096, .95), .08); return d         # throat
def skull_(p):
    d = egg(p, at(0, 1.238, .785), (.098, .108, .091), -8); d = soft(d, cone(p, at(0, 1.205, .84), at(0, 1.166, 1.035), .067, .042, .90), .045)
    d = soft(d, egg(p, at(0, 1.183, 1.045), (.033, .034, .030)), .02)
    for s in (1, -1): d = soft(d, egg(p, at(.050 * s, 1.195, .785), (.060, .080, .067)), .035); d = soft(d, egg(p, at(.034 * s, 1.262, .868), (.022, .036, .013), -22), .022)      # cheeks, brows
    return soft(d, cone(p, at(0, 1.150, .82), at(0, 1.142, .985), .047, .027, .98), .02)           # lower jaw, closed
def leg_front(p, s):
    k = "_L" if s > 0 else "_R"; g = lambda n: J[n + k]
    d = cone(p, at(.078 * s, 1.03, .30), g("UpperArm"), .110, .110, .70); d = soft(d, egg(p, at(.118 * s, .885, .385), (.076, .122, .122), 30), .05); d = soft(d, cone(p, g("UpperArm") - A3(.012 * s, 0, 0), g("LowerArm"), .100, .073, .82), .05); d = soft(d, egg(p, at(.142 * s, .575, .268), (.044, .048, .054)), .03)
    d = soft(d, cone(p, g("LowerArm"), at(.140 * s, .40, .325), .070, .054), .03); d = soft(d, cone(p, at(.140 * s, .40, .325), g("Hand"), .054, .044), .02); d = soft(d, egg(p, g("Hand"), (.048, .049, .051)), .02)
    d = soft(d, cone(p, g("Hand"), at(.140 * s, .070, .385), .041, .043), .02); return paw(p, d, .140 * s, .395)
def fold_skin(p, s):
    a, b, c = at(.080 * s, .872, -.150), at(.098 * s, .812, -.292), at(.122 * s, .665, -.352); return soft(soft(cone(p, a, b, .026, .020, .62), cone(p, b, c, .020, .022, .62), .02), cone(p, at(.092 * s, .880, -.300), at(.112 * s, .745, -.395), .050, .034, .55), .03)          # the fold from the belly to the stifle, which closes the groin when the thigh swings back
def leg_back(p, s):
    k = "_L" if s > 0 else "_R"; g = lambda n: J[n + k]
    d = egg(p, at(.104 * s, .80, -.455), (.088, .158, .216), 24); knee = at(.128 * s, .605, -.352); d = soft(d, cone(p, at(.104 * s, .90, -.50), knee, .125, .069, .76), .06); d = soft(d, cone(p, knee, at(.130 * s, .445, -.488), .062, .059, .92), .03)          # little flesh before the joint, or it folds into a ball
    d = soft(d, egg(p, at(.130 * s, .628, -.322), (.026, .016, .042), 14), .03); d = soft(d, egg(p, at(.122 * s, .555, -.430), (.051, .059, .088), 30), .04)          # the kneecap; the calf behind it
    d = soft(d, fold_skin(p, s), .035)
    d = soft(d, cone(p, at(.130 * s, .445, -.482), g("Hock"), .063, .037, .88), .03); d = soft(d, egg(p, at(.130 * s, .300, -.645), (.036, .044, .047)), .02); d = soft(d, cone(p, g("Hock"), at(.130 * s, .075, -.585), .040, .043, .95), .02); return paw(p, d, .130 * s, -.570)
def paw(p, d, x, fwd):
    d = soft(d, egg(p, at(x, .050, fwd + .022), (.063, .079, .049)), .025)
    for i in (-1.5, -.5, .5, 1.5): d = soft(d, egg(p, at(x + i * .031, .033, fwd + .092 - .010 * abs(i)), (.0205, .040, .033)), .012)
    return d
def tail_(p):
    d = None
    for i, (ra, rb) in enumerate(((.060, .078), (.078, .092), (.092, .094), (.094, .076), (.076, .044))): q = cone(p, J[f"Tail_{i}"], J[f"Tail_{i + 1}"], ra, rb); d = q if d is None else soft(d, q, .03)
    return d
PARTS_ = [(torso, 1), (skull_, .045)] + [(lambda p, s=s, f=f: f(p, s), k) for s in (1, -1) for f, k in ((leg_front, .045), (leg_back, .055))] + [(tail_, .05)]
def body_(p):
    d = PARTS_[0][0](p)
    for f, k in PARTS_[1:]: d = soft(d, f(p), k)
    return d
# ---------------------------------------------------------------- the skin over them: naive surface nets, one corner in every cell the surface goes through
def nets(f, lo, hi, step_):
    n = [int(math.ceil((b - a) / step_)) + 1 for a, b in zip(lo, hi)]; X = [lo[i] + np.arange(n[i]) * step_ for i in range(3)]; rough = 4; D = np.full(n, 1.0)
    G = np.stack(np.meshgrid(*[x[::rough] for x in X], indexing="ij"), -1); c = f(G.reshape(-1, 3)).reshape(G.shape[:3]); near = np.abs(c) < step_ * rough * 2.2; big = np.where(c < 0, -1.0, 1.0)
    full = lambda m: np.repeat(np.repeat(np.repeat(m, rough, 0), rough, 1), rough, 2)[:n[0], :n[1], :n[2]]; D = full(big).copy(); idx = np.argwhere(full(near)); P = np.stack([X[i][idx[:, i]] for i in range(3)], 1); D[idx[:, 0], idx[:, 1], idx[:, 2]] = np.concatenate([f(q) for q in np.array_split(P, max(1, len(P) // 200000))])
    s = D < 0; cells = np.zeros([k - 1 for k in n], int); corners = [(i, j, k) for i in (0, 1) for j in (0, 1) for k in (0, 1)]; cut = lambda a, o: a[o[0]:n[0] - 1 + o[0], o[1]:n[1] - 1 + o[1], o[2]:n[2] - 1 + o[2]]
    for o in corners: cells += cut(s, o)
    here = np.argwhere((cells > 0) & (cells < 8)); number = np.full(cells.shape, -1); number[tuple(here.T)] = np.arange(len(here)); sum_, cnt = np.zeros((len(here), 3)), np.zeros(len(here))
    for o in corners:
        for ax in range(3):
            if o[ax]: continue
            q = list(o); q[ax] = 1; a, b = D[tuple((here + o).T)], D[tuple((here + q).T)]; m = (a < 0) != (b < 0); t = np.where(m, a / np.where(m, a - b, 1), 0); w = np.array(o, float)[None].repeat(len(here), 0); w[:, ax] = t; sum_[m] += w[m]; cnt[m] += 1
    V = np.array(lo) + (here + sum_ / cnt[:, None]) * step_; quads = []
    for ax in range(3):
        u, v = (ax + 1) % 3, (ax + 2) % 3; e = [0, 0, 0]; e[ax] = 1; a = s[tuple(slice(0, n[i] - e[i]) for i in range(3))]; b = s[tuple(slice(e[i], n[i]) for i in range(3))]; q = np.argwhere(a != b); q = q[(q[:, u] > 0) & (q[:, v] > 0) & (q[:, u] < n[u] - 1) & (q[:, v] < n[v] - 1)]; ids = []
        for du, dv in ((1, 1), (0, 1), (0, 0), (1, 0)): r = q.copy(); r[:, u] -= du; r[:, v] -= dv; ids.append(number[tuple(r.T)])
        ids = np.stack(ids, 1); flip = b[tuple(q.T)]; ids[flip] = ids[flip][:, ::-1]; quads.append(ids)
    return V, np.concatenate(quads)
def slope(f, p, e=.004): return (lambda g: g / (np.linalg.norm(g, axis=1, keepdims=True) + 1e-9))(np.stack([f(p + np.eye(3)[i] * e) - f(p - np.eye(3)[i] * e) for i in range(3)], 1))
# ---------------------------------------------------------------- weights of the skin: the nearest bones, measured against how thick the limb is there
LIMBS = [("Hips", at(0, .97, -.62), at(0, .99, -.36), .18), ("Spine_0", J["Spine_0"], J["Spine_1"], .18), ("Spine_1", J["Spine_1"], at(0, .96, .18), .195), ("Chest", at(0, .93, .20), at(0, 1.00, .42), .225), ("Neck_0", J["Neck_0"], J["Neck_1"], .17), ("Neck_1", J["Neck_1"], at(0, 1.19, .72), .13), ("Head", at(0, 1.23, .78), at(0, 1.17, 1.04), .09)] + \
        [(n + k, a, b, r) for k, s in (("_L", 1), ("_R", -1)) for n, a, b, r in (("Shoulder", at(.090 * s, .98, .32), at(.115 * s, .82, .43), .10), ("UpperArm", J["UpperArm" + k], J["LowerArm" + k], .088), ("LowerArm", J["LowerArm" + k], J["Hand" + k], .060), ("Hand", J["Hand" + k], J["Fingers" + k], .046), ("Fingers", at(.14 * s, .045, .41), at(.14 * s, .035, .48), .050),
         ("Thigh", at(.105 * s, .86, -.49), J["Shin" + k], .118), ("Shin", J["Shin" + k], J["Hock" + k], .068), ("Hock", J["Hock" + k], J["Toes" + k], .044), ("Toes", at(.13 * s, .045, -.56), at(.13 * s, .035, -.49), .050))] + [(f"Tail_{i}", J[f"Tail_{i}"], J[f"Tail_{i + 1}"] if i < 5 else J["Tail_5"] + (J["Tail_5"] - J["Tail_4"]), .080) for i in range(6)]
def weights(p):
    """For every spot its four strongest bones."""
    d = np.stack([np.linalg.norm(p - a - np.clip(((p - a) @ (b - a)) / ((b - a) @ (b - a)), 0, 1)[:, None] * (b - a), axis=1) / r for _, a, b, r in LIMBS], 1); side = np.array([1 if n.endswith("_L") else -1 if n.endswith("_R") else 0 for n, *_ in LIMBS]); d = d + 3 * np.clip(-side[None] * p[:, :1] / .03, 0, 1)
    w = np.exp(-6.0 * (d - d.min(1, keepdims=True))) ; w[w < .02] = 0; order = np.argsort(-w, 1)[:, 4:]; np.put_along_axis(w, order, 0, 1); return w / w.sum(1, keepdims=True)
LIMB = [n for n, *_ in LIMBS]
# ---------------------------------------------------------------- everything is gathered here
V, F, C, W, T, KIND = [], [], [], [], [], []               # corners, faces, colour and kind of each face, weights {bone: part} and painted light of each corner
def add(v, f, colour, w, tone, kind="CLOTH"):
    o = len(V); V.extend(np.asarray(q, float) for q in v); W.extend(w); T.extend(float(min(1, max(0, t))) for t in tone); F.extend(tuple(int(o + i) for i in q) for q in f); C.extend([colour] * len(f)); KIND.extend([kind] * len(f))
def named(row): return {LIMB[i]: float(row[i]) for i in np.nonzero(row)[0]}
def eased(points, n):
    P = np.array(points, float); t = np.linspace(0, len(P) - 1, n); i = np.minimum(t.astype(int), len(P) - 2); u = (t - i)[:, None]; g = lambda k: P[np.clip(i + k, 0, len(P) - 1)]; a, b, c, d = g(-1), g(0), g(1), g(2); return .5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3)
full = lambda u: min(1, .25 + 2.6 * u) * (1 - max(0, (u - .35) / .65) ** 1.35)
def lock(points, wide, colour, w, out, thick=.36, n=9, sides=6, shape=full, light=(.42, .34), kind="HAIR"):
    """A closed lock of fur along points, pointed at its end. out: the side that looks away from the body. w: weights of the whole lock, or a function of its length 0 to 1."""
    q = eased(points, n); v, t, ws = [], [], []; out = np.asarray(out, float)
    for i in range(n):
        u = i / (n - 1); d = q[min(i + 1, n - 1)] - q[max(i - 1, 0)]; d = d / (np.linalg.norm(d) + 1e-9); o = out - d * (out @ d); o /= np.linalg.norm(o) + 1e-9; a = np.cross(d, o); r = max(.0006, wide * shape(u))
        for g in range(sides): x = math.tau * g / sides + .5; v.append(q[i] + a * math.cos(x) * r + o * math.sin(x) * r * thick); t.append(light[0] + light[1] * math.sin(x) * (1 - .3 * u) - .16 * math.cos(x) + .12 * math.exp(-((u - .4) / .15) ** 2) * (math.sin(x) > .3)); ws.append(w(u) if callable(w) else w)
    f = [(a * sides + b, a * sides + (b + 1) % sides, (a + 1) * sides + (b + 1) % sides, (a + 1) * sides + b) for a in range(n - 1) for b in range(sides)] + [tuple(reversed(range(sides))), tuple((n - 1) * sides + b for b in range(sides))]; add(v, f, colour, ws, t, kind)
def ball(c, r, colour, w, n=10, m=7, tone=lambda d: .5 + .4 * d[2], turn=None, kind="CLOTH"):
    v, t = [], []; c = np.asarray(c, float); turn = np.eye(3) if turn is None else turn
    for i in range(m):
        e = math.pi * (i + .5) / m
        for b in range(n): d = A3(math.sin(e) * math.cos(math.tau * b / n), math.sin(e) * math.sin(math.tau * b / n), math.cos(e)); v.append(c + turn @ (d * np.array(r))); t.append(tone(d))
    f = [(a * n + b, a * n + (b + 1) % n, (a + 1) * n + (b + 1) % n, (a + 1) * n + b) for a in range(m - 1) for b in range(n)] + [tuple(reversed(range(n))), tuple((m - 1) * n + b for b in range(n))]; add(v, [tuple(reversed(q)) for q in f], colour, [w] * len(v), t, kind)
def on_skin(p, way, f=body_):
    """From p along way to the skin: the place and the way out of it."""
    way = np.asarray(way, float); way = way / np.linalg.norm(way); p = np.asarray(p, float) + way * .45
    for _ in range(60):
        d = float(f(p[None])[0]); p = p - way * max(d, .0005) * .8
        if d < .001: break
    return p, slope(f, p[None])[0]
def tuft(inner, way, flow, long_, wide, colour="fur", lift=.35, w=None, n=7, light=(.42, .34), bend=0, rise=.16):
    """One lock that lies on the skin: from inner outwards along way to the skin, then along flow; lift: how far its end stands off."""
    p, o = on_skin(inner, way); flow = np.asarray(flow, float); flow = flow / np.linalg.norm(flow); d = flow - o * (flow @ o); d /= np.linalg.norm(d) + 1e-9; side = np.cross(d, o); w = w or named(weights(p[None])[0])
    lock([p - d * long_ * .22 - o * wide * .30, p + o * wide * rise, p + d * long_ * .5 + o * (wide * .22 + long_ * lift * .30) + side * bend * long_ * .3, p + d * long_ + o * long_ * lift * .75 + side * bend * long_], wide, colour, w, o, n=n, light=light)
def build(step_=.0105):
    for q in (V, F, C, W, T, KIND): q.clear()
    rnd = np.random.default_rng(7); v, f = nets(body_, (-.36, -1.14, -.02), (.36, 1.32, 1.44), step_); no = slope(body_, v); w = weights(v)
    near = np.zeros((len(v), len(LIMB))); cnt = np.zeros(len(v)); e = np.concatenate([f[:, [i, (i + 1) % 4]] for i in range(4)])
    for _ in range(3):                                      # smooth bends
        near[:] = 0; cnt[:] = 0; np.add.at(near, e[:, 0], w[e[:, 1]]); np.add.at(cnt, e[:, 0], 1); w = .5 * w + .5 * near / cnt[:, None]
    for k, s in (("_L", 1), ("_R", -1)):                    # the fold goes half with the belly, half with the thigh
        m = np.clip(1 - fold_skin(v, s) / .022, 0, 1) * np.clip((v[:, 0] * s - .045) / .03, 0, 1) * np.clip((v[:, 2] - .64) / .05, 0, 1); t = np.clip((v[:, 1] - .19) / .135, 0, 1); t = t * t * (3 - 2 * t); own = np.zeros_like(w); own[:, LIMB.index("Spine_0")] = 1 - t; own[:, LIMB.index("Thigh" + k)] = t; w = w * (1 - m[:, None]) + own * m[:, None]
    order = np.argsort(-w, 1)[:, 4:]; np.put_along_axis(w, order, 0, 1); w /= w.sum(1, keepdims=True)
    open_ = np.clip(body_(v + no * .07) / .07, 0, 1); under = np.clip(-no[:, 2], 0, 1); inside_ = np.clip(-no[:, 0] * np.sign(v[:, 0]), 0, 1) * (v[:, 2] < .75) * (np.abs(v[:, 0]) > .05); tone = .20 + .34 * open_ + .26 * no[:, 2] + .10 * np.clip(-no[:, 1], 0, 1)
    c = np.where(((under > .45) & (v[:, 2] > .62) & (v[:, 2] < 1.0)) | (inside_ > .62), 1, 0); add(v, f, "fur", [named(r) for r in w], tone); q = c[f].mean(1) > .5
    for i in np.nonzero(q)[0]: C[i] = "belly"
    back = A3(0, 1, -.12); H = {"Head": 1}
    # ears, one closed curved leaf each with a lighter inside
    for k, s in (("_L", 1), ("_R", -1)):
        b = J["Ear" + k]; root = b + A3(-.012 * s, .012, -.040); tip = b + A3(.030 * s, .022, .122); d = tip - root; front_ = A3(.40 * s, -1, .10); front_ /= np.linalg.norm(front_); ax = np.cross(d, front_); ax /= np.linalg.norm(ax); rows, half = 7, lambda t: .046 * (1 - t ** 1.7) ** .8 * (.82 + .5 * t * (1 - t)) + .0008; cols = 7
        for off, colour, sign in ((0, "fur", 1), (.0065, "belly", .74)):
            g = [[root + d * t * (1 if sign == 1 else .86) + (A3(0, 0, .012) if sign != 1 else 0) + ax * half(t) * sign * x + front_ * (off - .020 * (1 - x * x) * (1 - t) * 1.0 + .0) for x in np.linspace(-1, 1, cols)] for t in np.linspace(0, 1, rows)]; thick = .011 if sign == 1 else .003
            top = [p for r in g for p in r]; low = [p - front_ * thick * (1 - .7 * (i // cols) / (rows - 1)) for i, p in enumerate(top)]; m = len(top); fc = [(a * cols + x, a * cols + x + 1, (a + 1) * cols + x + 1, (a + 1) * cols + x) for a in range(rows - 1) for x in range(cols - 1)]; fc += [tuple(m + i for i in reversed(q)) for q in fc]
            rim = list(range(cols)) + [a * cols + cols - 1 for a in range(1, rows)] + [(rows - 1) * cols + x for x in range(cols - 2, -1, -1)] + [a * cols for a in range(rows - 2, 0, -1)]; fc += [(rim[(i + 1) % len(rim)], rim[i], m + rim[i], m + rim[(i + 1) % len(rim)]) for i in range(len(rim))]
            add(top + low, fc, colour, [{"Ear" + k: 1}] * (2 * m), [(.30 if sign == 1 else .25 + .5 * (i // cols) / rows) for i in range(m)] + [.5 + .2 * (i // cols) / rows for i in range(m)])
        for j in range(3): lock([root + ax * (.018 - .014 * j) * 1 + d * .10 + front_ * .006, root + ax * (.016 - .014 * j) + d * .34 + front_ * .016, root + ax * (.012 - .014 * j) + d * (.56 - .06 * j) + front_ * .014], .0085, "ash", {"Ear" + k: 1}, front_, n=5)
        # the eye: a dark almond, the violet iris, a light, the upper lid as a heavy line
        p, o = on_skin(at(.030 * s, 1.232, .865), A3(1.0 * s, -.80, .30), skull_); fw = A3(0, -1, .22); fw = fw - o * (fw @ o); fw /= np.linalg.norm(fw); u_ = np.cross(o, fw) * s; u_ = u_ if u_[2] > 0 else -u_
        def leaf(cx, cz, wx, wz, off, colour, n=12, tilt=.0, tone=.5):
            a_ = np.linspace(0, math.tau, n, False); pts = [p + fw * (cx + math.cos(a) * wx) + u_ * (cz + math.sin(a) * wz * (1 - .35 * abs(math.cos(a)) ** 3) - tilt * math.cos(a) * wx) + o * off for a in a_]; mid_ = p + fw * cx + u_ * cz + o * (off + .0025); lowm = p - o * .012; add(pts + [mid_, lowm], [(i, (i + 1) % n, n) for i in range(n)] + [((i + 1) % n, i, n + 1) for i in range(n)], colour, [H] * (n + 2), [tone] * (n + 2), "EYE" if colour in ("iris", "glint") else "CLOTH")
        leaf(0, 0, .0275, .0180, .0040, "line", 14, .30); leaf(-.001, -.0010, .0215, .0135, .0066, "iris", 12, .30, .66); leaf(-.0005, -.0005, .0052, .0100, .0098, "line", 8); leaf(.0070, .0050, .0040, .0040, .0118, "glint", 6)
        lock([p - fw * .030 + u_ * .006 + o * .002, p + u_ * .0165 + o * .0065, p + fw * .026 - u_ * .002 + o * .004], .0052, "line", H, o, n=7, sides=5, shape=lambda u: math.sin(math.pi * min(1, .08 + .86 * u)) ** .6)
    # nose, line of the mouth, a jaw of its own with teeth (the mouth is closed at rest)
    ball(at(0, 1.188, 1.068), (.029, .021, .022), "line", H, tone=lambda d: .35 + .5 * max(0, d[2])); nose_ = lambda s: [on_skin(at(0, 1.160 - .003 * i, .885 + .04 * i), A3(s, -.12 * i, .05), skull_)[0] for i in range(4)]
    for s in (1, -1): lock([q + A3(.001 * s, 0, -.004) for q in nose_(s)] + [at(.008 * s, 1.158, 1.066)], .0032, "line", H, A3(s, -.2, 0), n=9, sides=5, shape=lambda u: math.sin(math.pi * min(1, .1 + .8 * u)) ** .5)
    jaw = {"Jaw": 1}; vj, fj = nets(lambda p: soft(cone(p, at(0, 1.140, .835), at(0, 1.134, .990), .043, .025, .98), egg(p, at(0, 1.133, .995), (.025, .028, .020)), .01), (-.08, -1.06, 1.06), (.08, -.76, 1.21), .0085); nj = slope(lambda p: cone(p, at(0, 1.140, .835), at(0, 1.134, .990), .043, .025, .98), vj); add(vj, fj, "fur", [jaw] * len(vj), .34 + .22 * nj[:, 2])
    ball(at(0, 1.152, .915), (.016, .072, .005), "mouth", jaw, 10, 5)
    for s in (1, -1):
        for fwd, long_, r, n_, up in ((1.018, .030, .0052, H, -1), (.985, .012, .0040, H, -1), (.955, .012, .0042, H, -1), (.925, .013, .0046, H, -1), (.992, .022, .0046, jaw, 1), (.965, .011, .0038, jaw, 1), (.935, .012, .0042, jaw, 1)): x = (.0235 if up < 0 else .019) * s * (1 + 1.4 * (1.02 - fwd)); z = 1.158 if up < 0 else 1.146; lock([at(x, z, fwd), at(x, z + up * long_ * .5, fwd), at(x, z + up * long_ * .8, fwd - .002)], r, "claw", n_, A3(s, 0, 0), thick=.9, n=4, sides=5)
    # claws
    for k, s in (("_L", 1), ("_R", -1)):
        for bone_, x, fwd in (("Fingers", .140, .395), ("Toes", .130, -.570)):
            for i in (-1.5, -.5, .5, 1.5): cx, cf = x * s + i * .031, fwd + .124 - .010 * abs(i); lock([at(cx, .030, cf - .004), at(cx, .028, cf + .012), at(cx, .010, cf + .024)], .0095, "claw", {bone_ + k: 1}, A3(0, 0, 1), thick=.9, n=5, sides=5)
    # fur: cheeks, breast, shoulders, elbows, belly, thighs, hocks, back
    for s in (1, -1):
        for i in range(5): tuft(at(0, 1.200 - .020 * i, .800 - .016 * i), A3(s, .10, -.12 * i), A3(.55 * s, 1, -.55 - .12 * i), .115 + .016 * (i % 2), .034, lift=.48, light=(.44, .32))
        for z, fwd, l_, wd in ((1.00, .30, .13, .034), (.94, .37, .13, .034), (.88, .30, .12, .032), (.98, .16, .12, .034), (.90, .16, .11, .032), (.84, .24, .11, .030), (.99, .00, .11, .032), (.92, .02, .10, .030)): tuft(at(.02 * s, z, fwd), A3(s, 0, .1), A3(0, 1, -.45), l_, wd, lift=.12, n=6, light=(.40, .22))
        for z, fwd, l_, wd in ((.96, -.42, .12, .032), (.90, -.52, .13, .034), (.82, -.46, .13, .034), (.76, -.54, .12, .030), (.70, -.42, .11, .028)): tuft(at(.03 * s, z, fwd), A3(s, 0, .05), A3(0, .8, -1), l_, wd, lift=.12, n=6, light=(.40, .22))
        k = "_L" if s > 0 else "_R"
        for i, z in enumerate((.60, .555, .505, .455)): tuft(J["LowerArm" + k] * A3(1, 0, 0) + at(0, z, .31), A3(.12 * s, 1, 0), A3(.1 * s, .75, -1), .070 - .008 * i, .020 - .002 * i, lift=.40, n=5)
        for i, z in enumerate((.84, .77, .70, .63, .56)): tuft(at(.110 * s, z, -.48), A3(.18 * s, 1, .05), A3(0, .8, -1), .115 - .010 * i, .030 - .002 * i, lift=.36, n=6)
        for i, z in enumerate((.36, .315, .27)): tuft(at(.130 * s, z, -.60), A3(.1 * s, 1, 0), A3(0, .7, -1), .050, .014, lift=.40, n=5)
    for i, (z, fwd) in enumerate(((1.06, .62), (.99, .56), (.92, .50), (.85, .44), (.78, .36))):       # the breast
        for x in (-1, 0, 1): tuft(at(.02 * x, z, fwd - .04), A3(.62 * x, -1, -.25), A3(.35 * x, -.15 + .10 * i, -1), .155 - .007 * i, .050, "belly" if not x and i else "ash" if not x or i > 2 else "fur", lift=.34, light=(.40, .34))
    for i in range(7): tuft(at(0, .90, .16 - .085 * i), A3(.15 * (-1) ** i, 0, -1), A3(0, 1, -.35), .085 - .004 * i, .026, "belly", lift=.30, n=5, light=(.30, .26))
    # mane: rings of broad soft locks that lie back over the neck one behind the other, and between them thin tongues that curl away as smoke
    neck_ = lambda fwd: at(0, float(np.interp(fwd, [.30, .46, .62, .74], [1.00, 1.045, 1.125, 1.185])), fwd); only = lambda q: soft(torso(q), skull_(q), .045)
    def mane_w(c, u, start):
        r = start + u * 2.3; i = max(0, min(2, math.floor(r))); g = min(1, max(0, r - i)) if i < 2 else 0; free = min(1, .15 + u / .35); lo = int(math.floor(c)) % 8; f = c - math.floor(c); w = {"Neck_0": (1 - free) * .5, "Neck_1": (1 - free) * .5}
        for q, x in ((lo, 1 - f), ((lo + 1) % 8, f)):
            for k_, y in ((i, 1 - g), (min(2, i + 1), g)): w[f"Mane_{q}_{k_}"] = w.get(f"Mane_{q}_{k_}", 0) + x * y * free
        return dict(sorted(w.items(), key=lambda z: -z[1])[:4])
    def strand(c, fwd, long_, wide, colour, stand, curl, start, light, wavy=0):
        """c: place round the neck in chains (0 the nape, towards its left); stand: how far it lies off the skin; curl: how far its tip bends outwards and up."""
        a = math.tau * c / 8; out = A3(math.sin(a), 0, math.cos(a)); side = A3(math.cos(a), 0, -math.sin(a)); pts = []
        for t in (0, .14, .28, .42, .56, .70, .85, 1): q, o = on_skin(neck_(max(.12, fwd - long_ * t)), out, only); pts.append(q + o * (stand * math.sin(math.pi * min(1, .10 + t * .62)) - .018 * (t == 0)) + (o + A3(0, 0, .8 * max(0, math.cos(a)) + .25)) * curl * t ** 2.6 + side * wavy * math.sin(t * 5.2) - A3(0, 0, .05 * max(0, -math.cos(a)) * t))
        lock(pts, wide, colour, lambda u: mane_w(c, u, start), out, thick=.42, n=11, sides=7, light=light, shape=lambda u: min(1, .45 + 2.0 * u) * (1 - max(0, (u - .30) / .70) ** 1.5))
    for row, (fwd, long_, wide, stand, start, shift) in enumerate(((.44, .30, .086, .052, .6, 0), (.56, .30, .082, .062, .2, .5), (.68, .27, .068, .056, 0, 0))):
        for c in range(8):
            x = c + shift; throat = math.cos(math.tau * x / 8) < -.5
            if throat: continue                  # nothing hangs over the pale breast
            strand(x, fwd - .035 * (1 - math.cos(math.tau * x / 8)) / 2, long_ * (1 + .12 * math.sin(c * 2.4 + row)), wide, "fur" if (c + row) % 4 == 1 else "smoke", stand, .040, start, (.44, .30), .024 * (-1) ** c)
    for i in range(18):
        c = (i * 3.236) % 8; high_ = .5 + .5 * math.cos(math.tau * c / 8)
        if high_ > .25: strand(c, .60 - .16 * ((i * .618) % 1), .32 + .13 * high_, .030 + .008 * (i % 2), "smoke", .070 + .012 * (i % 3), .066 + .030 * high_, .4, (.46, .30), .040 * (-1) ** i)
    for fwd, start in ((.70, 0), (.60, .2), (.49, .5)): strand(.0 + .10 * (start > 0), fwd, .24, .030, "white", .066, .030, start, (.62, .34), .010)          # the streak goes on over the mane
    # tail: locks round it, longer to the end, where they are smoke
    def tail_w(u): r = min(4.999, max(0, u * 5)); i = int(r); g = r - i; return {f"Tail_{i}": 1 - g, f"Tail_{i + 1}": g}
    line_ = lambda u: eased([J[f"Tail_{i}"] for i in range(6)] + [J["Tail_5"] * 2 - J["Tail_4"]], 61)[int(round(min(1.2, max(0, u)) / 1.2 * 60))]; fat = lambda u: float(np.interp(u, [0, .2, .4, .6, .8, 1], [.060, .078, .092, .094, .076, .044]))
    for i in range(20):
        u = .04 + .90 * i / 19; a = i * 2.39996; out = A3(math.cos(a), .15, math.sin(a)); smoky = u > .30 or i % 3 == 0; l_ = .24 + .20 * u; p = line_(u) + out * fat(u) * .66; d = line_(min(1.2, u + .12)) - line_(u - .02); d /= np.linalg.norm(d)
        side = np.cross(d, out); side /= np.linalg.norm(side) + 1e-9; wave = .034 * (-1) ** i * (.4 + u)
        pts = [p + d * l_ * q + out * (.034 * math.sin(math.pi * q) + .046 * u * q ** 2) + side * wave * math.sin(q * 6.0) + A3(0, 0, .060 * u * q ** 2.4) for q in (0, .17, .34, .50, .67, .83, 1)]
        lock(pts, .054 - .012 * u, "smoke" if smoky else "fur", lambda q, u=u, l_=l_: tail_w(u + q * l_ / .55), out, n=13, light=(.44, .30))
    # the white streak: flames that lie one behind the other from the forehead between the ears along the spine to the tail
    n = 17; deep_ = lambda fwd: float(np.interp(fwd, [-.70, -.30, .10, .40, .62, .75, .95], [.95, .97, .97, 1.0, 1.10, 1.20, 1.18]))
    for i in range(n):
        t = i / (n - 1); fwd = float(np.interp(t, [0, .08, .16, .30, 1], [.915, .855, .775, .60, -.60])); wd = float(np.interp(t, [0, .08, .25, .5, 1], [.017, .027, .032, .037, .024])); l_ = float(np.interp(t, [0, .10, .3, 1], [.10, .13, .17, .18])); x = .10 * (-1) ** i; pts = []; ups = []
        for q in (0, .25, .5, .75, 1): f_ = fwd - l_ * q; c_, o = on_skin(at(0, deep_(f_), f_), A3(x * (q - .3), -.15 if f_ > .8 else 0, 1)); pts.append(c_ + o * (wd * .16 + (.004 if t < .25 else .012 + .010 * (i % 3 == 0)) * q ** 2 - .006 * (q == 0))); ups.append(o)
        lock(pts, wd, "white", named(weights(pts[1][None])[0]) if t < .25 else (lambda u, a_=named(weights(pts[1][None])[0]), b_=named(weights(pts[3][None])[0]): dict(sorted({k_: a_.get(k_, 0) * (1 - u) + b_.get(k_, 0) * u for k_ in {**a_, **b_}}.items(), key=lambda z: -z[1])[:4])), ups[2], thick=.42, n=11, sides=7, light=(.62, .34))
    # a narrow white ribbon round the neck, tied in one bow at its left side with two short ends
    ring_, no_ = [], []; mid_, ax_ = at(0, 1.135, .665), at(0, .55, .82); ax_ = ax_ / np.linalg.norm(ax_); e1 = A3(1, 0, 0); e2 = np.cross(ax_, e1)
    for a in np.linspace(0, math.tau, 36, False): d = e1 * math.cos(a) + e2 * math.sin(a); p, o = on_skin(mid_, d, lambda q: soft(torso(q), skull_(q), .045)); ring_.append(p); no_.append(d)
    m = len(ring_); vs = [ring_[i] + no_[i] * off + ax_ * h for off, h in ((.022, -.010), (.027, 0), (.022, .010), (.008, .010), (.008, -.010)) for i in range(m)]; fs = [(a * m + i, a * m + (i + 1) % m, (a + 1) % 5 * m + (i + 1) % m, (a + 1) % 5 * m + i) for a in range(5) for i in range(m)]; add(vs, [tuple(reversed(q)) for q in fs], "white", [{"Neck_0": .45, "Neck_1": .55}] * len(vs), [.55 + .25 * (a == 1) for a in range(5) for _ in range(m)])
    knot = ring_[1] + no_[1] * .036; o = no_[1]; upw = A3(0, 0, 1) - o * o[2]; upw /= np.linalg.norm(upw); sd = np.cross(upw, o); nw = {"Neck_0": .45, "Neck_1": .55}
    for s in (1, -1):
        for e, l_ in ((1, .082), (-1, .080)): lock([knot, knot + sd * s * l_ * .5 + upw * .026 * e + o * .010, knot + sd * s * l_ + upw * .012 * e + o * .006, knot + sd * s * l_ * .98], .020, "white", nw, o, thick=.34, n=8, shape=lambda u: .35 + .65 * math.sin(math.pi * min(1, .15 + .75 * u)), light=(.58, .30), kind="CLOTH")
        lock([knot, knot + sd * s * .020 - upw * .060 + o * .012, knot + sd * s * .036 - upw * .125 + o * .010], .017, "white", nw, o, thick=.18, n=7, shape=lambda u: .55 + .45 * u - .8 * max(0, u - .9) * 5, light=(.54, .30), kind="CLOTH")
    ball(knot, (.016, .016, .017), "white", nw, 8, 6)
    for w_ in W: q = sum(w_.values()); [w_.__setitem__(k, x / q) for k, x in w_.items()]; [w_.pop(k) for k in [k for k, x in w_.items() if x < 1e-4]]
    return len(v)
SHADED = dict(fur=("3a3049", "17111f", "62547a"), ash=("493c5c", "1f172a", "76668f"), belly=("6b5d80", "352a46", "9283a8"), smoke=("1f1a2a", "09060e", "3b3050"), white=("f3f2f8", "b5b0cf", "ffffff"), line=("120e17", "09070c", "3a3344"), iris=("9b7cf0", "6a48cc", "d9c8ff"), glint=("ffffff", "e6dcff", "ffffff"), mouth=("6a2f45", "3a1626", "93506a"), claw=("ece9f2", "a49dbb", "ffffff"))
def posed(turns):
    """The corners with bones turned about the sideways axis, degrees; plus: the lower end goes to the front."""
    M = {}
    for n in NAMES_: a = math.radians(-turns.get(n.split("_L")[0].split("_R")[0], 0)); R = A3((1, 0, 0), (0, math.cos(a), -math.sin(a)), (0, math.sin(a), math.cos(a))).reshape(3, 3); Q, o = M[UP[n]] if UP[n] else (np.eye(3), A3(0, 0, 0)); M[n] = (Q @ R, Q @ (J[n] - R @ J[n]) + o)
    return np.array([sum(x * (M[n][0] @ p + M[n][1]) for n, x in w.items()) for p, w in zip(V, W)])
def draft(out, turns=None):
    import cv2
    P = np.array(V) if turns is None else posed(turns); tri = [(q[0], q[i], q[i + 1], c) for q, c in zip(F, C) for i in range(1, len(q) - 1)]; Q = np.array([t[:3] for t in tri]); tone = np.array(T); col = {n: [np.array([int(c[k:k + 2], 16) for k in (4, 2, 0)], float) for c in v] for n, v in SHADED.items()}
    base, dark, light = (np.array([col[t[3]][i] for t in tri]) for i in range(3)); N_ = np.cross(P[Q[:, 1]] - P[Q[:, 0]], P[Q[:, 2]] - P[Q[:, 0]]); N_ /= np.linalg.norm(N_, axis=1, keepdims=True) + 1e-12
    def view(d, mid, high, size):
        """Seen from d: every triangle that looks this way, the far ones first, with a dark line behind the whole."""
        w_, h_ = size; d = np.array(d, float); d /= np.linalg.norm(d); r = np.cross((0, 0, 1), d); r /= np.linalg.norm(r); u = np.cross(d, r); p = P - mid; k = h_ / high; x, y, z = w_ / 2 + p @ r * k, h_ / 2 - p @ u * k, p @ d; im = np.full((h_, w_, 3), (142, 151, 140), np.uint8); xy = np.int32(np.stack([x, y], 1) * 16)
        seen = N_ @ d > -.02; lit = N_ @ (d * .5 + r * .35 + u * .75); t = tone[Q].mean(1) * .72 + .28 * (lit > .22); shade_ = dark + (base - dark) * np.clip(t / .5, 0, 1)[:, None] + (light - base) * np.clip((t - .6) / .4, 0, 1)[:, None]; order = np.argsort(z[Q].mean(1))
        back_ = xy[Q[order[~seen[order]]]]; cv2.polylines(im, list(back_), True, (24, 14, 18), 4, cv2.LINE_8, 4)
        for i in order:
            if seen[i]: cv2.fillConvexPoly(im, xy[Q[i]], shade_[i].tolist(), cv2.LINE_AA, 4)
        return im
    if turns is not None: return np.vstack([view((1, 0, .02), (0, .36, .68), 1.05, (740, 620)), view((.6, -.75, .12), (0, .30, .68), 1.05, (740, 620))])
    s_ = math.radians(44); a = np.hstack([view((1, 0, .02), (0, .02, .70), 1.75, (1300, 900)), view((.05, -1, .05), (0, 0, .70), 1.75, (700, 900)), view((.7, .75, .25), (0, 0, .70), 1.75, (900, 900))]); b = np.hstack([view((.75, -.66, .12), (0, -.86, 1.17), .62, (1000, 900)), view((1, -.12, .05), (0, -.80, 1.15), .72, (1000, 900)), view((-.5 * math.cos(s_), -.86 * math.cos(s_), math.sin(s_)), (0, 0, .70), 2.1, (900, 900))]); cv2.imwrite(out, np.vstack([a, b]))
def sim(out):
    """The format of Tools/sim/mesh.py: there the wolf looks to +Z, its left is -X, Y is up."""
    S = lambda s: bytes([len(s)]) + s.encode(); turn = lambda p: (-p[0], p[2], -p[1]); tri = [(q[0], q[i + 1], q[i], c) for q, c in zip(F, C) for i in range(1, len(q) - 1)]; wi, ww = [], []; tone = np.array(T)
    for w in W: q = sorted(w.items(), key=lambda x: -x[1])[:4]; q += [(NAMES_[0], 0)] * (4 - len(q)); wi.append([NAMES_.index(n) for n, _ in q]); ww.append([x for _, x in q])
    rgb = lambda c, t: [int(int(SHADED[c][1][k:k + 2], 16) * (1 - t) + int(SHADED[c][2][k:k + 2], 16) * t) for k in (0, 2, 4)]; o = struct.pack("<iii", len(NAMES_), len(V), len(tri))
    for n in NAMES_: o += S("Wolf_" + n) + S("Wolf_" + UP[n] if UP[n] else "") + struct.pack("<3f", *turn(J[n]))
    open(out, "wb").write(o + np.array([turn(p) for p in V], "<f4").tobytes() + np.array(wi, "<i4").tobytes() + np.array(ww, "<f4").tobytes() + np.array([t[:3] for t in tri], "<i4").tobytes() + np.array([rgb(c, float(np.clip(tone[list(t)].mean(), 0, 1))) for *t, c in tri], "u1").tobytes())
if __name__ == "__main__":
    skin = build(); cnt = {}
    for f in F:
        for a, b in zip(f, f[1:] + f[:1]): cnt[min(a, b), max(a, b)] = cnt.get((min(a, b), max(a, b)), 0) + 1
    P = np.array(V); by = {}
    for c, f in zip(C, F): by[c] = by.get(c, 0) + len(f) - 2
    print("WOLF", len(V), "corners,", skin, "of them skin;", sum(by.values()), "triangles", by); print("open edges", sum(c != 2 for c in cnt.values()), "unknown bones", {n for w in W for n in w} - set(J), "size", (P.max(0) - P.min(0)).round(3), "lowest", P[:, 2].min().round(4))
    if sys.argv[1] == "legs": import cv2; cv2.imwrite(sys.argv[2], np.hstack([draft("", t) for t in ({}, {"Thigh": 30, "Shin": -78, "Hock": 48}, {"Thigh": -34, "Shin": 6, "Hock": -8}, {"Thigh": 34, "Shin": -30, "Hock": 10})]))
    else: (draft if sys.argv[1] == "draft" else sim)(sys.argv[2])
