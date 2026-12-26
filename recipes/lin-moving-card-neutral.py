"""live5.py <out folder> [frame numbers...]: moving card of Lin in the art rule of 27 December 2026.
Back to front: dark ground, dragon, far arm, body, tassels, near arm, side locks, braid, flames of the fists, petals.
The dragon stays behind her and only sways. Everything repeats after LOOP frames. All places are pixels of 720 x 1280."""
import sys, glob, os
from multiprocessing import Pool
import numpy as np
from PIL import Image

W, H, FPS, INTRO, LOOP = 720, 1280, 60, 270, 360
K = W / 1152
TAU = 2 * np.pi
OUT = sys.argv[1] if len(sys.argv) > 1 else 'live3'
S = {}
Y, X = np.mgrid[0:H, 0:W].astype(np.float32)


def load(k): return np.asarray(Image.open(glob.glob(f'F:/*{k}_2K.png')[0]).convert('RGB').resize((W, H), Image.LANCZOS), np.float32) / 255
def step(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)
def small(a): return np.asarray(Image.fromarray(a.astype(np.float32)).resize((W // 4, H // 4), Image.BILINEAR))
def grow(a, w, h): return np.asarray(Image.fromarray(a.astype(np.float32)).resize((w, h), Image.BICUBIC))
def big(a): return grow(a, W, H)


def blur(a, s):
    r = int(s * 3) + 1; k = np.exp(-.5 * (np.arange(-r, r + 1) / s) ** 2); k /= k.sum()
    for ax in (0, 1):
        p = np.pad(a, [(r, r) if i == ax else (0, 0) for i in range(2)], 'edge'); o = 0
        for i, v in enumerate(k): o = o + v * (p[i:i + a.shape[0]] if ax == 0 else p[:, i:i + a.shape[1]])
        a = o
    return a.astype(np.float32)


def sample(img, x, y):
    h, w = img.shape[:2]; x = np.clip(x, 0, w - 1.001); y = np.clip(y, 0, h - 1.001)
    i = x.astype(np.int32); j = y.astype(np.int32); f = (x - i)[..., None]; g = (y - j)[..., None]
    p = img.reshape(-1, img.shape[2]); n = j * w + i
    return (p[n] * (1 - f) + p[n + 1] * f) * (1 - g) + (p[n + w] * (1 - f) + p[n + w + 1] * f) * g


def key(green):
    """Cut out of the green: colour times cover, cover."""
    field = np.median(green[:60, :60].reshape(-1, 3), 0)
    a = 1 - step(.04, .55, green[..., 1] - np.maximum(green[..., 0], green[..., 2]))
    p = np.clip(green - (1 - a[..., None]) * field, 0, 1); p[..., 1] = np.minimum(p[..., 1], np.maximum(p[..., 0], p[..., 2]) * .97)
    return np.dstack([p, a])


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


def line(pts, n):
    p = np.array(pts, np.float64) * K; t = np.linspace(0, len(p) - 1, 400); q = np.stack([np.interp(t, range(len(p)), p[:, i]) for i in (0, 1)], 1)
    for _ in range(60): q[1:-1] = (q[:-2] + 2 * q[1:-1] + q[2:]) / 4
    s = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; u = np.linspace(0, s[-1], n)
    return np.stack([np.interp(u, s, q[:, i]) for i in (0, 1)], 1), u


def red(l):
    """Hair has no green in it: takes away what the green ground left on its edges."""
    l = l.copy(); l[..., 1] = np.minimum(l[..., 1], np.maximum(l[..., 2] * 1.12, l[..., 0] * .42)); return l


class Chain:
    """A cut-out hung on a row of bones."""
    def __init__(self, layer, pts, n, pad, soft=9.):
        pts = [(a / K, b / K) for a, b in pts]; pad = pad / K; self.wide = soft; self.img = layer; self.rest, self.s = line(pts, n); self.u = self.s / self.s[-1]
        d = np.gradient(self.rest, self.s, axis=0); self.ang = np.unwrap(np.arctan2(d[:, 1], d[:, 0])); self.pad = pad * K

    def draw(self, im, bend, x, y, shade=0.):
        a = self.ang + bend; ds = np.diff(self.s); m = (a[1:] + a[:-1]) / 2
        p = np.vstack([self.rest[:1], self.rest[0] + np.cumsum(np.stack([np.cos(m) * ds, np.sin(m) * ds], 1), 0)])
        lo = np.minimum(p.min(0), self.rest.min(0)) - self.pad; hi = np.maximum(p.max(0), self.rest.max(0)) + self.pad
        x0, y0 = max(0, int(lo[0])), max(0, int(lo[1])); x1, y1 = min(W, int(hi[0]) + 8), min(H, int(hi[1]) + 8)
        x = x[y0:y1, x0:x1]; y = y[y0:y1, x0:x1]; h, w = x.shape; qx, qy = grow(x, w // 3, h // 3), grow(y, w // 3, h // 3)
        # every place follows the bones near it, weighted by nearness, so nothing tears
        d = (qx[..., None] - p[:, 0]) ** 2 + (qy[..., None] - p[:, 1]) ** 2; g = np.exp(-(d - d.min(-1, keepdims=True)) / (2 * self.wide ** 2)); g /= g.sum(-1, keepdims=True)
        c, s = np.cos(bend), np.sin(bend); rx, ry = qx[..., None] - p[:, 0], qy[..., None] - p[:, 1]
        sx = (g * (self.rest[:, 0] + c * rx + s * ry)).sum(-1); sy = (g * (self.rest[:, 1] - s * rx + c * ry)).sum(-1)
        sx, sy = grow(sx - qx, w, h) + x, grow(sy - qy, w, h) + y
        part = im[y0:y1, x0:x1]
        if shade:
            under = sample(self.soft, (sx - 9 * K) / 4, (sy - 12 * K) / 4); part[..., :3] *= 1 - shade * under * S['her_a'][y0:y1, x0:x1]
        l = sample(self.img, sx, sy); part *= 1 - l[..., 3:]; part += l[..., :part.shape[2]]; return p[-1] - self.rest[-1]

    def shadow(self): self.soft = blur(small(self.img[..., 3]), 2.5)[..., None]; return self



def px(l): return [v / K for v in l]
EYES = [dict(x=px([241, 246, 250, 256, 262, 268, 274, 279]), o=px([322, 322.5, 321, 320, 320, 322, 326, 331]), c=px([341, 341, 341, 341, 341, 339.5, 337, 335])),
        dict(x=px([319, 324, 330, 337, 345, 355, 365, 372, 382]), o=px([319, 313, 308, 304, 302, 302, 303, 304, 299]), c=px([328, 327, 326, 326, 327, 326, 321.5, 317, 313]))]


def lids(c):
    """The head's picture with the eyelids at c: 0 open, 1 shut. The lid slides down over the eye, the lashes ride on it."""
    x0, x1, y0, y1 = (int(v * K) for v in (365, 630, 440, 565)); base = S['body'][y0:y1, x0:x1].copy(); shut = S['shut']; x = X[y0:y1, x0:x1]; y = Y[y0:y1, x0:x1]
    for e in EYES:
        xs = np.array(e['x']) * K; o = np.interp(x[0], xs, np.array(e['o']) * K); z = np.interp(x[0], xs, np.array(e['c']) * K)
        side = step(xs[0], xs[0] + 14 * K, x) * (1 - step(xs[-1] - 12 * K, xs[-1], x)); lid = o + (z - o) * c
        top = o - 15; lash = 9.; d = lid - y                                # height above the edge of the lid
        far = lambda edge: np.where(d < lash, edge - d, edge - lash - (d - lash) * (edge - lash - top) / np.maximum(lid - lash - top, 1))
        one = sample(S['body'], x, far(o)); two = sample(shut, x, far(z)); w = step(.04, .32, c); moved = one * (1 - w) + two * w
        m = (step(-1.2 * K, .8 * K, d) * step(0, 4 * K, y - top) * side)[..., None] * min(1, c * 12)
        base = base * (1 - m) + moved * m
        rest = (step(.72, 1, c) * side * step(0, 5 * K, y - top) * (1 - step(24 * K, 34 * K, y - z)))[..., None]; base = base * (1 - rest) + sample(shut, x, y) * rest
    out = S['body'].copy(); out[y0:y1, x0:x1] = base; return out



def box(x0, x1, y0, y1, s=5): return step(x0, x0 + s, X) * (1 - step(x1 - s, x1, X)) * step(y0, y0 + s, Y) * (1 - step(y1 - s, y1, Y))
def over(a, b): return b * (1 - a[..., 3:]) + a
def shut_holes(m, r):
    """Closes gaps up to about r pixels."""
    from PIL import ImageFilter
    p = Image.fromarray((np.clip(m, 0, 1) * 255).astype(np.uint8)); k = 2 * r + 1
    return np.asarray(p.filter(ImageFilter.MaxFilter(k)).filter(ImageFilter.MinFilter(k)), np.float32) / 255


def near_line(pts):
    p, _ = line([(a / K, b / K) for a, b in pts], 120); qx, qy = small(X), small(Y)
    return big(np.hypot(qx[..., None] - p[:, 0], qy[..., None] - p[:, 1]).min(-1))


BRAID = [(488, 185), (512, 270), (530, 350), (555, 425), (600, 515), (648, 615), (680, 700), (686, 775), (652, 840), (605, 885), (560, 910), (505, 945), (455, 995), (440, 1065)]
NEAR = [(290, 535), (264, 650), (244, 780), (205, 880), (165, 980), (125, 1090), (100, 1225)]
FAR = [(520, 545), (546, 640), (552, 740), (570, 860), (590, 950), (606, 1080), (612, 1195)]
FLIGHT = [(622, 1175), (585, 1075), (500, 1010), (390, 985), (270, 1000), (150, 1010), (62, 950), (30, 845), (62, 740), (150, 672), (280, 640), (420, 622), (550, 570), (640, 465),
          (668, 335), (630, 205), (530, 115), (405, 82), (300, 118), (215, 190), (140, 262), (45, 338)]


NEW, CACHE = '6dc46e79', 'neutral.npz'                            # the same figure in neutral white light, lines up to the pixel


def grow_by(m, r):
    from PIL import ImageFilter
    return np.asarray(Image.fromarray((m * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(2 * r + 1)), np.float32) / 255


def tidy_braid(l):
    """Below the ribbon only hair, its thin outline and the ribbon stay; bits of arm and leather go, a small hole is closed."""
    a = l[..., 3]; c = l[..., :3] / np.maximum(l[..., 3:], .01); mx, mn = c.max(-1), c.min(-1)
    hair = ((mx - mn) / np.maximum(mx, .02) > .52) & (c[..., 0] - c[..., 1] > .16) & (c[..., 1] < .36) & (np.abs(c[..., 1] - c[..., 2]) < .14) & (a > .5)
    band = (mx < .42) & (X > 558) & (X < 588) & (Y > 893) & (Y < 929) & (a > .5); core = 1 - grow_by(1 - hair.astype(np.float32), 1); core = np.maximum(grow_by(core, 1), band)
    keep = blur(grow_by(core, 1), .6); low = step(852, 860, Y); m = a * (1 - low * (1 - keep)); hole = shut_holes((m > .5).astype(np.float32), 4) * box(540, 566, 955, 985, 2)
    m2 = np.maximum(m, hole); fill = np.where(a[..., None] > .5, c, np.array([.40, .09, .15], np.float32)); return np.dstack([fill * m2[..., None], m2]).astype(np.float16)


def tidy_cloth(l):
    c = l[..., :3]; zone = (X > 445) & (X < 487) & (Y > 1010) & (Y < 1100); odd = grow_by((zone & (c[..., 0] - c[..., 1] > .012)).astype(np.float32), 2) * zone
    soft = np.dstack([blur(c[..., i] * (1 - odd), 6) / np.maximum(blur(1 - odd, 6), .02) for i in range(3)]); odd = blur(odd, .8)[..., None]; l[..., :3] = c * (1 - odd) + soft * odd; return l.astype(np.float16)


def recolour(old, new):
    """Gives every layer the colours of the neutral picture: straight where the old picture shows the layer, by the nearest known colours where it is hidden."""
    L = {k: (S[k] if k in ('body', 'shut') else S[k].img) for k in ('body', 'shut', 'near', 'far', 'braid', 'tas1', 'tas2', 'lockL', 'lockR')}
    if not os.path.exists(CACHE):
        o, n = key(old), key(new); oc, nc = (np.clip(p[..., :3] / np.maximum(p[..., 3:], .01), 0, 1) for p in (o, n)); sure = (o[..., 3] > .97) & (n[..., 3] > .97)
        r = np.random.default_rng(1); js, is_ = np.nonzero(sure); k = r.choice(len(js), 9000, False); js, is_ = js[k], is_[k]; know, to = np.c_[oc[js, is_] / .035, is_ / 110, js / 110].astype(np.float32), nc[js, is_]
        above = dict(body=('near', 'braid', 'tas1', 'tas2', 'lockL', 'lockR'), shut=('lockL', 'lockR'), near=('braid', 'lockL', 'lockR'), far=('body', 'braid', 'tas2'), tas2=('braid',), lockL=(), lockR=(), tas1=(), braid=())
        cover = {k: shut_grow(shut_grow(shut_grow(l[..., 3] > .03) > 0) > 0) for k, l in L.items()}; edge = {k: (l[..., 3] < .97) for k, l in L.items()}
        for name, l in L.items():
            a = l[..., 3:]; c = np.clip(l[..., :3] / np.maximum(a, .01), 0, 1); straight = (1 - step(.05, .11, np.abs(c - oc).max(-1))) * step(.35, .6, n[..., 3]); out = nc.copy()
            for k in above[name]: straight = straight * (1 - cover[k])
            if name == 'shut': a = a * box(180, 440, 230, 400, 2)[..., None]
            jj, ii = np.nonzero((a[..., 0] > .004) & (straight < .999)); q = np.c_[c[jj, ii] / .035, ii / 110, jj / 110].astype(np.float32); res = np.zeros((len(q), 3), np.float32)
            for i in range(0, len(q), 4000):
                p = q[i:i + 4000]; d = (p ** 2).sum(1)[:, None] + (know ** 2).sum(1) - 2 * p @ know.T; g = np.exp(-.5 * (d - d.min(1, keepdims=True))); res[i:i + 4000] = g @ to / g.sum(1, keepdims=True)
            t = straight[jj, ii][:, None]; out[jj, ii] = nc[jj, ii] * t + res * (1 - t); L[name] = np.dstack([out * a, a]).astype(np.float16); print(name, len(q))
        L['braid'], L['body'] = tidy_braid(L['braid'].astype(np.float32)), tidy_cloth(L['body'].astype(np.float32)); np.savez(CACHE, **L)
    z = np.load(CACHE)
    for k in L:
        if k in ('body', 'shut'): S[k] = z[k].astype(np.float32)
        else: S[k].img = z[k].astype(np.float32)


def prepare():
    full, bare, face, shutp, plain, arm = (load(k) for k in ('e5ed7c35', '351008fc', '5eba1894', 'c19cdadd', 'a1775753', '0cd38bf8'))
    differ = lambda a, b: np.abs(a - b).max(-1); cut = key(full)
    # ---- body without arms, braid, tassels and side locks
    locks = np.maximum(box(190, 284, 336, 528, 12), box(314, 440, 322, 505, 14)); dl = locks * step(.02, .06, big(blur(small(differ(bare, face)), 1.5)))
    raw = bare * (1 - dl[..., None]) + face * dl[..., None]; S['body'] = red_edge(key(raw)) * (1 - box(556, 600, 1266, 1290, 2) * step(.7, .8, raw.min(-1)))[..., None] * (1 - box(560, 660, 1112, 1204, 2) * (X > 563 + (Y - 1120) * .43))[..., None]; S['body'][1268:, 548:606] = S['body'][1267, 548:606]; S['her_a'] = S['body'][..., 3:]
    S['shut'] = np.dstack([shutp, np.ones((H, W, 1), np.float32)])
    # ---- near arm: a whole one with its round shoulder
    n = key(arm) * ((1 - step(1.02, 1.25, arm[..., 1] / np.maximum(arm[..., 0], .02))) * box(20, 372, 484, 1279, 3) * (1 - step(380, 384, X)))[..., None]; n = red_edge(n); S['near'] = Chain(n, NEAR, 26, 70, 26.)
    # ---- far arm: where the braid covered it, out of the picture without braid, its paler colours fitted to the others
    zone = 1 - step(60, 66, near_line(FAR)); pk = key(plain); free = zone * pk[..., 3] * (S['her_a'][..., 0] < .5) * (X > 480)
    d = near_line(BRAID); fit = ((free > .95) & (d > 75)) | ((n[..., 3] > .95) & (d > 75)); A = np.c_[plain[fit], np.ones(fit.sum())]; M = np.linalg.lstsq(A, full[fit], rcond=None)[0]
    good = np.clip(plain @ M[:3] + M[3], 0, 1).astype(np.float32); take = 1 - step(.10, .22, big(blur(small(differ(good, full)), 1.))); take = take * (step(60, 75, d))
    star = box(570, 632, 1124, 1192, 6); take = np.maximum(take, star); col = full * take[..., None] + good * (1 - take[..., None]); col = np.where(pk[..., 3:] > .02, np.clip(col - (1 - pk[..., 3:]) * np.array([0, 1, 0]), 0, 1), 0); col[..., 1] = np.minimum(col[..., 1], np.maximum(col[..., 0], col[..., 2]))
    f = np.dstack([col * free[..., None], free]).astype(np.float32)
    star = (box(570, 632, 1120, 1196, 4) * zone * (S['her_a'][..., 0] < .5))[..., None]; f = red_edge(f * (1 - star) + cut * star).astype(np.float32)
    f = f * (1 - box(552, 586, 1098, 1136, 2) * (f[..., :3].max(-1) < .22))[..., None].astype(np.float32)
    for _ in range(16):                                              # a little arm under the clothes, so that no gap opens
        m = f[..., 3]; s = sum(np.roll(f, v, ax) for v, ax in ((1, 0), (-1, 0), (1, 1), (-1, 1))); k = s[..., 3:]
        f = np.where((m[..., None] < .5) & (k > .9) & (S['her_a'] > .02), s / np.maximum(k, .01), f)
    S['far'] = Chain(f.astype(np.float32), FAR, 26, 66, 26.)
    # ---- what hangs over all that
    under = over(n, over(S['body'], f)); green = np.dstack([np.zeros((H, W)), np.ones((H, W)), np.zeros((H, W)), np.ones((H, W))]).astype(np.float32)
    dd = differ(full, over(under, green)[..., :3] * .98)
    def lift(m): m = np.clip(m, 0, 1)[..., None] * cut[..., 3:]; return np.dstack([np.minimum(cut[..., :3] / np.maximum(cut[..., 3:], .01), 1) * m, m])
    mask = lambda lo, hi, r: blur(shut_holes(step(lo, hi, dd), r), .7)
    mx, mn = full.max(-1), full.min(-1); hair = step(.40, .47, (mx - mn) / np.maximum(mx, .02)) * step(.13, .18, full[..., 0] - full[..., 1]) * step(-.02, .02, full[..., 0] - full[..., 2] - .1)
    open_ = 1 - np.clip(under[..., 3], 0, 1); hair = np.maximum(hair, step(.6, .9, open_))
    def poly(p):
        from PIL import ImageDraw
        o = Image.new('L', (W * 3, H * 3)); ImageDraw.Draw(o).polygon([(a * 3, b * 3) for a, b in p], fill=255); return blur(np.asarray(o.resize((W, H), Image.BOX), np.float32) / 255, .7)
    def one(m, r, pts):
        """The piece connected to the line of its bones, thin dark lines inside closed."""
        from PIL import ImageFilter
        b = shut_holes((m > .4).astype(np.float32), r); b = b; g = b * (near_line(pts) < 9)
        for _ in range(110): g = np.minimum(np.asarray(Image.fromarray((g * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(5)), np.float32) / 255, b)
        return blur(np.asarray(Image.fromarray((g * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(3)), np.float32) / 255, .7)
    tas2 = box(480, 534, 1006, 1126, 3); m = step(.07, .16, dd)
    band = box(556, 594, 890, 932, 3); d2 = near_line(BRAID)
    b = (1 - step(710, 717, X)) * (1 - step(74, 80, d2)) * step(150, 200, Y) * (1 - tas2) * np.maximum(step(438, 442, X), step(880, 900, Y)) * (1 - ((X < 575) & (Y > 640) & (Y < 893))) * (1 - ((X > 480) & (X < 508) & (Y > 640) & (Y < 907))) * (1 - ((X > 505) & (X < 532) & (Y > 640) & (Y < 899))) * (1 - ((Y > 690) & (Y < 872) & (X < 640 - np.maximum(Y - 800, 0) * .85))) * (1 - (((X > 590) & (Y > 914)) | ((X > 573) & (Y > 924)))); S['braid'] = Chain(red(lift(one(b * np.maximum(m * hair, band), 3, BRAID))), BRAID, 60, 70).shadow()
    t1 = np.maximum(box(306, 376, 940, 1024, 3) * m, poly([(331, 1018), (346, 1018), (358, 1060), (373, 1134), (352, 1140), (333, 1137), (329, 1070)])); S['tas1'] = Chain(lift(t1), [(337, 945), (337, 1000), (344, 1060), (352, 1138)], 12, 34); S['tas2'] = Chain(lift(poly([(486, 1008), (500, 1006), (513, 1040), (529, 1114), (506, 1122), (491, 1060)])), [(487, 1000), (495, 1050), (512, 1122)], 10, 30)
    lk = step(.04, .10, dd) * hair; left = X < 300; LR = [(410, 335), (403, 400), (393, 440), (364, 482)]
    lk = lk * np.where(left, ((X < 250) | (open_ > .5)) & (Y < 499) & ~((X > 253) & (Y > 378) & (Y < 428)), near_line(LR) < np.where(Y > 438, 13, 26))
    S['lockL'] = Chain(red(lift(one(locks * lk * left, 2, [(232, 352), (232, 400), (238, 450), (252, 495)]) * np.minimum(locks * 1.5, 1))), [(230, 345), (232, 400), (238, 450), (256, 505)], 14, 40).shadow()
    S['lockR'] = Chain(red(lift(one(locks * lk * ~left, 2, LR) * np.minimum(locks * 1.5, 1))), LR, 14, 40).shadow()
    # ---- flames of the fist: only their shape is taken, the colours are flat
    a, c = load('3894e602'), load('1fcce9a8'); o = step(.07, .18, differ(a, c)) * step(.28, .42, a[..., 0] - a[..., 2]) * step(.66, .78, a[..., 0]) * box(8, 282, 870, 1279, 8); S['flame'] = blur(o, 2.6)[..., None]
    S['n1'], S['n2'] = noise(3), noise(8, cells=5)
    recolour(full, load(NEW))
    # ---- the dragon as a straight strip
    s = np.asarray(Image.open(glob.glob('F:/*45399cc2_2K.png')[0]).convert('RGB').crop((0, 420, 2752, 1000)).resize((2036, 429), Image.LANCZOS), np.float32) / 255
    al = 1 - step(.08, .6, s[..., 2] - s[..., 0] * .62); field = np.median(s[:20, :60].reshape(-1, 3), 0); p = np.clip(s - (1 - al[..., None]) * field, 0, 1); p[..., 2] = np.minimum(p[..., 2], p[..., 1] * .85); S['strip'] = np.dstack([np.minimum(p, al[..., None]), al])
    S['way'], S['sig'] = line([(a / K, b / K) for a, b in FLIGHT], 700); S['L'] = S['sig'][-1]
    S['turn'] = S['sig'][np.hypot(S['way'][:, 0] - 32, S['way'][:, 1] - 800).argmin()]
    S['up'] = 1 - step(610, 850, Y / K); S['chest'] = 1 - step(880, 1330, Y / K)
    r = np.random.default_rng(4)
    S['petals'] = [(r.uniform(-40, W), r.uniform(.2, 1.05) * H, r.uniform(.3, .75) * H, r.uniform(0, 1), int(r.integers(1, 3)), r.uniform(3, 7.5), r.uniform(10, 30), r.uniform(0, TAU), int(r.integers(1, 4)), i % 5 == 0) for i in range(34)]
    S['burst'] = [(r.uniform(.0, 1), r.uniform(-TAU / 2, 0), r.uniform(60, 330), r.uniform(3, 8), r.uniform(0, TAU)) for i in range(46)]


def skin(l):
    """Lifts her skin to Lin's light peach; hair, leather and cloth stay."""
    a = np.maximum(l[..., 3:], .01); c = l[..., :3] / a; mx, mn = c.max(-1), c.min(-1); sat = (mx - mn) / np.maximum(mx, .02); d = c[..., 0] - c[..., 1]
    m = step(.44, .58, c[..., 0]) * (1 - step(.41, .47, sat)) * step(.13, .20, d) * step(.68, .80, c[..., 2] / np.maximum(c[..., 1], .02)); m = np.minimum(blur(m, .8) * 1.15, 1)[..., None]
    up = 1 - (1 - c) * np.array([.48, .67, .87], np.float32); out = l.copy(); out[..., :3] = (c * (1 - m) + up * m) * l[..., 3:]; return out.astype(np.float32)


def red_edge(l):
    """Takes the green ground's shine off the light edges."""
    eyes = np.maximum(box(240, 282, 312, 345), box(318, 382, 296, 330)); g = np.minimum(l[..., 1], (l[..., 0] + l[..., 2]) * .51); green = (l[..., 1] > np.maximum(l[..., 0], l[..., 2]) * 1.06 + .01) | ((l[..., 1] > np.maximum(l[..., 0], l[..., 2])) & (X > 545) & (X < 592) & (Y > 1085) & (Y < 1142))
    l = l.copy(); l[..., 1] = g * (1 - eyes) + l[..., 1] * eyes; return l * (1 - green * (1 - eyes))[..., None]


GOLD, CORAL, EDGE = (np.array(c, np.float32) for c in ((.995, .83, .55), (.975, .60, .39), (.78, .36, .22)))


def leaf(im, cx, cy, r, ang, a):
    """A small flat flame leaf."""
    b = int(r * 2.4) + 3; i0, i1, j0, j1 = max(0, int(cx) - b), min(W, int(cx) + b), max(0, int(cy) - b), min(H, int(cy) + b)
    if i1 <= i0 or j1 <= j0 or a <= 0: return
    x, y = X[j0:j1, i0:i1] - cx, Y[j0:j1, i0:i1] - cy; c, s = np.cos(ang), np.sin(ang); u, v = (x * c + y * s) / (r * 2), (y * c - x * s) / r
    d = np.abs(v + .35 * (u * u - .4)) - .46 * np.clip(1 - u * u, 0, 1) * (1 - .35 * u); m = (1 - step(-.6 / r, .6 / r, d)) * (np.abs(u) < 1) * a; e = step(-1.9 / r, -.6 / r, d)[..., None]
    im[j0:j1, i0:i1] = im[j0:j1, i0:i1] * (1 - m[..., None]) + m[..., None] * ((1 - e) * GOLD + e * CORAL)


def petals(im, u, front, more=1.):
    for x, y, rise, off, rate, r, sway, ph, sw, near in S['petals']:
        if near != front: continue
        q = (u * rate + off) % 1; px_, py_ = x + 60 * q, y - rise * q; clear = float(step(.9, 1.35, np.hypot((px_ - 320) / 150, (py_ - 330) / 190))) if front else 1.
        leaf(im, x + 60 * q + sway * np.sin(TAU * sw * u + ph), y - rise * q, r * (1.5 if near else 1) * (1 - .35 * q), -.9 + .7 * np.sin(TAU * sw * u + ph), more * clear * np.sin(np.pi * q) ** .6)


def closed(f):
    v = 0.
    for start in (INTRO + 70, INTRO + 262, 14):
        t = f - start
        if 0 < t <= 10: v = float(step(0, 10, t))
        elif 10 < t <= 14: v = 1.
        elif 14 < t < 34: v = 1 - float(step(14, 34, t))
    return v


START, FLY = 62, 128
def flown(f):
    """How far the head has come on its way, 0 to 1: quick out of the fist, long run-out."""
    t = np.clip((f - START) / FLY, 0, 1); return float(1 - (1 - t) ** 2.3 * (1 + 1.1 * t) if t < 1 else 1.)


def dragon(im, f, u, front):
    if front: return
    go = calm = 1.; top = go * S['L']; sig = S['sig']; way = S['way']
    s = np.arange(0, 1990, 6.); at = top - s + calm * 7 * np.sin(TAU * u + 1); ok = at > -5; s, at = s[ok], np.clip(at[ok], 0, S['L'] + 8)
    p = np.stack([np.interp(at, sig, way[:, i]) for i in (0, 1)], 1); d = np.gradient(way, sig, axis=0); d = np.stack([np.interp(at, sig, d[:, i]) for i in (0, 1)], 1); d /= np.hypot(*d.T)[:, None]; nrm = np.stack([-d[:, 1], d[:, 0]], 1)
    amp = 4 + 7 * step(120, 700, s); p = p + nrm * (amp * np.sin(s / 170 + TAU * u) + 5 * np.sin(TAU * u + .4))[:, None]
    
    keep = at > -9
    if keep.sum() < 4: return
    q, sq, aq = p[keep], s[keep], at[keep]; tg = np.gradient(q, axis=0); tg /= np.maximum(np.hypot(*tg.T), .01)[:, None]                                         # points from head to tail
    x0, y0 = np.maximum(q.min(0) - 300, 0).astype(int); x1 = min(W, int(q[:, 0].max()) + 300); y1 = min(H, int(q[:, 1].max()) + 300); h, w = y1 - y0, x1 - x0
    if h < 8 or w < 8: return
    gh, gw = max(2, h // 3), max(2, w // 3); gx, gy = grow(X[y0:y1, x0:x1], gw, gh), grow(Y[y0:y1, x0:x1], gw, gh)
    dist = (gx[..., None] - q[:, 0]) ** 2 + (gy[..., None] - q[:, 1]) ** 2; i = dist.argmin(-1); g = np.exp(-(dist - dist.min(-1, keepdims=True)) / (2 * 13 ** 2)); g /= g.sum(-1, keepdims=True)
    jump = np.zeros((gh, gw), np.float32); jump[1:] = np.abs(np.diff(i, axis=0)); jump[:, 1:] = np.maximum(jump[:, 1:], np.abs(np.diff(i, axis=1))); jump = shut_grow(shut_grow(jump > 22) > 0)
    rx, ry = gx[..., None] - q[:, 0], gy[..., None] - q[:, 1]
    along = (g * (sq + rx * tg[:, 0] + ry * tg[:, 1])).sum(-1); up = (g * (rx * tg[:, 1] - ry * tg[:, 0])).sum(-1)                                                                      # strip's upper side, see nrm
    along, up = grow(along, w, h), grow(up, w, h); where = top - along
    size = 1.12 * (1 + .16 * step(330, 600, along)); v = up / size
    out = step(26, 95, np.abs(v)) * step(230, 420, along); body = step(250, 420, along)
    sx = along + 28 + out * (6 * np.sin(along / 45 + TAU * 2 * u) + 2 * np.sin(along / 24 + TAU * 3 * u)); v = v / (1 + out * (.13 * np.sin(along / 60 + TAU * 2 * u) + .05 * np.sin(along / 31 + TAU * 4 * u + np.sign(v))))
    v = v + body * 1.2 * np.sin(along / 40 + TAU * 3 * u) + (1 - body) * step(20, 60, -v) * 5 * np.sin(along / 40 - TAU * 2 * u)
    l = sample(S['strip'], sx, 252 - v); m = (sx > 1) & (sx < 2034) & (v < 222) & (v > -165); m = m * step(0, 34, where)
    l = l * (m * (1 - np.clip(grow(jump, w, h), 0, 1)))[..., None]
    pale = np.float32(.16); l[..., :3] = l[..., :3] * (1 - pale) + l[..., 3:] * np.array([.30, .17, .15], np.float32) * pale                                                                   # paler in the light behind her
    im[y0:y1, x0:x1] = im[y0:y1, x0:x1] * (1 - l[..., 3:]) + l[..., :im.shape[2]]


def shut_grow(m):
    o = m.astype(np.float32)
    for v, ax in ((1, 0), (-1, 0), (1, 1), (-1, 1)): o = np.maximum(o, np.roll(m, v, ax))
    return o.astype(np.float32)


def fire(im, u, x, y, power):
    """Flames round a fist with hard clean edges; x, y are places in the picture of the near fist."""
    show = (x > 4) & (x < 290) & (y > 760) & (y < 1279); js, is_ = np.where(show.any(1))[0], np.where(show.any(0))[0]
    if len(js) == 0 or len(is_) == 0: return
    c = (slice(js[0], js[-1] + 1), slice(is_[0], is_[-1] + 1)); x, y = x[c], y[c]; rise = step(1230, 930, y); hold = np.exp(-.5 * (((x - 98) / 52) ** 2 + ((y - 1190) / 52) ** 2) ** 2)
    v = 0; y2 = 1235 - (1235 - y) / power
    for i, o in enumerate((0., .5)):
        q = (u * 7 + o) % 1; dq = (q - .5) * 64; k = 3 + 7 * rise
        sx = x + k * np.sin(y / 19 + TAU * 8 * u + i * 2) + k * .5 * np.sin(y / 9 + x / 21 + TAU * 13 * u); v = v + (1 - abs(2 * q - 1)) * sample(S['flame'], sx, y2 + dq * (1 - .8 * hold))[..., 0]
    n = tile(S['n1'], x / 170, y / 210 + 5 * u) * .6 + tile(S['n2'], x / 105 + .3, y / 150 + 9 * u) * .4
    v = v + (n - .5) * .34 * step(.05, .3, v) + (power - 1) * .12 * step(.05, .2, v); a = step(.36, .44, v)[..., None]; e = step(.44, .53, v)[..., None]; g = step(.70, .78, v)[..., None]
    col = EDGE * (1 - e) + e * (CORAL * (1 - g) + GOLD * g); im[c] = im[c] * (1 - a) + (np.dstack([col, np.ones_like(a)]) if im.shape[2] == 4 else col) * a




def ground(u):
    """Deep wine red with a few large flat drifts of smoke, a little lighter behind her."""
    r = np.hypot((X - 380) / 560, (Y - 480) / 860); im = np.array([.062, .046, .060], np.float32) + (1 - step(.0, 1.25, r))[..., None] * np.array([.090, .062, .072], np.float32)
    for k, (h, a, l) in enumerate(((330, 70, .035), (620, 90, .030), (930, 80, .040), (1160, 60, .030))):
        c = h + a * np.sin(X / 210 + k * 1.9 + TAU * u) + .4 * a * np.sin(X / 95 + k * 2.7 - TAU * u); t = 46 + 26 * np.sin(X / 160 + k + TAU * u)
        im = im + (step(-t - 3, -t + 3, Y - c) * (1 - step(t - 3, t + 3, Y - c)) * l * (1 - .7 * step(.5, 1.3, r)))[..., None] * np.array([.62, .46, .52], np.float32)
    return im.astype(np.float32)


def frame(f):
    u = (f - INTRO) / LOOP; w = lambda n, p=0.: np.sin(TAU * n * u + p); fly = flown(f)
    gust = float(step(START + 6, START + 34, f) * (1 - step(START + 60, INTRO - 6, f))); swell = float(step(18, START - 4, f) * (1 - step(START + 8, START + 70, f)))
    # ---- dark ground, lit by the dragon
    im = ground(u); petals(im, u, False, .85); before = im.copy(); dragon(im, f, u, False)
    m = small(np.abs(im - before).max(-1)); m = np.clip(m * 1.6, 0, 1)
    ground_ = im; im = np.zeros((H, W, 4), np.float32)              # she is put together on a clear sheet, apart from the ground
    # ---- body: only the chest breathes and the head follows a little
    breath = .5 - .5 * np.cos(TAU * 2 * u); late = .5 - .5 * np.cos(TAU * 2 * u - .7)
    x = X - (X - 325) * .011 * breath * np.exp(-.5 * ((Y / K - 960) / 150) ** 2); y = Y + S['chest'] * 3.6 * breath + S['up'] * 1.3 * late
    x = x + S['up'] * (Y - 475) * .011 * (w(1, .6) + 1.1 * gust)
    q = S['far'].u; b = .016 * w(2, -.8) * step(.02, .25, q) + (.020 * w(1, .8) - .075 * swell + .035 * gust) * step(.35, .62, q); fd = S['far'].draw(im, b, x, y)
    c = closed(f); im = over(sample(lids(c) if c else S['body'], x, y), im)
    wind = lambda lag: np.sin(TAU * u - lag) + .38 * np.sin(TAU * 2 * u - lag * 1.7 + .9) + .13 * np.sin(TAU * 5 * u - lag * 3)
    for k, s in (('tas1', 0), ('tas2', .8)):
        q = S[k].u; S[k].draw(im, (.10 * (np.sin(TAU * 2 * u - .6 - s - q * 1.1) + .4 * np.sin(TAU * 3 * u - s - q * 1.6)) + .28 * gust * np.sin(f / 9 - q)) * step(0, .35, q), x, y)
    q = S['near'].u; b = -.013 * w(2, -.5) * step(.02, .25, q) + (.024 * w(1, .2) + .05 * swell) * step(.33, .6, q) + .02 * w(1, 1.4) * step(.72, .9, q); nd = S['near'].draw(im, b, x, y)
    q = S['lockL'].u; S['lockL'].draw(im, .17 * q ** .8 * (wind(.4 + 1.3 * q) + .35 + 2.2 * gust), x, y, .22)
    q = S['lockR'].u; S['lockR'].draw(im, .14 * q ** .8 * (wind(.9 + 1.3 * q) + .1 + 1.8 * gust), x, y, .22)
    q = S['braid'].u; S['braid'].draw(im, .135 * step(.05, .5, q) * (wind(.5 + 2.6 * q) - .25 - gust * (1.5 + .8 * np.sin(f / 11 - 3 * q))) * (1 + .5 * q), x, y, .3)
    # ---- fire of the fists; before the dragon leaves the far fist it swells
    her, im = im, np.zeros((H, W, 4), np.float32)
    fire(im, u, X - nd[0], Y - nd[1], 1 + .35 * swell); fire(im, u + .31, 98 - (X - fd[0] - 616) / .78, 1186 + (Y - fd[1] - 1166) / .78, 1 + .8 * swell)
    dragon(im, f, u, True)
    im = over(im, np.dstack([her[..., :3] + ground_ * (1 - her[..., 3:]), np.ones((H, W, 1), np.float32)]))[..., :3]
    t = (f - START + 6) / 60
    if 0 < t < 1.6:
        for o, a, far, r, ph in S['burst']:
            k = t - o * .5
            if 0 < k < 1: leaf(im, 616 + np.cos(a) * far * (1 - (1 - k) ** 2), 1150 + np.sin(a) * far * (1 - (1 - k) ** 2), r * (1 - .6 * k), a + ph * .2 + k * 2, np.sin(np.pi * k) ** .5)
    petals(im, u, True)
    Image.fromarray((np.clip(im, 0, 1) * 255 + .5).astype(np.uint8)).save(f'{OUT}/{f:04d}.png', compress_level=1); return f


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True); todo = [int(a) for a in sys.argv[2:]] or range(INTRO, INTRO + LOOP)
    with Pool(min(8, len(todo)), prepare) as p:
        for f in p.imap_unordered(frame, todo): pass
    print('done', len(todo))
