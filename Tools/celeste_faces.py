"""celeste_faces.py: does the staff, its head or a hand cover Celeste's face, as the game's camera sees it (FollowCam.cs)? Run through celeste_film.py ... faces.
Every second step of the simulation (30 a second) is looked at from several places: she may stand up to 4 m beside the middle of the picture and face up to 50 degrees into or out of it.
Facing the other side she is the mirror image, so one side stands for both. A moment counts when one point of her face that the camera would see lies behind the staff or a hand.
The staff travels from side to side and no faster than a hand moves, so every view keeps its own memory of where it was (play_moves.py, Body.swung).
A long run can be cut up: FACEFROM, FACETO (moments), FACEOUT (a file that gets the counts). FACEQUICK: 6 views instead of 16. FACESTUCK: only whether the staff sticks in her body, hair or clothes."""
import re
_P = math.radians(44); _AWAY = 12.
def _camera(yaw, dx):
    """The camera from her root, in her space (near the viewer, up, to the enemy), when she is turned yaw degrees into the picture and stands dx metres beside its middle."""
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)); x, y, z = -dx, .38 + _AWAY * math.sin(_P), -.62 - _AWAY * math.cos(_P)
    return vec(x * s - z * c, y, x * c + z * s)
VIEWS = [(f"yaw {a:+d}, {d:+d} m", _camera(a, d)) for a in (-50, -25, 0, 25, 50) for d in (-4, 0, 4)]
VIEWS.append(("film", TO.T @ np.array((-math.cos(SIDE), -.40, math.sin(SIDE))) * _AWAY + vec(0, .9, 0)))
if os.environ.get("FACEQUICK"): VIEWS = [q for q in VIEWS if "+0 m" in q[0] or q[0] == "film"]
_HAND = re.compile(r"J_Bip_[LR]_(Hand|Thumb|Index|Middle|Ring|Little)")

def _depth(tris, pts):
    """Least depth of the triangles (n, 3, 3) at every point (m, 2) of the screen; inf where there is none."""
    z = np.full(len(pts), np.inf)
    for k in range(0, len(tris), 64):
        t = tris[k:k + 64]; a = t[:, 0, :2]; e = t[:, 1, :2] - a; f = t[:, 2, :2] - a; det = e[:, 0] * f[:, 1] - f[:, 0] * e[:, 1]; keep = np.abs(det) > 1e-12; t, a, e, f, det = t[keep], a[keep], e[keep], f[keep], det[keep]
        if not len(t): continue
        lo, hi = t[..., :2].min((0, 1)), t[..., :2].max((0, 1)); near = np.nonzero(((pts >= lo) & (pts <= hi)).all(1))[0]
        if not len(near): continue
        g = pts[near, None, :] - a[None]; u = (g[..., 0] * f[:, 1] - g[..., 1] * f[:, 0]) / det; v = (g[..., 1] * e[:, 0] - g[..., 0] * e[:, 1]) / det
        d = t[None, :, 0, 2] + u * (t[:, 1, 2] - t[:, 0, 2]) + v * (t[:, 2, 2] - t[:, 0, 2])
        z[near] = np.minimum(z[near], np.where((u >= -.01) & (v >= -.01) & (u + v <= 1.01), d, np.inf).min(1))
    return z

def _cover(face_, things, px=.003):
    """face_, things: triangles (n, 3, 3) in (right, up, depth) on a screen at her face. Number of points px metres apart where a thing lies before the face."""
    lo, hi = face_[..., :2].reshape(-1, 2).min(0), face_[..., :2].reshape(-1, 2).max(0)
    things = things[((things[..., :2].max(1) >= lo) & (things[..., :2].min(1) <= hi)).all(1) & (things[..., 2].min(1) < face_[..., 2].max())]
    if not len(things): return 0
    lo = np.maximum(lo, things[..., :2].reshape(-1, 2).min(0)); hi = np.minimum(hi, things[..., :2].reshape(-1, 2).max(0))
    gx, gy = np.meshgrid(np.arange(lo[0], hi[0] + px, px), np.arange(lo[1], hi[1] + px, px)); pts = np.stack([gx.ravel(), gy.ravel()], 1)
    o = _depth(things, pts); got = np.isfinite(o)
    if not got.any(): return 0
    f = _depth(face_, pts[got]); return int((np.isfinite(f) & (o[got] < f - .002)).sum())

