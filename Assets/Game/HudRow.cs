using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The row along the lower edge of the fight: one block for each hero with her picture, her class and element, health, mana, and her two skills as squares; the signs of what is on her have a line of their own. A light runs around a skill that works by itself. Press and hold on a sign or a square explains it (owner, 27 December 2026).</summary>
public partial class Hud
{
    enum Phase { None, Ready, Wait, Mana, Down }
    /// <summary>One skill as a square.</summary>
    class Slot { public Slab art, line, run, trim, gauge; public Color own; public RectTransform plate; public Veil veil; public Figure wait; public Phase phase; public bool auto, great; }
    class Block { public Hero who; public RectTransform at; public Slab face, life, late, mana, line; public Toll toll; public Ward ward; public Slab grip; public RectTransform area; public Slab touch; public Figure health, magic; public Text most, fallen; public Badges signs; public Slot skill, great; public bool leads = true, stands = true; public int hp = -1, mp = -1; }
    /// <summary>The end of a health bar that burn and poison will still take, each in its own colour: burn at the very end, poison before it. What stays in the colour of the bar is the health that will be left. It grows softly and shrinks with the damage.</summary>
    class Toll
    {
        public Slab fire, venom, cut, slit; public float thin; float burn, poison;          // cut and slit: the dark lines in front of burn and poison; thin: their share of the width
        public void Clear() { burn = poison = 0; fire.Span(0, 0); venom.Span(0, 0); cut.Span(0, 0); slit.Span(0, 0); }
        public void Show(Fighter f, float life, float dt)
        {
            burn = Grow(burn, Mathf.Min(life, f.BurnLeft / f.maxHealth), dt); poison = Grow(poison, Mathf.Min(life, f.PoisonLeft / f.maxHealth), dt);
            float both = burn + poison, k = both > life ? life / both : 1, mid = life - burn * k, low = life - both * k; fire.Span(mid, life); venom.Span(low, mid);      // together never more than the health that is left
            Line(cut, mid, burn * k); Line(slit, low, poison * k);
        }
        /// <summary>It grows with its part, so it never pops up, and there is none where nothing lies before it.</summary>
        void Line(Slab s, float at, float part) => s.Span(at, at + Mathf.Min(thin, Mathf.Min(part * .4f, at)));
        static float Grow(float was, float to, float dt) => to < was ? to : Mathf.MoveTowards(was, to, dt * 1.2f);
    }
    /// <summary>Both segments, laid over a health bar of the same size.</summary>
    Toll Segments(Transform on, float x, float y, float w, float h) { var t = new Toll { venom = Flat(At(on, x, y, w, h), Venom), fire = Flat(At(on, x, y, w, h), Ember), slit = Flat(At(on, x, y, w, h), A(Night, .9f)), cut = Flat(At(on, x, y, w, h), A(Night, .9f)), thin = 1.8f / w }; t.Clear(); return t; }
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
    static readonly Color Plated = new(1, .80f, .30f);
    Ward Warded(Transform on, float x, float y, float w, float h)
    {
        const int plates = 6; var r = At(on, x, y, w, h); var a = new Ward { fade = r.gameObject.AddComponent<CanvasGroup>() }; a.fade.blocksRaycasts = false; Flat(At(r, -1.5f, -1.5f, w + 3, h + 3), A(Night, .92f)); a.late = Flat(At(r, 0, 0, w, h), new Color(1, .96f, .84f)); a.left = Flat(At(r, 0, 0, w, h), Plated);
        float cut = Mathf.Max(1.5f, w * .012f); for (int i = 1; i < plates; i++) Flat(At(r, w * i / plates - cut / 2, 0, cut, h), Night); a.Clear(); return a;
    }
    /// <summary>The star out of the sign of the supporter: the sign for a stun.</summary>
    static Rect Star { get { var r = Cell("supporter"); return new Rect(r.x + r.width * .234f, r.y + r.height * .406f, r.width * .531f, r.height * .516f); } }

    RectTransform row; readonly List<Block> blocks = new(); static readonly int TurnId = Shader.PropertyToID("_Turn"); const float Lap = 2.4f;          // seconds for the light to run once around a square
    const float Face_ = 122, Wide_ = 352, High = 172, Side = 130, Pict = 106, Over = 46;          // the picture of the hero, a block, where the bars begin, a square, how far above the block its signs begin

