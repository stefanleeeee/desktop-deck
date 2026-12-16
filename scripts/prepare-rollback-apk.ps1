param([string]$BackupDirectory, [string]$Serial, [string]$Adb)
$ErrorActionPreference = 'Stop'
$manifestPath = Join-Path $BackupDirectory 'rollback-manifest.json'
$manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
$package = (& $Adb -s $Serial shell dumpsys package local.desktopdeck.probe) -join "`n"
if ($LASTEXITCODE -ne 0 -or $package -notmatch 'versionCode=(\d+)') { throw 'Cannot read installed tablet version; rollback was not started.' }
$installed = [int]$Matches[1]
if ($installed -lt $manifest.rollbackApkVersionCode) { return }
$source = $manifest.sourceDirectory
if (!$source) {
    foreach ($candidate in @('source/4946774', 'source-d91')) {
        if (Test-Path -LiteralPath (Join-Path $BackupDirectory $candidate)) { $source = $candidate; break }
    }
}
if (!$source) { throw 'Rollback needs its saved source to increase Android versionCode without uninstalling.' }
$sourcePath = [IO.Path]::GetFullPath((Join-Path $BackupDirectory $source))
$backupPath = [IO.Path]::GetFullPath($BackupDirectory).TrimEnd('\') + '\'
if (!$sourcePath.StartsWith($backupPath, [StringComparison]::OrdinalIgnoreCase)) { throw 'Rollback source must stay inside the backup.' }
$androidManifest = Join-Path $sourcePath 'android/AndroidManifest.xml'
$next = $installed + 1
$xml = [IO.File]::ReadAllText($androidManifest) -replace 'versionCode="\d+"', "versionCode=`"$next`""
[IO.File]::WriteAllText($androidManifest, $xml)
Push-Location $sourcePath
try { & (Join-Path $sourcePath 'scripts/build-android.ps1') *> (Join-Path $BackupDirectory 'rollback-build.log') }
finally { Pop-Location }
$apk = if ($manifest.apkFile) { $manifest.apkFile } else { 'DesktopDeck-rollback-4946774.apk' }
Copy-Item -LiteralPath (Join-Path $sourcePath 'dist/DesktopDeck.apk') -Destination (Join-Path $BackupDirectory $apk) -Force
$manifest.rollbackApkVersionCode = $next
foreach ($entry in $manifest.hashes) {
    if ($entry.file -eq $apk) { $entry.sha256 = (Get-FileHash -LiteralPath (Join-Path $BackupDirectory $apk) -Algorithm SHA256).Hash }
}
$manifest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $manifestPath
