using UnityEngine;

/// <summary>Reinhart and Suyin carry a sword in the right hand and have no blows of their own yet. The common blows are mirrored when a hero faces left, so the hand that struck changed with the side (owner, 31 December 2026: "Lielle still attack from wrong hand when swaping direction"; the same goes for every hero with a weapon). Both take the sword blows of LielleMoves.cs, which stand once for each side; Reinhart holds the shield before her through them.</summary>
public partial class Hero
{
    /// <summary>For the films (FilmCheck.cs): in a blow of a hero with a blade, the empty hand is farther ahead than the sword hand by more than 10 cm.</summary>
    public bool WrongHand
    {
        get
        {
            if (Frame.Blade == null || move == null) return false; var a = GetComponent<Animator>(); var apart = a.GetBoneTransform(HumanBodyBones.LeftHand).position - a.GetBoneTransform(HumanBodyBones.RightHand).position;
            return Vector3.Dot(apart, transform.forward) > .10f;
        }
    }
    Transform sword_; bool sought_;
    bool Sworded
    {
        get
        {
            if (!sought_) { sought_ = true; var hand = job is Job.Guard or Job.Wanderer ? GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightHand) : null; sword_ = hand ? hand.Find("Sword") : null; }
            return sword_;
        }
    }
    readonly System.Collections.Generic.Dictionary<Blow, Blow> shielded_ = new();
    Blow Sword_(in Strike s)
    {
        if (Wandering) { Frame.Blade.Struck = Time.frameCount; return SuyinMoves.For(s).At(Right); }
        var blow = LielleMoves.For(s).At(Right); if (job != Job.Guard) return blow;
        if (!shielded_.TryGetValue(blow, out var kept))
        {
            bool right = Right; Pose Held(Pose p) { if (p == null) return null; var q = Pose.Mix(p, p, 0); if (right) { q.lead = new(.50f, -.22f, -.06f); q.leadElbow = new(-.2f, -1, -.5f); } else { q.rear = new(.42f, -.24f, -.20f); q.rearElbow = new(-.2f, -1, -.5f); } return q; }
            shielded_[blow] = kept = new Blow { part = blow.part, swing = blow.swing, coil = Held(blow.coil), way = Held(blow.way), hit = Held(blow.hit), back = Held(blow.back) };
        }
        return kept;
    }
}