    /// <summary>Five blocks along the lower edge. Each holds all that belongs to one hero.</summary>
    void Blocks()
    {
        const float w = Wide_, high = High, gap = 16, fw = Face_, right = Side, rest = w - right; int n = Hero.Team.Count; row = Box(fight, new Vector2(.5f, 0), 0, 20, n * w + (n - 1) * gap, high, new Vector2(.5f, 0));
        for (int i = 0; i < n; i++)
        {
            var h = Hero.Team[i]; var b = new Block { who = h }; blocks.Add(b); b.at = At(row, i * (w + gap), 0, w, high); var e = Element(h.Kit); bool light = e.sign == "light"; Color own = light ? new Color(1, .87f, .54f) : new Color(1, .54f, .17f);
            var face = At(b.at, 0, 0, fw, high); places["face" + i] = face; var look = Portrait(h.Kit, i, fw / high); if (look.old) Flat(At(face, 0, 0, fw, high), new Color(.46f, .15f, .13f)).Round(10).Foot(new Color(.10f, .04f, .07f));
            b.face = Draw(At(face, 0, 0, fw, high), look, Color.white).Round(10); Flat(At(face, 0, 0, fw, 76), A(Night, .75f)).Round(10).Foot(A(Night, 0)).free = true; Flat(At(face, 0, high - 112, fw, 112), A(Night, 0)).Foot(A(Night, .97f)).Round(10).free = true; Edge(face, 9, e.strip);
            Number(At(face, 20, 12, 40, 32), (i + 1).ToString(), White); Word(At(face, 20, high - 42, 90, 32), h.Kit.hero, 24, White, thick: true); for (int k = 0; k < 2; k++) { var chip = At(face, 18 + k * 42, high - 82, 38, 38); Flat(At(chip, 0, 0, 38, 38), A(Night, .80f)).Round(7); Sign(At(chip, 4, 4, 30, 30), k == 0 ? Names[(int)h.job] : e.sign, k == 0 ? White : e.tone); }
            b.line = Flat(At(face, 0, 0, fw, high), White).Round(10); b.line.line = 3; b.fallen = Word(At(face, 0, 54, fw, 38), "DOWN", 28, White, TextAnchor.MiddleCenter, true); b.fallen.enabled = false; OnTap(Flat(At(face, 0, 0, fw, high), Clear), () => Hero.One = h.Alive ? h : Hero.One);
            b.health = Number(At(b.at, right, 1, 90, 24), "", White); b.most = Word(At(b.at, right + 54, 4, 70, 22), "/" + Mathf.RoundToInt(h.maxHealth), 18, Dim); b.magic = Number(At(b.at, w - 80, 6, 80, 18), "", Sky, 1);
            Flat(At(b.at, right, 30, rest, 13), A(Night, .92f)); b.late = Flat(At(b.at, right, 30, rest, 13), new Color(1, .42f, .36f)); b.life = Flat(At(b.at, right, 30, rest, 13), new Color(.45f, .95f, .42f)).Far(new Color(.22f, .86f, .66f)); b.toll = Segments(b.at, right, 30, rest, 13);
            Flat(At(b.at, right, 45, rest, 6), A(Night, .92f)); b.mana = Flat(At(b.at, right, 45, rest, 6), new Color(.30f, .66f, 1)).Far(new Color(.62f, .94f, 1));
            // Under the mana, in the free gap above the skills. The finger may miss it a little: the whole field of bars counts while it stands.
            b.ward = Warded(b.at, right, 55, rest, 7); var field = At(b.at, right - 4, 24, rest + 8, 41); places["barrier" + i] = field; b.grip = Flat(field, Clear); OnHold(b.grip, null, p => { if (p is { } at) Tell(Spot_(field), at, Walled.name, Cell("dome"), Plated, Walled.text, h.Kit, "", () => Mathf.CeilToInt(h.Barrier) + " / " + Mathf.RoundToInt(h.BarrierFull)); else Hush(); }); b.grip.raycastTarget = false;
            b.signs = Signs(At(b.at, 0, -Over, w, 36), 36, 7); b.area = At(b.at, -4, -Over - 8, w + 4, 50); places["signs" + i] = b.area; b.touch = Flat(b.area, Clear); OnHold(b.touch, null, p => Told(b, p)); b.touch.raycastTarget = false;
            b.skill = Square_(b, right, h.Kit.Active, "skill" + i, own, h.Kit.Active.auto ? null : h.AskSkill); b.great = Square_(b, right + Pict + 10, h.Kit.Ultimate, "great" + i, own, () => { if (h.Alive) h.Ask(); });
        }
        Slot Square_(Block b, float x, Skill s, string name, Color own, Action act)
        {
            const float d = Pict, round = 7; var r = At(b.at, x, High - d, d, d); places[name] = r; var k = new Slot { great = s == b.who.Kit.Ultimate, auto = s.auto };
            k.art = Draw(At(r, 0, 0, d, d), Small(b.who.Kit, s, 1), Color.white).Round(round); k.veil = At(r, 0, 0, d, d).gameObject.AddComponent<Veil>(); k.veil.picture = icons; k.veil.blank = Cell("").center; k.veil.raycastTarget = false; k.line = Flat(At(r, 0, 0, d, d), White).Round(round).Line(2);
            if (k.auto) { k.run = Flat(At(r, -2, -2, d + 4, d + 4), Fire).Round(9).Line(3).Soft(4); k.run.run = true; k.run.enabled = false; }
            k.own = own; void Inset(float v) { foreach (var g in new MaskableGraphic[] { k.art, k.veil, k.line }) { g.rectTransform.anchoredPosition = new Vector2(v, -v); g.rectTransform.sizeDelta = new Vector2(d - 2 * v, d - 2 * v); } } if (k.great)
            {
                if (Tier == 1)
                {
                    Inset(4.5f); k.art.Cut(11); k.veil.round = -11; k.line.Cut(11).Line(3); k.trim = Flat(At(r, 0, 0, d, d), own).Cut(13).Line(1.5f); k.plate = At(r, 8, d - 14, 90, 23);
                    Flat(At(k.plate, -3, -3, 96, 29), Night).Lean(.42f).Round(.6f); Flat(At(k.plate, 0, 0, 90, 23), own).Lean(.42f).Round(.6f); Flat(At(k.plate, 3.4f, 2, 84, 1.5f), A(Color.white, .75f)); Spaced(k.plate, 90, 24, "READY", 18, 1.8f, Night);
                }
                else if (Tier == 2)
                {
                    const float foot = 24; var p = k.art.part; float cut = p.height * foot / d; k.art.part = new Rect(p.x, p.y + cut * .75f, p.width, p.height - cut); k.art.rectTransform.sizeDelta = new Vector2(d, d - foot); k.line.Line(3);
                    Flat(At(r, 0, d - foot, d, foot), new Color(.09f, .10f, .14f)).Round(7); Flat(At(r, 8, d - 14, d - 16, 5), A(Sky, .2f)); k.gauge = Flat(At(r, 8, d - 14, d - 16, 5), Sky); k.plate = At(r, 0, d - foot, d, foot); Flat(At(k.plate, 0, 0, d, foot), own).Round(7); Flat(At(k.plate, 0, 0, d, 8), own); Flat(At(k.plate, 0, 0, d, 2), A(Night, .8f)); Spaced(k.plate, d, foot + 1, "READY", 19, 2.4f, Night); k.line.transform.SetAsLastSibling();
                }
                else
                {
                    Inset(4); k.trim = Flat(At(r, 0, 0, d, d), own).Round(9).Line(2); k.plate = At(r, 24, d - 16, 86, 22);
                    Flat(At(k.plate, -15, -3, 104, 28), Night).Lean(.42f).Round(.6f); Flat(At(k.plate, -12, 0, 8, 22), own).Lean(.42f).Round(.6f); Flat(At(k.plate, 0, 0, 86, 22), Paper).Lean(.42f).Round(.6f); Spaced(k.plate, 86, 23, "READY", 18, 1.6f, Ink);
                }
                k.plate.gameObject.SetActive(false);
            }
            k.wait = Number(At(r, 0, d * .27f, d, d * .46f), "", White, .5f);
            OnHold(Flat(At(r, 0, 0, d, d), Clear), act, p => { if (p is { } at) Tell(Spot_(r), at, s.name, Cell(s.icon), own, s.text, b.who.Kit, k.great ? "100 mana" : b.who.Kit.rest.ToString("0.#") + " s", null); else Hush(); }); return k;
        }
    }

