using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>What the swords and spears of the soldiers leave in the air (Soldiers.cs): a short band of bright steel along the way of the point, broad for a cut, narrow for a thrust, gone after a tenth of a second. No fire, no light, no smoke: ten of them fight at once, and all their bands are one draw. Looks only; PoleHand says where the point is.</summary>
[DefaultExecutionOrder(416)]
public class Steel : MonoBehaviour
{
    const int Most = 8, Kept = 9, Fine = 4, Rows = 5;          // bands at once, places kept of each, steps drawn between two of them, corners across a band: with two its rim has teeth
    const float Lasts = .11f, Slow = 5, Quick = 11;          // seconds; metres a second of the point from which a band is seen, and from which it is whole
    class Band { public PoleHand of; public readonly Vector3[] tip = new Vector3[Kept], way = new Vector3[Kept]; public readonly float[] at = new float[Kept], fast = new float[Kept]; public int n; public float length; }

    static Steel one; readonly Band[] bands = new Band[Most]; Mesh mesh; Material skin; MeshRenderer shows;
    readonly List<Vector3> points = new(Most * Kept * Fine * Rows); readonly List<Vector4> looks = new(Most * Kept * Fine * Rows); readonly List<int> order = new(Most * Kept * Fine * 6 * (Rows - 1));

    static bool Ready()
    {
        if (one) return one.skin; one = new GameObject("Steel").AddComponent<Steel>(); var shader = Resources.Load<Shader>("Steel"); if (!shader || !shader.isSupported) { Debug.LogWarning("Steel.shader is missing"); return false; }
        for (int i = 0; i < Most; i++) one.bands[i] = new Band(); one.skin = new Material(shader) { hideFlags = HideFlags.DontSave }; one.mesh = new Mesh { name = "Steel", hideFlags = HideFlags.DontSave }; one.mesh.MarkDynamic();
        one.gameObject.AddComponent<MeshFilter>().sharedMesh = one.mesh; var r = one.shows = one.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = one.skin; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.enabled = false; return true;
    }
    void OnDestroy() { if (mesh) Destroy(mesh); if (skin) Destroy(skin); if (one == this) one = null; }

    /// <summary>The weapon strikes in this picture: its point is here and it points there. length: metres from the fist to the point.</summary>
    public static void Cut(PoleHand of, Vector3 tip, Vector3 way, float length)
    {
        if (!Application.isPlaying || Time.deltaTime <= 0 || !Ready()) return; Band b = null, old = one.bands[0]; foreach (var x in one.bands) { if (x.of == of) b = x; if (x.n == 0 || old.n > 0 && x.at[x.n - 1] < old.at[old.n - 1]) old = x; }
        if (b == null) { b = old; b.of = of; b.n = 0; } if (b.n > 0 && Time.time - b.at[b.n - 1] > .06f) b.n = 0;
        if (b.n == Kept) { for (int i = 1; i < Kept; i++) { b.tip[i - 1] = b.tip[i]; b.way[i - 1] = b.way[i]; b.at[i - 1] = b.at[i]; b.fast[i - 1] = b.fast[i]; } b.n--; }
        b.fast[b.n] = b.n > 0 ? Mathf.InverseLerp(Slow, Quick, (tip - b.tip[b.n - 1]).magnitude / Mathf.Max(1e-3f, Time.time - b.at[b.n - 1])) : 0; b.tip[b.n] = tip; b.way[b.n] = way; b.at[b.n] = Time.time; b.length = length; b.n++;
    }

    void LateUpdate()
    {
        if (!skin) return; points.Clear(); looks.Clear(); order.Clear(); var near = FollowCam.Near; float now = Time.time;
        foreach (var b in bands)
        {
            if (b.n > 0 && now - b.at[b.n - 1] > Lasts) { b.n = 0; b.of = null; } if (b.n < 2) continue; int first = points.Count, steps = (b.n - 1) * Fine;
            for (int k = 0; k <= steps; k++)
            {
                int i = Mathf.Min(k / Fine, b.n - 2); float t = k / (float)Fine - i; Vector3 a = b.tip[Mathf.Max(0, i - 1)], c = b.tip[i], d = b.tip[i + 1], e = b.tip[Mathf.Min(b.n - 1, i + 2)];
                var at = .5f * (2 * c + (d - a) * t + (2 * a - 5 * c + 4 * d - e) * t * t + (3 * c - a - 3 * d + e) * t * t * t); var run = d - c; var way = Vector3.Slerp(b.way[i], b.way[i + 1], t);
                float age = Mathf.Clamp01((now - Mathf.Lerp(b.at[i], b.at[i + 1], t)) / Lasts), fast = Mathf.Lerp(b.fast[i], b.fast[i + 1], t), cut = run.sqrMagnitude > 1e-6f ? Vector3.Cross(run.normalized, way).magnitude : 0;
                var over = Vector3.Cross(run, near); over = over.sqrMagnitude > 1e-8f ? over.normalized : Vector3.up; if (Vector3.Dot(over, way) < 0) over = -over; float thin = .055f * (1 - age) * (1 - cut * .7f);
                Vector3 upper = at + over * thin, lower = at - over * thin - way * (b.length * .62f * cut * (1 - .5f * age)); for (int j = 0; j < Rows; j++) { float y = 1 - j / (Rows - 1f); points.Add(Vector3.Lerp(lower, upper, y)); looks.Add(new Vector4(age, y, fast, cut)); }
                if (k < steps) for (int j = 0; j < Rows - 1; j++) { int p = first + k * Rows + j, q = p + Rows; order.Add(p); order.Add(p + 1); order.Add(q); order.Add(q); order.Add(p + 1); order.Add(q + 1); }
            }
        }
        shows.enabled = order.Count > 0; if (!shows.enabled) return; mesh.Clear(); mesh.SetVertices(points); mesh.SetUVs(0, looks); mesh.SetTriangles(order, 0, false); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f);
    }
}
