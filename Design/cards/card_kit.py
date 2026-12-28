"""card_kit.py: what every moving hero card shares (Design/CARDS.md): size, time, how much may move, layers, small light
pictures, the film and its checks. A card is one file beside this one with prepare() and frame(f):

    import card_kit as kit
    def prepare(): ...                    # load layers, make masks; runs once in every worker
    def frame(f): ...; return picture     # float RGB, 1280 x 720 x 3, 0 to 1
    if __name__ == '__main__': kit.film(__file__, prepare, frame)

python -I is not needed: run  python Design/cards/<hero>_card.py <out folder> [picture numbers...]
With numbers only those pictures are written (a cheap look). Without them the whole film, its mp4 and the checks:
that is a heavy job, take the lock first (D:/AnimeArt/HeroGacha/work/worker-rules.md)."""
import os, subprocess, sys
from multiprocessing import Pool
from pathlib import Path
import numpy as np, cv2

ROOT = Path(__file__).resolve().parents[2]
W, H, FPS, ENTRANCE, LOOP, TAU = 720, 1280, 30, 90, 180, 2 * np.pi
FILM = ENTRANCE + 2 * LOOP
Y, X = np.mgrid[0:H, 0:W].astype(np.float32)

# How much may move in the loop: largest way from rest to one side, card pixels and degrees.
BREATH, HEAD, HEAD_TURN = 3., 2., .6
LIMB_TURN, LIMB_END = .8, 6.
LOOSE_TIP, ELEMENT = 16., 10.
BITS, BIT_RADIUS = 30, 14.
GLOW_SWELL = .15
ENTRANCE_LOOSE, ENTRANCE_BODY = 3., 2.          # so many times more in the entrance
GATHER, RELEASE, SETTLE = (0, 24), (24, 48), (48, ENTRANCE)          # the beats of the entrance, in pictures
BLINK_AT = dict(lin=.35, celeste=.65)


def step(a, b, x):
    """0 before a, 1 after b, soft between."""
    x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def moment(f):
    """For picture f of the film: u, the moment of the loop (0 to 1), and calm, the share of all movement. Picture 0 is
    the still drawing (calm 0), picture ENTRANCE is the first of the loop (u 0, calm 1)."""
    return ((f - ENTRANCE) / LOOP) % 1, float(step(0, 18, f))


def swing(n, u, lag=0.):
    """A swing with n turns in a loop, -1 to 1; lag: how far behind, radians."""
    return np.sin(TAU * n * u - lag)


def closed(f, hero):
    """How far the eyes are shut in picture f: one blink in a loop."""
    u, calm = moment(f); t = ((u - BLINK_AT[hero]) % 1) * LOOP
    if calm < 1: return 0.
    return float(step(0, 5, t)) if t < 5 else 1. if t < 7 else 1. - float(step(7, 16, t)) if t < 16 else 0.


def read(path):
    """A picture file as float RGB or RGBA, 0 to 1, colour not times cover."""
    a = cv2.imdecode(np.fromfile(str(path), np.uint8), cv2.IMREAD_UNCHANGED).astype(np.float32) / 255
    return a[..., [2, 1, 0, 3]] if a.shape[2] == 4 else a[..., ::-1].copy()


def layer(hero, name):
    """A painted layer of Assets/Art/<hero>/moving, colour times cover, in the size it was saved in."""
    a = read(ROOT / 'Assets/Art' / hero / 'moving' / f'{name}.png'); a[..., :3] *= a[..., 3:]; return a


def still(hero):
    """The drawing the card shows when nothing moves. Picture 0 of the film has to be this."""
    return read(ROOT / 'Assets/Art' / hero / 'moving' / 'still.png')[..., :3]


def take(picture, x, y):
    """The picture seen at the places x, y (a net that moves it: give for every point where it comes from)."""
    return np.clip(cv2.remap(picture, x.astype(np.float32), y.astype(np.float32), cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT), 0, 1)


def turned(x, y, cx, cy, a):
    """Places turned about cx, cy by a radians."""
    c, s = np.cos(a), np.sin(a); p, q = x - cx, y - cy; return cx + c * p + s * q, cy - s * p + c * q


def over(im, lay, strength=1.):
    """A layer (colour times cover) laid over the picture, in place."""
    im *= 1 - lay[..., 3:] * strength; im += lay[..., :3] * strength


def add(im, light):
    """Adds light without running over white, in place."""
    im += (1 - np.clip(im, 0, 1)) * np.clip(light, 0, 1)


# ---- small pictures, white, as cover; colour is given when drawn
def _tile(n=128):
    y, x = np.mgrid[0:n, 0:n].astype(np.float32); return (x + .5) / n * 2 - 1, (y + .5) / n * 2 - 1


def _shapes():
    x, y = _tile(); r = np.hypot(x, y)
    dot = np.exp(-(r / .42) ** 2) * (1 - step(.85, 1, r))
    ring = np.exp(-((r - .86) / .045) ** 2) + .35 * np.exp(-((r - .80) / .12) ** 2)
    d = np.abs(y / .55 + .3 * (x * x - .4)) - .9 * np.clip(1 - x * x, 0, 1) * (1 - .35 * x); petal = (1 - step(-.04, .04, d)) * (np.abs(x) < 1)
    star = 1 - step(.80, 1.0, np.sqrt(np.abs(x)) + np.sqrt(np.abs(y)))
    ember = np.exp(-(x / .9) ** 2 * 2 - (y / .28) ** 2 * 2) * (1 - step(.85, 1, r))
    return {k: np.clip(v, 0, 1).astype(np.float32) for k, v in dict(dot=dot, ring=ring, petal=petal, star=star, ember=ember).items()}


