"""nashira_parts.py: clothes, hair, horns, butterfly and lilies of Nashira. Run by make_nashira.py, twice: LOW = False for the grown body, LOW = True for the one of the fight.
Heights of the grown body: chin 1.45, collar 1.425 to 1.375, capelet down to 1.31, belt 1.115 to 1.005, inner skirt down to .67, outer one from .70 in front to .50 behind, cape .37, boots .205."""
U = Vector; SPOT.clear(); LENGTH.clear()
exec(compile(open(os.path.join(here, "hero_dress.py"), encoding="utf-8").read(), "hero_dress.py", "exec"))
ROUND = 32 if LOW else 64; ANGLES = np.linspace(0, math.tau, ROUND, False); turned = lambda a: (a + math.pi) % math.tau - math.pi
bump = lambda x, mid, w: math.exp(-((x - mid) / w) ** 2)
def onbody(p): return trunk((p[0], p[1], max(.985, p[2])))
onbody.region = "trunk"
def hoop_of(outer_, inner_, colours, ties, region, light=None, dark=.10):
    """ring() with its way into the small build and painted light for its outer rows. light(row, column)."""
    ties_region[0] = region; first = len(V); ring(outer_, inner_, colours, ties); n = len(outer_[0])
    if len(V) == first: return first
    for i in range(len(outer_)):
        for j in range(n): TONE[first + i * n + j] = max(0, min(1, light(i, j) if light else .5))
    for i in range(len(inner_) * n): TONE[first + len(outer_) * n + i] = dark
    return first
def thin(points, r, colour, weight, sides=4):
    """A drawn line that stays in both bodies, although it is thin."""
    global WHOLE
    old, WHOLE = WHOLE, True; tube(points, lambda t: r * (.55 + .45 * math.sin(math.pi * min(1, max(0, t)))), colour, weight, sides=sides); WHOLE = old
def curl_line(at, size, mirror, weight, r=.0034, colour="silver"):
    """A silver curl on a surface: rises from the seam in a bow, gets thinner and rolls in at its tip. at(x, y): a point of the surface in metres round its foot."""
    global WHOLE
    way = [(1.0, .02), (.86, .34), (.58, .66), (.22, .86), (-.08, .80), (-.16, .58), (.02, .46)]; old, WHOLE = WHOLE, True; tube([at(mirror * size * x, size * y) for x, y in eased([(x, y, 0) for x, y in way], 9 if LOW else 16)[:, :2]], lambda t: r * (1 - .72 * t), colour, weight, sides=4 if LOW else 6); WHOLE = old

# ---------------------------------------------------------------- trunk: the dark blouse, over it the sleeveless bodice with silver seams
ZS = np.linspace(1.0, 1.385, 14 if LOW else 28); first = len(V); loft([[around(z, a, -.001) for a in ANGLES] for z in ZS], "dark", trunk); tone(first, [ROUND] * len(ZS), lambda i, u: .42 + .16 * bump(abs(turned(math.tau * u)), .8, .3))
TOPA = lambda a: float(np.interp(math.degrees(away(a)), [0, 28, 42, 56, 70, 90, 112, 128, 144, 180], [1.372, 1.370, 1.345, 1.305, 1.268, 1.250, 1.266, 1.310, 1.356, 1.372]))
def bodice_light(z, a):
    x, f = around(z, a).x, max(0, math.cos(a)); return .46 + .30 * bump(z, 1.236, .026) * f * bump(abs(x), .050, .040) - .26 * bump(z, 1.165, .020) * f - .20 * bump(abs(x), .068, .010) * f * step(1.24, 1.18, z) + .14 * bump(abs(x), .030, .016) * f * step(1.19, 1.12, z) - .16 * step(.9, 1.8, away(a))
TT = np.linspace(0, 1, 13 if LOW else 26); T2 = (1, .5, 0); rise = lambda a, t: TOPA(a) + (1.040 - TOPA(a)) * t
hoop_of([[around(rise(a, t), a, .0048) for a in ANGLES] for t in TT], [[around(rise(a, t), a, -.003) for a in ANGLES] for t in T2], ["dress"] * (len(TT) + 3), [trunk(around(rise(a, t), a)) for t in list(TT) + list(T2) for a in ANGLES], "trunk", lambda i, j: bodice_light(rise(ANGLES[j], TT[i]), ANGLES[j]))
for s in (1, -1):
    edge_ = [around(TOPA(a) - .001, a, .0052) for a in s * np.radians(np.linspace(40, 140, 13 if LOW else 25))]; tube(edge_, .0030, "silver", trunk, sides=5)          # round the armholes
    thin([front(s * x, z, .0056) for x, z in ((.088, 1.268), (.084, 1.230), (.073, 1.190), (.064, 1.150), (.062, 1.112))], .0021, "silver", trunk)
    thin([front(s * .0, 1.300, .0056) + U((0, -.001, 0)), front(s * .012, 1.314, .0056), front(s * .026, 1.322, .0056)], .0024, "silver", trunk)          # the small point under the capelet
    if not LOW: thin([around(z, math.pi - s * x, .0056) for x, z in ((.62, 1.31), (.56, 1.24), (.50, 1.17), (.52, 1.112))], .0018, "silver", trunk)
    curl_line(lambda x, y, s=s: front(s * (.066 + x), 1.268 + y, .0056), .024, 1, trunk, .0028)
    for z in (1.166, 1.134): p = front(s * .045, z, .0050); o = front(s * .045, z, .02) - p; spark(p, o, .0125 if LOW else .0110, .0035, "silver", trunk, 4, inner=.30)

