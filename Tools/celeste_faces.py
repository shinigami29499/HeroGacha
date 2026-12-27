"""celeste_faces.py: does the staff, its head or a hand cover Celeste's face, as the game's camera sees it (FollowCam.cs)? Run through celeste_film.py ... faces.
Every step of the simulation (60 a second) is looked at from several places: she may stand up to 4 m beside the middle of the picture and face up to 50 degrees into or out of it.
Facing the other side she is the mirror image, so one side stands for both. A moment counts when one point of her face that the camera would see lies behind the staff or a hand."""
import re
_P = math.radians(44); _AWAY = 12.
def _camera(yaw, dx):
    """The camera from her root, in her space (near the viewer, up, to the enemy), when she is turned yaw degrees into the picture and stands dx metres beside its middle."""
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)); x, y, z = -dx, .38 + _AWAY * math.sin(_P), -.62 - _AWAY * math.cos(_P)
    return vec(x * s - z * c, y, x * c + z * s)
VIEWS = [(f"yaw {a:+d}, {d:+d} m", TO @ _camera(a, d)) for a in (-50, -25, 0, 25, 50) for d in (-4, 0, 4)]
VIEWS.append(("film", np.array((-math.cos(SIDE), -.40, math.sin(SIDE))) * _AWAY + np.array((0, 0, .9))))
_HAND = re.compile(r"J_Bip_[LR]_(Hand|Thumb|Index|Middle|Ring|Little)")

def _cover(face_, things, px=.002):
    """face_, things: triangles (n, 3, 3) in (right, up, depth) on a screen at her face. Area in pixels of px metres where a thing lies before the face."""
    lo, hi = face_[..., :2].reshape(-1, 2).min(0), face_[..., :2].reshape(-1, 2).max(0)
    things = things[((things[..., :2].max(1) >= lo) & (things[..., :2].min(1) <= hi)).all(1)]
    if not len(things): return 0
    w, h = (np.ceil((hi - lo) / px).astype(int) + 1)
    def draw(tris):
        z = np.full((h, w), np.inf)
        for t in tris:
            a, b, c = (t[:, :2] - lo) / px; det = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
            if abs(det) < 1e-9: continue
            x0, y0 = np.maximum(np.floor(np.minimum(np.minimum(a, b), c)).astype(int), 0); x1, y1 = np.minimum(np.ceil(np.maximum(np.maximum(a, b), c)).astype(int) + 1, (w, h))
            if x0 >= x1 or y0 >= y1: continue
            gx, gy = np.meshgrid(np.arange(x0, x1) - a[0], np.arange(y0, y1) - a[1])
            u = (gx * (c[1] - a[1]) - gy * (c[0] - a[0])) / det; v = (gy * (b[0] - a[0]) - gx * (b[1] - a[1])) / det; inside = (u >= -.01) & (v >= -.01) & (u + v <= 1.01)
            if inside.any(): q = z[y0:y1, x0:x1]; q[inside] = np.minimum(q[inside], (t[0, 2] + u * (t[1, 2] - t[0, 2]) + v * (t[2, 2] - t[0, 2]))[inside])
        return z
    f = draw(face_); o = draw(things); return int((o < f - .002).sum())

class Faces:
    def __init__(s): s.got = None; s.count = 0; s.bad = {}; s.worst = {}; s.views = {}; s.gap = {}
    def pick(s, body):
        names = body.names; main = np.full(len(body.co), -1); best = np.zeros(len(body.co))
        for r, c, w in zip(body.r, body.c, body.w):
            if w > best[r]: best[r], main[r] = w, c
        def all_(ok): good = np.array([main[i] >= 0 and ok(names[main[i]]) for i in range(len(main))]); return body.tri[good[body.tri].all(1)]
        s.got = dict(staff=all_(lambda n: n in ("Staff", "Lantern")), hands=all_(lambda n: bool(_HAND.match(n))))
        print("CHECK parts", {k: len(v) for k, v in s.got.items()}, "face", len(head.tri) if "head" in globals() else "")
    def see(s, label, B, body, head, mood):
        if s.got is None: s.pick(body)
        fr = B.frame(); pl = body.places(fr); fc = head.places(fr, mood); ft = fc[head.tri]; mid = fc.mean(0); normal = np.cross(ft[:, 1] - ft[:, 0], ft[:, 2] - ft[:, 0])
        if (np.einsum("ij,ij->i", normal, ft.mean(1) - mid)).sum() < 0: normal = -normal
        root = TO @ B.root; hit = {}
        for name, at in VIEWS:
            C = root + at; F = mid - C; far = np.linalg.norm(F); F /= far; R = np.cross(F, (0, 0, 1)); R /= np.linalg.norm(R); U = np.cross(R, F)
            def screen(t): d = t - C; z = d @ F; return np.stack([d @ R * far / z, d @ U * far / z, z], -1)
            front = ft[np.einsum("ij,ij->i", normal, C - ft[:, 0]) > 0]
            if not len(front): continue
            face_ = screen(front)
            for part, tris in s.got.items():
                n = _cover(face_, screen(pl[tris]))
                if n: hit[part] = max(hit.get(part, 0), n); s.views[name] = s.views.get(name, 0) + 1
        s.count += 1; s.gap[label] = max(s.gap.get(label, 0), B.gap)
        a = s.bad.setdefault(label, dict(moments=0, staff=0, hands=0, any=0)); a["moments"] += 1
        if hit: a["any"] += 1
        for k, n in hit.items(): a[k] += 1; s.worst[(label, k)] = max(s.worst.get((label, k), 0), n)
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
        total = dict(moments=0, staff=0, hands=0, any=0)
        for label, a in s.bad.items():
            print("CHECK face", f"{label:32}", " ".join(f"{k} {v}" for k, v in a.items()), "gap %.3f" % s.gap[label], {k: s.worst[(label, k)] for k in ("staff", "hands") if (label, k) in s.worst})
            for k in total: total[k] += a[k]
        print("CHECK face TOTAL", total)
        print("CHECK face views", dict(sorted(s.views.items(), key=lambda q: -q[1])))
