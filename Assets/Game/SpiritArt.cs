using System.Collections.Generic;
using UnityEngine;

/// <summary>The skills of Evamor in the stuff of her weapons: white water for Eva, black smoke for Mor, both where both act. One large shape for each skill, small things only around it. Laid into the one mesh of Spirits.cs, painted by Spirit.shader. Looks only; the rules are in HeroTwins.cs.
/// Everything here has an age and ends by itself, by the clock of the game.</summary>
public static partial class SpiritArt
{
    enum Act { Coil, Share, Drink, Slip, Haste, Turn, Mark, Herald, Parry, Weak, Doom, Volley, Veil, Claw, Vanish, Rip, Soar, Descend, Bash, Cone, Ray, Rain, Heaven, Great, Howl, Spear }
    class One { public readonly int lamp = Glows.New(1); public Act act; public float age, life, own, size, wide; public bool white, black, broke; public Transform who, other; public Vector3 at, from; }
    static readonly List<One> all = new(); static readonly Vector3[] way = new Vector3[64]; static float seed, clock; static Vector3 near; const int Most = 40;

    public static int Live => all.Count; public static void Clear() { all.Clear(); held.Clear(); SpiritShow.Clear(); }
    static One Begin(Act act, float life, Transform who = null, Vector3 at = default) { if (all.Count >= Most) all.RemoveAt(0); var w = new One { act = act, life = life, who = who, at = at, size = 1, age = -wait, own = seed = (seed + 7.31f) % 50 }; all.Add(w); return w; }

    // ---- what the skills ask for

    /// <summary>A stream winds up around somebody: white for defense, black for attack.</summary>
    public static void Coil(Transform who, bool white, bool black, float seconds, float size = 1) { var w = Begin(Act.Coil, seconds, who); w.white = white; w.black = black; w.size = size; }

    // ---- shapes

