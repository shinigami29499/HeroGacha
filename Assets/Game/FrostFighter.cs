using UnityEngine;

/// <summary>Where Isveig's own moves (IsveigMoves.cs) come into the fight, and where her axes are while they fly on their chains. All of it only while her body carries them (AxeHands.cs): on a borrowed body she moves like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body, with an axe in each hand.</summary>
    public bool Hews => Frame.Axes != null;
    Blow Hewn_(in Strike s) { Frame.Axes.Struck = Time.frameCount; return IsveigMoves.For(s.name); }

    // ---- skill and ultimate: what Acts says (HeroFrost.cs) becomes a pose

    Pose castFrom; float castAt = -9, caughtAt = -9, ringAt = -9; string castOf; Foe[] hooked; readonly Vector3[] shot = new Vector3[2], spotted = new Vector3[2];          // the pose she began in; when; whom each axe caught; where each axe was let go and where it goes
    /// <summary>The pose of her skill or her ultimate now; null: neither.</summary>
    Pose Casts_
    {
        get
        {
            if (!Hews || !Alive || !casting && Time.time - ActedAt > ActFor + .5f) { castOf = null; return null; }
            if (Act is "haul" && castAt != ActedAt) { castAt = ActedAt; castOf = "haul"; caughtAt = -9; castFrom = Pose.Mix(Posed, Posed, 0); hooked = Hooks_(); Aims_(); }
            if (Act is "ring" && castAt != ActedAt) { castAt = ringAt = ActedAt; castOf = "ring"; castFrom = Pose.Mix(Posed, Posed, 0); }
            if (Act is "hauled" && castOf == "haul" && caughtAt < 0) caughtAt = ActedAt;
            if (castOf == null || Act is not ("haul" or "hauled" or "ring" or "turn" or "crash" or "shards")) return null; float t = Time.time - castAt;
            if (castOf == "haul") return !casting || t > HaulFlies + HaulDrags + .06f ? null : IsveigMoves.Hauls(castFrom, t, HaulFlies, caughtAt < 0 ? -1 : Time.time - caughtAt, HaulDrags);
            return !casting ? null : IsveigMoves.Rings(castFrom, t, RingBegins, RingEach, RingTurns, RingFalls, RingEnds);
        }
    }
    /// <summary>Whether a moment of hers needs her feet, so that no footwork is laid over it.</summary>
    void Aims_()
    {
        for (int i = 0; i < 2; i++) { var side = Vector3.Cross(Vector3.up, Aim) * (i == 0 ? -1 : 1); spotted[i] = hooked.Length > 0 ? Vector3.zero : transform.position + Aim * 3.6f + side * .7f + Vector3.up * .7f; }
    }
    /// <summary>Where the axe of this side bites: the enemy it caught, a little to its own side; with one enemy both are in him.</summary>
    Vector3 Bites_(int i)
    {
        if (hooked == null || hooked.Length == 0) return spotted[i]; var f = hooked[Mathf.Min(Nearer_(i), hooked.Length - 1)]; var side = Vector3.Cross(Vector3.up, Aim) * (i == 0 ? -.16f : .16f); if (f) spotted[i] = f.Drawn + Vector3.up * .72f + side; return spotted[i];
    }
    /// <summary>The axes do not cross: each takes the enemy that stands on its own side.</summary>
    int Nearer_(int i) { if (hooked.Length < 2 || !hooked[0] || !hooked[1]) return 0; var side = Vector3.Cross(Vector3.up, Aim); bool first = Vector3.Dot(hooked[0].transform.position - transform.position, side) < Vector3.Dot(hooked[1].transform.position - transform.position, side); return (i == 0) == first ? 0 : 1; }

    protected override void Hurls()
    {
        var axes = Frame.Axes; if (!Alive) return;
        if (castOf == "haul" && casting && Casts_ != null) { Hooked_(axes); return; }
        if (castOf == "ring" && casting && Casts_ != null) { Orbits_(axes); return; }
        if (move != null && Hews && strike.basic && IsveigMoves.Flings(strike.name) && !Stunned) Slung_(axes);
    }

    void Hooked_(AxeHands axes)
    {
        float t = Time.time - castAt, pulls = caughtAt < 0 ? -1 : Time.time - caughtAt; if (pulls < 0 && t < IsveigMoves.Let) { for (int i = 0; i < 2; i++) shot[i] = axes.Palm(i == 0); return; }
        for (int i = 0; i < 2; i++)
        {
            bool left = i == 0; var palm = axes.Palm(left); var bite = Bites_(i); var go = bite - palm; go = go.sqrMagnitude > .01f ? go.normalized : Aim; var at = bite - go * .34f; var side = Vector3.Cross(Vector3.up, Aim) * (left ? -1 : 1);
            if (pulls < 0)
            {
                // Out in a flat bow, each on its own side, the head first; it turns about its shaft and bites with the edge down.
                float u = Mathf.Clamp01((t - IsveigMoves.Let) / (HaulFlies - IsveigMoves.Let)), e = 1 - Mathf.Pow(1 - u, 1.5f); var p = Vector3.Lerp(shot[i], at, e) + (side * .55f + Vector3.up * .25f) * Mathf.Sin(Mathf.PI * e);
                axes.Fly(left, p, go, Quaternion.AngleAxis((1 - e) * 540 * (left ? 1 : -1), go) * Vector3.down, u); continue;
            }
            float home = Mathf.InverseLerp(HaulDrags - IsveigMoves.Back + .09f, HaulDrags - .03f, pulls); if (home >= 1) continue;
            // It holds until he is here, then it comes loose with a jerk and turns over once into the hand.
            float back = home * home * (3 - 2 * home); var way = Vector3.Slerp(go, axes.Way(left), Mathf.InverseLerp(.6f, 1, home)); axes.Fly(left, Vector3.Lerp(at, palm, back) + Vector3.up * (.35f * Mathf.Sin(Mathf.PI * back)), Quaternion.AngleAxis(-360 * back, side) * go, Quaternion.AngleAxis(-360 * back, side) * Vector3.down, 1);
        }
    }

    const float RingFar = 2.75f, RingLags = 34, SlingFar = 1.72f;          // metres from her middle to the fist of an axe at full length; degrees it stays behind her arm; the same for the axe of attack 2
    void Orbits_(AxeHands axes)
    {
        float t = Time.time - ringAt, even = RingBegins + RingEach * RingTurns, d = t - even, out_ = t < even ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(RingBegins * .55f, RingBegins + RingEach * .5f, t)) : 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0, RingFalls * .46f, d)); if (out_ <= 0) return;
        var mid = transform.position + Shift; bool east = Right;
        for (int i = 0; i < 2; i++)
        {
            bool left = i == 0; var palm = axes.Palm(left); var ray = Vector3.ProjectOnPlane(palm - mid, Vector3.up); if (ray.sqrMagnitude < .0025f) ray = Aim; ray.Normalize(); float turns = east ? 1 : -1;          // she turns towards us, from whichever side she faces
            var way = Quaternion.AngleAxis(-RingLags * out_ * turns, Vector3.up) * ray; var along = Vector3.Cross(Vector3.up, way) * turns; var held = axes.Way(left);
            // The two rings lie a little aslant, one rising where the other sinks, so that each axe reads.
            float high = .78f + .20f * Mathf.Sin(Mathf.Atan2(way.z, way.x) + (left ? 0 : Mathf.PI)); var spot = mid + way * (RingFar * Mathf.Lerp(.25f, 1, out_)) + Vector3.up * high;
            axes.Fly(left, Vector3.Lerp(palm, spot, out_), Vector3.Slerp(held, way, Mathf.InverseLerp(0, .35f, out_)), along, out_);
        }
    }

    /// <summary>Attack 2, the third blow: the rear axe runs out, comes round on our side, passes the enemy as the blow lands and goes home on the far side.</summary>
    void Slung_(AxeHands axes)
    {
        bool left = !Right; float u = landed ? 1 : raised / strike.windup, after = landed ? Mathf.Clamp01((clock - move.impact) / Mathf.Max(.05f, strike.hold + strike.recover * .55f)) : 0, out_, angle;
        if (!landed) { if (u < .30f) return; float r = Mathf.InverseLerp(.30f, 1, u); out_ = Mathf.SmoothStep(0, 1, r / .75f); angle = Mathf.Lerp(205, 0, Mathf.Pow(r, 1.35f)); }
        else { if (after >= 1) return; out_ = 1 - Mathf.SmoothStep(0, 1, after); angle = -105 * Mathf.Sin(Mathf.PI / 2 * after); }
        var palm = axes.Palm(left); var near = Right ? Vector3.Cross(Vector3.up, Aim) : Vector3.Cross(Aim, Vector3.up); Vector3 Ray(float a) => Aim * Mathf.Cos(a * Mathf.Deg2Rad) + near * Mathf.Sin(a * Mathf.Deg2Rad); var way = Ray(angle); var spot = transform.position + Shift + way * SlingFar + Vector3.up * (.74f + .10f * Mathf.Sin(angle * Mathf.Deg2Rad));
        axes.Fly(left, Vector3.Lerp(palm, spot, out_), Vector3.Slerp(axes.Way(left), way, Mathf.InverseLerp(0, .3f, out_)), -Ray(angle + 90), out_);
    }
}
