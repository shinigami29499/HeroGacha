using UnityEngine;

/// <summary>Where Lielle's own moves (LielleMoves.cs) come into the fight. All of it only while her body carries the rapier: on the borrowed body she moves like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body, with the blade in its hand.</summary>
    bool Fences => Frame.Blade is { Katana: false };
    protected override Blow Own(in Strike s) { if (Armed) return Struck_(s); if (Hews) return Hewn_(s); if (Slices) return Cut_(s); if (!Fences) return null; Frame.Blade.Struck = Time.frameCount; return LielleMoves.For(s).At(Right); }
    protected override Pose Resting => Fences ? LielleMoves.Stance.At(Right) : Armed ? Stands_(false) : Hews ? IsveigMoves.Stance : Slices ? Guards : base.Resting; protected override Pose Sunken => Fences ? LielleMoves.Low.At(Right) : Armed ? Stands_(true) : Hews ? IsveigMoves.Low : Slices ? Stancing ? Guards : SeverineMoves.Low.At(Right) : base.Sunken;
    protected override Pose Reeling(bool low) => Fences ? (low ? LielleMoves.Folded : LielleMoves.Struck).At(Right) : Hews ? low ? IsveigMoves.Folded : IsveigMoves.Struck : Slices ? (low ? SeverineMoves.Folded : SeverineMoves.Struck).At(Right) : base.Reeling(low); protected override Pose Tottering => Fences ? LielleMoves.Totters.At(Right) : Hews ? IsveigMoves.Totters : Slices ? SeverineMoves.Totters.At(Right) : base.Tottering;
    protected override Pose Winning => Fences ? LielleMoves.Won.At(Right) : Armed ? Won_ : Hews ? IsveigMoves.Won : Slices ? SeverineMoves.Won.At(Right) : base.Winning;
    /// <summary>In victory her head leans towards the finger at her lips, the face lifted about 8 degrees and turned to us so that the slanted camera sees it, and she stands so for a moment longer.</summary>
    protected override Vector3 Glad => Fences ? new(-18, Right ? 88 : 64, Right ? -6 : 6) : base.Glad; float Cheers => 1.8f;          // long enough to be seen
    protected override bool Skims => Fences && (Rushing || Piercing) || (Hews || Slices) && Rushing;
    protected override Pose Carries(Pose run) => Fences ? LielleMoves.Carried(run, Right, Softly > .5f ? 1 : 0) : Armed ? Carries_(run) : Hews ? IsveigMoves.Carried(run) : Slices ? SeverineMoves.Carried(run, Right, Softly > .5f ? 1 : 0) : base.Carries(run);
    /// <summary>The way of a dash: down first when she has the time for it, then flat over the floor.</summary>
    Pose Darts(float down, float off) { var p = down < 1 ? Pose.Mix(Posed, LielleMoves.Crouch.At(Right), Mathf.SmoothStep(0, 1, down)) : Pose.Mix(LielleMoves.Crouch.At(Right), LielleMoves.Dash.At(Right), Mathf.SmoothStep(0, 1, off)); return p; }
}
