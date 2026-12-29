"""play_moves.py: plays the moves of the fight on a built hero in Blender, without Unity. Run by exec after a builder (needs JOINT, SMALL, rig, hero_view.py).
The key poses are read out of Assets/Game/Poses.cs; the bones are set by the same sums as Poser.Apply, the helper bones as in Joints.Fit, the cloth as in Cloth.cs.
Everything here counts like Unity, seen from the hero: x to her right, y up, z ahead. She faces the enemy on the right of the screen, her left side leads and we stand at her right."""
import re
GAME = os.path.join(here, "..", "Assets", "Game")
TO = np.array([[-1, 0, 0], [0, 0, -1], [0, 1, 0]], float)                       # from there into Blender, where she looks to -Y
vec = lambda *q: np.array(q, float)
def unit(v): n = np.linalg.norm(v); return v / n if n > 1e-9 else v * 0
def cross(a, b): return np.array((a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]))          # np.cross for two vectors, many times faster
def spin(axis, deg_):
    a = unit(np.asarray(axis, float)); t = math.radians(deg_); k = np.array([[0, -a[2], a[1]], [a[2], 0, -a[0]], [-a[1], a[0], 0]]); return np.eye(3) + math.sin(t) * k + (1 - math.cos(t)) * k @ k
def look(ahead, up):
    z = unit(np.asarray(ahead, float)); x = unit(cross(up, z)); return np.array((x, cross(z, x), z)).T
def angle_of(r): return math.degrees(math.acos(max(-1, min(1, (np.trace(r) - 1) / 2))))
def axis_of(r):
    a = vec(r[2, 1] - r[1, 2], r[0, 2] - r[2, 0], r[1, 0] - r[0, 1])
    if np.linalg.norm(a) > 1e-6: return unit(a)
    k = int(np.argmax(np.diag(r))); return unit((r + np.eye(3))[:, k])
def part_of(r, t): return spin(axis_of(r), angle_of(r) * t) if angle_of(r) > .01 else np.eye(3)
def between(a, b):
    a, b = unit(a), unit(b); c = cross(a, b); d = float(a @ b)
    if np.linalg.norm(c) < 1e-7: return np.eye(3) if d > 0 else spin(np.cross(a, vec(1, 0, 0)) if abs(a[0]) < .9 else np.cross(a, vec(0, 1, 0)), 180)
    return spin(c, math.degrees(math.atan2(np.linalg.norm(c), d)))
def slerp(a, b, t):
    la, lb = np.linalg.norm(a), np.linalg.norm(b)
    if la < 1e-6 or lb < 1e-6: return a + (b - a) * t
    r = between(a, b); return part_of(r, t) @ unit(a) * (la + (lb - la) * t)
smooth = lambda t: (lambda x: x * x * (3 - 2 * x))(min(1, max(0, t)))

# ---------------------------------------------------------------- the key poses of the game
BASE = dict(hip=vec(0, .9), pelvis=0, turn=55, chest=0, twist=45, roll=0, lead=vec(.5, .1, 0), rear=vec(.4, .1, -.2), leadElbow=vec(.1, -1, .3), rearElbow=vec(-.2, -1, .4), leadFoot=vec(.35, 0, -.05), rearFoot=vec(-.35, 0, .08),
            leadKnee=vec(1, 0, .25), rearKnee=vec(.7, 0, .75), leadHeel=0, rearHeel=0, leadFree=0, rearFree=0, open=0)
def read_pose(text):
    p = dict(BASE); num = lambda s: [float(x.replace("f", "")) for x in s.split(",")]
    for k, h, v, x in re.findall(r"(\w+) = (?:([HP])\(([^)]*)\)|(-?[\d.]+)f?)", text):
        if h: q = num(v); q += [0] * ((2 if h == "H" else 3) - len(q)); p[k] = np.array(q)
        elif k in p: p[k] = float(x)
    return p
_t = open(os.path.join(GAME, "Poses.cs"), encoding="utf-8").read(); _t = _t[re.search(r"public static (?:partial )?class Poses", _t).start():_t.index("public class Poser")]
STILL = {n: read_pose(b) for n, b in re.findall(r"^\s+(?:public static readonly Pose\s+)?(\w+) = new\(\) \{ (.*?) \}[,;]", _t, re.M)}
BLOW = {n: {k: read_pose(b) for k, b in re.findall(r"(coil|way|hit) = new\(\) \{ (.*?) \},", c)} for n, c in re.findall(r'\["(\w+)"\] = new\(\)\s*\{(.*?)\n        \},', _t, re.S)}
def blend(a, b, t):
    p = {k: a[k] + (b[k] - a[k]) * t for k in a}
    if t <= 1: p["lead"], p["rear"] = slerp(a["lead"], b["lead"], t), slerp(a["rear"], b["rear"], t)
    for k in ("leadFree", "rearFree", "open"): p[k] = min(1, max(0, p[k]))
    return p

# ---------------------------------------------------------------- the body
BONES = [b.name for b in rig.data.bones]; PARENT = {b.name: b.parent.name if b.parent else None for b in rig.data.bones}; J3 = {n: TO.T @ np.array(JOINT[n]) for n in BONES}
B_ = lambda n: f"J_Bip_{n}"
UNDER = {n: [] for n in BONES}; REST = {n: J3[n] - J3[PARENT[n]] for n in BONES if PARENT[n]}          # what hangs on a bone, parents before children
for n_ in BONES:
    p_ = PARENT[n_]
    while p_: UNDER[p_].append(n_); p_ = PARENT[p_]
