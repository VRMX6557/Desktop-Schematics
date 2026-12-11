. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 125 / decision 4B: long names are ellipsized and carry the full name in a tooltip.
$conv = Src 'MarkIconConverter.cs'

Check ($conv.Contains('TextTrimming = TextTrimming.CharacterEllipsis')) 'ellipsis.trimming'
Check ($conv.Contains('ToolTip = name.Text')) 'ellipsis.tooltip'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
