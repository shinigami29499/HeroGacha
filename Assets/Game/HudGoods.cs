using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Recruiting (Design/RECRUIT.md; owner, 29 December 2026: "Improve gâcha system, interface"): the page of the hero one looks for, the draw as a scene of its own, the chances and the last draws. What a draw gives and what it costs is decided and saved by Progress before anything of it is shown, so whoever closes the game in the middle loses nothing.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the page

    int railAt;          // which hero stands at the top of the ring of the recruit page

    /// <summary>A ring of tabs, one under the other: pulled with the finger or turned with the wheel it goes round without an end, and comes to rest on a whole tab.</summary>
    class Wheel : MonoBehaviour, IDragHandler, IEndDragHandler, IScrollHandler
    {
        public readonly List<RectTransform> tabs = new(); public float step, at; public int seats; public Action<int> stopped; bool held;
        public void OnDrag(PointerEventData e) { held = true; var box = (RectTransform)transform; float scale = box.lossyScale.y; at = Mathf.Repeat(at + e.delta.y / (scale > 0 ? scale : 1) / step, tabs.Count); Lay(); }
        public void OnEndDrag(PointerEventData e) { held = false; stopped?.Invoke((int)Mathf.Repeat(Mathf.Round(at), tabs.Count)); }
        public void OnScroll(PointerEventData e) { if (e.scrollDelta.y == 0) return; int to = (int)Mathf.Repeat(Mathf.Round(at) - Mathf.Sign(e.scrollDelta.y), tabs.Count); at = to; Lay(); stopped?.Invoke(to); }
        void Update() { if (held) return; float to = Mathf.Round(at); if (at == to) return; at = Mathf.MoveTowards(at, to, Time.unscaledDeltaTime * 6); Lay(); }
        public void Lay()
        {
            for (int i = 0; i < tabs.Count; i++)
            {
                float s = Mathf.Repeat(i - at + 1, tabs.Count) - 1; var t = tabs[i]; bool seen = s > -1 && s < seats;          // one seat over the top, where a tab comes in
                if (t.gameObject.activeSelf != seen) t.gameObject.SetActive(seen); if (seen) t.anchoredPosition = new Vector2(t.anchoredPosition.x, -s * step);
            }
        }
    }

    List<Drawn> pulled;          // what the last draw gave, while it is shown
    string recruitNote = "";                       // the note that lies over the page: "chances", "past" or none
    /// <summary>The colour of a rank, 1 common, 2 rare, 3 great: the same as the light of the draw has.</summary>
    static Color RankTone(int rank) => RareTones[Mathf.Clamp(rank, 1, 3) - 1];

    /// <summary>As the owner's sample of a summon screen (30 December 2026: "summon ui like this better"): the heroes one can look for as tabs in a rail at the left, a large panel with the chosen one and the rules of the draw, that hero's drawing over the right side, what is read now and then below the panel and the two draws at the lower right. Only what the rules have: no time limit, no rate that rises.</summary>
    void RecruitPage()
    {
        if (screens.TryGetValue("recruit", out var old)) { screens.Remove("recruit"); Forget("recruit", ref old); larges.RemoveAll(x => x.page == "old" && !x.on); } EndDraw();
        var wish = Progress.Wish; var k = Kit.Of(wish); var root = Whole(pages, "Recruit"); screens["recruit"] = root; Dusk(root, k.hero);
        float wide = ((RectTransform)pages).rect.width; const float Rail = 330, Gap = 36, Top = 200, Bottom = 1076, Low = 88;
        float panelX = EdgeL + Rail + Gap, panelW = Mathf.Clamp(wide * .38f, 960, 1180), artW = Mathf.Clamp(wide - panelX - panelW + 240, 900, 1350), foot = PageH - EdgeB - MainH, right = wide - EdgeR;

        // The drawing of the one who is looked for, over the right side, coming out of the dark.
        if (k.art != null) { var art = At(root, wide - artW, 0, artW, PageH); var drawn = Draw(art, null, new Rect(0, 0, 1, 1), Color.white); Tint(drawn, Color.white, false); Late("recruit", drawn, k, "portrait", () => OldFace(0, artW / PageH)); Slide(art, 70); }          // and there it stands still (owner: "stop zoom in and out for this")

        Header(root, "recruitback", Said("recruit"), () => Open(Back_("recruit")), true);
        var way = At(root, right - Finger + 30, 0, Finger, Finger); places["recruithome"] = way; Flat(At(way, (Finger - 128) / 2, EdgeT, 128, 72), Color.white).Capsule(36); MenuSign(At(way, (Finger - IconM) / 2, EdgeT + 14, IconM, IconM), "home", Ink);          // the plates of the other pages: dark ones were lost on a light drawing OnTap(Flat(At(way, 0, 0, Finger, Finger), Clear), ToHome);
        float money = right - Finger; foreach (var what in new[] { Reward.Of.Gems, Reward.Of.Tickets })
        {
            string has = Amount(Owned(what)); float w = Mathf.Max(200, Wide(has, 36) + 110); money -= w + 20; var r = At(root, money, EdgeT, w, 72); Flat(r, Color.white).Capsule(36); Worth(r, 22, 14, IconM, what); Owning(Word(At(r, 74, 0, w - 100, 72), has, TextRow, Ink, TextAnchor.MiddleRight, true, false), what);
        }

        // The rail: a ring of the heroes, four tabs seen at a time, turned with the finger or the wheel (owner, 31 December 2026: "Only should show up t 4 banner, rotate around"). A tap looks for that one.
        var built = Amounts.Built; const int Shown = 4; int seats = Mathf.Min(Shown, built.Length); float high = Mathf.Min(230, (foot - 24 - Top) / seats - 18), step = high + 18;
        var rail = At(root, EdgeL, Top, Rail, seats * step - 18); Flat(rail, Clear).raycastTarget = true; rail.gameObject.AddComponent<RectMask2D>(); var ring = rail.gameObject.AddComponent<Wheel>(); ring.step = step; ring.seats = seats;
        // The chosen one stays in sight: the ring is turned only as far as that needs.
        int chosen = Array.IndexOf(built, wish), slot = (int)Mathf.Repeat(chosen - railAt, built.Length); if (slot >= seats) railAt = (int)Mathf.Repeat(slot - seats < built.Length - slot ? chosen - seats + 1 : chosen, built.Length); ring.at = railAt; ring.stopped = at => railAt = at;
        foreach (var job in built)
        {
            var who = job; var h = Kit.Of(who); bool on = who == wish; float x = on ? 14 : 0, w = Rail - 14; var r = At(rail, x, 0, w, high); ring.tabs.Add(r); places["wish" + who] = r; Flat(r, new Color(.045f, .02f, .035f)).Cut(CornerM);
            var face = Draw(At(r, 0, 0, w, high), null, new Rect(0, 0, 1, 1), on ? Color.white : new Color(.6f, .6f, .66f)).Cut(CornerM); float seen = 5f / 7 / (w / high); if (h.art != null) larges.Add(new Large { page = "recruit", on = face, file = File(h, "portrait"), part = new Rect(0, 1 - .08f - seen, 1, seen), old = () => OldFace(0, w / high) });
            Flat(At(r, 0, high - 80, w, 80), A(Night, 0)).Foot(A(Night, .92f)).Ramp(0, .8f).Cut(CornerM); Word(At(r, 18, high - 56, w - 24, 50), h.hero, Into(h.hero, TextRow, (w - 30)), White, thick: true);
            if (on) Flat(At(r, 0, 0, w, high), Fire).Cut(CornerM).Line(5); OnTap(Flat(At(r, 0, 0, w, high), Clear), () => { if (Progress.Wish == who) return; Progress.Wish = who; Open("recruit"); });
        }
        ring.Lay();

        // The panel: whom one looks for, the two rules, and how far the guaranteed result is.
        const float pad = 56, strip = 170; float tall = Bottom - Top, inner = panelW - 2 * pad; var p = At(root, panelX, Top, panelW, tall); Slide(p, 50); Flat(p, A(Color.white, .93f)).Round(CornerL); Flat(At(p, 10, 10, panelW - 20, tall - 20), A(Hair, .7f)).Round(CornerM).Line(1.5f);
        string tag = Said("recruit.title"); float tagW = Mathf.Min(inner, Wide(tag, 30) + 56); Flat(At(p, pad, 46, tagW, 60), Fire).Cut(CornerS); Word(At(p, pad, 46, tagW, 60), tag, Into(tag, TextNote, (tagW - 30)), Color.white, TextAnchor.MiddleCenter, true, false);
        Word(At(p, pad, 130, inner, 110), k.hero, Into(k.hero, TextHuge, inner), Ink, thick: true, dark: false); if (Has(TitleKey(k.hero))) Word(At(p, pad, 244, inner, 46), Said(TitleKey(k.hero)), TextBody, Lead, dark: false);
        Sign(At(p, pad, 312, IconM, IconM), Names[(int)k.Class], Ink); Word(At(p, pad + 60, 310, 300, 50), k.Name, TextBody, Ink, thick: true, dark: false);
        Flat(At(p, pad, 388, inner, 1.5f), A(Hair, .9f));
        float line = 414; foreach (string rule in new[] { Said("recruit.wish", k.hero, Amounts.WishPart), Said("recruit.promise", Amounts.SureAfter) }) { var t = Word(At(p, pad, line, inner, 130), rule, TextBody, Ink, TextAnchor.UpperLeft, false, false, true); line += Mathf.Min(130, t.preferredHeight) + 22; }
        int still = Progress.UntilSure; Flat(At(p, 0, tall - strip, panelW, strip), Ink).Round(CornerL); Word(At(p, pad, tall - strip + 24, inner, 60), Said(still == 1 ? "recruit.sure.next" : "recruit.sure", still), TextRow, still <= 5 ? Gold : White, thick: true, dark: false);
        float barY = tall - 52, gone = (Amounts.SureAfter - still) / (float)(Amounts.SureAfter - 1); Flat(At(p, pad, barY, inner, 8), A(White, .2f)).Capsule(4); if (gone > 0) Flat(At(p, pad, barY, Mathf.Max(8, inner * gone), 8), Gold).Capsule(4); Flat(At(p, pad + inner - 26, barY - 9, 26, 26), Gold).Cut(13);

        // The name plate on the drawing: a tap shows the whole card.
        if (k.art != null) { float nw = Mathf.Max(300, Wide(k.hero, 44) + 160); var plate = At(root, right - nw, foot - 210, nw, 100); places["recruitcard"] = plate; Flat(plate, A(Night, .8f)).Cut(CornerM); Flat(At(plate, 0, 0, 8, 100), Theme(k).tone); Sign(At(plate, 30, 28, IconM, IconM), Names[(int)k.Class], White); Word(At(plate, 90, 0, nw - 100, 100), k.hero, TextHead, White, thick: true); MenuSign(At(plate, nw - 64, 28, IconM, IconM), "cards", Pale); OnTap(Flat(At(plate, 0, (100 - Finger) / 2, nw, Finger), Clear), () => ShowCard(k.hero, k.art)); }

        // What is read now and then: the shop under the rail, the two others under the panel.
        float low = foot + (MainH - Low) / 2;
        Press(root, EdgeL, low, Rail, Low, "recruitshop", Said("recruit.shop"), Kind_.White, () => Go("shop"), size: TextBody);
        Press(root, panelX, low, 300, Low, "recruitchances", Said("recruit.chances"), Kind_.White, () => NoteOver("chances"), size: TextBody);
        Press(root, panelX + 324, low, 300, Low, "recruitpast", Said("recruit.past"), Kind_.White, () => NoteOver("past"), size: TextBody);
        // The hero one looks for, with her skills, before a ticket is spent; the way back comes here again.
        Press(root, panelX + 648, low, 300, Low, "recruithero", Said("recruit.hero"), Kind_.White, () => { came["hero"] = "recruit"; built = default; Turn(wish); }, size: TextBody);

        // One, or ten, at the lower right. What it costs stands over the button.
        bool free = Progress.FreeDraw, one_ = free || Progress.Tickets >= Amounts.DrawCost(1), ten = Progress.Tickets >= Amounts.DrawCost(Amounts.DrawsMost);
        float second = right - MainW, first = second - MainW - 28; Cost(first, free ? 0 : Amounts.DrawCost(1), one_); Cost(second, Amounts.DrawCost(Amounts.DrawsMost), ten);
        if (free || !ten) Orange(root, first, foot, true, "recruitdraw", Said(free ? "recruit.free" : "recruit.one"), () => Draw_(1), can: one_); else Press(root, first, foot, MainW, MainH, "recruitdraw", Said("recruit.one"), Kind_.White, () => Draw_(1), one_, TextHead);
        Orange(root, second, foot, true, "recruitten", Said("recruit.ten", Amounts.DrawsMost), () => Draw_(Amounts.DrawsMost), can: ten);
        if (!one_) { float nx = panelX + panelW + 30; Press(root, nx, foot - 176, 300, 80, "recruitget", Said("missions"), Kind_.White, () => Go("missions"), size: TextBody); Word(At(root, nx, foot - 270, 620, 80), Said("recruit.none"), TextNote, White, TextAnchor.MiddleLeft, true); }

        if (pulled != null) DrawScene(root); else if (recruitNote == "chances") ChancesNote(root); else if (recruitNote == "past") PastNote(root);

        void Cost(float at, int tickets, bool can) { if (tickets == 0) return; string n = Amount(tickets); float w = 44 + 12 + Wide(n, 34); Flat(At(root, at + (MainW - w) / 2 - 20, foot - 66, w + 40, 56), A(Night, .7f)).Capsule(28); Worth(root, at + (MainW - w) / 2, foot - 60, IconM, Reward.Of.Tickets); Word(At(root, at + (MainW - w) / 2 + 56, foot - 62, 120, 48), n, TextBody, can ? White : Dim, thick: true, dark: false); }
    }
    void NoteOver(string which) { recruitNote = which; Open("recruit"); }
    /// <summary>The back key: first the draw or the note over the page goes. False: there is none.</summary>
    bool RecruitUp() { if (pulled == null && recruitNote == "") return false; pulled = null; recruitNote = ""; Open("recruit"); return true; }

    void Draw_(int count) { bool free = count == 1 && Progress.FreeDraw; var got = Progress.Recruit(count, free); if (got == null) return; pulled = got; Open("recruit"); }

    // ---------------------------------------------------------------- notes over the page

    /// <summary>A quiet dark note with a list that can be pushed. A tap beside it closes it.</summary>
    RectTransform Listed(RectTransform root, string title, float whole)
    {
        var over = Whole(root, "Note"); var back = Flat(over, A(Night, .72f)); OnTap(back, () => NoteOver("")); places["recruitclose"] = over; const float W = 1240, H = 1130, Top = 120; var all = Box(over, Mid, 0, 0, W, H); Flat(At(all, 0, 0, W, H), new Color(.075f, .07f, .105f, 1)).Round(CornerL).raycastTarget = true; Grow(all, Mid); BackOn(over, "recruitnote", "", () => NoteOver(""));
        Word(At(all, 50, 34, W - 100, 60), title, TextRow, White, thick: true, dark: false); var view = At(all, 50, Top, W - 100, H - Top - 30); Flat(view, Clear).raycastTarget = true; places["recruitlist"] = view; view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 24); var list = At(view, 0, 0, W - 100, Mathf.Max(whole, H - Top - 30));
        if (whole > H - Top - 30) { var push = view.gameObject.AddComponent<ScrollRect>(); push.content = list; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; } return list;
    }

    /// <summary>Everything a draw can give with its exact chance, as the rules have it now.</summary>
    void ChancesNote(RectTransform root)
    {
        var all = Progress.Chances; const float Row = 74, Head_ = 84; float y = 0; var list = Listed(root, Said("recruit.chances"), 3 * (Head_ + 14) + all.Count * Row + 80); float W = list.sizeDelta.x;
        for (int rank = 3; rank >= 1; rank--)
        {
            float sum = 0; foreach (var c in all) if (c.rank == rank) sum += c.share; if (sum <= 0) continue; Ranks(list, 0, y + 30, rank); Word(At(list, 100, y, 600, Head_), Said("rank." + rank), TextBody, RankTone(rank), thick: true, dark: false); Word(At(list, W - 300, y, 300, Head_), Percent(sum), TextBody, RankTone(rank), TextAnchor.MiddleRight, true, false); y += Head_; Flat(At(list, 0, y, W, 1.5f), A(White, .18f));
            foreach (var c in all) if (c.rank == rank) { Told_(list, 100, y, Row, c.hero, c.shards, c.gives); Word(At(list, W - 300, y, 300, Row), Percent(c.share), TextNote, Dim, TextAnchor.MiddleRight, dark: false); y += Row; } y += 14;
        }
        Word(At(list, 0, y, W, 70), Said("recruit.promise", Amounts.SureAfter), TextNote, Pale, dark: false, wrap: true);
    }
    static string Percent(float share) => (share * 100).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "%";

    /// <summary>The last draws, the newest first.</summary>
    void PastNote(RectTransform root)
    {
        var all = Progress.Drawings; const float Row = 74; var list = Listed(root, Said("recruit.past"), all.Count * Row); float W = list.sizeDelta.x; if (all.Count == 0) { Word(At(list, 0, 0, W, list.sizeDelta.y), Said("recruit.past.none"), TextNote, Dim, TextAnchor.MiddleCenter, dark: false); return; }
        for (int i = 0; i < all.Count; i++) { var d = all[i]; float y = i * Row; Ranks(list, 0, y + 26, d.rank); Told_(list, 100, y, Row, d.hero, d.shards, d.gives); Word(At(list, W - 420, y, 420, Row), d.at.ToString("d MMM  HH:mm", System.Globalization.CultureInfo.InvariantCulture), TextNote, Dim, TextAnchor.MiddleRight, dark: false); Flat(At(list, 0, y + Row - 1, W, 1.5f), A(White, .10f)); }
    }
    /// <summary>One result in a row: whom or what, and how much.</summary>
    void Told_(RectTransform on, float x, float y, float high, Job? hero, int shards, Reward? gives)
    {
        string word; if (hero is { } who) { var k = Kit.Of(who); Draw(At(on, x, y + (high - 54) / 2, 54, 54), Head(k), Color.white).Capsule(27); word = shards > 0 ? Said("item.shards", k.hero) + "  +" + shards : k.hero; } else { var g = gives.Value; Worth(on, x + 4, y + (high - IconM) / 2, IconM, g.what); word = Said(WorthKeys[(int)g.what]) + "  +" + Amount(g.amount); }
        Word(At(on, x + 74, y, 640, high), word, TextNote, White, dark: false);
    }
    /// <summary>One to three small diamonds, so that a rank is read without telling colours apart.</summary>
    void Ranks(RectTransform on, float x, float y, int rank, float s = 22) { for (int i = 0; i < rank; i++) Flat(At(on, x + i * s * 1.25f, y, s, s), RankTone(rank)).Cut(s / 2); }

    // ---------------------------------------------------------------- the draw

    // A light in the quiet: it floats, it gathers in the colour of the best result, it opens and the card stands in it. Ten small cards are turned one after the other then. "Skip" leads to the end at once.
    enum Beat_ { None, Floats, Gathers, Opens, Turns, Done }
    /// <summary>One card of the draw. shut: its back.</summary>
    class Won { public Drawn it; public RectTransform at; public CanvasGroup seen; public GameObject shut, face; public float turn = -1; }
    Omen omen; Beat_ drawBeat; float drawSince; bool breathed; readonly List<Won> wons = new(); CanvasGroup drawWords; RectTransform drawSkip; int best_, turned_;
    const float Floating = .7f, TurnTime = .26f, NextCard = .15f, GreatStops = .75f;          // seconds: the light floats; one card turns; from one card to the next; and after a great one

    void DrawScene(RectTransform root)
    {
        var over = Whole(root, "Drawn"); Flat(over, new Color(.02f, .022f, .04f)).raycastTarget = true; var back = Behind_(over, "recruit", new Color(.20f, .22f, .30f), Resources.Load<Texture>("Places/draw") ? "Places/draw" : Court); Alive.Make(back, 0, new Vector2(14, 0), 30, 1.02f); Air(over, new Color(.75f, .82f, 1, .4f), 22, true);
        var all = Box(over, Mid, 0, 0, PageW, PageH); all.localScale = Vector3.one * Fitting; bool single = pulled.Count == 1; best_ = 0; foreach (var d in pulled) best_ = Mathf.Max(best_, d.rank); wons.Clear(); turned_ = 0; breathed = false;
        const float W = 430, H = W * 7 / 5, SmallW_ = 236, SmallH_ = SmallW_ * 7 / 5, Gap = 26; const int Across = 5; int rows = (pulled.Count + Across - 1) / Across; var area = single ? new Vector2(W, H) : new Vector2(Across * SmallW_ + (Across - 1) * Gap, rows * SmallH_ + (rows - 1) * Gap); float mid = 540;
        float side = Mathf.Max(area.y * 1.7f, area.x * (single ? 1.7f : 1.35f)); var light = Box(all, Corner, PageW / 2, -mid, side, side); light.gameObject.AddComponent<CanvasRenderer>(); omen = light.gameObject.AddComponent<Omen>(); omen.card = area;
        for (int i = 0; i < pulled.Count; i++)
        {
            float w = single ? W : SmallW_, h = single ? H : SmallH_, x = single ? PageW / 2 : PageW / 2 - area.x / 2 + w / 2 + i % Across * (w + Gap), y = single ? mid : mid - area.y / 2 + h / 2 + i / Across * (h + Gap);
            var r = Box(all, Corner, x, -y, w, h); var won = new Won { it = pulled[i], at = r, seen = r.gameObject.AddComponent<CanvasGroup>() }; won.seen.alpha = 0; var face = At(r, 0, 0, w, h); won.face = face.gameObject; Face_One(face, w, h, pulled[i], single); wons.Add(won);
            if (!single) { var shut = At(r, 0, 0, w, h); Flat(shut, new Color(.13f, .14f, .21f)).Round(CornerM).Foot(new Color(.07f, .075f, .12f)); Flat(At(shut, w / 2 - 34, h / 2 - 34, 68, 68), new Color(.75f, .82f, 1, .5f)).Cut(34); won.shut = shut.gameObject; face.gameObject.SetActive(false); }
        }
        // What was won in words, and the ways on; they come when everything is seen.
        var words = At(all, 0, 0, PageW, PageH); drawWords = words.gameObject.AddComponent<CanvasGroup>(); drawWords.alpha = 0; drawWords.blocksRaycasts = false; if (single) { var (first, second) = Named_(pulled[0]); Word(At(words, 0, mid + H / 2 + 24, PageW, 70), first, TextHead, White, TextAnchor.MiddleCenter, true); Word(At(words, 0, mid + H / 2 + 98, PageW, 48), second, TextBody, RankTone(pulled[0].rank), TextAnchor.MiddleCenter, true); }
        int count = pulled.Count; bool more = Progress.Tickets >= Amounts.DrawCost(count); const float foot = PageH - MainH - 60; float at = more ? PageW / 2 - MainW - 20 : PageW / 2 - MainW / 2;
        Press(words, at, foot, MainW, MainH, "recruitdone", Said("done"), Kind_.White, () => { pulled = null; Open("recruit"); }); if (more) { string n = Amount(Amounts.DrawCost(count)); Orange(words, PageW / 2 + 20, foot, true, "recruitagain", Said(count == 1 ? "recruit.one" : "recruit.ten", count), () => Draw_(count)); Worth(words, PageW / 2 + 20 + MainW + 24, foot + 38, IconM, Reward.Of.Tickets); Word(At(words, PageW / 2 + 20 + MainW + 80, foot + 36, 120, 48), n, TextBody, White, thick: true); }
        string skip = Said("recruit.skip"); float wide = Mathf.Max(Finger, Wide(skip, 32) + 80); drawSkip = Box(over, Vector2.one, -EdgeR, 0, wide, Finger, Vector2.one); places["recruitskip"] = drawSkip; Word(At(drawSkip, 0, 0, wide, Finger), skip, TextBody, Pale, TextAnchor.MiddleCenter, true); OnTap(Flat(At(drawSkip, 0, 0, wide, Finger), Clear), DrawOver);
        omen.Wait(); drawBeat = Beat_.Floats; drawSince = 0; Sound.Play(Cue.DrawWait);
    }

    /// <summary>Name and gain of one result.</summary>
    (string, string) Named_(Drawn d) => d.hero is { } who ? (Kit.Of(who).hero, d.fresh ? Said("recruit.new") : Said("recruit.shards", d.shards)) : (Said(WorthKeys[(int)d.gives.Value.what]), "+" + Amount(d.gives.Value.amount));

    /// <summary>The face of a drawn card: the drawing of the hero, or the goods on the colour of their rank.</summary>
    void Face_One(RectTransform r, float w, float h, Drawn d, bool large)
    {
        var tone = RankTone(d.rank); var deep = new Color(.045f, .045f, .075f); float round = large ? 30 : 22, s = large ? 30 : 20; Flat(At(r, 0, 0, w, h), A(tone, .75f)).Round(round).Soft(large ? 60 : 30);
        if (d.hero is { } who)
        {
            var k = Kit.Of(who); Flat(At(r, 0, 0, w, h), deep).Round(round); if (large) Late("recruit", Draw(At(r, 0, 0, w, h), null, new Rect(0, 0, 1, 1), Color.white).Round(round), k, "portrait", () => OldFace(0, w / h)); else Draw(At(r, 0, 0, w, h), Portrait(k, 0, w / h, .72f), Color.white).Round(round);
            if (!large) { Flat(At(r, 0, h - 140, w, 140), A(deep, 0)).Foot(A(deep, .94f)).Ramp(0, .7f).Round(round).free = true; Word(At(r, 8, h - 84, w - 16, 40), k.hero, Into(k.hero, TextNote, (w - 20)), White, TextAnchor.MiddleCenter, true); Word(At(r, 8, h - 46, w - 16, 34), d.fresh ? Said("recruit.new") : "+" + d.shards, TextNote, Color.Lerp(tone, White, .5f), TextAnchor.MiddleCenter, true); }
        }
        else
        {
            var g = d.gives.Value; Flat(At(r, 0, 0, w, h), Color.Lerp(deep, tone, .38f)).Round(round).Foot(deep); float p = w * .5f; Flat(At(r, (w - p) / 2, h * .40f - p / 2, p, p), A(White, .22f)).Capsule(p / 2).Soft(p * .4f); if (Resources.Load<Texture>("Items/" + Worths[(int)g.what]) is { } painted) Draw(At(r, (w - p * 1.3f) / 2, h * .40f - p * .65f, p * 1.3f, p * 1.3f), painted, new Rect(0, 0, 1, 1), Color.white); else Worth(r, (w - p) / 2, h * .40f - p / 2, p, g.what);
            if (!large) Word(At(r, 0, h - 90, w, 50), "+" + Amount(g.amount), TextBody, White, TextAnchor.MiddleCenter, true);
        }
        float x = (w - ((d.rank - 1) * s * 1.25f + s)) / 2; Ranks(r, x, large ? h - 58 : 16, d.rank, s);
    }

    /// <summary>Once a picture, while a draw is shown.</summary>
    void DrawMoves()
    {
        if (drawBeat == Beat_.None || !omen) return; float dt = Tick; drawSince += dt;
        switch (drawBeat)
        {
            case Beat_.Floats: if (drawSince > Floating) { omen.Gather(best_); Sound.Hush(Cue.DrawWait); Sound.Play(Cue.DrawGather); drawBeat = Beat_.Gathers; drawSince = 0; } break;
            case Beat_.Gathers:
                if (best_ == 3 && !breathed && drawSince >= Omen.GatherTime) { breathed = true; Sound.Breath(Omen.Breath); }
                if (omen.Ready) { omen.Open(); Sound.Play(best_ == 3 ? Cue.DrawGreat : best_ == 2 ? Cue.DrawRare : Cue.DrawCommon); drawBeat = Beat_.Opens; drawSince = 0; } break;
            case Beat_.Opens:
                foreach (var w in wons) { w.seen.alpha = omen.Card; w.at.localScale = Vector3.one * Mathf.Lerp(.86f, 1, omen.Card); }
                if (drawSince >= Omen.OpenTime) { drawBeat = Beat_.Turns; drawSince = wons.Count > 1 ? 0 : 1; if (wons.Count == 1) turned_ = 1; else omen.Clear(); } break;
            case Beat_.Turns:
                if (turned_ < wons.Count && drawSince >= (turned_ > 0 && wons[turned_ - 1].it.rank == 3 ? GreatStops : NextCard)) { var w = wons[turned_++]; w.turn = 0; drawSince = 0; Sound.Play(Cue.DrawCard); if (w.it.rank == 3) Sound.Play(Cue.DrawRare); }
                bool all = true; foreach (var w in wons) if (w.turn >= 0 && w.turn < 1) { all = false; w.turn = Mathf.Min(1, w.turn + dt / TurnTime); Turned(w); }
                if (all && turned_ >= wons.Count && drawSince > .2f) DrawOver(); break;
            case Beat_.Done: if (drawWords.alpha < 1) drawWords.alpha = Mathf.MoveTowards(drawWords.alpha, 1, dt * 4); else drawBeat = Beat_.None; break;
        }
    }
    /// <summary>A card turns around its middle: narrow in the middle of the way, there the back becomes the face; a great one comes a little nearer.</summary>
    static void Turned(Won w) { float t = Mathf.SmoothStep(0, 1, w.turn), near = 1 + (w.it.rank == 3 ? .12f : .04f) * Mathf.Sin(t * Mathf.PI); if (w.shut && t >= .5f && w.shut.activeSelf) { w.shut.SetActive(false); w.face.SetActive(true); } w.at.localScale = new Vector3(Mathf.Max(.02f, Mathf.Abs(1 - 2 * t)) * near, near, 1); }

    /// <summary>Everything is seen now: at the end of the scene, or at once with "Skip".</summary>
    void DrawOver()
    {
        if (drawBeat is Beat_.None or Beat_.Done) return; Sound.Hush(Cue.DrawWait); Sound.Hush(Cue.DrawGather); bool early = drawBeat != Beat_.Turns || turned_ < wons.Count; if (early) omen.Clear(true);
        foreach (var w in wons) { w.seen.alpha = 1; w.turn = 1; w.at.localScale = Vector3.one; if (w.shut) w.shut.SetActive(false); w.face.SetActive(true); } drawSkip.gameObject.SetActive(false); drawWords.blocksRaycasts = true; drawBeat = Beat_.Done; drawSince = 0;
    }
    void EndDraw() { if (drawBeat != Beat_.None) { Sound.Hush(Cue.DrawWait); Sound.Hush(Cue.DrawGather); } drawBeat = Beat_.None; omen = null; wons.Clear(); }
    /// <summary>Only for checks: the scene of a draw still runs, how many cards it has, and whether every one shows its face.</summary>
    public static (bool runs, int cards, bool open) DrawState => (one.drawBeat != Beat_.None, one.wons.Count, one.wons.TrueForAll(w => w.face.activeSelf && w.seen.alpha >= 1));
}
