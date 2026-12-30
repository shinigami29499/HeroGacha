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
PALETTE = ["474652", "55545f", "24232c", "b9481d", "2a2530", "1a0c0a", "d6fff7", "f4822b", "efe4cc", "ffb13c"] + ["474652"] * 6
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
        for t in tris: s.face([ids[i] for i in t], colour if crease is None else crease if sum(deep[i] for i in t) / 3 > voxel * .10 else colour)
        bpy.data.objects.remove(o)
        return first

    both = lambda a, b, t: (lambda p: {a: 1 - t, b: t})
    trunk, neck = s.trunk, s.only("C_Head")
    sh = s.at("L_UpperArm"); z, y = sh[2], sh[1]; knee = s.at("L_LowerLeg")[2]; hip = s.at("L_UpperLeg")[2]

    # ---------------------------------------------------------------- trunk: hump, chest, narrow waist, hips
    body = [
        ball((.030, .075, 1.150), (.235, .160, .150), trunk, -.25),                    # the hump of the back, higher on the great side
        ball((.110, -.055, 1.095), (.165, .120, .122), trunk, .25), ball((-.098, -.065, 1.050), (.135, .108, .105), trunk, -.15),          # the two chest muscles
        ball((.015, .020, 1.000), (.200, .135, .140), trunk),
        ball((.005, -.005, .890), (.160, .125, .120), trunk), ball((.000, .000, .800), (.130, .110, .105), trunk),          # belly and waist
        ball((.000, .010, .710), (.165, .125, .095), trunk),                           # hips
        bone([((.020, .010, 1.150), .115), ((.000, -.110, 1.230), .085)], trunk),          # the neck
        bone([((.050, .050, 1.230), .070), ((.200, .040, 1.190), .080)], both("C_UpperChest", "L_Shoulder", .6)),
        bone([((-.040, .040, 1.170), .060), ((-.170, .020, 1.065), .060)], both("C_UpperChest", "R_Shoulder", .6)),
    ]
    for m in (1, -1):
        body += [ball((m * .115, .060, .995), (.095, .085, .140), trunk, m * .35)]          # the broad back under the arms
        for i, zz in enumerate((.955, .895, .840)): body.append(ball((m * .047, -.100 + i * .008, zz), (.048, .030, .032), trunk))
    # the great arm (L here)
    arm = s.arm("L"); cap = both("L_Shoulder", "L_UpperArm", .5)
    body += [ball((.215, y + .020, z + .030), (.155, .150, .145), cap, .2),
             bone([((.150, y, z), .095), ((.300, y, z), .082)], arm),
             ball((.265, y - .045, z - .010), (.085, .075, .078), arm), ball((.255, y + .055, z + .010), (.085, .072, .075), arm),          # biceps, triceps
             bone([((.295, y, z), .085), ((.385, y, z), .128), ((.455, y, z), .135), ((.545, y, z), .085)], arm),
             ball((.410, y - .050, z + .045), (.105, .085, .085), arm), ball((.420, y + .050, z - .030), (.110, .085, .085), arm)]
    # the smaller arm (R here), still a strong one
    arm = s.arm("R"); cap = both("R_Shoulder", "R_UpperArm", .5)
    body += [ball((-.170, y + .010, z - .012), (.115, .110, .108), cap),
             bone([((-.110, y, z - .010), .076), ((-.290, y, z), .058)], arm), ball((-.215, y - .022, z), (.082, .068, .074), arm),
             bone([((-.295, y, z), .060), ((-.360, y, z), .090), ((-.420, y, z), .074), ((-.480, y, z), .050)], arm)]
    # legs: heavy thighs, a knee, a calf, a thin ankle; set wide
    feet = {}
    for k, m in (("L", 1), ("R", -1)):
        leg = s.leg(k); f = s.at(f"{k}_Foot"); hx, kx, fx = m * .105, m * .175, m * .190; feet[k] = fx
        body += [bone([((hx, .005, .690), .115), ((m * .150, -.020, .545), .118), ((kx, -.045, knee + .020), .074)], leg),
                 ball((m * .140, -.040, .575), (.098, .108, .135), leg, -m * .28), ball((m * .130, .050, .600), (.095, .098, .115), leg),
                 ball((kx, -.060, knee + .005), (.078, .074, .066), leg),
                 bone([((kx, -.040, knee), .074), ((fx, .030, .190), .060), ((fx, .035, .100), .066)], leg),
                 ball((m * .183, .040, .300), (.092, .100, .118), leg),
                 bone([((fx, .035, .085), .060), ((fx, -.050, .048), .068)], s.only(f"{k}_Foot")),
                 ball((fx, -.075, .040), (.092, .082, .040), s.only(f"{k}_Foot"))]
    melt(body, .012, .42, CLAY, SHADE)
    skin_end = len(s.F)

    # ---------------------------------------------------------------- hands: a great fist and a smaller one, fingers curled under, knuckles out
    def hand(k, m, x0, size):
        own = s.only(f"{k}_Hand"); at = lambda u, v, w: (m * (x0 + u * size), y + v * size, z + w * size)          # u outwards, v back, w up
        parts = [bone([(at(-.02, 0, 0), .070 * size), (at(.11, 0, 0), .100 * size)], own), ball(at(.160, .000, .010), (.125 * size, .100 * size, .140 * size), own)]
        for i, w in enumerate((.108, .036, -.036, -.108)):
            parts.append(bone([(at(.215, .020, w), .040 * size), (at(.335, .000, w), .042 * size), (at(.360, -.105, w), .037 * size), (at(.255, -.135, w), .030 * size)], own))
        parts.append(bone([(at(.090, -.050, .115), .055 * size), (at(.180, -.140, .105), .042 * size), (at(.270, -.155, .060), .032 * size)], own))          # the thumb
        parts.append(ball(at(.265, -.058, .000), (.105 * size, .100 * size, .135 * size), own))          # the palm fills the closed fist
        parts.append(ball(at(.285, -.080, .000), (.085 * size, .085 * size, .150 * size), own))
        melt(parts, .0085 * size, .30, CLAY, SHADE)
    hand("L", 1, .545, 1.28)
    hand("R", -1, .485, .76)
    hands_end = len(s.F)

    # ---------------------------------------------------------------- the head, forward and low between the shoulders
    hy = -.175
    head = [ball((0, hy + .030, 1.285), (.082, .088, .078), neck),
            ball((0, hy - .030, 1.243), (.066, .072, .045), neck), ball((0, hy - .085, 1.248), (.043, .040, .032), neck),          # cheeks and snout
            bone([((-.004, hy - .060, 1.305), .024), ((-.070, hy - .040, 1.335), .028)], neck), bone([((.004, hy - .060, 1.305), .024), ((.070, hy - .040, 1.335), .028)], neck),          # the angry brow
            bone([((0, hy + .010, 1.215), .050), ((0, hy - .065, 1.165), .040)], neck), ball((0, hy - .070, 1.163), (.052, .036, .027), neck)]          # the lower jaw
    for m in (1, -1): head.append(bone([((m * .055, hy + .010, 1.250), .030), ((m * .048, hy - .030, 1.185), .022)], neck))
    head_first = len(s.V); melt(head, .0055, .28, CLAY, None)
    head_end = len(s.F)
    surface = BVHTree.FromPolygons([Vector(v) for v in s.V], [list(f) for f in s.F[:skin_end]])
    face_tree = BVHTree.FromPolygons([Vector(v) for v in s.V], [list(f) for f in s.F[hands_end:head_end]])

    def cone(base, tip, r, colour, weight, n=6, bend=(0, 0, 0)):
        line = curve([base, add(lerp(base, tip, .55), bend), tip], 6)
        s.pipe([(p, max(.002, r * (1 - i / 5.3)), max(.002, r * (1 - i / 5.3))) for i, p in enumerate(line)], colour, weight, n=n, up=(0, 1, 0))

    # mouth: a dark gap with a glow, teeth above and below
    def front(x, zz, lift):
        got = face_tree.ray_cast(Vector((x, -1.0, zz)), Vector((0, 1, 0)))[0]
        return (x, (got[1] if got else hy - .09) - lift, zz)
    def band(rows, colour, lift):
        """A strip over the face: rows of (x, lower z, upper z)."""
        ids = [[s.corner(front(x, lerp((a,), (b,), t)[0], lift), {"C_Head": 1}) for t in (0, .5, 1)] for x, a, b in rows]
        for p, q in zip(ids, ids[1:]):
            for i in range(2): s.face([p[i], q[i], q[i + 1], p[i + 1]], colour)
    xs = [i / 10 * .064 for i in range(-10, 11, 2)]
    band([(x, 1.183 + 9 * x * x, 1.226 + 2 * x * x) for x in xs], EMPTY, .004)
    band([(x * .80, 1.190 + 9 * x * x, 1.212 + 3 * x * x) for x in xs], GLOW, .007)
    for i, x in enumerate((-.048, -.030, -.010, .010, .030, .048)):
        long = .030 if i in (0, 5) else .017
        up, low = front(x, 1.226 + 2 * x * x, .012), front(x + .009, 1.183 + 9 * x * x, .012)
        cone(up, (up[0], up[1] - .002, up[2] - long), .010, TOOTH, neck, 4); cone(low, (low[0], low[1] - .002, low[2] + long * .8), .009, TOOTH, neck, 4)
    for m in (1, -1):          # eyes: burning wedges under the brow
        ids = [s.corner(front(m * x, zz, .009), {"C_Head": 1}) for x, zz in ((.018, 1.281), (.062, 1.300), (.056, 1.314), (.022, 1.293))]
        s.face(ids if m > 0 else ids[::-1], GLOW)
        # horns: out, up and forward
        line = curve([(m * .062, hy + .035, 1.330), (m * .150, hy + .050, 1.345), (m * .196, hy + .020, 1.415), (m * .178, hy - .035, 1.490)], 10)
        s.pipe([(p, r, r) for p, r in zip(line, (.042, .041, .038, .035, .031, .027, .022, .016, .010, .002))], HORN, neck, n=8, up=(0, 1, 0))
        cone((m * .078, hy + .010, 1.262), (m * .140, hy + .045, 1.235), .024, CLAY, neck, 5)          # ears

    for i in range(head_first, len(s.V)): s.V[i] = add((0, hy + .03, 1.22), mul(sub(s.V[i], (0, hy + .03, 1.22)), 1.12))          # a little larger, so the face reads from the camera of the fight

    # ---------------------------------------------------------------- the lines between the muscles, drawn as on the concept
    drawn_on = BVHTree.FromPolygons([Vector(v) for v in s.V], [list(f) for f in s.F[:hands_end]])
    def ink(points, way, wide=.0055):
        line = curve(points, 14); got = []
        for p in line:
            hit = drawn_on.ray_cast(Vector(p) - Vector(way) * 2.0, Vector(way))[0]
            if hit is not None: got.append(tuple(hit))
        for i, (p, q) in enumerate(zip(got, got[1:])):
            if math.dist(p, q) > .06: continue          # the ray has slipped past an edge
            side = unit(cross(sub(q, p), way)); taper = lambda k: wide * (.15 + .85 * math.sin(math.pi * (k + .3) / (len(got) - .4)))
            ids = [s.corner(add(add(c, mul(side, m * taper(k))), mul(way, -.0022)), weight_of(c)) for c, k, m in ((p, i, -1), (q, i + 1, -1), (q, i + 1, 1), (p, i, 1))]
            s.face(ids, SHADE); s.face(ids[::-1], SHADE)
    def weight_of(p):
        got = drawn_on.find_nearest(Vector(p)); f = s.F[got[2]]; return s.W[min(f, key=lambda i: math.dist(s.V[i], p))]
    ahead, astern = (0, 1, 0), (0, -1, 0); A = lambda x, zz: (x, 0, zz)
    for way in (ahead, astern):
        # the great arm: round the shoulder, between upper arm and forearm, the muscles of the forearm
        ink([A(.180, z + .120), A(.270, z + .075), A(.300, z - .010), A(.245, z - .095)], way)
        ink([A(.300, z + .060), A(.335, z), A(.305, z - .075)], way)
        ink([A(.345, z + .040), A(.420, z + .010), A(.520, z + .025)], way); ink([A(.370, z - .060), A(.450, z - .045), A(.530, z - .040)], way, .0045)
        ink([A(-.150, z + .050), A(-.215, z - .005), A(-.180, z - .085)], way, .0045)
        for m in (1, -1):          # thighs, knees, calves
            ink([A(m * .060, .640), A(m * .130, .560), A(m * .165, knee + .070)], way); ink([A(m * .200, .620), A(m * .185, .540), A(m * .195, knee + .075)], way, .0045)
            ink([A(m * .150, knee - .055), A(m * .195, .290), A(m * .185, .200)], way, .0045)
    ink([A(.000, 1.215), A(.010, 1.100), A(.000, .960), A(.000, .780)], astern, .007)          # the spine
    for m in (1, -1):
        ink([A(m * .025, 1.170), A(m * .120, 1.120), A(m * .205, 1.150)], astern); ink([A(m * .030, .990), A(m * .110, 1.040), A(m * .170, 1.060)], astern, .0045)
        ink([A(m * .150, 1.010), A(m * .100, .920), A(m * .040, .810)], astern, .0045)
    ink([A(-.215, 1.070), A(-.130, .990), A(-.060, .985)], ahead); ink([A(.215, 1.090), A(.150, 1.000), A(.110, .960)], ahead)

    # ---------------------------------------------------------------- scale plates
    def weight_at(p):
        got = surface.find_nearest(Vector(p)); f = s.F[got[2]]
        best = min(f, key=lambda i: math.dist(s.V[i], p)); return s.W[best]
    def scale(p, n, down, r, lift):
        """One plate: a low dome with a dark rim, its lower edge standing off like a roof tile."""
        d = unit(sub(down, mul(n, dot(down, n)))); side = unit(cross(n, d)); w = weight_at(p)
        shape = ((0, 1.28), (.62, 1.02), (.98, .40), (.92, -.50), (.35, -.95), (-.35, -.95), (-.92, -.50), (-.98, .40), (-.62, 1.02))          # across, down
        def put(a, b, k, high):
            q = add(p, add(mul(side, a * r * k), mul(d, b * r * k))); got = surface.find_nearest(Vector(q))[0]; q = tuple(got)
            return s.corner(add(q, mul(n, high + lift * max(-.3, b * k))), w)
        rim = [put(a, b, 1.0, .002) for a, b in shape]; edge = [put(a, b, .84, .011) for a, b in shape]; top = [put(a, b, .50, .017) for a, b in shape]; mid = put(0, .1, 1, .020)
        for i in range(len(shape)):
            k = (i + 1) % len(shape)
            s.face([rim[i], rim[k], edge[k], edge[i]], GROOVE); s.face([edge[i], edge[k], top[k], top[i]], ORANGE); s.face([top[i], top[k], mid], ORANGE)
    def inside(x, y_, poly):
        hit = False
        for (ax, ay), (bx, by) in zip(poly, poly[1:] + poly[:1]):
            if (ay > y_) != (by > y_) and x < ax + (bx - ax) * (y_ - ay) / (by - ay): hit = not hit
        return hit
    placed = []
    def plates(poly, way, r, lift=.015, down=(0, 0, -1)):
        """Scales in staggered rows over the part of the skin that the outline `poly` covers, seen along `way` (the outline is in the two other axes)."""
        axis = max(range(3), key=lambda i: abs(way[i])); a, b = [i for i in range(3) if i != axis]
        lo = min(q[1] for q in poly); hi = max(q[1] for q in poly); row = 0; v = hi
        while v >= lo:
            u = min(q[0] for q in poly) + (r * .85 if row % 2 else 0)
            while u <= max(q[0] for q in poly):
                if inside(u, v, poly):
                    o = [0, 0, 0]; o[a] = u; o[b] = v; o[axis] = -way[axis] * 2.0
                    got = surface.ray_cast(Vector(o), Vector(way))
                    if got[0] is not None:
                        p = tuple(got[0]); n = tuple(got[1])
                        if dot(n, way) > 0: n = mul(n, -1)
                        if all(math.dist(p, q) > r * .95 for q in placed): scale(p, n, down, r * (1.04 + .14 * math.sin(len(placed) * 2.4)), lift); placed.append(p)
                u += r * 1.52
            v -= r * 1.18; row += 1
    toward_back, from_above = (0, 1, 0), (0, 0, -1)
    # the spiked ridge: from the top of the great shoulder over the hump
    plates([(.020, -.075), (.180, -.135), (.340, -.110), (.385, .020), (.300, .150), (.120, .200), (.000, .140)], from_above, .040, .018, (1, -.3, -.3))
    # chest and belly, running down from the great shoulder
    plates([(.300, 1.230), (.190, 1.300), (.085, 1.180), (-.150, 1.125), (-.190, 1.055), (-.090, .990), (-.070, .860), (-.025, .760), (.060, .770), (.085, .900), (.170, 1.000), (.265, 1.085)], toward_back, .040)
    # the small arm's forearm: from before and from above
    for way, poly in ((toward_back, [(-.455, z - .040), (-.305, z - .055), (-.300, z + .060), (-.440, z + .050)]), (from_above, [(-.455, y - .045), (-.305, y - .055), (-.305, y + .045), (-.455, y + .030)])):
        plates(poly, way, .030, .012, (-1, 0, 0))
    # knee and thigh on the great side, the shin on the other
    plates([(.125, knee + .075), (.215, knee + .095), (.230, knee - .020), (.175, knee - .065), (.125, knee - .010)], toward_back, .032, .013)
    plates([(-.215, .270), (-.150, .300), (-.145, .190), (-.190, .140), (-.230, .200)], toward_back, .030, .012)
    # spikes on the ridge
    for x, yy, tall, r in ((.090, .085, .075, .038), (.190, .060, .115, .052), (.300, .045, .105, .048), (.335, -.040, .070, .036), (.205, .140, .065, .034)):
        got = surface.ray_cast(Vector((x, yy, 2.0)), Vector((0, 0, -1)))
        if got[0] is None: continue
        base = tuple(got[0]); n = unit(add(tuple(got[1]), (0, .25, .5))); w = weight_at(base)
        cone(sub(base, mul(n, .012)), add(base, mul(n, tall)), r, ORANGE, lambda p, w=w: w, 6, (x * .06, .012, 0))
    # the molten line down the middle of the chest
    pts = []
    for x, zz in ((.050, 1.135), (.038, 1.090), (.030, 1.040), (.012, .985), (.008, .940)):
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
P.STANCE[KIND] = dict(lead=(.50, -.28, -.12), leadElbow=(-.3, -.8, -.6), rear=(.12, -.80, .60), rearElbow=(-.4, .1, 1.0), pelvis=8, chest=22, turn=24, twist=20)
