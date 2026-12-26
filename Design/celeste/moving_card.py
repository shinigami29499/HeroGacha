"""moving_card.py <out folder> [frame numbers...]: moving main card of Celeste, a trial outside Unity.
Back to front: hall, light, halo, long hair, arm with the open hand, sleeve of the staff arm, body, tassel, staff, hand, magic circle, flower, petals.
Frames 0 to INTRO: eyes closed, sparks gather over her palm, the flower opens, the halo lights up, she opens her eyes.
After that everything repeats every LOOP frames. All places are pixels of 720 x 1280. The layers were painted from the main picture, prompts 34 and 35."""
import sys, glob, os
from multiprocessing import Pool
import numpy as np, cv2

W, H, FPS, INTRO, LOOP = 720, 1280, 60, 170, 360
TAU = 2 * np.pi
OUT = sys.argv[1] if len(sys.argv) > 1 else 'live'
FILES = dict(main='5c7a3965', full='606da443', arms='5ccf7da4', hall='44daf1fc', glow='b934d26e', shut='e6d9ddc3', body='21b59456')
WARM = np.array([1., .88, .66], np.float32)
Y, X = np.mgrid[0:H, 0:W].astype(np.float32)
S = {}


def load(k):
    a = cv2.imdecode(np.fromfile(glob.glob(f'F:/*{FILES[k]}_2K.png')[0], np.uint8), 1)[..., ::-1]; h = round(a.shape[0] * W / a.shape[1]); y = (h - H) // 2
    return cv2.resize(a, (W, h), interpolation=cv2.INTER_AREA)[y:y + H].astype(np.float32) / 255
def step(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)
def blur(a, s): return cv2.GaussianBlur(a, (0, 0), s)
def wide(m, r): return cv2.dilate(m.astype(np.float32), cv2.getStructuringElement(2, (2 * r + 1, 2 * r + 1)))
def thin(m, r): return cv2.erode(m.astype(np.float32), cv2.getStructuringElement(2, (2 * r + 1, 2 * r + 1)))
def poly(p, soft=.7):
    m = np.zeros((H, W), np.uint8); cv2.fillPoly(m, [(np.array(p) * 16).astype(np.int32)], 255, cv2.LINE_AA, 4); return blur(m.astype(np.float32) / 255, soft)
def over(im, l): im *= 1 - l[..., 3:]; im += l[..., :3]
def shine(im, g): im += (1 - np.clip(im, 0, 1)) * g
def take(l, x, y, edge=cv2.BORDER_REFLECT_101): return cv2.remap(l, x.astype(np.float32), y.astype(np.float32), cv2.INTER_CUBIC, borderMode=edge).clip(0, 1)
def turn(x, y, cx, cy, a):
    c, s = np.cos(a), np.sin(a); u, v = x - cx, y - cy; return cx + c * u + s * v, cy - s * u + c * v


def key(green):
    """Cut out of the green: plain colour, cover."""
    f = np.median(green[:60, :60].reshape(-1, 3), 0); e = f[1] - max(f[0], f[2]); a = np.clip((1 - (green[..., 1] - np.maximum(green[..., 0], green[..., 2])) / e) * 1.04 - .03, 0, 1)
    c = np.clip((green - (1 - a[..., None]) * f) / np.maximum(a[..., None], .05), 0, 1); c[..., 1] = np.minimum(c[..., 1], np.maximum(c[..., 0], c[..., 2])); return c, a


def spread(l, known, zone):
    """Carries the layer on into the zone: each place takes the nearest known one. So nothing opens when a part moves."""
    _, lab = cv2.distanceTransformWithLabels((known < .5).astype(np.uint8), cv2.DIST_L2, 5, labelType=cv2.DIST_LABEL_PIXEL)
    js, is_ = np.where(known >= .5); at = np.zeros(lab.max() + 1, np.int64); at[lab[js, is_]] = js * W + is_
    f = l.reshape(-1, 4)[at[lab]]; z = zone[..., None]; return (l * (1 - z) + blur(f, 1.2) * z).astype(np.float32)


