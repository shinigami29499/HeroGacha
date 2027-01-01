"""The avenue of lamps into Orisande, the holy city of gold (chapter 31): a broad terrace of ivory stone high above the city, a stair between two kneeling angels, bronze lamps, golden cloth, orange trees; behind the rail the domes of the city lie below us in the evening sun."""
import math
import numpy as np
from . import things as t

IVORY, PALE, GOLD, BRONZE = 'dfd0b2', 'efe4cc', 'd9a43e', '94672f'
LEAF, FRESH = '4d5c33', '8c9a4e'


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix
    s.height = lambda x, z: np.where(z > 4.9, -6.5, 0.) + np.where(z < -4.6, -.0, 0.)

    # ---------------------------------------------------------------- the edge of the avenue: a low step with a gold line, then the rail
    for x0, x1 in ((-15, -2.55), (2.55, 15)):
        n = int((x1 - x0) / 1.25); w = (x1 - x0) / n
        for i in range(n):
            s.add('court', k.box(w - .012, .13, 1.75, mix(IVORY, PALE, R(0, .8)), 'marble', .022, 2, along=0).at(x0 + (i + .5) * w, 0, 4.42))
        s.add('court', k.box(x1 - x0, .014, .06, GOLD, 'metal', 0, along=0).at((x0 + x1) / 2, .124, 3.72))
        s.add('back', k.box(x1 - x0, 7, .5, IVORY, 'marble', .02).at((x0 + x1) / 2, -7, 5.05))
    posts = [2.75, 5.35, 7.95, 10.55, 13.15]
    for g in (-1, 1):
        for i, x in enumerate(posts):
            s.add('court', t.pillar(k, IVORY, GOLD, .84, .34, ball=i > 0).at(g * x, .13, 5.02))
            if i:
                s.add('court', t.rail(k, 2.6 - .36, PALE, GOLD, .52, .27).at(g * (x - 1.3), .13, 5.02))
        for i in (0, 1, 2):          # golden cloth over the rail
            x = g * (posts[i] + 1.3); s.add('court', t.banner(k, r, .82, .74, 'e6b64c', 'f2e6c8', t.sun(k, 'fff3d2'), .35, GOLD).at(x, .80, 4.84))
        for x, z in ((3.45, 3.98), (6.65, 4.05), (9.9, 4.0)):
            s.add('court', t.lantern(k, BRONZE, 'ffd98a', .82, 1.12).at(g * x, .13, z))
        for x in (3.45, 6.65):
            s.lamp(g * x, 1.05, 4.0, .62)

        # orange trees in stone tubs
        for x, z in ((5.0, 4.35), (8.45, 4.4), (11.8, 4.4)):
            x *= g; s.add('court', k.lathe([(.20, 0), (.24, .04), (.20, .09), (.27, .32), (.31, .37), (.31, .43), (.26, .43), (.25, .38), (0, .38)], IVORY, 16, 'marble').at(x, .13, z), k.lathe([(.282, .30), (.292, .30), (.298, .335), (.288, .335)], GOLD, 16, 'metal').at(x, .13, z))
            s.add('court', k.tube([(x, .45, z), (x + .02, .75, z), (x - .01, .98, z)], .035, .025, '6b4d38', 7)); s.add('fine', k.leaves((x, 1.18, z), .36, 230, (LEAF, FRESH), r, .068, .92, .12))
            for _ in range(11):
                a, b = R(0, 6.28), R(-.5, .7); c = math.sqrt(1 - b * b) * .37; s.add('fine', k.lathe([(0, 0), (.036, .015), (.042, .045), (.03, .075), (0, .085)], 'f0952e', 7, 'paint').at(x + math.cos(a) * c, 1.13 + b * .33, z + math.sin(a) * c))
        # flower beds along the step
        for x0, x1 in ((3.95, 4.55), (5.5, 6.25), (7.1, 8.0), (8.95, 9.5)):
            for x, z in s.spread(int((x1 - x0) * 26), (x0, x1), (4.30, 4.72), .07):
                h = R(.14, .27); s.add('fine', k.blades(5, .05, h, (LEAF, FRESH), r, .02, .35).at(g * x, .13, z))
                if r.random() < .7:
                    tone = r.choice(('fff6e2', 'ffe9b0', 'f7c95a', 'fdf3ea')); s.add('fine', k.lathe([(.006, 0), (.045, .022), (.050, .034), (.012, .030), (0, .04)], tone, 6, 'leaf').at(g * x + R(-.02, .02), .13 + h * .95, z, 0, R(-30, 5)))

    # ---------------------------------------------------------------- the stair up to the gate, with the angels
    s.add('court', t.steps(k, 4.3, 6, .14, .36, PALE, GOLD).at(0, 0, 3.75)); s.add('back', k.box(9, .84, 9, PALE, 'marble', .03, 2).at(0, 0, 10.3))
    s.add('court', k.box(1.25, .012, 2.6, 'b1492f', 'cloth', 0).at(0, .845, 7.1), *(k.box(.06, .014, 2.6, GOLD, 'metal', 0).at(u * .55, .845, 7.1) for u in (-1, 1)))
    for i in range(6):          # the carpet lies on every step
        y = .14 * (i + 1); z = 3.75 + .36 * i; s.add('court', k.box(1.25, .012, .37, 'b1492f', 'cloth', 0).at(0, y, z + .18), k.box(1.25, .14, .012, '96391f', 'cloth', 0).at(0, y - .135, z - .006), *(k.box(.06, .014, .37, GOLD, 'metal', 0).at(u * .55, y, z + .18) for u in (-1, 1)))
    for g in (-1, 1):
        s.add('court', k.box(.78, .5, .82, IVORY, 'marble', .035, 2).at(g * 2.62, 0, 4.0), k.box(.80, .04, .84, GOLD, 'metal', .006).at(g * 2.62, .37, 4.0), k.box(.86, .08, .90, PALE, 'marble', .025, 2).at(g * 2.62, .5, 4.0), t.angel(k, r, 'eee6d6', GOLD, 1.12).at(g * 2.62, .58, 4.02, g * 16))
        s.add('court', k.box(.34, .55, 1.9, IVORY, 'marble', .03, 2).at(g * 2.36, .0, 5.35), k.box(.40, .07, 1.96, PALE, 'marble', .025, 2).at(g * 2.36, .55, 5.35))
        s.add('back', k.lathe([(.50, 0), (.50, .16), (.42, .2), (.40, .3), (.36, .34), (.33, 4.4)], IVORY, 20, 'marble').at(g * 2.7, .84, 7.4), k.lathe([(.43, .30), (.43, .335), (.40, .345)], GOLD, 20, 'metal').at(g * 2.7, .84, 7.4))

    # ---------------------------------------------------------------- the city below
    s.add('back', k.sheet(lambda u, v: ((u - .5) * 120, -6.62 + 0 * u, 5 + v * 70), 12, 10, 'a8925f', 'paint'))
    s.add('back', t.sun(k, GOLD, 16).at(0, .846, 9.6, 0, 90, 0, 2.6), t.sun(k, 'b1492f', 16).at(0, .852, 9.6, 0, 90, 0, 1.9), t.sun(k, 'f2e0b0', 12).at(0, .858, 9.6, 0, 90, 0, 1.1))
    for x, z, w, h in ((-5.6, 10.4, 2.0, 1.5), (5.4, 11.2, 2.4, 1.6), (-9.6, 11.6, 2.6, 1.4), (9.9, 10.6, 2.1, 1.7), (-13.2, 10.2, 2.0, 1.4), (13.6, 12.2, 2.6, 1.5), (-7.4, 15.0, 2.8, 2.0), (7.6, 15.6, 3.0, 2.0), (-12.6, 15.8, 2.6, 1.8), (12.2, 16.2, 2.4, 1.8)):
        s.add('back', t.dome(k, r, mix(IVORY, 'c9b48e', R(0, .7)), GOLD, w, h, r.choice(('cf9a45', 'd8a94f', 'b98a58'))).at(x, -6.5, z, R(-12, 12)))
    for x, z in s.spread(34, (-16, 16), (8.2, 17), 1.5, lambda x, z: abs(x) > 5):
        w, d, h = R(1.2, 2.0), R(1.0, 1.5), R(.8, 1.7); s.add('back', k.join(k.box(w, h, d, mix(IVORY, 'b99f78', R(0, .8)), 'clay', .03), t.roof(k, w, d, .5, .14, r.choice(('b5703f', 'c08048', 'a8653c')), '93552f', 0).at(0, h, 0)).at(x, -6.5, z, R(-25, 25)))
    for x, z in s.spread(46, (-16, 16), (6.4, 16), .9, lambda x, z: abs(x) > 4.8):
        g = R(.45, .8); s.add('fine', k.leaves((x, -6.5 + g * .8, z), g, 46, (LEAF, FRESH), r, .22))

    # ---------------------------------------------------------------- petals, and the kerb on our side
    for x, z in s.spread(150, (-10, 10), (-5.5, 4.0), .15, lambda x, z: z > 2.7 or z < -2.9):
        q = t.plate(k, [(-.5, 0), (0, .34), (.5, .1), (.15, -.3)], r.choice(('fff0d8', 'ffd9a0', 'f6b7a0')), 'leaf').at(0, 0, 0, 0, 90, 0, R(.045, .08)); s.add('fine', q.at(x, (.135 if z > 3.55 and abs(x) > 2.55 else .006), z, R(0, 360), R(-9, 9)))
    for i in range(20):
        s.add('court', k.box(1.48, .10, .34, mix(IVORY, PALE, R(0, .8)), 'marble', .022, 2, along=0).at(-14.25 + i * 1.5, 0, -4.15))
    s.add('court', k.box(30, .012, .05, GOLD, 'metal', 0, along=0).at(0, .095, -4.08))
