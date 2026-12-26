"""Paints the screen: signs in worked gold (Assets/UI/icons.png, 8 x 8 fields of 256 px) and the frames, plates and bars (Assets/UI/frames.png, 4 x 4 fields of 512 px).
The order of NAMES and the numbers of the fields must be the same as in Assets/Game/Hud.cs."""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
NAMES = "warrior knight assassin mage ranger healer supporter melee range support pause play again heroes back auto speed skull stick fist dome step dragon hammer taunt wall fangs vanish hunt ball burn rain arrow leap eye storm light heart aura rebirth spark song inner bless health power guard pace reach lock".split()
S = 512; W = (255, 255, 255, 255); O = (0, 0, 0, 0)
R = lambda d: d * math.pi / 180
class Sheet:
    """One sign, drawn in units from -1 to 1, y up."""
    def __init__(s): s.im = Image.new("L", (S, S), 0); s.d = ImageDraw.Draw(s.im)
    def P(s, p): return [(S / 2 + x * S * .42, S / 2 - y * S * .42) for x, y in p]
    def poly(s, *p, c=255): s.d.polygon(s.P(p), fill=c); return s
    def line(s, *p, w=.14, c=255):
        q = s.P(p); r = w * S * .21; s.d.line(q, fill=c, width=int(2 * r), joint="curve")
        for x, y in q: s.d.ellipse((x - r, y - r, x + r, y + r), fill=c)
        return s
    def disc(s, x, y, r, c=255): (a, b), = s.P([(x, y)]); r *= S * .42; s.d.ellipse((a - r, b - r, a + r, b + r), fill=c); return s
    def ring(s, x, y, r, w=.14, a=0, b=360): return s.line(*[(x + r * math.cos(R(a + (b - a) * i / 60)), y + r * math.sin(R(a + (b - a) * i / 60))) for i in range(61)], w=w)
    def flame(s, x=0, y=0, k=1, c=255):
        p = [(0, 1), (.10, .62), (.42, .30), (.58, -.10), (.55, -.50), (.30, -.86), (0, -.95), (-.30, -.86), (-.55, -.50), (-.52, -.05), (-.34, .22), (-.24, -.02), (-.14, .45)]
        q = []
        for i in range(len(p)):
            a, b, e, d = p[i - 1], p[i], p[(i + 1) % len(p)], p[(i + 2) % len(p)]
            for j in range(8):
                t = j / 8; q.append(tuple(.5 * (2 * b[n] + (e[n] - a[n]) * t + (2 * a[n] - 5 * b[n] + 4 * e[n] - d[n]) * t * t + (3 * b[n] - a[n] - 3 * e[n] + d[n]) * t ** 3) for n in (0, 1)))
        return s.poly(*[(x + u * k, y + v * k) for u, v in q], c=c)
    def turn(s, a): s.im = s.im.rotate(a, Image.BICUBIC); s.d = ImageDraw.Draw(s.im); return s
    def star(s, x, y, r, n=4, inner=.32, a=90, c=255): return s.poly(*[(x + (r if i % 2 == 0 else r * inner) * math.cos(R(a + i * 180 / n)), y + (r if i % 2 == 0 else r * inner) * math.sin(R(a + i * 180 / n))) for i in range(2 * n)], c=c)
def fist(s, x=0, y=0, k=1):
    f = lambda u, v: (x + u * k, y + v * k)
    for i in range(4): s.d.rounded_rectangle([*s.P([f(-.62 + i * .32, .62)])[0], *s.P([f(-.34 + i * .32, -.05)])[0]], radius=int(28 * k), fill=255)
    s.poly(f(-.62, .02), f(.62, .02), f(.62, -.35), f(.40, -.80), f(-.40, -.80), f(-.62, -.40)); s.line(f(-.58, -.10), f(.22, -.10), w=.05 * k, c=0); return s.line(f(-.50, -.24), f(.12, -.24), w=.22 * k)
