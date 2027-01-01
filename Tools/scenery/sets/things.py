"""things.py : bigger pieces that several places share. Each gives a Shape that stands at 0, 0, 0 and looks at the camera (towards -z)."""
import math, random
import numpy as np


def baluster(k, h, tone, look='marble', sides=9):
    return k.lathe([(.075, 0), (.075, .05 * h), (.045, .10 * h), (.085, .34 * h), (.075, .46 * h), (.036, .74 * h), (.05, .84 * h), (.036, .88 * h), (.072, .94 * h), (.072, h)], tone, sides, look)


def rail(k, long, tone, gold, h=.62, step=.30, look='marble'):
    """A stone rail with turned balusters, a pillar at each end."""
    P = [k.box(long, .12, .30, tone, look, .025, 2, along=0), k.box(long, .10, .26, tone, look, .03, 2, along=0).at(0, h + .12, 0), k.box(long, .022, .275, gold, 'metal', 0, along=0).at(0, h + .135, 0)]
    n = max(1, int((long - .4) / step)); P += [baluster(k, h, tone, look).at((i - (n - 1) / 2) * step, .12, 0) for i in range(n)]
    return k.join(*P)


def pillar(k, tone, gold, h=.95, w=.36, look='marble', ball=True):
    P = [k.box(w * 1.2, .13, w * 1.2, tone, look, .03, 2), k.box(w, h - .13, w, tone, look, .02, 2).at(0, .13, 0), k.box(w * 1.03, .03, w * 1.03, gold, 'metal', .005).at(0, h - .16, 0), k.box(w * 1.24, .09, w * 1.24, tone, look, .03, 2).at(0, h, 0)]
    for s in ((0, 0, -1), (-1, 0, 0), (1, 0, 0)):          # a sunk field with a gold edge on the sides that are seen
        yaw = {(0, 0, -1): 0, (-1, 0, 0): 90, (1, 0, 0): -90}[s]; q = np.array([0, 0, -w / 2 - .004]) @ k.turn(yaw).T
        P.append(k.box(w * .66, h * .5, .02, gold, 'metal', .004).at(q[0], .26, q[2], yaw)); q *= 1.03; P.append(k.box(w * .56, h * .5 - .05, .02, k.mix(tone, '000000', .12), look, .004).at(q[0], .285, q[2], yaw))
    if ball:
        P.append(k.lathe([(.06, 0), (.05, .04), (.11, .10), (.135, .18), (.11, .27), (.05, .33), (0, .36)], gold, 14, 'metal').at(0, h + .09, 0))
    return k.join(*P)


def lantern(k, metal, light, h=.9, big=1.):
    """A standing lamp: turned foot, six bars around a light, a pointed hat. The light is at h."""
    P = [k.lathe([(.17, 0), (.17, .035), (.12, .07), (.045, .12), (.035, .30), (.06, .33), (.035, .36), (.032, h - .18), (.07, h - .15), (.13, h - .10), (.13, h - .07)], metal, 12, 'metal'),
         k.lathe([(.085, h - .07), (.095, h + .04), (.07, h + .14), (0, h + .16)], light, 10, 'paint'), k.lathe([(.16, h + .17), (.10, h + .24), (.035, h + .29), (.045, h + .32), (0, h + .38)], metal, 12, 'metal'), k.lathe([(.02, h + .17), (.165, h + .165)], metal, 12, 'metal')]
    P[1].c[:, 3] = 0
    for i in range(6):
        a = i * math.tau / 6; P.append(k.box(.014, .26, .014, metal, 'metal', 0).at(math.cos(a) * .125, h - .08, math.sin(a) * .125, -math.degrees(a)))
    return k.join(*P).at(big=big)


def steps(k, wide, n, rise, run, tone, edge=None, look='marble', up=True):
    """n steps going away from us, up or down; each a block that reaches down. The front edge of the first is at z 0."""
    P = []
    for i in range(n):
        y = rise * (i + 1) if up else -rise * i - .001; d = run * (n - i) if up else run; z = run * i + d / 2; high = rise if up else 1.2
        P.append(k.box(wide, high, d, tone, look, .022, 2, along=0).at(0, y - high, z).tinted(1 - .03 * (i % 2)))
        if edge is not None:
            P.append(k.box(wide * .985, .008, .035, edge, 'metal', 0, along=0).at(0, y - .002, run * i + .085))
    return k.join(*P)


