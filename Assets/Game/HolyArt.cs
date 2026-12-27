using UnityEngine;

/// <summary>The shapes and the timing of Celeste's light, without any object of the scene: every effect is a function of its age that lays petals, ribbons, feathers and circles into one list of points.
/// Holy.cs counts the ages and draws the list as one mesh with Holy.shader. Because nothing here needs Unity to run, it can also be drawn and measured outside of it.
/// Rules: everything swells and fades (never less than .1 s), nothing blinks; every shape is a petal, a feather or a soft veil, no plain rings and no straight thin lines.</summary>
public static class HolyArt
{
    /// <summary>One point. a: x along, y across, z kind, w own number; b: x burnt away, y light on it, z strength, w extra (see Holy.shader).</summary>
    public struct Point { public Vector3 at; public Vector4 a, b; }
    enum Kind { Ribbon, Petal, Circle, Wave, Sign, Halo, Haze, Beam, Feather, Aura }

    public const int Room = 12000, Corners = 48000;
    public static readonly Point[] Points = new Point[Room]; public static readonly ushort[] Order = new ushort[Corners];          // Order: what lies on the floor first, so it is drawn under everything else
    static readonly ushort[] floor = new ushort[1200], air = new ushort[Corners - 1200]; static int points, floors, airs;
    /// <summary>Points and corners of this picture.</summary>
    public static int Count => points;
    public static int Bake() { System.Array.Copy(floor, Order, floors); System.Array.Copy(air, 0, Order, floors, airs); return floors + airs; }
    public static void Clear() => points = floors = airs = 0;

    /// <summary>How the camera looks: one step towards it, up and right in the picture.</summary>
    public static Vector3 Near = new(0, .695f, -.719f), Up = new(0, .719f, .695f); static readonly Vector3 Right = Vector3.right;
    static readonly Vector3 Sun = new(-.45f, .74f, -.50f);

    // ---------------------------------------------------------------- small helpers

    static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
    static float Out(float x) { x = 1 - Mathf.Clamp01(x); return 1 - x * x * x; }
    /// <summary>Opens a little too far and settles.</summary>
    static float Over(float x) { x = Mathf.Clamp01(x); float y = x - 1; return 1 + 2.1f * y * y * y + 1.1f * y * y; }
    static float R(float s) { s = Mathf.Sin(s * 12.9898f) * 43758.547f; return s - Mathf.Floor(s); }
    static Vector3 Side(float a) => new(Mathf.Cos(a), 0, Mathf.Sin(a));
    static float Lit(Vector3 n) => .5f + .5f * Vector3.Dot(n, Sun);

    static void Put(Vector3 at, float x, float y, Kind kind, float own, float gone, float light, float strong, float extra) => Points[points++] = new Point { at = at, a = new Vector4(x, y, (float)kind, own), b = new Vector4(gone, light, strong, extra) };
    static void Four(int a, int b, int c, int d) { air[airs++] = (ushort)a; air[airs++] = (ushort)b; air[airs++] = (ushort)c; air[airs++] = (ushort)b; air[airs++] = (ushort)d; air[airs++] = (ushort)c; }
    static bool Fits(int n) => points + n < Room && airs + n * 6 < air.Length;

    /// <summary>A flat card around a middle. x, y: half its width and height.</summary>
    static void Card(Kind kind, Vector3 at, Vector3 x, Vector3 y, float own, float gone, float light, float strong, float extra = 0, bool ground = false)
    {
        if (strong <= .004f || gone >= 1 || !Fits(4) || ground && floors + 6 > floor.Length) return; int q = points;
        Put(at - x - y, -1, -1, kind, own, gone, light, strong, extra); Put(at + x - y, 1, -1, kind, own, gone, light, strong, extra); Put(at - x + y, -1, 1, kind, own, gone, light, strong, extra); Put(at + x + y, 1, 1, kind, own, gone, light, strong, extra);
        if (ground) { foreach (int i in Two) floor[floors++] = (ushort)(q + i); } else Four(q, q + 1, q + 2, q + 3);
    }
    static readonly int[] Two = { 0, 1, 2, 1, 3, 2 };
    static void Ground(Kind kind, Vector3 at, float size, float turn, float own, float gone, float light, float strong, float extra = 0) { at.y = .025f; Card(kind, at, Side(turn) * size, Side(turn + Mathf.PI / 2) * size, own, gone, light, strong, extra, true); }
    static void Haze(Vector3 at, float size, float own, float light, float strong) => Card(Kind.Haze, at, Right * size, Up * size, own, 0, light, strong);
    static void Sign(Vector3 at, float size, float turn, float own, float strong, float light = 0) { float c = Mathf.Cos(turn), s = Mathf.Sin(turn); Card(Kind.Sign, at, (Right * c + Up * s) * size, (Up * c - Right * s) * size, own, 0, light, strong); }

    // The line of the next ribbon and how wide it is.
    static readonly Vector3[] line = new Vector3[40]; static readonly float[] wide = new float[40];

