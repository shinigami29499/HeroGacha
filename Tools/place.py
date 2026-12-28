"""The place behind the home screen: Assets/UI/Resources/Places/home.png. The soft dark under the menu at the right is painted into the picture, so the game draws one layer only.
Usage: place.py <picture of the place, about 2.34 : 1>"""
import sys
from pathlib import Path
import numpy as np
from PIL import Image

NIGHT = np.array((.05, .055, .09))
out = Path(__file__).resolve().parent.parent / "Assets/UI/Resources/Places/home.png"
n = np.asarray(Image.open(sys.argv[1]).convert("RGB")).astype(float) / 255
high, wide = n.shape[:2]
x = np.linspace(0, 1, wide)[None, :, None]
y = np.linspace(0, 1, high)[:, None, None]
side = np.clip((x - .58) / .30, 0, 1)
side = side * side * (3 - 2 * side) * .68
n = n * (1 - side) + NIGHT * side
low = np.clip((y - .78) / .22, 0, 1) * np.clip(1 - x / .45, 0, 1) * .35
n = n * (1 - low) + np.random.default_rng(1).uniform(-.5, .5, n.shape) / 255          # a trace of noise, so that the dark has no steps
out.parent.mkdir(parents=True, exist_ok=True)
Image.fromarray((n.clip(0, 1) * 255 + .5).astype("uint8")).save(out)
