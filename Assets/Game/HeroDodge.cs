using UnityEngine;

/// <summary>How a hero gets out of the way of a blow: a quick side step with a clear line, or, where the place behind the attacker is free, a slip round to its back. Key poses, and feet that really step: a foot on the floor stays where it is until it is lifted.</summary>
public partial class Hero
{
    const float Aside = .40f, Around_ = .48f;         // seconds of the side step and of the slip
    const float Wide_ = .80f, Back_ = .82f, Past_ = .66f;          // metres: how far aside; how far behind the attacker the slip ends; how far beside it she passes
    float evade = -1, evadeTime, evadeSide, evadeWide, evadeFar; bool behind; Fighter evadeBy; Vector3 evadeFrom, evadeTo, evadeMid; Pose evadeStart;          // evade: seconds since it began, -1: no dodge; Side: 1 or -1; Far: metres to the attacker when it began
    struct Swing { public int foot; public float from, to; public Vector3 a, b, toe, turn; } readonly Swing[] swings = new Swing[4]; int steps; readonly Vector3[] treads = new Vector3[2], toes = new Vector3[2];          // foot 0: the left one, 1: the right one; toes: where they point

    /// <summary>For the checks: a dodge is under way, how much of it is done, whether it leads behind the attacker, how long its way is.</summary>
    public bool Evades => evade >= 0; public float Evaded => evade < 0 ? 1 : Mathf.Clamp01(evade / evadeTime); public bool Behind => behind; public float EvadeWay { get; private set; }
    /// <summary>For the checks: she dodges a blow of this one now.</summary>
    public void Elude(Fighter by, bool rested = true, bool shot = false) { if (rested) evadeAt = -9; Slip(by, shot); }

    static bool OnCourt(Vector3 p) => Mathf.Abs(p.x) < Edge - .1f && p.z < Back - .05f && p.z > Front_ + .05f;
    /// <summary>Nobody but these two stands there, and it is on the court.</summary>
    bool Clear(Vector3 p, Fighter by, float room) { if (!OnCourt(p)) return false; foreach (var f in All) if (f != this && f != by && f.Alive && Flat(f.transform.position - p).sqrMagnitude < room * room) return false; return true; }

    static float Ease(float u) { u = Mathf.Clamp01(u / .85f); return 1 - (1 - u) * (1 - u); }
    /// <summary>The place at this share of the dodge.</summary>
    Vector3 Way(float u)
    {
        var across = Vector3.Cross(Vector3.up, evadeTo) * evadeSide; if (!behind) return evadeFrom + (across * evadeWide - evadeTo * .14f) * Ease(u);
        float s = .55f * Ease(u) + .45f * Mathf.SmoothStep(0, 1, Mathf.Clamp01(u / .92f)), a = s * Mathf.PI; return evadeMid - evadeTo * (Mathf.Cos(a) * Mathf.Lerp(evadeFar, Back_, s)) + across * (Mathf.Sin(a) * Past_);
    }
    /// <summary>Half of the slip is done: from here on she looks back at the attacker.</summary>
    bool Beyond(float u) => behind && Vector3.Dot(Way(u) - evadeMid, evadeTo) > 0;

