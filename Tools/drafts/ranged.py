"""ranged.py <worktree> <folder for pictures> [sheet.png]   The mage and the archer of each kingdom without Blender: the shapes of kingdom_ranged.py, posed and painted with the sums of golden.py.
Writes draft-<kind>.jpg (the sheet beside the draft; below, the stance from the camera of the fight from both sides, from the front and from behind) and draft-small.jpg (150 pixels high).
Every picture of a draft shows the body as the finished file carries it, that is turned round (Shape.turned). Prints the checks: edges, weights, triangles, fields, what the hands hold."""
import math, os, sys
import numpy as np
from PIL import Image, ImageOps
here = os.path.dirname(os.path.abspath(__file__))
R, OUT = os.path.abspath(sys.argv[1]).replace("\\", "/"), sys.argv[2]; SHEET = (sys.argv[3:] or ["D:/AnimeArt/HeroGacha/enemies/kingdoms/mage-ranged-sheet.png"])[0]
sys.argv = ["golden.py", R, OUT]; sys.path.insert(0, here); sys.dont_write_bytecode = True
import golden as D
import kingdom_ranged as K
parts = D.parts

# what each holds: (hand in the script, lean of the weapon)
HOLDS = dict(goldmage=(("R", .30, "staff"),), goldbow=(("L", 0.0, "bow"),), alchemist=(("R", 0.0, "flask"),), crossbow=(("R", 1.0, "crossbow"),), silverbow=(("L", 0.0, "bow"),), goldcaster=(("R", .30, "rod"),))

def aim(hand, m, lean, goal, up):
    """Turns a hand so that its weapon looks along goal, and what points up with the arms spread along up."""
    D.turned_so(hand + "_Hand", ((m * math.sin(lean), -math.cos(lean), 0), (0, 0, 1.)), (goal, up))
def quiet(m):
    """A quiet stand like that of the sheet, only to lay the pictures beside each other."""
    k = m.kind; pose = D.QUIET
    if k in ("alchemist", "crossbow"): pose = dict(D.QUIET, **{a: v for a, v in D.arrays(parts.STANCE[k]).items() if a in ("lead", "leadElbow", "rear", "rearElbow")})
    D.body.pose(pose)
    if k in ("goldmage", "goldbow", "goldcaster", "silverbow"):          # the arms further out than the golden three have them, so that what he holds is seen beside him
        for h, m_ in (("L", 1.), ("R", -1.)): D.turned_so(h + "_UpperArm", ((m_, 0, 0), (0, 0, 1.)), ((m_ * .80, .0, -.60), (m_ * .60, 0, .80))); D.turned_so(h + "_LowerArm", ((m_, 0, 0), (0, 0, 1.)), ((m_ * .60, -.55, -.58), (0, 0, 1.)))
    if k in ("goldmage", "goldcaster"): aim("R", -1, .30, (-.03, -.05, 1.), (0, -1, 0))
    if k in ("goldbow", "silverbow"): D.turned_so("L_Hand", ((0, -1., 0), (-1., 0, 0)), ((.03, -.05, 1.), (-1., -.1, 0)))
    if k == "alchemist": D.turned_so("R_Hand", ((0, -1., 0), (-1., 0, 0)), ((0, -.1, 1.), (1., 0, 0)))
    if k == "crossbow": aim("R", -1, 1.0, (.72, -.62, -.30), (.25, -.15, .95))
    return D.skin(m.s, m.V)

def shot(m, P, way, wide, high, scale, mid, over=2):
    """As the finished file is seen from `way`: the body of the script seen from the mirrored side, the picture mirrored."""
    flip = lambda q: (-q[0], q[1], q[2])
    return ImageOps.mirror(D.picture(m, P, flip(way), wide, high, scale, np.array(flip(mid), float), over))

ROW = dict(goldmage=0, goldbow=1, alchemist=2, crossbow=3, goldcaster=0, silverbow=3)
# on the sheet, in its own pixels: the top of the helmet and the soles of each row; the middle of each figure's body, for each column
HEAD = (80, 525, 988, 1627); SOLE = (413, 848, 1487, 2140); MIDDLE = ((652, 1530, 2390), (667, 1526, 2382), (662, 1528, 2357), (655, 1530, 2357))
FIGHT = D.FIGHT; OTHER = (-FIGHT[0], FIGHT[1], FIGHT[2]); MINE = (-FIGHT[0], 0, FIGHT[2]); FAR = (FIGHT[0], 0, FIGHT[2])          # MINE: the camera of the game, the enemy looking left
TALL_ = 640

