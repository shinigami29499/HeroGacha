using UnityEngine;

/// <summary>Celestia's light where her spell leaves, in place of the fire every other key-pose blow draws (owner: soft, hopeful, white light; 28 December 2026 it read as a flame).
/// One source only (owner, 29 December 2026: "u don't throw both like that"): the head of her staff. Without a staff, the hand that strikes.</summary>
public partial class Hero
{
    protected override bool Shines(Transform limb) { if (Armed) return true; if (!Healer) return false; Holy.Glint(this, Holy.Head(this, limb)); return true; }
}

public static partial class HolyArt
{
    /// <summary>Seconds the light on her hand is seen.</summary>
    public const float GlintTime = .42f;
    /// <summary>A round soft glow with her star in it: it swells and fades, no tongue and no edge that could read as fire. t: seconds since the blow.</summary>
    public static void Glint(Vector3 at, float own, float t)
    {
        float on = S(0, .10f, t) * S(GlintTime, .16f, t), open = Out(t / .22f); if (on <= 0) return;
        Haze(at + Near * .06f, .20f + .12f * open, own, .92f, .50f * on);
        Haze(at + Near * .07f, .09f + .04f * open, own + 3, 1, .75f * on);
        Sign(at + Near * .10f, .07f + .05f * open, t * 1.2f, own, on, .8f);
    }
}
