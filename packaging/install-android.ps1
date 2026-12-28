$ErrorActionPreference = 'Stop'
try {
    Add-Type -AssemblyName System.Windows.Forms
    $file = New-Object System.Windows.Forms.OpenFileDialog
    $file.Title = 'Select adb.exe from Android Platform Tools / Выбери adb.exe'
    $file.Filter = 'Android Debug Bridge|adb.exe'
    Write-Host 'Download/extract Android Platform Tools first: https://developer.android.com/tools/releases/platform-tools'
    Write-Host 'Enable USB debugging, connect a data cable and approve this computer on Android.'
    if ($file.ShowDialog() -ne 'OK') { return }
    $adb = $file.FileName
    $lines = @(& $adb devices)
    if ($LASTEXITCODE -ne 0) { throw 'ADB failed. Check the selected adb.exe.' }
    $serials = @($lines | ForEach-Object { if ($_ -match '^(\S+)\s+device$') { $Matches[1] } })
    if ($serials.Count -eq 0) { throw 'No authorized USB device. Unlock Android, allow USB debugging, check cable/driver and retry.' }
    $serial = $serials[0]
    if ($serials.Count -gt 1) {
        for ($i = 0; $i -lt $serials.Count; $i++) { Write-Host "$($i + 1): $($serials[$i])" }
        $number = 0
        if (![int]::TryParse((Read-Host 'Device number'), [ref]$number) -or $number -lt 1 -or $number -gt $serials.Count) { throw 'Invalid device number.' }
        $serial = $serials[$number - 1]
    }
    $apk = Get-ChildItem (Join-Path $PSScriptRoot 'android') -Filter '*.apk' | Select-Object -First 1
    if (!$apk) { throw 'APK missing. Extract the entire Windows package.' }
    & $adb -s $serial install -r $apk.FullName
    if ($LASTEXITCODE -ne 0) { throw 'APK install failed. Existing Android app/data were not removed.' }
    $profile = Join-Path $PSScriptRoot ('data\' + [Environment]::UserName + '\config.json')
    if (!(Test-Path -LiteralPath $profile)) {
        $app = Join-Path $PSScriptRoot 'DesktopDeck.exe'
        $process = Start-Process -FilePath $app -ArgumentList '--export-default' -PassThru -Wait
        if ($process.ExitCode -ne 0) { throw 'Could not create default profile.' }
        $export = Join-Path $PSScriptRoot 'default-config.json'
        $config = Get-Content -LiteralPath $export -Raw | ConvertFrom-Json
        $config.settings.adbPath = $adb
        $config.settings.serial = $serial
        $config.settings.connectionKind = 'usb_adb'
        New-Item -ItemType Directory -Path (Split-Path $profile) -Force | Out-Null
        $config | ConvertTo-Json -Depth 16 | Set-Content -LiteralPath $profile -Encoding UTF8
        Remove-Item -LiteralPath $export
        Write-Host 'USB settings saved for first launch.'
    } else {
        Write-Host 'Existing layout kept. Set these in Connection settings if needed:'
        Write-Host "ADB: $adb"
        Write-Host "Serial: $serial"
    }
    & $adb -s $serial shell am start -n local.desktopdeck.probe/.DeckActivity
    Write-Host 'Done. Open Desktop Deck on Windows and Android.'
} catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}
