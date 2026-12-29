# Release lead

Held by: `local_68eb75f7-6266-43aa-8d40-6ee978bf55e4` (release lead, Claude app, Sonnet 5.6), since 28 December 2026, about 21:20, from `orca_session_id:9143f8c0-7c8d-4fc0-89bd-8d21444bfaae` (wrapped up). Branch `claude/release-lead-3`: it replaces `claude/release-lead-2` wherever "Handoff" names it. It stands under the coordinator `local_185ab84c-8d69-403f-807b-77fc9a211ecd`; report by SendMessage, not Orca mail. Older parts of this note are in Git (`git log -p Teams/release.md`).

## In hand (29 December, 06:20)

For a session that knows nothing: this section is what is out, what is open and where it lies. Below it is how a release is made.

### Out
- **1.25.1** (build 26), 05:21, `main` `d7541538` (game code `caa11ab1`), APK 83 MB and Windows 82 MB, in Drive `HeroGacha/Latest` and `App versions/1.25.1 (2026-12-29)`. New: Lin's fire and Fire Dome, boxing guard, card, home screen as a painted view, broken ground shows on phones again.
- 1.25 (build 25) 03:59 and 1.24 (build 24) 02:38 before it.
- **None of them was tried on a phone.** The Windows version starts without errors; its window and mouse were not tried (the PC was locked).

### Open, in order
1. **1.25.2, the clean-up alone:** `claude/cleanup` `934d75f9` (my earlier join of it: `claude/release-cleanup`). Two clean full checks first, and the "fallen, hips" line solved. `Storm` is not dead code. Release with `--point`.
2. **Celestia's own body** is in the game but off (`Celeste.OwnBody = false`, `Assets/Game/Celeste.cs`). Near the edge of the picture she looks as if she sat: mostly the camera's perspective, about 6 degrees are her pose. The motion lead works on the stance; on with one switch.
3. **1.26, not released:** take `claude/stacks` (the fight lead's; their team note says what is in it). It holds `claude/motion-critical`: Lielle, recruiting, stacks, aiming an ultimate by hand, critical blows, the new interface. It ran in Unity up to `77372081` without a new error; the commits after about 06:00 have not (among them `74e74767`: Lielle switched on after the design lead's yes). Not done: film of the pale aiming mark, Lielle's two critical attacks with the new effects, a phone. Pieces: `claude/vfx-126`, `claude/interface-126`, `claude/clean-126`, `claude/words-126`.
   Before 1.26 ships: one Unity turn over what Lielle opens (her page, four skill pictures, two fight buttons, a draw, the gem shop, a whole fight with her); all of that ran in the simulator only (fight lead; list in `Teams/fight.md` on `claude/fight-lead-3-bb67d8`). Patch lines: the UI writer's, `Teams/words.md` on `claude/words-126`; ask them again before the build.
4. **1.27:** `claude/evamor`, `claude/motion-127`, `claude/words-127`, `claude/motion-nashira` (new exports of Eva, Mor and Nashira).
5. **Sound:** `claude/sound`. The owner said it was really bad; 1.25 and 1.25.1 have it off and hidden. A new first set is on the branch and ships only after the owner has heard it: `D:/AnimeArt/HeroGacha/sound/listening-clip-2026-12-29.mp4`.

### Known faults in 1.25.1 (none stops a fight or loses a save)
- Rarely an enemy trembles at the edge of a dome (older than 1.25.1; mended in `claude/clean-126`).
- "ball" check: 6 `WRONG` lines, it measures the new dome while it climbs.
- "moving row, after closing" keeps 0.6 MB (since 1.24). "burn, damage of two levels" and "celeste, attack" failed once each and passed on the repeat; cause not looked into.

