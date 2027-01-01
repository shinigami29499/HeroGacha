using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Light and weather, chosen in the pause menu: evening, rain, thunder, snow, night. Every weather has a sun or moon with a real direction and clouds that cover only a part of the sky: light falls through the gaps, in beams, and moves over the ground (Light.hlsl).
/// Lightning is never a flicker: one single swell of light that takes a fifth of a second to rise and more than a second to fade, and there are at least seven seconds between two.</summary>
public class Weather : MonoBehaviour
{
    public static readonly string[] Names = { "Evening", "Rain", "Thunder", "Snow", "Night" };
    public Material drops, bolt, beam;
    public class Sky { public Vector3 sun; public Color light, sky, haze, tint; public float cover, edge, drift, day, wet, snow, fall, wind, beams, shine, colour; }
    // light: straight from the sun or moon; sky: reaches the shade too; cover: how much the clouds hide (.3 little .. .7 nearly all); beams: how clearly they are seen in the air
    static readonly Sky[] all =
    {
        new() { sun = new(.66f, .64f, -.39f), light = new(.98f, .66f, .28f), sky = new(.50f, .56f, .76f), haze = new(1, 1, 1), tint = new(1.03f, 1, .96f), cover = .40f, edge = .10f, drift = .012f, day = 1, beams = .10f, shine = .18f, colour = -4 },
        new() { sun = new(-.62f, .74f, .26f), light = new(.80f, .72f, .52f), sky = new(.53f, .63f, .78f), haze = new(.62f, .95f, 1.35f), tint = new(.98f, 1, 1.02f), cover = .47f, edge = .09f, drift = .028f, day = .6f, wet = .85f, fall = .45f, wind = -1.6f, beams = .20f, shine = .16f, colour = -6 },
        new() { sun = new(.60f, .72f, .34f), light = new(.70f, .69f, .60f), sky = new(.41f, .50f, .72f), haze = new(.45f, .75f, 1.35f), tint = new(.95f, .98f, 1.04f), cover = .53f, edge = .08f, drift = .05f, day = .35f, wet = 1, fall = 1, wind = -5.5f, beams = .20f, shine = .10f, colour = -6 },
        new() { sun = new(.45f, .74f, -.50f), light = new(.62f, .52f, .34f), sky = new(.50f, .60f, .80f), haze = new(.85f, 1.1f, 1.5f), tint = new(1, 1, 1.03f), cover = .46f, edge = .11f, drift = .014f, day = .7f, snow = .66f, fall = .85f, wind = -.7f, beams = .13f, shine = .12f, colour = -6 },
        new() { sun = new(-.20f, .69f, .69f), light = new(.46f, .64f, 1.0f), sky = new(.22f, .29f, .52f), haze = new(.22f, .42f, 1.0f), tint = new(.97f, 1, 1.03f), cover = .42f, edge = .09f, drift = .013f, day = 0, wet = .55f, beams = .26f, shine = .12f, colour = 0 },
    };
    const int FiresMost = Amounts.TeamMost + 1;          // a light for every body, both sisters of Evamor; as many as _Fires in Light.hlsl and the loop in Floor.shader
    static readonly int Air = Shader.PropertyToID("_Air"), Fires = Shader.PropertyToID("_Fires"), Strike = Shader.PropertyToID("_Strike"), Fall = Shader.PropertyToID("_Fall"), Mid = Shader.PropertyToID("_Mid"), Sun = Shader.PropertyToID("_Sun"), SunTone = Shader.PropertyToID("_SunTone"), SkyTone = Shader.PropertyToID("_SkyTone"), Cloud = Shader.PropertyToID("_Cloud"), Haze = Shader.PropertyToID("_HazeTone"), Own = Shader.PropertyToID("_Own");

    /// <summary>The light of the place the fight is in (Scenery.cs), in dry evening weather; null: the evening of the court. Rain, snow and night are the same everywhere.</summary>
    public static Sky Own_ { get; private set; }
    static Vector4[] lamps;
    /// <summary>A place of the story: its light and its six lamps (w: strength), or null for those of the court.</summary>
    public static void At(Sky light, Vector4[] own) { Own_ = light; lamps = own; if (one) one.Apply(); }
    static Sky Here => Kind == 0 && Own_ != null ? Own_ : all[Kind];

