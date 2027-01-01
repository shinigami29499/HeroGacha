"""kit.py : the bricks of the modelled battle scenery (Environment lead). Used by build.py inside Blender; nothing here is a picture or a mesh of somebody else.

Everything is counted as in the game: x to the right, y up, z away from the camera, metres. A Shape is a heap of triangles with what Scene.shader reads:
colour (sRGB, alpha 0: it glows), look (LOOK below), sway (how much the wind moves it), wear (worn light edges), ao (how much open sky it sees, baked by build.py).
"""
import math, random
import numpy as np
import bmesh
from mathutils import Matrix, Vector

LOOK = dict(paint=0, wood=1, straw=2, char=3, leaf=4, cloth=5, metal=6, window=7, clay=8, tile=9, marble=10, moss=11, mirror=12, ice=13)


def hexa(tone, a=1.0):
    if isinstance(tone, str):
        return np.array([int(tone[i:i + 2], 16) / 255 for i in (0, 2, 4)] + [a])
    return np.array(tone if len(tone) == 4 else [*tone, a], float)


def mix(a, b, k):
    return hexa(a) * (1 - k) + hexa(b) * k


def unit(v):
    v = np.asarray(v, float)
    return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-9)


def turn(yaw=0, pitch=0, roll=0):
    """Degrees, as Unity's Euler(pitch, yaw, roll)."""
    y, x, z = (math.radians(a) for a in (yaw, pitch, roll))
    ry = np.array([[math.cos(y), 0, math.sin(y)], [0, 1, 0], [-math.sin(y), 0, math.cos(y)]])
    rx = np.array([[1, 0, 0], [0, math.cos(x), -math.sin(x)], [0, math.sin(x), math.cos(x)]])
    rz = np.array([[math.cos(z), -math.sin(z), 0], [math.sin(z), math.cos(z), 0], [0, 0, 1]])
    return ry @ rx @ rz


class Shape:
    KEYS = ('p', 'n', 'o', 'c', 'uv', 'look', 'sway', 'wear')

    def __init__(self, p, t, n, o=None, c=(1, 1, 1, 1), uv=None, look='paint', sway=0., wear=0.):
        k = len(p)
        self.p, self.n, self.t = np.asarray(p, float).reshape(-1, 3), unit(n).reshape(-1, 3), np.asarray(t, int).reshape(-1, 3)
        self.o = self.n.copy() if o is None else unit(o).reshape(-1, 3)
        self.c = np.broadcast_to(hexa(c) if not isinstance(c, np.ndarray) or c.ndim == 1 else c, (k, 4)).copy()
        self.uv = np.zeros((k, 2)) if uv is None else np.asarray(uv, float).reshape(-1, 2)
        if not k == len(self.n) == len(self.o) == len(self.uv):
            raise ValueError(f'corners {k}, normals {len(self.n)}, outward {len(self.o)}, places {len(self.uv)}')
        full = lambda v: np.broadcast_to(np.asarray(v, float), (k,)).copy()
        self.look, self.sway, self.wear = full(LOOK[look] if isinstance(look, str) else look), full(sway), full(wear)

    def copy(self):
        s = Shape.__new__(Shape)
        for k in (*self.KEYS, 't'):
            setattr(s, k, getattr(self, k).copy())
        return s

    def at(self, x=0, y=0, z=0, yaw=0, pitch=0, roll=0, big=1., squash=1.):
        s = self.copy(); m = turn(yaw, pitch, roll); k = np.array([1, squash, 1]) * big
        s.p = (s.p * k) @ m.T + np.array([x, y, z]); s.n = unit(s.n / k) @ m.T; s.o = unit(s.o / k) @ m.T
        return s

    def bent(self, f):
        """Moves every point by f(p) -> p; the directions stay."""
        s = self.copy(); s.p = f(s.p); return s

    def tinted(self, k=1., tone=None, much=0.):
        s = self.copy()
        if tone is not None:
            s.c[:, :3] = s.c[:, :3] * (1 - much) + hexa(tone)[:3] * much
        s.c[:, :3] = np.clip(s.c[:, :3] * k, 0, 1); return s

    def mirrored(self, y):
        """Its image in still water at the height y. It keeps its own light: a mirror shows the lit side."""
        s = self.copy(); s.p[:, 1] = 2 * y - s.p[:, 1]; return s

    def shaded(self, low, high, y0, y1):
        """Colour times low at the height y0, times high at y1."""
        s = self.copy(); k = np.clip((s.p[:, 1] - y0) / (y1 - y0), 0, 1)[:, None]
        s.c[:, :3] = np.clip(s.c[:, :3] * (np.asarray(low) * (1 - k) + np.asarray(high) * k), 0, 1); return s


