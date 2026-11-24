using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Speech.AudioFormat;
using Microsoft.Speech.Recognition;

namespace MonitorPresets
{
    // Фоновая служба голосовых команд на Microsoft Speech Platform 11.
    // Аудио на диск не пишется: поток живёт только в памяти.
    public class VoiceTriggerService
    {
        static readonly VoiceTriggerService singleton = new VoiceTriggerService();

        readonly object sync = new object();
        SpeechRecognitionEngine engine;
        bool listening;
        VoiceSettings settings;
        List<EventBinding> rules = new List<EventBinding>();
        bool wakeArmed;
        DateTime wakeTime;
        System.Threading.Timer wakeTimer;
        WaveInStream input;
        SpeechRecognitionEngine dictationEngine;
        bool dictating;
        bool dictationWasListening;

        public static VoiceTriggerService Instance { get { return singleton; } }
        public bool IsListening { get { lock (sync) return listening; } }
        public bool IsDictating { get { lock (sync) return dictating; } }
        public event Action<string> CommandRecognized;
        public event Action DictationFinished;

        // Чистая нормализация: без диска и UI.
        public static string NormalizeDictationText(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            string[] parts = text.Trim().Split(new char[] { ' ', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parts);
        }

        public static string[] ListInputDevices()
        {
            List<string> result = new List<string>();
            result.Add("Устройство по умолчанию");
            try
            {
                uint count = waveInGetNumDevs();
                for (uint i = 0; i < count; i++)
                {
                    WaveInCaps caps = new WaveInCaps();
                    if (waveInGetDevCaps(i, ref caps, (uint)Marshal.SizeOf(typeof(WaveInCaps))) == 0)
                        result.Add(caps.szPname);
                }
            }
            catch (Exception ex) { Log.Write("voice device enumeration error: " + ex.Message); }
            return result.ToArray();
        }

        // Чистый подбор фраз: только активные voice-привязки, без диска и UI.
        public static List<string> CollectVoicePhrases(IEnumerable<EventBinding> bindings, bool includeWakeWords)
        {
            List<string> result = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (bindings == null) return result;
            foreach (EventBinding b in bindings)
            {
                if (b == null || b.type != "voice" || !EventStore.IsEnabled(b)) continue;
                string command = (b.param ?? "").Trim();
                if (command.Length > 0 && seen.Add(command)) result.Add(command);
                if (!includeWakeWords) continue;
                string wake = (b.wakeWord ?? "").Trim();
                if (wake.Length > 0 && seen.Add(wake)) result.Add(wake);
            }
            return result;
        }

        public static bool IsContinuousCommand(IEnumerable<EventBinding> bindings, string phrase)
        {
            if (bindings == null || string.IsNullOrEmpty(phrase)) return false;
            string spoken = phrase.Trim();
            if (spoken.Length == 0) return false;
            foreach (EventBinding b in bindings)
            {
                if (b == null || b.type != "voice" || !EventStore.IsEnabled(b)) continue;
                if (string.Equals(b.voiceMode, "wake", StringComparison.OrdinalIgnoreCase)) continue;
                string command = (b.param ?? "").Trim();
                if (command.Length == 0) continue;
                if (string.Equals(command, spoken, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public void ApplySettings(VoiceSettings value, IEnumerable<EventBinding> bindings)
        {
            lock (sync)
            {
                settings = value ?? new VoiceSettings();
                rules = new List<EventBinding>();
                if (bindings != null)
                    foreach (EventBinding b in bindings)
                        if (b != null && b.type == "voice" && EventStore.IsEnabled(b)) rules.Add(b);
                wakeArmed = false;
            }
            if (settings != null && !settings.allowRecording) { Stop(); return; }
            if (listening) Stop();
            Start();
        }

        static RecognizerInfo FindRecognizer()
        {
            RecognizerInfo recognizer = null;
            foreach (RecognizerInfo info in SpeechRecognitionEngine.InstalledRecognizers())
            {
                string culture = info.Culture != null ? info.Culture.TwoLetterISOLanguageName : "";
                if (string.Equals(culture, "ru", StringComparison.OrdinalIgnoreCase)) return info;
                if (recognizer == null && string.Equals(culture, "en", StringComparison.OrdinalIgnoreCase)) recognizer = info;
            }
            return recognizer;
        }

        public void Start()
        {
            lock (sync)
            {
                if (listening) return;
                if (settings == null) settings = VoiceStore.Load();
                if (!settings.allowRecording) return;
                try
                {
                    RecognizerInfo recognizer = FindRecognizer();
                    if (recognizer == null) { Log.Write("voice recognizer not installed"); return; }
                    engine = new SpeechRecognitionEngine(recognizer);
                    ConfigureInput();
                    BuildGrammar();
                    wakeTimer = new System.Threading.Timer(OnWakeTimeout, null,
                        System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
                    engine.SpeechRecognized += OnRecognized;
                    engine.RecognizeAsync(RecognizeMode.Multiple);
                    listening = true;
                    Log.Write("voice service started: " + recognizer.Id);
                }
                catch (Exception ex)
                {
                    Log.Write("voice start error: " + ex.Message);
                    Stop();
                }
            }
        }

        public void Stop()
        {
            lock (sync)
            {
                if (engine != null)
                {
                    try { engine.RecognizeAsyncStop(); }
                    catch (Exception ex) { Log.Write("voice stop error: " + ex.Message); }
                    engine.SpeechRecognized -= OnRecognized;
                    engine.Dispose();
                    engine = null;
                }
                if (wakeTimer != null) { wakeTimer.Dispose(); wakeTimer = null; }
                if (input != null) { input.Dispose(); input = null; }
                listening = false;
                wakeArmed = false;
            }
        }

        // Одноразовый диктант для текстового поля: фоновые команды на время записи
        // приостанавливаются и восстанавливаются после завершения.
        public bool CapturePhrase(Action<string> onResult)
        {
            lock (sync)
            {
                if (dictating) return false;
                dictationWasListening = listening;
                if (listening) Stop();
                dictating = true;
                try
                {
                    RecognizerInfo recognizer = FindRecognizer();
                    if (recognizer == null) { FinishDictation(); return false; }
                    dictationEngine = new SpeechRecognitionEngine(recognizer);
                    dictationEngine.SetInputToDefaultAudioDevice();
                    // Microsoft Speech 11 не содержит DictationGrammar: свободный диктант
                    // задаётся через GrammarBuilder.AppendDictation().
                    GrammarBuilder dictationBuilder = new GrammarBuilder();
                    dictationBuilder.AppendDictation();
                    dictationEngine.LoadGrammar(new Grammar(dictationBuilder));
                    dictationEngine.SpeechRecognized += delegate(object sender, SpeechRecognizedEventArgs e)
                    {
                        string phrase = e.Result == null ? "" : NormalizeDictationText(e.Result.Text);
                        FinishDictation();
                        if (phrase.Length > 0 && onResult != null) onResult(phrase);
                    };
                    dictationEngine.RecognizeAsync(RecognizeMode.Single);
                    return true;
                }
                catch (Exception ex)
                {
                    Log.Write("voice dictation start error: " + ex.Message);
                    FinishDictation();
                    return false;
                }
            }
        }

        public void CancelDictation()
        {
            if (IsDictating) FinishDictation();
        }

        void FinishDictation()
        {
            lock (sync)
            {
                bool restore = dictationWasListening;
                dictationWasListening = false;
                if (dictationEngine != null)
                {
                    try { dictationEngine.RecognizeAsyncStop(); }
                    catch (Exception ex) { Log.Write("voice dictation stop error: " + ex.Message); }
                    dictationEngine.Dispose();
                    dictationEngine = null;
                }
                dictating = false;
                if (restore) Start();
            }
            Action handler = DictationFinished;
            if (handler != null) handler();
        }

        void ConfigureInput()
        {
            try
            {
                if (settings.deviceIndex < 1)
                    engine.SetInputToDefaultAudioDevice();
                else
                {
                    input = new WaveInStream(settings.deviceIndex - 1);
                    engine.SetInputToAudioStream(input,
                        new SpeechAudioFormatInfo(16000, AudioBitsPerSample.Sixteen, AudioChannel.Mono));
                }
            }
            catch (Exception ex)
            {
                Log.Write("voice input error, using default: " + ex.Message);
                input = null;
                engine.SetInputToDefaultAudioDevice();
            }
        }

        void BuildGrammar()
        {
            if (engine == null) return;
            engine.UnloadAllGrammars();
            List<string> phrases = CollectVoicePhrases(rules, !wakeArmed);
            if (phrases.Count == 0) return;
            GrammarBuilder builder = new GrammarBuilder(new Choices(phrases.ToArray()));
            engine.LoadGrammar(new Grammar(builder));
        }

        void OnWakeTimeout(object state)
        {
            lock (sync)
            {
                if (!wakeArmed) return;
                wakeArmed = false;
                wakeTime = DateTime.MinValue;
                BuildGrammar();
                if (engine != null) engine.RequestRecognizerUpdate();
                Log.Write("voice command window expired by timer");
            }
        }

        void OnRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result == null || e.Result.Confidence < 0.6) return;
            string text = (e.Result.Text ?? "").Trim();
            if (text.Length == 0) return;
            lock (sync)
            {
                int timeout = settings != null ? settings.timeoutMs : 5000;
                if (wakeArmed && (DateTime.Now - wakeTime).TotalMilliseconds > timeout)
                {
                    wakeArmed = false;
                    wakeTime = DateTime.MinValue;
                    if (wakeTimer != null)
                        wakeTimer.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
                    BuildGrammar();
                    if (engine != null) engine.RequestRecognizerUpdate();
                    Log.Write("voice command window expired");
                }
                if (!wakeArmed)
                {
                    bool isWake = false;
                    bool hasWake = false;
                    foreach (EventBinding b in rules)
                    {
                        if (b.voiceMode != "wake" || string.IsNullOrEmpty(b.wakeWord)) continue;
                        hasWake = true;
                        if (string.Equals(b.wakeWord.Trim(), text, StringComparison.OrdinalIgnoreCase)) isWake = true;
                    }
                    if (isWake)
                    {
                        wakeArmed = true;
                        wakeTime = DateTime.Now;
                        BuildGrammar();
                        if (engine != null) engine.RequestRecognizerUpdate();
                        if (wakeTimer != null)
                        {
                            int due = timeout < 0 ? System.Threading.Timeout.Infinite : timeout;
                            wakeTimer.Change(due, System.Threading.Timeout.Infinite);
                        }
                        Log.Write("voice wake word accepted");
                        return;
                    }
                    if (hasWake && !IsContinuousCommand(rules, text))
                    {
                        Log.Write("voice command requires wake word: " + text);
                        return;
                    }
                }
                Action<string> handler = CommandRecognized;
                if (handler != null) handler(text);
                if (wakeArmed)
                {
                    wakeArmed = false;
                    wakeTime = DateTime.MinValue;
                    if (wakeTimer != null)
                        wakeTimer.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
                    BuildGrammar();
                    if (engine != null) engine.RequestRecognizerUpdate();
                }
            }
        }

        [DllImport("winmm.dll")]
        static extern uint waveInGetNumDevs();

        [DllImport("winmm.dll", EntryPoint = "waveInGetDevCapsA", CharSet = CharSet.Ansi)]
        static extern uint waveInGetDevCaps(uint deviceId, ref WaveInCaps caps, uint size);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        struct WaveInCaps
        {
            public ushort wMid;
            public ushort wPid;
            public uint vDriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szPname;
            public uint dwSupport;
        }

        // Поток микрофона для выбранного устройства; буфер циклический,
        // данные в память, а не в файл.
        sealed class WaveInStream : Stream
        {
            const int BufferSize = 6400;
            static readonly WaveInterop.WaveDelegate callback = OnWaveData;
            readonly Queue<byte> data = new Queue<byte>();
            IntPtr handle;
            WaveInterop.WaveHdr header;
            GCHeader gcHeader;
            bool recording;

            public WaveInStream(int deviceIndex)
            {
                WaveInterop.WaveFormat format = new WaveInterop.WaveFormat();
                format.wFormatTag = 1;
                format.nChannels = 1;
                format.nSamplesPerSec = 16000;
                format.nAvgBytesPerSec = 32000;
                format.nBlockAlign = 2;
                format.wBitsPerSample = 16;
                uint hr = WaveInterop.waveInOpen(out handle, (uint)deviceIndex, ref format, callback, IntPtr.Zero, 0x00030000);
                if (hr != 0) throw new InvalidOperationException("waveInOpen failed: " + hr);
                gcHeader = new GCHeader(BufferSize);
                GCHeader.SetOwner(this);
                header = new WaveInterop.WaveHdr();
                header.lpData = gcHeader.Pointer;
                header.dwBufferLength = (uint)BufferSize;
                hr = WaveInterop.waveInPrepareHeader(handle, ref header, (uint)Marshal.SizeOf(typeof(WaveInterop.WaveHdr)));
                if (hr != 0) throw new InvalidOperationException("waveInPrepareHeader failed: " + hr);
                hr = WaveInterop.waveInAddBuffer(handle, ref header, (uint)Marshal.SizeOf(typeof(WaveInterop.WaveHdr)));
                if (hr != 0) throw new InvalidOperationException("waveInAddBuffer failed: " + hr);
                WaveInterop.waveInStart(handle);
                recording = true;
            }

            static void OnWaveData(IntPtr hwi, uint msg, IntPtr instance, IntPtr param1, IntPtr param2)
            {
                if (msg != 0x0002) return;
                WaveInStream self = GCHeader.Owner;
                if (self == null) return;
                try
                {
                    WaveInterop.WaveHdr hdr = (WaveInterop.WaveHdr)Marshal.PtrToStructure(param1, typeof(WaveInterop.WaveHdr));
                    int length = (int)hdr.dwBytesRecorded;
                    if (length > 0)
                    {
                        byte[] chunk = new byte[length];
                        Marshal.Copy(hdr.lpData, chunk, 0, length);
                        lock (self.data)
                        {
                            foreach (byte b in chunk) self.data.Enqueue(b);
                            System.Threading.Monitor.PulseAll(self.data);
                        }
                        WaveInterop.waveInAddBuffer(self.handle, ref hdr, (uint)Marshal.SizeOf(typeof(WaveInterop.WaveHdr)));
                    }
                }
                catch (Exception ex) { Log.Write("voice wave callback error: " + ex.Message); }
            }

            public override bool CanRead { get { return true; } }
            public override bool CanSeek { get { return false; } }
            public override bool CanWrite { get { return false; } }
            public override long Length { get { return 0; } }
            public override long Position { get { return 0; } set { } }
            public override void Flush() { }

            public override int Read(byte[] buffer, int offset, int count)
            {
                int written = 0;
                while (written < count && recording)
                {
                    lock (data)
                    {
                        while (data.Count == 0 && recording)
                            System.Threading.Monitor.Wait(data, 50);
                        while (data.Count > 0 && written < count) buffer[offset + written++] = data.Dequeue();
                    }
                    if (data.Count == 0 && !recording) break;
                }
                return written;
            }

            public override long Seek(long offset, SeekOrigin origin) { return 0; }
            public override void SetLength(long value) { }
            public override void Write(byte[] buffer, int offset, int count) { }

            protected override void Dispose(bool disposing)
            {
                if (recording)
                {
                    recording = false;
                    WaveInterop.waveInStop(handle);
                    WaveInterop.waveInReset(handle);
                    WaveInterop.waveInUnprepareHeader(handle, ref header, (uint)Marshal.SizeOf(typeof(WaveInterop.WaveHdr)));
                    WaveInterop.waveInClose(handle);
                    handle = IntPtr.Zero;
                }
                if (gcHeader != null) { gcHeader.Dispose(); gcHeader = null; }
                base.Dispose(disposing);
            }

            sealed class GCHeader : IDisposable
            {
                static WaveInStream owner;
                public static WaveInStream Owner { get { return owner; } }
                public static void SetOwner(WaveInStream value) { owner = value; }
                readonly IntPtr pointer;
                public GCHeader(int size) { pointer = Marshal.AllocHGlobal(size); owner = null; }
                public IntPtr Pointer { get { return pointer; } }
                public void Dispose() { if (pointer != IntPtr.Zero) Marshal.FreeHGlobal(pointer); }
            }

            static class WaveInterop
            {
                public delegate void WaveDelegate(IntPtr hwi, uint msg, IntPtr instance, IntPtr param1, IntPtr param2);

                [StructLayout(LayoutKind.Sequential)]
                public struct WaveFormat
                {
                    public ushort wFormatTag;
                    public ushort nChannels;
                    public uint nSamplesPerSec;
                    public uint nAvgBytesPerSec;
                    public ushort nBlockAlign;
                    public ushort wBitsPerSample;
                    public ushort cbSize;
                }

                [StructLayout(LayoutKind.Sequential)]
                public struct WaveHdr
                {
                    public IntPtr lpData;
                    public uint dwBufferLength;
                    public uint dwBytesRecorded;
                    public IntPtr dwUser;
                    public uint dwFlags;
                    public IntPtr lpNext;
                    public IntPtr reserved;
                }

                [DllImport("winmm.dll")]
                public static extern uint waveInOpen(out IntPtr handle, uint deviceId, ref WaveFormat format, WaveDelegate callback, IntPtr instance, uint flags);
                [DllImport("winmm.dll")]
                public static extern uint waveInPrepareHeader(IntPtr handle, ref WaveHdr header, uint size);
                [DllImport("winmm.dll")]
                public static extern uint waveInUnprepareHeader(IntPtr handle, ref WaveHdr header, uint size);
                [DllImport("winmm.dll")]
                public static extern uint waveInAddBuffer(IntPtr handle, ref WaveHdr header, uint size);
                [DllImport("winmm.dll")]
                public static extern uint waveInStart(IntPtr handle);
                [DllImport("winmm.dll")]
                public static extern uint waveInStop(IntPtr handle);
                [DllImport("winmm.dll")]
                public static extern uint waveInReset(IntPtr handle);
                [DllImport("winmm.dll")]
                public static extern uint waveInClose(IntPtr handle);
            }
        }
    }
}
