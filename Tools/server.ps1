# The download server of the phones and its own Cloudflare tunnel (RELEASE.md, "The download server").
#   server.ps1 setup      once: the address, the tunnel "hero-gacha" and its name in the DNS, then start. The owner clicks "Authorize" in the browser.
#   server.ps1 start      starts the server and the tunnel, if they do not run yet. Windows Explorer starts them, not the window
#                         this is typed in, so they go on when that window, or the program around it, is closed
#   server.ps1 stop       stops these two, and nothing else
#   server.ps1 status
#   server.ps1 auto-on    start them with Windows (a shortcut in the Startup folder); auto-off takes it away
# The Cloudflared service that already runs on this PC is another tunnel and is never touched.
#   ("run" is what "start" asks Explorer for; it is not typed by hand.)
param([Parameter(Mandatory = $true)][ValidateSet("setup", "start", "run", "stop", "status", "auto-on", "auto-off")][string]$Do)
$ErrorActionPreference = "Stop"

$Name = "hero-gacha"; $HostName = "hero.shinigami.id.vn"; $Port = 8377
$Folder = "E:\Project\HeroGacha-Releases"; $Secrets = "E:\Secrets\HeroGacha"
$Link = "$Secrets\link.txt"; $Cert = "$Secrets\cert.pem"; $Credentials = "$Secrets\tunnel.json"; $Config = "$Secrets\tunnel.yml"
$Cloudflared = "C:\Program Files (x86)\cloudflared\cloudflared.exe"
$Startup = Join-Path ([Environment]::GetFolderPath("Startup")) "Hero Gacha downloads.lnk"
$Ask = "$Folder\run.lnk"; $Said = "$Folder\start.log"

function Get-Ours($program, $mark) { @(Get-CimInstance Win32_Process -Filter "Name='$program'" | Where-Object { $_.CommandLine -and $_.CommandLine.Contains($mark) }) }
function Get-Server { @(Get-Ours "pythonw.exe" "$Folder\server.py") + @(Get-Ours "python.exe" "$Folder\server.py") }
function Get-Tunnel { Get-Ours "cloudflared.exe" $Config }
function Invoke-Tunnel { & $Cloudflared tunnel --origincert $Cert @args; if ($LASTEXITCODE -ne 0) { throw "cloudflared $($args[0]) failed" } }

function Copy-Files {
    New-Item -ItemType Directory -Force $Folder, $Secrets | Out-Null
    foreach ($file in "server.py", "server.ps1") {
        if ((Join-Path $PSScriptRoot $file) -ne (Join-Path $Folder $file)) { Copy-Item (Join-Path $PSScriptRoot $file) $Folder -Force }
    }
}

# The address with its key: 40 random letters. It is written here and into the game, nowhere else, and never shown.
function New-Link {
    if (Test-Path $Link) { return }
    $letters = [char[]]"ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"
    $random = [Security.Cryptography.RandomNumberGenerator]::Create(); $one = New-Object byte[] 1; $key = ""
    while ($key.Length -lt 40) { $random.GetBytes($one); if ($one[0] -lt 248) { $key += $letters[$one[0] % 62] } }
    [IO.File]::WriteAllText($Link, "https://$HostName/$key")
}

function New-Shortcut($at, $do) {
    $shortcut = (New-Object -ComObject WScript.Shell).CreateShortcut($at)
    $shortcut.TargetPath = "powershell.exe"; $shortcut.Arguments = "-NoProfile -WindowStyle Hidden -ExecutionPolicy RemoteSigned -File `"$Folder\server.ps1`" $do"; $shortcut.WindowStyle = 7; $shortcut.Save()
}

# A program started from a terminal of an app ends with that terminal. Explorer belongs to Windows: what it starts goes on.
function Start-Ours {
    foreach ($need in $Link, $Config) { if (-not (Test-Path $need)) { throw "$need is not there: run 'server.ps1 setup' first" } }
    Copy-Files
    if (-not ((Get-Server) -and (Get-Tunnel))) {
        New-Shortcut $Ask "run"
        Start-Process explorer.exe -ArgumentList "`"$Ask`""
        for ($i = 0; $i -lt 30 -and -not ((Get-Server) -and (Get-Tunnel)); $i++) { Start-Sleep -Seconds 1 }
    }
    Show-State
}

