"""preview.py : draws a built set as the camera of the fight sees it, without Unity (light and air only nearly those of Scene.shader; the check that counts is in the game).

    D:/AnimeArt/env/Scripts/python.exe -I Tools/scenery/preview.py <set.bytes> <ground.png> <out.jpg> [--tall 5.85] [--x 0] [--z 1] [--light night|dawn|moon|dusk|mist|even]
"""
import math, struct, sys
import cv2, numpy as np

LIGHT = dict(          # way to the sun, its colour, the sky, the air low and high, how much air
    even=((.66, .64, -.39), (.98, .66, .28), (.50, .56, .76), (.30, .16, .20)), night=((-.45, .80, -.40), (.50, .56, .84), (.36, .40, .62), (.10, .12, .24)),
    dawn=((.62, .60, -.50), (1.10, .86, .52), (.62, .66, .80), (.55, .46, .38)), moon=((-.40, .78, -.48), (.72, .80, 1.12), (.44, .50, .76), (.30, .33, .52)),
    dusk=((.70, .55, -.45), (1.15, .56, .30), (.50, .42, .54), (.34, .13, .14)), mist=((.50, .78, -.38), (.84, .90, .74), (.62, .72, .72), (.52, .62, .58)))


def load(path):
    d = open(path, 'rb').read(); lamps = np.frombuffer(d, '<f4', 24, 4).reshape(6, 4); n, = struct.unpack_from('<i', d, 100); q = 104; out = {}
    T = np.dtype([('p', '<f4', 3), ('n', 'i1', 4), ('o', 'i1', 4), ('c', 'u1', 4), ('uv', '<f2', 2), ('e', 'u1', 4)])
    for _ in range(n):
        name = d[q:q + 8].rstrip(b'\0').decode(); a, b = struct.unpack_from('<ii', d, q + 8); q += 16; v = np.frombuffer(d, T, a, q); q += a * 32; out[name] = (v, np.frombuffer(d, '<u4', b, q).reshape(-1, 3)); q += b * 4
    return lamps, out


