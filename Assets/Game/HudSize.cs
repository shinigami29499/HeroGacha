using UnityEngine;

/// <summary>The measures of the interface (Design/UI.md, "Every size by its worth"). Every sheet is PageH units high, whatever the glass is, and as wide as the glass. Size only says how many units that is; how large a thing is drawn is decided for each thing by what it is worth on its page
/// (owner, 29 December 2026: "Some can be bigger, some shoul same, some small. Not the whole request is scale down"). Drawings of heroes and places are measured on the glass itself (Painted), and so is what a finger needs (Finger, RowOf).</summary>
public partial class Hud
{
    /// <summary>Points of 1080 that one unit is.</summary>
    public const float Size = .8f;
    /// <summary>The height of a sheet in units, and the least width a page is laid out for (16:9). On narrower glass the whole board becomes smaller.</summary>
    public const float PageH = 1080 / Size, PageLeast = 2352;
    /// <summary>The margin of every page (owner, 29 December 2026: "some ui too close to edge"), in units: nothing to read or to touch stands nearer to an edge of the glass, nor under a camera hole, round corners or the bar for gestures. Grounds and drawings go on to the edge. BookCheck looks at every page.</summary>
    static float EdgeL => Mathf.Max(64, SafeA.xMin * PageH / Screen.height + 20);
    static float EdgeR => Mathf.Max(64, (Screen.width - SafeA.xMax) * PageH / Screen.height + 20);
    static float EdgeT => Mathf.Max(34, (Screen.height - SafeA.yMax) * PageH / Screen.height + 14);
    static float EdgeB => Mathf.Max(36, SafeA.yMin * PageH / Screen.height + 16);
    /// <summary>The width of the board of a page: as wide as the glass, so that 40 units from its side is the margin. A phone of 19.5:9 has 2925 units of glass, so nothing on a page may be placed for one width only.</summary>
    public static float PageW => Mathf.Clamp(Screen.width * PageH / Mathf.Max(1, Screen.height) - 2 * (Mathf.Max(EdgeL, EdgeR) - 40), PageLeast, 3150);
    /// <summary>How much smaller the whole board becomes on glass that is too narrow for the least width inside its margins.</summary>
    static float Fitting => Mathf.Min(1, (Screen.width * PageH / Mathf.Max(1, Screen.height) - 2 * Mathf.Max(EdgeL, EdgeR)) / (PageW - 80));
    /// <summary>The least a finger needs, of 1080: 48 dp on a phone of 6 inches. Row: a row of a list that is as wide as the list.</summary>
    public const float Touch = 132, TouchRow = 108;
    /// <summary>48 dp without any spare: for the signs and ways of the home menu, which stand close (owner, 1 January 2027: a smaller menu).</summary>
    public const float TouchClose = 120;
    /// <summary>The same in units.</summary>
    const float Finger = Touch / Size, RowOf = TouchRow / Size;
    /// <summary>No letters stand smaller than this, of 1080 (owner, 29 December 2026: "i want ui to have at least this size of button and text": counts, times and levels 24).</summary>
    const float Least = 24;
    /// <summary>The size of letters in units: small ones do not shrink with the rest.</summary>
    static float Sized(float size) => Mathf.Max(size, Least / Size);

    /// <summary>How wide the board Middle is, in its own units: 1920 at least, on a phone about 2560.</summary>
    static float Broad => Mathf.Clamp((PageW - 60) / BoardScale, 1920, 2560);
    const float BoardScale = 1.1f;
    /// <summary>The board under the head of a page, 1080 of its units high and Broad wide, a little larger than the rest: what is read and touched on lists, letters and settings.</summary>
    static RectTransform Middle(Transform page, float down = 0) { float w = Broad; var r = At(page, (PageW - w * BoardScale) / 2, (PageH - 1080 * BoardScale) / 2 + down, w, 1080); r.localScale = Vector3.one * BoardScale; return r; }
    /// <summary>A box for drawings, x units from the left. What stands in it is measured on a sheet 1080 high and is as large on the glass as it was before the interface became small.</summary>
    static RectTransform Painted(Transform page, float x, float w = 1250) { var r = At(page, x, 0, w, 1080); r.localScale = Vector3.one / Size; return r; }
}
