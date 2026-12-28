# Draws the sprites of the drawn fire and its smoke into Assets/Game/Resources/Drawn.png (1024 x 1024, cells of 256).
# The flame shapes are the design lead's (Design/fire/draw.py, 28 December 2026); the smoke puffs, the glow, the fire puff and the ribbon are added here.
# Colours after the owner's picture (fire-learn-from.webp, look only): a white-hot heart, yellow, orange, and a thin deep red edge.
# Needs PIL only. Run from the project folder: python Tools/fire_atlas.py [preview.png]
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

INK, OUT, MID, CORE, HOT = (170, 26, 6), (242, 76, 10), (255, 146, 18), (255, 218, 60), (255, 252, 234)
CELL, S = 256, 4                                                        # drawn larger, then scaled down


def bez(p0, p1, p2, p3, n=24):
    t = np.linspace(0, 1, n)[:, None]
    p0, p1, p2, p3 = map(np.array, (p0, p1, p2, p3))
    return (1 - t) ** 3 * p0 + 3 * (1 - t) ** 2 * t * p1 + 3 * (1 - t) * t ** 2 * p2 + t ** 3 * p3


def shape(start, segs):
    pts, p = [], start
    for c1, c2, e in segs:
        pts.append(bez(p, c1, c2, e))
        p = e
    return np.concatenate(pts)


def mask(pts):
    m = Image.new('L', (CELL * S, CELL * S), 0)
    ImageDraw.Draw(m).polygon([(float(x) * S, float(y) * S) for x, y in pts], fill=255)
    return m


def thinner(m, px):
    """The mask drawn in from its edge by px pixels of the small picture."""
    for _ in range(max(1, round(px * S / 2))):
        m = m.filter(ImageFilter.MinFilter(5))
    return m


def both(a, b):
    return Image.fromarray(np.minimum(np.array(a), np.array(b)))


def small(m):
    return m.resize((CELL, CELL), Image.BOX)


def paint(img, m, col):
    a = np.array(small(m), np.float32)[..., None] / 255
    rgb = np.array(img, np.float32)
    rgb[..., :3] = rgb[..., :3] * (1 - a) + np.array(col, np.float32) * a
    return Image.fromarray(rgb.round().astype(np.uint8), 'RGBA')


def sprite(pts, anchor, edge, inner=((.82, MID), (.63, CORE), (.41, HOT))):
    """One flame: a dark drawn edge, the red body, then smaller copies of its own shape toward the root."""
    m = mask(pts)
    body = thinner(m, edge)
    img = paint(Image.new('RGBA', (CELL, CELL), INK + (255,)), body, OUT)
    for f, col in inner:
        img = paint(img, both(body, mask((pts - anchor) * f + anchor)), col)
    img.putalpha(small(m))
    return img


def fist_shapes(c, R, step):
    """Round a closed fist of radius R at c: the ball of flame behind it, and three small licks in front."""
    w = [(0, 0), (.16, -.10), (-.14, .08)][step]                        # three drawings, the tips sway

    def P(x, y, tip=0):
        return np.array((c[0] + (x + w[0] * tip) * R, c[1] - (y + w[1] * tip) * R))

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
    for x, y, h, lean in ((1.05, -.50, 1.05, .25), (.55, -.85, .75, .30), (.95, .05, .60, .55)):      # small licks over the knuckles
        b = P(x, y)
        tip = P(x + lean + w[0], y + h + w[1])
        lick = shape(b + (-.24 * R, .06 * R), [
            (b + (-.34 * R, -.30 * R), tip + (-.05 * R, .40 * R), tip),
            (tip + (.16 * R, .36 * R), b + (.36 * R, -.22 * R), b + (.24 * R, .10 * R)),
            (b + (.14 * R, .28 * R), b + (-.18 * R, .28 * R), b + (-.24 * R, .06 * R))])
        licks.append((lick, b))
    return body, P(0, -.55), licks


