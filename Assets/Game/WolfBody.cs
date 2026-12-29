using System.Collections.Generic;
using UnityEngine;

/// <summary>The body of the dark wolf, moved by code alone. The rules of the fight run on the ordinary Fighter, whose own body is not drawn meanwhile; this one reads from it where it is, how fast it goes, what blow it strikes and what is done to it.
/// The paws are really set down: a paw on the floor stays where it is until it is lifted, at every speed and in every turn. The bones are those agreed with the Model lead (Teams/work/evamor-2.md); their rest pose is read once, whatever axes they have.</summary>
[DefaultExecutionOrder(60)]          // after Fighter, before hair and cloth
public class WolfBody : MonoBehaviour
{
    class Bone { public Transform t; public Vector3 at; public Quaternion rest; }
    /// <summary>A leg: the joints from the body down to the ball of the paw. home: where the paw stands at rest. thick: how high the ball is over the floor.</summary>
    class Leg { public Bone top, a, b, c, d; public bool front, left; public Vector3 home, spot, from; public float swing = -1, thick, reach, curl, short_; public bool begun; }          // short_: how far the paw stays off the floor because the leg ends
    /// <summary>Bones that hang one on the other and come after: tail and mane. way: where each of them points now, in the world.</summary>
    class Trail { public Bone[] bone; public Vector3[] rest, way; public float stiff; public bool tail; }

    public Fighter Who { get; private set; }
    Bone hips, spine0, spine1, chest, neck0, neck1, head, jaw, earL, earR; readonly Leg[] legs = new Leg[4]; readonly List<Trail> trails = new(); Animator body;
    readonly Beast now = new(), goal = new(), rest = new(), still = new(); float yaw, yawing, beat, bank, speed; Vector3 was, moving; bool started; float size = 1;
    int count; bool striking; string act; float acted = -9, actFor = 1; float up_, rising, high_;

    /// <summary>The way it looks, flat on the floor, and for effects the place of its jaws and of its paws (near and far in front, near and far behind).</summary>
    public Vector3 Ahead => Quaternion.AngleAxis(yaw, Vector3.up) * Vector3.forward; public Vector3 Jaws => head.t.position + head.t.rotation * Quaternion.Inverse(head.rest) * new Vector3(0, -.05f, .28f) * size; public Vector3 Paw(int i) => legs[Of(i)].d.t.position;
    /// <summary>For the checks: how far a paw that stands slid in the last picture, and how far one is under the floor, metres; how many paws stand; how far one that should stand is over the floor.</summary>
    public float Slid { get; private set; } public float Under { get; private set; } public int Standing { get; private set; } public float Hovers { get; private set; } public bool Airy => now.loose > .05f;

    /// <summary>The model beside the fighter becomes its body. Null: the model has not the bones of the wolf. To be called while the model still stands in its rest pose.</summary>
    public static WolfBody Wear(Fighter who, GameObject model)
    {
        if (!model) return null; var bones = new Dictionary<string, Transform>(); void Walk(Transform t) { bones[t.name] = t; for (int i = 0; i < t.childCount; i++) Walk(t.GetChild(i)); } Walk(model.transform); if (!bones.ContainsKey("Wolf_Hips") || !bones.ContainsKey("Wolf_Toes_R")) return null;
        var w = model.AddComponent<WolfBody>(); w.Who = who; w.Build(bones); return w;
    }

