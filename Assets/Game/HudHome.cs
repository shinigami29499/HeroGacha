using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The title and the home screen (Design/UI.md, drawings 02 and 03). Home: the hero who was chosen stands large at the left, cut out, what is done most lies under the right thumb, Story largest of all.
/// Only what the game has today stands here; the rest of the drawing comes with the systems behind it.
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
        var r = At(on, x, y, w, h); places[place] = r; Flat(At(r, 0, 8, w, h), new Color(.1f, .1f, .18f, .28f)).Cut(24).Soft(26); var plate = Flat(At(r, 0, 0, w, h), c).Cut(24); OnTap(plate, act); return r;
    }

    /// <summary>The way to the home screen in the head of the pause menu.</summary>
    void HomeWay(Transform on, float x, float y, float size)
    {
        if (Newcomer) return; var r = At(on, x, y, 80, size); places["pausehome"] = r; Flat(r, Color.white).Capsule(size / 2); MenuSign(At(r, 19, (size - 42) / 2, 42, 42), "home", Ink); OnTap(Flat(At(r, -32, (size - 144) / 2, 144, 144), Clear), ToHome);
    }

    // ---------------------------------------------------------------- the title

    void Title()
    {
        if (title) return; var r = Whole(pages, "Title"); title = r; var ground = Draw(Whole(r, "Ground"), page, new Rect(0, 0, 1, 1), Color.white); ground.raycastTarget = true; grounds.Add(ground); places["titlearea"] = (RectTransform)ground.transform; OnTap(ground, () => Open("home"));
        var all = Box(r, Mid, 0, 0, 1920, 1080); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / 1920);
        // Every hero there is, side by side, and the name of the game under them.
        var list = Everybody(); const float gap = 36; float w = Mathf.Min(520, (1840 - (list.Count - 1) * gap) / list.Count), h = w * 7 / 5, x = 960 - (list.Count * w + (list.Count - 1) * gap) / 2;
        foreach (var job in list)
        {
            var k = Kit.Of(job); var card = At(all, x, 56 + (744 - h) / 2, w, h); Flat(At(card, 0, 10, w, h), new Color(.1f, .1f, .18f, .3f)).Round(24).Soft(34); Late("title", Draw(At(card, 0, 0, w, h), null, new Rect(0, 0, 1, 1), Color.white).Round(24), k, "portrait", () => OldFace(0, w / h)); x += w + gap;
        }
        Word(At(all, 0, 838, 1920, 130), "Afterquiet", 112, Ink, TextAnchor.MiddleCenter, true, false); Flat(At(all, 906, 964, 80, 7), Fire); Flat(At(all, 994, 964, 20, 7), Ink);
        Word(At(all, 0, 990, 1920, 60), "Tap to start", 36, Lead, TextAnchor.MiddleCenter, false, false);
    }

    // ---------------------------------------------------------------- the home screen

    /// <summary>The colour of the ground behind a hero's card: that of the card's own ground.</summary>
    static Color Theirs(Kit k) => k.hero == "Celestia" ? new Color(.82f, .67f, .45f) : new Color(.62f, .22f, .20f);

    bool picking;          // the choice of who stands on the home screen is open

    void Home()
    {
        var size = ((RectTransform)pages).rect.size; var k = Kit.Of(Progress.HomeHero);
        // What waits for the player: a small orange square on its tile.
        bool mail = false, task = false; foreach (var l in Progress.Mail) mail |= !l.taken; if (Drawing) foreach (var m in Progress.Missions) task |= Due(m);
        bool ticket = Drawing && Progress.Tickets > 0, gift = Drawing && Progress.GiftReady; string state = $"{k.hero} {Progress.Level(Progress.HomeHero)} {Progress.Coins} {Progress.Gems} {Progress.Tickets} {Progress.Books} {Arena.Best} {picking} {mail} {task} {ticket} {gift} {Progress.Problem}";
        var want = (size, state); if (home && homeBuilt == want) { newsDot.enabled = Notes.New != null; return; } homeBuilt = want; Forget("home", ref home);
        var r = Whole(pages, "Home"); home = r; var ground = Draw(Whole(r, "Ground"), page, new Rect(0, 0, 1, 1), Color.white); ground.raycastTarget = true; grounds.Add(ground);
        // The hero who stands here, as on the page of the hero; a tap opens that page.
        float unit = 1080f / Screen.height, left = Mathf.Max(40, Screen.safeArea.xMin * unit + 16), right = Mathf.Max(40, (Screen.width - Screen.safeArea.xMax) * unit + 16), wide = size.x, stage = left + 180, scale = Mathf.Clamp((wide - right - stage - 860) / 960, .7f, 1), block_ = wide - right - 960 * scale;
        Staged(r, "home", k, stage); var job = Progress.HomeHero; var hers = At(r, left + 190, 60, Mathf.Min(860, block_ - left - 210), 800); places["homehero"] = hers; OnTap(Flat(hers, Clear), () => Turn(job));
        var plate = At(r, left + 230, 896, 560, 144); Flat(At(plate, -10, -10, 580, 164), A(Color.white, .5f)).Cut(14); Flat(At(plate, 0, 0, 560, 144), A(Color.white, .96f)).Cut(8); Flat(At(plate, 0, 0, 560, 80), Ink).Cut(8);
        Word(At(plate, 0, 0, 560, 78), k.hero, 50, Color.white, TextAnchor.MiddleCenter, true, false); Word(At(plate, 0, 84, 560, 56), Said("level", Progress.Level(job)) + "  ·  " + Element(k).word + " " + k.Name.ToLower(), 32, Ink, TextAnchor.MiddleCenter, false, false);
        if (k.art != null) Word(At(r, stage + 760, 118, 700, 92), Said("spoken." + k.hero), 34, Ink, TextAnchor.UpperLeft, false, false);

        // Now and then, at the left edge.
        RectTransform Side(float y, string place, string sign, string name, Action act) { var t = Tile(r, left, y, 168, 156, place, A(Color.white, .95f), act); MenuSign(At(t, 52, 22, 64, 64), sign, Ink); Word(At(t, 0, 100, 168, 40), name, (int)Mathf.Min(28, 28 * 156 / Wide(name, 28)), Ink, TextAnchor.MiddleCenter, true, false); return t; }
        var post = Side(48, "homemail", "mail", Said("mail"), () => Go("mail")); if (mail) Waits_(post, 140, -10);
        float down = 228; if (Drawing) { var jobs = Side(down, "homemissions", "tasks", Said("missions"), () => Go("missions")); if (task) Waits_(jobs, 140, -10); down += 180; }
        var news = Side(down, "homenews", "news", "News", () => Open("news")); newsDot = Flat(At(news, 126, 14, 26, 26), Fire).Cut(13); newsDot.enabled = Notes.New != null;
        Side(down + 180, "homestory", "book", Said("world"), () => Open("legend"));
        Side(876, "homechange", "cards", Said("home.change"), () => { picking = true; Open("home"); });

        // The settings and the help at the upper right, and what the player has beside them.
        var way = Box(r, Vector2.one, -right, -28, 144, 144, Vector2.one);
        var gear = Tile(way, 0, 0, 144, 144, "homesettings", Color.white, () => Open("settings")); MenuSign(At(gear, 40, 40, 64, 64), "gear", Ink);
        if (HelpWay) { var ask = Tile(way, -164, 0, 144, 144, "homehelp", Color.white, () => Open("help")); Word(At(ask, 0, 0, 144, 144), "?", 68, Fire, TextAnchor.MiddleCenter, true, false); }
        float edge = HelpWay ? -348 : -184;
        foreach (var what in Drawing ? new[] { Reward.Of.Tickets, Reward.Of.Gems, Reward.Of.Coins } : new[] { Reward.Of.Books, Reward.Of.Coins })
        {
            var pill = At(way, edge - 180, 38, 180, 68); edge -= 192; Flat(At(pill, 0, 0, 180, 68), A(Color.white, .95f)).Capsule(34); Worth(pill, 18, 16, 36, what); string n = Amount(Owned(what)); Word(At(pill, 60, 0, 102, 68), n, (int)Mathf.Min(32, 32 * 102 / Wide(n, 32)), Ink, TextAnchor.MiddleRight, true, false);
        }
        if (Progress.Problem is { } problem) Word(Box(r, Vector2.one, -right, -174, 1200, 44, Vector2.one), Said("problem." + problem), 22, new Color(.78f, .16f, .12f), TextAnchor.MiddleRight, true, false);

        // Where to go. The block keeps to the right edge; on narrow glass it becomes smaller.
        const float bw = 960, gap = 20, t = (bw - 2 * gap) / 3, th = 315; var block = Box(r, new Vector2(1, 0), -right, 40, bw, 820, new Vector2(1, 0)); block.localScale = Vector3.one * scale;
        RectTransform Way(int i, string sign, bool menu, string name, string note, string place, Action act)
        {
            // Three above; below three as well, or two wide ones as long as the draws are hidden.
            float bt = i > 2 && !Drawing ? (bw - gap) / 2 : t; var b = Tile(block, i % 3 * (bt + gap), i / 3 * (th + gap), bt, th, place, Color.white, act); var s = At(b, 34, 44, 108, 108); if (menu) MenuSign(s, sign, Fire); else Sign(s, sign, Fire);
            Word(At(b, 30, note == "" ? 220 : 188, bt - 40, 60), name, (int)Mathf.Min(44, 44 * (bt - 44) / Wide(name, 44)), Ink, thick: true, dark: false); if (note != "") Word(At(b, 30, 248, bt - 40, 40), note, 28, Lead, dark: false); return b;
        }
        int many = 0; foreach (var j in Everybody()) if (Progress.Owns(j)) many++;
        Way(0, "heroes", false, "Heroes", many == 1 ? "1 hero" : $"{many} heroes", "homeheroes", () => Open("heroes")); Way(1, "melee", false, "Team", Said("team.note"), "hometeam", () => Open("team"));
        Way(Drawing ? 3 : 2, "bag", true, Said("items"), "", "homeitems", () => Go("items"));
        if (Drawing) { var draw = Way(2, "cards", true, Said("recruit"), "", "homerecruit", () => Go("recruit")); if (ticket) Waits_(draw, t - 20, -10); var shop = Way(4, "shop", true, Said("shop"), "", "homeshop", () => Go("shop")); if (gift) Waits_(shop, t - 20, -10); }
        // The fights of the story end after their rounds: the endless fight has its own tile.
        else Way(3, "flag", true, "Endless fight", Arena.Best > 0 ? Said("end.best", Arena.Best) : "", "homeendless", () => { StoryRun.Quit(); Again(); });
        Way(Drawing ? 5 : 4, "fist", false, "Playground", "Try a hero", "homeplayground", () => { toHome = true; skillBack = null; Try(Playground.Who); });

        marked = mail ? "homemail" : task ? "homemissions" : ticket ? "homerecruit" : gift ? "homeshop" : null;
        Orange(block, bw - MainW, 820 - MainH, true, "homeplay", "Story", () => Open("chapters"), "book", true);
        if (picking) Picking(r);
    }

    /// <summary>Who stands on the home screen: every hero the player has, over the page.</summary>
    void Picking(RectTransform r)
    {
        var over = Whole(r, "Pick"); var dim = Flat(over, A(Night, .9f)); OnTap(dim, () => { picking = false; Open("home"); }); places["pickarea"] = over; var all = Box(over, Mid, 0, 0, 1920, 1080);
        Word(At(all, 0, 70, 1920, 80), Said("home.pick"), 56, White, TextAnchor.MiddleCenter, true);
        var list = Everybody(); list.RemoveAll(j => !Progress.Owns(j)); const float w = 400, gap = 40; float x = 960 - (list.Count * w + (list.Count - 1) * gap) / 2, h = Mathf.Round(w * 7 / 5);
        foreach (var job in list)
        {
            var j = job; var card = HeroCard(all, "home", job, x, 200, w); x += w + gap; places["stands" + job] = card;
            if (job == Progress.HomeHero) Flat(At(card, -6, -6, w + 12, h + 12), Fire).Round(30).Line(8);
            OnTap(Flat(At(card, 0, 0, w, h), Clear), () => { Progress.HomeHero = j; picking = false; Open("home"); });
        }
    }
}
