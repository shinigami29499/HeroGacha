using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The screen of the playground (Playground.cs has the mode and the list of the buttons): the fight stays in sight, the dummies are chosen from two lists that drop down at the top, and what is shown is in one board at the right.
/// At the head of the board the hero who is tried, as a card with the name: pressed, the list of all heroes drops over the board, the plain model with the moves every hero shares among them (owner, 1 January 2027).
/// A list with play buttons (owner, 28 December 2026: "detail list with play button like epic seven"; Design/UI.md, "The Playground as a list"): tabs, below them a row for each move with its sign or skill picture, its name, one line and the play button; the keys at the foot. A move plays wherever its row is tapped; a skill plays from its play button, the rest of its row opens its whole text.
/// The lines stand in Resources/playground.txt and are the UI writer's. Every button is at least Finger high and wide, a row of the list RowOf (HudSize.cs).</summary>
public partial class Hud
{
    const float PanelW = 4 * Finger + 24, Margin = 12, Across = PanelW - 2 * Margin, HeadY = 8, TabsY = HeadY + Finger, RowsY = TabsY + Finger, HeadH = 44, RowH = RowOf, PlayW = RowOf, LineW = PanelW - 250, SkillW = PanelW - Margin - PlayW - 150, Aside = 40;          // Aside: the panel stands this far from the right edge; PlayW: the column of the play button of a skill
    float panelH = PageH;          // as high as the skills of this hero need, the page at the most
    /// <summary>What the panel takes of the right side, in units, for the camera (FollowCam.cs).</summary>
    public const float Covered_ = PanelW + Aside + 10;
    RectTransform play; readonly List<Lamp> lamps = new();
    /// <summary>A button that follows the game: dark while it was tapped last or its switch is on, grey while it cannot be used (every action waits until the one before is over). live: 1 usable, 0 not, and the way between.</summary>
    class Lamp { public Slab plate, bar, picture, disc, sign; public Text word; public Color rest = Color.white, chosen = Ink, ink = Ink; public Func<bool> on, can, runs; public Func<string> says; public float live = 1; }          // disc, runs: the round play button of a row, orange while its move runs; sign: what stands on a tab
    static string playPicked, playTab, playNext;          // the move or skill tapped last, and the open tab: they stay as they are when the scene starts again; the skill the page of a hero asked for, played as soon as she is ready
    readonly List<(string tab, RectTransform view, ScrollRect push)> lists_ = new();

    /// <summary>Into the playground with this hero, or to another one. The scene is loaded anew; the page comes back by itself (Update).</summary>
    static void Try(Job job) { Fx.Paused = false; playPicked = playTab = playNext = null; Playground.Enter(job); }
    static void Plainly() { Fx.Paused = false; playPicked = playTab = playNext = null; Playground.EnterPlain(); }
    static void Quit() { Fx.Paused = false; Playground.Leave(); }

    void Yard()
    {
        Forget("play", ref play); lamps.Clear(); foreach (var gone in new List<string>(places.Keys)) if (gone.StartsWith("act:") || gone.StartsWith("tip:")) places.Remove(gone); play = Whole(pages, "Playground"); skillTip = null; tipped = null; drops.Clear(); catcher = null;
        ruler = Prose.Ruler(this.plain, heavy, pages.GetComponent<Canvas>().scaleFactor);
        var tried = Playground.Who; bool plain = Playground.Plain; var all = Playground.Actions(tried);
        dropped = ""; YardTop(all); YardBoard(all, Kit.Of(tried), plain); catcher = Whole(play, "Beside"); var beside = Flat(catcher, Clear); beside.raycastTarget = true; OnTap(beside, () => Drop(dropped)); catcher.gameObject.SetActive(false);
        catcher.SetAsLastSibling(); places["playpanel"].SetAsLastSibling(); foreach (var d in drops) if (d.list.parent == play) d.list.SetAsLastSibling();
        if ((playNext ?? playPicked) is { } last) PlayTab(last); Lamps();
    }

    // ---------------------------------------------------------------- the lists that drop down

    readonly List<(string name, RectTransform list, RectTransform under)> drops = new(); RectTransform catcher; string dropped = "";          // under: the button a list hangs from, null: the list has its own place

    /// <summary>A list that drops down is opened, the one that was open goes; the same again closes it.</summary>
    void Drop(string name)
    {
        Untip(); dropped = dropped == name ? "" : name; foreach (var d in drops) { d.list.gameObject.SetActive(d.name == dropped); if (d.under && d.name == dropped) { var page = (RectTransform)play; var at = page.InverseTransformPoint(d.under.TransformPoint(new Vector3(d.under.rect.xMin, d.under.rect.yMin))); d.list.anchoredPosition = new Vector2(at.x - page.rect.xMin, at.y - page.rect.yMax); } }
        if (catcher) catcher.gameObject.SetActive(dropped != "");
    }
    /// <summary>The way back closes what lies over the screen first: true if there was something.</summary>
    bool Shut() { if (tipped != null) { Untip(); return true; } if (dropped == "") return false; Drop(dropped); return true; }

    /// <summary>A sheet that drops down, over everything that was made before it; a finger beside it closes it.</summary>
    RectTransform Sheet_(string name, RectTransform on, float x, float y, float w, float h, RectTransform under = null)
    {
        var r = At(on, x, y, w, h); Flat(At(r, 0, 10, w, h), A(Shade, .4f)).Round(CornerL).Soft(30); var back = Flat(At(r, 0, 0, w, h), Paper).Round(CornerL); back.raycastTarget = true; drops.Add((name, r, under)); r.gameObject.SetActive(false); return r;
    }

    /// <summary>The way back and the two lists of the dummies: which of them stand there, and what they do.</summary>
    void YardTop(List<Playground.Act> all)
    {
        BackOn(play, "playback", "", Quit);
        var head = Box(play, Corner, EdgeL - 40, 20 - EdgeT, 1280, 2 * Finger, Corner);
        var dummies = all.FindAll(a => a.group == Playground.Group.Dummies); const float Which = 340, What = 340, Left_ = 218;
        Word(At(head, Left_ + 8, 6, 200, 28), "Dummies", TextNote, White, thick: true);
        Picker("playdummies", Left_, Which, dummies.FindAll(a => !Mood(a)), 2);
        Picker("playmood", Left_ + Which + Gap3, What, dummies.FindAll(Mood), 1);

        static bool Mood(Playground.Act a) => a.name is "Stand still" or "Fight back";
        // A button that says what is chosen; pressed, all the choices stand below it, a finger high each.
        void Picker(string name, float x, float w, List<Playground.Act> of, int columns)
        {
            var cell = At(head, x, 34, w, Finger); places[name] = cell; OnTap(Flat(cell, Clear), () => Drop(name));
            var r = At(cell, 0, (Finger - 88) / 2 - 20, w, 88); var plate = Flat(r, Color.white).Capsule(44); var word = Word(At(r, 20, 0, w - 40, 88), "", TextBody, Ink, TextAnchor.MiddleCenter, true, false);
            lamps.Add(new Lamp { plate = plate, word = word, on = () => dropped == name, says = () => of.Find(a => a.on())?.Label ?? "" });
            int rows = (of.Count + columns - 1) / columns; const float Pad = 10; var list = Sheet_(name, play, 0, 0, columns * w + 2 * Pad, rows * Finger + 2 * Pad, r);
            for (int i = 0; i < of.Count; i++)
            {
                var a = of[i]; var item = At(list, Pad + i % columns * w, Pad + i / columns * Finger, w, Finger); places["act:" + a.name] = item; OnTap(Flat(item, Clear), () => { a.run?.Invoke(); Drop(name); });
                var plate_ = Flat(At(item, 6, 10, w - 12, Finger - 20), Color.white).Round(CornerM); var word_ = Word(At(item, 6, 10, w - 12, Finger - 20), a.Label, Into(a.Label, TextBody, w - 44), Ink, TextAnchor.MiddleCenter, true, false);
                lamps.Add(new Lamp { plate = plate_, word = word_, on = a.on, can = a.can, chosen = Fire });
            }
        }
    }

    // ---------------------------------------------------------------- who is tried

    /// <summary>The drawing of a hero as a small card, cut to its shape.</summary>
    void Card_(RectTransform on, Job job, float x, float y, float w, float h)
    {
        var k = Kit.Of(job); var r = At(on, x, y, w, h); Flat(r, new Color(.045f, .02f, .035f)).Round(CornerM);
        Late("play", Draw(At(r, 0, 0, w, h), null, new Rect(0, 0, 1, 1), Color.white).Round(CornerM), k, "portrait", () => OldFace(0, w / h), false);
    }
    /// <summary>The same for the plain model: the sign of people on a dark card.</summary>
    void Plain_(RectTransform on, float x, float y, float w, float h) { var r = At(on, x, y, w, h); Flat(r, Ink).Round(CornerM); float s = Mathf.Min(w, h) * .6f; Sign(At(r, (w - s) / 2, (h - s) / 2, s, s), "heroes", White); }

