using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The screen of the playground (Playground.cs has the mode and the list of the buttons): the fight stays in sight, the hero is chosen at the top, or the plain model with the moves every hero shares, and the dummies stand at the top; what is shown is in one board at the right.
/// The owner's drawing A of 28 December 2026: no tabs, no rows that open, no pushing. The skills stand on top, the moves below them in blocks under a word, the keys at the foot. A tap plays once; with "Repeat" on it goes on.
/// Every button is a square of at least 144 units (48 dp) to the finger.</summary>
public partial class Hud
{
    const float PanelW = 600, PanelH = 1080, Margin = 12, Across = PanelW - 2 * Margin, Finger = 144, HeadH = 32, SkillsY = 68, FootY = 928, Aside = 40;          // Aside: the panel stands this far from the right edge; FollowCam.cs counts with it
    RectTransform play; readonly List<Lamp> lamps = new();
    /// <summary>A button that follows the game: dark while it was tapped last or its switch is on, grey while it cannot be used (every action waits until the one before is over). live: 1 usable, 0 not, and the way between.</summary>
    class Lamp { public Slab plate, bar, edge, picture; public Text word, small; public CanvasGroup fade; public Color rest = Color.white, chosen = Ink, ink = Ink; public Func<bool> on, can; public Func<string> says; public float live = 1; }
    static string playPicked;          // the move or skill tapped last; it stays as it is when the scene starts again

    /// <summary>Into the playground with this hero, or to another one. The scene is loaded anew; the page comes back by itself (Update).</summary>
    static void Try(Job job) { Fx.Paused = false; playPicked = null; Playground.Enter(job); }
    static void Plainly() { Fx.Paused = false; playPicked = null; Playground.EnterPlain(); }
    static void Quit() { Fx.Paused = false; Playground.Leave(); }

    void Yard()
    {
        Forget("play", ref play); lamps.Clear(); foreach (var gone in new List<string>(places.Keys)) if (gone.StartsWith("act:")) places.Remove(gone); play = Whole(pages, "Playground");
        var tried = Playground.Who; bool plain = Playground.Plain; var all = Playground.Actions(tried);
        YardTop(all, tried, plain); YardBoard(all, Kit.Of(tried), plain); Lamps();
    }

    /// <summary>The way back, who is tried, and the dummies. On narrow glass the dummies stand in a second row.</summary>
    void YardTop(List<Playground.Act> all, Job tried, bool plain)
    {
        var head = Box(play, Corner, 0, 0, 1280, 2 * Finger, Corner); var back = At(head, 40, 28, 118, 64); places["playback"] = back; Flat(back, Ink).Cut(12); Sign(At(back, 40, 13, 38, 38), "back", White);
        var way = At(back, -40, -28, 184, Finger); places["playbackarea"] = way; OnTap(Flat(way, Clear), Quit); float x = 188;
        foreach (var job in Everybody())
        {
            var cell = At(head, x, 0, Finger, Finger); x += Finger; places["play" + job] = cell; var j = job; bool mine = !plain && job == tried; OnTap(Flat(cell, Clear), () => { if (j != Playground.Who || Playground.Plain) Try(j); });
            var f = At(cell, 26, 26, 92, 92); Flat(f, mine ? Fire : Color.white).Cut(10); Draw(At(f, 5, 5, 82, 82), Portrait(Kit.Of(job), 0, 1, .8f), mine ? Color.white : new Color(.7f, .7f, .72f)).Round(8);
        }
        var common = At(head, x, 0, Finger, Finger); x += Finger; places["playcommon"] = common; OnTap(Flat(common, Clear), () => { if (!Playground.Plain) Plainly(); });
        var tile = At(common, 20, 20, 104, 104); Flat(tile, plain ? Fire : Color.white).Cut(10); Flat(At(tile, 5, 5, 94, 94), plain ? Ink : Color.white).Cut(8); var ink = plain ? Color.white : Ink;
        Flat(At(tile, 42, 12, 20, 20), ink).Capsule(10); Flat(At(tile, 36, 35, 32, 30), ink).Round(8); Word(At(tile, 0, 70, 104, 30), "Everyone", 22, ink, TextAnchor.MiddleCenter, true, false);

        var dummies = all.FindAll(a => a.group == Playground.Group.Dummies); float edge = 1080f * Screen.width / Screen.height - Aside - PanelW, need = dummies.Count * Finger + 16;
        float left = x + 16, top = 0; if (left + need > edge) { left = 40; top = Finger; }
        Word(At(head, left + 4, top + 6, 200, 28), "Dummies", 22, White, thick: true);
        for (int i = 0; i < dummies.Count; i++)
        {
            var a = dummies[i]; var cell = At(head, left + i * Finger + (i >= 3 ? 16 : 0), top, Finger, Finger); places["act:" + a.name] = cell; OnTap(Flat(cell, Clear), () => a.run?.Invoke());
            var r = At(cell, 0, 38, Finger, 92); var plate = Flat(At(r, 0, 0, Finger, 92), Color.white); Flat(At(r, 0, 0, Finger, 92), Hair).Line(1.5f);
            float size = a.name == "Stand still" || a.name == "Fight back" ? 27 : 34; var word = Word(At(r, 0, 0, Finger, 92), a.Label, (int)Mathf.Min(size, size * (Finger - 14) / Wide(a.Label, size)), Ink, TextAnchor.MiddleCenter, true, false);
            lamps.Add(new Lamp { plate = plate, word = word, on = a.on, can = a.can, chosen = Fire });
        }
    }

