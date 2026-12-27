# Fails of the combined run of 28 December (`live-4a48a1c`)

- **Task:** the release lead: combined run failed on `5318bb2`; fix the fight team's lines and rejoin the queue. Log `E:/Project/HeroGacha/Logs/live-4a48a1c/touch.txt` (read only)
- **Held by:** background agent "fix the run" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026, branch `worktree-agent-a2e6c2ca3f8160910`
- **Status:** done and joined on `claude/lin-dome`, waiting for the Unity turn
- **Plan:**
  1. [x] `status`: check. It asked a second stun to begin a running one anew; now: not changed, not longer, and a new one after the end lasts 1.5 s. "later": the stun is over by then and its bar was fading out; the check waits for the fade (at most 1 s).
  2. [x] `stun, enemy 1.93 s`: check. A heavy blow throws a friend into the stunned body, which knocks it up (reproduced, `firm 0 60 mixed`: 1.82 s, 0.30 s of it in the air). The time off the floor no longer counts; a try in which the hero was cleansed (0.58 s in the simulator) is tried again.
  3. [x] `reactions` hung: the hero page was open. No check opens it there, and from the fight it is three touches away, so most likely a mouse or finger on the Game window; not proven. The check now closes an open page, says so WRONG, goes on, and no wait lasts more than 900 pictures.
  4. [x] `leap ... the others fell`: check. It counted enemies up to 3.2 m as hit by a slam that reaches 2.4 m (`leap 0 60 mixed`: the untouched stood 2.57 to 3.18 m away). Now 2.2 m.
  5. [x] `fallen, hips 4.6 cm`: check. It measured a body that Return to Light was lifting (`rise`: assassin 5.7 cm WRONG, lying 0.0).
  6. [x] `hits alone, usual 0 %`: check, shown from the pictures of the run, not reproducible without Unity: the measured enemy burns, its flames move in the standing picture, and their place is left out of the measure, the small sign with it. The fire on it is put out first.
  7. [ ] `soft, menu to the notes ... 56.4` is the interface team's: leave it.
- **Result:** 1 to 6 fixed, all six were faults of the checks; no rule or number of the game changed. `compile.sh` ok, `react` and `linc` 0 WRONG, `daze 0 3 lin` 6 WRONG as before the work, rounds `lin` 12.88 and `mixed` 10.75. Not run in Unity.
- **Next step:** the lead reads the diff; then `bash Tools/live.sh touch "status,leap,hits,way back,firm,reactions,watch"`
