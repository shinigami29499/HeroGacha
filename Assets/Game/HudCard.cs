using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>The whole card of a hero, as large as the glass allows, on dark ground. A tap on the hero opens it (the page of the hero, the page of a chapter), a tap anywhere leads back.
/// Whoever has a clip "loop" beside the drawing "portrait" moves here (Design/cards/MOVING.md), everybody else stays a drawing. The drawing is there at once; the clip begins with the same picture and comes softly over it. Celestia stands lower in her clip than on her card, so here its first picture "still" takes the place of the drawing.
/// One player at a time and only while this page is open. Where the phone saves its battery, or the clip cannot be played or does not look like the drawing, the drawing stays.
/// The clip has 24 pictures a second, so the page may rest like any other (HudRest.cs).</summary>
public partial class Hud
{
    string cardHero = "Lin", cardArt = "lin", cardFrom = "hero";          // whose card, the folder of the drawings, and the page it was opened from
    string loopFile;                                  // the clip this page wants to show, null for none
    Large cardOn; Slab loopOn; ResourceRequest loopLoad; VideoPlayer loop; VideoClip loopClip; RenderTexture loopInto; int loopAt = -1; bool loopRuns, loopAway;          // loopAt: when the first picture came, -1 before; loopRuns: it was looked at and is good; loopAway: the game is in the background

    /// <summary>Opens the card of this hero over the page that is open now. art: the folder of the drawings.</summary>
    public static void ShowCard(string hero, string art) { if (!one || art == null || Page == "card") return; one.cardHero = hero; one.cardArt = art; one.cardFrom = Page; Open("card"); }

    void CardPage()
    {
        if (screens.TryGetValue("card", out var old)) { screens.Remove("card"); Forget("card", ref old); } EndLoop();
        var root = Whole(pages, "Card"); screens["card"] = root; var ground = Flat(Whole(root, "Ground"), new Color(.045f, .05f, .075f)); ground.raycastTarget = true;
        var all = Box(root, Mid, 0, 0, PageW, PageH); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / PageW);

        // The blocks of the other pages, only just seen, so that the card is the one bright thing.
        var (tone, deep) = Blocks_[Own(cardHero)];
        void Lean(float x, float y, float w, float h) => Flat(At(all, x / Size, y / Size, w / Size, h / Size), A(tone, .16f)).Foot(A(deep, .16f)).lean = h / Size * .25f;
        Lean(250, 130, 520, 300); Lean(1190, 640, 520, 300);

        // The card, 5:7.
        const float H = PageH - 64, W = H * 5 / 7; var r = At(all, PageW / 2 - W / 2, 32, W, H); Slide(r, 50); Flat(At(r, 0, 10, W, H), A(Color.black, .6f)).Round(18).Soft(40); Flat(At(r, 0, 0, W, H), Night).Round(18);
        var s = Draw(At(r, 0, 0, W, H), null, new Rect(0, 0, 1, 1), Color.white).Round(18); larges.Add(cardOn = new Large { page = "card", on = s, file = "Cards/" + cardArt + (cardArt == "celeste" ? "/still" : "/portrait"), part = s.part, window = W / H, old = () => OldFace(0, W / H) });
        loopOn = Draw(At(r, 0, 0, W, H), null, new Rect(0, 0, 1, 1), A(Color.white, 0)).Round(18); loopOn.enabled = false; Flat(At(r, 0, 0, W, H), A(Color.white, .85f)).Round(18).Line(3);

