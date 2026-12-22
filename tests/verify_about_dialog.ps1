. "$PSScriptRoot\Verify-Lib.ps1"

# Slice of text from the first occurrence of $from up to (not including) $to.
function Slice([string]$text, [string]$from, [string]$to) {
  $i = $text.IndexOf($from)
  if ($i -lt 0) { return '' }
  $j = $text.IndexOf($to, $i)
  if ($j -lt 0) { return $text.Substring($i) }
  return $text.Substring($i, $j - $i)
}

$dir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop Schematics'
$xamlPath = Join-Path $dir 'AboutDialog.xaml'
$csPath = Join-Path $dir 'AboutDialog.xaml.cs'
$xamlExists = Test-Path -LiteralPath $xamlPath
$csExists = Test-Path -LiteralPath $csPath
$xaml = if ($xamlExists) { ReadText $xamlPath } else { '' }
$code = if ($csExists) { ReadText $csPath } else { '' }
$both = $xaml + "`n" + $code

$main = Src 'MainWindow.xaml.cs'
$settings = Src 'Settings.cs'
$csproj = Src 'MonitorPresets.csproj'
$handler = Slice $main 'BtnAbout_Click' 'EmptyViewRoot_Click'

$developer = U(1056,1072,1079,1088,1072,1073,1086,1090,1095,1080,1082)
$locDeveloper = 'Loc.T("' + $developer + '")'

Check ($xamlExists -and $csExists) 'about.filesExist'
Check ($csproj.Contains('Include="AboutDialog.xaml"') -and $csproj.Contains('Include="AboutDialog.xaml.cs"')) 'about.csprojRegistered'
Check ($handler.Contains('new AboutDialog') -and $handler.Contains('ShowDialog()')) 'about.showDialog'
Check (-not $handler.Contains('MessageBox.Show')) 'about.noMessageBox'
Check ($code.Contains($locDeveloper)) 'about.developerLocalized'
Check ($settings.Contains('"' + $developer + '", "Developer"')) 'about.developerKey'
Check ($both.Contains('https://github.com/VRMX6557') -and $both.Contains('NavigateUri') -and $both.Contains('RequestNavigate')) 'about.githubLink'
Check ($both.Contains('Key.Escape') -and $both.Contains('Close()')) 'about.escapeClose'
Check ($xaml.Contains('DynamicResource WindowBg') -and -not $xaml.Contains('StaticResource WindowBg')) 'about.resourceBinding'
Check ($xaml.Length -gt 0 -and -not $xaml.Contains('<Button')) 'about.noOkButton'

Finalize
