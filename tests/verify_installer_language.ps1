$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$root = (Join-Path $repo 'installer')
$fail = 0
function Check([bool]$ok, [string]$name) {
    if ($ok) { Write-Output ('PASS ' + $name) }
    else { Write-Output ('FAIL ' + $name); $script:fail++ }
}

$src = ReadText (Join-Path $root 'DesktopSchematics.iss')
Check ($src.Contains('[Languages]')) 'lang.section'
Check ($src.Contains('Name: "english"; MessagesFile: "compiler:Default.isl"')) 'lang.english'
Check ($src.Contains('Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"')) 'lang.russian'
Check ($src.Contains('ShowLanguageDialog=yes')) 'lang.dialog'
Check ($src.Contains('[CustomMessages]')) 'lang.customSection'
Check ($src.Contains('english.DesktopIcon=')) 'lang.englishTask'
Check ($src.Contains('russian.DesktopIcon=')) 'lang.russianTask'
Check ($src.Contains('english.ProgramFilesError=')) 'lang.englishError'
Check ($src.Contains('russian.ProgramFilesError=')) 'lang.russianError'
Check ($src.Contains('Description: "{cm:DesktopIcon}"')) 'lang.taskUsesMessage'
Check ($src.Contains("MsgBox(ExpandConstant('{cm:ProgramFilesError}'), mbError, MB_OK)")) 'lang.errorUsesMessage'
Write-Output ('RESULT=' + $(if ($fail -eq 0) { 'PASS' } else { 'FAIL' }))
Write-Output ('HARNESS_FAIL=' + $fail)
exit $(if ($fail -eq 0) { 0 } else { 1 })
