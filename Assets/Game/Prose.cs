using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A text with marked words (see Glossary), broken into lines. Everything is measured from the upper left corner, y downwards.</summary>
public class Passage
{
    /// <summary>Letters in one row that look alike. y: the line they stand on.</summary>
    public struct Run { public string text; public float x, y, wide; public bool bold; public Color color; }
    /// <summary>A word with an explanation, or the part of it in one row. id: the whole mark with its values, as Glossary.Of takes it. group: the same for all parts of one word.</summary>
    public struct Spot { public string id; public int group; public Rect at; public float line; public Color color; }
    public readonly List<Run> runs = new(); public readonly List<Spot> spots = new();
    public float size, wide, high; public int rows; public bool torn;          // wide: the longest row; torn: a word was longer than a row
    /// <summary>Marks and numbers nobody knows.</summary>
    public readonly List<string> wrong = new();

    const float Row = 1.32f, Gap = .42f, Foot = 1.02f;          // height of a row, room between two thoughts, where the letters stand: in sizes of the letters

    /// <summary>Breaks the text into rows, never between a number and what it counts. ruler: width of a letter, thick or not, at this size. tone: one colour for all; flat: no word is explained.</summary>
    public static Passage Lay(string text, Kit kit, float width, float size, Func<char, bool, float, float> ruler, Color? tone = null, bool flat = false)
    {
        var p = new Passage { size = size }; float top = 0; int group = 0; string full = Fill(text, kit, p.wrong); var letters = new List<char>(); var of = new List<int>(); var looks = new List<(string id, Color color, bool bold, bool tied)>();
        foreach (string thought in full.Split('\n'))
        {
            letters.Clear(); of.Clear(); looks.Clear(); if (top > 0) top += size * Gap;
            foreach (var (part, mark) in Parts(thought, p.wrong))
            {
                var c = Glossary.Plain; if (mark != null) { Glossary.Tone(mark, out c); if (Glossary.Fault(mark) is { } fault) p.wrong.Add(fault); } looks.Add((!flat && mark != null && Glossary.Of(mark) != null ? mark : null, tone ?? c, mark is not (null or "dim"), mark == "n")); foreach (char l in part) { letters.Add(l); of.Add(looks.Count - 1); }
            }
            float Wide(int i) => ruler(letters[i], looks[of[i]].bold, size);
            for (int from = 0; from < letters.Count;)
            {
                int to = from, gap = -1; float x = 0; for (; to < letters.Count; to++) { if (letters[to] == ' ') { if (!looks[of[to]].tied) gap = to; } else if (x + Wide(to) > width) break; x += Wide(to); }
                if (to < letters.Count) { if (gap > from) to = gap; else { p.torn = true; to = Mathf.Max(to, from + 1); } }
                int end = to; while (end > from && letters[end - 1] == ' ') end--; x = 0;
                for (int i = from; i < end;)
                {
                    int look = of[i], j = i; float w = 0; while (j < end && of[j] == look) w += Wide(j++); var (id, color, bold, _) = looks[look]; float line = top + size * Foot;
                    p.runs.Add(new Run { text = string.Concat(letters.GetRange(i, j - i)), x = x, y = line, wide = w, bold = bold, color = color }); if (id != null) p.spots.Add(new Spot { id = id, group = group + look, at = new Rect(x, top, w, size * Row), line = line, color = color }); x += w; i = j;
                }
                p.wide = Mathf.Max(p.wide, x); top += size * Row; p.rows++; from = to; while (from < letters.Count && letters[from] == ' ') from++;
            }
            group += looks.Count;
        }
        p.high = top; return p;
    }

    /// <summary>Puts the numbers in: @name.</summary>
    static string Fill(string text, Kit kit, List<string> wrong)
    {
        if (text.IndexOf('@') < 0) return text; var s = new StringBuilder();
        for (int i = 0; i < text.Length;)
        {
            if (text[i] != '@') { s.Append(text[i++]); continue; }
            int j = i + 1; while (j < text.Length && text[j] is >= 'a' and <= 'z') j++; string v = Glossary.Fact(text.Substring(i + 1, j - i - 1), kit); if (v == null) wrong.Add(text.Substring(i, j - i)); s.Append(v ?? "?"); i = j;
        }
        return s.ToString();
    }

    /// <summary>Cuts a text at its marks. A bracket that is not closed or has no name is wrong and stays as it is.</summary>
    static IEnumerable<(string part, string mark)> Parts(string s, List<string> wrong)
    {
        int at = 0;
        while (at < s.Length)
        {
            int a = s.IndexOf('[', at); if (a < 0) break; if (a > at) yield return (s.Substring(at, a - at), null);
            int m = s.IndexOf(':', a), b = s.IndexOf(']', a); if (m < 0 || b < m) { wrong.Add(s.Substring(a)); yield return (s.Substring(a), null); yield break; }
            yield return (s.Substring(m + 1, b - m - 1), s.Substring(a + 1, m - a - 1)); at = b + 1;
        }
        if (at < s.Length) yield return (s.Substring(at), null);
    }
}

