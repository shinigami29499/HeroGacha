# Builds for the phone

After every finished and tested piece of work the main session runs, on committed `main`:

```powershell
D:/AnimeArt/env/Scripts/python.exe Tools/release.py "What is new" "another line, if needed"
```

The same command then makes the Windows program of that version (owner, 28 December 2026: "build .exe as well"): a zip beside the APK in the drive (`HeroGacha-1.22-windows.zip`) and `Latest\HeroGacha-windows.zip`. Unzip the whole folder and start `Afterquiet.exe`; it opens in a window of 1600 x 900, Alt+Enter gives the whole screen. `python Tools/release.py --windows` makes it again for the last version.

## Updates of the Windows game

The owner, 29 December 2026: "is it possible to setup update row for .exe?". The same line as on the phone (pause menu and the page "What's new"), from the version that first holds this; that one is unzipped by hand once.

- The build writes the address and its own number into `Afterquiet_Data/StreamingAssets/update.txt` of the built folder (never into the repository). Without the file the game asks nobody.
- `release.py` puts the zip into `E:\Project\HeroGacha-Releases` and writes `windows.txt` last; `server.py` hands out `/<key>/windows` and `/<key>/zip?build=N`. After a change of `server.py`: `server.ps1 stop`, then `setup`.
- `WindowsUpdate.cs` loads the zip into `.update` in the game's folder (a broken download goes on), checks size and SHA-256 and unpacks it. On "Install" it starts `swap.ps1`, which waits for the game to close, moves the old files aside, moves the new ones in and starts the game. If one file cannot be moved, everything goes back. Only files the new version brings are touched.
- The check guards against a damaged file. It is no signature: whoever controls the server controls what is installed, as far as HTTPS does not stop them.
- If the second in which files move is cut off (a power cut), the next update puts the old files back first; if the game no longer starts, `Repair Afterquiet.cmd` in its folder does the same and finishes the update.

The lines are the patch notes, for players: short, plain, one to six lines of at most 120 letters. An argument like `"## Heroes"` (or `"## Fight"`, `"## Screens"`) is the heading of the lines behind it and does not count. The first two also stand in the update notice and the first in the phone's notification. `--check` only looks whether everything is ready, also whether the download address answers from outside. Then push `main` (the script commits `version.json` and the patch notes).

## What happens

