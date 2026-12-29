using UnityEngine;
using UnityEngine.UI;

/// <summary>What fills the pages that were bare paper (owner, 29 December 2026: "our look spacious, empty. and boring"): under the head one large dark panel with a dim picture of a place, thin lines and corner marks, on which the cards of the page stand.</summary>
public partial class Hud
{
    static readonly Color Deep = new(.075f, .07f, .11f);

    /// <summary>The part of a picture that fills a box of this shape without being drawn out. at: which part of the width is taken, 0 left, 1 right.</summary>
    static Rect Crop(Texture t, float w, float h, float at = .5f)
    {
        float own = t.width / (float)t.height, want = w / h; return want < own ? new Rect((1 - want / own) * at, 0, want / own, 1) : new Rect(0, (1 - own / want) / 2, 1, own / want);
    }
    /// <summary>A picture of a place in this box; a flat dark one if the picture is missing.</summary>
    Slab View(RectTransform r, string place, Color tone, float at = .5f) => Resources.Load<Texture>(place) is { } t ? Draw(r, t, Crop(t, r.sizeDelta.x, r.sizeDelta.y, at), tone) : Flat(r, Deep);

    /// <summary>The dark panel of a page, in place of the pale frame of Hall. It lies under everything but the ground, so call it after whatever puts a drawing at index 1. hero: her colour in place of a picture.</summary>
    void Deck(RectTransform root, string place, string hero = null)
    {
        foreach (Transform t in root) if (t.Find("Frame") is { } frame) { frame.gameObject.SetActive(false); Destroy(frame.gameObject); }
        var board = Box(root, Mid, 0, 0, PageW, PageH); board.localScale = Vector3.one * Fitting; board.SetSiblingIndex(1);
        const float x = 16, top = 124; float w = PageW - 2 * x, h = PageH - top - 14; var p = At(board, x, top, w, h);
        Flat(At(p, 0, 8, w, h), new Color(.05f, .04f, .1f, .35f)).Round(26).Soft(26);
        if (hero == null) { Flat(At(p, 0, 0, w, h), Deep).Round(26); View(At(p, 0, 0, w, h), place, new Color(.30f, .31f, .42f)).Round(26); }
        else { var (tone, dark) = Dusks[Own(hero)]; Flat(At(p, 0, 0, w, h), tone).Foot(dark).Round(26); }
        Flat(At(p, 10, 10, w - 20, h - 20), A(Color.white, .16f)).Round(20).Line(1.5f); Marks(p, w, h, A(Fire, .8f));
    }

    /// <summary>A small angle in each corner of a panel.</summary>
    void Marks(RectTransform p, float w, float h, Color c)
    {
        const float inset = 18, along = 26, thick = 4;
        for (int i = 0; i < 4; i++)
        {
            bool right = i % 2 == 1, low = i > 1; float x = right ? w - inset - along : inset, y = low ? h - inset - thick : inset;
            Flat(At(p, x, y, along, thick), c); Flat(At(p, right ? w - inset - thick : inset, low ? h - inset - along : inset, thick, along), c);
        }
    }
}