def tongue(root, tip, wide, bend):
    """A tongue from a round root to a sharp tip; bend: how far it curls sideways (share of its length)."""
    root, tip = np.array(root, float), np.array(tip, float)
    d = tip - root
    L = np.linalg.norm(d)
    d /= L
    s = np.array((-d[1], d[0]))
    mid = root + d * L * .5 + s * bend * L
    a, b = root + s * wide, root - s * wide
    return shape(a, [(a + d * L * .28 + s * (bend * L * .7), mid + s * wide * .75 + d * L * .1, tip),
                     (mid - s * wide * .45 + d * L * .02, b + d * L * .30 - s * (wide * .25), b),
                     (b - d * wide * .9, a - d * wide * .9, a)])


def ember(c, r):
    return shape(c + (0, -r * 1.6), [(c + (r, 0), c + (r, r), c + (0, r)), (c + (-r, r), c + (-r, 0), c + (0, -r * 1.6))])


def puff(circles):
    """A flat puff of smoke (owner's picture, look only): round lumps in one outline, a darker edge, a lighter side towards the light."""
    DARK, BASE, LIGHT = (52, 40, 46), (94, 78, 80), (134, 116, 112)
    union = Image.new('L', (CELL * S, CELL * S), 0)
    d = ImageDraw.Draw(union)
    for x, y, r in circles:
        d.ellipse([(x - r) * S, (y - r) * S, (x + r) * S, (y + r) * S], fill=255)
    body = thinner(union, 5)
    img = paint(Image.new('RGBA', (CELL, CELL), DARK + (255,)), body, BASE)

    def disc(cx, cy, rr):
        lay = Image.new('L', union.size, 0)
        ImageDraw.Draw(lay).ellipse([(cx - rr) * S, (cy - rr) * S, (cx + rr) * S, (cy + rr) * S], fill=255)
        return lay

    for x, y, r in circles[:3]:                     # on each large lump a crescent of light along its upper right
        rim = np.array(disc(x + r * .06, y - r * .10, r * .80), np.int16) - np.array(disc(x - r * .10, y + r * .10, r * .80), np.int16)
        img = paint(img, both(Image.fromarray(np.clip(rim, 0, 255).astype(np.uint8)), body), LIGHT)
    low = np.array(body, np.int16) - np.array(body.transform(body.size, Image.AFFINE, (1, 0, -8 * S, 0, 1, 15 * S)), np.int16)          # a shade along the underside
    img = paint(img, Image.fromarray(np.clip(low, 0, 255).astype(np.uint8)), (74, 60, 66))
    img.putalpha(small(union))
    return img


def fire_puff(circles):
    """A rounded, curling puff of fire for bursts: lumps of fire, each with a curl, a white-hot heart."""
    union = Image.new('L', (CELL * S, CELL * S), 0)
    d = ImageDraw.Draw(union)
    for x, y, r in circles:
        d.ellipse([(x - r) * S, (y - r) * S, (x + r) * S, (y + r) * S], fill=255)
    body = thinner(union, 3.5)
    img = paint(Image.new('RGBA', (CELL, CELL), INK + (255,)), body, OUT)

    def disc(cx, cy, rr):
        lay = Image.new('L', union.size, 0)
        ImageDraw.Draw(lay).ellipse([(cx - rr) * S, (cy - rr) * S, (cx + rr) * S, (cy + rr) * S], fill=255)
        return lay

    for x, y, r in circles:                        # each lump: orange, then yellow up and inwards
        img = paint(img, both(disc(x + (128 - x) * .10, y + (136 - y) * .10, r * .82), body), MID)
    for x, y, r in circles[:5]:
        img = paint(img, both(disc(x + (128 - x) * .22, y + (136 - y) * .22, r * .66), body), CORE)
    for x, y, r in circles[:4]:                    # the curls
        rim = np.array(disc(x, y, r * .56), np.int16) - np.array(disc(x + r * .20, y + r * .16, r * .50), np.int16)
        img = paint(img, both(Image.fromarray(np.clip(rim, 0, 255).astype(np.uint8)), body), OUT)
    for cx, cy, r in ((120, 134, 24), (148, 146, 17), (112, 158, 15), (140, 118, 13)):          # the white heart, uneven
        img = paint(img, both(disc(cx, cy, r), body), HOT)
    img.putalpha(small(union))
    return img


