# Suyin: key poses (branch `claude/model-152-suyin-poses`)

Based on `claude/model-152-suyin-in`, with the builder's branch `claude/model-152-suyin` (`0b4ee39e`, the tipped hat) merged in. Pictures and numbers are in `D:/AnimeArt/HeroGacha/work/model-152-suyin-poses/`. Everything was made and checked in the simulator. Nobody has seen it in Unity yet.

- **1 January 2027, second part finished: hits, falls and the hand at the hat.** It is described in the next section. Nobody has seen this part in Unity yet.

## Second part: what is done to her, and the hand at the brim

`117a7dc0` (the hat that tips about the line of her eyes) is merged in.

- **Hit, pushed, staggered, stunned on her feet:** she gives way with the upper body and keeps the blade low in front of her. The left hand no longer swings through the brim.
- **Thrown up:** she rises with her legs together, draws the knees up at the top and lands in a crouch. The arms stay below the hat.
- **Knocked down:** she gives way, comes down on her hip and her left forearm, and lies propped up with the blade flat towards the enemy. She does not lie on the back of her head, so the brim stays out of the floor. She gets up low behind the blade.
- **Dizzy on the floor:** she tries to get up and sinks back; the sword stays flat.
- **Defeated:** she falls with the same poses and ends on her side. The sword leaves her hand on landing and lies flat beside her, pointing the way it pointed in her hand. She no longer uses the recorded fall, which was made without a hat.
- **The hand at the brim:** the hand comes from outside. Four fingers lie loosely bent on the straw and point to the crown, the thumb is under the rim, and the shoulder rises a little with the arm. The closed fist was not a fault between Unity and the simulator. The simulator showed the same fist from close by; the old code made a fist round the rim.
- **Three Crossings facing right, picture 81:** hand and forearm are free (they were 3.1 and 4.2 cm in her chest).

### Code

`SuyinMoves.cs` holds the poses. `Daze.cs` lets a hero bring her own falls (`Tumbles_`), `Fighter.cs` and `Reactions.cs` ask for the first picture of a push, a pull or a throw, and `LielleFighter.cs` chooses them for Suyin only. `RapierHand.cs` has the new hand at the brim, keeps the grip and the left hand out of her, and lifts the blade over the floor.

### Bone axes

These places were read for bone axes used without the rest pose: `RapierHand.cs` (brim, lips, grip, fingers, scabbard, body shapes), `Daze.cs` (head, face), `Fighter.cs` with the `Eyes` of `HeroDodge.cs` and the `Chin` of `NightFighter.cs`, `Poses.cs` (opening of the hands), `SuyinMoves.cs`, `LielleFighter.cs` and `HeroGourd.cs`. All of them go through the rest pose or use no bone axes. This was checked by reading, not in Unity.

### Checks

"Before" is `117a7dc0` with the same model.

| Check | Before | After |
| --- | --- | --- |
| `poise` | 50 runs, 19 WRONG | 50 runs, 2 WRONG |
| `coat who=suyin` | 3 WRONG | ok |
| `blade who=suyin` | 62 runs, 14 WRONG | 62 runs, 15 WRONG, the false alarms explained below |
| `gourd 3` | everything ok | identical |
| `attacks 4` | 0 WRONG | identical (she is not in this check) |

- **The check itself changed in three places.** The scabbard counted as part of her trunk and made false alarms. "Defeated" stopped at its first picture, so its old zeros mean nothing. The brim under the floor is new. The "before" of `poise` was measured with the changed check.
- **Worst numbers, before and after:** blade under the floor 33.5 cm, now 0.9. Blade in the hat 20.8, now 0. Hand in her body 15.0, now 2.3. Forearm 15.2, now 3.2. Grip 13.6, now 2.6. Brim under the floor 9.8, now not over the limit of 3 cm.
- **The rules did not change.** A temporary list of every hit of her attacks, and of her state and place in every picture after each kind of hit, is identical before and after: when she lies, when she is free again, and when she is called back to life. One thing differs: a dead Suyin now counts as `Downed` from her landing on, because she falls with the common fall code. I read the places that use `Downed` and found none that matters for a dead fighter.
- **No other hero changed.** 52 results are identical: `blade` of Lielle, `coat` of Solenne, and drawings of Lielle, Solenne, Isveig and Amarante with attacks, run, idle, hits, falls and defeat.
- **`blade`:** the one new line is "Attack 1 swapped 23, left": the empty hand is 15 cm ahead in picture 50, in the guard between two blows. The hand now goes round the edge of the hat, so it is further ahead in the first pictures of a blow than before (up to 53 cm instead of 40).

### What remains

- **Defeated facing right:** the blade is 0.9 cm under the floor in one picture. **Defeated facing left:** the left forearm is 3.2 cm in her body for three pictures; the limit is 3.
- **The scabbard goes into the floor when she lies on it:** 42 cm when she is defeated facing right, about 26 cm when she is knocked down facing left (39 cm before). It is fixed to the bone of the hips, so no pose can free it; turning her further brought only 8 cm. It would need a bone of its own, which is the builder's work.
- **When she is defeated facing left,** the scabbard stands up at a slant behind her, for the same reason.

### Look at in Unity

The hand at the brim from close by, both ways; the way of the hand from the hat into the first blow; getting up; the sword leaving her hand when she is defeated; and the scabbard when she lies.

# First part: stance, idle and blows

The numbers and remaining faults in this part are from before the second part.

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
