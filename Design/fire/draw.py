# How the in-game fire should look, painted over two game pictures (design lead, for the fight lead).
# Owner, 28 December 2026: "this kind of ing fire is out of placed.."; for the card: "fire should wrap around hand both".
# Flat cel layers with a dark red drawn edge, like Lin's dragon. The figure stands inside the flame.
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFilter

INK, OUT, MID, CORE, HOT = (128, 24, 10), (226, 62, 18), (255, 134, 22), (255, 206, 58), (255, 244, 172)
S = 3                                                                                   # drawn larger, then scaled down

def bez(p0, p1, p2, p3, n=24):
    t = np.linspace(0, 1, n)[:, None]; p0, p1, p2, p3 = map(np.array, (p0, p1, p2, p3))
    return (1 - t) ** 3 * p0 + 3 * (1 - t) ** 2 * t * p1 + 3 * (1 - t) * t ** 2 * p2 + t ** 3 * p3

def shape(start, segs):
    pts, p = [], start
    for c1, c2, e in segs: pts.append(bez(p, c1, c2, e)); p = e
    return np.concatenate(pts)

def mask(size, pts):
    m = np.zeros((size[1] * S, size[0] * S), np.uint8)
    cv2.fillPoly(m, [np.round(pts * S).astype(np.int32)], 255, cv2.LINE_AA)
    return m

def paint(img, m, col, alpha=1.0):
    a = cv2.resize(m, img.size, interpolation=cv2.INTER_AREA).astype(np.float32)[..., None] / 255 * alpha
    return Image.fromarray((np.array(img, np.float32) * (1 - a) + np.array(col, np.float32) * a).round().astype(np.uint8))

def flame(img, pts, anchor, edge, inner=((.76, MID), (.54, CORE), (.32, HOT)), keep=None):
    """One flame: a dark drawn edge, the red body, then smaller copies of its own shape toward the root."""
    m = mask(img.size, pts); k = int(edge * S) * 2 + 1
    body = cv2.erode(m, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (k, k)))
    for lay, col in [(m, INK), (body, OUT)] + [(np.minimum(body, mask(img.size, (pts - anchor) * f + anchor)), c) for f, c in inner]:
        if keep is not None: lay = np.minimum(lay, keep)
        img = paint(img, lay, col)
    return img

def glow(img, centre, r, strength):
    y, x = np.mgrid[0:img.size[1], 0:img.size[0]]
    a = np.clip(1 - np.hypot(x - centre[0], y - centre[1]) / r, 0, 1)[..., None] ** 1.6 * strength
    return Image.fromarray(np.clip(np.array(img, np.float32) + a * np.array((255, 120, 30), np.float32), 0, 255).astype(np.uint8))

def over(img, base, poly):                                                              # the figure again, in front
    soft = Image.fromarray(cv2.resize(mask(img.size, np.array(poly, float)), img.size, interpolation=cv2.INTER_AREA))
    return Image.composite(base, img, soft)

