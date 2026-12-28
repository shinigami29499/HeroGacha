using System.Collections.Generic;
using UnityEngine;

/// <summary>Before Lin's kick fire gathers in threads that wind round the shin and foot (owner, 27 December 2026: "I want all fire vfx better"), and round the forearm before her wide punch. Small at first, more the higher the limb is and the nearer the hit, drawn along by it; the limb stays seen between the threads.
/// At the hit it lets go and burns away while the arc (Swing.cs) comes, so the fire never breaks off. Looks only; made of threads (Threads.cs). It takes the place of the ball of Fx.Charge for her.
/// At most 93 points (two corners each) for one limb, 186 corners; the ball had six strips of 11 points with three corners, 198.</summary>
[DefaultExecutionOrder(400)]
public class Wind : MonoBehaviour
{
    const int Long = 17, Past = 8; const float Gone = .14f;          // Past: places of the foot that are remembered; Gone: seconds it burns away after the hit
    class One { public Fighter f; public Transform limb, joint; public float age, long_, let = -1, thin, own, size; public readonly Vector3[] way = new Vector3[Past]; public int seen; }
    static readonly List<One> all = new(); static Wind one;
    static readonly float[] wide = new float[Long], warm = new float[Long];
    /// <summary>For the checks: limbs round which fire winds now.</summary>
    public static int Live => all.Count;

    /// <summary>A strong blow gathers. True: its fire is drawn here (or she has none); false: it is not one of these, gather as before.</summary>
    public static bool Takes(Fighter f, in Fighter.Strike s, Transform limb)
    {
        if (f is not Hero { job: Job.Warrior } h || !s.basic && s.pose != "coverfist") return false;          // her skills keep their own fire
        if (h.Flare <= .02f || !limb || !limb.parent) return true;          // bare hands: no stacks, no fire
        if (!one) one = new GameObject("Wind").AddComponent<Wind>();
        Begin(f, limb, s.windup, s.basic ? 1 : .7f, h.Flare); return true;
    }

    /// <summary>seconds: until the hit; size: 1 the kick; fire: 0..1 (Hero.Flare).</summary>
    public static void Begin(Fighter f, Transform limb, float seconds, float size, float fire) =>
        all.Add(new One { f = f, limb = limb, joint = limb.parent, long_ = Mathf.Max(.1f, seconds), size = size, thin = Mathf.Lerp(.45f, 1, Mathf.Sqrt(fire)), own = Random.Range(0, 50f) });

    /// <summary>The blow of this one has landed: the threads let go.</summary>
    public static void Release(Fighter f) { foreach (var w in all) if (w.f == f && w.let < 0) w.let = w.age; }

    void Awake() => all.Clear();
    void OnDestroy() { if (one == this) { one = null; all.Clear(); } }
    void LateUpdate() => Step(Time.deltaTime);