# ---------------------------------------------------------------- collar and capelet: night blue with cut edges in silver
def neck(z, r, a): return U((math.sin(a) * r, .030 - math.cos(a) * r - .5 * max(0, 1.40 - z) * max(0, math.cos(a)), z))
A = np.linspace(0, math.tau, 48 if LOW else 80, False); cut_ = lambda a: .0075 * wave(a, 12) - .010 * bump(turned(a), 0, .30)
def capelet(a, v, off=0):
    """Over the shoulders: it lies on the arms at the sides and lower in front and behind."""
    s, c = math.sin(a), math.cos(a); top = neck(1.384, .0610, a); wide = .146; z = 1.300 + .073 * abs(s) ** 2.4 + (.004 if c < 0 else 0); chest = around(1.312, a, .012); low = U((s * wide, chest.y if abs(c) > .5 else .024 - c * .098, z)); low.y = .024 - c * (.112 if c > 0 else .080) * (1 - .18 * abs(s) ** 2)
    p = top.lerp(low, v); p.z += .013 * math.sin(math.pi * v) * (.35 + .65 * abs(s)); p.y -= .006 * math.sin(math.pi * v) * max(0, c); return p + U((s, -c, .8)).normalized() * off
CV = (0, .18, .38, .58, .76, .88); scal = lambda a: .085 * wave(a, 14)
def cap_row(v, off): return [capelet(a, v * (1 - scal(a) * step(.55, 1, v)), off) for a in A]
def capew(p):
    """Chest and shoulders; the tips over the arms follow half of the arm, so that they fall when it is lowered."""
    e = .85 * step(.080, .140, abs(p[0])); w = {n: x * (1 - e) for n, x in trunk((p[0], p[1], max(1.30, p[2]))).items()}; n = f"Fix_{'L' if p[0] > 0 else 'R'}_Deltoid"; w[n] = w.get(n, 0) + e; return best4(w)
out_rows = [cap_row(v, .004) for v in CV] + [cap_row(v, .004) for v in (.945, 1.0)]; in_rows = [cap_row(v, -.001) for v in (1.0, .76, .38, 0)]
hoop_of(out_rows, in_rows, ["navy"] * 6 + ["silver"] * 2 + ["navy"] * 4, [capew(p) for r in out_rows + in_rows for p in r], "trunk", lambda i, j: .48 + .20 * math.cos(7 * A[j]) * step(1, 6, i) + .16 * bump(i, 3, 1.4) - .22 * (i == 0))
c_rows = [[neck(z, r, a) for a in A] for z, r in ((1.366, .0680), (1.384, .0600), (1.402, .0575))] + [[neck(1.4155 + cut_(a), .0578, a) for a in A], [neck(1.4215 + cut_(a), .0590, a) for a in A]]; c_in = [[neck(1.4205 + cut_(a), .0535, a) for a in A], [neck(1.385, .0520, a) for a in A]]
hoop_of(c_rows, c_in, ["navy"] * 3 + ["silver"] * 2 + ["navy"] * 2, [trunk(p) for r in c_rows + c_in for p in r], "trunk", lambda i, j: .40 + .18 * bump(turned(A[j]), .6, .4) + .1 * i)
# violet ribbon round the collar, tied in front, with two long ends
tube([neck(1.391 - .012 * max(0, math.cos(a)) ** 6, .0625 + .0050 * max(0, math.cos(a)) ** 6, a) for a in np.linspace(0, math.tau, 28, False)], .0046, "ribbon", trunk, sides=5, closed=True)
bow(U((0, -.094, 1.352)), (1, 0, -.12), (0, 0, 1), (0, -1, .25), .040, .014, .0068, "ribbon", trunk)
for k in "LR":
    name = f"Ribbon_neck{k}"; pts = RIBBONS[name][1]; WHOLE = True; strip(pts, lambda u: .0065 + .0042 * u, (0, -1, 0), "ribbon", there(along(name, pts), "trunk"), .0040); WHOLE = False

# ---------------------------------------------------------------- skirts: one ring of ten chains moves both
def small_skirt(p):
    a, b = small_trunk(U((0, 0, SKTOP))).z, small_leg(U((.09, 0, SKDEEP))).z; t = (SKTOP - p.z) / (SKTOP - SKDEEP); k = mix(min(1, max(0, t)), .95, .96, .95); return U((p.x * k, .012 + (p.y - .012) * k, a + (b - a) * t if t > 0 else small_trunk(p).z))
def skirt_w(p):
    """The trunk at the top, further down the two nearest of ten chains."""
    p = U(p); a = math.atan2(p.x, -(p.y - .010)) % math.tau; d = max(0, min(1, (SKTOP - p.z) / (SKTOP - CHAINLOW(a)))); own = step(.05, .30, d); w = {n: x * (1 - own) for n, x in trunk((p.x, p.y, max(p.z, .92))).items()}; c = a / math.tau * 10; i = int(c) % 10; f = c - int(c); r = d * 3 - .5; j = max(0, min(2, math.floor(r))); g = min(1, max(0, r - j)); n = min(2, j + 1)
    for chain_, x in ((i, 1 - f), ((i + 1) % 10, f)):
        for row, y in ((j, 1 - g), (n, g)): w[f"Cloth_Skirt_{chain_}_{row}"] = w.get(f"Cloth_Skirt_{chain_}_{row}", 0) + x * y * own
    return best4(w)