# ---------------------------------------------------------------- Lin's fist
def fist_shapes(c, R, step):
    """Round a closed fist of radius R at c: the ball of flame behind it, and three small licks in front."""
    w = [(0, 0), (.16, -.10), (-.14, .08)][step]                                        # three drawings, tips sway
    def P(x, y, tip=0): return np.array((c[0] + (x + w[0] * tip) * R, c[1] - (y + w[1] * tip) * R))
    body = shape(P(0, -1.5), [
        (P(-.8, -1.55), P(-1.55, -1.0), P(-1.62, -.1)),
        (P(-1.70, .5), P(-1.55, .9), P(-2.15, 1.55, 1)),
        (P(-1.75, 1.35, .5), P(-1.3, 1.15), P(-1.05, 1.15)),
        (P(-1.10, 1.8), P(-1.65, 2.2, .5), P(-1.20, 2.95, 1)),
        (P(-1.05, 2.35, .5), P(-.45, 2.25), P(-.32, 1.75)),
        (P(-.45, 2.55), P(.45, 2.8, .5), P(.20, 3.65, 1)),
        (P(.95, 2.95, .5), P(.45, 2.35), P(.62, 1.80)),
        (P(.95, 2.15), P(1.25, 2.1, .5), P(1.80, 2.55, 1)),
        (P(1.60, 1.95, .5), P(1.20, 1.6), P(1.28, 1.10)),
        (P(1.55, 1.15), P(1.75, 1.0, .5), P(2.15, 1.05, 1)),
        (P(1.75, .65, .5), P(1.72, .2), P(1.60, -.25)),
        (P(1.45, -1.05), P(.8, -1.50), P(0, -1.5))])
    licks = []
    for x, y, h, lean in ((1.05, -.50, 1.05, .25), (.55, -.85, .75, .30), (.95, .05, .60, .55)):      # small licks in front of the knuckles
        b = P(x, y); tip = P(x + lean + w[0], y + h + w[1])
        lick = shape(b + (-.24 * R, .06 * R), [
            (b + (-.34 * R, -.30 * R), tip + (-.05 * R, .40 * R), tip),
            (tip + (.16 * R, .36 * R), b + (.36 * R, -.22 * R), b + (.24 * R, .10 * R)),
            (b + (.14 * R, .28 * R), b + (-.18 * R, .28 * R), b + (-.24 * R, .06 * R))])
        licks.append((lick, b))
    return body, P(0, -.55), licks

def ember(c, r):
    return shape(c + (0, -r * 1.6), [(c + (r, 0), c + (r, r), c + (0, r)), (c + (-r, r), c + (-r, 0), c + (0, -r * 1.6))])

def fist(base, c, R, step):
    body, anchor, licks = fist_shapes(c, R, step)
    img = glow(base, (c[0], c[1] - .4 * R), 4.2 * R, .30)
    img = flame(img, body, anchor, R * .13)
    img = over(img, base, [(395, 383), (407, 370), (410, 360), (420, 353), (433, 351), (450, 353), (467, 360), (482, 370), (495, 383), (495, 397), (487, 410), (473, 420), (470, 432), (468, 440), (463, 465), (455, 486), (424, 530), (388, 532), (352, 506), (340, 462), (300, 440), (262, 452), (240, 500), (150, 470), (60, 470), (60, 390), (240, 400), (300, 420), (350, 430), (364, 408), (373, 394), (388, 384)])
    for lick, b in licks:
        img = flame(img, lick, b, R * .08, inner=((.66, MID), (.36, CORE)))
    for x, y, r in ((-1.9, 2.6, .13), (1.35, 3.2, .10), (.95, 3.9, .07)):              # embers
        e = np.array((c[0] + x * R, c[1] - (y + step * .25) * R))
        img = flame(img, ember(e, r * R), e, R * .05, inner=((.6, CORE),))
    return img

lin = Image.open('lin-fist-base.png').convert('RGB')
frames = [fist(lin, (444, 392), 54, i) for i in range(3)]
for i, f in enumerate(frames): f.save('lin-fist-%d.png' % (i + 1))

