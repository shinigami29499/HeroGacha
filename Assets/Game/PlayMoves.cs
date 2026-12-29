using System.Collections;
using UnityEngine;

/// <summary>Moves of the demo playground that are not a skill or a blow (owner, 28 December 2026: "movement ... walk, run, dash, teleport", "pose: victory ... down"). Each runs the real rules and animations of the game, brings her back to her post, ends by itself and leaves nothing behind. The list that offers them is in Playground.cs.
/// Lose, draw and injured wait until the design team has made their poses.</summary>
public static partial class Playground
{
    /// <summary>Where she goes from her post and back: 4 m away from the dummies, but not against the edge of the court; who stands too near to it goes towards them.</summary>
    static Vector3 Away(Vector3 home) { float room = home.x + Fighter.Edge - .2f; return home + Vector3.right * (room > 2.5f ? -Mathf.Min(4, room) : 3.4f); }

    internal static IEnumerator Walk() => GoThere(Pace.WalkMedium, 1);
    internal static IEnumerator Run() => GoThere(Who == Job.Healer ? Pace.RunLow : Pace.RunMedium, 0);
    /// <summary>The low dash to the nearest dummy, then she runs home. Celestia has none.</summary>
    internal static IEnumerator Dash()
    {
        if (Who == Job.Healer) yield break;
        var h = Star;
        h.Sprint(Near(h)); for (float t = 0; t < 2 && h.Alive && h.Sprinting; t += Time.deltaTime) yield return null;
        yield return Wait(.3f); yield return Home();
    }
    internal static IEnumerator Idle() { yield return Home(); yield return Wait(3); }
    internal static IEnumerator Victory() { yield return Home(); Star.Cheer(2.5f); yield return Wait(2.7f); }
    /// <summary>Slammed flat where she stands, and up again at once.</summary>
    internal static IEnumerator GetUp() { Star.Fresh(); Star.React(Fighter.Reaction.Slam, Vector3.zero); yield return Upright(); }
    /// <summary>Thrown down and dizzy on the floor: she lies for some seconds, tries to get up, sinks back, then stands.</summary>
    internal static IEnumerator Down()
    {
        var h = Star; var off = h.transform.position - Near(h).transform.position; off.y = 0;
        h.Fresh(); h.React(Fighter.Reaction.Throw, off.normalized * 1.2f, true); yield return Wait(1.3f); h.React(Fighter.Reaction.None, Vector3.zero, true, true); yield return Upright();
    }

    /// <summary>Raised threat: three dummies of one class, she goes by the nearest; then each of the two farther ones raises its threat in turn, and she turns to it. Only Lin: from afar a fighter in combat keeps its target.</summary>
    internal static IEnumerator Threaten()
    {
        if (Who == Job.Healer) yield break;
        int before = crowd; Gather(Mathf.Max(3, before)); yield return Home(); yield return Wait(.8f);
        for (int i = 1; i <= 2; i++) { dummies[i].Raise(300, 2); yield return Wait(2.2f); }
        yield return Wait(.6f); Gather(before);
    }

    internal static IEnumerator OnlyBlock() { Star.Bare(); return Struck(Hero.Fate.Block); }
    internal static IEnumerator OnlyEvade() { Star.Bare(); return Struck(Hero.Fate.Evade); }
    internal static IEnumerator BlockShot() { Star.Bare(); return Struck(Hero.Fate.Block, Foe.Order.Star); }

    static IEnumerator Upright() { yield return Wait(.3f); for (float t = 0; t < 8 && Star.Alive && (Star.Downed || Star.Stunned); t += Time.deltaTime) yield return null; yield return Wait(.3f); yield return Home(); }

    /// <summary>To a place behind her post and back, so fast, in a walk or a run.</summary>
    static IEnumerator GoThere(float pace, float soft)
    {
        var h = Star; Vector3 home = h.Post, there = Away(home);
        h.Stride_(pace, soft); h.Head_(there); yield return Arrive(h); if (h.Alive && h.Post == there) { h.Head_(home); yield return Arrive(h); }
        h.Stride_(0, 0);
    }
    static IEnumerator Home() { yield return Arrive(Star); }
    static IEnumerator Arrive(Hero h) { for (float t = 0; t < 7 && h.Alive; t += Time.deltaTime) { var gap = h.Post - h.transform.position; gap.y = 0; if (gap.magnitude <= .75f) break; yield return null; } yield return Wait(.25f); }
}
