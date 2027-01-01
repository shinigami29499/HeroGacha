using UnityEngine;

/// <summary>The shapes and the timing of Celeste's light, without any object of the scene: every effect is a function of its age that lays petals, ribbons, feathers and circles into one list of points.
/// Holy.cs counts the ages and draws the list as one mesh with Holy.shader. Because nothing here needs Unity to run, it can also be drawn and measured outside of it.
/// Rules: everything swells and fades (never less than .1 s), nothing blinks; every shape is a petal, a feather or a soft veil, no plain rings and no straight thin lines.</summary>
public static partial class HolyArt
{
    /// <summary>One point. a: x along, y across, z kind, w own number; b: x burnt away, y light on it, z strength, w extra (see Holy.shader).</summary>
    public struct Point { public Vector3 at; public Vector4 a, b; }
    enum Kind { Ribbon, Petal, Circle, Wave, Sign, Halo, Haze, Beam, Feather, Aura, Stream, Spark, Sixths, Flask, OldSixths, OldStream, OldSign }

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

    static void Put(Vector3 at, float x, float y, Kind kind, float own, float gone, float light, float strong, float extra) => Points[points++] = new Point { at = at, a = new Vector4(x, y, (float)kind, kind >= Kind.OldSixths ? own + tone * 100 : own), b = new Vector4(gone, light, strong, extra) };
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

    const int Rows = 9, Cols = 5;
    /// <summary>One petal: a bent shell that starts at its root, rises along up and leans towards out. lean, curl: radians at the root and how much more at the tip; cup: how hollow it is; full: 0 clear like glass, 1 solid.</summary>
    static void Petal(Vector3 root, Vector3 up, Vector3 out_, float high, float broad, float lean, float curl, float cup, float own, float gone, float strong, float full, float light = 0)
    {
        if (strong <= .004f || gone >= 1 || high < .004f || !Fits(Rows * Cols)) return; int first = points; var side = Vector3.Cross(up, out_); var at = root;
        for (int i = 0; i < Rows; i++)
        {
            float u = i / (Rows - 1f), s = u * (1.45f - .45f * u), last = i == 0 ? 0 : (i - 1) / (Rows - 1f), step = s - last * (1.45f - .45f * last), a = lean + curl * s, c = Mathf.Cos(a), d = Mathf.Sin(a); Vector3 go = up * c + out_ * d, face = out_ * c - up * d; at += go * (high * step);          // the rows stand closer at the tip, so that it is round
            float e = Mathf.Max(0, (s - .42f) / .58f), w = broad * Mathf.Lerp(.40f, 1, S(0, .42f, s)) * Mathf.Max(0, 1 - e * e);
            for (int k = 0; k < Cols; k++)
            {
                float y = k / (Cols - 1f) * 2 - 1; var n = (face + side * (y * cup * 1.6f)).normalized; Put(at + side * (y * w) - face * (cup * w * (y * y - .35f)), s, y, Kind.Petal, own, gone, Mathf.Clamp01(Lit(-n) * .75f + .25f * s + light), strong, full);
                if (i > 0 && k > 0) { int q = points - 1; Four(q - Cols - 1, q - Cols, q - 1, q); }
            }
        }
    }

    // ---------------------------------------------------------------- loose things: feathers, small petals, motes

    struct Flake { public Vector3 at, way; public float age, life, size, spin, own, sway; public int kind; }          // kind: 0 feather, 1 petal, 2 mote
    static readonly Flake[] flakes = new Flake[200]; static float dice = 1, clock;
    static float Dice(float a, float b) { dice = (dice + 1.37f) % 9973; return a + (b - a) * R(dice); }

    static void Drop(int kind, Vector3 at, Vector3 way, float size, float life)
    {
        for (int i = 0; i < flakes.Length; i++) if (flakes[i].life <= 0) { flakes[i] = new Flake { at = at, way = way, size = size, life = life, spin = Dice(-2.2f, 2.2f), own = Dice(0, 40) + (kind == 3 ? tone * 100 : 0), sway = Dice(0, 6.28f), kind = kind }; return; }          // full: this one is left out, cutting another off would be seen
    }
    /// <summary>Some of them leave a place in all directions.</summary>
    public static void Scatter(Vector3 at, Vector3 way, int feathers, int petals, int motes, float wild, float spread, float life = 1.1f)
    {
        motes = Mathf.RoundToInt(motes * Quality.Now.rich); int n = feathers + petals + motes; for (int i = 0; i < n; i++)
        {
            float a = Dice(0, 6.283f), r = Dice(.3f, 1); var d = Side(a) * r + Vector3.up * Dice(-.1f, .9f); int kind = i < feathers ? 0 : i < feathers + petals ? 1 : gilt ? 3 : 2;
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
            else if (f.kind == 2) Sign(f.at, f.size, 0, f.own, strong, .5f); else Card(Kind.OldSign, f.at, Right * f.size, Up * f.size, f.own, 0, .5f, strong);
        }
    }

