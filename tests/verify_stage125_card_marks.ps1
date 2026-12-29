. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 125 / decision 1A: hotkey and event cards show one vector mark per name.
$main = Src 'MainWindow.xaml'
$hotkeys = Src 'Hotkeys.cs'
$events = Src 'Events.cs'

Check ($main.Contains('x:Key="HotkeyEntryTemplate"') -and $main.Contains('x:Key="EventEntryTemplate"')) 'card.templates'
Check (([regex]::Matches($main, [regex]::Escape('ItemsSource="{Binding Marks}"'))).Count -ge 2) 'card.marksItems'
Check (([regex]::Matches($main, [regex]::Escape('Data="{Binding Kind, Converter={StaticResource MarkIcon}}"'))).Count -ge 2) 'card.markIcon'
Check (([regex]::Matches($main, [regex]::Escape('Stroke="{Binding Converter={StaticResource SchemeIconBrush}}"'))).Count -ge 2) 'card.schemeBrush'
Check ($main.Contains('Text="{Binding CardText}"')) 'card.cardText'

Check ($hotkeys.Contains('[ScriptIgnore]') -and $hotkeys.Contains('public string CardText') -and $hotkeys.Contains('public List<MarkedName> Marks')) 'card.hotkeyModel'
Check ($events.Contains('[ScriptIgnore]') -and $events.Contains('public string CardText') -and $events.Contains('public List<MarkedName> Marks')) 'card.eventModel'

$schemeData = 'NameMarks.SchemeName(preset, sc != null && sc.HasBrightnessData, sc != null && sc.HasDimmingData)'
Check ($hotkeys.Contains($schemeData) -and $events.Contains($schemeData)) 'card.schemeData'
Check ($hotkeys.Contains('SchemeStore.FindScheme(preset)') -and $events.Contains('SchemeStore.FindScheme(preset)')) 'card.schemeLookup'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
