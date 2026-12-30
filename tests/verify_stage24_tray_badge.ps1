# Stage 24 (variant B): tray icon color dot badge + tooltip.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0
$repo = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $repo 'Desktop Schematics'
$badgePath = Join-Path $dir 'TrayBadge.cs'
Check (Test-Path -LiteralPath $badgePath -PathType Leaf) 'file.exists'
$badge = if (Test-Path -LiteralPath $badgePath) { ReadText $badgePath } else { '' }
$app = Src 'App.xaml.cs'
$proj = Src 'MonitorPresets.csproj'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }

$prof = U @(0x41F,0x440,0x43E,0x444,0x438,0x43B,0x44C)
$scheme = U @(0x421,0x445,0x435,0x43C,0x430)

# csproj registration and order preservation
Check ($proj.Contains('<Compile Include="TrayBadge.cs" />')) 'csproj.compile'
$iColors = $proj.IndexOf('<Compile Include="TrayColors.cs" />')
$iBadge = $proj.IndexOf('<Compile Include="TrayBadge.cs" />')
$iMon = $proj.IndexOf('<Compile Include="TrayMonitors.cs" />')
Check ($iColors -ge 0 -and $iBadge -gt $iColors -and $iMon -gt $iBadge) 'csproj.order'
Check ($agg.Contains("'verify_stage24_tray_badge.ps1'")) 'agg.entry'

# TrayBadge class shape
Check ($badge.Contains('namespace MonitorPresets')) 'badge.namespace'
Check ($badge.Contains('public static class TrayBadge')) 'badge.class'
Check ($badge.Contains('public static Color ColorForName(string name)')) 'badge.forName'
Check ($badge.Contains('public static Color ColorForApplied()')) 'badge.forApplied'
Check ($badge.Contains('public static Icon Create(Color dotColor)')) 'badge.create'
Check ($badge.Contains('public static string BuildTooltip()')) 'badge.tooltip'

# Palette: fixed order of 6 colors
$palette = @('#0E8CD5', '#2E9E56', '#C9891A', '#C64545', '#0FA3A3', '#6A6A75')
$last = -1
$okOrder = $true
foreach ($hex in $palette) {
  $idx = $badge.IndexOf('"' + $hex + '"')
  if ($idx -lt 0 -or $idx -le $last) { $okOrder = $false }
  else { $last = $idx }
  Check ($badge.Contains('"' + $hex + '"')) ('palette.' + $hex.TrimStart('#'))
}
Check $okOrder 'palette.order'
Check (([regex]::Matches($badge, '#[0-9A-Fa-f]{6}')).Count -eq 6) 'palette.count'

# Deterministic hash color selection
Check ($badge.Contains('unchecked')) 'hash.unchecked'
Check ($badge.Contains('string.IsNullOrEmpty(name)')) 'hash.emptyName'
Check ($badge.Contains('return Color.Empty;')) 'hash.emptyColor'
Check ($badge.Contains('% (uint)Palette.Length')) 'hash.modulo'
Check ($badge.Contains('AppliedState.LastKind') -and $badge.Contains('AppliedState.LastTargetName')) 'applied.state'

