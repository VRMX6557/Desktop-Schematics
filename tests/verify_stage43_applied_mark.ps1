$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
# Stage 43: applied-now round badge in lists (variant B). Pure ASCII.
$fail = 0

$state = Src 'AppliedState.cs'
$app = Src 'App.xaml.cs'
$main = Src 'MainWindow.xaml.cs'
$prof = Src 'MainWindow.Profiles.cs'
$ico = Src 'MainWindow.Icons.cs'
$win = Src 'MainWindow.Windows.cs'
$sch = Src 'MainWindow.Scheme.cs'
$st = Src 'Settings.cs'
$conn = Src 'Services.Connect.cs'
$xaml = Src 'MainWindow.xaml'
$aggPath = Join-Path $PSScriptRoot 'run_verify_all.ps1'
$agg = if (Test-Path -LiteralPath $aggPath) { ReadText $aggPath } else { '' }
$lbl = U @(0x41F,0x440,0x438,0x43C,0x435,0x43D,0x435,0x43D,0x43E,0x20,0x441,0x435,0x439,0x447,0x430,0x441)
$badge = [string][char]0x2713

# 1. Apply completion records AppliedState.
Check ($app.Contains('string appliedProfile = null')) 'app.profileParam'
Check ($app.Contains('string profileName = null')) 'app.bindingProfileParam'
$stateSrc = Src 'AppliedState.cs'
Check ($stateSrc.Contains('public static void SetScheme(')) 'state.setSchemeUsed'
Check ($stateSrc.Contains('public static void SetIcons(')) 'state.setIconsUsed'
Check ($stateSrc.Contains('public static void SetWindows(')) 'state.setWindowsUsed'
Check ($stateSrc.Contains('public static void SetProfile(')) 'state.setProfileUsed'
Check ($app.Contains('AppliedState.RecordApply(')) 'state.recordApplyUsed'
Check ($app.Contains('RecordApplied(')) 'app.recordHelper'
Check ($app.Contains('if (applySucceeded) RecordApplied(')) 'app.recordOnSuccess'
Check ($app.Contains('bool applySucceeded = false;')) 'app.successFlag'
Check ($app.Contains('appliedProfile: profileName')) 'app.bindingToScheme'
Check ($app.Contains('h.profileMode ? h.profile : null')) 'app.hotkeyProfile'
Check ($app.Contains('e.profileMode ? e.profile : null')) 'app.eventProfile'
Check ($app.Contains('profileName: name')) 'app.trayProfile'
Check ($app.Contains('AppliedState.SetWindows(name);')) 'app.trayWindows'
Check ($prof.Contains('profileName: p.name')) 'profiles.applyProfileName'
Check ($conn.Contains('cmd == "APPLY_PROFILE" ? arg : null')) 'connect.profile'
Check ($conn.Contains('AppliedState.SetWindows(')) 'connect.windows'

# 2. Manual icon/window apply direct paths.
Check ($ico.Contains('IconLayoutStore.Load(name);') -and $ico.Contains('AppliedState.SetIcons(name);')) 'icons.btnLoadSet'
Check ($ico.Contains('AppliedState.SetIcons(icon);')) 'icons.applySet'
Check ($win.Contains('AppliedState.SetWindows(name);')) 'windows.btnLoadSet'
Check ($win.Contains('WindowLayoutStore.IsAlreadyApplied(layout)')) 'windows.alreadyAppliedKept'
Check ($sch.Contains('AppliedState.SetScheme(')) 'scheme.editorApplySet'

# 3. List item models carry Applied with INPC.
Check ($st.Contains('public sealed class MarkedName : INotifyPropertyChanged')) 'marked.inpc'
Check ($st.Contains('public bool Applied')) 'marked.applied'
Check ($st.Contains('new PropertyChangedEventArgs("Applied")')) 'marked.notify'
Check ($st.Contains('{ "' + $lbl + '", "Applied now" }')) 'marked.locEn'
Check ($prof.Contains('class ProfileItem : INotifyPropertyChanged')) 'profileItem.inpc'
Check ($prof.Contains('public bool Applied')) 'profileItem.applied'
Check ($main.Contains('class IconItem : INotifyPropertyChanged')) 'iconItem.inpc'
Check ($main.Contains('class WindowItem : INotifyPropertyChanged')) 'windowItem.inpc'

