using UnityEngine;

/// <summary>Life on top of the key poses of the heroes (owner, 30 December 2026: "Some char motion is too simple. Lack of liviness"): each stands in a rhythm of her own, a blow is gathered, thrown from the hips and followed through,
/// and a hit goes through the body and dies out. A look only: nothing of it is there at the moment a blow counts, and no time, reach or number changes. The poses it gets are never written to.</summary>
public partial class Fighter
{
    protected virtual Pose Lively(Pose shown, Blow blow) => shown;
    protected float Since => hurting; protected float HeldFor => held; protected bool HitStopped => freeze > 0; protected bool Reels => stun > 0;
}

public partial class Hero
{
    /// <summary>How one of them stands: seconds of a breath; how far the weight goes from foot to foot (leg lengths), the hips dip and turn to us; degrees the chest rises; how far the hands drift (arm lengths); seconds of a shift of weight.
    /// </summary>
    readonly struct Manner
    {
        public readonly float breath, sway, dip, turn, chest, hands, shift;
        public Manner(float breath, float sway, float dip, float turn, float chest, float hands, float shift) { this.breath = breath; this.sway = sway; this.dip = dip; this.turn = turn; this.chest = chest; this.hands = hands; this.shift = shift; }
    }

    Manner Mine => job switch
    {
        Job.Warrior => new(1.9f, .032f, .018f, 4, 2.6f, .040f, 3.1f),          // hot: quick, the weight never stays
        Job.Assassin => new(3.4f, .020f, .012f, 3, 2.0f, .018f, 5.3f),     // still, and then a small change
        Job.Wanderer => new(3.9f, .018f, .012f, 3, 2.4f, .016f, 6.4f),    // very still
        Job.Knight => new(3.8f, .022f, .020f, 2, 2.8f, .014f, 6.1f),       // heavy and calm
        Job.Guard => new(3.6f, .022f, .021f, 2, 2.9f, .014f, 5.8f),       // as heavy, a little younger
        Job.Frost => new(2.9f, .030f, .024f, 4, 3.6f, .028f, 4.4f),        // big shoulders, deep breath
        Job.Mage => new(3.3f, .045f, .014f, 6, 2.2f, .045f, 4.2f),            // lazy: from hip to hip
        Job.Healer or Job.Priest => new(3.6f, 0, 0, 1, 1.6f, .020f, 5.0f),        // upright and soft; her robe and staff take little
        _ => new(2.7f, .028f, .016f, 4, 2.6f, .030f, 4.7f),
    };

    readonly Pose lively = new(); float idles, struck = -9, sinceHit, hitSide = 1; int lifeAt = -9;

    protected override Pose Lively(Pose shown, Blow blow)
    {
        if (!Alive || flying_ || Lying) { idles = showing = standing = 0; lifeAt = -9; return shown; }
        float dt = Time.deltaTime; bool fresh = lifeAt < Time.frameCount - 1; lifeAt = Time.frameCount;
        bool stands = blow == null && !Reels && current == "idle";
        idles = fresh ? stands ? 1 : 0 : Mathf.MoveTowards(idles, stands ? 1 : 0, dt * (stands ? 2.5f : 8));
        var m = Mine; var p = Pose.Mix(shown, shown, 0, lively);
        if (idles > 0) Stands(p, m, Mathf.SmoothStep(0, 1, idles));
        Gestures(p, stands, blow != null, dt);
        if (blow != null) Strikes(p, blow);
        else if (Reels) Takes(p);
        return p;
    }

