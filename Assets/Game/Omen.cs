using UnityEngine;
using UnityEngine.UI;

/// <summary>The light of a draw: Wait, Gather with the rank, Open, Clear. A square on a page, to be laid under the card; it does not depend on the time of the fight. The whole look and movement are in Omen.shader, here only the clocks are kept. How long each part takes stands below, so that the card and the sounds can go by it.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Omen : Graphic
{
    /// <summary>Seconds. It gathers for GatherTime; a great one (rank 3) then holds its breath for Breath. When it opens, the card should begin to be seen after CardAfter and be there after CardThere; after OpenTime only the glow round the card is left. It goes within GoneTime. The shader knows GatherTime, OpenTime and GoneTime as figures too: change both.</summary>
    public const float GatherTime = 1.2f, Breath = .5f, OpenTime = .9f, CardAfter = .28f, CardThere = .60f, GoneTime = .25f;
    /// <summary>From Gather to the moment at which it should be opened.</summary>
    public static float Before(int rank) => GatherTime + (rank >= 3 ? Breath : 0);

    /// <summary>The size of the card that will stand in the light, in the measure of the page. For ten at once: the size of all rows together.</summary>
    public Vector2 card = new(400, 560);
    /// <summary>It has gathered, and has held its breath: Open may come. It waits for that as long as it has to.</summary>
    public bool Ready => since.y >= Before(rank);
    /// <summary>How much of the card is to be seen now, 0 to 1.</summary>
    public float Card => since.z < 0 ? 0 : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(CardAfter, CardThere, since.z));
    public bool Gone => since.x < 0 || since.w >= GoneTime;

    static readonly (Color low, Color top)[] tones = { (new(.42f, .57f, .84f), new(.84f, .92f, 1)), (new(.50f, .32f, .82f), new(.88f, .78f, 1)), (new(.93f, .64f, .20f), new(1, .92f, .62f)) };          // common pale blue, rare violet, great gold
    static readonly Vector4 Never = new(-1, -1, -1, -1); static readonly int Clock = Shader.PropertyToID("_Clock"), Kind = Shader.PropertyToID("_Kind"), Wide = Shader.PropertyToID("_Wide"), Low = Shader.PropertyToID("_Low"), Top = Shader.PropertyToID("_Top");
    Vector4 since = Never; int rank = 1; Material look;

    /// <summary>A small light floats in the middle and tells nothing yet.</summary>
    public void Wait() { since = Never; since.x = 0; rank = 1; Tell(); }
    /// <summary>It gathers in the colour of the rank: 1 common, 2 rare, 3 great; as many rings close round it.</summary>
    public void Gather(int rank) { if (Gone) Wait(); this.rank = Mathf.Clamp(rank, 1, 3); since.y = 0; since.z = since.w = -1; Tell(); }
    public void Open() { if (Gone) Wait(); if (since.y < 0) since.y = Before(rank); since.z = 0; Tell(); }
    /// <summary>It goes, whatever it does just now. At once: for the word "Skip".</summary>
    public void Clear(bool atOnce = false) { if (atOnce) since = Never; else if (!Gone && since.w < 0) since.w = 0; Tell(); }

    public override Material defaultMaterial { get { if (look) return look; var shader = Resources.Load<Shader>("Omen"); if (!shader || !shader.isSupported) return base.defaultMaterial; return look = new Material(shader) { name = "Omen", hideFlags = HideFlags.DontSave }; } }
    protected override void Awake() { base.Awake(); raycastTarget = false; }
    protected override void OnEnable() { base.OnEnable(); Tell(); }
    protected override void OnDestroy() { if (look) Destroy(look); base.OnDestroy(); }

    void Update()
    {
        if (since.x < 0) return; float dt = Time.captureFramerate > 0 ? 1f / Time.captureFramerate : Mathf.Min(Time.unscaledDeltaTime, 1 / 30f);
        for (int i = 0; i < 4; i++) if (since[i] >= 0) since[i] += dt; if (since.w >= GoneTime) since = Never; Tell();
    }
    /// <summary>Only figures of the material change from picture to picture, so the page is not built again.</summary>
    void Tell()
    {
        bool seen = since.x >= 0; if (canvasRenderer.cull == seen) canvasRenderer.cull = !seen; if (!seen) return;
        var m = defaultMaterial; if (m != look) return; var size = rectTransform.rect.size / 2; float one = Mathf.Max(1, Mathf.Min(size.x, size.y)); var (low, top) = tones[rank - 1];
        m.SetVector(Clock, since); m.SetVector(Kind, new Vector4(rank, rank >= 3 ? Breath : 0, card.x / 2 / one, card.y / 2 / one)); m.SetVector(Wide, size / one); m.SetColor(Low, low); m.SetColor(Top, top);
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var r = rectTransform.rect; float one = Mathf.Max(1, Mathf.Min(r.width, r.height) / 2); if (!defaultMaterial || !look) return;
        for (int i = 0; i < 4; i++) { var at = new Vector2(i % 2 * 2 - 1, i / 2 * 2 - 1); vh.AddVert(r.center + at * r.size / 2, color, at * r.size / 2 / one); } vh.AddTriangle(0, 2, 1); vh.AddTriangle(1, 2, 3);
    }
}
