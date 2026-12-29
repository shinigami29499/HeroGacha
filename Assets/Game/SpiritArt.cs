using System.Collections.Generic;
using UnityEngine;

/// <summary>The skills of Evamor in the stuff of her weapons: white water for Eva, black smoke for Mor, both where both act. One large shape for each skill, small things only around it. Laid into the one mesh of Spirits.cs, painted by Spirit.shader. Looks only; the rules are in HeroTwins.cs.
/// Everything here has an age and ends by itself, by the clock of the game.</summary>
public static class SpiritArt
{
    enum Act { Coil, Close, Nail, Break, Snow, Dare, Night, Left }
    class One { public readonly int lamp = Glows.New(1); public Act act; public float age, life, own, size, wide; public bool white, black, broke; public Transform who, other; public Vector3 at, from; }
    static readonly List<One> all = new(); static readonly Vector3[] way = new Vector3[64]; static float seed, clock; static Vector3 near; const int Most = 24;

    public static int Live => all.Count; public static void Clear() => all.Clear();
    static One Begin(Act act, float life, Transform who = null, Vector3 at = default) { if (all.Count >= Most) all.RemoveAt(0); var w = new One { act = act, life = life, who = who, at = at, size = 1, own = seed = (seed + 7.31f) % 50 }; all.Add(w); return w; }

    // ---- what the skills ask for