1. Build = the last one + 1 (`version.json`). The name is the next number (1.24, then 1.25); with `--point` in front it is a part of the last one (1.25, then 1.25.1), so from 1.25.1 on the name no longer holds the number of the build.
2. The commit is checked out in a second, clean copy, `E:\Project\HeroGacha-Build`, a worktree of this repository. `Assets/Moves` is copied there, because it is not in Git. `Assets/Guest` and the assistant package never get there.
3. A Unity without a window builds there (`Release.Batch` in `Assets/Editor/Release.cs`): first the fight as always (`Setup.Build`), then the file: IL2CPP, ARM64, landscape.
4. The script signs the file and checks it: key, package `com.herogacha.game`, version, not a test build, only ARM64, no loose models or logs.
5. It goes into the owner's Google Drive of 400 GB (owner, 27 December 2026: "I just need to u sent the apk in my drive", "make sure the apk in orgranzied folder"). Google uploads it by itself. Nothing outside `I:\My Drive\HeroGacha` is touched, and never anything of ShinigaCim.
   - `Latest\HeroGacha.apk`: always the newest one.
   - `App versions\1.12 (2026-12-27)\`: one folder for each version with `HeroGacha-1.12.apk` and `What is new.txt`. They are never deleted.

6. If `E:\Secrets\HeroGacha\link.txt` is there, the file goes into `E:\Project\HeroGacha-Releases` as well, the note about it (`android.json`) last: from that moment the phones are offered it. The newest five files stay.

A copy in the drive is looked at again for about a minute and made anew twice before the script gives up; the drive has once answered with something unfinished. If the file was built and signed but did not reach the drive, `python Tools/release.py --deliver` with the same lines hands it out without Unity.

If a step fails, it says `NOT RELEASED`, and the version does not change. Unity's log: `E:\Project\HeroGacha-Build\Logs\apk.log`. What the game consists of: `Build\contents.txt` in the same copy.

## Small updates

The owner, 29 December 2026: "I want 1 big apk and update only download next stuff". The first install is the whole APK; after that a phone loads only what changed.

- An APK holds its large parts packed (the program with deflate, Unity's data with LZ4), so one changed byte changes everything behind it. `release.py` therefore packs them anew with our own packers (`Assets/Plugins/Android/Patching.java`), then aligns and signs. The APK is about 1.4 MB larger than Unity's.
- `Tools/patch.py` compares the unpacked parts of two released files (bsdiff's idea) and writes a patch, itself packed with LZMA. Every patch is proven before it is offered: the same Java code the phone runs rebuilds the new file on this PC, byte for byte.
- `release.py` makes patches from the three versions before (`HeroGacha-1.30-from-36.patch` in `E:\Project\HeroGacha-Releases`) and names them in `android.json` under the old build number. One that is larger than 70 % of the whole file is left out. A fault here only means no patch: the release goes on.
- On the phone `Updates.java` loads the patch for its build, rebuilds the new APK from the installed one, checks size, SHA-256, package, signature and version, and opens Android's installer as before. Without a patch, with little space (it needs about 600 MB free for a short while) or with anything wrong it loads the whole file.
- A phone can use patches from the first version that holds this code; that one is still loaded whole.
- Measured on the PC, 29 December: 1.27 to 1.27.1 is 2.3 MB and 1.26.4 to 1.27 (a new hero) 23 MB, instead of 102 MB. Unity loaded data packed by our LZ4 in the Windows game. **Not tried on a phone:** how long the rebuilding takes there, and whether it has enough memory.
- After a change of `server.py`: `server.ps1 stop`, then `server.ps1 start` (it copies the new file). `release.py --check` says so if the running server does not hand out patches.

## In the game

`Updates.cs` asks at the start and then at most once an hour, and says nothing unless there is something new. The button "Check for update" (`Updates.Check()`) always answers: checking, up to date, no connection or the new version, with the time of the last answer. The Hud shows the notice on its pages, never in the fight. `Updates.java` downloads (a small update if there is one, else the whole file), checks size, SHA-256, package, signature and version, and opens Android's installer. A download that breaks off goes on where it stopped.

While the game is closed Android looks about once a day, only with a connection (`UpdateJob`), and shows one quiet notification for each new version. A tap opens the game and the page "What's new" (`OpenNews`, `Updates.TakeNews()`). From Android 13 on the player has to allow notifications: asked when they tap "Check for update", or on a page at the third start.

In the editor a file `Logs/update.txt` plays it: first line `1.23`, then the lines of news; a line `fail` breaks the first download, a line `offline` finds no connection. Without the file the answer is "up to date".

Patch notes, as in the ShinigaCim app: `Notes.cs` reads `Assets/Game/Resources/notes.txt`. `Notes.All` is the whole history for a page, `Notes.New` what to show once after an update, `Updates.Missed` what the offered update brings. The Hud draws them.

Unlike ShinigaCim the game cannot go back to an older version: there only the pages are exchanged, here Android would have to install an older file, which it refuses. An older build from the drive needs the game to be removed first, and its progress with it.

## Why a second copy

| | Second copy | Open window (`live.sh apk`) |
| --- | --- | --- |
| Work in the window | goes on if there is enough memory; with 32 GB there usually is not, so close the window for the build | blocked for the whole build, and for the change to Android and back |
| What is in the build | exactly the commit | whatever lies in the folder; refuses as long as the assistant is in `Packages/manifest.json` |
| Memory | a second Unity, a guess of 4 to 6 GB at the peak | about 2 to 3 GB less |
| Disk on E: | a guess of 10 to 15 GB | about 5 GB |

The second copy is the way to go. The script does not begin with less than 6 GB of free memory. Times and sizes are not measured yet; write them here after the first build.

## Once: Unity's Android part

Installed on 27 December 2026. To do it again: Unity Hub, Installs, 6000.6.7f1, Add modules, Android Build Support with both parts below it. Unity must be closed for it.

What the Hub fetches, from `modules.json` of the editor, if it ever has to be done by hand, in this order. Folders are under `Editor\Data\PlaybackEngines\AndroidPlayer`. Checksums of the Google files are from `https://dl.google.com/android/repository/repository2-3.xml`.

