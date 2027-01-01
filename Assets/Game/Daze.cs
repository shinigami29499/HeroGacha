using System.Collections.Generic;
using UnityEngine;

/// <summary>Three motions of whoever cannot act, all key poses of our own: dizzy on the feet; knocked away, lying and standing up; dizzy on the floor. Only the motion stands here: which one runs is said by Fighter.Dazed below.
/// Works on every body of the skeleton, small or grown, facing left or right.</summary>
public class Tumble
{
    public enum Part { None, Reels, Flies, Lies, Rises }
    public Part Now { get; private set; }
    /// <summary>On the floor, from the landing until upright.</summary>
    public bool Down => Now is Part.Lies or Part.Rises;
    /// <summary>The pose shown last.</summary>
    public Pose Shown { get; private set; } = Poses.Guard;
    /// <summary>The stance this body gets up into.</summary>
    public Pose Stands = Poses.Guard;
    /// <summary>Seconds in this part; seconds since the landing.</summary>
    public float Time_ { get; private set; } public float Since { get; private set; }

    /// <summary>Seconds: the flight of somebody who is pushed off the feet; lying still after it; standing up. The last two make up the time from the landing until upright.</summary>
    public const float Air = .28f, Still = .20f, Up = .58f;

    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);
    // Head: degrees down, towards the viewer, to the side; seen from the chest (lying) or from the floor (level 1).

    static readonly Pose
        Swim = new() { leadAxe = P(.60f, -.66f, -.46f), rearAxe = P(-.50f, -.66f, .56f), hip = new(-.03f, .74f), pelvis = 6, turn = 60, chest = 22, twist = 58, lead = P(.12f, -.93f, .10f), rear = P(.0f, -.95f, .16f), leadElbow = P(-.4f, -.3f, .8f), rearElbow = P(-.6f, -.2f, .8f), leadFoot = P(.27f, 0, -.04f), rearFoot = P(-.27f, 0, .10f), leadKnee = P(1, 0, .45f), rearKnee = P(.55f, 0, .85f), open = .8f },
        // Knocked off the feet (owner, 28 December 2026: "Airborn need better motion"): the hips are driven back first and head, arms and legs stay behind; then the back arches and the limbs fly up after it; the shoulders reach the floor first, the legs still high.
        Hurled = new() { leadAxe = P(.78f, .22f, -.58f), rearAxe = P(.70f, -.10f, .70f), hip = new(-.26f, .66f), pelvis = -26, turn = 52, chest = -20, twist = 56, lead = P(.88f, .06f, .24f), rear = P(.80f, -.14f, .46f), leadElbow = P(0, -.5f, 1), rearElbow = P(-.3f, -.5f, 1), leadFoot = P(.64f, -.62f, .04f), rearFoot = P(.40f, -.78f, .20f), leadFree = 1, rearFree = 1, leadHeel = 34, rearHeel = 44, leadKnee = P(1, .6f, .2f), rearKnee = P(1, .5f, .6f), open = 1 },
        Arched = new() { leadAxe = P(.42f, .82f, -.38f), rearAxe = P(-.10f, .72f, .68f), hip = new(-.22f, .40f), pelvis = -56, turn = 52, chest = -90, twist = 60, roll = 4, lead = P(.40f, .74f, .45f), rear = P(-.04f, .66f, .75f), leadElbow = P(.2f, -.2f, 1), rearElbow = P(-.6f, .2f, .8f), leadFoot = P(.80f, -.06f, .04f), rearFoot = P(.60f, -.42f, .22f), leadFree = 1, rearFree = 1, leadHeel = 40, rearHeel = 48, leadKnee = P(.5f, 1, .2f), rearKnee = P(.7f, .8f, .5f), open = 1 },
        Topples = new() { leadAxe = P(.42f, .84f, -.34f), rearAxe = P(-.36f, .58f, .73f), hip = new(-.16f, .20f), pelvis = -106, turn = 48, chest = -98, twist = 54, lead = P(.16f, .60f, .66f), rear = P(-.28f, .40f, .82f), leadElbow = P(.4f, -.2f, 1), rearElbow = P(-.5f, .1f, 1), leadFoot = P(.56f, .64f, .05f), rearFoot = P(.66f, .30f, .22f), leadFree = 1, rearFree = 1, leadHeel = 34, rearHeel = 42, leadKnee = P(.3f, 1, .2f), rearKnee = P(.3f, 1, .5f), open = 1 },
        Flat = new() { hip = new(-.16f, -.10f), pelvis = -88, turn = 40, chest = -84, twist = 48, lead = P(.52f, -.06f, .06f), rear = P(.66f, -.10f, .46f), leadElbow = P(.4f, -.7f, -1), rearElbow = P(.2f, -.4f, 1), leadFoot = P(.94f, -.10f, .12f), rearFoot = P(.64f, .15f, -.10f), leadFree = 1, rearFree = 1, leadHeel = 34, rearHeel = 20, leadKnee = P(.1f, 1, .6f), rearKnee = P(.2f, 1, .1f), open = 1 },
        Prop = new() { hip = new(-.20f, -.02f), pelvis = -46, turn = 50, chest = -30, twist = 62, lead = P(.55f, -.35f, .35f), rear = P(-.55f, -.80f, .20f), leadElbow = P(-.2f, -.3f, -1), rearElbow = P(-.9f, .2f, .3f), leadFoot = P(.48f, 0, -.06f), rearFoot = P(.20f, 0, .16f), leadKnee = P(.5f, .9f, .1f), rearKnee = P(.4f, .7f, .7f), open = 1 },
        Push = new() { hip = new(-.06f, .34f), pelvis = 22, turn = 46, chest = 46, twist = 34, lead = P(.18f, -.65f, .20f), rear = P(.10f, -.96f, .30f), leadElbow = P(-.5f, -.3f, -1), rearElbow = P(-.8f, .2f, .6f), leadFoot = P(.40f, 0, -.08f), rearFoot = P(-.26f, 0, .12f), leadKnee = P(1, .3f, .2f), rearKnee = P(.7f, 0, .75f), rearHeel = 40, open = 1 };          // the free hand rests on the lead knee

    /// <summary>Key poses of somebody who falls in a way of her own (SuyinMoves.cs), for the side she faces; null: the common ones above. The times are the same for everybody. dead: as she lies when she is beaten; lies, rests: how the head is held while she lies, and beaten.</summary>
    public class Falling { public Pose swim, hurled, arched, topples, flat, prop, push, dead; public Vector3 lies, rests; }
    public Falling Mine; Pose Swim_ => Mine?.swim ?? Swim; Pose Hurled_ => Mine?.hurled ?? Hurled; Pose Arched_ => Mine?.arched ?? Arched; Pose Topples_ => Mine?.topples ?? Topples; Pose Prop_ => Mine?.prop ?? Prop; Pose Push_ => Mine?.push ?? Push; bool dead;

    readonly Poser poser; readonly Transform root, hips, chest, neck, head; readonly Quaternion chestRest, neckRest, headRest;
    readonly List<(Transform bone, Vector3 at)> skin = new();          // places on the back, the flanks and the head that touch the floor
    readonly float own; float clock, fix, grip; Pose from; Vector3 bow, bowFrom; float level = 1, arc, air = Air; bool dazed;
    readonly Transform[] arm = new Transform[2], hand = new Transform[2];          // of the rear arm, facing left and right
    readonly Vector3[] foot = new Vector3[2]; readonly float[] step = new float[2]; readonly Vector3[] stepFrom = new Vector3[2];          // dizzy on the feet: where the soles stand in the world

    /// <summary>To be made while the body stands in its rest pose. own: a number of its own, so that not all sway in step.</summary>
    public Tumble(Animator body, Poser poser, float own)
    {
        this.poser = poser; this.own = own; root = body.transform; Transform B(HumanBodyBones b) => body.GetBoneTransform(b); hips = B(HumanBodyBones.Hips); chest = B(HumanBodyBones.UpperChest); if (!chest) chest = B(HumanBodyBones.Chest); neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head);
        var back = Quaternion.Inverse(root.rotation); chestRest = back * chest.rotation; headRest = back * head.rotation; if (neck) neckRest = back * neck.rotation;
        arm[0] = B(HumanBodyBones.LeftUpperArm); arm[1] = B(HumanBodyBones.RightUpperArm); hand[0] = B(HumanBodyBones.LeftHand); hand[1] = B(HumanBodyBones.RightHand); Touch(body);
    }

    /// <summary>The outermost points of trunk and head, found in the mesh of the fight. A mesh that cannot be read leaves round numbers.</summary>
    void Touch(Animator body)
    {
        var of = new Dictionary<Transform, int>(); void Take(HumanBodyBones b) { var t = body.GetBoneTransform(b); if (t) of[t] = of.Count; }
        Take(HumanBodyBones.Hips); Take(HumanBodyBones.Spine); Take(HumanBodyBones.Chest); Take(HumanBodyBones.UpperChest); Take(HumanBodyBones.Head);
        var ways = new List<Vector3>(); for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) if (x != 0 || y != 0 || z != 0) ways.Add(new Vector3(x, y, z).normalized);
        foreach (var s in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var m = s.sharedMesh; if (!m || !m.isReadable || s.name == "Full") continue; var bones = s.bones;
            if (!known.TryGetValue(m, out var list))          // once for each mesh, not for every enemy that comes in
            {
                known[m] = list = new(); var at = m.vertices; var weight = m.boneWeights; var bind = m.bindposes; if (weight.Length != at.Length) continue; var best = new Dictionary<int, (float far, Vector3 at)[]>();
                for (int i = 0; i < at.Length; i++)
                {
                    var w = weight[i]; if (w.weight0 < .7f || !bones[w.boneIndex0] || !of.ContainsKey(bones[w.boneIndex0])) continue; var p = bind[w.boneIndex0].MultiplyPoint3x4(at[i]);
                    if (!best.TryGetValue(w.boneIndex0, out var far)) { best[w.boneIndex0] = far = new (float, Vector3)[ways.Count]; for (int k = 0; k < far.Length; k++) far[k].far = -9; }
                    for (int k = 0; k < ways.Count; k++) { float d = Vector3.Dot(p, ways[k]); if (d > far[k].far) far[k] = (d, p); }
                }
                foreach (var (b, far) in best) { var once = new HashSet<Vector3>(); foreach (var (_, p) in far) if (once.Add(p)) list.Add((b, p)); }
            }
            foreach (var (b, p) in list) skin.Add((bones[b], p));
        }
        if (skin.Count == 0) foreach (var t in of.Keys) foreach (var w in ways) skin.Add((t, t == head ? new Vector3(0, .10f, 0) + w * .13f : w * .10f));
    }
    static readonly Dictionary<Mesh, List<(int bone, Vector3 at)>> known = new();

    public void Clear() { Now = Part.None; fix = 0; }

    void Go(Part to, Pose shown = null) { if (Now == Part.None) { Shown = shown ?? Poses.Guard; bow = new Vector3(6, 44, 4); level = 1; fix = 0; } Now = to; Time_ = 0; from = Shown; bowFrom = bow; }

    /// <summary>Dizzy on the feet from now on; shown: the pose the body has now.</summary>
    public void Reel(Pose shown)
    {
        Go(Part.Reels, shown); clock = 0; for (int i = 0; i < 2; i++) { foot[i] = root.position + poser.Spot(Foot(i)); foot[i].y = 0; step[i] = 1; }
    }
    /// <summary>The spot of a sole in the pose the reeling began with; one that hung in the air is set down where it belongs.</summary>
    Vector3 Foot(int i) { bool free = (i == 0 ? from.leadFree : from.rearFree) > 0; var p = free ? i == 0 ? Swim_.leadFoot : Swim_.rearFoot : i == 0 ? from.leadFoot : from.rearFoot; p.y = 0; return p; }

    /// <summary>Off the feet from now on. high: metres of the hop, when nothing else lifts the body; seconds: shorter than usual for somebody who is slammed down.</summary>
    public void Throw(Pose shown, float high, float seconds = Air) { Go(Part.Flies, shown); arc = high; air = seconds; Since = 0; }

    /// <summary>How far the flight has come, 0 to 1, if whoever moves the body knows it; below 0: by the clock. Over 1: it has touched the floor and hops once more.</summary>
    public float Phase = -1;

    /// <summary>Died on the floor: stays as it lies.</summary>
    public void Rest() { dazed = false; if (Now == Part.Rises || Now == Part.Lies && Time_ < .05f) Go(Part.Lies); }

    /// <summary>One picture. dizzy: still stunned; aloft: the body still flies; alive: may stand up. True: upright, may act.</summary>
    public bool Step(bool dizzy, bool aloft, bool alive, float dt)
    {
        Time_ += dt; clock += dt; if (Down) Since += dt; dazed = dizzy && alive; dead = !alive;
        switch (Now)
        {
            case Part.Reels: return !dizzy;
            case Part.Flies: if (!aloft && Time_ >= air) { Go(Part.Lies); clock = 0; Since = 0; } return false;
            case Part.Lies: if (alive && !dizzy && Since >= Still) Go(Part.Rises); return false;
            case Part.Rises: if (dizzy && Time_ < Up * .5f) { Go(Part.Lies); clock = 0; } return Now == Part.Rises && Time_ >= Up;
        }
        return true;
    }

    static float Ease(float t) => Mathf.SmoothStep(0, 1, t);

    /// <summary>Puts the body into the pose of this moment. lift: metres off the floor that the fight gives it.</summary>
    public void Show(float lift, float dt)
    {
        Pose goal; Vector3 nod; float flat = 1, hold = 0; float a = clock * 2.5f + own * 1.7f;
        switch (Now)
        {
            case Part.Reels:
                goal = Swaying(a); nod = new Vector3(25 + 10 * Mathf.Sin(a - .9f), 42 + 10 * Mathf.Sin(a * .5f), 24 * Mathf.Cos(a - .9f)); Follow(goal, nod, 1, 9, dt); Feet(dt); break;
            case Part.Flies:
            {
float u = Mathf.Clamp01(Time_ / air), way = Phase < 0 ? u : Phase; if (arc > 0) lift += arc * 4 * u * (1 - u);
                goal = way > 1 ? Pose.Mix(Topples_, Laid, .6f) : Pose.Mix(Pose.Mix(Hurled_, Arched_, Ease(Mathf.InverseLerp(.06f, .56f, way))), Topples_, Ease(Mathf.InverseLerp(.58f, 1, way))); goal = Pose.Mix(from, goal, Ease(Time_ / Mathf.Min(.09f, air * .6f)));
                nod = way > .6f ? Vector3.Lerp(new Vector3(-20, 30, 6), new Vector3(26, 28, 3), Mathf.InverseLerp(.6f, 1, way)) : Vector3.Lerp(new Vector3(34, 34, 2), new Vector3(-20, 30, 6), Ease(way / .6f)); Follow(goal, nod, 0, 34, dt, 17); break;          // chin on the chest, thrown back, tucked in again before the floor
            }
            case Part.Lies: goal = Lying(out nod); Follow(goal, nod, 0, Time_ < .12f ? 26 : 11, dt, Mathf.Min(11, 4 + 34 * Time_)); break;          // trunk first, arms and legs drop after it
            default:
            {
                // Lie, half up on one hand, squat over that hand, stance.
                float t = Time_ / Up; const float sit = .27f, squat = .62f; float e;
                if (t < sit) { e = t / sit; goal = Pose.Mix(from, Prop_, Ease(e)); nod = Vector3.Lerp(bowFrom, new Vector3(18, 34, 0), Ease(e)); flat = 1 - .5f * Ease(e); }
                else if (t < squat) { e = Ease((t - sit) / (squat - sit)); goal = Pose.Mix(Prop_, Push_, e); nod = Vector3.Lerp(new Vector3(18, 34, 0), new Vector3(20, 40, 3), e); flat = .5f * (1 - e); }
                else { e = Ease((t - squat) / (.97f - squat)); goal = Pose.Mix(Push_, Stands, e); nod = Vector3.Lerp(new Vector3(20, 40, 3), new Vector3(3, 46, 1), e); flat = 0; }
                hold = Mathf.InverseLerp(.10f, sit, t) * (1 - Mathf.InverseLerp(squat - .04f, squat + .10f, t)); Follow(goal, nod, 1 - flat, 40, dt); break;
            }
        }
        grip = Mathf.MoveTowards(grip, Now == Part.Lies ? 1 : 0, dt * (Now == Part.Lies ? 14 : 6)); var p = Pose.Mix(Shown, Shown, 0);
        if (hold > 0 && Mine == null) Stem(p, hold);
        if (Now == Part.Reels) { poser.Apply(p, 1, lift); Head(); return; }
        p.hip.y += fix; poser.Apply(p, 1, lift); Head(); float low = Low(lift), off = low < 0 ? -low : -low * grip;
        if (Mathf.Abs(off) > .0005f) { float more = off / (.78f * poser.Leg); fix += more; p.hip.y += more; poser.Apply(p, 1, lift); Head(); low = Low(lift); off = low < 0 ? -low : -low * grip; hips.position += Vector3.up * off; }
        if (Now is Part.Flies or Part.Rises) fix *= Mathf.Exp(-14 * dt);
    }

