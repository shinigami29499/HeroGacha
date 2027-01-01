using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>The team page (owner, 1 January 2027: "remove drag drop. remove stat boos per position. hello picked now auto take best position / twin count as 2 hero"): at the left the field with the team as it will stand in the fight, at the right the faces of all heroes.
/// A tap on a face takes the hero into the team or out of it; so does a tap on a figure of the field. Nobody is placed by hand: Formation.Stand says where everybody stands, Progress who is in the team.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the page

    /// <summary>One figure of the team on the field; the two sisters of Evamor have one each. spot, goal: where the model is and where it belongs, in metres of the field.</summary>
    class Card { public Job job; public Hero.Half half; public RectTransform at; public GameObject body; public Text name; public Vector3 spot, goal; public string Name => half == Hero.Half.Eva ? "Eva" : half == Hero.Half.Mor ? "Mor" : Kit.Of(job).hero; }
    readonly List<Card> cards = new(); Text when, many_; RectTransform teamAll, teamFaces, teamChips; (Vector2 size, float scale) teamFramed; float refusing;          // refusing: the count glows red for so long, no room
    const float FieldX = 40, FieldY = 150, ChipsX = 240;
    static float FieldW => Mathf.Round(PageW * .55f) - 40;
    static float FieldH => PageH - EdgeB - FieldY - 80;

    void TeamPage()
    {
        var glass = (((RectTransform)pages).rect.size, pages.GetComponent<Canvas>().scaleFactor); bool fresh = open != "team";
        if (!screens.ContainsKey("team") || teamFramed != glass)
        {
            EndStage(); if (screens.TryGetValue("team", out var old)) { screens.Remove("team"); Forget("team", ref old); }
            teamFramed = glass; teamAll = Hall("Team", out var root); screens["team"] = root; Header(teamAll, "teamback", "", () => Open(Back_("team")));
            Field(teamAll); teamChips = At(teamAll, ChipsX, 0, PageW - 40 - ChipsX, Finger); float x = FieldX + FieldW + 48; teamFaces = At(teamAll, x, FieldY, PageW - 40 - x, PageH - EdgeB - FieldY); fresh = true;
        }
        Stage_(); Sync(fresh); Teams_();
    }

    /// <summary>The field and the line under it, once for a glass.</summary>
    void Field(RectTransform all)
    {
        float wide = FieldW, high = FieldH; fieldAt = At(all, FieldX, FieldY, wide, high); Flat(At(fieldAt, 0, 10, wide, high), A(Shade, .35f)).Round(CornerL).Soft(40); fieldOn = Draw(At(fieldAt, 0, 0, wide, high), null, new Rect(0, 0, 1, 1), Color.white).Round(CornerL);
        Sign(At(fieldAt, 28, 22, IconM, IconM), "heroes", White); many_ = Word(At(fieldAt, 28 + IconM + Gap2, 20, 160, 48), "", TextHead, White, thick: true);          // how many of the places are taken
        when = Word(At(all, FieldX, FieldY + high + Gap2, wide, 48), "", TextBody, Lead, dark: false);
    }

    /// <summary>A hero comes into the team or leaves it. Refused when there is no room, or nobody would be left.</summary>
    void PickHero(Job job)
    {
        bool there = Array.IndexOf(Progress.Team, job) >= 0, done = there ? Progress.Leave(job) : Progress.Join(job);
        Sound.Play(!done ? Cue.NoPlace : there ? Cue.PageBack : Cue.HeroSet); if (!done) { refusing = 1; return; } Sync(false); Teams_();
    }

    /// <summary>The saved teams above the field; another one walks onto it.</summary>
    void Teams_() => TeamChips(teamChips, () => { Sync(false); Teams_(); });

    /// <summary>The page shows the team as it is saved now. atOnce: nobody walks there.</summary>
    void Sync(bool atOnce)
    {
        var bodies = Formation.Stand(Progress.Team);
        for (int i = cards.Count - 1; i >= 0; i--) if (!bodies.Exists(b => b.job == cards[i].job && b.half == cards[i].half)) { Gone(cards[i]); cards.RemoveAt(i); }
        foreach (var b in bodies)
        {
            var k = cards.Find(c => c.job == b.job && c.half == b.half); bool came = k == null; if (came) cards.Add(k = Stand_(b.job, b.half)); k.goal = Spot_(b.column, b.index, b.count); if (came || atOnce) k.spot = k.goal; if (came && !atOnce) Glad(k);
        }
        cards.Sort((a, b) => b.goal.z.CompareTo(a.goal.z)); foreach (var k in cards) { k.at.SetAsLastSibling(); Put_(k); }          // whoever stands nearer lies over the one behind
        many_.text = Progress.Taken + " / " + Amounts.TeamMost;
        // Another hero comes with the next fight, so the page says so while those on the court are not the ones chosen.
        bool others = false; if (Hero.Team.Count > 0) { var live = new HashSet<Job>(); foreach (var h in Hero.Team) if (h) live.Add(h.half != Hero.Half.None ? Job.Supporter : h.job); others = !live.SetEquals(Progress.Fielded()); }
        when.text = others ? Said("members.note") : "";
        TeamFaces();
    }

    /// <summary>The faces of all heroes: a gold ring and a star on who is in the team, dark who finds no room.</summary>
    void TeamFaces()
    {
        Clean(teamFaces); var every = Everybody(); const int Across = 4; float wide = teamFaces.sizeDelta.x, d = Mathf.Min(240, (wide - 7 - (Across - 1) * Gap3) / Across), row = d + 56 + Gap2;
        float whole = (every.Count + Across - 1) / Across * row, seen = teamFaces.sizeDelta.y; var sheet = At(teamFaces, 0, 0, wide, Mathf.Max(seen, whole)); ScrollRect push = null;
        if (whole > seen) { var view = Flat(At(teamFaces, -8, -8, wide + 16, seen + 8), Clear); view.raycastTarget = true; view.transform.SetAsFirstSibling(); if (!teamFaces.TryGetComponent(out RectMask2D _)) teamFaces.gameObject.AddComponent<RectMask2D>(); push = teamFaces.TryGetComponent(out ScrollRect s) ? s : teamFaces.gameObject.AddComponent<ScrollRect>(); push.content = sheet; push.viewport = teamFaces; push.horizontal = false; push.scrollSensitivity = 40; }
        for (int i = 0; i < every.Count; i++)
        {
            var job = every[i]; var k = Kit.Of(job); bool there = Array.IndexOf(Progress.Team, job) >= 0, may = there || Progress.Fits(job);
            var r = At(sheet, i % Across * (d + Gap3), 8 + i / Across * row, d, d + 56); places["pick" + job] = r;
            if (there) Flat(At(r, -7, -7, d + 14, d + 14), Fire).Cut(CornerM);
            Draw(At(r, 0, 0, d, d), Head(k), may ? Color.white : new Color(.45f, .45f, .5f)).Cut(CornerS); ClassTile(r, 8, 8, 56, job);
            if (there) { var star = At(r, d - 62, 8, 54, 54); Flat(star, A(Night, .75f)).Capsule(27); Member(star, 11, 11, IconS, Gold); }
            if (Amounts.Places(job) > 1) { var two = At(r, d - 78, d - 56, 70, 48); Flat(two, A(Night, .8f)).Cut(CornerS); Word(At(two, 0, 0, 70, 48), "x" + Amounts.Places(job), TextBody, White, TextAnchor.MiddleCenter, true, false); }          // the two sisters take two places
            Word(At(r, 0, d + 6, d, 48), k.hero, Into(k.hero, TextRow, d), may ? Ink : Lead, TextAnchor.MiddleCenter, true, false);
            OnTap(Flat(At(r, 0, 0, d, d + 56), Clear), () => PickHero(job)); if (push) r.GetChild(r.childCount - 1).GetComponent<Tap>().late = true;
        }
    }
    /// <summary>The name of a hero, with the number of the place only if the same hero stands in the team more than once.</summary>
    public static string Called(Hero h) { int n = 0; foreach (var x in Hero.Team) if (x.half != Hero.Half.Mor && x.Kit.hero == h.Kit.hero) n++; return n > 1 ? h.Kit.hero + " " + (h.Place + 1) : h.Kit.hero; }

    // ---------------------------------------------------------------- the field

    // The heroes stand on a floor of their own far away from the court, seen from above as in the fight; its picture lies on the page. The floor is a sheet of the interface laid flat, so its marks have the shapes of all the others.
    const float LaneM = 1.75f, ApartM = 2.1f, Unit_ = .01f, Slant = 42;          // metres: width of a column, from one hero to the next; units of the floor; degrees the view looks down
    /// <summary>Metres the picture is high: on a narrow field more, so that all three columns are seen.</summary>
    static float SeenM => Mathf.Max(4.7f, 6.7f * FieldH / FieldW);          // little more than three heroes in a column need, so that they are large
    static readonly Vector3 Away_ = new(400, 0, 0);
    GameObject stage; Camera eye; RenderTexture seenField; Slab fieldOn; RectTransform fieldAt, floor_;
    static float LaneMid(int column) => (2 - column) * LaneM - .45f;          // column 1 at the right, next to the enemies
    /// <summary>Each column has its own colour (owner, 29 December 2026: "can be improved", three grey slabs): the front warm, the middle gold, the back cool.</summary>
    static Color LaneTone(int column) => column == 1 ? A(Fire, .26f) : column == 2 ? A(Gold, .22f) : new Color(.45f, .75f, 1, .24f);

    void Stage_()
    {
        if (stage) { stage.SetActive(true); return; }
        stage = new GameObject("Team field"); stage.transform.position = Away_; var view = Quaternion.Euler(Slant, 0, 0); eye = new GameObject("Eye").AddComponent<Camera>(); eye.transform.SetParent(stage.transform, false); const float Lens = 14; eye.fieldOfView = Lens; eye.nearClipPlane = 5; eye.farClipPlane = 60;
        eye.transform.SetPositionAndRotation(Away_ + new Vector3(0, .62f, 0) - view * Vector3.forward * (SeenM / 2 / Mathf.Tan(Lens / 2 * Mathf.Deg2Rad)), view); eye.clearFlags = CameraClearFlags.SolidColor; eye.backgroundColor = new Color(.16f, .15f, .21f); eye.aspect = FieldW / FieldH; eye.depth = -10;
        var data = eye.GetUniversalAdditionalCameraData(); data.renderPostProcessing = false; data.renderShadows = false; data.antialiasing = AntialiasingMode.None; eye.allowDynamicResolution = true;          // keeps DLSS off this small picture
        float share = pages.GetComponent<Canvas>().scaleFactor * teamAll.localScale.x; seenField = new RenderTexture(Mathf.RoundToInt(FieldW * share), Mathf.RoundToInt(FieldH * share), 24) { name = "Team field", antiAliasing = 4 }; eye.targetTexture = seenField; fieldOn.picture = seenField; fieldOn.SetAllDirty();
        var go = new GameObject("Floor", typeof(RectTransform)); go.transform.SetParent(stage.transform, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.WorldSpace; c.worldCamera = eye; c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2; floor_ = (RectTransform)go.transform; floor_.sizeDelta = new Vector2(1400, 1200); floor_.localRotation = Quaternion.Euler(90, 0, 0); floor_.localScale = Vector3.one * Unit_; floor_.localPosition = Vector3.zero;
        Ground_();
        for (int i = 1; i <= Formation.Columns; i++) { Flat(On(new Vector3(LaneMid(i), 0, .1f), LaneM - .1f, 5.5f), LaneTone(i)).Round(CornerM); var edge = LaneTone(i); edge.a = .75f; Flat(On(new Vector3(LaneMid(i), 0, .1f), LaneM - .1f, 5.5f), edge).Round(CornerM).Line(4); Flat(On(new Vector3(LaneMid(i), 0, 2.8f), LaneM - .5f, .07f), edge); Sign(On(new Vector3(LaneMid(i) + .58f, 0, -2.4f), .34f, .34f), i == 1 ? "melee" : i == 2 ? "heroes" : "range", A(White, .5f)); }
        Sign(On(new Vector3(LaneMid(1) + LaneM / 2 + .55f, 0, .1f), .62f, .62f), "skull", A(new Color(1, .45f, .42f), .8f));
        RectTransform On(Vector3 at, float w, float h) { var r = Box(floor_, Mid, at.x / Unit_, at.z / Unit_, w / Unit_, h / Unit_); return r; }
        // The paving of the battle ground, in its own size (20 by 14 m from 7 m before the middle, Editor/Stage.cs). Its cracks are clear in the picture: the glow under it shows through them.
        // Without a loaded fight there is none, and the old dark plate stands there.
        void Ground_()
        {
            var court = GameObject.Find("Stage/Floor"); var stones = court && court.TryGetComponent(out Renderer lies) && lies.sharedMaterial && lies.sharedMaterial.HasProperty("_Map") ? lies.sharedMaterial.GetTexture("_Map") : null;
            if (!stones) { Flat(On(new Vector3(-.1f, 0, .1f), 7.4f, 6.6f), new Color(.30f, .28f, .37f, .75f)).Round(300).Soft(180); return; }
            const float W = 14, H = 12; Flat(On(Vector3.zero, W, H), new Color(.92f, .46f, .18f)); Draw(On(Vector3.zero, W, H), stones, new Rect((10 - W / 2) / 20, (7 - H / 2) / 14, W / 20, H / 14), new Color(.80f, .80f, .85f));
        }
    }
    /// <summary>The page is not seen any more: the field goes with all that stands on it.</summary>
    /// <summary>The field ends with its scene, but its last picture stays on the page that fades away; whoever takes it releases it.</summary>
    RenderTexture LastField() { if (!stage) return null; var kept = seenField; eye.targetTexture = null; cards.Clear(); Destroy(stage); stage = null; seenField = null; return kept; }
    void EndStage() { if (!stage) return; foreach (var k in cards) Gone(k); cards.Clear(); if (fieldOn) fieldOn.picture = null; eye.targetTexture = null; seenField.Release(); Destroy(seenField); Destroy(stage); stage = null; }
    void Gone(Card k) { if (k.body) Destroy(k.body); if (k.at) Destroy(k.at.gameObject); }

    /// <summary>A place on the floor, in metres, on the board of the page, from its upper left corner.</summary>
    Vector2 OnPage(Vector3 at) { var v = eye.WorldToViewportPoint(Away_ + at); return new Vector2(FieldX + v.x * FieldW, -(FieldY + (1 - v.y) * FieldH)); }
    /// <summary>The place on the floor under this place of the page. The finger holds a hero at the breast, so the feet are lower.</summary>
    Vector3 Floor(Vector2 page) { var ray = eye.ViewportPointToRay(new Vector3((page.x - FieldX) / FieldW, 1 - (-page.y - FieldY) / FieldH, 0)); float far = (ray.origin.y - Breast) / -ray.direction.y; var at = ray.GetPoint(far) - Away_; at.y = 0; return at; }
    const float Breast = .45f;
    static bool Inside(Vector2 page) => page.x > FieldX && page.x < FieldX + FieldW && -page.y > FieldY && -page.y < FieldY + FieldH;
    int Under(Vector3 at) { int best = 1; for (int c = 2; c <= Formation.Columns; c++) if (Mathf.Abs(at.x - LaneMid(c)) < Mathf.Abs(at.x - LaneMid(best))) best = c; return best; }
    /// <summary>The hero who stands right there, for a change of places.</summary>
    Card Near(Vector3 at, Card but) { Card best = null; float least = .55f; foreach (var k in cards) if (k != but) { float d = Mathf.Max(Mathf.Abs(at.x - k.goal.x) * .8f, Mathf.Abs(at.z - k.goal.z)); if (d < least) { least = d; best = k; } } return best; }
    /// <summary>Those who share a column stand in a zigzag, so that nobody's name lies on the head of the next one. Three fill the depth the picture shows; a fourth (Formation.Shift: seven who fight close by) moves them closer and farther aside.</summary>
    static Vector3 Spot_(int column, int index, int count) => new(LaneMid(column) + (count < 2 ? 0 : (index % 2 == 0 ? -1 : 1) * (count > Formation.Most ? .48f : .36f)), 0, .1f + ((count - 1) / 2f - index) * Mathf.Min(ApartM, (Formation.Most - 1) * ApartM / Mathf.Max(1, count - 1)));

    Card Stand_(Job job, Hero.Half half)
    {
        const float W = 210, H = 260; var k = new Card { job = job, half = half }; var r = k.at = At(teamAll, 0, 0, W, H); places["card" + job + (half == Hero.Half.Mor ? "mor" : "")] = r; k.body = Body_(job, half == Hero.Half.Mor || Hero.OwnBodies ? half : Hero.Half.None); k.body.transform.SetParent(stage.transform, false); var tag = At(r, 5, H, W - 10, 44); Flat(tag, A(Night, .78f)).Cut(CornerS); k.name = Word(At(tag, 0, 0, W - 10, 44), k.Name, Into(k.Name, TextNote, (W - 24)), White, TextAnchor.MiddleCenter, true);
        OnTap(Flat(At(r, 0, 0, W, H), Clear), () => PickHero(job)); return k;
    }
    /// <summary>The battle model of this class, only to look at. Without a loaded fight there are no bodies: then the place stays empty and only the name stands there.</summary>
    GameObject Body_(Job job, Hero.Half half) { var e = Exhibit.Make(job, Away_, half); if (!e) return new GameObject("Nobody"); e.Eye = eye; return e.gameObject; }
    static void Glad(Card k) { if (k != null && k.body && k.body.TryGetComponent(out Exhibit e)) e.Cheer(); }

    void Put_(Card k)
    {
        k.body.transform.localPosition = k.spot; var p = OnPage(k.spot + Vector3.up * Breast); var size = k.at.sizeDelta; k.at.anchoredPosition = p + new Vector2(-size.x / 2, size.y / 2);
        var tag = (RectTransform)k.name.transform.parent; var feet = OnPage(k.spot); tag.anchoredPosition = new Vector2(tag.anchoredPosition.x, -(size.y / 2 + (p.y - feet.y) + 4));          // the name stands under the feet, never over a body
    }

    /// <summary>Heroes walk to where they belong, and the count glows red for a moment when there was no room.</summary>
    void Glide(float dt)
    {
        foreach (var k in cards) if (k.spot != k.goal) { k.spot = Vector3.Lerp(k.spot, k.goal, 1 - Mathf.Exp(-13 * dt)); if ((k.spot - k.goal).sqrMagnitude < .0001f) k.spot = k.goal; Put_(k); }
        if (refusing > 0) { refusing = Mathf.Max(0, refusing - dt * 1.6f); many_.color = Color.Lerp(White, Hostile.Item1, refusing); }
    }
    bool Walking => refusing > 0 || cards.Exists(k => k.spot != k.goal);
}
