using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>A slanted plate, bar or picture of the screen. All plates and signs use one picture, so they are drawn together.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Slab : MaskableGraphic
{
    public Texture picture; public Rect part = new(0, 0, 1, 1);
    public float skew;                                // how far the top edge stands to the right of the lower edge
    public bool up;                                   // fills from below instead of from the left
    float fill = 1; Color32 foot; bool two;           // foot: another colour at the lower edge

    public override Texture mainTexture => picture ? picture : s_WhiteTexture;
    public float Fill { get => fill; set { value = Mathf.Clamp01(value); if (Mathf.Abs(value - fill) > .002f || value != fill && value is 0 or 1) { fill = value; SetVerticesDirty(); } } }
    public Slab Foot(Color c) { foot = c; two = true; SetVerticesDirty(); return this; }
    public void Show(Texture p, Rect r) { picture = p; part = r; SetAllDirty(); }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); if (fill <= 0) return;
        var r = GetPixelAdjustedRect(); float w = up ? 1 : fill, h = up ? fill : 1; Color32 top = color, low = two ? (Color32)((Color)foot * new Color(1, 1, 1, color.a)) : top;
        void Put(float x, float y) => vh.AddVert(new Vector3(r.x + r.width * x + skew * (y - .5f), r.y + r.height * y), Color32.Lerp(low, top, y), new Vector2(part.x + part.width * x, part.y + part.height * y));
        Put(0, 0); Put(0, h); Put(w, h); Put(w, 0); vh.AddTriangle(0, 1, 2); vh.AddTriangle(2, 3, 0);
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
