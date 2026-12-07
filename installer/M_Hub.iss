#define AppName "M_Hub Manager"
#define AppVersion "0.2.0"
[Setup]
AppId=M_Hub_Manager
AppName={#AppName}
AppVersion={#AppVersion}
DefaultDirName={localappdata}\Programs\M_Hub
DefaultGroupName={#AppName}
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\dist
OutputBaseFilename=M_Hub_Setup_x64
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\M_Hub.exe
CloseApplications=yes
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\M_Hub Manager"; Filename: "{app}\M_Hub.exe"
[Run]
Filename: "{app}\M_Hub.exe"; Description: "Abrir M_Hub Manager"; Flags: nowait postinstall skipifsilent
