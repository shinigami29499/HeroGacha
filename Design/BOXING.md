# Lin's fighting posture

The owner, 28 December 2026: "Lin posture in some move is bad. Plz go study some boxing motion then apply". Studied on 28 December 2026 against the poses of `claude/fight-lead` `ed83a10` (`Poses.cs` and `PosesSkills.cs` are the same on this branch). The faults below are those of that commit. Mended since, in `PosesSkills.cs` only: see the column "Fixed" and "For the fight team".

The sources were read as search summaries, not as full pages, and no video was watched. "(judgement)" marks a rule no source confirmed.

## Her guard

The owner's picture: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`. Deep bent knees, feet staggered, back rounded, head low and forward, both fists in front of the face, lead fist a little higher and ahead, elbows low in front of the ribs. She is a serious lone warrior: no open hands, no flourishes, eyes on the enemy.

**At the face again (owner, 28 December 2026, evening: "lin need posture fix", passed on by the coordinator with the picture above as the measure).** This replaces the lowered guard of the same day ("two hand lowering guard a bit"). `Boxer`: lead fist about eye height just before the face, rear fist at the chin, back more rounded (chest 46, pelvis 17), knees deeper (hips .71), chin further down (`Tucked` 24). `LinReel` and `LinFold` came up with it, and `Raised` too, so that a block is still higher than the guard. She holds it while standing, stepping in the stance and between blows. The run keeps its swinging arms (owner: "Walk and run motion of lin shouldnt have her hand raise guard"), but bends further forward with the chin down (`Fighter.Bent`). Seen in Unity on 28 December from both sides, beside the picture. **After that the rear fist, the one nearer to us, went about a fist width forward and down to the chin** (design lead: its forearm guard covered mouth and chin; `rear` .72, 0, .10, before .47, .13, .06). That last change is measured in the simulator (`guard`), not yet seen in Unity.

**The triangle (owner, 29 December 2026: "triangle hand better").** This replaces the numbers above. The rear fist had gone so far forward that its forearm lay across the chest. Now the shoulders turn less (34 degrees), the rear fist is at the chin, the front one a little ahead at eye height, and the forearms close to a triangle as in the picture. The rear forearm guard stays clear of the mouth. Numbers: `Boxer` in `PosesSkills.cs`.

**Chin level (owner, 28 December 2026, later the same evening: the head looks weird when a hero faces an enemy sideways; passed on by the design lead).** `Tucked` 24 -> 0. The slanted camera sees only hair when the head is lowered. The back stays as bent as in the picture, the head is held up from it. This beats rule G1 (chin down) and the older notes below on the tuck. Not chin up either: the owner turned a head raised to the camera down twice (START.md). Check: `bash Tools/sim/run.sh chin`.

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
| S1 | Getting up: one hand on the floor, the other rests on the lead knee; no guard until upright | owner, 28 December 2026 |

## Kicks and the flying knee

The owner, 28 December 2026: "Lin need better flying knee / Airborn need better motion / Lin attack 2 convert to 2 kick 1 punch chain instead of current / Change current kick to be more like karate round house kick for attack 1. Do some research on it". This replaces the third blow of Attack 1 and blows 2 and 3 of Attack 2 in the tables below. The pages were read in full; only the technique was taken, no picture and no recording. Rule K3 (chest at most 30 degrees back) still holds.

| Move, pose | How it goes | Source |
| --- | --- | --- |
| Karate roundhouse, `linkick` (Attack 1, blow 3) | The knee comes up forward and to the side first; the standing foot turns, at the hit its heel points at the enemy; the hips roll over, the shin snaps out nearly level and comes back through the bent knee | [24], [25] |
| Low kick with the back leg, `linlow` (Attack 2, blow 2) | Small step out, hips and shoulders turn together, standing leg a little bent, the shin comes down into the thigh; the arm on the kicking side swings back | [26], [27] |
| Side thrust kick with the front leg, `linside` (Attack 2, blow 3) | Knee up, hips turned side on, the heel is thrust straight out and pulled back the same way | (judgement) |
| Flying knee, `linknee` | Both knees bend, she pushes off, the hips go forward, the knee lands at the top of the jump, she comes down softly on bent legs | [28], [29] |

