using UnityEngine;

/// <summary>Where the own moves of Eva and Mor (EvamorMoves.cs) come into the fight. All of it only while their bodies carry their weapons (SpiritHand.cs): on a borrowed body they move like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body, with sword and ring or with the bow.</summary>
    public bool Armed => Frame.Spirit != null; bool Elder => half == Half.Eva;
    /// <summary>The weapons are there: while she fights. They come apart when she lies, has fallen or has won, and outside a fight the hands are free.</summary>
    public bool Wields => Alive && !Lying && current is not ("win" or "rest") && (Arena.Fighting || Playground.On);

    Blow Struck_(in Strike s) { Frame.Spirit.Struck = Time.frameCount; return Elder ? EvamorMoves.Eva(s, Joined) : EvamorMoves.Mor(s, Joined); }
    /// <summary>How she stands; Eva goes behind her ring when somebody is at her or aims at her (Stance.cs).</summary>
    Pose Stands_(bool low) => !Elder ? low ? EvamorMoves.MorSinks : EvamorMoves.MorStands : Pose.Mix(low ? EvamorMoves.EvaSinks : EvamorMoves.EvaStands, EvamorMoves.EvaBlocks, Mathf.SmoothStep(0, 1, base.Guarded));
    /// <summary>The common shield of a knight is an arm in front; hers is the ring.</summary>
    protected override float Guarded => Armed ? 0 : base.Guarded;
    Pose Carries_(Pose run) { var p = EvamorMoves.Carried(run, Elder); if (Elder && base.Guarded > 0) p = p.Armed(Pose.Mix(p, EvamorMoves.EvaBlocks, Mathf.SmoothStep(0, 1, base.Guarded))); return Signing(p) ?? p; }

    /// <summary>Where her feet go back to between the blows: Mor stands narrower than the others.</summary>
    protected override Pose Feet => Armed ? Elder ? EvamorMoves.EvaStands : EvamorMoves.MorStands : base.Feet;

    protected override bool Skirted => Armed;

    // ---- calls

    /// <summary>So long a call lasts, seconds; and so much later her next blow comes, or nobody would see it.</summary>
    public const float SignTime = .62f, SignHolds = .42f; Blow sign; float signed = -9, signFor = SignTime;
    /// <summary>She calls a skill that is no blow: only a look, the skill itself does not wait for it.</summary>
    void Sign(Blow call, float seconds = SignTime) { if (!Armed || !Alive || move != null) return; sign = call; signed = Time.time; signFor = seconds; next = Mathf.Max(next, seconds - SignTime + SignHolds); }
    /// <summary>The call over what she does; null: none now.</summary>
    Pose Signing(Pose under)
    {
        float t = (Time.time - signed) / signFor; if (sign == null || t >= 1) return null; static float S(float a, float b, float x) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, x));
        var arms = t < .24f ? Pose.Mix(under, sign.coil, S(0, .24f, t)) : t < .76f ? Pose.Mix(sign.coil, sign.hit, S(.24f, .44f, t)) : Pose.Mix(sign.hit, under, S(.76f, 1, t)); var p = under.Armed(arms); p.chest = arms.chest; p.twist = arms.twist; return p;
    }
    Pose Signs_ => Signing(Stands_(false));
}
