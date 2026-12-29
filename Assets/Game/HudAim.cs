using UnityEngine;

/// <summary>Sends an ultimate by hand (HeroAim.cs has the rules): the finger goes down on its picture and is drawn out onto the field; there the ground shows where it would really go (Aim.cs draws it), and lifting the finger sends it. Drawn back onto the cards it is called off. A tap and a finger that stays work as before (Tap).
/// Whose ultimate works on the whole team, the same movement simply calls it.</summary>
public partial class Hud
{
    const float Above = .07f;          // of the height of the glass: so far above the finger lies the place, or the finger would hide it

    /// <summary>Every picture while the finger is down on this ultimate. True: it has left the cards, so from now on it aims and does not read.</summary>
    static bool Drawn_(Hero h, int n, Vector2 finger, bool reads, bool already)
    {
        if (!one) return already; bool ready = h && h.ReadyFor(n) && !h.Casting && !Fx.Paused, off = !OnBlocks(finger);
        if (!already && (!off || !ready || reads && h.AimsOf(n) == Hero.Aiming.None)) return false;
        if (ready && off) Aim.At(h, Ground(finger), n); else Aim.Off(); return true;
    }

    /// <summary>The finger was lifted there, or null: something took it away.</summary>
    static void Loose(Hero h, int n, Vector2? finger)
    {
        Aim.Off(); if (!one) return; if (finger is not { } at || OnBlocks(at) || !h || !h.ReadyFor(n) || h.Casting || Fx.Paused) return;
        if (StoryRun.On && n == Hero.CallGreat) { Had(Tip.Ultimate); if (h.AimsOf(n) != Hero.Aiming.None) Had(Tip.Aim); } Sound.Play(Cue.Press); if (h.AimsOf(n) == Hero.Aiming.None) h.Ask(n); else h.Ask(n, Ground(at));
    }

    /// <summary>The place on the ground a little above the finger.</summary>
    static Vector3 Ground(Vector2 finger)
    {
        finger.y = Mathf.Min(finger.y + Screen.height * Above, Screen.height); var ray = Camera.main.ScreenPointToRay(finger); if (ray.direction.y > -.01f) return ray.origin; var at = ray.GetPoint(-ray.origin.y / ray.direction.y); at.y = 0; return at;
    }
}
