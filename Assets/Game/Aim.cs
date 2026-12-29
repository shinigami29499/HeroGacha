using UnityEngine;

/// <summary>What is seen on the ground while the player holds an ultimate and drags to choose where it goes (owner's wish for 1.26). The screen that reads the finger calls At in every picture and Off when the finger is lifted or the drag given up; it needs to know nothing about the drawing. The rules are asked here (HeroAim.cs), so the mark always shows where the ultimate would really go.
/// Lin: the marker of her Dragon Flame, inner and outer reach, but pale instead of orange until she leaps, and a thin edge round her as far as she can leap, so the player sees why the mark stops. Lielle: a ring round the feet of the enemy it would strike. A hero whose ultimate cannot be aimed has no mark.</summary>
public static class Aim
{
    /// <summary>Metres from the feet of the chosen enemy to the ring: just outside a body of the usual size; a larger one gets a larger ring.</summary>
    const float Round = .62f;
    static int mark, far, great; static Hero of; static Fighter on; static Vector3 spot;
    /// <summary>For the checks: whether a mark is there, and where it lies.</summary>
    public static (bool there, Vector3 at) Now { get { bool there = mark != 0 && Areas.State(mark).there > 0; return (there, there ? spot : Vector3.zero); } }

    /// <summary>finger: the place on the ground under it; n: which of her ultimates (Hero.Greats). False: there is nothing to aim at, and no mark is seen.</summary>
    public static bool At(Hero hero, Vector3 finger, int n = 0)
    {
        if (!hero || !hero.Aimed_(n, finger, out var at, out var who)) { Off(); return false; }
        if (hero != of || n != great) Off(); var size = hero.AimSizeOf(n); bool place = hero.AimsOf(n) == Hero.Aiming.Place, flame = hero.job == Job.Warrior;
        // Another enemy: a new ring, the old one fades where it was, so the eye follows the choice.
        if (!place && who != on) Off();
        if (Areas.State(mark).there < 0)
        {
            mark = place ? (flame ? Areas.Show(Areas.Kind.Aim, Areas.Sign.Fire, at, size.wide, 0, Areas.Add.Dragons) : Areas.Show(Areas.Kind.Aim, Areas.Sign.None, at, size.wide, 0)) : Areas.Show(Areas.Kind.Aim, Areas.Sign.None, at, Round * Mathf.Max(1, who.transform.lossyScale.y), 0);
            if (place && size.core > 0) Areas.Core(mark, size.core); Areas.Open(mark);          // under the finger at once, also while the game stands still
        }
        if (size.reach > 0)
        {
            if (Areas.State(far).there < 0) { far = Areas.Show(Areas.Kind.Aim, Areas.Sign.None, hero.transform.position, size.reach, 0); Areas.Thin(far); Areas.Open(far); }
            Areas.Move(far, hero.transform.position); Areas.Grow(far, 0);
        }
        of = hero; great = n; on = who; spot = at; Areas.Move(mark, at); Areas.Grow(mark, 0); return true;
    }

    /// <summary>The finger is lifted or the drag was given up. The mark fades; the one of the ultimate itself comes from its own rules.</summary>
    public static void Off() { if (mark != 0) Areas.Drop(mark); if (far != 0) Areas.Drop(far); mark = far = 0; of = null; on = null; }
}
