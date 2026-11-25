. "$PSScriptRoot\Verify-Lib.ps1"

# Voice wave-in callback safety: source-level harness (ASCII-only .ps1).
# Regression: a winmm callback read from a freed buffer / used a static owner,
# which produced a fatal CLR execution-engine error on startup.
$src = Src 'Services.Voice.cs'
$waveStart = $src.IndexOf('sealed class WaveInStream : Stream')
if ($waveStart -lt 0) { $waveStart = 0 }
$wave = $src.Substring($waveStart)

# 1. A single static owner cannot be used to route callbacks.
$noStaticOwner = -not $wave.Contains('GCHeader.Owner') -and
  -not $wave.Contains('GCHeader.SetOwner') -and
  -not $wave.Contains('static WaveInStream owner')
Check $noStaticOwner 'callback.noStaticOwner'

# 2. Callbacks are matched to the instance that owns the winmm handle.
$routeByHandle = $wave.Contains('static readonly List<WaveInStream> instances') -and
  $wave.Contains('instances[i].handle == hwi') -and
  $wave.Contains('lock (instancesSync)')
Check $routeByHandle 'callback.routeByHandle'

# 3. WAVEHDR lives in unmanaged memory: Windows keeps its pointer between callbacks.
$unmanagedHeader = $wave.Contains('static readonly int HeaderSize = Marshal.SizeOf(typeof(WaveInterop.WaveHdr))') -and
  $wave.Contains('Marshal.AllocHGlobal(HeaderSize)') -and
  $wave.Contains('IntPtr headerPtr')
Check $unmanagedHeader 'callback.unmanagedHeader'

# 4. winmm imports take the stable pointer, not a managed struct field by ref.
$ptrImports = $wave.Contains('waveInPrepareHeader(IntPtr handle, IntPtr header, uint size)') -and
  $wave.Contains('waveInAddBuffer(IntPtr handle, IntPtr header, uint size)') -and
  $wave.Contains('waveInUnprepareHeader(IntPtr handle, IntPtr header, uint size)')
Check $ptrImports 'callback.ptrImports'

# 5. Callback rejects an empty / bogus header before Marshal.Copy.
$validated = $wave.Contains('hdr.lpData != IntPtr.Zero') -and
  $wave.Contains('length <= BufferSize')
Check $validated 'callback.validateHeader'

# 6. Callback body is serialized with Dispose so the buffer cannot be freed mid-read.
$serialized = $wave.Contains('lock (self)') -and
  $wave.Contains('instances.Remove(this)')
Check $serialized 'callback.serialized'

Finalize
