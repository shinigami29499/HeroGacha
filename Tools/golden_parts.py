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
    b = min(deep, outer - inner) * .28
    section = ((outer, -deep + b), (outer, deep - b), (outer - b, deep), (inner + b, deep), (inner, deep - b), (inner, -deep + b), (inner + b, -deep), (outer - b, -deep))
    rows = [[s.corner(p, weight(p)) for p in (place(r * math.sin(tau * (q + turn) / n), r * math.cos(tau * (q + turn) / n), d) for r, d in section)] for q in range(n)]
    for q in range(n):
        a, c = rows[q], rows[(q + 1) % n]
        for k in range(len(section)): s.face([a[k], c[k], c[(k + 1) % len(section)], a[(k + 1) % len(section)]], colour if edge is None or k % 2 else edge)

def disc(r, n=10, turn=.5, at=(0, 0)): return [(at[0] + r * math.sin(tau * (q + turn) / n), at[1] + r * math.cos(tau * (q + turn) / n)) for q in range(n)]

# ---------------------------------------------------------------- one body and armour, three outfits
def golden(j, who="goldguard"):
    """who: goldguard (tower shield and short sword), goldspear (spear with a small lamp in its sun ring), goldcaptain (a tenth taller, cape, sunburst on his back, mace)."""
    s = Shape(j); chief = who == "goldcaptain"; hd = s.only("C_Head"); up = (0, 1, 0)
    # the captain is taller in the mesh, not by a scale: nothing below the belt moves, breast and shoulders grow upwards, the helmet sits higher and is taller
    lift = (lambda z: ramp(z, (.752, 0), (.90, .036), (1.07, .088))) if chief else (lambda z: 0.0)
    broad = 1.06 if chief else 1.0

    def body(rows, colour, weight=None, n=12, square=.62): return s.body([(z + lift(z), w * (broad if z > .8 else 1), d, y) for z, w, d, y in rows], colour, weight, n=n, square=square)
    # ---- trousers, breastplate, collar, belt
    body([(.565, .092, .076, .0), (.655, .126, .098, .0), (.750, .128, .098, .0)], RED)
    body([(.740, .156, .112, .0), (.752, .172, .124, .0), (.865, .204, .140, -.004), (.975, .234, .150, -.004), (1.020, .230, .144, .0), (1.052, .190, .122, .006), (1.070, .128, .092, .012)], [SHADE, GOLD, GOLD, GOLD, BRIGHT, SHADE])
    body([(1.040, .128, .112, .006), (1.058, .146, .128, .006), (1.096, .136, .118, .008), (1.110, .108, .094, .010)], [SHADE, GOLD, BRIGHT])
    def front(z): return ramp(z, (.752, -.124), (.865, -.144), (.975, -.154), (1.020, -.144), (1.052, -.116), (1.070, -.080))          # the surface of the breastplate ahead
    def bib(z, wide, out, low=0.0): return [(-wide, front(z) - out + .012, z + lift(z) + low), (-wide * .5, front(z) - out, z + lift(z)), (wide * .5, front(z) - out, z + lift(z)), (wide, front(z) - out + .012, z + lift(z) + low)]
    def band(rows, colour, weight, thick=.008):
        """A straight piece of cloth or plate from rows of points across; behind them lies the same row again, so that it is closed."""
        cloth_loft(s, [r + [(x, y + thick, z) for x, y, z in r[::-1]] for r in rows], colour, weight)
    band([bib(.748, .092, .012), bib(.865, .106, .012), bib(.975, .112, .012), bib(1.030, .092, .014)], IVORY, s.trunk)          # the tabard on the breast
    band([bib(.968, .074, .028), bib(1.020, .112, .030), bib(1.058, .100, .012)], [BRIGHT, GOLD], s.trunk, .016)                 # collar plate, straight below
    # the hanging tabard, in front and behind: straight sides, straight hem
    skirt = s.cloth(.45)
    for side, hem, wide in ((-1, .360, .100), (1, .345, .096)):
        rows = []
        for z, y, w in ((.730, .128, .88), (.640, .165, .95), (.520, .178, 1.0), (hem, .186, 1.04)):
            rows.append([(-wide * w, side * (y - .014), z), (-wide * w * .45, side * y, z), (wide * w * .45, side * y, z), (wide * w, side * (y - .014), z)])
        band(rows if side < 0 else [r[::-1] for r in rows], IVORY, skirt, -side * .008)
    body([(.712, .156, .130, .0), (.718, .170, .144, .0), (.750, .170, .142, .0), (.756, .156, .128, .0)], RED, s.trunk, n=12, square=.62)          # belt
    def waist(x, z, n): return (x, -.146 - n, z)
    slab(s, [(-.028, .710), (.028, .710), (.028, .760), (-.028, .760)], waist, -.002, .016, STEEL, s.trunk, .006)          # buckle
    slab(s, [(-.015, .722), (.015, .722), (.015, .748), (-.015, .748)], waist, .010, .020, RED, s.trunk, .004)
    def strap(x, z, n): return (x, -ramp(z, (.60, .192), (.71, .152)) - n, z)
    slab(s, [(.028, .712), (.060, .712), (.064, .602), (.032, .602)], strap, -.004, .012, RED, skirt, .004)          # its end hangs straight
    # ---- two tasset plates on each hip, one below the other
    for m in (1, -1):
        for high, low, w, d in ((.722, .622, .196, .146), (.636, .528, .222, .164)):
            def spot(a, r, z):
                si, co = math.sin(math.radians(a)), math.cos(math.radians(a)); return (m * math.copysign(abs(si) ** .62, si) * (w + r), -math.copysign(abs(co) ** .62, co) * (d + r), z)
            angles = (38, 60, 90, 120, 145); over_leg = s.cloth(.72)          # they follow the thigh more than the cloth does, or the trousers show through in a deep stance
            s.loft([[spot(a, r, z) for r, z in ((.000, high), (.016, high - .012), (.028, low + .014), (.026, low), (.008, low), (-.020, high - .010))] for a in angles], GOLD, over_leg)
            s.pipe([(spot(a, .030, low + .006), .009, .009) for a in angles], BRIGHT, over_leg, n=4)          # the lit lower edge
    # ---- legs and arms
    for k, m in (("L", 1), ("R", -1)):
        h, n, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = lambda p, dx=0, dz=0, dy=0: (p[0] + m * dx, p[1] + dy, p[2] + dz)
        s.pipe([(x(h, .020, .0), .072, .076), (x(h, .030, -.12), .076, .080), (x(n, .036, .06), .076, .080), (x(n, .036, -.02), .062, .068)], RED, s.leg(k), n=8, up=up)
        s.pipe([(x(n, .036, -.050), .070, .076), (x(n, .036, -.060), .090, .096), (x(n, .036, -.130), .094, .102), (x(f, .032, .062), .078, .086), (x(f, .030, .044), .098, .104), (x(f, .028, .000), .094, .100)], [BRIGHT, GOLD, GOLD, SHADE, GOLD], s.leg(k), n=8, square=.7, up=up)          # greave
        c = x(n, .036, .004, -.064)                        # knee: a faceted plate
        s.loft([[(c[0] + a * math.sin(tau * (q + .5) / 6), c[1] + y, c[2] + a * 1.05 * math.cos(tau * (q + .5) / 6)) for q in range(6)] for y, a in ((.034, .072), (.000, .086), (-.030, .070), (-.048, .040))], [SHADE, GOLD, BRIGHT], s.only(f"{k}_LowerLeg"))
        s.foot(k, .100, .215, .112, GOLD)
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand")); limb = s.arm(k); hand = s.only(f"{k}_Hand")
        def arm(p, limb=limb, k=k):
            """As the arm carries it, but the hand never alone: what has only the hand's bone is let go with the weapon when he is beaten."""
            out = dict(limb(p)); most = out.get(f"{k}_Hand", 0); total = sum(out.values())
            if most > .55 * total: out[f"{k}_LowerArm"] = out.get(f"{k}_LowerArm", 0) + most - .55 * total; out[f"{k}_Hand"] = .55 * total
            return out
        half = lambda p, k=k: {f"{k}_Shoulder": .8, f"{k}_UpperArm": .2}
        s.pipe([(x(a, .01), .070, .072), (x(a, .10), .072, .074), (x(e, -.02), .062, .062), (x(e, .03), .060, .060)], RED, limb, n=8)
        s.ball(x(e, .002), .080, GOLD, limb, n=8, m=4)
        s.pipe([(x(e, .040), .064, .064), (x(e, .048), .084, .084), (x(e, .085), .090, .090), (x(e, .092), .080, .080), (x(w, -.042), .098, .098), (x(w, -.010), .100, .100), (x(w, -.006), .064, .064)], [BRIGHT, GOLD, SHADE, GOLD, BRIGHT, SHADE], arm, n=8, square=.72)          # vambrace
        s.pipe([(x(w, -.012), .052, .052), (x(w, .025), .078, .070), (x(w, .068), .080, .072), (x(w, .104), .058, .056)], RED, hand, n=8, square=.8)          # glove
        # two stacked bevelled plates over the shoulder, lower at the outer end, and a round stud in front
        big = 1.08 if chief else 1.0; z = .056 if chief else 0.0
        for x0, x1, inner, outer, deep, tall in ((.180, .400, .972, .928, .150, .090), (.150, .335, 1.060, 1.022, .130, .090)):
            x1, deep, tall = x0 + (x1 - x0) * big, deep * big, tall * big
            def ring(inset, over, deeper, drop=0.0): return [(m * x0, -deep * deeper, inner + over + z), (m * (x0 + (x1 - x0) * .5), -deep * deeper * 1.04, (inner + outer) / 2 + over + z + .012), (m * (x1 - inset), -deep * deeper, outer + over + z - drop),
                                                             (m * (x1 - inset), deep * deeper, outer + over + z - drop), (m * (x0 + (x1 - x0) * .5), deep * deeper * 1.04, (inner + outer) / 2 + over + z + .012), (m * x0, deep * deeper, inner + over + z)]
            s.loft([ring(.012, .000, .94), ring(.000, .006, 1.0), ring(.000, .022, 1.0), ring(.004, tall * .55, .95), ring(.040, tall * .88, .74), ring(.084, tall, .40)], [SHADE, BRIGHT, GOLD, GOLD, BRIGHT], half)
        ahead = lambda u, v, n, m=m, z=z, big=big: (m * (.240 + u), -.160 * big - n, .984 + v + z)
        slab(s, disc(.036, 10), ahead, -.010, .016, BRIGHT, half, .007)
        slab(s, disc(.019, 8), ahead, .012, .022, GOLD, half, .004)

    # ---- helmet: a slightly tapered cylinder with a flat lid, a flat face plate, one dark opening shaped like a T; tipped back a little for the camera above
    base, top, wide, narrow = (1.128, 1.668, .214, .180) if chief else (1.052, 1.518, .200, .164)
    tall = top - base; tilt = .16; y0, z0 = .012, base + .06; co, si = math.cos(tilt), math.sin(tilt)
    def tip(p): return (p[0], y0 + (p[1] - y0) * co + (p[2] - z0) * si, z0 + (p[2] - z0) * co - (p[1] - y0) * si)
    radius = lambda z: ramp(z, (base + .03, wide), (top - .02, narrow))
    FLAT = .86                                                            # how far ahead the flat front of the cylinder lies, against its radius
    def around(z, r, n=16): return [tip((r * math.sin(tau * q / n), y0 + max(-r * math.cos(tau * q / n), -r * FLAT), z)) for q in range(n)]
    rows = ((base, wide * .86), (base - .004, wide * 1.02), (base + .020, wide * 1.04), (base + .028, wide), (base + tall * .5, radius(base + tall * .5)), (top - .030, narrow), (top - .024, narrow * 1.03), (top - .008, narrow * 1.02), (top, narrow * .93), (top + .001, narrow * .55))
    s.loft([around(z, r) for z, r in rows], [SHADE, BRIGHT, BRIGHT, GOLD, GOLD, BRIGHT, BRIGHT, BRIGHT, GOLD], hd)
    slit = base + tall * .50                                              # middle of the bar of the T
    def face(x, z, n): return tip((x, y0 - radius(z) * FLAT - n, z))
    half, high = wide * .70, base + tall * .66
    slab(s, [(-half * .90, base + .006), (half * .90, base + .006), (half, base + .030), (half * .93, high), (-half * .93, high), (-half, base + .030)], face, -.030, .020, GOLD, hd, .013, BRIGHT)
    bar, stem, a, b, c = wide * .52, wide * .088, slit + .017, slit - .017, base + .056          # the T: half length of the bar, half width of the stem; its heights
    outline = [(-bar, a), (bar, a), (bar, b), (stem, b), (stem, c), (-stem, c), (-stem, b), (-bar, b)]
    n = len(outline); back = [s.corner(face(x, z, .016), {"C_Head": 1}) for x, z in outline]; fore = [s.corner(face(x, z, .027), {"C_Head": 1}) for x, z in outline]
    for q in range(n): s.face([back[q], back[(q + 1) % n], fore[(q + 1) % n], fore[q]], SLIT)
    for part in ((0, 1, 2, 3, 6, 7), (6, 3, 4, 5)):          # the bar and the stem
        s.face([fore[k] for k in part], SLIT); s.face([back[k] for k in part[::-1]], SLIT)
    for m in (1, -1):                                   # a rivet block on each side of the lid's rim
        slab(s, [(-.020, slit - .045), (.020, slit - .045), (.020, slit + .045), (-.020, slit + .045)], lambda y, z, n, m=m: tip((m * (radius(z) + n), y0 + y + .02, z)), -.010, .012, SHADE, hd, .005)

    if not chief:          # ---- the halo: a thin ten-sided ring standing on the back of the head
        zc = top - .045; yc = y0 + radius(zc) + .020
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
        rod(at, w, ((.885, .017), (.895, .027), (.935, .027), (.948, .014)), GOLD, 8)
        ring = 1.016
        hoop(s, lambda v, u, n: at(ring + u, v, n), .074, .051, .012, GOLD, w, edge=BRIGHT)
        for a in (45, 90, 135, 225, 270, 315):          # short straight rays
            ax, ay = math.sin(math.radians(a)), math.cos(math.radians(a)); spot = lambda r, side, n: at(ring + ay * r - ax * side, ax * r + ay * side, n)
            cone(s, [spot(.070, -.015, 0), spot(.070, 0, .008), spot(.070, .015, 0), spot(.070, 0, -.008)], spot(.122 if a in (90, 270) else .110, 0, 0), GOLD, w)
        rod(at, w, ((.960, .008), (.978, .008), (.988, .025), (.996, .025)), GOLD)          # foot of the lamp, on the line of the haft
        rod(at, w, ((.995, .019), (1.004, .025), (1.028, .025), (1.037, .019)), GLASS)          # six-sided glass, air between it and the ring
        rod(at, w, ((1.036, .025), (1.044, .025), (1.054, .008), (1.072, .008)), GOLD)          # its cap
        rod(at, w, ((1.078, .014), (1.090, .024), (1.112, .017)), GOLD)          # socket of the blade
        s.loft([[at(u, q * r, t * .013 * k) for q, t in ((1, 0), (.25, 1), (-.25, 1), (-1, 0), (-.25, -1), (.25, -1))] for u, r, k in ((1.108, .018, 1), (1.155, .060, 1), (1.205, .050, 1), (1.320, .002, .15))], STEEL, w)
        # a short pennant hangs along the haft below the ring; its end is cut straight, a little slanted
        s.loft([[at(u + slant, v - half, -.004), at(u - slant, v + half, -.004), at(u - slant, v + half, .004), at(u + slant, v - half, .004)] for u, v, half, slant in ((.915, .024, .028, 0), (.850, .068, .042, 0), (.740, .086, .046, 0), (.630, .118, .048, 0), (.520, .114, .048, .022))], IVORY, w)
    if chief:
        at, w = carried("R", 1.0)
        rod(at, w, ((-.105, .019), (.455, .019)), WOOD)
        rod(at, w, ((-.140, .012), (-.128, .034), (-.100, .034), (-.090, .016)), GOLD, 8)
        rod(at, w, ((.300, .020), (.308, .028), (.332, .028), (.340, .020)), GOLD, 8)
        rod(at, w, ((.415, .024), (.428, .046), (.585, .046), (.598, .024)), SHADE, 8)
        for q in range(6):                               # six flanges, each with a square step
            a = tau * (q + .5) / 6; radial = (math.sin(a), math.cos(a))
            def flange(u, r, n, radial=radial): return at(u, radial[0] * r + radial[1] * n, radial[1] * r - radial[0] * n)
            slab(s, [(.428, .034), (.448, .108), (.590, .108), (.602, .034)], flange, -.014, .014, GOLD, w, .006, BRIGHT)
            slab(s, [(.474, .100), (.482, .152), (.556, .152), (.564, .100)], flange, -.011, .011, GOLD, w, .005, BRIGHT)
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
    rings = [(inner(.012), -.012), (outline, -.002), (outline, .022), (inner(.008), .034), (inner(.030), .034), (inner(.040), .024)]          # the field lies well out: the shoulder plate behind it stays hidden
    rows = [[s.corner(place(x, y, n), {"L_LowerArm": 1}) for x, y in ring] for ring, n in rings]; count = len(outline)
    for i, colour in enumerate((GOLD, GOLD, BRIGHT, BRIGHT, GOLD)):
        for q in range(count): s.face([rows[i][q], rows[i][(q + 1) % count], rows[i + 1][(q + 1) % count], rows[i + 1][q]], colour)
    right, left = [0, 1, 2, 3, 4, 5], [5, 6, 7, 8, 9, 0]
    for half in (right, left): s.face([rows[-1][q] for q in half], SHADE); s.face([rows[0][q] for q in half[::-1]], SHADE)
    # the sun, a little above the middle
    zc = .065
    slab(s, disc(.084, 10, at=(0, zc)), place, .018, .048, BRIGHT, only, .010, GOLD)
    s.loft([[place(x, y, n) for x, y in disc(r, 8, at=(0, zc))] for r, n in ((.056, .042), (.051, .058), (.016, .076))], [BRIGHT, BRIGHT], only)
    for k in range(8):
        a = tau * k / 8; ax, ay = math.sin(a), math.cos(a); reach = .166 if k % 2 else .178 if k % 4 else .220          # no cross: the slanted rays are nearly as long as the others, above and below alike
        spot = lambda r, side, n: place(ax * r - ay * side, zc + ay * r + ax * side, n)
        cone(s, [spot(.080, -.026, .022), spot(.080, 0, .042), spot(.080, .026, .022), spot(.080, 0, .016)], spot(reach, 0, .028), BRIGHT, only)
    # the grip behind
    s.pipe([(place(x, y, n), .011, .011) for x, y, n in ((-.070, .095, -.006), (-.070, .075, -.034), (-.070, -.075, -.034), (-.070, -.095, -.006))], STEEL, only, n=5, up=out)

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
    rows = []
    for z, wide, y, fold in ((1.070, .170, .142, .000), (1.035, .258, .170, .004), (.900, .278, .180, .010), (.740, .286, .196, .018), (.520, .304, .228, .026), (.330, .318, .250, .030), (.170, .330, .262, .034)):
        across = [(-1, -.030), (-.66, .0), (-.33, -1), (0, .0), (.33, -1), (.66, .0), (1, -.030)]
        outer = [(wide * u, y + (fold * (1 if o else -1) if -1 < u < 1 else -.026), z + lift(z) * (z > .8)) for u, o in ((-1, 0), (-.66, 1), (-.33, 0), (0, 1), (.33, 0), (.66, 1), (1, 0))]
        rows.append(outer + [(x, v - .018, h) for x, v, h in outer[::-1]])
    cloth_loft(s, rows, IVORY, weight)

