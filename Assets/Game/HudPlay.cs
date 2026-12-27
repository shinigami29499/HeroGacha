using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The screen of the playground (Playground.cs has the mode and the list of the buttons): the fight stays in sight, the hero is chosen at the top, everything to try stands in a panel at the right.</summary>
public partial class Hud
{
    const float PanelW = 600, PanelH = 1032, Inner = 528;
    RectTransform play; readonly List<Lamp> lamps = new();
    /// <summary>A button that follows the game: lit while it is chosen, pale while it cannot be used.</summary>
    class Lamp { public Slab plate; public Text word; public CanvasGroup fade; public Func<bool> on, can; public Func<string> says; }

    /// <summary>Into the playground with this hero, or to another one. The scene is loaded anew; the page comes back by itself (Update).</summary>
    static void Try(Job job) { Fx.Paused = false; Playground.Enter(job); }
    static void Quit() { Fx.Paused = false; Playground.Leave(); }

    void Yard()
    {
        Forget("play", ref play); lamps.Clear(); play = Whole(pages, "Playground"); var tried = Playground.Who; var k = Kit.Of(tried);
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
        const float top = 96, foot = 100; var view = At(side, 0, top, PanelW, PanelH - top - foot); view.gameObject.AddComponent<RectMask2D>(); Flat(view, Clear).raycastTarget = true; var all = At(view, 0, 0, PanelW, PanelH - top - foot);
        var list = Playground.Actions(tried); float y = 8; int n = 0;
        foreach (Playground.Group g in Enum.GetValues(typeof(Playground.Group)))
        {
            var these = list.FindAll(a => a.group == g); if (these.Count == 0) continue;
            string title = g == Playground.Group.Happens ? "Make it happen to her" : g.ToString();
            Word(At(all, 36, y, Inner, 34), title, 24, Ink, thick: true, dark: false); Flat(At(all, 36, y + 38, Inner, 2), Hair); Flat(At(all, 36, y + 36, 40, 6), Fire); y += 56;
            // The skills with a picture stand in one row of four; everything else is a button with its name below.
            var pictures = these.FindAll(a => a.skill >= 0 && a.skill < 4);
            for (int i = 0; i < pictures.Count; i++)
            {
                var a = pictures[i]; const float step = (Inner + 10) / 4f; var r = At(all, 36 + i % 4 * step + (step - 130) / 2, y + i / 4 * 172, 120, 120); places["playact" + n++] = r; Flat(r, Color.white).Round(12);
                var s = k.skills[a.skill]; Late("play", Draw(At(r, 4, 4, 112, 112), null, new Rect(0, 0, 1, 1), Color.white).Round(10), k, "skill" + a.skill, () => OldSkill(s, 1));
                Word(At(r, -8, 124, 136, 30), a.name, (int)Mathf.Min(20, 20 * 134 / Wide(a.name, 20)), Ink, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(r, 0, 0, 120, 120), Clear), () => a.run()); Follow(r, null, null, a.can);
            }
            y += (pictures.Count + 3) / 4 * 172;
            var named = these.FindAll(a => a.skill < 0 || a.skill >= 4); int first = 0;
            // In a row as many as their names leave room for; the numbers of dummies stand by themselves.
            while (first < named.Count)
            {
                int across = named.Count - first >= 3 && named.GetRange(first, 3).TrueForAll(a => a.name.Length <= 12) ? 3 : Mathf.Min(2, named.Count - first); float wide = (Inner - (across - 1) * 10f) / across;
                for (int i = 0; i < across; i++) { var a = named[first + i]; Key(all, 36 + i * (wide + 10), y, wide, a.name, "playact" + n++, a.run, a.on, a.can); }
                first += across; y += 84;
            }
            y += 4;
        }
        all.sizeDelta = new Vector2(PanelW, Mathf.Max(y, view.sizeDelta.y)); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = all; push.viewport = view; push.horizontal = false; push.movementType = ScrollRect.MovementType.Clamped;
        static string Pace() => Playground.Speed > .9f ? "Speed 1x" : Playground.Speed > .4f ? "Speed 1/2" : "Speed 1/4";
        Key(side, 36, PanelH - 88, 168, Pace(), "playslow", () => Playground.Speed = Playground.Speed > .9f ? .5f : Playground.Speed > .4f ? .25f : 1, () => Playground.Speed < .9f, null, says: Pace);
        Key(side, 216, PanelH - 88, 168, "By herself", "playalone", () => Playground.Alone = !Playground.Alone, () => Playground.Alone, null);
        Key(side, 396, PanelH - 88, 168, "Reset", "playreset", () => { Fx.Paused = false; Playground.Reset(); }, null, null, true);
    }

    /// <summary>A round button of the panel. on: whether it shows as chosen now; can: whether it works now; says: a word that changes.</summary>
    void Key(Transform to, float x, float y, float w, string text, string name, Action act, Func<bool> on, Func<bool> can, bool main = false, Func<string> says = null)
    {
        const float h = 70; var r = At(to, x, y, w, h); places[name] = r; Flat(At(r, 1, 4, w - 2, h), new Color(.1f, .1f, .16f, .24f)).Capsule(h / 2).Soft(10); bool now = main || on != null && on();
        var plate = Flat(At(r, 0, 0, w, h), now ? Fire : Color.white).Capsule(h / 2); var word = Word(At(r, 0, 0, w, h), text, (int)Mathf.Min(27, 27 * (w - 24) / Wide(text, 27)), now ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
        Flat(At(r, 0, 0, w, h), A(Hair, .7f)).Capsule(h / 2).Line(1.5f); OnTap(Flat(At(r, 0, 0, w, h), Clear), act); Follow(r, plate, word, can, on, says);
    }
    void Follow(RectTransform r, Slab plate, Text word, Func<bool> can, Func<bool> on = null, Func<string> says = null)
    {
        if (can != null || on != null || says != null) lamps.Add(new Lamp { plate = plate, word = word, can = can, on = on, says = says, fade = can == null ? null : r.gameObject.AddComponent<CanvasGroup>() });
    }

    /// <summary>Every picture: the buttons follow what is so.</summary>
    void Lamps()
    {
        foreach (var l in lamps)
        {
            if (l.on != null) { var c = l.on() ? Fire : Color.white; if (l.plate.color != c) { l.plate.color = c; l.word.color = c == Fire ? Color.white : Ink; } }
            if (l.says != null) { var s = l.says(); if (l.word.text != s) l.word.text = s; }
            if (l.fade) { float a = l.can() ? 1 : .5f; if (l.fade.alpha != a) l.fade.alpha = a; }
        }
    }
}