skirt_w.region = small_skirt
# short trousers and the inner skirt with a cut hem in silver
loft([[around(z, a, .001) for a in ANGLES] for z in (1.04, 1.0, .95, .90, .86, .835)], "dark", pelvis)
SA = np.linspace(-math.pi, math.pi, 66 if LOW else 132, False); hem_ = lambda a: INHEM - .014 * wave(a, 22); vs = np.r_[np.linspace(0, .90, 7 if LOW else 12), .955, 1]; low_ = (1, .90, .5, 0)
rows = [[inner(a, SKTOP + (hem_(a) - SKTOP) * v, .004) for a in SA] for v in vs]; back_rows = [[inner(a, SKTOP + (hem_(a) - SKTOP) * v, -.001) for a in SA] for v in low_]
hoop_of(rows, back_rows, ["navy"] * (len(vs) - 2) + ["silver"] * 2 + ["navy"] * 4, [skirt_w(p) for r in rows + back_rows for p in r], small_skirt, lambda i, j: .46 + .34 * math.cos(11 * SA[j]) * min(1, vs[i] * 1.5) - .20 * (1 - vs[i]) + .3 * (i >= len(vs) - 2))
# a lighter frill that looks out under the outer hem, from hip to hip round the back
FA = np.linspace(.92, math.tau - .92, 53 if LOW else 121); fr_ = lambda a, v: outer(a, HEMZ(a) + .055 - .108 * v * min(1, step(.90, 1.35, away(a)) * .75 + .25), -.005 + .011 * v * math.cos(24 * a)); FV = np.linspace(0, 1, 4 if LOW else 7); first = len(V); slab([[fr_(a, v) for a in FA] for v in FV], .0045, "sleeve", skirt_w)
if len(V) > first: n = len(FA) * len(FV); TONE.update({first + i * len(FA) + j: .40 + .32 * math.cos(24 * a) - .30 * (1 - v) for i, v in enumerate(FV) for j, a in enumerate(FA)}); TONE.update({first + n + i: .15 for i in range(n)})
# the outer skirt, open in front, lined with blue
cloth(over, np.linspace(0, 1, 12 if LOW else 24), 44 if LOW else 90, .006, lambda u, v, p: skirt_w(p), "dress", "lining", small_skirt, .0105, "silver", (0, .01, .75), lambda u, v: .48 + .30 * math.cos(8 * (.68 + (math.tau - 1.36) * u) + .6) * min(1, v * 1.4) - .22 * bump(v, .52, .14), under=lambda u, v: .40 + .25 * math.sin(16 * v + .8))
# its upper part is gathered up at both hips: three hanging folds that run out from under the belt
LOWER = lambda a: float(np.interp(away(a), [0, .10, .25, .45, .7, 1.0, 1.4, 1.8, 2.4, math.pi], [1.004, .995, .955, .905, .862, .822, .790, .786, .812, .830]))
def swag(a, t, off=0): f = step(.05, .55, away(a)); return outer(a, SKTOP - .010 + (LOWER(a) - SKTOP + .010) * t, .013 + off + f * (.017 * math.sin(math.pi * min(1, t * .92)) ** .7 + .0085 * math.cos(math.tau * 3 * t + math.pi) * step(.05, .25, t)))
WV = np.linspace(0, 1, 13 if LOW else 25); GA = np.linspace(-math.pi, math.pi, 48 if LOW else 96, False); rows = [[swag(a, t) for a in GA] for t in WV]; back_rows = [[swag(a, t, o) for a in GA] for t, o in ((.99, -.010), (.60, -.016), (0, -.008))]
hoop_of(rows, back_rows, ["dress"] * (len(WV) + 3), [skirt_w(p) for r in rows + back_rows for p in r], small_skirt, lambda i, j: .46 + .40 * math.cos(math.tau * 3 * WV[i] + math.pi) * step(.05, .4, away(GA[j])) - .10 * WV[i], .06)
# silver curls and stars over the hem
def on_over(u, v): return lambda x, y: over(u + x / 1.35, v - y / .42, .0035)
for u in (.075, .175, .285, .50, .715, .825, .925):
    v = .86; p = over(u, v, .003); o = p - over(u, v, -.01); spark(p, o, .021, .0040, "silver", skirt_w, 4, inner=.28)
    for m_ in (1, -1): curl_line(on_over(u + m_ * .016, .955), .034, m_, skirt_w)
for u in (.012, .988): p = over(u + (.030 if u < .5 else -.030), .50, .003); spark(p, p - over(u + (.030 if u < .5 else -.030), .50, -.01), .016, .0036, "silver", skirt_w, 4, inner=.28)

# ---------------------------------------------------------------- belt: brown above and below, a blue sash between, a silver crescent as buckle
AS = np.linspace(-math.pi, math.pi, 44 if LOW else 88, False); tilt = lambda a: .005 * math.sin(a) - .006 * bump(turned(a), -.25, .5)
def belt_(a, z, off): return around(z, a, .010 + off) if z >= SKTOP else outer(a, z, .013 + off)
B_ = ((1.113, .000), (1.110, .0055), (1.092, .0050), (1.088, .0020), (1.074, .0040), (1.056, .0045), (1.042, .0025), (1.039, .0075), (1.020, .0090), (1.004, .0120), (1.001, .0080)); BC = ["belt", "belt", "belt", "sash", "sash", "sash", "belt", "belt", "belt", "belt", "belt"]
rows = [[belt_(a, z + tilt(a), o) for a in AS] for z, o in B_]; back_rows = [[belt_(a, z + tilt(a), -.006) for a in AS] for z in (1.004, 1.06, 1.110)]
hoop_of(rows, back_rows, BC + ["belt"] * 3, [onbody(p) for r in rows + back_rows for p in r], "trunk", lambda i, j: (.35, .66, .44, .36, .52, .46, .30, .62, .50, .44, .2)[i] + .22 * bump(turned(AS[j]), .55, .22) + .14 * bump(turned(AS[j]), -.8, .25))
WHOLE = True; mid_ = U((.006, belt_(0, 1.060, .012).y, 1.060)); bf = lambda x, z: U((x, front(x, 1.060, .024).y - .002, z)); q = [bf(mid_.x + .0255 * math.cos(b), 1.060 + .0295 * math.sin(b)) for b in np.radians(np.linspace(52, 308, 13 if LOW else 25))]
rings = []; first = len(V)
for i, p in enumerate(q): t = i / (len(q) - 1); r = .0010 + .0100 * math.sin(math.pi * t) ** .85; o = U((p.x - mid_.x, 0, (p.z - 1.060))).normalized(); rings.append([p + o * math.cos(g) * r - o * r * .25 + U((0, -1, 0)) * math.sin(g) * min(r, .0052) for g in np.linspace(0, math.tau, 8, False)])
loft(rings, "silver", onbody); tone(first, [8] * len(q), lambda i, u: .56 + .40 * math.sin(math.tau * u + .7)); tube([bf(-.034, 1.062), bf(-.006, 1.058), bf(.020, 1.061)], .0033, "silver", onbody, sides=5); tube([bf(-.034, 1.052), bf(-.044, 1.058), bf(-.042, 1.070), bf(-.032, 1.070)], .0030, "silver", onbody, sides=5); WHOLE = False

