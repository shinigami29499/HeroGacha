using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The screen of the playground (Playground.cs has the mode and the list of the buttons): the fight stays in sight, the hero is chosen at the top, everything to try stands in a panel at the right.</summary>
public partial class Hud
{
    const float PanelW = 600, PanelH = 1032, Inner = 528;
    RectTransform play; readonly List<Lamp> lamps = new();
    /// <summary>A button that follows the game: orange while it is chosen, flat and grey while it cannot be used (every action waits until the one before is over). live: 1 usable, 0 not, and the way between.</summary>
    class Lamp { public Slab plate, shade, picture; public Text word; public CanvasGroup fade; public Func<bool> on, can; public Func<string> says; public float live = 1; }
    // The list in lines: a line shows only while all of it is inside, so no button is ever seen cut. And the marks that there is more above or below.
    RectTransform playList; float playRoom; CanvasGroup playAbove, playBelow; readonly List<(CanvasGroup line, float top, float bottom)> playLines = new();

    /// <summary>Into the playground with this hero, or to another one. The scene is loaded anew; the page comes back by itself (Update).</summary>
    static void Try(Job job) { Fx.Paused = false; Playground.Enter(job); }
    static void Quit() { Fx.Paused = false; Playground.Leave(); }

    void Yard()
    {
        Forget("play", ref play); lamps.Clear(); playLines.Clear(); play = Whole(pages, "Playground"); var tried = Playground.Who; var k = Kit.Of(tried);
        // She still follows the stick: it moves from the hidden fight onto the glass of the pages, under the panel. Leaving loads the scene anew.
        if (fight && fight.Find("Stick") is { } stick) { stick.SetParent(pages, false); stick.SetAsFirstSibling(); }
        // Upper left: the way back and who is tried.
        var head = Box(play, Corner, 0, 0, 1000, 130, Corner); var back = At(head, 40, 28, 118, 64); places["playback"] = back; Flat(back, Ink).Cut(12); Sign(At(back, 40, 13, 38, 38), "back", White); OnTap(Flat(At(back, -16, -20, 150, 104), Clear), Quit);
        Word(At(head, 184, 28, 280, 64), "Playground", 40, White, thick: true); float x = 470;
        foreach (var job in Everybody())
        {
            var f = At(head, x, 16, 92, 92); x += 104; places["play" + job] = f; bool mine = job == tried; Flat(f, mine ? Fire : Color.white).Cut(10);
            Draw(At(f, 5, 5, 82, 82), Portrait(Kit.Of(job), 0, 1, .8f), mine ? Color.white : new Color(.7f, .7f, .72f)).Round(8); var j = job; OnTap(Flat(At(f, 0, 0, 92, 92), Clear), () => { if (j != Playground.Who) Try(j); });
        }
        // The panel at the right.
        var side = Box(play, new Vector2(1, .5f), -40, 0, PanelW, PanelH, new Vector2(1, .5f)); side.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.height / 1080);
        var sheet = Flat(At(side, 0, 0, PanelW, PanelH), A(Paper, .96f)).Round(14); sheet.raycastTarget = true;          // a finger on the panel moves neither the hero nor the camera
        Flat(At(side, 12, 12, PanelW - 24, 70), Ink).Round(10); Word(At(side, 36, 12, Inner, 70), k.hero + "  ·  " + k.Name, 32, Color.white, thick: true, dark: false);
        const float top = 96, foot = 112; var view = At(side, 0, top, PanelW, PanelH - top - foot); view.gameObject.AddComponent<RectMask2D>(); places["playview"] = view; Flat(view, Clear).raycastTarget = true; var all = At(view, 0, 0, PanelW, PanelH - top - foot);
        var list = Playground.Actions(tried); float y = 8, lineTop = 8; int n = 0; RectTransform line = null;
        // A group's name stands on the same line as its first buttons: it is never left alone at the bottom edge.
        RectTransform Line_() { if (!line) line = At(all, 0, lineTop, PanelW, 0); return line; }
        void End_(float bottom) { line.sizeDelta = new Vector2(PanelW, bottom - lineTop); playLines.Add((line.gameObject.AddComponent<CanvasGroup>(), lineTop, bottom)); line = null; }
        foreach (Playground.Group g in Enum.GetValues(typeof(Playground.Group)))
        {
            var these = list.FindAll(a => a.group == g); if (these.Count == 0) continue;
            string title = g == Playground.Group.Happens ? "Make it happen to her" : g.ToString();
            lineTop = y; var head_ = Line_(); Word(At(head_, 36, 0, Inner, 34), title, 24, Ink, thick: true, dark: false); Flat(At(head_, 36, 38, Inner, 2), Hair); Flat(At(head_, 36, 36, 40, 6), Fire); y += 56;
            // The skills with a picture stand in one row of four; everything else is a button with its name below.
            var pictures = these.FindAll(a => a.skill >= 0 && a.skill < 4);
            for (int i = 0; i < pictures.Count; i++)
            {
                var a = pictures[i]; const float step = (Inner + 10) / 4f; var r = At(Line_(), 36 + i % 4 * step + (step - 130) / 2, y - lineTop, 120, 120); places["playact" + n++] = r; Flat(r, Color.white).Round(12);
                var s = k.skills[a.skill]; var shown_ = Draw(At(r, 4, 4, 112, 112), null, new Rect(0, 0, 1, 1), Color.white).Round(10); Late("play", shown_, k, "skill" + a.skill, () => OldSkill(s, 1));
                Word(At(r, -8, 124, 136, 30), a.name, (int)Mathf.Min(20, 20 * 134 / Wide(a.name, 20)), Ink, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(r, 0, 0, 120, 120), Clear), () => a.run()); Follow(r, null, null, a.can, picture: shown_);
                if (i % 4 == 3 || i == pictures.Count - 1) { End_(y + 154); y += 172; lineTop = y; }
            }
            var named = these.FindAll(a => a.skill < 0 || a.skill >= 4); int first = 0;
            // In a row as many as their names leave room for; the numbers of dummies stand by themselves.
            while (first < named.Count)
            {
                int across = named.Count - first >= 3 && named.GetRange(first, 3).TrueForAll(a => a.name.Length <= 12) ? 3 : Mathf.Min(2, named.Count - first); float wide = (Inner - (across - 1) * 10f) / across;
                for (int i = 0; i < across; i++) { var a = named[first + i]; Key(Line_(), 36 + i * (wide + 10), y - lineTop, wide, a.name, "playact" + n++, a.run, a.on, a.can); }
                first += across; End_(y + 74); y += 84; lineTop = y;
            }
            y += 4;
        }
        foreach (var tap in all.GetComponentsInChildren<Tap>(true)) tap.late = true;          // a finger that pushes the list runs nothing
        // A list too long for the panel ends higher, so that the word for more has a place of its own. Its length is such that it also comes to rest at the top of a line.
        float end = playLines.Count > 0 ? playLines[^1].bottom + 4 : 0, room = view.sizeDelta.y, length = room;
        if (end > room) { room -= 44; length = end; foreach (var l in playLines) if (l.top - 4 >= end - room) { length = l.top - 4 + room; break; } }
        view.sizeDelta = new Vector2(PanelW, room); all.sizeDelta = new Vector2(PanelW, length); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = all; push.viewport = view; push.horizontal = false; push.movementType = ScrollRect.MovementType.Clamped;
        playList = all; playRoom = room; Flat(At(side, 24, PanelH - foot + 4, PanelW - 48, 2), Hair);          // the keys below this line are no part of the list
        var above = At(side, 36, top - 8, Inner, 2); Flat(above, Hair); playAbove = above.gameObject.AddComponent<CanvasGroup>();
        var below = At(side, PanelW / 2 - 90, top + room + 6, 180, 36); Flat(below, Ink).Cut(8); Word(At(below, 0, 0, 180, 36), "More below", 22, Color.white, TextAnchor.MiddleCenter, true, false); playBelow = below.gameObject.AddComponent<CanvasGroup>();
        playAbove.alpha = 0; playBelow.alpha = length > room ? 1 : 0; Lines(1);
        static string Pace() => Playground.Speed > .9f ? "Speed 1x" : Playground.Speed > .4f ? "Speed 1/2" : "Speed 1/4";
        Key(side, 36, PanelH - 88, 168, Pace(), "playslow", () => Playground.Speed = Playground.Speed > .9f ? .5f : Playground.Speed > .4f ? .25f : 1, () => Playground.Speed < .9f, null, says: Pace);
        Key(side, 216, PanelH - 88, 168, "By herself", "playalone", () => Playground.Alone = !Playground.Alone, () => Playground.Alone, null);
        Key(side, 396, PanelH - 88, 168, "Reset", "playreset", () => { Fx.Paused = false; Playground.Reset(); }, null, null, true);
    }

    /// <summary>A round button of the panel. on: whether it shows as chosen now; can: whether it works now; says: a word that changes.</summary>
    void Key(Transform to, float x, float y, float w, string text, string name, Action act, Func<bool> on, Func<bool> can, bool main = false, Func<string> says = null)
    {
        const float h = 70; var r = At(to, x, y, w, h); places[name] = r; var shade = Flat(At(r, 1, 4, w - 2, h), new Color(.1f, .1f, .16f, .24f)).Capsule(h / 2).Soft(10); bool now = main || on != null && on();
        var plate = Flat(At(r, 0, 0, w, h), now ? Fire : Color.white).Capsule(h / 2); var word = Word(At(r, 0, 0, w, h), text, (int)Mathf.Min(27, 27 * (w - 24) / Wide(text, 27)), now ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
        Flat(At(r, 0, 0, w, h), A(Hair, .7f)).Capsule(h / 2).Line(1.5f); OnTap(Flat(At(r, 0, 0, w, h), Clear), act); Follow(r, plate, word, can, on, says, shade);
    }
    void Follow(RectTransform r, Slab plate, Text word, Func<bool> can, Func<bool> on = null, Func<string> says = null, Slab shade = null, Slab picture = null)
    {
        if (can != null || on != null || says != null) lamps.Add(new Lamp { plate = plate, shade = shade, picture = picture, word = word, can = can, on = on, says = says, fade = picture ? r.gameObject.AddComponent<CanvasGroup>() : null });
    }

    /// <summary>A line of the list shows while the whole of it is inside, and a hidden one takes no finger.</summary>
    void Lines(float step)
    {
        float at = playList.anchoredPosition.y;
        foreach (var l in playLines)
        {
            bool whole = l.top >= at - 6 && l.bottom <= at + playRoom + 2; l.line.blocksRaycasts = whole;
            l.line.alpha = Mathf.MoveTowards(l.line.alpha, whole ? 1 : 0, step);
        }
    }

    /// <summary>Every picture: the buttons follow what is so, the list shows whole lines and marks what there is to push.</summary>
    void Lamps()
    {
        foreach (var l in lamps)
        {
            if (l.says != null) { var s = l.says(); if (l.word.text != s) l.word.text = s; }
            l.live = Mathf.MoveTowards(l.live, l.can == null || l.can() ? 1 : 0, Tick * 6);          // softly: with every action all of them change
            if (l.plate)
            {
                bool on = l.on != null && l.on(); l.plate.color = Color.Lerp(on ? Color.Lerp(Fire, Plate, .55f) : Plate, on ? Fire : Color.white, l.live); l.word.color = Color.Lerp(on ? Ink : Lead, on ? Color.white : Ink, l.live); l.shade.color = new Color(.1f, .1f, .16f, .24f * l.live);
            }
            if (l.picture) { l.picture.Grey(1 - l.live); l.fade.alpha = Mathf.Lerp(.55f, 1, l.live); }
        }
        if (!playList) return; Lines(Tick * 8); float at = playList.anchoredPosition.y, over = playList.sizeDelta.y - playRoom;
        playAbove.alpha = Mathf.MoveTowards(playAbove.alpha, at > 4 ? 1 : 0, Tick * 6); playBelow.alpha = Mathf.MoveTowards(playBelow.alpha, at < over - 4 ? 1 : 0, Tick * 6);
    }
}
