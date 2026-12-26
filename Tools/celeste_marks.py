"""celeste_marks.py: the pictures of Celeste's skill and ultimate for the small cards until the designer has drawn them. Bright on dark and warm like Lin's cards, so that they can be read at the size of a thumb.
  Design/celeste/return.png     the lantern of owner-picture.png, cut out of its grey ground, with its light around it
  Design/celeste/sanctuary.png  the barrier as the game shows it: a ring of petals round a star, drawn here
Afterwards run cards.py."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HOME = Path(__file__).resolve().parent.parent / "Design/celeste"


def ground(w, h, cx, cy, glow=1.0):
    """Dark warm ground with a soft light in it."""
    y, x = np.mgrid[0:h, 0:w]; r = np.hypot((x - cx) / w, (y - cy) / w)[..., None]
    return np.array([26, 11, 10.]) + glow * (np.exp(-(r / .28) ** 2) * np.array([190, 104, 34.]) + np.exp(-(r / .62) ** 2) * np.array([70, 28, 12.]))


def lantern():
    x0, y0, w, h = 0, 170, 190, 283; big = 4
    im = Image.open(HOME / "owner-picture.png").convert("RGB").crop((x0, y0, x0 + w, y0 + h)); a = np.asarray(im).astype(float)
    grey = np.median(a[:40, :14].reshape(-1, 3), 0); far = np.abs(a - grey).max(-1)
    solid = Image.fromarray((np.clip((far - 24) / 26, 0, 1) * 255).astype(np.uint8))
    # Only the lantern itself: its outline by hand, so that no hair and no sparks stay.
    area = Image.new("L", (w, h), 0); ImageDraw.Draw(area).polygon([(20, 0), (112, 0), (118, 50), (176, 118), (174, 142), (152, 156), (146, 258), (166, 270), (166, 283), (50, 283), (50, 262), (39, 162), (8, 150), (8, 120), (34, 60)], fill=255)
    hole = Image.fromarray((np.asarray(solid) / 255. * np.asarray(area.filter(ImageFilter.GaussianBlur(1.2)))).astype(np.uint8))
    size = (w * big, h * big); m = np.asarray(hole.resize(size, Image.LANCZOS)).astype(float)[..., None] / 255; c = np.asarray(im.resize(size, Image.LANCZOS)).astype(float)
    cx, cy = 92 * big, 205 * big; back = ground(*size, cx, cy, 1.0)
    front = 255 * np.clip(c / 255, 0, 1) ** 1.08 * np.array([1.08, 1.0, .90]); out = back * (1 - m) + front * m
    y, x = np.mgrid[0:size[1], 0:size[0]]; r = np.hypot(x - cx, y - cy)[..., None] / size[0]
    out += np.exp(-(r / .20) ** 2) * np.array([70, 46, 16.])
    Image.fromarray(np.clip(out, 0, 255).astype(np.uint8)).save(HOME / "return.png", optimize=True)


def flower():
    n = 1488; mid = n / 2; back = ground(n, n, mid, mid, .75); light = Image.new("L", (n, n), 0); lines = Image.new("L", (n, n), 0); d, e = ImageDraw.Draw(light), ImageDraw.Draw(lines)

    def petal(turn, near, far, wide):
        t = np.linspace(0, 1, 40); r = near + (far - near) * t; s = wide * np.sin(np.pi * t ** .8) ** .9; a = np.radians(turn)
        side = [(mid + rr * np.cos(a) - k * ss * np.sin(a), mid + rr * np.sin(a) + k * ss * np.cos(a)) for k, idx in ((1, range(40)), (-1, range(39, -1, -1))) for rr, ss in ((r[i], s[i]) for i in idx)]
        return side
    for i in range(8): d.polygon(petal(i * 45 + 22.5, .19 * n, .45 * n, .070 * n), fill=120)
    for i in range(8): q = petal(i * 45, .17 * n, .43 * n, .080 * n); d.polygon(q, fill=235); e.line(q + q[:1], fill=255, width=12)
    for r, w in ((.455, 16), (.165, 12)): e.ellipse((mid - r * n, mid - r * n, mid + r * n, mid + r * n), outline=255, width=w)
    star = [(mid + (.135 if i % 2 == 0 else .036) * n * np.sin(i * np.pi / 4), mid - (.135 if i % 2 == 0 else .036) * n * np.cos(i * np.pi / 4)) for i in range(8)]; e.polygon(star, fill=255)
    a, b = np.asarray(light)[..., None] / 255., np.asarray(lines)[..., None] / 255.; soft = np.asarray(Image.fromarray(np.maximum(np.asarray(light), np.asarray(lines))).filter(ImageFilter.GaussianBlur(34)))[..., None] / 255.
    y, x = np.mgrid[0:n, 0:n]; r = np.hypot(x - mid, y - mid)[..., None] / n; body = np.array([255, 240, 214.]) * (.62 + .38 * np.clip(r / .42, 0, 1))
    out = back + soft * np.array([120, 74, 26.]); out = out * (1 - a) + body * a; out = out * (1 - b) + np.array([255, 206, 104.]) * b
    Image.fromarray(np.clip(out, 0, 255).astype(np.uint8)).resize((744, 744), Image.LANCZOS).save(HOME / "sanctuary.png", optimize=True)


if __name__ == "__main__": lantern(); flower()
