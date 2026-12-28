"""The live flame outside Unity: the same sums as Assets/Game/Resources/Blaze.shader, drawn over a game frame of Lin without fire.
Makes a short film (idle, running, a punch) and a sheet of pictures, to judge the look before a turn in Unity.
Run: D:/AnimeArt/env/Scripts/python.exe Tools/flame_look.py <frame.jpg> <out folder>"""
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

FLAME, RIBBON, GLOW, SMOKE, EMBER = range(5)


def frac(a):
    return a - np.floor(a)


def hash2(px, py):
    x, y = frac(px * .1031), frac(py * .1030)
    d = x * (y + 33.33) + y * (x + 33.33)
    x, y = x + d, y + d
    return frac((x + y) * x)


def noise(px, py):
    ix, iy = np.floor(px), np.floor(py)
    fx, fy = px - ix, py - iy
    fx, fy = fx * fx * (3 - 2 * fx), fy * fy * (3 - 2 * fy)
    a = hash2(ix, iy) * (1 - fx) + hash2(ix + 1, iy) * fx
    b = hash2(ix, iy + 1) * (1 - fx) + hash2(ix + 1, iy + 1) * fx
    return a * (1 - fy) + b * fy


def smooth(lo, hi, x):
    t = np.clip((x - lo) / (hi - lo), 0, 1)
    return t * t * (3 - 2 * t)


def ramp(heat):
    """Colour of fire by its heat, linear: dark red tips, red, orange, yellow, the white-yellow heart (it blooms)."""
    steps = ((.00, (.26, .010, .004)), (.12, (.78, .045, .003)), (.30, (1.30, .25, .005)), (.48, (1.70, .80, .035)), (.66, (2.50, 2.05, .95)))
    c = np.empty(heat.shape + (3,))
    c[...] = steps[0][1]
    for edge, col in steps[1:]:
        k = smooth(edge - .09, edge + .09, heat)[..., None]
        c = c * (1 - k) + np.array(col) * k
    return c


def shade(mode, x, y, seed, t, power, hollow):
    """x: across, -1..1; y: along, 0 root .. 1 tip. Returns colour already multiplied by its cover, and the cover."""
    if mode == FLAME:
        n1 = noise(x * 2.3 + seed, y * 3.0 - t * 3.6 + seed * 1.3)
        n2 = noise(x * 5.0 - seed * 2.1, y * 6.4 - t * 7.4)
        x1 = x + (noise(seed + y * 1.9 - t * 2.4, seed * 3.7 + y * .4) - .5) * 1.30 * y
        low = np.sqrt(np.clip(1 - ((.28 - y) / .28) ** 2, 0, 1))
        wide = np.where(y < .28, low, np.clip((1 - y) / .72, 0, 1) ** .85)
        body = np.maximum(1 - np.abs(x1) / np.maximum(wide * .80, .001), -.55)
        d = body * .72 + (n1 * .58 + n2 * .42 - .5) * (.60 + 2.10 * y) - .24 * y * y
        d -= smooth(.10, 0, y) * .4
        d *= smooth(1.0, .86, y) * smooth(1.0, .80, np.abs(x))
        heat = d * (1.42 - .95 * y)
        cover = smooth(-.02, .24, d) * (.94 - .24 * y) * power
        if hollow > 0:
            cover = cover * (1 - hollow * smooth(.75, .15, np.hypot(x * 1.15, (y - .27) * 2.6)))
        return ramp(heat) * cover[..., None], cover
    if mode == RIBBON:
        n1 = noise(x * 1.3 + seed, y * 5.0 - t * 4.2)
        n2 = noise(x * 3.0 - seed, y * 11.0 - t * 7.0)
        x1 = x + (noise(seed + y * 4.0 - t * 3.0, seed * 2.3) - .5) * .7
        thick = np.clip(np.sin(np.pi * np.clip(.06 + .92 * y, 0, 1)), 0, 1) ** .6 * (1 - .45 * y)
        d = (1 - np.abs(x1) / np.maximum(thick * .80, .001)) * .58 + (n1 * .60 + n2 * .40 - .5) * (.80 + 1.3 * y)
        d *= smooth(1.0, .75, np.abs(x))
        cover = smooth(-.02, .30, d) * .88 * power
        return ramp(d * (1.05 - .55 * y)) * cover[..., None], cover
    r = np.hypot(x, (y - .5) * 2)
    if mode == GLOW:                                    # light only: it covers nothing
        k = np.clip(1 - r, 0, 1) ** 2 * power
        return np.dstack((k * 1.0, k * .34, k * .035)), k * .10
    if mode == SMOKE:
        n1 = noise(x * 2.0 + seed, y * 2.6 - t * 1.3)
        n2 = noise(x * 4.5 - seed, y * 5.5 - t * 2.1)
        x1 = x + (noise(seed + y * 2.2 - t * .9, seed) - .5) * 1.1
        d = 1 - np.hypot(x1 * 1.35, (y - .5) * 2.1) + (n1 * .6 + n2 * .4 - .5) * 1.5
        cover = smooth(.0, .65, d) * smooth(1, .72, r) * .40 * power
        return np.array((.085, .070, .072)) * cover[..., None], cover
    k = np.clip(1 - np.hypot(x, (y - .5) * 2), 0, 1) * power          # an ember
    return np.dstack((k * 2.6, k * 1.0, k * .08)), np.clip(k * 1.4, 0, 1)


