"""The Kiln Brute, the demon (Design/CAPTAIN-AND-DEMON.md, sheet Design/enemies/brute-sheet.png): "kilnbrute". A huge misfired giant of black clay, one shoulder slumped:
one great right arm that almost drags, one thin left arm, short thick legs, a small head with two blunt horns set low, no weapon. Large flat plates, not muscles.
Plain Python on unquiet_parts.Shape, in the giants' build (drawn as large as the sheet's shapes, the game makes him 2 m tall: Setup.cs). Sides are those of this script; the
file for the game is turned round (Shape.turned), so the great arm on L here is his right one there.
Field 9 of the palette burns warm in the game (Toon.shader, _Lamps): the seams, the mouth of the kiln in his chest, eyes and mouth."""
import math
import unquiet_parts as P
from unquiet_parts import Shape, add, sub, mul, dot, cross, unit, lerp, ramp, curve

CLAY, LIT, SHADE, FEET, HORN, EMPTY, ORANGE, GLOW = 0, 1, 2, 3, 4, 5, 7, 9
PALETTE = ["45414f", "625d6e", "2f2c38", "1f1c26", "2a2226", "0b0b12", "d6fff7", "f2802a", "45414f", "ffa63a"] + ["45414f"] * 6
KIND = "kilnbrute"
tau = math.tau