def shield(s, k=1, c=255): return s.poly(*[(x * k, y * k) for x, y in [(0, .95), (.75, .68), (.72, .05), (.52, -.45), (0, -.95), (-.52, -.45), (-.72, .05), (-.75, .68)]], c=c)
def blade(s, a): 
    t = Sheet(); t.poly((-.09, -.35), (.09, -.35), (.09, .72), (0, .98), (-.09, .72)).line((-.28, -.38), (.28, -.38), w=.12).line((0, -.42), (0, -.80), w=.12).disc(0, -.86, .10); t.turn(a); s.im.paste(255, (0, 0), t.im); s.d = ImageDraw.Draw(s.im); return s
def heart(s, x, y, k, c=255): return s.poly(*[(x + k * .062 * 16 * math.sin(t) ** 3, y + k * .062 * (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t))) for t in [i * math.tau / 80 for i in range(80)]], c=c)
def arrow(s, a, x=0, y=0, k=1):
    f = lambda u, v: (x + k * (u * math.cos(R(a)) - v * math.sin(R(a))), y + k * (u * math.sin(R(a)) + v * math.cos(R(a))))
    return s.line(f(-.8, 0), f(.5, 0), w=.11 * k).poly(f(.95, 0), f(.42, .28), f(.55, 0), f(.42, -.28)).line(f(-.8, 0), f(-1, .2), w=.08 * k).line(f(-.8, 0), f(-1, -.2), w=.08 * k)
def up(s, x, y, k): return s.line((x - .5 * k, y - .25 * k), (x, y + .25 * k), (x + .5 * k, y - .25 * k), w=.22 * k)
def dragon(s):
    s.line(*[(.62 * math.sin(t * 5.2 + .5) * (1 - .35 * t) - .05, .52 - 1.5 * t) for t in [i / 50 for i in range(51)]], w=.24)
    return s.poly((-.05, .95), (.35, .98), (.85, .62), (.92, .38), (.50, .46), (.80, .22), (.42, .24), (.05, .38), (-.25, .62), (-.55, .98), (-.30, .52), (-.62, .55), (-.15, .30)).disc(.38, .68, .065, 0)
