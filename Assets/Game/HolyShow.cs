using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>A gallery of Celeste's light without her skills: every effect once, on given heroes. Play() can be started from any check; the word "holy" in Logs/demo.txt starts it in the editor by itself, with pictures and numbers in Logs/holy.</summary>
public class HolyShow : MonoBehaviour
{
    /// <summary>The effects in their order, each with the seconds it needs.</summary>
    public static readonly (string name, float seconds)[] Parts = { ("bolt", 1.4f), ("third", 1.9f), ("sanctuary", 4.0f), ("screen", 1.4f), ("remedy", 4.4f), ("vow1", 1.7f), ("vow2", 1.7f), ("barrier", 3.4f), ("grace", 3.4f), ("return", 5.2f) };
    /// <summary>What plays now, and since when, for whoever takes pictures.</summary>
    public static string Now { get; private set; } public static float Since { get; private set; }

    /// <summary>Plays every effect once. healer: who casts; ally: who is healed, protected and at last falls and is called back; far: whom the bolt flies to; bright: only the three that shine most.</summary>
    public static IEnumerator Play(Hero healer, Hero ally, Fighter far, bool bright = false)
    {
        Holy.Ready();
        foreach (var (name, seconds) in Parts)
        {
            if (!healer || !ally || !far) yield break; if (bright && name is not ("sanctuary" or "vow2" or "return")) continue;
            if (name == "return")                     // the ally really falls first
            {
                Now = null; ally.Take(ally, new Fighter.Strike { damage = 99999, push = 1, freeze = .05f, heavy = true }, ally.transform.position + Vector3.up * .6f); for (float t = 0; t < 1.6f; t += Time.deltaTime) yield return null;
            }
            Now = name; Since = Time.time;
            switch (name)
            {
                case "bolt": Holy.Shoot(Holy.Lantern(healer), far); break;
                case "third": Holy.Third(ally); break;
                case "sanctuary": Holy.Sanctuary(healer, 3); Holy.Sanctuary(ally, 3); break;
                case "screen": Holy.Screen(healer); Holy.Screen(ally); break;
                case "remedy": Holy.Bless(ally, Celeste.RemedyTime, false); break;
                case "vow1": Holy.Vow(healer, 1); break;
                case "vow2": Holy.Vow(healer, 2); break;
                case "barrier": Holy.Barrier(ally, 2.6f, true, true); break;
                case "grace": Holy.Grace(ally, 2.6f); break;
                case "return": Holy.Return(ally, 2.4f, f => ((Hero)f).Rise(.5f, false)); break;
            }
            bool met = false; for (float t = 0; t < seconds; t += Time.deltaTime) { if (name == "sanctuary" && !met && t > 1.4f) { met = true; Holy.Met(ally, ally.transform.position + Vector3.right); } yield return null; }
        }
        Now = null;
    }

#if UNITY_EDITOR
    /// <summary>Before Autopilot looks for its word, so nothing has to be added there.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        const string word = "Logs/demo.txt"; if (!File.Exists(word) || File.ReadAllText(word).Trim() != "holy") return;
        File.Delete(word); Frames.Held = 60; var s = new GameObject("HolyShow").AddComponent<HolyShow>(); DontDestroyOnLoad(s.gameObject); s.StartCoroutine(s.Check());
    }

    /// <summary>All effects in the evening, then the brightest in snow and at night. In each: pictures, the greatest change of brightness between two pictures, draw calls and corners, garbage of the effects.</summary>
    IEnumerator Check()
    {
        const string folder = "Logs/holy"; Directory.CreateDirectory(folder); foreach (var old in Directory.GetFiles(folder)) File.Delete(old);
        var log = new StringBuilder(); int sky = Weather.Kind; Time.captureFramerate = 60; yield return null; yield return null;
        FindAnyObjectByType<Arena>().StopAllCoroutines(); foreach (var f in FindObjectsByType<Foe>()) f.gameObject.SetActive(false); Hero.Plain = true;
        while (Hero.Team.Count > 3) { var h = Hero.Team[^1]; Hero.Team.Remove(h); Destroy(h.gameObject); }          // three are enough: one casts, one is healed, one is the target
        var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        foreach (var (kind, name) in new[] { (0, "evening"), (3, "snow"), (4, "night") })
        {
            Weather.Set(kind); for (int f = 0; f < 90; f++) yield return null; if (Hero.Team.Count < 3) { log.AppendLine("WRONG: fewer than three heroes"); break; }
            // Quiet pictures first: what weather and fire change by themselves, and the draws without the effects.
            float last = -1, calm = 0, worst = 0, before = 0, at = 0; int draws = 0, most = 0, corners = 0; string part = null; float next = 0, sunny = 0;          // sunny: a cloud that comes over somebody makes the body darker, that is no fault of the effect
            for (int f = 0; f < 30; f++) { yield return end; float m = Mean(photo); if (last > 0) calm = Mathf.Max(calm, Mathf.Abs(m - last) / last); last = m; draws = Mathf.Max(draws, UnityEditor.UnityStats.drawCalls); yield return null; }
            bool over = false; IEnumerator Run() { yield return Play(Hero.Team[0], Hero.Team[1], Hero.Team[2], kind != 0); over = true; } StartCoroutine(Run());
            void Say() { if (part != null) log.AppendLine($"{name} {part}: greatest change of brightness between two pictures {worst * 100:0.00} % at {at:0.00} s {(worst <= .08f ? "ok" : "WRONG")} (without effects {calm * 100:0.00} %), draw calls {most} (without {draws}), corners {corners}, sun or moon on the ally {sunny * 100:0} to {Weather.Open(Hero.Team[1].transform.position) * 100:0} %"); worst = 0; most = corners = 0; }
            while (!over)
            {
                yield return end; float mean = Mean(photo), age = Time.time - Since; if (Now != part) { Say(); part = Now; next = 0; sunny = Weather.Open(Hero.Team[1].transform.position); }
                if (last > 0) { float d = Mathf.Abs(mean - last) / last; if (d > worst) { worst = d; at = age; } } last = mean; before = Mathf.Max(before, mean); most = Mathf.Max(most, UnityEditor.UnityStats.drawCalls); corners = Mathf.Max(corners, Holy.Corners);
                if (part != null && age >= next) { File.WriteAllBytes($"{folder}/{name}-{part}-{age * 1000:0000}.png", photo.EncodeToPNG()); next += part is "bolt" or "vow1" or "vow2" ? .1f : .2f; }
                yield return null;
            }
            Say(); log.AppendLine($"{name}: brightest picture {before:0} of 255, all heroes up {(Hero.Team.TrueForAll(h => h.Alive) ? "ok" : "WRONG")}"); File.WriteAllText(folder + "/log.txt", log.ToString());
        }
        // Garbage: all effects at once, without pictures being saved.
        if (Hero.Team.Count > 2)
        {
            Hero a = Hero.Team[0], b = Hero.Team[1]; Holy.Shoot(Holy.Lantern(a), b); Holy.Third(b); Holy.Sanctuary(a, 3); Holy.Sanctuary(b, 3); Holy.Vow(a, 1); Holy.Grace(b, 3); yield return null; yield return null;
            using var waste = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame"); long sum = 0, high = 0; for (int f = 0; f < 60; f++) { yield return null; sum += waste.LastValue; high = System.Math.Max(high, waste.LastValue); }
            log.AppendLine($"garbage of the whole game with all effects: {sum / 60} bytes a picture, at most {high}"); Holy.Clear(); sum = 0; for (int f = 0; f < 60; f++) { yield return null; sum += waste.LastValue; } log.AppendLine($"the same without effects: {sum / 60} bytes a picture");
        }
        Destroy(photo); Weather.Set(sky); Hero.Plain = false; Time.captureFramerate = 0; File.WriteAllText(folder + "/log.txt", log.ToString()); File.WriteAllText(folder + "/done.txt", "");
    }

    /// <summary>Mean brightness of the picture, 0..255. Only after WaitForEndOfFrame.</summary>
    static float Mean(Texture2D photo)
    {
        photo.ReadPixels(new Rect(0, 0, photo.width, photo.height), 0, 0); var px = photo.GetPixelData<byte>(0); float sum = 0; int n = 0, wide = px.Length / photo.height;
        for (int y = 4; y < photo.height; y += 9) for (int x = 4 + y % 7; x < photo.width; x += 9) { int i = y * wide + x * 3; sum += .3f * px[i] + .59f * px[i + 1] + .11f * px[i + 2]; n++; }
        return sum / n;
    }
#endif
}