def compare(m):
    kind = m.kind; row = ROW[kind]; sheet = ImageOps.expand(Image.open(SHEET).convert("RGB"), 400, (236, 236, 236)); lid = 1.53
    per = (SOLE[row] - HEAD[row]) / lid; metres = 2.32; scale = TALL_ / metres; k = scale / per; soles = TALL_ - 40; wide = 520
    out = Image.new("RGB", (wide * 2 * 3, TALL_ * 2), (236, 236, 236))
    P = quiet(m); low = P[:, 2].min()
    for i, (name, way) in enumerate(D.VIEWS):
        cx = MIDDLE[row][i]; box = (int(cx - wide / 2 / k) + 400, int(SOLE[row] - soles / k) + 400, int(cx + wide / 2 / k) + 400, int(SOLE[row] + 40 / k) + 400)
        out.paste(sheet.crop(box).resize((wide, TALL_), Image.LANCZOS), (wide * 2 * i, 0))
        d = np.array(way, float); d /= np.linalg.norm(d); up = d * -d[2] + (0, 0, 1); up /= np.linalg.norm(up); mid = np.array((0, 0, low)) + up * (soles - TALL_ / 2) / scale
        out.paste(shot(m, P, way, wide, TALL_, scale, mid), (wide * 2 * i + wide, 0)); D.write(out, (wide * 2 * i + 8, 6), "sheet, " + name); D.write(out, (wide * 2 * i + wide + 8, 6), "draft, " + name)
    G = m.posed(D.stance(kind)); wide = 780
    shots = [("fight camera, stance (as in the game, looking left)", MINE, (0, -.20, .88)), ("fight camera, from the other side", FAR, (0, -.20, .88)), ("stance from the front", (0, -1, .10), (0, -.20, .90)), ("stance from behind", (0, 1, .18), (0, -.10, .92))]
    for i, (name, way, mid) in enumerate(shots):
        out.paste(shot(m, G, way, wide, TALL_, scale * .92, mid), (wide * i, TALL_)); D.write(out, (wide * i + 8, TALL_ + 6), name)
    os.makedirs(OUT, exist_ok=True); out.save(f"{OUT}/draft-{kind}.jpg", quality=92)

def small_(models):
    """150 pixels high from the camera of the fight, all four in their stances; below, the same enlarged; last, seen from the other side."""
    row = Image.new("RGB", (1080, 300), (236, 236, 236))
    for j, way in enumerate((MINE, FAR)):
        for i, m in enumerate(models): row.paste(shot(m, m.posed(D.stance(m.kind)), way, 180, 150, 150 / 2.3, (0, -.20, .80), over=4), (180 * i, 150 * j))
    big = Image.new("RGB", (3240, 1200), (236, 236, 236)); big.paste(row, (1080, 0)); big.paste(row.resize((3240, 900), Image.NEAREST), (0, 300))
    big.save(f"{OUT}/draft-small.jpg", quality=95)

# ---------------------------------------------------------------- the checks
def own(s, hand):
    """Corners that have the bone of this hand alone."""
    return [i for i, w in enumerate(s.W) if list(w) == [hand + "_Hand"]]
def checks(m):
    s = m.s; kind = m.kind
    open_ = sum(len(v) != 2 for v in m.edges.values()); bare = sum(not w for w in s.W); most = max(len(w) for w in s.W)
    print(f"{kind}: triangles {s.triangles}, corners {len(s.V)}, open edges {open_}, corners without weight {bare}, most bones at a corner {most}")
    print("  faces of each field 0..15:", [s.C.count(c) for c in range(16)])
    V = np.array(s.V); held = set()
    for hand in "LR":
        idx = own(s, hand); name = next((n for h, _, n in HOLDS[kind] if h == hand), None)
        faces = {i for i, f in enumerate(s.F) if all(c in set(idx) for c in f)}; held |= faces
        if not idx: print(f"  {hand}_Hand alone (script): nothing"); continue
        lean = next((l for h, l, _ in HOLDS[kind] if h == hand), 0); sign = 1 if hand == "L" else -1
        fist = np.array(s.at(hand + "_Hand")) + (sign * .055, 0, 0); d = np.array((sign * math.sin(lean), -math.cos(lean), 0)); side = np.array((d[1], -d[0], 0)); q = V[idx] - fist
        print(f"  {hand}_Hand alone (script; {'left' if hand == 'R' else 'right'} hand of the file): {name}, {len(idx)} corners in {len({m.piece[f] for f in faces})} pieces; "
              f"along the weapon {(q @ d).max():.3f} ahead and {-(q @ d).min():.3f} behind the fist; level across {(q @ side).min():.3f} to {(q @ side).max():.3f}; up {q[:, 2].min():.3f} to {q[:, 2].max():.3f}")
    print("  largest share of a hand's bone on any other corner: %.2f" % max(max(w.get("L_Hand", 0), w.get("R_Hand", 0)) for w in s.W if list(w) not in (["L_Hand"], ["R_Hand"])))
    for name, key in (("stance", "Guard"), ("breathed out", "Sink")):
        got = D.clearance(m, D.stance(kind, key), held)
        print(f"  {name}: held things, edges through (and smallest distance) legs {got['legs'][1]} ({got['legs'][0]:.3f}), trunk and head {got['trunk and head'][1]} ({got['trunk and head'][0]:.3f})")
    others(m, held)

