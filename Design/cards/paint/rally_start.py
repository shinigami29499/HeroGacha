"""The square of the angel's rallying spear skill (owner: "dash to allies with lowest hp and in combat, buff defense + barrier for all in area then taunt all enemy in area"):
a rough start picture, a winged shield with her spear planted behind it inside a dome of light, in the violet and white of Evamor's other squares. No bodies, no feet.
Writes cards-xl/start/rally.png; paint_over.py draws it properly."""
import math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
S = 1024
y, x = np.mgrid[0:S, 0:S]; t = (np.hypot(x - 512, y - 540) / 700).clip(0, 1)[..., None]
im = Image.fromarray((np.array((110, 98, 150)) * (1 - t) + np.array((20, 17, 30)) * t).astype(np.uint8))
def shine(draw, wide):
    g = Image.new("L", (S, S), 0); draw(ImageDraw.Draw(g)); im.paste((228, 220, 255), (0, 0), g.filter(ImageFilter.GaussianBlur(wide)))
shine(lambda d: d.ellipse((262, 280, 762, 780), fill=150), 70)
shine(lambda d: (d.arc((90, 130, 934, 1010), 180, 360, fill=255, width=26), d.ellipse((90, 700, 934, 920), outline=255, width=22)), 6)
d = ImageDraw.Draw(im); INK, WHITE, SHADE = (38, 34, 58), (246, 245, 255), (186, 180, 220)
d.line([(250, 960), (760, 110)], fill=INK, width=40); d.line([(250, 960), (760, 110)], fill=SHADE, width=24)          # the spear
tip = [(880, 30), (808, 150), (760, 130), (740, 90)]; d.polygon(tip, fill=WHITE); d.line(tip + tip[:1], fill=INK, width=7)
for side in (-1, 1):                                                                                                  # the wings of the shield
    for i, (dx, dy, lift) in enumerate([(360, -200, 0), (350, -70, 1), (300, 40, 2), (240, 130, 3)]):
        f = [(512 + side * 120, 400 + i * 62), (512 + side * dx, 400 + dy + i * 20), (512 + side * (dx - 90), 440 + dy + 90 + i * 26), (512 + side * 130, 470 + i * 62)]
        d.polygon(f, fill=WHITE if i % 2 == 0 else SHADE); d.line(f + f[:1], fill=INK, width=6)
shield = [(512, 250), (690, 330), (668, 600), (512, 790), (356, 600), (334, 330)]
d.polygon(shield, fill=WHITE); d.line(shield + shield[:1], fill=INK, width=12)
inner = [(512, 310), (636, 366), (620, 576), (512, 712), (404, 576), (388, 366)]; d.polygon(inner, fill=SHADE); d.line(inner + inner[:1], fill=INK, width=6)
d.polygon([(512, 390), (560, 500), (512, 620), (464, 500)], fill=WHITE, outline=INK)
im.save("D:/AnimeArt/HeroGacha/cards-xl/start/rally.png"); print("rally")
