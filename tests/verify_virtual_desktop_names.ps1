# RED/GREEN harness: use Windows virtual desktop names in the picker combo.
# Pure ASCII; Russian via U().
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$ErrorActionPreference = 'Stop'
$fail = 0

$vds = Src 'VirtualDesktopService.cs'
$word = U @(0x0421,0x0442,0x043E,0x043B)
$none = U @(0x041D,0x0435,0x0020,0x043C,0x0435,0x043D,0x044F,0x0442,0x044C)

Check ($vds.Contains('\Desktops')) 'vd.namesSubkey'
Check ($vds.Contains('GetValue("Name")')) 'vd.nameValue'
Check ($vds.Contains('public static List<string> Names()')) 'vd.namesMethod'
Check ([regex]::IsMatch($vds, '(?s)List<Guid> ids = Ids\(\);\s*List<string> names = Names\(\);')) 'vd.choicesUsesNames'
Check ($vds.Contains('Loc.T("' + $word + '") + " " + (i + 1)')) 'vd.fallbackLabel'
Check ($vds.Contains('Number = 0, Label = Loc.T("' + $none + '")')) 'vd.noneChoice'
Check ($vds.Contains('public static bool MoveToDesktop(IntPtr hwnd, int number)')) 'vd.moveUnchanged'

Write-Output ('HARNESS_FAIL=' + $fail)
Finalize
