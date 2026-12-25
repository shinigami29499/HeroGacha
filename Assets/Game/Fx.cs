using System.Collections;
using UnityEngine;

/// <summary>Hit sparks, limb trails, warning flash and slow motion. Everything is made in code.</summary>
public class Fx : MonoBehaviour
{
    static Fx one;
    public Material glow, ink;

    ParticleSystem sparks;
    TrailRenderer trail;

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

        // Embers and ash that rise, so the air is never empty.
        var dust = new GameObject("Dust").AddComponent<ParticleSystem>();
        dust.Stop();
        var d = dust.main; d.startLifetime = 7; d.startSpeed = .12f; d.gravityModifier = -.006f; d.startSize = new ParticleSystem.MinMaxCurve(.012f, .035f); d.prewarm = true; d.maxParticles = 160;
        d.startColor = new Color(1, .16f, .1f, .8f); d.simulationSpace = ParticleSystemSimulationSpace.World;
        var rate = dust.emission; rate.rateOverTime = 20;
        var box = dust.shape; box.shapeType = ParticleSystemShapeType.Box; box.scale = new Vector3(30, 3.4f, 6); box.position = new Vector3(0, 1.7f, 1.5f);
        dust.GetComponent<ParticleSystemRenderer>().sharedMaterial = glow;
        dust.Play();

        trail = new GameObject("Trail").AddComponent<TrailRenderer>();
        trail.time = .13f; trail.minVertexDistance = .02f; trail.sharedMaterial = glow; trail.emitting = false;
        trail.widthCurve = new AnimationCurve(new Keyframe(0, .06f), new Keyframe(1, 0));
        trail.startColor = new Color(1, .3f, .26f, .9f); trail.endColor = new Color(.7f, 0, .06f, 0);
    }

    public static void Hit(Vector3 at, Vector3 away, bool heavy)
    {
        if (!one) return;
        one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));
        var p = new ParticleSystem.EmitParams { startColor = heavy ? new Color(1, .22f, .16f) : new Color(1, .8f, .76f) };
        one.sparks.Emit(p, heavy ? 44 : 18);
        one.StartCoroutine(one.Flash(at, heavy ? 1.7f : .8f));
        one.StartCoroutine(one.Burst(at, heavy ? 2.5f : 1.15f));
        if (heavy) one.StartCoroutine(one.Frame());
    }

    public static void Warn(Vector3 at) { if (one) one.StartCoroutine(one.Flash(at, .5f)); }

    /// <summary>Paints the path of the hand or foot that is about to hit.</summary>
    public static void Trail(Transform bone)
    {
        if (one && bone) one.StartCoroutine(one.Follow(bone));
    }

    /// <summary>Slows the whole game for a moment (real seconds).</summary>
    public static void Slow(float scale, float seconds) { if (one) one.StartCoroutine(one.Slowly(scale, seconds)); }

    IEnumerator Slowly(float scale, float seconds)
    {
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = 1;
    }

    IEnumerator Follow(Transform bone)
    {
        trail.transform.position = bone.position;
        trail.Clear();
        // Only the quick part in front of the body is painted: a hand at the hip would leave a blob.
        var body = bone.root;
        for (float t = 0; t < .32f && bone; t += Time.deltaTime)
        {
            trail.emitting = Time.deltaTime > 0 && (bone.position - trail.transform.position).magnitude / Time.deltaTime > 3 && Vector3.Dot(bone.position - body.position, body.forward) > .28f;
            trail.transform.position = bone.position;
            yield return null;
        }
        trail.emitting = false;
    }

    static readonly int Impact = Shader.PropertyToID("_Impact"), Age = Shader.PropertyToID("_Burst");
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