    /// <summary>Lays all of them for this picture and lets them grow older.</summary>
    public static void Step(float dt)
    {
        if (all.Count == 0 || !Threads.Wake()) return;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var w = all[i]; w.age += dt; if (w.let < 0 && (!w.f || !w.f.Busy_ || w.f.Stunned || w.age > w.long_ * 1.6f)) w.let = w.age;          // broken off: it lets go as well
            if (!w.limb || w.let >= 0 && w.age - w.let >= Gone) { all.RemoveAt(i); continue; }
            Lay(w, dt);
        }
        Threads.Layer = 0;
    }

    static float R(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }
    static float Hump(float s, float early, float flat) => Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.Pow(Mathf.Clamp01(s), early) * Mathf.PI)), flat);

    static void Lay(One w, float dt)
    {
        Vector3 foot = w.limb.position, knee = w.joint.position; var shin = foot - knee; float length = shin.magnitude; if (length < .01f) return; shin /= length;
        if (dt > 0 || w.seen == 0) { for (int j = Past - 1; j > 0; j--) w.way[j] = w.way[j - 1]; w.way[0] = foot; if (w.seen < Past) w.seen++; }
        // k: 0 it begins .. 1 full: by the time that has passed and by how high the limb has been lifted above the floor.
        float time = Mathf.Clamp01(w.age / w.long_), lift = Mathf.InverseLerp(.04f, .34f, foot.y - w.f.Drawn.y), k = Mathf.SmoothStep(0, 1, time * 1.15f) * Mathf.Lerp(.45f, 1, lift);
        float gone = w.let < 0 ? 0 : (w.age - w.let) / Gone, size = w.size * w.thin; var near = FollowCam.Near;
        var from = foot - shin * (length * Mathf.Lerp(.25f, 1.02f, k)); var to = foot + shin * (.09f * w.size);
        var u = Vector3.Cross(shin, Mathf.Abs(shin.y) < .9f ? Vector3.up : Vector3.right).normalized; var v = Vector3.Cross(shin, u);
        float round = w.age * 14 + w.own;

        // A winding thread. a0: where round the limb it begins; turns: how often it goes round; r0, r1: how far it stands off at knee and foot.
        void Coil(int layer, int n, float a0, float turns, float r0, float r1, float broad, float many, float heat, float fade, float torn, float rough, float seed)
        {
            for (int i = 0; i < n; i++)
            {
                float s = i / (n - 1f), a = a0 + round + turns * s * Mathf.PI * 2, r = Mathf.Lerp(r0, r1, s) * w.size * (1 + .5f * gone); var out_ = u * Mathf.Cos(a) + v * Mathf.Sin(a);
                Blaze.P[n - 1 - i] = Vector3.Lerp(from, to, s) + out_ * r; warm[n - 1 - i] = .20f * Vector3.Dot(out_, near) - .04f; wide[n - 1 - i] = Hump(s, 1.3f, .65f) + .05f;          // the head at the foot
            }
            Threads.Layer = layer; Threads.Lay(n, broad * size, wide, near, many, heat, w.own + seed, fade, torn, rough, 2.4f, null, warm);
        }
        float heat = .56f + .24f * k;
        for (int i = 0; i < 3; i++) Coil(1, Long, i * 2.094f, .70f + .14f * i, .085f, .115f - .012f * i, (.040f + .018f * k) - .006f * i, 3, heat - .07f * i, gone * .9f, .45f, .9f, i * 7.3f);
        Coil(3, Long, 1.3f, 1.05f, .10f, .135f, .016f, 1, .90f, Mathf.Max(gone * 1.3f, 1 - k * 1.6f), 0, 0, 23);

        // Drawn along: two thin threads along the way the foot has just come.
        float run = 0; int count = 1; for (int i = 1; i < w.seen; i++) { run += (w.way[i] - w.way[i - 1]).magnitude; count++; if (run > .28f * w.size) break; }
        if (count > 1 && run > .05f)
            for (int side = -1; side < 2; side += 2)
            {
                for (int i = 0; i < count; i++) { float s = i / (count - 1f); var go = w.way[Mathf.Max(0, i - 1)] - w.way[Mathf.Min(count - 1, i + 1)]; var off = Vector3.Cross(go, near).normalized; Blaze.P[i] = w.way[i] + off * (side * (.035f + .035f * s) * w.size) + Vector3.up * (.04f * s * s); wide[i] = Hump(s * .9f + .05f, .7f, .7f) * (1 - .6f * s) + .04f; }
                Threads.Layer = 0; Threads.Lay(count, .045f * size, wide, near, 2, .50f + .12f * k, w.own + 31 + side, Mathf.Max(gone, .2f * (1 - k)), .7f, 1, 3);
            }

        // Sparks that the threads throw off.
        for (int i = 0; i < 3; i++)
        {
            float go = w.age * (2.2f + .3f * i) + R(w.own + i), turn = Mathf.Floor(go), f = go - turn, n = w.own + i * 3.9f + turn * 11.3f; if (k < .35f) break;
            var out_ = u * Mathf.Cos(R(n) * 6.283f) + v * Mathf.Sin(R(n) * 6.283f); var at = foot - shin * (length * .5f * R(n + 1)) + out_ * (.10f * w.size); var way = out_ * .6f + Vector3.up * .5f - shin * .2f;
            Threads.Layer = 4; Threads.Spark(at + way * (.20f * Mathf.Max(0, f - .25f)), at + way * (.20f * f), .022f * size, .92f, Mathf.Max(gone, 1 - Mathf.Sin(f * Mathf.PI) * 1.5f), near);
        }
    }
}
