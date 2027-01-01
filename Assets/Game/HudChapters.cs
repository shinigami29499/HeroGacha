using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Story mode (owner, 28 December 2026: "the chapters are read, with today's fights between them"): the chapters of a world on one page, a column for each part, and the page on which one chapter is read, with the way on into the fight.
/// The words are the story lead's and stand in Resources/chapters.txt. A chapter opens when the fight before it is won (StoryRun); a locked one shows neither its name nor its words. In the file "@ " starts a world and "~> " is its one line; any number of worlds, parts and chapters stand there. A place with the mark "~ pending" waits for its text: it is seen with its number, cannot be opened and holds nothing back.
/// Two ways to count: everything inside (fights, saves, rules, scenes) counts the chapters with a fight from 0; the player reads the place in the file (Numbered).</summary>
public partial class Hud
{
    class Chapter { public string part, title, hero, line; public int place, world; public bool pending; public readonly List<string> text = new(); }
    List<Chapter> chapters, tale; RectTransform chapterList, chapterPage; int chosen; float chapterOver;          // chapterOver: how far the text of the open chapter runs past its panel
    readonly List<(string name, string line)> worlds = new(); int worldAt = -1, readLast = -1;          // worldAt: the world shown, -1: that of the chapter to go on with; readLast: the chapter opened last

    /// <summary>The chapters with a fight, in the order of the fights.</summary>
    List<Chapter> Chapters => chapters ??= Places_.FindAll(c => !c.pending);
    /// <summary>The number the player reads for the chapter of this fight.</summary>
    public static int Numbered(int fight) => one && fight >= 0 && fight < one.Chapters.Count ? one.Chapters[fight].place : fight + 1;

    /// <summary>All places of the story in the order of time, those that still wait for their text too.</summary>
    List<Chapter> Places_
    {
        get
        {
            if (tale != null) return tale; tale = new(); string part = ""; Chapter c = null; worlds.Clear(); worlds.Add((null, ""));
            foreach (var raw in (Resources.Load<TextAsset>("chapters") is { } file ? file.text : "").Split('\n'))
            {
                var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue;
                if (line.StartsWith("@ ")) { if (tale.Count == 0) worlds[0] = (line[2..], worlds[0].line); else worlds.Add((line[2..], "")); c = null; }
                else if (line.StartsWith("~> ")) worlds[^1] = (worlds[^1].name, line[3..]);
                else if (line.StartsWith("## ")) tale.Add(c = new Chapter { part = part, title = line[3..], place = tale.Count + 1, world = worlds.Count - 1 });
                else if (line.StartsWith("# ")) part = line[2..];
                else if (c == null) continue;
                else if (line.StartsWith("~")) c.pending = true;
                else if (line.StartsWith("= ")) c.hero = line[2..];
                else if (line.StartsWith("> ")) c.line = line[2..];
                else c.text.Add(line);
            }
            if (worlds[0].name == null) worlds[0] = (tale.Count > 0 ? tale[0].part : "", worlds[0].line);          // a first world without its own name goes by its first part
            return tale;
        }
    }

    /// <summary>The chapter to go on with: the first open one whose fight is not won, or the last one when all are won.</summary>
    int Next_ { get { int at = 0; for (int i = 0; i < Chapters.Count; i++) if (StoryRun.Open(i)) { at = i; if (!StoryRun.Won(i)) break; } return at; } }

    /// <summary>The folder with the drawings of the hero whose chapter it is, null for a chapter without one. A hero who cannot fight yet has drawings all the same.</summary>
    static string Art(Chapter c) { if (c.hero == null) return null; var all = Everybody(); int job = all.FindIndex(j => Kit.Of(j).hero == c.hero); return job >= 0 ? Kit.Of(all[job]).art : c.hero.ToLowerInvariant(); }

    /// <summary>The left side of both pages: the hero whose chapter it is, or its number.</summary>
    void Front(RectTransform all, string page, int i)
    {
        var c = Chapters[i]; if (Art(c) is { } art) { Staged(all, page, c.hero, "Cards/" + art + "/portrait", 330); return; }
        var r = Painted(all, 0, 680); Number(At(r, 40, 215, 620, 340), Numbered(i).ToString(), Blocks_[c.part == Chapters[0].part ? 2 : 1].Item2, .5f); Slide(r, -70);
    }

