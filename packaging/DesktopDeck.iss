#define MyAppName "Desktop Deck"
#ifndef AppVersion
  #error AppVersion is required
#endif
#ifndef StageDir
  #error StageDir is required
#endif
#ifndef OutputDir
  #error OutputDir is required
#endif
[Setup]
AppId={{C2FF8BC8-823E-4C62-A5CE-53F2AC0CB415}
AppName={#MyAppName}
AppVersion={#AppVersion}
AppPublisher=Desktop Deck contributors
AppPublisherURL=https://github.com/stefanleeeee/desktop-deck
DefaultDirName={localappdata}\Programs\DesktopDeck
DefaultGroupName=Desktop Deck
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.19041
OutputDir={#OutputDir}
OutputBaseFilename=DesktopDeck-{#AppVersion}-Windows-x64-Setup
SetupIconFile=DesktopDeck.ico
UninstallDisplayIcon={app}\DesktopDeck.exe
LicenseFile={#StageDir}\LICENSE
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
AppMutex=Local\DesktopDeck_User_{username}
CloseApplications=no
DisableProgramGroupPage=yes
[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"
[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе / Create desktop shortcut"; Flags: unchecked
[Files]
Source: "{#StageDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\Desktop Deck"; Filename: "{app}\DesktopDeck.exe"; Parameters: "--configure"; WorkingDir: "{app}"
Name: "{group}\Install Android via USB"; Filename: "{app}\INSTALL-ANDROID.cmd"; WorkingDir: "{app}"
Name: "{autodesktop}\Desktop Deck"; Filename: "{app}\DesktopDeck.exe"; Parameters: "--configure"; WorkingDir: "{app}"; Tasks: desktopicon
[Run]
Filename: "{app}\DesktopDeck.exe"; Parameters: "--configure"; Description: "Открыть Desktop Deck / Open Desktop Deck"; Flags: nowait postinstall skipifsilent unchecked
