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
    public float round, line, soft, grey;             // round: radius of the corners; line: only an outline of this width; soft: only a glow that reaches this far; grey: 1 = no colour
    public bool free;                                 // foot keeps its own strength; otherwise it fades together with the colour
    public bool up;                                   // fills from below instead of from the left
    float begin, fill = 1, start, stop; protected Color foot; protected int way;              // way: 1 fades to foot downwards, 2 to the right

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
    public Slab Round(float r) { round = r; return this; }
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
            v.position = at; v.color = way == 0 ? color : Color.Lerp(color, low, Share(way == 1 ? 1 - y : x)); v.uv0 = new Vector4(part.x + part.width * x, part.y + part.height * y); v.uv1 = new Vector4(at.x - mid.x, at.y - mid.y, half.x, half.y); v.uv2 = new Vector4(Mathf.Min(round, Mathf.Min(half.x, half.y)), line, soft, grey); vh.AddVert(v);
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

/// <summary>A pointed window with a ring of coloured glass around a picture, see Glass.shader. color: the glass; part: what of the picture lies behind the whole window.</summary>
public class Pane : Slab
{
    static Material look; static Material Look_ => look ? look : look = new Material(Resources.Load<Shader>("Glass")) { name = "Glass", hideFlags = HideFlags.DontSave };
    public float ring = 20, rise = 100, lit = 1, level = 1; public bool open, sky;          // open: nothing behind the ring, what lies below shines through; sky: filled with its own colour, down to that of Foot; ring: width of the glass; rise: height of the pointed part; lit: 0 = grey and dead; level: how far the light has risen
    public override Material defaultMaterial => Look_;
    public float Level { get => level; set { value = Mathf.Clamp01(value); if (Mathf.Abs(value - level) < .002f && (value < 1 || level == 1)) return; level = value; SetVerticesDirty(); } }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var r = rectTransform.rect; Vector2 half = r.size / 2, mid = r.center;
        for (int i = 0; i < 4; i++)
        {
            float x = i >> 1, y = i is 1 or 2 ? 1 : 0; var v = UIVertex.simpleVert; var at = new Vector2(r.x + r.width * x, r.y + r.height * y); v.position = at; v.color = sky ? Color.Lerp(foot, color, y) : color; v.uv0 = new Vector4(part.x + part.width * x, part.y + part.height * y, level, grey);
            v.uv1 = new Vector4(at.x - mid.x, at.y - mid.y, half.x, half.y); v.uv2 = new Vector4(ring, Mathf.Min(rise, r.height), lit, sky ? 3 : open ? 2 : picture ? 1 : 0); vh.AddVert(v);
        }
        vh.AddTriangle(0, 1, 2); vh.AddTriangle(2, 3, 0);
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
    public void OnPointerDown(PointerEventData e) { held = 1; if (!late) act?.Invoke(); }
    public void OnPointerUp(PointerEventData e) { }
    public void OnPointerClick(PointerEventData e) { if (late) act?.Invoke(); }
    void OnDisable() { held = 0; transform.localScale = Vector3.one; }
    void Update() { if (held <= 0) return; held = Mathf.Max(0, held - Time.unscaledDeltaTime * 6); transform.localScale = Vector3.one * (1 - .08f * held); }
}

/// <summary>A picture that can be pushed aside with the finger. act: -1 to the one before, 1 to the next.</summary>
public class Swipe : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Action<int> act; Vector2 from; bool done; const float Far = .055f;          // of the width of the glass
    public void OnPointerDown(PointerEventData e) { from = e.position; done = false; }
    public void OnDrag(PointerEventData e) { float x = e.position.x - from.x; if (done || Mathf.Abs(x) < Screen.width * Far || Mathf.Abs(x) < Mathf.Abs(e.position.y - from.y) * 1.5f) return; done = true; act?.Invoke(x < 0 ? 1 : -1); }
}

/// <summary>The left half of the glass: the stick begins where the thumb lands.</summary>
public class Pad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform ring, knob; int id = int.MinValue; Vector2 start; const float Reach = 105;
    Vector2 At(PointerEventData e) { RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, e.position, null, out var p); return p; }
    public void OnPointerDown(PointerEventData e) { if (id != int.MinValue) return; id = e.pointerId; start = At(e); ring.gameObject.SetActive(true); ring.localPosition = start; knob.localPosition = Vector3.zero; TouchPad.Glass = Vector2.zero; }
    public void OnDrag(PointerEventData e) { if (e.pointerId != id) return; var to = Vector2.ClampMagnitude((At(e) - start) / Reach, 1); knob.localPosition = to * Reach; TouchPad.Glass = to; }
    public void OnPointerUp(PointerEventData e) { if (e.pointerId == id) Drop(); }
    void OnDisable() => Drop();
    void Drop() { id = int.MinValue; TouchPad.Glass = Vector2.zero; if (ring) ring.gameObject.SetActive(false); }
}
