using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The playground as the screen sees it (owner, 27 December 2026: every hero can be tried with all skills, moves and mechanics against dummies). The fight side fills this in; while Enter is null the menu has no way there.
/// Enter: from now on only this hero and the dummies, nobody falls for good, no rounds, no rewards, the best round stays; called again for another hero. The scene is not loaded anew. Leave: back to the normal game.
/// Acts: everything that can be asked of this hero, one button each, under the heading "group", in the order given. A new hero needs only its entries here.</summary>
public static class Drill
{
    /// <summary>skill: the place of its picture in Kit.skills, below 0 a button with the name. on: whether the button is lit, null if it never is.</summary>
    public class Act { public string group, name; public int skill = -1; public Action run; public Func<bool> on; }
    public static Action<Job> Enter; public static Action Leave, Reset; public static Action<bool> Slow;
    public static Func<Job, List<Act>> Acts;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { Enter = null; Leave = Reset = null; Slow = null; Acts = null; }          // the editor keeps them from the last run
}

/// <summary>The playground: the running fight stays in sight, the hero is chosen at the top, everything to try stands in a panel at the right.</summary>
public partial class Hud
{
    const float PanelW = 600, PanelH = 1032, Inner = 528;
    RectTransform play; Job tried = Job.Warrior; bool slowed; readonly List<(Slab plate, Text word, Func<bool> on, bool was)> lamps = new();

    /// <summary>Into the playground with this hero.</summary>
    void Try(Job job) { tried = job; Drill.Enter?.Invoke(job); Ease(false); Open("play"); Playground(); }
    void Ease(bool slow) { slowed = slow; Drill.Slow?.Invoke(slow); }
    void Quit() { Ease(false); Drill.Leave?.Invoke(); Open(""); }

    void Playground()
    {
        Forget("play", ref play); lamps.Clear(); play = Whole(pages, "Playground"); var k = Kit.Of(tried);
        // Upper left: the way back and who is tried.
        var head = Box(play, Corner, 0, 0, 1000, 130, Corner); var back = At(head, 40, 28, 118, 64); places["playback"] = back; Flat(back, Ink).Cut(12); Sign(At(back, 40, 13, 38, 38), "back", White); OnTap(Flat(At(back, -16, -20, 150, 104), Clear), Quit);
        Word(At(head, 184, 28, 280, 64), "Playground", 40, White, thick: true); float x = 470;
        foreach (var job in Everybody())
        {
            var f = At(head, x, 16, 92, 92); x += 104; places["play" + job] = f; bool mine = job == tried; Flat(f, mine ? Fire : Color.white).Cut(10);
            Draw(At(f, 5, 5, 82, 82), Portrait(Kit.Of(job), 0, 1, .8f), mine ? Color.white : new Color(.7f, .7f, .72f)).Round(8); var j = job; OnTap(Flat(At(f, 0, 0, 92, 92), Clear), () => { if (j != tried) Try(j); });
        }
        // The panel at the right.
        var side = Box(play, new Vector2(1, .5f), -40, 0, PanelW, PanelH, new Vector2(1, .5f)); side.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.height / 1080);
        var sheet = Flat(At(side, 0, 0, PanelW, PanelH), A(Paper, .96f)).Round(14); sheet.raycastTarget = true;          // a finger on the panel moves neither the hero nor the camera
        Flat(At(side, 12, 12, PanelW - 24, 70), Ink).Round(10); Word(At(side, 36, 12, Inner, 70), k.hero + "  ·  " + k.Name, 32, Color.white, thick: true, dark: false);
        const float top = 96, foot = 100; var view = At(side, 0, top, PanelW, PanelH - top - foot); view.gameObject.AddComponent<RectMask2D>(); Flat(view, Clear).raycastTarget = true; var all = At(view, 0, 0, PanelW, PanelH - top - foot);
        var list = Drill.Acts?.Invoke(tried) ?? new List<Drill.Act>(); var groups = new List<string>(); foreach (var a in list) if (!groups.Contains(a.group)) groups.Add(a.group);
        float y = 8; int n = 0;
        foreach (var g in groups)
        {
            Word(At(all, 36, y, Inner, 34), g, 24, Ink, thick: true, dark: false); Flat(At(all, 36, y + 38, Inner, 2), Hair); Flat(At(all, 36, y + 36, 40, 6), Fire); y += 56;
            var these = list.FindAll(a => a.group == g); bool pictures = these.TrueForAll(a => a.skill >= 0); int across = pictures || these.Count == 4 && these.TrueForAll(a => a.name.Length <= 8) ? 4 : these.Count % 2 == 0 && these.Count <= 4 ? 2 : 3;
            float step = (Inner + 10) / across, high = pictures ? 172 : 84;
            for (int i = 0; i < these.Count; i++)
            {
                var a = these[i]; float left = 36 + i % across * step, up = y + i / across * high;
                if (pictures) { var r = At(all, left + (step - 10 - 120) / 2, up, 120, 120); places["playact" + n++] = r; Flat(r, Color.white).Round(12); var s = k.skills[a.skill]; Late("play", Draw(At(r, 4, 4, 112, 112), null, new Rect(0, 0, 1, 1), Color.white).Round(10), k, "skill" + a.skill, () => OldSkill(s, 1)); Word(At(r, -8, 124, 136, 30), a.name, (int)Mathf.Min(20, 20 * 134 / Wide(a.name, 20)), Ink, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(r, 0, 0, 120, 120), Clear), () => a.run?.Invoke()); }
                else Key(all, left, up, step - 10, a.name, "playact" + n++, () => a.run?.Invoke(), a.on);
            }
            y += (these.Count + across - 1) / across * high + 4;
        }
        all.sizeDelta = new Vector2(PanelW, Mathf.Max(y, view.sizeDelta.y)); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = all; push.viewport = view; push.horizontal = false; push.movementType = ScrollRect.MovementType.Clamped;
        Key(side, 36, PanelH - 88, 258, "Slow motion", "playslow", () => Ease(!slowed), () => slowed); Key(side, 306, PanelH - 88, 258, "Reset", "playreset", () => Drill.Reset?.Invoke(), null, true);
    }

    /// <summary>A round button of the panel. lit: whether it shows as chosen now.</summary>
    void Key(Transform on, float x, float y, float w, string text, string name, Action act, Func<bool> lit, bool main = false)
    {
        const float h = 70; var r = At(on, x, y, w, h); places[name] = r; Flat(At(r, 1, 4, w - 2, h), new Color(.1f, .1f, .16f, .24f)).Capsule(h / 2).Soft(10); bool now = main || lit != null && lit();
        var plate = Flat(At(r, 0, 0, w, h), now ? Fire : Color.white).Capsule(h / 2); var word = Word(At(r, 0, 0, w, h), text, (int)Mathf.Min(27, 27 * (w - 24) / Wide(text, 27)), now ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
        if (!now) Flat(At(r, 0, 0, w, h), A(Hair, .7f)).Capsule(h / 2).Line(1.5f); var tap = Flat(At(r, 0, 0, w, h), Clear); OnTap(tap, act); if (lit != null) lamps.Add((plate, word, lit, now));
    }

    /// <summary>Every picture: the lit buttons follow what is so.</summary>
    void Lamps()
    {
        for (int i = 0; i < lamps.Count; i++) { var l = lamps[i]; bool on = l.on(); if (on == l.was) continue; l.plate.color = on ? Fire : Color.white; l.word.color = on ? Color.white : Ink; lamps[i] = (l.plate, l.word, l.on, on); }
    }
}