def fit(c, main, seen, s):
    """Gives a layer the light of the main picture: slow differences only."""
    w = seen[..., None] + 1e-4; g = blur(main * w, s) / np.maximum(blur(c * w, s), 1e-4); n = blur(seen, s)[..., None]; g = np.clip(g, .4, 1.8); g = g * step(0, .02, n) + (1 - step(0, .02, n)); return np.clip(c * g, 0, 1)


LEFT = [(20, 395), (150, 395), (180, 495), (214, 540), (229, 566), (224, 610), (222, 676), (243, 690), (246, 715), (238, 745), (230, 772), (60, 780)]
SLEEVE = [(506, 640), (560, 634), (594, 622), (612, 652), (650, 690), (645, 880), (550, 930), (538, 912), (524, 880), (482, 800), (464, 740), (474, 668), (492, 660)]
HAND = [(440, 572), (520, 572), (520, 640), (536, 690), (560, 735), (520, 712), (486, 672), (448, 652)]
FLOWER = [(14, 303), (44, 236), (100, 244), (134, 212), (172, 258), (222, 258), (216, 308), (242, 342), (198, 366), (160, 376), (152, 390), (98, 388), (86, 372), (42, 347), (14, 314)]
HALO = (412., 183.)
ROOT = (130., 384.)                                                       # foot of the flower
EYES = [dict(x=[275, 279, 285, 290, 296, 303], o=[289, 286, 280, 277.5, 277, 285], c=[298, 297, 294.5, 293, 290, 288]),
        dict(x=[333, 339, 345, 352, 360, 368, 374, 381], o=[270, 265, 263, 263, 264, 267, 270, 270], c=[281, 281.5, 281.5, 281, 279.5, 276, 273, 271])]


def lids(l, c):
    """Eyelids at c: 0 open, 1 shut. The lid slides down over the eye, the lashes ride on it."""
    x0, x1, y0, y1 = 262, 392, 240, 312; x, y = X[y0:y1, x0:x1], Y[y0:y1, x0:x1]; base = l[y0:y1, x0:x1, :3].copy(); shut = S['shut']; openp = l[..., :3]
    for e in EYES:
        o = np.interp(x[0], e['x'], e['o']).astype(np.float32); z = np.interp(x[0], e['x'], e['c']).astype(np.float32); side = step(e['x'][0], e['x'][0] + 5, x) * (1 - step(e['x'][-1] - 4, e['x'][-1], x))
        lid = o + (z - o) * c; top = o - 11; lash = 7.; d = lid - y
        far = lambda edge: np.where(d < lash, edge - d, edge - lash - (d - lash) * (edge - lash - top) / np.maximum(lid - lash - top, 1))
        w = float(step(.04, .34, c)); moved = take(openp, x, far(o)) * (1 - w) + take(shut, x, far(z)) * w
        m = (step(-1.2, .8, d) * step(0, 3, y - top) * side)[..., None] * min(1, c * 12); base = base * (1 - m) + moved * m
        r = (step(.72, 1, c) * side * step(0, 3, y - top) * (1 - step(14, 20, y - z)))[..., None]; base = base * (1 - r) + shut[y0:y1, x0:x1] * r
    l = l.copy(); l[y0:y1, x0:x1, :3] = base; return l


