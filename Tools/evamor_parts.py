"""evamor_parts.py: clothes and hair of the sisters Eva and Mor. Run by make_evamor.py, twice: LOW = False for the grown body, LOW = True for the one of the fight. EVA tells which of the two.
Heights of the grown body: chin 1.45, Mor's neckline 1.285, waist 1.128, Eva's hem .700, Mor's .622, knee .48, Eva's boots up to .465."""
U = Vector
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 24 if LOW else 40; ANGLES = np.linspace(0, math.tau, ROUND, False)

# ---------------------------------------------------------------- Eva: a closed coat-dress to the middle of the thigh over solid trousers, boots, gloves. Mor: a dress off the shoulders and one tail of white flame instead of legs
signed = lambda a: (a + math.pi) % math.tau - math.pi
TA = np.linspace(0, math.tau, 40 if LOW else 80, False)
if EVA:
    zs = [1.080, 1.115, 1.150, 1.180, 1.215, 1.250, 1.285, 1.312, 1.335, 1.352, 1.366, 1.378, 1.390]; first = len(V)
    loft([[around(z, a, .010 - .004 * step(1.35, 1.385, z)) for a in TA] for z in zs], "dress", trunk)
    under = [.40, .30, .18, .30, .60, .72, .66, .60, .58, .56, .50, .40, .30]
    tone(first, [len(TA)] * len(zs), lambda i, u: under[i] - .22 * abs(math.sin(math.tau * u)) ** 3 + .10 * math.cos(math.tau * u * 7 + 1) * (i < 4))
    # the flap: closes on her left, its edge runs from the throat to the shoulder and down to the sash
    edge_ = lambda z: float(np.interp(z, [1.10, 1.17, 1.24, 1.30, 1.330, 1.350, 1.372], [.040, .050, .060, .060, .054, .034, .006])); ZF = (1.10, 1.14, 1.18, 1.215, 1.25, 1.285, 1.315, 1.335, 1.352, 1.368) if LOW else np.linspace(1.10, 1.370, 22); UF = (0, .3, .6, .85, .95, 1) if LOW else np.r_[np.linspace(0, .9, 9), .95, 1]
    first = len(V); slab([[front(-.080 + (edge_(z) + .080) * u, z, .007 + .010 * min(1, u * 1.6)) for u in UF] for z in ZF], .006, "dress", trunk)
    fl = lambda z, u: float(np.interp(z, zs, under)) + (.10 if u > .8 else 0) + (.14 if u == 1 else 0); at_ = [(z, u) for z in ZF for u in UF]; [TONE.__setitem__(first + i, min(1, fl(z, u))) for i, (z, u) in enumerate(at_)]; [TONE.__setitem__(first + len(at_) + i, .05) for i in range(len(at_))]
    WHOLE = True
    for z in (1.318, 1.272, 1.226, 1.180): c = front(edge_(z) - .015, z, .0185); n = (c - U((0, .010, z))).normalized(); ball(c, (.0078, .0058, .0078), "silver", there(lambda p, q=trunk(tuple(c)): dict(q), "trunk"), n=8, m=5)
    WHOLE = False
    # stand collar with a small notch at the throat
    CA = np.linspace(0, math.tau, 28 if LOW else 56, False); notch = lambda a: .020 * math.exp(-(signed(a) / .20) ** 2); neck = lambda z, a, off: around(min(z, 1.398), a, off) + U((0, 0, z - min(z, 1.398))); first = len(V)
    ways_ = there(lambda p: trunk((0, p[1], max(1.36, p[2]))), "trunk"); rings_ = [[neck(1.374, a, .010) for a in CA], [neck(1.396, a, .013) for a in CA], [neck(1.424 - notch(a), a, .0125) for a in CA], [neck(1.425 - notch(a), a, .0085) for a in CA], [neck(1.396, a, .006) for a in CA], [neck(1.376, a, .004) for a in CA]]; frill(rings_, "dress", ways_, 0)
    if len(V) > first: tone(first, [len(CA)] * 6, lambda i, u: (.42, .60, .82, .30, .08, .05)[i] - .35 * (abs(signed(math.tau * u)) < .10))
    # the wide sash
    SZ_ = ((1.074, .013), (1.082, .0175), (1.098, .0165), (1.108, .0185), (1.122, .0170), (1.134, .0190), (1.150, .0175), (1.158, .0125)); first = len(V); loft([[around(z, a, o) for a in TA] for z, o in SZ_], "black", there(trunk, "trunk")); tone(first, [len(TA)] * len(SZ_), lambda i, u: (.2, .62, .34, .66, .36, .70, .58, .3)[i] + .10 * math.cos(math.tau * u * 5 + i))
else:
    # bare shoulders, the gathered top with its frill
    loft([[around(z, a, -.024 * step(1.366, 1.402, z)) for a in ANGLES] for z in ((1.25, 1.29, 1.315, 1.335, 1.352, 1.366, 1.380, 1.392, 1.402) if LOW else (1.24, 1.26, 1.28, 1.30, 1.32, 1.34, 1.355, 1.366, 1.376, 1.386, 1.395, 1.402))], "skin", trunk, "SKIN")
    EDGE = lambda a: 1.282 + .006 * max(0, math.cos(a)) + .004 * abs(math.sin(a)); first = len(V); zs = [1.085, 1.115, 1.145, 1.18, 1.215, 1.25]
    loft([[around(z, a, .007) for a in TA] for z in zs] + [[around(EDGE(a), a, .006) for a in TA]], "dress", trunk)
    under = [.44, .46, .30, .34, .68, .80, .74]; tone(first, [len(TA)] * 7, lambda i, u: under[i] - .20 * abs(math.sin(math.tau * u)) ** 3)
    FA = np.linspace(0, math.tau, 80 if LOW else 160, False); fw_ = 20
    frill([[around(EDGE(a) - .013, a, .009) for a in FA], [around(EDGE(a) + .004, a, .013 + .003 * math.cos(fw_ * a)) for a in FA], [around(EDGE(a) + .018, a, .016 + .005 * math.cos(fw_ * a)) for a in FA], [around(EDGE(a) + .016, a, .010 + .005 * math.cos(fw_ * a)) for a in FA], [around(EDGE(a) - .010, a, .004) for a in FA]], "frill", trunk, fw_)
    bow(CHEST, (1, 0, 0), (0, 0, 1), (0, -1, .08), .046, .017, .0080, "black", there(trunk, "trunk"))
    for k in "LR": name = f"Ribbon_chest{k}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .0075 + .0050 * u, (0, -1, 0), "black", there(along(name, pts), "trunk"))

