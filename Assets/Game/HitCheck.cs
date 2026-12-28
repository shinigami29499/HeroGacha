#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): counts for every kind of blow how many landed and how many signs were made for them, over the whole run, and shows some of them one by one with pictures hit0 to hit5, and one large one alone in a picture that stands still, film0 to film3.</summary>
public static class HitCheck
{
    class Kind { public int landed, shown; public float far, wide, life, part; public bool fits = true; }
    static readonly SortedDictionary<string, Kind> kinds = new();
    static int waiting, strange; static Hits.Mark newest, found; static Fighter wanted; static string wish; static int struck;          // wanted, wish: whose blow of which name the check waits for; the first sign of it is found, however many others strike in the same picture
    static readonly HumanBodyBones[] Bones = { HumanBodyBones.Hips, HumanBodyBones.Chest, HumanBodyBones.Head, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm };

    public static void Begin() { kinds.Clear(); waiting = strange = 0; Hits.Gone = 0; Fighter.Landed = Landed; Hits.Made = Made; }

    static string Name(Fighter by, Fighter who, in Fighter.Strike s)
    {
        if (s.kind is Texts.Kind.Burn or Texts.Kind.Poison) return "burn or poison, the last of it"; if (by == who) return "lightning on a hero"; if (by is Foe { Giant: true }) return "enemy, giant"; string side = by is Hero ? "hero" : "enemy";
        string name = s.Last ? "chain, last blow" : s.name switch { null or "" => by is Hero h ? "shot of " + h.job : "star", "dragon" => "slam", "giant fist" => s.mild ? "giant fist, bystander" : "giant fist, main one", "star sent back" => "star sent back", "hit7" when s.weight > 0 => "flying knee", _ => by is Ranked { ByHand: true } ? "weak blow by hand" : "chain, " + s.name };
        return side + ", " + name;
    }
    static Kind Of(Fighter by, Fighter who, in Fighter.Strike s) { string name = Name(by, who, s); if (!kinds.TryGetValue(name, out var k)) kinds[name] = k = new Kind(); return k; }

