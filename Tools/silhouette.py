"""silhouette.py : the figures of Logs/bones.png (live command "bones front") as plain grey shapes, Logs/shape.png. A body is judged by its outline first, before clothes and colours."""
import cv2, numpy as np
im = cv2.imread("Logs/bones.png").astype(int); back = im[2, 2]; m = (np.abs(im - back).sum(2) > 24).astype(np.uint8); cell = 420
def show(i):
    y, x = i // 6 * cell, i % 6 * cell; a = np.full((cell, cell, 3), 225, np.uint8); a[m[y:y + cell, x:x + cell] > 0] = (70, 70, 74); return np.hstack([im[y:y + cell, x:x + cell].astype(np.uint8), a])
cv2.imwrite("Logs/shape.png", np.vstack([np.hstack([show(i) for i in r]) for r in ((0, 1), (2, 9))]))
