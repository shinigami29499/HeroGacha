using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The help book, one page: on top the categories as tabs; at the left the entries of the open one; in the middle the chosen entry as a card; at the right every explained word of that card.
/// Below the card stand its special cases as small cards; a tapped one takes the place of the card. The pattern and the rules stand in Design/WORDS.md, "The help card".
/// What it says comes from Resources/help.txt:
/// "# classes Classes" starts a category (id, title), "& Range, Moves | Has" names the chips and the headed block every entry of it has,
/// "## Warrior | warrior" an entry (name and a sign of Hud.Names, the sign may be missing), "^ place:pause mark:Burn" what of the game it explains (HelpGaps looks for what no entry names),
/// "+ Range: melee" a chip, "= One effect." a line of the effect, "- One line." a line of the headed block, "! What to do." the tip,
/// "### Warrior | Warrior" a special case of the entry with "~ one line" for its small card; it has its own effect and takes every chip, block and tip it does not name from the entry.
/// Every entry has every chip, an effect, the block and a tip; one with nothing to say reads "Nothing special". HelpGaps reports a missing one.
/// Lines may hold the marks of the skill texts ([stun:stun], @dash). "Knight| " before a line takes its numbers from that class. A category without an entry is left out.</summary>
public partial class Hud
{
    class HelpChapter { public string id, title, head = ""; public readonly List<string> fields = new(); public readonly List<HelpCard> cards = new(); }
    class HelpPart
    {
        public string title = "", line = "", tip = ""; public Job job = Job.Warrior;
        public readonly List<(string label, string value)> chips = new(); public readonly List<(string text, Job job)> effect = new(), block = new();
    }
    class HelpCard { public string title, sign; public readonly HelpPart main = new(); public readonly List<HelpPart> parts = new(); public readonly List<string> covers = new(); }

    List<HelpChapter> helpBook; int helpAt, helpEntry, helpPart;          // part: 0 the entry itself

    /// <summary>All categories, read once. None: there is no help book, and no way to it is to be shown.</summary>
    List<HelpChapter> HelpBook => helpBook ??= ReadHelp(Resources.Load<TextAsset>("help") is { } file ? file.text : "");

    // ---------------------------------------------------------------- the page

    static float HelpScale => Mathf.Clamp((PageW - 60) / 1920, 1, Mathf.Min(1.1f, (PageH - EdgeB - HeadHigh_) / HelpHigh));          // a book to read: larger where the glass has room
    const float HelpTop = 136, HelpHigh = 1040, TabHigh = RowOf, UnderTabs = HelpTop + TabHigh + 18, PageHigh = HelpTop + HelpHigh - UnderTabs, TreeWide = 360, CardLeft = 40 + TreeWide + 24, SmallHigh = Finger;
    static float HelpWide => Mathf.Clamp((PageW - 60) / HelpScale, 1920, 2400);
    static float CardWide => Mathf.Min(1320, HelpWide - CardLeft - 24 - 440 - 40);
    static float TermLeft => CardLeft + CardWide + 24;
    static float TermWide => HelpWide - 40 - TermLeft;
    /// <summary>A row of the list: as low as a finger allows, so that the seven entries of the longest category are all seen.</summary>
    static float TreeRow => Mathf.Ceil(RowOf / HelpScale) + 1;
    bool HelpWay => HelpBook.Count > 0;

    RectTransform help, helpBack, helpBody; CanvasGroup helpFade; ScrollRect rail; (Vector2, float) helpBuilt; string helpFrom = "pause";
    readonly List<string> helpSpill = new(); readonly List<string> helpWords = new();          // of the shown card: what had no room, the explained words
    /// <summary>One colour for each category, so that a player knows where he is.</summary>
    static readonly Color[] HelpColors = { new(1, .50f, .13f), new(.18f, .50f, .77f), new(.75f, .33f, .10f), new(.20f, .55f, .35f), new(.16f, .55f, .60f), new(.48f, .24f, .75f), new(.71f, .20f, .17f), new(.62f, .45f, .08f), new(.33f, .38f, .52f), new(.12f, .50f, .46f), new(.60f, .24f, .48f), new(.36f, .45f, .12f), new(.24f, .29f, .66f) };
    Color HelpColor(int chapter) => HelpColors[chapter % HelpColors.Length];

