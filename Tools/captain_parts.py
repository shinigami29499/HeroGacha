"""The captain of the silver kingdom, a mini boss (Design/CAPTAIN-AND-DEMON.md, sheet Design/enemies/captain-sheet.png): "highcaptain". One of him in a fight; not the Silver
Captain of the squad. Plain Python in the way of unquiet_parts.py, whose Shape it builds on.
Drawn straight in the second build of the heroes (FORM 2), no tall(): a grown man without a helmet. Known by his outline: one great left shoulder, a long blue cape on the left
only, a halberd with a crescent blade, taller than he is. The crest is the round moon above one wavy line. No cross, no chevron: every hem is straight or round.
Hands and sides are those of this script; the file for the game is turned round (Shape.turned), so what is on R here (cape, great shoulder) is on his left there, and the
halberd in L_Hand here is in his right hand there. Importing this file registers the kind in unquiet_parts."""
import math
import unquiet_parts as P
from unquiet_parts import Shape, add, sub, mul, dot, cross, unit, lerp, ramp, curve

PLATE, LIT, SKIN, BLUE, HAIR, INK, SHADE, GOLD, LEATHER, DARK, BLUED, WOOD, STONE, WHITE, LOCK = range(15)
PALETTE = ["a3afc4", "dbe3ef", "e3b595", "2f5aa8", "bcc2d4", "232536", "6c7791", "d9b45a", "6a4630", "2e3345", "1f3a70", "4a3a36", "4f9be0", "eef1f6", "969db6", "a3afc4"]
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
        s.pipe([(x(h, .012, .815), .068, .072), (x(h, .016, .66), .064, .068), (x(n_, .020, .46), .046, .050), (x(n_, .022, .38), .052, .058), (x(f, .022, .13), .038, .042)], DARK, leg, n=12, up=(0, 1, 0))
        s.pipe([(x(h, .018, .72), .068, .074), (x(h, .026, .68), .090, .094), (x(h, .028, .62), .086, .092), (x(n_, .024, .53), .058, .064), (x(n_, .024, .505), .064, .070), (x(n_, .022, .485), .052, .056)], [PLATE, LIT, PLATE, GOLD, SHADE], leg, n=14, square=.82, up=(0, 1, 0))          # thigh plate
        for z_, r_ in ((.487, .060), (.405, .064)): s.pipe([(x(n_, .022, z_ + .022), r_ * .94, r_), (x(n_, .022, z_), r_ * 1.10, r_ * 1.16), (x(n_, .022, z_ - .018), r_ * .98, r_ * 1.02)], [PLATE, GOLD], leg, n=12, square=.8, up=(0, 1, 0))          # lames above and below the knee
        s.pipe([(x(n_, .022, .39), .054, .058), (x(n_, .024, .36), .070, .076), (x(f, .030, .29, .010), .080, .090), (x(f, .024, .19), .054, .058), (x(f, .022, .125), .040, .044), (x(f, .022, .10), .058, .064)], [GOLD, PLATE, PLATE, PLATE, GOLD], leg, n=12, square=.75, up=(0, 1, 0))          # greave
        c = x(n_, .022, .44, -.056)
        for big, deep, colour in ((1.36, .012, GOLD), (1.18, .006, PLATE)):          # knee cup on a gold rim
            s.loft([[(c[0] + a * big * math.sin(tau * q / 10), c[1] + y + deep, c[2] + a * big * 1.15 * math.cos(tau * q / 10)) for q in range(10)] for y, a in ((.026, .046), (.0, .054), (-.010, .040), (-.016, .014))], colour, leg)
        s.foot(k, .068, .175, .105, SHADE)
        s.pipe([((f[0], f[1] - .02, .085), .070, .046), ((f[0], f[1] - .08, .072), .066, .034)], PLATE, s.only(f"{k}_Foot"), n=10, square=.7)

    # ---------------------------------------------------------------- trunk
    ovals([(.750, .108, .086), (.815, .128, .098), (.895, .112, .086)], DARK, s.trunk)
    BREAST = ((.885, .122, .096, .000), (.905, .132, .104, .000), (.985, .142, .112, -.004), (1.070, .180, .128, -.006), (1.150, .196, .132, .000), (1.205, .176, .118, .006), (1.245, .118, .088, .012))
    s.loft([oval(z, w, d, y, 24, .80, keel=.014 if .95 < z < 1.2 else 0) for z, w, d, y in BREAST], [GOLD, PLATE, PLATE, PLATE, PLATE, GOLD], s.trunk)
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
        """spot(x, y, n): x across, y up from the middle of the moon, n out of the surface. A crescent, open to the upper side, above one wavy line."""
        ox, oy, q_ = .42 * r, .34 * r, .86 * r; far = math.hypot(ox, oy); toward = math.atan2(oy, ox)
        cut = math.acos(max(-1, min(1, (r * r + far * far - q_ * q_) / (2 * r * far)))); inner_cut = math.acos(max(-1, min(1, (r * r - far * far - q_ * q_) / (2 * far * q_))))
        rows = []
        for i in range(21):
            k = i / 20; a = toward + cut + (math.tau - 2 * cut) * k; b = toward + inner_cut + (math.tau - 2 * inner_cut) * k
            o = (r * math.cos(a), r * math.sin(a)); n_ = (ox + q_ * math.cos(b), oy + q_ * math.sin(b)); mid = ((o[0] + n_[0]) / 2, (o[1] + n_[1]) / 2)
            rows.append([spot(o[0], o[1], -.006), spot(o[0], o[1], .008), spot(mid[0], mid[1], .015), spot(n_[0], n_[1], .008), spot(n_[0], n_[1], -.006)])
        s.loft(rows, GOLD, weight)
        rows = []
        for i in range(25):
            x = r * 1.35 * (i / 12 - 1); y = -r * 1.62 + r * .26 * math.sin(tau * 1.5 * (i / 24)); w = r * .22 * (1 if 0 < i < 24 else .4)
            rows.append([spot(x, y - w, -.006), spot(x, y - w, .006), spot(x, y, .010), spot(x, y + w, .006), spot(x, y + w, -.006)])
        s.loft(rows, GOLD, weight)
    crest(lambda x, y, n: surface(x, 1.118 + y, -1, n + .002), .042, s.trunk)

    # ---------------------------------------------------------------- hanging: the blue waist cloth, plate tassets beside it
    US = [i / 4 - 1 for i in range(9)]
    for side, hem, wide in ((-1, .345, .060), (1, .390, .072)):
        rows = []
        for z, y, w, deep in ((.870, .116, .90, .001), (.770, .140, 1.02, .006), (.650, .152, 1.14, .012), (.520, .162, 1.28, .016), (hem + .040, .170, 1.40, .020)):
            rows.append([(wide * w * u, side * (y - .010 * u * u + deep * math.cos(u * math.pi * 2.5)), z) for u in US])
        closed = lambda r, t=.010: r + [(x, y - side * t, z) for x, y, z in r[::-1]]
        s.loft([closed(r) for r in rows], [BLUE, BLUE, BLUE, BLUE], skirt)
        a = [(x, y, z - .030 * (1 - u * u)) for (x, y, z), u in zip(rows[-1], US)]; s.loft([closed(a, .012), closed([(x, y, z - .026) for x, y, z in a], .012)], GOLD, skirt)
        for u in (-1, 1):          # gold down the edges
            line = [r[0 if u < 0 else -1] for r in rows]; s.loft([closed([(x - u * .009, y + side * .004, z), (x + u * .004, y + side * .004, z)], .016) for x, y, z in line], GOLD, skirt)
    for m in (1, -1):
        for a0, a1, top, bottom, out in ((34, 82, .852, .690, .0), (86, 138, .852, .715, -.004)):
            def at(a, z, n, m=m, out=out):
                t = (.852 - z) / .17; r = math.radians(a); w, d = .150 + .052 * t + out + n, .122 + .046 * t + out + n
                return (m * math.copysign(abs(math.sin(r)) ** .8, math.sin(r)) * w, -math.copysign(abs(math.cos(r)) ** .8, math.cos(r)) * d, z)
            mid = (top + bottom) / 2
            for z0, z1, colour in ((top, mid - .012, PLATE), (mid, bottom, PLATE), (bottom + .018, bottom - .004, GOLD)):
                extra = .008 if colour == GOLD else (.0 if z0 == top else .006)
                cols = [a0 + (a1 - a0) * i / 5 for i in range(6)]
                if colour == PLATE:          # gold down both sides of the plate
                    for c0, c1 in ((a0 - 1, a0 + 4), (a1 - 4, a1 + 1)): s.loft([[at(a, z, extra + .004) for a in (c0, c1)] + [at(a, z, extra - .010) for a in (c1, c0)] for z in (z0, z1)], GOLD, skirt)
                s.loft([[at(a, z0, extra) for a in cols] + [at(a, z0, extra - .014) for a in cols[::-1]], [at(a, z1, extra) for a in cols] + [at(a, z1, extra - .014) for a in cols[::-1]]], colour, skirt)

    # ---------------------------------------------------------------- arms
    for k, m in (("L", 1), ("R", -1)):
        a, e, w = (s.at(f"{k}_{b}") for b in ("UpperArm", "LowerArm", "Hand")); arm = s.arm(k); x = lambda p, dx=0: (p[0] + m * dx, p[1], p[2])
        s.pipe([(x(a, -.03), .060, .060), (x(a, .02), .066, .066), (x(a, .09), .058, .058), (x(a, .096), .062, .062), (x(e, -.03), .052, .052), (x(e, .03), .052, .052)], [PLATE, PLATE, GOLD, PLATE, SHADE], arm, n=12, square=.9)          # upper arm
        s.ball(x(a, .0), .072, PLATE, lambda p, k=k: {f"{k}_Shoulder": .5, f"{k}_UpperArm": .5}, n=10, m=6)
        s.ball(x(e, .002), .064, PLATE, arm, n=12, m=7)
        s.pipe([(x(e, -.050), .056, .056), (x(e, -.030), .074, .074), (x(e, -.018), .060, .060)], [PLATE, GOLD], arm, n=12, square=.85)
        s.pipe([(x(e, .028), .046, .046), (x(e, .034), .064, .064), (x(e, .10), .062, .062), (x(w, -.040), .050, .050), (x(w, -.030), .068, .068), (x(w, .004), .062, .062), (x(w, .008), .046, .046)],
               [GOLD, PLATE, PLATE, GOLD, PLATE, SHADE], arm, n=12, square=.85)
        for d0, r0 in ((.052, .074), (.092, .071)): s.pipe([(x(e, d0), r0 - .010, r0 - .010), (x(e, d0 + .006), r0, r0), (x(e, d0 + .030), r0 - .004, r0 - .004), (x(e, d0 + .036), r0 - .012, r0 - .012)], [GOLD, PLATE, SHADE], arm, n=12, square=.82)          # layered plates of the forearm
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
    lame(-1, .368, 1.083, .068, .092, .050, (SHADE, GOLD, PLATE), upper("R"), .66, GOLD)
    lame(-1, .346, 1.105, .084, .112, .058, (SHADE, GOLD, PLATE), upper("R"), .60)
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

    for xx, z_ in ((-.150, 1.228), (.128, 1.205)):          # a small drop under each clasp
        s.ball((xx, -.138 if xx < 0 else -.104, z_ - .044), .012, GOLD, shoulder("R" if xx < 0 else "L"), n=8, m=5)
    s.strip(curve([(-.130, -.146, 1.218), (-.060, -.142, 1.180), (.040, -.130, 1.176), (.115, -.116, 1.198)], 12), [.006] * 12, GOLD, s.trunk, .004, side=(0, 0, 1))

    # ---------------------------------------------------------------- the cape, on his left only: from the great shoulder to the calf, straight hem
    low_cloth = s.cloth(.55, .5)
    def cape_w(p):
        if p[2] > 1.14: t = min(1, (p[2] - 1.14) / .10); return {"C_UpperChest": 1 - .4 * t, "R_Shoulder": .4 * t}
        if p[2] > .86: return s.trunk(p)
        return low_cloth(p)
    CAPE = ((1.262, -.030, -.225, .088), (1.200, -.005, -.285, .158), (1.080, .025, -.300, .185), (.940, .035, -.295, .190), (.800, .040, -.320, .222), (.620, .045, -.350, .246), (.440, .045, -.372, .258), (.250, .045, -.395, .270), (.225, .045, -.398, .272))
    n = 17
    def cape_at(i, u, off=0.0):
        z, x0, x1, y = CAPE[i]; fold = .030 * math.sin(u * tau * 3.0) * min(1, (1.2 - z) / .4 if z < 1.2 else 0); z -= .055 * (1 - (2 * u - 1) ** 2) * min(1, max(0, (.6 - z) / .35))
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
        a, b = cape_at(i, u, .040 + k), cape_at(i + 1, u, .040 + k); return (mid + x, lerp(a, b, t)[1], z)
    crest(on_cape, .058, low_cloth)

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
        mark([(m * .015, 1.402), (m * .033, 1.403), (m * .055, 1.405)], [.0050, .0105, .0055], WHITE, .0012)
        mark([(m * .028, 1.4025), (m * .0355, 1.4025), (m * .043, 1.4025)], [.0050, .0103, .0050], STONE, .0042)
        mark([(m * .032, 1.403), (m * .0355, 1.403), (m * .039, 1.403)], [.0030, .0055, .0030], INK, .0058)
        mark([(m * .030, 1.408), (m * .033, 1.408)], [.0022, .0022], WHITE, .0072)
        mark([(m * .012, 1.409), (m * .030, 1.4165), (m * .048, 1.4165), (m * .062, 1.411)], [.0028, .0050, .0048, .0018], INK, .0068)          # upper lid, straight and heavy
        mark([(m * .020, 1.391), (m * .036, 1.3895), (m * .050, 1.393)], [.0010, .0016, .0010], SHADE, .0045)
        mark([(m * .010, 1.421), (m * .032, 1.436), (m * .052, 1.443), (m * .070, 1.438)], [.0062, .0078, .0060, .0022], LOCK, .0060, .004)          # brows drawn down to the middle: stern
        mark([(m * .009, 1.4165), (m * .032, 1.4310), (m * .052, 1.4385), (m * .068, 1.4345)], [.0022, .0026, .0022, .0010], INK, .0075)
        s.ball((m * .092, .006, 1.392), .024, SKIN, hd, n=8, m=5)          # ears
    # nose: a small wedge
    s.loft([[(-.009, skin_y(0, 1.405) + .004, 1.405), (.009, skin_y(0, 1.405) + .004, 1.405), (0, skin_y(0, 1.405) - .004, 1.405)],
            [(-.014, skin_y(0, 1.368) + .004, 1.368), (.014, skin_y(0, 1.368) + .004, 1.368), (0, skin_y(0, 1.368) - .018, 1.370)],
            [(-.008, skin_y(0, 1.361) + .004, 1.361), (.008, skin_y(0, 1.361) + .004, 1.361), (0, skin_y(0, 1.361) - .006, 1.362)]], SKIN, hd)
    mark([(-.021, 1.3285), (-.008, 1.3310), (.008, 1.3310), (.021, 1.3285)], [.0012, .0022, .0022, .0012], INK, .0050)
    # short beard: a shell round the jaw from ear to ear, under the mouth, and a moustache
    AZ = [math.radians(-104 + 208 * i / 20) for i in range(21)]
    def round_head(a, z, out):
        w, d, y = (ramp(z, *((r[0], r[i]) for r in HEAD)) for i in (1, 2, 3)); si, c = math.sin(a), math.cos(a)
        return (math.copysign(abs(si) ** .88, si) * (w + out), y - math.copysign(abs(c) ** .88, c) * (d + out), z)
    top = lambda a: ramp(abs(a), (0, 1.320), (.40, 1.325), (.75, 1.350), (1.15, 1.368), (1.55, 1.385), (1.82, 1.410))
    bottom = lambda a: ramp(abs(a), (0, 1.276), (.30, 1.281), (.60, 1.296), (.95, 1.310), (1.82, 1.362))
    def beard(a, t, out):
        z = bottom(a) + (top(a) - bottom(a)) * t; p = round_head(a, max(z, 1.300), out)
        return (p[0] * (.55 + .45 * min(1, max(0, (z - 1.250) / .065))), p[1] + max(0, 1.300 - z) * .12, z)
    rows = []
    for a in AZ: rows.append([beard(a, t, o) for t, o in ((0, .002), (.10, .012), (.55, .014), (.96, .008), (1.0, .0), (.5, -.008))])
    s.loft(rows, HAIR, hd)
    for m in (1, -1):
        tube([(m * .002, skin_y(0, 1.349) - .007, 1.349), (m * .022, skin_y(.022, 1.343) - .009, 1.344), (m * .046, skin_y(.046, 1.322) - .006, 1.318)], [.0075, .0078, .0010], HAIR, hd, n=8)
    # hair: a cap with a high hairline, over it locks swept back to the nape
    edge = lambda a: ramp(abs(a), (0, 1.492), (.55, 1.496), (.95, 1.470), (1.20, 1.425), (1.45, 1.436), (1.75, 1.442), (2.0, 1.380), (math.pi, 1.335))
    def cap_at(a, t, out):
        wrap = (a + math.pi) % tau - math.pi; low_ = edge(wrap); z = low_ + (1.546 - low_) * t; return round_head(a, z, out)
    A = [tau * q / 32 for q in range(32)]
    s.loft([[cap_at(a, t, o) for a in A] for t, o in ((0, -.004), (0, .007), (.30, .013), (.62, .015), (.88, .012), (1.0, .009))], LOCK, hd)
    def lock(places, wide, colour=HAIR):
        """A swept lock: thin at the root, broad, ending in one point."""
        line = curve(places, 11); shape_ = (.35, .78, 1.0, 1.0, .92, .80, .66, .50, .34, .18, .02)
        s.pipe([(p, wide * k, wide * k * .52) for p, k in zip(line, shape_)], colour, hd, n=6, up=(0, 0, 1))
    # up and back from the hairline: three lengths
    for x, lift, back, z_end, wide in ((.000, .068, .128, 1.455, .030), (.030, .060, .150, 1.410, .027), (-.030, .064, .142, 1.425, .028), (.056, .040, .118, 1.385, .024), (-.056, .044, .132, 1.390, .025),
                                       (.014, .056, .168, 1.385, .018), (-.016, .050, .160, 1.350, .019), (.044, .030, .150, 1.345, .016), (-.046, .034, .146, 1.355, .016)):
        lock([(x * .55, skin_y(x * .55, 1.490) - .002, 1.486), (x * .85, -.068, 1.522 + lift * .70), (x * 1.05, .000, 1.530 + lift * .60), (x * 1.15, .080, 1.505 + lift * .25), (x, back, z_end)], wide)
    for m in (1, -1):          # the sides, swept back past the ear, and the neck
        lock([(m * .070, -.056, 1.478), (m * .100, -.020, 1.488), (m * .108, .040, 1.466), (m * .096, .096, 1.428), (m * .090, .146, 1.402)], .024)
        lock([(m * .086, -.030, 1.446), (m * .102, .010, 1.446), (m * .098, .062, 1.420), (m * .074, .108, 1.372), (m * .070, .140, 1.330)], .019)
        lock([(m * .060, .070, 1.470), (m * .066, .112, 1.420), (m * .046, .116, 1.352), (m * .040, .122, 1.280)], .022)
        lock([(m * .022, .090, 1.446), (m * .022, .116, 1.390), (m * .012, .110, 1.320), (m * .004, .112, 1.262)], .022)
    # two loose strands over the brow
    lock([(.022, skin_y(.022, 1.492) - .004, 1.496), (.052, -.104, 1.512), (.080, -.096, 1.476), (.088, -.084, 1.430)], .0085)
    lock([(.006, skin_y(.006, 1.494) - .004, 1.500), (.030, -.112, 1.514), (.054, -.110, 1.492), (.064, -.104, 1.462)], .0065)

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
    OUT_ = [(.975, .025), (1.050, .120), (1.030, .235), (.950, .318), (.840, .352), (.700, .338), (.520, .258)]
    IN_ = [(.520, .258), (.690, .250), (.785, .210), (.830, .148), (.830, .080), (.790, .025)]
    spine = curve(OUT_, 13); back_ = curve(IN_[::-1], 13)          # both run from the socket to the horn
    for t0, t1, colour, thick in ((0, .55, SHADE, .010), (.55, 1.0, LIT, .006)):
        rows = []
        for i in range(13):
            a, b = spine[i], back_[i]; p = lambda t, a=a, b=b: (b[0] + (a[0] - b[0]) * t, b[1] + (a[1] - b[1]) * t)
            rows.append([at(*p(t0), -thick), at(*p(t1), -thick * (1 if t1 < 1 else .2)), at(*p(t1), thick * (1 if t1 < 1 else .2)), at(*p(t0), thick)])
        s.loft(rows, colour, hand)
    flat([(.960, -.020), (1.045, -.120), (1.020, -.215), (.945, -.150), (.880, -.170), (.830, -.245), (.800, -.130), (.780, -.020)], GOLD, .010)          # the golden horn behind
    for u0 in (.720, .985): rod([(u0 - .014, .018), (u0, .027), (u0 + .014, .018)], GOLD)
    for t, k in ((.024, 1.0), (.036, .55)):          # the blue stone, on both faces
        for m in (1, -1):
            r = .068 * k
            s.loft([[at(.875 + r * math.sin(tau * q / 16), r * math.cos(tau * q / 16), m * z * (1.0 if k == 1.0 else 1.25)) for q in range(16)] for z in (.012, t)], GOLD if k == 1.0 else STONE, hand)

    s.rough = set(range(len(s.F))); return s

P.MAKE[KIND] = build; P.PALETTE[KIND] = PALETTE; P.GROWN.add(KIND); P.AS_GAME.add(KIND)
P.STANCE[KIND] = dict(lead=(.42, -.50, -.16), leadElbow=(-.3, -.8, -.6), rear=(.45, -.55, .28), rearElbow=(-.5, -.6, .7), pelvis=6, chest=8, turn=26, twist=18)
