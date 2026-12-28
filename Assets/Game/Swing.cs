using System.Collections.Generic;
using UnityEngine;

/// <summary>The fire that Lin's hands and feet draw through the air in her plain attack, the flying knee and her counter blows (owner, 27 December 2026: "I want all fire vfx better"). Made of threads (Threads.cs), looks only.
/// A swung blow draws an arc: a band of thin fire threads with dark gaps over a band of dark red, framed by clean thin lines. The part that lies farther from us is darker and is hidden by her body, the near part is brighter and passes before it.
/// A straight blow drives a short narrow streak along the arm. It is there within a tenth of a second and ends in stages: core, orange, dark red curls, last sparks.
/// A blow lays at most so many points (two corners each): 63 a light one, 94 the knee and the wide punch, 138 the kick, 58 a straight one; about what the arcs before it had and not more than 30 % over.</summary>
[DefaultExecutionOrder(400)]
public class Swing : MonoBehaviour
{
    class One { public Fighter f; public Vector3 from, middle, way; public Quaternion turn; public float size, age, life, thin, own; public int weight; public bool straight; }
    static readonly List<One> all = new(); static Swing one;
    const int Long = 24; const float In = .09f;          // In: seconds until the whole of it stands
    static readonly float[] wide = new float[Long], warm = new float[Long];
    /// <summary>For the checks: arcs and streaks that are on their way now.</summary>
    public static int Live => all.Count;

    /// <summary>A blow of this one is thrown. True: its fire is drawn here; false: it is not one of these, draw it as before. roll: see Blow.swing, null: straight.</summary>
    public static bool Takes(Fighter f, in Fighter.Strike s, float? roll, Vector3 from, Transform limb)
    {
        if (f is not Hero { job: Job.Warrior } h || !s.basic && s.pose is not ("coverfist" or "evadeblow")) return false;          // her skills keep their own fire
        Wind.Release(f); if (s.pose == "liver") roll = null;          // the hook to the liver is short and close: a streak, not an arc
        if (h.Flare <= .02f) return true;          // bare hands: no stacks, no fire
        if (!one) one = new GameObject("Swing").AddComponent<Swing>();
        Begin(f, from, limb.position, limb.parent ? limb.parent.position : from, roll, s.heavy ? s.weight : Mathf.Min(s.weight, 1), h.Flare); return true;          // only the kick is drawn large
    }

    /// <summary>from: chest or hips; tip: fist or foot; joint: elbow or knee; fire: 0..1, how much of it there is (Hero.Flare).</summary>
    public static void Begin(Fighter f, Vector3 from, Vector3 tip, Vector3 joint, float? roll, int weight, float fire)
    {
        var w = new One { f = f, from = f.Drawn, weight = weight, straight = roll == null, thin = Mathf.Lerp(.40f, 1, Mathf.Sqrt(fire)), own = Random.Range(0, 50f) };
        if (roll is { } r)
        {
            var way = tip - from; w.size = Mathf.Max(way.magnitude * (weight >= 2 ? 1.12f : 1.06f), weight >= 2 ? .62f : weight > 0 ? .50f : .46f); way = way.normalized;
            var far = Vector3.Cross(f.transform.forward, Vector3.up); far = Vector3.ProjectOnPlane(far, way).normalized;
            w.turn = Quaternion.AngleAxis(r * (f.Right ? 1 : -1), way) * Quaternion.LookRotation(far, Vector3.Cross(far, way)); w.middle = from; w.way = way; w.life = weight >= 2 ? .58f : weight > 0 ? .50f : .45f;
        }
        else
        {
            var way = tip - joint; if (way.sqrMagnitude < 1e-6f) way = tip - from; w.way = way.normalized; w.middle = tip; w.size = weight >= 2 ? .68f : .54f; w.life = .36f;
        }
        all.Add(w);
    }

    void Awake() => all.Clear();
    void OnDestroy() { if (one == this) { one = null; all.Clear(); } }
    void LateUpdate() => Step(Time.deltaTime);