# ---------------------------------------------------------------- cape: hangs from under the capelet, plain outside, the night sky inside
def small_cloak(p):
    a, b = small_trunk(U((0, 0, 1.0))).z, small_leg(U((.09, 0, .375))).z; k = curve(p.z, [.32, 1.0, 1.12, 1.30, 1.38], [.95, .95, .95, .93, .90]); return U((p.x * k, .014 + (p.y - .014) * curve(p.z, [.32, 1.0, 1.30, 1.38], [.95, .97, .95, .90]), small_trunk(U((0, 0, p.z))).z if p.z > 1.0 else a + (b - a) * (1.0 - p.z) / .625))
CLOAKU = np.linspace(.03, .97, 7); tie_cloak = hang("Cloak", CLOAKU, 3)
def on_shoulders(p): k = "L" if p[0] > 0 else "R"; x = .40 * step(.085, .160, abs(p[0])); return {"J_Bip_C_UpperChest": 1 - x, f"J_Bip_{k}_Shoulder": x}
def on_cloak(u, v, p):
    own = step(.10, .36, v); w = {n: x * (1 - own) for n, x in on_shoulders(p).items()}
    for n, x in tie_cloak(u, (v - CLOAKTOP) / (1 - CLOAKTOP)).items(): w[n] = w.get(n, 0) + x * own
    return best4(w)
first = len(V); cloth(cloak, (0, .06, .12, .19, .27, .36, .47, .60, .73, .86, .95) if LOW else np.linspace(0, 1, 26), 32 if LOW else 64, .006, on_cloak, "dress", "sky", small_cloak, .006, "dress", (0, -.06, .9), lambda u, v: .44 + .30 * math.cos(4.5 * math.tau * (u - .5)) * step(.12, .6, v) + .10 * v, None, lambda u, v: (u, 1 - v))
LENGTH.update({i: step(.92, .36, V[i][2]) for i in range(first, len(V))})

# ---------------------------------------------------------------- arms: the dark blouse to the wrists, over it the bell sleeves with a ribbon
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = arm(s); n_ = 20 if LOW else 28; B = np.linspace(0, math.tau, n_, False)
    def round_(x, off=0):
        r = float(np.interp(x, [.060, .085, .105, .125, .155, .19, .23, .30, .36, .40, .47, .56], [.038, .042, .0435, .042, .0365, .0345, .0335, .0325, .0315, .0315, .0315, .0305])) + off; z = float(np.interp(x, [.060, .105, .155], [1.313, 1.322, 1.330])); return [U((s * x, .022 + r * math.cos(a), z + r * math.sin(a))) for a in B]
    xs = (.060, .080, .095, .110, .126, .145, .166, .19, .215, .25, .285, .320, .345, .365, .39, .43, .47, .51, .55) if LOW else np.linspace(.060, .55, 34); first = len(V)
    loft([round_(x, .0010 * math.sin(x * 130)) for x in xs] + [round_(.566, .0022), round_(.576, .0024), round_(.578, .0005), round_(.560, -.002)], "dark", w); tone(first, [n_] * (len(xs) + 4), lambda i, u: .42 + .26 * bump(u, .30, .10) + .07 * math.sin(i * 1.9) - .1 * max(0, -math.sin(math.tau * u)))
    N = 36 if LOW else 72; AR = np.linspace(0, math.tau, N, False)
    def tie(p, v, a):
        own = step(.50, .92, v); u = a / math.tau * 3; c = int(u) % 3; f = u - int(u); r = (v - .62) / .19 - .5; j = max(0, min(1, math.floor(r))); g = min(1, max(0, r - j)); n = min(1, j + 1); o = {m: x * (1 - own) for m, x in w(p).items()}
        for i, x in ((c, 1 - f), ((c + 1) % 3, f)):
            for row, y in ((j, 1 - g), (n, g)): o[f"Cloth_Sleeve{k}_{i}_{row}"] = o.get(f"Cloth_Sleeve{k}_{i}_{row}", 0) + x * y * own
        return best4(o)
    vs = [0, .10, .22, .36, .50, .64, .78, .88, .968, 1]; rows = [(v, 0) for v in vs]; ins = [(1, -.005), (.90, -.006), (.55, -.007), (.25, -.007), (0, -.005)]
    out_ = [[sleeve(s, v, a, o) for a in AR] for v, o in rows]; in_ = [[sleeve(s, v, a, o) for a in AR] for v, o in ins]; ways = [tie(p, v, a) for (v, _), r in zip(rows + ins, out_ + in_) for a, p in zip(AR, r)]
    first = hoop_of(out_, in_, ["sleeve"] * 8 + ["silver"] + ["silver"] + ["dress"] * 5, ways, "arm", lambda i, j: .46 + .34 * math.cos(6 * AR[j] + .5) * min(1, .25 + vs[i]) - .10 * (i < 2) + .10 * math.sin(vs[i] * 21 + 3 * math.cos(AR[j])) * bump(vs[i], .35, .2), .12)
    for a in (.55, 1.65, 2.6, 3.7, 4.65, 5.75):          # small stars over the bows of the hem
        if LOW and a in (2.6, 3.7): continue
        p = sleeve(s, .87, a, .002); o = p - sleeve(s, .87, a, -.01); at_ = tie(p, .87, a); f_ = lambda q, at_=at_: at_; f_.region = "arm"; spark(p, o, .0150, .0035, "silver", f_, 4, inner=.28)
    cutt = lambda a, n=5: 1 - wave(a, n)                      # the cut frill above the ribbon, with a silver edge
    def fr2(x, r, e=0): return [U((s * (x + e * cutt(a)), .022 + math.sin(a) * r, 1.331 + math.cos(a) * r)) for a in AR]
    o_, i_ = [fr2(.256, .0455), fr2(.236, .0480), fr2(.214, .0510, .014), fr2(.206, .0518, .014)], [fr2(.207, .0480, .014), fr2(.236, .0440), fr2(.256, .0415)]
    hoop_of(o_, i_, ["dress", "dress", "silver", "silver", "dress", "dress", "dress"], [w(p) for r in o_ + i_ for p in r], "arm", lambda i, j: .50 + .24 * math.cos(5 * AR[j]) + .1 * i)
    tube(fr2(.264, .0490), .0060, "ribbon", w, sides=6, closed=True); c = RIBBONS[f"Ribbon_arm{k}_0"][1][0]; way_ = U((0, -.42, .90)); bow(U((s * .266, .022 - .0215, 1.331 + .0475)), (.25, .87, .42), (s, 0, 0), way_, .044, .017, .0080, "ribbon", there(w, "arm"))
    for i in range(2): name = f"Ribbon_arm{k}_{i}"; pts = RIBBONS[name][1]; WHOLE = True; strip([p + U((0, -.004, .008)) for p in pts], lambda u: .0065 + .0040 * u, way_, "ribbon", there(follow(name, pts), "arm"), .0040); WHOLE = False

