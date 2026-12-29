using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Draws all swings and thrusts of Slashes.cs as one mesh, one draw however many there are, and says whose blows they are: Lielle's rapier (water). Lin's fire is the ball and trail of her limb (Flames.cs): the fire crescent of her kicks had points, which the owner does not want for her.</summary>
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

    /// <summary>Lielle: her slash is the only large shape of a blow. The swirl of a heavy wind-up, the coloured copies of the body and flying tongues stay away from her (they covered half of her).</summary>
    public static bool Owns(Fighter f) => f is Hero { Blank: false, job: Job.Assassin };
    /// <summary>Whose blows show no fire and no copies of the body: the slashes here, weapons that leave their own way behind (Spirits.cs, Steel.cs), and the three with ice, steel and night (Crafts.cs).</summary>
    public static bool Bare(Fighter f) => Owns(f) || f is Hero { Armed: true } or Foe { Soldier: true } || Hits.Own(f) != Hits.Look.Fire;

    /// <summary>A blow of this one is thrown. True: its trace is drawn here; false: it is not one of these.</summary>
    public static bool Takes(Fighter f, in Fighter.Strike s, float? roll, Vector3 from, Transform limb)
    {
        if (Hits.Own(f) != Hits.Look.Fire) { CraftsDraw.Blow(f, s, roll, from, limb); return true; }
        if (!Owns(f) || !Ready()) return false;
        Slashes.Blow(Slashes.Look.Water, f, from, limb.position, limb.parent ? limb.parent.position : from, roll, s.heavy, 1); return true;
    }

    void LateUpdate()
    {
        int n = Slashes.Step(Time.deltaTime, FollowCam.Near); if (n == 0 || !skin) return;
        mesh.SetVertexBufferData(Slashes.Points, 0, 0, Slashes.Count, 0, Quiet); mesh.SetIndexBufferData(Slashes.Order, 0, 0, n, Quiet); mesh.SetSubMesh(0, new SubMeshDescriptor(0, n) { vertexCount = Slashes.Count, bounds = Everywhere }, Quiet);
        Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false);
    }
}
