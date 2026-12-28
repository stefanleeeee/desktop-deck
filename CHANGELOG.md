# Changelog

## 0.8.4 Ready-to-install public release

- Fix Android screenshot/lock button taps that were drawn but never dispatched to Windows; add a plain-JVM regression test for direct button dispatch and power-confirmation exclusions.
- Open the Windows editor on first launch; add a per-user installer, self-contained portable ZIP and bundled APK/USB helper. ADB remains an official separate download. Preserve personal data during updates/uninstall.
- Refresh English/Russian README, installation, compatibility and known-limitations documentation for the current UI/features. Android4.4.2/SM-T530 is the verified device; no Android15/17 verification is claimed.
- Add a static Windows executable icon matching the current stacked logo. Runtime theme icons still follow the chosen accent.
- Screenshot testing can explicitly target an isolated local folder; no screenshots or user profiles are part of release assets.

## 0.8.3 Reference-shaped crescent

- Match the sleep icon reference: tilted crescent with upper-right cutout and centered visible contour. Both builds and hidden catalog image checked.

## 0.8.2 Sleep icon alignment

- Center the crescent path itself within its circular button on Windows and Android. Builds and hidden catalog image checked.

## 0.8.1 Widget color and sleep icon fixes

- Volume/application-volume/brightness slider fills now use the widget accent in Windows preview and Android.
- Expose standard CPU/GPU/RAM palette checkboxes for single-ring and combined monitors. Single monitors keep saved custom colors by default; selecting a custom color or bulk color disables their standard palette.
- Replace the sleep crescent with matching circular arcs on Windows and Android.
- Windows and Android builds checked. No release published, compatibility expansion, screenshot changes or live power/audio actions.

## 0.8.0 Shared colors and desktop actions

- Add profile-wide widget/tab colors, individual overrides and per-screen navigation accents.
- Add mixer application-color checkbox; use one accent when disabled. Bulk color includes system rings.
- Add compact screenshot, restart and lock widgets without modifying existing layouts. Screenshot saves one PNG per monitor under Pictures/Desktop Deck/Screenshots. Restart requires a one-use tablet confirmation; lock behaves like Win+L.
- Keep Android 4.4 support and old-profile defaults. Update both clients before adding the new widgets.
- Validation: Windows/Android builds, 12 protocol and 35 core checks plus focused fake-action/color checks. No real capture or power/lock action executed.

## 0.7.2 Themed editor dialogs

- Rebuild the widget catalog with readable cropped examples, search, descriptions and themed add buttons.
- Explain independent profiles and separate switching, renaming and creation into clear controls.
- Replace the advanced property table with labeled controls, staged edits, validation and Cancel without changes.
- Remove the global button-command editor and its entry points; existing assigned actions remain intact.
- Match tray/window icons to the editor accent and paint rounded input/tablet backgrounds without square corner artifacts.
- Validation: Windows publish and hidden snapshots of catalog, profiles, grid and mixer settings. Android and widget rendering remain unchanged.

## 0.7.1 Configurator usability fixes

- Resolve screen tabs by stable ID after profiles, Apply and history reloads instead of retaining obsolete screen objects.
- Fit the tablet to the available workspace; remove the zoom/device toolbar and move the grid toggle beside screen tabs. Redraw the entire tablet frame when resized.
- Resize selected widgets from any corner with diagonal cursors and no visible handles. Delete removes the selected widget outside text/property inputs; undo/redo remain available through header arrows.
- Separate the element list from application creation, show native app icons and widget types, and clarify profiles, drafts and button commands. Add missing inspector icons and explain automatic mixer colors.
- Validation: Windows publish and a hidden 1366x768 editor snapshot. No Android, audio, transport or power changes; interactive checks are left to the user.

## 0.7.0 Desktop creator shell

- Redesign the Windows configurator around the existing tablet preview: searchable grouped sidebar, screen tabs, tablet frame, persistent property inspector and Apply action.
- Add an orange default editor accent and a settings color picker with presets/custom colors. The preference persists with the profile; widget colors and tablet payloads remain unchanged.
- Keep application shortcuts, all widget types, resize/move, undo/redo, profiles, drafts, import/export, connection/GPU settings and diagnostics reachable. Advanced properties remain available.
- Add preview fit/zoom/scroll and a grid toggle. Selection outlines use the editor accent without altering widget rendering.
- Preserve Android and widget renderers. Android0.6.5 remains compatible; no tablet update required.
- Tag v0.6.5-before-redesign preserves the previous release. Hidden offscreen editor snapshots are available for visual review without starting a transport.

## 0.6.5 Compact controls and power buttons

- New application buttons are created at1x1, so the last free cell can be filled without resizing first.
- Microphone/mute buttons support1x1 with centered microphone/headphones vector icons and no caption/status.
- Add shutdown and sleep widget types, both resizable to1x1. Shutdown requires a tablet confirmation with a session-bound one-use token; reconnect, expiry, replay and stale configuration reject it. No restart widget.
- Power actions are tested with fake handlers only; live shutdown/sleep are left to the user.


