"""The Silver City on its lake (chapter 14): a clean quay of pale stone in the moonlight, mirrors in silver frames, lamps of white glass, lilies and small lights on the water; the towers are seen upside down in the still lake."""
import math
import numpy as np
from . import things as t

STONE, PALE, SILVER, DEEP, NIGHT = 'a9aec4', 'cfd3e4', 'c3cbe0', '3f4a86', '2b3363'
LEAF, FRESH = '55708a', 'a9c4cf'


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix; W = s.water
    s.height = lambda x, z: np.where((z > 4.3) | (z > 3.55) & (np.abs(x) < 1.95), -14., 0.)
    s.add('water', k.sheet(lambda u, v: ((u - .5) * 80, W + 0 * u, 4.35 + v * 46), 8, 8, (*k.hexa('323f7a')[:3], .30), 'paint', wide=80, high=46, sway=0.))

    # ---------------------------------------------------------------- the quay: slabs, a silver line, a landing stair in the middle
    for x0, x1 in ((-15.5, -1.9), (1.9, 15.5)):
        n = round((x1 - x0) / 1.36); w = (x1 - x0) / n
        for i in range(n):
            s.add('court', k.box(w - .014, .10, .92, mix(STONE, PALE, R(.2, 1)), 'marble', .02, 2, along=0).at(x0 + (i + .5) * w, 0, 4.02))
        s.add('court', k.box(x1 - x0, .012, .045, SILVER, 'metal', 0, along=0).at((x0 + x1) / 2, .094, 3.68), k.box(x1 - x0, .012, .03, DEEP, 'metal', 0, along=0).at((x0 + x1) / 2, .094, 3.76))
        s.wet(k.box(x1 - x0, 1.6, .3, STONE, 'marble', .02).at((x0 + x1) / 2, -1.55, 4.34))
    for i in range(4):
        y = -.115 * (i + 1); s.add('court', k.box(3.8, 1.2, .34, mix(PALE, STONE, .2 * i), 'marble', .022, 2, along=0).at(0, y - 1.2, 3.68 + i * .33), k.box(3.7, .008, .03, SILVER, 'metal', 0, along=0).at(0, y - .001, 3.56 + i * .33))
    for g in (-1, 1):
        s.add('court', k.box(.34, .7, 1.5, PALE, 'marble', .03, 2).at(g * 1.9, -.42, 4.25), k.box(.40, .05, 1.56, SILVER, 'metal', .015, 2).at(g * 1.9, .28, 4.25))
        ball = k.lathe([(0, 0), (.09, .02), (.135, .09), (.14, .15), (.11, .23), (.05, .28), (0, .29)], 'eaf2ff', 16, 'paint'); ball.c[:, 3] = 0
        s.add('court', k.lathe([(.12, 0), (.10, .05), (.05, .08), (.07, .12), (.10, .14)], SILVER, 14, 'metal').at(g * 1.9, .33, 3.72), ball.at(g * 1.9, .46, 3.72))

    # ---------------------------------------------------------------- mirrors in silver frames with a moon above, posts with chains between them
    def mirror(w, h):
        n = 18; arch = [(-w / 2, 0)] + [(-math.cos(a) * w / 2, h - w / 2 + math.sin(a) * w / 2) for a in np.linspace(0, math.pi, n)] + [(w / 2, 0)]
        glass = t.plate(k, [(x, y - h / 2) for x, y in arch], 'aebfe8', 'mirror').at(0, h / 2 + .2, 0); glass.uv[:, 1] /= h
        P = [glass, t.plate(k, [(x * 1.02, y - h / 2) for x, y in arch], NIGHT, 'paint').at(0, h / 2 + .2, .05), k.tube([(x, y + .2, -.01) for x, y in arch], .045, .045, SILVER, 8, 'metal', steps=1), k.tube([(x * 1.16, y * 1.03 + .2, .02) for x, y in arch], .022, .022, 'eef2ff', 6, 'metal', steps=1), k.box(w * 1.5, .20, .46, PALE, 'marble', .03, 2), k.box(w * 1.52, .02, .48, SILVER, 'metal', 0).at(0, .15, 0)]
        for g in (-1, 1):
            for y in (.55, 1.0):
                P.append(k.lathe([(0, -.05), (.04, 0), (0, .05)], '9fb4ff', 6, 'metal', smooth=False).at(g * w * .56, y, -.04))
        P.append(t.crescent(k, 'eef2ff').at(0, h + .44, -.02, 0, 0, -90, .19))
        return k.join(*P)
    for x, yaw in ((-4.6, 10), (4.6, -10), (-9.4, 14), (9.4, -14)):
        s.add('court', mirror(.92, 1.75).at(x, .10, 4.22, yaw))
    posts = [2.75, 3.75, 5.45, 6.6, 7.6, 8.5, 10.3, 11.4, 12.6]
    for g in (-1, 1):
        for i, x in enumerate(posts):
            s.add('court', k.lathe([(.085, 0), (.085, .05), (.05, .09), (.042, .50), (.07, .53), (.07, .57), (.03, .60), (.055, .65), (.05, .70), (0, .74)], SILVER, 12, 'metal').at(g * x, .10, 4.28))
            if i and x - posts[i - 1] < 1.3:
                a, b = posts[i - 1], x; s.add('court', k.tube([(g * a, .62, 4.28), (g * (a * .75 + b * .25), .47, 4.28), (g * (a + b) / 2, .42, 4.28), (g * (a * .25 + b * .75), .47, 4.28), (g * b, .62, 4.28)], .016, .016, 'dfe6fb', 5, 'metal'))
        for x in (3.25, 7.1, 11.0):          # tubs of white flowers
            s.add('court', k.lathe([(.16, 0), (.19, .03), (.17, .07), (.23, .24), (.25, .26), (.25, .30), (.21, .30), (0, .27)], PALE, 16, 'marble').at(g * x, .10, 3.98), k.lathe([(.225, .20), (.238, .20), (.242, .225), (.232, .225)], SILVER, 16, 'metal').at(g * x, .10, 3.98))
            for _ in range(24):
                a, q = R(0, 6.28), .18 * math.sqrt(r.random()); h = R(.10, .22); u, v = g * x + math.cos(a) * q, 3.98 + math.sin(a) * q; s.add('fine', k.blades(3, .03, h, (LEAF, FRESH), r, .02, .4).at(u, .38, v), k.lathe([(.006, 0), (.036, .03), (.044, .046), (.012, .034), (0, .05)], r.choice(('ffffff', 'e3e8ff', 'cdd4ff')), 6, 'leaf').at(u, .38 + h * .9, v, 0, R(-30, 5)))

    # ---------------------------------------------------------------- the city in the lake: towers on stone feet, a bridge, all of it with its image
    def tower(rad, h, lit):
        P = [k.lathe([(rad * 1.5, -1.2), (rad * 1.45, .10), (rad * 1.35, .16), (rad * 1.08, .16), (rad, .5), (rad * .92, h * .55), (rad * 1.06, h * .57), (rad * 1.06, h * .60), (rad * .86, h * .60), (rad * .80, h * .95), (rad * 1.02, h * .98), (rad * 1.04, h)], PALE, 20, 'marble'), k.lathe([(rad * 1.12, h), (rad * .62, h * 1.12 + .2), (rad * .24, h * 1.3 + .5), (.03, h * 1.45 + .8), (0, h * 1.5 + 1)], DEEP, 20, 'tile')]
        for y in (.22, h * .575, h * .985):
            P.append(k.lathe([(rad * 1.09, y), (rad * 1.10, y + .05), (rad * 1.0, y + .06)], SILVER, 20, 'metal'))
        for row, (y, n) in enumerate(((h * .22, 7), (h * .40, 7), (h * .72, 6), (h * .85, 6))):
            for i in range(n):
                a = (i + row * .5) * math.tau / n; q = rad * (.98 if row < 2 else .85); on = r.random() < lit
                w = k.box(rad * .26, h * .09, .05, 'ffe9b8' if on else NIGHT, 'paint', 0); w.c[:, 3] = 0 if on else 1; P.append(w.at(-math.sin(a) * q, y, -math.cos(a) * q, math.degrees(a)))
        return k.join(*P)
    for x, z, rad, h in ((-3.1, 6.9, .52, 3.0), (3.4, 7.6, .62, 3.8), (-6.6, 7.4, .58, 3.4), (7.3, 6.8, .50, 2.8), (-10.6, 7.9, .7, 4.2), (11.2, 8.0, .66, 3.8), (-2.9, 10.8, .9, 5.6), (-5.0, 11.4, .7, 5.0), (5.6, 11.2, .8, 5.4), (9.0, 12.4, .8, 5.0), (-9.2, 12.6, .8, 5.4), (3.2, 13.8, 1.0, 7.0), (-14.0, 10.8, .8, 4.8), (14.4, 11.4, .8, 4.6)):
        s.wet(tower(rad, h, .62).at(x, W + .1, z, R(0, 360)))
    for g, tone in ((1.0, '8e9bd8'), (.86, 'fffdf2')):          # the moon, only as an image in the lake
        moon = t.plate(k, [(math.sin(a) * g, math.cos(a) * g) for a in np.linspace(0, math.tau, 40, endpoint=False)], tone, 'paint'); moon.c[:, 3] = 0; s.add('mirror', moon.at(.35, -6 - g * .3, 13.8 + g * .5, 0, 40, 0, .95))
    for x, z, w in ((-4.9, 7.3, 1.7), (5.3, 7.4, 1.6), (-8.6, 8.0, 1.8), (9.2, 7.8, 1.8)):          # low houses between the towers
        s.wet(k.join(k.box(w, .9, 1.1, STONE, 'marble', .03, 2), t.roof(k, w, 1.1, .62, .12, DEEP, SILVER, .06).at(0, .9, 0), *(lambda q: [setattr(q, 'c', q.c * [1, 1, 1, 0]) or q])(k.box(.2, .32, .03, 'ffe3a8', 'paint', 0).at(-.3, .3, -.56))).at(x, W - .05, z, R(-9, 9)))
    n = 13          # the bridge from the quay's left to the city, on arches
    for g in (-1, 1):
        for i in range(n):
            u = i / (n - 1); x = g * (12.4 - u * 6.6); z = 4.9 + u * 1.9; y = W + .30 + .42 * math.sin(u * math.pi); s.wet(k.box(.60, .14, .9, PALE, 'marble', .02, 2).at(x, y, z, g * 16), *(k.box(.60, .22, .08, SILVER, 'metal', .02).at(x + g * v * .12, y + .12, z + v * .42, g * 16) for v in (-1, 1)))
            if i % 3 == 0:
                s.wet(k.box(.26, y - W + .8, .7, STONE, 'marble', .03, 2).at(x, W - .75, z, g * 16))

    # ---------------------------------------------------------------- on the water: lilies, paper lights, a boat with a high bow
    for x, z in s.spread(30, (-11, 11), (4.75, 6.4), .42, lambda x, z: abs(x) > 1.6 or z > 5.4):
        g = R(.13, .24); a = np.linspace(.25, 6.03, 13); pad = t.plate(k, [(math.cos(b), math.sin(b)) for b in a] + [(.05, 0)], mix('4f7a86', '8db3b0', R(0, 1)), 'leaf').at(0, 0, 0, 0, 90, 0, g); s.add('fine', pad.at(x, W + .012, z, R(0, 360)))
        if r.random() < .4:
            for ring, (m, l, tip) in enumerate(((8, .11, 28), (6, .085, 55))):
                for i in range(m):
                    s.add('fine', t.plate(k, [(0, 0), (.028, .5 * l), (0, l), (-.028, .5 * l)], mix('ffffff', 'c9ccff', .5 * (1 - ring)), 'leaf').at(0, 0, 0, 0, 90 - tip).at(x, W + .03, z, i * 360 / m + ring * 20))
    for x, z in ((-1.3, 5.6), (.9, 6.1), (2.4, 5.35), (-2.6, 5.3), (-5.6, 5.5), (6.0, 5.6), (-7.9, 5.2), (8.3, 5.5), (.1, 7.3)):
        light = k.lathe([(.075, 0), (.10, .06), (.095, .17), (.07, .21)], 'ffe2a0', 6, 'paint', smooth=False); light.c[:, 3] = 0; s.wet(k.join(k.box(.26, .03, .26, 'e8ecff', 'cloth', .008), light.at(0, .03, 0)).at(x, W, z, R(0, 90)))
    s.lamp(-1.9, .7, 3.9, .5); s.lamp(1.9, .7, 3.9, .5); s.lamp(-5.6, 0, 5.4, .4); s.lamp(6.0, 0, 5.5, .4)
    def hull(u, v):
        b = u * 2 - 1; w = .34 * (1 - np.abs(b) ** 2.6); return b * 1.25, .05 + .20 * np.sin(np.abs(v * 2 - 1) * math.pi / 2) + .42 * np.abs(b) ** 5, (v * 2 - 1) * w
    s.wet(k.join(k.sheet(hull, 22, 8, 'e4e8f6', 'paint'), k.sheet(lambda u, v: tuple(np.asarray(q) - (.035 if i == 1 else 0) for i, q in enumerate(hull(u, v))), 22, 8, SILVER, 'paint', True), k.box(.12, .03, .56, '8d97bd', 'wood', .01).at(-.35, .2, 0), k.box(.12, .03, .56, '8d97bd', 'wood', .01).at(.4, .2, 0), k.tube([(-1.22, .60, 0), (-1.36, .86, 0), (-1.22, .98, 0), (-1.10, .90, 0)], .03, .018, SILVER, 7, 'metal')).at(4.3, W + .02, 5.55, 12))

    # ---------------------------------------------------------------- silver birches at the ends of the quay, moss on our side
    for x, z, h in ((-7.1, 4.15, 3.2), (8.35, 4.1, 3.0), (-12.6, 4.0, 3.4), (12.9, 4.0, 3.4)):
        top = [(x, 0, z), (x + R(-.1, .1), h * .4, z), (x + R(-.2, .2), h, z + .1)]; s.add('court', k.tube(top, .085, .03, 'e6e8f0', 9), k.lathe([(.36, 0), (.38, .05), (.34, .06), (0, .06)], '4d566f', 14, 'moss').at(x, .09, z))
        for i in range(9):
            y = R(.15, h * .8); a = R(-60, 60); s.add('court', k.box(R(.05, .1), .022, .012, '3a3f55', 'paint', 0).at(x + math.sin(math.radians(a)) * .083, y, z - math.cos(math.radians(a)) * .083, -a))
        for i in range(6):
            a = R(0, 6.28); s.add('fine', k.leaves((x + math.cos(a) * .55, h * R(.62, 1.0), z + math.sin(a) * .45), R(.34, .5), 100, (LEAF, FRESH), r, .075, .8, .3))
    for i in range(22):
        s.add('court', k.box(1.38, .08, .30, mix(STONE, PALE, R(.2, 1)), 'marble', .02, 2, along=0).at(-14.7 + i * 1.4, 0, -4.2))
    s.add('court', k.box(31, .010, .04, SILVER, 'metal', 0, along=0).at(0, .075, -4.12))
    for x, z in s.spread(70, (-10, 10), (-5.6, -4.45), .15):
        s.add('fine', k.blades(5, .08, R(.08, .16), (LEAF, FRESH), r, .02).at(x, 0, z))
    for x, z in s.spread(60, (-10, 10), (-4, 4), .3, lambda x, z: abs(z) > 2.9):
        s.add('fine', t.plate(k, [(-.5, 0), (0, .3), (.5, 0), (0, -.3)], r.choice(('dfe6ff', 'b9cbe6', 'ffffff')), 'leaf').at(0, 0, 0, 0, 90, 0, R(.03, .06)).at(x, .11 if z > 3.6 and abs(x) > 1.95 else .006, z, R(0, 360)))
