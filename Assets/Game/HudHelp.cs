using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The help book. Three pages: all categories, the entries of one category, one entry; an answer is at most two taps from the first one. The pattern and the order stand in Design/WORDS.md, "Help book".
/// What it says comes from Resources/help.txt:
/// "# classes Classes" starts a category (id, title), "> Who is on the field" is its line,
/// "## Warrior | warrior" an entry (name and a sign of Hud.Names, the sign may be missing), "= One sentence." its short answer,
/// "- One fact." a fact, "! What to do." the tip, "### Lin" a part that holds only for one class or hero; facts after it belong to the part, and "### Lin | Warrior" takes their numbers from that class,
/// "^ place:pause mark:Burn" what of the game the entry explains (HelpGaps looks for what no entry names),
/// "% Warrior 1" is the text of that skill as the hero page shows it (4: the passive of the class), so that no skill is written twice.
/// Sentences, facts and tips may hold the marks of the skill texts ([stun:Stuns], @domestun); every other line is passed over.
/// A category without an entry is left out.</summary>
public partial class Hud
{
    class HelpChapter { public string id, title, about = ""; public readonly List<HelpCard> cards = new(); }
    class HelpPart { public string title = ""; public Job job = Job.Warrior; public readonly List<(string text, Job job)> lines = new(); }
    class HelpCard { public string title, sign, short_ = "", tip = ""; public readonly List<HelpPart> parts = new() { new() }; public readonly List<string> covers = new(); }

    List<HelpChapter> helpBook; int helpAt, helpEntry, helpView;          // view: 0 the categories, 1 the entries of one, 2 one entry

    /// <summary>All categories, read once. None: there is no help book, and no way to it is to be shown.</summary>
    List<HelpChapter> HelpBook => helpBook ??= ReadHelp(Resources.Load<TextAsset>("help") is { } file ? file.text : "");

    // ---------------------------------------------------------------- the pages

    static readonly Rect HelpRoom = new(476, 128, 1394, 952);          // beside the list at the left; what can be dragged reaches to the lower edge
    bool HelpWay => HelpBook.Count > 0;

    RectTransform help, helpBack, helpBody; CanvasGroup helpFade; ScrollRect rail; GameObject railUp, railDown; string railOf; (Vector2, float) helpBuilt; string helpFrom = "pause";
    /// <summary>One colour for each category, so that a player knows where he is.</summary>
    static readonly Color[] HelpColors = { new(1, .50f, .13f), new(.18f, .50f, .77f), new(.75f, .33f, .10f), new(.20f, .55f, .35f), new(.16f, .55f, .60f), new(.48f, .24f, .75f), new(.71f, .20f, .17f), new(.62f, .45f, .08f), new(.33f, .38f, .52f), new(.12f, .50f, .46f), new(.60f, .24f, .48f), new(.36f, .45f, .12f), new(.24f, .29f, .66f) };
    Color HelpColor(int chapter) => HelpColors[chapter % HelpColors.Length];

    /// <summary>Only for checks: how many categories, which one is open, its title and how many entries it has.</summary>
    public static (int chapters, int at, string title, int cards) Helped => one.HelpBook.Count == 0 ? default : (one.HelpBook.Count, one.helpAt, one.HelpBook[one.helpAt].title, one.HelpBook[one.helpAt].cards.Count);
    /// <summary>Only for checks: which of the three pages is shown, and the name of the open entry.</summary>
    public static (int view, string entry) HelpShown => (one.helpView, one.helpView == 2 ? one.HelpBook[one.helpAt].cards[one.helpEntry].title : "");
    /// <summary>Only for checks: every text of the page that is wider or higher than its room.</summary>
    public static List<string> HelpCut()
    {
        var cut = new List<string>(); if (!one.help) return cut;
        foreach (var t in one.help.GetComponentsInChildren<Text>()) { var room = t.rectTransform.rect; if (t.horizontalOverflow == HorizontalWrapMode.Overflow ? t.preferredWidth > room.width + 1 : t.preferredHeight > room.height + 1) cut.Add(t.text); }
        return cut;
    }

