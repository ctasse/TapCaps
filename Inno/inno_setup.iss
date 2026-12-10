#define MyAppName "Tap Caps"
#define MyAppVersion GetEnv("APP_VERSION")
#define MyAppPublisher "honue"
#define MyAppURL "https://github.com/honue/TapCaps"
#define MyAppExeName "TapCaps.exe"

[Setup]
AppId={{5D899D85-4249-4B77-A2F0-83FB8540DA74}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}

; ✅ 用系统 Program Files（不要写死盘符）
DefaultDirName={autopf}\{#MyAppName}

UninstallDisplayIcon={app}\{#MyAppExeName}
DisableProgramGroupPage=yes
PrivilegesRequiredOverridesAllowed=dialog

OutputBaseFilename=TapCaps_Setup_{#MyAppVersion}

; ✅ 相对路径
SetupIconFile=..\TapCaps.ico

SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "chinesesimplified"; MessagesFile: ".\ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Registry]
; 卸载时清理开机自启项（运行时会写入 HKCU Run）
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "TapCaps"; Flags: uninsdeletevalue

[Files]
; ✅ CI 构建输出目录（WPF 版本）
Source: "..\Build\Wpf\Release\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
