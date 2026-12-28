using System.Collections.Generic;
using UnityEngine;

/// <summary>The fire a quick step leaves on the floor (owner, 27 December 2026: "I want all fire vfx better"): low and wide, three full, soft tongues that lick back against the run (owner, 28 December 2026: soft like the dragon, "powerful but gentle"), a soft rim where the foot pushed off, a dim pool on the ground, two round drops. Looks only.
/// It ends in stages: the bright middle first, then the ones beside it, last the ground. All prints lie in the one mesh of Threads, laid anew in every picture from the clock of the game alone, so a paused picture stands still.
/// At most 50 points (two corners each) for one print, 100 corners and no draw of its own. The drop of fire before was 495 corners and a draw.</summary>
[DefaultExecutionOrder(400)]
public class Footfire : MonoBehaviour
{
    struct Print { public Vector3 at, back; public float born, size, own; }
    static readonly List<Print> all = new(); static Footfire one;
    const float Life = .62f; const int Most = 40, Long = 8, Rim = 9, Glow = 5;

    // The tongues from one side to the other: where the root stands beside the middle and behind it, how far back and how high it licks, how wide it is. Metres.
    static readonly float[] beside = { -.050f, 0, .054f }, behind = { .000f, .020f, -.005f }, length = { .17f, .31f, .21f }, height = { .115f, .240f, .150f }, width = { .125f, .185f, .130f };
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
        Threads.Layer = 0; Threads.Lay(Glow, .25f * size * come, wide, up, 0, .06f, p.own, .15f + .85f * Mathf.SmoothStep(0, 1, (u - .45f) / .55f), .50f, 1, .2f, flat);

        // The clean rim round the front: there the foot pushed off.
        float spread = (.82f + .25f * come + .2f * u) * size;
        for (int j = 0; j < Rim; j++) { float s = j / (Rim - 1f), a = (s - .5f) * 3.7f; Blaze.P[j] = p.at + (p.back * (-.085f * Mathf.Cos(a) + .02f) + across * (.135f * Mathf.Sin(a))) * spread + up * .012f; wide[j] = Mathf.Pow(Mathf.Sin(Mathf.PI * (.04f + .92f * s)), .8f); }
        Threads.Layer = 1; Threads.Lay(Rim, .050f * size * (1 - .3f * u), wide, up, 0, .22f - .20f * u, p.own + 3, .10f + .90f * Mathf.SmoothStep(0, 1, (u - .2f) / .55f), .25f, .15f, 0, flat);

        // The tongues: the middle one large and bright, the outer ones smaller. Full at the root, round at the tip, they sway slowly.
        for (int i = 0; i < 3; i++)
        {
            bool main = i == 1; float phase = i * 1.9f + p.own, high = height[i] * size * come * sink * (1 + .10f * Mathf.Sin(time * 9 + phase)), far = length[i] * size * come * drift;
            var root = p.at + across * (beside[i] * size) + p.back * (behind[i] * size) + up * (.02f * size);
            for (int j = 0; j < Long; j++)
            {
                float s = j / (Long - 1f);
                Blaze.P[j] = root + p.back * (far * s * (.6f + .4f * s)) + up * (high * s * (1.45f - .45f * s) + .020f * size * s * Mathf.Sin(s * 3.6f - time * 7 + phase * 2)) + across * ((beside[i] * .45f + .034f * Mathf.Sin(s * 3.2f - time * 6 + phase)) * s * size);
                wide[j] = Mathf.Sqrt(Mathf.Clamp01(s * 5 + .10f)) * Mathf.Pow(1 - s, .62f) * (1 + .25f * Mathf.Sin(Mathf.PI * s)) + .02f;
            }
            float ends = main ? .22f : .40f;          // the bright one first
            Threads.Layer = main ? 4 : 3; Threads.Lay(Long, width[i] * size * (1 - .20f * u), wide, near, 0, (main ? .74f : .48f) - .40f * u, p.own + i * 7.3f, Mathf.SmoothStep(0, 1, (u - ends) / (1 - ends)), speed: .8f);
        }

        // Two round drops fly back and up.
        for (int i = 0; i < 2; i++)
        {
            float f = (u - .1f - .12f * i) / .7f; if (f <= 0 || f >= 1) continue;
            var from = p.at + p.back * ((.06f + .30f * f) * size) + across * ((i == 0 ? -1 : 1) * (.05f + .08f * f) * size) + up * ((.06f + .30f * f - .12f * f * f) * size); var fly = (p.back * .7f + up * (.7f - f)) * (.055f * size);
            for (int j = 0; j < 5; j++) { float s = j / 4f; Blaze.P[j] = from + fly * s; wide[j] = Mathf.Sqrt(s * (1.02f - s)) * 2 * (.6f + .4f * s) + .02f; }
            Threads.Layer = 5; Threads.Lay(5, .036f * size, wide, near, 0, .60f - .35f * f, p.own + i, f * f);
        }
    }
}
