using System.Collections;
using UnityEngine;

/// <summary>Hit sparks, smears, afterimages, warning flash and slow motion. Everything is made in code.</summary>
public class Fx : MonoBehaviour
{
    static Fx one;
    public Material glow, ink, smear, ghost;

    ParticleSystem sparks;

    void Awake()
    {
        one = this;
        Shader.SetGlobalFloat(Impact, 0);
        sparks = new GameObject("Sparks").AddComponent<ParticleSystem>();
        sparks.Stop();
        var main = sparks.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(.08f, .3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(4, 15);
        main.startSize = new ParticleSystem.MinMaxCurve(.012f, .045f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = sparks.emission; emission.enabled = false;
        var slow = sparks.limitVelocityOverLifetime; slow.enabled = true; slow.limit = 1.5f; slow.dampen = .12f;
        var shape = sparks.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 48; shape.radius = .04f;
        var draw = sparks.GetComponent<ParticleSystemRenderer>();
        draw.renderMode = ParticleSystemRenderMode.Stretch; draw.velocityScale = .04f; draw.lengthScale = 1; draw.sharedMaterial = glow;

    }

    public static void Hit(Vector3 at, float row, Vector3 away, bool heavy)
    {
        if (!one) return;
        at = FollowCam.Side(at, row);
        one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));
        var p = new ParticleSystem.EmitParams { startColor = heavy ? new Color(1, .22f, .16f) : new Color(1, .8f, .76f) };
        one.sparks.Emit(p, heavy ? 44 : 18);
        one.StartCoroutine(one.Flash(at, heavy ? 1.7f : .8f));
        one.StartCoroutine(one.Burst(at, heavy ? 2.5f : 1.15f));
        if (heavy) one.StartCoroutine(one.Frame());
    }

    public static void Warn(Vector3 at) { if (one) one.StartCoroutine(one.Flash(FollowCam.Side(at, at.z), .5f)); }

    /// <summary>Paints a bent brush stroke from where the hand or foot was to where it is. It bulges away from the body and stays on the limb while she dashes.</summary>
    public static void Smear(Vector3 from, Transform limb, Transform body, Vector3 ahead, bool heavy, Color edge) { if (one) one.StartCoroutine(one.Paint(from, limb, body, ahead, heavy, edge)); }

    IEnumerator Paint(Vector3 from, Transform limb, Transform body, Vector3 ahead, bool heavy, Color edge)
    {
        const int n = 14;
        var at = new Vector3[n * 2]; var uv = new Vector2[n * 2]; var tri = new int[(n - 1) * 6];
        for (int i = 0; i < n; i++)
        {
            uv[i * 2] = new Vector2(i / (n - 1f), 0); uv[i * 2 + 1] = new Vector2(i / (n - 1f), 1);
            if (i == n - 1) break;
            int k = i * 6, v = i * 2; tri[k] = v; tri[k + 1] = v + 1; tri[k + 2] = v + 2; tri[k + 3] = v + 1; tri[k + 4] = v + 3; tri[k + 5] = v + 2;
        }
        var mesh = new Mesh { vertices = at, uv = uv, triangles = tri };
        var block = new MaterialPropertyBlock(); block.SetColor(Edge, edge);
        float shape = Random.Range(0, 50f), life = heavy ? .22f : .15f;
        var root = limb.root; from = FollowCam.Side(from, root.position.z);
        Vector3 Flat(Vector3 p) => FollowCam.Side(p, root.position.z);
        var far = Camera.main.transform.forward;
        for (float t = 0; t < life && limb; t += Time.deltaTime)
        {
            Vector3 to = Flat(limb.position), tail = from;
            // A stroke never comes from the front, also when she slides back to get room.
            float lead = Vector3.Dot(to - tail, ahead);
            if (lead < .5f) tail -= ahead * (.5f - lead);
            var way = to - tail; to += way.normalized * .1f;
            var mid = (tail + to) / 2; var bend = mid + (mid - Flat(body.position)).normalized * Mathf.Min(way.magnitude * .3f, .35f);
            for (int i = 0; i < n; i++)
            {
                float s = i / (n - 1f), wide = (heavy ? .22f : .13f) * s * (1 - Mathf.Pow(s, 9) * .8f) * (1 - t / life * .6f);
                var p = Vector3.Lerp(Vector3.Lerp(tail, bend, s), Vector3.Lerp(bend, to, s), s);
                var along = Vector3.Lerp(bend - tail, to - bend, s).normalized; var side = Vector3.Cross(far, along) * wide;
                at[i * 2] = p - side; at[i * 2 + 1] = p + side;
            }
            mesh.vertices = at; mesh.RecalculateBounds();
            block.SetVector(Age, new Vector4(t / life, shape));
            Graphics.DrawMesh(mesh, Matrix4x4.identity, smear, 0, null, 0, block, false, false);
            yield return null;
        }
        Destroy(mesh);
    }

