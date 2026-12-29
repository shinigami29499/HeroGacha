using UnityEngine;

/// <summary>How the dark wolf holds itself: Mor's true form. Every key pose is written for one side: the near paw is the one on the side of the viewer (WolfBody.cs mirrors it when the wolf turns round).
/// All lengths are metres on a wolf that is 1.05 m high at the shoulder, all angles degrees. It is a hunter: the head low, no blow without a way to the enemy, and it never stands upright like a person.</summary>
public class Beast
{
    /// <summary>How far the hips and the chest are from where they stand at rest: ahead, up.</summary>
    public Vector2 hips, chest;
    /// <summary>arch: the back rounded (+) or hollow (-); neck: raised (+) or low (-); head: the nose up (+) or down (-); roll: over to the viewer's side; yaw: chest and head to the viewer.</summary>
    public float arch, neck, head, roll, yaw;
    /// <summary>jaw: 0 closed .. 1 wide open; ears: 0 up .. 1 laid back; mane: 0 smooth .. 1 on end; tail: degrees above level.</summary>
    public float jaw, ears, mane, tail = -40;
    /// <summary>Where the paws are, against their place at rest: ahead, up, to the viewer. held: how much that counts for this paw; 0: it walks and stands by itself. Order: near and far in front, near and far behind.</summary>
    public readonly Vector3[] paw = new Vector3[4]; public readonly float[] held = new float[4];
    /// <summary>0: the paws are on the floor .. 1: the legs hang from the body, as in the air and when it lies.</summary>
    public float loose;
    /// <summary>1: it sits, the hind legs lie on the floor up to the hock.</summary>
    public float sits;

    public Beast Paw(int i, float ahead, float up, float side = 0, float much = 1) { paw[i] = new Vector3(ahead, up, side); held[i] = much; return this; }
    public void CopyTo(Beast into) => Mix(this, this, 0, into);

    /// <summary>From a to b; t over 1 goes on beyond b, as a thrown body does.</summary>
    public static Beast Mix(Beast a, Beast b, float t, Beast into)
    {
        float L(float x, float y) => x + (y - x) * t; float u = Mathf.Clamp01(t);
        into.hips = a.hips + (b.hips - a.hips) * t; into.chest = a.chest + (b.chest - a.chest) * t; into.arch = L(a.arch, b.arch); into.neck = L(a.neck, b.neck); into.head = L(a.head, b.head); into.roll = L(a.roll, b.roll); into.yaw = L(a.yaw, b.yaw);
        into.jaw = Mathf.Clamp01(L(a.jaw, b.jaw)); into.ears = Mathf.Clamp01(L(a.ears, b.ears)); into.mane = Mathf.Clamp01(L(a.mane, b.mane)); into.tail = L(a.tail, b.tail); into.loose = Mathf.Clamp01(L(a.loose, b.loose)); into.sits = Mathf.Clamp01(L(a.sits, b.sits));
        for (int i = 0; i < 4; i++)
        {
            // A paw that walks by itself in one of the two poses has no place there: it goes straight to the other's.
            float x = a.held[i], y = b.held[i]; into.paw[i] = x <= 0 ? b.paw[i] : y <= 0 ? a.paw[i] : a.paw[i] + (b.paw[i] - a.paw[i]) * t; into.held[i] = Mathf.Clamp01(x + (y - x) * u);
        }
        return into;
    }
}

/// <summary>A blow or a call of the wolf: drawn back, on the way (may be missing), there.</summary>
public class Pounce { public Beast coil, way, hit; public float back = .55f; }

public static class WolfMoves
{
    static Beast B(float hipsX, float hipsY, float chestX, float chestY, float arch, float neck, float head, float jaw = 0, float ears = .2f, float tail = -40, float mane = .3f, float roll = 0, float yaw = 0) => new()
    { hips = new Vector2(hipsX, hipsY), chest = new Vector2(chestX, chestY), arch = arch, neck = neck, head = head, jaw = jaw, ears = ears, tail = tail, mane = mane, roll = roll, yaw = yaw };
    static Beast Hangs(Beast b, float much) { b.loose = much; return b; } static Beast Sat(Beast b, float much) { b.sits = much; return b; }

    public static readonly Beast
        /// <summary>It lurks: shoulders high, the head no higher than the back. Lurks and Breathes are the two ends of one breath.</summary>
        Lurks = B(0, -.05f, .02f, -.09f, 3, -20, 6, .05f, .1f, -46, .25f, 0, 10), Breathes = B(-.01f, -.06f, .02f, -.12f, 5, -23, 8, .10f, .1f, -50, .32f, 0, 10),
        /// <summary>The same outside a fight: higher and calmer.</summary>
        Stands = B(0, 0, 0, 0, 0, 4, 0, .12f, 0, -58, 0, 0, 14),
        Prowls = B(0, -.05f, .02f, -.09f, 2, -24, 10, .05f, .15f, -40, .25f, 0, 6), Runs = B(0, -.06f, .04f, -.08f, 0, -10, 4, .25f, .7f, -6, .15f),
        /// <summary>Hit: thrown back on its haunches, the head aside.</summary>
        Flinches = B(-.14f, -.10f, -.18f, -.10f, 12, 18, 16, .5f, 1, -20, .6f, 10, -24),
        /// <summary>Stunned: the head hangs, the legs stand wide.</summary>
        Dazed = B(0, -.12f, 0, -.20f, 8, -74, -38, .35f, .9f, -70, 0).Paw(0, .04f, 0, .07f, .8f).Paw(1, .02f, 0, -.07f, .8f).Paw(2, -.04f, 0, .07f, .8f).Paw(3, -.02f, 0, -.07f, .8f),
        /// <summary>Somebody strikes at it: flat to the floor, ready to be somewhere else.</summary>
        Ducks = B(-.10f, -.26f, -.06f, -.34f, 8, -6, 10, .3f, 1, -14, .8f),
        Floats = Hangs(B(0, 0, 0, .04f, 18, 12, 6, .5f, 1, 10, .4f, -30), .9f), Lies = Hangs(B(0, -.80f, 0, -.80f, -8, 2, 6, .25f, .6f, -8, 0, -80), 1),
        /// <summary>After the last enemy it sits down.</summary>
        Sits = Sat(B(.12f, -.60f, -.02f, -.15f, 10, 26, -8, .35f, 0, -20, 0, 0, 34), 1).Paw(2, .40f, 0, .05f).Paw(3, .36f, 0, -.05f);