    /// <summary>Lays all of them for this picture and lets them grow older.</summary>
    public static void Step(float dt)
    {
        if (all.Count == 0 || !Threads.Wake()) return;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var w = all[i]; if (w.straight) Streak(w); else Arc(w); Threads.Layer = 0; w.age += dt; if (w.age >= w.life) all.RemoveAt(i);
        }
    }

    /// <summary>A number from 0 to 1 that always belongs to the same n.</summary>
    static float R(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }
    /// <summary>A hump from 0 over 1 back to 0 while s goes from 0 to 1. early: below 1 its top lies nearer to the beginning; flat: below 1 it is fuller.</summary>
    static float Hump(float s, float early, float flat) => Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.Pow(Mathf.Clamp01(s), early) * Mathf.PI)), flat);
    static float Stage(float from, float to, float a) => Mathf.InverseLerp(from, to, a);

    /// <summary>A spark or a curl comes loose when the fire stands and lives to the end. 0 before, 1 gone.</summary>
    static float Loose(One w, float born) => Mathf.InverseLerp(born, w.life, w.age);

    static void Arc(One w)
    {
        float a = w.age / w.life, come = Mathf.SmoothStep(0, 1, w.age / In), thin = w.thin, r = w.size; bool big = w.weight >= 2, mid = w.weight == 1; var near = FollowCam.Near;
        var shift = (w.f ? w.f.Drawn - w.from : Vector3.zero) + near * .03f; var middle = w.middle + shift;
        // The head, in degrees, 0 where fist or foot is now, negative where they came from; long_: how far the tail lies behind it.
        float span = big ? 185 : mid ? 160 : 135, head = Mathf.Lerp(-span * .55f, 8, come) + 14 * a, long_ = span * (.45f + .55f * come) * (1 - .45f * a * a);
        Vector3 Out(float degrees) => w.turn * new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad), 0);

        // One band or line on the arc. lead, part: where it begins behind the head and how much of the length it takes; at: its radius in shares of r, which the tail leaves by drift.
        void Band(int layer, int n, float lead, float part, float at, float drift, float broad, float many, float heat, float gone, float torn, float rough, float speed, float seed, float early)
        {
            if (gone >= 1) return;
            for (int k = 0; k < n; k++)
            {
                float s = k / (n - 1f), d = head - long_ * (lead + part * s); var o = Out(d); float toward = Vector3.Dot(o, near);
                Blaze.P[k] = middle + o * (r * (at + drift * s * s)) - near * (.02f * s); warm[k] = .20f * toward - .05f; wide[k] = (Hump(s, early, .65f) + .04f) * (1 + .22f * toward);
            }
            Threads.Layer = layer; Threads.Lay(n, broad * thin, wide, near, many, heat, w.own + seed, gone, torn, rough, speed, null, warm);
        }

        // Behind: a band of almost black red, which the bright threads stand out from and which shows in the gaps between them. It goes last but one.
        Band(0, big ? 14 : mid ? 10 : 8, .08f, 1.05f, .94f, .06f, r * (big ? .40f : .32f), 4, -.40f, Stage(.50f, 1, a), .60f, 1, 1.6f, 3, .75f);
        // The threads: strands of their own, each with its radius, length and heat, with gaps between them. The hot ones burn down first.
        float cool = .34f * Stage(.2f, .7f, a), burnt = Stage(.30f, .88f, a);
        Band(1, big ? 18 : mid ? 16 : 11, 0, 1, 1f, -.08f, r * (big ? .17f : .16f), big ? 4 : 3, .76f - cool, burnt, .55f, .90f, 2.8f, 0, .62f);
        Band(1, big ? 14 : mid ? 12 : 9, .10f, .80f, .75f, -.10f, r * (big ? .13f : .11f), 3, .62f - cool, burnt, .70f, 1, 2.2f, 31, .65f);
        if (big) Band(1, 12, .15f, 1.02f, 1.17f, .08f, r * .09f, 3, .56f - cool, Stage(.35f, .90f, a), .75f, 1, 3.4f, 47, .70f);
        // Clean thin lines that frame it, one outside and one inside.
        Band(3, big ? 16 : mid ? 10 : 8, .02f, .86f, big ? 1.25f : 1.20f, .02f, big ? .034f : .028f, 1, .86f, Stage(.25f, .70f, a), 0, 0, 0, 11, .60f);
        Band(3, big ? 10 : mid ? 8 : 6, .10f, .55f, .60f, -.05f, big ? .026f : .022f, 1, .60f, Stage(.18f, .52f, a), 0, 0, 0, 17, .75f);

        // Curls of dark red that come loose along the rim, bend outwards against the flight, turn darker and shrink.
        int curls = big ? 6 : mid ? 4 : 3, points = big || mid ? 5 : 4;
        for (int i = 0; i < curls; i++)
        {
            float n = w.own + i * 7.3f, f = Loose(w, .05f + .035f * i); if (f <= 0) continue;
            float d = head - long_ * (.20f + .68f * (i + R(n)) / curls), size = r * (.26f + .18f * R(n + 1)) * (1 - .55f * f) * Mathf.SmoothStep(0, 1, f * 5);
            var o = Out(d); var back = Out(d - 90); var at = middle + o * (r * (1.10f + .20f * f)) + back * (r * .12f * f) + Vector3.up * (.10f * f);
            for (int k = 0; k < points; k++) { float s = k / (points - 1f), bend = -.2f + (1.4f + .8f * R(n + 2)) * s; Blaze.P[k] = at; at += (back * Mathf.Cos(bend) + o * Mathf.Sin(bend)) * (size / (points - 1)); warm[k] = .14f * Vector3.Dot(o, near); wide[k] = Hump(s, .55f, .5f) * (1 - .55f * s) + .03f; }
            Threads.Layer = 2; Threads.Lay(points, size * .34f * thin, wide, near, 2, .46f - .50f * f, n, .55f * f * f, .35f, .75f, 1.1f, null, warm);
        }

        // Sparks: short lines that fly off along the way of the blow and stay longest.
        int sparks = big ? 8 : mid ? 6 : 3;
        for (int i = 0; i < sparks; i++)
        {
            float n = w.own + i * 3.9f, f = Loose(w, .02f + .012f * i); if (f <= 0 || f >= 1) continue;
            float d = head - long_ * (.05f + .60f * R(n)); var o = Out(d); var go = Out(d + 90) * (.55f + .5f * R(n + 1)) + o * (.45f + .5f * R(n + 2)) + Vector3.up * .35f; var from = middle + o * (r * 1.05f); float far = r * (big ? .85f : .70f);
            Vector3 Fly(float q) => from + go * (far * (q * (2 - q))) - Vector3.up * (.18f * q * q);
            Threads.Layer = 4; Threads.Spark(Fly(Mathf.Max(0, f - .16f * (1 - .5f * f))), Fly(f), (big ? .034f : .028f) * thin, .93f - .25f * f, f * f * .85f, near);
        }
    }

    static void Streak(One w)
    {
        float a = w.age / w.life, come = Mathf.SmoothStep(0, 1, w.age / In), thin = w.thin; var near = FollowCam.Near;
        var way = w.way; var side = Vector3.Cross(way, near).normalized; var shift = (w.f ? w.f.Drawn - w.from : Vector3.zero) + near * .08f;
        var head = w.middle + shift + way * (.05f + .09f * come + .06f * a); float long_ = w.size * (.45f + .55f * come) * (1 - .35f * a * a);

        // Along the arm: lead, part: where it begins behind the head and how much of the length it takes; off: to the side, in metres, at the head and at the tail.
        void Line(int layer, int n, float lead, float part, float off, float open, float broad, float many, float heat, float gone, float torn, float rough, float speed, float seed, float early)
        {
            if (gone >= 1) return;
            for (int k = 0; k < n; k++) { float s = k / (n - 1f); Blaze.P[k] = head - way * (long_ * (lead + part * s)) + side * (off + open * s); wide[k] = Hump(s, early, .7f) + .04f; }
            Threads.Layer = layer; Threads.Lay(n, broad * thin, wide, near, many, heat, w.own + seed, gone, torn, rough, speed);
        }

        Line(0, 8, .06f, 1.05f, 0, 0, .19f, 3, -.30f, Stage(.45f, 1, a), .55f, 1, 1.5f, 3, .8f);
        Line(1, 10, 0, .95f, 0, 0, .13f, 5, .76f - .22f * Stage(.2f, .7f, a), Stage(.28f, .88f, a), .65f, 1, 3.2f, 0, .55f);
        Line(3, 6, .04f, .70f, .060f, .040f, .022f, 1, .86f, Stage(.25f, .70f, a), 0, 0, 0, 11, .7f);
        Line(3, 6, .14f, .55f, -.055f, -.035f, .018f, 1, .62f, Stage(.20f, .55f, a), 0, 0, 0, 17, .8f);
        Line(2, 6, .02f, .48f, 0, 0, .045f, 1, .97f, Stage(.08f, .38f, a), 0, 0, 0, 23, .6f);

        // Two curls that peel off to the sides.
        for (int i = 0; i < 2; i++)
        {
            float n = w.own + i * 7.3f, f = Loose(w, .06f + .05f * i), turn = i == 0 ? 1 : -1; if (f <= 0) continue;
            float size = (.15f + .07f * R(n)) * (1 - .5f * f) * Mathf.SmoothStep(0, 1, f * 5); var at = head - way * (long_ * (.25f + .35f * i)) + side * (turn * (.055f + .08f * f));
            for (int k = 0; k < 5; k++) { float s = k / 4f, bend = .15f + 2.2f * s; Blaze.P[k] = at; at += (-way * Mathf.Cos(bend) + side * (turn * Mathf.Sin(bend))) * (size / 4); wide[k] = Hump(s, .55f, .5f) * (1 - .55f * s) + .03f; }
            Threads.Layer = 2; Threads.Lay(5, size * .36f * thin, wide, near, 2, .46f - .50f * f, n, .55f * f * f, .35f, .75f, 1.1f);
        }

        // Sparks that shoot on ahead of the fist.
        for (int i = 0; i < 4; i++)
        {
            float n = w.own + i * 3.9f, f = Loose(w, .015f * i); if (f <= 0 || f >= 1) continue;
            var go = way * (.6f + .5f * R(n)) + side * ((R(n + 1) - .5f) * 1.1f) + Vector3.up * (.45f * (R(n + 2) - .3f));
            Vector3 Fly(float q) => head - way * .08f + go * (.42f * q * (2 - q)) - Vector3.up * (.12f * q * q);
            Threads.Layer = 4; Threads.Spark(Fly(Mathf.Max(0, f - .18f * (1 - .5f * f))), Fly(f), .026f * thin, .93f - .25f * f, f * f * .85f, near);
        }
    }
}
