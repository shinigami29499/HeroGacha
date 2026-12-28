"""The home screen: the chosen hero large, what is done most under the right thumb."""
from kit import *

GROUND = {'lin': '#c9463c', 'celestia': '#d2ab74', 'lielle': '#ced9e7'}

def hero_scene(who, at=380, tall=1240, fade=1500):
    """The featured hero: her card stands on her own ground, which runs out into the paper where the menu is."""
    g = GROUND[who]; wide = int(tall * 720 / 1008)
    s = box(0, 0, W, H, f'background:{PAPER}')
    s += ground()
    s += box(0, 0, fade, H, f'background:linear-gradient(90deg,{g} 0%,{g} 55%,{g}00 100%)')
    s += art(at, 0, wide, tall, card(who), '50% 0', 'cover', '-webkit-mask-image:linear-gradient(90deg,transparent 0%,#000 30%,#000 76%,transparent 100%)')
    return s

def story_button(x, y, w, h, where='Chapter 1'):
    s = shadow(x, y, w, h, 24, .34) + box(x, y, w, h, f'background:linear-gradient(180deg,#ff8c2e,#e75f12);{cut(28)}')
    s += box(x + 14, y + 14, w - 28, h - 28, f'border:3px solid rgba(255,255,255,.38);{cut(20)}')
    s += sign(x + 52, y + (h - 120) // 2, 120, 'book', WHITE, under='#f0701c')
    s += text(x + 214, y + 34, 500, 120, 'Story', 104, WHITE)
    s += text(x + 218, y + h - 92, 640, 44, standin(where) + '&ensp;·&ensp;' + standin('Stage 3'), 34, '#fff0e2', weight='m')
    for i in range(5):
        s += box(x + w - 360 + i * 62, y + 74, 46, 46, f'background:{"#fff" if i < 2 else "rgba(255,255,255,.3)"};transform:rotate(45deg) scale(.62)')
    return s

def tile(x, y, w, h, g, name, note='', badge=False, col=FIRE):
    s = plate(x, y, w, h, WHITE, 20)
    s += sign(x + 26, y + 26, 76, g, col)
    s += text(x + 26, y + h - (104 if note else 76), w - 40, 52, name, 42)
    if note: s += text(x + 26, y + h - 52, w - 40, 30, note, 25, LEAD, weight='m')
    if badge: s += dot(x + w - 40, y + 14, 26)
    return s

def banner(x, y, w, h, who, ground, small, name):
    """What is new: a hero's own card cut to a strip. Several turn by themselves (the diamonds)."""
    s = plate(x, y, w, h, ground, 20)
    s += box(x, y, w, h, cut(20), art(w - 420, -96, 420, 588, card(who), '50% 0', 'cover', '-webkit-mask-image:linear-gradient(90deg,transparent,#000 45%)'))
    s += text(x + 32, y + 24, 500, 34, small, 26, INK, weight='m') + text(x + 32, y + 62, 500, 64, standin(name), 52)
    for i in range(3): s += box(x + w // 2 - 34 + i * 28, y + h - 22, 10, 10, f'background:{INK if i == 0 else "rgba(28,31,38,.3)"};transform:rotate(45deg)')
    return s

def side(x, y, g, name, badge=False):
    s = plate(x, y, 152, 144, 'rgba(255,255,255,.93)', 16)
    s += sign(x + 48, y + 22, 56, g, INK) + text(x, y + 92, 152, 34, name, 26, INK, 'center')
    if badge: s += dot(x + 118, y + 10, 24)
    return s

def home(who='lin'):
    s = hero_scene(who)
    # who is playing
    s += plate(40, 28, 520, 112, 'rgba(255,255,255,.95)', 18) + face(52, 36, 96, who)
    s += text(168, 38, 360, 46, standin('Traveller'), 36) + text(168, 88, 120, 34, standin('Lv. 12'), 28, FIRE) + bar(290, 100, 244, 10, .62)
    # now and then, at the left edge
    s += side(40, 180, 'mail', 'Mail', True) + side(40, 344, 'tasks', 'Missions', True) + side(40, 508, 'news', 'News') + side(40, 672, 'book', 'Records')
    # her name, and the way to show another one here
    s += text(236, 932, 600, 88, {'lin': 'Lin', 'celestia': 'Celestia', 'lielle': 'Lielle'}[who], 84, WHITE, extra='text-shadow:0 3px 14px rgba(0,0,0,.45)')
    s += text(240, 1012, 600, 34, {'lin': 'Fire warrior', 'celestia': 'Light healer', 'lielle': 'Water assassin'}[who], 28, WHITE, extra='text-shadow:0 2px 8px rgba(0,0,0,.6)')
    s += plate(40, 916, 152, 128, 'rgba(20,22,30,.7)', 16, False) + sign(88, 934, 56, 'cards', WHITE, under='#2b2e38') + text(40, 1000, 152, 32, 'Change', 24, WHITE, 'center')
    # what is owned, and the settings
    s += money(W - 40 - 2 * 112 - 8 - 588, 36)
    s += plate(W - 264, 28, 104, 80, WHITE, 14) + sign(W - 236, 44, 48, 'gear', INK) + plate(W - 144, 28, 104, 80, WHITE, 14) + text(W - 144, 28, 104, 80, '?', 44, FIRE, 'center')
    # where to go
    x, w, gap = 1340, 960, 20; t = (w - 2 * gap) // 3
    s += tile(x, 300, t, 264, 'heroes', 'Heroes', '3 heroes')
    s += tile(x + t + gap, 300, t, 264, 'melee', 'Team', 'positions')
    s += tile(x + 2 * (t + gap), 300, t, 264, 'cards', 'Recruit', standin('3 tickets'), True)
    s += tile(x, 584, t, 200, 'bag', 'Items')
    s += tile(x + t + gap, 584, t, 200, 'shop', 'Shop')
    s += tile(x + 2 * (t + gap), 584, t, 200, 'fist', 'Playground')
    s += banner(x, 128, w, 150, 'lielle', '#ced9e7', 'Recruit', 'Lielle')
    s += story_button(x, 808, w, 232)
    return s

if __name__ == '__main__':
    render('03-home', home())
