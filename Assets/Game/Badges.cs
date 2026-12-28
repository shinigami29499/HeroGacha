using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A row of small signs for what is on a fighter: a flat coloured plate with a white sign, the number beside it, below a thin line that runs down with the time left; the burn has five pieces above it as well, one for each stack to the next level. Bad ones have two corners cut. All signs of a row are one mesh, built anew only when something that can be seen has changed.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Badges : MaskableGraphic
{
    /// <summary>One sign. id: what it stands for (Hud.States_); number: 0 = none; share: of the line below; pieces: how many of the five above the sign are lit, -1 = no pieces.</summary>
    public struct Tag { public int id, number, pieces; public Rect sign; public Color plate, line; public bool bad; public float share; }
    /// <summary>Where a sign is, from the upper left corner, y downwards.</summary>
    public struct Spot { public int id; public Rect at; }

    public Texture picture; public Vector2 blank;     // blank: a white point of the sheet
    public float size = 33, gap = 6; public bool more = true;          // more: "+2" for those that have no room; otherwise they are left out
    public readonly List<Spot> spots = new(); readonly List<Tag> tags = new(); int hidden;
    /// <summary>The longest time seen of each state, for those of which nobody knows how long they last.</summary>
    public readonly float[] longest = new float[16];
    /// <summary>What the line below this sign shows, 0 if the sign is not there.</summary>
    public float Share(int id) { for (int i = 0; i < spots.Count; i++) if (spots[i].id == id) return tags[i].share; return 0; }
    const int Steps = 24, First = 50;                 // the line moves in so many steps; the first number in the sheet of signs

    public override Texture mainTexture => picture ? picture : s_WhiteTexture;
    public override Material defaultMaterial => Slab.Look ? Slab.Look : base.defaultMaterial;
    float Foot => size * .12f; float Plate => size * .81f;
    float Wide(int number) => Plate + (number > 0 ? number.ToString().Length * Plate * .42f + Plate * .12f : 0);

    /// <summary>Shows these signs, as many as there is room for.</summary>
    public void Show(List<Tag> now)
    {
        bool same = now.Count == tags.Count; for (int i = 0; i < now.Count; i++) { var t = now[i]; t.share = Mathf.Ceil(Mathf.Clamp01(t.share) * Steps) / Steps; now[i] = t; if (!same) continue; var o = tags[i]; same = o.id == t.id && o.number == t.number && o.pieces == t.pieces && o.share == t.share; }
        if (same) return; tags.Clear(); tags.AddRange(now); spots.Clear(); float x = 0, room = rectTransform.rect.width; int n = 0;
        for (; n < tags.Count; n++) { float w = Wide(tags[n].number); if (x + w > room - (more && n < tags.Count - 1 ? size * .8f : 0)) break; spots.Add(new Spot { id = tags[n].id, at = new Rect(x, 0, w, size) }); x += w + gap; }
        hidden = more ? tags.Count - n : 0; SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var r = rectTransform.rect; float q = Plate, h = Foot, end = 0; var dark = new Color(.03f, .035f, .055f, .88f);
        for (int i = 0; i < spots.Count; i++)
        {
            var t = tags[i]; var at = spots[i].at; float x = at.x, w = at.width; end = x + w + gap; bool low = t.pieces >= 0 && t.number == 0; Body(x, 0, w, q, t.plate, t.bad); float rim = q * .09f; Quad(x + rim, rim, q - 2 * rim, q - 2 * rim, t.sign, low ? new Color(1, 1, 1, .6f) : Color.white); if (t.number > 0) Digits(t.number.ToString(), x + q * .98f, q * .21f, q * .58f);
            Flat(x, size - h, w, h, dark); if (t.share > 0) Flat(x, size - h, w * t.share, h, t.line); if (t.pieces < 0) continue;
            float gap5 = size * .05f, wide = (w - 4 * gap5) / 5; for (int k = 0; k < 5; k++) Flat(x + k * (wide + gap5), -h - gap5, wide, h, k < t.pieces ? t.line : dark);
        }
        if (hidden > 0) Digits("+" + hidden, end, q * .20f, q * .60f);

        void Point(float x, float y, Color c, Vector2 uv, Vector4 box, float round) { var v = UIVertex.simpleVert; v.position = new Vector2(r.x + x, r.yMax - y); v.color = c * color; v.uv0 = uv; v.uv1 = box; v.uv2 = new Vector4(round, 0, 0, 0); vh.AddVert(v); }
        void Close() { int n = vh.currentVertCount; vh.AddTriangle(n - 4, n - 3, n - 2); vh.AddTriangle(n - 2, n - 1, n - 4); }
        void Quad(float x, float y, float w, float high, Rect uv, Color c)
        {
            var box = new Vector4(0, 0, w, high); Point(x, y, c, new Vector2(uv.xMin, uv.yMax), box, 0); Point(x + w, y, c, new Vector2(uv.xMax, uv.yMax), box, 0); Point(x + w, y + high, c, new Vector2(uv.xMax, uv.yMin), box, 0); Point(x, y + high, c, new Vector2(uv.xMin, uv.yMin), box, 0); Close();
        }
        void Flat(float x, float y, float w, float high, Color c) => Quad(x, y, w, high, new Rect(blank, Vector2.zero), c);
        void Digits(string s, float x, float y, float high) { foreach (char c in s) { int i = First + (c == '+' ? 12 : c - '0'); Quad(x, y, high * .60f, high, new Rect(i % 8 / 8f + .20f / 8, 1 - (i / 8 + 1) / 8f, .60f / 8, 1 / 8f), Color.white); x += high * .66f; } }
        // Four pieces around the middle, so that every corner can have a form of its own.
        void Body(float x, float y, float w, float high, Color c, bool cut)
        {
            float a = w / 2, b = high / 2;
            for (int k = 0; k < 4; k++)
            {
                int sx = k is 0 or 3 ? -1 : 1, sy = k < 2 ? 1 : -1; float form = !cut ? -size * .13f : sx != sy ? -high * .24f : -size * .04f;          // the upper left and the lower right one are cut
                void At(float px, float py) => Point(x + a + px, y + b - py, c, blank, new Vector4(px, py, a, b), form);
                At(0, 0); At(sx * a, 0); At(sx * a, sy * b); At(0, sy * b); Close();
            }
        }
    }
}