# ---------------------------------------------------------------- skirt. Mor: one skin without an opening, a cushion closes it from below. Eva: a front and a back, open at each side for running, over solid trousers
def small_skirt(p):
    top, low = small_trunk(U((0, 0, SKTOP))).z, small_leg(U((.09, 0, RUFFLE))).z; t = (SKTOP - p.z) / (SKTOP - RUFFLE); return U((p.x * .97, .012 + (p.y - .012) * .97, top + (low - top) * t))
def on_skirt(a, z, k=1):
    """Weights: the trunk at the top, further down the two nearest of ten chains. k under 1: inside Mor's cushion, which stays with the hips."""
    d = max(0, min(1, (SKTOP - z) / (SKTOP - RUFFLE))); own = step(.05, .34, d) * step(.10, .80, k); p = cloth_line(a, z)
    w = {n: x * (1 - own) for n, x in ({"J_Bip_C_Hips": 1} if k < 1 else trunk(p)).items()}; c = (a / math.tau * 10) % 10; i = int(c); f = c - i; r = d * 3 - .5; j = max(0, min(2, math.floor(r))); g = min(1, max(0, r - j)); n = min(2, j + 1)
    for chain_, x in ((i % 10, 1 - f), ((i + 1) % 10, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    return best4(w)
PL = 16; pleat = lambda a, v: math.cos(PL * a) * v
if EVA:
    # each slit stands halfway between two chains (2 and 3, 7 and 8; written into bones.txt): the front edge goes with the chain before it, the back edge with the one behind it, and at rest the back lies two centimetres over the front
    LAP = .048; first_, last_ = math.pi / 2 - LAP, math.pi / 2 + LAP
    def tie(a, z, low, high):
        d = max(0, min(1, (SKTOP - z) / (SKTOP - RUFFLE))); own = step(.05, .34, d); w = {n: x * (1 - own) for n, x in trunk(cloth_line(a, z)).items()}; c = a / math.tau * 10; c += (max(low, min(high, c)) - c) * step(.10, .26, d); i = math.floor(c); f = c - i; r = d * 3 - .5; j = max(0, min(2, math.floor(r))); g = min(1, max(0, r - j)); n = min(2, j + 1)
        for chain_, x in ((i % 10, 1 - f), ((i + 1) % 10, f)):
            for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
        return best4({n: x for n, x in w.items() if x > 1e-6})
    TS = (0, .06, .20, .38, .58, .80, .985) if LOW else np.r_[np.linspace(0, .9, 11), .985]
    for from_, to, low, high, over_ in ((-last_, last_, -2, 2, 0), (first_, math.tau - first_, 3, 7, 1)):
        AS = np.linspace(from_, to, 37 if LOW else 73); near = lambda a: min(a - from_, to - a); lift = lambda a, z: over_ * .0095 * math.exp(-near(a) / .45) * step(SKTOP, SKTOP - .08, z); grid, ties_, light = [], [], []
        def row(z, off, l, up=lambda a: 0): grid.append([cloth_line(a, z + up(a), off(a) + lift(a, z)) for a in AS]); ties_.append([tie(a, z, low, high) for a in AS]); light.append([max(0, min(1, l(a) + (.26 * (near(a) < .03) if over_ else -.40 * (near(a) < .16)) * (z < SKTOP - .09))) for a in AS])
        for t in TS: row(SKTOP + (SKLOW - SKTOP) * t, lambda a: .004, lambda a, t=t: .54 + .30 * math.cos(FOLDS * a + .4) * min(1, .2 + t) - .30 * (t < .10))
        cut_ = len(grid) - 1 + ANGEL
        if ANGEL: row(RUFFLE + .016, lambda a: .006, lambda a: .60 + .30 * math.cos(FOLDS * a + .4)); row(RUFFLE + .014, lambda a: .010, lambda a: .85); row(RUFFLE, lambda a: .011, lambda a: .45)
        else: row(SKLOW + .003, lambda a: .0125, lambda a: .80); row((SKLOW + RUFFLE) / 2, lambda a: .019 + pleat(a, .0065), lambda a: .56 + .44 * math.cos(PL * a + .3)); row(RUFFLE, lambda a: .030 + pleat(a, .0125), lambda a: .62 + .44 * math.cos(PL * a + .3), lambda a: -.005 * math.cos(PL * a))
        it = iter([w for q in ties_ for w in q] * 2); f_ = lambda p: next(it); f_.region = small_skirt; first, k = len(V), len(C); slab(grid, .0050, "dress", f_); n_ = len(AS)
        for i in range(cut_ * (n_ - 1) * 2, (len(grid) - 1) * (n_ - 1) * 2): C[k + i] = "frill"
        for i, l in enumerate(x for q in light for x in q): TONE[first + i] = l; TONE[first + len(grid) * n_ + i] = .10
        if ANGEL and not over_:                         # her coat stands open in front over the white trousers: a wedge in the shade of the trousers with a trim on both edges
            def band_(at_, off, colour, light_):
                zs = np.linspace(SKTOP - .050, RUFFLE + .003, 8 if LOW else 15); turns = [at_(max(0, (SKTOP - .050 - z) / (SKTOP - .050 - RUFFLE))) for z in zs]
                g = [[cloth_line(a, z, off) for a in q] for q, z in zip(turns, zs)]; it_ = iter([tie(a, z, -2, 2) for q, z in zip(turns, zs) for a in q] * 2); w_ = lambda p: next(it_); w_.region = small_skirt; first_t = len(V); slab(g, .0040, colour, w_)
                for i in range(len(V) - first_t): TONE[first_t + i] = light_
            wide_ = lambda d: .030 + .30 * d
            band_(lambda d: [wide_(d) * x for x in (-1, -.5, 0, .5, 1)], .0135, "legs", .30)
            for s_ in (1, -1): band_(lambda d, s_=s_: [s_ * (wide_(d) + q) for q in (-.022, .028)], .0165, "silver", .55)
else:
    SA = np.linspace(0, math.tau, 72 if LOW else 144, False); rows, ways, col, lit = [], [], [], []
    def row(f, light, k=1, colour="dress"): rows.append([f(a) for a in SA]); ways.extend(on_skirt(a, rows[-1][j].z, k) for j, a in enumerate(SA)); col.append(colour); lit.append(light)
    def inside(z, k): return lambda a: (lambda q: U((q.x * k, .004 + (q.y - .004) * k, z)))(cloth_line(a, RUFFLE))
    fold_ = lambda t: lambda a: .62 + .50 * math.cos(FOLDS * a + .5) * min(1, .15 + 1.1 * t) - .34 * (t < .05) + .10 * (t > .95)
    for t in ((0, .06, .20, .38, .58, .80, 1) if LOW else np.linspace(0, 1, 13)): row(lambda a, z=SKTOP + (RUFFLE - SKTOP) * t: cloth_line(a, z, .004), fold_(t))
    row(lambda a: cloth_line(a, RUFFLE + .003, -.006), lambda a: .15)
    for z, k in ((.039, .97), (.052, .86), (.068, .60), (.076, .30)): row(inside(RUFFLE + z, k), lambda a, k=k: .14 + .10 * math.cos(PL * a) * (k > .8), min(.999, k), "frill")
    ways += [trunk((0, -.02, SKTOP)), on_skirt(0, RUFFLE + .074, .02)]; it = iter(ways); f_ = lambda p: next(it); f_.region = small_skirt; first = len(V)
    bands(rows, col[:-1], f_)
    for i, l in enumerate(lit):
        for j, a in enumerate(SA): TONE[first + i * len(SA) + j] = max(0, min(1, l(a)))
if EVA:                                                 # one white ribbon bow at the back with two short ends, which lie on the skirt and go with it
    c = around(1.120, math.pi, .026); knot = there(lambda p, q=trunk(tuple(c)): dict(q), "trunk"); bow(c, (1, 0, 0), (0, 0, 1), (0, 1, .10), .092, .030, .0170, "black" if ANGEL else "white", knot)
    for k in "LR": name = f"Ribbon_back{k}"; pts = RIBBONS[name][1]; strip([c + U((0, -.004, -.006))] + pts[1:], lambda u: .012 + .014 * u, (0, 1, .12), "black" if ANGEL else "white", there(along(name, pts, "J_Bip_C_Spine"), small_skirt), n=5 if LOW else 11)
else: frill([[around(z, a, o) for a in TA] for z, o in ((1.137, .009), (1.128, .0145), (1.119, .0125), (1.121, .008), (1.135, .006))], "dress", there(trunk, "trunk"), 0)      # the seam at the waist

# ---------------------------------------------------------------- arms
def bare_arm(p):
    """Way of the arm into the fight: towards the hand it takes the size of the bone, as the hand of the source does, so both meet."""
    s = 1 if p.x > 0 else -1; J, Q = [JOINT[f"J_Bip_L_{n}"] for n in ("Shoulder", "UpperArm", "LowerArm", "Hand")], [stand("L_" + n) for n in ("Shoulder", "UpperArm", "LowerArm", "Hand")]; x = abs(p.x); fore = SMALL["J_Bip_L_LowerArm"][1]
    k = curve(x, [.06, .11, .20, .33, .42, .47], [.92, .95, .95, .92, .90, fore]); k = fore if x > .47 else k; return U((s * float(np.interp(x, [j.x for j in J], [q.x for q in Q])), Q[1].y + (p.y - J[1].y) * k, Q[1].z + (p.z - J[1].z) * k))
THIN = 1 if EVA else .95
def bracer(s, w):
    """The angel's silver bracer: a smooth shell with a raised rim at both ends and one line like a feather's quill on its outer side."""
    prof = [(.392, .0385), (.396, .0450), (.408, .0455), (.414, .0420), (.46, .0400), (.51, .0375), (.538, .0370), (.544, .0405), (.556, .0410), (.560, .0350)]; B = np.linspace(0, math.tau, 16 if LOW else 32, False); first = len(V)
    loft([[U((s * x, .022 + math.sin(a) * r, 1.330 + math.cos(a) * r * (1.06 if .41 < x < .54 else 1))) for a in B] for x, r in prof], "silver", w); tone(first, [len(B)] * len(prof), lambda i, u: (.2, .7, .9, .25, .55, .62, .40, .80, .9, .2)[i] + .34 * math.cos(math.tau * u) ** 3)
    slab([[U((s * x, .022 + d, 1.330 + r * 1.06 + .0035)) for d in (-.0045 * q, 0, .0045 * q)] for x, r, q in ((.418, .042, .2), (.44, .041, 1), (.48, .039, 1.2), (.515, .037, .8), (.534, .037, .15))], .0030, "frill", w)
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = there(arm(s), bare_arm); N = 16 if LOW else 24; A = np.linspace(0, math.tau, N, False); high = lambda x: float(np.interp(x, [.055, .105, .155], [1.312, 1.322, 1.330]))
    if EVA:                                             # long narrow sleeves with a small fullness at the shoulder, a white ruffled cuff, black gloves
        wideness = lambda x: float(np.interp(x, [.055, .075, .100, .125, .160, .205, .255, .300, .345, .390, .440, .500, .545], [.040, .0475, .0515, .0505, .0455, .0420, .0400, .0385, .0375, .0385, .0365, .0325, .0300])); XS = (.055, .075, .100, .125, .155, .195, .240, .280, .310, .335, .355, .378, .410, .455, .500, .545) if LOW else np.r_[np.linspace(.055, .345, 20), np.linspace(.36, .545, 12)]; first = len(V)
        loft([[U((s * x, .022 + math.sin(a) * wideness(x) * .98, high(x) + math.cos(a) * wideness(x))) for a in A] for x in XS], "dress", w); XL = list(XS); tone(first, [len(A)] * len(XL), lambda i, u: .52 + .26 * math.cos(math.tau * u) + .16 * math.sin(XL[i] * 90 + 2 * math.cos(math.tau * u + 1)) * (XL[i] < .15 or .29 < XL[i] < .42))
        if ANGEL: bracer(s, w); continue
        B = np.linspace(0, math.tau, 32 if LOW else 72, False); n_ = 8; prof = [(.528, .0315, 0), (.540, .0345, 0), (.553, .0410, .07), (.572, .0500, .13), (.574, .0470, .13), (.556, .0360, .05), (.532, .0290, 0)]; first = len(V)
        loft([[U((s * (x + .003 * math.cos(n_ * a) * (r > .044)), .022 + math.sin(a) * r * (1 + c * math.cos(n_ * a)), 1.330 + math.cos(a) * r * (1 + c * math.cos(n_ * a)))) for a in B] for x, r, c in prof], "white", w); tone(first, [len(B)] * len(prof), lambda i, u: (.35, .55, .60, .80, .30, .12, .05)[i] + .28 * math.cos(math.tau * u * n_ + .3) * (1 < i < 5)); continue
    def round_(x):
        t = step(.36, .465, x); y, z, ry, rz = (float(np.interp(x, ARMX, ARMT[:, j])) for j in range(4)); r = float(np.interp(x, [.060, .085, .105, .125, .155, .19, .23, .30, .355, .40, .47], [.037, .041, .042, .040, .0345, .032, .031, .0290, .0272, .0275, .0240])); z0 = float(np.interp(x, [.060, .105, .155], [1.313, 1.322, 1.330]))
        thin = 1 - (1 - THIN) * step(.42, .36, x) + .055 * step(CUT - .050, CUT - .006, x) - .16 * step(CUT + .010, CUT + .036, x); cy, cz, ry, rz = .022 + (y - .022) * t, z0 + (z - z0) * t, (r + (ry - r) * t) * thin, (r + (rz - r) * t) * thin; return [U((s * x, cy + ry * math.cos(a), cz + rz * math.sin(a))) for a in A]
    loft([round_(x) for x in ((.060, .080, .100, .122, .150, .185, .225, .265, .300, .330, .350, .370, .395, .425, .455, .470, .482, .494, .507) if LOW else np.r_[np.linspace(.060, .345, 16), np.linspace(.36, .470, 8), .482, .494, .507])], "skin", w, "SKIN")
    # short puffed sleeves off the shoulder: a frilled edge, the puff, a black ribbon with a small bow, the ruffle under it
    B = np.linspace(0, math.tau, 36 if LOW else 72, False); n_ = 9; crimp = lambda a, x: 1 + x * math.cos(n_ * a)
    prof = [(.150, .036, 0), (.130, .052, .08), (.135, .054, .08), (.156, .0455, .02), (.170, .0600, .03), (.196, .0670, .025), (.222, .0640, .03), (.243, .0500, .03), (.254, .0425, .01), (.265, .0480, .05), (.288, .0600, .10), (.290, .0570, .10), (.262, .034, 0)]
    first = len(V); loft([[U((s * (x + .016), .022 + math.sin(a) * r * .95 * crimp(a, c), 1.328 - .003 * (r > .055) + math.cos(a) * r * .95 * crimp(a, c))) for a in B] for x, r, c in prof], "dress", w)
    tone(first, [len(B)] * len(prof), lambda i, u: (.2, .7, .8, .25, .62, .80, .70, .40, .2, .55, .78, .15, .05)[i] + .20 * math.cos(math.tau * u * n_ + .3) * (0 < i < 11))
    frill([[U((s * (x + .016), .022 + math.sin(a) * r, 1.327 + math.cos(a) * r)) for a in B[::2]] for x, r in ((.244, .0475), (.253, .0490), (.262, .0475), (.253, .0400))], "black", w, 0); g = lambda p, q=arm(s)((s * .269, 0, 0)): dict(q); g.region = bare_arm
    bow(U((s * .269, -.030, 1.334)), (s, 0, 0), (0, 0, 1), (0, -1, .15), .026, .010, .0060, "black", g)

# ---------------------------------------------------------------- Eva: trousers and flat knee-high boots with one white line down the front
def limb(s, z, a, off=0):
    slim_ = float(np.interp(z, [.105, .145, .19, .25, .32, .38, .44, .48, .56], [.90, .86, .90, 1.0, 1.07, 1.06, 1.0, .97, 1.0])); x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx * slim_ + off)), y - math.cos(a) * (ry * slim_ + off), z))
