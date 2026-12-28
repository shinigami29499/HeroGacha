# Lin's boxing posture, joined onto the fight branch

- **Task:** the owner, 28 December 2026: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well"; for the run: "head tit down a bit like a boxing master. need to kee head down". Model part (shoulders, curves) is another worker's.
- **Held by:** background fight worker "lin-posture-join" of the main session, since 28 December 2026
- **Status:** ready, 28 December 2026. Checked outside Unity only. The owner has not seen it.
- **Plan:**
  1. [x] Merge `d9e56a5` onto `claude/lin-attacks`.
  2. [x] Stance, guard and attacks fit (by the code; not seen).
  3. [x] `RunCheck.cs`: own limits for Lin's run; the limits of all others are unchanged.
  4. [x] Checks outside Unity.
- **Result:** `45b4585`. `compile.sh`, `comments.py`; sim `linc 0 4 lin`, `linc 0 4 mixed`, `dodge`, `dome`, `react` (lin and mixed), `play 0 4` without WRONG; `posture 0 3` (lin and mixed) WRONG only in the line that says the simulator has no recording; `lin 8 400` 12.00 (before 12.00), `mixed 8 400` 10.75 (before 10.75). With the boxing turned off for a test, the new check says WRONG for Lin (head pitch, fists).
- **Next step:** main session builds in Unity (`bash Tools/live.sh build`, then `touch`) and looks at the moments below.

## Changed on top of the merge (decided by the worker)

- The hunch was put on twice in the first 0.22 s of a run (chest up to about 50 degrees). `Runner.Step` now takes it and puts it on once.
- Chin stays at 20 degrees through her usual attacks and the flying knee too, not only between them, and comes and goes in about 1/8 s instead of snapping. Skills as before.
- End of a dodge and the hand-over after a recorded blow go to her own guard, not to the upright one.
- Lin's run limits (degrees ahead): pelvis 6 to 16, lower back 11 to 23, chest 22 to 34, neck 16 to 32, head 16 to 23 and moving less than 3.5; fists no lower than 0.15 legs over the upper chest; back against pelvis under 21; hips move under 0.08 legs.

## Look at in Unity

1. `touch`: the lines "run of Lin" and "run of the leader (warrior)". The limits come from the simulator's key-pose run and earlier Unity numbers of the recorded run plus the hunch; neck and lower back are the least certain. Hips should stay above 1.02.
2. Run in all directions, both facings: head down, no bobbing, fists at the chin and not inside the face or chest; the first quarter second out of the stance.
3. Standing: the guard breathing, feet stepping forwards and back.
4. "Attack 1" and "Attack 2", both facings: from stance into the first blow and back. The recorded cuts (jab, back hook, roundhouse) blend from her guard in 1/8 s and could not be checked without Unity: watch for hands jumping and the head lifting.
5. The liver shot, the middle kick (leaning far back with the chin down: neck must not look broken), the flying knee.
6. Evade and counter, a heavy hit, getting up after a throw (ends upright, then sinks into the guard; `Daze.cs` not changed).

## Not done

- Model (shoulders, curves): another worker. `Tools/red_parts.py` came in with the merge, nothing was built.
- Guard when blocking (`Poses.Cover`) not changed.
