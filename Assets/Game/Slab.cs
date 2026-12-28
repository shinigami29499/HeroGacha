using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>A plate, line, glow, bar or picture of the screen. Corners, lines and glows are worked out by Slab.shader, so they stay sharp at any size.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Slab : MaskableGraphic
{
    public static Material Look;                      // Slab.shader, shared by all, so that they are drawn together
    public Texture picture; public Rect part = new(0, 0, 1, 1);
    public float round, line, soft, grey;             // round: how much a corner is taken off (below 0: exactly so much, see Form); line: only an outline of this width; soft: only a glow that reaches this far; grey: 1 = no colour
    public bool free;                                 // foot keeps its own strength; otherwise it fades together with the colour
    public bool run;                                  // a light that runs around the outline (line: its width, soft: its glow); Hud turns it for all at once
    public bool painted;                              // the picture holds its colours as painted, not linear (Puppet.cs)
    public float lean;                                // how far the upper edge stands to the right of the lower one
    public bool up;                                   // fills from below instead of from the left
    float begin, fill = 1, start, stop; Color foot; int way;              // way: 1 fades to foot downwards, 2 to the right

    public override Texture mainTexture => picture ? picture : s_WhiteTexture;
    public override Material defaultMaterial => Look ? Look : base.defaultMaterial;
    public float Fill { get => fill; set { value = Mathf.Clamp01(value); if (Mathf.Abs(value - fill) > .002f || value != fill && value is 0 or 1) { fill = value; SetVerticesDirty(); } } }
    /// <summary>Only the piece between two shares of the width; nothing if it is too small to see.</summary>
    public void Span(float from, float to) { from = Mathf.Clamp01(from); to = Mathf.Clamp01(to); if (to - from < .002f) from = to = 0; if (Mathf.Abs(from - begin) < .001f && Mathf.Abs(to - fill) < .001f) return; begin = from; fill = to; SetVerticesDirty(); }
    /// <summary>Share of the width that is drawn.</summary>
    public float Wide => fill - begin;
    public Slab Foot(Color c) { foot = c; way = 1; SetVerticesDirty(); return this; }
    public Slab Far(Color c) { foot = c; way = 2; SetVerticesDirty(); return this; }
    /// <summary>The change to the colour of Foot or Far lies only between these two shares of the way, and is soft at both ends.</summary>
    public Slab Ramp(float from, float to) { start = from; stop = to; SetVerticesDirty(); return this; }
    /// <summary>A plate with its corners off. No corner of the screen is curved (owner, 27 December 2026): they are all cut straight, only so far.</summary>
    public Slab Round(float r) { round = r; return this; }
    /// <summary>The one exception: the long buttons stay fully round (owner, 27 December 2026).</summary>
    public Slab Capsule(float r) { round = r; curved = true; return this; }
    bool curved;
    const float Chamfer = 14;                         // no plate loses more of its corner than this
    /// <summary>What the shader gets: the length of the cut, below 0. What was a small circle is now a diamond, a large one an eight-sided ring.</summary>
    float Form(Vector2 half)
    {
        float min = Mathf.Min(half.x, half.y); if (curved) return Mathf.Min(round, min); if (round <= 0) return Mathf.Max(round, -min);
        bool circle = round >= min - .5f && Mathf.Abs(half.x - half.y) < 1; return circle ? -(min <= 12 ? min : min * .58f) : -Mathf.Min(round, Mathf.Min(Chamfer, min * .7f));
    }
    /// <summary>Corners cut off straight. Half the size of a square makes a diamond.</summary>
    public Slab Cut(float c) { round = -c; return this; }
    public Slab Line(float w) { line = w; return this; }
    public Slab Soft(float w) { soft = w; return this; }
    public void Grey(float v) { if (Mathf.Abs(grey - v) < .01f) return; grey = v; SetVerticesDirty(); }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); if (fill <= begin) return; var r = rectTransform.rect; Vector2 half = r.size / 2, mid = r.center;
        float w = up ? 1 : fill, h = up ? fill : 1; var low = free ? foot : foot * new Color(1, 1, 1, color.a);
        void Corner(float x, float y)
        {
            var v = UIVertex.simpleVert; var at = new Vector2(r.x + r.width * x + (x > .5f || x == w && w > 0 && x != 0 ? soft : -soft), r.y + r.height * y + (y > .5f || y == h && y != 0 ? soft : -soft));
            v.position = new Vector2(at.x + (lean == 0 ? 0 : lean * ((at.y - mid.y) / r.height)), at.y); v.color = way == 0 ? color : Color.Lerp(color, low, Share(way == 1 ? 1 - y : x)); v.uv0 = new Vector4(part.x + part.width * x, part.y + part.height * y, run ? 1 : 0, painted ? 1 : 0); v.uv1 = new Vector4(at.x - mid.x, at.y - mid.y, half.x, half.y); v.uv2 = new Vector4(Form(half), line, soft, grey); vh.AddVert(v);
        }
        float Share(float t) => stop > start ? Mathf.SmoothStep(0, 1, (t - start) / (stop - start)) : t;
        if (way > 0 && stop > start)
        {
            // A soft change needs a few steps on the way.
            const int n = 8; Two(0); for (int i = 0; i <= n; i++) { float t = Mathf.Lerp(start, stop, i / (float)n); if (t > 0 && t < 1) Two(t); } Two(1); return;
            void Two(float t) { if (way == 1) { Corner(0, 1 - t); Corner(1, 1 - t); } else { Corner(t, 0); Corner(t, 1); } int q = vh.currentVertCount; if (q > 2) { vh.AddTriangle(q - 4, q - 3, q - 2); vh.AddTriangle(q - 2, q - 3, q - 1); } }
        }
        Corner(begin, 0); Corner(begin, h); Corner(w, h); Corner(w, 0); vh.AddTriangle(0, 1, 2); vh.AddTriangle(2, 3, 0);
    }
}

