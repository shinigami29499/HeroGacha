"""isveig.py <worktree> <out.jpg> [round|two|head|axe|shirt]   Isveig without Blender: arms out, light from TONE, Lin's finished face as a stand-in. Only for finding mistakes early; about half a minute a sheet, run the sheets side by side."""
import sys, ast
R, OUT = sys.argv[1:3]; WHICH = (sys.argv[3:] or ["round"])[0]; src = open(R + "/Tools/drafts/lin.py", encoding="utf-8").read(); sys.argv = ["lin.py", R, "isveig", OUT, WHICH]
exec(src[:src.index('take("make_red.py", "SPOT TRUNK')])
take("make_isveig.py", "SHADED COLOURS NAMES TRUNK Z around front SASHTOP HEM sash SASHU PARTING FRINGE KNOTS LONG LOCKS SIDE CURL DRAKE GRIP PX FIST RING_ CHAINLONG CHAIN CHARM".split())
for n in ast.parse(open(f"{here}/make_isveig.py", encoding="utf-8").read()).body:
    if isinstance(n, ast.For) and "SIDE[k]" in ast.unparse(n): exec(compile(ast.Module([n], []), "make_isveig.py", "exec"), G)
G["LOCKS"]["Hair_lock_curl"] = [G["CURL"][i] for i in (0, 2, 4)]
G["WRISTX"] = np.linspace(.40, .57, 12); G["WRIST"] = np.stack([G["WRISTX"] * 0 + .022, G["WRISTX"] * 0 + 1.331, np.interp(G["WRISTX"], [.40, .57], [.034, .026]), np.interp(G["WRISTX"], [.40, .57], [.032, .022])], 1)
code = compile(open(f"{here}/isveig_parts.py", encoding="utf-8").read(), "isveig_parts.py", "exec")
for low in (True, False):
    for n in "VFCKWSP": G[n] = []
    G["TONE"].clear(); G["LOW"] = low; G["WHOLE"] = False; exec(code, G); cnt = {}
    for f in G["F"]:
        for a, b in zip(f, f[1:] + f[:1]): cnt[min(a, b), max(a, b)] = cnt.get((min(a, b), max(a, b)), 0) + 1
    by = {}
    for c, f in zip(G["C"], G["F"]): by[c] = by.get(c, 0) + len(f) - 2
    print("low" if low else "full", "triangles", sum(len(f) - 2 for f in G["F"]), "open edges", sum(c != 2 for c in cnt.values()), "bones", len({b for w in G["W"] for b in w}), "corners in the fight", len([1 for p, r in zip(G["V"], G["P"]) if callable(r) and r(Vector(p))]), by)
first = src.index("V = np.array(G"); exec(src[first:src.index("# which pictures")])
half = "head" == WHICH; head_ = dict(mid=(0, .02, 1.58), high=.62); g_ = tuple(G["GRIP"][-1] + Vector((0, -.12, 0)))
pics = dict(round=lambda: [view(d, mid=(0, .06, .92), high=1.92) for d in ((0, -1, 0), (1, 0, 0), (0, 1, 0))], two=lambda: [view((-1, 0, 0), mid=(0, .06, .92), high=1.92), view((-.36, -.62, .70), mid=(0, 0, .86), high=2.0), view((.45, .62, .64), mid=(0, 0, .86), high=2.0)],
            shirt=lambda: [view(d, mid=(0, .02, 1.16), high=.62) for d in ((0, -1, 0), (.82, -.57, .05), (1, 0, 0), (0, 1, 0))], head=lambda: [view((0, -1, .02), **head_), view((-.62, -.78, .1), **head_), view((-.36, -.62, .70), **head_), view((.36, -.62, .70), **head_), view((1, .1, .05), **head_)], axe=lambda: [view((-1, 0, 0), (0, -1, 0), g_, .95), view((0, 0, -1), (0, -1, 0), g_, .95)])[WHICH]()
Image.fromarray(np.hstack(pics)).save(OUT, quality=92)
