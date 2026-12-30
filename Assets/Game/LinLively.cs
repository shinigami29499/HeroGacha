using UnityEngine;

/// <summary>Lin's blows drawn bigger (owner, 30 December 2026: "research and apply new motiom for me", Design/MOTION.md): wound up further and lower, and carried through past the hit.
/// The pose in which a blow counts is left as it was, so reach and time are those of before.</summary>
public static partial class Poses
{
    static Poses()
    {
        foreach (var name in new[] { "linhook", "backhook", "leadjab", "liver", "coverfist", "evadeblow" }) Bigger(skills[name], 1.6f, true);
        foreach (var name in new[] { "linkick", "linlow", "linside", "linknee" }) Bigger(skills[name], .4f, false);
        foreach (var (name, run) in new[] { ("linhook", linhookRun), ("backhook", backhookRun), ("leadjab", leadjabRun), ("linkick", linkickRun), ("linlow", linlowRun), ("linside", linsideRun), ("coverfist", coverfistRun), ("evadeblow", evadeblowRun) }) if (System.Environment.GetEnvironmentVariable("OLD") == null) Capture(skills[name], run, 8);
        var up = skills["dragon"].coil; up.chest -= 16; up.pelvis -= 8; up.twist += 14; up.rear.x -= .10f; up.lead.x += .12f;
    }

    /// <summary>The captured run fitted to her: what her guard has more than the Muay Thai guard of the pack (chest open to us, hands, weight low) is laid on, fully at both ends and not at all at the hit;
    /// and at the hit she is drawn as before, the striking limb wholly, so that what reaches the enemy does not change.</summary>
    static void Capture(Blow b, Pose[] run, int at)
    {
        for (int i = 0; i < run.Length; i++)
        {
            float w = i < at ? 1 - .7f * i / at : .3f + .7f * (i - at) / (run.Length - 1 - at); var p = run[i];
            p.hip += (Boxer.hip - Thai.hip) * w; p.turn += (Boxer.turn - Thai.turn) * w; p.twist += (Boxer.twist - Thai.twist) * w; p.chest += (Boxer.chest - Thai.chest) * w; p.pelvis += (Boxer.pelvis - Thai.pelvis) * w;
            p.lead += (Boxer.lead - Thai.lead) * w; p.rear += (Boxer.rear - Thai.rear) * w; p.leadElbow += (Boxer.leadElbow - Thai.leadElbow) * w; p.rearElbow += (Boxer.rearElbow - Thai.rearElbow) * w;
            // the hand that does not strike stays home by her chin (rule P2, Design/BOXING.md), whatever the clip lets it do; her front to us, never her back
            if (b.part != Blow.Part.LeadHand) { p.lead = Vector3.Slerp(p.lead, Boxer.lead, .85f); p.leadElbow = Vector3.Lerp(p.leadElbow, Boxer.leadElbow, .85f); }
            if (b.part != Blow.Part.RearHand) { p.rear = Vector3.Slerp(p.rear, Boxer.rear, .85f); p.rearElbow = Vector3.Lerp(p.rearElbow, Boxer.rearElbow, .85f); }
            if (b.part is Blow.Part.LeadHand or Blow.Part.RearHand) { p.chest = Mathf.Clamp(p.chest, -5, 5); p.pelvis = Mathf.Clamp(p.pelvis, -5, 5); }          // a straight body in a punch (owner, 29 December 2026)
            p.turn = Mathf.Clamp(p.turn, 10, 110); p.twist = Mathf.Clamp(p.twist, 6, 125); p.leadHeel = Mathf.Min(p.leadHeel, p.leadFree > .5f ? 62 : 40); p.rearHeel = Mathf.Min(p.rearHeel, p.rearFree > .5f ? 62 : 40);
        }
        var peak = Pose.Mix(run[at], b.hit, .7f);
        switch (b.part)
        {
            case Blow.Part.LeadHand: peak.lead = b.hit.lead; peak.leadElbow = b.hit.leadElbow; break;
            case Blow.Part.RearHand: peak.rear = b.hit.rear; peak.rearElbow = b.hit.rearElbow; break;
            default: peak = Pose.Mix(b.hit, run[at], .25f); peak.hip = b.hit.hip; peak.leadFoot = b.hit.leadFoot; peak.rearFoot = b.hit.rearFoot; peak.leadFree = b.hit.leadFree; peak.rearFree = b.hit.rearFree; peak.leadKnee = b.hit.leadKnee; peak.rearKnee = b.hit.rearKnee; peak.leadHeel = b.hit.leadHeel; peak.rearHeel = b.hit.rearHeel; break;          // a kick reaches as before: the legs are ours, the trunk takes a quarter of the capture
        }
        peak.hip.x = b.hit.hip.x; run[at] = peak; run[at - 1] = Pose.Mix(run[at - 1], peak, .35f); b.run = run; b.at = at;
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
