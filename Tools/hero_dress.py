"""hero_dress.py: small makers of cloth, ribbons and hair that several heroes share. Run at the start of a parts file (lielle_parts.py, evamor_parts.py), so it knows LOW and WHOLE of that build."""
wave = lambda a, n: abs(math.sin(a * n / 2))               # n bows round a full turn
def best4(w):
    best = sorted(w.items(), key=lambda q: -q[1])[:4]; total = sum(x for _, x in best) or 1; return {n: x / total for n, x in best}
def there(f, region):
    """The same weights, with their own way into the small build."""
    g = lambda p: f(p); g.region = region; return g

def bands(rings, colours, weight, kind="CLOTH"):
    """Like loft, with a colour of its own for every band between two rings."""
    k = len(C); n = len(rings[0]); loft(rings, colours[0], weight, kind)
    if len(C) == k: return
    for a, c in enumerate(colours):
        for i in range(n): C[k + a * n + i] = c
    for i in range(n): C[k + len(colours) * n + n + i] = colours[-1]

def ring(outer, inner, colours, ties):
    """A closed hoop of cloth: rows of the outer side from the top down, then rows of the inner side from the bottom up. colours: one for every band, the last closes the top."""
    r = outer + inner; k, n = len(r), len(r[0]); it = iter(ties); w = lambda p: next(it); w.region = ties_region[0]
    j = len(C); add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colours[0], w)
    for a, c in enumerate(colours):
        for i in range(n): C[j + a * n + i] = c
ties_region = [None]

def strip(points, wide, way, colour, weight, thick=.0035, notch=True, n=None):
    """A ribbon along points. way: the direction out of its flat side. Its end is cut like a swallow's tail."""
    n = n or (7 if LOW else 11); q = [U(p) for p in eased(points, n)]; way = U(way).normalized(); g = []
    for i, p in enumerate(q):
        d = (q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); a = way.cross(d).normalized(); w_ = wide(i / (n - 1)) if callable(wide) else wide
        g.append([p + a * w_ * x - (d * w_ * .9 * (1 - abs(x)) if notch and i == n - 1 else U((0, 0, 0))) for x in (-1, 0, 1)])
    slab(g, thick, colour, weight)

def bow(c, side, up, out, long_, high, wide, colour, weight):
    """Two loops and a knot. side, up, out: the directions of the bow."""
    global WHOLE
    c, side, up, out = U(c), U(side).normalized(), U(up).normalized(), U(out).normalized(); old, WHOLE = WHOLE, True
    for d in (1, -1):
        p = [c + side * d * long_ * math.sin(math.pi * t) ** .8 + up * high * math.sin(math.tau * t) * .9 * d + out * .006 * math.sin(math.pi * t) for t in np.linspace(0, 1, 9 if LOW else 13)]
        g = []
        for i, q in enumerate(p):
            t_ = (p[min(i + 1, len(p) - 1)] - p[max(i - 1, 0)]).normalized(); a = out.cross(t_).normalized(); g.append([q - a * wide, q, q + a * wide])
        slab(g, .0030, colour, weight)
    ball(c + out * .004, (wide * 1.3,) * 3, colour, weight, n=8, m=6); WHOLE = old

def lock(points, wide, colour="hair", thick=.34, weight=HEADW, centre=None, shape=None, n=None):
    n = n or (10 if LOW else 14); q = eased(points, n); shape = shape or (lambda u: min(1, .55 + 1.6 * u) * (1 - max(0, (u - .5) / .5) ** 1.7)); rings = []
    for i in range(n):
        u = i / (n - 1); p = U(q[i]); d = U(q[min(i + 1, n - 1)] - q[max(i - 1, 0)]).normalized(); out = p - (centre or MID); out = (out - d * out.dot(d)).normalized(); a = d.cross(out); r = max(.0008, wide * shape(u))
        rings.append([p + a * math.cos(g) * r + out * math.sin(g) * r * thick for g in np.linspace(0, math.tau, 8, False)])
    first = len(V); loft(rings, colour, weight, "HAIR"); shade(first, n, 8, lambda u, g: max(0, .56 + .24 * math.exp(-((u - .35) / .16) ** 2) * (math.sin(g) > .3) - .44 * max(0, math.cos(g)) ** 1.5 - .12 * u))
