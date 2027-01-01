"""Inside the Kiln of Cindral (chapters 64, 65, 68, 69): cool and vast, a round pit of shelves that climbs out of its own depth, on every shelf something that was made, looked at and thrown away: hounds with no ears, birds too heavy to lift, a boy of clay with a crack across him. Near us low shelves, broken moulds, the potter's wheel, a wall scratched with a stroke for every day; at the bottom the heap with the iron hoop that served as a crown."""
import math
import numpy as np
from . import things as t

CLAY, LIGHT, DARK, ASH, BRICK, WOOD, IRON = 'b0694a', 'd39a74', '7c4636', 'a49d97', '8f5a46', '6f5243', '565a61'
CX, CZ = .6, 15.2          # the middle of the pit


def ball(k, a, h, b, tone, sides=9, rows=4):
    u = np.linspace(-math.pi / 2, math.pi / 2, rows + 1); q = k.lathe([(max(math.cos(v), 0), math.sin(v)) for v in u], tone, sides, 'clay'); d = np.array([a, h, b]); q.p = q.p * d; q.n = k.unit(q.n / d); q.o = q.n.copy(); return q


def dark_line(k, points, w=.008):
    return k.tube([(x, y, z) for x, y, z in points], w, w * .5, '3c2620', 4, 'paint', steps=1)


def hound(k, r, tone, fine):
    """Sitting, a good broad head, and no ears."""
    n = 10 if fine else 6; T = lambda p, a, b: k.tube(p, a, b, tone, n - 2, 'clay', steps=2); P = [ball(k, .15, .24, .17, tone, n).at(0, .24, .03, 0, -18), ball(k, .115, .13, .12, tone, n).at(0, .46, -.06), ball(k, .105, .10, .115, tone, n).at(0, .60, -.10), ball(k, .062, .055, .10, tone, n).at(0, .575, -.21), ball(k, .024, .02, .02, '3c2620', 6, 3).at(0, .595, -.305)]
    for g in (-1, 1):
        P += [T([(g * .085, .40, -.08), (g * .09, .2, -.15), (g * .085, .01, -.16)], .045, .036), ball(k, .045, .03, .07, tone, n).at(g * .088, .02, -.185), ball(k, .075, .10, .12, tone, n).at(g * .125, .11, .03), ball(k, .045, .03, .08, tone, n).at(g * .14, .02, -.06), ball(k, .012, .014, .01, '2f1e1a', 5, 3).at(g * .043, .63, -.195)]
    P.append(T([(0, .08, .18), (.10, .05, .30), (.20, .07, .28)], .030, .018)); return k.join(*P)


def bird(k, r, tone, fine):
    """A round bird with wings like spoons, much too heavy."""
    n = 11 if fine else 6; P = [ball(k, .24, .23, .25, tone, n).at(0, .26, 0), ball(k, .12, .115, .12, tone, n).at(0, .52, -.12), k.lathe([(.04, 0), (.025, .05), (0, .09)], k.mix(tone, 'e9c39a', .5), 7, 'clay').at(0, .51, -.22, 0, -84), k.sheet(lambda u, v: ((u - .5) * (.10 + .10 * v), .28 + .12 * v, .20 + .18 * v), 4, 2, tone, 'clay')]
    for g in (-1, 1):
        P += [ball(k, .05, .15, .13, k.mix(tone, '000000', .08), n).at(g * .235, .27, .03, 0, 20, g * 14), ball(k, .012, .014, .01, '2f1e1a', 5, 3).at(g * .05, .55, -.22)] + [k.tube([(g * .08, .05, -.02), (g * .09 + d, .015, -.13)], .018, .012, tone, 5, 'clay', steps=1) for d in (-.04, 0, .04)]
    return k.join(*P)


