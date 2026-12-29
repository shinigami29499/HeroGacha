using UnityEngine;

/// <summary>The long chains of Isveig: while an axe is away from her hand (AxeHands.Fly), links lie from the fist to the end of the short chain that hangs on the axe. One mesh for both chains, laid anew in every picture; while both axes are in her hands nothing is drawn.
/// The setup gives the shape of one link (Assets/Isveig/Link.fbx) and the renderer beside it (Setup.Fetter).</summary>
[DefaultExecutionOrder(207)]          // after the short chains (Dangle)
public class ChainLinks : MonoBehaviour
{
    public Mesh link; public MeshRenderer shown;
    const float Long = .100f, Step = .068f;          // metres: one link from end to end, a little larger than those on her belt so that it is seen from the battle camera, and from one link to the next
    const int Most = 170;          // links of both chains together

    Vector3[] shape, turned, points, normals; int[] corner; Mesh mesh; Dangle hangs; Fighter fighter; bool ready; readonly float[] whole = new float[2];

    void Awake()
    {
        if (!link || !shown || !link.isReadable) { if (link && !link.isReadable) Debug.LogError("The chain link can not be read: Setup.Fetter"); enabled = false; return; }
        fighter = GetComponent<Fighter>(); hangs = GetComponent<Dangle>(); shape = link.vertices; turned = link.normals; corner = link.triangles; var size = link.bounds.size; var mid = link.bounds.center;
        // The file may lie along any axis and in any unit: the longest side goes along the chain, the thinnest across.
        int l = size.x > size.y && size.x > size.z ? 0 : size.y > size.z ? 1 : 2, t = l == 0 ? size.y < size.z ? 1 : 2 : l == 1 ? size.x < size.z ? 0 : 2 : size.x < size.y ? 0 : 1; var along = Vector3.zero; along[l] = 1; var thin = Vector3.zero; thin[t] = 1; var turn = Quaternion.Inverse(Quaternion.LookRotation(along, thin)); float by = Long / size[l];
        for (int i = 0; i < shape.Length; i++) { shape[i] = turn * (shape[i] - mid) * by; turned[i] = turn * turned[i]; }
        int n = shape.Length; points = new Vector3[n * Most]; normals = new Vector3[n * Most]; var tri = new int[corner.Length * Most]; for (int k = 0; k < Most; k++) for (int i = 0; i < corner.Length; i++) tri[k * corner.Length + i] = corner[i] + k * n;
        mesh = new Mesh { name = "Chains", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; mesh.MarkDynamic(); mesh.vertices = points; mesh.normals = normals; mesh.uv = new Vector2[n * Most]; mesh.triangles = tri; shown.GetComponent<MeshFilter>().sharedMesh = mesh; shown.enabled = false; ready = true;
    }
    void OnDestroy() { if (mesh) Destroy(mesh); }

    void LateUpdate()
    {
        if (!ready) return; var axes = fighter ? fighter.Frame?.Axes : null; int at = 0;
        for (int i = 0; i < 2; i++)
        {
            bool left = i == 0; if (axes == null || !axes.Away(left)) { whole[i] = 0; continue; }
            var from = axes.Palm(left); var to = hangs ? hangs.End(left) : axes.Tail(left); float far = Vector3.Distance(from, to); if (far < Step) continue;
            // A chain that is let out runs in a wave, one that is pulled tight is straight: the wave goes as the chain stops growing.
            float grows = whole[i] > 0 && Time.deltaTime > 0 ? (far - whole[i]) / Time.deltaTime : 0; whole[i] = far; float slack = Mathf.Clamp01(grows / 12) * .07f, hang = Mathf.Min(.03f * far, .10f); var line = (to - from) / far; var side = Vector3.Cross(line, Vector3.up); side = side.sqrMagnitude > 1e-4f ? side.normalized : Vector3.right; var over = Vector3.Cross(side, line);
            Vector3 Point(float u) { float ends = 4 * u * (1 - u); return Vector3.Lerp(from, to, u) + (over * Mathf.Sin(u * far * 5 - Time.time * 40) + side * Mathf.Cos(u * far * 4 - Time.time * 33)) * (slack * ends) + Vector3.down * (hang * ends); }
            int n = Mathf.Min(Mathf.CeilToInt(far / Step), Most - at); for (int k = 0; k < n; k++) { float u = (k + .5f) / n; var p = Point(u); var way = Point(Mathf.Min(1, u + .5f / n)) - Point(Mathf.Max(0, u - .5f / n)); Put(at++, p, Quaternion.LookRotation(way, k % 2 == 0 ? over : side)); }
        }
        if (shown.enabled != at > 0) shown.enabled = at > 0; if (at == 0) return;
        System.Array.Clear(points, at * shape.Length, points.Length - at * shape.Length); mesh.vertices = points; mesh.normals = normals; shown.transform.SetPositionAndRotation(transform.position, Quaternion.identity); var all = shown.transform.lossyScale; mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (24 / Mathf.Max(.1f, all.x)));
    }

    void Put(int k, Vector3 p, Quaternion turn)
    {
        int n = shape.Length; var origin = transform.position; float back = 1 / Mathf.Max(1e-4f, shown.transform.lossyScale.x); for (int i = 0, j = k * n; i < n; i++, j++) { points[j] = (p - origin + turn * shape[i]) * back; normals[j] = turn * turned[i]; }
    }
}
