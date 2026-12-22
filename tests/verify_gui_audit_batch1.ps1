. "$PSScriptRoot\Verify-Lib.ps1"

# GUI audit batch 1: source-level harness (ASCII-only .ps1).
# Russian strings are assembled by U() from UTF-16 code points.

$mw     = Src 'MainWindow.xaml'
$common = Src 'Themes/Common.xaml'
$dark   = Src 'Themes/Dark.xaml'
$light  = Src 'Themes/Light.xaml'
$helper = Src 'PreviewHelper.cs'
$events = Src 'MainWindow.Events.cs'
$eventDlg = Src 'EventDialog.xaml'
$settings = Src 'Settings.cs'

# Russian literals via U().
$primary = U @(1054,1089,1085,1086,1074,1085,1086,1081)
$off     = U @(1042,1067,1050,1051,1070,1063,1045,1053)
$showLabel = U @(1055,1086,1082,1072,1079,1072,1090,1100,58)
$clearHint = U @(1054,1095,1080,1089,1090,1080,1090,1100)

# ---- Theme brush tokens (tiles / selected row / strong dim) ----
Check ($dark.Contains('x:Key="TileFg"') -and $light.Contains('x:Key="TileFg"')) 'theme.tileFg'
Check ($dark.Contains('x:Key="TileBg"') -and $light.Contains('x:Key="TileBg"')) 'theme.tileBg'
Check ($dark.Contains('x:Key="ListSelFg"') -and $light.Contains('x:Key="ListSelFg"')) 'theme.listSelFg'
Check ($dark.Contains('x:Key="FgDimStrong"') -and $light.Contains('x:Key="FgDimStrong"')) 'theme.fgDimStrong'

# ---- Focus visual style and accent bar for active tab ----
Check ($common.Contains('x:Key="FocusVisualBorder"')) 'style.focusVisual'
Check ($common.Contains('x:Name="accent"') -and $common.Contains('Property="FontWeight" Value="Bold"')) 'style.tabAccentBar'
Check ($common.Contains('FocusVisualStyle" Value="{StaticResource FocusVisualBorder}"')) 'style.focusApplied'

# ---- 1.1 / 2.1 themed preview tiles and primary label ----
Check ($helper.Contains('res("TileBg")') -and $helper.Contains('res("TileFg")')) 'preview.themedTiles'
Check ($helper.Contains('Loc.T("' + $primary + '")')) 'preview.primaryLabel'

# ---- 1.4 "Show:" label above preview checkboxes ----
Check ($mw.Contains($showLabel)) 'profile.showLabel'

# ---- 1.5 horizontal scrolling in profile preview ----
Check ($mw.Contains('x:Name="ProfilePreviewScroll"') -and
       $mw.Contains('HorizontalScrollBarVisibility="Auto"')) 'profile.scrollAuto'

# ---- 1.6 accent bar uses Accent brush (no underline) ----
Check ($common.Contains('Background="{DynamicResource Accent}"') -and
       -not $common.Contains('TextDecorations=Underline')) 'profile.tabAccent'

# ---- 2.5 help button tooltip shows on hover ----
Check ($mw.Contains('x:Name="BtnSchemeHelp"') -and
       $mw.Contains('ToolTipService.InitialShowDelay="0"')) 'scheme.helpTip'

# ---- 1.3 / 2.4 selected-row text uses ListSelFg ----
Check ($common.Contains('x:Name="cp"') -and
       $common.Contains('TextElement.Foreground" Value="{DynamicResource ListSelFg}"')) 'theme.selectedRowContrast'

# ---- 1.7 / 5.3 address focus: no FocusVisualStyle=null suppression ----
Check (-not $mw.Contains('FocusVisualStyle="{x:Null}"')) 'focus.address'

# ---- 5.7 time hint tooltip near Add button (inputs untouched) ----
$addHint = U @(1053,1072,1078,1084,1080,1090,1077,32,171,1044,1086,1073,1072,1074,1080,1090,1100,187,44,32,1095,1090,1086,1073,1099,32,1076,1086,1073,1072,1074,1080,1090,1100,32,1074,1088,1077,1084,1103)
Check ($eventDlg.Contains('ToolTip="' + $addHint + '"')) 'scenario.timeHint'

# ---- 5.10 clear history confirmation ----
Check ($events.Contains($clearHint)) 'scenario.clearConfirm'

# ---- 6.x localization for new tile labels ----
Check ($settings.Contains('En["' + $primary + '"]') -and
       $settings.Contains('En["' + $off + '"]')) 'settings.locKeys'

Finalize