    /// <summary>A ribbon along the line, turned to us. Both ends run out in a point.</summary>
    static void Ribbon(int n, Kind kind, float own, float gone, float light, float strong, float torn, float from = 0)
    {
        if (strong <= .004f || gone >= 1 || !Fits(n * 3)) return; int first = points; var side = Vector3.zero;
        for (int i = 0; i < n; i++)
        {
            var go = line[i < n - 1 ? i + 1 : i] - line[i > 0 ? i - 1 : 0]; var s = Vector3.Cross(go, Near); if (s.sqrMagnitude > 1e-9f) { s = s.normalized; if (i > 0 && Vector3.Dot(s, side) < 0) s = -s; side = s; }
            float x = Mathf.Lerp(from, 1, i / (n - 1f)); for (int k = -1; k < 2; k++) Put(line[i] + side * (wide[i] * k) + Near * (k == 0 ? wide[i] * .3f : 0), x, k, kind, own, gone, light, strong, torn);
            if (i > 0) { int q = first + i * 3; Four(q - 3, q - 2, q, q + 1); Four(q - 2, q - 1, q + 1, q + 2); }
        }
    }
    /// <summary>Broad near the head, thin at the end, no cut-off ends.</summary>
    static float Taper(float s) => Mathf.Sqrt(Mathf.Clamp01(s / .16f) * (2 - Mathf.Clamp01(s / .16f))) * (1 - .82f * s);

    const int Rows = 7, Cols = 5;
    /// <summary>One petal: a bent shell that starts at its root, rises along up and leans towards out. lean, curl: radians at the root and how much more at the tip; cup: how hollow it is; full: 0 clear like glass, 1 solid.</summary>
    static void Petal(Vector3 root, Vector3 up, Vector3 out_, float high, float broad, float lean, float curl, float cup, float own, float gone, float strong, float full, float light = 0)
    {
        if (strong <= .004f || gone >= 1 || high < .004f || !Fits(Rows * Cols)) return; int first = points; var side = Vector3.Cross(up, out_); var at = root;
        for (int i = 0; i < Rows; i++)
        {
            float s = i / (Rows - 1f), a = lean + curl * s, c = Mathf.Cos(a), d = Mathf.Sin(a); Vector3 go = up * c + out_ * d, face = out_ * c - up * d; if (i > 0) at += go * (high / (Rows - 1));
            float e = Mathf.Max(0, (s - .42f) / .58f), w = broad * Mathf.Lerp(.40f, 1, S(0, .42f, s)) * Mathf.Pow(Mathf.Max(0, 1 - e * e), .80f);
            for (int k = 0; k < Cols; k++)
            {
                float y = k / (Cols - 1f) * 2 - 1; var n = (face + side * (y * cup * 1.6f)).normalized; Put(at + side * (y * w) - face * (cup * w * (y * y - .35f)), s, y, Kind.Petal, own, gone, Mathf.Clamp01(Lit(-n) * .75f + .25f * s + light), strong, full);
                if (i > 0 && k > 0) { int q = points - 1; Four(q - Cols - 1, q - Cols, q - 1, q); }
            }
        }
    }

    // ---------------------------------------------------------------- loose things: feathers, small petals, motes

    struct Flake { public Vector3 at, way; public float age, life, size, spin, own, sway; public int kind; }          // kind: 0 feather, 1 petal, 2 mote
    static readonly Flake[] flakes = new Flake[110]; static float dice = 1, clock;
    static float Dice(float a, float b) { dice = (dice + 1.37f) % 9973; return a + (b - a) * R(dice); }
    public static int Loose { get { int n = 0; for (int i = 0; i < flakes.Length; i++) if (flakes[i].life > 0) n++; return n; } }

    static void Drop(int kind, Vector3 at, Vector3 way, float size, float life)
    {
        for (int i = 0; i < flakes.Length; i++) if (flakes[i].life <= 0) { flakes[i] = new Flake { at = at, way = way, size = size, life = life, spin = Dice(-2.2f, 2.2f), own = Dice(0, 40), sway = Dice(0, 6.28f), kind = kind }; return; }          // full: this one is left out, cutting another off would be seen
    }
    /// <summary>Some of them leave a place in all directions.</summary>
    public static void Scatter(Vector3 at, Vector3 way, int feathers, int petals, int motes, float wild, float spread, float life = 1.1f)
    {
        int n = feathers + petals + motes; for (int i = 0; i < n; i++)
        {
            float a = Dice(0, 6.283f), r = Dice(.3f, 1); var d = Side(a) * r + Vector3.up * Dice(-.1f, .9f); int kind = i < feathers ? 0 : i < feathers + petals ? 1 : 2;
            Drop(kind, at + Side(a) * (spread * r), way * Dice(.5f, 1.1f) + d * wild, kind == 0 ? Dice(.12f, .19f) : kind == 1 ? Dice(.05f, .08f) : Dice(.028f, .05f), life * Dice(.75f, 1.25f));
        }
    }

    /// <summary>Everything loose moves on and is laid. Once a picture, after the effects.</summary>
    public static void Drift(float dt)
    {
        clock += dt;
        for (int i = 0; i < flakes.Length; i++)
        {
            ref var f = ref flakes[i]; if (f.life <= 0) continue; f.age += dt; if (f.age >= f.life) { f.life = 0; continue; }
            float a = f.age / f.life, slow = Mathf.Exp(-3.2f * dt), sink = f.kind == 0 ? -.28f : f.kind == 1 ? -.10f : .45f; f.way = f.way * slow + new Vector3(Mathf.Sin(f.sway + clock * 2.1f) * .5f, sink * 3.2f, 0) * dt; f.at += f.way * dt; if (f.at.y < .05f) f.at.y = .05f;
            float strong = S(0, .16f, a) * S(1, .60f, a), turn = f.sway + f.spin * f.age, tip = .75f + .25f * Mathf.Sin(f.sway * 3 + f.age * 3); var go = Right * Mathf.Cos(turn) + Up * Mathf.Sin(turn); var out_ = (Near + Vector3.Cross(go, Near) * Mathf.Sin(f.sway + f.age * 2)).normalized;
            if (f.kind == 0) { for (int k = 0; k < 5; k++) { float s = k / 4f; line[k] = f.at + go * (f.size * 2 * (s - .5f) * tip) + Vector3.Cross(go, Near) * (f.size * .42f * (s - s * s)); wide[k] = f.size * .40f * Mathf.Sqrt(Mathf.Clamp01(s * 5 + .02f)) * Mathf.Sqrt(Mathf.Max(.01f, 1 - s * s * s)); } Ribbon(5, Kind.Feather, f.own, 0, .55f + .35f * Mathf.Sin(turn), strong, 0); }
            else if (f.kind == 1) Petal(f.at, go, out_, f.size * 2.2f * tip, f.size * .74f, -.15f, .45f, .22f, f.own, 0, strong, .92f, .1f);
            else Sign(f.at, f.size, 0, f.own, strong, .5f);
        }
    }