    /// <summary>Slips out of a blow. Whoever fights hand to hand goes behind the attacker if there is room, everybody else, and against shots, steps aside.</summary>
    void Slip(Fighter by, bool shot = false)
    {
        if (Form == Form.Wolf) { Smokes_(); return; }
        var at = Flat(transform.position); evadeMid = Flat(by.transform.position); evadeTo = evadeMid - at; evadeFar = evadeTo.magnitude; evadeTo = evadeFar < .05f ? Aim : evadeTo / evadeFar; evadeFrom = at; evadeBy = by;
        var left = Right ? 1 : 0; treads[1 - left] = at + Frame.Spot(Tame(Posed.leadFoot)); treads[left] = at + Frame.Spot(Tame(Posed.rearFoot)); toes[1 - left] = Frame.Spot(Feet.leadKnee).normalized; toes[left] = Frame.Spot(Feet.rearKnee).normalized;          // where the feet stand now, before she turns
        static Vector3 Tame(Vector3 p) => new(Mathf.Clamp(p.x, -.5f, .5f), 0, Mathf.Clamp(p.z, -.3f, .3f));
        prey = by; open = 1.2f; within = shot ? job == Job.Warrior ? PointFar : FistFar : 99; Dodges++; Sound.Play(Cue.Evade); Texts.Say(this, Texts.Evaded, Texts.Event);

        behind = false; float toUs = evadeTo.x > 0 ? 1 : -1;          // this side is the one nearer to us
        if (!Kit.Far && by.Alive && !by.Firm && evadeFar < 1.7f && Mathf.Abs(evadeTo.x) > .35f && Clear(evadeMid + evadeTo * Back_, by, .5f))
            for (int k = 0; k < 2 && !behind; k++) { evadeSide = k == 0 ? toUs : -toUs; behind = true; for (float u = .2f; u < .9f && behind; u += .12f) behind = Clear(Way(u), by, .32f); }
        if (!behind)
        {
            evadeSide = transform.position.z > .3f == toUs > 0 ? 1 : -1; evadeWide = 0; float first = evadeSide;          // towards the middle of the depth, if there is as much room there
            for (float wide = Wide_; wide > .4f && evadeWide == 0; wide -= .15f) foreach (float side in stackalloc[] { first, -first }) if (evadeWide == 0 && Clear(at + Vector3.Cross(Vector3.up, evadeTo) * (side * wide), by, .42f)) { evadeWide = wide; evadeSide = side; }
            if (evadeWide == 0) { evadeWide = .45f; evadeSide = first; }
        }

        evadeTime = behind ? Around_ : Aside; Recover(); chain = 0; roll = 0; ward = -1; evade = 0; Safe = true; evadeStart = Posed; Face(evadeTo); current = null; Play("dodge", .05f, .0001f); Plan();
        EvadeWay = 0; var last = Way(0); for (int i = 1; i <= 16; i++) { var p = Way(i / 16f); EvadeWay += (p - last).magnitude; last = p; }
        Fx.Dust(transform.position, Flat(at - Way(.2f)).normalized * 1.8f, 8); Ghosts.Leave(this, behind ? 6 : 4, EvadeWay, evadeTime); if (this == One) Fx.Slow(.4f, .28f);
    }

    /// <summary>Which foot goes where, and when. The side step: one foot reaches out, the other follows. The slip: four quick steps around the attacker.</summary>
    void Plan()
    {
        var end = Way(1); var look = behind ? -evadeTo : evadeTo; look = new Vector3((look.x < 0 ? -1 : 1) * Mathf.Max(.62f, Mathf.Abs(look.x)), 0, look.z * .75f).normalized; bool east = look.x > 0; var near = east ? Vector3.Cross(Vector3.up, look) : Vector3.Cross(look, Vector3.up);
        Vector3 Stand_(int foot) { var p = foot == 0 == east ? Feet.leadFoot : Feet.rearFoot; return end + (look * p.x + near * p.z) * Frame.Leg; }
        Vector3 Under(int foot, float u) => Way(u) + Vector3.right * (foot == 0 ? .08f : -.08f);          // she shows us her chest, so her left foot is the right one for us
        Vector3 Toe(int foot) { var p = foot == 0 == east ? Feet.leadKnee : Feet.rearKnee; return (look * p.x + near * p.z).normalized; }
        var out_ = Vector3.Cross(Vector3.up, evadeTo) * evadeSide; int one = Vector3.Dot(treads[0] - treads[1], out_) > 0 ? 0 : 1, two = 1 - one;
        if (!behind) { steps = 2; swings[0] = new Swing { foot = one, from = 0, to = .40f, a = treads[one], b = Stand_(one), toe = toes[one], turn = Toe(one) }; swings[1] = new Swing { foot = two, from = .20f, to = .70f, a = treads[two], b = Stand_(two), toe = toes[two], turn = Toe(two) }; return; }
        steps = 4; Vector3 a = Under(one, .30f), b = Under(two, .49f), m = (toes[one] + Toe(one)).normalized, n = (toes[two] + Toe(two)).normalized;
        swings[0] = new Swing { foot = one, from = 0, to = .22f, a = treads[one], b = a, toe = toes[one], turn = m }; swings[1] = new Swing { foot = two, from = .12f, to = .40f, a = treads[two], b = b, toe = toes[two], turn = n };
        swings[2] = new Swing { foot = one, from = .36f, to = .62f, a = a, b = Stand_(one), toe = m, turn = Toe(one) }; swings[3] = new Swing { foot = two, from = .56f, to = .84f, a = b, b = Stand_(two), toe = n, turn = Toe(two) };
    }

