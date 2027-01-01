using UnityEngine;

/// <summary>The rules of the healer (Tansy; the code keeps the name of Celeste, who had them first) as numbers and choices, one object for each of her in the fight. It moves nobody and deals no damage: Hero asks it and acts (HolyHero.cs). Her weak blow by hand is Ranked.Weak, Gentle Flame is Kit.mend.
/// Source: Design/celeste/CELESTE.md. Numbers without a word of the owner are ours and wait for a test in play. Every heal of hers (Remedy, Third, Grace, BlessMend, Kit.mend) is multiplied with the healing of her class (Stats); the revival and the barrier are no heals.</summary>
public class Celeste
{
    /// <summary>Third Remedy of Tansy (owner, 1 January 2027: "focus on life per sec regeneration and damage reduction buff"): with every third attack one ally wins back this part of their full health each second, for so many seconds. Another one on the same ally only starts the time anew. The numbers are ours.</summary>
    public const float Rejuv = 5, RejuvTime = 6; public const int RejuvMost = 5;
    /// <summary>Rejuvenation (owner, 1 January 2027: "Rejuvenation is stackable buff which give 5 heal per sec on every stack. Have their own cd per stack"): each stack heals Rejuv health a second and runs out after RejuvTime seconds on its own, so new stacks never renew old ones; at most RejuvMost on one hero (a new one then replaces the oldest). Herb Screen leaves ScreenRejuv stacks on every hero, the ultimate BrewRejuv.</summary>
    /// <summary>Spare Tonic, the passive of Tansy as a supporter (owner, 1 January 2027: "Passive is every 3 attack put a random stack on allies. Attack, attack speed, defense. With it own cd"): with every third attack all allies get one stack of a kind chosen by chance (attack, attack speed or defense). Each stack has its own time, TonicTime seconds, that later stacks never renew; at most TonicMost of each kind at once.</summary>
    public const int TonicEvery = 3, TonicMost = 5; public const float TonicTime = 6;
    public const int ScreenRejuv = 1, BrewRejuv = 3; public const float BrewTime = 8;
    /// <summary>Herb Screen of Tansy, the damage reduction buff of the same order: all heroes get so many stacks of defense for so many seconds. It throws nobody back. When she uses it by herself is the rule of Sanctuary (Shelter), and so is the waiting time. The numbers are ours.</summary>
    public const int ScreenStacks = 3; public const float ScreenTime = 5;

