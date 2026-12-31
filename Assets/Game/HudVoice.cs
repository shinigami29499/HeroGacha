using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>What the heroes call out in the fight (Voice.cs says who and when, Resources/voices.txt has the story lead's words). With an ultimate the line stands on its banner; everything else comes on a small strip at the same place, so there is never one more box. A hero of two bodies answers herself: " | " parts the two halves. The strip shows one after the other, each with her own name; the banner, which is short, shows them in two rows.</summary>
public partial class Hud
{
    const float SaysFor = 2.6f, HalfFor = 1.8f; const string Parted = " | "; static Dictionary<string, List<string>> voices; readonly Dictionary<string, int> turns = new();
    RectTransform says; CanvasGroup saysFade; Slab saysPlate; Text saysWho, saysLine; float saysAt = -9, greatAt = -9; Hero greatBy; string greatLine; (string who, string line)? saysNext;

    /// <summary>The next line of this hero for this moment, by turns; null if there is none.</summary>
    string Line_(string hero, Voice.Kind kind)
    {
        if (voices == null)
        {
            voices = new(); string who = ""; foreach (var raw in (Resources.Load<TextAsset>("voices") is { } file ? file.text : "").Split('\n'))
            {
                var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue; if (line.StartsWith("# ")) { who = line[2..]; continue; }
                int at = line.IndexOf('='); if (at < 0) continue; string key = who + " " + line[..at].Trim(); if (!voices.TryGetValue(key, out var all_)) voices[key] = all_ = new(); all_.Add(line[(at + 1)..].Trim());
            }
        }
        string want = hero + " " + kind.ToString().ToLowerInvariant(); if (!voices.TryGetValue(want, out var all)) return null; int n = turns.GetValueOrDefault(want); turns[want] = n + 1; return all[n % all.Count];
    }

    void Spoke(Hero h, Voice.Kind kind)
    {
        if (Line_(h.Kit.hero, kind) is not { } line) return; if (kind is Voice.Kind.Ultimate or Voice.Kind.Ultimate2 or Voice.Kind.Veil or Voice.Kind.Call) { greatBy = h; greatLine = line.Replace(Parted, "\n"); greatAt = Time.unscaledTime; return; }
        if (!says)
        {
            says = Box(fight, Vector2.zero, 64, CallLow + 10, 600, 64, Vector2.zero); saysFade = says.gameObject.AddComponent<CanvasGroup>(); saysPlate = Flat(At(says, 0, 0, 600, 64), A(Night, .82f)).Cut(8); Flat(At(says, 0, 0, 6, 64), Gold);
            saysWho = Word(At(says, 26, 0, 200, 64), "", TextNote, Gold, thick: true); saysLine = Word(At(says, 26, 0, 600, 64), "", TextNote, White);
        }
        int cut = line.IndexOf(Parted); var (first, second) = h.Kit.hero == "Evamor" ? ("Eva", "Mor") : (h.Kit.hero, h.Kit.hero); saysNext = cut < 0 ? null : (second, line[(cut + Parted.Length)..]); Say_(cut < 0 ? h.Kit.hero : first, cut < 0 ? line : line[..cut]);
    }

    void Say_(string who, string line)
    {
        float name = Wide(who, 25) + 20; saysWho.text = who; saysLine.text = line; saysLine.rectTransform.anchoredPosition = new Vector2(26 + name, 0); saysPlate.rectTransform.sizeDelta = new Vector2(26 + name + Wide(line, 30) + 30, 64); saysAt = Time.unscaledTime; saysFade.alpha = 0; says.gameObject.SetActive(true);
    }

    /// <summary>The line on the banner of the ultimate that has just begun, null for none.</summary>
    string Greatest(Hero h) => greatBy && (greatBy == h || greatBy.Twin == h) && Time.unscaledTime - greatAt < .4f ? greatLine : null;

    void Says(float dt)
    {
        if (!says || !says.gameObject.activeSelf) return; if (saysNext is { } next && Time.unscaledTime - saysAt > HalfFor) { saysNext = null; Say_(next.who, next.line); }
        bool on = Time.unscaledTime - saysAt < SaysFor && !call.gameObject.activeSelf; saysFade.alpha = Mathf.MoveTowards(saysFade.alpha, on ? 1 : 0, dt * 7); if (!on && saysFade.alpha <= 0) says.gameObject.SetActive(false);
    }
}
