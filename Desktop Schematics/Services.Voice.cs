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
        WaveInStream dictationInput;
        System.Speech.Recognition.SpeechRecognitionEngine dictationEngine;
        VoskDictationEngine voskEngine;
        Action<string> dictationResultCallback;
        bool voskDictation;
        bool dictating;
        bool dictationWasListening;
        bool dictationFinishing;
        System.Threading.Timer dictationTimer;

        public static VoiceTriggerService Instance { get { return singleton; } }
        public bool IsListening { get { lock (sync) return listening; } }
        public bool IsDictating { get { lock (sync) return dictating; } }
        public event Action<string> CommandRecognized;
        public event Action DictationFinished;

        // Чистая нормализация: без диска и UI.
        // Свободный диктант живёт в System.Speech: в Microsoft Speech 11
        // нет DictationGrammar, а AppendDictation падает в рантайме.
        public static string DictationGrammarTypeName()
        {
            return new System.Speech.Recognition.DictationGrammar().GetType().FullName;
        }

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
                    // The synchronous stop API blocks the UI thread inside Microsoft.Speech
                    // (ISpRecognizer.SetRecoState) when the engine listens to an audio stream.
                    // Cancel is non-blocking; Dispose below releases the recognizer anyway.
                    try { engine.RecognizeAsyncCancel(); }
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

        // Язык распознавания привязан к языку интерфейса приложения:
        // русский — офлайн Vosk, остальные — системный распознаватель en-US.
        public static string DictationEngineForLanguage(string lang)
        {
            return string.Equals(lang, "ru", StringComparison.OrdinalIgnoreCase) ? "vosk" : "system";
        }

        // Vosk отдаёт результат в JSON вида {"text" : "распознанная фраза"}.
        public static string VoskTextFromResult(string json)
        {
            if (string.IsNullOrEmpty(json)) return "";
            try
            {
                System.Web.Script.Serialization.JavaScriptSerializer serializer =
                    new System.Web.Script.Serialization.JavaScriptSerializer();
                Dictionary<string, object> parsed = serializer.DeserializeObject(json) as Dictionary<string, object>;
                if (parsed == null) return "";
                object text;
                if (!parsed.TryGetValue("text", out text) || text == null) return "";
                return text.ToString();
            }
            catch { return ""; }
        }

        static Vosk.Model voskModel;
        static readonly object voskModelSync = new object();

        static Vosk.Model GetVoskModel()
        {
            lock (voskModelSync)
            {
                if (voskModel != null) return voskModel;
                string path = Path.Combine(Tools.Root, "model", "vosk-model-small-ru-0.22");
                if (!Directory.Exists(path)) throw new FileNotFoundException("Vosk model not found", path);
                voskModel = new Vosk.Model(path);
                return voskModel;
            }
        }

        sealed class VoskDictationEngine : IDisposable
        {
            // AcceptWaveform приходит из потока waveIn, а FinalResult/Dispose -
            // из UI-потока. Нативный указатель Vosk нельзя трогать параллельно.
            readonly object engineSync = new object();
            Vosk.VoskRecognizer recognizer;

            public void Start()
            {
                lock (engineSync)
                {
                    recognizer = new Vosk.VoskRecognizer(GetVoskModel(), 16000f);
                }
            }

            public void Feed(byte[] chunk)
            {
                lock (engineSync)
                {
                    if (recognizer != null) recognizer.AcceptWaveform(chunk, chunk.Length);
                }
            }

            public string Finish()
            {
                lock (engineSync)
                {
                    if (recognizer == null) return "";
                    string json = recognizer.FinalResult();
                    recognizer.Dispose();
                    recognizer = null;
                    return VoskTextFromResult(json);
                }
            }

            public void Dispose()
            {
                lock (engineSync)
                {
                    if (recognizer != null) { recognizer.Dispose(); recognizer = null; }
                }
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
                dictationFinishing = false;
                try
                {
                    string engineKind = DictationEngineForLanguage(AppSettings.EffectiveLang);
                    // Диктант должен слушать тот микрофон, который выбран в настройках:
                    // фоновый сервис использует deviceIndex, а не устройство по умолчанию.
                    VoiceSettings voiceSettings = VoiceStore.Load();
                    int device = voiceSettings == null ? -1 : voiceSettings.deviceIndex;
                    dictationResultCallback = onResult;

                    // Для русского интерфейса пытаемся использовать офлайн Vosk.
                    if (engineKind == "vosk")
                    {
                        try
                        {
                            voskEngine = new VoskDictationEngine();
                            voskEngine.Start();
                            voskDictation = true;
                            if (device < 1)
                                throw new InvalidOperationException("Vosk requires a selected microphone");
                            dictationInput = new WaveInStream(device - 1);
                            dictationInput.ChunkHandler = delegate(byte[] chunk) { voskEngine.Feed(chunk); };
                            Log.Write("voice dictation engine: vosk ru-RU");
                            Log.Write("voice dictation start: device=" + device + " engine=vosk");
                            return true;
                        }
                        catch (Exception ex)
                        {
                            Log.Write("voice vosk unavailable: " + ex.Message);
                            if (voskEngine != null) { voskEngine.Dispose(); voskEngine = null; }
                            if (dictationInput != null) { dictationInput.Dispose(); dictationInput = null; }
                            voskDictation = false;
                        }
                    }

                    Log.Write("voice dictation engine: system en-US");
                    dictationEngine = new System.Speech.Recognition.SpeechRecognitionEngine();
                    if (device < 1)
                    {
                        dictationEngine.SetInputToDefaultAudioDevice();
                    }
                    else
                    {
                        dictationInput = new WaveInStream(device - 1);
                        dictationEngine.SetInputToAudioStream(dictationInput,
                            new System.Speech.AudioFormat.SpeechAudioFormatInfo(16000,
                                System.Speech.AudioFormat.AudioBitsPerSample.Sixteen,
                                System.Speech.AudioFormat.AudioChannel.Mono));
                    }
                    dictationEngine.LoadGrammar(new System.Speech.Recognition.DictationGrammar());
                    dictationEngine.SpeechRecognized += delegate(object sender, System.Speech.Recognition.SpeechRecognizedEventArgs e)
                    {
                        string phrase = e.Result == null ? "" : NormalizeDictationText(e.Result.Text);
                        Log.Write("voice dictation recognized: " + phrase);
                        if (phrase.Length > 0 && onResult != null)
                        {
                            try { onResult(phrase); }
                            catch (Exception ex) { Log.Write("voice dictation result error: " + ex.Message); }
                        }
                        try { FinishDictation(); }
                        catch (Exception ex) { Log.Write("voice dictation finish error: " + ex.Message); }
                    };
                    dictationEngine.SpeechRecognitionRejected += delegate(object sender, System.Speech.Recognition.SpeechRecognitionRejectedEventArgs e)
                    {
                        Log.Write("voice dictation rejected");
                    };
                    dictationEngine.AudioSignalProblemOccurred += delegate(object sender, System.Speech.Recognition.AudioSignalProblemOccurredEventArgs e)
                    {
                        Log.Write("voice dictation audio problem: " + e.AudioSignalProblem);
                    };
                    dictationEngine.RecognizeCompleted += delegate(object sender, System.Speech.Recognition.RecognizeCompletedEventArgs e)
                    {
                        try
                        {
                            string reason = e.Error != null ? e.Error.Message
                                : (e.InitialSilenceTimeout ? "initialSilence"
                                : (e.BabbleTimeout ? "babble" : "ok"));
                            Log.Write("voice dictation completed: " + reason);
                        }
                        catch (Exception ex) { Log.Write("voice dictation completed log error: " + ex.Message); }
                        CompleteDictation();
                    };
                    Log.Write("voice dictation start: device=" + device + " culture=" + dictationEngine.RecognizerInfo.Culture.Name);
                    dictationEngine.RecognizeAsync(System.Speech.Recognition.RecognizeMode.Single);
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
                if (!dictating || dictationFinishing) return;
                dictationFinishing = true;
                // Сначала закрываем вход: Read() вернёт 0 (EOF), и движок сможет
                // обработать накопленный звук вместо(blocking) ожидания новых данных.
                if (dictationInput != null) dictationInput.StopRecording();
                if (voskDictation && voskEngine != null)
                {
                    try
                    {
                        string phrase = NormalizeDictationText(voskEngine.Finish());
                        Log.Write("voice dictation recognized: " + phrase);
                        if (phrase.Length > 0 && dictationResultCallback != null)
                        {
                            try { dictationResultCallback(phrase); }
                            catch (Exception ex) { Log.Write("voice dictation result error: " + ex.Message); }
                        }
                    }
                    catch (Exception ex) { Log.Write("voice vosk finish error: " + ex.Message); }
                }
                else if (dictationEngine != null)
                {
                    try { dictationEngine.RecognizeAsyncStop(); }
                    catch (Exception ex) { Log.Write("voice dictation stop error: " + ex.Message); }
                }
            }
            if (voskDictation)
            {
                CompleteDictation();
                return;
            }
            // Если RecognizeCompleted не придёт, очистка всё равно произойдёт.
            dictationTimer = new System.Threading.Timer(delegate(object state) { CompleteDictation(); },
                null, 4000, System.Threading.Timeout.Infinite);
        }

        void CompleteDictation()
        {
            Action handler = null;
            lock (sync)
            {
                if (!dictationFinishing) return;
                dictationFinishing = false;
                if (dictationTimer != null)
                {
                    dictationTimer.Dispose();
                    dictationTimer = null;
                }
                bool restore = dictationWasListening;
                dictationWasListening = false;
                if (dictationEngine != null)
                {
                    dictationEngine.Dispose();
                    dictationEngine = null;
                }
                if (dictationInput != null)
                {
                    Log.Write("voice wave total bytes: " + dictationInput.bytesEnqueued);
                    dictationInput.Dispose();
                    dictationInput = null;
                }
                if (voskEngine != null) { voskEngine.Dispose(); voskEngine = null; }
                voskDictation = false;
                dictationResultCallback = null;
                dictating = false;
                if (restore) Start();
                handler = DictationFinished;
            }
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
            const int AudioGain = 4;
            static readonly WaveInterop.WaveDelegate callback = OnWaveData;
            readonly Queue<byte> data = new Queue<byte>();
            internal Action<byte[]> ChunkHandler;
            internal long bytesEnqueued;
            IntPtr handle;
            IntPtr headerPtr;
            GCHeader gcHeader;
            volatile bool recording;
            bool deviceOpened;
            static readonly int HeaderSize = Marshal.SizeOf(typeof(WaveInterop.WaveHdr));
            static readonly object instancesSync = new object();
            static readonly List<WaveInStream> instances = new List<WaveInStream>();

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
                deviceOpened = true;
                try
                {
                    gcHeader = new GCHeader(BufferSize);
                    // WAVEHDR must stay at a fixed address: Windows keeps the pointer
                    // between callbacks, while a managed field can be moved by the GC.
                    headerPtr = Marshal.AllocHGlobal(HeaderSize);
                    WaveInterop.WaveHdr hdr = new WaveInterop.WaveHdr();
                    hdr.lpData = gcHeader.Pointer;
                    hdr.dwBufferLength = (uint)BufferSize;
                    Marshal.StructureToPtr(hdr, headerPtr, false);
                    hr = WaveInterop.waveInPrepareHeader(handle, headerPtr, (uint)HeaderSize);
                    if (hr != 0) throw new InvalidOperationException("waveInPrepareHeader failed: " + hr);
                    hr = WaveInterop.waveInAddBuffer(handle, headerPtr, (uint)HeaderSize);
                    if (hr != 0) throw new InvalidOperationException("waveInAddBuffer failed: " + hr);
                    lock (instancesSync) instances.Add(this);
                    WaveInterop.waveInStart(handle);
                    recording = true;
                }
                catch
                {
                    Dispose();
                    throw;
                }
            }

            static void OnWaveData(IntPtr hwi, uint msg, IntPtr instance, IntPtr param1, IntPtr param2)
            {
                // MM_WIM_DATA = 0x03C0 (CALLBACK_FUNCTION), WIM_DATA = 0x0003.
                // Ранее здесь было 0x0002 (WIM_CLOSE) — аудиобуфер игнорировался.
                if (msg != 0x0003 && msg != 0x03C0) return;
                // Статический owner ломался при смене экземпляра: колбэк от старого
                // устройства читал буфер уже закрытого потока. Ищем владельца по hwi.
                WaveInStream self = null;
                lock (instancesSync)
                {
                    for (int i = 0; i < instances.Count; i++)
                        if (instances[i].handle == hwi) { self = instances[i]; break; }
                }
                if (self == null) return;
                // Буфер и WAVEHDR не должны освобождаться во время чтения.
                byte[] chunk = null;
                Action<byte[]> handler = null;
                lock (self)
                {
                    if (!self.deviceOpened || self.handle == IntPtr.Zero) return;
                    try
                    {
                        if (param1 != IntPtr.Zero)
                        {
                            WaveInterop.WaveHdr hdr = (WaveInterop.WaveHdr)Marshal.PtrToStructure(param1, typeof(WaveInterop.WaveHdr));
                            int length = (int)hdr.dwBytesRecorded;
                            if (length > 0 && length <= BufferSize && hdr.lpData != IntPtr.Zero)
                            {
                                chunk = new byte[length];
                                Marshal.Copy(hdr.lpData, chunk, 0, length);
                                int peak = 0;
                                for (int k = 0; k + 1 < length; k += 2)
                                {
                                    int sample = chunk[k] | (chunk[k + 1] << 8);
                                    if (sample > 32767) sample -= 65536;
                                    int abs = sample < 0 ? -sample : sample;
                                    if (abs > peak) peak = abs;
                                    int amplified = sample * AudioGain;
                                    if (amplified > 32767) amplified = 32767;
                                    if (amplified < -32768) amplified = -32768;
                                    chunk[k] = (byte)(amplified & 0xFF);
                                    chunk[k + 1] = (byte)((amplified >> 8) & 0xFF);
                                }
                                if (self.bytesEnqueued == 0) Log.Write("voice wave peak: " + peak + " gain=" + AudioGain);
                                lock (self.data)
                                {
                                    foreach (byte b in chunk) self.data.Enqueue(b);
                                    System.Threading.Monitor.PulseAll(self.data);
                                }
                                if (self.bytesEnqueued == 0) Log.Write("voice wave first data: " + length + " bytes");
                                self.bytesEnqueued += length;
                                handler = self.ChunkHandler;
                            }
                        }
                    }
                    catch (Exception ex) { Log.Write("voice wave callback error: " + ex.Message); }
                    // Вернуть буфер даже при пустом/битом заголовке: иначе единственный
                    // буфер больше не заполнится.
                    if (self.deviceOpened && self.handle != IntPtr.Zero && self.headerPtr != IntPtr.Zero)
                        WaveInterop.waveInAddBuffer(self.handle, self.headerPtr, (uint)HeaderSize);
                }
                if (handler != null && chunk != null) handler(chunk);
            }

            public override bool CanRead { get { return true; } }
            public override bool CanSeek { get { return false; } }
            public override bool CanWrite { get { return false; } }
            // System.Speech завершает распознавание сразу, если Length == 0
            // (считает поток пустым). Живой аудиопоток имеет неограниченную длину.
            public override long Length { get { return long.MaxValue; } }
            public override long Position { get { return 0; } set { } }
            public override void Flush() { }

            public void StopRecording()
            {
                lock (data)
                {
                    recording = false;
                    System.Threading.Monitor.PulseAll(data);
                }
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                int written = 0;
                while (written < count)
                {
                    lock (data)
                    {
                        while (data.Count == 0 && recording)
                            System.Threading.Monitor.Wait(data, 50);
                        while (data.Count > 0 && written < count) buffer[offset + written++] = data.Dequeue();
                        if (data.Count == 0 && !recording) break;
                    }
                }
                return written;
            }

            public override long Seek(long offset, SeekOrigin origin) { return 0; }
            public override void SetLength(long value) { }
            public override void Write(byte[] buffer, int offset, int count) { }

            protected override void Dispose(bool disposing)
            {
                lock (this)
                {
                    lock (instancesSync) instances.Remove(this);
                    if (deviceOpened)
                    {
                        deviceOpened = false;
                        recording = false;
                        WaveInterop.waveInStop(handle);
                        WaveInterop.waveInReset(handle);
                        WaveInterop.waveInUnprepareHeader(handle, headerPtr, (uint)HeaderSize);
                        WaveInterop.waveInClose(handle);
                        handle = IntPtr.Zero;
                    }
                    if (headerPtr != IntPtr.Zero) { Marshal.FreeHGlobal(headerPtr); headerPtr = IntPtr.Zero; }
                    if (gcHeader != null) { gcHeader.Dispose(); gcHeader = null; }
                }
                base.Dispose(disposing);
            }

            sealed class GCHeader : IDisposable
            {
                IntPtr pointer;
                public GCHeader(int size) { pointer = Marshal.AllocHGlobal(size); }
                public IntPtr Pointer { get { return pointer; } }
                public void Dispose()
                {
                    if (pointer != IntPtr.Zero) { Marshal.FreeHGlobal(pointer); pointer = IntPtr.Zero; }
                }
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
                public static extern uint waveInPrepareHeader(IntPtr handle, IntPtr header, uint size);
                [DllImport("winmm.dll")]
                public static extern uint waveInUnprepareHeader(IntPtr handle, IntPtr header, uint size);
                [DllImport("winmm.dll")]
                public static extern uint waveInAddBuffer(IntPtr handle, IntPtr header, uint size);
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