SHAPES = _shapes()


def sprite(im, shape, x, y, rx, ry=None, turn=0., colour=(1, 1, 1), strength=1., light=True):
    """One small picture: middle x, y, half size rx, ry, turned by turn radians. shape: a name in SHAPES or a cover
    picture of your own. light: added as light, else laid over."""
    ry = rx if ry is None else ry; a = SHAPES[shape] if isinstance(shape, str) else shape
    if strength <= .004 or rx < .5 or ry < .5: return
    c, s = np.cos(turn), np.sin(turn); n, m = a.shape[1], a.shape[0]
    M = np.array([[c * 2 * rx / n, -s * 2 * ry / m, x - c * rx + s * ry], [s * 2 * rx / n, c * 2 * ry / m, y - s * rx - c * ry]], np.float32)
    far = int(np.hypot(rx, ry)) + 2; x0, y0 = max(0, int(x) - far), max(0, int(y) - far); x1, y1 = min(W, int(x) + far), min(H, int(y) + far)
    if x1 <= x0 or y1 <= y0: return
    M[0, 2] -= x0; M[1, 2] -= y0
    cover = (cv2.warpAffine(a, M, (x1 - x0, y1 - y0), flags=cv2.INTER_LINEAR) * strength)[..., None]; part = im[y0:y1, x0:x1]; paint = np.array(colour, np.float32)
    if light: add(part, cover * paint)
    else: part *= 1 - cover; part += cover * paint


# ---- the film and its checks
def check(out):
    """Reads the written film and says what breaks the rule. Returns the number of faults."""
    p = [cv2.imdecode(np.fromfile(str(out / f'{f:04d}.png'), np.uint8), 1).astype(np.float32) for f in range(FILM)]
    hero_still = out / 'still-check.png'; faults = 0
    bright = np.array([(a[..., 0] * .11 + a[..., 1] * .59 + a[..., 2] * .30).mean() for a in p]) / 255 * 100
    step_ = np.abs(np.diff(bright)); near = np.array([np.abs(p[f + 1] - p[f]).mean() for f in range(FILM - 1)])
    loop_near = near[ENTRANCE:].max()
    def say(text, ok):
        nonlocal faults; faults += not ok; print(f"{'ok   ' if ok else 'WRONG'} {text}")
    say(f"brightness, one picture to the next, entrance: {step_[:ENTRANCE].max():.2f} % (at most 2)", step_[:ENTRANCE].max() <= 2)
    say(f"brightness, one picture to the next, loop: {step_[ENTRANCE:].max():.2f} % (at most 1)", step_[ENTRANCE:].max() <= 1)
    say(f"brightness over the whole film: {bright.max() - bright.min():.1f} % (at most 12)", bright.max() - bright.min() <= 12)
    seam = np.abs(p[FILM - 1] - p[ENTRANCE]).mean()
    say(f"end of the loop to its start: {seam:.2f} of 255, largest step in the loop {loop_near:.2f}", seam <= loop_near * 1.2 + .2)
    say(f"entrance into the loop: {near[ENTRANCE - 1]:.2f} of 255", near[ENTRANCE - 1] <= loop_near * 1.5 + .5)
    if hero_still.exists():
        s = cv2.imdecode(np.fromfile(str(hero_still), np.uint8), 1).astype(np.float32); d = np.abs(p[0] - s).mean()
        say(f"picture 0 against the still drawing: {d:.2f} of 255 (at most 6)", d <= 6)
    return faults


_FRAME = None


def _start(prepare):
    cv2.setNumThreads(1); prepare()


def _one(job):
    f, out, frame = job; im = frame(f)
    cv2.imencode('.png', (np.clip(im, 0, 1)[..., ::-1] * 255 + .5).astype(np.uint8), [cv2.IMWRITE_PNG_COMPRESSION, 1])[1].tofile(str(out / f'{f:04d}.png')); return f


def film(card, prepare, frame):
    """Runs a card: see the top of this file. The hero is the card's file name up to '_card'."""
    hero = Path(card).stem.split('_card')[0]; out = Path(sys.argv[1]); out.mkdir(parents=True, exist_ok=True)
    todo = [int(a) for a in sys.argv[2:]] or list(range(FILM))
    with Pool(min(int(os.environ.get('JOBS', 4)), len(todo)), _start, (prepare,)) as pool:
        for _ in pool.imap_unordered(_one, [(f, out, frame) for f in todo]): pass
    print('written', len(todo), 'pictures to', out)
    if len(todo) != FILM: return
    cv2.imencode('.png', (still(hero)[..., ::-1] * 255 + .5).astype(np.uint8))[1].tofile(str(out / 'still-check.png'))
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-framerate', str(FPS), '-i', str(out / '%04d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', str(out.parent / f'{hero}-card.mp4')], check=True)
    print('film', out.parent / f'{hero}-card.mp4'); print('faults', check(out))