def draw(n):
    s = Sheet()
    if n == "warrior": fist(s, .0, -.12, .85); s.flame(-.55, .52, .34).flame(.0, .66, .36).flame(.5, .52, .34)
    elif n == "knight": shield(s); shield(s, .74, 0); shield(s, .58); s.line((0, .45), (0, -.45), w=.12, c=0).line((-.32, .12), (.32, .12), w=.12, c=0)
    elif n == "assassin": blade(s, 40); blade(s, -40)
    elif n == "mage": s.ring(0, 0, .80, .10).flame(0, .02, .58); [s.disc(.80 * math.cos(R(a)), .80 * math.sin(R(a)), .13) for a in (45, 135, 225, 315)]
    elif n == "ranger": s.ring(-.45, 0, .95, .12, -62, 62).line((0, .84), (0, -.84), w=.05); arrow(s, 0, 0, 0, .95)
    elif n == "healer": heart(s, 0, -.02, .92); s.line((0, .34), (0, -.38), w=.2, c=0).line((-.36, -.02), (.36, -.02), w=.2, c=0)
    elif n == "supporter": s.star(0, .28, .66, 5, .45).line((-.7, -.55), (0, -.32), (.7, -.55), w=.16).line((-.7, -.88), (0, -.65), (.7, -.88), w=.16)
    elif n == "melee": blade(s, 45); blade(s, -45)
    elif n == "range": s.ring(0, 0, .62, .11).disc(0, 0, .16); [s.line((.5 * x, .5 * y), (.95 * x, .95 * y), w=.11) for x, y in ((1, 0), (-1, 0), (0, 1), (0, -1))]
    elif n == "support": s.line((0, .7), (0, -.7), w=.42).line((-.7, 0), (.7, 0), w=.42)
    elif n == "pause": s.line((-.35, .6), (-.35, -.6), w=.32).line((.35, .6), (.35, -.6), w=.32)
    elif n == "play": s.poly((-.5, .8), (.85, 0), (-.5, -.8))
    elif n == "again": s.ring(0, 0, .62, .17, 60, 360).poly((.30, .98), (.92, .62), (.28, .22))
    elif n == "heroes": s.disc(0, .42, .32).poly((-.55, -.75), (-.45, -.15), (0, .02), (.45, -.15), (.55, -.75)).disc(-.68, .28, .2).disc(.68, .28, .2).poly((-1, -.55), (-.92, -.12), (-.62, .0), (-.62, -.55)).poly((1, -.55), (.92, -.12), (.62, .0), (.62, -.55))
    elif n == "back": s.line((.35, .75), (-.4, 0), (.35, -.75), w=.24)
    elif n == "auto": s.ring(0, 0, .72, .14, 20, 160).ring(0, 0, .72, .14, 200, 340).poly((-1, .32), (-.42, .36), (-.72, -.12)).poly((1, -.32), (.42, -.36), (.72, .12)).poly((-.16, .28), (.32, 0), (-.16, -.28))
    elif n == "speed": s.poly((-.85, .62), (0, 0), (-.85, -.62)).poly((0, .62), (.85, 0), (0, -.62))
    elif n == "skull": s.disc(0, .18, .66).poly((-.38, -.2), (.38, -.2), (.34, -.78), (-.34, -.78)).disc(-.26, .12, .17, 0).disc(.26, .12, .17, 0).poly((0, -.08), (.10, -.28), (-.10, -.28), c=0).line((-.12, -.55), (-.12, -.8), w=.05, c=0).line((.12, -.55), (.12, -.8), w=.05, c=0)
    elif n == "stick": s.ring(0, 0, .85, .06).disc(0, 0, .36)
    elif n == "fist": fist(s, 0, .05, 1.05)
    elif n == "dome": s.poly(*[(.92 * math.cos(R(a)), -.5 + 1.1 * math.sin(R(a))) for a in range(0, 181, 6)]); [s.line(*[(x + .27 * math.cos(R(a)), y + .27 * math.sin(R(a))) for a in range(30, 391, 60)], w=.06, c=0) for x, y in ((0, .1), (-.46, .1), (.46, .1), (-.23, -.3), (.23, -.3), (-.69, -.3), (.69, -.3))]; s.line((-1, -.68), (1, -.68), w=.1)
    elif n == "step": s.poly((-.1, .75), (.35, .75), (.38, -.15), (.92, -.38), (.92, -.68), (-.12, -.68)); [s.line((-.95 + .1 * i, .45 - .4 * i), (-.35, .45 - .4 * i), w=.1) for i in range(3)]
    elif n == "dragon": dragon(s)
    elif n == "hammer": s.poly((-.75, .85), (.75, .85), (.75, .22), (-.75, .22)).line((0, .2), (0, -.9), w=.2)
    elif n == "taunt": s.poly((-.9, .25), (-.45, .25), (.15, .75), (.15, -.75), (-.45, -.25), (-.9, -.25)); [s.ring(.15, 0, r, .11, -42, 42) for r in (.38, .7)]
    elif n == "wall": shield(s); s.flame(0, -.05, .62, 0)
    elif n == "fangs": s.poly((-.72, .8), (-.12, .8), (-.28, .1), (-.55, -.85)).poly((.72, .8), (.12, .8), (.28, .1), (.55, -.85))
    elif n == "vanish": s.disc(.25, .55, .24).poly((-.05, .28), (.55, .28), (.45, -.8), (.05, -.8)); [s.line((-.9 + .12 * i, .5 - .38 * i), (-.3 - .04 * i, .5 - .38 * i), w=.09) for i in range(4)]
    elif n == "hunt": s.line((-.85, -.5), (-.35, .55), (.05, -.45), (.5, .5), w=.15).poly((.9, .95), (.28, .62), (.72, .28))
    elif n == "ball": s.disc(.28, -.22, .5).disc(.36, -.30, .24, 0).poly((-.95, .95), (-.12, .22), (.02, -.1)).poly((-.4, 1), (.2, .3), (-.1, .2)).poly((-1, .4), (-.2, -.2), (0, .05))
    elif n == "burn": s.flame().flame(0, -.38, .48, 0).flame(0, -.52, .28)
    elif n == "rain": [s.flame(x, y, .36).line((x - .1, y + .3), (x - .28, y + .62), w=.07) for x, y in ((-.5, .3), (.35, .35), (-.1, -.42), (.62, -.40))]
    elif n == "arrow": arrow(s, 38)
    elif n == "leap": s.ring(0, -.55, .78, .15, 20, 150).poly((-1.0, .05), (-.42, -.02), (-.86, -.48)).line((-.3, -.72), (.9, -.72), w=.1)
    elif n == "eye": s.poly(*[(x / 20, .55 * math.cos(x / 20 * 1.571)) for x in range(-20, 21)], *[(x / 20, -.55 * math.cos(x / 20 * 1.571)) for x in range(20, -21, -1)]).disc(0, 0, .36, 0).disc(0, 0, .2)
    elif n == "storm": [arrow(s, a, .1 * math.cos(R(a)) - .25, .1 * math.sin(R(a)) , .95) for a in (0, 32, -32)]
    elif n == "light": s.disc(0, 0, .36); [s.line((.55 * math.cos(R(a)), .55 * math.sin(R(a))), (.9 * math.cos(R(a)), .9 * math.sin(R(a))), w=.12) for a in range(0, 360, 45)]
    elif n == "heart": heart(s, 0, .05, 1); s.flame(0, .02, .5, 0)
    elif n == "aura": s.disc(0, .1, .22).poly((-.3, -.62), (-.22, -.18), (.22, -.18), (.3, -.62)); s.ring(0, 0, .58, .09, -50, 230).ring(0, 0, .88, .09, -50, 230)
    elif n == "rebirth": s.poly((0, -.9), (.18, -.3), (.95, .55), (.62, .55), (.72, .9), (.3, .5), (.14, .12), (.12, .6), (0, .95), (-.12, .6), (-.14, .12), (-.3, .5), (-.72, .9), (-.62, .55), (-.95, .55), (-.18, -.3))
    elif n == "spark": s.poly((.2, .95), (-.55, -.05), (-.08, -.05), (-.25, -.95), (.55, .15), (.08, .15))
    elif n == "song": s.line((-.35, -.5), (-.35, .65), (.55, .8), (.55, -.35), w=.13).disc(-.55, -.55, .25).disc(.35, -.4, .25).line((-.35, .45), (.55, .6), w=.13)
    elif n == "inner": s.ring(0, 0, .85, .11).flame(0, 0, .6)
    elif n == "bless": up(s, 0, .55, 1.1); up(s, 0, .1, 1.1); up(s, 0, -.35, 1.1); s.disc(0, -.85, .1)
    elif n == "health": heart(s, 0, 0, 1)
    elif n == "power": blade(s, -45)
    elif n == "guard": shield(s)
    elif n == "pace": up(s, .3, .0, 1); up(s, -.3, .0, 1); s.turn(-90)
    elif n == "reach": arrow(s, 0); 
    elif n == "lock": s.ring(0, .25, .42, .15, 0, 180).poly((-.65, .2), (.65, .2), (.65, -.8), (-.65, -.8)).disc(0, -.25, .14, 0)
    return s.im

