using UnityEngine;

/// <summary>How large the interface is drawn: one number for all of it (owner, 29 December 2026: "i am the kind of guy who dknt like big ui, big font"; Design/UI.md, "Small interface").
/// Every sheet is PageH units high, whatever the glass is, so all sizes in the screens are units and follow Size. Drawings of heroes and places keep their size on the glass (Painted), and so does what a finger needs (Finger, RowOf).</summary>
public partial class Hud
{
    /// <summary>"Still too big": 0.75. "A bit too small": 0.85. Good between 0.72 and 0.9.</summary>
    public const float Size = .8f;
    /// <summary>The sheet of a page in units: what was laid out for 1920 x 1080 has this much room now.</summary>
    public const float PageW = 1920 / Size, PageH = 1080 / Size;
    /// <summary>The least a finger needs, of 1080: 48 dp on a phone of 6 inches. Row: a row of a list that is as wide as the list.</summary>
    public const float Touch = 132, TouchRow = 108;
    /// <summary>The same in units.</summary>
    const float Finger = Touch / Size, RowOf = TouchRow / Size;
    /// <summary>No letters stand smaller on the glass than this, of 1080, unless they were meant to be smaller from the start.</summary>
    const float Least = 20;
    /// <summary>The size of letters in units: small ones do not shrink with the rest.</summary>
    static float Sized(float size) => Mathf.Max(size, Mathf.Min(size, Least) / Size);

    /// <summary>A board of 1920 x 1080 units in the middle of a page, for screens that need no more room than that.</summary>
    static RectTransform Middle(Transform page, float down = 0) => At(page, (PageW - 1920) / 2, (PageH - 1080) / 2 + down, 1920, 1080);
    /// <summary>A box for drawings, x units from the left. What stands in it is measured on a sheet 1080 high and is as large on the glass as it was before the interface became small.</summary>
    static RectTransform Painted(Transform page, float x, float w = 1250) { var r = At(page, x, 0, w, 1080); r.localScale = Vector3.one / Size; return r; }
}