if EVA:
    BA = np.linspace(0, math.tau, 16 if LOW else 28, False); loft([[around(z, a, -.002) for a in BA] for z in (1.02, .96, .90, .84)], "legs", pelvis)
    for s in (1, -1):
        k = "L" if s > 0 else "R"; loft([[U((s * x + rx * math.cos(a), .002 + ry * math.sin(a), z)) for a in BA] for z, x, rx, ry in ((.90, .066, .062, .078), (.85, .076, .063, .080), (.79, .082, .064, .078))], "legs", leg(s))
        A = np.linspace(-math.pi, math.pi, 18 if LOW else 32, False); X = float(np.interp(.12, heights, table[:, 0])); ease = lambda z: .004 + .003 * math.sin(z * 95) * (z < .60); ZL = [.80, .74, .67, .60, .555, .52, .49, .465, .44, .41] if LOW else list(np.linspace(.80, .41, 18)); first = len(V)
        loft([[limb(s, z, a, ease(z)) for a in A] for z in ZL], "legs", leg(s)); tone(first, [len(A)] * len(ZL), lambda i, u: .30 + .46 * max(0, math.cos(math.tau * u - math.pi - .5 * s)) + .16 * math.sin(ZL[i] * 95) * (ZL[i] < .60))
        fw = lambda p, k=k: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.125, .175, p[2]), step(-.045, -.085, p[1])); fw.region = "leg"
        shaft = [(.440, .004), (.462, .0115), (.468, .0165), (.455, .0165), (.445, .0130), (.38, .0125), (.31, .0115), (.25, .0110), (.20, .0125), (.165, .0150), (.140, .0165), (.118, .0140)]; first = len(V)
        loft([[limb(s, z, a, o) for a in A] for z, o in shaft], "shoe", leg(s)); tone(first, [len(A)] * len(shaft), lambda i, u: (.05, .5, .85, .45, .30, .48, .52, .50, .42, .30, .50, .3)[i] + .34 * max(0, math.cos(math.tau * u - math.pi - .6 * s)))
        def hoop2(y, half, z0, z1, n=14 if LOW else 22): c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .75, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .75, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
        foot_ = [(.074, .014, .024, .120), (.064, .030, .012, .146), (.040, .0385, .008, .156), (.010, .0395, .008, .150), (-.018, .0385, .008, .124), (-.044, .0395, .008, .096), (-.068, .0400, .008, .078), (-.092, .0350, .009, .064), (-.112, .0245, .010, .050), (-.125, .0100, .014, .034)]; loft([hoop2(*r) for r in foot_], "shoe", fw)
        half = lambda y: float(np.interp(-y, [-r[0] for r in foot_], [r[1] for r in foot_])) + .0025; loft([hoop2(y, half(y), 0, .015) for y in (.076, .066, .040, .012, .006)], "black", fw); loft([hoop2(y, half(y), .003, .014) for y in (.010, -.018, -.044, -.068, -.092, -.112, -.127)], "black", fw)
        WHOLE = True; top_ = lambda y: float(np.interp(-y, [-r[0] for r in foot_], [r[3] for r in foot_])); line_ = [limb(s, z, 0, float(np.interp(z, [.118, .140, .165, .20, .25, .31, .38, .445, .455], [.0140, .0165, .0150, .0125, .0110, .0115, .0125, .0130, .0165])) + .0022) for z in (.452, .40, .34, .28, .23, .19, .160)]; line_ += [U((s * X, y, top_(y) + .0022)) for y in (-.026, -.044, -.062)]
        slab([[p + U((x, 0, 0)) for x in (-.0050, 0, .0050)] for p in eased(line_, 12 if LOW else 24)], .0030, "frill" if ANGEL else "white", there(lambda p, l=leg(s), f=fw: l(p) if p[2] > .175 else f(p), "leg")); WHOLE = False
