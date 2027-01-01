using System;
using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>"touch views": the painted view of each of the first chapters on its screens (Views in HudScene.cs): the scene of chapters 1 to 13
/// (13 still stands at the court), the list with its shut cards, and the page of some chapters. On a save of the check's own.</summary>
public static class ViewCheck
{
    public static IEnumerator Run(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < 2.5f || Hud.Fading && Time.realtimeSinceStartup - t < 8) yield return null; }
        if (Progress.Folder == null) { log.WriteLine("views: no save of its own WRONG"); yield break; }
        Progress.Apart(Progress.Folder);
        Hud.ChapterBring(0); yield return Calm(); yield return shot("views-list");
        for (int i = 0; i < 12; i++) Progress.Mark("won", i);
        foreach (int c in new[] { 0, 2, 5, 10 })
        {
            Hud.ChapterBring(c); yield return Calm(); string s = touch("chapter" + c); yield return Calm();
            log.WriteLine($"views, the page of chapter {c + 1}, {s}: {(Hud.Page == "chapter" ? "ok" : "WRONG")}"); yield return shot("views-page-" + (c + 1));
        }
        for (int c = 0; c < 13; c++)
        {
            Hud.ShowScene(c, false); yield return Calm(); yield return new WaitForSecondsRealtime(1.5f);
            log.WriteLine($"views, the scene of chapter {c + 1}: {(Hud.Page == "scene" ? "ok" : "WRONG")}"); yield return shot("views-scene-" + (c + 1));
        }
        Hud.Open("home"); yield return Calm();
    }
}
