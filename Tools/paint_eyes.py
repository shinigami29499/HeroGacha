"""paint_eyes.py : Celeste's own eyes, brows and lids, drawn by us in the places of the pictures of our VRoid hero: round soft irises, a thin clean lid line, bright eyeballs, light brows.
python Tools/paint_eyes.py [folder]     writes picture3, 4, 7, 8, 9 and 10; without a word into Assets/Celeste. Run after make_celeste.py, which writes the pictures of the source there."""
import os, sys
import numpy as np
from PIL import Image, ImageDraw
root = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); folder = sys.argv[1] if len(sys.argv) > 1 else os.path.join(root, "Assets", "Celeste")
K = 4
def grid(w, h): return np.meshgrid(np.arange(w) + .5, np.arange(h) + .5)
def soft(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def save(n, rgb, alpha): Image.fromarray((np.clip(np.dstack([rgb, alpha]), 0, 1) * 255).astype(np.uint8)).save(os.path.join(folder, f"picture{n}.png"))
def mask(w, h, draw):
    im = Image.new("L", (w * K, h * K)); draw(ImageDraw.Draw(im)); return np.array(im.resize((w, h), Image.BOX)) / 255.
def shape(d, pts): d.polygon([(x * K, y * K) for x, y in pts], 255)
def flip(a): return np.maximum(a, a[:, ::-1])                                          # the right half mirrors the left one

# iris: a circle of radius 118 around (255, 248) and (769, 248); the light comes from the same side in both eyes
x, y = grid(1024, 512); rgb = np.zeros((512, 1024, 3)) + (.42, .22, .50); alpha = np.zeros((512, 1024))
for cx in (255, 769):
    dx, dy = x - cx, y - 248; r = np.hypot(dx, dy); t = np.clip((dy + 118) / 236, 0, 1)[..., None]; here = r < 140
    c = np.where(t < .5, np.array([.50, .28, .60]) + (np.array([.76, .47, .80]) - [.50, .28, .60]) * t * 2, np.array([.76, .47, .80]) + (np.array([1.0, .80, .93]) - [.76, .47, .80]) * (t - .5) * 2)
    def lay(m, colour): return c * (1 - m[..., None]) + np.array(colour) * m[..., None]
    c = lay(.75 * (1 - soft(.80, 1.12, np.hypot(dx / 40, dy / 48))), (.34, .15, .42))                       # pupil, soft at its edge
    c = lay(.55 * soft(60, 110, -dy + abs(dx) * .15), (.30, .14, .38))                                      # shade of the lid
    c = lay(soft(100, 108, r), (.38, .18, .44))                                                             # rim
    c = lay(1 - soft(.92, 1.08, np.hypot((dx + 40) / 35, (dy + 46) / 41)), (1, 1, 1))                       # the large light
    c = lay(1 - soft(.88, 1.12, np.hypot((dx - 42) / 17, (dy - 48) / 19)), (1, .97, 1))                     # the small one across
    rgb[here] = c[here]; alpha = np.where(here, 1 - soft(117, 120, r), alpha)
save(3, rgb, alpha)
save(4, np.ones((512, 1024, 3)), np.zeros((512, 1024)))                                # the lights are in the iris

# eyeball: nearly white, only a narrow soft shade under the upper lid
edge = 176 + 46 * (np.minimum(abs(x - 250), abs(x - 774)) / 230) ** 2; k = soft(-10, 14, y - edge)[..., None]
save(7, np.array([.86, .79, .86]) * (1 - k) + np.array([.985, .96, .97]) * k, np.ones((512, 1024)))

# lids, 1024 x 256. The lower edge of the band (y 113) lies on the rim of the upper lid
def arc(xs, base, high, power=1.0, lean=.5):
    t = (np.array(xs) - xs[0]) / (xs[-1] - xs[0]); return base - high * np.sin(np.pi * t ** (np.log(.5) / np.log(lean))) ** power
xs = np.linspace(106, 496, 60); top = arc(xs, 113, 43, .72, .42)
lid = mask(1024, 256, lambda d: (shape(d, list(zip(xs, top)) + [(496, 114), (106, 114)]), shape(d, [(100, 88), (150, 84), (150, 114), (128, 114), (123, 126), (117, 138), (110, 124), (104, 106)])))
xs2 = np.linspace(200, 366, 50); fold = arc(xs2, 62, 30, .9, .5); crease = mask(1024, 256, lambda d: shape(d, list(zip(xs2, fold - 1.6)) + list(zip(xs2[::-1], fold[::-1] + 1.6))))
xs3 = np.linspace(196, 372, 40); low = 124 + 5 * np.sin(np.pi * (xs3 - 196) / 176); under = mask(1024, 256, lambda d: shape(d, list(zip(xs3, low - 1.2)) + list(zip(xs3[::-1], low[::-1] + 2.2))))
lid, crease, under = flip(lid), flip(crease), flip(under); x, y = grid(1024, 256); rgb = np.zeros((256, 1024, 3)) + (.27, .16, .18)
rgb += (np.array([.22, .10, .08]) * (soft(84, 112, y) * soft(150, 260, np.minimum(x, 1024 - x)) * (1 - soft(330, 430, np.minimum(x, 1024 - x))))[..., None])      # warmer and lighter at the rim
rgb = np.where((crease > .02)[..., None], (.80, .58, .53), rgb); rgb = np.where((under > .02)[..., None], (.66, .43, .44), rgb)
save(10, rgb, np.maximum(np.maximum(lid, crease), under))
save(9, np.zeros((256, 1024, 3)) + (.30, .18, .19), np.zeros((256, 1024)))          # no single lashes: from the side they stood as thin lines before the iris
# brows: thin, light, round
xs = np.linspace(104, 452, 60); t = (xs - 104) / 348; mid = 170 - 26 * np.sin(np.pi * t ** 1.35) ** .9; half = 10.5 * np.minimum(1, t * 1.6 + .12) * np.minimum(1, (1 - t) * 6 + .35)
save(8, np.zeros((256, 1024, 3)) + (.66, .49, .38), flip(mask(1024, 256, lambda d: shape(d, list(zip(xs, mid - half)) + list(zip(xs[::-1], (mid + half)[::-1]))))))
