using System;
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

        string[] types = EventStore.Types;
        Check(types.Length == 6, "eventTypes.six");
        bool hasVoice = false;
        foreach (string type in types) { if (type == "voice") hasVoice = true; }
        Check(!hasVoice, "eventTypes.noVoice");
        Check(EventStore.TypeName("schedule").Length > 0, "eventTypes.typeNameWorks");

        Check(SchemeDisplayToggles.CanWrite(true, true), "displayGate.bothOn");
        Check(!SchemeDisplayToggles.CanWrite(true, false), "displayGate.localOff");
        Check(!SchemeDisplayToggles.CanWrite(false, true), "displayGate.globalOff");
        Check(!SchemeDisplayToggles.CanWrite(false, false), "displayGate.bothOff");
        Check(SchemeDisplayToggles.WriteValue(true, true, 42) == 42, "displayValue.written");
        Check(!SchemeDisplayToggles.WriteValue(true, false, 42).HasValue, "displayValue.localOffNull");
        Check(!SchemeDisplayToggles.WriteValue(false, true, 42).HasValue, "displayValue.globalOffNull");
        Check(SchemeDisplayToggles.LocalFromSaved(25), "displaySaved.hasValue");
        Check(!SchemeDisplayToggles.LocalFromSaved(null), "displaySaved.noValue");

        Console.WriteLine("CSHARP_TESTS_FAIL=" + failures);
        return failures;
    }
}
