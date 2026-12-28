# Slide in the stance, feet on the crater ground

- **Task:** "I don't want char to slide on ground just be cause they got push by body blocking" (owner). Also: the live check `ground, standing` says now and then `feet 13 to 80 cm off`.
- **Held by:** fight worker `sliding` (Claude agent), since 28 December 2026
- **Status:** ready, since 28 December 2026. Not run in Unity.
- **Plan:**
  1. [x] Baseline numbers in the simulator
  2. [x] Reproduce and fix the slide
  3. [x] Reproduce and fix the feet line
  4. [x] Checks again, compared
- **Result:**
  - Slide: **game was wrong** (`f00e2a3`, `Footwork.cs`). A step is set down ahead of the body by its speed. When the body then stops short, the foot stood where the leg could not reach (0.71 m from the hips, leg 0.58 m) and was dragged with the hips. Pushing was not needed for it. Now a standing foot more than `Reach` = 0.70 leg lengths from the hips is lifted. Price: 3.83 steps a second in the stance instead of 3.49 (lin), 3.95 instead of 3.63 (mixed). Owner should look whether the stance steps seem too busy.
  - Feet: **check was wrong** (`907d464`, `3e73958`, `GroundCheck.cs`). It read the bones after the next `Update`: the hero had turned by then to another enemy, and the pose of the last picture turned with it. Nobody sees that. It now measures at the end of the picture.
- **Numbers (simulator, `crowd 60 400`, before / after):**

  | | lin | mixed |
  |---|---|---|
  | longest slide at once while pushed, cm | 25.7 WRONG / 4.6 | 10.8 / 3.3 |
  | slide while pushed, cm a minute | 1.2 / 0.1 | 1.4 / 0.0 |
  | any standing foot dragged, cm a minute | 23.4 / 0.6 | 23.1 / 0.5 |
  | drags over 10 cm | 99 / 0 | 84 / 0 |
  | longest drag, cm | 32.9 / 5.9 | 34.0 / 5.0 |

  `lin 8 400` 12.00 rounds before and after. `linc` (lin, mixed) and `react` give the same output as before, `locks` all ok, `chk` 30 runs no WRONG. `compile.sh` and `comments.py` clean.
- **Feet, simulator (`chk 300 lin 37`, camera set like `FollowCam`):** old check 65 of 300 WRONG, up to 213 cm. New check 1 of 300: rim, 16.5 cm. That one is real and left alone: one foot on the crater lip, 20 cm over the body, farther off than the leg reaches although the hips have given all they may. The line now names the height of the ground there, so a live case can be told from it.
- **Simulator changes:** it now runs `WaitForEndOfFrame` coroutines after `LateUpdate`, and `chk` runs the ground check as a coroutine with a camera (before, it could not show the fault). `chk <runs> <lin|mixed> <added warm-up pictures a run>`. `crowd` also prints `ALL STANCE` (any standing foot that moves).
- **Seen for the light-hit task (read in the code, not tested):** a blow that only flinches (`Fighter.Take`, before `Cancel`) changes neither walking nor the move; the body goes on with what its own AI does (run, circle, retreat), and `Fighter.Rooted` does not count a flinch, so neighbours still push it. In the stance bodies circle all the time (`Fighter.Circle`), with real steps.
- **Next step:** Unity run: `touch ground` and one full `touch` for the `crowd:` line.

## Steps

- taken over, branch `claude/sliding` from `claude/lin-attacks` (22f6aa8).
- baseline taken (lin 12.00; crowd 4x200 at most 8.0 cm; chk no WRONG).
- `907d464`, `3e73958`: ground check measures at the end of the picture; simulator order of coroutines.
- `f00e2a3`: foot out of reach is lifted.
