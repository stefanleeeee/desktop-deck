# Local rollback helpers

`rollback-desktop-deck.ps1 -Serial SERIAL -Adb PATH_TO_ADB` restores a previously prepared local backup. Optional `-BackupDirectory` selects its directory; otherwise `.tools/rollback/current.json` supplies `path`.

The backup must contain `rollback-manifest.json`, Windows files, `profile/<profileName>`, a signed APK and, when Android versionCode must increase, the matching source with its isolated Android toolchain and original signing key. Manifest fields: sourceCommit, profileName, rollbackApkVersionCode, hashes [{file,sha256}]; optional apkFile, windowsDirectory and sourceDirectory. These helpers do not create backups or download private artifacts.

Before replacing anything, the helper checks hashes and refuses an open configurator. The APK is installed without uninstalling. Newer profile files are archived before restoring the saved configuration. Audio controls are not exercised. APK preparation only rebuilds the saved source with a higher package versionCode when necessary.

For a Windows reinstall, separately preserve your installed application's `data` directory (including `profiles`), any exported personal configuration, and your private `.keys` directory if you need to update an already installed APK with the same signature. None of these personal files or local `.tools/rollback` backups belongs in the public repository.

Validation: PowerShell syntax parsed. No rollback was executed for this publication.
