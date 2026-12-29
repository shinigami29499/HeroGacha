using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Recruiting (Design/RECRUIT.md; owner, 29 December 2026: "Improve gâcha system, interface"): the page of the hero one looks for, the draw as a scene of its own, the chances and the last draws. What a draw gives and what it costs is decided and saved by Progress before anything of it is shown, so whoever closes the game in the middle loses nothing.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the page

    List<Drawn> pulled;          // what the last draw gave, while it is shown
    string recruitNote = "";                       // the note that lies over the page: "chances", "past" or none
    /// <summary>The colour of a rank, 1 common, 2 rare, 3 great: the same as the light of the draw has.</summary>
    static Color RankTone(int rank) => RareTones[Mathf.Clamp(rank, 1, 3) - 1];

    /// <summary>The hero one looks for stands large at the left on the ground of her own colour. At the right, without boxes: her name, the faces to choose another one, how far the guaranteed result is, three quiet ways on, and the two draws.</summary>
    void RecruitPage()
    {
        if (screens.TryGetValue("recruit", out var old)) { screens.Remove("recruit"); Forget("recruit", ref old); } EndDraw();
        var wish = Progress.Wish; var k = Kit.Of(wish); var root = Whole(pages, "Recruit"); screens["recruit"] = root; Dusk(root, k.hero);
        float wide = ((RectTransform)pages).rect.width, unit = PageH / Screen.height, left = Mathf.Max(0, Screen.safeArea.xMin * unit), edge = Mathf.Max(60, (Screen.width - Screen.safeArea.xMax) * unit + 16), right = wide - edge - SideW;
        Staged(root, "recruit", k, left * Size + Mathf.Min(660, (right - 170 - left) * Size / 2));
        TopBack(root, "recruitback", Said("recruit"), () => Open(Back_("recruit")), true);
        var way = At(root, wide - edge - Finger + 30, 0, Finger, Finger); places["recruithome"] = way; MenuSign(At(way, (Finger - 52) / 2, 34, 52, 52), "home", White); OnTap(Flat(At(way, 0, 0, Finger, Finger), Clear), ToHome);
        string has = Amount(Progress.Tickets); float room = Wide(has, 36); Worth(root, wide - edge - Finger - room - 50, 36, 46, Reward.Of.Tickets); Owning(Word(At(root, wide - edge - Finger - room + 6, 26, room + 10, 66), has, 36, White, TextAnchor.MiddleLeft, true), Reward.Of.Tickets);

        var p = At(root, right, 176, SideW, 1130); Slide(p, 50); var e = Element(k);
        Word(At(p, 0, 0, SideW, 40), Said("recruit.title"), 28, Pale, dark: false); Word(At(p, 0, 40, SideW, 84), k.hero, (int)Mathf.Min(68, 68 * SideW / Wide(k.hero, 68)), White, thick: true); TitleOf(p, k.hero, 2, 128, SideW, 28, TextAnchor.MiddleLeft);
        Word(At(p, 0, 184, SideW, 80), Said("recruit.wish", k.hero, Amounts.WishPart), 27, Pale, TextAnchor.UpperLeft, dark: false, wrap: true);
        float x = 0; foreach (var job in Amounts.Built)
        {
            var who = job; bool on = who == wish; var r = At(p, x, 270, Finger, Finger); places["wish" + who] = r; x += Mathf.Min(Finger + 6, (SideW - Finger) / Mathf.Max(1, Amounts.Built.Length - 1)); const float d = 112;
            if (on) Flat(At(r, 20, (Finger - d) / 2 - 6, d + 12, d + 12), Fire).Capsule(d / 2 + 6); Draw(At(r, 26, (Finger - d) / 2, d, d), Head(Kit.Of(who)), on ? Color.white : new Color(.62f, .62f, .68f)).Capsule(d / 2); OnTap(Flat(At(r, 0, 0, Finger, Finger), Clear), () => { if (Progress.Wish == who) return; Progress.Wish = who; Open("recruit"); });
        }

        // How far it is to the guaranteed result: a thin line that fills.
        int still = Progress.UntilSure; Word(At(p, 0, 476, SideW, 44), Said(still == 1 ? "recruit.sure.next" : "recruit.sure", still), 28, still <= 5 ? Gold : White, thick: true, dark: false);
        Flat(At(p, 0, 532, SideW, 6), A(White, .18f)).Capsule(3); float gone = (Amounts.SureAfter - still) / (float)(Amounts.SureAfter - 1); if (gone > 0) Flat(At(p, 0, 532, Mathf.Max(6, SideW * gone), 6), Gold).Capsule(3); Flat(At(p, SideW - 11, 524, 22, 22), Gold).Cut(11);

        // What is read now and then.
        x = -20; foreach (var (key, sign, act) in new (string, string, Action)[] { ("chances", "star", () => NoteOver("chances")), ("past", "news", () => NoteOver("past")), ("shop", "shop", () => Go("shop")) })
        {
            string word = Said("recruit." + key); float w = Wide(word, 30) + 104; var r = At(p, x, 566, w, Finger); places["recruit" + key] = r; x += w + 24; MenuSign(At(r, 20, (Finger - 42) / 2, 42, 42), sign, Pale); Word(At(r, 74, 0, w - 74, Finger), word, 30, White, thick: true, dark: false); OnTap(Flat(At(r, 0, 0, w, Finger), Clear), act);
        }

        // One, or ten. What it costs stands over the button.
        bool free = Progress.FreeDraw, one_ = free || Progress.Tickets >= Amounts.DrawCost(1), ten = Progress.Tickets >= Amounts.DrawCost(Amounts.DrawsMost); const float y = 850;
        float second = SideW - MainW; Cost(0, free ? 0 : Amounts.DrawCost(1), one_); Cost(second, Amounts.DrawCost(Amounts.DrawsMost), ten);
        if (free || !ten) Orange(p, 0, y, true, "recruitdraw", Said(free ? "recruit.free" : "recruit.one"), () => Draw_(1), can: one_); else Press(p, 0, y, MainW, MainH, "recruitdraw", Said("recruit.one"), Kind_.White, () => Draw_(1), one_, 48);
        Orange(p, second, y, true, "recruitten", Said("recruit.ten", Amounts.DrawsMost), () => Draw_(Amounts.DrawsMost), can: ten);
        if (!one_) Press(p, 0, y + MainH + 24, 330, 80, "recruitget", Said("missions"), Kind_.White, () => Go("missions"), size: 31);
        if (!one_) Word(At(p, 360, y + MainH + 24, SideW - 360, 80), Said("recruit.none"), 27, Pale, dark: false);

        if (pulled != null) DrawScene(root); else if (recruitNote == "chances") ChancesNote(root); else if (recruitNote == "past") PastNote(root);

        void Cost(float at, int tickets, bool can) { if (tickets == 0) return; string n = Amount(tickets); float w = 44 + 12 + Wide(n, 34); Worth(p, at + (MainW - w) / 2, y - 62, 44, Reward.Of.Tickets); Word(At(p, at + (MainW - w) / 2 + 56, y - 64, 120, 48), n, 34, can ? White : Dim, thick: true, dark: false); }
    }
    void NoteOver(string which) { recruitNote = which; Open("recruit"); }
    /// <summary>The back key: first the draw or the note over the page goes. False: there is none.</summary>
    bool RecruitUp() { if (pulled == null && recruitNote == "") return false; pulled = null; recruitNote = ""; Open("recruit"); return true; }

    void Draw_(int count) { bool free = count == 1 && Progress.FreeDraw; var got = Progress.Recruit(count, free); if (got == null) return; pulled = got; Open("recruit"); }

    // ---------------------------------------------------------------- notes over the page

    /// <summary>A quiet dark note with a list that can be pushed. A tap beside it closes it.</summary>
    RectTransform Listed(RectTransform root, string title, float whole)
    {
        var over = Whole(root, "Note"); var back = Flat(over, A(Night, .72f)); OnTap(back, () => NoteOver("")); places["recruitclose"] = over; const float W = 1240, H = 1130, Top = 120; var all = Box(over, Mid, 0, 0, W, H); Flat(At(all, 0, 0, W, H), new Color(.075f, .07f, .105f, .98f)).Round(30).raycastTarget = true; Grow(all, Mid);
        Word(At(all, 50, 34, W - 100, 60), title, 38, White, thick: true, dark: false); var view = At(all, 50, Top, W - 100, H - Top - 30); Flat(view, Clear).raycastTarget = true; places["recruitlist"] = view; view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 24); var list = At(view, 0, 0, W - 100, Mathf.Max(whole, H - Top - 30));
        if (whole > H - Top - 30) { var push = view.gameObject.AddComponent<ScrollRect>(); push.content = list; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; } return list;
    }

    /// <summary>Everything a draw can give with its exact chance, as the rules have it now.</summary>
    void ChancesNote(RectTransform root)
    {
        var all = Progress.Chances; const float Row = 74, Head_ = 84; float y = 0; var list = Listed(root, Said("recruit.chances"), 3 * (Head_ + 14) + all.Count * Row + 80); float W = list.sizeDelta.x;
        for (int rank = 3; rank >= 1; rank--)
        {
            float sum = 0; foreach (var c in all) if (c.rank == rank) sum += c.share; if (sum <= 0) continue; Ranks(list, 0, y + 30, rank); Word(At(list, 100, y, 600, Head_), Said("rank." + rank), 32, RankTone(rank), thick: true, dark: false); Word(At(list, W - 300, y, 300, Head_), Percent(sum), 32, RankTone(rank), TextAnchor.MiddleRight, true, false); y += Head_; Flat(At(list, 0, y, W, 1.5f), A(White, .18f));
            foreach (var c in all) if (c.rank == rank) { Told_(list, 100, y, Row, c.hero, c.shards, c.gives); Word(At(list, W - 300, y, 300, Row), Percent(c.share), 27, Dim, TextAnchor.MiddleRight, dark: false); y += Row; } y += 14;
        }
        Word(At(list, 0, y, W, 70), Said("recruit.promise", Amounts.SureAfter), 26, Pale, dark: false, wrap: true);
    }
    static string Percent(float share) => (share * 100).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "%";

    /// <summary>The last draws, the newest first.</summary>
    void PastNote(RectTransform root)
    {
        var all = Progress.Drawings; const float Row = 74; var list = Listed(root, Said("recruit.past"), all.Count * Row); float W = list.sizeDelta.x; if (all.Count == 0) { Word(At(list, 0, 0, W, list.sizeDelta.y), Said("recruit.past.none"), 30, Dim, TextAnchor.MiddleCenter, dark: false); return; }
        for (int i = 0; i < all.Count; i++) { var d = all[i]; float y = i * Row; Ranks(list, 0, y + 26, d.rank); Told_(list, 100, y, Row, d.hero, d.shards, d.gives); Word(At(list, W - 420, y, 420, Row), d.at.ToString("d MMM  HH:mm", System.Globalization.CultureInfo.InvariantCulture), 25, Dim, TextAnchor.MiddleRight, dark: false); Flat(At(list, 0, y + Row - 1, W, 1.5f), A(White, .10f)); }
    }
    /// <summary>One result in a row: whom or what, and how much.</summary>
    void Told_(RectTransform on, float x, float y, float high, Job? hero, int shards, Reward? gives)
    {
        string word; if (hero is { } who) { var k = Kit.Of(who); Draw(At(on, x, y + (high - 54) / 2, 54, 54), Head(k), Color.white).Capsule(27); word = shards > 0 ? Said("item.shards", k.hero) + "  +" + shards : k.hero; } else { var g = gives.Value; Worth(on, x + 4, y + (high - 46) / 2, 46, g.what); word = Said(WorthKeys[(int)g.what]) + "  +" + Amount(g.amount); }
        Word(At(on, x + 74, y, 640, high), word, 28, White, dark: false);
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
        var over = Whole(root, "Drawn"); Flat(over, new Color(.02f, .022f, .04f)).raycastTarget = true; var back = Behind_(over, "recruit", new Color(.20f, .22f, .30f), Resources.Load<Texture>("Places/draw") ? "Places/draw" : Court); Alive.Make(back, .015f, new Vector2(14, 0), 30, 1.02f); Air(over, new Color(.75f, .82f, 1, .4f), 22, true);
        var all = Box(over, Mid, 0, 0, PageW, PageH); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / PageW); bool single = pulled.Count == 1; best_ = 0; foreach (var d in pulled) best_ = Mathf.Max(best_, d.rank); wons.Clear(); turned_ = 0; breathed = false;
        const float W = 430, H = W * 7 / 5, SmallW_ = 236, SmallH_ = SmallW_ * 7 / 5, Gap = 26; const int Across = 5; int rows = (pulled.Count + Across - 1) / Across; var area = single ? new Vector2(W, H) : new Vector2(Across * SmallW_ + (Across - 1) * Gap, rows * SmallH_ + (rows - 1) * Gap); float mid = 540;
        float side = Mathf.Max(area.y * 1.7f, area.x * (single ? 1.7f : 1.35f)); var light = Box(all, Corner, PageW / 2, -mid, side, side); light.gameObject.AddComponent<CanvasRenderer>(); omen = light.gameObject.AddComponent<Omen>(); omen.card = area;
        for (int i = 0; i < pulled.Count; i++)
        {
            float w = single ? W : SmallW_, h = single ? H : SmallH_, x = single ? PageW / 2 : PageW / 2 - area.x / 2 + w / 2 + i % Across * (w + Gap), y = single ? mid : mid - area.y / 2 + h / 2 + i / Across * (h + Gap);
            var r = Box(all, Corner, x, -y, w, h); var won = new Won { it = pulled[i], at = r, seen = r.gameObject.AddComponent<CanvasGroup>() }; won.seen.alpha = 0; var face = At(r, 0, 0, w, h); won.face = face.gameObject; Face_One(face, w, h, pulled[i], single); wons.Add(won);
            if (!single) { var shut = At(r, 0, 0, w, h); Flat(shut, new Color(.13f, .14f, .21f)).Round(22).Foot(new Color(.07f, .075f, .12f)); Flat(At(shut, w / 2 - 34, h / 2 - 34, 68, 68), new Color(.75f, .82f, 1, .5f)).Cut(34); won.shut = shut.gameObject; face.gameObject.SetActive(false); }
        }
        // What was won in words, and the ways on; they come when everything is seen.
        var words = At(all, 0, 0, PageW, PageH); drawWords = words.gameObject.AddComponent<CanvasGroup>(); drawWords.alpha = 0; drawWords.blocksRaycasts = false; if (single) { var (first, second) = Named_(pulled[0]); Word(At(words, 0, mid + H / 2 + 24, PageW, 70), first, 50, White, TextAnchor.MiddleCenter, true); Word(At(words, 0, mid + H / 2 + 98, PageW, 48), second, 32, RankTone(pulled[0].rank), TextAnchor.MiddleCenter, true); }
        int count = pulled.Count; bool more = Progress.Tickets >= Amounts.DrawCost(count); const float foot = PageH - MainH - 60; float at = more ? PageW / 2 - MainW - 20 : PageW / 2 - MainW / 2;
        Press(words, at, foot, MainW, MainH, "recruitdone", Said("done"), Kind_.White, () => { pulled = null; Open("recruit"); }); if (more) { string n = Amount(Amounts.DrawCost(count)); Orange(words, PageW / 2 + 20, foot, true, "recruitagain", Said(count == 1 ? "recruit.one" : "recruit.ten", count), () => Draw_(count)); Worth(words, PageW / 2 + 20 + MainW + 24, foot + 38, 44, Reward.Of.Tickets); Word(At(words, PageW / 2 + 20 + MainW + 80, foot + 36, 120, 48), n, 34, White, thick: true); }
        string skip = Said("recruit.skip"); float wide = Mathf.Max(Finger, Wide(skip, 32) + 80); drawSkip = Box(over, Vector2.one, -Mathf.Max(30, (Screen.width - Screen.safeArea.xMax) * PageH / Screen.height), 0, wide, Finger, Vector2.one); places["recruitskip"] = drawSkip; Word(At(drawSkip, 0, 0, wide, Finger), skip, 32, Pale, TextAnchor.MiddleCenter, true); OnTap(Flat(At(drawSkip, 0, 0, wide, Finger), Clear), DrawOver);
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
            if (!large) { Flat(At(r, 0, h - 140, w, 140), A(deep, 0)).Foot(A(deep, .94f)).Ramp(0, .7f).Round(round).free = true; Word(At(r, 8, h - 84, w - 16, 40), k.hero, (int)Mathf.Min(27, 27 * (w - 20) / Wide(k.hero, 27)), White, TextAnchor.MiddleCenter, true); Word(At(r, 8, h - 46, w - 16, 34), d.fresh ? Said("recruit.new") : "+" + d.shards, 25, Color.Lerp(tone, White, .5f), TextAnchor.MiddleCenter, true); }
        }
        else
        {
            var g = d.gives.Value; Flat(At(r, 0, 0, w, h), Color.Lerp(deep, tone, .38f)).Round(round).Foot(deep); float p = w * .5f; Flat(At(r, (w - p) / 2, h * .40f - p / 2, p, p), A(White, .22f)).Capsule(p / 2).Soft(p * .4f); if (Resources.Load<Texture>("Items/" + Worths[(int)g.what]) is { } painted) Draw(At(r, (w - p * 1.3f) / 2, h * .40f - p * .65f, p * 1.3f, p * 1.3f), painted, new Rect(0, 0, 1, 1), Color.white); else Worth(r, (w - p) / 2, h * .40f - p / 2, p, g.what);
            if (!large) Word(At(r, 0, h - 90, w, 50), "+" + Amount(g.amount), 32, White, TextAnchor.MiddleCenter, true);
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