/// <summary>Squared numbers like on an instrument, out of the sheet of signs.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Figure : MaskableGraphic
{
    public Texture picture; public float side;        // 0 begins at the left, .5 stands in the middle, 1 ends at the right
    string shown = ""; const string Known = "0123456789/x+"; const int First = 50;
    public override Texture mainTexture => picture ? picture : s_WhiteTexture;
    public override Material defaultMaterial => Slab.Look ? Slab.Look : base.defaultMaterial;
    public string Text { get => shown; set { if (shown == value) return; shown = value; SetVerticesDirty(); } }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var r = rectTransform.rect; float high = r.height, wide = high * .60f, step = high * .66f, x = r.x + (r.width - step * shown.Length + step - wide) * side;
        foreach (char c in shown)
        {
            int i = Known.IndexOf(c); if (i < 0) { x += step; continue; } i += First; var cell = new Vector2(i % 8 / 8f, 1 - (i / 8 + 1) / 8f); int q = vh.currentVertCount;
            for (int k = 0; k < 4; k++) { float a = k >> 1, b = k is 1 or 2 ? 1 : 0; vh.AddVert(new Vector3(x + wide * a, r.y + high * b), color, new Vector2(cell.x + (.20f + .60f * a) / 8, cell.y + b / 8f)); }
            vh.AddTriangle(q, q + 1, q + 2); vh.AddTriangle(q + 2, q + 3, q); x += step;
        }
    }
}

/// <summary>A place that can be touched. Reacts to the touch itself, not to letting go: in a fight that is quicker.</summary>
public class Tap : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    public Action act; public bool late; float held;          // late: only when the finger lets go without having moved, for lists that can be pushed
    /// <summary>For places that explain themselves: called with the place of the finger when it stays (Hint.Hold), with null when it goes. Then act comes only if the finger lets go before that.</summary>
    public Action<Vector2?> hold; int id = int.MinValue; float since; bool told; Vector2 from;
    /// <summary>For what can be sent somewhere (HudAim.cs). aim is asked every picture while the finger is down: its place, whether the explanation is open, whether it aims already; true: it aims, and then there is no act any more, only loose, with the place where the finger was lifted, or null when it was taken away.</summary>
    public Func<Vector2, bool, bool, bool> aim; public Action<Vector2?> loose; PointerEventData finger; bool aims;
    public void OnPointerDown(PointerEventData e) { held = 1; if (hold == null) { if (!late) Do(); return; } if (id != int.MinValue) return; id = e.pointerId; since = 0; told = aims = false; from = e.position; finger = e; }
    public void OnPointerUp(PointerEventData e) { if (hold == null || e.pointerId != id) return; bool read = told; if (aims) { aims = false; Leave(); loose(e.position); return; } Leave(); if (!read && (e.position - from).magnitude < Screen.height * .06f) Do(); }
    void Leave() { id = int.MinValue; finger = null; if (told) hold(null); told = false; if (aims) { aims = false; loose(null); } }
    void OnApplicationFocus(bool on) { if (!on && id != int.MinValue) Leave(); }
    public void OnPointerClick(PointerEventData e) { if (late) Do(); }
    void Do() { if (act == null) return; Sound.Play(Tones.Kind.Button); act(); }
    void OnDisable() { held = 0; transform.localScale = Vector3.one; if (id != int.MinValue) Leave(); }
    void Update() { if (id != int.MinValue && aim != null && aim(finger.position, told, aims)) { aims = true; if (told) { told = false; hold(null); } } if (id != int.MinValue && !aims && !told && (since += Mathf.Min(Time.unscaledDeltaTime, .05f)) >= Hint.Hold) { told = true; hold(from); } if (held <= 0) return; held = Mathf.Max(0, held - Time.unscaledDeltaTime * 6); transform.localScale = Vector3.one * (1 - .08f * held); }
}

/// <summary>A rail that is set by a tap or a drag. act: how far along it the finger is, 0 to 1.</summary>
public class Rail : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Action<float> act; public RectTransform on;
    public void OnPointerDown(PointerEventData e) => Set(e); public void OnDrag(PointerEventData e) => Set(e);
    void Set(PointerEventData e) { if (RectTransformUtility.ScreenPointToLocalPointInRectangle(on, e.position, e.pressEventCamera, out var p)) act?.Invoke(Mathf.InverseLerp(on.rect.xMin, on.rect.xMax, p.x)); }
}

/// <summary>A picture that can be pushed aside with the finger. act: -1 to the one before, 1 to the next.</summary>
public class Swipe : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Action<int> act; Vector2 from; bool done; const float Far = .055f;          // of the width of the glass
    public void OnPointerDown(PointerEventData e) { from = e.position; done = false; }
    public void OnDrag(PointerEventData e) { float x = e.position.x - from.x; if (done || Mathf.Abs(x) < Screen.width * Far || Mathf.Abs(x) < Mathf.Abs(e.position.y - from.y) * 1.5f) return; done = true; e.eligibleForClick = false; act?.Invoke(x < 0 ? 1 : -1); }
}