    // ---------------------------------------------------------------- the attack

    /// <summary>Her shot, for one picture: a small bottle that turns over in the air, a trail of vapour and drops behind it. size: about .16; t: seconds it flies.</summary>
    public static void Bolt(Vector3 at, Vector3 way, float size, float own, float t)
    {
        float big = size * S(0, .08f, t), tail = Mathf.Min(1, t * 6); var u = Vector3.Cross(way, Near); u = u.sqrMagnitude > .001f ? u.normalized : Right; const int n = 12;
        for (int k = 0; k < n; k++) { float s = k / (n - 1f), back = 1 - s; line[k] = at - way * (big * 7.0f * back * tail) + u * (big * .45f * back * Mathf.Sin(back * 6 - t * 9 + own)); wide[k] = big * .55f * S(0, .7f, s) + .004f; } Ribbon(n, Kind.Ribbon, own, 0, 0, .95f, .2f);
        for (int i = 0; i < 3; i++) { float back = (i + 1 + Mathf.Repeat(t * 5, 1)) * 1.5f; Sign(at - way * (big * back * tail) + u * (big * .5f * Mathf.Sin(i * 2.4f + own)), big * (.55f - .11f * i), i * 2, own + i, .9f); }
        Flask(at + Near * (big * .8f), big * 1.9f, own - t * 13 * Mathf.Sign(way.x + .001f), own, 1, .75f);
    }
    /// <summary>Her bottle, turned by so much in the picture.</summary>
    static void Flask(Vector3 at, float size, float turn, float own, float strong, float full) { float c = Mathf.Cos(turn), s = Mathf.Sin(turn); Card(Kind.Flask, at, (Right * c + Up * s) * size, (Up * c - Right * s) * size, own, 0, full, strong); }
    /// <summary>A splash of the brew, longer along one way than across it.</summary>
    static void Splash(Vector3 at, Vector3 way, float long_, float across, float own, float strong)
    {
        var x = Right * Vector3.Dot(way, Right) + Up * Vector3.Dot(way, Up); x = x.sqrMagnitude > .001f ? x.normalized : Right; Card(Kind.Sign, at, x * long_, Vector3.Cross(Near, x) * across, own, 0, .3f, strong);
    }

    /// <summary>Seconds a hit of the bolt is seen.</summary>
    public const float HitTime = .46f;
    /// <summary>The bottle has met somebody: it bursts into a splash and a puff of vapour, thin jets of light fly on behind the body, a short ring runs over the floor. at: the place of contact; away: where the bolt flew; floor: the feet of the one who was hit; t: seconds since then.</summary>
    public static void Hit(Vector3 at, Vector3 away, Vector3 floor, float size, float own, float t)
    {
        float open = Out(t / .16f), fade = S(HitTime * .62f, .10f, t); var over = Vector3.Cross(away, Near); over = over.sqrMagnitude > .001f ? over.normalized : Up;
        if (floor.y < at.y - .2f) Ring(floor, size * 1.15f, own, t / HitTime, .6f);
        for (int i = 0; i < 5; i++)
        {
            float q = (i - 2) / 2f + .22f * (R(own + i * 7) - .5f), far = size * (1.75f - .75f * Mathf.Abs(q)) * (.75f + .4f * R(own + i * 3)), root = Mathf.Lerp(.10f * size, far * .92f, S(.07f, HitTime * .92f, t)), tip = root + (far - root) * open; var go = (away + over * (q * .85f)).normalized;
            for (int k = 0; k < 7; k++) { float x = k / 6f, d = Mathf.Lerp(root, tip, x); line[k] = at + go * d - over * (q * .30f * d * d / Mathf.Max(.1f, far)) + Near * .05f; wide[k] = size * (.050f + .03f * R(own + i * 11)) * S(0, .80f, x) * S(1.12f, .82f, x) + .002f; }
            Stream(7, own + i * 5, 0, .96f * S(HitTime, HitTime * .72f, t), null);
        }
        Haze(at + Near * .10f, size * (.35f + .55f * open), own, .55f, .85f * fade); Splash(at + Near * .14f, away, size * (.30f + .34f * open), size * (.28f + .16f * open) * (.35f + .65f * fade), own, fade);
        for (int i = 0; i < 4; i++) { float a = own + i * 1.7f; var go = Right * Mathf.Cos(a) + Up * Mathf.Sin(a); Petal(at + go * (size * .8f * open) + Near * .18f, go, Near, size * .46f, size * .16f, 0, .3f, .2f, own + i, S(.2f, HitTime, t), fade, 1); }
    }