# Icon loading and drawing
Check ($badge.Contains('pack://application:,,,/appicon.ico')) 'icon.appicon'
Check ($badge.Contains('Application.GetResourceStream')) 'icon.resourceStream'
Check ($badge.Contains('SystemIcons.Application')) 'icon.fallback'
Check ($badge.Contains('new Bitmap(32, 32')) 'draw.bitmap32'
Check ($badge.Contains('SmoothingMode.AntiAlias')) 'draw.antialias'
Check ($badge.Contains('g.DrawIcon(')) 'draw.baseIcon'
Check ($badge.Contains('g.FillEllipse(')) 'draw.dot'
Check ($badge.Contains('dotColor != Color.Empty')) 'draw.neutralNoDot'
Check ($badge.Contains('Color.FromArgb(255, 24, 24, 28)')) 'draw.darkRing'
Check ($badge.Contains('using (SolidBrush ring') -and $badge.Contains('using (SolidBrush dot')) 'draw.disposeBrushes'
Check ($badge.Contains('GetHicon()')) 'icon.getHicon'
Check ($badge.Contains('Icon.FromHandle(h)')) 'icon.fromHandle'
Check ($badge.Contains('.Clone()')) 'icon.clone'
Check ($badge.Contains('DestroyIcon(h)')) 'icon.destroyIcon'
Check ($badge.Contains('[DllImport("user32.dll"') -and $badge.Contains('static extern bool DestroyIcon(IntPtr hIcon)')) 'icon.pInvoke'
Check ($badge.Contains('ownBase') -and $badge.Contains('baseIcon.Dispose()')) 'icon.disposeBase'
Check ($badge.Contains('Bitmap') -and $badge.Contains('using (Graphics g = Graphics.FromImage(bmp))')) 'icon.disposeGdi'

# Tooltip format and 63-char limit
Check ($badge.Contains('"Desktop Schematics')) 'tooltip.base'
Check ($badge.Contains('Loc.T("' + $prof + '")')) 'tooltip.profileLabel'
Check ($badge.Contains('Loc.T("' + $scheme + '")')) 'tooltip.schemeLabel'
Check ($badge.Contains('kind == "profile"') -and $badge.Contains('kind == "scheme"')) 'tooltip.kinds'
Check ($badge.Contains('AppliedState.LastAppliedAt')) 'tooltip.time'
Check ($badge.Contains('ToString("HH:mm")')) 'tooltip.hhmm'
Check ($badge.Contains('\u00AB') -and $badge.Contains('\u00BB')) 'tooltip.quotes'
Check ($badge.Contains('\u00B7')) 'tooltip.separator'
Check ($badge.Contains('length > 63') -or $badge.Contains('Length > 63')) 'tooltip.limit63'
Check ($badge.Contains('Substring(0, 60)') -and $badge.Contains('"..."')) 'tooltip.truncate60'

# App integration: subscribe/unsubscribe, update icon/text, dispose old icon
Check ($app.Contains('AppliedState.Changed += UpdateTrayBadge')) 'app.subscribe'
Check ($app.Contains('AppliedState.Changed -= UpdateTrayBadge')) 'app.unsubscribe'
Check ($app.Contains('void UpdateTrayBadge()')) 'app.updateHandler'
Check ($app.Contains('Dispatcher.CheckAccess()') -and $app.Contains('Dispatcher.BeginInvoke')) 'app.dispatcher'
Check ($app.Contains('TrayBadge.Create(TrayBadge.ColorForApplied())')) 'app.createBadge'
Check ($app.Contains('tray.Icon = next')) 'app.setIcon'
Check ($app.Contains('tray.Text = TrayBadge.BuildTooltip()')) 'app.setTooltip'
Check ($app.Contains('trayBadgeIcon.Dispose()')) 'app.disposeIcon'
Check ($app.Contains('old.Dispose()')) 'app.disposeOldIcon'
Check ($app.Contains('trayBadgeKey') -and $app.Contains('LastKind')) 'app.cacheKey'
Check ($app.Contains('trayBadgeIcon = null')) 'app.clearIcon'
Check ($app.Contains('tray == null')) 'app.nullTrayGuard'
Check ($app.Contains('try') -and $app.Contains('Log.Write("tray badge')) 'app.errorHandling'
Check (-not $app.Contains('new System.Drawing.Icon(stream.Stream)')) 'app.noDirectIcon'
Check ($app.Contains('next.Dispose()')) 'app.disposeNextOnError'

# C# 5 compliance in TrayBadge
Check (-not ($badge -match '\$"')) 'cs5.noInterpolation'
Check (-not $badge.Contains('?.')) 'cs5.noNullCond'
Check (-not $badge.Contains('nameof(')) 'cs5.noNameof'
Check (-not ($badge -match '\bout\s+var\b')) 'cs5.noOutVar'
Check (-not ($badge -match '=>\s*\{')) 'cs5.noExprBody'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
