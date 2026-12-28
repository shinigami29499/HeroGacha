using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The help book, one page: at the left the categories, the open one with its entries; in the middle the chosen entry as a card; at the right every explained word of that card.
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

    List<HelpChapter> helpBook; int helpAt, helpEntry, helpPart; bool helpFolded;          // part: 0 the entry itself

    /// <summary>All categories, read once. None: there is no help book, and no way to it is to be shown.</summary>
    List<HelpChapter> HelpBook => helpBook ??= ReadHelp(Resources.Load<TextAsset>("help") is { } file ? file.text : "");

    // ---------------------------------------------------------------- the page

    const float HelpTop = 136, HelpHigh = 922, TreeRow = 120, TreeWide = 400, CardLeft = 470, CardWide = 960, SmallHigh = 144, TermLeft = 1462, TermWide = 418;
    const float TreeTop = 144;          // the list begins under the back button's area of a touch, which reaches to 144
    bool HelpWay => HelpBook.Count > 0;

    RectTransform help, helpBack, helpBody; CanvasGroup helpFade; ScrollRect rail; GameObject railUp, railDown; (Vector2, float) helpBuilt; string helpFrom = "pause";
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
        float y = -row.anchoredPosition.y, most = one.rail.content.sizeDelta.y - HelpHigh + 22; one.rail.content.anchoredPosition = new Vector2(0, Mathf.Clamp(y - 390, 0, Mathf.Max(0, most)));
    }

    /// <summary>What of the game no entry explains: a sign, a reaction, a word, a number, a floor marker, a class, a weather, a tab of the playground, or a button out of those given (the places of the pages);
    /// and every field an entry or a special case is missing. So a new thing without help is found. Heroes that are not in the game yet, and what only they give, are left out; so are the ways back and the book itself.</summary>
    public static List<string> HelpGaps()
    {
        var known = new HashSet<string>(); foreach (var c in one.HelpBook) foreach (var card in c.cards) known.UnionWith(card.covers);
        var need = new List<string>();
        foreach (var x in Enum.GetValues(typeof(Fighter.Mark))) if (x is not (Fighter.Mark.Song or Fighter.Mark.Blessing or Fighter.Mark.Wall)) need.Add("mark:" + x);
        foreach (var x in Enum.GetValues(typeof(Fighter.Reaction))) if ((Fighter.Reaction)x != Fighter.Reaction.None) need.Add("reaction:" + x);
        foreach (var f in typeof(Texts).GetFields()) if (f.IsLiteral && f.FieldType == typeof(string) && f.Name != "Letters") need.Add("word:" + f.Name);
        foreach (var x in Enum.GetValues(typeof(Texts.Kind))) if ((Texts.Kind)x != Texts.Kind.Word) need.Add("number:" + x);
        foreach (var x in Enum.GetValues(typeof(Areas.Kind))) need.Add("area:" + x);
        foreach (var x in Enum.GetValues(typeof(Job))) if ((Job)x is not (Job.Mage or Job.Supporter)) need.Add("job:" + x);
        foreach (var x in Weather.Names) need.Add("weather:" + x);
        foreach (var x in Enum.GetValues(typeof(Playground.Group))) need.Add("play:" + x);
        foreach (string place in one.places.Keys)
        {
            string name = place.Split(':')[0].TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
            foreach (var job in Enum.GetNames(typeof(Job))) if (name.EndsWith(job)) name = name.Substring(0, name.Length - job.Length);
            if (name.EndsWith("Update")) name = "Update";
            if (!name.StartsWith("help") && name is not ("chapter" or "entry" or "part" or "term" or "back") && !need.Contains("place:" + name)) need.Add("place:" + name);
        }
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

    /// <summary>The way from the page of a hero: a round button left of the team positions.</summary>
    void HelpButton(RectTransform all) { var r = At(all, 1386, 28, 64, 64); Flat(r, Color.white).Capsule(32); Flat(At(r, 0, 0, 64, 64), Hair).Capsule(32).Line(1.5f); Word(At(r, 0, 0, 64, 64), "?", 34, Fire, TextAnchor.MiddleCenter, true, false); var tap = At(r, -60, -28, 144, 144); places["helphero"] = tap; OnTap(Flat(tap, Clear), () => Open("help")); }

    void Help()
    {
        var size = (((RectTransform)pages).rect.size, pages.GetComponent<Canvas>().scaleFactor); if (help && helpBuilt == size || !HelpWay) return; Forget("help", ref help); helpBuilt = size; ruler = Prose.Ruler(plain, heavy, size.scaleFactor);
        var all = Hall("Help", out help); helpBack = Header(all, "helpback", "Help", HelpUp); var way = helpBack.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, 144); places["helpbackarea"] = (RectTransform)way.transform; helpBody = At(all, 0, 0, 1920, 1080); HelpGo(helpAt, helpEntry, helpPart, true);
    }

    /// <summary>Makes the area of a touch larger than what is drawn: from so far left of its button and above it, so wide and so high.</summary>
    static void Reach(Tap tap, float left, float up, float w, float h) { var r = (RectTransform)tap.transform; r.anchoredPosition = new Vector2(-left, up); r.sizeDelta = new Vector2(w, h); }

    /// <summary>Only for checks: how many points of the screen one unit of the pages has.</summary>
    public static float Unit => one.pages.GetComponent<Canvas>().scaleFactor;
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
        if (helpAt != was) { if (!helpFolded && was < helpAt && rail) off -= HelpBook[was].cards.Count * TreeRow; helpFolded = false; }          // the entries above the tapped category are gone
        foreach (Transform old in helpBody) Destroy(old.gameObject); var on = At(helpBody, 0, 0, 1920, 1080); helpFade = on.gameObject.AddComponent<CanvasGroup>(); helpFade.alpha = now ? 1 : 0;
        HelpTree(on, off); HelpShowCard(on);
    }

    // ---------------------------------------------------------------- the list at the left

    void HelpTree(RectTransform on, float off)
    {
        var chapter = HelpBook[helpAt]; int entries = helpFolded ? 0 : chapter.cards.Count, rows = HelpBook.Count + entries, chosen = helpAt + (helpFolded ? 0 : 1 + helpEntry);
        // A row that is wholly in sight stays where it is, so that the list does not jump under the finger.
        if (chosen * TreeRow < off) off = chosen * TreeRow; else if ((chosen + 1) * TreeRow > off + HelpHigh - 22) off = (chosen + 1) * TreeRow - HelpHigh + 22;
        float view_ = HelpHigh - 22, long_ = Mathf.Max(view_, rows * TreeRow); off = Mathf.Clamp(off, 0, long_ - view_);
        var view = At(on, 40, TreeTop, TreeWide, view_); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["helprail"] = view;
        var list = At(view, 0, 0, TreeWide, long_); rail = view.gameObject.AddComponent<ScrollRect>(); rail.content = list; rail.viewport = view; rail.horizontal = false; rail.scrollSensitivity = 40; rail.movementType = ScrollRect.MovementType.Clamped; list.anchoredPosition = new Vector2(0, off);
        int row = 0;
        for (int i = 0; i < HelpBook.Count; i++)
        {
            int c = i; var one_ = HelpBook[i]; bool open = i == helpAt && !helpFolded;
            var r = TreeItem(list, row++, 0, false, "chapter" + i, () => { if (c != helpAt) HelpGo(c, 0, 0, false); else { helpFolded = !helpFolded; HelpGo(c, helpEntry, helpPart, false); } });
            HelpBadge(r, 14, 26, 60, one_.cards[0].sign, HelpColor(i)); Word(At(r, 86, 0, TreeWide - 150, TreeRow - 8), one_.title, 30, Ink, thick: true, dark: false);
            Word(At(r, TreeWide - 100, 0, 40, TreeRow - 8), one_.cards.Count.ToString(), 24, Lead, TextAnchor.MiddleRight, dark: false); Chevron(r, TreeWide - 30, (TreeRow - 8) / 2, open, Lead);
            if (!open) continue;
            for (int k = 0; k < one_.cards.Count; k++)
            {
                int e = k; bool picked = k == helpEntry;
                var item = TreeItem(list, row++, 40, picked, "entry" + k, () => { if (e != helpEntry || helpPart != 0) HelpGo(helpAt, e, 0, false); });
                if (picked) Flat(At(item, 0, 12, 8, TreeRow - 32), Fire);
                Word(At(item, 30, 0, TreeWide - 70, TreeRow - 8), one_.cards[k].title, 30, picked ? Color.white : Ink, thick: true, dark: false);
            }
        }
        railUp = More(on, 190, TreeTop - 36, 1); railDown = More(on, 190, TreeTop + view_ + 4, -1); Railing();          // above and below the list, over no row
    }

    /// <summary>One row of the list: its plate, the whole row a button. Returns the plate.</summary>
    RectTransform TreeItem(RectTransform list, int row, float indent, bool picked, string place, Action act)
    {
        var r = At(list, 0, row * TreeRow, TreeWide, TreeRow); places[place] = r; var plate = At(r, indent, 4, TreeWide - indent, TreeRow - 8);
        Flat(plate, picked ? Ink : Color.white).Round(12); if (!picked) Flat(At(plate, 0, 0, TreeWide - indent, TreeRow - 8), Hair).Round(12).Line(1.5f);
        var tap = Flat(At(r, indent, 0, TreeWide - indent, TreeRow), Clear); OnTap(tap, act); tap.GetComponent<Tap>().late = true; return plate;
    }

    /// <summary>A small arrow head, pointing down (open) or right.</summary>
    void Chevron(RectTransform on, float x, float y, bool open, Color c)
    {
        var r = At(on, x, y, 0, 0);
        foreach (int side in new[] { -1, 1 }) { var bar = Box(r, Mid, open ? side * 5 : 0, open ? 0 : side * 5, 16, 4); bar.localRotation = Quaternion.Euler(0, 0, open ? side * 45 : -side * 45); Flat(bar, c).Round(2); }
    }

    /// <summary>The sign that the list goes on: a small dark plate with an arrow head, up (1) or down (-1). A finger goes through it.</summary>
    GameObject More(RectTransform on, float x, float y, int way)
    {
        var r = At(on, x, y, 100, 34); Flat(r, A(Ink, .9f)).Capsule(17); foreach (int side in new[] { -1, 1 }) { var bar = Box(r, Mid, side * 8, 0, 22, 6); bar.localRotation = Quaternion.Euler(0, 0, -side * way * 35); Flat(bar, Color.white).Round(3); }
        return r.gameObject;
    }

    void Railing()
    {
        if (!rail) return; float y = rail.content.anchoredPosition.y; railUp.SetActive(y > 2); railDown.SetActive(y < rail.content.sizeDelta.y - HelpHigh + 20);
    }

    // ---------------------------------------------------------------- the card

    /// <summary>The chosen entry, or one of its special cases, in the lit place; the others of them small below; the explained words beside it.</summary>
    void HelpShowCard(RectTransform on)
    {
        var chapter = HelpBook[helpAt]; var card = HelpOpen; var color = HelpColor(helpAt); var main = card.main; var part = helpPart > 0 ? card.parts[helpPart - 1] : main;
        float high = card.parts.Count > 0 ? HelpHigh - SmallHigh - 20 : HelpHigh; helpSpill.Clear(); helpWords.Clear();
        var r = At(on, CardLeft, HelpTop, CardWide, high); Flat(At(r, -4, 6, CardWide + 8, high + 8), A(Fire, .45f)).Round(18).Soft(26); Flat(At(r, -4, -4, CardWide + 8, high + 8), Fire).Round(18); Flat(At(r, 2, 2, CardWide - 4, high - 4), Color.white).Round(15);
        HelpBadge(r, 32, 28, 96, card.sign, color); Word(At(r, 154, 46, CardWide - 180, 62), helpPart > 0 ? card.title + ": " + part.title : card.title, 50, Ink, thick: true, dark: false);

        // the chips: every one of the category, the special case's own before the entry's
        float x = 32, y = 146;
        foreach (string field in chapter.fields)
        {
            var found = part.chips.Where(c => c.label == field).Concat(main.chips.Where(c => c.label == field)).FirstOrDefault(); string value = found.value ?? "Nothing special";
            float label = Wide(field, 23), room = CardWide - 64 - label - 48; var chip = At(r, x, y, 10, 58); var back = Flat(At(chip, 0, 0, 10, 58), Paper).Round(10);
            var words = HelpLay(value, part.job, room, 28, true); float w = label + 12 + words.wide + 36;
            if (x > 32 && x + w > CardWide - 32) { x = 32; y += 68; chip.anchoredPosition = new Vector2(x, -y); }
            Word(At(chip, 18, 0, label + 4, 58), field, 23, Lead, dark: false); HelpDraw(chip, words, 18 + label + 12, (58 - words.high) / 2);
            back.rectTransform.sizeDelta = new Vector2(w, 58); x += w + 14;
        }
        y += 80;

        // the effect, one to a line
        foreach (var (text, job) in part.effect) { var p = HelpLay(text, job, CardWide - 68, 36, true); HelpDraw(r, p, 34, y); y += p.high + 4; }
        y += 16; Flat(At(r, 34, y, CardWide - 68, 2), Hair); Flat(At(r, 34, y - 2, 44, 6), color); y += 16;
        Word(At(r, 34, y, 500, 40), chapter.head, 27, color, thick: true, dark: false); y += 48;
        foreach (var (text, job) in part.block.Count > 0 ? part.block : main.block) { var p = HelpLay(text, job, CardWide - 68, 31, false); HelpDraw(r, p, 34, y); y += p.high + 4; }

        // the tip stands at the lower edge
        string tip = part.tip != "" ? part.tip : main.tip; var say = HelpLay(tip == "" ? "Nothing special" : tip, part.job, CardWide - 48 - 140, 29, false); float low = Mathf.Max(72, say.high + 24), at = high - 20 - low;
        var box = At(r, 24, at, CardWide - 48, low); Flat(box, new Color(1, .945f, .902f)).Round(12); Word(At(box, 22, 0, 90, low), "Tip", 28, new Color(.70f, .33f, .04f), thick: true, dark: false); HelpDraw(box, say, 116, (low - say.high) / 2);
        if (y > at - 4) helpSpill.Add($"{card.title} {part.title}: {y - at + 4:0} too high");

        if (card.parts.Count > 0) HelpSmall(on, card, HelpTop + high + 20);
        HelpTerms(on, card, part.job);
    }

    /// <summary>The small cards: the special cases, and the entry itself while one of them is shown.</summary>
    void HelpSmall(RectTransform on, HelpCard card, float y)
    {
        var shown = Enumerable.Range(0, card.parts.Count + 1).Where(n => n != helpPart).ToList(); int places_ = Mathf.Max(3, shown.Count); float w = (CardWide - (places_ - 1) * 20) / places_;
        for (int i = 0; i < shown.Count; i++)
        {
            int n = shown[i]; var part = n > 0 ? card.parts[n - 1] : card.main; var r = At(on, CardLeft + i * (w + 20), y, w, SmallHigh); places["part" + n] = r;
            Flat(r, Color.white).Round(14); Flat(At(r, 0, 0, w, SmallHigh), Hair).Round(14).Line(1.5f);
            Word(At(r, 22, 14, w - 60, 44), n > 0 ? part.title : card.title, 30, Ink, thick: true, dark: false); Chevron(r, w - 26, 36, false, Lead);
            var say = HelpLay(n > 0 ? part.line : part.effect.Count > 0 ? part.effect[0].text : "", part.job, w - 40, 23, false); HelpDraw(r, say, 22, 68); if (68 + say.high > SmallHigh) helpSpill.Add($"small card {part.title}: too high");
            OnTap(Flat(At(r, 0, 0, w, SmallHigh), Clear), () => HelpGo(helpAt, helpEntry, n, false));
        }
    }

    /// <summary>Every explained word of the card, each in a box; a tap opens the entry of that name.</summary>
    void HelpTerms(RectTransform on, HelpCard card, Job job)
    {
        var marks = helpWords.ToList(); var view = At(on, TermLeft, HelpTop - 4, TermWide, HelpHigh + 8); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["helpterms"] = view;
        var long_ = At(view, 0, 0, TermWide, HelpHigh); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped;
        float y = 4; int shown = 0;
        foreach (string mark in marks)
        {
            var e = Glossary.Of(mark); if (e == null || string.Equals(e.name, card.title, StringComparison.OrdinalIgnoreCase)) continue;
            var color = OnPaper(e.color); var r = At(long_, 0, y, TermWide, SmallHigh); var plate = Flat(At(r, 0, 0, TermWide, SmallHigh), Color.white).Round(12); Flat(At(r, 12, 0, TermWide - 24, 5), color);
            Word(At(r, 26, 16, TermWide - 80, 42), e.name, 30, color, thick: true, dark: false);
            var say = HelpLay(e.text, job, TermWide - 52, 25, false); HelpDraw(r, say, 26, 64); float h = Mathf.Max(SmallHigh, 64 + say.high + 18);
            r.sizeDelta = plate.rectTransform.sizeDelta = new Vector2(TermWide, h);
            var (c, k) = HelpFind(e.name);
            if (k >= 0) { Chevron(r, TermWide - 28, 36, false, Lead); places["term" + shown] = r; var tap = Flat(At(r, 0, 0, TermWide, h), Clear); OnTap(tap, () => HelpGo(c, k, 0, false)); tap.GetComponent<Tap>().late = true; }
            y += h + 14; shown++;
        }
        long_.sizeDelta = new Vector2(TermWide, Mathf.Max(HelpHigh + 8, y + 8));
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
        var p = Passage.Lay(line, Kit.Of(job), w, size, thick ? (c, _, s) => ruler(c, true, s) : ruler);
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
        if (help && !help.gameObject.activeSelf && (helpAt, helpEntry, helpPart, helpFolded) != (0, 0, 0, false)) { rail = null; helpAt = 0; helpFolded = false; HelpGo(0, 0, 0, true); }
        Railing(); if (helpFade && helpFade.alpha < 1) helpFade.alpha = Mathf.MoveTowards(helpFade.alpha, 1, Tick * 5);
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
