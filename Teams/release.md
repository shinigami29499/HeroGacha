# Release lead

Note of 27 December 2026, 15:41. Area: builds, download server, tunnel, updates. Works alone, reports to the main session. Branch `claude/apk-63ff67`, worktree `.claude/worktrees/apk-63ff67`.

## The task, in the owner's words

"I want to set up an apk download route by fixing the ui what's new right here / * this ui not match outr project ui / * patch note is writen in horrible writing / * I want a checkde for update function / * and a notification whenever there is new update / * u can u my cloudfare domain create another tunnel if needed". Later: the server starts with Windows (yes), and a guide for a new PC. The page and the writing of the notes belong to the Interface team.

## Done (not in `main` yet)

The branch goes in through the Interface team lead with the next merge.

- Game side: `Updates.Check()` and its answers, the daily look with a notification (`UpdateJob`, `OpenNews`), downloads that go on after a break. `514e7ce`, `9b90d83`, `0db534a`
- `Tools/server.py`, `Tools/server.ps1`, `release.py` feeds the release folder and tests the address. `28b21da`, `299965c`
- Patch notes: `## ` headings and the date of a version. `d82249f`
- `RECOVERY.md`, setting up on a new PC. `2e34f1a`, `a5d7aaa`
- Tunnel `hero-gacha` and the name `hero.shinigami.id.vn` exist (the owner ran `setup`). Tested from outside with a stand-in file, then removed: size, SHA-256, a broken and resumed download, wrong address, no listing.
- Start with Windows: the shortcut "Hero Gacha downloads" is in the Startup folder.
- Backup by the owner's order: signing key, download address and `Assets/Moves` are in `I:\My Drive\HeroGacha private`, private.

## State now

- **Server and tunnel are off.** Windows has not restarted (up since 26 December, 16:02). They were started from a terminal tab of the Claude app, and that tab is gone: most likely they ended with it. This happened twice.
- Nothing is published: `E:\Project\HeroGacha-Releases` holds no APK and no `android.json`. Keep it so until 1.3.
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

Run `start` in a PowerShell window of Windows itself, not in a terminal tab of the app.

## Where the secrets lie (never write the values)

`E:\Secrets\HeroGacha\`: `link.txt` (address with its key), `tunnel.json`, `tunnel.yml`, `cert.pem`. Signing key: `%USERPROFILE%\.android\debug.keystore`.

## Not tried

- Start after a restart of Windows.
- Anything on a phone: update, notification, permission, resume, install.
- Anything in Unity: the Java and C# compile outside it only, the Android manifest was never built.
- A real `release.py` run since the changes.
- `RECOVERY.md` on a second PC, and `setup` taking over an existing tunnel.

## Next

1. When ordered: make `server.ps1 start` keep the two running after the terminal that started them is closed, and check it.
2. 1.3, only on the main session's order, after the Unity test. `link.txt` is in place, so 1.3 gets the address. Phones with 1.2 install 1.3 once by hand from the Drive: say so in the patch notes.