def prepare():
    cv2.setNumThreads(1); main, full, arms, hall, glow, shut, body = (load(k) for k in ('main', 'full', 'arms', 'hall', 'glow', 'shut', 'body')); S['shut'] = shut
    fc, fa = key(full); ac, aa = key(arms); bc, ba = key(body); ba = ba * (1 - poly([(436, 676), (560, 648), (560, 712), (432, 712)])); inside = thin(fa > .98, 2)
    def paint(c, a, seen):                                                # the main picture itself inside, the fitted cut-out at the edges
        g = fit(c, main, seen * inside, 9); m = blur(thin(seen * inside > .9, 1), .8)[..., None]; return g * (1 - m) + main * m
    def lay(c, a):
        rim = blur(wide(a < .97, 2), .8)[..., None]; g = c.copy(); g[..., 1] = np.minimum(g[..., 1], (g[..., 0] + g[..., 2]) * .5); c = c * (1 - rim) + g * rim
        full_ = a > .6; z = wide(full_, 3) * (1 - full_)
        if full_.any(): c = spread(np.dstack([c, a]).astype(np.float32), full_.astype(np.float32), z)[..., :3]
        return np.dstack([c * a[..., None], a]).astype(np.float32)
    # ---- hall in the light of the main picture
    lights = wide(glow.max(-1) > .05, 14); clear = (1 - wide(fa > .02, 5)) * (1 - lights) * (np.hypot(X - 640, Y - 170) > 85)
    S['hall'] = blur(fit(hall, main, clear.astype(np.float32), 34), .6).astype(np.float32)
    mist = blur(step(.0, .03, S['hall'][..., 1] - S['hall'][..., 0]) * (Y < 1010) * (X > 190) * (X < 560), 3)[..., None]; S['hall'] = S['hall'] * (1 - mist) + mist * S['hall'].mean(-1, keepdims=True) * np.array([1.13, 1.0, .86], np.float32)
    # ---- masks of the parts
    dif = np.abs(arms - body).max(-1); left = poly(LEFT) * aa; hand = poly(HAND) * aa * step(.03, .10, blur(dif, 1.)); sleeve = poly(SLEEVE) * aa * (1 - poly(HAND))
    def edges(y0, y1, t):                                                  # the shaft is straight: both edges as measured lines
        ys, l, r_ = [], [], []
        for y in range(y0, y1, 3):
            m = 655 - (y - 170) * .3885; on = np.where(dif[y, int(m - 20):int(m + 20)] > t)[0]
            if len(on) > 8: ys.append(y); l.append(on[0] + int(m - 20)); r_.append(on[-1] + int(m - 20) + 1)
        def fit1(v):
            q = np.polyfit(ys, v, 1)
            for _ in range(4): k = np.abs(np.polyval(q, ys) - v) < 1.6; q = np.polyfit(np.array(ys)[k], np.array(v)[k], 1)
            return q
        return fit1(l), fit1(r_)
    a_, b_ = edges(960, 1270, .12); c_, d_ = edges(410, 565, .30); band = [(np.polyval(c_, 400), 400), (np.polyval(d_, 400), 400), (np.polyval(d_, 570), 570), (np.polyval(b_, 690), 690), (np.polyval(b_, 1300), 1300), (np.polyval(a_, 1300), 1300), (np.polyval(a_, 690), 690), (np.polyval(c_, 570), 570)]
    print('staff', np.round([a_, b_, c_, d_], 3).tolist()) if os.environ.get('SHOW') else None; shaft = poly(band, .6)
    rod = np.maximum(shaft * aa * step(392, 396, Y), aa * (1 - step(402, 406, Y)) * np.maximum(poly([(560, 75), (720, 75), (720, 268), (622, 300), (575, 262)]), poly([(588, 240), (640, 250), (584, 410), (530, 410)])))
    hand = blur(thin(wide(hand > .4, 5), 5), .8) * aa
    # ---- colours
    fig = paint(ac, aa, aa); under = fit(bc, main, (aa > .98) * (1 - wide(np.maximum(np.maximum(left, sleeve), np.maximum(rod, hand)) > .05, 3)), 9)
    gone = np.maximum(rod, hand); g = wide(gone > .05, 2); g = blur(g, .8)[..., None] * (ba > .9)[..., None]; bod = fig * (1 - g) + under * g
    al = np.where(gone > .05, ba, aa) * (1 - poly(LEFT)) * (1 - poly(SLEEVE) * (1 - poly(HAND))); S['body'] = lay(bod, al.astype(np.float32))
    # a limb reaches some way under what lies on it, with the same picture there: at rest no seam can be seen
    S['left'] = lay(fig, aa * np.maximum(poly(LEFT), wide(poly(LEFT), 9) * (al > .01) * (Y < 760))); S['sleeve'] = lay(fig, aa * np.maximum(poly(SLEEVE), wide(poly(SLEEVE), 9) * np.maximum(al > .01, hand > .01) * (1 - step(690, 705, Y))))
    S['hand'] = lay(fig, hand); S['rod'] = lay(fig, rod)
    # ---- long hair, carried on a little way under her body and arms
    hair = fa * (1 - aa); hc = paint(fc, fa, fa); hc[..., 1] = np.minimum(hc[..., 1], (hc[..., 0] + hc[..., 2]) * .52); l = lay(hc, hair); under_ = wide(aa > .03, 1); S['hair'] = spread(l, 1 - under_, under_ * wide(aa < .03, 24))
    # ---- right tassel: cloth painted over behind it
    t = poly([(366, 730), (384, 730), (392, 768), (380, 800), (376, 840), (374, 880), (366, 922), (338, 920), (344, 880), (354, 838), (358, 800), (357, 768)]) ; b8 = (np.clip(S['body'][..., :3], 0, 1) * 255).astype(np.uint8)
    clean = cv2.inpaint(b8, (wide(t > .1, 3) * 255).astype(np.uint8), 5, cv2.INPAINT_TELEA).astype(np.float32) / 255; ta = blur(thin(wide(step(.05, .11, np.abs(S['body'][..., :3] - clean).max(-1)) * t > .5, 2), 2), .7); S['tassel'] = lay(S['body'][..., :3], ta)
    k = blur(wide(t > .1, 2), 1.)[..., None]; S['body'][..., :3] = S['body'][..., :3] * (1 - k) + clean * k
    # ---- halo with its gap, flower
    a = np.degrees(np.arctan2(HALO[1] - Y, X - HALO[0])); r = np.hypot(X - HALO[0], Y - HALO[1]); gap = (a > .5) & (a < 47.5); fl = poly(FLOWER, 1.5)
    S['halo'] = (np.clip(glow - .02, 0, 1) * (r < 245)[..., None] * (1 - blur(gap.astype(np.float32), .8))[..., None] * (1 - step(60, 70, Y - 330))[..., None] * (1 - poly([(0, 212), (165, 212), (246, 300), (246, 430), (0, 430)]))[..., None]).astype(np.float32); S['ang'] = a % 360; S['r'] = r
    fc_ = np.clip(glow - .02, 0, 1) * fl[..., None]; S['flower'] = np.dstack([fc_, step(.05, .6, fc_.max(-1)) * .80]).astype(np.float32)
    # ---- magic circle seen from above
    n = 900; t = np.zeros((n, n), np.float32); c = n // 2
    for q, w in ((.97, 5), (.90, 3), (.62, 3), (.56, 2)): cv2.circle(t, (c, c), int(q * c), 1., w, cv2.LINE_AA)
    for o in (0, TAU / 8): cv2.polylines(t, [np.int32([(c + .9 * c * np.cos(o + i * TAU / 4), c + .9 * c * np.sin(o + i * TAU / 4)) for i in range(4)])], True, .75, 3, cv2.LINE_AA)
    for i in range(48): v = np.array([np.cos(i * TAU / 48), np.sin(i * TAU / 48)]); cv2.line(t, tuple(np.int32(c + .905 * c * v)), tuple(np.int32(c + (.965 if i % 4 else .80) * c * v)), .8, 3, cv2.LINE_AA)
    S['disc'] = t
    side = X < 330; dx, dy = X - np.where(side, 300, 440), Y - np.where(side, 330, 250); d = np.hypot(dx, dy); a = np.arctan2(dy, np.abs(dx)); n = np.maximum(d, 1); m = blur(np.where(side, 1., -1.).astype(np.float32), 30)
    S['wave'] = (d / 95 + 1.1 * np.sin(a * 5) + np.where(side, 0, 1.4)).astype(np.float32); g = step(20, 520, d) * (1 - .8 * np.exp(-((X - 455) / 60) ** 2 - ((Y - 730) / 90) ** 2)); S['wx'], S['wy'] = (g * -dy / n * m).astype(np.float32), (g * np.abs(dx) / n * .9).astype(np.float32)
    S['back'] = np.exp(-(np.hypot(X - 360, (Y - 330) / 1.25) / 235) ** 2)[..., None] * WARM; S['ray'] = np.arctan2(X - 400, Y + 260); S['rayv'] = (step(-60, 330, Y) * (1 - step(620, 1180, Y)) * .085).astype(np.float32)
    S['haze'] = blur(S['halo'], 7); S['ring'] = cv2.GaussianBlur(S['disc'], (0, 0), 1.6)
    R = np.random.default_rng(7)
    S['petals'] = [(R.uniform(-60, W), R.uniform(-.05, .95) * H, R.uniform(.3, .7) * H, R.uniform(), int(R.integers(1, 3)), R.uniform(2.6, 6), R.uniform(12, 34), R.uniform(0, TAU), int(R.integers(1, 4)), i % 4 == 0) for i in range(30)]
    S['dust'] = [(R.uniform(0, W), R.uniform(.05, 1) * H, R.uniform(40, 160), R.uniform(), R.uniform(.8, 1.9), R.uniform(0, TAU)) for i in range(60)]
    S['spark'] = [(R.uniform(0, TAU), R.uniform(70, 230), R.uniform(0, .45), R.uniform(1.4, 3.4), R.uniform(.5, 1.6)) for i in range(46)]
    S['burst'] = [(R.uniform(0, TAU), R.uniform(60, 300), R.uniform(3, 6.5), R.uniform(0, TAU), R.uniform(0, .25)) for i in range(26)]