    /// <summary>Where a foot is now; up: 0 on the floor, 1 at the top of its step. y is its height.</summary>
    public Vector3 Tread(int foot, out float up) => Tread(foot, out up, out _);
    Vector3 Tread(int foot, out float up, out Vector3 toe)
    {
        float u = Evaded; var at = treads[foot]; toe = toes[foot]; up = 0;
        for (int i = 0; i < steps; i++) { var s = swings[i]; if (s.foot != foot || u < s.from) continue; float t = Mathf.InverseLerp(s.from, s.to, u); at = Vector3.Lerp(s.a, s.b, Mathf.SmoothStep(0, 1, t)); toe = Vector3.Slerp(s.toe, s.turn, t); up = t < 1 ? Mathf.Sin(t * Mathf.PI) : 0; }
        return at + Vector3.up * (up * .13f);
    }

    /// <summary>One picture of the dodge.</summary>
    void Elude()
    {
        float dt = Time.deltaTime; if (dt <= 0) return; Safe = true; evade += dt; float u = Evaded; var by = evadeBy; var look = Beyond(u) ? -evadeTo : evadeTo;
        if (u > .8f && by && Flat(by.transform.position - transform.position) is var d && Vector3.Dot(d, look) > 0) look = d; Face(look);
        Tick(Flat(Way(u) - transform.position) / dt); if (u < 1) return;
        evade = -1; Safe = false; Play("idle", .1f); if (CanCounter && Passive(evadeAt)) Answer(2, true);
    }

    // Towards the side she goes to; the lean is turned round for the other side. Leaning is seen from the attacker: chest and hips turn out of its line, the head goes first.
    static readonly Pose
        Lean = new() { hip = new(-.16f, .70f), pelvis = -10, turn = 74, chest = -24, twist = 88, roll = 22, lead = new(.17f, .01f, .01f), rear = new(.31f, .17f, .43f), leadElbow = new(.25f, -1, .15f), rearElbow = new(.30f, -1, .02f), leadKnee = new(1, 0, .4f), rearKnee = new(.2f, 0, 1), open = 0 },
        Past = new() { hip = new(-.14f, .62f), pelvis = -6, turn = 88, chest = -14, twist = 106, roll = 16, lead = new(.19f, .09f, -.08f), rear = new(.36f, .14f, .46f), leadElbow = new(.25f, -1, .15f), rearElbow = new(.30f, -1, .02f), leadKnee = new(.9f, 0, .5f), rearKnee = new(.1f, 0, 1), open = 0 },
        Catch_ = new() { hip = new(0, .70f), pelvis = 8, turn = 64, chest = 16, twist = 64, roll = -7, lead = new(.37f, .20f, -.03f), rear = new(.46f, .04f, .21f), leadElbow = new(.25f, -1, .15f), rearElbow = new(.30f, -1, .02f), leadKnee = new(1, 0, .3f), rearKnee = new(.2f, 0, 1), open = 0 },
        // The slip: bent low into the run past the attacker, chest to us. By is the same body seen from the other side, so the turn is not a jump.
        Duck_ = new() { hip = new(.06f, .66f), pelvis = 12, turn = 90, chest = 20, twist = 90, lead = new(.35f, .21f, -.09f), rear = new(.50f, .02f, .33f), leadElbow = new(.25f, -1, .15f), rearElbow = new(.30f, -1, .02f), leadKnee = new(1, 0, .5f), rearKnee = new(.5f, 0, .8f), open = 0 },
        By = new() { hip = new(-.06f, .66f), pelvis = -12, turn = 90, chest = -20, twist = 90, lead = new(.16f, .06f, -.09f), rear = new(.32f, .19f, .34f), leadElbow = new(.25f, -1, .15f), rearElbow = new(.30f, -1, .02f), leadKnee = new(-.5f, 0, .8f), rearKnee = new(-1, 0, .5f), open = 0 };

