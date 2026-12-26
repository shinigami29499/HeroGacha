using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>What the screens are made of: the pictures of the heroes, boxes, plates, signs, letters and buttons.</summary>
public partial class Hud
{
    static Rect Cell(string name) { int i = name == "" ? 63 : Array.IndexOf(Names, name); if (i < 0) i = 63; var r = new Rect(i % 8 / 8f, 1 - (i / 8 + 1) / 8f, 1 / 8f, 1 / 8f); return i == 63 ? new Rect(r.center, Vector2.zero) : r; }
    // ---------------------------------------------------------------- pictures of the heroes

    /// <summary>A picture or a part of one. old: a render that stands in because the drawing is missing.</summary>
    struct Pic { public Texture from; public Rect part; public bool old; public float shape; }
    readonly Dictionary<string, Texture> drawn = new(); OldPictures older;
    /// <summary>The renders from before the drawings. Loaded only when one is needed.</summary>
    OldPictures Older => older ? older : older = Resources.Load<OldPictures>("OldPictures");
    static string File(Kit k, string name) => "Cards/" + k.art + "/" + name;
    /// <summary>The sheet with everything the fight shows of this hero, or null.</summary>
    Texture Fight(Kit k) { if (k.art == null) return null; string f = File(k, "fight"); if (!drawn.TryGetValue(f, out var t)) drawn[f] = t = Resources.Load<Texture>(f); return t; }
    /// <summary>A field of that sheet as Tools/cards.py lays it out: 1024 x 1024 points, y from the top.</summary>
    static Pic Field(Texture sheet, float x, float y, float w, float h) => new() { from = sheet, part = new Rect(x / 1024, 1 - (y + h) / 1024, w / 1024, h / 1024), shape = w / h };
    static Pic Fit(Pic p, float shape, float at = .55f) { p.part = Cut(p.part, shape, p.shape, at); return p; }
    /// <summary>Whose portrait: her own, else Lin's.</summary>
    Kit Whose(Kit k) => Fight(k) ? k : Kit.Of(Job.Warrior);
    Pic Portrait(Kit k, int place, float shape, float at = .55f) { k = Whose(k); return Fight(k) is { } t ? Fit(Field(t, 2 + place % k.faces * 204, 2, 200, 299), shape, at) : OldFace(place, shape); }
    /// <summary>Her eyes, for the band that names the ultimate.</summary>
    Pic Eyes(Kit k, int place, float shape) { k = Whose(k); int i = place % k.faces; return Fight(k) is { } t ? Fit(Field(t, 2 + i % 2 * 508, 306 + i / 2 * 190, 504, 186), shape) : OldFace(place, shape, .58f); }
    /// <summary>The picture of a skill in the fight: the ultimate, or the skill beside it.</summary>
    Pic Small(Kit k, Skill s, float shape) => Fight(k) is { } t ? Fit(s == k.Ultimate ? Field(t, 700, 686, 125, 186) : Field(t, 510, 686, 186, 186), shape) : OldSkill(s, shape);
    Pic OldFace(int place, float shape, float at = .55f) => new() { from = Older ? Older.faces : null, part = Cut(Face(place), shape, .8f, at), old = true };
    Pic OldSkill(Skill s, float shape) => new() { from = Older ? Older.skills : null, part = Cut(Art(s.art), shape, 1), old = true };

    static Rect Face(int i) => new(i % 4 / 4f, i % 8 < 4 ? .5f : 0, .25f, .5f);
    static Rect Art(int i) { const float e = .004f; return new Rect(i % 2 / 2f + e, (i < 2 ? .5f : 0) + e, .5f - 2 * e, .5f - 2 * e); }
    /// <summary>A part of a picture in another shape. shape: width by height; own: that of the picture; at: how far up the part lies.</summary>
    static Rect Cut(Rect r, float shape, float own = .8f, float at = .55f) { if (shape < own) { float w = r.width * shape / own; return new Rect(r.x + (r.width - w) / 2, r.y, w, r.height); } float h = r.height * own / shape; return new Rect(r.x, r.y + (r.height - h) * at, r.width, h); }

    // ---------------------------------------------------------------- building blocks