    void ChapterList()
    {
        Forget("chapters", ref chapterList); var all = Hall("Chapters", out chapterList); if (Chapters.Count == 0) { Header(all, "chaptersback", "Story", () => Open(Back_("chapters"))); return; }
        int next = Next_; var now = Chapters[next]; Front(all, "chapters", next); Deck(chapterList, Court); Header(all, "chaptersback", "Story", () => Open(Back_("chapters")), Art(now) != null);

        // The chapter to go on with: its name on a panel, and the one button of the page.
        const float PlateW = 620, PlateH = 226, PlateX = 350 / Size - PlateW / 2; float ButtonY = PageH - MainH - Mathf.Max(40, EdgeB), PlateY = ButtonY - PlateH - 40; OnTap(Flat(At(all, PlateX, Finger, PlateW, PlateY + PlateH - Finger), Clear), () => Read(next)); var plate = At(all, PlateX, PlateY, PlateW, PlateH);
        Flat(At(plate, 0, 0, PlateW, PlateH), A(Color.white, .9f)).Round(CornerL);
        Word(At(plate, 0, 14, PlateW, 52), Said("fight.first", Numbered(next)), TextNote, Fire, TextAnchor.MiddleCenter, true, false);
        Word(At(plate, 24, 72, PlateW - 48, 60), now.title, Into(now.title, TextHead, (PlateW - 60)), Ink, TextAnchor.MiddleCenter, true, false);
        var line = Word(At(plate, 30, 134, PlateW - 60, 84), now.line, TextNote, Ink, TextAnchor.UpperCenter, false, false, true); while (line.preferredHeight > 84 && line.fontSize > 26) line.fontSize -= 1;
        Orange(all, PlateX + (PlateW - MainW) / 2, ButtonY, true, "chapternext", Said("go"), () => Read(next));

        // The chapters of one world, a column for each part. With more than one world, their names stand in a row above (HudStrip.cs), and the one line of the world below it.
        int world = worldAt >= 0 && worldAt < worlds.Count ? worldAt : now.world; var here = Places_.FindAll(c => c.world == world); bool many = worlds.Count > 1;
        const float From = 710 / Size, Gap = 20, Least_ = 240; float Top = many ? 262 : 220, across = PageW - 40 - From;
        if (many)
        {
            Strip(all, From, EdgeT + 8, across, worlds.ConvertAll(w => w.name), "world", i => { if (i == world) return; worldAt = i; Open("chapters"); })(world);
            if (worlds[world].line != "") { var said = Word(At(all, From, 118, across, 40), worlds[world].line, TextNote, White, TextAnchor.MiddleLeft); while (said.preferredWidth > across && said.fontSize > 24) said.fontSize -= 1; }
        }
        var parts = new List<string>(); foreach (var c in here) if (!parts.Contains(c.part)) parts.Add(c.part);
        // Columns share the room while four or fewer do; more keep a width of their own, and the last one seen is cut in half.
        int n = parts.Count, seen = Mathf.Max(3, Mathf.FloorToInt((across + Gap) / (360 + Gap))); float wide = n <= 4 ? (across - (n - 1) * Gap) / Mathf.Max(1, n) : (across - seen * Gap) / (seen + .5f);
        var full = new int[n]; int most = 0; foreach (var part in parts) most = Mathf.Max(most, here.FindAll(c => c.part == part).Count);
        // Rows grow smaller only so far; more of them are pushed up and down, again with a half card at the lower edge.
        float above = Top - 90, room = PageH - Top - 14, high = Mathf.Min(300, (PageH - Top - 30) / Mathf.Max(1, most) - Gap); bool down = high < Least_; if (down) { int rows = Mathf.Max(1, Mathf.FloorToInt((room - Least_ / 2) / (Least_ + Gap))); high = (room - rows * Gap) / (rows + .5f); }
        float top = down ? Top : Mathf.Max(Top, (PageH - most * (high + Gap)) / 2 + 30), span = n * (wide + Gap) - Gap; bool sideways = span > across + 1;          // four in a column fit
        var view = At(all, From, above, across, PageH - above); var sheet = At(view, 0, 0, sideways ? span : across, down ? top - above + most * (high + Gap) : PageH - above);
        if (sideways || down)
        {
            Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["chapterboard"] = view;
            var push = view.gameObject.AddComponent<ScrollRect>(); push.content = sheet; push.viewport = view; push.horizontal = sideways; push.vertical = down; push.scrollSensitivity = down ? 40 : -40; push.movementType = ScrollRect.MovementType.Clamped;
        }
        for (int k = 0; k < n; k++) { float x = k * (wide + Gap), y = top - above; Word(At(sheet, x, y - 82, wide, 60), parts[k], Into(parts[k], TextRow, wide), White, TextAnchor.MiddleLeft, true); Flat(At(sheet, x, y - 20, wide, 4), A(Fire, .8f)); }
        // The chapter the player was at last, else the one to go on with, is in sight.
        var at = readLast >= 0 && readLast < Chapters.Count && Chapters[readLast].world == world ? Chapters[readLast] : now.world == world ? now : null;
        foreach (var c in here)
        {
            int column = parts.IndexOf(c.part), row = full[column]++; float x = column * (wide + Gap), y = top - above + row * (high + Gap); if (c.pending) Waits(c, x, y, wide, high); else Card(Chapters.IndexOf(c), c, x, y, wide, high);
            if (c != at) continue;
            // Pushed only if it is not in sight as it is; then the column or row before it is seen cut in half.
            float left = sideways && x + wide > across ? Mathf.Min(x - wide / 2 - Gap, span - across) : 0, up = down && y + high > PageH - above ? Mathf.Min(y - (top - above) - high / 2 - Gap, sheet.sizeDelta.y - view.sizeDelta.y) : 0; sheet.anchoredPosition = new Vector2(-Mathf.Max(0, left), Mathf.Max(0, up));
        }

        // A place that still waits for its text: quiet, and nothing to touch.
        void Waits(Chapter c, float x, float y, float w, float h)
        {
            var r = At(sheet, x, y, w, h); places["waits" + c.place] = r; Slide(r, 50); Dim_(r, w, h, c.place, .17f); Number(At(r, 24, 20, 80, 36), c.place.ToString(), A(Dim, .8f));
            Word(At(r, 24, 66, w - 48, 46), c.title, TextNote, Dim, TextAnchor.UpperLeft, true); Word(At(r, 24, 114, w - 48, h - 130), c.line, TextNote, Dim, TextAnchor.UpperLeft, false, true, true);
        }

        void Card(int i, Chapter c, float x, float y, float w, float h)
        {
            var r = At(sheet, x, y, w, h); places["chapter" + i] = r; Slide(r, 50); bool shut = !StoryRun.Open(i);
            if (shut)
            {
                // Locked: the place of the fight lies dim behind the lock.
                Dim_(r, w, h, c.place, .36f, Place_(i).file); Number(At(r, 24, 20, 80, 36), c.place.ToString(), White); Flat(At(r, w / 2 - 44, 46, 88, 88), A(Night, .72f)).Cut(44); Sign(At(r, (w - IconL) / 2, 64, IconL, IconL), "lock", White); Word(At(r, 24, 146, w - 48, 90), Said("story.after", Numbered(i - 1)), TextNote, White, TextAnchor.UpperCenter, false, true, true); return;
            }
            Flat(At(r, 0, 6, w, h), new Color(0, 0, .03f, .45f)).Round(CornerL).Soft(24); var plate = Flat(At(r, 0, 0, w, h), A(Color.white, .97f)).Round(CornerL);
            OnTap(plate, () => Read(i)); plate.GetComponent<Tap>().late = sideways || down; if (StoryRun.Won(i)) MenuSign(At(r, w - 68, 22, IconM, IconM), "check", Fire); else Waits_(r, w - 20, -10);
            Number(At(r, 24, 20, 80, 36), c.place.ToString(), Fire); var title = Word(At(r, 24, 64, w - 48, 90), c.title, TextBody, Ink, TextAnchor.UpperLeft, true, false, true); while (title.preferredHeight > 90 && title.fontSize > 28) title.fontSize -= 1;
            if (Art(c) is { } art)
            {
                // The face of the hero whose chapter it is, a small circle.
                float Face = Mathf.Min(100, h - 154); var s = Draw(At(r, w - Face - 20, h - Face - 20, Face, Face), null, new Rect(0, 0, 1, 1), Color.white).Capsule(Face / 2);
                larges.Add(new Large { page = "chapters", on = s, file = "Cards/" + art + "/portrait", part = s.part, window = 1, old = () => OldFace(0, 1) });
            }
            if (i == next) Flat(At(r, 24, h - 26, 96, 6), Fire).Capsule(3);          // the chapter to go on with
        }
    }

