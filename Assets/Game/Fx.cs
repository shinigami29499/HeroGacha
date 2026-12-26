using System.Collections;
using UnityEngine;

/// <summary>Hit sparks, smears, afterimages, warning flash and slow motion. Everything is made in code.</summary>
public class Fx : MonoBehaviour
{
    static Fx one;
    public Material glow, rock, soft, puff, fire, cel, flame, shell;

    ParticleSystem sparks, dust, lines, embers, rocks;

    /// <summary>Solid balls of smoke that swell and are eaten away.</summary>
    static ParticleSystem Balls(string name, Material skin, int most)
    {
        var p = new GameObject(name).AddComponent<ParticleSystem>(); p.Stop();
        var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = most; m.loop = true; m.gravityModifier = -.06f; m.startRotation3D = true;
        var none = p.emission; none.enabled = false;
        var drag = p.limitVelocityOverLifetime; drag.enabled = true; drag.limit = .35f; drag.dampen = .13f;
        var grow = p.sizeOverLifetime; grow.enabled = true; grow.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .35f, 0, 5), new Keyframe(.3f, 1), new Keyframe(1, .8f)));
        var fade = p.colorOverLifetime; fade.enabled = true;
        var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }); fade.color = g;
        var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = Ball(); r.sharedMaterial = skin; r.alignment = ParticleSystemRenderSpace.World;
        p.Play(); return p;
    }

    void Awake()
    {
        one = this; night = dark = 0;
        Shader.SetGlobalFloat(Impact, 0); Shader.SetGlobalFloat(Dim, 0); Shader.SetGlobalVector(Flare, Vector4.zero);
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
        draw.renderMode = ParticleSystemRenderMode.Stretch; draw.velocityScale = .05f; draw.lengthScale = 1; draw.sharedMaterial = glow;

        lines = new GameObject("Speed lines").AddComponent<ParticleSystem>();
        lines.Stop();
        var l = lines.main; l.simulationSpace = ParticleSystemSimulationSpace.World; l.maxParticles = 80; l.loop = true;
        var no = lines.emission; no.enabled = false;
        var thin = lines.sizeOverLifetime; thin.enabled = true; thin.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
        var long_ = lines.GetComponent<ParticleSystemRenderer>();
        long_.renderMode = ParticleSystemRenderMode.Stretch; long_.velocityScale = .22f; long_.lengthScale = 1; long_.sharedMaterial = glow;
        lines.Play();

        // Slow glowing flakes: they stay a moment after a hit, and a few always rise from the burning stage.
        embers = new GameObject("Embers").AddComponent<ParticleSystem>();
        embers.Stop();
        var b = embers.main; b.simulationSpace = ParticleSystemSimulationSpace.World; b.maxParticles = 160; b.loop = true; b.gravityModifier = -.05f;
        b.startLifetime = new ParticleSystem.MinMaxCurve(2, 4); b.startSpeed = 0; b.startSize = new ParticleSystem.MinMaxCurve(.02f, .05f); b.startColor = new Color(1.3f, .45f, .1f, .8f);
        var few = embers.emission; few.rateOverTime = 5;
        var area = embers.shape; area.shapeType = ParticleSystemShapeType.Box; area.scale = new Vector3(9, 1.6f, .1f);
        var air = embers.limitVelocityOverLifetime; air.enabled = true; air.limit = .5f; air.dampen = .09f;
        var drift = embers.noise; drift.enabled = true; drift.strength = .35f; drift.frequency = .7f;
        var less = embers.sizeOverLifetime; less.enabled = true; less.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 1, 1, 0));
        embers.GetComponent<ParticleSystemRenderer>().sharedMaterial = glow;
        embers.Play();

        rocks = new GameObject("Rocks").AddComponent<ParticleSystem>();
        rocks.Stop();
        var k = rocks.main; k.simulationSpace = ParticleSystemSimulationSpace.World; k.maxParticles = 80; k.loop = true; k.gravityModifier = 1.25f; k.startRotation3D = true;
        var off = rocks.emission; off.enabled = false;
        var spin = rocks.rotationOverLifetime; spin.enabled = true; spin.separateAxes = true;
        var end = rocks.sizeOverLifetime; end.enabled = true; end.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 1), new Keyframe(.7f, 1), new Keyframe(1, 0)));
        var cool = rocks.colorOverLifetime; cool.enabled = true;
        var cg = new Gradient(); cg.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.35f, 1) }); cool.color = cg;
        var stone = rocks.GetComponent<ParticleSystemRenderer>(); stone.renderMode = ParticleSystemRenderMode.Mesh; stone.mesh = Splinter(); stone.sharedMaterial = rock; stone.alignment = ParticleSystemRenderSpace.World;
        rocks.Play(); 

        dust = Balls("Dust", puff, 90); gameObject.AddComponent<Blaze>().skin = flame;
        bowl = Turned(48, 14, t => new Vector2(Mathf.Cos(t * Mathf.PI * .5f), Mathf.Sin(t * Mathf.PI * .5f))); flash = Quad(); star = Star(); pyre = Turned(32, 14, t => new Vector2(.66f * Mathf.Sin(Mathf.PI * Mathf.Pow(t, .42f)) * (1 - .45f * t), t * 2.7f));          // a closed drop, so no ring is seen from above
        plane = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(-.5f, .5f), new Vector3(.5f, .5f), new Vector3(.5f, -.5f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f) };
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += DrawTrail;
    }

    Mesh star, flash, pyre, bowl;
    const int Facet = 6, Flash = 8, Tail = 14, Floor = 15;               // kinds in Cel.shader
    static bool Cold(Color tone) => tone.g > tone.r;

    static float night, dark;
    /// <summary>1: the garden sinks into a red night, only fire and figures stay bright.</summary>
    public static float Night { set => dark = value; }

    /// <summary>Strength gathers in fist or foot before a strong blow: torn stripes close in on a small white core.</summary>
    public static void Charge(Transform limb, float seconds, int weight, Color tone) { if (one && seconds > .05f) one.StartCoroutine(one.Gather(limb, seconds, weight, tone)); }

    IEnumerator Gather(Transform limb, float seconds, int weight, Color tone)
    {
        float own = Random.Range(0, 50f), spin = Random.value < .5f ? -1 : 1;
        for (float t = 0; t < seconds && limb; t += Time.deltaTime)
        {
            float a = t / seconds, size = Mathf.Lerp(.27f + .03f * weight, .09f, a * a);
            if (FollowCam.Closeup < .02f)                                          // the close-up stays free of it
                for (int i = 0; i < 3; i++)
                {
                    for (int k = 0; k < 11; k++) { float s = k / 10f, w = spin * (i * 2.094f + t * 13 + s * 2.8f), r = size * (.15f + 1.25f * s); Blaze.P[k] = limb.position + FollowCam.View * new Vector3(Mathf.Cos(w) * r, Mathf.Sin(w) * r, -.06f); }
                    Blaze.Strip(11, size * .34f, 0, 1, 1, own + i * 7, 0, Cold(tone));
                }
            yield return null;
        }
    }

    /// <summary>One tongue of fire behind a limb, for one picture (see Flames).</summary>
    public static void Tongue(Mesh shape, float heat, float own, Color tone)
    {
        if (!one) return;
        var look = one.look ??= new MaterialPropertyBlock(); var core = Warm(tone); if (tone.r > tone.g) tone = new Color(1.05f, .07f, .05f);
        look.SetVector(Age, new Vector4(heat, own, Tail, 0)); look.SetColor(Edge, tone); look.SetColor(Core, core); Graphics.DrawMesh(shape, Matrix4x4.identity, one.cel, 0, null, 0, look, false, false);
    }

    /// <summary>A flame on a burning body; called again and again.</summary>
    public static void Ablaze(Transform body, Color tone)
    {
        if (!one) return;
        var off = new Vector3(Random.Range(-.16f, .16f), Random.Range(.05f, .75f), Random.Range(-.12f, .02f)); Solid(one.pyre, Floor, body.position + off, Quaternion.Euler(0, Random.Range(0, 360), 0), Random.Range(.13f, .20f), .5f, tone, .2f, 1, body);
        Flakes(body.position + off, Vector3.up * .5f, tone, 1, .1f);
    }

    /// <summary>Warm sparks rise around a body that heals.</summary>
    public static void Mend(Vector3 at)
    {
        if (!one) return;
        float a = Random.Range(0, 6.28f); one.embers.Emit(new ParticleSystem.EmitParams { position = at + new Vector3(Mathf.Cos(a) * .4f, Random.Range(.05f, .5f), Mathf.Sin(a) * .4f), velocity = Vector3.up * 1.1f, startSize = Random.Range(.05f, .09f), startLifetime = .8f, startColor = new Color(.75f, 1.5f, .35f) }, 1);
    }

    /// <summary>A quick step leaves a small fire on the floor.</summary>
    public static void Track(Vector3 at, float size, Color tone)
    {
        if (!one) return;
        at.y = .015f; Solid(one.pyre, Floor, at, Quaternion.Euler(0, Random.Range(0, 360), 0), .13f * size, .62f, tone, .15f);
        if (Random.value < .6f) Flakes(at + Vector3.up * .1f, Vector3.up * .3f, tone, 1, .1f);
    }

    /// <summary>A blow lands. weight: 0 light, 1 heavy .. 4 finisher. A white heart, tongues of fire that curl away from it; strong blows send a ring of flames over the floor.</summary>
    public static void Hit(Vector3 at, Vector3 away, int weight, Color tone)
    {
        if (!one) return;
        var foot = new Vector3(at.x, .03f, at.z) + away * .15f; at += FollowCam.Near * .35f;
        bool heavy = weight > 0, cold = Cold(tone); float size = heavy ? .80f + .13f * weight : .50f;
        one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));
        one.sparks.Emit(new ParticleSystem.EmitParams { startColor = Warm(tone) }, heavy ? 8 + 3 * weight : 4);
        Flakes(at, away, tone, heavy ? 10 + 5 * weight : 4, size * .4f);
        Blaze.Burst(at, away, heavy ? 11 + 2 * weight : 7, size, heavy ? .46f : .30f, cold); Blaze.Burst(at + FollowCam.Near * .05f, away, 5, size * .55f, heavy ? .34f : .22f, cold);
        Solid(one.flash, Flash, at + FollowCam.Near * .15f, FollowCam.View, size * 1.15f, heavy ? .16f : .11f, tone, .3f, whole: heavy ? .7f : .3f);
        one.StartCoroutine(one.Light(at, tone, heavy ? .9f + .25f * weight : .4f, heavy ? 2.3f + .25f * weight : 1.45f, heavy ? .5f : .25f, heavy ? .3f + .06f * weight : 0));
        if (!heavy) return;
        Blaze.Wall(foot, .15f, size * 1.35f, .30f + .06f * weight, 11 + 3 * weight, .46f, cold);
        if (weight == 2) Erupt(foot + Vector3.forward * .35f, tone, .6f + .08f * weight);
    }

    /// <summary>Balls of smoke or fire that roll away from a spot.</summary>
    static void Roll(ParticleSystem what, Vector3 at, Vector3 way, int count, float size, Color tone, float wild)
    {
        for (int i = 0; i < count; i++)
            what.Emit(new ParticleSystem.EmitParams
            {
                position = at + Random.insideUnitSphere * size * .7f, velocity = way * Random.Range(.4f, 1.2f) + Random.insideUnitSphere * wild + Vector3.up * wild * .3f,
                startSize = size * Random.Range(.6f, 1.5f), startLifetime = Random.Range(.38f, .7f), startColor = tone, rotation3D = Random.insideUnitSphere * 360,
            }, 1);
    }

    static void Flakes(Vector3 at, Vector3 away, Color tone, int count, float wide)
    {
        for (int i = 0; i < count; i++)
            one.embers.Emit(new ParticleSystem.EmitParams
            {
                position = at + (Vector3)Random.insideUnitCircle * wide, velocity = (Vector3)Random.insideUnitCircle * 2.4f + away * Random.Range(0, 2.2f) + Vector3.up * .5f,
                startSize = Random.Range(.025f, .075f), startLifetime = Random.Range(.35f, .95f), startColor = Color.Lerp(tone, Warm(tone), Random.value),
            }, 1);
    }

    /// <summary>The floor breaks open: flames wind up as a pillar, a ring of fire runs out around its foot, splinters fly.</summary>
    public static void Erupt(Vector3 foot, Color tone, float size)
    {
        if (!one) return;
        one.StartCoroutine(one.Pillar(foot, 1.9f * size, .30f * size, .62f, Cold(tone))); Blaze.Wall(foot, .1f, .95f * size, .42f * size, 11, .50f, Cold(tone)); Splinters(foot, tone, size, 5 + (int)(5 * size)); Flakes(foot, Vector3.up * .8f, tone, 8, .3f);
    }

    static void Splinters(Vector3 foot, Color tone, float size, int count)
    {
        for (int i = 0; i < count; i++)
            one.rocks.Emit(new ParticleSystem.EmitParams
            {
                position = foot + new Vector3(Random.Range(-.35f, .35f), .05f, Random.Range(-.2f, .2f)) * size, velocity = new Vector3(Random.Range(-2.2f, 2.2f), Random.Range(2.2f, 5.2f), Random.Range(-1.6f, .8f)) * Mathf.Sqrt(size),
                startSize = Random.Range(.05f, .15f) * size, startLifetime = Random.Range(.55f, .9f), startColor = Warm(tone), rotation3D = Random.insideUnitSphere * 360, angularVelocity3D = Random.insideUnitSphere * 700,
            }, 1);
    }

    /// <summary>Six strips of flame wind around each other, shoot up and are eaten from below.</summary>
    IEnumerator Pillar(Vector3 foot, float high, float wide, float life, bool cold)
    {
        float own = Random.Range(0, 50f);
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life, up = 1 - Mathf.Pow(1 - Mathf.Min(1, a * 1.6f), 3), low = Mathf.Max(0, a * 1.3f - .4f); low *= low;
            for (int i = 0; i < 6; i++) Blaze.Spiral(foot, high * up, wide * (.9f + a), wide * (.45f + .9f * a), wide * .25f, i * 1.047f + t * 8, .75f, wide * .62f, 1, 1, own + i * 5, Mathf.InverseLerp(.55f, 1, a), cold, Mathf.Min(.95f, low));
            yield return null;
        }
    }

    /// <summary>The slam: black picture, a pillar, two walls of fire across the court, the phoenix rears up out of it, and its shape stays burnt into the floor.</summary>
    public static void Quake(Vector3 foot, float side, Color tone)
    {
        if (!one) return;
        foot.y = .03f; var at = foot + Vector3.up * .4f + FollowCam.Near * .4f; one.StartCoroutine(one.Frame()); one.StartCoroutine(one.Light(at, tone, 2.2f, 4.6f, 1.5f, 0)); one.StartCoroutine(one.Rear(foot, side)); one.StartCoroutine(one.Mark(foot, side));
        Solid(one.flash, Flash, at + FollowCam.Near * 2.4f, FollowCam.View, 3.6f, .20f, tone, .3f, whole: 1); Blaze.Burst(at, Vector3.up, 15, 2.3f, .50f, false); Blaze.Burst(at + FollowCam.Near * .1f, Vector3.up, 7, 1.1f, .36f, false);
        Blaze.Wall(foot, .5f, 3.6f, 1.15f, 40, 1.05f, false); Blaze.Wall(foot, .3f, 2.4f, .75f, 24, .85f, false, .12f);
        Splinters(foot, tone, 1.9f, 26); Flakes(foot, Vector3.up * 2.5f, tone, 60, 1.6f);
    }

    static float Out(float x) { x = Mathf.Clamp01(x) - 1; return 1 + 2.4f * x * x * x + 1.4f * x * x; }          // arrives a little too far and comes back

    IEnumerator Rear(Vector3 foot, float side)
    {
        float own = Random.Range(0, 50f);
        for (float t = 0; t < 1.7f; t += Time.deltaTime)
        {
            float up = Mathf.SmoothStep(0, 1, t / .30f); var f = Blaze.Flap.Mix(Blaze.Flap.Shut, Blaze.Flap.Beat((t - .20f) * 5.4f, 24, 14), Out((t - .06f) / .30f));
            Blaze.Bird(foot + new Vector3(0, .25f + .45f * up + .10f * t, .10f), FollowCam.View, 1.10f * (.45f + .55f * up), side, f, Mathf.SmoothStep(0, 1, t / .28f), 1, own, Mathf.InverseLerp(.95f, 1.7f, t));
            if (t > .8f && Random.value < .7f) Flakes(foot + new Vector3(Random.Range(-2.6f, 2.6f), Random.Range(1, 2.2f), .9f), Vector3.up * .8f, Color.red, 3, .4f);
            yield return null;
        }
    }

    IEnumerator Mark(Vector3 foot, float side)
    {
        float own = Random.Range(0, 50f); var flat = Quaternion.LookRotation(Vector3.down, Vector3.forward);
        for (float t = 0; t < .95f; t += Time.deltaTime) yield return null;             // the living bird first, then its print
        for (float t = 0; t < 4; t += Time.deltaTime)
        {
            Blaze.Flat = .12f; Blaze.Bird(foot + Vector3.forward * .1f, flat, 1.30f, side, new Blaze.Flap { beat = 16, lag = 14 }, 1, Mathf.Lerp(1, .25f, t / 3), own, Mathf.Max(1 - Mathf.SmoothStep(0, 1, t / .35f), Mathf.InverseLerp(2.4f, 4, t))); Blaze.Flat = 1;
            if (Random.value < .25f) Flakes(foot + new Vector3(Random.Range(-2.4f, 2.4f), .1f, Random.Range(-1.2f, 1.2f)), Vector3.up * .5f, Color.red, 1, .1f);
            yield return null;
        }
    }

    /// <summary>Turns local x to a direction and local z away from us, seen by a fighter from its side.</summary>
    static Quaternion Along(Vector3 way, Fighter f)
    {
        var far = Vector3.Cross(f.transform.forward, Vector3.up); far = Vector3.ProjectOnPlane(far, way).normalized; return Quaternion.LookRotation(far, Vector3.Cross(far, way));
    }

    /// <summary>A swung blow draws arcs of fire that end at the fist or foot. roll: where it came from: 0 below, 90 from our side, 180 over the top, -90 from the far side.</summary>
    public static void Sweep(Fighter f, Vector3 middle, Vector3 tip, float roll, int weight, Color tone) { if (one) one.StartCoroutine(one.Arc(f, middle, tip, roll, weight, Cold(tone))); }

    IEnumerator Arc(Fighter f, Vector3 middle, Vector3 tip, float roll, int weight, bool cold)
    {
        var way = tip - middle; float side = f.Right ? 1 : -1, size = way.magnitude * 1.04f, life = weight > 0 ? .46f : .34f, own = Random.Range(0, 50f); way = way.normalized;
        var turn = Quaternion.AngleAxis(roll * side, way) * Along(way, f); var body = f.transform; var from = body.position; int rows = weight > 0 ? 3 : 2;
        Vector3 Spot(float degrees, float r) => middle + turn * new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad) * r, Mathf.Sin(degrees * Mathf.Deg2Rad) * r, 0);
        for (int i = 0; i < 2 + 2 * weight && i < 6; i++) { float d = -18 - 26 * i; var spot = Spot(d, size * .95f); Blaze.Throw(spot, (spot - middle).normalized * size * .34f, (Spot(d + 40, size) - spot) * .30f, Vector3.up * .3f, size * .085f, .34f, cold, .8f, .03f * i); }
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life, go = 1 - (1 - a) * (1 - a); var with = body ? body.position - from : Vector3.zero;
            for (int j = rows - 1; j >= 0; j--)
            {
                const int n = 24; float head = 7 - 13 * j + 12 * go, far = (185 - 26 * j) * (1 - .55f * go), r = size * (1 - .15f * j) * (1 + .07f * go);
                for (int k = 0; k < n; k++) P(k, Spot(head - far * k / (n - 1f), r) + with + FollowCam.Near * (.05f - .03f * j));
                Blaze.Strip(n, size * (.17f - .035f * j), .02f + .25f * a, 1, 1 - .2f * j, own + j * 9, Mathf.InverseLerp(.42f, 1, a), cold);
            }
            yield return null;
        }
    }

    static void P(int k, Vector3 at) => Blaze.P[k] = at;

    /// <summary>One thrown crescent. way: how far it flies.</summary>
    public static void Wave(Vector3 from, Vector3 way, float seconds, Color tone) { if (one) one.StartCoroutine(one.Crescent(from, way, seconds * 1.2f, Cold(tone))); }

    IEnumerator Crescent(Vector3 from, Vector3 way, float life, bool cold)
    {
        var go = way.normalized; float own = Random.Range(0, 50f), next = 0;
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life; var mid = from + way * a; var up = Vector3.Cross(go, FollowCam.Near).normalized; if (up.y < 0) up = -up;
            for (int j = 2; j >= 0; j--)
                for (int h = -1; h < 2; h += 2)
                {
                    float r = (.92f - .14f * j) * Mathf.SmoothStep(.5f, 1, a * 6); for (int k = 0; k < 14; k++) { float w = k / 13f * 1.9f; P(k, mid + go * ((Mathf.Cos(w) - 1) * r * .9f - .20f * j) + up * (h * Mathf.Sin(w) * r)); }
                    Blaze.Strip(14, .20f - .035f * j, 0, 1, 1 - .2f * j, own + j * 7 + h, Mathf.InverseLerp(.72f, 1, a), cold);
                }
            if (t >= next) { next = t + .035f; Blaze.Throw(mid + up * Random.Range(-.6f, .6f) - go * .2f, -go * .6f, up * Random.Range(-.2f, .2f), go * 1.5f, .08f, .32f, cold); var floor = mid; floor.y = 0; Track(floor, 1, cold ? Color.cyan : Color.red); }
            yield return null;
        }
    }

    MaterialPropertyBlock look;

    /// <summary>Shows a solid effect. grow: how much it swells; with: goes along with this body; way: flies this far.</summary>
    static void Solid(Mesh shape, int kind, Vector3 at, Quaternion turn, float size, float life, Color tone, float grow = .35f, float side = 1, Transform with = null, Vector3 way = default, float wait = 0, float whole = 0) =>
        one.StartCoroutine(one.Last(shape, kind, at, turn, size, life, tone, grow, side, with, way, wait, whole));

    IEnumerator Last(Mesh shape, int kind, Vector3 at, Quaternion turn, float size, float life, Color tone, float grow, float side, Transform with, Vector3 way, float wait, float whole)
    {
        var from = with ? with.position : default; look ??= new MaterialPropertyBlock();
        while ((wait -= Blaze.Real) > 0) yield return null;
        float own = Random.Range(0, 50f); tone.a = 1; var core = Warm(tone); if (tone.r > tone.g) tone = new Color(1.05f, .07f, .05f);
        for (float t = 0; t < life; t += Blaze.Real)
        {
            float a = t / life, big = size * (1 + grow * (1 - (1 - a) * (1 - a)));
            look.SetVector(Age, new Vector4(a, own, kind, whole)); look.SetColor(Edge, tone); look.SetColor(Core, core);
            Graphics.DrawMesh(shape, Matrix4x4.TRS(at + (with ? with.position - from : way * a), turn, new Vector3(big * side, big, big)), cel, 0, null, 0, look, false, false);
            yield return null;
        }
    }

    /// <summary>The middle colour of the glow: gold for red, pale for the cold colours of the enemies.</summary>
    static Color Warm(Color tone) => tone.r > tone.g ? new Color(1.7f, .74f, .16f) : new Color(.55f, 1.5f, 1.3f);

    static readonly int HotAt = Shader.PropertyToID("_HotAt"), Flare = Shader.PropertyToID("_Flare"), FlareTone = Shader.PropertyToID("_FlareTone"), Dim = Shader.PropertyToID("_Dim");
    static readonly int Night_ = Shader.PropertyToID("_Night"); int lit;

    /// <summary>The blow throws its colour on floor and ruins, and the rest of the stage goes dark for a moment.</summary>
    IEnumerator Light(Vector3 at, Color tone, float strength, float size, float life, float dark)
    {
        int me = ++lit; var cam = Camera.main; Shader.SetGlobalColor(FlareTone, Color.Lerp(tone, Warm(tone), .5f));
        for (float t = 0; t < life && me == lit; t += Blaze.Real)
        {
            float left = 1 - t / life; var v = cam.WorldToViewportPoint(at) * 2 - Vector3.one; var pan = Shader.GetGlobalVector("_Pan");
            Shader.SetGlobalVector(HotAt, new Vector4(at.x, at.y, at.z, size * .75f));                                        // the figures are lit by it too
            Shader.SetGlobalVector(Flare, new Vector4(v.x * pan.z, v.y * pan.w + pan.y - .3f, strength * left * left, size * .9f));
            Shader.SetGlobalFloat(Dim, dark * Mathf.SmoothStep(0, 1, left * 1.6f));
            yield return null;
        }
        if (me == lit) { Shader.SetGlobalVector(Flare, Vector4.zero); Shader.SetGlobalFloat(Dim, 0); }
    }

    public static void Warn(Vector3 at) { if (one) Solid(one.flash, Flash, at + FollowCam.Near * .3f, FollowCam.View, 1.3f, .30f, Color.red, .2f, whole: 1.6f); }

    /// <summary>A straight blow drives a lance of fire ahead of fist or foot, two thin flames wind around it.</summary>
    public static void Thrusts(Fighter f, Vector3 from, Vector3 tip, int weight, bool heavy, Color tone) { if (one) one.StartCoroutine(one.Lance(f, from, tip, heavy ? 1.25f + .12f * weight : 1, heavy ? .40f : .28f, Cold(tone))); }

    IEnumerator Lance(Fighter f, Vector3 from, Vector3 tip, float big, float life, bool cold)
    {
        var way = (tip - from).normalized; var body = f.transform; var start = body.position; float own = Random.Range(0, 50f); Vector3 u = Vector3.Cross(way, FollowCam.Near).normalized, w = Vector3.Cross(way, u);
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life, go = 1 - (1 - a) * (1 - a), gone = Mathf.InverseLerp(.40f, 1, a); var head = tip + way * (big * (.12f + .40f * go)) + (body ? body.position - start : Vector3.zero);
            for (int i = 0; i < 2; i++)
            {
                for (int k = 0; k < 18; k++) { float s = k / 17f, r = big * (.05f + .24f * s) * (.6f + .6f * go), q = i * Mathf.PI + s * 8 - t * 22; P(k, head - way * (s * big * 1.05f) + u * (Mathf.Cos(q) * r) + w * (Mathf.Sin(q) * r)); }
                Blaze.Strip(18, .055f * big, 0, 1, .9f, own + i * 5, gone, cold);
            }
            for (int k = 0; k < 14; k++) P(k, head - way * (k / 13f * big * 1.15f)); Blaze.Strip(14, .125f * big, .02f + .2f * a, 1, 1, own + 20, gone, cold);
            yield return null;
        }
    }

    // --- Shades are collected, drawn into a picture of their own and laid behind all figures, so the fighters stay the sharpest thing.
    readonly System.Collections.Generic.List<(Mesh mesh, int part, Matrix4x4 at, Material skin, Color tone, Vector4 copy)> shown = new();
    RenderTexture trail; Mesh plane;
    static readonly int Shades = Shader.PropertyToID("_Shades");

    void Update()
    {
        night = Mathf.MoveTowards(night, dark, Blaze.Real * 2.6f); Shader.SetGlobalFloat(Night_, night);
        shown.Clear();                                // the traces run right after this and fill it again
        if (Hero.One) embers.transform.position = Hero.One.transform.position + Vector3.up * .5f;
    }

    void LateUpdate() { if (shown.Count > 0) Graphics.DrawMesh(plane, Matrix4x4.identity, soft, 0, null, 0, null, false, false); }

    void DrawTrail(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
    {
        if (shown.Count == 0 || cam != Camera.main) return;
        int h = Mathf.Min(1080, cam.pixelHeight), w = h * cam.pixelWidth / cam.pixelHeight;
        if (!trail || trail.width != w || trail.height != h)
        {
            if (trail) trail.Release();
            trail = new RenderTexture(w, h, 24) { antiAliasing = 4 };         // clean edges, no blur
        }
        var c = UnityEngine.Rendering.CommandBufferPool.Get("Shades");
        c.SetRenderTarget(trail); c.ClearRenderTarget(true, true, Color.clear);
        c.SetViewProjectionMatrices(cam.worldToCameraMatrix, cam.projectionMatrix);
        foreach (var s in shown) { c.SetGlobalColor(Edge, s.tone); c.SetGlobalVector(Copy, s.copy); c.DrawMesh(s.mesh, s.at, s.skin, s.part, s.skin.FindPass("Ghost")); }
        c.SetGlobalTexture(Shades, trail);
        context.ExecuteCommandBuffer(c); context.Submit();
        UnityEngine.Rendering.CommandBufferPool.Release(c);
    }

    class Stamp { public (Mesh mesh, Matrix4x4 at, Material[] skin)[] shapes; public Vector3 move, middle; public float row, age; }

    /// <summary>Leaves the pose of this moment standing as a shade, and for some seconds one more for every bit of the way. fresh: each with the pose of its own moment.</summary>
    public static void Shade(Fighter f, Color tone, float seconds = 0, float gap = .4f, bool fresh = false, float life = .26f, float tint = .14f, float swell = 0, float step = .07f) { if (one) one.StartCoroutine(one.Trace(f, tone, seconds, gap, fresh, life, tint, swell, step)); }

    /// <summary>The trail of a move by its weight: 0 normal, 1 heavy, 2 counter, 3 finisher. The weightier, the closer, longer and more coloured the copies, and with speed lines.</summary>
    public static void Trail(Fighter f, Color tone, int weight)
    {
        if (weight == 0) Shade(f, tone, .2f, .36f, true, .5f);
        else Shade(f, tone, .3f, .32f - .03f * weight, true, .55f + .12f * weight, .18f + .09f * weight, .04f * weight, .05f);
    }

    /// <summary>The pose of a landed blow bursts outwards from the body, once to three times.</summary>
    public static void Echo(Fighter f, Color tone, int weight)
    {
        for (int i = 1; i <= weight; i++) Shade(f, tone, 0, 1, false, .3f + .07f * i, .3f + .12f * i, .22f * i);
    }

    /// <summary>Thin lines that rush past a dashing body.</summary>
    void Lines(Vector3 at, Vector3 way, Color tone, int count)
    {
        for (int i = 0; i < count; i++)
            lines.Emit(new ParticleSystem.EmitParams
            {
                position = at + new Vector3(Random.Range(-.3f, .3f), Random.Range(.1f, 1.45f), Random.Range(-.2f, .2f)),
                velocity = way * Random.Range(2.5f, 6), startSize = Random.Range(.012f, .035f), startLifetime = Random.Range(.12f, .26f),
                startColor = Color.Lerp(tone, Color.white, Random.Range(.2f, .8f)),
            }, 1);
    }

    IEnumerator Trace(Fighter f, Color tone, float seconds, float gap, bool fresh, float life, float tint, float swell, float step)
    {
        var skins = f.GetComponentsInChildren<SkinnedMeshRenderer>();
        var made = new System.Collections.Generic.List<Mesh>(); var stamps = new System.Collections.Generic.List<Stamp>();
        (Mesh, Matrix4x4, Material[])[] Bake()
        {
            var all = new (Mesh, Matrix4x4, Material[])[skins.Length];
            for (int i = 0; i < skins.Length; i++) { var m = new Mesh(); made.Add(m); skins[i].BakeMesh(m, true); all[i] = (m, skins[i].transform.localToWorldMatrix, skins[i].sharedMaterials); }
            return all;
        }
        var shapes = Bake(); Vector3 baked = f.transform.position, last = baked;
        // A ghost trail: with every new copy the ones before it fade a step, so the tail thins out also when a dash takes only a few frames.
        void Put(Vector3 at) { foreach (var s in stamps) s.age += step; stamps.Add(new Stamp { shapes = shapes, move = at - baked, middle = at + Vector3.up * .7f, row = at.z }); }
        Put(baked);
        for (float t = 0; t < seconds || stamps.Count > 0; t += Time.deltaTime)
        {
            if (t < seconds && f)
            {
                var now = f.transform.position;
                if ((now - last).magnitude > gap && fresh) { shapes = Bake(); baked = now; }
                while ((now - last).magnitude > gap) { var way = (now - last).normalized; last += way * gap; Put(last); if (tint > .2f) Lines(last, way, tone, 3); }
            }
            for (int s = stamps.Count - 1; s >= 0; s--)                        // the newest first, it lies on top of the older ones
            {
                var a = stamps[s]; a.age += Time.deltaTime / life;
                if (a.age >= 1) { stamps.RemoveAt(s); continue; }
                tone.a = .72f * (1 - Mathf.Pow(a.age, 1.3f));
                var place = Matrix4x4.Translate(a.middle) * Matrix4x4.Scale(Vector3.one * (1 + swell * Mathf.Sqrt(a.age))) * Matrix4x4.Translate(a.move - a.middle);
                foreach (var (mesh, at, skin) in a.shapes) for (int k = 0; k < mesh.subMeshCount && k < skin.Length; k++) shown.Add((mesh, k, place * at, skin[k], tone, new Vector4(a.row, stamps.Count - 1 - s, tint)));
            }
            yield return null;
        }
        foreach (var m in made) Destroy(m);
    }

    /// <summary>Dust from the floor. at: spot on the floor, way: where it is blown.</summary>
    public static void Dust(Vector3 at, Vector3 way, int count)
    {
        if (!one) return;
        Roll(one.dust, at + Vector3.up * .06f, way * .8f + Vector3.up * .25f, count, .10f, new Color(.72f, .64f, .66f), 1.1f);
    }

    float struck; bool shining;                 // struck: 1..0 flash of the shield after a stopped blow

    /// <summary>A whirl of fire closes around her as long as the guard is up: strips of flame race from the floor to the top. It flares when it is hit and flies apart at the end.</summary>
    public static void Shield(Hero h) { if (one && !one.shining) one.StartCoroutine(one.Shine(h)); }

    MaterialPropertyBlock glass; Vector3 met; static readonly int HitAt = Shader.PropertyToID("_HitAt");

    IEnumerator Shine(Hero h)
    {
        shining = true; struck = 0; float age = 0, up = 0, apart = 0, turn = 0, speed = 16, own = Random.Range(0, 50f), side = h.Right ? 1 : -1, next = 0; var at = h.transform.position; Blaze.Wall(at, .3f, 1.5f, .35f, 16, .4f, false);
        while (apart < 1)
        {
            float dt = Time.deltaTime; age += dt; bool held = h && (h.Guarding || struck > .3f || age < .75f) && apart == 0;
            if (held || up < .6f) up = Mathf.MoveTowards(up, 1, dt * 5); else { if (apart == 0) { Blaze.Wall(at, .8f, 2.0f, .55f, 18, .45f, false); Flakes(at + Vector3.up, Vector3.up * .5f, Color.red, 12, .9f); } apart = Mathf.MoveTowards(apart, 1, dt * 3.2f); }
            struck = Mathf.MoveTowards(struck, 0, dt * 2.8f); if (h) at = h.transform.position; speed = Mathf.Lerp(speed, 5 + 13 * struck, 1 - Mathf.Exp(-7 * dt)); turn += speed * dt * side;
            float r = .98f * (1 + .10f * struck + .7f * apart), high = 1.62f * (1 + .05f * struck + .3f * apart);
            // the wall itself: a clear glowing bowl, the fire only runs over it
            glass ??= new MaterialPropertyBlock(); glass.SetVector(Age, new Vector4(up, apart, struck, 0)); glass.SetVector(HitAt, met);
            Graphics.DrawMesh(bowl, Matrix4x4.TRS(at + Vector3.up * .02f, Quaternion.identity, new Vector3(r * .96f, high * .98f, r * .96f)), shell, 0, null, 0, glass, false, false);
            for (int i = 0; i < 7; i++)
            {
                const int n = 30; float a0 = turn + i * .8976f;
                for (int k = 0; k < n; k++) { float s = k / (n - 1f) * up, lift = Mathf.Sin(s * Mathf.PI * .5f), ring = Mathf.Cos(s * Mathf.PI * .46f), w = a0 + side * s * 3.6f; P(k, at + new Vector3(Mathf.Cos(w) * r * ring, .04f + high * lift, Mathf.Sin(w) * r * ring)); }
                Blaze.Strip(n, .062f + .035f * struck + (i % 2) * .018f, 0, .94f, .75f + .25f * struck, own + i * 6, apart);
            }
            for (int i = 0; i < 2; i++) { const int n = 40; for (int k = 0; k < n; k++) { float w = -turn * .8f + i * Mathf.PI + k / (n - 1f) * 3.4f; P(k, at + new Vector3(Mathf.Cos(w) * r * 1.08f, .06f + .04f * i, Mathf.Sin(w) * r * 1.08f)); } Blaze.Strip(n, .085f, 0, 1, 1, own + 50 + i, Mathf.Max(1 - up, apart)); }       // a burning ring on the floor
            if ((next -= dt) < 0 && apart == 0) { next = .06f; float w = Random.Range(0, 6.28f); Blaze.Throw(at + new Vector3(Mathf.Cos(w) * r, .05f, Mathf.Sin(w) * r), Vector3.up * .45f, new Vector3(-Mathf.Sin(w), 0, Mathf.Cos(w)) * (.3f * side), Vector3.up * .4f, .075f, .4f, false); }
            yield return null;
        }
        shining = false;
    }

    /// <summary>Draws a thrown shot for one picture: a turning star with a tail. way: -1 or 1.</summary>
    public static void Dart(Vector3 at, Vector3 way, Color tone)
    {
        if (!one) return;
        for (int i = 0; i < 2; i++) { var up = Vector3.Cross(way, FollowCam.Near).normalized; for (int k = 0; k < 12; k++) { float s = k / 11f; P(k, at + way * .16f - way * (s * 1.25f) + up * ((i * 2 - 1) * .16f * Mathf.Sin(s * 5 - Time.time * 22) * s)); } Blaze.Strip(12, .15f, 0, 1, 1, i * 9, 0, Cold(tone)); }
        one.look ??= new MaterialPropertyBlock(); var look = one.look; var core = Warm(tone); look.SetColor(Edge, tone); look.SetColor(Core, core); look.SetVector(Age, new Vector4(0, 0, Facet, 0));
        Graphics.DrawMesh(one.star, Matrix4x4.TRS(at + FollowCam.Near * .2f, FollowCam.View * Quaternion.Euler(0, 0, -Time.time * 1100), Vector3.one * .17f), one.cel, 0, null, 0, look, false, false);
    }

    /// <summary>Stars over the head of a stunned fighter.</summary>
    public static void Stars(Fighter f) { if (one) one.StartCoroutine(one.Circle(f)); }

    IEnumerator Circle(Fighter f)
    {
        float turn = 0, size = 0; look ??= new MaterialPropertyBlock();
        while (f && (f.Dizzy || size > 0))
        {
            turn += Time.deltaTime * 5; size = Mathf.MoveTowards(size, f.Dizzy ? .13f : 0, Time.deltaTime);
            var head = f.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head).position + Vector3.up * .36f;
            look.SetVector(Age, new Vector4(0, 0, Facet, 0)); look.SetColor(Edge, new Color(1, .4f, .08f)); look.SetColor(Core, new Color(1.3f, .86f, .22f));
            for (int k = 0; k < 3; k++) { float a = turn + k * 2.094f; Graphics.DrawMesh(star, Matrix4x4.TRS(new Vector3(head.x + Mathf.Cos(a) * .27f, head.y + Mathf.Sin(a) * .04f, f.transform.position.z + Mathf.Sin(a) * .27f), Quaternion.Euler(0, turn * 90 + k * 40, 12), Vector3.one * size), cel, 0, null, 0, look, false, false); }
            yield return null;
        }
    }

    /// <summary>A blow that is stopped: the shield flashes, a ring runs out, sparks fly. Blue for a late block, gold for a perfect one.</summary>
    public static void Block(Vector3 at, Vector3 away, bool perfect)
    {
        if (!one) return;
        one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));
        one.sparks.Emit(new ParticleSystem.EmitParams { startColor = perfect ? new Color(1, .8f, .4f) : new Color(.7f, .9f, 1) }, perfect ? 34 : 14);
        one.struck = 1; one.met = at; if (one.shining) at = new Vector3(at.x, Mathf.Clamp(at.y, .5f, 1.2f), at.z); bool cold = !one.shining; at += FollowCam.Near * .3f;
        Blaze.Burst(at, away, perfect ? 13 : 8, perfect ? .85f : .5f, .36f, cold); Solid(one.flash, Flash, at + FollowCam.Near * .1f, FollowCam.View, perfect ? 2.6f : 1.5f, .24f, cold ? Color.cyan : Color.red, .3f, whole: .8f);
    }

    /// <summary>Slows the whole game for a moment (real seconds).</summary>
    public static void Slow(float scale, float seconds) { if (one) one.StartCoroutine(one.Slowly(scale, seconds)); }

    IEnumerator Slowly(float scale, float seconds)
    {
        Time.timeScale = scale;
        for (float t = 0; t < seconds; t += Blaze.Real) yield return null;
        Time.timeScale = 1;
    }

    static readonly int Impact = Shader.PropertyToID("_Impact"), Age = Shader.PropertyToID("_Burst"), Edge = Shader.PropertyToID("_Edge"), Core = Shader.PropertyToID("_Core"), Copy = Shader.PropertyToID("_Copy");
    float lastFrame = -9;

    /// <summary>The finisher: for a blink the whole picture is only black, white and red. At most about once a second, so it never flickers.</summary>
    IEnumerator Frame()
    {
        if (Time.unscaledTime - lastFrame < .9f) yield break;
        lastFrame = Time.unscaledTime;
        Shader.SetGlobalFloat(Impact, 1);
        for (int i = 0; i < 2; i++) yield return null;
        Shader.SetGlobalFloat(Impact, 0);
    }

    /// <summary>A puffed-up star with four round points.</summary>
    static Mesh Star()
    {
        const int n = 64, m = 10; var v = new System.Collections.Generic.List<Vector3>(); var tri = new System.Collections.Generic.List<int>();
        for (int s = -1; s < 2; s += 2)
            for (int i = 0; i <= n; i++)
                for (int k = 0; k <= m; k++)
                {
                    float a = i * Mathf.PI * 2 / n, t = k / (float)m, r = (.42f + .58f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2)), 2.4f)) * t; int q = v.Count; v.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, s * .26f * Mathf.Sqrt(1 - t * t)));
                    if (i < n && k < m) tri.AddRange(s < 0 ? new[] { q, q + 1, q + m + 1, q + 1, q + m + 2, q + m + 1 } : new[] { q, q + m + 1, q + 1, q + 1, q + m + 1, q + m + 2 });
                }
        var mesh = new Mesh { vertices = v.ToArray(), triangles = tri.ToArray(), uv = new Vector2[v.Count] }; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }

    static Mesh Quad() => new() { vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(-.5f, .5f), new Vector3(.5f, .5f), new Vector3(.5f, -.5f) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };







    /// <summary>A turned body. shape: radius and height along its way 0..1.</summary>
    static Mesh Turned(int sides, int rows, System.Func<float, Vector2> shape)
    {
        int m = rows + 1; var v = new Vector3[(sides + 1) * m]; var uv = new Vector2[v.Length]; var tri = new System.Collections.Generic.List<int>();
        for (int i = 0; i <= sides; i++)
            for (int k = 0; k < m; k++)
            {
                float a = i * Mathf.PI * 2 / sides, t = k / (float)rows; var p = shape(t); int q = i * m + k; v[q] = new Vector3(Mathf.Cos(a) * p.x, p.y, Mathf.Sin(a) * p.x); uv[q] = new Vector2(i / (float)sides, t);
                if (i < sides && k < rows) tri.AddRange(new[] { q, q + 1, q + m, q + 1, q + m + 1, q + m });
            }
        var mesh = new Mesh { vertices = v, uv = uv, triangles = tri.ToArray() }; mesh.RecalculateNormals(); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 6); return mesh;
    }

    static Mesh Ball()
    {
        const int n = 24, h = 16; var v = new Vector3[(n + 1) * (h + 1)]; var tri = new System.Collections.Generic.List<int>();
        for (int i = 0; i <= n; i++)
            for (int k = 0; k <= h; k++)
            {
                float a = i * Mathf.PI * 2 / n, b = k * Mathf.PI / h; int q = i * (h + 1) + k; v[q] = new Vector3(Mathf.Cos(a) * Mathf.Sin(b), Mathf.Cos(b), Mathf.Sin(a) * Mathf.Sin(b)) * .5f;
                if (i < n && k < h) tri.AddRange(new[] { q, q + h + 1, q + 1, q + 1, q + h + 1, q + h + 2 });
            }
        var m = new Mesh { vertices = v, normals = System.Array.ConvertAll(v, p => p.normalized), triangles = tri.ToArray() }; m.RecalculateBounds(); return m;
    }

    /// <summary>A splinter with plain facets.</summary>
    static Mesh Splinter()
    {
        var c = new[] { new Vector3(0, .62f, .05f), new Vector3(.5f, .08f, .1f), new Vector3(.05f, -.05f, .42f), new Vector3(-.46f, .1f, .02f), new Vector3(.02f, .03f, -.4f), new Vector3(.08f, -.5f, 0) };
        var f = new[] { 0, 2, 1, 0, 3, 2, 0, 4, 3, 0, 1, 4, 5, 1, 2, 5, 2, 3, 5, 3, 4, 5, 4, 1 };
        var v = new Vector3[f.Length]; var tri = new int[f.Length];
        for (int i = 0; i < f.Length; i++) { v[i] = c[f[i]]; tri[i] = i; }
        var m = new Mesh { vertices = v, triangles = tri }; m.RecalculateNormals();
        if (Vector3.Dot(m.normals[0], v[0] + v[1] + v[2]) < 0) { System.Array.Reverse(tri); m.triangles = tri; m.RecalculateNormals(); }
        return m;
    }

    void OnDestroy()
    {
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= DrawTrail;
        if (trail) trail.Release();
        Time.timeScale = 1; Shader.SetGlobalFloat(Impact, 0); Shader.SetGlobalFloat(Dim, 0); Shader.SetGlobalVector(Flare, Vector4.zero);
    }
}
