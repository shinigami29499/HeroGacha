using System.Collections.Generic;
using UnityEngine;

/// <summary>The fire a quick step leaves on the floor: a burnt print with embers in it, three flames that lean back against the run, a little glow and a wisp of smoke (owner, 29 December 2026: "also add fire step"; "need smoke and ground burn"). Larger and longer with her stacks. Looks only.
/// The middle one is the tallest and goes out last. Asked for anew in every picture by the clock of the game alone (Pyre.cs), so a paused picture stands still.</summary>
[DefaultExecutionOrder(400)]
public class Footfire : MonoBehaviour
{
    struct Print { public Vector3 at, back; public float born, size, own; }
    static readonly List<Print> all = new(); static Footfire one; static bool smoked;          // smoked: every second print gives off smoke
    const int Most = 24;          // prints at once
    /// <summary>Seconds a print is seen: a larger one burns longer.</summary>
    static float Lasts(float size) => Mathf.Lerp(1.15f, 1.55f, Mathf.InverseLerp(.58f, 1.38f, size));

    // The flames from one side to the other: beside the middle, how far behind it the tip leans, how high, half how wide. Metres.
    static readonly float[] beside = { -.085f, 0, .09f }, behind = { .07f, .11f, .08f }, height = { .20f, .33f, .23f }, width = { .050f, .072f, .054f }, ends = { .50f, .78f, .60f };

    /// <summary>For the checks: prints that burn now.</summary>
    public static int Live => all.Count;

    /// <summary>A print at this place on the floor. back: against the run. False: the drawn fire is missing; show the old fire.</summary>
    public static bool Drop(Vector3 at, Vector3 back, float size)
    {
        if (!Pyre.Wake()) return false;
        if (!one) one = new GameObject("Footfire").AddComponent<Footfire>();
        back.y = 0; if (back.sqrMagnitude < 1e-6f) back = Vector3.left;
        if (all.Count >= Most) all.RemoveAt(0);
        all.Add(new Print { at = at, back = back.normalized, born = Time.time, size = size, own = Random.Range(0, 50f) });
        if ((smoked = !smoked)) Pyre.Smoke(at + Vector3.up * (.20f * size) + back.normalized * (.12f * size), Vector3.up * .42f, .40f * size, 1.15f, .15f);
        return true;
    }

    void Awake() => all.Clear();
    void OnDestroy() { if (one == this) { one = null; all.Clear(); } }
    void LateUpdate() => Step();

    /// <summary>Stamps all of them for this picture.</summary>
    public static void Step()
    {
        for (int i = all.Count - 1; i >= 0; i--) { float u = (Time.time - all[i].born) / Lasts(all[i].size); if (u >= 1) all.RemoveAt(i); else Lay(all[i], u); }
    }

    static void Lay(Print p, float u)
    {
        var across = Vector3.Cross(Vector3.up, p.back).normalized; var up = Vector3.up; float step = Mathf.Floor(Time.time * 10) / 10, size = p.size, come = Mathf.Min(1, .5f + u * Lasts(p.size) / .08f);
        Pyre.Burnt(p.at, p.back, .13f * size * come, .23f * size * come, p.own, 1 - Mathf.SmoothStep(0, 1, u * 1.15f), 1 - Mathf.SmoothStep(0, 1, (u - .7f) / .3f));
        Pyre.Glow(p.at + up * (.07f * size), .42f * size * come, .30f * (1 - u) * (1 - u), -.2f);
        for (int i = 0; i < 3; i++)
        {
            float left = Mathf.Clamp01((ends[i] - u) / .35f); if (left <= 0) continue;          // the outer ones go out first
            float tall = height[i] * size * come * (.55f + .45f * left) * (1 + .14f * Mathf.Sin(step * 11 + p.own + i * 2.1f));
            var root = p.at + across * (beside[i] * size) + up * (.03f * size); var tip = root + up * tall + p.back * (behind[i] * size * (.5f + u)) + across * (.02f * size * Mathf.Sin(step * 8 + i + p.own));
            Pyre.Lick(root - up * (.02f * size), tip, 1.3f * width[i] * size * (.4f + .6f * left), p.own + i * 3.1f, i == 1 ? -.06f : 0, Mathf.Min(1, left * 2));
        }
    }
}