    // ---------------------------------------------------------------- the heal

    /// <summary>Seconds: the beam has reached the body, which is when the heal counts; it begins to go; it is gone.</summary>
    public const float HealLands = .30f, HealHolds = .72f, HealTime = 1.30f;
    /// <summary>Every heal of hers that shows on somebody: her bottle tips over above the one who is healed and pours, vapour wells up round the body, leaves wind up it, a ring of herbs lies round the feet. No beam from above and no light (owner, 31 December 2026: nature, not holy). great: broader. t: seconds.</summary>
    public static void Heal(Vector3 at, float own, float t, bool great)
    {
        if (t >= HealTime) return; float wider = great ? 1.25f : 1, met = S(HealLands - .10f, HealLands + .14f, t), gone = S(HealTime - .42f, HealTime, t);
        // the bottle: it appears above the head, tips and pours until the heal counts, then fades
        float there = S(0, .08f, t) * S(HealLands + .28f, HealLands + .06f, t); var high = at + Vector3.up * 2.05f + Right * .22f;
        Flask(high + Near * .2f, .24f * wider * (.7f + .3f * Over(t / .16f)), 1.0f + 1.25f * S(.04f, .22f, t), own, there, .8f * (1 - S(.1f, HealLands + .2f, t)));
        for (int k = 0; k < (great ? 16 : 11); k++)          // the pour: drops that fall from its mouth over the body
        {
            float q = (t - .10f - .028f * k) / (.24f + .06f * R(own + k)); if (q <= 0 || q >= 1) continue;
            var p = high + new Vector3(-.22f - .30f * q * R(own + k * 3) + .10f * (R(own + k * 7) - .5f), -.05f - 1.25f * q * q, 0); Sign(p + Near * .25f, .045f + .035f * R(own + k * 5), k, own + k, S(1, .75f, q), .3f);
        }
        Plume(at + Vector3.forward * .24f, .62f * wider, 1.7f, own, t - HealLands + .14f, .90f * (1 - gone)); Plume(at - Vector3.forward * .28f, .52f * wider, .75f, own + 17, t - HealLands + .06f, .60f * (1 - gone));
        // leaves wind up round the body; at the height of the head they are at its sides
        for (int k = 0; k < (great ? 14 : 10); k++)
        {
            float q = (t - HealLands + .12f - .040f * k) / .80f; if (q <= 0 || q >= 1) continue;
            float a = own + k * 2.39f + q * 4.5f, far = wider * (.52f - .12f * q), h = .08f + 1.55f * Out(q); var p = at + Side(a) * far + Vector3.up * h; if (p.z < at.z && h > .9f) p.x += p.x < at.x ? -.16f : .16f;
            var go = (Right * -Mathf.Sin(a) + Up * (.55f + .3f * Mathf.Sin(k))).normalized; Petal(p, go, Near, .21f * wider, .070f * wider, -.1f, .35f, .25f, own + k, 0, S(0, .15f, q) * S(1, .7f, q), 1, .2f * (k % 3));
        }
        float ring = t - HealLands + .08f; if (ring > 0) Ground(Kind.Circle, at, .85f * wider * (.7f + .3f * Out(ring / .3f)), own + ring * .8f, own, S(.55f, 1.0f, ring), S(0, .25f, ring), S(0, .1f, ring), 1);
        Card(Kind.Haze, at + Vector3.up * .03f, Right * .75f * wider, Vector3.forward * .65f * wider, own + 3, 0, .55f, .60f * met * (1 - gone), 0, true);
    }
    /// <summary>A plume of vapour that wells up from the floor. broad: half its width, tall: metres; t: seconds since it began.</summary>
    static void Plume(Vector3 at, float broad, float tall, float own, float t, float strong)
    {
        if (t <= 0 || strong <= .004f) return; const int n = 9; if (!Fits(n * 3)) return; int first = points; float come = Out(t / .34f), go = S(.45f, 1.1f, t);
        for (int i = 0; i < n; i++)
        {
            float s = i / (n - 1f), w = broad * (.75f + .35f * Mathf.Sin(Mathf.PI * s));
            for (int k = -1; k < 2; k++) Put(at + new Vector3(w * k + .10f * Mathf.Sin(s * 4 + t * 3 + own), tall * s * (.45f + .55f * come), 0), s, k, Kind.Beam, own, go * .7f, 0, strong * come, 0);
            if (i > 0) { int q = first + i * 3; Four(q - 3, q - 2, q, q + 1); Four(q - 2, q - 1, q + 1, q + 2); }
        }
    }

