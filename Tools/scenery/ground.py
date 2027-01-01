"""Check the ground pictures of the Design lead and put them into the game.
python -I Tools/scenery/ground.py <picture folder> <target folder> <place id>[:wave][:dry=<from>-<to>]...
  wave: the painted bands at the top and bottom end along a ruler-straight line; this bends them like a real edge
  dry=.25-.82: only this part of the height is kept, the rest is its mirror image (a floor without the painted water)
Takes the newest <id>-ground-<seed>.png (never a "rejected" one), checks its shape, the seam between left and right edge and its brightness,
and writes <target>/<id>-ground.png. Without the seam or the shape nothing is written. Brightness is only told: heroes need a floor that is darker than the scenery (Design/SCENERY.md)."""
import re, sys
from pathlib import Path
import cv2
import numpy as np
from PIL import Image

src, dst, ids = Path(sys.argv[1]), Path(sys.argv[2]), sys.argv[3:]; bad = 0
for name in ids:
    name, *how = name.split(':')
    found = sorted((p for p in src.glob(name + '-ground-*.png') if re.fullmatch(re.escape(name) + r'-ground-\d+\.png', p.name)), key=lambda p: p.stat().st_mtime)
    if not found: print(name, 'no picture yet'); bad += 1; continue
    pic = Image.open(found[-1]).convert('RGB'); a = np.array(pic, np.float32) / 255
    step = np.abs(np.diff(a, axis=1)).mean(axis=(0, 2)); seam = np.abs(a[:, 0] - a[:, -1]).mean(); high = np.percentile(step, 99.5)   # the seam may be no harder than the hardest steps inside
    shape = abs(pic.width / pic.height - 20 / 14) < .01; closes = seam <= max(high * 1.5, .02)
    light = float((a @ np.array([.2126, .7152, .0722], np.float32)).mean())
    print(f'{name}: {found[-1].name} {pic.width}x{pic.height} shape {"ok" if shape else "WRONG"}, seam {seam:.3f} (inside {high:.3f}) {"ok" if closes else "WRONG"}, brightness {light:.2f}')
    if shape and closes:          # the flow paints the outermost columns a little lighter, which shows as a faint line where the sides meet: those few are painted over from both sides
        whole = np.roll(np.asarray(pic), pic.width // 2, 1).copy(); mask = np.zeros(whole.shape[:2], np.uint8); mask[:, pic.width // 2 - 7:pic.width // 2 + 7] = 255
        whole = np.roll(cv2.inpaint(whole, mask, 5, cv2.INPAINT_TELEA), -(pic.width // 2), 1); h, w = whole.shape[:2]; y, x = np.mgrid[0:h, 0:w].astype(np.float32)
        for step in how:
            if step == 'wave':          # whole numbers of waves, so that left and right still meet
                t = x / w * 2 * np.pi; y = y + h * (.016 * np.sin(2 * t + .6) + .010 * np.sin(5 * t + 2.1 + y / h * 3) + .005 * np.sin(13 * t + y / h * 9) + .003 * np.sin(29 * t))
            elif step.startswith('dry='):
                a, b = (float(v) * h for v in step[4:].split('-')); y = a + (b - a) * (1 - np.abs(1 - ((y - a) / (b - a)) % 2))
            else: sys.exit('unknown step ' + step)
        if how: whole = cv2.remap(whole, x, y.astype(np.float32), cv2.INTER_LINEAR, borderMode=cv2.BORDER_REFLECT)
        Image.fromarray(whole).save(dst / (name + '-ground.png'))
    else: bad += 1
sys.exit(bad > 0)