# ---------------------------------------------------------------- legs: dark opaque tights, soft ankle boots with a low block heel
def limb(s, z, a, off=0): x, y, rx, ry = (float(np.interp(z, heights, table[:, k])) for k in range(4)); return U((s * (x + math.sin(a) * (rx + off)), y - math.cos(a) * (ry + off), z))
LN = 20 if LOW else 30; A = np.linspace(-math.pi, math.pi, LN, False)
for s in (1, -1):
    k = "L" if s > 0 else "R"; w = leg(s); X = float(np.interp(.12, heights, table[:, 0])); hipl = lambda p, f=w: pelvis(p) if p[2] > .80 else f(p); hipl.region = "pelvis"
    up_ = [[U((s * (x + rx * math.sin(a)), .002 - ry * math.cos(a), z)) for a in A] for z, x, rx, ry in ((.90, .066, .066, .084), (.85, .076, .068, .092), (.81, .081, .069, .090))]; first = len(V); loft(up_ + [[limb(s, z, a, .0015) for a in A] for z in (.77, .745)], "dark", hipl); tone(first, [LN] * 5, lambda i, u: .36)
    zs = np.linspace(.765, .165, 20 if LOW else 40); first = len(V); loft([[limb(s, z, a, .0024) for a in A] for z in zs], "dark", w); tone(first, [LN] * len(zs), lambda i, u: .34 + .44 * bump((u + .5) % 1, .57, .07) * (1 - .4 * bump(zs[i], .47, .05)) + .16 * bump((u + .5) % 1, .30, .05) - .12 * bump(zs[i], .455, .018))
    fw = lambda p, k=k: (lambda up, t: {f"J_Bip_{k}_LowerLeg": up, f"J_Bip_{k}_Foot": (1 - t) * (1 - up), f"J_Bip_{k}_ToeBase": t * (1 - up)})(step(.115, .165, p[2]), step(-.045, -.085, p[1])); fw.region = "leg"
    top = lambda a: .208 - .012 * max(0, math.cos(a)); BT = np.linspace(0, 1, 9 if LOW else 17); puff = lambda t, a: .0120 + .0035 * math.sin(t * 15 + 1.1 * math.cos(a)) * step(.12, .4, t) + .003 * t
    first = len(V); shaft = [[limb(s, top(a), a, .003) for a in A]] + [[limb(s, top(a) + (.078 - top(a)) * t, a, puff(t, a)) for a in A] for t in BT] + [[limb(s, .078, a, .002) for a in A]]; loft(shaft, "navy", fw); tone(first, [LN] * len(shaft), lambda i, u: .42 + .34 * bump((u + .5) % 1, .60, .07) + .24 * math.sin(i / len(BT) * 15) * step(.15, .4, i / len(BT)) + .20 * (i == 1))
    def hoop2(y, half, z0, z1, n=14 if LOW else 20): c, h = (z0 + z1) / 2, (z1 - z0) / 2; return [U((s * X + math.copysign(abs(math.cos(a)) ** .8, math.cos(a)) * half, y, c + math.copysign(abs(math.sin(a)) ** .8, math.sin(a)) * h)) for a in np.linspace(0, math.tau, n, False)]
    shoe = [(.074, .018, .050, .118), (.067, .033, .042, .142), (.042, .0400, .036, .154), (.012, .0405, .026, .150), (-.014, .0405, .017, .126), (-.040, .0410, .010, .100), (-.068, .0405, .005, .080), (-.094, .0350, .005, .064), (-.114, .0240, .005, .049), (-.128, .0080, .010, .034)]
    m_ = 14 if LOW else 20; YS = [r[0] for r in shoe] if LOW else np.r_[np.linspace(.074, .050, 4), np.linspace(.035, -.095, 12), np.linspace(-.106, -.128, 4)]; grab = lambda y: [float(np.interp(-y, [-r[0] for r in shoe], [r[j] for r in shoe])) for j in (1, 2, 3)]
    first = len(V); loft([hoop2(y, *grab(y)) for y in YS], "navy", fw); tone(first, [m_] * len(YS), lambda i, u: .42 + .26 * math.sin(math.tau * u) + .26 * bump(YS[i], -.078, .018) * max(0, math.sin(math.tau * u)))
    def block(ys, z0, z1, narrow, colour="navy"): first = len(V); path = [(1, y) for y in ys] + [(-1, y) for y in reversed(ys)]; loft([[U((s * X + sx * grab(y)[0] * n, y, z)) for sx, y in path] for z, n in ((z0, narrow * .92), ((z0 + z1) / 2, narrow * .95), (z1, narrow))], colour, fw); tone(first, [len(path)] * 3, lambda i, u: .22 + .10 * i)
    block((.030, .046, .062, .070), 0, .058, .96); block((-.044, -.060, -.078, -.096, -.113, -.123), 0, .015, 1.0)
    thin([limb(s, z, 0, .0165) for z in (.186, .168, .150)] + [U((s * X, y, grab(y)[2] + .0015)) for y in (-.022, -.050, -.080)], .0013, "sash", fw)          # the seam in front