    /// <summary>A round, full band along the line, turned to us: its last point is the round head, the width runs out at its first one. soft: 1 the column of the heal.</summary>
    static void Stream(int n, float own, float soft, float strong, System.Func<float, float> fade)
    {
        const float More = 1.5f; if (!Fits(n * 3)) return; int first = points; float all = 0, done = 0, w = Mathf.Max(.02f, wide[n - 1]); var side = Vector3.zero;          // More: room for the glow beside it, as in the shader
        for (int i = 1; i < n; i++) all += (line[i] - line[i - 1]).magnitude; var on = (line[n - 1] - line[n - 2]).normalized * (w * .5f);
        for (int i = 0; i < n; i++)
        {
            if (i > 0) done += (line[i] - line[i - 1]).magnitude; var go = line[i < n - 1 ? i + 1 : i] - line[i > 0 ? i - 1 : 0]; var s = Vector3.Cross(go, Near); if (s.sqrMagnitude > 1e-9f) { s = s.normalized; if (i > 0 && Vector3.Dot(s, side) < 0) s = -s; side = s; }
            float end = (all - done) / w + .5f; var p = line[i] + (i == n - 1 ? on : Vector3.zero); if (i == n - 1) end = 0; float shown = strong * (fade == null ? 1 : fade(line[i].y));
            for (int k = -1; k < 2; k++) Put(p + side * (wide[i] * More * k), end, k, gilt ? Kind.OldStream : Kind.Stream, own, 0, soft, shown, 0);
            if (i > 0) { int q = first + i * 3; Four(q - 3, q - 2, q, q + 1); Four(q - 2, q - 1, q + 1, q + 2); }
        }
    }

    // ---------------------------------------------------------------- Sanctuary

    public const float Falling = .45f, Linger = .30f;          // seconds it takes to go, and how long it is still seen after its end
    /// <summary>The other barriers that stand near the next one that is drawn: place, and in w how far each is there (0..1). Sanctuary empties the list again.</summary>
    public static readonly Vector4[] Others = new Vector4[8]; public static int Beside;

    /// <summary>The barrier: five broad petals stand round somebody, high behind the body and lower beside it, open in front, so that it stays free; as they open, one ring runs over the floor as far as the push. Where two touch, no petal stands inside the other one. t: seconds since it began; left: seconds until it is over; struck: 1..0 after a blow from the side met.</summary>
    public static void Sanctuary(Vector3 at, float t, float left, float struck, Vector3 met, float own)
    {
        const int n = 7; float end = 1 - Mathf.Clamp01(left / Falling), gone = S(.05f, 1, end); Ground(Kind.Haze, at, 1.25f, own, own, gone, 0, .55f * S(0, .25f, t), 1); Ring(at, 1.4f, own, t / .45f, 1);
        for (int half = 0; half < 2; half++)                    // first what stands behind, then what stands before the body
            for (int i = 0; i < n; i++)
            {
                if (i is 3 or 4) continue;          // the two before the body would look like loose scraps
                float a = 1.5708f + i * 6.283f / n; var d = Side(a); float before = -d.z; if (before > 0 != (half == 1)) continue;          // the first one stands straight behind; before: 1 on our side, -1 behind
                float low = .5f + .5f * before, wait = .012f * (i * 3 % n), up = Over(Mathf.Clamp01((t - wait) / .26f)), hit = struck * Mathf.Max(0, Vector3.Dot(d, met)); if (t <= wait) continue;
                var root = at + d * .42f + Vector3.up * .01f; float here = 1; for (int k = 0; k < Beside; k++) { float x = Others[k].x - root.x, z = Others[k].z - root.z; here *= Mathf.Lerp(1, S(.45f, .75f, Mathf.Sqrt(x * x + z * z)), Others[k].w); }
                float lean = Mathf.Lerp(.16f, .70f, low) - .9f * (1 - S(0, .24f, t - wait)) + .02f * Mathf.Sin(t * 1.7f + i * 2) + .20f * hit + .7f * end * end;
                Petal(root, Vector3.up, d, Mathf.Lerp(.90f, .38f, low) * up, Mathf.Lerp(.29f, .24f, low), lean, Mathf.Lerp(.62f, .34f, low), .34f, own + i * 1.7f, gone, S(0, .10f, t - wait) * here, .10f + .35f * hit, .05f + .25f * hit);
            }
        Beside = 0;
    }

