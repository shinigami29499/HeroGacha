"""The parts every screen drawing is made of (Design/UI.md). Pictures are 2340 x 1080, the owner's phone in the game's units.
A screen is a function that returns HTML; render(name, body) writes <pictures>/<name>.png with headless Chrome.
Art: the project's own cards in D:/AnimeArt/HeroGacha/interface/mock/art (720 x 1008, from the design lead) and Assets/Art."""
import subprocess, pathlib, tempfile
from PIL import Image

HERE = pathlib.Path(__file__).resolve().parent
PROJECT = HERE.parents[1]
STORE = pathlib.Path('D:/AnimeArt/HeroGacha/interface')
ART = STORE / 'mock/art'
OUT = STORE / 'pictures/ui2'
WORK = pathlib.Path(tempfile.gettempdir()) / 'herogacha-ui'
CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe'
W, H = 2340, 1080

INK, LEAD, HAIR, FIRE, PAPER, WHITE = '#1c1f26', '#6b7380', '#c3c8d0', '#ff8021', '#eef0f2', '#ffffff'
EMBER, DAWN, TIDE = '#e4501c', '#c8931a', '#2b78c5'          # the elements: fire, light, water
GOOD = '#2f9e5b'

def url(p): return pathlib.Path(p).as_uri()

# ---- the signs of the game's own sheet, tinted
NAMES = ('warrior knight assassin mage ranger healer supporter melee range support pause play again heroes back auto speed skull stick fist '
         'dome step dragon hammer taunt wall fangs vanish hunt ball burn rain arrow leap eye storm light heart aura rebirth spark song inner bless health power guard pace reach lock').split()