class Body:
    """D: turn of every bone against the standing body, in the space of the hero; at: its place in metres."""
    def __init__(s, low):
        s.low = low; s.size = {n: SMALL[n][1] if low else 1 for n in BONES}; s.D = {n: np.eye(3) for n in BONES}; s.fixed = {}; s.hips = None; s.root = vec(0, 0, 0); s.place()
        far = lambda a, b: np.linalg.norm(J3[B_(a)] - J3[B_(b)]); k, f, h = (SMALL[B_("L_UpperLeg")][1], SMALL[B_("L_Foot")][1], SMALL[B_("C_Hips")][1]) if low else (1, 1, 1)
        s.leg = (far("L_UpperLeg", "L_LowerLeg") + far("L_LowerLeg", "L_Foot")) * k; s.ankle = J3[B_("L_Foot")][1] * f; s.foot = far("L_Foot", "L_ToeBase") * f; s.socket = ((J3[B_("L_UpperLeg")] + J3[B_("R_UpperLeg")]) / 2 - J3[B_("C_Hips")]) * h
        s.home = dict(s.at); s.clock, s.swung = None, None          # seconds of the moment that is posed, and which side of her face the staff is on: (-1..1, side it goes to, when)
    def place(s, names=None):
        if names is None: s.at, names = {}, BONES
        for n in names:
            p = PARENT[n]
            if p is None: s.at[n] = J3[n] - vec(0, floor_ if s.low else 0, 0) if s.low and s.hips is None else J3[n]
            else: s.at[n] = s.at[p] + s.D[p] @ REST[n] * s.size[p]
            if n == B_("C_Hips") and s.hips is not None: s.at[n] = s.hips
            if n in s.fixed: s.at[n] = s.fixed[n]
    def put(s, name, q):
        """Turns a bone; what hangs on it goes along."""
        q = q @ (1.5 * np.eye(3) - .5 * q.T @ q)          # kept a pure turn: a hand is turned many times over while the staff is settled, and the rounding would double every time
        go = q @ s.D[name].T; s.D[name] = q
        for n in UNDER[name]: s.D[n] = go @ s.D[n]
        s.place(UNDER[name])
    eye = np.array((8.64, 8.72, -.62))          # the camera from her root: near the viewer, up, to the enemy (FollowCam.cs, she faces along the screen)
    def pose(s, p):
        ahead, up, near = vec(0, 0, 1), vec(0, 1, 0), vec(1, 0, 0); World = lambda v: ahead * v[0] + up * v[1] + near * v[2]
        s.D = {n: np.eye(3) for n in BONES}; s.fixed = {}
        flat = lambda a: look(ahead * math.cos(math.radians(a)) + near * math.sin(math.radians(a)), up); Frame = lambda lean, a: spin(np.cross(up, ahead), lean) @ spin(np.cross(up, near), p["roll"]) @ flat(a)
        Between = lambda t: Frame(p["pelvis"] + (p["chest"] - p["pelvis"]) * t, p["turn"] + (p["twist"] - p["turn"]) * t)
        high = (p["hip"][1] + (.95 - p["hip"][1]) * .22 if s.low else p["hip"][1]) * s.leg; low = Frame(p["pelvis"], p["turn"]); s.hips = s.root + ahead * p["hip"][0] * s.leg + up * (high + s.ankle) - low @ s.socket; s.place()
        for n, q in (("C_Hips", low), ("C_Spine", Between(.35)), ("C_Chest", Between(.7)), ("C_UpperChest", Between(1))): s.put(B_(n), q)
        s.put(B_("C_Neck"), part_of(Between(1), .45)); t_ = p["twist"]; level = spin(up, max(t_ - 45, min(t_ + 45, min(28, max(-25, t_ * .4))))); lies = p.get("lying", 0); s.lying = lies          # she looks at the enemy, her head level
        s.put(B_("C_Head"), level @ part_of(level.T @ Between(1), lies)); s.fell = 0; s.staff_way = unit(World(p["staff"])) if "staff" in p else None; s.hold_robe = p.get("hold", 0); s.grip = p.get("both", 0) * (1 - lies); s.gap = 0; s.on = 1 - (1 - s.grip) ** 4          # a reaching hand is at the shaft long before the reach ends: the other fist has often given way to the side
        def Bend(a, b, c, goal, hint, back):
            A, x, y = s.at[a], np.linalg.norm(s.at[b] - s.at[a]), np.linalg.norm(s.at[c] - s.at[b]); way = goal - A; d = min(max(np.linalg.norm(way), abs(x - y) + .02), (x + y) * .998); way = unit(way) if np.linalg.norm(way) > 1e-3 else ahead
            hint = hint - way * (hint @ way); hint = unit(hint) if np.linalg.norm(hint) > 3e-3 else unit(near - way * (near @ way)); k = min(1, max(-1, (x * x + d * d - y * y) / (2 * x * d))); joint = way * k * x + hint * math.sqrt(1 - k * k) * x
            line = lambda u, v: look(J3[v] - J3[u], back).T
            s.put(a, look(joint, hint) @ line(a, b)); last = look(way * d - joint, hint); s.put(b, last @ line(b, c)); return last, line(b, c)
        for side, w in (("L", "lead"), ("R", "rear")):
            a, b, c, t_ = (B_(f"{side}_{n}") for n in ("UpperLeg", "LowerLeg", "Foot", "ToeBase")); knee, heel, free, spot = p[w + "Knee"], p[w + "Heel"], p[w + "Free"], p[w + "Foot"]; hip = s.at[a].copy(); toes = World(vec(knee[0], 0, knee[2])); toes = toes if toes @ toes > .01 else ahead
            r = math.radians(max(0, heel)); level = look(toes, up); ground = s.root + World(spot) * s.leg + up * (s.ankle + math.sin(r) * s.foot) + level @ vec(0, 0, 1) * ((1 - math.cos(r)) * s.foot)
            shin, line = Bend(a, b, c, ground + (hip + World(spot) * s.leg - ground) * free, World(knee), vec(0, 0, 1)); stand = level @ spin((1, 0, 0), heel); hang = spin(shin @ vec(1, 0, 0), heel) @ shin @ line
            mixed = lambda q, h: q @ part_of(q.T @ h, free); s.put(c, mixed(stand, hang)); s.put(t_, mixed(level if heel > 0 else stand, hang))
        for side, hand, elbow in (("L", "lead", "leadElbow"), ("R", "rear", "rearElbow")):
            sh, a, b, c = (B_(f"{side}_{n}") for n in ("Shoulder", "UpperArm", "LowerArm", "Hand")); way = World(p[hand]); s.put(sh, Between(1)); arm_ = s.at[a] - s.at[sh]; go = way.copy()
            if go[1] < 0: go = go - up * go[1] * .8
            go = go + unit(arm_) * .35; s.put(sh, part_of(between(arm_, go), .34 * min(1, np.linalg.norm(way))) @ s.D[sh])
            now = np.linalg.norm(s.at[b] - s.at[a]) + np.linalg.norm(s.at[c] - s.at[b]); goal = s.at[a] + way * now; hint = World(p[elbow])
            if side == "L" and s.staff_way is not None: goal = s.couch(goal)
            if side == "R" and s.hold_robe > 0: goal = goal + (s.robe_point() - goal) * s.hold_robe
            fore, line = Bend(a, b, c, goal, hint, vec(0, 0, -1)); s.put(c, fore @ line)
            if s.staff_way is None: continue
            if side == "L":
                asked, open_ = s.off_legs(s.at["Staff"], s.staff_way), s.D[c].copy(); s.staff_way = asked
                def stand(to, way):
                    fore, line = Bend(a, b, c, to, hint, vec(0, 0, -1)); s.put(c, fore @ line); s.regrip(side, way, 1 - lies)
                def give(to_side):                                  # the fist and the staff clear of her face, the staff on that side of it
                    s.put(c, open_); s.staff_way = asked; aim = goal; fore, line = Bend(a, b, c, aim, hint, vec(0, 0, -1)); s.put(c, fore @ line)
                    for _ in range(4):                              # the turn of the fist moves the staff a little, so both are settled in a few rounds
                        go, s.staff_way = s.clear_face(s.at["Staff"], asked, side=to_side)
                        if go @ go > 1e-6: aim = aim + go; fore, line = Bend(a, b, c, aim, hint, vec(0, 0, -1)); s.put(c, fore @ line)
                        s.regrip(side, s.staff_way, 1 - lies)
                    s.staff_way = s.clear_face(s.at["Staff"], asked, stay=True, side=to_side)[1]; return s.at[c].copy(), s.staff_way          # an arm may not get as far as was asked
                at_side = s.over_to(s.at["Staff"])
                on_way = at_side is not None and abs(at_side) < 1
                if on_way: s.swing(at_side, give, stand, goal, asked)
                else: give(at_side)
                s.ease(c, stand)
                s.left = s.short(s.at["Staff"], s.staff_way)
            elif s.grip > 0:                                     # this hand holds the staff too: the palm comes onto the shaft and the fingers go round it
                off = s.palm(side); to = s.at["Staff"] + s.staff_way * s.clear_hand(side, s.at["Staff"], s.staff_way, p["above"])
                want, turn = s.hold_at(side, to, goal, hint); fore, line = Bend(a, b, c, want, hint, vec(0, 0, -1)); s.put(c, fore @ line); s.put(c, part_of(turn @ s.D[c].T, s.on) @ s.D[c])
            if side == "R" and s.grip < 1:                           # an open hand does not stand before her face either
                aim = s.at[c].copy(); palm = s.D[c] @ s.palm(side)
                for _ in range(3):
                    off_, near, _ = s.seen(s.at[c] + palm); far = np.linalg.norm(off_)
                    if near <= -.08 or far >= OFF_FIST: break
                    turn = s.D[c].copy(); aim = aim + (off_ / max(far, 1e-4)) * (OFF_FIST - far) * (1 - s.on) * min(1, (near + .08) / .05); Bend(a, b, c, aim, hint, vec(0, 0, -1)); s.put(c, turn)
        if s.grip > 0 and s.staff_way is not None: s.gap = float(np.linalg.norm(s.at[B_("R_Hand")] + s.D[B_("R_Hand")] @ s.palm("R") - to)) * s.grip
        s.helpers()
    def palm(s, side):
        """From the wrist to the middle of the fist, in the standing hand."""
        off = (J3["Staff"] - J3[B_("L_Hand")]) * s.size[B_("L_Hand")]; return off if side == "L" else off * vec(-1, 1, 1)
    def gripping(s, side, way):
        """The turn of a hand that holds the staff: the shaft runs across the palm, the thumb towards its head."""
        b, c = B_(f"{side}_LowerArm"), B_(f"{side}_Hand")
        def basis(f, w): w = unit(w); f = unit(f - w * (f @ w)); return np.stack([f, w, np.cross(f, w)], 1)
        return basis(s.at[c] - s.at[b], way) @ basis(vec(-1 if side == "L" else 1, 0, 0), vec(0, 0, 1)).T
    def regrip(s, side, way, much):
        c = B_(f"{side}_Hand")
        if much > 0: s.put(c, part_of(s.gripping(side, way) @ s.D[c].T, much) @ s.D[c])
    def seen(s, q):
        """q against the middle of her face, as the camera sees it: (on the screen: right, up, as a vector), nearer than the face by."""
        head = s.at[B_("C_Head")] + s.D[B_("C_Head")] @ vec(0, .11, .02); v = unit(s.root + s.eye - head); d = q - head; near = d @ v
        return d - v * near, near, v
    def couch(s, goal):
        """A staff that is sent level to the enemy passes beside her: the fist goes out and the foot of the staff clears her arm and chest."""
        much = smooth((s.staff_way[2] - .12) / .33) * (1 - s.lying)
        if much <= 0: return goal
        dx, dy, dz, turn, rise = COUCH
        s.staff_way = unit(spin((0, 1, 0), turn * much) @ s.staff_way + vec(0, rise * much, 0)); return goal + vec(dx, dy, dz) * much
    def off_legs(s, fist, way):
        """An upright staff stays off her legs: its lower end gives way outwards."""
        if "Staff" not in s.size or way[1] < .7 or s.lying: return way
        low = STAFF_ENDS[0] * s.size["Staff"]; limbs = [(s.at[B_(f"{k}_{a}")], s.at[B_(f"{k}_{b}")]) for k in "LR" for a, b in (("LowerLeg", "Foot"), ("Foot", "ToeBase"))]
        for _ in range(3):
            push, at = vec(0, 0, 0), 1.
            for t_ in np.linspace(.6, 1, 9) * low:
                q = fist + way * t_
                for a, b in limbs:
                    ab = b - a; d = q - a - ab * min(1, max(0, (q - a) @ ab / max(ab @ ab, 1e-9))); d[1] = 0; far = np.linalg.norm(d); deep = LEG_ROOM - far
                    if far > 1e-4 and deep > np.linalg.norm(push): push, at = d / far * deep, t_
            if not push @ push: break
            way = unit(way + push / at)          # turned about the fist, so that the end there goes `push` further out
        return way
    def over_to(s, fist):
        """Which side of her face the staff stands on: -1 or 1, and in between while it travels over, which takes SWING seconds however fast the fist goes under her chin."""
        if "Staff" not in s.size: return None
        off, _, v = s.seen(fist); x = float(off @ unit(cross(vec(0, 1, 0), v))); now = s.clock; was = s.swung if now is not None else None
        if was is None or not 0 <= now - was[2] < .2 or np.linalg.norm(s.hips - was[3]) > .3: at = goes = 1. if x >= 0 else -1.          # no moment before this one, or she was put somewhere else
        else:
            at, goes, then = was[:3]; goes = goes if s.grip > HELD else 1. if x > HOLD_SIDE else -1. if x < -HOLD_SIDE else goes; step = 2 * (now - then) / SWING; at = max(-1., min(1., at + max(-step, min(step, goes - at))))
        if now is not None: s.swung = (at, goes, now, s.hips.copy()) + (was[4:] if was is not None and len(was) > 4 and np.linalg.norm(s.hips - was[3]) <= .3 else ())
        return at
    def swing(s, at_side, give, stand, goal, asked):
        """On the way over: the hand brings the staff down a little and tips its head towards the one who looks, so that it passes under her chin, and up on the other side."""
        aim0, way0 = give(-1.); aim1, way1 = give(1.); t = (at_side + 1) / 2
        head = s.at[B_("C_Head")] + s.D[B_("C_Head")] @ vec(0, .11, .02); v = unit(s.root + s.eye - head); top = unit(vec(0, 1, 0) - v * v[1])
        low = top * math.cos(math.radians(TIP)) + v * math.sin(math.radians(TIP)); stand(goal, low); off, near, _ = s.seen(s.at["Staff"])
        drop = max(0., off @ top + HEAD_AT * s.size["Staff"] / .8 * math.cos(math.radians(TIP)) + OFF_HEAD) * min(1, max(0, (near + .08) / .05)); under = goal - top * drop
        away = s.at[B_("L_Hand")] - s.at[B_("C_Hips")]; under = under + unit(vec(away[0], 0, away[2])) * OUT          # and a little further from her, so that its foot passes her robe
        apart = max(angle_of(between(way0, way1)) / 40, np.linalg.norm(aim1 - aim0) / .15); much = min(1, apart) * smooth(min(t, 1 - t) / .3)          # nothing to go round if both sides are much the same
        aim = aim0 + (aim1 - aim0) * smooth((t - .2) / .6); way = slerp(way0, way1, smooth((t - .2) / .6))
        s.staff_way = unit(slerp(way, low, much)); aim = aim + (under - aim) * much; stand(aim, s.staff_way)
    def ease(s, hand, stand):
        """However fast she turns, the fist and the staff travel to where they go: no more than STEP metres and SPIN degrees in 1/30 s. If it brushes her face on the way, or on the side it is held on,
        it is tipped towards the one who looks and taken a little down and out."""
        if s.clock is None or s.swung is None: return
        was = s.swung[4] if len(s.swung) > 4 else None; moved = False; fist = s.at["Staff"].copy()          # where the fist has got to
        if was is not None and 0 <= s.clock - was[2] < .2:
            much = 30 * (s.clock - was[2]) * (1 - .4 * min(1, 4 * s.lying)) * (1 - .35 * (s.grip > HELD)); go = fist - was[0]; far = np.linalg.norm(go); turn = angle_of(between(was[1], s.staff_way))
            if turn > SPIN * much: s.staff_way = slerp(was[1], s.staff_way, SPIN * much / turn); moved = True
            if far > STEP * much: fist = was[0] + go * (STEP * much / far); moved = True
        if moved:
            for _ in range(3): stand(s.at[hand] + (fist - s.at["Staff"]), s.staff_way)          # the hand turns as the arm moves: settled in a few rounds
        head = s.at[B_("C_Head")] + s.D[B_("C_Head")] @ vec(0, .11, .02); v = unit(s.root + s.eye - head); top = unit(vec(0, 1, 0) - v * v[1])
        for k in range(20):
            over = s.short(s.at["Staff"], s.staff_way)
            if over <= SLACK: break
            away = s.at[hand] - s.at[B_("C_Hips")]; down = 0 if k < 3 and s.grip > HELD else .015 if k < 10 else .05          # held with both hands it is tipped first and only then moved
            aim = s.at[hand] - (top - 1.6 * unit(vec(away[0], 0, away[2]))) * min(down, over + .01); s.staff_way = unit(slerp(s.staff_way, v, .2)); stand(aim, s.staff_way)
        s.swung = s.swung[:4] + ((s.at["Staff"].copy(), s.staff_way.copy(), s.clock),)
    def clear_face(s, fist, way, stay=False, side=None):
        """Neither the staff nor the fist that holds it stands before her face as the game's camera sees it. Returns how far the fist gives way, and the new direction of the staff. stay: the fist stays where it is."""
        if "Staff" not in s.size: return vec(0, 0, 0), way
        k = s.size["Staff"] / .8; off, near, v = s.seen(fist); right = unit(np.cross(vec(0, 1, 0), v)); side = side or (1. if off @ right >= 0 else -1.)
        head = s.at[B_("C_Head")] + s.D[B_("C_Head")] @ vec(0, .11, .02)
        along = np.r_[np.linspace(STAFF_ENDS[0] * s.size["Staff"], .38 * k, 24), np.array((-.08, 0, .08)) * k + HEAD_AT * k]; need = np.r_[np.full(24, OFF_SHAFT), OFF_HEAD - .025, OFF_HEAD, OFF_HEAD - .025]; foot = STAFF_ENDS[0] * s.size["Staff"]
        lain = vec(.40, .035, s.at[B_("C_Head")][2] + .22); lies = smooth(s.lying)          # where hold_staff draws the staff while she lies down
        def shorts(q, ws):
            """How far the staff is too close to her face, fist at q, for every direction of ws (n, 3); below 0: clear."""
            low = np.maximum(0, .02 - (q[1] + ws[:, 1] * foot)) / np.maximum(.3, ws[:, 1]); foot_ = q + ws * low[:, None]; foot_ = foot_ + (lain - foot_) * lies; d = foot_[:, None, :] - head + along[None, :, None] * ws[:, None, :]; n = d @ v; o = d - n[..., None] * v
            over = (need - np.sqrt((o * o).sum(-1))) * np.clip((n + .08) / .05, 0, 1); return np.where(n > -.08, over, -1.).max(1)
        short = lambda q, w: shorts(q, w[None])[0]
        s.short = short
        go = vec(0, 0, 0); far = np.linalg.norm(off)
        if near > -.08 and far < OFF_FIST:
            to = off if (off @ right) * side >= 0 else off - right * (off @ right)          # a fist that has to stay on the other side gives way downwards, not across her face
            go = (unit(to) if np.linalg.norm(to) > 1e-4 else right * side) * OFF_FIST - off
        more = short(fist + go, way)
        if more > 0: go = go + right * side * min(SLIDE + (SLIDE_BOTH - SLIDE) * s.on, more)          # held with both hands it leans more and slides less, or the second arm does not reach
        if stay: go = vec(0, 0, 0)
        if short(fist + go, way) <= 0: return go, way
        k_ = np.array(((0, -v[2], v[1]), (v[2], 0, -v[0]), (-v[1], v[0], 0))); k2 = k_ @ k_
        def leans(angles, w): a = np.radians(-w * np.asarray(angles, float))[:, None]; return way + np.sin(a) * (k_ @ way) + (1 - np.cos(a)) * (k2 @ way)          # turned about the line of sight
        at = fist + go; steps = np.arange(4, 161, 4.)
        for w in (side, -side):
            clear = np.nonzero(shorts(at, leans(steps, w)) <= 0)[0]
            if len(clear):
                hi = steps[clear[0]]; fine = np.linspace(hi - 4, hi, 17); return go, leans(fine[shorts(at, leans(fine, w)) <= 0][:1], w)[0]
        return go, way
    def clear_hand(s, side, fist, way, above_):
        """Where on the shaft the second hand takes hold: as near to what was asked as the arm reaches, not before her face and not in the other fist. In this order: within reach, face free, beside the other fist."""
        sh, b, c = (B_(f"{side}_{n}") for n in ("UpperArm", "LowerArm", "Hand")); arm = (np.linalg.norm(s.at[b] - s.at[sh]) + np.linalg.norm(s.at[c] - s.at[b])) * .995
        k = s.size["Staff"] / .8; low, high = STAFF_ENDS[0] * s.size["Staff"] + .08, .34 * k; off = s.gripping(side, way) @ s.palm(side); ring = np.linalg.norm(off - way * (off @ way))          # the wrist can be anywhere on a ring round the shaft
        def over(a):
            d = s.at[sh] - (fist + way * a - way * (off @ way)); t = d @ way; return max(0., math.hypot(t, np.linalg.norm(d - way * t) - ring) - arm)
        asked = min(high, max(low, above_)); spots = [asked] + [min(high, max(low, asked + d * .01 * i)) for i in range(1, 61) for d in (-1, 1)]
        def cost(a):
            o, n, _ = s.seen(fist + way * a)
            return (round(over(a), 2), round(max(0., OFF_FIST - np.linalg.norm(o)), 2) if n > -.08 else 0., abs(a) < FISTS and abs(a) < abs(above_), abs(a - above_))
        return min(spots, key=cost)
    def hold_at(s, side, to, goal, hint):
        """Where the wrist goes so that the palm lies on `to`, and the turn of the hand there. The hand may sit anywhere round the shaft: taken is where it goes on most nearly from the forearm
        that reaches it. (Turning hand and arm one after the other does not settle: the forearm then flips from try to try and the hand ends beside the staff.)"""
        a, b, c = (B_(f"{side}_{n}") for n in ("UpperArm", "LowerArm", "Hand")); A, x, y = s.at[a], np.linalg.norm(s.at[b] - s.at[a]), np.linalg.norm(s.at[c] - s.at[b])
        way = s.staff_way; base = s.gripping(side, way); off = base @ s.palm(side); along = way * (off @ way); out = off - along
        f0 = s.at[c] - s.at[b]; u = unit(f0 - way * (f0 @ way))
        def cost(angles):
            r = np.radians(angles)[:, None]; us = np.cos(r) * u + np.sin(r) * cross(way, u); wrist = to - along - (np.cos(r) * out + np.sin(r) * cross(way, out)); want = goal + (wrist - goal) * s.on
            to_ = want - A; far = np.linalg.norm(to_, axis=1); d = np.clip(far, abs(x - y) + .02, (x + y) * .998); w = to_ / np.maximum(far, 1e-6)[:, None]
            h = hint - w * (w @ hint)[:, None]; n = np.linalg.norm(h, axis=1); h = h / np.maximum(n, 1e-9)[:, None]; k = np.clip((x * x + d * d - y * y) / (2 * x * d), -1, 1)[:, None]
            f = w * d[:, None] - (w * k + h * np.sqrt(1 - k * k)) * x; f = f - way * (f @ way)[:, None]; f = f / np.maximum(np.linalg.norm(f, axis=1), 1e-9)[:, None]
            return 20 * np.maximum(0, far - (x + y) * .998) + 1 - (f * us).sum(1), want
        angles = np.arange(-180., 180., 5.); best = angles[np.argmin(cost(angles)[0])]; angles = best + np.arange(-5., 5.1, .5); got, want = cost(angles); i = int(np.argmin(got))
        return want[i], spin(way, angles[i]) @ base
    def robe_point(s):
        """Where her free hand takes hold of the robe when she hurries: the side of the front panel, lifted a little."""
        h = B_("C_Hips"); return s.at[h] + s.D[h] @ (s.home["Cloth_Front_0_2" if "Cloth_Front_0_2" in s.home else "Cloth_Skirt_13_2"] - s.home[h]) + vec(0, .06, 0)
    def helpers(s):
        for k in "LR":
            for name, limb_, nxt, swing, twist, child in (("Deltoid", "UpperArm", "LowerArm", .5, .12, 0), ("ArmTop", "UpperArm", "LowerArm", 1, .45, 1), ("Elbow", "LowerArm", "Hand", .5, .5, 0), ("Hip", "UpperLeg", "LowerLeg", .5, .4, 0), ("Knee", "LowerLeg", "Foot", .5, .5, 0)):
                fix, l = f"Fix_{k}_{name}", B_(f"{k}_{limb_}")
                if fix not in s.D: continue
                d = s.D[PARENT[l]].T @ s.D[l]; ax = unit(J3[B_(f"{k}_{nxt}")] - J3[l]); to = d @ ax; bend = between(ax, to); tw = bend.T @ d; a = angle_of(tw) * (1 if axis_of(tw) @ ax > 0 else -1)
                s.D[fix] = s.D[l] @ spin(ax, -a * (1 - twist)) if child else s.D[PARENT[fix]] @ part_of(bend, swing) @ spin(ax, a * twist)
        s.place()
    def frame(s):
        """The matrices that hero_view.skinned() wants."""
        return {n: Matrix.Translation(Vector(TO @ s.at[n])) @ Matrix((TO @ s.D[n] @ TO.T).tolist()).to_4x4() @ Matrix.Scale(s.size[n], 4) @ Matrix.Translation(-JOINT[n]) for n in BONES}

