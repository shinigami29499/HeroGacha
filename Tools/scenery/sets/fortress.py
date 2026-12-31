"""The training yard of the red fortress, high on its cliff (the red kingdom): a low wall of red stone with bronze, fire bowls, racks of spears and swords, straw men with old shields, crimson cloth; behind the wall the cliffs and towers fall away into the ember dusk."""
import math
import numpy as np
from . import things as t

RED, WARM, DARK, BRONZE, CRIMSON = '82534c', '9c6f60', '4a3136', '6e4c30', '98202b'
OLD, STEEL, STRAW = '5a3d35', 'a7a4ab', 'b59359'


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix
    s.height = lambda x, z: np.where(z > 5.2, -9., 0.)

    def course(x0, x1, z, y, h, d, tone=RED, part='court'):          # a row of cut stones, no two as long
        x = x0
        while x < x1 - .05:
            w = min(R(.55, 1.05), x1 - x); w = x1 - x if x1 - x - w < .3 else w; s.add(part, k.box(w - .012, h, d * R(.96, 1.03), mix(tone, R(0, 1) < .5 and WARM or DARK, R(0, .38)), 'paint', .03, 2, jitter=.006, rng=r, along=0).at(x + w / 2, y, z)); x += w

    # ---------------------------------------------------------------- the wall towards the abyss: two courses and merlons with bronze caps
    for x0, x1 in ((-15, -2.2), (2.2, 15)):
        course(x0, x1, 4.95, 0, .30, .62); course(x0, x1, 5.0, .30, .26, .5); n = int((x1 - x0) / 1.5)
        for i in range(n):
            x = x0 + (i + .5) * (x1 - x0) / n; s.add('court', k.box(.80, .42, .46, mix(RED, WARM, R(0, .8)), 'paint', .04, 2, jitter=.006, rng=r).at(x, .56, 5.0), k.box(.88, .07, .54, BRONZE, 'metal', .02, 2).at(x, .98, 5.0), k.box(.30, .30, .03, BRONZE, 'metal', .008).at(x, .62, 4.755, 0, 0, 0), k.box(.15, .15, .03, CRIMSON, 'metal', .008, foot=False).at(x, .77, 4.735, 0, 0, 45))
        s.add('back', k.box(x1 - x0, 9, .5, DARK, 'paint', .02).at((x0 + x1) / 2, -9, 5.3))
    # the way out in the middle: a broad stair up to a bronze door frame
    s.add('court', t.steps(k, 4.0, 5, .15, .38, WARM, BRONZE, 'paint').at(0, 0, 4.0)); s.add('back', k.box(7, .75, 6, RED, 'paint', .03, 2).at(0, 0, 8.7))
    for g in (-1, 1):
        s.add('court', k.box(.62, .74, 1.7, RED, 'paint', .05, 2).at(g * 2.25, 0, 4.75), k.box(.70, .08, 1.78, BRONZE, 'metal', .02, 2).at(g * 2.25, .74, 4.75))
        # a fire bowl of bronze on each cheek of the stair, and two more in the yard
        bowl = k.join(k.lathe([(.20, 0), (.20, .05), (.09, .10), (.07, .24), (.12, .28), (.28, .38), (.34, .50), (.36, .52), (.34, .54), (.30, .50), (0, .44)], BRONZE, 18, 'metal'), *(k.lathe([(0, 0), (.07, .02), (.05, .08), (0, .10)], mix('ff7a26', '3a1a18', R(0, .8)), 5, 'char').at(R(-.2, .2), .47, R(-.2, .2), R(0, 360)) for _ in range(12)), *(k.box(.05, .10, .05, BRONZE, 'metal', .01).at(math.cos(a) * .35, .50, math.sin(a) * .35) for a in np.arange(8) * math.tau / 8))
        for x, y, z in ((g * 2.25, .82, 4.35), (g * 7.35, 0, 4.15)):
            s.add('court', bowl.at(x, y, z, R(0, 90))); s.lamp(x, y + .95, z, 1.0)
            for dx, w, h in ((-.10, .42, .62), (.09, .44, .80), (0, .5, .95)):
                s.add('fire', k.flame(x + dx, y + .42, z - .02 + dx * .3, w, h, R(0, 1)))
        s.add('back', k.box(.7, 4, .7, RED, 'paint', .05, 2).at(g * 2.3, .75, 7.2), k.box(.78, .12, .78, BRONZE, 'metal', .02).at(g * 2.3, 1.0, 7.2), t.banner(k, r, .8, 2.4, CRIMSON, 'c98b3c', None, .5, BRONZE).at(g * 2.3, 3.3, 6.80))

    # ---------------------------------------------------------------- crimson cloth on the wall
    flame_ = lambda: t.plate(k, [(0, .5), (.16, .22), (.30, .30), (.34, -.05), (.22, -.38), (0, -.5), (-.22, -.38), (-.34, -.05), (-.24, .14), (-.13, .02)], 'e7a94a')
    for x in (-3.75, 5.25, -9.0, 9.75):
        s.add('court', t.banner(k, r, .72, .70, CRIMSON, 'c98b3c', flame_(), .30, BRONZE).at(x, .55, 4.60))

    # ---------------------------------------------------------------- racks: spears, swords, round shields
    def rack(kind):
        P = [k.beam((-.85, 0, .12), (-.85, .95, -.02), .07, .07, OLD), k.beam((.85, 0, .12), (.85, .95, -.02), .07, .07, OLD), k.beam((-.98, .82, 0), (.98, .82, 0), .07, .06, OLD), k.beam((-.98, .22, .06), (.98, .22, .06), .09, .06, OLD), k.beam((-.85, .03, -.28), (-.85, .03, .30), .07, .06, OLD), k.beam((.85, .03, -.28), (.85, .03, .30), .07, .06, OLD)]
        for i in range(7):
            x = -.68 + i * .227; a = R(-2, 2)
            if kind:
                P.append(k.join(k.tube([(0, 0, 0), (0, 1.75, 0)], .016, .014, '7d5a42', 6), k.lathe([(.026, 1.70), (.03, 1.76), (.045, 1.80), (.0, 2.05)], STEEL, 4, 'metal', smooth=False), k.lathe([(.05, 1.60), (.06, 1.68), (.02, 1.72)], CRIMSON, 7, 'cloth')).at(x, .06, -.16, 0, 9, a))
            else:
                blade = k.box(.055, .78, .014, STEEL, 'metal', .004, top=.75).at(0, .26, 0); P.append(k.join(blade, k.box(.20, .035, .045, BRONZE, 'metal', .01).at(0, .235, 0), k.tube([(0, .04, 0), (0, .24, 0)], .018, .018, '4a2a26', 6, 'cloth'), k.lathe([(0, 0), (.028, .02), (0, .05)], BRONZE, 7, 'metal')).at(x, .30, -.10, 0, 9, 180 + a if False else a))
        return k.join(*P)
    s.add('court', rack(True).at(-5.75, 0, 4.25, 6), rack(False).at(4.15, 0, 4.2, -5), rack(True).at(11.0, 0, 4.3, -9), rack(False).at(-10.7, 0, 4.25, 8))

    def shield(rad, tone):
        P = [k.lathe([(rad, 0), (rad, .03), (rad * .92, .045), (rad * .86, .035), (rad * .5, .075), (rad * .30, .085), (rad * .26, .13), (0, .17)], tone, 22, 'paint'), k.lathe([(rad * 1.01, -.004), (rad * 1.02, .03), (rad * .94, .052), (rad * .90, .048)], BRONZE, 22, 'metal'), k.lathe([(rad * .31, .084), (rad * .27, .135), (0, .176)], BRONZE, 14, 'metal')]
        for i in range(8):
            a = i * math.tau / 8; P.append(k.lathe([(.018, 0), (0, .02)], STEEL, 6, 'metal').at(math.cos(a) * rad * .74, .055, math.sin(a) * rad * .74))
        return k.join(*P)
    for x, z, g, yaw in ((-3.05, 4.55, .30, -12), (-7.05, 4.55, .32, 8), (6.35, 4.55, .30, 10), (8.75, 4.5, .33, -8)):
        s.add('court', shield(g, r.choice((CRIMSON, '7a2a2c', '3f2b33'))).at(x, g * .96, z, yaw, -72))

    # ---------------------------------------------------------------- straw men on their posts, hacked about; a sawdust sack, arrows in a round target
    def man(cut):
        P = [k.tube([(0, 0, 0), (0, 1.55, 0)], .055, .05, OLD, 8, rough=.06, rng=r), k.beam((-.52, 1.10, 0), (.52, 1.13, 0), .06, .06, OLD), k.beam((-.35, .03, 0), (.35, .03, 0), .10, .08, OLD), k.beam((0, .03, -.35), (0, .03, .35), .10, .08, OLD), k.lathe([(.12, .52), (.20, .60), (.22, .86), (.25, 1.05), (.17, 1.20), (.08, 1.24)], STRAW, 13, 'straw'), k.lathe([(.06, 1.24), (.125, 1.32), (.13, 1.43), (.07, 1.53), (0, 1.54)], mix(STRAW, 'd9c08c', .4), 11, 'cloth')]
        for y in (.66, .86, 1.06, 1.27):
            q = .235 if y < 1.2 else .09; P.append(k.lathe([(q * .98, y - .015), (q * 1.05, y), (q * .98, y + .015)], '6b4a34', 13, 'cloth'))
        for g in (-1, 1):
            P.append(k.tube([(g * .22, 1.10, 0), (g * .50, 1.12, 0)], .075, .06, STRAW, 8, 'straw'))
        P.append(k.box(.36, .46, .03, mix(CRIMSON, DARK, .3), 'cloth', .008).at(0, .68, -.235, 0, 4)); return k.join(*P)
    for x, z, yaw in ((-4.55, 4.15, 12), (6.0, 4.0, -14), (-8.35, 4.1, 20), (8.9, 4.0, -8)):
        s.add('court', man(1).at(x, 0, z, yaw, 0, R(-4, 4)))
        for _ in range(22):          # straw that was cut off
            a = R(0, 6.28); q = R(.15, .7); s.add('fine', k.box(R(.10, .2), .008, .012, mix(STRAW, 'd9c08c', R(0, 1)), 'straw', 0).at(x + math.cos(a) * q, .004, z + math.sin(a) * q * .7, R(0, 180)))
    s.add('court', k.join(k.lathe([(0, 0), (.42, 0), (.44, .06), (.42, .14), (.28, .142), (.28, .146), (.14, .148), (.14, .152), (0, .154)], STRAW, 24, 'straw'), k.lathe([(.29, .148), (.15, .152)], CRIMSON, 24, 'paint'), k.lathe([(.07, .158), (0, .160)], CRIMSON, 16, 'paint')).at(3.05, .52, 4.62, -6, -75))
    for dx, dy in ((.05, .10), (-.12, -.03), (.16, -.14)):
        s.add('court', k.tube([(3.05 + dx, .55 + dy, 4.46), (3.05 + dx * 1.3, .62 + dy, 3.95)], .009, .009, '8a6748', 5), k.box(.05, .003, .12, CRIMSON, 'cloth', 0).at(3.05 + dx * 1.3, .62 + dy, 4.0, 0, -8), k.box(.003, .05, .12, CRIMSON, 'cloth', 0).at(3.05 + dx * 1.3, .595 + dy, 4.0, 0, -8))

    # ---------------------------------------------------------------- the cliffs and towers behind
    s.add('back', k.sheet(lambda u, v: ((u - .5) * 130, -9.1 + 0 * u, 4 + v * 80), 10, 10, '53302f', 'paint'))
    for x, z, g, h in ((-7.5, 10.2, 1.9, 5.5), (7.9, 10.8, 2.1, 5.8), (-13, 11.5, 2.4, 6.6), (13.2, 11.5, 2.3, 6.2), (-3.6, 14.5, 2.2, 5.0), (4.6, 15.5, 2.6, 5.4), (-10, 17.5, 3, 7), (10.5, 17.8, 3, 7)):
        for row in range(3):
            q = k.rock(g * (1.12 - row * .16), mix('74443d', DARK, R(0, .7)), r, 1.0, 12, 2); s.add('back', q.at(x + R(-.2, .2), -9 + h * (.16 + row * .32), z + R(-.2, .2), R(0, 360), squash=h * .30 / g))
        w = g * .62; y = -9 + h * .98; s.add('back', k.box(w * 1.5, 2.0, w * 1.5, mix(RED, DARK, .25), 'paint', .05, 2).at(x, y, z, R(-20, 20)), k.box(w * 1.7, .22, w * 1.7, WARM, 'paint', .04, 2).at(x, y + 2.0, z), *(k.box(w * .32, .3, w * .32, RED, 'paint', .03).at(x + a * w * .68, y + 2.2, z + b * w * .68) for a in (-1, 0, 1) for b in (-1, 0, 1) if a or b))
        for a in (-.3, .3):
            lit = k.box(.16, .40, .04, 'ffb052', 'paint', 0); lit.c[:, 3] = 0; s.add('back', lit.at(x + a * w, y + 1.0, z - w * .77))
    # grit, flat stones and dry grass on both sides
    for a, b in s.spread(34, (-11, 11), (3.3, 4.6), .25, lambda x, z: abs(x) > 2.7) + s.spread(22, (-10, 10), (-5.6, -3.3), .3):
        g = R(.035, .11); s.add('court', k.rock(g, mix(RED, DARK, R(0, .7)), r, .6, 7, 1).at(a, 0, b, R(0, 360)))
    for x, z in s.spread(44, (-11, 11), (4.35, 4.62), .15, lambda x, z: abs(x) > 2.7) + s.spread(46, (-10, 10), (-5.6, -3.6), .2):
        s.add('fine', k.blades(r.randint(4, 7), .07, R(.08, .20), ('6d4a35', 'b08a55'), r, .017).at(x, 0, z))
    for i in range(16):
        s.add('court', k.box(1.86, .09, .36, mix(RED, WARM, R(0, .8)), 'paint', .03, 2, jitter=.005, rng=r, along=0).at(-14.2 + i * 1.9, 0, -4.2))