    static Weather one; static int kind = -1;
    public static int Kind { get { if (kind < 0) kind = Mathf.Clamp(Saved.Weather, 0, all.Length - 1); return kind; } }
    /// <summary>What falls on the ground now.</summary>
    public static bool Raining => all[Kind].fall > 0 && !Snowing; public static bool Snowing => all[Kind].snow > 0;
    /// <summary>Only for checks: where the last lightning came down.</summary>
    public static Vector3 Struck => one ? one.foot : default;
    /// <summary>Changes the weather at once. Marks and craters of the old one close.</summary>
    public static void Set(int k) { if (k != Kind) { Crater.Shut(); Marks.Shut(); } kind = k; Saved.Weather = k; if (one) one.Apply(); }

    /// <summary>Only for checks: from this moment on the sky and the ground look the same in every run. The clouds start at a fixed place instead of where the dice fell before the seed was set, and what
    /// flickers, drifts and falls in the shaders counts from now instead of from when the game was started. Free gives the shaders their clock back.</summary>
    public static void Hold() { if (!one) return; one.drift = new Vector2(17, 23); Shader.SetGlobalFloat("_Since", Time.time); one.Tell(); }
    public static void Free() => Shader.SetGlobalFloat("_Since", 0);

    Mesh mesh, strips; ColorAdjustments grade; float next = 4, glow; LineRenderer[] lines; Vector3 foot; Vector2 drift; readonly Vector4[] fires = new Vector4[FiresMost]; MaterialPropertyBlock look;
    public const float Reach = 1.9f, Gathers = .6f, Falls = .05f;          // metres around the lightning in which it hits; seconds it gathers, seconds from the bolt to the blow
    public static int Strikes, Hits, Burnt;                  // for the checks

    void Awake()
    {
        one = this; Strikes = Hits = Burnt = 0; look = new MaterialPropertyBlock(); mesh = Squares(620, "Drops"); strips = Squares(26, "Beams"); drift = new Vector2(Random.Range(0, 40f), Random.Range(0, 40f));
        var volume = FindAnyObjectByType<Volume>(); if (volume) volume.profile.TryGet(out grade); lines = new LineRenderer[18];
        for (int i = 0; i < lines.Length; i++) { var g = new GameObject("Lightning"); g.transform.SetParent(transform); var l = lines[i] = g.AddComponent<LineRenderer>(); l.sharedMaterial = bolt; l.useWorldSpace = true; l.shadowCastingMode = ShadowCastingMode.Off; l.enabled = false; }
        Apply();
    }

    static Mesh Squares(int n, string name)
    {
        var v = new Vector3[n * 4]; var uv = new Vector2[n * 4]; var r = new Vector4[n * 4]; var tri = new int[n * 6]; var dice = new System.Random(3); float R() => (float)dice.NextDouble();
        for (int i = 0; i < n; i++) { var q = new Vector4(R(), R(), R(), R()); for (int k = 0; k < 4; k++) { uv[i * 4 + k] = new Vector2(k % 2, k / 2); r[i * 4 + k] = q; } int a = i * 4, b = i * 6; tri[b] = a; tri[b + 1] = a + 2; tri[b + 2] = a + 1; tri[b + 3] = a + 1; tri[b + 4] = a + 2; tri[b + 5] = a + 3; }
        var m = new Mesh { name = name, vertices = v, uv = uv, triangles = tri }; m.SetUVs(1, r); m.bounds = new Bounds(Vector3.zero, Vector3.one * 500); return m;
    }

    void Apply()
    {
        var s = Here; if (grade) { grade.postExposure.Override(s.shine); grade.colorFilter.Override(s.tint); grade.saturation.Override(s.colour); }
        var d = s.sun.normalized; Shader.SetGlobalVector(Sun, new Vector4(d.x, d.y, d.z, 1)); Shader.SetGlobalVector(SunTone, s.light); Shader.SetGlobalVector(SkyTone, s.sky); Shader.SetGlobalVector(Haze, s.haze); Shader.SetGlobalVector(Own, Glowing(s)); StopAllCoroutines(); foreach (var l in lines) l.enabled = false; glow = 0; Quality.Turn(d); Tell();
    }

    /// <summary>What glows by itself (fire, holy light) is taken out of the weather's grading again, see Shine in Ink.hlsl: exposure and colour filter come after it, so it gets the inverse beforehand. The evening is the
    /// measure and stays as it is. 1.15: the filter comes after the tone curve, which bends. w: on snow the light covers more of the white ground.</summary>
    static Vector4 Glowing(Sky s)
    {
        var e = all[0]; float more = Mathf.Pow(2, e.shine - s.shine); float Back(float from, float to) => more * Mathf.Pow(Mathf.GammaToLinearSpace(from) / Mathf.GammaToLinearSpace(to), 1.15f) - 1;
        return new Vector4(Back(e.tint.r, s.tint.r), Back(e.tint.g, s.tint.g), Back(e.tint.b, s.tint.b), Mathf.Clamp01(s.snow * 1.6f) * .6f);
    }