def ribbon():
    """A strip of fire, sampled across: thin deep red edge, orange, yellow, white in the middle. For the swirls round the arms and the sparks."""
    img = Image.new('RGBA', (CELL, CELL), INK + (0,))
    d = ImageDraw.Draw(img)
    for share, col in ((.84, INK), (.72, OUT), (.54, MID), (.36, CORE), (.16, HOT)):
        d.rectangle([0, 128 - 128 * share, CELL - 1, 127 + 128 * share], fill=col + (255,))
    return img


def glow():
    y, x = np.mgrid[0:CELL, 0:CELL]
    a = np.clip(1 - np.hypot(x - 127.5, y - 127.5) / 118, 0, 1) ** 1.6
    img = Image.new('RGBA', (CELL, CELL), (255, 124, 16, 0))
    img.putalpha(Image.fromarray((a * 255).round().astype(np.uint8)))
    return img


atlas = Image.new('RGBA', (CELL * 4, CELL * 4), INK + (0,))


def put(im, col, row):
    atlas.paste(im, (col * CELL, row * CELL))


for i in range(3):
    body, anchor, licks = fist_shapes((128, 176), 40, i)
    put(sprite(body, anchor, 40 * .065), i, 0)
    front = Image.new('RGBA', (CELL, CELL), INK + (0,))
    for lick, b in licks:
        front.alpha_composite(sprite(lick, b, 40 * .05, ((.72, CORE), (.40, HOT))))
    put(front, i, 1)
put(sprite(ember(np.array((128., 128.)), 46), np.array((128., 128.)), 6, ((.74, CORE), (.40, HOT))), 3, 0)
put(sprite(tongue((128, 204), (148, 8), 52, .12), np.array((128., 204.)), 3.5), 3, 1)          # tall tongue
put(sprite(tongue((128, 208), (168, 10), 46, -.20), np.array((128., 208.)), 3.5), 0, 2)        # lick, curled
w = shape((655, 700), [((640, 610), (470, 640), (385, 575)), ((340, 545), (300, 500), (318, 425)),
                       ((330, 480), (365, 505), (420, 525)), ((520, 565), (650, 555), (668, 640)), ((675, 670), (668, 690), (655, 700))])
lo = w.min(0)
f = 232 / (w.max(0) - lo).max()
w = (w - lo) * f + (CELL - (w.max(0) - lo) * f) / 2                                    # in the middle of its cell
put(sprite(w, w.mean(0) + (-4, 8), 3, ((.82, MID), (.56, CORE), (.28, HOT))), 1, 2)                       # the band that winds round a leg
put(glow(), 2, 2)
put(sprite(tongue((128, 190), (134, 26), 58, .06), np.array((128., 190.)), 4.5, ((.80, MID), (.58, CORE), (.34, HOT))), 3, 2)          # a small round lick
put(puff([(92, 150, 58), (150, 122, 66), (176, 168, 48), (118, 182, 46), (70, 192, 30)]), 0, 3)
put(puff([(128, 118, 70), (78, 156, 46), (178, 156, 46), (128, 176, 50), (58, 112, 24)]), 1, 3)
put(fire_puff([(118, 128, 68), (172, 116, 48), (168, 172, 46), (108, 184, 46), (66, 140, 40), (74, 92, 24), (190, 66, 18)]), 2, 3)
put(ribbon(), 3, 3)

atlas.save('Assets/Game/Resources/Drawn.png', optimize=True)
if len(sys.argv) > 1:
    shown = Image.new('RGBA', atlas.size, (88, 92, 90, 255))
    shown.alpha_composite(atlas)
    shown.convert('RGB').save(sys.argv[1])
