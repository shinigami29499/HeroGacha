"""The way to play: chapters, stages, the team before a fight, the fight screen and the two results."""
from kit import *

ARENA, ARENA2 = ART / 'arena.jpg', ART / 'arena2.jpg'
NAME = {'lin': 'Lin', 'celestia': 'Celestia', 'lielle': 'Lielle'}
ELEMENT = {'lin': ('burn', EMBER), 'celestia': ('light', DAWN), 'lielle': ('rain', TIDE)}
CLASS = {'lin': 'warrior', 'celestia': 'healer', 'lielle': 'assassin'}

def veil(a=.55, colour='14,16,28'): return box(0, 0, W, H, f'background:rgba({colour},{a})')
def stars(x, y, got, of=3, s=40, gap=8, off='rgba(120,126,140,.35)'):
    return ''.join(sign(x + i * (s + gap), y, s, 'star', '#ffb020' if i < got else '#8d93a3') for i in range(of))
def button(x, y, w, h, t, main=False, size=44, g=None):
    s = shadow(x, y, w, h, 20) + box(x, y, w, h, f'background:{"linear-gradient(180deg,#ff8c2e,#e75f12)" if main else WHITE};{cut(20)}')
    ink = WHITE if main else INK
    if g: s += sign(x + 40, y + (h - 56) // 2, 56, g, ink, under=FIRE if main else WHITE) + text(x + 110, y, w - 130, h, t, size, ink, 'center')
    else: s += text(x, y, w, h, t, size, ink, 'center')
    return s

def chapters():
    s = ground() + top('Story')
    cards = [(ARENA, 'Chapter 1', 'open', 3, 'now'), (ARENA2, 'Chapter 2', 'locked', 0, ''), (ARENA, 'Chapter 3', 'locked', 0, ''), (ARENA2, 'Chapter 4', 'locked', 0, '')]
    for i, (pic, name, state, done, now) in enumerate(cards):
        x = 60 + i * 565; y = 170; w, h = 535, 800
        s += shadow(x, y, w, h, 26, .3) + box(x, y, w, h, f'background:{INK};{cut(28)}')
        s += box(x, y, w, h, cut(28), art(0, 0, w, h, pic, f'{-i * 300}px 50%', 'cover', '' if state == 'open' else 'filter:grayscale(1) brightness(.5)'))
        s += box(x, y + h - 290, w, 290, f'background:linear-gradient(transparent,rgba(12,13,22,.94) 45%);{cut(28)}')
        s += text(x + 36, y + h - 214, w - 60, 70, standin(name), 60, WHITE)
        if state == 'open':
            s += text(x + 36, y + h - 144, w - 60, 40, standin('3 of 8 stages'), 28, '#d9dce6', weight='m') + bar(x + 36, y + h - 88, w - 72, 14, .375, FIRE, 'rgba(255,255,255,.25)')
            s += pill(x + 28, y + 28, 150, 56, 'Go on', WHITE, FIRE, 30)
        else:
            s += sign(x + w // 2 - 48, y + 300, 96, 'lock', '#ffffff') + text(x + 36, y + h - 144, w - 60, 40, standin('after Chapter ' + str(i)), 28, '#aeb3c2', weight='m')
    s += footnote()
    return s

def stages(chosen=True):
    s = art(0, 0, W, H, ARENA, '50% 50%', 'cover', 'filter:saturate(.8) brightness(.62)') + veil(.25) + top('Chapter 1', dark=True)
    pts = [(150, 760), (380, 560), (640, 700), (880, 470), (1150, 620), (1360, 390)]
    path = 'M' + ' L'.join(f'{x + 70} {y + 70}' for x, y in pts)
    s += f'<svg style="position:absolute;left:0;top:0" width="{W}" height="{H}" fill="none" stroke="rgba(255,255,255,.75)" stroke-width="7" stroke-dasharray="4 22" stroke-linecap="round"><path d="{path}"/></svg>'
    for i, (x, y) in enumerate(pts):
        done, here, boss = i < 2, i == 2, i == 5
        fill = FIRE if here else (WHITE if done else '#3a3f4e')
        if here: s += box(x - 14, y - 14, 168, 168, f'border:5px solid {FIRE};transform:rotate(45deg) scale(.86)')
        s += shadow(x, y, 140, 140, 28, .4) + box(x, y, 140, 140, f'background:{fill};{cut(34)}')
        if done: s += text(x, y + 8, 140, 80, str(i + 1), 60, INK, 'center') + stars(x + 24, y + 86, 3 - i % 2, s=28, gap=4)
        elif here: s += text(x, y, 140, 140, str(i + 1), 72, WHITE, 'center')
        elif boss: s += sign(x + 34, y + 34, 72, 'skull', '#aeb3c2')
        else: s += sign(x + 42, y + 42, 56, 'lock', '#aeb3c2')
        if here: s += pill(x - 20, y + 160, 180, 48, 'You are here', INK, WHITE, 24, True)
    # the chosen stage
    x, y, w, h = 1620, 150, 660, 890
    s += plate(x, y, w, h, PAPER, 26)
    s += box(x + 14, y + 14, w - 28, 130, f'background:{INK};{cut(18)}') + box(x + 14, y + 144, w - 28, 6, f'background:{FIRE}')
    s += text(x + 48, y + 28, 500, 60, standin('Stage 1-3'), 48, WHITE) + text(x + 48, y + 88, 500, 40, standin('Stage name'), 28, '#c9ced6', weight='m')
    s += text(x + 40, y + 180, 300, 40, 'Enemies', 30, LEAD)
    for i, (g, n) in enumerate((('fist', '4'), ('arrow', '2'), ('skull', '1'))):
        bx = x + 40 + i * 150
        s += plate(bx, y + 232, 130, 130, WHITE, 16) + sign(bx + 33, y + 250, 64, g, INK) + text(bx, y + 318, 130, 36, standin('×' + n), 28, LEAD, 'center')
    s += text(x + 40, y + 396, 300, 40, 'Weather', 30, LEAD) + sign(x + 42, y + 448, 56, 'rain', TIDE) + text(x + 112, y + 448, 300, 56, standin('Rain'), 34)
    s += text(x + 40, y + 530, 300, 40, 'Reward', 30, LEAD)
    for i, (g, col, n) in enumerate((('coin', '#d99a12', '800'), ('gem', '#8a5cd8', '20'), ('book', '#2f9e5b', '2'))):
        bx = x + 40 + i * 150
        s += plate(bx, y + 582, 130, 130, WHITE, 16) + sign(bx + 37, y + 598, 56, g, col) + text(bx, y + 664, 130, 36, standin(n), 28, INK, 'center')
    s += button(x + 30, y + h - 140, w - 60, 112, 'Choose team', True, 46, 'melee')
    s += footnote(colour='#d9dce6')
    return s

def before():
    """The team before the fight: who goes, and where they stand."""
    s = ground() + top('Stage 1-3', money_kinds=())
    # the field as the game has it: three columns, the enemy to the right; five places in all
    lanes = (('Back', 'ranged, support', ('celestia',)), ('Middle', 'everybody', ('lielle', 'lin')), ('Front', 'melee', ('lin', 'lin')))
    for i, (label, whom, who_) in enumerate(lanes):
        x = 60 + i * 488
        s += plate(x, 170, 468, 560, 'rgba(255,255,255,.9)', 22)
        s += text(x, 188, 468, 44, label, 34, INK, 'center') + text(x, 232, 468, 32, whom, 24, LEAD, 'center', 'm')
        for j, who in enumerate(who_):
            y = 290 + j * 210
            s += plate(x + 24, y, 420, 190, WHITE, 16, True) + face(x + 40, y + 15, 160, who, 14, ELEMENT[who][1])
            s += text(x + 224, y + 24, 210, 46, NAME[who], 38) + sign(x + 224, y + 84, 40, CLASS[who], INK) + sign(x + 278, y + 84, 40, ELEMENT[who][0], ELEMENT[who][1])
            s += text(x + 224, y + 132, 210, 34, standin('Lv. ' + {'lin': '12', 'celestia': '9', 'lielle': '1'}[who]), 28, FIRE)
    s += text(1520, 170, 200, 40, 'Enemy', 30, EMBER) + sign(1520, 220, 88, 'skull', EMBER)
    # heroes to choose from
    s += text(60, 760, 400, 44, 'Your heroes', 32)
    for i, who in enumerate(('lin', 'celestia', 'lielle')):
        x = 60 + i * 190
        s += face(x, 826, 168, who, 16, FIRE if who != 'celestia' else None) + text(x, 1000, 168, 34, NAME[who], 28, INK, 'center')
    for i in range(3, 8):
        s += box(60 + i * 190, 826, 168, 168, f'background:rgba(255,255,255,.6);{cut(16)}') + sign(60 + i * 190 + 56, 882, 56, 'lock', HAIR)
    # what the stage asks, and the way in
    s += plate(1720, 170, 560, 560, WHITE, 22) + text(1756, 196, 480, 44, 'Team power', 30, LEAD) + text(1756, 240, 480, 90, standin('2,480'), 80)
    s += text(1756, 340, 480, 40, standin('Stage asks 2,200'), 28, GOOD)
    s += box(1756, 404, 488, 2, f'background:{HAIR}') + para(1756, 426, 488, 'Drag a hero to a column. Melee heroes stand in front or in the middle, ranged and support in the middle or at the back.', 30, LEAD)
    s += button(1720, 760, 560, 100, 'Auto place', False, 36, 'again')
    s += button(1720, 884, 560, 150, 'Start', True, 66, 'play')
    s += footnote()
    return s

def hud_block(x, who, n, hp, ult=1.0, down=False):
    """One hero of the fight: face, health, mana, the two skills. The frame is the same cut plate as the menus."""
    y = 868; col = ELEMENT[who][1]
    s = shadow(x, y, 424, 200, 16, .5) + box(x, y, 424, 200, f'background:rgba(18,19,28,.9);{cut(18)}') + box(x + 18, y, 388, 5, f'background:{col}')
    s += face(x + 14, y + 20, 140, who, 14, None)
    if down: s += box(x + 14, y + 20, 140, 140, f'background:rgba(8,8,14,.7);{cut(14)}') + text(x + 14, y + 20, 140, 140, 'Down', 34, WHITE, 'center')
    s += box(x + 14, y + 20, 40, 44, f'background:rgba(8,8,14,.75);{cut(8)}') + text(x + 14, y + 20, 40, 44, str(n), 30, WHITE, 'center')
    s += text(x + 14, y + 164, 140, 30, NAME[who], 24, WHITE, 'center')
    s += text(x + 168, y + 14, 140, 34, f'{int(130 * hp)}', 32, WHITE) + bar(x + 168, y + 52, 240, 14, hp, '#3ddc84', '#2d303c') + bar(x + 168, y + 70, 240, 8, min(1, ult), '#5ab8ff', '#2d303c')
    skills = {'lin': ('lin/dome-square.png', 'lin/dragon-square.png'), 'celestia': ('celeste/sanctuary-square.png', 'celeste/vow-square.png'), 'lielle': ('lin/ember-square.png', 'lin/rising-square.png')}[who]
    for i, path in enumerate(skills):
        bx = x + 168 + i * 124
        s += box(bx, y + 88, 112, 104, f'background:#2d303c;{cut(12)}')
        s += box(bx + 3, y + 91, 106, 98, cut(10), art(0, 0, 106, 98, PROJECT / 'Assets/Art' / path, '50% 30%', 'cover', 'filter:grayscale(1) brightness(.45)' if down or (i == 1 and ult < 1) else ''))
        if i == 1 and ult >= 1 and not down: s += box(bx - 3, y + 85, 118, 110, f'border:4px solid {FIRE};{cut(14)}')
    return s

def battle():
    s = art(0, 0, W, H, ARENA, '50% 0', 'cover')
    s += box(0, 0, W, 170, 'background:linear-gradient(rgba(8,8,16,.72),transparent)') + box(0, 720, W, 360, 'background:linear-gradient(transparent,rgba(8,8,16,.85))')
    s += text(40, 24, 300, 34, standin('Stage 1-3'), 26, '#c9ced6') + text(40, 58, 300, 60, 'Wave 2/3', 46, WHITE)
    for i in range(3):
        s += box(330 + i * 56, 74, 24, 24, f'background:{FIRE if i < 2 else "rgba(255,255,255,.3)"};transform:rotate(45deg)')
    s += sign(330 + 3 * 56 - 4, 66, 40, 'skull', WHITE)
    for i, (g, t) in enumerate((('', 'x2'), ('again', 'Auto'), ('pause', ''))):
        x = W - 40 - (3 - i) * 160 + 16
        s += box(x, 26, 144, 96, f'background:rgba(18,19,28,.7);{cut(14)}')
        if g and t: s += sign(x + 20, 52, 44, g, FIRE) + text(x + 68, 26, 76, 96, t, 30, WHITE)
        elif g: s += sign(x + 48, 50, 48, g, WHITE)
        else: s += text(x, 26, 144, 96, t, 44, WHITE, 'center')
    s += hud_block(56, 'lin', 1, .8, 1) + hud_block(500, 'lin', 2, .95, .4) + hud_block(944, 'lin', 3, .55, 1) + hud_block(1388, 'lielle', 4, 0, 0, True) + hud_block(1832, 'celestia', 5, .9, .7)
    return s

def result(win=True):
    s = art(0, 0, W, H, ARENA if win else ARENA2, '50% 0', 'cover', 'filter:blur(10px) brightness(.45)' + ('' if win else ' saturate(.35)'))
    col = FIRE if win else '#8d93a3'
    s += box(0, 150, W, 6, f'background:{col}') + box(0, 156, W, 150, 'background:rgba(14,15,24,.82)') + box(0, 306, W, 6, f'background:{col}')
    s += text(0, 156, W, 150, 'Victory' if win else 'Defeated', 110, WHITE, 'center')
    if win: s += stars(1050, 60, 3, s=72, gap=14)
    else: s += text(0, 66, W, 60, standin('Stage 1-3') + '&ensp;·&ensp;Wave 2/3', 34, '#c9ced6', 'center', 'm')
    for i, who in enumerate(('lin', 'lin', 'lin', 'lielle', 'celestia')):
        x = 410 + i * 310
        s += plate(x, 356, 280, 400, WHITE, 20) + face(x + 20, 376, 240, who, 16, ELEMENT[who][1])
        s += text(x, 632, 280, 40, NAME[who], 34, INK, 'center')
        if win: s += bar(x + 30, 688, 220, 12, (.7, .55, .4, .3, .8)[i]) + text(x, 708, 280, 34, standin('+120 exp'), 26, GOOD, 'center')
        else: s += text(x, 690, 280, 40, standin('Lv. ' + {'lin': '12', 'celestia': '9', 'lielle': '1'}[who]), 28, LEAD, 'center')
    if win:
        s += text(0, 784, W, 40, 'Reward', 30, '#c9ced6', 'center')
        for i, (g, c, n) in enumerate((('coin', '#d99a12', '800'), ('gem', '#8a5cd8', '20'), ('book', '#2f9e5b', '2'))):
            x = 960 + i * 150
            s += plate(x, 834, 120, 120, WHITE, 14) + sign(x + 32, 848, 56, g, c) + text(x, 908, 120, 34, standin(n), 26, INK, 'center')
        s += button(1620, 920, 660, 124, 'Next stage', True, 52, 'play') + button(60, 940, 360, 104, 'Home', False, 38, 'home') + button(450, 940, 360, 104, 'Again', False, 38, 'again')
    else:
        s += text(0, 790, W, 40, 'Get stronger', 30, '#c9ced6', 'center')
        for i, (g, t) in enumerate((('up', 'Raise a hero'), ('melee', 'Change team'), ('cards', 'Recruit'))):
            s += button(600 + i * 390, 840, 360, 96, t, False, 34, g)
        s += button(1620, 940, 660, 104, 'Try again', True, 46, 'again') + button(60, 940, 380, 104, 'Home', False, 38, 'home')
    s += footnote(colour='#d9dce6', x=40).replace('top:1046px', 'top:6px')
    return s

SCREENS = {'04-story-chapters': chapters, '05-chapter-stages': stages, '06-team-before-fight': before, '07-fight': battle,
           '08-victory': result, '09-defeat': lambda: result(False)}
if __name__ == '__main__':
    for name, f in SCREENS.items(): render(name, f())
