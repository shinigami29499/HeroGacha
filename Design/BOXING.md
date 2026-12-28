# Lin's fighting posture

The owner, 28 December 2026: "Lin posture in some move is bad. Plz go study some boxing motion then apply". Studied on 28 December 2026 against the poses of `claude/fight-lead` `ed83a10` (`Poses.cs` and `PosesSkills.cs` are the same on this branch). No game code changed yet.

The sources were read as search summaries, not as full pages, and no video was watched. "(judgement)" marks a rule no source confirmed.

## Her guard

The owner's picture: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`. Deep bent knees, feet staggered, back rounded, head low and forward, both fists in front of the face, lead fist a little higher and ahead, elbows low in front of the ribs. She is a serious lone warrior: no open hands, no flourishes, eyes on the enemy.

**The rear fist and the flame** (the fight lead asks for it beside the cheek): keep the owner's picture, both fists in front. Set the rear fist at jaw height, about a fist's width to its own side of the nose, never above the mouth. The flame then burns under the face and not over it.

## Rules

Each can be checked on a picture or a key pose. "Hand at the chin" means: the fist no lower than the chin and no farther from it than in the guard.

| No | Rule | Source |
| --- | --- | --- |
| G1 | Chin down, face to the enemy, also while striking | [1], [2] |
| G2 | Both hands up at the face; only a striking arm leaves it | [2], [3] |
| G3 | Elbows close to the ribs, under the fists | [1], [2] |
| G4 | Knees bent, rear heel off the floor, feet at least shoulder wide, weight on both | [1], [3] |
| F1 | A step: the foot on the side she goes to moves first (forwards the front one, backwards the rear one); feet never cross and never meet | [4], [5] |
| P1 | A blow comes from the floor through hip and shoulder: hips and chest turn into it, the heel of the driving foot lifts | [6], [7] |
| P2 | While one hand strikes, the other stays at the chin | [8], [9] |
| P3 | The striking hand goes home on the line it came, as fast, not lower than it started | [10], [11] |
| P4 | No wind up: a punch starts from the guard, the fist is not first pulled behind the shoulder or down to the hip | [12] (judgement for the measure) |
| P5 | The head stays behind the front knee | (judgement) |
| H1 | Hook: elbow bent about 90 degrees, level with the fist and the shoulder, never a straight arm | [8], [9] |
| B1 | Body hook: drop by the knees, load the hip of the striking side, short bent arm up under the ribs | [12], [13] |
| K1 | Roundhouse: up on the ball of the standing foot, its heel turned toward the enemy, hips turned over, shin to the target | [14], [15] |
| K2 | In a kick the hand opposite the kicking leg stays at the chin; the arm on the kicking side may swing down | [14]; the swinging arm [16] |
| K3 | Lean back only as far as the leg needs: chest at most about 30 degrees back at rib height | (judgement) |
| N1 | Flying knee: chin tucked, at least one hand up toward the enemy's head, hips driven forward | [17] (thin; hands are judgement) |
| D1 | Block: fists at cheek to brow, elbows tight, bend the knees and not the waist | [18], [19] |
| D2 | Slip, duck, pull back: small, by the knees, hands stay at the cheeks, eyes on the enemy | [20], [21] |
| S1 | Getting up: one hand on the floor, the other held out toward the enemy as guard | [22], [23] |

## What was looked at

- **Game view:** `D:\AnimeArt\HeroGacha\work\lin-attacks\unity-41707df\pictures` (commit `41707df`: stand, run, Attack 1 and 2, flying knee, evade, block, heavy hit, throw) and `unity-ee10b0f` (commit `ee10b0f`: the dome breaking). `Poses.cs`, `PosesSkills.cs`, `Hero.cs`, `Fighter.cs` and `Setup.cs` did not change since `41707df`.
- **Side and top view:** stick figures drawn from the key poses, `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-study\stick-*.png`. Body lengths are estimated, so read shapes from them, not centimetres. Unity has no side films.
- **Recordings:** `D:\AnimeArt\HeroGacha\work\lin-attacks\stick-recordings.png`.
- **Not seen in the game:** walk and footwork steps (read from `Footwork.cs`), the dome crouch itself (hidden behind the dome), Dragon Flame, light hit, belly hit, dizzy, pulled by the cyclone, victory, and the recordings for defeat, rest and the leap back.

## Faults, move by move

