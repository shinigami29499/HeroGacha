"""severine.py <worktree> <out.jpg> [round|two|head|blade]   Severine without Blender: arms out, light from TONE, Lin's finished face as a stand-in. Only for finding mistakes early; half a minute a sheet, run the sheets side by side."""
import sys, ast
R, OUT = sys.argv[1:3]; WHICH = (sys.argv[3:] or ["round"])[0]; src = open(R + "/Tools/drafts/lin.py", encoding="utf-8").read(); sys.argv = ["lin.py", R, "severine", OUT, WHICH]
exec(src[:src.index('take("make_red.py", "SPOT TRUNK')])
take("make_severine.py", "SHADED COLOURS NAMES TRUNK Z around front VEILTOP TORN veil VEILU HAIRROW mix mane OVER fall_ MANE LOCKS SIDE BAND TILT ROLL SIDEWARD BACKWARD UPWARD cap GRIP POMMEL GUARD TIP bend blade_at CHARM MOUTH SHEATH_ LONG_ UPSIDE ACROSS sheath RIBBON".split())
for n in ast.parse(open(f"{here}/make_severine.py", encoding="utf-8").read()).body:
    if isinstance(n, (ast.For, ast.Assign)) and ("SIDE[k]" in ast.unparse(n) or ast.unparse(n).startswith(("BACKWARD", "(BAND", "BAND", "(BACKWARD", "UPWARD", "SIDEWARD", "(TILT", "TILT", "(POMMEL", "POMMEL", "(MOUTH", "MOUTH"))): exec(compile(ast.Module([n], []), "make_severine.py", "exec"), G)
G["WRISTX"] = np.linspace(.40, .57, 12); G["WRIST"] = np.stack([G["WRISTX"] * 0 + .0245, G["WRISTX"] * 0 + 1.3315, np.interp(G["WRISTX"], [.40, .57], [.034, .028]), np.interp(G["WRISTX"], [.40, .57], [.033, .022])], 1)
code = compile(open(f"{here}/severine_parts.py", encoding="utf-8").read(), "severine_parts.py", "exec")
for low in (True, False):
    for n in "VFCKWSP": G[n] = []
    G["TONE"].clear(); G["LOW"] = low; G["WHOLE"] = False; exec(code, G); cnt = {}
    for f in G["F"]:
        for a, b in zip(f, f[1:] + f[:1]): cnt[min(a, b), max(a, b)] = cnt.get((min(a, b), max(a, b)), 0) + 1
    by = {}
    for c, f in zip(G["C"], G["F"]): by[c] = by.get(c, 0) + len(f) - 2
    print("low" if low else "full", "triangles", sum(len(f) - 2 for f in G["F"]), "open edges", sum(c != 2 for c in cnt.values()), "corners in the fight", len([1 for p, r in zip(G["V"], G["P"]) if callable(r) and r(Vector(p))]), by)
first = src.index("V = np.array(G"); exec(src[first:src.index("# which pictures")])
head_ = dict(mid=(0, .02, 1.58), high=.62); g_ = tuple(G["GRIP"] + Vector((0, -.35, 0)))
pics = dict(round=lambda: [view(d, mid=(0, .06, .92), high=1.92) for d in ((0, -1, 0), (1, 0, 0), (0, 1, 0))], two=lambda: [view((-1, 0, 0), mid=(0, .06, .92), high=1.92), view((-.36, -.62, .70), mid=(0, 0, .86), high=2.0), view((.45, .62, .64), mid=(0, 0, .86), high=2.0)],
            head=lambda: [view((0, -1, .02), **head_), view((-.62, -.78, .1), **head_), view((-.36, -.62, .70), **head_), view((.36, -.62, .70), **head_), view((-1, .5, .05), **head_)], blade=lambda: [view((-1, 0, 0), (0, 0, 1), g_, 1.15), view((1, -.1, .1), (0, 0, 1), (.2, .25, .85), .95)])[WHICH]()
Image.fromarray(np.hstack(pics)).save(OUT, quality=92)
