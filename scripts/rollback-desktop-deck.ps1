param(
    [string]$BackupDirectory,
    [Parameter(Mandatory=$true)][string]$Serial,
    [string]$Adb='adb.exe'
)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
if(!$BackupDirectory){$BackupDirectory=(Get-Content -Raw (Join-Path $root '.tools/rollback/current.json')|ConvertFrom-Json).path}
$backup=(Resolve-Path -LiteralPath $BackupDirectory).Path
$manifest=Get-Content -Raw (Join-Path $backup 'rollback-manifest.json')|ConvertFrom-Json
foreach($item in $manifest.hashes){
    $path=Join-Path $backup $item.file
    if((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $item.sha256){throw "Rollback artifact changed: $($item.file)"}
}
& (Join-Path $PSScriptRoot 'prepare-rollback-apk.ps1') -BackupDirectory $backup -Serial $Serial -Adb $Adb
$application=Join-Path $root 'dist/windows'
$running=Get-Process DesktopDeck -ErrorAction SilentlyContinue
if($running|Where-Object {$_.MainWindowHandle -ne 0}){throw 'Сохраните изменения и выберите Выход в трее перед откатом.'}
if($running){
    $quit=Start-Process -FilePath (Join-Path $application 'DesktopDeck.exe') -ArgumentList '--quit' -WindowStyle Hidden -PassThru
    $quit.WaitForExit(5000)|Out-Null
    foreach($process in $running){if(-not $process.WaitForExit(10000)){throw 'Desktop Deck is still stopping'}}
}
# A higher package versionCode restores the old code without uninstalling or clearing tablet data.
$apk=if($manifest.apkFile){$manifest.apkFile}else{'DesktopDeck-rollback-4946774.apk'}
& $Adb -s $Serial install -r (Join-Path $backup $apk)
if($LASTEXITCODE -ne 0){throw 'Android rollback failed; Windows/profile have not been replaced'}
$previous=Join-Path $backup ('before-rollback-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $previous -Force|Out-Null
$profile=Join-Path $application ('data/'+$manifest.profileName)
New-Item -ItemType Directory -Path $profile -Force|Out-Null
foreach($name in @('config.json','draft.json','config.backup.json')){
    $current=Join-Path $profile $name
    if(Test-Path -LiteralPath $current){Copy-Item -LiteralPath $current -Destination $previous}
    $saved=Join-Path (Join-Path $backup ('profile/'+$manifest.profileName)) $name
    if(Test-Path -LiteralPath $saved){Copy-Item -LiteralPath $saved -Destination $current -Force}
    elseif(Test-Path -LiteralPath $current){Move-Item -LiteralPath $current -Destination (Join-Path $previous ('archived-'+$name))}
}
$windows=if($manifest.windowsDirectory){$manifest.windowsDirectory}else{'rollback-windows-4946774'}
$profileFolder=Join-Path $profile 'profiles'
$profileArchive=Join-Path $previous 'profiles'
if(Test-Path -LiteralPath $profileFolder){
    if(!([IO.Path]::GetFullPath($profileFolder).StartsWith([IO.Path]::GetFullPath($application).TrimEnd('\')+'\',[StringComparison]::OrdinalIgnoreCase)) -or !([IO.Path]::GetFullPath($profileArchive).StartsWith($backup.TrimEnd('\')+'\',[StringComparison]::OrdinalIgnoreCase))){throw 'Unexpected profile archive paths'}
    Move-Item -LiteralPath $profileFolder -Destination $profileArchive
}
$savedProfiles=Join-Path $backup ('profile/'+$manifest.profileName+'/profiles')
if(Test-Path -LiteralPath $savedProfiles){Copy-Item -LiteralPath $savedProfiles -Destination $profileFolder -Recurse}
Get-ChildItem -LiteralPath (Join-Path $backup $windows)|Where-Object Name -ne 'data'|Copy-Item -Destination $application -Recurse -Force
$shell=New-Object -ComObject Shell.Application
try{$shell.ShellExecute((Join-Path $application 'DesktopDeck.exe'),'', $application,'open',0)}finally{[Runtime.InteropServices.Marshal]::FinalReleaseComObject($shell)|Out-Null}
Write-Output "Restored commit $($manifest.sourceCommit) and the pre-test profile. Newer profile files were archived, not deleted."