# ---------------------------------------------------------------- the moves: what the game shows at a moment
def strike(name, wind, hold, let, t, start=None):
    """A blow of the game (Fighter.Throw), t seconds after it began."""
    b, g = BLOW[name], STILL["Guard"]; start = start or g; u = t / wind; way = b.get("way")
    if u < 1:
        if u < .40: return blend(start, b["coil"], 1 - (1 - u / .40) ** 3)
        tight = blend(g, b["coil"], 1 + .10 * min(1, (u - .40) / .32))
        if u < .72: return tight
        k = ((u - .72) / .28) ** 1.35; return blend(tight, b["hit"], k) if not way else blend(tight, way, k * 2) if k < .5 else blend(way, b["hit"], k * 2 - 1)
    held = t - wind; out = blend(way or b["coil"], b["hit"], 1 + .09 * math.exp(-held * 11) * math.cos(held * 30)); return blend(out, g, 0 if held < hold else smooth((held - hold) / let * 1.15))
def idle(t): return blend(STILL["Guard"], STILL["Sink"], .5 + .5 * math.sin(t * 7.2))
def run(t, speed=4.5, force=.72):
    """The run of Runner.cs at an even speed (its soft form)."""
    W_, HI, HE, PL = (0, .20, .42, .66, .87, 1), [0, .32, .53, .42, .12, 0], [46, 84, 74, 28, -8, 0], [0, 0, -.22, .28, 0, 0]; leg = BODY.leg; time = min(.60, max(.30, .42 * math.sqrt(5 / speed))) * .90
    hold = min(.5, 1.02 * .84 * leg / (speed * time)); way = hold * speed * time / leg; front = way * .40; back = front - way; phase = (t / time) % 1; p = dict(BASE); r_ = lambda v, k: float(np.interp(k, W_, v))
    for i, w in ((0, "lead"), (1, "rear")):
        u = (phase + i * .5) % 1; side = -.075 if i == 0 else .075
        if u < hold: k = u / hold; x, y, heel = front - way * k, 0, 46 * max(0, (k - .40) / .60) ** 1.6 * .86
        else: k = (u - hold) / (1 - hold); x, y, heel = r_([back, back * .8, -.22, .28, front + .07, front], k), r_(HI, k) * .82, r_(HE, k) * .86
        p[w + "Foot"], p[w + "Heel"], p[w + "Knee"] = vec(x, y, side), heel, vec(1, 0, side)
    swing, later, lean = math.cos((phase - .97) * math.tau), math.cos((phase - .99) * math.tau), 5.7; p["hip"] = vec(.02, .94 - .026 * math.cos((phase - hold / 2) * 2 * math.tau)); p["pelvis"], p["chest"] = lean, lean + .5; p["turn"], p["twist"] = 7.6 * swing, -10 * later
    for w, x, inward in (("lead", -later, 1), ("rear", later, -1)):
        a = math.radians(-17 + 30 * x); b = a + math.radians(84 + 4 * x); upper = vec(math.sin(a), -math.cos(a), 0); hand = (upper + vec(math.sin(b), -math.cos(b), 0)) * .5; hand[2] = inward * (-.06 + .10 * max(0, x)); e = upper.copy(); e[2] = -inward * .34; p[w], p[w + "Elbow"] = hand, e
    return p
