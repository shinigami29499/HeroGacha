"""amarante_marks.py: takes the drawn patterns off the owner's sheet of Amarante and keeps them as numbers for Tools/amarante_paint.py, so that gold vines, the emblem on her chest and the engraving of her shoulder plates have the shapes of the sheet and not invented ones.
python Tools/amarante_marks.py <sheet.webp> Tools/amarante_marks.npz [picture to look at]
For every piece of the sheet: "gold" is how much gold (on her chest: how much red) lies on a place, "tone" how light the cloth is there without the pattern. Four points to a pixel of the sheet, row 0 on top; the corner of the piece on the sheet stands in "at"."""
import sys
import numpy as np
from PIL import Image, ImageFilter
PIECES = dict(tail=(836, 318, 1100, 530), tailside=(500, 385, 592, 560), tailfront=(84, 470, 140, 560), apron=(192, 300, 267, 403), chest=(184, 176, 276, 270), plate=(478, 168, 534, 245), cape=(474, 234, 542, 280), cuff=(472, 314, 536, 362), bow=(935, 90, 1000, 152), boot=(478, 585, 526, 665))
K = 4
def blur(a, r):
    n = int(r * 3) + 1; k = np.exp(-(np.arange(-n, n + 1) / r) ** 2 / 2); k /= k.sum(); p = np.pad(a, n, mode="edge"); p = np.apply_along_axis(lambda v: np.convolve(v, k, "valid"), 1, p); return np.apply_along_axis(lambda v: np.convolve(v, k, "valid"), 0, p)
def st(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
if __name__ == "__main__":
    sheet = Image.open(sys.argv[1]).convert("RGB"); out = {}; show = []
    for name, (x0, y0, x1, y1) in PIECES.items():
        a = np.asarray(sheet.resize(((x1 - x0) * K, (y1 - y0) * K), Image.LANCZOS, box=(x0, y0, x1, y1)), float); r, g, b = a[..., 0], a[..., 1], a[..., 2]
        if name == "chest": gold = st(24, 112, r - g) * st(90, 130, r); plain = (1 - st(8, 30, r - b)) * st(120, 150, r); tone = st(150, 250, (r + g + b) / 3); wire = st(18, 40, r - b) * st(16, 30, g - b) * st(100, 140, r) * (1 - st(75, 110, r - g))
        elif name == "plate": gold = np.ones(r.shape); plain = st(40, 70, r) * (r > b); tone = st(50, 235, (r + g) / 2)
        else: gold = st(74, 112, g) * st(6, 30, r - b); plain = st(70, 105, r) * (1 - st(50, 78, g)); tone = st(108, 212, r)
        if name != "plate": w = blur(plain, 3) + 1e-4; tone = blur(tone * plain, 3) / w
        for k, v in ((("gold", gold),) if name != "plate" else ()) + ((("tone", tone),) if name in ("tail", "plate", "chest") else ()) + ((("wire", wire),) if name == "chest" else ()): out[name + "_" + k] = (np.clip(v, 0, 1) * 255).astype(np.uint8)
        out[name + "_at"] = np.array((x0, y0)); show.append(np.concatenate([a.astype(np.uint8)] + [np.repeat(out[name + k][..., None], 3, 2) for k in ("_gold", "_tone") if name + k in out], 1))
    np.savez_compressed(sys.argv[2], **out)
    if len(sys.argv) > 3:
        W = 2200; im = Image.new("RGB", (W, 3000), (90, 90, 120)); x = y = h = 0
        for s in show:
            i = Image.fromarray(s).resize((int(s.shape[1] * .7), int(s.shape[0] * .7)))
            if x + i.width > W: x, y, h = 0, y + h + 6, 0
            im.paste(i, (x, y)); x += i.width + 6; h = max(h, i.height)
        im.crop((0, 0, W, y + h)).save(sys.argv[3])