def main():
    a = sys.argv[1:]; opt = lambda n, v: type(v)(a[a.index(n) + 1]) if n in a else v
    tall, mx, mz, mood = opt('--tall', 5.85), opt('--x', 0.), opt('--z', 1.), opt('--light', 'even'); W, H = 1600, 900; lamps, parts = load(a[0]); sn, cs = math.sin(math.radians(44)), math.cos(math.radians(44)); f = H / 2 / (tall / 2 / 12)
    eye = np.array([mx, .38 + 12 * sn, mz - .62 - 12 * cs]); depth = np.full((H, W), 1e9, np.float32); who = np.full((H, W), -1, np.int64); V, T, K, base = [], [], [], 0
    for i, (k, (v, t)) in enumerate(parts.items()):
        V.append(v); T.append(t.astype(np.int64) + base); K.append(np.full(len(t), ('land', 'court', 'back', 'mirror', 'fine', 'fire', 'water').index(k))); base += len(v)
    V, T, K = np.concatenate(V), np.concatenate(T), np.concatenate(K); q = V['p'] - eye; z = -q[:, 1] * sn + q[:, 2] * cs; y = q[:, 1] * cs + q[:, 2] * sn; sx, sy = W / 2 + q[:, 0] / z * f, H / 2 - y / z * f
    X, Y, Z = sx[T], sy[T], z[T]; lo = np.floor(np.stack([X.min(1), Y.min(1)], 1)); hi = np.ceil(np.stack([X.max(1), Y.max(1)], 1)); area = (X[:, 1] - X[:, 0]) * (Y[:, 2] - Y[:, 0]) - (X[:, 2] - X[:, 0]) * (Y[:, 1] - Y[:, 0])
    ok = (Z.min(1) > .5) & (hi[:, 0] > 0) & (hi[:, 1] > 0) & (lo[:, 0] < W) & (lo[:, 1] < H) & (np.abs(area) > 1e-3) & (K < 5); ids = np.flatnonzero(ok); lo = np.clip(lo, 0, [W - 1, H - 1]); hi = np.clip(hi, 0, [W, H]); side = (hi - lo).max(1)
    B = np.zeros((H * W, 2), np.float32); D, Wh = depth.ravel(), who.ravel()
    for g0, g1 in ((0, 4), (4, 9), (9, 20), (20, 48), (48, 130), (130, 400), (400, 3000)):          # triangles of like size together
        all_ = ids[(side[ids] > g0) & (side[ids] <= g1)]; step = max(1, int(6e6 / g1 / g1))
        for s in range(0, len(all_), step):
            j = all_[s:s + step]; m = int(max((hi[j] - lo[j]).max(), 1)); gy, gx = np.mgrid[0:m, 0:m]; px = lo[j, 0][:, None] + gx.ravel()[None] + .5; py = lo[j, 1][:, None] + gy.ravel()[None] + .5
            A = area[j][:, None]; b1 = ((px - X[j, 0:1]) * (Y[j, 2:3] - Y[j, 0:1]) - (X[j, 2:3] - X[j, 0:1]) * (py - Y[j, 0:1])) / A; b2 = ((X[j, 1:2] - X[j, 0:1]) * (py - Y[j, 0:1]) - (px - X[j, 0:1]) * (Y[j, 1:2] - Y[j, 0:1])) / A; b0 = 1 - b1 - b2
            inside = (b0 >= -1e-6) & (b1 >= -1e-6) & (b2 >= -1e-6) & (px < W) & (py < H); r, c = np.nonzero(inside)
            iz = b0[r, c] / Z[j[r], 0] + b1[r, c] / Z[j[r], 1] + b2[r, c] / Z[j[r], 2]; dd = 1 / iz; at = (py[r, c].astype(int) * W + px[r, c].astype(int)); o = np.argsort(-dd, kind='stable'); at, dd, r, c = at[o], dd[o], r[o], c[o]          # the nearest is written last
            best = np.full(H * W, 1e9, np.float32) if False else D; near = dd < best[at]; at, dd, r, c = at[near], dd[near], r[near], c[near]; D[at] = dd; Wh[at] = j[r]; B[at, 0] = b1[r, c] / Z[j[r], 1] * dd; B[at, 1] = b2[r, c] / Z[j[r], 2] * dd
    hit = Wh >= 0; tri = T[Wh[hit]]; b = np.stack([1 - B[hit].sum(1), B[hit, 0], B[hit, 1]], 1); I = lambda v: (v[tri].astype(np.float32) * b[..., None]).sum(1)
    P = I(V['p']); N = I(V['n'][:, :3]); N /= np.maximum(np.linalg.norm(N, axis=1, keepdims=True), 1e-6); C = I(V['c']) / 255; E = I(V['e']) / 255; kind = K[Wh[hit]]; kind[kind == 4] = 3; look = np.round(V['e'][tri[:, 0], 0]); col = C[:, :3] ** 2.2
    ground = cv2.imread(a[1])[..., ::-1].astype(np.float32) / 255; gh, gw = ground.shape[:2]; zz = np.where(P[:, 2] > 7, 14 - P[:, 2], P[:, 2]); gc = ground[np.clip(((1 - (zz + 7) / 14) * gh).astype(int), 0, gh - 1), np.mod(((P[:, 0] / 20) * gw).astype(int), gw)] ** 2.2; gc = (gc @ [.3, .59, .11])[:, None] * .32 + gc * .68; gc *= [.80, .81, .84]
    shade = cv2.imread(a[0].replace('.bytes', '-shade.png'), 0).astype(np.float32) / 255; sh = shade[np.clip(((1 - (P[:, 2] + 7.5) / 25) * shade.shape[0]).astype(int), 0, shade.shape[0] - 1), np.clip(((P[:, 0] + 17) / 34 * shade.shape[1]).astype(int), 0, shade.shape[1] - 1)]
    isl = kind == 0; col = np.where(isl[:, None], gc, col); ao = np.where(isl, sh, E[:, 2]); sun, st, sk, air = (np.array(x) for x in LIGHT[mood]); sun = sun / np.linalg.norm(sun); lit = np.clip((N @ sun) * 1.35, 0, 1); step = np.clip((N @ sun + .1) / .3, 0, 1); lit = lit * .5 + step * .5 * .8
    grain = np.random.default_rng(1).normal(0, .03, len(P)); o = col * (1 + grain[:, None]) * (sk * (.62 + .3 * (N[:, 1:2] * .5 + .5)) * ao[:, None] ** 1.3 + st * (lit * (ao * .5 + .5))[:, None])
    for l in lamps:
        d = l[:3] - P; far = (d * d).sum(1); o += (col + .02) * np.array([1., .47, .15]) * (np.exp(-far * .13) * l[3] * 1.7 * (.35 + .65 * np.clip((N * d).sum(1) / np.sqrt(far + .01) * .5 + .5, 0, 1)) * ao)[:, None]
    o = np.where((E[:, 3:4] > .3) & ~isl[:, None], o * 1.35 + .01, o); o = np.where(look[:, None] == 7, col * 2.2, col * 2.1 * (1 - C[:, 3:4]) + o * C[:, 3:4]); fog = np.clip((P[:, 2:3] - 5) / 22, 0, .6); o = o * (1 - fog) + air * fog * .6
    pic = np.zeros((H * W, 3), np.float32); pic[hit] = o; pic = np.clip(pic, 0, None); pic = pic / (1 + pic * .18); pic = (np.clip(pic, 0, 1) ** (1 / 2.2) * 255).reshape(H, W, 3)
    pt = lambda x, y_, z_: (lambda e: (W / 2 + e[0] / (-e[1] * sn + e[2] * cs) * f, H / 2 - (e[1] * cs + e[2] * sn) / (-e[1] * sn + e[2] * cs) * f))(np.array([x, y_, z_]) - eye)
    if 'water' in parts:
        v = parts['water'][0]; lo_, hi_ = v['p'].min(0), v['p'].max(0); c = (v['c'][0] / 255.); gy, gx = np.mgrid[0:H, 0:W]; rx, ry = (gx + .5 - W / 2) / f, (H / 2 - gy - .5) / f; way = np.stack([rx, -sn + ry * cs, cs + ry * sn], -1); far = (lo_[1] - eye[1]) / way[..., 1]; q = eye + way * far[..., None]
        on = (far < D.reshape(H, W)) & (q[..., 0] > lo_[0]) & (q[..., 0] < hi_[0]) & (q[..., 2] > lo_[2]) & (q[..., 2] < hi_[2]); k = c[3]; tone = (c[:3] ** 2.2 * (sk + st * .3)) ** (1 / 2.2) * 255; pic[on] = pic[on] * (1 - k) + tone * k
    if 'fire' in parts:
        v, t = parts['fire']
        for i in range(0, len(t), 2):
            q4 = v['p'][np.unique(t[i:i + 2])]; c0 = q4.mean(0); w = np.ptp(q4[:, 0]) / 2; h = np.ptp(q4[:, 1]) / 2; x, y_ = pt(*c0); x1, _ = pt(c0[0] + w, c0[1], c0[2]); _, y1 = pt(c0[0], c0[1] + h, c0[2]); ov = pic.copy()
            for g, tone in ((.8, (250, 110, 30)), (.5, (255, 190, 70)), (.25, (255, 240, 180))):
                cv2.ellipse(ov, (int(x), int(y_ + (y_ - y1) * (1 - g))), (max(1, int((x1 - x) * g)), max(1, int((y_ - y1) * g))), 0, 0, 360, tone, -1, cv2.LINE_AA)
            pic = pic * .25 + ov * .75
    for x, z_ in ((-3, .3), (-1.9, 1.6), (-1.4, -1), (2, .2), (3.2, 1.9), (3.4, -.9)):          # as large as a hero
        for y0, y1, rr, tone in ((0, 1.05, .22, (120, 90, 150)), (1.05, 1.5, .24, (235, 215, 205))):
            a0, a1 = pt(x, y0, z_), pt(x, y1, z_); e = pt(x + rr, y0, z_); cv2.ellipse(pic, (int(a0[0]), int((a0[1] + a1[1]) / 2)), (int(e[0] - a0[0]), int(abs(a0[1] - a1[1]) / 2) + 2), 0, 0, 360, tone, -1, cv2.LINE_AA)
    cv2.imwrite(a[2], pic[..., ::-1], [cv2.IMWRITE_JPEG_QUALITY, 90]); print(a[2], len(V), 'corners', len(T), 'triangles')


main()
