using UnityEngine;

/// <summary>The one interface scale (owner, 1 January 2027; Design/UI.md, "One interface scale"). Font, text sizes by role, icon and button sizes, spacing, corners and colours of every screen.
/// No screen sets its own numbers for these: a new need is added here first. Sizes are units of the sheet (HudSize.cs): 1 unit is 0.8 points of 1080. Tools/ui_scale.py looks for numbers that slipped past.</summary>
public partial class Hud
{
    // ---- letters. The font: Roboto Medium (plain), Roboto Bold (heavy: names, heads, buttons, numbers). Both are set on the Hud object; no screen takes another.

    /// <summary>Counts, times, levels, small labels. The smallest there is (24 points).</summary>
    const int TextNote = 30;
    /// <summary>Text that is read: descriptions, explanations, second lines.</summary>
    const int TextBody = 32;
    /// <summary>Names of rows and tiles, words on buttons.</summary>
    const int TextRow = 38;
    /// <summary>Names of pages, heads of panels, names of heroes on cards.</summary>
    const int TextHead = 44;
    /// <summary>The one title of a panel or a page that is larger than its heads; the chosen way of the home menu.</summary>
    const int TextTitle = 54;
    /// <summary>A large number or name that is what the page is about.</summary>
    const int TextGreat = 64;
    /// <summary>"Victory", "Defeat", "Paused".</summary>
    const int TextHuge = 84;
    /// <summary>The name of the game on the title page.</summary>
    const int TextLogo = 112;
    /// <summary>The size for words that must stand in this width: that of their role, smaller only where they would not fit.</summary>
    int Into(string text, int size, float width) => (int)Mathf.Min(size, size * width / Wide(text, size));

    // ---- icons (the side of their square)

    /// <summary>The class on an enemy's bar and other marks inside the fight.</summary>
    const float IconXS = 26;
    /// <summary>A mark beside words.</summary>
    const float IconS = 32;
    /// <summary>In a button, a pill or a wallet.</summary>
    const float IconM = 44;
    /// <summary>A sign that is a button by itself: the row at the top of the home screen.</summary>
    const float IconL = 52;
    /// <summary>On a tile.</summary>
    const float IconXL = 64;

    // ---- buttons. What the finger can hit is never lower than Finger (a button) or RowOf (a row of a list).

    /// <summary>The one main button of a page, and the one inside a card, a panel or a strip (Orange).</summary>
    const float MainW = 450, MainH = 120, SmallW = 290, SmallH = 84;
    /// <summary>The Back button.</summary>
    const float BackW = 128, BackH = 80;
    /// <summary>A round pill in the head of a page: home, and each thing of the wallet.</summary>
    const float PillW = 128, PillH = 72, WalletW = 212;
    /// <summary>The round ways of the home menu, the chosen one and the others.</summary>
    const float RingChosen = 124, Ring = 100;
    /// <summary>How far apart the signs and ways of the home menu stand, and so what the finger can hit of each.</summary>
    const float Close = TouchClose / Size;

    // ---- spacing and corners

    const float Gap1 = 8, Gap2 = 16, Gap3 = 24, Gap4 = 32;
    /// <summary>Corners, rounded or cut: of small things (chips, buttons), of cards and tiles, of panels.</summary>
    const float CornerS = 12, CornerM = 18, CornerL = 26;

    // ---- colours. A hero's own colours are in Theme, Theirs and Dusks (HudParts.cs, HudHome.cs).

    static readonly Color White = new(.97f, .98f, 1), Dim = new(.72f, .76f, .82f), Pale = new(.79f, .81f, .84f), Night = new(.03f, .035f, .055f), Clear = new(1, 1, 1, 0),
        Fire = new(1, .50f, .13f), Amber = new(.97f, .47f, .13f), Gold = new(1, .78f, .36f), Sky = new(.50f, .87f, 1), Ember = new(1, .60f, .06f),
        Paper = new(.935f, .94f, .95f), Plate = new(.86f, .875f, .895f), Ink = new(.11f, .12f, .15f), Lead = new(.42f, .45f, .50f), Hair = new(.62f, .65f, .70f),
        Slate = new(.09f, .10f, .14f, .94f), Pit = new(.075f, .07f, .11f);
    /// <summary>The shadow under a tile, a card or a button.</summary>
    static readonly Color Shade = new(.1f, .1f, .18f, .28f);
    static Color A(Color c, float a) => new(c.r, c.g, c.b, a);
}
