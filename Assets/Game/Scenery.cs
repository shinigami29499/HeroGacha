using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>The place a fight of Story mode is in: a set of modelled things (Tools/scenery builds them in Blender), a picture of the ground, its light and its air. A chapter without a place of its own, and every fight outside the story, keeps the court of the scene.
/// Nothing here is in the scene: a set is read from Resources/Scenery when a field begins, so a new place needs no new build of the scene. Only looks: no rule asks for the place.</summary>
public class Scenery : MonoBehaviour
{
    class Place
    {
        /// <summary>id: as in Design/backgrounds/places.json; set: the file of the modelled things; chapters: as counted there, the first is 1.</summary>
        public string id, set; public int[] chapters = { }; public Weather.Sky light; public Color low, high, lamp = new(1, .47f, .15f); public float thick = 26;
        /// <summary>Colour of the ground as long as the place has no picture of its own (id-ground.png): the shared stones are painted in it.</summary>
        public Color ground = Color.grey;
        /// <summary>Its own picture of the ground: how bright it is shown, and how much of its colour stays. A floor is darker than the scenery and calmer than the heroes (Design/SCENERY.md).</summary>
        public float strength = 1, colour = 1;
    }

    static readonly Place[] all =
    {
        new() { id = "lin-village", set = "village", chapters = new[] { 1 }, ground = new(.56f, .46f, .37f), low = new(.16f, .12f, .20f), high = new(.06f, .07f, .16f), thick = 20,
                light = new() { sun = new(-.45f, .80f, -.40f), light = new(.44f, .52f, .92f), sky = new(.29f, .33f, .58f), haze = Color.white, tint = new(1, .99f, 1), cover = .36f, edge = .12f, drift = .012f, day = .25f, beams = .05f, shine = .16f, colour = 6 } },
        new() { id = "mountain-yard", set = "yard", chapters = new[] { 2, 4, 92, 93, 94, 95, 96, 97, 98, 99, 100, 101, 102 }, strength = .78f, ground = new(.60f, .53f, .42f), low = new(.80f, .66f, .52f), high = new(.62f, .62f, .68f), lamp = new(1, .52f, .18f), thick = 34,
                light = new() { sun = new(.64f, .60f, -.48f), light = new(1.30f, 1.02f, .66f), sky = new(.52f, .58f, .70f), haze = Color.white, tint = new(1, 1, .98f), cover = .20f, edge = .14f, drift = .012f, day = .7f, beams = .05f, shine = .14f, colour = 10 } },
        new() { id = "silver-city", set = "lake", chapters = new[] { 14 }, strength = .70f, ground = new(.58f, .61f, .71f), low = new(.20f, .24f, .46f), high = new(.10f, .13f, .32f), lamp = new(.80f, .84f, 1), thick = 24,
                light = new() { sun = new(-.40f, .78f, -.48f), light = new(.72f, .82f, 1.22f), sky = new(.36f, .41f, .72f), haze = Color.white, tint = new(.98f, .99f, 1), cover = .20f, edge = .12f, drift = .010f, day = .35f, beams = .04f, shine = .22f, colour = 8 } },
        new() { id = "lamp-road", set = "avenue", chapters = new[] { 31 }, strength = .72f, colour = .9f, ground = new(.72f, .64f, .49f), low = new(.78f, .52f, .30f), high = new(.62f, .40f, .34f), lamp = new(1, .62f, .24f), thick = 30,
                light = new() { sun = new(.62f, .60f, -.50f), light = new(1.42f, 1.02f, .56f), sky = new(.56f, .54f, .66f), haze = Color.white, tint = new(1, .99f, .97f), cover = .16f, edge = .14f, drift = .012f, day = .7f, beams = .05f, shine = .10f, colour = 10 } },
        new() { id = "vellamar-quay", set = "quay", chapters = new[] { 51, 52, 54, 55, 56, 57, 58, 59, 60 }, strength = .88f, ground = new(.60f, .50f, .42f), low = new(.46f, .44f, .42f), high = new(.40f, .52f, .60f), lamp = new(1, .60f, .26f), thick = 34,
                light = new() { sun = new(.66f, .56f, -.50f), light = new(1.36f, .92f, .58f), sky = new(.50f, .56f, .70f), haze = Color.white, tint = new(1, .99f, .98f), cover = .16f, edge = .14f, drift = .012f, day = .65f, beams = .04f, shine = .16f, colour = 10 } },
        new() { id = "far-glade", set = "glade", chapters = new[] { 74, 75, 76, 77, 78, 79, 80 }, strength = .84f, ground = new(.47f, .50f, .35f), low = new(.44f, .62f, .56f), high = new(.54f, .70f, .70f), lamp = new(1, .70f, .34f), thick = 46,
                light = new() { sun = new(.52f, .70f, -.46f), light = new(1.20f, 1.10f, .74f), sky = new(.50f, .64f, .66f), haze = Color.white, tint = new(.99f, 1, .98f), cover = .34f, edge = .16f, drift = .010f, day = .7f, beams = .09f, shine = .12f, colour = 10 } },
        new() { id = "pale-shore", set = "shore", chapters = new[] { 81, 82, 83, 84 }, strength = .74f, ground = new(.62f, .61f, .57f), low = new(.72f, .76f, .75f), high = new(.66f, .72f, .74f), lamp = new(1, .66f, .32f), thick = 17,
                light = new() { sun = new(-.48f, .66f, -.46f), light = new(.98f, .94f, .88f), sky = new(.58f, .66f, .70f), haze = Color.white, tint = new(.99f, 1, 1), cover = .14f, edge = .18f, drift = .008f, day = .6f, beams = .03f, shine = .20f, colour = 9 } },
        new() { id = "white-vault", set = "vault", chapters = new[] { 36, 37, 38, 39 }, strength = .78f, ground = new(.50f, .42f, .34f), low = new(.20f, .14f, .11f), high = new(.10f, .07f, .07f), lamp = new(1, .66f, .28f), thick = 26,
                light = new() { sun = new(-.30f, .86f, -.42f), light = new(.86f, .64f, .38f), sky = new(.40f, .33f, .34f), haze = Color.white, tint = new(1, .99f, .97f), cover = .10f, edge = .20f, drift = .002f, day = .2f, beams = .03f, shine = .12f, colour = 8 } },
        new() { id = "gale-pass", set = "gale", chapters = new[] { 41, 48, 49, 50 }, strength = .66f, colour = .9f, ground = new(.66f, .71f, .78f), low = new(.60f, .68f, .78f), high = new(.50f, .58f, .70f), lamp = new(1, .76f, .44f), thick = 30,
                light = new() { sun = new(.50f, .68f, -.50f), light = new(.92f, .98f, 1.10f), sky = new(.52f, .60f, .76f), haze = Color.white, tint = new(.98f, .99f, 1), cover = .34f, edge = .16f, drift = .040f, day = .6f, beams = .03f, shine = .14f, colour = 9 } },
        new() { id = "ice-valley", set = "valley", chapters = new[] { 44, 45, 46, 47 }, strength = .66f, ground = new(.60f, .69f, .80f), low = new(.40f, .52f, .70f), high = new(.30f, .40f, .60f), lamp = new(1, .76f, .44f), thick = 62,
                light = new() { sun = new(-.44f, .72f, -.48f), light = new(.78f, .92f, 1.18f), sky = new(.44f, .55f, .80f), haze = Color.white, tint = new(.98f, .99f, 1), cover = .16f, edge = .16f, drift = .008f, day = .45f, beams = .04f, shine = .22f, colour = 8 } },
        new() { id = "kiln", set = "kiln", chapters = new[] { 64, 65, 68, 69 }, strength = .84f, colour = .85f, ground = new(.56f, .40f, .33f), low = new(.34f, .26f, .25f), high = new(.24f, .19f, .21f), lamp = new(1, .58f, .24f), thick = 72,
                light = new() { sun = new(.34f, .84f, -.42f), light = new(.90f, .78f, .68f), sky = new(.46f, .42f, .46f), haze = Color.white, tint = new(1, .99f, .98f), cover = .12f, edge = .20f, drift = .002f, day = .3f, beams = .08f, shine = .10f, colour = 8 } },
        new() { id = "red-fortress", set = "fortress", strength = .85f, colour = .62f, ground = new(.52f, .33f, .30f), low = new(.44f, .16f, .13f), high = new(.30f, .12f, .20f), lamp = new(1, .47f, .15f), thick = 22,
                light = new() { sun = new(.70f, .55f, -.45f), light = new(1.30f, .66f, .36f), sky = new(.46f, .38f, .52f), haze = Color.white, tint = new(1, .985f, .97f), cover = .24f, edge = .12f, drift = .014f, day = .45f, beams = .05f, shine = .14f, colour = 6 } },
        new() { id = "hidden-village", set = "hidden", strength = .72f, ground = new(.56f, .56f, .48f), low = new(.58f, .68f, .62f), high = new(.62f, .70f, .70f), lamp = new(1, .66f, .30f), thick = 16,
                light = new() { sun = new(.50f, .78f, -.38f), light = new(1.02f, 1.02f, .78f), sky = new(.56f, .66f, .66f), haze = Color.white, tint = new(.99f, 1, .99f), cover = .26f, edge = .16f, drift = .010f, day = .75f, beams = .08f, shine = .10f, colour = 8 } },
    };