def recorded(name, moves=os.path.join("E:/Project/HeroGacha", "Assets", "Moves")):
    """A recording as turns against its standing body: [(D by bone, place of the hips as a share of their height)] at 30 pictures a second."""
    had = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.join(moves, name + ".fbx")); new = [o for o in bpy.data.objects if o not in had]; a = next(o for o in new if o.type == "ARMATURE")
    names = {"Hips": "C_Hips", "Spine": "C_Spine", "Spine1": "C_Chest", "Spine2": "C_UpperChest", "Neck": "C_Neck", "Head": "C_Head"} | {f"{l}{m}": f"{l[0]}_{n}" for l in ("Left", "Right") for m, n in (("Shoulder", "Shoulder"), ("Arm", "UpperArm"), ("ForeArm", "LowerArm"), ("Hand", "Hand"), ("UpLeg", "UpperLeg"), ("Leg", "LowerLeg"), ("Foot", "Foot"), ("ToeBase", "ToeBase"))}
    pick = {b.name: B_(names[b.name.split(":")[-1]]) for b in a.data.bones if b.name.split(":")[-1] in names}; turned = lambda m: np.array(m.to_3x3().normalized()); rest = {n: turned(a.matrix_world @ a.data.bones[n].matrix_local) for n in pick}
    hip = next(n for n in pick if pick[n] == B_("C_Hips")); h0 = (a.matrix_world @ a.data.bones[hip].matrix_local).translation; out = []; first, last = (int(x) for x in a.animation_data.action.frame_range)
    for f in range(first, last + 1): bpy.context.scene.frame_set(f); out.append(({pick[n]: TO.T @ turned(a.matrix_world @ a.pose.bones[n].matrix) @ rest[n].T @ TO for n in pick}, TO.T @ np.array((a.matrix_world @ a.pose.bones[hip].matrix).translation) / h0.z))
    for o in new: bpy.data.objects.remove(o)
    return out
