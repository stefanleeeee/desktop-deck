param(
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][string]$Iscc
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$output = [IO.Path]::GetFullPath($OutputDirectory)
$stage = Join-Path $output 'windows'
if (Test-Path -LiteralPath $stage) { throw "Stage already exists; use a fresh output directory: $stage" }
New-Item -ItemType Directory -Path $stage -Force | Out-Null
$env:DOTNET_CLI_HOME = Join-Path $root '.tools/dotnet-home'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$dotnet = Join-Path $root '.tools/dotnet/dotnet.exe'
& $dotnet publish "$root/windows/DesktopDeck/DesktopDeck.csproj" -c Release -r win-x64 --self-contained true -o $stage --configfile "$root/NuGet.Config" -p:NuGetAudit=false -p:DebugType=None -p:DebugSymbols=false
if ($LASTEXITCODE -ne 0) { throw 'Self-contained Windows publish failed' }
& "$PSScriptRoot/build-android.ps1"
if ($LASTEXITCODE -ne 0) { throw 'Android build failed' }
$apk = "DesktopDeck-$Version-Android.apk"
Copy-Item -LiteralPath "$root/dist/DesktopDeck.apk" -Destination (Join-Path $output $apk)
New-Item -ItemType Directory -Path "$stage/android", "$stage/licenses" -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $output $apk) -Destination "$stage/android/$apk"
foreach ($name in @('LICENSE','THIRD-PARTY-NOTICES.md','README.md','README.ru.md')) {
    Copy-Item -LiteralPath (Join-Path $root $name) -Destination $stage
}
Copy-Item -LiteralPath "$root/docs/INSTALL.ru.md" -Destination "$stage/INSTALL.ru.md"
foreach ($name in @('START.cmd','INSTALL-ANDROID.cmd','install-android.ps1')) {
    Copy-Item -LiteralPath (Join-Path "$root/packaging" $name) -Destination $stage
}
$packs = @('microsoft.netcore.app.runtime.win-x64','microsoft.windowsdesktop.app.runtime.win-x64','system.io.ports','microsoft.windows.sdk.net.ref')
foreach ($pack in $packs) {
    $package = Join-Path "$root/.tools/nuget-packages" $pack
    if (!(Test-Path $package)) { continue }
    $versionFolder = Get-ChildItem $package -Directory | Sort-Object Name -Descending | Select-Object -First 1
    foreach ($license in Get-ChildItem $versionFolder.FullName -File | Where-Object Name -Match '^(LICENSE|NOTICE|THIRD-PARTY-NOTICES)') {
        Copy-Item -LiteralPath $license.FullName -Destination (Join-Path "$stage/licenses" ($pack + '-' + $license.Name))
    }
}
if (!(Get-ChildItem "$stage/licenses" -File)) { throw 'Runtime licenses missing' }
$privateDirectories = Get-ChildItem -LiteralPath $stage -Recurse -Directory | Where-Object Name -In @('data','logs','.keys','.git')
$privateFiles = Get-ChildItem -LiteralPath $stage -Recurse -File | Where-Object { $_.Extension -in @('.jks','.pfx','.pdb','.rdp') -or $_.Name -in @('config.json','draft.json','profile-user.json') }
if ($privateDirectories -or $privateFiles) { throw 'Unexpected private/development files in release stage' }
Compress-Archive -Path "$stage/*" -DestinationPath "$output/DesktopDeck-$Version-Windows-x64.zip" -CompressionLevel Optimal
& $Iscc "/DAppVersion=$Version" "/DStageDir=$stage" "/DOutputDir=$output" "$root/packaging/DesktopDeck.iss"
if ($LASTEXITCODE -ne 0) { throw 'Windows installer build failed' }
$assets = Get-ChildItem -LiteralPath $output -File | Where-Object Extension -In @('.exe','.zip','.apk')
$assets | Sort-Object Name | ForEach-Object { (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + $_.Name } | Set-Content -LiteralPath "$output/SHA256SUMS.txt" -Encoding ascii
$assets | Select-Object Name,Length