    static void Landed(Fighter who, Fighter by, Fighter.Strike s) { Of(by, who, s).landed++; if (s.critical) { if (!kinds.TryGetValue("(of all: critical)", out var c)) kinds["(of all: critical)"] = c = new Kind(); c.landed++; } waiting++; }
    static void Made(Fighter who, Fighter by, Fighter.Strike s, Hits.Mark m)
    {
        void Fit(Kind x) { x.part = Mathf.Max(x.part, Hits.Part(m)); x.fits &= Fits(m); }
        newest = m; if (by == wanted && wanted) { struck++; if (found == null && (wish == null || (wish == "last" ? s.Last : s.name == wish))) found = m; } if (waiting == 0) { strange++; return; } waiting = 0;
        var k = Of(by, who, s); k.shown++; if (s.critical && kinds.TryGetValue("(of all: critical)", out var c)) { c.shown++; c.wide = Mathf.Max(c.wide, m.wide); c.life = Mathf.Max(c.life, m.life); c.far = Mathf.Max(c.far, Far(who, m.at)); Fit(c); }
        k.wide = Mathf.Max(k.wide, m.wide); k.life = Mathf.Max(k.life, m.life); k.far = Mathf.Max(k.far, Far(who, m.at)); Fit(k);
    }
    /// <summary>Metres from the nearest part of the body; for a giant as if it had the usual size.</summary>
    static float Far(Fighter who, Vector3 at) { var body = who.GetComponent<Animator>(); float far = 99; foreach (var b in Bones) { var t = body.GetBoneTransform(b); if (t) far = Mathf.Min(far, (t.position - at).magnitude); } return far / Mathf.Max(1, who.transform.lossyScale.y); }
    /// <summary>The size against the body: a usual blow about a third, a strong or heavy one at most two thirds, only great ones more.</summary>
    static bool Fits(Hits.Mark m) => Hits.Part(m) <= (m.size switch { Hits.Size.Flinch or Hits.Size.Stop => .42f, Hits.Size.Great => 9, _ => .67f }) || m.form == Hits.Form.Giant;
    static float LeftOut;          // share of the last sign's square that moves without the sign
    /// <summary>What a sign really covers in the picture against the height of the body there: the larger side of the box around everything that changed, without the outermost 2 % (sparks). Only the square the sign is drawn on is looked at, and nothing that moves without any sign (moves, from Restless): what goes to and fro from one picture to the next is alike in every second one and would count as the sign. off, on: the same moment three times without the sign and twice with it, in turns; only what is alike in all without it and differs in both with it is the sign, everything else may move.</summary>
    static float Covered(byte[][] off, byte[][] on, int w, int h, Fighter who, Hits.Mark sign, bool[] moves)
    {
        int n = 0; int Far(byte[] a, byte[] b, int i) => Mathf.Abs(b[i] - a[i]) + Mathf.Abs(b[i + 1] - a[i + 1]) + Mathf.Abs(b[i + 2] - a[i + 2]); if (off[0].Length < w * h * 3) return 0; var across = new int[w]; var up = new int[h];
        var cam = Camera.main; var foot = cam.WorldToScreenPoint(who.transform.position); var top = cam.WorldToScreenPoint(who.transform.position + Vector3.up * 1.45f * who.transform.lossyScale.y); float tall = Mathf.Max(1, (top - foot).magnitude); int x0 = Mathf.Clamp((int)(foot.x - 1.6f * tall), 0, w) & ~1, x1 = Mathf.Clamp((int)(foot.x + 1.6f * tall), 0, w), y0 = Mathf.Clamp((int)(foot.y - tall), 0, h) & ~1, y1 = Mathf.Clamp((int)(foot.y + 2.2f * tall), 0, h);
        var low = new Vector2(w, h); var high = Vector2.zero; for (int k = 0; k < 4; k++) { Vector2 c = cam.WorldToScreenPoint(Hitmarks.Corner(sign, k)); low = Vector2.Min(low, c); high = Vector2.Max(high, c); }
        x0 = Mathf.Max(x0, (int)low.x & ~1); x1 = Mathf.Min(x1, Mathf.CeilToInt(high.x)); y0 = Mathf.Max(y0, (int)low.y & ~1); y1 = Mathf.Min(y1, Mathf.CeilToInt(high.y));
        int looked = 0, left = 0; for (int y = y0; y < y1; y += 2) for (int x = x0; x < x1; x += 2) { looked++; if (moves[y * w + x]) left++; } LeftOut = left / Mathf.Max(1f, looked);
        for (int y = y0; y < y1; y += 2) for (int x = x0; x < x1; x += 2) { int i = (y * w + x) * 3; if (!moves[y * w + x] && Far(off[0], on[0], i) > 60 && Far(off[1], on[1], i) > 60 && Far(off[0], off[1], i) < 24 && Far(off[1], off[2], i) < 24) { across[x]++; up[y]++; n++; } }
        int Side(int[] many) { int sum = 0, from = -1, to = 0; for (int i = 0; i < many.Length; i++) { sum += many[i]; if (from < 0 && sum > n * .02f) from = i; if (sum <= n * .98f) to = i; } return to - from; }
        if (n < 20) return 0; return Mathf.Max(Side(across), Side(up)) / tall;
    }
    /// <summary>What moves in a picture that should stand still (water, snow, a moving card, a blinking button): every point that changes in some pictures after was, and those beside it. Call it while the game is paused.</summary>
    public static IEnumerator Restless(byte[] was, Func<Texture2D, float> mean, Texture2D photo, bool[] moves)
    {
        int w = photo.width, h = photo.height; var end = new WaitForEndOfFrame(); Array.Clear(moves, 0, moves.Length);
        for (int n = 0; n < 24; n++)
        {
            yield return null; yield return end; if (n % 3 != 2) continue; mean(photo); var now = photo.GetRawTextureData<byte>();
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int i = (y * w + x) * 3; if (Mathf.Abs(now[i] - was[i]) + Mathf.Abs(now[i + 1] - was[i + 1]) + Mathf.Abs(now[i + 2] - was[i + 2]) > 24) for (int b = Mathf.Max(0, y - 3); b <= Mathf.Min(h - 1, y + 3); b++) for (int a = Mathf.Max(0, x - 3); a <= Mathf.Min(w - 1, x + 3); a++) moves[b * w + a] = true; }
        }
    }
    static byte[] Png(byte[] raw, Texture2D like) { var t = new Texture2D(like.width, like.height, TextureFormat.RGB24, false); t.LoadRawTextureData(raw); var png = t.EncodeToPNG(); UnityEngine.Object.Destroy(t); return png; }
    static string Say(bool ok) => ok ? "ok" : "WRONG";

    /// <summary>The counts of everything since Begin.</summary>
    public static void Tell(StringWriter log)
    {
        int landed = 0, shown = 0; foreach (var (name, k) in kinds)
        {
            if (name[0] != '(') { landed += k.landed; shown += k.shown; }
            log.WriteLine($"hits, {name}: landed {k.landed}, shown {k.shown} {Say(k.landed == k.shown)}, up to {k.wide:0.00} m wide for {k.life:0.00} s, at most {k.far:0.00} m from the body {Say(k.far < .55f)}, covers up to {k.part * 100:0} % of the body {Say(k.fits)}");
        }
        log.WriteLine($"hits in all: landed {landed}, shown {shown} {Say(landed == shown && landed > 0)}, gave way early {Hits.Gone}, signs without a blow {strange} {Say(strange == 0)}"); Fighter.Landed = null; Hits.Made = null;
    }

    /// <summary>Six kinds one by one, each with a picture and the change of brightness, then far too many at once. About 15 s.</summary>
    public static IEnumerator Run(StringWriter log, string folder, Func<Texture2D, float> mean, Func<int> draws, Func<Fighter, bool> seen)
    {
        bool plain = Hero.Plain, auto = Hero.Auto; int sky = Weather.Kind; Hero.Plain = true; Hero.Auto = false; Weather.Set(0); var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        float last = -1, worst = 0; string worstAt = "-", part = ""; int before = draws(), most = 0, shots = 0; log.WriteLine($"hits: drawing {(Hitmarks.Ready ? "ok" : "WRONG, Hit.shader is missing")}");
        string where = "", was = ""; var cam = Camera.main; Vector3 eye = default; float lens = 0; int drawn = 0; Texture2D before_ = null;          // what else changed when the brightness jumped
        string State() { var p = cam.transform.position; string s = $"camera moved {(p - eye).magnitude:0.00} m, lens {lens:0.0} to {cam.fieldOfView:0.0}, draws {drawn} to {draws()}, signs {Hits.Live}, round {Arena.Round}, enemies {Foe.Left}, leader {(Hero.One ? Hero.One.name : "-")}, page \"{Hud.Page}\", shade {Shader.GetGlobalFloat("_Dim"):0.00}, lamp {Shader.GetGlobalVector("_Flare").z:0.00}, impact {Shader.GetGlobalFloat("_Impact"):0}"; eye = p; lens = cam.fieldOfView; drawn = draws(); return s; }
        IEnumerator Step(string picture = null)
        {
            yield return null; most = Mathf.Max(most, draws()); if (!before_) before_ = new Texture2D(photo.width, photo.height, TextureFormat.RGB24, false); if (last > 0) before_.LoadRawTextureData(photo.GetRawTextureData<byte>()); yield return end; float now = mean(photo), jump = last > 0 ? Mathf.Abs(now / last - 1) : 0; string state = State(); if (jump > worst) { worst = jump; worstAt = part; where = state; was = $"{last:0.0} to {now:0.0}"; if (jump > .08f) { File.WriteAllBytes(folder + "/hitjump0.png", before_.EncodeToPNG()); File.WriteAllBytes(folder + "/hitjump1.png", photo.EncodeToPNG()); } } last = now; if (picture != null) { shots++; File.WriteAllBytes($"{folder}/{picture}.png", photo.EncodeToPNG()); }
        }
        string[] names = { "usual blow", "last of the chain", "critical", "giant fist", "enemy's blow", "stopped blow" };
        for (int kind = 0; kind < names.Length; kind++)
        {
            string said = "WRONG, not shown"; bool tried = false; part = names[kind];
            for (int n = 0; n < 5 && said[0] == 'W'; n++)
            {
                Hero hero = null; Foe foe = null;
                for (int i = 0; i < 400 && (!hero || !foe); i++)
                {
                    hero = null; foe = null; foreach (var h in Hero.Team) if (h.Alive && h.job == Job.Warrior && !h.Safe && !h.Casting && !h.Guarding && !h.Stunned && !h.Carried && seen(h)) hero = h;
                    foreach (var f in Fighter.All) if (f is Foe { Alive: true, Safe: false, Giant: false, Carried: false } x && seen(x)) foe = x; if (!hero || !foe) yield return Step();
                }
                if (!hero || !foe) break; tried = true; foe.Leave(1); wish = kind == 1 ? "last" : kind == 3 ? "giant fist" : null; wanted = hero; found = null; struck = 0; Hits.Mark sign = null; var at = foe.transform.position; float side = at.x > Fighter.Edge - 2 ? 1 : at.x < 2 - Fighter.Edge ? -1 : hero.transform.position.x > at.x ? 1 : -1; hero.Put(at + new Vector3(side * .95f, 0, 0));
                if (kind is 0 or 1 or 3) { hero.Show(kind == 0 ? 0 : kind == 1 ? 4 : 6); for (int i = 0; i < 110 && sign == null && hero.Alive; i++) { yield return Step(); if (found != null) sign = found; } }
                else if (kind == 2) { foe.Take(hero, new Fighter.Strike { damage = 12, push = 2, freeze = .1f, critical = true }, at + Vector3.up * .8f); sign = found; }
                else if (kind == 4) { hero.Take(foe, new Fighter.Strike { damage = 4, push = 2, freeze = .08f }, hero.transform.position + Vector3.up * .8f); sign = newest; }
                else { Fx.Block(foe.Middle + new Vector3(side * .3f, 0, 0), new Vector3(-side, 0, 0), false); foreach (var m in Hits.All) if (m.on && m.size == Hits.Size.Block && m.age == 0) sign = m; }
                wanted = null; if (sign == null) { said = $"WRONG, not shown: {(hero.Alive ? struck : -1)} other blows of hers landed meanwhile, enemy {(foe && foe.Alive ? (foe.transform.position - hero.transform.position).magnitude.ToString("0.0") + " m away" : "fell")}"; continue; } float own = sign.own; string look = $"{sign.size}, {sign.look}, {Hits.Part(sign) * 100:0} % of the body, {sign.life:0.00} s"; bool right = Fits(sign) && sign.look == (kind >= 4 ? Hits.Look.Cold : Hits.Look.Fire);
                while (sign.on && sign.own == own && sign.age < sign.life * .28f) yield return Step(); bool there = sign.on && sign.own == own; yield return Step("hit" + kind); said = $"{look} {Say(there && right)}"; for (int i = 0; i < 30; i++) yield return Step();
            }
            log.WriteLine($"hits, {names[kind]}: {(tried ? said : "not tried, nobody was free for it")}");
        }
        log.WriteLine($"hits: greatest change of brightness between two pictures {worst * 100:0.0} % ({worstAt}; {was}; {where}) {Say(worst <= .08f)}, pictures {shots} of 6 {Say(shots == 6)}, draws {before} before, at most {most}");
        // The signs alone: everything else stands still, so every change of brightness comes from them.
        {
            Fighter on = null, other = null; bool stands = false;
            for (int tries = 0; tries < 20 && !stands; tries++)
            {
                on = other = null; foreach (var f in Fighter.All) if (f.Alive && seen(f)) { if (f is Foe { Giant: false, Carried: false } && !f.Lying) on = f; else if (f is Hero) other = f; }
                if (!on || !other) { for (int i = 0; i < 15; i++) { foreach (var f in Fighter.All) f.Leave(1); yield return null; } continue; }
                // He stands by himself: fire on somebody near him moves also in a picture that stands still, and would hide his signs.
                if (on is Ranked free)
                {
                    var mid = Hero.One ? Hero.One.transform.position : Vector3.zero; Vector3 best = on.transform.position; float room = -1; for (float x = -3; x <= 3; x += .5f) for (float z = -.5f; z <= 2; z += .5f) { var p = new Vector3(Mathf.Clamp(mid.x + x, 1 - Fighter.Edge, Fighter.Edge - 1), 0, z); var there = Camera.main.WorldToViewportPoint(p); if (there.x is < .2f or > .8f || there.y is < .35f or > .75f) continue; float near = 99; foreach (var f in Fighter.All) if (f != on) near = Mathf.Min(near, (f.transform.position - p).magnitude); if (near > room) { room = near; best = p; } }
                    on.Leave(1); on.Fresh().Stagger(Vector3.zero, 1); free.Put(best); for (int i = 0; i < 30; i++) { foreach (var f in Fighter.All) f.Leave(1); on.Ignite(on, 0, 0); yield return null; }          // nor fire on himself: flames move in the standing picture, their place is left out and a small sign on the body with it
                }
                stands = on && on.Alive && seen(on) && other && other.Alive;          // the camera may have gone on, or he fell to a blow that was on its way
            }
            if (!stands) log.WriteLine("hits alone: WRONG, nobody stood free in the picture, not judged");
            else
            {
                int gone = Hits.Gone, odd = strange; Hits.Clear(); Hits.Hand = 0; Fx.Paused = true; for (int i = 0; i < 4; i++) yield return null; yield return end; float still = mean(photo); yield return null; yield return end; float idle = Mathf.Abs(mean(photo) / still - 1); var red = Color.red; var blue = new Color(.1f, .8f, .9f); var gold = new Color(1, .8f, .4f);
                var moves = new bool[photo.width * photo.height]; Hitmarks.Hidden = true; yield return null; yield return end; mean(photo); yield return Restless(photo.GetRawTextureData<byte>().ToArray(), mean, photo, moves); Hitmarks.Hidden = false; int moving = 0; foreach (bool m in moves) if (m) moving++; log.WriteLine($"hits alone: {moving * 100f / moves.Length:0.0} % of the picture moves without any sign and is left out");
                var cases = new (string name, Fighter.Strike s, Fighter.Impact what, Color tone, int many)[] { ("usual", default, Fighter.Impact.Flinch, red, 1), ("strong", new() { critical = true }, Fighter.Impact.Mini, red, 1), ("great", new() { weight = 3 }, Fighter.Impact.Heavy, red, 1), ("cold", new() { heavy = true }, Fighter.Impact.Heavy, blue, 1), ("holy", new() { critical = true, kind = Texts.Kind.Holy }, Fighter.Impact.Mini, gold, 1), ("usual on everybody", default, Fighter.Impact.Flinch, red, 99), ("great on everybody", new() { weight = 3 }, Fighter.Impact.Heavy, red, 99) };
                foreach (var c in cases)
                {
                    Hits.Clear(); int n = 0; foreach (var f in Fighter.All) if (n < c.many && f.Alive && seen(f) && (c.many > 1 || f == on)) { n++; Hits.Land(f, f == on ? other : on, c.s, c.what, f.Middle, f.transform.position.x > other.transform.position.x ? Vector3.right : Vector3.left, c.tone); }
                    var mine = Hits.Newest; float mark = mine.own; bool Mine() => mine.on && mine.own == mark; void Alone() { foreach (var m in Hits.All) if (m != mine || !Mine()) m.on = false; }          // the fight goes on: a blow of somebody else would be measured with this sign, also one that takes its place in the list when it is over
                    Hits.Hand = 1 / 60f; float prior = still, step = 0, all = 0, covers = 0, widest = 0, masked = 0; int film = 0; for (int i = 0; i < 60 && Hits.Live > 0; i++) { yield return null; yield return end; float now = mean(photo); step = Mathf.Max(step, Mathf.Abs(now / prior - 1)); all = Mathf.Max(all, Mathf.Abs(now / still - 1)); prior = now; if (c.name == "great" && film < 4 && i == new[] { 3, 9, 17, 25 }[film]) File.WriteAllBytes($"{folder}/film{film++}.png", photo.EncodeToPNG());
                        // The sign stands still for five pictures: without it, with it, without it, with it, without it.
                        if (c.many == 1 && i % 6 == 2 && Mine()) { var five = new byte[5][]; float hand = Hits.Hand; Hits.Hand = 0; for (int k = 0; k < 5; k++) { Hitmarks.Hidden = k % 2 == 0; Alone(); yield return null; yield return end; mean(photo); five[k] = photo.GetRawTextureData<byte>().ToArray(); } Hitmarks.Hidden = false; Hits.Hand = hand; float one = Covered(new[] { five[0], five[2], five[4] }, new[] { five[1], five[3] }, photo.width, photo.height, on, mine, moves); covers = Mathf.Max(covers, one); masked = Mathf.Max(masked, LeftOut); if (one > widest) { widest = one; File.WriteAllBytes($"{folder}/cover-{c.name}-off.png", Png(five[0], photo)); File.WriteAllBytes($"{folder}/cover-{c.name}-on.png", Png(five[1], photo)); } }
                        if (c.many == 1 && !Mine()) break;
                    }
                    float limit = c.name == "great" ? float.MaxValue : c.name == "usual" ? .6f : .85f; bool hid = masked > .25f && covers < limit;          // too much moves by itself: a sign that reads small may only be hidden, one that reads too large is too large
                    log.WriteLine($"hits alone, {c.name}, {n} at once: at most {step * 100:0.00} % from one picture to the next, {all * 100:0.00} % in all, without them {idle * 100:0.00} % {Say(step <= .08f && idle < .005f)}{(c.many == 1 ? $", covers {covers * 100:0} % of the body in the picture {(hid ? $"not judged, {masked * 100:0} % of the sign's square moves by itself" : Say(covers > .1f && covers < limit))}" : "")}"); Hits.Hand = 0;
                }
                Hits.Hand = -1; Fx.Paused = false; Hits.Clear(); Hits.Gone = gone; strange = odd; for (int i = 0; i < 3; i++) yield return null;
            }
        }
        // Far too many at once: the great one must stay, the small ones give way.
        Fighter a = null, b = null; foreach (var f in Fighter.All) if (f.Alive) { if (f is Hero) a = f; else b = f; }
        if (a && b)
        {
            int gone = Hits.Gone, odd = strange; Hits.Land(b, a, new Fighter.Strike { weight = 3 }, Fighter.Impact.Heavy, b.Middle, Vector3.right, Color.red); var great = newest; float mark = great.own; for (int i = 0; i < 80; i++) Hits.Land(b, a, default, Fighter.Impact.Flinch, b.Middle, Vector3.right, Color.red);
            log.WriteLine($"hits, 81 in one picture: {Hits.Live} live {Say(Hits.Live == Hits.Most)}, {Hits.Gone - gone} gave way, the great one stays {Say(great.on && great.own == mark)}"); Hits.Clear(); Hits.Gone = gone; strange = odd; yield return Step();
        }
        UnityEngine.Object.Destroy(photo); UnityEngine.Object.Destroy(before_); wanted = null; yield return Stacks(log); Hero.Plain = plain; Hero.Auto = auto; Weather.Set(sky);
    }

    /// <summary>The fire on Lin's hands and feet belongs to her stacks: nothing without them, clear flames from the first one on, the old full size (.6 and more) with four, more with the most, and out again within half a second. A foot that kicks burns like a fist, so only feet that do not strike are looked at.</summary>
    static IEnumerator Stacks(StringWriter log)
    {
        Hero lin = null; foreach (var h in Hero.Team) if (h.job == Job.Warrior && h.Alive) { lin = h; break; } if (!lin) { log.WriteLine("fire of the stacks: WRONG, nobody to look at"); yield break; }
        Hero.Held = lin;          // she stands still and nobody touches her; then the fists of the leader burn up to .88, those of the others up to .70
        float most = 0, feet = 0; int steps = 0;
        IEnumerator Hold(int stacks, float settle, float seconds)
        {
            for (float t = 0; t < settle; t += Time.deltaTime) { lin.Stack(stacks); lin.Leave(1); yield return null; }
            most = feet = 0; int from = lin.Burning.steps; float all_ = 0; for (float t = 0; t < seconds && all_ < 15; all_ += Time.deltaTime) { lin.Stack(stacks); lin.Leave(1); yield return null; if (lin.Casting || Foe.Left == 0) continue; t += Time.deltaTime; var b = lin.Burning; most = Mathf.Max(most, b.fists); feet = Mathf.Max(feet, lin.Treading); } steps = lin.Burning.steps - from;
        }
        string all = ""; float last = -1; bool grows = true, none = false, clear = true; foreach (int n in new[] { 0, 1, 4, 6, Hero.Most })
        {
            yield return Hold(n, .7f, 1.6f); all += $" {n}: fists {most:0.00}, feet {feet:0.00}, steps {steps};"; if (n == 0) none = most < .1f && feet < .01f && steps == 0; float part = lin == Hero.One ? 1 : .8f; if (n > 0) clear &= most > .3f * part && feet > .3f * part; if (n >= 4) clear &= most > .6f * part && feet > .55f * part; grows &= most > last - .05f; last = most;
        }
        float gone = 0; do { lin.Stack(0); lin.Leave(1); yield return null; gone += Time.deltaTime; } while (gone < 2 && (lin.Burning.fists > .02f || lin.Burning.feet > .02f));
        Hero.Held = null; log.WriteLine($"fire of the stacks:{all} none without stacks {Say(none)}, grows {Say(grows && last > (lin == Hero.One ? .8f : .6f))}, clear from the first on, full from four on {Say(clear)}, out after {gone:0.00} s {Say(gone < .6f)}");
    }
}
#endif
