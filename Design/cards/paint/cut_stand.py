"""Cuts the standing drawings off their plain green ground and puts them on one canvas. Run from anywhere with D:/AnimeArt/env/Scripts/python.exe cut_stand.py <picture> <out> [eye x, eye y, head]
Every patch of ground is taken out, also the gaps between strands, because no hero wears green. How much green a pixel has beyond its other colours says how much ground shines through; that share is taken out of its colour.
Beside the result: <out>-edge.png, the figure on dark and on light with four enlarged places of the edge. Look at it before the picture is handed over.
Canvas 1100 x 2300 (whole figure): middle between the eyes at (550, 332), head 270 high, as in Design/cards/RULE.md."""
import sys, pathlib
import numpy as np
from PIL import Image, ImageDraw
sys.path.insert(0, 'D:/AnimeArt')
import cv2
from free import ground, over
W, H, EX, EY, HEAD = 1100, 2300, 550, 332, 270
src, out = sys.argv[1:3]
p = np.asarray(Image.open(src).convert('RGB'), np.float32); green = p[..., 1] - np.maximum(p[..., 0], p[..., 2]); teal = np.minimum(p[..., 1], p[..., 2]) - p[..., 0]
blue = np.median(teal[:60]) > np.median(green[:60])          # Animagine often paints the green ground as a blue green: then the missing red is the key
if blue: green = teal
key = lambda q: np.minimum(q[..., 1], q[..., 2]) - q[..., 0] if blue else q[..., 1] - np.maximum(q[..., 0], q[..., 2])
top = np.median(green[:60]); B = ground(p, cv2.erode((green > top * .93).astype(np.uint8), np.ones((5, 5))) > 0)          # the ground, also where the figure hides it
full = np.maximum(key(B), top * .8); a = np.clip((1 - green / full - .07) / .88, 0, 1)
a[(cv2.dilate((a > .35).astype(np.uint8), np.ones((9, 9))) == 0) & (a < .12)] = 0          # grain of the ground
c = (p - B * (1 - a[..., None])) / np.maximum(a, .08)[..., None]; m = a < .999
if blue: d = np.maximum(key(c), 0) * m; c[..., 1] -= d; c[..., 2] -= d
else: c[..., 1] = np.where(m, np.minimum(c[..., 1], np.maximum(c[..., 0], c[..., 2])), c[..., 1])
r = np.dstack([c, a * 255]).clip(0, 255).astype(np.uint8)
im = Image.fromarray(r, 'RGBA')
if len(sys.argv) > 5:
    x, y, h = map(float, sys.argv[3:6]); s = HEAD / h; im = im.convert('RGBa').transform((W, H), Image.AFFINE, (1 / s, 0, x - EX / s, 0, 1 / s, y - EY / s), Image.BICUBIC).convert('RGBA')
im.save(out, optimize=True); r = np.asarray(im); a = r[..., 3]
print(im.size, 'green left in the edge:', int(((key(r[..., :3].astype(int)) > 12) & (a > 20)).sum()), 'pixels; touches the frame:', bool((a[:, 0] > 40).any() or (a[:, -1] > 40).any() or (a[0] > 40).any()))
both = [Image.fromarray(over(r, t)) for t in ((24, 18, 40), (238, 236, 230))]; h = 900; w = round(im.width * h / im.height)
S = Image.new('RGB', (w * 2 + 1820, h)); [S.paste(p.resize((w, h), 3), (w * i, 0)) for i, p in enumerate(both)]
part = (a > 25) & (a < 230); n = 150; score = Image.fromarray((part * 255).astype('uint8')).resize((im.width // n, im.height // n), Image.BOX); q = np.asarray(score); best = np.argsort(q.ravel())[::-1][:4]
for i, b in enumerate(best):
    y, x = divmod(int(b), q.shape[1]); box = (x * im.width // q.shape[1], y * im.height // q.shape[0]); box += (box[0] + n, box[1] + n)
    for j, p in enumerate(both): S.paste(p.crop(box).resize((450, 450), Image.NEAREST), (w * 2 + 10 + 455 * (i % 2) + 910 * j, 450 * (i // 2)))
S.save(str(pathlib.Path(out).with_suffix('')) + '-edge.png')