/// <summary>The shown pose goes after the goal. limbs: a speed of their own for arms and legs, so that they come later than the trunk; 0: the same.</summary>
    void Follow(Pose goal, Vector3 nod, float lvl, float speed, float dt, float limbs = 0)
    {
        float t = 1 - Mathf.Exp(-speed * dt); var was = Shown; Shown = Pose.Mix(was, goal, t); bow = Vector3.Lerp(bow, nod, t); level = Mathf.Lerp(level, lvl, t); if (limbs <= 0) return;
        var p = Pose.Mix(was, goal, 1 - Mathf.Exp(-limbs * dt)); Shown.lead = p.lead; Shown.rear = p.rear; Shown.leadElbow = p.leadElbow; Shown.rearElbow = p.rearElbow; Shown.leadFoot = p.leadFoot; Shown.rearFoot = p.rearFoot; Shown.leadKnee = p.leadKnee; Shown.rearKnee = p.rearKnee; Shown.leadHeel = p.leadHeel; Shown.rearHeel = p.rearHeel; Shown.leadFree = p.leadFree; Shown.rearFree = p.rearFree;
    }

    /// <summary>How far the lowest point of trunk and head is above the floor; below 0: in it.</summary>
    float Low(float lift) { float low = 9; foreach (var (bone, at) in skin) low = Mathf.Min(low, bone.TransformPoint(at).y); return low - root.position.y - lift; }
    /// <summary>For the checks: a foot is being set down somewhere else; and how far trunk and head are above the floor in the picture that is shown.</summary>
    public bool Treads { get; private set; }
    /// <summary>For the checks: where the face looks. The bone of the head has axes of its own.</summary>
    public Vector3 Face => head.rotation * Quaternion.Inverse(headRest) * Vector3.forward;
    public float Gap => Low(0);

    /// <summary>Hips and chest go round in a slow circle, the arms hang and come after, the knees give in turn.</summary>
    Pose Swaying(float a)
    {
        var p = Arms == null || Mine != null ? Pose.Mix(Swim_, Swim_, 0) : Swim.Armed(Arms); float s = Mathf.Sin(a), c = Mathf.Cos(a), late = Mathf.Sin(a - .8f), later = Mathf.Cos(a - 1.0f), soft = Mathf.Sin(a * 2 + own);
        p.hip += new Vector2(.13f * s, .03f * soft); p.pelvis += 7 * s; p.chest += 14 * Mathf.Sin(a - .35f); p.roll = 15 * c; p.twist += 9 * late; p.turn += 4 * late;
        p.lead += new Vector3(.20f * late, .02f * later, .16f * later); p.rear += new Vector3(.22f * Mathf.Sin(a - 1.1f), .02f * later, .18f * Mathf.Cos(a - 1.2f)); p.rearHeel = 7 + 7 * s; p.leadHeel = Mathf.Max(0, -6 * s); return p;
    }

    /// <summary>The soles stay where they stand in the world. Only when somebody pushes the body along, a foot is lifted and set down again under it, one after the other, quicker the harder the push.</summary>
    void Feet(float dt)
    {
        Treads = false;
        for (int i = 0; i < 2; i++)
        {
            var want = i == 0 ? Swim_.leadFoot : Swim_.rearFoot; want.y = 0; var goal = root.position + poser.Spot(want); goal.y = 0; var gap = goal - foot[i]; float far = gap.magnitude / poser.Leg;
            if (step[i] >= 1 && step[1 - i] >= 1 && far > .30f) { step[i] = 0; stepFrom[i] = foot[i]; }
            float up = 0; if (step[i] < 1) { Treads = true; step[i] = Mathf.Min(1, step[i] + dt / .20f * (1 + 1.6f * Mathf.Max(0, far - .5f))); foot[i] = Vector3.Lerp(stepFrom[i], goal, Ease(step[i])); up = .16f * Mathf.Sin(step[i] * Mathf.PI); }
            gap = goal - foot[i]; far = gap.magnitude / poser.Leg;
            if (far > 4) { foot[i] = goal; step[i] = 1; Treads = true; }          // was set to another place
            else if (far > .62f) { foot[i] = goal - gap * (.62f / far); Treads = true; }          // pushed hard: a leg only reaches so far, the foot is dragged along
            var at = poser.Along(foot[i] - root.position); at.y = up; if (i == 0) { Shown.leadFoot = at; Shown.leadFree = 0; } else { Shown.rearFoot = at; Shown.rearFree = 0; }
        }
    }

    // Under a gown a raised knee lifts the hem: she lies with that leg lower.
    static readonly Pose Gown = Low(Pose.Mix(Flat, Flat, 0)); static Pose Low(Pose p) { p.leadFree = p.rearFree = 1; p.rearFoot = P(.62f, .02f, -.12f); return p; }
    /// <summary>What this body does with its arms while it reels; null: they hang.</summary>
    public Pose Arms;
    public bool Robed; Pose Laid => Mine != null ? dead ? Mine.dead : Mine.flat : Robed ? Gown : Flat;

    /// <summary>On the back, a little on the side to us. Dizzy: the head rolls, a hand moves over the belly, now and then it tries to get up and sinks back.</summary>
    Pose Lying(out Vector3 nod)
    {
        float t = clock, a = t * 2.6f + own; nod = Mine == null ? new Vector3(14, 26, 0) : dead ? Mine.rests : Mine.lies; if (!dazed) return Laid;
        const float every = 1.45f; float u = Mathf.Repeat((t - .30f) / every, 1), raise = t < .30f ? 0 : u < .42f ? Ease(u / .42f) : u < .55f ? 1 - .06f * Mathf.Sin((u - .42f) / .13f * Mathf.PI) : 1 - Ease((u - .55f) / .27f); raise *= .60f;
        if (Mine != null) { var q = Pose.Mix(Laid, Prop_, raise * .8f); q.leadFree = q.rearFree = 1; q.leadFoot = Laid.leadFoot + new Vector3(-.06f * raise, .10f * raise, 0); q.rearFoot = Laid.rearFoot; nod += new Vector3(8 * raise + 4 * Mathf.Sin(a * .8f), 14 * Mathf.Sin(a), 9 * Mathf.Cos(a)); return q; }          // her sword stays flat on the floor
        var p = Pose.Mix(Laid, Prop, raise); p.leadFree = p.rearFree = 1; p.leadFoot = Laid.leadFoot + new Vector3(-.08f * raise, .05f + .16f * raise, 0); p.rearFoot = Vector3.Lerp(Laid.rearFoot, new Vector3(.56f, Robed ? .06f : .24f, .02f), raise * 1.6f); p.rear = Vector3.Lerp(Laid.rear, new Vector3(-.42f, -.40f, .80f), raise); p.lead += new Vector3(.08f * Mathf.Sin(a), .02f + .02f * Mathf.Sin(a * 1.3f), 0);          // the hand moves over the belly, it does not rise from it
        nod += new Vector3(10 * raise * 2 + 5 * Mathf.Sin(a * .8f), 16 * Mathf.Sin(a), 12 * Mathf.Cos(a)); return p;
    }

    /// <summary>The rear hand stands on one spot of the floor while the body goes up over it.</summary>
    void Stem(Pose p, float much)
    {
        int i = poser.East ? 1 : 0; float long_ = 0; var elbow = arm[i].GetChild(0); foreach (Transform c in arm[i]) if (hand[i].IsChildOf(c)) elbow = c; long_ = Vector3.Distance(arm[i].position, elbow.position) + Vector3.Distance(elbow.position, hand[i].position); if (long_ < .01f) return;
        var spot = root.position + poser.Spot(P(-.62f, 0, .34f)) + Vector3.up * (.20f * long_); var way = spot + poser.Shift - arm[i].position; var flat = poser.Along(way) * poser.Leg; p.rear = Vector3.Lerp(p.rear, new Vector3(flat.x, way.y, flat.z) / long_, much);
    }

    /// <summary>Head and neck: level like in the stance, or lying as the chest lies.</summary>
    void Head()
    {
        float side = poser.East ? 1 : -1; var body = chest.rotation * Quaternion.Inverse(chestRest);
        // On the feet the face is turned to us from the way the body looks; on the floor from the chest.
        Quaternion stand = Quaternion.LookRotation(Quaternion.AngleAxis(bow.y * side, Vector3.up) * root.forward) * Quaternion.Euler(bow.x, 0, bow.z * side), lie = body * Quaternion.Euler(bow.x, (bow.y - 26) * side, bow.z * side), to = Quaternion.Slerp(lie, stand, level);
        if (neck) neck.rotation = Quaternion.Slerp(body, to, .45f) * neckRest; head.rotation = to * headRest;
    }
}

