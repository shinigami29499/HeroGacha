using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The row along the lower edge of the fight: one block for each hero with a card of her face in her theme colour, health, mana, and her two skills as squares; the signs of what is on her have a line of their own. A light runs around a skill that works by itself. Press and hold on a sign or a square explains it (owner, 27 December 2026).</summary>
public partial class Hud
{
    enum Phase { None, Ready, Wait, Mana, Down }
    /// <summary>One skill as a square.</summary>
    class Slot { public Hero who; public int n = -1; public Slab art, line, run; public Veil veil; public Figure wait; public Phase phase; public bool auto; public int shown = -1; }
    /// <summary>The health and the mana of one body, with their numbers: the whole width, or one half of it while two bodies of one hero stand.</summary>
    class Part_
    {
        public Hero who; public Slab life, late, mana; public Toll toll; public Sheen sheen; public Bond bond; public Figure health, magic; public Text most; public float from; int hp = -1, mp = -1;          // from: where the bars of the block begin
        public void Show(float dt) { float now = who.Health / who.maxHealth; life.Fill = now; toll.Show(who, now, dt); late.Fill = late.Fill < now ? now : Mathf.MoveTowards(late.Fill, now, dt * .5f); sheen.Show(who, dt); mana.Fill = who.Power; if (bond) bond.Show(who, now, dt);
            int has = Mathf.CeilToInt(who.Health), full = Mathf.FloorToInt(who.Power * 100 + .01f); if (has != hp) { hp = has; health.Text = has.ToString(); if (most) most.rectTransform.anchoredPosition = new Vector2(from + 15.9f * health.Text.Length + 5, -4); } var tone = now < .3f && who.Alive ? new Color(1, .45f, .40f) : White; if (health.color != tone) health.color = tone; if (full != mp) { mp = full; magic.Text = full.ToString(); }
        }
    }
    /// <summary>One face on the card with its strip; grey while she is down.</summary>
    class Look_ { public Hero who; public Slab face, strip; public Color own; public bool stands = true; }
    /// <summary>home: the place in the team. who: the one the block shows now, for a hero of two bodies the one who stands; kit: what she can do now, which changes when one of the two falls or comes back.</summary>
    class Block { public Hero home, who; public Kit kit; public bool joined; public RectTransform at; public Slab line; public readonly List<Part_> parts = new(); public readonly List<Look_> looks = new(); public Ward ward; public Slab grip; public RectTransform area; public Slab touch; public Text fallen; public CanvasGroup role; public Slab roleSign; public Figure roleLeft; public int roleAt = -1; public Badges signs; public Slot skill, great; public bool leads = true, stands = true; }
    /// <summary>The end of a health bar that burn will still take, in its own colour. What stays in the colour of the bar is the health that will be left. It grows softly and shrinks with the damage.</summary>
    class Toll
    {
        public Slab fire, cut; public float thin; float burn;          // cut: the dark line in front of it; thin: its share of the width
        public void Clear() { burn = 0; fire.Span(0, 0); cut.Span(0, 0); }
        public void Show(Fighter f, float life, float dt)
        {
            burn = Grow(burn, Mathf.Min(life, f.BurnLeft / f.maxHealth), dt);
            float part = Mathf.Min(burn, life), mid = life - part; fire.Span(mid, life);      // never more than the health that is left
            Line(cut, mid, part);
        }
        /// <summary>It grows with its part, so it never pops up, and there is none where nothing lies before it.</summary>
        void Line(Slab s, float at, float part) => s.Span(at, at + Mathf.Min(thin, Mathf.Min(part * .4f, at)));
        static float Grow(float was, float to, float dt) => to < was ? to : Mathf.MoveTowards(was, to, dt * 1.2f);
    }
    /// <summary>The segment, laid over a health bar of the same size.</summary>
    Toll Segments(Transform on, float x, float y, float w, float h) { var t = new Toll { fire = Flat(At(on, x, y, w, h), Ember), cut = Flat(At(on, x, y, w, h), A(Night, .9f)), thin = 1.8f / w }; t.Clear(); return t; }
    /// <summary>The strength of a barrier while it stands: six golden plates in a row, so it is neither the smooth green of the health, the blue line of the mana nor the short white bar of a stun. It lies in a gap that is always free, so nothing moves when it comes and goes.</summary>
    class Ward
    {
        public CanvasGroup fade; public Slab left, late;
        public void Show(Hero h, float dt)
        {
            bool on = h && h.Alive && h.Guarding && h.BarrierFull > 0; var go = fade.gameObject; if (!on && !go.activeSelf) return; float now = h && h.BarrierFull > 0 ? h.Barrier / h.BarrierFull : 0;
            if (!go.activeSelf) { go.SetActive(true); fade.alpha = 0; left.Fill = late.Fill = now; } left.Fill = now; late.Fill = late.Fill < now ? now : Mathf.MoveTowards(late.Fill, now, dt * 1.2f);          // what a blow took stays pale for a moment
            Fade(fade, on, dt); if (!on && fade.alpha <= 0) go.SetActive(false);
        }
        public void Clear() { fade.alpha = 0; fade.gameObject.SetActive(false); }
    }
    static readonly Color Plated = new(1, .80f, .30f), Lit = new(1, .97f, .80f);
    /// <summary>The barrier of light: a pale strip along the upper edge of the health bar, as long as the health it still stands for. So it has a place beside the plates of a dome, and nothing moves. It grows and shrinks softly.</summary>
    class Sheen
    {
        public Slab light, edge;
        public void Show(Hero h, float dt)
        {
            float to = h && h.Alive && h.LightBarrier > 0 ? Mathf.Clamp01(h.LightBarrier / h.maxHealth) : 0, now = Mathf.MoveTowards(light.Wide, to, dt * 2); light.Span(0, now); edge.Span(0, now);
        }
        public void Clear() { light.Span(0, 0); edge.Span(0, 0); }
    }
    Sheen Sheened(Transform on, float x, float y, float w, float h) { float thick = Mathf.Round(h * .4f); var s = new Sheen { edge = Flat(At(on, x, y, w, thick + 1.5f), A(Night, .9f)), light = Flat(At(on, x, y, w, thick), Lit) }; s.Clear(); return s; }
    Ward Warded(Transform on, float x, float y, float w, float h)
    {
        const int plates = 6; var r = At(on, x, y, w, h); var a = new Ward { fade = r.gameObject.AddComponent<CanvasGroup>() }; a.fade.blocksRaycasts = false; Flat(At(r, -1.5f, -1.5f, w + 3, h + 3), A(Night, .92f)); a.late = Flat(At(r, 0, 0, w, h), new Color(1, .96f, .84f)); a.left = Flat(At(r, 0, 0, w, h), Plated);
        float cut = Mathf.Max(1.5f, w * .012f); for (int i = 1; i < plates; i++) Flat(At(r, w * i / plates - cut / 2, 0, cut, h), Night); a.Clear(); return a;
    }
    /// <summary>The star out of the sign of the supporter: the sign for a stun.</summary>
    static Rect Star { get { var r = Cell("supporter"); return new Rect(r.x + r.width * .234f, r.y + r.height * .406f, r.width * .531f, r.height * .516f); } }