    // Third Light and Sanctuary are the skills of a healer whose kit says Second.Sanctuary. Nobody has it now; they wait for Celestia, who comes back as a hero of her own (owner, 1 January 2027).
    /// <summary>Third Light: health for one ally with every third attack, part of the ally's full health.</summary>
    public const float Third = .08f; public const int ThirdAllies = 2, SanctuaryAllies = 2;
    /// <summary>Return to Light, improved (owner, 1 January 2027: "Ulti buff or revive whole team"): everybody who stands gets this part of the full health at once, all fallen allies come back, and all of them get the barrier and the white light.</summary>
    public const float TeamMend = .25f;
    /// <summary>The same attack covers whom it heals: a barrier of this part of their full health, seconds.</summary>
    public const float ThirdShell = .06f, ThirdShellTime = 4;
    /// <summary>Whatever of hers defends by itself knocks the enemies around away (owner, 27 December 2026): metres a second at the start, about 1.7 m on the floor.</summary>
    public const float Away = 12;
    /// <summary>Return to Light: seconds she calls before the light comes, one second longer than the other ultimates that are called (owner, 27 December 2026).</summary>
    public const float Calling = 1.55f;
    /// <summary>Sanctuary: waiting time, how long it protects (owner), how far enemies are thrown from when it rises, how wide the ring on the floor is (metres), how fast, how long they are stunned (owner: every stun 1.5 s).
    /// The size of Lin's dome (owner, 28 December 2026: "put it same size with lin dom"): the ring as hers, the reach as the blast of her dome. An enemy who strikes stands about 1.1 m away, so a push only as wide as the ring would reach nobody.</summary>
    public const float SanctuaryRest = 10, SanctuaryTime = 5, SanctuaryWide = Sizes.Small, SanctuaryTouch = .87f, SanctuaryPush = Away, SanctuaryStun = Defence.Held;
    /// <summary>Whom the petals cover: stacks of defense. Blows land, but push nobody back and throw nobody down (owner, 27 December 2026: "50% less"). Burn and bleed are not blows and keep their full strength.</summary>
    public const int SanctuaryStacks = 5;
    /// <summary>When she uses it by herself (owner): an ally below this share of the health; ready but unused for so many seconds; at once when an enemy is at her by hand. Reach: so far away the ally may stand whom it protects besides her (metres). Near: an enemy so close is a danger (metres).</summary>
    public const float SanctuaryHurt = .8f, SanctuaryIdle = 2, SanctuaryReach = 8, SanctuaryNear = Sizes.Medium;
    /// <summary>Why Sanctuary was used. Asked: the player touched it.</summary>
    public enum Why { None, Hurt, Idle, Struck, Asked }
    /// <summary>Unbroken Vow: the lines (owner), waiting time of each, seconds she cannot be hurt, how far and how long enemies are knocked out. The waiting time is the owner's: 15 s for each line by itself.</summary>
    public const float VowRest = 15, VowSafe = 1.0f, VowWide = Sizes.Small, VowPush = Away, VowStun = Defence.Held; public static readonly float[] Lines = { .66f, .33f };
    /// <summary>After it (owner, 28 December 2026: "on trigger, trigger 3 more push after celestia teleport to safe range"). FleeAfter: seconds until she is gone, so that the first push is seen; Flee: metres from every enemy that are enough, FleeLeast, FleeMost: so far she goes at least and at most.
    /// Pulses: how many pushes come at the new place. Each comes as soon as an enemy who can be pushed is within PulseWide, but not sooner than PulseSoon seconds after the one before (or after she is there), and at the latest after PulseLate: on a fixed beat nearly all of them met nobody, for whoever the first push threw down lies and is not moved.
    /// PulseWide: how far they reach (the same as the first push: the tooltip names one distance for both), PulsePush: how far they push, metres. They stun nobody and throw nobody down.</summary>
    public const float FleeAfter = .25f, Flee = 3, FleeLeast = 2, FleeMost = 6, PulseSoon = .45f, PulseLate = 1.2f, PulseWide = VowWide, PulsePush = 1.4f; public const int Pulses = 3;
    /// <summary>Return to Light (owner, 27 December 2026). Health of the one who comes back. One who stands is healed by MendLeast of the full health at MendFrom of it or more, by more the less there is left, by MendMost at nothing.
    /// Then, for both: the barrier of light (part of the full health it takes, and its seconds; the seconds are ours), and the white light: seconds, part of the full health won each second, seconds from one bit of it to the next.</summary>
    public const float Back = .5f, MendLeast = .30f, MendMost = .60f, MendFrom = .5f, LightBarrier = .5f, LightBarrierTime = 5, BlessTime = 5, BlessMend = .05f, Beat = .5f;
    /// <summary>Weaken, laid on an enemy by every attack of hers that lands: stacks of less attack (owner: 15 %), seconds (ours).</summary>
    public const int WeakenStacks = 2; public const float WeakenTime = 3;

    // ---------------------------------------------------------------- how she walks

    /// <summary>Metres: so much more room she wants to every enemy, and so far she likes to stand behind the own warriors.</summary>
    public const float Early = 2, Behind = 3;
    /// <summary>Part of the full health Return to Light gives to one who stands. share: the health there is, of the full one.</summary>
    public static float Grace(float share) => Mathf.Lerp(MendMost, MendLeast, Mathf.Clamp01(share / MendFrom));

    int attacks; readonly float[] ready = { float.NegativeInfinity, float.NegativeInfinity };

    /// <summary>The next attack is a third one.</summary>
    public bool Due => attacks == 2;
    /// <summary>To be asked once for every attack: true for each third one.</summary>
    public bool Attack() { attacks++; if (attacks < 3) return false; attacks = 0; return true; }