/// <summary>Draws the letters of a Passage: one mesh for the usual ones, a second one of these for the thick ones.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Prose : MaskableGraphic
{
    Font font; bool bold; Passage say;

    public override Texture mainTexture => font ? font.material.mainTexture : s_WhiteTexture;
    protected override void OnEnable() { base.OnEnable(); Font.textureRebuilt += Rebuilt; }
    protected override void OnDisable() { Font.textureRebuilt -= Rebuilt; base.OnDisable(); }
    /// <summary>The font has moved its letters: the mesh asks for them again, at once if the screen is just being built.</summary>
    void Rebuilt(Font f) { if (f != font || say == null || drawing) return; if (CanvasUpdateRegistry.IsRebuildingGraphics() || CanvasUpdateRegistry.IsRebuildingLayout()) { UpdateGeometry(); UpdateMaterial(); } else SetAllDirty(); }
    bool drawing;

    public void Say(Passage p, Font f, bool thick) { say = p; font = f; bold = thick; SetAllDirty(); }

    /// <summary>Size in points of the glass, so that the letters are sharp.</summary>
    static int Points(float size, float scale) => Mathf.Max(1, Mathf.RoundToInt(size * scale));
    /// <summary>The width of a letter as it is drawn here. scale: points of the glass for one unit.</summary>
    public static Func<char, bool, float, float> Ruler(Font plain, Font heavy, float scale) => (c, thick, size) =>
    {
        var f = thick ? heavy : plain; int px = Points(size, scale); if (!f.GetCharacterInfo(c, out var i, px)) { f.RequestCharactersInTexture(c.ToString(), px); f.GetCharacterInfo(c, out i, px); } return i.advance * size / px;
    };

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        if (say == null || !font || !canvas) { vh.Clear(); return; } int px = Points(say.size, canvas.scaleFactor); float k = say.size / px; var r = rectTransform.rect;
        drawing = true; foreach (var run in say.runs) if (run.bold == bold) font.RequestCharactersInTexture(run.text, px); foreach (var run in say.runs) if (run.bold == bold) font.RequestCharactersInTexture(run.text, px); drawing = false;          // twice: if the sheet of letters was made anew in between, the first ones are asked for again
        vh.Clear();          // only now: a new sheet makes the other texts draw themselves at once, in the same builder, and their letters would stay in this one
        foreach (var run in say.runs)
        {
            if (run.bold != bold) continue; float x = r.xMin + run.x, y = r.yMax - run.y; Color32 c = run.color * color;
            foreach (char l in run.text)
            {
                if (!font.GetCharacterInfo(l, out var i, px)) continue; int q = vh.currentVertCount;
                if (i.maxX > i.minX) { vh.AddVert(new Vector3(x + i.minX * k, y + i.minY * k), c, i.uvBottomLeft); vh.AddVert(new Vector3(x + i.minX * k, y + i.maxY * k), c, i.uvTopLeft); vh.AddVert(new Vector3(x + i.maxX * k, y + i.maxY * k), c, i.uvTopRight); vh.AddVert(new Vector3(x + i.maxX * k, y + i.minY * k), c, i.uvBottomRight); vh.AddTriangle(q, q + 1, q + 2); vh.AddTriangle(q + 2, q + 3, q); }
                x += i.advance * k;
            }
        }
    }
}

/// <summary>The fine dotted lines below the words that have an explanation, all in one mesh, in the material of the plates.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class Dots : MaskableGraphic
{
    public Texture picture; public Vector2 full; public Passage say;          // full: a white place on the picture
    const float Wide = 2.6f, Step = 6.4f, Below = .235f;
    public override Texture mainTexture => picture ? picture : s_WhiteTexture;
    public override Material defaultMaterial => Slab.Look ? Slab.Look : base.defaultMaterial;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); if (say == null) return; var r = rectTransform.rect;
        foreach (var s in say.spots)
        {
            int n = Mathf.Max(2, Mathf.RoundToInt((s.at.width - Wide) / Step) + 1); float step = (s.at.width - Wide) / (n - 1), y = r.yMax - s.line - say.size * Below; Color32 c = s.color;
            for (int i = 0; i < n; i++)
            {
                const float half = Wide / 2, reach = half + .8f; float x = r.xMin + s.at.x + half + i * step; int q = vh.currentVertCount; var v = UIVertex.simpleVert; v.color = c; v.uv0 = full; v.uv2 = new Vector4(half, 0, 0, 0);
                for (int k = 0; k < 4; k++) { float a = k >> 1 == 0 ? -reach : reach, b = k is 1 or 2 ? reach : -reach; v.position = new Vector3(x + a, y + b); v.uv1 = new Vector4(a, b, half, half); vh.AddVert(v); }
                vh.AddTriangle(q, q + 1, q + 2); vh.AddTriangle(q + 2, q + 3, q);
            }
        }
    }
}