else:
    # ------------------------------------------------------------ Mor: the tail of white flame. t from the hips (0) to the tip (1)
    def on_tail(t):
        r = max(0, min(1, t)) * SPIRITS - .5; i = max(0, min(SPIRITS - 1, math.floor(r))); g = min(1, max(0, r - i)); n = min(SPIRITS - 1, i + 1); h = step(.10, 0, t); w = {"J_Bip_C_Hips": h}
        for b, x in ((i, 1 - g), (n, g)): w[f"Spirit_{b}"] = w.get(f"Spirit_{b}", 0) + x * (1 - h)
        return best4(w)
    def flow(points, ts, wide, deep, colour, light, sides):
        """A round body along points with weights by its place on the tail."""
        fr = frames(points); it = iter([on_tail(t) for t in ts for _ in range(sides)] + [on_tail(ts[0]), on_tail(ts[-1])]); w = lambda p: next(it); w.region = None; first = len(V); G = [math.tau * q / sides for q in range(sides)]
        loft([[p + a * math.cos(g) * r + b * math.sin(g) * d for g in G] for (p, a, b), r, d in zip(fr, wide, deep)], colour, w, "HAIR")
        if len(V) > first: tone(first, [sides] * len(ts), lambda i, u: light(ts[i], u))
    n = 26 if LOW else 48; ts = np.linspace(0, 1, n); girth = lambda t: float(np.interp(t, [0, .10, .22, .34, .46, .58, .70, .80, .90, 1], [.112, .118, .104, .088, .073, .061, .052, .042, .026, .0012]))
    flow([spirit(t) for t in ts], ts, [girth(t) for t in ts], [girth(t) * .92 for t in ts], "flame", lambda t, u: .60 + .30 * math.cos(math.tau * u + 6 * t) - .34 * max(0, math.cos(math.tau * u + 6 * t + 2.6)) ** 2, 12 if LOW else 20)
    for t0, t1, way, out, r in ((.30, .62, (.9, .5, 0), .070, .030), (.46, .80, (.5, 1, .1), .080, .026), (.24, .44, (-1, .3, 0), .050, .026)):          # tongues of flame that leave the tail and turn up again
        q = np.linspace(0, 1, 9 if LOW else 16); side = U(way).normalized(); pts = [spirit(t0 + (t1 - t0) * u) + side * (girth(t0 + (t1 - t0) * u) * .75 + out * u ** 1.5) + U((0, 0, .085 * u ** 2.6)) for u in q]
        flow(pts, [t0 + (t1 - t0) * u * .8 for u in q], [r * min(1, .5 + 2 * u) * (1 - u ** 1.7) + .0008 for u in q], [r * .6 * min(1, .5 + 2 * u) * (1 - u ** 1.7) + .0008 for u in q], "flame", lambda t, u: .66 + .30 * math.cos(math.tau * u), 7 if LOW else 10)

