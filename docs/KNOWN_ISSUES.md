# Known limitations — 0.8.4

- **Verified hardware:** Samsung SM-T530, Android 4.4.2, USB/ADB. Android 15/17 and every vendor firmware are not claimed as tested. Minimum API19 does not guarantee every later device. Modern Android may restrict boot/background startup; open the Android app manually if needed.
- **Windows:** x64, minimum build19041. Use a currently supported Windows version. ARM64/x86 native builds and macOS/Linux hosts are not provided. Windows artifacts are not Authenticode-signed.
- **Wi-Fi:** raw local TCP, no authentication or encryption. Only use a trusted private network. Do not forward the port to the Internet. Network/firewall isolation can prevent connection. No discovery or Internet relay.
- **USB:** requires a data cable, USB debugging authorization and sometimes an OEM Windows driver. ADB is downloaded separately; the app cannot approve debugging for you. USB/UART/Wi-Fi are alternative transports, not simultaneous multi-device control.
- **Monitoring:** CPU/GPU temperature may display N/A. GPU counters depend on driver/adapter selection. CPU Utility and Task Manager sampling may differ. No FPS/resource-use guarantee is made.
- **Media:** the player must publish a Windows media session. Application mixer entries require an audio session. Audio endpoints/sessions can disappear when applications close or outputs change.
- **Screenshot:** saves local PNGs of the Windows desktop, one per monitor. Secure/protected desktops and DRM-protected content may be unavailable or black. It does not upload images. Release0.8.4 fixes the missing Android click dispatch for screenshot/lock buttons; earlier versions could display these buttons without sending the command.
- **Power:** shutdown/restart require a short-lived tablet confirmation. Sleep depends on the Windows power configuration. No power action was executed by the agent for release testing.
- **UART:** protocol/code exist, but physical ESP/CH firmware integration is unverified. A bare USB-UART bridge is not sufficient.
- **Updates:** profiles are portable `data/<Windows username>` beside the EXE. Installer and portable folders are separate; copy/export profiles explicitly when switching. APK signing keys must match to update over an existing app.

Report model, exact OS/app versions, connection mode, steps and a short reviewed log to GitHub Issues. Do not upload personal profiles or unreviewed screenshots. Old0.4.1 mixer COM-discovery notes are historical, not the current installation instructions.
