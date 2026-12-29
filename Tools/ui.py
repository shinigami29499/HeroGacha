"""Draws the signs and squared numbers of the screen, white on clear (Assets/UI/icons.png, 8 x 8 fields of 256 px; the signs of the menus: Assets/Game/Resources/menu-signs.png, 8 x 4), and the light ground of the hero page (Assets/UI/page.png).
Plates, lines and glows are not painted but worked out by Assets/Game/Slab.shader. The order of NAMES must be the same as in Assets/Game/Hud.cs; the numbers follow from field 50 on."""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
NAMES = "warrior knight assassin mage ranger healer supporter melee range support pause play again heroes back auto snapped skull cracked fist dome step dragon hammer taunt wall fangs vanish hunt ball burn rain arrow leap eye storm light heart aura rebirth spark song inner bless health power guard pace reach lock".split()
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
def sword(s, broken=False):
    """A broad sword, point to the upper right, readable at 15 points."""
    t = Sheet(); grip = lambda: t.line((-.44, -.36), (.44, -.36), w=.24).line((0, -.40), (0, -.92), w=.24)
    if not broken: t.poly((-.19, -.36), (.19, -.36), (.19, .70), (0, 1.06), (-.19, .70)); grip()
    else: t.poly((-.21, -.36), (.21, -.36), (.21, .20), (.07, .10), (-.03, .46), (-.21, .34)); grip(); t.poly((.12, .66), (.24, .34), (.36, .50), (.54, .36), (.54, .74), (.33, 1.10))
    t.turn(-45); s.im.paste(255, (0, 0), t.im); s.d = ImageDraw.Draw(s.im); return s
def heart(s, x, y, k, c=255): return s.poly(*[(x + k * .062 * 16 * math.sin(t) ** 3, y + k * .062 * (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t))) for t in [i * math.tau / 80 for i in range(80)]], c=c)
def arrow(s, a, x=0, y=0, k=1):
    f = lambda u, v: (x + k * (u * math.cos(R(a)) - v * math.sin(R(a))), y + k * (u * math.sin(R(a)) + v * math.cos(R(a))))
    return s.line(f(-.8, 0), f(.5, 0), w=.11 * k).poly(f(.95, 0), f(.42, .28), f(.55, 0), f(.42, -.28)).line(f(-.8, 0), f(-1, .2), w=.08 * k).line(f(-.8, 0), f(-1, -.2), w=.08 * k)
def dragon(s):
    s.line(*[(.62 * math.sin(t * 5.2 + .5) * (1 - .35 * t) - .05, .52 - 1.5 * t) for t in [i / 50 for i in range(51)]], w=.24)
    return s.poly((-.05, .95), (.35, .98), (.85, .62), (.92, .38), (.50, .46), (.80, .22), (.42, .24), (.05, .38), (-.25, .62), (-.55, .98), (-.30, .52), (-.62, .55), (-.15, .30)).disc(.38, .68, .065, 0)
