"""nashira.py <worktree> <out.jpg> [round|two|head|parts|down]   Nashira without Blender: arms out, light from TONE, Lin's finished face as a stand-in. Only for finding mistakes early; about a minute a sheet, run the sheets side by side."""
import sys
R, OUT = sys.argv[1:3]; WHICH = (sys.argv[3:] or ["round"])[0]; src = open(R + "/Tools/drafts/lin.py", encoding="utf-8").read(); sys.argv = ["lin.py", R, "nashira", OUT, WHICH]
exec(src[:src.index('take("make_red.py", "SPOT TRUNK')])
make = open(f"{here}/make_nashira.py", encoding="utf-8").read(); exec(compile(make[make.index("# ---------------------------------------------------------------- shapes"):make.index("# ---------------------------------------------------------------- bones")], "make_nashira.py", "exec"), G)
bone = {f"Cloth_Skirt_{c}_{r}" for c in range(10) for r in range(4)} | {f"Cloth_Cloak_{c}_{r}" for c in range(7) for r in range(4)} | {f"Cloth_Sleeve{k}_{c}_{r}" for k in "LR" for c in range(3) for r in range(3)} | {"Hair_tail_0"} | {f"Hair_tail_{k}_{i}" for k in "LMR" for i in range(4)} | {f"{n}_{i}" for n, p in [*G["LOCKS"].items(), *((n, q[1]) for n, q in G["RIBBONS"].items())] for i in range(len(p) - 1)}
code = compile(open(f"{here}/nashira_parts.py", encoding="utf-8").read(), "nashira_parts.py", "exec")
for low in (True, False):
    for n in "VFCKWSP": G[n] = []
    G["TONE"].clear(); G["LOW"] = low; G["WHOLE"] = False; exec(code, G); cnt = {}
    for f in G["F"]:
        for a, b in zip(f, f[1:] + f[:1]): cnt[min(a, b), max(a, b)] = cnt.get((min(a, b), max(a, b)), 0) + 1
    by = {}
    for c, f in zip(G["C"], G["F"]): by[c] = by.get(c, 0) + len(f) - 2
    sums = [sum(w.values()) for w in G["W"]]
    print("low" if low else "full", "triangles", sum(len(f) - 2 for f in G["F"]), "open edges", sum(c != 2 for c in cnt.values()), "corners in the fight", len([1 for p, r in zip(G["V"], G["P"]) if callable(r) and r(Vector(p))]), "weights", round(min(sums), 4), round(max(sums), 4), "unknown bones", {b for w in G["W"] for b in w if not b.startswith(("J_Bip", "Fix_")) and b not in bone}, by)
first = src.index("V = np.array(G"); exec(src[first:src.index("# which pictures")])
if WHICH == "down":                                       # both arms lowered by 54 degrees, as in the pictures from Blender
    names = [dict(w) for w in G["W"]] + [{}] * (len(VV) - len(V)); PIVOT = np.array([.105, .023, 1.331])
    for i, w in enumerate(names):
        for s_, k in ((1, "L"), (-1, "R")):
            full_ = sum(x for n, x in w.items() if n.startswith(tuple(f"J_Bip_{k}_{b}" for b in ("UpperArm", "LowerArm", "Hand")) + (f"Fix_{k}_ArmTop", f"Fix_{k}_Elbow", f"Cloth_Sleeve{k}", f"Ribbon_arm{k}"))); half_ = w.get(f"Fix_{k}_Deltoid", 0)
            if full_ + half_ < 1e-6: continue
            o = PIVOT * (s_, 1, 1); d = VV[i] - o; at_ = lambda a: np.array([d[0] * math.cos(a) + s_ * d[2] * math.sin(a) * 1, d[1], d[2] * math.cos(a) - s_ * d[0] * math.sin(a)]); VV[i] = VV[i] + full_ * (at_(deg_) - d) + half_ * (at_(deg_ / 2) - d) if (deg_ := math.radians(54)) else 0
# hair and cape with their own way from one colour to another
way = np.array([G["LENGTH"].get(i, 0) for i in range(len(V))]); T3 = {n: [np.array([int(c[k:k + 2], 16) for k in (0, 2, 4)], float) for c in v] for n, v in G["TIPS"].items()}
new = []
for a, b, c, n in tri:
    t = way[[a, b, c]].mean() if n in T3 else 0; q = round(t * 6); m = f"{n}{q}" if n in T3 else n
    if m not in col: col[m] = [x * (1 - q / 6) + y * q / 6 for x, y in zip(col[n], T3[n])]
    new.append((a, b, c, m))
tri = new; head_ = dict(mid=(0, .02, 1.60), high=.66)
pics = dict(round=lambda: [view(d, mid=(0, .06, .92), high=1.92) for d in ((0, -1, 0), (-1, 0, 0), (0, 1, 0))], two=lambda: [view((-.62, -.78, .1), mid=(0, .06, .92), high=1.92), view((-.36, -.62, .70), mid=(0, 0, .86), high=2.0), view((.45, .62, .64), mid=(0, 0, .86), high=2.0)],
            head=lambda: [view((0, -1, .02), **head_), view((-.62, -.78, .1), **head_), view((-.36, -.62, .70), **head_), view((-1, 0, .05), **head_), view((.3, 1, .1), **head_)], down=lambda: [view((0, -1, 0), mid=(0, .06, .92), high=1.92), view((-.62, -.78, .1), mid=(0, .06, .92), high=1.92), view((0, -1, .02), mid=(0, 0, 1.33), high=.62), view((.62, -.78, .5), mid=(0, 0, 1.33), high=.62), view((.2, 1, .1), mid=(0, 0, .95), high=1.9)], parts=lambda: [view((0, -1, 0), mid=(0, 0, 1.2), high=.62), view((0, -1, 0), mid=(0, 0, .82), high=.75), view((-1, -.3, 0), mid=(0, 0, .82), high=.75), view((-.3, -1, .1), mid=(-.3, 0, 1.3), high=.62), view((-.5, -.8, .3), mid=(0, 0, .15), high=.4)])[WHICH]()
Image.fromarray(np.hstack(pics)).save(OUT, quality=92)
