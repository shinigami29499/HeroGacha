"""The shapes of the two soldiers of each kingdom who fight from afar (Design/KINGDOM-MAGE-RANGED.md): goldmage (lamp staff), goldbow (longbow, drawn without a string: the game draws it),
goldcaster (sun rod), alchemist (flask, box of flasks on the back) and crossbow (crossbow, pavise on the back) and silverbow (longbow, quiver). They stand on the bodies of golden_parts.golden and unquiet_parts.soldier, with parts left out
and others put on. Plain Python. Everything held hangs on its hand bone alone, in pieces apart from the glove, so that the game can take it away; the glove itself never has that bone alone.
Hands are those of this script; the file for the game is turned round (Shape.turned), so what is in R_Hand here is in the left hand there.
Importing this file registers the six kinds in unquiet_parts."""
import math
import unquiet_parts as P
import golden_parts as G
from unquiet_parts import Shape, EMPTY, add, sub, mul, unit, ramp, curve
from golden_parts import slab, ribbon, plate, hoop, disc

# silver pair: their own palette lies on these fields (PALETTE at the end)
PLATE, LIT, DARK, BLUE, LIQUID, BRASS, LEATHER = 0, 1, 2, 3, 4, 7, 8
tau = math.tau
# half width of the bow limbs, how far the tips of the bow lie behind the grip, and where the tips are: along the weapon, towards the body (see bow_tips)
BOW = dict(half=.700, sweep=.165, flick=.045)
FOREIGN = ("goldmage", "goldbow", "goldcaster", "alchemist", "crossbow", "silverbow")

# ---------------------------------------------------------------- building blocks
def carried(s, k, lean):
    """The places in the fist, as for every soldier: u along the weapon (between thumb and fingers), v square to it, level, t up, all with the arms spread."""
    m = 1 if k == "L" else -1; w = s.at(f"{k}_Hand"); o = (w[0] + m * .055, w[1], w[2]); d = unit((m * math.sin(lean), -math.cos(lean), 0)); side = (d[1], -d[0], 0)
    return (lambda u, v=0, t=0: add(o, add(mul(d, u), add(mul(side, v), (0, 0, t))))), s.only(f"{k}_Hand")

def rod(s, at, w, rows, colour, n=6, turn=0, v=0, t=0):
    """Round about a line along the weapon: rows of (how far ahead of the fist, radius). colour: one, or one for each band."""
    return s.loft([[at(u, v + r * math.sin(tau * (q + turn) / n), t + r * math.cos(tau * (q + turn) / n)) for q in range(n)] for u, r in rows], colour, w)

def glove(s, k, colour):
    """The glove of the golden and silver soldiers, but it goes a little with the forearm too: what has the hand's bone alone is what the soldier can lose."""
    m = 1 if k == "L" else -1; wr = s.at(f"{k}_Hand"); x = lambda dx: (wr[0] + m * dx, wr[1], wr[2])
    s.pipe([(x(-.012), .058, .058), (x(.025), .084, .076), (x(.070), .086, .078), (x(.108), .062, .060)], colour, lambda p, k=k: {f"{k}_Hand": .82, f"{k}_LowerArm": .18}, n=8, square=.8)

