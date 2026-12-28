# Desktop Deck

Turn an Android tablet or phone into a touch control panel for Windows. Native Android Views + C# / WinForms; USB or trusted local Wi-Fi. MIT licensed.

**[Download v0.8.4](https://github.com/stefanleeeee/desktop-deck/releases/tag/v0.8.4)** · **[Русская инструкция](README.ru.md)** · [Installation](docs/INSTALL.ru.md) · [Known limitations](docs/KNOWN_ISSUES.md)

## What to download

| Device | File | What to do |
| --- | --- | --- |
| Windows 10/11 x64 | `DesktopDeck-0.8.4-Windows-x64-Setup.exe` | Run the per-user installer. .NET is included. |
| Windows, portable | `DesktopDeck-0.8.4-Windows-x64.zip` | Extract everything to a writable folder and run `START.cmd`. |
| Android 4.4+ | `DesktopDeck-0.8.4-Android.apk` | Install the APK and open Desktop Deck. |

Use **release assets**, not GitHub's automatic “Source code” archives. You do not need Java, a .NET SDK, Visual Studio or a source build.

## First connection

1. Install Windows and Android components. The Windows editor opens on first launch; later, double-click its tray icon.
2. **USB:** download/extract [official Android Platform Tools](https://developer.android.com/tools/releases/platform-tools), enable USB debugging and approve the computer on Android. Run `INSTALL-ANDROID.cmd` from the Windows app folder (also in its Start-menu group), select `adb.exe`, and follow the prompts. The helper installs the bundled APK and configures a **new** USB profile automatically. Existing layouts are kept.
3. Open Desktop Deck on Android. For an existing Windows profile, use **gear → Подключение и мониторинг…** to set the ADB path and device serial printed by the helper; click **Готово — сохранить в черновик**, then **Применить**.
4. **Wi-Fi alternative:** install the APK directly, open it and enter its displayed IP/port in Windows connection settings. No ADB is needed for this mode. Use a trusted private network: Wi-Fi transport currently has no authentication/encryption. Do not expose it to the Internet.

No ADB reverse, Wi-Fi ADB, account or cloud service is required. Some USB devices need their manufacturer's Windows driver. The app cannot bypass Android's debugging consent.

## Features

- Launch EXEs, shortcuts, folders and RDP connections with native application icons. Compact buttons fit one grid cell.
- Master/application volume, microphone, tablet brightness and a scrollable audio mixer with output selection.
- CPU/GPU/RAM, disks, Windows media controls, notes and persistent task checklists.
- Multiple screens and independent profiles. Drag to move; resize from **any corner**. Delete removes a selected widget outside text fields. Header arrows undo/redo.
- Dark editor with configurable accent, individual widget colors, bulk widget/tab colors and mixer/monitor palette switches.
- Screenshot button: one PNG per monitor under **Pictures / Desktop Deck / Screenshots / date-time**. No Snipping Tool. Lock, sleep, shutdown and restart buttons; shutdown/restart require tablet confirmation.
- Logical Modules and image Assets are separate; optional UART/COM needs compatible firmware and remains experimental.

Click **Применить** to send edits to Android. “Сохранить без применения” saves a Windows draft only. Profiles store separate screen/widget layouts; one profile is enough for most users.

## Compatibility — what is actually verified

- Windows x64 only, Windows 10/11 (minimum build 19041; a current supported Windows version is recommended). Windows packages include .NET 10.
- Android **4.4 / API 19 minimum**; Android 4.0–4.3 are unsupported. The APK uses native Java Views and contains no ABI-specific native libraries.
- Physical USB operation is verified on **Samsung SM-T530, Android 4.4.2**. Android 15/17 and other devices are **not claimed as verified** for this release. `minSdk` is a minimum, not a guarantee for every later OS or vendor firmware.
- This is an early public release, not a promise of universal device compatibility. Please report your model, exact Android version and connection mode with bug reports.

Read [known limitations](docs/KNOWN_ISSUES.md), including media-player support, hardware-counter availability and Android background restrictions.

## Update and keep your layout

Exit via the Windows tray before updating. Back up the entire `data` folder beside the EXE. The installer replaces application files in its install folder; it does not package or delete your personal `data` files. Portable users replace application files while keeping `data`. When moving between portable and installed copies, copy `data` explicitly or use profile export/import.

Update Android with the new APK over the old app. Do not uninstall first. APKs signed with another key cannot update this package; local source builds use their own key. Keep your Windows profile before changing distributions.

Windows downloads are not Authenticode-signed; Windows may show an unknown-publisher warning. SHA-256 sums accompany the assets. Android APKs are signed with the maintainer's retained development certificate (v1/v2 signing for old Android).

## Development

```powershell
./scripts/bootstrap.ps1
./scripts/build-all.ps1
./scripts/test.ps1
```

Tools stay under `.tools`, keys under `.keys` (not Git). See [BUILD.md](docs/BUILD.md) for self-contained packaging and installer builds. Developers need PowerShell 7; end users do not.

A previous, user-authorized daily-use screenshot is in [docs/images/daily-use.png](docs/images/daily-use.png); it shows an older UI, personal application choices and telemetry at capture, not bundled apps or a current benchmark. No new personal screenshots or profiles are included in this release.

[Issues](https://github.com/stefanleeeee/desktop-deck/issues) · [Contributing](CONTRIBUTING.md) · [MIT license](LICENSE) · [Third-party notices](THIRD-PARTY-NOTICES.md)
