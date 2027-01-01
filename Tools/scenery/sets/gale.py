"""The head of the Gale Pass in Skarne (chapters 41, 48 to 50): a wall of old ice, in it a carved woman taller than a door with a flame in her open hand; the hem of her cloak lies over a hump that is a horned guard, asleep at her post. Odo's bell that keeps every blow, ropes with strips of cloth in the gale, Tansy's pot; to the right the pass falls away to the long low halls with their ropes."""
import math
import numpy as np
from . import things as t
from .valley import heap, axe, SNOW, WOOD, IRON

ICE, PALE, DEEP, ROCK = 'a9cbe4', 'dcebf6', '6f9dc4', '76808e'
STRIPS = ('b5544a', 'd9b45c', '4f7fa6', 'ede8dc', '7f9a6a')


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix

    def height(x, z):          # a shelf before the wall of ice; right of it the way goes down to the halls
        edge = 5.25 + 4.5 / (1 + np.exp((x - .6) * 2.0)) + .22 * np.sin(x * 1.3 + 1); over = np.clip((z - edge) / 1.2, 0, 1); near = np.clip((np.abs(z - .5) - 3.8) / 1.2, 0, 1)
        return .09 * np.sin(x * 1.0) * np.sin(z * .9 + 1) * near - over * over * (3 - 2 * over) * 7.0 - np.clip(z - edge - 1.2, 0, 99) * .35
    s.height = height; H = lambda x, z: float(height(np.float64(x), np.float64(z)))
    def white(q, much=.45):          # snow on what looks up
        q.c[:, :3] = np.where(q.n[:, 1:2] > much, k.hexa(SNOW)[:3], q.c[:, :3]); return q

    # ---------------------------------------------------------------- the wall of ice, folded, with a niche where the thaw has laid her free; icicles
    WX = -3.35
    def wall(u, v):
        x = -16 + u * 16.9; y = -.3 + v * 4.3; niche = np.exp(-((x - WX - .5) / 1.75) ** 4) * .62; z = 5.35 + .30 * np.sin(x * 1.9) + .16 * np.sin(x * 4.7 + y) + .10 * np.sin(y * 3.1 + x * 2) + niche + .10 * y + 2.6 * np.clip((x + .6) / 1.5, 0, 1) ** 2; return x, y, z
    w = k.sheet(wall, 130, 20, ICE, 'marble', False, 17, 4.3)
    if w.n[:, 2].mean() > 0:
        w.n *= -1; w.o *= -1
    s.add('back', w.shaded((.66, .78, .92), (1.16, 1.10, 1.05), 0, 3.4))
    for i in range(40):
        x = -15 + i * .38 + R(-.1, .1); z = 5.28 + .30 * math.sin(x * 1.9) + math.exp(-((x - WX - .5) / 1.75) ** 4) * .62
        if x < .2:
            s.add('court', heap(k, r, R(.35, .6), R(.10, .26), R(.20, .34)).at(x, -.03, z - .05, R(-10, 10)))
    for i in range(46):
        x = R(-14.5, .1); y = 2.42 + .10 * math.sin(x * 1.4); l = R(.15, .62); z = 5.20 + .30 * math.sin(x * 1.9) + .10 * y; s.add('back', k.lathe([(0, -l), (.018, -l * .6), (.045, -.05), (.05, .05)], PALE, 6, 'marble').at(x, y, z - .06))

    for i in range(34):          # the ledge over them, with its snow
        x = -14.6 + i * .45; z = 5.16 + .30 * math.sin(x * 1.9); s.add('back', heap(k, r, R(.34, .5), R(.12, .2), .26).at(x, 2.40 + .10 * math.sin(x * 1.4), z + .05, R(-8, 8)))

    # ---------------------------------------------------------------- the woman: a long cloak, hair to the waist, the right hand held out open with the flame on it
    TONE = 'e2eef7'; h = 2.45
    fl = k.join(k.lathe([(0, 0), (.050, .03), (.062, .085), (.040, .16), (.014, .24), (0, .30)], 'ffab5c', 9, 'paint'), k.lathe([(0, 0), (.03, .03), (.036, .07), (.018, .13), (0, .18)], 'ffdf9a', 7, 'paint').at(.045, .01, .0, 0, 0, -14)); fl.c[:, 3] = 0
    s.add('court', t.lady(k, r, TONE, DEEP).at(WX, -.06, 5.22, 4, big=h / 2.30), fl.at(WX - .27, 1.49, 4.59, big=1.35)); s.lamp(WX - .30, 1.6, 4.45, .85)

    # ---------------------------------------------------------------- the guard, asleep at her post, and the hem of the cloak drawn over her
    gx, gz = WX + 1.62, 4.98; G = mix(TONE, ICE, .35)
    body = k.lathe([(1, -.1), (.98, .18), (.86, .52), (.62, .80), (.30, .95), (0, 1)], G, 22, 'marble'); d = np.array([.80, .56, .50]); body.p *= d; body.n = k.unit(body.n / d); body.o = body.n.copy()
    head = [k.lathe([(0, -.15), (.09, -.12), (.14, -.02), (.13, .07), (.08, .14), (0, .16)], G, 13, 'marble').at(.66, .20, -.20, 0, 0, 70), k.tube([(.56, .17, -.33), (.62, .17, -.52), (.50, .12, -.66), (.36, .08, -.62)], .050, .014, PALE, 8, 'marble', .05, r, 3), k.tube([(.80, .22, -.22), (.98, .22, -.32), (1.02, .14, -.50), (.92, .07, -.60)], .050, .014, PALE, 8, 'marble', .05, r, 3)]
    tail = k.tube([(-.70, .14, .0), (-.98, .10, -.22), (-.80, .09, -.52), (-.30, .08, -.60), (.10, .06, -.56), (.34, .05, -.50)], .125, .030, G, 10, 'marble', .05, r, 4); arm = k.tube([(.34, .36, -.34), (.18, .16, -.50), (.44, .09, -.48)], .085, .055, G, 9, 'marble')
    s.add('court', k.join(body, *head, tail, arm).at(gx, -.02, gz, -6), axe(k, .9, 'bcd3e4').tinted(1, PALE, .6).at(gx + .28, .01, gz - .92, 74))
    def hem(u, v):          # from her shoulder side down over the sleeper
        x = WX + .22 + u * 1.86; z = gz - .66 + v * 1.06; q = 1 - ((x - gx) / .86) ** 2 - ((z - gz) / .56) ** 2; y = .585 * np.sqrt(np.clip(q, 0, 1)) + .05; fall = np.interp(u, [0, .07, .15, .27], [1.15, .62, .30, 0]); return x, np.maximum(y, fall * (1 - .18 * (1 - v))) + .018 * np.sin(u * 30 + v * 4) * (1.2 - u * .6), z - .05 * np.sin(u * 9)
    c = k.sheet(hem, 46, 14, mix(TONE, 'ffffff', .3), 'marble', True, 1.9, .9); c.n *= np.sign(c.n[:, 1].mean()); c.o = c.n.copy(); s.add('court', c)
    for a, b, q in ((gx + .55, gz - .62, .22), (gx - .75, gz - .66, .30), (WX - .55, 4.72, .34), (WX + .15, 4.62, .30), (gx + 1.0, gz - .2, .36)):
        s.add('court', heap(k, r, q, q * .28, q * .55).at(a, -.02, b, R(-20, 20)))
    bowl = k.join(k.lathe([(.10, 0), (.19, .05), (.22, .15), (.19, .25), (.205, .27), (.17, .27), (.165, .2), (0, .2)], '5f5650', 16, 'metal'), k.lathe([(.165, .215), (0, .222)], 'c98f52', 12, 'mirror'), *(k.lathe([(.21 + d, y), (.272 + d, y + .03), (.265 + d, y + .075), (.215 + d, y + .09)], c_, 14, 'cloth') for d, y, c_ in ((.04, -.01, 'a9584c'), (.01, .06, '5f7f95')))); s.add('court', bowl.at(-.42, 0, 3.78, 10), k.lathe([(.18, 0), (.13, .035), (.03, .055), (.035, .09), (0, .10)], '8b6f55', 14, 'wood').at(-.02, .03, 3.62, 0, -14, 8), k.lathe([(.05, 0), (.085, .045), (.075, .05), (.045, .015), (0, .015)], '9d7b58', 11, 'wood').at(-.72, .01, 3.66))

    # ---------------------------------------------------------------- Odo's bell in its frame, ropes with strips of cloth, a cairn
    bx, bz = 2.15, 4.55
    frame = k.join(*(k.beam((g * .78, -.15, d), (g * .46, 2.05, 0), .10, .10, WOOD, rng=r) for g in (-1, 1) for d in (-.42, .42)), k.beam((-.72, 2.02, 0), (.72, 2.06, 0), .13, .12, WOOD, rng=r), *(k.beam((g * .69, .50, -.33), (g * .69, .50, .33), .07, .07, WOOD) for g in (-1, 1)))
    bell = k.join(k.lathe([(.40, .55), (.385, .585), (.30, .78), (.265, 1.05), (.245, 1.28), (.17, 1.42), (.05, 1.47), (.05, 1.60), (0, 1.61)], 'b08a4e', 26, 'metal'), *(k.lathe([(q, y), (q + .018, y + .015), (q - .002, y + .035)], 'd9b87a', 26, 'metal') for q, y in ((.400, .555), (.283, .90), (.258, 1.18))), k.lathe([(.36, .56), (.25, .8), (.2, 1.2)][::-1], '4b3b2a', 20, 'metal'), k.tube([(0, 1.2, 0), (.02, .62, -.02)], .018, .018, IRON, 6, 'metal'), k.lathe([(0, .46), (.055, .50), (.055, .57), (0, .61)], IRON, 10, 'metal'), k.tube([(-.13, 1.96, 0), (-.08, 1.56, 0), (.08, 1.56, 0), (.13, 1.96, 0)], .026, .026, 'c4ab7c', 6, 'straw'), k.tube([(.02, .50, -.02), (.07, .28, -.10), (.02, .05, -.22), (.2, .02, -.4)], .016, .016, 'c4ab7c', 6, 'straw'))
    s.add('court', k.join(frame, bell).at(bx, 0, bz, -9)); s.add('court', heap(k, r, .75, .13, .35).at(bx - .1, -.02, bz + .25))
    def line(a, b, sag, n):
        a, b = np.array(a), np.array(b); f = lambda u: a + (b - a) * u - np.array([0, sag * math.sin(u * math.pi), 0]); s.add('court', k.tube([f(u) for u in np.linspace(0, 1, 7)], .013, .013, 'c4ab7c', 5, 'straw', steps=2)); l = math.hypot(*(b - a)[[0, 2]]); yaw = -math.degrees(math.atan2(b[2] - a[2], b[0] - a[0]))
        for i in range(n):
            q = f((i + .5) / n); c = k.cloth(R(.11, .16), R(.30, .55), r.choice(STRIPS), r, .05, 1.0, True); c.p[:, 2] += -c.p[:, 1] * .55; c.p[:, 0] += -c.p[:, 1] * .55; s.add('court', c.at(*q, yaw))          # blown to one side
    pole = lambda x, z, h_: s.add('court', k.tube([(x, -.1, z), (x + .03, h_ * .5, z), (x, h_, z)], .05, .035, WOOD, 8), heap(k, r, .30, .12, .22).at(x, -.02, z - .05))
    pole(4.6, 4.5, 1.5); pole(7.1, 4.75, 1.45); pole(9.9, 4.6, 1.5); pole(.55, 4.95, 1.35); pole(12.8, 4.7, 1.5)
    line((2.62, 1.55, 4.55), (4.6, 1.42, 4.5), .38, 9); line((4.6, 1.42, 4.5), (7.1, 1.38, 4.75), .46, 11); line((7.1, 1.38, 4.75), (9.9, 1.42, 4.6), .5, 12); line((.55, 1.28, 4.95), (1.68, 1.5, 4.6), .26, 5); line((9.9, 1.42, 4.6), (12.8, 1.42, 4.7), .5, 12)
    line((-6.9, 1.7, 5.0), (WX - .62, 1.15, 5.0), .35, 11); line((-10.6, 1.5, 4.9), (-6.9, 1.7, 5.0), .5, 13)
    for cx, cz, n in ((5.7, 4.15, 6), (-7.3, 4.25, 7), (11.2, 4.3, 6)):
        y = 0
        for i in range(n):
            g = .27 * (1 - i * .125); q = k.rock(g, mix(ROCK, 'a5adb8', R(0, 1)), r, .5, 8, 1); s.add('court', white(q, .6) if i % 2 == 0 else q); s.parts['court'][-1] = s.parts['court'][-1].at(cx + R(-.03, .03), y + g * .18, cz, R(0, 360)); y += g * .52

    # ---------------------------------------------------------------- rocks, drifts that the gale has drawn long
    for x, z, g in ((3.6, 5.05, .42), (6.3, 5.2, .36), (8.6, 5.0, .55), (-5.6, 4.75, .40), (-8.7, 4.7, .55), (11.9, 5.1, .6), (-11.8, 4.6, .6), (.95, 5.5, .35), (-1.05, 5.75, .5)):
        s.add('court', white(k.rock(g, ROCK, r, .8, 10, 2), .55).at(x, H(x, z) + g * .05, z, R(0, 360)))
    for x, z in s.spread(64, (-13, 13), (3.7, 5.4), .45, lambda x, z: (x - bx) ** 2 + (z - 4.2) ** 2 > .5):
        s.add('court', heap(k, r, R(.35, .9), R(.04, .11), R(.10, .22)).at(x, H(x, z) - .02, z, R(-16, -4)))
    for x, z in s.spread(60, (-11, 11), (-5.8, -3.3), .5):
        s.add('court', heap(k, r, R(.35, .9), R(.04, .09), R(.10, .22)).at(x, H(x, z) - .02, z, R(-16, -4)))
    for x, z in s.spread(30, (-10, 10), (-5.4, 4.2), .5, lambda x, z: z < -3.1 or z > 3.1):
        s.add('court', k.rock(R(.04, .10), ROCK, r, .7, 6, 1).at(x, H(x, z), z, R(0, 360)))

    # ---------------------------------------------------------------- below: the long halls, built low, with a rope from door to door; peaks in the driven snow
    plain = k.sheet(lambda u, v: ((u - .5) * 70 + 4, -7.4 + .35 * np.sin(u * 21) * np.sin(v * 9) + 5.2 * v ** .6, 6.3 + v * 40), 50, 30, SNOW, 'paint'); plain.n *= np.sign(plain.n[:, 1].mean()); plain.o = plain.n.copy(); s.add('back', plain.tinted(.94))
    def hall(x, y, z, l, yaw):
        q = [k.box(l, .55, 1.5, '6b5a4c', 'wood', .03, along=0), t.roof(k, l, 1.5, .72, .28, '69705c', '59463a', .05, 'straw').at(0, .5, 0)]; q[1] = white(q[1], .62)
        q += [k.box(.34, .44, .05, 'ffd993', 'window', 0).at(a, .04, -.77) for a in np.linspace(-l * .32, l * .32, max(2, int(l / 1.1)))]; q += [k.beam((g * l * .5, .35, -.5), (g * l * .5, 1.5, .12), .07, .07, WOOD) for g in (-1, 1)] + [k.box(.3, .5, .3, ROCK, 'paint', .03).at(l * .2, 1.05, 0)]
        s.add('back', k.join(*q).at(x, y, z, yaw), heap(k, r, l * .6, .28, .9).at(x, y - .05, z - .9, yaw))
    halls = tuple((x, -7.4 + 5.2 * ((z - 6.3) / 40) ** .6 - .05, z, l, yaw) for x, z, l, yaw in ((3.9, 13.0, 3.0, 8), (8.2, 12.6, 3.3, -6), (12.8, 13.2, 3.2, 10), (5.8, 17.0, 3.2, -4), (10.6, 17.4, 3.4, 6), (1.8, 17.2, 2.8, 4), (16.0, 17.6, 3.3, -8)))
    for q in halls:
        hall(*q)
    for a, b in ((0, 1), (1, 2), (0, 5), (5, 3), (3, 4), (4, 6)):
        p, q = np.array(halls[a][:3]) + [0, 1.1, -.9], np.array(halls[b][:3]) + [0, 1.1, -.9]; s.add('back', k.tube([p + (q - p) * u - np.array([0, .35 * math.sin(u * math.pi), 0]) for u in np.linspace(0, 1, 6)], .022, .022, 'b79e70', 4, 'straw', steps=2))
    for x, z in ((6.0, 11.7), (10.4, 11.7), (14.9, 12.4), (8.2, 16.0), (3.7, 16.1)):
        s.add('back', k.tube([(x, -5.6, z), (x, -3.5, z)], .05, .04, WOOD, 6, steps=1))
    for i in range(30):
        z = R(25, 38); x = R(-20, 30); g = R(1.5, 2.8) * (z / 25); q = white(k.rock(1, mix('a9b8ca', 'cbd8e5', R(0, 1)), r, 1.0, 16, 3), .42); q.p[:, [0, 2]] *= (1.05 - .6 * np.clip(q.p[:, 1:2], 0, 1)); s.add('back', q.at(x, -3.6, z, R(0, 360), big=g, squash=R(1.1, 1.7)))
    s.lamp(3.9, -4.6, 11.9, .3); s.lamp(8.2, -4.6, 11.5, .3)
