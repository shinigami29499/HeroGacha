using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The saved teams on the Heroes screen and on the page before a fight (owner, 30 December 2026: "should add saved team selection"; ProgressTeams.cs): three small boards in the head of the page, each its number and the faces of its places.
/// The chosen one is dark. One tap chooses another.</summary>
public partial class Hud
{
    const float TeamsX = 380;          // right of the title of the page

    /// <summary>Makes the boards anew. holder reaches from TeamsX to where the head of the page is taken; chosen: what the page does after another team was taken.</summary>
    void TeamChips(RectTransform holder, System.Action chosen)
    {
        if (!holder) return; foreach (Transform old in holder) Destroy(old.gameObject);
        // Seven faces in one line only where each of them stays wide enough to be told apart; else in two lines, four and three, so that the faces do not become small (16:9 has room for little over half of one line).
        const float Gap = 14, High = 124, Number = 46, Rim = 8, Between = 4, Least_ = 52; int n = Progress.TeamsMost, all = Amounts.TeamMost; float room = (holder.sizeDelta.x - (n - 1) * Gap) / n;
        bool one_ = room >= Number + all * (Least_ + Between) + Rim; int across = one_ ? all : (all + 1) / 2, lines = (all + across - 1) / across; float wide = Mathf.Min(Number + across * ((one_ ? 68 : 72) + Between) + Rim, room), face = (wide - Number - Rim - (across - 1) * Between) / across, tall = (High - 2 * Rim - (lines - 1) * Between) / lines;
        for (int i = 0; i < n; i++)
        {
            int slot = i; bool on = slot == Progress.TeamAt; var faces = Faces_(Progress.SavedTeam(slot)); var cell = At(holder, slot * (wide + Gap), 0, wide, Finger); places["teamset" + slot] = cell;
            var r = At(cell, 0, (Finger - High) / 2, wide, High); Flat(At(r, 0, 5, wide, High), A(Shade, .2f)).Round(CornerM).Soft(14); Flat(At(r, 0, 0, wide, High), on ? Ink : Color.white).Round(CornerM);
            Word(At(r, 0, 0, Number, High), (slot + 1).ToString(), TextRow, on ? Color.white : Lead, TextAnchor.MiddleCenter, true, false);
            for (int p = 0; p < all; p++)
            {
                var at = At(r, Number + p % across * (face + Between), Rim + p / across * (tall + Between), face, tall);
                if (p < faces.Count) Draw(at, faces[p], Color.white).Round(8); else Flat(at, on ? new Color(1, 1, 1, .12f) : A(Hair, .5f)).Round(8);
            }
            OnTap(Flat(At(cell, 0, 0, wide, Finger), Clear), () => { if (Progress.ChooseTeam(slot)) { Sound.Play(Cue.HeroSet); chosen(); } });
        }
        // Who stands in a saved team, the two sisters of Evamor each with a face of their own (owner, 1 January 2027: "twin count as 2 hero").
        List<Pic> Faces_(Job?[] team)
        {
            var list = new List<Pic>(); if (team == null) return list;
            foreach (var j in team) if (j is { } job) { if (Amounts.Places(job) > 1) { list.Add(Sister(true, face / tall)); list.Add(Sister(false, face / tall)); } else list.Add(Portrait(Kit.Of(job), list.Count, face / tall, .72f)); }
            return list;
        }
    }
}