def replay(body, picture):
    D, at = picture; body.D = {n: np.eye(3) for n in BONES}; body.fixed = {}; body.hips = body.root + vec(at[0], at[1], at[2]) * body.home[B_("C_Hips")][1]; body.place()
    for n in BONES:
        if n in D: body.put(n, D[n])
    body.helpers()

# ---------------------------------------------------------------- what swings: the rules of Cloth.cs and of the long strands in Sway.cs
class Sheet:
    """Rows of points hanging from an anchor. Robe and cape are open sheets, sleeves closed rings."""
    def __init__(s, body, name):
        all_ = [n.split("_") for n in BONES if n.startswith(f"Cloth_{name}_")]; s.name, s.C, s.R = name, 1 + max(int(q[2]) for q in all_), 1 + max(int(q[3]) for q in all_)
        s.bone = [[f"Cloth_{name}_{c}_{r}" for r in range(s.R)] for c in range(s.C)]; s.anchor = PARENT[s.bone[0][0]]; s.sleeve, s.cape = name.startswith("Sleeve"), name == "Cape"; s.ring = s.sleeve
        home = np.array([[body.home[b] for b in row] for row in s.bone]); s.rest = home - body.home[s.anchor]; s.down = np.linalg.norm(home[:, 1:] - home[:, :-1], axis=2)
        s.side = np.linalg.norm(np.roll(home, -1, 0) - home, axis=2); s.hold, s.weight, s.along = (9, 12, .9) if s.sleeve else (6, 9, .88) if s.cape else (5.5, 15, .84); s.now = None
        mid = (s.rest[:, 1:] * vec(1, 0, 1)); s.out = np.array([unit(q.mean(0) - vec(0, 0, 0 if s.cape else .0)) for q in mid])        # the side of the body on which a strip belongs
    def aim(s, body): return body.at[s.anchor] + s.rest @ body.D[s.anchor].T
    def limbs(s, body):
        A = body.at; k = s.name[-1]
        if s.sleeve: return [(A[B_(f"{k}_LowerArm")], A[B_(f"{k}_Hand")], .036, .08), (A[B_("C_Hips")], A[B_("C_Neck")], .072, 0)]
        return []
    def move(s, body, dt, moved):
        raw = s.aim(body); aim = raw.copy(); aim[:, 1:, 1] = np.maximum(aim[:, 1:, 1], .035)            # never pulled under the floor
        if s.now is None: s.now, s.last = aim.copy(), aim.copy()
        s.now -= moved * (1 - s.along); s.last -= moved * (1 - s.along)
        for _ in range(2): s.step(body, aim, dt / 2)
        if s.name == "Front" and getattr(body, "hold_robe", 0) > 0:                                        # the hand has the cloth: what hangs below goes along
            h = B_("R_Hand"); d = (body.at[h] + body.D[h] @ body.palm("R") - s.now[0, 2]) * body.hold_robe; d = d * min(1, .09 / max(np.linalg.norm(d), 1e-9))          # a hand that is still on its way does not drag the cloth out
            s.now[0, 2] += d; s.last[0, 2] += d                                       # only the fold she has in her fingers, and without swing of its own
        a = np.minimum(np.arange(s.R), s.R - 2)
        for c in range(s.C):
            for r in range(s.R): n = s.bone[c][r]; body.D[n] = between(raw[c, a[r] + 1] - raw[c, a[r]], s.now[c, a[r] + 1] - s.now[c, a[r]]) @ body.D[s.anchor]; body.fixed[n] = s.now[c, r]
    def step(s, body, aim, h):
        keep = math.exp(-4 * h); limbs, arms_ = s.limbs(body), s.over(body) if not s.sleeve else []
        down = s.down
        if s.name in ("Front", "Back"):
            low = 1 - body.at[B_("C_Hips")][1] / body.home[B_("C_Hips")][1]; down = s.down * (1 - (.45 if s.name == "Front" else .2) * min(1, max(0, low / .5)) * (1 - getattr(body, "lying", 0)))
        if s.cape:
            for q in arms_:
                for r in range(s.R): aim[:, r] = above(aim[:, r], *q)                  # the cape rises with the arms, and swings about where it lies on them
        top = aim[:, 0]
        off = lambda p, r: p + (n_ := s.out @ body.D[s.anchor].T) * np.maximum(0, -((p - aim[:, r]) * n_).sum(1) - NEAR)[:, None]          # outward the cape swings freely, towards her body hardly further than it is cut
        s.now[:, 0] = s.last[:, 0] = top
        for r in range(1, s.R):
            v = (s.now[:, r] - s.last[:, r]) * keep; s.last[:, r] = s.now[:, r]; t = 1 - math.exp(-s.hold / (r * r) * 2 * h); p = s.now[:, r] + v - vec(0, s.weight * h * h, 0); s.now[:, r] = p + (aim[:, r] - p) * t
        for _ in range(3):
            for r in range(1, s.R):
                for c in range(s.C if s.ring else s.C - 1):
                    k = (c + 1) % s.C; d = s.now[k, r] - s.now[c, r]; far = np.linalg.norm(d); want = min(max(far, s.side[c, r] * .82), s.side[c, r] * 1.12)
                    if far > 1e-5 and want != far: d = d * (far - want) / far * .5; s.now[c, r] += d; s.now[k, r] -= d
                for a, b, radius, longer in limbs: s.now[:, r] = outside(s.now[:, r], a, b, radius, longer, aim[:, r])
                for q in arms_: s.now[:, r] = above(s.now[:, r], *q)
                if s.cape: s.now[:, r] = off(s.now[:, r], r)
                if s.name == "Front":                             # a narrow strip with a stiff border: it bends lengthways, it does not twist
                    flat = s.now[:, r].mean(0) + aim[:, r] - aim[:, r].mean(0); s.now[:, r] += (flat - s.now[:, r]) * .7
                s.now[:, r, 1] = np.maximum(s.now[:, r, 1], .03)
                d = s.now[:, r] - aim[:, r]; far = np.linalg.norm(d, axis=1); most = down[:, r - 1] * r * (.95 if not s.cape else WIDE); s.now[:, r] = aim[:, r] + d * np.minimum(1, most / np.maximum(far, 1e-9))[:, None]
                d = s.now[:, r] - s.now[:, r - 1]; s.now[:, r] = s.now[:, r - 1] + d / np.maximum(np.linalg.norm(d, axis=1), 1e-9)[:, None] * down[:, r - 1][:, None]; s.now[:, r] = off(s.now[:, r], r) if s.cape else s.now[:, r]; s.now[:, r, 1] = np.maximum(s.now[:, r, 1], .03)
    def over(s, body):
        """The cape lies on the arms, the robe round the legs: for every piece of a limb its line, and for every strip the side on which it stays."""
        out = []; T = body.D[s.anchor]
        def line(a, b, n, r, longer=0, mine=True): a, b = body.at[B_(a)], body.at[B_(b)]; w = unit(b - a); n = n - np.outer(n @ w, w); k = np.linalg.norm(n, axis=1); out.append((a, w, np.linalg.norm(b - a), n / np.maximum(k, 1e-9)[:, None], np.where((k > .25) & mine, r, 0), longer))
        if s.cape:
            for k, side in (("L", -1), ("R", 1)): line(f"{k}_UpperArm", f"{k}_LowerArm", np.array([unit(q + vec(0, 1, 0)) for q in s.out]) @ T.T, ARM, .03, s.rest[:, 1, 0] * side > .02)                # an arm lifts only its own half
        else:
            for k in "LR": thin = .72 if s.name == "Front" else 1.18; line(f"{k}_UpperLeg", f"{k}_LowerLeg", s.out @ T.T, THIGH * thin); line(f"{k}_LowerLeg", f"{k}_Foot", s.out @ T.T, SHIN * thin, .03 if s.name == "Front" else .06)
            if s.name == "Back":
                for k in "LR": line(f"{k}_Foot", f"{k}_ToeBase", s.out @ T.T, SHIN * 1.12, .09)                # and off the boot of a leg that is kicked up behind
        return out