# ---------------------------------------------------------------- hair: rose from ear to ear in front, night violet behind, its ends rose
def grown(first, z0=1.235, z1=1.055): LENGTH.update({i: step(z0, z1, V[i][2]) for i in range(first, len(V))})
def crowned(first): LENGTH.update({i: .85 * step(1.668, 1.722, V[i][2]) for i in range(first, len(V))})          # the rose runs into violet at the crown
def edge2(az): return deg(float(np.interp(abs(math.degrees(az)), [0, 40, 62, 82, 100, 125, 180], [46, 40, 22, 12, -6, -34, -48])))
n_ = 40 if LOW else 60; A = np.linspace(-math.pi, math.pi, n_, False); ups = np.linspace(0, 1, 8 if LOW else 12)
first = len(V); k0 = len(C); loft([[skull(az, edge2(az), -.016) for az in A]] + [[skull(az, edge2(az) + (deg(87) - edge2(az)) * t, .003) for az in A] for t in ups], "hair", HEADW, "HAIR"); tone(first, [n_] * (len(ups) + 1), lambda i, u: .34 + .20 * bump(i / len(ups), .45, .13)); TONE.update({first + n_ * (len(ups) + 1) + i: .4 for i in range(2)})
for i in range(k0, len(C)):
    q = i - k0; j = q % n_ if q < n_ * len(ups) or q >= n_ * (len(ups) + 1) else 0
    if j < n_ - 1 and abs(A[j] + A[j + 1]) / 2 < deg(78): C[i] = "rose"
rose_v = {v for f, c in zip(F[k0:], C[k0:]) if c == "rose" for v in f}; LENGTH.update({i: .85 * step(1.668, 1.722, V[i][2]) for i in rose_v})
start = len(V); mantle(-.012, .93, "hair", 21 if LOW else 37, 9 if LOW else 15, -.004); TONE.update({i: TONE[i] * .62 for i in range(start, len(V))}); c = U((0, -.08, 1.15))
crown = lambda u: min(1, .12 + 4 * u) * (1 - .97 * max(0, (u - .70) / .30) ** 1.5)
#        across, to, half width, how far the tip swings out, how high it lies
BACK = ((.03, .88, .034, -1.0, .005), (.13, .97, .042, -.8, .013), (.25, .92, .044, -.6, .006), (.375, 1.03, .046, -.35, .014), (.5, .96, .046, .2, .006), (.625, 1.03, .046, .35, .014), (.75, .92, .044, .6, .006), (.87, .97, .042, .8, .013), (.97, .88, .034, 1.0, .005))
for i, (u, v1, wide, swing, off) in enumerate(BACK):
    p = [fall_(u, .02 + (v1 - .02) * t, .001 + off * step(.10, .40, t)) + U((.032 * t * math.sin(t * 8.5 + i * 1.9) * step(.2, .6, t), .014 * math.sin(t * 8 + i * 2.3) * t, 0)) for t in np.r_[np.linspace(0, .28, 9), np.linspace(.28, 1, 9)[1:]]]; p += [p[-1] + U((swing * .022, .010, -.020)), p[-1] + U((swing * .056, .016, -.016)), p[-1] + U((swing * .078, .016, .006))]
    n = 22 if LOW else 38; first = len(V); lock(p, wide, "hair", .30, hanging(u), c, crown, n); shade(first, n, 8, lambda q, g, i=i: max(0, .42 + .38 * bump(q, .17 + .02 * math.sin(3 * g + i), .035) * (math.sin(g) > .2) + .16 * bump(q, .55, .10) * (math.sin(g) > 0) - .34 * max(0, math.cos(g)) ** 1.4 - .10 * (i % 2)))
for i, (u, v0, v1, wide, beat, swing) in enumerate(((.20, .34, 1.02, .022, .3, -1), (.44, .40, 1.08, .020, 2.2, -.7), (.58, .36, 1.07, .021, 3.6, .8), (.82, .34, 1.02, .022, 5.1, 1))):          # thinner waves over them
    p = [fall_(u, v0 + (v1 - v0) * t, .024 * step(0, .3, t) - .006) + U((.036 * math.sin(t * 7 + beat) * t, .010 * math.sin(t * 8 + beat), 0)) for t in np.linspace(0, 1, 9)]; p += [p[-1] + U((swing * .030, .008, -.012)), p[-1] + U((swing * .056, .010, .006))]
    n = 14 if LOW else 26; first = len(V); lock(p, wide, "hair", .36, hanging(u), c, full, n); shade(first, n, 8, lambda q, g: max(0, .50 + .22 * bump(q, .40, .12) - .34 * max(0, math.cos(g)) ** 1.4))
for s in (1, -1):                                        # waves that spread at her sides and turn up at their tips
    u = .03 if s < 0 else .97; g = hanging(u)
    lock([skull(s * deg(100), deg(62), -.002), skull(s * deg(96), deg(40), .009), skull(s * deg(96), deg(14), .009), skull(s * deg(99), deg(-8), .008), U((s * .133, .062, 1.510)), U((s * .140, .080, 1.440)), U((s * .150, .098, 1.390))], .034, "hair", .30, g, c, crown, 13 if LOW else 24)          # closes the side behind the ear
    for path, wide in ((((.146, .100, 1.440), (.186, .118, 1.350), (.196, .124, 1.270), (.228, .128, 1.190), (.232, .128, 1.125), (.262, .124, 1.080), (.300, .118, 1.092), (.306, .116, 1.118)), .026),
                       (((.140, .092, 1.460), (.170, .104, 1.400), (.214, .110, 1.330), (.216, .112, 1.265), (.248, .112, 1.200), (.286, .108, 1.176), (.302, .106, 1.196)), .019),
                       (((.130, .120, 1.420), (.160, .160, 1.300), (.176, .180, 1.190), (.206, .186, 1.090), (.206, .186, 1.030), (.240, .180, .990), (.272, .176, 1.004)), .026)):
        n = 16 if LOW else 28; first = len(V); lock([fall_(u, .12, -.004)] + [U((s * x, y, z)) for x, y, z in path], wide, "hair", .36, g, c, full, n); shade(first, n, 8, lambda q, g_: max(0, .46 + .26 * bump(q, .45, .12) * (math.sin(g_) > 0) - .34 * max(0, math.cos(g_)) ** 1.4))