        // A tap anywhere leads back. A pane of its own: what is touched becomes smaller for a moment, and the ground must not.
        OnTap(Flat(Whole(root, "Close"), Clear), () => Open(cardFrom)); all = Box(root, Mid, 0, 0, PageW, PageH); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / PageW);

        // The way back and the name.
        var way = At(all, 40, 28, 118, 64); places["cardback"] = way; Flat(way, Color.white).Capsule(32); Sign(At(way, 40, 13, 38, 38), "back", Ink); var tap = Flat(At(way, -26, -28, 170, Finger), Clear); OnTap(tap, () => Open(cardFrom)); places["cardbackarea"] = tap.rectTransform;
        Word(At(all, 184, 28, 380, 64), cardHero, 42, Color.white, thick: true, dark: false); Flat(At(all, 184, 94, 56, 6), Fire); Flat(At(all, 246, 94, 14, 6), Color.white); TitleOf(all, cardHero, 184, 108, 390, 34, TextAnchor.MiddleLeft);

        string file = "Cards/" + cardArt + "/loop"; loopFile = broken.Contains(file) || Saving ? null : file;
    }

    /// <summary>A small sign on a page that tells of the card behind a tap on the hero.</summary>
    void CardWay(RectTransform all, float x, float y, string place, string hero, string art)
    {
        var r = At(all, x, y, 88, 88); Flat(At(r, 0, 5, 88, 88), new Color(.1f, .1f, .18f, .3f)).Capsule(44).Soft(16); Flat(At(r, 0, 0, 88, 88), Color.white).Capsule(44); MenuSign(At(r, 20, 20, 48, 48), "cards", Ink);
        var tap = Flat(At(r, (88 - Finger) / 2, (88 - Finger) / 2, Finger, Finger), Clear); OnTap(tap, () => ShowCard(hero, art)); places[place] = tap.rectTransform;
    }

    /// <summary>Every picture: loads the clip, looks at its first picture, brings it over the drawing, and gives all back when the page is no longer seen or the game goes to the background.</summary>
    void Loops()
    {
        if (!loopOn || !loopOn.gameObject.activeInHierarchy || loopAway) { EndLoop(); return; }
        if (open != "card") { if (loop && loop.isPlaying) loop.Pause(); return; }          // on its way out the last picture stays
        if (loopFile == null || !cardOn.held) return;
        if (!loop)
        {
            loopLoad ??= Resources.LoadAsync<VideoClip>(loopFile); if (!loopLoad.isDone) return; loopClip = loopLoad.asset as VideoClip; loopLoad = null; if (!loopClip) { loopFile = null; return; }          // no clip for this hero
            loopInto = new RenderTexture((int)loopClip.width, (int)loopClip.height, 0) { name = "Loop" }; loop = gameObject.AddComponent<VideoPlayer>(); loop.playOnAwake = false; loop.source = VideoSource.VideoClip; loop.clip = loopClip; loop.isLooping = true; loop.skipOnDrop = true;
            loop.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime; loop.audioOutputMode = VideoAudioOutputMode.None; loop.renderMode = VideoRenderMode.RenderTexture; loop.aspectRatio = VideoAspectRatio.Stretch; loop.targetTexture = loopInto;
            loop.errorReceived += (_, why) => NoLoop(why); loop.sendFrameReadyEvents = true; loop.frameReady += (p, _) => { loopAt = Time.frameCount; p.sendFrameReadyEvents = false; }; loop.Play(); return;
        }
        if (!loopRuns)
        {
            if (loopAt < 0 || Time.frameCount - loopAt < 2) return; float off = LoopApart(); if (off > Alike) { NoLoop($"its first picture is {off:0} of 255 from the drawing"); return; }          // never a black card
            loopRuns = true; loopOn.picture = loopInto; loopOn.color = A(Color.white, 0); loopOn.enabled = true; loopOn.SetAllDirty();
        }
        if (loopOn.color.a < 1) loopOn.color = A(Color.white, Mathf.MoveTowards(loopOn.color.a, 1, Tick / Coming));
    }

    void NoLoop(string why) { Debug.LogWarning($"Moving card {loopFile}: {why}, the drawing stays"); if (loopFile != null) broken.Add(loopFile); loopFile = null; EndLoop(); }

    /// <summary>The player, its picture and the clip go. The wish for the clip stays, so that it begins anew when the game comes back.</summary>
    void EndLoop()
    {
        loopLoad = null; if (!loop && !loopInto) return;          // a clip still on its way is let go, so that it never lands on the card of another hero; it is only a name and is read while it plays
        if (loopOn) { loopOn.picture = null; loopOn.enabled = false; loopOn.SetAllDirty(); } if (loop) { loop.Stop(); loop.targetTexture = null; Destroy(loop); } loop = null;
        if (loopInto) { loopInto.Release(); Destroy(loopInto); } loopInto = null; if (loopClip) Resources.UnloadAsset(loopClip); loopClip = null; loopAt = -1; loopRuns = false;
    }
    void OnApplicationPause(bool away) => loopAway = away;

    /// <summary>How far the clip is from the drawing now: mean difference of 255 over a small copy.</summary>
    float LoopApart()
    {
        var a = Small_(loopInto, RenderTextureReadWrite.sRGB, new Rect(0, 0, 1, 1)); var b = Small_(cardOn.held, RenderTextureReadWrite.sRGB, cardOn.part);
        float sum = 0; for (int i = 0; i < a.Length; i++) sum += Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b); return sum / a.Length / 3;
    }

    /// <summary>Only for checks: whether the card moves and is fully seen, which picture of the clip stands there, how far it is from the drawing (-1: no clip), and how much of clips is in memory.</summary>
    public static (bool runs, long frame, float off, int held) Loop => (one.loopRuns && one.loopOn && one.loopOn.color.a >= 1, one.loop ? one.loop.frame : -1, one.loopRuns ? one.LoopApart() : -1, (one.loop ? 1 : 0) + (one.loopInto ? 1 : 0) + (one.loopClip ? 1 : 0));
}