THIGH, SHIN, ARM, NEAR, WIDE = .100, .085, .075, .015, .75
# metres on the screen between the middle of her face and: the shaft, the middle of the head of the staff (a ring), a fist. The same numbers as in Assets/Game/HealerBody.cs
OFF_SHAFT, OFF_HEAD, OFF_FIST, HEAD_AT, SLIDE = .17, .301, .235, .539, .18
SLIDE_BOTH = .04
# the staff changes sides of her face: seconds it takes, degrees its head is tipped from upright on the screen towards the camera, metres past the middle before it starts;
# how much further from her it goes meanwhile (OUT)
SWING, TIP, HOLD_SIDE = .4, 45, .03
STEP, SPIN = .175, 13          # metres and degrees in 1/30 s, see Body.ease
# the staff stays on its side while the second hand is this far on it; so much too near her face is let pass (the measure is generous: the pixel check says whether it covers)
HELD, SLACK = .6, .03
OUT = .23
LEG_ROOM = .12          # metres between the shaft and the middle of her shin or foot
COUCH = 0, -.2, 0, -40, 0          # the fist this much lower, the staff turned (degrees about the upright) and raised
FISTS = .07          # so near do the two hands come on the shaft, unless a pose asks for less
def outside(p, a, b, radius, longer, home):
    way = b - a; far = np.linalg.norm(way); way = way / far; mid = a + way * np.clip((p - a) @ way, 0, far + longer)[:, None]; off = p - mid; inside = np.linalg.norm(off, axis=1) < radius
    if not inside.any(): return p
    h = home - mid; off = off + h / np.maximum(np.linalg.norm(h, axis=1), 1e-9)[:, None] * .02; return np.where(inside[:, None], mid + off / np.maximum(np.linalg.norm(off, axis=1), 1e-9)[:, None] * radius, p)
