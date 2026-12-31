using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

/// <summary>What the screens behind the saved progress have in common: their words, the bar with what the player owns, the buttons, and the ways between them.
/// The words stand in Resources/screens.txt, one "key = words" a line, so that the UI writer changes them there and no code is touched.
/// Such a page is made anew each time it is opened, so it always shows what is so.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- words

    static Dictionary<string, string> written; static readonly HashSet<string> unsaid = new();
    /// <summary>The words of this key, {0}, {1}... filled in. A key without words shows itself.</summary>
    public static string Said(string key, params object[] with)
    {
        if (written == null)
        {
            written = new(); var file = Resources.Load<TextAsset>("screens");
            foreach (var line in (file ? file.text : "").Split('\n')) { int at = line.IndexOf('='); if (at > 0 && !line.StartsWith("//")) written[line.Substring(0, at).Trim()] = line.Substring(at + 1).Trim().Replace("\\n", "\n"); }
        }
        if (!written.TryGetValue(key, out var words)) { unsaid.Add(key); words = key; }
        return with.Length == 0 ? words : string.Format(words, with);
    }
    /// <summary>There are words for this key.</summary>
    static bool Has(string key) { if (written == null) Said("level"); return written.ContainsKey(key); }
    /// <summary>Only for checks: the keys that were asked for and have no words.</summary>
    public static string Unsaid => string.Join(" ", unsaid);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Unwritten() { written = null; unsaid.Clear(); }

    // ---------------------------------------------------------------- what the player has

    static readonly string[] Worths = { "coin", "gem", "ticket", "book" };          // in the order of Reward.Of
    static readonly Color[] WorthTones = { new(.86f, .60f, .10f), new(.55f, .34f, .84f), new(.16f, .47f, .77f), new(.18f, .62f, .35f) };
    static readonly string[] WorthKeys = { "item.coins", "item.gems", "item.tickets", "item.books" };
    /// <summary>Recruiting and the gem shop are open (Amounts.Recruiting). Until then no way leads there; the pages themselves stay and are checked.</summary>
    public static bool Drawing => Amounts.Recruiting;
    /// <summary>What the player can do something with today. The rest is saved but not shown.</summary>
    static readonly Reward.Of[] Useful = Drawing ? new[] { Reward.Of.Coins, Reward.Of.Gems, Reward.Of.Tickets, Reward.Of.Books } : new[] { Reward.Of.Coins, Reward.Of.Books };
    /// <summary>Coins and training books buy nothing while levels and stars are free (Amounts.FreeUpgrades): no wallet shows them and the shop sells no books. The bag keeps them, with words that say so.</summary>
    static bool Idle(Reward.Of what) => Amounts.FreeUpgrades && (what == Reward.Of.Coins || what == Reward.Of.Books);
    static List<Reward> Given(IReadOnlyList<Reward> all) { var list = new List<Reward>(); foreach (var r in all) if (Array.IndexOf(Useful, r.what) >= 0) list.Add(r); return list; }
    static int Owned(Reward.Of what) => what switch { Reward.Of.Coins => Progress.Coins, Reward.Of.Gems => Progress.Gems, Reward.Of.Tickets => Progress.Tickets, _ => Progress.Books };
    static string Amount(int n) => n.ToString("#,0", CultureInfo.InvariantCulture);
    Slab Worth(Transform on, float x, float y, float s, Reward.Of what) => MenuSign(At(on, x, y, s, s), Worths[(int)what], WorthTones[(int)what]);

    // ---------------------------------------------------------------- the pages

    readonly Dictionary<string, RectTransform> screens = new();
    readonly Dictionary<string, string> came = new();          // a page opened by "Go" leads back where it was opened from
    string Back_(string page) => came.TryGetValue(page, out var from) ? from : hub;
    /// <summary>Where the page of a hero leads back to: all heroes, or the summon screen it was opened from.</summary>
    string Back_Hero => came.TryGetValue("hero", out var from) ? from : "heroes";
    /// <summary>To another page, and back to this one from there.</summary>
    void Go(string page) { came[page] = open; Open(page); }

    /// <summary>The page of this name, made anew: the way back and the name at the left, what the player has of these and the way home at the right. Returns the board in the middle, on which the page stands.</summary>
    RectTransform Ledger(string name, string title, Action back, params Reward.Of[] money)
    {
        if (screens.TryGetValue(name, out var old)) { screens.Remove(name); Forget(name, ref old); }
        var all = Hall(name, out var root); screens[name] = root; Header(all, name + "back", title, back);
        var way = At(all, PageW - 40 - PillW, EdgeT, PillW, PillH); Flat(At(way, 0, 6, PillW, PillH), A(Shade, .25f)).Capsule(36).Soft(18); Flat(At(way, 0, 0, PillW, PillH), Color.white).Capsule(36); MenuSign(At(way, (PillW - IconM) / 2, (PillH - IconM) / 2, IconM, IconM), "home", Ink);
        float reach = Finger / Fitting; var finger = places[name + "home"] = At(way, (PillW - reach) / 2, -EdgeT, reach, reach); OnTap(Flat(finger, Clear), ToHome);          // the whole board is smaller on narrow glass, the finger is not
        money = Array.FindAll(money, m => !Idle(m));
        float x = PageW - 40 - PillW - Gap3 - money.Length * (WalletW + 20);
        foreach (var what in money)
        {
            var r = At(all, x, EdgeT, WalletW, PillH); x += WalletW + 20; Flat(At(r, 0, 5, WalletW, PillH), A(Shade, .2f)).Capsule(36).Soft(14); Flat(At(r, 0, 0, WalletW, PillH), Color.white).Capsule(36); Worth(r, 24, (PillH - IconM) / 2, IconM, what);
            string n = Amount(Owned(what)); Owning(Word(At(r, 76, 0, WalletW - 96, PillH), n, Into(n, TextBody, WalletW - 96), Ink, TextAnchor.MiddleRight, true, false), what);
        }
        return Middle(all, 46);
    }

    /// <summary>Home, from any page. A story fight is left with that.</summary>
    void ToHome() { StoryRun.Quit(); came.Clear(); Open("home"); }

    enum Kind_ { White, Ink }
    /// <summary>A white or a dark button with straight cut corners, in any size; the orange one is Orange. The whole of it takes the finger, never lower than Finger. can: false shows it grey and it does nothing.</summary>
    RectTransform Press(Transform on, float x, float y, float w, float h, string place, string text, Kind_ kind, Action act, bool can = true, float size = TextRow)
    {
        float more = Mathf.Max(0, Finger - h) / 2; var r = At(on, x, y - more, w, h + 2 * more); places[place] = r; var fill = !can ? Plate : kind == Kind_.Ink ? Ink : Color.white; if (can) { OnTap(Flat(r, Clear), act); r.GetComponent<Tap>().firm = true; }
        Flat(At(r, 0, more, w, h), fill).Cut(CornerS); if (can) Flat(At(r, 6, more + 6, w - 12, h - 12), A(kind == Kind_.White ? Hair : Color.white, .5f)).Cut(10).Line(1.5f);
        if (text != "") Word(At(r, 0, more, w, h), text, (int)Mathf.Min(size, size * (w - 30) / Wide(text, size)), !can ? Lead : kind == Kind_.White ? Ink : Color.white, TextAnchor.MiddleCenter, true, false);
        return r;
    }

    /// <summary>A white board with cut corners and its shadow.</summary>
    RectTransform Sheet_(Transform on, float x, float y, float w, float h, Color fill)
    {
        var r = At(on, x, y, w, h); Flat(At(r, 0, 8, w, h), A(Shade, .22f)).Cut(CornerL).Soft(28); Flat(At(r, 0, 0, w, h), fill).Cut(CornerL); return r;
    }

    /// <summary>Something waits here: a small orange square set on its point.</summary>
    Slab Waits_(Transform on, float x, float y) => Flat(At(on, x, y, 30, 30), Fire).Cut(15);

    /// <summary>The card of a hero, w wide, as tall as its drawing, with the name and the level on a dark foot.</summary>
    RectTransform HeroCard(Transform on, string page, Job job, float x, float y, float w, bool level = true)
    {
        var k = Kit.Of(job); float h = Mathf.Round(w * 7 / 5); var r = At(on, x, y, w, h); Flat(At(r, 0, 10, w, h), new Color(.08f, .04f, .08f, .36f)).Round(CornerL).Soft(32);
        Flat(At(r, 0, 0, w, h), Theirs(k)).Round(CornerL); Late(page, Draw(At(r, 0, 0, w, h), null, new Rect(0, 0, 1, 1), Color.white).Round(CornerL), k, "portrait", () => OldFace(0, w / h));
        float foot = w * .42f; Flat(At(r, 0, h - foot, w, foot), A(Night, 0)).Foot(A(Night, .9f)).Round(CornerL).free = true;
        float big = Mathf.Min(TextGreat, w * .13f), small = Mathf.Max(TextNote, w * .06f);
        Word(At(r, 24, h - small - 24 - big, w - 40, big + 8), k.hero, (int)big, Color.white, thick: true);
        string under = k.Name; if (level && Progress.Owns(job)) { string lv = Said("level", Progress.Level(job)); under = lv + "  ·  " + k.Name; if (Wide(under, Sized(small)) > w - 40) under = lv; }          // on a narrow card the class does not fit beside the level (its sign or art says it)
        Word(At(r, 26, h - small - 20, w - 40, small + 6), under, (int)small, Pale);
        Flat(At(r, 0, 0, w, h), A(Color.white, .85f)).Round(CornerL).Line(4); return r;
    }
}
