using UnityEngine;

/// <summary>The fire of her great punches (owner, 27 December 2026: "I want all fire vfx better"): the wide punch after a block, the wake of the giant fist and what bursts where a giant blow lands. Looks only.
/// All of it goes the way of the blow, in thin threads with dark between them, so that whoever is hit stays to be seen; it ends in stages, the bright lines first.
/// Nothing lives here: each call lays one picture of it in the one mesh of Threads. Wide punch: at most 195 points (two corners each), wake 121, spray 121.</summary>
public static class Thrust
{
    const int Arc = 25, Ray = 5, Long = 7, Way_ = 11;
    static readonly float[] wide = new float[64]; static readonly Vector3[] flat = new Vector3[Ray];

    static float R(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }
    static float Step(float from, float to, float x) => Mathf.SmoothStep(0, 1, (x - from) / (to - from));

    /// <summary>The wide punch. from: her place on the floor; dir: where she strikes, level; half: half the opening in degrees; front: metres the fire has come; come: 0 .. 1 while it starts; gone: 0 until the front is at its end, then 0 .. 1.</summary>
    public static void Fan(Vector3 from, Vector3 dir, float half, float front, float come, float gone, float own)
    {
        if (!Threads.Wake()) return;
        var near = FollowCam.Near; var up = Vector3.up; var side = Vector3.Cross(up, dir); float time = Time.time, open = half * Mathf.Deg2Rad;
        Vector3 Way(float share) => dir * Mathf.Cos(share * open) + side * Mathf.Sin(share * open);
        for (int i = 0; i < Ray; i++) flat[i] = up;

        // Dark red rays on the floor from her to the front: they give the direction.
        for (int i = 0; i < 11; i++)
        {
            float share = (i - 5) / 5f * .96f + (R(own + i) - .5f) * .08f; var way = Way(share); float near_ = .35f + .25f * R(own + i * 3), far = Mathf.Max(near_ + .1f, front - .34f - .25f * R(own + i * 13));
            for (int j = 0; j < Ray; j++) { float s = j / (Ray - 1f); Blaze.P[j] = from + way * Mathf.Lerp(near_, far, s) + up * .02f; wide[j] = Mathf.Sin(Mathf.PI * (.06f + .84f * s)) * (.35f + .65f * s); }
            Threads.Layer = 0; Threads.Lay(Ray, .15f * come, wide, up, 4, .24f + .13f * (i % 2) - .14f * gone, own + i * 5.3f, Step(.25f, 1, gone), .5f, .9f, 2.5f, flat);
        }

        // The front: one clean bright bow, a torn darker one behind it.
        for (int b = 0; b < 2; b++)
        {
            float r = Mathf.Max(.3f, front - (b == 0 ? .08f : .46f * come)), high = b == 0 ? .26f : .14f;
            for (int j = 0; j < Arc; j++) { float s = j / (Arc - 1f) * 2 - 1; Blaze.P[j] = from + Way(s) * r + up * (high * (1 - .6f * s * s) + .03f); wide[j] = Mathf.Sqrt(Mathf.Max(.02f, 1 - s * s * s * s)); }
            Threads.Layer = 3 - b * 2;
            if (b == 0) Threads.Lay(Arc, .055f * come * (1 - .4f * gone), wide, near, 1, .93f - .45f * gone, own + 40, Step(0, .6f, gone), 0, .12f, 3);
            else Threads.Lay(Arc, .15f * come, wide, near, 5, .56f - .25f * gone, own + 47, Step(.15f, .8f, gone), .7f, .95f, 2);
        }

        // Tongues on the front, leaning the way of the blow, with dark between them.
        for (int i = 0; i < 11; i++)
        {
            float share = (i - 5) / 5.3f + (R(own + i * 7) - .5f) * .06f, phase = i * 2.1f + own, high = (.62f - .22f * share * share) * come * (1 - .55f * gone) * (1 + .18f * Mathf.Sin(time * 19 + phase)) * (.8f + .4f * R(own + i * 11));
            var way = Way(share); var across = Vector3.Cross(up, way); var root = from + way * Mathf.Max(.25f, front - .30f) + up * .04f;
            for (int j = 0; j < Long; j++)
            {
                float s = j / (Long - 1f); Blaze.P[j] = root + way * (high * .75f * s * s) + up * (high * s) + across * (high * .22f * s * Mathf.Sin(s * 5 - time * 13 + phase));
                wide[j] = Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * (.14f + .86f * s))), .8f) * (1 - .5f * s) + .03f;
            }
            Threads.Layer = 2; Threads.Lay(Long, .21f * come * (1 - .3f * gone), wide, near, 4, (i % 2 == 0 ? .78f : .56f) - .36f * gone, own + i * 9.7f, Step(.08f + .2f * Mathf.Abs(share), .9f, gone), .65f, .7f, 1.4f);
        }
        Threads.Layer = 0;
    }

    /// <summary>Behind the giant fist: threads torn off its edges, streaming back. at: the fist; big: its size; tail: metres; t: seconds since it left; gone: 0 .. 1.</summary>
    public static void Wake(Vector3 at, Vector3 dir, float big, float tail, float t, float gone, float own)
    {
        if (!Threads.Wake()) return;
        var near = FollowCam.Near; Vector3 u = Vector3.Cross(dir, near).normalized, w = Vector3.Cross(dir, u);
        for (int i = 0; i < 11; i++)
        {
            float r = i * .571f + own, round = (.46f + .12f * Mathf.Sin(i * 2.4f)) * big, long_ = tail * (.6f + .5f * R(own + i)); var rim = u * Mathf.Cos(r) + w * Mathf.Sin(r);
            for (int k = 0; k < Way_; k++)
            {
                float s = k / (Way_ - 1f); Blaze.P[k] = at + dir * (.30f * big) + rim * (round * (1 - .7f * s) * (1 + .22f * Mathf.Sin(s * 9 - t * 40 + i))) - dir * (long_ * s);
                wide[k] = Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * (.1f + .9f * s))), .8f) * (1 - .5f * s) + .04f;
            }
            Threads.Layer = i % 3 == 0 ? 2 : 1; Threads.Lay(Way_, .13f * big, wide, near, 4, i % 3 == 0 ? .86f : i % 3 == 1 ? .56f : .32f, own + i * 4, gone, .55f, .92f, 3.5f);
        }
        Threads.Layer = 0;
    }

    /// <summary>Where a giant blow lands: streaks fly on the way of the blow, two clean bows open across it, sparks run ahead. u: 0 .. 1 of its life.</summary>
    public static void Spray(Vector3 at, Vector3 dir, float size, float u, float own)
    {
        if (u >= 1 || !Threads.Wake()) return;
        var near = FollowCam.Near; var up = Vector3.up; var side = Vector3.Cross(up, dir).normalized; var across = Vector3.Cross(near, dir).normalized; if (across.y < 0) across = -across; float go = 1 - (1 - u) * (1 - u) * (1 - u);
        Vector3 Way(int i, float spread) { float yaw = (R(own + i * 3.1f) * .4f + ((i * .618f + own) % 1) * .6f - .5f) * spread, pitch = -.15f + .9f * ((i * .381f + own * .7f) % 1); return (dir * Mathf.Cos(yaw) + side * Mathf.Sin(yaw)) * Mathf.Cos(pitch) + up * Mathf.Sin(pitch); }

        for (int i = 0; i < 13; i++)
        {
            var way = Way(i, 2.2f); float length = size * (.55f + .55f * R(own + i * 5)), head = .14f * size + length * go, tail = .10f * size + length * Step(.1f, 1, u) * .8f;
            for (int j = 0; j < Ray; j++) { float s = j / (Ray - 1f), r = Mathf.Lerp(tail, head, s); Blaze.P[j] = at + way * r + across * (.06f * size * Mathf.Sin(r * 7 + i)) - up * (.25f * size * u * u * s); wide[j] = Mathf.Sin(Mathf.PI * (.08f + .84f * s)) * (.4f + .6f * s); }
            bool main = i % 3 == 0; Threads.Layer = main ? 2 : 1; Threads.Lay(Ray, (main ? .15f : .10f) * size * (1 - .4f * u), wide, near, 3, (main ? .93f : i % 3 == 1 ? .68f : .44f) - .42f * u, own + i * 6.7f, Step(main ? .3f : .45f, 1, u), .4f, .7f, 2);
        }
        for (int b = 0; b < 2; b++)
        {
            float round = size * (.20f + .48f * go) * (b == 0 ? 1 : .66f); var mid = at + dir * (size * (.14f + (b == 0 ? .52f : .24f) * go));
            for (int j = 0; j < Way_; j++) { float a = (j / (Way_ - 1f) - .5f) * 2.7f; Blaze.P[j] = mid + across * (Mathf.Sin(a) * round) + dir * ((Mathf.Cos(a) - 1) * round * .7f); wide[j] = Mathf.Pow(Mathf.Max(0, Mathf.Cos(a * 1.1f)), .7f) + .03f; }
            Threads.Layer = 3; Threads.Lay(Way_, .055f * size * (1 - .6f * u), wide, near, 1, (b == 0 ? .90f : .62f) - .4f * u, own + 30 + b, Step(.15f, .7f, u), 0, .15f, 0);
        }
        for (int i = 0; i < 9; i++)
        {
            float f = u * (1.05f + .3f * R(own + i * 9)); if (f >= 1) continue; var way = Way(i + 13, 2.6f); var p = at + way * (size * (.25f + 1.25f * (1 - (1 - f) * (1 - f)))) - up * (.35f * size * f * f);
            Threads.Layer = 4; Threads.Spark(p, p + way * (.13f * size * (1 - .6f * f)), .030f * size, .88f - .45f * f, f * f, near);
        }
        Threads.Layer = 0;
    }
}
