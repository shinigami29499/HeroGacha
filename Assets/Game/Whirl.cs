using System.Collections.Generic;
using UnityEngine;

/// <summary>The cyclone of Dragon Flame: a flat whirl of fire on the floor that draws everything to one place. Long narrow bands run inwards on a curve, half of them low on the floor and half at the height of the knees, so that they pass in front of and behind the bodies; a low funnel in the middle, a thin ring where the pull begins; embers, dust and small stones are drawn in.
/// It lives from being called once a picture (Fx.Cyclone). When the calls stop at the end of the leap it is pulled in under the slam, when they stop earlier it burns away. All of it is laid as strips of Blaze: no draw of its own.</summary>
public class Whirl : MonoBehaviour
{
    class One { public Fighter who; public Vector3 at; public float range, u, turn, own, end, next, far; public bool fed; }
    static readonly List<One> all = new(); const int Bands = 5, Long = 26; const float Late = .85f;          // Late: from this share of the leap on the slam swallows it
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
            var w = all[i]; if (!w.fed) { w.end += dt / (w.u > Late ? .15f : .26f); if (w.end >= 1) { all.RemoveAt(i); continue; } } w.fed = Fx.Paused && w.fed; w.turn += dt * (.62f + 1.15f * w.u * w.u); Lay(w, dt);
        }
    }

    static void Lay(One w, float dt)
    {
        bool eaten = w.end > 0 && w.u > Late; float grow = Mathf.SmoothStep(0, 1, w.u / .16f), tight = Mathf.Pow(Mathf.InverseLerp(.40f, 1, w.u), 1.6f), pull = eaten ? w.end * w.end : 0, gone = eaten ? .75f * w.end : w.end;
        float rim = w.range * (.55f + .45f * grow) * (1 - .50f * tight) * (1 - .80f * pull), fat = w.range * .040f * (.35f + .65f * grow) * (1 - .30f * pull); var foot = w.at + Crater.Shift(w.at) + Vector3.up * .05f; var flat = (Vector3.up + FollowCam.Near * .35f).normalized; w.far = rim;

        // The ring at the edge: three thin arcs that go round slowly and run in at the end.
        float edge = Mathf.Lerp(w.range, rim, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.45f, .75f, w.u)));
        for (int i = 0; i < 3; i++)
        {
            float from = i * Mathf.PI * 2 / 3 + w.turn * .55f * Way;
            for (int k = 0; k < Long; k++) { float s = k / (Long - 1f), a = from + s * 1.75f * Way; Blaze.P[k] = foot + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (edge * (1 + .010f * Mathf.Sin(a * 9 + w.turn * 6))); wide[k] = Mathf.Sqrt(Mathf.Max(.001f, Mathf.Sin(s * Mathf.PI))); }
            Blaze.Strip(Long, .062f * grow, .12f, .22f, .62f, w.own + i * 9, Mathf.Max(gone, .85f * tight), false, flat, widths: wide);
        }

        // The bands: each slides along its own curve from the edge to the middle and is born again outside.
        for (int layer = 0; layer < 2; layer++)
            for (int i = 0; i < Bands; i++)
            {
                float run = w.turn * (layer == 0 ? .95f : 1.35f) + i / (float)Bands + layer * .13f, turn = Mathf.Floor(run), f = run - turn, own = w.own + i * 7.3f + layer * 31 + turn * 3.7f, tail = layer == 0 ? .62f : .40f, head = f * (1 + tail), start = (i - Bands * turn) * (Mathf.PI * 4 / Bands - 5 * (1 + tail) / Bands) * Way;          // so that the heads stand two fifths of a circle apart, one after the other: never all on one side
                bool high = i % 2 == 1; float up = high ? .34f : .03f, strong = layer == 0 ? 1 : .42f;
                for (int k = 0; k < Long; k++)
                {
                    float s = k / (Long - 1f), q = head - tail * (1 - s), c = Mathf.Clamp01(q), r = rim * Mathf.Pow(.10f, c * c * .35f + c * .65f), a = start + Way * (q * 5.0f + layer * .2f) + .05f * Mathf.Sin(s * 9 + own - w.turn * 8);
                    Blaze.P[k] = foot + new Vector3(Mathf.Cos(a) * r, up * Mathf.SmoothStep(0, 1, c * 2.2f) + .05f * Mathf.Sin(s * 7 + own + w.turn * 7) * (high ? 1 : .3f), Mathf.Sin(a) * r);
                    wide[k] = Mathf.Pow(s, .7f) * Mathf.Sqrt(Mathf.Max(.0005f, 1 - s * s * s)) * (1.15f + .22f * Mathf.Sin(s * 11 - w.turn * 9 + own)) * Mathf.Lerp(.50f, 1.15f, r / rim) * (1 - Mathf.InverseLerp(1, 1 + tail, q));
                }
                Blaze.Strip(Long, fat * strong * 1.75f, .80f, .10f, .85f, own, Mathf.Max(gone, .8f * Mathf.InverseLerp(.16f, 0, f), .8f * Mathf.InverseLerp(.80f, 1, f)), false, high ? default : flat, widths: wide);
            }

        // The funnel: knee to hip high, three bands that wind up.
        float tall = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.08f, .45f, w.u)) * (.55f + .30f * tight) * (1 - pull); float mouth = .75f + .25f * tight;
        if (tall > .05f) for (int i = 0; i < 3; i++) Blaze.Spiral(foot, tall, .20f, mouth * (1 - .5f * pull), 0, w.own + i * 2.094f + w.turn * 7.0f * Way, .62f * Way, .125f, .62f, .85f, w.own + 50 + i * 5, gone);

        if (w.end == 0 && grow > .3f) for (w.next -= dt; w.next < 0; w.next += .030f) Fx.Indraw(foot, Mathf.Max(rim, 1.2f), Way);
    }
}
