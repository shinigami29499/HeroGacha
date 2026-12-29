using System.Collections.Generic;
using UnityEngine;

/// <summary>The light that effects throw on the ground, the stones and the bodies (Pools in Light.hlsl). Whoever burns or shines lays its light anew for every picture, under a number of its own; a blow leaves one that fades.
/// Every light swells and fades softly, so that nothing flickers however many hit at once. How many are drawn is the level's (Quality); the strongest come first.</summary>
public static class Glows
{
    const int Most = 16, Kept = 40;
    class Lamp { public int who; public Vector3 at; public Color tone; public float reach, power, want, fade; }
    static readonly List<Lamp> all = new(Kept); static readonly Vector4[] places = new Vector4[Most], tones = new Vector4[Most];
    static readonly int Place = Shader.PropertyToID("_Glow"), Tone = Shader.PropertyToID("_GlowTone"), Number = Shader.PropertyToID("_Glows"); static int blows, given;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { all.Clear(); blows = 0; Shader.SetGlobalFloat(Number, 0); }

    /// <summary>Numbers for so many lights of somebody.</summary>
    public static int New(int count) { int first = given; given += count; return first; }

    /// <summary>A light that stands here in this picture. who: always the same number for the same light; reach: metres at which it has faded to a third; power: 1 is as bright as the fire of a bowl beside it.</summary>
    public static void Put(int who, Vector3 at, float reach, Color tone, float power)
    {
        if (Quality.Now.glows == 0 || power < .01f) return; Lamp l = null; foreach (var a in all) if (a.who == who) { l = a; break; }
        if (l == null) { if (all.Count >= Kept) return; all.Add(l = new Lamp { who = who }); }
        l.at = at; l.reach = reach; l.tone = tone; l.want = Mathf.Max(l.want, power); l.fade = 0;
    }

    /// <summary>The light of one blow: swells, and is gone after about this many seconds.</summary>
    public static void Flash(Vector3 at, float reach, Color tone, float power, float life)
    {
        if (Quality.Now.glows == 0) return; int who = -1 - blows++ % 12; Put(who, at, reach, tone, power); foreach (var l in all) if (l.who == who) l.fade = power / Mathf.Max(.15f, life);
    }

    /// <summary>Once a picture, by Fx.</summary>
    public static void Step(float dt)
    {
        int most = Mathf.Min(Most, Quality.Now.glows); if (most == 0) { if (all.Count > 0) all.Clear(); Shader.SetGlobalFloat(Number, 0); return; }
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var l = all[i]; l.power = Mathf.Lerp(l.power, l.want, 1 - Mathf.Exp(-(l.want > l.power ? 12 : 7) * dt)); l.want = l.fade > 0 ? Mathf.Max(0, l.want - l.fade * dt) : 0;
            if (l.power < .01f && l.want <= 0) all.RemoveAt(i);
        }
        all.Sort((a, b) => b.power.CompareTo(a.power)); int n = Mathf.Min(most, all.Count);
        // The weakest one that still fits fades towards the first that does not: no light jumps when they change places.
        float floor = all.Count > most ? all[most].power : 0;
        for (int i = 0; i < n; i++) { var l = all[i]; float p = l.power - floor; places[i] = new Vector4(l.at.x, l.at.y, l.at.z, 1 / Mathf.Max(.04f, l.reach * l.reach)); tones[i] = new Vector4(l.tone.r, l.tone.g, l.tone.b, 0) * p; }
        Shader.SetGlobalVectorArray(Place, places); Shader.SetGlobalVectorArray(Tone, tones); Shader.SetGlobalFloat(Number, n);
    }
}
