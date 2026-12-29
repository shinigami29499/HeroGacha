"""celeste_staff.py: on Celestia's card, paints the staff with the measures of her battle model (Tools/celeste_parts.py, "staff"; owner, 29 December 2026: "staff need fix to match model"),
then takes the halo from behind her and makes it the head of the staff (the same day: "move the halo b2 her into the staff. she is a human after all").
`celeste_staff.py faces` takes the halo out of her small faces too (run once; then Tools/cards.py cuts fight.png from the new card). Usage: celeste_staff.py <card with the old staff, 1336 x 1872> <out.png>"""
import sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageOps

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
orig = src.copy()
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

# 3. the new head, made of the card's own painting (owner: "staff head can be bigger and better. current art not match the res of the image"):
# the halo that stood behind her, the crystal and the gold collar of the old staff. Nothing is drawn with flat shapes.
def cut(mask, box, behind=None):
    """A painted piece of the old card without its sky: (RGBA picture of the box)."""
    pic, sky = (np.array(Image.fromarray(x.clip(0, 255).astype(np.uint8)).crop(box)).astype(float) for x in (orig, src if behind is None else behind)); m = np.array(mask.crop(box)) > 0
    paint = Image.fromarray(((np.abs(pic - sky).sum(2) > 16) & m).astype(np.uint8) * 255)
    paint = paint.filter(ImageFilter.MaxFilter(5)).filter(ImageFilter.MinFilter(5))          # the pale middle of a band belongs to it
    ground = ImageOps.expand(paint, 1, 0); ImageDraw.floodfill(ground, (0, 0), 128)
    solid = (np.array(ground)[1:-1, 1:-1] != 128) & m
    alpha = blur(solid.astype(float), 1) * np.clip(solid * 1.0 + .0, 0, 1)
    return Image.fromarray(np.dstack([pic, alpha * 255]).clip(0, 255).astype(np.uint8), "RGBA")

def masked(lines, spikes, wide):
    m = Image.new("L", (W, H), 0); d = ImageDraw.Draw(m); at = lambda pts: [(270 + x / 2, y / 2) for x, y in pts]
    for line in lines: d.line(at(line), fill=255, width=wide, joint="curve")
    for spike in spikes: d.polygon(at(spike), fill=255); d.line(at(spike + spike[:1]), fill=255, width=10)
    return m

HX, HY0 = 662, 301                                   # the middle of the halo on the card
def part(mask, mirror):
    """The painted part around the middle of the halo, on a square; mirror: the upper half again below, since her hair hid the lower one."""
    box = (HX - 320, HY0 - 320, HX + 320, HY0 + 320); piece = cut(mask, box)
    if mirror:
        top = piece.crop((0, 0, 640, 322)); whole = Image.new("RGBA", (640, 640)); whole.alpha_composite(top.transpose(Image.FLIP_TOP_BOTTOM), (0, 318)); whole.alpha_composite(top, (0, 0)); piece = whole
    return piece

inner = part(masked([HALO_LINES[2]], HALO_SPIKES[:3], 30), False)
# her hair hid the lower part of the ring: its upper third, with the three thorns, three times round
third = Image.new("L", inner.size, 0); ImageDraw.Draw(third).pieslice((-200, -200, 840, 840), 208.5, 331.5, fill=255)
third = Image.composite(inner, Image.new("RGBA", inner.size), third); inner = Image.new("RGBA", third.size)
for turn in (0, 120, 240): inner.alpha_composite(third.rotate(turn, Image.BICUBIC, center=(320, 320)))
# where two thirds meet, a clean length of the band lies over the joint
def wedge(a0, a1, r0=150, r1=200):
    m = Image.new("L", inner.size, 0); d = ImageDraw.Draw(m); d.pieslice((320 - r1, 320 - r1, 320 + r1, 320 + r1), a0, a1, fill=255); d.ellipse((320 - r0, 320 - r0, 320 + r0, 320 + r0), fill=0); return m
clean = Image.composite(third, Image.new("RGBA", third.size), wedge(281, 295))               # plain band right of nothing but the top thorn
for joint in (330, 90, 210):
    patch = clean.rotate(-(joint - 288), Image.BICUBIC, center=(320, 320)); inner.paste((0, 0, 0, 0), mask=wedge(joint - 5, joint + 5)); inner.alpha_composite(patch)
