using UnityEngine;

/// <summary>What a blade or a foot leaves in the air: a swing is one broad crescent, a thrust one long drop of light with a ripple at its point. One large shape each, in water (Lielle) or fire (Lin's kicks); the drawing is Slash.shader, the mesh goes out in SlashDraw.cs, one draw for all of them. Looks only.
/// Born hard: the whole of it stands within Born seconds. Ends soft: the tail runs after the head, the body comes apart into strands along its way, the outer edge stays longest. Here is only what is where, so that Tools/look can show it without Unity.</summary>
public static class Slashes
{
    public enum Look { Fire, Water }
    public struct Point { public Vector3 at; public Vector4 a, b; }
    class One { public bool on, straight; public Look look; public Vector3 mid, way, from; public Quaternion turn; public float size, wide, span, age, life, own; public int rings; public Transform with; }

    public const int Most = 12, Long = 20, Round = 18, Room = Most * (Long + 1 + (Round + 1) * 2) * 2, Corners = Most * (Long + Round * 2) * 6; public const float Born = .06f;
    public static readonly Point[] Points = new Point[Room]; public static readonly ushort[] Order = new ushort[Corners];
    public static int Count { get; private set; } static int order; static readonly One[] all = Make(); static float seed;
    static One[] Make() { var a = new One[Most]; for (int i = 0; i < Most; i++) a[i] = new One(); return a; }
    public static int Live { get { int n = 0; foreach (var w in all) if (w.on) n++; return n; } }
    public static void Clear() { foreach (var w in all) { w.on = false; w.with = null; } Count = order = 0; }

    /// <summary>All places taken: the one nearest to its end gives way.</summary>
    static One Next(Look look, float life, Transform with)
    {
        One best = all[0]; float worst = -1; foreach (var w in all) { float v = !w.on ? 9 : w.age / w.life; if (v > worst) { worst = v; best = w; } }
        best.on = true; best.look = look; best.age = 0; best.life = life; best.own = seed = (seed + 7.31f) % 50; best.with = with; best.from = with ? with.position : default; best.rings = 0; return best;
    }

    /// <summary>Metres from the middle of the fist to the point of the rapier (Lielle's model, design lead).</summary>
    public const float Blade = .92f;
    /// <summary>What a blow leaves. from: chest or hips; tip: fist or foot; joint: elbow or knee; roll: see Blow.swing, null: straight; fire: 0..1, how much there is of it (Hero.Flare), 1 for water.</summary>
    public static void Blow(Look look, Fighter f, Vector3 from, Vector3 tip, Vector3 joint, float? roll, bool heavy, float fire)
    {
        bool water = look == Look.Water; float thin = Mathf.Lerp(.45f, 1, Mathf.Sqrt(fire)), life = heavy ? .40f : .32f;
        if (roll is not { } r)
        {
            var go = tip - joint; if (go.sqrMagnitude < 1e-6f) go = tip - from; go = go.normalized;
            if (water) Thrust(look, tip + go * (Blade + .06f), go, heavy ? 1.45f : 1.20f, heavy ? .21f : .155f, life, heavy ? 2 : 1, f.transform); else Thrust(look, tip + go * .16f, go, heavy ? 1.02f : .88f, (heavy ? .22f : .185f) * thin, life, 0, f.transform); return;
        }
        var way = tip - from; float far = way.magnitude; way = way.normalized; var back = Vector3.ProjectOnPlane(Vector3.Cross(f.transform.forward, Vector3.up), way).normalized;
        var turn = Quaternion.AngleAxis(r * (f.Right ? 1 : -1), way) * Quaternion.LookRotation(back, Vector3.Cross(back, way));
        turn = Open(turn, way, FollowCam.Near);
        // The blade is long: its swing always passes low, before the bodies, never over the faces.
        if (water && Vector3.Dot(turn * Vector3.down, FollowCam.View * Vector3.up) > 0) turn = Quaternion.AngleAxis(180, way) * turn;
        Swing(look, from, from + way * (water ? far + Blade : Mathf.Max(far * 1.12f, .60f)), turn, water ? 118 : 135, (water ? .30f : .30f) * thin * (heavy ? 1.15f : 1), life + .04f, f.transform);
    }

