"""The Kiln Brute, the demon (Design/CAPTAIN-AND-DEMON.md): "kilnbrute". The concept Design/enemies/brute-concept.jpg gives the shape and the detail (Design lead, 30 December 2026);
the sheet only gives colours and which arm is which. A hunched giant of black clay with rounded muscles: one great right arm with a fist that hangs near the floor, a smaller left
arm, a narrow waist, a horned head with a snout and a glowing toothed mouth, orange scale plates (spiked shoulder ridge, chest and belly, small forearm, knee, shin) and three claws.
No weapon. He is drawn in the giants' build and the game makes him 2 m tall (Setup.cs).
How it is made: muscles are round pieces that are melted into one skin (Blender's voxel remesh, so this file needs Blender); scales are laid on that skin one by one.
Sides are those of this script; the file for the game is turned round (Shape.turned), so the great arm on L here is his right one there.
Field 9 of the palette burns warm in the game (Toon.shader, _Lamps): eyes, mouth, the line down his chest."""
import math
import bpy, bmesh
from mathutils import Vector
from mathutils.bvhtree import BVHTree
import unquiet_parts as P
from unquiet_parts import Shape, add, sub, mul, dot, cross, unit, lerp, curve

CLAY, LIT, SHADE, GROOVE, HORN, EMPTY, ORANGE, TOOTH, GLOW = 0, 1, 2, 3, 4, 5, 7, 8, 9
PALETTE = ["474652", "55545f", "36353f", "b9481d", "2a2530", "1a0c0a", "d6fff7", "f4822b", "efe4cc", "ffb13c"] + ["474652"] * 6
KIND = "kilnbrute"

