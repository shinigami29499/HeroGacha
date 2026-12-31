using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>The team on the page of all heroes (owner, 29 December 2026: "Hero 5 selecion is ui of team which need reangean so it fit both", "Team anrage is plsce and drag model intead of current", "Sllow max 3 per col only"): the field at the left, on which the chosen heroes stand as in the fight. The list at the right is in HudBook.cs (Roster).
/// A hero is dragged to another place, onto another hero to change places, from the list into the field, or off the field to leave the team. Everything can also be done with two taps. The rules are not here: Formation says who may stand where and how many, Progress who is in the team.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the page

    /// <summary>One figure of the team on the field. slot: the place in Progress.Team, or Formation.Mor for the second sister of Evamor, who has a figure and a column of her own (owner, 29 December 2026); at: what the finger holds, on the page; spot, goal: where the model is and where it belongs, in metres of the field.</summary>
    class Card { public int slot; public Job job; public Kit kit; public RectTransform at; public GameObject body; public Text name; public Vector3 spot, goal; public bool held; public string Name => job != Job.Supporter ? kit.hero : slot == Formation.Mor ? "Mor" : "Eva"; }
    /// <summary>The place in the team this figure belongs to: both sisters fill the one place of Evamor.</summary>
    static int Seat_Of(Card k) => k.slot == Formation.Mor ? Array.IndexOf(Progress.Team, Job.Supporter) : k.slot;
    int Heroes_ => cards.FindAll(c => c.slot != Formation.Mor).Count;
    static bool Open_(Job job, int column, int place) => Formation.Allowed(job, column, place);
    /// <summary>Either sister may take it: for Evamor who is not in the team yet.</summary>
    static bool Takes_(Job job, int column) => Open_(job, column, 0) || job == Job.Supporter && Open_(job, column, Formation.Mor);
    /// <summary>A new hero may come to this column at this free place.</summary>
    bool Room_(int free, Job job, int column) => job == Job.Supporter && !Open_(job, column, free) ? Open_(job, column, Formation.Mor) && cards.FindAll(c => Formation.Of(c.slot, c.job) == column).Count < Formation.Most : Formation.Fits(free, job, column);
    /// <summary>A strip of the field. plate lies on the floor.</summary>
    class Lane { public Slab plate; public Text who; public Slab sign; }
    readonly List<Card> cards = new(); readonly Lane[] lanes = new Lane[Formation.Columns + 1]; Card picked; Job? fresh_; int awaits; Text advice, when, many_; RectTransform redo, teamAll, ghost;          // fresh_: the hero of the list who is carried over the page; awaits: the column for which a hero of the list is wanted, 0 none
        const float FieldX = 40, FieldY = 150, GivesH = 172; static float FieldH => PageH - EdgeB - FieldY - GivesH - 150; static float FieldW => Mathf.Min(Mathf.Round(PageW * .55f) - 40, PageW - 130 - ListLeast);          // the rest of the width is the list
    const float ListLeast = 1174;          // six classes and the sorting, each as wide as a finger: on glass of 16:9 the field gives way

    /// <summary>The field and the lines under it, once for a glass.</summary>
    void Field(RectTransform all)
    {
        float FieldW = Hud.FieldW; fieldAt = At(all, FieldX, FieldY, FieldW, FieldH); Flat(At(fieldAt, 0, 10, FieldW, FieldH), new Color(.1f, .1f, .18f, .35f)).Round(30).Soft(40); fieldOn = Draw(At(fieldAt, 0, 0, FieldW, FieldH), null, new Rect(0, 0, 1, 1), Color.white).Round(30);
        for (int c = 1; c <= Formation.Columns; c++)
        {
            int n = c; var r = At(fieldAt, 0, 0, 10, 10); places["column" + c] = r; OnTap(Flat(r, Clear), () => Column_(n)); // The three gifts share the whole width under the field, in the order of the columns: 3, 2, 1 from the left.
            float wide = (FieldW - 2 * 16) / Formation.Columns; var g = At(all, FieldX + (Formation.Columns - c) * (wide + 16), FieldY + FieldH + 12, wide, GivesH); Flat(At(g, 0, 0, wide, GivesH), A(Night, .92f)).Cut(14); var rim = LaneTone(c); rim.a = .9f; Flat(At(g, 0, 0, 7, GivesH), rim); Sign(At(g, 16, (GivesH - 40) / 2, 40, 40), c == 1 ? "melee" : c == 2 ? "heroes" : "range", rim); string gift = c == 1 ? Said("team.gives.1", Formation.FrontStacks) : c == 2 ? Said("team.gives.2", Formation.MiddleStacks) : Said("team.gives.3", Mathf.RoundToInt(Formation.BackMana * 100));
            float room = wide - 70; Word(At(g, 62, c > 1 ? 2 : 0, room, c > 1 ? 84 : GivesH), gift, 30, White, TextAnchor.MiddleCenter, true, false, true); if (c > 1) Word(At(g, 62, 86, room, 84), Said("team.gives.needs"), 27, A(White, .75f), TextAnchor.MiddleCenter, false, false, true);
        }
        Sign(At(fieldAt, 28, 22, 44, 44), "heroes", White); many_ = Word(At(fieldAt, 86, 20, 160, 48), "", 34, White, thick: true);          // how many of the places are taken
        float Under_ = FieldY + FieldH + 12 + GivesH; advice = Word(At(all, FieldX, Under_ + 8, FieldW, 44), "", 31, Ink, TextAnchor.MiddleLeft, true, false); when = Word(At(all, FieldX, Under_ + 56, FieldW - SmallW - 60, 82), "", 27, Lead, TextAnchor.UpperLeft, dark: false, wrap: true); redo = At(all, FieldX + FieldW - SmallW, PageH - EdgeB - SmallH, SmallW, SmallH); Orange(redo, 0, 0, false, "redo", "Restart round", Arena.Redo, "again");
    }
    /// <summary>The team as it is saved now, on the field. fresh: the page was just opened, so nobody walks there and nothing is meant.</summary>
    void Lined(bool fresh) { Stage_(); if (fresh) { picked = null; fresh_ = null; awaits = 0; Tell(Said("team.hint")); } Sync(fresh); Mean(); Ask(); }

    /// <summary>A tap on a column: whoever is meant goes there; with nobody meant and a place free the column waits for a hero of the list, and a second tap takes that back.</summary>
    void Column_(int n)
    {
        if (picked != null) { Send(picked, n); return; } awaits = awaits == n || Array.FindIndex(Progress.Team, j => j == null) < 0 ? 0 : n; Mean(); Tell(Said(awaits > 0 ? "team.call" : "team.hint"));
    }
    /// <summary>The hero of the list for the column that waits.</summary>
    void Called_(Job job) { int column = awaits; awaits = 0; Bring(job, column, null); }

    /// <summary>A card of the list can be pulled to the left, onto the field; pushed up and down it moves the list.</summary>
    void Pulled(Slab glass, Job job, ScrollRect push)
    {
        var k = Kit.Of(job); var pull = glass.gameObject.AddComponent<Pull>(); pull.board = teamAll; pull.list = push;
        pull.moved = p => { if (!ghost) { Sound.Play(Cue.HeroLift); fresh_ = job; picked = null; awaits = 0; Mean(); ghost = At(teamAll, 0, 0, 150, 150); Flat(At(ghost, 0, 8, 150, 150), new Color(0, 0, .04f, .4f)).Capsule(75).Soft(24); Draw(At(ghost, 0, 0, 150, 150), Head(k), Color.white).Capsule(75); } ghost.anchoredPosition = p + new Vector2(-75, 75); Aim_(job, -1, Floor(p), Inside(p)); };
        pull.dropped = p => { if (ghost) Destroy(ghost.gameObject); ghost = null; Unmark(); if (Inside(p)) { var at = Floor(p); Bring(job, Under(at), Near(at, null)); } fresh_ = null; Mean(); };
    }

    // ---------------------------------------------------------------- what the player changes

    /// <summary>The hero goes to this column. Refused with a reason if the class may not stand there or three others do.</summary>
    void Send(Card k, int column) { bool done = Formation.Put(k.slot, k.job, column); if (done) Glad(k); Answer_(done, k.job, k.slot, column); }
    /// <summary>Two change places.</summary>
    void Change(Card a, Card b)
    {
        int from = Formation.Of(a.slot, a.job), to = Formation.Of(b.slot, b.job); bool done = Formation.Swap(a.slot, b.slot); if (done) { Glad(a); Glad(b); }
        bool first = Open_(a.job, to, a.slot); var no = first ? b : a; int where = first ? from : to; Answer_(done || from == to, no.job, no.slot, where);          // in one column Mor stands last: nothing to change and nothing to refuse
    }
    /// <summary>A hero of the list comes to this column, or in the place of this one.</summary>
    void Bring(Job job, int column, Card over)
    {
        int free = Array.FindIndex(Progress.Team, j => j == null); bool there = Array.IndexOf(Progress.Team, job) >= 0; if (there) { var own = cards.Find(c => c.job == job && Open_(job, column, c.slot)) ?? cards.Find(c => c.job == job); if (own != null) { if (over != null && over != own) Change(own, over); else Send(own, column); } return; }
        if (over == null && free < 0) over = Last(column); if (over != null) { Seat_(Seat_Of(over), job, Formation.Of(over.slot, over.job)); return; }
        if (free < 0) { Tell(Said("team.hint")); Sound.Play(Cue.NoPlace); return; } if (!Room_(free, job, column)) { Answer_(false, job, free, column); return; } Seat_(free, job, column);
    }
    Card Last(int column) { Card last = null; foreach (var c in cards) if (Formation.Of(c.slot, c.job) == column && (c.slot != Formation.Mor || last == null)) last = c; return last; }          // another hero goes before Mor does: with her both sisters would leave
    /// <summary>Into this place of the team; 0: the usual column of the class.</summary>
    void Seat_(int slot, Job? job, int column)
    {
        Progress.Seat(slot, job); if (job is { } j && column > 0) Formation.Put(Open_(j, column, slot) ? slot : Formation.Mor, j, column); Sound.Play(job == null ? Cue.PageBack : Cue.HeroSet); picked = null; fresh_ = null; awaits = 0; Sync(false); if (job != null) Glad(cards.Find(c => c.slot == slot)); Mean(); Ask(); Tell(Said("team.hint"));
    }
    /// <summary>What becomes of a try: everybody goes to where they belong now, and a refusal is said and shown.</summary>
    void Answer_(bool done, Job job, int place, int column)
    {
        picked = null; fresh_ = null; awaits = 0; Sound.Play(done ? Cue.HeroSet : Cue.NoPlace); Sync(false); Mean(); Ask(); if (done) { Tell(Said("team.hint")); return; }
        Tell(!Open_(job, column, place) ? Said(job == Job.Supporter ? (place == Formation.Mor ? "team.wrong.mor" : "team.wrong.eva") : Open_(job, 3, place) ? "team.wrong.far" : "team.wrong.near") : Said("team.full", Formation.Most), true); refused = column; refusing = 1;
    }
    void Tell(string text, bool wrong = false) { text = text.Replace('\n', ' '); advice.text = text; advice.fontSize = (int)Mathf.Min(31, 31 * FieldW / Wide(text, 31)); advice.color = wrong ? new Color(.80f, .20f, .12f) : Ink; }

    /// <summary>What becomes of the change. In a fight the player chooses: wait for the next round, or begin this one again with the new places. Another hero comes with the next fight.</summary>
    void Ask()
    {
        bool moved = false, others = false; foreach (var k in cards) { var live = Hero.Team.Find(h => h.Berth == k.slot && (h.job == k.job || k.job == Job.Supporter && h.half != Hero.Half.None)); if (live) moved |= Formation.Of(k.slot, k.job) != live.Column; else if (k.slot != Formation.Mor) others = true; } others |= Heroes_ != Hero.Team.FindAll(h => h.half != Hero.Half.Mor).Count;
        moved &= Arena.Fighting; redo.gameObject.SetActive(moved && !others); when.text = others ? Said("members.note") : !Arena.Fighting ? Said("team.now") : moved ? Said("team.moved") : Said("team.later");
    }
    /// <summary>The name of a hero, with the number of the place only if the same hero stands in the team more than once.</summary>
    public static string Called(Hero h) { int n = 0; foreach (var x in Hero.Team) if (x.half != Hero.Half.Mor && x.Kit.hero == h.Kit.hero) n++; return n > 1 ? h.Kit.hero + " " + (h.Place + 1) : h.Kit.hero; }

    // ---------------------------------------------------------------- the field

    // The heroes stand on a floor of their own far away from the court, seen from above as in the fight; its picture lies on the page. The floor is a sheet of the interface laid flat, so its marks have the shapes of all the others.
    const float LaneM = 1.75f, ApartM = 2.1f, Unit_ = .01f, Slant = 42;          // metres: width of a column, from one hero to the next; units of the floor; degrees the view looks down
    /// <summary>Metres the picture is high: on a narrow field more, so that all three columns are seen.</summary>
    static float SeenM => Mathf.Max(4.7f, 6.7f * FieldH / FieldW);          // little more than three heroes in a column need, so that they are large
    static readonly Vector3 Away_ = new(400, 0, 0);
    GameObject stage; Camera eye; RenderTexture seenField; Slab fieldOn, mark; RectTransform fieldAt, floor_; int refused; float refusing;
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
        for (int i = 1; i <= Formation.Columns; i++) { var l = lanes[i] = new Lane { plate = Flat(On(new Vector3(LaneMid(i), 0, .1f), LaneM - .1f, 5.5f), LaneTone(i)).Round(18) }; var edge = LaneTone(i); edge.a = .75f; Flat(On(new Vector3(LaneMid(i), 0, .1f), LaneM - .1f, 5.5f), edge).Round(18).Line(4); Flat(On(new Vector3(LaneMid(i), 0, 2.8f), LaneM - .5f, .07f), edge); Sign(On(new Vector3(LaneMid(i) + .58f, 0, -2.4f), .34f, .34f), i == 1 ? "melee" : i == 2 ? "heroes" : "range", A(White, .5f)); l.sign = Sign(On(new Vector3(LaneMid(i), 0, .1f), .6f, .6f), "lock", A(White, .7f)); l.sign.enabled = false; }
        Sign(On(new Vector3(LaneMid(1) + LaneM / 2 + .55f, 0, .1f), .62f, .62f), "skull", A(new Color(1, .45f, .42f), .8f));
        mark = Flat(On(Vector3.zero, .9f, .9f), Gold).Capsule(45).Line(7); mark.enabled = false; Lanes_();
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

    /// <summary>The columns are places to tap, as large as they look.</summary>
    void Lanes_()
    {
        for (int c = 1; c <= Formation.Columns; c++) { var a = OnPage(new Vector3(LaneMid(c) - LaneM / 2 + .03f, 0, 2.8f)); var b = OnPage(new Vector3(LaneMid(c) + LaneM / 2 - .03f, 0, -2.6f)); var r = places["column" + c]; r.anchoredPosition = new Vector2(a.x - FieldX, a.y + FieldY); r.sizeDelta = new Vector2(b.x - a.x, a.y - b.y); }
    }

    RectTransform teamChips;
    /// <summary>The saved teams above the field; another one walks onto it.</summary>
    void Teams_() => TeamChips(teamChips, () => { picked = null; fresh_ = null; awaits = 0; Sync(false); Mean(); Ask(); Teams_(); });

    /// <summary>The field shows the team as it is saved now. at once: nobody walks there.</summary>
    void Sync(bool atOnce)
    {
        var now = Progress.Team; bool two = Array.IndexOf(now, Job.Supporter) >= 0; for (int i = cards.Count - 1; i >= 0; i--) if (cards[i].slot == Formation.Mor ? !two : now[cards[i].slot] != cards[i].job) { Gone(cards[i]); cards.RemoveAt(i); }
        for (int i = 0; i < now.Length; i++) if (now[i] is { } job && !cards.Exists(c => c.slot == i)) cards.Add(Stand_(i, job)); if (two && !cards.Exists(c => c.slot == Formation.Mor)) cards.Add(Stand_(Formation.Mor, Job.Supporter)); cards.Sort((a, b) => a.slot - b.slot);
        for (int c = 1; c <= Formation.Columns; c++) { int n = 0, i = 0; foreach (var k in cards) if (Formation.Of(k.slot, k.job) == c) n++; foreach (var k in cards) if (Formation.Of(k.slot, k.job) == c) { k.goal = Spot_(c, i++, n); if (k.spot.y < 0 || atOnce) k.spot = k.goal; } }
        foreach (var k in cards) Put_(k); Teams_();
    }
    Card Stand_(int slot, Job job)
    {
        const float W = 210, H = 260; var k = new Card { slot = slot, job = job, kit = Kit.Of(job), spot = Vector3.down }; var r = k.at = At(teamAll, 0, 0, W, H); places["card" + slot] = r; k.body = Body_(job, slot == Formation.Mor ? Hero.Half.Mor : job == Job.Supporter && Hero.OwnBodies ? Hero.Half.Eva : Hero.Half.None); k.body.transform.SetParent(stage.transform, false); var tag = At(r, 5, H, W - 10, 44); Flat(tag, A(Night, .78f)).Cut(10); k.name = Word(At(tag, 0, 0, W - 10, 44), k.Name, (int)Mathf.Min(30, 30 * (W - 24) / Wide(k.Name, 30)), White, TextAnchor.MiddleCenter, true);
        var glass = Flat(At(r, 0, 0, W, H), Clear); OnTap(glass, () => Touch_(k)); var grip = glass.gameObject.AddComponent<Grip>(); grip.board = teamAll;
        grip.moved = p => { if (!k.held) { Sound.Play(Cue.HeroLift); k.held = true; picked = k; fresh_ = null; Mean(); k.at.SetAsLastSibling(); } k.at.anchoredPosition = p + new Vector2(-W / 2, H / 2); k.spot = Floor(p); k.body.transform.localPosition = k.spot + Vector3.up * .12f; Aim_(k.job, k.slot, k.spot, Inside(p)); };
        grip.dropped = () => { if (k.held) Drop(k); }; return k;
    }
    /// <summary>The battle model of this class, only to look at. Without a loaded fight there are no bodies: then her place stays empty and only her name stands there.</summary>
    GameObject Body_(Job job, Hero.Half half) { var e = Exhibit.Make(job, Away_, half); if (!e) return new GameObject("Nobody"); e.Eye = eye; return e.gameObject; }
    static void Glad(Card k) { if (k != null && k.body && k.body.TryGetComponent(out Exhibit e)) e.Cheer(); }

    void Put_(Card k) { if (k.held) return; k.body.transform.localPosition = k.spot; var p = OnPage(k.spot + Vector3.up * Breast); var size = k.at.sizeDelta; k.at.anchoredPosition = p + new Vector2(-size.x / 2, size.y / 2);
        var tag = (RectTransform)k.name.transform.parent; var feet = OnPage(k.spot); tag.anchoredPosition = new Vector2(tag.anchoredPosition.x, -(size.y / 2 + (p.y - feet.y) + 4));          // the name stands under the feet, never over a body
    }

    /// <summary>A tap on a hero of the field: she is meant, or changes places with the one who was meant before.</summary>
    void Touch_(Card k)
    {
        awaits = 0; if (picked != null && picked != k) { Change(picked, k); return; }
        picked = picked == k ? null : k; Mean(); Tell(picked == null ? Said("team.hint") : Said("team.choose", k.Name));
    }
    /// <summary>The finger lets go: on another hero they change places, over a column she goes there, off the field she leaves the team, unless she is the last.</summary>
    void Drop(Card k)
    {
        k.held = false; Unmark(); var middle = k.at.anchoredPosition + new Vector2(k.at.sizeDelta.x / 2, -k.at.sizeDelta.y / 2);
        if (!Inside(middle)) { if (Heroes_ > 1) Seat_(Seat_Of(k), null, 0); else { picked = null; Mean(); } return; } var at = Floor(middle); if (Near(at, k) is { } other) Change(k, other); else Send(k, Under(at));
    }

    // ---------------------------------------------------------------- what is shown while one chooses

    /// <summary>Whoever is meant has a ring, columns closed to her are dark and show a lock.</summary>
    void Mean()
    {
        Job? job = picked?.job ?? fresh_;
        for (int c = 1; c <= Formation.Columns; c++) { bool open = job is not { } j || (picked != null ? Open_(j, c, picked.slot) : Takes_(j, c)), good = open && (job != null || awaits == c); lanes[c].plate.color = good ? A(Gold, .34f) : open ? LaneTone(c) : new Color(0, 0, 0, .28f); lanes[c].sign.enabled = !open; }
        foreach (var k in cards) k.name.color = k == picked ? Gold : White; foreach (var who in marks_.Keys) Marked(who); many_.text = Heroes_ + " / " + Progress.Team.Length;
        if (picked != null && !picked.held) Mark(picked.goal, Gold); else if (picked == null) Unmark();
    }
    void Mark(Vector3 at, Color c) { mark.enabled = true; mark.color = c; mark.rectTransform.anchoredPosition = new Vector2(at.x, at.z) / Unit_; }
    void Unmark() { if (mark) mark.enabled = false; }
    /// <summary>While something is dragged: where it would come to stand, in gold, or in red where it may not.</summary>
    void Aim_(Job job, int slot, Vector3 at, bool inside)
    {
        if (!inside) { Unmark(); return; } var own = cards.Find(c => c.slot == slot); var other = Near(at, own); int column = other != null ? Formation.Of(other.slot, other.job) : Under(at); bool good = own != null ? Open_(job, column, own.slot) : Takes_(job, column);
        if (other != null) { if (own != null) good &= Open_(other.job, Formation.Of(own.slot, own.job), other.slot); Mark(other.goal, good ? Gold : Hostile.Item1); return; }
        int free = slot >= 0 ? slot : Array.FindIndex(Progress.Team, j => j == null); if (free < 0) { var last = Last(column); if (last != null) Mark(last.goal, good ? Gold : Hostile.Item1); else Unmark(); return; }
        good &= own != null ? Formation.Fits(free, job, column) : Room_(free, job, column); int n = 0, before = 0; foreach (var c in cards) if (c != own && Formation.Of(c.slot, c.job) == column) { n++; if (c.slot < free) before++; } Mark(good ? Spot_(column, before, n + 1) : new Vector3(LaneMid(column), 0, at.z), good ? Gold : Hostile.Item1);
    }

    /// <summary>Heroes walk to where they belong, and a refused column glows red for a moment.</summary>
    void Glide(float dt)
    {
        foreach (var k in cards) if (!k.held && k.spot != k.goal) { k.spot = Vector3.Lerp(k.spot, k.goal, 1 - Mathf.Exp(-13 * dt)); if ((k.spot - k.goal).sqrMagnitude < .0001f) k.spot = k.goal; Put_(k); }
        if (refusing > 0) { refusing = Mathf.Max(0, refusing - dt * 1.6f); lanes[refused].plate.color = Color.Lerp(LaneTone(refused), A(Hostile.Item1, .45f), refusing); }
    }
    bool Walking => refusing > 0 || ghost || cards.Exists(k => k.held || k.spot != k.goal);
}

