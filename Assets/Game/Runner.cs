using UnityEngine;

/// <summary>The run, made of key poses: upright and athletic. The whole body leans as one line from the ankles, hips and chest are never folded against each other, the knees lift in front, arms and legs swing against each other. A foot that has come down stays on its spot until it is lifted; when she turns meanwhile, it turns over its toes.</summary>
public class Runner
{
    const float Most = 1.02f, Ahead = .40f;           // longest way of a standing foot under the body, leg lengths; the part of it in front of the hips
    const float Begins = .22f;                        // seconds from the stance into the run
    readonly Poser poser; readonly Transform root;
    float phase, speed, since; int frame = -9; Vector3 last; Pose from;          // phase: place in the double step of the left foot, 0 = it comes down, the right one is half a turn later
    struct Foot { public bool down, late; public Vector3 spot, loose, now; } readonly Foot[] feet = new Foot[2];          // spot: where its toes stand; loose: how far it was from its way when it was lifted; late: lifted out of turn, because she turned away from it; now: x ahead, z towards the viewer, leg lengths
    public Runner(Poser poser, Transform root) { this.poser = poser; this.root = root; }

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
    static readonly float[] Place = { 0, 0, -.22f, .28f, 0, 0 };

    /// <summary>The pose of this picture. now: what was shown before; calm: 0 a fighter's run, 1 a soft one with smaller steps; glance: degrees the chest may turn to us.</summary>
    public Pose Step(Pose now, float calm, float glance, float dt)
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
        float hold = Mathf.Min(.5f, Most * Mathf.Lerp(1, .84f, calm) * leg / (pace * time)), way = hold * pace * time / leg, front = way * Ahead, back = front - way; phase = (phase + dt / time) % 1;
        var p = new Pose { open = 0 }; float heelL = 0, heelR = 0; Vector3 footL = default, footR = default;
        for (int i = 0; i < 2; i++)
        {
            ref var f = ref feet[i]; float u = (phase + i * .5f) % 1, side = i == lead ? -.075f : .075f, heel;
            if (u < hold)
            {
                float t = u / hold; var plan = new Vector3(front - way * t, 0, side); if (!f.down && !f.late) { f.down = true; f.loose = Vector3.zero; f.spot = at + poser.Spot(plan + new Vector3(poser.Toe, 0, 0)); }
                if (f.down) { f.now = poser.Along(f.spot - at); f.now.x -= poser.Toe; f.now.y = 0; if (Mathf.Abs(f.now.x - plan.x) > .34f || Mathf.Abs(f.now.z - side) > .34f) { f.late = true; f.down = false; f.loose = Vector3.ClampMagnitude(f.now - plan, 1); } }
                if (f.late) { f.loose *= Mathf.Exp(-13 * dt); f.now = plan + f.loose + Vector3.up * (.22f * f.loose.magnitude); }
                heel = 46 * Mathf.Pow(Mathf.InverseLerp(.40f, 1, t), 1.6f) * Mathf.Lerp(.5f, 1, force);
            }
            else
            {
                float s = (u - hold) / (1 - hold), left = (1 - s) * (1 - s), lift = Mathf.Lerp(.35f, 1, force); f.late = false; if (f.down) { f.down = false; f.loose = f.now - new Vector3(back, 0, side); }
                f.now = new Vector3(Curve(Place, s, back, back * .80f, front + .07f, front), Curve(High, s, 0, High[1], High[4], 0) * lift, side) + f.loose * left;
                heel = Curve(Heel, s, 46, Heel[1], Heel[4], 0) * Mathf.Lerp(.5f, 1, force);
            }
            var roll = poser.Roll(heel); var set = f.now + new Vector3(roll.x, roll.y, 0); if (i == 0) { heelL = heel; footL = set; } else { heelR = heel; footR = set; }
        }
        p.leadFoot = lead == 0 ? footL : footR; p.rearFoot = lead == 0 ? footR : footL; p.leadHeel = lead == 0 ? heelL : heelR; p.rearHeel = lead == 0 ? heelR : heelL; p.leadKnee = new Vector3(1, 0, -.06f); p.rearKnee = new Vector3(1, 0, .06f);

        // One line: hips over the feet, chest over the hips. Lowest while a foot carries her, highest in the air.
        float mine = (phase + lead * .5f) % 1, swing = Mathf.Cos((mine - .97f) * 2 * Mathf.PI), later = Mathf.Cos((mine - .99f) * 2 * Mathf.PI), lean = Mathf.Lerp(3.5f, 6.5f, force);
        p.hip = new Vector2(.02f, .94f - Mathf.Lerp(.010f, .032f, force) * Mathf.Cos((mine - hold / 2) * 4 * Mathf.PI)); p.pelvis = lean; p.chest = lean + .5f;
        p.turn = Mathf.Lerp(4, 9, force) * swing; p.twist = -Mathf.Lerp(5, 12, force) * later + glance * (east ? .2f : -.2f); p.roll = 0;

        // Elbows at right angles and close to the body, the hand comes up to the chest in front and to the hip behind.
        float wide = Mathf.Lerp(16, 46, force) * Mathf.Lerp(1, .8f, calm), bend = Mathf.Lerp(94, 84, calm);
        void Arm(float s, float inward, out Vector3 hand, out Vector3 elbow)
        {
            float a = (-17 + wide * s) * Mathf.Deg2Rad, b = a + (bend + 4 * s) * Mathf.Deg2Rad; var upper = new Vector3(Mathf.Sin(a), -Mathf.Cos(a), 0); hand = (upper + new Vector3(Mathf.Sin(b), -Mathf.Cos(b), 0)) * .5f; hand.z = inward * (-.06f + .10f * Mathf.Max(0, s)); elbow = upper; elbow.z = -inward * .34f;
        }
        Arm(-later, 1, out p.lead, out p.leadElbow); Arm(later, -1, out p.rear, out p.rearElbow);
        return since < Begins ? Pose.Mix(from, p, Mathf.SmoothStep(0, 1, since / Begins)) : p;
    }
}
