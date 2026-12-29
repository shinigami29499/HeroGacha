using System.Collections.Generic;
using UnityEngine;

/// <summary>What burns at the foot of Lin's Fire Dome (owner, 29 December 2026: "dom skill need smoke and ground burn for sphere as well"): a burning ring on the floor, small flames that stand on it, smoke that rises round the ball. When the dome breaks or ends, smoke goes up and the ground stays scorched and glows out. Looks only.
/// The floor breaks up round its foot (Crater.Foot): glowing cracks, slabs that stand, stones that hang in the heat, sparks that fall (owner, 29 December 2026: "u see the cradle is better?").
/// The middle stays open: plates and dark ground inside looked like a hole (owner, 28 December 2026), so they never come back.
/// Whoever has a dome asks for it in every picture; once nobody asks any more, it goes out by itself.</summary>
[DefaultExecutionOrder(410)]
public class Domefire : MonoBehaviour
{
    class Ring { public readonly int lamp = Glows.New(1); public object who; public Vector3 at; public float size, up, struck, own, gone, age; public bool held, full; }
    static readonly List<Ring> all = new(); static Domefire one;
    /// <summary>Seconds the ground glows and stays scorched afterwards.</summary>
    public const float Stays = 2.2f; const int Most = 8;

    /// <summary>For the checks: rings that are seen; those without a dome.</summary>
    public static int Seen => all.Count;
    public static int Left { get { int n = 0; foreach (var r in all) if (r.gone > 0) n++; return n; } }

    /// <summary>For the checks: how far the middle of the nearest ring under a standing dome is from a place.</summary>
    public static float Off(Vector3 at) { float off = 99; foreach (var r in all) if (r.gone <= 0) { var d = r.at - at; d.y = 0; off = Mathf.Min(off, d.magnitude); } return off; }
    /// <summary>What domes have left goes out now, softly.</summary>
    public static void Shut() { foreach (var r in all) if (r.gone > 0) r.gone = Mathf.Max(r.gone, Stays * .65f); }

    /// <summary>For every picture of the dome. size: the radius of its foot, metres; up: how far it has risen; struck: 1..0 after a blow; full: the dome of the leader, the others burn with fewer flames.</summary>
    public static void Hold(object who, Vector3 at, float size, float up, float struck, bool full)
    {
        if (!Pyre.Wake()) return; if (!one) one = new GameObject("Domefire").AddComponent<Domefire>();
        var r = all.Find(x => x.who == who && x.gone <= 0); if (r == null) { if (all.Count >= Most) all.RemoveAt(0); all.Add(r = new Ring { who = who, own = Random.Range(0, 50f) }); }
        r.at = at; r.size = size; r.up = up; r.struck = struck; r.full = full; r.held = true;
    }

    /// <summary>The breaking ball: round flames fly off its shell, thick head first, their tail behind them; they come out of the shell small, and go out while they are still flames, not as dots, and the smoke of the ring takes over (owner, 29 December 2026: "pointy flame is bad / lil dot flame on foot is also bad"). mid: its middle; round: its radius; u: 0 .. 1 of their flight.</summary>
    public static void Scraps(Vector3 mid, float round, float u, float own)
    {
        if (u >= 1) return; const int many = 11; float go = 1 - (1 - u) * (1 - u), less = Mathf.SmoothStep(.35f, 1, u / .18f) * (1 - .55f * u * u), there = 1 - Mathf.SmoothStep(0, 1, (u - .55f) / .45f);
        for (int i = 0; i < many; i++)
        {
            float odd = Mathf.Repeat(i * .618f + own, 1), other = Mathf.Repeat(i * .755f + own * 1.7f, 1), w = (i + .6f * (odd - .5f)) * Mathf.PI * 2 / many, lift = .05f + 1.05f * odd; var way = new Vector3(Mathf.Cos(w) * Mathf.Cos(lift), Mathf.Sin(lift), Mathf.Sin(w) * Mathf.Cos(lift));
            if (Vector3.Dot(way, FollowCam.Near) > .85f) continue;          // straight at the eye: it would lie over her face
            float far = round * (.55f + .45f * other), half = round * (.15f + .08f * other) * less, length = half * 2 * (1.25f + .9f * (1 - go)); var head = mid + way * (round * .95f + far * go) + Vector3.up * (.10f * round * u);
            Pyre.Lick(head, head - way * length, half, own + i * 5.7f, 0, there, 1.5f);
        }
    }

