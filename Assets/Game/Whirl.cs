using System.Collections.Generic;
using UnityEngine;

/// <summary>The cyclone of Dragon Flame: a column of fire that stands in space (owner, 27 December 2026: "need better squirl instead of just 2d"). Strands come in over the floor from the edge of the pull, wind up around the middle and open towards the top like a cup. They stand like bands on the wall of that column, so they are broad in front and behind and turn thin at the sides; those behind are darker and are hidden by whoever hangs in the middle, those in front are bright, few and with gaps. Curls come loose at the upper rim, sparks climb along, dust and small stones are drawn in.
/// It lives from being called once a picture (Fx.Cyclone). When the calls stop at the end of the leap it is pulled in under the slam, when they stop earlier it burns away. All of it is laid as strips of Threads: one draw.</summary>
public class Whirl : MonoBehaviour
{
    class One { public Fighter who; public Vector3 at; public float range, u, turn, own, end, next, far; public bool fed; }
    static readonly List<One> all = new(); const int Long = 34, Strands = 6, Lines = 7, Curls = 12, Sparks = 34; const float Late = .85f;          // Late: from this share of the leap on the slam swallows it
    static readonly float[] wide = new float[Long], warm = new float[Long]; static readonly Vector3[] face = new Vector3[Long];

    void Awake() => all.Clear();

    /// <summary>Which way round: 1 from x towards z.</summary>
    public const float Way = 1;
    public static int Live => all.Count;

    public static void Go(Fighter who, Vector3 at, float range, float u)
    {
        at.y = 0; var w = all.Find(x => x.who == who && x.end == 0); if (w != null && u < w.u - .2f) w = null;
        if (w == null) all.Add(w = new One { who = who, at = at, own = Random.Range(0, 50f) }); w.at = Vector3.Lerp(at, w.at, Mathf.Exp(-14 * Time.deltaTime)); w.range = range; w.u = u; w.fed = true;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime; for (int i = all.Count - 1; i >= 0; i--)
        {
            var w = all[i]; if (!w.fed) { w.end += dt / (w.u > Late ? .15f : .45f); if (w.end >= 1) { all.RemoveAt(i); continue; } } w.fed = Fx.Paused && w.fed; w.turn += dt * (.62f + 1.15f * w.u * w.u); Lay(w, dt);
        }
    }

    /// <summary>A number from 0 to 1 that always belongs to the same n.</summary>
    static float R(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }

    /// <summary>A hump from 0 over 1 back to 0 while s goes from 0 to 1. early: below 1 its top lies nearer to the beginning; flat: below 1 it is fuller. Never below 0, or the power of it would be no number.</summary>
    static float Hump(float s, float early, float flat) => Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.Pow(Mathf.Clamp01(s), early) * Mathf.PI)), flat);

    static void Lay(One w, float dt)
    {
        bool eaten = w.end > 0 && w.u > Late; float grow = Mathf.SmoothStep(0, 1, w.u / .16f), tight = Mathf.Pow(Mathf.InverseLerp(.40f, 1, w.u), 1.6f), pull = eaten ? w.end * w.end : 0, gone = eaten ? .75f * w.end : w.end;
        // rim: where the strands begin on the floor; foot and mouth: how far the wall of the column stands from the middle at its foot and at its top; tall: how high it is. The bodies hang inside of it.
        float rim = w.range * (.60f + .40f * grow) * (1 - .22f * tight) * (1 - .80f * pull), t = w.turn, tall = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.06f, .50f, w.u)) * (1.75f + .35f * tight) * (1 - .9f * pull), low = rim * .62f, mouth = rim * (.98f - .12f * tight);
        var foot = w.at + Crater.Shift(w.at) + Vector3.up * .04f; var near = FollowCam.Near; var ahead = new Vector3(near.x, 0, near.z).normalized; w.far = rim; if (!Threads.Wake()) return;
        Vector3 At(float a, float r, float up) => foot + new Vector3(Mathf.Cos(a) * r, up, Mathf.Sin(a) * r);
        // One point of a strand that begins at the angle a0 and goes round by so much. s: 0 at the edge on the floor, from Lifts on up the wall, 1 at the top. out_: the wall lies so much farther out.
        const float Lifts = .30f;
        void Climb(int k, float s, float a0, float round, float out_, float top)
        {
            float a = a0 + Way * round * s, c = Mathf.InverseLerp(Lifts, 1, s), rise = c * (.45f + .55f * c), r = s < Lifts ? Mathf.Lerp(rim, low, Mathf.SmoothStep(0, 1, s / Lifts)) : Mathf.Lerp(low, mouth, rise); r *= out_;
            Blaze.P[k] = At(a, r, tall * top * rise + .02f); var side = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); float up = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Lifts * .5f, Lifts + .22f, s)); face[k] = (side * (1 - up) + Vector3.up * (up + .28f)).normalized; warm[k] = .24f * Vector3.Dot(side, ahead) - .04f;          // warm: bright in front, dark behind
        }

        // The strands: broad bands of threads, each with a height and a width of its own.
        for (int i = 0; i < Strands; i++)
        {
            bool lean_ = i % 3 == 1; float own = R(i + w.own), a0 = w.own + i * Mathf.PI * 2 / Strands + t * (4.4f + .5f * (i % 2)) * Way, round = 5.0f + 1.4f * own, top = lean_ ? .55f + .2f * own : .85f + .25f * own; bool lean = i % 2 == 1;
            for (int k = 0; k < Long; k++) { float s = k / (Long - 1f); Climb(k, s, a0, round, lean ? 1.06f : .96f, top); wide[k] = Hump(s, 1.35f, .70f) * Mathf.Lerp(.55f, 1.25f, s) + .02f; }
            Threads.Lay(Long, w.range * (lean ? .16f : .25f) * grow * (1 - .3f * pull), wide, near, lean ? 5 : 9, lean ? .80f : .62f, w.own + i * 7.3f, gone, .60f, 1, 3.6f, face, warm);
        }

        // Clean thin lines on the same wall, a little outside, that race round at every height.
        for (int i = 0; i < Lines; i++)
        {
            float run = t * 1.3f + R(i + w.own), turn = Mathf.Floor(run), f = run - turn, n = i * 3.7f + turn * 17.1f + w.own, a0 = R(n) * 6.283f + t * 6.0f * Way, h = R(n + 1) * .9f + .08f * f, r = Mathf.Lerp(low, mouth, h) * (1.05f + .10f * R(n + 2)), span = .9f + 1.1f * R(n + 3);
            for (int k = 0; k < 14; k++) { float s = k / 13f, a = a0 + Way * span * s; Blaze.P[k] = At(a, r, tall * (h + .10f * s) + .03f); face[k] = near; warm[k] = .12f * Vector3.Dot(new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), ahead) - .06f; wide[k] = Hump(s, 1.5f, 1) + .05f; }
            Threads.Lay(14, .030f * grow, wide, near, 1, .92f, 0, Mathf.Max(gone, 1 - Mathf.Sin(f * Mathf.PI) * 1.3f), 0, 0, 0, face, warm);
        }

        // Curls: small hooks of flame that come loose at the upper part of the wall, bend outwards and up against the flight, turn red and shrink.
        if (tall > .3f) for (int i = 0; i < Curls; i++)
        {
            float run = t * 1.25f + i * .618f, turn = Mathf.Floor(run), f = run - turn, n = i * 5.3f + turn * 13.7f + w.own, a0 = R(n) * 6.283f + t * 3.4f * Way - f * .5f * Way, h = .35f + .65f * R(n + 1), r = Mathf.Lerp(low, mouth, h) * (1 + .10f * f), size = w.range * (.12f + .20f * R(n + 2) * R(n + 2)) * Hump(f, .55f, 1), hook = R(n + 3) < .5f ? 1.6f : 2.7f;
            var at = At(a0, r, tall * h + .12f * f); var out_ = new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0)); var back = new Vector3(out_.z, 0, -out_.x) * Way; float shade = .14f * Vector3.Dot(out_, ahead);
            for (int k = 0; k < 9; k++) { float s = k / 8f, b = hook * s - .5f; Blaze.P[k] = at; at += (back * Mathf.Cos(b) + (out_ * .6f + Vector3.up) * Mathf.Sin(b)) * (size / 8); wide[k] = Hump(s, .55f, .5f) * (1 - .55f * s) + .02f; }
            Threads.Lay(9, size * .50f, wide, near, 3, .74f - .30f * f + shade, n, Mathf.Max(gone * .8f, .42f * f), .30f, .70f, 1.2f);
        }

        // Sparks: short lines along their flight. Most climb round the column and leave over its rim, some are drawn in over the floor; every fifth is a dark flake.
        for (int i = 0; i < Sparks; i++)
        {
            float run = t * (.9f + .5f * R(i)) + R(i + 7), turn = Mathf.Floor(run), f = run - turn, n = i * 2.9f + turn * 11.3f + w.own; bool floor = i % 3 == 0, flake = i % 5 == 0; float a0 = R(n) * 6.283f, up = R(n + 1);
            Vector3 Fly(float q) => floor ? At(a0 + Way * q * 2.4f, rim * Mathf.Lerp(1.08f, .60f, q * q), .05f + .25f * up * q) : At(a0 + t * 2 * Way + Way * q * 2.2f, Mathf.Lerp(low, mouth, q) * (1.02f + .22f * up * q), tall * (.10f + 1.15f * q * (.6f + .4f * up)));
            Threads.Spark(Fly(f - (flake ? .03f : .065f)), Fly(f), (flake ? .070f : .034f) * grow, flake ? 0 : .9f, Mathf.Max(gone, 1 - Mathf.Sin(f * Mathf.PI) * 1.6f, flake ? .55f : 0), near);
        }

        if (w.end == 0 && grow > .3f) for (w.next -= dt; w.next < 0; w.next += .045f) Fx.Indraw(foot, Mathf.Max(rim, 1.2f), Way);
    }
}