def join(*many):
    many = [m for m in many if m is not None]; s = Shape.__new__(Shape); base = 0; t = []
    for m in many:
        t.append(m.t + base); base += len(m.p)
    s.t = np.concatenate(t)
    for k in Shape.KEYS:
        setattr(s, k, np.concatenate([getattr(m, k) for m in many]))
    return s


# ---------------------------------------------------------------- from bmesh

def grab(bm, tone, look='paint', smooth=0, worn=(), along=None):
    """Takes a bmesh over. smooth: faces that meet at less than so many degrees are drawn round. worn: faces of a bevel. along: way of the grain (default: the longest side)."""
    worn = {f for f in worn if f.is_valid}; bm.normal_update()
    tri = bmesh.ops.triangulate(bm, faces=bm.faces[:], quad_method='BEAUTY', ngon_method='BEAUTY'); bm.normal_update()
    was = {}
    for new, old in tri['face_map'].items():
        was[new] = old
    limit = math.cos(math.radians(smooth)); P, N, O, W, T = [], [], [], [], []
    size = [max(v.co[i] for v in bm.verts) - min(v.co[i] for v in bm.verts) for i in range(3)]
    grain = along if along is not None else int(np.argmax(size)); uv = []
    for f in bm.faces:
        T.append((len(P), len(P) + 1, len(P) + 2)); own = f in worn or was.get(f) in worn
        for v in f.verts:
            n = f.normal.copy()
            if smooth:
                n = Vector((0, 0, 0))
                for g in v.link_faces:
                    if g.normal.dot(f.normal) >= limit:
                        n += g.normal * g.calc_area()
            P.append(v.co[:]); N.append(n[:] if n.length > 1e-9 else f.normal[:]); O.append(v.normal[:]); W.append(1. if own else 0.)
            flat = int(np.argmax([abs(a) for a in f.normal])); rest = [i for i in range(3) if i != flat]
            up = grain if grain in rest else rest[1]; side = rest[0] if rest[1] == up else rest[1]
            uv.append((v.co[side], v.co[up]))
    bm.free()
    return Shape(P, T, N, O, tone, uv, look, 0, W)


def box(sx, sy, sz, tone, look='paint', bevel=.02, seg=1, top=1., jitter=0., rng=None, along=None, foot=True):
    """A block standing on the ground (foot) or around its middle. top: how much narrower its upper side is."""
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1)
    for v in bm.verts:
        k = top if v.co.y > 0 else 1
        v.co = Vector((v.co.x * sx * k, (v.co.y + (.5 if foot else 0)) * sy, v.co.z * sz * k))
        if jitter:
            v.co += Vector([(rng or random).uniform(-jitter, jitter) for _ in range(3)])
    worn = ()
    if bevel:
        worn = bmesh.ops.bevel(bm, geom=bm.edges[:], offset=min(bevel, min(sx, sy, sz) * .45), segments=seg, profile=.6, affect='EDGES')['faces']
    return grab(bm, tone, look, 30 if seg > 1 else 0, worn, along)


def rock(size, tone, rng, squash=.7, cuts=9, detail=2):
    """A boulder: a ball cut flat from many sides, its edges worn round."""
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=detail, radius=1)
    planes = [(unit([rng.gauss(0, 1), rng.gauss(.2, .8), rng.gauss(0, 1)]), rng.uniform(.55, .86)) for _ in range(cuts)]
    for v in bm.verts:
        p = np.array(v.co[:])
        for n, d in planes:
            over = p @ n - d
            if over > 0:
                p = p - n * over * .93
        v.co = Vector((p[0] * size, max(p[1], -.35) * size * squash, p[2] * size * rng.uniform(.98, 1.02)))
    s = grab(bm, tone, 'paint', 24); up = np.clip(s.n[:, 1], 0, 1)
    s.wear = np.where(up > .75, .25, 0); return s


