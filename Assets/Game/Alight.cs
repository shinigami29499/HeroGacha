using System.Collections.Generic;
using UnityEngine;

/// <summary>The burn on a body (owner, 27 December 2026: "I want all fire vfx better"): thin tongues of threads that lick up from thighs, shins, arms and shoulders, a thread or two that winds up round the body, and small sparks. Looks only.
/// On more places and taller with the level of the burn, up to six; stacks alone only smoulder. It stands on the outline of the body and leaves the face free. All burning bodies lie in the one mesh of Threads, laid anew in every picture from the clock of the game alone, so a paused picture stands still.
/// At most 104 points (two corners each) for one body, 208 corners and no draw of its own. The drops of fire before (Fx.Ablaze) were 3 to 7 at a time, each 495 corners and a draw.</summary>
[DefaultExecutionOrder(400)]
public class Alight : MonoBehaviour
{
    class One { public Transform root, hips, head; public readonly Transform[] from = new Transform[Places], to = new Transform[Places]; public int level; public float fed, power, own; }
    static readonly List<One> all = new(); static Alight one;
    const int Places = 6, Long = 7, Short = 5, Winds = 10;
    const float Waits = .3f, Comes = 6, Goes = 8;          // seconds without a call until it goes out; shares a second it comes and goes

    // The places, in the order in which they catch fire: thigh, shin, hip, forearm, one shoulder, the other. part: how far from the first bone to the second; round: how thick the body is there, metres.
    static readonly HumanBodyBones[] first = { HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightUpperArm, HumanBodyBones.LeftUpperArm };
    static readonly HumanBodyBones[] second = { HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftHand, HumanBodyBones.RightLowerArm, HumanBodyBones.LeftLowerArm };
    static readonly float[] part = { .45f, .35f, .12f, .35f, .10f, .10f }, round = { .085f, .065f, .11f, .05f, .075f, .075f }, side = { -1, 1, 1, -1, 1, -1 };
    static readonly float[] wide = new float[Winds];

    /// <summary>For the checks: bodies that burn now.</summary>
    public static int Live => all.Count;

    /// <summary>Called again and again as long as this body burns. level: of the burn, 0 stacks alone. False: the body has no bones, or threads cannot be drawn; show the old fire.</summary>
    public static bool Feed(Transform body, int level)
    {
        if (!Threads.Wake()) return false;
        if (!one) one = new GameObject("Alight").AddComponent<Alight>();
        One b = null; foreach (var x in all) if (x.root == body) { b = x; break; }
        if (b == null)
        {
            var a = body.GetComponent<Animator>(); if (!a) return false;
            b = new One { root = body, hips = a.GetBoneTransform(HumanBodyBones.Hips), head = a.GetBoneTransform(HumanBodyBones.Head), own = Random.Range(0, 50f) };
            for (int i = 0; i < Places; i++) { b.from[i] = a.GetBoneTransform(first[i]); b.to[i] = a.GetBoneTransform(second[i]); }
            if (!b.hips) return false;
            all.Add(b);
        }
        b.level = level; b.fed = Time.time; return true;
    }

    void Awake() => all.Clear();
    void OnDestroy() { if (one == this) { one = null; all.Clear(); } }
    void LateUpdate() => Step(Time.deltaTime);

