# RED/GREEN harness: stage 129 connection tab MVP (static).
# Pure ASCII.
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$xaml = ''
try { $xaml = Src 'MainWindow.xaml' } catch { }
Check ($xaml.Length -gt 0) 'connect.xamlRead'

# Tab exists
Check ($xaml.Contains('x:Name="BtnConnectPhone"')) 'connect.btnConnect'
Check ($xaml.Contains('x:Name="BtnDisconnectPhone"')) 'connect.btnDisconnect'
Check ($xaml.Contains('x:Name="BtnRefreshConnection"')) 'connect.btnRefresh'
Check ($xaml.Contains('x:Name="ConnectionDevicesList"')) 'connect.devicesList'
Check ($xaml.Contains('x:Name="ConnectionIpBox"')) 'connect.ipBox'
Check ($xaml.Contains('x:Name="ConnectionPortBox"')) 'connect.portBox'
Check ($xaml.Contains('x:Name="ConnectionPairingPayloadBox"')) 'connect.payloadBox'
Check ($xaml.Contains('x:Name="BtnShowPairingQr"')) 'connect.qrBtn'
Check ($xaml.Contains('x:Name="BtnCopyPairingPayload"')) 'connect.copyBtn'
Check ($xaml.Contains('ConnectionStatusDot')) 'connect.statusDot'

# Settings keys (ASCII-only checks)
$settings = ''
try { $settings = Src 'Settings.cs' } catch { }
Check ($settings.Contains('= "Phone connection";')) 'connect.locConnection'
Check ($settings.Contains('= "Not connected";')) 'connect.locNotConnected'
Check ($settings.Contains('= "QR pairing (MVP)";')) 'connect.locQrMvp'

# Service/handler files (may be added in slice)
$svc = Join-Path $PSScriptRoot '..\Desktop Schematics\Services.Connect.cs'
$ui = Join-Path $PSScriptRoot '..\Desktop Schematics\MainWindow.Connect.cs'
if (Test-Path -LiteralPath $svc) {
  $svcText = [System.IO.File]::ReadAllText($svc)
  Check ($svcText.Contains('class ConnectionService')) 'connect.serviceClass'
  Check ($svcText.Contains('BuildPairingPayload')) 'connect.pairingPayload'
}
if (Test-Path -LiteralPath $ui) {
  $uiText = [System.IO.File]::ReadAllText($ui)
  Check ($uiText.Contains('BtnConnectPhone_Click')) 'connect.handlerConnect'
  Check ($uiText.Contains('BtnShowPairingQr_Click')) 'connect.handlerQr'
}

# csproj includes (if files exist)
$csproj = ''
try { $csproj = Src 'MonitorPresets.csproj' } catch { }
if ((Test-Path -LiteralPath $svc) -and $csproj.Length -gt 0) {
  Check ($csproj.Contains('Services.Connect.cs')) 'connect.csprojService'
}
if ((Test-Path -LiteralPath $ui) -and $csproj.Length -gt 0) {
  Check ($csproj.Contains('MainWindow.Connect.cs')) 'connect.csprojUi'
}

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize

