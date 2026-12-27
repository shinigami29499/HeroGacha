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

## Open, asked to the owner

1. Range distances were left empty. Proposed: med 5 m, long 8 m (today 7 to 7.4 m for all).
2. Lin dodges 40 percent today. Is the 10 percent base her whole dodge, or does her passive add to it?
3. Med range has no special. Meant so?