| Move | Judged from | What is wrong, against which rule | Fixed |
| --- | --- | --- | --- |
| Standing guard | film, stick | Close to the picture. Less deep, head less forward than it; rear fist in front of nose and mouth (guard note above) | Partly (posture pass in 1.4) |
| Walk, footwork | code only | The order of the steps does not follow the direction: going back the front foot can move first (F1) | No |
| Run | film, 3 of 8 directions | None found: guard held, head low. Legs run and are no boxing step, which is the owner's wish | Yes (1.4) |
| Dash to a target (crouch, low run, braking step) | film, stick | Both hands drop to hip height and trail behind, right before she strikes (G2) | No |
| Attack 1, blow 1: front hook | film, stick | Arm straight (H1); front hand first drawn back behind the hip (P4); rear hand flung back and low (P2); very wide lunge | No |
| Attack 1, blow 2: back hook | film, stick | Rear fist wound far back with high elbow (P4); arm almost straight at the hit (H1); front hand thrown behind (P2); very wide, rear knee nearly straight (G4) | No |
| Attack 1, blow 3: middle kick | film, stick | Both hands leave the face (K2); chest about 56 degrees back (K3); standing foot turned only part way (K1); hands already low in the chamber (G2) | No |
| Attack 2, blow 1: jab (recording) | film, recording | Goes under the chest; rear fist at chest height, not at the chin (P2); hand comes home low (P3) | No |
| Attack 2, blow 2: liver shot | film, stick | Rear hand first drops to the hip (P4, G2); arm nearly straight at the hit (B1) | No |
| Attack 2, blow 3: roundhouse (recording) | film, recording | No hand at the face: one arm stretched at the enemy, one at the waist (K2); chest far back (K3). Legs are fine | No |
| Counter after a block (wide punch) | film, stick | The same pose as Attack 1 blow 2, the same faults. A wide swing fits its crescent; the lost front hand does not (P2) | No |
| Counter after an evade | film, stick | Starts with the front hand at the hip (P4); ends high and long, not bent under the ribs as described (B1); rear leg nearly straight (G4) | No |
| Counters, chin | code only | The chin tuck holds only for plain blows (`strike.basic` in `Fighter.cs`); both counters lift the head (G1) | No |
| Flying knee | film, stick | Hands open in the wind up; both arms swung down behind at the hit, face bare (N1) | No |
| Block | film, stick | Nothing found: both fists at the face, elbows close (D1) | Nothing to fix |
| Evade, side step and slip | film, stick | Hands open and fall to the waist, arms spread in the slip (D2, G2) | No |
| Dome stance | stick, part of film | Rear arm trails low. It is the owner's own reference motion, so it stays | Nothing to fix |
| Ultimate, Dragon Flame | stick only | A ground slam, not boxing; no guard rule applies | Nothing to fix |
| Light and heavy hit | film (heavy), stick | Arms hang at once, also for a light hit (G2, judgement: a lone warrior keeps her hands up) | No |
| Dizzy, pushed, lying | film (lying), stick | Loose arms fit someone who cannot act | Nothing to fix |
| Getting up | film, stick | Hand posted and front hand forward are fine (S1); in the middle both hands are low and open | No |

Victory is not in the order's list and was not judged.

## Worst first, and what to change

"New pose" means a name of Lin's own: `hit6` and `hit9` also serve other heroes and enemies, `hit1` other heroes' blows and shots. The fight lead then sets `pose = "..."` on the strike in `Hero.cs`.

