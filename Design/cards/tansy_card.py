"""Tansy's card, her three story faces and four stand-in skill squares, cut from the owner's drawing (never repainted): it is only scaled, placed with
the head on the mark of RULE.md and set on a ground in her colour. The crop leaves out the maker's small mark in the drawing's lower corner. The faces
(glad, calm, worried) are the one face of the drawing, and the squares are details of it, until Design makes her own. Then: python Tools/cards.py"""
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
ART = Image.open("D:/AnimeArt/HeroGacha/work/healer-owner-2026-12-31/card.webp").convert("RGBA")          # 864 x 1152, the ground already clear
OUT = ROOT / "Assets/Art/tansy"
EYES, HEAD = (419, 252), 190          # in the drawing: the middle between the eyes, and hair to chin
TOP, LOW = (74, 92, 48), (200, 206, 158)          # the ground, above and below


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
# the squares: the bottle, the clasp of her cape, the belt and keys, her hand on the satchel
for name, point, wide in (("remedy", (608, 930), 210), ("cover", (385, 462), 230), ("belt", (475, 830), 240), ("hand", (548, 1045), 200)):
    placed(1024, 1024, 1024 / wide, (512, 512), point).save(OUT / f"{name}-square.png")
FACES = ROOT / "Assets/UI/Resources/Cards/tansy"; FACES.mkdir(parents=True, exist_ok=True)
face = placed(512, 512, 512 / 330, (256, 270), EYES)
for mood in ("glad", "calm", "worried"):
    face.save(FACES / f"face-{mood}.png")
