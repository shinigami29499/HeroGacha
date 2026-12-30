using UnityEngine;

/// <summary>Lin's blows drawn bigger (owner, 30 December 2026: "research and apply new motiom for me", Design/MOTION.md): wound up further and lower, and carried through past the hit.
/// The pose in which a blow counts is left as it was, so reach and time are those of before.</summary>
public static partial class Poses
{
    static Poses()
    {
        foreach (var name in new[] { "linhook", "backhook", "leadjab", "liver", "coverfist", "evadeblow" }) Bigger(skills[name], 1.6f, true);
        foreach (var name in new[] { "linkick", "linlow", "linside", "linknee" }) Bigger(skills[name], .4f, false);
        var up = skills["dragon"].coil; up.chest -= 16; up.pelvis -= 8; up.twist += 14; up.rear.x -= .10f; up.lead.x += .12f;
    }

    static void Bigger(Blow b, float much, bool fists)
    {
        float side = b.hit.twist >= b.coil.twist ? 1 : -1; bool lead = b.part is Blow.Part.LeadHand, rear = b.part is Blow.Part.RearHand;
        var c = b.coil; c.twist -= side * 20 * much; c.turn -= side * 11 * much; c.chest -= 4 * much; c.hip.x -= .07f * much; c.hip.y -= (fists ? .09f : .04f) * much;
        if (lead) { c.lead.x -= .12f; c.lead.y -= .08f; } else if (rear) { c.rear.x -= .16f; c.rear.y -= .08f; }
        if (b.way != null) { b.way.twist -= side * 8 * much; b.way.hip.y -= .04f * much; }
        if (!fists || b.wide != null) return;
        var w = Pose.Mix(b.hit, b.hit, 0); w.twist += side * (lead ? 46 : 28); w.turn += side * 28; w.chest += 14; w.hip += new Vector2(.09f, -.12f); w.rearHeel += 12;
        var swept = Quaternion.AngleAxis(-52 * side, Vector3.up);
        if (lead) { w.lead = swept * w.lead; w.leadElbow = swept * w.leadElbow; } else { w.rear = (w.rear + Vector3.down * .34f + Vector3.back * .10f).normalized * .92f; }
        b.wide = w;
    }
}