    // ---------------------------------------------------------------- the attack

    /// <summary>The flying bolt, for one picture: a closed bud of light with her star in it, two ribbons wind behind it. size: about .16; t: seconds it flies.</summary>
    public static void Bolt(Vector3 at, Vector3 way, float size, float own, float t)
    {
        float big = size * S(0, .10f, t), tail = Mathf.Min(1, t * 5); var u = Vector3.Cross(way, Near); u = u.sqrMagnitude > .001f ? u.normalized : Right; var w = Vector3.Cross(way, u);
        Haze(at - way * big * .6f, big * 3.6f, own, .62f, .34f);
        for (int i = 0; i < 2; i++)
        {
            for (int k = 0; k < 16; k++) { float s = k / 15f, a = i * Mathf.PI + s * 5.2f - t * 9 + own, r = big * (.30f + .75f * s); line[k] = at - way * (big * (7.5f * s) * tail) + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * r; wide[k] = big * .30f * Taper(s); }
            Ribbon(16, Kind.Ribbon, own + i * 7, 0, .4f, .95f, .8f);
        }
        for (int k = 0; k < 12; k++) { float s = k / 11f; line[k] = at + way * (big * 1.1f) - way * (big * 6.2f * s * tail) + u * (big * .30f * s * Mathf.Sin(s * 5 - t * 7 + own)); wide[k] = big * .78f * Taper(s); } Ribbon(12, Kind.Ribbon, own + 3, 0, .7f, 1, .5f);
        for (int i = 0; i < 4; i++) { float a = i * Mathf.PI / 2 + t * 3.5f + own; var rim = u * Mathf.Cos(a) + w * Mathf.Sin(a); Petal(at + way * (big * 1.25f), -way, rim, big * 2.5f, big * .62f, .62f, -.75f, .55f, own + i, 0, 1, .50f, .12f); }
        Sign(at + Near * (big * .7f), big * 1.05f, t * 1.6f, own, 1, .6f);
    }

    /// <summary>Seconds a hit of the bolt is seen.</summary>
    public const float HitTime = .72f;
    /// <summary>The bolt has met somebody. The light goes on through the body and tears open behind it, a flower bursts against the flight, loose petals fly along with the blow, her star swells and goes out. at: the place of contact; away: where the bolt flew; floor: the feet of the one who was hit; t: seconds since then.</summary>
    public static void Hit(Vector3 at, Vector3 away, Vector3 floor, float size, float own, float t)
    {
        float a = Mathf.Clamp01(t / HitTime), open = Out(t / .26f), on = S(0, .09f, t), fade = S(1, .45f, a); var axis = (Near * 1.1f - away * .8f).normalized; Vector3 u = Vector3.Cross(axis, Vector3.up).normalized, w = Vector3.Cross(axis, u);
        var over = Vector3.Cross(away, Near); over = over.sqrMagnitude > .001f ? over.normalized : Up;
        if (floor.y < at.y - .2f) Ground(Kind.Wave, floor + away * .15f, size * 1.7f, own, own + 4, 0, Out(t / .55f), .55f * S(0, .10f, t) * S(.60f, .30f, t));          // the push reaches the floor
        Haze(at + away * (size * .35f * open), size * (1.05f + .6f * open), own, .58f, .44f * S(0, .12f, t) * fade);
        // Nine thin tongues of light fly on with the blow, the middle ones farthest. They leave the body at their roots and end in a point.
        for (int i = 0; i < 9; i++)
        {
            float q = (i - 4) / 4f + .16f * (R(own + i * 7) - .5f), far = size * (2.3f - 1.25f * Mathf.Abs(q)) * (.62f + .55f * R(own + i * 3)), root = size * (.12f + 1.05f * S(.10f, .46f, t)), tip = root + (far - size * .12f) * open * S(.52f, .16f, t); var go = (away + over * (q * .95f)).normalized; var bend = over * (-q * .42f + .34f * (R(own + i) - .5f));
            for (int k = 0; k < 10; k++) { float x = k / 9f, d = Mathf.Lerp(tip, root, x); line[k] = at + go * d + bend * (d * d / Mathf.Max(.1f, far)) + Near * .04f; wide[k] = size * (.030f + .042f * R(own + i * 11)) * Mathf.Sin(Mathf.PI * Mathf.Pow(x, .62f)) + .002f; }
            Ribbon(10, Kind.Ribbon, own + i * 5, S(.26f, .56f, t) * .8f, .62f, on * S(.56f, .34f, t), .45f);
        }
        // The flower: long petals outside, torn longer on the side of the flight, short full ones inside, a little later.
        for (int row = 0; row < 2; row++)
        {
            int n = row == 0 ? 9 : 6; float late = row * .05f, up = Over(Mathf.Clamp01((t - late) / .24f)); if (t <= late) continue;
            for (int i = 0; i < n; i++)
            {
                float r = (i + row * .5f) * 6.283f / n + own; var rim = u * Mathf.Cos(r) + w * Mathf.Sin(r); float along = Vector3.Dot(rim, away), far = row == 0 ? .52f + .30f * R(own + i) + .42f * Mathf.Max(0, along) : .36f + .10f * R(own + i * 2);
                Petal(at + rim * (size * (.10f + .20f * S(0, HitTime, t)) * open) + away * (size * .10f * open), axis, rim, size * far * up, size * (row == 0 ? .135f : .120f), (row == 0 ? 1.10f : .62f) + .40f * a, row == 0 ? .50f : .35f, .45f, own + i * 3 + row * 17, S(.26f, .92f, a), S(0, .08f, t - late), row == 0 ? .66f : .88f, row == 0 ? .10f : .16f);
            }
        }
        Sign(at + Near * .12f, size * (.34f + .26f * open), .25f + .35f * a, own, S(0, .10f, t) * S(.80f, .38f, a), .5f);
    }

