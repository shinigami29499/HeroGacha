# Holy barriers for the owner to pick from (28 December 2026: "the close flower effect look bad. find another way").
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

DEEP = (112, 62, 10)
def star(L, x, y, d, alpha=1.0, edge=DEEP):
    L.shape([(x, y - d * 1.6), (x + d * .3, y - d * .3), (x + d, y), (x + d * .3, y + d * .3), (x, y + d * 1.6), (x - d * .3, y + d * .3), (x - d, y), (x - d * .3, y - d * .3)], WHITE, alpha, edge, 2, alpha)
def sparks(L, points):
    for x, y in points:
        d = 8 * S; L.shape([(x, y - d * 1.6), (x + d * .6, y), (x, y + d * 1.6), (x - d * .6, y)], PALE, .85, EDGE, 1.5, .8)

# ---------------------------------------------------------------- A: a halo that stands behind her head
def halo(kept):          # kept: how many of the six parts are left
    behind, front = Layer(), Layer(); floor_ring(behind, front, .60, .8)
    cx, cy, R = 648, 270, 128          # pixels: just behind the head, under the health bar
    def arc(r, a0, a1, n=18): return [((cx + r * math.sin(a0 + (a1 - a0) * i / n)) * S, (cy - r * math.cos(a0 + (a1 - a0) * i / n)) * S) for i in range(n + 1)]          # clockwise from the top
    for k in range(6):
        a0, a1 = k * math.pi / 3 + .09, (k + 1) * math.pi / 3 - .09; m = (a0 + a1) / 2
        if k >= kept:
            behind.line(arc(R, a0, a1), DEEP, 2.5, .45); sparks(behind, arc(R + 14, m - .2, m + .25, 2)); continue
        outline = arc(R + 15, a0, a1) + arc(R - 11, a1, a0)
        behind.shape(outline, GOLD, .95, DEEP, 4); behind.line(arc(R + 5, a0 + .05, a1 - .05), WHITE, 7, .95)
        behind.shape(arc(R - 11, a0, a1) + arc(R - 40, a1, a0), PALE, .26)
        x, y = arc(R + 2, m, m, 1)[0]; star(behind, x, y, 13 * S)
    return compose(behind, front)

# ---------------------------------------------------------------- C: four arcs of her halo around her shoulders
def arcs(kept):
    behind, front = Layer(), Layer(); R, H, T, X = .42, 1.12, .20, .22          # X: the chest stands a little right of the feet
    floor_ring(behind, front, .60, .8)
    order = [90, 0, 180, 270]          # back, right, left, front; the front one goes first
    for k in sorted(range(4), key=lambda k: -math.sin(math.radians(order[k] + 18))):
        mid = math.radians(order[k] + 18); near = math.sin(mid) < -.3; L = front if math.sin(mid) < 0 else behind; half = math.radians(34)
        def edge(v, n=16):
            out = []
            for i in range(n + 1):
                u = -1 + 2 * i / n; a = mid + u * half; t = T / 2 * (1 - .55 * abs(u) ** 3)          # thinner towards its ends
                c, n_ = math.cos(a), math.sin(a); out.append(P(X + R * c + .62 * v * t * c * abs(c), H + .8 * v * t, R * n_ + .62 * v * t * n_ * n_))          # leaning, so that every arc shows its face to us
            return out
        if k >= kept: sparks(L, edge(-1.4, 3)); continue
        f = .62 if near else 1.0; outline = edge(1) + edge(-1)[::-1]
        L.shape(outline, GOLD, .80 * f)
        L.shape(edge(.62) + edge(-.02)[::-1], PALE, .95 * f)
        L.line(edge(.50)[2:-2], WHITE, 4, f)
        L.line(outline + [outline[0]], DEEP, 4.5, f)
        x, y = P(X + R * math.cos(mid), H, R * math.sin(mid)); star(L, x, y, 17 * S, f)
    return compose(behind, front)

# ---------------------------------------------------------------- the sheet
COLS = [('Today (goes)', 'The closed flower bud.', TODAY, None),
        ('A · Halo behind the head', 'A halo stands behind the head. Each sixth of the barrier is one part of it.', halo(6), halo(3)),
        ('C · Arcs of her halo', 'Four arcs of her halo turn slowly at shoulder height. Each quarter of the barrier is one arc.', arcs(4), arcs(2))]
def font(size, bold=False): return ImageFont.truetype('arialbd.ttf' if bold else 'arial.ttf', size)
C, PAD, HEAD, FOOT = 500, 14, 64, 92
sheet = Image.new('RGB', (PAD + len(COLS) * (C + PAD), HEAD + 2 * (C + 40) + FOOT), (246, 243, 238)); d = ImageDraw.Draw(sheet)
d.text((PAD, 14), 'Celestia’s holy barrier: two other ways (sketches over the running game)', font=font(32, True), fill=(32, 28, 34))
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
