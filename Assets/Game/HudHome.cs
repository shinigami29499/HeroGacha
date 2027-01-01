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
    static readonly string[] MenuSigns = { "home", "mail", "tasks", "bag", "shop", "gear", "book", "cards", "ticket", "gem", "coin", "star", "check", "plus", "flag", "raise", "news" };
    Texture menuSigns;
    Slab MenuSign(RectTransform r, string name, Color c)
    {
        if (!menuSigns) menuSigns = Resources.Load<Texture>("menu-signs"); int i = Array.IndexOf(MenuSigns, name);
        return Draw(r, menuSigns, new Rect(i % 8 / 8f, 1 - (i / 8 + 1) / 4f, 1 / 8f, 1 / 4f), c);
    }

    /// <summary>A white tile with straight cut corners and its shadow. It takes the finger as a whole.</summary>
    RectTransform Tile(Transform on, float x, float y, float w, float h, string place, Color c, Action act)
    {
        var r = At(on, x, y, w, h); places[place] = r; Flat(At(r, 0, 8, w, h), Shade).Cut(CornerL).Soft(26); var plate = Flat(At(r, 0, 0, w, h), c).Cut(CornerL); OnTap(plate, act); return r;
    }

    /// <summary>The way to the home screen in the head of the pause menu.</summary>
    void HomeWay(Transform on, float x, float y, float size)
    {
        if (Newcomer) return; var r = At(on, x, y, 80, size); places["pausehome"] = r; Flat(r, Color.white).Capsule(size / 2); MenuSign(At(r, (80 - IconM) / 2, (size - IconM) / 2, IconM, IconM), "home", Ink); OnTap(Flat(At(r, (80 - Finger) / 2, (size - Finger) / 2, Finger, Finger), Clear), ToHome);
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
            var k = Kit.Of(job); var card = At(all, x, 56 + (PageH - 336 - h) / 2, w, h); Flat(At(card, 0, 10, w, h), Shade).Round(CornerL).Soft(34); Late("title", Draw(At(card, 0, 0, w, h), null, new Rect(0, 0, 1, 1), Color.white).Round(CornerL), k, "portrait", () => OldFace(0, w / h)); x += w + gap;
        }
        Word(At(all, 0, PageH - 242, PageW, 130), "Gloamfire", TextLogo, White, TextAnchor.MiddleCenter, true); Flat(At(all, PageW / 2 - 54, PageH - 116, 80, 7), Fire); Flat(At(all, PageW / 2 + 34, PageH - 116, 20, 7), White);
        Word(At(all, 0, PageH - 60 - EdgeB, PageW, 60), "Tap to start", TextRow, Dim, TextAnchor.MiddleCenter);
    }

    // ---------------------------------------------------------------- the home screen

    /// <summary>The colour of the ground behind a hero's card: that of the card's own ground.</summary>
    static Color Theirs(Kit k) => k.hero is "Evamor" or "Eva" or "Mor" ? new Color(.46f, .42f, .60f) : k.hero == "Tansy" ? new Color(.46f, .60f, .34f) : k.hero == "Lielle" ? new Color(.36f, .52f, .74f) : new Color(.62f, .22f, .20f);

    Texture Menu_(string name) => Resources.Load<Texture>("Menu/" + name);

    /// <summary>The main menu (the owner's sample, 30 December 2026: "change our main menu like this"): the painted view fills the glass, with no panels. Who the player chose at the upper left, a slim row of signs at the upper right, the ways as large words with round signs on a thin line at the right edge, the next chapter on a small banner at the lower left.</summary>
    void Home()
    {
        var size = ((RectTransform)pages).rect.size; int next = Next_;
        // What waits for the player: a small orange square beside its name.
        bool mail = false, task = false; foreach (var l in Progress.Mail) mail |= !l.taken; foreach (var m in Progress.Missions) task |= Due(m);
        bool ticket = Drawing && Progress.Tickets > 0; var job = Progress.HomeHero;
        string state = $"{job} {Progress.Level(job)} {next} {Progress.Coins} {Progress.Gems} {Progress.Tickets} {Progress.Books} {mail} {task} {ticket} {Progress.Problem}";
        var want = (size, state); if (home && homeBuilt == want) { Uncover(); Unsay(); newsDot.enabled = Notes.New != null; return; } homeBuilt = want; homeShow = homePick = homeSays = null; Forget("home", ref home);
        float left = EdgeL, right = EdgeR;
        var r = Whole(pages, "Home"); home = r;
        // The view holds to the right edge, where it is darkened for the white words; narrower glass loses some of its left side.
        const float Own_ = 2592f / 1080; float shape = size.x / size.y;
        var view = Draw(Whole(r, "Place"), null, new Rect(0, 0, 1, 1), Color.white); view.raycastTarget = true; larges.Add(new Large { page = "home", on = view, file = "Menu/menu-bg", part = shape < Own_ ? new Rect(1 - shape / Own_, 0, shape / Own_, 1) : new Rect(0, (1 - Own_ / shape) / 2, 1, Own_ / shape), old = () => default });
        // All that can be hidden.
        var all = homeMenu = Whole(r, "Menu");

        // Upper right: a slim row of signs, and what the player has. Each sign takes the finger in a box Close wide and Finger high.
        float edge = 0;
        RectTransform Corner_(string place, Action act) { var box = Box(all, Vector2.one, -right - edge, -EdgeT, Close, Finger, Vector2.one); places[place] = box; OnTap(Flat(At(box, 0, 0, Close, Finger), Clear), act); edge += Close; return box; }
        const float SignX = (Close - IconL) / 2, SignY = (Finger - IconL) / 2;
        Slab Small(RectTransform on, string sign) => MenuSign(At(on, SignX, SignY, IconL, IconL), sign, White);
        Small(Corner_("homesettings", () => Open("settings")), "gear");
        if (HelpWay) Word(At(Corner_("homehelp", () => Open("help")), 0, 0, Close, Finger), "?", TextTitle, White, TextAnchor.MiddleCenter, true);
        var post = Corner_("homemail", () => Go("mail")); Small(post, "mail"); if (mail) Dot(post, SignX + IconL - 10, SignY - 10);
        var news = Corner_("homenews", () => Open("news")); Small(news, "news"); newsDot = Dot(news, SignX + IconL - 10, SignY - 10); newsDot.enabled = Notes.New != null;
        Small(Corner_("homestory", () => Open("legend")), "flag");
        if (Drawing) Small(Corner_("homeshop", () => Go("shop")), "shop");
        foreach (var what in Drawing ? new[] { Reward.Of.Tickets, Reward.Of.Gems, Reward.Of.Coins } : new[] { Reward.Of.Books, Reward.Of.Coins })
        {
            if (Idle(what)) continue;
            string n = Amount(Owned(what)); float w = Wide(n, TextRow) + IconM + Gap2; edge += w + Gap3; var has = Box(all, Vector2.one, -right - edge + w, -EdgeT - (Finger - PillH) / 2, w, PillH, Vector2.one); Worth(has, 0, (PillH - IconM) / 2, IconM, what); Word(At(has, IconM + Gap2, 0, w, PillH), n, TextRow, White, TextAnchor.MiddleLeft, true);
        }

        // Upper left: who the player chose, face and name. A tap changes it.
        var k = Kit.Of(job); const float Face = 120; float named = Mathf.Max(Wide(k.hero, TextHead), 180);
        var me = At(all, left, EdgeT, Face + Gap3 + named, Finger); places["homeswap"] = me; float high = (Finger - Face) / 2; Flat(At(me, 0, high - 4, Face + 8, Face + 8), Gold).Capsule(Face / 2 + 4); Draw(At(me, 4, high, Face, Face), Head(k), Color.white).Capsule(Face / 2);
        Word(At(me, Face + Gap3, high + 10, named + 10, 54), k.hero, TextHead, White, TextAnchor.MiddleLeft, true); Word(At(me, Face + Gap3, high + 68, named + 10, 40), Said("level", Progress.Level(job)), TextBody, Gold, TextAnchor.MiddleLeft, true);
        OnTap(Flat(At(me, 0, 0, Face + Gap3 + named, Finger), Clear), Picker);
        if (Progress.Problem is { } problem) Word(Box(all, new Vector2(0, 1), left, -EdgeT - Finger - Gap1, 1200, 44, new Vector2(0, 1)), Said("problem." + problem), TextNote, Ember, TextAnchor.MiddleLeft, true);

        // The ways at the right edge. The first, Story, is the chosen one: larger, in a warm light and a gold ring. They stand in the lower part of what the top row leaves, near the thumb.
        float top = EdgeT + Finger + Gap1; int count = Drawing ? 6 : 5; float step = Close, high_ = count * step; const float Across = 150, Column = 560;
        float from = top + Mathf.Max(0, PageH - EdgeB - top - high_) * .6f;
        var ways = Box(all, Vector2.one, -right, -from, Column, high_, Vector2.one);
        Flat(At(ways, Column - Across / 2 - 1.5f, step / 2, 3, (count - 1) * step), A(White, .35f));
        int row = 0;
        void Way(string sign, string name, string place, bool waits, Action act)
        {
            bool chosen = row == 0; var box = At(ways, 0, row++ * step, Column, step - .25f); places[place] = box; float mid = step / 2, ring = chosen ? RingChosen : Ring, centre = Column - Across / 2; int letters = chosen ? TextTitle : TextHead;
            if (chosen) Flat(At(box, centre - 72, mid - 72, 144, 144), A(Gold, .5f)).Capsule(72).Soft(50);
            Draw(At(box, centre - ring / 2, mid - ring / 2, ring, ring), Menu_(chosen ? "icon-ring-chosen" : "icon-ring"), new Rect(0, 0, 1, 1), Color.white);
            float inner = ring * .62f; Draw(At(box, centre - inner / 2, mid - inner / 2, inner, inner), Menu_("icon-" + sign), new Rect(0, 0, 1, 1), Color.white);
            Word(At(box, 0, mid - 40, Column - Across - Gap1, 80), name, letters, White, TextAnchor.MiddleRight, true); if (waits) Dot(box, centre + ring / 2 - 24, mid - ring / 2);
            float wide = Wide(name, letters) + Across + Gap4; OnTap(Flat(At(box, Column - wide, 0, wide, step), Clear), act); Slide(box, 40 + row * 10);
        }
        Way("story", "Story", "homeplay", false, () => Open("chapters"));
        Way("heroes", "Heroes", "homeheroes", false, () => Open("heroes"));
        if (Drawing) Way("recruit", Said("recruit"), "homerecruit", ticket, () => Go("recruit"));
        Way("missions", Said("missions"), "homemissions", task, () => Go("missions"));
        Way("items", Said("items"), "homeitems", false, () => Go("items"));
        Way("playground", "Playground", "homeplayground", false, () => { toHome = true; skillBack = null; Try(Playground.Who); });

        // Lower left: the chapter that is next, on the painted banner; its right half is left empty for the words.
        const float BannerW = 600, BannerH = BannerW * 240 / 640;
        var chapter = Chapters.Count > next ? Chapters[next] : null;
        var banner = Box(all, Vector2.zero, left, EdgeB, BannerW, BannerH, Vector2.zero); places["homebanner"] = banner; Draw(At(banner, 0, 0, BannerW, BannerH), Menu_("banner-hero"), new Rect(0, 0, 1, 1), Color.white);
        string head = chapter != null ? $"Chapter {Numbered(next)}" : "Story"; float half = BannerW * .46f;
        Word(At(banner, BannerW - half - Gap3, BannerH / 2 - 62, half, 56), head, Into(head, TextHead, half), Gold, TextAnchor.MiddleCenter, true);
        if (chapter != null) Word(At(banner, BannerW - half - Gap3, BannerH / 2 - 4, half, 108), chapter.title, TextBody, White, TextAnchor.MiddleCenter, false, true, true);
        OnTap(Flat(At(banner, 0, 0, BannerW, BannerH), Clear), () => Open("chapters"));

        // Beside it: the menu away, to see the view alone.
        var hide = At(all, left + BannerW + Gap2, PageH - EdgeB - Finger, Finger, Finger); places["homehide"] = hide; Sign(At(hide, (Finger - IconL) / 2, (Finger - IconL) / 2, IconL, IconL), "eye", White); OnTap(Flat(At(hide, 0, 0, Finger, Finger), Clear), Hidden_);

        marked = mail ? "homemail" : task ? "homemissions" : ticket ? "homerecruit" : null;
        Slab Dot(RectTransform on, float at, float y) => Flat(At(on, at, y, 22, 22), Fire).Cut(11);
    }
}
