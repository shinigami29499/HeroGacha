using UnityEngine;

/// <summary>The player taps an enemy: for WantedFor seconds the heroes who are free take it as their target (Targets.cs). Whoever is locked or in a duel goes on with that. A ring on the floor shows it.</summary>
public partial class Hero
{
    const float WantedFor = 6, Touch = .075f;          // seconds; how near to the finger, as a share of the height of the screen
    static Foe wanted; static float wantedTill; static int wantedRing;
    /// <summary>The enemy the player has pointed at, or null.</summary>
    public static Foe Wanted => wanted && wanted.Alive && Time.time < wantedTill ? wanted : null;

    public static void PointAt(Foe foe)
    {
        if (!foe || !foe.Alive) return; wanted = foe; wantedTill = Time.time + WantedFor; foreach (var h in Team) if (h) h.look_ = Mathf.Min(h.look_, 0);
        Areas.Drop(wantedRing); wantedRing = Areas.Last(Areas.Kind.Attack, Areas.Sign.None, Flat(foe.transform.position), foe.Giant ? 1 : .7f, WantedFor); Areas.Thin(wantedRing);
    }
    /// <summary>Every picture, from the enemy itself: the ring stays under it and goes with it.</summary>
    public static void Ring(Foe foe) { if (wantedRing == 0 || foe != wanted) return; if (Wanted) Areas.Move(wantedRing, foe.transform.position); else { Areas.Drop(wantedRing); wantedRing = 0; } }

    /// <summary>A finger tapped the free part of the fight. Only an enemy close to it counts.</summary>
    public static void Tapped(Vector2 screen)
    {
        var lens = Camera.main; if (!lens || !Arena.Fighting || Playground.On) return; Foe best = null; float least = Screen.height * Touch;
        foreach (var f in All) if (f is Foe { Alive: true } foe) { var p = lens.WorldToScreenPoint(foe.Drawn + Vector3.up * (foe.Giant ? .9f : .6f)); if (p.z <= 0) continue; float d = ((Vector2)p - screen).magnitude / (foe.Giant ? 1.45f : 1); if (d < least) { least = d; best = foe; } }
        if (best) PointAt(best);
    }
}