# ---------------------------------------------------------------- worked metal

def soft(m, r): return np.asarray(Image.fromarray(np.uint8(np.clip(m, 0, 1) * 255)).filter(ImageFilter.GaussianBlur(r)), float) / 255
def grown(m, r): return np.asarray(Image.fromarray(np.uint8(np.clip(m, 0, 1) * 255)).filter(ImageFilter.MaxFilter(2 * r + 1)), float) / 255
def noise(h, w, cell, seed):
    g = np.random.default_rng(seed).random((max(2, int(h / cell[0]) + 2), max(2, int(w / cell[1]) + 2))); return np.asarray(Image.fromarray(np.uint8(g * 255)).resize((w, h), Image.BICUBIC), float) / 255
def ramp(v, stops):
    v = np.clip(v, 0, 1); x = [s[0] for s in stops]; return np.stack([np.interp(v, x, [s[1][k] / 255 for s in stops]) for k in range(3)], -1)
GOLD = [(0, (58, 24, 16)), (.25, (122, 62, 28)), (.5, (201, 132, 58)), (.72, (246, 205, 122)), (1, (255, 248, 218))]
def light(height, power=9):
    """Light from the upper left on a relief."""
    gy, gx = np.gradient(height); return (-gx * .6 - gy * .8) * -power