/// <summary>Which of the three motions runs. The rules only know the stun: as long as somebody lies or gets up, the stun does not end, so nothing else has to ask.</summary>
public partial class Fighter
{
    /// <summary>A push from this speed on, metres a second, knocks somebody off the feet; so Sanctuary (7) and Unbroken Vow (6) do; the Fire Dome only pushes away.</summary>
    const float Knock = 5.5f;
    Tumble tumble; bool knocked;
    /// <summary>The arms of this body while it is dizzy on its feet; null: the common ones.</summary>
    protected virtual Pose Reels_ => null;
    /// <summary>The poses of a body that falls, lies and gets up in a way of its own; null: the common ones.</summary>
    protected virtual Tumble.Falling Tumbles_ => null;
    /// <summary>On the floor after a knock, from the landing until upright: may not act, can be hit, is not thrown again and is in nobody's way.</summary>
    public bool Downed => tumble != null && tumble.Down;
    /// <summary>For the checks: what runs now.</summary>
    public Tumble Fall_ => tumble;
    /// <summary>No blow moves this one from its place or throws it down, but unlike somebody who stands firm it still walks: under the petals of Sanctuary.</summary>
    protected virtual bool Unmoved => noMove > 0 && Alive;
    /// <summary>Too heavy to be knocked off the feet, or bound to its place.</summary>
    bool Steadfast => Firm || Unmoved || this is Foe { Giant: true };

