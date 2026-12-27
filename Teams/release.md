# Release lead

Held by: local_7d82a21d-3bea-4bc0-a823-d90fd629ab12 (Claude Code, Release lead, the id as in `STATE.md`), since 27 December 2026; the same session since it started as `apk`.

| Open task | Holder | Branch | Log | Status |
| --- | --- | --- | --- | --- |
| Release 1.3, then every finished feature | Release lead | `claude/apk-63ff67` | this note | waits: the live tests do not pass yet |
| Server started by Explorer (`76a894a`) and the notes since `a5d7aaa` into `main` | Release lead, joined by the test lead | `claude/apk-63ff67` | this note | READY, not in `main` |

Note of 27 December 2026, 23:35. Area: builds, download server, tunnel, updates. Works alone, reports to the main session. Branch `claude/apk-63ff67`, worktree `.claude/worktrees/apk-63ff67`.

## Standing rule: ship every finished feature (27 December 2026)

The owner: "apk should ship whenever possible. always picked up for each completed feature. can grouped some within 1 release if can finished together. otherwise ship it always. tell the agent to not ask me on every release". `WORKING.md` on `main`, "Taking over and shipping", point 6.

- Trigger: the test lead says a feature passed the live test and is pushed. Then build and offer, without asking anybody. Features that finish together may share one release.
- First ask the test lead for the Unity window. `release.py` commits `version.json` and the notes in `E:\Project\HeroGacha`; the test lead pushes.
- Afterwards report to the main session: the version and what is in it.
- 1.3 is the first one due, as soon as the tests pass (on 27 December 2026 they did not yet).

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

1. 1.3, as soon as the test lead says the tests passed. `link.txt` is in place, so 1.3 gets the address. Phones with 1.2 install 1.3 once by hand from the Drive: say so in the patch notes.