    /// <summary>Only for checks: how many categories, which one is open, its title and how many entries it has.</summary>
    public static (int chapters, int at, string title, int cards) Helped => one.HelpBook.Count == 0 ? default : (one.HelpBook.Count, one.helpAt, one.HelpBook[one.helpAt].title, one.HelpBook[one.helpAt].cards.Count);
    /// <summary>Only for checks: the name of the shown entry, which of its special cases is shown (0: none), how many it has.</summary>
    public static (string entry, int part, int parts) HelpShown => one.HelpBook.Count == 0 ? default : (one.HelpOpen.title, one.helpPart, one.HelpOpen.parts.Count);
    HelpCard HelpOpen => HelpBook[helpAt].cards[helpEntry];
    /// <summary>Only for checks: every text of the page that is wider or higher than its room, and what had no room on the card.</summary>
    public static List<string> HelpCut()
    {
        var cut = new List<string>(); if (!one.help) return cut;
        foreach (var t in one.help.GetComponentsInChildren<Text>()) { var room = t.rectTransform.rect; if (t.horizontalOverflow == HorizontalWrapMode.Overflow ? t.preferredWidth > room.width + 1 : t.preferredHeight > room.height + 1) cut.Add(t.text); }
        cut.AddRange(one.helpSpill); return cut;
    }
    /// <summary>Only for checks: pushes the list at the left until this row is in the middle of it.</summary>
    public static void HelpBring(string place)
    {
        if (!one.rail || !one.places.TryGetValue(place, out var row) || !row) return; one.rail.velocity = Vector2.zero;
        if (row.parent != one.rail.content) return; float y = -row.anchoredPosition.y, most = one.rail.content.sizeDelta.y - PageHigh; one.rail.content.anchoredPosition = new Vector2(0, Mathf.Clamp(y - 390, 0, Mathf.Max(0, most)));
    }

    /// <summary>What of the rules no entry explains: a status, a reaction of the fight, a class, the weather that changes the fight; and every field an entry or a special case is missing.
    /// Menus, the screen of the fight and poses have no entries: a player sees them anyway (owner, 28 December 2026). Heroes that are not in the game yet are left out.</summary>
    public static List<string> HelpGaps()
    {
        var known = new HashSet<string>(); foreach (var c in one.HelpBook) foreach (var card in c.cards) known.UnionWith(card.covers);
        var need = new List<string>();
        foreach (var x in new[] { Fighter.Mark.Stun, Fighter.Mark.Burn, Fighter.Mark.AttackUp, Fighter.Mark.AttackDown, Fighter.Mark.DefenseUp, Fighter.Mark.DefenseDown, Fighter.Mark.Dome, Fighter.Mark.Barrier }) need.Add("mark:" + x);
        foreach (var x in Enum.GetValues(typeof(Fighter.Reaction))) if ((Fighter.Reaction)x is not (Fighter.Reaction.None or Fighter.Reaction.Pull or Fighter.Reaction.Launch)) need.Add("reaction:" + x);
        foreach (var x in Enum.GetValues(typeof(Job))) if ((Job)x is not (Job.Mage or Job.Supporter or Job.Frost or Job.Guard or Job.Wanderer or Job.Priest or Job.Captain)) need.Add("job:" + x);
        need.Add("weather:Thunder");
        need.RemoveAll(known.Contains); need.AddRange(HelpFields(one.HelpBook)); return need;
    }

    /// <summary>Every field that is missing, or a chip its category does not have.</summary>
    static IEnumerable<string> HelpFields(List<HelpChapter> book)
    {
        foreach (var c in book)
        {
            if (c.fields.Count == 0 || c.head == "") yield return $"field:{c.title}:the line with &";
            foreach (var card in c.cards)
            {
                string at = $"field:{c.title}/{card.title}:";
                foreach (string f in c.fields) if (!card.main.chips.Any(x => x.label == f)) yield return at + f;
                if (card.main.effect.Count == 0) yield return at + "effect"; if (card.main.block.Count == 0) yield return at + c.head; if (card.main.tip == "") yield return at + "Tip";
                foreach (var part in card.parts.Prepend(card.main)) foreach (var (label, _) in part.chips) if (!c.fields.Contains(label)) yield return $"{at}{part.title}:no such chip {label}";
                foreach (var part in card.parts) { if (part.line == "") yield return $"{at}{part.title}:~"; if (part.effect.Count == 0) yield return $"{at}{part.title}:effect"; }
            }
        }
    }

