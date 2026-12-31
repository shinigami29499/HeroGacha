using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The screen of the playground (Playground.cs has the mode and the list of the buttons): the fight stays in sight, the hero is chosen at the top, or the plain model with the moves every hero shares, and the dummies stand at the top; what is shown is in one board at the right.
/// A list with play buttons (owner, 28 December 2026: "detail list with play button like epic seven"; Design/UI.md, "The Playground as a list"): tabs, below them a row for each move with its sign or skill picture, its name, one line and the play button; the keys at the foot. The whole row takes the finger. A tap plays once; with "Repeat" on it goes on.
/// The lines stand in Resources/playground.txt and are the UI writer's. Every button is at least Finger high and wide, a row of the list RowOf (HudSize.cs).</summary>
public partial class Hud
{
    const float PanelW = 4 * Finger + 24, PanelH = PageH, Margin = 12, Across = PanelW - 2 * Margin, RowsY = 40 + Finger, FootY = PageH - Finger, HeadH = 44, RowH = RowOf, LineW = PanelW - 250, Aside = 40;          // Aside: the panel stands this far from the right edge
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
        Forget("play", ref play); lamps.Clear(); foreach (var gone in new List<string>(places.Keys)) if (gone.StartsWith("act:")) places.Remove(gone); play = Whole(pages, "Playground");
        var tried = Playground.Who; bool plain = Playground.Plain; var all = Playground.Actions(tried);
        YardTop(all, tried, plain); YardBoard(all, Kit.Of(tried), plain); if ((playNext ?? playPicked) is { } last) PlayTab(last); Lamps();
    }

    RectTransform faces_;          // the row of who can be tried
    /// <summary>Brings this face of the row into sight, as near the middle as the ends allow.</summary>
    public static void PlayFace(string place) { if (!one.faces_ || !one.places.TryGetValue(place, out var cell)) return; var row = one.faces_; float wide = ((RectTransform)row.parent).rect.width; row.anchoredPosition = new Vector2(-Mathf.Clamp(cell.anchoredPosition.x - (wide - cell.rect.width) / 2, 0, row.rect.width - wide), row.anchoredPosition.y); }

    /// <summary>The way back, who is tried, and the dummies. On narrow glass the dummies stand in a second row.</summary>
    void YardTop(List<Playground.Act> all, Job tried, bool plain)
    {
        var head = Box(play, Corner, EdgeL - 40, 20 - EdgeT, 1280, 2 * Finger, Corner); BackOn(play, "playback", "", Quit); float x = 202, edge = PageH * Screen.width / Screen.height - Aside - PanelW;
        // More heroes than room beside the board: the row is pushed sideways, and the last face in sight is half cut.
        var everybody = Everybody(); float full = (everybody.Count + 1) * Finger, room_ = edge - x, seen_ = full <= room_ ? full : (Mathf.Floor(room_ / Finger - .5f) + .5f) * Finger;
        var view = At(head, x, 0, seen_, Finger); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); var row = At(view, 0, 0, full, Finger); faces_ = row;
        var push = view.gameObject.AddComponent<ScrollRect>(); push.content = row; push.viewport = view; push.vertical = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; x += seen_; float in_ = 0;
        foreach (var job in everybody)
        {
            var cell = At(row, in_, 0, Finger, Finger); in_ += Finger; places["play" + job] = cell; var j = job; bool mine = !plain && job == tried; var hit = Flat(cell, Clear); OnTap(hit, () => { if (j != Playground.Who || Playground.Plain) Try(j); }); hit.GetComponent<Tap>().late = true;
            var f = At(cell, (Finger - 92) / 2, 20, 92, 92); Flat(f, mine ? Fire : Color.white).Capsule(46); Draw(At(f, 5, 5, 82, 82), Head(Kit.Of(job)), mine ? Color.white : new Color(.7f, .7f, .72f)).Capsule(41);
        }
        var common = At(row, in_, 0, Finger, Finger); places["playcommon"] = common; var hit_ = Flat(common, Clear); OnTap(hit_, () => { if (!Playground.Plain) Plainly(); }); hit_.GetComponent<Tap>().late = true;
        PlayFace(plain ? "playcommon" : "play" + tried);
        var tile = At(common, (Finger - 104) / 2, 14, 104, 104); Flat(tile, plain ? Fire : Color.white).Round(26); var ink = plain ? Color.white : Ink;
        Flat(At(tile, 42, 12, 20, 20), ink).Capsule(10); Flat(At(tile, 36, 35, 32, 30), ink).Round(8); Word(At(tile, 0, 70, 104, 30), "Everyone", (int)Mathf.Min(20, 20 * 98 / Wide("Everyone", 20)), ink, TextAnchor.MiddleCenter, true, false);

        var dummies = all.FindAll(a => a.group == Playground.Group.Dummies); float need = 16; float Room(Playground.Act a) => Mathf.Max(Finger, a.name is "Bright Guard" or "The Vigil" ? Wide(a.Label, 27) * 1.08f + 60 : 0); foreach (var a in dummies) need += Room(a);          // a word is never made smaller than can be read, so its button grows
        float left = x + 16, top = 0; if (left + need > edge) { left = 40; top = Finger; }
        Word(At(head, left + 4, top + 6, 200, 28), "Dummies", 22, White, thick: true);
        float next = left; for (int i = 0; i < dummies.Count; i++)
        {
            var a = dummies[i]; float room = Room(a); var cell = At(head, next + (a.name is "Stand still" or "Fight back" ? 16 : 0), top, room, Finger); next += room; places["act:" + a.name] = cell; OnTap(Flat(cell, Clear), () => a.run?.Invoke());
            var r = At(cell, 4, 46, room - 8, 72); var plate = Flat(At(r, 0, 0, room - 8, 72), Color.white).Capsule(36);
            float size = a.name is "Stand still" or "Fight back" or "Bright Guard" or "The Vigil" ? 27 : 34; var word = Word(At(r, 0, 0, room - 8, 72), a.Label, (int)Mathf.Min(size, size * (room - 38) / Wide(a.Label, size)), Ink, TextAnchor.MiddleCenter, true, false);
            lamps.Add(new Lamp { plate = plate, word = word, on = a.on, can = a.can, chosen = Fire });
        }
    }

    /// <summary>The board at the right: who it is, the tabs, the list of the open tab, and the keys.</summary>
    void YardBoard(List<Playground.Act> all, Kit k, bool plain)
    {
        var side = Box(play, new Vector2(1, .5f), -Aside, 0, PanelW, PanelH, new Vector2(1, .5f)); places["playpanel"] = side;          // no scaling: the pages are always PageH units high, and just after the scene loads their height is not yet set
        var sheet = Flat(At(side, 0, 0, PanelW, PanelH), A(Paper, .96f)).Round(28); sheet.raycastTarget = true;          // a finger on the panel moves neither the hero nor the camera
        Word(At(side, 36, 8, Across - 48, 54), plain ? "Everyone  ·  Shared moves" : k.hero + "  ·  " + k.Name, 32, Ink, thick: true, dark: false);
        var acts = all.FindAll(a => a.group != Playground.Group.Dummies); var tabs = new List<string>(); foreach (var a in acts) if (!tabs.Contains(a.tab)) tabs.Add(a.tab); if (!tabs.Contains(playTab)) playTab = tabs[0];
        lists_.Clear(); mute.Clear(); float wide = Across / tabs.Count;
        for (int i = 0; i < tabs.Count; i++)
        {
            string tab = tabs[i]; var cell = At(side, Margin + i * wide, 40, wide, Finger); places["playtab" + i] = cell; OnTap(Flat(cell, Clear), () => ShowTab(tab));
            var r = At(cell, 4, 32, wide - 8, 100); var plate = Flat(r, Color.white).Cut(12); var sign = Sign(At(r, (wide - 8 - 36) / 2, 14, 36, 36), TabSigns.GetValueOrDefault(tab, "supporter"), Ink); if (tab == "Skills") sign.part = Star;
            var word = Word(At(r, 0, 56, wide - 8, 36), tab, (int)Mathf.Min(24, 24 * (wide - 24) / Wide(tab, 24)), Ink, TextAnchor.MiddleCenter, true, false); var bar = Flat(At(r, (wide - 8) / 2 - 46, 92, 92, 4), Fire);
            lamps.Add(new Lamp { plate = plate, word = word, bar = bar, sign = sign, on = () => playTab == tab });
            YardList(side, tab, acts.FindAll(a => a.tab == tab), k, plain ? "Everyone" : k.hero);
        }
        ShowTab(playTab);

        var keys = new List<(string name, string text, Action act, Func<bool> on, Func<string> says)>
        {
            ("playslow", SpeedWord(), () => Playground.Speed = Playground.Speed > .9f ? .5f : Playground.Speed > .4f ? .25f : 1, () => Playground.Speed < .9f, SpeedWord),
            ("playrepeat", "Repeat", () => Playground.Repeat = !Playground.Repeat, () => Playground.Repeat, null)
        };
        if (!plain) keys.Add(("playalone", "By herself", () => Playground.Alone = !Playground.Alone, () => Playground.Alone, null));
        keys.Add(("playreset", "Reset", () => { Fx.Paused = false; playPicked = null; Playground.Reset(); }, null, null));
        float w = Across / keys.Count; Flat(At(side, Margin, FootY + 4, Across, 2), Hair);
        for (int i = 0; i < keys.Count; i++)
        {
            var (name, text, act, on, says) = keys[i]; var cell = At(side, Margin + i * w, FootY, w, Finger); places[name] = cell; OnTap(Flat(cell, Clear), act);
            var r = At(cell, 4, 44, w - 8, 68); var plate = Flat(r, Plate).Capsule(34); var bar = Flat(At(r, (w - 8) / 2 - 40, 60, 80, 4), Fire); bar.enabled = false;
            var word = Word(At(r, 0, 0, w - 8, 66), text, (int)Mathf.Min(25, 25 * (w - 24) / Wide(text, 25)), Ink, TextAnchor.MiddleCenter, true, false);
            lamps.Add(new Lamp { plate = plate, bar = bar, word = word, on = on, says = says });
        }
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
        const float high = FootY - RowsY; var view = At(side, 0, RowsY, PanelW, high); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); var list = At(view, 0, 0, PanelW, high); float y = 0; string head = null;
        foreach (var a in acts)
        {
            if (a.head != head && (head = a.head) != null) { Word(At(list, 20, y + 4, Across, 32), head, 25, Ink, thick: true, dark: false); Flat(At(list, 20, y + 38, PanelW - 40, 2), Hair); Flat(At(list, 20, y + 36, 40, 5), Fire); y += HeadH; }
            y += MoveRow(list, y, a, k, board);
        }
        list.sizeDelta = new Vector2(PanelW, Mathf.Max(high, y)); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = list; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; Thumb(push, PanelW - 9, 6, Lead); lists_.Add((tab, view, push));
    }

    /// <summary>A skill of Evamor, whichever of her forms has it; null for everything else.</summary>
    static (Kit kit, Skill skill)? Spirit_(Kit k, Playground.Act a) { if (Forms_(k) is { } forms) foreach (var (_, kit) in forms) foreach (var s in Told(kit)) if (s.name == a.name) return (kit, s); return null; }

    /// <summary>One move or skill: its picture, its name, its line and the play button.</summary>
    float MoveRow(RectTransform list, float y, Playground.Act a, Kit k, string board)
    {
        string name = a.Label.Replace('\n', ' '), line = Line(board, name); const int size = 23; int rows = RowsOf(line, Sized(size)); if (line == "" || rows > 3) mute.Add($"{board}/{name}");          // counted with the size the letters really have
        float step = Sized(size) * 1.24f, high = RowH + Mathf.Max(0, rows - 2) * step;          // a third row makes the row higher
        var r = At(list, 0, y, PanelW, high); places["act:" + a.name] = r; Flat(At(r, Margin, 4, Across, high - 8), Color.white).Round(20); var bar = Flat(At(r, Margin + 6, 24, 6, high - 48), Fire).Capsule(3); bar.enabled = false; var lamp = new Lamp { bar = bar, can = a.can, on = () => playPicked == a.name, runs = () => playPicked == a.name && (Playground.Busy || a.on()) };
        var tile = At(r, 28, (high - 92) / 2, 92, 92);
        if (Spirit_(k, a) is { } own) lamp.picture = SpiritTile(tile, 92, own.kit, own.skill, 10);
        else if (a.skill >= 0) { var s = k.skills[a.skill]; lamp.picture = Draw(tile, null, new Rect(0, 0, 1, 1), Color.white).Cut(10); Late("play", lamp.picture, k, "skill" + a.skill, () => OldSkill(s, 1)); }
        else { Flat(tile, Ink).Cut(10); string sign = MoveSigns.GetValueOrDefault(a.name, "fist"); var mark = Sign(At(tile, 17, 17, 58, 58), sign == "star" ? "supporter" : sign, White); if (sign == "star") mark.part = Star; }
        float top = 4 + (high - 8 - 36 - rows * step) / 2; Word(At(r, 138, top, LineW, 34), name, (int)Mathf.Min(29, 29 * LineW / Wide(name, 29)), Ink, thick: true, dark: false);
        if (line != "") Word(At(r, 138, top + 37, LineW + 2, rows * step), line, size, Lead, TextAnchor.UpperLeft, dark: false, wrap: true);
        var disc = At(r, PanelW - 96, (high - 68) / 2, 68, 68); lamp.disc = Flat(disc, Ink).Capsule(34); Sign(At(disc, 18, 16, 35, 35), "play", White); lamps.Add(lamp);
        var tap = Flat(At(r, Margin, 0, Across, high), Clear); OnTap(tap, () => { playPicked = a.name; a.run?.Invoke(); }); tap.GetComponent<Tap>().late = true;          // late: the list is pushed with the same finger
        return high;
    }

    /// <summary>In how many rows a line stands, broken between words.</summary>
    int RowsOf(string line, float size) { int rows = line == "" ? 0 : 1; string now = ""; foreach (string word in line.Split(' ')) { string next = now == "" ? word : now + " " + word; if (now != "" && Wide(next, size) > LineW) { rows++; now = word; } else now = next; } return rows; }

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

    void ShowTab(string tab) { playTab = tab; foreach (var l in lists_) l.view.gameObject.SetActive(l.tab == tab); }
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
