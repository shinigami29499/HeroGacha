using UnityEngine;
using Made = global::Element;          // Hud.Element is the look of a hero's element, so the type needs another name here

/// <summary>How the six elements look (Design/ELEMENTS.md): each has a sign of its own shape and a colour, so that colour is never the only difference. Shown on the hero's cards and page, on the page before a fight, and beside the health bar of an enemy.</summary>
public partial class Hud
{
    /// <summary>The sign, the word, the colour of the word on dark cards and of the strip.</summary>
    static (string sign, string word, Color tone, Color strip) Look(Made e)
    {
        var (sign, tone, strip) = e switch
        {
            Made.Ice => ("ice", new Color(.76f, .97f, .98f), new Color(.24f, .66f, .70f)),
            Made.Water => ("water", new Color(.62f, .84f, 1), new Color(.20f, .52f, .86f)),
            Made.Light => ("light", new Color(1, .90f, .66f), new Color(.96f, .76f, .34f)),
            Made.Dark => ("dark", new Color(.95f, .66f, .84f), new Color(.50f, .20f, .42f)),
            Made.Spirit => ("aura", new Color(.86f, .82f, 1), new Color(.56f, .50f, .74f)),
            _ => ("burn", Gold, Fire),
        };
        return (sign, Said("element." + e.ToString().ToLowerInvariant()), tone, strip);
    }
    /// <summary>The element of a hero.</summary>
    static (string sign, string word, Color tone, Color strip) Element(Kit k) => Look(k.element);
    static readonly Color Weaker = new(.66f, .70f, .80f);

    // ---------------------------------------------------------------- beside the health bar of an enemy

    const float Marked_For = .3f;

    /// <summary>The disc at the right end of an enemy's bar, made with the bar.</summary>
    void Elemental(Bar b, RectTransform on)
    {
        var r = b.element = Box(on, Corner, 118, -6, 32, 32); Flat(At(r, 0, 0, 32, 32), A(Night, .82f)).Round(16); b.ring = Flat(At(r, -1, -1, 34, 34), Clear).Round(17).Line(3); b.made = Sign(At(r, 5, 5, 22, 22), "burn", White);
    }

    /// <summary>The bar has a new owner: only an enemy with an element shows one.</summary>
    void Belongs(Bar b, Fighter f)
    {
        var e = f is Foe ? f.Element : Made.None; b.hit = 0; b.element.gameObject.SetActive(e != Made.None); if (e == Made.None) return;
        var look = Look(e); Put(b.made, look.sign); b.tone = look.tone;
    }

    /// <summary>Changes which sign a slab shows, also from one sheet to the other.</summary>
    void Put(Slab s, string name)
    {
        int menu_ = System.Array.IndexOf(MenuSigns, name);
        if (menu_ >= 0) { if (!menuSigns) menuSigns = Resources.Load<Texture>("menu-signs"); s.picture = menuSigns; s.part = new Rect(menu_ % 8 / 8f, 1 - (menu_ / 8 + 1) / 4f, 1 / 8f, 1 / 4f); }
        else { s.picture = icons; s.part = Cell(name); }
        s.SetMaterialDirty(); s.SetVerticesDirty();
    }

    /// <summary>A hero's blow that is strong or weak here shows for a moment on the enemy's sign: it grows inside a gold ring, or shrinks and greys inside a pale one. No numbers, no words.</summary>
    void Struck(Fighter of, Fighter by, Fighter.Strike s)
    {
        if (of is not Foe || by is not Hero) return; int sign = Elements.Sign(by.Element, of.Element); if (sign == 0) return;
        foreach (var b in bars) if (b.who == of) { b.hit = sign; b.hitAt = Time.time; }
    }

    void Pulse(Bar b)
    {
        if (!b.element.gameObject.activeSelf) return; float t = b.hit == 0 ? 0 : Mathf.Clamp01(1 - (Time.time - b.hitAt) / Marked_For);
        b.element.localScale = Vector3.one * (1 + (b.hit > 0 ? .45f : -.22f) * t);
        var ring = b.hit > 0 ? A(Gold, t) : A(Weaker, t); if (b.ring.color != ring) b.ring.color = ring;
        var ink = b.hit < 0 ? Color.Lerp(b.tone, Weaker, t) : b.tone; if (b.made.color != ink) b.made.color = ink;
    }

    // ---------------------------------------------------------------- the page before a fight

    /// <summary>The heading and the elements of the enemies of a story fight, one line: the one most of them and the giant have first.</summary>
    void Foretell(RectTransform on, float x, float y, int fight)
    {
        var (most, some) = Elements.Of(fight); string head = Said("element.foes"); Word(At(on, x, y + 2, Wide(head, 30) + 4, 40), head, 30, Dim); x += Wide(head, 30) + 28;
        void Put_(Made e) { var look = Look(e); float w = Wide(look.word, 30); Sign(At(on, x, y + 2, 40, 40), look.sign, look.tone); Word(At(on, x + 48, y, w + 4, 44), look.word, 30, look.tone, thick: true); x += 48 + w + 24; }
        Put_(most); if (some != most) Put_(some);
    }

    /// <summary>On a hero's card before a fight: "Strong" or "Weak" beside the sign of each coming element it is true of. Nothing if neither. Two that do not fit side by side stand one above the other.</summary>
    void Matched(RectTransform card, float wide, float x, float y, Made hero, int fight)
    {
        var (most, some) = Elements.Of(fight); float from = x;
        void Chip(Made foe)
        {
            int sign = Elements.Sign(hero, foe); if (sign == 0) return; var look = Look(foe); string said = Said(sign > 0 ? "element.strong" : "element.weak"); float w = Wide(said, 30), all = w + 48;
            if (x > from && x + all > wide - 8) { x = from; y -= 54; }
            var r = At(card, x, y, all, 46); Flat(r, A(Night, .86f)).Round(12); if (sign > 0) Flat(At(r, 0, 0, all, 46), Gold).Round(12).Line(2);
            Word(At(r, 10, 0, w + 4, 46), said, 30, sign > 0 ? Gold : Weaker, thick: true); Sign(At(r, w + 14, 9, 28, 28), look.sign, look.tone); x += all + 8;
        }
        Chip(most); if (some != most) Chip(some);
    }

    // ---------------------------------------------------------------- the page of a hero

    /// <summary>Two lines at the head of her panel: what her element is strong against and what it is weak against, each with the sign of that element. x right: their right end.</summary>
    void Matchup(RectTransform on, float right, float y, Made hero)
    {
        for (int i = 0; i < 2; i++)
        {
            var other = i == 0 ? Elements.Beats(hero) : Elements.Fears(hero); if (other == Made.None) continue;
            var look = Look(other); string said = Said(i == 0 ? "element.beats" : "element.fears", look.word); float w = Wide(said, 30), top = y + i * 42;
            Sign(At(on, right - 32, top + 4, 32, 32), look.sign, look.tone); Word(At(on, right - 44 - w, top, w + 4, 40), said, 30, i == 0 ? Gold : Weaker, thick: true);
        }
    }
}
