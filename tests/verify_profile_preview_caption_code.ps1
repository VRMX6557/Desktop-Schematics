# RED/GREEN harness (stream C): clean profile preview caption and screenshot handler.
# Pure ASCII; Russian strings are assembled by U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0
$root = Split-Path -Parent $PSScriptRoot
$profiles = ReadText (Join-Path $root 'Desktop Schematics\MainWindow.Profiles.cs')
$settings = ReadText (Join-Path $root 'Desktop Schematics\Settings.cs')

$schemaPrefix = U (1057,1093,1077,1084,1072,58,32)
$iconsPrefix = U (1047,1085,1072,1095,1082,1080,58,32)
$windowsPrefix = U (1054,1082,1085,1072,58,32)
$minus = U (8722)
$warning = U (1044,1083,1103,32,1082,1086,1088,1088,1077,1082,1090,1085,1086,1075,1086,32,1086,1090,1086,1073,1088,1072,1078,1077,1085,1080,1103,32,1087,1088,1077,1076,1087,1088,1086,1089,1084,1086,1090,1088,1072,32,1083,1091,1095,1096,1077,32,1089,1085,1072,1095,1072,1083,1072,32,1087,1088,1080,1084,1077,1085,1080,1090,1100,32,1087,1088,1086,1092,1080,1083,1100)
$cancel = U (1054,1090,1084,1077,1085,1072)
$proceed = U (1055,1088,1086,1076,1086,1083,1078,1080,1090,1100)

# Caption: no category prefixes, icon name only, dash for an empty selection.
Check (-not $profiles.Contains($schemaPrefix)) 'caption.noSchemePrefix'
Check (-not $profiles.Contains($iconsPrefix)) 'caption.noIconsPrefix'
Check (-not $profiles.Contains($windowsPrefix)) 'caption.noWindowsPrefix'
Check ($profiles.Contains('void SetPreviewCaption(NameKind kind, string name)')) 'caption.cleanSignature'
Check ($profiles.Contains('ProfilePreviewCaptionText.Text = hasName ? name : "' + $minus + '"')) 'caption.emptyMinus'
Check ($profiles.Contains('ProfilePreviewCaptionIcon.Data = hasName')) 'caption.iconHiddenWhenEmpty'

# Screenshot handler: warning dialog with two buttons, Enter selects Cancel.
$idx = $profiles.IndexOf('void BtnProfileShot_Click')
$handler = ''
if ($idx -ge 0) { $handler = $profiles.Substring($idx, [Math]::Min(7000, $profiles.Length - $idx)) }
Check ($idx -ge 0) 'shot.handlerPresent'
Check ($profiles.Contains($warning)) 'shot.warningTextExact'
Check ($profiles.Contains($cancel) -and $profiles.Contains($proceed)) 'shot.warningButtons'
Check ($profiles.Contains('IsDefault = true')) 'shot.enterIsCancel'
Check ($handler.Contains('ProfileShotWarningDialog')) 'shot.warningBeforeCapture'

# Capture uses the existing stores' paths and invalidates the decoded cache.
Check ($handler.Contains('DesktopCapture.PathOf')) 'shot.schemePath'
Check ($handler.Contains('DesktopCapture.MetaPathOf')) 'shot.schemeMeta'
Check ($handler.Contains('IconLayoutStore.ShotPathOf')) 'shot.iconPath'
Check ($handler.Contains('IconLayoutStore.MetaPathOf')) 'shot.iconMeta'
Check ($handler.Contains('WindowLayoutStore.ShotPathOf')) 'shot.windowPath'
Check ($handler.Contains('WindowLayoutStore.MetaPathOf')) 'shot.windowMeta'
Check ($handler.Contains('DesktopCapture.Save(')) 'shot.captureDesktop'
Check ($handler.Contains('DesktopCapture.SaveSelectedWindows(')) 'shot.captureWindows'
Check ($handler.Contains('PreviewHelper.ReleaseShot(ref profileShotImage)')) 'shot.cacheReset'
Check ($handler.Contains('ShotCache.Release(')) 'shot.cachePathReset'
Check ($handler.Contains('RenderProfilePreview();')) 'shot.repaint'

# The warning text is also available to the English localization map.
Check ($settings.Contains($warning)) 'shot.warningLocalized'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
