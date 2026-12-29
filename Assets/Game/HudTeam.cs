using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>The team on one page (owner, 29 December 2026: "Hero 5 selecion is ui of team which need reangean so it fit both", "Team anrage is plsce and drag model intead of current", "Sllow max 3 per col only"): at the left the field on which the chosen heroes stand as in the fight, at the right all heroes to choose from.
/// A hero is dragged to another place, onto another hero to change places, from the list into the field, or off the field to leave the team. Everything can also be done with two taps. The rules are not here: Formation says who may stand where and how many, Progress who is in the team.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the page

    /// <summary>One hero of the team on the field. slot: the place in Progress.Team; at: what the finger holds, on the page; spot, goal: where the model is and where it belongs, in metres of the field.</summary>
    class Card { public int slot; public Job job; public Kit kit; public RectTransform at; public GameObject body; public Text name; public Vector3 spot, goal; public bool held; }
    /// <summary>A strip of the field. plate lies on the floor.</summary>
    class Lane { public Slab plate; public Text who; public Slab sign; }
    readonly List<Card> cards = new(); readonly Lane[] lanes = new Lane[Formation.Columns + 1]; Card picked; Job? fresh_; Text advice, when; RectTransform redo, teamAll, ghost; readonly Dictionary<Job, (Slab ring, Text many)> choices = new();          // fresh_: the hero of the list that is meant
    readonly RectTransform[] gives = new RectTransform[Formation.Columns + 1]; const float GivesW = 390;          // what a column gives, at its near end
    const float FieldX = 60, FieldY = 150, FieldW = 1560, FieldH = 970, ListX = 1690, ListW = 650;

    void Positions()
    {
        if (!team)
        {
            var all = Hall("Team", out team); teamAll = all; TopBack(all, "teamback", "Team", () => Open(cameFrom)); choices.Clear();
            fieldAt = At(all, FieldX, FieldY, FieldW, FieldH); Flat(At(fieldAt, 0, 10, FieldW, FieldH), new Color(.1f, .1f, .18f, .35f)).Round(30).Soft(40); fieldOn = Draw(At(fieldAt, 0, 0, FieldW, FieldH), null, new Rect(0, 0, 1, 1), Color.white).Round(30);
            for (int c = 1; c <= Formation.Columns; c++) { int n = c; var r = At(fieldAt, 0, 0, 10, 10); places["column" + c] = r; OnTap(Flat(r, Clear), () => { if (picked != null) Send(picked, n); else if (fresh_ is { } job) Bring(job, n, null); else Tell(Said("team.first")); }); gives[c] = At(fieldAt, 0, 0, GivesW, 64); string gift = c == 1 ? Said("team.gives.1", Formation.FrontStacks) : c == 2 ? Said("team.gives.2", Formation.MiddleStacks) : Said("team.gives.3", Mathf.RoundToInt(Formation.BackMana * 100)); Word(At(gives[c], 0, 0, GivesW, 34), gift, 25, White, TextAnchor.MiddleCenter, true); if (c > 1) Word(At(gives[c], 0, 34, GivesW, 30), Said("team.gives.needs"), 21, A(White, .7f), TextAnchor.MiddleCenter); }
            advice = Word(At(all, FieldX, FieldY + FieldH + 18, FieldW, 44), "", 29, Ink, TextAnchor.MiddleLeft, true, false); when = Word(At(all, FieldX, FieldY + FieldH + 66, FieldW - SmallW - 60, 80), "", 25, Lead, TextAnchor.UpperLeft, dark: false, wrap: true); redo = At(all, FieldX + FieldW - SmallW, FieldY + FieldH + 76, SmallW, SmallH); Orange(redo, 0, 0, false, "redo", "Restart round", Arena.Redo, "again");
            Choices(all);
        }
        Stage_(); picked = null; fresh_ = null; Sync(true); Mean(); Ask(); Tell(Said("team.hint"));
    }

    /// <summary>All heroes the player has, three side by side: a tap adds one or chooses it, pushed to the left it comes along with the finger.</summary>
    void Choices(RectTransform all)
    {
        const int Across = 3; const float Cell = ListW / Across, Face_ = 172, High_ = 236; var list = Everybody().FindAll(Progress.Owns); float seen = PageH - FieldY, whole = (list.Count + Across - 1) / Across * High_ + 40;
        var view = At(all, ListX, FieldY, ListW, seen); Flat(view, Clear).raycastTarget = true; places["teamlist"] = view; var sheet = At(view, 0, 0, ListW, Mathf.Max(seen, whole)); ScrollRect push = null;
        if (whole > seen) { view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 30); push = view.gameObject.AddComponent<ScrollRect>(); push.content = sheet; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; }
        for (int i = 0; i < list.Count; i++)
        {
            var job = list[i]; var k = Kit.Of(job); var e = Element(k); var r = At(sheet, i % Across * Cell, 12 + i / Across * High_, Cell - 1, High_ - 1); places["pick" + job] = r; const float x = (Cell - Face_) / 2; Come(r, new Vector2(0, -Rise * 1.4f), .04f * i);
            var ring = Flat(At(r, x - 7, -1, Face_ + 14, Face_ + 14), Fire).Round(30); ring.enabled = false; Flat(At(r, x, 10, Face_, Face_), new Color(.1f, .1f, .18f, .3f)).Round(28).Soft(18); Draw(At(r, x, 6, Face_, Face_), Head(k), Color.white).Round(28);
            Sign(At(r, x + 8, Face_ - 32, 32, 32), e.sign, e.tone); Sign(At(r, x + Face_ - 40, Face_ - 32, 32, 32), Names[(int)job], White); Word(At(r, 0, Face_ + 14, Cell, 38), k.hero, 25, Ink, TextAnchor.MiddleCenter, true, false); var many = Word(At(r, x + Face_ - 74, 14, 62, 40), "", 27, Gold, TextAnchor.MiddleRight, true); choices[job] = (ring, many);
            var glass = Flat(At(r, 0, 0, Cell - 1, High_ - 1), Clear); OnTap(glass, () => Choose_(job)); glass.GetComponent<Tap>().late = true; var pull = glass.gameObject.AddComponent<Pull>(); pull.board = all; pull.list = push;
            pull.moved = p => { if (!ghost) { Sound.Play(Cue.HeroLift); fresh_ = job; picked = null; Mean(); ghost = At(all, 0, 0, 130, 130); Draw(At(ghost, 0, 0, 130, 130), Head(k), Color.white).Capsule(65); } ghost.anchoredPosition = p + new Vector2(-65, 65); Aim_(job, -1, Floor(p), Inside(p)); };
            pull.dropped = p => { if (ghost) Destroy(ghost.gameObject); ghost = null; Unmark(); if (Inside(p)) { var at = Floor(p); Bring(job, Under(at), Near(at, null)); } fresh_ = null; Mean(); };
        }
    }

    /// <summary>A tap on a hero of the list: into the first empty place, or chosen, so that the next tap says for whom she comes.</summary>
    void Choose_(Job job)
    {
        if (fresh_ == job) { fresh_ = null; Mean(); Tell(Said("team.hint")); return; } int free = Array.FindIndex(Progress.Team, j => j == null); picked = null;
        if (free >= 0 && !(Amounts.Single(job) && Array.IndexOf(Progress.Team, job) >= 0)) { Seat_(free, job, 0); return; } fresh_ = job; Mean(); Tell(Said("team.choose", Kit.Of(job).hero));
    }

    // ---------------------------------------------------------------- what the player changes

    /// <summary>The hero goes to this column. Refused with a reason if the class may not stand there or three others do.</summary>
    void Send(Card k, int column) { bool done = Formation.Put(k.slot, k.job, column); if (done) Glad(k); Answer_(done, k.kit, column); }
    /// <summary>Two change places.</summary>
    void Change(Card a, Card b) { int from = Formation.Of(a.slot, a.job), to = Formation.Of(b.slot, b.job); bool done = Formation.Swap(a.slot, b.slot); if (done) { Glad(a); Glad(b); } bool first = Formation.Allowed(a.job, to); Answer_(done, first ? b.kit : a.kit, first ? from : to); }
    /// <summary>A hero of the list comes to this column, or in the place of this one.</summary>
    void Bring(Job job, int column, Card over)
    {
        int free = Array.FindIndex(Progress.Team, j => j == null); bool there = Amounts.Single(job) && Array.IndexOf(Progress.Team, job) >= 0; if (there) { var own = cards.Find(c => c.job == job); if (own != null) { if (over != null && over != own) Change(own, over); else Send(own, column); } return; }
        if (over == null && free < 0) over = Last(column); if (over != null) { Seat_(over.slot, job, Formation.Of(over.slot, over.job)); return; }
        if (free < 0) { Tell(Said("team.choose", Kit.Of(job).hero)); Sound.Play(Cue.NoPlace); return; } if (!Formation.Fits(free, job, column)) { Answer_(false, Kit.Of(job), column); return; } Seat_(free, job, column);
    }
    Card Last(int column) { Card last = null; foreach (var c in cards) if (Formation.Of(c.slot, c.job) == column) last = c; return last; }
    /// <summary>Into this place of the team; 0: the usual column of the class.</summary>
    void Seat_(int slot, Job? job, int column)
    {
        Progress.Seat(slot, job); if (job is { } j && column > 0) Formation.Put(slot, j, column); Sound.Play(job == null ? Cue.PageBack : Cue.HeroSet); picked = null; fresh_ = null; Sync(false); if (job != null) Glad(cards.Find(c => c.slot == slot)); Mean(); Ask(); Tell(Said("team.hint"));
    }
    /// <summary>What becomes of a try: everybody goes to where they belong now, and a refusal is said and shown.</summary>
    void Answer_(bool done, Kit k, int column)
    {
        picked = null; fresh_ = null; Sound.Play(done ? Cue.HeroSet : Cue.NoPlace); Sync(false); Mean(); Ask(); if (done) { Tell(Said("team.hint")); return; }
        Tell(!Formation.Allowed(k.job, column) ? Said(k.Far ? "team.wrong.far" : "team.wrong.near") : Said("team.full", Formation.Most), true); refused = column; refusing = 1;
    }
    void Tell(string text, bool wrong = false) { advice.text = text.Replace('\n', ' '); advice.color = wrong ? new Color(.80f, .20f, .12f) : Ink; }

    /// <summary>What becomes of the change. In a fight the player chooses: wait for the next round, or begin this one again with the new places. Another hero comes with the next fight.</summary>
    void Ask()
    {
        bool moved = false, others = false; foreach (var k in cards) { var live = Hero.Team.Find(h => h.Slot == k.slot && h.half != Hero.Half.Mor && (h.job == k.job || k.job == Job.Supporter && h.half == Hero.Half.Eva)); if (live) moved |= Formation.Of(k.slot, k.job) != live.Column; else others = true; } others |= cards.Count != Hero.Team.FindAll(h => h.half != Hero.Half.Mor).Count;
        moved &= Arena.Fighting; redo.gameObject.SetActive(moved && !others); when.text = others ? Said("members.note") : !Arena.Fighting ? Said("team.now") : moved ? Said("team.moved") : Said("team.later");
    }
    /// <summary>The name of a hero, with the number of the place only if the same hero stands in the team more than once.</summary>
    public static string Called(Hero h) { int n = 0; foreach (var x in Hero.Team) if (x.half != Hero.Half.Mor && x.Kit.hero == h.Kit.hero) n++; return n > 1 ? h.Kit.hero + " " + (h.Place + 1) : h.Kit.hero; }

    // ---------------------------------------------------------------- the field

    // The heroes stand on a floor of their own far away from the court, seen from above as in the fight; its picture lies on the page. The floor is a sheet of the interface laid flat, so its marks have the shapes of all the others.
    const float Seen_ = 4.3f, Wide_m = Seen_ * FieldW / FieldH, LaneM = 1.75f, Between = 1.42f, Unit_ = .01f, Slant = 42;          // metres: height and width of the picture, width of a column, from one hero to the next; units of the floor; degrees the view looks down
    static readonly Vector3 Away_ = new(400, 0, 0);
    GameObject stage; Camera eye; RenderTexture seenField; Slab fieldOn, mark; RectTransform fieldAt, floor_; int refused; float refusing;
    static float LaneMid(int column) => (2 - column) * LaneM - .45f;          // column 1 at the right, next to the enemies

    void Stage_()
    {
        if (stage) { stage.SetActive(true); return; }
        stage = new GameObject("Team field"); stage.transform.position = Away_; var view = Quaternion.Euler(Slant, 0, 0); eye = new GameObject("Eye").AddComponent<Camera>(); eye.transform.SetParent(stage.transform, false); const float Lens = 14; eye.fieldOfView = Lens; eye.nearClipPlane = 5; eye.farClipPlane = 60;
        eye.transform.SetPositionAndRotation(Away_ + new Vector3(0, .42f, .1f) - view * Vector3.forward * (Seen_ / 2 / Mathf.Tan(Lens / 2 * Mathf.Deg2Rad)), view); eye.clearFlags = CameraClearFlags.SolidColor; eye.backgroundColor = new Color(.16f, .15f, .21f); eye.aspect = FieldW / FieldH; eye.depth = -10;
        var data = eye.GetUniversalAdditionalCameraData(); data.renderPostProcessing = false; data.renderShadows = false; data.antialiasing = AntialiasingMode.None;
        float share = pages.GetComponent<Canvas>().scaleFactor * teamAll.localScale.x; seenField = new RenderTexture(Mathf.RoundToInt(FieldW * share), Mathf.RoundToInt(FieldH * share), 24) { name = "Team field", antiAliasing = 4 }; eye.targetTexture = seenField; fieldOn.picture = seenField; fieldOn.SetAllDirty();
        var go = new GameObject("Floor", typeof(RectTransform)); go.transform.SetParent(stage.transform, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.WorldSpace; c.worldCamera = eye; c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2; floor_ = (RectTransform)go.transform; floor_.sizeDelta = new Vector2(1400, 1200); floor_.localRotation = Quaternion.Euler(90, 0, 0); floor_.localScale = Vector3.one * Unit_; floor_.localPosition = Vector3.zero;
        Flat(On(new Vector3(-.1f, 0, .1f), 7.4f, 6), new Color(.30f, .28f, .37f, .75f)).Round(300).Soft(180);
        for (int i = 1; i <= Formation.Columns; i++) { var l = lanes[i] = new Lane { plate = Flat(On(new Vector3(LaneMid(i), 0, .1f), LaneM - .1f, 4.7f), A(White, .06f)).Round(30) }; Sign(On(new Vector3(LaneMid(i), 0, -2f), .34f, .34f), i == 1 ? "melee" : i == 2 ? "heroes" : "range", A(White, .5f)); l.sign = Sign(On(new Vector3(LaneMid(i), 0, .1f), .6f, .6f), "lock", A(White, .7f)); l.sign.enabled = false; }
        Sign(On(new Vector3(LaneMid(1) + LaneM / 2 + .55f, 0, .1f), .62f, .62f), "skull", A(new Color(1, .45f, .42f), .8f));
        mark = Flat(On(Vector3.zero, .9f, .9f), Gold).Capsule(45).Line(7); mark.enabled = false; Lanes_();
        RectTransform On(Vector3 at, float w, float h) { var r = Box(floor_, Mid, at.x / Unit_, at.z / Unit_, w / Unit_, h / Unit_); return r; }
    }
    /// <summary>The page is not seen any more: the field goes with all that stands on it.</summary>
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
    static Vector3 Spot_(int column, int index, int count) => new(LaneMid(column), 0, .1f + ((count - 1) / 2f - index) * Between);

    /// <summary>The columns are places to tap, as large as they look.</summary>
    void Lanes_()
    {
        for (int c = 1; c <= Formation.Columns; c++) { var a = OnPage(new Vector3(LaneMid(c) - LaneM / 2 + .03f, 0, 2.3f)); var b = OnPage(new Vector3(LaneMid(c) + LaneM / 2 - .03f, 0, -2.2f)); var r = places["column" + c]; r.anchoredPosition = new Vector2(a.x - FieldX, a.y + FieldY); r.sizeDelta = new Vector2(b.x - a.x, a.y - b.y); gives[c].anchoredPosition = new Vector2((a.x + b.x) / 2 - FieldX - GivesW / 2, b.y + FieldY - 12); }
    }

    /// <summary>The field shows the team as it is saved now. at once: nobody walks there.</summary>
    void Sync(bool atOnce)
    {
        var now = Progress.Team; for (int i = cards.Count - 1; i >= 0; i--) if (now[cards[i].slot] != cards[i].job) { Gone(cards[i]); cards.RemoveAt(i); }
        for (int i = 0; i < now.Length; i++) if (now[i] is { } job && !cards.Exists(c => c.slot == i)) cards.Add(Stand_(i, job)); cards.Sort((a, b) => a.slot - b.slot);
        for (int c = 1; c <= Formation.Columns; c++) { int n = 0, i = 0; foreach (var k in cards) if (Formation.Of(k.slot, k.job) == c) n++; foreach (var k in cards) if (Formation.Of(k.slot, k.job) == c) { k.goal = Spot_(c, i++, n); if (k.spot.y < 0 || atOnce) k.spot = k.goal; } }
        foreach (var k in cards) Put_(k);
    }
    Card Stand_(int slot, Job job)
    {
        const float W = 190, H = 210; var k = new Card { slot = slot, job = job, kit = Kit.Of(job), spot = Vector3.down }; var r = k.at = At(teamAll, 0, 0, W, H); places["card" + slot] = r; k.body = Body_(job); k.body.transform.SetParent(stage.transform, false); k.name = Word(At(r, -30, H - 14, W + 60, 34), k.kit.hero, 24, White, TextAnchor.MiddleCenter, true);
        var glass = Flat(At(r, 0, 0, W, H), Clear); OnTap(glass, () => Touch_(k)); var grip = glass.gameObject.AddComponent<Grip>(); grip.board = teamAll;
        grip.moved = p => { if (!k.held) { Sound.Play(Cue.HeroLift); k.held = true; picked = k; fresh_ = null; Mean(); k.at.SetAsLastSibling(); } k.at.anchoredPosition = p + new Vector2(-W / 2, H / 2); k.spot = Floor(p); k.body.transform.localPosition = k.spot + Vector3.up * .12f; Aim_(k.job, k.slot, k.spot, Inside(p)); };
        grip.dropped = () => { if (k.held) Drop(k); }; return k;
    }
    /// <summary>The battle model of this class, only to look at. Without a loaded fight there are no bodies: then her place stays empty and only her name stands there.</summary>
    GameObject Body_(Job job) { var e = Exhibit.Make(job, Away_); if (!e) return new GameObject("Nobody"); e.Eye = eye; return e.gameObject; }
    static void Glad(Card k) { if (k != null && k.body && k.body.TryGetComponent(out Exhibit e)) e.Cheer(); }

    void Put_(Card k) { if (k.held) return; k.body.transform.localPosition = k.spot; var p = OnPage(k.spot + Vector3.up * Breast); var size = k.at.sizeDelta; k.at.anchoredPosition = p + new Vector2(-size.x / 2, size.y / 2); }

    /// <summary>A tap on a hero of the field: she is meant, or changes places with the one who was meant before.</summary>
    void Touch_(Card k)
    {
        if (fresh_ is { } job) { Bring(job, 0, k); return; } if (picked != null && picked != k) { Change(picked, k); return; }
        picked = picked == k ? null : k; Mean(); Tell(picked == null ? Said("team.hint") : Said("team.choose", k.kit.hero));
    }
    /// <summary>The finger lets go: on another hero they change places, over a column she goes there, off the field she leaves the team, unless she is the last.</summary>
    void Drop(Card k)
    {
        k.held = false; Unmark(); var middle = k.at.anchoredPosition + new Vector2(k.at.sizeDelta.x / 2, -k.at.sizeDelta.y / 2);
        if (!Inside(middle)) { if (cards.Count > 1) Seat_(k.slot, null, 0); else { picked = null; Mean(); } return; } var at = Floor(middle); if (Near(at, k) is { } other) Change(k, other); else Send(k, Under(at));
    }

    // ---------------------------------------------------------------- what is shown while one chooses

    /// <summary>Whoever is meant has a ring, columns closed to her are dark and show a lock.</summary>
    void Mean()
    {
        Job? job = picked?.job ?? fresh_; int slot = picked?.slot ?? Mathf.Max(0, Array.FindIndex(Progress.Team, j => j == null));
        for (int c = 1; c <= Formation.Columns; c++) { bool open = job is not { } j || Formation.Allowed(j, c), good = open && job != null; lanes[c].plate.color = good ? A(Gold, .16f) : open ? A(White, .06f) : new Color(0, 0, 0, .28f); lanes[c].sign.enabled = !open; }
        foreach (var k in cards) k.name.color = k == picked ? Gold : White; foreach (var (who, (ring, many)) in choices) { ring.enabled = fresh_ == who; int n = 0; foreach (var k in cards) if (k.job == who) n++; many.text = n == 0 ? "" : n == 1 ? "\u2022" : "x" + n; }
        if (picked != null && !picked.held) Mark(picked.goal, Gold); else if (picked == null) Unmark();
    }
    void Mark(Vector3 at, Color c) { mark.enabled = true; mark.color = c; mark.rectTransform.anchoredPosition = new Vector2(at.x, at.z) / Unit_; }
    void Unmark() { if (mark) mark.enabled = false; }
    /// <summary>While something is dragged: where it would come to stand, in gold, or in red where it may not.</summary>
    void Aim_(Job job, int slot, Vector3 at, bool inside)
    {
        if (!inside) { Unmark(); return; } var own = cards.Find(c => c.slot == slot); var other = Near(at, own); int column = other != null ? Formation.Of(other.slot, other.job) : Under(at); bool good = Formation.Allowed(job, column);
        if (other != null) { if (own != null) good &= Formation.Allowed(other.job, Formation.Of(own.slot, own.job)); Mark(other.goal, good ? Gold : Hostile.Item1); return; }
        int free = slot >= 0 ? slot : Array.FindIndex(Progress.Team, j => j == null); if (free < 0) { var last = Last(column); if (last != null) Mark(last.goal, good ? Gold : Hostile.Item1); else Unmark(); return; }
        good &= Formation.Fits(free, job, column); int n = 0, before = 0; foreach (var c in cards) if (c != own && Formation.Of(c.slot, c.job) == column) { n++; if (c.slot < free) before++; } Mark(good ? Spot_(column, before, n + 1) : new Vector3(LaneMid(column), 0, at.z), good ? Gold : Hostile.Item1);
    }

    /// <summary>Heroes walk to where they belong, and a refused column glows red for a moment.</summary>
    void Glide(float dt)
    {
        foreach (var k in cards) if (!k.held && k.spot != k.goal) { k.spot = Vector3.Lerp(k.spot, k.goal, 1 - Mathf.Exp(-13 * dt)); if ((k.spot - k.goal).sqrMagnitude < .0001f) k.spot = k.goal; Put_(k); }
        if (refusing > 0) { refusing = Mathf.Max(0, refusing - dt * 1.6f); lanes[refused].plate.color = Color.Lerp(A(White, .06f), A(Hostile.Item1, .45f), refusing); }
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