outer = part(masked([[q for q in HALO_LINES[0] if q[1] <= 600], [q for q in HALO_LINES[1] if q[1] <= 600], HALO_LINES[4], HALO_LINES[5]], [], 34), False)

def place(layer, piece, scale, middle, turn=-3.0):
    w, h = round(piece.width * scale), round(piece.height * scale)
    small = piece.convert("RGBa").resize((w, h), Image.LANCZOS).rotate(turn, Image.BICUBIC).convert("RGBA")
    layer.alpha_composite(small, (round(middle[0] - w / 2), round(middle[1] - h / 2)))

stub = np.zeros((H, W), bool); stub[298:326, 1168:1222] = True
for y in range(298, 326):
    l, r = a[y, 1150:1162].mean(0), a[y, 1230:1242].mean(0); w = np.linspace(0, 1, 54)[:, None]; a[y, 1168:1222] = l * (1 - w) + r * w
base = Image.fromarray(a.clip(0, 255).astype(np.uint8)).convert("RGBA")
layer = Image.new("RGBA", (W, H), (0, 0, 0, 0))
HEAD = 214; middle = (SHAFT(HEAD), HEAD)

# the gold collar of the old staff, now under the ring
collar_mask = Image.new("L", (W, H), 0); ImageDraw.Draw(collar_mask).polygon([(1178, 219), (1190, 210), (1204, 218), (1210, 255), (1217, 292), (1214, 307), (1178, 309), (1172, 292), (1176, 255), (1167, 236)], fill=255)
bare = src.copy()                                        # that sky: each row from the sky left and right of the old staff
for y in range(196, 336):
    l, r = src[y, 1140:1150].mean(0), src[y, 1246:1256].mean(0); w = np.linspace(0, 1, 90)[:, None]; bare[y, 1150:1240] = l * (1 - w) + r * w
collar = cut(collar_mask, (1150, 200, 1240, 330), bare)
collar = collar.resize((round(90 * 1.18), round(130 * 1.18)), Image.LANCZOS)

place(layer, outer, .525, middle)
place(layer, inner, .645, middle)
# thin lines of pale gold were lost on the pale sky at the size of a card: a deeper gold, and a dark line round it
arr = np.array(layer).astype(float); arr[..., :3] = (arr[..., :3] * (1.0, .92, .72)).clip(0, 255); layer = Image.fromarray(arr.astype(np.uint8), "RGBA")
rim = Image.new("RGBA", layer.size, (112, 74, 44, 0)); rim.putalpha(layer.getchannel("A").filter(ImageFilter.MaxFilter(7))); rim.alpha_composite(layer); layer = rim
layer.alpha_composite(collar, (round(SHAFT(385) - collar.width / 2 - 1), 385 - collar.height // 2 - 8))

# the crystal of the old staff, in the pale gold of the model's
gem_mask = Image.new("L", (W, H), 0); ImageDraw.Draw(gem_mask).polygon([(1186, 96), (1215, 147), (1192, 207), (1157, 154)], fill=255)
g = orig[88:216, 1150:1222].copy(); lum = (.3 * g[..., 0] + .59 * g[..., 1] + .11 * g[..., 2])
t = ((lum - 70) / 170).clip(0, 1)[..., None]
warm = np.where(t < .5, np.array((150, 108, 62)) * (1 - 2 * t) + np.array((242, 206, 128)) * 2 * t, np.array((242, 206, 128)) * (2 - 2 * t) + np.array((255, 253, 236)) * (2 * t - 1))
blue = (g[..., 2] - g[..., 0] > 25)[..., None]
gem = Image.fromarray(np.dstack([np.where(blue, warm, g), blur((np.array(gem_mask.crop((1150, 88, 1222, 216))) > 0).astype(float), 1) * 255]).clip(0, 255).astype(np.uint8), "RGBA")
gem = gem.resize((round(72 * 1.3), round(128 * 1.3)), Image.LANCZOS)
layer.alpha_composite(gem, (round(middle[0] - gem.width / 2), round(middle[1] - gem.height / 2)))

base.alpha_composite(layer)
base.convert("RGB").save(sys.argv[2])
