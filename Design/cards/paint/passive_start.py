"""The one icon of every class passive (owner: "all class passive share same icon for all character"): a rough start picture, a cut gem in a ring of light,
silver on dark slate, no hero's colour. It stays inside the circle the screen cuts it to. Writes cards-xl/start/passive.png; paint_over.py draws it properly."""
import math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
S, C = 1024, 512
y, x = np.mgrid[0:S, 0:S]; r = np.hypot(x - C, y - C)
t = (r / 640).clip(0, 1)[..., None]
im = Image.fromarray((np.array((92, 96, 116)) * (1 - t) + np.array((18, 19, 28)) * t).astype(np.uint8))
glow = Image.new("L", (S, S), 0); ImageDraw.Draw(glow).ellipse((262, 262, 762, 762), fill=120)
im.paste((226, 230, 244), (0, 0), glow.filter(ImageFilter.GaussianBlur(90)))
d = ImageDraw.Draw(im); INK, SILVER, PALE = (40, 42, 56), (198, 204, 222), (248, 249, 255)

def star(points, long, short, wide, colour):
    pts = []
    for i in range(points * 2):
        a = math.pi * i / points - math.pi / 2; R = (long if i % (4 if points == 8 else 2) == 0 else short) if i % 2 == 0 else wide
        pts.append((C + R * math.cos(a), C + R * math.sin(a)))
    d.polygon(pts, fill=colour); d.line(pts + pts[:1], fill=INK, width=6)

d.ellipse((C - 300, C - 300, C + 300, C + 300), outline=INK, width=44); d.ellipse((C - 296, C - 296, C + 296, C + 296), outline=SILVER, width=30)
d.ellipse((C - 250, C - 250, C + 250, C + 250), outline=SILVER, width=8)
star(8, 410, 250, 80, SILVER)
gem = [(C, C - 190), (C + 135, C), (C, C + 190), (C - 135, C)]
d.polygon(gem, fill=PALE); d.line(gem + gem[:1], fill=INK, width=9)
d.polygon([(C, C - 190), (C, C + 190), (C - 135, C)], fill=(214, 220, 238)); d.line([(C, C - 190), (C, C + 190)], fill=INK, width=4); d.line([(C - 135, C), (C + 135, C)], fill=INK, width=4)
im.save("D:/AnimeArt/HeroGacha/cards-xl/start/passive.png"); print("passive")
