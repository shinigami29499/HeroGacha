using UnityEngine;

/// <summary>Where the explanation of a sign in the fight stands (HudRow.cs), and how long a finger has to stay for it.</summary>
public static class Hint
{
    public const float Hold = .3f, Margin = 22; const float Finger = 66 / Hud.Size, Gap = 16;          // seconds; the panel stays so far away from the edge; what a finger hides to each side; room to the panel
    public static Rect Shrink(Rect r) => Rect.MinMaxRect(r.xMin + Margin, r.yMin + Margin, r.xMax - Margin, r.yMax - Margin);
    static Rect Around(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));
    static Rect Under(Vector2 finger) => new(finger.x - Finger, finger.y - Finger, Finger * 2, Finger * 2);

    /// <summary>The upper left corner of a panel of this size: above the finger, else to its left, right or below; always inside the view, never over the word or under the finger.</summary>
    public static Vector2 Beside(Rect view, Vector2 size, Vector2 finger, Rect word)
    {
        var free = Around(word, Under(finger)); float x = Mathf.Clamp(finger.x - size.x / 2, view.xMin, Mathf.Max(view.xMin, view.xMax - size.x)), y = Mathf.Clamp(finger.y - size.y * .7f, view.yMin, Mathf.Max(view.yMin, view.yMax - size.y));
        if (free.yMin - Gap - size.y >= view.yMin) return new Vector2(x, free.yMin - Gap - size.y); if (free.xMin - Gap - size.x >= view.xMin) return new Vector2(free.xMin - Gap - size.x, y);
        if (free.xMax + Gap + size.x <= view.xMax) return new Vector2(free.xMax + Gap, y); return new Vector2(x, Mathf.Min(free.yMax + Gap, view.yMax - size.y));
    }
}