    void Tell() { var s = Here; Shader.SetGlobalVector(Air, new Vector4(s.day, s.wet, s.snow, glow * .55f)); Shader.SetGlobalVector(Strike, new Vector4(foot.x, 1.2f, foot.z, glow * 1.5f)); Shader.SetGlobalVector(Cloud, new Vector4(drift.x, drift.y, s.cover, s.edge)); }

    // ---------------------------------------------------------------- the same light for the figures

    static float Hash(float x, float y) { float F(float v) => v - Mathf.Floor(v); x = F(x * .1031f); y = F(y * .1030f); float d = x * (y + 33.33f) + y * (x + 33.33f); x += d; y += d; return F((x + y) * x); }
    static float Noise(Vector2 p) { float ix = Mathf.Floor(p.x), iy = Mathf.Floor(p.y), x = p.x - ix, y = p.y - iy; x = x * x * (3 - 2 * x); y = y * y * (3 - 2 * y); return Mathf.Lerp(Mathf.Lerp(Hash(ix, iy), Hash(ix + 1, iy), x), Mathf.Lerp(Hash(ix, iy + 1), Hash(ix + 1, iy + 1), x), y); }
    /// <summary>0..1: does the sun or moon reach this place? The same sum as Open in Light.hlsl.</summary>
    public static float Open(Vector3 w)
    {
        if (!one) return 1; var s = Here; var d = s.sun.normalized; float up = Mathf.Max(d.y, .2f); var q = new Vector2(w.x + d.x / up * (9 - w.y), w.z + d.z / up * (9 - w.y)) * .15f + one.drift;
        float n = Noise(q) * .60f + Noise(q * 2.3f + Vector2.one * 4) * .27f + Noise(q * 5.1f + Vector2.one * 9) * .13f, t = Mathf.Clamp01((n - s.cover + s.edge) / (2 * s.edge)); return t * t * (3 - 2 * t);
    }
    static readonly Vector3[] Lamps = { new(-4.6f, 1.3f, 5.2f), new(3.4f, 1.3f, 5.2f), new(-7.6f, 1.2f, 4.7f), new(8.1f, 1.2f, 4.7f), new(-24.6f, 1.3f, 5.2f), new(23.4f, 1.3f, 5.2f) };

    /// <summary>What lights a figure at this place. way: direction to the strongest light, w: share of sun or moon; drop: x and z of the shadow for each metre of height, z: how dark it is.</summary>
    public static void Lit(Vector3 at, out Vector4 way, out Vector4 tone, out Vector4 drop)
    {
        if (!one) { way = new Vector4(.5f, .62f, -.6f, 1); tone = Vector4.zero; drop = new Vector4(-.42f, .55f, 1, 0); return; }
        var s = Here; var d = s.sun.normalized; float open = Open(at), power = Mathf.Max(s.light.r, Mathf.Max(s.light.g, s.light.b)), a = (.12f + open) * power * 1.4f, sum = a; var sumWay = d * a; var off = new Vector2(-d.x, -d.z) / Mathf.Max(d.y, .3f) * a;
        void Add(Vector3 lamp, float k) { if (k < .01f) return; var to = lamp - at; sumWay += to.normalized * k; off += Vector2.ClampMagnitude(new Vector2(-to.x, -to.z) / Mathf.Max(lamp.y, .5f), 1.5f) * k; sum += k; }
        float lamp = Mathf.Lerp(1.5f, .35f, s.day); if (lamps == null) foreach (var l in Lamps) Add(l, Mathf.Exp(-(l - at).sqrMagnitude * .13f) * lamp); else foreach (var l in lamps) Add(l, Mathf.Exp(-((Vector3)l - at).sqrMagnitude * .13f) * lamp * l.w); if (one.glow > .02f) Add(one.foot + Vector3.up * 2.2f, Mathf.Exp(-(one.foot - at).sqrMagnitude * .04f) * one.glow * 3);
        // The front stays readable: a light from behind shades the body as if it came from the side; that it is behind is seen at the bright edge and the shadow.
        var k_ = sumWay.normalized; k_.z = -Mathf.Abs(k_.z) * .7f - .12f; k_ = k_.normalized; way = new Vector4(k_.x, k_.y, k_.z, open); tone = new Vector4(s.light.r, s.light.g, s.light.b, 1);
        // Where the sun throws real shadows (Quality) the painted one is left to the lamps alone, and to the ground right under the feet.
        if (Quality.Now.Real) { float lamps = sum - a; off -= new Vector2(-d.x, -d.z) / Mathf.Max(d.y, .3f) * a; off /= Mathf.Max(lamps, .3f); drop = new Vector4(off.x, off.y, Mathf.Clamp(.16f + .16f * (1 - open) + lamps * .55f, 0, .8f), 0); return; }
        off /= sum; drop = new Vector4(off.x, off.y, Mathf.Clamp(.18f + sum * .95f, 0, 1), 0);
    }

