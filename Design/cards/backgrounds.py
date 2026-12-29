"""backgrounds.py: drafts of the plain card backgrounds (Design/CARDS.md). Writes to D:/AnimeArt/HeroGacha/work/card-bg, changes nothing in the game.
Run: python Design/cards/backgrounds.py"""
import subprocess, sys
from pathlib import Path
import numpy as np, cv2
from PIL import Image
sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
OUT = Path('D:/AnimeArt/HeroGacha/work/card-bg')
W, H = 720, 1280


def ground(base, light, cx, cy, reach):
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    g = np.clip(1 - np.hypot(xx - cx, (yy - cy) * .9) / reach, 0, 1)[..., None] ** 1.6
    return (np.array(base) + g * np.array(light)).astype(np.float32)


def save(im, name):
    OUT.mkdir(parents=True, exist_ok=True)
    Image.fromarray((np.clip(im, 0, 1) * 255 + .5).astype(np.uint8)).save(OUT / name)


def celeste():
    """The figure from its painting on green (art storage), inside it the approved picture; behind it only the halo."""
    import celeste_card as c
    full = Image.open('D:/AnimeArt/HeroGacha/celeste/moving-card/figure.webp').convert('RGB')
    h = round(full.height * W / full.width); y = (h - H) // 2
    green = cv2.resize(np.asarray(full), (W, h), interpolation=cv2.INTER_AREA)[y:y + H].astype(np.float32) / 255
    main = np.asarray(Image.open(ROOT / 'Assets/Art/celeste/portrait.png').convert('RGB').resize((W, H), Image.LANCZOS), np.float32) / 255
    f = np.median(green[:60, :60].reshape(-1, 3), 0); e = f[1] - max(f[0], f[2])
    a = np.clip((1 - (green[..., 1] - np.maximum(green[..., 0], green[..., 2])) / e) * 1.04 - .03, 0, 1)          # the cut of moving_card.py
    col = np.clip((green - (1 - a[..., None]) * f) / np.maximum(a[..., None], .05), 0, 1)
    col[..., 1] = np.minimum(col[..., 1], np.maximum(col[..., 0], col[..., 2]))
    rim = cv2.GaussianBlur(cv2.dilate((a < .97).astype(np.float32), np.ones((5, 5))), (0, 0), .8)[..., None]
    g = col.copy(); g[..., 1] = np.minimum(g[..., 1], (g[..., 0] + g[..., 2]) * .5); col = col * (1 - rim) + g * rim
    inside = cv2.erode((a > .98).astype(np.uint8), np.ones((5, 5), np.uint8)).astype(np.float32)
    same = np.clip((.20 - cv2.GaussianBlur(np.abs(main - col).max(-1), (0, 0), 1.5)) / .08, 0, 1)
    m = (cv2.GaussianBlur(inside, (0, 0), .8) * same)[..., None]
    col = col * (1 - m) + main * m
    c.prepare(); mv = c.movement(90)
    im = ground((.135, .115, .210), (.105, .085, .110), 392, 250, 560)
    c.halo(im, mv)
    im = im * (1 - a[..., None]) + col * a[..., None]
    c.her_magic(im, mv)
    save(im, 'celeste-new.png')


def lin():
    """Her card as the renderer draws it, on the plain ground: once with the painted dragon, once with a flat one."""
    import lin_card as c
    c.prepare()
    c.G['ground'] = ground((.165, .040, .052), (.085, .018, .014), 380, 330, 620)
    save(c.frame(90), 'lin-new-full-dragon.png')
    painted = c.dragon

    def flat(f, uf, calm):
        d = painted(f, uf, calm)
        a = d[..., 3]
        rgb = d[..., :3] / np.maximum(a[..., None], 1e-3)
        soft = cv2.medianBlur((np.clip(rgb, 0, 1) * 255).astype(np.uint8), 11)
        lum = cv2.GaussianBlur((soft.astype(np.float32) / 255) @ np.array([.3, .59, .11], np.float32), (0, 0), 2.2)
        tone = np.empty_like(rgb); tone[:] = (.66, .13, .05)
        for edge, colour, width in ((.40, (.90, .36, .07), .03), (.66, (.99, .66, .20), .03), (.93, (1., .93, .70), .02)):
            k = np.clip((lum - edge) / width + .5, 0, 1)[..., None]
            tone = tone * (1 - k) + k * np.array(colour, np.float32)
        hard = np.clip((a - .5) / .25 + .5, 0, 1)
        return np.dstack([tone * hard[..., None], hard]).astype(np.float32)

    c.dragon = flat
    save(c.frame(90), 'lin-new-flat-dragon.png')


if __name__ == '__main__':
    if len(sys.argv) > 1: {'celeste': celeste, 'lin': lin}[sys.argv[1]]()
    else:
        for name in ('celeste', 'lin'): subprocess.run([sys.executable, __file__, name], check=True)          # each renderer on its own
