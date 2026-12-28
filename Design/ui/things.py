"""What is owned and what comes in: the team, items, missions, mail, shop."""
from kit import *
from story import NAME, button, before

def tabs(names, x=60, y=140, chosen=0, w=220):
    s = ''
    for i, t in enumerate(names):
        s += text(x + i * w, y, w - 20, 72, t, 36, INK if i == chosen else LEAD, 'center')
        if i == chosen: s += box(x + i * w + (w - 20) // 2 - 45, y + 74, 90, 6, f'background:{FIRE}')
    return s

def tile(x, y, s_, g, colour, count='', chosen=False, ring=None):
    s = plate(x, y, s_, s_, WHITE, 18)
    if chosen: s += box(x, y, s_, s_, f'border:6px solid {FIRE};box-sizing:border-box;{cut(18)}')
    if ring: s += box(x + 14, y + s_ - 16, s_ - 28, 8, f'background:{ring}')
    s += sign(x + s_ // 2 - 46, y + 30, 92, g, colour)
    if count: s += text(x + 12, y + s_ - 58, s_ - 24, 40, standin(count), 30, INK, 'flex-end')
    return s

ITEMS = (('book', GOOD, '8', GOOD), ('book', TIDE, '1', TIDE), ('book', '#8a5cd8', '0', '#8a5cd8'), ('ticket', TIDE, '3', TIDE), ('coin', '#d99a12', '36,500', None),
         ('gem', '#8a5cd8', '1,240', None), ('burn', EMBER, '45', EMBER), ('light', DAWN, '12', DAWN), ('rain', TIDE, '20', TIDE), ('aura', '#8a5cd8', '6', '#8a5cd8'), ('heart', EMBER, '2', None), ('power', GOOD, '5', None))

def team():
    s = before().replace('Stage 1-3', 'Team')
    s = s.replace('>Team power<', '>Power<').replace(f'<span>{standin("Stage asks 2,200")}</span>', '<span></span>')
    s = s.replace('<span>Start</span>', '<span>Save</span>')
    return s

def items():
    s = ground() + top('Items') + tabs(('All', 'Materials', 'Tickets', 'Shards'))
    for i, (g, c, n, ring) in enumerate(ITEMS):
        s += tile(60 + (i % 6) * 250, 260 + (i // 6) * 250, 230, g, c, n, i == 0, ring)
    x = 1620
    s += plate(x, 260, 660, 730, WHITE, 26) + sign(x + 270, 300, 120, 'book', GOOD)
    s += text(x, 446, 660, 56, standin('Training notes'), 44, INK, 'center') + text(x, 506, 660, 36, standin('Raises a hero: 100 exp'), 28, LEAD, 'center', 'm')
    s += text(x, 560, 660, 36, standin('Owned: 8'), 28, INK, 'center')
    s += box(x + 40, 620, 580, 2, f'background:{HAIR}') + text(x + 40, 640, 300, 44, 'Where to get it', 30, LEAD)
    for i, t in enumerate(('Stage 1-3', 'Daily missions', 'Shop')):
        y = 700 + i * 92
        s += plate(x + 40, y, 580, 76, '#f4f5f8', 12, False) + text(x + 66, y, 400, 76, standin(t), 30) + text(x + 440, y, 154, 76, 'Go', 30, FIRE, 'flex-end')
    s += footnote()
    return s

MISSIONS = (('Win 3 stages', 2, 3, 'gem', '30'), ('Raise a hero once', 1, 1, 'coin', '500'), ('Use 5 skills', 5, 5, 'book', '2'), ('Recruit once', 0, 1, 'ticket', '1'), ('Play the playground', 0, 1, 'coin', '200'))

def missions():
    s = ground() + top('Missions') + tabs(('Daily', 'Weekly', 'Story', 'Heroes'))
    s += text(1500, 150, 780, 56, standin('New in 4 h 12 min'), 28, LEAD, 'flex-end', 'm')
    order = sorted(range(len(MISSIONS)), key=lambda i: -(MISSIONS[i][1] >= MISSIONS[i][2]))          # done ones first
    for k, i in enumerate(order):
        name, have, need, g, n = MISSIONS[i]; y = 250 + k * 140; done = have >= need
        s += plate(60, y, 2220, 122, WHITE if done else 'rgba(255,255,255,.82)', 18)
        if done: s += box(60, y + 14, 10, 94, f'background:{FIRE}')
        s += sign(110, y + 29, 64, 'check' if done else 'tasks', FIRE if done else LEAD) + text(210, y + 14, 800, 48, standin(name), 36)
        s += bar(212, y + 80, 760, 16, have / need) + text(996, y + 66, 200, 44, standin(f'{have} / {need}'), 28, LEAD)
        cg = {'gem': '#8a5cd8', 'coin': '#d99a12', 'book': GOOD, 'ticket': TIDE}[g]
        s += sign(1560, y + 33, 56, g, cg) + text(1630, y + 33, 200, 56, standin(n), 36)
        s += button(1960, y + 16, 280, 90, 'Claim' if done else 'Go', done, 36)
    s += text(60, 956, 500, 40, standin('Daily points 40 / 100'), 30) + bar(60, 1006, 900, 22, .4)
    for i in range(1, 6): s += box(60 + i * 180 - 18, 999, 36, 36, f'background:{FIRE if i <= 2 else WHITE};transform:rotate(45deg) scale(.75);box-shadow:0 0 0 4px {PAPER}')
    s += button(1720, 960, 560, 90, 'Claim all', True, 44, 'check')
    return s

def mail():
    s = ground() + top('Mail')
    letters = (('A welcome gift', 'The team', '29 days', True, True), ('Chapter 1 reward', 'Story', '6 days', True, False), ('Update 1.22 is here', 'News', '13 days', False, False), ('Thank you for playing', 'The team', '2 days', False, False))
    for i, (title, who, left, gift, chosen) in enumerate(letters):
        y = 140 + i * 152
        s += plate(60, y, 820, 136, WHITE if chosen else 'rgba(255,255,255,.8)', 16)
        if chosen: s += box(60, y + 14, 10, 108, f'background:{FIRE}')
        s += sign(100, y + 36, 60, 'mail', FIRE if i < 2 else HAIR) + text(190, y + 20, 520, 50, standin(title), 34) + text(190, y + 76, 400, 36, standin(who), 26, LEAD, weight='m')
        s += text(640, y + 76, 220, 36, standin(left), 24, LEAD, 'flex-end', 'm')
        if gift: s += sign(806, y + 24, 44, 'bag', FIRE)
    s += button(60, 940, 400, 92, 'Delete read', False, 32) + button(480, 940, 400, 92, 'Claim all', False, 32, 'check')
    x = 920
    s += plate(x, 140, 1360, 892, WHITE, 26) + text(x + 60, 180, 1100, 70, standin('A welcome gift'), 52) + text(x + 60, 260, 900, 40, standin('From the team') + '&ensp;·&ensp;' + standin('29 days left'), 28, LEAD, weight='m')
    s += box(x + 60, 326, 1240, 2, f'background:{HAIR}') + para(x + 60, 356, 1160, standin('The letter the UI writer or the story lead writes stands here, in whole sentences.'), 34)
    for i, (g, c, n) in enumerate((('ticket', TIDE, '10'), ('coin', '#d99a12', '5,000'), ('gem', '#8a5cd8', '200'))):
        s += tile(x + 60 + i * 220, 640, 200, g, c, n)
    s += button(x + 840, 882, 460, 116, 'Claim', True, 48, 'check')
    return s

def shop():
    s = ground() + top('Shop', money_kinds=MONEY[:2]) + tabs(('Daily', 'Coins', 'Gems', 'Shards'))
    s += text(1400, 150, 880, 56, 'Only what you earn in the game. Nothing costs real money.', 28, LEAD, 'flex-end', 'm')
    goods = (('book', GOOD, 'Training notes', '×5', 'coin', '1,000'), ('book', TIDE, 'Field manual', '×2', 'coin', '2,400'), ('ticket', TIDE, 'Recruit ticket', '×1', 'gem', '150'),
             ('burn', EMBER, 'Fire shards', '×10', 'coin', '3,000'), ('light', DAWN, 'Light shards', '×10', 'coin', '3,000'), ('rain', TIDE, 'Water shards', '×10', 'coin', '3,000'),
             ('aura', '#8a5cd8', 'Master book', '×1', 'gem', '300'), ('gem', '#8a5cd8', 'Free today', '×20', None, ''))
    for i, (g, c, name, count, money_, price) in enumerate(goods):
        x, y = 60 + (i % 4) * 560, 250 + (i // 4) * 400
        s += plate(x, y, 540, 380, WHITE, 24) + box(x + 14, y + 14, 512, 210, f'background:#f1f2f6;{cut(16)}') + sign(x + 210, y + 50, 120, g, c)
        s += text(x + 390, y + 170, 120, 44, standin(count), 30, INK, 'flex-end') + text(x + 30, y + 236, 480, 46, standin(name), 34)
        if money_: s += box(x + 30, y + 298, 480, 64, f'background:{INK};{cut(12)}') + sign(x + 200, y + 310, 40, money_, {'coin': '#d99a12', 'gem': '#b592ff'}[money_], under=INK) + text(x + 250, y + 298, 200, 64, standin(price), 32, WHITE)
        else: s += box(x + 30, y + 298, 480, 64, f'background:{FIRE};{cut(12)}') + text(x + 30, y + 298, 480, 64, 'Free', 34, WHITE, 'center') + dot(x + 506, y + 10, 26)
    s += footnote()
    return s

SCREENS = {'15-team': team, '16-items': items, '17-missions': missions, '18-mail': mail, '19-shop': shop}
if __name__ == '__main__':
    for name, f in SCREENS.items(): render(name, f())