    /// <summary>One ring of light runs over the floor and stops at reach, metres: her push. a: 0..1.</summary>
    static void Ring(Vector3 at, float reach, float own, float a, float strong) { if (a > 0 && a < 1) Ground(Kind.Wave, at, reach / .94f, own, own, 0, Out(a), strong * S(0, .06f, a), reach / .94f); }

    // ---------------------------------------------------------------- Herb Screen

    /// <summary>Seconds the leaves of Herb Screen are seen when it begins; after that the sign of the defense stacks tells it.</summary>
    public const float ScreenTime = 1.05f;
    /// <summary>Herb Screen on one hero: six narrow leaves rise round the body, turn once a little way about it and let go. No ring on the floor, because it pushes nobody and has no reach. It is on all heroes at once, so it stays low and short and the bodies stay free.</summary>
    public static void Screen(Vector3 at, float own, float t)
    {
        const int n = 6; float gone = S(.55f, ScreenTime, t);
        for (int half = 0; half < 2; half++) for (int i = 0; i < n; i++)
        {
            float a = own + i * 6.283f / n + 1.3f * Out(t / ScreenTime), wait = .02f * i; var d = Side(a); if (d.z < 0 != (half == 1) || t <= wait) continue;          // first what stands behind the body
            Petal(at + d * .46f + Vector3.up * (.04f + .34f * Out(t / ScreenTime)), Vector3.up, d, .46f * Over((t - wait) / .24f), .15f, .12f + .5f * gone, .30f, .34f, own + i * 1.7f, gone, S(0, .10f, t - wait), .12f, .06f);
        }
    }

    // ---------------------------------------------------------------- the barrier

    static bool gilt;          // what is laid just now belongs to the barrier of another hero: drawn as before (Holy.shader, Old)
    public const int Iced = 1, Steeled = 2; static int tone;          // its colour: 0 light, ice, steel. Goes to the shader in the hundreds of the own number
    /// <summary>Motes that leave the barrier of another hero than the healer.</summary>
    public static void Motes(Vector3 at, Vector3 way, int motes, float wild, float spread, float life, int colour = 0) { gilt = true; tone = colour; Scatter(at, way, 0, 0, motes, wild, spread, life); gilt = false; tone = 0; }
    public const float BarrierFall = .45f; public const int Sixths = 6;          // seconds it takes to go; parts of the ring
    const float Round = .44f, Waist = .55f;          // radius of the ring round a body and how high it hangs, metres
    static readonly Vector3 Back = Vector3.forward;          // away from the camera, on the floor: a ring laid with Right and Back lies flat round a body, which hides its far side
    /// <summary>The middle of the part k of the ring round whoever stands here; the first one is right of the far side, then clockwise.</summary>
    public static Vector3 Sixth(Vector3 feet, int k) { float a = (k + .5f) * 6.283f / Sixths; return feet + Vector3.up * Waist + (Right * Mathf.Sin(a) + Back * Mathf.Cos(a)) * Round; }
    /// <summary>A barrier of light: a ring round the body, never a halo behind the head (owner, 29 December 2026: "maybe move the halo b2 her into the staff. she is a human after all"). It forms from the head of her staff: a band of light flies from there and opens into the ring.
    /// Each of its six parts is a sixth of the barrier; what is used up goes part by part and leaves a faint line. feet: where the body stands; staff: the head of her staff; share: 0..1, so much of it is left; struck: 1..0 after a blow took some of it; left: seconds until it is gone.</summary>
    public static void Barrier(Vector3 feet, Vector3 staff, float own, float t, float left, float share, float struck, bool herbs = true, int colour = 0)
    {
        float on = S(0, .10f, t) * S(0, BarrierFall, left); if (on <= 0) return; var middle = feet + Vector3.up * Waist;
        gilt = !herbs; tone = colour; Gathers(staff, middle, own, t); gilt = false;
        float open = Over(Mathf.Max(0, t - .12f) / .30f), size = Round * 1.35f * (.25f + .75f * open) * (1 + .06f * struck);
        if (colour == Iced)          // Isveig's barrier is ice: a shard stands for every sixth that is left
            for (int k = 0; k < Sixths && k < share * Sixths - .001f; k++)
            {
                var p = Sixth(feet, k); float high = .46f * open * (k % 2 == 0 ? 1 : .72f); line[0] = p - Vector3.up * .20f; line[1] = p - Vector3.up * .02f; line[2] = p + Vector3.up * high; wide[0] = wide[2] = 0; wide[1] = .11f * open;
                gilt = true; Stream(3, own + k * 7, Mathf.Max(.25f, struck), on, null); gilt = false;
            }
        Card(herbs ? Kind.Sixths : Kind.OldSixths, middle, Right * size, Back * size, own, 1 - S(0, BarrierFall, left), Mathf.Max(struck, S(.46f, .18f, t)), on * S(.08f, .20f, t), share); tone = 0;
    }
    /// <summary>Her light on its way from the head of the staff to the place where it takes its shape, in the first third of a second.</summary>
    static void Gathers(Vector3 from, Vector3 to, float own, float t)
    {
        float head = Out(t / .18f), tail = S(.08f, .32f, t); if (head - tail <= .03f) return; const int n = 10;
        for (int k = 0; k < n; k++) { float s = k / (n - 1f), q = Mathf.Lerp(tail, head, s); line[k] = Vector3.Lerp(from, to, q) + Vector3.up * (.22f * Mathf.Sin(q * Mathf.PI)); wide[k] = .060f * S(0, .8f, s); }
        Stream(n, own + 3, 0, .96f, null);
    }

