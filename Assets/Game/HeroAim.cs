using UnityEngine;

/// <summary>An ultimate the player sends where they want it: hold the card, drag, let go. A plain tap still calls Ask() and goes where it always went. The screen that reads the finger asks here what this hero can aim at and where it would really go, and draws that; nothing of the picture is in this file.</summary>
public partial class Hero
{
    /// <summary>What the player can choose: nothing (it works on the whole team), a place on the ground, or one enemy.</summary>
    public enum Aiming { None, Place, Enemy }
    public Aiming Aims => AimsOf(0);
    public Aiming AimsOf(int n) => half != Half.None ? Form switch { Form.Sister => half == Half.Eva ? Aiming.Enemy : Aiming.Place, Form.Bow when n == CallOwn => Aiming.Place, _ => Aiming.None } : job switch { Job.Warrior => Aiming.Place, Job.Assassin => Aiming.Enemy, Job.Mage => Aiming.Place, _ => Aiming.None };
    /// <summary>Metres from her to the farthest place she can choose (0: the whole field), and how wide the blow is around it: hard within core, weaker up to wide.</summary>
    public (float reach, float core, float wide) AimSize => AimSizeOf(0);
    public (float reach, float core, float wide) AimSizeOf(int n) => half != Half.None ? AimsOf(n) != Aiming.Place ? (0, 0, 0) : Form == Form.Sister ? (CallFar, 0, CallWide) : (StarFar, StarCore, StarWide) : job == Job.Warrior ? (Reach_, CoreWide, CycloneWide) : Starry ? (NightFar, 0, NightWide) : (0, 0, 0);

    bool sent, sending; Vector3 goal; Fighter prize;          // sent: this order has an aim of its own; sending: the ultimate under way has one; goal: the place; prize: the enemy

    /// <summary>Where the ultimate would go if the finger were lifted over this place now. False: nobody and nothing is there to be chosen.</summary>
    public bool Aimed_(Vector3 finger, out Vector3 at, out Fighter who) => Aimed_(0, finger, out at, out who);
    public bool Aimed_(int n, Vector3 finger, out Vector3 at, out Fighter who)
    {
        at = transform.position; who = null; var aims = AimsOf(n); if (!Alive || aims == Aiming.None) return false;
        if (aims == Aiming.Place) { at = Inside(Flat(transform.position) + Vector3.ClampMagnitude(Flat(finger - transform.position), AimSizeOf(n).reach)); return true; }
        float least = 1e9f; foreach (var f in All) if (f is Foe { Alive: true, Safe: false } r && Mathf.Abs(r.transform.position.x) <= Edge) { float d = Flat(r.transform.position - finger).magnitude; if (d < least) { least = d; who = r; } }
        if (!who) return false; at = Flat(who.transform.position); return true;
    }

    /// <summary>The finger was lifted there: the ultimate goes to that place, or to the enemy nearest to it. Hers that cannot be aimed is simply called.</summary>
    public void Ask(Vector3 finger) => Ask(0, finger);
    public void Ask(int n, Vector3 finger)
    {
        if (!ReadyFor(n)) return; Ask(n); if (!Aimed_(n, finger, out goal, out prize)) return; sent = true;
    }

    /// <summary>The enemy the player has chosen, as long as it can be struck; otherwise the ultimate chooses as after a tap.</summary>
    Ranked Prize => sending && prize is Foe { Alive: true, Safe: false } f ? f : null;
}
