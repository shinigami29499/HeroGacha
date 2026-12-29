"""Evamor's redesigned card, step 2: the chosen draft (ev3-b-back, seed 7: the sisters back to back) with the missing things put in roughly, for the painter to draw properly.
Mor: a white half mask, white bands in her hair, the bow of black smoke in place of the sword. Eva: her two swords of light. Writes cards-xl/start/ev3-start.png."""
import math
from PIL import Image, ImageDraw
X = "D:/AnimeArt/HeroGacha/cards-xl/"
im = Image.open(X + "out/ev3-b-back-s50-7-draft.png").convert("RGB"); d = ImageDraw.Draw(im)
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

# the sword in Mor's hand goes: the sky and her dress take its place
sky = im.getpixel((20, 1180))
d.polygon([(0, 1045), (75, 1060), (165, 1085), (232, 1150), (215, 1215), (150, 1185), (60, 1300), (0, 1400)], fill=sky)
# the bow of black smoke in her hand
string = [(128, 560), (45, 1385)]; d.line(string, fill=BLACK, width=3)
band([(128, 560), (70, 640), (58, 790), (120, 930), (206, 1082)], 24, BLACK, BLACK, False)
band([(206, 1082), (190, 1170), (110, 1240), (50, 1310), (45, 1385)], 24, BLACK, BLACK, False)
band([(72, 700), (36, 760), (52, 850), (100, 900)], 12, BLACK, BLACK); band([(170, 1190), (100, 1200), (70, 1270)], 12, BLACK, BLACK)
# white bands in her hair
band([(318, 270), (230, 262), (140, 300), (70, 290), (10, 340)], 20, WHITE)
band([(250, 290), (170, 380), (150, 470), (70, 520), (14, 600)], 18, WHITE)
band([(368, 300), (385, 390), (340, 480), (240, 560), (170, 660), (90, 690)], 16, WHITE)
band([(232, 352), (190, 340), (150, 250), (90, 190), (30, 190)], 15, WHITE)
for knot in [(318, 272), (236, 340)]:
    x, y = knot
    d.polygon([(x, y), (x-34, y-24), (x-30, y+14)], fill=WHITE, outline=INK); d.polygon([(x, y), (x+30, y-28), (x+34, y+10)], fill=WHITE, outline=INK)
# the half mask over one side of her face
mask = curve([(238, 350), (275, 332), (306, 338), (314, 368), (306, 396), (318, 418), (292, 452), (262, 436), (240, 404), (238, 350)], 10)
d.polygon(mask, fill=WHITE); d.line(mask, fill=INK, width=3)
d.polygon(curve([(254, 392), (272, 380), (296, 384), (282, 398), (254, 392)], 8), fill=BLACK); d.ellipse((268, 382, 282, 396), fill=VIOLET)
band([(262, 346), (274, 358), (270, 372)], 6, BLACK, BLACK)
# Eva's two swords of white light
def sword(a, b, wide):
    (x0, y0), (x1, y1) = a, b; dx, dy = x1-x0, y1-y0; L = math.hypot(dx, dy); nx, ny = -dy/L*wide/2, dx/L*wide/2; m = (x0 + dx*.86, y0 + dy*.86)
    d.polygon([(x0+nx, y0+ny), (m[0]+nx, m[1]+ny), b, (m[0]-nx, m[1]-ny), (x0-nx, y0-ny)], fill=(236, 244, 255), outline=(120, 160, 214))
    d.line([a, (x0+dx*.95, y0+dy*.95)], fill=(150, 196, 250), width=4)
sword((688, 512), (806, 46), 30)
sword((662, 742), (818, 1402), 30)
d.ellipse((664, 480, 724, 540), fill=BLACK)          # her fist closed round the first
im.save(X + "start/ev3-start.png"); print("ev3-start")
