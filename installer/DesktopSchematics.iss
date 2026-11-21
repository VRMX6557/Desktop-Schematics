; Desktop Schematics - Inno Setup script
; Version is passed by build_installer.ps1: /dAppVersion=<exe FileVersion>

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
OutputBaseFilename=desktopschematics_{#SetupSuffix}_setup
Compression=lzma2
SolidCompression=yes

[Files]
Source: "Desktop Schematics.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "MultiMonitorTool.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "DesktopOK.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "DesktopOK.ini"; DestDir: "{app}"; Flags: ignoreversion uninsneveruninstall
Source: "MultiMonitorTool.cfg"; DestDir: "{app}"; Flags: ignoreversion uninsneveruninstall
Source: "monitors.cfg"; DestDir: "{app}"; Flags: ignoreversion uninsneveruninstall
Source: "app.settings.json"; DestDir: "{app}"; Flags: ignoreversion uninsneveruninstall
Source: "app.events.json"; DestDir: "{app}"; Flags: ignoreversion uninsneveruninstall
Source: "app.ui.settings.json"; DestDir: "{app}"; Flags: ignoreversion uninsneveruninstall
Source: "presets.settings.json"; DestDir: "{app}"; Flags: ignoreversion uninsneveruninstall
Source: "icon2.png"; DestDir: "{app}"; Flags: ignoreversion uninsneveruninstall

[Dirs]
Name: "{app}\presets\presets"
Name: "{app}\presets\screenshots"
Name: "{app}\presets\icons"
Name: "{app}\windows"
Name: "{app}\hotkeys"
Name: "{app}\events"

[Tasks]
Name: desktopicon; Description: "Создать ярлык на рабочем столе"; Flags: unchecked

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
      MsgBox('Установка в Program Files невозможна: приложение записывает пресеты рядом с exe. Выберите другую папку.', mbError, MB_OK);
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
