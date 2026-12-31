using UnityEngine;

/// <summary>The run. With a recording (Gait) legs, arms, hips and shoulders move as recorded; its bent back does not come along, the line of the body is ours, and the feet are set down for the speed she has now.
/// Without one, or for the soft run, it is made of key poses: upright and athletic. The whole body leans as one line from the ankles, hips and chest are never folded against each other, the knees lift in front, arms and legs swing against each other. A foot that has come down stays on its spot until it is lifted; when she turns meanwhile, it turns over its toes.</summary>
public class Runner
{
    /// <summary>Off: everybody runs with our key poses again.</summary>
    public static readonly bool Recorded = true;
    const float Most = 1.02f, Ahead = .40f;           // longest way of a standing foot under the body, leg lengths; the part of it in front of the hips
    const float Begins = .22f;                        // seconds from the stance into the run
    const float WayWalk = .98f, WayFast = 1.12f, AheadWalk = .45f, HipWalk = .915f, HipFast = .895f;      // the same for a walk, slow and fast, with the height of the hips: the faster, the longer the step (Design/MOTION.md) (owner, 27 December 2026: support only walks): the feet stand for more than half of the time, so one of them is always on the floor
    readonly Poser poser; readonly Transform root;
    float phase, speed, since; int frame = -9; Vector3 last; Pose from;          // phase: place in the double step of the left foot, 0 = it comes down, the right one is half a turn later
    struct Foot { public bool down, late; public Vector3 spot, loose, now; } readonly Foot[] feet = new Foot[2];          // spot: where its toes stand; loose: how far it was from its way when it was lifted; late: lifted out of turn, because she turned away from it; now: x ahead, z towards the viewer, leg lengths
    readonly Gait gait;
    public Runner(Poser poser, Transform root, Gait gait) { this.poser = poser; this.root = root; this.gait = gait; }

    /// <summary>Her own stride (Character.cs): how long a double step lasts, how high the lifted foot goes and how far apart the feet come down, each against the common run. Her speed stays what it is.</summary>
    public (float every, float lift, float wide) Tread = (1, 1, 1);

    /// <summary>Her walk under a long dress, each against the common walk: length of the step, how far the hips rise and fall, how high the lifted foot goes. Her speed stays: longer steps come less often.</summary>
    public (float stride, float bob, float lift) Gown = (1, 1, 1);

    /// <summary>For the checks: this foot (0 left, 1 right) stands on the floor now, and where.</summary>
    public bool Stands(int foot, out Vector3 at) { at = feet[foot].spot; return feet[foot].down && Time.frameCount - frame <= 1; }
    /// <summary>She faces the other side now: the same picture, told from the other side.</summary>
    public void Flip() { if (from != null) from = from.Flipped(); for (int i = 0; i < 2; i++) feet[i].loose.z = -feet[i].loose.z; }

    // The lifted foot, seen from the hips: share of the time in the air, place, height, degrees the heel is up. The first and the last place depend on the speed.
    static readonly float[] When = { 0, .20f, .42f, .66f, .87f, 1 }, High = { 0, .32f, .53f, .42f, .12f, 0 }, Heel = { 46, 84, 74, 28, -8, 0 };
    static float Curve(float[] v, float t, float first, float second, float before, float last)
    {
        float At(int i) => i <= 0 ? first : i == 1 ? second : i == When.Length - 2 ? before : i >= When.Length - 1 ? last : v[i];
        int k = 0; while (k < When.Length - 2 && t > When[k + 1]) k++; float wide = When[k + 1] - When[k], u = (t - When[k]) / wide;
        float Slope(int i) => i <= 0 || i >= When.Length - 1 ? 0 : (At(i + 1) - At(i - 1)) / (When[i + 1] - When[i - 1]);
        float a = At(k), b = At(k + 1), u2 = u * u, u3 = u2 * u; return a * (2 * u3 - 3 * u2 + 1) + b * (3 * u2 - 2 * u3) + (Slope(k) * (u3 - 2 * u2 + u) + Slope(k + 1) * (u3 - u2)) * wide;
    }
    const float Shoulders = .95f, Hips = .7f, Sway = .2f, Raised = .2f, Low = .90f, Outward = .2f, Longest = .96f, Slower = 1.09f, Earlier = .13f;          // of the recording: how far the shoulders swing, how far the hips tilt; how much of the lean that is taken away the arms follow. Height of the hips at full speed, and the way of a standing foot, leg lengths: a runner's foot stands for 30 % of the double step at 3.6 m/s and 21 % at 6.6, the recorded one for half of that, which looked like floating (Design/MOTION.md); how much longer her steps last than the recorded ones; and the share of the way by which it stands further ahead than recorded, so that the leg reaches its last spot
    static readonly float[] Place = { 0, 0, -.22f, .28f, 0, 0 };

