using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>What makes the pages feel alive (owner, 29 December 2026: "Make the ui more alive. Onlick, bg motion stuff..."). Shared by all pages, so a new one has it without doing anything for it:
/// what is tapped gives way, springs back and lights up (Tap); the parts of a page arrive one after the other (Arrive); numbers count to where they are (Climb); specks drift over the ground (Motes), a painted view and a standing hero move a little (Alive).
/// Nothing here ever delays a tap: a button takes the finger from the first picture on. Motion behind a page does not raise the frame rate (HudRest.cs), and whoever has switched off the shaking of the picture sees it lie still.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- parts that come to their place

    const float SlideTime = .32f, Rise = 34, Wave = .15f;          // seconds one part needs; how far below its place it begins; seconds between the first part of a page and the last
    /// <summary>A part on its way. now: how far it is from its place. Only the difference is added, so something else may move the same part meanwhile (Tap).</summary>
    class Mover { public RectTransform at; public Vector2 off, now; public float since; }
    readonly List<Mover> comings = new();
    /// <summary>This part comes to its place from so far to the right (below 0: from the left).</summary>
    void Slide(RectTransform r, float off) => Come(r, new Vector2(off, 0), 0);
    void Come(RectTransform r, Vector2 off, float wait) { if (comings.Exists(c => c.at == r)) return; r.anchoredPosition += off; comings.Add(new Mover { at = r, off = off, now = off, since = -wait }); }
    void Slides()
    {
        for (int i = comings.Count - 1; i >= 0; i--)
        {
            var c = comings[i]; if (!c.at) { comings.RemoveAt(i); continue; } c.since += Tick; float left = 1 - Mathf.Clamp01(c.since / SlideTime); var want = c.off * (left * left * left); c.at.anchoredPosition += want - c.now; c.now = want; if (left <= 0) comings.RemoveAt(i);
        }
    }

    /// <summary>The page has just been opened: its parts rise to their places like a wave from the upper left to the lower right. What lies close together moves together. Parts with a way of their own keep it.</summary>
    void Arrive(RectTransform page)
    {
        foreach (Transform t in page)
        {
            if (t is not RectTransform r || r.anchorMin != r.anchorMax || !r.gameObject.activeSelf) continue; var size = r.sizeDelta;
            if (size.x >= 1900 && size.y >= 1000) { if (r.localScale.x <= 1.001f && !r.GetComponent<Graphic>()) Arrive(r); continue; }          // a board: its parts, not the board; a drawing in its own measure (Painted) stays
            var at = (Vector2)page.InverseTransformPoint(r.TransformPoint(r.rect.center)); var all = page.rect; float x = Mathf.InverseLerp(all.xMin, all.xMax, at.x), y = Mathf.InverseLerp(all.yMax, all.yMin, at.y);
            Come(r, new Vector2(0, y < .12f ? Rise * .6f : -Rise), Wave * (.6f * x + .4f * y));
        }
    }

    readonly List<(RectTransform at, CanvasGroup fade, float since)> growing = new(); const float GrowTime = .2f;
    /// <summary>A note grows out of the thing it belongs to. from: that place in shares of its own size, from its lower left corner.</summary>
    void Grow(RectTransform r, Vector2 from)
    {
        var size = r.rect.size; r.anchoredPosition += new Vector2((from.x - r.pivot.x) * size.x, (from.y - r.pivot.y) * size.y); r.pivot = from; var fade = r.gameObject.AddComponent<CanvasGroup>(); fade.alpha = 0; r.localScale = Vector3.one * .7f; growing.Add((r, fade, 0));
    }
    void Grows()
    {
        for (int i = growing.Count - 1; i >= 0; i--)
        {
            var (at, fade, since) = growing[i]; if (!at) { growing.RemoveAt(i); continue; } since += Tick; float t = Mathf.Clamp01(since / GrowTime), left = 1 - t; fade.alpha = Mathf.Clamp01(t * 2); at.localScale = Vector3.one * (1 - .3f * left * left * left + .035f * Mathf.Sin(t * Mathf.PI) * t); if (t >= 1) growing.RemoveAt(i); else growing[i] = (at, fade, since);
        }
    }

    // ---------------------------------------------------------------- numbers that count

    readonly List<(Text at, float from, float to, float since, Func<float, string> say)> climbs = new(); const float ClimbTime = .6f;
    /// <summary>This number counts from one value to the other. say: how a value is written.</summary>
    void Climb(Text t, float from, float to, Func<float, string> say, float wait = 0) { climbs.RemoveAll(c => c.at == t); t.text = say(from); if (from != to) climbs.Add((t, from, to, -wait, say)); }
    void Climbs()
    {
        for (int i = climbs.Count - 1; i >= 0; i--)
        {
            var (at, from, to, since, say) = climbs[i]; if (!at) { climbs.RemoveAt(i); continue; } since += Tick; float left = 1 - Mathf.Clamp01(since / ClimbTime); string now = say(left <= 0 ? to : Mathf.Lerp(to, from, left * left * left)); if (at.text != now) { at.text = now; Sound.Play(Cue.Tick); }
            if (left <= 0) climbs.RemoveAt(i); else climbs[i] = (at, from, to, since, say);
        }
    }
    readonly Dictionary<Reward.Of, int> had = new();
    /// <summary>What the player owns of this, counting from what was last seen.</summary>
    void Owning(Text t, Reward.Of what) { int now = Owned(what), before = had.TryGetValue(what, out int b) ? b : now; had[what] = now; Climb(t, before, now, v => Amount(Mathf.RoundToInt(v))); }

    // ---------------------------------------------------------------- behind a page

    /// <summary>Specks that drift over the ground of a page. up: they rise like embers instead of falling like petals.</summary>
    void Air(RectTransform page, Color tone, int many, bool up) { var m = Whole(page, "Air").gameObject.AddComponent<Motes>(); m.Begin(((RectTransform)pages).rect.size, tone, many, up); }

    /// <summary>Whether anything here still moves to its place. The motion behind the pages does not count.</summary>
    bool Settling => comings.Count > 0 || climbs.Count > 0 || growing.Count > 0;
}

