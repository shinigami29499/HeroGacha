using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Draws all of Deluge.cs (Lielle's ultimate) as one mesh, one draw, and is what the game calls. The same way as SlashDraw.cs.</summary>
[DefaultExecutionOrder(411)]
public class DelugeDraw : MonoBehaviour
{
    static DelugeDraw one; Mesh mesh; Material skin; static readonly Bounds Everywhere = new(Vector3.zero, Vector3.one * 1e4f);
    const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;

    static bool Ready()
    {
        if (one) return one.skin; one = new GameObject("Deluge").AddComponent<DelugeDraw>(); Deluge.Clear(); var shader = Resources.Load<Shader>("Deluge"); if (!shader || !shader.isSupported) { Debug.LogWarning("Deluge.shader is missing"); return false; }
        one.skin = new Material(shader) { hideFlags = HideFlags.DontSave }; var m = one.mesh = new Mesh { name = "Deluge", hideFlags = HideFlags.DontSave }; m.MarkDynamic();
        m.SetVertexBufferParams(Deluge.Room, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4));
        m.SetIndexBufferParams(Deluge.Corners, IndexFormat.UInt16); m.subMeshCount = 1; m.bounds = Everywhere; return true;
    }
    void OnDestroy() { if (mesh) Destroy(mesh); if (skin) Destroy(skin); if (one == this) { one = null; Deluge.Clear(); } }

    /// <summary>See Deluge.cs: Gather, Snare, Hold, Burst.</summary>
    public static void Gather(Vector3 foot) { if (Ready()) Deluge.Gather(foot); }
    public static int Snare(Vector3 foot, Vector3 way) => Ready() ? Deluge.Snare(foot, way) : 0;
    public static void Hold(int id, Vector3 foot) => Deluge.Hold(id, foot);
    public static void Burst(Vector3 foot, Vector3 way, bool floor = true) { if (Ready()) Deluge.Burst(foot, way, floor); }

    void LateUpdate()
    {
        int n = Deluge.Step(Time.deltaTime, FollowCam.Near); if (n == 0 || !skin) return;
        mesh.SetVertexBufferData(Deluge.Points, 0, 0, Deluge.Count, 0, Quiet); mesh.SetIndexBufferData(Deluge.Order, 0, 0, n, Quiet); mesh.SetSubMesh(0, new SubMeshDescriptor(0, n) { vertexCount = Deluge.Count, bounds = Everywhere }, Quiet);
        Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false);
    }
}
