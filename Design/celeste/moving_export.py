"""moving_export.py <frame picture for still>: writes the layers of moving_card.py as see-through pictures and joints.json into Assets/Art/celeste/moving,
then lays them on each other at rest and compares with the approved main picture."""
import sys, json, shutil
from pathlib import Path
import numpy as np, cv2
still = sys.argv[1]; sys.argv = sys.argv[:1]
import moving_card as m
O = Path(__file__).resolve().parents[2] / 'Assets/Art/celeste/moving'; O.mkdir(exist_ok=True); m.prepare(); S = m.S


def save(name, rgb, a=None):
    p = np.clip(rgb, 0, 1)[..., ::-1] if a is None else np.dstack([np.clip(rgb / np.maximum(a[..., None], 1 / 255), 0, 1)[..., ::-1], np.clip(a, 0, 1)])
    cv2.imwrite(str(O / f'{name}.png'), (p * 255 + .5).astype(np.uint8))


light = lambda g: (g, g.max(-1))
save('hall', S['hall']); save('halo', *light(S['halo'])); f = S['flower']; save('flower', *light(f[..., :3]))
for k, n in (('hair', 'hair'), ('left', 'arm-flower'), ('sleeve', 'sleeve-staff'), ('body', 'body'), ('tassel', 'tassel'), ('rod', 'staff'), ('hand', 'hand-staff')): save(n, S[k][..., :3], S[k][..., 3])
e = np.zeros((m.H, m.W), np.float32)
for q in m.EYES: x0, x1 = q['x'][0], q['x'][-1]; y0 = min(q['o']) - 11; y1 = max(q['c']) + 14; e = np.maximum(e, m.step(x0, x0 + 5, m.X) * (1 - m.step(x1 - 4, x1, m.X)) * m.step(y0, y0 + 3, m.Y) * (1 - m.step(y1, y1 + 6, m.Y)))
save('eyes-closed', S['shut'] * e[..., None], e); d = S['ring']; save('circle', np.dstack([d * 1., d * .92, d * .74]), d); shutil.copy(still, O / 'still.png')
json.dump({'size': [m.W, m.H], 'origin': 'top left, y down', 'order': ['hall', 'halo', 'hair', 'arm-flower', 'sleeve-staff', 'body', 'eyes-closed', 'tassel', 'staff', 'hand-staff', 'circle', 'flower', 'petals'],
 'blend': {'halo': 'normal', 'circle': 'screen', 'flower': 'normal at about 0.55, then screen'},
 'loop': {'frames': m.LOOP, 'per_second': m.FPS}, 'angles': 'degrees, largest turn to each side; turns = swings in one loop',
 'joints': {'head (part of body, above the collar)': {'at': [385, 390], 'angle': .6, 'turns': 1}, 'arm-flower': {'at': [232, 560], 'angle': .6, 'turns': 2}, 'staff': {'at': [480, 615], 'angle': .26, 'turns': 1}, 'tassel': {'at': [375, 735], 'angle': 3.4, 'turns': 2}, 'halo': {'at': list(m.HALO), 'angle': .8, 'turns': 1}, 'flower': {'at': list(m.ROOT), 'moves_up_down': 4.5, 'turns': 2},
  'circle': {'at': [120, 378], 'half_width': 112, 'half_height': 33, 'tilt': 5.7, 'turns': 'one full round in a loop'}},
 'waves': {'hair': 'slow wave from the head to the tips, up to 11 pixels, 1 swing', 'sleeve-staff': 'from y 650 down, up to 5 pixels', 'arm-flower': 'hem from y 560 down, up to 3 pixels', 'body': 'robe from y 760 down, up to 5.5 pixels; chest breathes 2.6 pixels, 2 breaths'},
 'blink': {'starts_at_frame': [110, 285], 'down': 9, 'shut': 3, 'up': 18, 'eyes': m.EYES}, 'exact': 'Design/celeste/moving_card.py'}, open(O / 'joints.json', 'w'), indent=1)

# ---- check: read the files again, lay them on each other, compare with the approved picture where nothing glows
im = cv2.imread(str(O / 'hall.png')).astype(np.float32) / 255
for n in ('hair', 'arm-flower', 'sleeve-staff', 'body', 'tassel', 'staff', 'hand-staff'):
    l = cv2.imread(str(O / f'{n}.png'), -1).astype(np.float32) / 255; im = im * (1 - l[..., 3:]) + l[..., :3] * l[..., 3:]
main = m.load('main')[..., ::-1]; fig = m.thin(m.key(m.load('full'))[1] > .98, 1) > .5; d = np.abs(im - main).max(-1) * 255
print('figure: mean difference', d[fig].mean().round(2), 'of 255, over 24 in', (100 * (d[fig] > 24).mean()).round(2), '% of its places; whole picture without lights', d.mean().round(2))
cv2.imwrite(str(Path(still).parent.parent / 'rest.png'), (np.hstack([main, im, np.repeat(np.clip(d / 60, 0, 1)[..., None], 3, 2)]) * 255).astype(np.uint8))
