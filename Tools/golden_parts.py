"""The shapes of the soldiers of the golden kingdom (Design/GOLDEN-SOLDIERS.md): goldguard (tower shield and short sword), goldspear (spear), goldcaptain (flanged mace).
Plain Python in the way of unquiet_parts.py, whose Shape it builds on: the same skeleton, the same build of the fight, the same places for what the hands carry, so the
silver soldiers' moves and reaches hold for them too. Everything is flat, straight and stacked. No cross, no chevron, no light in the slit of the helmet.
Importing this file registers the three kinds in unquiet_parts."""
import math
import unquiet_parts as P
from unquiet_parts import Shape, EMPTY, add, sub, mul, dot, cross, unit, ramp

GOLD, BRIGHT, SHADE, RED, STEEL, SLIT, IVORY, WOOD = 0, 1, 2, 3, 4, EMPTY, 7, 8          # their own palette lies on these fields: PALETTE
GLASS = 9                                                                                # the glass of the spear's lamp and nothing else: the game makes this field burn warm
GOLDEN = ("goldguard", "goldspear", "goldcaptain")
tau = math.tau
# The long axis of the tower shield, in the frame of the left forearm with the arms spread: in their guard and block stances it stands upright.
UPRIGHT = (.4181, -.3839, .8233)
LIP = .250                                                     # how far out the standing inner edge of the shoulder plates begins: just clear of the helmet
SHIELD = dict(wide=.218, high=.400, cut=(.100, .110))          # half width, half height, how much of a corner is cut off (across, along)

# ---------------------------------------------------------------- small building blocks, all of them closed
def slab(s, outline, place, low, high, colour, weight, bevel=.008, edge=None):
    """A flat plate with a cut edge. outline: points (x, y) of a convex form; place(x, y, n): where they are, n out of the plate."""
    mx, my = sum(x for x, _ in outline) / len(outline), sum(y for _, y in outline) / len(outline)
    def inner(d): return [(x - d * (x - mx) / (math.hypot(x - mx, y - my) or 1), y - d * (y - my) / (math.hypot(x - mx, y - my) or 1)) for x, y in outline]
    rings = [(outline, low), (outline, high - bevel), (inner(bevel), high)]
    rows = s.loft([[place(x, y, n) for x, y in ring] for ring, n in rings], [colour, colour if edge is None else edge], weight, caps=(True, False))
    s.face(rows[-1], colour)

