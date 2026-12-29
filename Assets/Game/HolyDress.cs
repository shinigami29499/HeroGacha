using System.Collections.Generic;
using UnityEngine;

/// <summary>While Celeste.OwnBody is off, Celestia wears Lin's body in white and gold, with pale hair and violet eyes. The model, its prefab and its materials stay as they are: she gets copies with another palette (Tools/celeste_dress.py), the same ones for every Celeste.</summary>
public static class HolyDress
{
    static readonly Dictionary<Material, Material> sewn = new();

    public static void Wear(Component who)
    {
        foreach (var r in who.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { var all = r.sharedMaterials; for (int i = 0; i < all.Length; i++) if (all[i]) all[i] = Sewn(all[i]); r.sharedMaterials = all; }
    }

    static Material Sewn(Material old)
    {
        if (sewn.TryGetValue(old, out var m) && m) return m; string name = old.name; bool hair = name.Contains("Red_HAIR"), cloth = name.Contains("Red_CLOTH"), iris = name.Contains("EyeIris"), brow = name.Contains("FaceBrow"); if (!hair && !cloth && !iris && !brow) return old;
        m = new Material(old) { name = name + " (Celeste)", hideFlags = HideFlags.DontSave };
        if (hair || cloth) { var palette = Resources.Load<Texture>("celeste"); if (palette) m.SetTexture("_BaseMap", palette); else Debug.LogError("celeste.png is missing in Assets/Game/Resources"); }
        if (cloth) { m.SetColor("_Tint", new Color(.94f, 1, 1.14f)); m.SetColor("_Shade", new Color(.62f, .64f, .84f)); }          // Lin's dark cloth is lifted, white must not be; a little blue, or the warm light turns it into skin
        if (hair) m.SetColor("_Shade", new Color(.74f, .60f, .60f));
        if (iris || brow) { var tone = iris ? new Color(.86f, .46f, .92f) : new Color(.66f, .50f, .34f); m.SetFloat("_Grade", 1); m.SetColor("_Accent", tone); m.SetColor("_Plain", iris ? Color.white : tone); }
        sewn[old] = m; return m;
    }
}