    /// <summary>Leaves the pose of this moment standing for a blink.</summary>
    public static void Ghost(Fighter f, Color tone) { if (one) one.StartCoroutine(one.Fade(f, tone)); }

    IEnumerator Fade(Fighter f, Color tone)
    {
        var skins = f.GetComponentsInChildren<SkinnedMeshRenderer>();
        var shapes = new (Mesh mesh, Matrix4x4 at)[skins.Length];
        for (int i = 0; i < skins.Length; i++) { shapes[i] = (new Mesh(), skins[i].transform.localToWorldMatrix); skins[i].BakeMesh(shapes[i].mesh, true); }
        var block = new MaterialPropertyBlock(); block.SetFloat(Row, f.transform.position.z);
        const float life = .16f;
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            tone.a = .55f * (1 - t / life); block.SetColor(Edge, tone);
            foreach (var (mesh, at) in shapes) for (int s = 0; s < mesh.subMeshCount; s++) Graphics.DrawMesh(mesh, at, ghost, 0, null, s, block, false, false);
            yield return null;
        }
        foreach (var (mesh, _) in shapes) Destroy(mesh);
    }

    /// <summary>Slows the whole game for a moment (real seconds).</summary>
    public static void Slow(float scale, float seconds) { if (one) one.StartCoroutine(one.Slowly(scale, seconds)); }

    IEnumerator Slowly(float scale, float seconds)
    {
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = 1;
    }

    static readonly int Impact = Shader.PropertyToID("_Impact"), Age = Shader.PropertyToID("_Burst"), Edge = Shader.PropertyToID("_Edge"), Row = Shader.PropertyToID("_Row");
    float lastFrame = -9;

    /// <summary>Heavy hits: for a blink the whole picture is only black, white and red. At most about once a second, so it never flickers.</summary>
    IEnumerator Frame()
    {
        if (Time.unscaledTime - lastFrame < .9f) yield break;
        lastFrame = Time.unscaledTime;
        Shader.SetGlobalFloat(Impact, 1);
        for (int i = 0; i < 5; i++) yield return null;
        Shader.SetGlobalFloat(Impact, 0);
    }

    /// <summary>Torn ink splash at the point of the hit.</summary>
    IEnumerator Burst(Vector3 at, float size)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(q.GetComponent<Collider>());
        var r = q.GetComponent<Renderer>(); r.sharedMaterial = ink;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var block = new MaterialPropertyBlock();
        float shape = Random.Range(0, 50f), turn = Random.Range(0, 360f);
        const float life = .2f;
        for (float t = 0; t < life; t += Time.unscaledDeltaTime)
        {
            float a = t / life;
            q.transform.SetPositionAndRotation(at, Camera.main.transform.rotation * Quaternion.Euler(0, 0, turn));
            q.transform.localScale = Vector3.one * size * (.75f + .35f * Mathf.Sqrt(a));
            block.SetVector(Age, new Vector4(a, shape, 0, 0)); r.SetPropertyBlock(block);
            yield return null;
        }
        Destroy(q);
    }

    IEnumerator Flash(Vector3 at, float size)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(q.GetComponent<Collider>());
        q.GetComponent<Renderer>().sharedMaterial = glow;
        for (float t = 0; t < .1f; t += Time.unscaledDeltaTime)
        {
            q.transform.SetPositionAndRotation(at, Camera.main.transform.rotation * Quaternion.Euler(0, 0, 35));
            q.transform.localScale = new Vector3(size * (1 + t * 14), size * .16f * (1 - t * 9), 1);
            yield return null;
        }
        Destroy(q);
    }

    void OnDestroy() { Time.timeScale = 1; Shader.SetGlobalFloat(Impact, 0); }
}
