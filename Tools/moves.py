"""moves.py <0 right|1 left> [out.png]: joins the pictures of "live.sh show" into one sheet: a row for each attack, first picture of a row is idle or run."""
import cv2, glob, numpy as np, os, sys
d = "E:/Project/HeroGacha/Logs/show/"; side = sys.argv[1]; out = sys.argv[2] if len(sys.argv) > 2 else "E:/Project/HeroGacha/Logs/look.png"
def get(n):
    p = cv2.imread(d + n + ".png"); return np.zeros((260, 260, 3), np.uint8) if p is None else cv2.resize(p, (260, 260), interpolation=cv2.INTER_AREA)
rows = []
for n in range(11):
    first = get(side + ("-idle" if n % 2 == 0 else "-run"))
    rows.append(np.hstack([first] + [get(f"{side}-{n}-{f:02}") for f in ((3, 9, 12, 15, 18, 24, 33) if n != 5 else (3, 15, 24, 33, 42, 51, 63))]))
cv2.imwrite(out, np.vstack(rows))