def dot(im, x, y, r, a):
    """Small round light."""
    b = int(r * 4) + 2; i0, i1, j0, j1 = max(0, int(x) - b), min(W, int(x) + b + 1), max(0, int(y) - b), min(H, int(y) + b + 1)
    if i1 > i0 and j1 > j0 and a > 0:
        d = np.exp(-((X[j0:j1, i0:i1] - x) ** 2 + (Y[j0:j1, i0:i1] - y) ** 2) / (r * r))[..., None]; shine(im[j0:j1, i0:i1], d * a * WARM)


def leaf(im, x, y, r, ang, a, flat=1.):
    """Small petal of light with a brighter edge."""
    b = int(r * 3.4) + 3; i0, i1, j0, j1 = max(0, int(x) - b), min(W, int(x) + b), max(0, int(y) - b), min(H, int(y) + b)
    if i1 <= i0 or j1 <= j0 or a <= .004: return
    p, q = X[j0:j1, i0:i1] - x, Y[j0:j1, i0:i1] - y; c, s = np.cos(ang), np.sin(ang); u, v = (p * c + q * s) / (r * 2), (q * c - p * s) / (r * (.55 + .45 * abs(flat)))
    d = np.abs(v + .3 * (u * u - .4)) - .62 * np.clip(1 - u * u, 0, 1) * (1 - .35 * u); m = (1 - step(-.6 / r, .6 / r, d)) * (np.abs(u) < 1); g = np.exp(-(p * p + q * q) / (r * r * 5))
    shine(im[j0:j1, i0:i1], (a * (.22 * g + m * (.50 + .25 * step(-1.6 / r, -.4 / r, d))))[..., None] * np.array([1, .90, .76], np.float32))