    /// <summary>Seconds the cleansing is seen.</summary>
    public const float CleanseTime = .95f;
    /// <summary>Something bad is taken off: three ribbons of light wind up a body from the feet and leave above the head.</summary>
    public static void Cleanse(Vector3 at, float own, float t)
    {
        float on = S(0, .14f, t) * S(CleanseTime, .45f, t); if (on <= 0) return;
        Ring(at, .75f, own, t / .5f, .8f);
        Winding(at, at + Vector3.up * (.35f + 1.1f * Out(t / CleanseTime)), own, t * 1.5f, on);
    }

    // ---------------------------------------------------------------- Unbroken Vow

    public const float VowTime = 1.10f, VowWide = Sizes.Small;
    /// <summary>A line of her health holds. line: 1 at 66 %, 2 at 33 %: she drinks: her bottle shows over her head, a wreath of herbs rises round her body from the floor and has lost a leaf or three, vapour wells up; a ring runs over the floor as far as the push. It comes down from the head of her staff.</summary>
    public static void Vow(Vector3 at, Vector3 staff, int line_, float own, float t)
    {
        Ring(at, VowWide, own, t / .5f, 1); float size = (.72f + .06f * line_) * (.55f + .45f * Over(t / .22f)); var middle = at + Vector3.up * (.12f + (Waist - .12f) * Out(t / .30f));
        Gathers(staff, middle, own, t);
        Card(Kind.Halo, middle, Right * size, Back * size, own, S(.70f, VowTime, t), S(0, .2f, t), S(0, .06f, t), line_);
        float there = S(0, .06f, t) * S(.55f, .30f, t); Flask(at + Vector3.up * (1.95f + .10f * Out(t / .2f)) + Near * .25f, .24f * Over(t / .18f), .25f * Mathf.Sin(t * 30) * S(.3f, 0, t), own, there, .8f * S(.45f, .1f, t)); Plume(at + Vector3.forward * .25f, .75f, 1.5f, own, t - .08f, .85f * S(VowTime, .6f, t));
    }