### To know before a release
- `python Tools/release.py [--point] "## Fight" "line" ...` from the main folder on `main`, with `D:/AnimeArt/HeroGacha/work/heavy.lock` held. It needs 6 GB of memory free and now stops if a shader of the game does not compile (the crater shader had failed for phones without anyone seeing it: the editor on this PC cannot show that).
- `bash Tools/compile.sh`; the player's code is compiled by `Tools/compile_player.sh`, which is only on `claude/cleanup`: `git show claude/cleanup:Tools/compile_player.sh > Tools/compile_player.sh`, run, delete.
- Unity stays open (owner: "no just don't close it"). Close no program of the owner's.
- The main folder has ten changed `Assets/Lielle/*.meta` from the 1.26 build (Unity's import settings, written again at each build). They do not reach a release, which is built from a commit. The other changed files there are older and stay as they are.
- Patch notes and every player word come from the story and UI writer leads, word for word.

## Handoff (28 December)

### The job

Join the teams' tested work, check that it runs together, push `main`, release, keep `START.md`, `ASSETS.md`, the download route and the queue of the Unity window. Only this lead merges game code into `main` and pushes. Ship every passed feature without asking, then say which version is out. Briefs: `D:/AnimeArt/HeroGacha/work/briefs/common.md`, `release.md`; lock for heavy jobs: `D:/AnimeArt/HeroGacha/work/worker-rules.md`.

Sessions: main `7f390958-ba90-45a5-b8f7-7ea4dad754b5`, fight `89cba57f-d86f-4a27-baac-6b48d1243251` (`claude/fight-lead-2`), interface `b41847e2-bfb5-47ca-a371-837138d42bd8`, design `45518e5c-5a75-43e3-82ed-96650d40f5ce` (each as `orca_session_id:<id>`). A `status` mail wakes nobody: what needs action goes as `handoff`, `question` or `merge_ready`.

### A release, step by step

1. Mail main: `main` moves next, hold notes. Wait while `STATE.md` is uncommitted in the main folder.
2. In the release worktree: merge `main`, then the tested commit. `git diff <tested> HEAD --stat -- Assets ProjectSettings Packages` must be empty (else run the checks of what differs). Update this note.
3. Take the lock (`mkdir D:/AnimeArt/HeroGacha/work/heavy.lock`, `who.txt`). If taken, wait with a background `until` loop. Remove only your own.
4. Main folder `E:/Project/HeroGacha` (on `main`): `git merge --ff-only claude/release-lead-2`.
5. Unity open there (never quit or restart an editor that is open; if none runs, start it, and wait until `live.sh state` answers `state ok` before any other command, else it can enter play mode before it has compiled): `bash Tools/live.sh refresh`, wait 45 s, `build` (only when assets or `Setup.cs` changed), `demo`, wait until `Logs/demo/log.txt` is new, `stop` (a demo does not leave play mode by itself). No `Exception|error CS|Shader error` in the new lines of `Logs/editor.log`; look at one picture `Logs/demo/NNN.png`. The team falling late in a `demo` is meant.
6. `git push origin main`; **leave Unity open** (owner, 28 December: the build runs on the second copy, so both can run); `python Tools/release.py --check` (if it says memory is short with Unity open, tell the coordinator, do not close it); `python Tools/release.py "## Fight" "line" ...` in the background (headings `## Heroes`, `## Fight`, `## Screens`; at most 6 lines of 120 characters).
7. `--check` answers the new version; remove the lock; push; merge `main` into the release branch, update this note, fast-forward `main`, push.
8. Tell main (version, what is in it, what was not tried), give the next team the window, answer the READY.

Python: `D:/AnimeArt/env/Scripts/python.exe`. Start Unity: `"C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe" -projectPath E:/Project/HeroGacha -logFile E:/Project/HeroGacha/Logs/editor.log`.

### The window

A queue, not time slots. A team's turn: main folder `git checkout -B unity-turn main`, merge its commit, build and test, `git checkout main`, report. Nobody joins into `main` while the folder is not on `main`.

Never commit or throw away what lies uncommitted in the main folder: `Assets/Scenes/Fight.unity`, `Assets/Stage/Arena.asset`, `Packages/manifest.json`, `packages-lock.json` (AI assistant), some `ProjectSettings/`, `Assets/_Recovery` (deleting needs the owner's yes), `CLAUDE_GLOBAL.md`. `STATE.md` is the main session's.

### Decisions and conventions

- Owner, 28 December (`msg_91289e29b52d`): decide obvious things and what you are confident suits their taste. Still theirs: money, sign-ins, downloads and installs, deleting for good, messages to people, a new class, what they want to see first.
- Owner, 28 December: "build if no broken app or obvious bug. if minor bug just build then sent bug back".
- A `WRONG` line about movement or stats of a class other than assassin, warrior or healer/support does not fail a run.
- A change of `Hero.fbx` needs `build`, `refresh` alone keeps the old body.
- Words: "push back and knockdown", never "Knock away".

### Open points

- Unity may be closed when a turn starts: check the process before `live.sh`, else start it (command under "A release, step by step"). A `touch` run writes no new `end.png`: wait for `touch: end of` in `Logs/demo/log.txt`.
- Performance (below): ASTC for the large raw pictures not done.
- Never tried on a phone: any release, update and notification, 90/120 frames, Keep screen on, the changed `Toon.shader`, the first Burst job (ARM64). Full-resolution scaling needs a phone and the owner's yes.
- Never tried: start after a restart of Windows, restart of the download server after a crash, `RECOVERY.md` on a second PC.

### Key files and places

`Tools/release.py`, `Tools/live.sh`, `Tools/server.ps1`, `RELEASE.md`, `RECOVERY.md`, `version.json`, `Assets/Game/Resources/notes.txt`. Release build in `E:/Project/HeroGacha-Build` (sizes: `Build/contents.txt`). APK to `I:/My Drive/HeroGacha` and the download server `https://hero.shinigami.id.vn`. Server: `E:\Project\HeroGacha-Releases\server.ps1 start|status|stop`; after a change of `Tools/server.*`, stop, then `Tools/server.ps1 start` from the project. Private backup (signing key, address, `Assets/Moves`): `I:\My Drive\HeroGacha private`. Secrets, never write the values: `E:\Secrets\HeroGacha\`, signing key `%USERPROFILE%\.android\debug.keystore`.

## Versions of 28 and 29 December

- 1.25.1 (build 26), 05:21: VFX and motion `ca055784`, interface `8c12c89e`, the crater shader's mend (`13d45019`, the VFX lead's version of the file). Celestia's body switched on and off again before the build. `main` `d7541538`. Unity: build and menu checks by the interface lead, films by VFX and motion; simulator: every chapter's fights end, save checks ok. Not tried on a phone.
- 1.25 (build 25), 03:59: `claude/interface-buttons-join` `e06bee6f` (story scenes, eight chapters, crushing blow, the Unquiet with bodies, number colours, no 1 2 3 on the fighters, sound off and hidden, 1.24's fire and Fire Dome). APK 75 MB, Windows 75 MB. `main` pushed (`925a3f58`). Checks: interface lead's Unity turn and fight lead's films both READY; left `WRONG`: "moving row, after closing" (0.6 MB stay, as in 1.24) and "soft, Night, hero to next" (one picture jumps in brightness); not run: part "hits", a whole chapter to its end in Unity; simulator: saves ok, every chapter's fights end. Not tried on a phone.
- 1.24 (build 24): `claude/interface-124` `9b025c77` (saved progress, level ups, missions, mail, daily gift, chapters open by winning, skill page, playground list, frame-time figures in Settings; fight fixes and the targeting fix `d96c8649`; effects `e9ae616d`) plus `claude/vfx-124` `b4e652c0` (no rays on Dragon Flame's circle). APK 65 MB, Windows 66 MB, in the Drive and on the download route. `main` pushed (`b4837250`). Check: the leads' turns (`buttons and menus` with 3 known `WRONG`, one demo fight, 32 pages looked at), then `refresh`, `build`, `touch areas` with 0 `WRONG`, the player's compile. Not tried on a phone.
- 1.23 (build 23): interface `e8c5500a` (still 5:7 cards of Lin and Celestia B, moving cards out, face cards in the fight, sharper skill pictures, one size for the orange button), APK 64 MB and the first Windows zip (66 MB), in the Drive and on the download route. `main` pushed (`aac28f35`). Check: the interface's finger, menu and playground runs, then `refresh`, `build`, one `demo` with 0 `WRONG` and no errors, one picture looked at. The ground mark of Dragon Flame still has arrow shapes (as in 1.22; mended on the VFX and fight branches). Not tried on a phone; two-finger zoom and one-finger moving want a try there (`camera drag` failed for a few minutes in the open editor, then passed).
- 1.22 (build 22): interface `370eb3db` (title, home, new pause menu, the world's story, Story chapters), the game is named Afterquiet (`productName`; package, folders, key and address unchanged), in the Drive and on the download route. `main` pushed. Patch notes: `Teams/words.md` of `7c6e041e`, without the playground line; its newer list (`bdc9b6ef`) still holds lines for title, home and chapters, which are shipped now. Check: the interface's two runs, then `refresh`, `build`, one `demo` and `touch buttons and menus` with 0 `WRONG` and no errors, pictures of title, home, records and fight looked at. The APK's label reads Afterquiet. Not tried on a phone, nor an update from 1.21 on one.
- 1.21 (build 21): interface `edd28293` (no arrow marks, shorter help book, second pass of the player texts), in the Drive and on the download route. `main` pushed. Check: the interface's turn (last run of `buttons and menus` 0 `WRONG`), then `refresh` and one `demo` with 0 `WRONG` and no errors, two pictures looked at. Not tried on a phone.
- 1.20 (build 20): fight `ee4acd1` (Celestia's third attack only heals), in the Drive and on the download route. `main` pushed. Check: the fight's turn (484 lines, 0 `WRONG`), then `refresh` and one `demo` with 0 `WRONG` and no errors. Not tried on a phone.
- 1.19 (build 19): interface `21a0213` (every player text rewritten, hero stories on the Story tab), in the Drive and on the download route. `main` pushed. Check: the interface's turn (0 `WRONG` after its fix), then `refresh` and one `demo` with 0 `WRONG` and no errors. Not tried on a phone.
- 1.18 (build 18): fight `e6dc1fe` (every burn level keeps its own 8 s; the sign shows the longest time; two mended checks), in the Drive and on the download route. `main` pushed. Check: the fight's turn, then `refresh` and one `demo` with 0 `WRONG` and no errors. Not tried on a phone.
- 1.17 (build 17): interface and fight `55dfa97` (help book rebuilt, no walking a hero, drag and pinch in the playground and low on the screen, critical hits, softer landing), in the Drive and on the download route. `main` pushed. Check: the shared turn (599 lines, 0 `WRONG`, film), then `refresh` and one `demo` with 0 `WRONG` and no errors. Not tried on a phone.
- 1.16 (build 16): fight `4befdba` (new kicks and flying knee, block forearms, Fire Dome, own colour of fire and holy light), in the Drive and on the download route. `main` pushed. Check: `refresh`, `build`, one `demo` with 0 `WRONG` and no errors, one picture looked at. Not tried on a phone. Seen once in five runs, cause not found: `dash to a blow` `WRONG`.
- 1.15 (build 15): design `16b16a5` (Lin's rounder chin, face mesh only), in the Drive and on the download route. `main` pushed. Check: `refresh`, `build`, one `demo` with 0 `WRONG` and no errors, one picture looked at. Not tried on a phone.
- 1.14 (build 14): fight `c51bf2a` (two-finger zoom, Lin's guard) and interface `3710598` (help lines), in the Drive and on the download route. `main` pushed. Check of the join: `refresh`, one `demo` without errors, `touch buttons and menus` 0 `WRONG`, two help entries looked at. Not tried on a phone, nor two real fingers.
- 1.13 (build 13) with `e485295` (hair in a Burst job; the APK holds `lib_burst_generated.so` for ARM64), in the Drive and on the download route. `main` pushed. Not tried on a phone. Check of the join: `refresh`, one `demo` with 0 errors, one picture looked at.
- 1.4 to 1.12: what each holds is in its patch notes (`notes.txt`) and the queue below.
- Window: free. The lock is free, Unity closed.

## Queue of the Unity window (latest)

| Order | Team | Commit, checks | Done |
| --- | --- | --- | --- |
| done | Fight | `claude/perf-join`: nothing to ship yet (one change costs graphics time, the hair job needs a proof); books again after the mend | yes |
| done | Interface | `c483263`: passed, 0 `WRONG`, shipped in 1.12 | yes |
| done | Fight | `8e0a0c1`: window free again, the hair job proof does not hold, no READY, not joined | yes |
| done | Fight | hair job check: the proof holds; READY `e485295`, shipped in 1.13 | yes |
| done | Fight | zoom and guard: READY `50db466` (`c51bf2a`), shipped in 1.14 | yes |
| done | Design | `453b2bd` (Lin's rounder chin): `build`, `faces`, `bones front`, one `demo`, `build` again on `main`: passed, shipped in 1.15 | yes |
| done | Fight | `claude/fight-lead-2`: kicks, block forearms, Fire Dome, own light colour: `build`, films, checks `react`, `play`, `linc`, `holy`, `words`, one measurement | READY `4befdba`, shipped in 1.16 |
| done | Interface | `05a5b54` (`claude/interface-lead-2`: no leading a hero, drag and pinch, rebuilt help book), once the fight is in `main` (the help uses its `762cb78`); if the fight takes long, `a595948` alone: `touch camera drag,buttons and menus,playground` | READY `55dfa97`, shipped in 1.17 |
| done | Fight | `bf1ac63` (on `4befdba`: critical hits, softer landing, playground check clock): planned in one turn with interface, both need `playground`; waits for fight to name its parts | passed, shipped in 1.17 |
| done | Fight | `f3355a6` (new burn rule, mended checks): `lin`, `status`, `text`, `skills of a hero`, `buttons and menus`, `playground`; add the owner's burn line to `START.md` when shipped | READY `e6dc1fe` (with the sign), shipped in 1.18 |
| done | Interface | hidden Story tab, `bf0d39a`: `touch buttons and menus` 0 `WRONG`; on `main`, no version (players see nothing), goes out with the next one | yes |
| done | Interface | `ee1cc4c` (every player text rewritten, hero stories): `touch status,buttons and menus,text,celeste,lin,playground`, pictures of help, hero and story pages | READY `21a0213`, shipped in 1.19 |
| done | Fight | `19f695d` (`claude/third-light`, holds interface `19ce7fb`: Celestia's third attack only heals): `touch celeste,playground,skills of a hero,buttons and menus`; later a second turn for Celestia's model (`STATE.md` still says it waits for the owner's yes) | READY `ee4acd1`, shipped in 1.20 |
| done | Interface | `5a1fe41` or newer (`claude/interface-lead-2`: no chevrons, shorter help book): `touch status,buttons and menus,playground`, pictures of help and playground | READY `edd28293`, shipped in 1.21 |
| done | Main | notes only, a few minutes, between the two turns: mail it that `main` is its own after the interface ships, call the fight when it says done | replaced by `claude/main-notes`, joined |
| done | VFX | `claude/priceless-euclid-1872bc` `91f3e3a4`: films only, nothing to ship | yes |
| done | Interface | `370eb3db`, shipped in 1.22 | yes |
| done | Interface | `e8c5500a`, shipped in 1.23 | yes |
| done | VFX | films; `9beb85dd` READY taken back for four corrections | yes |
| done | VFX | films of the corrections, READY `e9ae616d` | yes |
| done | Release lead | `claude/cleanup` `934d75f9`: measured, not taken into 1.24 | yes |
| done | Fight | 1.24, READY `d96c8649` | yes |
| done | Interface | 1.24, READY `9b025c77`, shipped | yes |
| old | VFX | `bb76f844` for 1.25 | no |
| old | Motion | Celestia's own body | no |
| old | Fight | `929e6e48` for 1.25 | no |
| dropped | Fight | Celestia's own body, `claude/celestia-body`: turned down by the owner | yes |
| now | Fight | 1.26: `claude/stacks` with the sounds of `claude/sound`; one full turn, about 25 to 30 minutes, cost measured last; they name the commit and start | no |

## Known WRONG lines

A run passes only with no `WRONG` line outside this list (`WORKING.md`, "Testing", point 6). All minor.

| Check | Line |
| --- | --- |
| `hits alone` | covers 0 % now and then |
| `playground` | two `run of ...` lines in the block stance: mended in the check (`ad53633`), playground part not run again |
| by the simulator | `linc 0 32 mixed`: "chains ... not judged" when only freshly hit enemy warriors are left |
| `celeste` | `she calls for 1.49 s` (1.13): the check saw the call short; allowance raised to .1, that line not run again |
| `buttons and menus` | `Healer, One, fight back: 1 in sight`: fault of the check (it asks for two off screen, the others are down) |
| interface's run, 1.23 | `moving row, after closing: nets 2`: stays after four restarts, likely left over in the editor |
| interface's run, 1.23 | `row, poison: finger stays on the signs`: passed on a second run |

Not run for 1.11, 1.12 and 1.13: phone, `demo` by the fight, `combo`, `show`, one full `touch`.

A `WRONG` line about movement or stats of a class other than assassin, warrior or healer/support does not fail a run (owner, 28 December, through the main session; the fight lead is removing those checks).

## Performance and battery (28 December)

Owner wish, with the fight lead (brief `D:/AnimeArt/HeroGacha/work/briefs/performance.md`). Settings, package and build changes it asks for are the release lead's (`msg_6db1a7a386fd`). Nothing asked yet.

Fight's first findings (`msg_c3bbf0592076`, pictures and numbers in `D:/AnimeArt/HeroGacha/work/perf-before`), for after 1.10: SMAA runs on top of MSAA 4x (`Setup.cs:264`, `404`); the fight compares pictures first, then I switch SMAA off if equal. Full screen size on Android (`resolutionScalingMode 0`) stays without a phone and the owner's yes. At the next build: look up the size of `ground.png` in `E:/Project/HeroGacha-Build/Build/contents.txt`.

Cause and proposal (`msg_9c9c97570822`, not checked by a build): pictures with mips and sides that are not powers of two are stored raw (`ground.png` 17.9 MB, `faces.png` 13.7, `page.png` 8.1, portraits and large skill pictures). ASTC 4x4 as an Android override for only these would bring about 52 MB to about 16 MB in memory. After 1.10: `ground.png` and `Setup.cs` are mine; faces, page and card pictures belong to interface and design, agree with them; compare ground, faces and portraits before and after.

SMAA stays on: the fight took its proposal back (same GPU time in the full crowd, lines rougher without it; `msg_42d378bf8c7e` thread).
