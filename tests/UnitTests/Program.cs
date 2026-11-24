using System;
using System.Collections.Generic;
using System.Diagnostics;
using MonitorPresets;

// Smoke-level unit tests over the shipped assembly. No external test framework:
// the harness runs this exe and checks CSHARP_TESTS_FAIL=0.
internal static class Program
{
    static int failures;

    static void Check(bool ok, string name)
    {
        if (ok) Console.WriteLine("PASS " + name);
        else { Console.WriteLine("FAIL " + name); failures++; }
    }

    static EventBinding Voice(string mode, string wake, string command)
    {
        EventBinding b = new EventBinding();
        b.type = "voice"; b.enabled = true;
        b.voiceMode = mode; b.wakeWord = wake; b.param = command;
        return b;
    }

    static int Main()
    {
        Check(Tools.SafeName(null) == "preset", "safeName.null");
        Check(Tools.SafeName("") == "preset", "safeName.empty");
        Check(Tools.SafeName("..") == "preset", "safeName.dotdot");
        Check(Tools.SafeName("C:\\temp\\evil\\preset") == "preset", "safeName.pathStripped");
        Check(Tools.SafeName("  abc  ") == "abc", "safeName.trimmed");
        string longName = new string('a', 200);
        Check(Tools.SafeName(longName).Length == 120, "safeName.lengthCap");

        Check(D.WaitUntil(delegate { return true; }, 1000, 10), "waitUntil.immediate");
        Stopwatch sw = Stopwatch.StartNew();
        bool timedOut = D.WaitUntil(delegate { return false; }, 120, 20);
        sw.Stop();
        Check(!timedOut && sw.ElapsedMilliseconds >= 100, "waitUntil.timeout");
        sw.Reset();
        sw.Start();
        bool delayed = D.WaitUntil(delegate { return sw.ElapsedMilliseconds >= 60; }, 1000, 10);
        sw.Stop();
        Check(delayed && sw.ElapsedMilliseconds < 500, "waitUntil.eventualSuccess");

        EventBinding[] bindings = new EventBinding[] {
            Voice("wake", "wakeword", "cmd one"),
            Voice("continuous", "", "cmd two")
        };
        List<string> commands = VoiceTriggerService.CollectVoicePhrases(bindings, false);
        Check(commands.Count == 2, "voicePhrases.commandsOnly");
        Check(commands.Contains("cmd one") && commands.Contains("cmd two"), "voicePhrases.allCommands");
        Check(!commands.Contains("wakeword"), "voicePhrases.noWake");
        List<string> all = VoiceTriggerService.CollectVoicePhrases(bindings, true);
        Check(all.Count == 3 && all.Contains("wakeword"), "voicePhrases.withWake");
        EventBinding[] dup = new EventBinding[] { Voice("continuous", "", "cmd one"), Voice("wake", "", "CMD ONE") };
        Check(VoiceTriggerService.CollectVoicePhrases(dup, false).Count == 1, "voicePhrases.caseInsensitiveDedup");
        EventBinding off = Voice("continuous", "", "off cmd"); off.enabled = false;
        EventBinding empty = Voice("continuous", "", "   ");
        EventBinding[] filtered = new EventBinding[] { off, empty, Voice("continuous", "", "ok cmd") };
        List<string> filteredPhrases = VoiceTriggerService.CollectVoicePhrases(filtered, false);
        Check(filteredPhrases.Count == 1 && filteredPhrases.Contains("ok cmd"), "voicePhrases.disabledSkipped");
        Check(filteredPhrases.Count == 1, "voicePhrases.emptySkipped");
        Check(VoiceTriggerService.IsContinuousCommand(bindings, "cmd two"), "voiceContinuous.yes");
        Check(!VoiceTriggerService.IsContinuousCommand(bindings, "cmd one"), "voiceContinuous.no");
        Check(!VoiceTriggerService.IsContinuousCommand(bindings, "wakeword"), "voiceContinuous.wakeIsNotCommand");

        EventBinding b1 = Voice("wake", "wakeword", "go");
        EventBinding b2 = Voice("continuous", "", "go");
        EventBinding b3 = Voice("continuous", "", "other");
        EventBinding offRule = Voice("continuous", "", "go"); offRule.enabled = false;
        EventBinding foreign = new EventBinding(); foreign.type = "hotkey"; foreign.param = "go";
        EventBinding[] rulesAll = new EventBinding[] { b1, b2, b3, offRule, foreign };
        Check(EventManager.FindVoiceRules(rulesAll, " GO ").Count == 2, "voiceRules.allMatches");
        Check(EventManager.FindVoiceRules(rulesAll, "wakeword").Count == 0, "voiceRules.wakeNotCommand");
        Check(EventManager.FindVoiceRules(rulesAll, "missing").Count == 0, "voiceRules.noMatch");
        Check(EventManager.FindVoiceRules(rulesAll, "").Count == 0, "voiceRules.emptyPhrase");

        Check(VoiceTriggerService.NormalizeDictationText("  privet   mir  ") == "privet mir", "voiceDictation.collapse");
        Check(VoiceTriggerService.NormalizeDictationText("Privet") == "Privet", "voiceDictation.case");
        Check(VoiceTriggerService.NormalizeDictationText("   ") == "", "voiceDictation.empty");
        Check(VoiceTriggerService.NormalizeDictationText(null) == "", "voiceDictation.null");
        Check(VoiceTriggerService.DictationGrammarTypeName() == "System.Speech.Recognition.DictationGrammar", "voiceDictation.grammarType");
        Check(VoiceTriggerService.DictationEngineForLanguage("ru") == "vosk", "voiceDictation.engineRu");
        Check(VoiceTriggerService.DictationEngineForLanguage("en") == "system", "voiceDictation.engineEn");
        Check(VoiceTriggerService.DictationEngineForLanguage("de") == "system", "voiceDictation.engineOther");
        Check(VoiceTriggerService.VoskTextFromResult("{\"text\" : \"привет мир\"}") == "привет мир", "voiceDictation.voskResultText");
        Check(VoiceTriggerService.VoskTextFromResult("{\"text\" : \"\"}") == "", "voiceDictation.voskResultEmpty");

        Console.WriteLine("CSHARP_TESTS_FAIL=" + failures);
        return failures;
    }
}