/// <summary>Specks of light, petals or embers behind a page: one small net on a sheet of its own, so that nothing else is put together anew while they drift. Two layers, the farther one small, slow and faint.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Motes : MaskableGraphic
{
    int many; bool up; Vector2 glass; float now;
    public override Texture mainTexture => s_WhiteTexture;
    public override Material defaultMaterial => Slab.Look ? Slab.Look : base.defaultMaterial;
    public void Begin(Vector2 size, Color tone, int count, bool rise) { var c = gameObject.AddComponent<Canvas>(); c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2; glass = size; color = tone; many = count; up = rise; raycastTarget = false; now = 40; }
    void Update() { if (!FollowCam.Shaking || !OnDemandRendering.willCurrentFrameRender) return; now = 40 + Time.unscaledTime; SetVerticesDirty(); }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var r = rectTransform.rect; const float edge = 40; float wide = glass.x + 2 * edge, high = glass.y + 2 * edge;
        for (int i = 0; i < many; i++)
        {
            bool near = i % 3 == 0; float own = (i * 61.803f) % 100, pace = (near ? 26 : 13) + own % 7 * 2, size = near ? 7 + own % 5 : 3.5f + own % 3, x = Mathf.Repeat(own * 97 + now * pace * (up ? .35f : 1), wide) - edge + Mathf.Sin(now * .5f + own) * 18, way = Mathf.Repeat(own * 53 + now * pace * .7f, high), y = (up ? way : high - way) - edge, turn = own + Mathf.Sin(now * .7f + own * 2) * .9f;
            var c = color; c.a *= (near ? 1 : .55f) * (.7f + .3f * Mathf.Sin(now * .9f + own * 3)) * Mathf.Clamp01(Mathf.Min(way, high - way) / 220); if (c.a <= .01f) continue;
            // A petal is longer than it is high; an ember is a small diamond.
            var half = new Vector2(size, up ? size : size * .6f); var v = UIVertex.simpleVert; v.color = c; v.uv0 = new Vector4(.5f, .5f); v.uv2 = new Vector4(up ? -size : size * .6f, 0, 0, 0); int q = vh.currentVertCount; float cos = Mathf.Cos(turn), sin = Mathf.Sin(turn); if (up) { cos = 1; sin = 0; }
            for (int k = 0; k < 4; k++) { float px = (k >> 1 == 0 ? -1 : 1) * (half.x + 1), py = (k is 1 or 2 ? 1 : -1) * (half.y + 1); v.position = new Vector3(r.x + x + px * cos - py * sin, r.y + y + px * sin + py * cos); v.uv1 = new Vector4(px, py, half.x, half.y); vh.AddVert(v); }
            vh.AddTriangle(q, q + 1, q + 2); vh.AddTriangle(q + 2, q + 3, q);
        }
    }
}

/// <summary>A picture that is never quite still: a painted view that drifts slowly, or a hero who breathes. It has a sheet of its own, so that the rest of the page is not put together anew.</summary>
public class Alive : MonoBehaviour
{
    Vector2 sway; float grow, lasts; RectTransform at; Vector3 size; Vector2 moved;
    /// <summary>grow: how much larger it gets; sway: how far it drifts to each side; lasts: seconds from one end to the other and back.</summary>
    public static void Make(Graphic g, float grow, Vector2 sway, float lasts, float larger = 1)
    {
        var c = g.gameObject.AddComponent<Canvas>(); c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2; if (g.raycastTarget) g.gameObject.AddComponent<GraphicRaycaster>();
        var a = g.gameObject.AddComponent<Alive>(); a.at = g.rectTransform; a.size = a.at.localScale * larger; a.at.localScale = a.size; a.grow = grow; a.sway = sway; a.lasts = lasts;
    }
    void Update()
    {
        if (!FollowCam.Shaking || !OnDemandRendering.willCurrentFrameRender) return; float t = Time.unscaledTime / lasts * Mathf.PI * 2; at.localScale = size * (1 + grow * (.5f - .5f * Mathf.Cos(t)));
        var want = new Vector2(sway.x * Mathf.Sin(t), sway.y * Mathf.Sin(t * .63f)); at.anchoredPosition += want - moved; moved = want;
    }
}
