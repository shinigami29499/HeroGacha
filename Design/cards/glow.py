"""glow.py: puts the soft glowing ground behind a finished card (owner, 30 December: "bright theme at bottom soft upward and fade out further in all direction", as on Celestia's card).
The old ground is one flat tone, so each pixel is moved by how much of that tone shows through it; the figure and its effects stay.
Run: python Design/cards/glow.py <lin|lielle|evamor> <card.png> <out.png> [mask.png]; evamor gets yin and yang."""
import sys
import numpy as np, cv2
from PIL import Image

# theme: glow at the bottom, middle, far edges
TONE = {"lin": ((255, 236, 176), (248, 128, 82), (178, 132, 128)),
        "lielle": ((244, 255, 255), (130, 208, 250), (196, 204, 220))}


def radial(w, h, cx, cy, rx, ry):
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    return np.hypot((xx / w - cx) / rx, (yy / h - cy) / ry)


def glow(w, h, tones, cx=.5, cy=.82):
    near, mid, far = (np.array(t, np.float32) for t in tones)
    r = radial(w, h, cx, cy, .75, .80)
    t = np.clip(r / .55, 0, 1); t = (t * t * (3 - 2 * t))[..., None]
    u = np.clip((r - .45) / .65, 0, 1); u = (u * u * (3 - 2 * u))[..., None]
    g = near * (1 - t) + mid * t
    return g * (1 - u) + far * u


def yinyang(w, h):
    """A great yin and yang behind the sisters, dark half behind the white one (left), light half behind the dark one (right), each with a dot of the other; round it the same glow from below, fading out."""
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    x, y = xx - w * .5, yy - h * .34
    R = w * .485
    light = x > 0
    up, down = np.hypot(x, y + R / 2), np.hypot(x, y - R / 2)
    light = np.where(up < R / 2, False, light); light = np.where(down < R / 2, True, light)
    light = np.where(up < R * .13, True, light); light = np.where(down < R * .13, False, light)
    half = cv2.GaussianBlur(light.astype(np.float32), (0, 0), w * .003)[..., None]
    disc = (half * np.array((250, 247, 255), np.float32) + (1 - half) * np.array((62, 46, 96), np.float32))
    out = glow(w, h, ((250, 236, 255), (174, 148, 226), (168, 164, 184)))
    r = np.hypot(x, y) / R
    in_ = np.clip((1.03 - r) / .05, 0, 1)[..., None]
    fade = np.clip(1.15 - (yy / h - .34) * 1.5, .25, 1)[..., None]          # the lower half melts into the glow
    out = out * (1 - in_ * fade * .92) + disc * in_ * fade * .92
    rim = np.exp(-((r - 1.07) / .012) ** 2)[..., None] * fade
    return out * (1 - rim * .7) + 255 * rim * .7


def shows(im):
    """1 where the flat old ground is seen, down to 0 on the figure."""
    k = np.concatenate([im[:12].reshape(-1, 3), im[:, :12].reshape(-1, 3), im[:, -12:].reshape(-1, 3)])
    q = (k // 8).astype(np.int64); key = q[:, 0] * 4096 + q[:, 1] * 64 + q[:, 2]
    old = np.median(k[key == np.bincount(key).argmax()], 0)
    d = np.linalg.norm(cv2.GaussianBlur(im, (0, 0), .7) - old, axis=-1)
    n, lab, st, _ = cv2.connectedComponentsWithStats((d < 14).astype(np.uint8), connectivity=4)
    h, w = d.shape
    keep = np.zeros(n, bool)
    for i in range(1, n):
        x, y, bw, bh, area = st[i]
        keep[i] = area > 400 or (area > 40 and (x == 0 or y == 0 or x + bw == w or y + bh == h))
    seed = keep[lab].astype(np.uint8)
    near = cv2.dilate(seed, np.ones((7, 7), np.uint8))                    # the soft edge beside the ground
    a = np.clip((48 - d) / 34, 0, 1) * near
    return np.maximum(a, seed.astype(np.float32))[..., None], old


def main(hero, src, out, mask=None):
    im = np.asarray(Image.open(src).convert("RGB"), np.float32)
    h, w = im.shape[:2]
    a, old = shows(im)
    new = yinyang(w, h) if hero == "evamor" else glow(w, h, TONE[hero])
    res = im + a * (new - old)
    Image.fromarray(np.clip(res + .5, 0, 255).astype(np.uint8)).save(out)
    if mask:
        Image.fromarray((a[..., 0] * 255).astype(np.uint8)).save(mask)


if __name__ == "__main__":
    main(*sys.argv[1:])