grown(start)
ends = {n: along(n, [tuple(p) for p in q]) for n, q in LOCKS.items()}
def fringe_w(az):
    """Weights of the fringe at one angle: shared by the two nearest of the four front bones."""
    x = float(np.interp(az, (-34, -11, 11, 34), range(4))); i = min(2, int(x)); x -= i; a, b = (ends[f"Hair_lock_front{k}"] for k in (i, i + 1))
    def w(p): m = {}; [m.__setitem__(n, m.get(n, 0) + q * k) for f, k in ((a, 1 - x), (b, x)) for n, q in f(p).items()]; return best4(m)
    w.region = None; return w
# as on the sheet: broad straight locks with blunt ends down to the eyes in the middle, a gap over each eye, longer locks swept to the temples, fuller at her left; under them one closed layer
HEM = lambda az: float(np.interp(az, [-66, -52, -44, -36, -29, -23, 0, 24, 30, 36, 45, 54, 66], [1.548, 1.576, 1.606, 1.632, 1.630, 1.604, 1.596, 1.604, 1.630, 1.630, 1.602, 1.572, 1.540])); elev = lambda z: math.degrees(math.asin((z - MID.z) / SIZE.z)); start = len(V)
FA = np.linspace(-66, 66, 23 if LOW else 45); g = [[skull(deg(a), deg(74 + (elev(HEM(a)) - 74) * t), .0045 + .003 * math.sin(math.pi * t)) for a in FA] for t in np.linspace(0, 1, 6 if LOW else 10)]; it = iter([fringe_w(a) for _ in range(2) for _ in g for a in FA]); fw_ = lambda p: next(it)(p); fw_.region = None; first = len(V); slab(g, .0035, "rose", fw_, "HAIR")
if len(V) > first: TONE.update({first + i * len(FA) + j: .16 + .10 * i / len(g) for i in range(len(g)) for j in range(len(FA))})
def bang(a0, a1, tip, wide, lift, dark, sway, blunt):
    e = elev(tip); q = [skull(deg(a0 + (a1 - a0) * t ** .8 + sway * max(0, t - .6) / .4), deg(74 + (e - 74) * t), .003 + lift * (.35 + .65 * math.sin(math.pi * min(1, .1 + .72 * t)))) for t in np.linspace(0, 1, 9)]; n = 12 if LOW else 20; first = len(V)
    lock(q, wide, "rose", .22, fringe_w(a1), shape=lambda u: min(1, .45 + 1.1 * u) * (1 - (.62 if blunt else .94) * max(0, (u - (.80 if blunt else .60)) / (.20 if blunt else .40)) ** 1.5), n=n); shade(first, n, 8, lambda u, g: max(0, .46 - dark + .40 * bump(u, .50, .06) * (math.sin(g) > .3) - .34 * max(0, math.cos(g) + .1) + .06 * u))
for a0, a1, tip, wide, up_, sway, blunt in ((-2, -3, 1.571, .0185, 1, 0, 1), (5, 8, 1.575, .0170, 0, 1, 1), (-9, -14, 1.578, .0165, 0, -1, 1), (12, 18, 1.581, .0165, 1, 2, 1), (-16, -23, 1.590, .0135, 1, -3, 0), (18, 26, 1.593, .0130, 0, 3, 0),
                                            (20, 43, 1.586, .0210, 0, 2, 0), (24, 53, 1.546, .0240, 1, 3, 0), (-22, -43, 1.592, .0180, 0, -2, 0), (-28, -53, 1.556, .0200, 1, -2, 0)): bang(a0, a1, tip, wide, (.0035, .0105)[up_], (.07, 0)[up_], sway, blunt)
soft_ = lambda u: min(1, .15 + 2.2 * u) * (1 - .96 * max(0, (u - .56) / .44) ** 1.4)
for s, k in ((1, "L"), (-1, "R")):                       # the long ends of the fringe at the temples, down to the jaw; behind them one over the ear
    w = ends[f"Hair_lock_long{k}"]
    big = 1.25 if s > 0 else .92; low__ = 0 if s > 0 else .006
    for path, wide, thick in ((((44, 64, .000), (58, 42, .013), (66, 20, .016)), .0205 * big, 0), (((66, 60, .000), (76, 36, .012), (80, 14, .013)), .0225, .014)):
        q = [skull(s * deg(a), deg(e), o) for a, e, o in path] + [U((s * x, y + thick, z + low__)) for x, y, z in (((.1220, -.058, 1.566), (.1190, -.066, 1.535), (.1130, -.070, 1.502), (.1010, -.074, 1.474)) if not thick else ((.1330, -.030, 1.560), (.1310, -.034, 1.520), (.1240, -.042, 1.482), (.1130, -.050, 1.456)))]
        n = 14 if LOW else 26; first = len(V); lock(q, wide, "rose", .32, w, shape=soft_, n=n); shade(first, n, 8, lambda u, g: max(0, .46 + .36 * bump(u, .30, .05) * (math.sin(g) > .2) - .30 * max(0, math.cos(g)) + .06 * u))
    lock([skull(s * deg(88), deg(66), -.002), skull(s * deg(88), deg(46), .007), skull(s * deg(89), deg(22), .009), skull(s * deg(90), deg(0), .008), skull(s * deg(92), deg(-16), .004)], .028, "hair", .26, HEADW, shape=full, n=8 if LOW else 14)          # over the seam between rose and violet
