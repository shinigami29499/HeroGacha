# Release lead

Held by: orca_session_id:fed68bfb-1806-4495-b1df-8eea90f15963 (Orca, `HG release lead`, Sonnet 5.6), since 28 December 2026, 07:40, from local_7d82a21d-3bea-4bc0-a823-d90fd629ab12. Branch `claude/release-lead` (from `claude/apk-63ff67` `ce17332`, `main` `ebed795` merged in: `de7c2b0`). Works alone, no workers.

## Now (28 December, 08:17): 1.4 is being shipped

- Fight READY `a634667` (tested in Unity as `ee10b0f`, then notes only; `msg_b0dbc2cb9370`) is joined with `main` `0c5fc58` on this branch: `19dce63`, game code identical to `a634667`.
- Waits for the heavy lock (held by the Blender worker `lin-shoulders` since 08:16).
- Then: take the lock; main folder `git merge --ff-only claude/release-lead` (the two `loop.mp4.meta` go in one commit with it); `bash Tools/live.sh refresh`, `bash Tools/live.sh build` (cuts the new recordings), start, one fight with no exception; push; close the Unity window; `python Tools/release.py` with the lines below; push; remove the lock; report the version; call interface.
- Known WRONG, minor, shipped with it (back to fight): "locks" 4 or 5 of 45000 to 64000 pictures a locked enemy fights outside the lock; "hits alone, usual" covers 0 % now and then; a thin flame of Lin's rear fist crosses her nose in the guard. Not run: phone, `demo`, `combo`, `show`, one full `touch`.

Owner, 28 December, through the main session (`msg_91289e29b52d`): decide obvious things and what you are confident suits their taste, say it in one line in READY. Still theirs: money, sign-ins, downloads and installs, deleting for good, messages to people, a new class, and what they want to see first. Tests stay as they are. 1.4 ships as soon as it passes.

## 1.4: patch notes draft (build 4)

Everything of the fight up to `a634667`, lines from its READY. Never "Knock away" in the notes: the owner's words are "push back and knockdown" (`msg_ad23c8c0af23`; the game texts are the interface lead's, 1.4 does not wait for them). No line of the draft needs it now. Action words in the plain form (push back, knock down, stun, heal), never "pushes" or "pushed" (`msg_75629aaf2ebd`).

```
"## Heroes"
"Lin has two new combos: hook, back hook, middle kick, or jab, liver shot, roundhouse kick"
"Lin stands and runs like a boxer, and her blows leave threads of fire that grow with her stacks"
"Lin, Fire Dome: the blast of a broken dome now reaches less far"
"## Fight"
"Each class now has its own health, defense, attack and range, and some can dodge or block"
"Nobody can block or dodge the last tick of burn and poison any more"
"Dragon Flame cannot throw or stun a fighter who is immune to it"
```

## The job since 28 December

The release lead joins the teams' tested work, checks that it runs together, pushes `main`, keeps `START.md` and `ASSETS.md`, builds, and keeps the download route and the booking list of the Unity window. `WORKING.md` on `main`, "Testing" and "Taking over and shipping". Owner: "each core team should have their own tester, like a main tester team should only test for compatibily (this could even fall into realease apk team) like if problem can affect other team they they go ask that team. instead of putting all work on a final tester team".

| Open task | Holder | Branch | Log | Status |
| --- | --- | --- | --- | --- |
| Take over the window and the joining from the test lead | Release lead | `claude/test-lead-e4b414` | `Teams/test.md` there, `66706ba` | done 28 December 00:35 |
| Run `demo` of `11caecd` again (its log is a copy of the `touch` log) | Release lead | main folder | this note | waits for Blender |
| Release 1.3, then every finished feature | Release lead | `claude/apk-63ff67` | this note | waits: no run has passed yet |
| Join this branch (server started by Explorer `76a894a`, notes) into `main` | Release lead | `claude/apk-63ff67` | this note | at the first join |

## 1.3 is out (28 December, 05:37)

On the Drive (`Latest`, `App versions\1.3 (2026-12-28)`) and on the download route. Phones with 1.2 install it once by hand. Not tried on a phone. Owner (05:30): work until 06:00, publish the APK, log, stand by. Build rule: build unless the app is broken or has an obvious bug; minor bugs ship and go back.

In it: `main` `ed2000f` = `11caecd`'s joins, `touch` in parts `0642bbc`, fight `0e05687`, interface `a21c741`, the `.meta` files. Check: `Logs\live-9b8025d`: 831 ok, 20 `WRONG`, one exception from the check itself (`Autopilot.cs:307`); `demo`, `combo` clean, `show` 224 pictures; screenshots looked right.

Left (went back to the teams):
- Fight: poison bar segments, deadly poison, enemy stun time, ground rim, leap check, daze, Slam and Stun recovery, crowd, dome size. Next: `591d483` (class stats), not in 1.3.
- Interface: the pause page does have the Help button (`Logs\live-a21c741\pictures\pause.png`); `help: no button` is most likely the check's fault. The help book pages were never opened in a check; two `tap on Light hit` lines.

