"""floor.py : draws Assets/Stage/floor.png, the paving of the arena, 8 x 8 metres, repeating on all sides. Plain tones, ink joints, worn light edges. Alpha 0..1 marks what glows (lava in the cracks)."""
import cv2, numpy as np
N = 2048; M = 8.0; P = N / M; r = np.random.default_rng(5)
F = np.fft.fftfreq(N)[None] ** 2 + np.fft.fftfreq(N)[:, None] ** 2
def noise(metres):
    n = np.real(np.fft.ifft2(np.fft.fft2(r.standard_normal((N, N))) * np.exp(-F * (metres * P * np.pi) ** 2 * .5))); return (n / n.std()).astype(np.float32)
y, x = np.mgrid[0:N, 0:N].astype(np.float32) / P                       # metres; y = 0 is far from us
wx, wy = x + noise(.25) * .010 + noise(.05) * .0035, y + noise(.25) * .010 + noise(.05) * .0035
def cover(d, soft=1.2): return np.clip(.5 - d * P / soft, 0, 1)[..., None]     # d < 0 is inside
col = lambda h: np.array([int(h[i:i + 2], 16) for i in (4, 2, 0)], np.float32)
INK, TONES = col("2a2430"), [col(h) for h in ("8f8890", "9a9296", "857f8b", "a39a98", "8c8285")]
o = np.zeros((N, N, 3), np.float32) + INK; glow = np.zeros((N, N), np.float32)
wash, fine = noise(.55), noise(.09)
def paint(d, tone, nearx, neary):
    """One slab. d: distance to its edge (negative inside); nearx, neary: direction to the closest edge, for light and shadow on the bevel."""
    global o
    c = np.zeros((N, N, 3), np.float32) + tone
    c = np.where((wash + fine * .35 > .75)[..., None], c * 1.09, c); c = np.where((wash + fine * .35 < -.8)[..., None], c * .88, c)
    face = nearx * .55 + neary * .83                                    # light comes from the right and from our side
    edge = d + .030 + fine * .007
    c = np.where((edge > 0)[..., None], np.where((face > 0)[..., None], tone * 1.30 + 10, tone * .66), c)
    o = o * (1 - cover(d)) + c * cover(d)
# rows from far to near: height in metres, kind
rows = [(1.05, "slab"), (.95, "slab"), (.12, "line"), (.62, "key"), (.12, "line"), (1.1, "slab"), (.9, "slab"), (1.14, "slab"), (.12, "line"), (.62, "key"), (.12, "line"), (1.14, "slab")]
assert abs(sum(h for h, _ in rows) - M) < 1e-6, sum(h for h, _ in rows)
top = 0; slabs = []
for h, kind in rows:
    if kind == "slab": cuts = np.sort((np.arange(6) + r.uniform(-.2, .2, 6)) * M / 6 + r.uniform(0, 1))
    else: cuts = np.arange(5 if kind == "line" else 10) * M / (5 if kind == "line" else 10) + (.3 if kind == "line" else 0)
    for i, a in enumerate(cuts): slabs.append((a, (cuts[(i + 1) % len(cuts)] - a) % M or M, top, h, kind))
    top += h
for a, w, t, h, kind in slabs:
    cx, cy = a + w / 2, t + h / 2; dx = (wx - cx + M / 2) % M - M / 2; dy = (wy - cy + M / 2) % M - M / 2; gap, rnd = .012, .03
    qx, qy = np.abs(dx) - (w / 2 - gap - rnd), np.abs(dy) - (h / 2 - gap - rnd)
    d = np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - rnd
    side = qx > qy; tone = TONES[r.integers(len(TONES))] * r.uniform(.93, 1.05)
    if kind == "line": tone = col("6b6474")
    if kind == "key": tone = col("a89c98") * r.uniform(.96, 1.03)
    paint(d, tone, np.where(side, np.sign(dx), 0), np.where(side, 0, np.sign(dy)))
    if kind == "key":                                                   # carved meander: dark groove with a light lip
        u, v = dx / w * 10, dy / h * 6.2; line = np.full((N, N), 9., np.float32)
        pts = [(-5, 2), (-3.4, 2), (-3.4, -2), (3.2, -2), (3.2, 1.2), (-1.2, 1.2), (-1.2, -.5), (1.2, -.5)], [(-3.4, 2), (5, 2)]
        for q in pts:
            for (x0, y0), (x1, y1) in zip(q, q[1:]):
                k = np.clip(((u - x0) * (x1 - x0) + (v - y0) * (y1 - y0)) / ((x1 - x0) ** 2 + (y1 - y0) ** 2), 0, 1); line = np.minimum(line, np.hypot((u - x0 - k * (x1 - x0)) * w / 10, (v - y0 - k * (y1 - y0)) * h / 6.2))
        inside = cover(d + .035); lip = cover(np.roll(line, (-3, -3), (0, 1)) - .020) * inside; o = o * (1 - lip) + (tone * 1.3 + 8) * lip
        cut = cover(line - .019) * inside; o = o * (1 - cut) + (INK * 1.15) * cut