    /// <summary>A card that cannot be opened: a dim picture, each card its own part of it, with a thin line around.</summary>
    void Dim_(RectTransform r, float w, float h, int place, float light, string file = Court)
    {
        Flat(At(r, 0, 0, w, h), Pit).Round(CornerL); View(At(r, 0, 0, w, h), file, new Color(light, light, light * 1.3f), place % 5 / 4f).Round(CornerL); Flat(At(r, 8, 8, w - 16, h - 16), A(White, .2f)).Round(CornerM).Line(1.5f);
    }

    /// <summary>Only for checks: the list of chapters on the world of this chapter, pushed so that its card is seen.</summary>
    public static void ChapterBring(int i) { if (i < 0 || i >= one.Chapters.Count) return; one.readLast = i; one.worldAt = one.Chapters[i].world; Open("chapters"); }

    void Read(int i) { chosen = readLast = i; if (i >= 0 && i < Chapters.Count) worldAt = Chapters[i].world; Open("chapter"); }

    void ChapterPage()
    {
        Forget("chapter", ref chapterPage); if (chosen < 0 || chosen >= Chapters.Count || !StoryRun.Open(chosen)) return; var c = Chapters[chosen];
        var all = Hall("Chapter", out chapterPage); Front(all, "chapter", chosen); if (Art(c) is { } art) { OnTap(Flat(At(all, 40, 180, 630 / Size, 700 / Size), Clear), () => ShowCard(c.hero, art)); CardWay(all, 40, PageH - 88 - EdgeB, "chaptercard", c.hero, art); } Deck(chapterPage, Place_(chosen).file, null, Place_(chosen).file == Court ? null : new Color(.56f, .57f, .68f)); Header(all, "chapterback", Said("fight.first", Numbered(chosen)), () => Open("chapters"), Art(c) != null);          // on the dark ground of the chapter list: the light frame lay over the hero and made her pale
        // The text on one soft panel, its name above it.
        const float high = PageH - MainH - 150, bar = 70, left = 56; float wide = Mathf.Clamp(PageW - 1090, 1240, 1760), from = PageW - 40 - wide, column = wide - 2 * left; const float top = bar + 34, room = high - top - 34;
        var r = At(all, from, 40, wide, high); Slide(r, 50); var paper = Flat(At(r, 0, 0, wide, high), A(Color.white, .92f)).Round(CornerL);
        Word(At(r, left, 22, column, bar - 6), c.title, TextHead, Ink, TextAnchor.MiddleLeft, true, false); Flat(At(r, left, bar + 18, 64, 5), Fire).Capsule(2.5f);
        var told = new List<Text>();
        Text Line(string words, Color color, bool thick) { var t = Word(At(r, left, 0, column, 40), words, TextBody, color, TextAnchor.UpperLeft, thick, false, true); t.lineSpacing = 1.1f; told.Add(t); return t; }
        Line(c.line, new Color(.76f, .34f, .10f), true); foreach (var p in c.text) Line(p, Ink, false);
        // The largest letters with which the whole chapter fits.
        var tall = new float[told.Count]; float sum = 0;
        for (int size = TextRow; ; size -= 2)
        {
            sum = 0; for (int i = 0; i < told.Count; i++) { told[i].fontSize = size; tall[i] = told[i].preferredHeight; sum += tall[i] + (i < told.Count - 1 ? size * .8f : 0); }
            if (sum <= room || size <= 26) break;
        }
        float need = Mathf.Min(high, top + sum + 34), y = top; r.anchoredPosition = new Vector2(r.anchoredPosition.x, -40 - (high - need) / 2); paper.rectTransform.sizeDelta = new Vector2(wide, need);          // the panel is as high as its text, the rest is air
        for (int i = 0; i < told.Count; i++) { var at = told[i].rectTransform; at.anchoredPosition = new Vector2(left, -y); at.sizeDelta = new Vector2(column, tall[i]); y += tall[i] + told[i].fontSize * .8f; }
        chapterOver = sum - room;
        StoryRun.MarkRead(chosen);          // the whole chapter stands on this one page

        // On into the fight.
        int fight = chosen; Orange(all, PageW - 40 - MainW, PageH - MainH - Mathf.Max(40, EdgeB), true, "chapterfight", "Fight", () => { if (Newcomer) ToFight(fight); else Open("ready"); });
        string rule = Rule_(chosen), says = Has(rule) ? Said(rule) : ""; float room_ = PageW - 40 - MainW - 30 - from; var fresh = Word(At(all, from, PageH - 140 - EdgeB, room_, 96), says, TextBody, White, TextAnchor.MiddleLeft, true, true, true); while (fresh.preferredHeight > 96 && fresh.fontSize > 28) fresh.fontSize -= 1;          // what is new in this fight
        Word(At(all, from, PageH - 42 - EdgeB, room_, 44), Said("story.rounds", StoryRun.Rounds(chosen)), TextNote, Dim, TextAnchor.MiddleLeft, true);
    }

