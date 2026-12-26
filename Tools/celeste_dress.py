"""celeste_dress.py: until Celeste has a model of her own she wears Lin's body in white and gold with pale hair. Makes Assets/Game/Resources/celeste.png, a palette with the same fields as Assets/Design/palette.png (picture() in make_red.py), so that every place on the body finds its colour. HolyDress.cs puts it on.
The light of the game is warm nearly everywhere, so white and navy are bluer here than they shall look: cream would read as skin.
Order of the fields as in COLOURS there, from the lower left."""
from pathlib import Path
import numpy as np
from PIL import Image

COLOURS = dict(skin="f8e3d5", vest="e9efff", red="e2e9fd", gold="e0ae48", brown="26336b", tan="dfe7fb", dark="1f2a5a", shorts="33427c",
               stocking="28325e", wrap="33427c", boot="2a3668", sole="b98a3c", hair="ecd198", deep="c8a064", metal="e6bd5c", mid="dcba7c")
WARM = ("gold", "sole", "hair", "deep", "metal", "mid"); size, cell = 512, 128
a = np.zeros((size, size, 3)); up = np.linspace(-.04, 1.04, cell)
for i, (name, c) in enumerate(COLOURS.items()):
    x, y = i % 4 * cell, i // 4 * cell; base = np.array([int(c[k:k + 2], 16) / 255 for k in (0, 2, 4)])
    dark = base * ((.80, .58, .56) if name == "skin" else (.66, .52, .46) if name in WARM else (.60, .64, .80)); light = np.clip(base * (1.02, 1.03, 1.02) if name == "skin" else base * (1.10, 1.10, 1.08) + .01, 0, .97)
    for ch in range(3): a[y:y + cell, x:x + cell, ch] = np.interp(up, [0, .46, .60, 1], [dark[ch], base[ch], base[ch], light[ch]])[:, None]
Image.fromarray((a[::-1] * 255).round().astype(np.uint8)).save(Path(__file__).resolve().parent.parent / "Assets/Game/Resources/celeste.png", optimize=True)
