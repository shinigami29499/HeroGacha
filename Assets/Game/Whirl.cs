using System.Collections.Generic;
using UnityEngine;

/// <summary>The cyclone of Dragon Flame: a flat whirl of fire on the floor that draws everything to one place. Arms of many thin threads run inwards on a curve, low on the floor and at the height of the knees; clean lines race between them, small curls come loose at the outside; a low funnel in the middle, a thin ring where the pull begins; sparks, dust and small stones are drawn in.
/// It lives from being called once a picture (Fx.Cyclone). When the calls stop at the end of the leap it is pulled in under the slam, when they stop earlier it burns away. All of it is laid as strips of Threads: one draw.</summary>
public class Whirl : MonoBehaviour
{
    class One { public Fighter who; public Vector3 at; public float range, u, turn, own, end, next, far; public bool fed; }
    static readonly List<One> all = new(); const int Long = 30, Curls = 22, Sparks = 36; const float Late = .85f;          // Late: from this share of the leap on the slam swallows it
    static readonly float[] wide = new float[Long];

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
        float rim = w.range * (.55f + .45f * grow) * (1 - .50f * tight) * (1 - .80f * pull), t = w.turn; var foot = w.at + Crater.Shift(w.at) + Vector3.up * .05f; var flat = (Vector3.up + FollowCam.Near * .35f).normalized; w.far = rim; if (!Threads.Wake()) return;
        Vector3 At(float a, float r, float up) => foot + new Vector3(Mathf.Cos(a) * r, up, Mathf.Sin(a) * r);

