# Builds for the phone

After every finished and tested piece of work the main session runs, on committed `main`:

```powershell
python Tools/release.py "What is new" "a second line, if needed"
```

The lines are for players: short, plain, at most 70 letters each. `--check` only looks whether everything is ready. Then push `main` (the script commits `version.json`).

## What happens

1. Version = the last one + 1 (`version.json`; name `1.<build>`).
2. The commit is checked out in a second, clean copy, `E:\Project\HeroGacha-Build`, a worktree of this repository. `Assets/Moves` is copied there, because it is not in Git. `Assets/Guest` and the assistant package never get there.
3. A Unity without a window builds there (`Release.Batch` in `Assets/Editor/Release.cs`): first the fight as always (`Setup.Build`), then the file: IL2CPP, ARM64, landscape.
4. The script signs the file with our key and checks it: key, package `com.herogacha.game`, version, not a test build, only ARM64, no loose models or logs.
5. It is copied to `E:\Project\HeroGacha-Releases`; the note `android.json` is written last. The newest five builds stay, older ones are deleted.
6. The script asks the server as a phone would and says whether the phones can load it.

If a step fails, it says `NOT RELEASED`, and neither the version nor the note changes. Unity's log: `E:\Project\HeroGacha-Build\Logs\apk.log`. What the game consists of: `Build\contents.txt` in the same copy.

## In the game

`Updates.cs` asks at the start and then at most once an hour. The Hud shows the notice on its pages, never in the fight. `Updates.java` downloads, checks size, SHA-256, package, signature and version, and opens Android's installer. No connection: nothing is said. In the editor a file `Logs/update.txt` plays it (first line `1.23`, then up to two lines of news; a line `fail` tries the error), read when the game starts.

## Why a second copy

| | Second copy | Open window (`live.sh apk`) |
| --- | --- | --- |
| Work in the window | goes on; no heavy test meanwhile | blocked for the whole build, and for the change to Android and back |
| What is in the build | exactly the commit | whatever lies in the folder; refuses as long as the assistant is in `Packages/manifest.json` |
| Memory | a second Unity, a guess of 4 to 6 GB at the peak | about 2 to 3 GB less |
| Disk on E: | a guess of 10 to 15 GB | about 5 GB |

The second copy is the way to go. The script does not begin with less than 6 GB of free memory. Times and sizes are not measured yet; write them here after the first build.

## Once: Unity's Android part

Unity Hub, Installs, 6000.6.7f1, Add modules, tick Android Build Support with OpenJDK and SDK & NDK Tools. The owner does it: Google's licence has to be accepted and Windows asks for permission. The Hub fetches 2.65 GB and needs about 9 GB on C:. The open Unity can stay open during the download; close it for the installation to be safe. It sees the new part only after a restart.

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

## Once: the key

```powershell
powershell -ExecutionPolicy Bypass -File E:\Project\HeroGacha\Tools\make-key.ps1
```

The owner runs it. It makes `E:\Secrets\HeroGacha` with the key, its password (made by chance), the fingerprint and the secret address. Copy the whole folder to a second place, such as a USB stick. If the key is lost, no phone can install an update any more: the game would have to be removed first, and its progress with it. Whoever has the folder can make updates that our phones accept. Never put it into the repository, a chat or an open cloud folder.

## Once: the server

The game is handed out by the ShinigaCim server, under an address with a random key of 40 letters, without sign-in, listed nowhere. The address is inside the APK, so whoever gets the file could find it; it keeps strangers and search engines away and is no real lock.

To change in ShinigaCim, only after the owner's yes and by a session of that project: one new file, `Backend/Apis/Controllers/HeroGachaController.cs`, and two settings, then one restart of the server. Nothing of ShinigaCim's own builds, storage or database is touched.

```csharp
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apis.Controllers;

/// <summary>
/// Hands out the builds of another project of the owner, the game Hero Gacha, without sign-in: only who knows the key in the address finds them.
/// HeroGacha:Folder is written by Tools/release.py of that project. Without both settings this answers 404 to everybody.
/// </summary>
[ApiController]
[Route("api/hero-gacha/{key}")]
[AllowAnonymous]
public class HeroGachaController(IConfiguration settings) : ControllerBase
{
    private sealed record Note(int Build, string? File);

    [HttpGet]
    public async Task<IActionResult> FindAsync(string key, CancellationToken cancellationToken)
        => await ReadAsync(key, cancellationToken) is { } text ? Content(text, "application/json") : NotFound();

    /// <summary>Without `build` the newest, for the first install in the phone's browser.</summary>
    [HttpGet("apk")]
    public async Task<IActionResult> DownloadAsync(string key, [FromQuery] int? build, CancellationToken cancellationToken)
    {
        if (await ReadAsync(key, cancellationToken) is not { } text) return NotFound();
        var note = JsonSerializer.Deserialize<Note>(text, JsonSerializerOptions.Web);
        // Never one that is newer than the note: it can still be on its way.
        var file = build is null || build == note?.Build ? note?.File : build > 0 && build < note?.Build ? $"HeroGacha-1.{build}.apk" : null;
        if (file is null || file != Path.GetFileName(file)) return NotFound();
        try
        {
            return File(new FileStream(Path.Combine(settings["HeroGacha:Folder"]!, file), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 81920, useAsync: true),
                "application/vnd.android.package-archive", file, enableRangeProcessing: true);
        }
        catch (FileNotFoundException)
        {
            return NotFound();
        }
    }

    private async Task<string?> ReadAsync(string key, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "private, no-store";
        Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
        if (settings["HeroGacha:Key"] is not { Length: >= 32 } right || settings["HeroGacha:Folder"] is not { Length: > 0 } folder) return null;
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes(right))) return null;
        var path = Path.Combine(folder, "android.json");
        return System.IO.File.Exists(path) ? await System.IO.File.ReadAllTextAsync(path, cancellationToken) : null;
    }
}
```

The settings, for the Windows account that runs the server; then open a new window and start the server there:

```powershell
[Environment]::SetEnvironmentVariable("HeroGacha__Folder", "E:\Project\HeroGacha-Releases", "User")
```

```powershell
[Environment]::SetEnvironmentVariable("HeroGacha__Key", (Get-Content E:\Secrets\HeroGacha\link.txt).Trim().Split("/")[-1], "User")
```

GitHub releases of our private repository need a sign-in on the phone, so they do not work for this.

## The first time on a phone

Open the address from `link.txt` with `/apk` at its end in the phone's browser. Android asks once whether the browser may install apps, and later once whether Hero Gacha may. Play Protect may warn about an unknown app.

## What must not go out

- `Assets/Guest`, `Assets/UnityChan`, the assistant package: the build stops if it finds one of them.
- Mixamo moves are inside the game only in Unity's own form, never as loose files.
- The check code (`Autopilot`, `*Check.cs`) is in the game. It is small, and it only starts with files or commands that a phone does not have.
- The link is for the owner and friends. Before anything is public, read Google's terms for the generated pictures again and go through `ASSETS.md`.