    /// <summary>The blocks of the heroes with their signs: not all of it is a button, but none of it is the fight, so no finger there moves the view.</summary>
    public static bool OnBlocks(Vector2 screen)
    {
        var r = one ? one.row : null; if (!r) return false; var c = new Vector3[4]; r.GetWorldCorners(c); return screen.x > c[0].x && screen.x < c[2].x && screen.y < c[2].y + Over * r.lossyScale.y;
    }

    RectTransform row; readonly List<Block> blocks = new(); static readonly int TurnId = Shader.PropertyToID("_Turn"); const float Lap = 2.4f;          // seconds for the light to run once around a square
    const float Stripe = 8, High = 172, Pict = 106, Under_ = 36, Over = 50;          // the strip in the theme colour at the card of the hero, a block, a square, below the row (the finger has it), how far above the block its signs begin
    // A team of seven does not fit beside itself on glass of 16:9 with blocks as wide as those of five. Then each block gives up a part of its card and of the room between its squares; the squares, which a finger uses, keep their size.
    bool tight; float Gap_ => tight ? 10 : 16; float Face_ => tight ? 90 : 106; float Between => tight ? 12 : 28;          // the room between two blocks, the card of the hero, the room between two squares (the finger has it)
    float Side => Face_ + 8; float Wide_ => Side + 2 * Pict + Between;          // where the bars begin, a block
    static int InRow() => Hero.Team.FindAll(h => h.half != Hero.Half.Mor).Count;
    /// <summary>So many blocks of the wider kind do not fit on this glass.</summary>
    bool Crowded(int n) => n * (114 + 2 * Pict + 28) + (n - 1) * 16 > fight.rect.width - 32;

    /// <summary>A block along the lower edge for each hero of the team. Each holds all that belongs to one hero, also to one of two bodies: the second body has no block of its own.</summary>
    void Blocks()
    {
        var team = Hero.Team.FindAll(h => h.half != Hero.Half.Mor); int n = team.Count; tight = Crowded(n); row = Box(fight, new Vector2(.5f, 0), 0, Under_, n * Wide_ + (n - 1) * Gap_, High, new Vector2(.5f, 0)); places["row"] = row; for (int i = 0; i < n; i++) blocks.Add(Built(team[i], i));
    }
    /// <summary>The window was made wider or narrower: the other kind of block is wanted.</summary>
    void Fit_Row() { if (tight == Crowded(InRow())) return; Hush(); Destroy(row.gameObject); blocks.Clear(); Blocks(); }