def lay(base, colour, a): base[..., :3] = base[..., :3] * (1 - a[..., None]) + colour * a[..., None]; base[..., 3] = base[..., 3] + a * (1 - base[..., 3])

def metal(mask, rise=5):
    """A sign as a raised piece of gold with an ink line and a shadow. Returns colours with alpha."""
    h, w = mask.shape; out = np.zeros((h, w, 4)); out[..., :3] = (.05, .02, .03); y = np.linspace(1, 0, h)[:, None]
    relief = soft(mask, rise) * .6 + soft(mask, rise * .4) * .4; shine = -light(relief, 11)
    shade = np.roll(soft(grown(mask, 5), 7), (8, 5), (0, 1)) * .75; out[..., 3] = shade; lay(out, np.array([.07, .025, .03]), soft(grown(mask, 6), 1.2))
    lay(out, ramp(.60 + .62 * (y - .5) + shine * .70 + (noise(h, w, (3, 60), 4) - .5) * .02, GOLD), mask); return out

def panel(w, h, lit=0, red=0, seed=1, hole=0):
    """A straight plate of dark lacquer with a worked gold edge and stepped corners. lit: the edge glows; red: red lacquer; hole: only the frame."""
    y, x = np.mgrid[0:h, 0:w].astype(float); d = np.minimum(np.minimum(x, w - 1 - x), np.minimum(y, h - 1 - y)); v = y / h; out = np.zeros((h, w, 4)); inside = np.clip(d - 3, 0, 1)
    grain = (noise(h, w, (2, 90), seed) - .5) * .035 + (noise(h, w, (60, 80), seed + 1) - .5) * .05; low = np.clip((v - .35) / .65, 0, 1) ** 2; mid = 1 - np.abs(x / w - .5) * 1.5
    if red: c = ramp(.62 - v * .55 + grain * 2.2 + .18 * np.exp(-((v - .14) / .07) ** 2), [(0, (70, 6, 14)), (.35, (142, 14, 22)), (.65, (206, 34, 30)), (1, (246, 96, 58))])
    else: c = ramp(.30 - .14 * v + grain * 1.6 + .10 * np.exp(-((v - .10) / .06) ** 2), [(0, (14, 8, 12)), (.3, (38, 22, 28)), (.6, (74, 40, 42)), (1, (130, 70, 60))]) + low[..., None] * np.clip(mid, 0, 1)[..., None] * np.array([.17, .030, .012])
    c = c * (.55 + .45 * np.clip((d - 22) / 46, 0, 1))[..., None]                     # darker towards the edge, so the plate looks sunk in
    lay(out, c, inside * (0 if hole else 1))
    # the edge: a raised band, an ink gap, a thin inner line, stepped corners
    band = np.clip(np.minimum(d - 5, 20 - d), 0, 1); cx, cy = np.minimum(x, w - 1 - x), np.minimum(y, h - 1 - y)
    step = np.clip(np.minimum(np.minimum(cx, cy) - 5, np.where((cx < 62) & (cy < 62), 1e3, -1)), 0, 1) * np.clip(np.minimum(66 - np.maximum(cx, cy), 32 - np.minimum(cx, cy)), 0, 1)
    gem = np.clip(12 - (np.abs(cx - 46) + np.abs(cy - 46)), 0, 1); line = np.clip(np.minimum(d - 27, 30.5 - d), 0, 1) * ((cx > 66) | (cy > 66)); gold = np.maximum(np.maximum(band, step), np.maximum(gem, line))
    lay(out, np.array([.035, .015, .02]), np.clip(soft(grown(gold, 4), 1.4) * 1.2, 0, 1) * np.clip(d, 0, 1)); relief = soft(gold, 4) * .55 + soft(gold, 1.6) * .45; shine = -light(relief, 7)
    tone = .40 + .20 * (1 - v) + shine * .8 + (noise(h, w, (2, 40), seed + 5) - .5) * .10 + .14 * np.sin((x + y) / 90) + .22 * lit; stops = [(0, (92, 26, 8)), (.3, (206, 82, 20)), (.6, (255, 176, 62)), (1, (255, 250, 214))] if lit else GOLD
    lay(out, ramp(tone, stops), gold); lay(out, np.array([.75, .08, .06]) if not lit else np.array([1, .95, .7]), np.clip(7 - (np.abs(cx - 46) + np.abs(cy - 46)), 0, 1)); return out