    /// <summary>The blow of the breaking dome: low round flames run out over the ground from its foot as far as the rule reaches, none beyond, and go out there. from, to: metres; size: of her dome against the first build; u: 0 .. 1.</summary>
    public static void Blast(Vector3 mid, float from, float to, float size, float u, float own)
    {
        if (u >= 1) return; const int many = 13; float go = 1 - (1 - u) * (1 - u) * (1 - u), there = Mathf.Min(1, u * 8) * (1 - Mathf.SmoothStep(0, 1, (u - .5f) / .5f));
        for (int i = 0; i < many; i++)
        {
            float odd = Mathf.Repeat(i * .618f + own, 1), w = (i + .5f * (odd - .5f)) * Mathf.PI * 2 / many, half = (.085f + .04f * odd) * size * (1 - .35f * u); var way = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w));
            var head = mid + way * Mathf.Lerp(from, to - half * .5f, go) + Vector3.up * (half * .7f); Pyre.Lick(head, head - way * (half * (2.4f + 2.2f * (1 - u))) + Vector3.up * (.35f * half), half, own + i * 3.3f, 0, there, 1.4f);
        }
    }

    void Awake() => all.Clear();
    void OnDestroy() { if (one == this) { one = null; all.Clear(); } }
    void LateUpdate() => Step(Time.deltaTime);

    /// <summary>Lays all of them for this picture.</summary>
    public static void Step(float dt)
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var r = all[i];
            if (!r.held) { if (r.gone <= 0) { Rise(r); r.who = null; } r.gone += Mathf.Max(dt, 1e-4f); if (r.gone >= Stays) { all.RemoveAt(i); continue; } }
            r.held = false; r.age += dt; Lay(r);
        }
    }

    /// <summary>The dome is gone: smoke goes up all round.</summary>
    static void Rise(Ring r)
    {
        // Few large puffs that overlap to one cloud, behind her and at both sides: many small ones look like stones.
        int n = r.full ? 4 : 3; for (int i = 0; i < n; i++) { float w = Mathf.PI * ((i + .5f + Random.Range(-.15f, .15f)) / n); Pyre.Smoke(r.at + new Vector3(Mathf.Cos(w) * r.size * .62f, .30f + .16f * (i % 2), Mathf.Sin(w) * r.size * .55f), Vector3.up * Random.Range(.40f, .60f), Random.Range(.92f, 1.08f) * r.size, Random.Range(1.5f, 2f), .1f); }
    }

    static void Lay(Ring r)
    {
        float u = r.gone / Stays, time = Time.time, flames = r.up * (1 - Mathf.SmoothStep(0, 1, r.gone / .7f));
        // The broken floor: it cools once the dome is gone and closes before the marks are gone.
        Crater.Foot(r.at, r.size, Mathf.Min(r.age, .85f) + r.gone, Mathf.InverseLerp(.5f, Stays, r.gone), r.up * (.82f + .10f * Mathf.Sin(time * 5.5f + r.own) + .20f * r.struck), r.own);
        Weight(r, time);
        Pyre.Scorch(r.at, r.size, r.own, r.gone > 0 ? 1 - Mathf.SmoothStep(0, 1, u * 1.25f) : .85f + .15f * r.struck, r.up * (1 - Mathf.SmoothStep(0, 1, (u - .72f) / .28f)));
        Glows.Put(r.lamp, r.at + Vector3.up * .5f, r.size * 1.25f, new Color(1, .42f, .11f), .50f * flames * (1 + .4f * r.struck));
        if (flames > .02f)
        {
            int n = r.full ? 13 : 8;
            for (int i = 0; i < n; i++)
            {
                // Each stands up, licks and goes out, then the next begins a little farther along the ring.
                float go = time * (1.25f + .11f * (i * 5 % 4)) + r.own + i * .37f, turn = Mathf.Floor(go), f = go - turn, w = (i + .7f * Chance(turn + i * 3.1f)) * Mathf.PI * 2 / n, s = Mathf.Sin(w), swell = Mathf.Sin(Mathf.PI * Mathf.Pow(f, .7f));
                var out_ = new Vector3(Mathf.Cos(w), 0, s); var root = r.at + out_ * r.size;
                // Before her they stay low, so that she and whoever stands there are seen.
                float tall = (s < -.2f ? .21f : .40f) * (.75f + .5f * Chance(turn * 1.7f + i)) * swell * (1 + .5f * r.struck) * flames;
                Pyre.Lick(root - Vector3.up * .02f, root + Vector3.up * tall + out_ * (.25f * tall), .105f * (.6f + .4f * swell), r.own + i * 3.7f + turn % 31, 0, Mathf.Min(1, flames * 1.5f));
            }
            Pyre.Embers(r.at + Vector3.up * .05f, .075f, r.own, Mathf.RoundToInt((r.full ? 6 : 3) * Quality.Now.rich), 2 * r.size, Vector3.zero, -.1f, flames);
        }
        if (r.gone > 0) return;
        if (Storm.On) for (int i = 0; i < 2; i++) { float go = time * .55f + r.own * 1.3f + i * .5f, turn = Mathf.Floor(go), f = go - turn, x = (Chance(turn + i * 5.1f) - .5f) * 1.1f; Pyre.Fume(r.at + new Vector3(x * r.size, 0, .2f) + Vector3.up * (r.size * (1.05f - .25f * x * x) + .55f * f), r.size * (.50f + .45f * f), r.size * (.46f + .42f * f), r.own + i * 6.3f + turn % 47, 1.2f * Mathf.Min(1, f * 4) * (1 - f) * r.up, .5f); }          // rolls off the top of the ball
        for (int i = 0, n = 2; i < n; i++)
        {
            // At both sides and behind, never before her.
            float go = time * .62f + r.own + i / (float)n, turn = Mathf.Floor(go), f = go - turn, w = Mathf.PI * (.02f + .96f * (i + Chance(turn + i * 7.3f)) / n);
            Pyre.Fume(r.at + new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)) * (r.size * (1.05f + .12f * f)) + Vector3.up * (.22f + .95f * f), r.size * (.52f + .40f * f), r.size * (.66f + .50f * f), r.own + i * 9.1f + turn % 53, 1.35f * Mathf.Min(1, f * 5) * (1 - f) * r.up, .1f);
        }
    }

    /// <summary>What the heat lifts and what falls: a few stones hang over the broken ring, at its sides and behind so that none stands before her, and drop when the dome goes; sparks come off the ball and fall.</summary>
    static void Weight(Ring r, float time)
    {
        int rocks = Mathf.RoundToInt((r.full ? 6 : 3) * Quality.Now.rich); float drop = r.gone * r.gone * 3.5f, rise = Mathf.SmoothStep(0, 1, r.age / .5f);
        for (int i = 0; i < rocks; i++)
        {
            float odd = Chance(r.own + i * 7.7f), w = Mathf.PI * (-.08f + 1.16f * (i + .5f + .5f * (odd - .5f)) / rocks), far = r.size * (1.38f + .35f * Chance(r.own + i * 3.3f));
            float high = Mathf.Max(.03f, rise * (.16f + .42f * odd) + .035f * Mathf.Sin(time * (1.6f + odd) + i * 2.3f) - drop);
            Crater.Rock(r.at + new Vector3(Mathf.Cos(w) * far, high, Mathf.Sin(w) * far), Quaternion.Euler(20 * odd - 10, 360 * odd + 25 * time * (odd - .5f), 30 * odd - 15), r.size * (.075f + .065f * Chance(r.own + i * 1.9f)) * Mathf.Min(1, r.age * 6), Mathf.InverseLerp(.4f, 1.3f, r.gone));
        }
        if (r.gone > 0 || r.up < .6f) return;
        int sparks = Mathf.RoundToInt((r.full ? 12 : 5) * Quality.Now.rich);
        for (int i = 0; i < sparks; i++)
        {
            float go = time * (.9f + .13f * (i * 5 % 4)) + r.own * 2.3f + i * .29f, turn = Mathf.Floor(go) % 977, f = go - Mathf.Floor(go), w = Chance(turn + i * 4.1f) * Mathf.PI * 2, high = .25f + .65f * Chance(turn * 1.3f + i), far = r.size * (1.02f + .22f * f) * Mathf.Sqrt(1 - .6f * high * high);
            var p = r.at + new Vector3(Mathf.Cos(w) * far, Mathf.Max(.02f, r.size * 1.3f * high + .25f * f - 1.5f * f * f), Mathf.Sin(w) * far); var fall = Vector3.up * (.02f + .07f * f);
            Pyre.Spark(p - fall, p + fall, .016f, 0, r.up * Mathf.Min(1, f * 6) * Mathf.Min(1, (1 - f) * 2.5f));
        }
    }

    static float Chance(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }
}
