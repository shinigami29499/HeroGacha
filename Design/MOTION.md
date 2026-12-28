# Walk and run: what people do, fitted to our speeds

Design team, 28 December 2026. The speeds and who uses them are in [MOVEMENT.md](MOVEMENT.md) and do not change here. The owner: "Do some research on how ppl walk and run motion need to fit the walk and run speed as stated all default movement type". The fight team fits `Assets/Game/Runner.cs` to these numbers. The walk rows are as built (`claude/fight-lead` `5942223`).

## The numbers to use

| speed m/s | gait | step length, legs | step length, m | steps a second | double step, s | `hold` | standing foot goes back, legs | lean | elbow bend | arm swing |
|---|---|---|---|---|---|---|---|---|---|---|
| 1.1 | walk | 0.76 | 0.44 | 2.51 | 0.80 | 0.60 | 0.91 | 3° | 20° | 28° |
| 1.7 | walk | 0.94 | 0.54 | 3.14 | 0.64 | 0.56 | 1.06 | 5° | 35° | 32° |
| 2.2 | walk | 1.06 | 0.61 | 3.61 | 0.55 | 0.53 | 1.12 | 7° | 60° | 40° |
| 3.6 | run | 1.64 | 0.95 | 3.81 | 0.53 | 0.29 | 0.95 | 8° | 85° | 50° |
| 5.0 | run | 2.07 | 1.19 | 4.19 | 0.48 | 0.23 | 0.95 | 10° | 90° | 65° |
| 6.6 | run | 2.41 | 1.39 | 4.75 | 0.42 | 0.20 | 0.96 | 12° | 90° | 80° |

- **Walk at 1.7 and 2.2:** the steps are a person's, scaled (first proposed: 0.85 and 0.90 legs). The fight team took the longer ones: fewer, calmer steps, no sliding. The legs reach because the hips sit lower, 0.915 legs at 1.1 down to 0.895 at 2.2.
- **Leg:** hip joint to ankle of the fight body, `poser.Leg` = 0.577 m. Lengths in legs fit every body.
- **Step:** from one foot coming down to the other coming down. **Double step:** two steps, the `time` of `Runner.cs`.
- **`hold`:** share of the double step one foot is on the floor, as in `Runner.cs`. Above 0.5 is a walk (a foot is always down), below 0.5 a run (both are in the air for a moment).
- **Lean:** the chest ahead of upright. **Elbow bend:** 0° is a straight arm. **Arm swing:** the upper arm from farthest back to farthest ahead; a walking arm swings about evenly around hanging, a running one reaches farther back than ahead.
- **Between two rows** go in a straight line by speed. Do not change the gait between 2.2 and 3.6 by mixing: up to 2.2 walk, above that run.

## No sliding

The feet do not slide when these three hold, whatever else is changed:

1. double step (s) = 2 × step length (m) ÷ speed
2. the standing foot goes back under the body exactly as fast as the body goes ahead
3. standing foot goes back (legs) = `hold` × double step × speed ÷ leg, and has a limit, or the leg cannot reach: about 0.96 in the run, up to 1.12 in the walk with its lowered hips

To change the look, change the steps a second and let the step length follow from the speed. Speed stays as it is.

## What the game did before the fit

Worked out from the code, key-pose numbers, not measured in Unity.

| speed | step m | steps a second | `hold` |
|---|---|---|---|
| 1.1 | 0.41 | 2.70 | 0.60 |
| 1.7 | 0.47 | 3.60 | 0.56 |
| 2.2 | 0.50 | 4.39 | 0.53 |
| 3.6 | 0.89 | 4.04 | 0.33 |
| 5.0 | 1.05 | 4.76 | 0.28 |
| 6.6 | 1.21 | 5.47 | 0.24 |

- The walk was already close. At 1.1 the limit of 0.74 s on the double step had to rise (now 0.94).
- The run took quicker, shorter steps than a person of this size would, most at 5 and 6.6.
- The run with the owner's recording uses other formulas (`played` in `Runner.cs`); its numbers were not worked out, the recording is not in Git.

