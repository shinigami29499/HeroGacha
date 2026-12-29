using UnityEngine;
using UnityEngine.UI;

/// <summary>Draws the numbers and words of Texts.cs: all numbers are one mesh out of the sheet of signs, all words one mesh out of the font. Two draws, however many there are.
/// Each kind has its own size and way: a blow's number jumps out large and settles, the harder the blow the larger; a critical one is orange, swells and has crossed blades beside it, burn and bleed are small, a little fainter and drift up, damage to a hero sinks, healing rises beside the body, words climb slowly over the head.
/// The dark edge is soft: a few faint copies around each letter, no line. Nothing blinks: all of it grows, moves and fades.</summary>
[DefaultExecutionOrder(500)]
[RequireComponent(typeof(CanvasRenderer))]
public class Print : MaskableGraphic
{
    public Texture signs; public Font font; public Print other;          // signs: draws the numbers; font: draws the words; other: the one that is led by this one and draws the other half
    const int Sheet = 48, Digit = 50, Plus = 62, Blades = 7;             // size the letters are kept in; fields of the sheet of signs
    const float Low = 292;                                               // nothing stands lower than this, in units: there are the cards
    bool empty = true, moved;
    /// <summary>For the checks: while Watch is on, how many texts lay over a button at the top.</summary>
    public static bool Watch; public static int Covered;
    /// <summary>For the checks: corners of both meshes in the last picture.</summary>
    public static int Corners => numbers_ + letters_; static int numbers_, letters_;

    public override Texture mainTexture => signs ? signs : font ? font.material.mainTexture : s_WhiteTexture;
    public override Material defaultMaterial => signs && Slab.Look ? Slab.Look : base.defaultMaterial;

    protected override void OnEnable() { base.OnEnable(); Font.textureRebuilt += Rebuilt; }
    protected override void OnDisable() { Font.textureRebuilt -= Rebuilt; base.OnDisable(); }
    void Rebuilt(Font f) { if (f == font) moved = true; }

    /// <summary>Both halves on one sheet. Leads the time of the texts.</summary>
    public static void Begin(RectTransform on, Texture signs, Font font)
    {
        Texts.Clear(); Print Make(string name) { var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform; r.SetParent(on, false); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; var p = r.gameObject.AddComponent<Print>(); p.raycastTarget = false; return p; }
        var words = Make("Words"); words.font = font; var numbers = Make("Numbers"); numbers.signs = signs; numbers.other = words; font.RequestCharactersInTexture(Texts.Letters, Sheet); words.SetAllDirty(); numbers.SetAllDirty();
    }

    void LateUpdate()
    {
        if (!signs) return; Texts.Step(Time.deltaTime); int live = Texts.Live; if (live == 0 && empty) return; empty = live == 0;
        // Asked for in every picture, so that the font does not give the letters away.
        foreach (var n in Texts.All) if (n.on && n.kind == Texts.Kind.Word) other.font.RequestCharactersInTexture(n.word, Sheet);
        SetVerticesDirty(); other.SetVerticesDirty(); if (other.moved) { other.moved = false; other.SetMaterialDirty(); }
    }

