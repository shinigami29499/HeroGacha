using System.Collections.Generic;
using UnityEngine;

/// <summary>The weapons of the angel, made of light like Eva's swords: spear, shield, bow and its arrows; and the smoke the wolf is made of. Whoever moves the body says in every picture where they are (one call for each, before LateUpdate of SpiritDraw); nothing said, nothing seen. gathered: 0 not there .. 1 whole. Drawn with the skills, by SpiritArt.shader.</summary>
public static partial class SpiritArt
{
    enum Arm { Spear, Shield, Bow, Arrow, Plume, Eye } struct Held { public Arm arm; public Vector3 at, way, up, nock; public float gathered, more, own; }
    static readonly List<Held> held = new(); static void Hold(Held h) { if (h.gathered > 0 && held.Count < 64) held.Add(h); }

    /// <summary>Metres: the whole spear, and from its fist to its point; the shield from its middle to its rim; the bow from its middle to each end and to its string.</summary>
    public const float SpearLong = 1.75f, SpearAhead = 1.05f, ShieldFar = .37f, BowLimb = .60f, BowDeep = .22f;

    /// <summary>The spear in her fist. way: where it points.</summary>
    public static void HoldSpear(Vector3 fist, Vector3 way, float gathered, float own = 3) => Hold(new Held { arm = Arm.Spear, at = fist, way = way, gathered = gathered, own = own });
    /// <summary>The shield. faces: where it looks; hit: 1 it has just stopped a blow .. 0.</summary>
    public static void HoldShield(Vector3 middle, Vector3 faces, float gathered, float hit = 0, float own = 5) => Hold(new Held { arm = Arm.Shield, at = middle, way = faces, gathered = gathered, more = hit, own = own });
    /// <summary>The bow. upper: where its upper end points; arrow: where it shoots; nock: the hand at the string; drawn: 0 .. 1.</summary>
    public static void HoldBow(Vector3 middle, Vector3 upper, Vector3 arrow, Vector3 nock, float drawn, float gathered, float own = 7) => Hold(new Held { arm = Arm.Bow, at = middle, up = upper, way = arrow, nock = nock, gathered = gathered, more = drawn, own = own });
    /// <summary>One of her arrows in the air. at: its point.</summary>
    public static void Fly(Vector3 at, Vector3 way, float size, float own) => Hold(new Held { arm = Arm.Arrow, at = at, way = way, gathered = 1, more = size, own = own });

    /// <summary>Smoke that leaves the wolf: from mane, back, tail or paws. way: where the fur points there; long_ and wide: metres; blown: where the air goes past it, metres a second against its body (so it lies back in a run).</summary>
    public static void Plume(Vector3 from, Vector3 way, float long_, float wide, Vector3 blown, float gathered, float own) => Hold(new Held { arm = Arm.Plume, at = from, way = way, up = blown, nock = new Vector3(long_, wide, 0), gathered = gathered, own = own });
    /// <summary>One of its eyes, burning. size: metres.</summary>
    public static void Eye(Vector3 at, float size, float gathered, float own) => Hold(new Held { arm = Arm.Eye, at = at, more = size, gathered = gathered, own = own });

    /// <summary>Lays them for this picture, after the skills.</summary>
    internal static void Arms()
    {
        foreach (var h in held)
        {
            float gone = 1 - h.gathered; switch (h.arm)
            {
                case Arm.Spear: Lance(h.at + h.way * SpearAhead, h.way, SpearLong, .17f, gone, h.own); break;
                case Arm.Shield: { if (!Spirits.Fits(4)) break; var n = (h.way + near * .55f).normalized; var u = Vector3.ProjectOnPlane(Vector3.up, n); u = u.sqrMagnitude > 1e-4f ? u.normalized : Vector3.right; var v = Vector3.Cross(n, u); float r = ShieldFar * 1.08f * (1 + .35f * gone + .06f * h.more); u *= r; v *= r; Spirits.Pair(h.at - v - u, h.at - v + u, -1, Spirits.Kind.Shield, clock, gone, h.own, 0, h.more, false); Spirits.Pair(h.at + v - u, h.at + v + u, 1, Spirits.Kind.Shield, clock, gone, h.own, 0, h.more, true); break; }          // it leans a little to the camera, or from the side it would be a line
                case Arm.Bow: Bough(h, gone); break; case Arm.Plume: Plumes(h, gone); break; case Arm.Eye: Tile(h.at + near * .04f, h.more * (1 + .12f * Mathf.Sin(clock * 7 + h.own)), Spirits.Kind.Fleck, gone, h.own, 2.5f); break;
                case Arm.Arrow: Shaft(h.at, h.at - h.way * (1.7f * h.more), .10f * h.more, 0, h.own, 1, 2); Lance(h.at + h.way * (.05f * h.more), h.way, .75f * h.more, .085f * h.more, 0, h.own); break;
            }
        }
        held.Clear();
    }

    /// <summary>It curls while it leaves the body, rises a little and comes apart; each breath of it is a moment behind the one before.</summary>
    static void Plumes(in Held h, float gone)
    {
        const int Long = 9; float far = h.nock.x * (.85f + .20f * Mathf.Sin(clock * 2.3f + h.own * 3)), fast = h.up.magnitude; var side = Spirits.Across(h.way, near, Vector3.right); var back = h.up * Mathf.Min(.16f, fast > .01f ? .55f / fast : 0);
        for (int k = 0; k < Long; k++) { float x = k / (Long - 1f), v = x * x; way[Long - 1 - k] = h.at + h.way * (far * x) + side * (Mathf.Sin(clock * 3.1f - x * 4.2f + h.own * 5) * .30f * far * v) + Vector3.up * (.30f * far * v) + back * (v * far * 2); }          // its thin end is the far one
        Stream(Long, h.nock.y, true, gone, h.own, .55f);
    }

    static void Bough(in Held h, float gone)
    {
        const int Long = 22; float limb = BowLimb * (1 - .07f * h.more), deep = BowDeep * (1 + .30f * h.more); Vector3 mid = h.at, up = h.up, to = h.way; Vector3 At(float x) { float c = Mathf.Abs(x); return mid + up * (limb * x) - to * (deep * Mathf.Pow(c, 1.8f) - .16f * Mathf.Max(0, c - .82f)); }          // both ends turn forward again
        if (gone < .5f) { Shaft(h.nock, At(.95f), .020f, gone, h.own); Shaft(h.nock, At(-.95f), .020f, gone, h.own); } if (!Spirits.Fits(Long * 2 + 2)) return; const float Over = 1.10f, Wide = .115f;
        for (int k = 0; k <= Long; k++) { float x = (k / (float)Long * 2 - 1) * Over; var at = At(x); var side = Spirits.Across(At(x + .02f) - At(x - .02f), near, to); if (Vector3.Dot(side, to) < 0) side = -side; Spirits.Pair(at - side * Wide, at + side * Wide, x, Spirits.Kind.Bough, clock, gone, h.own, h.more, 0, k > 0); }
        if (h.more > .05f) Lance(h.nock + to * .72f, to, .72f, .085f, 1 - Mathf.SmoothStep(0, 1, h.more * 1.4f) * (1 - gone), h.own);
    }
}