class Part:
    """Skins only the corners that are looked at (the same sums as Actor.places without a mood), with the triangles numbered anew."""
    def __init__(s, actor, tris):
        need = np.unique(np.concatenate([t.ravel() for t in tris.values()])); new = np.full(len(actor.co), -1); new[need] = np.arange(len(need)); k = new[actor.r] >= 0
        s.r, s.w, s.names = new[actor.r[k]], actor.w[k], actor.names; s.used, s.c = np.unique(actor.c[k], return_inverse=True)
        s.co = (np.c_[actor.co[need], np.ones(len(need))] @ actor.m.T)[s.r]; s.sum = np.maximum(actor.sum[need], 1e-9)[:, None]; s.tris = {n: new[t] for n, t in tris.items()}
    def places(s, frame):
        tab = np.array([np.array(frame[n]) if (n := s.names[i]) in frame else np.eye(4) for i in s.used])[:, :3]; out = np.zeros((len(s.sum), 3))
        np.add.at(out, s.r, np.einsum("nij,nj->ni", tab[s.c], s.co) * s.w[:, None]); return out / s.sum

class Faces:
    def pose(s, B, p, view):
        """Posed with what this view remembers of the moments before."""
        B.clock = s.count / 30; B.swung = s.memory.get(view); B.pose(p); s.memory[view] = B.swung; fists(B, 1., .25 + .75 * max(B.grip, B.hold_robe)); hold_staff(B); B.place()
    def __init__(s): s.memory = {}; s.full = {}; s.got = None; s.count = 0; s.bad = {}; s.worst = {}; s.views = {}; s.gap = {}; s.stuck = {}; s.why = {}; s.shown = {}
    def pick(s, body):
        names = body.names; main = np.full(len(body.co), -1); best = np.zeros(len(body.co))
        for r, c, w in zip(body.r, body.c, body.w):
            if w > best[r]: best[r], main[r] = w, c
        def all_(ok): good = np.array([main[i] >= 0 and ok(names[main[i]]) for i in range(len(main))]); return body.tri[good[body.tri].all(1)]
        s.got = dict(staff=all_(lambda n: n in ("Staff", "Lantern")), hands=all_(lambda n: bool(_HAND.match(n))))
        print("CHECK parts", {k: len(v) for k, v in s.got.items()}, "face", len(head.tri) if "head" in globals() else "")
    def see(s, label, B, body, head, mood, p):
        s.tick = getattr(s, "tick", 0) + 1
        if s.tick % 2: return
        if s.got is None:
            s.pick(body)
            if os.environ.get("FACEDIAG"):
                B.pose(p); fr = B.frame(); fc = head.places(fr, None); h = TO @ (B.at[B_("C_Head")] + B.D[B_("C_Head")] @ vec(0, .09, .03)); d = fc - h; v = TO @ unit(B.eye); o = d - np.outer(d @ v, v); q = np.linalg.norm(o, axis=1)
                print("DIAG face screen radius 50/90/99/max", np.percentile(q, [50, 90, 99, 100]).round(3), "mean off", (TO.T @ d.mean(0)).round(3), "min", (TO.T @ d.min(0)).round(3), "max", (TO.T @ d.max(0)).round(3), "staffends", np.array(STAFF_ENDS) * B.size["Staff"], "size", B.size["Staff"], B.size[B_("C_Head")])
                pl = body.places(fr); st = pl[np.unique(s.got["staff"])] - TO @ B.at["Staff"]; t = st @ (TO @ B.staff_way); r = np.linalg.norm(st - np.outer(t, TO @ B.staff_way), axis=1)
                for lo, hi in ((-1, -.3), (-.3, .3), (.3, .38), (.38, .45), (.45, .56), (.56, .7)):
                    k = (t >= lo) & (t < hi); print("DIAG staff", lo, hi, k.sum(), round(float(r[k].max()), 3) if k.any() else None)
                sys.exit()
        if s.count < int(os.environ.get("FACEFROM", "0")):          # moments already looked at in a run that was stopped: she only moves on
            s.count += 1; return
        if s.count >= int(os.environ.get("FACETO", "1000000")): s.report(); sys.exit()
        if os.environ.get("FACESTUCK"):
            if s.count % 500 == 0: print("PROGRESS", s.count, label, flush=True)
            s.pose(B, p, "game"); s.count += 1; s.cut(label, B, body); return
        hit = {}; gap = 0.
        if not hasattr(s, "part"): s.part = Part(body, s.got)
        for k, (name, eye) in enumerate(VIEWS):
            # the staff gives way to the camera that looks, so she is posed anew for every one
            B.eye = eye; s.pose(B, p, name); gap = max(gap, B.gap)
            if B.grip > .99: s.full[label] = max(s.full.get(label, 0), B.gap)
            fr = B.frame(); pl = s.part.places(fr)
            if k == 0:          # the head is the same from everywhere
                fc = head.places(fr, mood); ft = fc[head.tri]; mid = fc.mean(0); normal = np.cross(ft[:, 1] - ft[:, 0], ft[:, 2] - ft[:, 0])
                if (np.einsum("ij,ij->i", normal, ft.mean(1) - mid)).sum() < 0: normal = -normal
            C = TO @ (B.root + eye); F = mid - C; far = np.linalg.norm(F); F /= far; R = np.cross(F, (0, 0, 1)); R /= np.linalg.norm(R); U = np.cross(R, F)
            def screen(t): d = t - C; z = d @ F; return np.stack([d @ R * far / z, d @ U * far / z, z], -1)
            front = ft[np.einsum("ij,ij->i", normal, C - ft[:, 0]) > 0]
            if not len(front): continue
            face_ = screen(front)
            for part, tris in s.part.tris.items():
                n = _cover(face_, screen(pl[tris]))
                if n and getattr(B, 'left', 0) is not None: s.why[(part, 'no room' if B.left > .002 else 'model')] = s.why.get((part, 'no room' if B.left > .002 else 'model'), 0) + 1
                if n and s.shown.get(label, 0) < 20: s.shown[label] = s.shown.get(label, 0) + 1; print("HIT", s.count, label, "|", name, part, n, "left %.3f" % getattr(B, "left", 0), "grip %.2f gap %.3f" % (B.grip, B.gap), flush=True)
                if n: hit[part] = max(hit.get(part, 0), n); s.views[name] = s.views.get(name, 0) + 1
        del B.eye; s.pose(B, p, "game")
        if s.count % 100 == 0: print("PROGRESS", s.count, label, {k: sum(a[k] for a in s.bad.values()) for k in ("any",)}, flush=True)
        s.count += 1; s.gap[label] = max(s.gap.get(label, 0), gap)
        s.cut(label, B, body)
        a = s.bad.setdefault(label, dict(moments=0, staff=0, hands=0, any=0)); a["moments"] += 1
        if hit: a["any"] += 1
        for k, n in hit.items(): a[k] += 1; s.worst[(label, k)] = max(s.worst.get((label, k), 0), n)
    def cut(s, label, B, body):
        """Does the staff stick in her body, cape or hair? Counted in the film's own view."""
        if s.tick % 6 != 0: return
        if not hasattr(s, "faces_"): c = Cuts(simple); s.faces_ = [f for ws in c.faces.values() for f in ws]
        pl = [Vector(x) for x in body.places(B.frame())]; n = len(BVHTree.FromPolygons(pl, s.got["staff"].tolist()).overlap(BVHTree.FromPolygons(pl, s.faces_)))
        a = s.stuck.setdefault(label, [0, 0]); a[0] += n > 0; a[1] += 1
    def more(s, go, stand_, calm, back, hit, fall):
        """Beyond the film: every direction and speed, and moves begun out of a walk."""
        for k in range(12):
            a = math.radians(30 * k)
            for v in (.9, 1.7, 2.2): go(f"walk every way", 1.3, lambda t: calm, (v * math.cos(a), v * math.sin(a))); go("stopping", .5, None)
        for k in range(6):
            way = (1.7 * math.cos(math.radians(60 * k)), 1.7 * math.sin(math.radians(60 * k)))
            for name in ACTS: go("moves out of a walk", 1.0, lambda t: calm, way); go("moves out of a walk", 1.6, lambda t: back(name, t))
            go("moves out of a walk", 1.0, lambda t: calm, way); go("hit out of a walk", 1.35, hit)
    def report(s):
        if os.environ.get("FACEOUT"): json.dump(dict(count=s.count, first=int(os.environ.get("FACEFROM", "0")), views=len(VIEWS), bad=s.bad, gap=s.gap, full=s.full, stuck=s.stuck, seen=s.views), open(os.environ["FACEOUT"], "w"))
        print("CHECK face, moments looked at", s.count, "views", len(VIEWS))
        total = dict(moments=0, staff=0, hands=0, any=0)
        for label, a in s.bad.items():
            print("CHECK face", f"{label:32}", " ".join(f"{k} {v}" for k, v in a.items()), "gap %.3f" % s.gap[label], {k: s.worst[(label, k)] for k in ("staff", "hands") if (label, k) in s.worst})
            for k in total: total[k] += a[k]
        print("CHECK face TOTAL", total)
        print("CHECK face why", s.why)
        for label, (n, of) in s.stuck.items(): print("CHECK face stuck", f"{label:32}", n, "of", of)
        print("CHECK face views", dict(sorted(s.views.items(), key=lambda q: -q[1])))
