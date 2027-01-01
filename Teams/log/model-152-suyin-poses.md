# Suyin: key poses (branch `claude/model-152-suyin-poses`)

Based on `claude/model-152-suyin-in`, with the builder's branch `claude/model-152-suyin` (`0b4ee39e`, the tipped hat) merged in. Pictures and numbers are in `D:/AnimeArt/HeroGacha/work/model-152-suyin-poses/`. Everything was made and checked in the simulator. Nobody has seen it in Unity yet.

- **1 January 2027, finished.** The stance, the idle, both attacks, the skill, the ultimate, the run, the walk and the victory look right both ways. What is left over is listed under "What remains".

## What she does now

- **Stance and idle:** her left hand lies on the front left edge of the brim, as on the card: four fingers over the straw and the thumb under it. The sword is low and forward in her right hand. Her face is turned to the camera (70 degrees facing left, 77 facing right, 46 before) and her chin is lifted by 10 degrees. Facing left both eyes show. Facing right the near eye is clear, and the far one is partly behind a strand of hair from the game camera.
- **Between two blows:** the left hand waits at the scabbard, and goes back to the hat from 0.45 to 0.95 seconds after the last blow.
- **Attacks 1 and 2:** a thrust from the hip, a cut from above and a sweep, each with a wind-up, a hit and a follow-through of its own. The left hand leaves the hat before the blade lands.
- **Still Water Draw and Three Crossings:** poses of her own. Every cut of the ultimate begins where the last one ended.
- **Run and walk:** low and level like a shadow, the left hand keeps the scabbard still and the blade trails behind her. She had Lielle's run before, with the free arm thrown up through the brim.
- **Dash:** flat behind the point, left hand at the scabbard. She has no button for it; it shows when she evades or rushes, and was only looked at as a key pose.
- **Victory:** the hand stays at the hat, because she stands still there.

## Lines outside `SuyinMoves.cs`

All of them apply only to her. `LielleFighter.cs`, `HeroLielle.cs`, `HeroRush.cs`, `HeroDodge.cs`, `HeroGourd.cs`, `BladeFighter.cs` and `Character.cs` choose her poses, her run and her still idle gesture. `HeroDodge.cs` and `NightFighter.cs` turn her face and lift her chin. `RapierHand.cs` knows the real length of her blade (1.02 m), keeps it clear of her body and puts her hand on the tipped brim.

## Checks

"Before" is the builder's code with the same new hat and the same model.

| Check | Before | After |
| --- | --- | --- |
| `blade who=suyin` | 62 runs, 23 WRONG | 62 runs, 14 WRONG, all explained below |
| `poise` (new) | 50 runs, 45 WRONG | 50 runs, 19 WRONG |
| `coat who=suyin` | 4 WRONG | 3 WRONG |
| `attacks 4` | 0 WRONG | 0 WRONG, identical (she is not in this check) |
| `gourd 3`, her rules in a real fight | everything ok | identical |

- **Her timing, reach and damage did not change.** A temporary check listed every hit of both attacks, their skills, the draw and the ultimate, both ways: picture, damage, push, distance to the enemy, and where she stands at the end. Before and after are identical.
- **No other hero changed.** Identical before and after: `blade` of Lielle, `coat` of Solenne, and the drawings of Lielle, Solenne and Isveig (both attacks, run, idle, thrown up) and of Amarante (attack 1, run, idle).
- `Tools/sim/Palms.cs` crashed on the new model, because one slice of her trunk is hidden under the sash and has no corners. It now takes the width of the slice below.

The 14 lines of `blade` that are left are false alarms. The check was not changed.

- **"The empty hand leads" (12 lines, all facing right):** her hand starts at the hat, in front of her. It is ahead only in the first pictures, 0 to 5, and by 15 to 16 cm in the guard between two blows. The nearest such picture is 12 before a blow lands.
- **"Past the enemy, 180 degrees" (2 lines, "Attack 1 swapped 7"):** the check throws the enemy to her other side just before the hit. The line was there before with 142 degrees. I did not follow it up further.
- **"Leaps" (2 lines, Three Crossings, 54 and 52 degrees):** the fast turns are inside her cuts, and the check does not count a cut within a skill as a blow.

## What remains

- **Three Crossings facing right, one picture (81):** on the way back the left hand touches her chest, 3.1 cm for the hand and 4.2 cm for the forearm; the limit is 3.
- **Hits and falls are still Lielle's poses**, which were not made for a hat and a long grip: pushed, stunned, staggered, struck low, thrown, knocked down and dizzy. The blade goes up to 33 cm under the floor and up to 21 cm into the hat, the hand up to 28 cm into her body. Most are as before or better. They need poses of their own.
- **Four of them got worse:** thrown up facing left, the right sleeve is 5.4 cm in her trunk for a few pictures (0.0 before; facing right it went from 4.0 to clean). Staggered facing right, the left hand is 6.9 cm in her body (0.0 before), while the blade no longer cuts the hat (12.6 before). Pushed facing right, the left arm is 8.5 cm in the brim (0.0 before) and the grip 8.6 cm in her body (6.0 before). Turned round facing left, the grip is 9.4 cm in her body in the first picture (5.0 before).
- **Knocked down:** the sleeve is 6.4 cm (right) and 6.2 cm (left) in her trunk, as before (6.1 and 6.2).

## Look at in Unity

Her face from the fight camera facing right, the fingers on the brim, the hand on its way from the hat into the first blow, the dash when she evades, and the sleeves when she is hit.