        // The ring at the edge: three arcs that go round slowly and run in at the end, each a frayed glowing thread with a clean line beside it.
        float edge = Mathf.Lerp(w.range, rim, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.45f, .75f, w.u))), shut = Mathf.Max(gone, .85f * tight);
        for (int i = 0; i < 3; i++) for (int line = 0; line < 2; line++)
        {
            float from = i * Mathf.PI * 2 / 3 + t * .55f * Way + line * .22f, span = line == 0 ? 1.80f : 1.25f;
            for (int k = 0; k < Long; k++) { float s = k / (Long - 1f), a = from + s * span * Way; Blaze.P[k] = At(a, edge * (line == 0 ? 1 + .011f * Mathf.Sin(a * 9 + t * 6) + .007f * Mathf.Sin(a * 23 - t * 9) : .955f), 0); wide[k] = Mathf.Sqrt(Mathf.Max(.001f, Mathf.Sin(s * Mathf.PI))); }
            if (line == 0) Threads.Lay(Long, .115f * grow, wide, flat, 3, .55f, w.own + i * 9, shut, 0, .75f, 1.2f); else Threads.Lay(Long, .020f * grow, wide, flat, 1, .80f, 0, shut, 0, 0);
        }

        // The arms: broad streams of threads that run inwards on a curve. Three lie on the floor, three narrow ones at the height of the knees, so that they pass in front of and behind the bodies.
        for (int layer = 0; layer < 2; layer++) for (int i = 0; i < 3; i++)
        {
            bool high = layer == 1; float start = w.own + (i + .5f * layer) * Mathf.PI * 2 / 3 + t * (high ? 4.3f : 3.6f) * Way, bend = high ? 2.3f : 2.7f, outer = high ? .80f : 1;
            for (int k = 0; k < Long; k++)
            {
                float s = k / (Long - 1f), r = rim * outer * Mathf.Pow(.13f, s * s * .3f + s * .7f), a = start + Way * bend * s;
                Blaze.P[k] = At(a, r, high ? .16f + .26f * Mathf.SmoothStep(0, 1, s * 1.6f) + .05f * Mathf.Sin(s * 7 + t * 7 + i) : .02f + .10f * s); wide[k] = Hump(s, .62f, .8f) * Mathf.Lerp(1, .55f, s) + .02f;
            }
            Threads.Lay(Long, w.range * (high ? .120f : .300f) * grow * (1 - .30f * pull), wide, flat, high ? 6 : 14, high ? .85f : .70f, w.own + i * 7.3f + layer * 31, gone, high ? -.35f : -.55f, 1, 3.4f);
        }

        // Clean thin lines that race round between the arms, each with a radius, a height and a length of its own.
        for (int i = 0; i < 9; i++)
        {
            float run = t * 1.5f + R(i + w.own), turn = Mathf.Floor(run), f = run - turn, n = i * 3.7f + turn * 17.1f + w.own, a0 = R(n) * 6.283f + t * 6.2f * Way, r = rim * (.40f + .66f * R(n + 1)), span = .55f + .75f * R(n + 2), up = R(n + 3); up = .04f + .5f * up * up;
            for (int k = 0; k < 12; k++) { float s = k / 11f; Blaze.P[k] = At(a0 + Way * span * s, r * (1 - .13f * s), up); wide[k] = Hump(s, 1.6f, 1) + .05f; }
            Threads.Lay(12, .030f * grow, wide, flat, 1, .95f, 0, Mathf.Max(gone, 1 - Mathf.Sin(f * Mathf.PI) * 1.3f), 0, 0);
        }

        // Curls: small hooks of flame that come loose at the outside of the arms, bend back against the flight, turn red and shrink.
        for (int i = 0; i < Curls; i++)
        {
            float run = t * 1.25f + i * .618f, turn = Mathf.Floor(run), f = run - turn, n = i * 5.3f + turn * 13.7f + w.own, a0 = w.own + (i % 3) * 2.094f + t * 3.6f * Way + (R(n) - .30f) * 1.9f - f * .5f * Way, r = rim * (.80f + .22f * R(n + 1) + .10f * f), size = w.range * (.09f + .17f * R(n + 2) * R(n + 2) + .03f * (i % 3)) * Hump(f, .55f, 1), hook = R(n + 3) < .5f ? 1.6f : 2.7f;
            var at = At(a0, r, .05f + .22f * R(n + 4) * f); var out_ = new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0)); var back = new Vector3(out_.z, 0, -out_.x) * Way;
            for (int k = 0; k < 9; k++) { float s = k / 8f, b = hook * s - .5f; Blaze.P[k] = at; at += (back * Mathf.Cos(b) + (out_ + Vector3.up * .7f) * Mathf.Sin(b)) * (size / 8); wide[k] = Hump(s, .55f, .5f) * (1 - .55f * s) + .02f; }
            Threads.Lay(9, size * .50f, wide, FollowCam.Near, 3, .80f - .30f * f, n, Mathf.Max(gone * .8f, .42f * f), .30f, .70f, 1.2f);
        }

        // The funnel: knee to hip high, three streams that wind up.
        float tall = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.08f, .45f, w.u)) * (.55f + .30f * tight) * (1 - pull), mouth = (.75f + .25f * tight) * (1 - .5f * pull);
        if (tall > .05f) for (int i = 0; i < 3; i++)
        {
            float start = w.own + i * 2.094f + t * 7 * Way;
            for (int k = 0; k < Long; k++) { float s = k / (Long - 1f); Blaze.P[k] = At(start + s * 4.1f * Way, Mathf.Lerp(.20f, mouth, s), tall * s); wide[k] = Hump(s, .8f, .7f) + .03f; }
            Threads.Lay(Long, .20f, wide, FollowCam.Near, 6, .75f, w.own + 50 + i * 5, gone, .5f, 1, 3);
        }

        // Sparks: short lines along their flight, most of them drawn in, some thrown off the edge; every fifth is a dark flake.
        for (int i = 0; i < Sparks; i++)
        {
            float run = t * (1.0f + .5f * R(i)) + R(i + 7), turn = Mathf.Floor(run), f = run - turn, n = i * 2.9f + turn * 11.3f + w.own, up = .05f + .75f * R(n + 1) * R(n + 1); bool off = i % 3 == 0, flake = i % 5 == 0;
            Vector3 Fly(float q) => off ? At(R(n) * 6.283f + t * 3 * Way + q * .45f, rim * (.95f + .22f * q), up + .25f * q) : At(R(n) * 6.283f + Way * q * 2.6f, rim * Mathf.Lerp(1.05f, .22f, q * q), up * (1 - .5f * q));
            Threads.Spark(Fly(f - (flake ? .03f : .075f)), Fly(f), (flake ? .070f : .034f) * grow, flake ? 0 : .9f, Mathf.Max(gone, 1 - Mathf.Sin(f * Mathf.PI) * 1.6f, flake ? .55f : 0), FollowCam.Near);
        }

        if (w.end == 0 && grow > .3f) for (w.next -= dt; w.next < 0; w.next += .045f) Fx.Indraw(foot, Mathf.Max(rim, 1.2f), Way);
    }
}
