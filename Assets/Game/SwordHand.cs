using UnityEngine;

/// <summary>Reinhart and Suyin carry a sword in the right hand and have no blows of their own yet. The common blows are mirrored when a hero faces left, so the hand that struck changed with the side (owner, 31 December 2026: "Lielle still attack from wrong hand when swaping direction"; the same goes for every hero with a weapon). Both take the sword blows of LielleMoves.cs, which stand once for each side; Reinhart holds the shield before her through them.</summary>
public partial class Hero
{
    /// <summary>For the checks: which way the hero looks, how far each hand is ahead of the chest along that way (right, left; metres) and what the blow is.</summary>
    public string Hands()
    {
        var a = GetComponent<Animator>(); var chest = a.GetBoneTransform(HumanBodyBones.UpperChest).position; var ahead = transform.forward;
        float At(HumanBodyBones b) => Vector3.Dot(a.GetBoneTransform(b).position - chest, ahead);
        return System.FormattableString.Invariant($"right {Right} east {poser.East} way {ahead.x:0.0} {ahead.z:0.0} hands R {At(HumanBodyBones.RightHand):0.00} L {At(HumanBodyBones.LeftHand):0.00} {Showing} {move?.name} own {(move != null && Own(strike) != null)} fences {Fences} struck {landed} blow {(move != null && Own(strike) is { } k ? $"part {k.part} hit L {k.hit.lead.x:0.00} R {k.hit.rear.x:0.00}" : "-")} laid {(Laid == null ? "-" : $"lead {Laid.lead.x:0.00} rear {Laid.rear.x:0.00}")} share {LaidShare:0.00}");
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
        var blow = LielleMoves.For(s).At(Right); if (job != Job.Guard) return blow;
        if (!shielded_.TryGetValue(blow, out var kept))
        {
            bool right = Right; Pose Held(Pose p) { if (p == null) return null; var q = Pose.Mix(p, p, 0); if (right) { q.lead = new(.50f, -.22f, -.06f); q.leadElbow = new(-.2f, -1, -.5f); } else { q.rear = new(.42f, -.24f, -.20f); q.rearElbow = new(-.2f, -1, -.5f); } return q; }
            shielded_[blow] = kept = new Blow { part = blow.part, swing = blow.swing, coil = Held(blow.coil), way = Held(blow.way), hit = Held(blow.hit), back = Held(blow.back) };
        }
        return kept;
    }
}