    /// <summary>Seconds one of the pushes after the vow is seen, and her step from one place to another.</summary>
    public const float PulseTime = .42f, BlinkTime = .50f;
    /// <summary>One of the pushes after the vow: a ring of vapour runs out as far as it reaches, a puff bursts low before her. number: 1 to 3.</summary>
    public static void Pulse(Vector3 at, int number, float reach, float own, float t)
    {
        Ring(at, reach, own + number, t / PulseTime, 1); float on = S(0, .04f, t) * S(.30f, .08f, t); Haze(at + Vector3.up * .45f - Near * .3f, .45f + .55f * Out(t / .25f), own, .55f, .85f * on);
    }
    /// <summary>She is gone from one place and stands at another: a puff of vapour stays where she was, a trail of it flies over, another puff opens where she is. from, to: on the floor.</summary>
    public static void Blink(Vector3 from, Vector3 to, float own, float t)
    {
        float shut = S(0, .20f, t), open = S(.14f, .24f, t), off = S(BlinkTime, .26f, t); var up = Vector3.up; var way = to - from;
        if (shut < 1) Haze(from + up * .65f, .55f + .45f * shut, own, .45f, S(0, .04f, t) * (1 - shut)); if (open > 0) Haze(to + up * .65f, .40f + .55f * open, own + 5, .60f, off * open);
        float head = Out((t - .04f) / .20f), tail = S(.10f, .40f, t); const int n = 14; if (head - tail > .03f) { for (int k = 0; k < n; k++) { float s = k / (n - 1f), q = Mathf.Lerp(tail, head, s); line[k] = from + way * q + up * (.60f + .22f * Mathf.Sin(q * Mathf.PI)); wide[k] = .12f * S(0, .8f, s); } Ribbon(n, Kind.Ribbon, own + 3, 0, 0, .9f, .2f); }
        Ring(to, .8f, own, (t - .16f) / .30f, .9f);
    }

    // ---------------------------------------------------------------- Return to Light

    /// <summary>Seconds from the touch of the floor until the body stands, for every hero, whatever its landing looks like (owner, 27 December 2026: "around 0.75 for landing").</summary>
    public const float Landing = .75f;
    /// <summary>Seconds: the beam has reached the body; the body hangs in it; it comes down; it lands; it stands; everything is over. Sky: metres its feet hang above the floor, so low that it stays in the picture and near its place.</summary>
    public const float Reach = .42f, Aloft = 1.05f, Falls = 1.30f, Lands = 1.62f, Stands = Lands + Landing, Done = Stands + .45f, Sky = .95f;
    /// <summary>How high the body is, metres.</summary>
    public static float Height(float t) { if (t < Reach - .06f) return 0; if (t < Falls) return Sky * (S(Reach - .06f, Aloft, t) + .05f * Mathf.Sin(Mathf.PI * Mathf.InverseLerp(Aloft, Falls, t))); return Sky * (1 - Mathf.Pow(Mathf.InverseLerp(Falls, Lands, t), 1.8f)); }

    /// <summary>The whole way of a fallen ally: the beam comes down, takes the body up, lets it fall, petals open where it lands. body: middle of the body now.</summary>
    public static void Return(Vector3 at, Vector3 body, float own, float t)
    {
        float close = S(Falls + .02f, Lands + .40f, t); for (int k = 0; k < 2; k++) Plume(at + Vector3.forward * (k == 0 ? .35f : -.4f), k == 0 ? .95f : .70f, k == 0 ? 2.5f : 1.0f, own + k * 17, t - .1f * k, (k == 0 ? .92f : .60f) * (1 - close));
        float pour = S(0, .10f, t) * S(Reach + .25f, Reach, t); Flask(at + Vector3.up * 1.9f + Near * .3f, .34f, 1.2f + 1.0f * S(.1f, .3f, t), own, pour, .8f * (1 - S(.15f, Reach, t)));
        Ground(Kind.Circle, at, 1.55f, own + t * .12f, own, S(Lands + .35f, Done, t), S(.18f, .75f, t), S(.15f, .4f, t)); Card(Kind.Haze, at + Vector3.up * .08f, Right * 1.25f, Vector3.forward * 1.1f, own + 3, 0, .80f, .52f * S(.20f, .55f, t) * S(Lands + .2f, Falls, t), 0, true);
        if (t > Reach - .1f && t < Aloft + .12f) Winding(at, body, own, t, S(Reach - .1f, Reach + .2f, t) * S(Aloft + .12f, Aloft - .15f, t));
        if (t > Falls && t < Lands + .30f)                          // the fall: a bud of light around the body, broad ribbons above it
        {
            float on = S(Falls, Falls + .10f, t), gone = S(Lands - .02f, Lands + .30f, t), long_ = Mathf.Lerp(.7f, 2.4f, S(Falls, Lands, t));
            for (int i = 0; i < 4; i++)
            {
                for (int k = 0; k < 18; k++) { float s = k / 17f, a = i * 1.571f + own + s * 2.6f, r = .30f + .16f * s; line[k] = body + Vector3.down * .35f + Side(a) * (i == 0 ? .05f : r) + Vector3.up * (long_ * s * (i == 0 ? 1 : .72f)); wide[k] = (i == 0 ? .30f : .13f) * Taper(s); }
                Ribbon(18, Kind.Ribbon, own + i * 5, gone, .5f, on * (i == 0 ? .62f : .9f), .7f);
            }
        }
        if (t > Lands - .02f) { float u = t - Lands + .02f; Ground(Kind.Wave, at, 2.9f, own, own + 8, 0, Out(u / .80f), .95f * S(0, .10f, u)); Lotus(at, .62f, own, Mathf.Clamp01(u / .85f)); }
    }

