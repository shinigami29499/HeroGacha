using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Four weathers, chosen in the pause menu: a clear evening, rain, a thunderstorm, snow. Also tells the ground where the burning figures are, so they light it.
/// Lightning is a slow glow, never a flash: it takes a fifth of a second to rise, more than a second to fade and there are at least seven seconds between two.</summary>
public class Weather : MonoBehaviour
{
    public static readonly string[] Names = { "Evening", "Rain", "Thunder", "Snow" };
    public Material drops, bolt;
    class Sky { public float sun, wet, snow, fall, wind, light, colour; public Color tint; }
    static readonly Sky[] all =
    {
        new() { sun = 1, wet = 0, snow = 0, fall = 0, wind = 0, light = .20f, colour = -5, tint = new(1.03f, 1, .95f) },
        new() { sun = .15f, wet = .85f, snow = 0, fall = .45f, wind = -1.6f, light = .08f, colour = -12, tint = new(.86f, .95f, 1.03f) },
        new() { sun = 0, wet = 1, snow = 0, fall = 1, wind = -5.5f, light = -.14f, colour = -14, tint = new(.76f, .86f, 1.08f) },
        new() { sun = .35f, wet = 0, snow = .66f, fall = .85f, wind = -.7f, light = .14f, colour = -10, tint = new(.95f, 1, 1.07f) },
    };
    static readonly int Air = Shader.PropertyToID("_Air"), Fires = Shader.PropertyToID("_Fires"), Strike = Shader.PropertyToID("_Strike"), Fall = Shader.PropertyToID("_Fall"), Mid = Shader.PropertyToID("_Mid");

    static Weather one; static int kind = -1;
    public static int Kind { get { if (kind < 0) kind = Mathf.Clamp(PlayerPrefs.GetInt("weather", 0), 0, 3); return kind; } }
    /// <summary>Changes the weather at once.</summary>
    public static void Set(int k) { kind = k; PlayerPrefs.SetInt("weather", k); if (one) { one.share = 1; one.Apply(); } }

    Mesh mesh; ColorAdjustments grade; float share = 1, wet, snow, sun, next = 4, age = 99; LineRenderer[] lines; Vector3 foot; readonly Vector4[] fires = new Vector4[6]; MaterialPropertyBlock look;

    void Awake()
    {
        one = this; look = new MaterialPropertyBlock(); const int n = 620; var v = new Vector3[n * 4]; var uv = new Vector2[n * 4]; var r = new Vector4[n * 4]; var tri = new int[n * 6]; var dice = new System.Random(3); float R() => (float)dice.NextDouble();
        for (int i = 0; i < n; i++) { var q = new Vector4(R(), R(), R(), R()); for (int k = 0; k < 4; k++) { uv[i * 4 + k] = new Vector2(k % 2, k / 2); r[i * 4 + k] = q; } int a = i * 4, b = i * 6; tri[b] = a; tri[b + 1] = a + 2; tri[b + 2] = a + 1; tri[b + 3] = a + 1; tri[b + 4] = a + 2; tri[b + 5] = a + 3; }
        mesh = new Mesh { name = "Drops", vertices = v, uv = uv, triangles = tri }; mesh.SetUVs(1, r); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 500);
        var volume = FindAnyObjectByType<Volume>(); if (volume) volume.profile.TryGet(out grade);
        lines = new LineRenderer[3];
        for (int i = 0; i < 3; i++) { var g = new GameObject("Lightning"); g.transform.SetParent(transform); var l = lines[i] = g.AddComponent<LineRenderer>(); l.sharedMaterial = bolt; l.useWorldSpace = true; l.widthMultiplier = i == 0 ? .55f : .32f; l.widthCurve = AnimationCurve.Linear(0, 1, 1, .55f); l.shadowCastingMode = ShadowCastingMode.Off; l.enabled = false; }
        Apply();
    }

    void Apply()
    {
        var s = all[Kind]; if (share >= 1) { wet = s.wet; snow = s.snow; sun = s.sun; }
        if (grade) { grade.postExposure.Override(s.light); grade.colorFilter.Override(s.tint); grade.saturation.Override(s.colour); } Tell(0);
    }

    void Tell(float glow) { Shader.SetGlobalVector(Air, new Vector4(sun, wet, snow, glow)); Shader.SetGlobalVector(Strike, new Vector4(foot.x, .4f, foot.z, glow * .9f)); }

    void LateUpdate()
    {
        var cam = Camera.main; if (!cam) return; var s = all[Kind]; float dt = Time.deltaTime, glow = 0; var mid = Hero.One ? Hero.One.transform.position : Vector3.zero;
        if (Kind == 2)
        {
            if ((next -= dt) < 0) { next = Random.Range(7f, 13f); age = 0; Draw(mid); }
            age += dt; glow = Mathf.SmoothStep(0, 1, age / .20f) * Mathf.Exp(-Mathf.Max(0, age - .2f) * 2.6f); if (age > 3) glow = 0;
        }
        else age = 99;
        foreach (var l in lines) { l.enabled = glow > .01f; if (l.enabled) l.startColor = l.endColor = new Color(1, 1, 1, glow); } Tell(glow * .8f);
        for (int i = 0; i < 6; i++) { var h = i < Hero.Team.Count ? Hero.Team[i] : null; float want = h && h.Alive ? Foe.Left > 0 ? .30f + .45f * h.Stacks / Hero.Most + (h.Casting ? .6f : 0) : .16f : 0; var p = h ? h.transform.position + Vector3.up * .55f : Vector3.zero; fires[i] = new Vector4(p.x, p.y, p.z, Mathf.Lerp(fires[i].w, want, 1 - Mathf.Exp(-5 * dt))); }
        Shader.SetGlobalVectorArray(Fires, fires);
        if (s.fall <= 0) return; look.SetVector(Fall, new Vector4(s.fall, Kind == 3 ? 1 : 0, s.wind, 1 - FollowCam.Closeup)); look.SetVector(Mid, new Vector4(cam.transform.position.x, 0, mid.z + 1.5f, 0)); Graphics.DrawMesh(mesh, Matrix4x4.identity, drops, 0, null, 0, look, false, false);
    }

    /// <summary>A crooked line from the sky down behind the court, with two branches.</summary>
    void Draw(Vector3 mid)
    {
        foot = new Vector3(mid.x + Random.Range(-4.5f, 4.5f), 0, Random.Range(4.4f, 5.4f)); var p = new Vector3[18]; float x = 0;
        for (int i = 0; i < 18; i++) { float t = 1 - i / 17f; x += Random.Range(-.42f, .42f); p[i] = foot + new Vector3(x + t * 1.6f, t * 9, t * .6f); } p[17] = foot; lines[0].positionCount = 18; lines[0].SetPositions(p);
        for (int b = 1; b < 3; b++) { var q = new Vector3[7]; int from = b == 1 ? 8 : 12; float side = b == 1 ? 1 : -1; q[0] = p[from]; for (int i = 1; i < 7; i++) q[i] = q[i - 1] + new Vector3(side * Random.Range(.1f, .5f), -Random.Range(.15f, .45f), 0); lines[b].positionCount = 7; lines[b].SetPositions(q); }
    }

    /// <summary>Only for checks: lightning now.</summary>
    public static void Thunder() { if (one) one.next = 0; }
}
