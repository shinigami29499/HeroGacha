"""The captain of the silver kingdom, a mini boss (Design/CAPTAIN-AND-DEMON.md, sheet Design/enemies/captain-sheet.png): "highcaptain". One of him in a fight; not the Silver
Captain of the squad. Plain Python in the way of unquiet_parts.py, whose Shape it builds on.
Drawn straight in the second build of the heroes (FORM 2), no tall(): a grown man without a helmet. Known by his outline: one great left shoulder, a long blue cape on the left
only, a halberd with a crescent blade, taller than he is. The crest is the round moon above one wavy line. No cross, no chevron: every hem is straight or round.
Hands and sides are those of this script; the file for the game is turned round (Shape.turned), so what is on R here (cape, great shoulder) is on his left there, and the
halberd in L_Hand here is in his right hand there. Importing this file registers the kind in unquiet_parts."""
import math
import unquiet_parts as P
from unquiet_parts import Shape, add, sub, mul, dot, cross, unit, lerp, ramp, curve

PLATE, LIT, SKIN, BLUE, HAIR, INK, SHADE, GOLD, LEATHER, DARK, BLUED, WOOD, STONE, WHITE = range(14)
PALETTE = ["a3afc4", "dbe3ef", "e3b595", "2f5aa8", "bcc2d4", "232536", "6c7791", "d9b45a", "6a4630", "2e3345", "1f3a70", "4a3a36", "4f9be0", "eef1f6", "a3afc4", "a3afc4"]
KIND = "highcaptain"
tau = math.tau

