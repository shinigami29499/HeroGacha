using System;
using System.Collections;
using System.IO;
using UnityEngine;
using static Verdict;

/// <summary>Only for checks: Celeste's skills in the normal team, one after the other, about 25 s of play. Everybody else is kept at full health, so no round ends in between. Part of the word touch.</summary>
public static class HolyCheck
{
    /// <summary>What comes through to her at full health: Last Ember depends on the health and would count into the comparison.</summary>
    static float Whole_(Hero h) { float had = h.Health / h.maxHealth; h.Leave(1); float through = h.Open; h.Leave(had); return through; }
    static float Gap(Fighter a, Fighter b) { var d = a.transform.position - b.transform.position; d.y = 0; return d.magnitude; }

    public static IEnumerator Run(StringWriter log, Func<string, IEnumerator> shot)
    {
        bool auto = Hero.Auto, plain = Hero.Plain, words = Texts.Words, numbers = Texts.Numbers; var printed = Texts.Printed; Texts.Words = Texts.Numbers = true; float speed = Fx.Speed; int frames = Time.captureFramerate, sky = Weather.Kind; Hero.Auto = false; Hero.Plain = false; Foe.Tame = true; Fx.Speed = 1; Time.captureFramerate = 60; Arena.Restart(); for (int i = 0; i < 6; i++) yield return null;
        Hero healer = null, ally = null; IEnumerator Meet() { Weather.Set(0); Arena.Jump(3); for (float from = Time.time; !Arena.Fighting && Time.time - from < 8;) yield return null; healer = ally = null; foreach (var h in Hero.Team) if (h.job == Job.Healer) healer = h; else ally = h; }
        yield return Meet(); const string missing = "WRONG, she is not in the team or nobody fights";
        // Third Light and Sanctuary wait for Celestia: for this part of the check the healer has them.
        if (healer && ally && Arena.Fighting) { var kit = healer.Kit; var own = kit.second; kit.second = Kit.Second.Sanctuary; try { yield return Skills(log, shot, healer, ally); } finally { kit.second = own; } } else log.WriteLine($"celeste: {missing}");
        // The skills of Tansy, in a new round.
        Hero.Plain = false; Arena.Restart(); for (int i = 0; i < 6; i++) yield return null; yield return Meet(); if (healer && ally && Arena.Fighting)
        {
            // Five times the health, so that no single hard blow ends the check; every rule here goes by the share.
            var whole = new System.Collections.Generic.Dictionary<Hero, float>(); foreach (var h in Hero.Team) { whole[h] = h.maxHealth; h.maxHealth *= 5; h.Leave(1); }
            try { yield return Herbs(log, shot, healer, ally); } finally { foreach (var (h, much) in whole) if (h) h.maxHealth = much; }
        }
        else log.WriteLine($"tansy: {missing}");
        Texts.Printed = printed; Texts.Words = words; Texts.Numbers = numbers; Hero.Auto = auto; Hero.Plain = plain; Foe.Tame = false; Fx.Speed = speed; Weather.Set(sky); Arena.Restart(); for (int i = 0; i < 6; i++) yield return null; Time.captureFramerate = frames;
    }