def star(im, x, y, r, a):
    b = int(r * 1.2) + 2; i0, i1, j0, j1 = max(0, int(x) - b), min(W, int(x) + b), max(0, int(y) - b), min(H, int(y) + b)
    if i1 <= i0 or j1 <= j0 or a <= 0: return
    p, q = np.abs(X[j0:j1, i0:i1] - x) / r, np.abs(Y[j0:j1, i0:i1] - y) / r; m = 1 - step(.80, 1.0, np.sqrt(p) + np.sqrt(q)); shine(im[j0:j1, i0:i1], (m * a)[..., None] * np.array([1, .97, .88], np.float32))


def closed(f):
    if f < 118: return 1 - float(step(84, 118, f))
    v = 0.
    for s in (INTRO + 110, INTRO + 285):
        t = f - s
        if 0 < t <= 9: v = float(step(0, 9, t))
        elif 9 < t <= 12: v = 1.
        elif 12 < t < 30: v = 1 - float(step(12, 30, t))
    return v


def spring(t): t = np.clip(t, 0, 1); return float(1 - np.exp(-5.2 * t) * np.cos(7.2 * t) * (1 - t) ** 1.5) if t < 1 else 1.


def frame(f):
    u = (f - INTRO) / LOOP; w = lambda n, p=0.: float(np.sin(TAU * n * u + p)); born = float(step(40, 110, f)); lit = float(step(70, 150, f)); flash = float(step(40, 58, f) * (1 - step(58, 130, f)))
    pulse = .5 + .5 * w(2, .4)
    # ---- hall and the light behind her
    im = S['hall'].copy(); shine(im, S['back'] * (.04 + .16 * lit + .05 * pulse * lit))
    ang = S['ray'][::4, ::4]; ray = 0.
    for k, (c, b, n, p) in enumerate(((-.42, .050, 1, 0.), (-.22, .075, 2, 1.7), (-.02, .055, 1, 3.1), (.17, .085, 1, 4.6), (.36, .045, 2, 5.5))): ray = ray + np.exp(-((ang - c - .012 * w(1, p)) / b) ** 2) * (.55 + .45 * w(n, p))
    shine(im, (cv2.resize(ray.astype(np.float32), (W, H)) * S['rayv'] * (.35 + .65 * lit))[..., None] * WARM)
    for x, y, rise, off, rad, p in S['dust']:
        q = (u + off) % 1; dot(im, x + 9 * np.sin(TAU * u + p), y - rise * q, rad, .75 * np.sin(np.pi * q) ** 2 * (.55 + .45 * w(3, p)))
    petals(im, u, False)
    # ---- how the whole figure moves: chest breathes, head follows late, everything above the belt leans a little
    breath = .5 - .5 * np.cos(TAU * 2 * u); late = .5 - .5 * np.cos(TAU * 2 * u - .8); up = 1 - step(420, 700, Y); chest = 1 - step(560, 760, Y); lean = .006 * w(1, .6)
    x = X - (X - 330) * .010 * breath * np.exp(-.5 * ((Y - 540) / 80) ** 2) + up * (Y - 640) * lean; y = Y + chest * 2.6 * breath + up * 1.3 * late
    hx, hy = turn(x, y, 385, 390, .010 * w(1, 1.5) + .012 * (1 - float(step(84, 140, f)))); t = 1 - step(355, 440, Y - .12 * (X - 380)); x = x + (hx - x) * t; y = y + (hy - y) * t   # the head tilts on the neck
    # ---- halo: lights up from the gap round, then breathes and sways very little
    sx, sy = turn(X, Y, *HALO, .014 * w(1, 2.)); way = np.clip((lit * 1.25 * 330 - ((S['ang'] - 47) % 360)) / 60, 0, 1); k = (.16 + .84 * way) * (.90 + .10 * pulse)
    t = slice(0, 440); q = im[t]; k = k[t]; h = take(S['halo'], sx[t], sy[t]); ha = (step(.12, .75, h.max(-1)) * k)[..., None]; q *= 1 - ha; q += ha * np.array([1, .96, .87], np.float32)
    run = np.exp(-(((S['ang'][t] - 47 - 360 * u + 180) % 360 - 180) / 16) ** 2) * lit; shine(q, take(S['haze'], sx[t], sy[t]) * ((.20 + .18 * pulse) * k + .5 * run)[..., None] * WARM)
    # ---- long hair: a slow wave runs from the head to the tips
    ph = S['wave']; off = 11 * np.sin(TAU * u - ph) + 4.5 * np.sin(TAU * 2 * u - ph * 1.5 + 1) + 1.6 * np.sin(TAU * 4 * u - ph * 2.4)
    over(im, take(S['hair'], x + off * S['wx'], y + off * S['wy']))
    # ---- arm under the flower and sleeve: turn at the shoulder, the hem hangs behind
    bob = w(2, -.6); lift = .010 * bob + .020 * flash - .035 * (1 - born); ax, ay = turn(x, y, 232, 560, lift); hem = step(560, 770, ay) * (1 - step(190, 250, ax)); ax = ax + hem * (3.2 * np.sin(TAU * u - ay / 70) + 1.4 * w(3, 1)); over(im, take(S['left'], ax, ay))
    sw = step(650, 900, y); over(im, take(S['sleeve'], x + sw * (5 * np.sin(TAU * u - y / 90 + .5) + 1.6 * np.sin(TAU * 2 * u - y / 60)), y + sw * 1.2 * w(2, 1)))
    # ---- body, robe swings at the hem, ribbon flutters
    low = step(760, 1280, Y) ** 1.2; bx = x + low * (5.5 * np.sin(TAU * u - Y / 170 + X / 240) + 1.8 * np.sin(TAU * 2 * u - Y / 110)); rb = np.exp(-((X - 495) / 24) ** 2 - ((Y - 290) / 26) ** 2); by = y + rb * (3.2 * np.sin(TAU * 2 * u - X / 16) + 1.2 * w(5)); lk = np.exp(-((X - 240) / 14) ** 2 - ((Y - 425) / 42) ** 2); bx = bx + rb * 1.5 * w(3, 1) + lk * 2.6 * w(2, .9)
    c = closed(f); over(im, take(lids(S['body'], c) if c else S['body'], bx, by))
    tx, ty = turn(bx, by, 375, 735, .060 * w(2, -1.) + .020 * w(3, .5)); tx = tx + step(840, 915, ty) * 2.2 * w(2, -2.1); over(im, take(S['tassel'], tx, ty))
    # ---- staff turns in her hand
    qx, qy = turn(x, y, 480, 615, .0045 * w(1, -.5)); over(im, take(S['rod'], qx, qy)); over(im, take(S['hand'], x, y))
    cr = np.exp(-(np.hypot(X - 640, (Y - 170) / 1.2) / 46) ** 2) * (.10 + .16 * pulse + .25 * flash); shine(im, cr[..., None] * WARM); tw = max(0., w(1, .3)) ** 6; star(im, 652, 140, 26 * tw + 1, tw)
    # ---- the flower spell over her palm
    lx, ly = 0., -4.5 * bob - 3 - 1.5 * w(1, 1); cx, cy = ROOT[0] + lx, ROOT[1] + ly
    near = np.exp(-(np.hypot(X - 115, Y - 430) / 85) ** 2) * (.05 + .07 * pulse) * born; shine(im, near[..., None] * WARM)
    if f > 62: circle(im, cx - 10, cy - 6, spring((f - 62) / 75), u, min(1., (f - 62) / 20) * (.75 + .2 * pulse))
    if f > 44:
        t = (f - 44) / 80; sc = spring(t); sx_, sy_ = max(.12, .25 + .75 * sc) * (.35 + .65 * min(1, t * 5)), max(.12, .5 + .5 * sc) * (.35 + .65 * min(1, t * 4)); sx_ *= 1 + .014 * w(2, .8); sy_ *= 1 + .010 * w(2, 2.4)
        fx, fy = (X[150:460, :340] - cx) / sx_ + ROOT[0], (Y[150:460, :340] - cy) / sy_ + ROOT[1]; fx = fx + (ROOT[1] - fy) * .012 * w(1, .3); fl = take(S['flower'], fx, fy, cv2.BORDER_CONSTANT); p = im[150:460, :340]; e = float(step(0, .26, t))
        shine(p, blur(fl[..., :3], 14) * (.20 + .16 * pulse + .8 * flash) * e * WARM); p *= 1 - fl[..., 3:] * .55 * e; shine(p, fl[..., :3] * e * (.90 + .08 * pulse) * np.array([1, .975, .91], np.float32))
        k = .5 + .5 * w(3, .2); star(im, 126 + lx, cy - 66 * sy_, (17 + 9 * k + 44 * flash) * e, .55 + .4 * k)
    for a, far, o, rad, sp in S['spark']:
        k = f / 62 - o
        if 0 < k < 1: e = 1 - k * k * (3 - 2 * k); dot(im, 128 + np.cos(a + sp * k * 2) * far * e, 330 + np.sin(a + sp * k * 2) * far * e * .9, rad, np.sin(np.pi * min(k * 1.05, 1)) ** .7)
    if 0 < f - 30 < 52: k = (f - 30) / 52; dot(im, 128, 330, 10 + 80 * k, .95 * float(step(0, .34, k)) * (1 - k) ** 1.3)
    for a, far, rad, ph, o in S['burst']:
        k = (f - 56) / 95 - o
        if 0 < k < 1: e = 1 - (1 - k) ** 2.4; leaf(im, 128 + np.cos(a) * far * e, 325 + np.sin(a) * far * e * .8 + 40 * k * k, rad, a + ph + 2 * k, np.sin(np.pi * k) ** .6, np.cos(ph + 5 * k))
    petals(im, u, True)
    cv2.imwrite(f'{OUT}/{f:04d}.png', (np.clip(im, 0, 1)[..., ::-1] * 255 + .5).astype(np.uint8), [cv2.IMWRITE_PNG_COMPRESSION, 1]); return f


