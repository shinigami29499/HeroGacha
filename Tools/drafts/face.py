"""face.py <worktree> <out.jpg> [now] [full]   Lin's face without Blender: the finished face of Assets/Design/Hero.fbx with its pictures and normals, shaped by card_face() of hero_face.py, under the new hair of red_parts.py. Four views: front, three quarters, the camera of the fight, and the side; below them the same at the size of a fight. "now": without card_face(); "full": the hair of the grown body, not of the fight.
The pictures of eyes and brows are read from <PICTURES>/Design when PICTURES is set (python Tools/paint_eyes.py <PICTURES>/Design red), else from Assets/Design."""
import sys, os, io, contextlib, hashlib
R, OUT = sys.argv[1:3]; NOW = "now" in sys.argv[3:]; FULL = "full" in sys.argv[3:]; sys.argv = ["lin.py", R, "lin", OUT, "head"]
src = open(R + "/Tools/drafts/lin.py", encoding="utf-8").read()
if FULL: src = src.replace("for low in (False, True)", "for low in (True, False)")
with contextlib.redirect_stdout(io.StringIO()): exec(src[:src.index("# the finished face, grown back")])
sys.argv = ["mesh.py", R + "/Assets/Design/Hero.fbx", R + "/Assets/Design/materials.txt", "-"]; g = {"__name__": "x"}
code = open(R + "/Tools/sim/mesh.py", encoding="utf-8").read(); exec(compile(code[:code.index("for gid, g in things.items()")], "mesh.py", "exec"), g)
val, get, name, things, up_, down = (g[k] for k in ("val", "get", "name", "things", "up", "down")); own = os.environ.get("PICTURES") and os.path.join(os.environ["PICTURES"], "Design")
pictures = {f: np.array(Image.open(os.path.join(own, f) if own and os.path.exists(os.path.join(own, f)) else f"{R}/Assets/Design/{f}").convert("RGBA")).astype(float) for f in set(g["looks"].values())}
for gid, geo in things.items():
    if geo[0] != "Geometry" or get(geo, "PolygonVertexIndex") is None: continue
    model = next(b for b in up_[gid] if b in things and things[b][0] == "Model"); have = [name(things[a]).split(".")[0] for a in down[model] if a in things and things[a][0] == "Material"]
    if any("FaceMouth" in h for h in have) and name(things[model]) != "Full": break
v = np.array(val(geo, "Vertices"), float).reshape(-1, 3); idx = np.array(val(geo, "PolygonVertexIndex")); ends = np.where(idx < 0)[0]; idx = np.where(idx < 0, -idx - 1, idx)
skin_ = next(things[a] for a in down[gid] if a in things and things[a][1][2] == b"Skin"); cl = things[down[skin_[1][0]][0]] if down[skin_[1][0]][0] in things else None
M = np.array(val(cl, "TransformLink")).reshape(4, 4).T @ np.array(val(cl, "Transform")).reshape(4, 4).T; turn = np.array([[-1, 0, 0], [0, 0, -1], [0, 1, 0.]])
fp = (np.c_[v, np.ones(len(v))] @ M.T)[:, :3] @ turn.T; hd = np.array([0, .02, 1.432]); fp = hd + (fp - hd) / .88
nl = get(geo, "LayerElementNormal"); N = np.array(val(nl, "Normals"), float).reshape(-1, 3); ni = get(nl, "NormalsIndex"); N = N[ni[1][0]] if ni else N; N = N[idx] if val(nl, "MappingInformationType") == b"ByVertice" else N; N = N @ M[:3, :3].T @ turn.T; N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9
ul = get(geo, "LayerElementUV"); UV = np.array(val(ul, "UV")).reshape(-1, 2); ui = get(ul, "UVIndex"); UV = UV[ui[1][0]] if ui else UV
mats = np.array(val(get(geo, "LayerElementMaterial"), "Materials")); mats = np.repeat(mats, len(ends)) if len(mats) == 1 else mats
part = {h: set() for h in have}; corners, b = [], 0
for f, e in enumerate(ends):
    m = have[mats[f]]; part[m] |= set(idx[b:e + 1].tolist())
    for k in range(b + 1, e): corners.append((b, k, k + 1, mats[f]))
    b = e + 1
of = lambda w: sorted(i for h, s in part.items() if w in h for i in s)
if not NOW:
    ns = {"math": math, "np": np}; tree = ast.parse(open(R + "/Tools/hero_face.py", encoding="utf-8").read())
    for n in tree.body:
        if isinstance(n, ast.FunctionDef) and n.name == "card_map" or isinstance(n, ast.Assign) and ast.unparse(n.targets[0]) == "JAW_LINE": exec(compile(ast.Module([n], []), "hero_face.py", "exec"), ns)
    fp = ns["card_map"](fp, of("_Face_00_SKIN"), of("EyeIris"), of("FaceMouth"))(fp, of("EyeIris") + of("EyeHighlight"), of("FaceBrow"))
