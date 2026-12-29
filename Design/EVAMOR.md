# Evamor: one hero, two bodies

The rules of the hero as they are built, for version 1.27. The owner's words and the coordinator's additions stand in `Teams/confirmed/twins.md`; the names come from the Story lead. Code: `Assets/Game/HeroTwins.cs`. Checks: `evamor` and `twins` in the simulator.

State, 29 December 2026, afternoon: complete in code on `claude/evamor-join` and offered to the player (`Amounts.Evamor`, `Hero.OwnBodies`). Both have their own bodies (drafts of the Model lead), their own weapons and poses (Motion lead), a card with provisional pictures (Interface lead) and a board in the playground. She takes one place in the team, in column 2 or 3; Mor shares the column of Eva. Checks: `evamor`, `twins` (both also `armed`, with the real bodies), `spirit`, `yard`. She has never run in Unity: the Motion lead takes that turn.

## How she is built

- **One place in the team, two bodies.** Eva is a knight and Mor a ranger from the first moment, in everything that follows from the class: threat (8000 and 2000), defense, attack and reach.
- **Together** they are the supporter. Each has half of its health (60). They share the mana and the waiting time of the skill. A blow of either brings half the usual mana, because there are two of them.
- **Eva never leaves Mor.** She fights only enemies within 3.2 m of Mor and otherwise stands 1.1 m in front of her, towards the nearest enemy. **While Eva has nobody to fight, Mor steps up to 2.8 m from her own target**, so that the fight comes into Eva's reach; as soon as Eva fights, Mor shoots from afar again. Before this rule (29 December 2026) Eva had somebody to fight only 33 to 35 % of the time they were together, now 57 to 60 %. In place of a Lin, AUTO wins 65 % of chapter 5 and 67 % of chapter 8 with it (48 fights each, give or take 14), against 71 and 75 % before and 62 and 56 % for the usual team. Mor in turn does not go on while Eva is more than 2.4 m behind.
- **One falls:** the other takes the full health of her own class (Mor 120, Eva 190) with the same share of it and a quarter of it on top, and her own skills.
- **The hero is down** only when both are.

## Skills

| When | Name | What it does |
|---|---|---|
| Together, passive | In Her Shadow | A third of a blow at Mor goes to Eva if the enemy stands in Eva's reach, and a third of a blow at Eva goes to Mor if the enemy is within 5 m of her. It counts against the defense of the one who takes it and never brings her down |
| Together, skill, 8 s | Tipping Scale | For 6 s the whole team gets defense stacks if Eva has more health, attack stacks if Mor has more: 20 for a small lead, up to 35 at twice the share. Within 5 % of each other: 15 of both |
| Together, ultimate, 50 s | Full Circle | Both halves are set to their average, then each is healed by 25 %. The team gets 20 stacks of attack and of defense for 8 s |
| Passive | The Other Half | When one falls, the other gets back a quarter of her new full health, nobody can hurt her for 1.5 s, and she pushes back everybody near |
| Mor alone, skill, 8 s | Numbered Days | Marks up to 3 enemies within 7 m, those with the least health first. After 2 s the marks break for 30 damage each |
| Mor alone, ultimate, 45 s | Last Snow | A circle of 3.6 m where most enemies stand: 34 damage, rising to two and a half times that against an enemy with almost no health |
| Eva alone, skill, 9 s | Come and Try | All enemies within 6 m fight only her for 3 s. She has 40 defense stacks for that time |
| Eva alone, ultimate, 45 s | Sheltering Night | Knocks down everybody within 4.5 m for 30 damage. Every hero gets a shield of 10 % of the full health and 4 % more for each enemy hit, at most 30 %, for 8 s |

**Coming back.** If the fallen one is raised, both are together again, each with the share of the one who has more. If both were down, a revive raises both. Celestia raises a hero who is down before one half of Evamor, and she helps an ally below half health first as well.

**AUTO.** Tipping Scale as soon as it is ready and an enemy is near. Full Circle when one half is below 45 %, or against a crowd when both together are below 85 %.

## What differs from the first draft, and why

The first draft had Eva fall first in 13 of 14 changes, so nobody would have seen her alone. The aim is that neither form comes in less than a third of the changes.

1. **Nobody runs across the field to Eva while both stand.** Every enemy goes for a knight before anybody else, so all of them ran past the three Lins to a body with 60 health. Together they are a supporter and are treated as one. Whoever is already fighting close to the two still chooses Eva first, because of her threat. Enemies who strike from afar, and assassins, go for Mor first.
2. **In Her Shadow works both ways.** As first written it did almost nothing: most blows at Mor come from afar, where Eva cannot reach. Now each covers the other.
3. **Some numbers are higher.** With the first ones the team got 7.4 rounds far, with a Lin in that place 8.2. So: the skill is ready after 8 s instead of 10; its stacks go from 20 to 35 instead of 15 to 30, and 15 of both instead of 10; Full Circle heals 25 % instead of 20; and the one who is left gets a quarter of her health back.

## Measured

72 fights with three Lins, Evamor and Celestia, simulator:

- **Who is left:** Eva in 47 % of 132 changes, Mor in 53 %. The first change comes after about 90 s of fighting.
- **Rounds:** 7.9. With a Lin in that place 8.2, with Lielle 8.4. That is within what chance does in so few fights.
- **Again on 29 December, with the rules of 1.26:** 7.4 rounds (72 fights), with a Lin in that place 7.8 (48 fights). On her feet 72 % of the time, 15 % of the team's damage (Lin 26 %). She is a little weaker than Lin, as before; nothing was changed for it.
- **In the story, with the columns** (AUTO, 48 fights each, give or take 14; chapters 5 and 8): in place of a Lin 54 and 60 %, together with Lielle 65 and 75 %, four Lins 73 and 60 %. The differences are within what chance does in so few fights, so nothing was changed.
- **On her feet:** 72 % of the time, in one form or the other.
- **Distance between the two:** 1.4 m in the middle.

## Still open

- **Motion lead:** two bodies, the walk side by side, the poses. In the code the skills are called with the common raised arms, or without a pose (Tipping Scale, Numbered Days, Come and Try).
- **VFX lead:** the circle, black arrows, white sword and shield. The rules borrow old effects.
- **Interface lead:** one card for two bodies with a bar in two halves. `Hero.Team` holds six bodies then; Mor is always after the others. `Hero.Standing_` gives the one to show, `Hero.Twin` the other.
- **UI writer:** the texts of all eight skills. They are empty in `Kit.cs` (`Kit.EvaPair`, `MorPair`, `Eva`, `Mor`); the numbers have names in `HeroTwins.cs`, and I add them to the word list when the texts are there.
- **The old draft of the supporter** (War Song, Dragon Blessing) still stands under `Job.Supporter`, which now means Evamor. It goes with the clean-up of the draft classes.

## Their age

Since 29 December 2026 both sisters are older, about as tall as Lin (owner). The rules on this page stay as they are.