    /// <summary>The block of this place, built anew when one of two bodies has fallen or come back: her skills, her bar and her full health are other ones then.</summary>
    Block Current(Block b, int i)
    {
        if (!b.home) return b; var now = b.home.Standing_; if (now == b.who && now.Joined == b.joined && now.Kit == b.kit) return b;          // each role of the angel has a skill of its own, so a change of role builds it anew too
        Hush(); float y = b.at.anchoredPosition.y; Destroy(b.at.gameObject); var fresh = Built(b.home, i); fresh.at.anchoredPosition = new Vector2(fresh.at.anchoredPosition.x, y); return fresh;
    }

    Block Built(Hero home, int i)
    {
        float w = Wide_, high = High, fw = Face_, right = Side, rest = w - right, between = Between;
        {
            var h = home.Standing_; var b = new Block { home = home, who = h, kit = h.Kit, joined = h.Joined }; b.at = At(row, i * (w + Gap_), 0, w, high); var e = Theme(h.Kit); Color own = h.Kit.second == Kit.Second.Spirit ? new(1, .54f, .17f) : h.Kit.job switch { Job.Knight => new(1, .87f, .54f), Job.Healer => new(.70f, .90f, .42f), Job.Assassin => new(.46f, .76f, 1), _ => new(1, .54f, .17f) };
            // Owner, 28 December 2026, after a picture: an upright card with nothing but the face, close up, every head as large and every eye as high as the next one's (Tools/cards.py cuts them so), and down its left side a strip in the theme colour.
            var face = At(b.at, 0, 0, fw, high); places["face" + i] = face; Flat(At(face, -2, 4, fw, high), A(Night, .5f)).Round(3).Soft(10);
            if (home.half == Hero.Half.None)
            {
                var look = Portrait(h.Kit, i, (fw - Stripe) / high); if (look.old) Flat(At(face, 0, 0, fw, high), new Color(.46f, .15f, .13f)).Foot(new Color(.10f, .04f, .07f));
                b.looks.Add(new Look_ { who = h, face = Draw(At(face, Stripe, 0, fw - Stripe, high), look, Color.white), strip = Flat(At(face, 0, 0, Stripe, high), e.strip), own = e.strip });
            }
            else for (int k = 0; k < 2; k++)          // two bodies: both faces in one card, Eva above with a black strip, Mor below with a white one (Teams/confirmed/twins.md)
            {
                var one_ = k == 0 ? home : home.Twin; var tone = k == 0 ? new Color(.11f, .10f, .13f) : new Color(.93f, .93f, .97f); if (!one_) continue;
                b.looks.Add(new Look_ { who = one_, face = Draw(At(face, Stripe, k * high / 2, fw - Stripe, high / 2), Sister(k == 0, (fw - Stripe) / (high / 2)), Color.white), strip = Flat(At(face, 0, k * high / 2, Stripe, high / 2), tone), own = tone });
            }
            b.line = Flat(At(face, -3, -3, fw + 6, high + 6), White).Round(4); b.line.line = 3; b.fallen = Word(At(face, Stripe, 67, fw - Stripe, 38), "DOWN", TextNote, White, TextAnchor.MiddleCenter, true); b.fallen.enabled = false; OnTap(Flat(At(face, 0, 0, fw, high), Clear), () => Hero.One = h.Alive ? h : Hero.One);
            if (h.Joined) { float half = (rest - 6) / 2; Bar_(home, right, half); Bar_(home.Twin, right + half + 6, half); } else Bar_(h, right, rest);          // while both stand each has her own health and her own mana: Eva's at the left, Mor's at the right, each above her ultimate
            void Bar_(Hero who, float x, float wide)
            {
                Flat(At(b.at, x, 30, wide, 13), A(Night, .92f)); var p = new Part_ { from = right, who = who, late = Flat(At(b.at, x, 30, wide, 13), new Color(1, .42f, .36f)), life = Shaded(Flat(At(b.at, x, 30, wide, 13), White), Healthy), toll = Segments(b.at, x, 30, wide, 13), sheen = Sheened(b.at, x, 30, wide, 13) }; b.parts.Add(p); bool whole = wide == rest;
                Flat(At(b.at, x, 45, wide, 6), A(Night, .92f)); p.mana = Shaded(Flat(At(b.at, x, 45, wide, 6), White), Manaful); if (home.half != Hero.Half.None) p.bond = Bond.Lay(b.at, x, 30, wide, 13);
                p.health = Number(At(b.at, x, whole ? 1 : 4, 90, whole ? 24 : 21), "", White); p.magic = Number(At(b.at, x + wide - 80, whole ? 3 : 6, 80, whole ? 22 : 18), "", Sky, 1); if (whole) p.most = Word(At(b.at, right + 54, 4, 70, 22), "/" + Mathf.RoundToInt(who.maxHealth), TextNote, Dim);
            }
            // Under the mana, in the free gap above the skills. The finger may miss it a little: the whole field of bars counts while it stands.
            b.ward = Warded(b.at, right, 55, rest, 7); var field = At(b.at, right - 4, 24, rest + 8, 41); places["barrier" + i] = field; b.grip = Flat(field, Clear); OnHold(b.grip, null, p => { if (p is { } at) Tell(Spot_(field), at, Walled.name, Cell("dome"), Plated, Walled.text, h.Kit, "", () => Mathf.CeilToInt(h.Barrier) + " / " + Mathf.RoundToInt(h.BarrierFull)); else Hush(); }); b.grip.raycastTarget = false;
            b.signs = Signs(At(b.at, 0, -Over, w, 40), 40, 7); b.area = At(b.at, -4, -Over - 8, w + 4, 54); places["signs" + i] = b.area; b.touch = Flat(b.area, Clear); OnHold(b.touch, null, p => Told(b, p)); b.touch.raycastTarget = false;
            // The two sisters have no skill with a waiting time: both squares are ultimates, Eva's at the left and Mor's at the right. A true form has a skill and an ultimate like every hero.
            float next = right + Pict + between;
            if (h.Kit.Cools) { b.skill = Square_(b, own, right, h.Kit.Active, "skill", h, -1); b.great = Square_(b, own, next, h.Kit.Ultimate, "great", h, 0); }
            else { b.skill = Square_(b, own, right, home.Kit.Ultimate, "skill", home, 0); b.great = Square_(b, own, next, (home.Twin ? home.Twin : home).Kit.Ultimate, "great", home.Twin ? home.Twin : home, 0); }
            if (home.half != Hero.Half.None)          // the angel's role now and the seconds until she changes it, along the lower edge of her face
            {
                var r = At(face, Stripe, high / 2 - 34, fw - Stripe, 34); b.role = r.gameObject.AddComponent<CanvasGroup>(); b.role.blocksRaycasts = false; b.role.alpha = 0; Flat(At(r, 0, 0, fw - Stripe, 34), A(Night, .82f)); b.roleSign = Sign(At(r, 12, 4, IconXS, IconXS), "knight", White); b.roleLeft = Number(At(r, 46, 6, 44, 22), "", White);
            }
            return b;
        }
        Slot Square_(Block b, Color own, float x, Skill s, string name, Hero whose, int n)          // n: Hero.CallGreat or Hero.CallOwn
        {
            const float d = Pict, round = 7; var r = At(b.at, x, High - d, d, d); places[name + i] = r; var kit = whose.Kit; var k = new Slot { who = whose, n = n, auto = s.auto }; Action act = n >= 0 ? () => Greatly(whose, n) : s.auto ? null : whose.AskSkill;
            k.art = home.half == Hero.Half.None ? Draw(At(r, 0, 0, d, d), Small(kit, s, 1), Color.white).Round(round) : SpiritTile(At(r, 0, 0, d, d), d, kit, s, round);
            k.veil = At(r, 0, 0, d, d).gameObject.AddComponent<Veil>(); k.veil.picture = icons; k.veil.blank = Cell("").center; k.veil.raycastTarget = false; k.line = Flat(At(r, 0, 0, d, d), White).Round(round).Line(2);
            if (k.auto) { k.run = Flat(At(r, -2, -2, d + 4, d + 4), Fire).Round(9).Line(3).Soft(4); k.run.run = true; k.run.enabled = false; }
            k.wait = Number(At(r, 0, d * .27f, d, d * .46f), "", White, .5f);
            float left = x > right ? between / 2 : right - fw; OnHold(Flat(At(r, -left, 0, left + d + between / 2, d + Under_), Clear), act, p => { if (p is { } at) Tell(Spot_(r), at, s.name, Cell(s.icon), own, s.text, whose.Kit, n >= 0 ? "100 mana" : kit.rest.ToString("0.#") + " s", null); else Hush(); }); if (n >= 0 || whose.half != Hero.Half.None) { var tap = r.GetChild(r.childCount - 1).GetComponent<Tap>(); tap.aim = (at, reads, already) => Drawn_(whose, n, at, reads, already); tap.loose = at => Loose(whose, n, at); } return k;
        }
    }

