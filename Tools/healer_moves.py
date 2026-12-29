"""healer_moves.py: Celeste's own key poses and her walk. A healer, no fighter: upright, feet close together, the staff beside or before her, the free hand open at her chest; she only walks.
Run by exec after play_moves.py. Counts like Pose in Assets/Game/Poses.cs (x to the enemy, y up, z to the viewer), and besides: staff = direction of the staff from its foot to its head, both = the free hand holds the staff too, so far above the other one (metres), hold = the free hand has taken up the robe.
Hands are written from her own body (ahead, up, to her right) by H(), so that they stay right whatever way she is turned."""
def H(twist, ahead, up, right):
    a = math.radians(twist); return vec(ahead * math.cos(a) - right * math.sin(a), up, ahead * math.sin(a) + right * math.cos(a))
def gentle(turn, twist, staff_hand, free_hand, **more):
    """staff_hand, free_hand: from the shoulder, in arm lengths, seen from her chest."""
    p = dict(BASE); p.update(hip=vec(0, .985), pelvis=1, turn=turn, chest=2, twist=twist, roll=0, lead=H(twist, *staff_hand), rear=H(twist, *free_hand), leadElbow=H(twist, -.25, -1, -.55), rearElbow=H(twist, -.25, -1, .55),
        leadFoot=vec(.13, 0, -.05), rearFoot=vec(-.10, 0, .07), leadKnee=H(turn, 1, 0, -.02), rearKnee=H(turn, 1, 0, .06), leadHeel=0, rearHeel=0, open=.75, staff=vec(.05, 1, .02), both=0., above=.0, lying=0., hold=0.); p.update(more); return p
