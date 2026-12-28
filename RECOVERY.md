# Setting up again on a new PC

For the agent that helps the owner after this PC is gone. Read [CLAUDE.md](CLAUDE.md), [WORKING.md](WORKING.md), [START.md](START.md) and [RELEASE.md](RELEASE.md) too. Downloads and installs need the owner's yes, and the owner does every sign-in.

## What is where

| What | Where it survives | Without it |
| --- | --- | --- |
| Code, scenes, game art | GitHub, private: `shinigami29499/HeroGacha`, with Git LFS | nothing works |
| Released games, art sources | Google Drive: `HeroGacha` | the art cannot be redrawn from its sources |
| Signing key `debug.keystore` | only the owner's backup | **no phone can update the game any more** |
| `link.txt`, the secret download address | the owner's backup, and inside every APK since 1.3 | installed games never hear of updates |
| `Assets/Moves` (Mixamo moves, not in Git) | the owner's backup | download them again from Mixamo (owner signs in); the names are listed below |
| Tunnel files (`cert.pem`, `tunnel.json`, `tunnel.yml`) | not needed | `server.ps1 setup` makes them again |

## The backup, on the old PC while it lives

Run these after the game has a new move, or a new address. The folder must stay private: never share it. It is not inside `HeroGacha`, which may be shared with friends.

```powershell
New-Item -ItemType Directory -Force "I:\My Drive\HeroGacha private\Moves"
```

```powershell
Copy-Item "$env:USERPROFILE\.android\debug.keystore", "E:\Secrets\HeroGacha\link.txt" "I:\My Drive\HeroGacha private"
```

```powershell
Copy-Item "E:\Project\HeroGacha\Assets\Moves\*" "I:\My Drive\HeroGacha private\Moves" -Force
```

ShinigaCim is signed with the same key.

## Steps on the new PC

1. **Programs.** Git with Git LFS, Python 3.13, Google Drive for desktop (owner signs in), Unity Hub with Unity `6000.6.7f1` and Android Build Support (RELEASE.md, "Once: Unity's Android part"), `cloudflared`, JDK 17 in `E:\JDK-SDK\Java\jdk-17`, Android build-tools `36.0.0` in `E:\JDK-SDK\Android\SDK`.
2. **Project.**

```powershell
git clone https://github.com/shinigami29499/HeroGacha.git E:\Project\HeroGacha
```

```powershell
git -C E:\Project\HeroGacha lfs pull
```

3. **Paths.** The scripts expect `E:` for the project and the tools, and `I:\My Drive` for the Drive. If the new PC differs, change the constants at the top of `Tools/release.py`, `Tools/server.py`, `Tools/server.ps1`, and `Link` in `Assets/Editor/Release.cs`.
4. **Put back, before anything is built:**
   - `debug.keystore` to `%USERPROFILE%\.android\`. If Android tools have already made a new one there, replace it.
   - `link.txt` to `E:\Secrets\HeroGacha\`. Without it step 5 makes a new address, and games already installed never ask it.
   - `Moves` to `E:\Project\HeroGacha\Assets\Moves\`.
5. **Download server and tunnel.** The browser asks for one click: the row `shinigami.id.vn`, then "Authorize". The same command takes over the old tunnel `hero-gacha`; the key and the DNS name stay.

```powershell
E:\Project\HeroGacha\Tools\server.ps1 setup
```

```powershell
E:\Project\HeroGacha\Tools\server.ps1 auto-on
```

If it says that a record for `hero.shinigami.id.vn` already exists, the owner deletes that one record (the CNAME `hero`) in the Cloudflare dashboard, then `Remove-Item E:\Secrets\HeroGacha\tunnel.yml` and `setup` again. Touch no other record, and no other tunnel.

6. **Check.** Open the project once in Unity, then close it.

```powershell
python E:\Project\HeroGacha\Tools\release.py --check
```

The next build takes the next number by itself: it looks at `version.json` and at the folders in the Drive.

## If something is lost

**`link.txt`**, but an APK since 1.3 is in the Drive. This writes the address into the file without showing it:

```powershell
$lines = & "E:\JDK-SDK\Android\SDK\build-tools\36.0.0\aapt2.exe" dump xmltree --file AndroidManifest.xml "I:\My Drive\HeroGacha\Latest\HeroGacha.apk"; $i = ($lines | Select-String "com.herogacha.updates").LineNumber; New-Item -ItemType Directory -Force E:\Secrets\HeroGacha; [IO.File]::WriteAllText("E:\Secrets\HeroGacha\link.txt", [regex]::Match($lines[$i], "https://[A-Za-z0-9./-]+").Value)
```

**The signing key.** There is no way back. Make a new one (any first Android build does), put its SHA-256 into `FINGERPRINT` in `Tools/release.py`, and every phone has to remove the game and install it again. The progress on it is lost.

**The moves**, from Mixamo, character "X Bot", into `Assets/Moves`: `Idle`, `Center Block`, `Cross Punch`, `Falling Back Death`, `Fast Run`, `Fighting Idle`, `Head Hit`, `Hit To Body`, `Hook Punch`, `Hurricane Kick`, `Illegal Knee`, `Lead Jab`, `Mma Kick`, `Right Hook`, `Roundhouse Kick`, `Side Kick`, `Standing Dodge Forward`, `Step Hook`, `Victory`. Files are named `X Bot@Cross Punch.fbx`, only `Idle.fbx` has no prefix. `Lin Fast Run.fbx` came later and is in the backup; where it came from is not noted here.

## Not tried

Nothing on this page has been tried on a second PC. Reading the address out of an APK has not been tried either: no build with an address exists yet.
