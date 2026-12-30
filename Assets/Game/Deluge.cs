using System.Collections.Generic;
using UnityEngine;

/// <summary>Lielle's ultimate in water: it is drawn in to her while she crouches, rings shut behind the target while she winds up, and at the blow a great lance, a column of splash, stones and a broken floor (Crater.cs),
/// then ripples, falling drops and mist. Looks only: nothing here knows or changes a rule. Here is only what is where, so that Tools/look can show it without Unity; the drawing is Deluge.shader, the mesh goes out in DelugeDraw.cs.
/// Nothing can be left hanging: the gathering and the burst end by their own time, the rings live only while somebody holds them (Hold) and go out softly as soon as nobody does.</summary>
public static class Deluge
{
    public struct Point { public Vector3 at; public Vector4 a, b; }          // a: x, y, kind, age in seconds; b: how far it is gone, own number, how much (kind), unused
    public const int Room = 9000, Corners = 18000, Most = 6;
    public static readonly Point[] Points = new Point[Room]; public static readonly ushort[] Order = new ushort[Corners];
    public static int Count { get; private set; } static int order;

    enum Is { Gather, Snare, Burst }
    class One { public bool on, floor; public Is what; public Vector3 at, way; public float age, life, own, loose; public int id, held; }
    static readonly One[] all = Make(); static One[] Make() { var a = new One[Most]; for (int i = 0; i < Most; i++) a[i] = new One(); return a; }
    static int ids, pictures; static float seed;

    public static int Live { get { int n = 0; foreach (var w in all) if (w.on) n++; return n; } }
    public static void Clear() { foreach (var w in all) w.on = false; Count = order = 0; }

    static One Next(Is what, Vector3 at, float life)
    {
        One best = all[0]; float worst = -1; foreach (var w in all) { float v = !w.on ? 9 : w.age / w.life; if (v > worst) { worst = v; best = w; } }
        best.on = true; best.what = what; best.at = at; best.age = 0; best.life = life; best.loose = 0; best.id = ++ids; best.held = pictures; best.own = seed = (seed + 7.31f) % 50; return best;
    }
    static One Of(int id) { foreach (var w in all) if (w.on && w.id == id) return w; return null; }

    /// <summary>She crouches: water comes in from all round to the place where she is.</summary>
    public static void Gather(Vector3 foot) { foot.y = 0; Next(Is.Gather, foot, .50f); }
    /// <summary>The wind-up: rings shut behind the target. way: from her to the target. Gives back a number for Hold.</summary>
    public static int Snare(Vector3 foot, Vector3 way) { foot.y = 0; way.y = 0; var w = Next(Is.Snare, foot, 30); w.way = way.sqrMagnitude < 1e-4f ? Vector3.right : way.normalized; return w.id; }
    /// <summary>Once a picture as long as the blow is still coming. Without it the rings go out.</summary>
    public static void Hold(int id, Vector3 foot) { var w = Of(id); if (w == null) return; foot.y = 0; w.at = foot; w.held = pictures; }
    /// <summary>The blow: lance, column, floor. floor false: nothing is left on the ground, no broken floor, no water standing there, no ripples (the ultimate; owner, 30 December 2026: "no puddle and cradle left").</summary>
    public static void Burst(Vector3 foot, Vector3 way, bool floor = true)
    {
        foot.y = 0; way.y = 0; var w = Next(Is.Burst, foot, 2.1f); w.way = way.sqrMagnitude < 1e-4f ? Vector3.right : way.normalized; w.floor = floor;
        if (floor) Crater.Dig(foot, 1.05f, 0); FollowCam.Kick(.20f, .10f);
        Glows.Flash(foot + Vector3.up * .8f, 4.2f, new Color(.45f, .75f, 1), 2.4f, .7f);
    }