function Start-Here {
    if (-not (Get-Server)) {
        $python = & python -c "import os,sys; print(os.path.join(os.path.dirname(sys.executable), 'pythonw.exe'))"
        Start-Process $python -ArgumentList "`"$Folder\server.py`"" -WorkingDirectory $Folder -WindowStyle Hidden
    }
    if (-not (Get-Tunnel)) {
        # Only fatal errors: the tunnel writes the whole asked address, with its key, beside every download that breaks off.
        if (Test-Path "$Folder\tunnel.log") { Remove-Item "$Folder\tunnel.log" -Confirm:$false }
        Start-Process $Cloudflared -ArgumentList "tunnel", "--config", "`"$Config`"", "--no-autoupdate", "--loglevel", "fatal", "--logfile", "`"$Folder\tunnel.log`"", "run" -WorkingDirectory $Folder -WindowStyle Hidden
    }
}

function Show-State {
    "Server: " + $(if (Get-Server) { "runs, on 127.0.0.1:$Port only" } else { "does not run (see $Folder)" })
    "Tunnel: " + $(if (Get-Tunnel) { "runs, to https://$HostName" } else { "does not run (see $Folder\tunnel.log)" })
    "Starts with Windows: " + $(if (Test-Path $Startup) { "yes" } else { "no" })
}

switch ($Do) {
    "setup" {
        Copy-Files; New-Link
        if (-not (Test-Path $Cert)) {
            $made = Join-Path $env:USERPROFILE ".cloudflared\cert.pem"
            if (-not (Test-Path $made)) {
                "The browser opens now. Sign in to Cloudflare if it asks, click the row 'shinigami.id.vn', then click 'Authorize'."
                & $Cloudflared tunnel login
                if ($LASTEXITCODE -ne 0 -or -not (Test-Path $made)) { throw "The sign-in did not finish" }
            }
            Move-Item $made $Cert
        }
        if (-not (Test-Path $Credentials)) {
            # A new PC, and the tunnel is there from before: only its file is fetched again (RECOVERY.md).
            if ("$(Invoke-Tunnel list --name $Name --output json)" -match '"id"') { Invoke-Tunnel token --cred-file $Credentials $Name }
            else { Invoke-Tunnel create --credentials-file $Credentials $Name }
        }
        # Refuses a name that exists already: no record of the domain is ever changed.
        if (-not (Test-Path $Config)) {
            Invoke-Tunnel route dns $Name $HostName
            $id = (Get-Content $Credentials -Raw | ConvertFrom-Json).TunnelID          # with the id, running it needs no certificate
            [IO.File]::WriteAllText($Config, "tunnel: $id`ncredentials-file: $($Credentials.Replace('\', '/'))`ningress:`n  - hostname: $HostName`n    service: http://127.0.0.1:$Port`n  - service: http_status:404`n")
        }
        Start-Ours
        "Check from outside: python Tools/release.py --check"
    }
    "start" { Start-Ours }
    # Nobody sees this window, so what happens is written down.
    "run" {
        $parent = (Get-CimInstance Win32_Process -Filter "ProcessId=$((Get-CimInstance Win32_Process -Filter "ProcessId=$PID").ParentProcessId)").Name
        try { Start-Here; "$(Get-Date -Format s) started, asked by $parent, starts with Windows: $(Test-Path $Startup)" | Set-Content $Said }
        catch { "$(Get-Date -Format s) failed, asked by ${parent}: $($_.Exception.Message)" | Set-Content $Said }
    }
    "stop" { @(Get-Server) + @(Get-Tunnel) | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -Confirm:$false }; Show-State }
    "status" { Show-State }
    "auto-on" {
        Copy-Files
        New-Shortcut $Startup "start"
        Show-State
    }
    "auto-off" { if (Test-Path $Startup) { Remove-Item $Startup -Confirm:$false }; Show-State }
}