def cloth_loft(s, rows, colour, weight):
    """A piece of cloth, closed: each row is its front from one side to the other and then its back the other way. The ends are closed strip by strip, not with one long bent face."""
    ids = s.loft(rows, colour, weight, caps=(False, False)); n = len(rows[0])
    for i in range(n // 2 - 1):
        for row, way in ((ids[0], -1), (ids[-1], 1)): s.face([row[i], row[i + 1], row[n - 2 - i], row[n - 1 - i]][::way], colour[0 if way < 0 else -1] if isinstance(colour, (list, tuple)) else colour)

def cone(s, base, tip, colour, weight):
    """A point standing on a flat base: a ray of a sun."""
    ids = [s.corner(p, weight(p)) for p in base]; t = s.corner(tip, weight(tip)); n = len(ids)
    for q in range(n): s.face([ids[q], ids[(q + 1) % n], t], colour)
    s.face(ids[::-1], colour)

def hoop(s, place, outer, inner, deep, colour, weight, n=10, turn=.5, edge=None):
    """A flat ring of n straight pieces. place(x, y, n): a point of its plane, n out of it. turn: .5 puts a straight piece, not a corner, at the top."""
    b = min(deep, outer - inner) * .30
    section = ((outer, 0), (outer - b, deep), (inner + b, deep), (inner, 0), (inner + b, -deep), (outer - b, -deep))
    rows = [[s.corner(p, weight(p)) for p in (place(r * math.sin(tau * (q + turn) / n), r * math.cos(tau * (q + turn) / n), d) for r, d in section)] for q in range(n)]
    for q in range(n):
        a, c = rows[q], rows[(q + 1) % n]
        for k in range(len(section)): s.face([a[k], c[k], c[(k + 1) % len(section)], a[(k + 1) % len(section)]], colour if edge is None or k % 2 else edge)

def ribbon(s, rows, colours, weight, loop=False):
    """Skin over rows of points, one row after the other: a colour for each side of the row, so that the edges of a plate can be lit and its back left in shade.
    loop: the last row joins the first; otherwise both ends are closed (the rows are convex forms)."""
    ids = [[s.corner(p, weight(p)) for p in row] for row in rows]; n = len(ids[0])
    for a, b in zip(ids, ids[1:] + (ids[:1] if loop else [])):
        for q in range(n): s.face([a[q], a[(q + 1) % n], b[(q + 1) % n], b[q]], colours[q])
    if not loop: s.face(ids[0][::-1], colours[2]); s.face(ids[-1], colours[2])

def plate(s, columns, spot, colour, weight, deep=.022, bevel=.009, edge=1, loop=False):
    """A bevelled plate that follows a round surface. columns: (where along the surface, lower height, upper height); spot(where, height, n): the point, n out of the surface."""
    rows = [[spot(a, z, n) for z, n in ((low, -deep), (low, -bevel), (low + bevel, 0), (high - bevel, 0), (high, -bevel), (high, -deep))] for a, low, high in columns]
    ribbon(s, rows, (SHADE, edge, colour, edge, colour, SHADE), weight, loop)

def disc(r, n=10, turn=.5, at=(0, 0)): return [(at[0] + r * math.sin(tau * (q + turn) / n), at[1] + r * math.cos(tau * (q + turn) / n)) for q in range(n)]

# ---------------------------------------------------------------- one body and armour, three outfits
def golden(j, who="goldguard", leave=(), pads=1.0, sleeve=RED):
    """who: goldguard (tower shield and short sword), goldspear (spear with a small lamp in its sun ring), goldcaptain (a tenth taller, cape, sunburst on his back, mace).
    For kingdom_ranged.py, which dresses the same body otherwise: leave names parts that are not built ("chest cloth", "hanging", "tassets", "gloves"), pads scales the shoulder plates, sleeve is the colour of the upper arm."""
    s = Shape(j); chief = who == "goldcaptain"; hd = s.only("C_Head"); up = (0, 1, 0); s.named = dict(pads=set(), helmet=set())          # named: faces that the checks ask for
    # the captain is taller in the mesh, not by a scale: nothing below the belt moves, breast and shoulders grow upwards, the helmet sits higher and is taller
    lift = (lambda z: ramp(z, (.752, 0), (.90, .036), (1.07, .088))) if chief else (lambda z: 0.0)
    broad = 1.06 if chief else 1.0

    def body(rows, colour, weight=None, n=12, square=.62): return s.body([(z + lift(z), w * (broad if z > .8 else 1), d, y) for z, w, d, y in rows], colour, weight, n=n, square=square)
    # ---- trousers, breastplate, collar, belt
    body([(.565, .108, .086, .0), (.655, .150, .114, .0), (.750, .150, .112, .0)], RED)
    BREAST = ((.740, .174, .128, .0), (.752, .190, .140, .0), (.865, .210, .156, -.004), (.975, .252, .166, -.004), (1.020, .246, .158, .0), (1.052, .204, .134, .006), (1.070, .140, .100, .012))
    body(BREAST, [SHADE, GOLD, GOLD, GOLD, BRIGHT, SHADE])
    def surface(x, z, side, out):
        """A point on the breastplate, in front (side -1) or behind (side 1), out of it by `out`."""
        w, d, y = (ramp(z, *((r[0], r[k]) for r in BREAST)) for k in (1, 2, 3)); w *= broad if z > .8 else 1
        return (x, y + side * (d * max(0, 1 - min(1, abs(x) / w) ** (2 / .62)) ** .31 + out), z + lift(z))
    s.surface = surface
    # large facets: two across the back, two on each side of the tabard in front; straight edges, a shaded gap between them
    for side, spans in ((1, ((-.232, -.007, .896, 1.042), (.007, .232, .896, 1.042), (-.205, .205, .766, .884))), (-1, ((.100, .212, .905, 1.000), (-.212, -.100, .905, 1.000), (.096, .178, .772, .880), (-.178, -.096, .772, .880)))):
        for x0, x1, low, high in spans:
            plate(s, [(x0 + (x1 - x0) * k / 4, low, high) for k in range(5)], lambda x, z, n, side=side: surface(x, z, side, (.016 if side < 0 else .007) + n), GOLD, s.trunk, .028, .011, BRIGHT)
    # the tabard lies on the plate: two thirds of the chest broad at the top
    def cloth_row(z, wide, out, thick=.016): front = [surface(wide * u, z, -1, out - (.006 if abs(u) == 1 else 0)) for u in (-1, -.66, -.22, .22, .66, 1)]; return front + [(x, y + thick, h) for x, y, h in front[::-1]]
    if "chest cloth" not in leave: cloth_loft(s, [cloth_row(z, w, .026) for z, w in ((.748, .112), (.800, .124), (.865, .152), (.920, .166), (.975, .170), (1.015, .158))], IVORY, s.trunk)
    # a gold collar that stands out of the chest, straight below, a shaded step under it
    def collar(z, w, d, y): return (z + lift(z), w, d, y)
    s.loft([s.ring((0, y, z), w, d, 12, .80) for z, w, d, y in (collar(.978, .170, .172, .0), collar(.988, .196, .192, .0), collar(1.000, .206, .202, .0), collar(1.030, .206, .200, .002), collar(1.046, .186, .176, .006), collar(1.070, .146, .132, .010))],
           [SHADE, BRIGHT, GOLD, BRIGHT, SHADE], s.trunk)
    # the hanging tabard, in front and behind: straight sides, straight hem
    def band(rows, colour, weight, thick=.008):
        """A straight piece of cloth from rows of points across; behind them lies the same row again, so that it is closed."""
        cloth_loft(s, [r + [(x, y + thick, z) for x, y, z in r[::-1]] for r in rows], colour, weight)
    skirt = s.cloth(.45)
    for side, hem, wide in (() if "hanging" in leave else ((-1, .360, .116), (1, .345, .112))):
        rows = []
        for z, y, w in ((.730, .146, .90), (.640, .186, .96), (.520, .200, 1.0), (hem, .210, 1.04)):
            rows.append([(-wide * w, side * (y - .014), z), (-wide * w * .45, side * y, z), (wide * w * .45, side * y, z), (wide * w, side * (y - .014), z)])
        band(rows if side < 0 else [r[::-1] for r in rows], IVORY, skirt, -side * .026)          # thinner, its back shows through its front where the legs twist it
    body([(.708, .174, .146, .0), (.716, .192, .162, .0), (.752, .192, .160, .0), (.760, .172, .142, .0)], RED, s.trunk, n=12, square=.62)          # belt
    def waist(x, z, n): return (x, -.164 - n, z)
    slab(s, [(-.032, .708), (.032, .708), (.032, .762), (-.032, .762)], waist, -.002, .016, STEEL, s.trunk, .006)          # buckle
    slab(s, [(-.017, .721), (.017, .721), (.017, .749), (-.017, .749)], waist, .010, .020, RED, s.trunk, .004)
    def strap(x, z, n): return (x, -ramp(z, (.60, .214), (.71, .172)) - n, z)
    slab(s, [(.032, .712), (.068, .712), (.072, .600), (.036, .600)], strap, -.004, .012, RED, skirt, .004)          # its end hangs straight
    # ---- two tasset plates on each hip, one below the other
    for m in (() if "tassets" in leave else (1, -1)):
        for high, low, w, d in ((.722, .618, .244, .186), (.636, .520, .270, .202)):
            def spot(a, r, z):
                si, co = math.sin(math.radians(a)), math.cos(math.radians(a)); return (m * math.copysign(abs(si) ** .62, si) * (w + r), -math.copysign(abs(co) ** .62, co) * (d + r), z)
            angles = (40, 60, 90, 120, 143); over_leg = s.cloth(.72)          # they follow the thigh more than the cloth does, or the trousers show through in a deep stance
            rows = [[spot(a, r, z) for r, z in ((.000, high), (.018, high - .014), (.032, low + .024), (.040, low + .004), (.010, low - .004), (-.022, high - .012))] for a in angles]
            ribbon(s, rows, (GOLD, GOLD, BRIGHT, BRIGHT, SHADE, SHADE), over_leg)          # with a lit lower edge
    # ---- legs and arms
    for k, m in (("L", 1), ("R", -1)):
        h, n, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(h, .030, .0), .092, .096), (x(h, .044, -.12), .100, .104), (x(n, .048, .06), .096, .100), (x(n, .048, -.02), .078, .084)], RED, s.leg(k), n=8, up=up)
        # greave: a raised lit edge above and below, the plate between them a step deeper
        s.pipe([(x(n, .048, -.046), .084, .090), (x(n, .048, -.050), .116, .122), (x(n, .048, -.078), .116, .122), (x(n, .048, -.084), .100, .106), (x(n, .048, -.150), .110, .118),
                (x(f, .042, .058), .090, .098), (x(f, .042, .050), .118, .126), (x(f, .042, .020), .116, .124), (x(f, .040, .012), .096, .102)], [SHADE, BRIGHT, SHADE, GOLD, GOLD, SHADE, BRIGHT, SHADE], s.leg(k), n=8, square=.7, up=up)
        c = x(n, .048, .004, -.078)                        # knee: a faceted plate with a lit edge, on a shaded seat
        s.loft([[(c[0] + a * math.sin(tau * (q + .5) / 6), c[1] + y, c[2] + a * 1.02 * math.cos(tau * (q + .5) / 6)) for q in range(6)] for y, a in ((.040, .080), (.012, .104), (-.008, .106), (-.010, .086), (-.040, .066), (-.052, .038))], [SHADE, BRIGHT, SHADE, GOLD, BRIGHT], s.only(f"{k}_LowerLeg"))
        # broad boots, a little outward so that they do not run into each other
        fx, fy = f[0] + m * .046, f[1]
        s.loft([s.ring((fx, y, hi * .5), w, hi * .5, 8, .72, (1, 0, 0), (0, 0, 1)) for y, w, hi in ((fy + .066, .082, .100), (fy + .034, .112, .128), (fy - .100, .118, .110), (fy - .188, .096, .062), (fy - .222, .044, .030))], GOLD, s.only(f"{k}_Foot"))
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand")); limb = s.arm(k); hand = s.only(f"{k}_Hand")
        def arm(p, limb=limb, k=k):
            """As the arm carries it, but the hand never alone: what has only the hand's bone is let go with the weapon when he is beaten."""
            out = dict(limb(p)); most = out.get(f"{k}_Hand", 0); total = sum(out.values())
            if most > .55 * total: out[f"{k}_LowerArm"] = out.get(f"{k}_LowerArm", 0) + most - .55 * total; out[f"{k}_Hand"] = .55 * total
            return out
        half = lambda p, k=k: {f"{k}_Shoulder": .8, f"{k}_UpperArm": .2}
        # a thick crimson sleeve and elbow with only a small gold cap behind it, so that what shows of the arm between shoulder plate and vambrace is crimson
        s.pipe([(x(a, .01), .086, .090), (x(a, .10), .092, .096), (x(e, -.02), .078, .078), (x(e, .04), .068, .068)], sleeve, limb, n=8)
        s.ball(x(e, .002), .084, sleeve, limb, n=6, m=4)
        s.ball((e[0], e[1] + .066, e[2]), .046, GOLD, limb, n=6, m=4)
        s.pipe([(x(e, .082), .064, .064), (x(e, .088), .102, .102), (x(e, .106), .102, .102), (x(e, .112), .086, .086), (x(w, -.048), .096, .096), (x(w, -.044), .112, .112), (x(w, -.012), .112, .112), (x(w, -.007), .070, .070)],
               [SHADE, BRIGHT, SHADE, GOLD, SHADE, BRIGHT, SHADE], arm, n=8, square=.72)          # vambrace: a raised lit edge at both ends
        if "gloves" not in leave: s.glove_([(x(w, -.012), .058, .058), (x(w, .025), .084, .076), (x(w, .070), .086, .078), (x(w, .108), .062, .060)], RED, hand, n=8, square=.8)          # glove
        # two domed plates over the shoulder, one on the other, and a lip that stands up at the inner edge beside the helmet
        big = (1.20 if chief else 1.0) * pads; z = .056 if chief else 0.0; first = len(s.F)
        small = who == "goldguard" and k == "L"          # the plate under his shield stays short, or it would come through the face of the shield
        fall = 1.0 if small else 2.6 if chief else 1.7          # how far the outer end hangs down: flat plates look like wings from the front
        for x0, x1, inner, outer, deep, tall in ((.205, .540, .994, .948, .178, .088), (.255, .470, 1.068, 1.024, .150, .084)):
            x1, deep, tall = x0 + (x1 - x0) * (1.24 if chief else 1) * (.60 if small else 1) * pads, deep * big * (.88 if small else 1), tall * big
            foot = ((0, -.82), (.34, -1), (.74, -.94), (1, -.56), (1, .56), (.74, .94), (.34, 1), (0, .82))
            def ring(share, high, x0=x0, x1=x1, inner=inner, outer=outer, deep=deep):
                out = []
                for u, v in foot:
                    u_ = .42 + (u - .42) * share; out.append((m * (x0 + (x1 - x0) * u_), deep * v * share, inner + (outer - inner) * fall * max(0, u_) ** 1.5 + z + high))
                return out
            s.loft([ring(.94, -.016), ring(1.0, .000), ring(1.0, .024), ring(.93, .032), ring(.72, tall * .80), ring(.34, tall)], [SHADE, BRIGHT, BRIGHT, GOLD, GOLD], half)
        ribbon(s, [[(m * (LIP + dx + (h - 1.055) * .42), y, h + z) for dx, h in ((0, 1.050), (.000, top_ - .016), (.014, top_), (.040, top_), (.054, top_ - .016), (.058, 1.050))] for y, top_ in ((-.122, 1.128), (-.078, 1.166), (.000, 1.178), (.078, 1.166), (.122, 1.128))],
               (SHADE, BRIGHT, BRIGHT, BRIGHT, GOLD, SHADE), half)
        ahead = lambda u, v, n, m=m, z=z, big=big: (m * (.262 + u), -.180 * big - n, .996 + v + z)
        slab(s, disc(.040, 8), ahead, -.012, .016, BRIGHT, half, .008)
        slab(s, disc(.021, 6), ahead, .012, .024, GOLD, half, .004)
        s.named["pads"] |= set(range(first, len(s.F)))

    # ---- helmet: a slightly tapered round cylinder that flares at its lower edge; a brow band; below it two cheek plates a little forward, and between all of them the dark opening:
    # a slit that runs round the face and a stem that widens downwards. The lid is one calm surface inside a bevelled, lit rim. Tipped back a little for the camera above
    base, top, wide, narrow = (1.128, 1.668, .212, .182) if chief else (1.052, 1.520, .198, .166)
    tall = top - base; tilt = .16; y0, z0 = .012, base + .06; co, si = math.cos(tilt), math.sin(tilt)
    def tip(p): return (p[0], y0 + (p[1] - y0) * co + (p[2] - z0) * si, z0 + (p[2] - z0) * co - (p[1] - y0) * si)
    radius = lambda z: ramp(z, (base + .05, wide), (top - .03, narrow))
    def around(z, r, n=16): return [tip((r * math.sin(tau * q / n), y0 - r * math.cos(tau * q / n), z)) for q in range(n)]
    def face(a, z, n): r = radius(z) + n; return tip((r * math.sin(a), y0 - r * math.cos(a), z))          # a: round the helmet from the front; n: out of it
    first = len(s.F)
    rows = ((base + .012, wide * .84), (base - .006, wide * 1.075), (base + .010, wide * 1.085), (base + .050, wide), (base + tall * .5, radius(base + tall * .5)), (top - .040, narrow), (top - .030, narrow * 1.04), (top - .022, narrow * 1.03), (top - .008, narrow * .88),
            (top - .010, narrow * .80), (top - .004, narrow * .58), (top, narrow * .30))
    s.loft([around(z, r) for z, r in rows], [SHADE, BRIGHT, BRIGHT, GOLD, GOLD, BRIGHT, BRIGHT, BRIGHT, GOLD, GOLD, GOLD], hd)
    slit = base + tall * .50; half = .016; low = base + .030; SIDE = math.radians(80)
    stem = lambda z: ramp(z, (low, .040), (slit - half, .020)) / radius(z)          # half width of the stem as an angle: wider at the bottom
    def patch(z0_, z1_, a0, a1, n, colour, count=12):
        """A dark patch on the helmet between two angles that may change with the height."""
        rows_ = []
        for k in range(count + 1):
            t = k / count; a, b = a0(z0_) + (a1(z0_) - a0(z0_)) * t, a0(z1_) + (a1(z1_) - a0(z1_)) * t
            rows_.append([face(a, z0_, -.010), face(a, z0_, n), face(b, z1_, n), face(b, z1_, -.010)])
        ribbon(s, rows_, (colour,) * 4, hd)
    patch(slit - half, slit + half, lambda z: -SIDE, lambda z: SIDE, .005, SLIT, 12)
    patch(low, slit - half + .004, lambda z: -stem(z) - .05, lambda z: stem(z) + .05, .003, SLIT, 4)
    for m in (1, -1):                                   # the cheek plates: their inner edges are the edges of the stem
        rows_ = []
        for k in range(5):
            t = k / 4; a, b = stem(low) + (SIDE - stem(low)) * t, stem(slit - half) + (SIDE - stem(slit - half)) * t
            rows_.append([face(m * a, low, -.010), face(m * a, low, .014), face(m * a, low + .012, .022), face(m * b, slit - half - .006, .022), face(m * b, slit - half, .014), face(m * b, slit - half, -.010)])
        ribbon(s, rows_, (SHADE, BRIGHT, GOLD, BRIGHT, BRIGHT, SHADE), hd)
    plate(s, [(tau * q / 16, slit + half, slit + half + .052) for q in range(16)], lambda a, z, n: face(a, z, n + .016), GOLD, hd, .012, .010, BRIGHT, loop=True)          # brow band, all the way round
    for m in (1, -1):                                   # a rivet block on each side
        slab(s, [(-.020, slit - .040), (.020, slit - .040), (.020, slit + .026), (-.020, slit + .026)], lambda y, z, n, m=m: tip((m * (radius(z) + n), y0 + y + .02, z)), -.010, .016, SHADE, hd, .005)
    s.named["helmet"] = set(range(first, len(s.F)))

    if not chief:          # ---- the halo: a thin ten-sided ring standing on the back of the head
        zc = top - .045; yc = y0 + radius(zc) + .024
        hoop(s, lambda x, z, n: tip((x, yc + n, zc + z)), .250, .188, .019, GOLD, hd, edge=BRIGHT)

    # ---- what they carry. The places in the fist are those of the silver soldiers: the thumb looks ahead (-y) with the arms spread, the weapon points between thumb and fingers
    def carried(k, lean):
        m = 1 if k == "L" else -1; w = s.at(f"{k}_Hand"); o = (w[0] + m * .055, w[1], w[2]); d = unit((m * math.sin(lean), -math.cos(lean), 0)); side = (d[1], -d[0], 0); return (lambda u, v=0, t=0: add(o, add(mul(d, u), add(mul(side, v), (0, 0, t))))), s.only(f"{k}_Hand")
    def rod(at, w, rows, colour, n=6):
        """Round about the line of the weapon: rows of (how far ahead of the fist, radius)."""
        s.loft([[at(u, r * math.sin(tau * q / n), r * math.cos(tau * q / n)) for q in range(n)] for u, r in rows], colour, w)

    if who == "goldguard":
        at, w = carried("R", 1.0)
        rod(at, w, ((-.066, .016), (-.040, .019), (.064, .019)), RED)
        rod(at, w, ((-.108, .010), (-.096, .028), (-.072, .028), (-.062, .012)), GOLD, 8)          # pommel
        slab(s, [(-.096, .060), (.096, .060), (.096, .094), (-.096, .094)], lambda v, u, n: at(u, v, n), -.022, .022, GOLD, w, .009, BRIGHT)          # a straight guard
        s.loft([[at(u, q * r, t * thick) for q, t in ((1, 0), (.34, 1), (-.34, 1), (-1, 0), (-.34, -1), (.34, -1))] for u, r, thick in ((.090, .049, .016), (.300, .046, .015), (.425, .041, .013), (.500, .001, .001))], STEEL, w)
    if who == "goldspear":                              # as long as the silver spear; below the blade the open ring of a sun, a small lamp inside it
        at, w = carried("R", .30)
        rod(at, w, ((-.500, .019), (.938, .019)), WOOD)
        rod(at, w, ((-.520, .012), (-.512, .024), (-.470, .024), (-.462, .017)), GOLD)          # butt
        rod(at, w, ((.862, .017), (.872, .028), (.912, .028), (.926, .014)), GOLD, 8)
        ring = 1.006
        hoop(s, lambda v, u, n: at(ring + u, v, n), .090, .066, .013, GOLD, w, edge=BRIGHT)
        for a in (45, 90, 135, 225, 270, 315):          # short straight rays
            ax, ay = math.sin(math.radians(a)), math.cos(math.radians(a)); spot = lambda r, side, n: at(ring + ay * r - ax * side, ax * r + ay * side, n)
            cone(s, [spot(.085, -.017, 0), spot(.085, 0, .009), spot(.085, .017, 0), spot(.085, 0, -.009)], spot(.140 if a in (90, 270) else .126, 0, 0), GOLD, w)
        rod(at, w, ((.936, .009), (.964, .009), (.974, .027), (.983, .027)), GOLD)          # foot of the lamp, on the line of the haft
        rod(at, w, ((.982, .020), (.992, .028), (1.022, .028), (1.032, .020)), GLASS)          # six-sided glass, air between it and the ring
        rod(at, w, ((1.031, .027), (1.040, .027), (1.050, .009), (1.076, .009)), GOLD)          # its cap
        rod(at, w, ((1.076, .016), (1.092, .026), (1.108, .018)), GOLD)          # socket of the blade
        s.loft([[at(u, q * r, t * .015 * k) for q, t in ((1, 0), (.25, 1), (-.25, 1), (-1, 0), (-.25, -1), (.25, -1))] for u, r, k in ((1.090, .022, 1), (1.140, .076, 1), (1.195, .064, 1), (1.320, .002, .15))], STEEL, w)
        # a short pennant hangs along the haft below the ring; its end is cut straight, a little slanted
        s.loft([[at(u + slant, v - half, -.004), at(u - slant, v + half, -.004), at(u - slant, v + half, .004), at(u + slant, v - half, .004)] for u, v, half, slant in ((.892, .024, .028, 0), (.832, .068, .042, 0), (.725, .086, .046, 0), (.620, .118, .048, 0), (.515, .114, .048, .022))], IVORY, w)
    if chief:
        at, w = carried("R", 1.0)
        rod(at, w, ((-.105, .019), (.455, .019)), WOOD)
        rod(at, w, ((-.140, .012), (-.128, .034), (-.100, .034), (-.090, .016)), GOLD, 8)
        rod(at, w, ((.300, .020), (.308, .028), (.332, .028), (.340, .020)), GOLD, 8)
        rod(at, w, ((.415, .024), (.428, .046), (.585, .046), (.598, .024)), SHADE, 8)
        for q in range(7):                               # seven flanges, slanted and bevelled
            a = tau * (q + .5) / 7; radial = (math.sin(a), math.cos(a))
            def flange(u, r, n, radial=radial): return at(u, radial[0] * r + radial[1] * n, radial[1] * r - radial[0] * n)
            slab(s, [(.420, .034), (.458, .100), (.512, .154), (.556, .154), (.588, .098), (.602, .034)], flange, -.013, .013, GOLD, w, .009, BRIGHT)
        rod(at, w, ((.586, .044), (.598, .040), (.620, .003)), BRIGHT, 8)
    if who == "goldguard": tower(s)
    if chief: standard(s, top); cape(s, lift)
    s.rough = set(range(len(s.F))); return s