# ---------------------------------------------------------------- by formula

def sheet(f, across, up, tone, look='paint', flip=False, wide=1., high=1., round_=False, sway=0.):
    """A bent surface f(u, v) -> xyz, both 0 to 1. The normals follow the shape."""
    u, v = np.meshgrid(np.linspace(0, 1, across + 1), np.linspace(0, 1, up + 1)); e = 1e-3
    F = lambda a, b: np.stack(np.broadcast_arrays(*f(a, b)), -1).astype(float)
    p = F(u, v); n = np.cross(F(u, np.clip(v + e, 0, 1)) - F(u, np.clip(v - e, 0, 1)), F(np.clip(u + e, 0, 1), v) - F(np.clip(u - e, 0, 1), v)); n = unit(n) * (-1 if flip else 1)
    i = np.arange((across + 1) * (up + 1)).reshape(up + 1, across + 1); a, b, c, d = i[:-1, :-1].ravel(), i[:-1, 1:].ravel(), i[1:, :-1].ravel(), i[1:, 1:].ravel()
    t = np.concatenate([np.stack([a, c, b], 1), np.stack([b, c, d], 1)])
    if flip:
        t = t[:, ::-1]
    return Shape(p.reshape(-1, 3), t, n.reshape(-1, 3), None, tone, np.stack([u.ravel() * wide, v.ravel() * high], 1), look, (sway * v).ravel() if np.ndim(sway) == 0 else sway)


def lathe(shape, tone, sides=16, look='paint', smooth=True, cap=True):
    """A turned body: [(radius, height), ...] from below upwards. Every step of the outline keeps its own edge."""
    parts = []
    for (r0, h0), (r1, h1) in zip(shape, shape[1:]):
        if abs(r0 - r1) + abs(h0 - h1) < 1e-5:
            continue
        a = np.arange(sides + 1) * 2 * math.pi / sides; way = np.stack([np.cos(a), 0 * a, np.sin(a)], 1); up = np.array([0, 1, 0])
        n = way * (h1 - h0) + up * (r0 - r1); p = np.concatenate([way * r0 + up * h0, way * r1 + up * h1]); k = np.arange(sides); q = sides + 1
        t = np.concatenate([np.stack([k, k + q, k + 1], 1), np.stack([k + 1, k + q, k + q + 1], 1)])
        if smooth:
            nn = np.concatenate([n, n])
            o = np.concatenate([way + up * (r0 - r1) * .5, way + up * (r0 - r1) * .5]); uv = np.stack([np.tile(a * max(r0, r1), 2), np.repeat([0, math.hypot(r1 - r0, h1 - h0)], q)], 1)
            parts.append(Shape(p, t, nn, o, tone, uv, look))
        else:
            v = p[t].reshape(-1, 3); fn = unit(np.cross(v[1::3] - v[::3], v[2::3] - v[::3])); parts.append(Shape(v, np.arange(len(v)).reshape(-1, 3), np.repeat(fn, 3, 0), unit(v - [0, (h0 + h1) / 2, 0]), tone, np.stack([np.arctan2(v[:, 2], v[:, 0]) * max(r0, r1), v[:, 1]], 1), look))
    return join(*parts)


