"""stage.py <picture> : takes the brushwork of stone out of the owner's stage picture: Assets/Stage/stone.png, grey, middle 128. It is painted onto all solid objects of the arena."""
import cv2, numpy as np, sys
p = cv2.imread(sys.argv[1]); s = p.shape[1] / 1344; p = cv2.resize(p, None, fx=2, fy=2, interpolation=cv2.INTER_LANCZOS4)
p = cv2.addWeighted(p, .3, cv2.edgePreservingFilter(p, flags=cv2.RECURS_FILTER, sigma_s=14, sigma_r=.28), .7, 0)
# the floor is painted in perspective (horizon at row 367); laid flat again
L = 1024; t = 1 - np.arange(L)[:, None] / (L - 1); far = 1 + .995 * t
flat = cv2.remap(p, ((672 + (np.arange(L)[None] / (L - 1) - .5) * 770 / far) * s * 2).astype(np.float32), np.repeat((367 + 385 / far) * s * 2, L, 1).astype(np.float32), cv2.INTER_LINEAR)
st = cv2.cvtColor(flat[70:270, 330:530], cv2.COLOR_BGR2GRAY).astype(np.float32); st = st / cv2.GaussianBlur(st, (0, 0), 40) * 128
cv2.imwrite("E:/Project/HeroGacha/Assets/Stage/stone.png", cv2.resize(np.clip(st, 0, 255).astype(np.uint8), (512, 512), interpolation=cv2.INTER_CUBIC))
