# Stick figures of what "run.sh film" wrote: a sheet of pictures, or a film.
# python -I film.py sheet out.png "Attack 1, right" first last step file [file2]    (file2 under file: before and after; views: from the side and as the game sees it)
# python -I film.py movie out.mp4 "Attack 1, right" file [file2]                    (half speed; side and game view beside each other)
import subprocess
import sys
import numpy as np
from PIL import Image, ImageDraw

NAMES = 'Hips Spine Chest UpperChest Neck Head LUA LLA LH RUA RLA RH LUL LLL LF LT RUL RLL RF RT'.split()
LINKS = [('Hips', 'Spine'), ('Spine', 'Chest'), ('Chest', 'UpperChest'), ('UpperChest', 'Neck'), ('Neck', 'Head')]
for s in 'LR':
    LINKS += [('UpperChest', s + 'UA'), (s + 'UA', s + 'LA'), (s + 'LA', s + 'H'), ('Hips', s + 'UL'), (s + 'UL', s + 'LL'), (s + 'LL', s + 'F'), (s + 'F', s + 'T')]


def read(path, scene):
    shots = []
    for line in open(path):
        name, n, mark, star, dummy = line.rstrip('\n').split('|')
        if name == scene:
            shots.append((int(n), mark, [dict(zip(NAMES, np.array(b.split(), float).reshape(-1, 3))) if b else None for b in (star, dummy)]))
    if not shots:
        sys.exit(f'{scene} is not in {path}')
    return shots


def view(yaw, pitch):          # the viewer stands at -z
    y, q = np.radians(yaw), np.radians(pitch)
    toward = np.array([np.sin(y) * np.cos(q), np.sin(q), -np.cos(y) * np.cos(q)])
    right = np.cross(toward, [0, 1, 0])
    right /= np.linalg.norm(right)
    if right[0] < 0:
        right = -right
    up = np.cross(right, toward)
    return right, up if up[1] > 0 else -up, toward


VIEWS = {'side': view(0, 0), 'game': view(0, 45)}


def draw(img, box, shot, middle, which, scale, label):
    d = ImageDraw.Draw(img)
    x0, y0, w, h = box
    right, up, toward = VIEWS[which]

    def pt(v):
        v = v - middle
        return x0 + w / 2 + float(v @ right) * scale, y0 + h * .86 - float(v @ up) * scale

    a, b = pt(middle + [-9, 0, 0]), pt(middle + [9, 0, 0])
    d.line((max(a[0], x0), a[1], min(b[0], x0 + w), b[1]), fill=(170, 160, 150), width=1)
    items = []
    for who, p in enumerate(shot[2]):
        if p is None:
            continue
        pale = who == 1 and shot[2][0] is not None
        for m, n in LINKS:
            side = m if m[0] in 'LR' and m != 'Hips' else n
            col = (205, 80, 60) if side[0] == 'L' else (55, 90, 175) if side[0] == 'R' else (45, 45, 45)
            items.append((float((p[m] + p[n]) @ toward) / 2, 'line', p[m], p[n], (190, 186, 180) if pale else col))
        items.append((float(p['Head'] @ toward), 'ball', p['Head'] + (p['Head'] - p['Neck']) / max(1e-6, np.linalg.norm(p['Head'] - p['Neck'])) * .07, .13, (205, 200, 194) if pale else (240, 200, 170)))
    for it in sorted(items, key=lambda i: i[0]):
        if it[1] == 'line':
            d.line((*pt(it[2]), *pt(it[3])), fill=it[4], width=max(3, int(scale * .045)))
        else:
            (x, y), r = pt(it[2]), it[3] * scale
            d.ellipse((x - r, y - r, x + r, y + r), fill=it[4], outline=(90, 70, 60))
    d.text((x0 + 4, y0 + 3), label, fill=(170, 0, 0) if shot[1] else (0, 0, 0))


def center(shot):
    p = shot[2][0] or shot[2][1]
    return np.array([p['Hips'][0], 0, p['Hips'][2]])


mode, out, scene = sys.argv[1:4]
if mode == 'sheet':
    first, last, step, files = int(sys.argv[4]), int(sys.argv[5]), int(sys.argv[6]), sys.argv[7:]
    films = [read(f, scene) for f in files]
    marks = [[s[0] for s in f if s[1]] for f in films]
    print('hits at', marks)
    n, W, H = len(range(first, last + 1, step)), 190, 230
    img = Image.new('RGB', (n * W, 2 * H * len(films)), (238, 234, 228))
    for r, film in enumerate(films):
        for c, k in enumerate(range(first, last + 1, step)):
            if k < len(film):
                near = [s for s in film[k:k + step] if s[1]]
                shot = film[k] if not near else (film[k][0], 'hit', film[k][2])
                for v, which in enumerate(VIEWS):
                    draw(img, (c * W, (2 * r + v) * H, W, H), shot, center(shot), which, 105, f'{k} {which}{" HIT" if near else ""}')
    img.save(out)
else:
    films = [read(f, scene) for f in sys.argv[4:]]
    W, H = 640, 400
    pipe = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{2 * W}x{H * len(films)}', '-r', '30', '-i', '-', '-pix_fmt', 'yuv420p', '-crf', '18', out], stdin=subprocess.PIPE)
    for k in range(max(map(len, films))):
        img = Image.new('RGB', (2 * W, H * len(films)), (238, 234, 228))
        for r, film in enumerate(films):
            shot = film[min(k, len(film) - 1)]
            for v, which in enumerate(VIEWS):
                draw(img, (v * W, r * H, W, H), shot, center(shot), which, 190, f'{"before" if len(films) > 1 and r == 0 else "now"} {k}')
        pipe.stdin.write(img.tobytes())
    pipe.stdin.close()
    pipe.wait()
