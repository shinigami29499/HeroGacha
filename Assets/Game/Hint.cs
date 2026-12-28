using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Press and hold on a marked word opens its explanation beside the finger, letting go closes it, sliding to another marked word changes it, a short tap is told to the page (tap). Draws nothing itself: a clear pane over the cards that catches the finger. All places are measured from the upper left corner of the board, y downwards.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Hint : Graphic, IPointerDownHandler, IInitializePotentialDragHandler, IDragHandler, IPointerUpHandler
{
    public struct Word { public string id; public int group; public Rect at; }          // group: the same for the parts of a word that stands in two rows
    public readonly List<Word> words = new(); public RectTransform board, panel; public CanvasGroup fade; public Graphic[] lights;          // lights: the soft plates over the touched word
    /// <summary>Writes the explanation into the panel and says how large it is now.</summary>
    public Func<string, Vector2> fill;
    /// <summary>A finger that came and went at once, without moving: where.</summary>
    public Action<Vector2> tap; float since; Vector2 first;

    public const float Hold = .3f, Room = 44, Margin = 22; const float Finger = 66, Gap = 16;          // seconds; so far beside a word still counts as the word; the panel stays so far away from the edge; what a finger hides to each side; room to the panel
    int id = int.MinValue, group = -1; float held; Vector2 finger; bool open;
    /// <summary>The page with the explanation is still there. When the page is made anew or the scene goes, somebody may still hold the old pane; then it opens nothing and says that it is clear.</summary>
    public bool Whole => this && board && panel && fade;
    /// <summary>Nothing is open and nothing is fading any more.</summary>
    public bool Clear => !Whole || !open && fade.alpha == 0;
    /// <summary>The word that is explained now, or null; and where the panel is.</summary>
    public string Shown => Whole && open && Any(group) is >= 0 and var i ? words[i].id : null; public Rect Place { get; private set; }

    protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear();

    int Any(int g) { for (int i = 0; i < words.Count; i++) if (words[i].group == g) return i; return -1; }
    /// <summary>The marked word nearest to this place, if it is near enough, else -1.</summary>
    public int Find(Vector2 p)
    {
        int best = -1; float least = Room; foreach (var w in words) { float x = Mathf.Max(0, Mathf.Max(w.at.xMin - p.x, p.x - w.at.xMax)), y = Mathf.Max(0, Mathf.Max(w.at.yMin - p.y, p.y - w.at.yMax)), d = Mathf.Sqrt(x * x + y * y); if (d < least) { least = d; best = w.group; } } return best;
    }

    Vector2 At(PointerEventData e) => On(e.position);
    Vector2 On(Vector2 screen) { if (!board) return default; RectTransformUtility.ScreenPointToLocalPointInRectangle(board, screen, null, out var p); var r = board.rect; return new Vector2(p.x - r.xMin, r.yMax - p.y); }
    /// <summary>The part of the glass that can be seen, without camera hole and round corners.</summary>
    public Rect View { get { var a = Screen.safeArea; Vector2 low = On(new Vector2(a.xMin, a.yMax)), far = On(new Vector2(a.xMax, a.yMin)); return Shrink(Rect.MinMaxRect(low.x, low.y, far.x, far.y)); } }
    public static Rect Shrink(Rect r) => Rect.MinMaxRect(r.xMin + Margin, r.yMin + Margin, r.xMax - Margin, r.yMax - Margin);

    public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;
    public void OnPointerDown(PointerEventData e) { if (id != int.MinValue) return; id = e.pointerId; held = 0; since = Time.unscaledTime; first = finger = At(e); group = Find(finger); }
    public void OnDrag(PointerEventData e)
    {
        if (e.pointerId != id) return; finger = At(e); int now = Find(finger); if (now < 0) { if (!open) group = -1; return; }          // between two words the last one stays
        if (now == group) return; group = now; if (open) Open(); else held = 0;
    }
    public void OnPointerUp(PointerEventData e) { if (e.pointerId != id) return; bool quick = !open && Time.unscaledTime - since < Hold && (At(e) - first).magnitude < Room; Close(); if (quick) tap?.Invoke(first); }
    protected override void OnDisable() { Close(); if (fade) fade.alpha = 0; base.OnDisable(); }
    void OnApplicationFocus(bool on) { if (!on) Close(); }

    void Close() { id = int.MinValue; group = -1; open = false; if (lights != null) foreach (var l in lights) if (l) l.enabled = false; }          // only switched off: while the page is being closed nothing in it may be put away

    void Open()
    {
        if (!Whole || Any(group) < 0) { Close(); return; } var word = Rect.zero; int n = 0; foreach (var l in lights) l.enabled = false;
        foreach (var w in words)
        {
            if (w.group != group) continue; word = n == 0 ? w.at : Around(word, w.at);
            if (n < lights.Length) { var l = lights[n]; var r = l.rectTransform; r.anchoredPosition = new Vector2(w.at.x - 6, -w.at.y + 1); r.sizeDelta = new Vector2(w.at.width + 12, w.at.height + 3); l.enabled = true; } n++;
        }
        var size = fill(words[Any(group)].id); var at = Beside(View, size, finger, word); Place = new Rect(at, size); panel.sizeDelta = size; panel.anchoredPosition = new Vector2(at.x, -at.y); if (!open) fade.alpha = 0; open = true; panel.gameObject.SetActive(true);
    }

    static Rect Around(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));
    public static Rect Under(Vector2 finger) => new(finger.x - Finger, finger.y - Finger, Finger * 2, Finger * 2);

    /// <summary>The upper left corner of a panel of this size: above the finger, else to its left, right or below; always inside the view, never over the word or under the finger.</summary>
    public static Vector2 Beside(Rect view, Vector2 size, Vector2 finger, Rect word)
    {
        var free = Around(word, Under(finger)); float x = Mathf.Clamp(finger.x - size.x / 2, view.xMin, Mathf.Max(view.xMin, view.xMax - size.x)), y = Mathf.Clamp(finger.y - size.y * .7f, view.yMin, Mathf.Max(view.yMin, view.yMax - size.y));
        if (free.yMin - Gap - size.y >= view.yMin) return new Vector2(x, free.yMin - Gap - size.y); if (free.xMin - Gap - size.x >= view.xMin) return new Vector2(free.xMin - Gap - size.x, y);
        if (free.xMax + Gap + size.x <= view.xMax) return new Vector2(free.xMax + Gap, y); return new Vector2(x, Mathf.Min(free.yMax + Gap, view.yMax - size.y));
    }

    void Update()
    {
        if (!Whole) return; float dt = Mathf.Min(Time.unscaledDeltaTime, .05f); if (id != int.MinValue && !open && group >= 0 && (held += dt) >= Hold) Open();
        float to = open ? 1 : 0; if (fade.alpha != to) { fade.alpha = Mathf.MoveTowards(fade.alpha, to, dt * 9); } if (!open && fade.alpha == 0 && panel.gameObject.activeSelf) panel.gameObject.SetActive(false);
    }
}
