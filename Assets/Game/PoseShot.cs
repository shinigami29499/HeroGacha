#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Temporary, not for joining: pictures of the six new blow poses in the running game. Write Logs/poses.txt, then start play; the pictures go to Logs/poses.</summary>
public class PoseShot : MonoBehaviour
{
    const string Word = "Logs/poses.txt", Folder = "Logs/poses";

    [RuntimeInitializeOnLoadMethod]
    static void Begin()
    {
        if (!File.Exists(Word)) return; File.Delete(Word);
        var go = new GameObject("PoseShot"); DontDestroyOnLoad(go); go.AddComponent<PoseShot>().StartCoroutine(go.GetComponent<PoseShot>().Run());
    }

    IEnumerator Run()
    {
        Directory.CreateDirectory(Folder); foreach (var old in Directory.GetFiles(Folder)) File.Delete(old);
        Application.runInBackground = true; Time.captureFramerate = 60;
        var log = new System.Text.StringBuilder();
        foreach (var (job, names) in new[] { (Job.Warrior, new[] { "coverfist", "evadeblow", "dragon", "dragonbare" }), (Job.Healer, new[] { "shoot2", "sanctuary", "rebirth" }) })
            foreach (var name in names)
            {
                for (int i = 0; i < 60; i++) yield return null;
                Playground.Enter(job);                                  // the scene starts again: every pose from the same place
                for (int i = 0; i < 100; i++) yield return null;
                var hero = Hero.Team.Count > 0 ? Hero.Team[0] : null;
                if (!hero || hero.job != job) { log.AppendLine($"{name}: no hero"); continue; }
                Foe foe = null; foreach (var f in FindObjectsByType<Foe>(FindObjectsSortMode.None)) if (f.Alive && (!foe || (f.transform.position - hero.transform.position).sqrMagnitude < (foe.transform.position - hero.transform.position).sqrMagnitude)) foe = f;
                foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) c.enabled = false;          // the screen of the playground would cover her
                var hips = hero.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips);
                hero.PoseShot_(name, foe);
                var end = new WaitForEndOfFrame(); int after = 0, n = 0;
                for (; n < 240 && after < 12; n++)
                {
                    yield return end;
                    if (!hero.Engrossed) after++;
                    if (n % 3 != 0) continue;
                    var cam = Camera.main; var at = cam.WorldToScreenPoint(hips.position);
                    int h = (int)(Screen.height * (name.StartsWith("dragon") ? .72f : .50f)), x = Mathf.Clamp((int)at.x - h / 2, 0, Screen.width - h), y = Mathf.Clamp((int)at.y - h / 2, 0, Screen.height - h);
                    var t = new Texture2D(h, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(x, y, h, h), 0, 0);
                    File.WriteAllBytes($"{Folder}/{name}-{n:000}.png", t.EncodeToPNG()); Destroy(t);
                }
                log.AppendLine($"{name}: {n} frames, showing {hero.Showing}");
                File.WriteAllText(Folder + "/progress.txt", log.ToString());
            }
        Time.captureFramerate = 0;
        File.WriteAllText(Folder + "/done.txt", log.ToString());
    }
}

public partial class Hero
{
    /// <summary>Temporary, for PoseShot: one blow with the new pose, whatever the rules for using it say.</summary>
    public void PoseShot_(string name, Fighter foe)
    {
        Cancel();
        switch (name)
        {
            case "coverfist": Attack(Punch, foe); break;
            case "evadeblow": Attack(Point, foe); break;
            case "dragon": Cast(foe); break;
            case "dragonbare": var bare = Slam; bare.art = Art.None; bare.hop = 0; Attack(bare, foe); break;          // the pose alone, without the leap and its fire
            case "shoot2": var shot = Shoot_; shot.pose = "shoot2"; Attack(shot, foe); break;
            case "sanctuary": Attack(Lift, foe); break;
            case "rebirth": Attack(Calls_, foe); break;
        }
    }
}
#endif
