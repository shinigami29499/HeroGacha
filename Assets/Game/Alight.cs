using System.Collections.Generic;
using UnityEngine;

/// <summary>The burn on a body (owner, 28 December 2026: "this kind of ing fire is out of placed.."; "fire spell should have some form of smoke"). The design lead's drawing (Design/fire/FIRE.md): closed flames with a drawn edge, rooted on the floor, and flat puffs of dark smoke behind them. Looks only.
/// Level 1 and 2: six curled licks round the feet; 3 and 4: five tall tongues behind the body as well; 5 and 6: taller, and one tongue climbs a leg. Stacks alone: two small licks. The face stays free: nothing in front goes above .4 of the figure's height.
/// Stamped anew in every picture from the clock of the game alone (Pyre.cs), so a paused picture stands still.</summary>
[DefaultExecutionOrder(400)]
public class Alight : MonoBehaviour
{
    class One { public Transform root, hips, head; public int level; public float fed, power, own, puff, floor; }
    static readonly List<One> all = new(); static Alight one;
    const float Waits = .3f, Comes = 5, Goes = 6;          // seconds without a call until it goes out; shares a second it comes and goes

    // In heights of the figure, x to the right of the screen from the middle of the body. The licks round the feet: where, and how high at level 1.
    static readonly float[] lickAt = { -.26f, -.18f, -.06f, .06f, .16f, .26f }, lickHigh = { .21f, .14f, .10f, .11f, .15f, .22f };
    // The tongues behind: root, tip, height of the tip over the floor at level 3 and at level 5, half their width, root over the floor.
    static readonly float[] backAt = { -.17f, .20f, -.08f, .14f, .01f }, tipAt = { -.36f, .35f, -.24f, .28f, -.01f }, tipLow = { .43f, .48f, .48f, .34f, .34f }, tipHigh = { .55f, .61f, .61f, .44f, .44f }, backWide = { .095f, .100f, .072f, .068f, .108f }, backFoot = { .06f, .06f, .10f, .10f, .06f };

    /// <summary>For the checks: bodies that burn now.</summary>
    public static int Live => all.Count;

    /// <summary>Called again and again as long as this body burns. level: of the burn, 0 stacks alone. False: the body has no bones, or the drawn fire is missing; show the old fire.</summary>
    public static bool Feed(Transform body, int level)
    {
        if (!Pyre.Wake()) return false;
        if (!one) one = new GameObject("Alight").AddComponent<Alight>();
        One b = null; foreach (var x in all) if (x.root == body) { b = x; break; }
        if (b == null)
        {
            var a = body.GetComponent<Animator>(); if (!a) return false;
            b = new One { root = body, hips = a.GetBoneTransform(HumanBodyBones.Hips), head = a.GetBoneTransform(HumanBodyBones.Head), own = Random.Range(0, 50f) };
            if (!b.hips || !b.head) return false;
            all.Add(b);
        }
        b.level = level; b.fed = Time.time; return true;
    }

    void Awake() => all.Clear();
    void OnDestroy() { if (one == this) { one = null; all.Clear(); } }
    void LateUpdate() => Step(Time.deltaTime);

