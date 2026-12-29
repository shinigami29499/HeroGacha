using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/// <summary>The work behind Updates.cs in the Windows program: ask the download server, load the zip, check it, unpack it beside the game and, once the game has closed, let a small script swap the files.
/// It uses nothing of Unity, so it can be tried outside it. Its folder is .update inside the game's folder, so the swap only renames.
/// The note (Tools/release.py, publish_windows) is plain lines: build, name, size, sha256, then the patch notes as in notes.txt.</summary>
public class WindowsUpdate
{
    /// <summary>The same numbers as Updates.Step.</summary>
    public const int None = 0, Offer = 1, Loading = 2, Ready = 3, Failed = 4;
    public const string Program = "Afterquiet.exe";
    readonly string link, game; readonly int build;
    static readonly HttpClient Web = new() { Timeout = Timeout.InfiniteTimeSpan };

    int asks; volatile int answers, state; volatile bool reached, preparing; long size, loaded;
    volatile string name = "", news = "", trouble = ""; string hash = ""; int offered;

    public WindowsUpdate(string link, int build, string game) { this.link = link.TrimEnd('/'); this.build = build; this.game = game; }

    public int Step => state;
    public int Answers => answers;
    public bool Reached => reached;
    public bool Preparing => preparing;
    public long Size => Interlocked.Read(ref size);
    public long Done => Interlocked.Read(ref loaded);
    public string Name => name;
    public string News => news;
    public string Trouble => trouble;

    string Work => Path.Combine(game, ".update");

    /// <summary>Asks for the note; the number of this question comes back, and Answers reaches it when the answer is there.</summary>
    public int Ask()
    {
        int mine = ++asks;
        Task.Run(async () =>
        {
            try
            {
                using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(20));
                using var got = await Web.GetAsync(link + "/windows", stop.Token);
                if (got.StatusCode != HttpStatusCode.NotFound) { got.EnsureSuccessStatusCode(); Hear(await got.Content.ReadAsStringAsync()); }
                reached = true;
            }
            catch (Exception) { reached = false; }
            answers = mine;
        });
        return mine;
    }

    /// <summary>Takes over a note. A newer one than the one on offer takes its place, unless it is being loaded.</summary>
    public void Hear(string note)
    {
        var lines = note.Replace("\r", "").Split('\n');
        if (lines.Length < 4 || !int.TryParse(lines[0], out int newest) || !long.TryParse(lines[2], out long bytes) || lines[3].Length != 64) throw new FormatException("not a note");
        if (newest <= build || state == Loading || newest == offered && state != None) return;
        var missed = new StringBuilder(); bool take = false;
        for (int i = 4; i < lines.Length; i++)
        {
            var l = lines[i];
            if (l.StartsWith("# ")) take = int.TryParse(l.Split(' ')[1], out int b) && b > build;
            if (take) missed.Append(l).Append('\n');
        }
        offered = newest; name = lines[1]; hash = lines[3]; news = missed.ToString(); trouble = ""; Interlocked.Exchange(ref size, bytes); state = Offer;
    }

    /// <summary>Loads, checks and unpacks. A broken download goes on where it stopped.</summary>
    public Task Load()
    {
        state = Loading; preparing = false; trouble = ""; Interlocked.Exchange(ref loaded, 0);
        return Task.Run(async () =>
        {
            try
            {
                string part = Path.Combine(Work, $"{offered.ToString(CultureInfo.InvariantCulture)}.zip.part");
                try
                {
                    Directory.CreateDirectory(Work);
                    foreach (var old in Directory.GetFiles(Work, "*.zip.part")) if (old != part) File.Delete(old);
                    File.WriteAllText(Path.Combine(Work, "can write"), "");
                }
                catch (Exception e) when (e is UnauthorizedAccessException or IOException) { Fail("folder"); return; }
                long want = Size, have = File.Exists(part) ? new FileInfo(part).Length : 0;
                // The zip, and what comes out of it, which is at most some three times as large.
                if (new DriveInfo(Path.GetPathRoot(Path.GetFullPath(game))).AvailableFreeSpace < want - have + 3 * want) { Fail("space"); return; }
                if (have > want) { File.Delete(part); have = 0; }
                if (have < want) await Fetch(part, have);
                preparing = true;
                if (new FileInfo(part).Length != want) { Fail("network"); return; }
                if (Sum(part) != hash) { File.Delete(part); Fail("invalid"); return; }
                if (!Unpack(part, Path.Combine(Work, "new"))) { File.Delete(part); Fail("invalid"); return; }
                state = Ready;
            }
            catch (InvalidDataException) { Fail("invalid"); }
            catch (UnauthorizedAccessException) { Fail("folder"); }
            catch (Exception) { Fail("network"); }
        });
    }

    void Fail(string why) { trouble = why; preparing = false; state = Failed; }

    async Task Fetch(string part, long have)
    {
        using var ask = new HttpRequestMessage(HttpMethod.Get, $"{link}/zip?build={offered.ToString(CultureInfo.InvariantCulture)}");
        if (have > 0) ask.Headers.Range = new RangeHeaderValue(have, null);
        using var got = await Web.SendAsync(ask, HttpCompletionOption.ResponseHeadersRead);
        got.EnsureSuccessStatusCode();
        if (got.StatusCode != HttpStatusCode.PartialContent) have = 0;          // the whole file comes
        using var from = await got.Content.ReadAsStreamAsync();
        using var to = new FileStream(part, have > 0 ? FileMode.Append : FileMode.Create, FileAccess.Write);
        var piece = new byte[64 * 1024];
        while (true)
        {
            using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(60));          // a minute without a byte ends it
            int n = await from.ReadAsync(piece, 0, piece.Length, stop.Token);
            if (n == 0) break;
            to.Write(piece, 0, n); Interlocked.Exchange(ref loaded, have += n);
        }
    }

    static string Sum(string file)
    {
        using var sha = SHA256.Create(); using var from = File.OpenRead(file);
        return BitConverter.ToString(sha.ComputeHash(from)).Replace("-", "").ToLowerInvariant();
    }

    /// <summary>Unpacks without the one folder all of the zip lies in. False: the zip is not the game.</summary>
    static bool Unpack(string zip, string into)
    {
        if (Directory.Exists(into)) Directory.Delete(into, true);
        Directory.CreateDirectory(into);
        string root = Path.GetFullPath(into) + Path.DirectorySeparatorChar;
        using var file = File.OpenRead(zip); using var all = new ZipArchive(file, ZipArchiveMode.Read);
        foreach (var entry in all.Entries)
        {
            int cut = entry.FullName.IndexOf('/'); string rest = entry.FullName.Substring(cut + 1);
            if (rest.Length == 0 || rest.EndsWith("/")) continue;
            string target = Path.GetFullPath(Path.Combine(into, rest));
            if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return false;          // a name that leaves the folder
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            using var from = entry.Open(); using var to = File.Create(target); from.CopyTo(to);
        }
        return File.Exists(Path.Combine(into, Program));
    }

    /// <summary>Starts the script that waits for this game to close, swaps the files and starts the game again. The caller closes the game if this answers true.</summary>
    public bool Install()
    {
        try
        {
            string script = Path.Combine(Work, "swap.ps1");
            File.WriteAllText(script, Swap, new UTF8Encoding(true));
            var run = new ProcessStartInfo("powershell.exe", $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{script}\" -Id {Process.GetCurrentProcess().Id} -Game \"{game.TrimEnd('\\', '/')}\"") { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Path.GetTempPath() };
            return Process.Start(run) != null;
        }
        catch (Exception) { Fail("folder"); return false; }
    }

    /// <summary>Only what the new version brings is touched: each of its files and folders takes the place of the old one of the same name, which waits in .update/old until all are in.
    /// If one cannot be moved, everything goes back and the old game starts.</summary>
    public const string Swap = @"param([int]$Id, [string]$Game)
