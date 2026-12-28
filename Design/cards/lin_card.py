"""lin_card.py <out folder> [picture numbers...]: Lin's moving card (Design/CARDS.md, card_kit.py).

Out of the layers in Assets/Art/lin/moving only. still.png is not the unbent layers but the old renderer's loop at moment
U0 (recipes/lin-moving-card-red.py in the art storage), so that pose is the rest pose here, and every movement of the loop is a
difference from it that is zero at moment 0.

She is drawn on the layers' sheet and made smaller (PART). "old" places are pixels of the first drawing, which lies on that
sheet at OX, OY; bones of joints.json are sheet places. The dragon, the fire ring and all small pictures are card places."""
import json
import numpy as np, cv2
import card_kit as kit
from card_kit import TAU, W, H, step

SW, SH, OX, OY, K = 952, 1693, 114, 40, 720 / 1152
PART = .75625
U0 = 75 / 180          # the moment of the old renderer's loop that still.png shows (start of Tools/moving.py, frame 75 of loop.mp4)
MOVING = kit.ROOT / 'Assets/Art/lin/moving'
G = {}

GOLD, CORAL, EDGE, PALE = (np.array(c, np.float32) for c in ((1., .79, .27), (.95, .38, .10), (.68, .10, .05), (1., .95, .70)))
NEAR_FIST, FAR_FIST = (153., 938.), (562., 922.)          # card places of the two fists
ROOT_OF_RING = (360., 1168.)


# ---------------------------------------------------------------- small helpers
def sized(a, w, h, how=cv2.INTER_CUBIC):
    return cv2.resize(a.astype(np.float32), (w, h), interpolation=how)


def sample(img, x, y):
    return cv2.remap(img, x.astype(np.float32), y.astype(np.float32), cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE)


def sample0(img, x, y):
    return cv2.remap(img, x.astype(np.float32), y.astype(np.float32), cv2.INTER_LINEAR, borderMode=cv2.BORDER_CONSTANT)


def blur(a, s):
    return cv2.GaussianBlur(a.astype(np.float32), (0, 0), s)


def smooth(p, n):
    """n places at equal distances on a soft line through these points, and their distance from the beginning."""
    p = np.asarray(p, float); m = np.gradient(p, axis=0); t = np.linspace(0, len(p) - 1.0001, n * 8); i = t.astype(int); f = (t - i)[:, None]
    q = (1 + 2 * f) * (1 - f) ** 2 * p[i] + f * (1 - f) ** 2 * m[i] + f * f * (3 - 2 * f) * p[i + 1] + f * f * (f - 1) * m[i + 1]
    s = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; e = np.linspace(0, s[-1], n)
    return np.stack([np.interp(e, s, q[:, k]) for k in (0, 1)], 1), e


def noise(seed, n=256, cells=8):
    """Soft noise that can be laid side by side."""
    r = np.random.default_rng(seed); o = 0
    for k, v in ((cells, 1), (cells * 2, .55), (cells * 4, .3)):
        g = r.uniform(0, 1, (k, k)); t = np.arange(n) * k / n; i = t.astype(int); f = t - i; f = f * f * (3 - 2 * f); j = (i + 1) % k
        a = g[i][:, i] * (1 - f) + g[i][:, j] * f; b = g[j][:, i] * (1 - f) + g[j][:, j] * f; o = o + v * (a * (1 - f[:, None]) + b * f[:, None])
    o = (o - o.min()) / (o.max() - o.min()); return o.astype(np.float32)


def tile(n, x, y):
    s = n.shape[0]; x = x % 1 * s; y = y % 1 * s; i = x.astype(np.int32) % s; j = y.astype(np.int32) % s; f = x - np.floor(x); g = y - np.floor(y); a = (i + 1) % s; b = (j + 1) % s
    return (n[j, i] * (1 - f) + n[j, a] * f) * (1 - g) + (n[b, i] * (1 - f) + n[b, a] * f) * g


