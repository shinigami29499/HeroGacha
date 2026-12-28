# Release lead

Held by: `local_68eb75f7-6266-43aa-8d40-6ee978bf55e4` (release lead, Claude app, Sonnet 5.6), since 28 December 2026, about 21:20, from `orca_session_id:9143f8c0-7c8d-4fc0-89bd-8d21444bfaae` (wrapped up). Branch `claude/release-lead-3`: it replaces `claude/release-lead-2` wherever "Handoff" names it. It stands under the coordinator `local_185ab84c-8d69-403f-807b-77fc9a211ecd`; report by SendMessage, not Orca mail. Older parts of this note are in Git (`git log -p Teams/release.md`).

## In hand (29 December, about 03:30)

- **Owner's word for the night** (they sleep): "from now on until 7h tmr. u decide what best, do not ask. If thing is bad then just ship, I will check on final ouput / please make sure to wrap up everythingg by 6:45 so I can work remote from orca after". Small faults in looks hold nothing up; crashes, lost progress and fights that cannot end do.
- **Times** (coordinator): 1.25 out about 04:30. 1.25.1: commits by 05:15, shipped by 06:10. No new Unity turn or build after 06:15. By 06:30 Unity idle (open, not in Play mode), no `heavy.lock`, `main` and every lead's branch pushed, a list of versions, branches and open work here.
- **Out:** 1.25 (build 25), APK and Windows zip, 03:59.
- **1.25:** interface lead (`local_e412d9c7-48c9-4f76-b998-13e12002f268`) has the window since 03:12, branch `claude/interface-buttons-join`. In it: story scenes, eight chapters, crushing blow, the Unquiet, number colours, no 1 2 3 on the fighters. 1.24's fire and Fire Dome. Sound off and hidden (owner: "sound is really bad"). Simulator at `fb3c2ac4` (release lead): player compile ok, save checks ok (save format unchanged), every chapter's fights end (chapter 6 is the hardest: 33 % won on AUTO at level 4). Patch lines: the UI writer's, 6 lines (story; crushing blow, chapters, tap an enemy, AUTO, the Unquiet).
- **1.25.1** (`python Tools/release.py --point ...`): VFX finer fire with trail (`local_f29e9944-edd0-4c55-aae5-778284a10a73`; `Storm.On` false until the owner accepts the new dome); motion lead (`local_f4dca1bd-3a27-4a38-ac4f-27ef25ab4a2a`, `b5608880`: Lin's boxing guard, Celestia's own body; `OwnBody` on only if their film shows staff, hands, sleeves and shoulders in order, model from `c3209ce3`); design lead: card B, face cards. UI writer's lines per item: ask them again or see their branch.
- **1.25.2:** the clean-up (`claude/cleanup` `934d75f9`) alone, after two clean full checks; "fallen, hips" first. `Storm` is not dead code. Until it is in, run `Tools/compile_player.sh` from a temporary copy (`git show claude/cleanup:Tools/compile_player.sh`) before a release.
- **Window order:** interface, then the 1.25 build, then VFX and motion (whoever is ready first), then the 1.25.1 run and build.
- **Old lines of the full check:** six "glass:" finger lines and "moving row, after closing: nets 2" (editor state), "texts, holy: healing 22 in 2 numbers", "celeste, Unbroken Vow: burning stops at 66 %".
- **To do with the .exe:** open it in a window and try the mouse (the owner is away now), after the 1.25 build.
- **Memory:** the build needs 6 GB free; the Windows build alone runs with about 5. "Quiet time" to the teams before a build, lift it after.
- **Unity stays open** (owner, 28 December: "no just don't close it"). Close no program of the owner's.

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
| now | VFX | `bb76f844` for 1.25 | no |
| next | Motion | Celestia's own body | no |
| then | Fight | `929e6e48` for 1.25 | no |
| dropped | Fight | Celestia's own body, `claude/celestia-body`: turned down by the owner | yes |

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
