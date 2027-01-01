"""paint_face.py : paints clear mouth and nose lines and the small shadow of the nose on the face picture of a hero. Always starts from the stored picture, so it can run again after the builders.
python Tools/paint_face.py [red | celeste | lielle | eva | mor | nashira | isveig | severine | reinhart | solenne | amarante | suyin | celestia] [picture to write]     without a word: Lin, into Assets/Design"""
import os, sys
import numpy as np
from PIL import Image, ImageDraw
root = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); who = sys.argv[1] if len(sys.argv) > 1 else "red"
out = sys.argv[2] if len(sys.argv) > 2 else os.path.join(root, "Assets", {"red": "Design", "celeste": "Celeste", "lielle": "Lielle", "eva": "Eva", "mor": "Mor", "nashira": "Nashira", "isveig": "Isveig", "severine": "Severine", "reinhart": "Reinhart", "solenne": "Solenne", "celestia": "Celestia", "amarante": "Amarante", "suyin": "Suyin"}[who], "picture5.png")
R = 2                                        # kept twice the size of the source's picture, so that the drawn lines stay sharp
source = Image.open(os.path.join(root, "Storage/red-hero/model/picture5.png")).convert("RGBA"); w, h = source.size
p = np.array(source.resize((w * R, h * R), Image.LANCZOS)); k = 4
def layer(draw):
    ink = Image.new("L", (w * k * R, h * k * R)); draw(ImageDraw.Draw(ink)); return np.array(ink.resize((p.shape[1], p.shape[0]), Image.BOX))[..., None] / 255.
def lay(a, colour): p[..., :3] = (p[..., :3] * (1 - a) + np.array(colour) * a).astype(np.uint8)
def stroke(ink, pts, wide):                  # thin at both ends, like a pen
    pts = np.array(pts, np.float32); t = np.linspace(0, 1, 60)[:, None]
    c = (1 - t) ** 2 * pts[0] + 2 * t * (1 - t) * pts[1] + t ** 2 * pts[2]
    for (x, y), s in zip(c * k * R, t[:, 0]): r = max(1, wide * k * R / 2 * (.35 + .65 * np.sin(np.pi * s))); ink.ellipse((x - r, y - r, x + r, y + r), 255)
def shadow(ink): ink.polygon([(x * k * R, y * k * R) for x, y in ((492, 660), (511, 666), (530, 660), (521, 677), (511, 684), (501, 677))], 255)
LOOK = {"suyin": dict(mouth=((484, 777), (511, 776), (538, 777)), line=(170, 108, 102), lip=5), "amarante": dict(mouth=((478, 777), (511, 775), (544, 778)), line=(168, 104, 98), lip=6), "red": dict(mouth=((448, 780), (511, 773), (576, 780)), line=(104, 34, 42), lip=9), "celeste": dict(mouth=((446, 775), (511, 777), (578, 775)), line=(150, 62, 74), lip=9), "lielle": dict(mouth=((448, 775), (511, 777), (576, 775)), line=(134, 74, 96), lip=8),
        "eva": dict(mouth=((456, 776), (511, 776), (566, 776)), line=(124, 56, 60), lip=8), "mor": dict(mouth=((446, 775), (511, 778), (578, 775)), line=(140, 76, 100), lip=8), "severine": dict(mouth=((474, 778), (511, 775), (548, 778)), line=(134, 66, 72), lip=7), "isveig": dict(mouth=((470, 777), (511, 776), (552, 777)), line=(112, 66, 72), lip=6), "nashira": dict(mouth=((462, 768), (511, 785), (560, 768)), line=(142, 66, 86), lip=7), "reinhart": dict(mouth=((468, 783), (511, 771), (554, 783)), line=(120, 58, 50), lip=7, skin=(250, 214, 183)), "celestia": dict(mouth=((474, 776), (511, 777), (548, 776)), line=(150, 84, 78), lip=5), "solenne": dict(mouth=((462, 776), (511, 776), (560, 776)), line=(150, 74, 70), lip=6)}[who]      # along the edges of the lips (height 776 in the picture); the smile of Celeste is in the shape of her mouth
if who in ("amarante", "suyin"):          # hardly any colour on the lips (sheet)
    q = p[..., :3].astype(float); plain = np.median(q.reshape(-1, 3), 0); y_, x_ = np.mgrid[0:p.shape[0], 0:p.shape[1]] / R; pink = (np.clip((q[..., 0] - q[..., 1] - 30) / 16, 0, 1) * (np.abs(x_ - 511) < 90) * (np.abs(y_ - 785) < 45))[..., None]; p[..., :3] = np.clip(q * (1 - .85 * pink) + np.array((250, 228, 214)) * .85 * pink, 0, 255)
if "skin" in LOOK:          # a skin of another tone, the lips in the colour of the skin
    q = p[..., :3].astype(float); plain = np.median(q.reshape(-1, 3), 0); pink = np.clip((q[..., 0] - q[..., 1] - 34) / 20, 0, 1)[..., None]; q = q * (1 - .8 * pink) + plain * .8 * pink; p[..., :3] = np.clip(q * np.array(LOOK["skin"]) / plain, 0, 255)