    /// <summary>Stamps all of them for this picture.</summary>
    public static void Step(float dt)
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var b = all[i]; bool fed = b.root && b.hips && Time.time - b.fed < Waits; b.power = Mathf.MoveTowards(b.power, fed ? 1 : 0, dt * (fed ? Comes : Goes));
            if (!b.root || !b.hips || !b.head || !fed && b.power <= 0) { all.RemoveAt(i); continue; }
            Lay(b, dt);
        }
    }

    static float R(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }

    static void Lay(One b, float dt)
    {
        var right = FollowCam.View * Vector3.right; var up = FollowCam.View * Vector3.up; float size = b.root.lossyScale.y;
        var floor = new Vector3(b.hips.position.x, b.root.position.y + Crater.Shift(b.root.position).y, b.hips.position.z);
        // The height of the figure as it is seen, from the floor to the top of its head. It is taken slowly: a flinch does not shake the fire.
        float seen = Mathf.Max(.3f, Vector3.Dot(b.head.position + Vector3.up * (.17f * size) - floor, up)); b.floor = b.floor <= 0 ? seen : Mathf.Lerp(b.floor, seen, 1 - Mathf.Exp(-4 * dt)); float H = b.floor;
        Vector3 At(float x, float y) => floor + right * (x * H) + up * (y * H);
        float step = Mathf.Floor(Time.time * 10) / 10, power = b.power, grown = .45f + .55f * power, more = 1 + .33f * Mathf.Clamp01((b.level - 1) / 5f);          // drawn on steps, like the figures
        float Live(float k, float much) => 1 + much * Mathf.Sin(step * 9 + k * 2.3f + b.own);
        float Sway(float k) => .022f * Mathf.Sin(step * 6 + k * 4.1f + b.own * 3);

        if (b.level >= 3)          // the tall ones behind the body
            for (int i = 0; i < 5; i++)
            {
                float tall = b.level >= 5 ? tipHigh[i] : tipLow[i] * (b.level >= 4 ? 1.06f : 1), foot = backFoot[i];
                var root = At(backAt[i], foot); var tip = At(tipAt[i] + Sway(i), foot + (tall - foot) * grown * Live(i, .09f));
                Pyre.Lick(root, tip, 1.25f * backWide[i] * H * power, b.own + i * 3.7f, .30f * size, power, .80f + .05f * i);
            }

        // Round the feet, in front of them.
        if (b.level <= 0) for (int i = 0; i < 2; i++) { float x = i == 0 ? -.13f : .13f, high = .09f * grown * Live(i, .14f); Pyre.Lick(At(x, .035f), At(x + Sway(i), .035f + high), .040f * H * power, b.own + i * 5.3f, -.30f * size, power); }
        else
            for (int i = 0; i < 6; i++)
            {
                float high = lickHigh[i] * more * grown * Live(i + 7, .14f);
                Pyre.Lick(At(lickAt[i], .022f), At(lickAt[i] + (i % 2 == 0 ? -.16f : .16f) * high + Sway(i + 7), .032f + high * 1.1f), 1.25f * (.043f + .015f * (i is 0 or 5 ? 1 : 0)) * H * power, b.own * 2 + i * 2.9f, -.30f * size, power, .9f + .04f * i);
            }

        if (b.level >= 5)          // one tongue climbs a leg
            Pyre.Lick(At(.07f, .08f), At(.13f + Sway(20), .09f + .32f * grown * Live(20, .09f)), .070f * H * power, b.own + 17, -.20f * size, power * .9f);

        // Embers: as many as the level, rising from the hips beside the body.
        for (int i = 0; i < Mathf.Clamp(b.level, 1, 6); i++)
        {
            float go = Time.time * (.8f + .07f * i) + b.own + i * .41f, f = go - Mathf.Floor(go), pick = R(Mathf.Floor(go) % 89 + i * 11 + b.own);
            float x = (i % 2 == 0 ? -1 : 1) * (.16f + .16f * pick), y = .24f + .34f * f + .08f * pick, s = .085f * H * (1 - .5f * f) * power;
            var at = At(x + .03f * Mathf.Sin(f * 7 + i), y); Pyre.Spark(at - up * (.4f * s), at + up * (.4f * s), .22f * s, -.30f * size);
        }

        // A soft light behind the body, stronger with the level, and fine sparks that fly up from the flames.
        Pyre.Glow(At(0, .26f), (1.0f + .09f * b.level) * H, (.22f + .06f * b.level) * power, .45f * size);
        for (int i = 0; i < b.level; i++)
        {
            float go = Time.time * (1.5f + .13f * i) + b.own * 2 + i * .29f, f = go - Mathf.Floor(go), pick = R(Mathf.Floor(go) % 89 + i * 17 + b.own);
            var from = At((pick - .5f) * .62f, .14f + .46f * f); Pyre.Spark(from, from + up * (.075f * H * (1 - f)) + right * ((pick - .5f) * .03f * H), .0085f * H * power * (1 - .6f * f), -.30f * size);
        }

        // Smoke behind it all, more and larger with the level. Stacks alone do not smoke.
        if (b.level > 0 && b.power > .5f && (b.puff -= dt) <= 0)
        {
            b.puff = 1 / (1.6f + .35f * b.level);
            Pyre.Smoke(At(Random.Range(-.22f, .22f), Random.Range(.26f, .40f + .035f * b.level)), Vector3.up * (.55f * H) + right * Random.Range(-.08f, .08f), (.30f + .022f * b.level) * H, Random.Range(.9f, 1.3f), .45f * size);
        }
    }
}
