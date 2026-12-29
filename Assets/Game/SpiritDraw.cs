using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Draws all weapons of light and smoke (Spirits.cs) as one mesh, one draw however many there are; the skills (SpiritArt.cs) are a second one while any is seen. A real renderer, so that double-size pictures of a film show it too. While it can draw, the plain shapes that lie on the bones of the weapons are hidden; without its shader they stay.</summary>
[DefaultExecutionOrder(415)]
public class SpiritDraw : MonoBehaviour
{
    static SpiritDraw one; Mesh mesh; Material skin, art; readonly Material[] both = new Material[2]; MeshRenderer shows; static readonly Bounds Everywhere = new(Vector3.zero, Vector3.one * 1e4f);
    const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;

    static bool Ready()
    {
        if (one) return one.skin; one = new GameObject("Spirits").AddComponent<SpiritDraw>(); Spirits.Clear(); var shader = Resources.Load<Shader>("Spirit"); if (!shader || !shader.isSupported) { Debug.LogWarning("Spirit.shader is missing"); return false; }
        one.skin = new Material(shader) { hideFlags = HideFlags.DontSave }; var skills = Resources.Load<Shader>("SpiritArt"); if (skills && skills.isSupported) one.art = new Material(skills) { hideFlags = HideFlags.DontSave }; else Debug.LogWarning("SpiritArt.shader is missing"); one.both[0] = one.art; one.both[1] = one.skin; var m = one.mesh = new Mesh { name = "Spirits", hideFlags = HideFlags.DontSave }; m.MarkDynamic();
        m.SetVertexBufferParams(Spirits.Room, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4));
        m.SetIndexBufferParams(Spirits.Corners, IndexFormat.UInt16); m.subMeshCount = 2; m.bounds = Everywhere;
        one.gameObject.AddComponent<MeshFilter>().sharedMesh = m; var r = one.shows = one.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterials = one.both; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.enabled = false; return true;
    }
    void OnDestroy() { if (mesh) Destroy(mesh); if (skin) Destroy(skin); if (art) Destroy(art); if (one == this) { one = null; Spirits.Clear(); } }

    /// <summary>The weapons on these bones are drawn here from now on.</summary>
    public static void Take(params Transform[] bones) { if (!Application.isPlaying || !Ready()) return; foreach (var b in bones) if (b) foreach (var r in b.GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false; }

    /// <summary>Only for checks (PerfCheck): everything goes on, but nothing of it is drawn.</summary>
    public static bool Hidden;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => Hidden = false;

    void LateUpdate()
    {
        if (!skin) return; int n = Spirits.Lay(Time.time % 300, Time.deltaTime, FollowCam.Near); shows.enabled = n > 0 && !Hidden; if (!shows.enabled) return;
        mesh.SetVertexBufferData(Spirits.Points, 0, 0, Spirits.Count, 0, Quiet); mesh.SetIndexBufferData(Spirits.Order, 0, 0, n, Quiet); int k = Spirits.Split; mesh.SetSubMesh(0, new SubMeshDescriptor(0, art ? k : 0) { vertexCount = Spirits.Count, bounds = Everywhere }, Quiet); mesh.SetSubMesh(1, new SubMeshDescriptor(k, n - k) { vertexCount = Spirits.Count, bounds = Everywhere }, Quiet);
    }
}
