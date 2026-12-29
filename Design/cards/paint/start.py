"""Starting pictures for paint_over.py: puts a drawing on the mark and carries it on where it ends. 960 x 1344, the card is the middle 800 x 1120: eyes at (480, 405), head 238 high.
start(name, file, middle between the eyes, height of the head) in the drawing's own pixels."""
import numpy as np
from PIL import Image, ImageFilter
W, H, EX, EY, HEAD = 960, 1344, 480, 405, 238
def start(n, f, eyes, head):
    p = Image.open(f).convert('RGB'); s = HEAD / head; q = p.resize((round(p.width * s), round(p.height * s)), 3); x, y = round(EX - eyes[0] * s), round(EY - eyes[1] * s)
    a = np.asarray(q); l, t, r, b = max(0, x), max(0, y), max(0, W - x - q.width), max(0, H - y - q.height); a = a[max(0, -y):max(0, -y) + H - t - b, max(0, -x):max(0, -x) + W - l - r]
    wide = np.pad(a, ((t, b), (l, r), (0, 0)), 'edge'); wide[:t] = np.median(a[4:60, 4:40].reshape(-1, 3), 0); soft = np.asarray(Image.fromarray(wide).filter(ImageFilter.GaussianBlur(9))); m = np.zeros((H, W), np.uint8); m[t:H - b, l:W - r] = 255
    m = np.asarray(Image.fromarray(m).filter(ImageFilter.GaussianBlur(5)), float)[..., None] / 255; Image.fromarray((wide * m + soft * (1 - m)).astype(np.uint8)).save(f'start/{n}.png'); print(n, 'scale', round(s, 3), 'carried on: left', l, 'top', t, 'right', r, 'bottom', b)
if __name__ == '__main__':
    start('lin-b24', 'out/lin-b-24-draft.png', (550, 297), 341); start('lin-b28', 'out/lin-b-28-draft.png', (443, 207), 287); start('celestia-b24', 'out/celestia-b-24-draft.png', (501, 259), 247)