CHEST = (.34, -.40, -.50)                              # the open hand lies over her heart
CALM = {
    "stand":   gentle(42, 46, (.52, -.36, -.16), CHEST, hip=vec(.02, 1.012), pelvis=1, chest=2, leadFoot=vec(.10, 0, -.05), rearFoot=vec(-.07, 0, .06)),
    "breath":  gentle(42, 47, (.52, -.34, -.16), (.36, -.38, -.49), hip=vec(.02, 1.015), pelvis=1, chest=1, leadFoot=vec(.10, 0, -.05), rearFoot=vec(-.07, 0, .06)),
    # shy: both hands on the staff before her
    "shy":     gentle(48, 50, (.56, -.34, .06), (.40, -.40, -.40), both=1., above=-.10, chest=4, rearHeel=6),
    # thrust: the staff is taken back over the shoulder, then its head is sent to the enemy
    "draw":    gentle(62, 74, (.30, -.10, .02), (.50, -.20, -.30), hip=vec(0, 1.008), pelvis=0, chest=0, staff=vec(-.08, 1, .06), leadFoot=vec(.10, 0, -.05), rearFoot=vec(-.09, 0, .07), both=1., above=-.20),
    "send":    gentle(30, 26, (.64, -.04, .10), (.30, -.42, .30), hip=vec(.07, 1.004), pelvis=3, chest=8, staff=vec(.11, 1, .04), both=1., above=-.12, leadFoot=vec(.19, 0, -.04), rearFoot=vec(-.11, 0, .07), rearHeel=7),
    # push: the staff is hugged, then shoved away with both hands, a little off balance
    "hug":     gentle(48, 50, (.34, -.34, .20), (.30, -.34, -.30), hip=vec(-.08, .95), pelvis=-3, chest=-6, staff=vec(-.05, 1, .12), both=1., above=.17, leadFoot=vec(.10, 0, -.04), rearFoot=vec(-.16, 0, .06), leadHeel=10),
    "push":    gentle(24, 20, (.82, -.16, .22), (.80, -.10, -.20), hip=vec(.15, .945), pelvis=9, chest=14, staff=vec(.11, 1, .14), both=1., above=.19, leadFoot=vec(.27, 0, -.04), rearFoot=vec(-.15, 0, .06), rearHeel=38),
    # heal: the staff goes up, the palm opens beside it, she stands on her toes
    "gather":  gentle(50, 52, (.56, -.42, .02), (.40, -.46, -.42), hip=vec(.01, 1.003), pelvis=2, chest=6, staff=vec(.04, 1, .05), leadFoot=vec(.10, 0, -.05), rearFoot=vec(-.08, 0, .07), both=1., above=.12),
    "lift":    gentle(50, 52, (.42, .72, -.10), (.70, -.02, .34), hip=vec(.02, 1.058), pelvis=-1, chest=-4, staff=vec(.10, 1, .04), leadFoot=vec(.09, 0, -.05), rearFoot=vec(-.07, 0, .06), leadHeel=12, rearHeel=14, open=1),
    # hit: she draws back behind her staff and holds on to it
    "shrink":  gentle(52, 56, (.52, -.26, .04), (.32, -.30, -.30), hip=vec(-.12, .925), pelvis=3, chest=8, staff=vec(.10, 1, .10), both=1., above=-.09, leadFoot=vec(.05, 0, -.04), rearFoot=vec(-.20, 0, .07), rearHeel=16, leadKnee=H(52, 1, 0, .22), rearKnee=H(52, 1, 0, -.18)),
    # stunned: she leans on the staff
    "lean":    gentle(50, 52, (.56, -.22, .02), (.40, -.28, -.34), hip=vec(-.02, .93), pelvis=3, chest=8, staff=vec(.10, 1, .02), both=1., above=-.09, leadKnee=H(50, 1, 0, .16), rearKnee=H(50, 1, 0, -.12)),
    # down: onto her knees with the staff, then over onto her side
    "kneel":   gentle(78, 76, (.58, -.02, -.10), (.42, -.12, -.34), hip=vec(-.05, .37), pelvis=6, chest=14, staff=vec(.12, 1, .06), both=1., above=-.09, leadFoot=vec(-.14, .02, -.52), rearFoot=vec(-.32, .02, -.44), leadHeel=80, rearHeel=80, leadKnee=vec(.35, -.9, 1), rearKnee=vec(.10, -.9, 1)),
    "tip":     gentle(88, 88, (.40, -.34, .10), (.44, .20, .10), hip=vec(-.10, .08), pelvis=-52, chest=-56, staff=vec(-.90, .30, .20), leadFoot=vec(.66, -.34, .03), rearFoot=vec(.68, -.27, -.03), leadFree=1, rearFree=1, leadHeel=50, rearHeel=50, leadKnee=vec(.3, .1, 1), rearKnee=vec(.3, .05, 1), lying=.5),
    "lie":     gentle(90, 88, (.62, -.34, .10), (.50, .34, -.06), hip=vec(-.14, -.17), pelvis=-87, chest=-85, staff=vec(-1, 0, .10), leadFoot=vec(.86, -.18, .02), rearFoot=vec(.87, -.11, -.02), leadFree=1, rearFree=1, leadHeel=50, rearHeel=50, leadKnee=vec(.2, .15, 1), rearKnee=vec(.2, 0, 1), lying=1.),
}
def stand(t): return blend(CALM["stand"], CALM["breath"], .5 + .5 * math.sin(t * 2.3))
def quiet(t, shy=0.): return blend(stand(t), CALM["shy"], shy)
def eased_(points, t):
    """Through several poses: [(time, pose)], soft at every one."""
    if t <= points[0][0]: return points[0][1]
    for (a, p), (b, q) in zip(points, points[1:]):
        if t < b: return blend(p, q, smooth((t - a) / (b - a)))
    return points[-1][1]
def act(coil, hit, wind, hold, let, t, start, end, over=.03):
    """A move of hers: softly drawn back, a short rest, then let go; the light leaves at the end of wind."""
    u = t / wind
    if u < .55: return blend(start, CALM[coil], smooth(u / .55))
    if u < .68: return CALM[coil]
    if u < 1: k = (u - .68) / .32; return blend(CALM[coil], CALM[hit], k * k * (2.2 - 1.2 * k))
    held = t - wind; out = blend(CALM[coil], CALM[hit], 1 + over * math.exp(-held * 7) * math.sin(held * 14)); return out if held < hold else blend(out, end, smooth((held - hold) / let))
