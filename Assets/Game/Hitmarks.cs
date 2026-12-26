using UnityEngine;

/// <summary>Draws all signs of Hits.cs as one mesh, one draw however many there are: a square that faces us for each, turned to the way of the blow. The shape is made in Hit.shader.</summary>
[DefaultExecutionOrder(490)]
public class Hitmarks : MonoBehaviour
{
    readonly Vector3[] v = new Vector3[Hits.Most * 4]; readonly Vector4[] uv = new Vector4[Hits.Most * 4], more = new Vector4[Hits.Most * 4]; Mesh mesh; Material skin; bool empty = true;

    /// <summary>For the checks: the shader is there and the signs are drawn.</summary>
    public static bool Ready { get; private set; }

    public static void Begin(GameObject on)
    {
        Hits.Clear(); Ready = false; var shader = Resources.Load<Shader>("Hit"); if (!shader || !shader.isSupported) { Debug.LogWarning("Hit.shader is missing"); return; }
        var h = on.AddComponent<Hitmarks>(); h.skin = new Material(shader); h.mesh = new Mesh { name = "Hits" }; h.mesh.MarkDynamic(); var tri = new int[Hits.Most * 6];
        for (int i = 0; i < Hits.Most; i++) { int q = i * 4, t = i * 6; tri[t] = q; tri[t + 1] = q + 1; tri[t + 2] = q + 2; tri[t + 3] = q; tri[t + 4] = q + 2; tri[t + 5] = q + 3; }
        h.mesh.vertices = h.v; h.mesh.SetUVs(0, h.uv); h.mesh.SetUVs(1, h.more); h.mesh.triangles = tri; h.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Ready = true;
    }
    void OnDestroy() { Destroy(mesh); Destroy(skin); }

    void LateUpdate()
    {
        Hits.Step(Mathf.Min(Time.deltaTime, Blaze.Real)); int live = Hits.Live; if (live == 0 && empty) return; empty = live == 0; if (empty) return;
        Vector3 right = FollowCam.View * Vector3.right, up = FollowCam.View * Vector3.up;
        for (int i = 0; i < Hits.Most; i++)
        {
            var m = Hits.All[i]; int q = i * 4; if (!m.on) { v[q] = v[q + 1] = v[q + 2] = v[q + 3] = Vector3.zero; continue; }
            float x = Vector3.Dot(m.way, right), y = Vector3.Dot(m.way, up), far = Mathf.Sqrt(x * x + y * y); if (far < .05f) { x = 1; y = 0; } else { x /= far; y /= far; }
            Vector3 along = (right * x + up * y) * m.wide, across = (up * x - right * y) * m.wide; float t = m.age / m.life; var at = m.at + (m.size == Hits.Size.Drop ? Vector3.up * (.45f * t) : m.way * (.10f * m.wide * t)); var data = new Vector4(t, m.own, (int)m.look, (int)m.size);
            for (int k = 0; k < 4; k++) { float a = k is 0 or 1 ? -1 : 1, b = k is 0 or 3 ? -1 : 1; v[q + k] = at + along * a + across * b; uv[q + k] = new Vector4(a, b, 0, 0); more[q + k] = data; }
        }
        mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetUVs(1, more); Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false);
    }
}