crowned(start)

# ---------------------------------------------------------------- two slim silver horns, the butterfly on the one at her left
HORN = ((.048, .006, 1.632), (.104, .002, 1.655), (.128, .000, 1.682), (.137, -.002, 1.718), (.132, -.004, 1.754), (.115, -.006, 1.796))
WHOLE = True
for s in (1, -1):
    n = 12 if LOW else 22; q = [U((s * x, y, z)) for x, y, z in eased(HORN, n)]; first = len(V); rings = []
    for i, (p, a, b) in enumerate(frames(q)): t = i / (n - 1); r = .0205 * (1 - t ** 1.9) ** .9 * (1 + .035 * math.sin(i * (2.2 if LOW else 1.3)) * (t < .55)) + .0004; rings.append([p + a * math.cos(g) * r + b * math.sin(g) * r * .92 for g in np.linspace(0, math.tau, 8 if LOW else 12, False)])
    m_ = len(rings[0]); loft(rings, "silver", HEADW); ax = [((rings[2][j] - q[2]).normalized()) for j in range(m_)]; tone(first, [m_] * n, lambda i, u: .46 + .42 * ax[round(u * m_)].dot(U((-.35, -.75, .55))) + .05 * math.sin(i * 1.3))
at = U((.150, -.006, 1.748)); YAW = Matrix.Rotation(deg(-32), 3, "Z"); body_ = YAW @ U((.72, 0, -.42)).normalized()          # it sits on the horn and looks towards her
def wing(root, way, side, long_, wide, belly):
    """A rose wing with a dark edge: rows from the root to the tip."""
    way, side = U(way).normalized(), U(side); side = (side - way * side.dot(way)).normalized(); T_ = (0, .22, .48, .74, .92, 1) if LOW else (0, .12, .26, .42, .58, .74, .87, .96, 1); h = lambda t: wide * (.10 + .90 * math.sin(math.pi * min(1, .08 + belly * t)) ** .8); g = [[root + way * long_ * t + side * h(t) * x + way * long_ * -.10 * x * x * t for x in (-.55, -.1, .45, 1)] for t in T_]
    first = len(V); slab(g, .0026, "moth", HEADW, edge="dark", edge_r=.0030)
    if not LOW:                                          # dark veins, seen on both faces
        for j in (1, 2): tube([(g[i][j] + g[i][j - 1 if j == 1 else j + 1] * (T_[i] * .35)) / (1 + T_[i] * .35) for i in range(1, len(T_) - 1)], lambda t: .0021 - .0004 * t, "dark", HEADW, sides=4)
    if len(V) > first: TONE.update({first + i * 4 + j: .86 - .60 * T_[i] + .06 * j for i in range(len(T_)) for j in range(4)})
for f_ in (1, -1):                                        # the two wings of a side stand half open
    wing(at + U((0, -.003 * f_, .004)), YAW @ U((.10, -.50 * f_, .92)), YAW @ U((.90, -.10 * f_, .10)), .086, .044, .74); wing(at + body_ * .010 + U((0, -.003 * f_, 0)), YAW @ U((.92, -.46 * f_, .10)), YAW @ U((.15, .10 * f_, -.95)), .056, .030, .70)
    q = at + body_ * .010 + (YAW @ U((.92, -.46 * f_, .10))).normalized() * .046; tube([q + U((-.004, 0, -.014)), q + U((.008, -.004 * f_, -.030)), q + U((.010, -.006 * f_, -.044))], lambda t: .0040 * (1 - .6 * t), "dark", HEADW, sides=4)          # the tail of the hind wing
    if not LOW: tube([at - body_ * .016, at - body_ * .026 + U((0, -.006 * f_, .010)), at - body_ * .034 + U((0, -.012 * f_, .012))], .0010, "dark", HEADW, sides=4)
tube([at + body_ * x for x in (-.018, -.012, .0, .014, .030)], lambda t: .0046 * math.sin(math.pi * (.12 + .80 * t)) + .0006, "dark", HEADW, sides=6)
WHOLE = False

# ---------------------------------------------------------------- white lilies and a violet bow over her right ear
def lily(c, out, long_, turn_):
    global WHOLE
    out = U(out).normalized(); first = len(V); flower(c, out, 6, long_, long_ * .235, "lily", HEADW, curl=.62, turn_=turn_); TONE.update({i: max(.05, min(1, .22 + 1.0 * ((U(V[i]) - c) - out * (U(V[i]) - c).dot(out)).length / long_)) for i in range(first, len(V))}); ea = out.cross(U((0, 0, 1))).normalized(); eb = ea.cross(out).normalized(); WHOLE = True
    for i in range(3 if LOW else 5): a = turn_ + .5 + math.tau * i / (3 if LOW else 5); tip = c + (ea * math.cos(a) + eb * math.sin(a)) * long_ * .30 + out * long_ * .60; tube([c + out * .004, c.lerp(tip, .5) + out * long_ * .12, tip], lambda t: .0018, "belt", HEADW, sides=3); ball(tip, (.0030,) * 3, "belt", HEADW, n=6, m=5)
    WHOLE = False
lily(LILY, OUT, .064, .25); lily(LILY + U((.002, -.012, -.064)) + OUT * .004, (-.80, -.55, -.10), .036, 1.0)
bow(KNOT + U((-.004, 0, -.010)), (0, 1, .15), (0, 0, 1), (-1, -.1, 0), .054, .021, .0115, "ribbon", HEADW)
for i in range(2): name = f"Ribbon_lily_{i}"; pts = RIBBONS[name][1]; strip(pts, lambda u: .0085 + .0055 * u, (-1, -.15, 0), "ribbon", there(along(name, pts), None), .0040)
