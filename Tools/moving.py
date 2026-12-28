"""moving.py [hero...]: makes the large card that moves, out of the layers in Assets/Art/<hero>/moving, into Assets/UI/Resources/Cards/<hero>/.

  moving.png     all layers in one packed picture. Colours times cover, values as painted (not linear), no smaller copies
  moving.bytes   the net that is laid over the layers and how each of its points moves. Puppet.cs in the game only plays it and knows nothing of any hero

The way of moving is that of the designer's renderer (Lin: recipes/lin-moving-card-red.py in the art storage, Celeste: Design/celeste/moving_card.py). Here it is worked out for every point of the net
and written as a sum of swings with 1 to N turns in a loop. So the end always fits the beginning. Order, bones, the path of the dragon and the blink come out of joints.json.
A new hero: a function like lin() that calls the helpers of Card, and an entry in HEROES. All places are pixels of the card, y from the top, unless a hero is drawn on a larger sheet ("card" in joints.json gives its scale, Card.size); u runs from 0 to 1 in a loop."""
import json, struct, sys, uuid
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
W, H, SEEN = 720, 1280, 1247                    # the card; the drawing "portrait" is the upper 1247 lines of them
SCALE = 668 / 720                               # one point of the card is one point of the packed picture
N, T = 6, 32                                    # swings with 1 to N turns; moments of the loop that are worked out for them
STEPS = 72                                      # entries of a table of strength over the loop
TAU = 2 * np.pi
WHOLE, SWEEP, LID, LASH, REST, FIRE = range(6)  # kinds of points, the same in Puppet.cs
U = np.arange(T) / T
Y, X = np.mgrid[0:H, 0:W].astype(np.float32)


def step(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)
def w(n, p=0., u=U): return np.sin(TAU * n * u + p)
def blur(a, s):
    r = int(s * 3) + 1; k = np.exp(-.5 * (np.arange(-r, r + 1) / s) ** 2); k /= k.sum()
    for ax in (0, 1):
        p = np.pad(a, [(r, r) if i == ax else (0, 0) for i in range(a.ndim)], "edge"); a = sum(v * np.take(p, range(i, i + a.shape[ax]), ax) for i, v in enumerate(k))
    return a.astype(np.float32)
def sized(a, wide, high):
    a = a if a.ndim == 3 else a[..., None]; return np.dstack([np.asarray(Image.fromarray(a[..., i].astype(np.float32)).resize((wide, high), Image.LANCZOS if wide < a.shape[1] else Image.BICUBIC)) for i in range(a.shape[2])])
def turned(x, y, cx, cy, a): c, s = np.cos(a), np.sin(a); p, q = x - cx, y - cy; return cx + c * p + s * q, cy - s * p + c * q