    static int Tier => int.Parse(Environment.GetEnvironmentVariable("TIER") ?? "1");
    /// <summary>A short word in capitals with room between the letters, in the middle of a place.</summary>
    void Spaced(RectTransform on, float w, float h, string text, int size, float gap, Color c)
    {
        var wide = Prose.Ruler(plain, heavy, glass.scaleFactor); float all = -gap; foreach (char x in text) all += wide(x, true, size) + gap; float at = (w - all) / 2; foreach (char x in text) { float one = wide(x, true, size); Word(At(on, at - 9.3f, 0, one + 20, h), x.ToString(), size, c, TextAnchor.MiddleCenter, true, false); Word(At(on, at - 10, 0, one + 20, h), x.ToString(), size, c, TextAnchor.MiddleCenter, true, false); at += one + gap; }
    }

    Badges Signs(RectTransform r, float size, float gap) { var s = r.gameObject.AddComponent<Badges>(); s.picture = icons; s.blank = Cell("").center; s.size = size; s.gap = gap; s.raycastTarget = false; return s; }
    /// <summary>A button that explains itself when the finger stays on it. It acts when the finger lets go earlier, so that nobody uses a skill only to read about it.</summary>
    static void OnHold(Graphic g, Action act, Action<Vector2?> hold) { OnTap(g, act); g.gameObject.GetComponent<Tap>().hold = hold; }

