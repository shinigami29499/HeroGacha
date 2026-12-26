# Makes the signing key of Hero Gacha and the secret address for updates. Once, by the owner:
#   powershell -ExecutionPolicy Bypass -File E:\Project\HeroGacha\Tools\make-key.ps1
# The password is made by chance and written into a file; nobody types or sees it. An existing key is never touched.
param([string]$Folder = 'E:\Secrets\HeroGacha', [string]$Keytool = 'E:\JDK-SDK\Java\jdk-17\bin\keytool.exe', [string]$Server = 'https://api.shinigami.id.vn/api/hero-gacha/')
$ErrorActionPreference = 'Stop'
$key = Join-Path $Folder 'herogacha.keystore'; $pass = Join-Path $Folder 'password.txt'; $link = Join-Path $Folder 'link.txt'; $print = Join-Path $Folder 'fingerprint.txt'
foreach ($file in $key, $pass, $link, $print) { if (Test-Path -LiteralPath $file) { throw "$file is already there. Without the first key no update installs any more, so nothing was changed." } }
if (-not (Test-Path -LiteralPath $Keytool)) { throw "keytool is missing: $Keytool" }
New-Item -ItemType Directory -Force -Path $Folder | Out-Null

function New-Secret([int]$Bytes) {
    $raw = New-Object byte[] $Bytes; $random = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $random.GetBytes($raw) } finally { $random.Dispose() }
    -join ($raw | ForEach-Object { $_.ToString('x2') })
}

# Only this Windows account, administrators and Windows itself may read the folder.
$me = [Security.Principal.WindowsIdentity]::GetCurrent().User.Value
& icacls.exe $Folder /inheritance:r /grant:r "*${me}:(OI)(CI)F" '*S-1-5-18:(OI)(CI)F' '*S-1-5-32-544:(OI)(CI)F' | Out-Null
if ($LASTEXITCODE -ne 0) { throw 'The folder could not be closed for others.' }

[IO.File]::WriteAllText($pass, (New-Secret 24))
$quiet = $ErrorActionPreference; $ErrorActionPreference = 'Continue'        # keytool also writes plain notes to the error channel
& $Keytool -genkeypair -keystore $key -storetype PKCS12 -alias herogacha -keyalg RSA -keysize 4096 -sigalg SHA256withRSA -validity 36500 -dname 'CN=Hero Gacha' -storepass:file $pass 2>$null
$made = $LASTEXITCODE
$list = & $Keytool -list -v -keystore $key -alias herogacha -storepass:file $pass 2>$null
$ErrorActionPreference = $quiet
$found = [regex]::Match(($list -join "`n"), 'SHA256:\s*([0-9A-F:]{95})')
if ($made -ne 0 -or -not $found.Success) { throw "The key could not be made. Look into $Folder before trying again." }
[IO.File]::WriteAllText($print, $found.Groups[1].Value.Replace(':', '').ToLower())
[IO.File]::WriteAllText($link, $Server + (New-Secret 20))
Write-Host "Done: $Folder"
Write-Host 'Now copy this whole folder to a second place, such as a USB stick. If it is lost, no phone can install an update any more: the game would have to be removed first, and its progress with it.'