class Picture:
    def __init__(self, back, body):
        self.fb = back.copy()
        self.body = body          # where she stands: what lies behind her is hidden there
        y = np.mgrid[0:body.shape[0], 0:body.shape[1]][0]
        self.head = body * ((y < 372) & (np.mgrid[0:body.shape[0], 0:body.shape[1]][1] > 424))

    def quad(self, mode, root, tip, half, seed, t, power=1.0, hollow=0.0, behind=False, head=False):
        ax, ay = tip[0] - root[0], tip[1] - root[1]
        length = max(np.hypot(ax, ay), 1e-3)
        ax, ay = ax / length, ay / length
        xs = [root[0] + ax * length * v - ay * half * u for u in (-1, 1) for v in (0, 1)]
        ys = [root[1] + ay * length * v + ax * half * u for u in (-1, 1) for v in (0, 1)]
        H, W = self.fb.shape[:2]
        x0, x1 = max(int(min(xs)), 0), min(int(max(xs)) + 2, W)
        y0, y1 = max(int(min(ys)), 0), min(int(max(ys)) + 2, H)
        if x1 <= x0 or y1 <= y0:
            return
        py, px = np.mgrid[y0:y1, x0:x1].astype(float)
        px, py = px - root[0], py - root[1]
        v = (px * ax + py * ay) / length
        u = (px * -ay + py * ax) / half
        inside = (np.abs(u) <= 1) & (v >= 0) & (v <= 1)
        col, cover = shade(mode, u, np.clip(v, 0, 1), seed, t, power, hollow)
        cover = cover * inside
        col = col * inside[..., None]
        if behind:
            see = 1 - self.body[y0:y1, x0:x1]
            cover, col = cover * see, col * see[..., None]
        if head:          # her head stands nearer to the camera than what burns at her wrists
            see = 1 - self.head[y0:y1, x0:x1]
            cover, col = cover * see, col * see[..., None]
        self.fb[y0:y1, x0:x1] = col + self.fb[y0:y1, x0:x1] * (1 - cover[..., None])

    def disc(self, mode, at, wide, high, seed, t, power=1.0, behind=False):
        self.quad(mode, (at[0], at[1] + high / 2), (at[0], at[1] - high / 2), wide / 2, seed, t, power, behind=behind)

    def develop(self):
        over = np.maximum(self.fb - .92, 0)
        glow = np.zeros_like(over)
        for radius, share in ((5, .55), (16, .45)):
            for k in range(3):
                im = Image.fromarray(np.clip(over[..., k] * 90, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(radius))
                glow[..., k] += np.asarray(im, float) / 90 * share
        c = self.fb + glow * .9
        knee = .72
        c = np.where(c < knee, c, knee + (1 - knee) * (1 - np.exp(-(c - knee) / (1 - knee))))
        s = np.where(c <= .0031308, c * 12.92, 1.055 * np.power(np.clip(c, 0, 1), 1 / 2.4) - .055)
        return Image.fromarray((np.clip(s, 0, 1) * 255).round().astype(np.uint8))


R = 13.0          # half the width of a fist in this frame, pixels


class Limb:
    def __init__(self, seed, hand):
        self.seed, self.hand, self.way, self.vel, self.strikes = seed, hand, [], np.zeros(2), False


def embers(pic, at, seed, t, count, spread, drift):
    for k in range(count):
        go = t * (.85 + .23 * ((k * 7) % 5) / 5) + seed * 1.7 + k * .41
        turn, f = np.floor(go), go - np.floor(go)
        a, b = hash2(np.float64(turn + k), np.float64(seed)), hash2(np.float64(seed + k), np.float64(turn))
        p = np.array((at[0] + (a - .5) * spread + np.sin(f * 7 + k) * R * .5 + drift[0] * f, at[1] - R * (1 + 6.5 * f) * (.6 + .6 * b) + drift[1] * f))
        size = R * (.34 + .24 * b) * (1 - .7 * f)
        pic.quad(EMBER, p + (0, size), p - (0, size), size * .5, 0, t, min(1, (1 - f) * 1.6))


def hand_line(limb, at, elbow, axis, stretch):
    """Where a fist's flames begin (the back of the hand) and which way they lick: up and back along the forearm; lower in the guard, full in a blow."""
    back = (elbow - at) / np.linalg.norm(elbow - at)
    lick = np.array((np.clip(.20 * back[0] - limb.vel[0] * .0016, -1.6, 1.6), -1 - limb.vel[1] * .0006))
    lick /= np.linalg.norm(lick)
    out = 1 if limb.strikes else np.clip((np.hypot(*limb.vel) - 150) / 380, 0, 1)
    return back, at + back * R * .7, lick, (.80 + .20 * out) * stretch


def hand_fire(pic, limb, at, elbow, t, front):
    """One fist: behind it the body of the fire, two tongues and smoke; in front a hollow veil and the light of the heart."""
    speed = np.hypot(*limb.vel)
    axis = np.array((-limb.vel[0] * .0016, -1 - limb.vel[1] * .0006))
    axis = axis / np.linalg.norm(axis)
    stretch = 1 + min(speed / 900, .55)
    side = np.array((-axis[1], axis[0]))
    s = limb.seed
    if not front:
        pic.disc(GLOW, at + axis * R * 1.6, R * 13, R * 12, s, t, .45, behind=True)
        pic.disc(GLOW, at + (0, R * 9.5), R * 17, R * 6.5, s, t, .22, behind=True)          # its light on the floor
        for k in range(2):
            go = t * .55 + s + k * .5
            f = go - np.floor(go)
            base = at + axis * R * (4.4 + 4.4 * f) + side * (np.sin(go * 3 + k * 4) * R * 1.1)
            pic.disc(SMOKE, base - limb.vel * .03 * f, R * (3.2 + 3.2 * f), R * (4.6 + 4.0 * f), s + k * 9.7 + np.floor(go) * 3.1, t, min(1, f * 5) * (1 - f) * 1.9)
        back, wrist, lick, high = hand_line(limb, at, elbow, axis, stretch)
        pic.quad(FLAME, wrist - lick * R * 1.2, wrist + lick * R * 6 * high, R * 2.3, s, t, 1.0, head=True)
        along = lick + back * 1.2
        along /= np.linalg.norm(along)
        root = wrist + back * R * .7
        pic.quad(FLAME, root - along * R * .5, root + along * R * 4.6 * high, R * 1.5, s + 11.3, t * 1.12, .92, head=True)
        pic.disc(GLOW, at, R * 4.0, R * 4.0, s, t, .50)
    else:
        back, wrist, lick, high = hand_line(limb, at, elbow, axis, stretch)
        pic.quad(FLAME, wrist - lick * R * .9, wrist + lick * R * 3 * high, R * 1.35, s + 5.1, t * 1.25, .38, hollow=.85, head=True)
        flick = 1 + .12 * np.sin(t * 23 + s) + .08 * np.sin(t * 37 + s * 3)
        pic.disc(GLOW, at, R * 3.4 * flick, R * 3.4 * flick, s, t, .26)
        embers(pic, at, s, t, 7, R * 3, -limb.vel * .10)


def swirls(pic, limb, at, elbow, t, front):
    """Two thin swirls wind from the fist to near the elbow and turn slowly; the half behind the arm is hidden by it."""
    arm = elbow - at
    along = arm / np.linalg.norm(arm)
    side = np.array((-along[1], along[0]))
    for k in range(2):
        go = t * .5 + limb.seed + k * .5
        f = go - np.floor(go)
        start = -.05 + .40 * f
        swell = np.sin(np.pi * (.12 + .76 * f))
        line, depth = [], []
        for j in range(17):
            s = start + .55 * j / 16
            a = s * 7.4 - t * 3.2 + k * np.pi
            r = R * (2.35 - .80 * s)
            line.append(at + arm * s + side * np.cos(a) * r + along * np.sin(a) * r * .28)
            depth.append(np.sin(a))
        for j in range(16):
            behind = depth[j] + depth[j + 1] < 0
            if behind == front:
                continue
            y0, y1 = j / 16, (j + 1) / 16
            ribbon(pic, line[j], line[j + 1], R * .80 * swell, y0, y1, limb.seed + k * 4.4, t)


def ribbon(pic, a, b, half, y0, y1, seed, t, power=1.0, behind=False):
    """A piece of a strip of fire from a to b that covers y0..y1 of the whole strip."""
    step = b - a
    whole = step / max(y1 - y0, 1e-3)
    root = a - whole * y0
    H, W = pic.fb.shape[:2]
    length = max(np.linalg.norm(whole), 1e-3)
    ax, ay = whole / length
    xs = [p[0] - ay * half * u for p in (a, b) for u in (-1, 1)]
    ys = [p[1] + ax * half * u for p in (a, b) for u in (-1, 1)]
    x0, x1 = max(int(min(xs)) - 1, 0), min(int(max(xs)) + 2, W)
    q0, q1 = max(int(min(ys)) - 1, 0), min(int(max(ys)) + 2, H)
    if x1 <= x0 or q1 <= q0:
        return
    py, px = np.mgrid[q0:q1, x0:x1].astype(float)
    px, py = px - root[0], py - root[1]
    v = (px * ax + py * ay) / length
    u = (px * -ay + py * ax) / half
    inside = (np.abs(u) <= 1) & (v >= y0) & (v < y1)
    col, cover = shade(RIBBON, u, np.clip(v, 0, 1), seed, t, power, 0)
    cover, col = cover * inside, col * inside[..., None]
    if behind:
        see = 1 - pic.body[q0:q1, x0:x1]
        cover, col = cover * see, col * see[..., None]
    pic.fb[q0:q1, x0:x1] = col + pic.fb[q0:q1, x0:x1] * (1 - cover[..., None])


def trail(pic, limb, t):
    """Where the fist was a moment ago the fire still hangs, thinner and rising."""
    way = limb.way
    if len(way) < 3:
        return
    total = sum(np.linalg.norm(way[i] - way[i - 1]) for i in range(1, len(way)))
    if total < R * 2.5:
        return
    power = min(1, (total - R * 2.5) / (R * 3))
    gone = 0
    for i in range(1, len(way)):
        d = np.linalg.norm(way[i] - way[i - 1])
        if d < .5:
            continue
        y0, y1 = gone / total, (gone + d) / total
        ribbon(pic, way[i - 1], way[i], R * 1.7, y0, y1, limb.seed + 2.2, t, power, behind=True)
        gone += d


def foot_fire(pic, limb, at, t, front):
    R = 9.6          # the boots carry less
    s = limb.seed
    lean = -limb.vel[0] * .0016
    axis = np.array((lean, -1.0))
    axis /= np.linalg.norm(axis)
    if not front:
        pic.disc(GLOW, at + (0, R * .8), R * 11, R * 5, s, t, .28)
        pic.quad(FLAME, at - axis * R * .4, at + axis * R * 3.5, R * 1.35, s, t, .92)
    else:
        for k, off in enumerate((-.9, .95)):
            root = at + (off * R, R * .55)
            pic.quad(FLAME, root, root + (axis + (off * .22, 0)) * R * (2.0 + .5 * k), R * .72, s + 7 * (k + 1), t * 1.2, .9, hollow=.0)
        embers(pic, at, s, t, 2, R * 2, -limb.vel * .06)


def arm_layer(pic, back, move):
    """Her front forearm and fist moved along with the punch (only for the look: the game moves the real arm)."""
    H, W = back.shape[:2]
    m = Image.new('L', (W, H), 0)
    ImageDraw.Draw(m).polygon([(358, 352), (368, 344), (385, 347), (404, 346), (424, 360), (438, 376), (430, 394), (414, 390), (398, 376), (380, 368), (362, 366)], fill=255)
    a = np.asarray(m.filter(ImageFilter.GaussianBlur(.8)), float) / 255
    dx, dy = int(round(move[0])), int(round(move[1]))
    a = np.roll(a, (dy, dx), (0, 1))[..., None]
    pic.fb = pic.fb * (1 - a) + np.roll(back, (dy, dx), (0, 1)) * a


def mask_of(size):
    """Lin in the frame beam/000.jpg, traced by hand: fire behind her is hidden there."""
    m = Image.new('L', size, 0)
    d = ImageDraw.Draw(m)
    d.polygon([(414, 300), (430, 275), (465, 262), (478, 250), (497, 256), (497, 285), (515, 300), (532, 330), (528, 352), (505, 352), (522, 372), (532, 402), (556, 398), (567, 440), (580, 462),
               (566, 482), (545, 480), (545, 500), (570, 520), (562, 568), (532, 566), (527, 520), (512, 482), (505, 455), (480, 445), (478, 476), (462, 500), (462, 524), (418, 532), (398, 522),
               (400, 508), (428, 492), (424, 455), (448, 425), (468, 408), (430, 398), (404, 378), (380, 368), (362, 366), (358, 352), (368, 344), (383, 348), (420, 346), (440, 340), (428, 330)], fill=255)
    return np.asarray(m.filter(ImageFilter.GaussianBlur(.8)), float) / 255


def main():
    src, out = sys.argv[1], sys.argv[2]
    os.makedirs(out + '/film', exist_ok=True)
    frame = Image.open(src).convert('RGB')
    a = np.asarray(frame, float) / 255
    back = np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4)
    body = mask_of(frame.size)
    fists = [np.array((408., 373.)), np.array((370., 357.))]          # the far one first
    elbows = [np.array((455., 398.)), np.array((424., 384.))]
    feet = [np.array((548., 540.)), np.array((428., 512.))]
    limbs = [Limb(.37, True), Limb(.81, True), Limb(.55, False), Limb(.19, False)]
    fps, sheet = 30, []
    only = sys.argv[3] if len(sys.argv) > 3 else None
    frames = [int(k) for k in only.split(',')] if only else range(fps * 6)
    want = {10, 25, 40, 75, 90, 135, 141, 150}
    last_n = -1
    for n in range(fps * 6):
        t = n / fps
        punch, run = 0.0, np.zeros(2)
        if 2.0 <= t < 4.0:          # running: the air comes against her (the frame stands, only the fire feels it)
            run = np.array((-330., 0)) * min(1, (t - 2) * 4, (4 - t) * 4)
        if t >= 4.0:
            u = (t - 4.0) % 1.0          # a punch a second: back, out fast, hold, return
            punch = -16 * smooth(0, .18, u) * (1 - smooth(.18, .26, u)) + 105 * smooth(.20, .32, u) * (1 - smooth(.52, .80, u))
        move = np.array((-1.0, -.22)) * punch
        limbs[1].strikes = punch > 40
        now_f = [fists[0].copy(), fists[1] + move]
        now_e = [elbows[0].copy(), elbows[1] + move * .62]
        places = now_f + feet
        for limb, p in zip(limbs, places):
            vel = (p - limb.way[0]) * fps if limb.way else np.zeros(2)
            limb.vel = limb.vel * .6 + (vel + run) * .4
            limb.way.insert(0, p.copy())
            del limb.way[7:]
            for i in range(1, len(limb.way)):          # old places drift with the air and rise
                limb.way[i] = limb.way[i] + run / fps * -1 + np.array((0, -R * .22))
        if n not in frames and not (n in want and not only):
            continue
        pic = Picture(back, body)
        for front in (False, True):
            if not front:
                for limb in limbs[:2]:
                    trail(pic, limb, t)
            if front and punch:
                arm_layer(pic, back, move)
            for i in (0, 1):
                foot_fire(pic, limbs[2 + i], feet[i], t, front)
            for i in (0, 1):
                swirls(pic, limbs[i], now_f[i], now_e[i], t, front)
                hand_fire(pic, limbs[i], now_f[i], now_e[i], t, front)
            if not front:          # her own picture over what lies behind her; the fists glow by themselves (Toon.shader)
                k = body[..., None]
                pic.fb = pic.fb * (1 - k) + back * k
                py, px = np.mgrid[0:back.shape[0], 0:back.shape[1]].astype(float)
                for i in (0, 1):
                    if i == 1 and punch:
                        continue
                    d = np.hypot(px - now_f[i][0], py - now_f[i][1]) / (R * 1.9) + (noise(px * .17, py * .13 - t * 7) - .5) * .5
                    lit = smooth(1.05, .25, d)[..., None] * body[..., None]
                    pic.fb = pic.fb * (1 - lit * .82) + np.array((1.7, .80, .10)) * lit * .82
        image = pic.develop()
        image.save('%s/film/%03d.jpg' % (out, n), quality=93)
    pics = [Image.open('%s/film/%03d.jpg' % (out, k)).crop((230, 170, 650, 590)) for k in sorted(frames if only else want)]
    cols = 4
    sheet = Image.new('RGB', (pics[0].width * cols, pics[0].height * ((len(pics) + cols - 1) // cols)))
    for i, p in enumerate(pics):
        sheet.paste(p, ((i % cols) * p.width, (i // cols) * p.height))
    sheet.save(out + '/sheet.jpg', quality=92)


main()
