using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Draws all swings and thrusts of Slashes.cs as one mesh, one draw however many there are, and says whose blows they are: Lielle's rapier (water) and Lin's kicks (fire).</summary>
[DefaultExecutionOrder(410)]
public class SlashDraw : MonoBehaviour
{
    static SlashDraw one; Mesh mesh; Material skin; static readonly Bounds Everywhere = new(Vector3.zero, Vector3.one * 1e4f);
    const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;

    /// <summary>Loads shader and mesh. False: the shader is missing, so the blow keeps the effect it had.</summary>
    static bool Ready()
    {
        if (one) return one.skin; one = new GameObject("Slashes").AddComponent<SlashDraw>(); Slashes.Clear(); var shader = Resources.Load<Shader>("Slash"); if (!shader || !shader.isSupported) { Debug.LogWarning("Slash.shader is missing"); return false; }
        one.skin = new Material(shader) { hideFlags = HideFlags.DontSave }; var m = one.mesh = new Mesh { name = "Slashes", hideFlags = HideFlags.DontSave }; m.MarkDynamic();
        m.SetVertexBufferParams(Slashes.Room, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4));
        m.SetIndexBufferParams(Slashes.Corners, IndexFormat.UInt16); m.subMeshCount = 1; m.bounds = Everywhere; return true;
    }
    void OnDestroy() { if (mesh) Destroy(mesh); if (skin) Destroy(skin); if (one == this) { one = null; Slashes.Clear(); } }

    /// <summary>A blow of this one is thrown. True: its trace is drawn here; false: it is not one of these. foot: it is a kick.</summary>
    public static bool Takes(Fighter f, in Fighter.Strike s, float? roll, Vector3 from, Transform limb, bool foot)
    {
        if (f is not Hero h || h.Blank) return false; bool water = h.job == Job.Assassin; if (!water && !(h.job == Job.Warrior && foot && s.basic)) return false;
        if (!water && h.Flare <= .02f || !Ready()) return false;          // bare feet: no fire
        if (!water) { Wind.Release(f); if (f.TryGetComponent<Flames>(out var fire)) fire.Hush(); } Slashes.Blow(water ? Slashes.Look.Water : Slashes.Look.Fire, f, from, limb.position, limb.parent ? limb.parent.position : from, roll, s.heavy, water ? 1 : h.Flare); return true;
    }

    void LateUpdate()
    {
        int n = Slashes.Step(Time.deltaTime, FollowCam.Near); if (n == 0 || !skin) return;
        mesh.SetVertexBufferData(Slashes.Points, 0, 0, Slashes.Count, 0, Quiet); mesh.SetIndexBufferData(Slashes.Order, 0, 0, n, Quiet); mesh.SetSubMesh(0, new SubMeshDescriptor(0, n) { vertexCount = Slashes.Count, bounds = Everywhere }, Quiet);
        Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false);
    }
}
