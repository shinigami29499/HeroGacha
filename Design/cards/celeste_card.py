"""celeste_card.py <out folder> [picture numbers...]: the moving card of Celestia (rule: Design/CARDS.md, shared code: card_kit.py).

The rest pose is the pose still.png was drawn in (moment 15/180 of the card in Tools/moving.py), so the loop starts on the still drawing.
All movement of this card is added on top of that pose and is zero at rest.
Entrance: 0.0-0.8 s her light gathers at the open palm, the hall grows darker, the halo goes dim, she shuts her eyes.
0.8-1.6 s a ring runs out from the palm, the magic circle grows huge behind her, a great lotus of light opens petal by petal, petals spiral round her,
the halo lights segment by segment, she opens her eyes. 1.6-3.0 s the great flower folds into the small flower in her hand.
Back to front: hall, hall light, [great circle, great lotus, rings, petals behind], halo, hair, arm, sleeve, body, tassel, staff, hand, rim light, crystal, circle, flower, petals in front."""
import json
import numpy as np, cv2
import card_kit as kit
from card_kit import W, H, TAU, X, Y, step

S = {}
U0 = 15 / 180                                       # the moment of the old card that still.png shows
PAD = 64                                            # mirrored columns left and right for what sways at the edge of the card
HALO, ROOT_, SHOULDER, GRIP, NECK = (412., 183.), (130., 384.), (232., 560.), (480., 615.), (385., 390.)
PALM = (127., 322.)                                  # middle of the small flower: the source of her light
BASE = (374., 368.)                                  # where the petals of the great flower start
MIDDLE = (374., 372.)                                # middle of the great circle
WARM = (1., .88, .66)
FACE = (322., 296., 92., 108.)                       # eyes and mouth: nothing small may come here
EYES = None


# ---- pictures made once: all of them go on the sheet in the game
def _petal_of_light(wide=256, high=512):
    """One petal of the great flower, colour times cover: base at the bottom, tip at the top, a fine bright rim as on the painted flower."""
    k = 2; w, h = wide * k, high * k; y, x = np.mgrid[0:h, 0:w].astype(np.float32); base, tip = h - 16 * k, 14 * k
    t = np.clip((base - y) / (base - tip), 0, 1); half = (wide / 2 - 14) * k * np.clip(np.sin(np.pi * t ** 1.02), 0, 1) ** .62 * (1 - .06 * t)
    half = np.where((y < tip) | (y > base), 0, half); across = np.abs(x - w / 2) / np.maximum(half, 1); inside = (half - np.abs(x - w / 2)).astype(np.float32)
    cover = step(0, 2 * k, inside); edge = np.exp(-((inside - 7 * k) / (3.2 * k)) ** 2) * cover; band = np.exp(-np.clip(inside, 0, None) / (20 * k)) * cover
    veins = np.zeros((h, w), np.float32)
    for q in (-.62, -.33, 0., .33, .62):
        s = np.linspace(.04, .80 - .22 * abs(q), 60); hw = (wide / 2 - 14) * k * np.clip(np.sin(np.pi * s ** 1.02), 0, 1) ** .62 * (1 - .06 * s)
        cv2.polylines(veins, [np.int32(np.stack([w / 2 + q * hw, base - s * (base - tip)], 1) * 4)], False, 1., int(1.6 * k), cv2.LINE_AA, 2)
    veins *= cover * (1 - step(.45, .8, t))
    gold, cream, white = np.array([1., .73, .38], np.float32), np.array([1., .87, .60], np.float32), np.array([1., .93, .74], np.float32)
    a, b = step(.05, .50, t)[..., None], step(.50, .95, t)[..., None]; fill = gold * (1 - a) + cream * a; fill = fill * (1 - b) + white * b
    fill = fill * (1 - .10 * np.clip(1 - across * 2.2, 0, 1)[..., None] * step(.1, .7, 1 - t)[..., None])          # a soft fold down the middle
    alpha = cover * np.clip(.30 + .36 * step(.20, .85, t) + .34 * band + .26 * veins, 0, 1)
    colour = fill * alpha[..., None]; line = np.clip(edge, 0, 1)[..., None]; rimline = np.exp(-((inside - 1.5 * k) / (2.6 * k)) ** 2) * cover
    colour = colour * (1 - line) + white * line; alpha = alpha * (1 - line[..., 0]) + line[..., 0]
    rimline = rimline[..., None]; colour = colour * (1 - rimline) + gold * rimline; alpha = alpha * (1 - rimline[..., 0]) + rimline[..., 0]
    R = np.random.default_rng(3)
    for _ in range(70):
        s = R.uniform(.12, .86); q = R.uniform(-.75, .75); hw = (wide / 2 - 14) * k * np.clip(np.sin(np.pi * s ** 1.02), 0, 1) ** .62
        cv2.circle(colour, (int(w / 2 + q * hw), int(base - s * (base - tip))), int(R.uniform(1, 2.6) * k), (1., .98, .90), -1, cv2.LINE_AA)
    glow = cv2.GaussianBlur(alpha.astype(np.float32), (0, 0), 7 * k) * .55 * (1 - cover)
    colour = colour + gold * glow[..., None]
    out = np.dstack([colour, np.clip(alpha + glow * .25, 0, 1)]).astype(np.float32)
    return cv2.resize(out, (wide, high), interpolation=cv2.INTER_AREA)