def shell(s, rows, paint, weight):
    """A closed piece of cloth: rows of points, each its front from one side to the other and then its back the other way. paint(band, side): the colour of each face."""
    ids = [[s.corner(p, weight(p)) for p in r] for r in rows]; n = len(ids[0])
    for i, (a, b) in enumerate(zip(ids, ids[1:])):
        for q in range(n): s.face([a[q], a[(q + 1) % n], b[(q + 1) % n], b[q]], paint(i, q))
    for row, i, way in ((ids[0], 0, -1), (ids[-1], len(ids) - 2, 1)):
        for q in range(n // 2 - 1): s.face([row[q], row[q + 1], row[n - 2 - q], row[n - 1 - q]][::way], paint(i, q))

def around(wide, deep, square=.62):
    """A point round the body: a in degrees from the front towards +x, z high, out of the squarish oval by `out`."""
    def at(a, z, out=0.0):
        si, co = math.sin(math.radians(a)), math.cos(math.radians(a)); return (math.copysign(abs(si) ** square, si) * (wide(z) + out), -math.copysign(abs(co) ** square, co) * (deep(z) + out), z)
    return at

def long_cloth(s):
    """Long cloth that goes with the legs. Shape.cloth leaves the thighs free to come through: here the cloth has taken the thigh's way already a hand below the belt,
    goes with the shin below the knee, and the two sides part sooner in the middle."""
    def w(p):
        top, knee = s.at("L_UpperLeg")[2], s.at("L_LowerLeg")[2]; k = min(1, max(0, (top + .05 - p[2]) / (top - knee) * 2)); low = .9 * min(1, max(0, (knee + .03 - p[2]) / knee * 2))
        left = .5 + .5 * math.tanh(p[0] / .05); out = {"C_Hips": 1 - k}
        for side, share in (("L", left), ("R", 1 - left)): out[f"{side}_UpperLeg"] = k * share * (1 - low); out[f"{side}_LowerLeg"] = k * share * low
        return out
    return w

def coat(s, at, spans, heights, weight, colour, trim, thick=.028, edge=.019, hem=.028, slit_edges=True):
    """Long cloth in panels round the body: spans (from angle, to angle) with slits between, heights from the hem up; a band of trim along the hem and, along each slit, a narrow one."""
    zs = [heights[0], heights[0] + hem] + list(heights[1:]); first = len(s.F)
    for a0, a1 in spans:
        def beside(a, way):          # the angle that lies `edge` metres along the hem from a
            lo, hi = 0.0, (a1 - a0) / 3
            for _ in range(20): mid = (lo + hi) / 2; lo, hi = (mid, hi) if math.dist(at(a, heights[0]), at(a + way * mid, heights[0])) < edge else (lo, mid)
            return a + way * lo
        b0, b1 = beside(a0, 1), beside(a1, -1); inside = max(1, int((b1 - b0) / 22 + .5)); angles = [a0] + [b0 + (b1 - b0) * k / inside for k in range(inside + 1)] + [a1]
        n = len(angles); rows = [[at(a, z) for a in angles] + [at(a, z, -thick) for a in angles[::-1]] for z in zs]
        def paint(i, q, n=n): return trim if i == 0 and (q < n - 1 or q == 2 * n - 1 or q == n - 1) else trim if slit_edges and (q in (0, n - 2, n - 1, 2 * n - 1)) else colour
        shell(s, rows, paint, weight)
    s.long = getattr(s, "long", set()) | set(range(first, len(s.F)))          # for the checks: the long cloth, which the legs must not come through

def block(s, centre, ux, uy, uz, size, colour, weight, bevel=.008, edge=None):
    """A small box with a cut edge: centre, three axes of length one, half sizes along them; uz looks out."""
    hx, hy, hz = size
    def place(x, y, n): return add(centre, add(mul(ux, x), add(mul(uy, y), mul(uz, n))))
    slab(s, [(-hx, -hy), (hx, -hy), (hx, hy), (-hx, hy)], place, -hz, hz, colour, weight, bevel, edge)

def rigid(weight, centre):
    """A stiff thing that hangs on cloth: all its corners as its middle."""
    w = weight(centre); return lambda p: w

def done(s): s.rough = set(range(len(s.F))); return s

# ---------------------------------------------------------------- golden: the mage
def goldmage(j):
    s = G.golden(j, "goldmage", leave=("hanging", "tassets", "gloves"))
    surface, skirt = s.surface, long_cloth(s)
    # gold edges down the two sides of the tabard on his chest
    for m in (1, -1):
        rows = []
        for z, x in ((.768, .062), (.820, .066), (.875, .074), (.930, .086), (.985, .098)):
            rows.append([surface(m * x + dx, z, -1, out) for dx, out in ((-.017, .020), (-.011, .040), (.011, .040), (.017, .020))])
        ribbon(s, rows, (G.BRIGHT, G.GOLD, G.BRIGHT, G.SHADE), s.trunk)
    # and on his back: the same ivory over the back plates, from the belt into the collar, edged with gold
    rows = [[surface(w * k, z, 1, out) for k, out in ((-1, .026), (-.78, .050), (0, .052), (.78, .050), (1, .026))] for z, w in ((.752, .130), (.820, .142), (.900, .164), (.960, .180), (1.010, .166))]
    ribbon(s, rows, (G.GOLD, G.IVORY, G.IVORY, G.GOLD, G.IVORY), s.trunk)
    # the long tabard: two straight panels in front, two at each side, a whole one behind, down to the shins, gold hems and slits
    wide = lambda z: ramp(z, (.235, .296), (.40, .288), (.60, .260), (.69, .238), (.735, .194)); deep = lambda z: ramp(z, (.235, .276), (.40, .268), (.60, .246), (.69, .220), (.735, .165))          # full below the belt, or the crimson under it comes through in the stance
    at = around(wide, deep)
    coat(s, at, ((.6, 48), (-48, -.6)), (.235, .40, .54, .69, .735), skirt, G.IVORY, G.GOLD)
    coat(s, at, ((54, 122), (-122, -54)), (.245, .40, .54, .69, .735), skirt, G.IVORY, G.GOLD)
    coat(s, at, ((128, 232),), (.235, .40, .54, .69, .735), skirt, G.IVORY, G.GOLD)
    s.loft([[around(lambda z: w_, lambda z: d_)(360 * q / 10, z) for q in range(10)] for z, w_, d_ in ((.56, .145, .100), (.72, .150, .112))], G.RED, skirt)          # crimson under it, with the same weights so that it stays inside
    # a closed book at the belt, on the side away from the staff
    a = 68; p = at(a, .622, .052); out = unit((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); across = (-out[1], out[0], 0); up = (0, 0, 1); w = rigid(skirt, at(a, .66))
    block(s, p, across, up, out, (.056, .074, .020), G.IVORY, w, .004)
    for off in (-.029, .029): block(s, add(p, mul(out, off)), across, up, out, (.066, .085, .010), G.WOOD, w, .006)
    block(s, add(p, mul(across, -.064)), across, up, out, (.010, .085, .036), G.WOOD, w, .005)          # spine
    block(s, add(p, mul(out, .043)), across, up, out, (.020, .020, .007), G.GOLD, w, .005, G.BRIGHT)          # clasp
    block(s, add(p, add(mul(out, .006), (0, 0, .100))), across, up, out, (.012, .020, .008), G.RED, w, .003)          # the end of a ribbon between the pages
    for k in "LR": glove(s, k, G.RED)
    # ---- the staff with its lamp: 1.00 ahead of the fist, .52 behind
    at, w = carried(s, "R", .30)
    rod(s, at, w, ((-.505, .021), (.655, .021)), G.WOOD, 8)
    rod(s, at, w, ((-.520, .014), (-.508, .030), (-.462, .030), (-.450, .019)), G.GOLD, 8)          # butt
    rod(s, at, w, ((.610, .021), (.622, .034), (.648, .034), (.662, .024), (.700, .030)), G.GOLD, 8)          # neck
    rod(s, at, w, ((.690, .040), (.718, .112), (.740, .112), (.746, .088)), [G.SHADE, G.BRIGHT, G.GOLD], 6)          # foot plate
    rod(s, at, w, ((.742, .066), (.800, .074), (.866, .074)), G.GLASS, 6)          # six-sided glass
    for q in range(6):          # a bar at every corner, clear of the glass so that the outline does not fill the gap
        a = tau * q / 6; rv, rt = math.sin(a), math.cos(a)
        rod(s, at, w, ((.738, .0095), (.872, .0095)), G.SHADE, 4, .5, v=.099 * rv, t=.099 * rt)
    rod(s, at, w, ((.864, .092), (.868, .122), (.886, .122), (.938, .050), (.950, .030)), [G.SHADE, G.BRIGHT, G.GOLD, G.BRIGHT], 6)          # roof
    hoop(s, lambda v, u, n: at(.972 + u, v, n), .028, .013, .010, G.GOLD, w, n=8, edge=G.BRIGHT)          # the ring at its top, 1.00 from the fist
    return done(s)

# ---------------------------------------------------------------- golden: the war mage
def goldcaster(j):
    """The second of their two who work by the light: a long crimson coat where the lantern bearer wears ivory, an ivory stole, and a short rod with a great sun disc."""
    s = G.golden(j, "goldcaster", leave=("chest cloth", "hanging", "tassets", "gloves"), pads=.80, sleeve=G.RED)
    surface, skirt = s.surface, long_cloth(s)
    for m in (1, -1):          # the stole: two straight ivory bands with gold edges from the shoulders to the belt
        rows = [[surface(m * x + dx, z, -1, out) for dx, out in ((-.030, .022), (-.022, .048), (.022, .048), (.030, .022))] for z, x in ((.752, .072), (.850, .082), (.950, .100), (1.030, .118))]
        ribbon(s, rows, (G.GOLD, G.IVORY, G.GOLD, G.SHADE), s.trunk)
    wide = lambda z: ramp(z, (.235, .286), (.40, .276), (.60, .256), (.69, .234), (.735, .194)); deep = lambda z: ramp(z, (.235, .268), (.40, .258), (.60, .240), (.69, .216), (.735, .165))
    at = around(wide, deep)
    coat(s, at, ((14, 64), (-64, -14)), (.235, .40, .54, .69, .735), skirt, G.RED, G.GOLD)          # open in front over crimson
    coat(s, at, ((70, 140), (-140, -70)), (.245, .40, .54, .69, .735), skirt, G.RED, G.GOLD)
    coat(s, at, ((146, 214),), (.235, .40, .54, .69, .735), skirt, G.RED, G.GOLD)
    s.loft([[around(lambda z: w_, lambda z: d_)(360 * q / 10, z) for q in range(10)] for z, w_, d_ in ((.50, .160, .112), (.72, .150, .112))], G.IVORY, skirt)
    for k in "LR": glove(s, k, G.IVORY)
    at, w = carried(s, "R", .30)
    rod(s, at, w, ((-.300, .020), (.520, .020)), G.WOOD, 8)
    rod(s, at, w, ((-.320, .014), (-.305, .034), (-.270, .034), (-.258, .019)), G.GOLD, 8)          # butt
    rod(s, at, w, ((.500, .022), (.512, .040), (.548, .040), (.566, .026)), G.GOLD, 8)          # neck
    disc_ = lambda v, u, n: at(.720 + u, v, n)
    hoop(s, disc_, .165, .122, .020, G.GOLD, w, n=12, edge=G.BRIGHT)
    s.loft([[at(.720 + r * math.cos(tau * q / 10), r * math.sin(tau * q / 10), k) for q in range(10)] for r, k in ((.030, -.026), (.062, -.012), (.062, .012), (.030, .026))], G.GLASS, w)          # the light in its middle
    for q in range(8):          # spokes and rays
        a = tau * (q + .5) / 8; c, si = math.cos(a), math.sin(a)
        s.pipe([(at(.720 + r * c, r * si), .009, .009) for r in (.058, .126)], G.SHADE, w, n=4, up=(0, 0, 1))
        s.pipe([(at(.720 + r * c, r * si), t_, t_) for r, t_ in ((.160, .022), (.205, .010), (.245, .002))], G.BRIGHT, w, n=4, up=(0, 0, 1))
    return done(s)

# ---------------------------------------------------------------- golden: the archer
def bow_line(u):
    """The middle line of the bow: how far towards the archer it lies at u from the grip. The limbs sweep back and the ends flick forward again."""
    t = abs(u) / BOW["half"]; return ramp(t, (0, 0), (.10, 0), (.30, .030), (.52, .090), (.72, .148), (.86, BOW["sweep"]), (.93, BOW["sweep"] - .010), (1.0, BOW["sweep"] - BOW["flick"]))

def goldbow(j):
    s = G.golden(j, "goldbow", leave=("chest cloth", "hanging", "tassets", "gloves"), pads=.88, sleeve=G.IVORY)
    surface = s.surface
    # the bare breastplate: one broad facet above, one below, where the others wear the tabard
    for x0, x1, low, high in ((-.088, .088, .900, 1.004), (-.084, .084, .772, .878)):
        plate(s, [(x0 + (x1 - x0) * k / 2, low, high) for k in range(3)], lambda x, z, n: surface(x, z, -1, .016 + n), G.GOLD, s.trunk, .028, .011, G.BRIGHT)
    # brown strap from the quiver's shoulder down across the chest to the other hip, with a buckle
    line = ((.205, 1.050), (.150, 1.000), (.080, .935), (.000, .868), (-.080, .808), (-.150, .772))
    rows = []
    for i, (x, z) in enumerate(line):
        a, b = line[max(0, i - 1)], line[min(len(line) - 1, i + 1)]; dx, dz = b[0] - a[0], b[1] - a[1]; far = math.hypot(dx, dz); nx, nz = -dz / far * .030, dx / far * .030
        rows.append([surface(x + nx * k, z + nz * k, -1, out) for k, out in ((1, .020), (.7, .046), (-.7, .046), (-1, .020))])
    ribbon(s, rows, (G.WOOD,) * 4, s.trunk)
    block(s, surface(.094, .948, -1, .054), unit((1, 0, .9)), unit((-.9, 0, 1)), (0, -1, 0), (.030, .036, .008), G.GOLD, s.only("C_UpperChest"), .004)
    # crimson skirt with an ivory hem
    skirt = long_cloth(s)
    at = around(lambda z: ramp(z, (.50, .266), (.62, .238), (.735, .190)), lambda z: ramp(z, (.50, .222), (.62, .202), (.735, .162)))
    coat(s, at, ((3, 62), (-62, -3), (70, 140), (-140, -70), (148, 212)), (.505, .58, .65, .735), skirt, G.RED, G.IVORY, thick=.028, hem=.040, slit_edges=False)
    # a short gold plate over each hip, on the skirt
    for m in (1, -1):
        angles = (58, 76, 96, 118); over = skirt
        rows = [[at(m * a, z, out) for z, out in ((.722, .024), (.700, .058), (.640, .076), (.620, .073), (.628, .046), (.712, .012))] for a in angles]
        ribbon(s, rows, (G.GOLD, G.GOLD, G.BRIGHT, G.BRIGHT, G.SHADE, G.SHADE), over)
    for k in "LR": glove(s, k, G.RED)
    quiver(s, G.RED, G.IVORY, G.GOLD, G.WOOD, G.IVORY)
    longbow(s, G.WOOD, G.GOLD, G.IVORY)
    return done(s)

def longbow(s, wood, band, ivory):
    """The longbow, upright when the arm points forward (the thumb looks up then); .70 to each side of the fist; no string: the game draws it."""
    at, w = carried(s, "L", 0); half = BOW["half"]
    us = [-half + 2 * half * u for u in (0, .025, .07, .14, .22, .30, .38, .44, .50, .56, .62, .70, .78, .86, .93, .975, 1)]
    def section(u):
        t = abs(u) / half; wide, deep = ramp(t, (0, .032), (.16, .040), (.55, .035), (.90, .024), (1, .015)), ramp(t, (0, .030), (.16, .024), (.55, .021), (1, .015)); v = bow_line(u)
        return [at(u, v + deep * cv, wide * st) for cv, st in ((1, 0), (.55, 1), (-.55, 1), (-1, 0), (-.55, -1), (.55, -1))]
    s.loft([section(u) for u in us], wood, w)
    def wrap(u0, u1, r, colour):
        s.loft([[at(u, bow_line(u) + r * math.sin(tau * q / 6), 1.2 * r * math.cos(tau * q / 6)) for q in range(6)] for u in (u0, u1)], colour, w)
    for side in (1, -1):
        wrap(*sorted((side * .095, side * .130)), .033, band)          # bindings above and below the hand
        wrap(*sorted((side * .628, side * .664)), .025, ivory)          # where the string sits
        wrap(*sorted((side * .672, side * .700)), .018, band)          # tip

def quiver(s, body, trim, band, wood, fletch):
    """Square, across his back, its mouth over the shoulder of the bow hand, arrows in it."""
    w = s.only("C_Chest"); foot, mouth = (-.130, .292, .700), (.180, .292, 1.095); d = unit(sub(mouth, foot)); side = unit((d[2], 0, -d[0])); back = (0, 1, 0); long = math.dist(foot, mouth)
    def ring(f, k, deep): return [add(foot, add(mul(d, f * long), add(mul(side, a * k), mul(back, b * deep)))) for a, b in ((-1, -.6), (-.6, -1), (.6, -1), (1, -.6), (1, .6), (.6, 1), (-.6, 1), (-1, .6))]
    rows = ((0, .044, .032), (.03, .056, .044), (.14, .060, .046), (.17, .056, .043), (.66, .066, .050), (.69, .072, .056), (.97, .074, .058), (1.0, .066, .050))
    s.loft([ring(*r) for r in rows], [body, body, body, trim, body, body, band], w)
    for i, (a, b, up) in enumerate(((-.040, -.012, .180), (-.004, .016, .225), (.034, -.014, .198), (.006, -.028, .160))):
        base = add(mouth, add(mul(side, a), mul(back, b))); top = add(base, add(mul(d, up), mul(side, a * .5)))
        s.pipe([(sub(base, mul(d, .05)), .0075, .0075), (top, .0075, .0075)], wood, w, n=4, up=back)
        for turn in (side, back):          # two crossed feathers, seen from every way
            thin = back if turn is side else side
            s.loft([[add(add(top, mul(d, h)), add(mul(turn, x * wide), mul(thin, y * .005))) for x, y in ((-1, 0), (0, 1), (1, 0), (0, -1))] for h, wide in ((-.095, .012), (-.065, .038), (.004, .016))], fletch, w)

# ---------------------------------------------------------------- silver: what the alchemist and the crossbowman share
TILT, Y0, Z0 = .27, .012, 1.10
def tip(p): co, si = math.cos(TILT), math.sin(TILT); return (p[0], Y0 + (p[1] - Y0) * co + (p[2] - Z0) * si, Z0 + (p[2] - Z0) * co - (p[1] - Y0) * si)
HELM = ((1.035, .166), (1.060, .190), (1.110, .207), (1.200, .216), (1.290, .214), (1.365, .200), (1.430, .170), (1.485, .124), (1.520, .072), (1.536, .022))
def on_helm(a, z, off=0.0):
    """A point on the round helmet: a round it from the front (radians), off out of it."""
    r = ramp(z, *HELM) + off; return tip((math.sin(a) * r, Y0 - math.cos(a) * r * 1.03, z))

def patch(s, z0, z1, a0, a1, out, colour, weight, count=14, edge=None):
    """A skin laid on the helmet between two heights and two angles (each may change with the height), out of it by `out`, closed."""
    zs = [z0, z0 + (z1 - z0) * .14, (z0 + z1) / 2, z1 - (z1 - z0) * .14, z1]; rows = []
    for k in range(count + 1):
        f = k / count; a = lambda z: a0(z) + (a1(z) - a0(z)) * f
        rows.append([on_helm(a(z0), z0, -.012)] + [on_helm(a(z), z, out * (.4 if z in (z0, z1) else 1)) for z in zs] + [on_helm(a(z1), z1, -.012)])
    e = colour if edge is None else edge
    ribbon(s, rows, (e, e, colour, colour, e, e, colour), weight)

def round_helmet(s, bands):
    """A closed round helmet: a dome with a flared rim, straight bands round it (height from, to, how far out, colour, colour of the steps), and on top a socket with the blue plume of the silver soldiers."""
    hd = s.only("C_Head"); n = 14; A = [tau * q / n for q in range(n)]
    rows = [(1.052, -.030, DARK), (1.035, 0, LIT), (1.052, .012, LIT), (1.074, .008, PLATE)]; z = 1.074
    for low, high, out, colour, step in bands:
        rows += [(low - .006, 0, step), (low, out, colour), (high, out, step), (high + .006, 0, PLATE)]; z = high + .006
    rows += [(h, 0, PLATE) for h in (1.200, 1.300, 1.380, 1.445, 1.500, 1.536) if h > z + .020]
    s.loft([[on_helm(a, h, o) for a in A] for h, o, _ in rows], [c for *_, c in rows][:-1], hd)
    for m in (1, -1):          # a rivet at each temple
        slab(s, disc(.034, 6), lambda x, y, k, m=m: tip((m * (.210 + k), Y0 + x + .012, 1.180 + y)), -.010, .026, LIT, hd, .008, PLATE)
    s.pipe([(tip((0, Y0, 1.520)), .030, .030), (tip((0, Y0, 1.565)), .034, .034), (tip((0, Y0, 1.600)), .022, .022)], DARK, hd, n=6, up=(1, 0, 0))
    line = curve([(0, .030, 1.575), (0, .050, 1.668), (0, .120, 1.738), (0, .230, 1.720), (0, .318, 1.618), (0, .345, 1.470)], 8); R = (.024, .046, .068, .076, .072, .060, .040, .004)
    s.pipe([(p, r, r * .95) for p, r in zip(line, R)], BLUE, hd, n=6, up=(1, 0, 0))

def silver_front(x, z, out=0.0, side=-1):
    """A point on the silver breastplate, in front (side -1) or behind."""
    rows = ((.752, .152, .120, 0, .008), (.830, .176, .136, -.004, .020), (.920, .194, .146, -.004, .026), (1.000, .188, .136, .002, .016), (1.055, .150, .112, .010, .006), (1.085, .118, .092, .016, 0))
    w, d, y, keel = (ramp(z, *((r[0], r[k]) for r in rows)) for k in (1, 2, 3, 4))
    si = min(1, abs(x) / (w * 1.12)) ** (1 / .92); c = math.sqrt(max(0, 1 - si * si))
    return (x, y + side * (c ** .92 * d + out) - (keel * c ** 5 if side < 0 else 0), z)

def band(s, line, wide, out, thick, colour, weight, side=-1, surface=silver_front):
    """A strap on the breast or back along points (x, z)."""
    rows = []
    for i, (x, z) in enumerate(line):
        a, b = line[max(0, i - 1)], line[min(len(line) - 1, i + 1)]; dx, dz = b[0] - a[0], b[1] - a[1]; far = math.hypot(dx, dz); nx, nz = -dz / far * wide, dx / far * wide
        rows.append([surface(x + nx * k, z + nz * k, o, side) for k, o in ((1, out - thick), (.7, out), (-.7, out), (-1, out - thick))])
    ribbon(s, rows, (colour,) * 4, weight)

def recolour(s, old, new):
    s.C = [new if c == old else c for c in s.C]

# ---------------------------------------------------------------- silver: the alchemist
def alchemist(j):
    s = P.soldier(j, "alchemist", leave=("ridge", "skirt", "gloves", "helmet"), breast=[DARK, BLUE, BLUE, BLUE, BLUE, BLUE])
    recolour(s, P.DEEP, BLUE)          # blue sleeves and hose where the melee soldiers wear dark cloth
    hd = s.only("C_Head"); round_helmet(s, ((1.300, 1.334, .016, LIT, PLATE),))          # the round brow
    # ---- the face: a narrow slit under the brow and a veil of leather over nose and mouth, a hem at its upper edge
    patch(s, 1.222, 1.262, lambda z: -1.20, lambda z: 1.20, .006, EMPTY, hd, 10)
    jaw = lambda z: ramp(z, (1.058, .74), (1.12, 1.10), (1.20, 1.30))
    patch(s, 1.062, 1.205, lambda z: -jaw(z), jaw, .020, LEATHER, hd, 10)
    patch(s, 1.190, 1.212, lambda z: -1.30, lambda z: 1.30, .030, BRASS, hd, 10)
    # ---- the long blue apron coat, leather along its edges: one apron in front, a panel at each side, two behind
    skirt = long_cloth(s)
    wide = lambda z: ramp(z, (.335, .286), (.54, .264), (.735, .180)); deep = lambda z: ramp(z, (.335, .262), (.54, .242), (.735, .148))
    at = around(wide, deep, .70)
    coat(s, at, ((-44, 44),), (.335, .54, .735), skirt, BLUE, LEATHER, hem=.034)
    coat(s, at, ((51, 124), (-124, -51)), (.345, .54, .735), skirt, BLUE, LEATHER, hem=.034)
    coat(s, at, ((131, 178.5), (181.5, 229)), (.335, .54, .735), skirt, BLUE, LEATHER, hem=.034)
    # pouches on the belt
    for a in (-52, 56):
        out = unit((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); across = (-out[1], out[0], 0); c = at(a, .690, .040)
        block(s, c, across, (0, 0, 1), out, (.044, .048, .024), LEATHER, rigid(skirt, at(a, .72)), .010)
        block(s, add(c, add(mul(out, .024), (0, 0, .030))), across, (0, 0, 1), out, (.047, .022, .009), DARK, rigid(skirt, at(a, .72)), .005)
    block(s, silver_front(0, .733, .036), (1, 0, 0), (0, 0, 1), (0, -1, 0), (.030, .024, .006), BRASS, s.only("C_Hips"), .004)          # buckle
    # ---- the strap with three flasks, from the shoulder of the flask hand to the other hip
    line = ((-.190, 1.040), (-.130, 1.000), (-.065, .950), (.000, .893), (.065, .835), (.140, .780))
    band(s, line, .026, .044, .030, LEATHER, s.trunk)
    for x, z in ((-.105, .965), (-.022, .900), (.064, .822)):
        o = silver_front(x, z, .082); c = lambda h, o=o: add(o, (0, -h * .25, h))
        w = rigid(s.trunk, o)
        s.loft([[add(c(h), (r * math.sin(tau * q / 5), r * math.cos(tau * q / 5), 0)) for q in range(5)] for h, r in ((-.048, .025), (-.022, .044), (.010, .042), (.036, .018), (.074, .020))],
               [LIQUID, LIQUID, LIT, LIT], w)
        s.loft([[add(c(h), (.015 * math.sin(tau * q / 6), .015 * math.cos(tau * q / 6), 0)) for q in range(6)] for h in (.072, .100)], LEATHER, w)
    # a strap over the back to the tank
    band(s, ((-.190, 1.040), (-.080, .965), (.040, .870), (.140, .790)), .026, .040, .030, LEATHER, s.trunk, side=1)
    for k in "LR": glove(s, k, LEATHER)
    flask_box(s)
    # ---- the flask in the other hand: upright when that arm points forward, a piece of its own
    at, w = carried(s, "R", 0)
    rod(s, at, w, ((.030, .032), (.050, .066), (.085, .086), (.118, .089), (.150, .072), (.178, .044), (.192, .029), (.232, .029), (.238, .040), (.252, .040)),
        [LIQUID, LIQUID, LIQUID, LIT, LIT, LIT, LIT, LIT, LIT], 7)
    rod(s, at, w, ((.248, .027), (.292, .031)), LEATHER, 8)
    return done(s)

def flask_box(s):
    """A leather box of spare flasks high on his back: blunt, square, their corked necks standing out of the top."""
    w = s.only("C_Chest"); up, side, back = (0, 0, 1), (1, 0, 0), (0, 1, 0)
    block(s, (0, .215, .900), side, up, back, (.125, .150, .070), LEATHER, w, .014)
    for z in (.800, 1.000): block(s, (0, .215, z), side, up, back, (.131, .014, .076), BRASS, w, .004)
    for x in (-.070, 0, .070):
        s.pipe([((x, .215, z), r, r) for z, r in ((1.040, .026), (1.095, .026), (1.100, .016), (1.125, .016))], LIQUID, w, n=6, up=(1, 0, 0))
        s.pipe([((x, .215, z), .019, .019) for z in (1.120, 1.150)], DARK, w, n=6, up=(1, 0, 0))

# ---------------------------------------------------------------- silver: the crossbowman and the archer
def marksman(j, who):
    """The body of the two who shoot: round helmet with a narrow visor, quilted blue skirt."""
    s = P.soldier(j, who, leave=("skirt", "gloves", "helmet"))
    recolour(s, P.DEEP, BLUE)
    hd = s.only("C_Head"); round_helmet(s, ((1.270, 1.318, .022, PLATE, LIT),))          # the brow
    # ---- the visor: a narrow straight slit under a round brow, a round chin piece below it with breathing slits at the sides only
    SIDE = 1.30
    patch(s, 1.218, 1.262, lambda z: -SIDE, lambda z: SIDE, .006, EMPTY, hd, 10)
    jaw = lambda z: ramp(z, (1.055, .72), (1.10, 1.12), (1.20, 1.34))
    patch(s, 1.062, 1.218, lambda z: -jaw(z), jaw, .030, PLATE, hd, 10, LIT)          # visor
    for m in (1, -1):
        for a in (.34, .54, .74):
            patch(s, 1.096, 1.180, lambda z, a=a, m=m: m * a - .032, lambda z, a=a, m=m: m * a + .032, .036, EMPTY, hd, 1)
    # ---- the quilted blue skirt: padded rolls side by side, a dark gap between them, and a lighter roll of leather along the belt
    skirt = long_cloth(s)
    at = around(lambda z: ramp(z, (.485, .278), (.60, .250), (.73, .176)), lambda z: ramp(z, (.485, .234), (.60, .210), (.73, .145)), .72)
    rolls = 11; first = len(s.F)
    for q in range(rolls):
        mid = 360 * (q + .5) / rolls; half = 360 / rolls / 2 - 2.6
        rows = []
        for z, k, bulge in ((.488, .86, -.002), (.512, 1.0, .014), (.670, .98, .012), (.730, .86, .000)):
            rows.append([at(mid + half * k * u, z, bulge * (1 if u == 0 else .15)) for u in (-1, 0, 1)] + [at(mid + half * k * u, z, -.028) for u in (1, 0, -1)])
        shell(s, rows, lambda i, k: BLUE, skirt)
    s.long = set(range(first, len(s.F)))
    under = around(lambda z: ramp(z, (.51, .212), (.73, .150)), lambda z: ramp(z, (.51, .172), (.73, .120)), .72)
    s.loft([[under(360 * q / 10, z) for q in range(10)] for z in (.515, .620, .725)], DARK, skirt)
    block(s, silver_front(0, .733, .036), (1, 0, 0), (0, 0, 1), (0, -1, 0), (.030, .024, .006), PLATE, s.only("C_Hips"), .004)
    for k in "LR": glove(s, k, LEATHER)
    return s, skirt

def strap(s):
    """Across the breast, with a buckle: it holds what he carries on his back."""
    line = ((.190, 1.048), (.130, 1.000), (.060, .935), (-.010, .870), (-.075, .810), (-.140, .772))
    band(s, line, .028, .046, .030, LEATHER, s.trunk)
    block(s, silver_front(.096, .968, .054), unit((1, 0, .9)), unit((-.9, 0, 1)), (0, -1, 0), (.030, .036, .008), PLATE, s.only("C_UpperChest"), .004, LIT)

def crossbow(j):
    s, skirt = marksman(j, "crossbow")
    strap(s); bolt_case(s, skirt); pavise(s); weapon(s)
    return done(s)

def silverbow(j):
    """The silver archer (owner: "Silver -> add bow"): the longbow, a blue quiver on his back and no pavise."""
    s, skirt = marksman(j, "silverbow")
    strap(s); quiver(s, BLUE, PLATE, LIT, LEATHER, LIT); longbow(s, LEATHER, PLATE, LIT)
    return done(s)

def bolt_case(s, skirt):
    """A leather case at the hip away from the crossbow, the feathered ends of the bolts sticking out."""
    a = 92; out = unit((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); foot, mouth = (.300, .075, .470), (.292, -.085, .700); d = unit(sub(mouth, foot)); side = unit(sub(out, mul(d, sum(p * q for p, q in zip(out, d))))); across = (d[1] * side[2] - d[2] * side[1], d[2] * side[0] - d[0] * side[2], d[0] * side[1] - d[1] * side[0])
    w = rigid(skirt, (.24, -.01, .62)); long = math.dist(foot, mouth)
    def ring(f, k): return [add(foot, add(mul(d, f * long), add(mul(side, x * k * .72), mul(across, y * k)))) for x, y in ((-1, -.6), (-.6, -1), (.6, -1), (1, -.6), (1, .6), (.6, 1), (-.6, 1), (-1, .6))]
    s.loft([ring(f, k) for f, k in ((0, .040), (.04, .052), (.14, .054), (.17, .050), (.84, .062), (.87, .068), (1.0, .068))], [LEATHER, DARK, DARK, LEATHER, DARK, DARK], w)
    for x, y, up in ((-.014, -.030, .085), (.012, .002, .115), (-.006, .032, .090)):
        base = add(mouth, add(mul(side, x), mul(across, y))); top = add(base, mul(d, up))
        s.pipe([(sub(base, mul(d, .03)), .007, .007), (top, .007, .007)], LEATHER, w, n=4, up=side)
        for turn, thin in ((side, across), (across, side)):
            s.loft([[add(add(top, mul(d, h)), add(mul(turn, i * wide), mul(thin, k * .005))) for i, k in ((-1, 0), (0, 1), (1, 0), (0, -1))] for h, wide in ((-.056, .008), (-.040, .022), (.004, .010))], LIT, w)

def pavise(s):
    """The tall wooden shield on his back: wood towards him, outside three blue boards in a silver rim, a round boss. It hangs on the upper chest alone."""
    w = s.only("C_UpperChest"); HALF, LOW, HIGH, CUT = .275, .235, 1.215, .040
    def place(x, y, n): return (x, .268 + .060 * (y - .70) + n + .030 * (1 - (x / HALF) ** 2), y)          # n: away from his back; a little bowed
    def board(x0, x1, y0, y1, low, high, colour, bevel=.007, edge=None):
        xs = [x0 + (x1 - x0) * k / 2 for k in range(3)] if x1 - x0 > .10 else [x0, x1]
        rows = [[place(x, y, n) for x in xs for n in (high,)] + [place(x, y, low) for x in xs[::-1]] for y in (y0, y1)]
        e = colour if edge is None else edge
        shell(s, rows, lambda i, q: colour if q in (0, 1) else e, w)
    for x0, x1 in ((-HALF + .012, -.085), (-.085, .085), (.085, HALF - .012)): board(x0, x1, LOW + .012, HIGH - .012, 0, .030, LEATHER)          # the wood
    for x0, x1 in ((-.215, -.078), (-.064, .064), (.078, .215)): board(x0, x1, LOW + .040, HIGH - .040, .026, .048, BLUE)
    for x0, x1 in ((-HALF, -.210), (.210, HALF)): board(x0, x1, LOW + .02, HIGH - .02, -.006, .058, PLATE)
    for y0, y1 in ((LOW, LOW + .052), (HIGH - .052, HIGH)):
        for x0, x1 in ((-HALF + CUT, 0), (0, HALF - CUT)): board(x0, x1, y0, y1, -.008, .060, PLATE)
    for x in (-HALF + .030, HALF - .030):
        for y in (LOW + .030, .70, HIGH - .030): slab(s, disc(.015, 6, at=(x, y)), place, .050, .072, LIT, w, .005)
    zc = .780
    slab(s, disc(.098, 10, at=(0, zc)), place, .040, .066, PLATE, w, .010, LIT)
    s.loft([[place(x, y, n) for x, y in disc(r, 8, at=(0, zc))] for r, n in ((.066, .060), (.060, .090), (.040, .112), (.012, .122))], [LIT, LIT, PLATE], w)
    s.pipe([(place(x, y, n), .020, .020) for x, y, n in ((-.10, 1.02, 0), (-.08, 1.00, -.09))], DARK, w, n=4)          # the hanger behind the shoulders
    s.pipe([(place(x, y, n), .020, .020) for x, y, n in ((.10, 1.02, 0), (.08, 1.00, -.09))], DARK, w, n=4)

def weapon(s):
    """The crossbow: wood stock through the fist, a steel bow across it lying flat, its string straight, a stirrup at the front. .50 ahead of the fist, .22 behind."""
    at, w = carried(s, "R", 1.0)
    def beam(rows, colour, edge=None):
        """rows: (u, half width, low, high)."""
        loops = [[at(u, a * h, t) for a, t in ((-1, lo + .012), (-.55, lo), (.55, lo), (1, lo + .012), (1, hi - .012), (.55, hi), (-.55, hi), (-1, hi - .012))] for u, h, lo, hi in rows]
        s.loft(loops, colour, w)
    beam(((-.220, .046, -.100, .034), (-.170, .050, -.095, .048), (-.080, .036, -.042, .042), (.060, .042, -.034, .052), (.300, .040, -.028, .056), (.440, .034, -.020, .050)), LEATHER)
    beam(((.100, .013, .044, .060), (.440, .013, .044, .058)), DARK)          # the groove for the bolt
    def limb(side):
        rows = []
        for v, u, k in ((0, .405, 1.0), (.08, .402, .95), (.17, .385, .85), (.245, .345, .70), (.295, .300, .52), (.315, .292, .36)):
            rows.append([at(u + du * k, side * v, t * k) for du, t in ((-.036, .006), (-.014, .046), (.024, .042), (.036, .012), (.020, -.014), (-.024, -.010))])
        s.loft(rows, [DARK, DARK, DARK, PLATE, PLATE], w)
    limb(1); limb(-1)
    s.pipe([(at(.300, -.300, .018), .0085, .0085), (at(.300, .300, .018), .0085, .0085)], PLATE, w, n=4)          # the string: straight, not drawn
    for u0, u1 in ((.372, .392), (.428, .448)): beam(((u0, .044, -.026, .060), (u1, .044, -.026, .060)), PLATE)          # bindings of the bow
    for v in (-.050, .050): s.pipe([(at(.440, v * .8, .010), .013, .013), (at(.488, v, .010), .013, .013)], DARK, w, n=4)          # stirrup
    s.pipe([(at(.488, -.062, .010), .012, .012), (at(.488, .062, .010), .012, .012)], DARK, w, n=4)
    s.pipe([(at(u, 0, t), .010, .010) for u, t in ((.075, -.030), (.040, -.078), (-.050, -.084))], DARK, w, n=4, up=(1, 0, 0))          # trigger bar
    beam(((.120, .040, .040, .072), (.160, .040, .040, .072)), PLATE)          # the nut that holds the string

# ---------------------------------------------------------------- what make_unquiet.py needs to know of them
MAKE = dict(goldmage=goldmage, goldbow=goldbow, goldcaster=goldcaster, alchemist=alchemist, crossbow=crossbow, silverbow=silverbow)
# silver: plate, its light, its shade and blue as the three silver melee soldiers have them (their blue is the plume's), the flask's liquid, the black of the slit, brass, leather; no 6 and nothing from 9 on burns
SILVER = ["97a3b7", "cdd6e4", "465068", "3162ba", "c4703a", "0b0b12", "0b0b12", "b8924a", "6e4a30"] + ["97a3b7"] * 7
P.MAKE.update(MAKE); P.PALETTE.update(goldmage=G.PALETTE, goldbow=G.PALETTE, goldcaster=G.PALETTE, alchemist=SILVER, crossbow=SILVER, silverbow=SILVER); P.TALL.update(dict.fromkeys(FOREIGN, P.TALL["soldier"])); P.grow_up(FOREIGN)
# the mage holds his staff as the spearmen hold theirs; the archer stands side on, the bow arm out, the other hand at the chest;
# the alchemist holds the flask up beside him, the other hand ready; the crossbowman holds the stock at the hip with the elbow out (so the bow lies flat); the silver archer stands as the golden one
P.STANCE["goldmage"] = P.STANCE["goldcaster"] = P.STANCE["spearman"]
P.STANCE["goldbow"] = dict(lead=(.99, -.07, -.07), leadElbow=(-.1, -1, -.15), rear=(.20, -.36, .48), rearElbow=(-.6, -.6, .8), pelvis=4, chest=8, turn=52, twist=56)
P.STANCE["alchemist"] = dict(lead=(.55, -.66, -.24), leadElbow=(-.2, -1, -.3), rear=(.42, -.46, .72), rearElbow=(-.5, -.8, .7), pelvis=6, chest=12, turn=36, twist=26)
P.STANCE["crossbow"] = dict(lead=(.58, -.83, .52), leadElbow=(-.2, -1, -.2), rear=(.34, -.50, .42), rearElbow=(-.67, -.20, .57), pelvis=5, chest=8, turn=40, twist=30)
P.STANCE["silverbow"] = P.STANCE["goldbow"]