    void Build(Dictionary<string, Transform> bones)
    {
        var back = Quaternion.Inverse(transform.rotation); size = transform.lossyScale.x; Bone B(string n) => bones.TryGetValue("Wolf_" + n, out var t) ? new Bone { t = t, at = back * (t.position - transform.position), rest = back * t.rotation } : null;
        hips = B("Hips"); spine0 = B("Spine_0"); spine1 = B("Spine_1"); chest = B("Chest"); neck0 = B("Neck_0"); neck1 = B("Neck_1"); head = B("Head"); jaw = B("Jaw"); earL = B("Ear_L"); earR = B("Ear_R");
        for (int i = 0; i < 4; i++)
        {
            bool front = i < 2, left = i % 2 == 0; string k = left ? "_L" : "_R"; var l = legs[i] = front ? new Leg { top = B("Shoulder" + k), a = B("UpperArm" + k), b = B("LowerArm" + k), c = B("Hand" + k), d = B("Fingers" + k) } : new Leg { a = B("Thigh" + k), b = B("Shin" + k), c = B("Hock" + k), d = B("Toes" + k) };
            l.front = front; l.left = left; l.home = new Vector3(l.d.at.x, 0, l.d.at.z); l.thick = l.d.at.y; l.reach = ((l.b.at - l.a.at).magnitude + (l.c.at - l.b.at).magnitude) * .995f;
        }
        void Hang(string n, float stiff, bool tail)
        {
            var b = new List<Bone>(); for (int k = 0; B(n + k) is { } x; k++) b.Add(x); if (b.Count == 0) return; var t = new Trail { bone = b.ToArray(), rest = new Vector3[b.Count], way = new Vector3[b.Count], stiff = stiff, tail = tail };
            for (int k = 0; k < b.Count; k++) t.rest[k] = k + 1 < b.Count ? (b[k + 1].at - b[k].at).normalized : k > 0 ? t.rest[k - 1] : Vector3.back; trails.Add(t);
        }
        Hang("Tail_", 9, true); for (int c = 0; B("Mane_" + c + "_0") != null; c++) Hang("Mane_" + c + "_", 14, false);
    }

    /// <summary>So much of such a move is over when it does what it is for.</summary>
    public const float Draws = .32f;
    /// <summary>Something it does that is no blow, for so many seconds: "howl", "smoke".</summary>
    public void Act(string name, float seconds) { act = name; acted = Time.time; actFor = Mathf.Max(.1f, seconds); }

    /// <summary>It is somewhere else at once: nothing is carried over from the old place.</summary>
    public void Appear() => started = false;

    void LateUpdate()
    {
        if (!Who || hips == null) return; float dt = Mathf.Min(Time.deltaTime, 1 / 30f); if (dt <= 0) return; beat += dt;
        var shown = Who.Shows; var at = Who.Drawn; at.y += shown.high; if (!started || (at - was).sqrMagnitude > 2.2f) Begin(at);
        var step = at - was; was = at; step.y = 0; moving = Vector3.Lerp(moving, step / dt, 1 - Mathf.Exp(-14 * dt)); speed = moving.magnitude;
        Turn(shown, dt); Choose(shown, dt); rising = Mathf.Lerp(rising, (at.y - high_) / dt, 1 - Mathf.Exp(-20 * dt)); high_ = at.y; up_ = Mathf.MoveTowards(up_, shown.high > .02f ? 1 : 0, dt * 8);
        transform.SetPositionAndRotation(at, Quaternion.AngleAxis(yaw, Vector3.up)); Trunk(dt); Slid = Under = Hovers = 0; Standing = 0; Step(at, dt); for (int i = 0; i < 4; i++) Stretch(legs[i], i, dt); foreach (var t in trails) Follow(t, dt); Smokes(shown, dt);
    }

    // ---------------------------------------------------------------- what it is made of

    float thick_;
    /// <summary>Smoke leaves it at the mane, along the back, at the tail and at the paws, and its eyes burn (SpiritArms.cs). It lies back in a run, stands high when the wolf is angry, and thins when the wolf lies.</summary>
    void Smokes(in Fighter.Seen shown, float dt)
    {
        float hides = Who.Unseen ? .25f : shown.gone ? 0 : shown.lies ? .5f : 1; thick_ = Mathf.MoveTowards(thick_, hides, dt * 4); if (thick_ <= 0) return; var root = transform.rotation; Vector3 up = Vector3.up, behind = root * Vector3.back, air = -moving; float wild = 1 + .5f * now.mane; int own = 0;
        foreach (var t in trails) { if (t.tail) for (int k = 2; k < t.bone.Length; k += 2) Leaves(t.bone[k].t.position, (t.way[k] + up * .25f).normalized, .46f, .13f); else { int k = t.bone.Length - 1; Leaves(t.bone[Mathf.Min(1, k)].t.position, (t.way[k] + up * .35f).normalized, .34f * wild, .10f); } }
        for (int i = 0; i < 3; i++) { var b = i == 0 ? chest : i == 1 ? spine1 : spine0; if (b == null) continue; var over = b.t.rotation * Quaternion.Inverse(b.rest); Leaves(b.t.position + over * new Vector3(0, .16f * size, 0), (over * up * .8f + behind * .8f).normalized, .40f * wild, .13f); }
        foreach (var l in legs) Leaves(l.d.t.position, (up * .8f + behind * .5f).normalized, .22f, .08f);
        var skull = head.t.rotation * Quaternion.Inverse(head.rest); for (int s = -1; s < 2; s += 2) SpiritArt.Eye(head.t.position + skull * (new Vector3(s * EyeOut, EyeUp, EyeAhead) * size), .05f * size, shown.gone ? 0 : Mathf.Clamp01(thick_ * 1.4f), s);
        void Leaves(Vector3 at, Vector3 way, float far, float wide) => SpiritArt.Plume(at, way, far * size, wide * size, air, thick_, own++ * 1.7f);
    }
    /// <summary>Where the eyes are, seen from the bone of the head: aside, up, ahead, metres. Of the stand-in, until the model is there.</summary>
    const float EyeOut = .062f, EyeUp = .055f, EyeAhead = .115f;

