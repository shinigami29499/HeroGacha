"""build.py : builds one set of the battle scenery from its script in sets/ and writes what the game loads.

    blender -b --factory-startup --python-exit-code 1 -P Tools/scenery/build.py -- <set> [<out folder>] [--blend file.blend]

Out (default Assets/Game/Resources/Scenery): <set>.bytes (the meshes, read by Scenery.cs) and <set>-shade.png (the soft shade that the things throw on the ground).
Blender is a heavy job: run it through .claude/scripts/heavy.py. A set takes well under a minute.
"""
import importlib, os, random, struct, sys, time, zlib
import numpy as np

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import kit
from mathutils.bvhtree import BVHTree

# Where the ground reaches, and the picture of the shade on it: x from, z from, width, depth (Scenery.cs has the same numbers).
AREA = (-17., -7.5, 34., 25.)
SHADE = (408, 300)
PARTS = ('land', 'court', 'back', 'mirror', 'fine', 'water', 'fire')          # the order in the file


class Set:
    """What a script in sets/ fills. court: stands on the flat court and throws the painted shadow; back: behind and below it; mirror: the image of things in still water; fine: grass and leaves, left out on the lightest level."""
    def __init__(self, seed):
        self.rng = random.Random(seed); self.parts = {k: [] for k in PARTS}; self.height = lambda x, z: 0 * x; self.lamps = []; self.water = -.35

    def add(self, part, *shapes):
        for s in shapes:
            self.parts[part].append(s)

    def wet(self, *shapes, split=.7):
        """Stands in or over still water: it gets its mirror image, which is seen through the surface at self.water. split: longest edge before the cut at the water; 0 for upright things."""
        def cut(p):          # what is under the water is not drawn, in neither of the two
            p[:, 1] = np.maximum(p[:, 1], self.water - .02); return p
        for x in shapes:
            x = (kit.fine_split(x, split) if split else x).bent(cut); self.add('back', x); self.add('mirror', x.mirrored(self.water - .015))

    def lamp(self, x, y, z, power=1.):
        self.lamps.append((x, y, z, power))

    def spread(self, n, x, z, gap=0., clear=lambda x, z: True):
        """n places in a field, no two nearer than gap."""
        out = []
        for _ in range(n * 30):
            p = (self.rng.uniform(*x), self.rng.uniform(*z))
            if len(out) == n:
                break
            if clear(*p) and all((p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2 > gap * gap for q in out):
                out.append(p)
        return out


def land(s):
    """The ground: flat where the fight is, shaped by s.height behind and before it."""
    x = np.linspace(AREA[0], AREA[0] + AREA[2], 86); z = np.concatenate([np.linspace(AREA[1], -3.2, 9), np.linspace(3.2, 11, 40), np.linspace(11.5, AREA[1] + AREA[3], 13)])
    X, Z = np.meshgrid(x, z); Y = np.where((Z >= -3.2) & (Z <= 3.21), 0, s.height(X, Z)); i = np.arange(X.size).reshape(X.shape); a, b, c, d = i[:-1, :-1].ravel(), i[:-1, 1:].ravel(), i[1:, :-1].ravel(), i[1:, 1:].ravel()
    dz, dx = np.gradient(Y, z, x); n = np.stack([-dx.ravel(), np.ones(X.size), -dz.ravel()], 1)
    return kit.Shape(np.stack([X.ravel(), Y.ravel(), Z.ravel()], 1), np.concatenate([np.stack([a, c, b], 1), np.stack([b, c, d], 1)]), n)


def upright(s):
    """Turns every triangle so that its front is where its normals look."""
    a, b, c = (s.p[s.t[:, i]] for i in range(3)); bad = (np.cross(b - a, c - a) * s.n[s.t].sum(1)).sum(1) < 0; s.t[bad] = s.t[bad][:, ::-1]; return s


def rays(n):
    """Ways of a half ball around (0, 0, 1), more of them near its top."""
    k = (np.arange(n) + .5) / n; a = np.arange(n) * 2.39996; r = np.sqrt(k); return np.stack([r * np.cos(a), r * np.sin(a), np.sqrt(1 - k)], 1)


def sky(tree, p, n, count, far, lift=.012):
    """0..1: how much of the open sky each place sees; what is near takes more away."""
    base = rays(count); out = np.ones(len(p)); t = np.cross(n, np.where(np.abs(n[:, 1:2]) > .9, [[1., 0, 0]], [[0, 1., 0]])); t = kit.unit(t); b = np.cross(n, t)
    ways = base[None, :, 0:1] * t[:, None] + base[None, :, 1:2] * b[:, None] + base[None, :, 2:3] * n[:, None]; start = p + n * lift; hit = tree.ray_cast
    for i in range(len(p)):
        lost = 0; q = start[i].tolist()
        for w in ways[i].tolist():
            d = hit(q, w, far)[3]
            if d is not None:
                lost += 1 - d / far * .75
        out[i] = 1 - lost / count
    return out


def packed(s):
    """Same corners once; 32 bytes each, as Scenery.cs reads them."""
    v = np.zeros(len(s.p), dtype=[('p', '<f4', 3), ('n', 'i1', 4), ('o', 'i1', 4), ('c', 'u1', 4), ('uv', '<f2', 2), ('e', 'u1', 4)])
    v['p'] = np.round(s.p, 4); v['n'][:, :3] = np.round(s.n * 127); v['o'][:, :3] = np.round(s.o * 127); v['c'] = np.round(np.clip(s.c, 0, 1) * 255); v['uv'] = np.round(s.uv, 3)
    v['e'] = np.round(np.clip(np.stack([s.look / 255, s.sway, s.ao, s.wear], 1), 0, 1) * 255)
    once, back = np.unique(v.view('V32'), return_inverse=True); return once.view(v.dtype), back.reshape(-1)[s.t]


def png(path, grey):
    h, w = grey.shape; raw = b''.join(b'\0' + grey[y].tobytes() for y in range(h)); chunk = lambda k, d: struct.pack('>I', len(d)) + k + d + struct.pack('>I', zlib.crc32(k + d))
    with open(path, 'wb') as f:
        f.write(b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 0, 0, 0, 0)) + chunk(b'IDAT', zlib.compress(raw, 9)) + chunk(b'IEND', b''))


