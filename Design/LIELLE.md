# Lielle, the assassin

The owner's words and the settled rules: `Teams/confirmed/lielle.md`. Here: how they are built, and with which numbers. Code: `HeroLielle.cs` (her own part), `Wounds.cs` (bleed, silence, defense break, for everybody). Checked in the simulator only, not yet seen in Unity. She has no body of her own yet, so she borrows the common one and is not offered to the player.

## What she does

- **Attack 1:** thrust, thrust. **Attack 2:** slash, thrust. 10 and 12.8 damage before critical hits.
- **Skill** (every 6 s): she crouches 0.12 s, dashes at 16 m a second and comes out behind the target. Nothing can hit her on the way. Then one blow at the weak point: 50 damage, always critical, silence for 2 s, 1 bleed. Up to 6 m; the longest way took 0.53 s.
- **Ultimate** (charge 35 s since 29 December, when all ultimates became slower): she leaves her lock, stands behind the enemy with the smallest share of health and dashes through it to the other side (30 December 2026), the blow landing as she passes. The water of this one leaves nothing on the floor. One blow: 150 damage, 1 bleed, always critical when that enemy fights from afar. She stays with this enemy afterwards.
- **Evade:** 25 % more chance to evade. After an evade 20 % faster attacks and movement for 6 s.
- **Bleed passive:** every second basic hit that lands adds 1 bleed. A hit on an enemy with 3 or more uses all of it up: at least the damage of her strongest basic attack, critical, defense broken.
- **Class passive:** 10 % more critical chance. Each hit that is not critical adds 5 % critical damage (2.5 % before 30 December) until the next critical hit.
- **An enemy brought down** (29 December, for 1.26): her skill is ready 3 s sooner and she gets 15 % of her health back (10 % before 30 December), also when bleed does it. Decided by the fight lead after the coordinator's wish that she stands longer.
- While one of the two great thrusts winds up she follows her target (at most 6 m a second). Without that, 1 of 12 skills and up to 2 of 6 ultimates hit the air, because the target walked on.
- If that enemy falls to somebody else before her blow lands, she goes on to the next one: with the ultimate to whoever now has the smallest share of health, with the skill to the nearest within 6 m. If nobody is left, her mana comes back and her skill is ready again. Without that, 12 of 100 ultimates were spent for nothing (`spent 24`, 29 December 2026).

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

## Standing longer (29 December, for 1.26)

Slower ultimates and the crushing blow made her fall most often of all. `why 32 Assassin` shows what brings her down: she loses as much health a second as Lin (3.8), but gets back only 2.3 where Lin gets 3.1, and from round 5 on warriors take more than half of her health within 3 s.

| `classes` | Rounds | Falls a minute on her feet | On her feet | Damage a second |
|---|---|---|---|---|
| before (64 fights) | 8.5 | 0.98 | 56 % | 17.6 |
| half the cooldown back (32) | 9.1 | 0.88 | 49 % | 16.9 |
| half the cooldown and 1 s untouchable (32) | 9.0 | 0.77 | 57 % | 20.9 |
| half the cooldown and 5 % health (64) | 8.7 | 0.77 | 60 % | 21.2 |
| **3 s of the cooldown and 10 % health (96), built** | 8.9 | 0.76 | 63 % | 23.2 |
| Lin, for comparison (64) | 9.1 | 0.38 | 80 % | 26.6 |

The others on the same day (32 fights, knight before this change): Mage 9.5, Healer 9.3, Ranger 8.9, Supporter 8.6, Knight 8.2 rounds. Differences of about 0.3 rounds are chance. Her health stays that of the class.

## Against the other classes, 28 December (before the slower ultimates)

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

## In the fight since 29 December 2026

- Her two basic attacks reach 1.2 m, to the point of the blade.
- During Stab and Execute she neither dodges nor blocks on her own. She used to dodge out of her own thrust, and the skill was wasted.
- `LielleMoves.OwnBody` brings her into the game: body, page, drawing and place in the team. It stays off until she has been seen in Unity and the design lead has said yes.
