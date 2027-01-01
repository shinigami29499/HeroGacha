"""The vault under the throne of Orisande (chapters 36 to 39): a pale stone with lamps set round it in a ring, pale robes with a thread of gold in the hem on their pegs, the great book on its stand, shelves of ledgers; behind the last door the goddess of beaten gold, her eyes closed, her hands cupped. Candle gold on dark brown stone."""
import math
import numpy as np
from . import things as t

STONE, PALE, DARK, GOLD, WOOD, WAX = '8a7460', 'd9cfbf', '4a3a33', 'd8a850', '6b4b36', 'f1e6c8'


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix; BACK = 5.75
    s.height = lambda x, z: .0 * x - 9. * (z > BACK + .5)

    def glow(q):
        q.c[:, 3] = 0; return q
    def flame(x, y, z, g=1.):
        s.add('fire', k.flame(x, y, z - .01, .085 * g, .14 * g, R(.1, .9)))
    def candle(x, y, z, h, g=.028):
        s.add('court', k.lathe([(g * 1.5, 0), (g * 1.15, .02), (g, .03), (g, h), (g * .7, h + .006), (0, h)], WAX, 9, 'paint').at(x, y, z, R(0, 90))); flame(x, y + h - .01, z, .9)

    # ---------------------------------------------------------------- the wall: great blocks, half columns with gold rings, dark arches between them
    DX = 4.35          # the last door
    for row in range(8):
        y = row * .44; x = -16.2 + (row % 2) * .5
        while x < 16:
            w = R(.85, 1.25); c = x + w / 2
            if not (abs(c - DX) < 1.25 and y < 2.7):
                s.add('back', k.box(w - .02, .42, .5, mix(STONE, DARK, R(.05, .5)), 'clay', .03, 2, along=0).at(c, y, BACK + .25 + R(-.015, .015)))
            x += w
    s.add('back', k.box(19.3, 3.6, .1, '2f2420', 'clay', 0).at(-6.6, 0, BACK + .30), k.box(10.6, 3.6, .1, '2f2420', 'clay', 0).at(10.85, 0, BACK + .30))
    s.add('back', k.box(33, 1.4, .5, DARK, 'clay', .02, along=0).at(0, 3.5, BACK + .35))
    for x in (-9.2, -2.55, 2.65, 6.15, 10.2, -13.2, 13.6):
        s.add('court', k.lathe([(.44, 0), (.44, .14), (.36, .20), (.38, .28), (.30, .34), (.275, .42), (.255, 2.9), (.30, 2.96), (.36, 3.2), (.44, 3.45)], mix(STONE, PALE, .28), 20, 'marble').at(x, 0, BACK - .08), *(k.lathe([(.282 - i * .008, y), (.300 - i * .008, y + .02), (.282 - i * .008, y + .04)], GOLD, 20, 'metal').at(x, 0, BACK - .08) for i, y in enumerate((.46, 1.5, 2.8))))

    # ---------------------------------------------------------------- the pale stone and the ring of lamps
    ax, az = .05, 4.52
    s.add('court', k.box(2.35, .12, 1.10, mix(PALE, STONE, .5), 'marble', .035, 2, along=0).at(ax, 0, az), k.box(1.98, .46, .74, PALE, 'marble', .04, 2, along=0).at(ax, .12, az), k.box(2.16, .12, .90, mix(PALE, 'ffffff', .4), 'marble', .04, 2, along=0).at(ax, .58, az), k.box(2.0, .020, .765, GOLD, 'metal', 0, along=0).at(ax, .535, az))
    for i in range(7):          # carved on its side: a sun among leaves
        s.add('court', t.sun(k, GOLD, 9).at(ax + (i - 3) * .27, .35, az - .378, big=.21 if i == 3 else .12))
    ring = lambda u, v: (ax + np.cos(u * math.tau) * (1.62 - v * .035), .006 + 0 * u, az + np.sin(u * math.tau) * (.98 - v * .035))
    for d in (0, .09):
        q = k.sheet(lambda u, v, d=d: (ax + np.cos(u * math.tau) * (1.66 + d - v * .035), .007 + 0 * u, az + np.sin(u * math.tau) * (.99 + d * .7 - v * .035)), 60, 1, GOLD, 'metal'); q.n[:] = q.o[:] = (0, 1, 0); s.add('back', q)
    for i in range(11):
        a = i * math.tau / 11 + .285; x, z = ax + math.cos(a) * 1.52, az + math.sin(a) * .93; h = .30 if z < az else .62
        s.add('court', k.lathe([(.10, 0), (.10, .02), (.03, .05), (.022, h * .5), (.035, h * .53), (.022, h * .56), (.022, h - .05), (.05, h - .02), (.105, h), (.11, h + .03), (.085, h + .035), (0, h + .02)], 'b98a45', 13, 'metal').at(x, 0, z), glow(k.lathe([(.075, h + .034), (0, h + .036)], 'ffca70', 10, 'paint')).at(x, 0, z)); flame(x, h + .025, z, 1.5)
    s.lamp(ax - 1.3, .6, az - .5, .62); s.lamp(ax + 1.3, .6, az - .5, .62); s.lamp(ax, 1.1, az + .5, .7)
    s.add('court', k.cloth(.52, .62, 'efe6d6', r, .03, .0).at(ax - .62, .705, az - .47), k.box(.52, .012, .5, 'efe6d6', 'cloth', .004).at(ax - .62, .70, az - .22))

    # ---------------------------------------------------------------- the robes on their pegs, washed and mended, a thread of gold in every hem
    s.add('back', k.box(5.9, .10, .06, WOOD, 'wood', .015, along=0).at(-5.85, 1.62, BACK - .05)); s.add('back', k.box(5.9, .05, .30, WOOD, 'wood', .012, along=0).at(-5.85, 1.98, BACK - .12))
    def robe(tone):
        f = lambda u, v: ((u - .5) * (.20 + .34 * np.clip(v * 1.3, 0, 1) ** .7), -v * 1.36, -.10 - .055 * np.sin(u * math.pi) - .038 * np.sin(u * 19 + 1.5 * v) * (.25 + v)); P = [k.sheet(f, 22, 9, tone, 'cloth', True, .5, 1.36, sway=.10)]
        for v0, v1, c in ((.945, .972, GOLD), (.905, .915, GOLD)):
            q = k.sheet(lambda u, v: tuple(np.asarray(a) - (.008 if i == 2 else 0) for i, a in enumerate(f(u, v0 + v * (v1 - v0)))), 22, 1, c, 'metal', True); q.sway[:] = .10; P.append(q)
        for g in (-1, 1):
            P.append(k.tube([(g * .11, -.05, -.12), (g * .22, -.30, -.13), (g * .245, -.68, -.14)], .062, .085, k.mix(tone, '8f7c66', .12), 8, 'cloth', steps=3)); P.append(k.lathe([(.088, 0), (.090, .022)], GOLD, 9, 'metal').at(g * .245, -.68, -.14))
        P.append(k.lathe([(.09, -.06), (.115, .02), (.07, .09), (0, .10)], k.mix(tone, '8f7c66', .08), 9, 'cloth').at(0, -.02, -.11)); q = k.join(*P); q.n *= np.where((q.n[:, 2:3] > .2) & (q.look[:, None] == 5), -1, 1); return q
    for i in range(12):
        x = -8.45 + i * .475
        s.add('back', k.tube([(x, 1.66, BACK - .06), (x, 1.68, BACK - .17)], .014, .012, 'b98a45', 6, 'metal', steps=1))
        if i != 7:          # one peg is empty
            s.add('back', robe(mix('efe5d2', 'cfc0a8', R(0, 1))).at(x, 1.66, BACK - .10, R(-5, 5)))
    s.add('court', k.box(2.2, .07, .36, WOOD, 'wood', .02, 2, along=0).at(-5.2, .38, 4.95), *(k.box(.10, .38, .30, WOOD, 'wood', .015).at(x, 0, 4.95) for x in (-6.1, -4.3)), *(k.box(.42, .07, .28, mix('efe5d2', 'd5c7b0', R(0, 1)), 'cloth', .025, 2).at(-5.75 + R(-.01, .01), .45 + i * .066, 4.95, R(-4, 4)) for i in range(4)), k.lathe([(.11, 0), (.15, .06), (.16, .12), (.14, .12), (.12, .04), (0, .04)], 'b99460', 14, 'straw').at(-4.75, .45, 4.95), *(k.lathe([(0, -.03), (.035, 0), (0, .03)], c, 8, 'cloth').at(-4.75 + a, .54, 4.95 + b) for a, b, c in ((-.05, 0, 'efe5d2'), (.05, .03, GOLD), (.01, -.05, 'c9b79a'))))

    # ---------------------------------------------------------------- behind the last door: the goddess of beaten gold
    s.add('back', k.box(2.4, 3.1, .1, '2b211f', 'clay', 0).at(DX, 0, BACK + 1.25), *(k.box(.12, 3.1, 1.2, '3b2e2a', 'clay', 0).at(DX + g * 1.15, 0, BACK + .7) for g in (-1, 1)), k.box(2.3, .14, 1.5, mix(PALE, STONE, .4), 'marble', .03, 2, along=0).at(DX, 0, BACK + .55), k.box(1.4, .16, .9, PALE, 'marble', .03, 2, along=0).at(DX, .14, BACK + .55))
    s.add('back', t.lady(k, r, 'e3b04e', '7a4f20', 'metal', 'cupped').at(DX, .30, BACK + .50, 0, big=.98)); a = np.linspace(0, math.tau, 33); s.add('back', k.tube(np.stack([DX + np.cos(a) * .36, 2.52 + np.sin(a) * .36, BACK + .68 + 0 * a], 1), .016, .016, 'f0c76a', 6, 'metal', steps=1), *(k.tube([(DX + math.cos(b) * .40, 2.52 + math.sin(b) * .40, BACK + .68), (DX + math.cos(b) * R(.5, .62), 2.52 + math.sin(b) * R(.5, .62), BACK + .68)], .012, .003, 'f0c76a', 5, 'metal', steps=1) for b in np.arange(20) * math.tau / 20))
    for g in (-1, 1):          # the two leaves of the door, iron bound, standing open; the arch over them
        leaf = k.join(k.box(.98, 2.62, .09, '5b4030', 'wood', .02, along=1), *(k.box(1.0, .10, .12, '55504e', 'metal', .012, along=0).at(0, y, 0) for y in (.25, 1.25, 2.25)), *(k.lathe([(.028, 0), (.018, .018), (0, .022)], GOLD, 7, 'metal').at(x, y + .05, -.062, 0, -90) for y in (.25, 1.25, 2.25) for x in (-.36, -.12, .12, .36))); s.add('court', leaf.at(DX + g * 1.42, 0, BACK - .40, g * 62))
        s.add('back', k.box(.22, 2.75, .62, mix(STONE, PALE, .45), 'marble', .03, 2).at(DX + g * 1.18, 0, BACK + .18))
    s.add('back', k.box(2.7, .30, .66, mix(STONE, PALE, .45), 'marble', .03, 2, along=0).at(DX, 2.72, BACK + .18)); s.add('court', t.sun(k, GOLD, 14).at(DX, 2.87, BACK - .17, big=.26)); s.lamp(DX, 1.3, BACK - .35, .75)
    for x in (DX - .62, DX + .62):
        candle(x, .14, BACK + .05, R(.16, .26), .04)
    for i in range(26):          # the grey that he filled her with has run over her feet
        s.add('court' if i % 2 else 'back', k.lathe([(1, 0), (.7, .5), (.3, .9), (0, 1)], mix('8b8b92', 'b4b3b8', R(0, 1)), 9, 'paint').at(0, 0, 0, R(0, 360), big=1).bent(lambda p, a=R(.06, .18), h=R(.02, .05): p * [a, h, a * .7]).at(DX + R(-.75, .75), .0 if i % 2 else .145, (BACK - R(.15, .9)) if i % 2 else BACK + R(.0, .5)))

    # ---------------------------------------------------------------- the great book on its stand, ledgers on shelves, a ladder
    bx, bz = 2.72, 4.05
    s.add('court', k.lathe([(.27, 0), (.27, .05), (.20, .09), (.07, .14), (.06, .30), (.10, .36), (.06, .42), (.055, .66), (.10, .72)], WOOD, 13, 'wood').at(bx, 0, bz), k.box(.86, .05, .60, WOOD, 'wood', .015, along=0).at(bx, .74, bz, -8, -28), k.box(.86, .06, .05, WOOD, 'wood', .012, along=0).at(bx - .04, .62, bz - .27, -8, -28))
    def page(g):
        f = lambda u, v: (g * (.01 + u * .36), .055 * np.sin(u * 2.3) + .012, (v - .5) * .50); q = k.sheet(f, 8, 2, 'f3ead2', 'paint', g < 0, .4, .5); q.n *= np.sign(q.n[:, 1].mean()); q.o = q.n.copy(); P = [q, k.box(.37, .045, .52, 'd9c9a4', 'paint', .008).at(g * .19, -.03, 0)]
        for i in range(8):
            y = .19 - i * .052; l = R(.18, .27); P.append(k.sheet(lambda u, v, y=y, l=l: (g * .18 + (u - .5) * l, .055 * np.sin((np.abs(g * .18 + (u - .5) * l) - .01) / .36 * 2.3) + .017, y + (v - .5) * .012), 6, 1, '6b5846', 'paint')); P[-1].n[:] = P[-1].o[:] = (0, 1, 0)
        return P
    s.add('court', k.join(*page(-1), *page(1), k.box(.80, .025, .56, '7c3b33', 'cloth', .01).at(0, -.055, 0), k.tube([(.0, .03, .22), (.02, .03, -.2), (.05, -.04, -.36)], .010, .008, 'b5443e', 5, 'cloth')).at(bx, .835, bz, -8, -28)); candle(bx + .55, 0, bz + .15, .34, .045); candle(bx + .44, 0, bz + .02, .20, .04)
    for x0, n in ((7.35, 3), (-11.9, 2)):
        for c in range(n):
            x = x0 + c * 1.32; s.add('back', *(k.box(.07, 2.5, .40, WOOD, 'wood', .012, along=1).at(x + g * .64, 0, BACK - .2) for g in (-1, 1)), *(k.box(1.26, .05, .40, WOOD, 'wood', .01, along=0).at(x, y, BACK - .2) for y in (.06, .56, 1.06, 1.56, 2.06, 2.48)))
            for y in (.11, .61, 1.11, 1.61):
                u = -.58
                while u < .54:
                    w = R(.06, .12); h = R(.30, .41); tone = r.choice(('7c3b33', '5b4a38', '8a6b43', '4c5548', '6e5148', 'b09a72')); s.add('back', k.box(w - .006, h, .28, tone, 'cloth', .012, along=1).at(x + u + w / 2, y, BACK - .22, 0, 0, R(-3, 3)), k.box(w - .004, .012, .285, GOLD, 'metal', 0).at(x + u + w / 2, y + h * .8, BACK - .22)); u += w
    s.add('court', *(k.beam((9.1 + g * .2, 0, 4.75), (9.1 + g * .17, 2.5, BACK - .42), .05, .05, WOOD) for g in (-1, 1)), *(k.beam((8.91, y, 4.75 + y * .23), (9.29, y, 4.75 + y * .23), .035, .035, WOOD) for y in (.35, .7, 1.05, 1.4, 1.75)))
    for x, z, n in ((6.75, 4.55, 4), (7.35, 4.3, 2), (-10.3, 4.6, 3), (3.55, 4.55, 2)):          # books on the floor
        for i in range(n):
            s.add('court', k.box(.44, .08, .32, r.choice(('7c3b33', '5b4a38', '8a6b43', '4c5548')), 'cloth', .012).at(x + R(-.03, .03), i * .084, z, R(-20, 20)), )

    for x, z, g in ((-3.25, 4.75, 5), (3.35, 5.05, 4), (-8.9, 4.5, 5), (6.35, 4.95, 4), (10.6, 4.6, 5), (-1.95, 5.1, 4), (1.85, 5.15, 4)):          # candles in their own wax
        s.add('court', k.lathe([(.26, 0), (.20, .022), (.08, .035), (0, .036)], WAX, 13, 'paint').at(x, 0, z))
        for i in range(g):
            a = i * 2.4; candle(x + math.cos(a) * .13, .01, z + math.sin(a) * .09, R(.10, .34), R(.022, .036))
    s.lamp(-3.3, .7, 4.5, .5); s.lamp(8.0, .9, 4.6, .45)
    page_ = lambda x, z, g: s.add('fine', k.sheet(lambda u, v: ((u - .5) * .22, .008 + .03 * u * u, (v - .5) * .30), 4, 2, mix('f3ead2', 'd9c9a4', R(0, 1)), 'cloth', sway=0.).at(x, 0, z, g))
    for x, z in s.spread(34, (-10, 10), (-5.2, 5.1), .5, lambda x, z: z > 3.15 or z < -3.1):
        page_(x, z, R(0, 360))
    for x, z in s.spread(12, (-10, 10), (-4.6, -3.4), .8):
        s.add('court', k.lathe([(.07, 0), (.045, .012), (.03, .02), (.028, .06), (0, .055)], WAX, 9, 'paint').at(x, 0, z))
    q = s.parts['fine']
    for m in q:
        m.n *= np.where(m.n[:, 1:2] < 0, -1, 1); m.o = m.n.copy()