Not said by any page, so our judgement: how high the heel is while the knee is up, the lean of the chest, what the other leg does in the jump, and how a thrown body moves. A spinning kick is out (owner, 26 December 2026).

**In the air.** A thrown body: the hips lead, the back arches, head, arms and legs come late, back and shoulders land first and the legs drop after (`Hurled`, `Arched`, `Topples` in `Daze.cs`). A launched one is lifted by the chest, hangs, and lands on its feet with giving knees (`Lifted`, `Floats`, `Falls` in `Poses.cs`).

**Block.** The owner, 28 December 2026: "Lin block posture is same with combat. She should raise hand to block the attack if it is triggered as default block". `Raised`: upright forearms close together before chin and face, fists no higher than the brow; `RaisedLow` against a low blow. Each has a jolt. Without a counter the arms stay up 0.18 s longer; that is only a look.

## What was looked at

- **Game view:** `D:\AnimeArt\HeroGacha\work\lin-attacks\unity-41707df\pictures` (commit `41707df`: stand, run, Attack 1 and 2, flying knee, evade, block, heavy hit, throw) and `unity-ee10b0f` (commit `ee10b0f`: the dome breaking). `Poses.cs`, `PosesSkills.cs`, `Hero.cs`, `Fighter.cs` and `Setup.cs` did not change since `41707df`.
- **Side and top view:** stick figures drawn from the key poses, `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-study\stick-*.png`. Body lengths are estimated, so read shapes from them, not centimetres. Unity has no side films.
- **Recordings:** `D:\AnimeArt\HeroGacha\work\lin-attacks\stick-recordings.png`.
- **Not seen in the game:** walk and footwork steps (read from `Footwork.cs`), the dome crouch itself (hidden behind the dome), Dragon Flame, light hit, belly hit, dizzy, pulled by the cyclone, victory, and the recordings for defeat, rest and the leap back.

## Faults, move by move

The column "Fixed" was brought up to date on 28 December 2026 from the Unity pictures of `7705b57` (`D:\AnimeArt\HeroGacha\work\lin-attacks\unity-7705b57`). The other columns tell how it was before.

