# Amarante: poses for the long two-handed sword (branch `claude/model-152-amarante-poses`)

Based on `claude/model-152-amarante-in` at `a3046497`. Pictures and numbers are in `D:/AnimeArt/HeroGacha/work/model-152-amarante-poses/`: `before-*.png` and `katana-before.txt` from the base, `final-*.png` and `katana-after.txt` from this branch. In every `final` sheet the upper half faces right and the lower half faces left; in each pair of rows the game camera is above and the side view below.

- **1 January 2027, second round, finished: her left hand.** `SWORD=long katana` now also measures the left hand: 50 runs, 0 WRONG, and 0 WRONG with `CRIT=1`. Before the mending the same check gave 46 WRONG (`hands-before.txt`). Details under "The left hand".
- **1 January 2027, first round, finished.** `SWORD=long katana`: 50 runs, 0 WRONG (before: 10), and 0 WRONG with `CRIT=1`. `keys`: 0 WRONG. `attacks 4`: 0 WRONG. `coat who=amarante`: ok. The game code compiles.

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

## The left hand

In Attack 1 to the left her free left hand went through her belly, and the gold wrist guard came out at the front of the sash. The check did not measure hands. It does now.

- **The measure** (`Tools/sim/Palms.cs`): how deep the left hand with fingers, wrist guard and cuff end, and the left forearm, are in trunk, head and legs, in every picture of every move, both ways. The wide sleeve is cloth and is not counted.
- **The limit** is 3 cm (`Lying` in `Katana.cs`). A hand that lies against her presses that far into sash and cloth; deeper than that it is in her body.
- **Before the mending** it found the reported fault (Attack 1 to the left: hand 9.3 cm, forearm 12.5 cm in the belly) and the same fault almost everywhere: Victory 14.0, Clean Cut to the left 13.6, Third Lesson to the left 13.1, several of the recorded falls 12 to 14 cm.
- **Now** the deepest place of all is 2.3 cm. In Attack 1 it is 1.8 cm to the right and 1.3 cm to the left.
- **How:** `RapierHand.cs` keeps hand, wrist guard and forearm outside her and bends the elbow outwards. If a hand on the grip would go into her, the sword and both hands move out together. The left fist slides along the long grip where the arm is too short for its old place.
- **The grip:** the left hand no longer lets go by accident in any picture. It is free only where the pose wants it: in the thrust, in victory (on the hip), in the walk (it swings) and when she is thrown.
- **The overhead blow** of Attack 1 and 2 was given a new wind-up. Her fists are before her brow and not before her eyes when the game looks at her from the side.
- All of this acts only for the long sword. Times, damage and the reach in the rules are unchanged. At the moment of a hit the point of her sword lies at most about 4 cm from where it was.

## Limits

No limit of the check was loosened. New ones: the grip at most 5 cm in her body, as the blade; 25 degrees from the pose at rest; the left hand and forearm at most 3 cm in her body; any pose that asks for a scabbard is WRONG.

Close to a limit: Attack 2 to the right, blade 5.0 cm in her body for one picture (the eighth, between dash and wind-up, behind her back); to the left the blade turns 74 degrees in that picture (limit 75). Clean Cut to the left 4.7 cm for one picture while the blade goes back.

### Open: the right hand

The check prints the right hand and does not judge it. In the recorded falls (stun, knocked down, thrown) it goes up to 13.5 cm into her belly, in Attack 2 to the left 6.5 cm into the chest, in Attack 2 to the right 5.3 cm into the belly, in Third Lesson to the right 4.5 cm into the chest. In the falls it was so before this branch touched the hands. It was not part of this task and is not mended.

## Other heroes

Compared again after the second round with `c8129ba9`. The simulator writes the same bones, picture by picture, for warrior, assassin, frost, guard and wanderer. `blade`, `great`, `attacks 2` and `lielle 2` print the same lines, and `strikes` differs only in her own. `classes 4 120 all` printed the same results in the first round and was not run again. Healer, mage, ranger and supporter were not compared picture by picture: `film` breaks off for the healer, on the base too, and I did not try the other three.

## Not checked

Her idle gesture is in no sheet, because `draw` ends before it begins; only `straight` has measured it. No strips were drawn of the leads, thrown away, the push and the steps; `katana` has measured them. The second round was not seen in Unity: no film, no cloth and hair with the real materials, no effects on the new arcs, no camera of the ultimate. The fall when she is defeated is judged only by Unity.
