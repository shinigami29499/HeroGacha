# Lielle, the assassin

The owner's words and the settled rules: `Teams/confirmed/lielle.md`. Here: how they are built, and with which numbers. Code: `HeroLielle.cs` (her own part), `Wounds.cs` (bleed, silence, defense break, for everybody). Checked in the simulator only, not yet seen in Unity. She has no body of her own yet, so she borrows the common one and is not offered to the player.

## What she does

- **Attack 1:** thrust, thrust. **Attack 2:** slash, thrust. 10 and 12.8 damage before critical hits.
- **Skill** (every 6 s): she crouches 0.12 s, dashes at 16 m a second and comes out behind the target. Nothing can hit her on the way. Then one blow at the weak point: 50 damage, always critical, silence for 2 s, 1 bleed. Up to 6 m; the longest way took 0.53 s.
- **Ultimate** (charge 35 s since 29 December, when all ultimates became slower): she leaves her lock and stands behind the enemy with the smallest share of health. One blow: 150 damage, 1 bleed, always critical when that enemy fights from afar. She stays with this enemy afterwards.
- **Evade:** 25 % more chance to evade. After an evade 20 % faster attacks and movement for 6 s.
- **Bleed passive:** every second basic hit that lands adds 1 bleed. A hit on an enemy with 3 or more uses all of it up: at least the damage of her strongest basic attack, critical, defense broken.
- **Class passive:** 10 % more critical chance. Each hit that is not critical adds 2.5 % critical damage until the next critical hit.
- While one of the two great thrusts winds up she follows her target (at most 6 m a second). Without that, 1 of 12 skills and up to 2 of 6 ultimates hit the air, because the target walked on.

## Shared effects

| Effect | Rule |
|---|---|
| Bleed | 4 damage a second for each stack, 5 s, at most 5 stacks; a new stack restarts the time of all; never critical |
| Silence | 2 s without skill and ultimate; attacks and movement go on |
| Defense break | half the defense for 4 s |

Celestia's cleanse removes all three.

## Numbers changed from the starting values

| | start | now |
|---|---|---|
| Bleed, damage a second for each stack | 2 | 4 |
| Skill, cooldown | 8 s | 6 s |
| Ultimate, charge | 18 s | 15 s |
| Faster after an evade | 4 s | 6 s |
| Damage of skill and ultimate (nobody had given any) | 22 and 60, my own guess | 50 and 150 |

## Decided here, open to a no

- "The top of her attack range": damage has no random range in this game, so the hit that uses up bleed does at least the damage of her strongest basic attack.
- Enemies have no skills or ultimates today, so silence would do nothing to them. It therefore also stops the thrown star of enemies who fight by hand.
- Only giants and knights have defense (25). On them defense break is worth about 11 % more damage, on all others nothing.

## Against the other classes

`classes 32 400 <class>`: 32 fights of at most 400 s; the class takes the place of one Lin in the team of four Lins and Celestia. All classes except Warrior and Healer are drafts.

| Class | Past round 10 | Past round 11 | Past round 12 | Damage a second | Same, only while standing | Health lost a second | Falls in 100 rounds | On her feet |
|---|---|---|---|---|---|---|---|---|
| Warrior (Lin) | 100 % | 97 % | 28 % | 37.7 | 39.0 | 1.5 | 1 | 97 % |
| Mage | 97 % | 97 % | 22 % | 28.1 | 38.0 | 0.8 | 10 | 74 % |
| **Assassin (Lielle)** | 100 % | 94 % | 3 % | 19.3 | 33.4 | 3.3 | 11 | 58 % |
| Ranger | 100 % | 91 % | 0 % | 13.3 | 20.7 | 1.6 | 10 | 64 % |
| Supporter | 100 % | 81 % | 0 % | 3.8 | 6.9 | 3.3 | 12 | 55 % |
| Knight | 100 % | 41 % | 0 % | 11.3 | 14.5 | 3.6 | 7 | 78 % |
| Healer (a second one) | 100 % | 3 % | 0 % | 3.9 | 4.3 | 2.5 | 9 | 92 % |

How to read it: with 32 fights a share can be off by about 10 to 15 points, so 91, 94 and 97 % are the same. The numbers were chosen on these same fights. With the first numbers she had 14.8 damage a second and 75 % past round 11. She is clearly behind Lin: Lin hits harder and hardly ever falls. That comes from Lin's own protection; making Lielle stronger still would hide it.