MENU = "home mail tasks bag shop gear book cards ticket gem coin star check plus flag raise news water ice dark".split()
def menu(n):
    s = Sheet()
    if n == "home": s.poly((0, .98), (1, .08), (.68, .08), (.68, -.9), (.2, -.9), (.2, -.3), (-.2, -.3), (-.2, -.9), (-.68, -.9), (-.68, .08), (-1, .08))
    elif n == "mail": s.poly((-.95, .65), (.95, .65), (.95, -.65), (-.95, -.65)).line((-.95, .65), (0, -.08), (.95, .65), w=.13, c=0)
    elif n == "tasks": s.poly((-.7, .72), (.7, .72), (.7, -.92), (-.7, -.92)).poly((-.34, .97), (.34, .97), (.34, .55), (-.34, .55)).line((-.38, -.2), (-.1, -.48), (.42, .12), w=.17, c=0)
    elif n == "bag": s.ring(0, .38, .38, .16, 0, 180).poly((-.66, .42), (.66, .42), (.88, -.9), (-.88, -.9))
    elif n == "shop":
        s.poly((-.82, .92), (.82, .92), (1, .34), (-1, .34)); [s.disc(x, .34, .25) for x in (-.75, -.25, .25, .75)]
        s.poly((-.76, -.02), (.76, -.02), (.76, -.92), (-.76, -.92)).poly((-.22, -.32), (.22, -.32), (.22, -.92), (-.22, -.92), c=0)
    elif n == "gear":
        for i in range(8): a = R(i * 45); c, d = math.cos(a), math.sin(a); s.line((.45 * c, .45 * d), (.82 * c, .82 * d), w=.28)
        s.disc(0, 0, .66).disc(0, 0, .3, 0)
    elif n == "book":
        for k in (-1, 1): s.poly((k * .06, .62), (k * .42, .82), (k * .95, .72), (k * .95, -.62), (k * .46, -.56), (k * .06, -.82))
    elif n == "cards":
        s.poly((-.92, .52), (-.14, .86), (.34, -.6), (-.44, -.92), c=150).poly((-.3, .86), (.8, .86), (.8, -.86), (-.3, -.86)).line((-.3, .86), (-.3, -.86), w=.08, c=0).star(.25, 0, .44, 4, .34, c=0)
    elif n == "ticket": s.poly((-.95, .6), (.95, .6), (.95, -.6), (-.95, -.6)).disc(-.95, 0, .22, 0).disc(.95, 0, .22, 0); [s.line((.34, y), (.34, y - .08), w=.12, c=0) for y in (.42, .08, -.26)]
    elif n == "gem": s.poly((-.5, .82), (.5, .82), (.95, .28), (0, -.92), (-.95, .28)).line((-.95, .28), (.95, .28), w=.07, c=0).line((-.5, .82), (-.34, .28), (0, -.92), (.34, .28), (.5, .82), w=.07, c=0)
    elif n == "coin": s.disc(0, 0, .92).disc(0, 0, .66, 0).disc(0, 0, .52).line((0, .28), (0, -.28), w=.16, c=0)
    elif n == "star": s.star(0, -.04, .98, 5, .45)
    elif n == "check": s.line((-.72, -.02), (-.2, -.54), (.74, .5), w=.3)
    elif n == "plus": s.line((0, .66), (0, -.66), w=.3).line((-.66, 0), (.66, 0), w=.3)
    elif n == "flag": s.line((-.64, .9), (-.64, -.9), w=.18).poly((-.54, .86), (.84, .86), (.84, -.04), (-.54, -.04))
    elif n == "water":          # a drop with a glint: the element of Lielle
        s.disc(0, -.32, .62).poly((0, 1), (.13, .66), (.34, .30), (.535, 0), (-.535, 0), (-.34, .30), (-.13, .66)); s.line(*[(.36 * math.cos(R(a)), -.32 + .36 * math.sin(R(a))) for a in range(190, 266, 5)], w=.13, c=0)
    elif n == "ice":          # three crystals out of one foot: the element ice (straight points, no branches, so no chevrons)
        s.poly((-.24, -.92), (-.24, .56), (0, 1), (.24, .56), (.24, -.92)).line((0, .5), (0, -.92), w=.07, c=0)
        for k in (-1, 1): s.poly((k * .34, -.92), (k * .42, .02), (k * .92, .34), (k * .86, -.24), (k * .66, -.92))
    elif n == "dark":          # a sickle moon with one small star: the element dark
        s.disc(-.08, -.04, .9).disc(.34, .20, .74, 0).star(.52, .12, .30, 4, .36)
    elif n == "raise": s.line((0, .3), (0, -.82), w=.3).poly((0, .98), (.72, .18), (-.72, .18))
    elif n == "news": s.poly((-.92, .78), (.62, .78), (.62, -.78), (-.92, -.78)).poly((.7, .4), (.94, .4), (.94, -.6), (.7, -.76)); [s.line((-.66, y), (.36, y), w=.11 if y < .3 else .22, c=0) for y in (.42, -.06, -.36, -.56)]
    return s.im