def _petal_with_glow(colour, light, strength, n=96):
    """A small petal and its glow as one picture, so that each costs one: colour times cover, the glow has no cover and only adds light."""
    y, x = np.mgrid[0:n, 0:n].astype(np.float32); r = np.hypot((x + .5) / n * 2 - 1, (y + .5) / n * 2 - 1)
    petal = cv2.resize(kit.SHAPES['petal'], (int(n / 1.5), int(n / 1.5)), interpolation=cv2.INTER_AREA); e = n - petal.shape[0]
    petal = np.pad(petal, ((e // 2, e - e // 2),) * 2)[..., None]; g = (np.exp(-(r / .50) ** 2) * (1 - step(.8, 1, r)))[..., None] * strength
    return np.dstack([np.array(colour, np.float32) * petal + np.array(light, np.float32) * g * (1 - petal), petal]).astype(np.float32)


def prepare():
    global EYES
    j = json.loads((kit.ROOT / 'Assets/Art/celeste/moving/joints.json').read_text()); EYES = j['blink']['eyes']
    L = {n: kit.layer('celeste', n) for n in ('hair', 'arm-flower', 'sleeve-staff', 'body', 'tassel', 'staff', 'hand-staff', 'eyes-closed')}
    S['still'] = kit.still('celeste')
    S['hall'] = kit.read(kit.ROOT / 'Assets/Art/celeste/moving/hall.png')[..., :3]
    halo = kit.layer('celeste', 'halo'); a = step(.12, .75, halo[..., 3]).astype(np.float32)
    S['halo'] = np.dstack([a[..., None] * np.array([1, .96, .87], np.float32), a]).astype(np.float32)
    S['haze'] = cv2.GaussianBlur(halo[..., 3], (0, 0), 7)
    S['angle'] = (np.degrees(np.arctan2(HALO[1] - Y, X - HALO[0])) - 47) % 360          # 0 at the upper end of the gap, counter-clockwise
    shut = L['eyes-closed']; S['shut'] = shut + L['body'] * (1 - shut[..., 3:])
    # ---- rim light: the outline of the whole figure, shared out to the layers so that it moves with them
    union = np.zeros((H, W), np.float32)
    for n in ('hair', 'arm-flower', 'sleeve-staff', 'body', 'tassel', 'staff', 'hand-staff'): union = union + L[n][..., 3] * (1 - union)
    rim = np.clip((union - cv2.GaussianBlur(union, (0, 0), 5)) * 2.4, 0, 1) * union
    # how free the hair is: nothing near her arms and robe, where its painted pieces end with a straight cut; all of it well away from them
    solid = np.zeros((H, W), np.uint8)
    for n in ('arm-flower', 'sleeve-staff', 'body'): solid |= (L[n][..., 3] > .5).astype(np.uint8)
    far = cv2.distanceTransform(1 - solid, cv2.DIST_L2, 5); S['free'] = cv2.GaussianBlur(step(22, 120, far).astype(np.float32), (0, 0), 14)
    # how far inside her robe a place is: its folds sway in the loop, its outline never does
    S['inner'] = step(4, 46, cv2.distanceTransform((L['body'][..., 3] > .5).astype(np.uint8), cv2.DIST_L2, 5)).astype(np.float32)
    for n, l in L.items():
        if n != 'eyes-closed': S['rim ' + n] = np.pad((rim * step(.02, .5, l[..., 3])).astype(np.float32), ((0, 0), (PAD, PAD)), 'reflect')
    for n, l in L.items():
        if n != 'eyes-closed': S[n] = np.pad(l, ((0, 0), (PAD, PAD), (0, 0)), 'reflect')
    fl = kit.layer('celeste', 'flower'); S['flowerglow'] = np.clip(cv2.GaussianBlur(fl[..., 3], (0, 0), 14), 0, 1)
    fl[..., :3] *= np.array([.93, .915, .90], np.float32); fl[..., 3] = 1 - (1 - .44 * step(.05, .6, fl[..., 3])) * (1 - .9 * fl[..., :3].mean(-1)); S['flower'] = fl
    disc = kit.read(kit.ROOT / 'Assets/Art/celeste/moving/circle.png'); disc = disc[..., 3] if disc.shape[2] == 4 else disc.mean(-1)
    S['disc'] = np.clip(cv2.resize(disc, (288, 288), interpolation=cv2.INTER_AREA) * .95 + cv2.GaussianBlur(cv2.resize(disc, (288, 288), interpolation=cv2.INTER_AREA), (0, 0), 5) * .8, 0, 1)
    big = cv2.resize(disc, (768, 768), interpolation=cv2.INTER_AREA); S['greatdisc'] = np.clip(big * 1.1 + cv2.GaussianBlur(big, (0, 0), 6) * .9, 0, 1).astype(np.float32)
    S['lotus'] = _petal_of_light()
    S['petal white'] = _petal_with_glow((1., .95, .84), (1., .78, .42), .50); S['petal rose'] = _petal_with_glow((1., .80, .84), (1., .72, .50), .45)
    S['petal near'] = _petal_with_glow((1., .93, .86), (1., .86, .66), .22)
    y, x = np.mgrid[0:1024, 0:1024].astype(np.float32); r = np.hypot(x - 511.5, y - 511.5) / 512
    S['wavefront'] = np.clip(np.exp(-((r - .95) / .010) ** 2) + .30 * np.exp(-((r - .91) / .055) ** 2), 0, 1).astype(np.float32)          # a thin ring
    y, x = np.mgrid[0:512, 0:64].astype(np.float32); t = 1 - y / 511; S['beam'] = (np.exp(-((x - 31.5) / (6 + 18 * t)) ** 2) * step(0, .12, t) * (1 - step(.45, 1, t))).astype(np.float32)
    R = np.random.default_rng(11)
    # loop: few small things. far ones behind her, near ones in front
    S['dust'] = [(R.uniform(20, W - 20), R.uniform(.12, 1) * H, R.uniform(50, 150), (i + R.uniform()) / 14, R.uniform(2.6, 5.5), R.uniform(0, TAU)) for i in range(14)]
    S['petals'] = [(x, R.uniform(60, 700), R.uniform(380, 620), (i * .37) % 1, R.uniform(5.5, 10), R.uniform(12, 30), R.uniform(0, TAU), i % 3 == 0) for i, x in enumerate((-40, 40, 560, 640, 120, 500, -20, 600, 300, 200, 420, 660))]
    # entrance
    S['gather'] = [(R.uniform(0, TAU), R.uniform(150, 400), R.uniform(2, 11), R.uniform(8, 12), R.uniform(1.6, 2.8), i % 3) for i in range(36)]
    S['spiral'] = [(i / 52 * TAU * 3 + R.uniform(-.2, .2), R.uniform(.82, 1.12), i / 52, R.uniform(11, 14), R.uniform(0, TAU), R.uniform(2, 5)) for i in range(52)]
    S['motes'] = [(R.uniform(0, TAU), R.uniform(120, 460), R.uniform(26, 44), R.uniform(3, 8)) for i in range(28)]


# ---- drawing
def paint(im, tex, cx, cy, ax, ay, turn, pivot=(.5, .5), strength=1., cover=1., spin=0.):
    """A picture of its own (colour times cover, or cover only with a colour already in it) moved, sized, turned. pivot: place in it (0 to 1) that goes to cx, cy.
    ax, ay: half width and half height on the card. spin: turned inside before it is flattened. cover: 1 covers what is behind, 0 only adds light."""
    if strength <= .004 or ax < 1 or ay < 1: return
    n, m = tex.shape[1], tex.shape[0]
    T = lambda x, y: np.array([[1, 0, x], [0, 1, y], [0, 0, 1]], float)
    Rm = lambda a: np.array([[np.cos(a), -np.sin(a), 0], [np.sin(a), np.cos(a), 0], [0, 0, 1]], float)
    M = T(cx, cy) @ Rm(turn) @ np.diag([2 * ax, 2 * ay, 1.]) @ Rm(spin) @ T(-pivot[0], -pivot[1]) @ np.diag([1 / n, 1 / m, 1.])
    q = M @ np.array([[0, n, n, 0], [0, 0, m, m], [1, 1, 1, 1]], float)
    x0, y0 = max(0, int(q[0].min())), max(0, int(q[1].min())); x1, y1 = min(W, int(q[0].max()) + 2), min(H, int(q[1].max()) + 2)
    if x1 <= x0 or y1 <= y0: return
    M[0, 2] -= x0; M[1, 2] -= y0
    a = cv2.warpAffine(tex, M[:2], (x1 - x0, y1 - y0), flags=cv2.INTER_LINEAR) * strength
    part = im[y0:y1, x0:x1]; part *= 1 - cover * a[..., 3:]; part += a[..., :3] * (1 - (1 - cover) * np.clip(part, 0, 1))


def bell(f, a, b, c, d):
    """Comes from a to b, stays, goes from c to d."""
    return float(step(a, b, f) * (1 - step(c, d, f)))


def glow(im, x, y, rx, ry, colour, strength, cover=0.):
    if strength <= .002: return
    x0, x1, y0, y1 = max(0, int(x - 2.6 * rx)), min(W, int(x + 2.6 * rx) + 1), max(0, int(y - 2.6 * ry)), min(H, int(y + 2.6 * ry) + 1)
    if x1 <= x0 or y1 <= y0: return
    g = np.clip(np.exp(-((X[y0:y1, x0:x1] - x) / rx) ** 2 - ((Y[y0:y1, x0:x1] - y) / ry) ** 2) - .0012, 0, 1)[..., None] * strength
    part = im[y0:y1, x0:x1]
    if cover: part *= 1 - cover * g
    part += np.array(colour, np.float32) * g * (1 - (1 - cover) * np.clip(part, 0, 1))


def clear_of_face(x, y, r):
    cx, cy, rx, ry = FACE; return float(step(1.0, 1.35, np.hypot((x - cx) / (rx + r), (y - cy) / (ry + r))))


# ---- movement: every map says for each place of the card where it comes from
def movement(f):
    """What is true of this picture: u, calm, the parts of the entrance."""
    u, calm = kit.moment(f)
    m = dict(u=u, calm=calm, f=f)
    m['wind'] = bell(f, 23, 40, 44, 86)                                     # her light blows outward
    m['breath_in'] = bell(f, 4, 24, 28, 50)                                  # she breathes in while gathering
    m['lift'] = bell(f, 24, 38, 56, 84)                                      # the open hand rises with the flower
    m['dim'] = float(step(1, 26, f) * (1 - step(60, 89, f)))
    return m


def figure(m, x, y):
    u, calm = m['u'], m['calm']
    b = (.5 - .5 * np.cos(TAU * 2 * u)) * calm; late = (.5 - .5 * np.cos(TAU * 2 * u - .8) - (.5 - .5 * np.cos(.8))) * calm
    up = 1 - step(560, 760, y); chest = np.exp(-((y - 530) / 95) ** 2)
    x0, y0 = x, y
    x = x0 - (x0 - 350) * .006 * b * chest - (x0 - 350) * .008 * m['breath_in'] * chest
    y = y0 + up * (1.5 * late) + chest * (1.5 * b) + up * (3.6 * m['breath_in']) + chest * 2.0 * m['breath_in']
    a = np.radians(.28) * np.sin(TAU * u) * calm + np.radians(.9) * (m['lift'] - .5 * m['breath_in'])
    hx, hy = kit.turned(x, y, *NECK, a); t = 1 - step(355, 440, y0 - .12 * (x0 - 380))
    return x + (hx - x) * t, y + (hy - y) * t


def pose0_figure(x, y):
    u = U0; b, l = .5 - .5 * np.cos(TAU * 2 * u), .5 - .5 * np.cos(TAU * 2 * u - .8); up, chest = 1 - step(420, 700, y), 1 - step(560, 760, y); X0, Y0 = x, y
    x = X0 - (X0 - 330) * .010 * b * np.exp(-.5 * ((Y0 - 540) / 80) ** 2) + up * (Y0 - 640) * .006 * np.sin(TAU * u + .6); y = Y0 + chest * 2.6 * b + up * 1.3 * l
    hx, hy = kit.turned(x, y, *NECK, .010 * np.sin(TAU * u + 1.5)); t = 1 - step(355, 440, Y0 - .12 * (X0 - 380)); return x + (hx - x) * t, y + (hy - y) * t


def map_hair(m, x, y):
    u, calm, f = m['u'], m['calm'], m['f']
    side = x < 330; dx, dy = x - np.where(side, 300, 440), y - np.where(side, 330, 250); d = np.hypot(dx, dy); an = np.arctan2(dy, np.abs(dx)); n = np.maximum(d, 1); k = np.clip((330 - x) / 45, -1, 1)
    ph = d / 95 + 1.1 * np.sin(an * 5) + np.where(side, 0, 1.4); g = step(20, 520, d) * (1 - .8 * np.exp(-((x - 455) / 60) ** 2 - ((y - 730) / 90) ** 2))
    off = (6. * (np.sin(TAU * u - ph) - np.sin(-ph)) + 2. * (np.sin(TAU * 2 * u - ph * 1.5) - np.sin(-ph * 1.5))) * calm
    # the burst: hair is blown out and up, most at the far tips, little where it lies under her arms and robe
    free = cv2.remap(S['free'], x.astype(np.float32), y.astype(np.float32), cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE)
    blow = m['wind'] * free * step(60, 330, d) * (34 + 9 * np.sin(f * .33 - ph * 1.6))
    ox = -off * g * -dy / n * k + np.where(x < 385, 1., -1.) * blow
    oy = -off * g * np.abs(dx) / n * .9 + blow * .55 + m['wind'] * g * 6 * np.sin(f * .27 - ph * 2)
    mx, my = figure(m, x, y); mx, my = mx + ox, my + oy
    # then the pose of the still drawing
    side = mx < 330; dx, dy = mx - np.where(side, 300, 440), my - np.where(side, 330, 250); d = np.hypot(dx, dy); an = np.arctan2(dy, np.abs(dx)); n = np.maximum(d, 1); k = np.clip((330 - mx) / 45, -1, 1)
    ph = d / 95 + 1.1 * np.sin(an * 5) + np.where(side, 0, 1.4); g = step(20, 520, d) * (1 - .8 * np.exp(-((mx - 455) / 60) ** 2 - ((my - 730) / 90) ** 2))
    off = 11 * np.sin(TAU * U0 - ph) + 4.5 * np.sin(TAU * 2 * U0 - ph * 1.5 + 1) + 1.6 * np.sin(TAU * 4 * U0 - ph * 2.4); px, py = pose0_figure(mx, my)
    return px + off * g * -dy / n * k, py + off * g * np.abs(dx) / n * .9


def map_arm(m, x, y):
    u, calm, f = m['u'], m['calm'], m['f']
    x, y = figure(m, x, y)
    x, y = kit.turned(x, y, *SHOULDER, np.radians(.7) * np.sin(TAU * u) * calm + np.radians(1.5) * m['lift'])
    hem = step(560, 770, y) * (1 - step(190, 250, x))
    x = x + hem * (3.5 * (np.sin(TAU * u - y / 70) - np.sin(-y / 70)) * calm + m['wind'] * (13 + 4 * np.sin(f * .4 - y / 40)))
    y = y + hem * m['wind'] * 6
    ax, ay = kit.turned(*pose0_figure(x, y), *SHOULDER, .010 * np.sin(TAU * 2 * U0 - .6)); hem = step(560, 770, ay) * (1 - step(190, 250, ax))
    return ax + hem * (3.2 * np.sin(TAU * U0 - ay / 70) + 1.4 * np.sin(TAU * 3 * U0 + 1)), ay


def map_sleeve(m, x, y):
    u, calm, f = m['u'], m['calm'], m['f']
    x, y = figure(m, x, y); s = step(650, 900, y)
    x = x + s * (3.6 * (np.sin(TAU * u - y / 90) - np.sin(-y / 90)) * calm - m['wind'] * (12 + 5 * np.sin(f * .4 - y / 40)))
    y = y + s * (1.0 * np.sin(TAU * 2 * u) * calm + m['wind'] * 5)
    x, y = pose0_figure(x, y); s = step(650, 900, y)
    return x + s * (5 * np.sin(TAU * U0 - y / 90 + .5) + 1.6 * np.sin(TAU * 2 * U0 - y / 60)), y + s * 1.2 * np.sin(TAU * 2 * U0 + 1)


def map_body(m, x, y):
    u, calm, f = m['u'], m['calm'], m['f']
    x, y = figure(m, x, y)
    low = step(760, 990, y) * (1 - step(1110, 1262, y))                       # the lower edge of the figure stays
    inner = cv2.remap(S['inner'], x.astype(np.float32), y.astype(np.float32), cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE)
    x = x + low * (2.6 * inner * (np.sin(TAU * u - y / 170 + x / 240) - np.sin(-y / 170 + x / 240)) * calm + m['wind'] * 8 * np.sin(f * .26 - y / 120 + x / 180))
    rb = np.exp(-((x - 495) / 24) ** 2 - ((y - 290) / 26) ** 2)
    y = y + rb * (2.2 * (np.sin(TAU * 2 * u - x / 16) - np.sin(-x / 16)) * calm + m['wind'] * 6 * np.sin(f * .7 - x / 14))
    x, y = pose0_figure(x, y)
    low = step(760, 1280, y) ** 1.2; rb = np.exp(-((x - 495) / 24) ** 2 - ((y - 290) / 26) ** 2); lk = np.exp(-((x - 240) / 14) ** 2 - ((y - 425) / 42) ** 2)
    return (x + low * (5.5 * np.sin(TAU * U0 - y / 170 + x / 240) + 1.8 * np.sin(TAU * 2 * U0 - y / 110)) + rb * 1.5 * np.sin(TAU * 3 * U0 + 1) + lk * 2.6 * np.sin(TAU * 2 * U0 + .9),
            y + rb * (3.2 * np.sin(TAU * 2 * U0 - x / 16) + 1.2 * np.sin(TAU * 5 * U0)))


def map_tassel(m, x, y):
    u, calm, f = m['u'], m['calm'], m['f']
    a = (.030 * np.sin(TAU * 2 * u) + .010 * np.sin(TAU * 3 * u)) * calm + m['wind'] * (.085 + .03 * np.sin(f * .35))
    # hung from the top: turned about its knot, then as the robe
    rx, ry = kit.turned(x, y, 375, 735, a); bx, by = map_body(m, rx, ry)
    tx, ty = kit.turned(bx, by, 375, 735, .060 * np.sin(TAU * 2 * U0 - 1) + .020 * np.sin(TAU * 3 * U0 + .5)); return tx + step(840, 915, ty) * 2.2 * np.sin(TAU * 2 * U0 - 2.1), ty


def map_staff(m, x, y):
    x, y = figure(m, x, y)
    x, y = kit.turned(x, y, *GRIP, np.radians(.40) * np.sin(TAU * m['u']) * m['calm'] + np.radians(.75) * m['lift'])
    return kit.turned(*pose0_figure(x, y), *GRIP, .0045 * np.sin(TAU * U0 - .5))


def map_hand(m, x, y):
    return pose0_figure(*figure(m, x, y))


def closed(m):
    f = m['f']
    if f >= kit.ENTRANCE: return kit.closed(f, 'celeste')
    return float(step(9, 16, f) * (1 - step(32, 39, f)))          # entrance: shut while she gathers, open as the flower opens


def lids(body, c):
    """Eyelids at c, 0 open, 1 shut: the lid with its lashes slides down over the eye."""
    x0, x1, y0, y1 = 262, 392, 240, 322; x, y = X[y0:y1, x0:x1], Y[y0:y1, x0:x1]; opened = body[:, PAD:-PAD]; shut = S['shut']; base = opened[y0:y1, x0:x1].copy()
    for e in EYES:
        o = np.interp(x[0], e['x'], e['o']).astype(np.float32); z = np.interp(x[0], e['x'], e['c']).astype(np.float32); side = step(e['x'][0], e['x'][0] + 5, x) * (1 - step(e['x'][-1] - 4, e['x'][-1], x))
        lid = o + (z - o) * c; top = o - 11; lash = 7.; d = lid - y
        far = lambda edge: np.where(d < lash, edge - d, edge - lash - (d - lash) * (edge - lash - top) / np.maximum(lid - lash - top, 1))
        w = float(step(.04, .34, c)); moved = kit.take(opened, x, far(o)) * (1 - w) + kit.take(shut, x, far(z)) * w
        mask = (step(-1.2, .8, d) * step(0, 3, y - top) * side)[..., None] * min(1, c * 12); base = base * (1 - mask) + moved * mask
        rest = (step(.72, 1, c) * side * step(0, 3, y - top) * (1 - step(14, 20, y - z)))[..., None]; base = base * (1 - rest) + shut[y0:y1, x0:x1] * rest
    out = body.copy(); out[y0:y1, x0 + PAD:x1 + PAD] = base; return out


# ---- the parts of the picture
def hall_and_light(m):
    u, dim = m['u'], m['dim']
    tint = np.array([.57, .54, .70], np.float32)                                # darker and a little violet, so white gold stands out
    im = S['hall'] * (1 - dim * (1 - tint))
    pulse = .5 + .5 * np.sin(TAU * 2 * (U0 + u * m['calm']) + .4)
    glow(im, 360, 330, 235, 294, WARM, (.20 + .05 * pulse) * (1 - .75 * dim), .85)
    ang = np.arctan2(X[::4, ::4] - 400, Y[::4, ::4] + 260); ray = 0.
    for c, b, n, p in ((-.42, .050, 1, 0.), (-.22, .075, 2, 1.7), (-.02, .055, 1, 3.1), (.17, .085, 1, 4.6), (.36, .045, 2, 5.5)):
        now = .55 + .45 * np.sin(TAU * n * U0 + p); swell = 1 + .14 * (np.sin(TAU * n * u + p) - np.sin(p)) * .5 * m['calm']
        ray = ray + np.exp(-((ang - c - .012 * np.sin(TAU * (U0 + u * m['calm']) + p)) / b) ** 2) * now * swell
    ray = cv2.resize(ray.astype(np.float32), (W, H)) * (step(-60, 330, Y) * (1 - step(620, 1180, Y))) * .085 * (1 - .6 * dim)
    kit.add(im, ray[..., None] * np.array(WARM, np.float32))
    return im


def great_flower(im, m):
    """The wow: circle, beams, the great lotus and the rings, all behind her."""
    f = m['f']
    if not 20 <= f < 89: return
    back = bell(f, 24, 40, 62, 82)
    # light in the middle of the flower: a soft warm heart, never a flash
    glow(im, BASE[0], 340, 230, 250, (1., .78, .45), .20 * back)
    # beams
    for i in range(12):
        a = TAU * i / 12 + .26 + (f - 24) * .006
        length = (560 + 120 * (i % 2)) * (.35 + .65 * float(step(24, 46, f)))
        kit.sprite(im, S['beam'], MIDDLE[0] + np.sin(a) * length / 2, MIDDLE[1] - np.cos(a) * length / 2, 20, length / 2, a, (1., .84, .50), .26 * bell(f, 26, 40, 56, 76))
    # the magic circle: grows out of the small one under her flower, stands up behind her, and goes back
    g = float(step(23, 43, f) * (1 - step(62, 83, f)))
    if g > .01:
        cx = 120 + (MIDDLE[0] - 120) * g; cy = 378 + (MIDDLE[1] - 378) * g; ax = 112 + (392 - 112) * g; ay = 33 + (392 - 33) * g
        col = np.array([1., .86, .56], np.float32)
        disc = S['greatdisc']; tex = np.dstack([disc[..., None] * col, disc]).astype(np.float32)
        paint(im, tex, cx, cy, ax, ay, np.radians(5.7) * (1 - g), strength=(.55 * bell(f, 24, 34, 62, 82)) * (1 - .55 * float(step(34, 46, f))), cover=.5, spin=(f - 24) * .012)
        paint(im, tex, cx, cy, ax * .60, ay * .60, 0, strength=.16 * bell(f, 30, 40, 58, 76), cover=.3, spin=-(f - 24) * .02)
    # the lotus: three rows of petals, opening one after the other from the middle outward, then folding into her hand
    # a great open flower round a point behind her: every tip stays on the card. The row behind first, petal by petal from the top
    rows = (((0, -36, 36, -72, 72, -108, 108, -146, 146), 368, 222, 25.0, .96), ((-18, 18, -54, 54, -90, 90, -126, 126), 272, 174, 31.0, .97))
    for angles, full, wide, first, strength in rows:
        for k, ang in enumerate(angles):
            t0 = first + k * 1.25
            o = float(step(t0, t0 + 12, f)); o = 1 - (1 - o) ** 1.6                    # opening
            back_ = float(step(60 + (8 - k) * .6, 78 + (8 - k) * .6, f))              # folding into the hand
            if o <= 0 or back_ >= 1: continue
            over_ = .07 * np.sin(np.pi * step(t0 + 6, t0 + 21, f))                     # a little past the place and back
            a = np.radians(ang) * (.30 + .70 * o + over_) + np.radians(.22) * (f - 40) * float(step(30, 46, f))
            ln = full * (.30 + .70 * o) * (1 - .90 * back_)
            wd = wide * (.34 + .66 * o) * (1 - .88 * back_)
            bx = BASE[0] + (PALM[0] - BASE[0]) * back_; by = BASE[1] + (PALM[1] + 10 - BASE[1]) * back_ - 90 * np.sin(np.pi * back_)
            a = a * (1 - .75 * back_)
            s = strength * float(step(t0, t0 + 7, f)) * (1 - float(step(68 + (8 - k) * .6, 83 + (8 - k) * .6, f)))
            paint(im, S['lotus'], bx, by, wd / 2, ln / 2, a, pivot=(.5, .97), strength=s, cover=.86)
    # a little shade under the small flower, so that it stays in front of the great one
    glow(im, PALM[0], PALM[1] + 4, 96, 82, (.20, .15, .30), .42 * back, 1.)
    # two rings run out from her palm
    for t0, span, far, s in ((24, 28, 900, .95), (30, 30, 700, .60)):
        k = (f - t0) / span
        if 0 < k < 1:
            r = 24 + far * (1 - (1 - k) ** 2.2)
            kit.sprite(im, S['wavefront'], PALM[0], PALM[1], r, r, 0, (1., .93, .74), s * float(step(0, .18, k)) * (1 - k) ** 1.1)
    # motes thrown out of the heart of the flower
    for a, far, t0, r in S['motes']:
        k = (f - t0) / 40
        if 0 < k < 1:
            d = far * (1 - (1 - k) ** 2)
            kit.sprite(im, 'star', MIDDLE[0] + np.cos(a) * d, MIDDLE[1] + 40 + np.sin(a) * d * 1.15 - 40 * k, r * 1.6, r * 1.6, 0, (1., .95, .78), np.sin(np.pi * k) ** 1.4)


def spiral_petals(im, m, front):
    """Petals that wind round her from the floor upward, then go into her hand."""
    f = m['f']
    if not 26 <= f < 89: return
    for p0, rad, order, size, tumble, spin in S['spiral']:
        k = (f - 27 - order * 22) / 40
        if not 0 < k < 1: continue
        th = p0 + k * 7.4; depth = np.sin(th)
        if (depth > 0) != front: continue
        r = (330 - 110 * k) * rad
        x = 370 + np.cos(th) * r; y = 1130 - 940 * k + depth * r * .26
        home = float(step(.62, 1, k)); x += (PALM[0] - x) * home; y += (PALM[1] - y) * home
        sz = min(14., size * (.92 + .12 * depth)) * (1 - .55 * home); s = float(step(0, .12, k) * (1 - step(.78, .96, k)))
        if front: s *= clear_of_face(x, y, sz)
        turn = th + tumble + spin * k; flat = .58 + .42 * abs(np.cos(tumble + 9 * k))
        kind = 'petal white' if round(order * len(S['spiral'])) % 4 else 'petal rose'      # white gold, a few rose like the one in her hair
        paint(im, S[kind], x, y, sz * 1.5, sz * 1.5 * flat, turn, strength=(.96 if front else .72) * s)


def small_things(im, m, front):
    """The loop's petals and dust: at most 27 at once."""
    u, calm = m['u'], m['calm']; strength = float(step(56, 86, m['f'])) if m['f'] < kit.ENTRANCE else 1.
    if strength <= 0: return
    if not front:
        for x, y, rise, off, r, p in S['dust']:
            q = (u + off) % 1; kit.sprite(im, 'dot', x + 10 * np.sin(TAU * u + p), y - rise * q, r * 1.6, r * 1.6, 0, WARM, .80 * np.sin(np.pi * q) ** 2 * strength)
    for x, y, fall, off, r, sway, p, near in S['petals']:
        if near != front: continue
        q = (u + off) % 1; px, py = x + 70 * q + sway * np.sin(TAU * u + p), y + fall * q; rr = r * (1.35 if near else 1)
        s = .82 * np.sin(np.pi * q) ** .8 * strength
        if near: s *= clear_of_face(px, py, rr) * clear_of_face(px - 40, py - 60, rr)
        flat = .55 + .45 * abs(np.cos(TAU * 2 * u + p))
        paint(im, S['petal near'], px, py, rr * 1.5, rr * 1.5 * flat, .6 + .8 * np.sin(TAU * u + p), strength=s)


def halo(im, m):
    """Dims while her light gathers and lights again segment by segment, round from the gap."""
    u, f = m['u'], m['f']
    ca = np.radians(.55) * np.sin(TAU * u) * m['calm'] + .014 * np.sin(TAU * U0 + 2)
    sx, sy = kit.turned(X[:520], Y[:520], *HALO, ca)
    ang = S['angle'][:520]; dimmed = float(step(3, 22, f)) if f < kit.ENTRANCE else 0.
    k = np.ones_like(ang); fresh = np.zeros_like(ang)
    if 3 < f < 80:
        lit = np.zeros_like(ang)
        for i in range(10):
            t0 = 30 + i * 2.6; inside = step(i * 31.3 - 4, i * 31.3 + 2, ang) * (1 - step((i + 1) * 31.3 - 2, (i + 1) * 31.3 + 4, ang)) if i < 9 else step(i * 31.3 - 4, i * 31.3 + 2, ang)
            lit = np.maximum(lit, inside * float(step(t0, t0 + 6, f)))
            fresh = np.maximum(fresh, inside * bell(f, t0, t0 + 6, t0 + 8, t0 + 24))
        k = 1 - .80 * dimmed * (1 - lit)
    pulse = .5 + .5 * np.sin(TAU * 2 * (U0 + u * m['calm']) + .4); swell = 1 + .12 * (np.sin(TAU * 2 * u) * m['calm'])
    haze = kit.take(S['haze'], sx, sy)
    run = np.exp(-(((S['angle'][:520] - 360 * (U0 + u) + 180) % 360 - 180) / 16) ** 2)
    part = im[:520]
    over_flower = bell(f, 30, 42, 60, 78)
    if over_flower > 0:          # a little shade round the ring, so that it still reads before the great flower
        shade = np.clip(haze * 2.2, 0, 1)[..., None] * (.34 * over_flower); part *= 1 - shade * np.array([.55, .70, .80], np.float32)
    a = (haze * ((.20 + .18 * pulse * swell) * (.90 + .10 * pulse) * k + .5 * run * (1 - dimmed)))[..., None]
    part *= 1 - .85 * a; part += a * np.array(WARM, np.float32) * (1 - .15 * np.clip(part, 0, 1))
    if fresh.max() > 0:
        kit.add(part, (haze * fresh * 1.5)[..., None] * np.array([1., .82, .48], np.float32))
    lay = kit.take(S['halo'], sx, sy)
    kit.over(part, lay * k[..., None], (.90 + .10 * pulse))
    for i, deg in enumerate((71, 112, 148, 187, 233, 275, 322, 17)):          # a small star at each spike as it lights
        at = (deg - 47) % 360; t0 = 30 + min(9, at // 31.3) * 2.6
        s = bell(f, t0, t0 + 6, t0 + 7, t0 + 22)
        if s > 0:
            r = 158 if deg not in (17, 322) else 150
            kit.sprite(im, 'star', HALO[0] + np.cos(np.radians(deg)) * r, HALO[1] - np.sin(np.radians(deg)) * r, 24, 24, 0, (1., .96, .84), s)


def figure_layers(im, m):
    """Her and her staff. Returns the rim light that belongs to what is seen."""
    rim = np.zeros((H, W), np.float32)
    c = closed(m)
    for name, mp in (('hair', map_hair), ('arm-flower', map_arm), ('sleeve-staff', map_sleeve), ('body', map_body), ('tassel', map_tassel), ('staff', map_staff), ('hand-staff', map_hand)):
        x, y = mp(m, X, Y); x = x + PAD
        pic = lids(S['body'], c) if name == 'body' and c > 0 else S[name]
        lay = kit.take(pic, x, y)
        if m['dim'] > 0: lay[..., :3] *= 1 - m['dim'] * (1 - np.array([.90, .88, .95], np.float32))
        kit.over(im, lay)
        if 20 < m['f'] < 88:
            r = cv2.remap(S['rim ' + name], x.astype(np.float32), y.astype(np.float32), cv2.INTER_LINEAR)
            rim *= 1 - lay[..., 3]; rim += r
    return rim


def her_magic(im, m):
    """Crystal of the staff, circle and flower over her palm."""
    u, calm, f = m['u'], m['calm'], m['f']; ul = U0 + u * calm
    pulse = .5 + .5 * np.sin(TAU * 2 * ul + .4); swell = 1 + .07 * np.sin(TAU * 2 * u) * calm
    charge = bell(f, 6, 26, 30, 50); home = bell(f, 62, 73, 74, 89)
    # crystal
    great = bell(f, 34, 46, 54, 74)
    glow(im, 640, 170, 46, 55, WARM, (.10 + .16 * pulse) * swell + .34 * great, .85)
    tw = max(0., np.sin(TAU * ul + .3)) ** 6
    kit.sprite(im, 'star', 652, 140, 26 * tw + 1 + 34 * great, 26 * tw + 1 + 34 * great, 0, (1., .97, .88), max(tw, great))
    # where her flower is now
    bob = (7. * np.sin(TAU * 2 * u) + 1.2 * np.sin(TAU * u)) * calm
    lift0 = -4.5 * np.sin(TAU * 2 * U0 - .6) - 3 - 1.5 * np.sin(TAU * U0 + 1)
    lift = lift0 - bob - 14 * m['lift']
    fx, fy = ROOT_
    glow(im, 115, 430, 85, 85, WARM, (.05 + .07 * pulse) * swell + .12 * charge, .85)
    # the circle under it
    s = (.75 + .2 * pulse) * .72
    disc = S['disc']; tex = np.dstack([disc[..., None] * np.array([1, .92, .74], np.float32), disc]).astype(np.float32)
    wide = 1 + .22 * charge
    paint(im, tex, fx - 10, fy - 6 + lift, 112 * wide, 33 * wide, np.radians(5.7), strength=min(1, s * (1 + .3 * charge)), cover=.85, spin=TAU * (U0 + u * calm) + 2.4 * charge)
    # the flower: draws itself into a bud while gathering, opens wider than before at the release
    open_ = bell(f, 27, 38, 46, 70); bud = bell(f, 4, 22, 24, 33)
    sx = (1 + .014 * np.sin(TAU * 2 * ul + .8)) * (1 - .22 * bud + .26 * open_ + .07 * home)
    sy = (1 + .010 * np.sin(TAU * 2 * ul + 2.4)) * (1 - .04 * bud + .20 * open_ + .06 * home)
    y0, y1, x0, x1 = 140, 460, 0, 330
    py = fy + (Y[y0:y1, x0:x1] - fy - lift) / sy; px = fx + (X[y0:y1, x0:x1] - fx) / sx + (fy - py) * .012 * np.sin(TAU * ul + .3)
    part = im[y0:y1, x0:x1]
    a = (kit.take(S['flowerglow'], px, py) * ((.20 + .16 * pulse) * swell + .50 * charge + .26 * open_ + .22 * home))[..., None]
    part *= 1 - .85 * np.clip(a, 0, 1); part += a * np.array(WARM, np.float32) * (1 - .15 * np.clip(part, 0, 1))
    fl = kit.take(S['flower'], px, py); kit.over(part, fl, .92 + .08 * pulse)
    if charge + home > 0: kit.add(part, fl[..., :3] * (.45 * charge + .25 * home))
    k = .5 + .5 * np.sin(TAU * 3 * ul + .2)
    r = 17 + 9 * k + 30 * charge + 14 * home
    kit.sprite(im, 'star', 126, fy + lift - 66 * sy, r, r, 0, (1., .97, .88), min(1, .55 + .4 * k + charge))


def gathering(im, m):
    """Light comes in from all round to her palm."""
    f = m['f']
    if not 1 < f < 34: return
    for t0, far in ((5, 250), (13, 200)):          # two rings that close on her palm: her light is drawn in
        k = (f - t0) / 18
        if 0 < k < 1:
            r = 18 + far * (1 - k) ** 1.3
            kit.sprite(im, S['wavefront'], PALM[0], PALM[1], r, r, 0, (1., .86, .54), .70 * np.sin(np.pi * k) ** .8)
    for a, far, t0, r, turn, kind in S['gather']:
        k = (f - t0) / 20
        if not 0 < k < 1: continue
        def place(k):
            d = far * (1 - k ** 1.7); an = a + turn * k
            return PALM[0] + np.cos(an) * d, PALM[1] + np.sin(an) * d * .9
        kit.sprite(im, 'dot', *place(k), 14, 14, 0, (1., .76, .38), .55 * float(step(0, .25, k) * (1 - step(.74, 1, k))) * clear_of_face(*place(k), 14))
        x, y = place(k); xb, yb = place(max(0, k - .09)); s = float(step(0, .25, k) * (1 - step(.74, 1, k)))
        s *= clear_of_face(x, y, r)
        length = np.hypot(x - xb, y - yb)
        if length > 4: kit.sprite(im, 'ember', (x + xb) / 2, (y + yb) / 2, min(14, length * .9), r * .7, np.arctan2(y - yb, x - xb), (1., .86, .55), .85 * s)
        kit.sprite(im, 'star' if kind == 0 else 'dot', x, y, r * 1.2, r * 1.2, 0, (1., .96, .82), s)


def frame(f):
    m = movement(f)
    if f == 0: return S['still'].copy()
    im = hall_and_light(m)
    great_flower(im, m)
    spiral_petals(im, m, False)
    small_things(im, m, False)
    halo(im, m)
    rim = figure_layers(im, m)
    light = bell(f, 27, 40, 60, 80)
    if light > 0: kit.add(im, (rim * .62 * light)[..., None] * np.array([1., .80, .52], np.float32))
    her_magic(im, m)
    gathering(im, m)
    spiral_petals(im, m, True)
    small_things(im, m, True)
    im = np.clip(im, 0, 1)
    # picture 0 is the still drawing itself; it gives way to the layers while nothing has moved yet
    keep = 1 - float(step(0, 12, f))
    if keep > 0: im = im * (1 - keep) + S['still'] * keep
    return im


if __name__ == '__main__':
    kit.film(__file__, prepare, frame)
