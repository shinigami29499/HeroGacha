"""plain_parts.py: the plain closed suit and boots of the bases (Tools/make_plain.py). Run twice by dress(), as every parts file: LOW = False for the grown body, LOW = True for the one of the fight.
Places are those of the grown body (the space before the sizes of the fight). The two figures differ here only in the outline of the trunk: a woman has a clear but modest curve at chest and hips, a man runs straighter.
Adults in working dress: the suit is closed from the neck to the boots."""
N = 20 if LOW else 40
hill = lambda x, mid, wide: math.exp(-((x - mid) / wide) ** 2)
MAN = STANDARD == "male"

# height: half width, front (y), back (y)
TRUNK = ([(.838, .058, -.045, .045), (.868, .124, -.068, .076), (.910, .132, -.080, .084), (.960, .114, -.084, .068), (1.020, .098, -.088, .046), (1.080, .097, -.094, .034),
          (1.140, .104, -.096, .038), (1.195, .113, -.096, .044), (1.245, .118, -.096, .052), (1.290, .120, -.090, .062), (1.330, .112, -.074, .064), (1.362, .078, -.054, .060), (1.386, .046, -.026, .056)] if MAN else
         [(.838, .058, -.045, .045), (.868, .124, -.072, .086), (.912, .137, -.084, .098), (.962, .119, -.088, .076), (1.022, .086, -.088, .042), (1.080, .080, -.092, .030),
          (1.140, .089, -.092, .036), (1.195, .097, -.090, .044), (1.245, .101, -.088, .050), (1.290, .106, -.082, .060), (1.330, .101, -.068, .060), (1.362, .070, -.050, .058), (1.386, .040, -.024, .055)])

def ring(z):
    zs = [r[0] for r in TRUNK]; w, f, b = (float(np.interp(z, zs, [r[i] for r in TRUNK])) for i in (1, 2, 3)); c, d = (f + b) / 2, (b - f) / 2; out = []
    for a in np.linspace(0, math.tau, N, False):
        s, k = math.sin(a), -math.cos(a)                                      # a = 0 is the front
        x = w * math.copysign(abs(s) ** .85, s); y = c + d * math.copysign(abs(k) ** .85, k)
        if k < 0:
            if MAN: y -= .005 * hill(abs(x), .050, .045) * hill(z, 1.255, .035)
            else: y -= .028 * hill(abs(x), .046, .032) * hill(z, 1.240, .034) * min(1, -k * 1.4)
        out.append((x, y, z))
    return out

heights = np.unique(np.r_[[r[0] for r in TRUNK], np.linspace(1.20, 1.29, 6 if LOW else 12)])
loft([ring(z) for z in heights], "suit", pelvis)

def round_(c, rx, ry, turn=(1, 0, 0), over=(0, 1, 0), n=None):
    c, u, v = Vector(c), Vector(turn), Vector(over); n = n or (14 if LOW else 24)
    return [c + u * (rx * math.cos(a)) + v * (ry * math.sin(a)) for a in np.linspace(0, math.tau, n, False)]

for s in (1, -1):
    # legs: (height, half width, half depth, middle y)
    at = [(.905, .044, .056, -.002), (.860, .053, .066, -.002), (.780, .058, .065, .001), (.680, .052, .056, .004), (.580, .042, .046, .008), (.510, .037, .040, .010), (.482, .038, .040, .011),
          (.440, .040, .044, .018), (.390, .041, .046, .022), (.320, .036, .040, .027), (.240, .030, .033, .031), (.150, .027, .029, .036), (.105, .027, .029, .038)]
    loft([round_((s * .083, y, z), rx, ry) for z, rx, ry, y in at], "suit", leg(s))
    # boots: a shaft to below the knee, then the foot as a rounded wedge with a flat sole
    shaft = [(.370, .048, .053, .023), (.352, .047, .052, .024), (.300, .042, .047, .028), (.220, .037, .041, .032), (.140, .036, .040, .035), (.095, .037, .044, .034), (.060, .038, .048, .030)]
    loft([round_((s * .083, y, z), rx, ry) for z, rx, ry, y in shaft], "boot", leg(s))
    foot = [(.082, .022, .028), (.072, .034, .055), (.040, .040, .075), (.000, .042, .070), (-.045, .044, .056), (-.085, .043, .046), (-.110, .036, .036), (-.126, .018, .022)]          # (y, half width, height)
    def shoe(y, w, h, low=.014):
        pts = []
        for a in np.linspace(0, math.tau, 14 if LOW else 24, False):
            x, z = math.cos(a), math.sin(a)
            pts.append((s * .083 + w * math.copysign(abs(x) ** .7, x), y, low + (h - low) * z ** .8 if z > 0 else low))
        return pts
    loft([shoe(y, w, h) for y, w, h in foot], "boot", leg(s))
    rim = [(s * .083 + w * 1.05, y) for y, w, h in foot] + [(s * .083 - w * 1.05, y) for y, w, h in reversed(foot)]
    loft([[(x, y, z) for x, y in rim] for z in (0, .016)], "sole", leg(s))
    # arms: (along x, half depth, half height)
    arm_ = [(.082, .040, .040), (.105, .043, .044), (.150, .038, .038), (.220, .033, .033), (.300, .028, .028), (.350, .027, .027), (.400, .032, .031), (.450, .031, .029), (.520, .025, .023), (.588, .022, .018)]
    loft([round_((s * x, .022, 1.331), ry, rz, (0, 1, 0), (0, 0, 1)) for x, ry, rz in arm_], "suit", arm(s))
    ball((s * .105, .022, 1.328), (.047, .045, .045), "suit", arm(s), n=12 if LOW else 20, m=8 if LOW else 12)