    /// <summary>From our camera a swing at the wrong slant is only a line. It is turned about its way until we see at least this much of its face; which way round it goes stays as it is.</summary>
    const float Seen = .78f;
    internal static Quaternion Open(Quaternion turn, Vector3 way, Vector3 near)
    {
        var n = turn * Vector3.forward; float d = Vector3.Dot(n, near), sign = d < 0 ? -1 : 1; if (d * sign >= Seen) return turn;
        var flat = Vector3.ProjectOnPlane(near, way); if (flat.sqrMagnitude < .01f) return turn; float best = Mathf.Min(flat.magnitude, Seen); flat = flat.normalized * sign; var side = Vector3.Cross(way, flat); if (Vector3.Dot(side, n) < 0) side = -side;
        float up = Mathf.Min(best / Mathf.Max(Vector3.Dot(flat, near) * sign, .01f), 1); return Quaternion.FromToRotation(n, flat * up + side * Mathf.Sqrt(1 - up * up)) * turn;
    }

    /// <summary>A swing. mid: what it turns around; tip: where the edge ends; turn: local x to the tip, y the way it goes; span: degrees it covers; wide: metres of its thickest place.</summary>
    public static void Swing(Look look, Vector3 mid, Vector3 tip, Quaternion turn, float span, float wide, float life, Transform with = null)
    {
        var w = Next(look, life, with); w.straight = false; w.mid = mid; w.size = (tip - mid).magnitude; w.turn = turn; w.span = span * Mathf.Deg2Rad; w.wide = wide;
    }
    /// <summary>A thrust. tip: its point; way: where it goes; size: metres from the end to the point; rings: ripples at the point, 0 to 2.</summary>
    public static void Thrust(Look look, Vector3 tip, Vector3 way, float size, float wide, float life, int rings, Transform with = null)
    {
        var w = Next(look, life, with); w.straight = true; w.mid = tip; w.way = way.normalized; w.size = size; w.wide = wide; w.rings = rings;
    }

    /// <summary>Lays all of them for this picture and lets them grow older. near: towards the camera. Gives back how many corners there are.</summary>
    public static int Step(float dt, Vector3 near)
    {
        Count = order = 0;
        foreach (var w in all)
        {
            if (!w.on) continue; if (w.straight) Lance(w, near); else Crescent(w, near); w.age += dt; if (w.age >= w.life) { w.on = false; w.with = null; }
        }
        return order;
    }

    static float Out(float x) { x = 1 - Mathf.Clamp01(x); return 1 - x * x * x; }
    static void Put(Vector3 at, float x, float y, float kind, float t, float gone, float own, float look, float more) { ref var p = ref Points[Count++]; p.at = at; p.a = new Vector4(x, y, kind, t); p.b = new Vector4(gone, own, look, more); }
    static void Quad(int a, int b, int c, int d) { Order[order++] = (ushort)a; Order[order++] = (ushort)b; Order[order++] = (ushort)c; Order[order++] = (ushort)a; Order[order++] = (ushort)c; Order[order++] = (ushort)d; }
    static float Gone(One w) => Mathf.InverseLerp(.22f, 1, w.age / w.life);

