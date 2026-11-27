; Desktop Schematics - Inno Setup script
; Defaults come from build\version.txt (VERSION=0.0.16.24, SUFFIX=b).
; build_installer.ps1 overrides them: /dAppVersion=<FileVersion> /dSetupSuffix=0.0.16.24b.
; The defaults let the script be compiled from the IDE without /d switches.
#ifndef AppVersion
  #define AppVersion 0.0.16.24
#endif
#ifndef SetupSuffix
  #define SetupSuffix 0.0.16.24b
#endif

[Setup]
AppId={{1D614753-6910-474A-A19B-8925BE77B3C4}
AppName=Desktop Schematics
AppPublisher=Desktop Schematics
AppVersion={#AppVersion}
DefaultDirName={localappdata}\Desktop Schematics
DefaultGroupName=Desktop Schematics
PrivilegesRequired=lowest
DisableDirPage=no
UninstallDisplayIcon={app}\Desktop Schematics.exe
SetupIconFile=Desktop Schematics\appicon.ico
SourceDir=..
OutputDir=installer\Output
OutputBaseFilename=DS_{#SetupSuffix}_setup
Compression=lzma2
SolidCompression=yes
ShowLanguageDialog=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[CustomMessages]
english.DesktopIcon=Create a desktop shortcut
russian.DesktopIcon=Создать ярлык на рабочем столе
english.ProgramFilesError=Installation into Program Files is not allowed: the application writes user data next to the executable. Choose another folder.
russian.ProgramFilesError=Установка в Program Files невозможна: приложение записывает пользовательские данные рядом с exe. Выберите другую папку.

[Files]
Source: "Desktop Schematics.exe"; DestDir: "{app}"; Flags: ignoreversion
; Vosk: нативные DLL и русская модель для голосового ввода
Source: "Desktop Schematics\bin\libvosk.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "Desktop Schematics\bin\libgcc_s_seh-1.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "Desktop Schematics\bin\libstdc++-6.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "Desktop Schematics\bin\libwinpthread-1.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "Desktop Schematics\model\vosk-model-small-ru-0.22\*"; DestDir: "{app}\model\vosk-model-small-ru-0.22"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "MultiMonitorTool.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "DesktopOK.exe"; DestDir: "{app}"; Flags: ignoreversion
; Пользовательские данные не хранятся в git — установщик берёт чистые шаблоны из installer\templates.
Source: "installer\templates\DesktopOK.template.ini"; DestDir: "{app}"; DestName: "DesktopOK.ini"; Flags: ignoreversion uninsneveruninstall
Source: "installer\templates\MultiMonitorTool.template.cfg"; DestDir: "{app}"; DestName: "MultiMonitorTool.cfg"; Flags: ignoreversion uninsneveruninstall
Source: "installer\templates\monitors.template.cfg"; DestDir: "{app}"; DestName: "monitors.cfg"; Flags: ignoreversion uninsneveruninstall
Source: "installer\templates\app.settings.template.json"; DestDir: "{app}"; DestName: "app.settings.json"; Flags: ignoreversion uninsneveruninstall
Source: "installer\templates\app.events.template.json"; DestDir: "{app}"; DestName: "app.events.json"; Flags: ignoreversion uninsneveruninstall
Source: "installer\templates\app.ui.settings.template.json"; DestDir: "{app}"; DestName: "app.ui.settings.json"; Flags: ignoreversion uninsneveruninstall
Source: "installer\templates\presets.settings.template.json"; DestDir: "{app}"; DestName: "presets.settings.json"; Flags: ignoreversion uninsneveruninstall
Source: "installer\templates\icon2.template.png"; DestDir: "{app}"; DestName: "icon2.png"; Flags: ignoreversion uninsneveruninstall

[Dirs]
Name: "{app}\userdata\schemes"
Name: "{app}\userdata\screenshots"
Name: "{app}\userdata\icons_data\icons"
Name: "{app}\userdata\icons_data\icons_screenshots"
Name: "{app}\userdata\windows_data\windows"
Name: "{app}\userdata\windows_data\windows_screenshots"
Name: "{app}\hotkeys"
Name: "{app}\events"

[Tasks]
Name: desktopicon; Description: "{cm:DesktopIcon}"; Flags: unchecked

[Icons]
Name: "{autoprograms}\Desktop Schematics\Desktop Schematics.lnk"; Filename: "{app}\Desktop Schematics.exe"; IconFilename: "{app}\Desktop Schematics.exe"
Name: "{autodesktop}\Desktop Schematics.lnk"; Filename: "{app}\Desktop Schematics.exe"; IconFilename: "{app}\Desktop Schematics.exe"; Tasks: desktopicon

[Code]
function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if CurPageID = wpSelectDir then
  begin
    if Pos('PROGRAM FILES', Uppercase(WizardDirValue)) > 0 then
    begin
      MsgBox(ExpandConstant('{cm:ProgramFilesError}'), mbError, MB_OK);
      Result := False;
    end;
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
  begin
    if RegValueExists(HKEY_CURRENT_USER, 'Software\Microsoft\Windows\CurrentVersion\Run', 'MonitorPresetsApp') then
      RegDeleteValue(HKEY_CURRENT_USER, 'Software\Microsoft\Windows\CurrentVersion\Run', 'MonitorPresetsApp');
  end;
end;