def build(j):
    s = Shape(j)
    def noise(k): return math.sin(k * 12.9898) * .5 + math.sin(k * 4.1414) * .5
    def rock(rows, colour, weight, n=8, seed=0, rough=.07, u=(1, 0, 0), v=(0, 1, 0), square=.8):
        """Flat plates of clay: rows of (middle, half across, half deep), every corner a little off."""
        rings = []
        for i, (mid, a, b) in enumerate(rows):
            ring = s.ring((0, 0, 0), a, b, n, square, u, v)
            rings.append([add(mid, mul(p, 1 + rough * noise(seed + i * 7 + q * 3))) for q, p in enumerate(ring)])
        return s.loft(rings, colour, weight)

    # ---------------------------------------------------------------- legs: short and thick, dark, wide flat feet
    for k, m in (("L", 1), ("R", -1)):
        h, n_, f = (s.at(f"{k}_{b}") for b in ("UpperLeg", "LowerLeg", "Foot")); x = m * .155
        s.pipe([((x * .80, .0, .70), .095, .110), ((x * .95, -.005, .54), .105, .115), ((x, n_[1] - .01, n_[2] + .01), .088, .098), ((x * 1.05, .02, .24), .112, .120), ((x * 1.05, f[1], .06), .092, .100)],
               SHADE, s.leg(k), n=7, square=.8, up=(0, 1, 0))
        rock([((x * 1.08, -.035, .000), .120, .170), ((x * 1.08, -.030, .060), .118, .160), ((x * 1.05, .000, .125), .085, .105)], FEET, s.only(f"{k}_Foot"), 8, 40 + m, .06)

    # ---------------------------------------------------------------- the trunk: a hunched mass, its left shoulder (R here) slumped
    def slump(p): return (p[0], p[1], p[2] - .085 * min(1, max(0, -p[0] / .26)) * min(1, max(0, (p[2] - .80) / .30)))
    ROWS = ((.600, .165, .135, .000), (.690, .195, .150, .000), (.800, .225, .170, -.005), (.930, .300, .215, .000), (1.050, .345, .240, .020), (1.160, .320, .235, .055), (1.250, .215, .190, .085), (1.305, .085, .095, .095))
    rings = [[slump(add((0, y, z), mul(p, 1 + .045 * noise(i * 11 + q * 5)))) for q, p in enumerate(s.ring((0, 0, 0), w, d, 10, .82))] for i, (z, w, d, y) in enumerate(ROWS)]
    s.loft(rings, [CLAY, CLAY, CLAY, CLAY, CLAY, CLAY, CLAY], s.trunk)
    rock([((0, -.005, .585), .175, .150), ((0, -.005, .640), .215, .175), ((0, -.005, .715), .200, .162)], SHADE, s.trunk, 10, 3, .05)          # hips

    # ---------------------------------------------------------------- the head: small, set low and forward between the shoulders, two blunt horns
    hd = s.only("C_Head"); hy = -.205
    rock([((0, hy + .030, 1.075), .060, .055), ((0, hy, 1.110), .098, .085), ((0, hy + .012, 1.200), .118, .100), ((0, hy + .030, 1.285), .100, .092), ((0, hy + .045, 1.325), .055, .055)], LIT, hd, 8, 9, .045)
    for m in (1, -1):
        line = curve([(m * .085, hy + .030, 1.270), (m * .165, hy + .030, 1.285), (m * .210, hy + .015, 1.340), (m * .218, hy + .000, 1.425)], 6)
        s.pipe([(p, r, r) for p, r in zip(line, (.044, .042, .036, .030, .024, .016))], HORN, hd, n=6, up=(0, 1, 0))

    # ---------------------------------------------------------------- the great arm (L here): shoulder block with three points, thick upper arm, huge forearm and fist
    a, e, w = (s.at(f"L_{b}") for b in ("UpperArm", "LowerArm", "Hand")); arm = s.arm("L"); z = a[2]; y = a[1]
    def along(x, r, deep=None, dz=0.0, dy=0.0): return ((x, y + dy, z + dz), r, deep or r)
    s.pipe([along(.16, .100), along(.24, .095), along(.325, .085)], CLAY, arm, n=7)
    def both(p): return {"L_Shoulder": .55, "L_UpperArm": .45}
    rock([((.165, y + .02, z + .010), .090, .130), ((.235, y + .02, z + .010), .165, .175), ((.330, y + .02, z + .000), .150, .160), ((.385, y + .02, z - .005), .085, .095)], LIT, both, 8, 21, .07, (0, 0, 1), (0, 1, 0))
    for x, dy, tall in ((.195, -.045, .075), (.275, .030, .095), (.350, -.020, .070)):
        rock([((x, y + dy, z + .130), .042, .040), ((x + .025, y + dy, z + .150 + tall * .5), .022, .020), ((x + .040, y + dy, z + .150 + tall), .004, .004)], SHADE, both, 5, int(x * 100), .04)
    s.pipe([along(.315, .088), along(.365, .128, .120), along(.470, .150, .140), along(.520, .112, .108)], LIT, lambda p: s.arm("L")(p), n=8, square=.75)          # forearm
    fist = s.only("L_Hand")
    rock([((.500, y, z), .115, .110), ((.560, y - .005, z), .175, .165), ((.690, y - .005, z), .190, .175), ((.750, y - .005, z), .140, .135)], CLAY, fist, 8, 31, .06, (0, 1, 0), (0, 0, 1), .65)
    for i, dz in enumerate((.105, .035, -.035, -.105)):          # four fingers, curled under
        rock([((.735, y - .085, z + dz), .040, .031), ((.800, y - .095, z + dz), .048, .033), ((.805, y - .010, z + dz), .040, .030)], SHADE, fist, 6, 50 + i, .03, (0, 1, 0), (0, 0, 1))

    # ---------------------------------------------------------------- the thin arm (R here), lower, under the slumped shoulder
    a, e, w = (s.at(f"R_{b}") for b in ("UpperArm", "LowerArm", "Hand")); arm = s.arm("R")
    s.pipe([((-.20, y, z - .035), .070, .070), ((-.26, y, z - .010), .056, .056), ((e[0], y, z), .044, .044), ((e[0] - .03, y, z), .048, .048)], SHADE, arm, n=7)
    s.pipe([((e[0] - .01, y, z), .048, .048), ((-.40, y, z), .056, .056), ((w[0] - .005, y, z), .040, .040)], CLAY, arm, n=7)
    rock([((-.480, y, z), .042, .040), ((-.520, y - .005, z), .075, .062), ((-.590, y - .005, z), .068, .056), ((-.615, y - .005, z), .030, .028)], CLAY, s.only("R_Hand"), 7, 61, .06, (0, 1, 0), (0, 0, 1), .7)

    # ---------------------------------------------------------------- what glows: laid onto the clay that is built by now
    faces = [(f, k) for k, f in enumerate(s.F)]
    def hit(origin, way):
        """The nearest place where a ray meets the body, and its bones."""
        best = None
        for f, _ in faces:
            for k in range(1, len(f) - 1):
                p0, p1, p2 = s.V[f[0]], s.V[f[k]], s.V[f[k + 1]]; e1, e2 = sub(p1, p0), sub(p2, p0); h = cross(way, e2); det = dot(e1, h)
                if abs(det) < 1e-12: continue
                t_ = sub(origin, p0); u = dot(t_, h) / det; q = cross(t_, e1); v = dot(way, q) / det; far = dot(e2, q) / det
                if u >= -1e-6 and v >= -1e-6 and u + v <= 1 + 1e-6 and far > 0 and (best is None or far < best[0]): best = (far, f[0])
        return None if best is None else (add(origin, mul(way, best[0])), s.W[best[1]])
    def seam(points, way, wide, lift=.006, colour=GLOW):
        """A crack along `points` (on a plane square to `way`), thrown along `way` onto the body; wide: half width, the ends thinner."""
        fine = []
        for p, q in zip(points, points[1:]): fine += [lerp(p, q, i / 5) for i in range(5)]
        fine.append(points[-1]); got = [hit(sub(p, mul(way, 1.5)), way) for p in fine]; got = [g for g in got if g]
        for (p, wp), (q, wq) in zip(got, got[1:]):          # piece by piece, so that each goes with the bones under it
            d = unit(sub(q, p)); side = unit(cross(d, way)); up = mul(way, -1)
            ids = [s.corner(add(add(c, mul(side, m * wide)), mul(up, n)), ww) for c, ww in ((sub(p, mul(d, wide * .4)), wp), (add(q, mul(d, wide * .4)), wq)) for m, n in ((-1, lift * .3), (0, lift), (1, lift * .3), (0, -.004))]
            for k in range(4): s.face([ids[k], ids[(k + 1) % 4], ids[4 + (k + 1) % 4], ids[4 + k]], colour)
            s.face(ids[:4][::-1], colour); s.face(ids[4:], colour)
    front, rear, down = (0, 1, 0), (0, -1, 0), (0, 0, -1)
    def F_(x, z): return (x, 0, z)
    # the mouth of the kiln: an orange rim with a round foot, the glow within (flat pieces thrown onto the chest)
    def patch(outline, colour, lift, n=7):
        mx, mz = sum(x for x, _ in outline) / len(outline), sum(z for _, z in outline) / len(outline); rows = []
        for t in (1.0, .75, .50, .25, .04):
            ring = []
            for (ax, az), (bx, bz) in zip(outline, outline[1:] + outline[:1]):
                for i in range(n):
                    x, z = ax + (bx - ax) * i / n, az + (bz - az) * i / n; g = hit((mx + (x - mx) * t, -1.5, mz + (z - mz) * t), front)
                    ring.append(s.corner(add(g[0], (0, -lift, 0)), g[1]))
            rows.append(ring)
        m = len(rows[0])
        for a_, b_ in zip(rows, rows[1:]):
            for q in range(m): s.face([a_[q], a_[(q + 1) % m], b_[(q + 1) % m], b_[q]], colour)
        s.face(rows[-1], colour)
    mouth = [(-.150, 1.020), (-.050, 1.050), (.050, 1.050), (.150, 1.020), (.115, .880), (.045, .800), (-.045, .800), (-.115, .880)]
    patch(mouth, ORANGE, .007)
    faces = [(f, k) for k, f in enumerate(s.F)]          # the glow lies on the rim
    patch([(x * .68, .925 + (z - .925) * .68) for x, z in mouth], GLOW, .014)
    faces = [(f, k) for k, f in enumerate(s.F)]
    seam([F_(.150, 1.000), F_(.225, 1.045), F_(.275, 1.010)], front, .011)
    seam([F_(-.150, 1.000), F_(-.215, .965), F_(-.270, .985)], front, .011)
    seam([F_(.000, .800), F_(-.025, .730), F_(.030, .665)], front, .011)
    seam([F_(.000, 1.200), F_(.020, 1.080), F_(-.040, .960), F_(.000, .820), F_(-.020, .700)], rear, .013)          # down the back
    seam([F_(.020, 1.080), F_(.150, 1.050), F_(.215, .960)], rear, .010); seam([F_(-.040, .960), F_(-.170, .940), F_(-.215, .860)], rear, .010); seam([F_(.000, .820), F_(.120, .750)], rear, .010)
    # arm and fist, seen from before, from behind and from above (the arm is drawn spread here; it hangs in the game)
    az = s.at("L_UpperArm")[2]
    for way in (front, rear):
        seam([(.200, 0, az + .085), (.255, 0, az - .015), (.325, 0, az - .055)], way, .011)
        seam([(.370, 0, az + .010), (.430, 0, az - .030), (.495, 0, az + .015)], way, .012)
        seam([(.575, 0, az + .095), (.640, 0, az - .010), (.625, 0, az - .110)], way, .012)
    seam([(.215, -.04, 0), (.290, .045, 0), (.345, .010, 0)], down, .011); seam([(.380, .02, 0), (.450, -.025, 0), (.505, .020, 0)], down, .012); seam([(.570, -.075, 0), (.640, .020, 0), (.720, .000, 0)], down, .012)
    # the face: two slits for eyes, one for the mouth
    for m in (1, -1): seam([F_(m * .022, 1.205), F_(m * .066, 1.232)], front, .0125, .008)
    seam([F_(-.045, 1.135), F_(.045, 1.135)], front, .007, .007)
    s.rough = set(range(len(s.F))); return s

P.MAKE[KIND] = build; P.PALETTE[KIND] = PALETTE; P.FLAT.add(KIND)
P.STANCE[KIND] = dict(lead=(.22, -.94, -.34), leadElbow=(-.8, -.1, -.6), rear=(.16, -.60, .62), rearElbow=(-.5, -.1, 1), pelvis=8, chest=18, turn=24, twist=20)
