using System.Collections.Generic;
using UnityEngine;

/// <summary>The fire a quick step leaves on the floor (owner, 27 December 2026: "I want all fire vfx better"): low and wide, tongues that lick back against the run, a clean rim where the foot pushed off, dim red on the ground, two sparks. Looks only.
/// It ends in stages: the bright middle first, then the orange beside it, last the dark red at the sides and the ground. All prints lie in the one mesh of Threads, laid anew in every picture from the clock of the game alone, so a paused picture stands still.
/// At most 50 points (two corners each) for one print, 100 corners and no draw of its own. The drop of fire before was 495 corners and a draw.</summary>
[DefaultExecutionOrder(400)]
public class Footfire : MonoBehaviour
{
    struct Print { public Vector3 at, back; public float born, size, own; }
    static readonly List<Print> all = new(); static Footfire one;
    const float Life = .62f; const int Most = 40, Long = 6, Rim = 9, Glow = 5;

    // The tongues from one side to the other: where the root stands beside the middle and behind it, how far back and how high it licks, how wide it is. Metres.
    static readonly float[] beside = { -.10f, -.055f, 0, .058f, .105f }, behind = { -.02f, .025f, .045f, .015f, -.025f }, length = { .14f, .20f, .26f, .22f, .15f }, height = { .11f, .17f, .235f, .185f, .12f }, width = { .062f, .085f, .105f, .09f, .065f };
    static readonly float[] wide = new float[Rim]; static readonly Vector3[] flat = new Vector3[Rim];

    /// <summary>For the checks: prints that burn now.</summary>
    public static int Live => all.Count;

    /// <summary>A print at this place on the floor. back: against the run. False: threads cannot be drawn; show the old fire.</summary>
    public static bool Drop(Vector3 at, Vector3 back, float size)
    {
        if (!Threads.Wake()) return false;
        if (!one) one = new GameObject("Footfire").AddComponent<Footfire>();
        back.y = 0; if (back.sqrMagnitude < 1e-6f) back = Vector3.left;
        if (all.Count >= Most) all.RemoveAt(0);
        all.Add(new Print { at = at, back = back.normalized, born = Time.time, size = size, own = Random.Range(0, 50f) }); return true;
    }

    void Awake() { all.Clear(); for (int i = 0; i < Rim; i++) flat[i] = Vector3.up; }
    void OnDestroy() { if (one == this) { one = null; all.Clear(); } }
    void LateUpdate() => Step();

    /// <summary>Lays all of them for this picture.</summary>
    public static void Step()
    {
        if (all.Count == 0 || !Threads.Wake()) return;
        for (int i = all.Count - 1; i >= 0; i--) { float u = (Time.time - all[i].born) / Life; if (u >= 1) all.RemoveAt(i); else Lay(all[i], u); }
        Threads.Layer = 0;
    }

    static void Lay(Print p, float u)
    {
        var near = FollowCam.Near; var across = Vector3.Cross(Vector3.up, p.back).normalized; var up = Vector3.up;
        float time = Time.time, size = p.size, age = u * Life, come = Mathf.Min(1, .45f + age / .1f), sink = 1 - .65f * Mathf.SmoothStep(0, 1, (u - .35f) / .65f), drift = 1 + .28f * u;

        // Dim red on the ground under it all.
        for (int j = 0; j < Glow; j++) { float s = j / (Glow - 1f); Blaze.P[j] = p.at + p.back * ((-.07f + .33f * s * drift) * size) + up * .006f; wide[j] = Mathf.Sin(Mathf.PI * (.12f + .8f * s)); }
        Threads.Layer = 0; Threads.Lay(Glow, .23f * size * come, wide, up, 5, .17f - .08f * u, p.own, Mathf.SmoothStep(0, 1, (u - .55f) / .45f), 0, 1, .2f, flat);

        // The clean rim round the front: there the foot pushed off.
        float spread = (.82f + .25f * come + .2f * u) * size;
        for (int j = 0; j < Rim; j++) { float s = j / (Rim - 1f), a = (s - .5f) * 3.7f; Blaze.P[j] = p.at + (p.back * (-.085f * Mathf.Cos(a) + .02f) + across * (.135f * Mathf.Sin(a))) * spread + up * .012f; wide[j] = Mathf.Pow(Mathf.Sin(Mathf.PI * (.04f + .92f * s)), .8f); }
        Threads.Layer = 1; Threads.Lay(Rim, .024f * size * (1 - .5f * u), wide, up, 1, .52f - .32f * u, p.own + 3, Mathf.SmoothStep(0, 1, (u - .3f) / .55f), 0, .15f, 0, flat);

        // The tongues: the middle one large and bright, the outer ones small and dark.
        for (int i = 0; i < 5; i++)
        {
            int out_ = Mathf.Abs(i - 2); float phase = i * 1.9f + p.own, high = height[i] * size * come * sink * (1 + .16f * Mathf.Sin(time * 17 + phase)), far = length[i] * size * come * drift;
            var root = p.at + across * (beside[i] * size) + p.back * (behind[i] * size) + up * (.015f * size);
            for (int j = 0; j < Long; j++)
            {
                float s = j / (Long - 1f);
                Blaze.P[j] = root + p.back * (far * s * (.6f + .4f * s)) + up * (high * s * (1.35f - .35f * s) + .028f * size * s * Mathf.Sin(s * 6 - time * 13 + phase * 2)) + across * ((beside[i] * .45f + .032f * Mathf.Sin(s * 5 - time * 11 + phase)) * s * size);
                wide[j] = Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * (.15f + .85f * s))), .8f) * (1 - .5f * s) + .03f;
            }
            float ends = out_ == 0 ? .18f : out_ == 1 ? .34f : .50f;          // the bright one first
            Threads.Layer = 4 - out_; Threads.Lay(Long, width[i] * size * (1 - .25f * u), wide, near, 4, (out_ == 0 ? .90f : out_ == 1 ? .70f : .48f) - .46f * u, p.own + i * 7.3f, Mathf.SmoothStep(0, 1, (u - ends) / .5f), .65f, .7f, 1.1f);
        }

        // Two sparks fly back and up.
        for (int i = 0; i < 2; i++)
        {
            float f = (u - .1f - .12f * i) / .7f; if (f <= 0 || f >= 1) continue;
            var from = p.at + p.back * ((.06f + .30f * f) * size) + across * ((i == 0 ? -1 : 1) * (.05f + .08f * f) * size) + up * ((.06f + .30f * f - .12f * f * f) * size);
            Threads.Layer = 5; Threads.Spark(from, from + (p.back * .7f + up * (.7f - f)) * (.06f * size), .022f * size, .85f - .45f * f, f * f, near);
        }
    }
}