def tone(first, rows, light):
    """Painted light of rings of one size: light(row, angle from 0 to 1)."""
    for i, n in enumerate(rows):
        for j in range(n): TONE[first] = max(0, min(1, light(i, j / n))); first += 1
def frill(rings, colour, weight, waves, ends=False):
    """A closed hoop of pleated cloth."""
    first = len(V); r = rings; n = len(r[0]); it = iter([weight(p) for q in r for p in q]); w = lambda p: next(it); w.region = getattr(weight, "region", None); k = len(r)
    add([p for q in r for p in q], [(a * n + i, a * n + (i + 1) % n, (a + 1) % k * n + (i + 1) % n, (a + 1) % k * n + i) for a in range(k) for i in range(n)], colour, w)
    if len(V) > first: tone(first, [n] * k, lambda i, u: (.62 + .34 * math.cos(math.tau * u * waves)) if i < (k + 1) // 2 else .12)
# long hair behind her: mane(u, v), fall_(u, v) and MANE stand in the builder of the hero
def on_mane(p, u):
    """Weights of the long hair: the head at the top, then the one root bone, then the two nearest of three chains."""
    ZS = [mane(.5, v).z for v in MANE]; z = p.z; t = float(np.interp(-z, [-q for q in ZS], range(len(ZS)))) - .5; i = max(0, min(len(ZS) - 2, math.floor(t))); y = min(1, max(0, t - i)); n = min(len(ZS) - 2, i + 1)
    h = step(ZS[0] - .10, ZS[0] + .03, z); c = 0 if u < .5 else 1; x = min(1, max(0, (u - (.14, .5)[c]) / .36)); w = {"J_Bip_C_Head": h}
    for chain_, q in ((c, 1 - x), (c + 1, x)):
        for r_, g in ((i, 1 - y), (n, y)): name = "Hair_tail_0" if r_ == 0 else f"Hair_tail_{'RML'[chain_]}_{r_ - 1}"; w[name] = w.get(name, 0) + q * g * (1 - h)
    return best4(w)
def hanging(u): f = lambda p: on_mane(U(p), u); f.region = None; return f
def mantle(off, long_, colour, cols, nrows, low=None):
    """The inner wall of the hair, in the shade, so that nothing shows between the strands. off: how far under the hair on the head, low: the same further down."""
    us = np.linspace(0, 1, cols); vs = np.r_[np.linspace(0, .24, 6), np.linspace(.24, 1, nrows)[1:]]; ends = lambda u: long_ * (.90 + .10 * math.sin(math.pi * u) ** .7 - .03 * (round(u * (cols - 1)) % 2)); low = off if low is None else low; pts = [[fall_(u, ends(u) * v, off + (low - off) * step(.12, .30, v)) for u in us] for v in vs]
    G = np.array([[tuple(p) for p in r] for r in pts]); R, N = G.shape[:2]; o = R * N; back2 = [U(p) + U((0, -.012 * (1 - .8 * a / (R - 1)) * min(1, a / 3 + .2), 0)) for a, r in enumerate(pts) for p in r]; v_ = [p for r in pts for p in r] + back2; f = []
    for a in range(R - 1):
        for b in range(N - 1): q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]
    it = iter([on_mane(p, u) for p, u in zip(v_, list(us) * R * 2)]); w = lambda p: next(it); w.region = None; first = len(V); add(v_, f, colour, w, "HAIR"); TONE.update({first + i: .34 if i < o else .1 for i in range(2 * o)})
full = lambda u: min(1, .06 + 3.0 * u) * (1 - max(0, (u - .56) / .44) ** 1.6)
def hang(name, us, rows):
    """Weights for a surface that hangs on the chains Cloth_name_chain_row (they stand at us): the two nearest chains, the two nearest pieces."""
    def f(u, v):
        c = min(len(us) - 2, max(0, int(np.searchsorted(us, u)) - 1)); x = min(1, max(0, (u - us[c]) / (us[c + 1] - us[c]))); w = {}; t = max(0, v) * rows - .5; i = max(0, min(rows - 1, math.floor(t))); y = min(1, max(0, t - i)); n = min(i + 1, rows - 1)
        for a, p in ((c, 1 - x), (c + 1, x)):
            for r, q in ((i, 1 - y), (n, y)): w[f"Cloth_{name}_{a}_{r}"] = w.get(f"Cloth_{name}_{a}_{r}", 0) + p * q
        return w
    return f
