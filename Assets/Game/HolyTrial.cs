#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

/// <summary>Only for checks: how far the team gets with Celeste and how far five Lins get, in the real game with everything on automatic. The word "balance" in Logs/demo.txt starts it in the editor; Logs/balance/log.txt grows with every game, done.txt comes at the end.
/// Both teams take turns. The first rounds are left out, because nobody is hurt in them. Nothing is drawn, so it runs as fast as the computer can.</summary>
public class HolyTrial : MonoBehaviour
{
    const string Folder = "Logs/balance"; const int Games = 8, First = 5, Last = 40; const float Longest = 25 * 60;          // games of each team; round they begin with; round at which a team counts as immortal; seconds of real time after which no new game begins

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        const string word = "Logs/demo.txt"; Arena.Lins = false; if (!Application.isEditor || !File.Exists(word) || File.ReadAllText(word).Trim() != "balance") return;
        File.Delete(word); Frames.Held = 60; var t = new GameObject("HolyTrial").AddComponent<HolyTrial>(); DontDestroyOnLoad(t.gameObject); t.StartCoroutine(t.Play());
    }

    IEnumerator Play()
    {
        Directory.CreateDirectory(Folder); File.Delete(Folder + "/done.txt"); File.WriteAllText(Folder + "/log.txt", ""); yield return null; yield return null;
        int best = Arena.Best, sky = Weather.Kind, sync = QualitySettings.vSyncCount; bool auto = Hero.Auto, words = Texts.Words, numbers = Texts.Numbers; float speed = Fx.Speed; var saved = Formation.Saved(); var ends = new[] { new List<int>(), new List<int>() }; float real = Time.realtimeSinceStartup; var log = new StringBuilder();
        QualitySettings.vSyncCount = 0; Hero.Auto = true; Hero.Plain = false; Texts.Words = Texts.Numbers = false; Fx.Speed = 1; Time.captureFramerate = 30; Weather.Set(0); Formation.Restore(new int[5]);
        for (int n = 0; n < Games * 2 && Time.realtimeSinceStartup - real < Longest; n++)
        {
            int side = n % 2; Arena.Lins = side == 1; Arena.Restart(); for (int i = 0; i < 6; i++) yield return null; if (Camera.main) Camera.main.cullingMask = 0; Arena.Jump(First);
            int thirds = Hero.Thirds, havens = Hero.Havens, vows = Hero.Vows, returns = Hero.Returns, graces = Hero.Graces, falls = 0, first = 0; float began = Time.time, healed = 0; var down = new HashSet<Hero>(); foreach (var h in Hero.Team) h.Got += v => healed += v;
            while (!Hero.Beaten && Arena.Round < Last)
            {
                foreach (var h in Hero.Team) if (!h.Alive) { if (down.Add(h)) { falls++; if (first == 0) first = Arena.Round; } } else down.Remove(h); yield return null;
            }
            ends[side].Add(Arena.Round); log.AppendLine($"{(side == 0 ? "with Celeste" : "five Lins   ")} game {n / 2 + 1}: fell in round {Arena.Round}{(Arena.Round >= Last ? " (stopped, still standing)" : "")}, first hero down in round {first}, {falls} falls, {healed:0} health won back, {Time.time - began:0} s of play{(side == 0 ? $"; Third Light {Hero.Thirds - thirds}, Sanctuary {Hero.Havens - havens}, vow {Hero.Vows - vows}, called back {Hero.Returns - returns}, healed by it {Hero.Graces - graces}" : "")}");
            File.WriteAllText(Folder + "/log.txt", log.ToString());
        }
        if (ends[0].Count > 1 && ends[1].Count > 1)
        {
            // The mean of a few games is uncertain: +- is its standard error.
            (double mean, double off) Of(List<int> all) { double m = all.Average(); return (m, System.Math.Sqrt(all.Sum(x => (x - m) * (x - m)) / (all.Count - 1) / all.Count)); } var a = Of(ends[0]); var b = Of(ends[1]); double more = a.mean - b.mean, off = System.Math.Sqrt(a.off * a.off + b.off * b.off);
            log.AppendLine($"with Celeste round {a.mean:0.0} +- {a.off:0.0}, five Lins round {b.mean:0.0} +- {b.off:0.0}: {more:+0.0;-0.0} rounds +- {off:0.0} (wanted: one or two further) {(more + off < 1 ? "TOO WEAK" : more - off > 2 ? "TOO STRONG" : "ok, as far as so few games can tell")}");
        }
        Arena.Lins = false; Formation.Restore(saved); Texts.Words = words; Texts.Numbers = numbers; Fx.Speed = speed; Hud.SetAuto(auto); Weather.Set(sky); QualitySettings.vSyncCount = sync; Time.captureFramerate = 0; Arena.Restart(); for (int i = 0; i < 6; i++) yield return null; Arena.Forget(best);
        File.WriteAllText(Folder + "/log.txt", log.ToString()); File.WriteAllText(Folder + "/done.txt", "");
    }
}
#endif