def above(p, a, way, far, n, radius, longer):
    """Every point stays on its own side (n) of a limb, however fast the limb comes."""
    t = (p - a) @ way; on = (t > 0) & (t < far + longer); off = p - a - np.outer(np.clip(t, 0, far + longer), way); h = (off * n).sum(1); side = np.linalg.norm(off - h[:, None] * n, axis=1); need = np.sqrt(np.maximum(0, radius ** 2 - side ** 2))
    return p + n * np.where(on & (side < radius) & (h < need), (need - h) * .6, 0)[:, None]

class Strand:
    """A long strand of Sway.cs."""
    def __init__(s, body, name, beat):
        s.bone = sorted(n for n in BONES if n.startswith(name + "_")); s.anchor, s.beat = PARENT[s.bone[0]], beat; tips = [np.array(TO.T @ np.array(back.inverted() @ rig.data.bones[b].tail_local)) if False else J3[c] if (c := next((x for x in BONES if PARENT[x] == b), None)) else J3[b] + (J3[b] - J3[PARENT[b]]) * .9 for b in s.bone]
        s.axis = [unit(t - J3[b]) for t, b in zip(tips, s.bone)]; s.length = [np.linalg.norm(t - J3[b]) * body.size[b] for t, b in zip(tips, s.bone)]; n = len(s.bone); s.hold = [9 + (.5 - 9) * math.sqrt((i + .5) / n) for i in range(n)]; s.now = None; s.time = 0
    def move(s, body, dt, moved, cape=None):
        lies = getattr(body, "lying", 0); top = body.at[s.bone[0]].copy(); H = body.D[s.anchor]; n = len(s.bone); ahead = vec(0, 0, 1)
        if s.now is None:
            s.now, q = [], top
            for i in range(n): q = q + H @ s.axis[i] * s.length[i]; s.now.append(q)
            s.last = [q.copy() for q in s.now]
        rush = min(np.linalg.norm(moved) / dt, 7) * 1.6; s.now = [q - moved * .38 for q in s.now]; s.last = [q - moved * .38 for q in s.last]; steps = math.ceil(dt * 120 - .01); h = dt / steps; keep = math.exp(-3 * h); s.time += dt
        low, neck, head = body.at[B_("C_Hips")], body.at[B_("C_Neck")], body.at[B_("C_Head")]; spine, skull_, front = neck - low, head + vec(0, .09, 0), body.D[B_("C_UpperChest")] @ ahead
        if abs(front[0]) + abs(front[2]) > .2 and not lies: ahead = unit(vec(front[0], 0, front[2]))
        for _ in range(steps):
            root, T = top, H
            for i in range(n):
                want = T @ s.axis[i]; p = s.now[i]; air = vec(0, -9.5, 0) - ahead * (1.2 + math.sin(s.time * 2.1 - i * .55 + s.beat) * .9 + rush) * (1 - lies); d = p - s.last[i]; d = d * min(1, .12 / max(np.linalg.norm(d), 1e-9)); q = p + d * keep + air * h * h; free = q.copy(); q = q + (root + want * s.length[i] - q) * (1 - math.exp(-s.hold[i] * h))
                if True:
                    off = q - skull_
                    if off @ off < .0144: q = skull_ + unit(off) * .12
                    up = min(1, max(0, (q - low) @ spine / (spine @ spine))); off = q - low - spine * up; over = off @ front + BACK[1] + (BACK[0] - BACK[1]) * up
                    if up < 1 and over > 0: q = q - front * over * (1 - math.exp(-30 * h))
                    if cape is not None:                  # behind the cape, wherever that hangs now
                        rel = cape - q; deep = rel @ front; near_ = np.linalg.norm(rel - np.outer(deep, front), axis=1) < .12
                        if near_.any() and (over := .045 - deep[near_].min()) > 0 and over < .22: q = q - front * over * (1 - math.exp(-40 * h))
                    off = q - head; stop = vec(0, 0, 0)
                    if off[1] > -.45: stop -= ahead * max(0, off @ ahead + .06)
                    stop[1] -= max(0, off[1] - .1); stop *= (1 - math.exp(-60 * h)) * (1 - lies); q = q + stop; free = free + stop
                    off = q - low - spine * up
                    if off @ off < .0169: q = q + unit(off) * (.13 - np.linalg.norm(off))
                q[1] = max(q[1], .03); way = unit(q - root); a = angle_of(between(want, way)); way = way if a < 35.5 else part_of(between(want, way), 35.5 / a) @ want; s.last[i] = p + (q - free); s.now[i] = root + way * s.length[i]; T = between(want, way) @ T; body.D[s.bone[i]] = T; body.fixed[s.bone[i]] = root.copy(); root = s.now[i]
BACK = .12, .21                                       # so far her long hair stays behind the middle of her back: at the neck, at the hips. Cape and robe fit under it

# ---------------------------------------------------------------- the staff: it stands in her fist and leans where the arm reaches, it does not follow the wrist; when she lies it lies beside her
def hold_staff(body):
    if "Staff" not in body.D: return
    hand, sh = body.at["Staff"], body.at[B_("L_UpperArm")]; fell = getattr(body, "fell", 0); axis = TO.T @ np.array(STAFF_UP); size = body.size["Staff"]
    way = hand - sh; way = body.staff_way if body.staff_way is not None else unit(vec(way[0] * .5 + .10, max(.75, .85 + way[1]), way[2] * 1.1 - .10)); at = hand.copy(); at += way * max(0, .02 - (at + way * STAFF_ENDS[0] * size)[1]) / max(.3, way[1])
    if body.lying: hd = body.at[B_("C_Head")]; at = at + (vec(.40, .035, hd[2] + .22) - at) * smooth(body.lying)
    if fell: hips = body.at[B_("C_Hips")]; way = unit(slerp(way, unit(vec(-.10, 0, -1)), smooth(fell))); at = at + (vec(hips[0] - .40, .035, hips[2] - .1) - at) * smooth(fell)
    body.D["Staff"] = look(way, vec(1, 0, 0)) @ look(axis, TO.T @ np.array(STAFF_FLAT)).T; body.fixed["Staff"] = at          # the ring shows its open side to us