    // ---------------------------------------------------------------- the holy beam of the third attack

    /// <summary>The beam: seconds the light gathers at her staff, until the beam reaches the ally, until it lets go, until it is gone.</summary>
    public const float RayGather = .12f, RayLands = .30f, RayHolds = .62f, RayTime = 1.0f;
    /// <summary>Third Light on its way: a flower opens at her staff, a broad beam of soft light shoots out of it to the ally, two ribbons wind round it and petals ride along. At the end the light runs out of the staff into the ally. from: where it leaves her; to: the chest of the ally; t: seconds.</summary>
    public static void Ray(Vector3 from, Vector3 to, float own, float t)
    {
        var way = to - from; float far = way.magnitude; if (far < .05f || t >= RayTime) return; way /= far; var u = Vector3.Cross(way, Near); u = u.sqrMagnitude > .001f ? u.normalized : Right; var w = Vector3.Cross(way, u);
        float shot = Out((t - RayGather) / (RayLands - RayGather)), end = S(RayHolds, RayTime, t), on = S(RayGather, RayGather + .14f, t), thin = 1 - .55f * end, mouth = S(0, RayLands, t) * S(RayTime - .12f, RayHolds - .05f, t); Vector3 a = Vector3.Lerp(from, to, .92f * end * end), b = Vector3.Lerp(from, to, shot);
        // The flower at the staff out of which it comes.
        Haze(from, .42f * mouth, own, .70f, .42f * mouth); for (int i = 0; i < 7; i++) { float r = i * 6.283f / 7 + own + t * .8f; Petal(from - way * .05f, way, u * Mathf.Cos(r) + w * Mathf.Sin(r), .42f * Over(t / .30f), .115f, 1.05f, .25f, .5f, own + i * 3, S(RayHolds, RayTime, t), mouth, .55f, .12f); }
        Sign(from + Near * .10f, .21f * Over(t / .26f), .3f + t * .9f, own, mouth, .6f);
        if (shot <= 0) return; float length = (b - a).magnitude; if (length < .05f) return;
        // The beam itself: a broad veil with moving curtains of light, and a dense heart from both ends.
        const int n = 14; if (Fits(n * 3))
        {
            int first = points; for (int i = 0; i < n; i++)
            {
                float s = i / (n - 1f), broad = Mathf.Lerp(.24f, .40f, s) * thin * Mathf.Sqrt(Mathf.Clamp01(s * 7 + .15f)) * Mathf.Sqrt(Mathf.Clamp01((1 - s) * 9 + .10f)); for (int k = -1; k < 2; k++) Put(Vector3.Lerp(a, b, s) + u * (broad * k), 1.3f + s * length, k, Kind.Beam, own, -3, 0, 1.25f * on * (1 - end), .4f);
                if (i > 0) { int q = first + i * 3; Four(q - 3, q - 2, q, q + 1); Four(q - 2, q - 1, q + 1, q + 2); }
            }
        }
        for (int e = 0; e < 2; e++)
        {
            for (int k = 0; k < 16; k++) { float s = k / 15f; line[k] = Vector3.Lerp(e == 0 ? b : a, e == 0 ? a : b, s * .92f) + u * (.018f * Mathf.Sin(s * 6 + own - t * 9)); wide[k] = (e == 0 ? .135f : .110f) * thin * Taper(s); } Ribbon(16, Kind.Ribbon, own + 5 + e * 9, end * .7f, .95f, on, .25f);
        }
        for (int i = 0; i < 2; i++)
        {
            for (int k = 0; k < 26; k++) { float s = k / 25f, r = i * Mathf.PI + own + s * length * 3.1f - t * 10; line[k] = Vector3.Lerp(b, a, s) + (u * Mathf.Cos(r) + w * Mathf.Sin(r)) * (.22f * thin * Mathf.Sqrt(Mathf.Clamp01((1 - s) * 5))); wide[k] = .052f * Mathf.Sqrt(Mathf.Clamp01(s * 8)) * Mathf.Clamp01((1 - s) * 5 + .1f); } Ribbon(26, Kind.Ribbon, own + 20 + i * 7, end, .55f, .9f * on, .35f);
        }
        for (int i = 0; i < 6; i++)          // petals that ride along
        {
            float s = own * .37f + i * .381f + t * 1.7f; s -= Mathf.Floor(s); float r = i * 2.4f + t * 4, seen = S(0, .18f, s) * S(1, .82f, s) * on * (1 - end); Petal(Vector3.Lerp(a, b, s) + (u * Mathf.Cos(r) + w * Mathf.Sin(r)) * .27f, way, u * Mathf.Sin(r) - w * Mathf.Cos(r), .21f, .064f, -.2f, .5f, .3f, own + i, 0, seen, .90f, .12f);
        }
    }

