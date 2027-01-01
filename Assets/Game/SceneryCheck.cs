using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>"touch places": every place of the story (Scenery.cs) in a real fight: does its set stand, is the court away, is it all back afterwards; does a fight of a chapter come to its place and the endless fight stay on the court. Pictures in the folder of the run: near, from far away, and on the lightest and the best level of the picture.</summary>
public static class SceneryCheck
{
    static void Story(int chapter, bool on) { var t = typeof(StoryRun); t.GetProperty("Chapter").SetValue(null, chapter - 1); t.GetProperty("On").SetValue(null, on); }          // past the saved progress, which a check must not touch

    static bool Court { get { var s = GameObject.Find("Stage"); if (s) for (int i = 0; i < s.transform.childCount; i++) if (s.transform.GetChild(i).gameObject.activeSelf) return true; return false; } }

    static bool Stands(string id)
    {
        var s = Object.FindAnyObjectByType<Scenery>(); if (Scenery.Here != id || !s || Court) return false; int n = 0;          // land, court and back belong to every place; water, fire and small things only to some
        foreach (var r in s.GetComponentsInChildren<MeshRenderer>(true)) { if (!r.sharedMaterial || !r.sharedMaterial.shader.isSupported || r.GetComponent<MeshFilter>().sharedMesh.vertexCount == 0) return false; if (r.name is "land" or "court" or "back") n++; }
        return n == 3;
    }

    static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

    public static IEnumerator Run(StringWriter log, System.Func<string, IEnumerator> shot)
    {
        string Ok(bool good) => good ? "ok" : "WRONG"; int level = Quality.Held, sky = Weather.Kind; string only = "," + Scenery.Asked() + ",";
        foreach (string id in Scenery.Names)
        {
            if (only != ",," && !only.Contains("," + id + ",")) continue;
            // The weather of the menu is kept on the computer; only dry weather shows the light of the place.
            Weather.Set(0); Scenery.Held = id; Arena.Return(0); yield return Frames(200); log.WriteLine($"place {id}: {Ok(Stands(id))}, its own light {Ok(Weather.Own_ != null && Weather.Kind == 0)}"); yield return shot("place-" + id);
            CamDrag.Zoom = 1.6f; yield return Frames(90); yield return shot("place-" + id + "-far"); CamDrag.Zoom = 1; yield return Frames(40);
            foreach (int l in new[] { 0, Quality.Count - 1 }) { Quality.Hold(l); yield return Frames(45); yield return shot($"place-{id}-level{l}"); }
            Quality.Hold(level);
            foreach (int kind in new[] { 1, 3, 4 }) { Weather.Set(kind); yield return Frames(80); yield return shot($"place-{id}-weather{kind}"); }
            Weather.Set(0);
        }
        Scenery.Held = null; Arena.Return(0); yield return Frames(120); log.WriteLine($"the endless fight is on the court: {Ok(Scenery.Here == "" && Court && Weather.Own_ == null && !Object.FindAnyObjectByType<Scenery>())}"); yield return shot("place-court");
        foreach (var (chapter, id) in new[] { (1, "lin-village"), (2, "mountain-yard"), (3, ""), (14, "silver-city"), (31, "lamp-road"), (53, ""), (60, "vellamar-quay"), (74, "far-glade"), (80, "far-glade"), (82, "pale-shore"), (38, "white-vault"), (41, "gale-pass"), (43, ""), (46, "ice-valley"), (50, "gale-pass"), (64, "kiln"), (66, ""), (69, "kiln"), (102, "mountain-yard") })
        {
            Story(chapter, true); Arena.Return(0); yield return Frames(90); log.WriteLine($"the fight of chapter {chapter} is at \"{Scenery.Here}\": {Ok(id == "" ? Scenery.Here == "" && Court : Stands(id))}"); yield return shot("place-chapter-" + chapter);
        }
        Weather.Set(sky); Story(1, false); Arena.Return(0); yield return Frames(120); log.WriteLine($"after the story the court is back: {Ok(Scenery.Here == "" && Court)}");
    }
}
