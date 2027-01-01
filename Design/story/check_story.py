# Run from the top folder: python Design/story/check_story.py. Chapters and scenes of the game and of the worlds: lengths, names, moods. Has to end with "bad 0".
import re, textwrap, glob, os, sys

def chapters(t):
    out = []; part = ''
    for l in t.split('\n'):
        l = l.strip()
        if not l or l.startswith('//') or l.startswith('@') or l.startswith('~>'): continue
        if l.startswith('## '): out.append(dict(part=part, t=l[3:], x=[], p=False, h='', l=''))
        elif l.startswith('# '): part = l[2:]
        elif l.startswith('= '): out[-1]['h'] = l[2:]
        elif l.startswith('> '): out[-1]['l'] = l[2:]
        elif l.startswith('~'): out[-1]['p'] = True
        else: out[-1]['x'].append(l)
    return out

def rows(c, w=84):  # rough rows at the smallest letters, with the air between paragraphs
    return round(sum(len(textwrap.wrap(x, w)) for x in [c['l']] + c['x']) + len(c['x']) * .67, 1)

def check(chapter_file, scene_file, first):
    bad = 0
    cs = chapters(open(chapter_file, encoding='utf8').read())
    for i, c in enumerate(cs):
        r = rows(c); long = len(c['t']) > 22 or len(c['l']) > 80 or r > 19.4
        bad += long
        print(first + i, c['part'], '|', c['t'], len(c['t']), c['h'], 'line', len(c['l']), 'text', sum(map(len, c['x'])), 'rows', r, 'LONG' if long else '')
    n = 0; numbers = []
    for l in open(scene_file, encoding='utf8').read().split('\n'):
        l = l.strip()
        if not l or l.startswith('//') or l.startswith('['): continue
        if l.startswith('## '): n += 1; numbers.append(int(l[3:])); continue
        b = l[2:] if l[0] in '!>' else l.split(': ', 1)[1]
        if l[0] not in '!>' and not re.match(r'^(Lin|Celestia|Lielle)( \((glad|soft|worried|sad|angry|surprised|sly)\))?: ', l): print('stranger', l); bad += 1
        if len(b) > 72: print('LONG', numbers[-1], len(b), b); bad += 1
    fights = sum(not c['p'] for c in cs)
    if n != fights: print('scenes and fights differ', n, fights); bad += 1
    print(chapter_file, 'chapters', len(cs), 'scenes', n)
    return bad, len(cs)

if len(sys.argv) > 1 and sys.argv[1] == '--one':
    b, n = check(sys.argv[2], sys.argv[3], int(sys.argv[4])); print('bad', b); sys.exit()
bad, number = check('Assets/Game/Resources/chapters.txt', 'Assets/Game/Resources/scenes.txt', 1)
first = number + 1
for f in sorted(glob.glob('Design/story/worlds/*-chapters.txt'), key=lambda x: int(os.path.basename(x).split('-')[0])):
    b, n = check(f, f.replace('-chapters', '-scenes'), first); bad += b; first += n
print('bad', bad)