| Move | Judged from | What is wrong, against which rule | Fixed |
| --- | --- | --- | --- |
| Standing guard | film, stick | Close to the picture. Less deep, head less forward than it; rear fist in front of nose and mouth (guard note above) | Yes (lower, rear fist at the jaw) |
| Walk, footwork | code only | The order of the steps does not follow the direction: going back the front foot can move first (F1) | Yes, built; not filmed |
| Run | film, 3 of 8 directions | None found: guard held, head low. Legs run and are no boxing step, which is the owner's wish | Yes (1.4) |
| Dash to a target (crouch, low run, braking step) | film, stick | Both hands drop to hip height and trail behind, right before she strikes (G2) | Yes |
| Attack 1, blow 1: front hook | film, stick | Arm straight (H1); front hand first drawn back behind the hip (P4); rear hand flung back and low (P2); very wide lunge | Yes, own pose `linhook` |
| Attack 1, blow 2: back hook | film, stick | Rear fist wound far back with high elbow (P4); arm almost straight at the hit (H1); front hand thrown behind (P2); very wide, rear knee nearly straight (G4) | Yes, own pose `backhook` |
| Attack 1, blow 3: middle kick | film, stick | Both hands leave the face (K2); chest about 56 degrees back (K3); standing foot turned only part way (K1); hands already low in the chamber (G2) | Yes, own pose `linkick` |
| Attack 2, blow 1: jab (recording) | film, recording | Goes under the chest; rear fist at chest height, not at the chin (P2); hand comes home low (P3) | Yes, own pose `leadjab` |
| Attack 2, blow 2: liver shot | film, stick | Rear hand first drops to the hip (P4, G2); arm nearly straight at the hit (B1) | Yes |
| Attack 2, blow 3: roundhouse (recording) | film, recording | No hand at the face: one arm stretched at the enemy, one at the waist (K2); chest far back (K3). Legs are fine | Yes, own pose `linround` |
| Counter after a block (wide punch) | film, stick | The same pose as Attack 1 blow 2, the same faults. A wide swing fits its crescent; the lost front hand does not (P2) | Yes (front hand stays at the chin; the wide swing stays) |
| Counter after an evade | film, stick | Starts with the front hand at the hip (P4); ends high and long, not bent under the ribs as described (B1); rear leg nearly straight (G4) | Yes |
| Counters, chin | code only | The chin tuck holds only for plain blows (`strike.basic` in `Fighter.cs`); both counters lift the head (G1) | Yes |
| Flying knee | film, stick | Hands open in the wind up; both arms swung down behind at the hit, face bare (N1) | Yes, own pose `linknee` |
| Block | film, stick | Nothing found: both fists at the face, elbows close (D1) | Nothing to fix |
| Evade, side step and slip | film, stick | Hands open and fall to the waist, arms spread in the slip (D2, G2) | Yes |
| Dome stance | stick, part of film | Rear arm trails low. It is the owner's own reference motion, so it stays | Nothing to fix |
| Ultimate, Dragon Flame | stick only | A ground slam, not boxing; no guard rule applies | Nothing to fix |
| Light and heavy hit | film (heavy), stick | Arms hang at once, also for a light hit (G2, judgement: a lone warrior keeps her hands up) | Light hit: yes, built, not filmed. Heavy hit: arms still drop, she is stunned |
| Dizzy, pushed, lying | film (lying), stick | Loose arms fit someone who cannot act | Nothing to fix |
| Getting up | film, stick | Hand posted and front hand forward are fine (S1); in the middle both hands are low and open | Yes |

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
| Roundhouse Kick (cut `roundhouse`) | Attack 2, blow 3 | Replace with our own front-leg middle kick (`linround`), as with the jab (design lead). No new way to lay arms over a recording is needed |
| Lin Fast Run | run | Keep: our pose already holds the upper body |

The other recordings are hidden under key poses or were not seen.

## Liver shot, a note

From her stance the rear hand lands on the enemy's left side; the liver is on the right. It reads as a deep body hook with the back hand, which is what the owner asked. Left as it is.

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
24. https://en.wikipedia.org/wiki/Mawashi_geri
25. https://www.flashmavi.com/learn/mawashi-geri-karate
26. https://glorykickboxing.com/news/the-art-of-low-kicks
27. https://rajadamnern.com/blog/low-kick-boxing-techniques/
28. https://www.muay-thai-guy.com/blog/flying-knee
29. https://evolve-university.com/blog/how-to-land-a-flying-knee-in-muay-thai/

## For the fight team

All values below were solved on Lin's skeleton in the headless build, not seen in the game. Stick figures: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-study\` (`mend-*.png` before and after, `block-stance.png`, `for-fight-team.png`).

### New pose names (in `PosesSkills.cs`, ready to wire)

| Strike in `Hero.cs` | Today | Set | Reach now → new, m |
| --- | --- | --- | --- |
| Attack 1, blow 1 | `("hit9", null)` | pose `"linhook"` | 0.60 → 0.63 |
| Attack 1, blow 2 | `("hit2", "coverfist")` | pose `"backhook"` | 0.61 → 0.62 |
| Attack 1, blow 3 | `("hit6", null)` | pose `"linkick"` | 0.57 → 0.61 |
| Attack 2, blow 1 | `("jab", "hit1")`, cut recording | `("hit1", "leadjab")` | 0.57 → 0.74 |
| Attack 2, blow 3 | `("roundhouse", "hit6")`, cut recording | `("hit6", "linround")` | 0.71 → 0.69 |
| `Flying`, the warrior's only | `hit7`, no pose | pose `"linknee"` | 0.37 → 0.37 |