# 4. Round accent badge with checkmark and tooltip in all four templates.
$badgeCount = ([regex]::Matches($xaml, [regex]::Escape('ToolTip="' + $lbl + '"'))).Count
Check ($badgeCount -ge 4) 'xaml.badgeTooltipCount'
Check (([regex]::Matches($xaml, [regex]::Escape('Text="' + $badge + '"'))).Count -ge 4) 'xaml.badgeGlyph'
Check (([regex]::Matches($xaml, [regex]::Escape('Background="{DynamicResource Accent}"'))).Count -ge 4) 'xaml.badgeAccent'
Check (([regex]::Matches($xaml, [regex]::Escape('Visibility="{Binding Applied, Converter={StaticResource MarksVisible}}"'))).Count -ge 4) 'xaml.badgeAppliedBinding'
Check (([regex]::Matches($xaml, 'CornerRadius="9"')).Count -ge 4) 'xaml.badgeRound'
Check (([regex]::Matches($xaml, 'Width="17" Height="17"')).Count -ge 4) 'xaml.badgeSize'
Check ($xaml.Contains('x:Name="ProfilesList"') -and $xaml.Contains('x:Name="SchemePicker"') -and
       $xaml.Contains('x:Name="IconList"') -and $xaml.Contains('x:Name="WindowList"')) 'xaml.fourListsKept'
Check ($xaml.Contains('DisplayName.Text') -and $xaml.Contains('MarkIcon')) 'xaml.marksKept'

# 5. MainWindow subscribes to AppliedState.Changed and refreshes marks.
Check ($main.Contains('AppliedState.Changed += AppliedState_Changed;')) 'main.subscribe'
Check ($main.Contains('AppliedState.Changed -= AppliedState_Changed;')) 'main.unsubscribe'
Check ($main.Contains('void RefreshAppliedMarks()')) 'main.refreshMarks'
Check ($main.Contains('AppliedState.IsApplied("profile"') -and $main.Contains('AppliedState.IsApplied("icons"') -and
       $main.Contains('AppliedState.IsApplied("windows"') -and $main.Contains('AppliedState.IsApplied("scheme"')) 'main.isAppliedKinds'
Check ($main.Contains('Dispatcher.CheckAccess()')) 'main.dispatcher'
Check ($prof.Contains('RefreshAppliedMarks();')) 'profiles.refresh'
Check ($ico.Contains('RefreshAppliedMarks();')) 'icons.refresh'
Check ($win.Contains('RefreshAppliedMarks();')) 'windows.refresh'
Check ($sch.Contains('RefreshAppliedMarks();')) 'scheme.refresh'

# 6. C# 5 constraints on touched files.
foreach ($pair in @(
    @('App.xaml.cs', $app), @('MainWindow.xaml.cs', $main), @('MainWindow.Profiles.cs', $prof),
    @('MainWindow.Icons.cs', $ico), @('MainWindow.Windows.cs', $win), @('MainWindow.Scheme.cs', $sch),
    @('Settings.cs', $st), @('Services.Connect.cs', $conn))) {
    Check (-not ($pair[1] -match '\$"')) ('csharp5.noInterpolation.' + $pair[0])
    Check (-not ($pair[1].Contains('?.'))) ('csharp5.noNullCond.' + $pair[0])
    Check (-not ($pair[1].Contains('nameof('))) ('csharp5.noNameof.' + $pair[0])
}

Check ($agg.Contains("'verify_stage43_applied_mark.ps1'")) 'agg.entry'
Check ($app.Contains('AppliedState.RecordApply(')) 'state.atomicApply'
Check ($app.Contains('__phone_apply_')) 'state.phoneTempGuard'
Check ($sch.Contains('mirrorHasSchemeName')) 'scheme.mirrorSetApplied'

Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