## Queue of the Unity window

A queue, not time slots (`WORKING.md`, "The window"). Call the first at once when the window is free; on "done", pass or fail, call the next in the same turn. Not ready or no answer: it loses its place.

| Order | Team | Commit, checks | Done |
| --- | --- | --- | --- |
| before the queue | Test lead | `11caecd`: touch, demo, combo, show | yes, handed over 00:35 |
| priority | Release lead | `0642bbc`, `touch` in parts | passed 01:23, in local `main`, not pushed |
| combined | Interface `db2b0fc` + fight `5318bb2` | `touch` parts, demo, combo, show; unity-turn `4a48a1c`, logs `Logs\live-4a48a1c` | **failed** 01:40, not joined |
| done | Design | `dcbd946` pose pictures | done 01:44 |
| done | Interface | `6ce20c9`: `touch "buttons and menus"` 113 ok, 0 `WRONG`; logs `Logs\live-e66a22c` | passed 01:46, waits for the team's READY |
| now | Fight | `claude/fight-lead` on `unity-turn` (handed over by the main session, 28 December) | no |
| next | Interface | `claude/interface-lead` `3a187a6`: `touch "buttons and menus"`, `"playground"`. Holds fight code, so only after the fight work has passed and is in `main`; interface then merges `main` and names the commit | no |

Owner, 28 December, about 01:55: "build if no broken app or obvious bug. if minor bug just build then sent bug back". The main session writes it into `WORKING.md`.

### The fail of 01:40

`touch` 875 ok, 12 `WRONG`; no exception; `demo`, `combo` no `WRONG`; `show` 224 pictures.

- Interface: `soft, menu to the notes`, change between two pictures 56.4 (5.7 in the runs before).
- Fight: `status hero` and `status enemy` `asked for .2 s: 1.5 s`; `status later` bars `stun 0.00 of -1.00`; `stun, enemy: asked for .3 s: 1.93 s`; `leap, out of reach` the others fell; `reactions: gave up after 300 s` (paused, page "hero"); `fallen` heroes hips 4.6 cm.
- Known: `hits alone, usual`.
- Screens of the help book, What's new, Playground and tooltip: not looked at.

Blender is free while the window is (01:40).

A turn: in the main folder `git checkout -B unity-turn main`, merge the commit there, build and test, `git checkout main`, tell the release lead. Nobody joins into `main` while the folder is not on `main`. Uncommitted files there stay as they are.

## Known WRONG lines (of the last pushed build)

A run passes only with no `WRONG` line outside this list (`WORKING.md`, "Testing", point 6). Game code of the last push: `26fde05` (later pushes are pictures and rules).

`STATE.md` counts 14 `WRONG` for it, but that log is gone, and `Teams/fight.md` says most of them came from state left by a hung test. The list is what `Logs\last\progress.txt` shows (27 December 05:31, stops at `cyclone`):

| Check | Line |
| --- | --- |
| `hits alone` (usual, strong, cold, holy) | covers too much of the body in the picture |
| `marks` | brightness ok, `pictures 5 of 6` |
| `hold push`, `hold less` | `drawn False, closed True` |
| `areas: rim against the reach` | Attack and Danger shapes off the reach |
| `status enemy` | `longer stun` |

Anything else counts as new, also if it may be old: its area lead shows it is, then it is added here. After a pass the list is replaced by the lines of the pushed run.

A `WRONG` line about movement or stats of a class other than assassin, warrior or healer/support does not fail a run (owner, 28 December, through the main session; the fight lead is removing those checks).

## Waiting to be joined