## 0.6.4 Compact mixer columns

- Reduce mixer column width to70% of a layout cell, with a44dp minimum touch width. Keep existing swipe, volume and mute gestures.
- Match Windows preview to the Android vertical-slider mixer, including icons, output header and overflow indicator.


## 0.6.3 Compact application buttons

- Allow application buttons to shrink to a single grid cell. The caption hides automatically at1x1, the logo fits the tile and stays centered. Enlarging restores the stored caption preference.
- Match size validation and rendering on Windows and Android.


## 0.6.2 Android mixer sliders

- Mixer widget now uses vertical sliders like the master volume widget, with the app icon under each slider (the master volume column is removed; use the Master volume widget) and a horizontal scroll when columns do not fit. Slider colour is the dominant hue of the app icon at full saturation. Names are shown only for apps without an icon (cut to 10 characters plus "..."). Tap the icon to mute.
- Audio output picker uses an app-drawn dialog that looks the same on every Android version.

## 0.6.1 Windows audio-output discovery fix

- Correct IMMDeviceCollection IID used by the new mixer output selector. Opening a mixer screen previously raised InvalidCastException and reconnected the whole tablet session.
- Contain audio-output COM discovery failures and log only transitions; the remaining controls stay connected if enumeration fails.
- Add an opt-in read-only output coexistence check (`CoreTests --output-check`); Android 0.6.0 remains compatible.

## 0.6.0 Configurator and daily workflow

- Add bounded Ctrl+Z/Ctrl+Y history for layout edits, including text, move, resize and deletion.
- Replace the widget type list with illustrated cards and short descriptions.
- Add named independent profiles: create empty or copy, rename, select on Windows; a tablet header selector appears only when multiple profiles exist. Switching from the tablet is blocked while the configurator is open to protect its draft.
- Add a separate resizable Checklist widget; each line is a task, tap to mark, drag to scroll. Marks are stored on Windows.
- Add an audio output picker in the mixer header. It switches the Windows default playback output; communications output is preserved. Some applications use an explicitly configured output and may not follow the system default.
- Explain USB/Wi-Fi/COM connection failures in context. No authentication, pinned sessions or screen lock added.
- Keep native API19 rendering and bounded messages; profile catalog is negotiated for backwards compatibility.

## 0.5.1 Notes

- Include Android service refactor from merge dd2bc41.
- Add resizable Notes widget with a multiline Windows editor, wrapped plain text and local scrolling on the tablet. Notes are saved with the profile; no tablet keyboard or periodic traffic.


## 0.5.0 Wi-Fi transport

- Add a Wi-Fi (TCP) connection mode alongside USB/ADB and UART: the connection dialog takes the tablet IP and port (default 8765), with a 5-second connect timeout.
- Android server now listens on all interfaces, so USB/ADB forwarding keeps working and the tablet is also reachable over the local network. There is no authentication; use only on a trusted home network.
- Android starts Desktop Deck automatically after boot (`RECEIVE_BOOT_COMPLETED`). Open the app once after installing so Android allows the receiver; some vendor firmwares require allowing autostart manually.
- While no Windows connection exists the tablet shows its local IP address and port in the centre of the screen; the header status is now transport-neutral ("Connected").
- Monitoring refresh interval is configurable in milliseconds (100–5000) for normal and game mode in the connection dialog. Settings are renamed to `TelemetryMilliseconds` / `GameTelemetryMilliseconds`; previous `*Seconds` values are not migrated and defaults (2000 / 5000 ms) apply. Heartbeat pings are now independent of the telemetry interval (every 2 seconds).
- Fix the Windows settings dialogs: text boxes and numeric fields no longer render white text on a white background in the dark theme.
- Windows and Android must both be updated to use Wi-Fi mode.

## 0.4.1 Windows mixer discovery fix

- Fix shared MMDeviceEnumerator COM activation when master volume monitoring and session enumeration run together.
- Preserve transition-only audio/session error diagnostics and add the coexistence regression check.
- Confirm discovery and app icons on the physical tablet without changing playback volume.
- Android 0.4.0 remains compatible.

## 0.4.0 public preview

- First public source import with MIT license and generic connection defaults.
- Native Android API19 client, WinForms tray application and grid editor.
- App/shortcut/RDP launch buttons, native icons, brightness and audio controls.
- Compact paginated per-app mixer with resizable 4/6/8 touch rows.
- CPU/GPU/RAM/disk widgets, Windows media-session controls, reconnect and bounded journals.
- One persistent portable profile directory across different launch contexts.
- Modules/Assets separation, capability negotiation and optional UART/COM transport.
- Windows public connection dialog exposes ADB path and device serial explicitly.
- Development session reports, personal profiles, signatures and device IDs excluded.

Known limitations: early preview, Russian editor labels, CPU/GPU temperatures unavailable, physical UART controller unverified. Hardware checks and long performance measurements are not part of the default test command.
