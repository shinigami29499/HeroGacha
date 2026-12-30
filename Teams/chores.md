# House chore lead

How the project is worked on: disk and memory, `.claude/scripts`, speed and cost of checks, workflow rules, the watch, clearing up after jobs, stale entries in `STATE.md`. Not game code, art or story. Duties and limits of deleting: `WORKING.md`, "Teams" and "The computer". Session `local_04f7e6cd-67c7-4980-b3ee-0ee7e3919f0a`.

Held by: Claude House chore lead, branch `claude/eager-herschel-635198`, since 30 December 2026.

## Now (30 December, wrapped up)

- **Done:** rules 6.0, the chore scripts and the one-item-a-line simulator files are in `main` (`dfca4fda`); the public copy is pushed (`81ae284`); running leads were sent the changes; the Release lead is archived (backup in `D:/AnimeArt/HeroGacha/work/retired-leads/release`).
- **Open:** the VFX lead is not archived (auto mode denied it; the owner can allow it or archive it in the app; its `Logs` backup is made). No script yet for the `STATE.md` row, commit, merge and push in one go, or for one Unity turn serving several teams.
- **Not checked:** `Tools/three.sh update` never ran, its failing `fight` case and a clash-free `join.sh` with branches were not tested.
- **On pick-up:** start `python -I .claude/scripts/watch.py wait` in the background (it was stopped). Memory was low at the stop, 1.9 GiB free, mostly Unity editors.

## Cleanup script (checked 30 December)

The first real run used the old script (89.9 GB deleted, E: from 15 to 74 GB free). The old script had these faults, each shown on a made-up folder tree:

- It walked into a folder link (junction) and deleted the files it pointed to.
- It took temp folders of **every** project on this PC, not only ours. In the first run this may have removed temp folders of ShinigaCim sessions that were quiet for 48 hours. It cannot be told which now.
- It deleted a project copy that still held a build, the cache of a worktree with Unity open, and hand-written scripts in `Logs/`.

The new script passes the same test. Rules it now follows are in its header. To test it again, build a made-up repository with its own `TEMP` and `CLAUDE_CONFIG_DIR`; never test `--delete` on the real folders.

## What takes space (30 December, about 01:15; C: 98 GB free, E: 75 GB free)

| What | Size | Cause | Safe to remove? |
| --- | --- | --- | --- |
| `Temp\playwright_chromiumdev_profile-*` | 14.9 GB, 3013 folders, since 27 October | headless browser runs that never remove their profile | yes, those older than a day with no browser running on them. **Ask** |
| `Temp\scoped_dir*` | 12.0 GB, 2415 folders, since 27 August | left by Chrome or Edge (one looked at held an extension install) | same. **Ask** |
| `Temp\<uuid>.tmp` | 11.6 GB, 4500 files, 9.3 GB of it from 28 December | pictures (JPEG, PNG, WebP), still being written; which program was **not found** | files older than a day. **Ask** |
| `Temp\claude\s` | 9.6 GB | session temp folders; 5.9 GB is one Android emulator image of a ShinigaCim session | ours: the script. Others: **ask** |
| `Temp\claude\bash-edit-diff` | 1.8 GB | Claude Code itself | leave |
| `E:\Tool\ComfyUI` | 51.2 GB | picture models | owner's choice |
| `.claude\worktrees` | 25.3 GB | one Unity `Library` or more in each | caches: the script. Folders: after their work is joined |
| `E:\JDK-SDK` | Android 16.5, Gradle 7.8 GB | build tools and their cache | keep; removing means new downloads |
| `E:\$RECYCLE.BIN` | 13.0 GB | the owner's bin | **ask** |
| `~\.claude\projects` | 11.2 GB | chat histories, mostly ShinigaCim | **ask** |
| `~\.claude\old-chats-2026-12-28` | 2.5 GB | already asked in `STATE.md` | **ask** |
| `E:\Project\HeroGacha-Build` | 10.4 GB | the release copy, used by every build | keep |
| `E:\Project\HeroGacha-rl130a`, `b` | 7.2 GB | extra copies for 1.30 | the script, 6 hours after 1.30; a copy with a build in it stays until the build is removed |
| Unity `WebGLSupport` | 5.6 GB | a module for a target the game does not have | yes, in Unity Hub. **Ask** |

## To stop the growth at its source (in `Tools/`, after 1.30)

1. `turn.sh end` copies all of `Logs/demo` to `Logs/live-<commit>` (up to 1.3 GB each; the main part of the 59.5 GB of test output). Keep the text files, and pictures of the last two turns only.
2. The scripts in `Tools/look` that start a headless browser make a `--user-data-dir` with `tempfile.mkdtemp()` and never remove it. Use `TemporaryDirectory(ignore_cleanup_errors=True)`, as `spirit.py` and `wake.py` do.
3. `Tools/film.sh` and `measure.sh`: the one who asked for the pictures removes them once judged.

## Faster checks (proposal, not built)

**Seen:** each team waits for Unity, then the release lead runs checks of its own. One part, `buttons and menus`, took 401 s; `music` 56 s; `columns` 10 s. Times of the other parts were not on disk. A part named by two teams runs twice.

**Proposed:**

1. **A team tests its own work before READY.** Outside Unity first (`compile.sh`, `comments.py`, its `Tools/sim` modes), which costs no Unity time and can run for all teams at once. If the change can only be seen in Unity: one run without a window on the team's own copy, in one of the three heavy slots.
2. **READY says what is to be checked**, in one line: `Checks: touch=<parts>; ran on <commit>: <result>; not run: <what>`.
3. **The release lead runs one `touch` on the joined commit**, with the parts of all READY lines joined and each named once: `bash Tools/touch.sh "columns,music,pages" <copy>`. It repeats no `sim` mode and no picture run of a team, unless two branches changed the same code.
4. **Known `WRONG` lines stand in one list** in `Teams/release.md`, so that nobody looks into an old one again. A new `WRONG` goes to the team of that part.
5. **After a fix** only the failed parts run again.
6. **Later, in `Tools/`:** a `check.sh` that reads the changed files and picks the compile, sim modes and `touch` parts itself (the table in `WORKING.md`, "What to run"); and the `sim` modes of one run started side by side, as `Tools/sim/one.sh` allows.

Points 1 to 5 change "Testing" in `WORKING.md`: points 8 and 9 of "The flow". That is for the coordinator to take or turn down.

## Done 30 December, about 01:45

Deleted 22.3 GB (one item in use stayed): 4394 browser leftovers and `.tmp` files older than two days (20.4 GB), one idle worktree cache (1.5 GB), test output (0.4 GB). Free after: C: 121 GB, E: 77 GB. The sizes in the table above are from before this.

## Open

- Still in Temp: about 10 GB younger than two days (next round takes it), and other projects' folders (`shin-*`, under 1 GB), which stay.
- Caches outside Temp that programs make again, not yet touched: `D3DSCache` 7.7 GB, `uv` 9.4 GB, `npm-cache` 5.2 GB (the last two download again when used).
- `STATE.md` says the general rules are in step up to 3.12; the coordinator writes the new number.

## Merge clashes in the simulator (30 December)

`Tools/sim/sim.csproj` and the `Main` line of `Tools/sim/Main.cs` were the most frequent clashes (68 and 54 of 176 clashing merges). Both now hold one thing a line. A branch that changed either before this clashes once more: take the new layout and add the own file or mode as a new line.