    // ---------------------------------------------------------------- the small heal, when she heals herself

    /// <summary>The mote on its way: from the lantern in a high bow to the ally. a: 0..1.</summary>
    public static Vector3 MoteAt(Vector3 from, Vector3 to, float a, float own) { a = Mathf.Clamp01(a); float s = a * a * (3 - 2 * a); var side = Vector3.Cross(to - from, Vector3.up).normalized * (R(own) < .5f ? -.35f : .35f); return Vector3.Lerp(from, to, s) + (Vector3.up * .85f + side) * (4 * s * (1 - s) * Mathf.Min(1, .35f + .22f * (to - from).magnitude)); }
    public static void Mote(Vector3 from, Vector3 to, float own, float a)
    {
        float on = S(0, .12f, a), size = .085f * on; var at = MoteAt(from, to, a, own);
        for (int k = 0; k < 18; k++) { float s = k / 17f; line[k] = MoteAt(from, to, a - s * .42f, own); wide[k] = .062f * on * Taper(s); } Ribbon(18, Kind.Ribbon, own, 0, .5f, .9f, .5f);
        Haze(at, size * 3.4f, own, .66f, .42f); for (int i = 0; i < 3; i++) { float r = i * 2.094f + a * 5; Petal(at - Up * size, Up, Right * Mathf.Cos(r) + Near * Mathf.Sin(r), size * 2.3f, size * .75f, .55f, -.95f, .5f, own + i, 0, on, .55f, .15f); } Sign(at + Near * .06f, size * 1.0f, 0, own, on, .6f);
    }

    /// <summary>A flower of light opens. axis: where it looks; a: 0..1 (about 1 s): it opens in the first third, stands, and dissolves from the tips.</summary>
    public static void Flower(Vector3 at, Vector3 axis, float size, float own, float a, float strong = 1)
    {
        Vector3 u = Vector3.Cross(axis, Vector3.right).normalized, w = Vector3.Cross(axis, u); float gone = S(.52f, 1, a);
        Haze(at, size * 1.5f, own, .60f, .36f * strong * S(0, .22f, a) * S(1, .5f, a));
        for (int row = 0; row < 2; row++)
        {
            int n = row == 0 ? 7 : 5; float open = Over(S(.02f + .08f * row, .42f + .08f * row, a));
            for (int i = 0; i < n; i++) { float r = (i + row * .5f) * 6.283f / n + own + a * .35f; Petal(at, axis, u * Mathf.Cos(r) + w * Mathf.Sin(r), size * (row == 0 ? 1.08f : .70f) * (.25f + .75f * open), size * (row == 0 ? .30f : .22f), (row == 0 ? 1.25f : .72f) * open, .35f - .5f * (1 - open), .55f, own + i * 2.7f + row * 11, gone, strong * S(0, .15f, a), row == 0 ? .46f : .62f, .08f + .08f * row); }
        }
        Sign(at + axis * (size * .30f), size * .30f, a * .8f, own, strong * S(.10f, .35f, a) * S(.95f, .6f, a), .6f);
    }

    /// <summary>The light from above that shines on the healed ally: seconds it lasts, and how long before the mote arrives it begins, so that it stands when the flower opens.</summary>
    public const float ShineTime = 1.30f, ShineLead = .28f;
    /// <summary>Third Light on the ally: a slender shaft of light, much smaller than the beam of Return to Light, a soft pool of it on the floor, two ribbons that wind up. t: seconds.</summary>
    public static void Shine(Vector3 at, float own, float t)
    {
        float on = S(0, .20f, t), gone = S(.72f, ShineTime, t); if (t < 0 || gone >= 1) return;
        Pillar(at, .47f, own, t / .30f, gone, 1.05f * on, 3.4f); Card(Kind.Haze, at + Vector3.up * .03f, Right * .72f, Vector3.forward * .62f, own + 3, 0, .74f, .46f * S(.14f, .40f, t) * (1 - gone), 0, true);
        for (int i = 0; i < 2; i++) { for (int k = 0; k < 16; k++) { float s = k / 15f, a = i * Mathf.PI + own + t * 4.6f - s * 3.2f, high = Mathf.Lerp(.15f, 1.45f, S(.15f, 1.05f, t)); line[k] = at + Side(a) * (.42f - .06f * s) + Vector3.up * Mathf.Max(.05f, high - .75f * s); wide[k] = .050f * Taper(s); } Ribbon(16, Kind.Ribbon, own + i * 9, 0, .5f, .85f * S(.15f, .38f, t) * S(1.10f, .75f, t), .35f); }
    }

    // ---------------------------------------------------------------- Sanctuary

    public const float Wide = .92f, Rising = .62f, Falling = .70f, Linger = .30f;          // radius of the ring of petals; seconds it takes to rise and to go, and how long it is still seen after its end
    /// <summary>The other barriers that stand near the next one that is drawn: place, and in w how far each is there (0..1). Sanctuary empties the list again.</summary>
    public static readonly Vector4[] Others = new Vector4[8]; public static int Beside;
    static float Press(Vector3 at, int i) { float x = Others[i].x - at.x, z = Others[i].z - at.z; return Others[i].w * S(2.9f, 2.1f, Mathf.Sqrt(x * x + z * z)); }
    /// <summary>How much a petal with this root stands before a body, as we see it.</summary>
    static float Before(Vector3 root, float x, float z) => S(.80f, .35f, Mathf.Abs(root.x - x)) * S(.05f, .30f, z - root.z) * S(1.9f, 1.3f, z - root.z);