# cracks: crooked ink lines that branch, thick at the start; a light lip on one side
def walk(px, py, ang, length, wide, lava=False, depth=0):
    pts = [(px, py, wide if depth else 0)]; n = max(3, int(length / .11))
    for i in range(n):
        ang += r.normal(0, .42); s = .11 * r.uniform(.6, 1.4); px += math_cos(ang) * s; py += math_sin(ang) * s; pts.append((px, py, wide * (1 - (i + 1) / n) ** .7 * (min(1, (i + 1.5) / 3.5) if depth == 0 else 1)))
        if depth < 2 and r.random() < (.16 if lava else .20): yield from walk(px, py, ang + r.choice((-1, 1)) * r.uniform(.6, 1.2), length * (1 - i / n) * .55, pts[-1][2] * .7, lava, depth + 1)
    yield pts
from math import cos as math_cos, sin as math_sin
def draw(lines, grow, shift=(0, 0)):
    m = np.zeros((N, N), np.uint8)
    for pts in lines:
        for (x0, y0, w0), (x1, y1, w1) in zip(pts, pts[1:]):
            d = np.array((x1 - x0, y1 - y0)); L = np.hypot(*d) + 1e-6; nn = np.array((-d[1], d[0])) / L
            quad = np.array([(x0, y0) + nn * (w0 + grow), (x1, y1) + nn * (w1 + grow), (x1, y1) - nn * (w1 + grow), (x0, y0) - nn * (w0 + grow)])
            for ox in (-M, 0, M):
                for oy in (-M, 0, M): cv2.fillPoly(m, [np.round((quad + (ox + shift[0], oy + shift[1])) * P * 16).astype(np.int32)], 255, cv2.LINE_AA, 4)
            for ox in (-M, 0, M):
                for oy in (-M, 0, M): cv2.circle(m, (int((x1 + ox + shift[0]) * P * 16), int((y1 + oy + shift[1]) * P * 16)), int((w1 + grow) * P * 16), 255, -1, cv2.LINE_AA, 4)
    return (m / 255.).astype(np.float32)[..., None]
plain = [l for _ in range(13) for l in walk(r.uniform(0, M), r.uniform(0, M), r.uniform(0, 6.3), r.uniform(.5, 1.3), .009)]
m = draw(plain, .004, (.010, .012)); o = o * (1 - m) + np.clip(o * 1.28, 0, 235) * m; m = draw(plain, 0); o = o * (1 - m) + INK * m
fire = [l for px, py, a in ((1.0, 6.6, .25), (5.2, 2.9, -.3), (6.4, 5.2, 2.6)) for l in walk(px, py, a, 2.3, .040, True)]
for grow, tone, g in ((.040, col("4a3038"), 0), (.022, INK * .8, 0), (.006, col("d8381a"), .55), (-.004, col("ff8a22"), .85), (-.014, col("ffe08a"), 1)):
    m = draw([[(a, b, w) for a, b, w in l if w + grow > .003] or [(0, -99, 0)] for l in fire], grow); o = o * (1 - m) + tone * m; glow = np.maximum(glow * (1 - m[..., 0]), g * m[..., 0])
cv2.imwrite("E:/Project/HeroGacha/Assets/Stage/floor.png", np.dstack([np.clip(o, 0, 255), 255 - glow * 255]).astype(np.uint8))
cv2.imwrite("E:/Project/HeroGacha/Logs/look.png", cv2.resize(np.clip(o, 0, 255).astype(np.uint8), (1100, 1100), interpolation=cv2.INTER_AREA))