/// <summary>Something a finger can carry over a page. moved: where the finger is, measured from the upper left corner of the board.</summary>
public class Grip : MonoBehaviour, IDragHandler, IPointerUpHandler
{
    public RectTransform board; public Action<Vector2> moved; public Action dropped; int id = int.MinValue;
    public static bool On(RectTransform board, Vector2 screen, out Vector2 at) { bool there = RectTransformUtility.ScreenPointToLocalPointInRectangle(board, screen, null, out var p); var r = board.rect; at = new Vector2(p.x - r.xMin, p.y - r.yMax); return there; }
    public void OnDrag(PointerEventData e) { if (id == int.MinValue) id = e.pointerId; if (id == e.pointerId && On(board, e.position, out var at)) moved(at); }
    public void OnPointerUp(PointerEventData e) { if (e.pointerId == id) { id = int.MinValue; dropped(); } }
    void OnDisable() => id = int.MinValue;          // the page was closed: nothing was dropped
}

/// <summary>A thing in a list that is pushed up and down: pulled to the side it leaves the list and comes along with the finger, pushed along the list it moves the list.</summary>
public class Pull : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public RectTransform board; public ScrollRect list; public Action<Vector2> moved, dropped; bool carries, busy; Vector2 last;
    public void OnInitializePotentialDrag(PointerEventData e) { if (list) list.OnInitializePotentialDrag(e); }
    public void OnBeginDrag(PointerEventData e) { var way = e.position - e.pressPosition; carries = !list || way.x < 0 && Mathf.Abs(way.x) > Mathf.Abs(way.y); busy = true; e.eligibleForClick = false; if (!carries) list.OnBeginDrag(e); }
    public void OnDrag(PointerEventData e) { if (!busy) return; if (!carries) { list.OnDrag(e); return; } if (Grip.On(board, e.position, out var at)) moved(last = at); }
    public void OnEndDrag(PointerEventData e) { if (!busy) return; busy = false; if (!carries) { list.OnEndDrag(e); return; } dropped(last); }
    void OnDisable() { if (busy && carries) dropped(new Vector2(-1, 1)); busy = false; }
}
