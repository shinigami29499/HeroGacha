"""paint_face.py : paints clear mouth and nose lines and the small shadow of the nose on the face picture of a hero. Always starts from the stored picture, so it can run again after the builders.
python Tools/paint_face.py [red | celeste] [picture to write]     without a word: Lin, into Assets/Design"""
import os, sys
import numpy as np
from PIL import Image, ImageDraw
root = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); who = sys.argv[1] if len(sys.argv) > 1 else "red"
out = sys.argv[2] if len(sys.argv) > 2 else os.path.join(root, "Assets", {"red": "Design", "celeste": "Celeste"}[who], "picture5.png")
p = np.array(Image.open(os.path.join(root, "Storage/red-hero/model/picture5.png")).convert("RGBA")); k = 4
def layer(draw):
    ink = Image.new("L", (p.shape[1] * k, p.shape[0] * k)); draw(ImageDraw.Draw(ink)); return np.array(ink.resize((p.shape[1], p.shape[0]), Image.BOX))[..., None] / 255.
def lay(a, colour): p[..., :3] = (p[..., :3] * (1 - a) + np.array(colour) * a).astype(np.uint8)
def stroke(ink, pts, wide):                  # thin at both ends, like a pen
    pts = np.array(pts, np.float32); t = np.linspace(0, 1, 60)[:, None]
    c = (1 - t) ** 2 * pts[0] + 2 * t * (1 - t) * pts[1] + t ** 2 * pts[2]
    for (x, y), s in zip(c * k, t[:, 0]): r = max(1, wide * k / 2 * (.35 + .65 * np.sin(np.pi * s))); ink.ellipse((x - r, y - r, x + r, y + r), 255)
def shadow(ink): ink.polygon([(x * k, y * k) for x, y in ((492, 660), (511, 666), (530, 660), (521, 677), (511, 684), (501, 677))], 255)
LOOK = {"red": dict(mouth=((444, 768), (511, 782), (578, 768)), line=(112, 44, 52), lip=9), "celeste": dict(mouth=((448, 760), (511, 792), (574, 760)), line=(158, 70, 84), lip=8)}[who]      # Lin: straight; Celeste: a small smile
lay(layer(shadow) * .55, (220, 174, 166))    # shadow under the tip of the nose, in the shade of the skin
def lines(ink):
    stroke(ink, LOOK["mouth"], LOOK["lip"]); stroke(ink, [(488, 812), (511, 817), (534, 812)], 5); stroke(ink, [(494, 656), (511, 667), (528, 656)], 7)
lay(layer(lines), LOOK["line"])
Image.fromarray(p).save(out)