    const float Signs = 124; static readonly string[] Buttons = { "speed", "auto", "pause" };          // Signs: how far the signs at the top reach down, in units
    const float Bold = .022f;                                            // of the height of a number: so far to each side its face is laid again
    const float Quiet = .85f;                                            // damage that goes on by itself stays behind the hits
    static float Soft(float t) => Mathf.SmoothStep(0, 1, t);

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var cam = Camera.main; if (!cam || !signs && !font) return; float k = Hud.PageH / Screen.height; var r = rectTransform.rect; var safe = Screen.safeArea; float top = safe.yMax * k - 8, right = safe.xMax * k - 445, left = safe.xMin * k + 425;
        foreach (var n in Texts.All)
        {
            if (!n.on || n.age < 0 || n.kind == Texts.Kind.Word == (signs != null)) continue;
            float t = n.age / n.life, fade = Soft(n.age / .09f) * Soft((1 - t) / .34f), grow = Mathf.Lerp(.72f, 1, Soft(n.age / .12f)), out_ = 1 - (1 - t) * (1 - t), size, x = 0, y = 1.02f;
            // What a blow did jumps out: large at once, then down to its size, with a short hop.
            if (n.kind is Texts.Kind.Plain or Texts.Kind.Critical or Texts.Kind.Hurt or Texts.Kind.Holy) { grow = Mathf.Lerp(1.45f + .25f * n.heft, 1, Soft(n.age / .16f)); y += (.10f + .10f * n.heft) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(n.age / .24f)); }
            switch (n.kind)
            {
                case Texts.Kind.Critical: size = 44 + 10 * n.heft; y += .10f + .34f * out_; grow *= 1 + .16f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(n.age / .32f)); break;
                case Texts.Kind.Burn: size = 23; fade *= Quiet; x = -.36f + .06f * Mathf.Sin(n.age * 4.2f); y += -.10f + .62f * t; break;
                case Texts.Kind.Bleed: size = 23; fade *= Quiet; x = .06f * Mathf.Sin(n.age * 4.2f); y += -.22f + .62f * t; break;
                case Texts.Kind.Holy: size = 29 + 10 * n.heft; y += .05f + .44f * out_; break;
                case Texts.Kind.Hurt: size = (n.big ? 34 : 28) + 8 * n.heft; x = -.24f; y += .28f - .36f * out_; break;
                case Texts.Kind.Heal: size = n.number > 9 ? 31 : 26; x = .34f; y += .08f + .50f * out_; break;
                case Texts.Kind.Word: size = 27; y = 1.62f * n.tall + .20f + .50f * t; break;
                default: size = 30 + 12 * n.heft; y += .42f * out_; break;
            }
            if (n.kind != Texts.Kind.Word) { y *= n.tall; x += n.place switch { 1 => .32f, 2 => -.32f, 3 => .18f, 4 => -.18f, _ => 0 }; y += n.place switch { 0 => 0, 1 or 2 => .13f, _ => .30f }; }
            var s = cam.WorldToScreenPoint(n.at + new Vector3(x, y, 0)); if (s.z <= 0 || s.x < -40 || s.x > Screen.width + 40 || s.y < -40) continue;
            // The whole way of a text is moved down if its end would lie over the signs and buttons at the top, so words over one head keep their order.
            float wide = size * (n.kind == Texts.Kind.Word ? n.word.Length * .30f : n.big ? 1.6f : 1), end = cam.WorldToScreenPoint(n.at + new Vector3(x, n.kind == Texts.Kind.Word ? 1.62f * n.tall + .70f : 1.86f * n.tall, 0)).y * k + size * .6f, near = Mathf.Max(Mathf.InverseLerp(right - 90, right, s.x * k + wide), Mathf.InverseLerp(left + 90, left, s.x * k - wide));
            float high = s.y * k - Mathf.Max(0, end - Mathf.Lerp(top, top - Signs, near)); if (Watch) foreach (string b in Buttons) { var at = Hud.Where(b) * k; if (Mathf.Abs(at.x - s.x * k) < wide + 40 && Mathf.Abs(at.y - high) < size * .5f + 40) Covered++; }
            var mid = new Vector2(r.xMin + s.x * k, r.yMin + Mathf.Max(Low, high)); if (font) Letters(vh, n, mid, size * grow, fade); else Digits(vh, n, mid, size * grow, fade);
        }
        if (signs) numbers_ = vh.currentVertCount; else letters_ = vh.currentVertCount;
    }

    static Color32 With(Color c, float a) { c.a = a; return c; }
    static readonly Color Dark = new(.03f, .02f, .06f);
    static readonly Vector2[] around = { new(1, 0), new(.5f, .87f), new(-.5f, .87f), new(-1, 0), new(-.5f, -.87f), new(.5f, -.87f), new(0, -1.7f) };

    /// <summary>First all dark copies, then the bright signs, so that no neighbour is darkened. A critical one has a stronger edge: its orange would be lost in fire.</summary>
    void Digits(VertexHelper vh, Texts.Note n, Vector2 mid, float high, float fade)
    {
        int count = n.number > 9999 ? 5 : n.number > 999 ? 4 : n.number > 99 ? 3 : n.number > 9 ? 2 : 1, first = n.kind == Texts.Kind.Heal ? 1 : 0; float step = high * .66f, wide = high * .60f, all = step * (count + first - 1) + wide, left = mid.x - all / 2;
        for (int pass = 0; pass <= around.Length; pass++)
        {
            bool face = pass == around.Length; var c = face ? With(n.color, fade) : With(Dark, fade * (n.big ? .50f : .26f)); var off = face ? Vector2.zero : around[pass] * (high * (n.big ? .085f : .075f)); int rest = n.number; float y = mid.y - high / 2 + off.y;
            // The letters of the sheet are thin: the face is laid three times side by side, so that a number has weight.
            for (int i = count - 1; i >= 0; i--) { float x = left + (i + first) * step + off.x; Sign(vh, Digit + rest % 10, x, y, wide, high, .20f, c); if (face) { Sign(vh, Digit + rest % 10, x - high * Bold, y, wide, high, .20f, c); Sign(vh, Digit + rest % 10, x + high * Bold, y, wide, high, .20f, c); } rest /= 10; }
            if (first == 1) Sign(vh, Plus, left + off.x, y, wide, high, .20f, c); if (n.big) Sign(vh, Blades, left - high * .92f + off.x, y + high * .06f, high * .86f, high * .86f, 0, c);
        }
    }

    /// <summary>One field of the sheet; cut: this part of its width is left out on both sides.</summary>
    static void Sign(VertexHelper vh, int i, float x, float y, float w, float h, float cut, Color32 c)
    {
        float u = i % 8 / 8f, v = 1 - (i / 8 + 1) / 8f, a = u + cut / 8, b = u + (1 - cut) / 8; int q = vh.currentVertCount;
        vh.AddVert(new Vector3(x, y), c, new Vector2(a, v)); vh.AddVert(new Vector3(x, y + h), c, new Vector2(a, v + .125f)); vh.AddVert(new Vector3(x + w, y + h), c, new Vector2(b, v + .125f)); vh.AddVert(new Vector3(x + w, y), c, new Vector2(b, v)); vh.AddTriangle(q, q + 1, q + 2); vh.AddTriangle(q + 2, q + 3, q);
    }

    void Letters(VertexHelper vh, Texts.Note n, Vector2 mid, float size, float fade)
    {
        float k = size / Sheet, all = 0; foreach (char l in n.word) if (font.GetCharacterInfo(l, out var i, Sheet)) all += i.advance;
        for (int pass = 0; pass <= around.Length; pass++)
        {
            bool face = pass == around.Length; var c = face ? With(n.color, fade) : With(Dark, fade * .26f); var off = face ? Vector2.zero : around[pass] * (size * .07f); float x = mid.x - all * k / 2 + off.x, y = mid.y - size * .36f + off.y;
            foreach (char l in n.word)
            {
                if (!font.GetCharacterInfo(l, out var i, Sheet)) continue; int q = vh.currentVertCount;
                if (i.maxX > i.minX) { vh.AddVert(new Vector3(x + i.minX * k, y + i.minY * k), c, i.uvBottomLeft); vh.AddVert(new Vector3(x + i.minX * k, y + i.maxY * k), c, i.uvTopLeft); vh.AddVert(new Vector3(x + i.maxX * k, y + i.maxY * k), c, i.uvTopRight); vh.AddVert(new Vector3(x + i.maxX * k, y + i.minY * k), c, i.uvBottomRight); vh.AddTriangle(q, q + 1, q + 2); vh.AddTriangle(q + 2, q + 3, q); }
                x += i.advance * k;
            }
        }
    }
}