def tube(points, r0, r1, tone, sides=7, look='wood', rough=0., rng=None, steps=4):
    """A bent pipe that gets thinner: branch, rope, beam."""
    P = np.array(points, float); m = len(P) - 1; k = np.linspace(0, m, m * steps + 1); i = np.minimum(k.astype(int), m - 1); t = (k - i)[:, None]
    a, b, c, d = P[np.maximum(i - 1, 0)], P[i], P[i + 1], P[np.minimum(i + 2, m)]
    q = .5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t ** 2 + (3 * b - a - 3 * c + d) * t ** 3); way = unit(np.gradient(q, axis=0))
    s = np.cross(way, np.where(np.abs(way[:, 1:2]) > .9, [[1., 0, 0]], [[0, 1., 0]])); s = unit(s); u = np.cross(s, way)
    A = np.arange(sides + 1) * 2 * math.pi / sides; r = np.linspace(r0, r1, len(q))[:, None, None]
    if rough:
        w = np.array([[rng.uniform(1 - rough, 1 + rough) for _ in range(sides)] for _ in q]); r = r * np.concatenate([w, w[:, :1]], 1)[..., None]
    n = s[:, None] * np.cos(A)[None, :, None] + u[:, None] * np.sin(A)[None, :, None]; p = q[:, None] + n * r; W = sides + 1; idx = np.arange(len(q) * W).reshape(-1, W)
    e, f, g, h = idx[:-1, :-1].ravel(), idx[:-1, 1:].ravel(), idx[1:, :-1].ravel(), idx[1:, 1:].ravel(); tri = np.concatenate([np.stack([e, f, g], 1), np.stack([f, h, g], 1)])
    long = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))])
    uv = np.stack([np.tile(A * max(r0, r1), len(q)), np.repeat(long, W)], 1)
    ends = [Shape(np.concatenate([p[j], q[j][None]]), [(x, x + 1, W) if j else (x + 1, x, W) for x in range(sides)], np.tile(way[j] * (1 if j else -1), (W + 1, 1)), None, tone, None, look) for j in (0, -1)]
    return join(Shape(p.reshape(-1, 3), tri, n.reshape(-1, 3), None, tone, uv, look), *ends)


def blades(n, reach, high, tones, rng, wide=.035, lean=.5, sway=1., stiff=.35):
    """A tuft of grass: bent blades from one spot. Their normals look up, so that they take the light of the ground."""
    P, T, C, N, S = [], [], [], [], []
    for _ in range(n):
        a = rng.uniform(0, 6.283); r = reach * math.sqrt(rng.random()); foot = np.array([math.cos(a) * r, 0, math.sin(a) * r]); b = a + rng.uniform(-.8, .8); h = high * rng.uniform(.55, 1.15)
        way = np.array([math.cos(b), 0, math.sin(b)]); side = np.array([1, 0, 0]) * rng.uniform(.7, 1) + np.array([0, 0, rng.uniform(-.5, .5)]); side = unit(side) * wide * rng.uniform(.7, 1.3); l = lean * h * rng.uniform(.4, 1.2)
        tone = mix(tones[0], tones[1], rng.random()); i = len(P)
        for k, w in ((0, 1.), (.5, .8), (1, 0)):
            q = foot + way * l * k * k + np.array([0, h * (k - .18 * k * k), 0]); c = tone * np.array([*([.62 + .5 * k] * 3), 1])
            for s in ((-1, 1) if w else (0,)):
                P.append(q + side * s * w); C.append(np.clip(c, 0, 1)); N.append(unit([way[0] * .25, 1, -.35])); S.append(sway * k * stiff)
        T += [(i, i + 2, i + 1), (i + 1, i + 2, i + 3), (i + 2, i + 4, i + 3)]
    return Shape(P, T, N, None, np.array(C), None, 'leaf', np.array(S))


def leaves(centre, r, n, tones, rng, size=.10, flat=.8, sway=.25, droop=0., long=1.6, core=True):
    """A clump of leaves: pointed leaves on a ball around a dark heart; light on top. The normals are those of the ball, so the clump is shaded as one soft mass."""
    cx = np.asarray(centre, float); g = np.array([[rng.gauss(0, 1) for _ in range(3)] for _ in range(n)]); d = unit(g); d[:, 1] = np.abs(d[:, 1]) * 1.0 - .25; d = unit(d)
    at = cx + d * np.array([1, flat, 1]) * r * np.array([[rng.uniform(.72, 1.08)] for _ in range(n)]); P, T, C, N = [], [], [], []
    for q, w in zip(at, d):
        up = unit(np.array([rng.gauss(0, .6), rng.gauss(.25 - droop, .5), rng.gauss(0, .6)]) + w * .6); s = unit(np.cross(up, w + np.array([.01, .02, .03]))); l = size * rng.uniform(.7, 1.3); i = len(P); k = np.clip(.5 + .5 * w[1] + rng.uniform(-.18, .18), 0, 1); tone = mix(tones[0], tones[1], k)
        P += [q - up * l * long * .5, q + s * l * .5, q + up * l * long * .5, q - s * l * .5]; C += [tone * [.8, .8, .8, 1], tone, np.clip(tone * [1.12, 1.12, 1.12, 1], 0, 1), tone]; N += [unit(w + [0, .25, 0])] * 4; T += [(i, i + 1, i + 2), (i, i + 2, i + 3)]
    s = Shape(P, T, N, None, np.array(C), None, 'leaf', sway)
    if not core:
        return s
    ball = lathe([(0, -.62), (.5, -.5), (.80, -.1), (.72, .35), (.42, .66), (0, .74)], mix(tones[0], '101010', .25), 9, 'leaf').at(*cx, big=r)
    ball.p[:, 1] = cx[1] + (ball.p[:, 1] - cx[1]) * flat; ball.sway[:] = sway; return join(ball, s)


