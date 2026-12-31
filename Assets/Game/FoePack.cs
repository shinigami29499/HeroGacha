using UnityEngine;

/// <summary>The small monsters (owner, 1 January 2027: "small monster now spawn in stack of 3 , smaller and weaker"): where one came before, a pack of three comes, each smaller and weaker. Small are the plain fighters, the assassins and the throwers of the Gloam. One of a kind stay the shield bearers, the warrior who breaks up dashes, the one who strikes crushing blows (Arena.Strong), giants, mini bosses, and the soldiers of both kingdoms, who are people and fight in a line of their own (FoeWatch.cs). Arena sends the packs.</summary>
public partial class Foe
{
    public const int PackMany = 3;
    /// <summary>Of one of the three, against the one that came before: height, health, and the damage of each blow and throw. Not constants: the simulator tries others (PACK).</summary>
    public static float PackSize = .75f, PackLife = .45f, PackBlow = .45f;
    const float PackSide = .30f, PackBack = .52f;          // metres: how far the two behind stand to the side of the first one and behind it

    /// <summary>Only for checks that compare: false, and every enemy comes alone and as big as before.</summary>
    public static bool InPacks = true;

    /// <summary>One of a pack. It never strikes a crushing blow: that is for the big ones.</summary>
    public bool Small { get; private set; }
    public static bool Packs(Job job, bool drilled, bool giant, Watch post) => InPacks && !giant && !drilled && post == Watch.None && (job is Job.Warrior or Job.Assassin or Job.Ranger);
    /// <summary>Where number part of a pack comes in, from the place of the pack: one ahead, two behind it.</summary>
    public static Vector3 InPack(int part) => part == 0 ? Vector3.zero : new(PackBack, 0, part == 1 ? PackSide : -PackSide);
    /// <summary>Before it wakes up.</summary>
    public void Shrink() { Small = true; transform.localScale = Vector3.one * PackSize; }

    /// <summary>What this one's blows hurt, against the numbers of its blow. Normal stays that of a big one, so a small blow also pushes and staggers less.</summary>
    float Hurts => Small ? Fury * PackBlow : Fury;
    /// <summary>How far its blow reaches: its arms are shorter.</summary>
    float Arm(string blow) => Small ? Reach(blow) * PackSize : Reach(blow);
}