# ---------------------------------------------------------------- the burning enemy
enemy = np.array(Image.open('enemy-base.png').convert('RGB'))
ground = np.median(enemy[-10:].reshape(-1, 3), axis=0)                                   # room under the feet: plain floor
floor = np.zeros((enemy.shape[0] + 70, enemy.shape[1], 3), np.uint8); floor[:] = ground; floor[:enemy.shape[0]] = enemy; enemy = floor
r, g, b = [enemy[..., i].astype(int) for i in range(3)]
old = ((r > 150) & (r - b > 100) & (g < 195)).astype(np.uint8) * 255                      # today's slivers of fire: painted out
old[:200, 330:640] = 0
old = cv2.dilate(old, np.ones((9, 9), np.uint8))
clean = cv2.inpaint(enemy, old, 9, cv2.INPAINT_TELEA)
gc = np.zeros(enemy.shape[:2], np.uint8) + cv2.GC_BGD
rough = np.array([(390, 0), (575, 0), (590, 120), (545, 200), (640, 190), (690, 215), (650, 300), (575, 320), (545, 380), (565, 470), (640, 560), (650, 640), (640, 700), (700, 792), (555, 792), (545, 660), (470, 520), (420, 560), (350, 660), (340, 792), (235, 792), (270, 640), (320, 540), (300, 420), (280, 330), (310, 220), (360, 120)], np.int32)
cv2.fillPoly(gc, [rough], cv2.GC_PR_FGD)
cv2.grabCut(clean[..., ::-1].copy(), gc, None, np.zeros((1, 65)), np.zeros((1, 65)), 8, cv2.GC_INIT_WITH_MASK)
figure = np.where((gc == cv2.GC_FGD) | (gc == cv2.GC_PR_FGD), 255, 0).astype(np.uint8)
n, lab, stats, _ = cv2.connectedComponentsWithStats(figure)
figure = np.where(lab == 1 + np.argmax(stats[1:, cv2.CC_STAT_AREA]), 255, 0).astype(np.uint8)
figure = cv2.GaussianBlur(cv2.morphologyEx(figure, cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8)), (3, 3), 0)
clean = Image.fromarray(clean); clean.save('enemy-clean.png'); Image.fromarray(figure).save('enemy-mask.png')

def tongue(root, tip, wide, bend):
    """A tongue from a round root to a sharp tip; bend: how far it curls sideways (share of its length)."""
    root, tip = np.array(root, float), np.array(tip, float); d = tip - root; L = np.linalg.norm(d); d /= L
    s = np.array((-d[1], d[0]))
    mid = root + d * L * .5 + s * bend * L
    a, b_ = root + s * wide, root - s * wide
    return shape(a, [(a + d * L * .28 + s * (bend * L * .7), mid + s * wide * .75 + d * L * .1, tip),
                     (mid - s * wide * .45 + d * L * .02, b_ + d * L * .30 - s * (wide * .25), b_),
                     (b_ - d * wide * .9, a - d * wide * .9, a)])

def burn(level):
    """level 1..6 of the burn: 1-2 flames round the feet; 3-4 also tall tongues behind the body; 5-6 also the band that winds up a leg."""
    k = .70 + .06 * level
    img = glow(clean, (470, 690), 210 + 24 * level, .14 + .016 * level)
    if level >= 3:
        def tall(x, y): return (x, 790 - (790 - y) * (k if level >= 5 else .78))
        backs = (((335, 735), tall(225, 350), 62, -.20), ((630, 735), tall(725, 300), 66, .22),
                 ((410, 700), tall(310, 300), 46, .16), ((580, 700), tall(680, 440), 44, -.18), ((480, 735), tall(470, 440), 70, .10))
        for root, tip, wide, bend in backs:
            img = flame(img, tongue(root, tip, wide, bend), np.array(root, float), 7)
        img = Image.composite(clean, img, Image.fromarray(figure))                       # the body in front of the back flames
    if level >= 5:
        wrap = shape((645, 690), [((628, 615), (480, 640), (396, 580)), ((358, 552), (318, 512), (322, 445)),
                                  ((344, 500), (380, 522), (432, 534)), ((520, 565), (640, 565), (660, 635)), ((666, 662), (660, 684), (645, 690))])
        img = flame(img, wrap, np.array((550, 610), float), 6, inner=((.78, MID), (.48, CORE)))
    feet = ((262, 786, 130, 27, -.18), (326, 792, 92, 26, .14), (420, 796, 62, 24, -.12), (515, 796, 74, 24, .16), (600, 794, 98, 26, -.14), (680, 788, 138, 28, .18))
    for x, y, h, wide, bend in feet:
        img = flame(img, tongue((x, y), (x + bend * h, y - h * (.85 + .06 * level)), wide, bend), np.array((x, y), float), 6)
    for x, y in ((230, 520), (735, 470), (285, 400), (690, 560), (250, 300), (750, 270))[:level]:
        img = flame(img, tongue((x, y), (x + 5, y - 30), 8, .1), np.array((x, y), float), 3, inner=((.6, CORE),))
    return img

