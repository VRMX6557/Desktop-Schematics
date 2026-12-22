. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')
$fail = 0

# Stage 127: per-window virtual desktop in the window layout + picker toggle.
$win = Src 'Services.Windows.cs'
$pickerXaml = Src 'WindowPickerDialog.xaml'
$pickerCs = Src 'WindowPickerDialog.xaml.cs'
$vds = Src 'VirtualDesktopService.cs'
$csproj = Src 'MonitorPresets.csproj'

Check ($win.Contains('public int Desktop;')) 'data.entryDesktop'
Check ($win.Contains('public int desktop { get; set; }')) 'data.dtoDesktop'
Check ($win.Contains('Desktop = w.desktop < 0 ? 0 : w.desktop')) 'data.loadDesktop'
Check ($win.Contains('desktop = w.Desktop')) 'data.saveDesktop'
Check ($win.Contains('VirtualDesktopService.MoveToDesktop(found.Hwnd, e.Desktop)')) 'apply.moveAfterPlace'

Check ($vds.Contains('class VirtualDesktopService') -and
       $vds.Contains('IVirtualDesktopManager') -and
       $vds.Contains('MoveWindowToDesktop') -and
       $vds.Contains('VirtualDesktopIDs') -and
       $vds.Contains('public static bool MoveToDesktop(IntPtr hwnd, int number)')) 'service.core'
Check ($vds.Contains('IVirtualDesktopManagerInternal') -and
       $vds.Contains('MoveViewToDesktop') -and
       $vds.Contains('GetViewForHwnd') -and
       $vds.Contains('FindDesktop') -and
       $vds.Contains('MoveToDesktopInternal')) 'service.internalCurrentWindows'
Check ($vds.Contains('MoveToDesktopInternal(hwnd, guid)') -and
       $vds.Contains('vdm.MoveWindowToDesktop')) 'service.internalFallback'
Check ($vds.Contains('Registry.CurrentUser.OpenSubKey') -and $vds.Contains('CoCreateInstance')) 'service.native'
Check ($vds.Contains('virtual desktop not found') -and $vds.Contains('virtual desktop move')) 'service.logging'
Check ($vds.Contains('public override string ToString()')) 'service.choiceLabel'
Check ($csproj.Contains('Compile Include="VirtualDesktopService.cs"')) 'service.csproj'

Check ($pickerXaml.Contains('x:Name="MonitorModeButton"') -and $pickerXaml.Contains('x:Name="DesktopModeButton"')) 'picker.toggle'
Check ($pickerXaml.Contains('SelectedValue="{Binding Desktop, Mode=TwoWay}"') -and $pickerXaml.Contains('ItemsSource="{Binding DesktopChoices}"')) 'picker.combo'
Check ($pickerCs.Contains('public int Desktop') -and
       $pickerCs.Contains('public List<VirtualDesktopService.DesktopChoice> DesktopChoices') -and
       $pickerCs.Contains('Desktop = r.Desktop')) 'picker.code'
Check ($pickerCs.Contains('void PickerMode_Checked') -and $pickerCs.Contains('r.ShowDesktop(desktop)')) 'picker.modeHandler'

Write-Output ('HARNESS_FAIL=' + $fail)
exit $fail
