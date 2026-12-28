# Lielle's skills, in the owner's words (28 December 2026)

Replaces the placeholder Assassin in `Assets/Game/Kit.cs`. Keep the words below unchanged.

> lielle skill design
> normal attak s 2 hit sequence for both attack
> first skill. cooldown, dash b2 target. evade all attack when dash. hit weakpoint, crit then silence target for 2sec (default sielnce timeer) apply 1 bleed stack
>
> bleed logic.
> bleed stack
> damage stack. bleed reset duration on adding bleed
>
> ulti. break free from current target. instant teleport to weakess target. if range -> crit instaly. apply 1 bleed
> passive 1 : increase ede by 25% . on evade. increase attack speed and attack speed. every 2 attack apply 1 bleed stack
> passive 2: if enemy have bleed. consume it. do max damage , apply crit and apply defense break
>
> assasin passive. added 10 crit chance. every missed crit add 2.5% to crit damage . reset on crit

## Already set earlier

- Assassin class (`Design/STATS.md`): health medium, defense medium, attack high, 25 % base evade; targets long range before medium range. Targeting and threat: `Design/TARGETS.md`.
- Base critical chance 15 %, damage times 2, so the class passive makes 25 %.
- Water, one rapier (look: card, model sheet).

## Settled, ready to build

The owner answered passive 2 ("Yes, at 3"). The rest was asked, and the owner handed open questions to the coordinator ("some stupid lead ask u a question. u do this"); picks below are the coordinator's and open to the owner's change. All numbers are starting values: tune them in the simulator, keep the rules.

1. **Passive 2** takes the bleed once the enemy has 3 stacks: that hit does the top of her attack range, is critical and breaks defense (half the defense for 4 s).
2. **Skill:** cooldown 8 s. She dashes to her target and comes out **behind** it ("b2", as in the owner's assassin rule in `Design/MOVEMENT.md`: "qioclly move b2 and critical on first hit"); nothing can hit her on the way. The hit is on a weak point, so critical; silence 2 s; 1 bleed.
3. **Ultimate:** charge 18 s. She leaves her lock, teleports to the enemy with the smallest share of health and strikes once. If that enemy is **ranged** (same rule: "range hero") the strike is critical. 1 bleed.
4. **Bleed** (new): 2 damage/sec for each stack, 5 s, at most 5; a new stack restarts the time of all. Never critical, like burn. Cleanse takes it off.
5. **Silence** (new): no skill and no ultimate; basic attacks and movement go on. Default 2 s. Cleanse takes it off.
6. **Passive 1:** +25 % evade on top of the class's 25 %. After an evade: +20 % attack speed and +20 % movement speed for 4 s (the owner wrote attack speed twice). Every second attack that lands adds 1 bleed, always.
7. **Class passive:** +10 % critical chance (25 % in all). Each hit that is not critical adds 2.5 % critical damage; a critical hit resets it.
8. **Basic attacks,** two hits each: attack 1 thrust, thrust; attack 2 slash, thrust.
9. **Movement, targets, being stopped by a warrior:** the owner's assassin rules in `Design/MOVEMENT.md` and `Design/TARGETS.md`, unchanged. Reactions as the others. Water is her look, not a rule.
10. **Look:** eyes deep water blue, half open in a fight; no scabbard.