def tower(s):
    """The tower shield: its middle where the round shield of the silver ones has its middle, on the same forearm and as far off it, and upright in the guard and block stances.
    Cut corners, a raised rim, a sun with eight straight rays; the back is plain, with a grip."""
    e, w = s.at("L_LowerArm"), s.at("L_Hand"); mid = ((e[0] + w[0]) / 2 + .04, e[1], e[2]); only = s.only("L_LowerArm")
    t = math.radians(25); out = (0, math.cos(t), math.sin(t)); tall = unit(sub(UPRIGHT, mul(out, dot(UPRIGHT, out)))); across = cross(tall, out)
    wide, high, (cx, cy) = SHIELD["wide"], SHIELD["high"], SHIELD["cut"]
    bend = lambda x: -.030 * (x / wide) ** 2                             # the two halves lean back a little from the middle line
    def place(x, y, n): return add(mid, add(mul(across, x), add(mul(tall, y), mul(out, .098 + n + bend(x)))))
    outline = [(0, high), (wide - cx, high), (wide, high - cy), (wide, -high + cy), (wide - cx, -high), (0, -high), (-wide + cx, -high), (-wide, -high + cy), (-wide, high - cy), (-wide + cx, high)]
    def inner(d): return [(x * (1 - d / wide), y * (1 - d / high)) for x, y in outline]
    rings = [(inner(.012), -.012), (outline, -.002), (outline, .036), (inner(.008), .048), (inner(.030), .048), (inner(.040), .038)]          # the field lies well out: the shoulder plate behind it stays hidden
    rows = [[s.corner(place(x, y, n), {"L_LowerArm": 1}) for x, y in ring] for ring, n in rings]; count = len(outline)
    for i, colour in enumerate((GOLD, GOLD, BRIGHT, BRIGHT, GOLD)):
        for q in range(count): s.face([rows[i][q], rows[i][(q + 1) % count], rows[i + 1][(q + 1) % count], rows[i + 1][q]], colour)
    right, left = [0, 1, 2, 3, 4, 5], [5, 6, 7, 8, 9, 0]
    for half in (right, left): s.face([rows[-1][q] for q in half], SHADE); s.face([rows[0][q] for q in half[::-1]], SHADE)
    # the sun, a little above the middle
    zc = .065; flat, place = place, lambda x, y, n: flat(x, y, n + .014)          # it lies on the face
    slab(s, disc(.084, 10, at=(0, zc)), place, .018, .048, BRIGHT, only, .010, GOLD)
    s.loft([[place(x, y, n) for x, y in disc(r, 8, at=(0, zc))] for r, n in ((.056, .042), (.051, .058), (.016, .076))], [BRIGHT, BRIGHT], only)
    for k in range(8):
        a = tau * k / 8; ax, ay = math.sin(a), math.cos(a); reach = .166 if k % 2 else .178 if k % 4 else .220          # no cross: the slanted rays are nearly as long as the others, above and below alike
        spot = lambda r, side, n: place(ax * r - ay * side, zc + ay * r + ax * side, n)
        cone(s, [spot(.080, -.026, .022), spot(.080, 0, .042), spot(.080, .026, .022), spot(.080, 0, .016)], spot(reach, 0, .028), BRIGHT, only)
    # the grip behind
    s.pipe([(flat(x, y, n), .011, .011) for x, y, n in ((-.070, .095, -.006), (-.070, .075, -.034), (-.070, -.075, -.034), (-.070, -.095, -.006))], STEEL, only, n=5, up=out)

