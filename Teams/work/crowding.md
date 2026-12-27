# No sliding when bodies push each other

- **Task:** the owner, 27 December 2026: "fix by doing research. I don't want char to slide on ground just be cause they got push by body blocking"
- **Status:** done in the code, measured in the simulator, not yet seen in Unity.
- **Where:** `Footwork.cs` (feet), `Fighter.Rooted`, `Fighter.Apart`, `Fighter.Beside` (who gives way), `CrowdCheck.cs` (measures it; line "crowd:" in `touch`, and `bash Tools/sim/run.sh crowd 4 200 lin`).

## What others do

Read as search summaries of these pages, not every page in full.

- **Who holds its place.** Unity's own agents have a priority: the less important one gives way. For units that stand and fight, people switch from "moving agent" to "standing obstacle", so nobody shoves them ([avoidancePriority](https://docs.unity3d.com/ScriptReference/AI.NavMeshAgent-avoidancePriority.html), [obstacles](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/AboutObstacles.html), [forum](https://discussions.unity.com/t/navmesh-agents-to-avoid-other-agents/679998?page=2)).
- **0 A.D.** (open strategy game) lets bodies push only like with like: a walking unit does not move a standing one ([commit](https://gitea.wildfiregames.com/griffkid4/0ad/commit/592453c62f)). The Maestros: idle units may be pushed, attacking ones not ([article](https://www.moddb.com/news/the-maestros-rts-group-pathfinding-movement)).
- **Places around the enemy.** Unreal has avoidance, but places to stand around an opponent are made by each game ([docs](https://dev.epicgames.com/documentation/unreal-engine/using-avoidance-with-the-navigation-system-in-unreal-engine), [forum](https://forums.unrealengine.com/t/ai-enemies-block-each-other-while-attacking-player-help/157178)). We have that already: `Circle`, `Elbow`, `Past`.
- **Feet.** A foot stands still in the world and is lifted when the body has gone too far from it, one after the other ([Valve, Half-Life: Alyx](https://history.siggraph.org/wp-content/uploads/2022/06/2021-Talks-Heuvel_The-Right-Foot-in-the-Wrong-Place.pdf), [step modifier](https://kinemation.gitbook.io/character-animation-system-docs/character-animation-system/animation-modifiers/step-modifier)).

## What was wrong here

1. Whoever struck, guarded or reeled was still pushed by the neighbours. Those poses have no steps, so the whole body glided: up to 2.4 m in one go.
2. The steps of the stance were played by a clock beside the movement. The standing foot slipped with about 1.1 m/s at a walk of 1.5 m/s, also when nobody pushed.

## Chosen

- **Rooted:** in a blow, guard, spell or while reeling, no neighbour moves a body. Whoever is free gives way twice as fast. A blow's step does not lead into a friend.
- **Footwork:** in the stance each foot stands on its spot of the floor. If the body goes away from it, whatever the reason, the foot is lifted and set down again. The hips give a little, so the leg reaches.
- Not touched: knockback by hits, the dome that pushes enemies out, the run, the steps inside a blow.
- Not taken: Unity's navigation agents. They would replace all our movement and do not solve the feet.

## Numbers (simulator, four fights of 200 s, the same measure before and after)

| | five Lins before | after | mixed team before | after |
|---|---|---|---|---|
| feet slide while pushed, cm a minute | 270 | 1.1 | 232 | 0.8 |
| longest slide in one go, cm | 240 | 16.5 | 196 | 11.2 |
| time two stand inside each other (under 0.3 m) | 0.09 % | 0.21 % | 0.05 % | 0.12 % |

The 16.5 cm happened once in 800 s, after a quick turn. Limits of the check: 5 cm a minute, 20 cm in one go.

## To look at in the game

- Steps in the stance: natural, or too quick? Speed: `Slow` and `Quick` in `Footwork.cs`.
- In a dense crowd: do two strikers overlap too much? Room: `Close_` in `Fighter.cs`.
