# Three holy barriers for the owner to pick from (28 December 2026: "the close flower effect look bad. find another way").
# Drawn over a frame of the running game with a simple copy of its camera (44 degrees down), so that sizes are about right.
# These are sketches of the shapes, not the game's shaders. Run from the repository root:  python Design/barrier/draw.py
# Needs Logs/holy/evening-barrier-0000.png (no barrier) and -0600.png (today's bud), from HolyCheck's pictures.
import math, sys
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops

SHOTS = sys.argv[1] if len(sys.argv) > 1 else 'Logs/holy'
CUT, N, S = (731, 160, 1111, 540), 1024, 3          # the part of the frame, its drawn size, supersampling
def shot(n): return Image.open('%s/evening-barrier-%s.png' % (SHOTS, n)).convert('RGB').crop(CUT).resize((N, N), Image.LANCZOS)
BASE, TODAY = shot('0000'), shot('0600')

# the woman, traced, so that what stands behind her can be drawn behind her; the health bar stays on top
BODY = [(605,192),(650,188),(668,208),(700,222),(722,258),(722,282),(700,312),(678,325),(662,345),(645,368),(630,395),(610,405),(605,445),(590,455),(585,490),(572,540),(578,575),
        (595,615),(592,645),(560,648),(530,620),(515,590),(520,550),(505,530),(490,555),(482,600),(482,645),(455,650),(425,620),(410,590),(415,575),(435,560),(445,525),(470,510),
        (455,490),(446,450),(455,425),(480,405),(495,385),(512,372),(515,345),(535,310),(560,290),(585,255),(598,232),(603,210)]
BAR = (396, 86, 626, 132)
body_mask = Image.new('L', (N * S, N * S), 0); ImageDraw.Draw(body_mask).polygon([(x * S, y * S) for x, y in BODY], fill=255)
body_mask = body_mask.resize((N, N), Image.LANCZOS)

FEET, PPM = (505, 628), 328
def P(x, y, z):          # metres: right, up, away from us  ->  pixels of the supersampled picture
    return ((FEET[0] + x * PPM) * S, (FEET[1] - y * PPM * .72 - z * PPM * .70) * S)
def ring(r, y, a0=0, a1=2 * math.pi, n=90): return [P(r * math.cos(a0 + (a1 - a0) * i / n), y, r * math.sin(a0 + (a1 - a0) * i / n)) for i in range(n + 1)]

EDGE, GOLD, PALE, WHITE, GLOW = (150, 92, 26), (240, 182, 72), (255, 224, 146), (255, 249, 228), (255, 196, 88)