def standard(s, top):
    """The captain's sun: a disc with rays on a pole that is fixed to his back, behind the helmet. It all hangs on the upper chest, so it never leaves the pole."""
    w = s.only("C_UpperChest"); zc = top - .005
    def face(x, z, n): return (x, .288 - n, zc + z)          # n: ahead
    s.pipe([((0, y, z), r, r) for y, z, r in ((.262, .640, .030), (.270, .900, .030), (.292, zc - .185, .030))], GOLD, w, n=6, up=(1, 0, 0))
    for y, z in ((.262, .655), (.270, .905)):
        s.pipe([((0, y, z + d), r, r) for d, r in ((-.034, .030), (-.026, .046), (.026, .046), (.034, .030))], BRIGHT, w, n=6, up=(1, 0, 0))
    s.pipe([((0, .262, .93), .020, .020), ((0, .15, .93), .020, .020)], SHADE, w, n=4)          # the bracket to the backplate
    slab(s, disc(.170, 12), face, -.020, .016, GOLD, w, .008)
    hoop(s, face, .208, .162, .028, GOLD, w, n=12, edge=BRIGHT)
    back = lambda x, z, n: (x, .288 + n, zc + z)
    slab(s, disc(.120, 12), back, .000, .036, GOLD, w, .010, BRIGHT)
    for k in range(16):
        a = tau * k / 16; ax, ay = math.sin(a), math.cos(a); reach = .415 if k % 4 == 0 else .360 if k % 2 == 0 else .300; half = .034 if k % 2 == 0 else .028
        spot = lambda r, side, n: face(ax * r - ay * side, ay * r + ax * side, n)
        cone(s, [spot(.196, -half, 0), spot(.196, 0, .016), spot(.196, half, 0), spot(.196, 0, -.016)], spot(reach, 0, 0), GOLD if k % 2 else BRIGHT, w)

