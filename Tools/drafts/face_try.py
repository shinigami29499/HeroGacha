import math, numpy as np, cv2
d = np.load("Logs/face.npz"); V, f, c = d["V"], d["f"], d["c"]; low = 1.4312; mouth = 1.4312 + .036
ss = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
K = {}; ids = np.array([K.setdefault(tuple(q), len(K)) for q in V.round(4)]); E = np.unique(np.sort(np.concatenate([ids[f[:, [0, 1]]], ids[f[:, [1, 2]]], ids[f[:, [2, 0]]]]), 1), axis=0); E = E[E[:, 0] != E[:, 1]]
def jaw(V, tuck, full, mid=.030, up=0.0, turns=0, hm=.026, hw=.018, xw=.022, way=(.8, -.35, -.2), wide=.085, broad=0, tip=0):
    x, y, z = V.T; ax = abs(x); front = ss(.02, -.045, y); h = z - low
    t = ss(mouth - low + .004, .004, h) * ss(wide, .010, ax) * front
    b = np.exp(-((h - hm) / hw) ** 2) * np.exp(-((ax - mid) / xw) ** 2) * ss(.0, -.04, y) * ss(.0, .012, ax)
    Q = np.stack([x + np.sign(x) * full * way[0] * b, y + tuck * t + full * way[1] * b, z + up * t + full * way[2] * b], 1)
    c = np.exp(-((h - .006) / .016) ** 2) * front * np.exp(-(ax / .034) ** 4); Q[:, 0] += x * broad * c; Q[:, 1] += tip * np.exp(-(ax / .016) ** 2) * np.exp(-((h - .008) / .014) ** 2) * front
    if turns:
        U = np.zeros((len(K), 3)); n = np.zeros(len(K)); np.add.at(U, ids, Q); np.add.at(n, ids, 1); U /= n[:, None]; U0 = U.copy(); deg = np.zeros(len(K)); np.add.at(deg, E[:, 0], 1); np.add.at(deg, E[:, 1], 1)
        w = (ss(mouth - low - .010, mouth - low - .018, U[:, 2] - low) * ss(.0, -.03, U[:, 1]))[:, None]
        for k in range(turns):
            S = np.zeros_like(U); np.add.at(S, E[:, 0], U[E[:, 1]]); np.add.at(S, E[:, 1], U[E[:, 0]]); U = U + (S / np.maximum(deg, 1)[:, None] - U) * w * (.55 if k % 2 == 0 else -.50)
        Q = Q + (U - U0)[ids]
    return Q
def view(V, way, size=620, high=.27):
    w = np.array(way, float); w /= np.linalg.norm(w); r = np.cross((0, 0, 1), w); r /= np.linalg.norm(r); u = np.cross(w, r); p = V - (0, -.02, 1.53); k = size / high; X = np.stack([size / 2 + p @ r * k, size / 2 - p @ u * k], 1); n = np.cross(V[f[:, 1]] - V[f[:, 0]], V[f[:, 2]] - V[f[:, 0]]); n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-12; s = n @ w; im = np.full((size, size, 3), (140, 151, 142), np.uint8); z = p @ w; sign = 1 if np.sum(s * (z[f].mean(1))) > 0 else -1
    o = np.argsort(z[f].mean(1)); q = np.int32(X[f] * 16)
    for i in o:
        if s[i] * sign <= 0: cv2.polylines(im, [q[i]], True, (60, 50, 90), 5, cv2.LINE_AA, 4)
    lit = np.clip(.80 + .20 * (n * sign) @ (w * .6 + r * .3 + u * .5), 0, 1)
    for i in o:
        if s[i] * sign > 0: cv2.fillConvexPoly(im, q[i], (c[i][::-1] * lit[i]).tolist(), cv2.LINE_AA, 4)
    return im
ways = ((-.62, -.78, .10), (-.35, -.62, .70), (0, -1, .04), (-1, -.02, 0), (.62, -.78, .10), (.35, -.62, .70))
rows = [np.hstack([view(jaw(V, *a), w) for w in ways[:5]]) for a in ((0, 0), (.0028, .0042, .040, 0, 60, .026, .022, .024, (.95, .25, 0), .085, .22, .0042), (.0028, .0042, .040, 0, 0, .026, .022, .024, (.95, .25, 0), .085, .22, .0042), (.0032, .0036, .040, 0, 0, .027, .024, .026, (.95, .25, 0), .085, .18, .0045))]
cv2.imwrite("Logs/chin.jpg", np.vstack(rows))
