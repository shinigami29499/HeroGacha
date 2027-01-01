"""The valley of the sleepers in Skarne (chapters 44 to 47): long, white and quiet. Under the clear ice lies the horned people in even ranks, all turned the same way, tails wrapped close, an axe beside each right hand. Out of the broken ice stands the post of a small garden gate, cut with every watch that was ever stood; before it axes laid down with the handle towards us, and a pot in three blankets."""
import math
import numpy as np
from . import things as t

SNOW, SHADE, ICE, DEEP, STONE, IRON, WOOD = 'f2f6fb', 'c3d3e6', 'b6d4ea', '4f7ea6', 'a7aeb6', '5f6874', '8a6f58'
CLOAKS, HAIRS, FURS = ('6c7f9c', '8c6d62', '71876f', 'a08d70', '5d6a86', '86627a'), ('e9e3d6', '5a4741', 'b98a5c', '3f4450', 'c9c3bd'), ('e9e4da', 'cfc2b0', 'b6b4b4')


def axe(k, long=.95, head='8f9aa6'):
    """An axe lying on its side, its grip at -z, its head at +z."""
    f = lambda u, v: (.02 + u * .17, .012 * (1 - u) * np.sign(v - .5) * 0 + .018 * (1 - u), (v - .5) * (.09 + .15 * u * u) + .02 * u)
    return k.join(k.tube([(0, .03, -long / 2), (.012, .035, 0), (0, .03, long / 2)], .018, .016, WOOD, 7), k.sheet(f, 5, 4, head, 'metal').at(0, .025, long * .40), k.box(.07, .05, .10, IRON, 'metal', .012, foot=False).at(0, .03, long * .40), *(k.lathe([(.021, -.01), (.021, .01)], 'c9b58c', 8, 'straw').at(0, .031, -long * q, 0, 90) for q in (.44, .40, .36)))


def sleeper(k, r, fine=True):
    """One of the horned people, lying on the back, the feet to us: as if standing and looking south."""
    R = r.uniform; mix = k.mix; coat, hair, fur, skin = mix(r.choice(CLOAKS), 'ffffff', R(0, .15)), r.choice(HAIRS), r.choice(FURS), mix('d8b8a4', 'a98672', R(0, 1)); n = 12 if fine else 7; g = r.choice((-1, 1))
    zs, ws, hs = [-.86, -.70, -.40, -.08, .18, .40, .52], [.13, .17, .215, .245, .225, .285, .22], [.10, .13, .16, .17, .17, .19, .13]
    def body(u, v):
        z = -.86 + v * 1.38; a = u * math.pi; return np.cos(a) * np.interp(z, zs, ws) * (1 + .05 * np.sin(u * 23 + v * 3)), np.sin(a) * np.interp(z, zs, hs), z + 0 * u
    b = k.sheet(body, n, 9 if fine else 5, coat, 'cloth'); b.n *= np.where((b.n[:, 1:2] < 0) & (b.p[:, 1:2] > .05), -1, 1); b.o = b.n.copy(); P = [b]
    a = np.linspace(-.25, math.pi + .25, 8 if fine else 5); P.append(k.tube([(math.cos(q) * .25, .03 + math.sin(q) * .10, .43 + .02 * math.sin(q * 5)) for q in a], .068, .068, fur, 7 if fine else 5, 'straw', .16 if fine else 0, r, 2))          # the fur round the neck
    P += [k.lathe([(0, -.145), (.070, -.120), (.118, -.03), (.122, .04), (.085, .11), (0, .14)], skin, 12 if fine else 7, 'paint').at(0, .205, .66, 0, 58), k.lathe([(0, -.17), (.11, -.13), (.165, -.03), (.17, .05), (.12, .13), (0, .165)], hair, 12 if fine else 7, 'straw').at(0, .135, .735, 0, 58)]
    if fine:          # closed eyes, a quiet mouth
        f = lambda x, y, w: np.array([0, .205, .66]) + np.array([x, y, -w]) @ k.turn(0, 58).T; P += [k.tube([f(g_ * .070, .012, .100), f(g_ * .046, .002, .117), f(g_ * .020, .010, .119)], .0065, .005, '4a3530', 4, 'paint', steps=1) for g_ in (-1, 1)] + [k.tube([f(-.022, -.064, .106), f(.022, -.064, .106)], .005, .005, '8a5a50', 4, 'paint', steps=1), k.rock(.017, skin, r, .9, 4, 1).at(*f(0, -.022, .118))]
    for s in (-1, 1):          # horns, hair beside the face, arms on the breast, boots
        P.append(k.tube([(s * .10, .24, .76), (s * .21, .28, .80), (s * .265, .31, .93), (s * .20, .30, 1.06)], .036, .010, 'd9ccb4', 7 if fine else 5, 'clay', .05 if fine else 0, r, 3))
        P.append(k.tube([(s * .12, .17, .74), (s * .165, .12, .58), (s * .15, .17, .40), (s * .12, .20, .24)], .050, .014, hair, 6 if fine else 4, 'straw', steps=2)); P.append(k.box(.115, .15, .16, '5a4a42', 'cloth', .03).at(s * .085, 0, -.92))
        if fine:
            P.append(k.tube([(s * .27, .12, .36), (s * .31, .15, .14), (s * .17, .19, .03), (s * .03, .21, .08)], .058, .040, k.mix(coat, '000000', .12), 7, 'cloth', steps=3)); P.append(k.rock(.045, skin, r, .8, 5, 1).at(s * .02, .22, .085))
    P.append(k.tube([(g * .16, .05, -.20), (g * .40, .06, -.42), (g * .37, .06, -.86), (g * .05, .10, -1.08), (-g * .26, .12, -.90), (-g * .22, .17, -.62)], .085, .018, mix(coat, '3b4654', .55), 8 if fine else 5, 'tile', .04 if fine else 0, r, 4))          # the tail, wrapped close
    P.append(axe(k).at(-.50, 0, .02, R(-3, 3))); return k.join(*P)