    /// <summary>Lays all of them for this picture and lets them grow older. Gives back how many places of Order are used.</summary>
    public static int Step(float dt, Vector3 near)
    {
        Count = order = 0; pictures++; var view = FollowCam.View; right = view * Vector3.right; up = view * Vector3.up; eye = near;
        foreach (var w in all)
        {
            if (!w.on) continue; seed_ = w.own;
            switch (w.what)
            {
                case Is.Gather: Gathering(w); break;
                case Is.Snare: if (pictures - w.held > 2) w.loose += dt; Snaring(w); if (w.loose >= .16f) w.on = false; break;
                default: Bursting(w); break;
            }
            w.age += dt; if (w.age >= w.life) w.on = false;
        }
        return order;
    }

    // ---------------------------------------------------------------- the three parts

    static Vector3 right, up, eye; static float seed_;
    static float Odd(int n) => Mathf.Repeat(Mathf.Sin(n * 12.9898f + seed_ * 4.137f) * 43758.55f, 1);          // no order in it: with an even step the drops stood in chains
    static float Out(float x) { x = 1 - Mathf.Clamp01(x); return 1 - x * x * x; }
    static float Soft(float a, float b, float x) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, x));
    static Vector3 Flat_(float angle) => new(Mathf.Cos(angle), 0, Mathf.Sin(angle));
    static int Many(int n) => Mathf.Max(1, Mathf.RoundToInt(n * Mathf.Min(1.6f, Quality.Now.rich)));
    /// <summary>A place on the floor, seen where the floor is drawn (it may have given way).</summary>
    static Vector3 Floor(Vector3 at, float high = .025f) { at.y = 0; return at + Crater.Shift(at) + Vector3.up * high; }

    const float Ribbon = 0, Ring = 1, Drop = 2, Mist = 3, Lance = 4, Pool = 5, Foam = 6;

    static void Gathering(One w)
    {
        float t = w.age, fade = Soft(.34f, .50f, t);
        // A ring shuts round her feet.
        for (int i = 0; i < 2; i++) { float k = Mathf.Clamp01((t - .07f * i) / .26f); if (k > 0 && k < 1) Circle(w.at, Mathf.Lerp(2.1f - .5f * i, .18f, k * k), .15f, Soft(.75f, 1, k), Odd(i) * 6 + k * 3, .9f); }
        // Streams of water wind in from all round and climb her.
        for (int i = 0; i < 11; i++)
        {
            float odd = Odd(i), head = Mathf.Clamp01((t - .09f * odd) / .23f), tail = Mathf.Clamp01(head * 1.5f - .62f); if (head <= .02f || tail >= .99f) continue;
            float a0 = i * 2.399f + seed_, far = 1.5f + .8f * Odd(i + 20), high = .35f + 1.05f * Odd(i + 40);
            for (int k = 0; k <= 9; k++) { float u = Mathf.Lerp(tail, head, k / 9f), a = a0 + 2.6f * u, r = far * Mathf.Pow(1 - u, 1.1f) + .08f; line[k] = w.at + Flat_(a) * r + Vector3.up * (.04f + high * u * u); }
            Strip(10, (.085f + .07f * odd) * (1 - .3f * fade), Ribbon, t, fade, odd * 40, .6f);
        }
        for (int i = 0; i < Many(22); i++)          // beads that fly in ahead of the streams
        {
            float u = Mathf.Clamp01((t - .10f * Odd(i)) / (.20f + .08f * Odd(i + 3))); if (u <= 0 || u >= 1) continue;
            float a = i * 2.399f + 1.7f + u * 1.4f, r = (1.2f + 1.4f * Odd(i + 9)) * (1 - u * u) + .12f; var at = w.at + Flat_(a) * r + Vector3.up * (.08f + .9f * Odd(i + 5) * u);
            Bead(at, (w.at + Vector3.up * .7f - at).normalized, .035f + .04f * Odd(i + 2), 2.4f, t, fade);
        }
    }

    static void Snaring(One w)
    {
        float t = w.age, gone = Soft(0, .16f, w.loose), open = 1 + gone * .35f; var way = w.way; var flat = new Vector3(eye.x, 0, eye.z).normalized;
        // The rings stand behind the target, across the way of the blow and turned to us, so that they never shrink to a line.
        var face = (way * .65f + flat * .75f).normalized; var u = Vector3.Cross(Vector3.up, face).normalized; var v = Vector3.Cross(face, u).normalized;
        for (int i = 0; i < 3; i++)
        {
            float k = Mathf.Clamp01((t - .065f * i) / .24f); if (k <= 0) continue;
            float r = Mathf.Lerp(1.75f - .12f * i, .50f + .25f * i, Out(k)) * open, turn = t * (7 - 2 * i) * (i == 1 ? -1 : 1) + i * 2.1f;
            var mid = w.at + way * (.30f + .24f * i) + Vector3.up * (.82f + .03f * i);
            for (int n = 0; n <= Round; n++) { float a = n * 2 * Mathf.PI / Round; line[n] = mid + (u * Mathf.Cos(a) + v * Mathf.Sin(a) * .92f) * r; line[n].y = Mathf.Max(.02f, line[n].y); }
            Band(Round + 1, (.21f - .035f * i) * (.55f + .45f * k), Ring, t, gone, turn, Soft(0, .2f, k));
            // beads that are dragged along the rim
            for (int n = 0; n < Many(5); n++) { float a = Odd(n + i * 7) * 6.283f - turn * .9f; var at = mid + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * (r * (1.05f + .1f * Odd(n))); at.y = Mathf.Max(.05f, at.y); Bead(at, (-u * Mathf.Sin(a) + v * Mathf.Cos(a)) * (i == 1 ? 1 : -1), .03f + .025f * Odd(n + i), 2.6f, t, gone); }
        }
        float shut = Out(t / .30f);
        Circle(w.at, Mathf.Lerp(2.2f, .80f, shut) * open, .15f, gone, t * 6, 1);
        Circle(w.at, Mathf.Lerp(1.5f, .45f, shut) * open, .09f, gone, -t * 8 + 2, .8f);
    }

    static void Bursting(One w)
    {
        float t = w.age; var way = w.way; var side = Vector3.Cross(Vector3.up, way).normalized; var flat = new Vector3(eye.x, 0, eye.z).normalized; var at = w.at;
        var back = at - flat * .28f;          // the column stands a little behind the body that is struck, so that it stays readable

        // The broken floor fills with water; rings run out over it.
        if (w.floor) Disc(Floor(at, .02f), 1.25f * Out(t / .22f), Soft(1.35f, 2.05f, t), 1);
        for (int i = 0; w.floor && i < 4; i++)
        {
            float start = i == 0 ? 0 : .10f + .27f * i, k = (t - start) / (.55f + .16f * i); if (k <= 0 || k >= 1) continue;
            Circle(at, .35f + (2.45f - .32f * i) * Out(k), (.40f - .05f * i) * (1 - .55f * k), Soft(.25f, 1, k), i * 2.3f + seed_, .9f);
        }

        // The column: thick tongues of water that shoot up, round at the head, and fall back.
        if (t < .80f)
            for (int i = 0; i < 9; i++)
            {
                float odd = Odd(i), a = i * 6.283f / 8 + seed_, rise = Out((t - .012f * (i % 4)) / (.17f + .08f * odd)), fall = Soft(.20f + .14f * odd, .74f + .06f * odd, t);
                bool core = i == 8; float tall = core ? 2.7f : 1.25f + 1.55f * odd, lean = core ? 0 : .35f + .65f * Odd(i + 11); var root = back + (core ? default : Flat_(a) * (.22f + .20f * Odd(i + 4)));
                for (int k = 0; k <= 11; k++)
                {
                    float u = Mathf.Lerp(fall * .92f, 1, k / 11f), h = u * rise * tall - fall * fall * tall * .45f * u;
                    float sway = Mathf.Sin(u * 7 - t * 19 + i * 2) * (core ? .09f : .11f) * u;
                    line[k] = root + Flat_(a) * (lean * u * u * (.5f + .9f * rise + .5f * fall)) + Flat_(a + 1.5708f) * sway + Vector3.up * Mathf.Max(.02f, h);
                }
                for (int n = 0; n < Many(3); n++) { var off = Flat_(a + n * 2.1f) * (.10f + .13f * Odd(i + n * 9)); Bead(line[11] + off * (.6f + 2 * t) + Vector3.up * (.10f + .22f * Odd(n + i * 3) - fall * .2f), Vector3.up + off * 3, .030f + .04f * Odd(n + i), 1.3f, t, Soft(.45f, .80f, t)); }
                Strip(12, (core ? .40f : .15f + .10f * Odd(i + 7)) * (1 - .55f * fall), Ribbon, t, Soft(.45f, 1, fall), odd * 40 + i, core ? 1.35f : 1);
            }

        // The mass of the splash: heavy round billows of water, heaped at the foot and thrown up in the middle.
        for (int i = 0; i < Many(16); i++)
        {
            float odd = Odd(i + 70), s = t - .10f * Odd(i + 71), life = .42f + .30f * Odd(i + 72); if (s <= 0 || s >= life) continue; float k = s / life, a = i * 2.399f, go = Out(s / .20f);
            bool high = i % 2 == 0; var spot = back + Flat_(a) * ((high ? .28f * odd : .45f + .65f * odd) * go) + Vector3.up * Mathf.Max(.10f, (high ? .4f + 2.0f * odd : .15f + .25f * odd) * go - 2.6f * s * s);
            Billows(spot, (.28f + .32f * Odd(i + 73)) * (.45f + .55f * go) * (1 - .35f * k), t, Soft(.45f, 1, k), i * 5.3f);
        }

        // The crown: sheets thrown out low in arcs from the rim of the hole.
        if (t < .62f)
            for (int i = 0; i < 13; i++)
            {
                float odd = Odd(i + 30), a = i * 6.283f / 13 + seed_ * 2, go = Out(t / (.30f + .14f * odd)), tail = Soft(.10f, .55f, t), far = .9f + 1.15f * odd, high = .35f + .75f * Odd(i + 33);
                for (int k = 0; k <= 8; k++) { float u = Mathf.Lerp(tail * .9f, 1, k / 8f) * go; line[k] = at + Flat_(a) * (.30f + far * u) + Vector3.up * Mathf.Max(.02f, high * Mathf.Sin(u * 2.75f) * (1 - .3f * tail)); }
                Strip(9, (.10f + .09f * odd) * (1 - .4f * tail), Ribbon, t, Soft(.3f, .62f, t), odd * 40 + i + 3, .9f);
            }

        // The lance: straight through, from behind her to far behind the target.
        if (t < .50f)
        {
            float go = Out(t / .07f), gone = Soft(.16f, .50f, t), from = Mathf.Lerp(-1.9f, 1.2f, gone * gone), to = Mathf.Lerp(-.2f, 2.85f, go) + .35f * gone;
            for (int k = 0; k <= 14; k++) line[k] = at + way * Mathf.Lerp(from, to, k / 14f) + Vector3.up * .86f;
            Strip(15, .50f * (1 - .65f * gone) * (.5f + .5f * go), Lance, t, gone, seed_, 1);
            // two threads of water twist round it
            for (int j = 0; j < 2; j++)
            {
                for (int k = 0; k <= 24; k++) { float u = k / 24f, a = u * 9 - t * 17 + j * 3.14f, r = (.20f + .34f * (1 - u)) * (1 + gone); line[k] = at + way * Mathf.Lerp(from * .9f, to * .9f, u) + Vector3.up * (.86f + Mathf.Sin(a) * r) + side * (Mathf.Cos(a) * r); }
                Strip(25, .13f * (1 - gone), Ribbon, t, gone, j * 13 + seed_, 1.2f);
            }
        }

        // The flash at the point: a round burst of foam, gone at once.
        if (t < .20f) Puff(back + Vector3.up * .85f, .35f + 1.1f * Out(t / .14f), t, Soft(.03f, .20f, t), Odd(3) * 20, 1);

        // Drops that are thrown, fall, and leave a small ring where they land.
        for (int i = 0; i < Many(40); i++)
        {
            float a = i * 2.399f + seed_, rise = 2.2f + 4.6f * Odd(i), speed = .5f + 2.3f * Odd(i + 13), born = .03f * Odd(i + 2), s = t - born, high = .2f + .7f * Odd(i + 8); if (s < 0) continue;
            const float g = 11; float lands = (rise + Mathf.Sqrt(rise * rise + 2 * g * high)) / g; var out_ = Flat_(a) * speed + way * (.8f * Odd(i + 4));
            if (s < lands) Bead(back + out_ * s + Vector3.up * (high + rise * s - g / 2 * s * s), out_ + Vector3.up * (rise - g * s), .030f + .060f * Odd(i + 5) * Odd(i + 6), 1.7f, t, 0);
            else if (w.floor && s - lands < .32f && i % 3 == 0) { float k = (s - lands) / .32f; Circle(back + out_ * lands, .06f + .30f * Out(k), .05f * (1 - k), k, i, .8f); }
        }
        // What went highest comes down again as rain, long after.
        for (int i = 0; i < Many(34); i++)
        {
            float born = .30f + .95f * Odd(i + 50), s = t - born; if (s < 0) continue; float high = 1.7f + 1.5f * Odd(i + 51), fast = 3.0f + 1.6f * Odd(i + 52), y = high - fast * s - 4 * s * s;
            var spot = at + Flat_(i * 2.399f + 2) * (1.9f * Mathf.Sqrt(Odd(i + 53)));
            if (y > 0) Bead(spot + Vector3.up * y, Vector3.down, .028f + .022f * Odd(i + 54), 3.4f, t, 1 - Soft(0, .12f, s));
            else { float over = (s - (Mathf.Sqrt(fast * fast + 16 * high) - fast) / 8) / .30f; if (w.floor && over >= 0 && over < 1) Circle(spot, .05f + .26f * Out(over), .045f * (1 - over), over, i, .9f); }
        }
        // Mist that rolls out low over the floor and lingers.
        for (int i = 0; w.floor && i < Many(15); i++)          // mist that lies low reads as a puddle from above
        {
            float s = t - .06f - .22f * Odd(i + 60), life = 1.15f + .6f * Odd(i + 61); if (s <= 0 || s >= life) continue; float k = s / life, a = i * 2.399f + .8f;
            var spot = at + Flat_(a) * (.35f + 1.55f * Out(k) * (.5f + .7f * Odd(i + 62))) + Vector3.up * (.14f + .30f * k * Odd(i + 63));
            Puff(spot, .28f + .42f * Out(k), t, Mathf.Max(1 - Soft(0, .12f, k), Soft(.25f, 1, k)), i * 3.1f, .42f);
        }
    }

    // ---------------------------------------------------------------- laying it

    const int Round = 34; static readonly Vector3[] line = new Vector3[Round + 2];

    static void Put(Vector3 at, float x, float y, float kind, float t, float gone, float own, float much)
    {
        ref var p = ref Points[Count++]; p.at = at; p.a = new Vector4(x, y, kind, t); p.b = new Vector4(gone, own, much, 0);
    }
    static void Quad(int a, int b, int c, int d) { Order[order++] = (ushort)a; Order[order++] = (ushort)b; Order[order++] = (ushort)c; Order[order++] = (ushort)a; Order[order++] = (ushort)c; Order[order++] = (ushort)d; }
    static bool Fits(int points) => Count + points <= Room && order + points * 3 <= Corners;

    /// <summary>A body of water along the way in 'line', from its tail to its head, turned to the camera. Thin at the tail, round at the head.</summary>
    static void Strip(int n, float wide, float kind, float t, float gone, float own, float much)
    {
        if (!Fits(n * 2) || wide < .004f) return; int first = Count; float length = 0; for (int k = 1; k < n; k++) length += (line[k] - line[k - 1]).magnitude; if (length < .02f) return;
        for (int k = 0; k < n; k++)
        {
            float x = k / (n - 1f); var go = line[Mathf.Min(n - 1, k + 1)] - line[Mathf.Max(0, k - 1)]; var s = Vector3.Cross(go, eye).normalized; if (Vector3.Dot(s, up) < 0) s = -s;
            float fat = kind == Lance ? Mathf.Pow(x, .9f) * Mathf.Pow(1 - x, .40f) * 1.9f : Mathf.Pow(x, .55f) * Mathf.Pow(Mathf.Max(0, 1 - x * x * x * x * x), .5f) * 1.15f;
            var side = s * (wide * Mathf.Max(.04f, fat)); Put(line[k] - side, x, -1, kind, t, gone, own, much); Put(line[k] + side, x, 1, kind, t, gone, own, much);
            if (k > 0) Quad(first + k * 2 - 2, first + k * 2 - 1, first + k * 2 + 1, first + k * 2);
        }
    }

    /// <summary>A ring of water along the closed way in 'line'; x runs once round it.</summary>
    static void Band(int n, float wide, float kind, float t, float gone, float turn, float much)
    {
        if (!Fits(n * 2) || wide < .004f) return; int first = Count;
        for (int k = 0; k < n; k++)
        {
            float x = k / (n - 1f); var go = line[(k + 1) % (n - 1)] - line[(k + n - 2) % (n - 1)]; var s = Vector3.Cross(go, eye).normalized; if (Vector3.Dot(s, up) < 0) s = -s;
            Put(line[k] - s * wide, x, -1, kind, t, gone, turn, much); Put(line[k] + s * wide, x, 1, kind, t, gone, turn, much);
            if (k > 0) Quad(first + k * 2 - 2, first + k * 2 - 1, first + k * 2 + 1, first + k * 2);
        }
    }

    /// <summary>A ripple flat on the floor.</summary>
    static void Circle(Vector3 mid, float r, float wide, float gone, float turn, float much)
    {
        if (!Fits((Round + 1) * 2) || r <= 0) return; int first = Count;
        for (int k = 0; k <= Round; k++)
        {
            float x = k / (float)Round; var out_ = Flat_(x * 6.2831853f); var p = Floor(mid + out_ * r, .03f);
            Put(p - out_ * wide, x, -1, Ring, seed_, gone, turn, much); Put(p + out_ * wide, x, 1, Ring, seed_, gone, turn, much);
            if (k > 0) Quad(first + k * 2 - 2, first + k * 2 - 1, first + k * 2 + 1, first + k * 2);
        }
    }

    /// <summary>A quad: along the way 'long_', half as wide 'wide'.</summary>
    static void Card(Vector3 at, Vector3 long_, Vector3 wide, float kind, float t, float gone, float own, float much)
    {
        if (!Fits(4)) return; int f = Count;
        Put(at - wide - long_, -1, -1, kind, t, gone, own, much); Put(at + wide - long_, 1, -1, kind, t, gone, own, much); Put(at + wide + long_, 1, 1, kind, t, gone, own, much); Put(at - wide + long_, -1, 1, kind, t, gone, own, much);
        Quad(f, f + 1, f + 2, f + 3);
    }

    /// <summary>A drop, drawn out along its way.</summary>
    static void Bead(Vector3 at, Vector3 go, float size, float stretch, float t, float gone)
    {
        if (gone >= 1) return; var flat = go - eye * Vector3.Dot(go, eye); var d = flat.sqrMagnitude < 1e-5f ? up : flat.normalized; var s = Vector3.Cross(d, eye).normalized;
        float thin = 1 - .5f * gone; Card(at, d * (size * stretch), s * (size * thin), Drop, t, gone, 0, 1);
    }

    static void Puff(Vector3 at, float size, float t, float gone, float own, float much) { if (gone < 1) Card(at, up * (size * .62f), right * size, Mist, t, gone, own, much); }

    static void Billows(Vector3 at, float size, float t, float gone, float own) { if (gone < 1) Card(at, up * size, right * size, Foam, t, gone, own, 1); }

    /// <summary>Water that stands on the floor.</summary>
    static void Disc(Vector3 at, float r, float gone, float much)
    {
        if (gone >= 1 || r < .05f) return; Card(at, Vector3.forward * r, Vector3.right * r, Pool, seed_, gone, seed_, much);
    }
}
