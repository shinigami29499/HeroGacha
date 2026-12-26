"""faces.py <name name ...>: enlarges her head out of the pictures of "live.sh show" into Logs/look.png, four in a row."""
import cv2, sys, numpy as np
d = "E:/Project/HeroGacha/Logs/show/"; o = []
for n in sys.argv[1:]:
    p = cv2.imread(d + n + ".png"); h = p.shape[0]; q = p.astype(int); s = int(h * .14)
    m = ((abs(q[..., 2] - 190) < 14) & (abs(q[..., 1] - 32) < 14) & (abs(q[..., 0] - 34) < 14)).astype(np.float32)          # the plain red of her hair
    m = cv2.boxFilter(m, -1, (s, s)); y, x = np.unravel_index(m.argmax(), m.shape); y, x = min(max(y + s // 5, s), h - s), min(max(x, s), h - s)
    o.append(cv2.resize(p[y - s:y + s, x - s:x + s], (480, 480), interpolation=cv2.INTER_CUBIC))
while len(o) % 4: o.append(o[-1] * 0)
cv2.imwrite("E:/Project/HeroGacha/Logs/look.png", np.vstack([np.hstack(o[k:k + 4]) for k in range(0, len(o), 4)]))