print("face", fp[of("_Face_00_SKIN")].min(0).round(4), "iris", np.abs(fp[of("EyeIris")]).mean(0).round(4), "corners", len(fp))
FRONT = lambda m: .005 if "EyeIris" in m else .008 if "Highlight" in m else .035 if "Brow" in m else .006 if "FaceEye" in m else 0
def view(d, mid, high, size, over=2):
    d = np.array(d, float); d /= np.linalg.norm(d); r = np.cross((0, 0, 1), d); r /= np.linalg.norm(r); u = np.cross(d, r); big = size * over; k = big / high; light = d * .45 - r * .35 + u * .8; light /= np.linalg.norm(light)
    px = np.full((big, big, 3), (142, 151, 140.)); buf = np.full((big, big), -9.); who = np.zeros((big, big), int)
    def draw(P, attr, paint, ahead, tag):
        q = P - mid; x, y, z = big / 2 + q @ r * k, big / 2 - q @ u * k, q @ d + ahead
        x0, x1, y0, y1 = max(0, int(x.min())), min(big - 1, int(x.max()) + 1), max(0, int(y.min())), min(big - 1, int(y.max()) + 1); det = (y[1] - y[2]) * (x[0] - x[2]) + (x[2] - x[1]) * (y[0] - y[2])
        if x0 > x1 or y0 > y1 or abs(det) < 1e-9: return
        Y, X = np.mgrid[y0:y1 + 1, x0:x1 + 1]; a = ((y[1] - y[2]) * (X - x[2]) + (x[2] - x[1]) * (Y - y[2])) / det; b = ((y[2] - y[0]) * (X - x[2]) + (x[0] - x[2]) * (Y - y[2])) / det; c = 1 - a - b; D = a * z[0] + b * z[1] + c * z[2]
        s = slice(y0, y1 + 1), slice(x0, x1 + 1); ok = (a >= -.001) & (b >= -.001) & (c >= -.001) & (D > buf[s])
        if not ok.any(): return
        q = a[ok][:, None] * attr[0] + b[ok][:, None] * attr[1] + c[ok][:, None] * attr[2]; col_, al = paint(q); part_ = px[s]; part_[ok] = part_[ok] * (1 - al) + col_ * al; deep = buf[s]; old = deep[ok]; hit = al[:, 0] > .5; old[hit] = D[ok][hit] - ahead; deep[ok] = old; w = who[s]; o = w[ok]; o[hit] = tag; w[ok] = o
    store = os.path.join(os.path.dirname(os.path.abspath(OUT)), "hair-%s.npz" % hashlib.md5(repr((V.tobytes(), T.tobytes(), tone.tobytes(), tuple(d), high, big)).encode()).hexdigest()[:12])      # the hair is drawn once and kept beside the picture
    if os.path.exists(store): kept_ = np.load(store); px, buf, who = kept_["px"], kept_["buf"], kept_["who"]
    else:
        n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-12
        for i, t in enumerate(T):
            if V[t][:, 2].max() < mid[2] - high: continue
            base, dark, pale = col[tri[i][3]]; lit = .25 * (n[i] @ light * np.sign(n[i] @ d) > .25)
            def hair(q): h = q * .75 + lit; return dark + (base - dark) * np.clip(h / .5, 0, 1) + (pale - base) * np.clip((h - .6) / .4, 0, 1), np.ones_like(h)
            draw(V[t], tone[t][:, None], hair, 0, 1)
        np.savez(store, px=px, buf=buf, who=who)
    order = sorted(corners, key=lambda c: FRONT(have[c[3]]))
    for a, b, c, m in order:
        m = have[m]; pic = pictures[g["looks"][m]]; at = np.c_[UV[[a, b, c]], N[[a, b, c]]]
        def skin(q, pic=pic, m=m):
            h, w = pic.shape[:2]; X = np.clip(q[:, 0] % 1 * w - .5, 0, w - 1.001); Y = np.clip((1 - q[:, 1] % 1) * h - .5, 0, h - 1.001); i, j = Y.astype(int), X.astype(int); s, t = (Y - i)[:, None], (X - j)[:, None]
            p = (pic[i, j] * (1 - s) + pic[i + 1, j] * s) * (1 - t) + (pic[i, j + 1] * (1 - s) + pic[i + 1, j + 1] * s) * t; al = p[:, 3:] / 255 if "SKIN" not in m and "White" not in m and "Mouth" not in m else np.ones((len(p), 1)); rgb = p[:, :3].copy()
            if "SKIN" in m: lit = q[:, 2:] @ light / (np.linalg.norm(q[:, 2:], axis=1) + 1e-9); f = np.clip((lit + .02) / .06, 0, 1)[:, None]; rgb = rgb * (np.array([.97, .93, .93]) * (1 - f) + f)
            return rgb, al
        draw(fp[[idx[a], idx[b], idx[c]]], at, skin, FRONT(m), 2)
    e = np.zeros_like(buf, bool)
    for ax in (0, 1): e[(slice(1, None), slice(None)) if ax == 0 else (slice(None), slice(1, None))] |= np.abs(np.diff(buf, axis=ax)) > .012
    px[e] *= .35; return Image.fromarray(np.clip(px, 0, 255).astype(np.uint8)).resize((size, size), Image.LANCZOS)
ways = [(0, -1, .02), (-.62, -.78, .1), (-.36, -.62, .70), (-1, 0, .0)]; top = [view(d, np.array((0, 0, 1.555)), .40, 520) for d in ways]
o = Image.new("RGB", (2080, 640), (142, 151, 140)); [o.paste(p, (520 * i, 0)) for i, p in enumerate(top)]
for i, p in enumerate(top): s = p.resize((36, 36), Image.LANCZOS); o.paste(s, (520 * i + 40, 562)); o.paste(s.resize((108, 108), Image.NEAREST), (520 * i + 120, 526))
o.save(OUT, quality=93)
