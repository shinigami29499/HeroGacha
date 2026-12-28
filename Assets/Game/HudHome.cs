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

    /// <summary>The chapter to go on with: the first open one whose fight is not won, or the last one when all are won.</summary>
    int Next_ { get { int at = 0; for (int i = 0; i < Chapters.Count; i++) if (StoryRun.Open(i)) { at = i; if (!StoryRun.Won(i)) break; } return at; } }

    /// <summary>A place, not a page (coordinator, 29 December 2026, after the owner's wish for something to be inside of): one painted view fills the glass, the menu stands without boxes at the right edge, Story first and largest. The middle stays free until the heroes can stand and move there.</summary>
    void Home()
    {
        var size = ((RectTransform)pages).rect.size; int next = Next_;
        // What waits for the player: a small orange square beside its name.
        bool mail = false, task = false; foreach (var l in Progress.Mail) mail |= !l.taken; foreach (var m in Progress.Missions) task |= Due(m);
        bool ticket = Drawing && Progress.Tickets > 0, gift = Progress.GiftReady; int many = 0; foreach (var j in Everybody()) if (Progress.Owns(j)) many++;
        string state = $"{next} {many} {Progress.Coins} {Progress.Gems} {Progress.Tickets} {Progress.Books} {mail} {task} {ticket} {gift} {Progress.Problem}";
        var want = (size, state); if (home && homeBuilt == want) { newsDot.enabled = Notes.New != null; return; } homeBuilt = want; Forget("home", ref home);
        float unit = 1080f / Screen.height, left = Mathf.Max(56, Screen.safeArea.xMin * unit + 24), right = Mathf.Max(56, (Screen.width - Screen.safeArea.xMax) * unit + 24);
        var r = Whole(pages, "Home"); home = r; const float Own_ = 2048f / 944; float shape = size.x / size.y;
        var view = Draw(Whole(r, "Place"), null, new Rect(0, 0, 1, 1), Color.white); view.raycastTarget = true; larges.Add(new Large { page = "home", on = view, file = "Places/home", part = shape < Own_ ? new Rect(1 - shape / Own_, 0, shape / Own_, 1) : new Rect(0, (1 - Own_ / shape) / 2, 1, Own_ / shape), old = () => default });
        Whole(r, "Petals").gameObject.AddComponent<Petals>().Begin(size);

        // The upper right: the settings, the help, the letters, and what the player has.
        RectTransform Corner_(float back, string place, Action act) { var c = Box(r, Vector2.one, -right + 40 - back, -8, 144, 144, Vector2.one); places[place] = c; OnTap(Flat(At(c, 0, 0, 144, 144), Clear), act); return c; }
        MenuSign(At(Corner_(0, "homesettings", () => Open("settings")), 44, 44, 56, 56), "gear", White); float edge = 144;
        if (HelpWay) { Word(At(Corner_(edge, "homehelp", () => Open("help")), 0, 0, 144, 144), "?", 60, White, TextAnchor.MiddleCenter, true); edge += 144; }
        var post = Corner_(edge, "homemail", () => Go("mail")); MenuSign(At(post, 44, 44, 56, 56), "mail", White); if (mail) Dot(post, 90, 30); edge += 144;
        foreach (var what in Drawing ? new[] { Reward.Of.Tickets, Reward.Of.Gems, Reward.Of.Coins } : new[] { Reward.Of.Books, Reward.Of.Coins })
        {
            string n = Amount(Owned(what)); float w = Wide(n, 36) + 60; edge += w + 34; var has = Box(r, Vector2.one, -right + 40 - edge + w, -46, w, 68, Vector2.one); Worth(has, 0, 12, 44, what); Word(At(has, 56, 0, w, 68), n, 36, White, TextAnchor.MiddleLeft, true);
        }
        if (Progress.Problem is { } problem) Word(Box(r, new Vector2(0, 1), left, -152, 1200, 44, new Vector2(0, 1)), Said("problem." + problem), 26, Ember, TextAnchor.MiddleLeft, true);

        // The upper left: what is read now and then.
        float x = left - 20;
        RectTransform Read(string place, string sign, bool menu, string name, Action act) { float w = 104 + Wide(name, 36) + 40; var c = At(r, x, 8, w, 144); places[place] = c; var s = At(c, 20, 44, 56, 56); if (menu) MenuSign(s, sign, White); else Sign(s, sign, White); Word(At(c, 94, 0, w - 94, 144), name, 36, White, TextAnchor.MiddleLeft, true); OnTap(Flat(At(c, 0, 0, w, 144), Clear), act); x += w; return c; }
        Read("homestory", "flag", true, Said("world"), () => Open("legend")); var news = Read("homenews", "news", true, "News", () => Open("news")); newsDot = Dot(news, news.sizeDelta.x - 34, 36); newsDot.enabled = Notes.New != null;
        void Play() { toHome = true; skillBack = null; Try(Playground.Who); } if (Drawing) Read("homeplayground", "fist", false, "Playground", Play);

        // The menu at the right edge, over the dark that is painted into the picture.
        const float Column = 640, First = 172, Step = 145; var menu_ = Box(r, Vector2.one, -right, -153, Column, First + 5 * Step, Vector2.one);
        var story = At(menu_, -120, 0, Column + 120, First - 1); places["homeplay"] = story; MenuSign(At(story, Column, 20, 120, 120), "book", Fire); Word(At(story, 0, 6, Column - 24, 92), "Story", 78, White, TextAnchor.MiddleRight, true);
        string where = Chapters.Count > next ? $"Chapter {next + 1}  \u00b7  {Chapters[next].title}" : ""; Word(At(story, 0, 98, Column - 24, 48), where, (int)Mathf.Min(33, 33 * (Column - 24) / Mathf.Max(1, Wide(where, 33))), Dim, TextAnchor.MiddleRight); Flat(At(story, Column - 24 - 110, 156, 110, 6), Fire); OnTap(Flat(At(story, 0, 0, Column + 120, First - 1), Clear), () => Open("chapters")); Slide(story, 40);
        int row = 0;
        RectTransform Way(string sign, bool menu, string name, string note, string place, bool waits, Action act)
        {
            var c = At(menu_, 160, First + row++ * Step, Column - 160, Step - 1); places[place] = c; var s = At(c, Column - 160 - 98, 36, 72, 72); if (menu) MenuSign(s, sign, White); else Sign(s, sign, White); const float To = Column - 160 - 144;
            Word(At(c, 0, note == "" ? 40 : 18, To, 64), name, 48, White, TextAnchor.MiddleRight, true); if (note != "") Word(At(c, 0, 82, To, 42), note, 30, Dim, TextAnchor.MiddleRight); if (waits) Dot(c, To - Wide(name, 48) - 56, 59); OnTap(Flat(At(c, 0, 0, Column - 160, Step - 1), Clear), act); Slide(c, 40 + row * 10); return c;
        }
        Way("heroes", false, "Heroes", many == 1 ? "1 hero" : $"{many} heroes", "homeheroes", false, () => Open("heroes")); Way("melee", false, "Team", Said("team.note"), "hometeam", false, () => Open("team"));
        if (Drawing) Way("cards", true, Said("recruit"), "", "homerecruit", ticket, () => Go("recruit")); Way("tasks", true, Said("missions"), "", "homemissions", task, () => Go("missions")); Way("bag", true, Said("items"), "", "homeitems", false, () => Go("items"));
        if (!Drawing) Way("fist", false, "Playground", "Try a hero", "homeplayground", false, Play);

        // The lower left: the gift of the day.
        var free = Box(r, Vector2.zero, left, 48, 440, 144, Vector2.zero); places["homeshop"] = free; Flat(At(free, 0, 0, 440, 144), A(Night, .62f)).Cut(18); Flat(At(free, 0, 0, 8, 144), gift ? Fire : Dim); MenuSign(At(free, 38, 32, 80, 80), "star", gift ? Gold : Dim); Word(At(free, 142, 0, 280, 144), Said("shop.gift"), 42, gift ? White : Dim, TextAnchor.MiddleLeft, true); if (gift) Dot(free, 408, -10); OnTap(Flat(At(free, 0, 0, 440, 144), Clear), () => Go("shop"));

        marked = mail ? "homemail" : task ? "homemissions" : ticket ? "homerecruit" : gift ? "homeshop" : null;
        Slab Dot(RectTransform on, float at, float y) => Flat(At(on, at, y, 26, 26), Fire).Cut(13);
    }
}