    // ---------------------------------------------------------------- every picture

    void LateUpdate()
    {
        var cam = Camera.main; if (!cam) return; var s = Here; float dt = Time.deltaTime; var mid = Hero.One ? Hero.One.transform.position : Vector3.zero; drift += new Vector2(s.drift, s.drift * .35f) * dt;
        if ((Playground.On ? wish != null : Kind == 2) && (next -= dt) < 0) { next = Random.Range(7.5f, 13f); StartCoroutine(Thunderbolt(mid)); }
        Tell();
        for (int i = 0; i < FiresMost; i++) { var h = i < Hero.Team.Count ? Hero.Team[i] : null; float want = h && h.Alive ? Foe.Left > 0 ? .30f + .45f * h.Stacks / Hero.Most + (h.Casting ? .6f : 0) : .16f : 0; var p = h ? h.transform.position + Vector3.up * .55f : Vector3.zero; fires[i] = new Vector4(p.x, p.y, p.z, Mathf.Lerp(fires[i].w, want * Mathf.Lerp(1.5f, 1, s.day), 1 - Mathf.Exp(-5 * dt))); }
        Shader.SetGlobalVectorArray(Fires, fires); float x = cam.transform.position.x;
        look.SetVector(Mid, new Vector4(x, 0, mid.z + 1.5f, s.beams)); Graphics.DrawMesh(strips, Matrix4x4.identity, beam, 0, null, 0, look, false, false);
        if (s.fall <= 0 && Quality.Now.rich > 1 && (motes ??= Motes()) is { } dust) { look.SetVector(Fall, new Vector4(Quality.Now.rich * .4f, 0, 0, 1)); Graphics.DrawMesh(mesh, Matrix4x4.identity, dust, 0, null, 0, look, false, false); }
        if (s.fall <= 0) return; look.SetVector(Fall, new Vector4(s.fall, Kind == 3 ? 1 : 0, s.wind, 1)); Graphics.DrawMesh(mesh, Matrix4x4.identity, drops, 0, null, 0, look, false, false);
    }

    /// <summary>Dust in the light of dry weather, only on the upper levels of the picture.</summary>
    Material motes; static Material Motes() { var shader = Resources.Load<Shader>("Motes"); return shader && shader.isSupported ? new Material(shader) { hideFlags = HideFlags.DontSave } : null; }
    void OnDestroy() { if (motes) Destroy(motes); }

    // ---------------------------------------------------------------- lightning

    /// <summary>A jagged way between two places: the middle is pushed aside again and again, each time less.</summary>
    static Vector3[] Jag(Vector3 a, Vector3 b, float wild, int steps)
    {
        int n = 1 << steps; var p = new Vector3[n + 1]; p[0] = a; p[n] = b;
        for (int d = n; d > 1; d /= 2) { for (int i = d / 2; i < n; i += d) p[i] = (p[i - d / 2] + p[i + d / 2]) / 2 + Vector3.Scale(Random.insideUnitSphere, new Vector3(1, .45f, .6f)) * wild; wild *= .54f; } return p;
    }

    void Line(int i, Vector3[] p, float wide, float thin = .35f) { var l = lines[i]; l.positionCount = p.Length; l.SetPositions(p); l.widthMultiplier = wide; l.widthCurve = AnimationCurve.Linear(0, 1, 1, thin); }
    void Bright(int from, int to, float a) { a = Mathf.Clamp01(a); for (int i = from; i < to; i++) { lines[i].enabled = a > .02f; lines[i].startColor = lines[i].endColor = new Color(1, 1, 1, a); } }