def banner(k, r, w, h, tone, trim, sign=None, sway=.8, pole='7a5a35'):
    """A hanging banner with a swallow tail, a trim and a sign (a Shape in the plane z = 0, a metre big), from the bar at y 0."""
    f = r.randint(0, 9999); a = k.cloth(w, h, trim, random.Random(f), .03, sway, cut=.18 * h * .5); b = k.cloth(w * .86, h * .95, tone, random.Random(f), .03, sway, cut=.18 * h * .5); b.p[:, 2] -= .012
    P = [a, b, k.tube([(-w / 2 - .06, .01, 0), (w / 2 + .06, .01, 0)], .018, .018, pole, 6, 'metal')]
    if sign is not None:
        g = sign.at(0, -h * .45, -.055, big=w * .62); g.sway = np.clip(-g.p[:, 1] / h, 0, 1) * sway * .5; g.look[:] = 5; P.append(g)
    return k.join(*P)


def plate(k, points, tone, look='metal', z=0.):
    """A flat sign out of a closed outline that is seen from its middle."""
    p = np.array(points, float); n = len(p); v = np.concatenate([p, [[0, 0]]]); v = np.concatenate([v, np.full((n + 1, 1), z)], 1)
    return k.Shape(v, [(i, (i + 1) % n, n) for i in range(n)], [(0, 0, -1)] * (n + 1), None, tone, v[:, :2], look)


def sun(k, tone, rays=12):
    a = np.arange(rays * 2) * math.pi / rays; r = np.where(np.arange(rays * 2) % 2, .27, .5); return plate(k, np.stack([np.sin(a) * r, np.cos(a) * r], 1), tone)


def crescent(k, tone):
    """A moon sickle one unit big, open to the right."""
    def f(u, v):
        a = .62 + u * (math.tau - 1.24); return np.sin(a + math.pi / 2) * (1 - v) + (np.sin(a + math.pi / 2) * .80 + .30) * v, np.cos(a + math.pi / 2) * (1 - v) + np.cos(a + math.pi / 2) * .80 * v, 0 * u
    s = k.sheet(f, 24, 1, tone, 'metal'); s.n[:] = s.o[:] = (0, 0, -1); return s


def feather(k, long, wide, tone):
    """One feather lying along +x, its face to -z."""
    f = lambda u, v: (u * long, (v - .5) * wide * np.sin(np.clip(u * .93 + .07, 0, 1) * math.pi) ** .6 - .10 * long * u * u, -.03 * np.cos((v - .5) * 3) + 0 * u)
    return k.sheet(f, 6, 2, tone, 'marble')


def angel(k, r, tone, gold, h=1.25):
    """A kneeling figure of stone in a long hooded robe, hands before the breast, the wings half folded behind it."""
    fold = lambda a, y: 1 + .07 * np.sin(a * 9 + y * 2) * np.clip(1 - y, 0, 1)
    def body(u, v):
        a = u * math.tau; y = v * .74; rad = np.interp(v, [0, .1, .34, .62, .82, .94, 1], [.36, .345, .27, .17, .165, .10, .06]); rad = rad * fold(a, v * 1.4); front = np.interp(v, [0, .3, .6, 1], [1.35, 1.25, 1.0, .9]); return np.sin(a) * rad, y, -np.cos(a) * rad * front + np.interp(v, [0, .5, 1], [-.02, .03, 0])
    P = [k.sheet(body, 30, 14, tone, 'marble')]
    P.append(k.lathe([(.05, -.02), (.112, .07), (.128, .16), (.10, .25), (.045, .30), (0, .31)], tone, 14, 'marble').at(0, .74, .0, 0, 14)); P.append(k.lathe([(0, 0), (.066, .01), (.078, .07), (.05, .14), (0, .16)], k.mix(tone, 'ffffff', .2), 10, 'marble').at(0, .80, -.085, 0, 14))
    for s in (-1, 1):
        P.append(k.tube([(s * .155, .66, 0), (s * .20, .50, -.12), (s * .10, .52, -.23), (s * .015, .60, -.26)], .062, .026, tone, 8, 'marble'))
        for row, (n, l, w, y0) in enumerate(((7, .78, .16, .60), (6, .52, .15, .66), (5, .32, .13, .70))):          # long feathers behind, short ones before them
            for i in range(n):
                u = i / (n - 1); lean = -68 + u * 104 - row * 4; q = feather(k, l * (.72 + .5 * math.sin(u * 2.4)), w, k.mix(tone, 'ffffff', .1 + .12 * row)); q = q.at(0, 0, 0, 0, 0, lean); q = q.at(.10 + .10 * u, y0 + .10 * u, .15 - .03 * row + .012 * i, 0)
                if s < 0:
                    q.p[:, 0] *= -1; q.n[:, 0] *= -1; q.o[:, 0] *= -1
                P.append(q)
    a = np.linspace(0, math.tau, 25); P.append(k.tube(np.stack([np.cos(a) * .15, 1.14 + 0 * a, .03 + np.sin(a) * .15], 1), .012, .012, gold, 5, 'metal', steps=1))
    return k.join(*P).at(big=h / 1.25)