def fists(body, left=1., right=.25):
    for k, x, s_ in (("L", left, 1), ("R", right, -1)):
        for f in ("Index", "Middle", "Ring", "Little"):
            q = body.D[B_(f"{k}_Hand")]
            for j, a in ((1, 68), (2, 80), (3, 50)):
                q = q @ spin((0, 0, 1), s_ * a * x)
                if B_(f"{k}_{f}{j}") in body.D: body.D[B_(f"{k}_{f}{j}")] = q
        hand = body.D[B_(f"{k}_Hand")]                                     # the thumb lies across the bent fingers (owner, 29 December 2026: "why she have thumb up?"): where each of its bones points, seen from the hand
        for j, way in ((1, (-.80, -.50, .24)), (2, (-.66, -.36, -.62)), (3, (-.05, .05, -1))):
            a, b = B_(f"{k}_Thumb{min(j, 2)}"), B_(f"{k}_Thumb{min(j, 2) + 1}")
            if a in J3 and b in J3 and B_(f"{k}_Thumb{j}") in body.D: body.D[B_(f"{k}_Thumb{j}")] = hand @ part_of(between(unit(J3[b] - J3[a]), unit(vec(s_ * way[0], way[1], way[2]))), x)
class Dress:
    def __init__(s, body): s.sheets = [Sheet(body, n) for n in sorted({b.split("_")[1] for b in BONES if b.startswith("Cloth_")})]; s.strands = [Strand(body, n, i * 1.9) for i, n in enumerate(sorted({b.rsplit("_", 1)[0] for b in BONES if b.startswith("Hair_tail_")}))]
    def move(s, body, dt, moved=vec(0, 0, 0)):
        body.place()
        for q in s.sheets: q.move(body, dt, moved)
        cape = next((q.now.reshape(-1, 3) for q in s.sheets if q.cape), None)
        for q in s.strands: q.move(body, dt, moved, cape)
        fists(body, 1., .25 + .75 * max(getattr(body, "grip", 0), getattr(body, "hold_robe", 0))); hold_staff(body); body.place()

# ---------------------------------------------------------------- how much really cuts through: pairs of faces of two parts that cross each other
from mathutils.bvhtree import BVHTree
class Cuts:
    PARTS = dict(front=("Cloth_Front",), back=("Cloth_Back",), skirt=("Cloth_Skirt",), cape=("Cloth_Cape",), sleeve=("Cloth_Sleeve",), legs=("UpperLeg", "LowerLeg", "_Hip", "_Knee", "_Foot"), hair=("Hair_tail",), arm=("LowerArm", "UpperArm", "_Elbow", "ArmTop"))
    def __init__(s, one):
        names = [g.name for g in one.vertex_groups]; main = [names[max(v.groups, key=lambda g: g.weight).group] if v.groups else "" for v in one.data.vertices]
        s.faces = {k: [tuple(p.vertices) for p in one.data.polygons if all(any(w in main[i] for w in ws) for i in p.vertices)] for k, ws in s.PARTS.items()}
    def of(s, places, a, b): return len({i for i, _ in BVHTree.FromPolygons(places, s.faces[a]).overlap(BVHTree.FromPolygons(places, s.faces[b]))})
    def all(s, places): return {f"{a}/{b}": s.of(places, a, b) for a, b in (("front", "legs"), ("back", "legs"), ("cape", "sleeve"), ("cape", "arm"), ("hair", "cape"), ("hair", "back"))}

# ---------------------------------------------------------------- a film: the same looks as hero_view.drawn(), but the shapes are made once and only moved
class Actor:
    def __init__(s, one, line=.0030):
        s.one, me = one, one.data; n = len(me.vertices); co = np.empty(n * 3); me.vertices.foreach_get("co", co); s.m = np.array(one.matrix_world); s.keys = {}
        if me.shape_keys:
            me.shape_keys.key_blocks[0].data.foreach_get("co", co); base = co.reshape(-1, 3).copy()
            for k in me.shape_keys.key_blocks[1:]: q = np.empty(n * 3); k.data.foreach_get("co", q); s.keys[k.name] = q.reshape(-1, 3) - base
        s.co = co.reshape(-1, 3).copy(); names = [g.name for g in one.vertex_groups]; s.names = names; r, c, w = zip(*[(v.index, g.group, g.weight) for v in me.vertices for g in v.groups if names[g.group] in JOINT and g.weight > 0]); s.r, s.c, s.w = np.array(r), np.array(c), np.array(w); s.sum = np.zeros(n); np.add.at(s.sum, s.r, s.w)
        me.calc_loop_triangles(); t = np.empty(len(me.loop_triangles) * 3, int); me.loop_triangles.foreach_get("vertices", t); s.tri = t.reshape(-1, 3); _, s.same = np.unique(np.round(s.co, 5), axis=0, return_inverse=True); s.same = s.same.ravel()
        s.face = any("_Face" in m.name for m in me.materials); s.line = line * (.55 if s.face else 1); mats_ = list(me.materials); s.shapes = []
        for ink in (False, True):
            q = me.copy(); o = bpy.data.objects.new("Film", q)
            if q.shape_keys: o.shape_key_clear()
            for i, m in enumerate(mats_): q.materials[i] = toon(m, (1, 1, 1) if ink or s.face else next((v for k, v in SHADES.items() if m.name.endswith(k)), (.9, .8, .85)), ink)
            if ink:
                bm = bmesh.new(); bm.from_mesh(q)
                if s.face: bmesh.ops.delete(bm, geom=[f for f in bm.faces if "_Face_00_SKIN" not in mats_[f.material_index].name], context="FACES_ONLY")
                bmesh.ops.reverse_faces(bm, faces=bm.faces); bm.to_mesh(q); bm.free()
            bpy.context.scene.collection.objects.link(o); s.shapes.append(o)
    def places(s, frame, mood=None):
        co = s.co.copy()
        for k, x in (mood or {}).items():
            if k in s.keys: co += s.keys[k] * x
        co = np.c_[co, np.ones(len(co))] @ s.m.T; tab = np.array([np.array(frame[n]) if n in frame else np.eye(4) for n in s.names])[:, :3]; out = np.zeros((len(co), 3)); np.add.at(out, s.r, np.einsum("nij,nj->ni", tab[s.c], co[s.r]) * s.w[:, None]); return out / np.maximum(s.sum, 1e-9)[:, None]
    def show(s, places, shift=(0, 0, 0)):
        a, b, c = (places[s.tri[:, k]] for k in range(3)); f = np.cross(b - a, c - a); n = np.zeros((s.same.max() + 1, 3))
        for k in range(3): np.add.at(n, s.same[s.tri[:, k]], f)
        n = n[s.same]; n /= np.maximum(np.linalg.norm(n, axis=1), 1e-12)[:, None]
        for o, p in zip(s.shapes, (places, places + n * s.line)): o.data.vertices.foreach_set("co", p.astype(np.float32).ravel()); o.data.update(); o.location = Vector(shift)