def cape(s, lift):
    """The captain's long ivory cape: straight sides, straight hem. Above the belt it goes with the trunk, below it the legs take it along, like the cloth strips."""
    cloth = s.cloth(.5, shin=.35)
    def weight(p):
        t = min(1, max(0, (p[2] - .62) / .16)); out = {b: v * (1 - t) for b, v in cloth(p).items()}
        for b, v in s.trunk(p).items(): out[b] = out.get(b, 0) + v * t
        return out
    heights = (1.070, 1.035, .900, .740, .520, .170)
    def at(z): return (.190 if z > 1.05 else ramp(z, (.170, .368), (1.035, .276)), ramp(z, (.170, .292), (1.035, .200), (1.070, .160)), z + lift(z) * (z > .8))
    rows = []
    for z in heights:
        wide, y, h = at(z); outer = [(wide * u, y - (.026 if abs(u) == 1 else 0), h) for u in (-1, -.5, 0, .5, 1)]
        rows.append(outer + [(x, v - .018, h_) for x, v, h_ in outer[::-1]])
    cloth_loft(s, rows, IVORY, weight)
    # three straight pleats from the shoulders to the hem; the steep side throws a line, which wide soft folds would not in the game's smooth shading
    for u in (-.50, .02, .54):
        pleat = []
        for z in heights[1:]:
            wide, y, h = at(z); high = ramp(z, (.170, .052), (1.035, .012))
            pleat.append([(wide * u - wide * .15, y - .004, h), (wide * u, y + high, h), (wide * u + wide * .012, y - .010, h)])
        s.loft(pleat, IVORY, weight)

