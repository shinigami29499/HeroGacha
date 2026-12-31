"""Prints the best anime face found: x y w h (pixels), or nothing. python find_face.py picture
Runs nagadomi's lbpcascade_animeface (MIT) with numpy, since the installed OpenCV has no cascade reader."""
import sys
import xml.etree.ElementTree as ET
import numpy as np
from PIL import Image

C = ET.parse(r"D:\AnimeArt\comfy-style\lbpcascade_animeface.xml").getroot().find("cascade")
F = [tuple(map(int, f.find("rect").text.split())) for f in C.find("features")]
STAGES = []
for s in C.find("stages"):
    weak = []
    for w in s.find("weakClassifiers"):
        n = w.find("internalNodes").text.split()
        weak.append((int(n[2]), np.array(n[3:11], np.int64) & 0xFFFFFFFF,
                     np.array(w.find("leafValues").text.split(), np.float64)))
    STAGES.append((float(s.find("stageThreshold").text), weak))


def scan(g):
    """Top-left corners of the 24x24 windows that pass every stage."""
    s = np.zeros((g.shape[0] + 1, g.shape[1] + 1), np.int64)
    s[1:, 1:] = g.cumsum(0).cumsum(1)
    ys, xs = [a.ravel() for a in np.mgrid[0:g.shape[0] - 23:2, 0:g.shape[1] - 23:2]]
    for threshold, weak in STAGES:
        total = np.zeros(len(ys))
        for feature, subset, leaf in weak:
            x, y, w, h = F[feature]
            def box(i, j):
                y0, x0 = ys + y + j * h, xs + x + i * w
                return s[y0 + h, x0 + w] - s[y0, x0 + w] - s[y0 + h, x0] + s[y0, x0]
            c = box(1, 1)
            code = 0
            for bit, (i, j) in enumerate([(0, 1), (0, 2), (1, 2), (2, 2), (2, 1), (2, 0), (1, 0), (0, 0)]):
                code = code + ((box(i, j) >= c) << bit)
            total += np.where((subset[code >> 5] >> (code & 31)) & 1, leaf[0], leaf[1])
        keep = total >= threshold - 1e-5
        ys, xs = ys[keep], xs[keep]
        if not len(ys):
            break
    return list(zip(xs, ys))


def faces(path):
    im = Image.open(path).convert("L")
    im_w, hits, k = im.width, [], 24 / 48          # smallest face looked for: 48 pixels
    while min(im.width, im.height) * k >= 24:
        small = np.asarray(im.resize((round(im.width * k), round(im.height * k)), Image.BILINEAR))
        hist = np.bincount(small.ravel(), minlength=256).cumsum()
        hits += [(x / k, y / k, 24 / k) for x, y in scan((hist[small] * 255 // hist[-1]).astype(np.int64))]
        k /= 1.1
    groups = []
    for x, y, w in hits:
        for gr in groups:
            gx, gy, gw = np.mean(gr, 0)
            if abs(x - gx) < gw * .25 and abs(y - gy) < gw * .25 and abs(w - gw) < gw * .25:
                gr.append((x, y, w))
                break
        else:
            groups.append([(x, y, w)])
    return sorted(((len(gr), np.mean(gr, 0)) for gr in groups), key=lambda t: -t[0])


if __name__ == "__main__":
    f = faces(sys.argv[1])
    if f and f[0][0] >= 2:
        x, y, w = f[0][1]
        print(round(x), round(y), round(w), round(w))