def thighs(m):
    """How many edges of the long cloth and of the legs go through each other in the stance: where this is more than a few, a leg shows through."""
    s = m.s; long = getattr(s, "long", set())
    if not long: return 0
    P = m.posed(D.stance(m.kind)); legs = {i for i, f in enumerate(s.F) if i not in long and all(sum(v for b, v in s.W[c].items() if b.endswith(("LowerLeg", "Foot", "UpperLeg"))) > .9 and s.V[c][2] < .60 for c in f)}
    A, B = m.T[np.isin(m.of, list(long))], m.T[np.isin(m.of, list(legs))]; E = lambda X: np.array(sorted({(min(a, b), max(a, b)) for t in X for a, b in ((t[0], t[1]), (t[1], t[2]), (t[2], t[0]))}))
    return D.crossings(P, E(A), B) + D.crossings(P, E(B), A)

def others(m, held):
    """What is stiff on the back and at the hip, and the helmet: edges that go through them in the stance."""
    s = m.s; P = m.posed(D.stance(m.kind)); print(f"  long cloth against the legs below .60: {thighs(m)} edges cross")
    def faces(bone, only_far=None): return {i for i, f in enumerate(s.F) if i not in held and all(list(s.W[c]) == [bone] for c in f) and (only_far is None or all(only_far(s.V[c]) for c in f))}
    E = lambda X: np.array(sorted({(min(a, b), max(a, b)) for t in X for a, b in ((t[0], t[1]), (t[1], t[2]), (t[2], t[0]))}))
    def cross(a, b):
        A, B = m.T[np.isin(m.of, list(a))], m.T[np.isin(m.of, list(b))]; return D.crossings(P, E(A), B) + D.crossings(P, E(B), A)
    legs = {i for i, f in enumerate(s.F) if i not in held and all(sum(v for b, v in s.W[c].items() if b.endswith(("LowerLeg", "Foot"))) > .5 for c in f)}
    helmet = faces("C_Head")
    if m.kind == "crossbow": back = faces("C_UpperChest", lambda p: p[1] > .15); print(f"  pavise: edges through lower legs {cross(back, legs)}, through the helmet {cross(back, helmet)}")
    if m.kind == "alchemist": back = faces("C_Chest", lambda p: p[1] > .12); print(f"  tank: edges through lower legs {cross(back, legs)}, through the helmet {cross(back, helmet)}")
    if m.kind == "goldbow": back = faces("C_Chest"); print(f"  quiver: edges through the helmet and halo {cross(back, helmet)}")
    pads = {i for i, f in enumerate(s.F) if all(set(s.W[c]) <= {"L_Shoulder", "R_Shoulder", "L_UpperArm", "R_UpperArm"} and s.W[c].get("L_Shoulder", 0) + s.W[c].get("R_Shoulder", 0) > .5 for c in f)}
    print(f"  shoulder plates through the helmet: {cross(pads, helmet)} edges")

def bow_tips(m):
    """The two tips from the middle of the fist, in the finished file (turned round, grown skeleton, arms spread)."""
    s = m.s; wrist = np.array(s.at("L_Hand")); fist = wrist + (.055, 0, 0); size = parts.SIZE2["L_Hand"]
    print("bow tips of goldbow from the middle of the fist (R_Hand of the file):")
    for u in (.70, -.70):
        d = np.array((0, -1., 0)); v = np.array((-1., 0, 0)); p = fist + d * u + v * K.bow_line(u); q = p - fist
        near = np.linalg.norm(np.array(s.V)[own(s, "L")] - p, axis=1).min()
        f = np.array((-q[0], q[1], q[2])) / size          # the file: mirrored, and as large as the grown skeleton has it
        print(f"  {'upper' if u > 0 else 'lower'} tip (thumb side {'+' if u > 0 else '-'}): file, Blender axes (x his left, -y ahead, z up) ({f[0]:.3f}, {f[1]:.3f}, {f[2]:.3f}); "
              f"Unity axes (x his right, y up, z ahead) ({-f[0]:.3f}, {f[2]:.3f}, {-f[1]:.3f}); in the build of the fight along {u:+.3f}, towards the body {K.bow_line(u):.3f}; nearest corner {near:.3f}")
    a, b = (np.array(s.back(tuple(x), {"L_Hand": 1})) for x in (wrist, fist)); g = (b - a) * (-1, 1, 1)
    print(f"  middle of the fist from the hand bone, file, Unity axes ({-g[0]:.3f}, {g[2]:.3f}, {-g[1]:.3f})")

if __name__ == "__main__":
    want = os.environ.get("KINDS", "").split() or list(ROW)
    models = [D.Model(k) for k in want]
    for m in models:
        checks(m)
        if m.kind == "goldbow": bow_tips(m)
        compare(m)
    small_(models)
    print("pictures in", OUT)
