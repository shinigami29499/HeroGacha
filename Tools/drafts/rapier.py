"""rapier.py <worktree> <out.jpg>   Lielle's rapier alone, without Blender: from the back of her hand, from the other side, along the bar, and whole."""
import sys, ast
R, OUT = sys.argv[1:3]; src = open(R + "/Tools/drafts/lin.py", encoding="utf-8").read(); sys.argv = ["lin.py", R, "lielle", OUT]
exec(src[:src.index('take("hero_base.py"' if 'take("hero_face.py"' not in src else 'take("hero_face.py"')])
take("hero_base.py", "MID SIZE skull deg eased step rigid HEADW V F C K W S P add loft FLAT TONE shade frames tube slab ball box LOW WHOLE".split())
take("make_lielle.py", "SHADED COLOURS NAMES RAPIER BLADE".split()); G["U"] = Vector; take("hero_dress.py", ["tone", "there"]); take("lielle_parts.py", ["flower"])
part = open(R + "/Tools/lielle_parts.py", encoding="utf-8").read(); part = part[part.index("# ---------------------------------------------------------------- rapier"):]
for low in (False, True):
    for n in "VFCKWSP": G[n] = []
    G["TONE"].clear(); G["LOW"] = low; G["WHOLE"] = False; exec(part, G); cnt = {}
    for f in G["F"]:
        for a, b in zip(f, f[1:] + f[:1]): cnt[min(a, b), max(a, b)] = cnt.get((min(a, b), max(a, b)), 0) + 1
    print("low" if low else "full", "triangles", sum(len(f) - 2 for f in G["F"]), "open edges", sum(c != 2 for c in cnt.values()))
V = VV = np.array(G["V"]); tri = [(f[0], f[i], f[i + 1], c) for f, c in zip(G["F"], G["C"]) for i in range(1, len(f) - 1)]; T = TT = np.array([t[:3] for t in tri])
rgb = lambda c: np.array([int(c[k:k + 2], 16) for k in (0, 2, 4)], float); col = {n: (rgb(c), rgb(d), np.minimum(255, rgb(c) * 1.05 + 6)) for n, (c, d) in G["SHADED"].items()}; tone = np.array([G["TONE"].get(i, .55) for i in range(len(V))])
exec(src[src.index("def view(d,"):src.index("# which pictures")])
m = tuple(G["hilt"](.02, 0)); back_ = np.array(tuple(G["hilt"](0, 0, 1))) - np.array(tuple(G["hilt"](0, 0))); side = np.array(tuple(G["hilt"](0, 1))) - np.array(tuple(G["hilt"](0, 0))); up_ = tuple(-side)
Image.fromarray(np.hstack([view(back_, up_, m, .34, 640), view(-back_, up_, m, .34, 640), view(side, tuple(back_), m, .34, 640), view(back_, up_, tuple(G["hilt"](.38, 0)), 1.1, 640)])).save(OUT, quality=92)
