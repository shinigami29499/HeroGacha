using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>A small answer of the glass to every touch: a thin ring of fire opens softly under the finger, four embers drift off it. Above every page, runs by the real clock, so also while the game is paused.
/// It only listens to the finger and never takes a touch away from a button. All rings are one mesh in the material of the plates; while nothing happens nothing is drawn or built.
/// No flashing: it swells and fades, and quick tapping on one spot makes the later rings fainter instead of adding up.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Touches : MaskableGraphic
{
    public const int Most = 6; const float Lasts = .42f, Near = 90; const int Sparks = 4;
    struct Ring { public Vector2 at; public float age, strong, turn; }      // age: share of its time, 1 = over
    readonly Ring[] rings = new Ring[Most]; int count; static Touches one;
    static readonly Color Fire = new(1, .47f, .12f), Ember = new(1, .62f, .16f);

    public override Texture mainTexture => s_WhiteTexture;
    public override Material defaultMaterial => Slab.Look ? Slab.Look : base.defaultMaterial;

    /// <summary>Lays the rings over a sheet of their own.</summary>
    public static void On(Canvas sheet)
    {
        var r = (RectTransform)new GameObject("Rings", typeof(RectTransform)).transform; r.SetParent(sheet.transform, false); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
        one = r.gameObject.AddComponent<Touches>(); one.raycastTarget = false; for (int i = 0; i < Most; i++) one.rings[i].age = 1;
    }

    /// <summary>A finger came down here, in points of the screen. If all rings are busy this touch gets none: cutting one off would be seen as a jump.</summary>
    public static void Press(Vector2 screen)
    {
        if (!one || !RectTransformUtility.ScreenPointToLocalPointInRectangle(one.rectTransform, screen, null, out var at)) return; int free = -1; float strong = 1;
        for (int i = 0; i < Most; i++) if (one.rings[i].age >= 1) free = i; else if ((one.rings[i].at - at).sqrMagnitude < Near * Near) strong *= .6f;
        if (free < 0) return; one.rings[free] = new Ring { at = at, strong = Mathf.Max(.3f, strong), turn = one.count++ * 2.4f }; one.SetVerticesDirty();
    }

    /// <summary>Only for checks: how many rings are on the glass, and how far the youngest is, 0 to 1, or -1 without one.</summary>
    public static int Alive { get { int n = 0; if (one) foreach (var r in one.rings) if (r.age < 1) n++; return n; } }
    public static float Youngest { get { float least = 1; if (one) foreach (var r in one.rings) least = Mathf.Min(least, r.age); return least < 1 ? least : -1; } }

    void Update()
    {
        float step = Mathf.Min(Time.unscaledDeltaTime, 1 / 30f) / Lasts; bool any = false;          // a slow picture must not make it jump
        for (int i = 0; i < Most; i++) if (rings[i].age < 1) { rings[i].age += step; any = true; }
        if (any) SetVerticesDirty(); bool finger = false;
        if (Touchscreen.current is { } glass) { var all = glass.touches; for (int i = 0; i < all.Count; i++) if (all[i].press.wasPressedThisFrame) { finger = true; Press(all[i].position.ReadValue()); } }
        if (!finger && Mouse.current is { } mouse && mouse.leftButton.wasPressedThisFrame) Press(mouse.position.ReadValue());
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        for (int i = 0; i < Most; i++)
        {
            var g = rings[i]; if (g.age >= 1) continue; float t = g.age, open = 1 - (1 - t) * (1 - t) * (1 - t), show = g.strong * Mathf.SmoothStep(0, 1, t / .28f) * (1 - Mathf.SmoothStep(0, 1, (t - .28f) / .72f)), wide = Mathf.Lerp(16, 42, open);
            Disc(vh, g.at, wide, 0, 12, Fire, .26f * show); Disc(vh, g.at, wide, Mathf.Lerp(3.2f, 1.4f, t), 0, Fire, .72f * show);
            for (int k = 0; k < Sparks; k++)
            {
                float a = g.turn + k * (Mathf.PI * 2 / Sparks) + .35f * Mathf.Sin(g.turn * 3 + k * 2), far = Mathf.Lerp(20, 50 + 9 * Mathf.Sin(g.turn + k * 1.9f), open);
                Disc(vh, g.at + new Vector2(Mathf.Cos(a) * far, Mathf.Sin(a) * far + 9 * t * t), Mathf.Lerp(3.4f, 1.6f, t), 0, 0, Ember, .85f * show);
            }
        }
    }

    /// <summary>A round shape for Slab.shader. line: only its edge; soft: only a glow that reaches this far.</summary>
    static void Disc(VertexHelper vh, Vector2 at, float r, float line, float soft, Color c, float a)
    {
        c.a = a; float reach = r + soft + 1; int q = vh.currentVertCount; var v = UIVertex.simpleVert; v.color = c; v.uv0 = new Vector4(.5f, .5f); v.uv2 = new Vector4(r, line, soft, 0);
        for (int k = 0; k < 4; k++) { float x = k >> 1 == 0 ? -reach : reach, y = k is 1 or 2 ? reach : -reach; v.position = new Vector3(at.x + x, at.y + y); v.uv1 = new Vector4(x, y, r, r); vh.AddVert(v); }
        vh.AddTriangle(q, q + 1, q + 2); vh.AddTriangle(q + 2, q + 3, q);
    }
}
