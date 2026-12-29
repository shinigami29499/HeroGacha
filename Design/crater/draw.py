# The two things the crater still lacks, painted over the fight lead's preview (design lead):
# the fire in the middle gets a drawn edge and hard steps, and the small debris become chipped stones instead of cubes.
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont

src = np.array(Image.open('mid.png').convert('RGB'))
INK, OUT, MID, CORE = (46, 16, 12), (214, 70, 28), (255, 124, 30), (255, 182, 54)
CUBES = ((533, 538, 46), (372, 652, 54), (688, 618, 92), (553, 718, 66), (690, 852, 100), (528, 902, 68), (1247, 638, 50))

# 1. take today's cubes out
hole = np.zeros(src.shape[:2], np.uint8)
for x, y, r in CUBES: cv2.circle(hole, (x, y), r, 255, -1)
base = cv2.inpaint(src, hole, 12, cv2.INPAINT_TELEA)

# 2. the fire: three flat steps, one drawn edge
hsv = cv2.cvtColor(base, cv2.COLOR_RGB2HSV)
def clean(m, k, least):
    m = cv2.GaussianBlur(m, (0, 0), k); m = (m > 127).astype(np.uint8) * 255
    n, lab, st, _ = cv2.connectedComponentsWithStats(m)
    for i in range(1, n):
        if st[i, cv2.CC_STAT_AREA] < least: m[lab == i] = 0
    return m
fire = ((base[..., 0] > 200) & (hsv[..., 1] > 140) & (base[..., 2] < 110)).astype(np.uint8) * 255
region = np.zeros_like(fire); cv2.ellipse(region, (740, 660), (640, 460), 0, 0, 360, 255, -1); fire &= region
fire = clean(fire, 9, 2500)
yellow = clean(((base[..., 1] > 130) & (base[..., 0] > 230)).astype(np.uint8) * 255 & fire, 9, 1500)
inner = cv2.erode(fire, np.ones((33, 33), np.uint8)); inner = clean(inner, 7, 2000)
out = base.copy()
for m, col in ((fire, OUT), (inner, MID), (yellow, CORE)): out[m > 0] = col
edges, _ = cv2.findContours(fire, cv2.RETR_LIST, cv2.CHAIN_APPROX_NONE)
cv2.drawContours(out, edges, -1, INK, 7, cv2.LINE_AA)

# 3. chipped stones where the cubes were
rng = np.random.default_rng(7)
for x, y, r in CUBES:
    n = int(rng.integers(5, 8)); a = np.sort(rng.uniform(0, 2 * np.pi, n) * .25 + np.arange(n) * 2 * np.pi / n)
    far = rng.uniform(.62, 1.05, n) * r * .92
    body = np.stack((x + np.cos(a) * far, y + np.sin(a) * far * .92), 1).astype(np.int32)
    top = ((body - (x, y)) * (.76, .58) + (x, y - r * .30)).astype(np.int32)
    cv2.fillPoly(out, [body], (84, 66, 66), cv2.LINE_AA)
    cv2.polylines(out, [body[(body[:, 1] > y)]], False, (226, 106, 40), 9, cv2.LINE_AA)          # lit from the fire below
    cv2.fillPoly(out, [top], (122, 116, 108), cv2.LINE_AA)
    cv2.polylines(out, [top], True, INK, 4, cv2.LINE_AA)
    cv2.polylines(out, [body], True, INK, 7, cv2.LINE_AA)

def label(im, text):
    o = Image.new('RGB', (im.width, im.height + 70), (24, 22, 26)); o.paste(im, (0, 70))
    ImageDraw.Draw(o).text((24, 16), text, font=ImageFont.truetype('arial.ttf', 38), fill=(240, 236, 228)); return o
a, b = label(Image.fromarray(src), 'Crater preview now'), label(Image.fromarray(out), 'With a drawn fire edge and chipped stones')
o = Image.new('RGB', (a.width * 2 + 20, a.height), 'white'); o.paste(a, (0, 0)); o.paste(b, (a.width + 20, 0))
o.resize((o.width * 2 // 3, o.height * 2 // 3), Image.LANCZOS).save('crater-compare.jpg', quality=92)