def boy(k, r, tone, fine):
    """A small figure of clay that sits on the edge, a crack across him."""
    n = 11 if fine else 6; T = lambda p, a, b: k.tube(p, a, b, tone, n - 3, 'clay', steps=2); P = [ball(k, .11, .16, .085, tone, n).at(0, .17, 0), ball(k, .115, .125, .11, tone, n).at(0, .42, -.01), k.tube([(0, .29, 0), (0, .34, 0)], .045, .045, tone, n - 3, 'clay', steps=1)]
    for g in (-1, 1):
        P += [T([(g * .10, .27, 0), (g * .165, .17, -.04), (g * .10, .08, -.12)], .036, .030), T([(g * .055, .05, -.03), (g * .07, .065, -.19), (g * .07, -.10, -.22)], .046, .036), ball(k, .04, .03, .06, tone, n).at(g * .07, -.13, -.245), ball(k, .013, .018, .01, '2f1e1a', 5, 3).at(g * .042, .435, -.115)]
    P.append(dark_line(k, [(-.075, .50, -.085), (-.02, .45, -.122), (.005, .39, -.122), (.03, .31, -.075), (.0, .24, -.088), (.05, .17, -.083), (.03, .08, -.075)])); return k.join(*P)


def horse(k, r, tone, fine):
    """Three legs, one of them too short."""
    n = 9 if fine else 6; T = lambda p, a, b: k.tube(p, a, b, tone, n - 2, 'clay', steps=2); return k.join(ball(k, .25, .12, .12, tone, n).at(0, .36, 0), T([(-.19, .40, 0), (-.28, .56, 0), (-.32, .66, 0)], .07, .05), ball(k, .11, .05, .045, tone, n).at(-.38, .66, 0, 0, 0, 22), T([(-.15, .30, -.06), (-.16, .0, -.07)], .04, .03), T([(.16, .30, -.06), (.17, .0, -.07)], .04, .03), T([(.15, .30, .06), (.15, .14, .06)], .04, .03), T([(.24, .40, 0), (.33, .32, 0), (.34, .2, 0)], .03, .015), *(k.box(.03, .05, .02, k.mix(tone, '000000', .2), 'clay', .004).at(-.20 - i * .035, .50 + i * .055, 0) for i in range(3)))


def jar(k, r, tone, fine):
    """Half a jar and half a man: two arms and no head."""
    n = 13 if fine else 7; return k.join(k.lathe([(.09, 0), (.15, .10), (.19, .26), (.15, .42), (.09, .48), (.115, .53), (.08, .53), (.06, .46), (0, .44)], tone, n, 'clay'), *(k.tube([(g * .17, .32, 0), (g * .28, .24, -.03), (g * .18, .14, -.14)], .036, .026, tone, n - 5 if fine else 4, 'clay', steps=2) for g in (-1, 1)))


def fish(k, r, tone, fine):
    """A fish that was given feet."""
    n = 10 if fine else 6; return k.join(ball(k, .24, .12, .08, tone, n).at(0, .24, 0), k.sheet(lambda u, v: (.20 + .16 * u, .24 + (v - .5) * (.06 + .26 * u), 0 * u), 2, 2, tone, 'clay'), ball(k, .014, .016, .012, '2f1e1a', 5, 3).at(-.16, .27, -.06), *(k.tube([(g * .07, .15, 0), (g * .08, .03, 0), (g * .08 - .06, .015, -.03)], .028, .022, tone, 5, 'clay', steps=1) for g in (-1, 1)))


def hand(k, r, tone, fine):
    return k.join(k.lathe([(.07, 0), (.06, .12), (.085, .22), (.08, .30), (0, .32)], tone, 9, 'clay'), *(k.tube([(x * .05, .27, 0), (x * .07, .40 - abs(x) * .03, -.01), (x * .075, .50 - abs(x) * .05, -.04)], .024, .017, tone, 6, 'clay', steps=2) for x in (-1.3, -.45, .4, 1.25)))