def build(s, k):
    r = s.rng; R = r.uniform; mix = k.mix; TOP = -.05

    def shore(x):          # where the snow ends and the clear ice begins
        return 4.02 + .17 * np.sin(x * .9 + .5) + .09 * np.sin(x * 2.3)
    def height(x, z):
        d = np.clip((z - shore(x)) / .35, 0, 1); side = np.clip((np.abs(x - 1) - 12) / 4, 0, 1); return -2.1 * d * d * (3 - 2 * d) * (1 - side) + side * 1.2 + .05 * np.sin(x * 1.1) * np.sin(z * .9 + 1) * np.clip((-z - 3.3) / 1.2, 0, 1)
    s.height = height; H = lambda x, z: float(height(np.float64(x), np.float64(z))); s.water = TOP
    s.add('water', k.sheet(lambda u, v: ((u - .5) * 44, TOP + 0 * u, 3.75 + v * 42), 8, 8, (*k.hexa('6fa6cc')[:3], .30), 'ice', wide=44, high=42, sway=0.))

    # ---------------------------------------------------------------- the ranks under the ice
    for row, (z, gap, deep) in enumerate(((5.28, 1.46, .34), (7.35, 1.50, .40), (9.5, 1.56, .46), (11.8, 1.66, .5), (14.3, 1.8, .55), (17.1, 2.0, .6))):
        n = int(11.5 / gap) + 1; kinds = [sleeper(k, r, row < 2) for _ in range(6)]
        for i in range(-n, n + 1):
            x = i * gap + (gap / 2 if row % 2 else 0) + R(-.05, .05)
            if row == 0 and (abs(x - 1.55) < .75):          # where the post was lifted out
                continue
            s.add('back', r.choice(kinds).at(x, TOP - deep - .22, z + R(-.05, .05), R(-3, 3), 0, 0, R(.94, 1.06)))
    bed = k.sheet(lambda u, v: ((u - .5) * 44, TOP - 1.0 - .25 * np.sin(u * 37) * np.sin(v * 23) + 0 * u, 4.2 + v * 30), 60, 40, '5f8fb8', 'marble'); s.add('back', bed.shaded((.82, .88, .95), (1.1, 1.08, 1.05), TOP - 1.25, TOP - .75))

    # ---------------------------------------------------------------- the post of the garden gate, lifted out of the ice by nobody's hand
    px, pz = 1.55, 4.72; P = [k.box(.36, 1.62, .30, STONE, 'marble', .03, 2, jitter=.008, rng=r), k.box(.46, .12, .40, mix(STONE, 'ffffff', .15), 'marble', .03, 2).at(0, 1.60, 0), k.box(.44, .16, .38, STONE, 'marble', .03, 2).at(0, 0, 0), k.lathe([(.27, 1.70), (.25, 1.79), (.15, 1.85), (0, 1.87)], SNOW, 12, 'paint')]
    y = 1.46
    for group in (3, 6, 3, 3, 6, 3, 6, 6):          # the watches, in threes and sixes
        for i in range(group):
            P.append(k.box(.013, .085, .012, '4a525c', 'paint', 0).at(-.115 + i * .034 + (.017 if group == 3 else 0), y, -.152, 0, 0, R(-5, 5)))
        y -= .135
    P.append(k.box(.25, .020, .012, '39414b', 'paint', 0).at(0, y + .035, -.152))          # the last line, cut deeper than the rest, and beside it two axes
    for g in (-1, 1):
        P += [k.box(.014, .15, .012, '39414b', 'paint', 0).at(g * .045, y - .135, -.152, 0, 0, g * 34), k.box(.062, .036, .012, '39414b', 'paint', 0).at(-g * .035, y - .035, -.152, 0, 0, g * 34)]
    for yy in (.55, 1.25):          # the pins on which the gate once hung
        P += [k.box(.09, .07, .10, IRON, 'metal', .012).at(.215, yy, 0), k.lathe([(.016, 0), (.016, .13), (0, .135)], IRON, 8, 'metal').at(.27, yy + .02, 0)]
    s.add('court', k.join(*P).at(px, -.12, pz, 7, 0, -3.5))
    def slab(x, z, g, yaw, pitch, roll, y=-.05):
        n = r.randint(5, 7); a = np.sort([R(0, 6.28) for _ in range(n)]) if False else np.arange(n) * math.tau / n + np.array([R(-.3, .3) for _ in range(n)]); q = np.array([[math.cos(b) * g * R(.75, 1.15), math.sin(b) * g * R(.6, .95)] for b in a]); V, T = [], []
        top = [(x_, .07, z_) for x_, z_ in q]; low = [(x_ * .96, -.07, z_ * .96) for x_, z_ in q]
        faces = [[top[0], top[i + 1], top[i]] for i in range(1, n - 1)] + [f for i in range(n) for f in ([top[i], top[(i + 1) % n], low[i]], [low[i], top[(i + 1) % n], low[(i + 1) % n]])]
        V = np.array(faces).reshape(-1, 3); m = np.repeat(k.unit(np.cross(V[1::3] - V[::3], V[2::3] - V[::3])), 3, 0); m *= np.sign((m * (V - [0, 0, 0])).sum(1, keepdims=True) + 1e-6); up = m[:, 1:2] > .8
        sh = k.Shape(V, np.arange(len(V)).reshape(-1, 3), m, None, np.where(up, k.hexa('d6e8f5')[None], k.hexa('7fb2d6')[None]), V[:, [0, 2]], 'marble'); return sh.at(x, y, z, yaw, pitch, roll)
    for i in range(9):
        a = i * math.tau / 9 + R(-.2, .2); g = R(.16, .30); s.add('court', slab(px + math.cos(a) * R(.48, .66), pz + math.sin(a) * R(.34, .5), g, R(0, 360), -math.sin(a) * R(8, 30), math.cos(a) * R(8, 30), R(-.02, .06)))

    # ---------------------------------------------------------------- the crack from one end of the valley to the other
    def crack(points, wide, part='back'):
        q = [np.array(points[0], float)]
        for a, b in zip(points, points[1:]):
            n = max(2, int(math.hypot(b[0] - a[0], b[1] - a[1]) / .22))
            for i in range(1, n + 1):
                u = i / n; q.append(np.array([a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u]) + [R(-.05, .05), R(-.09, .09)])
        q = np.array(q); w = np.array([wide * R(.5, 1.3) * min(1, i / 5, (len(q) - 1 - i) / 5 + .05) for i in range(len(q))]); P = np.concatenate([np.stack([q[:, 0], 0 * w + TOP + .012, q[:, 1] - w], 1), np.stack([q[:, 0], 0 * w + TOP + .012, q[:, 1] + w], 1)]); m = len(q); i = np.arange(m - 1)
        s.add(part, k.Shape(P, np.concatenate([np.stack([i, i + m, i + 1], 1), np.stack([i + 1, i + m, i + m + 1], 1)]), np.tile([0., 1, 0], (2 * m, 1)), None, 'eef6fd', None, 'paint'))
    crack([(-15, 6.5), (-9, 6.25), (-4, 6.45), (.2, 5.75), (1.5, 5.2)], .030); crack([(1.7, 5.2), (4.2, 6.1), (8.5, 6.3), (15, 6.7)], .030)
    for a, b in (((-6.5, 6.3), (-7.4, 8.4)), ((-2.0, 6.15), (-1.0, 8.3)), ((3.2, 5.75), (3.0, 7.9)), ((6.3, 6.2), (7.6, 8.6)), ((-10.5, 6.3), (-10.9, 4.6)), ((9.6, 6.35), (9.0, 4.5))):
        crack([a, ((a[0] + b[0]) / 2 + R(-.4, .4), (a[1] + b[1]) / 2), b], .018)

    # ---------------------------------------------------------------- laid down before us: axes with the handle towards us; the pot in three blankets
    for i, x in enumerate((-4.35, -3.55, -2.75, -1.95, -1.15)):
        s.add('court', axe(k, .92).at(x, .035, 3.72 + .04 * math.sin(i * 2), R(-5, 5)), heap(k, r, .34, .05, .30).at(x + .02, -.01, 3.95))
    pot = k.join(k.lathe([(.10, .03), (.19, .08), (.22, .18), (.19, .28), (.205, .30), (.17, .30), (0, .30)], '5f5650', 16, 'metal'), k.lathe([(.185, .30), (.13, .345), (.03, .365), (.035, .40), (0, .41)], '8b6f55', 14, 'wood'), *(k.lathe([(.21 + d, y), (.275 + d, y + .035), (.27 + d, y + .085), (.215 + d, y + .10)], c, 14, 'cloth') for d, y, c in ((.05, -.01, 'a9584c'), (.02, .07, 'd8c79d'), (0, .145, '5f7f95'))), k.tube([(.22, .12, -.06), (.34, .05, -.16), (.50, .012, -.15), (.62, .012, -.26)], .05, .035, 'a9584c', 7, 'cloth'))
    s.add('court', pot.at(.10, 0, 3.72, 20, 0, 0, 1.0))

    # ---------------------------------------------------------------- snow: a soft lip along the ice, drifts, ice needles at the sides, cliffs far off
    for i in range(64):
        x = -14.5 + i * .46 + R(-.1, .1); s.add('court', heap(k, r, R(.34, .62), R(.07, .17), R(.20, .30)).at(x, -.03, float(shore(x)) - .02 + R(-.05, .05), R(-15, 15)))
    for x, z, g in s_drifts(r):
        for _ in range(5):
            s.add('back', heap(k, r, g * R(.5, 1.0), g * R(.05, .11), g * R(.16, .34)).at(x + R(-.9, .9) * g, TOP - .015, z + R(-.3, .3) * g, R(-14, 6)))
    def needle(x, y, z, g, h, tone):
        s.add('court' if z < 6 else 'back', k.lathe([(g, -.1), (g * .9, h * .55), (g * .5, h * .86), (0, h)], tone, 6, 'marble', smooth=False).at(x, y, z, R(0, 360), R(-16, 16), R(-16, 16)).shaded((.72, .84, .95), (1.08, 1.05, 1.02), y, y + h))
    for cx, cz, n in ((-7.2, 4.5, 7), (7.1, 4.55, 8), (-11.4, 4.7, 9), (11.6, 4.6, 9), (4.55, 4.45, 4), (-5.55, 4.5, 4)):
        for i in range(n):
            big = 1 if abs(cx) > 6 else .55; a, q = R(0, 6.28), R(0, .5) * big; needle(cx + math.cos(a) * q * 1.3, -.05, cz + math.sin(a) * q * .7, R(.07, .17) * big, R(.35, 1.15) * big, mix(ICE, 'e6f2fb', R(0, 1)))
    for i in range(34):          # the sides of the valley
        g = -1 if i % 2 else 1; z = 5 + (i // 2) * 1.15; x = g * (12.6 + .35 * math.sin(i * 1.7) - (z - 5) * .10) + 1; q = k.rock(R(1.3, 2.0), mix('9fb6cc', 'd3e0ec', R(0, .8)), r, R(.9, 1.4), 12, 2); q.c[:, :3] = np.where(q.n[:, 1:2] > .45, k.hexa(SNOW)[:3], q.c[:, :3]); s.add('back', q.at(x, -.4, z, R(0, 360)))
    for i in range(22):
        x = -21 + i * 2; q = k.rock(R(1.8, 2.8), mix('a9bfd4', 'dbe7f1', R(0, .8)), r, R(.7, 1.1), 12, 2); q.c[:, :3] = np.where(q.n[:, 1:2] > .45, k.hexa(SNOW)[:3], q.c[:, :3]); s.add('back', q.at(x, -1.2, 21 + R(-.6, .8), R(0, 360)))
    for x, z in s.spread(46, (-11, 11), (-5.8, -3.35), .5):
        s.add('court', heap(k, r, R(.25, .6), R(.04, .10), R(.15, .3)).at(x, H(x, z) - .02, z, R(-20, 20)))
    for x, z in s.spread(26, (-10, 10), (-5.2, -3.4), .6):
        s.add('court', slab(x, z, R(.06, .15), R(0, 360), R(-12, 12), R(-12, 12), .02))
    for x, z in s.spread(34, (-9, 9), (3.15, 3.7), .35):
        s.add('court', slab(x, z, R(.03, .085), R(0, 360), R(-15, 15), R(-15, 15), .01))


def s_drifts(r):
    """Snow that the wind left on the ice, never over a whole sleeper of the first rank."""
    out = [(-7.6, 6.35, .55), (-3.0, 6.4, .42), (2.6, 6.55, .5), (6.4, 6.5, .55), (10.2, 6.3, .7), (-10.8, 6.6, .7)]
    return out + [(r.uniform(-12, 12), z + r.uniform(-.15, .15), r.uniform(.4, .8)) for z in (8.4, 10.7, 13.1) for _ in range(3)]


def heap(k, r, a, h, b):
    """A small drift: a long, a high, b deep (half sizes)."""
    m = k.lathe([(1, 0), (.93, .28), (.74, .62), (.45, .88), (.2, .98), (0, 1)], SNOW, 14, 'paint'); w = m.p; m.p = w * (1 + .07 * np.sin(w[:, :1] * 5 + r.uniform(0, 6)) * np.sin(w[:, 2:] * 4 + 1)) * [a, h, b]; m.n = k.unit(m.n / [a, h, b]); m.o = m.n.copy(); return m.shaded((.86, .91, .97), (1, 1, 1), 0, h)
