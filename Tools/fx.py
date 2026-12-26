"""fx.py : turns the owner's effect sheets (Design/fx, painted on black) into Assets/Fx: strikes (crescent, eruption, ring: 6 x 3) and phoenix (4 x 4). Black becomes clear, cut edges of a cell fade out."""
import cv2, numpy as np, os
root = "E:/Project/HeroGacha/"; os.makedirs(root + "Assets/Fx", exist_ok=True)
for src, name, cols, rows in (("a", "strikes", 6, 3), ("c", "phoenix", 4, 4)):
    p = cv2.imread(root + f"Design/fx/{src}.webp"); p = cv2.resize(p, None, fx=2, fy=2, interpolation=cv2.INTER_LANCZOS4).astype(np.float32)
    p = np.clip((p - 5) * 255 / 250, 0, 255); h, w = p.shape[0] // rows, p.shape[1] // cols
    a = np.clip(p.max(2) / 255 * 1.35, 0, 1) ** .8
    x = np.minimum(np.arange(w), w - 1 - np.arange(w)); y = np.minimum(np.arange(h), h - 1 - np.arange(h))
    edge = np.clip(x / (w * .09), 0, 1)[None, :] * np.clip(y / (h * .07), 0, 1)[:, None]; edge = np.tile(edge * edge * (3 - 2 * edge), (rows, cols))
    cv2.imwrite(root + f"Assets/Fx/{name}.png", np.dstack([p * edge[..., None], a * edge * 255]).clip(0, 255).astype(np.uint8)); print(name, p.shape, w, h)
