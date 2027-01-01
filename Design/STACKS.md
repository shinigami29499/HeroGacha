# Attack and defense in stacks

The owner's rule and what the coordinator filled in: `Teams/confirmed/stacks.md`. This page says how it is built. Code: `Assets/Game/Stacks.cs`, the only place. Check: `sim.exe stacks 4`.

**Since 29 December 2026 one stack is worth 10 %, at most 10 of a kind** (owner; `Teams/confirmed/stacks.md`, last section). `StackWorth` and the limits stand at the top of `Stacks.cs`. The tables further down with numbers like 15, 30 or 50 are from before; divide by 10 and see the constants of each skill for what was rounded.

## How it works

- A skill calls `Grant(source, giver, attack or defense, count, seconds)`. A count below zero means less attack or less defense.
- One portion for each pair of skill and giver. The same pair renews its portion; two Lielles are two givers and add up.
- All portions of one kind are added, up less down, and then the limit is applied: attack +10 and -10, defense +10 and -10. Whatever the stacks say, a hit always does at least a tenth of its damage and lets at least a tenth through.
- The attack stacks of the attacker and the defense stacks of the one who is hit count when the hit lands, after the defense of the class. A shot in the air therefore uses the stacks of the moment it lands.
- Rising Flame gives no attack stacks any more, only attack speed (owner, 30 December 2026). Last Ember follows from the state of Lin and is written anew whenever somebody reads the stacks.
- Whoever falls loses all of them.
- Not touched: burn, bleed, poison, barriers, evade, block, speed, critical hits, the base numbers, and how hard a blow shakes its target.

## Who gives how many

| Skill | Before | Now | For |
|---|---|---|---|
| Lin, Rising Flame | +4 % damage a hit, up to 12 hits | none since 30 December 2026: 20 % attack speed a hit, up to five hits, each for its own 4 s | |
| Isveig, Shatter | | 3 defense down on whoever freezes | 5 s |
| Severine, Answer in Kind | | 2 defense down on whoever the cut back hits | 4 s |
| Knight, Steady Shield | | 3 defense up after a block or parry | 4 s |
| Lin, Last Ember (by missing health) | up to +40 % damage, -40 % damage taken | up to 40 attack up, 40 defense up, in steps of 5 | while her health is low |
| Celestia, Gentle Flame | -15 % damage dealt | 15 attack down | 3 s |
| Celestia, Sanctuary | -50 % damage taken | 50 defense up | 5 s |
| Tansy, Herb Screen (all heroes) | | 3 defense up | `Celeste.ScreenTime` |
| Lielle, defense break | half of the class defense | 30 defense down | 4 s |
| Interrupted heavy attack | +50 % damage taken | 50 defense down | 6 s |
| Supporter, Dragon Blessing (draft) | +30 % damage | 30 attack up; its speed is no stack | 8 s |
| Lantern Eater, for every light | +15 % damage | 15 attack up, up to 6 lights | the whole fight |

Not stacks: the growth of a hero by level, the harder enemies of later rounds, the pressure of a long round. They are no skill and have no sign. The crushing blow takes a part of the full health; Sanctuary halves it as before, Herb Screen lowers it by its 3 stacks (30 %), other stacks do not change it.

## What the signs read

`Fighter.States` gives `AttackUp` or `AttackDown`, and `DefenseUp` or `DefenseDown`: at most one of each pair, with the count that is left and the time of the portion that lasts longest. Time 0 of 0 means: without an end. If up and down are equal, there is no sign. The old marks `Weaken`, `Break` and `Wall` are gone.

## What it changes in the fight

24 fights for each chapter and way to play, before and after, the same seeds. One single chapter can swing by about 14 points through chance; the average of all eight is good to about 5.

| Won, average of chapters 1 to 8 | Before | After |
|---|---|---|
| Nobody touches the phone | 41 % | 43 % |
| AUTO | 69 % | 76 % |
| Played well | 97 % | 97 % |

Rounds stay as long as they were (15 to 21 s). The endless fight ends in round 6.8, 9.3 and 11.3 (before 7.1, 8.8 and 11.3).

Where a fighter feels it, because bonuses are added now and no longer multiplied:

- **Lin at low health with all 12 hits:** 1.88 times the damage, before 2.07. With Dragon Blessing 2.00 (the limit), before 2.69.
- **Lin's burn** no longer grows with Rising Flame and Last Ember. Together she does about 12 % less damage in the class test (24.0 a second, before 27.3) and stays the strongest beside the mage.
- **Lin at low health under Sanctuary** still takes 40 % of a hit (the limit), before 30 %.
- **Bleed and burn by somebody with Weaken** are no longer smaller.
- **Defense break** now also works on enemies without armour: 30 % more damage, before nothing.

## The number of the defense break

`classes 96 400 Assassin`, the enemy carries it 3 % of the time and 1 % of the team's damage hits it:

| Stacks | Rounds | Lielle's kills a minute | Damage a second |
|---|---|---|---|
| 0 | 8.5 | 11.8 | 30.8 |
| 30 | 8.6 | 11.7 | 31.3 |
| 60 | 8.6 | 11.8 | 30.9 |

The number makes no difference, so it stays at 30. Giving the break with her skill, after 2 bleed stacks, or both was tried as well: it then catches 2 to 4 % of the damage and changes nothing either. Enemies fall before somebody can use it. Lielle needs another way to become stronger.