    static float Out(float x) { x = 1 - Mathf.Clamp01(x); return 1 - x * x * x; } static float S(float a, float b, float x) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, x));
    static float Any(float a, float b) { float x = Mathf.Sin(a * 12.9898f + b * 78.233f) * 43758.547f; return x - Mathf.Floor(x); }

    /// <summary>A stream along the first n places of way, from its thin end to its head. thin: 1 the head runs out thin too.</summary>
    static void Stream(int n, float wide, bool dark, float gone, float own, float thin = 0)
    {
        if (gone >= 1 || !Spirits.Fits(n * 2)) return; float far = 0; for (int k = 1; k < n; k++) far += (way[k] - way[k - 1]).magnitude; if (far < .02f) return; var side = Vector3.right; float so = 0, more = far / wide;
        for (int k = 0; k < n; k++) { if (k > 0) so += (way[k] - way[k - 1]).magnitude; var s = Spirits.Across(way[Mathf.Min(k + 1, n - 1)] - way[Mathf.Max(k - 1, 0)], near, side); if (k > 0 && Vector3.Dot(s, side) < 0) s = -s; side = s; Spirits.Pair(way[k] - s * wide, way[k] + s * wide, so / far, dark ? Spirits.Kind.Smoke : Spirits.Kind.Water, clock, gone, own, more, thin, k > 0); }
    }
    /// <summary>A closed ring of water or smoke. thick: 0 .. 1, thicker all round.</summary>
    static void Hoop(Vector3 mid, Vector3 n, float far, float wide, bool dark, float gone, float own, float thick = 0)
    {
        const int Long = 36; if (gone >= 1 || !Spirits.Fits(Long * 2 + 2)) return; var u = Vector3.ProjectOnPlane(Mathf.Abs(n.y) > .9f ? Vector3.right : Vector3.up, n).normalized; var v = Vector3.Cross(n, u);
        for (int k = 0; k <= Long; k++) { float x = k / (float)Long, a = x * Mathf.PI * 2; Vector3 r = u * Mathf.Cos(a) + v * Mathf.Sin(a), g = v * Mathf.Cos(a) - u * Mathf.Sin(a), s = Spirits.Across(g, near, r); if (Vector3.Dot(s, r) < 0) s = -s; s = (s * .7f + r * .3f).normalized; var at = mid + r * far; Spirits.Pair(at - s * wide, at + s * wide, x, dark ? Spirits.Kind.Hoop : Spirits.Kind.Ring, clock, gone, own, far * 6.2832f / wide, thick, k > 0); }
    }
    /// <summary>A wave that runs out in a circle: it stands on the floor, leans outwards and is turned to the camera, so that its near side does not shrink to a line.</summary>
    static void Wave(Vector3 foot, float far, float high, float gone, float own)
    {
        const int Long = 48; if (gone >= 1 || !Spirits.Fits(Long * 2 + 2)) return; foot.y += .02f;
        for (int k = 0; k <= Long; k++) { float x = k / (float)Long, a = x * Mathf.PI * 2; var r = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var up = Vector3.up * .95f + r * .40f; up = (up - near * (Vector3.Dot(up, near) * .85f)).normalized * (high * 1.15f); Spirits.Pair(foot + r * far, foot + r * far + up, x, Spirits.Kind.Wave, clock, gone, own, far * 6.2832f / high, 0, k > 0); }
    }
    /// <summary>Tongues of smoke or water that leave a place on all sides, curl and come apart. t: 0 .. 1; flat: along the floor, else towards the camera's sides.</summary>
    static void Tongues(Vector3 mid, int n, float far, float wide, bool dark, bool flat, float t, float own)
    {
        const int Long = 12; var u = flat ? Vector3.right : Spirits.Across(Vector3.up, near, Vector3.right); var v = flat ? Vector3.forward : Vector3.Cross(u, near).normalized; if (!flat && v.y < 0) v = -v; float gone = S(.40f, 1, t);
        for (int i = 0; i < n; i++)
        {
            float l = .7f + .5f * Any(i, own), head = Out(t * 1.7f), tail = S(.22f, 1.05f, t) * .85f, a0 = own + (i + .6f * Any(own, i)) * Mathf.PI * 2 / n, turn = (Any(i + 9, own) < .5f ? -1 : 1) * (1.1f + .8f * Any(i + 4, own));
            for (int k = 0; k < Long; k++) { float x = Mathf.Lerp(tail, head, k / (Long - 1f)), a = a0 + turn * x * x, r = far * l * x; way[k] = mid + u * (Mathf.Cos(a) * r) + v * (Mathf.Sin(a) * r) + Vector3.up * ((flat ? .10f : .25f * far * t) * x); }
            Stream(Long, wide * (.8f + .4f * Any(own, i + 2)), dark, gone, own + i * 3, 1);
        }
    }
    /// <summary>One square turned to the camera.</summary>
    static void Tile(Vector3 at, float half, Spirits.Kind kind, float gone, float own, float more = 0, float extra = 0) { if (gone >= 1 || half <= 0 || !Spirits.Fits(4)) return; var u = Spirits.Across(Vector3.up, near, Vector3.right) * half; var v = Vector3.Cross(u, near).normalized * half; Spirits.Pair(at - u - v, at - u + v, -1, kind, clock, gone, own, more, extra, false); Spirits.Pair(at + u - v, at + u + v, 1, kind, clock, gone, own, more, extra, true); }
    /// <summary>What flies about. 0 snow, 1 a drop of water, 2 an ember, 3 blood.</summary>
    static void Fleck(Vector3 at, float half, int what, float gone, float own) => Tile(at, half, Spirits.Kind.Fleck, gone, own, what);
    /// <summary>So many of them fly out of one place and fall. t: seconds since.</summary>
    static void Flies(Vector3 from, int n, int what, float fast, float up, float t, float life, float own, float size)
    {
        for (int i = 0; i < n; i++) { float l = life * (.55f + .45f * Any(own, i + .3f)), a = (i + Any(own, i)) / n * Mathf.PI * 2, f = fast * (.45f + .55f * Any(i, own)); if (t < 0 || t >= l) continue; var at = from + new Vector3(Mathf.Cos(a) * f * t, (up * (.5f + .5f * Any(i, own + 3)) - (what == 2 ? .4f : 3.2f) * t) * t, Mathf.Sin(a) * f * t); if (at.y < .02f) continue; Fleck(at, size * (.5f + .5f * Any(own + 5, i)) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / l * .9f + .1f)), what, 0, own + i); }
    }

    // ---- every picture

    /// <summary>Lays all of them for this picture and lets them grow older.</summary>
    public static void Lay(float now, float dt, Vector3 to)
    {
        clock = now; near = to;
        for (int i = 0; i < all.Count; i++)
        {
            var w = all[i]; if (w.age < 0) { w.age += dt; continue; } switch (w.act) { case Act.Coil: Coils(w); break; default: More(w); break; }
            Lamp(w); w.age += dt;
        }
        for (int i = all.Count - 1; i >= 0; i--) if (all[i].age >= all[i].life) all.RemoveAt(i);
    }

    /// <summary>The clear water throws a pale light on whoever stands beside it; the smoke throws none, only its embers a little.</summary>
    static void Lamp(One w)
    {
        // from: when it begins, in seconds; what falls lights the ground when it lands. Smoke gives only the glow of its embers.
        var (reach, power, pale, from) = w.act switch
        {
            Act.Coil => (1.1f, .35f, w.white, 0f), Act.Turn => (1.7f, .8f, w.white, .1f), Act.Great => (1.9f * w.size, .75f, w.white, 0), Act.Doom => (1.2f, .25f, false, 0), Act.Herald => (w.wide * .7f, .35f, false, w.size),
            Act.Volley => (w.wide * .7f, .35f, false, w.size), Act.Veil => (w.wide * .7f, .18f, false, 0), Act.Rip => (1.1f, .35f, false, 0), Act.Vanish => (1.1f, .30f, false, 0), Act.Howl => (w.wide * .6f, .5f, false, 0),
            Act.Soar => (1.8f, .8f, true, 0), Act.Descend => (w.wide * .8f, 1.1f, true, w.size * .6f), Act.Spear => (w.wide * .9f, 1.2f, true, w.size * .7f), Act.Rain => (w.wide * .8f, .6f, true, w.size), Act.Heaven => (1.3f, .45f, true, 0),
            Act.Parry or Act.Bash => (1.1f, .5f, true, 0), Act.Cone => (w.wide * .7f, .5f, true, 0), Act.Ray => (1.6f, .6f, true, w.size * .5f), _ => (0, 0f, false, 0f)
        };
        if (power > 0 && w.age > from) Glows.Put(w.lamp, w.at + Vector3.up * .55f, reach, pale ? new Color(.90f, .95f, 1) : new Color(1, .34f, .10f), power * S(0, .16f, w.age - from) * S(0, .4f, w.life - w.age));
    }

    static void Coils(One w)
    {
        if (w.who) w.at = Fighter.Spot_(w.who); float t = w.age / w.life, head = Out(t * 1.35f), tail = S(.30f, 1, t); const int Long = 28;
        for (int side = 0; side < 2; side++)
        {
            if (!(side == 0 ? w.white : w.black)) continue;
            for (int k = 0; k < Long; k++) { float s = Mathf.Lerp(tail, head, k / (Long - 1f)), a = w.own + side * Mathf.PI + s * 10.5f + t * 1.6f, r = w.size * (.60f - .24f * s); way[k] = w.at + new Vector3(Mathf.Cos(a) * r, .06f + 1.55f * w.size * s, Mathf.Sin(a) * r); }
            Stream(Long, .155f * w.size, side == 1, S(.72f, 1, t), w.own + side * 3);
        }
        Flies(w.at + Vector3.up * .5f, 7, w.white ? 1 : 2, .8f, 2.4f, w.age - .12f, .7f, w.own, .05f); if (w.white && w.black) Flies(w.at + Vector3.up * .6f, 5, 2, .9f, 1.6f, w.age - .2f, .7f, w.own + 9, .045f);
    }

}