- `Hits.cs`, `Shape`: a basic blow is marked as swung by `s.pose == "coverfist"`. Attack 1 blow 2 takes `"backhook"`, so add that name, or it loses the swung mark.
- `Fighter.Reach(Strike)` measures by the strike's **name**, not its pose, so the step in front of a blow keeps today's length. That is harmless except for `linround` under the name `hit6`: she would step 12 cm too close. Set `far = .69f` on that strike, or let `Reach` ask `pose ?? name`.
- A cut recording hides key poses, so the jab and the roundhouse show only once the strike no longer names the cut.
- Times, damage, hit beats, striking limb and side are as before. Attack 1 and Attack 2 stay equal.

### Block stance

- `Poses.LinBlock`, `Poses.LinBlocked(Pose run)` (Lin and the enemy warriors), `Poses.ShieldBlock`, `Poses.ShieldBlocked(Pose run)` (knight). Neither function keeps a memory.
- Take from them: `lead`, `rear`, `leadElbow`, `rearElbow`, `chest`, and `twist` from the two standing poses. `LinBlocked` also carries the hips of her guarded run (`Boxed`).
- The hands of the running ones were solved for a run's square shoulders. Laying the standing hands over a run, or the running hands over the stance, puts the fists apart.
- `Pose` has no head: keep the chin tuck (`Fighter.cs`, 20 degrees) on while the stance is up.
- The knight and the enemy warriors have other bodies than Lin; their hands were solved on hers.

### Guard hands outside the design files

Hands as `(x, y, z)`; take `leadElbow (.25, -1, .15)` and `rearElbow (.30, -1, .02)` with them, and set `open = 0`. Everything else of each pose stays.

| File | Pose | `lead` | `rear` |
| --- | --- | --- | --- |
| `HeroDodge.cs` | `Lean` | .17, .01, .01 | .31, .17, .43 |
| `HeroDodge.cs` | `Past` | .19, .09, -.08 | .36, .14, .46 |
| `HeroDodge.cs` | `Catch_` | .37, .20, -.03 | .46, .04, .21 |
| `HeroDodge.cs` | `Duck_` | .35, .21, -.09 | .50, .02, .33 |
| `HeroDodge.cs` | `By` | .16, .06, -.09 | .32, .19, .34 |
| `HeroRush.cs` | `Coil_` | .48, .17, .05 | .47, .00, .19 |
| `HeroRush.cs` | `Stop_` | .33, .16, .04 | .40, .11, .20 |
| `Ranked.cs` | a `Low_` of Lin's own (the common one stays) | .50, .20, -.02 | .53, -.12, .27 |
| `Daze.cs` | `Push` | .58, .13, .07 | stays: that hand is on the floor, with its elbow |

A light hit (her hands stay up, two new poses, used instead of `Reel` and `Fold` for a light hit only): each is `hip (-.14, .76)`, `turn = 52`, `twist = 52`, feet `(.42, 0, 0)` and `(-.46, 0, .10)`, `rearHeel = 20`, knees `(1, 0, .22)` and `(.35, 0, 1)`, elbows as above.

| Pose | `pelvis`, `chest` | `lead` | `rear` |
| --- | --- | --- | --- |
| `LinReel` (face) | -6, -6 | .28, .13, .04 | .35, .14, .21 |
| `LinFold` (belly) | 22, 50 | .56, .17, .03 | .51, -.13, .21 |

### Not poses

- **Chin in counters.** `Fighter.cs` tucks only while `move == null || strike.basic`. Add the two counters: `strike.pose is "coverfist" or "evadeblow"`.
- **Footwork order (F1).** `Footwork.cs` lifts the foot that lags most; when both lag alike it takes foot 0, the front one, also going back. Between feet that are due, take the one whose goal lies farther along `way` (`Vector3.Dot(goal - here, way)`).

### Check limits

- `RunCheck.cs`: no limit has to move. Lin's `fists at least ... legs over the upper chest` falls from 0.33 to 0.18 with the lower rear fist; the limit is 0.15.
- `linc`, `play`, `dome`, `react`: output the same as with the old poses. They measure no pose shape, so they say nothing about how the blows look or land.
- `posture` has three lines `WRONG ... the recording is switched on but the move list holds none`, the same with the old poses.