class Layer:
    def __init__(self): self.im = Image.new('RGBA', (N * S, N * S), (0, 0, 0, 0))
    def shape(self, pts, fill, alpha, edge=None, width=3.0, edge_alpha=1.0):
        over = Image.new('RGBA', self.im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(over)
        if fill: d.polygon(pts, fill=fill + (int(255 * alpha),))
        if edge: d.line(pts + [pts[0]], fill=edge + (int(255 * edge_alpha),), width=max(1, int(width * S)), joint='curve')
        self.im.alpha_composite(over)
    def line(self, pts, colour, width, alpha=1.0):
        over = Image.new('RGBA', self.im.size, (0, 0, 0, 0)); ImageDraw.Draw(over).line(pts, fill=colour + (int(255 * alpha),), width=max(1, int(width * S)), joint='curve')
        self.im.alpha_composite(over)
    def band(self, pts, width, colour, alpha=1.0, edge=True):          # a gold bar with a drawn edge and a light core
        if edge: self.line(pts, EDGE, width + 4, alpha)
        self.line(pts, colour, width, alpha); self.line(pts, WHITE, width * .34, alpha * .95)

def glowed(picture, layer, strength):
    small = layer.im.resize((N, N), Image.LANCZOS)
    a = small.getchannel('A').filter(ImageFilter.GaussianBlur(11)).point(lambda v: int(min(255, v * strength)))
    picture.paste(Image.new('RGB', (N, N), GLOW), (0, 0), a)
    picture.paste(small, (0, 0), small)

def compose(behind, front):
    out = BASE.copy(); glowed(out, behind, .75); out.paste(BASE, (0, 0), body_mask); glowed(out, front, .55)
    out.paste(BASE.crop(BAR), BAR[:2]); return out

def floor_ring(behind, front, r, alpha=1.0):
    behind.band(ring(r, 0, 0, math.pi), 5, PALE, .85 * alpha); front.band(ring(r, 0, math.pi, 2 * math.pi), 5, PALE, .85 * alpha)

# ---------------------------------------------------------------- A: a halo over her head and a thin veil from it
def halo(kept):          # kept: how many of the six parts are left
    behind, front = Layer(), Layer(); R, H, r2 = .34, 1.96, .64; step = 2 * math.pi / 6
    order = [1, 2, 3, 4, 5, 0]          # it runs out around the ring, so that one side is plainly empty
    floor_ring(behind, front, r2)
    for k in range(6):
        a0, a1 = k * step + .10, (k + 1) * step - .10; back = math.sin((a0 + a1) / 2) > -.2; L = behind if back else front
        if order.index(k) >= kept: L.line(ring(R, H, a0, a1, 16), EDGE, 3, .35); continue          # a part that is used up: only its trace
        top, low = ring(R, H, a0 - .09, a1 + .09, 14), ring(r2, .02, a0 - .09, a1 + .09, 14)
        L.shape(top + low[::-1], PALE, .26 if back else .07)
        if back:
            for t in (.0, .5, 1.0):
                a = a0 - .05 + (a1 - a0 + .1) * t; L.line([P(R * math.cos(a), H, R * math.sin(a)), P(r2 * math.cos(a), .02, r2 * math.sin(a))], WHITE, 2.5, .50)
        L.band(ring(R, H, a0, a1, 16), 13, GOLD)
        m = (a0 + a1) / 2; x, y = P(R * math.cos(m), H, R * math.sin(m)); d = 15 * S
        L.shape([(x, y - d * 1.7), (x + d * .45, y - d * .3), (x + d, y), (x + d * .45, y + d * .3), (x, y + d * 1.7), (x - d * .45, y + d * .3), (x - d, y), (x - d * .45, y - d * .3)], WHITE, 1, EDGE, 2)
    return compose(behind, front)

# ---------------------------------------------------------------- B: two folded wings of light
def bez(a, b, c, t): return tuple((1 - t) ** 2 * a[i] + 2 * t * (1 - t) * b[i] + t * t * c[i] for i in range(3))
def feather(L, root, bend, tip, wide, alpha):
    pts = [P(*bez(root, bend, tip, i / 24)) for i in range(25)]; left, right = [], []
    for i, (x, y) in enumerate(pts):
        s = i / 24; a, b = pts[max(0, i - 1)], pts[min(24, i + 1)]; dx, dy = b[0] - a[0], b[1] - a[1]; l = math.hypot(dx, dy) or 1
        w = wide * PPM * S * (.30 + .70 * math.sin(math.pi * min(1, s * .78 + .06)) ) * (1 if s < .84 else max(0, 1 - ((s - .84) / .16) ** 2) ** .5)
        left.append((x - dy / l * w, y + dx / l * w)); right.append((x + dy / l * w, y - dx / l * w))
    L.shape(left + right[::-1], WHITE, .62 * alpha, EDGE, 3, .95 * alpha)
    L.shape(pts[1:-2] + [right[i] for i in range(22, 2, -1)], GOLD, .62 * alpha)
    L.line(pts[1:-4], EDGE, 2, .75 * alpha)
def wings(kept):          # kept: how many of the ten feathers are left
    behind, front = Layer(), Layer(); floor_ring(behind, front, .66)
    def arm(side, t): return bez((.08 * side, 1.30, .34), (.36 * side, 2.08, .36), (.90 * side, 1.82, .20), t)          # the upper edge: from her shoulders up to the wrist
    spec = [  # where on the upper edge it grows, its tip on the right side, how broad
        (.22, (.30, .42, .46), .075), (.42, (.52, .24, .42), .085), (.62, (.76, .18, .32), .095), (.82, (.98, .34, .18), .100), (1.0, (1.16, .80, .04), .090)]
    feathers = []
    for i, (t, tip, w) in enumerate(spec):
        for side in (1, -1):
            root = arm(side, t); tp = (tip[0] * side, tip[1], tip[2]); bend = ((root[0] * .55 + tp[0] * .45), (root[1] + tp[1]) / 2 + .02, (root[2] + tp[2]) / 2)
            feathers.append((i, side, (root, bend, tp), w))
    order = sorted(range(10), key=lambda j: (feathers[j][0], -feathers[j][1]))          # the longest, outer feathers go first
    for j in range(10):
        i, side, (root, bend, tip), w = feathers[j]
        if order.index(j) >= kept:          # a lost feather: a few sparks of it
            for t in (.45, .72, .95):
                x, y = P(*bez(root, bend, tip, t)); d = 7 * S; behind.shape([(x, y - d * 1.6), (x + d * .6, y), (x, y + d * 1.6), (x - d * .6, y)], PALE, .8, EDGE, 1.5, .7)
            continue
        feather(behind, root, bend, tip, w, 1)
    if kept > 0:
        for side in (1, -1):
            for k in range(5):          # short feathers that cover the roots
                t = .14 + .19 * k; root = arm(side, t); tip = (root[0] + .12 * side, root[1] - .42 - .03 * k, root[2] - .03)
                feather(behind, root, ((root[0] + tip[0]) / 2, (root[1] + tip[1]) / 2, root[2]), tip, .062, .9)
            behind.band([P(*arm(side, i / 20)) for i in range(21)], 14, GOLD)
    return compose(behind, front)

# ---------------------------------------------------------------- C: four shields of light that turn around her
def shields(kept):
    behind, front = Layer(), Layer(); R, H, W, T = .70, .86, .20, .66; floor_ring(behind, front, .66, .8)
    behind.line(ring(R, H, 0, math.pi), PALE, 3, .7); front.line(ring(R, H, math.pi, 2 * math.pi), PALE, 3, .5)
    angles = [math.radians(a) for a in (112, 14, 194, 292)]          # back, right, left, front; they are lost from the front
    for k in sorted(range(4), key=lambda k: -math.sin(angles[k])):
        a = angles[k]; cx, cz = R * math.cos(a), R * math.sin(a); tx, tz = -math.sin(a) * .45 + .75, math.cos(a) * .45; l_ = math.hypot(tx, tz); tx, tz = tx / l_, tz / l_; near = math.sin(a) < -.3; L = front if math.sin(a) < 0 else behind
        def Q(u, v): return P(cx + tx * u * W, H + v * T / 2, cz + tz * u * W)          # u across -1..1, v up -1..1; it faces away from her
        half = [(0, 1.0), (.55, .93), (.95, .74), (1.0, .34), (.80, -.20), (.46, -.66), (0, -1.0)]
        outline = [Q(u, v) for u, v in half] + [Q(-u, v) for u, v in half[::-1][1:-1]]
        if k >= kept:          # broken: its pieces fall
            for u, v, s in ((-.6, .2, 1), (.4, -.1, .8), (.0, -.65, .6), (.55, .5, .5)):
                x, y = Q(u, v - .25); d = 20 * S * s; L.shape([(x, y - d), (x + d * .7, y - d * .1), (x + d * .1, y + d), (x - d * .6, y + d * .2)], PALE, .55, EDGE, 1.5, .8)
            continue
        f = .42 if near else 1.0
        L.shape(outline, PALE, .42 * f)
        L.shape([Q(u * .62, v * .70 + .03) for u, v in half] + [Q(-u * .62, v * .70 + .03) for u, v in half[::-1][1:-1]], WHITE, .34 * f)
        L.line(outline + [outline[0]], EDGE, 15, f); L.line(outline + [outline[0]], GOLD, 10, f); L.line([Q(u * .96, v * .96) for u, v in half[:5]], WHITE, 3, .9 * f)
        x, y = Q(0, .14); d = 27 * S
        L.shape([(x, y - d * 1.5), (x + d * .25, y - d * .25), (x + d * .9, y), (x + d * .25, y + d * .25), (x, y + d * 1.5), (x - d * .25, y + d * .25), (x - d * .9, y), (x - d * .25, y - d * .25)], WHITE, f, EDGE, 2, f)
    return compose(behind, front)

# ---------------------------------------------------------------- the sheet
COLS = [('Today (goes)', 'The closed flower bud.', TODAY, None),
        ('A · Halo and veil', 'A halo turns above her head; a thin veil hangs from it. Each sixth of the barrier is one part of the halo.', halo(6), halo(3)),
        ('B · Folded wings', 'Two wings of light stand round her back and sides; the front is open. Feathers fall away one by one.', wings(10), wings(5)),
        ('C · Circling shields', 'Four small shields turn slowly around her. Each quarter of the barrier is one shield, and it breaks.', shields(4), shields(2))]
def font(size, bold=False): return ImageFont.truetype('arialbd.ttf' if bold else 'arial.ttf', size)
C, PAD, HEAD, FOOT = 500, 14, 64, 92
sheet = Image.new('RGB', (PAD + 4 * (C + PAD), HEAD + 2 * (C + 40) + FOOT), (246, 243, 238)); d = ImageDraw.Draw(sheet)
d.text((PAD, 14), 'Celestia’s holy barrier: three other ways (sketches over the running game)', font=font(32, True), fill=(32, 28, 34))
for i, (name, about, full, half) in enumerate(COLS):
    x = PAD + i * (C + PAD)
    for row, (im, label) in enumerate(((full, 'full'), (half, 'half used up'))):
        y = HEAD + row * (C + 40)
        d.text((x, y + 6), '%s · %s' % (name, label) if im else '', font=font(24, True), fill=(32, 28, 34))
        if im: sheet.paste(im.crop((90, 40, 930, 880)).resize((C, C), Image.LANCZOS), (x, y + 40))
    line, lines = '', []
    for word in about.split():
        t = (line + ' ' + word).strip()
        if d.textlength(t, font=font(20)) > C: lines.append(line); line = word
        else: line = t
    for n, text in enumerate(lines + [line]): d.text((x, HEAD + 2 * (C + 40) + 8 + n * 26), text, font=font(20), fill=(62, 56, 64))
sheet.save('Design/barrier/options.jpg', quality=92)
print(sheet.size)
