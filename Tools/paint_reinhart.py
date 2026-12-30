"""Reinhart's face pictures, made from those of the source into a man's: no lashes, one plain lid line, thick straight brows in dark red-brown, warmer skin and a quiet mouth.
python Tools/paint_reinhart.py <folder of a first build> Assets/Reinhart     (make_reinhart.py then takes them over, own_face() in hero_face.py)"""
import os, sys
import numpy as np
from PIL import Image
src, out = sys.argv[1:3]; os.makedirs(out, exist_ok=True)
read = lambda n: np.array(Image.open(os.path.join(src, f"picture{n}.png")).convert("RGBA"), float) / 255
save = lambda n, a: Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8), "RGBA").save(os.path.join(out, f"picture{n}.png"))
# skin: a little warmer; the lips from pink to the colour of the skin in shade
a = read(5); pink = np.clip((a[..., 0] - a[..., 1] - .10) / .12, 0, 1)[..., None]; a[..., :3] = a[..., :3] * (1 - .55 * pink) + np.array((.83, .58, .50)) * .55 * pink; a[..., :3] *= (.995, .968, .945); save(5, a)
# brows: two and a half times as high, dark red-brown
a = read(8); h, w = a.shape[:2]; al = a[..., 3]; thick = al.copy()
for d in range(1, int(h * .045)): thick[:-d] = np.maximum(thick[:-d], al[d:])
a[..., :3] = (.36, .10, .08); a[..., 3] = thick; save(8, a)
# lashes: none
a = read(9); a[..., 3] = 0; save(9, a)
# the lid line: the upper line alone, without the flicks at the outer ends and the marks under the eye
a = read(10); h, w = a.shape[:2]; y, x = np.mgrid[0:h, 0:w]; fade = lambda lo, hi, v: np.clip((v - lo) / (hi - lo), 0, 1)
keep = (1 - fade(.425 * h, .450 * h, y)) * fade(.100 * w, .135 * w, np.minimum(x, w - 1 - x)); a[..., 3] *= keep; a[..., :3] = a[..., :3] * .8 + np.array((.20, .07, .06)) * .2; save(10, a)
print("painted", out)
