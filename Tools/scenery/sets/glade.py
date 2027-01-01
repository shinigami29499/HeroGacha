"""The far glade of Thornwild (chapters 74 to 80): one long mound and four small ones under blue flowers with a yellow eye, planted in crooked rows; the gardener's can, spade and basket; the roots of the Heart Oak with the first share of bread and honey on a flat stone; a narrow swept path. To the right the ground falls away to the crowns of the wood, with the hanging villages between them; early light through leaves.
No stones mark the graves: Lielle needs a moment to see what lies under the flowers."""
import math
import numpy as np
from . import things as t

BARK, PALEW, STONE, EARTH = '6f5b4a', 'a88f70', '8f9a8e', '8a7154'
LEAF, FRESH, DEEP = '55824f', 'b4d083', '2f5a48'
BLUES, EYE = ('4c74d6', 'a4c4ff'), 'ffdc5a'


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix; OX, OZ = -3.5, 6.35

    def height(x, z):          # a shelf: with the oak and the path it goes on behind, right of them it falls away to the wood below
        edge = 5.45 + 4.2 / (1 + np.exp((x - 1.5) * 1.7)) + .20 * np.sin(x * 1.2 + 1); over = np.clip((z - edge) / 1.3, 0, 1); near = np.clip((np.abs(z - .5) - 3.8) / 1.2, 0, 1)
        return .07 * np.sin(x * 1.1) * np.sin(z * .9 + 1) * near - over * over * (3 - 2 * over) * 6.5 - np.clip(z - edge - 1.3, 0, 99) * .5
    s.height = height; H = lambda x, z: float(height(np.float64(x), np.float64(z)))

    # ---------------------------------------------------------------- flowers: five petals around a yellow eye, turned a little to us
    def flowers(places, size=.042, part='fine', stems=True):
        P, T, C, N, S = [], [], [], [], []
        for x, y, z in places:
            g = size * R(.8, 1.25); tone = mix(*BLUES, R(0, 1)); up = k.unit([R(-.35, .35), 1, R(-.75, -.05)]); a = k.unit(np.cross(up, [.1, .2, 1])); b = np.cross(a, up); o = np.array([x, y, z]); w = R(0, 6.28)
            for i in range(5):
                q = w + i * math.tau / 5; d, e = a * math.cos(q) + b * math.sin(q), b * math.cos(q) - a * math.sin(q); n = len(P)
                P += [o, o + d * g * .68 + e * g * .46, o + d * g * 1.05, o + d * g * .68 - e * g * .46]; C += [np.clip(tone * [.8, .8, .9, 1], 0, 1), tone, np.clip(tone * [1.12, 1.1, 1.05, 1], 0, 1), tone]; T += [(n, n + 1, n + 2), (n, n + 2, n + 3)]; N += [up] * 4; S += [.18] * 4
            n = len(P); P += [o + up * g * .12 + v * g * .30 for v in (a, b, -a, -b)]; C += [k.hexa(EYE)] * 4; T += [(n, n + 1, n + 2), (n, n + 2, n + 3)]; N += [up] * 4; S += [.18] * 4
        s.add(part, k.Shape(P, T, N, None, np.array(C), None, 'leaf', np.array(S)))
        if stems:
            for x, y, z in places[::2]:
                s.add('fine', k.blades(4, .05, .085, (LEAF, FRESH), r, .020, .7, .5).at(x, y - .075, z))

    # ---------------------------------------------------------------- the graves: one long, four small, the flowers in crooked rows
    def grave(x, z, long, wide, high, yaw):
        m = k.lathe([(1, -.12), (.97, .12), (.86, .42), (.64, .74), (.34, .94), (0, 1)], mix(EARTH, LEAF, .35), 22, 'clay'); d = np.array([long / 2, high, wide / 2]); m.p *= d; m.n = k.unit(m.n / d); m.o = k.unit(m.o / d); m = m.at(x, 0, z, yaw); s.add('court', m)
        rows = max(4, round(wide / .105)); at = []
        for j in range(rows):
            v = (j + .5) / rows * 2 - 1; n = int(long * math.sqrt(1 - v * v * .8) / .082); ph = R(0, 6)
            for i in range(n):
                u = ((i + .5) / n * 2 - 1) * math.sqrt(1 - v * v * .8) * .97; w = v * 1.02 + .08 * math.sin(u * 5 + ph) + R(-.03, .03); q = 1 - min(1, u * u + w * w); p = np.array([u * long / 2, high * q ** .62 + .055, w * wide / 2]) @ k.turn(yaw).T
                at.append((x + p[0], p[1], z + p[2]))
        flowers(at[::3], .047, 'court', False); flowers([p for i, p in enumerate(at) if i % 3], .047)          # a third of them stays on the lightest level
        for _ in range(int(long * 26)):
            a = R(0, 6.283); p = np.array([math.cos(a) * long * R(.44, .54), .0, math.sin(a) * wide * R(.44, .56)]) @ k.turn(yaw).T; s.add('fine', k.blades(5, .05, R(.07, .13), (LEAF, FRESH), r, .022).at(x + p[0], 0, z + p[2]))
    grave(2.35, 4.12, 2.25, .86, .34, -3)
    for x, z, l, w, h, y in ((4.25, 4.05, 1.18, .60, .25, 5), (5.62, 4.20, 1.02, .55, .23, -6), (6.82, 4.05, .90, .50, .21, 7), (7.92, 4.22, .76, .46, .19, -4)):
        grave(x, z, l, w, h, y)

    # ---------------------------------------------------------------- what the gardener left by the last of them
    can = k.join(k.lathe([(.125, 0), (.135, .02), (.125, .24), (.105, .27), (.095, .27), (.09, .05), (0, .05)], 'a9714c', 16, 'metal'), k.lathe([(.128, .10), (.136, .11), (.136, .125), (.126, .135)], 'c98d5e', 16, 'metal'), k.lathe([(.095, .22), (0, .222)], '7fb0b8', 12, 'mirror'), k.tube([(.11, .07, 0), (.24, .16, 0), (.36, .30, 0)], .030, .020, 'a9714c', 8, 'metal'), k.lathe([(.020, 0), (.055, .05), (.05, .06), (0, .065)], 'c98d5e', 11, 'metal').at(.355, .295, 0, 0, 0, -48), k.tube([(-.12, .07, 0), (-.25, .20, 0), (-.15, .36, 0), (.05, .35, 0), (.08, .26, 0)], .014, .014, 'a9714c', 6, 'metal'))
    s.add('court', can.at(1.02, 0, 3.58, 205, big=1.12))
    spade = k.join(k.tube([(0, .30, 0), (.01, .70, 0), (0, 1.08, 0)], .020, .018, PALEW, 8), k.tube([(-.09, 1.09, 0), (.09, 1.09, 0)], .020, .020, PALEW, 8), k.box(.19, .30, .022, '6d747c', 'metal', .008).at(0, .04, 0), k.box(.05, .14, .045, '5b5f67', 'metal', .01).at(0, .28, 0))
    s.add('court', spade.at(.92, -.10, 4.55, 14, 7, -7)); s.add('court', k.rock(.20, EARTH, r, .5, 5, 2).at(.95, .0, 4.45)); s.add('court', k.rock(.13, EARTH, r, .5, 5, 2).at(1.12, .0, 4.34))
    weave = k.lathe([(.15, 0), (.20, .07), (.215, .15), (.225, .165), (.20, .165), (.18, .05), (0, .04)], 'b99460', 18, 'straw'); s.add('court', k.join(weave, k.lathe([(.19, .12), (0, .15)], '5a4636', 12, 'clay'), k.tube([(-.21, .15, 0), (-.13, .37, 0), (.13, .37, 0), (.21, .15, 0)], .013, .013, 'a07c4c', 6, 'straw')).at(.28, 0, 3.72, 25)); flowers([(.28 + R(-.13, .13), .23 + R(0, .05), 3.72 + R(-.12, .12)) for _ in range(15)], .045, 'court')

    # ---------------------------------------------------------------- the Heart Oak: one broad foot with ridges, roots that reach out to us
    def trunk(u, v):
        a = u * math.tau; y = v * 3.6; g = (1 - np.clip(v * 2.1, 0, 1)) ** 2.4; rad = 1.02 + .95 * g * (.62 + .38 * np.cos(a * 6 + .7 * np.sin(a * 2))) + .055 * np.sin(a * 19 + 2.5 * np.sin(y * 1.3)) + .05 * np.sin(a * 11 + y * 1.7); return np.sin(a) * rad * 1.1, y - .15, -np.cos(a) * rad * .92
    tr = k.sheet(trunk, 96, 22, BARK, 'wood', False, 7.2, 3.6).at(OX, 0, OZ); out = (tr.n * (tr.p - [OX, 0, OZ]) * [1, 0, 1]).sum(1).mean()
    if out < 0:
        tr.n *= -1; tr.o *= -1
    s.add('back', tr.shaded((.72, .80, .66), (1.08, 1.05, 1), 0, 1.4))
    roots = (((-2.9, 5.35), (-2.35, 4.75), (-1.45, 4.35), (-.85, 4.25), .30), ((-3.5, 5.3), (-3.65, 4.6), (-3.2, 4.0), (-3.35, 3.65), .30), ((-4.3, 5.4), (-5.05, 4.75), (-5.9, 4.5), (-6.7, 4.55), .32), ((-2.5, 6.0), (-1.5, 5.75), (-.6, 5.9), (-.1, 5.8), .24), ((-4.7, 6.2), (-5.9, 5.8), (-7.0, 5.9), (-7.9, 5.6), .26), ((-3.0, 5.2), (-2.55, 4.3), (-2.05, 3.85), (-1.9, 3.6), .18), ((-4.0, 5.2), (-4.55, 4.3), (-4.75, 3.85), (-5.15, 3.6), .20))
    for *q, g in roots:
        ys = (g * 1.5, g * .55, g * .25, -.10); p = [(OX + (q[0][0] - OX) * .55, g * 2.6, OZ + (q[0][1] - OZ) * .55)] + [(x, H(x, z) + y, z) for (x, z), y in zip(q, ys)]; m = k.tube(p, g * 1.35, g * .22, BARK, 11, 'wood', .13, r, 6); up = np.clip(m.n[:, 1:2] - .35, 0, 1) * np.array([[1.]]); m.c[:, :3] = m.c[:, :3] * (1 - up * .75) + k.hexa('6d8a46')[:3] * up * .75; s.add('court', m)
    for x, y, z, g in ((-2.62, .55, 5.05, .13), (-2.45, .42, 4.98, .09), (-2.78, .70, 5.1, .10), (-4.72, .42, 5.02, .12), (-4.9, .30, 4.95, .08), (-1.75, .18, 4.28, .07), (-1.62, .15, 4.20, .05), (-5.6, .2, 4.40, .07)):          # mushrooms on the wood
        s.add('court', k.lathe([(g * .22, -.06), (g * .20, .05), (g * .95, .055), (g, .075), (g * .8, .12), (g * .4, .155), (0, .165)], mix('c98a5c', 'ead9b8', R(0, .6)), 12, 'paint').at(x, y, z, R(0, 360), R(-12, 4)))

    # ---------------------------------------------------------------- the first share: bread, honey and a cup on a flat stone between the roots
    sx, sz = -2.72, 3.86
    s.add('court', k.lathe([(.46, -.02), (.45, .13), (.39, .18), (0, .185)], STONE, 11, 'moss', smooth=False).at(sx, 0, sz, 20), k.lathe([(0, 0), (.13, .01), (.15, .05), (.12, .10), (.05, .125), (0, .127)], 'c68a4e', 15, 'clay').at(sx - .14, .18, sz + .02), *(k.box(.012, .012, .15, 'ecd3a0', 'paint', 0).at(sx - .14 + d, .292, sz + .02, 32) for d in (-.045, 0, .045)),
          k.lathe([(.05, 0), (.085, .04), (.085, .10), (.06, .13), (.068, .145), (.05, .145), (.045, .11), (0, .11)], '9a6544', 14, 'clay').at(sx + .15, .18, sz + .07), k.lathe([(.05, .125), (0, .13)], 'f0a93a', 11, 'mirror').at(sx + .15, .18, sz + .07), k.tube([(sx + .15, .29, sz + .07), (sx + .23, .43, sz + .10)], .008, .008, PALEW, 5), k.box(.34, .008, .26, 'e9e2d0', 'cloth', .003).at(sx - .12, .176, sz, 12))
    s.add('court', k.tube([(-1.75, .02, 5.0), (-1.98, .62, 5.28), (-2.2, 1.25, 5.58)], .019, .017, PALEW, 7), k.lathe([(.15, -.02), (.11, .20), (.03, .36), (0, .36)], 'b89b62', 11, 'straw').at(-1.74, 0, 4.98, -40, 22, 12))          # the broom that keeps the path

    # ---------------------------------------------------------------- the path: narrow, swept, away between oak and edge
    way = np.array([(-.15, 3.25), (-.1, 4.0), (.15, 4.8), (.1, 5.6), (-.35, 6.5), (-.5, 7.5), (.0, 8.6), (.6, 9.6)])
    def path(u, v):
        i = v * (len(way) - 1); x, z = (np.interp(i, np.arange(len(way)), way[:, j]) for j in (0, 1)); w = (.36 + .05 * np.sin(v * 17)) * np.sqrt(np.clip(v / .09, .02, 1)); return x + (u - .5) * 2 * w, height(x + (u - .5) * 2 * w, z) + .018 * np.sin(np.clip(u, 0, 1) * math.pi) + .002, z + .0 * u
    p = k.sheet(path, 8, 40, 'a98e69', 'clay', False, .8, 7); p.n[:] = p.o[:] = (0, 1, 0); s.add('back', p)
    for i in range(44):
        v = R(.06, 1); g = R(-1, 1); g = 1 if g > 0 else -1; j = v * (len(way) - 1); x, z = (float(np.interp(j, np.arange(len(way)), way[:, q])) for q in (0, 1)); x += g * R(.38, .50); s.add('court', k.rock(R(.04, .09), mix(STONE, 'c2c6ba', R(0, .6)), r, .7, 6, 1).at(x, H(x, z), z, R(0, 360)))

    # ---------------------------------------------------------------- below: the crowns of the wood in the mist, the hanging villages between them
    def crown(x, y, z, g, n=420, far=0.):          # lumpy soft heaps, the leaves only a little lighter than the heap under them
        tone = (mix(mix(DEEP, '44743f', R(0, 1)), '86b5a8', far), mix(mix('7fa85a', 'a9c673', R(0, 1)), 'a5cdbd', far))
        def heap(x, y, z, g, n):
            ball = k.lathe([(0, -.62), (.5, -.5), (.80, -.1), (.84, .12), (.72, .38), (.42, .62), (0, .72)], mix(*tone, .30), 13, 'leaf'); w = ball.p; ball.p = w * (1 + .10 * np.sin(w[:, :1] * 9 + x * 3) * np.sin(w[:, 2:] * 8 + z) + .05 * np.sin(w[:, 1:2] * 13)); ball = ball.at(x, y, z, R(0, 360), big=g).shaded((.66, .74, .80), (1.16, 1.16, 1.06), y - g * .3, y + g * .7); ball.sway[:] = .1
            s.add('back', ball, k.leaves((x, y, z), g * .93, n, (mix(*tone, .2), mix(*tone, .95)), r, .115 * g ** .6, .78, .10, .12, long=1.5, core=False))
        heap(x, y, z, g, n)
        for _ in range(4):
            a = R(0, 6.28); heap(x + math.cos(a) * g * .75, y + R(-.45, .1) * g, z + math.sin(a) * g * .75, g * R(.45, .62), n // 3)
    for x, y, z, g in ((3.4, -3.3, 8.6, 1.15), (5.5, -3.0, 8.4, 1.15), (8.3, -2.9, 8.5, 1.3), (11.2, -2.8, 8.6, 1.4), (14.2, -2.9, 8.8, 1.5), (4.0, -5.2, 11.2, 1.5), (9.2, -5.0, 11.0, 1.4), (13.4, -4.6, 11.4, 1.7)):
        crown(x, y, z, g)
    for x, y, z, g in ((1.6, -4.3, 13.6, 1.8), (5.6, -5.6, 15.4, 2.0), (9.6, -5.0, 15.2, 1.9), (13.6, -4.4, 14.6, 2.2), (-2.4, -3.4, 13.6, 2.0), (-6.4, -3.1, 13.4, 2.1), (-10.6, -3.0, 13.2, 2.2), (-14.5, -3, 13, 2.2)):
        crown(x, y, z, g, 300, .36)
    for i in range(15):
        crown(-19 + i * 2.7 + R(-.4, .4), -5.3 + R(-.5, .5), 19 + R(-1, 1), R(2.2, 2.9), 170, .66)
    def house(x, y, z, g, yaw=0):          # a round house of wattle under a straw hat, on ropes
        ring = lambda q, h: [(math.cos(a) * q, h, math.sin(a) * q) for a in np.linspace(0, math.tau, 13)]
        door = k.box(.22, .34, .03, 'ffdf9a', 'window', 0).at(0, .30, -.535); eye = k.box(.16, .16, .03, 'ffdf9a', 'window', 0)
        s.add('back', k.join(k.lathe([(.10, -.12), (.36, 0), (.52, .25), (.55, .52), (.46, .74)], 'b08f62', 16, 'straw'), *(k.tube(ring(q, h), .022, .022, '7d6344', 5, 'wood', steps=1) for q, h in ((.37, .0), (.535, .25), (.555, .52))), k.lathe([(.80, .60), (.74, .68), (.42, 1.02), (.12, 1.36), (.05, 1.50), (0, 1.52)], '6f7f4c', 18, 'tile'), k.lathe([(.46, .70), (.80, .60)], '6d563a', 18, 'straw'), door, eye.at(-.38, .42, -.40, 42), eye.at(.38, .42, -.40, -42), k.lathe([(.66, -.02), (.66, .03), (0, .035)], '8f7350', 14, 'wood').at(0, -.03, -.12)).at(x, y, z, yaw, big=g))
    homes = ((4.9, -4.0, 12.6, .95, 12), (7.3, -3.9, 12.2, 1.05, -4), (10.2, -3.8, 12.5, 1.0, 6), (12.9, -3.9, 12.8, 1.05, -12), (7.6, -6.2, 16.0, 1.1, 4), (3.2, -5.6, 15.6, 1.05, 10), (11.6, -5.9, 16.4, 1.1, -6))
    for h in homes:
        house(*h)
    for (a, b) in ((0, 1), (1, 2), (2, 3), (5, 4), (4, 6)):          # bridges of rope and boards from door to door
        p, q = np.array(homes[a][:3]), np.array(homes[b][:3]); p = p + [.62, .0, -.25]; q = q + [-.62, .0, -.25]; f = lambda u: p + (q - p) * u - np.array([0, .30 * math.sin(u * math.pi), 0]); n = int(np.linalg.norm(q - p) / .13)
        s.add('back', *(k.box(.10, .025, .34, mix(PALEW, '7d6344', R(0, 1)), 'wood', 0, along=2).at(*f((i + .5) / n)) for i in range(n)), *(k.tube([f(u) + [0, .26, d] for u in (0, .25, .5, .75, 1)], .012, .012, 'c2aa7c', 4, 'straw', steps=2) for d in (-.17, .17)))
    s.lamp(4.9, -3.6, 11.8, .6); s.lamp(7.3, -3.5, 11.4, .6); s.lamp(10.2, -3.4, 11.7, .6)
    fog = k.sheet(lambda u, v: ((u - .5) * 76, -9.2 + .5 * np.sin(u * 31) * np.sin(v * 17) + 0 * u, 7 + v * 44), 40, 24, 'a9c8c4', 'paint'); fog.c[:, 3] = .75; s.add('back', fog)

    # ---------------------------------------------------------------- ferns, grass, flowers, leaves of the oak, mossy boulders
    def fern(x, z, g, n=7, low=False):
        P, T, C, N, S = [], [], [], [], []; tone0 = mix(LEAF, DEEP, R(0, .6)); a0 = R(0, 6)
        for i in range(n):
            a = a0 + i * math.tau / n + R(-.25, .25); d = np.array([math.cos(a), 0, math.sin(a)]); e = np.array([-d[2], 0, d[0]]); l = g * R(.8, 1.15); rise = .40 if low else 1.0; rib = lambda u: d * l * u + np.array([0, l * rise * (u * 1.5 - 1.25 * u * u), 0])
            for j in range(9):
                u = (j + .6) / 9.5; w = l * .19 * math.sin(min(1, u * 1.15 + .18) * math.pi) ** .8 * (1.15 - u); q, q1 = rib(u), rib(u + .085); c = mix(tone0, FRESH, .15 + u * .8)
                for v in (-1, 1):
                    m = len(P); P += [q, q1, rib(u + .07) + e * v * w - [0, w * .18, 0]]; C += [c * [.8, .8, .8, 1], c, np.clip(c * [1.1, 1.1, 1.1, 1], 0, 1)]; T.append((m, m + 1, m + 2)); N += [k.unit([d[0] * .25, 1, d[2] * .25 - .25])] * 3; S += [.10 * u, .12 * u, .22 * u]
        s.add('fine', k.Shape(P, T, N, None, np.array(C), None, 'leaf', np.array(S)).at(x, H(x, z), z))
    for x, z, g in ((-1.1, 5.25, .5), (-.75, 5.05, .36), (-6.1, 5.2, .55), (-6.5, 4.15, .46), (-7.4, 4.75, .55), (-5.35, 5.35, .5), (1.05, 5.35, .5), (1.6, 5.15, .44), (3.45, 4.95, .46), (4.95, 5.0, .42), (6.3, 5.05, .46), (8.75, 4.75, .55), (9.5, 4.35, .46), (10.4, 4.9, .6), (11.6, 4.4, .55), (-8.6, 4.3, .6), (-9.6, 5.0, .6), (-11, 4.4, .6), (-.95, 6.6, .55), (.75, 6.4, .5), (.5, 7.5, .6), (-1.2, 7.7, .6), (13, 4.8, .6), (-12.6, 5, .6)):
        fern(x, z, g)
    for x, z in s.spread(16, (-10, 10), (-5.6, -3.7), 1.0):
        fern(x, z, R(.34, .5), 7, True)
    graves = ((2.35, 4.12, 1.3, .6), (4.25, 4.05, .75, .45), (5.62, 4.2, .65, .42), (6.82, 4.05, .6, .4), (7.92, 4.22, .52, .38), (sx, sz, .55, .45)); on = lambda x, z: any(((x - a) / b) ** 2 + ((z - c) / d) ** 2 < 1 for a, c, b, d in graves)
    off = lambda x, z: abs(x - float(np.interp(z, way[:, 1], way[:, 0]))) > .5 if 3.2 < z < 9.5 else True; oak = lambda x, z: (x - OX) ** 2 + (z - OZ) ** 2 > 2.4
    free = lambda x, z: not on(x, z) and off(x, z) and oak(x, z) and H(x, z) > -.7
    for x, z in s.spread(360, (-13, 13), (3.45, 6.6), .11, free):
        s.add('fine', k.blades(r.randint(5, 9), .09, R(.10, .22), (LEAF, FRESH), r, .022).at(x, H(x, z), z))
    for x, z in s.spread(110, (-10, 10), (-6, -3.3), .2):
        s.add('fine', k.blades(r.randint(4, 7), .08, R(.07, .14), (LEAF, FRESH), r, .02).at(x, H(x, z), z))
    drift = lambda x, z: free(x, z) and math.sin(x * 1.7 + 1) + math.sin(z * 2.9 + x * .8) + .55 * (z - 3.6) > R(-.3, 1.5)          # they stand in drifts, thicker away from the fight
    flowers([(x, H(x, z) + R(.07, .15), z) for x, z in s.spread(820, (-13, 13), (3.5, 6.9), .075, drift)], .044)
    flowers([(x, H(x, z) + R(.05, .10), z) for x, z in s.spread(150, (-10, 10), (-6, -3.35), .11, lambda x, z: math.sin(x * 1.3) + math.sin(z * 2.3 + x) > R(-.6, 1))], .042)
    flowers([(x, R(.03, .05), z) for x, z in s.spread(26, (-9, 9), (3.05, 3.5), .35, off)], .038)
    for x, z, g in ((-7.05, 5.35, .5), (-8.1, 5.0, .36), (8.9, 5.1, .42), (3.35, 5.25, .28), (10.9, 5.2, .5), (-10.4, 5.5, .55), (12.2, 5.0, .5)):
        s.add('court', t.boulder(k, r, g, STONE).at(x, H(x, z) + g * .1, z, R(0, 360)))
    for x, z in s.spread(130, (-9, 9), (-5.5, 5.0), .14, lambda x, z: (z > 3.0 or z < -2.9) and (x < 1.5 or r.random() < .25)):          # fallen oak leaves
        s.add('fine', t.plate(k, [(-.5, 0), (-.28, .13), (-.1, .10), (.08, .2), (.25, .12), (.5, 0), (.25, -.12), (.08, -.2), (-.1, -.10), (-.28, -.13)], r.choice(('b98f4e', '9fae5c', 'cfa75c')), 'leaf').at(0, 0, 0, 0, 90, 0, R(.11, .17)).at(x, H(x, z) + .010, z, R(0, 360), R(-5, 5)))
