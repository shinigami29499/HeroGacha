"""The quay of Vellamar (chapters 51, 52 and 54 to 60): a free port at sunset. Painted planks, a pier between moored boats, stalls with striped awnings, the green bottles that sell sleepless magic, houses on piles over a turquoise sea."""
import math
import numpy as np
from . import things as t

WOOD, PALE, DARK, STONE = '8a6347', 'b98f68', '5a3f33', 'b9a48e'
CORAL, CREAM, TEAL, SUN, ROPE = 'e2694f', 'fbeed6', '2f9c9b', 'f0b24e', 'd8bd8a'
GREEN, IRON = '46e07c', '4d5560'


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix; W = s.water
    s.height = lambda x, z: np.where(z > 4.55, -14., 0.)
    s.add('water', k.sheet(lambda u, v: ((u - .5) * 80, W + 0 * u, 4.5 + v * 46), 8, 8, (*k.hexa('22b3b4')[:3], .62), 'paint', wide=80, high=46, sway=0.))

    def wet(*x):
        s.wet(*x, split=0)

    def glow(x):
        x.c[:, 3] = 0; return x

    # ---------------------------------------------------------------- the edge of the quay: planks across, a painted beam, piles in the water
    for i in range(104):
        x = -15.4 + i * .30; s.add('court', k.box(.285, .09, 1.18, mix(WOOD, PALE, R(0, 1)), 'wood', .012, along=2, jitter=.004, rng=r).at(x, 0, 3.96 + R(-.02, .02)))
    for i in range(12):
        x = -14.2 + i * 2.58; s.add('court', k.box(2.56, .13, .17, (TEAL, CREAM, CORAL)[i % 3], 'wood', .025, 2, along=0).at(x, .06, 4.50)); (abs(x + 1.29 - .1) > 1.1) and wet(k.lathe([(.14, -1.2), (.14, .30), (.10, .34), (0, .35)], DARK, 10, 'wood').at(x + 1.29, -.02, 4.62))
    wet(k.box(31, .30, .1, DARK, 'wood', .01, along=0).at(0, -.26, 4.56))

    # ---------------------------------------------------------------- the pier in the middle, and two smaller ones
    def pier(x, z0, z1, w, lamps):
        n = round((z1 - z0) / .27)
        for i in range(n):
            wet(k.box(w + R(-.05, .05), .07, .25, mix(WOOD, PALE, R(.1, 1)), 'wood', .012 if z0 + i * .27 < 6.4 else 0, along=0).at(x, -.02, z0 + (i + .5) * .27, R(-.8, .8)))
        for g in (-1, 1):
            wet(k.box(.10, .12, z1 - z0, TEAL, 'wood', .02, along=2).at(x + g * w / 2, .02, (z0 + z1) / 2))
            for i, z in enumerate(np.arange(z0 + .5, z1, 1.25)):
                high = .55 if i % 2 else .34; wet(k.lathe([(.10, -1), (.10, high - .10), (.115, high - .09), (.115, high - .03), (.07, high), (0, high + .01)], mix(DARK, WOOD, .4), 8, 'wood').at(x + g * (w / 2 + .1), 0, z), k.lathe([(.108, high - .26), (.118, high - .22), (.108, high - .18)], CREAM, 8, 'paint').at(x + g * (w / 2 + .1), 0, z))
        for g, z in lamps:
            wet(t.lantern(k, IRON, 'ffd890', .95, .85).at(x + g * (w / 2 - .16), .05, z))
    pier(.1, 4.6, 9.4, 1.9, ((-1, 5.3), (1, 5.3), (-1, 7.6), (1, 7.6))); pier(-8.3, 4.6, 7.4, 1.2, ((1, 6.8),)); pier(8.6, 4.6, 7.8, 1.2, ((-1, 7.1),))
    s.lamp(-.7, .9, 5.2, .8); s.lamp(.9, .9, 5.2, .8)

    # ---------------------------------------------------------------- small goods
    def bottle(big=1., tone=GREEN):
        return k.join(glow(k.lathe([(0, 0), (.040, .004), (.048, .03), (.046, .10), (.020, .145), (.016, .185)], tone, 6, 'paint')), k.lathe([(.020, .18), (.022, .215), (0, .22)], PALE, 5, 'wood')).at(big=big)

    def crate(w, h, tone):
        P = [k.box(w * .94, h * .96, w * .94, k.mix(tone, '000000', .35), 'wood', 0)]
        for g in (-1, 1):
            for j in range(3):
                P += [k.box(w, h * .27, .03, k.mix(tone, PALE, R(0, .5)), 'wood', 0, along=0).at(0, h * (.03 + j * .325), g * w * .485), k.box(.03, h * .27, w, k.mix(tone, PALE, R(0, .5)), 'wood', 0, along=2).at(g * w * .485, h * (.03 + j * .325), 0)]
            P += [k.box(.06, h, .05, tone, 'wood', .008, along=1).at(g * w * .45, 0, -w * .5)]
        P += [k.box(w * .235, .03, w, k.mix(tone, PALE, R(.2, .8)), 'wood', .008, along=2).at((j - 1.5) * w * .25, h * .97, 0) for j in range(4)]
        return k.join(*P)

    def barrel(h, tone):
        q = h * .34; return k.join(k.lathe([(q * .8, 0), (q * .97, h * .25), (q, h * .5), (q * .97, h * .75), (q * .8, h), (q * .74, h), (q * .74, h - .03), (0, h - .03)], tone, 13, 'wood'), *(k.lathe([(q * a, h * y), (q * a + .012, h * y + .005), (q * a + .012, h * y + .045), (q * a, h * y + .05)], IRON, 13, 'metal') for y, a in ((.10, .88), (.32, .985), (.62, .985), (.84, .89))))

    def coil(q, n=4):
        a = np.linspace(0, n * math.tau, n * 11); return k.tube([(math.cos(b) * q * (1 - .06 * b / math.tau), .03 + .045 * b / math.tau, math.sin(b) * q * (1 - .06 * b / math.tau)) for b in a], .026, .026, ROPE, 4, 'straw', steps=1)

    def basket(q, what):
        P = [k.lathe([(q * .72, 0), (q, .20), (q * 1.05, .22), (q * .95, .22), (q * .9, .15), (0, .14)], ROPE, 14, 'straw')]
        for _ in range(16):
            a, b = R(0, 6.28), q * .8 * math.sqrt(r.random()); y = .17 + .09 * (1 - b / q)
            P.append(k.lathe([(0, -.045), (.040, -.02), (.045, .01), (.025, .04), (0, .045)], mix(SUN, CORAL, R(0, 1)), 6, 'leaf').at(math.cos(a) * b, y + .03, math.sin(a) * b) if what == 'fruit' else k.sheet(lambda u, v: ((u - .5) * .22, .03 * np.sin(v * math.pi) + 0 * u, (v - .5) * .075 * np.sin(np.clip(u * 1.15, 0, 1) * math.pi) ** .6 + (v - .5) * .05 * (u > .9)), 6, 3, mix('9fc3cc', 'e8eef0', R(0, 1)), 'metal').at(math.cos(a) * b, y + .02, math.sin(a) * b, R(0, 360)))
        return k.join(*P)

    # ---------------------------------------------------------------- market stalls with a striped awning
    def stall(a, b, goods):
        w = 2.1; n = 9; P = [k.lathe([(.045, 0), (.04, h)], WOOD, 8, 'wood').at(x, .08, z) for x in (-w / 2 + .08, w / 2 - .08) for z, h in ((-.38, 1.16), (.42, 1.62))]
        for i in range(n):          # the cloth sags between the poles; its edge hangs down in round tongues
            u0 = i / n; tone = (a, b)[i % 2]; f = lambda u, v, u0=u0: ((u0 + u / n - .5) * (w + .3), 1.22 + .50 * v - .07 * np.sin(v * math.pi) - .03 * np.sin((u0 + u / n) * math.pi * 2) ** 2, -.60 + 1.16 * v)
            P += [k.sheet(f, 3, 8, tone, 'cloth', sway=.05), k.sheet(lambda u, v, f=f: tuple(q - (.012 if j == 1 else 0) for j, q in enumerate(f(u, v))), 3, 8, k.mix(tone, '000000', .25), 'cloth', True, sway=.05)]
            c = (w + .3) / n; edge = t.plate(k, [(-c / 2, .0)] + [(-math.cos(q) * c / 2, -.09 - math.sin(q) * .08) for q in np.linspace(0, math.pi, 7)] + [(c / 2, .0)], tone, 'cloth').at((u0 + .5 / n - .5) * (w + .3), 1.225, -.605); edge.sway[:] = .25; P.append(edge)
        P += [k.box(w - .1, .62, .46, mix(WOOD, DARK, .3), 'wood', .02, along=0).at(0, .08, -.10), k.box(w, .05, .60, PALE, 'wood', .015, 2, along=0).at(0, .70, -.12)]
        P += [k.box(.19, .50, .02, (a, b)[i % 2], 'wood', .006, along=1).at((i - 4) * .21, .13, -.345) for i in range(9)]
        P += [k.box(w - .2, .03, .22, PALE, 'wood', .008, along=0).at(0, 1.0, .32)]
        if goods == 'bottles':
            P += [bottle(R(.85, 1.25)).at(x + R(-.02, .02), .75, z, 0, 0, 0) for z in (-.34, -.20, -.05) for x in np.linspace(-.88, .88, 11)] + [bottle(1.1).at(x, 1.03, .32) for x in np.linspace(-.8, .8, 9)]
        else:
            P += [basket(.23, goods if i % 2 else 'fruit').at((i - 1.5) * .50, .75, -.14) for i in range(4)] + [k.tube([(x, 1.0, .33), (x, .84, .32)], .035, .012, mix(CORAL, SUN, R(0, 1)), 6, 'leaf') for x in np.linspace(-.8, .8, 8)]
        return k.join(*P)
    for x, a, b, goods, yaw in ((-4.5, CORAL, CREAM, 'bottles', 4), (4.6, TEAL, CREAM, 'fish', -4), (-10.8, SUN, CREAM, 'fish', 6), (11.0, CORAL, CREAM, 'bottles', -6)):
        s.add('court', stall(a, b, goods).at(x, 0, 4.02, yaw))
    s.lamp(-4.5, 1.0, 3.5, .35); s.lamp(11, 1.0, 3.5, .35)

    # ---------------------------------------------------------------- what stands between them
    for x, z, w, h, tone, yaw in ((-2.75, 4.12, .46, .42, WOOD, 8), (-2.28, 4.2, .36, .32, TEAL, -12), (-2.72, 4.12, .34, .30, PALE, 24), (2.62, 4.16, .5, .44, WOOD, -7), (6.7, 4.15, .48, .44, CORAL, 10), (7.2, 4.1, .4, .36, WOOD, -16), (-6.6, 4.15, .5, .42, WOOD, 5), (-12.8, 4.1, .5, .44, TEAL, 9), (13.2, 4.1, .5, .44, WOOD, -9)):
        s.add('court', crate(w, h, tone).at(x, .09 + (.43 if (x, w) == (-2.72, .34) else 0), z, yaw))
    for i in range(7):
        s.add('court', bottle(1.15).at(-2.28 + (i % 4 - 1.5) * .085, .42, 4.12 + (i // 4) * .12))
    for x, z, h, tone in ((3.12, 4.2, .56, WOOD), (3.42, 3.9, .46, mix(WOOD, CORAL, .3)), (-6.05, 4.2, .56, mix(WOOD, TEAL, .3)), (-7.0, 3.95, .46, WOOD), (7.65, 4.2, .54, WOOD), (9.6, 4.15, .54, WOOD), (-9.3, 4.15, .52, WOOD)):
        s.add('court', barrel(h, tone).at(x, .09, z))
    for x, z, what in ((2.55, 3.66, 'fruit'), (6.35, 3.72, 'fish'), (-3.15, 3.68, 'fruit'), (-6.5, 3.7, 'fish'), (9.2, 3.75, 'fruit')):
        s.add('court', basket(.24, what).at(x, .09, z))
    for x, z in ((-1.35, 3.75), (3.55, 3.55), (-5.95, 3.6), (8.2, 3.7), (-8.4, 3.65)):
        s.add('court', coil(.21).at(x, .09, z))
    for x in (-1.45, 1.65, -7.4, 7.0 + 1.05, -13.6, 14.2):          # bollards with the ropes of the boats
        s.add('court', k.lathe([(.15, 0), (.13, .05), (.095, .09), (.095, .24), (.15, .28), (.155, .33), (.10, .37), (0, .38)], IRON, 14, 'metal').at(x, .10, 4.28), k.lathe([(.10, .13), (.125, .15), (.125, .20), (.10, .22)], ROPE, 12, 'straw').at(x, .10, 4.28))

    # ---------------------------------------------------------------- strings of paper lights and little flags from pole to pole
    poles = (-13.2, -8.95, -6.0 + .15, -2.0, 2.15, 6.25, 9.85, 13.6)
    for x in poles:
        s.add('court', k.lathe([(.06, 0), (.05, 1.95), (.075, 1.97), (.075, 2.03), (0, 2.08)], TEAL, 10, 'wood').at(x, .06, 4.42), k.lathe([(.064, .5), (.068, .52), (.066, .72), (.062, .74)], CREAM, 10, 'paint').at(x, .06, 4.42))
    for a, b in zip(poles, poles[1:]):
        f = lambda u: (a + (b - a) * u, 2.0 - 1.4 * u * (1 - u), 4.42); s.add('court', k.tube([f(u) for u in np.linspace(0, 1, 9)], .010, .010, DARK, 4, 'straw', steps=1)); n = round((b - a) / .36)
        for i in range(1, n):
            x, y, z = f(i / n)
            if i % 4 == 0:
                s.add('court', glow(k.lathe([(.03, -.20), (.075, -.15), (.085, -.10), (.075, -.05), (.03, 0)], ('ffd27a', 'ff9d70')[i % 8 == 0], 9, 'paint')).at(x, y, z))
            else:
                flag = t.plate(k, [(-.075, 0), (-.075, -.13), (0, -.20), (.075, -.13), (.075, 0)], (CORAL, CREAM, TEAL, SUN)[i % 4], 'cloth').at(x, y, z); flag.sway = np.clip(y - flag.p[:, 1], 0, 1) * 3; s.add('court', flag)

    # ---------------------------------------------------------------- boats: a painted hull, benches, a mast with its sail
    def boat(tone, line, sail=None, big=1.):
        def hull(u, v, d=0.):
            b = u * 2 - 1; c = v * 2 - 1; w = (.40 - d) * (1 - np.abs(b) ** 2.8); return b * (1.30 - d), .02 + d + .30 * np.sin(np.abs(c) * math.pi / 2) ** 1.4 + .30 * np.abs(b) ** 4, c * w
        P = [k.sheet(hull, 16, 8, tone, 'wood', True), k.sheet(lambda u, v: hull(u, v, .035), 14, 6, k.mix(PALE, WOOD, .4), 'wood')]
        for g in (0, 1):
            P += [k.tube([tuple(float(q) for q in hull(np.float64(u), np.float64(g))) for u in np.linspace(.01, .99, 13)], .030, .030, line, 5, 'wood', steps=1)]
            P += [k.tube([tuple(float(q) for q in hull(np.float64(u), np.float64(.10 if g == 0 else .90), -.012)) for u in np.linspace(.03, .97, 11)], .016, .016, CREAM, 4, 'paint', steps=1)]
        P += [k.box(.15, .035, .66, PALE, 'wood', .01, along=2).at(x, .20, 0) for x in (-.55, .62)] + [k.box(.05, .05, 1.5, PALE, 'wood', .015, along=2).at(.35, .33, .1, 12)]
        if sail:
            P += [k.lathe([(.035, 0), (.022, 1.95), (0, 1.97)], WOOD, 8, 'wood').at(-.1, .05, 0), k.tube([(-.08, .55, 0), (1.02, .62, -.16)], .018, .015, WOOD, 6, 'wood')]
            for j in range(5):          # a three-cornered sail in stripes, filled by the wind towards us
                f = lambda u, v, j=j: (-.07 + (1.06 * (1 - (j + v) / 5) + .015) * u, .60 + .06 * u + (j + v) / 5 * 1.28, -.02 - .15 * u - .16 * np.sin(np.clip(u, 0, 1) * math.pi) * (1 - (j + v) / 5)); c = (sail, CREAM)[j % 2]
                P += [k.sheet(f, 6, 2, c, 'cloth', sway=.04), k.sheet(lambda u, v, f=f: tuple(q + (.014 if m == 2 else 0) for m, q in enumerate(f(u, v))), 6, 2, k.mix(c, '000000', .12), 'cloth', True, sway=.04)]
        return k.join(*P).at(big=big)
    for x, z, yaw, tone, line, sail, big in ((-2.55, 5.75, 6, CORAL, CREAM, CORAL, 1.05), (2.85, 5.95, -9, TEAL, SUN, SUN, 1.1), (-5.9, 5.8, -5, CREAM, TEAL, None, 1.), (5.9, 5.6, 8, SUN, CORAL, None, 1.), (-10.6, 5.9, 4, TEAL, CORAL, CORAL, 1.1), (11.0, 6.0, -6, CORAL, SUN, TEAL, 1.1), (-3.1, 8.0, 14, TEAL, CREAM, SUN, 1.15), (3.4, 8.3, -12, CREAM, CORAL, CORAL, 1.15), (-6.6, 8.4, 0, SUN, TEAL, TEAL, 1.2), (6.3, 8.0, 5, CORAL, CREAM, CREAM, 1.1)):
        wet(boat(tone, line, sail, big).at(x, W - .07, z, yaw))
    for a, b in (((-1.45, .30, 4.28), (-1.55, .05, 5.6)), ((1.65, .30, 4.28), (1.62, .08, 5.72)), ((-7.4, .30, 4.28), (-7.1, .02, 5.7)), ((8.05, .30, 4.28), (7.15, .02, 5.8))):
        s.add('back', k.tube([a, tuple((p + q) / 2 - (.22 if i == 1 else 0) for i, (p, q) in enumerate(zip(a, b))), b], .016, .016, ROPE, 5, 'straw'))

    # ---------------------------------------------------------------- the town on piles over the water, its walls painted in every colour
    def house(w, h, d, wall, tile):
        P = [k.box(w, h, d, wall, 'clay', .03, 2).at(0, .45, 0), k.box(w + .5, .09, d + .9, PALE, 'wood', 0, along=0).at(0, .38, -.2), t.roof(k, w, d, .30 * d + .3, .2, tile, k.mix(tile, '000000', .25), .06).at(0, .45 + h, 0)]
        P += [k.lathe([(.08, -1.2), (.08, .4)], DARK, 8, 'wood').at(x, 0, z) for x in (-w / 2, 0, w / 2) for z in (-d / 2 - .5, d / 2)]
        for g in (-1, 1):
            P += [k.box(.09, h, .06, CREAM, 'wood', 0, along=1).at(g * (w / 2 - .04), .45, -d / 2 - .01)]
            for row in range(2 if h > 1.7 else 1):
                y = .45 + h * (.52 if row == 0 and h <= 1.7 else .24 + row * .42); P += [glow(k.box(.30, .40, .03, 'ffdf9a', 'paint', 0)).at(g * w * .25, y, -d / 2 - .02), k.box(.38, .05, .07, CREAM, 'wood', 0).at(g * w * .25, y - .05, -d / 2 - .03), k.box(.38, .05, .07, CREAM, 'wood', 0).at(g * w * .25, y + .40, -d / 2 - .03), *(k.box(.14, .42, .03, TEAL, 'wood', 0, along=1).at(g * w * .25 + q * .23, y - .01, -d / 2 - .035) for q in (-1, 1))]
        P += [k.box(.40, .74, .04, DARK, 'wood', 0, along=1).at(0, .46, -d / 2 - .02)]
        return k.join(*P)
    walls = ('f0b7a0', 'f6e2b8', '9fd0cb', 'f3c987', 'f7ead4', 'e79a86')
    for i, (x, z, w, h, yaw) in enumerate(((-4.9, 10.6, 2.1, 1.5, 4), (-2.4, 11.6, 1.9, 2.1, 0), (2.6, 11.4, 2.0, 2.0, 0), (5.1, 10.5, 2.1, 1.5, -5), (0.1, 12.6, 2.4, 2.4, 0), (-7.8, 10.2, 2.1, 1.9, 7), (8.1, 10.3, 2.1, 1.9, -7), (-11.0, 9.7, 2.2, 1.5, 10), (11.4, 9.8, 2.2, 1.6, -10), (-14.0, 9.4, 2.2, 2.0, 12), (14.4, 9.5, 2.2, 2.0, -12), (-6.2, 13.2, 2.4, 2.6, 0), (6.4, 13.3, 2.4, 2.6, 0))):
        wet(house(w, h, 1.5, walls[i % 6], ('b4513f', '3f7f86', 'c0673f')[i % 3]).at(x, W + .1, z, yaw))

    # ---------------------------------------------------------------- on the water and on our side
    for x, z in s.spread(16, (-10, 10), (4.9, 7.6), .7, lambda x, z: abs(x - .1) > 1.3):          # floats of the nets
        wet(k.lathe([(0, -.05), (.06, -.02), (.07, .03), (.04, .08), (0, .09)], r.choice((CORAL, CREAM, SUN)), 9, 'paint').at(x, W, z))
    for i in range(104):
        s.add('court', k.box(.285, .07, .42, mix(WOOD, PALE, R(0, 1)), 'wood', .012, along=2, jitter=.004, rng=r).at(-15.4 + i * .30, 0, -4.32 + R(-.02, .02)))
    s.add('court', k.box(31, .09, .10, TEAL, 'wood', .02, along=0).at(0, 0, -4.08))
    for x in (-8.6, -4.9, 4.4, 8.9):
        s.add('court', coil(.2).at(x, .07, -4.6), crate(.4, .3, WOOD).at(x + .6, .06, -4.75, R(-20, 20)))
