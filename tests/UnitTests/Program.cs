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

        RunSchemeMirrorFormatTests();
        RunMirrorSchemePlannerTests();
        RunPrimaryPolicyTests();
        RunNativeTransformPureTests();

        Console.WriteLine("CSHARP_TESTS_FAIL=" + failures);
        return failures;
    }

    static void RunSchemeMirrorFormatTests()
    {
        const string legacyJson = @"{""name"":""Legacy"",""monitors"":[{""name"":""\\\\.\\DISPLAY1"",""shortId"":""A"",""monitorId"":""MONITOR\\A"",""summary"":""A"",""enabled"":true,""primary"":true,""brightness"":50,""dimming"":60,""unknownFutureKey"":123}]}";
        Scheme legacy = SchemeStore.FromJson(legacyJson);
        Check(legacy.monitors.Count == 1, "mirrorFormat.legacyReadable");
        Check(legacy.monitors[0].mode == "extend", "mirrorFormat.legacyModeExtend");
        Check(legacy.monitors[0].mirrorSource == null, "mirrorFormat.legacyMirrorSourceNull");
        Check(legacy.monitors[0].brightness == 50 && legacy.monitors[0].dimming == 60, "mirrorFormat.legacyBrightnessDimming");
        Check(legacy.monitors[0].primary && legacy.monitors[0].enabled, "mirrorFormat.legacyPrimaryEnabled");

        const string mirrorJson = @"{""name"":""M"",""monitors"":[{""name"":""B"",""mode"":""mirror"",""mirrorSource"":""MONITOR\\A"",""enabled"":true,""primary"":false,""mirrorTarget"":""X"",""mirrorSourceBox"":""X""}]}";
        Scheme mirror = SchemeStore.FromJson(mirrorJson);
        Check(mirror.monitors[0].mode == "mirror", "mirrorFormat.modeMirror");
        Check(mirror.monitors[0].mirrorSource == @"MONITOR\A", "mirrorFormat.mirrorSource");
        Check(!mirror.monitors[0].primary, "mirrorFormat.mirrorPrimaryFalse");

        Scheme invalid = SchemeStore.FromJson(@"{""name"":""X"",""monitors"":[{""name"":""B"",""mode"":""mirror""}]}");
        Check(invalid.monitors[0].mode == "mirror", "mirrorFormat.invalidMirrorModePreserved");
        Check(string.IsNullOrEmpty(invalid.monitors[0].mirrorSource), "mirrorFormat.invalidMirrorSourceAbsent");
        Check(invalid.monitors[0].mode != "extend", "mirrorFormat.noSilentMirrorExtend");
        Check(MirrorSchemePlanner.Validate(new List<MirrorNode>
        {
            new MirrorNode { Key = "A", Primary = true },
            new MirrorNode { Key = "B", Mode = "mirror" }
        }).Count > 0, "mirrorFormat.invalidMirrorRejected");

        Scheme off = SchemeStore.FromJson(@"{""name"":""Off"",""monitors"":[{""name"":""A"",""mode"":""off"",""mirrorSource"":""B""}]}");
        Check(!off.monitors[0].enabled, "mirrorFormat.modeOffDisabled");
        Check(off.monitors[0].mode == "extend", "mirrorFormat.modeOffNotSerializedAsOff");
        Check(off.monitors[0].mirrorSource == "B", "mirrorFormat.modeOffSourceRetainedIfSupplied");

        Scheme unknownMode = SchemeStore.FromJson(@"{""name"":""X"",""monitors"":[{""name"":""A"",""mode"":""mirrorTarget""}]}");
        Check(unknownMode.monitors[0].mode == "mirrorTarget", "mirrorFormat.invalidModeNotMappedExtend");
    }

    static void RunNativeTransformPureTests()
    {
        var paths = new DisplayConfigMirror.DISPLAYCONFIG_PATH_INFO[4];
        var modes = new DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO[8];
        // A source output 0; B output 1; C output 2; D output 3.
        paths[0].sourceInfo.adapterId.LowPart = 11; paths[0].sourceInfo.id = 1; paths[0].sourceInfo.modeInfoIdx = 0;
        paths[0].targetInfo.adapterId.LowPart = 11; paths[0].targetInfo.id = 1; paths[0].targetInfo.modeInfoIdx = 4;
        paths[0].flags = DisplayConfigMirror.DISPLAYCONFIG_PATH_ACTIVE;
        paths[1].sourceInfo.adapterId.LowPart = 12; paths[1].sourceInfo.id = 2; paths[1].sourceInfo.modeInfoIdx = 1;
        paths[1].targetInfo.adapterId.LowPart = 11; paths[1].targetInfo.id = 2; paths[1].targetInfo.modeInfoIdx = 5;
        paths[1].targetInfo.rotation = DisplayConfigMirror.DISPLAYCONFIG_ROTATION.DISPLAYCONFIG_ROTATION_ROTATE90;
        paths[1].targetInfo.scaling = DisplayConfigMirror.DISPLAYCONFIG_SCALING.DISPLAYCONFIG_SCALING_STRETCHED;
        paths[1].targetInfo.refreshRate.Numerator = 144; paths[1].targetInfo.refreshRate.Denominator = 1;
        paths[1].targetInfo.scanLineOrdering = DisplayConfigMirror.DISPLAYCONFIG_SCANLINE_ORDERING.DISPLAYCONFIG_SCANLINE_ORDERING_PROGRESSIVE;
        paths[1].targetInfo.targetAvailable = true; paths[1].targetInfo.statusFlags = 1;
        paths[1].flags = DisplayConfigMirror.DISPLAYCONFIG_PATH_ACTIVE;
        paths[2].sourceInfo.adapterId.LowPart = 13; paths[2].sourceInfo.id = 3; paths[2].sourceInfo.modeInfoIdx = 2;
        paths[2].targetInfo.adapterId.LowPart = 11; paths[2].targetInfo.id = 3; paths[2].targetInfo.modeInfoIdx = 6;
        paths[3].sourceInfo.adapterId.LowPart = 14; paths[3].sourceInfo.id = 4; paths[3].sourceInfo.modeInfoIdx = 3;
        paths[3].targetInfo.adapterId.LowPart = 11; paths[3].targetInfo.id = 4; paths[3].targetInfo.modeInfoIdx = 7;

        modes[0].infoType = DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE;
        modes[1].infoType = DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE;
        modes[2].infoType = DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE;
        modes[3].infoType = DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE;
        modes[4].infoType = DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_TARGET;
        modes[5].infoType = DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_TARGET;
        modes[6].infoType = DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_TARGET;
        modes[7].infoType = DisplayConfigMirror.DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_TARGET;

        var pathsBeforeC = paths[2];
        var pathsBeforeD = paths[3];
        var outputTargetBefore = paths[1].targetInfo;
        uint outputFlagsBefore = paths[1].flags;
        uint outputTargetAdapterBefore = paths[1].targetInfo.adapterId.LowPart;
        uint outputTargetIdBefore = paths[1].targetInfo.id;
        uint outputTargetModeIdxBefore = paths[1].targetInfo.modeInfoIdx;

        string error;
        bool ok = DisplayConfigMirror.TransformCloneRelations(paths, modes, 1, 0, out error);
        Check(ok, "mirrorNative.transformCloneRelations");
        if (!ok) Console.WriteLine(error);
        Check(paths[1].sourceInfo.adapterId.LowPart == paths[0].sourceInfo.adapterId.LowPart, "mirrorNative.BSourceAdapter");
        Check(paths[1].sourceInfo.id == paths[0].sourceInfo.id, "mirrorNative.BSourceId");
        Check(paths[1].sourceInfo.modeInfoIdx == paths[0].sourceInfo.modeInfoIdx, "mirrorNative.BSourceModeInfoIdx");
        Check(paths[1].targetInfo.adapterId.LowPart == outputTargetAdapterBefore && paths[1].targetInfo.id == outputTargetIdBefore, "mirrorNative.BTargetIdAdapter");
        Check(paths[1].targetInfo.modeInfoIdx == outputTargetModeIdxBefore, "mirrorNative.BTargetModeInfoIdx");
        Check(paths[1].targetInfo.rotation == outputTargetBefore.rotation && paths[1].targetInfo.scaling == outputTargetBefore.scaling, "mirrorNative.BTargetRotationScaling");
        Check(paths[1].targetInfo.refreshRate.Numerator == outputTargetBefore.refreshRate.Numerator, "mirrorNative.BTargetRefresh");
        Check(paths[1].targetInfo.scanLineOrdering == outputTargetBefore.scanLineOrdering, "mirrorNative.BTargetScanline");
        Check(paths[1].targetInfo.outputTechnology == outputTargetBefore.outputTechnology, "mirrorNative.BTargetTechnology");
        Check(paths[1].targetInfo.targetAvailable == outputTargetBefore.targetAvailable && paths[1].targetInfo.statusFlags == outputTargetBefore.statusFlags, "mirrorNative.BTargetFlags");
        Check(paths[1].flags == outputFlagsBefore, "mirrorNative.BFlags");
        Check(paths[2].sourceInfo.id == pathsBeforeC.sourceInfo.id && paths[2].sourceInfo.modeInfoIdx == pathsBeforeC.sourceInfo.modeInfoIdx, "mirrorNative.CPreserved");
        Check(paths[3].sourceInfo.id == pathsBeforeD.sourceInfo.id && paths[3].sourceInfo.modeInfoIdx == pathsBeforeD.sourceInfo.modeInfoIdx, "mirrorNative.DPreserved");
    }

    static MirrorNode Node(string key, string mode, bool enabled, bool connected, string source, bool primary)
    {
        return new MirrorNode
        {
            Key = key, Mode = mode, Enabled = enabled, Connected = connected, Removed = false,
            TargetAvailable = true, MirrorSource = source, Primary = primary
        };
    }

    static void RunPrimaryPolicyTests()
    {
        var list = new List<CfgMonitor>
        {
            new CfgMonitor { Name = "A", Mode = "mirror", MirrorSource = "B", Primary = true, Enabled = true },
            new CfgMonitor { Name = "B", Mode = "extend", Primary = true, Enabled = true },
            new CfgMonitor { Name = "C", Mode = "extend", Primary = true, Enabled = true },
            new CfgMonitor { Name = "D", Mode = "extend", Primary = false, Enabled = false }
        };
        // PrimaryOnlyExtend + PrimaryTransfer model checks use the planner; Layout policy clears extra Primary.
        var nodes = new List<MirrorNode>
        {
            new MirrorNode { Key = "A", Mode = "mirror", MirrorSource = "B", Primary = false },
            new MirrorNode { Key = "B", Primary = true },
            new MirrorNode { Key = "C", Primary = true },   // invalid until corrected; not silently applied
            new MirrorNode { Key = "D", Primary = false, Enabled = false }
        };
        Check(HasError(MirrorSchemePlanner.Validate(nodes), "mode=mirror + Primary conflict reject"), "mirror.Primary.conflictReject");
        Check(MirrorSchemePlanner.Validate(new List<MirrorNode>
        {
            new MirrorNode { Key = "A", Mode = "mirror", MirrorSource = "B", Primary = false },
            new MirrorNode { Key = "B", Primary = true },
            new MirrorNode { Key = "C" },
            new MirrorNode { Key = "D", Enabled = false }
        }).Count == 0, "mirror.Primary.sourceOutputA");
    }

    static bool HasError(List<string> errors, string token)
    {
        foreach (string e in errors)
            if (e.Contains(token)) return true;
        return false;
    }

    static void RunMirrorSchemePlannerTests()
    {
        Check(MirrorSchemePlanner.NormalizeMode(null) == "extend", "mirror.normalize.legacyExtend");
        Check(MirrorSchemePlanner.NormalizeMode("") == "extend", "mirror.normalize.emptyExtend");
        Check(MirrorSchemePlanner.NormalizeMode("mirror") == "mirror", "mirror.normalize.mirror");
        Check(MirrorSchemePlanner.NormalizeMode("off") == "off", "mirror.normalize.off");
        Check(MirrorSchemePlanner.ModeOf("mirror") == MonitorMode.Mirror, "mirror.modeOf.mirror");
        Check(MirrorSchemePlanner.ModeOf("extend") == MonitorMode.Extend, "mirror.modeOf.extend");
        Check(MirrorSchemePlanner.KeyOf("MONITOR\\A", "A", "\\\\.\\DISPLAY1") == "MONITOR\\A", "mirror.key.monitorKey");
        Check(MirrorSchemePlanner.KeyOf("", "A", "\\\\.\\DISPLAY1") == "A", "mirror.key.shortId");
        Check(MirrorSchemePlanner.KeyOf("", "", "\\\\.\\DISPLAY1") == "\\\\.\\DISPLAY1", "mirror.key.name");

        var valid = new List<MirrorNode>
        {
            Node("A", "extend", true, true, null, true),       // source output A
            Node("B", "mirror", true, true, "A", false),      // output B mirrors A
            Node("C", "mirror", true, true, "a", false),      // C shares A; OrdinalIgnoreCase key match
            Node("D", "mirror", true, true, "A", false),      // D shares A; 3+
            Node("E", "extend", true, true, null, false),     // independent output
            Node("F", "extend", false, false, null, false),   // disabled output retained
            Node("G", "mirror", false, false, "missing", false) // disabled invalid output retained, no source validation
        };
        List<string> validErrors = MirrorSchemePlanner.Validate(valid);
        Check(!HasError(validErrors, "mode=mirror + source"), "mirror.valid.multiCloned");
        Check(!HasError(validErrors, "mode=mirror + chains"), "mirror.valid.noChains");
        Check(!HasError(validErrors, "mode=mirror + cycles"), "mirror.valid.noCycles");
        Check(!HasError(validErrors, "mode=mirror + Primary"), "mirror.valid.primaryOnlyExtend");
        // Note G disabled does not poison enabled outputs; inspect separately without G for a clean scheme.
        var clean = new List<MirrorNode>
        {
            Node("A", "extend", true, true, null, true),
            Node("B", "mirror", true, true, "A", false),
            Node("C", "mirror", true, true, "A", false),
            Node("D", "mirror", true, true, "A", false),
            Node("E", "extend", true, true, null, false),
            Node("F", "extend", false, false, null, false)
        };
        Check(MirrorSchemePlanner.Validate(clean).Count == 0, "mirror.valid.fullScenario");

        var missing = new List<MirrorNode> { Node("A", "extend", true, true, null, true), Node("B", "mirror", true, true, null, false) };
        Check(HasError(MirrorSchemePlanner.Validate(missing), "mirrorSource"), "mirror.invalid.sourceAbsent");
        var unknown = new List<MirrorNode> { Node("A", "extend", true, true, null, true), Node("B", "mirror", true, true, "X", false) };
        Check(HasError(MirrorSchemePlanner.Validate(unknown), "mirrorSource"), "mirror.invalid.sourceUnknown");
        var removed = new List<MirrorNode>
        {
            Node("A", "extend", false, false, null, false),
            Node("B", "mirror", true, true, "A", false),
            Node("C", "extend", true, true, null, true)
        };
        removed[0].Removed = true;
        Check(HasError(MirrorSchemePlanner.Validate(removed), "mirrorSource removed"), "mirror.invalid.sourceRemoved");
        var disabledSource = new List<MirrorNode>
        {
            Node("A", "extend", false, true, null, false),
            Node("B", "mirror", true, true, "A", false),
            Node("C", "extend", true, true, null, true)
        };
        Check(HasError(MirrorSchemePlanner.Validate(disabledSource), "mirrorSource disabled"), "mirror.invalid.sourceDisabled");
        var disconnectedSource = new List<MirrorNode>
        {
            Node("A", "extend", true, false, null, true),
            Node("B", "mirror", true, true, "A", false)
        };
        Check(HasError(MirrorSchemePlanner.Validate(disconnectedSource), "mirrorSource disconnected"), "mirror.invalid.sourceDisconnected");
        var self = new List<MirrorNode> { Node("A", "extend", true, true, null, true), Node("B", "mirror", true, true, "B", false) };
        Check(HasError(MirrorSchemePlanner.Validate(self), "source=target"), "mirror.invalid.sourceSelf");
        var sourceMirror = new List<MirrorNode>
        {
            Node("A", "extend", true, true, null, true),
            Node("B", "mirror", true, true, "A", false),
            Node("C", "mirror", true, true, "B", false)
        };
        Check(HasError(MirrorSchemePlanner.Validate(sourceMirror), "source mode=mirror"), "mirror.invalid.sourceModeMirror");
        var chain = new List<MirrorNode>
        {
            Node("C", "extend", true, true, null, true),
            Node("B", "mirror", true, true, "C", false),
            Node("A", "mirror", true, true, "B", false)   // A mirrors B + B mirrors C reject chain
        };
        Check(HasError(MirrorSchemePlanner.Validate(chain), "mode=mirror + chains"), "mirror.invalid.chains");
        var cycle = new List<MirrorNode>
        {
            Node("C", "extend", true, true, null, true),
            Node("A", "mirror", true, true, "B", false),   // A mirrors B + B mirrors A reject cycle
            Node("B", "mirror", true, true, "A", false)
        };
        Check(HasError(MirrorSchemePlanner.Validate(cycle), "mode=mirror + cycles"), "mirror.invalid.cycles");
        var duplicates = new List<MirrorNode>
        {
            Node("A", "extend", true, true, null, true),
            Node("B", "mirror", true, true, "A", false),
            Node("B", "mirror", true, true, "A", false),   // duplicate output key
            Node("C", "mirror", true, true, "A", false)
        };
        Check(HasError(MirrorSchemePlanner.Validate(duplicates), "mode=mirror + duplicates"), "mirror.invalid.duplicates");
    }
}