    /// <summary>The board at the right: who it is, her skills, the blocks of moves, and the keys.</summary>
    void YardBoard(List<Playground.Act> all, Kit k, bool plain)
    {
        var side = Box(play, new Vector2(1, .5f), -Aside, 0, PanelW, PanelH, new Vector2(1, .5f)); places["playpanel"] = side;          // no scaling: the pages are always 1080 units high, and just after the scene loads their height is not yet set
        var sheet = Flat(At(side, 0, 0, PanelW, PanelH), A(Paper, .96f)).Round(14); sheet.raycastTarget = true;          // a finger on the panel moves neither the hero nor the camera
        Flat(At(side, Margin, 8, Across, 54), Ink).Round(10); Word(At(side, 36, 8, Across - 48, 54), plain ? "Everyone  ·  Shared moves" : k.hero + "  ·  " + k.Name, 32, Color.white, thick: true, dark: false);
        float y = SkillsY; var skills = all.FindAll(a => a.group == Playground.Group.Skills);
        for (int i = 0; i < skills.Count && i < 4; i++) SkillCell(side, Margin + i * Finger, y, k, skills[i]);
        if (skills.Count > 0) y += Finger;

        // The moves, packed into rows of four: a block goes on in the row of the one before if all of it fits there.
        var moves = all.FindAll(a => a.group == Playground.Group.Moves); int col = 0; float headY = y, rowY = y;
        for (int first = 0; first < moves.Count;)
        {
            var block = moves.FindAll(a => a.head == moves[first].head); first += block.Count;
            if (col == 0 || block.Count > 4 - col) { headY = y; rowY = y + HeadH; y = rowY + Finger; col = 0; }
            Word(At(side, Margin + col * Finger + 4, headY, 200, 30), block[0].head, 22, Ink, thick: true, dark: false); Flat(At(side, Margin + col * Finger + 4, headY + 28, 22, 3), Fire);
            foreach (var a in block) { if (col == 4) { rowY = y; y += Finger; col = 0; } MoveCell(side, Margin + col * Finger, rowY, a); col++; }
            if (col == 4) col = 0;
        }

        var keys = new List<(string name, string text, Action act, Func<bool> on, Func<string> says)>
        {
            ("playslow", SpeedWord(), () => Playground.Speed = Playground.Speed > .9f ? .5f : Playground.Speed > .4f ? .25f : 1, () => Playground.Speed < .9f, SpeedWord),
            ("playrepeat", "Repeat", () => Playground.Repeat = !Playground.Repeat, () => Playground.Repeat, null)
        };
        if (!plain) keys.Add(("playalone", "By\nherself", () => Playground.Alone = !Playground.Alone, () => Playground.Alone, null));
        keys.Add(("playreset", "Reset", () => { Fx.Paused = false; playPicked = null; Playground.Reset(); }, null, null));
        float w = Across / keys.Count; Flat(At(side, Margin, FootY - 4, Across, 2), Hair);
        for (int i = 0; i < keys.Count; i++)
        {
            var (name, text, act, on, says) = keys[i]; var cell = At(side, Margin + i * w, FootY, w, Finger); places[name] = cell; OnTap(Flat(cell, Clear), act); bool main = name == "playreset";
            var lamp = YardButton(cell, w, text, 27, main ? Fire : Plate, main ? Color.white : Ink); lamp.on = on; lamp.says = says; lamps.Add(lamp);
        }
        static string SpeedWord() => Playground.Speed > .9f ? "Speed 1x" : Playground.Speed > .4f ? "Speed 1/2" : "Speed 1/4";
    }