    /// <summary>What of the game no entry explains: a sign, a reaction, a word, a number, a floor marker, a class, a weather, a tab of the playground, a skill, or a button out of those given (the places of the pages).
    /// So a new thing without help is found. Heroes that are not in the game yet, and what only they give, are left out; so are the ways back and the book itself.</summary>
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
        foreach (var job in Everybody()) { var k = Kit.Of(job); for (int n = 0; n < k.skills.Length; n++) need.Add($"skill:{job}:{n}"); if (k.Own != null) need.Add($"skill:{job}:4"); }
        foreach (string place in one.places.Keys)
        {
            string name = place.Split(':')[0].TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
            foreach (var job in Enum.GetNames(typeof(Job))) if (name.EndsWith(job)) name = name.Substring(0, name.Length - job.Length);
            if (name.EndsWith("Update")) name = "Update";
            if (!name.StartsWith("help") && name is not ("chapter" or "entry" or "back") && !need.Contains("place:" + name)) need.Add("place:" + name);
        }
        need.RemoveAll(known.Contains); return need;
    }

    /// <summary>The way from the page of a hero: a round button left of the team positions.</summary>
    void HelpButton(RectTransform all) { var r = At(all, 1386, 28, 64, 64); Flat(r, Color.white).Capsule(32); Flat(At(r, 0, 0, 64, 64), Hair).Capsule(32).Line(1.5f); Word(At(r, 0, 0, 64, 64), "?", 34, Fire, TextAnchor.MiddleCenter, true, false); var tap = At(r, -60, -28, 144, 144); places["helphero"] = tap; OnTap(Flat(tap, Clear), () => Open("help")); }

    void Help()
    {
        var size = (((RectTransform)pages).rect.size, pages.GetComponent<Canvas>().scaleFactor); if (help && helpBuilt == size || !HelpWay) return; Forget("help", ref help); helpBuilt = size; ruler = Prose.Ruler(plain, heavy, size.scaleFactor);
        var all = Hall("Help", out help); helpBack = Header(all, "helpback", "Help", HelpUp); var way = helpBack.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, 144); places["helpbackarea"] = (RectTransform)way.transform; helpBody = At(all, 0, 0, 1920, 1080); HelpGo(helpView, helpAt, helpEntry, true);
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

    /// <summary>One page back; from the categories out of the book.</summary>
    void HelpUp() { if (helpView == 0) Open(helpFrom); else HelpGo(helpView - 1, helpAt, 0, false); }

    /// <summary>Another page of the book: it comes softly (now: at once, with the whole page).</summary>
    void HelpGo(int view, int chapter, int entry, bool now)
    {
        helpView = view; helpAt = Math.Clamp(chapter, 0, HelpBook.Count - 1); helpEntry = Math.Clamp(entry, 0, HelpBook[helpAt].cards.Count - 1);
        foreach (Transform old in helpBody) Destroy(old.gameObject); var on = At(helpBody, 0, 0, 1920, 1080); helpFade = on.gameObject.AddComponent<CanvasGroup>(); helpFade.alpha = now ? 1 : 0;
        if (view == 0) HelpStart(on); else if (view == 1) HelpList(on); else HelpOne(on);
    }

    /// <summary>A white plate with its shadow, the whole of it a button if act is given.</summary>
    RectTransform HelpPlate(RectTransform on, float x, float y, float w, float h, Action act = null, string place = null)
    {
        var r = At(on, x, y, w, h); Flat(At(r, 0, 5, w, h), new Color(.1f, .1f, .18f, .16f)).Round(14).Soft(22); Flat(At(r, 0, 0, w, h), Color.white).Round(14);
        if (act != null) OnTap(Flat(At(r, 0, 0, w, h), Clear), act); if (place != null) places[place] = r; return r;
    }
    /// <summary>The sign in a diamond of the category's colour.</summary>
    void HelpBadge(RectTransform on, float x, float y, float s, string sign, Color c)
    {
        Flat(At(on, x, y, s, s), c).Cut(s / 2); if (sign != "") Sign(At(on, x + s * .27f, y + s * .27f, s * .46f, s * .46f), sign, Color.white);
    }
    /// <summary>Text with the colours of its words, on white. Returns its height.</summary>
    float HelpText(RectTransform on, string line, Job job, float x, float y, float w, int size)
    {
        var p = Passage.Lay(line, Kit.Of(job), w, size, ruler, flat: true); for (int i = 0; i < p.runs.Count; i++) { var run = p.runs[i]; run.color = OnPaper(run.color); p.runs[i] = run; }
        foreach (bool thick in new[] { false, true }) { var t = At(on, x, y, p.wide, p.high); var prose = t.gameObject.AddComponent<Prose>(); prose.Say(p, thick ? heavy : plain, thick); prose.raycastTarget = false; }
        return p.high;
    }
    string HelpNames(HelpChapter c) => string.Join(", ", c.cards.ConvertAll(x => x.title));

    /// <summary>The first page: what a new player needs first as a wide strip, the other categories below it, four in a row, each with the names of its entries.</summary>
    void HelpStart(RectTransform on)
    {
        var first = HelpBook[0]; var r = HelpPlate(on, 50, 144, 1820, 144, () => HelpGo(1, 0, 0, false), "chapter0"); HelpBadge(r, 24, 28, 88, first.cards[0].sign, HelpColor(0));
        Word(At(r, 136, 28, 480, 48), first.title, 38, Ink, thick: true, dark: false); Word(At(r, 136, 78, 480, 36), first.about, 26, Lead, dark: false); Word(At(r, 640, 48, 1150, 48), HelpNames(first), 30, Ink, dark: false);
        int rows = (HelpBook.Count + 2) / 4; float w = 440, h = Mathf.Min(398, (760 - (rows - 1) * 20) / Mathf.Max(1, rows));
        for (int i = 1; i < HelpBook.Count; i++)
        {
            int k = i; var c = HelpBook[i]; var tile = HelpPlate(on, 50 + (i - 1) % 4 * (w + 20), 304 + (i - 1) / 4 * (h + 20), w, h, () => HelpGo(1, k, 0, false), "chapter" + i); if (h < 300)
            {
                // Three rows: a smaller sign, and no names of the entries.
                HelpBadge(tile, w / 2 - 48, 14, 96, c.cards[0].sign, HelpColor(i));
                Word(At(tile, 12, 122, w - 24, 48), c.title, 36, Ink, TextAnchor.MiddleCenter, true, false); Word(At(tile, 12, 174, w - 24, 32), c.about, 24, Lead, TextAnchor.MiddleCenter, dark: false); Flat(At(tile, 60, h - 22, w - 120, 3), HelpColor(i)); continue;
            }
            HelpBadge(tile, w / 2 - 64, 16, 128, c.cards[0].sign, HelpColor(i));
            Word(At(tile, 12, 150, w - 24, 48), c.title, 38, Ink, TextAnchor.MiddleCenter, true, false); Word(At(tile, 12, 198, w - 24, 32), c.about, 24, Lead, TextAnchor.MiddleCenter, dark: false);
            Flat(At(tile, 60, 238, w - 120, 3), HelpColor(i)); Word(At(tile, 16, 248, w - 32, h - 254), HelpNames(c), 28, Ink, TextAnchor.MiddleCenter, dark: false, wrap: true);
        }
    }

    const float RailTop = 144, RailStep = 144, RailHigh = 896;          // a row is as high as a finger needs (48 dp)

    /// <summary>The list at the left: the categories, or the entries of the open one. The chosen one is filled with its colour and is wholly in sight; a longer list is pushed up and down, with a sign where there is more.</summary>
    void HelpRail(RectTransform on, int count, int at, string place, Func<int, string> name, Color color, Action<int> pick)
    {
        string of = place == "chapter" ? place : place + helpAt; float off = rail && of == railOf ? rail.content.anchoredPosition.y : 0; railOf = of;
        // A row that is wholly in sight stays where it is, so that the list does not jump under the finger.
        if (at * RailStep < off) off = at * RailStep; else if ((at + 1) * RailStep > off + RailHigh) off = (at + 1) * RailStep - RailHigh;
        float long_ = Mathf.Max(RailHigh, count * RailStep); off = Mathf.Clamp(off, 0, long_ - RailHigh);
        var view = At(on, 50, RailTop, 390, RailHigh); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["helprail"] = view;
        var list = At(view, 0, 0, 390, long_); rail = view.gameObject.AddComponent<ScrollRect>(); rail.content = list; rail.viewport = view; rail.horizontal = false; rail.scrollSensitivity = 40; rail.movementType = ScrollRect.MovementType.Clamped; list.anchoredPosition = new Vector2(0, off);
        for (int i = 0; i < count; i++)
        {
            int k = i; bool chosen = i == at; var r = At(list, 0, i * RailStep, 390, RailStep); places[place + i] = r; var shape = At(r, 0, 4, 390, 116); Flat(shape, chosen ? color : Color.white).Capsule(58); if (!chosen) Flat(At(shape, 0, 0, 390, 116), Hair).Capsule(58).Line(1.5f);
            Word(At(shape, 0, 0, 390, 116), name(i), 32, chosen ? Color.white : Ink, TextAnchor.MiddleCenter, true, false); var tap = Flat(At(r, 0, 0, 390, RailStep), Clear); OnTap(tap, () => { if (k != at) pick(k); }); tap.GetComponent<Tap>().late = true;
        }
        railUp = More(on, 195, RailTop - 36, 1); railDown = More(on, 195, RailTop + RailHigh + 4, -1); Railing();          // above and below the list, over no row
    }

    /// <summary>The sign that the list goes on: a small dark plate with an arrow head, up (1) or down (-1). A finger goes through it.</summary>
    GameObject More(RectTransform on, float x, float y, int way)
    {
        var r = At(on, x, y, 100, 34); Flat(r, A(Ink, .9f)).Capsule(17); foreach (int side in new[] { -1, 1 }) { var bar = Box(r, Mid, side * 8, 0, 22, 6); bar.localRotation = Quaternion.Euler(0, 0, -side * way * 35); Flat(bar, Color.white).Round(3); }
        return r.gameObject;
    }

    void Railing()
    {
        if (!rail) return; float y = rail.content.anchoredPosition.y; railUp.SetActive(y > 2); railDown.SetActive(y < rail.content.sizeDelta.y - RailHigh - 2);
    }

    /// <summary>A list that can be pushed, beside the one at the left. Returns what the cards stand on.</summary>
    RectTransform HelpView(RectTransform on)
    {
        var area = HelpRoom; var view = At(on, area.x, area.y, area.width, area.height); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["helpview"] = view;
        var long_ = At(view, 0, 0, area.width, area.height); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; return long_;
    }

    /// <summary>One category: every entry with its sign, name and short answer, two in a row.</summary>
    void HelpList(RectTransform on)
    {
        var chapter = HelpBook[helpAt]; var color = HelpColor(helpAt); HelpRail(on, HelpBook.Count, helpAt, "chapter", i => HelpBook[i].title, color, i => HelpGo(1, i, 0, false));
        var long_ = HelpView(on); const float w = 682, h = 214;
        for (int i = 0; i < chapter.cards.Count; i++)
        {
            int k = i; var card = chapter.cards[i]; var r = HelpPlate(long_, i % 2 * (w + 20), 4 + i / 2 * (h + 18), w, h, () => HelpGo(2, helpAt, k, false), "entry" + i);
            r.GetComponentInChildren<Tap>().late = true;          // a finger that pushes the list opens nothing
            HelpBadge(r, 22, 22, 80, card.sign, color); Word(At(r, 122, 26, w - 140, 48), card.title, 34, Ink, thick: true, dark: false); HelpText(r, card.short_, Job.Warrior, 122, 84, w - 146, 28);
        }
        long_.sizeDelta = new Vector2(HelpRoom.width, Mathf.Max(HelpRoom.height, 40 + (chapter.cards.Count + 1) / 2 * (h + 18)));
    }

    /// <summary>One entry: the short answer first, below it what holds for everyone, what to do, and then each part for one class or hero.</summary>
    void HelpOne(RectTransform on)
    {
        var chapter = HelpBook[helpAt]; var card = chapter.cards[helpEntry]; var color = HelpColor(helpAt); HelpRail(on, chapter.cards.Count, helpEntry, "entry", i => chapter.cards[i].title, color, i => HelpGo(2, helpAt, i, false));
        var long_ = HelpView(on); const float w = 1394, left = 40, wide = w - 80; float low = 4;
        for (int n = 0; n < card.parts.Count; n++)
        {
            var part = card.parts[n]; var r = At(long_, 0, low, w, 100); var shade = Flat(At(r, 0, 5, w, 100), new Color(.1f, .1f, .18f, .16f)).Round(14).Soft(22); var plate = Flat(At(r, 0, 0, w, 100), Color.white).Round(14); float y;
            if (n == 0)
            {
                HelpBadge(r, 30, 26, 104, card.sign, color); Word(At(r, 156, 26, wide - 120, 56), card.title, 46, Ink, thick: true, dark: false); y = 88 + HelpText(r, card.short_, Job.Warrior, 156, 90, wide - 120, 34); y = Mathf.Max(y, 130) + 24;
            }
            else { Flat(At(r, 0, 22, 8, 46), color); Word(At(r, left, 20, wide, 50), part.title, 34, color, thick: true, dark: false); y = 88; }
            foreach (var (text, job) in part.lines) y += HelpText(r, text, job, left, y, wide, 30) + 12;
            if (n == 0 && card.tip != "")
            {
                var box = At(r, 24, y + 8, w - 48, 100); var tint = Flat(At(box, 0, 0, w - 48, 100), A(color, .12f)).Round(12); Word(At(box, 20, 16, 160, 40), "Do this", 28, color, thick: true, dark: false); float high = Mathf.Max(72, HelpText(box, card.tip, Job.Warrior, 196, 20, w - 270, 30) + 40);
                box.sizeDelta = tint.rectTransform.sizeDelta = new Vector2(w - 48, high); y += high + 16;
            }
            y += 16; r.sizeDelta = plate.rectTransform.sizeDelta = shade.rectTransform.sizeDelta = new Vector2(w, y); low += y + 18;
        }
        long_.sizeDelta = new Vector2(HelpRoom.width, Mathf.Max(HelpRoom.height, low + 20));
    }

    /// <summary>The colours of the words are made for dark cards. On white: the plain ones dark, the others deeper.</summary>
    static Color OnPaper(Color c)
    {
        float most = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), least = Mathf.Min(c.r, Mathf.Min(c.g, c.b)); if (most - least < .15f) return Ink;
        var d = new Color(c.r - least * .7f, c.g - least * .7f, c.b - least * .7f); float k = Mathf.Min(1, .34f / (.3f * d.r + .59f * d.g + .11f * d.b)); return new Color(d.r * k, d.g * k, d.b * k);
    }

    /// <summary>Every picture: a newly chosen page comes in. A book that was closed opens at its first page.</summary>
    void Helping()
    {
        if (help && !help.gameObject.activeSelf && helpView != 0) HelpGo(0, 0, 0, true);
        Railing(); if (helpFade && helpFade.alpha < 1) helpFade.alpha = Mathf.MoveTowards(helpFade.alpha, 1, Tick * 5);
    }

    // ---------------------------------------------------------------- the file

    static List<HelpChapter> ReadHelp(string text)
    {
        var book = new List<HelpChapter>(); HelpChapter chapter = null; HelpCard card = null;
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim(), rest = line.Length > 2 ? line.Substring(2).Trim() : "";
            if (line.StartsWith("### ")) { var head = line.Substring(4).Split('|'); card?.parts.Add(new HelpPart { title = head[0].Trim(), job = head.Length > 1 && Enum.TryParse(head[1].Trim(), out Job whose) ? whose : Job.Warrior }); }
            else if (line.StartsWith("## "))
            {
                if (chapter == null) continue; int bar = line.IndexOf('|');
                card = new HelpCard { title = line.Substring(3, (bar < 0 ? line.Length : bar) - 3).Trim(), sign = bar < 0 ? "" : line.Substring(bar + 1).Trim() }; chapter.cards.Add(card);
            }
            else if (line.StartsWith("# "))
            {
                int gap = rest.IndexOf(' ');
                chapter = new HelpChapter { id = gap < 0 ? rest : rest.Substring(0, gap), title = gap < 0 ? rest : rest.Substring(gap + 1).Trim() }; card = null; book.Add(chapter);
            }
            else if (line.StartsWith("> ")) { if (chapter != null) chapter.about = rest; }
            else if (card == null) continue;
            else if (line.StartsWith("= ")) card.short_ = rest;
            else if (line.StartsWith("! ")) card.tip = rest;
            else if (line.StartsWith("- ")) card.parts[^1].lines.Add((rest, card.parts[^1].job));
            else if (line.StartsWith("^ ")) card.covers.AddRange(rest.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            else if (line.StartsWith("% ") && rest.Split(' ') is { Length: 2 } of && Enum.TryParse(of[0], out Job job) && int.TryParse(of[1], out int n))
            {
                var kit = Kit.Of(job); var skill = n == 4 ? kit.Own : n >= 0 && n < kit.skills.Length ? kit.skills[n] : null;
                card.covers.Add($"skill:{job}:{n}");
                if (skill != null) foreach (string l in skill.text.Split('\n')) card.parts[^1].lines.Add((l, job));
            }
        }
        book.RemoveAll(c => c.cards.Count == 0); return book;
    }
}