    /// <summary>Unbroken Vow: what is left of her health after a blow. health: before it; left: after it, may be below zero; now: seconds of play. line: 0 nothing held, 1 at 66 %, 2 at 33 %.
    /// One blow through both lines stops at the upper one. A line that still waits lets the blow through to the next. Standing exactly on a line she has already used it.</summary>
    public float Hold(float health, float left, float full, float now, out int line)
    {
        for (int i = 0; i < Lines.Length; i++) { float at = Lines[i] * full; if (health <= at + .001f || left >= at || now < ready[i]) continue; ready[i] = now + VowRest; line = i + 1; return at; }
        line = 0; return left;
    }
    /// <summary>Seconds until a line (1 or 2) holds again, for the screen.</summary>
    public float Wait(int line, float now) => Mathf.Max(0, ready[line - 1] - now);

    /// <summary>Whom Third Light heals: the ally with the least health for its size; herself only if nobody else is hurt or left.</summary>
    public static Hero Weakest(Hero self, Hero not = null, Hero plus = null)
    {
        Hero best = null; float least = 1; foreach (var h in Hero.Team) if (h && h != self && h != not && h != plus && h.Alive && h.Health / h.maxHealth < least) { least = h.Health / h.maxHealth; best = h; }
        return best ? best : not || plus ? null : self;
    }

    /// <summary>Who shares Sanctuary with her: the ally in most danger. Lost health counts, and so does every enemy close by. hurt: only somebody below SanctuaryHurt whom an enemy threatens. Null if nobody else stands in reach.</summary>
    public static Hero Endangered(Hero self, bool hurt = false, Hero not = null)
    {
        Hero best = null; float most = -9; foreach (var h in Hero.Team) if (h && h != self && h != not && h.Alive && Way(self, h).sqrMagnitude < SanctuaryReach * SanctuaryReach && (!hurt || h.Health < h.maxHealth * SanctuaryHurt && !h.Guarding && !h.Sheltered && Threatened(h))) { float v = 1.6f * (1 - h.Health / h.maxHealth) + .35f * Near(h, SanctuaryNear) - (h.Guarding || h.Sheltered ? 1 : 0); if (v > most) { most = v; best = h; } }
        return best;
    }

    /// <summary>For whom Return to Light is cast: whoever has been down longest, else the weakest of the others. Never herself. Somebody who is already on the way back does not count. Null if nobody is left.</summary>
    public static Hero Called(Hero self)
    {
        Hero best = null; foreach (var h in Hero.Team) if (h && h != self && !h.Alive && h.Standing_ == h && !Holy.Returning(h) && (!best || h.Down > best.Down)) best = h;
        if (best) return best; best = Weakest(self); if (best != self && best.Health <= best.maxHealth * MendFrom) return best;
        foreach (var h in Hero.Team) if (h && !h.Alive && h.Standing_ != h && !Holy.Returning(h)) return h;          // one of the two of Evamor lies there and the other still fights: only when nobody needs it more
        if (best != self) return best;
        foreach (var h in Hero.Team) if (h && h != self && h.Alive) return h; return null;
    }

    /// <summary>Is Return to Light worth its mana now? Somebody is down and lies still, or an ally is at half health or below.</summary>
    public static bool Worth(Hero self)
    {
        int hurt = 0; bool low = false, down = false;
        foreach (var x in Hero.Team) if (x && x != self) { if (x.Alive) { hurt += x.Health < x.maxHealth * .75f ? 1 : 0; low |= x.Health < x.maxHealth * .5f; } else down |= x.Down > .8f && x.Standing_ == x && !Holy.Returning(x); }
        if (self.Kit.second == Kit.Second.Herbs) return low || hurt >= 2;          // Tansy has no revival: the draught is worth it when two are hurt or one is in danger
        return down || hurt >= 2 || Worth_(self);
    }
    static bool Worth_(Hero self) { var h = Called(self); return h && (!h.Alive && h.Down > .8f || h.Alive && h.Health <= h.maxHealth * MendFrom); }

    /// <summary>Should she use Sanctuary by herself now, and why? unused: seconds it has been ready. ally: who shares it with her.</summary>
    public static Why Shelter(Hero self, float unused, out Hero ally)
    {
        ally = Endangered(self); if (Grabbed(self)) return Why.Struck;
        if (Endangered(self, true) is { } hurt && hurt) { ally = hurt; return Why.Hurt; }
        return unused >= SanctuaryIdle && (Threatened(self) || ally && !ally.Guarding && Threatened(ally)) ? Why.Idle : Why.None;
    }