    void Live(Block b, bool leads, float dt)
    {
        var h = b.who; if (!h) return; float life = h.Health / h.maxHealth; b.life.Fill = life; b.toll.Show(h, life, dt); b.late.Fill = b.late.Fill < life ? life : Mathf.MoveTowards(b.late.Fill, life, dt * .5f); b.mana.Fill = h.Power; b.ward.Show(h, dt); bool walled = h.Guarding && h.BarrierFull > 0; if (b.grip.raycastTarget != walled) b.grip.raycastTarget = walled;
        int hp = Mathf.CeilToInt(h.Health), mp = Mathf.FloorToInt(h.Power * 100 + .01f); if (hp != b.hp) { b.hp = hp; b.health.Text = hp.ToString(); b.health.color = life < .3f && h.Alive ? new Color(1, .45f, .40f) : White; b.most.rectTransform.anchoredPosition = new Vector2(Side + 15.9f * b.health.Text.Length + 5, -4); } if (mp != b.mp) { b.mp = mp; b.magic.Text = mp.ToString(); }
        // The leader has a white edge and stands a little higher, the others a faint one. Last Ember has its sign and does not colour the edge. Never a glow (owner, 27 December 2026).
        if (leads != b.leads) { b.leads = leads; b.line.color = leads ? White : A(White, .42f); b.line.line = leads ? 3 : 2; b.line.SetVerticesDirty(); } var p = b.at.anchoredPosition; float y = Mathf.Lerp(p.y, leads ? 12 : 0, 1 - Mathf.Exp(-14 * dt)); if (Mathf.Abs(y - p.y) > .05f) b.at.anchoredPosition = new Vector2(p.x, y);
        if (h.Alive != b.stands) { b.stands = h.Alive; b.fallen.enabled = !h.Alive; b.face.Grey(h.Alive ? 0 : 1); b.face.color = h.Alive ? Color.white : new Color(.42f, .42f, .44f); }
        // Only where signs are a finger is caught; beside them it reaches the stick below.
        Gather(h, b.signs, false); var all = b.signs.spots; float end = all.Count == 0 ? 0 : all[^1].at.xMax + 8; if (b.touch.raycastTarget != end > 0) b.touch.raycastTarget = end > 0; if (end > 0 && b.area.sizeDelta.x != end) b.area.sizeDelta = new Vector2(end, 50);
        Paint(b.skill, !h.Alive ? Phase.Down : h.Wait > 0 ? Phase.Wait : Phase.Ready, h.Wait / h.Kit.rest, h.Wait); Paint(b.great, !h.Alive ? Phase.Down : h.Ready && !h.Casting ? Phase.Ready : Phase.Mana, h.Power, 0);
    }

