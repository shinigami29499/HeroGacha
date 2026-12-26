"""clouds.py : draws Assets/Stage/clouds.png, a strip of drawn clouds in three plain tones that repeats sideways. Red: light, green: middle tone, blue: thickness of the edge, alpha: shape."""
import cv2, numpy as np
W, H = 2048, 512; r = np.random.default_rng(11); K = 1
def noise(s):
    n = np.real(np.fft.ifft2(np.fft.fft2(r.standard_normal((H, W))) * np.exp(-(np.fft.fftfreq(W)[None] ** 2 + np.fft.fftfreq(H)[:, None] ** 2) * (s * np.pi) ** 2 * 2))); return n / n.std()
y, x = np.mgrid[0:H, 0:W].astype(np.float32); wx, wy = noise(26) * 6 + noise(6) * 1.6, noise(26) * 4 + noise(6) * 1.6
x2, y2 = x + wx, y + wy; light = np.zeros((H, W), np.float32); shape = np.zeros((H, W), bool)
for bank in range(9):
    cx, base, wide = r.uniform(0, W), r.uniform(170, 470), r.uniform(150, 420)
    balls = []
    for i in range(int(wide / 5)):
        u = r.uniform(-1, 1); tall = (1 - abs(u) ** 1.7) * wide * .34; rad = r.uniform(.35, 1) * (22 + 34 * (1 - abs(u))); balls.append((cx + u * wide, base - r.uniform(0, 1) ** 1.3 * tall, rad))
    for bx, by, rad in sorted(balls, key=lambda b: b[1] + r.uniform(-20, 20)):             # the lower ones lie in front
        dx = (x2 - bx + W / 2) % W - W / 2; dy = (y2 - by) * 1.15; d2 = dx * dx + dy * dy; on = (d2 < rad * rad) & (y2 < base + 6)
        z = np.sqrt(np.maximum(rad * rad - d2, 0)); l = (dx * .55 - dy * .70 + z * .30) / rad - np.clip((by - (base - wide * .30)) / (wide * .5), 0, 1) * .45
        light[on] = l[on]; shape |= on
on = shape.astype(np.float32); light = cv2.GaussianBlur(light * on, (0, 0), 7) / np.maximum(cv2.GaussianBlur(on, (0, 0), 7), .05) * .75 + light * .25       # facets melt into large drawn areas
a = cv2.GaussianBlur(shape.astype(np.float32), (0, 0), 1.1); hard = lambda t: cv2.GaussianBlur((light > t).astype(np.float32), (0, 0), 1.0)
o = np.dstack([a * 0, hard(-.05), hard(.34), a]); o[..., 0] = np.clip(cv2.GaussianBlur(shape.astype(np.float32), (0, 0), 9), 0, 1)
cv2.imwrite("E:/Project/HeroGacha/Assets/Stage/clouds.png", (np.clip(o, 0, 1) * 255).astype(np.uint8))
