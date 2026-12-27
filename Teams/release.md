# Release lead

Held by: local_7d82a21d-3bea-4bc0-a823-d90fd629ab12 (Claude Code, Release lead, the id as in `STATE.md`), since 27 December 2026; the same session since it started as `apk`.

Note of 28 December 2026, 00:35.

## The job since 28 December

The release lead joins the teams' tested work, checks that it runs together, pushes `main`, keeps `START.md` and `ASSETS.md`, builds, and keeps the download route and the booking list of the Unity window. `WORKING.md` on `main`, "Testing" and "Taking over and shipping". Owner: "each core team should have their own tester, like a main tester team should only test for compatibily (this could even fall into realease apk team) like if problem can affect other team they they go ask that team. instead of putting all work on a final tester team".

| Open task | Holder | Branch | Log | Status |
| --- | --- | --- | --- | --- |
| Take over the window and the joining from the test lead | test lead, then release lead | `claude/test-lead-e4b414` | `Teams/test.md` there | waits for the handover; the test lead is at work |
| Release 1.3, then every finished feature | Release lead | `claude/apk-63ff67` | this note | waits: no run has passed yet |
| Join this branch (server started by Explorer `76a894a`, notes) into `main` | Release lead | `claude/apk-63ff67` | this note | at the first join |

## Booking list of the Unity window

One booking at a time. A team books with: team, commit, checks, minutes. Answer with the start time; tell the next one when the window is free. A booking not used in its turn goes to the next.

| Who | Commit, checks | From | Minutes | Done |
| --- | --- | --- | --- | --- |
| Test lead (before the bookings began) | `11caecd`: touch, demo, combo, show | 27 Dec 23:32 | run ended 28 Dec 00:31; window still its until the handover | no |
| Design (Celestia staff worker), Blender, no Unity | face-check runs; the film is booked separately | 28 Dec 00:34 | 60 | no |

A turn: in the main folder `git checkout -B unity-turn main`, merge the commit there, build and test, `git checkout main`, tell the release lead. Nobody joins into `main` while the folder is not on `main`. Uncommitted files there stay as they are.

## What to know before the first join (seen 28 December, 00:35, read only)

- Local `main` in `E:\Project\HeroGacha` holds joined game code up to `11caecd` that did not pass and is not on GitHub. **Do not push local `main` until a run passes on it.** `release.py` builds the `HEAD` of that folder, so it must be the tested one.
- `Logs\live-11caecd\touch.txt` there: 17 WRONG lines, no exception. Reading them out to the teams is the test lead's until the handover.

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
