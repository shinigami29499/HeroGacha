"""ground.py : paints Assets/Stage/ground.png, the garden court seen from above, 20 x 14 metres, repeating to left and right. Thousands of brush dabs: moss, earth, worn slabs, leaves and petals. Top of the picture is far from us."""
import cv2, numpy as np, sys
W, H, MX, MZ = 2560, 1792, 20.0, 14.0; P = W / MX; r = np.random.default_rng(11)
fx, fy = np.fft.fftfreq(W)[None], np.fft.fftfreq(H)[:, None]; F = fx ** 2 + fy ** 2
def noise(m):
    n = np.real(np.fft.ifft2(np.fft.fft2(r.standard_normal((H, W))) * np.exp(-F * (m * P * np.pi) ** 2 * .5))); return (n / n.std()).astype(np.float32)
col = lambda h: np.array([int(h[i:i + 2], 16) for i in (4, 2, 0)], np.float32)
def mix(a, b, t): t = np.clip(t, 0, 1)[..., None]; return a * (1 - t) + b * t
z = (np.arange(H, dtype=np.float32) / P)[:, None] + 0 * fx.astype(np.float32); big, mid, low = noise(1.6), noise(.7), noise(.28)
middle = np.exp(-((z - 7.4) / 2.5) ** 2)                                # the lane where they fight is lighter and trodden
base = mix(col("2c5a4c"), col("467f58"), .5 + .42 * big + .2 * mid); base = mix(base, col("7fa862"), (mid + .5 * big - .35) * .8 + middle * .25); base = mix(base, col("2a5660"), (-big - .75) * .8)
earth = np.clip(noise(1.1) * .7 + middle * 1.0 - .85, 0, 1); base = mix(base, col("8a6f4d"), earth * 1.3)
o = base.copy()
def poly(pts, tone, a=1.0):
    """A closed shape, also over the left and right rim."""
    global o
    for s in (-W, 0, W):
        q = pts + (s, 0); x0, y0 = np.floor(q.min(0)).astype(int) - 2; x1, y1 = np.ceil(q.max(0)).astype(int) + 3; x0, y0, x1, y1 = max(0, x0), max(0, y0), min(W, x1), min(H, y1)
        if x1 <= x0 or y1 <= y0: continue
        m = np.zeros((y1 - y0, x1 - x0), np.uint8); cv2.fillPoly(m, [np.round((q - (x0, y0)) * 16).astype(np.int32)], 255, cv2.LINE_AA, 4); k = (m.astype(np.float32) / 255 * a)[..., None]
        o[y0:y1, x0:x1] = o[y0:y1, x0:x1] * (1 - k) + np.asarray(tone, np.float32) * k
t8 = np.linspace(0, 2 * np.pi, 9)[:-1]
def dabs(n, size, jitter, a, long=2.0):
    for _ in range(n):
        x, y = r.uniform(0, W), r.uniform(0, H); s = size * P * r.uniform(.5, 1.4); turn = r.normal(.1, .7); rough = r.uniform(.75, 1.15, 8)
        u, v = np.cos(t8) * s * long * rough, np.sin(t8) * s * rough * .8; c = o[int(y), int(x)] * r.uniform(1 - jitter, 1 + jitter) + r.normal(0, 40 * jitter, 3)
        poly(np.stack([x + u * np.cos(turn) - v * np.sin(turn), y + u * np.sin(turn) + v * np.cos(turn)], 1), c, a)