    /// <summary>The two skills of Tansy: health by the second for the weakest ally, and Herb Screen for all heroes.</summary>
    static IEnumerator Herbs(StringWriter log, Func<string, IEnumerator> shot, Hero healer, Hero ally)
    {
        if (!healer.Alive || !ally.Alive) { log.WriteLine($"tansy: {(healer.Alive ? ally.name : healer.name)} had fallen before the check began, not judged"); yield break; }
        float his = .5f; void Nurse() { foreach (var f in Fighter.All) if (f != ally) f.Leave(1); if (his > 0) ally.Leave(his); }
        IEnumerator Pass(float seconds) { for (float from = Time.time; Time.time - from < seconds;) { Nurse(); yield return null; } }
        // Third Remedy: ten seconds in which she renews it, then the last one runs out.
        float bit = ally.maxHealth * Celeste.Remedy * Celeste.Beat * healer.Kit.healing; int bits = 0, thirds = Hero.Thirds; void Got(float much) { if (Mathf.Abs(much - bit) < .01f) bits++; } ally.Got += Got;
        for (float from = Time.time; !ally.Steeped && Time.time - from < 16;) { Nurse(); yield return null; } bool came = ally.Steeped; bits = 0; yield return Pass(10); int many = bits; thirds = Hero.Thirds - thirds; yield return shot("tansy0");
        int now = Hero.Thirds; for (float from = Time.time; Hero.Thirds == now && Time.time - from < 8;) { Nurse(); yield return null; } Hero.Plain = true; yield return Pass(HolyArt.HealLands + .1f); bits = 0; float began = Time.time; while (ally.Steeped && Time.time - began < 9) { Nurse(); yield return null; } float lasts = Time.time - began; int tail = bits; ally.Got -= Got; float beats = Celeste.RemedyTime / Celeste.Beat;
        log.WriteLine($"tansy, Third Remedy: on the weakest {Say(came)}, {thirds} times in 10 s {Say(thirds >= 2)}, never more than one bit of {bit:0.0} health each {Celeste.Beat} s: {many} {Say(many > 5 && many <= 10 / Celeste.Beat + 1)}; the last one: {tail} bits {Say(tail >= beats - 1 && tail <= beats + 1)} in {lasts:0.0} s {Say(Mathf.Abs(lasts - Celeste.RemedyTime) < .4f)}");

        // Herb Screen, with an enemy at her side who must not be moved.
        his = 1; Foe foe = null; for (float from = Time.time; Time.time - from < 12 && (!foe || healer.Left(Fighter.Source.HerbScreen) > 0 || healer.Safe || healer.Stunned || healer.Striking || healer.Casting);) { Nurse(); foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Giant: false, Dashing: false, Safe: false, Downed: false } x) { foe = x; break; } yield return null; }
        if (!foe) { log.WriteLine("tansy, Herb Screen: WRONG, no enemy left"); yield break; }
        foe.Cleanse(); foe.Put(healer.transform.position + (healer.transform.position.x > 0 ? Vector3.left : Vector3.right) * .9f); Nurse(); foreach (var h in Hero.Team) h.Ignite(foe, 9, .1f); int before = healer.DefenseStacks; float bare = healer.Open, near = Gap(foe, healer); healer.Pray(false); healer.Pray(false);          // twice: it renews and does not pile up
        int alive = 0, covered = 0, burning = 0, around = 0; foreach (var h in Hero.Team) if (h.Alive) { alive++; if (h.Given(Fighter.Source.HerbScreen, healer, Fighter.Trait.Defense) == Celeste.ScreenStacks) covered++; if (h.BurnTime > 0) burning++; if (h.Sheltered) around++; }
        float less = healer.Open / bare, due = (1 - (before + Celeste.ScreenStacks) * Fighter.StackWorth / 100f) / (1 - before * Fighter.StackWorth / 100f), from_ = Time.time; bool dizzy = foe.Dizzy, still = Mathf.Abs(Gap(foe, healer) - near) < .05f; float had = healer.Health; healer.Take(foe, new Fighter.Strike { damage = 10, critical = true, freeze = .05f }, healer.transform.position + Vector3.up * .7f); float lost = had - healer.Health;
        const float part = .3f; ally.Unshell(); ally.Leave(1); had = ally.Health; bool hit = ally.Crushed_(foe, part); float crushed = (had - ally.Health) / ally.maxHealth, soft = part * (1 - Celeste.ScreenStacks * Fighter.StackWorth / 100f);
        yield return Pass(.3f); yield return shot("tansy1"); for (; healer.Left(Fighter.Source.HerbScreen) > 0 && Time.time - from_ < 9;) { Nurse(); yield return null; } float stood = Time.time - from_;
        log.WriteLine($"tansy, Herb Screen: on {covered} of {alive} heroes {Say(alive > 1 && covered == alive)}, burn gone {Say(burning == 0)}, lets {less * 100:0} % through {Say(Mathf.Abs(less - due) < .01f)}, a blow takes {lost:0.0} {Say(lost > .1f)}, the enemy beside her is neither stunned nor moved {Say(!dizzy && still && around == 0)}, a crushing blow of {part * 100:0} % takes {(hit ? $"{crushed * 100:0} % {Say(Mathf.Abs(crushed - soft) < .02f)}" : "nothing, the ally could not be hurt, not judged")}, gone after {stood:0.0} s {Say(Mathf.Abs(stood - Celeste.ScreenTime) < .2f)}");
        // By herself, when she is touched; the other reasons are the same rule as for Sanctuary, below.
        int used = Hero.Havens; for (float from = Time.time; Time.time - from < 4 && (healer.Safe || healer.Stunned || healer.Casting);) { Nurse(); yield return null; } healer.Refresh(); healer.AskSkill(); yield return Pass(.4f); log.WriteLine($"tansy, Herb Screen touched: used {Hero.Havens - used} time {Say(Hero.Havens - used == 1)}, then waits {healer.Wait:0.0} s {Say(healer.Wait > healer.Kit.rest - 1)}");
    }

    static IEnumerator Skills(StringWriter log, Func<string, IEnumerator> shot, Hero healer, Hero ally)
    {
        // Who is kept where: everybody at full health, she and the ally at the share the check wants (below zero: left alone).
        float hers = 1, his = 1; void Nurse() { foreach (var f in Fighter.All) if (f != healer && f != ally) f.Leave(1); if (hers > 0) healer.Leave(hers); if (his > 0) ally.Leave(his); }
        IEnumerator Pass(float seconds) { for (float from = Time.time; Time.time - from < seconds;) { Nurse(); yield return null; } }
        Foe Someone() { Foe best = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Giant: false, Dashing: false, Safe: false, Downed: false } x && (!best || Gap(x, healer) < Gap(best, healer))) best = x; return best; }
        IEnumerator Free() { for (float from = Time.time; Time.time - from < 8 && (healer.Sheltered || healer.Left(Fighter.Source.Sanctuary) > 0 || healer.Safe || healer.Stunned || healer.Striking || !Someone());) { Nurse(); yield return null; } }
        Vector3 Beside(float far) => healer.transform.position + (healer.transform.position.x > 0 ? Vector3.left : Vector3.right) * far;
        const float full = 999; Fighter.Strike Blow(float damage) => new() { damage = damage, push = 5, weight = 2, heavy = true, freeze = .05f };
        Fighter.Strike Even(float damage) { var b = Blow(damage); b.critical = true; return b; }          // never more by chance, so its damage can be compared

        // What is printed over the heads.
        int holy = 0, block = 0, unhurt = 0, revive = 0; void Read(Fighter who, Texts.Kind kind, int much, string word) { if (kind == Texts.Kind.Holy && who is Foe) holy++; if (word == Texts.Block && who == healer) block++; if (word == Texts.Invulnerable && who == healer) unhurt++; if (word == Texts.Revive && who == ally) revive++; } Texts.Printed += Read;

        // Name and place.
        log.WriteLine($"healer: called {healer.name}, column {healer.Column} {Say(healer.Kit.hero == "Tansy" && healer.Column is 2 or 3)}");

        // Attack and Third Light. The signs of her blows must be golden, for the bolt and, by her colour alone, for a plain blow by hand.
        int signs = 0, golden = 0; var made = Hits.Made; void Sign(Fighter who, Fighter by, Fighter.Strike s, Hits.Mark m) { if (by != healer) return; signs++; if (m.look == Hits.Look.Herb) golden++; } Hits.Made += Sign;
        int bolts = Hero.Bolts, reached = Hero.BoltsMet, spent = Hero.BoltsSpent, turned = Hero.BoltsTurned, thirds = Hero.Thirds, rays = Holy.Rays, hits = 0, lights = 0, alive = 0, weak = 0; var met = Fighter.Met; Fighter.Met = (who, _, _, s) => { if (who is Foe && s.basic && s.push == 1.6f && s.freeze == .05f) { hits++; if (who.Alive) { alive++; if (who.Weakened) weak++; } } };
        float more = healer.Kit.healing; void Lit(float much) { if (Mathf.Abs(much - ally.maxHealth * Celeste.Third * more) < .5f) lights++; } ally.Got += Lit; his = .5f; yield return Pass(4.5f); yield return shot("celeste0"); for (float from = Time.time; Hero.Thirds - thirds < 2 && Time.time - from < 7;) { Nurse(); yield return null; } yield return Pass(1); ally.Got -= Lit; Fighter.Met = met;
        int shots = signs; var near = Someone(); if (near) near.Take(healer, new Fighter.Strike { damage = 3, push = 1, freeze = .05f }, near.transform.position + Vector3.up * .7f); Hits.Made = made; log.WriteLine($"celeste, signs: {shots} of bolts, {signs - shots} by hand, green {golden} {Say(shots > 0 && signs == shots + 1 && golden == signs)}");
        bolts = Hero.Bolts - bolts; reached = Hero.BoltsMet - reached; spent = Hero.BoltsSpent - spent; turned = Hero.BoltsTurned - turned; thirds = Hero.Thirds - thirds; rays = Holy.Rays - rays; log.WriteLine($"celeste, attack: {bolts} bolts, {hits} landed, {spent} on somebody who had just fallen, {turned} blocked or evaded {Say(bolts > 2 && hits > 0 && hits + turned >= reached && bolts - reached - spent <= 1)}; every third one only a holy beam: {thirds} sent, {rays} as a beam {Say(rays == thirds)}, no bolt with it {Say(bolts <= 2 * thirds + 2)}, {lights} healed the weakest by {Celeste.Third * more * 100:0.#} % {Say(thirds > 0 && lights >= thirds - 1)}");
        log.WriteLine($"celeste, Weaken: {weak} of {alive} enemies her bolts hit and left standing were weakened {Say(alive > 0 && weak == alive)}");

        // Sanctuary, with an enemy at her side. From here on nobody uses a skill by himself.
        Hero.Plain = true; his = .5f; yield return Free(); var foe = Someone(); if (!foe) { log.WriteLine("celeste: WRONG, no enemy left"); yield break; }
        foe.Put(Beside(.9f)); if (Gap(ally, healer) > Celeste.SanctuaryReach - 2 || Gap(ally, foe) < 2.7f) ally.Put(Beside(-2)); Nurse(); var tap = new Fighter.Strike { damage = 4, freeze = .05f, critical = true };
        float Loses() { Nurse(); ally.Unshell(); float was = ally.Health; ally.Take(foe, tap, ally.transform.position + Vector3.up * .7f); return was - ally.Health; }
        foe.Cleanse(); float whole = Loses(); foe.Weaken(healer, Celeste.WeakenTime); float weaker = Loses(); log.WriteLine($"celeste, a weakened enemy takes {weaker:0.00} where a whole one takes {whole:0.00} {Say(whole > 0 && Mathf.Abs(weaker - whole * (1 - Celeste.WeakenStacks * Fighter.StackWorth / 100f)) < .05f)}");
        // Sanctuary takes the ally in most danger, not always the one the check had so far: judge that one (a Lin in a crowd could outweigh it).
        foe.Cleanse(); float kept_ally = his; his = .15f; Nurse(); ally = Celeste.Endangered(healer) ?? ally; Nurse(); his = kept_ally; Nurse(); healer.Ignite(foe, 9, .1f); ally.Ignite(foe, 9, .1f); ally.Fresh().Stagger(Vector3.zero, 1.5f); float bare = healer.Open, his_ = Whole_(ally); float part_ = ally.Health / ally.maxHealth; ally.Leave(1); int own_ = ally.DefenseStacks; ally.Leave(part_); float due_ = Mathf.Max(.1f, 1 - (own_ + Celeste.SanctuaryStacks) * Fighter.StackWorth / 100f) / (1 - own_ * Fighter.StackWorth / 100f);          // he may have stacks of his own, those of the first column
         foe.Fresh(); float half_ = his; his = .15f; Nurse(); healer.Pray(false); his = half_; Nurse(); bool clean = healer.BurnTime <= 0 && ally.BurnTime <= 0 && !ally.Dizzy; float share_ = healer.Open, less = share_ / bare, less_ = Whole_(ally) / his_; int warded = 0; foreach (var h in Hero.Team) if (h.Sheltered) warded++; bool dizzy = foe.Dizzy; var stood = healer.transform.position; stood.y = 0; float had = healer.Health; healer.Hurt(foe, Even(20), healer.transform.position + Vector3.up * .7f); float lost = had - healer.Health; bool stays = !healer.Lying, judged = ally.Sheltered && !ally.Safe && !ally.Guarding && !ally.Casting && !ally.Lying; float held_ = ally.Health; ally.Hurt(foe, Even(20), ally.transform.position + Vector3.up * .7f); float gone_ = held_ - ally.Health; bool stays_ = true, hindered = false; void Struck(Fighter of, Fighter by, Fighter.Strike _) => hindered |= of == foe; Fighter.Landed += Struck; for (float from = Time.time; Time.time - from < .4f;) { Nurse(); yield return null; stays &= !healer.Lying; stays_ &= !ally.Lying; foreach (var f in Fighter.All) hindered |= f != foe && f != healer && f.Alive && Gap(f, foe) < .75f; } Fighter.Landed -= Struck; var lies = foe.transform.position; lies.y = 0; float off = (lies - stood).magnitude;          // from where she stood: while nobody uses a skill by himself she walks to her place beside the leader, perhaps past him
        yield return shot("celeste1");
        bool behind = healer.Sheltered; had = healer.Health; float expect = healer.maxHealth * .28f * healer.Open; Weather.Smite(healer.transform.position); float took_ = had - healer.Health; var spot = healer.transform.position; bool fallen_ = false; for (float from = Time.time; Time.time - from < .5f;) { Nurse(); yield return null; fallen_ |= healer.Lying; } spot -= healer.transform.position; spot.y = 0; float moved = spot.magnitude; log.WriteLine($"celeste, lightning on Sanctuary: took {took_:0.0}, expected {expect:0.0} {Say(behind && Mathf.Abs(took_ - expect) < .1f)}, moved {moved:0.00} m {Say(moved < .15f)}, thrown down {fallen_} {Say(!fallen_)}");
        float up = 0; for (float from = Time.time; healer.Sheltered && Time.time - from < 8;) { Nurse(); yield return null; up = Time.time - from; }
        log.WriteLine($"celeste, Sanctuary: cleansed both {Say(clean)}, around {warded} {Say(warded == 2)}, enemy beside her stunned {Say(dizzy)} and knocked away to {off:0.0} m {(off <= 1.3f && hindered ? "with somebody in his way or striking him, not judged" : Say(off > 1.3f))}, a blow of 20 took {lost:0.0} {Say(Mathf.Abs(lost - 20 * share_) < .1f)}, she stays on her feet {Say(stays)}, the petals let {less * 100:0} % through to her and {less_ * 100:0} % to the ally {Say((bare < .99f || Mathf.Abs(less - 1 + Celeste.SanctuaryStacks * Fighter.StackWorth / 100f) < .01f) && Mathf.Abs(less_ - due_) < .01f)}, the ally {(judged ? $"loses {gone_:0.0} of 20 {Say(gone_ > .1f && gone_ <= 20 * (1 - Celeste.SanctuaryStacks * Fighter.StackWorth / 100f) + .1f)} and stays on the feet {Say(stays_)}" : "was not free for a blow, not judged")}, gone after {up + .97f:0.0} s {Say(Mathf.Abs(up + .97f - Celeste.SanctuaryTime) < .5f)}");

        // When she uses it: each reason by itself, a touch, not while she is stunned. Somebody else may get at her first, so every reason has a few tries.
        IEnumerator Reason(Celeste.Why why, float since, Action stage, float wait, bool[] came)
        {
            for (int i = 0; i < 4 && !came[0]; i++)
            {
                Hero.Plain = true; yield return Free(); Hero.Plain = false; int before = Hero.Reasons[(int)why], all_ = Hero.Havens; healer.Refresh(since); stage(); for (float from = Time.time; Hero.Havens == all_ && Time.time - from < wait;) { Nurse(); yield return null; }
                if (Hero.Reasons[(int)why] == before) { healer.Refresh(-99); continue; } came[0] = true; yield return Pass(1); came[1] = Hero.Havens == all_ + 1 && healer.Wait > Celeste.SanctuaryRest - 1.5f;
            }
            Hero.Plain = true;
        }
        void Near_(Hero at) { var f = Someone(); if (f) f.Put(at.transform.position + (at.transform.position.x > 0 ? Vector3.left : Vector3.right)); }
        bool[] hurt = new bool[2], idle = new bool[2], struck = new bool[2], touch = new bool[2]; hers = 1;
        his = .7f; yield return Reason(Celeste.Why.Hurt, 0, () => { Nurse(); if (Gap(ally, healer) > Celeste.SanctuaryReach - 1) ally.Put(Beside(2)); Near_(ally); }, 3, hurt);          // whoever stands too far off cannot be helped
        his = 1; yield return Reason(Celeste.Why.Idle, Celeste.SanctuaryIdle - .5f, () => { Nurse(); Near_(ally); }, 3, idle);
        float took = 0; yield return Reason(Celeste.Why.Struck, 0, () => { Nurse(); foreach (var f in Fighter.All) if (f is Foe { Alive: true, Far: false, Safe: false } x) { x.Put(Beside(1)); healer.Hurt(x, Even(20), healer.transform.position + Vector3.up * .7f); took = healer.maxHealth - healer.Health; break; } }, 1, struck);
        yield return Reason(Celeste.Why.Asked, 0, () => { Nurse(); healer.AskSkill(); }, .4f, touch);
        Hero.Plain = true; yield return Free(); int still = Hero.Havens; healer.Refresh(99); healer.Fresh().Stagger(Vector3.zero, 1); Hero.Plain = false; his = .5f; Nurse(); Near_(ally); healer.AskSkill(); bool kept_ = true; while (healer.Stunned) { Nurse(); kept_ &= Hero.Havens == still; yield return null; } Hero.Plain = true; his = 1;
        log.WriteLine($"celeste, Sanctuary by herself: ally under {Celeste.SanctuaryHurt * 100:0} % {Say(hurt[0])} once {Say(hurt[1])}, unused {Say(idle[0])} once {Say(idle[1])}, struck by hand {Say(struck[0])} once {Say(struck[1])}, that blow took {took:0.0} of 20 {Say(took > .1f && took <= 20 * (1 - Celeste.SanctuaryStacks * Fighter.StackWorth / 100f) + .1f)}, touched {Say(touch[0])} once {Say(touch[1])}, not while stunned {Say(kept_)}, card to touch {Say(!healer.Kit.Active.auto)}");

        // Whoever is pushed off loses the target, and does not take her again at once while somebody else is near.
        yield return Pass(Celeste.SanctuaryTime); yield return Free(); Foe pushed = null; for (float from = Time.time; !pushed && Time.time - from < 8;) { Nurse(); foreach (var f in Fighter.All) if (f is Foe { Alive: true, Far: false, Safe: false, Stunned: false, Giant: false } x && x.Against == healer) pushed = x; yield return null; }
        if (!pushed) log.WriteLine("celeste, lock: not seen, nobody who fights by hand went for her");
        else
        {
            pushed.Put(Beside(.9f)); healer.Pray(false); bool lost_ = pushed.Against != healer, mine = healer.Against != pushed; while (pushed.Alive && pushed.Stunned) { Nurse(); yield return null; } Nurse(); yield return null; yield return null; bool someone = false; foreach (var h in Hero.Team) someone |= h != healer && h.Alive && Gap(h, pushed) < 3;
            log.WriteLine($"celeste, lock: the enemy pushed off her lets go {Say(lost_)}, she lets go {Say(mine)}, afterwards he fights {(pushed.Against ? pushed.Against.name : "nobody")} {Say(!someone || pushed.Against != healer)}");
        }

        // Unbroken Vow: one blow through both lines, a blow right after it, then fire down to the second line, then a small blow that nothing stops.
        yield return Free(); foe = Someone(); if (!foe) { log.WriteLine("celeste, vow: WRONG, no enemy left"); yield break; }
        for (float from = Time.time; foe.Alive && (foe.Clearheaded || foe.Safe || foe.Unmovable || foe.Downed) && Time.time - from < 4;) { Nurse(); yield return null; }          // whoever has just been stunned cannot be stunned again for a moment, and that is right
        foe.Put(Beside(1)); hers = 1; Nurse(); hers = -1; healer.Renew();          // a critical blow of an enemy may have used the vow a moment ago
        float all = healer.maxHealth; int vows = Hero.Vows, fled_ = Hero.Escapes, pulses_ = Hero.Pulses; healer.Ignite(foe, 9, .1f); healer.Hurt(foe, Blow(full), healer.transform.position + Vector3.up * .7f); bool rid = healer.BurnTime <= 0; float first = healer.Health / all; bool stands = !healer.Stunned && !healer.Lying, thrown = foe.Dizzy; healer.Hurt(foe, Blow(full), healer.transform.position); float kept = healer.Health / all; var mid_ = healer.transform.position; float near_ = Gap(foe, healer);
        hers = .66f; yield return Pass(.2f); yield return shot("celeste2"); yield return Pass(.6f); bool stopped = false; foreach (var f in Fighter.All) stopped |= f != foe && f != healer && f.Alive && Gap(f, foe) < .75f;          // thrown against somebody who stands behind him: he gets less far
        mid_ -= foe.transform.position; mid_.y = 0; float away_ = mid_.magnitude; yield return Pass(.5f); hers = -1; healer.Ignite(null, 0, 0); healer.Ignite(foe, .4f, full); for (float from = Time.time; Hero.Vows - vows < 2 && Time.time - from < 1;) { Nurse(); yield return null; } float second = healer.Health / all; rid &= !((Fighter)healer).Burning; healer.Ignite(null, 0, 0); hers = .33f; yield return Pass(1.3f); hers = -1;          // both lines wait now, so the enemies around could kill her before the next check
        for (float from = Time.time; healer.Safe && Time.time - from < 2;) { Nurse(); yield return null; } float before = healer.Health; healer.Take(foe, new Fighter.Strike { damage = 5 }, healer.transform.position + Vector3.up * .7f); float small = before - healer.Health;
        log.WriteLine($"celeste, Unbroken Vow: a deadly blow stops at {first * 100:0} % {Say(Mathf.Abs(first - .66f) < .01f)}, she stands {Say(stands)}, the enemy beside her is stunned {Say(thrown)} and knocked away from {near_:0.0} to {away_:0.0} m{(stopped ? ", against somebody behind him" : "")} {Say(away_ > near_ + (stopped ? .4f : .8f))}, a second blow leaves {kept * 100:0} % {Say(Mathf.Abs(kept - first) < .001f)}; burning stops at {second * 100:0} % {Say(second is > .32f and < .35f)}; vows {Hero.Vows - vows} {Say(Hero.Vows - vows == 2)}, afterwards a small blow takes {small:0.0} {Say(small > 1)}, waits {healer.VowWait(1):0} and {healer.VowWait(2):0} s {Say(healer.VowWait(1) > Celeste.VowRest - 6 && healer.VowWait(2) > Celeste.VowRest - 6)}, burn gone when a line holds {Say(rid)}; went to a safe place {Hero.Escapes - fled_} times {Say(Hero.Escapes - fled_ == 2)}");
        hers = .33f; for (float from = Time.time; healer.Flees && Time.time - from < 5;) { Nurse(); yield return null; } hers = -1; log.WriteLine($"celeste, after the vow: {Hero.Pulses - pulses_} pushes {Say(Hero.Pulses - pulses_ is >= Celeste.Pulses and <= 2 * Celeste.Pulses)}, over by itself {Say(!healer.Flees)}");          // the second line may cut the pushes of the first short

        // The same line, reached by lightning: it stops the loss and does not stun her.
        healer.Ignite(null, 0, 0); healer.Renew(); healer.Leave(.7f); bool open = healer.Alive && !healer.Safe; healer.Fresh().Stagger(Vector3.zero, 1); vows = Hero.Vows; Weather.Smite(healer.transform.position); float held = healer.Health / all; yield return null;          // she is stunned already when it strikes: the vow puts her back on her feet
        log.WriteLine($"celeste, lightning on Unbroken Vow: stops at {held * 100:0} % {Say(open && Hero.Vows - vows == 1 && Mathf.Abs(held - .66f) < .01f)}, she stands {Say(!healer.Stunned && !healer.Lying)}{(open ? "" : healer.Alive ? ", she was still safe before it" : ", she had fallen before it")}");

        // Return to Light for one who has fallen.
        hers = 1; his = -1; yield return Free(); foe = Someone(); for (float from = Time.time; ally.Safe && Time.time - from < 3;) { Nurse(); yield return null; }
        ally.Leave(.01f); if (foe) ally.Take(foe, Blow(full), ally.transform.position + Vector3.up * .7f); bool fell = !ally.Alive; yield return Pass(1.2f);
        // She calls for it herself, so the time of the call is seen; if she cannot, it is cast without.
        healer.Fill(); Hero.Plain = false; healer.Ask(); float asked_ = Time.time, calls = -1; for (; !Holy.Returning(ally) && Time.time - asked_ < 5;) { Nurse(); yield return null; if (calls < 0 && healer.Casting) calls = Time.time; } calls = calls < 0 || !Holy.Returning(ally) ? -1 : Time.time - calls; Hero.Plain = true; if (!Holy.Returning(ally)) healer.Pray(true);
        string lands = ""; bool level = true; foreach (Job j in Enum.GetValues(typeof(Job))) { float s = Entrance.Takes(j); level &= Mathf.Abs(s - HolyArt.Landing) < .005f; lands += $" {j} {s:0.00}"; }
        log.WriteLine($"celeste, Return to Light: she calls for {(calls < 0 ? "not judged" : $"{calls:0.00} s {Say(Mathf.Abs(calls - Celeste.Calling) < .1f)}")}; seconds from the touch of the floor until each class stands:{lands} {Say(level)}");
        bool way = Holy.Returning(ally); float called = Time.time, back = -1, got = 0, other = 0, bit = ally.maxHealth * Celeste.BlessMend * Celeste.Beat * more; void Add(float much) { if (Mathf.Abs(much - bit) < .01f) got += much; else other += much; }          // one bit of the white light; everything else is Last Ember, the dome or Third Light
        bool early = false, seen = false;
        for (; Time.time - called < 4 && back < 0;) { Nurse(); yield return null; if (ally.Alive) back = Time.time - called; else if (!seen && Time.time - called > 1.1f) { seen = true; yield return shot("celeste3"); early |= ally.Alive; } }
        float share = ally.Health / ally.maxHealth; bool safe = ally.Safe, white = ally.Hallowed; yield return Pass(.1f); yield return shot("celeste4"); his = .5f; ally.Got += Add; yield return Pass(2.05f); ally.Got -= Add; float due = ally.maxHealth * Celeste.BlessMend * 2 * more;
        log.WriteLine($"celeste, Return to Light: fell {Say(fell)}, on the way {Say(way)}, stands after {back:0.00} s {Say(Mathf.Abs(back - HolyArt.Stands) < .12f && !early)} with {share * 100:0} % {Say(share is > .49f and < .54f)}, cannot be hurt yet {Say(safe)}, white light {Say(white)}, wins {got:0.0} of {due:0.0} health in 2 s from it {Say(got > due * .7f && got < due * 1.3f)} ({other:0.0} from elsewhere)");

        // And for one who stands.
        yield return Pass(1); ally.Leave(1); float open_ = ally.Open; his = .2f; Nurse(); var who = Celeste.Called(healer); his = -1; ally.Ignite(foe, 9, .1f); ally.Fresh().Stagger(Vector3.zero, 1.5f); healer.Pray(true); float after = ally.Health / ally.maxHealth, shell = ally.LightShare; bool washed = ally.BurnTime <= 0 && !ally.Dizzy; var strike_ = new Fighter.Strike { damage = 4, freeze = .05f, critical = true }; if (!foe) foe = Someone(); if (foe) foe.Cleanse(); float stock = ally.LightBarrier, was_ = ally.Health; if (foe) ally.Take(foe, strike_, ally.transform.position + Vector3.up * .7f); float kept_off = stock - ally.LightBarrier, through = was_ - ally.Health; ally.Leave(1); float open__ = ally.Open; ally.Leave(after); yield return Pass(.35f); yield return shot("celeste5");
        his = 1; Nurse(); hers = .3f; Nurse(); var not = Celeste.Called(healer); log.WriteLine($"celeste, Return to Light on the weakest: {(who ? who.name : "nobody")} {Say(who == ally)}, {after * 100:0} % after 20 % {Say(Mathf.Abs(after - .2f - Celeste.Grace(.2f) * more) < .02f)}, cleansed {Say(washed)}, barrier of {shell * Celeste.LightBarrier * 100:0} % of the health {Say(shell > .99f)}, it took {kept_off:0.00} of a blow and the health lost {through:0.00} {Say(kept_off > 0 && through < .01f)}, no less damage by itself {Say(Mathf.Abs(open__ - open_) < .001f)}, white light {Say(ally.Hallowed)}; never on herself {Say(not && not != healer)}");
        log.WriteLine($"celeste, texts: Block {block} {Say(block == 0)}, Invulnerable {unhurt} {Say(unhurt > 0)}, Revive {revive} {Say(revive == 1)}");
    }
}
