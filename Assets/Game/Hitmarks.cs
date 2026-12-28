using UnityEngine;

/// <summary>Draws all signs of Hits.cs as one mesh, one draw however many there are: for each two squares that face us, turned to the way of the blow, one behind the struck body and one before it. The shape is made in HitShape.hlsl.</summary>
[DefaultExecutionOrder(490)]
public class Hitmarks : MonoBehaviour
{
    readonly Vector3[] v = new Vector3[Hits.Most * 8]; readonly Vector4[] uv = new Vector4[Hits.Most * 8], more = new Vector4[Hits.Most * 8]; Mesh mesh; Material skin; bool empty = true;

    /// <summary>For the checks: the shader is there and the signs are drawn.</summary>
    public static bool Ready { get; private set; }
    /// <summary>For the checks: everything is as usual, only the signs are not drawn.</summary>
    public static bool Hidden;

    public static void Begin(GameObject on)
    {
        Hits.Clear(); Ready = Hidden = false; var shader = Resources.Load<Shader>("Hit"); if (!shader || !shader.isSupported) { Debug.LogWarning("Hit.shader is missing"); return; }
        var h = on.AddComponent<Hitmarks>(); h.skin = new Material(shader); h.mesh = new Mesh { name = "Hits" }; h.mesh.MarkDynamic(); var tri = new int[Hits.Most * 12];
        for (int i = 0; i < Hits.Most * 2; i++) { int q = i * 4, t = i * 6; tri[t] = q; tri[t + 1] = q + 1; tri[t + 2] = q + 2; tri[t + 3] = q; tri[t + 4] = q + 2; tri[t + 5] = q + 3; }
        h.mesh.vertices = h.v; h.mesh.SetUVs(0, h.uv); h.mesh.SetUVs(1, h.more); h.mesh.triangles = tri; h.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Ready = true;
    }
    void OnDestroy() { Destroy(mesh); Destroy(skin); }

    /// <summary>The square of one sign reaches from Rear to Front along the way of the blow and one to each side, in Mark.wide: the shader cannot draw outside it.</summary>
    const float Rear = -.70f, Front = 1.45f;
    static void Place(Hits.Mark m, out Vector3 at, out Vector3 along, out Vector3 across)
    {
        Vector3 right = FollowCam.View * Vector3.right, up = FollowCam.View * Vector3.up; float x = Vector3.Dot(m.way, right), y = Vector3.Dot(m.way, up), far = Mathf.Sqrt(x * x + y * y); if (far < .05f) { x = 1; y = 0; } else { x /= far; y /= far; }
        along = (right * x + up * y) * m.wide; across = (up * x - right * y) * m.wide; at = m.at + (m.size == Hits.Size.Drop ? Vector3.up * (.45f * m.age / m.life) : m.way * (.10f * m.wide * m.age / m.life));
    }
    /// <summary>For the checks: one of the four corners (0..3) of the square of a sign, in the world.</summary>
    public static Vector3 Corner(Hits.Mark m, int k) { Place(m, out var at, out var along, out var across); return at + along * (k < 2 ? Rear : Front) + across * (k is 0 or 3 ? -1 : 1); }

    void LateUpdate()
    {
        Hits.Step(Hits.Hand >= 0 ? Hits.Hand : Mathf.Min(Time.deltaTime, Blaze.Real), Hits.Hand >= 0 ? Hits.Hand : Blaze.Real); int live = Hits.Live; if (live == 0 && empty) return; empty = live == 0; if (empty) return;
        for (int i = 0; i < Hits.Most; i++)
        {
            var m = Hits.All[i]; if (!m.on) { for (int k = 0; k < 4; k++) v[i * 4 + k] = v[(Hits.Most + i) * 4 + k] = Vector3.zero; continue; }
            Place(m, out var at, out var along, out var across); var data = new Vector4(m.age / m.life, m.own, (int)m.look, (int)m.size);
            for (int half = 0; half < 2; half++)          // first all halves behind the bodies, then all before them
            {
                int q = (half * Hits.Most + i) * 4; bool none = half == 0 && m.size >= Hits.Size.Block;
                for (int k = 0; k < 4; k++) { float a = k is 0 or 1 ? Rear : Front, b = k is 0 or 3 ? -1.0f : 1.0f; v[q + k] = none ? Vector3.zero : at + along * a + across * b; uv[q + k] = new Vector4(a, b, half, (int)m.form); more[q + k] = data; }
            }
        }
        mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetUVs(1, more); if (!Hidden) Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false);
    }
}