    /// <summary>The pose of this picture. now: what was shown before; calm: 0 a fighter's run, 1 a walk; glance: degrees the chest may turn to us. carry: how she holds her upper body while running, put on the run before it grows out of the stance, so it is never put on twice.</summary>
    /// <summary>No arm is held out straight while she walks or runs (owner, 31 December 2026: "fix weird walk and run with straight hand"): a hand stays at most this far from the shoulder, arm lengths; .74 is an elbow bent about 85 degrees, .90 about 50.
    /// Whatever carried the arms out (the recording, her own run style) keeps its direction.</summary>
    const float ReachRun = .74f, ReachWalk = .88f;
    static void Bends(Pose p, float calm) { float most = Mathf.Lerp(ReachRun, ReachWalk, calm); p.lead = Vector3.ClampMagnitude(p.lead, most); p.rear = Vector3.ClampMagnitude(p.rear, most); }
    static bool walks_(float calm) => calm > .5f;
    public Pose Step(Pose now, float calm, float glance, float dt, System.Func<Pose, Pose> carry = null)
    {
        var at = root.position; at.y = 0; bool fresh = Time.frameCount - frame > 1, east = poser.East; int lead = east ? 0 : 1; float leg = poser.Leg;
        if (fresh)
        {
            // It begins with the foot that is in front already.
            from = now; since = 0; last = at; phase = lead * .5f; speed = 2.5f; feet[lead] = new Foot { down = true, spot = at + poser.Spot(new Vector3(Mathf.Clamp(now.leadFoot.x, -.2f, .42f) + poser.Toe, 0, now.leadFoot.z)) }; feet[1 - lead] = new Foot { loose = Vector3.zero };
        }
        frame = Time.frameCount; if (dt > 0) speed = Mathf.Lerp(speed, Mathf.Min((at - last).magnitude / dt, 12), 1 - Mathf.Exp(-16 * dt)); last = at; since += dt;

        // The faster, the longer both feet are in the air; the standing foot goes back exactly as fast as the body goes ahead.
        float pace = Mathf.Max(speed, 1.2f), force = Mathf.InverseLerp(1.2f, 4.5f, pace) * Mathf.Lerp(1, .72f, calm), time = Mathf.Clamp(.42f * Mathf.Sqrt(5 / pace), .30f, .60f) * Mathf.Lerp(1, .90f, calm);
        float hold = Mathf.Min(.5f, Most * Mathf.Lerp(1, .84f, calm) * leg / (pace * time)), way, front, back; bool played = Recorded && calm <= 0 && gait != null && gait.Any; if (played)
        {
            // The same steps on shorter legs come quicker, and at another speed half of the difference is made by the length of the step, half by its rate.
            time = Mathf.Clamp(gait.length * Mathf.Pow(leg / gait.leg, .75f) * Mathf.Sqrt(gait.pace * gait.leg / pace) * Slower, .30f, .60f); hold = Mathf.Min(.5f, Longest * leg / (pace * time));
        }
        if (!walks_(calm)) time *= Tread.every; hold = Mathf.Min(hold, (played ? Longest : Most) * leg / (pace * time));
        bool walks = walks_(calm); if (walks) { hold = Mathf.Lerp(.60f, .53f, Mathf.InverseLerp(Pace.WalkLow, Pace.WalkFast, pace)); time = Mathf.Clamp(Mathf.Lerp(WayWalk, WayFast, Mathf.InverseLerp(Pace.WalkLow, Pace.WalkFast, pace)) * Gown.stride * leg / (hold * pace), .34f, .94f * Gown.stride); }
        way = hold * pace * time / leg; front = way * (walks ? AheadWalk : Ahead); if (played) { float a = (gait.Foot(0, true, 0).foot.x + gait.Foot(1, true, 0).foot.x) / 2, b = (gait.Foot(0, true, 1).foot.x + gait.Foot(1, true, 1).foot.x) / 2; front = way * (a / (a - b) + Earlier); }
        back = front - way; phase = (phase + dt / time) % 1;
        var p = new Pose { open = 0 }; float heelL = 0, heelR = 0; Vector3 footL = default, footR = default;
        for (int i = 0; i < 2; i++)
        {
            ref var f = ref feet[i]; float u = (phase + i * .5f) % 1, side = (i == lead ? -.075f : .075f) * (walks ? 1 : Tread.wide), heel;
            if (u < hold)
            {
                float t = u / hold; var plan = new Vector3(front - way * t, 0, side); if (!f.down && !f.late) { f.down = true; f.loose = Vector3.zero; f.spot = at + poser.Spot(plan + new Vector3(poser.Toe, 0, 0)); }
                if (f.down) { f.now = poser.Along(f.spot - at); f.now.x -= poser.Toe; f.now.y = 0; if (Mathf.Abs(f.now.x - plan.x) > .34f || Mathf.Abs(f.now.z - side) > .34f) { f.late = true; f.down = false; f.loose = Vector3.ClampMagnitude(f.now - plan, 1); } }
                if (f.late) { f.loose *= Mathf.Exp(-13 * dt); f.now = plan + f.loose + Vector3.up * (.22f * f.loose.magnitude); }
                heel = (played ? Mathf.Max(0, gait.Foot(i, true, t).heel) : 46 * Mathf.Pow(Mathf.InverseLerp(.40f, 1, t), 1.6f)) * (walks ? .7f : Mathf.Lerp(.5f, 1, force));
            }
            else
            {
                float s = (u - hold) / (1 - hold), left = (1 - s) * (1 - s), lift = walks ? .19f * Gown.lift : Mathf.Lerp(.35f, 1, force); f.late = false; if (f.down) { f.down = false; f.loose = f.now - new Vector3(back, 0, side); }
                if (played)
                {
                    // The recorded way through the air, moved so that it leaves and meets the floor where this step does.
                    Gait.Side air = gait.Foot(i, false, s), first = gait.Foot(i, false, 0), last = gait.Foot(i, false, 1); float x = air.foot.x + Mathf.Lerp(back - first.foot.x, front - last.foot.x, s), y = Mathf.Max(0, air.foot.y - Mathf.Lerp(first.foot.y, last.foot.y, s));
                    f.now = new Vector3(x, y * lift * (walks ? 1 : Tread.lift), side) + f.loose * left; heel = air.heel * Mathf.Lerp(.5f, 1, force);
                }
                else
                {
                f.now = new Vector3(Curve(Place, s, back, back * .80f, front + .07f, front), Curve(High, s, 0, High[1], High[4], 0) * lift * (walks ? 1 : Tread.lift), side) + f.loose * left;
                heel = Curve(Heel, s, 46, walks ? 48 : Heel[1], walks ? -14 : Heel[4], 0) * (walks ? .7f : Mathf.Lerp(.5f, 1, force));
                }
            }
            var roll = poser.Roll(heel); var set = f.now + new Vector3(roll.x, roll.y, 0); if (i == 0) { heelL = heel; footL = set; } else { heelR = heel; footR = set; }
        }
        p.leadFoot = lead == 0 ? footL : footR; p.rearFoot = lead == 0 ? footR : footL; p.leadHeel = lead == 0 ? heelL : heelR; p.rearHeel = lead == 0 ? heelR : heelL; p.leadKnee = new Vector3(1, 0, -.06f); p.rearKnee = new Vector3(1, 0, .06f);

        // One line: hips over the feet, chest over the hips. Lowest while a foot carries her, highest in the air.
        float mine = (phase + lead * .5f) % 1, swing = Mathf.Cos((mine - .97f) * 2 * Mathf.PI), later = Mathf.Cos((mine - .99f) * 2 * Mathf.PI), lean = Mathf.Lerp(4, 8, force) + 2 * Mathf.InverseLerp(4.5f, 6.6f, pace);          // the faster, the further ahead
        p.hip = new Vector2(.02f, .94f - Mathf.Lerp(.010f, .032f, force) * Mathf.Cos((mine - hold / 2) * 4 * Mathf.PI)); p.pelvis = lean * Hips; p.chest = lean + .5f;
        p.turn = Mathf.Lerp(4, 9, force) * swing; p.twist = -Mathf.Lerp(5, 12, force) * later + glance * (east ? .2f : -.2f); p.roll = 0;

        if (walks)
        {
            // Highest over the standing leg, lowest while both feet stand; upright, the arms hang and swing a little.
            p.hip = new Vector2(.01f, Mathf.Lerp(HipWalk, HipFast, Mathf.InverseLerp(Pace.WalkLow, Pace.WalkFast, pace)) - .012f * (Gown.bob - 1) + .020f * Gown.bob * Mathf.Cos((mine - hold / 2) * 4 * Mathf.PI)); p.chest = Mathf.Lerp(3, 7, Mathf.InverseLerp(Pace.WalkLow, Pace.WalkFast, pace)); p.pelvis = p.chest * .6f; p.turn = 8 * swing; p.twist = -10 * later + glance * (east ? .2f : -.2f);
        }
        if (played)
        {
            var m = gait.At(gait.When(phase, hold)); float sign = east ? 1 : -1, much = Mathf.Lerp(.45f, 1, force);
            p.hip.y = Mathf.Lerp(.94f, Low, force) + m.hip * much; p.pelvis = lean * Hips + m.pelvis * .6f * much; p.chest = lean + 1 + m.chest * .6f * much;
            p.turn = m.turn * sign * much; p.twist = m.twist * Shoulders * sign * much + glance * (east ? .2f : -.2f); p.roll = m.roll * Sway * sign * much;
            // The recorded arms belong to a chest that leans far ahead: they come up with ours, a part of the way.
            float up = (gait.bend - p.chest) * Raised * Mathf.Deg2Rad, sin = Mathf.Sin(up), cos = Mathf.Cos(up);
            Vector3 Up(Vector3 v) => new(v.x * cos - v.y * sin, v.y * cos + v.x * sin, v.z * sign); void Take(in Gait.Side s, out Vector3 hand, out Vector3 elbow) { hand = Vector3.Lerp(new Vector3(.12f, -.62f, 0), Up(s.hand), much); elbow = Up(s.elbow); }          // the elbows a little outwards, so that they swing around the body and never flip over when she starts or stops

            Take(east ? m.left : m.right, out p.lead, out p.leadElbow); Take(east ? m.right : m.left, out p.rear, out p.rearElbow); p.leadElbow.z -= Outward; p.rearElbow.z += Outward;
            return Out(p);
        }

        // Elbows at right angles and close to the body, the hand comes up to the chest in front and to the hip behind.
        float wide = walks ? Walked(20, 25, 30) : Mathf.Lerp(16, 46, force), bend = walks ? Walked(42, 50, 62) : 94, middle = walks ? -20 : -17;          // a walking arm is bent too and swings about evenly, the faster the more bent; a running one reaches farther back
        float Walked(float low, float medium, float fast) => pace < Pace.WalkMedium ? Mathf.Lerp(low, medium, Mathf.InverseLerp(Pace.WalkLow, Pace.WalkMedium, pace)) : Mathf.Lerp(medium, fast, Mathf.InverseLerp(Pace.WalkMedium, Pace.WalkFast, pace));
        void Arm(float s, float inward, out Vector3 hand, out Vector3 elbow)
        {
            float a = (middle + wide * s) * Mathf.Deg2Rad, b = a + (bend + 4 * s) * Mathf.Deg2Rad; var upper = new Vector3(Mathf.Sin(a), -Mathf.Cos(a), 0); hand = (upper + new Vector3(Mathf.Sin(b), -Mathf.Cos(b), 0)) * .5f; hand.z = inward * ((walks ? -.13f : -.06f) + .10f * Mathf.Max(0, s)); elbow = upper; elbow.z = -inward * .34f;
        }
        Arm(-later, 1, out p.lead, out p.leadElbow); Arm(later, -1, out p.rear, out p.rearElbow);
        return Out(p);

        Pose Out(Pose run) { if (carry != null) run = carry(run); Bends(run, calm); return since < Begins ? Pose.Mix(from, run, Mathf.SmoothStep(0, 1, since / Begins)) : run; }
    }
}
