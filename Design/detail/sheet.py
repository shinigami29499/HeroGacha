# One level of detail (owner, 28 December 2026): everything drawn in the running game beside the hero models and
# Lin's dragon. All crops are from the game's own films of that evening; the crater is the fight lead's preview.
from PIL import Image, ImageDraw, ImageFont

W = 'D:/AnimeArt/HeroGacha/work/'
F = W + 'detail-sheet-2026-12-28/f/'
def cut(path, box): return Image.open(path).convert('RGB').crop(box)

REF = [
    ('Lin (model)', cut(F + 'beam07.png', (770, 660, 1050, 940))),
    ('Celestia (model)', cut(F + 'heavy08.png', (440, 400, 760, 720))),
    ("Lin's dragon", cut(F + 'dragon02.png', (1020, 100, 1420, 500))),
]
# (name, crop, verdict, what is wrong and what to do)
ITEMS = [
    ('Crater (new preview)', cut(W + 'owner-fixes-2026-12-28/crater-preview-after.png', (760, 40, 1180, 460)), 'ALMOST', 'Line is right now. The fire in the middle still has no drawn edge; the small debris are plain cubes.'),
    ('Ground marks and rings', cut(F + 'dragon02.png', (1300, 170, 1900, 700)), 'TOO LITTLE', 'Pale thin line, weaker than the figures. Same dark edge as on the models, fewer pale tones.'),
    ('Heal beam', cut(F + 'beam15.png', (620, 250, 1140, 980)), 'TOO LITTLE', 'A soft glow with no drawing. Drawn gold edge, two hard steps of light, a few petals.'),
    ('Holy hit mark', cut(F + 'beam07.png', (1560, 450, 1860, 750)), 'TOO LITTLE', 'White spikes that melt into glow. Each ray gets the gold drawn edge.'),
    ("Celestia's sanctuary", cut(W + 'fight-turn-2026-12-28b/sheet-sanctuary.jpg', (500, 420, 780, 700)), 'BOTH', 'Many faint circles and signs, but no line that holds. Fewer marks, petals with one gold edge.'),
    ('Block dome', cut(W + 'perf-after/main-1-fight-fight.png', (500, 200, 760, 460)), 'TOO MUCH', 'A dense net of small hexagons. Fewer, larger plates with one edge each.'),
    ('Heal swirls', cut(W + 'perf-after/light-after-fight-crowd-crowd.png', (250, 190, 550, 490)), 'TOO LITTLE', 'Thin green threads and plus signs. Closed leaf shapes with a drawn edge.'),
    ('Fire today', Image.open(W + 'fire-owner-2026-12-28/burning-enemy.png').convert('RGB').crop((20, 20, 220, 198)), 'WRONG', 'Loose threads. Redrawn: Design/fire (sent to the fight lead).'),
    ('Enemy strike and shot', cut(F + 'heavy08.png', (860, 480, 1140, 760)), 'TOO LITTLE', 'Soft cyan blobs. The same flat shapes and edge as the new fire, in cyan.'),
    ('Dust puffs', cut(F + 'heavy08.png', (1080, 540, 1320, 780)), 'TOO LITTLE', 'Pale smudges. Two-tone puffs with a drawn edge, three sizes.'),
    ('Floor stones', cut(F + 'beam07.png', (640, 1010, 1040, 1410)), 'ALMOST', 'Edges are good. The black crack strokes are too heavy and all alike: thinner, with a small chip or two.'),
    ('Plants and props', cut(F + 'beam07.png', (940, 130, 1340, 530)), 'TOO LITTLE', 'Mushy low shapes with no line. A drawn edge and one step of light on each.'),
    ('Enemies (model)', cut(F + 'beam15.png', (1580, 520, 1820, 760)), 'RIGHT', 'Built like the heroes. Nothing to change.'),
]
COL = {'RIGHT': (46, 150, 86), 'ALMOST': (150, 135, 40), 'TOO LITTLE': (50, 110, 190), 'TOO MUCH': (200, 100, 30), 'BOTH': (150, 70, 160), 'WRONG': (190, 45, 45)}
font = lambda s, b=False: ImageFont.truetype('arialbd.ttf' if b else 'arial.ttf', s)
C, PAD, TEXT = 420, 14, 112

def wrap(d, text, f, width):
    lines, line = [], ''
    for word in text.split():
        t = (line + ' ' + word).strip()
        if d.textlength(t, font=f) > width: lines.append(line); line = word
        else: line = t
    return lines + [line]

def fit(im):                                            # inside a square, enlarged as far as it goes
    s = C / max(im.size); im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    o = Image.new('RGB', (C, C), (40, 38, 44)); o.paste(im, ((C - im.width) // 2, (C - im.height) // 2)); return o

cols = 5
rows = (len(ITEMS) + 2 + cols - 1) // cols
sheet = Image.new('RGB', (cols * (C + PAD) + PAD, 120 + (C + PAD) + rows * (C + TEXT + PAD) + 60), (248, 245, 240))
d = ImageDraw.Draw(sheet)
d.text((PAD, 18), 'One level of detail: everything in the game beside the reference', font=font(40, True), fill=(30, 26, 32))
d.text((PAD, 76), 'Reference: the hero models and the dragon (clear drawn edge, flat steps of colour, a few clean details).', font=font(24), fill=(70, 64, 72))
y = 120
for i, (name, im) in enumerate(REF):
    x = PAD + i * (C + PAD); sheet.paste(fit(im), (x, y))
    d.rectangle((x, y, x + C, y + 40), fill=(30, 26, 32)); d.text((x + 12, y + 7), 'REFERENCE · ' + name, font=font(22, True), fill=(255, 224, 150))
x = PAD + 3 * (C + PAD)
for k, (tag, text) in enumerate((('RIGHT', 'as the reference'), ('ALMOST', 'small change'), ('TOO LITTLE', 'needs more line or shape'), ('TOO MUCH', 'needs less'), ('BOTH', 'less of one, more of the other'), ('WRONG', 'drawn anew'))):
    yy = y + 30 + k * 58; d.rounded_rectangle((x, yy, x + 190, yy + 42), 8, fill=COL[tag]); d.text((x + 14, yy + 9), tag, font=font(22, True), fill='white'); d.text((x + 206, yy + 9), text, font=font(22), fill=(50, 46, 52))
y += C + PAD
for i, (name, im, tag, why) in enumerate(ITEMS):
    x = PAD + (i % cols) * (C + PAD); yy = y + (i // cols) * (C + TEXT + PAD)
    sheet.paste(fit(im), (x, yy))
    d.text((x, yy + C + 6), name, font=font(24, True), fill=(30, 26, 32))
    tw = d.textlength(tag, font=font(19, True)) + 20
    d.rounded_rectangle((x + C - tw, yy + C + 6, x + C, yy + C + 36), 7, fill=COL[tag]); d.text((x + C - tw + 10, yy + C + 10), tag, font=font(19, True), fill='white')
    for n, line in enumerate(wrap(d, why, font(19), C)[:3]):
        d.text((x, yy + C + 40 + n * 23), line, font=font(19), fill=(60, 55, 62))
sheet = sheet.crop((0, 0, sheet.width, y + ((len(ITEMS) + cols - 1) // cols) * (C + TEXT + PAD)))
sheet.save(W + 'detail-sheet-2026-12-28/detail-sheet.jpg', quality=90)
print(sheet.size)