    /// <summary>A square button that fills its cell: the plate, a hair line around it, the orange bar of the chosen one and the words.</summary>
    Lamp YardButton(RectTransform cell, float w, string text, float size, Color rest, Color ink)
    {
        var plate = Flat(At(cell, 1, 1, w - 2, Finger - 2), rest); Flat(At(cell, 1, 1, w - 2, Finger - 2), Hair).Line(1.5f); var bar = Flat(At(cell, w / 2 - 40, Finger - 14, 80, 6), Fire); bar.enabled = false;
        float longest = 0; foreach (var row in text.Split('\n')) longest = Mathf.Max(longest, Wide(row, size));
        var word = Word(At(cell, 0, 0, w, Finger), text, (int)Mathf.Min(size, size * (w - 16) / longest), ink, TextAnchor.MiddleCenter, true, false);
        return new Lamp { plate = plate, bar = bar, word = word, rest = rest, ink = ink };
    }

    /// <summary>A move. The two counters say under their name what comes before them.</summary>
    void MoveCell(Transform on, float x, float y, Playground.Act a)
    {
        var cell = At(on, x, y, Finger, Finger); places["act:" + a.name] = cell; OnTap(Flat(cell, Clear), () => { playPicked = a.name; a.run?.Invoke(); });
        var lamp = YardButton(cell, Finger, TwoRows(a.Label, 25), 25, Color.white, Ink); lamp.can = a.can; lamp.on = () => playPicked == a.name; lamps.Add(lamp);
        string note = a.name == "Block and counter" ? "after a block" : a.name == "Evade and counter" ? "after an evade" : null; if (note == null) return;
        lamp.word.rectTransform.anchoredPosition += new Vector2(0, 14); lamp.small = Word(At(cell, 0, 92, Finger, 26), note, (int)Mathf.Min(20, 20 * (Finger - 12) / Wide(note, 20)), Lead, TextAnchor.MiddleCenter, dark: false);
    }

    /// <summary>A label that is too wide for a button is broken at the space nearest its middle.</summary>
    string TwoRows(string label, float size)
    {
        if (label.Contains('\n') || Wide(label, size) <= Finger - 16) return label; int best = -1;
        for (int i = 0; i < label.Length; i++) if (label[i] == ' ' && (best < 0 || Mathf.Abs(i - label.Length / 2) < Mathf.Abs(best - label.Length / 2))) best = i;
        return best < 0 ? label : label.Substring(0, best) + "\n" + label.Substring(best + 1);
    }

    /// <summary>A skill: its picture with the name on a dark band; an orange edge while it was tapped last.</summary>
    void SkillCell(Transform on, float x, float y, Kit k, Playground.Act a)
    {
        var cell = At(on, x, y, Finger, Finger); places["act:" + a.name] = cell; OnTap(Flat(cell, Clear), () => { playPicked = a.name; a.run?.Invoke(); });
        var r = At(cell, 4, 4, 136, 136); Flat(r, Color.white).Round(12); var s = k.skills[a.skill]; var picture = Draw(At(r, 4, 4, 128, 128), null, new Rect(0, 0, 1, 1), Color.white).Round(10); Late("play", picture, k, "skill" + a.skill, () => OldSkill(s, 1));
        Flat(At(r, 4, 100, 128, 32), A(Night, .82f)).Round(8); Word(At(r, 4, 100, 128, 32), a.name, (int)Mathf.Min(20, 20 * 122 / Wide(a.name, 20)), Color.white, TextAnchor.MiddleCenter, true, false);
        var edge = Flat(At(r, 0, 0, 136, 136), Fire).Round(12).Line(6); edge.enabled = false;
        lamps.Add(new Lamp { picture = picture, edge = edge, fade = r.gameObject.AddComponent<CanvasGroup>(), can = a.can, on = () => playPicked == a.name });
    }

    /// <summary>Only for checks: every place of the playground that can be touched now, with what of its area is in sight.</summary>
    public static List<(string name, Rect seen)> PlayTaps() => Taps(one.play);

    /// <summary>Every picture: the buttons follow what is so.</summary>
    void Lamps()
    {
        foreach (var l in lamps)
        {
            if (l.says != null) { var s = l.says(); if (l.word.text != s) l.word.text = s; }
            l.live = Mathf.MoveTowards(l.live, l.can == null || l.can() ? 1 : 0, Tick * 6);          // softly: with every action all of them change
            bool on = l.on != null && l.on();
            if (l.plate) { l.plate.color = Color.Lerp(on ? Color.Lerp(l.chosen, Plate, .55f) : Plate, on ? l.chosen : l.rest, l.live); l.word.color = Color.Lerp(on ? Ink : Lead, on ? Color.white : l.ink, l.live); }
            if (l.small) l.small.color = A(l.word.color, .75f);
            if (l.bar) l.bar.enabled = on;
            if (l.edge) l.edge.enabled = on;
            if (l.picture) { l.picture.Grey(1 - l.live); l.fade.alpha = Mathf.Lerp(.55f, 1, l.live); }
        }
    }
}
