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
