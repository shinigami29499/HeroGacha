"""Celestia in much less loose cloth (owner: "too much cloth affect physic"): a close white dress to just above the knee, fitted sleeves, no hanging ends,
over-knee stockings. Roughly laid over her card for paint_over.py to draw properly. Writes cards-xl/start/celeste-short.png (832 x 1168).
`celeste_short.py back <painted.png> <out.png>` puts her own face, the rose and the staff's head from the card back on the painted picture, at the card's size."""
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
CARD, X, W, H = "Assets/Art/celeste/card.png", "D:/AnimeArt/HeroGacha/cards-xl/", 832, 1168
full = Image.open(CARD).convert("RGB")
if sys.argv[1:2] == ["back"]:
    out = Image.open(sys.argv[2]).convert("RGB").resize(full.size, Image.LANCZOS); k = full.width / W
    keep = Image.new("L", full.size, 0); d = ImageDraw.Draw(keep)
    for box in [(322, 185, 500, 385), (625, 0, 832, 232)]: d.ellipse([v * k for v in box], fill=255)          # her face; the staff's head
    out.paste(full, (0, 0), keep.filter(ImageFilter.GaussianBlur(9))); out.save(sys.argv[3]); print(sys.argv[3]); raise SystemExit
im = full.resize((W, H), Image.LANCZOS)
old = np.array(im).astype(float)
col = old[:, 806:832].mean(1); ys = [20, 200, 380, 620, 800, 900, 1000, 1160]                      # the sky: a smooth fall of colour, taken at the right edge
sky = Image.fromarray(np.repeat(np.stack([np.interp(np.arange(H), ys, col[ys, c]) for c in range(3)], 1)[:, None], W, 1).astype(np.uint8))
def clear(points):
    m = Image.new("L", (W, H), 0); ImageDraw.Draw(m).polygon(points, fill=255); im.paste(sky, (0, 0), m)
clear([(0, 790), (150, 700), (258, 640), (300, 690), (300, 800), (362, 768), (330, 1168), (0, 1168)])                    # the left sleeve and the long skirt
clear([(540, 690), (600, 660), (690, 760), (742, 960), (770, 1168), (500, 1168), (540, 786)])    # the right sleeve and the skirt
clear([(290, 700), (352, 690), (360, 772), (290, 800)])
clear([(330, 1000), (600, 1000), (600, 1168), (330, 1168)])
d = ImageDraw.Draw(im); INK, WHITE, SHADE, NAVY, GOLD, SKIN = (52, 46, 62), (240, 238, 240), (170, 176, 198), (38, 50, 88), (204, 162, 90), (252, 226, 208)
def shape(points, fill): d.polygon(points, fill=fill); d.line(points + points[:1], fill=INK, width=3)
def arm(points, wide):
    d.line(points, fill=INK, width=wide + 6, joint="curve"); d.line(points, fill=WHITE, width=wide, joint="curve")
for leg in ([(392, 960), (384, 1168), (440, 1168), (446, 960)], [(462, 960), (468, 1168), (524, 1168), (516, 960)]):
    shape(leg, SKIN); shape([leg[0][:1] + (1040,), leg[1], leg[2], leg[3][:1] + (1040,)], WHITE); d.line([(leg[0][0], 1040), (leg[3][0], 1040)], fill=GOLD, width=8)
shape([(362, 770), (540, 770), (592, 1000), (318, 1000)], WHITE)                                  # the short skirt
for a, b in [((400, 790), (372, 995)), ((450, 790), (452, 998)), ((500, 790), (536, 995))]: d.line([a, b], fill=SHADE, width=10)
d.line([(322, 986), (590, 986)], fill=GOLD, width=8)
arm([(300, 500), (268, 650), (282, 712), (336, 636)], 46); arm([(572, 500), (634, 650), (680, 742), (740, 704)], 46)
for cuff in ([(308, 640), (352, 662)], [(712, 700), (726, 744)]): d.line(cuff, fill=NAVY, width=18); d.line(cuff, fill=GOLD, width=6)
shape([(356, 728), (540, 736), (536, 786), (352, 772)], NAVY); d.line([(356, 740), (538, 748)], fill=GOLD, width=5)          # the waist band, no tassels
flower = Image.new("L", (W, H), 0); ImageDraw.Draw(flower).ellipse((258, 508, 440, 645), fill=255); im.paste(full.resize((W, H), Image.LANCZOS), (0, 0), flower.filter(ImageFilter.GaussianBlur(3)))          # the flower in her hand stays
im.save(X + "start/celeste-short.png"); print("celeste-short")