    Badges Signs(RectTransform r, float size, float gap) { var s = r.gameObject.AddComponent<Badges>(); s.picture = icons; s.blank = Cell("").center; s.size = size; s.gap = gap; s.raycastTarget = false; return s; }
    /// <summary>A button that explains itself when the finger stays on it. It acts when the finger lets go earlier, so that nobody uses a skill only to read about it.</summary>
    static void OnHold(Graphic g, Action act, Action<Vector2?> hold) { OnTap(g, act); g.gameObject.GetComponent<Tap>().hold = hold; }

    void Live(Block b, bool leads, float dt)
    {
        var h = b.who; if (!h) return; foreach (var p_ in b.parts) { if (!p_.who) return; p_.Show(dt); } b.ward.Show(h, dt); bool walled = h.Guarding && h.BarrierFull > 0; if (b.grip.raycastTarget != walled) b.grip.raycastTarget = walled;
        // The leader has a white edge and stands a little higher, the others have none. Last Ember has its sign and does not colour the edge. Never a glow (owner, 27 December 2026).
        if (leads != b.leads) { b.leads = leads; b.line.enabled = leads; } var p = b.at.anchoredPosition; float y = Mathf.Lerp(p.y, leads ? 12 : 0, 1 - Mathf.Exp(-14 * dt)); if (Mathf.Abs(y - p.y) > .05f) b.at.anchoredPosition = new Vector2(p.x, y);
        if (h.Alive != b.stands) { b.stands = h.Alive; b.fallen.enabled = !h.Alive; }
        foreach (var l in b.looks) if (l.who && l.who.Alive != l.stands) { l.stands = l.who.Alive; l.face.Grey(l.stands ? 0 : 1); l.face.color = l.stands ? Color.white : new Color(.42f, .42f, .44f); l.strip.color = l.stands ? l.own : new Color(.35f, .35f, .37f); }
        // Only where signs are a finger is caught; beside them it reaches what lies below.
        Gather(h, b.signs, false); var all = b.signs.spots; float end = all.Count == 0 ? 0 : all[^1].at.xMax + 8; if (b.touch.raycastTarget != end > 0) b.touch.raycastTarget = end > 0; if (end > 0 && b.area.sizeDelta.x != end) b.area.sizeDelta = new Vector2(end, 54);
        Square(b.skill); Square(b.great);
        if (b.role)
        {
            bool on = h.SwapFull > 0 && h.Alive; Fade(b.role, on, dt); if (on) { string sign = h.Form == Form.Bow ? "ranger" : "knight"; var part = Cell(sign); if (b.roleSign.part != part) { b.roleSign.part = part; b.roleSign.SetVerticesDirty(); } int left = Mathf.CeilToInt(h.SwapLeft); if (left != b.roleAt) { b.roleAt = left; b.roleLeft.Text = left.ToString(); } }
        }
        void Square(Slot k)
        {
            var w = k.who; if (!w) return; if (k.n < 0) Paint(k, !w.Alive ? Phase.Down : w.Wait > 0 ? Phase.Wait : Phase.Ready, w.Wait / w.Kit.rest, w.Wait); else Paint(k, !w.Alive ? Phase.Down : w.ReadyFor(k.n) && !w.Casting ? Phase.Ready : Phase.Mana, w.Power, 0);
        }
    }