def draw(n):
    s = Sheet()
    if n == "warrior": fist(s, .0, -.12, .85); s.flame(-.55, .52, .34).flame(.0, .66, .36).flame(.5, .52, .34)
    elif n == "knight": shield(s); shield(s, .74, 0); shield(s, .58); s.line((0, .45), (0, -.45), w=.12, c=0).line((-.32, .12), (.32, .12), w=.12, c=0)
    elif n == "assassin": blade(s, 40); blade(s, -40)
    elif n == "mage": s.ring(0, 0, .80, .10).flame(0, .02, .58); [s.disc(.80 * math.cos(R(a)), .80 * math.sin(R(a)), .13) for a in (45, 135, 225, 315)]
    elif n == "ranger": s.ring(-.45, 0, .95, .12, -62, 62).line((0, .84), (0, -.84), w=.05); arrow(s, 0, 0, 0, .95)
    elif n == "healer": heart(s, 0, -.02, .92); s.line((0, .34), (0, -.38), w=.2, c=0).line((-.36, -.02), (.36, -.02), w=.2, c=0)
    elif n == "supporter": s.star(0, .28, .66, 5, .45).line((-.62, -.62), (.62, -.62), w=.16).line((-.34, -.90), (.34, -.90), w=.16)          # a star on two straight steps: no chevrons anywhere (owner)
    elif n == "melee": blade(s, 45); blade(s, -45)
    elif n == "range": s.ring(0, 0, .62, .11).disc(0, 0, .16); [s.line((.5 * x, .5 * y), (.95 * x, .95 * y), w=.11) for x, y in ((1, 0), (-1, 0), (0, 1), (0, -1))]
    elif n == "support": s.line((0, .7), (0, -.7), w=.42).line((-.7, 0), (.7, 0), w=.42)
    elif n == "pause": [s.line((-.72, y), (.72, y), w=.17) for y in (.5, 0, -.5)]          # the menu
    elif n == "play": s.poly((-.5, .8), (.85, 0), (-.5, -.8))
    elif n == "again": s.ring(0, 0, .62, .17, 60, 360).poly((.30, .98), (.92, .62), (.28, .22))
    elif n == "heroes": s.disc(0, .42, .32).poly((-.55, -.75), (-.45, -.15), (0, .02), (.45, -.15), (.55, -.75)).disc(-.68, .28, .2).disc(.68, .28, .2).poly((-1, -.55), (-.92, -.12), (-.62, .0), (-.62, -.55)).poly((1, -.55), (.92, -.12), (.62, .0), (.62, -.55))
    elif n == "back": s.line((-.3, 0), (.85, 0), w=.24).poly((-.95, 0), (-.18, .66), (-.18, -.66))          # an arrow with a shaft: no chevrons anywhere (owner)
    elif n == "auto": s.ring(0, 0, .72, .14, 20, 160).ring(0, 0, .72, .14, 200, 340).poly((-1, .32), (-.42, .36), (-.72, -.12)).poly((1, -.32), (.42, -.36), (.72, .12)).poly((-.16, .28), (.32, 0), (-.16, -.28))
    elif n == "snapped": sword(s, True)          # less attack: the sword of "power", its upper half broken off and slipped aside
    elif n == "skull": s.disc(0, .18, .66).poly((-.38, -.2), (.38, -.2), (.34, -.78), (-.34, -.78)).disc(-.26, .12, .17, 0).disc(.26, .12, .17, 0).poly((0, -.08), (.10, -.28), (-.10, -.28), c=0).line((-.12, -.55), (-.12, -.8), w=.05, c=0).line((.12, -.55), (.12, -.8), w=.05, c=0)
    elif n == "cracked":          # less defense: the shield of "guard", burst into three pieces
        shield(s); s.line((.34, 1.05), (.10, .56), (.26, .36), (-.06, .02), (.12, -.20), (-.10, -.52), (.02, -1.05), w=.20, c=0).line((-.06, .02), (-.34, .10), (-.46, -.10), (-.95, -.02), w=.17, c=0)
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
    elif n == "bless": s.star(-.22, -.14, .80); s.star(.56, .56, .44); s.star(.52, -.66, .30)
    elif n == "health": heart(s, 0, 0, 1)
    elif n == "power": sword(s)
    elif n == "guard": shield(s)
    elif n == "pace": [s.line((-.8 + .1 * i, y), (.4 + .1 * i, y), w=.16) for i, y in enumerate((.45, 0, -.45))]; s.disc(.8, 0, .16)
    elif n == "reach": arrow(s, 0); 
    elif n == "lock": s.ring(0, .25, .42, .15, 0, 180).poly((-.65, .2), (.65, .2), (.65, -.8), (-.65, -.8)).disc(0, -.25, .14, 0)
    return s.im

# ---------------------------------------------------------------- squared numbers: one stroke on a grid, 1 wide and 2 high

FIGURES = {"0": [[(.5, 0), (1, 0), (1, 2), (0, 2), (0, 0), (.5, 0)]], "1": [[(.12, 0), (.62, 0), (.62, 2)]], "2": [[(0, 0), (1, 0), (1, 1), (0, 1), (0, 2), (1, 2)]], "3": [[(0, 0), (1, 0), (1, 2), (0, 2)], [(.28, 1), (1, 1)]], "4": [[(0, 0), (0, 1.15), (1, 1.15)], [(1, 0), (1, 2)]],
    "5": [[(1, 0), (0, 0), (0, 1), (1, 1), (1, 2), (0, 2)]], "6": [[(1, 0), (0, 0), (0, 2), (1, 2), (1, 1), (0, 1)]], "7": [[(0, 0), (1, 0), (1, .55), (.45, 1.15), (.45, 2)]], "8": [[(.5, 0), (1, 0), (1, 2), (0, 2), (0, 0), (.5, 0)], [(0, 1), (1, 1)]], "9": [[(0, 2), (1, 2), (1, 0), (0, 0), (0, 1), (1, 1)]],
    "/": [[(.12, 2.05), (.88, -.05)]], "x": [[(.05, .75), (.95, 1.75)], [(.95, .75), (.05, 1.75)]], "+": [[(0, 1), (1, 1)], [(.5, .5), (.5, 1.5)]]}

