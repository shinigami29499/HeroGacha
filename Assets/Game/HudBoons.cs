using UnityEngine;
using UnityEngine.UI;

/// <summary>The blessings on the screen (Boons.cs has the rules): between two rounds three plates lie over the fight, a tap takes one; the bar under the suggested one runs out and takes it. What the team holds stands as small signs under the round.</summary>
public partial class Hud
{
    static readonly string[] BoonSigns = { "power", "guard", "health", "spark", "pace" };
    const float BoonW = 440, BoonH = 380, BoonGap = 36;
    RectTransform boons, boonsHeld; RectTransform boonBar; int boonsShown, boonsCounted = -1;

    /// <summary>Every picture of the fight.</summary>
    void Blessings()
    {
        HeldBoons();
        if (!Boons.Waiting || open != "") { if (boons) { Forget("boons", ref boons); for (int i = 0; i < Boons.Offers; i++) places.Remove("boon" + i); } boonsShown = 0; return; }
        if (boonsShown != Boons.Stamp || !boons) Offer_();
        if (boonBar) boonBar.sizeDelta = new Vector2((BoonW - 64) * Mathf.Clamp01(Boons.Left / Mathf.Max(.01f, Boons.Whole)), 8);
    }

    void Offer_()
    {
        Forget("boons", ref boons); boonsShown = Boons.Stamp; int n = Boons.Offer.Count; float wide = n * BoonW + (n - 1) * BoonGap;
        boons = Box(fight, Mid, 0, 60, wide, BoonH + 150);
        Flat(At(boons, 100, -16, wide - 200, 136), A(Night, .97f)).Round(28);
        Word(At(boons, 0, 0, wide, 64), Said("boon.title"), 48, White, TextAnchor.MiddleCenter, true); Word(At(boons, 0, 66, wide, 40), Said("boon.under"), 26, Dim, TextAnchor.MiddleCenter);
        for (int i = 0; i < n; i++)
        {
            int me = i, kind = (int)Boons.Offer[i]; bool suggested = i == Boons.Suggested;
            var card = At(boons, i * (BoonW + BoonGap), 130, BoonW, BoonH); places["boon" + i] = card;
            OnTap(Flat(card, A(Night, .93f)).Round(28), () => { if (!Boons.Waiting) return; Sound.Play(Cue.Press); Boons.Take(me); });
            if (suggested) Flat(At(card, 32, 0, BoonW - 64, 6), Fire).Capsule(3);
            Sign(At(card, BoonW / 2 - 52, 30, 104, 104), BoonSigns[kind], Gold);
            Word(At(card, 0, 146, BoonW, 56), Said("boon." + kind), 44, White, TextAnchor.MiddleCenter, true);
            Word(At(card, 32, 208, BoonW - 64, 130), Said("boon.line." + kind), 28, Dim, TextAnchor.UpperCenter, false, true, true);
            if (suggested) boonBar = Flat(At(card, 32, BoonH - 26, BoonW - 64, 8), Fire).Capsule(4).rectTransform;
        }
        Come(boons, new Vector2(0, -36), 0);
    }

    void HeldBoons()
    {
        int count = 0; for (int i = 0; i < Boons.Kinds; i++) if (i != (int)Boons.Kind.Mend) count = count * 100 + Boons.Of((Boons.Kind)i);
        if (count == boonsCounted && boonsHeld) return; boonsCounted = count; if (boonsHeld) Destroy(boonsHeld.gameObject);
        boonsHeld = At(fight, 64, 118, 420, 52); float x = 0;
        for (int i = 0; i < Boons.Kinds; i++)
        {
            int many = i == (int)Boons.Kind.Mend ? 0 : Boons.Of((Boons.Kind)i); if (many == 0) continue;          // healing is done at once: nothing is held
            Sign(At(boonsHeld, x, 4, 44, 44), BoonSigns[i], Gold); x += 48; if (many > 1) { Word(At(boonsHeld, x - 4, 0, 40, 52), many.ToString(), 26, White, TextAnchor.MiddleLeft, true); x += 24; } x += 10;
        }
    }
}