    /// <summary>Ready: full picture. Waiting: grey, a dark piece like on a clock, the seconds. Too little mana: it fills from below. An ultimate that is ready has no word on it and no glow, only its full picture and the white edge (owner, 27 December 2026); around a skill that works by itself runs a light, only while it is ready.</summary>
    void Paint(Slot k, Phase now, float part, float seconds)
    {
        k.veil.Show(now == Phase.Wait ? 1 : now == Phase.Mana ? 2 : 0, part); int left = now == Phase.Wait ? Mathf.CeilToInt(seconds) : -1; if (left != k.shown) { k.shown = left; k.wait.Text = left < 0 ? "" : left.ToString(); }          // letters only for another number
        if (now == k.phase) return; k.phase = now; bool ready = now == Phase.Ready, down = now == Phase.Down; k.art.Grey(ready ? 0 : down ? 1 : .8f); k.art.color = ready ? Color.white : down ? new Color(.35f, .35f, .37f) : new Color(.85f, .85f, .87f);
        k.line.color = down ? new Color(.29f, .31f, .35f) : !ready ? new Color(.52f, .55f, .61f) : White; k.line.SetVerticesDirty(); if (k.run) k.run.enabled = ready;
    }

    // ---------------------------------------------------------------- signs of what is on a fighter