def figure(c):
    k = 4; im = Image.new("L", (256 * k, 256 * k), 0); d = ImageDraw.Draw(im)
    for path in FIGURES[c]: d.line([((77 + x * 102) * k, (30 + y * 98) * k) for x, y in path], fill=255, width=33 * k, joint="curve")
    for path in FIGURES[c]:                                     # square ends
        for (x, y), (u, v) in ((path[0], path[1]), (path[-1], path[-2])):
            if path[0] == path[-1] or x != u and y != v: continue
            a, b = (77 + x * 102) * k, (30 + y * 98) * k; d.rectangle((a - 16.5 * k, b - 16.5 * k, a + 16.5 * k, b + 16.5 * k), fill=255)
    return im.resize((256, 256), Image.LANCZOS)

def page():
    """Cool white paper with the thin rings and marks of an instrument, warm light from one corner."""
    W, H, k = 1920, 1080, 2; y, x = np.mgrid[0:H, 0:W].astype(float); u = (x / W * .6 + y / H * .4)
    c = np.stack([240 - 24 * u, 241 - 21 * u, 244 - 17 * u], -1); warm = np.exp(-(((x - 180) / 760) ** 2 + ((y - 1000) / 520) ** 2)); c += warm[..., None] * np.array([10, -8, -24]); g = np.random.default_rng(3).normal(0, .8, (H, W, 1)); c += g
    ink = Image.new("L", (W * k, H * k), 0); d = ImageDraw.Draw(ink)
    def ring(cx, cy, r, w, a=0, b=360, v=60): d.arc([(cx - r) * k, (cy - r) * k, (cx + r) * k, (cy + r) * k], a, b, fill=v, width=w)
    for r, w, v in ((150, 2, 40), (300, 2, 70), (312, 8, 36), (420, 2, 60), (560, 2, 44), (575, 2, 30), (760, 3, 34)): ring(290, 560, r, w, v=v)
    for a in range(0, 360, 3): r0, r1 = (420, 436 if a % 15 else 450); d.line([((290 + r * math.cos(R(a))) * k, (560 + r * math.sin(R(a))) * k) for r in (r0, r1)], fill=60, width=2)
    for a, b in ((20, 75), (200, 250)): ring(290, 560, 500, 14, a, b, 34)
    for px in range(60, W, 120):
        for py in range(60, H, 120): d.line([(px * k - 8, py * k), (px * k + 8, py * k)], fill=44, width=2); d.line([(px * k, py * k - 8), (px * k, py * k + 8)], fill=44, width=2)
    d.line([(0, 118 * k), (W * k, 118 * k)], fill=46, width=2)
    a = np.asarray(ink.resize((W, H), Image.LANCZOS), float)[..., None] / 255; c = c * (1 - a) + np.array([92, 100, 116]) * a; return Image.fromarray(np.uint8(np.clip(c, 0, 255)))

if __name__ == "__main__":
    here = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); os.makedirs(here + "/Assets/UI", exist_ok=True); mask = Image.new("L", (2048, 2048), 0)
    for i, n in enumerate(NAMES): mask.paste(draw(n).resize((256, 256), Image.LANCZOS), (i % 8 * 256, i // 8 * 256))
    assert len(NAMES) <= 50
    for i, c in enumerate("0123456789/x+"): mask.paste(figure(c), ((50 + i) % 8 * 256, (50 + i) // 8 * 256))
    signs = Image.new("L", (2048, 1024), 0)
    for i, n in enumerate(MENU): signs.paste(menu(n).resize((256, 256), Image.LANCZOS), (i % 8 * 256, i // 8 * 256))
    sheet = Image.new("RGBA", signs.size, (255, 255, 255, 0)); sheet.putalpha(signs); sheet.save(here + "/Assets/Game/Resources/menu-signs.png")
    mask.paste(255, (1792, 1792, 2048, 2048)); out = Image.new("RGBA", mask.size, (255, 255, 255, 0)); out.putalpha(mask); out.save(here + "/Assets/UI/icons.png"); page().save(here + "/Assets/UI/page.png")
    look = Image.new("RGBA", (2900, 1024), (40, 44, 52, 255)); look.alpha_composite(out.resize((1024, 1024), Image.LANCZOS)); look.paste(page().resize((1820, 1024)), (1050, 0)); look.save(here + "/Logs/look.png")
