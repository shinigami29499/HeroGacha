using UnityEngine;

/// <summary>Sends an ultimate by hand (HeroAim.cs has the rules): the finger goes down on its picture and is drawn out onto the field; there the ground shows where it would really go, and lifting the finger sends it. Drawn back onto the cards it is called off. A tap and a finger that stays work as before (Tap).
/// Whose ultimate works on the whole team, the same movement simply calls it.</summary>
public partial class Hud
{
    const float Above = .07f, Aimed = .9f;          // of the height of the glass: so far above the finger lies the place, or the finger would hide it; metres of the circle around a chosen enemy
    int aimReach, aimMark; Hero aims;

    /// <summary>Every picture while the finger is down on this ultimate. True: it has left the cards, so from now on it aims and does not read.</summary>
    static bool Aim(Hero h, Vector2 finger, bool reads, bool already)
    {
        if (!one) return already; bool ready = h && h.Ready && !h.Casting && !Fx.Paused, off = !OnBlocks(finger);
        if (!already) { if (!off || !ready || reads && h.Aims == Hero.Aiming.None) return false; one.aims = h; }
        one.AimAt(ready && off && h.Aims != Hero.Aiming.None && h.Aimed_(Ground(finger), out var at, out _) ? at : (Vector3?)null); return true;
    }

    /// <summary>The finger was lifted there, or null: something took it away.</summary>
    static void Loose(Hero h, Vector2? finger)
    {
        if (!one) return; one.AimAt(null); one.aims = null; if (finger is not { } at || OnBlocks(at) || !h || !h.Ready || h.Casting || Fx.Paused) return;
        if (StoryRun.On) { Had(Tip.Ultimate); if (h.Aims != Hero.Aiming.None) Had(Tip.Aim); } Sound.Play(Tones.Kind.Button); if (h.Aims == Hero.Aiming.None) h.Ask(); else h.Ask(Ground(at));
    }

    /// <summary>The place on the ground a little above the finger.</summary>
    static Vector3 Ground(Vector2 finger)
    {
        finger.y = Mathf.Min(finger.y + Screen.height * Above, Screen.height); var ray = Camera.main.ScreenPointToRay(finger); if (ray.direction.y > -.01f) return ray.origin; var at = ray.GetPoint(-ray.origin.y / ray.direction.y); at.y = 0; return at;
    }

    /// <summary>The marks on the ground (Areas): how far she can go, and the place itself with the reach of the blow. Null: none.</summary>
    void AimAt(Vector3? where)
    {
        if (where is not { } at) { Areas.Drop(aimReach); Areas.Drop(aimMark); aimReach = aimMark = 0; return; }
        var (reach, core, wide) = aims.AimSize; bool place = aims.Aims == Hero.Aiming.Place;
        if (aimMark == 0)
        {
            aimMark = Areas.Show(Areas.Kind.Attack, place ? Areas.Sign.Fire : Areas.Sign.None, at, place ? wide : Aimed, 0); if (place) Areas.Core(aimMark, core);
            if (reach > 0) { aimReach = Areas.Show(Areas.Kind.Attack, Areas.Sign.None, aims.transform.position, reach, 0); Areas.Thin(aimReach); }
        }
        Areas.Move(aimMark, at); Areas.Grow(aimMark, .5f); if (aimReach != 0) { Areas.Move(aimReach, aims.transform.position); Areas.Grow(aimReach, .5f); }          // they go by themselves when nobody feeds them
    }

    /// <summary>Only for checks: whether a place is shown now, and which.</summary>
    public static (bool on, Vector3 at) Aiming => one && one.aimMark != 0 ? (true, Areas.Where(one.aimMark).at) : default;
}
