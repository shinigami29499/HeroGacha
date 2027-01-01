"""The pale shore of the spirit realm (chapters 81 to 84): a wide white river without birds, a landing of old planks, the flat ferry with its lamp, the post where a boy waited and the bundle beside it, a bell for the boat; on the left still pools. The pools show other lives: in one stands a low house with an open door that is nowhere on the bank."""
import math
import numpy as np
from . import things as t

WOOD, PALEW, STONE, SAND, BONE = '8b8378', 'b9b0a2', 'b4b8b4', 'd3cfc2', 'e2e0d8'
REED, DRY = '9aa893', 'e4dfc6'
POOLS = ((-4.35, 4.62, 1.75, .66), (-7.9, 4.95, 1.35, .62), (-2.0, 5.55, .95, .50))


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix; s.water = W = -.16

    def height(x, z):          # a flat bank; on the left it reaches further out, with the pools in it; the river is deep, so that it mirrors
        shore = 4.55 + 2.3 / (1 + np.exp((x + 1.0) * 2.2)) + .16 * np.sin(x * 1.1) + .07 * np.sin(x * 2.7 + 1); d = np.clip((z - shore) / .9, 0, None); y = -.30 * np.minimum(d, 1) - 14 * np.clip(d - .75, 0, 1) ** 1.3
        for a, c, b, e in POOLS:
            q = np.clip(1.12 - np.sqrt(((x - a) / b) ** 2 + ((z - c) / e) ** 2), 0, 1); y = np.minimum(y, -.16 * np.clip(q / .12, 0, 1) - 16 * np.clip(q - .13, 0, 1) ** 1.1)
        return y + .05 * np.sin(x * 1.1) * np.sin(z * .9 + 1) * np.clip((-z - 3.3) / 1.2, 0, 1)
    s.height = height; H = lambda x, z: float(height(np.float64(x), np.float64(z)))
    s.add('water', k.sheet(lambda u, v: ((u - .5) * 80, W + 0 * u, 3.6 + v * 46), 8, 8, (*k.hexa('cfdad8')[:3], .62), 'paint', wide=80, high=46, sway=0.))

    # ---------------------------------------------------------------- the landing: old planks out over the water, posts with rope, the bell
    x0, x1 = 1.75, 3.25; n = 29
    for i in range(n):
        z = 3.52 + i * .158; s.wet(k.box(x1 - x0 + R(-.05, .12), .045, .146, mix(WOOD, PALEW, R(.1, 1)), 'wood', .008, along=0, jitter=.006, rng=r).at((x0 + x1) / 2 + R(-.03, .03), .10 + R(-.006, .006), z, R(-1.2, 1.2)), split=0) if z > 4.4 else s.add('court', k.box(x1 - x0 + R(-.05, .12), .045, .146, mix(WOOD, PALEW, R(.1, 1)), 'wood', .008, along=0, jitter=.006, rng=r).at((x0 + x1) / 2 + R(-.03, .03), .10 + R(-.006, .006), z, R(-1.2, 1.2)))
    for x in (x0 + .15, x1 - .15):
        s.wet(k.box(.10, .11, 4.5, WOOD, 'wood', .012, along=2).at(x, -.01, 5.75), split=0)
    def post(x, z, h, g=.07):
        p = k.join(k.lathe([(g, -1.2), (g * .96, h - .03), (g * .7, h), (0, h + .004)], mix(WOOD, PALEW, R(0, .7)), 10, 'wood'), *(k.lathe([(g * 1.04, y), (g * 1.32, y + .012), (g * 1.32, y + .024), (g * 1.04, y + .036)], 'd6ccb0', 10, 'straw') for y in (h - .20, h - .165, h - .13))); s.wet(p.at(x, 0, z, 0, R(-2, 2), R(-2, 2)), split=0)
    posts = [(x0 - .06, 4.35, .55), (x1 + .08, 4.35, .55), (x0 - .06, 5.9, .62), (x1 + .08, 5.75, .6), (x0 - .06, 7.45, .60), (x1 + .08, 7.95, .95)]
    for q in posts:
        post(*q)
    for a, b in ((0, 2), (2, 4), (1, 3)):
        (xa, za, ha), (xb, zb, hb) = posts[a], posts[b]; s.wet(k.tube([(xa, ha - .15, za), (xa * .7 + xb * .3, ha - .33, za * .7 + zb * .3), (xa * .3 + xb * .7, hb - .34, za * .3 + zb * .7), (xb, hb - .15, zb)], .014, .014, 'd0c6ab', 5, 'straw'), split=0)
    # the post at the end of the planks is broad enough to sit on; his bundle stands beside it
    s.wet(k.lathe([(.16, -1.2), (.155, .42), (.14, .455), (0, .46)], PALEW, 13, 'wood').at(2.0, 0, 7.75), split=0)
    bundle = k.join(k.lathe([(0, 0), (.13, .02), (.17, .09), (.14, .17), (.05, .22), (.035, .25), (0, .25)], 'b98a72', 13, 'cloth'), k.tube([(-.02, .23, 0), (-.13, .31, .01), (-.15, .25, -.02)], .022, .010, 'b98a72', 6, 'cloth'), k.tube([(.02, .23, 0), (.11, .32, -.01), (.16, .27, -.03)], .022, .010, 'c79c80', 6, 'cloth')); s.wet(bundle.at(2.42, .145, 7.3, 25, big=1.1), split=0)
    bell = k.join(k.beam((-.34, -.2, 0), (-.30, 1.22, 0), .07, .07, WOOD), k.beam((.34, -.2, 0), (.30, 1.22, 0), .07, .07, WOOD), k.beam((-.46, 1.16, 0), (.46, 1.20, 0), .08, .075, PALEW), k.lathe([(.145, .74), (.135, .76), (.105, .86), (.095, .97), (.06, 1.03), (.02, 1.05), (.02, 1.14), (0, 1.14)], '8fa39c', 16, 'metal'), k.lathe([(.148, .745), (.155, .755), (.142, .775)], 'c6d3cb', 16, 'metal'), k.tube([(0, .80, 0), (0, .62, -.02), (.02, .42, -.03)], .010, .012, 'd6ccb0', 5, 'straw'))
    s.add('court', bell.at(.95, 0, 3.98, 8))

    # ---------------------------------------------------------------- the ferry: flat, wide, a lamp on its bow, the pole laid across
    def hull(u, v):
        b = u * 2 - 1; w = .62 * (1 - .22 * np.abs(b) ** 3); side = np.abs(v * 2 - 1); return b * 1.75, .02 + .24 * np.clip((side - .72) / .28, 0, 1) + .20 * np.abs(b) ** 4, (v * 2 - 1) * w
    lamp = k.lathe([(.055, 0), (.085, .05), (.08, .15), (.05, .19)], 'fff0cf', 10, 'paint'); lamp.c[:, 3] = 0
    boat = k.join(k.sheet(hull, 26, 14, mix(WOOD, PALEW, .6), 'wood', False, 3.5, 1.3), k.sheet(lambda u, v: tuple(np.asarray(q) * (1, 1, 1.05)[i] - (0, .05, 0)[i] for i, q in enumerate(hull(u, v))), 26, 14, WOOD, 'wood', True, 3.5, 1.3),
                  *(k.box(.20, .035, 1.12, mix(WOOD, PALEW, R(.3, 1)), 'wood', .01, along=2).at(x, .17, 0) for x in (-.95, -.1, .8)), *(k.tube([(-1.75, .44, g * .48), (-.9, .285, g * .60), (0, .265, g * .635), (.9, .285, g * .60), (1.75, .44, g * .48)], .028, .028, PALEW, 7) for g in (-1, 1)),
                  k.tube([(-1.6, .33, .30), (.2, .32, -.12), (2.1, .42, -.42)], .020, .018, 'cfc4ac', 7), k.tube([(-1.62, .30, 0), (-1.70, .80, 0), (-1.60, 1.10, 0), (-1.38, 1.12, 0)], .030, .020, WOOD, 8), lamp.at(-1.38, .82, 0), k.lathe([(.10, 1.0), (.07, 1.05), (.02, 1.09), (0, 1.12)], '7f8f8b', 10, 'metal').at(-1.38, 0, 0), k.lathe([(.07, .79), (.07, .82), (0, .825)], '7f8f8b', 10, 'metal').at(-1.38, 0, 0))
    s.wet(boat.at(5.25, W - .02, 6.5, 9)); s.lamp(3.75, .75, 6.2, .55)
    s.wet(k.tube([(x1 + .08, .52, 5.75), (3.55, .22, 5.95), (3.75, .22, 6.25)], .014, .014, 'd6ccb0', 5, 'straw'), split=0)

    # ---------------------------------------------------------------- the camp: a small fire ring, a log to sit on, a boot that wants mending
    fx, fz = -1.15, 3.95
    for i in range(9):
        a = i * math.tau / 9; s.add('court', k.rock(R(.07, .10), STONE, r, .8, 7, 1).at(fx + math.cos(a) * .27, .03, fz + math.sin(a) * .25, R(0, 360)))
    for i in range(5):
        a = i * 1.26 + .3; s.add('court', k.tube([(fx + math.cos(a) * .19, .02, fz + math.sin(a) * .18), (fx + math.cos(a) * .02, .13, fz + math.sin(a) * .02)], .024, .020, '4d3a33', 6, 'char'))
    s.add('fire', k.flame(fx - .02, .03, fz - .08, .26, .32, .4), k.flame(fx + .07, .03, fz - .05, .18, .24, .8)); s.lamp(fx, .35, fz - .1, .55)
    s.add('court', k.lathe([(.13, -.62), (.135, .6), (.10, .62), (0, .62)], 'b3a796', 12, 'wood').at(0, 0, 0, 0, 0, 90).at(-2.15, .11, 4.22, 24)); boot = k.join(k.lathe([(.055, .05), (.05, .14), (.06, .24), (.05, .24), (.04, .10), (0, .10)], '8a5b46', 11, 'cloth'), k.box(.10, .075, .22, '8a5b46', 'cloth', .03, 2).at(0, 0, -.06), k.box(.105, .018, .23, '4a3a34', 'wood', .006).at(0, -.01, -.06)); s.add('court', boot.at(-1.72, 0, 3.72, 38))

    # ---------------------------------------------------------------- only in the pools: a low house with an open door, its light on the step; pale trees in leaf
    def image(*shapes):
        for q in shapes:
            s.add('mirror', q.mirrored(W - .015))
    door = k.box(.56, 1.05, .04, 'ffc25e', 'paint', 0); door.c[:, 3] = 0; pane = k.box(.34, .34, .04, 'ffe3ae', 'window', 0)
    house = k.join(k.box(3.0, 1.55, 1.8, 'cdbda4', 'clay', .03, 2), *(k.box(.10, 1.55, .08, '6f5b4a', 'wood', .01).at(x, 0, -.92) for x in (-1.48, -.45, .25, 1.48)), k.box(3.04, .10, .08, '6f5b4a', 'wood', .01, along=0).at(0, 1.46, -.92), door.at(-.10, .05, -.91), pane.at(.88, .72, -.91), k.box(.9, .12, .4, STONE, 'paint', .03, 2).at(-.1, -.06, -1.1), t.roof(k, 3.0, 1.8, 1.05, .35, 'a78f63', '8a744f', .05, 'straw').at(0, 1.55, 0))
    image(house.at(-4.45, W + .02, 5.72, 6, big=.56)); s.lamp(-4.5, -.9, 5.0, .45)
    for x, z, g in ((-8.35, 5.5, .46), (-7.4, 5.6, .42), (-2.0, 6.05, .34)):
        image(k.tube([(x, 0, z), (x + .05, .8 * g, z), (x - .05, 1.6 * g, z)], .09 * g, .05 * g, '8d7a68', 8), *(k.leaves((x + a * g, b * g, z + c * g), .5 * g, 150, ('c98fa0', 'ffdbe2'), r, .07, .85, 0) for a, b, c in ((-.45, 1.5, 0), (.4, 1.6, .1), (0, 2.0, 0), (.1, 1.45, -.35))))
    sun = t.plate(k, [(math.sin(a), math.cos(a)) for a in np.linspace(0, math.tau, 40, endpoint=False)], 'fff3dc', 'paint'); sun.c[:, 3] = 0          # the low light of the evening, only as an image in the river
    for g, tone in ((1.35, 'dfe0d6'), (1.0, 'fff1d6')):
        q = t.plate(k, [(math.sin(a) * g, math.cos(a) * g) for a in np.linspace(0, math.tau, 40, endpoint=False)], tone, 'paint'); q.c[:, 3] = 0; s.add('mirror', q.at(8.3, -5.8 - g * .2, 13.6 + g * .4, 0, 40, 0, .95))

    # ---------------------------------------------------------------- bare white trees on the bank and on islands in the mist
    def tree(x, y, z, h, water=False, lean=0.):
        P = []
        def grow(p, way, l, g, d):
            q = p + way * l * .5 + np.array([R(-.06, .06), 0, R(-.05, .05)]) * l; e = p + way * l + np.array([R(-.1, .1), 0, R(-.08, .08)]) * l; P.append(k.tube([p, q, e], g, g * .62, mix(BONE, 'bdbab4', R(0, .7)), 8 if d < 1 else 5, 'wood', steps=2 if d else 3))
            if d < 4:
                for i in range(3 if d < 2 else 2):
                    a = R(0, 6.28); w = k.unit(way * R(.75, 1.05) + np.array([math.cos(a), R(-.15, .35), math.sin(a)]) * R(.55, .85)); grow(p + (e - p) * (1 - .22 * i), w, l * R(.60, .76), g * .58, d + 1)
        grow(np.array([x, y - .1, z]), k.unit([lean, 1, -.05]), h * .36, h * .040, 0); q = k.join(*P, *(k.tube([(x, y + .22, z), (x + math.cos(a) * .16 * h * .5, y + .02, z + math.sin(a) * .15 * h * .5), (x + math.cos(a) * .32 * h * .5, y - .10, z + math.sin(a) * .28 * h * .5)], h * .030, .012, BONE, 6) for a in (.5, 2.0, 3.6, 5.1)))
        s.wet(q, split=0) if water else s.add('court', q)
    tree(-6.15, 0, 5.0, 2.9, False, .18); tree(8.6, W + .1, 5.05, 2.6, True, -.22); tree(-10.6, 0, 4.9, 3.1, False, .1); tree(12.4, W + .1, 5.3, 2.9, True)
    for x, z, g, h in ((-3.2, 9.6, 1.3, 3.0), (.4, 11.8, 1.5, 3.4), (7.4, 10.4, 1.3, 3.1), (-7.6, 10.8, 1.5, 3.3), (12.6, 10.2, 1.6, 3.4), (-12.8, 10.0, 1.6, 3.4), (4.0, 14.2, 1.7, 3.8), (-5.0, 15.0, 1.9, 4.0), (10.2, 15.2, 1.9, 4.0)):
        m = k.lathe([(1, -.3), (.96, .02), (.72, .16), (.38, .25), (0, .28)], mix(SAND, 'aab2ae', R(.2, .8)), 18, 'paint').at(0, 0, 0, R(0, 360), big=g, squash=.9); m.p[:, 2] *= .55; s.wet(m.at(x, W, z), split=0); tree(x + R(-.3, .3), W + .22 * g, z, h, True, R(-.15, .15))

    # ---------------------------------------------------------------- mist: soft banks that lie on the far water
    puffs = [(R(-32, 32), R(15.5, 19) + i * .09, R(2.2, 4.2)) for i in range(230)]
    for x, z, w in puffs:
        h = w * R(.22, .40) + .06; q = k.lathe([(1, -.10), (.93, .22), (.78, .52), (.52, .80), (.24, .96), (0, 1)], 'f6f4ec', 15, 'paint').shaded((.80, .86, .86), (1, 1, 1), 0, .9); q.p *= [w * 1.5, h, w * .62]; q.n = k.unit(q.n / [w * 1.5, h, w * .62]); q.c[:, 3] = .62; s.add('back', q.at(x, W, z))

    # ---------------------------------------------------------------- smooth stones, towers of pebbles, reeds, shells of old leaves
    def pebble(g, tone):
        q = k.lathe([(.9, -.2), (1, .05), (.80, .34), (.42, .48), (0, .52)], tone, 10, 'paint').at(big=g, squash=.62); q.p[:, 2] *= R(.68, .9); q.p[:, 0] *= R(.95, 1.25); return q
    rim = [(a + math.cos(w) * b * 1.04, c + math.sin(w) * e * 1.06) for a, c, b, e in POOLS for w in np.arange(0, 6.28, .155 / b ** .9) + R(0, 1)]
    for x, z in rim:
        if z < 6.4:
            s.add('court', pebble(R(.06, .15), mix(STONE, 'dfe0da', R(0, 1))).at(x + R(-.06, .06), H(x, z) * .0 + R(-.03, .01), z + R(-.05, .05), R(0, 360)))
    pool = lambda x, z: all(((x - a) / (b * 1.15)) ** 2 + ((z - c) / (e * 1.2)) ** 2 > 1 for a, c, b, e in POOLS)
    for x, z in s.spread(120, (-13, 13), (3.5, 5.4), .22, lambda x, z: pool(x, z) and H(x, z) > -.34 and not (1.5 < x < 3.5) and (x - fx) ** 2 + (z - fz) ** 2 > .4):
        s.add('court', pebble(R(.04, .13) if r.random() < .85 else R(.18, .30), mix(STONE, 'e6e5df', R(0, 1))).at(x, H(x, z) + .0, z, R(0, 360)))
    for x, z, n_ in ((-2.95, 3.72, 5), (-6.15, 3.85, 4), (4.25, 3.9, 5), (6.6, 3.8, 4), (-9.6, 3.9, 5)):
        y = 0
        for i in range(n_):
            g = .17 * (1 - i * .16); s.add('court', pebble(g, mix(STONE, 'eceae4', R(0, 1))).at(x + R(-.015, .015), y + g * .30, z, R(0, 360), 0, R(-4, 4))); y += g * .60
    for x, z in s.spread(64, (-13, 13), (4.0, 6.9), .28, lambda x, z: pool(x, z) and -.5 < H(x, z) < -.02 and not (1.3 < x < 3.7)) + [(x, z) for x, z in rim[::4] if z > 4.9]:
        s.add('fine', k.blades(r.randint(6, 11), .10, R(.34, .70), (REED, DRY), r, .016, .32, .9, .5).at(x, max(H(x, z), W - .1), z))
        if r.random() < .5:
            h = R(.55, .85); s.add('fine', k.tube([(x, W, z), (x + .03, h * .6, z), (x + R(-.05, .08), h, z)], .008, .006, DRY, 4, 'leaf'), k.lathe([(.006, 0), (.022, .03), (.022, .12), (.006, .15)], 'a89a84', 7, 'straw').at(x + .02, h - .08, z))
    for x, z in s.spread(60, (-11, 11), (3.5, 5.2), .25, lambda x, z: pool(x, z) and H(x, z) > -.05 and not (1.5 < x < 3.5)):
        s.add('fine', k.blades(r.randint(4, 7), .07, R(.08, .17), (REED, DRY), r, .016).at(x, 0, z))
    for x, z in s.spread(60, (-10, 10), (-6, -3.3), .25):
        s.add('fine', k.blades(r.randint(4, 6), .07, R(.07, .14), (REED, DRY), r, .016).at(x, H(x, z), z))
    for x, z in s.spread(40, (-10, 10), (-5.6, -3.4), .4):
        s.add('court', pebble(R(.05, .14), mix(STONE, 'e6e5df', R(0, 1))).at(x, H(x, z), z, R(0, 360)))