lay(layer(shadow) * (.0 if who in ("red", "isveig", "severine", "nashira", "reinhart", "solenne", "amarante", "suyin", "celestia") else .55), (220, 174, 166))    # shadow under the tip of the nose, in the shade of the skin
if who not in ("red", "eva", "mor", "isveig", "severine", "nashira", "reinhart", "amarante", "suyin"):          # a light blush under the eyes; not the sisters, it made them look like children (design lead, 29 December 2026)
    x, y = np.meshgrid(np.arange(w * R) / R, np.arange(h * R) / R)
    for cx in (322, 702): lay((.24 * np.exp(-(((x - cx) / 66.) ** 2 + ((y - 640) / 34.) ** 2)))[..., None], (246, 146, 146))
if who in ("solenne", "celestia"):          # no red on the lips, only the thin line of the sheet
    x, y = np.meshgrid(np.arange(w * R) / R, np.arange(h * R) / R); lay((.85 * np.clip(1.5 - np.abs(x - 511) / 74., 0, 1) * np.exp(-((y - 777) / 15.) ** 4))[..., None], (249, 226, 212))
def lines(ink):
    stroke(ink, LOOK["mouth"], LOOK["lip"])
    if who not in ("red", "isveig", "severine", "nashira", "reinhart", "solenne", "amarante", "suyin", "celestia"): stroke(ink, [(494, 656), (511, 667), (528, 656)], 7)
lay(layer(lines), LOOK["line"])
if who in ("severine", "isveig", "nashira", "reinhart", "amarante", "suyin"):          # a short soft shadow beside the nose and a thin line under it, no red dash (Design lead's target face)
    x, y = np.meshgrid(np.arange(w * R) / R, np.arange(h * R) / R); lay((.55 * np.clip(1.6 - np.hypot((x - (503 if who != "isveig" else 519)) / 9., (y - 650) / 19.) * 1.6, 0, 1))[..., None], (226, 186, 178)); lay(layer(lambda ink: stroke(ink, [(516, 664), (516, 670), (514, 678)] if who != "isveig" else [(506, 664), (506, 670), (507, 680)], 4)) * .8, (150, 104, 100))
if who in ("red", "solenne", "celestia"): lay(layer(lambda ink: stroke(ink, [(501, 660), (511, 667), (521, 660)], 6)) * .75, (196, 128, 118))          # Lin, Solenne and Celestia: only a small mark for the nose (owner's drawing, 30 December 2026)
lay(layer(lambda ink: stroke(ink, [(494, 806), (511, 810), (528, 806)], 5)) * .8, (226, 178, 168))      # only a breath of shade under the lip
# the chin's shade is thrown by the game itself (Toon.shader, Under); the bangs lie too close to the forehead for that, so theirs is painted, with a hard edge (soft, it showed as pink smudges)
if who == "red":          # the whole forehead down to just above the brows, with a few points, warm and not pink; nothing of it comes near an eye. Only a band at the hairline left the skin bright in the small gaps between the tips of the new fringe: from the camera of the game it looked like a row of white beads (film of 1 January 2027)
    under_ = [(200, 474), (250, 452), (276, 476), (330, 446), (360, 470), (415, 444), (442, 470), (490, 452), (511, 472), (560, 450), (586, 470), (640, 446), (668, 470), (715, 448), (746, 476), (775, 452), (824, 474), (824, 330), (660, 150), (511, 60), (360, 150), (200, 330)]
    lay(layer(lambda ink: ink.polygon([(x * k * R, y * k * R) for x, y in under_], 255)), (226, 184, 166))
if who == "amarante":          # under the fringe the shade reaches down to the brows; over the open forehead at her left it only follows the hair line (sheet)
    under_ = [(200, 474), (250, 452), (276, 476), (330, 446), (360, 470), (415, 444), (442, 470), (490, 452), (511, 472), (560, 440), (590, 400), (640, 330), (700, 330), (770, 380), (824, 440), (824, 330), (660, 150), (511, 60), (360, 150), (200, 330)]
    lay(layer(lambda ink: ink.polygon([(x * k * R, y * k * R) for x, y in under_], 255)), (226, 184, 166))
if who == "suyin":          # a mole under her left eye, a smaller mark above it and a breath of red at the eyes; her open forehead is at her right, over her left eye lies the shade of the fringe (sheet)
    x, y = np.meshgrid(np.arange(w * R) / R, np.arange(h * R) / R)
    for cx in (322, 702): lay((.16 * np.exp(-(((x - cx) / 62.) ** 2 + ((y - 628) / 30.) ** 2)))[..., None], (236, 138, 132))
    for cx, s in ((350, 1), (674, -1)): u = (x - cx) * s; lay(np.clip(.95 * np.exp(-(((u + 52) / 25.) ** 2 + ((y - 560) / 20.) ** 2)) + .66 * np.exp(-((u / 56.) ** 2 + ((y - 519) / 10.) ** 2)) + .60 * np.exp(-(((u + 18) / 38.) ** 2 + ((y - 591) / 8.) ** 2)), 0, .85)[..., None], (200, 66, 66))          # the red at her lids, strongest at the outer corners
    for cx, cy, r in ((654, 649, 5.2), (680, 616, 3.6)): lay(np.clip(r + .7 - np.hypot(x - cx, y - cy), 0, 1)[..., None], (74, 44, 46))
    under_ = [(330, 330), (400, 380), (450, 430), (490, 462), (511, 450), (560, 458), (600, 476), (650, 462), (700, 484), (770, 470), (824, 484), (824, 330), (660, 150), (511, 60), (420, 150)]
    lay(layer(lambda ink: ink.polygon([(x * k * R, y * k * R) for x, y in under_], 255)), (226, 184, 166))
Image.fromarray(p).save(out)
