using System.Collections.Generic;
using UnityEngine;

/// <summary>The light and smoke Evamor's weapons are made of: Eva's sword and ring are clear white water-light, Mor's bow, its string and its arrows black smoke with a few embers. Nothing of them is a thing: each keeps one clear line, only the edges are loose; they gather out of nothing and come apart again (SpiritHand.Gathered). Looks only.
/// Here is only what is where, so that Tools/look can show it without Unity: flat bands turned to the camera, all of them in one mesh, however many bodies carry them (SpiritDraw.cs); the drawing is Spirit.shader.</summary>
public static class Spirits
{
    /// <summary>What a band is; the shader draws by it. Along it is a.x, across it a.y (-1 .. 1).</summary>
    public enum Kind { Blade, Wake, Ring, Bow, String, Arrow, Water, Smoke, Hoop, Wave, Fleck, Pool, Cut, Gash, Shaft, Shell, Curtain, Dawn, Feather, Star, Fan, Moon, Lance, Bough, Shield }          // from Water on: the skills (SpiritArt.cs)
    public struct Point { public Vector3 at; public Vector4 a, b; }          // a: along, across, kind, own clock; b: how much of it is gone, own number, more, extra (see each part)
    /// <summary>Where the sword was: the fist and the way of the blade as the body sees them, and how fast the point went.</summary>
    struct Was { public Vector3 grip, way; public float age, fast; }
    class One { public SpiritHand from; public readonly List<Was>[] was = { new(), new() }; public float clock, own, shot, drawn; public Vector3 near; }

    const int Most = 8, Shots = 24, Skills = 6000, BladeLong = 14, WakeMost = 10, Fine = 7, RingLong = 32, BowLong = 24, StringLong = 4, ArrowLong = 5;
    const int Each = 2 * (BladeLong + WakeMost * Fine + 2) + RingLong + 1, Dark = BowLong + StringLong + ArrowLong + 3; public const int Room = (Most * (Each > Dark ? Each : Dark) + Shots * 2 * (ArrowLong + 1)) * 2 + Skills, Corners = Room * 3;
    public static readonly Point[] Points = new Point[Room]; public static readonly ushort[] Order = new ushort[Corners]; public static int Count { get; private set; } static int order;
    /// <summary>So many of the corners belong to the skills; they come first and are a draw of their own.</summary>
    public static int Split { get; private set; }
    static readonly List<One> all = new(); static readonly List<(Vector3 at, Vector3 way, float size, float own)> shots = new(); static readonly List<(Vector3 tip, Vector3 way, float far, float size, float gone, float own)> stuck = new(); static float seed;

    /// <summary>Metres: half the width of the band of the sword (the blade itself is a third of it, the rest is for what flies off it), how far it reaches beyond the point and behind the fist.</summary>
    const float BladeWide = .100f, Beyond = .10f, Behind = .05f;
    /// <summary>The ring: metres from its middle to the band, half the width of the band.</summary>
    const float RingFar = .235f, RingWide = .095f, Opens = .75f;          // Opens: it leans so much to the camera, or from the side it would only be a line
    const float BowWide = .125f, StringWide = .010f, ArrowWide = .060f, ArrowSize = .62f, FlightSize = 1.15f;
    /// <summary>A blow leaves its way in the air for so long, seconds; from so slow to so fast goes the point of the sword against her body, metres a second.</summary>
    const float Stays = .15f, Slow = 5, Quick = 13;
    /// <summary>So long the bow is loose after a shot, and the ring thick where it caught something, seconds.</summary>
    const float Loose = .40f, Caught = .45f;

    public static void Clear() { SpiritArt.Clear(); stuck.Clear(); all.Clear(); shots.Clear(); Count = order = 0; }
    public static int Live => all.Count;

