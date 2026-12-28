using System.Collections.Generic;
using UnityEngine;

/// <summary>The fire a quick step leaves on the floor: one low flat tongue of fire, drawn out along her run, that burns on a scorched spot, shrinks and turns to smoke (owner, 29 December 2026: "also add fire step"; "need smoke and ground burn"; "pointy flame is bad / lil dot flame on foot is also bad"). Larger and longer with her stacks. Looks only.
/// Asked for anew in every picture by the clock of the game alone (Pyre.cs), so a paused picture stands still.</summary>
[DefaultExecutionOrder(400)]
public class Footfire : MonoBehaviour
{
    struct Print { public Vector3 at, back; public float born, size, own; public bool out_; }
    static readonly List<Print> all = new(); static Footfire one;
    const int Most = 24;          // prints at once
    /// <summary>Seconds a print is seen: a larger one burns longer.</summary>
    static float Lasts(float size) => Mathf.Lerp(1.15f, 1.55f, Mathf.InverseLerp(.58f, 1.38f, size));

    const float Out = .62f;          // share of its time after which the fire is smoke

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
        Pyre.Smoke(at + Vector3.up * (.14f * size) + back.normalized * (.10f * size), Vector3.up * .42f + back.normalized * .15f, .72f * Mathf.Max(.95f, size), .72f, .15f);
        return true;
    }

    void Awake() => all.Clear();
    void OnDestroy() { if (one == this) { one = null; all.Clear(); } }
    void LateUpdate() => Step();

    /// <summary>Stamps all of them for this picture.</summary>
    public static void Step()
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            float u = (Time.time - all[i].born) / Lasts(all[i].size); if (u >= 1) { all.RemoveAt(i); continue; }
            var p = all[i]; if (!p.out_ && u > Out - .12f) { p.out_ = true; all[i] = p; Pyre.Smoke(p.at + Vector3.up * (.08f * p.size), Vector3.up * .40f, .62f * Mathf.Max(.95f, p.size), .80f, .1f); }          // it goes over into smoke
            Lay(p, u);
        }
    }

    static void Lay(Print p, float u)
    {
        var across = Vector3.Cross(Vector3.up, p.back).normalized; float size = p.size, come = Mathf.Min(1, .8f + u * Lasts(p.size) / .08f), left = Mathf.Clamp01(1 - u / Out), fire = Mathf.Sqrt(left);
        Pyre.Burnt(p.at, p.back, .15f * size * come, .20f * size * come, p.own, 1 - Mathf.SmoothStep(0, 1, u / Out), 1 - Mathf.SmoothStep(0, 1, (u - .6f) / .4f));
if (left <= 0) return;
        // A low tongue of fire, drawn out along her run, its root where the foot stood: never a round lump (coordinator, 29 December 2026: "like a row of little pumpkins"). It gets shorter and thinner until the smoke takes over.
        float long_ = (.27f + .17f * size) * come * (.45f + .55f * fire), wide = (.058f + .025f * size) * come * (.50f + .50f * fire); var root = p.at - p.back * (.35f * long_) + Vector3.up * (.45f * wide);
        Pyre.Floor(p.at, .62f * size * come, .46f * size * come, .34f * left);
        Pyre.Lick(root, root + p.back * long_ + Vector3.up * (.22f * long_), wide, p.own, 0, Mathf.Min(1, left * 3), .9f);
    }
}
