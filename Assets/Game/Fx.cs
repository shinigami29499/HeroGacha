using System.Collections;
using UnityEngine;

/// <summary>Hit sparks, smears, afterimages, warning flash and slow motion. Everything is made in code.</summary>
public class Fx : MonoBehaviour
{
    static Fx one;
    public Material glow, rock, soft, puff, fire, cel, flame, shell, molten, dome, crack; public Material fume; public Material crater, surge;          // crater, surge: may be missing in an old scene, then the slam falls back on crack and shell
    public static Material Molten => one.molten; public static Material Plates => one.dome;

    ParticleSystem sparks, dust, lines, embers, rocks, blast, smoke;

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
        main.startSpeed = new ParticleSystem.MinMaxCurve(3, 9);
        main.startSize = new ParticleSystem.MinMaxCurve(.012f, .045f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = sparks.emission; emission.enabled = false;
        var slow = sparks.limitVelocityOverLifetime; slow.enabled = true; slow.limit = 1.5f; slow.dampen = .12f;
        var shape = sparks.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 48; shape.radius = .04f;
        var draw = sparks.GetComponent<ParticleSystemRenderer>();
        draw.renderMode = ParticleSystemRenderMode.Stretch; draw.velocityScale = .022f; draw.lengthScale = 1; draw.sharedMaterial = glow;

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

        dust = Balls("Dust", puff, 90); blast = Balls("Blast", fire, 80); smoke = Balls("Smoke", fume, 110); var swell = smoke.sizeOverLifetime; swell.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .35f, 0, 3), new Keyframe(.35f, .9f), new Keyframe(1, 1.35f))); plates = Forge.Plates(); fist = Forge.Fist(); slowTo = 1; slowLeft = 0; Paused = false; gameObject.AddComponent<Blaze>().skin = flame;
        bowl = Turned(48, 14, t => new Vector2(Mathf.Cos(t * Mathf.PI * .5f), Mathf.Sin(t * Mathf.PI * .5f))); flash = Quad(); star = Star(); pyre = Turned(32, 14, t => new Vector2(.66f * Mathf.Sin(Mathf.PI * Mathf.Pow(t, .42f)) * (1 - .45f * t), t * 2.7f));          // a closed drop, so no ring is seen from above
        plane = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(-.5f, .5f), new Vector3(.5f, .5f), new Vector3(.5f, -.5f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f) };
        layer = new GameObject("Shades").AddComponent<MeshRenderer>(); layer.transform.SetParent(transform, false); layer.gameObject.AddComponent<MeshFilter>().sharedMesh = plane; layer.sharedMaterial = soft; layer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; layer.receiveShadows = layer.enabled = false;
        Crater.Begin(gameObject, crater); Marks.Begin(gameObject, crater); if (surge) roll = Roller(); Hitmarks.Begin(gameObject);
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += DrawTrail;
    }

    Mesh star, flash, pyre, bowl, plates, fist, roll;
    const int Facet = 6, Flash = 8, Tail = 14, Floor = 15;               // kinds in Cel.shader
    static Cool Cold(Color tone) => tone.g <= tone.r ? default : tone.b > tone.g * 1.3f ? Cool.Water : Cool.Enemy;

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
            float a = t / seconds, size = weight >= 2 ? Mathf.Lerp(.20f, .42f, Mathf.Sin(a * 2.6f)) : Mathf.Lerp(.27f + .03f * weight, .09f, a * a); int arms = weight >= 2 ? 6 : 3;
            if (FollowCam.Closeup < .02f)                                          // the close-up stays free of it
                for (int i = 0; i < arms; i++)
                {
                    for (int k = 0; k < 11; k++) { float s = k / 10f, w = spin * (i * 6.283f / arms + t * 13 + s * 2.8f), r = size * (.15f + 1.25f * s); Blaze.P[k] = limb.position + FollowCam.View * new Vector3(Mathf.Cos(w) * r, Mathf.Sin(w) * r, -.06f); }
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

    /// <summary>How big the fire of a burn is for its level: it grows at level 1, 2, 4 and 7 and then stays, or nobody could see the body any more.</summary>
    public static int Heat(int level) => level >= 7 ? 4 : level >= 4 ? 3 : level >= 2 ? 2 : level >= 1 ? 1 : 0;

    /// <summary>A flame on a burning body; called again and again. level: of the burn. Her red fire is drawn in threads (Alight.cs); the cold fire of the enemies and the look without bones stay the drops, see Heat.</summary>
    public static void Ablaze(Transform body, Color tone, int level = 1)
    {
        if (!one || !Cold(tone) && Alight.Feed(body, level)) return; int step = Heat(level);float big = .80f + .12f * step; Vector3 at = default;
        for (int i = 0; i < (step >= 4 || step == 3 && Random.value < .5f ? 2 : 1); i++)          // the second flame stands lower and beside the body
        {
            var off = new Vector3(i == 0 ? Random.Range(-.16f, .16f) : Random.Range(.15f, .26f) * (Random.value < .5f ? -1 : 1), i == 0 ? Random.Range(.05f, .75f) : Random.Range(.02f, .35f), Random.Range(-.12f, .02f)); at = Fighter.Spot_(body) + off; Solid(one.pyre, Floor, at, Quaternion.Euler(0, Random.Range(0, 360), 0), Random.Range(.13f, .20f) * big, .5f, tone, .2f, 1, body);
        }
        Flakes(at, Vector3.up * .5f, tone, 1, .1f);
    }

    static readonly Color Ember = new(1.5f, .82f, .26f);

    /// <summary>Warm sparks rise round Lin while her fire heals her; called again and again. Green is only for the number and the bar.</summary>
    public static void Mend(Vector3 at, float strength = 1)
    {
        if (!one) return; float a = Random.Range(0, 6.28f);
        for (int i = 0; i < 2; i++) { float w = a + i * 2.6f; one.embers.Emit(new ParticleSystem.EmitParams { position = at + new Vector3(Mathf.Cos(w) * .36f, Random.Range(.08f, .55f), Mathf.Sin(w) * .36f), velocity = Vector3.up * Random.Range(.9f, 1.4f), startSize = Random.Range(.05f, .085f) * strength, startLifetime = Random.Range(.6f, .9f), startColor = Ember }, 1); }
    }

    /// <summary>Lin's fire heals her after her dome: two thin bands of flame wind up round the body, warm sparks rise.</summary>
    public static void Cure(Transform who, float strength = 1) { if (one) one.StartCoroutine(one.Heal_(who, strength)); }

    IEnumerator Heal_(Transform who, float strength)
    {
        const float seconds = .85f; float own = Random.Range(0, 50f), next = 0; one.Light(Fighter.Spot_(who) + Vector3.up * .5f, Ember, .45f * strength, 1.5f, .5f, 0);
        for (float t = 0; t < seconds && who; t += Time.deltaTime)
        {
            float a = t / seconds; var foot = Fighter.Spot_(who); if ((next -= Time.deltaTime) < 0) { next = .09f; Mend(foot, strength); }
            for (int i = 0; i < 2; i++) Blaze.Spiral(foot, 1.35f, .44f, .24f, .08f, i * Mathf.PI + t * 6, 1.25f, .042f * strength, .92f, .9f, own + i * 5, Mathf.InverseLerp(.62f, 1, a), false, Mathf.Max(0, a * 1.6f - .55f), Mathf.Min(1, a * 1.9f)); yield return null;
        }
    }

    /// <summary>A quick step leaves a small fire on the floor (Footfire). back: against the way it goes. The cold fire of an enemy keeps the drop.</summary>
    public static void Track(Vector3 at, float size, Color tone, Vector3 back = default)
    {
        if (!one) return;
        at += Crater.Shift(at); at.y = .015f; if (!Cold(tone) && Footfire.Drop(at, back, size)) return; Solid(one.pyre, Floor, at, Quaternion.Euler(0, Random.Range(0, 360), 0), .13f * size, .62f, tone, .15f);
        if (Random.value < .6f) Flakes(at + Vector3.up * .1f, Vector3.up * .3f, tone, 1, .1f);
    }

    /// <summary>A blow lands. weight: 0 light, 1 heavy .. 4 finisher. Its sign is drawn by Hits; here only what flies away from it: sparks and flakes, for fire only round puffs of smoke. A giant one throws its streaks on the way of the blow (Thrust); nothing else is larger than the body.</summary>
    public static void Hit(Vector3 at, Vector3 away, int weight, Color tone)
    {
        if (!one) return;
        var foot = new Vector3(at.x, .03f, at.z) + away * .15f; at += FollowCam.Near * .35f;
        Cool cold = Cold(tone); bool heavy = weight > 0, giant = Hits.Newest is { } m && (m.size == Hits.Size.Great || m.form == Hits.Form.Giant); float size = giant ? .80f + .10f * weight : heavy ? .46f : .30f, lit = Hits.Newest is { } n ? n.lit : 1;
        // Fire has no sparks and drops: the ball rolls open (HitShape.hlsl) and smoke puffs up behind both (owner, 29 December 2026: "pointy flame is bad / lil dot flame on foot is also bad / also her vfx need smoke to feel better").
        bool fire = Hits.Newest is { look: Hits.Look.Fire }, water = Hits.Newest is { look: Hits.Look.Water }; one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));          // water: her slash is the large shape, so no loose tongues fly off; only a giant blow bursts, at the enemy
        if (fire && lit > .02f) Pyre.Puffs(at - FollowCam.Near * .35f, away, size, heavy ? 4 : 2, lit);
        if (!fire) one.sparks.Emit(new ParticleSystem.EmitParams { startColor = Warm(tone) }, giant ? 14 : Mathf.CeilToInt((heavy ? 7 : 3) * Mathf.Lerp(.4f, 1, lit)));
        if (!fire) Flakes(at, away, tone, giant ? 22 : Mathf.CeilToInt((heavy ? 9 : 3) * Mathf.Lerp(.4f, 1, lit)), size * .3f);
        if (giant && cold) Blaze.Burst(at, away, 8, size, .46f, cold); else if (giant) Burst_(at, away, size * 1.25f, .46f); else if (heavy && !fire && !water && cold != Cool.Water && lit > .25f) Loose(at, away, 3, size * Mathf.Lerp(.7f, 1, lit), cold);
        // No star of light here: only two a second are allowed in the whole picture, so most blows would go without. The sign of every blow is drawn by Hits.
        one.Light(at, tone, heavy ? .9f + .25f * weight : .4f, heavy ? 2.3f + .25f * weight : 1.45f, heavy ? .5f : .25f, heavy ? .3f + .06f * weight : 0);
        if (!cold && !fire && heavy) Puffs(at + Vector3.up * size * .3f, giant ? 2 : 1, size * .24f);
        if (!giant) return;
        if (cold) Blaze.Wall(foot, .15f, size * 1.3f, .26f + .04f * weight, 9 + 2 * weight, .46f, cold);
        if (weight == 2) Erupt(foot + Vector3.forward * .35f, tone, .6f + .08f * weight);
    }

    /// <summary>A few small tongues that tear off and fly on the way of the blow.</summary>
    static void Loose(Vector3 at, Vector3 away, int count, float size, Cool cold)
    {
        var over = Vector3.Cross(away, FollowCam.Near).normalized;
        for (int i = 0; i < count; i++) { float s = (i + Random.Range(-.3f, .3f)) * 2 / Mathf.Max(1, count - 1) - 1; var d = (away + over * (s * .8f)).normalized; Blaze.Throw(at + d * size * .45f, d * size * Random.Range(.35f, .55f), over * (s * size * .22f), d * .9f + Vector3.up * .25f, size * Random.Range(.09f, .13f), Random.Range(.32f, .46f), cold, .85f, .05f + .03f * i); }
    }

    /// <summary>A fallen enemy falls apart: motes of its own cold light rise from the body, and when its light goes out as the last thing (Toon.shader, Lamp, at LightOut) only a thin wisp of smoke is left, as from a candle. was, now: how far it has dissolved in the last picture and in this one.</summary>
    public static void Fade(Fighter who, float was, float now)
    {
        if (!one || now <= was || !who) return; var tone = new Color(.10f, .95f, .85f);
        if (Mathf.FloorToInt(now * 9) > Mathf.FloorToInt(was * 9) && now < LightOut) for (int i = 0; i < 2; i++) one.embers.Emit(new ParticleSystem.EmitParams { position = who.Middle + new Vector3(Random.Range(-.30f, .30f), Random.Range(-.10f, .15f), Random.Range(-.20f, .20f)), velocity = Vector3.up * Random.Range(.45f, .95f), startSize = Random.Range(.03f, .06f), startLifetime = Random.Range(.5f, .8f), startColor = tone }, 1);
        if (was >= LightOut || now < LightOut) return; var body = who.GetComponent<Animator>(); var head = body && body.isHuman ? body.GetBoneTransform(HumanBodyBones.Head) : null; Pyre.Smoke(head ? head.position : who.Middle, Vector3.up * .4f, .15f, .9f, .3f);
    }
    const float LightOut = .94f;

    /// <summary>A light blow that only makes somebody flinch: a few flakes besides its sign. No flash and no light, because many of them come at once.</summary>
    public static void Graze(Vector3 at, Vector3 away, Color tone, float size = 1)
    {
        if (!one) return; at += FollowCam.Near * .35f; Cool cold = Cold(tone);
        Flakes(at, away, tone, 2, .08f); if (size > 1.2f) Loose(at, away, 2, .28f, cold);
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
    public static void Erupt(Vector3 foot, Color tone, float size, bool mark = true)
    {
        if (!one) return; if (mark) Marks.Put(Marks.Kind.Cracks, foot, .85f * size, Cold(tone) ? 2 : 0); foot += Crater.Shift(foot);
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
    IEnumerator Pillar(Vector3 foot, float high, float wide, float life, Cool cold)
    {
        float own = Random.Range(0, 50f);
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life, up = 1 - Mathf.Pow(1 - Mathf.Min(1, a * 1.6f), 3), low = Mathf.Max(0, a * 1.3f - .4f); low *= low;
            for (int i = 0; i < 6; i++) Blaze.Spiral(foot, high * up, wide * (.9f + a), wide * (.45f + .9f * a), wide * .25f, i * 1.047f + t * 8, .75f, wide * .62f, 1, 1, own + i * 5, Mathf.InverseLerp(.55f, 1, a), cold, Mathf.Min(.95f, low));
            yield return null;
        }
    }

    /// <summary>The slam of the dragon. Its weight comes from the order: everything holds for a blink, the floor gives way to a crater, dust rolls outwards low over the ground, stones fly and fall, then a pillar of fire with the dragon around it rises and settles, three small ones at the rim, smoke, loose tongues.
    /// lead: it is the leader's, so the time slows for a moment. Nothing brightens the whole picture.</summary>
    public static void Slam(Vector3 foot, float side, Color tone, Dragon dragon, float size, bool lead) { if (one) one.StartCoroutine(one.Slammed(foot, side, tone, dragon, size, lead)); }

    IEnumerator Slammed(Vector3 foot, float side, Color tone, Dragon dragon, float size, bool lead)
    {
        foot.y = .03f; var at = foot + Vector3.up * .3f + FollowCam.Near * .4f; Solid(flash, Flash, at + FollowCam.Near * 1.5f, FollowCam.View, 1.9f * size, .22f, tone, .3f, whole: .8f); Flakes(foot, Vector3.up, tone, 10, .4f);
        if (lead) Slow(.08f, Hold); for (float t = 0; t < Hold; t += Blaze.Real) { dragon?.Draw(molten, .155f, 6, 0); yield return null; }
        if (lead) Slow(.42f, .24f); FollowCam.Kick(lead ? .24f : .05f, lead ? .30f : .04f); if (!Crater.Dig(foot, 1.4f * size, 1)) StartCoroutine(Burst_(foot, 3.3f * size)); Light(at, tone, 1.4f, 4.2f * size, 1.2f, 0); StartCoroutine(After(foot, side, dragon, size, true));
        if (dragon != null) StartCoroutine(Crowning(foot, 2.9f * size, size, .58f)); else { Blaze.Burst(at, Vector3.up, 10, 1.6f * size, .55f, false); Blaze.Wall(foot, .5f, 2.9f * size, .60f, 20, .85f, false); } Flakes(foot, Vector3.up * 2.5f, tone, 26, 1.4f);
    }
    static readonly Color Seal = new(1.30f, .16f, .70f);          // the colour of a heavy attack (Area.shader, Plate), for nothing else

    /// <summary>A heavy attack is broken: the world holds its breath, a star of light, and the plate on the floor (Areas.Shatter) goes up in splinters. who: the enemy whose attack it was, the star sits on him and on nobody else; reach: of the ring.</summary>
    public static void Broken(Fighter who, float reach = 3)
    {
        if (!one || !who) return; var foot = who.transform.position; foot.y = .03f; var at = who.Middle; Slow(.10f, .16f); FollowCam.Kick(.32f, .20f); one.Light(at, Seal, 1.4f, 3.5f, .7f, 0);
        Hits.Break(who);
        for (int i = 0; i < 24; i++)
        {
            float w = i * 2.399f, r = reach * Mathf.Sqrt((i + .5f) / 24); var out_ = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w));
            one.embers.Emit(new ParticleSystem.EmitParams { position = foot + out_ * r, velocity = out_ * Random.Range(1.2f, 2.6f) + Vector3.up * Random.Range(1.8f, 4), startSize = Random.Range(.08f, .17f), startLifetime = Random.Range(.55f, .95f), startColor = Seal }, 1);
        }
    }

    /// <summary>A heavy attack lands because nobody broke it (owner, 29 December 2026: "the giant monster slam feel no power"). All in the picture of the blow: the game holds for an instant, the picture is thrown down, the floor gives way and cracks,
    /// stones jump, a wave of dust runs out to the rim of its ring with a second one behind it, and dust is blown up along the way. giant: all of it larger.</summary>
    public static void Heavy(Vector3 foot, float reach = 3, bool giant = false)
    {
        if (!one) return; foot.y = .03f; float size = giant ? 1.35f : 1;
        Slow(.05f, giant ? .11f : .07f); FollowCam.Kick(giant ? .55f : .38f, giant ? .44f : .30f);
        Crater.Dig(foot, .85f * size, 0);
        for (int i = 0; i < 4; i++) { float w = i * 1.571f + .6f; Marks.Put(Marks.Kind.Cracks, foot + new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w) * .8f) * (reach * .42f), .50f * size); }
        Splinters(foot, Seal, 1.5f * size, giant ? 26 : 18);
        for (int i = 0; i < 12; i++) { float w = i * .524f; var out_ = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)); Dust(foot + out_ * (reach * (i % 2 == 0 ? .34f : .62f)), out_ * 2.4f, giant ? 3 : 2); }
        if (one.roll) { one.StartCoroutine(one.Rolls(foot, reach / 3.6f)); one.StartCoroutine(one.Rolls(foot, reach / 6, .14f)); } else Dust(foot, Vector3.up, 14);
    }
    IEnumerator Rolls(Vector3 foot, float size, float after = 0) { if (after > 0) yield return new WaitForSeconds(after); var bump = new MaterialPropertyBlock(); float own = Random.Range(0, 50f); for (float t = 0; t < Rush; t += Time.deltaTime) { float w = t / Rush; bump.SetVector(Life, new Vector4(w, size * (.5f + 3.1f * (1 - Mathf.Pow(1 - w, 2.2f))), own, 1)); Graphics.DrawMesh(roll, Matrix4x4.Translate(foot), surge, 0, null, 0, bump, false, false); yield return null; } }

    IEnumerator Crowning(Vector3 foot, float to, float size, float life) { float own = Random.Range(0, 50f); for (float t = 0; t < life; t += Time.deltaTime) { Thrust.Crown(foot, to, size, t / life, own); yield return null; } }
    /// <summary>One of the three small pillars round the slam of her dragon, in the same fire as its ground wave.</summary>
    IEnumerator Small(Vector3 foot, float size)
    {
        foot += Crater.Shift(foot); Splinters(foot, Color.red, size, 5 + (int)(5 * size)); Flakes(foot, Vector3.up * .8f, Color.red, 8, .3f); float own = Random.Range(0, 50f); const float life = .44f;
        for (float t = 0; t < life; t += Time.deltaTime) { float a = t / life; Thrust.Pillar(foot, 1.7f * size, .48f * size, t, Mathf.Min(1, .3f + a * 5) * (1 - Mathf.SmoothStep(0, 1, (a - .4f) / .6f)), own, 6); Thrust.Crown(foot, .95f * size, .55f * size, a, own + 3, 9); yield return null; }
    }
    const float Hold = .07f;          // real seconds between the contact and the floor giving way

    /// <summary>The ring of points for Surge.shader: x, z the direction, y the place across the roll of dust.</summary>
    static Mesh Roller()
    {
        const int n = 44, m = 6; var v = new Vector3[(n + 1) * (m + 1)]; var tri = new int[n * m * 6]; int q = 0;
        for (int i = 0; i <= n; i++) for (int k = 0; k <= m; k++) { float a = i * Mathf.PI * 2 / n; int p = i * (m + 1) + k; v[p] = new Vector3(Mathf.Cos(a), k / (float)m, Mathf.Sin(a)); if (i < n && k < m) foreach (int d in new[] { 0, 1, m + 1, 1, m + 2, m + 1 }) tri[q++] = p + d; }
        return new Mesh { name = "Surge", vertices = v, triangles = tri, bounds = new Bounds(Vector3.zero, new Vector3(12, 3, 12)) };
    }

    /// <summary>The slam of the knight: white spikes, a ring of light and a half ball of heat run out, a pillar of fire, three more pillars, smoke, loose tongues; a small crater without embers stays.</summary>
    public static void Quake(Vector3 foot, float side, Color tone, float size = 1)
    {
        if (!one) return;
        foot.y = .03f; var at = foot + Vector3.up * .4f + FollowCam.Near * .4f; one.Light(at, tone, 2.2f, 4.6f * size, 1.5f, .45f); if (!Crater.Dig(foot, 1.05f * size, 0)) one.StartCoroutine(one.Burst_(foot, 3.3f * size)); one.StartCoroutine(one.After(foot, side, null, size, false));
        Solid(one.flash, Flash, at + FollowCam.Near * 2.0f, FollowCam.View, 3.6f * size, .22f, tone, .3f, whole: 1); one.StartCoroutine(one.Spikes(foot + Vector3.up * .05f, 11, 2.7f * size, .26f, true)); Ring(foot + Vector3.up * .35f, .5f, 3.9f * size, .45f, .10f); Ring(foot + Vector3.up * .06f, .3f, 3.1f * size, .60f, .13f);
        Blaze.Burst(at, Vector3.up, 13, 1.9f * size, .50f, false); Blaze.Wall(foot, .4f, 3.3f * size, .85f, 34, .95f, false); Splinters(foot, tone, 1.9f * size, 26); Flakes(foot, Vector3.up * 2.5f, tone, 50, 1.6f);
    }

    IEnumerator After(Vector3 foot, float side, Dragon dragon, float size, bool great)
    {
        float own = Random.Range(0, 50f), life = dragon != null ? 1.35f : .8f, high = 3.3f * size; bool three = false; float puffed = 0; var bump = new MaterialPropertyBlock(); great &= roll;          // great: with the roll of dust instead of the ball of heat
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life, up = 1 - Mathf.Pow(1 - Mathf.Min(1, a * 2.4f), 3), power = up * (1 - (dragon != null ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.30f, Clear, t)) : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.45f, 1, a))));          // it rises and settles
            if (dragon != null) { if (t < Clear) Thrust.Pillar(foot, high * (.35f + .65f * up), .85f * size, t, power, own); } else Blaze.Column(foot, high * (.35f + .65f * up), 1.05f * size, t, power, own);
            if ((dragon == null || t < .3f) && (puffed -= Time.deltaTime) < 0) { puffed = dragon != null ? .18f : .07f; float h = Random.Range(.30f, 1.05f); Puffs(foot + Vector3.up * (high * up * h) + Vector3.right * (Random.Range(-.3f, .3f) * h), 1, (.26f + .26f * h) * size); }
            if (great && t < Rush) { float w = t / Rush; bump.SetVector(Life, new Vector4(w, size * (.5f + 3.1f * (1 - Mathf.Pow(1 - w, 2.2f))), own, 1)); Graphics.DrawMesh(roll, Matrix4x4.Translate(foot), surge, 0, null, 0, bump, false, false); }
            else if (!great && t < .5f) { bump.SetVector(Age, new Vector4(1, Mathf.InverseLerp(.15f, .5f, t), .3f, 0)); bump.SetVector(HitAt, foot); float r = 2.9f * size * (1 - Mathf.Pow(1 - t / .5f, 3)); Graphics.DrawMesh(bowl, Matrix4x4.TRS(foot, Quaternion.identity, new Vector3(r, r * .55f, r)), shell, 0, null, 0, bump, false, false); }
            if (dragon != null)
            {
                float w = side * t * 8.5f + own, r = (.78f + .25f * a) * Mathf.SmoothStep(0, 1, t / .2f); dragon.Go(foot + new Vector3(Mathf.Cos(w) * r, .15f + (high + 1.0f) * Mathf.SmoothStep(0, 1, a * 1.05f), Mathf.Sin(w) * r));          // out of the hole in a widening circle, without a corner
                dragon.Draw(molten, .155f, 6, Mathf.InverseLerp(.72f, 1, a));
            }
            if (!three && t > (dragon != null ? .16f : .42f)) { three = true; for (int i = 0; i < 3; i++) { var spot = foot + new Vector3((i - 1) * 1.75f, 0, i == 1 ? 1.1f : -.55f) * size; if (dragon != null) { StartCoroutine(Small(spot, .65f)); } else { Erupt(spot, Color.red, .85f, false); Puffs(spot + Vector3.up * .8f, 3, .22f); } } if (dragon == null) FollowCam.Kick(.2f); }
            yield return null;
        }
        if (dragon != null) { dragon.Free(); for (int i = 0; i < 5; i++) { float w = i * 1.257f + own; Curl(foot + new Vector3(Mathf.Cos(w) * 1.9f, .05f, Mathf.Sin(w) * 1.3f) * size, .38f); } yield break; }          // only low flames on the rim are left
        for (int i = 0; i < 7; i++) { float w = i * .9f + own; Puffs(foot + new Vector3(Mathf.Cos(w) * 1.7f, .15f, Mathf.Sin(w) * 1.1f) * size, 1, .2f); Curl(foot + new Vector3(Mathf.Cos(w) * 1.9f, .05f, Mathf.Sin(w) * 1.3f) * size, .75f); }
        yield return new WaitForSeconds(.35f); for (int i = 0; i < 5; i++) { float w = i * 1.257f + own; Curl(foot + new Vector3(Mathf.Cos(w) * 1.5f, .05f, Mathf.Sin(w) * 1.0f) * size, .5f); }
    }

    const float Clear = .60f;          // seconds after the slam of her dragon: from here on nothing but the dragon stands before a body, the rest lies on the floor
    const float Rush = .85f; static readonly int Life = Shader.PropertyToID("_Life");          // seconds the dust rolls

    /// <summary>A loose tongue that rolls itself up while it burns out.</summary>
    static void Curl(Vector3 at, float size) { float w = Random.Range(0, 6.28f); var d = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)); Blaze.Throw(at, Vector3.up * size + d * size * .35f, -d * size * .9f + Vector3.up * size * .1f, d * .3f + Vector3.up * .35f, size * .19f, Random.Range(.5f, .8f), false); }

    /// <summary>Smoke that rises behind the fire: flat drawn puffs of dark see-through smoke (Pyre.cs; owner, 28 December 2026: "fire spell should have some form of smoke"). size: the width of one of the old round puffs, metres.</summary>
    public static void Puffs(Vector3 at, int count, float size)
    {
        if (!one) return;
        for (int i = 0; i < count; i++) if (!Pyre.Smoke(at + Random.insideUnitSphere * size, Vector3.up * Random.Range(.6f, 1.2f) + Random.insideUnitSphere * .3f, size * Random.Range(1.7f, 2.7f), Random.Range(1.0f, 1.6f), .35f)) one.smoke.Emit(new ParticleSystem.EmitParams { position = at + Random.insideUnitSphere * size - FollowCam.Near * .35f, velocity = Vector3.up * Random.Range(.7f, 1.5f) + Random.insideUnitSphere * .35f, startSize = size * Random.Range(.9f, 1.7f), startLifetime = Random.Range(1.1f, 1.9f), startColor = Color.Lerp(new Color(.26f, .23f, .27f), new Color(.40f, .35f, .38f), Random.value), rotation3D = Random.insideUnitSphere * 180 }, 1);
    }

    /// <summary>A thin breath from hot ground: smoke, or steam in the rain.</summary>
    public static void Fume(Vector3 at, bool steam) { if (one) one.smoke.Emit(new ParticleSystem.EmitParams { position = at, velocity = Vector3.up * Random.Range(.5f, .9f) + Random.insideUnitSphere * .15f, startSize = Random.Range(.10f, .18f) * (steam ? 1.3f : 1), startLifetime = Random.Range(.8f, 1.4f), startColor = steam ? new Color(.52f, .56f, .62f) : new Color(.24f, .23f, .27f), rotation3D = Random.insideUnitSphere * 180 }, 1); }

    /// <summary>A shot that met nobody comes down: a small fire and a scorched spot. size: of the shot.</summary>
    public static void Land(Vector3 at, Color tone, float size) { at.y = .05f; Marks.Put(Marks.Kind.Scorch, at, .14f + 1.2f * size, Cold(tone) ? 2 : 0); Graze(at + Crater.Shift(at), Vector3.up, tone, .5f + size); }

    /// <summary>Lightning has struck the floor: a small black hole with burns around it glows blue, stones and sparks fly, steam and dust roll outwards.</summary>
    public static void Struck(Vector3 foot, bool wet)
    {
        if (!one) return; if (Crater.Dig(foot, .55f, 2)) Marks.Put(Marks.Kind.Bolt, foot, 2.0f, 1); else one.StartCoroutine(one.Burst_(foot, 1.7f, true)); var up = foot + Vector3.up * .15f;
        Blaze.Burst(up, Vector3.up, 12, 1.0f, .5f, true); for (int i = 0; i < 9; i++) { float w = i * .698f; var d = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)); Dust(foot + d * .5f, d * 2.4f, 2); }
        for (int i = 0; i < 14; i++) one.rocks.Emit(new ParticleSystem.EmitParams { position = up + Random.insideUnitSphere * .3f, velocity = new Vector3(Random.Range(-2.6f, 2.6f), Random.Range(2.6f, 5.8f), Random.Range(-2.2f, 1.6f)), startSize = Random.Range(.06f, .17f), startLifetime = Random.Range(.6f, 1f), startColor = new Color(.5f, .7f, 1.4f), rotation3D = Random.insideUnitSphere * 360, angularVelocity3D = Random.insideUnitSphere * 700 }, 1);
        Puffs(up, wet ? 9 : 5, .42f); FollowCam.Kick(.34f);
    }

    /// <summary>The floor bursts: cracks run out from the spot, glow, and cool down.</summary>
    IEnumerator Burst_(Vector3 foot, float size, Cool cold = default)
    {
        var look = new MaterialPropertyBlock(); float own = Mathf.Floor(Random.Range(0, 50f)); foot.y = .02f; if (cold) look.SetFloat("_Cold", 1);
        for (float t = 0; t < 2.7f; t += Time.deltaTime)
        {
            look.SetVector(Age, new Vector4(1 - Mathf.Pow(1 - Mathf.Min(1, t / .22f), 3), Mathf.InverseLerp(.4f, 2.7f, t), own, 0));
            Graphics.DrawMesh(flash, Matrix4x4.TRS(foot, Quaternion.Euler(90, 0, 0), Vector3.one * size * 2), crack, 0, null, 0, look, false, false); yield return null;
        }
    }

    /// <summary>White-hot spikes shoot out of a spot. half: only upwards, out of the floor.</summary>
    IEnumerator Spikes(Vector3 at, int count, float size, float life, bool half, Vector3 lean = default)
    {
        float own = Random.Range(0, 50f); var way = new Vector3[count]; var view = FollowCam.View; var tilt = Quaternion.Inverse(view) * lean;
        for (int i = 0; i < count; i++) { float a = half ? Mathf.PI * (i + .5f + Random.Range(-.3f, .3f)) / count : (i + Random.Range(-.3f, .3f)) * 6.283f / count; var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0); way[i] = view * d * (size * Random.Range(.40f, 1) * (half ? .55f + .45f * Mathf.Sin(a) : 1 + .7f * Vector3.Dot(d, tilt))); }
        for (float t = 0; t < life; t += Blaze.Real)
        {
            float a = t / life, out_ = 1 - Mathf.Pow(1 - a, 4), root = a * a * .9f;
            for (int i = 0; i < count; i++) { for (int k = 0; k < 6; k++) P(k, at + FollowCam.Near * .3f + way[i] * (Mathf.Lerp(root, 1, k / 5f) * out_)); Blaze.Strip(6, size * .055f * (1 - a * .6f), 0, .12f, 1, own + i, a > .75f ? (a - .75f) * 3 : 0); }
            yield return null;
        }
    }

    /// <summary>A thin ring of light that runs outwards. Flat on the floor, or upright across a way.</summary>
    static void Ring(Vector3 at, float from, float to, float life, float wide, Vector3 axis = default, Vector3 move = default) => one.StartCoroutine(one.Hoop(at, from, to, life, wide, axis == default ? Vector3.up : axis, move));

    IEnumerator Hoop(Vector3 at, float from, float to, float life, float wide, Vector3 axis, Vector3 move)
    {
        float own = Random.Range(0, 50f); var x = Vector3.Cross(axis, Mathf.Abs(axis.y) > .9f ? Vector3.right : Vector3.up).normalized; var y = Vector3.Cross(axis, x);
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life, r = Mathf.Lerp(from, to, 1 - (1 - a) * (1 - a));
            for (int half = 0; half < 2; half++) { for (int k = 0; k < 40; k++) { float w = (half + k / 38f) * Mathf.PI + t * 5; P(k, at + move * a + (x * Mathf.Cos(w) + y * Mathf.Sin(w)) * r); } Blaze.Strip(40, wide * (1 - .7f * a), .02f, .22f, 1, own + half * 9, Mathf.InverseLerp(.55f, 1, a)); }
            yield return null;
        }
    }

    /// <summary>The counter: a giant fist of fire flies out, rings of light around its wrist, bursts at the end of its way.</summary>
    public static void Fist(Vector3 from, Vector3 way, float seconds) { if (one) one.StartCoroutine(one.Punch(from, way, seconds)); }

    IEnumerator Punch(Vector3 from, Vector3 way, float seconds)
    {
        var dir = way.normalized; float own = Random.Range(0, 50f), next = .04f; var look = new MaterialPropertyBlock(); var turn = Quaternion.LookRotation(dir, FollowCam.Near * .8f + Vector3.up * .5f);
        Solid(flash, Flash, from + FollowCam.Near * .4f, FollowCam.View, 2.2f, .18f, Color.red, .3f, whole: 1); Burst_(from, dir, .7f, .34f); int rings = 0;
        for (float t = 0; t < seconds + .10f; t += Time.deltaTime)
        {
            float a = Mathf.Min(1, t / seconds), go = 1 - (1 - a) * (1 - a), big = 1.05f * Mathf.SmoothStep(.35f, 1, a * 5), gone = Mathf.InverseLerp(seconds, seconds + .10f, t); var at = from + way * go;
            look.SetVector(Age, new Vector4(gone, 0, own, 0)); Graphics.DrawMesh(fist, Matrix4x4.TRS(at, turn * Quaternion.Euler(0, 0, 10 * Mathf.Sin(t * 30)), Vector3.one * big), molten, 0, null, 0, look, false, false);
            // fire torn off its edges, streaming back
            float tail = Mathf.Min(2.4f, .5f + way.magnitude * go);
            Thrust.Wake(at, dir, big, tail, t, gone, own);
            if (t > next && rings < 3) { rings++; next += .09f; Ring(at - dir * .55f, .32f, .72f, .28f, .045f, (dir + FollowCam.Near * .7f).normalized, -dir * .5f); }
            yield return null;
        }
        Burst_(from + way + dir * .2f, dir, 1.55f, .5f); Puffs(from + way + Vector3.up * .2f, 2, .2f); Flakes(from + way, dir, Color.red, 9, .37f); Marks.Put(Marks.Kind.Cracks, from + way, 1.15f); Ring(from + way, .3f, 1.3f, .32f, .06f, (dir + FollowCam.Near * .7f).normalized);
    }

    /// <summary>The fire of a giant blow that lands, on its way (Thrust.Spray).</summary>
    static void Burst_(Vector3 at, Vector3 dir, float size, float life) { if (one) one.StartCoroutine(one.Spraying(at, dir, size, life)); }
    IEnumerator Spraying(Vector3 at, Vector3 dir, float size, float life) { dir.y = 0; dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector3.right; float own = Random.Range(0, 50f); for (float t = 0; t < life; t += Time.deltaTime) { Thrust.Spray(at, dir, size, t / life, own); yield return null; } }

    /// <summary>The wide counter punch: the fist of fire thrusts forward and a low crescent of flames runs out from it over everything it hits. from: her place on the floor; dir: where she strikes; reach: metres; half: half the opening angle in degrees; seconds: until the front is at its end; might: 0 usual .. 1, a larger fist and more and higher fire on the same area. It covers exactly the area of the rule and does not flash.</summary>
    public static void Fan(Vector3 from, Vector3 dir, float reach, float half, float seconds) { if (one) one.StartCoroutine(one.Sweep_(from, dir, reach, half, seconds)); }

    IEnumerator Sweep_(Vector3 from, Vector3 dir, float reach, float half, float seconds)
    {
        const float after = .30f; dir.y = 0; dir = dir.normalized; var side = Vector3.Cross(Vector3.up, dir); float own = Random.Range(0, 50f); var look = new MaterialPropertyBlock(); var turn = Quaternion.LookRotation(dir, FollowCam.Near * .8f + Vector3.up * .5f);
        Vector3 Way(float share) { float w = share * half * Mathf.Deg2Rad; return dir * Mathf.Cos(w) + side * Mathf.Sin(w); }
        for (float t = 0; t < seconds + after; t += Time.deltaTime)
        {
            float a = Mathf.Min(1, t / seconds), go = 1 - (1 - a) * (1 - a), gone = Mathf.InverseLerp(seconds, seconds + after, t), front = Mathf.Lerp(.45f, reach, go);
            Thrust.Fan(from, dir, half, front, Mathf.SmoothStep(.4f, 1, a * 3), gone, own);
            if (t < seconds + .06f) { float big = .72f * Mathf.SmoothStep(.35f, 1, a * 4), burnt = Mathf.InverseLerp(seconds * .3f, seconds + .06f, t); look.SetVector(Age, new Vector4(burnt, 0, own, 0)); Graphics.DrawMesh(fist, Matrix4x4.TRS(from + dir * Mathf.Lerp(.55f, reach * .72f, go) + Vector3.up * .62f, turn, Vector3.one * big), molten, 0, null, 0, look, false, false); }
            yield return null;
        }
        for (int i = -1; i < 2; i++) Marks.Put(Marks.Kind.Scorch, from + Way(i * .6f) * (reach * .85f), .34f);
    }
    /// <summary>The blow at a weak point: four bright corners close in on the place, then a small cross of light opens there. It comes besides the usual sign of the blow. dir: where the blow goes.</summary>
    public static void Weak(Fighter foe, Vector3 point, Vector3 dir) { if (one) one.StartCoroutine(one.Pierce(foe, point, dir)); }

    IEnumerator Pierce(Fighter foe, Vector3 at, Vector3 dir)
    {
        const float close = .11f, life = .42f; if (Hits.Newest is { on: true, age: < .05f } m) at = m.at; at += FollowCam.Near * .4f; var start = foe ? foe.Drawn : at; Vector3 right = FollowCam.View * Vector3.right, up = FollowCam.View * Vector3.up; float lean = Vector3.Dot(dir, right) < 0 ? -.35f : .35f;
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            var mid = at + (foe ? foe.Drawn - start : Vector3.zero); float a = Mathf.Min(1, t / close), open = Mathf.InverseLerp(close, .20f, t), gone = Mathf.InverseLerp(.24f, life, t), r = Mathf.Lerp(.42f, .21f, 1 - (1 - a) * (1 - a));
            for (int i = 0; i < 4; i++)
            {
                float w = lean + Mathf.PI / 4 + i * Mathf.PI / 2; for (int k = 0; k < 8; k++) { float q = w + (k / 7f - .5f) * .75f; P(k, mid + (right * Mathf.Cos(q) + up * Mathf.Sin(q)) * r); } Blaze.Strip(8, .020f * (1 - gone), 0, 1, 1, i, 0, white: true);
                if (open <= 0) continue; w = lean + i * Mathf.PI / 2; var way = right * Mathf.Cos(w) + up * Mathf.Sin(w); float far = (i % 2 == 0 ? .32f : .17f) * open; for (int k = 0; k < 6; k++) { float q = k / 5f; P(k, mid + way * (far * Mathf.Lerp(.5f * gone, 1, q))); thorn[k] = 1 - q; } Blaze.Strip(6, .034f * (1 - gone), 0, 1, 1, i, 0, white: true, widths: thorn);
            }
            yield return null;
        }
    }
    static readonly float[] thorn = new float[64];

    /// <summary>An explosion: balls of fire, tongues, a ring of flames, smoke that stays a moment.</summary>
    public static void Boom(Vector3 at, float size)
    {
        if (!one) return;
        Solid(one.flash, Flash, at + FollowCam.Near * .5f, FollowCam.View, 1.9f * size, .16f, Color.red, .3f, whole: .8f);
        if (!Pyre.Burst(at, 4 + (int)(4 * size), .34f * size)) for (int i = 0; i < (int)(11 * size); i++) { var d = Random.onUnitSphere; one.blast.Emit(new ParticleSystem.EmitParams { position = at + d * .14f * size, velocity = d * Random.Range(1.2f, 3.0f) * size + Vector3.up * .4f, startSize = Random.Range(.22f, .46f) * size, startLifetime = Random.Range(.28f, .50f), startColor = new Color(.40f, .06f, .03f), rotation3D = Random.insideUnitSphere * 360 }, 1); }
        Blaze.Burst(at, Vector3.up, 9, .95f * size, .48f, false); var foot = at; foot.y = .03f; Blaze.Wall(foot, .3f * size, 1.25f * size, .32f, 10, .5f, false); Puffs(at + Vector3.up * .2f, 2, .16f * size); Flakes(at, Vector3.up, Color.red, 9, .3f * size);
    }

    /// <summary>A small burst of tongues, for the begin of something.</summary>
    public static void Burst(Vector3 at, float size) { if (one) { Blaze.Burst(at, Vector3.up, 10, size, .4f, false); Solid(one.flash, Flash, at + FollowCam.Near * .4f, FollowCam.View, 1.6f * size, .16f, Color.red, .3f, whole: 1); } }

    /// <summary>A flying ball of fire, for one picture.</summary>
    public static void Comet(Vector3 at, Vector3 way, float size, float own)
    {
        if (!one) return; Vector3 u = Vector3.Cross(way, FollowCam.Near).normalized, w = Vector3.Cross(way, u); float t = Time.time;
        for (int i = 0; i < 5; i++) { float a = i * 1.257f + t * 9; var rim = u * Mathf.Cos(a) + w * Mathf.Sin(a); for (int k = 0; k < 9; k++) { float s = k / 8f; P(k, at + way * (size * .55f) + rim * (size * .55f * Mathf.Sin(Mathf.Min(1, s * 2.5f) * 1.57f) * (1 - s * .7f)) - way * (size * 5.2f * s)); } Blaze.Strip(9, size * .52f, 0, 1, 1, own + i * 5); }
    }

    /// <summary>Fire winds up around somebody who is healed or made stronger. water: the grey blue of Lielle instead of fire.</summary>
    public static void Bless(Transform who, float seconds, float strength = 1, bool water = false) { if (one) one.StartCoroutine(one.Wind(who, seconds, strength, water ? Cool.Water : default)); }

    IEnumerator Wind(Transform who, float seconds, float strength, Cool cold)
    {
        float own = Random.Range(0, 50f); if (!cold) Ring(Fighter.Spot_(who) + Vector3.up * .05f, .15f, .75f, .4f, .05f);
        for (float t = 0; t < seconds && who; t += Time.deltaTime) { float a = t / seconds; var foot = Fighter.Spot_(who); for (int i = 0; i < 3; i++) Blaze.Spiral(foot, 1.5f, .52f, .36f, .06f, i * 2.094f + t * 7, .9f, .065f * strength, 1, .9f, own + i * 5, Mathf.InverseLerp(.65f, 1, a), cold, Mathf.Max(0, a * 1.5f - .6f), Mathf.Min(1, a * 2.4f)); yield return null; }
    }

    /// <summary>Turns local x to a direction and local z away from us, seen by a fighter from its side.</summary>
    static Quaternion Along(Vector3 way, Fighter f)
    {
        var far = Vector3.Cross(f.transform.forward, Vector3.up); far = Vector3.ProjectOnPlane(far, way).normalized; return Quaternion.LookRotation(far, Vector3.Cross(far, way));
    }

    /// <summary>A swung blow draws arcs of fire that end at the fist or foot. roll: where it came from: 0 below, 90 from our side, 180 over the top, -90 from the far side.</summary>
    public static void Sweep(Fighter f, Vector3 middle, Vector3 tip, float roll, int weight, Color tone) { if (one && Fire_(f) > .02f) one.StartCoroutine(one.Arc(f, middle, tip, roll, weight, Cold(tone))); }
    /// <summary>How much fire a blow drags behind it: a hero without stacks strikes with bare hands (Hero.Flare).</summary>
    static float Fire_(Fighter f) => f is Hero h ? h.Flare : 1;

    IEnumerator Arc(Fighter f, Vector3 middle, Vector3 tip, float roll, int weight, Cool cold)
    {
        var way = tip - middle; float side = f.Right ? 1 : -1, size = way.magnitude * 1.02f, life = weight > 0 ? .36f : .26f, thin = Mathf.Lerp(.25f, 1, Mathf.Sqrt(Fire_(f))), own = Random.Range(0, 50f); way = way.normalized;
        var turn = Quaternion.AngleAxis(roll * side, way) * Along(way, f); var body = f.transform; var from = body.position; int rows = weight > 0 ? 2 : 1;
        Vector3 Spot(float degrees, float r) => middle + turn * new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad) * r, Mathf.Sin(degrees * Mathf.Deg2Rad) * r, 0);
        for (int i = 0; i < 1 + weight && i < 3; i++) { float d = -18 - 24 * i; var spot = Spot(d, size * .95f); Blaze.Throw(spot, (spot - middle).normalized * size * .24f, (Spot(d + 40, size) - spot) * .24f, Vector3.up * .3f, size * .055f * thin, .30f, cold, .8f, .03f * i); }
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life, go = 1 - (1 - a) * (1 - a); var with = body ? body.position - from : Vector3.zero;
            for (int j = rows - 1; j >= 0; j--)
            {
                const int n = 24; float head = 5 - 12 * j + 8 * go, far = (weight > 0 ? 125 - 30 * j : 95) * (1 - .70f * go), r = size * (1 - .15f * j) * (1 + .07f * go);
                for (int k = 0; k < n; k++) P(k, Spot(head - far * k / (n - 1f), r) + with + FollowCam.Near * (.05f - .03f * j));
                Blaze.Strip(n, size * thin * ((weight > 0 ? .115f : .085f) - .03f * j), .02f + .25f * a, 1, 1 - .2f * j, own + j * 9, Mathf.InverseLerp(.30f, 1, a), cold);
            }
            yield return null;
        }
    }

    static void P(int k, Vector3 at) => Blaze.P[k] = at;

    /// <summary>One thrown crescent. way: how far it flies.</summary>
    public static void Wave(Vector3 from, Vector3 way, float seconds, Color tone) { if (one) one.StartCoroutine(one.Crescent(from, way, seconds * 1.2f, Cold(tone))); }

    IEnumerator Crescent(Vector3 from, Vector3 way, float life, Cool cold)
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
            if (t >= next) { next = t + .035f; Blaze.Throw(mid + up * Random.Range(-.6f, .6f) - go * .2f, -go * .6f, up * Random.Range(-.2f, .2f), go * 1.5f, .08f, .32f, cold); var floor = mid; floor.y = 0; Track(floor, 1, cold ? Color.cyan : Color.red, -go); }
            yield return null;
        }
    }

    MaterialPropertyBlock look;

    /// <summary>Shows a solid effect. grow: how much it swells; with: goes along with this body; way: flies this far.</summary>
    static float lastStar;
    static void Solid(Mesh shape, int kind, Vector3 at, Quaternion turn, float size, float life, Color tone, float grow = .35f, float side = 1, Transform with = null, Vector3 way = default, float wait = 0, float whole = 0)
    {
        // Stars of light: at most two a second in the whole picture, smaller, and they swell and fade instead of popping.
        if (kind == Flash) { if (Time.unscaledTime - lastStar < .5f) return; lastStar = Time.unscaledTime; size *= .7f; life = Mathf.Max(.42f, life * 2); whole *= .35f; }
        one.StartCoroutine(one.Last(shape, kind, at, turn, size, life, tone, grow, side, with, way, wait, whole));
    }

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
    float lamp, lampWant, shade, shadeWant, lampSize; Vector3 lampAt;
    /// <summary>A blow lights up the figures and the ground. It swells and fades softly and never jumps: with five heroes hitting at once, hard flashes would flicker, which hurts the eyes and can be dangerous.</summary>
    void Light(Vector3 at, Color tone, float strength, float size, float life, float dark)
    {
        var glow = Color.Lerp(tone, Warm(tone), .5f); Glows.Flash(at + Vector3.up * .15f, size * .55f, glow / Mathf.Max(.01f, glow.maxColorComponent), Mathf.Min(strength, 1.5f) * .75f, life);
        strength = Mathf.Min(strength, 1.5f) * .5f; if (strength < lampWant * .7f) return; lampWant = strength; shadeWant = Mathf.Max(shadeWant, dark > .4f ? .22f : 0);
        if (lamp < .08f) { lampAt = at; lampSize = size; } lampGoal = at; sizeGoal = size; Shader.SetGlobalColor(FlareTone, Color.Lerp(tone, Warm(tone), .5f));
    }
    Vector3 lampGoal; float sizeGoal;

    void Glimmer()
    {
        float dt = Blaze.Real; Glows.Step(dt); lamp = Mathf.Lerp(lamp, lampWant, 1 - Mathf.Exp(-9 * dt)); lampWant = Mathf.MoveTowards(lampWant, 0, dt * 1.1f); shade = Mathf.Lerp(shade, shadeWant, 1 - Mathf.Exp(-4 * dt)); shadeWant = Mathf.MoveTowards(shadeWant, 0, dt * .25f);
        lampAt = Vector3.Lerp(lampAt, lampGoal, 1 - Mathf.Exp(-9 * dt)); lampSize = Mathf.Lerp(lampSize, sizeGoal, 1 - Mathf.Exp(-9 * dt)); var cam = Camera.main; if (!cam) return;
        var v = cam.WorldToViewportPoint(lampAt) * 2 - Vector3.one; var pan = Shader.GetGlobalVector("_Pan"); Shader.SetGlobalVector(HotAt, new Vector4(lampAt.x, lampAt.y, lampAt.z, lampSize * .75f));
        Shader.SetGlobalVector(Flare, new Vector4(v.x * pan.z, v.y * pan.w + pan.y - .3f, lamp, lampSize * .9f)); Shader.SetGlobalFloat(Dim, shade);
    }

    public static void Warn(Vector3 at) { if (one) one.StartCoroutine(one.Last(one.flash, Flash, at + FollowCam.Near * .3f, FollowCam.View, .8f, .45f, Color.red, .2f, 1, null, default, 0, .5f)); }

    /// <summary>A straight blow drives a lance of fire ahead of fist or foot, two thin flames wind around it.</summary>
    public static void Thrusts(Fighter f, Vector3 from, Vector3 tip, int weight, bool heavy, Color tone) { if (one && Fire_(f) is > .02f and var lit) one.StartCoroutine(one.Lance(f, from, tip, (heavy ? .90f + .08f * weight : .62f) * Mathf.Lerp(.2f, 1, Mathf.Sqrt(lit)), heavy ? .32f : .22f, Cold(tone))); }

    IEnumerator Lance(Fighter f, Vector3 from, Vector3 tip, float big, float life, Cool cold)
    {
        var way = (tip - from).normalized; var start = f.Drawn; float own = Random.Range(0, 50f); Vector3 u = Vector3.Cross(way, FollowCam.Near).normalized, w = Vector3.Cross(way, u);
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            float a = t / life, go = 1 - (1 - a) * (1 - a), gone = Mathf.InverseLerp(.40f, 1, a); var head = tip + way * (big * (.02f + .20f * go)) + (f ? f.Drawn - start : Vector3.zero);
            for (int i = 0; i < (big > .8f ? 2 : 1); i++)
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
    RenderTexture trail; Mesh plane; MeshRenderer layer;          // layer: a real part of the stage, not Graphics.DrawMesh: a film draws each picture four times, and what is laid by DrawMesh is only in the first
    static readonly int Shades = Shader.PropertyToID("_Shades");

    void Update()
    {
        slowLeft -= Blaze.Real; Pace(); Glimmer(); night = Mathf.MoveTowards(night, dark, Blaze.Real * 1.6f); Shader.SetGlobalFloat(Night_, night);
        shown.Clear();                                // the traces run right after this and fill it again
        Given();
        if (Hero.One) embers.transform.position = Hero.One.transform.position + Vector3.up * .5f;
    }

    /// <summary>The picture of the shades is large (screen size, four samples). It is borrowed for the picture it is drawn in: Unity hands the same one out again at once while there are shades, and frees it a moment after the last.</summary>
    void Given() { if (trail) { RenderTexture.ReleaseTemporary(trail); trail = null; } }

    void LateUpdate() => Ghosts.Flakes();

    /// <summary>One more shade in this picture, with a look of its own. The mesh has one part.</summary>
    public static void Ghost(Mesh mesh, Matrix4x4 at, Material skin, Color tone, Vector4 copy) { if (one) one.shown.Add((mesh, 0, at, skin, tone, copy)); }

    void DrawTrail(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
    {
        bool here = shown.Count > 0 && cam == Camera.main; if (layer && layer.enabled != here) layer.enabled = here; if (!here) return;          // only the camera of the fight sees it
        int h = Mathf.Min(1080, cam.pixelHeight), w = h * cam.pixelWidth / cam.pixelHeight;
        if (!trail || trail.width != w || trail.height != h)
        {
            Given();
            trail = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.Default, RenderTextureReadWrite.Default, 4);         // four samples: clean edges, no blur
            trail.wrapMode = TextureWrapMode.Repeat; trail.filterMode = FilterMode.Bilinear;
        }
        var c = UnityEngine.Rendering.CommandBufferPool.Get("Shades");
        c.SetRenderTarget(trail); c.ClearRenderTarget(true, true, Color.clear);
        c.SetViewProjectionMatrices(cam.worldToCameraMatrix, cam.projectionMatrix);
        foreach (var s in shown) { c.SetGlobalColor(Edge, s.tone); c.SetGlobalVector(Copy, s.copy); c.DrawMesh(s.mesh, s.at, s.skin, s.part, s.skin.FindPass("Ghost")); }
        c.SetGlobalTexture(Shades, trail);
        context.ExecuteCommandBuffer(c); context.Submit();
        UnityEngine.Rendering.CommandBufferPool.Release(c);
    }

    // Meshes of shades that are over are kept for the next ones: making and destroying one for every part of a body at every dash costs time. So many at most.
    static readonly System.Collections.Generic.Stack<Mesh> idle = new(); const int Kept = 16;

    class Stamp { public (Mesh mesh, Matrix4x4 at, Material[] skin)[] shapes; public Vector3 move, middle; public float row, age; }

    /// <summary>Leaves the pose of this moment standing as a shade, and for some seconds one more for every bit of the way. fresh: each with the pose of its own moment.</summary>
    public static void Shade(Fighter f, Color tone, float seconds = 0, float gap = .4f, bool fresh = false, float life = .26f, float tint = .14f, float swell = 0, float step = .07f) { if (one && f is not Hero { Armed: true } && (f == Hero.One || f is Hero { Casting: true })) one.StartCoroutine(one.Trace(f, tone, seconds, gap, fresh, life, tint, swell, step)); }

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

    static readonly System.Collections.Generic.Dictionary<(Mesh, int), int[]> light = new();
    /// <summary>An afterimage is one flat colour: the lightest version of the body is enough.</summary>
    static void Lighter(Mesh m, Mesh from)
    {
        int last = from.lodCount - 1; if (last < 1) return;
        for (int s = 0; s < from.subMeshCount; s++) { if (!light.TryGetValue((from, s), out var list)) light[(from, s)] = list = from.GetIndices(s, last, false); if (s == 0) m.lodCount = 1; m.SetTriangles(list, s, false); }
    }

    IEnumerator Trace(Fighter f, Color tone, float seconds, float gap, bool fresh, float life, float tint, float swell, float step)
    {
        var skins = f.GetComponentsInChildren<SkinnedMeshRenderer>();
        var made = new System.Collections.Generic.List<Mesh>(); var stamps = new System.Collections.Generic.List<Stamp>();
        (Mesh, Matrix4x4, Material[])[] Bake()
        {
            var all = new (Mesh, Matrix4x4, Material[])[skins.Length];
            for (int i = 0; i < skins.Length; i++) { var m = idle.Count > 0 ? idle.Pop() : null; if (m) m.Clear(); else m = new Mesh(); made.Add(m); skins[i].BakeMesh(m, true); Lighter(m, skins[i].sharedMesh); all[i] = (m, skins[i].transform.localToWorldMatrix, f.PlainOf(skins[i])); }
            return all;
        }
        var shapes = Bake(); Vector3 baked = f.Drawn, last = baked;
        // A ghost trail: with every new copy the ones before it fade a step, so the tail thins out also when a dash takes only a few frames.
        void Put(Vector3 at) { foreach (var s in stamps) s.age += step; stamps.Add(new Stamp { shapes = shapes, move = at - baked, middle = at + Vector3.up * .7f, row = at.z }); }
        Put(baked);
        for (float t = 0; t < seconds || stamps.Count > 0; t += Time.deltaTime)
        {
            if (t < seconds && f)
            {
                var now = f.Drawn;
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
        foreach (var m in made) if (idle.Count < Kept) idle.Push(m); else Destroy(m);
    }

    /// <summary>Dust from the floor. at: spot on the floor, way: where it is blown.</summary>
    public static void Dust(Vector3 at, Vector3 way, int count)
    {
        if (!one) return;
        at += Crater.Shift(at); Roll(one.dust, at + Vector3.up * .06f, way * .8f + Vector3.up * .25f, count, .10f, new Color(.72f, .64f, .66f), 1.1f);
    }

    /// <summary>A low ring of dust that rolls outwards over the floor from under a struck body.</summary>
    public static void Rolled(Vector3 at)
    {
        if (!one) return; at += Crater.Shift(at); float from = Random.Range(0, 6.28f);
        for (int i = 0; i < 9; i++) { float w = from + i * .698f; var way = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)); Roll(one.dust, at + way * .20f + Vector3.up * .05f, way * 1.9f, 1, .13f, new Color(.72f, .64f, .66f), .15f); }
    }

    class Guard { public Hero who; public bool still, burst, over; public float struck, left, used, worn, fit, there, run; public Vector3 met, at; }          // run: how far the bands of Storm have run
    readonly System.Collections.Generic.List<Guard> guards = new(); Material far_, near_, loose_;

    /// <summary>The barrier rises around her as long as the guard is up (or for some seconds): a ball of plates of cooled lava, cut off by the ground, with runes, which catch fire one after the other, flames stand on the edge. It flares where it is hit; at the end its plates fade away calmly.
    /// How worn it looks is told by Wear, that it is broken by force by Shatter.</summary>
    public static void Shield(Hero h, float seconds = 0) { if (!one) return; var g = one.guards.Find(x => x.who == h && !x.burst && !x.over && (!x.still || h.Firm)); if (g != null) { g.left = Mathf.Max(g.left, seconds); return; } one.StartCoroutine(one.Shine(h, seconds)); }

    /// <summary>How much of the strength of the barrier is used up, 0..1. To be called whenever it changes, or every picture.</summary>
    public static void Wear(Hero h, float used) { var g = one ? one.guards.FindLast(x => x.who == h) : null; if (g != null) g.used = Mathf.Clamp01(used); }
    /// <summary>The barrier is broken by force: its plates burst outwards. To be called in the moment in which it ends; without it the plates fade away calmly.</summary>
    public static void Shatter(Hero h, float reach = BlastWide) { var g = one ? one.guards.FindLast(x => x.who == h) : null; if (g != null) { g.burst = true; g.used = 1; g.left = 0; one.StartCoroutine(one.Blast_(g.at, reach, h.DomeFit)); } }
    /// <summary>How far the fire of the breaking barrier runs out, metres.</summary>
    public const float BlastWide = Sizes.Small;

    /// <summary>Only for checks: where the dome of this one is drawn.</summary>
    public static bool DomeAt(Hero h, out Vector3 at) { var g = one ? one.guards.FindLast(x => x.who == h) : null; at = g != null ? g.at : default; return g != null; }

    static readonly int HitAt = Shader.PropertyToID("_HitAt"), Turn = Shader.PropertyToID("_Side"), Worn = Shader.PropertyToID("_Wear"), Near0 = Shader.PropertyToID("_Near0"), Near1 = Shader.PropertyToID("_Near1"), Piece = Shader.PropertyToID("_Part");
    /// <summary>Only for checks: no plate stands out of the ball, so that its outline can be measured.</summary>
    public static bool Smooth;

    /// <summary>The barrier is a ball cut off by the ground: its radius and how high its middle is, so that it is 1.65 m high, with room over her head (she is 1.37 m tall there), and on the ground as wide as its mark. Lin's is the same ball made smaller as a whole (Hero.DomeFit), 1.31 m high: room over her crouch, not over her standing. Dome.shader (Cut) and Forge.Plates know the same numbers. Its mark on the floor is as wide as the place it keeps free of enemies (Hero.Rim less half a body).</summary>
    public const float BallWide = 1.20f, BallHigh = .45f, BallMark = 1.10f;

    static readonly float[] even = System.Array.ConvertAll(new float[64], _ => 1f);
    /// <summary>The two domes that cover most of this one on the screen, for Firedome.shader: middle and size of theirs in sizes of their own, so that a place v of this dome (1 at its outline) lies in theirs where v * z + xy is shorter than 1.</summary>
    static Guard drawn; static Vector4 near0, near1;
    static void Neighbours(Vector3 mid, float r)
    {
        near0 = near1 = Vector4.zero; if (drawn == null || one.guards.Count < 2) return;
        var view = Quaternion.Inverse(FollowCam.View); var eye = Camera.main.transform.position; var me = view * (mid - eye); float best0 = 1, best1 = 1;
        foreach (var g in one.guards)
        {
            if (g == drawn || g.there <= 0) continue; float wide = BallWide * g.fit; var it = view * (g.at + Vector3.up * (BallHigh * g.fit) - eye); float s = r / me.z * it.z / wide; var off = (new Vector2(me.x, me.y) / me.z - new Vector2(it.x, it.y) / it.z) * (it.z / wide); float gap = off.magnitude / (1 + s); if (gap >= 1) continue;
            var n = new Vector4(off.x, off.y, s, g.there); if (gap < best0) { near1 = near0; best1 = best0; near0 = n; best0 = gap; } else if (gap < best1) { near1 = n; best1 = gap; }
        }
    }

    /// <summary>The barrier for one picture. mid: her place on the ground; up: how far it has risen; apart: how far it has broken; struck: 1..0 after a blow at the place met. However the camera looks, its outline is that of a true ball: Dome.shader draws it as if it stood in the middle of the picture, and the burning edge is a circle that faces us, closed below by the front of the circle on the ground. flames: the small ones on the edge; worn: how much of its strength is used up; burst: broken by force.</summary>
    public static void Ball(Vector3 mid, float turn, float own, float up, float apart, float struck, Vector3 met, MaterialPropertyBlock look, bool flames = true, float worn = 0, bool burst = false, float fit = 1)
    {
        if (!one || !one.dome) return; if (!one.far_) { one.far_ = new Material(one.dome) { renderQueue = 2990 }; one.near_ = new Material(one.dome) { renderQueue = 3012 }; one.loose_ = new Material(one.dome) { renderQueue = 3013 }; one.far_.SetFloat(Turn, 1); one.near_.SetFloat(Turn, 2); one.loose_.SetFloat(Turn, 2); one.near_.SetFloat(Piece, 1); one.loose_.SetFloat(Piece, 2); }
        float r = BallWide * fit * (1 + .05f * struck); var floor = mid; mid += Vector3.up * (r * BallHigh / BallWide); look.SetVector(Age, new Vector4(up, own, apart, struck)); look.SetVector(HitAt, new Vector4(met.x, met.y, met.z, drawn?.run ?? 3)); look.SetVector(Worn, new Vector4(worn, burst ? 1 : 0, Smooth ? 1 : 0, 0)); if (Storm.On) { Neighbours(mid, r); look.SetVector(Near0, near0); look.SetVector(Near1, near1); } var place = Matrix4x4.TRS(mid, Quaternion.Euler(0, turn, 0), Vector3.one * r);
        if (!Storm.Draw(mid, r, look)) { Graphics.DrawMesh(one.plates, place, one.far_, 0, null, 0, look, false, false); Graphics.DrawMesh(one.plates, place, one.near_, 0, null, 0, look, false, false); if (!Smooth) Graphics.DrawMesh(one.plates, place, one.loose_, 0, null, 0, look, false, false); }
        // The burning edge closes the circle from the first moment on.
        float lit = Mathf.InverseLerp(0, .25f, up) * Mathf.InverseLerp(burst ? .10f : .35f, 0, apart), burn = Mathf.InverseLerp(.45f, 1, up) * (1 - apart) * (.62f + .38f * struck) * (1 - .45f * worn); var view = FollowCam.View; Vector3 right = view * Vector3.right, top = view * Vector3.up;
        Vector3 Rim(float w, float by) => mid + (right * Mathf.Cos(w) + top * Mathf.Sin(w)) * by;
        // A place on the ground circle, moved like Round in Dome.shader does it.
        var eye = Camera.main.transform.position; var ahead = view * Vector3.forward; float deep = Vector3.Dot(mid - eye, ahead);
        Vector3 Base(float w, float by, float up_) { var p = floor + new Vector3(Mathf.Cos(w) * by, up_, Mathf.Sin(w) * by); float z = Vector3.Dot(p - mid, ahead); var off = p - eye; off -= ahead * Vector3.Dot(off, ahead); p += off * (z / deep); if (p.y < .03f) p = eye + (p - eye) * ((.03f - eye.y) / (p.y - eye.y)); return p; }
        // Where the outline of the ball meets the ground, as an angle on the outline and on the ground circle.
        float cut = BallHigh / BallWide, low = cut / top.y, foot = Mathf.Sqrt(1 - cut * cut), meet = Mathf.Asin(Mathf.Min(1, low)), meets = Mathf.Acos(Mathf.Min(1, Mathf.Cos(meet) / foot));
        if (lit > .02f) { const int n = 44; for (int half = Storm.On ? 1 : 0; half < 2; half++) { for (int k = 0; k < n; k++) { float u = k / (n - 1f); P(k, half == 0 ? Rim(Mathf.Lerp(-meet, Mathf.PI + meet, u), r * .985f) : Base(Mathf.Lerp(Mathf.PI + meets, Mathf.PI * 2 - meets, u), r * foot * .985f, .03f)); } Blaze.Strip(n, (.020f + .010f * struck) * Mathf.Lerp(.6f, 1, lit), .12f, .12f, 1, own + half * 7, apart, widths: even); } }
        // Flames stand on the upper edge as we see it and lean along it towards the top, so that the circle stays a circle.
        if (flames && burn > .05f && !Storm.On)          // the closed ball of Storm burns at its outline by itself
            for (int i = 0; i < 15; i++)
            {
                float w = Mathf.Lerp(.02f, .98f, i / 14f) * Mathf.PI, lean = Mathf.Cos(w), tall = (.20f + .16f * Mathf.PerlinNoise(own + i * 1.7f, Time.time * 3.2f)) * burn, sway = Mathf.Sin(Time.time * 8 + i * 2.1f) * .05f;
                for (int k = 0; k < 6; k++) { float q = k / 5f; P(k, Rim(w + (lean * .9f * q + sway * q * q) * tall / r, r * .97f + tall * .42f * (q - .12f))); } Thrust.Tongue(6, .105f * (.6f + .4f * burn), i % 3 == 0 ? .90f : i % 3 == 1 ? .66f : .48f, own + i * 3, apart);
            }
    }

    /// <summary>What flies between the bursting plates: round flames (of the plates: tongues), straight away from the middle, and flakes.</summary>
    static void BurstPlates(Vector3 mid, float own, float fit)
    {
        if (one) one.StartCoroutine(one.Scattering(mid + Vector3.up * (BallHigh * fit), BallWide * fit, own));
        if (!Storm.On) { Flakes(mid + Vector3.up * (.6f * fit), Vector3.up * .8f, Color.red, 24, 1.3f * fit); Pyre.Burst(mid + Vector3.up * (.7f * fit), 8, .40f * fit); } for (int i = 0; i < 6; i++) { float w = i * 1.05f + own; var way = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)); Puffs(mid + (Vector3.up * .2f + way) * fit, 1, .16f * fit); }          // the new ball is fire enough: the puffs of fire sat round her body like flowers; the six of smoke stay
    }

    IEnumerator Scattering(Vector3 mid, float round, float own) { const float life = .40f; for (float t = 0; t < life; t += Time.deltaTime) { if (Storm.On) Domefire.Scraps(mid, round, t / life, own); else Thrust.Scatter(mid, round, t / life, own); yield return null; } }

    /// <summary>The breaking barrier: rings of fire run out over the ground from its foot to the reach of the rule and die there.</summary>
    IEnumerator Blast_(Vector3 at, float reach, float fit)          // fit: size of her dome, the whole effect is made smaller with it
    {
        const float life = .56f; at.y = 0; at += Crater.Shift(at); float own = Random.Range(0, 50f), size = .55f * fit;
        // The clean ring ends where the damage ends; the tongues on it lean only a little, so none reaches past it.
        for (float t = 0; t < life; t += Time.deltaTime) { if (Storm.On) Domefire.Blast(at, BallMark * .8f * fit, reach, fit, t / life, own); else Thrust.Crown(at, reach - .06f * size, size, t / life, own, 16, BallMark * .75f * fit, .2f, ring: false); yield return null; }
        for (int i = 0; i < 5; i++) { float w = i * 1.257f + own; Marks.Put(Marks.Kind.Scorch, at + new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)) * (reach * .8f), .36f * fit); }
    }

    IEnumerator Shine(Hero h, float seconds)
    {
        var g = new Guard { who = h, left = seconds }; guards.Add(g); var look = new MaterialPropertyBlock(); bool loud = h == Hero.One || h.Guarding; float fit = h.DomeFit; float born = Time.time, age = 0, up = 0, apart = 0, turn = Random.Range(0, 360f), own = Random.Range(0, 50f), side = h.Right ? 1 : -1, next = 0; Vector3 stand = h.transform.position, at = h.Drawn;
        Solid(flash, Flash, at + Vector3.up * 1.0f + FollowCam.Near * .9f, FollowCam.View, 1.5f, .20f, Color.red, .3f, whole: 1);
        while (apart < 1)
        {
            // The barrier of the rule: how much is used up, or broken by force.
            if (h && h.BarrierFull > 0 && h.Guarding && apart == 0) g.used = h.BarrierSpent;
            if (h && !g.burst && apart == 0 && h.BarrierFull > 0 && h.BarrierBroke >= born) Shatter(h);
            float dt = Time.deltaTime; age += dt; g.left -= dt; g.still |= h && h.Firm; bool wants = h && h.Alive && !g.burst && (h.Firm || !g.still && (g.left > 0 || g.struck > .3f || age < .85f)) && apart == 0; if (!wants && up >= 1) g.over = true; bool held = wants && !g.over;          // still: its hero stood firm in it, so it stays where it is and fades as soon as she is free
            if (held || up < 1) up = Mathf.MoveTowards(up, 1, dt * 3.4f);
            else if (g.burst && apart == 0) { apart = .001f; BurstPlates(at, own, fit); }
            else { if (apart == 0) Flakes(at + Vector3.up * .7f, Vector3.up * .5f, Color.red, loud ? 8 : 4, .8f); apart = Mathf.MoveTowards(apart, 1, dt * (g.burst ? 2.9f : 2.6f)); }
            g.worn = Mathf.MoveTowards(g.worn, g.used, dt * .9f); g.struck = Mathf.MoveTowards(g.struck, 0, dt * 2.6f); if (h && apart == 0 && !(g.still && !h.Firm)) stand = h.transform.position; g.at = stand; at = stand + (h && (h.transform.position - stand).sqrMagnitude < .01f ? h.Shift : Crater.Shift(stand)); turn += (10 + 90 * g.struck) * dt * side;
            g.run += dt * Storm.Pace(g.worn, g.struck, apart, g.burst); if (apart == 0) Domefire.Hold(g, at, BallMark * fit, up, g.struck, loud); g.fit = fit; g.there = up * (1 - Mathf.Clamp01(apart * 4)); drawn = g; Ball(at, turn, own, up, apart, g.struck, g.met, look, true, g.worn, g.burst, fit); drawn = null;
            if (loud && (next -= dt) < 0 && apart == 0) { next = .10f; Flakes(at + Vector3.up * .7f, Vector3.up * .5f, Color.red, 1, .7f); }
            yield return null;
        }
        guards.Remove(g);
    }

    public enum Shaft { Star, Arrow, Bolt, Flask }
    /// <summary>What a soldier shoots or throws (FoeAfar.cs), of wood, steel or glass: it does not glow. at: its middle.</summary>
    public static void Missile(Shaft what, Vector3 at, Vector3 way)
    {
        if (!one || what == Shaft.Star || way.sqrMagnitude < .01f) return; bool flask = what == Shaft.Flask; ref var mesh = ref shafts[(int)what];
        if (!mesh) mesh = flask ? Turned(14, 12, t => new Vector2(t < .7f ? .085f * Mathf.Sin(Mathf.PI * Mathf.Min(.86f, t / .7f)) : t < .97f ? .036f : 0, .28f * t - .11f)) : Turned(6, 16, t => { float thick = what == Shaft.Bolt ? .022f : .014f; return new Vector2(t < .22f ? thick * (t < .02f ? 0 : 2.6f) : t < .82f ? thick : thick * 2.8f * (1 - t) / .18f, (t - .5f) * (what == Shaft.Bolt ? .52f : .80f)); });
        one.look ??= new MaterialPropertyBlock(); var look = one.look; look.SetColor(Edge, flask ? new Color(.42f, .20f, .10f) : new Color(.22f, .17f, .16f)); look.SetColor(Core, flask ? new Color(.77f, .44f, .23f) : new Color(.72f, .70f, .68f)); look.SetVector(Age, new Vector4(0, 0, Facet, 0));
        Graphics.DrawMesh(mesh, Matrix4x4.TRS(at, Quaternion.FromToRotation(Vector3.up, way) * (flask ? Quaternion.Euler(0, 0, Time.time * 620) : Quaternion.identity), Vector3.one), one.cel, 0, null, 0, look, false, false);
    }
    static readonly Mesh[] shafts = new Mesh[4]; static Mesh cord;
    /// <summary>A pale string from here to there (BowString.cs).</summary>
    public static void Cord(Vector3 from, Vector3 to, float thick)
    {
        var way = to - from; if (!one || way.sqrMagnitude < 1e-5f) return; if (!cord) cord = Turned(5, 2, t => new Vector2(1, t - .5f));
        one.look ??= new MaterialPropertyBlock(); var look = one.look; look.SetColor(Edge, new Color(.62f, .55f, .45f)); look.SetColor(Core, new Color(.95f, .92f, .84f)); look.SetVector(Age, new Vector4(0, 0, Facet, 0));
        Graphics.DrawMesh(cord, Matrix4x4.TRS((from + to) * .5f, Quaternion.FromToRotation(Vector3.up, way), new Vector3(thick, way.magnitude, thick)), one.cel, 0, null, 0, look, false, false);
    }

    /// <summary>Draws a thrown shot for one picture: a turning star with a tail. way: -1 or 1.</summary>
    public static void Dart(Vector3 at, Vector3 way, Color tone)
    {
        if (!one) return;
        for (int i = 0; i < 2; i++) { var up = Vector3.Cross(way, FollowCam.Near).normalized; for (int k = 0; k < 12; k++) { float s = k / 11f; P(k, at + way * .16f - way * (s * 1.25f) + up * ((i * 2 - 1) * .16f * Mathf.Sin(s * 5 - Time.time * 22) * s)); } Blaze.Strip(12, .15f, 0, 1, 1, i * 9, 0, Cold(tone)); }
        one.look ??= new MaterialPropertyBlock(); var look = one.look; var core = Warm(tone); look.SetColor(Edge, tone); look.SetColor(Core, core); look.SetVector(Age, new Vector4(0, 0, Facet, 0));
        Graphics.DrawMesh(one.star, Matrix4x4.TRS(at + FollowCam.Near * .2f, FollowCam.View * Quaternion.Euler(0, 0, -Time.time * 1100), Vector3.one * .17f), one.cel, 0, null, 0, look, false, false);
    }

    /// <summary>Stars over the head of a stunned fighter: one ring for each, however often it is stunned. A new stun only keeps the running ring.</summary>
    public static void Stars(Fighter f) { if (one && !one.circled.Contains(f)) one.StartCoroutine(one.Circle(f)); }
    readonly System.Collections.Generic.List<Fighter> circled = new();          // one entry for every ring that is drawn
    /// <summary>For the checks: how many stars circle over this head.</summary>
    public static int StarsOver(Fighter f) { int n = 0; if (one) foreach (var x in one.circled) if (x == f) n += 3; return n; }
    /// <summary>For the checks: the stars are not drawn, so that two pictures of the same moment are alike.</summary>
    public static bool Unstarred;
    /// <summary>More than six are stunned close together: then two stars each are enough.</summary>
    static bool Crowd(Fighter f) { int n = 0; foreach (var x in one.circled) if (x && (x.transform.position - f.transform.position).sqrMagnitude < 16) n++; return n > 6; }

    IEnumerator Circle(Fighter f)
    {
        if (!dizzy) { var shader = Resources.Load<Shader>("Stun"); if (!shader || !shader.isSupported) { Debug.LogWarning("Stun.shader is missing"); yield break; } dizzy = new Material(shader); ring = Ring_(); }
        circled.Add(f); float turn = 0, size = 0, laid = 0, third = Crowd(f) ? 0 : 1; var own = new MaterialPropertyBlock(); var skull = f.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
        while (f && (f.Dizzy || size > 0))
        {
            turn += Time.deltaTime * 5; size = Mathf.MoveTowards(size, f.Dizzy ? .094f : 0, Time.deltaTime * .6f); third = Mathf.MoveTowards(third, Crowd(f) ? 0 : 1, Time.deltaTime * 3);
            laid = Mathf.MoveTowards(laid, f.Downed ? 1 : 0, Time.deltaTime * 5); var head = skull.position + Vector3.up * Mathf.Lerp(.42f, .30f, laid); own.SetVector(Head_, new Vector4(head.x, head.y, Mathf.Lerp(f.Drawn.z, head.z, laid), size)); own.SetFloat(Turn_, turn); own.SetFloat(Third_, third);          // on the floor they stand over the head itself
            if (!Unstarred) Graphics.DrawMesh(ring, Matrix4x4.identity, dizzy, 0, null, 0, own, false, false);
            yield return null;
        }
        circled.Remove(f);
    }

    static Material dizzy; static Mesh ring; static readonly int Head_ = Shader.PropertyToID("_Head"), Turn_ = Shader.PropertyToID("_Turn"), Third_ = Shader.PropertyToID("_Third");
    /// <summary>Three flat stars with five points, placed on their ring by Stun.shader.</summary>
    static Mesh Ring_()
    {
        var v = new Vector3[33]; var uv = new Vector2[33]; var tri = new int[90];
        for (int k = 0; k < 3; k++)
        {
            float place = k * Mathf.PI * 2 / 3; int m = k * 11; uv[m] = new Vector2(place, 0);
            for (int i = 0; i < 10; i++) { float a = Mathf.PI / 2 + i * Mathf.PI / 5, r = i % 2 == 0 ? 1 : .52f; v[m + 1 + i] = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r); uv[m + 1 + i] = new Vector2(place, 1); int t = (k * 10 + i) * 3; tri[t] = m; tri[t + 1] = m + 1 + (i + 1) % 10; tri[t + 2] = m + 1 + i; }
        }
        return new Mesh { name = "Stun", vertices = v, uv = uv, triangles = tri, bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f) };
    }

    /// <summary>A blow that is stopped: a bow of light slides along (Hits.Guard), sparks fly; on a barrier rings of light run over it as well.</summary>
    public static void Block(Vector3 at, Vector3 away, bool perfect, Hero who = null, bool steel = false)
    {
        if (!one) return;
        one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));
        one.sparks.Emit(new ParticleSystem.EmitParams { startColor = perfect ? new Color(1, .8f, .4f) : new Color(.7f, .9f, 1) }, perfect ? 18 : 7);
        var g = who ? one.guards.FindLast(x => x.who == who) : null; bool cold = g == null;
        if (g != null)
        {
            var mid = who.Drawn + Vector3.up * .3f; var out_ = (at - mid).normalized; if (out_.y < .1f) out_.y = .35f; out_.Normalize(); at = mid + Vector3.Scale(out_, new Vector3(1.10f, 1.2f, 1.10f) * who.DomeFit); g.struck = 1; g.met = at;
            Ring(at, .12f, .75f, .30f, .045f, out_); Ring(at - out_ * .25f, .3f, 1.05f, .42f, .035f, out_, -out_ * .5f);
        }
        Hits.Guard(at, -away, cold, !who && !steel); if (cold && who || steel) return; at += FollowCam.Near * .3f; Loose(at, cold ? away : -away, perfect ? 5 : 3, perfect ? .46f : .34f, cold);          // no cold flames for a hero: that colour belongs to the enemies
    }

    /// <summary>The game stands still behind a menu.</summary>
    public static bool Paused; /// <summary>1 or 2: how fast the player wants to watch.</summary>
    public static float Speed = 1; static float slowTo = 1, slowLeft;

    /// <summary>Slows the whole game for a moment (real seconds).</summary>
    public static void Slow(float scale, float seconds) { if (seconds < slowLeft && scale >= slowTo) return; slowTo = scale; slowLeft = seconds; Pace(); }
    static void Pace() => Time.timeScale = Paused ? 0 : (slowLeft > 0 ? slowTo : 1) * Speed;

    static readonly int Impact = Shader.PropertyToID("_Impact"), Age = Shader.PropertyToID("_Burst"), Edge = Shader.PropertyToID("_Edge"), Core = Shader.PropertyToID("_Core"), Copy = Shader.PropertyToID("_Copy");
    float lastFrame = -9;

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
        Given(); if (roll) Destroy(roll);
        Time.timeScale = 1; Shader.SetGlobalFloat(Impact, 0); Shader.SetGlobalFloat(Dim, 0); Shader.SetGlobalVector(Flare, Vector4.zero);
    }
}
