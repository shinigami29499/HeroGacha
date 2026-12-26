"""paint_face.py : paints clear mouth and nose lines on the face picture of the red hero. Always starts from the stored picture, so it can run again after make_red.py."""
import cv2, numpy as np
src = "E:/Project/HeroGacha/Storage/red-hero/model/picture5.png"; out = "E:/Project/HeroGacha/Assets/Design/picture5.png"
p = cv2.imread(src, cv2.IMREAD_UNCHANGED); k = 4; ink = np.zeros((p.shape[0] * k, p.shape[1] * k), np.uint8)
def stroke(pts, wide):                       # thin at both ends, like a pen
    pts = np.array(pts, np.float32); t = np.linspace(0, 1, 60)[:, None]
    c = (1 - t) ** 2 * pts[0] + 2 * t * (1 - t) * pts[1] + t ** 2 * pts[2]
    for q, s in zip(c, t[:, 0]): cv2.circle(ink, tuple(int(v * k) for v in q), max(1, int(wide * k / 2 * (.35 + .65 * np.sin(np.pi * s)))), 255, -1, cv2.LINE_AA)
stroke([(444, 768), (511, 782), (578, 768)], 9)          # mouth
stroke([(488, 808), (511, 813), (534, 808)], 5)          # shade under the lip
stroke([(494, 656), (511, 667), (528, 656)], 7)          # under the tip of the nose
a = cv2.resize(ink, (p.shape[1], p.shape[0]), interpolation=cv2.INTER_AREA)[..., None] / 255.
p[..., :3] = (p[..., :3] * (1 - a) + np.array([52, 44, 112]) * a).astype(np.uint8)
cv2.imwrite(out, p)