    /// <summary>The head of the board: the card and the name of who is tried. Pressed, the list of all heroes drops over the board.</summary>
    void Chosen(RectTransform side, Kit k, bool plain)
    {
        var cell = At(side, Margin, HeadY, Across, Finger); places["playpick"] = cell; OnTap(Flat(cell, Clear), () => Drop("playwho"));
        Flat(At(cell, 0, 0, Across, Finger - 4), Color.white).Round(CornerM); const float CardH = Finger - 20, CardW = CardH * 5 / 7;
        if (plain) Plain_(cell, 8, 8, CardW, CardH); else Card_(cell, Playground.Who, 8, 8, CardW, CardH);
        float x = CardW + 30, room = Across - x - IconM - 44; string name = plain ? "Everyone" : k.hero, kind = plain ? "Shared moves" : k.Name;
        Word(At(cell, x, 28, room, 58), name, Into(name, TextHead, room), Ink, thick: true, dark: false); Word(At(cell, x, 90, room, 40), kind, Into(kind, TextNote, room), Lead, thick: true, dark: false);
        Sign(At(cell, Across - IconM - 26, (Finger - 4 - IconM) / 2, IconM, IconM), "heroes", Ink);
    }

    /// <summary>All heroes and the plain model as cards, over the board.</summary>
    void Who_(RectTransform side, bool plain)
    {
        var everybody = Everybody(); int count = everybody.Count + 1, columns = 4; const float Pad = 14; float w = (Across - 2 * Pad - (columns - 1) * Gap3) / columns, h = w * 7 / 5 + 48; int rows = (count + columns - 1) / columns;
        float whole = 2 * Pad + rows * (h + Gap3) - Gap3, high = Mathf.Min(whole, panelH - TabsY - 12); var list = Sheet_("playwho", side, Margin, TabsY, Across, high); places["playheroes"] = list;
        var on = list; if (whole > high) { var view = At(list, 0, 0, Across, high); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); on = At(view, 0, 0, Across, whole); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = on; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; }
        for (int i = 0; i < count; i++)
        {
            bool common = i == everybody.Count; var job = common ? default : everybody[i]; bool mine = common ? plain : !plain && job == Playground.Who;
            var cell = At(on, Pad + i % columns * (w + Gap3), Pad + i / columns * (h + Gap3), w, h); places[common ? "playcommon" : "play" + job] = cell;
            Flat(At(cell, -4, -4, w + 8, h + 8), mine ? Fire : A(Ink, .14f)).Round(CornerM);
            if (common) Plain_(cell, 0, 0, w, h - 48); else Card_(cell, job, 0, 0, w, h - 48);
            string name = common ? "Everyone" : Kit.Of(job).hero; Flat(At(cell, 0, h - 48, w, 48), Color.white); Word(At(cell, 4, h - 48, w - 8, 48), name, Into(name, TextNote, w - 8), Ink, TextAnchor.MiddleCenter, true, false);
            var tap = Flat(At(cell, 0, 0, w, h), Clear); OnTap(tap, () => { if (mine) Drop("playwho"); else if (common) Plainly(); else Try(job); }); tap.GetComponent<Tap>().late = true;
        }
    }

    // ---------------------------------------------------------------- the board

    /// <summary>The board at the right: who it is, the tabs, the list of the open tab, and the keys.</summary>
    void YardBoard(List<Playground.Act> all, Kit k, bool plain)
    {
        string board = plain ? "Everyone" : k.hero;
        var acts = all.FindAll(a => a.group != Playground.Group.Dummies); var tabs = new List<string>(); foreach (var a in acts) if (!tabs.Contains(a.tab)) tabs.Add(a.tab); if (!tabs.Contains(playTab)) playTab = tabs[0];
        // As high as the first tab needs, four rows at the least.
        float first = 0; string head = null; foreach (var a in acts) if (a.tab == tabs[0]) { if (a.head != head && (head = a.head) != null) first += HeadH; first += MoveHigh(a, k, board); }
        panelH = Mathf.Min(PageH, RowsY + Mathf.Max(4 * RowH, first) + Finger); float footY = panelH - Finger;

        var side = Box(play, new Vector2(1, .5f), -Aside, 0, PanelW, panelH, new Vector2(1, .5f)); places["playpanel"] = side;          // no scaling: the pages are always PageH units high, and just after the scene loads their height is not yet set
        var sheet = Flat(At(side, 0, 0, PanelW, panelH), A(Paper, .96f)).Round(CornerL); sheet.raycastTarget = true;          // a finger on the panel moves neither the hero nor the camera
        Chosen(side, k, plain);
        lists_.Clear(); mute.Clear(); float wide = Across / tabs.Count;
        for (int i = 0; i < tabs.Count; i++)
        {
            string tab = tabs[i]; var cell = At(side, Margin + i * wide, TabsY, wide, Finger); places["playtab" + i] = cell; OnTap(Flat(cell, Clear), () => ShowTab(tab));
            var r = At(cell, 4, 24, wide - 8, 100); var plate = Flat(r, Color.white).Cut(CornerS); var sign = Sign(At(r, (wide - 8 - IconS) / 2, 16, IconS, IconS), TabSigns.GetValueOrDefault(tab, "supporter"), Ink); if (tab == "Skills") sign.part = Star;
            var word = Word(At(r, 0, 56, wide - 8, 36), tab, Into(tab, TextNote, (wide - 24)), Ink, TextAnchor.MiddleCenter, true, false); var bar = Flat(At(r, (wide - 8) / 2 - 46, 92, 92, 4), Fire);
            lamps.Add(new Lamp { plate = plate, word = word, bar = bar, sign = sign, on = () => playTab == tab });
            YardList(side, tab, acts.FindAll(a => a.tab == tab), k, board);
        }
        ShowTab(playTab);

        var keys = new List<(string name, string text, Action act, Func<bool> on, Func<string> says)>
        {
            ("playslow", SpeedWord(), () => Playground.Speed = Playground.Speed > .9f ? .5f : Playground.Speed > .4f ? .25f : 1, () => Playground.Speed < .9f, SpeedWord),
            ("playrepeat", "Repeat", () => Playground.Repeat = !Playground.Repeat, () => Playground.Repeat, null)
        };
        if (!plain) keys.Add(("playalone", "Auto fight", () => Playground.Alone = !Playground.Alone, () => Playground.Alone, null));
        keys.Add(("playreset", "Reset", () => { Fx.Paused = false; playPicked = null; Untip(); Playground.Reset(); }, null, null));
        float w = Across / keys.Count; Flat(At(side, Margin, footY + 4, Across, 2), Hair);
        for (int i = 0; i < keys.Count; i++)
        {
            var (name, text, act, on, says) = keys[i]; var cell = At(side, Margin + i * w, footY, w, Finger); places[name] = cell; OnTap(Flat(cell, Clear), act);
            var r = At(cell, 4, 44, w - 8, 68); var plate = Flat(r, Plate).Capsule(34); var bar = Flat(At(r, (w - 8) / 2 - 40, 60, 80, 4), Fire); bar.enabled = false;
            var word = Word(At(r, 0, 0, w - 8, 66), text, Into(text, TextNote, (w - 24)), Ink, TextAnchor.MiddleCenter, true, false);
            lamps.Add(new Lamp { plate = plate, bar = bar, word = word, on = on, says = says });
        }
        // Over the board: what is pressed beside an open list closes it, and the list of the heroes.
        Who_(side, plain);
        static string SpeedWord() => Playground.Speed > .9f ? "Speed 1x" : Playground.Speed > .4f ? "Speed 1/2" : "Speed 1/4";
    }

    static readonly Dictionary<string, string> TabSigns = new() { ["Actions"] = "fist", ["Defense"] = "guard", ["Poses"] = "heroes", ["Movement"] = "step", ["Reactions"] = "burn", ["Fall"] = "skull" };
    static readonly Dictionary<string, string> MoveSigns = new()
    {
        ["Attack 1"] = "fist", ["Attack 2"] = "step", ["Dash"] = "vanish", ["Flying knee"] = "leap", ["Threat"] = "eye", ["Only block"] = "guard", ["Block a shot"] = "wall", ["Deflect a shot"] = "again", ["Dome breaks"] = "dome", ["Only evade"] = "vanish", ["Evade a shot"] = "arrow", ["Block and counter"] = "fist", ["Evade and counter"] = "range",
        ["Holy shot"] = "light", ["Staff push"] = "power", ["Heal an ally"] = "healer", ["Cleanse"] = "aura", ["Gentle Flame"] = "inner", ["Walk"] = "step", ["Run"] = "vanish",
        ["Light hit"] = "melee", ["Heavy hit"] = "fist", ["Shot"] = "arrow", ["Push"] = "pace", ["Pull"] = "again", ["Slam"] = "hammer", ["Throw"] = "ball", ["Stun"] = "star", ["Burn"] = "burn", ["Attack down"] = "snapped", ["Defense down"] = "cracked", ["Lightning"] = "spark", ["Low health"] = "health",
        ["Down"] = "hammer", ["Get up"] = "leap", ["Launch"] = "rebirth", ["Idle"] = "warrior", ["Victory"] = "bless", ["Defeated"] = "skull"
    };

    /// <summary>The list of one tab. Longer than the board it is pushed; a row that is cut at the lower edge shows that it goes on.</summary>
    void YardList(RectTransform side, string tab, List<Playground.Act> acts, Kit k, string board)
    {
        float high = panelH - Finger - RowsY; var view = At(side, 0, RowsY, PanelW, high); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); var list = At(view, 0, 0, PanelW, high); float y = 0; string head = null;
        foreach (var a in acts)
        {
            if (a.head != head && (head = a.head) != null) { Word(At(list, 20, y + 4, Across, 32), head, TextNote, Ink, thick: true, dark: false); Flat(At(list, 20, y + 38, PanelW - 40, 2), Hair); Flat(At(list, 20, y + 36, 40, 5), Fire); y += HeadH; }
            y += MoveRow(list, y, a, k, board);
        }
        list.sizeDelta = new Vector2(PanelW, Mathf.Max(high, y)); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = list; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; Thumb(push, PanelW - 9, 6, Lead); lists_.Add((tab, view, push));
    }

    /// <summary>The skill behind a row, with the kit that has it (Evamor's forms have their own); null: the row is a move.</summary>
    static (Kit kit, Skill skill)? Skill_(Kit k, Playground.Act a)
    {
        if (a.skill >= 0) return (k, k.skills[a.skill]);
        if (Forms_(k) is { } forms) { foreach (var (_, kit) in forms) foreach (var s in Told(kit)) if (s.name == a.name) return (kit, s); }
        else foreach (var s in Told(k)) if (s.name == a.name) return (k, s);
        return null;
    }

    static float Width_(Playground.Act a, Kit k) => Skill_(k, a) != null ? SkillW : LineW;
    /// <summary>How high the row of this move is: a third row of its line makes it higher.</summary>
    float MoveHigh(Playground.Act a, Kit k, string board) => RowH + Mathf.Max(0, RowsOf(Line(board, a.Label.Replace('\n', ' ')), Sized(TextNote), Width_(a, k)) - 2) * Sized(TextNote) * 1.24f;

    /// <summary>One move or skill: its picture, its name, its line and the play button; under the button of a skill its number.</summary>
    float MoveRow(RectTransform list, float y, Playground.Act a, Kit k, string board)
    {
        var skill = Skill_(k, a); string name = a.Label.Replace('\n', ' '), line = Line(board, name); const int size = TextNote; float width = Width_(a, k); int rows = RowsOf(line, Sized(size), width); if (line == "" || rows > 3) mute.Add($"{board}/{name}");          // counted with the size the letters really have
        float step = Sized(size) * 1.24f, high = MoveHigh(a, k, board);
        var r = At(list, 0, y, PanelW, high); Flat(At(r, Margin, 4, Across, high - 8), Color.white).Round(CornerM); var bar = Flat(At(r, Margin + 6, 24, 6, high - 48), Fire).Capsule(3); bar.enabled = false; var lamp = new Lamp { bar = bar, can = a.can, on = () => playPicked == a.name, runs = () => playPicked == a.name && (Playground.Busy || a.on()) };
        var tile = At(r, 24, (high - 88) / 2, 88, 88);
        if (skill is { } own && Forms_(k) != null) lamp.picture = SpiritTile(tile, 88, own.kit, own.skill, 10);
        else if (a.skill >= 0) { var s = k.skills[a.skill]; lamp.picture = Draw(tile, null, new Rect(0, 0, 1, 1), Color.white).Cut(10); Late("play", lamp.picture, k, "skill" + a.skill, () => OldSkill(s, 1)); }
        else { Flat(tile, Ink).Cut(10); string sign = MoveSigns.GetValueOrDefault(a.name, "fist"); var mark = Sign(At(tile, (88 - IconL) / 2, (88 - IconL) / 2, IconL, IconL), sign == "star" ? "supporter" : sign, White); if (sign == "star") mark.part = Star; }
        float top = 4 + (high - 8 - 36 - rows * step) / 2; Word(At(r, 124, top, width, 34), name, Into(name, TextNote, width), Ink, thick: true, dark: false);
        if (line != "") Word(At(r, 124, top + 37, width + 2, rows * step), line, size, Lead, TextAnchor.UpperLeft, dark: false, wrap: true);
        string number = null; if (skill is { } told_) number = Greater(told_.kit, told_.skill) ? "100" : told_.kit.Cools && told_.skill == told_.kit.Active ? told_.kit.rest.ToString("0.#") : null;
        float middle = PanelW - Margin - PlayW / 2f, up = number == null ? (high - 68) / 2 : (high - 110) / 2;
        var disc = At(r, middle - 34, up, 68, 68); lamp.disc = Flat(disc, Ink).Capsule(34); Sign(At(disc, 20, 18, IconS, IconS), "play", White); lamps.Add(lamp);
        if (number != null)          // what it costs, as the page of the skill writes it: on a dark chip, for which the colours of the words are made
        {
            var (own_, s) = skill.Value; var unit = Passage.Lay(Greater(own_, s) ? "[mana:mana]" : "[wait:sec]", own_, 200, TextNote, ruler); float digits = Measure(number, Sized(TextNote)), wide = 10 + digits + 6 + unit.wide + 10;
            var chip = At(r, Mathf.Min(middle - wide / 2, PanelW - Margin - 6 - wide), up + 72, wide, 38);          // never past the card of the row
            Flat(chip, Deep).Capsule(19); Word(At(chip, 10, 0, digits + 4, 38), number, TextNote, White, thick: true, dark: false); Say(chip, 10 + digits + 6, (38 - unit.high) / 2, unit);
        }
        Action run = () => { playPicked = a.name; Untip(); a.run?.Invoke(); };
        if (skill is { } full)
        {
            var body = At(list, Margin, y, Across - PlayW, high); places["tip:" + a.name] = body; var tap = Flat(body, Clear); OnTap(tap, () => Tip_(a.name, full.kit, full.skill, body)); tap.GetComponent<Tap>().late = true;          // late: the list is pushed with the same finger
            var key = At(list, PanelW - Margin - PlayW, y, PlayW, high); places["act:" + a.name] = key; var press = Flat(key, Clear); OnTap(press, run); press.GetComponent<Tap>().late = true;
        }
        else { var key = At(list, Margin, y, Across, high); places["act:" + a.name] = key; var press = Flat(key, Clear); OnTap(press, run); press.GetComponent<Tap>().late = true; }
        return high;
    }

    // ---------------------------------------------------------------- the whole text of a skill

    Pane skillTip; string tipped;          // tipped: the row whose text is open, null: none
    void Untip() { if (skillTip != null) { skillTip.at.gameObject.SetActive(false); } tipped = null; }
    /// <summary>The whole text of a skill beside the board, level with its row; the same row again, or a tap on the text, closes it.</summary>
    void Tip_(string row, Kit kit, Skill s, RectTransform from)
    {
        if (tipped == row) { Untip(); return; }
        if (skillTip == null) { skillTip = NewPane(play); skillTip.fade.alpha = 1; skillTip.fade.blocksRaycasts = true; var over = Flat(Whole(skillTip.at, "Close"), Clear); over.raycastTarget = true; OnTap(over, Untip); }
        const float w = Pane.Wide - 2 * Pane.Side; var text = Passage.Lay(s.text, kit, w, TextNote, ruler, flat: true); bool great = Greater(kit, s);
        var size = skillTip.Say(s.name, Cell(s.icon), great ? Glossary.Burn : Glossary.Event, text, Kind(kit, s)); if (great) { skillTip.sign.part = Star; skillTip.sign.SetVerticesDirty(); }
        var page = (RectTransform)play; var at = page.InverseTransformPoint(from.TransformPoint(new Vector3(0, from.rect.yMax))); float y = Mathf.Clamp(page.rect.yMax - at.y, EdgeT, Mathf.Max(EdgeT, PageH - EdgeB - size.y));
        skillTip.at.sizeDelta = size; skillTip.at.anchoredPosition = new Vector2(page.rect.width - Aside - PanelW - Gap4 - size.x, -y); skillTip.at.SetAsLastSibling(); skillTip.at.gameObject.SetActive(true); tipped = row;
    }
    /// <summary>Only for checks: the row whose whole text is open, "" for none, and whether that text lies inside the page and clear of the board.</summary>
    public static (string row, bool inside) PlayTip { get { if (one.tipped == null) return ("", true); var c = new Vector3[4]; one.skillTip.at.GetWorldCorners(c); var p = Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y); return (one.tipped, p.xMin >= 0 && p.yMin >= -1 && p.yMax <= Screen.height + 1 && p.xMax <= Area("playpanel").xMin + 1); } }

    /// <summary>In how many rows a line stands, broken between words.</summary>
    int RowsOf(string line, float size, float wide) { int rows = line == "" ? 0 : 1; string now = ""; foreach (string word in line.Split(' ')) { string next = now == "" ? word : now + " " + word; if (now != "" && Wide(next, size) > wide) { rows++; now = word; } else now = next; } return rows; }

    static Dictionary<string, string> lines; readonly List<string> mute = new();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Lineless() => lines = null;
    /// <summary>What the writer says about a move, "" where there is nothing. The file has the writer's own table: board | name | line.</summary>
    static string Line(string board, string name)
    {
        if (lines == null) { lines = new(); var file = Resources.Load<TextAsset>("playground"); foreach (var row in (file ? file.text : "").Split('\n')) { var part = row.Split('|'); if (part.Length == 3 && !row.StartsWith("//")) lines[part[0].Trim() + "/" + part[1].Trim()] = part[2].Trim(); } }
        return lines.GetValueOrDefault(board + "/" + name, "");
    }
    /// <summary>Only for checks: the moves of this board without a line, or with one that has no room.</summary>
    public static string PlayMute => string.Join(", ", one.mute);

    void ShowTab(string tab) { if (tab != playTab) Untip(); playTab = tab; foreach (var l in lists_) l.view.gameObject.SetActive(l.tab == tab); }
    /// <summary>Opens the tab with this move and brings its row into sight.</summary>
    public static void PlayTab(string move)
    {
        if (!one || !one.places.TryGetValue("act:" + move, out var row) || !row) return;
        foreach (var l in one.lists_) if (row.IsChildOf(l.view)) { one.ShowTab(l.tab); l.push.velocity = Vector2.zero; float high = l.view.sizeDelta.y, y = -row.anchoredPosition.y, off = l.push.content.anchoredPosition.y; if (y < off || y + row.rect.height > off + high) l.push.content.anchoredPosition = new Vector2(0, Mathf.Clamp(y - (high - RowH) / 2, 0, l.push.content.sizeDelta.y - high)); return; }
    }

    /// <summary>Only for checks: every place of the playground that can be touched now, with what of its area is in sight.</summary>
    public static List<(string name, Rect seen)> PlayTaps() => Taps(one.play);

    /// <summary>Every picture: the buttons follow what is so.</summary>
    void Lamps()
    {
        if (playNext != null && !Fading) { var next = Playground.Actions(Playground.Who).Find(a => a.name == playNext); if (next == null) playNext = null; else if (next.can()) { playPicked = playNext; playNext = null; next.run(); } }
        foreach (var l in lamps)
        {
            if (l.says != null) { var s = l.says(); if (l.word.text != s) l.word.text = s; }
            l.live = Mathf.MoveTowards(l.live, l.can == null || l.can() ? 1 : 0, Tick * 6);          // softly: with every action all of them change
            bool on = l.on != null && l.on();
            if (l.plate && l.word) { l.plate.color = Color.Lerp(on ? Color.Lerp(l.chosen, Plate, .55f) : Plate, on ? l.chosen : l.rest, l.live); l.word.color = Color.Lerp(on ? Ink : Lead, on ? Color.white : l.ink, l.live); }
            if (l.bar) l.bar.enabled = on;
            if (l.sign) l.sign.color = l.word.color;
            if (l.disc) { bool runs = l.runs(); l.disc.color = runs ? Fire : Color.Lerp(Hair, Ink, l.live); if (l.picture) l.picture.Grey(runs ? 0 : 1 - l.live); }
        }
    }
}
