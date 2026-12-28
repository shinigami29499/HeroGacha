"""The screen map: every screen of the game and the ways between them. Orange: the way to play; white: built already in some form; blue edge: new."""
from kit import *

W_, H_ = 2340, 1400
NEW, OLD = '#2b78c5', '#9aa1ac'

def node(x, y, w, h, name, note='', kind='new'):
    if kind == 'play':
        s = plate(x, y, w, h, FIRE, 16)
        return s + text(x, y + (10 if note else 0), w, h - (34 if note else 0), name, 34, WHITE, 'center') + (text(x, y + h - 40, w, 30, note, 20, '#fff2e6', 'center', 'm') if note else '')
    s = plate(x, y, w, h, WHITE, 16) + box(x + 16, y + h - 8, w - 32, 8, f'background:{NEW if kind == "new" else OLD}')
    return s + text(x, y + (10 if note else 0), w, 40 if note else h - 8, name, 30, INK, 'center') + (text(x, y + 52, w, 28, note, 20, LEAD, 'center', 'm') if note else '')

def line(*pts, colour=HAIR, width=5):
    d = 'M' + ' L'.join(f'{x} {y}' for x, y in pts)
    return f'<svg style="position:absolute;left:0;top:0" width="{W_}" height="{H_}" fill="none" stroke="{colour}" stroke-width="{width}"><path d="{d}"/></svg>'

def screen_map():
    s = box(0, 0, W_, H_, f'background:{PAPER}')
    s += text(48, 28, 900, 60, 'Screen map', 48) + box(48, 92, 56, 6, f'background:{FIRE}') + box(110, 92, 14, 6, f'background:{INK}')
    s += text(48, 108, 1500, 34, 'One game mode: Story. Every screen has a way back and a way home at the top. Screen names are placeholders for the UI writer.', 24, LEAD, weight='m')
    # key
    for i, (c, t) in enumerate(((FIRE, 'the way to play'), (NEW, 'new screen'), (OLD, 'in the game today, to be restyled'))):
        s += box(1280 + (0, 330, 620)[i], 44, 26, 26, f'background:{c};{cut(5)}') + text(1316 + (0, 330, 620)[i], 40, 500, 34, t, 24, INK, weight='m')

    # title and home
    hx, hy, hw = 1070, 190, 260
    s += node(690, hy + 6, 240, 88, 'Title', 'tap to start', 'new') + line((930, hy + 50), (hx, hy + 50))
    s += node(hx, hy, hw, 100, 'Home', '', 'play')

    # the way to play, down the left
    s += line((hx + 60, hy + 100), (hx + 60, 340), (170, 340), (170, 400), colour=FIRE)
    chain = [('Story', 'chapters', 'play'), ('Chapter', 'stages', 'play'), ('Stage', 'foes, reward, team', 'play'), ('Battle', 'fight screen, pause', 'play'), ('Result', 'victory or defeat', 'play')]
    for i, (n, note, k) in enumerate(chain):
        y = 400 + i * 160
        s += node(48, y, 260, 104, n, note, k)
        if i: s += line((178, y - 56), (178, y), colour=FIRE)
    s += node(356, 560, 250, 96, 'Story scene', 'talk and pictures', 'new') + line((308, 608), (356, 608))
    s += node(356, 880, 250, 96, 'Pause', 'menu, settings', 'old') + line((308, 928), (356, 928))
    s += line((48, 1092), (20, 1092), (20, 612), (48, 612), colour=FIRE, width=3) + text(34, 1180, 500, 30, 'after a win: the next stage', 21, LEAD, weight='m')

    # heroes and team
    cols = [650, 920, 1190, 1460, 1730]
    s += line((hx + 130, hy + 100), (hx + 130, 340), (cols[0] + 125, 340), (2040, 340))
    heads = [('Heroes', 'all cards', 'old'), ('Team', 'positions', 'old'), ('Recruit', 'earned tickets only', 'new'), ('Items', 'what is owned', 'new'), ('Shop', 'exchange, no real money', 'new')]
    for i, (n, note, k) in enumerate(heads):
        s += line((cols[i] + 125, 340), (cols[i] + 125, 400)) + node(cols[i], 400, 250, 104, n, note, k)
    kids = {0: [('Hero page', 'stats, skills, story', 'old'), ('Raise a hero', 'level, stars', 'new'), ('Card view', 'full screen', 'new')],
            2: [('Draw', 'the reveal', 'new'), ('New hero', 'result', 'new'), ('Chances', 'and history', 'new')],
            3: [('Item', 'detail, where from', 'new')], 4: [('Buy with coins', 'confirm', 'new')]}
    for i, items in kids.items():
        s += line((cols[i] + 30, 504), (cols[i] + 30, 560 + (len(items) - 1) * 130 + 48))
        for j, (n, note, k) in enumerate(items):
            y = 560 + j * 130
            s += line((cols[i] + 30, y + 48), (cols[i] + 60, y + 48)) + node(cols[i] + 60, y, 200, 96, n, note, k)

    # reached from the home screen's edges
    s += line((2040, 340), (2160, 340), (2160, 1180))
    edge = [('Missions', 'daily, story', 'new'), ('Mail', 'gifts, news', 'new'), ('News', "what's new, update", 'old'), ('Records', 'world and heroes', 'old'), ('Playground', 'try a hero', 'old'), ('Settings', 'sound later, screen', 'old'), ('Help', 'the help book', 'old')]
    for j, (n, note, k) in enumerate(edge):
        y = 390 + j * 120
        s += line((2160, y + 44), (2180, y + 44)) + node(2040, y, 260, 96, n, note, k)
    s += footnote('Drawing. Words are placeholders for the UI writer.', x=660).replace('top:1046px', f'top:{H_ - 40}px')
    return s

if __name__ == '__main__':
    render('01-screen-map', screen_map(), W_, H_)