    /// <summary>An enemy who fights by hand has chosen her and stands at her, or strikes at her already.</summary>
    static bool Grabbed(Hero self) { foreach (var f in Fighter.All) if (f is Foe { Alive: true, Far: false, Dashing: false } r && !r.Stunned && r.Against == self && Way(self, r).sqrMagnitude is var d && (d < SanctuaryNear * SanctuaryNear || r.Striking && d < Blow * Blow)) return true; return false; }
    const float Blow = 2.4f, Shots = 7;               // metres: so far a blow reaches with its step, so far a thrower
    /// <summary>Somebody whom Sanctuary would help now: an enemy is near, or a thrower aims at this one.</summary>
    static bool Threatened(Hero h) { if (Near(h, SanctuaryNear) > 0) return true; foreach (var f in Fighter.All) if (f is Foe { Alive: true } r && !r.Stunned && r.Against == h && Way(h, r).sqrMagnitude is var d && d < (r.Far ? Shots * Shots : Blow * Blow)) return true; return false; }

    /// <summary>Living enemies around somebody.</summary>
    public static int Near(Fighter who, float wide) { int n = 0; foreach (var f in Fighter.All) if (f is Foe && f.Alive && Way(who, f).sqrMagnitude < wide * wide) n++; return n; }

    /// <summary>Throws all living enemies around somebody away and stuns them: Sanctuary when it rises, Unbroken Vow with longer numbers. lose: they also lose their target (Sanctuary, owner). Gives back how many.</summary>
    public static int Repel(Fighter who, float wide, float push, float stun, bool lose = false)
    {
        int n = 0; for (int i = Fighter.All.Count - 1; i >= 0; i--) { var f = Fighter.All[i]; if (f is not Foe || !f.Alive || f.Safe) continue; var d = Way(who, f); float far = d.magnitude; if (far > wide) continue; f.React(Fighter.Reaction.Throw, (far > .01f ? d / far : who.Aim) * (push / Fighter.Carry_), stun > 0); if (lose) ((Foe)f).Unlock(who as Ranked); n++; }
        return n;
    }
    static bool Pushable(Fighter who, Fighter f) => f is Foe && f.Alive && !f.Safe && !f.Unmovable && !f.Lying && Way(who, f).magnitude <= PulseWide;
    /// <summary>An enemy stands so near that a push would meet them.</summary>
    public static bool Pressed(Fighter who) { foreach (var f in Fighter.All) if (Pushable(who, f)) return true; return false; }
    /// <summary>Pushes all living enemies around her back, on their feet. Gives back how many.</summary>
    public static int Pulse(Fighter who)
    {
        int n = 0; for (int i = Fighter.All.Count - 1; i >= 0; i--) { var f = Fighter.All[i]; if (f is not Foe || !f.Alive || f.Safe) continue; var d = Way(who, f); float far = d.magnitude; if (far <= PulseWide && f.React(Fighter.Reaction.Push, (far > .01f ? d / far : who.Aim) * PulsePush)) n++; }
        return n;
    }
    /// <summary>The nearest place on the court that is Flee metres from every enemy; if there is none, the one with the most room. Nobody else stands on it.</summary>
    public static Vector3 Refuge(Fighter self, float least = FleeLeast, float farthest = FleeMost)
    {
        var from = self.transform.position; var best = from; float most = float.MinValue;
        for (float far = least; far <= farthest + .01f; far += .5f) for (int i = 0; i < 24; i++)
        {
            float a = i * Mathf.PI / 12, room = 99; bool taken = false; var p = from + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * far; if (Mathf.Abs(p.x) > Fighter.Edge - .8f || p.z > Fighter.Back - .3f || p.z < Fighter.Front_ + .3f) continue;
            foreach (var f in Fighter.All) { if (f == self || !f || !f.Alive) continue; var d = f.transform.position - p; d.y = 0; if (f is Foe) room = Mathf.Min(room, d.magnitude); else taken |= d.sqrMagnitude < .64f; }
            float v = Mathf.Min(room, Flee) * 10 - far; if (!taken && v > most) { most = v; best = p; }
        }
        return best;
    }
    static Vector3 Way(Fighter a, Fighter b) { var d = b.transform.position - a.transform.position; d.y = 0; return d; }