| File | MB | Checksum | Goes to |
| --- | --- | --- | --- |
| `https://download.unity3d.com/download_unity/b22767f04f04/TargetSupportInstaller/UnitySetup-Android-Support-for-Editor-6000.6.7f1.exe` | 1331 | md5 `8fdf5224fa67e6d5a9901038358e610e` | installer, folder of the editor |
| `https://download.unity3d.com/download_unity/open-jdk/open-jdk-win-x64/jdk17.0.18-8_15e8817d1f5db6db3571ebe7430ef37f7fa8e60e8ff6f3e18ca1cb4c29f78774.zip` | 118 | none given | `OpenJDK` |
| `https://dl.google.com/android/repository/android-ndk-r27c-windows.zip` | 782 | sha1 `ac5f7762764b1f15341094e148ad4f847d050c38` | `NDK` (without the folder `android-ndk-r27c`) |
| `https://dl.google.com/android/repository/commandlinetools-win-12266719_latest.zip` | 143 | sha1 `32787c10f55911fd109848906b1275723e79f659` | `SDK\cmdline-tools\16.0` |
| `https://dl.google.com/android/repository/cmake-3.22.1-windows.zip` | 16 | sha1 `292778f32a7d5183e1c49c7897b870653f2d2c1b` | `SDK\cmake\3.22.1` |
| `https://dl.google.com/android/repository/build-tools_r36_windows.zip` | 59 | sha1 `f16ccffd34de8790dede813a6c7d8e2c11a27b50` | `SDK\build-tools\36.0.0` |
| `https://dl.google.com/android/repository/platform-36_r02.zip` | 66 | sha1 `2c1a80dd4d9f7d0e6dd336ec603d9b5c55a6f576` | `SDK\platforms\android-36` |

`platform-tools` 37.0.1, `build-tools` 36 and `platform-36` are also in `E:\JDK-SDK\Android\SDK`. The Hub adds the platforms 34 and 37 too. We do not point Unity to that folder: it lacks two parts, and ShinigaCim builds with it.

The first build also fetches the usual Android libraries from Google and Maven into `E:\JDK-SDK\Gradle`, a guess of a few hundred MB.

## The key

As ShinigaCim does (owner, 27 December 2026: "no need encrypt"): the test key of this PC, `C:\Users\hangu\.android\debug.keystore`. Nobody has to make or remember anything. If the file is lost or made anew, no phone can install an update of either app any more; the script notices a changed one and stops.

## The download server

Setting it all up again on a new PC: [RECOVERY.md](RECOVERY.md). Ordered by the owner on 27 December 2026. Separate from ShinigaCim: nothing of its server, tunnel or DNS records is touched.

| Part | Where |
| --- | --- |
| Server, `Tools/server.py` | runs from a copy in `E:\Project\HeroGacha-Releases`, on `127.0.0.1:8377` only |
| Tunnel `hero-gacha`, a second `cloudflared` | `https://hero.shinigami.id.vn`, settings in `E:\Secrets\HeroGacha\tunnel.yml` |
| Address with its key of 40 letters | `E:\Secrets\HeroGacha\link.txt`, and inside the APK |

It answers only GET and HEAD, only the note and the files the note names, with ranges; everything else is "not found". Nothing is listed, and no log holds the key (the tunnel logs fatal errors only: at other levels it writes the whole address beside a broken download). Whoever gets the APK file can read the address in it: it keeps strangers and search engines away and is no real lock. The phones reach it only while this PC is on.

Once, to set it up; the browser asks for one click, on the row `shinigami.id.vn` and then "Authorize":

```powershell
E:\Project\HeroGacha\Tools\server.ps1 setup
```

Then `server.ps1 start`, `stop`, `status`. `start` asks Windows Explorer to run the two (through `run.lnk`), so they go on when the window it was typed in, or the program around it, is closed; `start.log` says when and by whom. `server.ps1 auto-on` starts both with Windows (a shortcut in the Startup folder), `auto-off` takes it away. After a change of `server.py`: `stop`, then `setup` again (it copies the new file and keeps everything else).

The key, `tunnel.json`, `tunnel.yml` and `cert.pem` in `E:\Secrets\HeroGacha` are secrets: never in Git, a log or a message. A new key or address reaches the phones only through a new build, installed by hand.

## The first time on a phone

Open the Google Drive app, folder `HeroGacha / Latest`, and tap `HeroGacha.apk`. Android asks once whether Google Drive may install apps. Play Protect may warn about an unknown app. The progress stays when a newer file goes over the old one.

Versions up to 1.2 hold no address: the first one with it has to be installed by hand like this, once. After that the game updates itself and asks once whether Hero Gacha may install apps.

## What must not go out

- `Assets/Guest`, `Assets/UnityChan`, the assistant package: the build stops if it finds one of them.
- Mixamo moves are inside the game only in Unity's own form, never as loose files.
- The check code (`Autopilot`, `*Check.cs`) is in the game. It is small, and it only starts with files or commands that a phone does not have.
- The folder in the drive is for the owner and friends. Before anything is public, read Google's terms for the generated pictures again and go through `ASSETS.md`.