def build(j):
    s = Shape(j)

    # ---------------------------------------------------------------- round pieces and how they melt into one skin
    def ball(c, r, w, tilt=0.0):
        """An egg: middle, half sizes along x y z, tilted round the y axis."""
        co, si = math.cos(tilt), math.sin(tilt); rings = []
        for i in range(9):
            t = -math.pi / 2 + math.pi * (i + .5) / 9; ring = []
            for q in range(14):
                a = math.tau * q / 14; x, y, z = r[0] * math.cos(t) * math.cos(a), r[1] * math.cos(t) * math.sin(a), r[2] * math.sin(t)
                ring.append(add(c, (x * co + z * si, y, z * co - x * si)))
            rings.append(ring)
        return rings, w
    def bone(rows, w):
        """A thick piece along a line: rows of (place, radius), closed with round ends."""
        pts = []
        for (p, r), (q, t) in zip(rows, rows[1:]): pts += [(lerp(p, q, i / 4), r + (t - r) * i / 4) for i in range(4)]
        pts.append(rows[-1]); d0 = unit(sub(pts[1][0], pts[0][0])); d1 = unit(sub(pts[-1][0], pts[-2][0]))
        pts = [(sub(pts[0][0], mul(d0, pts[0][1] * .75)), pts[0][1] * .5)] + pts + [(add(pts[-1][0], mul(d1, pts[-1][1] * .75)), pts[-1][1] * .5)]
        rings = []
        for i, (p, r) in enumerate(pts):
            d = unit(sub(pts[min(i + 1, len(pts) - 1)][0], pts[max(i - 1, 0)][0])); u = unit(cross((0, 0, 1) if abs(d[2]) < .8 else (0, 1, 0), d)); v = unit(cross(d, u))
            rings.append([add(p, add(mul(u, r * math.cos(math.tau * q / 14)), mul(v, r * math.sin(math.tau * q / 14)))) for q in range(14)])
        return rings, w

    def melt(pieces, voxel, keep, colour=CLAY, crease=None):
        """One skin over the pieces. Bones: those of the nearest piece, then smoothed. crease: colour of the hollows between the muscles (painted muscle lines)."""
        V, F, owner = [], [], []
        for k, (rings, _) in enumerate(pieces):
            n = len(rings[0]); base = len(V); V += [p for r in rings for p in r]
            for i in range(len(rings) - 1):
                for q in range(n): F.append([base + i * n + q, base + i * n + (q + 1) % n, base + (i + 1) * n + (q + 1) % n, base + (i + 1) * n + q]); owner.append(k)
            F.append([base + q for q in range(n)][::-1]); owner.append(k); F.append([base + (len(rings) - 1) * n + q for q in range(n)]); owner.append(k)
        me = bpy.data.meshes.new("melt"); me.from_pydata(V, [], F); me.update()
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
        source = BVHTree.FromPolygons([v.co.copy() for v in me.vertices], [list(p.vertices) for p in me.polygons])
        o = bpy.data.objects.new("melt", me); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.objects.active = o
        def apply(kind, **settings):
            m = o.modifiers.new(kind, kind)
            for a, b in settings.items(): setattr(m, a, b)
            bpy.ops.object.modifier_apply(modifier=m.name)
        apply("REMESH", mode="VOXEL", voxel_size=voxel)
        apply("SMOOTH", factor=.5, iterations=2)
        apply("DECIMATE", ratio=keep)
        me = o.data; me.calc_loop_triangles(); pts = [tuple(v.co) for v in me.vertices]; tris = [list(t.vertices) for t in me.loop_triangles]
        near = [set() for _ in pts]
        for t in tris:
            for i in t: near[i].update(x for x in t if x != i)
        weights = []
        for p in pts:
            face = source.find_nearest(Vector(p))[2]; w = pieces[owner[face]][1](p); total = sum(w.values()); weights.append({b: v / total for b, v in w.items()})
        for _ in range(6):
            new = []
            for i, w in enumerate(weights):
                out = {b: v * .5 for b, v in w.items()}
                for q in near[i]:
                    for b, v in weights[q].items(): out[b] = out.get(b, 0) + v * .5 / len(near[i])
                new.append(out)
            weights = new
        # hollows: how far the neighbours stand above a point, gathered over a few rings
        normal = [tuple(v.normal) for v in me.vertices]
        deep = [dot(sub(mul(tuple(map(sum, zip(*(pts[q] for q in near[i])))), 1 / len(near[i])), p), normal[i]) if near[i] else 0 for i, p in enumerate(pts)]
        for _ in range(3): deep = [(deep[i] + sum(deep[q] for q in near[i]) / max(1, len(near[i]))) / 2 for i in range(len(pts))]
        ids = [s.corner(p, w) for p, w in zip(pts, weights)]; first = len(s.F)
        for t in tris: s.face([ids[i] for i in t], colour if crease is None else crease if sum(deep[i] for i in t) / 3 > voxel * .045 else colour)
        bpy.data.objects.remove(o)
        return first

    both = lambda a, b, t: (lambda p: {a: 1 - t, b: t})
    trunk, neck = s.trunk, s.only("C_Head")
    sh = s.at("L_UpperArm"); z, y = sh[2], sh[1]; knee = s.at("L_LowerLeg")[2]; hip = s.at("L_UpperLeg")[2]

    # ---------------------------------------------------------------- trunk: hump, chest, narrow waist, hips
    body = [
        ball((.040, .085, 1.175), (.300, .185, .170), trunk, -.22),                    # the hump of the back, high and wide, higher on the great side
        ball((.135, -.075, 1.075), (.195, .135, .130), trunk, .25), ball((-.128, -.085, 1.035), (.172, .122, .112), trunk, -.15),          # the two chest muscles
        ball((.010, .005, 1.000), (.260, .150, .145), trunk),
        ball((.005, -.015, .885), (.175, .130, .120), trunk), ball((.000, -.005, .795), (.135, .112, .105), trunk),          # belly and waist
        ball((.000, .010, .705), (.172, .128, .095), trunk),                           # hips
        bone([((.020, .000, 1.170), .130), ((.000, -.150, 1.200), .095)], trunk),          # the neck, thrust forward
        bone([((.050, .060, 1.250), .095), ((.240, .040, 1.205), .095)], both("C_UpperChest", "L_Shoulder", .6)),
        bone([((-.040, .050, 1.215), .085), ((-.215, .020, 1.085), .075)], both("C_UpperChest", "R_Shoulder", .6)),
    ]
    for m in (1, -1):
        body += [ball((m * .150, .055, .990), (.120, .100, .150), trunk, m * .40)]          # the broad back under the arms
        for i, zz in enumerate((.950, .890, .835)): body.append(ball((m * .050, -.112 + i * .008, zz), (.052, .032, .032), trunk))
    # the great arm (L here)
    arm = s.arm("L"); cap = both("L_Shoulder", "L_UpperArm", .5)
    body += [ball((.230, y + .015, z + .035), (.165, .155, .152), cap, .2),
             bone([((.160, y, z), .100), ((.300, y, z), .066)], arm),
             ball((.262, y - .035, z - .004), (.078, .070, .070), arm), ball((.255, y + .045, z + .010), (.078, .066, .068), arm),          # biceps, triceps
             bone([((.305, y, z), .062), ((.372, y, z), .106), ((.440, y, z), .092), ((.505, y, z), .058), ((.560, y, z), .052)], arm),
             ball((.385, y - .030, z + .030), (.080, .068, .066), arm)]
    # the smaller arm (R here), still a strong one
    arm = s.arm("R"); cap = both("R_Shoulder", "R_UpperArm", .5)
    body += [ball((-.205, y + .010, z - .004), (.130, .122, .122), cap),
             bone([((-.120, y, z - .010), .085), ((-.290, y, z), .052)], arm), ball((-.228, y - .020, z), (.078, .064, .070), arm),
             bone([((-.295, y, z), .050), ((-.352, y, z), .080), ((-.420, y, z), .060), ((-.485, y, z), .040)], arm)]
    # legs: heavy thighs, a knee, a calf, a thin ankle; set wide
    feet = {}
    for k, m in (("L", 1), ("R", -1)):
        leg = s.leg(k); f = s.at(f"{k}_Foot"); hx, kx, fx = m * .105, m * .175, m * .190; feet[k] = fx
        body += [bone([((hx, .005, .690), .115), ((m * .150, -.020, .545), .118), ((kx, -.045, knee + .020), .092)], leg),
                 ball((m * .140, -.040, .575), (.098, .108, .135), leg, -m * .28), ball((m * .130, .050, .600), (.095, .098, .115), leg),
                 ball((kx, -.062, knee + .005), (.092, .088, .076), leg),
                 bone([((kx, -.040, knee), .092), ((fx, .025, .200), .088), ((fx, .035, .100), .082)], leg),
                 ball((m * .183, .045, .295), (.104, .116, .120), leg),
                 bone([((fx, .035, .085), .060), ((fx, -.050, .048), .068)], s.only(f"{k}_Foot")),
                 ball((fx, -.075, .040), (.092, .082, .040), s.only(f"{k}_Foot"))]
    melt(body, .012, .30, CLAY, None)
    skin_end = len(s.F)

    # ---------------------------------------------------------------- hands: a great fist and a smaller one, fingers curled under, knuckles out
    def hand(k, m, x0, size):
        own = s.only(f"{k}_Hand"); at = lambda u, v, w: (m * (x0 + u * size), y + v * size, z + w * size)          # u outwards, v back, w up
        parts = [bone([(at(-.01, 0, 0), .048 * size), (at(.090, .010, 0), .078 * size)], own), ball(at(.150, .025, .000), (.100 * size, .070 * size, .120 * size), own)]
        for i, w in enumerate((.105, .035, -.035, -.105)):
            parts.append(ball(at(.228, .020, w), (.048 * size, .048 * size, .040 * size), own))          # a knuckle
            parts.append(bone([(at(.205, .035, w), .036 * size), (at(.320, .015, w), .037 * size), (at(.335, -.085, w), .034 * size), (at(.230, -.100, w), .030 * size)], own))
        parts.append(bone([(at(.070, -.040, .100), .042 * size), (at(.150, -.110, .095), .034 * size), (at(.245, -.135, .045), .028 * size)], own))          # the thumb
        parts.append(ball(at(.235, -.040, .000), (.070 * size, .055 * size, .120 * size), own))          # the palm inside the closed fist
        melt(parts, .0062 * size, .20, CLAY, None)
    hand("L", 1, .545, 1.12)
    hand("R", -1, .485, .72)
    hands_end = len(s.F)

    # ---------------------------------------------------------------- the head, forward and low between the shoulders
    hy = -.215; neck_stub = [bone([((0, -.110, 1.200), .085), ((0, hy + .030, 1.255), .060)], neck)]
    head = neck_stub + [ball((0, hy + .030, 1.285), (.085, .090, .080), neck),
            bone([((0, hy - .020, 1.270), .054), ((0, hy - .100, 1.262), .038)], neck),          # one snout
            bone([((-.004, hy - .058, 1.308), .022), ((-.072, hy - .030, 1.338), .028)], neck), bone([((.004, hy - .058, 1.308), .022), ((.072, hy - .030, 1.338), .028)], neck)]          # the angry brow
    jaw = [bone([((0, hy + .020, 1.215), .050), ((0, hy - .030, 1.158), .034)], neck)]
    for m in (1, -1): jaw.append(bone([((m * .034, hy - .010, 1.165), .022), ((m * .022, hy - .092, 1.160), .018)], neck))
    jaw.append(bone([((-.024, hy - .096, 1.167), .020), ((.024, hy - .096, 1.167), .020)], neck))          # the lower lip, in front of the lower teeth
    for m in (1, -1): jaw.append(bone([((m * .056, hy + .030, 1.265), .030), ((m * .042, hy - .030, 1.178), .024)], neck))          # the hinge of the jaw
    head_first = len(s.V); melt(head, .0055, .28, CLAY, None); melt(jaw, .0055, .28, CLAY, None)
    head_end = len(s.F)
    surface = BVHTree.FromPolygons([Vector(v) for v in s.V], [list(f) for f in s.F[:skin_end]])
    face_tree = BVHTree.FromPolygons([Vector(v) for v in s.V], [list(f) for f in s.F[hands_end:head_end]])

    def cone(base, tip, r, colour, weight, n=6, bend=(0, 0, 0)):
        line = curve([base, add(lerp(base, tip, .55), bend), tip], 6)
        s.pipe([(p, max(.002, r * (1 - i / 5.3)), max(.002, r * (1 - i / 5.3))) for i, p in enumerate(line)], colour, weight, n=n, up=(0, 1, 0))

    # inside the mouth: dark, a burning throat, and teeth that stand in the gap
    def lump(c, r, colour):
        s.loft([[(c[0] + r[0] * math.cos(t) * math.cos(a), c[1] + r[1] * math.cos(t) * math.sin(a), c[2] + r[2] * math.sin(t)) for a in (math.tau * q / 12 for q in range(12))] for t in (-1.35, -.8, 0, .8, 1.35)], colour, neck)
    lump((0, hy - .040, 1.200), (.050, .064, .034), EMPTY); lump((0, hy - .062, 1.190), (.028, .046, .012), GLOW)
    for x, long in ((-.031, .027), (-.011, .016), (.011, .016), (.031, .027)):
        yy = hy - .112 + 8 * x * x
        cone((x, yy, 1.229), (x, yy - .006, 1.229 - long * .85), .0090, TOOTH, neck, 6)
    for x, long in ((-.022, .034), (0, .027), (.022, .034)):
        yy = hy - .090 + 8 * x * x
        cone((x, yy, 1.170), (x, yy - .006, 1.170 + long * .8), .0085, TOOTH, neck, 6)
    for m in (1, -1):          # eyes: two solid burning almonds under the brow
        hit = face_tree.ray_cast(Vector((m * .040, -1.0, 1.297)), Vector((0, 1, 0)))[0]; ey = hit[1] if hit else hy - .07
        def almond(k, out, colour, m=m, ey=ey):
            pts = [(m * (.040 + .024 * k * math.cos(a)), ey - out + .10 * .024 * math.cos(a), 1.297 + .013 * k * math.sin(a) + .010 * k * math.cos(a)) for a in (math.tau * q / 14 for q in range(14))]
            s.loft([[(p[0], p[1] + .016, p[2]) for p in pts], pts], colour, neck, caps=(False, True))
        almond(1.28, .004, EMPTY); almond(1.0, .010, GLOW)
        # horns: out, up and forward
        line = curve([(m * .062, hy + .035, 1.330), (m * .150, hy + .050, 1.345), (m * .196, hy + .020, 1.415), (m * .178, hy - .035, 1.490)], 10)
        s.pipe([(p, r, r) for p, r in zip(line, (.042, .041, .038, .035, .031, .027, .022, .016, .010, .002))], HORN, neck, n=8, up=(0, 1, 0))
        cone((m * .078, hy + .010, 1.262), (m * .140, hy + .045, 1.235), .024, CLAY, neck, 5)          # ears

    for i in range(head_first, len(s.V)): s.V[i] = add((0, hy + .03, 1.22), mul(sub(s.V[i], (0, hy + .03, 1.22)), 1.26))          # a little larger, so the face reads from the camera of the fight

    # ---------------------------------------------------------------- scale plates: large, of mixed size, fitted to one another and lying on the skin
    def weight_at(p):
        got = surface.find_nearest(Vector(p)); f = s.F[got[2]]
        best = min(f, key=lambda i: math.dist(s.V[i], p)); return s.W[best]
    def clip(poly, a, b, c):
        """The part of poly where a u + b v <= c."""
        out = []
        for p, q in zip(poly, poly[1:] + poly[:1]):
            dp, dq = a * p[0] + b * p[1] - c, a * q[0] + b * q[1] - c
            if dp <= 0: out.append(p)
            if dp * dq < 0: t = dp / (dp - dq); out.append((p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t))
        return out
    def plates(poly, way, size, lift=.010, gap=.0042, body_only=False, loose=False):
        """The outline `poly`, seen along `way` (in the two other axes), cut into plates; each is laid on the skin, low at its rim and fuller in the middle."""
        axis = max(range(3), key=lambda i: abs(way[i])); ia, ib = [i for i in range(3) if i != axis]
        def cast(u, v, near):
            """The skin under (u, v); None beside it, or where the ray has gone on to another part of the body."""
            o = [0, 0, 0]; o[ia] = u; o[ib] = v; o[axis] = -way[axis] * 2.0
            got = surface.ray_cast(Vector(o), Vector(way))
            if got[0] is None or (near is not None and abs(got[0][axis] - near) > (.07 if axis == 2 else .13)): return None
            return tuple(got[0]), tuple(got[1])
        def place(u, v, high, c):
            got = cast(u, v, c[2])
            for k in (.85, .68, .5, .3, .12, 0):          # past the edge of the body: drawn in towards the middle of the plate
                if got: break
                got = cast(c[0] + (u - c[0]) * k, c[1] + (v - c[1]) * k, c[2])
            p, n = got
            if dot(n, way) > 0: n = mul(n, -1)
            return s.corner(add(p, mul(n, high)), c[3])
        lo_u, hi_u = min(q[0] for q in poly), max(q[0] for q in poly); lo_v, hi_v = min(q[1] for q in poly), max(q[1] for q in poly)
        seeds = []; row = 0; v = hi_v
        while v > lo_v - size * .5:
            u = lo_u + (size * .55 if row % 2 else 0)
            while u < hi_u + size * .5:
                k = len(seeds); seeds.append((u + size * .24 * math.sin(k * 2.7), v + size * .22 * math.sin(k * 4.1 + 1))); u += size * (1.0 + .30 * math.sin(k * 1.9))
            v -= size * .82; row += 1
        cells, single = [], 0
        if loose:          # the rim goes in and out in scale-sized teeth, and single scales have come away beyond it
            mu, mv = sum(q[0] for q in poly) / len(poly), sum(q[1] for q in poly) / len(poly); jag, lone = [], []
            for _ in range(2):          # corners cut off: a patch that follows the muscle has no straight edge
                poly = [(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t) for a, b in zip(poly, poly[1:] + poly[:1]) for t in (.25, .75)]
            run = 0.0; step = size * .22
            for a, b in zip(poly, poly[1:] + poly[:1]):
                for t in range(max(1, round(math.dist(a, b) / step))):
                    u, v = a[0] + (b[0] - a[0]) * t * step / max(step, math.dist(a, b)), a[1] + (b[1] - a[1]) * t * step / max(step, math.dist(a, b)); k = len(jag)
                    f = .95 + .16 * abs(math.sin(k * math.pi / 4))          # scalloped, a scale at a time
                    jag.append((mu + (u - mu) * f, mv + (v - mv) * f))
                    if k % 11 == 5: lone.append((mu + (u - mu) * 1.30, mv + (v - mv) * 1.30, size * (.30 + .05 * math.sin(k * 1.7))))
            poly = jag; single = len(lone)
            for u, v, r in lone: cells.append([(u + r * math.cos(q) * .85, v + r * math.sin(q) * (1.15 if math.sin(q) < 0 else .8)) for q in (math.tau * i / 7 for i in range(7))])
        for i, p in enumerate(seeds):
            cell = list(poly)
            for j, q in enumerate(seeds):
                if i != j and cell and math.dist(p, q) < size * 3: a, b = q[0] - p[0], q[1] - p[1]; cell = clip(cell, a, b, (a * (p[0] + q[0]) + b * (p[1] + q[1])) / 2)
            cells.append(cell)
        for index, cell in enumerate(cells):
            if len(cell) < 3: continue
            cx, cy = sum(q[0] for q in cell) / len(cell), sum(q[1] for q in cell) / len(cell)
            if not all(math.dist(a, b) < size * 3 for a in cell for b in cell): continue
            hit = cast(cx, cy, None)
            if not hit: continue
            w_ = weight_at(hit[0])
            if body_only:          # on the chest and the hump a plate stays with the trunk: the arm moves beneath it
                w_ = {b: v for b, v in w_.items() if "Arm" not in b and "Hand" not in b}
                if sum(w_.values()) < .45: continue
            here_ = (cx, cy, hit[0][axis], w_)
            if index < single:          # a single scale that would hang over the edge of the limb is left out: it would stand off it like a knob
                if not all(cast(cx + (u - cx) * 1.7, cy + (v - cy) * 1.7, here_[2]) for u, v in cell): continue
            line = []
            for a, b in zip(cell, cell[1:] + cell[:1]):
                n = max(1, int(math.dist(a, b) / .028)); line += [(a[0] + (b[0] - a[0]) * t / n, a[1] + (b[1] - a[1]) * t / n) for t in range(n)]
            if len(line) < 3: continue
            def ring(k, high, pull=0.0):
                out = []
                for u, v in line:
                    du, dv = u - cx, v - cy; d = math.hypot(du, dv) or 1; f = max(0, k - pull / d); out.append(place(cx + du * f, cy + dv * f, high, here_))
                return out
            base = ring(1.0, .0025); rim = ring(1.0, .006, gap); a = ring(.82, .006 + lift * .65, gap); b = ring(.45, .006 + lift); mid = place(cx, cy, .006 + lift * 1.1, here_)
            n = len(line)
            for q in range(n):
                r = (q + 1) % n
                s.face([base[q], base[r], rim[r], rim[q]], GROOVE); s.face([rim[q], rim[r], a[r], a[q]], ORANGE); s.face([a[q], a[r], b[r], b[q]], ORANGE); s.face([b[q], b[r], mid], ORANGE)
    toward_back, from_above = (0, 1, 0), (0, 0, -1)
    # the spiked ridge: from the top of the great shoulder over the hump
    plates([(.000, -.055), (.120, -.105), (.260, -.095), (.295, .010), (.260, .120), (.140, .180), (.000, .140)], from_above, .085, .012, body_only=True)
    plates([(.020, 1.120), (.150, 1.080), (.270, 1.130), (.295, 1.230), (.220, 1.310), (.060, 1.290)], (0, -1, 0), .078, .016, body_only=True, loose=True)          # down the back of the hump
    # chest and belly, one mass running down from the great shoulder
    plates([(.265, 1.245), (.180, 1.215), (.040, 1.135), (-.120, 1.125), (-.240, 1.075), (-.215, .985), (-.100, .945), (-.095, .860), (-.060, .760), (.070, .755), (.110, .870), (.190, .945), (.250, 1.040), (.270, 1.150)], toward_back, .082, .012, body_only=True)
    # the small arm's forearm: from before and from above
    for way, poly in ((toward_back, [(-.462, z - .040), (-.305, z - .058), (-.292, z + .062), (-.440, z + .048)]), (from_above, [(-.462, y - .045), (-.305, y - .060), (-.292, y + .045), (-.440, y + .030)])):
        plates(poly, way, .058, .008)
    # thigh and knee on the great side, the shin on the other
    plates([(.110, knee + .110), (.215, knee + .130), (.250, knee + .020), (.195, knee - .065), (.120, knee - .005)], toward_back, .066, .015, loose=True)
    plates([(-.240, .280), (-.165, .320), (-.130, .210), (-.170, .130), (-.245, .185)], toward_back, .064, .015, loose=True)
    # spikes on the ridge
    for x, yy, tall, r in ((.075, .085, .085, .042), (.180, .060, .130, .058), (.270, .045, .120, .052), (.200, .160, .075, .038)):
        got = surface.ray_cast(Vector((x, yy, 2.0)), Vector((0, 0, -1)))
        if got[0] is None: continue
        base = tuple(got[0]); n = unit(add(tuple(got[1]), (0, .25, .5))); w = {b: v for b, v in weight_at(base).items() if "Arm" not in b and "Hand" not in b}          # the spikes ride on the trunk with their plates
        cone(sub(base, mul(n, .012)), add(base, mul(n, tall)), r, ORANGE, lambda p, w=w: w, 8, (x * .06, .012, 0))
    # the molten line down the middle of the chest
    pts = []
    for x, zz in ((.050, 1.120), (.036, 1.075), (.026, 1.030), (.012, .980), (.008, .935)):
        got = surface.ray_cast(Vector((x, -2.0, zz)), Vector((0, 1, 0)))[0]
        if got is not None: pts.append((got[0], got[1] - .026, got[2]))
    if len(pts) > 2: s.strip(curve(pts, 9), [.003, .006, .007, .007, .007, .006, .005, .004, .002], GLOW, trunk, .004)

    # ---------------------------------------------------------------- claws: three on each foot, orange
    for k, m in (("L", 1), ("R", -1)):
        fx = feet[k]; own = s.only(f"{k}_Foot")
        for d in (-.058, 0, .058):
            cone((fx + d * .9, -.110, .038), (fx + d * 1.45, -.232, .004), .033, ORANGE, own, 6, (0, -.006, .026))
    s.rough = set(range(len(s.F))); return s

P.MAKE[KIND] = build; P.PALETTE[KIND] = PALETTE; P.AS_GAME.add(KIND)
# in the game's sides (the great arm is R there): the great arm hangs low in front, the small fist is up
P.STANCE[KIND] = dict(lead=(.50, -.34, .16), leadElbow=(-.3, -.8, -.6), rear=(.12, -.80, .60), rearElbow=(-.4, .1, 1.0), pelvis=8, chest=22, turn=24, twist=20)
