"""Lin's village on the border, the night of the flame (chapter 1): her family's house has burned down to its posts, the neighbours' houses are dark, her father's wood axe stands in the block."""
import math
import numpy as np

STONE, CLAY, STRAW, OLD, CHAR = '77737b', 'b9a68d', 'a98f58', '6d5140', '2a2226'
GRASS, FRESH = '39493a', '6d8050'


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix

    def height(x, z):
        far = np.clip((z - 4.2) / 6, 0, 1); near = np.clip((-3.3 - z) / 2, 0, 1)
        wave = .10 * np.sin(x * .9 + 1) * np.sin(z * .8) + .05 * np.sin(x * 2.3 + z * 1.7)
        return wave * np.clip((np.abs(z - .5) - 3.7) / 1.4, 0, 1) + far * far * .55 - near * .06
    s.height = height; H = lambda x, z: float(height(np.float64(x), np.float64(z)))

    def stones(n, x, z, size, part='court', tone=STONE):
        for a, b in s.spread(n, x, z, .25):
            g = R(*size); s.add(part, k.rock(g, mix(tone, '4d4a57', R(0, .7)), r, R(.55, .8)).at(a, H(a, b) - g * .12, b, R(0, 360)))

    def timber(a, b, w, tone=OLD, part='court', look='wood'):
        s.add(part, k.beam(a, b, w, w * R(.85, 1.1), mix(tone, '000000', R(0, .22)), look, .015, r))

    # ---------------------------------------------------------------- her house, burned down: seen from above into its rooms
    cx, cz, w, d = -2.6, 6.1, 4.6, 3.0
    for side in range(4):          # the foot of the walls, stone by stone, broken away towards us
        long = w if side < 2 else d; n = int(long / .42)
        for i in range(n):
            u = (i + .5) / n - .5; x, z = (cx + u * w, cz + (d / 2 if side == 1 else -d / 2)) if side < 2 else (cx + (w / 2 if side == 3 else -w / 2), cz + u * d)
            if side == 0 and .02 < u < .30:          # the door
                continue
            for row in range(3 if side == 1 else 1 + (abs(u) > .3) + (r.random() < .35)):
                s.add('court' if side == 0 else 'back', k.box(long / n * R(.92, 1.02), .19, R(.30, .36), mix(STONE, '3c3742', R(.1, .75)), 'paint', .035, 2, jitter=.012, rng=r).at(x + R(-.02, .02), H(x, z) - .05 + row * .185, z + R(-.02, .02), (0 if side < 2 else 90) + R(-4, 4)))
    s.add('back', k.box(w - .3, .05, d - .3, '1d181c', 'char', 0).at(cx, H(cx, cz) + .02, cz))
    for x, z, h, lean in ((-4.75, 4.75, 1.25, 5), (-3.1, 4.65, .7, -9), (-.45, 4.7, 1.7, -3), (-4.8, 7.4, 2.2, 4), (-2.6, 7.5, 2.4, -5), (-.4, 7.45, 2.0, 6), (-4.85, 6.1, .9, 12)):
        q = k.turn(0, R(-5, 5), lean) @ np.array([0, h, 0]); y = H(x, z); timber((x, y, z), (x + q[0], y + q[1], z + q[2]), .17, CHAR, 'back', 'char')
        s.add('back', k.lathe([(.085, 0), (.05, .07), (0, .16)], 'ff7a2a', 5).at(x + q[0], y + q[1] - .02, z + q[2]).tinted(.9))
    for a, b in (((-4.7, 1.0, 4.9), (-2.1, .15, 6.3)), ((-.5, 1.35, 4.8), (-3.0, .2, 5.5)), ((-4.6, 1.7, 7.3), (-1.4, .12, 5.6)), ((-2.5, 1.9, 7.4), (-2.0, .1, 5.0)), ((-.4, 1.6, 7.3), (-1.9, .15, 6.0)), ((-3.6, .12, 5.2), (-3.9, .5, 7.2)), ((-1.4, .10, 4.9), (-.9, .35, 6.9))):
        timber(a, b, .15, CHAR, 'back', 'char')
    for x, z in s.spread(26, (cx - 2, cx + 2), (cz - 1.2, cz + 1.2), .3):
        g = R(.08, .2); s.add('back', k.box(g * R(1, 2.4), g * .6, g, mix(CHAR, '4a3b3b', R(0, .6)), 'char', .015, jitter=.02, rng=r).at(x, H(x, z) + .05, z, R(0, 360), R(-25, 25), R(-20, 20)))
    for x, z, fw, fh in ((-3.9, 5.7, .9, 1.15), (-3.3, 6.5, 1.3, 1.7), (-2.1, 5.6, 1.0, 1.2), (-1.4, 6.6, 1.2, 1.5), (-2.7, 7.1, 1.1, 1.4), (-4.4, 6.9, .8, 1.1), (-.9, 5.5, .55, .7), (-2.8, 5.0, .5, .55)):
        s.add('fire', k.flame(x, H(x, z) + .05, z, fw, fh, R(0, 1)))
    s.lamp(-3.4, .9, 5.4, 1.25); s.lamp(-1.5, .8, 5.6, 1.1)
    # the door lies on the path, one hinge still on it, and beside it the bucket that she could hardly carry
    for i in range(5):
        s.add('court', k.box(.17, .045, 1.35, mix(OLD, CHAR, R(.3, .9)), 'wood', .01, along=2).at(-1.85 + i * .175, .02 + i * .004, 3.72 + R(-.03, .03), 14, 0, 2))
    for z in (3.35, 4.05):
        s.add('court', k.box(.86, .035, .09, '3a3a44', 'metal', .01).at(-1.5, .07, z, 14))
    tub = k.join(k.lathe([(.135, 0), (.175, .32), (.155, .32), (.12, .03), (0, .03)], '8a6748', 14, 'wood'), k.lathe([(.148, .06), (.156, .06), (.160, .10), (.150, .10)], '55565f', 14, 'metal'), k.lathe([(.166, .23), (.175, .23), (.178, .27), (.168, .27)], '55565f', 14, 'metal'), k.tube([(-.17, .31, 0), (-.12, .47, .05), (.12, .47, .05), (.17, .31, 0)], .010, .010, '55565f', 5, 'metal'))
    s.add('court', tub.at(-.35, .16, 3.55, 35, 0, 82))

    # ---------------------------------------------------------------- the wood block with her father's axe
    s.add('court', k.lathe([(.30, 0), (.27, .1), (.25, .36), (.235, .38), (0, .385)], '80644a', 13, 'wood').at(1.05, 0, 3.95), k.lathe([(.24, .379), (.20, .39), (0, .39)], 'b8956a', 13, 'paint').at(1.05, 0, 3.95))
    head = k.box(.05, .13, .22, '9aa0ad', 'metal', .012, top=1).at(0, 0, 0); edge = head.p[:, 2] < 0; head.p[edge, 0] *= .15; head.p[edge, 1] = .065 + (head.p[edge, 1] - .065) * 1.55
    axe = k.join(head.at(0, -.03, 0, 0, 0, 0), k.tube([(0, .03, .07), (0, .06, .32), (0, .03, .62), (0, .06, .80)], .021, .025, 'a47d55', 6))
    s.add('court', axe.at(1.05, .42, 3.92, -118, -30, 0))
    for i in range(11):
        x, z = 1.75 + R(-.25, .75), 4.0 + R(-.4, .5); c = k.lathe([(.075, 0), (.075, .42), (0, .42)], mix('8a6a4c', '5b4336', R(0, 1)), 7, 'wood').at(0, 0, 0, 0, 90, 0); s.add('court', c.at(x, .07 + (.12 if i > 7 else 0), z, R(0, 360)))
    # the pile of split wood along the neighbour's wall comes with the house

    # ---------------------------------------------------------------- the neighbours' houses: clay between timbers under straw, one window lit
    def house(x, z, yaw, w, d, h, lit, part='back'):
        y = H(x, z) - .1; P = []; A = P.append
        A(k.box(w + .12, .34, d + .12, mix(STONE, '55525d', .4), 'paint', .05, 2)); A(k.box(w, h, d, CLAY, 'clay', .02))
        for sx in np.linspace(-w / 2, w / 2, 5):
            for sz in (-1, 1):
                A(k.box(.15, h, .1, mix(OLD, '3a2c28', R(0, .5)), 'wood', .015).at(sx, 0, sz * (d / 2 + .02)))
        for sz in (-1, 1):
            for yy in (.34, h * .55, h - .1):
                A(k.box(w + .1, .13, .11, mix(OLD, '3a2c28', R(0, .5)), 'wood', .015).at(0, yy, sz * (d / 2 + .03)))
            for sx in (-1, 1):
                A(k.beam((sx * w * .48, .45, sz * (d / 2 + .02)), (sx * w * .27, h * .55, sz * (d / 2 + .02)), .1, .08, OLD))
        for sx in (-1, 1):
            for sz in np.linspace(-d / 2, d / 2, 3):
                A(k.box(.1, h, .15, OLD, 'wood', .015).at(sx * (w / 2 + .02), 0, sz))
            A(k.Shape([(sx * w / 2, h, -d / 2), (sx * w / 2, h, d / 2), (sx * w / 2, h + d * .52, 0)], [(0, 1, 2)], [(sx, 0, 0)] * 3, None, CLAY, [(0, 0), (d, 0), (d / 2, d / 2)], 'clay'))
        A(k.box(.74, 1.25, .08, '4d3a30', 'wood', .02).at(w * .13, .3, -d / 2 - .05)); A(k.box(1.0, .16, .5, STONE, 'paint', .04, 2).at(w * .13, 0, -d / 2 - .35))
        for wx in (-w * .33, w * .38):
            on = lit and wx < 0; A(k.box(.52, .5, .06, 'ffb858' if on else '232733', 'window' if on else 'paint', 0).at(wx, h * .5, -d / 2 - .03)); A(k.box(.62, .07, .14, OLD, 'wood', .01).at(wx, h * .5 - .06, -d / 2 - .06))
            for u in (-1, 1):
                A(k.box(.27, .54, .035, '5b4a3a', 'wood', .01).at(wx + u * .42, h * .5 - .02, -d / 2 - .07, u * -14))
        over = .48; rise = d * .52 + .32
        for sz in (-1, 1):          # the straw lies in four rows, each over the one below, thick and round at the eaves
            for row in range(4):
                a, b = row / 4, (row + 1.35) / 4; f = lambda u, v, a=a, b=b, sz=sz: (lambda t: ((u - .5) * (w + .9) * (1 - .02 * t), h - .16 + rise * t + .055 * np.sin(u * 23 + row * 2) * (1 - v) + .20 * np.minimum(1, v * 7) * (1 - v * .55), sz * (d / 2 + over) * (1 - t)))(a + (np.minimum(b, 1) - a) * v)
                A(k.sheet(f, 26, 5, mix(STRAW, '6f6046', R(.1, .6)), 'straw', sz > 0, w, .9).shaded([.72] * 3, [1.08] * 3, h - .2, h + rise))
        A(k.tube([(-w / 2 - .5, h + rise + .02, 0), (0, h + rise - .04, 0), (w / 2 + .5, h + rise + .02, 0)], .19, .19, mix(STRAW, '4d4030', .3), 8, 'straw'))
        for u in np.linspace(-.45, .45, 7):
            for sz in (-1, 1):
                A(k.beam((u * w, h + rise + .16, 0), (u * w + .05, h + rise - .35, sz * .52), .05, .05, OLD))
        s.add(part, k.join(*P).at(x, y, z, yaw))
        for i in range(24):          # split wood along the wall
            q = np.array([-w * .36 + (i % 8) * .15, .07 + (i // 8) * .135, -d / 2 - .33]); q = q @ k.turn(yaw).T; s.add(part, k.lathe([(.07, -.2), (.07, .2), (0, .2)], mix('9b7a57', '5b4336', R(0, 1)), 6, 'wood').at(0, 0, 0, 0, 90).at(x + q[0], y + q[1] + .08, z + q[2], yaw + R(-3, 3)))
    house(4.7, 7.6, -7, 4.4, 3.0, 1.95, True); house(-9.4, 8.0, 14, 4.2, 3.0, 1.9, False); house(10.9, 9.2, -20, 4.2, 3.0, 1.9, False); house(1.0, 13.2, 4, 4.6, 3.0, 1.9, True); house(-5.8, 13.8, -10, 4.4, 3, 1.9, False)
    s.lamp(3.3, 1.0, 5.4, .55)

    # ---------------------------------------------------------------- the well at the lane
    wx, wz = 7.25, 4.75; y = H(wx, wz)
    for row in range(3):
        for i in range(11):
            a = (i + row * .5) * math.tau / 11; s.add('court', k.box(.33, .2, .24, mix(STONE, 'a09aa0', R(0, .5)), 'paint', .035, 2, jitter=.01, rng=r).at(wx + math.cos(a) * .56, y - .04 + row * .19, wz + math.sin(a) * .56, 90 - math.degrees(a)))
    s.add('court', k.lathe([(.5, .30), (0, .30)], '0f1420', 14).at(wx, y, wz))
    for u in (-1, 1):
        timber((wx + u * .66, y, wz), (wx + u * .62, y + 1.6, wz), .12)
    timber((wx - .75, y + 1.25, wz), (wx + .75, y + 1.25, wz), .09)
    for u in (-1, 1):
        s.add('court', k.box(1.7, .05, .62, mix(OLD, STRAW, .3), 'straw', .015).at(wx, y + 1.55, wz + u * .27, 0, u * 34, 0))
    s.add('court', k.tube([(wx, y + 1.2, wz), (wx + .02, y + .8, wz), (wx, y + .62, wz)], .014, .014, 'b09a74', 5, 'straw'), tub.at(wx + .55, y, wz - .85, 200))

    # ---------------------------------------------------------------- fences: split rails, a piece of wattle, some of it down
    def fence(x0, x1, z0, z1, gone=()):
        n = max(1, round(math.hypot(x1 - x0, z1 - z0) / 1.15)); at = [(x0 + (x1 - x0) * i / n, z0 + (z1 - z0) * i / n) for i in range(n + 1)]
        for i, (x, z) in enumerate(at):
            h = R(.72, .88); s.add('court', k.tube([(x, H(x, z) - .1, z), (x + R(-.05, .05), H(x, z) + h, z + R(-.04, .04))], .062, .05, mix(OLD, '8a7565', R(0, .7)), 6, rough=.08, rng=r))
            if i < n and i not in gone:
                q = at[i + 1]
                for yy in (.32, .62):
                    s.add('court', k.tube([(x, H(x, z) + yy + R(-.03, .03), z - .06), ((x + q[0]) / 2, H(x, z) + yy + R(-.05, .03), (z + q[1]) / 2 - .06), (q[0], H(*q) + yy + R(-.03, .03), q[1] - .06)], .036, .03, mix(OLD, '94806c', R(0, .8)), 5, rough=.1, rng=r))
    fence(2.7, 6.2, 4.95, 5.1, (1,)); fence(-10.8, -5.6, 5.0, 4.75, (3,)); fence(8.6, 12.5, 5.0, 5.4)
    s.add('court', k.tube([(3.75, .05, 4.5), (4.3, .08, 4.32), (4.9, .05, 4.25)], .036, .03, OLD, 5, rough=.1, rng=r))

    # ---------------------------------------------------------------- a hand cart with sacks, left standing
    P = []; A = P.append
    for i in range(6):
        A(k.box(1.5, .05, .16, mix('80644a', OLD, R(0, 1)), 'wood', .012, along=0).at(0, .48, -.42 + i * .17))
    for u in (-1, 1):
        A(k.box(1.55, .22, .05, '6f5442', 'wood', .012).at(0, .53, u * .5)); A(k.beam((.7, .5, u * .36), (1.75, .33, u * .30), .07, .06, OLD))
        ring = k.lathe([(.40, -.035), (.40, .035), (.33, .035), (.33, -.035), (.40, -.035)], '574236', 18, 'wood'); hub = k.lathe([(.08, -.06), (.08, .06), (0, .06)], '45454e', 8, 'metal')
        spokes = [k.box(.045, .035, .72, '6b5140', 'wood', 0, foot=False).at(0, 0, 0, a) for a in (0, 45, 90, 135)]; A(k.join(ring, hub, *spokes).at(-.2, .40, u * .62, 0, 90))
    for x, z, g in ((-.4, -.1, .34), (.15, .15, .36), (-.05, -.25, .3)):
        A(k.lathe([(0, 0), (.75, .02), (.95, .35), (.8, .8), (.34, 1.05), (.22, 1.12), (.34, 1.3), (0, 1.25)], mix('a08c6c', '7a6a56', R(0, .7)), 11, 'cloth').at(x, .5, z, R(0, 360), 0, R(-9, 9), g))
    s.add('court', k.join(*P).at(-7.3, H(-7.3, 3.95), 3.95, 196, 0, -3))

    # ---------------------------------------------------------------- trees behind the houses, bushes, stones, grass
    def tree(x, z, h):
        y = H(x, z); lean = R(-.3, .3); top = [(x, y - .1, z), (x + lean * .4, y + h * .3, z), (x + lean, y + h * .55, z + .1), (x + lean * 1.3, y + h * .8, z)]; s.add('back', k.tube(top, .2, .07, '4c3b36', 8, rough=.12, rng=r))
        for i in range(6):
            a = i * 1.1 + R(-.3, .3); c = (top[2 + i % 2][0] + math.cos(a) * h * .17, top[2 + i % 2][1] + R(-.1, .35) * h * .5, top[2][2] + math.sin(a) * h * .15); s.add('back', k.tube([top[2], c], .06, .02, '4c3b36', 5)); s.add('fine', k.leaves(c, h * R(.13, .19), 90, ('26343a', '4e6350'), r, .15))
    for x, z, h in ((8.4, 6.6, 3.4), (-7.0, 7.2, 3.6), (1.9, 9.8, 3.8), (-12.2, 6.6, 3.4), (13.2, 6.8, 3.6), (-1.5, 11.0, 4), (7.5, 11.5, 4)):
        tree(x, z, h)
    for x, z, g in ((6.3, 5.6, .42), (2.35, 5.75, .36), (-5.6, 5.5, .40), (-6.4, 5.2, .30), (.45, 5.2, .30), (9.0, 5.7, .45), (-9.6, 5.8, .45), (.1, 8.2, .5)):
        s.add('fine', k.leaves((x, H(x, z) + g * .45, z), g, 110, (GRASS, FRESH), r, .10))
    stones(16, (-11, 11), (3.5, 5.0), (.07, .2)); stones(7, (-8, 8), (-5.2, -3.5), (.06, .14)); stones(5, (-11, 11), (4.8, 6), (.25, .4), 'back')
    house_ = lambda x, z: not (-5.2 < x < 0 and z > 4.4) and not (2.4 < x < 7 and z > 6) and abs(x - wx) + abs(z - wz) > .8
    for x, z in s.spread(210, (-12, 12), (3.35, 7.5), .16, house_):
        grey = r.random() < .22; s.add('fine', k.blades(r.randint(5, 9), .10, R(.13, .27), ('4d5057', '7d7f80') if grey else (GRASS, FRESH), r, .022).at(x, H(x, z), z))
    for x, z in s.spread(110, (-10, 10), (-6, -3.15), .18):
        s.add('fine', k.blades(r.randint(4, 7), .09, R(.08, .15), (GRASS, FRESH), r, .02).at(x, H(x, z), z))
    for x, z in s.spread(34, (-9, 9), (3.4, 5.4), .4, house_):          # small pale flowers that shut at night
        c = mix('c7c3e0', 'e8d9c0', R(0, 1)); s.add('fine', k.blades(4, .06, .15, (GRASS, FRESH), r, .015).at(x, H(x, z), z), k.lathe([(.008, 0), (.032, .025), (.026, .05), (0, .055)], c, 5, 'leaf').at(x, H(x, z) + R(.11, .16), z))