def cloth(point, vs, cols, thick, tie, out, inner, shape, trim, trim_colour, middle, light=None, uv_out=None, uv_in=None, marks=(), under=None):
    """A cut of cloth with a lining and a flat border of one width at both sides and at the hem. point(u, v); tie(u, v, p): weights; out: colour, or a function of u and v; light(u, v): painted light outside, under(u, v): on the lining; uv_out, uv_in: place of a corner in a painted field (written into SPOT)."""
    colour = out if callable(out) else lambda u, v: out; fine = np.linspace(0, 1, 121); rows = [v for v in vs if v < .955]; a, b = point(.5, 1), point(.5, .97); rows += [1 - .03 * trim / (a - b).length, 1]; g, uv = [], []
    for v in rows:
        q = np.array([tuple(point(u, v)) for u in fine]); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]; us = np.interp([0, *np.linspace(trim, L[-1] - trim, cols), L[-1]], L, fine)
        for m in marks: us[1 + int(np.argmin(np.abs(us[1:-1] - m)))] = m                   # a column of corners exactly here, where the colour changes
        uv.append(list(us)); g.append([tuple(point(u, v)) for u in us])
    g = np.array(g); R, N = g.shape[:2]; n = np.cross(np.gradient(g, axis=1), np.gradient(g, axis=0)); n /= np.linalg.norm(n, axis=2, keepdims=True) + 1e-9; n = -n if ((g - np.array(tuple(middle))) * n).sum() < 0 else n
    v_ = list(g.reshape(-1, 3)) + list((g - n * thick).reshape(-1, 3)); o = R * N; f, c = [], []
    for a in range(R - 1):
        for b in range(N - 1):
            q = (a * N + b, a * N + b + 1, (a + 1) * N + b + 1, (a + 1) * N + b); f += [q, tuple(o + i for i in reversed(q))]; edge = a == R - 2 or b in (0, N - 2); c += [trim_colour if edge else colour((uv[a][b] + uv[a][b + 1]) / 2, (rows[a] + rows[a + 1]) / 2), inner]
    rim = [b for b in range(N)] + [a * N + N - 1 for a in range(1, R)] + [(R - 1) * N + b for b in range(N - 2, -1, -1)] + [a * N for a in range(R - 2, 0, -1)]; f += [(rim[i], rim[(i + 1) % len(rim)], o + rim[(i + 1) % len(rim)], o + rim[i]) for i in range(len(rim))]; c += [trim_colour] * len(rim)
    flat = [(u, v) for us, v in zip(uv, rows) for u in us]; ways = iter([tie(u, v, U(p)) for (u, v), p in zip(flat + flat, v_)]); w = lambda p: next(ways); w.region = shape; k, first = len(C), len(V); add(v_, f, "black", w); C[k:] = c
    for i, (u, v) in enumerate(flat):
        if light: TONE[first + i] = max(0, min(1, light(u, v)))
        TONE[first + o + i] = max(0, min(1, under(u, v))) if under else .40
        if uv_out: SPOT[first + i] = uv_out(u, v)
        if uv_in: SPOT[first + o + i] = uv_in(u, v)
def spark(c, out, r, thick, colour, weight, n=8, turn_=0, inner=.42):
    """A small cut star with n points."""
    global WHOLE
    c, out = U(c), U(out).normalized(); a = out.cross(U((0, 0, 1))).normalized(); b = a.cross(out).normalized(); m = 2 * n; at = lambda i: c + (a * math.sin(turn_ + math.tau * i / m) + b * math.cos(turn_ + math.tau * i / m)) * (r * (1 if i % 2 == 0 else inner) * (1 if i % 4 == 0 else .82 if i % 2 == 0 else 1))
    old, WHOLE = WHOLE, True; add([at(i) for i in range(m)] + [c + out * thick, c - out * thick], [(i, (i + 1) % m, m) for i in range(m)] + [((i + 1) % m, i, m + 1) for i in range(m)], colour, weight, smooth=False); WHOLE = old