# ---------------------------------------------------------------- what make_unquiet.py needs to know of them
MAKE = dict(goldguard=golden, goldspear=lambda j: golden(j, "goldspear"), goldcaptain=lambda j: golden(j, "goldcaptain"))
# gold plate, its light and its shade, crimson, steel; the black of the slit (5, and 6 is dark too, so that nothing of theirs can ever burn cold); ivory, wood; 9: the warm lamp
PALETTE = ["d9ae55", "f3d68a", "9c7433", "8a2f33", "d8d2c4", "0b0b12", "0b0b12", "efe6d0", "6a4630", "ffd27a"] + ["d9ae55"] * 6
P.MAKE.update(MAKE); P.PALETTE.update({k: PALETTE for k in GOLDEN}); P.TALL.update(dict.fromkeys(GOLDEN, P.TALL["soldier"]))
# the guard stands as the silver shield bearer does since his newer guard (his shield upright, his sword behind it); the other two as the silver spearman and captain
P.STANCE["goldguard"] = dict(lead=(.60, -.02, .12), leadElbow=(-.1, -.6, -1), rear=(-.02, -.06, .56), rearElbow=(-1, -.1, .7), pelvis=6, chest=12, turn=42, twist=34)
P.STANCE["goldspear"] = P.STANCE["spearman"]; P.STANCE["goldcaptain"] = P.STANCE["captain"]
