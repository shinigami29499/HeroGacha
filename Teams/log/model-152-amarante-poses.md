# Amarante: poses for the long two-handed sword (branch `claude/model-152-amarante-poses`)

Based on `claude/model-152-amarante-in` at `a3046497`. Pictures and numbers are in `D:/AnimeArt/HeroGacha/work/model-152-amarante-poses/`: `before-*.png` and `katana-before.txt` from the base, `final-*.png` and `katana-after.txt` from this branch. In every `final` sheet the upper half faces right and the lower half faces left; in each pair of rows the game camera is above and the side view below.

- **1 January 2027, finished.** `SWORD=long katana`: 50 runs, 0 WRONG (before: 10), and 0 WRONG with `CRIT=1`. `keys`: 0 WRONG. `attacks 4`: 0 WRONG. `coat who=amarante`: ok. The game code compiles.

## What she does now

- **Guard:** both hands on the grip, the point low and on the enemy. Near an enemy she holds the blade upright beside her face, because a knight raises the guard there.
- **Attack 1 and 2:** from behind the right shoulder down and across; from low behind the left hip rising; from above straight down; the thrust from the hip. Each goes on past the hit until the weight of the blade is spent, then home into the guard.
- **Third Lesson:** crouched with the blade laid back over the right shoulder, then one flat cut all the way round her.
- **Clean Cut:** she lifts the blade upright, sinks, lays it back beside her right hip and is still; then the great level cut through the line and past it. No scabbard anywhere.
- **Run, walk, dash:** the blade trails low behind her right hip. In the walk the left arm swings, in the run both hands are on the grip.
- **Idle gesture, victory, struck, folded, parry, the cut back, her skill:** new poses with the long grip beside her body and not before her face.

## Faults found on the way

- The long grip ran up to 9.6 cm through her belly in most of the old poses. The check did not measure it. It does now, and `RapierHand.cs` moves the hand out where a mixture of two poses would still do it.
- Facing left she did not take her guard at all when she came to rest: the blade stood up to her right and the left hand hung free, 82 degrees from the pose. The same happened facing right after a victory. The cause was the long way round in `RapierHand.Swung`, which did not end where it should when a pose counts for a hair less than all. Put right for the long sword. The check now calls a blade WRONG that rests more than 25 degrees from where the pose asks.
  - The rapier of Lielle uses the same lines. I left them alone, because other heroes had to stay as they are; somebody should look whether she has the same fault.
- A critical blow threw her own follow through away (`Poses.Hard`), so the blade stopped dead at the hit. A blow can now say that it has one of its own (`Blow.own`), and only hers do.

- She leaned to the side while she stood (`straight`: line 5.1, chest 6.4 degrees, limit 3; before this branch 4.3 and 6.1). It came from the bow in her idle gesture. She now sinks with a straight back, in the gesture and in the upright guard, and her line in `straight` is no longer WRONG. The other 9 WRONG of that check belong to other heroes and were there before.

## Limits

No limit of the check was loosened. New ones: the grip at most 5 cm in her body, as the blade; 25 degrees from the pose at rest; any pose that asks for a scabbard is WRONG.

Close to a limit: Attack 2 to the right, blade 5.0 cm in her body for one picture (the eighth, between dash and wind-up, behind her back); to the left the blade turns 74 degrees in that picture (limit 75). Clean Cut to the left 4.7 cm for one picture while the blade goes back.

## Other heroes

The simulator writes the same bones, picture by picture, for warrior, assassin, frost, guard and wanderer as on the base. `blade`, `great`, `attacks 2` and `lielle 2` print the same lines, `classes 4 120 all` prints the same results for every class, and `strikes` differs only in her own lines. Healer, mage, ranger and supporter were not compared picture by picture: `film` breaks off for the healer, on the base too, and I did not try the other three. These comparisons were made before the last change, which touches only `AmaranteMoves.cs` and her own idle gesture in `Character.cs`.

## Not checked

Her idle gesture is in no sheet, because `draw` ends before it begins; only `straight` has measured it. No strips were drawn of the leads, thrown away, the push and the steps; `katana` has measured them. Nothing was seen in Unity: no film, no cloth and hair with the real materials, no effects on the new arcs, no camera of the ultimate. The fall when she is defeated is judged only by Unity.
