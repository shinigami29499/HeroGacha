"""One place for every head (Design/cards/RULE.md).  python mark.py cut | check | guide
cut:   cuts each card out of its big picture, so that the head lands on the mark
check: finds the eyes again on the finished cards, by the colour of the iris, and says how far each head is off
guide: the frame with the head box, alone and laid over every card
HEROES holds what is measured once in the big picture: middle of each eye, top of the hair, chin. A pair ("pair": height of one head on the card) counts as one head: left and right are then the middle between the eyes of each face. Things on the head (halo, horns, band, flower) do not count."""
import json, math, pathlib, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
HERE = pathlib.Path(__file__).parent
CARD = 720, 1008; EYES = 360, 264; HEAD = 214; OFF = 4; FULL = 1336, 1872          # the card; the middle between the eyes; hair to chin; so many pixels a head may be off
HEROES = json.loads((HERE / 'mark.json').read_text())            # hero: file, left, right (eyes), top, chin, iris (hue from, to in degrees; null for closed eyes; least: how strong the colour must be)

def measures(h):
    (ax, ay), (bx, by) = h['left'], h['right']; return ((ax + bx) / 2, (ay + by) / 2), h['chin'] - h['top']

def cut(h, size=CARD):
    """Only moved and scaled, never turned. size: CARD for the check, FULL for the file of the game; the place of the head is the same share of both."""
    p = Image.open(h['file']).convert('RGB'); (x, y), head = measures(h); s = h.get('pair', HEAD) / head
    l, t = x - EYES[0] / s, y - EYES[1] / s; r, b = l + CARD[0] / s, t + CARD[1] / s
    if l < 0 or t < 0 or r > p.width + .5 or b > p.height + .5: raise SystemExit(f"{h['file']}: too little room round the head: {l:.0f} {t:.0f} {p.width - r:.0f} {p.height - b:.0f}")
    return p.resize(size, Image.LANCZOS, box=(l, t, min(r, p.width), min(b, p.height))), s

def irises(p, hue, least=70):
    """The two largest patches of the iris colour in the field where the eyes must be; the middle of each."""
    x0, y0 = EYES[0] - 90, EYES[1] - 45; a = np.asarray(p.crop((x0, y0, x0 + 180, y0 + 90)).convert('HSV'), float)
    h = a[..., 0] * 360 / 255; lo, hi = hue; on = ((h >= lo) & (h <= hi) if lo < hi else (h >= lo) | (h <= hi)) & (a[..., 1] > least) & (a[..., 2] > 60)
    left = on.copy(); found = []
    while left.any() and len(found) < 400:
        todo = [tuple(np.argwhere(left)[0])]; left[todo[0]] = False; patch = []
        while todo:
            y, x = todo.pop(); patch.append((x, y))
            for v, u in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                if 0 <= v < 90 and 0 <= u < 180 and left[v, u]: left[v, u] = False; todo.append((v, u))
        q = np.array(patch); (l, t), (r, b) = q.min(0), q.max(0)
        if r - l > 26 or b - t > 26 or l == 0 or t == 0 or r == 179 or b == 89: continue          # too big for an iris, or cut by the field: hair, neck, cloth
        found.append((len(q), x0 + (q[:, 0].min() + q[:, 0].max()) / 2, y0 + (q[:, 1].min() + q[:, 1].max()) / 2))
    return sorted(sorted(found)[-2:], key=lambda f: f[1])

def lines(p):
    q = p.convert('RGBA'); o = Image.new('RGBA', q.size); d = ImageDraw.Draw(o); x, y = EYES; c = (255, 0, 160, 255); w = HEAD * .39
    d.line((0, y, CARD[0], y), fill=c, width=2); d.line((x, 0, x, CARD[1]), fill=c, width=2); d.ellipse((x - w, y - HEAD * .58, x + w, y + HEAD * .42), outline=c, width=3); return Image.alpha_composite(q, o).convert('RGB')

if __name__ == '__main__':
    what = sys.argv[1]; out = HERE / 'waiting'
    if what == 'cut':
        for n, h in HEROES.items():
            c, s = cut(h); c.save(out / f'mark-{n}.png'); print(f'{n}: scale {s:.3f}')
    if what == 'check':
        bad = 0
        for n, h in HEROES.items():
            p = Image.open(out / f'mark-{n}.png').convert('RGB')
            if not h['iris']: print(f"{n}: {'a pair' if 'pair' in h else 'eyes closed'}, look at the guide"); continue
            e = irises(p, h['iris'], h.get('least', 70))
            if len(e) < 2: print(f'{n}: eyes not found'); bad += 1; continue
            dx, dy = (e[0][1] + e[1][1]) / 2 - EYES[0], (e[0][2] + e[1][2]) / 2 - EYES[1]; ok = math.hypot(dx, dy) <= OFF; bad += not ok; print(f"{n}: {dx:+.1f} across, {dy:+.1f} down {'ok' if ok else 'OFF'}")
        sys.exit(bad)
    if what == 'guide':
        F = ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', 26); g = lines(Image.new('RGB', CARD, (205, 210, 218))); d = ImageDraw.Draw(g); x, y = EYES
        for at, t in (((14, y + 6), f'eyes at {y}'), ((x + 8, 960), f'middle at {x}'), ((x + 95, y - 120), f'head {HEAD} high'), ((14, 14), '720 x 1008')): d.text(at, t, font=F, fill=(40, 40, 60))
        g.save(out / 'mark-guide.png'); row = [g] + [lines(Image.open(out / f'mark-{n}.png')) for n in HEROES]
        S = Image.new('RGB', (len(row) * 732, 1008), 'white'); [S.paste(p, (732 * i, 0)) for i, p in enumerate(row)]; S.save(out / 'mark-over-all.jpg', quality=90)
