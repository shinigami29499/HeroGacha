using UnityEngine;
using UnityEngine.UI;

/// <summary>The thread of the two sisters on a health bar: fine strands of light (Eva) or smoke (Mor) in the narrow gap between the health and the mana, so it covers no other sign. When a part of what hurts or heals one goes over to the other, a black or a white ripple runs along both threads.
/// The bar makes it once with Lay and calls Show in every picture; whoever is not one of the two has none.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Bond : MaskableGraphic
{
    const float Runs = .55f, Half = 2.7f, Below = .9f;          // seconds of a ripple; half of its height and how far its middle lies under the health, for a bar 12 high
    static Material look; float fill, ripple = 1; bool black, rippleBlack; int seen;
    public override Texture mainTexture => s_WhiteTexture;
    public override Material defaultMaterial { get { if (!look) { var s = Resources.Load<Shader>("Bond"); if (s && s.isSupported) look = new Material(s) { hideFlags = HideFlags.DontSave }; } return look ? look : base.defaultMaterial; } }

    /// <summary>Lays it over a health bar: its upper left corner in the box, its width and height.</summary>
    public static Bond Lay(RectTransform box, float x, float y, float wide, float high)
    {
        float k = high / 12; var r = (RectTransform)new GameObject("Bond", typeof(RectTransform)).transform; r.SetParent(box, false); r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(x, -(y + high + (Below - Half) * k)); r.sizeDelta = new Vector2(wide, Half * 2 * k); var b = r.gameObject.AddComponent<Bond>(); b.raycastTarget = false; b.enabled = false; return b;
    }

    /// <summary>For this fighter now; life: how much of the bar is full, 0 .. 1.</summary>
    public void Show(Hero h, float life, float dt)
    {
        bool on = h && h.half != Hero.Half.None && h.Alive; if (enabled != on) { enabled = on; ripple = 1; seen = SpiritShow.Passes; } if (!on) return; black = h.half == Hero.Half.Mor; fill = life;
        if (seen != SpiritShow.Passes) { seen = SpiritShow.Passes; ripple = 0; rippleBlack = !SpiritShow.Heals; } ripple = Mathf.Min(1, ripple + dt / Runs); SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var r = rectTransform.rect; var v = UIVertex.simpleVert; v.color = color; v.uv1 = new Vector4(ripple, rippleBlack ? 1 : 0, Time.unscaledTime % 200, 0);
        for (int k = 0; k < 4; k++) { float x = k >> 1, y = k is 1 or 2 ? 1 : 0; v.position = new Vector3(r.x + r.width * x, r.y + r.height * y); v.uv0 = new Vector4(x, y * 2 - 1, fill, black ? 1 : 0); vh.AddVert(v); } vh.AddTriangle(0, 1, 2); vh.AddTriangle(2, 3, 0);
    }
}