/// <summary>What lies over the picture of a skill that is not ready: while it waits a dark piece like on a clock that gets smaller, while mana is missing a dark upper part, a blue lower one and a bright line between them.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Veil : MaskableGraphic
{
    public Texture picture; public Vector2 blank; public float cut = 7; int kind; float part; static readonly Color Dark = new(.02f, .025f, .04f, .93f), Tint = new(.07f, .30f, .54f, .24f), Edge = new(.44f, .84f, 1);
    public override Texture mainTexture => picture ? picture : s_WhiteTexture;
    public override Material defaultMaterial => Slab.Look ? Slab.Look : base.defaultMaterial;
    /// <summary>kind: 0 nothing, 1 the clock (part still to wait), 2 the mana (part that is there).</summary>
    public void Show(int kind, float part) { part = Mathf.Clamp01(part); if (kind == this.kind && (kind == 0 || Mathf.Abs(part - this.part) < .004f && (part is not (0 or 1) || part == this.part))) return; this.kind = kind; this.part = part; SetVerticesDirty(); }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); if (kind == 0) return; var r = rectTransform.rect; Vector2 mid = r.center, half = r.size / 2;
        void Point(Vector2 p, Color c) { var v = UIVertex.simpleVert; v.position = mid + p; v.color = c; v.uv0 = blank; v.uv1 = new Vector4(p.x, p.y, half.x, half.y); v.uv2 = new Vector4(-cut, 0, 0, 0); vh.AddVert(v); }
        void Band(float low, float high, Color c) { if (high <= low) return; int n = vh.currentVertCount; Point(new Vector2(-half.x, low), c); Point(new Vector2(-half.x, high), c); Point(new Vector2(half.x, high), c); Point(new Vector2(half.x, low), c); vh.AddTriangle(n, n + 1, n + 2); vh.AddTriangle(n + 2, n + 3, n); }
        if (kind == 2) { float y = -half.y + part * 2 * half.y; Band(-half.y, y, Tint); Band(y, half.y, Dark); if (part > .01f) Band(Mathf.Max(-half.y, y - 1.5f), Mathf.Min(half.y, y + 1.5f), Edge); return; }
        if (part <= 0) return; Point(Vector2.zero, Dark); Out(0); for (int k = 0; k < 4; k++) if (part > (k * 2 + 1) / 8f) Out((k * 2 + 1) / 8f); Out(part); for (int i = 2; i < vh.currentVertCount; i++) vh.AddTriangle(0, i - 1, i);
        // The point on the edge in this direction: 0 above, further like the hand of a clock.
        void Out(float turn) { float a = turn * 2 * Mathf.PI, x = Mathf.Sin(a), y = Mathf.Cos(a), k = 1 / Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)); Point(new Vector2(x * k * half.x, y * k * half.y), Dark); }
    }
}