burn(6).save('enemy-burn-6.png'); burn(3).save('enemy-burn-3.png'); burn(1).save('enemy-burn-1.png')

# ---------------------------------------------------------------- one sheet
def label(im, text):
    out = Image.new('RGB', (im.width, im.height + 44), (24, 22, 26)); out.paste(im, (0, 44))
    d = ImageDraw.Draw(out)
    from PIL import ImageFont
    d.text((14, 8), text, font=ImageFont.truetype('arial.ttf', 24), fill=(240, 236, 228))
    return out

def fit(im, h): return im.resize((round(im.width * h / im.height), h), Image.LANCZOS)
top = [label(fit(lin.crop((150, 100, 700, 600)), 500), 'Lin now: no fire at rest')] + [label(fit(f.crop((150, 100, 700, 600)), 500), 'New, drawing %d of 3' % (i + 1)) for i, f in enumerate(frames)]
now = Image.fromarray(enemy)
bot = [label(fit(now, 560), 'Enemy burning now')] + [label(fit(burn(n), 560), 'New: burn level %d' % n) for n in (1, 3, 6)]
W = max(sum(i.width for i in top) + 36, sum(i.width for i in bot) + 24)
sheet = Image.new('RGB', (W, top[0].height + bot[0].height + 12), 'white')
x = 0
for i in top: sheet.paste(i, (x, 0)); x += i.width + 12
x = 0
for i in bot: sheet.paste(i, (x, top[0].height + 12)); x += i.width + 12
sheet.save('fire-sheet.jpg', quality=93)

# ---------------------------------------------------------------- the sprites, for the fight lead: one atlas, 256 px cells
def sprite(pts, anchor, edge, inner=((.76, MID), (.54, CORE), (.32, HOT))):
    size = (256, 256); m = mask(size, pts); k = int(edge * S) * 2 + 1
    body = cv2.erode(m, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (k, k)))
    img = paint(Image.new('RGB', size, INK), body, OUT)
    for f, col in inner: img = paint(img, np.minimum(body, mask(size, (pts - anchor) * f + anchor)), col)
    img.putalpha(Image.fromarray(cv2.resize(m, size, interpolation=cv2.INTER_AREA)))
    return img

atlas = Image.new('RGBA', (1024, 768), INK + (0,))
def put(im, col, row): atlas.alpha_composite(im, (col * 256, row * 256))
for i in range(3):
    body, anchor, licks = fist_shapes((128, 176), 40, i)
    put(sprite(body, anchor, 40 * .13), i, 0)
    front = Image.new('RGBA', (256, 256), INK + (0,))
    for lick, b in licks: front.alpha_composite(sprite(lick, b, 40 * .08, ((.66, MID), (.36, CORE))))
    put(front, i, 1)
put(sprite(ember(np.array((128., 128.)), 46), np.array((128., 128.)), 9, ((.6, CORE),)), 3, 0)
put(sprite(tongue((128, 204), (148, 8), 52, .12), np.array((128., 204.)), 7), 3, 1)     # tall tongue (mirror it for the other side)
put(sprite(tongue((128, 208), (168, 10), 46, -.20), np.array((128., 208.)), 7), 0, 2)    # lick, curled
w = shape((655, 700), [((640, 610), (470, 640), (385, 575)), ((340, 545), (300, 500), (318, 425)), ((330, 480), (365, 505), (420, 525)), ((520, 565), (650, 555), (668, 640)), ((675, 670), (668, 690), (655, 700))])
lo = w.min(0); f = 244 / (w.max(0) - lo).max(); w = (w - lo) * f + 6
band = sprite(w, w.mean(0) + (-4, 8), 5, ((.80, MID), (.52, CORE)))
put(band, 1, 2)                                                                          # the band that winds round a leg
atlas.save('fire-atlas.png')
shown = Image.new('RGB', atlas.size, (88, 92, 90)); shown.paste(atlas, (0, 0), atlas); shown.save('fire-atlas-shown.jpg', quality=93)
