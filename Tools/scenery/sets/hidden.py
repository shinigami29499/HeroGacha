"""The yard of the swordsmen in the hidden mountain village: open wooden halls under grey tiles with paper doors, a bamboo grove, practice posts wound with rope, wooden swords in their rack, a stone lantern, a spring that runs through bamboo into a basin; morning mist."""
import math
import numpy as np
from . import things as t

WOOD, PALEW, STONE, TILE, PAPER = '7a6656', 'a18c74', '98a09a', '69737a', 'efe8d2'
LEAF, FRESH, MOSS = '4f7355', 'a5c088', '6f8f5c'


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix

    def height(x, z):
        far = np.clip((z - 8) / 6, 0, 1); return .05 * np.sin(x * 1.1) * np.sin(z * .9 + 1) * np.clip((np.abs(z - .5) - 3.8) / 1.2, 0, 1) + far * far * .9
    s.height = height; H = lambda x, z: float(height(np.float64(x), np.float64(z)))

    # ---------------------------------------------------------------- the halls: a veranda one step high, posts, paper doors, tiles
    def hall(x, z, yaw, w, d, lit, h=2.1, part='back'):
        P = []; A = P.append; f = .42
        for sx in np.linspace(-w / 2 + .15, w / 2 - .15, max(3, round(w / 1.3))):
            for sz in (-d / 2 + .12, d / 2 - .12):
                A(k.rock(.17, STONE, r, .8, 6, 1).at(sx, .05, sz)); A(k.box(.13, f + h, .13, mix(WOOD, '4b3f38', R(0, .4)), 'wood', .015).at(sx, .05, sz))
        n = round(w / .20)
        for i in range(n):          # the floor, board by board, running towards us
            A(k.box(w / n - .008, .05, d, mix(PALEW, WOOD, R(0, .8)), 'wood', .008, along=2).at(-w / 2 + (i + .5) * w / n, f - .05, 0))
        A(k.box(w + .06, .13, .07, WOOD, 'wood', .015, along=0).at(0, f - .15, -d / 2 - .01)); A(k.box(w, h, .06, PAPER, 'clay', 0).at(0, f, d * .5 - .2)); back = -d / 2 + 1.0; m = round(w / .85)
        for i in range(m):          # the paper doors stand a step behind the edge
            q = w / m; u = -w / 2 + (i + .5) * q; on = lit and i % 3 != 1; A(k.box(q - .04, h - .35, .02, 'ffe2ae' if on else PAPER, 'window' if on else 'paint', 0).at(u, f + .05, back)); A(k.box(q, .34, .05, WOOD, 'wood', .008).at(u, f, back - .015))
            for v in (-.5, 0, .5):
                A(k.box(.035 if v else .02, h - .3, .045, '5a4a40', 'wood', .004).at(u + v * (q - .035), f, back - .02))
            for y in np.linspace(.55, h - .35, 4):
                A(k.box(q, .02, .04, '5a4a40', 'wood', 0).at(u, f + y, back - .02))
        A(k.box(w + .1, .16, .14, WOOD, 'wood', .02, along=0).at(0, f + h - .1, -d / 2 + .12)); A(t.roof(k, w, d, d * .42, .55, TILE, '525b62', .22).at(0, f + h + .05, 0))
        A(k.box(1.1, .20, .42, STONE, 'paint', .05, 2, jitter=.01, rng=r).at(w * .06, -.02, -d / 2 - .36))
        s.add(part, k.join(*P).at(x, H(x, z), z, yaw))
    hall(-4.1, 6.55, 4, 5.4, 2.9, True); hall(4.9, 7.0, -5, 5.0, 3.0, False); hall(-10.9, 7.4, 13, 4.6, 2.8, False); hall(11.2, 7.8, -14, 4.6, 2.8, True); hall(.6, 12.6, 0, 5.4, 3, False); hall(-7.5, 13.4, 8, 5, 3, True); hall(8.2, 13.8, -8, 5, 3, False)
    s.lamp(-4.6, 1.2, 5.0, .55); s.lamp(10.4, 1.3, 6.0, .5)

    # ---------------------------------------------------------------- the rack with wooden swords, practice posts wound with rope, a drum
    P = [k.beam((-.8, 0, 0), (-.8, .98, 0), .08, .08, WOOD), k.beam((.8, 0, 0), (.8, .98, 0), .08, .08, WOOD), k.beam((-.8, .03, -.24), (-.8, .03, .24), .09, .06, WOOD), k.beam((.8, .03, -.24), (.8, .03, .24), .09, .06, WOOD)]
    for y in (.30, .52, .74, .92):
        for g in (-1, 1):
            P.append(k.beam((g * .72, y - .05, 0), (g * .72, y - .035, -.13), .04, .035, WOOD))
        a = R(-.05, .05); P += [k.tube([(-.92 + a, y + .035, -.10), (-.2 + a, y + .005, -.10), (.45 + a, y, -.10), (.98 + a, y + .03, -.10)], .021, .017, mix('b98f63', '8a6748', R(0, 1)), 7), k.lathe([(.035, -.008), (.035, .008)], '4a3c36', 10, 'wood').at(-.52 + a, y + .018, -.10, 0, 0, 90)]
    s.add('court', k.join(*P).at(-1.05, 0, 4.35, -3))
    def post(h, x, z, lean=0):
        P = [k.lathe([(.115, -.1), (.11, h - .03), (.095, h), (0, h + .004)], mix(WOOD, PALEW, R(0, .8)), 12, 'wood')]
        for y in np.arange(h * .48, h * .82, .032):
            P.append(k.lathe([(.112, y), (.130, y + .008), (.130, y + .022), (.112, y + .031)], mix('c9b083', 'a58a60', R(0, 1)), 12, 'straw'))
        for y, a in ((h * .40, 30), (h * .66, -20), (h * .9, 10)):
            P.append(k.box(.30, .05, .05, '5b4a40', 'wood', .01).at(math.sin(math.radians(a)) * .02, y, -.115, a, 0, R(-12, 12)) if False else k.box(.12, .012, .01, '463a34', 'paint', 0).at(math.sin(math.radians(a)) * .113, y, -math.cos(math.radians(a)) * .113, -a, 0, R(-25, 25)))
        s.add('court', k.join(*P).at(x, 0, z, R(0, 30), 0, lean), k.lathe([(.30, -.02), (.24, .02), (.12, .035)], '8f846c', 14, 'paint').at(x, 0, z))
    for x, z, h, l in ((2.0, 4.15, 1.15, 2), (2.85, 4.45, 1.35, -2), (3.75, 4.10, 1.0, 3), (-7.0, 4.2, 1.2, -3), (-7.8, 4.5, 1.05, 2), (8.0, 4.4, 1.3, 2)):
        post(h, x, z, l)
    drum = k.join(k.lathe([(.27, 0), (.33, .16), (.34, .26), (.33, .36), (.27, .52)], '8c3f35', 20, 'wood'), k.lathe([(.265, .521), (.20, .53), (0, .532)], 'e6dcc2', 20, 'cloth'), k.lathe([(0, -.012), (.20, -.01), (.265, 0)], 'e6dcc2', 20, 'cloth'), *(k.lathe([(.016, 0), (0, .016)], '4a4038', 5, 'metal').at(math.cos(a) * .285, .49, math.sin(a) * .285, -math.degrees(a), 0, -80) for a in np.arange(20) * math.tau / 20))
    s.add('court', drum.at(-2.75, .62, 4.0, 8, 78), *(k.beam((-2.75 + g * .30, 0, 4.25 + d), (-2.75 + g * .22, .52, 4.25 + d * .4), .06, .06, WOOD) for g in (-1, 1) for d in (-.28, .28)), k.beam((-3.1, .42, 4.25), (-2.4, .42, 4.25), .07, .06, WOOD))

    # ---------------------------------------------------------------- stone lantern, spring and basin, stepping stones
    def light(x, z, big=1.):
        glow = k.box(.20, .20, .20, 'ffe0a0', 'paint', 0); glow.c[:, 3] = 0
        s.add('court', k.join(k.lathe([(.26, 0), (.24, .09), (.15, .13), (.10, .18), (.095, .52), (.14, .58), (.22, .63), (.22, .70)], STONE, 8, 'moss', smooth=False), glow.at(0, .71, 0), *(k.box(.055, .22, .055, STONE, 'moss', .01).at(a * .11, .70, b * .11) for a in (-1, 1) for b in (-1, 1)), k.lathe([(.36, .90), (.35, .94), (.20, 1.03), (.09, 1.10)], STONE, 6, 'moss', smooth=False), k.lathe([(.05, 1.08), (.085, 1.15), (.05, 1.22), (0, 1.27)], STONE, 10, 'moss')).at(x, H(x, z), z, 12, big=big)); s.lamp(x, .8 * big, z - .1, .5)
    light(6.35, 4.45); light(-5.75, 4.3, .92)
    bx, bz = .95, 4.55; s.add('court', k.join(k.lathe([(.30, 0), (.36, .10), (.37, .30), (.34, .36), (.27, .36), (.24, .26), (0, .24)], STONE, 11, 'moss', smooth=False)).at(bx, 0, bz)); s.add('water', k.lathe([(.255, 0), (0, .001)], (*k.hexa('5f8f88')[:3], .75), 14, 'paint').at(bx, .315, bz))
    s.add('court', k.tube([(bx + .55, -.05, bz + .30), (bx + .55, .78, bz + .30)], .045, .045, '7f9a5a', 9, 'paint'), k.tube([(bx + .62, .74, bz + .34), (bx + .08, .60, bz + .02)], .032, .030, '93ab66', 9, 'paint'), k.tube([(bx + .30, .30, bz - .32), (bx - .15, .40, bz - .28)], .010, .010, 'a98b62', 5), k.lathe([(.05, 0), (.055, .07), (.047, .07), (.04, .01), (0, .01)], 'a98b62', 9, 'wood').at(bx - .20, .38, bz - .27))
    fall = k.tube([(bx + .10, .595, bz + .03), (bx + .05, .50, bz), (bx + .03, .32, bz)], .010, .013, 'dff2ee', 6, 'paint'); fall.c[:, 3] = 0; s.add('fine', fall.tinted(.6))
    for x, z, g in ((-3.9, 3.55, .30), (-3.75, 4.15, .26), (4.6, 3.6, .32), (4.75, 4.25, .28), (4.8, 4.85, .30), (.1, 3.75, .22), (1.0, 3.8, .28)):
        s.add('court', k.lathe([(g, 0), (g * .97, .035), (g * .86, .05), (0, .055)], mix(STONE, 'c2c6ba', R(0, .6)), 9, 'paint', smooth=False).at(x, 0, z, R(0, 360), squash=1))

    # ---------------------------------------------------------------- bamboo: stems with rings, leaves in sprays; a low fence of split bamboo
    def bamboo(x, z, h, part='back'):
        y = H(x, z); lx, lz = R(-.35, .35), R(-.2, .3); f = lambda u: (x + lx * u * u, y + h * u, z + lz * u * u); g = R(.038, .06); tone = mix('6f9155', 'a9bb74', R(0, 1)); s.add(part, k.tube([f(u) for u in (-.02, .35, .7, 1)], g, g * .45, tone, 6 if z < 8 else 5, 'paint', steps=2))
        for i in range(1, int(h / .38) if z < 8 else 1):
            u = i * .38 / h; q = f(u); w = g * (1 - .5 * u) * 1.18; s.add(part, k.lathe([(w * .9, -.012), (w, 0), (w * .9, .012)], mix(tone, 'e6e6c0', .5), 6, 'paint').at(*q))
        P, T, C, N, S = [], [], [], [], []
        for _ in range(26):
            u = R(.28, 1.0); q = np.array(f(u)) + np.array([R(-.42, .42), R(-.06, .16), R(-.32, .32)]) * (1.1 - .4 * u); a = R(0, 6.28)
            for j in range(4):
                b = a + (j - 1.5) * .45; l = R(.17, .30); way = np.array([math.cos(b), -.55, math.sin(b)]); way /= np.linalg.norm(way); side = np.cross(way, [0, 1, 0]); side /= np.linalg.norm(side); i = len(P); c = mix(LEAF, FRESH, np.clip(u * .6 + R(0, .4), 0, 1))
                P += [q, q + way * l * .4 + side * .020, q + way * l, q + way * l * .4 - side * .020]; C += [c * [.85, .85, .85, 1], c, c, c]; N += [k.unit(np.array([way[0] * .4, 1, way[2] * .4 - .2]))] * 4; T += [(i, i + 1, i + 2), (i, i + 2, i + 3)]; S += [.25 * u, .3 * u, .5 * u, .3 * u]
        s.add('fine', k.Shape(P, T, N, None, np.clip(np.array(C), 0, 1), None, 'leaf', np.array(S)))
    for x0, x1, z0, z1, n in ((-.9, 1.9, 5.5, 7.6, 15), (-8.6, -7.0, 5.2, 7.6, 11), (7.8, 8.9, 5.4, 7.6, 9), (-14, -12.6, 4.8, 7, 9), (13, 14.5, 5, 7, 8), (-3, 3.5, 9.3, 10.8, 14), (-13, -10, 10, 13, 10), (10, 14, 10.5, 13, 10)):
        for x, z in s.spread(n, (x0, x1), (z0, z1), .24):
            bamboo(x, z, R(2.6, 4.2))
    def fence(x0, x1, z):
        n = int((x1 - x0) / .115); s.add('court', *(k.tube([(x0 + i * .115, -.03, z), (x0 + i * .115 + R(-.012, .012), R(.58, .66), z)], .030, .028, mix('b0a272', '8b9a62', R(0, 1)), 6, 'paint', steps=1) for i in range(n + 1)))
        for y in (.18, .46):
            s.add('court', k.tube([(x0 - .05, y, z - .045), (x1 + .05, y, z - .045)], .024, .024, '9a8a5e', 6, 'paint', steps=1))
        for x in np.arange(x0 + .2, x1, .69):
            s.add('court', *(k.box(.045, .06, .085, '3d352f', 'cloth', .008, foot=False).at(x, y, z - .035) for y in (.18, .46)))
    fence(-.55, .35, 5.0); fence(1.6, 2.0, 5.05); fence(-8.9, -6.9, 4.95); fence(7.4, 8.8, 5.0); fence(-14.5, -13, 4.7); fence(13.4, 15, 4.8)

    # ---------------------------------------------------------------- mossy boulders, a bent pine, ferns, fallen leaves
    for x, z, g in ((-6.45, 4.75, .42), (-6.95, 5.1, .30), (7.0, 4.9, .40), (1.75, 5.35, .34), (-9.7, 4.6, .5), (9.7, 4.7, .46), (12.4, 4.6, .5), (-12.4, 4.5, .42)):
        s.add('court', k.rock(g, STONE, r, .75, 10, 2).at(x, H(x, z) + g * .1, z, R(0, 360))); s.parts['court'][-1].look[:] = k.LOOK['moss']
    for x, z, g in ((9.0, 4.55, 1), (-9.05, 4.5, -1)):
        q = [(x, -.1, z), (x + g * .15, .35, z), (x - g * .12, .75, z - .05), (x - g * .55, 1.0, z - .1), (x - g * .95, 1.02, z - .15)]; s.add('court', k.tube(q, .10, .035, '66503f', 9, rough=.12, rng=r))
        for a, b, w in ((-.95, 1.10, .30), (-.5, 1.18, .34), (-.1, 1.02, .28), (.25, .72, .24)):
            s.add('fine', k.leaves((x + g * a, b, z - .08), w, 170, ('2f5348', '6f9a72'), r, .05, .42, .06, long=2.6))
    for x, z in s.spread(120, (-12, 12), (4.0, 5.5), .16, lambda x, z: min(abs(x - a) for a in (-3.8, 4.7, -1.0, 2, 2.85)) > .4 or z > 4.8):
        s.add('fine', k.blades(r.randint(5, 9), .09, R(.10, .24), (LEAF, FRESH), r, .02).at(x, H(x, z), z))
    for x, z in s.spread(80, (-10, 10), (-6, -3.25), .2):
        s.add('fine', k.blades(r.randint(4, 7), .08, R(.07, .14), (MOSS, FRESH), r, .02).at(x, H(x, z), z))
    for x, z in s.spread(150, (-10, 10), (-5.5, 4.6), .12, lambda x, z: z > 2.9 or z < -2.9):
        s.add('fine', t.plate(k, [(-.5, 0), (-.1, .10), (.5, 0), (-.1, -.10)], r.choice(('c3c27f', '9fb173', 'd8cfa0')), 'leaf').at(0, 0, 0, 0, 90, 0, R(.09, .15)).at(x, H(x, z) + .008, z, R(0, 360), R(-5, 5)))
