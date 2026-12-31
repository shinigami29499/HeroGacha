using UnityEngine;

/// <summary>Reinhart and Suyin carry a sword in the right hand. The common blows are mirrored when a hero faces left, so the hand that struck changed with the side (owner, 31 December 2026: "Lielle still attack from wrong hand when swaping direction"; the same goes for every hero with a weapon). Both take blows that stand once for each side: Suyin those of LielleMoves.cs, Reinhart his own (ReinhartMoves.cs).</summary>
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
            if (!sought_) { sought_ = true; var hand = job is Job.Guard or Job.Wanderer ? GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightHand) : null; sword_ = hand ? hand.Find(job == Job.Guard ? "Greatsword" : "Sword") : null; }
            return sword_;
        }
    }
    Blow Sword_(in Strike s)
    {
        if (job != Job.Guard) return LielleMoves.For(s).At(Right);
        if (Frame.Blade != null) Frame.Blade.Struck = Time.frameCount;
        return ReinhartMoves.For(s).At(Right);
    }
}