    const string Folder = "Scenery/"; const int Corner = 32;          // bytes of one corner in the file
    static readonly Vector4 Area = new(-17, -7.5f, 34, 25);                              // the ground that the shade lies on, as in Tools/scenery/build.py
    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position), new(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new(VertexAttribute.Tangent, VertexAttributeFormat.SNorm8, 4),
        new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 2), new(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4),
    };
    static readonly int Low = Shader.PropertyToID("_AirLow"), High = Shader.PropertyToID("_AirHigh"), Lamp = Shader.PropertyToID("_PlaceLamp"), LampTone = Shader.PropertyToID("_PlaceTone"), Map = Shader.PropertyToID("_Map"), Tone = Shader.PropertyToID("_GroundTone");
    const float Stones = .27f;          // how bright the shared picture is

    /// <summary>The place of the field that stands, empty for the court.</summary>
    public static string Here { get; private set; } = "";
    /// <summary>Only for checks and films: this place, whatever is fought; null: the one of the chapter.</summary>
    public static string Held;
    /// <summary>Only for checks: the places asked for with "place a,b" of Live.cs, empty for all of them. Asking once takes it away.</summary>
    public static string Asked()
    {
        string only = "";
#if UNITY_EDITOR
        only = UnityEditor.SessionState.GetString("place", ""); UnityEditor.SessionState.EraseString("place");
#endif
        return only;
    }
    /// <summary>Every place there is, for the checks.</summary>
    public static IEnumerable<string> Names { get { foreach (var p in all) yield return p.id; } }

    static readonly Dictionary<string, Mesh> meshes = new(); static string loaded; static readonly Vector4[] lamps = new Vector4[6];          // the meshes of the last set stay for the next field
    readonly List<Material> skins = new(); readonly List<MeshRenderer> casting = new(); GameObject fine; Quality.Rung seen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { meshes.Clear(); loaded = null; Here = ""; Held = null; Plain(); }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Begin() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; }
    static void Loaded(Scene s, LoadSceneMode mode) { if (mode != LoadSceneMode.Additive) Build(Wanted()); }          // in the editor the first scene of a turn comes with a mode of its own

    static Place Wanted()
    {
        string held = Held;
#if UNITY_EDITOR
        held ??= UnityEditor.SessionState.GetString("place", "") is { Length: > 0 } own ? own : null;          // "place <id>" of Live.cs
#endif
        if (held != null) return Array.Find(all, p => p.id == held);
        return StoryRun.On ? Array.Find(all, p => Array.IndexOf(p.chapters, StoryRun.Chapter + 1) >= 0) : null;
    }

    /// <summary>Light and air of the court.</summary>
    static void Plain() { Shader.SetGlobalVector(Low, default); Shader.SetGlobalVector(Tone, default); Shader.SetGlobalVector(LampTone, default); Weather.At(null, null); }

    static void Build(Place p)
    {
        Here = ""; var stage = GameObject.Find("Stage"); if (p == null || !stage || !Read(p.set) || Ground(p, out var tone) is not { } ground) { Plain(); return; }
        Material floor = null, stone = null, flame = null, cast = null;          // those of the court, so that nothing has to be in the scene for a place
        foreach (var r in stage.GetComponentsInChildren<MeshRenderer>(true)) foreach (var m in r.sharedMaterials) if (m) switch (m.shader.name) { case "Game/Floor" when r.name == "Floor": floor = m; break; case "Game/Stone": stone ??= m; break; case "Game/Flame": flame = m; break; case "Game/Cast": cast = m; break; }
        var shader = Resources.Load<Shader>(Folder + "Scene"); if (!floor || !shader || !shader.isSupported) { Plain(); return; }
        for (int i = 0; i < stage.transform.childCount; i++) stage.transform.GetChild(i).gameObject.SetActive(false);
        var s = new GameObject("Scenery").AddComponent<Scenery>(); Here = p.id;
        Material Skin(Material m) { s.skins.Add(m); return m; }
        var land = Skin(new Material(floor)); land.SetTexture(Map, ground); land.SetVector("_Area", Area); land.SetTexture("_ShadeMap", Resources.Load<Texture2D>(Folder + p.set + "-shade")); Crater.Paved(ground);
        var solid = Skin(new Material(shader)); if (stone) solid.SetTexture("_Brush", stone.GetTexture("_Brush")); var leaves = Skin(new Material(solid)); leaves.SetShaderPassEnabled("SRPDefaultUnlit", false);          // no line around a blade of grass
        s.Put("land", land); s.Put("court", solid, cast); s.Put("back", solid); s.Put("mirror", leaves); if (Resources.Load<Shader>(Folder + "Water") is { } wet && wet) s.Put("water", Skin(new Material(wet))); s.fine = s.Put("fine", leaves); s.Put("fire", flame);
        Shader.SetGlobalVector(Tone, tone); Shader.SetGlobalVector(Low, new Vector4(p.low.r, p.low.g, p.low.b, 1)); Shader.SetGlobalVector(High, new Vector4(p.high.r, p.high.g, p.high.b, p.thick)); Shader.SetGlobalVectorArray(Lamp, lamps); Shader.SetGlobalVector(LampTone, new Vector4(p.lamp.r, p.lamp.g, p.lamp.b, 1));
        Weather.At(p.light, lamps); s.Suit();
    }

    /// <summary>The place's own picture of the ground, or the shared stones in its colour.</summary>
    static Texture2D Ground(Place p, out Vector4 tone)
    {
        tone = default; var own = Resources.Load<Texture2D>(Folder + p.id + "-ground"); if (own) { tone = new Vector4(p.strength, p.strength, p.strength, p.colour * .5f); return own; }
        var c = p.ground.linear / Stones; tone = new Vector4(c.r, c.g, c.b, 1); own = Resources.Load<Texture2D>(Folder + "stones-ground"); return own ? own : null;
    }

    GameObject Put(string part, params Material[] skin)
    {
        if (!meshes.TryGetValue(part, out var mesh) || !skin[0]) return null; if (skin.Length > 1 && !skin[1]) skin = new[] { skin[0] };
        var g = new GameObject(part); g.transform.SetParent(transform); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = skin; r.receiveShadows = false; r.shadowCastingMode = ShadowCastingMode.Off;
        r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; if (part is "court" or "back" or "fine") casting.Add(r); return g;
    }

    /// <summary>What the level of the picture holds (Quality.cs): the lightest one has no grass and leaves, and only the upper ones have real shadows.</summary>
    void Suit() { seen = Quality.Now; if (fine) fine.SetActive(seen.rich >= 1); foreach (var r in casting) r.shadowCastingMode = seen.Real ? ShadowCastingMode.On : ShadowCastingMode.Off; }
    void Update() { if (seen != Quality.Now) Suit(); }
    void OnDestroy() { foreach (var m in skins) Destroy(m); }

    /// <summary>Reads the meshes of a set as build.py wrote them: "SCN1", six lamps, the number of parts; each part has its name (8 letters), its corners and its triangles.</summary>
    static bool Read(string set)
    {
        if (loaded == set) return true; var file = Resources.Load<TextAsset>(Folder + set); if (!file) return false;
        foreach (var m in meshes.Values) if (m) Destroy(m); meshes.Clear(); loaded = null; var data = file.GetData<byte>(); int at = 4;
        int Int() { int v = data.GetSubArray(at, 4).Reinterpret<int>(1)[0]; at += 4; return v; } float Number() { float v = data.GetSubArray(at, 4).Reinterpret<float>(1)[0]; at += 4; return v; }
        if (data.Length < 104 || data[0] != 'S' || data[3] != '1') { Debug.LogError("Scenery: " + set + " is not a set"); return false; }
        for (int i = 0; i < 6; i++) lamps[i] = new Vector4(Number(), Number(), Number(), Number());
        for (int n = Int(); n > 0; n--)
        {
            string part = ""; for (int i = 0; i < 8; i++) if (data[at + i] != 0) part += (char)data[at + i]; at += 8; int corners = Int(), sides = Int();
            var m = new Mesh { name = set + " " + part, hideFlags = HideFlags.DontSave }; const MeshUpdateFlags quiet = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds;
            m.SetVertexBufferParams(corners, Layout); m.SetVertexBufferData(data, at, 0, corners * Corner, 0, quiet); at += corners * Corner;
            m.SetIndexBufferParams(sides, IndexFormat.UInt32); m.SetIndexBufferData(data, at, 0, sides * 4, quiet); at += sides * 4;
            m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, sides), quiet); m.bounds = new Bounds(new Vector3(0, 2, 5), new Vector3(60, 30, 50)); m.UploadMeshData(true); meshes[part] = m;
        }
        Resources.UnloadAsset(file); loaded = set; return true;
    }
}