    /// <summary>Three ribbons wind up around a body.</summary>
    static void Winding(Vector3 at, Vector3 body, float own, float t, float strong)
    {
        float low = Mathf.Max(.05f, body.y - 1.0f);
        for (int i = 0; i < 3; i++) { for (int k = 0; k < 22; k++) { float s = k / 21f, a = i * 2.094f + own + t * 4.2f - s * 3.6f, r = .62f - .16f * s; line[k] = new Vector3(at.x, low, at.z) + Side(a) * r + Vector3.up * (1.75f * (1 - s) + .12f * i); wide[k] = .085f * Taper(s); } Ribbon(22, Kind.Ribbon, own + i * 9, 0, .45f, strong * .9f, .4f); }
    }

    /// <summary>She calls: her circle opens on the floor under her, light winds up around her and gathers above the hand. seconds: how long she calls; hand: where her light is.</summary>
    public static void Call(Vector3 at, Vector3 hand, float own, float t, float seconds)
    {
        float on = S(0, .35f, t) * S(seconds + .35f, seconds, t), u = Mathf.Clamp01(t / seconds); if (on <= 0) return;
        Ground(Kind.Circle, at, 1.0f, own + t * .25f, own, 0, u, .85f * on); Winding(at, at + Vector3.up * 1.0f, own, t * .6f, .75f * on * S(.1f, .5f, u)); Haze(hand, .16f + .26f * u, own + 4, .75f, .50f * on);
    }

    /// <summary>Petals open flat around the feet. a: 0..1.</summary>
    static void Lotus(Vector3 at, float size, float own, float a)
    {
        float open = Over(S(0, .40f, a)), gone = S(.45f, 1, a);
        for (int half = 0; half < 2; half++) for (int i = 0; i < 9; i++) { float r = i * .698f + own; var d = Side(r); if (Vector3.Dot(d, Near) > 0 != (half == 1)) continue; Petal(at + d * (.22f + .16f * open) + Vector3.up * .02f, Vector3.up, d, size * (.3f + .7f * open) * (i % 2 == 0 ? 1 : .8f), size * .30f, .25f + .85f * open, .30f, .5f, own + i * 2.3f, gone, S(0, .12f, a), .34f, .10f); }
    }

    // ---------------------------------------------------------------- the light that stays

    /// <summary>The white effect of the buff: a soft outline behind the body, a thin circle at the feet, one ribbon goes slowly around. ring: the circle at the feet belongs to the ultimate alone; Third Remedy has none, so that no two skills share a mark on the ground (owner, 31 December 2026). t: seconds it lasts already; left: seconds left.</summary>
    public static void Blessed(Vector3 at, float high, float own, float t, float left, bool ring = true)
    {
        float on = S(0, .5f, t) * S(0, .6f, left), breath = .92f + .08f * Mathf.Sin(t * 2.2f); if (on <= 0) return;
        if (ring) Ground(Kind.Circle, at, .74f, own + t * .3f, own, 0, 1, .75f * on, 1); var foot = at + new Vector3(0, .10f, .22f); Vector3 x = Right * .74f, y = Up * (high * .74f);
        if (Fits(4)) { int q = points; for (int k = 0; k < 4; k++) Put(foot + x * (k % 2 * 2 - 1) + y * (k / 2 * 1.36f), k / 2, k % 2 * 2 - 1, Kind.Aura, own, 0, 0, on * breath, 0); Four(q, q + 1, q + 2, q + 3); }
        for (int k = 0; k < 18; k++) { float s = k / 17f, a = own + t * 1.9f - s * 2.9f; line[k] = at + Side(a) * .50f + Vector3.up * (high * (.42f + .10f * Mathf.Sin(t * .9f + own)) + .16f * Mathf.Sin(a * 2)); wide[k] = .050f * Taper(s); } Ribbon(18, Kind.Ribbon, own + 4, 0, .5f, .85f * on, .3f);
    }
}