def cloth(w, h, tone, rng, fold=.05, sway=1., torn=False, look='cloth', cut=0.):
    """A hanging cloth that looks at the camera, its upper edge at y 0, falling to -h. torn: its lower edge is ragged; cut: a swallow tail so deep."""
    ph = rng.uniform(0, 6); rag = [rng.uniform(0, .22) if torn else 0 for _ in range(13)]
    f = lambda u, v: ((u - .5) * w, -v * h * (1 - np.interp(u, np.linspace(0, 1, 13), rag)) + cut * v * (1 - np.abs(u * 2 - 1)), fold * np.sin(u * 9 + ph) * (.3 + v))
    return sheet(f, 12, 6, tone, look, True, w, h, sway=sway * .5)          # one side is enough: the shader draws both


def beam(a, b, w, h, tone, look='wood', bevel=.012, rng=None):
    """A squared timber from a to b."""
    a, b = np.asarray(a, float), np.asarray(b, float); d = b - a; l = np.linalg.norm(d); s = box(w, h, l, tone, look, bevel, along=2, foot=False, jitter=.006 if rng else 0, rng=rng)
    z = d / l; x = np.cross([0, 1, 0], z); x = unit(x) if np.linalg.norm(x) > 1e-3 else np.array([1., 0, 0]); y = np.cross(z, x); m = np.stack([x, y, z], 1)
    s.p = s.p @ m.T + (a + b) / 2; s.n = s.n @ m.T; s.o = s.o @ m.T; return s


def flame(x, y, z, wide, high, own):
    """A quad for Flame.shader; red: its own shape."""
    p = [(x - wide / 2, y, z), (x + wide / 2, y, z), (x - wide / 2, y + high, z), (x + wide / 2, y + high, z)]
    return Shape(p, [(0, 2, 1), (1, 2, 3)], [(0, 0, -1)] * 4, None, (own, 0, 0, 1), [(0, 0), (1, 0), (0, 1), (1, 1)])


def fine_split(shape, longest):
    """Cuts long triangles until no side is longer than so many metres, so that baked shade has places to live in. Far behind and far below the court they may be five times as long."""
    s = shape.copy()
    for _ in range(7):
        a, b, c = s.p[s.t[:, 0]], s.p[s.t[:, 1]], s.p[s.t[:, 2]]; l = np.stack([np.linalg.norm(b - a, axis=1), np.linalg.norm(c - b, axis=1), np.linalg.norm(a - c, axis=1)], 1); mid = (a + b + c) / 3; far = l.max(1) > longest * np.where((mid[:, 2] > 12) | (mid[:, 1] < -5.5), 5, 1)
        if not far.any():
            break
        k = l.argmax(1); r = np.arange(len(s.t)); i, j, o = s.t[r, k], s.t[r, (k + 1) % 3], s.t[r, (k + 2) % 3]; i, j, o = i[far], j[far], o[far]; new = len(s.p) + np.arange(len(i))
        for key in Shape.KEYS:
            v = getattr(s, key); m = (v[i] + v[j]) / 2; setattr(s, key, np.concatenate([v, unit(m) if key in 'no' else m]))
        s.t = np.concatenate([s.t[~far], np.stack([i, new, o], 1), np.stack([new, j, o], 1)])
    return s