$ErrorActionPreference = 'Stop'
$work = Join-Path $Game '.update'
$new = Join-Path $work 'new'
$old = Join-Path $work 'old'
function Move-Patiently($from, $to) {
    for ($i = 1; ; $i++) {
        try { Move-Item -LiteralPath $from -Destination $to; return }
        catch { if ($i -ge 20) { throw }; Start-Sleep -Milliseconds 500 }
    }
}
if ($Id) {
    Wait-Process -Id $Id -Timeout 60 -ErrorAction SilentlyContinue
    if (Get-Process -Id $Id -ErrorAction SilentlyContinue) { exit 1 }
}
if (-not (Test-Path -LiteralPath (Join-Path $new 'Afterquiet.exe'))) { exit 1 }
if (Test-Path -LiteralPath $old) { Remove-Item -LiteralPath $old -Recurse -Force }
New-Item -ItemType Directory -Path $old | Out-Null
$done = @()
$good = $false
try {
    foreach ($item in @(Get-ChildItem -LiteralPath $new -Force)) {
        $at = Join-Path $Game $item.Name
        $had = Test-Path -LiteralPath $at
        if ($had) { Move-Patiently $at (Join-Path $old $item.Name) }
        $done += [pscustomobject]@{ Name = $item.Name; Had = $had }
        Move-Patiently $item.FullName $at
    }
    $good = $true
} catch {
    foreach ($d in $done) {
        $at = Join-Path $Game $d.Name
        if (-not (Test-Path -LiteralPath (Join-Path $new $d.Name))) { Move-Patiently $at (Join-Path $new $d.Name) }
        if ($d.Had) { Move-Patiently (Join-Path $old $d.Name) $at }
    }
}
$exe = Join-Path $Game 'Afterquiet.exe'
if ($Id) { Start-Process -FilePath $exe -WorkingDirectory $Game }
if ($good) { Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction SilentlyContinue } else { exit 2 }
";
}
