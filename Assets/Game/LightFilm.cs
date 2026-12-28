#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>Only for looking: the film of FilmCheck in a chosen weather, command "film weather night Attack 1,Dome breaks" (evening, rain, thunder, snow, night). The pictures go to Logs/film-night and so on.
/// It takes the command before Autopilot looks for it, so nothing had to be added there.</summary>
public class LightFilm : MonoBehaviour
{
#if UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        const string file = "Logs/demo.txt", start = "film weather "; if (!File.Exists(file)) return; string word = File.ReadAllText(file).Trim(); if (!word.StartsWith(start)) return;
        var rest = word.Substring(start.Length).Split(new[] { ' ' }, 2); int kind = System.Array.FindIndex(Weather.Names, n => n.Equals(rest[0], System.StringComparison.OrdinalIgnoreCase)); if (kind < 0) return; File.Delete(file);
        var only = rest.Length < 2 ? new string[0] : rest[1].Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
        Frames.Held = 60; Frames.Apply(); var a = new GameObject("LightFilm").AddComponent<LightFilm>(); DontDestroyOnLoad(a.gameObject); a.StartCoroutine(a.Run(kind, only));
    }

    IEnumerator Run(int kind, string[] only)
    {
        yield return null; yield return null;
        var film = FilmCheck.Run("Logs/film-" + Weather.Names[kind].ToLowerInvariant(), only);
        if (!film.MoveNext()) yield break; Weather.Set(kind); Weather.Hold();          // FilmCheck begins in the evening, so this comes after its first step; the clouds are the same in every run
        do yield return film.Current; while (film.MoveNext());
        Weather.Free();
    }
#endif
}
#endif