# chains, cut stones and what is tied to a chain of bones in any direction (Isveig, Amarante)
def follow(name, pts):
    """Tied to a chain in any direction: every point follows the two nearest pieces."""
    q = np.array([tuple(p) for p in pts], float); d = q[1:] - q[:-1]; n = len(d)
    def f(p):
        t = np.clip(((np.array(tuple(p)) - q[:-1]) * d).sum(1) / (d * d).sum(1), 0, 1); i = int(np.argmin(np.linalg.norm(q[:-1] + d * t[:, None] - np.array(tuple(p)), axis=1))); x = i + float(t[i]) - .5; a = max(0, min(n - 1, math.floor(x))); u = min(1, max(0, x - a)); b = min(a + 1, n - 1); w = {f"{name}_{a}": 1 - u}; w[f"{name}_{b}"] = w.get(f"{name}_{b}", 0) + u; return w
    f.region = None; return f
def fixed(w): f = lambda p: w; f.region = None; return f
def link(c, way, flat, long_, wide, r, colour, weight, n=None):
    """One link of a chain. way: along the chain, flat: across it, in the plane of the link."""
    n = n or (8 if LOW else 14); c, way = U(c), U(way).normalized(); flat = U(flat); flat = (flat - way * flat.dot(way)).normalized(); pts = []
    for a in np.linspace(0, math.tau, n, False): s, k = math.sin(a), math.cos(a); pts.append(c + way * (k * wide + math.copysign(max(0, long_ - wide), k) * min(1, abs(k) * 3)) + flat * s * wide)
    first = len(V); tube(pts, r, colour, weight, sides=4 if LOW else 6, closed=True); m = (len(V) - first) // len(pts)
    if m: tone(first, [m] * len(pts), lambda i, u: .52 + .40 * math.cos(math.tau * u + .8))
def crystal(top, tip, r, colour, weight, sides=6, waist=.30, turn_=0):
    """A cut crystal with a point at both ends; flat faces."""
    top, tip = U(top), U(tip); d = (tip - top).normalized(); a = d.cross(U((.2, 1, .1))).normalized(); b = d.cross(a); mid = top.lerp(tip, waist); ring_ = [mid + (a * math.cos(turn_ + math.tau * i / sides) + b * math.sin(turn_ + math.tau * i / sides)) * r for i in range(sides)]; first = len(V)
    add(ring_ + [top, tip], [(i, (i + 1) % sides, sides) for i in range(sides)] + [((i + 1) % sides, i, sides + 1) for i in range(sides)], colour, weight, smooth=False)
    if len(V) > first: TONE.update({first + i: x for i, x in enumerate([(1, .15, .75, .10, .90, .30)[i % 6] for i in range(sides)] + [.70, .45])})
# a flower for the hair (Lielle, Nashira)
def flower(c, out, n, long_, wide, colour, weight, curl=.6, turn_=0):
    """A flower of n pointed petals that open round the way out and bend back at their tips."""
    global WHOLE
    c, out = U(c), U(out).normalized(); ea = out.cross(U((0, 0, 1))).normalized(); eb = ea.cross(out).normalized(); old, WHOLE = WHOLE, True
    for i in range(n):
        a = turn_ + math.tau * i / n; r = ea * math.cos(a) + eb * math.sin(a); s = out.cross(r).normalized(); high = long_ * (.62 if i % 2 else .50); g = []
        for t in np.linspace(.04, 1, 4 if LOW else 6):
            h = wide * math.sin(math.pi * min(1, t * .88 + .06)) ** .8 * (1 - .5 * step(.75, 1, t)) + .0008
            p = c + r * long_ * t + out * high * (t - curl * t * t)
            g.append([p - s * h + out * h * .35, p, p + s * h + out * h * .35])
        slab(g, .0022, colour, weight)
    WHOLE = old
