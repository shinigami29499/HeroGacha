"""The yard high in the mountains (chapters 2, 4 and 92 to 102): one small wooden house with a grey tiled roof, an old pine, a cooking pot by the door, washing on a line, a wooden fence at the edge; behind it the slope falls away to a sea of clouds with peaks in the first gold of the morning."""
import math
import numpy as np
from . import things as t

WOOD, PALEW, STONE = '80684f', 'a88f70', '949a92'
LEAF, FRESH, PINE = '6f8c52', 'c3d17e', ('3f6b50', '98ba76')


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix

    def height(x, z):          # the yard is a shelf: left of the middle it goes on behind the house, right of it the slope falls away
        edge = 5.35 + 3.2 / (1 + np.exp((x - .6) * 1.6)) + .22 * np.sin(x * 1.3); over = np.clip((z - edge) / 1.1, 0, 1); near = np.clip((np.abs(z - .5) - 3.8) / 1.2, 0, 1)
        return .05 * np.sin(x * 1.1) * np.sin(z * .9 + 1) * near - over * over * (3 - 2 * over) * 7.5 - np.clip(z - edge - 1.1, 0, 99) * .9
    s.height = height; H = lambda x, z: float(height(np.float64(x), np.float64(z)))

    # ---------------------------------------------------------------- the house, with what stands on its veranda
    s.add('back', t.hall(k, r, 5.2, 2.7, True, 2.0, WOOD, PALEW).at(-3.9, 0, 6.35, 5))
    def on(x, y, z):          # a place on the veranda
        q = np.array([x, y, z]) @ k.turn(5).T; return dict(x=-3.9 + q[0], y=q[1], z=6.35 + q[2], yaw=5)
    s.add('back', k.box(.62, .10, .46, 'b5524a', 'cloth', .04, 2).at(**on(-1.35, .42, -1.0)), k.box(.60, .06, .44, 'e8dcc4', 'cloth', .03, 2).at(**on(-.55, .42, -1.02)), k.lathe([(.055, 0), (.075, .05), (.07, .07), (.045, .02), (0, .02)], '6f8f8c', 10, 'paint').at(**on(-.98, .42, -1.12)), k.lathe([(.05, 0), (.105, .05), (.11, .11), (.07, .17), (.05, .18), (0, .19)], '4e5c5b', 12, 'metal').at(**on(-.95, .42, -.88)))
    for u, h in ((1.55, .30), (1.85, .22), (2.12, .34)):          # jars at the corner
        s.add('back', k.lathe([(.09, 0), (.15, h * .35), (.14, h * .75), (.08, h), (.10, h * 1.08), (0, h * 1.06)], mix('8a5b42', '5a4a44', R(0, 1)), 13, 'clay').at(**on(u, .42, -.95)))

    # ---------------------------------------------------------------- the pot by the door on its three stones, firewood, a small fire
    px, pz = -.35, 4.35
    s.add('court', k.lathe([(.05, .16), (.19, .20), (.25, .32), (.24, .44), (.20, .49), (.225, .52), (.19, .52), (.17, .47), (0, .45)], '3d4147', 18, 'metal').at(px, 0, pz), k.lathe([(.205, .52), (.15, .56), (.03, .58), (.035, .62), (0, .63)], '8a6a4a', 16, 'wood').at(px + .02, 0, pz, 0, 0, 4), *(k.rock(.11, '6f6d6e', r, .9, 7, 1).at(px + math.sin(a) * .20, .06, pz + math.cos(a) * .20, R(0, 360)) for a in (.4, 2.5, 4.6)))
    for i in range(5):
        a = i * 1.26; s.add('court', k.tube([(px + math.cos(a) * .33, .02, pz + math.sin(a) * .33), (px + math.cos(a) * .04, .09, pz + math.sin(a) * .04)], .026, .022, '4d3a33', 6, 'char'))
    s.add('fire', k.flame(px - .03, .03, pz - .15, .24, .26, .3), k.flame(px + .08, .03, pz - .12, .18, .22, .7)); s.lamp(px, .3, pz - .2, .55); s.lamp(-4.4, 1.2, 5.0, .45)
    for i in range(14):
        row = i // 5; s.add('court', k.lathe([(.055, -.21), (.055, .21), (0, .21)], mix('9b7a57', '5b4336', R(0, 1)), 7, 'wood').at(0, 0, 0, 0, 90).at(-1.45 + (i % 5) * .118 + row * .05, .055 + row * .10, 4.55, R(-4, 4)))

    # ---------------------------------------------------------------- the old pine over the edge, the fence, the washing
    t.pine(k, s, 3.15, H(3.15, 4.75), 4.75, 1, 1.75, PINE)
    for a, b, w in ((.55, .95, .42), (.95, 1.35, .48), (.2, 1.75, .5)):
        s.add('fine', k.leaves((3.15 + a, b, 4.65), w, 170, PINE, r, .065, .42, .06, long=2.6))
    s.add('court', k.tube([(3.35, .55, 4.75), (3.75, .8, 4.7), (4.15, 1.3, 4.65)], .08, .03, '66503f', 8, rough=.1, rng=r)); a_ = [(2.9, .30), (3.45, .24), (2.62, .20)]
    for x, g in a_:
        s.add('court', t.boulder(k, r, g, STONE).at(x, g * .15, 4.45 + R(-.1, .15), R(0, 360)))
    def fence(points, gone=()):
        for i, ((x, z), (x1, z1)) in enumerate(zip(points, points[1:])):
            s.add('court', k.box(.10, .82, .10, mix(WOOD, PALEW, R(0, .7)), 'wood', .015, jitter=.006, rng=r).at(x, H(x, z) - .12, z, R(-6, 6)))
            if i not in gone:
                for y in (.28, .56):
                    s.add('court', k.beam((x, H(x, z) + y + R(-.02, .02), z - .06), (x1, H(x1, z1) + y + R(-.02, .02), z1 - .06), .085, .035, mix(WOOD, PALEW, R(.1, .9)), rng=r))
    fence([(4.35 + i * 1.12, 5.02 + .10 * math.sin(i * 1.4)) for i in range(10)], (3,)); fence([(-13.5 + i * 1.12, 4.95) for i in range(6)])
    s.add('court', k.tube([(7.35, .1, 4.75), (8.4, .06, 4.6)], .04, .035, WOOD, 6))
    for x in (.75, 2.15):
        s.add('court', k.tube([(x, -.05, 5.05), (x + R(-.03, .03), 1.75, 5.05)], .035, .028, PALEW, 7))
    s.add('court', k.tube([(.75, 1.62, 5.05), (1.45, 1.50, 5.05), (2.15, 1.62, 5.05)], .010, .010, 'd9cdb0', 5, 'straw'))
    for x, w, h, tone in ((1.0, .34, .78, 'efe9dc'), (1.42, .30, .62, 'c9574c'), (1.83, .36, .84, '8fa7b3')):
        s.add('court', k.cloth(w, h, tone, r, .03, .7).at(x, 1.55, 5.03))

    # ---------------------------------------------------------------- a herb patch, a broom, a yoke with two pails, stepping stones to the door
    s.add('court', *(k.box(.9, .10, .07, WOOD, 'wood', .012, along=0).at(6.1, 0, z) for z in (3.95, 4.62)), *(k.box(.07, .10, .7, WOOD, 'wood', .012).at(x, 0, 4.28) for x in (5.66, 6.54)), k.box(.84, .07, .62, '5a4638', 'clay', .02).at(6.1, 0, 4.28))
    for x, z in s.spread(26, (5.76, 6.44), (4.04, 4.54), .09):
        s.add('fine', k.blades(6, .03, R(.10, .19), ('55793f', 'b9cc76'), r, .028, .8).at(x, .06, z))
    pail = k.join(k.lathe([(.11, 0), (.14, .24), (.125, .24), (.10, .03), (0, .03)], PALEW, 13, 'wood'), k.lathe([(.118, .06), (.128, .06), (.13, .085), (.12, .085)], '55565f', 13, 'metal'), k.lathe([(.122, .19), (0, .19)], '6fa0a4', 13, 'mirror'), k.tube([(-.13, .23, 0), (0, .42, 0), (.13, .23, 0)], .010, .010, '6b563f', 5))
    s.add('court', pail.at(5.0, 0, 4.0, 20), pail.at(4.62, 0, 4.25, 70), k.tube([(4.1, .03, 3.75), (4.8, .06, 3.72), (5.4, .03, 3.78)], .024, .024, PALEW, 7))
    s.add('court', k.tube([(-7.05, 0, 4.7), (-6.85, 1.2, 5.0)], .018, .016, PALEW, 6), k.lathe([(.13, 0), (.09, .20), (.03, .34), (0, .34)], 'b89b62', 9, 'straw').at(-7.06, -.02, 4.69, 0, 14, -9))
    for x, z, g in ((-3.7, 3.55, .30), (-3.55, 4.15, .26), (-3.65, 4.62, .28), (.6, 3.7, .2), (7.6, 3.9, .24)):
        s.add('court', k.lathe([(g, 0), (g * .97, .035), (g * .86, .05), (0, .055)], mix(STONE, 'c2c6ba', R(0, .6)), 9, 'paint', smooth=False).at(x, 0, z, R(0, 360)))

    # ---------------------------------------------------------------- below: a sea of clouds, peaks that stand out of it, pines on the slope
    puffs = np.array([(R(-34, 34), R(8, 44), R(1.6, 4.2)) for _ in range(330)])
    def cloud(u, v):
        x, z = (u - .5) * 76, 6.5 + v * 44; y = 0 * x
        for a, b, w in puffs:
            d = ((x - a) ** 2 + ((z - b) * 1.25) ** 2) / (w * w); y = np.maximum(y, w * .52 * np.sqrt(np.maximum(1 - d, 0)))
        return x, y - 8.9, z
    c = k.sheet(cloud, 130, 84, 'f4e6d6', 'paint'); c.c[:, :3] = (k.hexa('cfd3dc') * (1 - np.clip((c.p[:, 1:2] + 8.9) / 1.6, 0, 1)) + k.hexa('fff1dd') * np.clip((c.p[:, 1:2] + 8.9) / 1.6, 0, 1))[:, :3]; c.c[:, 3] = .72; s.add('back', c)
    for x, z, g, h in ((3.2, 13.5, 2.0, 5.2), (8.4, 11.6, 2.4, 5.6), (13.6, 14.5, 3.0, 6.6), (-1.2, 18, 3.2, 6.6), (6.0, 20, 3.8, 7.4), (-9.5, 14, 3.0, 6.0), (-15, 13, 3, 6.4), (16, 22, 5, 9), (-7, 24, 5, 8.6)):
        q = k.rock(1, mix('7f8f8c', '9a9184', R(0, .7)), r, 1.0, 16, 3); q.p[:, [0, 2]] *= (1.05 - .55 * np.clip(q.p[:, 1:2], 0, 1)); s.add('back', q.at(x, -9.2, z, R(0, 360), big=g, squash=h / g))
        for _ in range(9):
            a = R(0, 6.28); u = R(.25, .75); b = g * (1 - .62 * u) * .82; s.add('fine', k.lathe([(0, .55), (.17, .1), (.10, .12), (.20, -.15), (0, -.15)][::-1], mix(*PINE, R(0, .6)), 6, 'leaf').at(x + math.cos(a) * b, -9.2 + h * u, z + math.sin(a) * b, big=1.6))
    for x, z in s.spread(26, (.5, 13), (6.6, 9.5), .7):
        y = H(x, z); g = R(.8, 1.3); s.add('fine', *(k.lathe([(0, 0), (.42 * (1 - i * .27), 0), (0, .62)], mix(*PINE, .25 * i + R(0, .2)), 8, 'leaf').at(x, y + .2 + i * .36 * g, z, R(0, 360), big=g) for i in range(3)))
    for x, z, g in ((8.9, 4.75, .42), (-6.9, 5.4, .5), (-8.1, 4.7, .36), (10.6, 4.9, .5), (.15, 5.6, .30), (-10.4, 5.4, .55)):
        s.add('court', t.boulder(k, r, g, STONE).at(x, H(x, z) + g * .1, z, R(0, 360)))
    for x, z in s.spread(170, (-12, 12), (3.7, 5.6), .15, lambda x, z: not (-6.4 < x < -1.2 and z > 4.7) and not (5.5 < x < 6.7 and z < 4.8)):
        s.add('fine', k.blades(r.randint(5, 9), .09, R(.09, .22), (LEAF, FRESH), r, .02).at(x, H(x, z), z))
    for x, z in s.spread(80, (-10, 10), (-6, -3.25), .2):
        s.add('fine', k.blades(r.randint(4, 7), .08, R(.07, .14), (LEAF, FRESH), r, .02).at(x, H(x, z), z))
    for x, z in s.spread(26, (-9, 9), (3.8, 5.0), .4, lambda x, z: not (-6.4 < x < -1.2 and z > 4.7)):
        s.add('fine', k.lathe([(.006, 0), (.036, .02), (.040, .032), (.010, .028), (0, .038)], r.choice(('fff3c4', 'f7d56a', 'ffffff')), 6, 'leaf').at(x, H(x, z) + R(.08, .15), z, 0, R(-30, 0)))
