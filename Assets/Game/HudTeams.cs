using UnityEngine;
using UnityEngine.UI;

/// <summary>The saved teams on the Heroes screen and on the page before a fight (owner, 30 December 2026: "should add saved team selection"; ProgressTeams.cs): three small boards in the head of the page, each its number and the five faces.
/// The chosen one is dark. One tap chooses another.</summary>
public partial class Hud
{
    const float TeamsX = 380;          // right of the title of the page

    /// <summary>Makes the boards anew. holder reaches from TeamsX to where the head of the page is taken; chosen: what the page does after another team was taken.</summary>
    void TeamChips(RectTransform holder, System.Action chosen)
    {
        if (!holder) return; foreach (Transform old in holder) Destroy(old.gameObject);
        const float Gap = 14, High = 116; int n = Progress.TeamsMost; float wide = Mathf.Min(330, (holder.sizeDelta.x - (n - 1) * Gap) / n), face = (wide - 56 - 4 * 4) / Amounts.Team.Length;
        for (int i = 0; i < n; i++)
        {
            int slot = i; bool on = slot == Progress.TeamAt; var team = Progress.SavedTeam(slot); var cell = At(holder, slot * (wide + Gap), 0, wide, Finger); places["teamset" + slot] = cell;
            var r = At(cell, 0, 24, wide, High); Flat(At(r, 0, 5, wide, High), new Color(.1f, .1f, .18f, .2f)).Round(18).Soft(14); Flat(At(r, 0, 0, wide, High), on ? Ink : Color.white).Round(18);
            Word(At(r, 0, 0, 46, High), (slot + 1).ToString(), 40, on ? Color.white : Lead, TextAnchor.MiddleCenter, true, false);
            for (int p = 0; p < Amounts.Team.Length; p++)
            {
                var at = At(r, 46 + p * (face + 4), 14, face, High - 28);
                if (team?[p] is { } job) Draw(at, Portrait(Kit.Of(job), p, face / (High - 28), .72f), Color.white).Round(8); else Flat(at, on ? new Color(1, 1, 1, .12f) : A(Hair, .5f)).Round(8);
            }
            OnTap(Flat(At(cell, 0, 0, wide, Finger), Clear), () => { if (Progress.ChooseTeam(slot)) { Sound.Play(Cue.HeroSet); chosen(); } });
        }
    }
}
