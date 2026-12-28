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