    /// <summary>It gathers over a spot, comes down, bursts the floor and throws down everybody who stands there, enemies and heroes. A standing Fire Dome holds it off; under the petals of Sanctuary it hurts less and throws nobody.</summary>
    IEnumerator Thunderbolt(Vector3 mid)
    {
        Foe aim = null; foreach (var f in Fighter.All) if (f is Foe e && e.Alive && (e.transform.position - mid).magnitude < 5.5f && (!aim || Random.value < .4f)) aim = e;
        foot = wish is { } there ? there : aim ? aim.transform.position : new Vector3(mid.x + Random.Range(-3.5f, 3.5f), 0, Random.Range(-.8f, 2.6f)); foot.y = 0; foot.x = Mathf.Clamp(foot.x, -Fighter.Edge, Fighter.Edge); wish = null;
        Areas.Show(Areas.Kind.Danger, Areas.Sign.Bolt, foot, Reach, Gathers + Falls);
        // Lines 0..5: the bolt and its branches, 6..7 rings, 8..17 small arcs over the ground.
        void Arcs(float near, float far) { for (int i = 8; i < 18; i++) { float w = (i - 8) * .628f + Random.Range(-.25f, .25f); var d = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)); float r = far * Random.Range(.6f, 1); Line(i, Jag(foot + d * near + Vector3.up * .05f, foot + d * r + Vector3.up * .05f, r * .22f, 3), .22f, .4f); } }
        Arcs(.9f, .35f); for (float t = 0; t < Gathers; t += Time.deltaTime) { float a = t / Gathers; Bright(8, 18, a * a * .55f); glow = a * a * .10f; yield return null; }
        var top = foot + new Vector3(Random.Range(-2.2f, 2.2f), 10.5f, 2.6f); var way = Jag(top, foot + Vector3.up * .02f, 1.15f, 6); Line(0, way, .95f, .75f);
        for (int b = 1; b < 6; b++) { int from = Random.Range(14, 54); float side = b % 2 == 0 ? 1 : -1, l = Random.Range(.9f, 2.2f); Line(b, Jag(way[from], way[from] + new Vector3(side * l, -l * Random.Range(.5f, .9f), Random.Range(-.3f, .3f)), l * .28f, 4), .50f, .15f); }
        Arcs(.15f, 2.5f); Strikes++; bool hit = false;
        for (float t = 0; t < 2.4f; t += Time.deltaTime)
        {
            float rise = Mathf.SmoothStep(0, 1, t / .2f); glow = Mathf.Max(glow * (t < .2f ? 1 : 0), rise * Mathf.Exp(-Mathf.Max(0, t - .22f) * 2.5f)); Bright(0, 6, rise * Mathf.Exp(-Mathf.Max(0, t - .22f) * 4.2f)); Bright(8, 18, rise * Mathf.Exp(-Mathf.Max(0, t - .25f) * 3.2f) * .85f);
            for (int r = 0; r < 2; r++) { float a = Mathf.Clamp01((t - .05f - r * .10f) / .6f), wide = Mathf.Lerp(.2f, 3.3f - r * 1.1f, 1 - (1 - a) * (1 - a)); var p = new Vector3[49]; for (int i = 0; i < 49; i++) { float w = i * Mathf.PI / 24; p[i] = foot + new Vector3(Mathf.Cos(w) * wide, .06f + r * .22f, Mathf.Sin(w) * wide); } Line(6 + r, p, .55f * (1 - .5f * a), 1); Bright(6 + r, 7 + r, a > 0 ? (1 - a) * .8f : 0); }
            if (!hit && t > Falls) { hit = true; Impact(); }
            yield return null;
        }
        glow = 0; Bright(0, 18, 0);
    }

    void Impact()
    {
        Surroundings.Thunder(); Fx.Struck(foot, true); var by = Hero.One; if (!by) return;
        foreach (var f in Fighter.All.ToArray())
        {
            if (!f.Alive || f.Safe) continue; var d = f.transform.position - foot; d.y = 0; if (d.magnitude > Reach) continue; var high = f.Drawn + Vector3.up * .7f;
            if (f is Hero { Guarding: true } h) { Fx.Block(high, Vector3.up, true, h); h.Absorb(h.maxHealth * .28f); continue; } var hero = f as Hero; if (hero && hero.Warded(hero)) continue; if (hero) Burnt++; else Hits++;
            f.Take(f is Hero ? f : by, new Fighter.Strike { damage = f.maxHealth * .28f, freeze = .1f, push = 4, heavy = true, weight = 1 }, high); if (f.Alive && !f.Safe) f.Stagger((d.sqrMagnitude < .01f ? Vector3.right : d.normalized) * 3.2f, Defence.Held);          // safe now: Unbroken Vow has held, and she stands
        }
    }

    /// <summary>Only for checks: what lightning does to everybody at this place, at once and without the bolt.</summary>
    public static void Smite(Vector3 at) { if (one) { at.y = 0; one.foot = at; one.Impact(); } }
    /// <summary>Only for checks: lightning now, and where.</summary>
    public static void Thunder(Vector3? at = null) { if (one) { one.next = 0; one.wish = at; } }
    Vector3? wish;
}