    /// <summary>Before a story fight (owner's sample of a team screen, 29 December 2026): the team as tall cards, and at the right one dark panel with the fight, what it gives, and the way in. Our own drawings and words.</summary>
    void ReadyPage()
    {
        if (screens.TryGetValue("ready", out var old)) { screens.Remove("ready"); Forget("ready", ref old); larges.RemoveAll(x => x.page == "old" && !x.on); }
        if (chosen < 0 || chosen >= Chapters.Count || !StoryRun.Open(chosen)) return; var c = Chapters[chosen]; int fight = chosen;
        var all = Hall("Ready", out var root); screens["ready"] = root; Header(all, "readyback", Said("fight.first", Numbered(fight)), () => Open("chapter")); if (!Trial.Of(fight).alone) TeamChips(At(all, TeamsX, 0, PageW - 40 - 780 - 20 - TeamsX, Finger), () => Open("ready"));
        const float panelW = 780, gap = 26, top = Finger + 40; float high = PageH - top - 40, from = PageW - 40 - panelW;
        var team = Trial.Of(fight).alone ? new[] { Job.Warrior } : Progress.Fielded(); int places_ = Trial.Of(fight).alone ? 1 : Amounts.TeamMost - Progress.Taken + team.Length;          // only who fights: Lin alone where she fights alone (owner, 30 December 2026)
        // More than five places stand in two lines, four above three: seven in one line would be slivers that show no face.
        int lines = places_ > 5 ? 2 : 1, across = (places_ + lines - 1) / lines; float room = from - 40 - gap, w = Mathf.Min(places_ == 1 ? 640 : lines == 1 ? 420 : 500, (room - (across - 1) * gap) / across), tall = (high - (lines - 1) * gap) / lines;
        for (int i = 0; i < places_; i++)
        {
            int line = i / across, here = Mathf.Min(across, places_ - line * across); float start = 40 + (room - here * w - (here - 1) * gap) / 2;          // the shorter line stands in the middle
            var card = At(all, start + i % across * (w + gap), top + line * (tall + gap), w, tall); Flat(card, A(Ink, .10f)).Round(CornerM);
            if (i < team.Length)
            {
                var job = team[i]; var k = Kit.Of(job); var e = Theme(k); Late("ready", Draw(At(card, 0, 0, w, tall), null, new Rect(0, 0, 1, 1), Color.white).Round(CornerM), k, "portrait", () => OldFace(0, w / tall));
                Flat(At(card, 0, tall - 240, w, 240), A(Night, 0)).Foot(A(Night, .92f)).Ramp(0, .7f).Round(CornerM).free = true; Flat(At(card, 0, 0, 8, tall), e.tone);
                Word(At(card, 24, tall - 150, w - 40, 60), k.hero, Into(k.hero, TextHead, (w - 44)), White, thick: true); Sign(At(card, 24, tall - 80, IconM, IconM), Names[(int)Kit.Of(job).Class], White); Word(At(card, w - 170, tall - 80, 146, 44), Said("level", Progress.Level(job)), TextNote, White, TextAnchor.MiddleRight, true);
            }
            Flat(At(card, 8, 8, w - 16, tall - 16), A(White, .35f)).Round(CornerM).Line(2);
        }
        var p = At(all, from, top, panelW, high); Slide(p, 50); Flat(p, Ink).Round(CornerM); Flat(At(p, 10, 10, panelW - 20, high - 20), A(White, .16f)).Round(CornerS).Line(1.5f); Flat(At(p, 0, 44, 8, 110), Fire);
        const float pad = 48; float inner = panelW - 2 * pad; Word(At(p, pad, 40, inner, 70), c.title, Into(c.title, TextTitle, inner), White, thick: true);
        Word(At(p, pad, 120, inner, 44), Said("story.rounds", StoryRun.Rounds(fight)) + (Trial.Of(fight).named is var n && n > 0 && Has("giant." + n) ? "  \u00b7  " + Said("giant." + n) : ""), TextBody, Dim); Flat(At(p, pad, 190, inner, 1.5f), A(White, .18f));
        string rule = Rule_(fight); if (Has(rule)) { var says = Word(At(p, pad, 216, inner, 140), Said(rule), TextRow, White, TextAnchor.UpperLeft, false, false, true); while (says.preferredHeight > 108 && says.fontSize > 30) says.fontSize -= 1; }
        // Who comes, as small pictures; an enemy without one (the Bright Guard) is left out.
        const float foe = 156; int seen = 0; foreach (var kind in Arena.Kinds(fight)) if (Resources.Load<Texture>("Foes/" + kind) is { } face) Draw(At(p, pad + seen++ * (foe + 20), 372, foe, foe), face, new Rect(0, 0, 1, 1), Color.white).Round(CornerM);
        var gives = Progress.Ahead(fight); float x = 0; for (int i = 0; i < gives.Length; i++) if (gives[i] > 0) { Flat(At(p, pad + x, 556, 200, 210), A(White, .88f)).Round(CornerM); Item_(p, pad + x, 556, 200, (Reward.Of)i, gives[i], "+", null, 0); x += 220; }
        float y = high - MainH - 40; Press(p, pad, y - 130, inner, 96, "readyheroes", Said("result.heroes"), Kind_.White, () => Go("team")); Orange(p, pad + (inner - MainW) / 2, y, true, "readyfight", "Fight", () => ToFight(fight));
    }

    /// <summary>The key of the line that says what is new in this fight.</summary>
    static string Rule_(int chapter) => "rule." + Trial.Of(chapter).says;

    /// <summary>Only for checks: how many chapters there are, and how far the text of the open one runs past its panel.</summary>
    public static (int all, float over) ChapterState => (one.Chapters.Count, one.chapterOver);
    /// <summary>Only for checks: the world whose list holds the chapter of this fight.</summary>
    public static int WorldOf(int fight) => one.Chapters[fight].world;
    /// <summary>Only for checks: how many places wait for their text, and the number shown for the first and the last fight.</summary>
    public static (int waiting, int first, int last) TaleState => (one.Places_.Count - one.Chapters.Count, Numbered(0), Numbered(one.Chapters.Count - 1));
}
