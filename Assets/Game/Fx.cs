using System.Collections;
using UnityEngine;

/// <summary>Hit sparks, smears, afterimages, warning flash and slow motion. Everything is made in code.</summary>
public class Fx : MonoBehaviour
{
    static Fx one;
    public Material glow, rock, soft, puff, fire, cel, dome;

    ParticleSystem sparks, dust, blaze, lines, embers, rocks, curls;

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
        one = this;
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

        dust = Balls("Dust", puff, 90); blaze = Balls("Blaze", fire, 90);
        swing = Arc(-190, 6, true); flash = Quad(); thrust = Thrust(); plates = Plates(); crown = Crown(); ribbon = Turned(128, 8, t => new Vector2(.97f + .07f * Mathf.Sin(t * Mathf.PI), .10f * t - .05f)); star = Star(); wing = Wing(); bird = Bird(); wave = Arc(-88, 88, false); splash = Burst(); ring = Turned(128, 12, t => new Vector2(.78f + .24f * t, .10f * Mathf.Sin(t * Mathf.PI))); column = Turned(72, 40, t => new Vector2(.20f + .22f * Mathf.Exp(-t * 14) - .17f * t * t * t, 2.2f * t));
        shell = Turned(48, 24, t => new Vector2(Mathf.Sin(t * Mathf.PI), -Mathf.Cos(t * Mathf.PI))); rays = Turned(96, 10, t => new Vector2(.42f + .68f * Mathf.Pow(t, 1.25f), .95f * Mathf.Pow(t, .8f))); strands = Strands(); pyre = Turned(40, 8, t => new Vector2(.62f + .38f * Mathf.Sqrt(1 - t) - .35f * t, t * 1.9f));
        disc = new Mesh { vertices = new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 0, -1) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
        curls = new GameObject("Curls").AddComponent<ParticleSystem>(); curls.Stop();
        var q = curls.main; q.simulationSpace = ParticleSystemSimulationSpace.World; q.maxParticles = 60; q.loop = true; q.gravityModifier = -.12f; var non = curls.emission; non.enabled = false;
        var halt = curls.limitVelocityOverLifetime; halt.enabled = true; halt.limit = .9f; halt.dampen = .10f; var twist = curls.noise; twist.enabled = true; twist.strength = 2.4f; twist.frequency = 1.5f; twist.scrollSpeed = 1.2f;
        var small = curls.sizeOverLifetime; small.enabled = true; small.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
        var tails = curls.trails; tails.enabled = true; tails.lifetime = .42f; tails.minVertexDistance = .03f; tails.dieWithParticles = false; tails.widthOverTrail = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0)); tails.inheritParticleColor = true;
        var thread = curls.GetComponent<ParticleSystemRenderer>(); thread.sharedMaterial = glow; thread.trailMaterial = glow; curls.Play();
        plane = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(-.5f, .5f), new Vector3(.5f, .5f), new Vector3(.5f, -.5f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f) };
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += DrawTrail;
    }

    Mesh swing, wave, thrust, plates, crown, ribbon, star, wing, bird, splash, flash, ring, column, shell, rays, disc, strands, pyre;
    const int Swing = 0, Splash = 1, Shock = 2, Column = 3, Feather = 4, Ribbon = 5, Facet = 6, Flames = 7, Flash = 8, Shell = 9, Rays = 10, Lace = 11, Whirl = 12, Strand = 13, Tail = 14, Floor = 15;               // kinds in Cel.shader

    /// <summary>Burning threads that curl away from a spot; every third one in the cold second colour.</summary>
    static void Curl(Vector3 at, Vector3 away, Color tone, int count, float speed)
    {
        for (int i = 0; i < count; i++)
        {
            var way = (Random.onUnitSphere + away * .7f + Vector3.up * .35f).normalized;
            one.curls.Emit(new ParticleSystem.EmitParams { position = at + way * .12f, velocity = way * speed * Random.Range(.6f, 1.3f), startSize = Random.Range(.035f, .07f), startLifetime = Random.Range(.25f, .6f), startColor = i % 3 == 2 ? Cold(tone) : Warm(tone) }, 1);
        }
    }

    static Color Cold(Color tone) => tone.r > tone.g ? new Color(.95f, .45f, 1.7f) : new Color(.4f, .6f, 1.8f);

    /// <summary>Strength gathers in fist or foot before a strong blow: torn stripes close in on a small white core.</summary>
    public static void Charge(Transform limb, float seconds, int weight, Color tone) { if (one && seconds > .05f) one.StartCoroutine(one.Gather(limb, seconds, weight, tone)); }

    IEnumerator Gather(Transform limb, float seconds, int weight, Color tone)
    {
        look ??= new MaterialPropertyBlock(); float own = Random.Range(0, 50f); var core = Warm(tone); if (tone.r > tone.g) tone = new Color(1.05f, .07f, .05f); tone.a = 1;
        for (float t = 0; t < seconds && limb; t += Time.deltaTime)
        {
            float a = t / seconds, size = Mathf.Lerp(.24f + .03f * weight, .07f, a * a); if (FollowCam.Closeup > .02f) { yield return null; continue; }           // the close-up stays free of it
             look.SetColor(Edge, tone); look.SetColor(Core, core);
            for (int i = 0; i < 2; i++)
            {
                look.SetVector(Age, new Vector4(Mathf.Lerp(.62f, .12f, a), own + i * 9, Shell, i)); 
                Graphics.DrawMesh(shell, Matrix4x4.TRS(limb.position, Quaternion.Euler(30 - 70 * i, (i == 0 ? 700 : -520) * t, 24 - 60 * i), Vector3.one * size * (1 + .22f * i)), cel, 0, null, 0, look, false, false);
            }
            look.SetVector(Age, new Vector4(.45f - .4f * a, own, Flash, .5f)); Graphics.DrawMesh(flash, Matrix4x4.TRS(limb.position + FollowCam.Near * .15f, FollowCam.View, Vector3.one * (.3f + .5f * a)), cel, 0, null, 0, look, false, false);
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

    /// <summary>A quick step leaves a small fire on the floor.</summary>
    public static void Track(Vector3 at, float size, Color tone)
    {
        if (!one) return;
        at.y = .015f; Solid(one.pyre, Floor, at, Quaternion.Euler(0, Random.Range(0, 360), 0), .13f * size, .62f, tone, .15f);
        if (Random.value < .6f) Flakes(at + Vector3.up * .1f, Vector3.up * .3f, tone, 1, .1f);
    }

    /// <summary>A blow lands. weight: 0 light, 1 heavy .. 4 finisher. First a white heart in a torn shell, then petals and curling threads; strong blows raise a crown of rays from the floor that opens from the middle, so the bodies are free again at once.</summary>
    public static void Hit(Vector3 at, Vector3 away, int weight, Color tone)
    {
        if (!one) return;
        var foot = new Vector3(at.x, .03f, at.z) + away * .15f; at += FollowCam.Near * .35f;
        bool heavy = weight > 0; float side = Mathf.Sign(away.x), size = heavy ? .74f + .13f * weight : .46f;
        one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));
        one.sparks.Emit(new ParticleSystem.EmitParams { startColor = Warm(tone) }, heavy ? 12 + 4 * weight : 6);
        Flakes(at, away, tone, heavy ? 10 + 5 * weight : 4, size * .4f);
        Solid(one.splash, Splash, at, FollowCam.View * Quaternion.Euler(0, 18 * side, Random.Range(0, 360)), size * .8f, heavy ? .32f : .20f, tone, .25f);
        for (int i = 0; i < (heavy ? 2 : 1); i++) Solid(one.shell, Shell, at, Quaternion.Euler(Random.Range(-40, 40), Random.Range(0, 360), Random.Range(-50, 50)), size * (.36f + .07f * i), heavy ? .32f - .06f * i : .20f, tone, .8f, whole: i);
        Curl(at, away, tone, heavy ? 6 + 3 * weight : 3, heavy ? 5.5f : 3.6f);
        Solid(one.flash, Flash, at + FollowCam.Near * .15f, FollowCam.View, size * 2.5f, heavy ? .26f : .15f, tone, .3f, whole: heavy ? 1 : .5f);
        var across = Quaternion.LookRotation(Vector3.Cross(away, Vector3.up), away) * Quaternion.Euler(-30, 0, 0);
        Solid(one.ring, Shock, at, across, size * .42f, heavy ? .28f : .18f, tone, 1.1f);
        one.StartCoroutine(one.Light(at, tone, heavy ? .9f + .25f * weight : .4f, heavy ? 2.3f + .25f * weight : 1.45f, heavy ? .5f : .25f, heavy ? .3f + .06f * weight : 0));
        if (!heavy) return;
        Solid(one.disc, Lace, foot, Quaternion.Euler(0, Random.Range(0, 360), 0), size * 1.25f, .50f, tone, .25f); Solid(one.rays, Rays, foot, Quaternion.Euler(0, Random.Range(0, 360), 0), size * .80f, .42f, tone, .5f, wait: .03f);
        if (weight > 2) Solid(one.disc, Whirl, foot + Vector3.up * .01f, Quaternion.identity, size * 1.15f, .5f, tone, .2f);
        Roll(one.blaze, at + away * .15f, away * 2.2f, 3 + weight, .15f + .02f * weight, new Color(.30f, .20f, .20f), 1.9f);
        if (weight > 1) Erupt(foot + Vector3.forward * .45f, tone, .6f + .08f * weight);
        if (weight > 3) one.StartCoroutine(one.Frame());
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

    /// <summary>The floor breaks open: a column of fire, balls of fire around its foot, splinters fly.</summary>
    public static void Erupt(Vector3 foot, Color tone, float size)
    {
        if (!one) return;
        Solid(one.column, Column, foot, Quaternion.Euler(0, Random.Range(0, 360), Random.Range(-7, 7)), size, .5f, tone);
        Solid(one.disc, Lace, foot + Vector3.up * .02f, Quaternion.Euler(0, Random.Range(0, 360), 0), .95f * size, .55f, tone, .25f); Solid(one.rays, Rays, foot, Quaternion.Euler(0, Random.Range(0, 360), 0), .62f * size, .40f, tone, .45f); Curl(foot + Vector3.up * .3f, Vector3.up, tone, 6, 5);
        Roll(one.blaze, foot + Vector3.up * .12f, Vector3.up * .5f, 5, .34f * size, new Color(.30f, .20f, .20f), 1.7f * size);
        for (int i = 0; i < 5 + 5 * size; i++)
            one.rocks.Emit(new ParticleSystem.EmitParams
            {
                position = foot + new Vector3(Random.Range(-.35f, .35f), .05f, Random.Range(-.2f, .2f)) * size, velocity = new Vector3(Random.Range(-2.2f, 2.2f), Random.Range(2.2f, 5.2f), Random.Range(-1.6f, .8f)) * Mathf.Sqrt(size),
                startSize = Random.Range(.05f, .15f) * size, startLifetime = Random.Range(.55f, .9f), startColor = Warm(tone), rotation3D = Random.insideUnitSphere * 360, angularVelocity3D = Random.insideUnitSphere * 700,
            }, 1);
        Flakes(foot, Vector3.up * .8f, tone, 8, .3f);
    }

    /// <summary>Turns local x to a direction and local z away from us, seen by a fighter from its side.</summary>
    static Quaternion Along(Vector3 way, Fighter f)
    {
        var far = Vector3.Cross(f.transform.forward, Vector3.up); far = Vector3.ProjectOnPlane(far, way).normalized; return Quaternion.LookRotation(far, Vector3.Cross(far, way));
    }

    /// <summary>A swung blow draws an arc that ends at the fist or foot. roll: where it came from: 0 below, 90 from our side, 180 over the top, -90 from the far side.</summary>
    public static void Sweep(Fighter f, Vector3 middle, Vector3 tip, float roll, int weight, Color tone)
    {
        if (!one) return;
        var way = tip - middle; float side = f.Right ? 1 : -1, size = way.magnitude * 1.10f; way = way.normalized;
        var turn = Quaternion.AngleAxis(roll * side, way) * Along(way, f); var body = f.transform;
        Solid(one.swing, Swing, middle, turn, size, weight > 0 ? .42f : .32f, tone, .06f, 1, body);
        Solid(one.strands, Strand, middle, turn, size * 1.04f, weight > 0 ? .46f : .34f, tone, .14f, 1, body);
        if (weight > 0) Solid(one.swing, Swing, middle, turn * Quaternion.Euler(9, 0, -14), size * .82f, .46f, tone, .06f, 1, body, default, .03f);
    }

    /// <summary>One thrown crescent. way: how far it flies.</summary>
    public static void Wave(Vector3 from, Vector3 way, float seconds, Color tone)
    {
        if (!one) return;
        var turn = Quaternion.LookRotation(Vector3.Cross(way, Vector3.up), Vector3.up);        // local x flies ahead
        for (int i = 0; i < 3; i++) Solid(one.wave, Swing, from, turn * Quaternion.Euler(-34 + 30 * i, 0, 0), 1.05f - .16f * i, seconds * 1.25f, tone, .15f, 1, null, way, .045f * i, 1);
    }

    MaterialPropertyBlock look;

    /// <summary>Shows a solid effect. grow: how much it swells; with: goes along with this body; way: flies this far.</summary>
    static void Solid(Mesh shape, int kind, Vector3 at, Quaternion turn, float size, float life, Color tone, float grow = .35f, float side = 1, Transform with = null, Vector3 way = default, float wait = 0, float whole = 0) =>
        one.StartCoroutine(one.Last(shape, kind, at, turn, size, life, tone, grow, side, with, way, wait, whole));

    IEnumerator Last(Mesh shape, int kind, Vector3 at, Quaternion turn, float size, float life, Color tone, float grow, float side, Transform with, Vector3 way, float wait, float whole)
    {
        var from = with ? with.position : default; look ??= new MaterialPropertyBlock();
        while ((wait -= Time.unscaledDeltaTime) > 0) yield return null;
        float own = Random.Range(0, 50f); tone.a = 1; var core = Warm(tone); if (tone.r > tone.g) tone = new Color(1.05f, .07f, .05f);
        for (float t = 0; t < life; t += Time.unscaledDeltaTime)
        {
            float a = t / life, big = size * (1 + grow * (1 - (1 - a) * (1 - a)));
            look.SetVector(Age, new Vector4(a, own, kind, whole)); look.SetColor(Edge, tone); look.SetColor(Core, core);
            Graphics.DrawMesh(shape, Matrix4x4.TRS(at + (with ? with.position - from : way * a), turn, new Vector3(big * side, big, big)), cel, 0, null, 0, look, false, false);
            yield return null;
        }
    }

    /// <summary>The phoenix rises behind her and dives into the enemy. It ends where the blow lands.</summary>
    public static void Phoenix(Vector3 from, float way, float seconds, Color tone)
    {
        if (!one) return;
        var at = from + new Vector3(0, 1.15f, .75f);
        one.StartCoroutine(one.Fly(at, .78f, seconds, tone, way, false)); one.StartCoroutine(one.Light(at, tone, .8f, 2.6f, seconds * 1.3f, .5f));
        Roll(one.blaze, at + Vector3.down * .9f, Vector3.up * 1.2f, 8, .24f, new Color(.30f, .20f, .20f), 1.4f);
    }

    public static void PhoenixHit(Vector3 at, Vector3 way, Color tone)
    {
        if (!one) return;
        float side = way.x < 0 ? -1 : 1, row = at.z;
        one.StartCoroutine(one.Fly(at + new Vector3(0, .25f, .7f), 1.05f, .85f, tone, side, true));
        Roll(one.blaze, at, way * 1.5f + Vector3.up * .6f, 18, .34f, new Color(.30f, .20f, .20f), 3); Solid(one.splash, Splash, at + FollowCam.Near * .4f, FollowCam.View, 1.0f, .40f, tone); Solid(one.flash, Flash, at + FollowCam.Near * .6f, FollowCam.View, 3.6f, .36f, tone, .3f, whole: 1); Solid(one.ring, Shock, new Vector3(at.x, .04f, row + .3f), Quaternion.identity, .8f, .5f, tone, 1.1f);
        var floor = new Vector3(at.x, .035f, row); Solid(one.disc, Whirl, floor, Quaternion.identity, 2.6f, .95f, tone, .2f); Solid(one.disc, Lace, floor + Vector3.up * .01f, Quaternion.identity, 2.3f, .7f, tone, .3f); Curl(at, way, tone, 26, 7.5f);
        Solid(one.rays, Rays, floor, Quaternion.identity, 1.5f, .6f, tone, .5f); for (int i = 0; i < 2; i++) Solid(one.shell, Shell, at, Quaternion.Euler(25 - 60 * i, 0, 30 - 50 * i), .62f + .12f * i, .5f - .08f * i, tone, .8f, whole: i);
        for (int i = -1; i < 2; i += 2) Solid(one.column, Column, new Vector3(at.x + i * 1.15f, .02f, row + .5f), Quaternion.Euler(0, 0, -9 * i), .85f, .55f, tone, .35f, 1, null, default, .08f);
    }

    /// <summary>The solid phoenix: a body and two beating wings. burst: it rears up over the enemy and burns away; otherwise it rises and then dives.</summary>
    IEnumerator Fly(Vector3 at, float size, float life, Color tone, float way, bool burst)
    {
        look ??= new MaterialPropertyBlock(); var core = Warm(tone); tone = new Color(1.05f, .07f, .05f, 1); float side = Mathf.Sign(way), own = Random.Range(0, 50f);
        for (float t = 0; t < life; t += Time.unscaledDeltaTime)
        {
            float a = t / life, dive = burst ? 0 : Mathf.SmoothStep(0, 1, (a - .5f) * 2), up = Mathf.SmoothStep(0, 1, a * 2.6f), big = size * (burst ? .75f + .5f * Mathf.Sqrt(a) : .35f + .65f * up);
            float beat = burst ? 16 * Mathf.Sin(a * 9) - 6 : Mathf.Lerp(34 * Mathf.Sin(a * 13), 42, dive);                       // wings swept up in the dive
            var spot = at + new Vector3(way * dive, burst ? .35f * a : -.35f + .65f * up - .55f * dive, 0); var turn = Quaternion.Slerp(Quaternion.identity, FollowCam.View, .7f) * Quaternion.Euler(0, side * (burst ? 6 : 18), side * -68 * dive);
            look.SetVector(Age, new Vector4(burst ? .15f + .85f * a : Mathf.Min(a, .72f), own, Feather, 0)); look.SetColor(Edge, tone); look.SetColor(Core, core);
            Graphics.DrawMesh(bird, Matrix4x4.TRS(spot, turn, Vector3.one * big), cel, 0, null, 0, look, false, false);
            for (int s = -1; s < 2; s += 2) Graphics.DrawMesh(wing, Matrix4x4.TRS(spot + turn * new Vector3(.12f * s, .12f, .02f) * big, turn * Quaternion.Euler(0, -14 * s, beat * s), new Vector3(big * s, big, big)), cel, 0, null, 0, look, false, false);
            yield return null;
        }
    }

    /// <summary>The middle colour of the glow: gold for red, pale for the cold colours of the enemies.</summary>
    static Color Warm(Color tone) => tone.r > tone.g ? new Color(1.7f, .74f, .16f) : new Color(.55f, 1.5f, 1.3f);

    static readonly int HotAt = Shader.PropertyToID("_HotAt"), Flare = Shader.PropertyToID("_Flare"), FlareTone = Shader.PropertyToID("_FlareTone"), Dim = Shader.PropertyToID("_Dim");
    int lit;

    /// <summary>The blow throws its colour on floor and ruins, and the rest of the stage goes dark for a moment.</summary>
    IEnumerator Light(Vector3 at, Color tone, float strength, float size, float life, float dark)
    {
        int me = ++lit; var cam = Camera.main; Shader.SetGlobalColor(FlareTone, Color.Lerp(tone, Warm(tone), .5f));
        for (float t = 0; t < life && me == lit; t += Time.unscaledDeltaTime)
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

    /// <summary>A straight blow drives a cone of wind along arm or leg; a strong one also a ring at the end.</summary>
    public static void Thrusts(Fighter f, Vector3 from, Vector3 tip, int weight, bool heavy, Color tone)
    {
        if (!one) return;
        var way = tip - from; var turn = Along(way, f); var body = f.transform;
        var at = tip + way.normalized * .20f - FollowCam.Near * .22f;
        Solid(one.thrust, Swing, at, turn, heavy ? 1.3f + .12f * weight : 1, heavy ? .34f : .24f, tone, .15f, 1, body);
        Solid(one.ring, Shock, at, turn * Quaternion.Euler(0, 0, 90) * Quaternion.Euler(-34, 0, 0), heavy ? .34f + .05f * weight : .20f, heavy ? .32f : .22f, tone, 1.1f, 1, body);
    }

    // --- Shades are collected, drawn into a picture of their own and laid behind all figures, so the fighters stay the sharpest thing.
    readonly System.Collections.Generic.List<(Mesh mesh, int part, Matrix4x4 at, Material skin, Color tone, Vector4 copy)> shown = new();
    RenderTexture trail; Mesh plane;
    static readonly int Shades = Shader.PropertyToID("_Shades");

    void Update()
    {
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

    float struck; bool shining, gold;                 // struck: 1..0 flash of the shield after a stopped blow

    /// <summary>A spinning dome of hexagon plates around her as long as the guard is up. It grows from the top, flares where it is hit and flies apart at the end.</summary>
    public static void Shield(Hero h) { if (one && !one.shining) one.StartCoroutine(one.Shine(h)); }

    Material far, near; Vector3 met; static readonly int HitAt = Shader.PropertyToID("_HitAt"), Turn = Shader.PropertyToID("_Side");

    IEnumerator Shine(Hero h)
    {
        shining = true; struck = 0; gold = false; look ??= new MaterialPropertyBlock();
        if (!far) { far = new Material(dome) { renderQueue = 3000 }; near = new Material(dome) { renderQueue = 3010 }; far.SetFloat(Turn, 1); near.SetFloat(Turn, 2); }
        float up = 0, apart = 0, turn = 0, speed = 1100, shape = Random.Range(0, 50f), side = h.Right ? 1 : -1; var at = h.transform.position;
        Solid(ring, Shock, at + Vector3.up * .03f, Quaternion.identity, .7f, .34f, Color.red, 1.1f); Solid(flash, Flash, at + Vector3.up * 1.5f + FollowCam.Near * .4f, FollowCam.View, 1.8f, .24f, Color.red, .3f, whole: 1);
        Roll(dust, at + Vector3.up * .06f, Vector3.right * 1.6f, 4, .11f, new Color(.72f, .64f, .66f), .6f); Roll(dust, at + Vector3.up * .06f, Vector3.left * 1.6f, 4, .11f, new Color(.72f, .64f, .66f), .6f);
        while (apart < 1)
        {
            float dt = Time.deltaTime; bool held = h && (h.Guarding || struck > .3f) && apart == 0;
            if (held || up < .6f) up = Mathf.MoveTowards(up, 1, dt * 7);
            else { if (apart == 0 && h) Flakes(at + Vector3.up, Vector3.up * .5f, Color.red, 12, .9f); apart = Mathf.MoveTowards(apart, 1, dt * 3); }
            struck = Mathf.MoveTowards(struck, 0, dt * 2.8f); if (h) at = h.transform.position;
            speed = Mathf.Lerp(speed, 150 + 900 * struck, 1 - Mathf.Exp(-9 * dt)); turn += speed * dt * side;
            var size = new Vector3(1.02f, 1.52f, 1.02f) * (1 + .05f * struck); var place = Matrix4x4.TRS(at, Quaternion.Euler(0, turn, 0), size);
            Color edge = gold ? new Color(1.15f, .42f, .05f, 1) : new Color(1.0f, .13f, .04f, 1), core = gold ? new Color(1.9f, 1.25f, .4f, 1) : new Color(1.7f, .74f, .16f, 1);
            look.SetVector(Age, new Vector4(up, shape, apart, struck)); look.SetVector(HitAt, met); look.SetColor(Edge, edge); look.SetColor(Core, core);
            Graphics.DrawMesh(plates, place, far, 0, null, 0, look, false, false); Graphics.DrawMesh(plates, place, near, 0, null, 0, look, false, false);
            // Flames along the outline while it grows and after a blow; ribbons of wind race round it.
            float wild = Mathf.Clamp01(Mathf.Max((speed - 150) / 700, struck)) * (1 - apart), burn = up * (1 - apart) * (.42f + .58f * wild);
            look.SetVector(Age, new Vector4(burn, shape, Flames, 0)); Graphics.DrawMesh(crown, Matrix4x4.TRS(at, Quaternion.Euler(21.6f, 0, 0), new Vector3(size.x, size.y * .93f, 1)), cel, 0, null, 0, look, false, false);
            if (wild > .12f)
                for (int i = 0; i < 3; i++)
                {
                    float high = .28f + .30f * i, r = Mathf.Sqrt(1 - high * high) * 1.10f;
                    look.SetVector(Age, new Vector4(wild * .7f, shape + i * 7, Ribbon, .2f + .3f * wild));
                    Graphics.DrawMesh(ribbon, Matrix4x4.TRS(at + Vector3.up * (high * size.y), Quaternion.Euler(14 * (i - 1), 0, 9 - 9 * i) * Quaternion.Euler(0, turn * 1.7f + i * 130, 0), new Vector3(r * size.x, 2.6f, r * size.z)), cel, 0, null, 0, look, false, false);
                }
            yield return null;
        }
        shining = false;
    }

    /// <summary>Draws a thrown shot for one picture: a turning star with a tail. way: -1 or 1.</summary>
    public static void Dart(Vector3 at, Vector3 way, Color tone)
    {
        if (!one) return;
        one.look ??= new MaterialPropertyBlock(); var look = one.look; var core = Warm(tone); if (tone.r > tone.g) tone = new Color(1.05f, .07f, .05f); var turn = Quaternion.LookRotation(Vector3.Cross(way, Vector3.up), Vector3.up);
        look.SetColor(Edge, tone); look.SetColor(Core, core); look.SetVector(Age, new Vector4(0, 0, Facet, 0));
        Graphics.DrawMesh(one.star, Matrix4x4.TRS(at, FollowCam.View * Quaternion.Euler(0, 0, -Time.time * 1100), Vector3.one * .24f), one.cel, 0, null, 0, look, false, false);
        look.SetVector(Age, new Vector4(.18f, Mathf.Floor(Time.time * 24) * 3.7f, Swing, 1));
        Graphics.DrawMesh(one.thrust, Matrix4x4.TRS(at + way * .1f, turn, new Vector3(.95f, 1.0f, 1.0f)), one.cel, 0, null, 0, look, false, false);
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
        one.struck = 1; one.gold = perfect; if (one.shining) at = one.met = new Vector3(at.x, Mathf.Clamp(at.y, .5f, 1.2f), at.z);
        var shine = one.shining ? Color.red : Color.cyan; at += FollowCam.Near * .3f;
        Solid(one.ring, Shock, at, Quaternion.LookRotation(Vector3.Cross(away, Vector3.up), away), perfect ? .62f : .45f, perfect ? .28f : .2f, shine, .7f);
        Solid(one.splash, Splash, at, FollowCam.View * Quaternion.Euler(0, 0, Random.Range(0, 360)), perfect ? .8f : .5f, .28f, shine); Solid(one.flash, Flash, at + FollowCam.Near * .1f, FollowCam.View, perfect ? 3.4f : 2, .28f, shine, .3f, whole: 1);
    }

    /// <summary>Slows the whole game for a moment (real seconds).</summary>
    public static void Slow(float scale, float seconds) { if (one) one.StartCoroutine(one.Slowly(scale, seconds)); }

    IEnumerator Slowly(float scale, float seconds)
    {
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(seconds);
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

    /// <summary>Collects feathers: pointed leaves with a ridge.</summary>
    class Plume
    {
        readonly System.Collections.Generic.List<Vector3> v = new(); readonly System.Collections.Generic.List<Vector2> uv = new(); readonly System.Collections.Generic.List<int> tri = new();
        /// <summary>angle: 0 points outwards, 90 up; droop: degrees it bends on its way.</summary>
        public void Add(Vector3 root, float angle, float length, float wide, float droop)
        {
            const int n = 16, m = 7; int first = v.Count; var p = root;
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, a = (angle - droop * t * t) * Mathf.Deg2Rad, w = wide * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * Mathf.Pow(t * .94f + .06f, .72f))), .8f) * 1.15f + .004f; var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a)); var across = new Vector3(-way.y, way.x);
                if (i > 0) p += way * length / n;
                for (int k = 0; k < m; k++) { float g = k / (m - 1f), c = g * 2 - 1; v.Add(p + across * (w * c) + Vector3.back * (w * .45f * Mathf.Sqrt(1 - c * c))); uv.Add(new Vector2(g, t)); }
                if (i < n) for (int k = 0; k < m - 1; k++) { int q = first + i * m + k; tri.AddRange(new[] { q, q + m, q + 1, q + 1, q + m, q + m + 1 }); }
            }
        }
        public Mesh Make() { var m = new Mesh { vertices = v.ToArray(), uv = uv.ToArray(), triangles = tri.ToArray() }; m.RecalculateNormals(); m.bounds = new Bounds(Vector3.zero, Vector3.one * 6); return m; }
    }

    /// <summary>One wing, spread to the right: long flight feathers, a middle row and short ones on top, each row nearer to us.</summary>
    static Mesh Wing()
    {
        var p = new Plume(); Vector3 Arm(float t, float z) => new(1.05f * t, .62f * Mathf.Sin(t * 2.1f), z);
        for (int i = 0; i < 10; i++) { float t = i / 9f; p.Add(Arm(.15f + .85f * t, .03f), Mathf.Lerp(-72, 58, t), Mathf.Lerp(.75f, 1.55f, Mathf.Sin(t * 2.3f)), .115f, Mathf.Lerp(-10, 34, t)); }
        for (int i = 0; i < 9; i++) { float t = i / 8f; p.Add(Arm(.05f + .92f * t, -.03f), Mathf.Lerp(-66, 50, t), Mathf.Lerp(.5f, .85f, t), .095f, 14); }
        for (int i = 0; i < 9; i++) { float t = i / 8f; p.Add(Arm(.98f * t, -.08f) + Vector3.up * .05f, Mathf.Lerp(-48, 44, t), .40f, .085f, 8); }
        return p.Make();
    }

    /// <summary>Head with crest and beak, breast and a long tail.</summary>
    static Mesh Bird()
    {
        var p = new Plume();
        for (int i = -3; i <= 3; i++) p.Add(new Vector3(.03f * i, -.42f, .04f), -90 + i * 11, 1.55f - .13f * Mathf.Abs(i), .085f, -i * 9);
        for (int r = 0; r < 4; r++) for (int i = -1; i <= 1; i++) p.Add(new Vector3(i * (.11f - .012f * r), .34f - r * .20f, -.05f - .02f * (3 - r)), -90 + i * 14, .42f, .12f, 0);
        p.Add(new Vector3(0, .18f, -.08f), 90, .55f, .15f, 0);                      // neck and head
        for (int i = -1; i <= 1; i++) p.Add(new Vector3(.03f * i, .60f, -.02f), 90 + i * -32, .46f - .06f * Mathf.Abs(i), .045f, i * 26);
        p.Add(new Vector3(.02f, .60f, -.15f), -14, .20f, .045f, 30);              // beak
        return p.Make();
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

    /// <summary>Curved petals of flame from one point into all directions, long and short ones, some towards us.</summary>
    static Mesh Burst()
    {
        var p = new Plume(); var dice = new System.Random(5); float R(float a, float b) => a + (float)dice.NextDouble() * (b - a);
        for (int ring = 0; ring < 3; ring++)
        {
            int n = 9 + ring * 2;
            for (int i = 0; i < n; i++) { float a = (i + R(-.3f, .3f) + ring * .33f) * 360 / n, r = a * Mathf.Deg2Rad; p.Add(new Vector3(Mathf.Cos(r) * .05f, Mathf.Sin(r) * .05f, -.10f * ring), a, R(.75f, 1.35f) * (1 - .24f * ring), R(.13f, .19f), R(20, 62) * (ring == 1 ? -1 : 1)); }
        }
        return p.Make();
    }

    /// <summary>Loose thin strands that run beside the blade of a swung blow.</summary>
    static Mesh Strands()
    {
        const int n = 40, count = 9; var v = new System.Collections.Generic.List<Vector3>(); var uv = new System.Collections.Generic.List<Vector2>(); var tri = new System.Collections.Generic.List<int>(); var dice = new System.Random(11); float R(float a, float b) => a + (float)dice.NextDouble() * (b - a);
        for (int j = 0; j < count; j++)
        {
            float from = R(-215, -110), to = R(-14, 8), far = R(.62f, 1.13f), wide = R(.012f, .034f), lean = R(-.16f, .16f), open = R(-.10f, .12f); int first = v.Count;
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, a = Mathf.Lerp(from, to, t) * Mathf.Deg2Rad, r = far + open * (1 - t);
                for (int k = 0; k < 2; k++) { float q = r + (k * 2 - 1) * wide; v.Add(new Vector3(Mathf.Cos(a) * q, Mathf.Sin(a) * q, lean * (1 - t) * 2 + (k * 2 - 1) * wide * .5f)); uv.Add(new Vector2(t, k)); }
                if (i < n) { int q = first + i * 2; tri.AddRange(new[] { q, q + 1, q + 2, q + 1, q + 3, q + 2 }); }
            }
        }
        var mesh = new Mesh { vertices = v.ToArray(), uv = uv.ToArray(), triangles = tri.ToArray() }; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }

    /// <summary>A crescent blade with a ridge. From one angle to the other around the middle; heavy: thick at its front end.</summary>
    static Mesh Arc(float from, float to, bool heavy, float thick = .5f)
    {
        const int n = 96, m = 12; var v = new Vector3[(n + 1) * (m + 1)]; var uv = new Vector2[v.Length]; var tri = new System.Collections.Generic.List<int>();
        for (int i = 0; i <= n; i++)
            for (int k = 0; k <= m; k++)
            {
                float s = i / (float)n, y = k / (float)m, a = Mathf.Lerp(from, to, s) * Mathf.Deg2Rad, w = (heavy ? .60f * Mathf.Pow(s, .75f) * Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow(s, 9))) : thick * Mathf.Pow(Mathf.Max(0, Mathf.Sin(s * Mathf.PI)), .8f)) + .01f, r = 1 - w * (1 - y);
                int q = i * (m + 1) + k; v[q] = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, -Mathf.Sin(y * Mathf.PI) * w * .32f); uv[q] = new Vector2(s, y);
                if (i < n && k < m) tri.AddRange(new[] { q, q + 1, q + m + 1, q + 1, q + m + 2, q + m + 1 });
            }
        var mesh = new Mesh { vertices = v, uv = uv, triangles = tri.ToArray() }; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }

    /// <summary>A cone of streaks along x, its tail behind, open in front.</summary>
    static Mesh Thrust()
    {
        const int n = 65, m = 32; var v = new Vector3[n * m]; var uv = new Vector2[n * m]; var tri = new System.Collections.Generic.List<int>();
        for (int i = 0; i < n; i++)
            for (int k = 0; k < m; k++)
            {
                float a = i * Mathf.PI * 2 / (n - 1), x = k / (m - 1f), r = .012f + .20f * Mathf.Pow(x, .8f) * Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow(x, 4)));
                v[i * m + k] = new Vector3(-1.05f + 1.30f * x, Mathf.Sin(a) * r, Mathf.Cos(a) * r); uv[i * m + k] = new Vector2(x, .5f + .45f * Mathf.Cos(a * 2));
                if (i < n - 1 && k < m - 1) { int q = i * m + k; tri.AddRange(new[] { q, q + 1, q + m, q + 1, q + m + 1, q + m }); }
            }
        var mesh = new Mesh { vertices = v, uv = uv, triangles = tri.ToArray() }; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }

    /// <summary>Half circle around the dome, seen from the front; flames burn outwards from it.</summary>
    static Mesh Crown()
    {
        const int n = 128; var v = new Vector3[(n + 1) * 2]; var uv = new Vector2[v.Length]; var tri = new System.Collections.Generic.List<int>();
        for (int i = 0; i <= n; i++)
        {
            float a = Mathf.PI * i / n; var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a));
            v[i * 2] = way * .97f; v[i * 2 + 1] = way * 1.05f + Vector3.up * (.14f + .24f * way.y) + Vector3.right * (.06f * way.x); uv[i * 2] = new Vector2(i / (float)n, 0); uv[i * 2 + 1] = new Vector2(i / (float)n, 1);
            if (i < n) { int q = i * 2; tri.AddRange(new[] { q, q + 1, q + 2, q + 1, q + 3, q + 2 }); }
        }
        var m = new Mesh { vertices = v, uv = uv, triangles = tri.ToArray() }; m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }

    /// <summary>Upper half of a ball made of hexagons (and a few pentagons), like a football. Every plate is a piece of its own.</summary>
    static Mesh Plates()
    {
        const int f = 3; float g = (1 + Mathf.Sqrt(5)) / 2;
        var c = new[] { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) };
        var face = new[] { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
        var spots = new System.Collections.Generic.List<Vector3>(); var round = new System.Collections.Generic.List<System.Collections.Generic.List<Vector3>>();
        var tilt = Quaternion.FromToRotation((c[0] + c[1] + c[5]).normalized, Vector3.up);
        int Spot(Vector3 p) { p = p.normalized; int i = spots.FindIndex(q => (q - p).sqrMagnitude < 1e-4f); if (i < 0) { i = spots.Count; spots.Add(p); round.Add(new()); } return i; }
        for (int t = 0; t < 60; t += 3)
        {
            Vector3 a = tilt * c[face[t]], b = tilt * c[face[t + 1]], d = tilt * c[face[t + 2]]; Vector3 At(int i, int j) => a + (b - a) * i / f + (d - a) * j / f;
            void Three(Vector3 p, Vector3 q, Vector3 r) { var mid = (p.normalized + q.normalized + r.normalized).normalized; round[Spot(p)].Add(mid); round[Spot(q)].Add(mid); round[Spot(r)].Add(mid); }
            for (int i = 0; i < f; i++) for (int j = 0; j < f - i; j++) { Three(At(i, j), At(i + 1, j), At(i, j + 1)); if (i + j < f - 1) Three(At(i + 1, j), At(i + 1, j + 1), At(i, j + 1)); }
        }
        var v = new System.Collections.Generic.List<Vector3>(); var no = new System.Collections.Generic.List<Vector3>(); var uv = new System.Collections.Generic.List<Vector2>(); var on = new System.Collections.Generic.List<Vector2>(); var tri = new System.Collections.Generic.List<int>(); var dice = new System.Random(8);
        for (int i = 0; i < spots.Count; i++)
        {
            var n = spots[i]; if (n.y < -.12f) continue;
            var x = Vector3.Cross(Mathf.Abs(n.y) > .95f ? Vector3.forward : Vector3.up, n).normalized; var y = Vector3.Cross(n, x); float own = (float)dice.NextDouble(); int first = v.Count;
            var rim = round[i]; rim.Sort((p, q) => Mathf.Atan2(Vector3.Dot(p, y), Vector3.Dot(p, x)).CompareTo(Mathf.Atan2(Vector3.Dot(q, y), Vector3.Dot(q, x))));
            float corner = 0; foreach (var p in rim) corner += Vector3.Distance(p, n) / rim.Count;
            void Put(Vector3 p, float d) { v.Add(p); no.Add(n); uv.Add(new Vector2(d, own)); on.Add(new Vector2(-Vector3.Dot(p, x), Vector3.Dot(p, y)) / corner); }
            Put(n, 0); foreach (var p in rim) Put(Vector3.Lerp(n, p, .965f), 1);
            for (int k = 0; k < rim.Count; k++) tri.AddRange(new[] { first, first + 1 + (k + 1) % rim.Count, first + 1 + k });
        }
        var m = new Mesh { vertices = v.ToArray(), normals = no.ToArray(), uv = uv.ToArray(), uv2 = on.ToArray(), triangles = tri.ToArray() }; m.bounds = new Bounds(Vector3.zero, Vector3.one * 4);
        // outside is the front
        if (Vector3.Dot(Vector3.Cross(v[tri[1]] - v[tri[0]], v[tri[2]] - v[tri[0]]), no[0]) < 0) { tri.Reverse(); m.triangles = tri.ToArray(); }
        return m;
    }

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
