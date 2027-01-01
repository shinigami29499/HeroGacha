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
    Kit Whose(Kit k) => Fight(k) ? k : Whom_(k) >= 0 && Fight(Kit.Of(Job.Supporter)) ? Kit.Of(Job.Supporter) : Kit.Of(Job.Warrior);
    /// <summary>Which picture of the hero of two bodies is meant: 0 both sisters, 1 Eva, 2 Mor; -1: another hero.</summary>
    static int Whom_(Kit k) => k.hero switch { "Evamor" => 0, "Eva" => 1, "Mor" => 2, _ => -1 };
    Pic Portrait(Kit k, int place, float shape, float at = .55f) { int whom = Whom_(k); k = Whose(k); return Fight(k) is { } t ? Fit(Field(t, 2 + (whom >= 0 ? whom : place % k.faces) * 204, 2, 200, 299), shape, at) : OldFace(place, shape); }
    /// <summary>One of the three face cards of a hero (Tools/face_sheet.py), 0 to 2; 1 is the calm one. Null: she has none.</summary>
    Pic? FaceCard(Kit k, int i) { if (k.art == null) return null; string f = File(k, "faces"); if (!drawn.TryGetValue(f, out var t)) drawn[f] = t = Resources.Load<Texture>(f); const float e = .006f; return t ? new Pic { from = t, part = new Rect((i + e) / 3, e, (1 - 2 * e) / 3, 1 - 2 * e), shape = 1 } : null; }
    /// <summary>The face of one of the two sisters of Evamor, for the half of a card.</summary>
    Pic Sister(bool eva, float shape) { string f = "Cards/evamor/" + (eva ? "eva" : "mor"); if (!drawn.TryGetValue(f, out var t)) drawn[f] = t = Resources.Load<Texture>(f); return Fit(new Pic { from = t, part = new Rect(0, 0, 1, 1), shape = 1 }, shape); }
    /// <summary>A small square head, cut from the sheet of the fight so that every head fills its square alike. The face cards do not: some are cut-outs with a small head and empty room around it.</summary>
    Pic Head(Kit k) => Portrait(k, 0, 1, .8f);
    /// <summary>The square face of a hero where heroes are picked; the two sisters stand side by side in it, each with her own face.</summary>
    void Faced(RectTransform r, float d, Job job, Color tone)
    {
        if (Amounts.Places(job) < 2) { Draw(At(r, 0, 0, d, d), Head(Kit.Of(job)), tone).Cut(CornerS); return; }
        float half = (d - 4) / 2; for (int i = 0; i < 2; i++) Draw(At(r, i * (half + 4), 0, half, d), Sister(i == 0, half / d), tone).Cut(CornerS);
    }
    /// <summary>Her eyes, for the band that names the ultimate.</summary>
    Pic Eyes(Kit k, int place, float shape) { int whom = Whom_(k); k = Whose(k); int i = whom >= 0 ? whom : place % k.faces; return Fight(k) is { } t ? Fit(Field(t, 2 + i % 2 * 508, 306 + i / 2 * 190, 504, 186), shape) : OldFace(place, shape, .58f); }
    /// <summary>The picture of a skill in the fight: the ultimate, or the skill beside it.</summary>
    Pic Small(Kit k, Skill s, float shape) => Fight(k) is { } t ? Fit(s != k.Ultimate ? Field(t, 510, 686, 186, 186) : shape > .85f ? Field(t, 829, 686, 186, 186) : Field(t, 700, 686, 125, 186), shape) : OldSkill(s, shape);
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
    /// <summary>A sign by its name, from the sheet of the fight or, if it is not there, from that of the menus.</summary>
    /// <summary>The colours a hero is shown in: tone on dark ground, strip for edges and plates. Their theme, no rule of the fight.</summary>
    static (Color tone, Color strip) Theme(Kit k) => k.second == Kit.Second.Spirit ? (new(.86f, .82f, 1), new(.56f, .50f, .74f)) : k.job switch
    {
        Job.Knight => (new(1, .90f, .66f), new(.96f, .76f, .34f)),
        Job.Healer or Job.Priest => (new(.86f, .95f, .66f), new(.46f, .66f, .22f)),
        Job.Assassin => (new(.62f, .84f, 1), new(.20f, .52f, .86f)),
        Job.Mage => (new(.95f, .66f, .84f), new(.50f, .20f, .42f)),
        Job.Wanderer => (new(.86f, .94f, .82f), new(.30f, .50f, .36f)),
        Job.Guard => (new(1, .74f, .66f), new(.80f, .24f, .18f)),
        Job.Frost => (new(.76f, .97f, .98f), new(.24f, .66f, .70f)),
        _ => (Gold, Fire),
    };
    Slab Sign(RectTransform r, string name, Color c) => Array.IndexOf(MenuSigns, name) >= 0 && Array.IndexOf(Names, name) < 0 ? MenuSign(r, name, c) : Draw(r, icons, Cell(name), c);
    Figure Number(RectTransform r, string text, Color c, float side = 0) { var f = r.gameObject.AddComponent<Figure>(); f.picture = icons; f.side = side; f.color = c; f.raycastTarget = false; f.Text = text; return f; }
    /// <summary>Letters. dark: they stand over the fight and get a soft shadow.</summary>
    Text Word(RectTransform r, string text, int size, Color c, TextAnchor side = TextAnchor.MiddleLeft, bool thick = false, bool dark = true, bool wrap = false)
    {
        var t = r.gameObject.AddComponent<Text>(); t.font = thick ? heavy : plain; t.fontSize = Mathf.RoundToInt(Sized(size)); t.color = c; t.alignment = side; t.text = text; t.raycastTarget = false; t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.lineSpacing = 1.08f;
        if (dark) { var o = r.gameObject.AddComponent<Shadow>(); o.effectColor = new Color(0, 0, .03f, .75f); o.effectDistance = new Vector2(1.5f, -1.5f); } return t;
    }
    static void OnTap(Graphic g, Action act) { g.raycastTarget = true; g.gameObject.AddComponent<Tap>().act = act; }
    Canvas Sheet(string name, int order)
    {
        var go = new GameObject(name); go.transform.SetParent(transform, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order; c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;
        var s = go.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(PageW, PageH); s.matchWidthOrHeight = 1; return c;
    }
    /// <summary>The part of the glass without camera hole and round corners.</summary>
    static RectTransform Safe(Canvas c) { var r = Whole(c.transform, "Safe"); Fitted(r); return r; }
    static void Fitted(RectTransform r) { var a = SafeA; r.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height); r.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height); }

    readonly Dictionary<string, RectTransform> places = new();
    /// <summary>Only for checks: where a button is on the glass.</summary>
    public static Vector2 Where(string name) => one.places.TryGetValue(name, out var r) && r ? (Vector2)r.TransformPoint(r.rect.center) : new Vector2(-1, -1);

    /// <summary>Only for checks: this place is there and shown.</summary>
    public static bool Seen(string name) => one.places.TryGetValue(name, out var r) && r && r.gameObject.activeInHierarchy;

    /// <summary>Only for checks: where a place lies on the glass, in points of the screen from its lower left corner.</summary>
    public static Rect Area(string name) { if (!one.places.TryGetValue(name, out var r) || !r) return default; var c = new Vector3[4]; r.GetWorldCorners(c); return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y); }
    /// <summary>Only for checks: moves the list of this name, 0 its top, 1 its end. Returns how far it can be moved.</summary>
    public static float Scroll(string name, float share) { if (!one.places.TryGetValue(name, out var r) || !r || !r.TryGetComponent(out ScrollRect push)) return 0; push.velocity = Vector2.zero; push.verticalNormalizedPosition = 1 - share; return push.content.rect.height - push.viewport.rect.height; }

    /// <summary>A thin mark at the right edge of a list that is longer than its view: how much there is, and where one is. It only shows, the list is pushed anywhere.</summary>
    void Thumb(ScrollRect push, float x, float inset, Color c)
    {
        var view = push.viewport; float high = view.sizeDelta.y; if (push.content.sizeDelta.y <= high + 1) return;
        var way = At(view, x, inset, 5, high - 2 * inset); Flat(way, A(c, .25f)).Round(2); var grip = Whole(way, "Grip"); Flat(grip, c).Round(2); var bar = way.gameObject.AddComponent<Scrollbar>(); bar.transition = Selectable.Transition.None; bar.interactable = false; bar.navigation = new Navigation { mode = Navigation.Mode.None }; bar.handleRect = grip; bar.direction = Scrollbar.Direction.BottomToTop; push.verticalScrollbar = bar;
    }

    // ---------------------------------------------------------------- the main button

    /// <summary>The main button in its two sizes, MainW and SmallW in HudScale.cs (owner, 29 December 2026, "no orange gradient pill": flat, no capsule, no gradient, no blurred shadow, small cut corners, a thin inner line, one strong colour and a sign): the one main button of a page, and the one inside a card, a panel or a strip. No screen has another.</summary>
    static string SignFor(string place) => place.StartsWith("recruit") ? "cards" : place.StartsWith("raise") ? "raise" : place == "resultagain" ? "again" : place.Contains("claim") || place == "gotit" || place == "shopgift" ? "check" : "play";
    /// <summary>An orange button with its upper left corner here. What the finger hits is never lower than Finger. can: false shows it grey and it does nothing.</summary>
    RectTransform Orange(Transform on, float x, float y, bool main, string place, string text, Action act, out Slab plate, out Text word, string sign = "", bool menu = false, bool can = true)
    {
        float w = main ? MainW : SmallW, h = main ? MainH : SmallH, more = Mathf.Max(0, Finger - h) / 2, face = main ? 58 : 34, gap = main ? 20 : 14; int size = main ? TextHead : TextNote; var ink = can ? Color.white : Lead;
        var cell = At(on, x, y - more, w, h + 2 * more); places[place] = cell; if (can) { OnTap(Flat(cell, Clear), act); cell.GetComponent<Tap>().firm = true; }
        float cut = main ? 20 : 14, inset = main ? 8 : 6; plate = Flat(At(cell, 0, more, w, h), Amber).Cut(cut); Meant(plate, can, Plate); Flat(At(cell, inset, more + inset, w - 2 * inset, h - 2 * inset), A(can ? Color.white : Lead, .45f)).Cut(cut - inset * .6f).Line(2);
        if (sign == "" && text != "") sign = SignFor(place);
        if (sign == "") { if (text != "") size = (int)Mathf.Min(size, size * (w - 40) / Wide(text, size)); word = Word(At(cell, 0, more, w, h), text, size, ink, TextAnchor.MiddleCenter, true, false); return cell; }
        float room = w - face - gap - (main ? 60 : 40), said = Wide(text, size); if (said > room) { size = (int)(size * room / said); said = Wide(text, size); }
        float from = (w - face - gap - said) / 2; var s = At(cell, from, more + (h - face) / 2, face, face); if (menu) MenuSign(s, sign, ink); else Sign(s, sign, ink);
        word = Word(At(cell, from + face + gap, more, said + 6, h), text, size, ink, thick: true, dark: false); return cell;
    }
    RectTransform Orange(Transform on, float x, float y, bool main, string place, string text, Action act, string sign = "", bool menu = false, bool can = true) => Orange(on, x, y, main, place, text, act, out _, out _, sign, menu, can);
    /// <summary>The same button in orange, or in another colour while it is not what is meant.</summary>
    static void Meant(Slab plate, bool on, Color off) => plate.color = on ? Amber : off;

    // ---------------------------------------------------------------- shades

    // A gradient is always two shades of one colour, the lighter one above, and only where it does something: the main button, the bars, the ground behind a hero, the dark behind words on a picture. Never on text, signs, small buttons, rows or numbers of damage (owner, 29 December 2026).
    static readonly (Color, Color) Healthy = (new(.55f, .98f, .50f), new(.24f, .76f, .36f)), Manaful = (new(.56f, .85f, 1), new(.24f, .56f, .96f)), Hostile = (new(1, .27f, .32f), new(.70f, .06f, .16f));
    static Slab Shaded(Slab s, (Color, Color) tone) { s.color = tone.Item1; return s.Foot(tone.Item2); }
    /// <summary>The colours of a hero's pages: 0 red, 1 blue, 2 gold (Blocks_, Dusks).</summary>
    static int Own(string hero) => hero == "Tansy" ? 2 : hero == "Lielle" ? 1 : hero is "Evamor" or "Eva" or "Mor" ? 3 : 0;
    static readonly (Color, Color)[] Dusks = { (new(.56f, .17f, .15f), new(.085f, .035f, .05f)), (new(.17f, .33f, .52f), new(.035f, .05f, .085f)), (new(.34f, .46f, .20f), new(.05f, .075f, .04f)), (new(.36f, .32f, .48f), new(.06f, .05f, .085f)) };
    /// <summary>The ground of a page that belongs to a hero: her colour behind her, dark where the words and tiles stand. One layer, no picture.</summary>
    Slab Dusk(RectTransform page, string hero) { var (tone, dark) = Dusks[Own(hero)]; var g = Flat(Whole(page, "Ground"), tone).Far(dark).Ramp(.12f, .86f); g.raycastTarget = true; return g; }          // no specks here: on these pages they looked like dirt

    /// <summary>The coloured edge of a card with its little marks.</summary>
    void Edge(RectTransform card, float wide, Color c)
    {
        float h = card.sizeDelta.y; Flat(At(card, 0, 0, wide, h), c).Round(Mathf.Min(8, wide * .8f)).Foot(c.g > .6f ? new Color(c.r * .80f, c.g * .72f, c.b * .55f) : new Color(c.r * .72f, c.g * .35f, c.b * .5f)); float d = wide * .62f; for (int i = 0; i < 3; i++) Flat(At(card, (wide - d) / 2, h * .10f + i * d * 1.5f, d, d), A(White, i == 1 ? 1 : .6f)).Cut(d / 2);
    }
    /// <summary>The thin divider of the pages: a line, thicker in the middle, three small diamonds below.</summary>
    void Divider(Transform on, float y, float w) { Flat(Box(on, new Vector2(.5f, 1), 0, -y, w, 2), Hair); Flat(Box(on, new Vector2(.5f, 1), 0, -y, 54, 5), Lead); for (int i = -1; i < 2; i++) Flat(Box(on, new Vector2(.5f, 1), i * 14, -y - 12, i == 0 ? 9 : 6, i == 0 ? 9 : 6), i == 0 ? Fire : Hair).Cut(i == 0 ? 4.5f : 3); }
    /// <summary>The star: this hero is in the team.</summary>
    void Member(Transform on, float x, float y, float s, Color c) { var star = Sign(At(on, x, y, s, s), "supporter", c); star.part = Star; }
    /// <summary>The light ground of a whole page and the board of PageW x PageH on it, as wide as the glass. On narrow glass the board becomes smaller.</summary>
    RectTransform Hall(string name, out RectTransform on) { on = Whole(pages, name); var ground = Draw(Whole(on, "Ground"), page, new Rect(0, 0, 1, 1), Color.white); ground.raycastTarget = true; grounds.Add(ground); Air(on, new Color(.80f, .62f, .42f, .30f), 16, false); var all = Box(on, Mid, 0, 0, PageW, PageH); all.localScale = Vector3.one * Fitting; Framed(all); return all; }
    /// <summary>One large framed panel under the head of a light page, so that no wide empty ground is left (owner, 29 December 2026: "ui screen is filled. our look spacious, empty. and boring"): a thin line and a mark in each corner.</summary>
    void Framed(RectTransform all)
    {
        const float x = 24, top = Finger + 6; float w = PageW - 2 * x, h = PageH - top - 22; var p = At(all, x, top, w, h); p.name = "Frame"; Flat(p, new Color(1, 1, 1, .38f)).Round(CornerM); Flat(At(p, 0, 0, w, h), A(Hair, .55f)).Round(CornerM).Line(2);
        foreach (var (cx, cy) in new[] { (14f, 14f), (w - 40, 14f), (14f, h - 40), (w - 40, h - 40) }) { Flat(At(p, cx, cy, 26, 4), A(Fire, .7f)); Flat(At(p, cx + (cx > w / 2 ? 22 : 0), cy + (cy > h / 2 ? -22 : 0), 4, 26), A(Fire, .7f)); }
    }
    /// <summary>The way back in the upper left corner, and the name of the page. dusk: it stands on the dark ground of a hero.</summary>
    RectTransform Header(Transform on, string place, string title, Action act, bool dusk = false) { while (on.parent != pages) on = on.parent; return BackOn(on, place, title, act, dusk); }
    /// <summary>The one Back button of the game (owner, 29 December 2026: "Back button not consitent location"): the same place, size and look on every page and everything that lies over one. on: fills the glass. The place is the button, with "area" behind it what the finger can touch.</summary>
    RectTransform BackOn(Transform on, string place, string title, Action act, bool dusk = false)
    {
        const float w = BackW, h = BackH, reach = 26; var r = At(on, EdgeL, EdgeT, w, h); places[place] = r;
        // A small dark plate with a white triangle drawn in outline (owner, 30 December 2026: "change all back button to look like this"). Closed on all three sides: no chevron.
        Flat(At(r, 0, 5, w, h), Shade).Round(CornerM).Soft(16); Flat(At(r, 0, 0, w, h), new Color(.17f, .17f, .20f)).Round(CornerM); Flat(At(r, 0, 0, w, h), A(Color.white, .22f)).Round(CornerM).Line(1.5f);
        const float wide_ = 32, high = 38, thick = 4.5f; var tip = new Vector2(w / 2 - wide_ * .6f, h / 2); Vector2 up = tip + new Vector2(wide_, -high / 2), down = tip + new Vector2(wide_, high / 2); Stroke(tip, up); Stroke(up, down); Stroke(down, tip);
        void Stroke(Vector2 from, Vector2 to) { var way = to - from; float len = way.magnitude + thick; var line = Box(r, new Vector2(0, 1), (from.x + to.x) / 2, -(from.y + to.y) / 2, len, thick); line.localEulerAngles = new Vector3(0, 0, -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg); Flat(line, Color.white).Round(thick / 2); }
        var tap = Flat(At(r, -reach, -Mathf.Min(EdgeT, (Finger - h) / 2), w + 2 * reach, Finger), Clear); OnTap(tap, act); places[place + "area"] = tap.rectTransform; backs[place] = r; if (title == "") return r;
        float x = EdgeL + w + 28, wide = Mathf.Min(620, Wide(title, 40)); var ink = dusk ? White : Ink; if (dusk) Flat(At(on, x - 18, EdgeT, wide + 36, 82), A(Night, .45f)).Round(CornerM); Word(At(on, x, EdgeT, 640, h - 8), title, TextRow, ink, thick: true, dark: dusk); Flat(At(on, x, EdgeT + 68, 56, 6), Fire).Capsule(3); return r;
    }
    /// <summary>So far down the head of a page takes the finger; what is touched begins below it.</summary>
    const float HeadHigh_ = Finger + 2;
    readonly Dictionary<string, RectTransform> backs = new();
}
