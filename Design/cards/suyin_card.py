"""Suyin's card (working name) and four stand-in skill squares, cut from the owner's drawing (never repainted): it is only scaled, placed with the head
on the mark of RULE.md and set on a ground in her colour. The crop leaves out the maker's small mark in the drawing's lower corner. The squares are
details of the same drawing until Design paints skill pictures. Then: python Tools/cards.py"""
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
ART = Image.open("D:/AnimeArt/HeroGacha/work/assassin-owner-2026-12-31/card-2.webp").convert("RGBA")          # 896 x 1097, the ground already clear
OUT = ROOT / "Assets/Art/suyin"
EYES, HEAD = (440, 197), 185          # in the drawing: the middle between the eyes, and hair to chin
TOP, LOW = (56, 78, 64), (170, 184, 156)          # the ground, above and below


def ground(w, h):
    t = np.linspace(0, 1, h)[:, None] ** 1.4
    row = np.array(TOP) * (1 - t) + np.array(LOW) * t
    return Image.fromarray(np.repeat(row[:, None, :], w, 1).astype(np.uint8)).convert("RGBA")


def placed(w, h, scale, at, point):
    """The drawing so that `point` of it lands on `at` of a w x h ground."""
    big = ART.resize((round(ART.width * scale), round(ART.height * scale)), Image.LANCZOS)
    im = ground(w, h); layer = Image.new("RGBA", (w, h))
    layer.paste(big, (round(at[0] - point[0] * scale), round(at[1] - point[1] * scale)))
    im.alpha_composite(layer); return im.convert("RGB")


OUT.mkdir(parents=True, exist_ok=True)
k = 1336 / 720
placed(1336, 1872, k * 214 / HEAD, (360 * k, 264 * k), EYES).save(OUT / "card.png")
# the squares: the sword's grip, the blade, the gourds, the hand on the hat
for name, point, wide in (("measured", (130, 610), 260), ("draw", (750, 800), 280), ("unwatched", (610, 650), 250), ("crossings", (610, 130), 230)):
    placed(1024, 1024, 1024 / wide, (512, 512), point).save(OUT / f"{name}-square.png")
