"""The place behind the home screen: Assets/UI/Resources/Places/home.png. The soft dark under the menu at the right is painted into the picture, so the game draws one layer only.
Usage: place.py <picture of the land> [<transparent picture of the stone in front of it, same size>]"""
import sys
from pathlib import Path
import numpy as np
from PIL import Image

NIGHT = np.array((.035, .04, .07))
WIDE, HIGH = 2048, 944          # as HudHome.Home expects it; both can be divided by four, as the packing of the phone wants it
out = Path(__file__).resolve().parent.parent / "Assets/UI/Resources/Places/home.png"
picture = Image.open(sys.argv[1]).convert("RGBA")
if len(sys.argv) > 2: picture.alpha_composite(Image.open(sys.argv[2]).convert("RGBA"))
shape = WIDE / HIGH; w, h = picture.size
if w > h * shape: x = round((w - h * shape) / 2); picture = picture.crop((x, 0, w - x, h))
n = np.asarray(picture.convert("RGB").resize((WIDE, HIGH), Image.LANCZOS)).astype(float) / 255
x = np.linspace(0, 1, WIDE)[None, :, None]
y = np.linspace(0, 1, HIGH)[:, None, None]
ease = lambda v: np.clip(v, 0, 1) ** 2 * (3 - 2 * np.clip(v, 0, 1))
side = ease((x - .62) / .22) * .80                                                  # behind the whole menu, so that no letter crosses light and dark
top = ease((.17 - y) / .17) * .45                                                   # behind the row at the top
low = ease((y - .78) / .22) * ease((.36 - x) / .30) * .35                           # behind the daily gift
dark = 1 - (1 - side) * (1 - top) * (1 - low)
n = n * (1 - dark) + NIGHT * dark + np.random.default_rng(1).uniform(-.5, .5, n.shape) / 255          # a trace of noise, so that the dark has no steps
out.parent.mkdir(parents=True, exist_ok=True)
Image.fromarray((n.clip(0, 1) * 255 + .5).astype("uint8")).save(out)