# ---------------------------------------------------------------- what make_unquiet.py needs to know of them
MAKE = dict(goldguard=golden, goldspear=lambda j: golden(j, "goldspear"), goldcaptain=lambda j: golden(j, "goldcaptain"))
# gold plate, its light and its shade, crimson, steel; the black of the slit (5, and 6 is dark too, so that nothing of theirs can ever burn cold); ivory, wood; 9: the warm lamp
PALETTE = ["d9ae55", "f3d68a", "9c7433", "8a2f33", "d8d2c4", "0b0b12", "0b0b12", "efe6d0", "6a4630", "ffd27a"] + ["d9ae55"] * 6
P.MAKE.update(MAKE); P.PALETTE.update({k: PALETTE for k in GOLDEN}); P.TALL.update(dict.fromkeys(GOLDEN, P.TALL["soldier"])); P.grow_up(GOLDEN)
# the guard stands as the silver shield bearer does since his newer guard (his shield upright, his sword behind it); the other two as the silver spearman and captain
P.STANCE["goldguard"] = dict(lead=(.60, -.02, .12), leadElbow=(-.1, -.6, -1), rear=(-.02, -.06, .56), rearElbow=(-1, -.1, .7), pelvis=6, chest=12, turn=42, twist=34)
P.STANCE["goldspear"] = P.STANCE["spearman"]; P.STANCE["goldcaptain"] = P.STANCE["captain"]