    /// <summary>Her skills as the player reads them, in the order of Kit.skills, then the passive of the healer. The marks in brackets and the numbers (@) are explained in Glossary; how to write stands in Design/WORDS.md.</summary>
    public static readonly (string name, string tag, string text)[] PriestTexts =
    {
        ("Third Light", "Attack", "[on:In place of every third attack:] [heal:heal] the [n:@thirdallies] allies with the [weak:lowest health] for [n:@third%] of their health each, and cover each with a [barrier:barrier] of [n:@thirdshell%] of it for [n:@thirdshelltime s].\n[dim:She picks herself only when nobody else is hurt.]"),
        ("Sanctuary", "Skill", "Holy petals rise around her and the [n:@shelterallies] allies in most danger for [n:@shelter s]: [n:+@shelterguard] [defup:defense stacks]. Blows push nobody back and throw nobody down.\n[on:When they rise:] enemies [area m=@shelterwide:around each] are [push:pushed back] and [stun:stunned] for [n:@shelterstun s].\n[on:She uses it when:] an enemy reaches her, threatens an ally below [n:@shelterhurt%] health, or is near after [n:@shelteridle s] unused."),
        ("Unbroken Vow", "Passive", "[on:At @vowfirst% and @vowsecond% health:] the hit stops there. [cleanse:cleanse] herself and become [safe:invulnerable] for [n:@vowsafe s].\n[push:Push back], [down:knock down] and [stun:stun] [near m=@vowwide:nearby enemies] for [n:@vowstun s].\n[on:Then:] move to safety and [push:push back] [near m=@vowwide:nearby enemies] @vowpulses times.\n[dim:Each works once every @vowrest s.]"),
        ("Return to Light", "Ultimate", "[on:Every fallen ally:] [revive:revive] with [n:@back%] health.\n[on:Every ally who stands:] [cleanse:cleanse] and [heal:heal] [n:@teammend%] of their health.\n[on:All heroes:] a [barrier:barrier] of [n:@lightbarrier%] health for [n:@lightveil s], and [heal:heal] [n:@lightmend% health/sec] for [n:@light s]."),
        ("Gentle Flame", "Healer passive", "[heal:Heal] herself for [n:@mend% health/sec].\n[on:On hit:] [n:-@weakencut] [atkdown:attack stacks] on the enemy for [n:@weakentime s]."),
    };
    public static readonly (string name, string tag, string text)[] Texts =
    {
        ("Third Remedy", "Attack", "[on:In place of every third attack:] [n:+1] [rejuv:Rejuvenation] stack on the ally with the [weak:lowest health].\n[dim:She picks herself only when nobody else is hurt.]"),
        ("Herb Screen", "Skill", "[on:All heroes:] [cleanse:cleanse], [n:+@screenguard] [defup:defense stacks] for [n:@screentime s] and [n:+@screenrejuv] [rejuv:Rejuvenation] stack.\n[on:She uses it when:] an enemy reaches her, threatens an ally below [n:@shelterhurt%] health, or is near after [n:@shelteridle s] unused."),
        ("Last Draught", "Passive", "[on:At @vowfirst% and @vowsecond% health:] the hit stops there. [cleanse:cleanse] herself and become [safe:invulnerable] for [n:@vowsafe s].\n[push:Push back], [down:knock down] and [stun:stun] [near m=@vowwide:nearby enemies] for [n:@vowstun s].\n[on:Then:] move to safety and [push:push back] [near m=@vowwide:nearby enemies] @vowpulses times.\n[dim:Each works once every @vowrest s.]"),
        ("Wake-Up Draught", "Ultimate", "[on:All heroes:] [cleanse:cleanse], [n:+@screenguard] [defup:defense stacks] for [n:@brewtime s], [n:+@brewrejuv] [rejuv:Rejuvenation] stacks and a [barrier:barrier] of [n:@lightbarrier%] health for [n:@lightveil s].\n[dim:It heals nobody outright and revives nobody.]"),
        ("Spare Tonic", "Supporter passive", "[on:With every @tonicevery attacks:] all heroes get [n:+1] stack of [atkup:attack], [spdup:attack speed] or [defup:defense], chosen by chance, for [n:@tonictime s].\n[dim:Each stack runs out on its own. At most @tonicmost of each kind.]"),
    };
}