    /// <summary>The weapons of this body stand where they are now (at the end of SpiritHand.Keep). dt: seconds since the picture before, by the clock of the body; near: towards the camera that looks at it.</summary>
    public static void Keep(SpiritHand hand, float dt, Vector3 near)
    {
        One w = null; foreach (var o in all) if (o.from == hand) { w = o; break; }
        if (w == null) { if (hand.Gathered <= 0) return; if (all.Count >= Most) all.RemoveAt(0); all.Add(w = new One { from = hand, own = seed = (seed + 7.31f) % 50 }); }
        w.near = near; w.clock = (w.clock + dt) % 300; if (dt <= 0) return;
        if (hand.Archer) { if (hand.Drawn < .3f && w.drawn > .6f) { w.shot = Loose; w.drawn = 0; } else w.drawn = hand.Drawn > .3f ? Mathf.Max(w.drawn, hand.Drawn) : 0; w.shot = Mathf.Max(0, w.shot - dt); return; }
        for (int k = 0; k < (hand.Twin ? 2 : 1); k++) Remember(w.was[k], hand, k == 0 ? hand.Grip : hand.Grip2, k == 0 ? hand.Way : hand.Way2, dt);
    }

    static void Remember(List<Was> was, SpiritHand hand, Vector3 grip, Vector3 way, float dt)
    {
        for (int i = was.Count - 1; i >= 0; i--) { var o = was[i]; o.age += dt; if (o.age > Stays || i < was.Count - WakeMost) was.RemoveAt(i); else was[i] = o; }
        // Against the body: a dash carries the sword along, but it is no blow.
        var back = Quaternion.Inverse(hand.Root.rotation); var now = new Was { grip = back * (grip - hand.Root.position), way = back * way }; if (was.Count > 0) { var o = was[^1]; if ((now.grip - o.grip).sqrMagnitude > .12f) was.Clear(); else now.fast = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Slow, Quick, (now.grip + now.way - o.grip - o.way).magnitude / dt)); }          // the sword has changed hands: nothing was swung
        was.Add(now);
    }

    /// <summary>One of her black arrows in the air, for one picture. way: where it flies; size: 1 a usual one.</summary>
    public static void Fly(Vector3 at, Vector3 way, float size, float own) { if (shots.Count < Shots) shots.Add((at, way, size, own)); }

    /// <summary>One that has hit and stays, for one picture. gone: 0 whole .. 1.</summary>
    public static void Stick(Vector3 tip, Vector3 way, float far, float size, float gone, float own) { if (stuck.Count < Shots) stuck.Add((tip, way, far, size, gone, own)); }

    /// <summary>Lays all of them for this picture; gives back how many corners there are.</summary>
    public static int Lay(float clock, float dt, Vector3 near)
    {
        Count = order = 0; SpiritArt.Lay(clock, dt, near); SpiritArt.Arms(); Split = order;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var w = all[i]; var h = w.from; if (!h.Root || h.Gathered <= 0) { all.RemoveAt(i); continue; } if (!h.Root.gameObject.activeInHierarchy) continue;
            if (h.Archer) Bow(w, h); else { Wake(w, h, w.was[0]); if (h.Twin) Wake(w, h, w.was[1]); Blade(w, h, w.was[0], h.Grip, h.Way); if (h.Twin) Blade(w, h, w.was[1], h.Grip2, h.Way2); else Ring(w, h); }
        }
        foreach (var (at, way, size, own) in shots) Arrow(at + way * (ArrowSize * .5f * size), way, FlightSize * size, size, clock, own, 0, 1, near); shots.Clear(); foreach (var (tip, way, far, size, gone, own) in stuck) Arrow(tip, way, far, size, clock, own, gone, .3f, near); stuck.Clear(); return order;
    }

    static void Put(Vector3 at, float x, float y, Kind kind, float clock, float gone, float own, float more, float extra) { ref var p = ref Points[Count++]; p.at = at; p.a = new Vector4(x, y, (int)kind, clock); p.b = new Vector4(gone, own, more, extra); }
    /// <summary>Ties the last two points to the two before them.</summary>
    static void Tie() { int d = Count - 1, c = d - 1, b = d - 2, a = d - 3; Order[order++] = (ushort)a; Order[order++] = (ushort)b; Order[order++] = (ushort)d; Order[order++] = (ushort)a; Order[order++] = (ushort)d; Order[order++] = (ushort)c; }
    /// <summary>For the skills: is there room for so many points more; two points across a band, tied to the two before them.</summary>
    internal static bool Fits(int more) => Count + more <= Skills;
    internal static void Pair(Vector3 a, Vector3 b, float x, Kind kind, float clock, float gone, float own, float more, float extra, bool tied) { Put(a, x, -1, kind, clock, gone, own, more, extra); Put(b, x, 1, kind, clock, gone, own, more, extra); if (tied) Tie(); }
    /// <summary>Across a line, flat to the camera.</summary>
    internal static Vector3 Across(Vector3 along, Vector3 near, Vector3 other) { var s = Vector3.Cross(along, near); return s.sqrMagnitude > 1e-6f ? s.normalized : other; }

    /// <summary>more: how fast it goes, 0 .. 1; it also lights up when it has just stopped a blow.</summary>
    static void Blade(One w, SpiritHand h, List<Was> was, Vector3 grip, Vector3 way)
    {
        var side = Across(way, w.near, Vector3.right); float fast = Mathf.Max(was.Count > 0 ? was[^1].fast : 0, h.Met < Caught ? 1 - h.Met / Caught : 0), whole = SpiritHand.Long + Behind + Beyond;
        for (int k = 0; k <= BladeLong; k++) { float x = k / (float)BladeLong; var at = grip + way * (x * whole - Behind); Put(at - side * BladeWide, x, -1, Kind.Blade, w.clock, 1 - h.Gathered, w.own, fast, 0); Put(at + side * BladeWide, x, 1, Kind.Blade, w.clock, 1 - h.Gathered, w.own, fast, 0); if (k > 0) Tie(); }
    }

    /// <summary>The way of the last blow: along it the age (0 now .. 1 gone), across it from the fist to the point; more: how fast it was there; extra: 0 at the blade .. 1 at the end of the sheet.</summary>
    static void Wake(One w, SpiritHand h, List<Was> was)
    {
        bool begun = false; var turn = h.Root.rotation; var foot = h.Root.position; int last = -1; for (int i = 0; i < was.Count; i++) if (was[i].fast > .02f) { last = i; break; } if (last < 0) return; last = Mathf.Max(0, last - 1); int whole = was.Count - 1 - last;
        for (int i = was.Count - 1; i > last; i--)
        {
            Was a = was[i], b = was[i - 1]; b.fast = Mathf.Max(b.fast, i == last + 1 ? a.fast : 0);
            for (int k = begun ? 1 : 0; k <= Fine; k++)
            {
                float s = k / (float)Fine; var way = turn * Vector3.Slerp(a.way, b.way, s).normalized; var grip = foot + turn * Vector3.Lerp(a.grip, b.grip, s); float age = Mathf.Lerp(a.age, b.age, s) / Stays, fast = Mathf.Lerp(a.fast, b.fast, s), far = (was.Count - 1 - i + s) / whole;
                Put(grip + way * (SpiritHand.Long * .25f), age, -1, Kind.Wake, w.clock, 1 - h.Gathered, w.own, fast, far); Put(grip + way * (SpiritHand.Long + .03f), age, 1, Kind.Wake, w.clock, 1 - h.Gathered, w.own, fast, far); if (begun) Tie(); begun = true;
            }
        }
    }

    /// <summary>Along it once round; extra: how much it is thickened there, because it just caught a blow.</summary>
    static void Ring(One w, SpiritHand h)
    {
        Vector3 n = (h.Faces + w.near * Opens).normalized, u = Vector3.ProjectOnPlane(Vector3.up, n); u = u.sqrMagnitude > 1e-4f ? u.normalized : Vector3.ProjectOnPlane(Vector3.right, n).normalized; var v = Vector3.Cross(n, u); float hit = h.Met < Caught ? 1 - h.Met / Caught : 0; hit *= hit; var met = Vector3.ProjectOnPlane(h.MetAt - h.Middle, n); met = met.sqrMagnitude > 1e-4f ? met.normalized : u;
        float far = RingFar * Mathf.Lerp(1.5f, 1, Mathf.SmoothStep(0, 1, h.Gathered)) * (1 + .10f * hit);
        for (int k = 0; k <= RingLong; k++)
        {
            float x = k / (float)RingLong, a = x * Mathf.PI * 2; Vector3 r = u * Mathf.Cos(a) + v * Mathf.Sin(a), g = v * Mathf.Cos(a) - u * Mathf.Sin(a), s = Across(g, w.near, r); if (Vector3.Dot(s, r) < 0) s = -s; s = (s * .6f + r * .4f).normalized;          // half turned to the camera, so that it never shrinks to a line
            float thick = hit * Mathf.Clamp01(.35f + .65f * Vector3.Dot(r, met)); var at = h.Middle + r * far; Put(at - s * RingWide, x, -1, Kind.Ring, w.clock, 1 - h.Gathered, w.own, 0, thick); Put(at + s * RingWide, x, 1, Kind.Ring, w.clock, 1 - h.Gathered, w.own, 0, thick); if (k > 0) Tie();
        }
    }

    /// <summary>The bow flows into its curve as she draws. Along it from the lower end (-1) to the upper one (1); more: how far it is drawn; extra: how loose it is after a shot.</summary>
    static void Bow(One w, SpiritHand h)
    {
        float drawn = h.Drawn, loose = w.shot / Loose, gone = 1 - h.Gathered, limb = SpiritHand.Limb * (1 - .07f * drawn), deep = SpiritHand.String * (1 + .30f * drawn);
        Vector3 At(float x) { float c = Mathf.Abs(x); return h.Bow + h.Upper * (limb * x) - h.Arrow * (deep * Mathf.Pow(c, 1.8f)); }
        // The string first: it lies behind the smoke.
        if (gone < .5f) { Vector3 low = At(-.93f), top = At(.93f); for (int k = 0; k <= StringLong; k++) { float x = k / (float)StringLong * 2 - 1; var at = x < 0 ? Vector3.Lerp(h.Nock, low, -x) : Vector3.Lerp(h.Nock, top, x); var side = Across(x < 0 ? h.Nock - low : top - h.Nock, w.near, h.Arrow); Put(at - side * StringWide, x, -1, Kind.String, w.clock, gone, w.own, drawn, loose); Put(at + side * StringWide, x, 1, Kind.String, w.clock, gone, w.own, drawn, loose); if (k > 0) Tie(); } }
        const float Over = 1.12f;          // the band goes on beyond both ends, for the wisps
        for (int k = 0; k <= BowLong; k++) { float x = (k / (float)BowLong * 2 - 1) * Over; var at = At(x); var side = Across(At(x + .02f) - At(x - .02f), w.near, h.Arrow); if (Vector3.Dot(side, h.Arrow) < 0) side = -side; Put(at - side * BowWide, x, -1, Kind.Bow, w.clock, gone, w.own, drawn, loose); Put(at + side * BowWide, x, 1, Kind.Bow, w.clock, gone, w.own, drawn, loose); if (k > 0) Tie(); }
        if (drawn > .05f) Arrow(h.Nock + h.Arrow * ArrowSize, h.Arrow, ArrowSize, 1, w.clock, w.own, 1 - Mathf.SmoothStep(0, 1, drawn * 1.4f), 0, w.near);
    }

    /// <summary>tip: its point; along it from the end (0) to the point (1); flies: 1 in the air, with smoke behind it, 0 on the string.</summary>
    static void Arrow(Vector3 tip, Vector3 way, float far, float size, float clock, float own, float gone, float flies, Vector3 near)
    {
        var side = Across(way, near, Vector3.right) * (ArrowWide * size * (1 + .5f * flies)); for (int k = 0; k <= ArrowLong; k++) { float x = k / (float)ArrowLong; var at = tip - way * (far * (1 - x)); Put(at - side, x, -1, Kind.Arrow, clock, gone, own, flies, 0); Put(at + side, x, 1, Kind.Arrow, clock, gone, own, flies, 0); if (k > 0) Tie(); }
    }
}