    /// <summary>The band is laid flat in the way of the swing and turned half to the camera, so that it never shrinks to a line. Its outer edge is the way of the tip.</summary>
    static void Crescent(One w, Vector3 near)
    {
        float t = w.age / w.life, head = Out((w.age + .02f) / Born), gone = Gone(w), tail = .55f * gone * gone, span = w.span * head; var with = w.with ? w.with.position - w.from : default; int first = Count;
        for (int k = 0; k <= Long; k++)
        {
            float x = Mathf.Lerp(tail, 1, k / (float)Long), a = -w.span + span * x + .10f * gone; Vector3 r = w.turn * new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0), g = w.turn * new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0), s = Vector3.Cross(g, near).normalized;
            if (Vector3.Dot(s, r) < 0) s = -s; var side = (r * .45f + s * .55f).normalized; var at = w.mid + with + r * (w.size * (1 + .05f * gone));
            // The band is only as wide as the drawing needs here: what is empty costs the phone as much as what is seen.
            float full = 1.27f * Mathf.Pow(x, .85f) * Mathf.Pow(1 - x, .42f), low = Mathf.Max(-1, .24f - full * (w.look == Look.Fire ? 1.70f : 1.12f) - .06f * Mathf.Min(1, full * 6)), high = Mathf.Lerp(.42f, w.look == Look.Fire ? .95f : .85f, Mathf.Clamp01((t - .08f) * 5) * Mathf.Clamp01(x * 5));
            Put(at + side * (w.wide * (low * .75f - .20f)), x, low, 0, t, gone, w.own, (int)w.look, w.span * w.size / w.wide); Put(at + side * (w.wide * (high * .75f - .20f)), x, high, 0, t, gone, w.own, (int)w.look, w.span * w.size / w.wide);
            if (k > 0) Quad(first + k * 2 - 2, first + k * 2 - 1, first + k * 2 + 1, first + k * 2);
        }
    }

    static void Lance(One w, Vector3 near)
    {
        float t = w.age / w.life, go = Out((w.age + .02f) / Born), gone = Gone(w), tail = .60f * gone * gone; var with = w.with ? w.with.position - w.from : default; var side = Vector3.Cross(w.way, near).normalized; if (side.y < 0) side = -side;
        var tip = w.mid + with + w.way * (w.size * (-.30f * (1 - go) + .06f * gone)); float size = w.size * (.35f + .65f * go); int first = Count; const int n = 10;
        for (int k = 0; k <= n; k++)
        {
            float x = Mathf.Lerp(tail, 1, k / (float)n); var at = tip - w.way * (size * (1 - x)); float y = Mathf.Min(1, .06f + .87f * Mathf.Pow(x, 1.25f) * Mathf.Pow(1 - x, .42f) * (w.look == Look.Fire ? 1.75f : 1.2f)); Put(at - side * (w.wide * y), x, -y, 1, t, gone, w.own, (int)w.look, w.size / w.wide); Put(at + side * (w.wide * y), x, y, 1, t, gone, w.own, (int)w.look, w.size / w.wide);
            if (k > 0) Quad(first + k * 2 - 2, first + k * 2 - 1, first + k * 2 + 1, first + k * 2);
        }
        if (w.rings == 0) return;
        // The ripple stands across the thrust and is turned a little towards us: from the side it would be a line.
        var face = (w.way + near * .62f).normalized; var u = Vector3.Cross(face, Vector3.up).normalized; var v = Vector3.Cross(u, face); float r = w.rings > 1 ? .40f : .30f; var mid = tip - w.way * (w.size * .10f);
        for (int j = 0; j < w.rings; j++)
        {
            // Rings that open round the point and get thin. Each is a narrow band, not a square with a hole.
            float s = Mathf.Clamp01((t - .06f - .16f * j) / .74f), far = r * (.16f + (.76f - .26f * j) * (1 - (1 - s) * (1 - s))), thick = r * .085f * (1 - s); if (s <= 0 || s >= 1) continue; first = Count;
            for (int k = 0; k <= Round; k++)
            {
                float a = k * 2 * Mathf.PI / Round; var out_ = u * Mathf.Cos(a) + v * Mathf.Sin(a); float x = Mathf.Clamp01((.5f - .5f * Mathf.Cos(a - w.own - j * 2.4f)) * 1.5f - .22f) * (.72f + .28f * Mathf.Sin(a * 3 + w.own * 2 + j));          // uneven and open in one place: water, not a drawn circle
                Put(mid + out_ * (far - thick), x, -1, 2, t, gone, w.own, (int)w.look, 0); Put(mid + out_ * (far + thick), x, 1, 2, t, gone, w.own, (int)w.look, 0); if (k > 0) Quad(first + k * 2 - 2, first + k * 2 - 1, first + k * 2 + 1, first + k * 2);
            }
        }
    }
}