    static readonly Vector2 Mid = new(.5f, .5f), Corner = new(0, 1);
    static RectTransform Box(Transform on, Vector2 anchor, float x, float y, float w, float h, Vector2? pivot = null)
    {
        var r = (RectTransform)new GameObject("Box", typeof(RectTransform)).transform; r.SetParent(on, false); r.anchorMin = r.anchorMax = anchor; r.pivot = pivot ?? Mid; r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x, y); return r;
    }
    /// <summary>A box measured from the upper left corner of what it stands on.</summary>
    static RectTransform At(Transform on, float x, float y, float w, float h) => Box(on, Corner, x, -y, w, h, Corner);
    static RectTransform Whole(Transform on, string name) { var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform; r.SetParent(on, false); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return r; }

    static Slab Draw(RectTransform r, Texture from, Rect part, Color c) { var s = r.gameObject.AddComponent<Slab>(); s.picture = from; s.part = part; s.color = c; s.raycastTarget = false; return s; }
    static Slab Draw(RectTransform r, Pic p, Color c) => Draw(r, p.from, p.part, c);
    Slab Flat(RectTransform r, Color c) => Draw(r, icons, Cell(""), c);
    Slab Sign(RectTransform r, string name, Color c) => Draw(r, icons, Cell(name), c);
    Figure Number(RectTransform r, string text, Color c, float side = 0) { var f = r.gameObject.AddComponent<Figure>(); f.picture = icons; f.side = side; f.color = c; f.raycastTarget = false; f.Text = text; return f; }
    /// <summary>Letters. dark: they stand over the fight and get a soft shadow.</summary>
    Text Word(RectTransform r, string text, int size, Color c, TextAnchor side = TextAnchor.MiddleLeft, bool thick = false, bool dark = true, bool wrap = false)
    {
        var t = r.gameObject.AddComponent<Text>(); t.font = thick ? heavy : plain; t.fontSize = size; t.color = c; t.alignment = side; t.text = text; t.raycastTarget = false; t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.lineSpacing = 1.08f;
        if (dark) { var o = r.gameObject.AddComponent<Shadow>(); o.effectColor = new Color(0, 0, .03f, .75f); o.effectDistance = new Vector2(1.5f, -1.5f); } return t;
    }
    static void OnTap(Graphic g, Action act) { g.raycastTarget = true; g.gameObject.AddComponent<Tap>().act = act; }
    Canvas Sheet(string name, int order)
    {
        var go = new GameObject(name); go.transform.SetParent(transform, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order; c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;
        var s = go.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; return c;
    }
    /// <summary>The part of the glass without camera hole and round corners.</summary>
    static RectTransform Safe(Canvas c) { var r = Whole(c.transform, "Safe"); var a = Screen.safeArea; r.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height); r.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height); return r; }

    readonly Dictionary<string, RectTransform> places = new();
    /// <summary>Only for checks: where a button is on the glass.</summary>
    public static Vector2 Where(string name) => one.places.TryGetValue(name, out var r) && r ? (Vector2)r.TransformPoint(r.rect.center) : new Vector2(-1, -1);

    /// <summary>The coloured edge of a card with its little marks.</summary>
    void Edge(RectTransform card, float wide, Color c)
    {
        float h = card.sizeDelta.y; Flat(At(card, 0, 0, wide, h), c).Round(Mathf.Min(8, wide * .8f)).Foot(new Color(c.r * .72f, c.g * .35f, c.b * .5f)); float d = wide * .34f; for (int i = 0; i < 3; i++) Flat(At(card, (wide - d) / 2, h * .10f + i * d * 2.4f, d, d), A(White, .85f)).Round(d / 2); for (int i = 0; i < 5; i++) Flat(At(card, (wide - d) / 2, h * .70f + i * d * 2, d, d * .7f), A(White, .35f));
    }

    // ---------------------------------------------------------------- forged iron and coloured glass

    static readonly Color Ground = new(.055f, .067f, .098f), Bright = new(.94f, .93f, .90f), Soft = new(.70f, .73f, .79f), Brass = new(.83f, .68f, .40f), Glow = new(1, .85f, .54f),
        Iron = new(.175f, .20f, .25f), IronLow = new(.098f, .114f, .155f), IronLine = new(.40f, .435f, .51f), Heated = new(.74f, .29f, .125f), HeatedLow = new(.48f, .135f, .08f),
        Ruby = new(.72f, .20f, .20f), Amber = new(.80f, .60f, .24f), Blue = new(.20f, .43f, .66f);

    /// <summary>A plate of iron with cut corners; lit: glowing, for what is meant or chosen. Returns its plate and its line.</summary>
    (Slab plate, Slab line) Forged(Transform on, float x, float y, float w, float h, bool lit = false, float cut = 12)
    {
        Flat(At(on, x, y + 4, w, h), A(Color.black, .45f)).Round(cut).Soft(14); var plate = Flat(At(on, x, y, w, h), Color.white).Cut(cut); var line = Flat(At(on, x, y, w, h), Color.white).Cut(cut).Line(2); Heat(plate, line, lit); return (plate, line);
    }
    static void Heat(Slab plate, Slab line, bool lit) { plate.color = lit ? Heated : Iron; plate.Foot(lit ? HeatedLow : IronLow).free = true; line.color = lit ? Glow : IronLine; line.Foot(lit ? new Color(.80f, .47f, .18f) : new Color(.19f, .215f, .27f)).free = true; }
    /// <summary>A diamond of glass in a gold line.</summary>
    Slab Gem(Transform on, float x, float y, float s, Color c) { Flat(At(on, x, y, s, s), Brass).Cut(s / 2); Flat(At(on, x + 3, y + 3, s - 6, s - 6), Ground).Cut(s / 2 - 3); var g = Flat(At(on, x + 6, y + 6, s - 12, s - 12), c * 1.12f).Cut(s / 2 - 6).Foot(c * .72f); return g; }
    /// <summary>A pointed window. Its picture stands behind the whole of it; nothing in it: dark.</summary>
    Pane Window(RectTransform r, Texture from, Rect part, Color glass, float ring, float rise) { var p = r.gameObject.AddComponent<Pane>(); p.picture = from; p.part = part; p.color = glass; p.ring = ring; p.rise = rise; p.raycastTarget = false; return p; }
    Pane Window(RectTransform r, Pic p, Color glass, float ring, float rise) => Window(r, p.from, p.part, glass, ring, rise);
    /// <summary>The star: this hero is in the team.</summary>
    void Member(Transform on, float x, float y, float s) { var star = Sign(At(on, x, y, s, s), "supporter", Glow); star.part = Star; }

    /// <summary>The dark ground of a whole page with a few beams of coloured light, and the board of 1920 x 1080 on it. On narrow glass the board becomes smaller.</summary>
    RectTransform Hall(string name, out RectTransform page)
    {
        page = Whole(pages, name); Flat(Whole(page, "Ground"), new Color(.105f, .13f, .19f)).Foot(Ground).free = true; page.GetChild(0).GetComponent<Slab>().raycastTarget = true;
        foreach (var (x, w, c) in new[] { (-560f, 110f, Amber), (-110f, 80f, Blue), (350f, 40f, Ruby) }) { var b = Box(page, Mid, x, 0, w, 2600); b.localRotation = Quaternion.Euler(0, 0, -24); Flat(b, A(c, .085f)).Foot(A(c, .02f)).Soft(150).free = true; }
        var all = Box(page, Mid, 0, 0, 1920, 1080); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / 1920); return all;
    }
    /// <summary>The way back in the upper left corner, and the name of the page.</summary>
    RectTransform Header(RectTransform all, string place, string title, Action act) { var r = At(all, 40, 32, 116, 76); places[place] = r; Forged(r, 0, 0, 116, 76); Sign(At(r, 38, 18, 40, 40), "back", Bright); OnTap(Flat(At(r, -20, -20, 156, 116), Clear), act); if (title != null) Word(At(all, 190, 32, 700, 76), title, 52, Bright, thick: true); return r; }
    /// <summary>A long button of iron with its sign in a diamond.</summary>
    RectTransform Bar_(Transform on, float x, float y, float w, float h, string sign, string text, bool main, string name, Action act)
    {
        var r = At(on, x, y, w, h); places[name] = r; Forged(r, 0, 0, w, h, main); float s = h * .60f; Gem(r, h * .24f, (h - s) / 2, s, main ? new Color(.85f, .30f, .16f) : Blue); Sign(At(r, h * .24f + s * .26f, (h - s * .48f) / 2, s * .48f, s * .48f), sign, Color.white);
        Word(At(r, h * 1.06f, 0, w - h * 1.1f, h), text, (int)Mathf.Min(40, h * .36f), Bright, thick: true); OnTap(Flat(At(r, 0, 0, w, h), Clear), act); return r;
    }
}
