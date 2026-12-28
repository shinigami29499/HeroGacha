using System.Linq;
using UnityEngine;

/// <summary>Moves her face: anger, shout, pain, joy, blinking. The shapes come with the model (VRoid expressions, kept by Tools/make_red.py).</summary>
public class Mood : MonoBehaviour
{
    enum Part { Close, EyeAngry, EyeJoy, EyeSorrow, EyeWide, NoIris, NoLight, BrowAngry, BrowJoy, BrowSorrow, BrowUp, A, I, O, MouthAngry, MouthJoy, MouthSorrow }
    static readonly string[] Names =
    {
        "EYE_Close", "EYE_Angry", "EYE_Joy", "EYE_Sorrow", "EYE_Surprised", "EYE_Iris_Hide", "EYE_Highlight_Hide", "BRW_Angry", "BRW_Joy", "BRW_Sorrow", "BRW_Surprised",
        "MTH_A", "MTH_I", "MTH_O", "MTH_Angry", "MTH_Joy", "MTH_Sorrow",
    };

    SkinnedMeshRenderer skin; Fighter fighter;
    readonly int[] shape = new int[Names.Length];
    readonly float[] want = new float[Names.Length], now = new float[Names.Length], shown = new float[Names.Length];
    float blink = 1, since; Fighter.Mind mind;

    static readonly int Line = Shader.PropertyToID("_Line");

    /// <summary>The outline pass of a material without a line throws every pixel away (Toon.shader, clip): switched off it is one draw less for each, and the picture is the same. The eight parts of a face have none.</summary>
    void Unlined()
    {
        foreach (var s in GetComponentsInChildren<SkinnedMeshRenderer>(true)) foreach (var m in s.sharedMaterials) if (m && m.HasProperty(Line) && m.GetFloat(Line) < .01f) m.SetShaderPassEnabled("SRPDefaultUnlit", false);
    }

    void Start()
    {
        Unlined(); fighter = GetComponent<Fighter>();
        string Of(Mesh m, string name) => Enumerable.Range(0, m.blendShapeCount).Select(m.GetBlendShapeName).FirstOrDefault(n => n.EndsWith(name));
        skin = GetComponentsInChildren<SkinnedMeshRenderer>().FirstOrDefault(s => Of(s.sharedMesh, Names[0]) != null);
        if (!skin || !fighter) { enabled = false; return; }
        for (int i = 0; i < Names.Length; i++) shape[i] = Of(skin.sharedMesh, Names[i]) is { } n ? skin.sharedMesh.GetBlendShapeIndex(n) : -1;
    }

    // One for each count, not "params": that made a new list for every face of every picture.
    void Set((Part part, float share) one) => want[(int)one.part] = one.share;
    void Set((Part, float) a, (Part, float) b) { Set(a); Set(b); }
    void Set((Part, float) a, (Part, float) b, (Part, float) c) { Set(a, b); Set(c); }
    void Set((Part, float) a, (Part, float) b, (Part, float) c, (Part, float) d) { Set(a, b); Set(c, d); }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (fighter.Feels != mind) { mind = fighter.Feels; since = 0; }
        since += dt;
        System.Array.Clear(want, 0, want.Length);
        float breath = .5f + .5f * Mathf.Sin(Time.time * 9);
        switch (mind)
        {
            case Fighter.Mind.Calm: Set((Part.BrowJoy, .4f), (Part.MouthJoy, .45f)); break;
            case Fighter.Mind.Ready: Set((Part.BrowAngry, .6f), (Part.EyeAngry, .45f), (Part.MouthAngry, .3f)); break;
            case Fighter.Mind.Run: Set((Part.BrowAngry, .8f), (Part.EyeAngry, .5f), (Part.A, .12f + .2f * breath)); break;
            case Fighter.Mind.Aim: Set((Part.BrowAngry, 1), (Part.EyeAngry, .9f), (Part.I, .45f)); break;
            case Fighter.Mind.Shout: Set((Part.BrowAngry, 1.1f), (Part.EyeAngry, 1), (Part.A, fighter.Loud ? 1.1f : .7f)); break;
            case Fighter.Mind.Clench: Set((Part.BrowAngry, 1), (Part.EyeAngry, .8f), (Part.I, .7f)); break;
            case Fighter.Mind.Dodge: Set((Part.BrowUp, .6f), (Part.EyeWide, .5f), (Part.O, .4f)); break;
            case Fighter.Mind.Sly: Set((Part.BrowAngry, .8f), (Part.EyeAngry, .5f), (Part.MouthJoy, 1)); break;
            case Fighter.Mind.Joy: Set((Part.BrowJoy, 1), (Part.EyeJoy, 1), (Part.MouthJoy, 1), (Part.A, .3f)); break;
            // First a cry with the eyes shut, then clenched teeth.
            case Fighter.Mind.Pain: Set((Part.BrowSorrow, 1), (Part.Close, since < .3f ? 1 : .35f), (Part.A, since < .3f ? .9f : 0), (Part.I, since < .3f ? 0 : .8f)); break;
            case Fighter.Mind.Gone: Set((Part.BrowSorrow, .7f), (Part.Close, 1), (Part.A, .25f)); break;
        }
        blink -= dt;
        if (blink < 0 && mind is Fighter.Mind.Calm or Fighter.Mind.Ready or Fighter.Mind.Run) want[(int)Part.Close] = 1;
        if (blink < -.09f) blink = Random.value < .2f ? .12f : Random.Range(1.6f, 4.2f);
        float shut = Mathf.Max(want[(int)Part.Close], want[(int)Part.EyeJoy]);
        // Closed lids: the iris is drawn a little in front, so it has to go.
        if (now[(int)Part.Close] > .7f || now[(int)Part.EyeJoy] > .7f) { now[(int)Part.NoIris] = now[(int)Part.NoLight] = want[(int)Part.NoIris] = want[(int)Part.NoLight] = 1; }
        else if (shut < .5f) now[(int)Part.NoIris] = now[(int)Part.NoLight] = 0;
        float quick = 1 - Mathf.Exp(-(mind is Fighter.Mind.Shout or Fighter.Mind.Pain || blink < 0 ? 45 : 16) * Time.unscaledDeltaTime);
        for (int i = 0; i < shape.Length; i++)
        {
            now[i] = Mathf.Lerp(now[i], want[i], quick);
            if (shape[i] < 0 || Mathf.Abs(now[i] - shown[i]) < .004f) continue;
            shown[i] = now[i]; skin.SetBlendShapeWeight(shape[i], now[i] * 100);
        }
    }
}
