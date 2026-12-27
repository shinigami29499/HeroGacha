# Checks: only warrior, assassin and healer for movement and stats

- **Task:** the owner, 28 December 2026, words unchanged: "remove all current check defined movement, stat stuff for all sub class , only keep ass , warrior, healer or their class I will defined as we go . so touch does not test work that will be reworked"
- **Held by:** background agent "rules and movement" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026, branch `worktree-agent-a00f23d693ceefd3a`
- **Status:** ready, since 28 December 2026, 01:36
- **Plan:**
  1. [x] List every check in `touch` and `Tools/sim` that judges movement or a stat, and whom it judges.
  2. [x] Remove the movement and stat judgements of all other classes and sub classes. The game itself does not change.
  3. [x] Keep: crashes and exceptions, skills, menus, effects, marks, of every class.
  4. [x] List what was removed here.
- **Result:** done; compiles outside Unity, simulator modes run, not run in Unity
- **Next step:** live test of `touch` in Unity

## To bring a class back

Add it to `Judged.Class` (top of `Assets/Game/LockCheck.cs`): every filtered line below judges it again. Only the knight's own lines (last table) were deleted.

## Judged now only for warrior, assassin and healer (heroes and enemies)

| File | Check |
| --- | --- |
| `RunCheck.cs` | run posture of everybody watched; the eight-direction run is led by the warrior, not by a knight who leads |
| `LockCheck.cs` | speeds in and out of combat (the drafted supporter no longer counted) |
| `CrowdCheck.cs` | feet slid by pushes, two inside each other |
| `BodyCheck.cs` | fallen bodies slide, way back (stops, running on the spot) |
| `DomeCheck.cs` | height in the dome against the stance (knight and mage lines gone) |
| `ReactCheck.cs` | on whom push, pull, throw, launch, slam and immunity are measured |
| `DazeCheck.cs` | on whom stunned and knocked away are measured (the giant stays of any class) |
| `Autopilot.cs` | columns: which columns a class may stand in; place, side and column at the start of a round |
| `Autopilot.cs` | from afar: distance, attacks a minute, close combat, blows by hand, left a duel (enemies: no line, none of the judged ones fights from afar) |
| `Autopilot.cs` | mini stun and stun lengths, one between two who stand firm, flinches, standing idle in the late rounds |

## Deleted (knight's trait; restore from `a785091`)

| File | Check |
| --- | --- |
| `Autopilot.cs`, `Columns` | "knight nobody fights, first look: all ranged choose him" |
| `Autopilot.cs`, `Columns` | "knight nobody fights: ranged shoot at him" and "knight in a melee: somebody else" |
| `Tools/sim/Afar.cs` | the same knight line in the simulator |

## Kept for every class

Crashes and exceptions; skills (domes pushing others out, skill 2 while stunned, playground); menus and pages (columns page, team, buttons); effects, marks, hits, balls, stars, status bars; "stuck in a blow" in the late rounds (only it would show a skill that never ends); "bodies that are a wall for others" (one shared setting); footwork and "throwers stay" numbers (no verdict).

No part of `touch` disappeared or was renamed.