if ANGEL:
    # ------------------------------------------------------------ breastplate over the coat: one shell with a soft ridge, its lower edge in a point over the sash
    BP = np.linspace(0, math.tau, 40 if LOW else 80, False); top_ = lambda a: 1.236 + .082 * abs(math.cos(a)) ** 1.6 - .012 * math.exp(-(signed(a) / .30) ** 2); low_p = lambda a: 1.142 - .022 * math.exp(-(signed(a) / .42) ** 2) - .010 * math.exp(-((abs(signed(a)) - math.pi) / .42) ** 2)
    ridge = lambda a: .010 * math.exp(-(signed(a) / .16) ** 2); lift_ = lambda q: .020 + .006 * math.sin(math.pi * q); HB = (0, .06, .22, .42, .62, .82, .95, 1); shell = lambda a, q, o=0: around(low_p(a) + (top_(a) - low_p(a)) * q, a, lift_(q) + ridge(a) * math.sin(math.pi * min(1, .1 + q * .8)) + o); first = len(V)
    frill([[shell(a, q) for a in BP] for q in HB] + [[shell(a, 1, -.012) for a in BP], [shell(a, 0, -.012) for a in BP]], "silver", there(trunk, "trunk"), 0)
    tone(first, [len(BP)] * (len(HB) + 2), lambda i, u: ((.30, .45, .42, .50, .72, .80, .74, .66, .1, .1)[i] + .30 * math.exp(-((signed(math.tau * u) + .10) / .10) ** 2) - .22 * math.exp(-((signed(math.tau * u) - .16) / .14) ** 2) - .26 * abs(math.sin(math.tau * u)) ** 4) if i < len(HB) else .1)
    for q in (.015, .985): tube([shell(a, q, .003) for a in BP], .0052, "frill", there(trunk, "trunk"), sides=6, closed=True)
    tube([shell(a, .36, .003) for a in BP], .0040, "frill", there(trunk, "trunk"), sides=6, closed=True)          # one level seam under the chest, as on her sheet
    # the black sash: two bands wound round the waist that cross in front
    for tilt, mid, half, off in ((.014, 1.098, .028, .034), (-.026, 1.078, .022, .041)):
        frill([[around(mid + tilt * math.sin(a) + half * q, a, off + .003 * (1 - q * q)) for a in BP] for q in (-1, -.5, 0, .5, 1)], "black", there(trunk, "trunk"), 0)
    for s in (1, -1):
        # shoulder plates like folded feathers, one over the other, over the top of the arm
        k = "L" if s > 0 else "R"; sw = there(lambda p, k=k: {f"J_Bip_{k}_Shoulder": .45, f"Fix_{k}_Deltoid": .55}, bare_arm)
        def dome(u, v): x = .056 + .100 * u; r = .046 + .024 * math.sqrt(max(0, 1 - (2 * u - 1) ** 2)); a = v * 1.75; return U((s * x, .022 + math.sin(a) * r * 1.05, 1.322 + math.cos(a) * r))          # a round plate under the feathers
        first = len(V); vs_ = np.linspace(-1, 1, 7 if LOW else 13); us_ = np.linspace(0, 1, 6 if LOW else 11); slab([[dome(u, v) for v in vs_] for u in us_], .0050, "silver", sw)
        if len(V) > first: [TONE.__setitem__(first + i * len(vs_) + j, .50 + .32 * math.cos(1.75 * v - .3 * s) - .25 * (u > .9)) for i, u in enumerate(us_) for j, v in enumerate(vs_)]
        for i, (turn_, long_, lift) in enumerate(((-.95, .100, .000), (.95, .104, .000), (-.52, .122, .006), (.52, .124, .006), (0, .140, .012))):
            def plate(t, x, turn_=turn_, long_=long_, lift=lift):
                half = .046 * (min(1, .55 + 1.6 * t)) * (1 - max(0, (t - .55) / .45) ** 2.2) + .0008; a = turn_ * (1 - .25 * t) + x * half / .066; r = .0615 + lift + .004 * (1 - x * x) + .004 * t ** 2; reach_ = .070 + 1.12 * long_ * t; return U((s * reach_, .022 + math.sin(a) * r, float(np.interp(reach_, [.078, .155], [1.318, 1.329])) + math.cos(a) * r - .012 * t * t))
            first = len(V); xs = (-1, -.5, 0, .5, 1); ts = np.linspace(0, 1, 7 if LOW else 12); slab([[plate(t, x) for x in xs] for t in ts], .0050, "silver", sw)
            if len(V) > first: [TONE.__setitem__(first + a_ * 5 + b_, .40 + .34 * t + (.20 if b_ == 2 else -.16 * abs(x))) for a_, t in enumerate(ts) for b_, x in enumerate(xs)]
        # boots: a plate for the knee with a point, two rims
        A = np.linspace(-1.25, 1.25, 7 if LOW else 13); knee = lambda x, t: limb(s, .505 - .085 * t + .022 * (1 - abs(x)) * (1 if t < .5 else -1), x * 1.25, .020 + .012 * math.sin(math.pi * t) * (1 - x * x)); first = len(V); slab([[knee(x / 1.25, t) for x in A] for t in np.linspace(0, 1, 5)], .0055, "silver", there(lambda p, k=k: {f"Fix_{k}_Knee": .5, f"J_Bip_{k}_LowerLeg": .5}, "leg"))
        for z, o in ((.405, .0145), (.165, .0175)): tube([limb(s, z - .010 * math.cos(a), a, o) for a in np.linspace(0, math.tau, 16 if LOW else 30, False)], .0052, "frill", leg(s), sides=5, closed=True)
    # ------------------------------------------------------------ wings: an arm under three rows of feathers; the outermost flight feathers end in black
    def feather(root, way, long_, wide, face_, weight, bend=.10, black=0, base=.5, rows_=None, under=0):
        """One feather: a flat leaf with a round end. face_: where its upper side looks; under: how much of it the next row covers, it is darkest there."""
        way = way.normalized(); face_ = (face_ - way * face_.dot(way)).normalized(); side = way.cross(face_).normalized(); ts = np.linspace(0, 1, rows_ or (7 if LOW else 11)) ** .85; xs = (-1, 0, 1) if LOW else (-1, -.5, 0, .5, 1)
        half = lambda t: wide * min(1, .42 + 2.4 * t) * (math.sqrt(max(0, 1 - ((t - .72) / .28) ** 2)) if t > .72 else 1) + .0006
        g = [[root + way * long_ * t + face_ * (bend * long_ * t * t - .20 * wide * x * x) + side * (half(t) * x + .05 * long_ * t * t * SIDE) for x in xs] for t in ts]; first, c = len(V), len(C); slab(g, .0048, "feather", weight, "HAIR"); n = len(xs)
        for o in (0, len(ts) * n):
            for i, t in enumerate(ts):
                for j, x in enumerate(xs): TONE[first + o + i * n + j] = max(0, min(1, base - .46 * math.exp(-max(0, t - under) / .16) + .30 * t + (.16 if x == 0 else -.34 * (x * SIDE > 0) * abs(x))))
        if black:
            for i in range(len(ts) - 1):
                if ts[i] > 1 - black - .04: C[c + i * (n - 1) * 2:c + (i + 1) * (n - 1) * 2] = ["tip"] * ((n - 1) * 2)
            C[c + (len(ts) - 1) * (n - 1) * 2:] = [("tip" if max(V[q][2] for q in f_) < g[int(np.argmax(ts > 1 - black - .04))][n // 2].z else "feather") for f_ in F[c + (len(ts) - 1) * (n - 1) * 2:]]
    for SIDE, k in ((1, "L"), (-1, "R")):
        mir = lambda p: U((p.x * SIDE, p.y, p.z)); held = lambda w: (lambda f: (setattr(f, "region", None), f)[1])(lambda p, w=w: dict(w))
        def fan(x): i = min(3, max(0, int(x))); f = min(1, max(0, x - i)); f = f * f * (3 - 2 * f); return {n: v for n, v in ((f"Wing_{k}_Fan_{i}", 1 - f), (f"Wing_{k}_Fan_{i + 1}", f)) if v > 1e-4}
        def part(t): i = min(3, max(0, int(t))); f = step(.72, 1.0, t - i) if i < 3 else 0; return {n: v for n, v in ((f"Wing_{k}_{i}", 1 - f), (f"Wing_{k}_{min(3, i + 1)}", f)) if v > 1e-4}
        both_ = lambda a, b, x: {n: a.get(n, 0) * (1 - x) + b.get(n, 0) * x for n in {**a, **b}}
        arm_ = [mir(wing(t)) for t in np.linspace(0, 4, 17)]; it = iter([w_ for t in np.linspace(0, 4, 17) for w_ in [part(t)] * 8] + [part(0), part(4)]); aw = lambda p: next(it); aw.region = None; loft([[p + a * math.cos(g) * r + b * math.sin(g) * r for g in np.linspace(0, math.tau, 8, False)] for (p, a, b), r in zip(frames(arm_), np.interp(np.linspace(0, 4, 17), [0, .6, 1, 2, 3, 4], [.034, .044, .040, .033, .022, .008]))], "feather", aw, "HAIR")
        back_, n_q = U((0, 1, .05)), len(QUILLS)
        for i, (t, way, long_, x) in enumerate(QUILLS): feather(mir(wing(t)) + U((0, .004 + .0035 * (i % 2) + .0007 * i, -.004)), mir(way), long_, .052 if t > 2 else .056, back_, held(fan(x)), bend=.07, black=(.38 if i > n_q - 8 else .24 if i > n_q - 11 else 0), base=.52, under=.44)
        for face_, d in ((1, .017), (-1, -.013)):       # the two shorter rows, on the back and on the front of the wing
            for i in range(13 if LOW else 17):
                t = .25 + 3.55 * i / (12 if LOW else 16); near_ = min(QUILLS, key=lambda q: abs(q[0] - t)); feather(mir(wing(t)) + U((0, d + .0016 * (i % 2) * face_, .004)), mir(near_[1]), near_[2] * (.50 if t < 3 else .42), .052, back_ * face_, held(both_(part(t), fan(near_[3]), .55)), bend=.05, base=.50, rows_=6 if LOW else 8, under=.42)
            for i in range(17 if LOW else 24):
                t = .10 + 3.80 * i / (16 if LOW else 23); near_ = min(QUILLS, key=lambda q: abs(q[0] - t)); feather(mir(wing(t)) + U((0, d * 1.75 + .0014 * (i % 2) * face_, .020)), mir(near_[1]), near_[2] * .25 + .020, .042, back_ * face_, held(part(t)), bend=.03, base=.56, rows_=5 if LOW else 7)

# ---------------------------------------------------------------- hair: the cap, the long hair behind, fringe and side strands
def line(az): return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
A = np.linspace(-math.pi, math.pi, 28 if LOW else 56, False); loft([[skull(az, line(az), -.016) for az in A]] + [[skull(az, line(az) + (deg(85) - line(az)) * t, .004) for az in A] for t in np.linspace(0, 1, 7 if LOW else 11)], "hair", HEADW, "HAIR")
mantle(-.012, .92, "deep", 19 if LOW else 37, 8 if LOW else 14, -.004)
#        across, from, to, half width, how far the tip swings out, how high it lies
BACK = (((.09, .02, .80, .034, -1.0, .006), (.20, .0, .97, .044, -.7, .011), (.36, .0, .84, .046, -.4, .006), (.50, .0, 1.0, .048, .3, .013), (.65, .0, .87, .046, .5, .006), (.80, .0, .94, .044, .7, .011), (.91, .02, .77, .034, 1.0, .006)) if EVA else
        ((.085, .02, .84, .040, -.8, .006), (.18, .0, .97, .050, -.5, .012), (.34, .0, .86, .054, -.3, .006), (.50, .0, 1.0, .056, .15, .014), (.66, .0, .90, .054, .3, .006), (.82, .0, .95, .050, .5, .012), (.915, .02, .80, .040, .8, .006)))
def burn(rows, sides=8, start=.62):
    """The strand made last: its end turns from hair into white flame, in two steps of colour."""
    k = len(C) - 2 * sides - (rows - 1) * sides
    for a in range(rows - 1):
        t = a / (rows - 1)
        for i in range(k + a * sides, k + (a + 1) * sides): C[i] = "flame" if t > start + .16 else "ember" if t > start else C[i]
    for i in range(len(C) - sides, len(C)): C[i] = "flame"
crown = lambda u: min(1, .12 + 4 * u) * (1 - max(0, (u - .72) / .28) ** 1.6)          # the strands are wide soon after the crown and cover the cap
for i, (u, v0, v1, wide, swing, off) in enumerate(BACK):
    size = .034 if EVA else .028; turn_ = (.0, .9, .2, 1.1, .3, .8, .1)[i]; p = [fall_(u, v0 + (v1 - v0) * t, .003 + off * step(.10, .40, t) + (.009 if .1 < u < .9 else -.004) * step(0, .06, t) * step(.42, .24, t)) + U((size * curl(t, turn_), size * .5 * curl(t, turn_ + 1.2), 0)) for t in np.r_[np.linspace(0, .28, 9), np.linspace(.28, 1, 8)[1:]]]
    p += [p[-1] + U((swing * .016, .012, -.012)), p[-1] + U((swing * (.052 if EVA else .040), .020, .004 if EVA else -.030))] + ([] if EVA else [p[-1] + U((swing * .030 + .012 * math.sin(i * 2.1), .046, -.052)), p[-1] + U((swing * .058, .070, -.030))]); first = len(V); rows_ = 24 if LOW else 40; lock(p, wide, "hair", .32, hanging(u), U((0, -.08, 1.15)), crown, rows_)
    for r in range(rows_):                              # the painted light follows the wave
        for q in range(first + r * 8, first + r * 8 + 8): TONE[q] = max(0, min(1, TONE[q] + .30 * curl(r / (rows_ - 1), turn_ + .8)))
    if not EVA: burn(rows_)
def waved(points, turn_, size=.020): return [p + U((size * curl(j / (len(points) - 1), turn_), 0, 0)) for j, p in enumerate(points)]
for s in (1, -1):                                       # looser strands at the sides: Eva's turn up at the tips, Mor's fall wide over the arms
    u = .03 if s < 0 else .97; g = hanging(u); c = U((0, -.08, 1.15))
    lock([skull(s * deg(96), deg(26), -.010), skull(s * deg(97), deg(8), .003), U((s * .137, .046, 1.520)), U((s * .130, .056, 1.440)), U((s * .138, .056, 1.365)), U((s * .150, .046, 1.300)), U((s * .154, .036, 1.255))], .038, "hair", .34, g, c, full, 12 if LOW else 24)          # from behind the ear over the shoulder: joins the front strands and the long hair
    if EVA:
        lock(waved([fall_(u, .10, -.004), fall_(u, .30, .006), U((s * .160, .096, 1.300)), U((s * .178, .100, 1.215)), U((s * .204, .100, 1.165)), U((s * .246, .098, 1.182))], s * .9), .032, "hair", .34, g, c, full, 11 if LOW else 22)
        lock(waved([fall_(u, .14, -.004), U((s * .158, .070, 1.400)), U((s * .166, .072, 1.350)), U((s * .190, .070, 1.312)), U((s * .232, .064, 1.330))], s * .9), .026, "deep", .34, g, c, full, 9 if LOW else 18)
    else:
        lock(waved([fall_(u, .10, -.004), fall_(u, .30, .006), U((s * .172, .104, 1.290)), U((s * .198, .116, 1.200)), U((s * .190, .122, 1.125)), U((s * .200, .124, 1.045)), U((s * .222, .122, .965)), U((s * .262, .112, .945))], s * .9), .038, "hair", .34, g, c, full, 15 if LOW else 28); burn(15 if LOW else 28)
        lock(waved([fall_(u, .14, -.004), U((s * .160, .084, 1.400)), U((s * .172, .092, 1.310)), U((s * .196, .098, 1.225)), U((s * .198, .100, 1.150)), U((s * .216, .094, 1.075)), U((s * .250, .084, 1.055))], s * .9), .030, "deep", .34, g, c, full, 13 if LOW else 24); burn(13 if LOW else 24)

FR = [along(n, LOCKS[n]) for n in ("Hair_lock_front0", "Hair_lock_front1", "Hair_lock_front2")]
# long and short locks in turn, as on the sheets: one tuft between the eyes, thin tips over the brows, and an outer lock at each side that bends in to the cheek
FRINGE = ((((-2, 1.704), (-36, 1.690), (-62, 1.640), (-76, 1.560), (-74, 1.478)), .028, .020, .02, 1, 0), (((-2, 1.706), (-28, 1.688), (-50, 1.640), (-63, 1.580), (-66, 1.515)), .027, .0155, 0, 1, 0), (((-1, 1.706), (-20, 1.686), (-37, 1.640), (-47, 1.590), (-50, 1.548)), .025, .0110, .06, 1, 0),
          (((-1, 1.706), (-13, 1.684), (-24, 1.636), (-31, 1.582), (-37, 1.526)), .028, .0145, 0, 1, 0), (((0, 1.704), (-7, 1.678), (-14, 1.634), (-18, 1.590), (-20, 1.556)), .022, .0080, .06, 1, 1), (((0, 1.704), (-2, 1.678), (-4, 1.630), (-3, 1.572), (2, 1.508)), .026, .0125, 0, 1, 1),
          (((1, 1.704), (6, 1.678), (11, 1.634), (15, 1.590), (18, 1.552)), .023, .0070, .06, -1, 1), (((1, 1.706), (14, 1.684), (25, 1.636), (32, 1.584), (34, 1.532)), .028, .0135, 0, -1, 2), (((2, 1.706), (22, 1.686), (39, 1.640), (49, 1.590), (53, 1.545)), .025, .0105, .06, -1, 2),
          (((2, 1.706), (30, 1.688), (52, 1.640), (65, 1.578), (69, 1.510)), .027, .0155, 0, -1, 2), (((2, 1.704), (38, 1.690), (64, 1.640), (78, 1.560), (76, 1.474)), .028, .020, .02, -1, 2)) if EVA else \
         ((((8, 1.704), (-30, 1.690), (-59, 1.642), (-75, 1.562), (-73, 1.474)), .029, .020, 0, 1, 0), (((8, 1.706), (-23, 1.688), (-48, 1.644), (-62, 1.585), (-66, 1.522)), .027, .0155, .02, 1, 0), (((8, 1.706), (-15, 1.686), (-34, 1.642), (-45, 1.592), (-49, 1.550)), .026, .0110, .06, 1, 0),
          (((8, 1.706), (-7, 1.684), (-20, 1.638), (-28, 1.584), (-33, 1.530)), .029, .0145, 0, 1, 0), (((8, 1.704), (0, 1.678), (-8, 1.634), (-13, 1.592), (-15, 1.560)), .022, .0080, .06, 1, 1), (((8, 1.704), (4, 1.678), (0, 1.630), (-1, 1.574), (4, 1.514)), .026, .0125, 0, 1, 1),
          (((9, 1.704), (13, 1.678), (16, 1.634), (19, 1.592), (21, 1.556)), .023, .0070, .06, -1, 1), (((9, 1.706), (21, 1.684), (31, 1.638), (37, 1.586), (39, 1.534)), .029, .0135, 0, -1, 2), (((9, 1.706), (28, 1.686), (44, 1.642), (54, 1.592), (57, 1.546)), .026, .0105, .06, -1, 2),
          (((10, 1.706), (35, 1.688), (56, 1.642), (68, 1.580), (71, 1.514)), .027, .0155, .02, -1, 2), (((10, 1.704), (42, 1.690), (67, 1.642), (80, 1.562), (78, 1.470)), .029, .020, 0, -1, 2))
for pts, wide, lift, dark, side, i in FRINGE: sweep(pts, wide, FR[i], lift, end=.0005, dark=dark, side=side)
long_ = lambda u: min(1, .04 + 2.6 * u) * (1 - max(0, (u - .45) / .55) ** 1.4)
for s, k in ((1, "L"), (-1, "R")):                      # long strands before the ears, down to the chest
    name = f"Hair_lock_long{k}"; w = along(name, LOCKS[name]); end = [U((s * .092, -.105, 1.262)), U((s * .112, -.102, 1.225))] if EVA else [U((s * .088, -.108, 1.258)), U((s * .104, -.108, 1.205)), U((s * .092, -.106, 1.165))]
    lock([skull(s * deg(58), deg(46), -.010), skull(s * deg(74), deg(22), .014), U((s * .133, -.026, 1.545)), U((s * .134, -.024, 1.490)), U((s * .126, -.048, 1.430)), U((s * .098, -.078, 1.375)), U((s * .106, -.096, 1.318))] + end, .028, weight=w, shape=long_, n=15 if LOW else 28)
    lock([skull(s * deg(80), deg(36), -.010), skull(s * deg(86), deg(12), .012), U((s * .140, .010, 1.520)), U((s * .130, .010, 1.440)), U((s * .128, -.018, 1.370)), U((s * .138, -.034, 1.310))], .030, "deep", weight=w, shape=long_, n=10 if LOW else 18)

# ---------------------------------------------------------------- Eva's white ruffled band over the head; both: a black bow at each side
def over(phi, r, y): t = math.radians(phi); return U((MID.x + math.sin(t) * (SIZE.x + r), MID.y - .022 + y + .030 * (abs(phi) / 80) ** 2, MID.z + math.cos(t) * (SIZE.z + r)))
P_ = np.linspace(-58, 58, 53 if LOW else 121); tall_ = lambda p: min(1, (60 - abs(p)) / 20) ** .6; scallop = lambda p: abs(math.cos(math.radians(p) * 180 / 116 * 6.5))
for way_, high, wide_ in ((-1, .005, .036), (1, .017, .036)) if EVA and not ANGEL else ():           # the front frill lies on the hair, the one behind it rises a little and leans back
    first = len(V); g = [[over(p, .012 + high * tall_(p) * math.sin(v * math.pi / 2) * (.70 + .30 * scallop(p) ** .7), way_ * (.003 + wide_ * tall_(p) * v * (.74 + .26 * scallop(p) ** .7))) for p in P_] for v in ((0, .55, 1) if LOW else (0, .3, .6, .85, 1))]
    slab(g, .0045, "white", HEADW); n = len(P_); m_ = len(g); [TONE.__setitem__(first + q, .45 + .45 * (q // n) / (m_ - 1) * (.4 + .6 * scallop(P_[q % n]))) for q in range(n * m_)]
if EVA and not ANGEL: tube([over(p, .009, 0) for p in P_[::3 if LOW else 4]], .0080, "white", HEADW, sides=6)
for s in (1, -1) if not ANGEL else ():
    c = skull(s * deg(84), deg(17), .029); out = U((s * .93, -.36, .10)).normalized(); side = out.cross(U((0, 0, 1))).normalized(); size = .044 if EVA else .047
    bow(c, side, (0, 0, 1), out, size, .0175, .0105, "black", HEADW)
    for d in (1, -1): strip([c + side * d * .005, c + side * d * .016 + out * .010 + U((0, 0, -.034)), c + side * d * .026 + out * .014 + U((0, 0, -.068 if EVA else -.078))], lambda u: .008 + .005 * u, out, "black", HEADW, n=4 if LOW else 9)
