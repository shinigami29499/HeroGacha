"""celeste_staff.py: paints the staff of Celestia's battle model (Tools/celeste_parts.py, "staff") over the staff on her card. Owner, 29 December 2026: "staff need fix to match model".
Only the staff changes. Usage: celeste_staff.py <card with the old staff, 1336 x 1872> <out.png>"""
import sys, math
import numpy as np
from PIL import Image, ImageDraw

SHAFT = lambda y: 1191 + (y - 309) * .0515                                  # middle of the drawn shaft
INK = (70, 42, 38)
BRONZE, BRONZE_D, BRONZE_L = (176, 131, 90), (125, 87, 60), (214, 172, 124)
WOOD, WOOD_D, WOOD_L = (91, 74, 69), (59, 47, 47), (120, 100, 92)
CRYSTAL, CRYSTAL_D, CRYSTAL_L = (255, 246, 218), (239, 213, 154), (255, 255, 250)
K = 4                                                                        # drawn four times as large, then reduced

src = np.array(Image.open(sys.argv[1]).convert("RGB")).astype(float); H, W, _ = src.shape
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
turned([(1.350, .0170), (1.475, .0170), (1.481, .0250), (1.501, .0210), (1.518, .0145)], BRONZE, BRONZE_D, BRONZE_L)

# the ring: a full round band of bronze
R, T = .155 * PX, .0175 * PX
cx, cy = CX * K, CY * K
def circle(q): return (cx - q * K, cy - q * K, cx + q * K, cy + q * K)
ring = Image.new("L", layer.size, 0); rd = ImageDraw.Draw(ring)
rd.ellipse(circle(R + T), fill=255); rd.ellipse(circle(R - T), fill=0)
layer.paste(Image.new("RGBA", layer.size, BRONZE + (255,)), (0, 0), ring)
d.arc(circle(R + T * .62), -20, 130, fill=BRONZE_D, width=int(T * .75 * K))
d.arc(circle(R - T * .15), 150, 300, fill=BRONZE_D, width=int(T * .55 * K))
d.arc(circle(R + T * .55), 175, 285, fill=BRONZE_L, width=int(T * .6 * K))
d.arc(circle(R - T * .2), 5, 100, fill=BRONZE_L, width=int(T * .45 * K))
for q in (R + T, R - T): d.ellipse(circle(q + 1.2), outline=INK, width=int(2.6 * K))

# the crystal floating in it: six sides, pointed above and below
top, bottom = P(TOP + .091), P(TOP - .091)
ul, ur = P(TOP + .039, -.039), P(TOP + .039, .039)
ll, lr = P(TOP - .042, -.039), P(TOP - .042, .039)
um, lm = P(TOP + .030, -.004), P(TOP - .030, -.004)
poly([top, ur, lr, bottom, ll, ul], CRYSTAL)
d.polygon([top, ur, lr, bottom, lm, um], fill=CRYSTAL_D)
d.polygon([top, um, lm, bottom, ll, ul], fill=CRYSTAL)
d.polygon([top, um, ul], fill=CRYSTAL_L)
for line in ([top, um, lm, bottom], [ul, um, ur], [ll, lm, lr]): d.line(line, fill=(190, 156, 110), width=int(1.6 * K), joint="curve")
d.line([top, ur, lr, bottom, ll, ul, top, ur], fill=INK, width=int(2.4 * K), joint="curve")

base.alpha_composite(layer.resize((W, H), Image.LANCZOS))
base.convert("RGB").save(sys.argv[2])
