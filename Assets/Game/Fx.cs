using System.Collections;
using UnityEngine;

/// <summary>Hit sparks, smears, afterimages, warning flash and slow motion. Everything is made in code.</summary>
public class Fx : MonoBehaviour
{
    static Fx one;
    public Material glow, ink, smear, soft, puff, guard;

    ParticleSystem sparks, dust, lines;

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

        lines = new GameObject("Speed lines").AddComponent<ParticleSystem>();
        lines.Stop();
        var l = lines.main; l.simulationSpace = ParticleSystemSimulationSpace.World; l.maxParticles = 80; l.loop = true;
        var no = lines.emission; no.enabled = false;
        var thin = lines.sizeOverLifetime; thin.enabled = true; thin.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
        var long_ = lines.GetComponent<ParticleSystemRenderer>();
        long_.renderMode = ParticleSystemRenderMode.Stretch; long_.velocityScale = .22f; long_.lengthScale = 1; long_.sharedMaterial = glow;
        lines.Play();

        dust = new GameObject("Dust").AddComponent<ParticleSystem>();
        dust.Stop();
        var m = dust.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 120; m.loop = true;
        var none = dust.emission; none.enabled = false;
        var drag = dust.limitVelocityOverLifetime; drag.enabled = true; drag.limit = .3f; drag.dampen = .12f;
        var grow = dust.sizeOverLifetime; grow.enabled = true; grow.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .5f, 1, 1.3f));
        var fade = dust.colorOverLifetime; fade.enabled = true;
        var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.8f, .4f), new GradientAlphaKey(0, 1) }); fade.color = g;
        dust.GetComponent<ParticleSystemRenderer>().sharedMaterial = puff;
        dust.Play();
        plane = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(-.5f, .5f), new Vector3(.5f, .5f), new Vector3(.5f, -.5f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f) };
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += DrawTrail;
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

    // --- Shades are collected, drawn into a picture of their own and laid behind all figures, so the fighters stay the sharpest thing.
    readonly System.Collections.Generic.List<(Mesh mesh, int part, Matrix4x4 at, Material skin, Color tone, Vector4 copy)> shown = new();
    RenderTexture trail; Mesh plane;
    static readonly int Shades = Shader.PropertyToID("_Shades");

    void Update() => shown.Clear();                   // the traces run right after this and fill it again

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
                position = FollowCam.Side(at + new Vector3(Random.Range(-.3f, .3f), Random.Range(.1f, 1.45f), 0), at.z),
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
        for (int i = 0; i < count; i++)
        {
            float a = Random.Range(0, 1f);
            one.dust.Emit(new ParticleSystem.EmitParams
            {
                position = FollowCam.Side(at + new Vector3(Random.Range(-.25f, .25f), Random.Range(.02f, .1f), 0), at.z),
                velocity = way * (.3f + a) + new Vector3(Random.Range(-.7f, .7f), Random.Range(.3f, 1.1f), 0),
                startSize = Random.Range(.14f, .34f), startLifetime = Random.Range(.22f, .45f), startColor = new Color(Random.value, 1, 1, 1),
            }, 1);
        }
    }

    static readonly Color Cold = new(.35f, .75f, 1.25f, 1), Gold = new(1.35f, .85f, .3f, 1);
    float struck; bool shining, gold;                 // struck: 1..0 flash of the shield after a stopped blow

    /// <summary>A painted shield in front of her as long as the guard is up.</summary>
    public static void Shield(Hero h) { if (one && !one.shining) one.StartCoroutine(one.Shine(h)); }

    IEnumerator Shine(Hero h)
    {
        shining = true; struck = 0; gold = false;
        var q = Quad(guard); var block = new MaterialPropertyBlock();
        float up = 0, shape = Random.Range(0, 50f);
        do
        {
            // It stays until the flash of the last blow is over, also when she already strikes back.
            up = Mathf.MoveTowards(up, h && (h.Guarding || struck > .3f) ? 1 : 0, Time.deltaTime * 11);
            struck = Mathf.MoveTowards(struck, 0, Time.deltaTime * 3.2f);
            if (h)
            {
                float side = Mathf.Sign(h.transform.forward.x), size = 1.75f * (1 + struck * .16f);
                q.transform.SetPositionAndRotation(FollowCam.Side(h.transform.position + new Vector3(-side * .12f, .72f, 0), h.transform.position.z), Camera.main.transform.rotation);
                q.transform.localScale = new Vector3(size * side, size, 1);
            }
            var c = gold ? Gold : Cold; c.a = up;
            block.SetVector(Age, new Vector4(up, shape, struck, 0)); block.SetColor(Edge, c); q.SetPropertyBlock(block);
            yield return null;
        }
        while (up > 0);
        Destroy(q.gameObject); shining = false;
    }

    /// <summary>Stars over the head of a stunned fighter.</summary>
    public static void Stars(Fighter f) { if (one) one.StartCoroutine(one.Circle(f)); }

    IEnumerator Circle(Fighter f)
    {
        var q = Quad(guard); var block = new MaterialPropertyBlock();
        float turn = 0, size = 0;
        while (f && (f.Dizzy || size > 0))
        {
            turn += Time.deltaTime * 6; size = Mathf.MoveTowards(size, f.Dizzy ? .8f : 0, Time.deltaTime * 5);
            var head = f.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head).position + Vector3.up * .3f;
            q.transform.SetPositionAndRotation(FollowCam.Side(head, f.transform.position.z), Camera.main.transform.rotation);
            q.transform.localScale = Vector3.one * size;
            block.SetVector(Age, new Vector4(turn, 0, 0, 2)); block.SetColor(Edge, Gold); q.SetPropertyBlock(block);
            yield return null;
        }
        Destroy(q.gameObject);
    }

    /// <summary>A torn ring that runs outwards.</summary>
    IEnumerator Ring(Vector3 at, float size, Color tone, float life)
    {
        var q = Quad(guard); var block = new MaterialPropertyBlock(); block.SetColor(Edge, tone);
        float shape = Random.Range(0, 50f);
        q.transform.localScale = Vector3.one * size;
        for (float t = 0; t < life; t += Time.deltaTime)
        {
            q.transform.SetPositionAndRotation(at, Camera.main.transform.rotation);
            block.SetVector(Age, new Vector4(t / life, shape, 0, 1)); q.SetPropertyBlock(block);
            yield return null;
        }
        Destroy(q.gameObject);
    }

    static Renderer Quad(Material skin)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(q.GetComponent<Collider>());
        var r = q.GetComponent<Renderer>(); r.sharedMaterial = skin; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return r;
    }

    /// <summary>A blow that is stopped: the shield flashes, a ring runs out, sparks fly. Blue for a late block, gold for a perfect one.</summary>
    public static void Block(Vector3 at, float row, Vector3 away, bool perfect)
    {
        if (!one) return;
        at = FollowCam.Side(at, row);
        one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));
        one.sparks.Emit(new ParticleSystem.EmitParams { startColor = perfect ? new Color(1, .8f, .4f) : new Color(.7f, .9f, 1) }, perfect ? 34 : 14);
        one.struck = 1; one.gold = perfect;
        one.StartCoroutine(one.Ring(at, perfect ? 2 : 1.2f, perfect ? Gold : Cold, perfect ? .28f : .2f));
        one.StartCoroutine(one.Flash(at, perfect ? 1.2f : .7f));
    }

    /// <summary>Slows the whole game for a moment (real seconds).</summary>
    public static void Slow(float scale, float seconds) { if (one) one.StartCoroutine(one.Slowly(scale, seconds)); }

    IEnumerator Slowly(float scale, float seconds)
    {
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = 1;
    }

    static readonly int Impact = Shader.PropertyToID("_Impact"), Age = Shader.PropertyToID("_Burst"), Edge = Shader.PropertyToID("_Edge"), Copy = Shader.PropertyToID("_Copy");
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

    void OnDestroy()
    {
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= DrawTrail;
        if (trail) trail.Release();
        Time.timeScale = 1; Shader.SetGlobalFloat(Impact, 0); }
}