    /// <summary>Ready: full picture. Waiting: grey, a dark piece like on a clock, the seconds. Too little mana: it fills from below. An ultimate that is ready only says so on a small banner, without any glow (owner, 27 December 2026); around a skill that works by itself runs a light, only while it is ready.</summary>
    void Paint(Slot k, Phase now, float part, float seconds)
    {
        k.veil.Show(now == Phase.Wait ? 1 : now == Phase.Mana && !k.gauge ? 2 : 0, part); if (k.gauge) k.gauge.Fill = part; k.wait.Text = now == Phase.Wait ? Mathf.CeilToInt(seconds).ToString() : "";
        if (now == k.phase) return; k.phase = now; bool ready = now == Phase.Ready, down = now == Phase.Down; k.art.Grey(ready ? 0 : down ? 1 : .8f); k.art.color = ready ? Color.white : down ? new Color(.35f, .35f, .37f) : k.gauge ? new Color(.52f, .52f, .56f) : new Color(.85f, .85f, .87f);
        k.line.color = down ? new Color(.29f, .31f, .35f) : !ready ? new Color(.52f, .55f, .61f) : k.great && !(Tier == 3) ? k.own : White; if (k.trim) { k.trim.color = ready ? k.own : A(k.line.color, .5f); } k.line.SetVerticesDirty(); if (k.plate) k.plate.gameObject.SetActive(ready); if (k.run) k.run.enabled = ready;
    }

    // ---------------------------------------------------------------- signs of what is on a fighter