| Branch, commit | State |
| --- | --- |
| Interface `db2b0fc` (help book, `Slab.shader` clips, Playground sign; holds `2ef234c`) | in the queue; joins after its turn passes. Commit `HudHelp.cs.meta`, `help.txt.meta` |
| Fight `2f07e6f` (pull-up around Lin's start, reactions) | not run by the fight team: it books a turn and tests it with its fixes |
| This branch (`76a894a`, notes) | at the first join |

### Patch note lines waiting for 1.3 (from the teams)

Interface, with `db2b0fc`:
- Heroes: (Dragon Flame line: drop it once `claude/lin-dome` `5e673d1` is in, pull, swirl and leap stun are removed; take the fight team's line then). Celeste is now called Celestia.
- Screens: Playground buttons are no longer cut off. Help book: classes, combat states, movement and defence. Playground: try a hero's skills and moves on dummies. Skill explanations open on a frosted dark panel. Small hero cards in the fight show the class sign and name, no number.

## What to know before the first join (28 December, 00:40)

- Main folder `E:\Project\HeroGacha`: `main` at `a220eaa`, game code as built from `11caecd`, which did not pass and is not on GitHub. **Do not push local `main` until its game code has passed.** `release.py` builds the `HEAD` of that folder, so it must be the tested one.
- `11caecd`: `touch` 904 ok, 19 WRONG, no exception; `combo` no WRONG; `show` done; `demo` to run again. The 12 lines went to the fight lead (in `Teams/test.md`).
- Unity is open there in play mode, started by the test lead's session; it may close with that session. Start command and the files never to commit: `Teams/test.md`, "The main folder".
- At the first push commit the `.meta` files of Lin's four squares and `Assets/Game/HudPlay.cs.meta`.
- `WORKING.md` on `main` (`4a8f8e7`): test only what the change can touch.

## Standing rule: ship every finished feature (27 December 2026)

The owner: "apk should ship whenever possible. always picked up for each completed feature. can grouped some within 1 release if can finished together. otherwise ship it always. tell the agent to not ask me on every release". `WORKING.md` on `main`, "Taking over and shipping", point 6.

- Trigger: the joined state passed and is pushed. Then build and offer, without asking anybody. Features that finish together may share one release.
- Close the Unity window for the build (it needs the memory). `release.py` commits `version.json` and the notes in `E:\Project\HeroGacha`; then push.
- Afterwards report to the main session: the version and what is in it.
- 1.3 is the first one due, as soon as a run passes (on 28 December 2026, 00:35, none had).

## The task, in the owner's words

"I want to set up an apk download route by fixing the ui what's new right here / * this ui not match outr project ui / * patch note is writen in horrible writing / * I want a checkde for update function / * and a notification whenever there is new update / * u can u my cloudfare domain create another tunnel if needed". Later: the server starts with Windows (yes), and a guide for a new PC. The page and the writing of the notes belong to the Interface team.

## Done

In `main` up to `2e34f1a`. Not in `main` yet: `a5d7aaa`, `ae5b441`, `76a894a` (server started by Explorer) and this note.

- Game side: `Updates.Check()` and its answers, the daily look with a notification (`UpdateJob`, `OpenNews`), downloads that go on after a break. `514e7ce`, `9b90d83`, `0db534a`
- `Tools/server.py`, `Tools/server.ps1`, `release.py` feeds the release folder and tests the address. `28b21da`, `299965c`
- Patch notes: `## ` headings and the date of a version. `d82249f`
- `RECOVERY.md`, setting up on a new PC. `2e34f1a`, `a5d7aaa`
- Tunnel `hero-gacha` and the name `hero.shinigami.id.vn` exist (the owner ran `setup`). Tested from outside with a stand-in file, then removed: size, SHA-256, a broken and resumed download, wrong address, no listing.
- Start with Windows: the shortcut "Hero Gacha downloads" is in the Startup folder.
- Backup by the owner's order: signing key, download address and `Assets/Moves` are in `I:\My Drive\HeroGacha private`, private.

## State now

- At 23:35 `server.ps1 status`: server runs, tunnel runs, starts with Windows.
- `server.ps1 start` has Windows Explorer start them (`run.lnk` in the release folder), so they no longer hang on a terminal of the app. Before that they ended twice with the terminal that started them.
- Checked: both stayed on after the app terminal tab that asked for them was closed; after `stop`, opening the Startup shortcut through Explorer brought both up (`start.log`); the outside test with a stand-in file passed again, and the file is removed.
- Nothing is published: `E:\Project\HeroGacha-Releases` holds no APK and no `android.json`. Keep it so until 1.3 (only a build that was released goes there).
- Last delivered version: 1.2 (`version.json`), without any address inside.

## Start and check

```powershell
& "E:\Project\HeroGacha-Releases\server.ps1" start
```

```powershell
& "E:\Project\HeroGacha-Releases\server.ps1" status
```

```powershell
python Tools/release.py --check
```

`--check` should say "nothing is published yet" before 1.3. "It answers 530" means the tunnel is off.

`start` may be typed anywhere. A change of `server.py` or `server.ps1` takes effect with `stop`, then `Tools/server.ps1 start` from the project (it copies both into the release folder).

## Where the secrets lie (never write the values)

`E:\Secrets\HeroGacha\`: `link.txt` (address with its key), `tunnel.json`, `tunnel.yml`, `cert.pem`. Signing key: `%USERPROFILE%\.android\debug.keystore`.

## Not tried

- Start after a restart of Windows (only the shortcut itself was opened).
- Closing the whole Claude app or ending this session.
- A restart of one of the two after it has crashed: nothing watches them until the next Windows start or `start`.
- Windows starting while the network is not up yet.
- Anything on a phone: update, notification, permission, resume, install.
- Anything in Unity: the Java and C# compile outside it only, the Android manifest was never built.
- A real `release.py` run since the changes.
- `RECOVERY.md` on a second PC, and `setup` taking over an existing tunnel.

## Next

1. 1.3, as soon as a run of the joined state passes. `link.txt` is in place, so 1.3 gets the address. Phones with 1.2 install 1.3 once by hand from the Drive: say so in the patch notes.