def petals(im, u, front):
    for x, y, fall, off, rate, r, sway, p, sw, nr in S['petals']:
        if nr != front: continue
        q = (u * rate + off) % 1; px, py = x + 70 * q + sway * np.sin(TAU * sw * u + p), y + fall * q; clear = float(step(.9, 1.4, np.hypot((px - 350) / 190, (py - 470) / 420))) if front else 1.
        leaf(im, px, py, r * (1.5 if nr else 1), .6 + .8 * np.sin(TAU * sw * u + p), .8 * clear * np.sin(np.pi * q) ** .7, np.cos(TAU * rate * u + p))


def circle(im, cx, cy, size, u, a):
    """The magic circle: lies flat under the flower and turns once in a loop."""
    y0, y1, x1 = 300, 470, 300; k = 2; n = S['disc'].shape[0]; A, B, T = 112 * size, 33 * size, .10
    if A < 3: return
    x, y = np.meshgrid((np.arange(x1 * k) + .5) / k - cx, (np.arange((y1 - y0) * k) + .5) / k + y0 - cy); c, s = np.cos(T), np.sin(T); p, q = (x * c + y * s) / A, (y * c - x * s) / B
    r = TAU * u; c, s = np.cos(r), np.sin(r); mx, my = (p * c + q * s + 1) * n / 2, (q * c - p * s + 1) * n / 2
    g = cv2.remap(S['ring'], mx.astype(np.float32), my.astype(np.float32), cv2.INTER_LINEAR); g = cv2.resize(g, (x1, y1 - y0), interpolation=cv2.INTER_AREA)
    shine(im[y0:y1, :x1], ((g * .95 + blur(g, 4) * .8) * a)[..., None] * np.array([1, .92, .74], np.float32))


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True); todo = [int(a) for a in sys.argv[2:]] or range(INTRO + LOOP)
    with Pool(min(8, len(todo)), prepare) as p:
        for f in p.imap_unordered(frame, todo): pass
    print('done', len(todo))