def main():
    a = sys.argv[sys.argv.index('--') + 1:]; blend = a[a.index('--blend') + 1] if '--blend' in a else None; name = a[0]
    out = a[1] if len(a) > 1 and not a[1].startswith('--') else os.path.join(HERE, '..', '..', 'Assets', 'Game', 'Resources', 'Scenery'); os.makedirs(out, exist_ok=True); start = time.time()
    s = Set(11); importlib.import_module('sets.' + name).build(s, kit); s.add('land', land(s)); parts = {}
    for k in PARTS:
        if s.parts[k]:
            one = kit.join(*s.parts[k]); one = kit.fine_split(one, .7) if k in ('court', 'back', 'mirror') else one; parts[k] = upright(one)
    P, T, base = [], [], 0
    for k in ('land', 'court', 'back'):
        if k in parts:
            P.append(parts[k].p); T.append(parts[k].t + base); base += len(parts[k].p)
    tree = BVHTree.FromPolygons(np.concatenate(P).tolist(), np.concatenate(T).tolist())
    for k, m in parts.items():
        m.ao = np.ones(len(m.p))
        if k in ('court', 'back', 'mirror'):
            at = m.p * [1, -1, 1] + [0, 2 * s.water, 0] if k == 'mirror' else m.p          # an image has the shade of the thing itself
            key, back = np.unique(np.round(np.concatenate([at, m.n * .5], 1), 2), axis=0, return_inverse=True); m.ao = sky(tree, key[:, :3], kit.unit(key[:, 3:]), 12, 1.5)[back.reshape(-1)]
        elif k == 'fine':          # one place for each small thing is enough: every 8th corner, the ones between take the nearest before
            i = np.arange(0, len(m.p), 8); m.ao = np.repeat(sky(tree, m.p[i], np.tile([0., 1, 0], (len(i), 1)), 6, 1.2, .05), 8)[:len(m.p)] * .5 + .5
    built = time.time() - start
    w, h = SHADE; X, Z = np.meshgrid(AREA[0] + (np.arange(w) + .5) / w * AREA[2], AREA[1] + (np.arange(h) + .5) / h * AREA[3]); Y = np.where((Z >= -3.2) & (Z <= 3.21), 0, s.height(X, Z)); shade = np.ones(w * h)
    near = np.flatnonzero(((Z > 2.2) & (Z < 13) | (Z < -2.2)).ravel()); p = np.stack([X.ravel(), Y.ravel(), Z.ravel()], 1)[near]; shade[near] = sky(tree, p, np.tile([0., 1, 0], (len(p), 1)), 14, 1.3, .03); shade = shade.reshape(h, w)
    soft = np.pad(shade, 1, 'edge'); shade = (soft[:-2, 1:-1] + soft[2:, 1:-1] + soft[1:-1, :-2] + soft[1:-1, 2:] + soft[1:-1, 1:-1] * 2) / 6
    png(os.path.join(out, name + '-shade.png'), np.round(np.clip(shade, 0, 1)[::-1] * 255).astype(np.uint8))
    with open(os.path.join(out, name + '.bytes'), 'wb') as f:
        lamps = (s.lamps + [(0, -50, 0, 0)] * 6)[:6]; f.write(b'SCN1' + struct.pack('<24f', *[x for l in lamps for x in l]) + struct.pack('<i', len(parts)))
        for k, m in parts.items():
            v, t = packed(m); f.write(k.encode().ljust(8, b'\0') + struct.pack('<ii', len(v), t.size) + v.tobytes() + t.astype('<u4').tobytes()); print(f'{k}: {len(v)} corners, {t.size // 3} triangles')
    if blend:
        show(parts, blend)
    print(f'{name}: built and shaded in {built:.0f} s, all in {time.time() - start:.0f} s')


def show(parts, path):
    """The same as a Blender file, to look at."""
    import bpy
    bpy.ops.wm.read_factory_settings(use_empty=True)
    skin = bpy.data.materials.new('Painted'); skin.use_nodes = True; n = skin.node_tree.nodes; c = n.new('ShaderNodeVertexColor'); c.layer_name = 'tone'; skin.node_tree.links.new(c.outputs['Color'], n['Principled BSDF'].inputs['Base Color'])
    for k, m in parts.items():
        me = bpy.data.meshes.new(k); me.from_pydata(m.p[:, [0, 2, 1]].tolist(), [], m.t.tolist()); a = me.color_attributes.new('tone', 'BYTE_COLOR', 'POINT'); a.data.foreach_set('color_srgb', m.c.ravel()); me.materials.append(skin); o = bpy.data.objects.new(k, me); bpy.context.scene.collection.objects.link(o)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(path), compress=True)


main()
