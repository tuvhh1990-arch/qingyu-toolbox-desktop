; 晴雨工具箱 Windows 安装包（Inno Setup 6）
; 编译：ISCC.exe installer\qingyu-toolbox.iss
; 需先执行：dotnet publish UotanToolbox\UotanToolbox.csproj -c Release -r win-x64 --self-contained true -o dist\qingyu-toolbox-win-x64

#define MyAppName "晴雨工具箱"
#define MyAppNameEn "Qingyu Toolbox"
#define MyAppVersion "1.0.5"
#define MyAppPublisher "晴雨"
#define MyAppExeName "QingyuToolbox.exe"
#define MyAppUrl "https://github.com/tuvhh1990-arch/qingyu-toolbox-desktop"

[Setup]
AppId={{6B1F4C2A-9D33-4E7A-8C51-2F0B7A9E4D61}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppUrl}
AppSupportURL={#MyAppUrl}/issues
AppUpdatesURL={#MyAppUrl}/releases
DefaultDirName={autopf}\QingyuToolbox
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\dist
OutputBaseFilename=qingyu-toolbox-{#MyAppVersion}-setup
SetupIconFile=..\UotanToolbox\Assets\icon.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
MinVersion=10.0
VersionInfoVersion={#MyAppVersion}
VersionInfoProductName={#MyAppName}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription={#MyAppNameEn} Installer

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式 / Create a desktop shortcut"; GroupDescription: "快捷方式 / Shortcuts:"

[Files]
Source: "..\dist\qingyu-toolbox-win-x64\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\卸载 {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "立即运行 {#MyAppName} / Launch now"; Flags: nowait postinstall skipifsilent