    /// <summary>The way from the page of a hero: a round button in the upper right corner of this board.</summary>
    void HelpButton(RectTransform all) { var r = At(all, PageW - 112, EdgeT, 72, 72); Flat(r, Color.white).Capsule(36); Word(At(r, 0, 0, 72, 72), "?", TextRow, Fire, TextAnchor.MiddleCenter, true, false); var tap = At(r, 72 + 18 - Finger, -34, Finger, Finger); places["helphero"] = tap; OnTap(Flat(tap, Clear), () => Open("help")); }

    void Help()
    {
        var size = (((RectTransform)pages).rect.size, pages.GetComponent<Canvas>().scaleFactor); if (help && helpBuilt == size || !HelpWay) return; Forget("help", ref help); helpBuilt = size; ruler = Prose.Ruler(plain, heavy, size.scaleFactor);
        var all = Hall("Help", out help); Deck(help, Court); helpBack = Header(all, "helpback", "Help", HelpUp); helpBody = At(all, (PageW - HelpWide * HelpScale) / 2, HeadHigh_ - HelpTop * HelpScale, HelpWide, 1080); helpBody.localScale = Vector3.one * HelpScale; HelpGo(helpAt, helpEntry, helpPart, true);
    }

    /// <summary>Only for checks: how many points of the screen one of 1080 is, in which Touch is measured.</summary>
    public static float Unit => Screen.height / 1080f;
    /// <summary>Only for checks: every place of the help book that can be touched now, with what of its area is in sight.</summary>
    public static List<(string name, Rect seen)> HelpTaps() => Taps(one.help);
    static List<(string name, Rect seen)> Taps(RectTransform page)
    {
        var all = new List<(string, Rect)>(); if (!page) return all;
        foreach (var tap in page.GetComponentsInChildren<Tap>())
        {
            string name = null; foreach (var p in one.places) if (p.Value && p.Key != "back" && (p.Value == tap.transform || p.Value == tap.transform.parent && name == null)) name = p.Key;          // a button larger than its drawing has a place of its own
            var seen = Corners((RectTransform)tap.transform); var mask = tap.GetComponentInParent<RectMask2D>(); if (mask) { var v = Corners((RectTransform)mask.transform); seen = Rect.MinMaxRect(Mathf.Max(seen.xMin, v.xMin), Mathf.Max(seen.yMin, v.yMin), Mathf.Min(seen.xMax, v.xMax), Mathf.Min(seen.yMax, v.yMax)); }
            all.Add((name ?? "unnamed", seen));
        }
        return all;
        static Rect Corners(RectTransform r) { var c = new Vector3[4]; r.GetWorldCorners(c); return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y); }
    }

    /// <summary>One step back: from a special case to its entry, from an entry out of the book.</summary>
    void HelpUp() { if (helpPart > 0) HelpGo(helpAt, helpEntry, 0, false); else Open(helpFrom); }

    /// <summary>Another card: it comes softly (now: at once, with the whole page). The list at the left stays where it is under the finger.</summary>
    void HelpGo(int chapter, int entry, int part, bool now)
    {
        int was = helpAt; float off = rail ? rail.content.anchoredPosition.y : 0;
        helpAt = Math.Clamp(chapter, 0, HelpBook.Count - 1); helpEntry = Math.Clamp(entry, 0, HelpBook[helpAt].cards.Count - 1); helpPart = Math.Clamp(part, 0, HelpOpen.parts.Count);
        if (helpAt != was) off = 0;
        foreach (Transform old in helpBody) Destroy(old.gameObject); var on = At(helpBody, 0, 0, HelpWide, 1080); helpFade = on.gameObject.AddComponent<CanvasGroup>(); helpFade.alpha = now ? 1 : 0;
        // A framed panel behind each side column, so that a short one does not stand on bare ground.
        foreach (var (x, w) in new[] { (28f, TreeWide + 24f), (TermLeft - 12, TermWide + 24) }) { Flat(At(on, x, UnderTabs - 10, w, PageHigh + 20), A(Color.white, .10f)).Round(CornerL); Flat(At(on, x + 6, UnderTabs - 4, w - 12, PageHigh + 8), A(Color.white, .18f)).Round(CornerM).Line(1.5f); }
        HelpTabs(on); HelpTree(on, off); HelpShowCard(on);
    }

    // ---------------------------------------------------------------- the categories and their entries

    /// <summary>All categories in one row on top, so that none is hidden below the edge of a list.</summary>
    void HelpTabs(RectTransform on)
    {
        const float gap = 8; float w = (HelpWide - 80 - gap * (HelpBook.Count - 1)) / HelpBook.Count;
        for (int i = 0; i < HelpBook.Count; i++)
        {
            int c = i; var one_ = HelpBook[i]; bool open = i == helpAt; var r = At(on, 40 + i * (w + gap), HelpTop, w, TabHigh); places["chapter" + i] = r;
            Flat(r, open ? Ink : Color.white).Round(CornerM); if (open) Flat(At(r, 24, TabHigh - 8, w - 48, 8), HelpColor(i)).Capsule(4);
            HelpBadge(r, (w - 60) / 2, 14, 60, one_.cards[0].sign, HelpColor(i)); Word(At(r, 6, 80, w - 12, 40), one_.title, Into(one_.title, TextNote, (w - 18)), open ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
            OnTap(Flat(At(r, 0, 0, w, TabHigh), Clear), () => { if (c != helpAt) HelpGo(c, 0, 0, false); });
        }
    }

    /// <summary>The entries of the open category.</summary>
    void HelpTree(RectTransform on, float off)
    {
        var chapter = HelpBook[helpAt]; float long_ = Mathf.Max(PageHigh, chapter.cards.Count * TreeRow);
        // A row that is wholly in sight stays where it is, so that the list does not jump under the finger.
        if (helpEntry * TreeRow < off) off = helpEntry * TreeRow; else if ((helpEntry + 1) * TreeRow > off + PageHigh) off = (helpEntry + 1) * TreeRow - PageHigh;
        off = Mathf.Clamp(off, 0, long_ - PageHigh);
        var view = At(on, 40, UnderTabs, TreeWide, PageHigh); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["helprail"] = view;
        var list = At(view, 0, 0, TreeWide, long_); rail = view.gameObject.AddComponent<ScrollRect>(); rail.content = list; rail.viewport = view; rail.horizontal = false; rail.scrollSensitivity = 40; rail.movementType = ScrollRect.MovementType.Clamped; list.anchoredPosition = new Vector2(0, off);
        for (int k = 0; k < chapter.cards.Count; k++)
        {
            int e = k; bool picked = k == helpEntry;
            var item = TreeItem(list, k, 0, picked, "entry" + k, () => { if (e != helpEntry || helpPart != 0) HelpGo(helpAt, e, 0, false); });
            if (picked) Flat(At(item, 14, 22, 6, TreeRow - 52), HelpColor(helpAt)).Capsule(3);
            Word(At(item, 36, 0, TreeWide - 52, TreeRow - 8), Break(chapter.cards[k].title, TreeWide - 70, 28), TextNote, picked ? Color.white : Ink, thick: true, dark: false);
        }
    }

    /// <summary>One row of the list: its plate, the whole row a button. Returns the plate.</summary>
    RectTransform TreeItem(RectTransform list, int row, float indent, bool picked, string place, Action act)
    {
        var r = At(list, 0, row * TreeRow, TreeWide, TreeRow); places[place] = r; var plate = At(r, indent, 4, TreeWide - indent, TreeRow - 8);
        Flat(plate, picked ? Ink : Color.white).Round(CornerM);
        var tap = Flat(At(r, indent, 0, TreeWide - indent, TreeRow), Clear); OnTap(tap, act); tap.GetComponent<Tap>().late = true; return plate;
    }

    // ---------------------------------------------------------------- the card

    /// <summary>The chosen entry, or one of its special cases, in the lit place; the others of them small below; the explained words beside it. A wide card has the effect and what follows side by side, so that it is filled.</summary>
    void HelpShowCard(RectTransform on)
    {
        var chapter = HelpBook[helpAt]; var card = HelpOpen; var color = HelpColor(helpAt); var main = card.main; var part = helpPart > 0 ? card.parts[helpPart - 1] : main;
        float wide = CardWide, high = card.parts.Count > 0 ? PageHigh - SmallHigh - 16 : PageHigh; helpSpill.Clear(); helpWords.Clear();
        var r = At(on, CardLeft, UnderTabs, wide, high); Flat(At(r, 0, 8, wide, high), A(Shade, .2f)).Round(CornerM).Soft(24); Flat(r, Color.white).Round(CornerM); Flat(At(r, 24, 0, wide - 48, 6), color);
        HelpBadge(r, 28, 26, 76, card.sign, color); Word(At(r, 126, 36, wide - 150, 56), helpPart > 0 ? card.title + ": " + part.title : card.title, TextHead, Ink, thick: true, dark: false);

        // the chips: every one of the category, the special case's own before the entry's
        float x = 28, y = 122;
        foreach (string field in chapter.fields)
        {
            var found = part.chips.Where(c => c.label == field).Concat(main.chips.Where(c => c.label == field)).FirstOrDefault(); string value = found.value ?? "Nothing special";
            float label = Wide(field, 23), room = wide - 56 - label - 48; var chip = At(r, x, y, 10, 50); var back = Flat(At(chip, 0, 0, 10, 50), Paper).Round(CornerS);
            var words = HelpLay(value, part.job, room, 26, true); float w = label + 12 + words.wide + 36;
            if (x > 28 && x + w > wide - 28) { x = 28; y += 58; chip.anchoredPosition = new Vector2(x, -y); }
            Word(At(chip, 18, 0, label + 4, 50), field, TextNote, Lead, dark: false); HelpDraw(chip, words, 18 + label + 12, (50 - words.high) / 2);
            back.rectTransform.sizeDelta = new Vector2(w, 50); x += w + 12;
        }
        y += 66;

        // the tip stands at the lower edge
        string tip = part.tip != "" ? part.tip : main.tip; var say = HelpLay(tip == "" ? "Nothing special" : tip, part.job, wide - 48 - 140, 27, false); float low = Mathf.Max(60, say.high + 22), at = high - 20 - low;
        var box = At(r, 24, at, wide - 48, low); Flat(box, new Color(1, .945f, .902f)).Round(CornerS); Word(At(box, 22, 0, 90, low), "Tip", TextNote, new Color(.70f, .33f, .04f), thick: true, dark: false); HelpDraw(box, say, 116, (low - say.high) / 2);

        // The effect, one to a line, and what follows: two fields that fill the card, side by side where it is wide enough, else one under the other.
        var effect = part.effect; var after = part.block.Count > 0 ? part.block : main.block; bool two = wide >= 1100; float inner = wide - 48, gap = 16, end = at - 14;
        float first = two ? Mathf.Round((inner - gap) * .56f) : inner, second = two ? inner - gap - first : inner;
        var one_ = At(r, 24, y, first, 10); var back1 = Flat(At(one_, 0, 0, first, 10), Paper).Round(CornerS); float h1 = 22;
        foreach (var (text, job) in effect) { var p = HelpLay(text, job, first - 48, 31, false); HelpDraw(one_, p, 24, h1); h1 += p.high + (effect.Count < 8 ? 12 : effect.Count == 8 ? 11 : 10); }          // eight or nine lines just fit
        h1 += 10; float top2 = two ? y : y + h1 + 12;
        var two_ = At(r, two ? 24 + first + gap : 24, top2, second, 10); var back2 = Flat(At(two_, 0, 0, second, 10), A(color, .09f)).Round(CornerS); Flat(At(two_, 24, 18, 44, 6), color); float h2 = 34;
        Word(At(two_, 24, h2, second - 48, 38), chapter.head, TextNote, color, thick: true, dark: false); h2 += 46;
        foreach (var (text, job) in after) { var p = HelpLay(text, job, second - 48, 28, false); HelpDraw(two_, p, 24, h2); h2 += p.high + 10; }
        h2 += 10;
        back1.rectTransform.sizeDelta = new Vector2(first, two ? Mathf.Max(h1, end - y) : h1); back2.rectTransform.sizeDelta = new Vector2(second, Mathf.Max(h2, end - top2));
        float over = Mathf.Max(y + h1, top2 + h2) - at + 4; if (over > 0) helpSpill.Add($"{card.title} {part.title}: {over:0} too high");

        if (card.parts.Count > 0) HelpSmall(on, card, UnderTabs + high + 16);
        HelpTerms(on, card, part.job);
    }

    /// <summary>The small cards: the special cases, and the entry itself while one of them is shown.</summary>
    void HelpSmall(RectTransform on, HelpCard card, float y)
    {
        var shown = Enumerable.Range(0, card.parts.Count + 1).Where(n => n != helpPart).ToList(); int places_ = Mathf.Max(2, shown.Count); float w = (CardWide - (places_ - 1) * 20) / places_;
        for (int i = 0; i < shown.Count; i++)
        {
            int n = shown[i]; var part = n > 0 ? card.parts[n - 1] : card.main; var r = At(on, CardLeft + i * (w + 20), y, w, SmallHigh); places["part" + n] = r;
            Flat(r, Color.white).Round(CornerL);
            Word(At(r, 22, 14, w - 40, 44), n > 0 ? part.title : card.title, TextNote, Ink, thick: true, dark: false);
            var say = HelpLay(n > 0 ? part.line : part.effect.Count > 0 ? part.effect[0].text : "", part.job, w - 40, 23, false); HelpDraw(r, say, 22, 68); if (68 + say.high > SmallHigh) helpSpill.Add($"small card {part.title}: too high");
            OnTap(Flat(At(r, 0, 0, w, SmallHigh), Clear), () => HelpGo(helpAt, helpEntry, n, false));
        }
    }

    /// <summary>Every explained word of the card, each in a box; a tap opens the entry of that name.</summary>
    void HelpTerms(RectTransform on, HelpCard card, Job job)
    {
        var marks = helpWords.ToList(); var view = At(on, TermLeft, UnderTabs, TermWide, PageHigh); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["helpterms"] = view;
        var long_ = At(view, 0, 0, TermWide, PageHigh); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped;
        float y = 0; int shown = 0;
        // The boxes share the height of the column, so that it is filled.
        int boxes = marks.Count(m => Glossary.Of(m) is { } g && !string.Equals(g.name, card.title, StringComparison.OrdinalIgnoreCase)); float share = (PageHigh - 14 * (Math.Max(2, boxes) - 1)) / Math.Max(2, boxes);
        foreach (string mark in marks)
        {
            var e = Glossary.Of(mark); if (e == null || string.Equals(e.name, card.title, StringComparison.OrdinalIgnoreCase)) continue;
            var color = OnPaper(e.color); var r = At(long_, 0, y, TermWide, SmallHigh); var plate = Flat(At(r, 0, 0, TermWide, SmallHigh), Color.white).Round(CornerS); Flat(At(r, 12, 0, TermWide - 24, 5), color);
            var name = Word(At(r, 26, 16, TermWide - 52, 42), e.name, TextNote, color, thick: true, dark: false);
            var say = HelpLay(e.text, job, TermWide - 52, 25, false); HelpDraw(r, say, 26, 64); float h = Mathf.Max(Mathf.Max(SmallHigh, share), 64 + say.high + 18);
            r.sizeDelta = plate.rectTransform.sizeDelta = new Vector2(TermWide, h);
            var (c, k) = HelpFind(e.name);
            if (k >= 0) { Flat(At(r, 26, 54, Mathf.Min(TermWide - 52, Wide(e.name, 30)), 3), color); places["term" + shown] = r; var tap = Flat(At(r, 0, 0, TermWide, h), Clear); OnTap(tap, () => HelpGo(c, k, 0, false)); tap.GetComponent<Tap>().late = true; }
            y += h + 14; shown++;
        }
        long_.sizeDelta = new Vector2(TermWide, Mathf.Max(PageHigh, y - 14));
    }

    /// <summary>The entry of this name: category and number in it, or -1.</summary>
    (int chapter, int entry) HelpFind(string name)
    {
        for (int c = 0; c < HelpBook.Count; c++) { int k = HelpBook[c].cards.FindIndex(x => string.Equals(x.title, name, StringComparison.OrdinalIgnoreCase)); if (k >= 0) return (c, k); }
        return (-1, -1);
    }

    /// <summary>The sign in a diamond of the category's colour.</summary>
    void HelpBadge(RectTransform on, float x, float y, float s, string sign, Color c)
    {
        Flat(At(on, x, y, s, s), c).Cut(s / 2); if (sign != "") Sign(At(on, x + s * .27f, y + s * .27f, s * .46f, s * .46f), sign, Color.white);
    }

    /// <summary>Breaks a line with its marks into rows, in the colours for white. thick: all of it in the heavy letters.</summary>
    Passage HelpLay(string line, Job job, float w, float size, bool thick)
    {
        size = Sized(size); var p = Passage.Lay(line, Kit.Of(job), w, size, thick ? (c, _, s) => ruler(c, true, s) : ruler);
        for (int i = 0; i < p.runs.Count; i++) { var run = p.runs[i]; run.color = OnPaper(run.color); run.bold |= thick; p.runs[i] = run; }
        return p;
    }

    /// <summary>Draws it, with a line under every explained word, and notes the words.</summary>
    void HelpDraw(RectTransform on, Passage p, float x, float y)
    {
        foreach (bool thick in new[] { false, true }) { var t = At(on, x, y, p.wide, p.high); var prose = t.gameObject.AddComponent<Prose>(); prose.Say(p, thick ? heavy : plain, thick); prose.raycastTarget = false; }
        foreach (var spot in p.spots)
        {
            Flat(At(on, x + spot.at.x, y + spot.line + p.size * .14f, spot.at.width, 3), OnPaper(spot.color));
            if (!helpWords.Any(w => Glossary.Head(w) == Glossary.Head(spot.id))) helpWords.Add(spot.id);
        }
    }

    /// <summary>The colours of the words are made for dark cards. On white: the plain ones dark, the others deeper.</summary>
    static Color OnPaper(Color c)
    {
        float most = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), least = Mathf.Min(c.r, Mathf.Min(c.g, c.b)); if (most - least < .15f) return Ink;
        var d = new Color(c.r - least * .7f, c.g - least * .7f, c.b - least * .7f); float k = Mathf.Min(1, .34f / (.3f * d.r + .59f * d.g + .11f * d.b)); return new Color(d.r * k, d.g * k, d.b * k);
    }

    /// <summary>Every picture: a newly chosen card comes in. A book that was closed opens at its first card.</summary>
    void Helping()
    {
        if (help && !help.gameObject.activeSelf && (helpAt, helpEntry, helpPart) != (0, 0, 0)) { rail = null; helpAt = 0; HelpGo(0, 0, 0, true); }
        if (helpFade && helpFade.alpha < 1) helpFade.alpha = Mathf.MoveTowards(helpFade.alpha, 1, Tick * 5);
    }

    // ---------------------------------------------------------------- the file

    static List<HelpChapter> ReadHelp(string text)
    {
        var book = new List<HelpChapter>(); HelpChapter chapter = null; HelpCard card = null; HelpPart part = null;
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim(), rest = line.Length > 2 ? line.Substring(2).Trim() : "";
            if (line.StartsWith("### "))
            {
                var head = line.Substring(4).Split('|'); if (card == null) continue;
                part = new HelpPart { title = head[0].Trim(), job = head.Length > 1 && Enum.TryParse(head[1].Trim(), out Job whose) ? whose : Job.Warrior }; card.parts.Add(part);
            }
            else if (line.StartsWith("## "))
            {
                if (chapter == null) continue; int bar = line.IndexOf('|');
                card = new HelpCard { title = line.Substring(3, (bar < 0 ? line.Length : bar) - 3).Trim(), sign = bar < 0 ? "" : line.Substring(bar + 1).Trim() }; part = card.main; chapter.cards.Add(card);
            }
            else if (line.StartsWith("# "))
            {
                int gap = rest.IndexOf(' ');
                chapter = new HelpChapter { id = gap < 0 ? rest : rest.Substring(0, gap), title = gap < 0 ? rest : rest.Substring(gap + 1).Trim() }; card = null; part = null; book.Add(chapter);
            }
            else if (line.StartsWith("& "))
            {
                if (chapter == null) continue; var of = rest.Split('|'); chapter.head = of.Length > 1 ? of[1].Trim() : "";
                chapter.fields.AddRange(of[0].Split(',').Select(f => f.Trim()).Where(f => f != ""));
            }
            else if (card == null) continue;
            else if (line.StartsWith("+ ")) { int colon = rest.IndexOf(':'); if (colon > 0) part.chips.Add((rest.Substring(0, colon).Trim(), rest.Substring(colon + 1).Trim())); }
            else if (line.StartsWith("= ")) part.effect.Add(Of(rest, part.job));
            else if (line.StartsWith("- ")) part.block.Add(Of(rest, part.job));
            else if (line.StartsWith("! ")) part.tip = rest;
            else if (line.StartsWith("~ ")) part.line = rest;
            else if (line.StartsWith("^ ")) card.covers.AddRange(rest.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
        book.RemoveAll(c => c.cards.Count == 0); return book;
        static (string, Job) Of(string line, Job job) { int bar = line.IndexOf("| ", StringComparison.Ordinal); return bar > 0 && Enum.TryParse(line.Substring(0, bar), out Job other) ? (line.Substring(bar + 2), other) : (line, job); }
    }
}
