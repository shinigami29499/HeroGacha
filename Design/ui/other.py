"""The title, settings, a story scene and the records."""
from kit import *
from story import NAME, button
from things import tabs

def title():
    s = box(0, 0, W, H, f'background:{INK}')
    for i, (who, at, pos) in enumerate((('celestia', -40, '50% 10%'), ('lin', 740, '50% 0'), ('lielle', 1520, '50% 5%'))):
        s += box(at, 0, 860, H, 'clip-path:polygon(90px 0,100% 0,calc(100% - 90px) 100%,0 100%)', art(0, 0, 860, H, card(who), pos, 'cover'))
    s += box(0, 560, W, 520, 'background:linear-gradient(transparent,rgba(12,13,22,.92) 70%)')
    s += text(0, 700, W, 190, 'Afterquiet', 170, WHITE, 'center', extra='text-shadow:0 6px 30px rgba(0,0,0,.5)')
    s += box(W // 2 - 90, 884, 120, 10, f'background:{FIRE}') + box(W // 2 + 50, 884, 40, 10, f'background:{WHITE}')
    s += text(0, 930, W, 60, 'Tap to start', 40, WHITE, 'center', 'm')
    s += text(40, 1030, 500, 34, 'Version ' + standin('1.22'), 24, '#c9ced6', weight='m') + pill(W - 280, 30, 240, 68, "What's new", INK, 'rgba(255,255,255,.92)', 30)
    return s

def settings():
    s = ground() + top('Settings', money_kinds=())
    s += text(60, 140, 500, 56, 'Frame rate', 36)
    for i, (rate, words) in enumerate(((30, 'Saves the most battery'), (60, 'Smooth, normal battery use'), (90, 'Smoother, more battery use'), (120, 'Smoothest, most battery use'))):
        x = 60 + i * 562; on = rate == 60
        s += plate(x, 210, 534, 200, FIRE if on else WHITE, 20) + text(x, 222, 534, 96, str(rate), 80, WHITE if on else INK, 'center') + text(x, 330, 534, 44, words, 27, WHITE if on else LEAD, 'center', 'm')
    def switch(x, y, w, t, on):
        r = plate(x, y, w, 130, WHITE, 18) + text(x + 34, y, w - 200, 130, t, 34)
        r += box(x + w - 140, y + 40, 100, 50, f'background:{FIRE if on else HAIR};border-radius:25px') + box(x + w - (90 if on else 136), y + 44, 42, 42, f'background:{WHITE};border-radius:21px')
        return r
    s += text(60, 460, 500, 56, 'In the fight', 36) + switch(60, 530, 726, 'Damage numbers', True) + switch(806, 530, 726, 'Status words', True) + switch(1552, 530, 728, 'Screen shake', True)
    s += text(60, 710, 500, 56, 'Screen', 36) + switch(60, 780, 726, 'Keep screen on', False)
    s += text(806, 710, 500, 56, standin('Sound'), 36) + plate(806, 780, 1474, 130, 'rgba(255,255,255,.7)', 18) + text(840, 780, 1420, 130, standin('No sound in the game yet'), 30, LEAD, weight='m')
    s += button(60, 940, 500, 96, "What's new", False, 36, 'news') + button(580, 940, 500, 96, 'Help', False, 36, 'info')
    return s

def scene():
    s = art(0, 0, W, H, ART / 'arena2.jpg', '50% 0', 'cover', 'filter:blur(3px) brightness(.55) saturate(.8)')
    s += art(1220, 60, 820, 1150, card('celestia'), '50% 0', 'cover', '-webkit-mask-image:radial-gradient(ellipse 50% 56% at 50% 44%,#000 62%,transparent 100%)')
    s += box(0, 700, W, 380, 'background:linear-gradient(transparent,rgba(8,8,16,.7))')
    s += plate(140, 760, 2060, 280, 'rgba(255,255,255,.96)', 28)
    s += box(190, 720, 360, 84, f'background:{INK};{cut(16)}') + box(190, 800, 360, 8, f'background:{DAWN}') + text(190, 720, 360, 84, 'Celestia', 44, WHITE, 'center')
    s += para(200, 840, 1900, standin('A line of the story stands here. The story lead writes every line; nobody else changes a word.'), 44, INK, lh=1.4)
    s += box(2120, 984, 30, 30, f'background:{FIRE};transform:rotate(45deg)')
    for i, t in enumerate(('Log', 'Auto', 'Skip')):
        s += pill(W - 40 - (3 - i) * 210 + 20, 34, 190, 76, t, WHITE, 'rgba(18,19,28,.75)', 32)
    s += text(40, 40, 800, 60, standin('Chapter 1') + '&ensp;·&ensp;' + standin('Before stage 3'), 34, WHITE)
    s += footnote(colour='#d9dce6').replace('top:1046px', 'top:1050px')
    return s

def records():
    s = ground() + top('Records', money_kinds=()) + tabs(('World', 'Heroes'), w=260)
    s += plate(60, 250, 560, 780, WHITE, 24)
    for i, (t, chosen, locked) in enumerate((('The world', True, False), ('Chapter 1', False, False), ('Chapter 2', False, True), ('Chapter 3', False, True))):
        y = 280 + i * 130
        if chosen: s += box(80, y, 520, 110, f'background:#fff1e6;{cut(14)}') + box(80, y + 14, 10, 82, f'background:{FIRE}')
        s += text(120, y, 400, 110, standin(t), 36, LEAD if locked else INK)
        if locked: s += sign(520, y + 31, 48, 'lock', HAIR)
    s += plate(650, 250, 1630, 780, WHITE, 24) + text(730, 290, 600, 60, 'The world', 44, '#c2571a')
    lines = (PROJECT / 'Assets/Game/Resources/world.txt').read_text(encoding='utf-8').split('\n')
    told = [l.strip() for l in lines if l.strip() and not l.strip().startswith(('//', '#'))]
    s += para(730, 370, 710, '<br><br>'.join(told[:2]), 28) + box(1463, 300, 2, 680, f'background:{HAIR}') + para(1490, 290, 720, '<br><br>'.join(told[2:]), 28)
    return s

SCREENS = {'02-title': title, '20-settings': settings, '21-story-scene': scene, '22-records': records}
if __name__ == '__main__':
    for name, f in SCREENS.items(): render(name, f())