dabs(2600, .28, .13, .75); dabs(4200, .13, .16, .7)
o = o * .62 + cv2.GaussianBlur(np.concatenate([o[:, -200:], o, o[:, :200]], 1), (0, 0), 26)[:, 200:-200] * .38; o = o * .93 + o.mean((0, 1)) * .07      # calm: the figures are the sharpest thing
# worn slabs: cells around loose points; many are missing or sunk in moss
pts = [(x + (.0 if j % 2 else .55) + r.uniform(-.17, .17), y + r.uniform(-.13, .13)) for j, y in enumerate(np.arange(2.4, 13, .95)) for x in np.arange(0, MX, MX / 18)]; pts = np.array(pts)
near = np.concatenate([pts + (s, 0) for s in (-MX, 0, MX)])
for px, py in pts:
    keep = middle[min(H - 1, int(py * P)), 0] * 1.15 + r.uniform(-.55, .10) + .28 * mid[min(H - 1, int(py * P)), int(px * P) % W]
    if keep < .46: continue
    cell = np.array([(-1.2, -1.2), (1.2, -1.2), (1.2, 1.2), (-1.2, 1.2)], float)     # cut by the middle lines to all neighbours
    for qx, qy in near[(np.hypot(*(near - (px, py)).T) < 2.2) & (np.hypot(*(near - (px, py)).T) > .01)]:
        d = np.array((qx - px, qy - py)); L = np.hypot(*d); d /= L; lim = L / 2 - .045; out = []
        for a, b in zip(cell, np.roll(cell, -1, 0)):
            da, db = a @ d - lim, b @ d - lim
            if da <= 0: out.append(a)
            if da * db < 0: out.append(a + (b - a) * da / (da - db))
        cell = np.array(out)
        if len(cell) < 3: break
    if len(cell) < 3: continue
    for _ in range(2): cell = np.stack([cell * .82 + np.roll(cell, -1, 0) * .18, cell * .18 + np.roll(cell, -1, 0) * .82], 1).reshape(-1, 2)      # round corners
    at = np.array((px, py)); q = (cell + at + r.normal(0, .008, cell.shape)) * P; tone = mix(col("7d9180"), col("a39f86"), np.array(r.uniform(0, 1))) * r.uniform(.88, 1.06)
    mid_ = cell.mean(0); grown = lambda k: ((cell - mid_) * k + mid_ + at) * P
    poly(grown(1.03) + (-11, -9), col("1f3b38"), .42); poly(grown(1.035) + (0, 5), col("1c2f30"), .92); poly(grown(1.022), col("22302f"), .92)          # shadow, thickness and drawn line
    poly(q, tone * 1.20 + 8); poly(grown(.955) + (-3, 2.5), tone * .80); poly(grown(.925) + (-.5, .5), tone)
    for _ in range(13):                                                  # brushwork and moss on the slab
        c = cell[r.integers(len(cell))] * r.uniform(.1, .72) + at; s = r.uniform(.05, .17) * P; rough = r.uniform(.7, 1.2, 8); green = r.random() < .5
        poly(np.stack([c[0] * P + np.cos(t8) * s * 1.7 * rough, c[1] * P + np.sin(t8) * s * .7 * rough], 1), col("6d9465") if green else tone * r.uniform(.9, 1.1), .55)
    if r.random() < .35:                                                # a crack
        a = r.uniform(0, 6.28); w = np.array([cell.mean(0) + at + np.array((np.cos(a), np.sin(a))) * k + r.normal(0, .03, 2) for k in np.linspace(-.42, .3, 6)]) * P
        cv2.polylines(o, [np.round(w * 16).astype(np.int32)], False, (tone * .5).tolist(), 2, cv2.LINE_AA, 4)
# tufts of grass over the edges, clover, fallen leaves and petals
def blade(x, y, l, a, w, c): d = np.array((np.cos(a), np.sin(a))); s = np.array((-d[1], d[0])) * w; b = np.array((x, y)); poly(np.array([b - s, b + d * l * .5 - s * .8, b + d * l, b + d * l * .5 + s * .8, b + s]), c)
for _ in range(900):
    x, y = r.uniform(0, W), r.uniform(0, H)
    if r.random() < middle[int(y), 0] * .72: continue
    c = base[int(y), int(x)]; light = r.uniform(.9, 1.28)
    for k in range(r.integers(3, 7)): blade(x + r.normal(0, 5), y + r.normal(0, 2), r.uniform(9, 24), -np.pi / 2 + r.normal(0, .6), r.uniform(1.6, 3), np.clip(c * light + (0, 14, 6), 0, 235))
for n, tones, s in ((110, ("e08a3a", "c9562f", "f0b04a"), 7), (80, ("d98ab8", "f0c6d8"), 4.5), (150, ("a8cc74", "86b868"), 5)):
    for _ in range(n):
        x, y = r.uniform(0, W), r.uniform(0, H); a = r.uniform(0, 6.28); c = col(tones[r.integers(len(tones))]); l = s * r.uniform(1.2, 2.4); poly(np.array([[x, y]]) + (2, 4) + np.stack([np.cos(t8) * l * .6, np.sin(t8) * l * .3], 1), col("1c3a34"), .35); blade(x, y, l * 1.6, a, l * .45, c)
o = np.clip(o, 0, 255) * (1 + .02 * low[..., None]); cv2.imwrite(sys.argv[1] if len(sys.argv) > 1 else "Assets/Stage/ground.png", np.clip(o, 0, 255).astype(np.uint8))
