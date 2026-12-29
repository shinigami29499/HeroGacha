using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The title and the home screen (Design/UI.md, drawings 02 and 03). Home: a painted place, with the menu at the right edge under the thumb.
/// The pages that are opened from here lead back here, those opened from the pause menu lead back there.</summary>
public partial class Hud
{
    RectTransform title, home; (Vector2 size, string state) homeBuilt; string hub = "pause"; Sprite wash;
    static bool greeted, toHome; bool met; Slab newsDot;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void NotGreeted() => greeted = toHome = false;

    /// <summary>Once after the app has started: the title before anything else. The checks go straight into the fight, and a restart does not show it again.
    /// Back from a playground that was entered from the home screen, the home screen is there again.</summary>
    void Greet()
    {
        Tested = FindAnyObjectByType<Autopilot>(); if (Playground.On || Tested) return; if (!greeted) { greeted = true; Open("title"); } else if (toHome) { toHome = false; Open("home"); SkillAgain(); }
    }

    /// <summary>The checks run: they see every page also with a new save.</summary>
    public static bool Tested;
    /// <summary>The first fight of the story is not won yet: this player has no home screen, the first chapter stands in its place.</summary>
    static bool Newcomer => !Tested && !StoryRun.Won(0);

    /// <summary>The back key on the title and on the home screen: out of the app, which stays as it is in the background.</summary>
    static void Background()
    {
        if (Page == "home" && one.Uncover()) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); using var now = player.GetStatic<AndroidJavaObject>("currentActivity"); now.Call<bool>("moveTaskToBack", true);
#endif
    }

    /// <summary>The menu signs have a sheet of their own (Tools/ui.py, the order of MENU there).</summary>
    static readonly string[] MenuSigns = { "home", "mail", "tasks", "bag", "shop", "gear", "book", "cards", "ticket", "gem", "coin", "star", "check", "plus", "flag", "raise", "news", "water", "ice", "dark" };
    Texture menuSigns;
    Slab MenuSign(RectTransform r, string name, Color c)
    {
        if (!menuSigns) menuSigns = Resources.Load<Texture>("menu-signs"); int i = Array.IndexOf(MenuSigns, name);
        return Draw(r, menuSigns, new Rect(i % 8 / 8f, 1 - (i / 8 + 1) / 4f, 1 / 8f, 1 / 4f), c);
    }

    /// <summary>A white tile with straight cut corners and its shadow. It takes the finger as a whole.</summary>
    RectTransform Tile(Transform on, float x, float y, float w, float h, string place, Color c, Action act)
    {
        var r = At(on, x, y, w, h); places[place] = r; Flat(At(r, 0, 8, w, h), new Color(.1f, .1f, .18f, .28f)).Cut(24).Soft(26); var plate = Flat(At(r, 0, 0, w, h), c).Cut(24); OnTap(plate, act); return r;
    }

    /// <summary>The way to the home screen in the head of the pause menu.</summary>
    void HomeWay(Transform on, float x, float y, float size)
    {
        if (Newcomer) return; var r = At(on, x, y, 80, size); places["pausehome"] = r; Flat(r, Color.white).Capsule(size / 2); MenuSign(At(r, 19, (size - 42) / 2, 42, 42), "home", Ink); OnTap(Flat(At(r, (80 - Finger) / 2, (size - Finger) / 2, Finger, Finger), Clear), ToHome);
    }

    // ---------------------------------------------------------------- the title

    void Title()
    {
        if (title) return; var r = Whole(pages, "Title"); title = r; Behind_(r, "title", Day_, "Places/home"); Air(r, new Color(1, .89f, .85f, .7f), 18, false); var foot = Flat(At(r, 0, PageH - 620, ((RectTransform)pages).rect.width, 620), A(Night, 0)); foot.free = true; foot.Foot(A(Night, .88f)).Ramp(0, .75f); var tap = Whole(r, "Tap"); places["titlearea"] = tap; OnTap(Flat(tap, Clear), () => Open("home"));
        var all = Box(r, Mid, 0, 0, PageW, PageH); all.localScale = Vector3.one * Fitting;
        // Every hero there is, side by side, and the name of the game under them.
        var list = Everybody(); const float gap = 36; float w = Mathf.Min(520 / Size, (PageW - 80 - (list.Count - 1) * gap) / list.Count), h = w * 7 / 5, x = PageW / 2 - (list.Count * w + (list.Count - 1) * gap) / 2;
        foreach (var job in list)
        {
            var k = Kit.Of(job); var card = At(all, x, 56 + (PageH - 336 - h) / 2, w, h); Flat(At(card, 0, 10, w, h), new Color(.1f, .1f, .18f, .3f)).Round(24).Soft(34); Late("title", Draw(At(card, 0, 0, w, h), null, new Rect(0, 0, 1, 1), Color.white).Round(24), k, "portrait", () => OldFace(0, w / h)); x += w + gap;
        }
        Word(At(all, 0, PageH - 242, PageW, 130), "Afterquiet", 112, White, TextAnchor.MiddleCenter, true); Flat(At(all, PageW / 2 - 54, PageH - 116, 80, 7), Fire); Flat(At(all, PageW / 2 + 34, PageH - 116, 20, 7), White);
        Word(At(all, 0, PageH - 60 - EdgeB, PageW, 60), "Tap to start", 36, Dim, TextAnchor.MiddleCenter);
    }

    // ---------------------------------------------------------------- the home screen

    /// <summary>The colour of the ground behind a hero's card: that of the card's own ground.</summary>
    static Color Theirs(Kit k) => k.hero is "Evamor" or "Eva" or "Mor" ? new Color(.46f, .42f, .60f) : k.hero == "Celestia" ? new Color(.82f, .67f, .45f) : k.hero == "Lielle" ? new Color(.36f, .52f, .74f) : new Color(.62f, .22f, .20f);

    /// <summary>A place, not a page (coordinator, 29 December 2026, after the owner's wish for something to be inside of): one painted view fills the glass, the chosen hero stands in its middle (HudStand.cs), the ways are at the right edge, the two large ones, Story first, at the lower left.</summary>
    void Home()
    {
        var size = ((RectTransform)pages).rect.size; int next = Next_;
        // What waits for the player: a small orange square beside its name.
        bool mail = false, task = false; foreach (var l in Progress.Mail) mail |= !l.taken; foreach (var m in Progress.Missions) task |= Due(m);
        bool ticket = Drawing && Progress.Tickets > 0, gift = Progress.GiftReady; int many = 0; foreach (var j in Everybody()) if (Progress.Owns(j)) many++;
        string state = $"{Progress.HomeHero} {next} {many} {Progress.Coins} {Progress.Gems} {Progress.Tickets} {Progress.Books} {mail} {task} {ticket} {gift} {Progress.Problem}";
        var want = (size, state); if (home && homeBuilt == want) { Uncover(); Unsay(); newsDot.enabled = Notes.New != null; return; } homeBuilt = want; homeShow = homePick = homeSays = null; Forget("home", ref home);
        float left = EdgeL, right = EdgeR;
        var r = Whole(pages, "Home"); home = r; const float Own_ = 2048f / 944; float shape = size.x / size.y;
        var view = Draw(Whole(r, "Place"), null, new Rect(0, 0, 1, 1), Color.white); view.raycastTarget = true; larges.Add(new Large { page = "home", on = view, file = "Places/home", part = shape < Own_ ? new Rect(1 - shape / Own_, 0, shape / Own_, 1) : new Rect(0, (1 - Own_ / shape) / 2, 1, Own_ / shape), old = () => default });
        Alive.Make(view, 0, new Vector2(size.x * .012f, 0), 38, 1.03f); Air(r, new Color(1, .89f, .85f, .75f), 18, false);
        const float BannerW = 760, BannerH = 244, Column = 480, Step = 200;
        HomeStand(r, size.x, left + BannerW, size.x - right - Column);
        // All that can be hidden.
        var all = homeMenu = Whole(r, "Menu");

        const float Sign_ = (Finger - 56) / 2;          // where a sign of 56 stands in the middle of a finger
        // The upper right: the settings, the help, the letters, and what the player has.
        RectTransform Corner_(float back, string place, Action act) { var c = Box(all, Vector2.one, -right + 50 - back, 0, Finger, Finger, Vector2.one); places[place] = c; OnTap(Flat(At(c, 0, 0, Finger, Finger), Clear), act); return c; }
        MenuSign(At(Corner_(0, "homesettings", () => Open("settings")), Sign_, Sign_, 56, 56), "gear", White); float edge = Finger + 1;
        if (HelpWay) { Word(At(Corner_(edge, "homehelp", () => Open("help")), 0, 0, Finger, Finger), "?", 54, White, TextAnchor.MiddleCenter, true); edge += Finger + 1; }
        var post = Corner_(edge, "homemail", () => Go("mail")); MenuSign(At(post, Sign_, Sign_, 56, 56), "mail", White); if (mail) Dot(post, Sign_ + 46, Sign_ - 14); edge += Finger;
        foreach (var what in Drawing ? new[] { Reward.Of.Tickets, Reward.Of.Gems, Reward.Of.Coins } : new[] { Reward.Of.Books, Reward.Of.Coins })
        {
            string n = Amount(Owned(what)); float w = Wide(n, 36) + 60; edge += w + 34; var has = Box(all, Vector2.one, -right + 50 - edge + w, (68 - Finger) / 2, w, 68, Vector2.one); Worth(has, 0, 12, 44, what); Word(At(has, 56, 0, w, 68), n, 36, White, TextAnchor.MiddleLeft, true);
        }
        if (Progress.Problem is { } problem) Word(Box(all, new Vector2(0, 1), left, -Finger - 8, 1200, 44, new Vector2(0, 1)), Said("problem." + problem), 26, Ember, TextAnchor.MiddleLeft, true);

        // The upper left: what is read now and then.
        float x = left - 20;
        RectTransform Read(string place, string sign, bool menu, string name, Action act) { float w = 104 + Wide(name, 36) + 40; var c = At(all, x, 0, w, Finger); places[place] = c; var s = At(c, 20, Sign_, 56, 56); if (menu) MenuSign(s, sign, White); else Sign(s, sign, White); Word(At(c, 94, 0, w - 94, Finger), name, 36, White, TextAnchor.MiddleLeft, true); OnTap(Flat(At(c, 0, 0, w, Finger), Clear), act); x += w + 2; return c; }
        Read("homestory", "flag", true, Said("world"), () => Open("legend")); var news = Read("homenews", "news", true, "News", () => Open("news")); newsDot = Dot(news, news.sizeDelta.x - 34, Sign_ - 8); newsDot.enabled = Notes.New != null;
        void Play() { toHome = true; skillBack = null; Try(Playground.Who); }

        // The ways at the right edge, each on its own dark plate. Story and Recruit are not among them: they stand as the two large ones at the lower left, each once.
        var menu_ = Box(all, Vector2.one, -right, -Finger - 24, Column, 4 * Step, Vector2.one);
        int row = 0;
        void Way(string sign, bool menu, string name, string note, string place, bool waits, Action act)
        {
            const float high = Step - 16, mid = high / 2, To = Column - 140; var c = At(menu_, 0, row++ * Step, Column, high); places[place] = c; Flat(At(c, 0, 0, Column, high), A(Night, .6f)).Cut(18); Flat(At(c, Column - 7, 0, 7, high), A(White, .45f));
            var s = At(c, Column - 108, mid - 32, 64, 64); if (menu) MenuSign(s, sign, White); else Sign(s, sign, White);
            Word(At(c, 0, mid - (note == "" ? 32 : 52), To, 64), name, 44, White, TextAnchor.MiddleRight, true); if (note != "") Word(At(c, 0, mid + 8, To, 42), note, 30, Dim, TextAnchor.MiddleRight); if (waits) Dot(c, To - Wide(name, 44) - 56, mid - (note == "" ? 13 : 33)); OnTap(Flat(At(c, 0, 0, Column, high), Clear), act); Slide(c, 40 + row * 10);
        }
        Way("heroes", false, "Heroes", many == 1 ? "1 hero" : $"{many} heroes", "homeheroes", false, () => Open("heroes"));
        Way("tasks", true, Said("missions"), "", "homemissions", task, () => Go("missions")); Way("bag", true, Said("items"), "", "homeitems", false, () => Go("items"));
        Way("fist", false, "Playground", "Try a hero", "homeplayground", false, Play);

        // Above the gift: banners, wide rows with a drawing and a short coloured title (owner's sample czn-banners, 29 December 2026).
        float low = 40 + Finger + 24;
        void Banner(string place, string title, string under, Color tone, bool waits, Action<RectTransform> art, Action act)
        {
            var b = Box(all, Vector2.zero, left, low, BannerW, BannerH, Vector2.zero); low += BannerH + 20; places[place] = b; Flat(At(b, 0, 0, BannerW, BannerH), Night).Cut(20); art(At(b, 4, 4, BannerW - 8, BannerH - 8));
            Flat(At(b, 4, 4, BannerW - 8, BannerH - 8), A(Night, .92f)).Far(A(Night, 0)).Ramp(.25f, .8f).Cut(16); Flat(At(b, 10, 10, BannerW - 20, BannerH - 20), A(White, .3f)).Cut(12).Line(2);
            Word(At(b, 40, 46, 470, 80), title, (int)Mathf.Min(62, 62 * 460 / Wide(title, 62)), tone, TextAnchor.MiddleLeft, true); var plate_ = Flat(At(b, 28, 142, 100, 44), A(Night, .82f)).Round(12); var line = Word(At(b, 40, 140, 470, 48), under, 32, White, TextAnchor.MiddleLeft);
            while (line.preferredWidth > 470 && line.fontSize > 22) line.fontSize -= 1; plate_.rectTransform.sizeDelta = new Vector2(line.preferredWidth + 24, 44);          // a long chapter name runs onto the drawing
            if (waits) Dot(b, BannerW - 30, -10); OnTap(Flat(At(b, 0, 0, BannerW, BannerH), Clear), act);
        }
        // The drawing of a hero in the right half of a banner: head and shoulders.
        void Shown_(RectTransform a, string file)
        {
            const float share = .5f; float wide = a.sizeDelta.x * share; var face = Draw(At(a, a.sizeDelta.x - wide, 0, wide, a.sizeDelta.y), null, new Rect(0, 0, 1, 1), Color.white).Cut(16); float own = 5f / 7, seen = own / (wide / a.sizeDelta.y); larges.Add(new Large { page = "home", on = face, file = file, part = new Rect(0, 1 - .06f - seen, 1, seen), old = () => OldFace(0, wide / a.sizeDelta.y) });
        }
        if (Drawing) { var wished = Kit.Of(Progress.Wish); Banner("homerecruit", Said("recruit"), wished.hero, Gold, ticket, a => Shown_(a, File(wished, "portrait")), () => Go("recruit")); }
        // The story: the hero of the chapter that is next, or the court for a chapter without one.
        var chapter = Chapters.Count > next ? Chapters[next] : null; string where = chapter != null ? $"Chapter {Numbered(next)}  \u00b7  {chapter.title}" : "";
        Banner("homeplay", "Story", where, Fire, false, a => { if (chapter != null && Art(chapter) is { } art) Shown_(a, "Cards/" + art + "/portrait"); else if (Resources.Load<Texture>(Court) is { } court) { float share = Mathf.Min(1, court.width / (float)court.height / (a.sizeDelta.x / a.sizeDelta.y)); Draw(a, court, new Rect(0, (1 - share) / 2, 1, share), Color.white).Cut(16); } }, () => Open("chapters"));

        // The lower left: the gift of the day.
        var free = Box(all, Vector2.zero, left, 40, 420, Finger, Vector2.zero); places["homeshop"] = free; var board = At(free, 0, (Finger - 124) / 2, 420, 124); Flat(At(board, 0, 0, 420, 124), A(Night, .62f)).Cut(18); Flat(At(board, 0, 0, 7, 124), gift ? Fire : Dim); MenuSign(At(board, 34, 28, 68, 68), "star", gift ? Gold : Dim); Word(At(board, 124, 0, 280, 124), Said("shop.gift"), 38, gift ? White : Dim, TextAnchor.MiddleLeft, true); if (gift) Dot(board, 388, -10); OnTap(Flat(At(free, 0, 0, 420, Finger), Clear), () => Go("shop"));

        HomeButtons(all, size.x);

        marked = mail ? "homemail" : task ? "homemissions" : ticket ? "homerecruit" : gift ? "homeshop" : null;
        Slab Dot(RectTransform on, float at, float y) => Flat(At(on, at, y, 26, 26), Fire).Cut(13);
    }
}
