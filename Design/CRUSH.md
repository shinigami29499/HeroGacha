# The crushing blow

Fight lead, 29 December 2026. Code: `Assets/Game/Crush.cs`. Words: `Design/HEAVY_ATTACK_WORDS.md` (UI writer). Look: VFX lead (`Areas.Kind.Break`, `Fx.Broken`, `Fx.Heavy`). Reason: `Design/REVIEW.md`, points 1 and 2.

## The rule

- One enemy lifts its weapon for 2.6 s. A magenta ring of 3 m shows whom it will hit.
- It takes 60 % of full health and knocks down; a giant's takes 85 %.
- Evade, block, the Fire Dome and barriers do not help. Sanctuary halves it. A hero who is casting an ultimate, or who is invulnerable, is spared.
- Any ultimate that hits the enemy interrupts it. Basic attacks, skills and stuns do not.
- An interrupted enemy is stunned for 1.5 s and takes 50 % more damage for 6 s. The hero who did it gets 60 mana.
- A hero whose ultimate the player taps goes for the enemy who is preparing the blow, if it is in reach. AUTO does not aim for it; it interrupts one only by chance.
- Never two at once. The first comes 4 s into a round, the next 7 s after the last one ended. The clock belongs to the fight, not to one enemy, so the beat stays the same however fast enemies fall. A giant always goes first.
- Who does it: warriors with at least 55 % of their health who have two heroes in reach (one is enough after 2 s of waiting), and giants.

Return to Light hits no enemy, so it does not interrupt.

## Why these numbers

Tried in the simulator with three ways of playing. *Never*: nobody touches the phone. *AUTO*. *Well*: a player who keeps one ultimate ready, taps it .6 s after a blow begins, and uses the others at once.

| | Never | AUTO | Well | Well before AUTO |
|---|---|---|---|---|
| Review's first numbers (45 %, every 9 s, +25 %, 30 mana), 12 fights | - | 11.9 | 13.2 | 1.3 |
| Chosen, the 24 fights it was chosen on | - | 10.8 | 13.2 | 2.4 |
| **Chosen, 96 new fights** | **6.6** | **10.7** | **12.8** | **2.0** |

The number is the round in which the team falls in the endless fight. Trust the last line: the fights a version was chosen on flatter it. Two smaller new sets of 24 gave 1.6 and 2.0, so the true distance is about 2, give or take .4.

More mana alone (60 or 100), mana for the whole team, or a longer weakness changed little. What counts is how much a landed blow costs.

The "well" player is a program with steady hands. How far a person gets is not measured.

## Check

`bash Tools/sim/run.sh blow 6` checks every rule. `bash Tools/sim/run.sh fights endless 24 all` makes the table.