1. **Front hook.** `Poses.cs` / `PosesSkills.cs`: new pose `linhook` for `hit9`. Coil from the guard, elbow out and bent; hit with a bent arm across; rear fist at the jaw; step shorter.
2. **Back hand hook.** `PosesSkills.cs`: new pose `backhook` for Attack 1; `coverfist` stays for the counter (`Hits.cs` picks its mark by that name) and only gets the front hand back to the chin.
3. **Jab.** Replace the recording: new pose `leadjab` at chin height. The fight lead takes the cut `jab` off the strike (`Setup.cs`, `Hero.cs`).
4. **Middle kick.** `PosesSkills.cs`: new pose `linkick` for `hit6`: front hand at the chin, rear arm down across, chest about 30 back, standing heel to the enemy.
5. **Roundhouse.** Recording: correct on top (see below).
6. **Evade.** `HeroDodge.cs` (fight lead), poses `Lean`, `Past`, `Catch_`, `Duck_`, `By`: fists closed and at the cheeks.
7. **Dash.** `HeroRush.cs` `Coil_`, `Stop_` and a Lin pose in place of the common `Low_` of `Ranked.cs` (fight lead): guard held through the run.
8. **Liver shot.** `PosesSkills.cs` `liver`: rear hand stays high in the coil, the level drops by the knees; elbow bent at the hit.
9. **Counter after an evade.** `PosesSkills.cs` `evadeblow`: coil from the guard, fist ends under the ribs with bent arm.
10. **Flying knee.** New pose `linknee` for `hit7`: front hand reaching for the head, rear fist at the jaw.
11. **Guard.** `PosesSkills.cs` `Boxer`: a little lower, head farther forward, rear fist to the jaw. `Boxed` takes its hands, so the run changes with it.
12. **Chin in counters.** `Fighter.cs` (fight lead): tuck for all her blows by hand.
13. **Footwork order.** `Footwork.cs` (fight lead): the foot on the side of travel first.
14. **Getting up, light hit.** `Daze.cs` `Push` (hands up), and Lin's own light-hit pose in `Fighter.cs` (fight lead).

Every changed blow keeps its striking limb, times and damage, and must still reach: a bent arm reaches less than the straight ones of today, so check with `linc` and `play`.

## Recordings

| Recording | Seen as | Verdict |
| --- | --- | --- |
| Lead Jab (cut `jab`) | Attack 2, blow 1 | Replace with our pose: the low target is the movement itself |
| Roundhouse Kick (cut `roundhouse`) | Attack 2, blow 3 | Correct arms and chest on top, keep the legs. It needs a way in `Fighter.cs`; if that is too dear, replace with our own front-leg kick |
| Lin Fast Run | run | Keep: our pose already holds the upper body |

The other recordings are hidden under key poses or were not seen.

## Liver shot, a note

From her stance the rear hand lands on the enemy's left side; the liver is on the right. It reads as a deep body hook with the back hand, which is what the owner asked. Left as it is.

## Limits in `RunCheck.cs`

No limit there is against this study. They hold only the run; no check holds the stance or a blow to these rules. Changing `Boxer` moves what `fists over the upper chest` and `neck` measure, and `DomeCheck.cs` may follow her stance; check both after the change.

## Sources

1. https://pressbooks.cuny.edu/homefitness/chapter/basic-boxing-stance-and-guard/
2. https://expertboxing.com/the-perfect-boxing-stance
3. https://www.artofmanliness.com/health-fitness/fitness/boxing-basics-part-ii-stance-footwork/
4. https://www.titleboxing.com/news/fundamentals-of-footwork
5. https://blog.joinfightcamp.com/training/beginner-footwork-basics-tutorial-for-boxing-kickboxing/
6. https://pmc.ncbi.nlm.nih.gov/articles/PMC7739747
7. https://sites.nd.edu/biomechanics-in-the-wild/2021/04/06/punch-like-a-nerd-utilizing-biomechanics-in-boxing-form/
8. https://blog.joinfightcamp.com/training/how-to-throw-a-boxing-lead-hook-rear-hook/
9. https://www.onepeloton.com/blog/hook-punch
10. https://boxingnewsonline.net/features/fight-school-the-jab
11. https://onepeloton.com/blog/jab-boxing
12. https://evolve-mma.com/blog/how-to-set-up-and-land-a-perfect-liver-shot-in-boxing/
13. https://muay-thai-guy.com/liver-punch-knockout-technique.html
14. https://fairtexstore.com/en-nl/blogs/news/how-to-throw-a-thai-roundhouse-kick-breaking-down-the-technique
15. https://blog.joinfightcamp.com/training/5-common-mistakes-to-avoid-when-doing-a-roundhouse-kick/
16. https://www.muay-thai-guy.com/blog/muay-thai-roundhouse-kick
17. https://www.muay-thai-guy.com/blog/flying-knee
18. https://expertboxing.com/boxing-defense-techniques
19. https://evolve-mma.com/blog/the-complete-beginners-guide-to-boxing-defense/
20. https://blog.joinfightcamp.com/training/how-to-slip-punches-in-boxing-boxing-training/
21. https://www.artofmanliness.com/health-fitness/fitness/boxing-basics-part-iii-defense/
22. https://breakingmuscle.com/brazilian-jiu-jitsu-how-why-to-do-a-technical-stand-up/
23. https://www.grapplearts.com/tag/technical-standup
