using UnityEngine;

/// <summary>Where Amarante's own moves (AmaranteMoves.cs) come into the fight. All of it only while her body carries the katana: on a borrowed body she moves like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body, with the katana in its hand.</summary>
    bool Slices => Frame.Blade is { Katana: true };
    Pose Guards => Stancing ? AmaranteMoves.Level.At(Right) : base.Guarded > 0 ? Pose.Mix(AmaranteMoves.Stance.At(Right), AmaranteMoves.Parries.At(Right), Mathf.SmoothStep(0, 1, base.Guarded)) : AmaranteMoves.Stance.At(Right);
    Blow Cut_(in Strike s) { Frame.Blade.Struck = Time.frameCount; return AmaranteMoves.For(s, kicks).At(Right); }

    readonly Pose fitted = new(); float near;
    /// <summary>With a blade, a sword or a spear the steel reaches the enemy, not the hand (owner, 30 December 2026). Whoever stands close (the fight decides how close, not this) is struck with the elbows bent and the hips held back: the fist stays on this side and the blade goes through. From Room on nothing changes; at Room less Closes it is all of it.</summary>
    protected override Pose Armslength(Pose p)
    {
        if (!(Fences || Slices || Armed && (Cutter || Angelic && !Afar))) return p;          // not the one who shoots
        var foe = target && target.Alive ? target : Nearest(3); if (!foe) return p; var to = foe.transform.position - transform.position; to.y = 0;
        float room = Slices ? 1.25f : 1.40f, goal = Mathf.Clamp01((room - to.magnitude) / Closes); if (nearAt != Time.frameCount) { near = nearAt < Time.frameCount - 1 ? goal : Mathf.MoveTowards(near, goal, 6 * Time.deltaTime); nearAt = Time.frameCount; }
        if (near <= 0) return p; var q = Pose.Mix(p, p, 0, fitted); Draws(ref q.lead); Draws(ref q.rear); q.hip.x -= Leans_ * near; return q;
        void Draws(ref Vector3 hand) { if (hand.x > Keeps) hand.x = Mathf.Lerp(hand.x, Keeps + (hand.x - Keeps) * Drawn_, near); }
    }
    int nearAt = -9; const float Closes = .50f, Keeps = .05f, Drawn_ = .30f, Leans_ = .17f;          // metres over which it comes on; a hand so far ahead of its shoulder stays as it is, of the rest this share is left; metres the hips go back

    Pose momentFrom; float momentAt = -9;          // the pose in which this moment of hers began, and when
    /// <summary>The pose of what Acts tells of her now (HeroBlade.cs); null: nothing.</summary>
    Pose Moment_
    {
        get
        {
            if (Cleaves && Alive && Act == "counter" && Time.time - ActedAt < .45f) { if (momentAt != ActedAt) { momentAt = ActedAt; momentFrom = Pose.Mix(Posed, Posed, 0); } return ReinhartMoves.Counters(momentFrom, Right, Time.time - ActedAt); }
            if (Cleaves && Alive && Act is "stand" or "wall")          // his skill and his ultimate; a step or a blow of his ends the picture early
            {
                bool wall = Act == "wall"; float age = Time.time - ActedAt; if (age > ActFor + (wall ? .45f : .22f) + ReinhartMoves.Rises || age > ActFor && Going.sqrMagnitude > .04f) return null;
                if (momentAt != ActedAt) { momentAt = ActedAt; momentFrom = Pose.Mix(Posed, Posed, 0); }
                return ReinhartMoves.Casts(momentFrom, Right, age, ActFor, wall);
            }
            if (Crossing_ is { } crosses) return crosses;
            if (!Slices || !Alive || Act is not ("parry" or "riposte" or "stance" or "sheathe" or "sever")) return null; float t = Time.time - ActedAt; if (t > ActFor + .60f) return null;
            if (Act is "sheathe" or "sever" && !casting) return null;          // broken off
            if (momentAt != ActedAt) { momentAt = ActedAt; momentFrom = Pose.Mix(Posed, Posed, 0); }
            bool cuts = Act is "riposte" or "sever"; if (cuts && t < .14f) Frame.Blade.Struck = Time.frameCount;
            return Act switch
            {
                "parry" => t < .42f ? AmaranteMoves.Turns(momentFrom, Right, t) : null,
                "riposte" => t < .40f ? AmaranteMoves.Answers(momentFrom, Right, t) : null,
                "stance" => t < .40f ? AmaranteMoves.Calls(momentFrom, Right, t) : null,
                "sheathe" => AmaranteMoves.Gathers(momentFrom, Right, t, SeverDraws),
                _ => AmaranteMoves.Severs(momentFrom, Right, t, SeverSheathes),
            };
        }
    }
}