KINDS = (hound, bird, boy, horse, jar, fish, hand)


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix; tone = lambda: mix(mix(CLAY, LIGHT, R(0, 1)), ASH, R(0, .45))
    lip = lambda x: 5.15 + .34 * np.cos(x * .22) + .10 * np.sin(x * 1.7)
    s.height = lambda x, z: np.where(z > lip(x), -12., 0.) + .04 * np.sin(x * 1.3) * np.sin(z + 1) * np.clip((-z - 3.3) / 1.2, 0, 1)

    # ---------------------------------------------------------------- the edge: worn bricks, and the pit under it, tier upon tier
    for i in range(58):
        x = -14.3 + i * .5; z = float(lip(np.float64(x))); s.add('court', k.box(.485, .16, .30, mix(BRICK, DARK, R(0, .7)), 'clay', .025, 2, jitter=.008, rng=r).at(x, -.09 + R(-.01, .012), z + .02, R(-3, 3))); s.add('back', k.box(.52, 5, .2, mix(DARK, '3b2722', R(0, .6)), 'clay', 0).at(x, -5.1, z + .10))
    lows = [kind(k, r, tone(), False) for kind in KINDS for _ in range(3)]; tiers = 9
    for j in range(tiers):          # from the bottom upwards, each ring wider than the one below
        rad = 5.6 + j * .74; y = -6.7 + j * .98; a0, a1 = math.radians(-112), math.radians(112); n = int((a1 - a0) * rad / .9); far = .14 * (tiers - j) / tiers
        def board(u, v, rad=rad, y=y):
            a = a0 + u * (a1 - a0); q = np.interp(v, [0, .34, .5, 1], [0, .0, .74, .76]); h = np.interp(v, [0, .34, .5, 1], [-.14, 0, 0, .98]); return CX + np.sin(a) * (rad + q), y + h, CZ + np.cos(a) * (rad + q) * .86
        q = k.sheet(board, 90, 9, mix(BRICK, '5a4038', .25 + far), 'clay', False, (a1 - a0) * rad, 1.9); inward = (q.n * (q.p - [CX, y + 3, CZ])).sum(1).mean()
        if inward > 0:
            q.n *= -1; q.o *= -1
        lit = np.repeat(np.linspace(0, 1, 10), 91); q.c[(lit > .3) & (lit < .42), :3] = mix(LIGHT, BRICK, .25 + far)[:3]; q.c[lit < .3, :3] *= .62          # the edge of each board catches the light
        s.add('back', q)
        for i in range(n):
            a = a0 + (i + .5) / n * (a1 - a0) + R(-.02, .02); x, z = CX + math.sin(a) * (rad + .36), CZ + math.cos(a) * (rad + .36) * .86
            if math.cos(a) < -.25 or abs(x) > 17 or y + .7 < 8.7 - (z + 6.85) * .72:          # not behind the edge of the court
                continue
            if r.random() < .14:          # an empty place
                continue
            s.add('back', r.choice(lows).tinted(.96 - far).at(x, y + .01, z, math.degrees(a) + R(-25, 25), 0, 0, R(.85, 1.2)))
        for i in range(0, n * 2):          # posts under the boards
            a = a0 + i / (n * 2) * (a1 - a0); x, z = CX + math.sin(a) * (rad + .03), CZ + math.cos(a) * (rad + .03) * .86
            if i % 4 == 0 and math.cos(a) > -.25 and y + .9 > 8.7 - (z + 6.85) * .72:
                s.add('back', k.box(.12, .98, .12, mix(BRICK, LIGHT, .25), 'clay', .015).at(x, y, z, math.degrees(a)))
        for g in (-1, 1):          # a pillar of bricks holds the end of every board
            a = g * a1; s.add('back', k.box(1.5, y + 9.2, 1.5, mix(BRICK, '5a4038', .45 + far), 'clay', .06, 2).at(CX + math.sin(a) * (rad + .5), -8., CZ + math.cos(a) * (rad + .5) * .86, g * 20))
    s.add('back', k.box(44, .1, 30, '3f2e2a', 'clay', 0).at(0, -8.1, 20.6))
    # the bottom: cold ash, the heap of broken moulds, the iron hoop on top of it
    s.add('back', k.lathe([(6.6, 0), (4, .12), (0, .2)], 'a59c94', 40, 'clay').at(CX, -6.85, CZ))
    for i in range(90):
        a = R(0, 6.28); q = math.sqrt(r.random()) * 2.7; y = -6.7 + 2.5 * (1 - q / 2.7); s.add('back', k.box(R(.3, .7), R(.14, .32), R(.3, .6), mix(tone(), ASH, .35), 'clay', .04, 2, foot=False).at(CX + math.cos(a) * q, y, CZ + .3 + math.sin(a) * q * .8, R(0, 360), R(-35, 35), R(-35, 35)))
    b = np.linspace(0, math.tau, 29); s.add('back', k.tube(np.stack([np.cos(b) * .58, 0 * b, np.sin(b) * .58], 1), .055, .055, '8b919b', 6, 'metal', steps=1).at(CX, -4.02, CZ + .2, 0, -24, 8))
    def rock(u, v):          # the wall of the cavern behind it, only at the back and the sides
        a = (u - .5) * math.radians(240); return CX + np.sin(a) * 17.5, -12 + 21 * v, CZ + np.cos(a) * 17.5
    dark = k.sheet(rock, 40, 3, '4a342e', 'clay')
    if (dark.n * (dark.p - [CX, 0, CZ])).sum(1).mean() > 0:
        dark.n *= -1; dark.o *= -1
    s.add('back', dark.shaded((.5, .5, .55), (1, 1, 1), -8, 2))

    # ---------------------------------------------------------------- near us: low shelves with the ones that were nearly right
    def shelf(x, z, w, yaw, who):
        P = [*(k.box(.09, 1.02, .40, WOOD, 'wood', .015, along=1).at(g * (w / 2 - .04), 0, 0) for g in (-1, 1)), *(k.box(w, .055, .44, mix(WOOD, LIGHT, R(0, .25)), 'wood', .012, along=0).at(0, y, 0) for y in (.10, .96))]
        for i, (kind, row) in enumerate(who):
            n = sum(1 for _, q in who if q == row); m = [q for q in range(len(who)) if who[q][1] == row].index(i); P.append(kind(k, r, tone(), True).at(-w / 2 + (m + .5) * w / n, .155 if row == 0 else 1.015, -.02 if kind is not boy or row == 0 else -.06, R(-16, 16), 0, 0, .98 if row == 0 else .92))
        s.add('court', k.join(*P).at(x, 0, z, yaw))
    shelf(-3.05, 4.62, 2.25, 5, ((hound, 0), (jar, 0), (bird, 0), (fish, 0), (hand, 1), (horse, 1), (jar, 1))); shelf(3.95, 4.66, 2.35, -6, ((bird, 0), (horse, 0), (hound, 0), (jar, 1), (bird, 1), (fish, 1))); shelf(-9.2, 4.6, 2.4, 9, ((jar, 0), (hound, 0), (hand, 0), (bird, 1), (horse, 1))); shelf(9.9, 4.55, 2.4, -9, ((fish, 0), (bird, 0), (jar, 0), (hound, 1), (hand, 1)))
    s.add('court', k.box(.62, .30, .44, mix(BRICK, ASH, .2), 'clay', .03, 2).at(-1.05, 0, 4.28, 8), boy(k, r, mix(CLAY, LIGHT, .45), True).at(-1.05, .30, 4.18, 14, big=1.15)); s.add('court', hound(k, r, mix(CLAY, LIGHT, .2), True).at(-.42, 0, 4.15, 40, big=1.05)); s.add('court', bird(k, r, mix(CLAY, ASH, .35), True).at(1.98, 0, 4.0, -24, big=1.15))

    # ---------------------------------------------------------------- the wheel with something begun on it, moulds, clay under a wet cloth, the barrel that lost a hoop, the dish of salt
    wx, wz = .72, 4.34
    s.add('court', k.lathe([(.36, .04), (.36, .11), (0, .11)], WOOD, 20, 'wood').at(wx, 0, wz), k.lathe([(.045, 0), (.045, .46)], WOOD, 9, 'wood').at(wx, 0, wz), k.lathe([(.24, .46), (.25, .48), (.25, .52), (0, .52)], mix(WOOD, LIGHT, .3), 20, 'wood').at(wx, 0, wz), k.lathe([(.12, 0), (.15, .06), (.13, .14), (.08, .19), (.085, .24), (.06, .24), (.05, .18), (0, .16)], mix(CLAY, '8a5240', .5), 15, 'clay').at(wx, .52, wz), *(k.beam((wx + g * .46, 0, wz + .20), (wx + g * .30, .44, wz + .1), .06, .06, WOOD) for g in (-1, 1)), k.beam((wx - .36, .42, wz + .12), (wx + .36, .42, wz + .12), .07, .05, WOOD))
    def mould(x, y, z, g, yaw, pitch=0, roll=0):          # half a mould: a block with the hollow of somebody in it
        q = k.join(k.box(.44, .20, .56, mix('b9a79a', LIGHT, R(0, .5)), 'clay', .035, 2), ball(k, .095, .018, .10, DARK, 9, 3).at(0, .195, .15), ball(k, .11, .018, .15, DARK, 9, 3).at(0, .195, -.06), *(ball(k, .035, .014, .10, DARK, 7, 3).at(g_ * .14, .196, -.05, g_ * 24) for g_ in (-1, 1))); s.add('court', q.at(x, y, z, yaw, pitch, roll, g))
    for m in ((5.75, 0, 4.15, 1.05, 24), (5.95, .21, 4.20, .95, 64, 4, 3), (6.45, 0, 4.45, 1.1, -12, -38, 0), (-5.1, 0, 4.15, 1.05, -20), (-5.55, 0, 4.55, 1.1, 30, -50, 0), (-5.05, .21, 4.2, .9, 15, 3, -4), (7.1, 0, 4.05, .95, 50), (-7.3, 0, 4.3, 1.1, 12), (12.0, 0, 4.2, 1.1, 20), (-11.6, 0, 4.3, 1.1, -30)):
        mould(*m)
    s.add('court', k.rock(.34, mix(CLAY, '7a4637', .5), r, .8, 4, 2).at(-6.35, .05, 4.05)); drape = ball(k, .39, .31, .36, 'c9c0b0', 20, 8); drape.look[:] = k.LOOK['cloth']; drape.p[:, 0] *= 1 + .06 * np.sin(np.arctan2(drape.p[:, 2], drape.p[:, 0]) * 7); drape.p[:, 1] = np.maximum(drape.p[:, 1], -.10); s.add('court', drape.at(-6.35, .08, 4.10, 15))
    staves = k.join(*(k.box(.155, .78, .035, mix(WOOD, LIGHT, R(0, .35)), 'wood', .006, along=1).at(math.sin(a) * .30, 0, math.cos(a) * .30, math.degrees(a), R(-3, 9)) for a in np.arange(12) * math.tau / 12), k.lathe([(.315, .14), (.33, .15), (.33, .20), (.315, .21)], IRON, 24, 'metal'), k.lathe([(.285, .5), (0, .5)], '4d6b70', 18, 'mirror')); s.add('court', staves.at(7.75, 0, 4.5))
    s.add('court', k.lathe([(.07, 0), (.135, .035), (.145, .05), (.125, .05), (.06, .018), (0, .018)], '8f9a8e', 15, 'clay').at(2.72, .0, 3.72), k.lathe([(.105, .035), (.05, .07), (0, .08)], 'f6f2ea', 12, 'paint').at(2.72, 0, 3.72))
    weave = k.lathe([(.16, 0), (.21, .08), (.225, .17), (.235, .185), (.21, .185), (.19, .06), (0, .05)], 'b08a5a', 18, 'straw'); s.add('court', k.join(weave, k.tube([(-.22, .17, 0), (-.13, .42, 0), (.13, .42, 0), (.22, .17, 0)], .014, .014, '9a7648', 6, 'straw'), k.box(.26, .05, .24, 'c9574c', 'cloth', .02, 2).at(0, .15, 0, 20)).at(2.48, 0, 4.12, -20))

    # ---------------------------------------------------------------- the wall he scratched: one stroke a day, five and five; a cold fire mouth in it
    def wall(x0, x1, z, rows, part='court'):
        for j in range(rows):
            x = x0 + (.18 if j % 2 else 0)
            while x < x1 - .1:
                if j < rows - 1 or r.random() < .55:
                    s.add(part, k.box(.43, .185, .26, mix(BRICK, LIGHT, R(0, .45)), 'clay', .022, 2, jitter=.006, rng=r).at(x + .22, j * .19, z + R(-.008, .008)))
                x += .445
    wall(5.35, 8.7, 5.05, 7); wall(-8.0, -4.5, 5.08, 7); wall(-.75, 1.75, 5.12, 4); wall(11.2, 15, 4.95, 6); wall(-15, -10.6, 4.95, 6)
    for x0, x1, z, top in ((5.5, 8.5, 4.90, 1.05), (-7.85, -4.65, 4.93, 1.05), (-.6, 1.6, 4.97, .5), (11.4, 14.6, 4.80, .9), (-14.6, -10.9, 4.80, .9)):
        y = .14
        while y < top:
            x = x0 + R(0, .1)
            while x < x1 - .25:
                for i in range(4):
                    s.add('fine', k.box(.012, .115, .008, 'f0dfcd', 'paint', 0).at(x + i * .036, y + R(-.006, .006), z, 0, 0, R(-6, 6)))
                s.add('fine', k.box(.012, .19, .008, 'f0dfcd', 'paint', 0).at(x + .125, y + .012, z - .002, 0, 0, 62)); x += R(.24, .28)
            y += .19
    for x, z, p in ((-1.9, 4.45, .55), (5.0, 4.35, .55), (-7.9, 4.3, .5), (8.6, 4.2, .5)):          # small oil lights, the only warm thing here
        s.add('court', k.lathe([(.06, 0), (.085, .03), (.07, .06), (.03, .065), (0, .05)], LIGHT, 11, 'clay').at(x, .0, z)); s.add('fire', k.flame(x, .05, z - .02, .10, .17, R(.1, .9))); s.lamp(x, .35, z - .1, p)

    # ---------------------------------------------------------------- shards, dust, old ash
    for x, z in s.spread(120, (-12, 12), (3.35, 4.9), .18):
        s.add('court', k.lathe([(1, 0), (.9, .16), (.2, .2), (0, .2)], tone(), r.choice((3, 4, 5)), 'clay', smooth=False).at(x, 0, z, R(0, 360), R(-14, 14), 0, R(.03, .09)))
    for x, z in s.spread(70, (-10, 10), (-5.6, -3.3), .3):
        s.add('court', k.lathe([(1, 0), (.9, .16), (.2, .2), (0, .2)], tone(), r.choice((3, 4, 5)), 'clay', smooth=False).at(x, 0, z, R(0, 360), R(-14, 14), 0, R(.03, .10)))
    for x, z in s.spread(9, (-9, 9), (-4.9, -3.7), 1.4):
        kind = r.choice((hand, fish, jar)); s.add('court', kind(k, r, tone(), False).at(x, .03, z, R(0, 360), 78, 0, .5))