    /// <summary>The passive Last Ember has no mark of its own: it follows from the health.</summary>
    public const int EmberMark = 15; const float EmberShown = .5f;          // from this strength on its sign is seen
    readonly Fighter.State[] states = new Fighter.State[Fighter.MostStates]; readonly List<Badges.Tag> tags = new();
    static readonly int[] InBlock = { EmberMark, (int)Fighter.Mark.Flame, (int)Fighter.Mark.Light, (int)Fighter.Mark.Dome, (int)Fighter.Mark.Sanctuary, (int)Fighter.Mark.Invulnerable, (int)Fighter.Mark.Song, (int)Fighter.Mark.Blessing, (int)Fighter.Mark.Stun, (int)Fighter.Mark.Burn, (int)Fighter.Mark.Poison },
        OverHead = { (int)Fighter.Mark.Burn, (int)Fighter.Mark.Poison, (int)Fighter.Mark.Flame, (int)Fighter.Mark.Light, (int)Fighter.Mark.Dome, (int)Fighter.Mark.Sanctuary, (int)Fighter.Mark.Invulnerable, (int)Fighter.Mark.Song, (int)Fighter.Mark.Blessing };          // no stun there: the white bar with the star tells it. Less damage has no sign (owner)
    const int MostOverHead = 3;
    static Color Hex(int c) => new((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);
    static readonly (Color plate, Color line) Good = (Hex(0xB9801C), Hex(0xFFD36B)), Calm = (Hex(0x2F7FC4), Hex(0x7FD0FF)), Red_ = (Hex(0xB5342B), Hex(0xFF8D7C)), Violet = (Hex(0x7A3CC0), Hex(0xCF9BFF)), Hot = (Hex(0xC4541A), Hex(0xFFB35C)); static readonly Color Faint = Hex(0x5A3423);

    static (Rect sign, (Color plate, Color line) tone, bool bad) Look(int id) => id == EmberMark ? (Cell("inner"), Good, false) : (Fighter.Mark)id switch
    {
        Fighter.Mark.Stun => (Star, Red_, true), Fighter.Mark.Burn => (Cell("burn"), Hot, true), Fighter.Mark.Poison => (Cell("skull"), Violet, true),
        Fighter.Mark.Flame => (Cell("bless"), Good, false), Fighter.Mark.Song => (Cell("song"), Good, false), Fighter.Mark.Blessing => (Cell("light"), Good, false),
        Fighter.Mark.Light => (Cell("healer"), Calm, false), Fighter.Mark.Dome => (Cell("dome"), Calm, false), Fighter.Mark.Sanctuary => (Cell("aura"), Calm, false), _ => (Cell("wall"), Calm, false),
    };

    /// <summary>Reads what is on this fighter and shows it.</summary>
    void Gather(Fighter f, Badges on, bool head)
    {
        int n = Read(f); tags.Clear(); float ember = !head && f is Hero h && h.Alive ? h.Ember : 0;
        foreach (int id in head ? OverHead : InBlock)
        {
            int at = -1; for (int i = 0; i < n; i++) if ((int)states[i].what == id) { at = i; break; } if (id != EmberMark && at < 0) { on.longest[id] = 0; continue; } if (id == EmberMark && ember < EmberShown || head && tags.Count == MostOverHead) continue;
            var look = Look(id); var t = new Badges.Tag { id = id, sign = look.sign, plate = look.tone.plate, line = look.tone.line, bad = look.bad, pieces = -1, share = ember };
            if (id != EmberMark)
            {
                var s = states[at]; float full = s.full > 0 ? s.full : on.longest[id] = Mathf.Max(on.longest[id], s.left); t.share = full > 0 ? s.left / full : 1;
                if (id == (int)Fighter.Mark.Burn) { t.number = s.level; t.pieces = Mathf.Clamp(s.count, 0, 5); if (s.level == 0) t.plate = Faint; } else if (id == (int)Fighter.Mark.Flame) t.number = s.count;
            }
            tags.Add(t);
        }
        on.Show(tags);
    }

    // ---------------------------------------------------------------- press and hold

    /// <summary>The panel with an explanation: a sign, a name, a text. The page of the hero and the fight each have one.</summary>
    class Pane { public RectTransform at; public CanvasGroup fade; public Slab line, disc, sign; public Text name, clock; public Prose usual, thick; public Hud hud; public bool open; public Func<string> time;
        public const float Wide = 470, Side = 26;
        public Vector2 Say(string title, Rect part, Color tone, Passage t, string right = "") { name.text = title; name.color = line.color = disc.color = tone; clock.text = right; sign.part = part; sign.SetVerticesDirty(); usual.Say(t, hud.plain, false); thick.Say(t, hud.heavy, true); return new Vector2(Wide, 82 + t.high + 22); } }
    Pane NewPane(Transform on)
    {
        const float w = Pane.Wide, side = Pane.Side; var p = At(on, 0, 0, w, 200); var n = new Pane { at = p, hud = this, fade = p.gameObject.AddComponent<CanvasGroup>() }; n.fade.blocksRaycasts = false; n.fade.alpha = 0;
        Slab Fill_(Color c, float drop = 0) { var f = Whole(p, "Plate"); f.offsetMin = f.offsetMax = new Vector2(0, -drop); return Flat(f, c).Round(14); }
        Fill_(new Color(0, 0, .03f, .75f), 6).Soft(34); Fill_(new Color(.085f, .08f, .13f)); n.line = Fill_(White).Line(2.5f); n.disc = Flat(At(p, side - 3, 17, 54, 54), White).Cut(27); n.sign = Sign(At(p, side + 10, 30, 28, 28), "", new Color(.085f, .08f, .13f)); n.name = Word(At(p, side + 62, 20, w - side * 2 - 62, 48), "", 29, White, thick: true, dark: false); n.clock = Word(At(p, w - side - 120, 20, 120, 48), "", 24, Dim, TextAnchor.MiddleRight, dark: false);
        n.usual = At(p, side, 82, w - 2 * side, 10).gameObject.AddComponent<Prose>(); n.thick = At(p, side, 82, w - 2 * side, 10).gameObject.AddComponent<Prose>(); n.usual.raycastTarget = n.thick.raycastTarget = false; p.gameObject.SetActive(false); return n;
    }

    Pane told; string telling = "";
    /// <summary>A place on the glass, and a box of the fight, measured from the upper left corner of the fight.</summary>
    Vector2 OnFight(Vector2 screen) { RectTransformUtility.ScreenPointToLocalPointInRectangle(fight, screen, null, out var p); var r = fight.rect; return new Vector2(p.x - r.xMin, r.yMax - p.y); }
    Rect Spot_(RectTransform t) { var r = t.rect; Vector2 a = OnFight(t.TransformPoint(new Vector3(r.xMin, r.yMax))), b = OnFight(t.TransformPoint(new Vector3(r.xMax, r.yMin))); return Rect.MinMaxRect(a.x, a.y, b.x, b.y); }

    /// <summary>Opens the explanation beside the finger. right: a word in the upper right corner; time: the same, asked again all the time.</summary>
    void Tell(Rect word, Vector2 screen, string title, Rect sign, Color tone, string text, Kit kit, string right, Func<string> time)
    {
        told ??= NewPane(fight); const float w = Pane.Wide - 2 * Pane.Side; var t = Passage.Lay(text, kit, w, 22, Prose.Ruler(plain, heavy, glass.scaleFactor), flat: true); var size = told.Say(title, sign, tone, t, right); told.time = time;
        var at = Hint.Beside(Hint.Shrink(new Rect(0, 0, fight.rect.width, fight.rect.height)), size, OnFight(screen), word); told.at.sizeDelta = size; told.at.anchoredPosition = new Vector2(at.x, -at.y); told.at.gameObject.SetActive(true); told.open = true; telling = title;
    }
    void Hush() { if (told != null) told.open = false; telling = ""; }

    /// <summary>The finger stays on the signs of a block: the nearest one explains itself.</summary>
    void Told(Block b, Vector2? where)
    {
        if (where is not { } screen) { Hush(); return; } var all = b.signs.spots; if (all.Count == 0) return; var box = Spot_(b.signs.rectTransform); float x = OnFight(screen).x - box.x, k = box.width / b.signs.rectTransform.rect.width, least = 1e9f; var best = all[0];
        foreach (var s in all) { float d = Mathf.Max(s.at.xMin * k - x, x - s.at.xMax * k); if (d < least) { least = d; best = s; } }
        var look = Look(best.id); var kit = b.who.Kit; var (title, text) = Meaning(best.id, ref kit); int id = best.id; var who = b.who;
        Tell(new Rect(box.x + best.at.x * k, box.y, best.at.width * k, box.height), screen, title, look.sign, look.tone.line, text, kit, "", id == EmberMark ? null : () => { int n = Read(who); for (int i = 0; i < n; i++) if ((int)states[i].what == id && states[i].left > 0) return states[i].left.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " s"; return ""; });
    }

    /// <summary>The explanation of a barrier with a strength.</summary>
    static (string name, string text) Walled { get { if (Glossary.Of("barrier") is { } e) return (e.name, e.text); var kit = Kit.Of(Job.Warrior); return Meaning((int)Fighter.Mark.Dome, ref kit); } }

    /// <summary>What a sign means: the explanation of its word, or the text of the skill it comes from, for whatever only one skill gives. kit: whose numbers the text names.</summary>
    static (string title, string text) Meaning(int id, ref Kit kit)
    {
        if (id == EmberMark) return Of(kit.Own); string word;
        switch ((Fighter.Mark)id) { case Fighter.Mark.Flame: return Of(kit.First); case Fighter.Mark.Song: kit = Kit.Of(Job.Supporter); return Of(kit.Active); case Fighter.Mark.Blessing: kit = Kit.Of(Job.Supporter); return Of(kit.Ultimate); case Fighter.Mark.Stun: word = "stun"; break; case Fighter.Mark.Burn: word = "burn"; break; case Fighter.Mark.Poison: word = "poison"; break; case Fighter.Mark.Light: word = "regen"; break; case Fighter.Mark.Invulnerable: word = "safe"; break; default: word = "block"; break; }
        var e = Glossary.Of(word); return (e.name, e.text); static (string, string) Of(Skill s) => (s.name, s.text);
    }

    /// <summary>Every picture: the panel comes and goes softly, its time runs.</summary>
    void Telling(float dt)
    {
        if (told == null || !told.at.gameObject.activeSelf) return; if (told.open && told.time != null) { string t = told.time(); if (told.clock.text != t) told.clock.text = t; }
        float to = told.open ? 1 : 0; if (told.fade.alpha != to) told.fade.alpha = Mathf.MoveTowards(told.fade.alpha, to, dt * 9); if (!told.open && told.fade.alpha == 0) told.at.gameObject.SetActive(false);
    }

    /// <summary>Only for checks: the numbers of the signs in the block of this hero (Fighter.Mark, 15 = Last Ember), the name of what is explained now ("" = nothing), and whether its panel lies inside the glass.</summary>
    public static List<int> Shows(Hero h) { var all = new List<int>(); foreach (var b in one.blocks) if (b.who == h) foreach (var s in b.signs.spots) all.Add(s.id); return all; }
    /// <summary>Only for checks: the strength shown over the head and in the block, 0 to 1; -1: no bar.</summary>
    public static (float head, float block) Walls(Hero h)
    {
        float a = -1, c = -1; foreach (var b in one.bars) if (b.who == h && b.ward.fade.gameObject.activeSelf) a = b.ward.left.Fill; foreach (var b in one.blocks) if (b.who == h && b.ward.fade.gameObject.activeSelf) c = b.ward.left.Fill; return (a, c);
    }
    public static (string name, bool inside) Tells { get { if (one.telling == "" || one.told == null) return ("", true); var r = one.Spot_(one.told.at); var f = one.fight.rect; return (one.telling, r.xMin >= 0 && r.yMin >= 0 && r.xMax <= f.width && r.yMax <= f.height); } }
}
