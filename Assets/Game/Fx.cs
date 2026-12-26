using System.Collections;
using UnityEngine;

/// <summary>Hit sparks, smears, afterimages, warning flash and slow motion. Everything is made in code.</summary>
public class Fx : MonoBehaviour
{
    static Fx one;
    public Material glow, flip, rock, smear, soft, puff, guard;

    ParticleSystem sparks, dust, lines, embers, rocks;
    public Texture strikes, phoenix;                  // painted sheets: crescent, eruption, ring (6 x 3); phoenix (4 x 4)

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
        rocks.Play(); sheet = Grid(8);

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

    const int Crescent = 0, Eruption = 6, Halo = 12;  // first picture of each row in the sheet

    /// <summary>A blow lands. weight: 0 light, 1 heavy .. 4 finisher. The ring stands across the blow, so it is seen half from its side.</summary>
    public static void Hit(Vector3 at, float row, Vector3 away, int weight, Color tone)
    {
        if (!one) return;
        var near = Camera.main.transform.forward * -.3f; var foot = FollowCam.Side(new Vector3(at.x, 0, 0) + away * .15f, row);
        at = FollowCam.Side(at, row) + near;
        bool heavy = weight > 0; float size = heavy ? 2.3f + .25f * weight : 1.45f, side = Mathf.Sign(away.x);
        one.sparks.transform.SetPositionAndRotation(at, Quaternion.LookRotation(away));
        one.sparks.Emit(new ParticleSystem.EmitParams { startColor = Warm(tone) }, heavy ? 14 + 4 * weight : 6);
        Flakes(at, away, tone, heavy ? 12 + 6 * weight : 5, size * .16f);
        Play(at, size, new Vector3(0, 38 * side, 0), Halo, 5, heavy ? .34f : .22f, tone, side);
        one.StartCoroutine(one.Light(at, tone, heavy ? .9f + .25f * weight : .4f, size, heavy ? .5f : .25f, heavy ? .3f + .06f * weight : 0));
        if (!heavy) return;
        Play(at - near * 2.5f, size * 1.3f, new Vector3(0, 38 * side, 25), Halo + 1, 4, .4f, tone, side, .05f, .55f);        // its echo behind the bodies gives depth
        Play(foot, size * 1.5f, new Vector3(66, 0, 0), Halo + 1, 4, .42f, tone, side, .03f, .7f);                            // and one runs over the floor
        Erupt(foot, tone, .8f + .12f * weight);
        if (weight > 3) one.StartCoroutine(one.Frame());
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

    /// <summary>The floor breaks open: fire behind the body, a smaller flame in front of its feet, splinters fly. foot: spot on the floor as it is seen.</summary>
    public static void Erupt(Vector3 foot, Color tone, float size)
    {
        if (!one) return;
        var back = Camera.main.transform.forward; var up = Camera.main.transform.up;
        Play(foot + up * (.78f * size) + back * .35f, 2.1f * size, Vector3.zero, Eruption, 6, .55f, tone, 1);
        Play(foot + up * (.36f * size - .1f) - back * .4f, 1.15f * size, Vector3.zero, Eruption + 1, 5, .42f, tone, -1, .04f);
        for (int i = 0; i < 5 + 5 * size; i++)
            one.rocks.Emit(new ParticleSystem.EmitParams
            {
                position = foot + new Vector3(Random.Range(-.35f, .35f), .05f, Random.Range(-.2f, .2f)) * size, velocity = new Vector3(Random.Range(-2.2f, 2.2f), Random.Range(2.2f, 5.2f), Random.Range(-1.6f, .8f)) * Mathf.Sqrt(size),
                startSize = Random.Range(.05f, .15f) * size, startLifetime = Random.Range(.55f, .9f), startColor = Warm(tone), rotation3D = Random.insideUnitSphere * 360, angularVelocity3D = Random.insideUnitSphere * 700,
            }, 1);
        Flakes(foot, Vector3.up * .8f, tone, 8, .3f);
    }

    /// <summary>A kick draws a crescent of fire around her: its upper end lies behind the body, its lower end in front.</summary>
    public static void Sweep(Fighter f, Transform foot, int weight, Color tone)
    {
        if (!one) return;
        float side = Mathf.Sign(f.transform.forward.x), size = 1.75f + .2f * weight, high = Mathf.Clamp(foot.position.y - f.transform.position.y, .5f, 1.1f);
        Play(FollowCam.Side(f.transform.position + new Vector3(side * .35f, high, 0), f.transform.position.z), size, new Vector3(-42, -18 * side, 0), Crescent + 1, 5, .34f, tone, side, 0, 1, f.transform);
        Play(FollowCam.Side(f.transform.position + new Vector3(side * .28f, high, 0), f.transform.position.z) + Camera.main.transform.forward * .3f, size * 1.16f, new Vector3(-42, -18 * side, 8 * side), Crescent + 1, 5, .4f, tone, side, .04f, .45f, f.transform);
    }

    /// <summary>One thrown crescent. way: how far it flies.</summary>
    public static void Wave(Vector3 from, float row, float way, float seconds, Color tone)
    {
        if (!one) return;
        float side = Mathf.Sign(way); var at = FollowCam.Side(from, row) - Camera.main.transform.forward * .3f;
        for (int i = 0; i < 3; i++) Play(at, 2 - .22f * i, new Vector3(-30, -24 * side, 0), Crescent + 1, 5, seconds * 1.25f, tone, side, .035f * i, 1 - .3f * i, null, Vector3.right * way);
    }

    /// <summary>The phoenix rises behind her and dives into the enemy. It ends where the blow lands.</summary>
    public static void Phoenix(Vector3 from, float row, float way, float seconds, Color tone)
    {
        if (!one) return;
        var at = FollowCam.Side(from + Vector3.up * 1.15f, row); float side = Mathf.Sign(way);
        one.StartCoroutine(one.Run(at + Camera.main.transform.forward * .7f, 3.4f, new Vector3(0, 14 * side, 0), 0, 8, seconds, tone, side, 0, 1, null, Vector3.right * way, true));
        one.StartCoroutine(one.Light(at, tone, .8f, 2.6f, seconds * 1.3f, .5f));
    }

    public static void PhoenixHit(Vector3 at, float row, float side, Color tone)
    {
        if (!one) return;
        at = FollowCam.Side(at, row);
        one.StartCoroutine(one.Run(at + Camera.main.transform.forward * .55f, 4.8f, Vector3.zero, 8, 7, .8f, tone, side, 0, 1, null, default, true));
        one.StartCoroutine(one.Run(at + Camera.main.transform.forward * .9f, 6.2f, new Vector3(0, 0, 9 * side), 9, 5, .75f, tone, side, .06f, .5f, null, default, true));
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

    public static void Warn(Vector3 at) { if (one) Play(FollowCam.Side(at, at.z), 1, default, Halo, 1, .22f, Color.red, 1); }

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
        Play(at, perfect ? 1.9f : 1.1f, default, Halo, 1, .16f, perfect ? Color.red : Color.cyan, 1);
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

    /// <summary>The finisher: for a blink the whole picture is only black, white and red. At most about once a second, so it never flickers.</summary>
    IEnumerator Frame()
    {
        if (Time.unscaledTime - lastFrame < .9f) yield break;
        lastFrame = Time.unscaledTime;
        Shader.SetGlobalFloat(Impact, 1);
        for (int i = 0; i < 2; i++) yield return null;
        Shader.SetGlobalFloat(Impact, 0);
    }

    static void Play(Vector3 at, float size, Vector3 lean, int first, int count, float life, Color tone, float side, float wait = 0, float bright = 1, Transform with = null, Vector3 way = default) =>
        one.StartCoroutine(one.Run(at, size, lean, first, count, life, tone, side, wait, bright, with, way, false));

    /// <summary>Plays pictures of a sheet. lean: degrees out of the picture plane; side: -1 mirrors it; with: goes along with this body; way: flies this far.</summary>
    IEnumerator Run(Vector3 at, float size, Vector3 lean, int first, int count, float life, Color tone, float side, float wait, float bright, Transform with, Vector3 way, bool bird)
    {
        var from = with ? with.position : default;
        while ((wait -= Time.unscaledDeltaTime) > 0) yield return null;
        var q = Quad(flip); q.GetComponent<MeshFilter>().sharedMesh = sheet; var block = new MaterialPropertyBlock();
        int cols = bird ? 4 : 6, rows = bird ? 4 : 3; float wide = bird ? 336f / 189 : 224f / 252;
        block.SetTexture(Sheet, bird ? phoenix : strikes);
        for (float t = 0; t < life; t += Time.unscaledDeltaTime)
        {
            float a = t / life; int n = first + Mathf.Min(count - 1, (int)(a * count));
            block.SetVector(Cell, new Vector4(n % cols / (float)cols, 1 - (n / cols + 1f) / rows, 1f / cols, 1f / rows));
            block.SetVector(Kind, new Vector4(bird ? .5f : .3f, tone.r > tone.g ? 0 : 1, bright * 1.15f, Mathf.Clamp01((1 - a) * (bird ? 12 : 6)) * Mathf.Lerp(.75f, 1, bright)));
            q.SetPropertyBlock(block);
            var go = with ? with.position - from : way * Mathf.Clamp01(bird ? (a - .45f) / .55f : a);
            q.transform.SetPositionAndRotation(at + go, Camera.main.transform.rotation * Quaternion.Euler(lean));
            float big = size * (1 + .1f * a);
            q.transform.localScale = new Vector3(big * wide * side, big, 1);
            yield return null;
        }
        Destroy(q.gameObject);
    }

    static readonly int Sheet = Shader.PropertyToID("_Sheet"), Cell = Shader.PropertyToID("_Cell"), Kind = Shader.PropertyToID("_Kind");
    Mesh sheet;                                       // a grid, so the picture can bend

    static Mesh Grid(int n)
    {
        var v = new Vector3[(n + 1) * (n + 1)]; var uv = new Vector2[v.Length]; var tri = new int[n * n * 6];
        for (int y = 0, k = 0; y <= n; y++)
            for (int x = 0; x <= n; x++)
            {
                int i = y * (n + 1) + x; uv[i] = new Vector2(x, y) / n; v[i] = uv[i] - Vector2.one * .5f;
                if (x == n || y == n) continue;
                tri[k++] = i; tri[k++] = i + n + 1; tri[k++] = i + 1; tri[k++] = i + 1; tri[k++] = i + n + 1; tri[k++] = i + n + 2;
            }
        return new Mesh { vertices = v, uv = uv, triangles = tri };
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
