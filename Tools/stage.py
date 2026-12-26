"""stage.py <picture> : cuts the owner's three-layer stage picture into Assets/Stage (sky, ruins, floor). Keeps out the labels, the loose objects of the front and the mark of the picture tool."""
import cv2, numpy as np, os, sys
p = cv2.imread(sys.argv[1]); out = "E:/Project/HeroGacha/Assets/Stage"; os.makedirs(out, exist_ok=True)
print(p.shape); s = p.shape[1] / 1344
def cut(x0, y0, x1, y1): return p[round(y0 * s):round(y1 * s), round(x0 * s):round(x1 * s)].copy()
def big(a, k=2.0): return cv2.resize(a, None, fx=k, fy=k, interpolation=cv2.INTER_LANCZOS4)
def clear(a, seeds_all=True):
    """Alpha from the pale paper behind a layer; only paper that is joined to the top or is a large hole counts."""
    f = a.astype(np.float32); hsv = cv2.cvtColor(a, cv2.COLOR_BGR2HSV); paper = np.median(f[2:14].reshape(-1, 3), 0); print("paper", paper)
    d = np.linalg.norm(f - paper, axis=2)
    al = np.clip((d - 14) / 60, 0, 1)
    al = np.where((hsv[..., 1] < 42) & (hsv[..., 2] > 168), np.minimum(al, .25 * al), al)
    al = cv2.GaussianBlur(al.astype(np.float32), (3, 3), 0)
    # the pale paper is taken out of half covered points, or they would shine
    c = np.where(al[..., None] > .02, (f - paper * (1 - al[..., None])) / np.maximum(al[..., None], .15), 40)
    solid = (al > .9).astype(np.uint8); near = f * solid[..., None]; w = solid.astype(np.float32)
    near = cv2.GaussianBlur(near, (0, 0), 5) / np.maximum(cv2.GaussianBlur(w, (0, 0), 5), 1e-3)[..., None]
    c = np.where((al < .6)[..., None], near, c)
    return np.dstack([np.clip(c, 0, 255), al * 255]).astype(np.uint8)
sky = cut(0, 2, 1344, 243); m = np.zeros(sky.shape[:2], np.uint8); m[round(10*s):round(42*s), round(12*s):round(380*s)] = 255
soft = cv2.GaussianBlur(cv2.inpaint(sky, cv2.dilate(((sky.min(2) > 120) & (m > 0)).astype(np.uint8) * 255, np.ones((7, 7))), 7, cv2.INPAINT_TELEA), (0, 0), 1)
sky = np.where(m[..., None] > 0, soft, sky)
cv2.imwrite(out + "/sky.png", big(sky))
mid = cut(178, 256, 1344, 500); a = clear(mid); a[round(5*s):round(32*s), :round(226*s), 3] = 0
fade = np.clip(np.arange(a.shape[0]) / (8 * s), 0, 1); a[..., 3] = (a[..., 3] * fade[:, None]).astype(np.uint8)
cv2.imwrite(out + "/ruins.png", big(a))
floor = cut(256, 516, 1126, 754); b = clear(floor); b[:round(34*s), :round(125*s), 3] = 0; b[round(70*s):, :, 3] = 255; b[round(70*s):, :, :3] = floor[round(70*s):]
cv2.imwrite(out + "/floor.png", big(b))
def on(i): i = i.astype(np.float32); return (i[..., :3] * i[..., 3:] / 255 + np.array([255, 0, 255.]) * (1 - i[..., 3:] / 255)).astype(np.uint8)
w = 1300; cv2.imwrite("E:/Project/HeroGacha/Logs/look.png", np.vstack([cv2.resize(x, (w, round(w * x.shape[0] / x.shape[1])), interpolation=cv2.INTER_AREA) for x in (sky, on(a), on(b))]))
