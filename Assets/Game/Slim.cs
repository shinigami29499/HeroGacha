using UnityEngine;

/// <summary>
/// Two small meshes in place of one large one, made by the setup (Slimmer.cs). The processor bends every corner of a mesh for every picture, also those that only the versions nobody draws need;
/// so "near" holds the version of the fighter we play and "far" the one of all others. The triangles that are drawn stay the same.
/// </summary>
public class Slim : MonoBehaviour
{
    /// <summary>Lighter versions inside each mesh, counted like in the full one. The last one is for the after-images (Fx.cs, Ghosts.cs).</summary>
    public static readonly int[] Near = { 1, 3 }, Far = { 2, 3 };
    public Mesh near, far;

    /// <summary>step: as in Fighter.Light. The face keeps its look when the mesh changes.</summary>
    public void Wear(SkinnedMeshRenderer on, int step)
    {
        var mesh = step < 2 ? near : far;
        if (on.sharedMesh != mesh)
        {
            int n = mesh.blendShapeCount; if (kept == null || kept.Length != n) kept = new float[n]; for (int i = 0; i < n; i++) kept[i] = on.GetBlendShapeWeight(i);
            var box = on.localBounds; on.sharedMesh = mesh; on.localBounds = box; for (int i = 0; i < n; i++) on.SetBlendShapeWeight(i, kept[i]);
        }
        on.forceMeshLod = (short)(step > 2 ? 1 : 0);
    }
    float[] kept;
}
