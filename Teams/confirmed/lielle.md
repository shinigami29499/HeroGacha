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

## Open (asked on 28 December; not built until answered)

1. **Answered:** passive 2 takes the bleed only at 3 stacks (owner: "Yes, at 3"). As written it would have taken it on her next hit.
2. Numbers. Suggested: skill cooldown 8 s, ultimate charge 18 s (the placeholder's).
3. Bleed. Suggested: 2 damage/sec a stack for 5 s, at most 5 stacks.
4. Silence stops skills and ultimate, not basic attacks (suggested). Defense break suggested: defense halved for 4 s.
5. "dash b2 target": behind the target? "weakess": lowest share of health? "if range": a ranged target?
6. Passive 1: "attack speed and attack speed": which second bonus? Suggested: +20 % attack speed and +20 % movement speed for 4 s.
7. The two basic attacks. Suggested: two thrusts; a slash and a thrust.
8. Movement: suggested runs at 6.6, dash only in her skill. Reactions: as the others. Water: look only, no rule.