def dome(k, r, tone, gold, w=2.4, h=2.2, tile='c9a24e'):
    """A house of the holy city seen from above: a drum with arches and a tiled dome."""
    P = [k.box(w * 1.2, h, w * 1.2, tone, 'marble', .05, 2), k.box(w * 1.3, .16, w * 1.3, tone, 'marble', .04, 2).at(0, h, 0), k.lathe([(w * .46, h + .1), (w * .46, h + .75), (w * .52, h + .8), (w * .52, h + .9), (w * .47, h + .9), (w * .45, h + 1.35), (w * .35, h + 1.8), (w * .18, h + 2.1), (.05, h + 2.22), (.05, h + 2.6), (0, h + 2.75)], tile, 20, 'tile')]
    for i in range(10):
        a = i * math.tau / 10; P.append(k.box(.22, .42, .05, '5b4630', 'paint', 0).at(math.sin(a) * w * .465, h + .25, -math.cos(a) * w * .465, -math.degrees(a)))
    return k.join(*P)


def roof(k, w, d, rise, over, tile, ridge, curl=.18, look='tile'):
    """A roof of two sides whose eaves bend up a little; stands on y 0."""
    P = []
    for s in (-1, 1):
        f = lambda u, v, s=s: ((u - .5) * (w + over * 2) * (1 + .02 * (1 - v)), rise * v ** 1.18 - over * .35 * (1 - v) + curl * (1 - v) ** 2 * np.abs(u * 2 - 1) ** 4, s * (d / 2 + over) * (1 - v)); l = math.hypot(rise, d / 2 + over)
        P += [k.sheet(f, 14, 8, tile, look, s > 0, w + over * 2, l), k.sheet(lambda u, v: tuple(np.asarray(q) - (.09 if i == 1 else 0) for i, q in enumerate(f(u, v))), 14, 8, k.mix(tile, '000000', .4), 'wood', s < 0, w + over * 2, l)]
        eave = [f(np.float64(u), np.float64(0)) for u in np.linspace(0, 1, 9)]; P.append(k.tube([(float(x), float(y) - .04, float(z)) for x, y, z in eave], .06, .06, ridge, 6, 'tile', steps=2))
    P.append(k.box(w + over * 2 - .1, .16, .22, ridge, 'tile', .04, 2, along=0).at(0, rise - .03, 0))
    for s in (-1, 1):
        P.append(k.Shape([(s * w / 2, 0, -d / 2), (s * w / 2, 0, d / 2), (s * w / 2, rise * .93, 0)], [(0, 1, 2)], [(s, 0, 0)] * 3, None, k.mix(ridge, 'c8bfae', .5), [(0, 0), (d, 0), (d / 2, rise)], 'clay'))
    return k.join(*P)

def hall(k, r, w, d, lit, h=2.1, wood='7a6656', pale='a18c74', stone='98a09a', tile='69737a', paper='efe8d2'):
    """A wooden house with a veranda one step high, paper doors and a tiled roof."""
    R, mix, WOOD, PALEW, STONE, TILE, PAPER = r.uniform, k.mix, wood, pale, stone, tile, paper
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
    A(k.box(w + .1, .16, .14, WOOD, 'wood', .02, along=0).at(0, f + h - .1, -d / 2 + .12)); A(roof(k, w, d, d * .42, .55, TILE, '525b62', .22).at(0, f + h + .05, 0))
    A(k.box(1.1, .20, .42, STONE, 'paint', .05, 2, jitter=.01, rng=r).at(w * .06, -.02, -d / 2 - .36))
    return k.join(*P)


def boulder(k, r, g, tone='98a09a'):
    q = k.rock(g, tone, r, .75, 10, 2); q.look[:] = k.LOOK['moss']; return q


