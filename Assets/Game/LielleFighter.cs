using UnityEngine;

/// <summary>Where Lielle's own moves (LielleMoves.cs) come into the fight. All of it only while her body carries the rapier: on the borrowed body she moves like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body, with the blade in its hand.</summary>
    bool Fences => Frame.Blade is { Katana: false, Great: false };
    /// <summary>His own body, with the greatsword in its hand.</summary>
    bool Cleaves => Frame.Blade is { Great: true };
    protected override Blow Own(in Strike s) { if (Armed) return Struck_(s); if (Sworded) return Sword_(s); if (Hews) return Hewn_(s); if (Slices) return Cut_(s); if (Conjures) return SolenneMoves.Shoos; if (!Fences) return null; Frame.Blade.Struck = Time.frameCount; swung = Time.time; return (Wandering ? SuyinMoves.For(s) : LielleMoves.For(s)).At(Right); }
    protected override Pose Resting => Cleaves ? ReinhartMoves.Stance.At(Right) : Fences && Wandering ? SuyinMoves.Ready(Right, false, Time.time - swung) : Fences ? LielleMoves.Stance.At(Right) : Armed ? Stands_(false) : Hews ? IsveigMoves.Stance : Slices ? Guards : Conjures ? SolenneMoves.Stance : base.Resting; protected override Pose Sunken => Cleaves ? ReinhartMoves.Low.At(Right) : Fences && Wandering ? SuyinMoves.Ready(Right, true, Time.time - swung) : Fences ? LielleMoves.Low.At(Right) : Armed ? Stands_(true) : Hews ? IsveigMoves.Low : Slices ? Stancing ? Guards : AmaranteMoves.Low.At(Right) : Conjures ? SolenneMoves.Low : base.Sunken;
    protected override Pose Reeling(bool low) => Cleaves ? (low ? ReinhartMoves.Folded : ReinhartMoves.Struck).At(Right) : Fences && Wandering ? (low ? SuyinMoves.Folded : SuyinMoves.Struck).At(Right) : Fences ? (low ? LielleMoves.Folded : LielleMoves.Struck).At(Right) : Hews ? low ? IsveigMoves.Folded : IsveigMoves.Struck : Slices ? (low ? AmaranteMoves.Folded : AmaranteMoves.Struck).At(Right) : Conjures ? low ? SolenneMoves.Folded : SolenneMoves.Struck : base.Reeling(low); protected override Pose Tottering => Cleaves ? ReinhartMoves.Totters.At(Right) : Fences && Wandering ? SuyinMoves.Totters.At(Right) : Fences ? LielleMoves.Totters.At(Right) : Hews ? IsveigMoves.Totters : Slices ? AmaranteMoves.Totters.At(Right) : Conjures ? SolenneMoves.Totters : base.Tottering;
    /// <summary>Suyin gives way, rolls off and comes up low with the blade at the enemy (SuyinMoves.cs).</summary>
    protected override Tumble.Falling Tumbles_ => Fences && Wandering ? SuyinMoves.Falls(Right) : base.Tumbles_;
    protected override Pose Jolted => Fences && Wandering ? SuyinMoves.Struck.At(Right) : base.Jolted; protected override Pose Towed_ => Fences && Wandering ? SuyinMoves.Totters.At(Right) : base.Towed_; protected override Pose Flung_ => Fences && Wandering ? SuyinMoves.Falls(Right).arched : base.Flung_;
    protected override Pose Airs(float fall) => Fences && Wandering ? SuyinMoves.Airs(Right, fall) : base.Airs(fall);
    protected override Pose Winning => Cleaves ? ReinhartMoves.Won.At(Right) : Fences && Wandering ? SuyinMoves.Won.At(Right) : Fences ? LielleMoves.Won.At(Right) : Armed ? Won_ : Hews ? IsveigMoves.Won : Slices ? AmaranteMoves.Won.At(Right) : Conjures ? Yawns_ : base.Winning;
    /// <summary>In victory her head leans towards the finger at her lips, the face lifted about 8 degrees and turned to us so that the slanted camera sees it, and she stands so for a moment longer.</summary>
    protected override Vector3 Glad => Fences ? new(-18, Right ? 88 : 64, Right ? -6 : 6) : Conjures ? new(-6, 72, 3) : base.Glad; float Cheers => Conjures ? 2.3f : 1.8f;          // long enough to be seen
    protected override bool Skims => Fences && (Rushing || Piercing) || (Hews || Slices || Conjures) && Rushing;
    protected override Pose Carries(Pose run) => Cleaves ? ReinhartMoves.Carried(run, Right) : Fences ? LielleMoves.Carried(run, Right, Softly > .5f ? 1 : 0) : Armed ? Carries_(run) : Hews ? IsveigMoves.Carried(run) : Slices ? AmaranteMoves.Carried(run, Right, Softly > .5f ? 1 : 0) : Conjures ? Glides_(run) : base.Carries(run);
    /// <summary>Suyin at rest, her hand at the hat: she turns her face to us, so that the slanted camera sees both eyes under the rim, and lifts the chin. In the run and the blows she looks at the enemy. 0 to 1.</summary>
    float Unhides => Fences && Wandering && Showing is "idle" or "rest" ? Frame.Blade.Lifts : 0;
    /// <summary>The way of a dash: down first when she has the time for it, then flat over the floor.</summary>
    Pose Darts(float down, float off) { var p = down < 1 ? Pose.Mix(Posed, Crouched, Mathf.SmoothStep(0, 1, down)) : Pose.Mix(Crouched, Dashed, Mathf.SmoothStep(0, 1, off)); return p; }
    Pose Crouched => (Wandering ? SuyinMoves.Crouch : LielleMoves.Crouch).At(Right); Pose Dashed => (Wandering ? SuyinMoves.Dash : LielleMoves.Dash).At(Right); float swung = -9;          // swung: when the last picture of a blow of hers was
}