    protected override Pose Evading
    {
        get
        {
            if (evade < 0) return DivePose is { } dive ? dive : Casts_ is { } cast ? cast : Moment_ is { } moment ? moment : Gestures_ is { } gesture ? gesture : Piercing ? PiercePose : Hopping ? HopPose : Rushing ? RushPose : Fences && base.Evading != null ? Pose.Mix(Posed, LielleMoves.Dash.At(Right), S(0, .08f, dashed)) : Armed && base.Evading != null ? Pose.Mix(Posed, Elder ? EvamorMoves.EvaDarts : EvamorMoves.MorDarts, S(0, .08f, dashed)) : Hews && base.Evading != null ? Pose.Mix(Posed, IsveigMoves.Dash, S(0, .08f, dashed)) : Slices && base.Evading != null ? Pose.Mix(Posed, SeverineMoves.Dash.At(Right), S(0, .08f, dashed)) : Conjures && base.Evading != null ? Pose.Mix(Posed, NashiraMoves.Dash, S(0, .08f, dashed)) : OwnDash is { } way && base.Evading != null ? Pose.Mix(Posed, way.low, S(0, .08f, dashed)) : base.Evading; float u = Evaded; Pose p; static float S(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));
            float roll_ = (evadeSide > 0 == evadeTo.x > 0 ? 1 : -1);          // 1: she leans towards us
            Pose Turned(Pose q, float by) { var c = Pose.Mix(q, q, 0); c.roll *= by; return c; }
            if (!behind) p = u < .24f ? Pose.Mix(evadeStart, Turned(Lean, roll_), S(-.08f, .24f, u)) : u < .5f ? Pose.Mix(Turned(Lean, roll_), Turned(Past, roll_), S(.24f, .5f, u)) : u < .76f ? Pose.Mix(Turned(Past, roll_), Turned(Catch_, roll_), S(.5f, .76f, u)) : Pose.Mix(Turned(Catch_, roll_), Stance, S(.76f, 1, u));
            else if (!Beyond(u)) p = Pose.Mix(evadeStart, Duck_, S(-.08f, .22f, u));
            else p = u < .76f ? Pose.Mix(By, Turned(Catch_, 0), S(.5f, .76f, u)) : Pose.Mix(Turned(Catch_, 0), Stance, S(.76f, 1, u));
            if (Fences) p = Pose.Mix(LielleMoves.Slips(p, Right), p, S(.76f, 1, u)); if (Armed) p = Pose.Mix(EvamorMoves.Slips(p, Guards_), p, S(.76f, 1, u)); if (Hews) p = Pose.Mix(IsveigMoves.Slips(p), p, S(.76f, 1, u)); if (Slices) p = Pose.Mix(SeverineMoves.Slips(p, Right), p, S(.76f, 1, u)); if (Conjures) p = Pose.Mix(p, NashiraMoves.Slips(p), S(0, .22f, u) * (1 - S(.76f, 1, u)));

            // The feet stand where the plan has them, whatever the body does above.
            float reach = 0; Vector3 Foot(int foot, out float heel, out Vector3 knee) { var at = Tread(foot, out float up, out var toe); knee = Frame.Along(toe).normalized; var q = Frame.Along(Flat(at - transform.position)); float far = Mathf.Sqrt((q.x - p.hip.x) * (q.x - p.hip.x) + q.z * q.z); if (up <= 0) reach = Mathf.Max(reach, far); heel = up > 0 ? 28 * up : 46 * Mathf.InverseLerp(.40f, .85f, far); q.y = at.y / Frame.Leg; return q; }
            int lead = Right ? 0 : 1; p.leadFree = p.rearFree = 0; p.leadFoot = Foot(lead, out p.leadHeel, out p.leadKnee); p.rearFoot = Foot(1 - lead, out p.rearHeel, out p.rearKnee);
            p.hip.y = Mathf.Min(p.hip.y, (Mathf.Sqrt(Mathf.Max(.16f, .95f - reach * reach)) - .95f * .22f) / .78f); return p;          // so low that the leg reaches; the same sum as in Poser
        }
    }
    /// <summary>Degrees the face is turned to us: her eyes are on the attacker, at the turn straight on us.</summary>
    protected override float? Eyes => evade < 0 ? null : !behind ? 40 : Mathf.Lerp(90, 40, Mathf.InverseLerp(0, .26f, Mathf.Abs(Vector3.Dot(Way(Evaded) - evadeMid, evadeTo))));
}