# ---------------------------------------------------------------- hair, arms, tassels: cut-outs on bones
class Chain:
    def __init__(self, name, n, pad, soft):
        self.img = G['layer'][name]; bones = np.array(G['joints']['bones'][name], float) - (OX, OY)
        self.rest, self.s = smooth(bones, n); self.u = self.s / self.s[-1]; d = np.gradient(self.rest, self.s, axis=0); self.ang = np.unwrap(np.arctan2(d[:, 1], d[:, 0])); self.pad, self.wide = pad, soft

    def line(self, bend):
        a = self.ang + bend; ds = np.diff(self.s); m = (a[1:] + a[:-1]) / 2
        return np.vstack([self.rest[:1], self.rest[0] + np.cumsum(np.stack([np.cos(m) * ds, np.sin(m) * ds], 1), 0)])

    def tip(self, bend):
        return self.line(bend)[-1]

    def draw(self, im, bend, x, y, shade=0.):
        p = self.line(bend)
        lo = np.minimum(p.min(0), self.rest.min(0)) - self.pad; hi = np.maximum(p.max(0), self.rest.max(0)) + self.pad
        x0, y0 = max(0, int(lo[0]) + OX), max(0, int(lo[1]) + OY); x1, y1 = min(SW, int(hi[0]) + OX + 8), min(SH, int(hi[1]) + OY + 8)
        x = x[y0:y1, x0:x1]; y = y[y0:y1, x0:x1]; h, w = x.shape; qx, qy = sized(x, w // 3, h // 3), sized(y, w // 3, h // 3)
        d = (qx[..., None] - p[:, 0].astype(np.float32)) ** 2 + (qy[..., None] - p[:, 1].astype(np.float32)) ** 2
        g = np.exp(-(d - d.min(-1, keepdims=True)) / (2 * self.wide ** 2)); g /= g.sum(-1, keepdims=True)          # every place follows the bones near it
        c, s = np.cos(bend).astype(np.float32), np.sin(bend).astype(np.float32); rx, ry = qx[..., None] - p[:, 0].astype(np.float32), qy[..., None] - p[:, 1].astype(np.float32)
        sx = (g * (self.rest[:, 0].astype(np.float32) + c * rx + s * ry)).sum(-1); sy = (g * (self.rest[:, 1].astype(np.float32) - s * rx + c * ry)).sum(-1)
        sx, sy = sized(sx - qx, w, h) + x, sized(sy - qy, w, h) + y
        part = im[y0:y1, x0:x1]
        if shade:          # soft shadow of hair on what lies below
            under = sample(self.soft, (sx - 9 * K + OX) / 4, (sy - 12 * K + OY) / 4); part[..., :3] *= (1 - shade * under * G['layer']['body'][y0:y1, x0:x1, 3])[..., None]
        l = sample(self.img, sx + OX, sy + OY); part *= 1 - l[..., 3:]; part += l
        return p[-1] - self.rest[-1]

    def shadow(self):
        self.soft = blur(sized(self.img[..., 3], SW // 4, SH // 4, cv2.INTER_AREA), 2.5); return self


def wind(u, lag):
    return np.sin(TAU * u - lag) + .38 * np.sin(TAU * 2 * u - lag * 1.7 + .9) + .13 * np.sin(TAU * 5 * u - lag * 3)


def w_(n, p, u=U0):
    return np.sin(TAU * n * u + p)


def rest_bends():
    """The bends of the still drawing."""
    q = {n: c.u for n, c in G['chain'].items()}; b = {}
    b['arm-far'] = .016 * w_(2, -.8) * step(.02, .25, q['arm-far']) + .020 * w_(1, .8) * step(.35, .62, q['arm-far'])
    b['arm-near'] = -.013 * w_(2, -.5) * step(.02, .25, q['arm-near']) + .024 * w_(1, .2) * step(.33, .6, q['arm-near']) + .02 * w_(1, 1.4) * step(.72, .9, q['arm-near'])
    for n, s in (('tassel-near', 0), ('tassel-far', .8)):
        a = q[n]; b[n] = .10 * (np.sin(TAU * 2 * U0 - .6 - s - a * 1.1) + .4 * np.sin(TAU * 3 * U0 - s - a * 1.6)) * step(0, .35, a)
    b['lock-left'] = .17 * q['lock-left'] ** .8 * (wind(U0, .4 + 1.3 * q['lock-left']) + .35)
    b['lock-right'] = .14 * q['lock-right'] ** .8 * (wind(U0, .9 + 1.3 * q['lock-right']) + .1)
    a = q['braid']; b['braid'] = .135 * step(.05, .5, a) * (wind(U0, .5 + 2.6 * a) - .25) * (1 + .5 * a)
    return b


# what each part does in the loop, before it is scaled to its limit; zero at moment 0
def lag_swing(n, u, lag):
    return np.sin(TAU * n * u - lag) - np.sin(-lag)


SHAPE = {
    'braid': lambda u, q: step(.05, .6, q) * (lag_swing(1, u, 2.0 * q) + .30 * lag_swing(2, u, 3.0 * q + .9)) * (1 + .5 * q),
    'lock-left': lambda u, q: q ** .8 * (lag_swing(1, u, .4 + 1.3 * q) + .35 * lag_swing(2, u, 1.0 + 2 * q)),
    'lock-right': lambda u, q: q ** .8 * (lag_swing(1, u, .9 + 1.3 * q) + .35 * lag_swing(2, u, 1.6 + 2 * q)),
    'tassel-near': lambda u, q: step(0, .35, q) * (lag_swing(2, u, .6 + 1.1 * q) + .3 * lag_swing(3, u, 1.6 * q)),
    'tassel-far': lambda u, q: step(0, .35, q) * (lag_swing(2, u, 1.4 + 1.1 * q) + .3 * lag_swing(3, u, .8 + 1.6 * q)),
    'arm-near': lambda u, q: np.sin(TAU * u) * step(.02, .3, q) * .7 + np.sin(TAU * 2 * u) * step(.4, .8, q) * .3,
    'arm-far': lambda u, q: -np.sin(TAU * u) * step(.02, .3, q) * .7 + np.sin(TAU * 2 * u) * step(.4, .8, q) * .2,
}
TIP = {'braid': 14.5, 'lock-left': 5., 'lock-right': 6., 'tassel-near': 11., 'tassel-far': 9., 'arm-near': 5., 'arm-far': 4.5}          # card pixels at the tip, at most


def scales():
    """How strong each shape has to be so that its tip goes TIP pixels from rest and no joint of an arm turns more than the rule says."""
    G['amp'] = {}
    for n, c in G['chain'].items():
        rest = G['rest'][n]; home = c.tip(rest); us = np.arange(90) / 90
        far = max(np.hypot(*(c.tip(rest + .02 * SHAPE[n](u, c.u)) - home)) for u in us) * PART
        a = .02 * TIP[n] / far
        if n.startswith('arm'):
            a = min(a, np.radians(kit.LIMB_TURN) * .95 / max(np.abs(SHAPE[n](u, c.u)).max() for u in us))
        G['amp'][n] = a
        G.setdefault('measured', {})[n] = (max(np.hypot(*(c.tip(rest + a * SHAPE[n](u, c.u)) - home)) for u in us) * PART, np.degrees(a * max(np.abs(SHAPE[n](u, c.u)).max() for u in us)))


THROW = {'braid': -38., 'lock-left': 9., 'lock-right': 11., 'tassel-near': 26., 'tassel-far': -18.}          # card pixels the blast throws each tip; sign: which way


def blown(n, q):
    """Which places of a chain the blast moves, and how much each."""
    return step(.05, .6, q) * (1 + .5 * q) if n == 'braid' else step(0, .4, q)


def throws():
    """The bend that throws each tip THROW pixels from rest."""
    G['throw'] = {}
    for n, far in THROW.items():
        c = G['chain'][n]; rest = G['rest'][n]; home = c.tip(rest); sign = np.sign(far)
        one = np.hypot(*(c.tip(rest + sign * .05 * blown(n, c.u)) - home)) * PART
        G['throw'][n] = sign * .05 * abs(far) / one


def thrown(f, n, q):
    """The blast of the release throws what hangs loose: a push out and a swing that dies away. In bend angle."""
    t = (f - 25) / 36
    if t <= 0 or f >= kit.ENTRANCE or n not in THROW: return 0.
    env = float(step(0, .2, t) * (1 - step(.45, 1.6, t)))
    osc = np.cos(TAU * 1.15 * np.maximum(t - .2, 0) - q * 1.4 * float(step(.2, .6, t))) * .8 + .2          # the tip lags behind
    return G['throw'][n] * env * osc * blown(n, q)


# ---------------------------------------------------------------- the face: eyelids
EYES = [dict(x=[241, 246, 250, 256, 262, 268, 274, 279], o=[322, 322.5, 321, 320, 320, 322, 326, 331], c=[341, 341, 341, 341, 341, 339.5, 337, 335]),
        dict(x=[319, 324, 330, 337, 345, 355, 365, 372, 382], o=[319, 313, 308, 304, 302, 302, 303, 304, 299], c=[328, 327, 326, 326, 327, 326, 321.5, 317, 313])]


def lids(c):
    """The body's picture with the eyelids at c: 0 open, 1 shut. The lid slides down over the eye, the lashes ride on it."""
    x0, x1, y0, y1 = 228, 396, 275, 354          # old places
    body, shut = G['layer']['body'], G['shut']
    y, x = np.mgrid[y0:y1, x0:x1].astype(np.float32); base = body[y0 + OY:y1 + OY, x0 + OX:x1 + OX].copy()
    for e in EYES:
        xs = np.array(e['x'], float); o = np.interp(x[0], xs, e['o']).astype(np.float32); z = np.interp(x[0], xs, e['c']).astype(np.float32)
        side = step(xs[0], xs[0] + 9, x) * (1 - step(xs[-1] - 7.5, xs[-1], x)); lid = o + (z - o) * c; top = o - 15; lash = 6.; d = lid - y
        def far(edge): return np.where(d < lash, edge - d, edge - lash - (d - lash) * (edge - lash - top) / np.maximum(lid - lash - top, 1))
        one = sample(body, x + OX, far(o) + OY); two = sample(shut, x + OX, far(z) + OY); wt = step(.04, .32, c); moved = one * (1 - wt) + two * wt
        m = (step(-.8, .5, d) * step(0, 3, y - top) * side)[..., None] * min(1, c * 12); base = base * (1 - m) + moved * m
        rest = (step(.72, 1, c) * side * step(0, 3, y - top) * (1 - step(15, 21, y - z)))[..., None]; base = base * (1 - rest) + sample(shut, x + OX, y + OY) * rest
    out = body.copy(); out[y0 + OY:y1 + OY, x0 + OX:x1 + OX] = base; return out


# ---------------------------------------------------------------- the fire of the fists (flat colours, the shape of the painted flame)
def fire(im, uf, x, y, power, cool=0.):
    """Flames round a fist with hard clean edges; x, y are places in the picture of the near fist (old places)."""
    show = (x > -60) & (x < 360) & (y > 1200 - 440 * min(power, 2.4) - 90) & (y < 1330)          # wide: nothing of a flame is cut off
    js, is_ = np.where(show.any(1))[0], np.where(show.any(0))[0]
    if len(js) == 0 or len(is_) == 0: return
    c = (slice(js[0], js[-1] + 1), slice(is_[0], is_[-1] + 1)); x, y = x[c], y[c]; rise = step(1230, 930, y); hold = np.exp(-.5 * (((x - 98) / 52) ** 2 + ((y - 1190) / 52) ** 2) ** 2)
    v = 0; y2 = 1235 - (1235 - y) / power
    wide = 1 + .22 * (power - 1); x = 98 + (x - 98) / wide
    for i, o in enumerate((0., .5)):
        q = (uf * 7 + o) % 1; dq = (q - .5) * 64; k = 3 + 7 * rise
        sx = x + k * np.sin(y / 19 + TAU * 8 * uf + i * 2) + k * .5 * np.sin(y / 9 + x / 21 + TAU * 13 * uf); v = v + (1 - abs(2 * q - 1)) * sample(G['flame'], sx + OX, y2 + dq * (1 - .8 * hold) + OY)
    n = tile(G['n1'], x / 170, y / 210 + 5 * uf) * .6 + tile(G['n2'], x / 105 + .3, y / 150 + 9 * uf) * .4
    v = v + (n - .5) * .34 * step(.05, .3, v) + ((power - 1) * .10 - cool) * step(.05, .2, v); a = step(.36, .44, v)[..., None]; e = step(.44, .53, v)[..., None]; g = step(.70, .78, v)[..., None]
    hot = step(.84, .93, v)[..., None]; col = EDGE * (1 - e) + e * (CORAL * (1 - g) + (GOLD * (1 - hot) + PALE * hot) * g)
    im[c] = im[c] * (1 - a) + np.dstack([col, np.ones(a.shape[:2], np.float32)]) * a


# ---------------------------------------------------------------- the dragon
# Its way round her in the entrance: out of the near fist, down, low in front of her legs to the right, up the far side, over her
# head, down to its head's place. On the low stretch it flies to the right, so there it is turned over (its horns stay up).
FLIGHT = [(153, 938), (180, 1062), (285, 1165), (430, 1188), (535, 1135), (600, 1010), (618, 860), (624, 640), (612, 420), (568, 250), (470, 132), (330, 105), (205, 140), (100, 232), (45, 338)]


def spine_at(way, sig, at):
    p = np.stack([np.interp(at, sig, way[:, i]) for i in (0, 1)], 1)
    d = G['tan'] if way is G['way'] else G['ftan']
    t = np.stack([np.interp(at, sig, d[:, i]) for i in (0, 1)], 1); t /= np.maximum(np.hypot(*t.T), 1e-6)[:, None]
    return p, t


def dragon_points(f, uf, calm):
    """Middle line of the dragon, from head to tail: places, size across, how much it shows, how much it is in front of her,
    and the place along the painted strip."""
    way, sig, L = G['way'], G['sig'], G['sig'][-1]
    s = np.arange(0, 1996, 6.)
    u, _ = kit.moment(f)
    # ---- the place of rest, with the slow sway of the loop (zero at moment 0)
    top = L + 3.0 * calm * (np.sin(TAU * u + 1) - np.sin(1))
    lead = 7 * np.sin(TAU * U0 + 1)
    at = top - s + lead          # the still drawing has the head this far on
    at = np.clip(at, 0, L)
    p, t = spine_at(way, sig, at); nrm = np.stack([-t[:, 1], t[:, 0]], 1)
    amp = 4 + 7 * step(120, 700, s)
    wave = amp * np.sin(s / 170 + TAU * U0) + 5 * np.sin(TAU * U0 + .4)
    sway = .30 * calm * (amp * (np.sin(s / 170 + TAU * (U0 + u)) - np.sin(s / 170 + TAU * U0)) + 5 * (np.sin(TAU * (U0 + u) + .4) - np.sin(TAU * U0 + .4)))
    p = p + nrm * (wave + sway)[:, None]
    show = step(-9, 25, top - s + lead)
    size = np.ones(len(s)); front = np.zeros(len(s))
    up = np.ones(len(s))            # 1 the painted side up, 0 turned over, between: both are drawn, one fading into the other
    if f >= kit.ENTRANCE: return p, size, show, front, up

    fist = np.array(NEAR_FIST)
    if f < 27:
        # ---- gather: it pours back into the near fist, tail first, on a turning way
        late = 8 * (1 - s / 1995)
        g = step(2 + late, 17 + late, np.full(len(s), float(f)))
        turn = 2.3 * g ** 1.6
        d = p - fist; c, sn = np.cos(turn), np.sin(turn)
        d = np.stack([c * d[:, 0] - sn * d[:, 1], sn * d[:, 0] + c * d[:, 1]], 1)
        p = fist + d * ((1 - g ** 1.3)[:, None])
        size = size * (1 - .88 * g)
        show = show * (1 - step(.86, 1.0, g))
        front = step(.58, .62, g)
        return p, size, show, front, up

    # ---- release and settle: it bursts out of the fist, goes round her, and lies down in its place
    fway, fsig = G['fway'], G['fsig']; FL = fsig[-1]
    t_ = np.clip((f - 27) / 36, 0, 1)
    head = FL * (1 - (1 - t_) ** 2.1)          # fast out of the fist, soft at the end
    fat = head - s
    q, tq = spine_at(fway, fsig, np.clip(fat, 0, FL)); qn = np.stack([-tq[:, 1], tq[:, 0]], 1)
    q = q + qn * (np.sin(s / 120 - f * .55) * 22 * step(100, 500, s) * (1 - step(52, 76, np.full(len(s), float(f)))))[:, None]
    fshow = step(-4, 50, fat)
    near = step(20, 60, fat) * (1 - step(G['front_end'] - 8, G['front_end'] + 8, fat))          # the low stretch in front of her
    cut = float(step(38, 54, f)) * (G['front_end'] + 190)
    thin = step(cut - 170, cut, fat) if cut > 0 else np.ones(len(s))          # the tail grows thin and leaves that stretch before it lies down
    fsize = np.clip(.22 + np.maximum(fat, 0) / 330, 0, 1) * (1 + .14 * near)
    roll = step(G['front_end'] - 30, G['front_end'] + 170, fat)          # turns back over as it goes up the far side
    m = step(50 + 14 * s / 1995, 74 + 14 * s / 1995, np.full(len(s), float(f)))
    pos = q * (1 - m)[:, None] + p * m[:, None]
    wide = fsize * thin * fshow * (1 - m) + size * show * m          # what comes and goes does so by its width: nothing is see-through
    seen = np.where(m >= 1, show, step(.05, .2, wide))
    return pos, np.where(m >= 1, size, wide), seen, near * step(.05, .25, thin) * (1 - step(.0, .06, m)), roll * (1 - step(0, .5, m)) + up * step(0, .5, m)


def dragon_net(uf, pos, size, show, front, side_):
    """The painted strip as a net of points laid along the dragon's middle line, as Tools/moving.py does it for the game.
    Gives the places on the strip (columns, rows, 2), where each is on the card, and its strength and share in front."""
    pos = pos.copy(); tg = np.gradient(pos, axis=0); tg /= np.maximum(np.hypot(*tg.T), 1e-3)[:, None]          # head to tail
    k = np.ones(9) / 9; tg = np.stack([np.convolve(np.pad(tg[:, i], 4, 'edge'), k, 'valid') for i in (0, 1)], 1); tg /= np.maximum(np.hypot(*tg.T), 1e-3)[:, None]
    n = len(pos); s = np.arange(n) * 6.
    cols, rows = G['cols'], G['rows']                                              # places on the strip
    sx, sy = np.meshgrid(cols, rows, indexing='ij'); vt = 252 - sy; a = sx - 28
    out = step(26, 95, np.abs(vt)) * step(230, 420, a); body = step(250, 420, a)
    v = vt - body * 1.2 * np.sin(a / 40 + TAU * 3 * uf) - (1 - body) * step(20, 60, -vt) * 5 * np.sin(a / 40 - TAU * 2 * uf)
    v = v * (1 + out * (.13 * np.sin(a / 60 + TAU * 2 * uf) + .05 * np.sin(a / 31 + TAU * 4 * uf + np.sign(vt))))
    along = a - out * (6 * np.sin(a / 45 + TAU * 2 * uf) + 2 * np.sin(a / 24 + TAU * 3 * uf))
    at = np.clip(along, 0, s[-1])
    get = lambda q: np.interp(at, s, q)
    px, py, tx, ty = get(pos[:, 0]), get(pos[:, 1]), get(tg[:, 0]), get(tg[:, 1])
    ln = np.maximum(np.hypot(tx, ty), 1e-3); tx, ty = tx / ln, ty / ln
    size_, show_, front_ = get(size), get(show), get(front)
    across = 1.12 * (1 + .16 * step(330, 600, a)) * np.maximum(size_, .06) * side_
    over_ = (along - at) * np.maximum(size_, .06); up = v * across          # the nose reaches past the first point
    xy = np.stack([px + tx * over_ + ty * up, py + ty * over_ - tx * up], -1)
    return np.stack([sx, sy], -1), xy, show_, front_


def dragon(f, uf, calm):
    """The dragon drawn alone: colour times cover and cover, and the same for the part that is in front of her (or None)."""
    pos, size, shown, infront, up = dragon_points(f, uf, calm)
    nets = []
    for side, weight in ((-1, 1 - step(.5, 1, up)), (1, step(0, .5, up))):
        if (shown * weight).max() > .002: nets.append(dragon_net(uf, pos, size, shown * weight, infront, side))
    front = infront
    full = np.zeros((H, W, 4), np.float32); fore = np.zeros((H, W, 4), np.float32); any_front = front.max() > .001
    used = G['used']; group = 4
    if not nets: return full, None
    for end, (uv, xy, show, front_) in [(e, net) for e in range(nets[0][0].shape[0] - 1, 0, -group) for net in nets]:          # from the tail to the head, so that the head lies on top
        cells = [(i, j) for i in range(max(0, end - group), end) for j in range(uv.shape[1] - 1) if used[i, j] and show[i:i + 2, j:j + 2].max() > .002]
        if not cells: continue
        i0 = min(c[0] for c in cells); corners = xy[i0:end + 1].reshape(-1, 2)
        lo = np.floor(corners.min(0)).astype(int); hi = np.ceil(corners.max(0)).astype(int) + 1
        x0, y0 = max(0, lo[0]), max(0, lo[1]); x1, y1 = min(W, hi[0]), min(H, hi[1])
        if x1 <= x0 or y1 <= y0: continue
        maps = np.full((y1 - y0, x1 - x0, 4), -10., np.float32); maps[..., 2:] = 0
        for i, j in cells:
            q = ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))
            for tri in ((q[0], q[1], q[2]), (q[0], q[2], q[3])):
                p = np.array([xy[t] for t in tri]); val = np.array([[*uv[t], show[t], front_[t]] for t in tri], np.float32)
                bx0, by0 = max(x0, int(p[:, 0].min())), max(y0, int(p[:, 1].min())); bx1, by1 = min(x1, int(p[:, 0].max()) + 2), min(y1, int(p[:, 1].max()) + 2)
                if bx1 <= bx0 or by1 <= by0: continue
                (ax, ay), (bx, by), (cx, cy) = p; det = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
                if abs(det) < 1e-4: continue
                gx, gy = kit.X[by0:by1, bx0:bx1], kit.Y[by0:by1, bx0:bx1]
                wa = ((by - cy) * (gx - cx) + (cx - bx) * (gy - cy)) / det; wb = ((cy - ay) * (gx - cx) + (ax - cx) * (gy - cy)) / det; wc = 1 - wa - wb
                inside = (wa >= -.001) & (wb >= -.001) & (wc >= -.001)
                if not inside.any(): continue
                part = maps[by0 - y0:by1 - y0, bx0 - x0:bx1 - x0]
                part[inside] = np.stack([wa[inside], wb[inside], wc[inside]], 1).astype(np.float32) @ val
        l = sample0(G['strip'], maps[..., 0], maps[..., 1]) * np.clip(maps[..., 2:3], 0, 1)
        l[..., :3] = l[..., :3] * .94 + l[..., 3:] * np.array([.30, .17, .15], np.float32) * .06          # paler in the light behind her
        part = full[y0:y1, x0:x1]; part *= 1 - l[..., 3:]; part += l
        if any_front:
            lf = l * np.clip(maps[..., 3:4], 0, 1); part = fore[y0:y1, x0:x1]; part *= 1 - l[..., 3:]; part += lf
    return full, (fore if any_front else None)


# ---------------------------------------------------------------- ground and small pictures
def ground():
    """Nearly black wine red, deep blood red below, a few large flat drifts of smoke, lighter behind her. It never moves."""
    X, Y = kit.X, kit.Y; r = np.hypot((X - 380) / 560, (Y - 480) / 860)
    im = np.array([.050, .010, .030], np.float32) + step(150, 1280, Y)[..., None] * np.array([.190, .012, .018], np.float32) + (1 - step(.0, 1.25, r))[..., None] * np.array([.075, .010, .014], np.float32)
    for k, (h, a, l) in enumerate(((330, 70, .035), (620, 90, .030), (930, 80, .040), (1160, 60, .030))):
        c = h + a * np.sin(X / 210 + k * 1.9 + TAU * U0) + .4 * a * np.sin(X / 95 + k * 2.7 - TAU * U0); t = 46 + 26 * np.sin(X / 160 + k + TAU * U0)
        im = im + (step(-t - 3, -t + 3, Y - c) * (1 - step(t - 3, t + 3, Y - c)) * l * (1 - .7 * step(.5, 1.3, r)))[..., None] * np.array([.95, .10, .12], np.float32)
    return im.astype(np.float32)


def leaf(im, cx, cy, r, ang, a):
    """A small flat flame leaf, 2 r long to each side (the embers of the card)."""
    r = min(r, 6.8)
    b = int(r * 2.4) + 3; i0, i1, j0, j1 = max(0, int(cx) - b), min(W, int(cx) + b), max(0, int(cy) - b), min(H, int(cy) + b)
    if i1 <= i0 or j1 <= j0 or a <= .004 or r < .8: return
    x, y = kit.X[j0:j1, i0:i1] - cx, kit.Y[j0:j1, i0:i1] - cy; c, s = np.cos(ang), np.sin(ang); u, v = (x * c + y * s) / (r * 2), (y * c - x * s) / r
    d = np.abs(v + .35 * (u * u - .4)) - .46 * np.clip(1 - u * u, 0, 1) * (1 - .35 * u); m = (1 - step(-.6 / r, .6 / r, d)) * (np.abs(u) < 1) * a; e = step(-1.9 / r, -.6 / r, d)[..., None]
    im[j0:j1, i0:i1] = im[j0:j1, i0:i1] * (1 - m[..., None]) + m[..., None] * ((1 - e) * GOLD + e * CORAL)


def clear_of_face(x, y):
    return float(step(.9, 1.35, np.hypot((x - 325) / 150, (y - 275) / 170)))


def petal_places(u, near):
    """The embers of the loop at moment u."""
    for x, y, rise, off, rate, r, sway, ph, sw, nr in G['petals']:
        if nr != near: continue
        q = ((U0 + u) * rate + off) % 1
        px, py = x + 60 * q + sway * np.sin(TAU * sw * (U0 + u) + ph), y - rise * q
        yield px, py, r * (1.5 if near else 1) * (1 - .35 * q), -.9 + .7 * np.sin(TAU * sw * (U0 + u) + ph), np.sin(np.pi * q) ** .6, x + 60 * q, y - rise * q


def petals(im, f, near):
    u, _ = kit.moment(f)
    more = 1. if near else .85
    if f >= kit.ENTRANCE:
        for px, py, r, a, al, bx, by in petal_places(u, near):
            leaf(im, px, py, r, a, more * al * (clear_of_face(bx, by) if near else 1))
        return
    if f < 26:          # gather: the embers that are there are drawn into the near fist
        g = float(step(2, 24, f))
        for i, (px, py, r, a, al, bx, by) in enumerate(petal_places(0, near)):
            gg = g ** (1.0 + (i % 4) * .25)
            fx, fy = NEAR_FIST
            dx, dy = px - fx, py - fy; t = 1.6 * gg
            dx, dy = (np.cos(t) * dx - np.sin(t) * dy) * (1 - gg), (np.sin(t) * dx + np.cos(t) * dy) * (1 - gg)
            leaf(im, fx + dx, fy + dy, r * (1 - .5 * gg), a + 2 * gg, more * al * (1 - float(step(.8, 1, gg))) * (clear_of_face(fx + dx, fy + dy) if near else 1))
    elif f > 60:          # settle: the loop's embers come back, already on their way
        k = float(step(60, 86, f))
        for px, py, r, a, al, bx, by in petal_places(u, near):
            leaf(im, px, py, r, a, more * al * k * (clear_of_face(bx, by) if near else 1))


# ---------------------------------------------------------------- the big effect of the entrance
def glow(im, x, y, r, colour, strength):
    if strength > .004: kit.sprite(im, 'dot', x, y, r, r, colour=colour, strength=strength, light=True)


def pulse_in_out(f, a, b, c, d):
    """0, up from a to b, stays, down from c to d."""
    return float(step(a, b, f) * (1 - step(c, d, f)))


def ground_ring(im, f, front):
    """A ring of fire that runs out along the ground from under her. Coloured in flat bands like the flames of her fists:
    front, the near half of the ellipse; else the far half."""
    t = (f - 25) / 34
    if t <= 0 or t >= 1: return
    cx, cy = ROOT_OF_RING
    rx = 60 + 370 * (1 - (1 - t) ** 2.2); ry = rx * .21
    fade = float(step(0, .10, t) * (1 - step(.62, 1.0, t)))
    tall = (150 if front else 118) * float(step(0, .16, t)) * (1 - .55 * t) * (1 - .75 * float(step(.45, 1.0, t)))
    x0, x1 = max(0, int(cx - rx - 40)), min(W, int(cx + rx + 40)); y0, y1 = max(0, int(cy - ry - tall * 1.6)), min(H, int(cy + ry + 30))
    if x1 <= x0 or y1 <= y0 or tall < 6: return
    x, y = kit.X[y0:y1, x0:x1], kit.Y[y0:y1, x0:x1]
    q = np.clip((x - cx) / rx, -1, 1); arc = np.arccos(q) * (rx * .8 + 60); rise_ = np.sqrt(np.maximum(1 - q * q, 0))
    base = cy + (ry if front else -ry) * rise_
    up = np.maximum(base - y, 0) / tall; clock = f / 30
    lean = np.clip(up, 0, 2)
    n1 = tile(G['n1'], arc / 260 + .08 * np.sin(y / 23 + clock * 9) + (0 if front else .37), y / 300 + clock * 1.7)
    n2 = tile(G['n2'], arc / 118 + .11 * lean, y / 170 + clock * 2.9)
    lick = n1 * .62 + n2 * .38
    v = .90 - up * (1.45 - 1.9 * (lick - .5)) + (lick - .5) * 1.35
    v = v * (1 - step(rx - 30, rx + 8, np.abs(x - cx)))
    a = (step(.36, .44, v) * (1 - step(2, 16, y - base + 40 * (n2 - .5))))[..., None]          # a ragged foot; e = step(.44, .54, v)[..., None]; g = step(.68, .77, v)[..., None]; hot = step(.93, 1.06, v)[..., None]
    e = step(.44, .54, v)[..., None]; g = step(.68, .77, v)[..., None]; hot = step(.93, 1.06, v)[..., None]
    col = EDGE * (1 - e) + e * (CORAL * (1 - g) + (GOLD * (1 - hot) + PALE * hot) * g)
    part = im[y0:y1, x0:x1]; part *= 1 - a * fade; part += col * a * fade


def ring_light(im, f):
    """Flat rings of light out of the near fist: one is drawn in as it gathers, two run out at the release."""
    fx, fy = NEAR_FIST
    if 2 < f < 30:
        t = float(step(3, 25, f)); r = 330 * (1 - t) + 34
        kit.sprite(im, 'ring', fx, fy, r, r, colour=(1., .60, .18), strength=.62 * pulse_in_out(f, 3, 12, 20, 29))
    for start, size, strength in ((25, 880, .66), (30, 640, .42)):
        t = (f - start) / 22
        if 0 < t < 1:
            r = 30 + size * (1 - (1 - t) ** 2)
            kit.sprite(im, 'ring', fx, fy, r, r * .92, colour=(1., .66, .22), strength=strength * float(step(0, .27, t) * (1 - step(.3, 1, t))))


def embers_of_blast(im, f, front):
    """Sparks: drawn into the fists while they gather, thrown out at the release."""
    for i, (ang, speed, size, born, side, hand) in enumerate(G['sparks']):
        if (i % 3 == 0) != front: continue
        if i < 36:          # inward
            t = (f - 3 - born * 9) / 13
            if not 0 < t < 1: continue
            fx, fy = NEAR_FIST if hand < .62 else FAR_FIST
            far = (90 + speed * 260) * (1 - t ** 1.5)
            a = ang + 2.2 * t
            x, y = fx + np.cos(a) * far, fy + np.sin(a) * far
            al = float(step(0, .35, t) * (1 - step(.85, 1, t)))
            kit.sprite(im, 'ember', x, y, size * 1.5, size * 1.0, turn=a + 1.9, colour=(1., .70, .22), strength=al * (clear_of_face(x, y)))
        else:          # outward
            t = (f - 25 - born * 7) / (26 + 20 * speed)
            if not 0 < t < 1: continue
            fx, fy = NEAR_FIST if hand < .7 else FAR_FIST
            go = (1 - (1 - t) ** 2.4)
            far = 110 + speed * 560
            x, y = fx + np.cos(ang) * far * go, fy + np.sin(ang) * far * go * .9 + 120 * t * t - 60 * t
            al = float(step(0, .12, t) * (1 - step(.45, 1, t))) * clear_of_face(x, y)
            vx, vy = np.cos(ang) * (1 - t), np.sin(ang) * (1 - t) * .9 + .35 * t - .1
            leaf(im, x, y, size * (.55 + .3 * side) * (1 - .4 * t), np.arctan2(vy, vx), al)


# ----------------------------------------------------------------
def prepare():
    G['joints'] = json.loads((MOVING / 'joints.json').read_text())
    names = ('body', 'arm-near', 'arm-far', 'braid', 'lock-left', 'lock-right', 'tassel-near', 'tassel-far', 'eyes-closed', 'fire-near')
    G['layer'] = {n: kit.layer('lin', n) for n in names}
    b, e = G['layer']['body'], G['layer']['eyes-closed']; G['shut'] = e + b * (1 - e[..., 3:])
    G['flame'] = blur(G['layer']['fire-near'][..., 3], 2.6)
    G['n1'], G['n2'] = noise(3), noise(8, cells=5)
    spec = {'braid': (60, 140, 9.), 'arm-near': (26, 70, 26.), 'arm-far': (26, 66, 26.), 'lock-left': (14, 40, 9.), 'lock-right': (14, 40, 9.), 'tassel-near': (12, 34, 9.), 'tassel-far': (10, 30, 9.)}
    G['chain'] = {n: Chain(n, *spec[n]) for n in spec}
    for n in ('braid', 'lock-left', 'lock-right'): G['chain'][n].shadow()
    G['rest'] = rest_bends(); scales(); throws()
    G['strip'] = kit.layer('lin', 'dragon-straight')
    sh_, sw_ = G['strip'].shape[:2]; G['cols'] = np.linspace(0, sw_ - 1, 128); G['rows'] = np.linspace(0, sh_ - 1, 22)
    a = G['strip'][..., 3]; cx, ry = G['cols'].astype(int), G['rows'].astype(int)
    G['used'] = np.array([[a[max(0, ry[j] - 6):ry[j + 1] + 7, max(0, cx[i] - 10):cx[i + 1] + 11].max() > .004 for j in range(21)] for i in range(127)])
    d = G['joints']['dragon']
    G['way'], G['sig'] = smooth([*d['path'], (45, 338)], 700); t = np.gradient(G['way'], G['sig'], axis=0); G['tan'] = t / np.hypot(*t.T)[:, None]
    G['fway'], G['fsig'] = smooth(FLIGHT, 800); t = np.gradient(G['fway'], G['fsig'], axis=0); G['ftan'] = t / np.hypot(*t.T)[:, None]
    G['front_end'] = G['fsig'][np.hypot(*(G['fway'] - (600, 1010)).T).argmin()]
    G['ground'] = ground()
    y, x = np.mgrid[0:SH, 0:SW].astype(np.float32); G['x'], G['y'] = x - OX, y - OY          # old places of the sheet
    G['up'] = 1 - step(610, 850, G['y'] / K); G['chest'] = 1 - step(880, 1330, G['y'] / K)
    r = np.random.default_rng(4)
    G['petals'] = [(r.uniform(-40, W), r.uniform(.2, 1.05) * H, r.uniform(.3, .75) * H, r.uniform(0, 1), int(r.integers(1, 3)), r.uniform(3, 7.5), r.uniform(10, 30), r.uniform(0, TAU), int(r.integers(1, 4)), i % 5 == 0) for i in range(31)]          # at most 30 of them are seen at once
    r = np.random.default_rng(11)
    G['rand'] = r.uniform(0, 1, (64, 3))
    G['sparks'] = [(r.uniform(0, TAU), r.uniform(0, 1), r.uniform(4, 9), r.uniform(0, 1), r.uniform(0, 1), r.uniform(0, 1)) for _ in range(36)] + [(r.uniform(-TAU * .62, TAU * .12), r.uniform(0, 1), r.uniform(5, 9), r.uniform(0, 1), r.uniform(0, 1), r.uniform(0, 1)) for _ in range(84)]
    G['mend'] = 0.; G['mend'] = kit.still('lin') - frame(0)


def frame(f):
    u, calm = kit.moment(f); entering = f < kit.ENTRANCE
    uf = U0 + ((f / 90) % 1 if entering else u)          # the clock of the flames: U0 at picture 0, at picture 90 and at every new loop
    dim = pulse_in_out(f, 2, 24, 26, 52) if entering else 0.          # the hall grows dark while she gathers

    # ---- the ground, the dragon's light on it, the dragon
    im = G['ground'] * (1 - .24 * dim)
    drg, drg_front = dragon(f, uf, calm)
    cover = sized(drg[..., 3], W // 4, H // 4, cv2.INTER_AREA)
    lit = np.clip(cv2.dilate(cover, np.ones((3, 3), np.uint8)) * 1.3, 0, 1)
    wide = blur(lit, 11); light = sized(wide * (1 - sized(lit, W // 4, H // 4)), W, H)
    swell = 1 + .10 * calm * np.sin(TAU * 2 * u)          # the glow swells twice in a loop
    im = im + np.clip(light, 0, 1)[..., None] * np.array([.30, .035, .012], np.float32) * swell
    if entering:
        glow(im, *NEAR_FIST, 300, (.85, .24, .04), .55 * pulse_in_out(f, 4, 26, 32, 52))
        glow(im, *FAR_FIST, 190, (.85, .24, .04), .38 * pulse_in_out(f, 6, 26, 32, 52))
        glow(im, 360, 640, 760, (.62, .09, .03), .28 * pulse_in_out(f, 24, 36, 46, 84))
        ring_light(im, f)
    petals(im, f, False)
    im = im * (1 - drg[..., 3:]) + drg[..., :3]
    if entering:
        ground_ring(im, f, False)
        embers_of_blast(im, f, False)

    # ---- she: put together on a clear sheet of her own
    b = kit.closed(f, 'lin')
    breath_rest = .5 - .5 * np.cos(TAU * 2 * U0); late_rest = .5 - .5 * np.cos(TAU * 2 * U0 - .7)
    breath = breath_rest + (.5 - .5 * np.cos(TAU * 2 * u)) * calm          # .25 .. 1.25: 2.7 card pixels
    late = late_rest + (.5 - .5 * np.cos(TAU * 2 * u - .7) - .1176) * calm
    throw = pulse_in_out(f, 24, 30, 34, 70) if entering else 0.
    turn = .011 * np.sin(TAU * U0 + .6) + calm * .0068 * np.sin(TAU * u)
    if entering:
        turn += -.010 * throw
        breath = breath * (1 - throw) + 1.9 * throw
    x, y = G['x'], G['y']
    x = x - (x - 325) * .011 * breath * np.exp(-.5 * ((y / K - 960) / 150) ** 2)
    y = y + G['chest'] * 3.6 * breath + G['up'] * 1.3 * late
    x = x + G['up'] * (G['y'] - 475) * turn
    x, y = x.astype(np.float32), y.astype(np.float32)
    bend = {}
    for n, c in G['chain'].items():
        bend[n] = G['rest'][n] + calm * G['amp'][n] * SHAPE[n](u, c.u) + (thrown(f, n, c.u) if entering else 0.)
    if entering:          # the arms draw the power in and then let it go
        pull = pulse_in_out(f, 4, 22, 24, 34); push = pulse_in_out(f, 24, 31, 40, 70)
        for n, sgn in (('arm-near', 1), ('arm-far', -1)):
            c = G['chain'][n]; bend[n] = bend[n] + sgn * (-.012 * pull + .020 * push) * step(.02, .3, c.u)

    her = np.zeros((SH, SW, 4), np.float32)
    far = G['chain']['arm-far'].draw(her, bend['arm-far'], x, y)
    body = lids(b) if b else G['layer']['body']
    l = sample(body, x + OX, y + OY); her = her * (1 - l[..., 3:]) + l
    for n in ('tassel-near', 'tassel-far'): G['chain'][n].draw(her, bend[n], x, y)
    near = G['chain']['arm-near'].draw(her, bend['arm-near'], x, y)
    for n, sh in (('lock-left', .22), ('lock-right', .22), ('braid', .3)): G['chain'][n].draw(her, bend[n], x, y, sh)

    # ---- the fire of the fists
    flames = np.zeros((SH, SW, 4), np.float32)
    gather = pulse_in_out(f, 3, 25, 34, 66) if entering else 0.
    X, Y = G['x'], G['y']
    fire(flames, uf, (X - near[0]).astype(np.float32), (Y - near[1]).astype(np.float32), 1 + .85 * gather)
    fire(flames, uf + .31, (98 - (X - far[0] - 616) / .78).astype(np.float32), (1186 + (Y - far[1] - 1166) / .78).astype(np.float32), 1 + .7 * gather)
    her = her * (1 - flames[..., 3:]) + flames
    leap = pulse_in_out(f, 19, 29, 33, 50) if entering else 0.
    if leap > .01:          # behind her her own flames stand up high from both fists: the same flame, drawn larger
        tall = np.zeros((SH, SW, 4), np.float32); big = 1 + .9 * leap
        for off, px, py in ((.5, X - near[0], Y - near[1]), (.81, 98 - (X - far[0] - 616) / .78, 1186 + (Y - far[1] - 1166) / .78)):
            fire(tall, uf + off, (98 + (px - 98) / big).astype(np.float32), (1200 + (py - 1200) / big).astype(np.float32), 1 + .8 * leap, .15)
        tall = cv2.resize(tall, (W, int(round(SH * PART))), interpolation=cv2.INTER_AREA)[:H, :W]
        keep = float(step(0, .35, leap)) * step(300, 520, kit.Y)[..., None]          # and end below her face
        im = im * (1 - tall[..., 3:] * keep) + tall[..., :3] * keep
    small = np.clip(cv2.resize(her, (W, int(round(SH * PART))), interpolation=cv2.INTER_AREA), 0, 1)[:H, :W]
    im = im * (1 - small[..., 3:]) + small[..., :3]

    # ---- in front of her
    if drg_front is not None:
        im = im * (1 - drg_front[..., 3:]) + drg_front[..., :3]
    if entering:
        ground_ring(im, f, True)
        embers_of_blast(im, f, True)
        eye = pulse_in_out(f, 66, 74, 74, 89.9)          # the dragon's eye lights as it lies down
        if eye > 0:
            glow(im, 138, 232, 46, (1., .72, .30), .75 * eye)
            kit.sprite(im, 'star', 138, 232, 44 * eye + 4, 7, colour=(1., .92, .68), strength=.9 * eye)
    petals(im, f, True)
    if f < 7: im = im + G['mend'] * (1 - float(step(0, 7, f)))          # picture 0 is still.png itself
    return np.clip(im, 0, 1)


if __name__ == '__main__':
    kit.film(__file__, prepare, frame)
