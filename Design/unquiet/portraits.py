"""portraits.py: the small enemy tiles of the team screen (Assets/UI/Resources/Foes/<kind>.png, 512), cut from the Blender pictures of the models
(Tools/make_unquiet.py with a review folder: <kind>-stand-quarter.png, 520 x 620) and set on a dark ground of their own.
Run: python Design/unquiet/portraits.py <review folder>"""
import sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter

OUT = Path(__file__).resolve().parents[2] / "Assets/UI/Resources/Foes"
# middle of the head and upper body in the picture, side of the square, colour of the glow behind
KINDS = {"fighter": (262, 258, 270, (112, 92, 150)), "shield": (283, 318, 270, (112, 92, 150)), "caster": (268, 250, 270, (112, 92, 150)),
         "giant": (262, 322, 300, (84, 112, 150)), "eldest": (275, 330, 300, (92, 122, 104)), "eater": (268, 322, 300, (150, 96, 70))}


def ground(n, tone):
    yy, xx = np.mgrid[0:n, 0:n].astype(np.float32) / n
    r = np.clip(np.hypot(xx - .5, (yy - .62) * .95) / .72, 0, 1)
    t = (r * r * (3 - 2 * r))[..., None]
    return np.array(tone, np.float32) * (1 - t) + np.array((18, 15, 28), np.float32) * t


def tile(src, cx, cy, side, tone):
    a = np.asarray(Image.open(src).convert("RGB").crop((cx - side // 2, cy - side // 2, cx + side // 2, cy + side // 2)).resize((1024, 1024), Image.LANCZOS), np.float32)
    old = np.median(np.asarray(Image.open(src).convert("RGB"), np.float32)[:20].reshape(-1, 3), 0)
    d = np.linalg.norm(a - old, axis=-1)
    alpha = np.clip((d - 6) / 26, 0, 1)[..., None]
    col = np.clip((a - (1 - alpha) * old) / np.maximum(alpha, .05), 0, 255)
    res = col * alpha + ground(1024, tone) * (1 - alpha)
    # the cold light is the thing to look at: a soft glow round it
    hot = (((a.max(-1) > 215) & (alpha[..., 0] > .9))[..., None] * a).astype(np.uint8)
    glow = np.asarray(Image.fromarray(hot).filter(ImageFilter.GaussianBlur(28)), np.float32)
    res = 255 - (255 - res) * (255 - np.clip(glow * 1.6, 0, 255)) / 255
    return Image.fromarray(np.clip(res + .5, 0, 255).astype(np.uint8)).resize((512, 512), Image.LANCZOS)


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for kind, v in KINDS.items():
        tile(Path(sys.argv[1]) / f"{kind}-stand-quarter.png", *v).save(OUT / f"{kind}.png")
        print(kind)