def pine(k, s, x, y, z, g=1, big=1., tones=('2f5348', '6f9a72')):
    """An old pine, bent to one side (g: 1 or -1), its needles in flat clouds."""
    r = s.rng; q = [(x, y - .1, z), (x + g * .15 * big, y + .35 * big, z), (x - g * .12 * big, y + .75 * big, z - .05), (x - g * .55 * big, y + 1.0 * big, z - .1), (x - g * .95 * big, y + 1.02 * big, z - .15)]; s.add('court', k.tube(q, .10 * big, .035 * big, '66503f', 9, rough=.12, rng=r))
    for a, b, w in ((-.95, 1.10, .30), (-.5, 1.18, .34), (-.1, 1.02, .28), (.25, .72, .24)):
        s.add('fine', k.leaves((x + g * a * big, y + b * big, z - .08), w * big, 170, tones, r, .05 * big ** .5, .42, .06, long=2.6))


def lady(k, r, tone, dark, look='marble', hands='open'):
    """A standing woman as a statue, 2.3 m: a long cloak in folds, hair to the waist. hands: 'open', the right one held out with its palm up at (-.245, 1.44, -.58); 'cupped', both before the breast."""
    def robe(u, v):
        a = u * math.tau; y = v * 1.92; rad = np.interp(v, [0, .06, .3, .55, .74, .90, .97, 1], [.50, .47, .36, .25, .215, .245, .17, .07]); rad = rad * (1 + .075 * np.sin(a * 11 + y * 1.5) * np.clip(1 - v * 1.1, 0, 1)); return np.sin(a) * rad * 1.08, y, -np.cos(a) * rad * .80 + np.interp(v, [0, .5, 1], [.02, 0, .03])
    P = [k.sheet(robe, 44, 22, tone, look)]; b = P[0]; out = (b.n * (b.p * [1, 0, 1])).sum(1).mean()
    if out < 0:
        b.n *= -1; b.o *= -1
    P += [k.lathe([(0, -.155), (.075, -.135), (.112, -.06), (.120, .03), (.098, .11), (0, .155)], tone, 16, look).at(0, 2.14, -.03), k.box(.022, .05, .03, tone, look, .008, 2).at(0, 2.10, -.155, 0, -14), *(k.box(.045, .010, .012, k.mix(tone, dark, .5), 'paint', 0).at(g * .046, 2.145, -.143, g * -14, 0, g * 4) for g in (-1, 1)), k.box(.042, .010, .012, k.mix(tone, dark, .45), 'paint', 0).at(0, 2.055, -.135)]
    for i in range(13):          # her hair, in long locks
        a = math.radians(-118 + i * 19.6); q = [(math.sin(a) * .07, 2.27, math.cos(a) * .07 - .01), (math.sin(a) * .15, 2.14, math.cos(a) * .13 - .0), (math.sin(a) * .20, 1.86, math.cos(a) * .17), (math.sin(a) * .235 + r.uniform(-.02, .02), 1.5, math.cos(a) * .20 + .02), (math.sin(a) * .22 + r.uniform(-.03, .03), 1.15 + r.uniform(-.1, .1), math.cos(a) * .22 + .03)]; P.append(k.tube(q, .050, .016, k.mix(tone, 'ffffff', .25), 7, look, steps=3))
    if hands == 'cupped':
        for g in (-1, 1):
            P += [k.tube([(g * .20, 1.72, -.02), (g * .33, 1.46, -.10), (g * .22, 1.33, -.30), (g * .07, 1.36, -.42)], .078, .044, tone, 10, look), *(k.tube([(g * (.015 + i * .026), 1.345, -.43), (g * (.02 + i * .024), 1.35, -.50), (g * (.012 + i * .018), 1.39, -.54)], .015, .010, tone, 5, look, steps=2) for i in range(4))]
        return k.join(*P)
    P += [k.tube([(-.20, 1.72, -.02), (-.34, 1.50, -.13), (-.33, 1.40, -.36), (-.26, 1.43, -.52)], .078, .046, tone, 10, look), k.box(.10, .028, .13, tone, look, .012, 2).at(-.245, 1.425, -.58, 8, -6), *(k.tube([(-.29 + i * .028, 1.44, -.63), (-.292 + i * .03, 1.45, -.70), (-.29 + i * .03, 1.475, -.735)], .013, .009, tone, 5, look, steps=2) for i in range(4)), k.tube([(.20, 1.72, -.02), (.30, 1.45, -.06), (.20, 1.24, -.20), (.06, 1.22, -.24)], .078, .042, tone, 10, look)]
    return k.join(*P)