def bar(w, h, stops, seed):
    """The filling of a bar: glossy, with streaks."""
    y, x = np.mgrid[0:h, 0:w].astype(float); v = y / h; out = np.zeros((h, w, 4)); s = noise(h, w, (h / 3, 70), seed); out[..., :3] = ramp(.62 - .50 * v + .30 * np.exp(-((v - .24) / .10) ** 2) + (s - .5) * .22, stops); out[..., 3] = 1; return out

def frames():
    sheet = np.zeros((2048, 2048, 4)); C = 512
    def put(i, a, dx=0, dy=0): y, x = i // 4 * C + dy, i % 4 * C + dx; sheet[y:y + a.shape[0], x:x + a.shape[1]] = a
    put(0, panel(C, C)); put(1, panel(C, C, lit=1, seed=9)); put(2, panel(C, C, red=1, seed=17)); put(3, panel(C, C, hole=1, seed=23)); put(4, panel(C, C, lit=1, hole=1, seed=29))
    # bars, one below the other in field 5, 512 x 64 each: trough, health, low health, mana, light, fire
    y, x = np.mgrid[0:64, 0:C].astype(float); t = np.zeros((64, C, 4)); t[..., :3] = ramp(.15 + .55 * (y / 64) ** 2, [(0, (6, 4, 8)), (1, (48, 34, 42))]); t[..., 3] = 1; put(5, t)
    for k, stops in enumerate(([(0, (14, 74, 26)), (.35, (52, 158, 44)), (.65, (134, 222, 74)), (1, (236, 255, 190))], [(0, (92, 8, 12)), (.35, (196, 26, 26)), (.65, (255, 98, 58)), (1, (255, 226, 190))], [(0, (14, 38, 112)), (.35, (28, 98, 206)), (.65, (72, 178, 255)), (1, (222, 248, 255))], [(0, (190, 150, 96)), (1, (255, 246, 220))], [(0, (120, 20, 8)), (.35, (226, 78, 18)), (.65, (255, 176, 56)), (1, (255, 250, 206))])): put(5, bar(C, 64, stops, 40 + k), 0, 64 * (k + 1))
    # a soft light behind a straight box, a shadow, ember glow behind a portrait
    y, x = np.mgrid[0:C, 0:C].astype(float); d = np.minimum(np.minimum(x, C - 1 - x), np.minimum(y, C - 1 - y)); g = np.ones((C, C, 4)); g[..., 3] = np.clip(d / 96, 0, 1) ** 2.2; put(6, g)
    r = np.hypot((x - 256) / 256, (y - 330) / 300); n = noise(C, C, (70, 70), 61) * .6 + noise(C, C, (26, 26), 62) * .4; e = np.zeros((C, C, 4)); e[..., :3] = ramp(.78 - r * .72 + (n - .5) * .34, [(0, (22, 6, 14)), (.3, (74, 10, 20)), (.6, (164, 34, 24)), (.85, (232, 104, 44)), (1, (255, 190, 104))]); e[..., 3] = 1; put(7, e)
    # stick: ring and knob
    r = np.hypot(x - 255.5, y - 255.5); ring = np.clip(np.minimum(r - 214, 240 - r), 0, 1); a = 45; 
    for k in range(4): w = k * math.pi / 2; px, py = 255.5 + 200 * math.cos(w), 255.5 + 200 * math.sin(w); ring = np.maximum(ring, np.clip(16 - (np.abs(x - px) + np.abs(y - py)), 0, 1))
    m = metal(ring, 4); under = np.zeros((C, C, 4)); under[..., :3] = (.05, .02, .03); under[..., 3] = np.clip(216 - r, 0, 1) * .42; al = m[..., 3:]; under[..., :3] = under[..., :3] * (1 - al) + m[..., :3] * al; under[..., 3] = np.maximum(under[..., 3], m[..., 3]); put(8, under)
    disc = np.clip(238 - r, 0, 1); k = metal(disc * np.clip(r - 196, 0, 1), 5); red = ramp(.75 - r / 300 - (y - 256) / 900, [(0, (60, 6, 12)), (.5, (176, 26, 26)), (1, (255, 140, 80))]); inner = np.clip(200 - r, 0, 1); lay(k, red, inner); f = np.asarray(draw("burn").resize((230, 230), Image.LANCZOS), float) / 255; fm = np.zeros((C, C)); fm[141:371, 141:371] = f; fl = metal(fm, 5); k[..., :3] = k[..., :3] * (1 - fl[..., 3:]) + fl[..., :3] * fl[..., 3:]; put(9, k)
    # an ornament line that thins out to both sides, with a stone in the middle
    y, x = np.mgrid[0:128, 0:C].astype(float); o = np.clip(3.4 * (1 - np.abs(x - 256) / 256) ** .7 - np.abs(y - 64) + .5, 0, 1); o = np.maximum(o, np.clip(22 - np.abs(x - 256) - np.abs(y - 64), 0, 1)); 
    for s in (-1, 1): o = np.maximum(o, np.clip(9 - np.abs(x - 256 - s * 40) - np.abs(y - 64), 0, 1))
    put(10, metal(o, 3)); return sheet

def save(a, path): Image.fromarray(np.uint8(np.clip(a, 0, 1) * 255 + .5), "RGBA").save(path)

if __name__ == "__main__":
    here = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); os.makedirs(here + "/Assets/UI", exist_ok=True); out = np.zeros((2048, 2048, 4)); out[..., :3] = (.05, .02, .03)
    for i, n in enumerate(NAMES): out[i // 8 * 256:i // 8 * 256 + 256, i % 8 * 256:i % 8 * 256 + 256] = metal(np.asarray(draw(n).resize((256, 256), Image.LANCZOS), float) / 255)
    out[1792:, 1792:] = 1                                     # the last field is plain white
    f = frames(); save(out, here + "/Assets/UI/icons.png"); save(f, here + "/Assets/UI/frames.png")
    look = Image.new("RGBA", (2048, 1024), (52, 74, 60, 255)); look.alpha_composite(Image.open(here + "/Assets/UI/icons.png").resize((1024, 1024), Image.LANCZOS)); look.alpha_composite(Image.open(here + "/Assets/UI/frames.png").resize((1024, 1024), Image.LANCZOS), (1024, 0)); look.save(here + "/Logs/look.png")