def build(j):
    s = Shape(j)
    # the second build: the same sum as in tall(), for a body that has nothing drawn yet
    s.size = P.SIZE2; new = {"C_Hips": s.rest["C_Hips"]}
    for b, p in P.PARENT.items(): new[b] = add(new[p], mul(sub(s.rest[b], s.rest[p]), P.SIZE2[p]))
    low = new["L_Foot"][2] - P.SIZE2["L_Foot"] * s.rest["L_Foot"][2]; s.fight = {b: (p[0], p[1], p[2] - low) for b, p in new.items()}
    hd = s.only("C_Head"); skirt = s.cloth(.45)

    def oval(z, w, d, y=0.0, n=16, square=.85, keel=0.0):
        out = []
        for q in range(n): a = tau * q / n; si, c = math.sin(a), math.cos(a); out.append((math.copysign(abs(si) ** square, si) * w, y - math.copysign(abs(c) ** square, c) * d - keel * max(0, c) ** 5, z))
        return out
    def ovals(rows, colour, weight, **k): return s.loft([oval(*r, **k) for r in rows], colour, weight)
    def tube(places, radii, colour, weight, n=10, up=(0, 0, 1), deep=None): return s.pipe([(p, r, r * (deep or 1)) for p, r in zip(places, radii)], colour, weight, n=n, up=up)
    def plate(outline, place, low_, high, colour, weight, edge=None, bevel=.006):
        mx, my = sum(x for x, _ in outline) / len(outline), sum(y for _, y in outline) / len(outline)
        inner = [(x - bevel * (x - mx) / (math.hypot(x - mx, y - my) or 1), y - bevel * (y - my) / (math.hypot(x - mx, y - my) or 1)) for x, y in outline]
        s.loft([[place(x, y, n) for x, y in ring] for ring, n in ((outline, low_), (outline, high - bevel), (inner, high))], [colour, colour if edge is None else edge], weight)

    # ---------------------------------------------------------------- legs: dark hose, plate thighs, knee cups, greaves, boots
    for k, m in (("L", 1), ("R", -1)):
        h, n_, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); leg = s.leg(k); x = lambda p, dx=0, z=None, y=0.0: (p[0] + m * dx, p[1] + y, p[2] if z is None else z)
        s.pipe([(x(h, .012, .815), .068, .072), (x(h, .016, .66), .064, .068), (x(n_, .020, .46), .050, .054), (x(n_, .022, .38), .052, .056), (x(f, .022, .13), .042, .046)], DARK, leg, n=12, up=(0, 1, 0))
        s.pipe([(x(h, .020, .70), .066, .072), (x(h, .022, .66), .078, .082), (x(n_, .024, .52), .062, .066), (x(n_, .022, .49), .052, .056)], [PLATE, PLATE, SHADE], leg, n=12, square=.8, up=(0, 1, 0))          # thigh plate
        s.pipe([(x(n_, .022, .405), .058, .062), (x(n_, .022, .385), .068, .072), (x(f, .025, .25), .066, .072), (x(f, .024, .13), .052, .058), (x(f, .022, .10), .058, .064)], [GOLD, PLATE, PLATE, SHADE], leg, n=12, square=.75, up=(0, 1, 0))          # greave
        c = x(n_, .022, .44, -.056)
        for big, deep, colour in ((1.14, .012, GOLD), (.98, .006, PLATE)):          # knee cup on a gold rim
            s.loft([[(c[0] + a * big * math.sin(tau * q / 10), c[1] + y + deep, c[2] + a * big * 1.15 * math.cos(tau * q / 10)) for q in range(10)] for y, a in ((.026, .046), (.0, .054), (-.010, .040), (-.016, .014))], colour, leg)
        s.foot(k, .068, .175, .105, SHADE)
        s.pipe([((f[0], f[1] - .02, .085), .070, .046), ((f[0], f[1] - .08, .072), .066, .034)], PLATE, s.only(f"{k}_Foot"), n=10, square=.7)

    # ---------------------------------------------------------------- trunk
    ovals([(.750, .108, .086), (.815, .128, .098), (.895, .112, .086)], DARK, s.trunk)
    BREAST = ((.885, .122, .096, .000), (.905, .132, .104, .000), (.985, .142, .112, -.004), (1.070, .180, .128, -.006), (1.150, .196, .132, .000), (1.205, .176, .118, .006), (1.245, .118, .088, .012))
    s.loft([oval(z, w, d, y, 24, .80, keel=.014 if .95 < z < 1.2 else 0) for z, w, d, y in BREAST], [SHADE, PLATE, PLATE, PLATE, PLATE, SHADE], s.trunk)
    def surface(x, z, side=-1, out=0.0):
        w, d, y = (ramp(z, *((r[0], r[i]) for r in BREAST)) for i in (1, 2, 3)); si = min(1, abs(x) / w) ** (1 / .80); c = math.sqrt(max(0, 1 - si * si))
        return (x, y + side * (c ** .80 * d + out) - (.014 * c ** 5 if side < 0 and .95 < z < 1.2 else 0), z)
    for z in (.925, .965):          # two lames over the belly
        ovals([(z - .022, .140, .112), (z - .016, .150, .120), (z + .012, .140, .112), (z + .016, .128, .102)], [LIT, PLATE, SHADE], s.trunk, n=20, square=.80)
    ovals([(.848, .134, .106), (.854, .150, .120), (.896, .146, .116), (.902, .128, .102)], LEATHER, s.trunk, n=20)          # belt
    plate([(.034 * math.sin(tau * q / 10), .874 + .030 * math.cos(tau * q / 10)) for q in range(10)], lambda x, z, n: (x, -.120 - n, z), -.006, .012, GOLD, s.trunk)
    # the gorget: a high white collar with three dark slots in front
    ovals([(1.215, .128, .100, .010), (1.240, .104, .088, .008), (1.285, .078, .072, .006), (1.296, .068, .062, .006)], [LIT, LIT, SHADE], s.trunk, n=20, square=.90)
    for x in (-.022, 0, .022): s.strip([(x, -.090 + abs(x) * .2, 1.246), (x, -.078 + abs(x) * .2, 1.274)], [.0055, .0055], DARK, s.trunk, .003)

    # ---------------------------------------------------------------- the crest: a round moon above one wavy line
    def crest(spot, r, weight):
        """spot(x, y, n): x across, y up from the middle of the moon, n out of the surface."""
        ring = [(r * math.sin(tau * q / 18), r * math.cos(tau * q / 18)) for q in range(18)]
        s.loft([[spot(x * k, y * k, n) for x, y in ring] for k, n in ((1.0, -.006), (1.0, .006), (.86, .010), (.20, .011))], GOLD, weight)
        rows = []
        for i in range(25):
            x = r * 1.35 * (i / 12 - 1); y = -r * 1.62 + r * .26 * math.sin(tau * 1.5 * (i / 24)); w = r * .22 * (1 if 0 < i < 24 else .4)
            rows.append([spot(x, y - w, -.006), spot(x, y - w, .006), spot(x, y, .010), spot(x, y + w, .006), spot(x, y + w, -.006)])
        s.loft(rows, GOLD, weight)
    crest(lambda x, y, n: surface(x, 1.118 + y, -1, n + .002), .042, s.trunk)

    # ---------------------------------------------------------------- hanging: the blue waist cloth, plate tassets beside it
    for side, hem, wide in ((-1, .385, .062), (1, .420, .070)):
        rows, gold = [], []
        for z, y, w in ((.870, .116, .90), (.770, .140, 1.0), (.650, .150, 1.04), (.520, .156, 1.08), (hem + .022, .160, 1.10)):
            rows.append([(wide * w * u, side * (y - .010 * u * u), z) for u in (-1, -.5, 0, .5, 1)])
        closed = lambda r, t=.010: r + [(x, y - side * t, z) for x, y, z in r[::-1]]
        s.loft([closed(r) for r in rows], BLUE, skirt)
        a = rows[-1]; s.loft([closed(a, .012), closed([(x, y, hem) for x, y, _ in a], .012)], GOLD, skirt)
    for m in (1, -1):
        for a0, a1, top, bottom, out in ((34, 82, .852, .690, .0), (86, 138, .852, .715, -.004)):
            def at(a, z, n, m=m, out=out):
                t = (.852 - z) / .17; r = math.radians(a); w, d = .150 + .052 * t + out + n, .122 + .046 * t + out + n
                return (m * math.copysign(abs(math.sin(r)) ** .8, math.sin(r)) * w, -math.copysign(abs(math.cos(r)) ** .8, math.cos(r)) * d, z)
            mid = (top + bottom) / 2
            for z0, z1, colour in ((top, mid - .012, PLATE), (mid, bottom, PLATE), (bottom + .018, bottom - .004, GOLD)):
                extra = .008 if colour == GOLD else (.0 if z0 == top else .006)
                cols = [a0 + (a1 - a0) * i / 5 for i in range(6)]
                s.loft([[at(a, z0, extra) for a in cols] + [at(a, z0, extra - .014) for a in cols[::-1]], [at(a, z1, extra) for a in cols] + [at(a, z1, extra - .014) for a in cols[::-1]]], colour, skirt)

    # ---------------------------------------------------------------- arms
    for k, m in (("L", 1), ("R", -1)):
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand")); arm = s.arm(k); x = lambda p, dx=0: (p[0] + m * dx, p[1], p[2])
        tube([x(a, .0), x(a, .08), x(e, -.02), x(e, .03)], [.052, .050, .044, .044], DARK, arm)
        s.ball(x(e, .002), .058, PLATE, arm, n=10, m=6)
        s.pipe([(x(e, .028), .046, .046), (x(e, .034), .064, .064), (x(e, .10), .062, .062), (x(w, -.040), .050, .050), (x(w, -.030), .068, .068), (x(w, .004), .062, .062), (x(w, .008), .046, .046)],
               [GOLD, PLATE, PLATE, GOLD, PLATE, SHADE], arm, n=12, square=.85)
        s.pipe([(x(w, -.01), .036, .036), (x(w, .022), .056, .050), (x(w, .064), .060, .052), (x(w, .100), .042, .040)], DARK, s.only(f"{k}_Hand"), n=10, square=.75)
    def lame(m, cx, cz, rx, ry, rz, colours, weight, lean, rim=None):
        """A domed shoulder plate. rows: height in parts of rz, radius in parts; lean: how far the outer side hangs down."""
        rows = ((-.55, .86), (-.50, 1.02), (-.30, 1.04), (-.20, .99), (.25, .93), (.66, .72), (.93, .38), (1.0, .08))
        ca, sa = math.cos(lean), math.sin(lean)
        def p(u, r, q):
            dx, dy, dz = r * rx * math.sin(tau * q / 16), r * ry * math.cos(tau * q / 16), u * rz
            return (m * (cx + dx * ca + dz * sa), .014 + dy, cz - dx * sa + dz * ca)
        s.loft([[p(u, r, q) for q in range(16)] for u, r in rows], [colours[0], rim or colours[1], colours[0], colours[2], colours[2], colours[2], colours[2]], weight)
    def shoulder(k): return lambda p, k=k: {f"{k}_Shoulder": .65, f"{k}_UpperArm": .35}
    def upper(k): return lambda p, k=k: {f"{k}_Shoulder": .2, f"{k}_UpperArm": .8}
    # small shoulder (his right): two plates
    lame(1, .228, 1.168, .058, .084, .046, (SHADE, LIT, PLATE), upper("L"), .50)
    lame(1, .176, 1.215, .082, .100, .060, (SHADE, LIT, PLATE), shoulder("L"), .30)
    # the great one (his left): three plates and a standing crown plate with a gold rim
    lame(-1, .312, 1.135, .096, .130, .066, (SHADE, GOLD, PLATE), upper("R"), .52)
    lame(-1, .264, 1.192, .128, .156, .078, (SHADE, LIT, PLATE), shoulder("R"), .38)
    lame(-1, .212, 1.258, .156, .176, .106, (SHADE, GOLD, PLATE), shoulder("R"), .24, GOLD)
    for u, r, wide in ((.66, .74, .012),):          # a second gold band round the crown of the great plate
        ca, sa = math.cos(.24), math.sin(.24); P_ = lambda q, z, k: (-(.212 + k * .156 * math.sin(tau * q / 16) * ca + z * sa), .014 + k * .176 * math.cos(tau * q / 16), 1.258 - k * .156 * math.sin(tau * q / 16) * sa + z * ca)
        s.loft([[P_(q, .106 * u, r + .025) for q in range(16)], [P_(q, .106 * (u + .14), r - .060) for q in range(16)]], GOLD, shoulder("R"), caps=(False, False))
    # clasp with a blue stone on the great shoulder, gold on the other side
    for x, z, r, big in ((-.150, 1.228, .032, True), (.128, 1.205, .022, False)):
        for rr, out, colour in ((r, .030, GOLD), (r * .55, .040, STONE if big else GOLD)):
            y0 = -.150 if big else -.108
            s.loft([[(x + rr * k * math.sin(tau * q / 12), y0 - n + .030, z + rr * k * math.cos(tau * q / 12)) for q in range(12)] for k, n in ((1.0, .0), (1.0, out), (.55, out + .008))], colour, shoulder("R" if big else "L"))

    # ---------------------------------------------------------------- the cape, on his left only: from the great shoulder to the calf, straight hem
    low_cloth = s.cloth(.55, .5)
    def cape_w(p):
        if p[2] > 1.14: t = min(1, (p[2] - 1.14) / .10); return {"C_UpperChest": 1 - .4 * t, "R_Shoulder": .4 * t}
        if p[2] > .86: return s.trunk(p)
        return low_cloth(p)
    CAPE = ((1.262, -.045, -.215, .085), (1.200, -.030, -.250, .150), (1.080, -.012, -.255, .178), (.940, .000, -.245, .180), (.800, .004, -.262, .212), (.620, .006, -.282, .232), (.440, .006, -.298, .240), (.250, .004, -.312, .248), (.225, .004, -.314, .250))
    n = 9
    def cape_at(i, u, off=0.0):
        z, x0, x1, y = CAPE[i]; fold = .014 * math.sin(u * tau * 2.0) * min(1, (1.2 - z) / .4 if z < 1.2 else 0)
        return (x0 + (x1 - x0) * u, y + fold - .030 * u * u + off, z)
    ids = [[s.corner(p, cape_w(p)) for p in [cape_at(i, q / (n - 1), .012) for q in range(n)] + [cape_at(i, q / (n - 1), .0) for q in range(n)][::-1]] for i in range(len(CAPE))]
    for i, (a, b) in enumerate(zip(ids, ids[1:])):
        for q in range(2 * n):
            outer = q < n - 1; edge = q in (n - 1, 2 * n - 1)
            s.face([a[q], a[(q + 1) % (2 * n)], b[(q + 1) % (2 * n)], b[q]], GOLD if i == len(CAPE) - 2 or edge else BLUE if outer else BLUED)
    for row, way, colour in ((ids[0], -1, BLUE), (ids[-1], 1, GOLD)):
        for q in range(n - 1): s.face([row[q], row[q + 1], row[2 * n - 2 - q], row[2 * n - 1 - q]][::way], colour)
    def on_cape(x, y, k, z0=.640):
        z = z0 + y; i = next((i for i in range(len(CAPE) - 1) if CAPE[i + 1][0] <= z), len(CAPE) - 2); t = (CAPE[i][0] - z) / (CAPE[i][0] - CAPE[i + 1][0])
        _, x0, x1, _ = CAPE[i]; mid = -.140; u = (mid + x - x0) / (x1 - x0)
        a, b = cape_at(i, u, .012 + k), cape_at(i + 1, u, .012 + k); return (mid + x, lerp(a, b, t)[1], z)
    crest(on_cape, .046, low_cloth)

    # ---------------------------------------------------------------- the head
    s.pipe([((0, .024, 1.215), .050, .052), ((0, .012, 1.300), .046, .048), ((0, .006, 1.345), .048, .050)], SKIN, hd, n=14, up=(0, 1, 0))
    HEAD = ((1.292, .022, .022, -.062), (1.300, .040, .040, -.050), (1.322, .062, .068, -.028), (1.355, .078, .084, -.014), (1.395, .088, .092, -.006), (1.440, .092, .096, .000), (1.485, .088, .092, .004), (1.518, .070, .074, .006), (1.538, .040, .044, .008), (1.546, .008, .008, .008))
    N = 24
    s.loft([oval(z, w, d, y, N, .88) for z, w, d, y in HEAD], SKIN, hd)
    def skin_y(x, z):
        w, d, y = (ramp(z, *((r[0], r[i]) for r in HEAD)) for i in (1, 2, 3)); si = min(1, abs(x) / w) ** (1 / .88); c = math.sqrt(max(0, 1 - si * si)); return y - c ** .88 * d
    def mark(points, wide, colour, out=.002, thick=.0025):
        s.strip([(x, skin_y(x, z) - out, z) for x, z in points], wide, colour, hd, thick, side=(0, 0, 1))
    for m in (1, -1):
        mark([(m * .020, 1.404), (m * .034, 1.406), (m * .050, 1.405)], [.0030, .0075, .0035], WHITE, .0015)
        mark([(m * .031, 1.4045), (m * .0365, 1.4045), (m * .042, 1.4045)], [.0030, .0075, .0030], STONE, .0050)
        mark([(m * .017, 1.4095), (m * .034, 1.4150), (m * .055, 1.4135)], [.0030, .0038, .0022], INK, .0060)          # upper lid, straight and low
        mark([(m * .012, 1.423), (m * .034, 1.436), (m * .064, 1.438)], [.0052, .0062, .0026], SHADE, .0050, .004)          # brows drawn down to the middle: stern
        s.ball((m * .092, .006, 1.392), .024, SKIN, hd, n=8, m=5)          # ears
    # nose: a small wedge
    s.loft([[(-.009, skin_y(0, 1.405) + .004, 1.405), (.009, skin_y(0, 1.405) + .004, 1.405), (0, skin_y(0, 1.405) - .004, 1.405)],
            [(-.014, skin_y(0, 1.368) + .004, 1.368), (.014, skin_y(0, 1.368) + .004, 1.368), (0, skin_y(0, 1.368) - .018, 1.370)],
            [(-.008, skin_y(0, 1.361) + .004, 1.361), (.008, skin_y(0, 1.361) + .004, 1.361), (0, skin_y(0, 1.361) - .006, 1.362)]], SKIN, hd)
    mark([(-.020, 1.3365), (0, 1.339), (.020, 1.3365)], [.0022, .0030, .0022], INK, .004)
    # short beard: a shell round the jaw from ear to ear, under the mouth, and a moustache
    AZ = [math.radians(-104 + 208 * i / 20) for i in range(21)]
    def round_head(a, z, out):
        w, d, y = (ramp(z, *((r[0], r[i]) for r in HEAD)) for i in (1, 2, 3)); si, c = math.sin(a), math.cos(a)
        return (math.copysign(abs(si) ** .88, si) * (w + out), y - math.copysign(abs(c) ** .88, c) * (d + out), z)
    top = lambda a: ramp(abs(a), (0, 1.327), (.40, 1.330), (.75, 1.350), (1.15, 1.368), (1.55, 1.385), (1.82, 1.410))
    bottom = lambda a: ramp(abs(a), (0, 1.276), (.30, 1.281), (.60, 1.296), (.95, 1.310), (1.82, 1.362))
    def beard(a, t, out):
        z = bottom(a) + (top(a) - bottom(a)) * t; p = round_head(a, max(z, 1.300), out)
        return (p[0] * (.55 + .45 * min(1, max(0, (z - 1.250) / .065))), p[1] + max(0, 1.300 - z) * .12, z)
    rows = []
    for a in AZ: rows.append([beard(a, t, o) for t, o in ((0, .002), (.10, .012), (.55, .014), (.96, .008), (1.0, .0), (.5, -.008))])
    s.loft(rows, HAIR, hd)
    for m in (1, -1):
        tube([(0, skin_y(0, 1.352) - .008, 1.351), (m * .022, skin_y(.022, 1.346) - .010, 1.348), (m * .042, skin_y(.042, 1.332) - .008, 1.330)], [.0085, .0088, .0015], HAIR, hd, n=8)
    # hair: a cap with a high hairline, over it locks swept back to the nape
    edge = lambda a: ramp(abs(a), (0, 1.492), (.55, 1.496), (.95, 1.470), (1.20, 1.425), (1.45, 1.436), (1.75, 1.442), (2.0, 1.380), (math.pi, 1.335))
    def cap_at(a, t, out):
        wrap = (a + math.pi) % tau - math.pi; low_ = edge(wrap); z = low_ + (1.546 - low_) * t; return round_head(a, z, out)
    A = [tau * q / 32 for q in range(32)]
    s.loft([[cap_at(a, t, o) for a in A] for t, o in ((0, -.004), (0, .008), (.30, .016), (.62, .018), (.88, .014), (1.0, .010))], HAIR, hd)
    def lock(places, radii): s.pipe([(p, r, r * .55) for p, r in zip(curve(places, len(radii)), radii)], HAIR, hd, n=7, up=(0, 0, 1))
    R = (.006, .022, .030, .032, .030, .024, .014, .002)
    for x, lift, back, end in ((.000, .052, .105, 1.425), (.034, .046, .106, 1.405), (-.034, .048, .106, 1.412), (.062, .022, .096, 1.385), (-.062, .024, .097, 1.380)):
        lock([(x * .55, skin_y(x * .55, 1.490) - .004, 1.488), (x * .80, -.064, 1.522 + lift * .60), (x, .006, 1.524 + lift * .62), (x * 1.05, .074, 1.505 + lift * .30), (x * .95, back + .012, end + .040), (x * .80, back + .016, end - .030)], R)
    for m in (1, -1):
        lock([(m * .074, -.050, 1.478), (m * .098, -.006, 1.472), (m * .096, .050, 1.450), (m * .074, .098, 1.405), (m * .050, .118, 1.350)], (.004, .016, .024, .022, .016, .009, .002))
        lock([(m * .040, .090, 1.430), (m * .044, .108, 1.385), (m * .030, .100, 1.325), (m * .016, .100, 1.285)], (.022, .024, .017, .009, .001))

    # ---------------------------------------------------------------- the halberd (L here, his right hand in the game)
    w_ = s.at("L_Hand"); o = (w_[0] + .055, w_[1], w_[2]); lean = .30; d = unit((math.sin(lean), -math.cos(lean), 0)); side = (d[1], -d[0], 0); hand = s.only("L_Hand")
    at = lambda u, v=0, t=0: add(o, add(mul(d, u), add(mul(side, v), (0, 0, t))))
    def rod(rows, colour, n=8): s.loft([[at(u, r * math.sin(tau * q / n), r * math.cos(tau * q / n)) for q in range(n)] for u, r in rows], colour, hand)
    rod([(-.50, .014), (.79, .015)], WOOD)
    for u0 in (-.26, .20): rod([(u0, .016), (u0 + .006, .020), (u0 + .12, .020), (u0 + .126, .016)], BLUE)
    rod([(-.62, .002), (-.52, .026), (-.49, .018)], SHADE)          # butt spike
    rod([(.735, .016), (.750, .030), (.960, .030), (.975, .018)], GOLD)          # socket
    rod([(.965, .020), (1.050, .030), (1.230, .002)], LIT, 4)          # top spike
    def flat(outline, colour, thick):
        """A blade in the plane of the haft and `side`: points (u, v)."""
        mu, mv = sum(u for u, _ in outline) / len(outline), sum(v for _, v in outline) / len(outline)
        s.loft([[at(mu + (u - mu) * k, mv + (v - mv) * k, t) for u, v in outline] for k, t in ((.94, -thick), (1.0, 0), (.94, thick))], colour, hand)
    # the crescent: an arc from the socket out and down the haft, its horn past the lower end
    OUT_ = [(.965, .025), (1.015, .100), (.995, .185), (.930, .248), (.840, .278), (.730, .272), (.600, .222)]
    IN_ = [(.600, .222), (.715, .208), (.795, .176), (.835, .128), (.840, .072), (.810, .025)]
    spine = curve(OUT_, 13); back_ = curve(IN_[::-1], 13)          # both run from the socket to the horn
    for t0, t1, colour, thick in ((0, .55, SHADE, .010), (.55, 1.0, LIT, .006)):
        rows = []
        for i in range(13):
            a, b = spine[i], back_[i]; p = lambda t, a=a, b=b: (b[0] + (a[0] - b[0]) * t, b[1] + (a[1] - b[1]) * t)
            rows.append([at(*p(t0), -thick), at(*p(t1), -thick * (1 if t1 < 1 else .2)), at(*p(t1), thick * (1 if t1 < 1 else .2)), at(*p(t0), thick)])
        s.loft(rows, colour, hand)
    flat([(.900, -.025), (.860, -.165), (.810, -.025)], PLATE, .009)          # back spike
    for t, k in ((.024, 1.0), (.036, .55)):          # the blue stone, on both faces
        for m in (1, -1):
            r = .040 * k
            s.loft([[at(.855 + r * math.sin(tau * q / 12), r * math.cos(tau * q / 12), m * z) for q in range(12)] for z in (.012, t)], GOLD if k == 1.0 else STONE, hand)

    s.rough = set(range(len(s.F))); return s

P.MAKE[KIND] = build; P.PALETTE[KIND] = PALETTE; P.GROWN.add(KIND)
P.STANCE[KIND] = dict(lead=(.42, -.62, -.10), leadElbow=(-.3, -.6, -1), rear=(.40, -.46, .40), rearElbow=(-.4, -.8, 1), pelvis=6, chest=10, turn=32, twist=20)