/// <summary>A few petals that drift over the home screen. They have a canvas of their own, so that only they are drawn anew while the page stands still. Whoever has switched off the shaking of the picture sees them lie still.</summary>
public class Petals : MonoBehaviour
{
    const int Many = 14; readonly RectTransform[] all = new RectTransform[Many]; readonly float[] seed = new float[Many]; Vector2 size;
    public void Begin(Vector2 glass)
    {
        size = glass; gameObject.AddComponent<Canvas>(); var dice = new System.Random(4);
        for (int i = 0; i < Many; i++)
        {
            var r = all[i] = (RectTransform)new GameObject("Petal", typeof(RectTransform)).transform; r.SetParent(transform, false); r.anchorMin = r.anchorMax = Vector2.zero; float s = 11 + (float)dice.NextDouble() * 11; r.sizeDelta = new Vector2(s, s * .6f); seed[i] = (float)dice.NextDouble() * 100;
            var leaf = r.gameObject.AddComponent<Slab>(); leaf.color = new Color(1, .89f, .85f, .55f + .3f * (float)dice.NextDouble()); leaf.raycastTarget = false; leaf.Capsule(s * .3f);
        }
        Drift(0);
    }
    void Update() { if (FollowCam.Shaking) Drift(Time.unscaledTime); }
    void Drift(float t)
    {
        for (int i = 0; i < Many; i++)
        {
            float own = seed[i], pace = 16 + own % 7 * 3, wide = size.x + 80, high = size.y + 80, x = Mathf.Repeat(own * 97 + t * pace, wide) - 40, y = high - Mathf.Repeat(own * 53 + t * pace * .7f, high) - 40;
            all[i].anchoredPosition = new Vector2(x + Mathf.Sin(t * .5f + own) * 18, y); all[i].localEulerAngles = new Vector3(0, 0, own * 40 + Mathf.Sin(t * .7f + own * 2) * 50);
        }
    }
}
