"""Evamor's card: the chosen draft (ev4-a-crouch, seed 24: the assassin low in front, her spirit sister forming behind) with the missing things put in roughly:
Mor's bow of black smoke and arrow of light, her white half mask, white ribbons; Eva's swords as white light. Writes cards-xl/start/ev4-start.png."""
import math
from PIL import Image, ImageDraw
X = "D:/AnimeArt/HeroGacha/cards-xl/"
im = Image.open(X + "out/ev4-a-crouch-s50-24-draft.png").convert("RGB"); d = ImageDraw.Draw(im)
INK, WHITE, SHADE, BLACK, VIOLET = (58, 58, 72), (246, 246, 250), (196, 202, 218), (34, 34, 44), (158, 112, 214)

def curve(pts, n=24):
    """A smooth line through the points (Catmull-Rom)."""
    p = [pts[0]] + pts + [pts[-1]]; out = []
    for i in range(1, len(p) - 2):
        for k in range(n):
            t = k / n
            out.append(tuple(.5 * (2 * p[i][a] + (p[i+1][a] - p[i-1][a]) * t + (2*p[i-1][a] - 5*p[i][a] + 4*p[i+1][a] - p[i+2][a]) * t*t + (3*p[i][a] - p[i-1][a] - 3*p[i+1][a] + p[i+2][a]) * t**3) for a in (0, 1)))
    return out + [pts[-1]]

def band(pts, wide, colour, edge=INK, taper=True):
    line = curve(pts); left, right = [], []
    for i, (x, y) in enumerate(line):
        a, b = line[max(0, i-1)], line[min(len(line)-1, i+1)]; dx, dy = b[0]-a[0], b[1]-a[1]; L = math.hypot(dx, dy) or 1
        w = wide / 2 * (1 - .65 * (i / len(line)) if taper else 1)
        left.append((x - dy/L*w, y + dx/L*w)); right.append((x + dy/L*w, y - dx/L*w))
    d.polygon(left + right[::-1], fill=colour); d.line(left, fill=edge, width=2); d.line(right, fill=edge, width=2)

sky = im.getpixel((60, 90))
for x, y, rx, ry in [(282, 232, 62, 78), (208, 325, 50, 62), (575, 315, 50, 52)]:          # the skull-like faces go
    d.ellipse((x-rx, y-ry, x+rx, y+ry), fill=(236, 240, 246))
# the bow of black smoke in her outstretched hand, drawn back to her shoulder, an arrow of white light; it stays clear of both faces
band([(530, 370), (600, 420), (612, 490), (562, 545)], 22, BLACK, BLACK, False)
band([(562, 545), (598, 600), (586, 650), (525, 690)], 22, BLACK, BLACK, False)
band([(596, 425), (660, 400), (668, 340)], 11, BLACK, BLACK); band([(592, 640), (660, 650), (690, 610)], 11, BLACK, BLACK)
d.line([(530, 370), (355, 545), (525, 690)], fill=BLACK, width=3)
d.line([(355, 545), (660, 545)], fill=(255, 255, 255), width=9); d.polygon([(655, 528), (705, 545), (655, 562)], fill=(255, 255, 255), outline=(120, 160, 214))
# white ribbons in her hair
band([(400, 318), (480, 270), (540, 200), (640, 190), (720, 130)], 20, WHITE)
band([(320, 320), (240, 300), (170, 360), (90, 350), (20, 410)], 20, WHITE)
band([(400, 340), (470, 390), (500, 470), (590, 490), (700, 450)], 16, WHITE)
for x, y in [(400, 318), (318, 322)]:
    d.polygon([(x, y), (x-36, y-26), (x-32, y+14)], fill=WHITE, outline=INK); d.polygon([(x, y), (x+32, y-30), (x+36, y+10)], fill=WHITE, outline=INK)
# the half mask over one side of her face
mask = curve([(368, 362), (396, 352), (420, 366), (420, 396), (410, 420), (394, 440), (378, 424), (366, 398), (368, 362)], 10)
d.polygon(mask, fill=WHITE); d.line(mask, fill=INK, width=3)
d.polygon(curve([(378, 388), (394, 378), (412, 386), (398, 396), (378, 388)], 8), fill=BLACK); d.ellipse((390, 380, 402, 392), fill=VIOLET)
band([(384, 360), (396, 372), (392, 374)], 6, BLACK, BLACK)
# Eva's swords: white light
for a, b in [((115, 1062), (818, 768)), ((765, 1148), (560, 1010))]:
    d.line([a, b], fill=(150, 190, 244), width=13); d.line([a, b], fill=(255, 255, 255), width=7)
im.save(X + "start/ev4-start.png"); print("ev4-start")
