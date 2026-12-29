using UnityEngine;

/// <summary>Where Severine's own moves (SeverineMoves.cs) come into the fight. All of it only while her body carries the katana: on a borrowed body she moves like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body, with the katana in its hand.</summary>
    bool Slices => Frame.Blade is { Katana: true };
    Pose Guards => Stancing ? SeverineMoves.Level.At(Right) : base.Guarded > 0 ? Pose.Mix(SeverineMoves.Stance.At(Right), SeverineMoves.Parries.At(Right), Mathf.SmoothStep(0, 1, base.Guarded)) : SeverineMoves.Stance.At(Right);
    Blow Cut_(in Strike s) { Frame.Blade.Struck = Time.frameCount; return SeverineMoves.For(s, kicks).At(Right); }

    Pose momentFrom; float momentAt = -9;          // the pose in which this moment of hers began, and when
    /// <summary>The pose of what Acts tells of her now (HeroBlade.cs); null: nothing.</summary>
    Pose Moment_
    {
        get
        {
            if (!Slices || !Alive || Act is not ("parry" or "riposte" or "stance" or "sheathe" or "sever")) return null; float t = Time.time - ActedAt; if (t > ActFor + .60f) return null;
            if (Act is "sheathe" or "sever" && !casting) return null;          // broken off
            if (momentAt != ActedAt) { momentAt = ActedAt; momentFrom = Pose.Mix(Posed, Posed, 0); }
            bool cuts = Act is "riposte" or "sever"; if (cuts && t < .14f) Frame.Blade.Struck = Time.frameCount;
            return Act switch
            {
                "parry" => t < .42f ? SeverineMoves.Turns(momentFrom, Right, t) : null,
                "riposte" => t < .40f ? SeverineMoves.Answers(momentFrom, Right, t) : null,
                "stance" => t < .40f ? SeverineMoves.Calls(momentFrom, Right, t) : null,
                "sheathe" => SeverineMoves.Sheathes(momentFrom, Right, t, SeverDraws),
                _ => SeverineMoves.Severs(momentFrom, Right, t, SeverSheathes),
            };
        }
    }
}