    void Begin(Vector3 at)
    {
        started = true; was = at; high_ = at.y; rising = 0; moving = Vector3.zero; yaw = Heading(Who.Aim); yawing = 0; WolfMoves.Lurks.CopyTo(now); var turn = Quaternion.AngleAxis(yaw, Vector3.up); foreach (var l in legs) { l.spot = at + turn * l.home * size; l.spot.y = at.y; l.swing = -1; } foreach (var t in trails) for (int k = 0; k < t.way.Length; k++) t.way[k] = turn * t.rest[k];
    }
    static float Heading(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

    /// <summary>It looks at its enemy; where it runs, it looks where it runs. Slowly it may go backwards.</summary>
    void Turn(in Fighter.Seen shown, float dt)
    {
        if (shown.lies || shown.flies || shown.dizzy) { yawing = 0; return; }
        var way = Who.Aim; if (speed > 1.1f && shown.pose == null && (speed > 2.4f || Vector3.Dot(moving, way) > 0)) way = moving; if (way.sqrMagnitude < 1e-4f) return;
        float off = Mathf.DeltaAngle(yaw, Heading(way)), most = shown.pose != null ? 1100 : 620, want = Mathf.Clamp(off * 13, -most, most); yawing = Mathf.Lerp(yawing, want, 1 - Mathf.Exp(-22 * dt)); yaw += yawing * dt; if (yaw > 360) yaw -= 360; else if (yaw < -360) yaw += 360;
    }

    /// <summary>Which pose it is headed for, and how fast it gets there.</summary>
    void Choose(in Fighter.Seen shown, float dt)
    {
        float breath = .5f + .5f * Mathf.Sin(beat * 2.6f), run = Mathf.InverseLerp(1.9f, 3.6f, speed), walk = Mathf.InverseLerp(.2f, .9f, speed); var calm = shown.fights ? Beast.Mix(WolfMoves.Lurks, WolfMoves.Breathes, breath, still) : Beast.Mix(WolfMoves.Stands, WolfMoves.Breathes, breath * .25f, still);
        Beast.Mix(calm, WolfMoves.Prowls, walk, rest); if (run > 0) Beast.Mix(rest, WolfMoves.Runs, run, rest);
        bool strikes = shown.pose != null; if (strikes && !striking) count++; striking = strikes; float fast = 12;
        float since = (Time.time - acted) / actFor;
        if (shown.lies || shown.gone) { WolfMoves.Lies.CopyTo(goal); fast = 9; }
        else if (shown.flies) { WolfMoves.Floats.CopyTo(goal); goal.chest.y += Mathf.Clamp(rising * .07f, -.28f, .28f); fast = 12; }
        else if (strikes) { WolfMoves.At(WolfMoves.Of(shown.pose, count), rest, shown.draws, shown.holds, shown.leaves, goal); fast = 60; }
        else if (act != null && since < 1) { WolfMoves.At(WolfMoves.Of(act, 0), rest, Mathf.Clamp01(since / Draws), since * 3, Mathf.InverseLerp(.80f, 1, since), goal); if (act == "howl") goal.head += 3 * Mathf.Sin(beat * 19); fast = 40; }
        else if (shown.hurt) { WolfMoves.Flinches.CopyTo(goal); fast = 30; }
        else if (shown.dizzy) { Beast.Mix(WolfMoves.Dazed, WolfMoves.Dazed, 0, goal); goal.roll += 7 * Mathf.Sin(beat * 2.4f); goal.hips.x += .05f * Mathf.Sin(beat * 2.4f + 1); goal.neck += 6 * Mathf.Sin(beat * 1.7f); fast = 9; }
        else if (shown.ducks) { WolfMoves.Ducks.CopyTo(goal); fast = 22; }
        else if (shown.won) { WolfMoves.Sits.CopyTo(goal); goal.jaw += .12f * Mathf.Sin(beat * 9); fast = 5; }
        else Beast.Mix(rest, rest, 0, goal);
        Beast.Mix(now, goal, 1 - Mathf.Exp(-fast * dt), now);
    }

    // ---------------------------------------------------------------- the trunk

    bool East => Mathf.Sin(yaw * Mathf.Deg2Rad) >= 0;          // to the right of the picture: its right side is the one we see
    float Side => East ? 1 : -1;
    /// <summary>The paw with this number of a pose: near and far in front, near and far behind.</summary>
    int Of(int i) => i / 2 * 2 + ((i % 2 == 0) == East ? 1 : 0);
    int Role(int leg) => leg / 2 * 2 + ((leg % 2 == 1) == East ? 0 : 1);

    float phase, gallop, trot, period = .8f, duty = .62f;
    void Trunk(float dt)
    {
        // How the back works in each gait: in a walk hips and shoulders sink in turns, in a trot the whole body springs, in a gallop it bends and stretches.
        float go = Mathf.InverseLerp(.15f, .8f, speed) * (1 - now.loose), a = phase * Mathf.PI * 2; float w = go * (1 - trot) * (1 - gallop), t = go * trot * (1 - gallop), g = go * gallop;
        float hipsUp = w * .018f * Mathf.Cos(2 * a) - t * .030f * Mathf.Cos(2 * a) + g * .070f * Mathf.Sin(a + 2.2f), chestUp = w * .018f * Mathf.Cos(2 * a + 1.6f) - t * .030f * Mathf.Cos(2 * a) + g * .070f * Mathf.Sin(a + .4f), bend = g * 15 * Mathf.Sin(a + 2.9f), nod = w * 3 * Mathf.Sin(2 * a) - g * 7 * Mathf.Sin(a + .4f);
        bank = Mathf.Lerp(bank, Mathf.Clamp(yawing * speed * .012f, -14, 14), 1 - Mathf.Exp(-8 * dt)); float roll = now.roll * -Side - bank, arch = now.arch + bend, turnIn = Mathf.Clamp(yawing * .05f, -22, 22);

        // Hips and chest have their heights; the pitch of the trunk is the line between them.
        var root = transform.rotation; var line = chest.at - hips.at; float far = line.magnitude, restPitch = Mathf.Asin(line.y / far) * Mathf.Rad2Deg, rise = line.y + (now.chest.y + chestUp - now.hips.y - hipsUp) * size, pitch = Mathf.Asin(Mathf.Clamp(rise / far, -.95f, .95f)) * Mathf.Rad2Deg - restPitch;
        var middle = (now.hips.x + now.chest.x) * .5f; var place = hips.at + new Vector3(0, (now.hips.y + hipsUp) * size, middle * size + (1 - Mathf.Cos((pitch + restPitch) * Mathf.Deg2Rad)) * far * (pitch > 0 ? .2f : .5f));
        // Lying it is on the floor with its side, not with its legs.
        hips.t.position = transform.position + root * place; float see = now.yaw * -Side * -1;
        Quaternion Bent(float up, float to, float over) => Quaternion.AngleAxis(to, Vector3.up) * Quaternion.AngleAxis(-up, Vector3.right) * Quaternion.AngleAxis(over, Vector3.forward);
        void Set(Bone b, Quaternion turn) { if (b != null) b.t.rotation = root * turn * b.rest; }
        Set(hips, Bent(pitch + arch, -turnIn, roll)); Set(spine0, Bent(pitch + arch * .4f, -turnIn * .4f, roll)); Set(spine1, Bent(pitch - arch * .4f, turnIn * .3f + see * .2f, roll)); Set(chest, Bent(pitch - arch, turnIn * .8f + see * .4f, roll));
        float hang = roll * (1 - now.loose * .1f); Set(neck0, Bent(pitch * .5f + now.neck * .7f + nod, turnIn * 1.1f + see * .7f, hang * .7f)); Set(neck1, Bent(pitch * .25f + now.neck + nod * .6f, turnIn * 1.4f + see * .9f, hang * .5f));
        var skull = Bent(now.head + nod * .3f, turnIn * 1.7f + see * 1.2f, hang * (now.loose > 0 ? 1 : .3f)); Set(head, skull); Set(jaw, skull * Quaternion.AngleAxis(34 * now.jaw, Vector3.right));
        Set(earL, skull * Quaternion.AngleAxis(-58 * now.ears, Vector3.right) * Quaternion.AngleAxis(-14 * now.ears, Vector3.up)); Set(earR, skull * Quaternion.AngleAxis(-58 * now.ears, Vector3.right) * Quaternion.AngleAxis(14 * now.ears, Vector3.up));
    }

    // ---------------------------------------------------------------- the paws

    /// <summary>When each paw is lifted, in parts of one round: left and right in front, left and right behind.</summary>
    static readonly float[] Walks = { .25f, .75f, 0, .5f }, Trots = { 0, .5f, .5f, 0 }, Gallops = { .46f, .60f, 0, .13f };

    void Step(Vector3 at, float dt)
    {
        float t = speed > (trot > .5f ? 1.35f : 1.6f) ? 1 : 0, g = speed > (gallop > .5f ? 2.9f : 3.3f) ? 1 : 0; trot = Mathf.MoveTowards(trot, t, dt * 6); gallop = Mathf.MoveTowards(gallop, g, dt * 6);
        // One round takes less time the faster it goes, but the strides grow as well.
        period = gallop > .5f ? Mathf.Lerp(.46f, .34f, Mathf.InverseLerp(3, 8, speed)) : trot > .5f ? Mathf.Lerp(.56f, .44f, Mathf.InverseLerp(1.4f, 3.3f, speed)) : Mathf.Lerp(1.05f, .66f, Mathf.InverseLerp(.3f, 1.6f, speed)); duty = gallop > .5f ? .30f : trot > .5f ? .46f : .64f;
        bool goes = speed > .22f; if (goes) phase = Mathf.Repeat(phase + dt / period, 1); var turn = Quaternion.AngleAxis(yaw, Vector3.up); int lifted = 0; foreach (var l in legs) if (l.swing >= 0) lifted++;
        for (int i = 0; i < 4; i++)
        {
            var l = legs[i]; var home = at + turn * (l.home + new Vector3(0, 0, goes ? 0 : (i is 0 or 3 ? .09f : -.09f) + (i > 1 ? -.03f : .03f))) * size; home.y = at.y; float when = gallop > .5f ? Gallops[i] : trot > .5f ? Trots[i] : Walks[i], p = Mathf.Repeat(phase - when, 1); var before = l.spot;
            float air = (1 - duty) * period, off = new Vector2(l.spot.x - home.x, l.spot.z - home.z).magnitude; bool far = off > (goes ? .62f : .34f) * size || l.short_ > .035f * size;
            if (l.swing < 0 && (goes ? p < 1 - duty && !l.begun || far : off > .07f * size && lifted < 2 && (lifted == 0 || legs[3 - i].swing >= 0) || far)) { l.swing = 0; l.from = l.spot; l.begun = true; lifted++; }
            if (p >= 1 - duty) l.begun = false;
            if (l.swing >= 0)
            {
                float time = goes ? Mathf.Min(air, far ? .14f : 1) : .17f; l.swing = Mathf.Min(1, l.swing + dt / time); float left = (1 - l.swing) * time; var to = home + moving * (left + (goes ? duty * period * .5f : 0)); var way = to - home; float most = .50f * size; if (left < .05f && way.magnitude > most) to = home + way.normalized * most;
                float s = Mathf.SmoothStep(0, 1, l.swing), high = (gallop > .5f ? .17f : trot > .5f ? .13f : .08f) * size * Mathf.Clamp01(.4f + (to - l.from).magnitude * 2); l.spot = Vector3.Lerp(l.from, to, s); l.spot.y = at.y + high * Mathf.Sin(l.swing * Mathf.PI); l.curl = Mathf.Sin(l.swing * Mathf.PI) * (goes ? 1 : .5f); if (l.swing >= 1) { l.swing = -1; l.spot.y = at.y; l.curl = 0; }
            }
            else { l.spot.y = at.y; if (now.held[Role(i)] < .01f && now.loose < .01f) { Standing++; Slid = Mathf.Max(Slid, new Vector2(l.spot.x - before.x, l.spot.z - before.z).magnitude); } }
        }
    }

    /// <summary>The leg goes to its paw: first the paw, then the joint above it, then the two long bones between that and the body.</summary>
    void Stretch(Leg l, int i, float dt)
    {
        int role = Role(i); float held = now.held[role]; var root = transform.rotation; Vector3 ahead = root * Vector3.forward, right = root * Vector3.right, spot = l.spot; float curl = l.curl;
        if (held > 0) { var o = now.paw[role]; var there = transform.position + root * l.home * size + (ahead * o.x + Vector3.up * Mathf.Max(0, o.y)) * size + right * (o.z * Side * size); spot = Vector3.Lerp(spot, there, held); curl = Mathf.Lerp(curl, Mathf.Clamp01(o.y * 1.6f), held); if (o.y <= 0 && held > .9f && l.swing < 0) { l.spot = there; l.spot.y = transform.position.y; } }
        var trunk = l.front ? chest : hips; var turn = trunk.t.rotation * Quaternion.Inverse(trunk.rest); var axis = turn * Vector3.right; Vector3 down = Vector3.down;
        if (now.loose > 0)
        {
            // In the air and lying the legs hang from the body, a little bent, each by itself.
            float wave = .10f * Mathf.Sin(beat * 7 + i * 1.9f) * up_, out_ = l.front ? .16f : -.14f; var hang = trunk.t.position + turn * ((l.d.at - trunk.at) * .84f + new Vector3((l.left ? 1 : -1) * .02f, .02f + i % 2 * .05f, out_ + wave + i % 2 * .10f) * size); hang.y = Mathf.Max(hang.y, transform.position.y - 0 + l.thick * .6f);
            spot = Vector3.Lerp(spot, hang - Vector3.up * l.thick * (1 - now.loose), now.loose); curl = Mathf.Lerp(curl, .6f, now.loose); down = Vector3.Slerp(Vector3.down, turn * Vector3.down, now.loose).normalized; axis = Vector3.Slerp(right, axis, now.loose).normalized;
        }
        else axis = Vector3.Slerp(right, axis, .5f).normalized;
        var ball = spot + Vector3.up * (l.thick * (1 - now.loose));
        // The part over the paw: straight as at rest while it stands, folded back while it is carried, and drawn out when the body is far away.
        Vector3 foot = l.d.at - l.c.at; float long_ = foot.magnitude; Quaternion level = Quaternion.LookRotation(Vector3.Cross(axis, -down).normalized, -down); var bent = level * (Quaternion.AngleAxis((l.front ? 62 : 34) * curl, Vector3.right) * foot);
        if (!l.front && now.sits > 0) bent = Vector3.Slerp(bent.normalized, level * Vector3.forward * .97f + down * .24f, now.sits).normalized * long_;
        if (l.top != null) { var hangs = ball - l.top.t.position; float swing = Mathf.Clamp(Mathf.Atan2(Vector3.Dot(hangs, level * Vector3.forward), Vector3.Dot(hangs, down)) * Mathf.Rad2Deg - Mathf.Atan2(l.d.at.z - l.top.at.z, l.top.at.y - l.d.at.y) * Mathf.Rad2Deg, -48, 62); l.top.t.rotation = Quaternion.AngleAxis(-swing * .42f, axis) * turn * l.top.rest; }
        var hip = l.a.t.position; float x = (l.b.at - l.a.at).magnitude, y = (l.c.at - l.b.at).magnitude; var pull = (ball - hip).normalized; for (int k = 0; k < 4 && (ball - bent - hip).magnitude > l.reach; k++) bent = Vector3.Slerp(bent, pull * long_, .4f).normalized * long_;
        var ankle = ball - bent; var to = ankle - hip; float d = Mathf.Clamp(to.magnitude, Mathf.Abs(x - y) + .02f, l.reach); to = to.normalized; ankle = hip + to * d;
        // The elbow folds to the back, the knee of the hind leg to the front.
        var aside = Vector3.Cross(axis, to).normalized * (l.front ? 1 : -1); float c = Mathf.Clamp((x * x + d * d - y * y) / (2 * x * d), -1, 1); var joint = hip + to * (x * c) + aside * (x * Mathf.Sqrt(1 - c * c));
        Point(l.a, l.b.at - l.a.at, joint - hip, axis); Point(l.b, l.c.at - l.b.at, ankle - joint, axis); Point(l.c, foot, bent, axis); var toe = level * Quaternion.AngleAxis(48 * curl, Vector3.right); l.d.t.rotation = toe * l.d.rest; if (now.loose < .01f) { float over = l.d.t.position.y - l.thick - transform.position.y; Under = Mathf.Max(Under, -over); l.short_ = l.swing < 0 && held < .01f ? over : 0; if (l.swing < 0 && held < .01f && up_ <= 0 && goal.loose <= 0 && speed < .5f) Hovers = Mathf.Max(Hovers, over); } else l.short_ = 0;
    }

    /// <summary>The bone, which at rest points along "own", now points along "way" and keeps its side.</summary>
    static void Point(Bone b, Vector3 own, Vector3 way, Vector3 axis) => b.t.rotation = Quaternion.LookRotation(way, Vector3.Cross(way, axis)) * Quaternion.Inverse(Quaternion.LookRotation(own, Vector3.Cross(own, Vector3.right))) * b.rest;

    // ---------------------------------------------------------------- tail and mane

    void Follow(Trail t, float dt)
    {
        var up = (t.tail ? hips : neck0).t; var from = up.rotation * Quaternion.Inverse((t.tail ? hips : neck0).rest); var side = transform.rotation * Vector3.right; float wave = Mathf.InverseLerp(.3f, 4, speed);
        for (int k = 0; k < t.bone.Length; k++)
        {
            Vector3 want;
            if (t.tail) { float lift = now.tail + 6 * k * (now.tail > -30 ? .4f : 1) + (4 + 7 * wave) * Mathf.Sin(beat * (3 + 9 * wave) - k * .8f); var level = Quaternion.AngleAxis(7 * Mathf.Sin(beat * 1.7f - k * .7f) * (1 - now.loose), Vector3.up) * transform.rotation; want = Vector3.Slerp(level * new Vector3(0, Mathf.Sin(lift * Mathf.Deg2Rad), -Mathf.Cos(lift * Mathf.Deg2Rad)), from * t.rest[k], now.loose * .8f); }
            else { want = from * t.rest[k]; if (now.mane > 0) want = (want + (t.bone[0].t.position - neck1.t.position).normalized * (now.mane * .55f)).normalized; want = (want - moving * (.03f * (k + 1))).normalized; }
            t.way[k] = Vector3.Slerp(t.way[k], want, 1 - Mathf.Exp(-t.stiff * (1 - k * .09f) * 1.6f * dt)).normalized;
            Vector3 at = t.bone[k].t.position, tip = at + t.way[k] * (.12f * size); float low = transform.position.y + .05f * size; if (tip.y < low) { t.way[k].y += (low - tip.y) / (.12f * size); t.way[k] = t.way[k].normalized; }
            t.bone[k].t.rotation = Quaternion.FromToRotation(from * t.rest[k], t.way[k]) * from * t.bone[k].rest;
        }
    }
}

public partial class Fighter
{
    /// <summary>What a body that is not this fighter's own must know of it. pose: the name of the blow it strikes, null: none; draws: 0 to 1 until the blow lands; holds: 0 to 1 while it stays there; leaves: 0 to 1 on the way back; high: metres over its place on the floor.</summary>
    public struct Seen { public string pose; public float draws, holds, leaves, high; public bool lies, flies, hurt, dizzy, ducks, won, gone, fights; }
    public Seen Shows
    {
        get
        {
            bool blow = move != null; float after = Mathf.Max(.12f, strike.recover * .8f);
            return new Seen
            {
                pose = blow ? strike.pose ?? strike.name ?? "" : null, draws = blow ? landed ? 1 : Mathf.Clamp01(raised / Mathf.Max(.01f, strike.windup)) : 0, holds = blow && landed ? Mathf.Clamp01(held / Mathf.Max(.01f, strike.hold)) : 0, leaves = blow && landed ? Mathf.Clamp01((held - strike.hold) / after) : 0,
                high = lift, lies = Lying, gone = !Alive, flies = Alive && (flying || tossed > 0), hurt = Alive && stun > 0 && hurting < .22f, dizzy = Alive && stun > 0, ducks = current is "dodge" or "block", won = current == "win", fights = Arena.Fighting || Playground.On,
            };
        }
    }
}