    /// <summary>Lays all of them for this picture.</summary>
    public static void Step(float dt)
    {
        if (all.Count == 0 || !Threads.Wake()) return;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var b = all[i]; bool fed = b.root && b.hips && Time.time - b.fed < Waits; b.power = Mathf.MoveTowards(b.power, fed ? 1 : 0, dt * (fed ? Comes : Goes));
            if (!b.root || !b.hips || !fed && b.power <= 0) { all.RemoveAt(i); continue; }
            Lay(b);
        }
        Threads.Layer = 0;
    }

    static float R(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }

    static void Lay(One b)
    {
        var near = FollowCam.Near; var across = Vector3.Cross(Vector3.up, near).normalized;
        float time = Time.time, size = b.root.lossyScale.y, more = Mathf.Clamp01(b.level / 6f), power = b.power, gone = (1 - power) * .9f, grown = .5f + .5f * power;
        int places = b.level <= 0 ? 2 : b.level == 1 ? 4 : b.level < 4 ? 5 : 6;
        var middle = b.hips.position; var face = b.head ? b.head.position + Vector3.up * .08f * size : middle + Vector3.up * 9;

        for (int i = 0; i < places; i++)
        {
            if (!b.from[i] || !b.to[i]) continue;
            var bone = Vector3.Lerp(b.from[i].position, b.to[i].position, part[i]);
            // To the side of the outline that is away from the middle of the body, as we see it.
            float lies = Vector3.Dot(bone - middle, across), sign = Mathf.Abs(lies) > .06f * size ? Mathf.Sign(lies) : side[i]; var out_ = across * sign;
            var root = bone + out_ * (round[i] * size) + near * (round[i] * 1.3f * size);
            var lean = (Vector3.up + out_ * (i < 4 ? .22f : .75f)).normalized; var aside = Vector3.Cross(lean, near).normalized;
            float tall = ((b.level <= 0 ? .18f : .29f + .17f * more) * (i < 4 ? 1 : .8f)) * size * grown, fat = ((b.level <= 0 ? .070f : .090f) + .038f * more) * size * grown;
            tall = Mathf.Min(tall, Threads.Room(root, lean, face, .16f * size));          // never over the face
            if (tall < .03f) continue;
            // The tongue of this place and a smaller, redder one beside it, each in its own time.
            for (int k = 0; k < 2; k++)
            {
                float go = time * (2.1f + .23f * i + .5f * k) + b.own + i * .41f + k * .5f, f = go - Mathf.Floor(go), place = R(Mathf.Floor(go) % 89 + i * 7 + k * 3 + b.own) * 2 - 1, swell = Mathf.Min(1, .45f + f * 2.5f) * (1 - .28f * f * f), high = tall * swell * (k == 0 ? 1 : .65f);
                var p = root + aside * ((.035f * place + (k == 0 ? 0 : .045f * sign)) * size) + Vector3.up * (.06f * f * f * size);
                int n = k == 0 ? Long : Short;
                for (int j = 0; j < n; j++)
                {
                    float s = j / (n - 1f); Blaze.P[j] = p + lean * (high * s) + aside * (high * (.28f * place * s * s + .15f * s * Mathf.Sin(s * 5 - time * 10 + i * 2 + k + b.own)));
                    wide[j] = Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * (.14f + .86f * s))), .8f) * (1 - .55f * s) + .03f;
                }
                Threads.Layer = 2 - k; Threads.Lay(n, fat * swell * (k == 0 ? 1 : .75f), wide, near, 4, .64f + .20f * more - .08f * k - .30f * f, b.own + i * 9.1f + k * 3, Mathf.Max(gone, Mathf.SmoothStep(0, .7f, (f - .7f) / .3f)), .70f, .65f, .8f);
            }
        }

        // From level 2 a thin thread winds up round the body, from level 4 a second one. What goes round the back is hidden by it.
        int winds = b.level >= 4 ? 2 : b.level >= 2 ? 1 : 0;
        for (int i = 0; i < winds; i++)
        {
            float go = time * .9f + b.own + i * .5f, f = go - Mathf.Floor(go), swell = Mathf.Sin(Mathf.PI * f), from = R(Mathf.Floor(go) % 89 + i * 5 + b.own) * 6.283f;
            var foot = new Vector3(middle.x, middle.y + (-.42f + .34f * f + .10f * i) * size, middle.z);
            for (int j = 0; j < Winds; j++)
            {
                float s = j / (Winds - 1f), a = from + s * 2.0f + f * 2.2f, r = (.19f - .06f * s) * size;
                Blaze.P[j] = foot + new Vector3(Mathf.Cos(a) * r, s * .48f * size, Mathf.Sin(a) * r); wide[j] = Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * (.06f + .88f * s))), .7f);
            }
            Threads.Layer = 3; Threads.Lay(Winds, (.024f + .012f * more) * size * swell, wide, near, 1, .46f + .24f * swell, b.own + i * 13, gone, 0, .2f, 1.2f);
        }

        // Sparks: short lines that rise from the places that burn and are gone above the hips or shoulders.
        int sparks = b.level <= 0 ? 1 : Mathf.Min(4, 1 + (b.level + 1) / 2);
        for (int i = 0; i < sparks; i++)
        {
            float go = time * 1.3f + b.own + i * .37f, f = go - Mathf.Floor(go), pick = R(Mathf.Floor(go) % 89 + i * 11 + b.own); int at = (int)(pick * places) % places;
            if (!b.from[at] || !b.to[at]) continue;
            var start = Vector3.Lerp(b.from[at].position, b.to[at].position, part[at]) + across * ((pick * 2 - 1) * .16f * size) + near * (.14f * size);
            var p = start + Vector3.up * ((.08f + .46f * f) * size) + across * (.05f * size * Mathf.Sin(f * 5 + i));
            Threads.Layer = 4; Threads.Spark(p, p + Vector3.up * (.065f * (1 - .5f * f) * size), .028f * size * power, .80f - .42f * f, Mathf.Max(gone, f * f), near);
        }
    }
}