    /// <summary>A stream winds up around somebody: white for defense, black for attack.</summary>
    public static void Coil(Transform who, bool white, bool black, float seconds, float size = 1) { var w = Begin(Act.Coil, seconds, who); w.white = white; w.black = black; w.size = size; }
    /// <summary>Full Circle: both streams run around the two sisters, close the circle after Closes seconds and climb together.</summary>
    public static void Close(Transform eva, Transform mor) { var w = Begin(Act.Close, Closes + 1.25f, eva); w.other = mor; w.at = Middle(eva, mor); }
    public const float Closes = .55f;          // the wind-up of the call (Hero.Raise_)
    static Vector3 Middle(Transform a, Transform b) => a && b ? (Fighter.Spot_(a) + Fighter.Spot_(b)) * .5f : a ? Fighter.Spot_(a) : Fighter.Spot_(b);
    /// <summary>Numbered Days: an arrow flies to this enemy, stays in it and breaks after so many seconds.</summary>
    public static void Nail(Vector3 from, Transform foe, float seconds) { var w = Begin(Act.Nail, seconds, foe); w.from = from; }
    /// <summary>Black smoke bursts, with a few embers.</summary>
    public static void Break(Vector3 at, float size) => Begin(Act.Break, .75f, null, at).size = size;
    /// <summary>Last Snow: one arrow goes up from here, many come down there until the blow falls, and snow after them.</summary>
    public static void Snow(Vector3 from, Vector3 at, float wide, float falls) { var w = Begin(Act.Snow, falls + 1.6f, null, at); w.from = from; w.wide = wide; w.size = falls; }
    /// <summary>Come and Try: a low wave of water runs out so far, and two rings of it stay around her.</summary>
    public static void Dare(Transform who, float wide, float seconds) { var w = Begin(Act.Dare, seconds, who, Fighter.Spot_(who)); w.wide = wide; }
    /// <summary>Sheltering Night: a high wave of water runs out and throws down whoever it meets.</summary>
    public static void Night(Vector3 at, float wide) => Begin(Act.Night, .95f, null, at).wide = wide;
    /// <summary>The Other Half: one is left alone, and the push that frees her comes in her own colour.</summary>
    public static void Left(Transform who, bool white, float wide) { var w = Begin(Act.Left, .8f, null, Fighter.Spot_(who)); w.white = white; w.black = !white; w.wide = wide; Coil(who, true, true, 1.1f, 1.1f); }          // the strength of the one who has fallen comes to her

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
    /// <summary>What flies about. 0 snow, 1 a drop of water, 2 an ember.</summary>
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
            var w = all[i]; switch (w.act) { case Act.Coil: Coils(w); break; case Act.Close: Circle(w); break; case Act.Nail: Nailed(w); break; case Act.Break: Breaks(w); break; case Act.Snow: Snows(w); break; case Act.Dare: Dares(w); break; case Act.Night: Nights(w); break; case Act.Left: Lefts(w); break; }
            Lamp(w); w.age += dt;
        }
        for (int i = all.Count - 1; i >= 0; i--) if (all[i].age >= all[i].life) all.RemoveAt(i);
    }

    /// <summary>The clear water throws a pale light on whoever stands beside it; the smoke throws none, only its embers a little.</summary>
    static void Lamp(One w)
    {
        var (reach, power, pale) = w.act switch { Act.Coil => (1.1f, .35f, w.white), Act.Close => (1.9f, .7f, true), Act.Dare => (Mathf.Min(2.4f, w.wide), .4f, true), Act.Night => (Mathf.Min(2.8f, w.wide), .7f, true), Act.Left => (1.6f, .6f, w.white), Act.Snow => (Mathf.Min(2.4f, w.wide), .3f, false), Act.Break => (1, .35f, false), _ => (0, 0f, false) };
        if (power > 0) Glows.Put(w.lamp, w.at + Vector3.up * .55f, reach, pale ? new Color(.90f, .95f, 1) : new Color(1, .34f, .10f), power * S(0, .16f, w.age) * S(0, .4f, w.life - w.age));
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

    /// <summary>The way of one of the two: once around on the floor (0 .. 1), then up in a narrowing turn (.. 2.3).</summary>
    static Vector3 Path(float s, float begin, float reach) { float u = Mathf.Clamp01((s - 1) / 1.3f), a = begin + s * Mathf.PI * 2, r = Mathf.Lerp(reach, 1.35f, S(0, .5f, s)) * Mathf.Pow(1 - u, .55f) + .16f * u; return new Vector3(Mathf.Cos(a) * r, .24f + .10f * Mathf.Sin(a * 2) * (1 - u) + 2.7f * Mathf.Pow(u, 1.15f), Mathf.Sin(a) * r); }
    static void Circle(One w)
    {
        if (w.who && w.other) w.at = Vector3.Lerp(w.at, Middle(w.who, w.other), .2f); float t = w.age, up = t - Closes; var apart = w.who ? Fighter.Spot_(w.who) - w.at : Vector3.right; apart.y = 0; if (w.wide == 0) { w.wide = Mathf.Clamp(apart.magnitude, .4f, 1.4f); w.size = Mathf.Atan2(apart.z, apart.x); }          // each begins at the sister it belongs to
        float head = up < 0 ? Mathf.SmoothStep(0, 1, t / Closes) : 1 + 1.3f * Mathf.SmoothStep(0, 1, up / .80f), tail = Mathf.Max(0, Mathf.Lerp(head - .62f, 2.3f, S(.55f, 1.2f, up))), gone = S(.80f, 1.2f, up); const int Long = 40;
        for (int side = 0; side < 2; side++) { for (int k = 0; k < Long; k++) way[k] = w.at + Path(Mathf.Lerp(tail, head, k / (Long - 1f)), w.size + side * Mathf.PI, w.wide); Stream(Long, .38f, side == 1, gone, w.own + side * 3); }
        if (up < 0) return; float o = Out(up / .55f), g = S(.15f, .55f, up); var foot = w.at + Vector3.up * .10f; Hoop(foot, Vector3.up, 1.35f + .95f * o, .20f, false, g, w.own, .5f * (1 - o)); Hoop(foot, Vector3.up, 1.25f + .55f * o, .20f, true, g, w.own + 4, .5f * (1 - o));          // the moment it closes
        Flies(w.at + Vector3.up * .3f, 14, 1, 2.6f, 3.0f, up, .8f, w.own, .065f); Flies(w.at + Vector3.up * 2.3f, 10, 2, 1.6f, 1.4f, up - .55f, .7f, w.own + 7, .055f); Flies(w.at + Vector3.up * 2.3f, 10, 1, 1.9f, 1.8f, up - .55f, .7f, w.own + 2, .06f);
    }

    static void Nailed(One w)
    {
        const float Fly = .20f; if (w.who) w.at = Fighter.Spot_(w.who); bool there = w.who && (!w.who.TryGetComponent(out Fighter f) || f.Alive); if (!there) { if (!w.broke) { w.broke = true; w.life = Mathf.Min(w.life, w.age + .2f); } }
        var body = w.at + Vector3.up * .78f; float t = w.age, left = w.life - t;
        if (t < Fly) { var at = Vector3.Lerp(w.from, body, t / Fly); Spirits.Fly(at, (body - w.from).normalized, 1.25f, w.own); return; }
        float gone = w.broke ? 1 - left / .2f : 0, run = Mathf.Clamp01((t - Fly) / Mathf.Max(.1f, w.life - Fly)), beat = Mathf.Max(0, 1 - (t - Fly) * 5) + S(.86f, 1, run); var way_ = new Vector3(w.from.x < w.at.x ? .62f : -.62f, -.70f, .12f).normalized;
        Spirits.Stick(body + way_ * (.12f + .02f * Mathf.Sin(t * 9)), way_, 1.15f, 2.1f, gone, w.own); Hoop(w.at + Vector3.up * .55f, new Vector3(.14f * Mathf.Sin(t * 2), 1, .14f * Mathf.Cos(t * 2)).normalized, Mathf.Lerp(.95f, .50f, run), .24f, true, Mathf.Max(gone, .30f * (1 - run)), w.own, .35f * beat);          // it tightens while the days run out
    }

    static void Breaks(One w)
    {
        float t = w.age / w.life, o = Out(t * 1.5f); Tongues(w.at, 8, 1.0f * w.size, .26f * w.size, true, false, t, w.own); Hoop(w.at, near, w.size * (.25f + .60f * o), .16f * w.size, true, S(.15f, .6f, t), w.own, .5f * (1 - o)); Flies(w.at, 11, 2, 2.4f * w.size, 2.0f * w.size, w.age, .7f, w.own, .06f);
    }

    static void Snows(One w)
    {
        const int Arrows = 11, Flakes = 56; float t = w.age, fell = w.size, since = t - fell, gone = S(.70f, 1.55f, since);
        if (Spirits.Fits(4)) { float r = w.wide * 1.06f, there = Mathf.Max(1 - S(0, fell * .8f, t), gone); var m = w.at; m.y = .07f; Spirits.Pair(m + new Vector3(-r, 0, -r), m + new Vector3(-r, 0, r), -1, Spirits.Kind.Pool, clock, there, w.own, 0, Mathf.Clamp01(1 - since * 3) * (since > 0 ? 1 : 0), false); Spirits.Pair(m + new Vector3(r, 0, -r), m + new Vector3(r, 0, r), 1, Spirits.Kind.Pool, clock, there, w.own, 0, Mathf.Clamp01(1 - since * 3) * (since > 0 ? 1 : 0), true); }
        // Four arms of smoke run inwards and turn.
        const int Long = 26; for (int i = 0; i < 4; i++) { float head = Out(t / (fell * 1.5f)), tail = .75f * S(fell * .8f, w.life, t); for (int k = 0; k < Long; k++) { float x = Mathf.Lerp(tail, head, k / (Long - 1f)), a = w.own + i * Mathf.PI / 2 + x * 3.4f + t * 1.1f, r = w.wide * (.90f - .74f * x); way[k] = w.at + new Vector3(Mathf.Cos(a) * r, .10f + .10f * x, Mathf.Sin(a) * r); } Stream(Long, .50f, true, gone, w.own + i * 3, 1); }
        if (t < .30f) Spirits.Fly(w.from + new Vector3(0, 1, .1f) * (14 * t), new Vector3(0, 1, .1f).normalized, 1.3f, w.own);
        var down = new Vector3(.24f, -1, .10f).normalized; const float Drop = .20f;
        for (int i = 0; i < Arrows; i++)
        {
            float a = i * 2.39996f + w.own, r = w.wide * .86f * Mathf.Sqrt((i + .5f) / Arrows), land = fell * (.55f + .55f * Any(i, w.own)), h = land - t; if (h > Drop) continue; var foot = w.at + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); foot.y = .02f;
            if (h > 0) Spirits.Fly(foot - down * (h / Drop * 4.6f), down, 1.7f, w.own + i); else { float g = S(.25f, .80f, -h); if (g < 1) Spirits.Stick(foot, down, 1.25f, 1.9f, g, w.own + i); float p = -h / .45f; if (p < 1) Hoop(foot + Vector3.up * .03f, Vector3.up, .12f + .42f * Out(p), .13f, true, S(.2f, 1, p), w.own + i, .3f); }
        }
        if (since > 0) { float o = Out(since / .5f); Hoop(w.at + Vector3.up * .08f, Vector3.up, w.wide * (.35f + .65f * o), .30f, true, S(.15f, .6f, since), w.own + 4, .6f * (1 - o)); }
        for (int i = 0; i < Flakes; i++) { float begin = .15f * fell + Any(i, w.own) * (w.life - fell) * .75f, s = t - begin, l = .9f + .4f * Any(w.own, i); if (s < 0 || s > l) continue; float a = i * 2.39996f, r = w.wide * .92f * Mathf.Sqrt((i + .5f) / Flakes), h = 2.0f * (1 - s / l); Fleck(w.at + new Vector3(Mathf.Cos(a + s * .5f) * r + .14f * Mathf.Sin(s * 4 + i), h + .03f, Mathf.Sin(a + s * .5f) * r), .036f + .038f * Any(i + 7, w.own), 0, Mathf.Max(1 - s * 5, S(l - .25f, l, s)), w.own + i); }
    }

    static void Dares(One w)
    {
        const float Runs = .55f; if (w.age < Runs + .2f) { float o = Out(w.age / Runs); Wave(w.at, .35f + (w.wide - .35f) * o, .62f - .30f * o, S(.35f, Runs + .2f, w.age), w.own); Flies(w.at + Vector3.up * .3f, 16, 1, 3.6f, 2.6f, w.age, .8f, w.own, .06f); }
        if (!w.who) return; var mid = Fighter.Spot_(w.who) + Vector3.up * .72f; float gone = Mathf.Max(1 - S(0, .30f, w.age), S(w.life - .35f, w.life, w.age)), t = w.age;
        for (int i = 0; i < 2; i++) { float a = t * (i == 0 ? 1.5f : -1.2f) + i * 2; Hoop(mid, new Vector3(.50f * Mathf.Cos(a), 1, .50f * Mathf.Sin(a)).normalized, .84f + .03f * Mathf.Sin(t * 5 + i), .15f, false, gone, w.own + i * 5, .12f); }
    }

    static void Nights(One w)
    {
        float t = w.age; Wave(w.at, .3f + (w.wide - .3f) * Out(t / .60f), 1.30f * (1 - .45f * S(.1f, .7f, t)), S(.30f, .72f, t), w.own); if (t > .10f) Wave(w.at, .2f + (w.wide * .72f - .2f) * Out((t - .10f) / .6f), .75f * (1 - .4f * S(.2f, .8f, t)), S(.42f, .90f, t), w.own + 6);
        if (t < .5f) Tongues(w.at + Vector3.up * .3f, 9, 1.7f, .24f, false, true, t / .5f, w.own + 11); Flies(w.at + Vector3.up * .4f, 26, 1, 5.0f, 4.0f, t, .95f, w.own, .075f);
    }

    static void Lefts(One w)
    {
        float t = w.age / w.life; if (w.white) { Wave(w.at, .3f + w.wide * Out(t * 1.3f), .75f * (1 - .4f * t), S(.35f, 1, t), w.own); Flies(w.at + Vector3.up * .4f, 14, 1, 3.2f, 2.6f, w.age, .8f, w.own, .06f); return; }
        Tongues(w.at + Vector3.up * .12f, 9, w.wide * 1.05f, .34f, true, true, t, w.own);
        Hoop(w.at + Vector3.up * .10f, Vector3.up, .3f + w.wide * Out(t * 1.3f), .24f, true, S(.35f, 1, t), w.own, .5f * (1 - t)); Flies(w.at + Vector3.up * .4f, 14, 2, 3.0f, 2.2f, w.age, .8f, w.own, .06f);
    }
}
