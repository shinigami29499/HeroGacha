using System.Collections.Generic;
using UnityEngine;

/// <summary>What the bodies of the Unquiet need of their own (Design/unquiet/UNQUIET.md): a stance that does not hide their light, the shield arm, the missing arm of the Eldest, the lights in the Lantern Eater. Looks only, but for the hand that strikes. Built by Setup.Unquiet, sent in by Arena.Body.</summary>
public partial class Foe
{
    /// <summary>fighter, shield, caster, giant, eldest or eater, of the soldiers (Soldiers.cs) soldier, spearman or captain; empty: the dark body of the field.</summary>
    public string kind = "";

    static Pose Over(Pose under, Vector3 lead, Vector3 leadElbow, Vector3 rear, Vector3 rearElbow, float pelvis, float chest, float turn, float twist)
    {
        var p = Pose.Mix(under, under, 0); p.lead = lead; p.leadElbow = leadElbow; p.rear = rear; p.rearElbow = rearElbow; p.pelvis = pelvis; p.chest = chest; p.turn = turn; p.twist = twist; return p;
    }
    static (Pose, Pose) Both(Vector3 lead, Vector3 leadElbow, Vector3 rear, Vector3 rearElbow, float pelvis, float chest, float turn, float twist) => (Over(Poses.Guard, lead, leadElbow, rear, rearElbow, pelvis, chest, turn, twist), Over(Poses.Sink, lead, leadElbow, rear, rearElbow, pelvis, chest, turn, twist));
    static readonly (Pose up, Pose low)
        Bearer = Both(new(.62f, -.42f, -.02f), new(-.2f, -.6f, -1), new(.1f, -.72f, .3f), new(-.6f, -.3f, 1), 2, 4, 40, 34),
        Huge = Both(new(.34f, -.72f, -.42f), new(-.5f, -.1f, -1), new(.3f, -.74f, .46f), new(-.5f, -.1f, 1), 3, 6, 30, 24),
        Eater_ = Both(new(.2f, -.74f, -.56f), new(-.5f, -.1f, -1), new(.14f, -.74f, .6f), new(-.5f, -.1f, 1), 3, 6, 30, 24);

    /// <summary>The same pose with the arms exchanged and the body square to the opponent: the shield sits on one arm, and with the other side to the front it would point backwards.</summary>
    static Pose Crossed(Pose p)
    {
        if (crossed.TryGetValue(p, out var c)) return c; static Vector3 N(Vector3 v) => new(v.x, v.y, -v.z);
        c = Pose.Mix(p, p, 0); c.lead = N(p.rear); c.rear = N(p.lead); c.leadElbow = N(p.rearElbow); c.rearElbow = N(p.leadElbow); c.staff = N(p.staff); c.turn = 10; c.twist = 4; return crossed[p] = c;
    }
    static readonly Dictionary<Pose, Pose> crossed = new();
    /// <summary>The shield sits on the right forearm, and the Eldest has only its right hand (files of d7dd3801): enemies nearly always face left, and so both are on the side of the one who looks. For files made the other way round: true.</summary>
    static readonly bool ShieldLeft = false;
    Pose Armed(Pose p) => Right == ShieldLeft ? p : Crossed(p);

    protected override Pose Resting => Soldier ? Drawn_(false) : kind switch { "shield" => Armed(Bearer.up), "giant" or "eldest" => Huge.up, "eater" => Eater_.up, _ => base.Resting };
    protected override Pose Sunken => Soldier ? Drawn_(true) : kind switch { "shield" => Armed(Bearer.low), "giant" or "eldest" => Huge.low, "eater" => Eater_.low, _ => base.Sunken };
    protected override Pose Winning => Poses.Gloat(kind, Resting, Time.time + home, gloat_); readonly Pose gloat_ = new();
    protected override Vector3 Glad => kind switch { "fighter" or "giant" => new(-22, 60, 0), "eater" => new(16, 50, 8), "caster" => new(-14, 66, 6), _ => new(-6, 66, 2) };
    protected override Pose Shelter => kind == "shield" || RankOf(kind) == Watch.Guard ? Armed(Poses.ShieldBlock) : base.Shelter;
    protected override Pose ShieldUp => Sentinel ? Armed(Wall.up) : base.ShieldUp;

    /// <summary>The Eldest has only one hand: no blow with the other. east: the opponent stands to the right.</summary>
    bool Lacks(string blow, bool east) => kind == "eldest" && Poses.Find(blow) is { } b && Poser.Bone(b.part, east) == (ShieldLeft ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand);

    /// <summary>One light burns in the Lantern Eater from the beginning, and one more for each it swallows.</summary>
    void Glow() { if (kind == "eater") Burn_(1 + eaten); }
}