_sheet = None
def sheet_sign(name, colour):
    global _sheet
    WORK.mkdir(parents=True, exist_ok=True)
    out = WORK / f'{name}-{colour[1:]}.png'
    if not out.exists():
        _sheet = _sheet or Image.open(PROJECT / 'Assets/UI/icons.png').convert('RGBA')
        cell = _sheet.width // 8; i = NAMES.index(name)
        a = _sheet.crop((i % 8 * cell, i // 8 * cell, (i % 8 + 1) * cell, (i // 8 + 1) * cell)).getchannel('A')
        rgb = tuple(int(colour[k:k + 2], 16) for k in (1, 3, 5))
        pic = Image.new('RGBA', a.size, rgb + (0,)); pic.putalpha(a); pic.resize((192, 192)).save(out)
    return out

# ---- signs the sheet does not have yet, drawn here as SVG paths on a 48 grid (filled, one style)
SVG = {
    'home':   '<path d="M24 6 4 23h6v19h11V30h6v12h11V23h6z"/>',
    'mail':   '<path d="M5 11h38v26H5z M8 14l16 13 16-13" fill-rule="evenodd" stroke="currentColor"/><path d="M5 11l19 15 19-15z" fill="none" stroke="var(--under)" stroke-width="3.5"/>',
    'bag':    '<path d="M16 14v-2a8 8 0 0 1 16 0v2h8l3 28H5l3-28zm4 0h8v-2a4 4 0 0 0-8 0z" fill-rule="evenodd"/>',
    'tasks':  '<path d="M12 8h7v-3h10v3h7a3 3 0 0 1 3 3v30a3 3 0 0 1-3 3H12a3 3 0 0 1-3-3V11a3 3 0 0 1 3-3zm3 14 0 0z"/><path d="M15 27l6 6 12-13" fill="none" stroke="var(--under)" stroke-width="5"/>',
    'shop':   '<path d="M6 8h36l3 11a7 7 0 0 1-7 6 7 7 0 0 1-7-4 7 7 0 0 1-14 0 7 7 0 0 1-7 4 7 7 0 0 1-7-6z"/><path d="M9 28h30v14H29v-9H19v9H9z"/>',
    'gear':   '<path fill-rule="evenodd" d="M20.6 4h6.8l1 6 3.6 1.5 5-3.6 4.8 4.8-3.6 5 1.5 3.6 6 1v6.8l-6 1-1.5 3.6 3.6 5-4.8 4.8-5-3.6-3.6 1.5-1 6h-6.8l-1-6-3.6-1.5-5 3.6-4.8-4.8 3.6-5-1.5-3.6-6-1v-6.8l6-1 1.5-3.6-3.6-5 4.8-4.8 5 3.6 3.6-1.5zM24 17a7 7 0 1 0 0 14 7 7 0 0 0 0-14z"/>',
    'book':   '<path d="M4 9c8-3 14-1 19 3v30c-5-4-11-5-19-3zM44 9c-8-3-14-1-19 3v30c5-4 11-5 19-3z"/>',
    'cards':  '<path d="M9 10l20-5 8 30-20 5z" opacity=".45"/><path d="M18 9h23v34H18z"/><path d="M29.5 17l2.6 6.4 6.4 2.6-6.4 2.6-2.6 6.4-2.6-6.4-6.4-2.6 6.4-2.6z" fill="var(--under)"/>',
    'ticket': '<path fill-rule="evenodd" d="M4 13h40v8a3 3 0 0 0 0 6v8H4v-8a3 3 0 0 0 0-6zm26 3v4h4v-4zm0 8v4h4v-4zm0 8v3h4v-3z"/>',
    'gem':    '<path d="M13 7h22l9 12-20 23L4 19z"/><path d="M4 19h40M17 19l7 20 7-20M13 7l4 12 7-12 7 12 4-12" fill="none" stroke="var(--under)" stroke-width="2.2"/>',
    'coin':   '<circle cx="24" cy="24" r="19"/><circle cx="24" cy="24" r="12" fill="none" stroke="var(--under)" stroke-width="3"/><path d="M24 17v14" stroke="var(--under)" stroke-width="4"/>',
    'star':   '<path d="M24 4l6 13.6 14.8 1.5-11 10 3 14.6L24 36.3 11.2 43.7l3-14.6-11-10L18 17.6z"/>',
    'check':  '<path d="M8 25l11 11 21-23" fill="none" stroke="currentColor" stroke-width="7"/>',
    'plus':   '<path d="M20 8h8v12h12v8H28v12h-8V28H8v-8h12z"/>',
    'flag':   '<path d="M9 4h5v40H9z"/><path d="M16 7h25l-7 10 7 10H16z"/>',
    'up':     '<path d="M24 5l15 17h-9v21H18V22H9z"/>',
    'news':   '<path fill-rule="evenodd" d="M5 9h32v30H8a3 3 0 0 1-3-3zm5 6v7h22v-7zm0 12v3h22v-3zm0 6v2h14v-2z"/><path d="M39 17h4v19a3 3 0 0 1-4 3z"/>',
    'play':   '<path d="M13 7l28 17-28 17z"/>',
    'info':   '<path fill-rule="evenodd" d="M24 4a20 20 0 1 0 0 40 20 20 0 0 0 0-40zm-3 9h6v6h-6zm0 10h6v13h-6z"/>',
}
def sign(x, y, s, name, colour=INK, under=WHITE):
    """A sign s wide at x,y. under: the colour behind it, for the cuts inside."""
    if name in SVG:
        return box(x, y, s, s, f'color:{colour};--under:{under}', f'<svg viewBox="0 0 48 48" width="{s}" height="{s}" fill="currentColor">{SVG[name]}</svg>')
    return box(x, y, s, s, f'background:url(&quot;{url(sheet_sign(name, colour))}&quot;) center/contain no-repeat')

# ---- shapes and words
def cut(c): return f'clip-path:polygon({c}px 0,calc(100% - {c}px) 0,100% {c}px,100% calc(100% - {c}px),calc(100% - {c}px) 100%,{c}px 100%,0 calc(100% - {c}px),0 {c}px);'
def box(x, y, w, h, css='', inner=''): return f'<div style="position:absolute;left:{x}px;top:{y}px;width:{w}px;height:{h}px;{css}">{inner}</div>'
def text(x, y, w, h, t, size, colour=INK, al='flex-start', weight='b', extra=''):
    return box(x, y, w, h, f'display:flex;align-items:center;justify-content:{al};font:{size}px/1.18 {weight};color:{colour};white-space:nowrap;{extra}', f'<span>{t}</span>')
def para(x, y, w, t, size, colour=INK, weight='m', lh=1.34, al='left'):
    return f'<div style="position:absolute;left:{x}px;top:{y}px;width:{w}px;font:{size}px/{lh} {weight};color:{colour};text-align:{al}">{t}</div>'
def standin(t): return f'<span style="border-bottom:3px dotted #c2327f">{t}</span>'          # a value or rule that is not decided
def shadow(x, y, w, h, r=18, dark=.22): return box(x, y + 8, w, h, f'background:rgba(16,18,34,{dark});filter:blur(12px);border-radius:{r}px')
def plate(x, y, w, h, fill=WHITE, c=18, lift=True, inner=''):
    return (shadow(x, y, w, h, c) if lift else '') + box(x, y, w, h, f'background:{fill};{cut(c)}', inner)
def pill(x, y, w, h, t, colour=INK, fill=WHITE, size=28, lift=False):
    return (shadow(x, y, w, h, h // 2) if lift else '') + box(x, y, w, h, f'background:{fill};border-radius:{h // 2}px') + text(x, y, w, h, t, size, colour, 'center')
def dot(x, y, s=26, t=''):
    """The mark that something waits: a small orange square set on its point, never a chevron."""
    d = box(x, y, s, s, f'background:{FIRE};transform:rotate(45deg);box-shadow:0 0 0 4px {WHITE}')
    return d + (text(x, y, s, s, t, int(s * .62), WHITE, 'center') if t else '')
def bar(x, y, w, h, share, fill=FIRE, back='#dfe2e7'):
    return box(x, y, w, h, f'background:{back}') + box(x, y, int(w * share), h, f'background:{fill}')

# ---- the art
def art(x, y, w, h, path, pos='50% 0', fit='cover', extra=''):
    return box(x, y, w, h, f'background:url(&quot;{url(path)}&quot;) {pos}/{fit} no-repeat;{extra}')
def card(who): return ART / f'{who}.jpg'          # lin, celestia, lielle
def face(x, y, s, who, c=12, ring=None):
    """A head and shoulders cut from the card."""
    at = {'lin': (330, 250, 300), 'celestia': (330, 235, 300), 'lielle': (340, 230, 320)}[who]          # centre and width of the crop, in card pixels
    cx, cy, cw = at; k = s / cw
    pic = box(0, 0, s, s, f'background:url(&quot;{url(card(who))}&quot;) {-(cx - cw / 2) * k:.1f}px {-(cy - cw / 2) * k:.1f}px/{720 * k:.1f}px {1008 * k:.1f}px no-repeat')
    frame = box(x - 4, y - 4, s + 8, s + 8, f'background:{ring};{cut(c)}') if ring else ''
    return frame + box(x, y, s, s, cut(c - 3 if ring else c), pic)

# ---- what every screen shares
def ground(): return art(0, 0, W, H, PROJECT / 'Assets/UI/page.png', '0 0', '100% 100%')
def footnote(t='Drawing, not the running game. Dotted underline: a stand-in, the rule is not decided. All words are placeholders for the UI writer.', colour=LEAD, x=40):
    return text(x, 1046, 1600, 28, t, 20, colour, weight='m')

MONEY = (('gem', '#8a5cd8', '1,240'), ('coin', '#d99a12', '36,500'), ('ticket', TIDE, '3'))          # stand-ins: names and kinds are not decided
def money(x, y, kinds=MONEY, dark=False):
    s = ''
    for i, (g, col, n) in enumerate(kinds):
        px = x + i * 196
        s += pill(px, y, 180, 64, '', INK, 'rgba(20,22,30,.66)' if dark else WHITE, lift=not dark)
        s += sign(px + 18, y + 12, 40, g, col, under='#2a2d38' if dark else WHITE) + text(px + 60, y, 106, 64, standin(n), 28, WHITE if dark else INK, 'center')
    return s
def top(title, money_kinds=MONEY, home=True, dark=False):
    """The bar of every screen that is not the home screen: back, the name, what is owned, the way home."""
    s = plate(40, 28, 144, 80, INK, 14) + sign(88, 44, 48, 'back', WHITE)
    s += text(214, 28, 700, 80, title, 44, WHITE if dark else INK) + box(214, 102, 56, 6, f'background:{FIRE}') + box(276, 102, 14, 6, f'background:{WHITE if dark else INK}')
    right = W - 40
    if home: right -= 112; s += plate(right, 28, 112, 80, WHITE, 14) + sign(right + 32, 44, 48, 'home', INK)
    if money_kinds: s += money(right - 196 * len(money_kinds) - 8, 36, money_kinds)
    return s

def render(name, body, w=W, h=H):
    OUT.mkdir(parents=True, exist_ok=True); WORK.mkdir(parents=True, exist_ok=True)
    fonts = PROJECT / 'Assets/UI/Fonts'
    face_ = lambda n, f: f'@font-face{{font-family:{n};src:url("{url(fonts / f)}")}}'
    html = WORK / f'{name}.html'
    html.write_text(f'<!doctype html><meta charset=utf-8><style>{face_("b", "Roboto-Bold.ttf")}{face_("m", "Roboto-Medium.ttf")}'
                    f'body{{margin:0;width:{w}px;height:{h}px;overflow:hidden;background:{PAPER}}}svg{{display:block}}</style><body>{body}', encoding='utf-8')
    out = OUT / f'{name}.png'
    subprocess.run([CHROME, '--headless', '--disable-gpu', '--allow-file-access-from-files', '--hide-scrollbars', '--force-device-scale-factor=1',
                    f'--window-size={w},{h}', '--virtual-time-budget=4000', f'--user-data-dir={WORK / "chrome"}', f'--screenshot={out}', url(html)],
                   stderr=subprocess.DEVNULL, timeout=90, check=True)
    print(out)
