"""celeste_staff.py: on Celestia's card, paints the staff with the measures of her battle model (Tools/celeste_parts.py, "staff"; owner, 29 December 2026: "staff need fix to match model"),
then takes the halo from behind her and makes it the head of the staff (the same day: "move the halo b2 her into the staff. she is a human after all").
`celeste_staff.py faces` takes the halo out of her small faces too (run once; then Tools/cards.py cuts fight.png from the new card). Usage: celeste_staff.py <card with the old staff, 1336 x 1872> <out.png>"""
import sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

SHAFT = lambda y: 1191 + (y - 309) * .0515                                  # middle of the drawn shaft
INK = (70, 42, 38)
HALO, HALO_D, HALO_L = (240, 212, 142), (196, 152, 84), (255, 244, 208)
BRONZE, BRONZE_D, BRONZE_L = (176, 131, 90), (125, 87, 60), (214, 172, 124)
WOOD, WOOD_D, WOOD_L = (91, 74, 69), (59, 47, 47), (120, 100, 92)
CRYSTAL, CRYSTAL_D, CRYSTAL_L = (255, 246, 218), (239, 213, 154), (255, 255, 250)
K = 4                                                                        # drawn four times as large, then reduced

HALO_LINES = [
    [(612, 37), (560, 55), (505, 80), (450, 110), (400, 145), (350, 190), (300, 250), (260, 310), (228, 375), (207, 440), (193, 500), (184, 560), (184, 620), (188, 665), (196, 690)],
    [(1048, 25), (1090, 50), (1150, 100), (1200, 150), (1250, 220), (1285, 290), (1310, 370), (1322, 450), (1320, 540), (1308, 620), (1292, 672), (1265, 722), (1232, 790), (1200, 842), (1178, 860)],
    [(437, 682), (428, 630), (428, 590), (436, 540), (452, 498), (478, 440), (512, 388), (558, 336), (620, 296), (700, 266), (790, 255), (850, 258), (920, 275), (990, 306), (1042, 352), (1080, 410), (1105, 465), (1118, 520), (1119, 580), (1114, 612)],
    [(1101, 630), (1094, 662)],
    [(185, 495), (245, 482)], [(545, 72), (500, 115)], [(1085, 62), (1135, 85)]]
HALO_SPIKES = [
    [(815, 22), (842, 240), (878, 264), (758, 264), (790, 232)],
    [(503, 202), (560, 275), (592, 310), (545, 348), (538, 275)],
    [(1060, 220), (1045, 285), (1035, 340), (980, 300), (1012, 268)],
    [(370, 497), (430, 492), (465, 475), (462, 535), (420, 540)],
    [(1142, 548), (1105, 515), (1090, 505), (1090, 600), (1112, 578)]]

# 0. the halo behind her goes (owner, 29 December 2026: "maybe move the halo b2 her into the staff. she is a human after all")
def halo_mask(size=(1336, 1872)):
    """Its lines, traced on a twofold enlargement of the card from x = 270."""
    m = Image.new("L", size, 0); d = ImageDraw.Draw(m); at = lambda pts: [(270 + x / 2, y / 2) for x, y in pts]
    def stroke(pts, wide): d.line(at(pts), fill=255, width=wide, joint="curve"); [d.ellipse((x - wide / 2, y - wide / 2, x + wide / 2, y + wide / 2), fill=255) for x, y in (at(pts)[0], at(pts)[-1])]
    for line in HALO_LINES: stroke(line, 30 if len(line) > 2 or line[0] != (1101, 630) else 12)
    for spike in HALO_SPIKES: d.polygon(at(spike), fill=255); d.line(at(spike + spike[:1]), fill=255, width=12)
    d.polygon(at([(1172, 752), (1180, 705), (1215, 675), (1262, 662), (1272, 690), (1240, 700), (1215, 740)]), fill=0)      # the petal in front of the outer ring
    return m

def blur(x, r):
    for axis in (0, 1):
        for _ in range(3):
            pad = [(r + 1, r) if i == axis else (0, 0) for i in range(x.ndim)]; c = np.cumsum(np.pad(x, pad, "edge"), axis=axis)
            x = (np.take(c, range(2 * r + 1, c.shape[axis]), axis) - np.take(c, range(0, c.shape[axis] - 2 * r - 1), axis)) / (2 * r + 1)
    return x