    public static readonly Pounce
        /// <summary>The head drawn back, then the whole body behind the teeth; they close as they arrive.</summary>
        Bites = new() { coil = B(-.20f, -.18f, -.24f, -.12f, 16, 34, -14, .25f, .9f, -30, .8f), way = B(.06f, -.08f, .20f, -.02f, 0, 8, 10, 1, 1, -8, .9f), hit = B(.24f, -.08f, .46f, -.16f, -8, -16, -12, .10f, 1, 2, .9f, 6, 8) },
        /// <summary>One paw high, then across and down.</summary>
        Claws = new()
        {
            coil = B(-.12f, -.20f, -.10f, .01f, 4, 18, -4, .4f, .8f, -26, .6f, -10, -8).Paw(0, .16f, .66f, .14f), way = B(.02f, -.12f, .10f, .00f, 0, 8, -8, .5f, .9f, -16, .7f, 2, 4).Paw(0, .62f, .62f, .10f),
            hit = B(.10f, -.08f, .22f, -.12f, 0, -4, -8, .6f, 1, -10, .7f, 12, 18).Paw(0, .66f, .10f, -.16f),
        },
        /// <summary>The last of the chain: up on its hind legs, then down with both paws and the teeth.</summary>
        Mauls = new()
        {
            back = .62f, coil = B(-.10f, -.22f, -.26f, .52f, 6, 10, -22, .6f, 1, -30, 1).Paw(0, .20f, .92f, .06f).Paw(1, .14f, .84f, -.06f), way = B(0, -.10f, .10f, .34f, 0, 6, -20, 1, 1, -10, 1).Paw(0, .60f, .70f, .05f).Paw(1, .56f, .64f, -.05f),
            hit = B(.12f, 0, .30f, -.17f, 6, -26, -18, .5f, 1, 14, 1).Paw(0, .46f, 0, .04f).Paw(1, .42f, 0, -.04f),
        },
        /// <summary>One strike of the hunt: a leap through the enemy, all four paws off the floor.</summary>
        Rends = new()
        {
            back = .40f, coil = B(-.12f, -.26f, -.08f, -.28f, 16, 6, 4, .3f, 1, -10, 1),
            hit = B(.12f, .16f, .36f, .10f, -12, 2, 2, 1, 1, 4, 1).Paw(0, .56f, .42f, .04f).Paw(1, .48f, .34f, -.04f).Paw(2, -.50f, .30f, .03f).Paw(3, -.56f, .24f, -.03f),
        },
        /// <summary>It gathers breath, then the throat goes up to the sky.</summary>
        Howls = new() { back = .5f, coil = B(-.02f, -.10f, -.04f, -.22f, 14, -44, -30, .1f, .6f, -50, .5f), hit = Sat(B(.08f, -.58f, -.04f, -.17f, 4, 48, 62, .55f, 1, -14, 1), 1).Paw(2, .34f, 0, .05f).Paw(3, .30f, 0, -.05f) },
        /// <summary>Down into its own smoke, and out of it over the enemy.</summary>
        Melts = new() { back = .35f, coil = Ducks, hit = B(-.04f, -.42f, 0, -.42f, 10, -10, -4, .2f, 1, -20, 1) };

    /// <summary>The move with this name (Design/EVAMOR.md, "Names of the moves"); a blow without a name of its own is one of the chain. again: which blow it is, counted.</summary>
    public static Pounce Of(string name, int again) => name switch
    {
        "bite" => Bites, "claw" => Claws, "maul" => Mauls, "rend" => Rends, "howl" => Howls, "smoke" => Melts, _ => (again % 5) switch { 1 or 3 => Claws, 4 => Mauls, _ => Bites },
    };

    /// <summary>Where the blow is now. draws: 0 to 1 until it lands; held: 0 to 1 while it stays there; left: 0 to 1 on the way back into rest.</summary>
    public static Beast At(Pounce p, Beast rest, float draws, float held, float left, Beast into)
    {
        static float S(float t) => Mathf.SmoothStep(0, 1, t);
        if (draws < p.back) return Beast.Mix(rest, p.coil, S(draws / p.back), into);
        if (draws < 1) { float t = Mathf.InverseLerp(p.back, 1, draws); t *= t; return p.way == null ? Beast.Mix(p.coil, p.hit, t, into) : t < .5f ? Beast.Mix(p.coil, p.way, t * 2, into) : Beast.Mix(p.way, p.hit, t * 2 - 1, into); }
        if (left <= 0) return Beast.Mix(p.way ?? p.coil, p.hit, 1 + .08f * Mathf.Exp(-held * 5) * Mathf.Cos(held * 11), into);
        return Beast.Mix(p.hit, rest, S(left), into);
    }
}