    /// <summary>The barrier: a crown of tall petals stands open around somebody, a row of small ones outside, her circle on the floor. Two that touch share the ground like two flowers side by side: each keeps a whole circle of its own, no petal stands inside the other one, and those before a body are low and clear. t: seconds since it began; left: seconds until it is over; struck: 1..0 after a blow from the side met.</summary>
    public static void Sanctuary(Vector3 at, float t, float left, float struck, Vector3 met, float own, bool strong = true)
    {
        float end = 1 - Mathf.Clamp01(left / Falling), turn = own + t * .16f, gone = S(.05f, 1, end), size = 1.78f, crowd = 0; int n = 8;
        for (int i = 0; i < Beside; i++) { float p = Press(at, i), x = Others[i].x - at.x, z = Others[i].z - at.z; crowd = Mathf.Max(crowd, p); size = Mathf.Min(size, Mathf.Lerp(1.78f, Mathf.Clamp(Mathf.Sqrt(x * x + z * z) * .5f / .74f, .98f, 1.78f), p)); }
        float slim = Mathf.Max(.80f, size / 1.78f);
        if (!Areas.Ready) Ground(Kind.Circle, at, size, -t * .10f + own, own, gone, S(0, .55f, t), 1, .45f * crowd);          // the common marker shows the real reach (HeroAreas); a second circle over it would only confuse
        if (t < .75f) Ground(Kind.Wave, at, 2.7f, own, own + 5, 0, Out(t / .75f), .9f * S(0, .10f, t));
        for (int half = 0; half < 2; half++)                    // first what stands behind, then what stands before the body
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < n; i++)
                {
                    float a = turn + (i + (row == half ? .5f : 0)) * 6.283f / n; var d = Side(a); bool front = Vector3.Dot(d, Near) > 0; if (front != (half == 1)) continue; bool inner = row == half;
                    float wait = .032f * (i * 3 % n) + (inner ? 0 : .10f), up = Over(Mathf.Clamp01((t - wait) / .42f)); if (t <= wait) continue; float hit = struck * Mathf.Max(0, Vector3.Dot(d, met));
                    var root = at + d * ((inner ? Wide * .86f : Wide * 1.02f) * slim) + Vector3.up * .01f; float here = 1, low = crowd > 0 ? crowd * Before(root, at.x, at.z) : 0;
                    for (int k = 0; k < Beside; k++) { float p = Press(at, k); if (p <= 0) continue; float x = Others[k].x - root.x, z = Others[k].z - root.z; here *= Mathf.Lerp(1, S(.02f, .34f, Mathf.Sqrt(x * x + z * z) - (root - at).magnitude), p); low = Mathf.Max(low, p * Before(root, Others[k].x, Others[k].z)); }
                    // it shoots up closed like a bud, opens a little too far, and stands
                    float lean = (inner ? .10f : .62f) - .75f * (1 - S(.05f, .42f, t - wait)) + .03f * Mathf.Sin(t * 1.7f + i * 2) + .22f * hit + 1.0f * end * end, high = (inner ? 1.12f : .58f) * up * (1 - (inner ? .58f : .35f) * low);
                    Petal(root, Vector3.up, d, high, inner ? .37f : .27f, lean, inner ? .42f : .55f, .42f, own + i * 1.7f + row * 9, gone, S(0, .14f, t - wait) * (front && inner ? .86f : 1) * here * (1 - .30f * low), (inner ? .0f : .16f) + .30f * hit, .06f + .22f * hit);
                }
        // the push: low petals run outwards over the floor
        if (t < .62f) for (int i = 0; i < 13; i++) { float a = i * .4833f + own * 2, u = Out(t / .62f); var d = Side(a); Petal(at + d * Mathf.Lerp(.55f, 2.05f + .25f * R(i + own), u), Vector3.up, d, .40f * S(0, .3f, t / .62f) * (.8f + .4f * R(i * 3 + own)), .15f, .55f, .75f, .5f, own + i * 5, S(.35f, 1, t / .62f), .95f, .40f, .05f); }
        Beside = 0;
    }

    // ---------------------------------------------------------------- the barrier

    public const float BarrierFall = .45f;          // seconds it takes to go
    /// <summary>A barrier of light: eight clear petals close like a bud around somebody and turn slowly, the near ones thin so that the body is seen. share: 0..1, so much of it is left; petal after petal is eaten away. left: seconds until it is gone.</summary>
    public static void Barrier(Vector3 at, float own, float t, float left, float share)
    {
        float on = S(0, .28f, t) * S(0, BarrierFall, left); if (on <= 0) return; const int n = 8; float turn = own + t * .55f, open = Over(S(0, .36f, t)), away = 1 - S(0, BarrierFall, left);
        Haze(at + Vector3.up * .75f - Near * .35f, 1.05f, own, .70f, .28f * on);
        Ground(Kind.Circle, at, .84f, own - t * .3f, own, 0, 1, .70f * on, 1);
        for (int half = 0; half < 2; half++) for (int i = 0; i < n; i++)          // first what stands behind, then what stands before the body
        {
            var d = Side(turn + i * 6.283f / n); bool front = Vector3.Dot(d, Near) > 0; if (front != (half == 1)) continue; float kept = Mathf.Clamp01(share * n - i);
            Petal(at + d * .50f + Vector3.up * .04f, Vector3.up, d, 1.55f * (.35f + .65f * open), .27f, .40f + .5f * away, -1.05f, .55f, own + i * 1.9f, (1 - kept) * .9f, kept > 0 ? on * (front ? .36f : .82f) : 0, .02f, .20f);
        }
    }

    /// <summary>Seconds the cleansing is seen.</summary>
    public const float CleanseTime = .95f;
    /// <summary>Something bad is taken off: three ribbons of light wind up a body from the feet and leave above the head.</summary>
    public static void Cleanse(Vector3 at, float own, float t)
    {
        float on = S(0, .14f, t) * S(CleanseTime, .45f, t); if (on <= 0) return;
        Ground(Kind.Wave, at, 1.25f, own, own + 2, 0, Out(t / .6f), .6f * on);
        Winding(at, at + Vector3.up * (.35f + 1.1f * Out(t / CleanseTime)), own, t * 1.5f, on);
    }

    // ---------------------------------------------------------------- Unbroken Vow

    public const float VowTime = 1.35f;
    /// <summary>A line of her health holds. line: 1 at 66 %, 2 at 33 %: the halo behind her has lost one ray or two. head: the middle of her head.</summary>
    public static void Vow(Vector3 at, Vector3 head, int line_, float own, float t)
    {
        Ground(Kind.Wave, at, 3.1f, own, own, 0, Out(t / .85f), S(0, .10f, t)); if (!Areas.Ready) Ground(Kind.Circle, at, 1.35f, own, own, S(.55f, 1.2f, t), S(0, .3f, t), .85f);
        if (t < .70f) for (int row = 0; row < 2; row++) for (int i = 0; i < 12; i++)
        {
            float a = (i + row * .5f) * .5236f + own, w = Mathf.Clamp01((t - .05f * row) / .62f), u = Out(w); var d = Side(a);
            Petal(at + d * Mathf.Lerp(.35f, (row == 0 ? 2.35f : 1.6f) + .3f * R(i + own), u) + Vector3.up * (.05f + .28f * row * (1 - w)), Vector3.up, d, (row == 0 ? .62f : .46f) * S(0, .28f, w) * (.85f + .3f * R(i * 3 + own)), .05f + .22f * S(0, .28f, w), .70f + .30f * u, .7f, .5f, own + i * 5 + row * 3, S(.38f, 1, w), S(0, .12f, w), .40f, .08f);
        }
        float open = Over(S(0, .34f, t)); Haze(head - Near * .30f, .95f, own, .48f, .34f * S(0, .22f, t) * S(VowTime, .8f, t));
        Card(Kind.Halo, head - Near * .32f + Up * .10f, Right * ((.84f + .08f * line_) * (.55f + .45f * open)), Up * ((.84f + .08f * line_) * (.55f + .45f * open)), own, S(.80f, VowTime, t), S(0, .32f, t), 1, line_);
    }

    // ---------------------------------------------------------------- Return to Light

    /// <summary>Seconds: the beam has reached the body; the body is in the sky; it falls; it lands; it gets up; everything is over.</summary>
    public const float Reach = .42f, Aloft = 1.12f, Falls = 1.32f, Lands = 1.60f, Stands = 2.02f, Done = 2.50f, Sky = 6.2f;
    /// <summary>How high the body is, metres.</summary>
    public static float Height(float t) { if (t < Reach - .06f) return 0; if (t < Aloft) { float u = Mathf.InverseLerp(Reach - .06f, Aloft, t); return Sky * (.10f * u + .90f * u * u * u); } if (t < Falls) return Sky; float f = Mathf.InverseLerp(Falls, Lands, t); return Sky * (1 - Mathf.Pow(f, 1.35f)); }

    /// <summary>The whole way of a fallen ally: the beam comes down, takes the body up, lets it fall, petals open where it lands. body: middle of the body now.</summary>
    public static void Return(Vector3 at, Vector3 body, float own, float t)
    {
        float close = S(Falls + .02f, Lands + .40f, t); Pillar(at, 1.02f, own, t / Reach, close, .92f * S(0, .16f, t) * (1 - .35f * S(Aloft, Falls, t)));
        Ground(Kind.Circle, at, 1.55f, own + t * .12f, own, S(Lands + .35f, Done, t), S(.18f, .75f, t), S(.15f, .4f, t)); Card(Kind.Haze, at + Vector3.up * .08f, Right * 1.25f, Vector3.forward * 1.1f, own + 3, 0, .80f, .52f * S(.20f, .55f, t) * S(Lands + .2f, Falls, t), 0, true);
        if (t > Reach - .1f && t < Aloft + .12f) Winding(at, body, own, t, S(Reach - .1f, Reach + .2f, t) * S(Aloft + .12f, Aloft - .15f, t));
        if (t > Falls && t < Lands + .30f)                          // the fall: a bud of light around the body, broad ribbons above it
        {
            float on = S(Falls, Falls + .10f, t), gone = S(Lands - .02f, Lands + .30f, t), long_ = Mathf.Min(Sky - body.y + .4f, 3.2f);
            for (int i = 0; i < 4; i++)
            {
                for (int k = 0; k < 18; k++) { float s = k / 17f, a = i * 1.571f + own + s * 2.6f, r = .30f + .16f * s; line[k] = body + Vector3.down * .35f + Side(a) * (i == 0 ? .05f : r) + Vector3.up * (long_ * s * (i == 0 ? 1 : .72f)); wide[k] = (i == 0 ? .30f : .13f) * Taper(s); }
                Ribbon(18, Kind.Ribbon, own + i * 5, gone, .5f, on * (i == 0 ? .62f : .9f), .7f);
            }
        }
        if (t > Lands - .02f) { float u = t - Lands + .02f; Ground(Kind.Wave, at, 2.9f, own, own + 8, 0, Out(u / .80f), .95f * S(0, .10f, u)); Lotus(at, .62f, own, Mathf.Clamp01(u / .85f)); }
    }

    /// <summary>The short form for somebody who still stands: a narrower, fainter beam, a flower opens around the feet. About 1.3 s.</summary>
    public const float GraceTime = 1.35f;
    public static void Grace(Vector3 at, float own, float t)
    {
        Pillar(at, .66f, own, t / .34f, S(.62f, 1.15f, t), .66f * S(0, .16f, t)); Ground(Kind.Circle, at, 1.25f, own, own, S(.8f, GraceTime, t), S(.10f, .55f, t), S(.1f, .3f, t));
        if (t > .22f) { float u = Mathf.Clamp01((t - .22f) / 1.05f); Lotus(at, .56f, own, u); Winding(at, at + Vector3.up * .8f, own, t, S(0, .2f, u) * S(1, .55f, u)); }
    }

    /// <summary>The great beam: one veil behind the body, a faint one before it. come: 0..1 it falls; close: 0..1 it gets thin and goes; tall: a shorter one fades out towards its upper end.</summary>
    static void Pillar(Vector3 at, float broad, float own, float come, float close, float strong, float tall = 8.2f)
    {
        if (close >= 1) return; float low = tall * (1 - Out(come)) - .9f; bool brief = tall < 8; const int n = 14; broad *= 1 - .72f * close; strong *= 1 - close;
        for (int v = 0; v < 2; v++)
        {
            float part = v == 0 ? 1 : .34f; if (strong * part <= .004f || !Fits(n * 3)) return; int first = points; var mid = at + new Vector3(0, 0, v == 0 ? .38f : -.42f);
            for (int i = 0; i < n; i++)
            {
                float s = i / (n - 1f), h = tall * s * (.35f + .65f * s), w = broad * (1 + .10f * h) * (1 + .22f * Mathf.Exp(-h * 3)); 
                for (int k = -1; k < 2; k++) Put(mid + new Vector3(w * k, h - (k == 0 && i == 0 ? .10f : 0), 0), h, k, Kind.Beam, own + v * 13, low, 0, strong * part * (brief ? S(1, .30f, s) : 1), 0);
                if (i > 0) { int q = first + i * 3; Four(q - 3, q - 2, q, q + 1); Four(q - 2, q - 1, q + 1, q + 2); }
            }
        }
    }

    /// <summary>Three ribbons wind up around a body.</summary>
    static void Winding(Vector3 at, Vector3 body, float own, float t, float strong)
    {
        float low = Mathf.Max(.05f, body.y - 1.0f);
        for (int i = 0; i < 3; i++) { for (int k = 0; k < 22; k++) { float s = k / 21f, a = i * 2.094f + own + t * 4.2f - s * 3.6f, r = .62f - .16f * s; line[k] = new Vector3(at.x, low, at.z) + Side(a) * r + Vector3.up * (1.75f * (1 - s) + .12f * i); wide[k] = .085f * Taper(s); } Ribbon(22, Kind.Ribbon, own + i * 9, 0, .45f, strong * .9f, .4f); }
    }

    /// <summary>Petals open flat around the feet. a: 0..1.</summary>
    static void Lotus(Vector3 at, float size, float own, float a)
    {
        float open = Over(S(0, .40f, a)), gone = S(.45f, 1, a);
        for (int half = 0; half < 2; half++) for (int i = 0; i < 9; i++) { float r = i * .698f + own; var d = Side(r); if (Vector3.Dot(d, Near) > 0 != (half == 1)) continue; Petal(at + d * (.22f + .16f * open) + Vector3.up * .02f, Vector3.up, d, size * (.3f + .7f * open) * (i % 2 == 0 ? 1 : .8f), size * .30f, .25f + .85f * open, .30f, .5f, own + i * 2.3f, gone, S(0, .12f, a), .34f, .10f); }
    }

    // ---------------------------------------------------------------- the light that stays

    /// <summary>The white effect of the buff: a soft outline behind the body, a thin circle at the feet, one ribbon goes slowly around. t: seconds it lasts already; left: seconds left.</summary>
    public static void Blessed(Vector3 at, float high, float own, float t, float left)
    {
        float on = S(0, .5f, t) * S(0, .6f, left), breath = .92f + .08f * Mathf.Sin(t * 2.2f); if (on <= 0) return;
        Ground(Kind.Circle, at, .74f, own + t * .3f, own, 0, 1, .75f * on, 1); var foot = at + new Vector3(0, .10f, .22f); Vector3 x = Right * .74f, y = Up * (high * .74f);
        if (Fits(4)) { int q = points; for (int k = 0; k < 4; k++) Put(foot + x * (k % 2 * 2 - 1) + y * (k / 2 * 1.36f), k / 2, k % 2 * 2 - 1, Kind.Aura, own, 0, 0, on * breath, 0); Four(q, q + 1, q + 2, q + 3); }
        for (int k = 0; k < 18; k++) { float s = k / 17f, a = own + t * 1.9f - s * 2.9f; line[k] = at + Side(a) * .50f + Vector3.up * (high * (.42f + .10f * Mathf.Sin(t * .9f + own)) + .16f * Mathf.Sin(a * 2)); wide[k] = .050f * Taper(s); } Ribbon(18, Kind.Ribbon, own + 4, 0, .5f, .85f * on, .3f);
    }
}
