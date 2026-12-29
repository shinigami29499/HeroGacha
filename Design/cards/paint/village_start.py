"""The rough start of Places/village: a street at night, wooden houses, one of them burning a little right of the middle. Left third quiet (Lin stands there), lowest third dark ground (the words), upper right corner plain sky (Skip).
Run from cards-xl; writes start/village.png, 1536 x 712."""
import random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
K = 2; W, H = 1536, 712
def s(p): return [(x * K, y * K) for x, y in p]
def light(img, x, y, rx, ry, c, a):
    yy, xx = np.mgrid[0:H * K, 0:W * K]; d = np.sqrt(((xx / K - x) / rx) ** 2 + ((yy / K - y) / ry) ** 2)
    f = (np.clip(1 - d, 0, 1) ** 1.6 * a)[..., None]; n = np.asarray(img, np.float32)
    return Image.fromarray(np.uint8(np.clip(n * (1 - f) + np.array(c, np.float32) * f, 0, 255)))
t = np.linspace(0, 1, H * K)[:, None, None]
img = Image.fromarray(np.uint8(np.broadcast_to(np.array([24, 26, 46]) * (1 - t) + np.array([74, 58, 78]) * t, (H * K, W * K, 3))))
img = light(img, 890, 330, 620, 330, (168, 84, 58), .8)
d = ImageDraw.Draw(img)
d.polygon(s([(0, 360), (180, 318), (400, 352), (640, 322), (900, 350), (1180, 312), (1536, 356), (1536, 470), (0, 470)]), fill=(48, 42, 62))
# ground: a street that comes towards us
d.rectangle((0, 440 * K, W * K, H * K), fill=(44, 38, 52))
d.polygon(s([(742, 440), (838, 440), (1230, 712), (330, 712)]), fill=(78, 60, 62))
img = light(img, 850, 455, 420, 150, (190, 108, 66), .75); d = ImageDraw.Draw(img)
def house(x, base, w, h, roof, wall, top, side=1, window=None, beams=(34, 28, 38)):
    """Gable front towards the street, long roof to the outside."""
    y = base - h; dx = w * .9 * -side
    d.polygon(s([(x, base), (x, y), (x + dx, y - 6), (x + dx, base - 4)]), fill=tuple(int(v * .7) for v in wall))
    d.polygon(s([(x, y), (x, base), (x + w * side, base), (x + w * side, y), (x + w * side / 2, y - roof)]), fill=wall)
    for i in range(1, 6):
        q = x + w * side * i / 6; d.line(s([(q, y - roof * (1 - abs(i / 3 - 1)) + 8), (q, base)]), fill=beams, width=2)
    for a, b in (((x, y), (x + w * side, y)), ((x, base), (x, y)), ((x + w * side, base), (x + w * side, y)), ((x, base - h * .45), (x + w * side, base - h * .45))): d.line(s([a, b]), fill=beams, width=5 * K)
    p = x + w * side / 2
    d.polygon(s([(p, y - roof - 14), (x - 16 * side, y + 14), (x + dx - 14 * side, y + 8), (p + dx, y - roof - 14)]), fill=top)
    d.line(s([(x - 16 * side, y + 14), (p, y - roof - 12), (x + w * side + 16 * side, y + 14)]), fill=tuple(int(v * .75) for v in top), width=10 * K)
    d.rectangle(s([(min(x + w * side * .36, x + w * side * .64), base - h * .42), (max(x + w * side * .36, x + w * side * .64), base)])[0] + s([(0, 0), (max(x + w * side * .36, x + w * side * .64), base)])[1], fill=beams)
# far to near: right row, left row
house(1010, 452, 74, 62, 46, (92, 62, 58), (46, 38, 52), -1)
house(690, 450, 62, 54, 40, (98, 66, 58), (48, 40, 54), 1)
house(560, 470, 92, 84, 62, (82, 58, 60), (42, 36, 52), 1)
house(330, 510, 140, 128, 88, (62, 48, 58), (34, 32, 48), 1)
house(60, 580, 190, 190, 124, (44, 38, 52), (26, 26, 42), 1)
house(1330, 520, 130, 126, 86, (74, 54, 58), (38, 34, 48), -1)
house(1530, 610, 180, 200, 130, (46, 38, 50), (28, 26, 42), -1)
# the burning house: x 800 to 960
d.polygon(s([(806, 468), (806, 366), (880, 296), (956, 366), (956, 468)]), fill=(250, 176, 84))
for x in (806, 842, 880, 918, 956): d.line(s([(x, 468), (x, 366 if x in (806, 956) else 330)]), fill=(52, 28, 30), width=7 * K)
for a, b in (((794, 378), (880, 292)), ((880, 292), (968, 378)), ((806, 416), (956, 416)), ((806, 368), (956, 368))): d.line(s([a, b]), fill=(52, 28, 30), width=8 * K)
def flame(l, x, y, w, h, c):
    pts = [(x - w / 2, y), (x - w * .52, y - h * .3), (x - w * .22, y - h * .55), (x + w * .06, y - h), (x + w * .1, y - h * .62), (x + w * .4, y - h * .42), (x + w * .5, y - h * .15), (x + w / 2, y)]
    l.polygon(s(pts), fill=c)
random.seed(4)
for c, k, n in (((206, 84, 44), 1, 9), ((240, 138, 58), .74, 9), ((255, 206, 118), .45, 8)):
    for i in range(n):
        x = 806 + 150 * i / (n - 1); mid = 1 - abs(x - 881) / 110
        flame(d, x, 372 - 50 * mid * k, 58 * k + 8, (70 + 130 * mid + random.randint(-12, 18)) * k, c)
for x in (824, 861, 899, 937): flame(d, x, 466, 30, 74, (255, 214, 130))
img = img.filter(ImageFilter.GaussianBlur(1.6))
img = light(img, 881, 330, 300, 240, (255, 160, 84), .34)
# soft darkness at the left, below and in the upper right corner
n = np.asarray(img, np.float32); yy, xx = np.mgrid[0:H * K, 0:W * K]; xx = xx / K; yy = yy / K
f = 1 - .38 * np.clip((520 - xx) / 520, 0, 1) - .42 * np.clip((yy - 470) / 242, 0, 1) - .25 * np.clip((xx - 1150) / 386, 0, 1)
img = Image.fromarray(np.uint8(np.clip(n * np.clip(f, .2, 1)[..., None], 0, 255)))
img.resize((W, H), 1).save("start/village.png")