def fill_sky(img, mask, row=290):
    """The masked sky from the sky beside it: hair, lilies and petals are left out of the mean."""
    near = np.array(mask.filter(ImageFilter.MaxFilter(3))) > 0
    r, g, b = img[..., 0], img[..., 1], img[..., 2]
    keep = (r - b > 105) | (np.minimum(np.minimum(r, g), b) > 244)          # hair and the white of the lilies, where the lines run behind them
    keep = np.array(Image.fromarray((keep * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(5))) > 0
    keep[:row] = False; near &= ~keep
    sky = ~(np.array(mask.filter(ImageFilter.MaxFilter(7))) > 0) & (r > 190) & (g > 180) & (b > 165) & (r - b < 75) & (r - b > -35) & (r + g + b < 705)
    fill = np.zeros_like(img); have = np.zeros(r.shape, bool)
    for q in (9, 22, 55):
        w = blur(sky.astype(float), q); f = blur(img * sky[..., None], q) / np.maximum(w, 1e-6)[..., None]
        new = ~have & (w > .06); fill[new] = f[new]; have |= new
    out = img.copy(); hit = near & have
    soft = blur(hit.astype(float), 1)[..., None]
    return np.where(have[..., None], img * (1 - soft) + fill * soft, out)

if sys.argv[1] == "faces":
    # Her small faces are one crop of the same drawing: from (404.5, 189) on the card, 0.514 card pixels to one of 1024.
    X0, Y0, STEP = 404.5, 189, .514
    ROOT = __file__.replace("\\", "/").rsplit("/Design/", 1)[0]
    face_mask = halo_mask().resize((1024, 1024), Image.BILINEAR, box=(X0, Y0, X0 + 1024 * STEP, Y0 + 1024 * STEP)).point(lambda v: 255 * (v > 100))
    def clean(im):
        big = np.array(im.convert("RGB").resize((1024, 1024), Image.LANCZOS)).astype(float)
        done = Image.fromarray(fill_sky(big, face_mask, int((290 - Y0) / STEP)).clip(0, 255).astype(np.uint8))
        changed = face_mask.filter(ImageFilter.MaxFilter(9)).resize(im.size, Image.BILINEAR)
        return Image.composite(done.resize(im.size, Image.LANCZOS), im.convert("RGB"), changed)          # the rest of the picture keeps its own pixels
    for f in [f"Assets/UI/Resources/Cards/celeste/face-{m}.png" for m in ("calm", "glad", "soft", "worried")] + [f"Design/cards/faces/celeste-{i}.png" for i in (1, 2, 3)]:
        clean(Image.open(f"{ROOT}/{f}")).save(f"{ROOT}/{f}")
    sheet = Image.open(f"{ROOT}/Assets/UI/Resources/Cards/celeste/faces.png").convert("RGB"); h = sheet.height
    for i in range(sheet.width // h): sheet.paste(clean(sheet.crop((i * h, 0, (i + 1) * h, h))), (i * h, 0))
    sheet.save(f"{ROOT}/Assets/UI/Resources/Cards/celeste/faces.png")
    sys.exit()

src = np.array(Image.open(sys.argv[1]).convert("RGB")).astype(float); H, W, _ = src.shape
src = fill_sky(src, halo_mask((W, H)))
a = src.copy()

# 1. the old head goes: each row is filled from the plain sky left and right of it
x0, x1 = 1082, 1318
head = Image.new("L", (W, H), 0); d = ImageDraw.Draw(head)
d.ellipse((1090, 62, 1297, 250), fill=255); d.polygon([(1150, 215), (1232, 215), (1212, 318), (1170, 318)], fill=255)
m = np.array(head) > 0
left = src[:, x0 - 6:x0].mean(1); right = src[:, x1:x1 + 6].mean(1)
t = ((np.arange(W) - x0) / (x1 - x0)).clip(0, 1)
fill = left[:, None] * (1 - t)[None, :, None] + right[:, None] * t[None, :, None]
a[m] = fill[m]

# 2. the shaft: the navy becomes the model's wood, its light and shade kept
yy, xx = np.mgrid[0:H, 0:W]
r, g, b = src[..., 0], src[..., 1], src[..., 2]
lum = .3 * r + .59 * g + .11 * b
off = np.abs(xx - SHAFT(yy))
navy = (yy > 300) & (b - r > 9) & (((off < 17) & (lum < 112)) | ((off < 10) & (lum < 175)))      # the second: the blue light along the shaft
s = ((lum - 30) / 60).clip(0, 1)[..., None]
wood = np.array(WOOD_D) * (1 - s) + np.array(WOOD_L) * s
a[navy] = wood[navy]

# 3. the new head, measured off the model: metres above the foot of the staff
base = Image.fromarray(a.clip(0, 255).astype(np.uint8)).convert("RGBA")
layer = Image.new("RGBA", (W * K, H * K), (0, 0, 0, 0)); d = ImageDraw.Draw(layer)
PX = 600.0; TOP = 1.674; CY = 158; CX = SHAFT(CY)
def P(h, side=0.0):                       # a point h metres above the foot, side metres beside the axis
    y = CY - (h - TOP) * PX
    return ((SHAFT(y) + side * PX) * K, y * K)
def poly(points, colour, line=2.6):
    d.polygon(points, fill=colour); d.line(points + points[:2], fill=INK, width=int(line * K), joint="curve")
def turned(profile, colour, dark, light):
    """A turned part: (height, radius) pairs, shaded on the right, lit on the left."""
    poly([P(h, -q) for h, q in profile] + [P(h, q) for h, q in reversed(profile)], colour)
    d.polygon([P(h, q * .25) for h, q in profile] + [P(h, q * .82) for h, q in reversed(profile)], fill=dark)
    d.polygon([P(h, -q * .72) for h, q in profile] + [P(h, -q * .42) for h, q in reversed(profile)], fill=light)

# the wooden shaft up to the socket, over what was the old gold collar
turned([(1.405 - .02, .0165), (1.46, .0165)], WOOD, WOOD_D, WOOD_L)
turned([(1.334, .0215), (1.352, .0215)], BRONZE, BRONZE_D, BRONZE_L)
turned([(1.350, .0170), (1.420, .0170), (1.428, .0260), (1.442, .0220), (1.456, .0160)], BRONZE, BRONZE_D, BRONZE_L)

# the head is the halo that stood behind her: its ring with thorns, its two open arcs, in its gold
G, HY = 1.28, 196                        # the head's size over the first drawing of it (owner: "staff head can be bigger") and the height of its middle
cx, cy = SHAFT(HY) * K, HY * K
def at(r, deg): t = math.radians(deg + 3); return (cx + r * G * K * math.cos(t), cy + r * G * K * math.sin(t))
def thorn(deg, r0, r1, half):
    pts = [at(r0, deg - half), at(r1, deg), at(r0, deg + half)]; poly(pts, HALO, 2.2); d.polygon([pts[1], pts[2], at(r0, deg)], fill=HALO_D); d.line(pts, fill=INK, width=int(2.2 * K), joint="curve")
def arc(r, a0, a1, wide):
    n = 40; ang = [a0 + (a1 - a0) * i / n for i in range(n + 1)]; w = [wide * (.15 + .85 * math.sin(math.pi * (.08 + .84 * i / n))) for i in range(n + 1)]
    out = [at(r + w[i] / 2, ang[i]) for i in range(n + 1)]; inn = [at(r - w[i] / 2, ang[i]) for i in range(n + 1)]
    poly(out + inn[::-1], HALO, 2.2); d.line(inn, fill=HALO_D, width=int(2.4 * K))
arc(112, 118, 248, 11); arc(112, 292, 422, 11)
thorn(-90, 76, 142, 7); thorn(-135, 76, 108, 7); thorn(-45, 76, 108, 7); thorn(180, 76, 101, 7); thorn(0, 76, 101, 7)
for deg in (150, 30): thorn(deg, 76, 96, 6)
for deg in (123, 57): d.line([at(76, deg + (12 if deg > 90 else -12)), at(108, deg)], fill=INK, width=int(8 * K)); d.line([at(76, deg + (12 if deg > 90 else -12)), at(108, deg)], fill=HALO, width=int(4.4 * K))

def circle(q): return (cx - q * K, cy - q * K, cx + q * K, cy + q * K)
R, T = 72 * G, 8 * G
ring = Image.new("L", layer.size, 0); rd = ImageDraw.Draw(ring)
rd.ellipse(circle(R + T), fill=255); rd.ellipse(circle(R - T), fill=0)
layer.paste(Image.new("RGBA", layer.size, HALO + (255,)), (0, 0), ring)
d.arc(circle(R + T * .7), -20, 130, fill=HALO_D, width=int(T * .7 * K)); d.arc(circle(R - T * .1), 150, 300, fill=HALO_D, width=int(T * .6 * K))
d.arc(circle(R + T * .6), 175, 285, fill=HALO_L, width=int(T * .7 * K)); d.arc(circle(R - T * .15), 5, 100, fill=HALO_L, width=int(T * .55 * K))
for q in (R + T, R - T): d.ellipse(circle(q + 1.1), outline=INK, width=int(2.4 * K))

def Q(h, side=0.0): return (cx + side * PX * G * K + h * PX * G * slope_ * K, cy - h * PX * G * K)
slope_ = -.0515
# the crystal floating in it: six sides, pointed above and below
top, bottom = Q(.091), Q(-.091)
ul, ur = Q(.039, -.039), Q(.039, .039)
ll, lr = Q(-.042, -.039), Q(-.042, .039)
um, lm = Q(.030, -.004), Q(-.030, -.004)
poly([top, ur, lr, bottom, ll, ul], CRYSTAL)
d.polygon([top, ur, lr, bottom, lm, um], fill=CRYSTAL_D)
d.polygon([top, um, lm, bottom, ll, ul], fill=CRYSTAL)
d.polygon([top, um, ul], fill=CRYSTAL_L)
for line in ([top, um, lm, bottom], [ul, um, ur], [ll, lm, lr]): d.line(line, fill=(190, 156, 110), width=int(1.6 * K), joint="curve")
d.line([top, ur, lr, bottom, ll, ul, top, ur], fill=INK, width=int(2.4 * K), joint="curve")

base.alpha_composite(layer.resize((W, H), Image.LANCZOS))
base.convert("RGB").save(sys.argv[2])