    readonly Fighter.State[] states = new Fighter.State[Fighter.MostStates]; readonly List<Badges.Tag> tags = new();
    // What a skill gives in stacks of attack and defense has one sign for each, with the number that is left (owner, 29 December 2026). The skills behind them, Rising Flame, Last Ember, Sanctuary and Dragon Blessing, therefore have no sign of their own: the same bonus would stand there twice.
    // The stacks come first in the block, always in the same place. Over a head bad ones come first, and more defense is not shown there (owner); only heroes have it, and their block tells it.
    static readonly int[] InBlock = Of(Fighter.Mark.AttackUp, Fighter.Mark.AttackDown, Fighter.Mark.DefenseUp, Fighter.Mark.DefenseDown, Fighter.Mark.Light, Fighter.Mark.Dome, Fighter.Mark.Barrier, Fighter.Mark.Invulnerable, Fighter.Mark.Song, Fighter.Mark.Stun, Fighter.Mark.Burn, Fighter.Mark.Bleed, Fighter.Mark.Silence),
        OverHead = Of(Fighter.Mark.Bleed, Fighter.Mark.Burn, Fighter.Mark.Silence, Fighter.Mark.DefenseDown, Fighter.Mark.AttackDown, Fighter.Mark.AttackUp, Fighter.Mark.Light, Fighter.Mark.Dome, Fighter.Mark.Barrier, Fighter.Mark.Invulnerable, Fighter.Mark.Song);          // no stun there: the white bar with the star tells it
    static int[] Of(params Fighter.Mark[] all) => System.Array.ConvertAll(all, m => (int)m);
    const int MostOverHead = 3;
    static Color Hex(int c) => new((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);
    static readonly (Color plate, Color line) Good = (Hex(0xB9801C), Hex(0xFFD36B)), Calm = (Hex(0x2F7FC4), Hex(0x7FD0FF)), Red_ = (Hex(0xB5342B), Hex(0xFF8D7C)), Violet = (Hex(0x7A3CC0), Hex(0xCF9BFF)), Hot = (Hex(0xC4541A), Hex(0xFFB35C)), Dull = (Hex(0x4A5878), Hex(0x9FB0D8)); static readonly Color Faint = Hex(0x5A3423);

    static (Rect sign, (Color plate, Color line) tone, bool bad) Look(int id) => (Fighter.Mark)id switch
    {
        Fighter.Mark.Stun => (Star, Red_, true), Fighter.Mark.Burn => (Cell("burn"), Hot, true),
        Fighter.Mark.Song => (Cell("song"), Good, false),
        Fighter.Mark.Bleed => (Cell("fangs"), Red_, true), Fighter.Mark.Silence => (Cell("lock"), Dull, true), Fighter.Mark.Barrier => (Cell("dome"), Calm, false),
        Fighter.Mark.AttackUp => (Cell("power"), Good, false), Fighter.Mark.AttackDown => (Cell("snapped"), Red_, true), Fighter.Mark.DefenseUp => (Cell("guard"), Calm, false), Fighter.Mark.DefenseDown => (Cell("cracked"), Red_, true),
        Fighter.Mark.Light => (Cell("healer"), Calm, false), Fighter.Mark.Dome => (Cell("dome"), Calm, false), _ => (Cell("wall"), Calm, false),
    };

    /// <summary>Reads what is on this fighter and shows it.</summary>
    void Gather(Fighter f, Badges on, bool head)
    {
        int n = Read(f); tags.Clear();
        foreach (int id in head ? OverHead : InBlock)
        {
            int at = -1; for (int i = 0; i < n; i++) if ((int)states[i].what == id) { at = i; break; } if (at < 0) { on.longest[id] = 0; continue; } if (head && tags.Count == MostOverHead) continue;
            var look = Look(id); var t = new Badges.Tag { id = id, sign = look.sign, plate = look.tone.plate, line = look.tone.line, bad = look.bad, pieces = -1 };
            var s = states[at]; float full = s.full > 0 ? s.full : on.longest[id] = Mathf.Max(on.longest[id], s.left); t.share = full > 0 ? s.left / full : 1;
            if (id == (int)Fighter.Mark.Burn) { t.number = s.level; t.pieces = Mathf.Clamp(s.count, 0, 5); if (s.level == 0) t.plate = Faint; } else if (id is (int)Fighter.Mark.Bleed or >= (int)Fighter.Mark.AttackUp) t.number = s.count;
            tags.Add(t);
        }
        on.Show(tags);
    }

    // ---------------------------------------------------------------- press and hold

    /// <summary>The panel with an explanation: a sign, a name, a text. The page of the hero and the fight each have one.</summary>
    class Pane { public RectTransform at; public CanvasGroup fade; public Slab line, disc, sign, behind; public Text name, clock; public Prose usual, thick; public Hud hud; public bool open; public Func<string> time;
        public const float Wide = 540, Side = 26;
        public Vector2 Say(string title, Rect part, Color tone, Passage t, string right = "") { name.text = title; name.color = line.color = disc.color = tone; clock.text = right; sign.part = part; sign.SetVerticesDirty(); usual.Say(t, hud.plain, false); thick.Say(t, hud.heavy, true); return new Vector2(Wide, 82 + t.high + 22); } }
    Pane NewPane(Transform on)
    {
        const float w = Pane.Wide, side = Pane.Side; var p = At(on, 0, 0, w, 200); var n = new Pane { at = p, hud = this, fade = p.gameObject.AddComponent<CanvasGroup>() }; n.fade.blocksRaycasts = false; n.fade.alpha = 0;
        Slab Fill_(Color c, float drop = 0) { var f = Whole(p, "Plate"); f.offsetMin = f.offsetMax = new Vector2(0, -drop); return Flat(f, c).Round(CornerS); }
        // Frosted glass (owner, 27 December 2026): the soft picture of what lies behind, a smoke tint, a little light from above, a thin bright rim and the colour of the word along the upper edge.
        Fill_(new Color(0, 0, .03f, .75f), 6).Soft(34); n.behind = Draw(Whole(p, "Behind"), null, new Rect(0, 0, 1, 1), Color.white).Round(CornerS); n.behind.enabled = false; Fill_(new Color(.07f, .078f, .13f, on == fight ? .7f : .92f));
        var sheen = At(p, 0, 0, w, 90); sheen.anchorMax = new Vector2(1, 1); sheen.sizeDelta = new Vector2(0, 90); Flat(sheen, A(Color.white, .12f)).Foot(A(Color.white, 0)).Round(CornerS); Fill_(A(Color.white, .45f)).Line(2); n.line = Flat(At(p, 14, 0, w * .4f, 3), White); n.disc = Flat(At(p, side - 3, 17, 54, 54), White).Cut(27); n.sign = Sign(At(p, side + 10, 30, IconS, IconS), "", new Color(.085f, .08f, .13f)); n.name = Word(At(p, side + 62, 20, w - side * 2 - 62, 48), "", TextNote, White, thick: true, dark: false); n.clock = Word(At(p, w - side - 120, 20, 120, 48), "", TextNote, Dim, TextAnchor.MiddleRight, dark: false);
        n.usual = At(p, side, 82, w - 2 * side, 10).gameObject.AddComponent<Prose>(); n.thick = At(p, side, 82, w - 2 * side, 10).gameObject.AddComponent<Prose>(); n.usual.raycastTarget = n.thick.raycastTarget = false; p.gameObject.SetActive(false); return n;
    }

    Pane told; string telling = "";
    /// <summary>A place on the glass, and a box of the fight, measured from the upper left corner of the fight.</summary>
    Vector2 OnFight(Vector2 screen) { RectTransformUtility.ScreenPointToLocalPointInRectangle(fight, screen, null, out var p); var r = fight.rect; return new Vector2(p.x - r.xMin, r.yMax - p.y); }
    Rect Spot_(RectTransform t) { var r = t.rect; Vector2 a = OnFight(t.TransformPoint(new Vector3(r.xMin, r.yMax))), b = OnFight(t.TransformPoint(new Vector3(r.xMax, r.yMin))); return Rect.MinMaxRect(a.x, a.y, b.x, b.y); }

    /// <summary>Opens the explanation beside the finger. right: a word in the upper right corner; time: the same, asked again all the time.</summary>
    void Tell(Rect word, Vector2 screen, string title, Rect sign, Color tone, string text, Kit kit, string right, Func<string> time)
    {
        told ??= NewPane(fight); const float w = Pane.Wide - 2 * Pane.Side; var t = Passage.Lay(text, kit, w, Sized(22), Prose.Ruler(plain, heavy, glass.scaleFactor), flat: true); var size = told.Say(title, sign, tone, t, right); told.time = time;
        var at = Hint.Beside(Hint.Shrink(new Rect(0, 0, fight.rect.width, fight.rect.height)), size, OnFight(screen), word); told.at.sizeDelta = size; told.at.anchoredPosition = new Vector2(at.x, -at.y); told.at.gameObject.SetActive(true); Glaze(!told.open); told.open = true; telling = title;
    }
    RenderTexture frost;
    /// <summary>What the glass of the explanation shows: the soft fight where the panel lies now. A new picture only when it opens.</summary>
    void Glaze(bool fresh)
    {
        if (fresh || !frost) Snap(ref frost, "Frost", 3); var pane = told.behind; pane.enabled = frost; if (!frost) return;
        var r = told.at.rect; Vector3 a = told.at.TransformPoint(r.min), b = told.at.TransformPoint(r.max); pane.picture = frost; pane.part = Rect.MinMaxRect(a.x / Screen.width, a.y / Screen.height, b.x / Screen.width, b.y / Screen.height); pane.SetAllDirty();
    }
    void Hush() { if (told != null) told.open = false; telling = ""; }

    /// <summary>The finger stays on the signs of a block: the nearest one explains itself.</summary>
    void Told(Block b, Vector2? where)
    {
        if (where is not { } screen) { Hush(); return; } var all = b.signs.spots; if (all.Count == 0) return; var box = Spot_(b.signs.rectTransform); float x = OnFight(screen).x - box.x, k = box.width / b.signs.rectTransform.rect.width, least = 1e9f; var best = all[0];
        foreach (var s in all) { float d = Mathf.Max(s.at.xMin * k - x, x - s.at.xMax * k); if (d < least) { least = d; best = s; } }
        var look = Look(best.id); var kit = b.who.Kit; var (title, text) = Meaning(best.id, ref kit); int id = best.id; var who = b.who;
        Tell(new Rect(box.x + best.at.x * k, box.y, best.at.width * k, box.height), screen, title, look.sign, look.tone.line, text, kit, "", () => { int n = Read(who); for (int i = 0; i < n; i++) if ((int)states[i].what == id && states[i].left > 0) return states[i].left.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " s"; return ""; });
    }

    /// <summary>The explanation of a barrier with a strength.</summary>
    static (string name, string text) Walled { get { if (Glossary.Of("barrier") is { } e) return (e.name, e.text); var kit = Kit.Of(Job.Warrior); return Meaning((int)Fighter.Mark.Dome, ref kit); } }

    /// <summary>What a sign means: the explanation of its word, or the text of the skill it comes from, for whatever only one skill gives. kit: whose numbers the text names.</summary>
    static (string title, string text) Meaning(int id, ref Kit kit)
    {
        string word;
        switch ((Fighter.Mark)id) { case Fighter.Mark.Song: kit = Kit.Of(Job.Supporter); return (kit.First.name, kit.First.text); case Fighter.Mark.Stun: word = "stun"; break; case Fighter.Mark.Burn: word = "burn"; break; case Fighter.Mark.Barrier: word = "barrier"; break; case Fighter.Mark.AttackDown: word = "atkdown"; break; case Fighter.Mark.AttackUp: word = "atkup"; break; case Fighter.Mark.DefenseUp: word = "defup"; break; case Fighter.Mark.DefenseDown: word = "defdown"; break; case Fighter.Mark.Light: word = "regen"; break; case Fighter.Mark.Bleed: word = "bleed"; break; case Fighter.Mark.Silence: word = "silence"; break; case Fighter.Mark.Invulnerable: word = "safe"; break; default: word = "block"; break; }
        var e = Glossary.Of(word); return (e.name, e.text);
    }

    /// <summary>Every picture: the panel comes and goes softly, its time runs.</summary>
    void Telling(float dt)
    {
        if (told == null || !told.at.gameObject.activeSelf) return; if (told.open && told.time != null) { string t = told.time(); if (told.clock.text != t) told.clock.text = t; }
        float to = told.open ? 1 : 0; if (told.fade.alpha != to) told.fade.alpha = Mathf.MoveTowards(told.fade.alpha, to, dt * 9); if (!told.open && told.fade.alpha == 0) told.at.gameObject.SetActive(false);
    }

    /// <summary>Only for checks: the numbers of the signs in the block of this hero (Fighter.Mark), the name of what is explained now ("" = nothing), and whether its panel lies inside the glass.</summary>
    public static List<int> Shows(Hero h) { var all = new List<int>(); foreach (var b in one.blocks) if (b.who == h) foreach (var s in b.signs.spots) all.Add(s.id); return all; }
    /// <summary>Only for checks: which block shows this hero, also as the second of two bodies, -1: none; and what its two squares call: whose ultimate, and which one (-1: a skill).</summary>
    public static int RowOf_(Hero h) => one.blocks.FindIndex(b => b.home == h || b.home && b.home.Twin && b.home.Twin == h);
    public static (Hero who, int n) Calls_(int block, bool right) { var k = right ? one.blocks[block].great : one.blocks[block].skill; return (k.who, k.n); }
    /// <summary>Only for checks: the strength shown over the head and in the block, 0 to 1; -1: no bar.</summary>
    public static (float head, float block) Walls(Hero h)
    {
        float a = -1, c = -1; foreach (var b in one.bars) if (b.who == h && b.ward.fade.gameObject.activeSelf) a = b.ward.left.Fill; foreach (var b in one.blocks) if (b.who == h && b.ward.fade.gameObject.activeSelf) c = b.ward.left.Fill; return (a, c);
    }
    public static (string name, bool inside) Tells { get { if (one.telling == "" || one.told == null) return ("", true); var r = one.Spot_(one.told.at); var f = one.fight.rect; return (one.telling, r.xMin >= 0 && r.yMin >= 0 && r.xMax <= f.width && r.yMax <= f.height); } }
}