class Card:
    def __init__(s, hero, start):
        s.hero, s.start = hero, start; s.dir = ROOT / "Assets/Art" / hero / "moving"; s.j = json.loads((s.dir / "joints.json").read_text()); s.tiles = []; s.points = []; s.faces = []; s.groups = []; s.bits = []; s.count = 0
        s.size = 1.; s.flame = s.noise = None; b = s.j["blink"]; s.blink = (b.get("starts") or b["starts_at_frame"], b["down"], b["shut"], b["up"])

    def load(s, name):
        """A layer, colour times cover."""
        a = np.asarray(Image.open(s.dir / f"{name}.png").convert("RGBA"), np.float32) / 255; return np.dstack([a[..., :3] * a[..., 3:], a[..., 3]])

    def tile(s, a, scale=None):
        """Puts a picture on the packed sheet. Gives a number; at() turns places in it into places on the sheet once all is packed."""
        scale = scale or SCALE * s.size          # size: how large the layers now are on the card
        if scale != 1: a = np.clip(sized(a, max(2, round(a.shape[1] * scale)), max(2, round(a.shape[0] * scale))), 0, 1); a[..., :3] = np.minimum(a[..., :3], np.maximum(a[..., 3:], a[..., :3].max(-1, keepdims=True) * (a[..., 3:] < .001)))
        s.tiles.append(a); return len(s.tiles) - 1

    def group(s, power=1., cover=1.):
        """Points that share one strength over the loop. cover: 1 covers what is behind, 0 only adds light."""
        p = np.broadcast_to(np.asarray(power(np.arange(STEPS) / STEPS) if callable(power) else power, float), STEPS); s.groups.append((p, cover)); return len(s.groups) - 1

    def net(s, group, tile, uv, path, tri, alpha=1., kind=WHOLE, extra=(0, 0), colour=(1, 1, 1)):
        """uv: places in the tile, 0 to 1, y from the top. path: (points, T, 2), where each point is at each moment."""
        n = len(uv); path = np.broadcast_to(np.asarray(path, float), (n, T, 2)); f = np.fft.rfft(path, axis=1) / T; mid = f[:, 0].real; sw = np.stack([2 * f[:, 1:N + 1].real, -2 * f[:, 1:N + 1].imag], 2)          # (points, N, cos|sin, x|y)
        s.points.append(dict(group=group, tile=tile, uv=np.asarray(uv, float), mid=mid, sw=sw, alpha=np.broadcast_to(np.asarray(alpha, float), n), kind=kind, extra=np.broadcast_to(np.asarray(extra, float), (n, 2)), colour=colour))
        s.faces.append(np.asarray(tri, int).reshape(-1) + s.count); s.count += n

    def layer(s, a, move, grid=30, alpha=None, power=1., cover=1., band=4, side=0):
        """A picture as large as the card under a net of squares. Cut into strips, so that empty places need no room. move(x, y) gives the paths of these places. side: so many mirrored columns more left and right, for what reaches the edge of the card and sways."""
        if side: a = np.pad(a, ((0, 0), (side, side), (0, 0)), "reflect")
        g = s.group(power, cover); x0, x1, y0, y1 = box(a); 
        for top in range(y0, y1, grid * band):
            low = min(top + grid * band, y1); bx = np.where(a[max(0, top - 1):low + 1, :, 3].max(0) > .004)[0]
            if not len(bx): continue
            lx, rx = bx[0], bx[-1] + 1; nx = max(1, round((rx - lx) / grid)); ny = max(1, round((low - top) / grid)); xs, ys = np.linspace(lx, rx, nx + 1), np.linspace(top, low, ny + 1); gx, gy = np.meshgrid(xs, ys); gx, gy = gx.ravel(), gy.ravel(); rx0 = gx - side
            pad = 3; px0, py0, px1, py1 = lx - pad, top - pad, rx + pad, low + pad; part = np.pad(a, ((pad, pad), (pad, pad), (0, 0)), "edge")[py0 + pad:py1 + pad, px0 + pad:px1 + pad]; t = s.tile(part)
            tri = []
            for j in range(ny):
                for i in range(nx):
                    if a[max(0, int(ys[j]) - 1):int(ys[j + 1]) + 2, max(0, int(xs[i]) - 1):int(xs[i + 1]) + 2, 3].max() > .004: k = j * (nx + 1) + i; tri += [k, k + 1, k + nx + 2, k + nx + 2, k + nx + 1, k]
            s.net(g, t, np.stack([(gx - px0) / (px1 - px0), (gy - py0) / (py1 - py0)], 1), move(rx0, gy), tri, 1. if alpha is None else alpha(rx0, gy))

    def sprite(s, tile, x, y, rx, ry, power=1., cover=1., turn=0., colour=(1, 1, 1), kind=WHOLE, extra=(0, 0), uv=((0, 0), (1, 0), (1, 1), (0, 1))):
        """A single small picture: middle, half size and turn may each change over the loop."""
        q = lambda v: np.broadcast_to(np.asarray(v, float), T); x, y, rx, ry, turn = map(q, (x, y, rx, ry, turn)); c, d = np.cos(turn), np.sin(turn); p = np.stack([np.stack([x + a * rx * c - b * ry * d, y + a * rx * d + b * ry * c], 1) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
        s.net(s.group(power, cover), tile, np.array(uv, float), p, [0, 1, 2, 2, 3, 0], kind=kind, extra=extra, colour=colour)

    def drift(s, tile, rows, half, cover=1.):
        """Petals and dust that cross the card. rows: x, y, way in x and y, begin, rounds in a loop, size, sway, its turns and begin, angle and its sway, how much smaller at the end, how flat it turns, strength, power of its rise and fall, near (keeps clear of the middle: x, y, half width, half height, from, to)."""
        g = s.group(1., cover)
        for r in rows:
            s.bits.append((s.count, r, half)); s.net(g, tile, [(0, 0), (1, 0), (1, 1), (0, 1)], np.zeros((4, 1, 2)), [0, 1, 2, 2, 3, 0])

    def lids(s, opened, shut, eyes, area, lash, tall, soft, move, side):
        """The eyelids: the lid with its lashes slides down over the eye. Three nets for each eye: the open lid drawn down, the shut one as it comes, and at the end the shut eye as it was painted. side: soft ends left and right."""
        x0, x1, y0, y1 = area; pic = {k: s.tile(np.asarray(v)[y0:y1, x0:x1]) for k, v in (("o", opened), ("z", shut))}; at = lambda x, y: np.stack([(x - x0) / (x1 - x0), (y - y0) / (y1 - y0)], 1)
        for e in eyes:
            xs = np.linspace(e["x"][0], e["x"][-1], 15); o, z = np.interp(xs, e["x"], e["o"]), np.interp(xs, e["x"], e["c"]); edge = step(xs[0], xs[0] + side[0], xs) * (1 - step(xs[-1] - side[1], xs[-1], xs)); top = o - tall
            for name, kind, own in (("o", LID, o), ("z", LASH, z)):
                rows = [(top, top, 0.), (top + soft, top + soft * (own - lash - top) / np.maximum(o - lash - top, 1), 1.), (None, own - lash, 1.), (0, own, 1.), (1, own + 1, 0.)]; p, uv, al, ex = [], [], [], []
                for k, (yo, src, a) in enumerate(rows):
                    a0, a1 = (yo, yo) if k < 2 else ((o - lash, z - lash) if k == 2 else (o + yo, z + yo)); p.append(np.stack([xs, a0], 1)); ex.append(np.stack([0 * xs, a1 - a0], 1)); uv.append(at(xs, src)); al.append(a * edge)
                ex = [e * s.size for e in ex]
                q = np.concatenate(p); s.net(s.group(), pic[name], np.concatenate(uv), move(q[:, 0], q[:, 1]), quads(5, 15), np.concatenate(al), kind, np.concatenate(ex))
            q = np.concatenate([np.stack([xs, v], 1) for v in (top, top + soft, (top + z) / 2, z, z + 14, z + 20)]); s.net(s.group(), pic["z"], at(q[:, 0], q[:, 1]), move(q[:, 0], q[:, 1]), quads(6, 15), np.concatenate([0 * edge, edge, edge, edge, edge, 0 * edge]), REST)

    def pack(s):
        """Each tile goes as low as it can into the room that is left, two points of edge round every one."""
        order = sorted(range(len(s.tiles)), key=lambda i: (-s.tiles[i].shape[0], -s.tiles[i].shape[1])); best = None
        for wide in (1024, 1280, 1536, 1792, 2048):
            spot, free = {}, [(0, 0, wide, 2048)]
            for i in order:
                h, b = (v + 4 for v in s.tiles[i].shape[:2]); fit = [(y + h, x, y) for x, y, a, c in free if b <= a and h <= c]
                if not fit: break
                _, x0, y0 = min(fit); spot[i] = (x0, y0); new = []
                for x, y, a, c in free:
                    if x0 >= x + a or x0 + b <= x or y0 >= y + c or y0 + h <= y: new.append((x, y, a, c)); continue
                    new += [r for r in ((x, y, x0 - x, c), (x0 + b, y, x + a - x0 - b, c), (x, y, a, y0 - y), (x, y0 + h, a, y + c - y0 - h)) if r[2] > 4 and r[3] > 4]
                new = list(set(new)); free = [r for r in new if not any(o != r and o[0] <= r[0] and o[1] <= r[1] and o[0] + o[2] >= r[0] + r[2] and o[1] + o[3] >= r[1] + r[3] for o in new)]
            else:
                y = -(-max(spot[i][1] + s.tiles[i].shape[0] + 4 for i in order) // 4) * 4
                if best is None or wide * y < best[0] * best[1]: best = (wide, y, spot)
        wide, high, spot = best; sheet = np.zeros((high, wide, 4), np.float32); s.at = {}
        for i, (x, y) in spot.items(): t = s.tiles[i]; h, b = t.shape[:2]; sheet[y:y + h + 4, x:x + b + 4] = np.pad(t, ((2, 2), (2, 2), (0, 0)), "edge"); s.at[i] = ((x + 2) / wide, 1 - (y + 2) / high, b / wide, -h / high)
        return sheet

    def write(s, out):
        sheet = s.pack(); out.mkdir(parents=True, exist_ok=True); Image.fromarray((np.clip(sheet, 0, 1) * 255 + .5).astype(np.uint8), "RGBA").save(out / "moving.png", optimize=True)
        place = lambda i: s.at[i] if i is not None else (0, 0, 0, 0); b = bytearray(b"PUP1"); b += struct.pack("<ffffiii", W, SEEN, s.j.get("loop_seconds") or s.j["loop"]["frames"] / s.j["loop"]["per_second"], s.start, N, STEPS, len(s.groups))
        starts, down, shut, up = s.blink; b += struct.pack("<ffff", down / 360, shut / 360, up / 360, len(starts)) + struct.pack(f"<{len(starts)}f", *(v / 360 for v in starts)) + struct.pack("<8f", *place(s.flame), *place(s.noise))
        for p, cover in s.groups: b += struct.pack("<f", cover) + p.astype("<f4").tobytes()
        tri = np.concatenate(s.faces); b += struct.pack("<iii", s.count, len(tri), len(s.bits)); big = max(np.abs(p["sw"]).max() for p in s.points) / 32767; b += struct.pack("<f", big)
        for p in s.points:
            u0, v0, du, dv = place(p["tile"]); uv = p["uv"] if p["kind"] == FIRE else np.stack([u0 + p["uv"][:, 0] * du, v0 + p["uv"][:, 1] * dv], 1); n = len(uv)
            rec = np.zeros(n, [("f", "<f4", 6), ("c", "u1", 4), ("k", "u1", 2), ("g", "<u2"), ("s", "<i2", 4 * N)]); rec["f"] = np.concatenate([p["mid"], uv, p["extra"]], 1); rec["c"][:, :3] = np.round(np.array(p["colour"]) * 255); rec["c"][:, 3] = np.round(np.clip(p["alpha"], 0, 1) * 255); rec["k"][:, 0] = p["kind"]; rec["g"] = p["group"]
            rec["s"] = np.round(p["sw"].reshape(n, -1) / big); rec["k"][:, 1] = [np.abs(r).reshape(N, 4).max(1).nonzero()[0].max(initial=-1) + 1 for r in rec["s"]]; b += rec.tobytes()
        b += tri.astype("<u2").tobytes()
        for first, r, half in s.bits: b += struct.pack("<i25f", first, *r, *half)
        (out / "moving.bytes").write_bytes(b); h, wide = sheet.shape[:2]; used = sum(t.shape[0] * t.shape[1] for t in s.tiles) / (h * wide)
        for name, text in (("moving.png", META), ("moving.bytes", "fileFormatVersion: 2\nguid: {guid}\nTextScriptImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n")):
            m = out / (name + ".meta")
            if not m.exists(): m.write_text(text.format(guid=uuid.uuid4().hex), newline="\n")
        print(f"{s.hero}: moving.png {wide} x {h}, {used:.0%} used, {-(-wide // 5) * -(-h // 5) * 16 / 1048576:.2f} MB on the phone; {s.count} points, {len(tri) // 3} triangles, moving.bytes {len(b) / 1024:.0f} KB")


def box(a): m = a[..., 3] > .004; x, y = np.where(m.any(0))[0], np.where(m.any(1))[0]; return x[0], x[-1] + 1, y[0], y[-1] + 1
def quads(rows, cols): return [v for j in range(rows - 1) for i in range(cols - 1) for k in [j * cols + i] for v in (k, k + 1, k + cols + 1, k + cols + 1, k + cols, k)]
def still(x, y): return np.stack([x, y], 1)[:, None, :]
def undo(f):
    """The renderers say for each place of the card where in the layer it comes from. Turned round: where each place of the layer goes. f(x, y, u) with x, y as (points, T)."""
    def go(x, y):
        x, y = (np.repeat(np.asarray(v, float)[..., None], T, -1) if np.ndim(v) == 1 else v for v in (x, y)); px, py = x.copy(), y.copy()
        for _ in range(12): fx, fy = f(px, py, U); px, py = px + x - fx, py + y - fy
        return np.stack([px, py], 2)
    return go
def smooth(p, n):
    """n places at equal distances on a soft line through these points, and their distance from the beginning."""
    p = np.asarray(p, float); m = np.gradient(p, axis=0); t = np.linspace(0, len(p) - 1.0001, n * 8); i = t.astype(int); f = (t - i)[:, None]
    q = (1 + 2 * f) * (1 - f) ** 2 * p[i] + f * (1 - f) ** 2 * m[i] + f * f * (3 - 2 * f) * p[i + 1] + f * f * (f - 1) * m[i + 1]; s = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; e = np.linspace(0, s[-1], n)
    return np.stack([np.interp(e, s, q[:, k]) for k in (0, 1)], 1), e
def chain(bones, bend, body, n=40, soft=16.):
    """A cut-out that hangs on a row of bones. bend(q): how far each place q (0 to 1) of the row is turned at each moment. body: what the whole then goes through."""
    rest, s = smooth(bones, n); d = np.gradient(rest, s, axis=0); ang = np.unwrap(np.arctan2(d[:, 1], d[:, 0])); b = bend((s / s[-1])[:, None]) * np.ones((1, T)); a = ang[:, None] + b; m = (a[1:] + a[:-1]) / 2; ds = np.diff(s)[:, None]
    p = np.concatenate([np.repeat(rest[:1, None], T, 1), rest[0] + np.cumsum(np.stack([np.cos(m) * ds, np.sin(m) * ds], 2), 0)])
    def go(x, y):
        rx, ry = x[:, None] - rest[:, 0], y[:, None] - rest[:, 1]; q = rx ** 2 + ry ** 2; g = np.exp(-(q - q.min(1, keepdims=True)) / (2 * soft * soft)); g /= g.sum(1, keepdims=True); c, s_ = np.cos(b), np.sin(b)
        o = np.stack([np.einsum("vb,bt->vt", g, p[..., 0]) + np.einsum("vb,bt->vt", g * rx, c) - np.einsum("vb,bt->vt", g * ry, s_), np.einsum("vb,bt->vt", g, p[..., 1]) + np.einsum("vb,bt->vt", g * rx, s_) + np.einsum("vb,bt->vt", g * ry, c)], 2); return body(o[..., 0], o[..., 1])
    return go, p[-1] - rest[-1]


# ---------------------------------------------------------------- Lin

def lin():
    c = Card("lin", 75 / 180); K = W / 1152; R = np.random.default_rng(4)
    # She is drawn on a larger sheet that is made smaller for the card. Everything about her below is in the pixels of the first drawing, which lies on the sheet at OX, OY.
    PART = c.j["card"]["scale"]; OX, OY = 114, 40; bones = {n: np.array(b) - (OX, OY) for n, b in c.j["bones"].items()}
    def her(go): return lambda x, y: (go(x - OX, y - OY) + np.array([OX, OY])) * PART
    # ---- nearly black wine red, blood red below, slow flat drifts of smoke
    far = np.hypot((X - 380) / 560, (Y - 480) / 860); g = np.array([.050, .010, .030]) + step(150, 1280, Y)[..., None] * np.array([.190, .012, .018]) + (1 - step(0, 1.25, far))[..., None] * np.array([.075, .010, .014]); c.layer(np.dstack([sized(g, W, H), np.ones((H, W))])[::1], still, 1280, band=1); c.tiles[-1] = np.clip(sized(c.tiles[-1], 167, 289), 0, 1)
    white = c.tile(np.ones((8, 8, 4), np.float32), 1); xs = np.linspace(0, W, 25)
    for k, (h, a, l) in enumerate(((330, 70, .035), (620, 90, .030), (930, 80, .040), (1160, 60, .030))):
        x = xs[:, None]; mid = h + a * np.sin(x / 210 + k * 1.9 + TAU * U) + .4 * a * np.sin(x / 95 + k * 2.7 - TAU * U); t = 46 + 26 * np.sin(x / 160 + k + TAU * U); p, al = [], []
        for o, e, v in ((-1, -3, 0), (-1, 3, 1), (0, 0, 1), (1, -3, 1), (1, 3, 0)): yy = mid + o * t + e; p.append(np.stack([x + 0 * yy, yy], 2)); al.append(v * l * (1 - .7 * step(.5, 1.3, np.hypot((xs - 380) / 560, (yy.mean(1) - 480) / 860))) * 4)
        c.net(c.group(.25, 0), white, np.full((125, 2), .5), np.concatenate(p), quads(5, 25), np.concatenate(al), colour=(.95, .10, .12))
    leaf = c.tile(flame_leaf(), 1)
    P = [(R.uniform(-40, W), R.uniform(.2, 1.05) * H, R.uniform(.3, .75) * H, R.uniform(0, 1), int(R.integers(1, 3)), R.uniform(3, 7.5), R.uniform(10, 30), R.uniform(0, TAU), int(R.integers(1, 4)), i % 5 == 0) for i in range(34)]
    def petals(near): c.drift(leaf, [(x, y, 60, -rise, off, rate, r * (1.5 if near else 1), sway, sw, ph, -.9, .7, .35, 0, 1 if near else .85, .6, *((320, 330, 150, 190, .9, 1.35) if near else (0, 0, 0, 0, 0, 0)), 0) for x, y, rise, off, rate, r, sway, ph, sw, nr in P if nr == near], (2.2, 1.3))
    petals(False)
    # ---- the dragon: a straight strip laid along its path. The path in joints.json stops one step before its end, 45, 338 in the renderer
    d = c.j["dragon"]; strip = c.load("dragon-straight"); strip[..., :3] = strip[..., :3] * .94 + strip[..., 3:] * np.array([.30, .17, .15]) * .06; way, sig = smooth([*d["path"], (45, 338)], 700); L = sig[-1]; axis, across = d["axis_y"], d["scale_across"]; dn = np.gradient(way, sig, axis=0); dn /= np.hypot(*dn.T)[:, None]
    def spine(s):
        at = np.clip(L - s + 7 * w(1, 1), 0, L); p = np.stack([np.interp(at, sig, way[:, i]) for i in (0, 1)], -1); t = np.stack([np.interp(at, sig, dn[:, i]) for i in (0, 1)], -1); amp = 4 + 7 * step(120, 700, s); return p + np.stack([-t[..., 1], t[..., 0]], -1) * (amp * np.sin(s / 170 + TAU * U) + 5 * w(1, .4))[..., None]
    def dragon(x, y):
        a, v = x[:, None] - 28, (axis - y)[:, None]; out = step(26, 95, abs(v)) * step(230, 420, a); body = step(250, 420, a); v = v - body * 1.2 * np.sin(a / 40 + TAU * 3 * U) - (1 - body) * step(20, 60, -v) * 5 * np.sin(a / 40 - TAU * 2 * U); v = v * (1 + out * (.13 * np.sin(a / 60 + TAU * 2 * U) + .05 * np.sin(a / 31 + TAU * 4 * U + np.sign(v))))
        a = a - out * (6 * np.sin(a / 45 + TAU * 2 * U) + 2 * np.sin(a / 24 + TAU * 3 * U)); s0 = np.maximum(a, 0); q = spine(s0); tg = spine(s0 + 26) - spine(np.maximum(s0 - 26, 0)); tg /= np.hypot(tg[..., 0], tg[..., 1])[..., None]; up = v * across * (1 + .16 * step(330, 600, a)); return q + tg * (a - s0)[..., None] + np.stack([tg[..., 1], -tg[..., 0]], -1) * up[..., None]
    # its light on the ground: soft and wide, so it may stand still while the dragon only sways
    sy, sx = np.nonzero(strip[::3, ::3, 3] > .5); q = (dragon(sx * 3., sy * 3.).mean(1) / 4).round().astype(int); ok = (q >= 0).all(1) & (q[:, 0] < W // 4) & (q[:, 1] < H // 4); lit = np.zeros((H // 4, W // 4)); np.maximum.at(lit, (q[ok, 1], q[ok, 0]), (np.abs(strip[::3, ::3, :3] - g[::4, ::4].mean((0, 1))).max(-1)[sy, sx] * 1.6).clip(0, 1)[ok])
    lit = blur(np.asarray(Image.fromarray((lit * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.MinFilter(3)), np.float32) / 255, 11); lit = lit * (1 - .3 * lit); k = c.tile(np.dstack([lit[..., None] * np.array([1, .035 / .30, .012 / .30]), lit]), 1); c.sprite(k, W / 2, H / 2, W / 2, H / 2, .30, 0)
    dl = np.zeros((max(H, strip.shape[0]), strip.shape[1], 4), np.float32); dl[:strip.shape[0]] = strip; c.layer(dl, dragon, 23, lambda x, y: step(0, 34, L - x + 28), band=20)
    # ---- how the whole figure moves: the chest breathes, the head follows a little
    chest, up_ = (lambda y: 1 - step(880, 1330, y / K)), (lambda y: 1 - step(610, 850, y / K))
    def figure(x, y, u): b, l = .5 - .5 * np.cos(TAU * 2 * u), .5 - .5 * np.cos(TAU * 2 * u - .7); return x - (x - 325) * .011 * b * np.exp(-.5 * ((y / K - 960) / 150) ** 2) + up_(y) * (y - 475) * .011 * np.sin(TAU * u + .6), y + chest(y) * 3.6 * b + up_(y) * 1.3 * l
    body = undo(figure); wind = lambda lag: np.sin(TAU * U - lag) + .38 * np.sin(TAU * 2 * U - lag * 1.7 + .9) + .13 * np.sin(TAU * 5 * U - lag * 3)
    M = {"arm-far": lambda q: .016 * w(2, -.8) * step(.02, .25, q) + .020 * w(1, .8) * step(.35, .62, q), "arm-near": lambda q: -.013 * w(2, -.5) * step(.02, .25, q) + .024 * w(1, .2) * step(.33, .6, q) + .02 * w(1, 1.4) * step(.72, .9, q),
         "tassel-near": lambda q: .10 * (np.sin(TAU * 2 * U - .6 - q * 1.1) + .4 * np.sin(TAU * 3 * U - q * 1.6)) * step(0, .35, q), "tassel-far": lambda q: .10 * (np.sin(TAU * 2 * U - 1.4 - q * 1.1) + .4 * np.sin(TAU * 3 * U - .8 - q * 1.6)) * step(0, .35, q),
         "lock-left": lambda q: .17 * q ** .8 * (wind(.4 + 1.3 * q) + .35), "lock-right": lambda q: .14 * q ** .8 * (wind(.9 + 1.3 * q) + .1), "braid": lambda q: .135 * step(.05, .5, q) * (wind(.5 + 2.6 * q) - .25) * (1 + .5 * q)}
    A = {n: c.load(n) for n in [*M, "body"]}; fire = c.load("fire-near")[..., 3]; big = A["body"].shape; sm = lambda a: sized(a, big[1] // 4, big[0] // 4)[..., 0]; bg = lambda a: sized(a, big[1], big[0])[..., 0]; c.size = PART          # her painted white edges stay white: no light of the fire on her (owner)
    # ---- she herself, in the order of joints.json
    ends = {}; solid = np.maximum(A["body"][..., 3], np.maximum(A["arm-near"][..., 3], A["arm-far"][..., 3]))
    for n in c.j["order"]:
        if n in M:
            hair = n in ("braid", "lock-left", "lock-right"); go, ends[n] = chain(bones[n], M[n], body, *((60, 13.) if n == "braid" else (26, 26.) if n.startswith("arm") else (24, 11.)))
            if hair:                             # its soft shadow on what lies below, cut to her outline
                sh = np.roll(bg(blur(sm(A[n][..., 3]), 2.5)), (7, 6), (0, 1)) * solid * (.3 if n == "braid" else .22); sh[sh < .008] = 0; k = len(c.tiles); c.layer(np.dstack([0 * sh, 0 * sh, 0 * sh, sh]), her(go), 40)
                for i in range(k, len(c.tiles)): t = c.tiles[i]; c.tiles[i] = np.clip(sized(t, max(4, t.shape[1] // 3), max(4, t.shape[0] // 3)), 0, 1)
            c.layer(A[n], her(go), 22 if hair or "tassel" in n else 34)
        elif n == "body": c.layer(A["body"], her(body), 34)
        elif n == "eyes-closed":
            z = c.load(n); own = lambda a: a[OY:OY + H, OX:OX + W]; c.lids(own(A["body"]), own(np.where(z[..., 3:] > .5, z, A["body"])), EYES, (222, 400, 268, 362), 9., 15., 5., lambda x, y: her(body)(x + OX, y + OY), (9, 7.5))
        elif n == "fire":
            c.flame = c.tile(np.repeat(blur(fire, 2.6)[760 + OY:1280 + OY, OX:292 + OX, None], 4, 2) * np.array([1, 1, 1, 0]) + np.array([0, 0, 0, 1]), .5); c.noise = c.tile(noises(), 1); corners = np.array([(4, 760), (290, 760), (290, 1279), (4, 1279)], float)
            for hand, off, there in (("arm-near", 0, lambda x, y: (x, y)), ("arm-far", .31, lambda x, y: (616 - (x - 98) * .78, 1166 + (y - 1186) * .78))):
                x, y = there(corners[:, 0], corners[:, 1]); end = body(*(np.array([[v]]) + ends[hand][None, :, i] for i, v in enumerate(there(98, 1186)))) - np.array(there(98, 1186)); c.net(c.group(), None, corners, (np.stack([x, y], 1)[:, None] + end + np.array([OX, OY])) * PART, [0, 1, 2, 2, 3, 0], kind=FIRE, extra=(off, 0))
    c.size = 1.; petals(True); return c


# Edge of the lid along each eye, open and shut; joints.json has only the times of the blink.
EYES = [dict(x=[241, 246, 250, 256, 262, 268, 274, 279], o=[322, 322.5, 321, 320, 320, 322, 326, 331], c=[341, 341, 341, 341, 341, 339.5, 337, 335]), dict(x=[319, 324, 330, 337, 345, 355, 365, 372, 382], o=[319, 313, 308, 304, 302, 302, 303, 304, 299], c=[328, 327, 326, 326, 327, 326, 321.5, 317, 313])]


def flame_leaf(r=9.):
    """A small flat flame, middle in the middle, 2.2 r to each side and 1.3 r up and down."""
    x, y = np.meshgrid(np.linspace(-2.2, 2.2, 40), np.linspace(-1.3, 1.3, 24)); u, v = x / 2, y; d = np.abs(v + .35 * (u * u - .4)) - .46 * np.clip(1 - u * u, 0, 1) * (1 - .35 * u); m = (1 - step(-.6 / r, .6 / r, d)) * (np.abs(u) < 1); e = step(-1.9 / r, -.6 / r, d)[..., None]
    return np.dstack([((1 - e) * np.array([1., .79, .27]) + e * np.array([.95, .38, .10])) * m[..., None], m]).astype(np.float32)


def noises(n=128):
    """Two soft noises that can be laid side by side, in red and green, with two points of the other side round them."""
    def one(seed, cells):
        r = np.random.default_rng(seed); o = 0
        for k, v in ((cells, 1), (cells * 2, .55), (cells * 4, .3)):
            g = r.uniform(0, 1, (k, k)); t = np.arange(n) * k / n; i = t.astype(int); f = t - i; f = f * f * (3 - 2 * f); j = (i + 1) % k; a = g[i][:, i] * (1 - f) + g[i][:, j] * f; b = g[j][:, i] * (1 - f) + g[j][:, j] * f; o = o + v * (a * (1 - f[:, None]) + b * f[:, None])
        return np.pad((o - o.min()) / (o.max() - o.min()), 2, "wrap")
    return np.dstack([one(3, 8), one(8, 5), np.zeros((n + 4, n + 4)), np.ones((n + 4, n + 4))]).astype(np.float32)


# ---------------------------------------------------------------- Celeste

def celeste():
    c = Card("celeste", 15 / 180); J = c.j["joints"]; warm = np.array([1., .88, .66]); R = np.random.default_rng(7); pulse = lambda u: .5 + .5 * np.sin(TAU * 2 * u + .4); light = lambda a, col: np.dstack([a[..., None] * np.array(col), a]).astype(np.float32)
    c.layer(c.load("hall"), still, 1280, band=1)
    q = np.linspace(-2.6, 2.6, 64); dx, dy = np.meshgrid(q, q); fade = np.exp(-(dx ** 2 + dy ** 2)); fade = np.clip(fade - .0012, 0, 1); dot = c.tile(light(fade, warm), 1); D = 2.6
    c.sprite(dot, 360, 330, 235 * D, 235 * 1.25 * D, lambda u: .20 + .05 * pulse(u), .85)
    # ---- rays from above
    ys = np.linspace(-60, 1180, 12)
    for m, b, n, p in ((-.42, .050, 1, 0.), (-.22, .075, 2, 1.7), (-.02, .055, 1, 3.1), (.17, .085, 1, 4.6), (.36, .045, 2, 5.5)):
        ps, uv, al = [], [], []
        for y in ys:
            for k in np.linspace(-2.6, 2.6, 7): a = m + .012 * w(1, p) + k * b; ps.append(np.stack([400 + np.tan(a) * (y + 260), np.full(T, y)], 1)); uv.append(((k + 2.6) / 5.2, .5)); al.append(step(-60, 330, y) * (1 - step(620, 1180, y)))
        c.net(c.group(lambda u, n=n, p=p: .085 * (.55 + .45 * np.sin(TAU * n * u + p)), .85), dot, np.array(uv), np.array(ps), quads(12, 7), al)
    P = [(R.uniform(-60, W), R.uniform(-.05, .95) * H, R.uniform(.3, .7) * H, R.uniform(), int(R.integers(1, 3)), R.uniform(2.6, 6), R.uniform(12, 34), R.uniform(0, TAU), int(R.integers(1, 4)), i % 4 == 0) for i in range(30)]
    dust = [(R.uniform(0, W), R.uniform(.05, 1) * H, R.uniform(40, 160), R.uniform(), R.uniform(.8, 1.9), R.uniform(0, TAU)) for i in range(60)]
    c.drift(dot, [(x, y, 0, -rise, off, 1, r, 9, 1, p, 0, 0, 0, 0, .42, 2, 0, 0, 0, 0, 0, 0, 0) for x, y, rise, off, r, p in dust], (D, D), .85)
    r = 9.; dx, dy = np.meshgrid(np.linspace(-3.2, 3.2, 72), np.linspace(-3.2, 3.2, 72)); u, v = dx / 2, dy; d = np.abs(v + .3 * (u * u - .4)) - .62 * np.clip(1 - u * u, 0, 1) * (1 - .35 * u); m = (1 - step(-.6 / r, .6 / r, d)) * (np.abs(u) < 1); leaf = c.tile(light(np.clip(.22 * np.exp(-(dx ** 2 + dy ** 2) / 5) - .02, 0, 1) + m * (.50 + .25 * step(-1.6 / r, -.4 / r, d)), (1, .90, .76)), 1)
    def petals(near): c.drift(leaf, [(x, y, 70, fall, off, rate, r * (1.5 if near else 1), sway, sw, p, .6, .8, 0, 1, .8, .7, *((350, 470, 190, 420, .9, 1.4) if near else (0, 0, 0, 0, 0, 0)), rate * TAU) for x, y, fall, off, rate, r, sway, p, sw, nr in P if nr == near], (3.2, 3.2), .85)
    petals(False)
    # ---- how the whole figure moves
    def figure(x, y, u):
        b, l = .5 - .5 * np.cos(TAU * 2 * u), .5 - .5 * np.cos(TAU * 2 * u - .8); up, chest = 1 - step(420, 700, y), 1 - step(560, 760, y); X0, Y0 = x, y
        x = X0 - (X0 - 330) * .010 * b * np.exp(-.5 * ((Y0 - 540) / 80) ** 2) + up * (Y0 - 640) * .006 * np.sin(TAU * u + .6); y = Y0 + chest * 2.6 * b + up * 1.3 * l; hx, hy = turned(x, y, *J["head (part of body, above the collar)"]["at"], .010 * np.sin(TAU * u + 1.5)); t = 1 - step(355, 440, Y0 - .12 * (X0 - 380)); return x + (hx - x) * t, y + (hy - y) * t
    # ---- halo: breathes, a light runs round
    hc = J["halo"]["at"]; halo = c.load("halo"); swing = undo(lambda x, y, u: turned(x, y, *hc, .014 * np.sin(TAU * u + 2))); ha = step(.12, .75, halo[..., 3]);
    haze = blur(np.asarray(sized(halo[..., 3], W // 4, H // 4))[..., 0], 1.75); ht = c.tile(light(np.clip(haze[0:112, 38:160], 0, 1), warm), 1); at = lambda x, y: np.stack([(x / 4 - 38) / 122, y / 4 / 112], 1); q = np.array([(152, 0), (640, 0), (640, 448), (152, 448)], float); c.net(c.group(lambda u: (.20 + .18 * pulse(u)) * (.90 + .10 * pulse(u)), .85), ht, at(q[:, 0], q[:, 1]), swing(q[:, 0], q[:, 1]), [0, 1, 2, 2, 3, 0])
    an = np.radians(np.arange(0, 361, 7.5)); rr = np.array([95., 130, 245]); q = np.array([(hc[0] + np.cos(a) * r, hc[1] - np.sin(a) * r) for r in rr for a in an]); c.net(c.group(.5, .85), ht, np.clip(at(q[:, 0], q[:, 1]), 0, 1), swing(q[:, 0], q[:, 1]), quads(3, len(an)), kind=SWEEP, extra=[((np.degrees(a) - 47) / 360 % 1, 16 / 360) for r in rr for a in an])
    c.layer(light(ha, (1, .96, .87)), swing, 110, power=lambda u: .90 + .10 * pulse(u))          # after its glow: that must not make it yellow
    # ---- long hair: a slow wave from the head to the tips
    def hair(x, y, u):
        sd = x < 330; dx, dy = x - np.where(sd, 300, 440), y - np.where(sd, 330, 250); d = np.hypot(dx, dy); a = np.arctan2(dy, np.abs(dx)); n = np.maximum(d, 1); m = np.clip((330 - x) / 45, -1, 1); ph = d / 95 + 1.1 * np.sin(a * 5) + np.where(sd, 0, 1.4); g = step(20, 520, d) * (1 - .8 * np.exp(-((x - 455) / 60) ** 2 - ((y - 730) / 90) ** 2))
        off = 11 * np.sin(TAU * u - ph) + 4.5 * np.sin(TAU * 2 * u - ph * 1.5 + 1) + 1.6 * np.sin(TAU * 4 * u - ph * 2.4); fx, fy = figure(x, y, u); return fx + off * g * -dy / n * m, fy + off * g * np.abs(dx) / n * .9
    c.layer(c.load("hair"), undo(hair), 28, side=16)
    bob = lambda u: np.sin(TAU * 2 * u - .6)
    def arm(x, y, u): ax, ay = turned(*figure(x, y, u), *J["arm-flower"]["at"], .010 * bob(u)); hem = step(560, 770, ay) * (1 - step(190, 250, ax)); return ax + hem * (3.2 * np.sin(TAU * u - ay / 70) + 1.4 * np.sin(TAU * 3 * u + 1)), ay
    def sleeve(x, y, u): x, y = figure(x, y, u); s = step(650, 900, y); return x + s * (5 * np.sin(TAU * u - y / 90 + .5) + 1.6 * np.sin(TAU * 2 * u - y / 60)), y + s * 1.2 * np.sin(TAU * 2 * u + 1)
    def body(x, y, u):
        low = step(760, 1280, y) ** 1.2; fx, fy = figure(x, y, u); rb = np.exp(-((x - 495) / 24) ** 2 - ((y - 290) / 26) ** 2); lk = np.exp(-((x - 240) / 14) ** 2 - ((y - 425) / 42) ** 2)
        return fx + low * (5.5 * np.sin(TAU * u - y / 170 + x / 240) + 1.8 * np.sin(TAU * 2 * u - y / 110)) + rb * 1.5 * np.sin(TAU * 3 * u + 1) + lk * 2.6 * np.sin(TAU * 2 * u + .9), fy + rb * (3.2 * np.sin(TAU * 2 * u - x / 16) + 1.2 * np.sin(TAU * 5 * u))
    def tassel(x, y, u): tx, ty = turned(*body(x, y, u), *J["tassel"]["at"], .060 * np.sin(TAU * 2 * u - 1) + .020 * np.sin(TAU * 3 * u + .5)); return tx + step(840, 915, ty) * 2.2 * np.sin(TAU * 2 * u - 2.1), ty
    c.layer(c.load("arm-flower"), undo(arm), 32); c.layer(c.load("sleeve-staff"), undo(sleeve), 32, side=0); b = c.load("body"); c.layer(b, undo(body), 28, side=16); shut = c.load("eyes-closed"); c.lids(b, shut + b * (1 - shut[..., 3:]), c.j["blink"]["eyes"], (262, 392, 240, 322), 7., 11., 4., undo(body), (5, 4))
    c.layer(c.load("tassel"), undo(tassel), 24); c.layer(c.load("staff"), undo(lambda x, y, u: turned(*figure(x, y, u), *J["staff"]["at"], .0045 * np.sin(TAU * u - .5))), 60, band=2, side=16); c.layer(c.load("hand-staff"), undo(figure), 34)
    # ---- lights: crystal, palm, circle, flower
    x, y = np.meshgrid(np.linspace(-1, 1, 64), np.linspace(-1, 1, 64)); star = c.tile(light(1 - step(.80, 1.0, np.sqrt(np.abs(x)) + np.sqrt(np.abs(y))), (1, .97, .88)), 1); tw = lambda u: np.maximum(0, np.sin(TAU * u + .3)) ** 6
    c.sprite(dot, 640, 170, 46 * D, 46 * 1.2 * D, lambda u: .10 + .16 * pulse(u), .85); c.sprite(star, 652, 140, 26 * tw(U) + 1, 26 * tw(U) + 1, tw, .9)
    fx, fy = J["flower"]["at"]; lift = -4.5 * bob(U) - 3 - 1.5 * w(1, 1); c.sprite(dot, 115, 430, 85 * D, 85 * D, lambda u: .05 + .07 * pulse(u), .85)
    o = J["circle"]; n = 288; disc = sized(c.load("circle")[..., 3], n, n)[..., 0]; disc = np.clip(disc * .95 + blur(disc, 5) * .8, 0, 1); ct = c.tile(light(disc, (1, .92, .74)), 1); ti, A_, B_ = np.radians(o["tilt"]), o["half_width"], o["half_height"]; cs = []
    for a, b_ in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
        r = TAU * U; p = a * np.cos(r) - b_ * np.sin(r); q = a * np.sin(r) + b_ * np.cos(r); cs.append(np.stack([fx - 10 + p * A_ * np.cos(ti) - q * B_ * np.sin(ti), fy - 6 + lift + p * A_ * np.sin(ti) + q * B_ * np.cos(ti)], 1))
    c.net(c.group(lambda u: (.75 + .2 * pulse(u)) * .72, .85), ct, [(0, 0), (1, 0), (1, 1), (0, 1)], np.array(cs), [0, 1, 2, 2, 3, 0])
    def bloom(x, y): sx, sy = 1 + .014 * w(2, .8), 1 + .010 * w(2, 2.4); py = (y[:, None] - fy) * sy; return np.stack([fx + (x[:, None] - fx - (fy - y[:, None]) * .012 * w(1, .3)) * sx, fy + lift + py], 2)
    fl = c.load("flower"); fz = np.clip(blur(sized(fl[..., 3], W // 4, H // 4)[..., 0], 3.5), 0, 1)[40:115, 0:80]; q = np.array([(0, 160), (320, 160), (320, 460), (0, 460)], float); c.net(c.group(lambda u: .20 + .16 * pulse(u), .85), c.tile(light(fz, warm), 1), [(0, 0), (1, 0), (1, 1), (0, 1)], bloom(q[:, 0], q[:, 1]), [0, 1, 2, 2, 3, 0])
    fl[..., :3] *= np.array([.93, .915, .90]); fl[..., 3] = 1 - (1 - .44 * step(.05, .6, fl[..., 3])) * (1 - .9 * fl[..., :3].mean(-1)); c.layer(fl, bloom, 60, power=lambda u: .92 + .08 * pulse(u))
    k = lambda u: .5 + .5 * np.sin(TAU * 3 * u + .2); c.sprite(star, 126, fy + lift - 66, 17 + 9 * k(U), 17 + 9 * k(U), lambda u: .55 + .4 * k(u), .9); petals(True); return c


META = """fileFormatVersion: 2
guid: {guid}
TextureImporter:
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 0
  isReadable: 0
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  compressionQuality: 50
  spriteMode: 0
  alphaUsage: 1
  alphaIsTransparency: 0
  textureType: 0
  textureShape: 1
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 2
    compressionQuality: 50
    crunchedCompression: 0
    overridden: 0
  - serializedVersion: 4
    buildTarget: Android
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: 49
    textureCompression: 2
    compressionQuality: 100
    crunchedCompression: 0
    overridden: 1
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""                                             # format 49: ASTC with fields of 5 x 5
# Lin is out: her still card is new (28 December 2026) and lin() would lay the old picture over it. Back when her new loop is painted.
HEROES = {}                             # both heroes have still cards since 28 December 2026, until new loops are painted

if __name__ == "__main__":
    for name in sys.argv[1:] or HEROES: HEROES[name]().write(ROOT / "Assets/UI/Resources/Cards" / name)
