using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>A plate, bar or picture of the screen, cut out of one of the painted sheets. With an edge it is drawn in nine pieces, so corners and frame keep their size on every plate.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Slab : MaskableGraphic
{
    public Texture picture; public Rect part = new(0, 0, 1, 1);
    public float edge, cut;                           // edge: width of the frame on the screen; cut: its width in the picture, as a part of the field
    public bool up;                                   // fills from below instead of from the left
    float fill = 1; Color32 foot; bool two;           // foot: another colour at the lower edge

    public override Texture mainTexture => picture ? picture : s_WhiteTexture;
    public float Fill { get => fill; set { value = Mathf.Clamp01(value); if (Mathf.Abs(value - fill) > .002f || value != fill && value is 0 or 1) { fill = value; SetVerticesDirty(); } } }
    public Slab Foot(Color c) { foot = c; two = true; SetVerticesDirty(); return this; }
    public void Show(Texture p, Rect r) { picture = p; part = r; SetAllDirty(); }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); if (fill <= 0) return;
        var r = GetPixelAdjustedRect(); Color32 top = color, low = two ? (Color32)((Color)foot * new Color(1, 1, 1, color.a)) : top;
        void Put(float x, float y, float u, float v) => vh.AddVert(new Vector3(x, y), Color32.Lerp(low, top, (y - r.y) / Mathf.Max(.01f, r.height)), new Vector2(part.x + part.width * u, part.y + part.height * v));
        if (edge > 0)
        {
            float e = Mathf.Min(edge, Mathf.Min(r.width, r.height) / 2); float X(int i) => i switch { 0 => r.x, 1 => r.x + e, 2 => r.xMax - e, _ => r.xMax }; float Y(int i) => i switch { 0 => r.y, 1 => r.y + e, 2 => r.yMax - e, _ => r.yMax }; float U(int i) => i switch { 0 => 0, 1 => cut, 2 => 1 - cut, _ => 1 };
            for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) Put(X(x), Y(y), U(x), U(y));
            for (int y = 0; y < 3; y++) for (int x = 0; x < 3; x++) { int q = y * 4 + x; vh.AddTriangle(q, q + 4, q + 5); vh.AddTriangle(q, q + 5, q + 1); }
            return;
        }
        float w = up ? 1 : fill, h = up ? fill : 1;
        void Corner(float x, float y) => Put(r.x + r.width * x, r.y + r.height * y, x, y);
        Corner(0, 0); Corner(0, h); Corner(w, h); Corner(w, 0); vh.AddTriangle(0, 1, 2); vh.AddTriangle(2, 3, 0);
    }
}

/// <summary>A place that can be touched. Reacts to the touch itself, not to letting go: in a fight that is quicker.</summary>
public class Tap : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Action act; float held;
    public void OnPointerDown(PointerEventData e) { held = 1; act?.Invoke(); }
    public void OnPointerUp(PointerEventData e) { }
    void OnDisable() { held = 0; transform.localScale = Vector3.one; }
    void Update() { if (held <= 0) return; held = Mathf.Max(0, held - Time.unscaledDeltaTime * 6); transform.localScale = Vector3.one * (1 - .08f * held); }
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