    /// <summary>To be asked for every push that comes with a stun: what is left of it. A hard one knocks off the feet; whoever lies stays where it is.</summary>
    Vector3 Knocked(Vector3 speed)
    {
        if (Downed && !Borne || Unmoved) return Vector3.zero; if (speed.magnitude >= Knock && !Steadfast && !Borne) { knocked = true; Face(-speed); } return speed;
    }

    /// <summary>A blow that would throw or stop somebody who lies: it hurts and jerks, nothing more. False: does not lie.</summary>
    bool Trodden(Fighter by, Strike s, Vector3 point, Vector3 away)
    {
        if (!Downed || Borne) return false; Flinch(away * .6f); freeze = Mathf.Min(s.freeze, .06f); push = Vector3.zero;
        Fx.Hit(Hits.Land(this, by, s, Alive ? Impact.Mini : Impact.Fall, point, away, by.Tone), away, s.heavy ? 1 : 0, by.Tone); FollowCam.Kick((s.heavy ? .2f : .1f) * Felt(this, by));
        if (!Alive) { stun = 99; tumble.Rest(); current = null; Play("fall", 0, set.Find("fall").length - .05f); } OnHurt(); return true;
    }

    /// <summary>Shows dizzy, flying, lying and getting up. True: the whole body is posed here. To be asked once a picture, before the other key poses.</summary>
    bool Dazed()
    {
        float dt = Time.deltaTime; if (tumble == null) return false; tumble.Robed = false; tumble.Mine = Tumbles_;
        if (!Alive)
        {
            if (!tumble.Down && tumble.Mine == null) { tumble.Clear(); knocked = false; return false; }          // on the feet or in the air: the fall of the dead
            if (tumble.Mine != null && freeze > 0 && !tumble.Down) return false;          // the blow holds her for a moment first
            if (tumble.Now is Tumble.Part.None or Tumble.Part.Reels) tumble.Throw(Posed, flying ? 0 : .10f); tumble.Phase = !flying || bounced ? -1 : Mathf.InverseLerp(4.4f, -4.4f, fall); knocked = false;
            tumble.Step(false, flying, false, dt); tumble.Show(0, dt); posed = 1; pose = tumble.Shown; return true;
        }
        // Called back to the feet, by a revival or the vow.
        if (tumble.Now is not (Tumble.Part.None or Tumble.Part.Reels) && stun <= 0) { tumble.Clear(); knocked = false; pose = tumble.Shown; return false; }
        bool thrown = tossed > 0 || flying && !bounced, own = knocked; knocked = false; bool off = (thrown || own) && !Steadfast;
        if (off && tumble.Now != Tumble.Part.Flies && (!tumble.Down || tossed > 0))
        {
            if (own && !thrown) { Cancel(); current = null; Play("react", .03f, .0001f); }
            tumble.Throw(Posed, thrown ? 0 : .16f, tossed > 0 && !throwing ? Flatten : Tumble.Air); hurting = 0;
        }
        else if (tumble.Now == Tumble.Part.None && Dizzy && !flying && tossed <= 0 && move == null && hurting > .18f && freeze <= 0) tumble.Reel(Posed);
        if (tumble.Now == Tumble.Part.None) return false; if (tumble.Now == Tumble.Part.Reels && (flying || move != null)) { tumble.Clear(); return false; }

        float t = freeze > 0 ? 0 : dt; beat += dt; hurting += t;
        tumble.Phase = tossed > 0 ? 1 - tossed / tossTime : !flying ? -1 : bounced ? 1.01f : Mathf.InverseLerp(3.9f, -3.9f, fall);          // rises, turns over, falls, hops once more
        bool up = tumble.Step(Dizzy, flying || tossed > 0, true, t); if (tumble.Now != Tumble.Part.Reels) stun = up ? Mathf.Max(0, dizzy) : Mathf.Max(stun, .5f); if (up && tumble.Now != Tumble.Part.Reels) breath = Breath;          // may act again from here on
        // Dizzy or off the feet a blow only jerks the body a little, or the flinch would throw the face up to the sky, lift the body off the floor and whip the head about.
        jolting = Vector3.ClampMagnitude(jolting, Jolt * Quick * 2.72f * .3f);
        tumble.Stands = Stance; tumble.Arms = Reels_; tumble.Show(lift, t); posed = facing = 1; pose = tumble.Shown; if (up) tumble.Clear(); return true;
    }
}
