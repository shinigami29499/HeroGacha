#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Only for checks: the default block works inside the front angle of the class and nowhere else, and evading does not care (owner, 28 December 2026). Judged within one picture: one hero and one enemy, the other one set all round them.</summary>
public partial class Hero
{
    /// <summary>Only for checks: a line for each rule, ok or WRONG.</summary>
    public static List<string> Angles()
    {
        var me = Team.Find(h => h.Alive); var foe = All.OfType<Foe>().First(f => f.Alive && !f.Giant && !f.Dummy); var lines = new List<string>(); int fine = 0;
        var was = (me.job, me.Kit, me.transform.position, me.transform.rotation, foeJob: foe.job, there: foe.transform.position, turn: foe.transform.rotation, me.Aim, aim: foe.Aim);
        foreach (var job in new[] { Job.Warrior, Job.Knight, Job.Assassin, Job.Mage, Job.Ranger, Job.Healer, Job.Supporter })
            foreach (bool hero in new[] { true, false })
                foreach (bool shot in new[] { false, true })
                {
                    me.job = job; me.Kit = global::Kit.Of(job); foe.job = job; Ranked defender = hero ? me : foe, other = hero ? foe : me; defender.Put(Vector3.zero); defender.Look_(Vector3.right);
                    float angle = Stats.Of(job).angle, chance = hero ? me.Kit.block : Stats.Of(job).block; string wrong = null;
                    for (int degrees = -180; degrees <= 180 && wrong == null; degrees += 5)
                    {
                        if (Mathf.Abs(Mathf.Abs(degrees) - angle / 2) < 2) continue;          // the edge itself
                        var from = Quaternion.AngleAxis(degrees, Vector3.up) * Vector3.right; other.Put(from * 1.5f); var s = new Strike { damage = 1, shot = shot, way = shot ? -from : Vector3.zero }; if (shot) other.Put(-from * 1.5f);          // a shot is judged by the way it flies, wherever the sender stands by now
                        int blocks = 0, evades = 0; const int Rolls = 1000;
                        for (int i = 0; i < Rolls; i++) { float luck = (i + .5f) / Rolls; if (hero) { int r = me.Rolled(other, s, luck); if (r == 1) evades++; if (r == 2) blocks++; } else if (foe.Guards_(other, s, luck)) blocks++; }
                        bool inside = angle > 0 && Mathf.Abs(degrees) <= angle / 2; float want = inside ? chance : 0;
                        if (Mathf.Abs(blocks / (float)Rolls - want) > .002f || hero && Mathf.Abs(evades / (float)Rolls - me.Kit.evade) > .002f) wrong = $"at {degrees} degrees blocks {blocks / 10f:0.0} %, should be {want * 100:0.0} %; evades {evades / 10f:0.0} %";
                    }
                    if (wrong == null) fine++; else lines.Add($"blocks: {(hero ? "hero" : "enemy")} {job}, {(shot ? "shot" : "by hand")}: {wrong} WRONG");
                }
        // An open dome stops a blow from behind too: no angle is asked there.
        { me.job = Job.Warrior; me.Kit = global::Kit.Of(me.job); me.Put(Vector3.zero); me.Look_(Vector3.right); foe.Put(Vector3.left * 1.5f); float health = me.Health; me.guard = 0; bool stopped = me.Parry(foe, new Strike { damage = 1 }, me.transform.position); me.guard = -1; lines.Add($"blocks: a blow from behind {(stopped && me.Health == health ? "is stopped by the dome ok" : "goes through the dome WRONG")}"); }
        me.job = was.job; me.Kit = was.Kit; foe.job = was.foeJob; me.Put(was.position); me.transform.rotation = was.rotation; me.Look_(was.Aim); foe.Put(was.there); foe.transform.rotation = was.turn; foe.Look_(was.aim);
        lines.Insert(0, $"blocks: {fine} of {fine + lines.Count - 1} set sweeps right (7 classes, hero and enemy, by hand and shot, all round) {(fine == 28 ? "ok" : "WRONG")}");
        return lines;
    }
}
#endif
