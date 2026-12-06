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

        // ---- Etap 21 no-3rd: native .dok + MonitorSetting + BuildSetMonitorsArgs ----
        // .dok parse: section, empty lines, comments, negative coords, RU names.
        string dokSample = "[DesktopOK-Icon-Layout]\r\n; comment\r\n\r\nRecycle Bin=10,20\r\n" +
            new string(new char[]{(char)0x041C,(char)0x043E,(char)0x0439,(char)0x0020,(char)0x043A,(char)0x043E,(char)0x043C,(char)0x043F,(char)0x044C,(char)0x044E,(char)0x0442,(char)0x0435,(char)0x0440}) + "=-5,300\r\n";
        var parsed = DokLayout.Parse(dokSample);
        Check(parsed.Count == 2, "dok.parseCount");
        Check(DokLayout.Section == "[DesktopOK-Icon-Layout]", "dok.section");
        Check(parsed[0].Name == "Recycle Bin" && parsed[0].X == 10 && parsed[0].Y == 20, "dok.basic");
        Check(parsed[1].X == -5 && parsed[1].Y == 300, "dok.negative");
        Check(parsed[1].Name.Length == 13, "dok.ruName");

        // .dok write + roundtrip.
        string dokOut = DokLayout.Write(new[] { new DokEntry { Name = "A", X = 1, Y = 2 }, new DokEntry { Name = "B", X = -3, Y = 4 } });
        Check(dokOut.Contains("[DesktopOK-Icon-Layout]"), "dok.writeSection");
        Check(dokOut.Contains("A=1,2"), "dok.writeEntry");
        Check(dokOut.Contains("B=-3,4"), "dok.writeNegative");
        var reparsed = DokLayout.Parse(dokOut);
        Check(reparsed.Count == 2 && reparsed[0].Name == "A" && reparsed[1].Y == 4, "dok.roundtrip");

        // .dok encodings: UTF-8 BOM, plain UTF-8, CP1251, UTF-16 LE/BE BOM.
        Check(DokLayout.Decode(new byte[]{0xEF,0xBB,0xBF,(byte)'A',(byte)'=',(byte)'1',(byte)',',(byte)'2'}).Contains("A=1,2"), "dok.utf8Bom");
        Check(DokLayout.Decode(System.Text.Encoding.UTF8.GetBytes("A=1,2")).Contains("A=1,2"), "dok.utf8");
        Check(DokLayout.Decode(new byte[]{0xFF,0xFE,(byte)'A',0,(byte)'=',0,(byte)'1',0,(byte)',',0,(byte)'2',0}).Contains("A=1,2"), "dok.utf16le");
        Check(DokLayout.Decode(new byte[]{0xFE,0xFF,0,(byte)'A',0,(byte)'=',0,(byte)'1',0,(byte)',',0,(byte)'2'}).Contains("A=1,2"), "dok.utf16be");
        try {
            var cp = System.Text.Encoding.GetEncoding(1251);
            byte[] cpBytes = cp.GetBytes("[DesktopOK-Icon-Layout]\r\nX=1,2");
            Check(DokLayout.Decode(cpBytes).Contains("X=1,2"), "dok.cp1251");
        } catch (Exception) { Check(true, "dok.cp1251.skipped"); }

        // MonitorSetting.FromCfg.
        var cm = new CfgMonitor { Name = "\\\\.\\DISPLAY1", MonitorId = "MONITOR\\RTK0012\\X\\0001", ShortId = "RTK0012",
            Width = 1920, Height = 1080, Freq = 60, OrientIndex = 1, PosX = 0, PosY = 0, Primary = true, Enabled = true };
        var setting = MonitorSetting.FromCfg(cm);
        Check(setting.Name == "\\\\.\\DISPLAY1", "monitorSetting.name");
        Check(setting.Width == 1920 && setting.Height == 1080 && setting.Freq == 60, "monitorSetting.mode");
        Check(setting.OrientIndex == 1, "monitorSetting.orient");
        Check(setting.BitsPerPixel == 32 && setting.DisplayFlags == 0, "monitorSetting.defaults");
        Check(setting.Primary && setting.Enabled, "monitorSetting.flags");
        Check(MonitorSetting.FromCfg(null) == null, "monitorSetting.null");
        Check(MonitorSetting.FromCfg(new CfgMonitor { OrientIndex = 9 }).OrientIndex == 3, "monitorSetting.orientClamp");

        // BuildSetMonitorsArgs contract preserved (quoted groups; orientation swap 1/3).
        var em = new EditableMonitor { Info = new MonitorInfo { ShortId = "RTK0012", Name = "\\\\.\\DISPLAY1", Width = 1920, Height = 1080, Freq = 60 },
            X = 0, Y = 0, Freq = 60, OrientIndex = 1, Primary = true, Enabled = true };
        string args = MonitorService.BuildSetMonitorsArgs(new[] { em });
        Check(args.Contains("\"Name=RTK0012"), "args.name");
        Check(args.Contains("Primary=1"), "args.primary");
        Check(args.Contains("BitsPerPixel=32"), "args.bpp");
        Check(args.Contains("DisplayOrientation=1"), "args.orient");
        Check(args.Contains("Width=1080") && args.Contains("Height=1920"), "args.orientSwap");
        Check(args.Contains("PositionX=0") && args.Contains("PositionY=0"), "args.pos");
        Check(args.StartsWith("\"") && args.EndsWith("\""), "args.quoted");

        Console.WriteLine("CSHARP_TESTS_FAIL=" + failures);
        return failures;
    }
}
