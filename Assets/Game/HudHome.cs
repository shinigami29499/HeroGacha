using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The title and the home screen (Design/UI.md, drawings 02 and 03). Home: the card of the hero who leads stands large at the left, what is done most lies under the right thumb, Story largest of all.
/// Only what the game has today stands here; the rest of the drawing comes with its rules. Until there are chapters, Story goes on with the fight there is.
/// The pages that are opened from here lead back here, those opened from the pause menu lead back there.</summary>
public partial class Hud
{
    RectTransform title, home; (Vector2 size, string hero) homeBuilt; string hub = "pause"; Sprite wash;
    static bool greeted, toHome; bool met; Slab newsDot;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void NotGreeted() => greeted = toHome = false;

    /// <summary>Once after the app has started: the title before anything else. The checks go straight into the fight, and a restart does not show it again.
    /// Back from a playground that was entered from the home screen, the home screen is there again.</summary>
    void Greet()
    {
        if (Playground.On || FindAnyObjectByType<Autopilot>()) return; if (!greeted) { greeted = true; Open("title"); } else if (toHome) { toHome = false; Open("home"); }
    }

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
        var r = At(on, x, y, 80, size); places["pausehome"] = r; Flat(r, Color.white).Capsule(size / 2); MenuSign(At(r, 19, (size - 42) / 2, 42, 42), "home", Ink); OnTap(Flat(At(r, -32, (size - 144) / 2, 144, 144), Clear), () => Open("home"));
    }

    // ---------------------------------------------------------------- the title

    void Title()
    {
        if (title) return; var r = Whole(pages, "Title"); title = r; var ground = Draw(Whole(r, "Ground"), page, new Rect(0, 0, 1, 1), Color.white); ground.raycastTarget = true; grounds.Add(ground); places["titlearea"] = (RectTransform)ground.transform; OnTap(ground, () => Open("home"));
        var all = Box(r, Mid, 0, 0, 1920, 1080); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / 1920);
        // Every hero there is, side by side, and the name of the game under them.
        var list = Everybody(); const float gap = 36; float w = Mathf.Min(430, (1840 - (list.Count - 1) * gap) / list.Count), h = w * 1156 / 668, x = 960 - (list.Count * w + (list.Count - 1) * gap) / 2;
        foreach (var job in list)
        {
            var k = Kit.Of(job); var card = At(all, x, 56 + (744 - h) / 2, w, h); Flat(At(card, 0, 10, w, h), new Color(.1f, .1f, .18f, .3f)).Round(24).Soft(34); Late("title", Draw(At(card, 0, 0, w, h), null, Behind(w / h, 668f / 1156, .5f, 0, 1), Color.white).Round(24), k, "portrait", () => OldFace(0, w / h)); x += w + gap;
        }
        Word(At(all, 0, 838, 1920, 130), "Afterquiet", 112, Ink, TextAnchor.MiddleCenter, true, false); Flat(At(all, 906, 964, 80, 7), Fire); Flat(At(all, 994, 964, 20, 7), Ink);
        Word(At(all, 0, 990, 1920, 60), "Tap to start", 36, Lead, TextAnchor.MiddleCenter, false, false);
    }

    // ---------------------------------------------------------------- the home screen

    /// <summary>The colour of the ground behind a hero's card: that of the card's own ground.</summary>
    static Color Theirs(Kit k) => k.hero == "Celestia" ? new Color(.82f, .67f, .45f) : new Color(.62f, .22f, .20f);

    void Home()
    {
        var size = ((RectTransform)pages).rect.size; var k = Hero.One ? Hero.One.Kit : Kit.Of(Job.Warrior); var want = (size, k.hero); if (home && homeBuilt == want) { newsDot.enabled = Notes.New != null; return; } homeBuilt = want; Forget("home", ref home);
        var r = Whole(pages, "Home"); home = r; var ground = Draw(Whole(r, "Ground"), page, new Rect(0, 0, 1, 1), Color.white); ground.raycastTarget = true; grounds.Add(ground);
        // The hero's colour from the left edge, running out into the paper where the tiles stand.
        var colour = Theirs(k); float unit = 1080f / Screen.height, left = Mathf.Max(40, Screen.safeArea.xMin * unit + 16), right = Mathf.Max(40, (Screen.width - Screen.safeArea.xMax) * unit + 16), wide = size.x;
        var fade = At(r, 0, 0, Mathf.Min(1400, wide * .62f), 1080); fade.anchorMin = Vector2.zero; fade.anchorMax = new Vector2(0, 1); fade.sizeDelta = new Vector2(fade.sizeDelta.x, 0); fade.pivot = new Vector2(0, .5f); fade.anchoredPosition = Vector2.zero; Flat(fade, colour).Far(A(colour, 0)).Ramp(.52f, 1).free = true;

        // The card of the hero who leads; a tap opens the hero's page.
        const float ch = 1000, cw = ch * 668 / 1156; float cx = left + 232; var card = At(r, cx, 40, cw, ch); places["homehero"] = card; Flat(At(card, 0, 14, cw, ch), new Color(.08f, .04f, .08f, .42f)).Round(28).Soft(40);
        Late("home", Draw(At(card, 0, 0, cw, ch), null, new Rect(0, 0, 1, 1), Color.white).Round(28), k, "portrait", () => OldFace(0, cw / ch)); Flat(At(card, 0, 0, cw, ch), A(Color.white, .85f)).Round(28).Line(4);
        OnTap(Flat(At(card, 0, 0, cw, ch), Clear), () => Turn(k.job));
        Flat(At(card, 0, ch - 210, cw, 210), A(Night, 0)).Foot(A(Night, .9f)).Round(28).free = true;
        Word(At(card, 30, ch - 150, cw - 60, 90), k.hero, 76, Color.white, thick: true); Word(At(card, 32, ch - 62, cw - 60, 40), Element(k).word + " " + k.Name.ToLower(), 30, Pale);

        // Now and then, at the left edge.
        RectTransform Side(float y, string place, string sign, string name, Action act) { var t = Tile(r, left, y, 168, 156, place, A(Color.white, .95f), act); MenuSign(At(t, 52, 22, 64, 64), sign, Ink); Word(At(t, 0, 100, 168, 40), name, 28, Ink, TextAnchor.MiddleCenter, true, false); return t; }
        var news = Side(48, "homenews", "news", "News", () => Open("news")); newsDot = Flat(At(news, 126, 14, 26, 26), Fire).Cut(13); newsDot.enabled = Notes.New != null;
        Side(228, "homestory", "book", "Records", () => Open("legend"));

        // The settings and the help at the upper right.
        var way = Box(r, Vector2.one, -right, -28, 144, 144, Vector2.one);
        var gear = Tile(way, 0, 0, 144, 144, "homesettings", Color.white, () => Open("settings")); MenuSign(At(gear, 40, 40, 64, 64), "gear", Ink);
        if (HelpWay) { var ask = Tile(way, -164, 0, 144, 144, "homehelp", Color.white, () => Open("help")); Word(At(ask, 0, 0, 144, 144), "?", 68, Fire, TextAnchor.MiddleCenter, true, false); }

        // Where to go. The block keeps to the right edge; on narrow glass it becomes smaller.
        const float bw = 960, gap = 20, t = (bw - 2 * gap) / 3; var block = Box(r, new Vector2(1, 0), -right, 40, bw, 840, new Vector2(1, 0)); float room = wide - right - (cx + cw + 40); block.localScale = Vector3.one * Mathf.Clamp(room / bw, .7f, 1);
        void Way(int i, string sign, bool menu, string name, string note, string place, Action act)
        {
            var b = Tile(block, i * (t + gap), 210, t, 330, place, Color.white, act); var s = At(b, 34, 40, 96, 96); if (menu) MenuSign(s, sign, Fire); else Sign(s, sign, Fire);
            Word(At(b, 30, note == "" ? 250 : 210, t - 40, 60), name, 44, Ink, thick: true, dark: false); if (note != "") Word(At(b, 30, 268, t - 40, 40), note, 28, Lead, dark: false);
        }
        int many = Everybody().Count; Way(0, "heroes", false, "Heroes", many == 1 ? "1 hero" : $"{many} heroes", "homeheroes", () => Open("heroes")); Way(1, "melee", false, "Team", "positions", "hometeam", () => Open("team")); Way(2, "fist", false, "Playground", "Try a hero", "homeplayground", () => { toHome = true; Try(Playground.Who); });

        var story = At(block, 0, 560, bw, 280); places["homeplay"] = story; Flat(At(story, 0, 10, bw, 280), new Color(.45f, .16f, .02f, .34f)).Cut(36).Soft(30);
        var face = Flat(At(story, 0, 0, bw, 280), new Color(1, .55f, .18f)).Cut(36).Foot(new Color(.91f, .37f, .07f)); Flat(At(story, 16, 16, bw - 32, 248), A(Color.white, .38f)).Cut(26).Line(3); OnTap(face, () => Open(""));
        MenuSign(At(story, 70, 70, 140, 140), "book", Color.white); Word(At(story, 260, 66, 640, 150), "Story", 120, Color.white, thick: true, dark: false);
    }
}