    void Stands(Pose p, in Manner m, float w)
    {
        float t = Time.time + home * 3.7f, b = t * 2 * Mathf.PI / m.breath, s = t * 2 * Mathf.PI / m.shift;
        float side = Mathf.Sin(s) + .25f * Mathf.Sin(s * 2.3f + 1), breath = Mathf.Sin(b);
        // The weight goes over one foot and back, and the knees give as it passes; chest, then arms follow the hips, each a little later.
        p.hip.x += w * .4f * m.sway * side; p.hip.y -= w * m.dip * (.5f + .5f * Mathf.Cos(2 * s));
        p.turn += w * m.turn * Mathf.Sin(s - .3f); p.twist += w * m.turn * .8f * Mathf.Sin(s - .9f);
        p.chest += w * .4f * m.chest * breath;
        p.lead += w * m.hands * new Vector3(.5f * Mathf.Sin(s - 1.4f), Mathf.Sin(b - .9f), .3f * Mathf.Cos(s - 1.4f));
        p.rear += w * m.hands * new Vector3(.4f * Mathf.Sin(s - 2.0f), .8f * Mathf.Sin(b - 1.5f), .3f * Mathf.Cos(s - 2.0f));
        // Now and then she settles anew: down into the legs, a roll of the shoulders, up again.
        float again = Mathf.Repeat(t / (m.shift * 2.2f), 1) * m.shift * 2.2f;
        if (again < 1.1f) { float e = Mathf.Sin(Mathf.PI * again / 1.1f); e *= e * w; if (job is not (Job.Healer or Job.Priest)) { p.hip.y -= .035f * e; p.rearHeel += 9 * e; } p.chest += 1 * e; p.twist += 6 * e * Mathf.Sin(again * 5.7f); }
    }

    /// <summary>Everything here is gone at the moment the blow counts (share 1 of the wind-up, nothing held).</summary>
    void Strikes(Pose p, Blow b)
    {
        float side = b.hit.twist >= b.coil.twist ? 1 : -1, much = Fated ? .5f : 1;          // a critical one is wound up and followed through already
        if (!landed)
        {
            float u = Mathf.Clamp01(raised / Mathf.Max(.01f, strike.windup));
            // Gathered: down and back into the legs, the shoulders wound a little further than the key pose.
            float gather = u < .75f ? Mathf.Sin(Mathf.PI * u / .75f) * much : 0;
            p.hip.y -= .040f * gather; p.hip.x -= .040f * gather; p.twist -= side * 10 * gather; p.turn -= side * 5 * gather; p.chest -= 4 * gather;
            // Thrown: the hips are ahead of the shoulders.
            float go = u > .72f ? Mathf.Sin(Mathf.PI * Mathf.InverseLerp(.72f, 1, u)) : 0;
            p.turn += side * 11 * go; p.pelvis += 4 * go; p.hip.y -= .022f * go;
            struck = -9; return;
        }
        float let = HeldFor < strike.hold ? 0 : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0, Mathf.Min(move.length - move.impact, .6f), clock - move.impact) * 1.15f);
        if (struck < 0) struck = 0; else if (!HitStopped) struck += Time.deltaTime;
        // Followed through: the body goes on where the blow went, and the shock of it runs through the knees.
        float on = Mathf.SmoothStep(0, 1, struck / .14f) * (1 - let) * much, shock = Mathf.Exp(-9 * struck) * Mathf.Sin(24 * struck);
        p.twist += side * 9 * on; p.turn += side * 6 * on; p.hip.x += .030f * on; p.chest += 5 * on - 4 * shock; p.hip.y -= .022f * shock;
        // Home through a lower middle, the arms last.
        float home_ = Mathf.Sin(Mathf.PI * let);
        p.hip.y -= .045f * home_; p.hip.x -= .020f * home_; p.twist -= side * 6 * home_; p.chest += 3 * home_; p.lead.y -= .035f * home_; p.rear.y -= .025f * home_;
    }

    /// <summary>A hit goes through her: the trunk is thrown past its pose and swings back, the arms come after it. One from the left, one from the right.</summary>
    void Takes(Pose p)
    {
        if (Since < sinceHit - .02f) hitSide = -hitSide; sinceHit = Since;
        float wave = Mathf.Exp(-5.5f * Since) * Mathf.Sin(19 * Since), late = Mathf.Exp(-5.5f * Since) * Mathf.Sin(19 * Since - 1.3f);
        bool low = current == "body";
        p.chest += (low ? 9 : -9) * wave; p.hip.x -= .035f * wave; p.hip.y -= (low ? .040f : .015f) * Mathf.Abs(wave);
        p.twist += hitSide * 11 * wave; p.turn += hitSide * 4 * wave; p.roll += hitSide * 2 * wave;
        p.lead.y += .05f * late; p.rear.y += .05f * late; p.rear.x -= .03f * late;
    }
}
