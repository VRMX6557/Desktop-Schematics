$repo = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
Get-Process -Name 'Desktop Schematics' -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$exe = Join-Path $repo 'Desktop Schematics.exe'
$src = Join-Path $repo 'Desktop Schematics\bin\Desktop Schematics.exe'
Copy-Item -LiteralPath $src -Destination $exe -Force
Start-Process -FilePath $exe -WorkingDirectory $repo
Start-Sleep -Seconds 4
$a = (Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash
$b = (Get-FileHash -LiteralPath $src -Algorithm SHA256).Hash
"hash match: $($a -eq $b)  $a"
Get-Process -Name 'Desktop Schematics' | Where-Object { $_.MainWindowHandle -ne [IntPtr]::Zero } | Select-Object Id,MainWindowHandle,MainWindowTitle
