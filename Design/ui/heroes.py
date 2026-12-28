"""The heroes: all cards, one hero's page, raising a hero, the team, and recruiting with earned tickets."""
from kit import *
from story import NAME, ELEMENT, CLASS, button, stars

TITLE = {'lin': 'Fire warrior', 'celestia': 'Light healer', 'lielle': 'Water assassin'}
GROUND = {'lin': '#c9463c', 'celestia': '#d2ab74', 'lielle': '#ced9e7'}

def big_card(x, y, w, who, level=None, star=3, locked=False, plate_h=116):
    """A card as the game shows it everywhere: the art 5 to 7, the name on a white foot, the element in the corner."""
    h = w * 7 // 5
    s = shadow(x, y, w, h + plate_h, 20, .3) + box(x, y, w, h + plate_h, f'background:{WHITE};{cut(20)}')
    s += box(x + 8, y + 8, w - 16, h - 8, cut(14), art(0, 0, w - 16, h - 8, card(who), '50% 0', 'cover', 'filter:grayscale(1) brightness(.55)' if locked else ''))
    s += box(x + 20, y + 20, 72, 72, f'background:{ELEMENT[who][1]};{cut(14)}') + sign(x + 32, y + 32, 48, ELEMENT[who][0], WHITE)
    s += box(x + 100, y + 20, 72, 72, f'background:{INK};{cut(14)}') + sign(x + 112, y + 32, 48, CLASS[who], WHITE)
    if locked: s += sign(x + w // 2 - 44, y + h // 2 - 60, 88, 'lock', WHITE)
    s += text(x + 24, y + h + 10, w, 52, NAME[who], 44)
    s += text(x + 24, y + h + 62, w, 40, standin('Lv. ' + str(level)) if level else 'Not found yet', 26, FIRE if level else LEAD)
    s += stars(x + w - 24 - 3 * 36 - 2 * 4, y + h + 64, star if level else 0, s=36, gap=4)
    return s

def heroes():
    s = ground() + top('Heroes')
    # filters: class, element
    s += text(60, 150, 144, 60, 'All', 34, INK, 'center') + box(102, 214, 60, 6, f'background:{FIRE}')
    for i, g in enumerate(('warrior', 'assassin', 'ranger', 'healer', 'knight', 'mage')):
        x = 220 + i * 144; s += box(x, 148, 128, 76, f'background:{WHITE};{cut(12)}') + sign(x + 40, 162, 48, g, INK)
    for i, (g, c) in enumerate((('burn', EMBER), ('light', DAWN), ('rain', TIDE))):
        x = 1108 + i * 144; s += box(x, 148, 128, 76, f'background:{WHITE};{cut(12)}') + sign(x + 40, 162, 48, g, c)
    s += pill(1960, 154, 320, 64, 'Sort: level', INK, WHITE, 28, True)
    for i, (who, lv, st) in enumerate((('lin', 12, 3), ('celestia', 9, 3), ('lielle', 1, 3))):
        s += big_card(60 + i * 450, 260, 420, who, lv, st)
    for i in range(3, 5):
        x = 60 + i * 450
        s += box(x, 260, 420, 704, f'background:rgba(255,255,255,.55);{cut(20)}') + sign(x + 160, 520, 100, 'lock', HAIR) + text(x, 660, 420, 40, standin('Coming later'), 28, LEAD, 'center', 'm')
    s += footnote()
    return s

def hero_page():
    s = ground() + top('Heroes', money_kinds=(MONEY[1],))
    s += big_card(60, 140, 560, 'lin', 12, 3, plate_h=116)
    # tabs
    for i, t in enumerate(('Skills', 'Stats', 'Story')):
        x = 660 + i * 190
        s += text(x, 140, 170, 70, t, 38, INK if i == 0 else LEAD, 'center') + (box(x + 40, 214, 90, 6, f'background:{FIRE}') if i == 0 else '')
    skills = (('dome-square', 'Fire Dome', 'Auto skill', '7 sec', 'Before a hit lands: a dome with a barrier. Returns shots, stuns attackers.'),
              ('dragon-square', 'Dragon Flame', 'Ultimate', '100 mana', 'Leaps to the largest group of enemies. 34 damage, knocks away, stuns.'),
              ('rising-square', 'Rising Flame', 'Passive', '', 'Each hit: faster and stronger. Up to 12 stacks.'),
              ('ember-square', 'Ember Step', 'Passive', '', 'Evades and blocks, then answers with a counter.'))
    for i, (pic, name, kind, cost, words) in enumerate(skills):
        x, y = 660 + (i % 2) * 610, 250 + (i // 2) * 270
        dark = 'rgba(22,16,20,.96)'
        s += plate(x, y, 590, 250, dark, 20) + box(x + 24, y + 24, 140, 140, f'background:#2d303c;{cut(14)}', art(3, 3, 134, 134, PROJECT / f'Assets/Art/lin/{pic}.png', '50% 30%'))
        s += text(x + 188, y + 26, 390, 46, name, 36, WHITE) + text(x + 188, y + 76, 200, 30, kind, 24, '#ffb46b' if i == 1 else '#7fd0ff')
        if cost: s += pill(x + 188, y + 116, 170, 46, cost, WHITE, FIRE if i == 1 else '#2e3142', 24)
        s += para(x + 24, y + 176, 545, words, 24, '#e6e8ef', lh=1.3)
    # the right column: what she is worth, and the way up
    x = 1900
    s += plate(x, 140, 380, 560, WHITE, 20) + text(x + 30, 160, 340, 40, 'Power', 28, LEAD) + text(x + 30, 200, 340, 80, standin('2,480'), 70)
    for i, (n, v) in enumerate((('Health', '130'), ('Attack', '7 - 20'), ('Defense', '15%'), ('Evade', '40%'), ('Block', '15%'), ('Attack speed', '1.2/sec'))):
        y = 300 + i * 62
        s += text(x + 30, y, 220, 44, n, 26, LEAD, weight='m') + text(x + 180, y, 170, 44, v, 30, INK, 'flex-end') + box(x + 30, y + 50, 320, 2, 'background:#e3e6ec')
    s += button(x, 720, 380, 152, 'Raise', True, 52, 'up') + dot(x + 350, 708, 30)
    s += button(x, 892, 380, 148, 'Team', False, 40, 'melee')
    s += pill(430, 850, 170, 60, 'View', WHITE, 'rgba(20,22,30,.72)', 30)          # the card opens large
    s += footnote()
    return s

def raise_hero():
    s = ground() + top('Raise', money_kinds=(MONEY[1],))
    s += big_card(60, 140, 560, 'lin', 12, 3)
    s += plate(660, 140, 1620, 640, WHITE, 26)
    s += text(720, 170, 300, 50, 'Level', 34, LEAD) + text(720, 220, 240, 130, standin('12'), 120) + sign(940, 252, 80, 'back', FIRE).replace('left:940px', 'left:940px;transform:scaleX(-1)') + text(1050, 220, 240, 130, standin('13'), 120, FIRE)
    s += bar(720, 376, 560, 18, .62) + text(720, 400, 560, 40, standin('620 / 1,000 exp'), 26, LEAD)
    for i, (n, a, b) in enumerate((('Health', '130', '137'), ('Attack', '7 - 20', '7 - 21'), ('Defense', '15%', '15%'), ('Power', '2,480', '2,610'))):
        y = 190 + i * 70
        s += text(1420, y, 300, 50, n, 30, LEAD, weight='m') + text(1720, y, 180, 50, standin(a), 36, INK, 'flex-end') + sign(1930, y + 9, 32, 'back', LEAD).replace('left:1930px', 'left:1930px;transform:scaleX(-1)') + text(1990, y, 220, 50, standin(b), 36, GOOD)
    s += box(720, 486, 1500, 2, f'background:{HAIR}') + text(720, 510, 400, 44, 'Uses', 30, LEAD)
    for i, (g, c, have, need) in enumerate((('book', GOOD, '8', '2'), ('book', TIDE, '1', '0'), ('book', '#8a5cd8', '0', '0'))):
        x = 720 + i * 220
        s += plate(x, 570, 190, 180, '#f4f5f8', 16, False) + sign(x + 55, 590, 80, g, c) + text(x, 690, 190, 40, standin(need + ' / ' + have), 30, INK, 'center')
    s += pill(1420, 620, 180, 80, '-1', INK, '#f4f5f8', 36) + pill(1620, 620, 180, 80, '+1', INK, '#f4f5f8', 36) + pill(1820, 620, 220, 80, 'Max', INK, '#f4f5f8', 34)
    s += button(1720, 820, 560, 150, 'Raise', True, 60, 'up') + text(1180, 850, 520, 80, standin('Costs 1,200'), 36, INK, 'flex-end') + sign(1430, 868, 44, 'coin', '#d99a12')
    s += footnote()
    return s

def recruit():
    s = box(0, 0, W, H, f'background:{GROUND["lielle"]}')
    s += art(820, -30, 900, 1260, card('lielle'), '50% 0', 'cover', '-webkit-mask-image:linear-gradient(90deg,transparent,#000 20%,#000 82%,transparent)')
    s += top('Recruit', money_kinds=(MONEY[0], MONEY[2]))
    # banners to choose from
    for i, (who, t) in enumerate((('lielle', 'Lielle'), ('celestia', 'Celestia'), ('lin', 'Any hero'))):
        y = 150 + i * 184
        s += plate(40, y, 380, 164, GROUND[who], 18) + box(40, y, 380, 164, cut(18), art(160, -60, 240, 336, card(who), '50% 0'))
        s += text(62, y + 100, 300, 50, standin(t), 36, INK)
        if i == 0: s += box(40, y, 8, 164, f'background:{FIRE}')
    s += text(1720, 200, 560, 110, 'Lielle', 100, INK) + text(1724, 310, 560, 46, 'Water assassin', 34, INK, weight='m') + sign(1724, 372, 64, 'rain', TIDE) + sign(1800, 372, 64, 'assassin', INK) + stars(1724, 460, 3, s=60)
    s += plate(1720, 560, 560, 150, 'rgba(255,255,255,.92)', 18) + text(1750, 576, 500, 50, standin('A new hero within 30 draws'), 30) + bar(1750, 648, 500, 16, .4) + text(1750, 670, 500, 30, standin('18 left'), 24, LEAD, weight='m')
    s += button(1720, 740, 270, 84, 'Chances', False, 32, 'info') + button(2010, 740, 270, 84, 'History', False, 32, 'news')
    s += button(1140, 888, 540, 150, '', False) + text(1140, 902, 540, 70, 'Draw 1', 52, INK, 'center') + sign(1340, 976, 44, 'ticket', TIDE) + text(1392, 970, 120, 56, standin('1'), 36)
    s += button(1720, 888, 560, 150, '', True) + text(1720, 902, 560, 70, 'Draw 10', 56, WHITE, 'center') + sign(1924, 976, 44, 'ticket', WHITE) + text(1976, 970, 140, 56, standin('10'), 36, WHITE)
    s += text(40, 740, 380, 40, 'Tickets come from the story, missions and mail.', 22, INK, weight='m') if False else para(40, 724, 380, 'Tickets are earned in the story and in missions. There is nothing to buy with money.', 24, INK)
    s += footnote(colour=INK)
    return s

def recruit_result():
    s = art(0, 0, W, H, ART / 'arena2.jpg', '50% 0', 'cover', 'filter:blur(24px) brightness(.3)')
    s += text(0, 40, W, 90, 'New heroes', 70, WHITE, 'center')
    who = ['lielle', 'lin', 'celestia', 'lin', 'lin', 'celestia', 'lin', 'lielle', 'celestia', 'lin']
    for i, w in enumerate(who):
        x, y = 260 + (i % 5) * 370, 160 + (i // 5) * 410
        s += shadow(x, y, 340, 380, 18, .5) + box(x, y, 340, 380, f'background:{ELEMENT[w][1]};{cut(18)}')
        s += box(x + 8, y + 8, 324, 364, cut(12), art(0, 0, 324, 364, card(w), '50% 0'))
        s += box(x + 8, y + 296, 324, 76, 'background:linear-gradient(transparent,rgba(10,10,20,.9))') + text(x + 24, y + 316, 200, 46, NAME[w], 34, WHITE) + stars(x + 214, y + 326, 3, s=32, gap=2)
        if i in (0, 2): s += pill(x + 14, y + 14, 110, 46, 'New', WHITE, FIRE, 26)
        else: s += pill(x + 14, y + 14, 180, 46, standin('+20 shards'), INK, WHITE, 22)
    s += button(760, 974, 380, 90, 'Done', False, 36) + button(1180, 960, 440, 108, 'Draw 10 again', True, 40, 'ticket')
    s += footnote(colour='#d9dce6').replace('top:1046px', 'top:6px')
    return s

SCREENS = {'10-heroes': heroes, '11-hero-page': hero_page, '12-raise-hero': raise_hero, '13-recruit': recruit, '14-recruit-result': recruit_result}
if __name__ == '__main__':
    for name, f in SCREENS.items(): render(name, f())