## How people do it

A grown person with a leg of 0.90 m (assumed), before scaling.

| our speed | person's speed | step m | steps a second | share on the floor | from |
|---|---|---|---|---|---|
| 1.1 walk | 1.37 | 0.69 | 2.0 | 0.60 | measured at 1.32 and 1.87 [1] |
| 1.7 walk | 2.12 | 0.84 | 2.5 | 0.57 | carried on past 1.87 [1], estimate |
| 2.2 walk | 2.75 | 0.95 | 2.9 | about 0.52 | estimate; most people run by now [6] |
| 3.6 run | 4.50 | 1.48 | 3.06 | about 0.31 | step and steps measured [2]; share carried on from [3], estimate |
| 5.0 run | 6.25 | 1.87 | 3.35 | about 0.27 | estimate on the trend of [7] |
| 6.6 run | 8.24 | 2.17 | 3.8 | about 0.23 | estimate on the trend of [7] |

Measured points used: walking 1.00 / 1.32 / 1.87 m/s: 101 / 118 / 141 steps a minute, step 0.59 / 0.67 / 0.79 m, on the floor 62.7 / 60.7 / 58.5 % [1]. Running 2.5 / 3.5 / 4.5 m/s: double step 1.86 / 2.46 / 2.96 m [2]; 2.78 and 3.33 m/s: on the floor 38.6 and 35.1 %, 2.83 and 2.91 steps a second [3].

- **Walking:** faster means both longer and quicker steps, and less time with both feet down. The body is highest over the standing leg. The arms hang almost straight and swing against the legs, about 25° to 30° between 1 and 2 m/s, elbows moving about 15° [4][5].
- **Running:** both feet leave the floor, the body is lowest over the standing leg, the elbows stay bent at about a right angle [5]. Up to about 7 m/s the speed comes mostly from longer steps, above that from quicker ones [7].
- **Lean:** a usual run has the trunk about 9° ahead [8]. The other lean, elbow and arm swing numbers in the table above are our estimates.
- **Hands:** at no speed does a walking or running person hold the fists up.

## From a person to our bodies

Bodies of different size move alike at the same speed² ÷ (g × leg) [9]. So our speed counts for a person as speed × √(0.90 ÷ 0.577) = speed × 1.25, the step keeps its share of the leg, and the steps a second are 1.25 times the person's.

Then the legs have to reach. Our small fighters are very fast for their size (2.2 is a walk only a race walker would do; 6.6 is a sprint). Where a person's step would ask a standing foot to go farther than about 0.96 legs, the step is kept and the foot stays down for a shorter time: that is why `hold` is lower than a person's from 3.6 up. The walk at 1.7 and 2.2 keeps the person's step and lowers the hips instead.

## Sources

Read as search summaries or open full texts; no video watched.

1. Walking at three speeds, table 1: https://pmc.ncbi.nlm.nih.gov/articles/PMC1866234/
2. Running at 2.5, 3.5, 4.5 m/s (Fukuchi and others, 2017): https://pmc.ncbi.nlm.nih.gov/articles/PMC5426356/
3. Patoz and others, 2022, running pattern across speeds (summary only): https://www.researchgate.net/publication/362093938_Examination_of_running_pattern_consistency_across_speeds
4. Shoulder and elbow while walking (summary only): https://doi.org/10.3390/app15126593
5. Yegian and others, 2019, straight arm walking, bent arm running (summary only): https://dash.harvard.edu/entities/publication/8a7a7224-12f5-48b1-b0c1-2cc5350bcca0
6. From walking to running: https://en.wikipedia.org/wiki/Transition_from_walking_to_running
7. Dorn, Schache and Pandy, 2012 (summary only): https://journals.biologists.com/jeb/article/215/11/1944/10883/Muscular-strategy-shift-in-human-running
8. Forward lean while running (summary only): https://www.ncbi.nlm.nih.gov/pmc/articles/PMC11135760/
9. Dynamic similarity: https://www.sfu.ca/locomotionlab/assets/dynsimwalk1997.pdf