ACTS = {"ranged": ("draw", "send", .38, .10, .37), "push": ("hug", "push", .34, .08, .40), "heal": ("gather", "lift", .45, .30, .75)}

class Walk:
    """Small gliding steps in any direction; a foot on the floor stays where it is. way: (x to the enemy, z to the viewer) in metres a second."""
    def __init__(s): s.phase, s.way, s.much, s.yaw = 0., vec(0, 0), 0., 0.
    def step(s, base, way, dt):
        s.way = s.way + (np.array(way, float) - s.way) * (1 - math.exp(-7 * dt)); v = float(np.linalg.norm(s.way)); s.much = min(1, v / .5)
        if v < .04: s.yaw = 0.; return base
        haste = min(1, max(0, (v - 1.1) / .6)); more = min(1, max(0, (v - 1.7) / .5)); time = .62 - .13 * haste - .07 * more - .10 * max(0, 1 - v / .9); s.phase = (s.phase + dt / time) % 1; part = .60 - .05 * haste; go = s.way * time * part / BODY.leg; p = {k: (x.copy() if hasattr(x, "copy") else x) for k, x in base.items()}
        # calm she keeps an eye on the enemy when she steps back; in a hurry she turns all the way and walks forwards
        face = math.degrees(math.atan2(s.way[1], s.way[0])); aim = 20 if s.way[0] > .3 * v and abs(face) < 60 else 42; aim = max(-20, min(75, face)) if s.way[0] > .3 * v and abs(face) > 20 else aim; near = s.much
        whole = face - p["turn"]; whole = (whole + 180) % 360 - 180; whole += 360 if whole < -150 else 0                  # the long way round if it shows us her face
        want = (aim - p["turn"]) * (1 - haste) + whole * haste; s.yaw += (want - s.yaw) * (1 - math.exp(-9 * dt)); d = s.yaw * near; p["turn"] += d; p["twist"] += d; r = math.radians(-d)
        for k in ("lead", "rear", "leadElbow", "rearElbow", "leadKnee", "rearKnee"): q = p[k]; p[k] = vec(q[0] * math.cos(r) + q[2] * math.sin(r), q[1], -q[0] * math.sin(r) + q[2] * math.cos(r))
        across = unit(vec(-s.way[1], s.way[0])); a = math.radians(p["turn"]); right = vec(-math.sin(a), math.cos(a))
        for w, off, side in (("lead", 0, -1), ("rear", .5, 1)):
            u = (s.phase + off) % 1; own = right * side * .078
            if u < part: k = .5 - u / part; up = 0.; heel = 26 * smooth((u / part - .62) / .38) * max(0, float(unit(s.way) @ vec(math.cos(a), math.sin(a))))
            else: k_ = (u - part) / (1 - part); k = smooth(k_) - .5; up = (.085 + .04 * haste) * math.sin(k_ * math.pi) * near; heel = 26 * (1 - smooth(k_ * 1.6)) * max(0, float(unit(s.way) @ vec(math.cos(a), math.sin(a))))
            f = own + go * k; p[w + "Foot"] = p[w + "Foot"] * (1 - near) + vec(f[0], up, f[1]) * near; p[w + "Heel"] = p[w + "Heel"] * (1 - near) + heel * near
        beat = math.cos((s.phase - part / 2) * 4 * math.pi); sway = math.sin((s.phase - part / 2) * 2 * math.pi + math.pi / 2)
        p["hip"] = vec(.0, .994 + .012 * beat - .008 * haste - .012 * more); p["pelvis"] += (1 + 1.5 * haste) * near; p["chest"] += 1.5 * haste * near; p["twist"] += 3.5 * sway * near; p["roll"] += 1.3 * sway * near
        ahead = unit(vec(s.way[0], 0, s.way[1])); p["lead"] = p["lead"] + ahead * (.07 * sway * near) + vec(0, .02 * beat, 0); p["staff"] = p["staff"] + ahead * (.05 + .06 * sway) * near
        p["hold"] = haste * near * max(0, 1 - abs(want - s.yaw) / 40)     # in a hurry she holds up her robe, once she has turned
        return p
