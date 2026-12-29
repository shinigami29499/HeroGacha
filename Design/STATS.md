# Base stats by class

Owner, 28 December 2026, word for word. All heroes of a class share every base stat, no exception.

```
base stat by class defining
movement: as instructed logic, new class re-ask

range:
- med:
- long:

health:
- warrior: med
- knight: high
- ass: med
- range-med: med
- range-long: low

defense:
- war: high
- knight: high
- ass: med
- range-med: low
- range-long: very low

attack:
- warrior: med
- knight: low
- ass: high
- range-med: high
- range-long: very high

special:
- warrior: 10% base dodge, 10% base block
- knight: 25% base block
- ass: 25% base dodge
- long range: 10% penetration (dps), or 10% healing (healing)
- added logic for ass prio target long range before med range

- all archer and supporter will be med range
- all mage and healer will be long range
unless said otherwise

each class hero on a class share all base stat. no expection
idea:
warrior: all rounder
ass: high risk high reward, range hunter
knight: bulwak
range med: battle mage
range long: glass cannon

from idea: u can rebalance given stat
```

## How the main session reads it

- Classes in the game (`Assets/Game/Kit.cs`): Warrior, Knight, Assassin, Ranger and Supporter (med range), Mage and Healer (long range).
- "Base" dodge and block: every hero of the class has it; a skill may add its own on top and says so.
- Attack of a healer drives her healing.
- The fight lead picks the numbers behind low, med, high, very high, may rebalance them to fit the ideas, and shows the table.

## The owner's answers, word for word

```
ass can get interrupt by warrior so keep it that way. incase happen they can still fight instead of being hard countered
range need no dodge
need add defense calculation
penetration will penetration base number stat before those number calculate into final %
block = just a block animation. some have shield some not. we need to decide the animation or how it work per char
healer + support bypass rule and set damge to low for both unless stated otherwise
```

Read as:

- Assassin stays as written (medium defense, high attack). No rebalance.
- No dodge for ranged classes.
- Defense is a number that becomes a share of damage stopped; penetration cuts the number first. Tough classes and enemies carry defense.
- A block stops the hit and plays a block animation. Shield or not, the animation and how it works are decided per character, with the owner.
- Healer and Supporter: attack low. Healing is its own number (medium), so low attack does not weaken it.

## Settled (owner: "yes 5m and 8m, block takes no damage. lin add more on top")

- Range: med 5 m, long 8 m.
- A blocked hit does no damage.
- Lin's passive adds its dodge on top of the 10 percent base.

## Balance of 30 December 2026

The owner's order and its limits: `Teams/confirmed/balance.md`. How signature mechanics work was not changed (the twins and their true forms, freeze, parry, the star that draws enemies in).

### What changed

| Who | Before | Now |
|---|---|---|
| Lin | each hit: 12 % attack speed and 1 attack stack; the dome made her immune to crowd control | each hit: 20 % attack speed and no attack stack; no immunity; basic attacks 10 % stronger |
| Isveig | 30 % more damage of her own against frozen enemies; barrier of 10 % for herself; pull every 10 s, 18 damage | 3 defense stacks less for whoever freezes, 5 s; barrier of 15 % for every hero; pull every 7 s, 24 damage; ultimate ends with 50 instead of 40; basic attacks 15 % stronger |
| Severine | cut back 12 damage, 1 defense stack less; stance every 12 s for 3 s; drawn cut 45; barrier of 15 % for the team | cut back 16, 2 stacks less; stance every 10 s for 4 s; drawn cut 55; barrier of 25 %; basic attacks 20 % stronger |
| Lielle | 10 % health for each enemy she brings down; skill every 6 s | 15 %; every 5 s |
| Evamor | life steal 12 %; true forms 130 and 170 health; wings 3 s; barrier 20 % | life steal 8 %; 120 and 150 health; 2 s; 15 %; all basic attacks 20 % weaker |
| Nashira | Dark Star 20 damage | 18 |
| Knights | 190 health, attack .70, Steady Shield 2 stacks | 215 health, attack .80, 3 stacks |
| Mages | attack 1.45, no class passive | attack 1.40; 35 % more damage instead of 20 % against an element she beats |
| Assassins | 2.5 % critical damage gathered with each hit that is not critical | 5 % |
| Healers, supporters | attack .70 | .80 |
| Everybody | no elements | six elements, 20 % more or less damage (`Design/ELEMENTS.md`) |

The speed of walking and dashing was looked at and left alone: nobody wins or loses by it.

### Measured

All 21 teams of five out of the seven heroes, on AUTO, in chapters 4, 5, 7 and 8, a little under the level a player has there (`python -I Tools/sim/roster.py <store> 12 6`). The number is how much more often teams with her win than teams without her. Zero would be perfect.

| Hero | Before (672 fights, right to 8 points) | Now (1008 fights, right to 5 points) |
|---|---|---|
| Lin | +10 | +6 |
| Isveig | -19 | -3 |
| Severine | -14 | -7 |
| Lielle | -9 | -5 |
| Evamor | +13 | +2 |
| Nashira | +6 | +5 |
| Celestia | +13 | +3 |

The span from the best to the weakest went from 32 to 13 points. Mixed teams now win 84 % of these fights, before 72 %.

The starting team (four Lins and Celestia, AUTO, 48 fights each at the level of the chapter) wins chapter 2 in 98 %, 3 in 69, 4 in 54, 5 in 38, 6 in 62, 7 in 60 and 8 in 50 %. That is a little lower than before (`CHAPTERS.md`). Chapter 5 is its hardest on purpose: water beats Lin's fire there, and mixed teams win it in 77 % one level lower.

What was learned: more damage hardly helps a hero in the front (a quarter more for Isveig changed nothing that could be measured). What the whole team feels does.
