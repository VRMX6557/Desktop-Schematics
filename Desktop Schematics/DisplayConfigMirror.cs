using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace MonitorPresets
{
    // Full mirror native topology. C#5, .NET Framework 4.8, no unsafe, no third-party.
    // Mode=mirror output B shares source output A sourceInfo; B targetInfo/flags stay output B.
    // If complete native preflight cannot be constructed, return honest error; never fall back.
    public static class DisplayConfigMirror
    {
        public const uint ERROR_SUCCESS = 0;
        public const uint ERROR_FILE_NOT_FOUND = 2;
        public const uint ERROR_ACCESS_DENIED = 5;
        public const uint ERROR_INVALID_NAME = 123;   // ERROR_INVALID_NAME is 123 on Windows
        public const uint ERROR_INVALID_PARAMETER = 87;
        public const uint ERROR_NOT_SUPPORTED = 50;
        public const uint ERROR_GEN_FAILURE = 31;
        public const uint ERROR_BAD_CONFIGURATION = 1610;
        public const uint ERROR_INSUFFICIENT_BUFFER = 122;

        public const uint DISPLAYCONFIG_PATH_MODE_IDX_INVALID = 0xffffffff;
        public const uint DISPLAYCONFIG_PATH_TARGET_MODE_IDX_INVALID = 0xffff;
        public const uint DISPLAYCONFIG_PATH_DESKTOP_IMAGE_IDX_INVALID = 0xffff;
        public const uint DISPLAYCONFIG_PATH_SOURCE_MODE_IDX_INVALID = 0xffff;
        public const uint DISPLAYCONFIG_PATH_CLONE_GROUP_INVALID = 0xffff;
        public const uint DISPLAYCONFIG_PATH_ACTIVE = 0x00000001;
        public const uint DISPLAYCONFIG_PATH_SUPPORT_VIRTUAL_MODE = 0x00000008;

        public const uint SDC_APPLY = 0x00000080;
        public const uint SDC_VALIDATE = 0x00000040;
        public const uint SDC_USE_SUPPLIED_DISPLAY_CONFIG = 0x00000020;
        public const uint SDC_NO_OPTIMIZATION = 0x00000100;       // optional; not required
        public const uint SDC_SAVE_TO_DATABASE = 0x00000200;      // optional; not required
        public const uint SDC_ALLOW_CHANGES = 0x00000400;
        public const uint SDC_FORCE_MODE_ENUMERATION = 0x00001000; // optional; not required
        public const uint SDC_VIRTUAL_MODE_AWARE = 0x00008000;     // matching query/set only if preflight used it
        public const uint SDC_VIRTUAL_REFRESH_RATE_AWARE = 0x00020000;

        public const uint QDC_ONLY_ACTIVE_PATHS = 0x00000002;
        public const uint QDC_ALL_PATHS = 0x00000001;
        public const uint QDC_DATABASE_CURRENT = 0x00000004;
        public const uint QDC_VIRTUAL_MODE_AWARE = 0x00000010;
        public const uint QDC_INCLUDE_HMD = 0x00000020;
        public const uint QDC_VIRTUAL_REFRESH_RATE_AWARE = 0x00000040;

        public const uint MirrorApplyFlags = SDC_APPLY | SDC_USE_SUPPLIED_DISPLAY_CONFIG | SDC_ALLOW_CHANGES;   // required
        public const uint MirrorValidateFlags = SDC_VALIDATE | SDC_USE_SUPPLIED_DISPLAY_CONFIG | SDC_ALLOW_CHANGES;   // preflight
        public const uint FullMirrorNativeTopologyUnavailableCode = 0xFFFFFFFF;
        private static readonly IntPtr NoReservedPointer = IntPtr.Zero;   // IntPtr reserved; no unsafe

        // Requirement: supplied display configuration only; no topology shortcuts, no external tools,
        // no silent conversion, no output alias.

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct LUID
        {
            public uint LowPart;
            public int HighPart;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_RATIONAL
        {
            public uint Numerator;
            public uint Denominator;
        }

        public enum DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY : uint
        {
            // Structure uses the correct DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY type.
        }

        public enum DISPLAYCONFIG_SCANLINE_ORDERING : uint
        {
            DISPLAYCONFIG_SCANLINE_ORDERING_UNSPECIFIED = 0,
            DISPLAYCONFIG_SCANLINE_ORDERING_PROGRESSIVE = 1,
            DISPLAYCONFIG_SCANLINE_ORDERING_INTERLACED = 2,
            DISPLAYCONFIG_SCANLINE_ORDERING_INTERLACED_UPPERFIELDFIRST = 2,
            DISPLAYCONFIG_SCANLINE_ORDERING_INTERLACED_LOWERFIELDFIRST = 3,
            DISPLAYCONFIG_SCANLINE_ORDERING_FORCE_UINT32 = 0xFFFFFFFF
        }

        public enum DISPLAYCONFIG_ROTATION : uint
        {
            DISPLAYCONFIG_ROTATION_IDENTITY = 1,
            DISPLAYCONFIG_ROTATION_ROTATE90 = 2,
            DISPLAYCONFIG_ROTATION_ROTATE180 = 3,
            DISPLAYCONFIG_ROTATION_ROTATE270 = 4,
            DISPLAYCONFIG_ROTATION_FORCE_UINT32 = 0xFFFFFFFF
        }

        public enum DISPLAYCONFIG_SCALING : uint
        {
            DISPLAYCONFIG_SCALING_IDENTITY = 1,
            DISPLAYCONFIG_SCALING_CENTERED = 2,
            DISPLAYCONFIG_SCALING_STRETCHED = 3,
            DISPLAYCONFIG_SCALING_ASPECTRATIOCENTEREDMAX = 4,
            DISPLAYCONFIG_SCALING_CUSTOM = 5,
            DISPLAYCONFIG_SCALING_PREFERRED = 128,
            DISPLAYCONFIG_SCALING_FORCE_UINT32 = 0xFFFFFFFF
        }

        public enum DISPLAYCONFIG_MODE_INFO_TYPE : uint
        {
            DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE = 1,
            DISPLAYCONFIG_MODE_INFO_TYPE_TARGET = 2,
            DISPLAYCONFIG_MODE_INFO_TYPE_DESKTOP_IMAGE = 3,
            DISPLAYCONFIG_MODE_INFO_TYPE_FORCE_UINT32 = 0xFFFFFFFF
        }

        public enum DISPLAYCONFIG_PIXELFORMAT : uint
        {
            DISPLAYCONFIG_PIXELFORMAT_8BPP = 1,
            DISPLAYCONFIG_PIXELFORMAT_16BPP = 2,
            DISPLAYCONFIG_PIXELFORMAT_24BPP = 3,
            DISPLAYCONFIG_PIXELFORMAT_32BPP = 4,
            DISPLAYCONFIG_PIXELFORMAT_NONGDI = 5,
            DISPLAYCONFIG_PIXELFORMAT_FORCE_UINT32 = 0xffffffff
        }

        public enum DISPLAYCONFIG_TOPOLOGY_ID : uint
        {
            // Intentionally no cloning/topology shortcuts; supplied SetDisplayConfig only.
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_2DREGION
        {
            public uint cx;
            public uint cy;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_VIDEO_SIGNAL_INFO
        {
            public ulong pixelRate;
            public DISPLAYCONFIG_RATIONAL hSyncFreq;
            public DISPLAYCONFIG_RATIONAL vSyncFreq;
            public DISPLAYCONFIG_2DREGION activeSize;
            public DISPLAYCONFIG_2DREGION totalSize;
            public uint videoStandard;
            public DISPLAYCONFIG_SCANLINE_ORDERING scanLineOrdering;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_TARGET_MODE
        {
            public DISPLAYCONFIG_VIDEO_SIGNAL_INFO targetVideoSignalInfo;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_POINTL
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_RECTL
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_SOURCE_MODE
        {
            public uint width;
            public uint height;
            public DISPLAYCONFIG_PIXELFORMAT pixelFormat;
            public DISPLAYCONFIG_POINTL position;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_DESKTOP_IMAGE_INFO
        {
            public DISPLAYCONFIG_POINTL PathSourceSize;
            public DISPLAYCONFIG_RECTL DesktopImageRegion;
            public DISPLAYCONFIG_RECTL DesktopImageClip;
        }

        [StructLayout(LayoutKind.Explicit, Pack = 4)]
        public struct DISPLAYCONFIG_MODE_INFO
        {
            [FieldOffset(0)] public DISPLAYCONFIG_MODE_INFO_TYPE infoType;
            [FieldOffset(4)] public uint id;
            [FieldOffset(8)] public LUID adapterId;
            [FieldOffset(16)] public DISPLAYCONFIG_TARGET_MODE targetMode;
            [FieldOffset(16)] public DISPLAYCONFIG_SOURCE_MODE sourceMode;
            [FieldOffset(16)] public DISPLAYCONFIG_DESKTOP_IMAGE_INFO desktopImageInfo;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_PATH_SOURCE_INFO
        {
            public LUID adapterId;
            public uint id;
            public uint modeInfoIdx;   // union modeInfoIdx / cloneGroupId; non-virtual route only
            public uint statusFlags;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_PATH_TARGET_INFO
        {
            public LUID adapterId;
            public uint id;
            public uint modeInfoIdx;   // union modeInfoIdx; targetMode/desktop indices preserved in full query when virtual
            public DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY outputTechnology;
            public DISPLAYCONFIG_ROTATION rotation;
            public DISPLAYCONFIG_SCALING scaling;
            public DISPLAYCONFIG_RATIONAL refreshRate;
            public DISPLAYCONFIG_SCANLINE_ORDERING scanLineOrdering;
            [MarshalAs(UnmanagedType.Bool)] public bool targetAvailable;
            public uint statusFlags;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_PATH_INFO
        {
            public DISPLAYCONFIG_PATH_SOURCE_INFO sourceInfo;
            public DISPLAYCONFIG_PATH_TARGET_INFO targetInfo;
            public uint flags;
        }

        public enum DISPLAYCONFIG_DEVICE_INFO_TYPE : uint
        {
            DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME = 1,          // DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME
            DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME = 2,          // DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME
            DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_PREFERRED_MODE = 3,
            DISPLAYCONFIG_DEVICE_INFO_GET_ADAPTER_NAME = 4,         // DISPLAYCONFIG_DEVICE_INFO_GET_ADAPTER_NAME
            DISPLAYCONFIG_DEVICE_INFO_SET_TARGET_PERSISTENCE = 5,
            DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_BASE_TYPE = 6,
            DISPLAYCONFIG_DEVICE_INFO_GET_SUPPORT_VIRTUAL_RESOLUTION = 7,
            DISPLAYCONFIG_DEVICE_INFO_SET_SUPPORT_VIRTUAL_RESOLUTION = 8,
            DISPLAYCONFIG_DEVICE_INFO_GET_ADVANCED_COLOR_INFO = 9,
            DISPLAYCONFIG_DEVICE_INFO_SET_ADVANCED_COLOR_STATE = 10,
            DISPLAYCONFIG_DEVICE_INFO_GET_SDR_WHITE_LEVEL = 11,
            DISPLAYCONFIG_DEVICE_INFO_FORCE_UINT32 = 0xFFFFFFFF
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_DEVICE_INFO_HEADER
        {
            public DISPLAYCONFIG_DEVICE_INFO_TYPE type;
            public uint size;
            public LUID adapterId;
            public uint id;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4, CharSet = CharSet.Unicode)]
        public struct DISPLAYCONFIG_SOURCE_DEVICE_NAME
        {
            public DISPLAYCONFIG_DEVICE_INFO_HEADER header;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string viewGdiDeviceName;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public struct DISPLAYCONFIG_TARGET_DEVICE_NAME_FLAGS
        {
            public uint value;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4, CharSet = CharSet.Unicode)]
        public struct DISPLAYCONFIG_TARGET_DEVICE_NAME
        {
            public DISPLAYCONFIG_DEVICE_INFO_HEADER header;
            public DISPLAYCONFIG_TARGET_DEVICE_NAME_FLAGS flags;
            public DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY outputTechnology;
            public ushort edidManufactureId;
            public ushort edidProductCodeId;
            public uint connectorInstance;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string monitorFriendlyDeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string monitorDevicePath;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4, CharSet = CharSet.Unicode)]
        public struct DISPLAYCONFIG_ADAPTER_NAME
        {
            public DISPLAYCONFIG_DEVICE_INFO_HEADER header;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string adapterDevicePath;
        }

        [DllImport("user32.dll", SetLastError = true, ExactSpelling = true, CharSet = CharSet.Unicode)]
        public static extern int GetDisplayConfigBufferSizes(uint flags, out uint numPathArrayElements, out uint numModeInfoArrayElements);

        [DllImport("user32.dll", SetLastError = true, ExactSpelling = true, CharSet = CharSet.Unicode)]
        public static extern int QueryDisplayConfig(
            uint flags,
            ref uint numPathArrayElements,
            [Out] DISPLAYCONFIG_PATH_INFO[] pathArray,
            ref uint numModeInfoArrayElements,
            [Out] DISPLAYCONFIG_MODE_INFO[] modeInfoArray,
            out DISPLAYCONFIG_TOPOLOGY_ID currentTopologyId);

        [DllImport("user32.dll", SetLastError = true, ExactSpelling = true, CharSet = CharSet.Unicode)]
        public static extern int SetDisplayConfig(
            uint numPathArrayElements,
            [In, Out] DISPLAYCONFIG_PATH_INFO[] pathArray,
            uint numModeInfoArrayElements,
            [In, Out] DISPLAYCONFIG_MODE_INFO[] modeInfoArray,
            uint flags);

        [DllImport("user32.dll", SetLastError = true, ExactSpelling = true, CharSet = CharSet.Unicode)]
        public static extern int DisplayConfigGetDeviceInfo(ref DISPLAYCONFIG_SOURCE_DEVICE_NAME request);

        [DllImport("user32.dll", SetLastError = true, ExactSpelling = true, CharSet = CharSet.Unicode)]
        public static extern int DisplayConfigGetDeviceInfo(ref DISPLAYCONFIG_TARGET_DEVICE_NAME request);

        [DllImport("user32.dll", SetLastError = true, ExactSpelling = true, CharSet = CharSet.Unicode)]
        public static extern int DisplayConfigGetDeviceInfo(ref DISPLAYCONFIG_ADAPTER_NAME request);

        private class MirrorLink
        {
            public string OutputKey = "";
            public string SourceKey = "";
            public int OutputPathIndex;
            public int SourcePathIndex;
            public uint OutputTargetAdapterLow;
            public int OutputTargetAdapterHigh;
            public uint OutputTargetId;
            public uint OriginalOutputFlags;
        }

        private class EditableSnapshot
        {
            public EditableMonitor Monitor;
            public string Mode;
            public string MirrorSource;
            public bool Primary;
            public bool Enabled;
            public int X, Y, Freq, OrientIndex;
            public bool HasPosition;
            public int Brightness, Dimming;
            public bool BrightnessOn, DimmingOn;
            public int Width, Height, PosX, PosY;
        }

        public static bool ApplyMirrorScheme(List<EditableMonitor> snapshot, out string error)
        {
            error = "";
            var mons = new List<EditableMonitor>();
            if (snapshot != null)
                foreach (EditableMonitor em in snapshot)
                    if (em != null) mons.Add(em);   // no silent duplicate removal

            List<EditableSnapshot> schemeSnapshot = SnapshotEditable(mons);
            var validationErrors = ValidateSnapshot(mons);
            if (validationErrors.Count > 0)
            {
                error = ModeMirrorInvalid(validationErrors);
                return false;
            }

            DISPLAYCONFIG_PATH_INFO[] originalPaths;
            DISPLAYCONFIG_MODE_INFO[] originalModes;
            string queryError;
            if (!QuerySnapshot(QDC_ONLY_ACTIVE_PATHS, out originalPaths, out originalModes, out queryError))
            {
                error = MirrorSchemePlanner.FullMirrorNativeTopologyUnavailable + "; mode=mirror not applied; " + queryError;
                return false;
            }

            DISPLAYCONFIG_PATH_INFO[] originalAllPaths;
            DISPLAYCONFIG_MODE_INFO[] originalAllModes;
            string originalAllError;
            QuerySnapshot(QDC_ALL_PATHS, out originalAllPaths, out originalAllModes, out originalAllError);   // original inactive snapshot; no silent remap
            Dictionary<string, bool> originalPrimary = CapturePrimaryFlags();

            DISPLAYCONFIG_PATH_INFO[] workPaths;
            DISPLAYCONFIG_MODE_INFO[] workModes;
            string buildError;
            List<MirrorLink> links;
            if (!TryBuildCompleteTransformation(mons, originalPaths, originalModes, out workPaths, out workModes, out links, out buildError))
            {
                error = MirrorSchemePlanner.FullMirrorNativeTopologyUnavailable + "; mode=mirror not applied; " + buildError;
                return false;
            }

            bool nativeAttempted = false;
            string failureReason = "";
            try
            {
                int validateResult = SetDisplayConfig(
                    (uint)workPaths.Length,
                    CopyPaths(workPaths),
                    (uint)workModes.Length,
                    CopyModes(workModes),
                    SDC_VALIDATE | SDC_USE_SUPPLIED_DISPLAY_CONFIG | SDC_ALLOW_CHANGES);   // preflight
                nativeAttempted = true;   // preflight can construct; native validate attempted, no hidden topology flags
                if (validateResult != (int)ERROR_SUCCESS)
                {
                    failureReason = "SetDisplayConfig SDC_VALIDATE failed " + DescribeError(validateResult);
                }
                else
                {
                    int applyResult = SetDisplayConfig(
                        (uint)workPaths.Length,
                        CopyPaths(workPaths),
                        (uint)workModes.Length,
                        CopyModes(workModes),
                        SDC_APPLY | SDC_USE_SUPPLIED_DISPLAY_CONFIG | SDC_ALLOW_CHANGES);   // required apply flags
                    if (applyResult != (int)ERROR_SUCCESS)
                        failureReason = "SetDisplayConfig SDC_APPLY failed " + DescribeError(applyResult);
                    else if (!VerifyMirrorApplied(originalPaths, workPaths, workModes, links, out queryError))
                        failureReason = "post-apply re-query verification failed: " + queryError;
                    else if (!VerifyPrimaryUnchanged(originalPrimary))
                        failureReason = "Primary re-query verification failed";
                }
            }
            catch (Exception ex)
            {
                failureReason = "SetDisplayConfig exception: " + ex.Message;
                nativeAttempted = true;
            }

            if (failureReason.Length == 0)
            {
                error = "";
                return true;
            }

            string rollbackError;
            bool rollbackOk = RollbackOriginal(originalPaths, originalModes, originalPrimary, out rollbackError);
            RestoreEditableSnapshot(schemeSnapshot);   // in-memory rollback; .cfg/.scheme.json/mr not written
            if (!rollbackOk)
            {
                error = MirrorSchemePlanner.MirrorNotAppliedRollbackFailedPartial + "; " + failureReason + "; " + rollbackError;
            }
            else
            {
                error = "mode=mirror not applied; rollback restored; " + failureReason;
            }
            if (!nativeAttempted) error += "; native call was not attempted";
            return false;
        }

        public static List<string> ValidateSnapshot(IEnumerable<EditableMonitor> mons)
        {
            var errors = new List<string>();
            var list = new List<EditableMonitor>();
            if (mons != null)
                foreach (EditableMonitor em in mons)
                    if (em != null) list.Add(em);
            foreach (EditableMonitor em in list)
            {
                string key = MirrorSchemePlanner.KeyOf(em.Info);
                if (!MirrorSchemePlanner.IsValidSchemeMode(em.Mode))
                    errors.Add("mode invalid: " + key + " " + em.Mode);
            }
            var nodes = MonitorService.BuildMirrorNodes(list);
            errors.AddRange(MirrorSchemePlanner.Validate(nodes));
            return errors;
        }

        // Pure testable transform: B.sourceInfo <- A.sourceInfo source ids + shared source modeInfoIdx.
        // B.targetInfo, B output id/adapter, B target modeInfoIdx, output technology, rotation/scaling,
        // refreshRate, scanLineOrdering, targetAvailable,statusFlags, B.flags, modeInfoArray are preserved.
        public static bool TransformCloneRelations(
            DISPLAYCONFIG_PATH_INFO[] paths,
            DISPLAYCONFIG_MODE_INFO[] modeInfoArray,
            int outputPathIndex,
            int sourcePathIndex,
            out string error)
        {
            error = "";
            if (paths == null || modeInfoArray == null) { error = "modeInfoArray/paths missing"; return false; }
            if (outputPathIndex < 0 || outputPathIndex >= paths.Length) { error = "output B path index invalid"; return false; }
            if (sourcePathIndex < 0 || sourcePathIndex >= paths.Length) { error = "source output A path index invalid"; return false; }
            if (outputPathIndex == sourcePathIndex) { error = "mode=mirror + source=target"; return false; }

            DISPLAYCONFIG_PATH_INFO outputBefore = paths[outputPathIndex];   // B original
            DISPLAYCONFIG_PATH_TARGET_INFO targetBefore = outputBefore.targetInfo;
            uint outputFlagsBefore = outputBefore.flags;
            LUID outputTargetAdapterBefore = targetBefore.adapterId;
            uint outputTargetIdBefore = targetBefore.id;
            uint outputTargetModeInfoIdxBefore = targetBefore.modeInfoIdx;
            DISPLAYCONFIG_RATIONAL outputRefreshBefore = targetBefore.refreshRate;
            DISPLAYCONFIG_ROTATION outputRotationBefore = targetBefore.rotation;
            DISPLAYCONFIG_SCALING outputScalingBefore = targetBefore.scaling;
            DISPLAYCONFIG_SCANLINE_ORDERING outputScanBefore = targetBefore.scanLineOrdering;
            DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY outputTechnologyBefore = targetBefore.outputTechnology;
            bool outputTargetAvailableBefore = targetBefore.targetAvailable;
            uint outputTargetStatusBefore = targetBefore.statusFlags;
            DISPLAYCONFIG_MODE_INFO[] modesBefore = CopyModes(modeInfoArray);

            DISPLAYCONFIG_PATH_INFO sourceA = paths[sourcePathIndex];
            DISPLAYCONFIG_PATH_INFO outputB = paths[outputPathIndex];
            outputB.sourceInfo.adapterId = sourceA.sourceInfo.adapterId;   // B.sourceInfo.adapterId = A.sourceInfo.adapterId
            outputB.sourceInfo.id = sourceA.sourceInfo.id;                 // B.sourceInfo.id = A.sourceInfo.id
            outputB.sourceInfo.modeInfoIdx = sourceA.sourceInfo.modeInfoIdx;   // B.sourceInfo.modeInfoIdx = A.sourceInfo.modeInfoIdx
            // keep B.sourceInfo.statusFlags; keep B.targetInfo output B id/adapter + modeInfoIdx + output properties
            paths[outputPathIndex] = outputB;

            // Validate that only B source identity/source-mode pointer changed; no hidden target/flag changes.
            DISPLAYCONFIG_PATH_INFO check = paths[outputPathIndex];
            if (!LuidEquals(check.targetInfo.adapterId, outputTargetAdapterBefore) || check.targetInfo.id != outputTargetIdBefore ||
                check.targetInfo.modeInfoIdx != outputTargetModeInfoIdxBefore || check.targetInfo.outputTechnology != outputTechnologyBefore ||
                check.targetInfo.rotation != outputRotationBefore || check.targetInfo.scaling != outputScalingBefore ||
                !RationalEquals(check.targetInfo.refreshRate, outputRefreshBefore) || check.targetInfo.scanLineOrdering != outputScanBefore ||
                check.targetInfo.targetAvailable != outputTargetAvailableBefore || check.targetInfo.statusFlags != outputTargetStatusBefore ||
                check.flags != outputFlagsBefore)
            {
                error = "B targetInfo/flags were not preserved";
                return false;
            }
            for (int i = 0; i < modeInfoArray.Length; i++)
            {
                // We don't rewrite modeInfoArray; shared source is referenced by B, B original source removed only if unreferenced + remap.
                if (!ModeInfoEquals(modeInfoArray[i], modesBefore[i])) { error = "modeInfoArray changed"; return false; }
            }
            return true;
        }

        private static bool TryBuildCompleteTransformation(
            List<EditableMonitor> mons,
            DISPLAYCONFIG_PATH_INFO[] originalPaths,
            DISPLAYCONFIG_MODE_INFO[] originalModes,
            out DISPLAYCONFIG_PATH_INFO[] workPaths,
            out DISPLAYCONFIG_MODE_INFO[] workModes,
            out List<MirrorLink> links,
            out string error)
        {
            workPaths = CopyPaths(originalPaths ?? new DISPLAYCONFIG_PATH_INFO[0]);
            workModes = CopyModes(originalModes ?? new DISPLAYCONFIG_MODE_INFO[0]);
            links = new List<MirrorLink>();
            error = "";

            if (originalPaths == null || originalModes == null || originalPaths.Length == 0)
            { error = "no active DISPLAYCONFIG_PATH_INFO"; return false; }

            var appKeyToGdiName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (EditableMonitor em in mons)
            {
                if (em.Info == null) { error = "MonitorInfo missing"; return false; }
                string key = MirrorSchemePlanner.KeyOf(em.Info);
                if (key.Length == 0) { error = "mirrorSource/key empty"; return false; }
                if (appKeyToGdiName.ContainsKey(key)) { error = "mode=mirror + duplicates key " + key; return false; }
                appKeyToGdiName[key] = em.Info.Name ?? "";
            }

            var pathByGdiName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var outputKeyToPath = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < originalPaths.Length; i++)
            {
                string viewGdiName = GetSourceGdiName(originalPaths[i]);
                if (string.IsNullOrEmpty(viewGdiName)) { error = "DISPLAYCONFIG_SOURCE_DEVICE_NAME viewGdiDeviceName unavailable"; return false; }
                pathByGdiName[viewGdiName] = i;
                // Match app key by GDI name as fallback when app key == \\.\DISPLAYx.
                if (!outputKeyToPath.ContainsKey(viewGdiName)) outputKeyToPath[viewGdiName] = i;
            }

            // Map app key -> DISPLAYCONFIG source/target ids. No app key == LUID assumptions.
            var pathIndexByAppKey = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, string> kv in appKeyToGdiName)
            {
                int pidx;
                string gdiName = kv.Value ?? "";
                if (string.IsNullOrEmpty(gdiName)) gdiName = kv.Key;   // app key may itself be \\.\DISPLAYx
                if (pathByGdiName.TryGetValue(gdiName, out pidx) || pathByGdiName.TryGetValue(kv.Key, out pidx))
                    pathIndexByAppKey[kv.Key] = pidx;
            }

            // Strict full output set preflight. If output set mismatch, reject explicitly before native calls.
            // Full active outputs include currently active outputs; disabled scheme outputs retain last-known data but are
            // excluded from native active-output target set. Enabled outputs must map 1:1 to active query paths.
            var activeMons = new List<EditableMonitor>();
            foreach (EditableMonitor em in mons)
                if (em != null && em.Enabled) activeMons.Add(em);
            if (activeMons.Count != originalPaths.Length)
            {
                error = "full active outputs mismatch schemeEnabled=" + activeMons.Count + " queryActive=" + originalPaths.Length +
                    "; currently active + target disabled/enabled in scheme not constructible as active output set";
                return false;
            }
            foreach (EditableMonitor em in activeMons)
            {
                string key = MirrorSchemePlanner.KeyOf(em.Info);
                int unused;
                if (!pathIndexByAppKey.TryGetValue(key, out unused))
                {
                    // fallback match app key to GDI name
                    string name = em.Info.Name ?? key;
                    if (!pathByGdiName.TryGetValue(name, out unused))
                    { error = "output set mismatch key=" + key; return false; }
                    pathIndexByAppKey[key] = unused;
                }
            }

            var mirrorOutputs = new List<EditableMonitor>();
            foreach (EditableMonitor em in activeMons)
                if (MirrorSchemePlanner.IsMirror(em.Mode)) mirrorOutputs.Add(em);   // disabled outputs are excluded from active target set
            if (mirrorOutputs.Count == 0) { error = "no mode=mirror output"; return false; }

            foreach (EditableMonitor output in mirrorOutputs)
            {
                string outputKey = MirrorSchemePlanner.KeyOf(output.Info);
                string sourceKey = (output.MirrorSource ?? "").Trim();
                int outputIndex;
                int sourceIndex;
                if (!pathIndexByAppKey.TryGetValue(outputKey, out outputIndex))
                { error = "find output B failed key=" + outputKey; return false; }
                if (!pathIndexByAppKey.TryGetValue(sourceKey, out sourceIndex))
                { error = "find source output A failed mirrorSource=" + sourceKey; return false; }
                if (outputIndex == sourceIndex) { error = "mode=mirror + source=target"; return false; }

                // Source output A native checks. No conflicts, no remap, source output A mode=extend enabled connected.
                DISPLAYCONFIG_PATH_INFO sourceA = originalPaths[sourceIndex];
                DISPLAYCONFIG_PATH_INFO outputB = originalPaths[outputIndex];
                if ((sourceA.flags & DISPLAYCONFIG_PATH_ACTIVE) == 0) { error = "source output A not active"; return false; }
                if ((outputB.flags & DISPLAYCONFIG_PATH_ACTIVE) == 0) { error = "output B not active"; return false; }
                if (!outputB.targetInfo.targetAvailable) { error = "output B targetAvailable=false"; return false; }
                if ((outputB.flags & DISPLAYCONFIG_PATH_SUPPORT_VIRTUAL_MODE) != 0)
                { error = "DISPLAYCONFIG_PATH_SUPPORT_VIRTUAL_MODE requires verified virtual-cloning route; reject"; return false; }
                if (!LuidEquals(outputB.targetInfo.adapterId, sourceA.sourceInfo.adapterId))
                { error = "cross-adapter rejected; no silent fallback; full mirror native topology unavailable"; return false; }
                if (sourceA.sourceInfo.modeInfoIdx == DISPLAYCONFIG_PATH_SOURCE_MODE_IDX_INVALID ||
                    outputB.targetInfo.modeInfoIdx == DISPLAYCONFIG_PATH_TARGET_MODE_IDX_INVALID ||
                    sourceA.sourceInfo.modeInfoIdx >= workModes.Length || outputB.targetInfo.modeInfoIdx >= workModes.Length)
                { error = "modeInfoIdx invalid or out of range"; return false; }
                if (workModes[sourceA.sourceInfo.modeInfoIdx].infoType != DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE ||
                    workModes[outputB.targetInfo.modeInfoIdx].infoType != DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_TARGET)
                { error = "DISPLAYCONFIG_MODE_INFO_TYPE source/target mismatch"; return false; }
                if (workModes[sourceA.sourceInfo.modeInfoIdx].sourceMode.pixelFormat == DISPLAYCONFIG_PIXELFORMAT.DISPLAYCONFIG_PIXELFORMAT_NONGDI)
                { error = "DISPLAYCONFIG_PIXELFORMAT_NONGDI rejected"; return false; }

                string transformError;
                if (!TransformCloneRelations(workPaths, workModes, outputIndex, sourceIndex, out transformError))
                { error = transformError; return false; }
                links.Add(new MirrorLink
                {
                    OutputKey = outputKey,
                    SourceKey = sourceKey,
                    OutputPathIndex = outputIndex,
                    SourcePathIndex = sourceIndex,
                    OutputTargetAdapterLow = outputB.targetInfo.adapterId.LowPart,
                    OutputTargetAdapterHigh = outputB.targetInfo.adapterId.HighPart,
                    OutputTargetId = outputB.targetInfo.id,
                    OriginalOutputFlags = outputB.flags
                });
            }
            return true;
        }

        private static bool VerifyMirrorApplied(
            DISPLAYCONFIG_PATH_INFO[] originalPaths,
            DISPLAYCONFIG_PATH_INFO[] sentPaths,
            DISPLAYCONFIG_MODE_INFO[] sentModes,
            List<MirrorLink> links,
            out string error)
        {
            error = "";
            DISPLAYCONFIG_PATH_INFO[] currentPaths;
            DISPLAYCONFIG_MODE_INFO[] currentModes;
            string queryError;
            if (!QuerySnapshot(QDC_ONLY_ACTIVE_PATHS, out currentPaths, out currentModes, out queryError))
            { error = queryError; return false; }
            if (currentPaths.Length != originalPaths.Length)
            { error = "output count changed original=" + originalPaths.Length + " current=" + currentPaths.Length; return false; }
            if (!ModeInfoArrayEquals(sentModes, currentModes))
            { error = "modeInfoArray verification failed"; return false; }

            foreach (MirrorLink link in links)
            {
                DISPLAYCONFIG_PATH_INFO sentB = sentPaths[link.OutputPathIndex];
                DISPLAYCONFIG_PATH_INFO sentA = sentPaths[link.SourcePathIndex];
                // C#5 no nullable; FindPathByTarget returns found flag out.
                bool found;
                DISPLAYCONFIG_PATH_INFO currentB = FindPathByTarget(currentPaths, sentB.targetInfo.adapterId, sentB.targetInfo.id, out found);
                if (!found) { error = "output B not found key=" + link.OutputKey; return false; }
                if (!LuidEquals(currentB.sourceInfo.adapterId, sentA.sourceInfo.adapterId) ||
                    currentB.sourceInfo.id != sentA.sourceInfo.id ||
                    currentB.sourceInfo.modeInfoIdx != sentA.sourceInfo.modeInfoIdx)
                { error = "B.sourceInfo not shared with source output A key=" + link.OutputKey; return false; }
                if (!LuidEquals(currentB.targetInfo.adapterId, sentB.targetInfo.adapterId) || currentB.targetInfo.id != sentB.targetInfo.id ||
                    currentB.targetInfo.modeInfoIdx != sentB.targetInfo.modeInfoIdx || currentB.targetInfo.outputTechnology != sentB.targetInfo.outputTechnology ||
                    currentB.targetInfo.rotation != sentB.targetInfo.rotation || currentB.targetInfo.scaling != sentB.targetInfo.scaling ||
                    !RationalEquals(currentB.targetInfo.refreshRate, sentB.targetInfo.refreshRate) ||
                    currentB.targetInfo.scanLineOrdering != sentB.targetInfo.scanLineOrdering ||
                    currentB.targetInfo.targetAvailable != sentB.targetInfo.targetAvailable || currentB.targetInfo.statusFlags != sentB.targetInfo.statusFlags ||
                    currentB.flags != sentB.flags)
                { error = "B targetInfo/flags changed key=" + link.OutputKey; return false; }
            }

            // C/D independent or cloned outputs + source output A + unrelated outputs preserved.
            var changedOutputs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (MirrorLink link in links)
            {
                DISPLAYCONFIG_PATH_INFO sentB = sentPaths[link.OutputPathIndex];
                changedOutputs.Add(TargetKey(sentB.targetInfo.adapterId, sentB.targetInfo.id));
            }
            foreach (DISPLAYCONFIG_PATH_INFO before in originalPaths)
            {
                string key = TargetKey(before.targetInfo.adapterId, before.targetInfo.id);
                if (changedOutputs.Contains(key)) continue;
                bool found;
                DISPLAYCONFIG_PATH_INFO after = FindPathByTarget(currentPaths, before.targetInfo.adapterId, before.targetInfo.id, out found);
                if (!found) { error = "unrelated output disappeared " + key; return false; }
                if (!LuidEquals(after.sourceInfo.adapterId, before.sourceInfo.adapterId) || after.sourceInfo.id != before.sourceInfo.id ||
                    after.sourceInfo.modeInfoIdx != before.sourceInfo.modeInfoIdx ||
                    !LuidEquals(after.targetInfo.adapterId, before.targetInfo.adapterId) || after.targetInfo.id != before.targetInfo.id ||
                    after.targetInfo.modeInfoIdx != before.targetInfo.modeInfoIdx || after.targetInfo.outputTechnology != before.targetInfo.outputTechnology ||
                    after.targetInfo.rotation != before.targetInfo.rotation || after.targetInfo.scaling != before.targetInfo.scaling ||
                    !RationalEquals(after.targetInfo.refreshRate, before.targetInfo.refreshRate) ||
                    after.targetInfo.scanLineOrdering != before.targetInfo.scanLineOrdering ||
                    after.targetInfo.targetAvailable != before.targetInfo.targetAvailable || after.targetInfo.statusFlags != before.targetInfo.statusFlags ||
                    after.flags != before.flags)
                { error = "unrelated output changed key=" + key; return false; }
            }
            return true;
        }

        private static bool RollbackOriginal(
            DISPLAYCONFIG_PATH_INFO[] originalPaths,
            DISPLAYCONFIG_MODE_INFO[] originalModes,
            Dictionary<string, bool> originalPrimary,
            out string error)
        {
            error = "";
            string callError = "";
            bool restoredCall = false;
            try
            {
                int r = SetDisplayConfig(
                    (uint)originalPaths.Length,
                    CopyPaths(originalPaths),
                    (uint)originalModes.Length,
                    CopyModes(originalModes),
                    SDC_APPLY | SDC_USE_SUPPLIED_DISPLAY_CONFIG | SDC_ALLOW_CHANGES);   // rollback original snapshot; no scheme commit to undo
                restoredCall = r == (int)ERROR_SUCCESS;
                if (!restoredCall) callError = "rollback SetDisplayConfig failed " + DescribeError(r);
            }
            catch (Exception ex)
            {
                callError = "rollback exception " + ex.Message;
            }

            string verifyError;
            bool restoredVerify = VerifyRestoredOriginal(originalPaths, originalModes, originalPrimary, out verifyError);
            if (restoredCall && restoredVerify)
            {
                error = "";
                return true;
            }
            if (callError.Length > 0) error = callError;
            else if (verifyError != null && verifyError.Length > 0) error = verifyError;
            else error = "rollback re-query verify failed";
            if (callError.Length > 0 && verifyError != null && verifyError.Length > 0)
                error = callError + "; verify: " + verifyError;
            return false;
        }

        private static bool VerifyRestoredOriginal(
            DISPLAYCONFIG_PATH_INFO[] originalPaths,
            DISPLAYCONFIG_MODE_INFO[] originalModes,
            Dictionary<string, bool> originalPrimary,
            out string error)
        {
            error = "";
            DISPLAYCONFIG_PATH_INFO[] currentPaths;
            DISPLAYCONFIG_MODE_INFO[] currentModes;
            string queryError;
            if (!QuerySnapshot(QDC_ONLY_ACTIVE_PATHS, out currentPaths, out currentModes, out queryError))
            { error = queryError; return false; }
            if (currentPaths.Length != originalPaths.Length)
            { error = "rollback output count mismatch"; return false; }
            foreach (DISPLAYCONFIG_PATH_INFO before in originalPaths)
            {
                bool found;
                DISPLAYCONFIG_PATH_INFO after = FindPathByTarget(currentPaths, before.targetInfo.adapterId, before.targetInfo.id, out found);
                if (!found) { error = "rollback output missing"; return false; }
                if (!LuidEquals(after.sourceInfo.adapterId, before.sourceInfo.adapterId) || after.sourceInfo.id != before.sourceInfo.id ||
                    after.sourceInfo.modeInfoIdx != before.sourceInfo.modeInfoIdx ||
                    !LuidEquals(after.targetInfo.adapterId, before.targetInfo.adapterId) || after.targetInfo.id != before.targetInfo.id ||
                    after.targetInfo.modeInfoIdx != before.targetInfo.modeInfoIdx ||
                    !RationalEquals(after.targetInfo.refreshRate, before.targetInfo.refreshRate) ||
                    after.targetInfo.rotation != before.targetInfo.rotation || after.targetInfo.scaling != before.targetInfo.scaling ||
                    after.targetInfo.scanLineOrdering != before.targetInfo.scanLineOrdering ||
                    after.targetInfo.outputTechnology != before.targetInfo.outputTechnology ||
                    after.targetInfo.targetAvailable != before.targetInfo.targetAvailable || after.targetInfo.statusFlags != before.targetInfo.statusFlags ||
                    after.flags != before.flags)
                { error = "rollback path mismatch"; return false; }
            }
            if (!ModeInfoArrayEquals(originalModes, currentModes)) { error = "rollback modeInfoArray verification failed"; return false; }
            // Re-query verify modeInfoArray + Primary. Full byte-for-byte hardware verification requires explicit test.
            if (!VerifyPrimaryUnchanged(originalPrimary)) { error = "rollback Primary verification failed"; return false; }
            return true;
        }

        private static bool VerifyPrimaryUnchanged(Dictionary<string, bool> originalPrimary)
        {
            try
            {
                if (originalPrimary == null || originalPrimary.Count == 0) return true;
                Dictionary<string, bool> current = CapturePrimaryFlags();
                foreach (KeyValuePair<string, bool> kv in originalPrimary)
                {
                    bool value;
                    if (!current.TryGetValue(kv.Key, out value)) return false;
                    if (value != kv.Value) return false;
                }
                return true;
            }
            catch { return false; }
        }

        private static Dictionary<string, bool> CapturePrimaryFlags()
        {
            var map = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            try
            {
                List<MonitorInfo> current = MonitorService.GetMonitors(true);
                foreach (MonitorInfo mi in current)
                {
                    string key = MonitorService.MonitorKey(mi.MonitorId, mi.ShortId, mi.Name);
                    if (key.Length == 0) continue;
                    map[key] = mi.Primary;
                }
            }
            catch (Exception ex) { Log.Write("CapturePrimaryFlags error: " + ex.Message); }
            return map;
        }

        private static bool QuerySnapshot(
            uint flags,
            out DISPLAYCONFIG_PATH_INFO[] paths,
            out DISPLAYCONFIG_MODE_INFO[] modes,
            out string error)
        {
            paths = new DISPLAYCONFIG_PATH_INFO[0];
            modes = new DISPLAYCONFIG_MODE_INFO[0];
            error = "";
            try
            {
                for (int attempt = 0; attempt < 4; attempt++)
                {
                    uint pathCount;
                    uint modeCount;
                    int sizeResult = GetDisplayConfigBufferSizes(flags, out pathCount, out modeCount);
                    if (sizeResult != (int)ERROR_SUCCESS)
                    { error = "GetDisplayConfigBufferSizes failed " + DescribeError(sizeResult); return false; }

                    var pathArray = new DISPLAYCONFIG_PATH_INFO[pathCount];
                    var modeArray = new DISPLAYCONFIG_MODE_INFO[modeCount];
                    uint numPaths = pathCount;
                    uint numModes = modeCount;
                    DISPLAYCONFIG_TOPOLOGY_ID topology;
                    int queryResult = QueryDisplayConfig(flags, ref numPaths, pathArray, ref numModes, modeArray, out topology);
                    if (queryResult == (int)ERROR_INSUFFICIENT_BUFFER) continue;   // ERROR_INSUFFICIENT_BUFFER retry
                    if (queryResult != (int)ERROR_SUCCESS)
                    { error = "QueryDisplayConfig failed " + DescribeError(queryResult); return false; }
                    if (numPaths < pathArray.Length) Array.Resize(ref pathArray, (int)numPaths);   // Array.Resize C#5 OK
                    if (numModes < modeArray.Length) Array.Resize(ref modeArray, (int)numModes);
                    paths = pathArray;
                    modes = modeArray;
                    return true;
                }
                error = "QueryDisplayConfig ERROR_INSUFFICIENT_BUFFER retry exhausted";
                return false;
            }
            catch (Exception ex)
            { error = "QueryDisplayConfig exception " + ex.Message; return false; }
        }

        private static string GetSourceGdiName(DISPLAYCONFIG_PATH_INFO path)
        {
            try
            {
                var req = new DISPLAYCONFIG_SOURCE_DEVICE_NAME();
                req.header.type = DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME;
                req.header.size = (uint)Marshal.SizeOf(typeof(DISPLAYCONFIG_SOURCE_DEVICE_NAME));
                req.header.adapterId = path.sourceInfo.adapterId;
                req.header.id = path.sourceInfo.id;
                req.viewGdiDeviceName = "";
                if (DisplayConfigGetDeviceInfo(ref req) != (int)ERROR_SUCCESS) return null;
                return req.viewGdiDeviceName ?? "";
            }
            catch { return null; }
        }

        private static string TargetKey(LUID adapterId, uint id)
        {
            return adapterId.LowPart.ToString() + ":" + adapterId.HighPart.ToString() + ":" + id.ToString();
        }

        private static DISPLAYCONFIG_PATH_INFO FindPathByTarget(DISPLAYCONFIG_PATH_INFO[] paths, LUID adapterId, uint id, out bool found)
        {
            found = false;
            if (paths == null) return new DISPLAYCONFIG_PATH_INFO();
            for (int i = 0; i < paths.Length; i++)
            {
                if (!LuidEquals(paths[i].targetInfo.adapterId, adapterId) || paths[i].targetInfo.id != id) continue;
                found = true;
                return paths[i];
            }
            return new DISPLAYCONFIG_PATH_INFO();
        }

        private static DISPLAYCONFIG_PATH_INFO FindPathByTarget(DISPLAYCONFIG_PATH_INFO[] paths, LUID adapterId, uint id)
        {
            bool found;
            return FindPathByTarget(paths, adapterId, id, out found);
        }

        private static bool LuidEquals(LUID a, LUID b)
        {
            return a.LowPart == b.LowPart && a.HighPart == b.HighPart;
        }

        private static bool RationalEquals(DISPLAYCONFIG_RATIONAL a, DISPLAYCONFIG_RATIONAL b)
        {
            return a.Numerator == b.Numerator && a.Denominator == b.Denominator;
        }

        private static bool ModeInfoArrayEquals(DISPLAYCONFIG_MODE_INFO[] a, DISPLAYCONFIG_MODE_INFO[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (!ModeInfoEquals(a[i], b[i])) return false;
            return true;
        }

        private static bool ModeInfoEquals(DISPLAYCONFIG_MODE_INFO a, DISPLAYCONFIG_MODE_INFO b)
        {
            if (a.infoType != b.infoType || a.id != b.id || !LuidEquals(a.adapterId, b.adapterId)) return false;
            if (a.infoType == DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE)
                return SourceModeEquals(a.sourceMode, b.sourceMode);
            if (a.infoType == DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_TARGET)
                return VideoSignalInfoEquals(a.targetMode.targetVideoSignalInfo, b.targetMode.targetVideoSignalInfo);
            if (a.infoType == DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_DESKTOP_IMAGE)
                return PointEquals(a.desktopImageInfo.PathSourceSize, b.desktopImageInfo.PathSourceSize) &&
                    RectLongEquals(a.desktopImageInfo.DesktopImageRegion, b.desktopImageInfo.DesktopImageRegion) &&
                    RectLongEquals(a.desktopImageInfo.DesktopImageClip, b.desktopImageInfo.DesktopImageClip);
            return true;
        }

        private static bool SourceModeEquals(DISPLAYCONFIG_SOURCE_MODE a, DISPLAYCONFIG_SOURCE_MODE b)
        {
            return a.width == b.width && a.height == b.height && a.pixelFormat == b.pixelFormat &&
                a.position.x == b.position.x && a.position.y == b.position.y;
        }

        private static bool VideoSignalInfoEquals(DISPLAYCONFIG_VIDEO_SIGNAL_INFO a, DISPLAYCONFIG_VIDEO_SIGNAL_INFO b)
        {
            return a.pixelRate == b.pixelRate && RationalEquals(a.hSyncFreq, b.hSyncFreq) && RationalEquals(a.vSyncFreq, b.vSyncFreq) &&
                RegionEquals(a.activeSize, b.activeSize) && RegionEquals(a.totalSize, b.totalSize) &&
                a.videoStandard == b.videoStandard && a.scanLineOrdering == b.scanLineOrdering;
        }

        private static bool RegionEquals(DISPLAYCONFIG_2DREGION a, DISPLAYCONFIG_2DREGION b)
        {
            return a.cx == b.cx && a.cy == b.cy;
        }

        private static bool PointEquals(DISPLAYCONFIG_POINTL a, DISPLAYCONFIG_POINTL b)
        {
            return a.x == b.x && a.y == b.y;
        }

        private static bool RectLongEquals(DISPLAYCONFIG_RECTL a, DISPLAYCONFIG_RECTL b)
        {
            return a.left == b.left && a.top == b.top && a.right == b.right && a.bottom == b.bottom;
        }

        private static DISPLAYCONFIG_PATH_INFO[] CopyPaths(DISPLAYCONFIG_PATH_INFO[] input)
        {
            if (input == null) return new DISPLAYCONFIG_PATH_INFO[0];
            var copy = new DISPLAYCONFIG_PATH_INFO[input.Length];
            Array.Copy(input, copy, input.Length);
            return copy;
        }

        private static DISPLAYCONFIG_MODE_INFO[] CopyModes(DISPLAYCONFIG_MODE_INFO[] input)
        {
            if (input == null) return new DISPLAYCONFIG_MODE_INFO[0];
            var copy = new DISPLAYCONFIG_MODE_INFO[input.Length];
            Array.Copy(input, copy, input.Length);
            return copy;
        }

        private static List<EditableSnapshot> SnapshotEditable(List<EditableMonitor> mons)
        {
            var list = new List<EditableSnapshot>();
            foreach (EditableMonitor em in mons)
            {
                var snap = new EditableSnapshot();
                snap.Monitor = em;
                snap.Mode = em.Mode ?? MirrorSchemePlanner.ExtendMode;
                snap.MirrorSource = em.MirrorSource;
                snap.Primary = em.Primary; snap.Enabled = em.Enabled;
                snap.X = em.X; snap.Y = em.Y; snap.Freq = em.Freq; snap.OrientIndex = em.OrientIndex;
                snap.HasPosition = em.HasPosition; snap.Brightness = em.Brightness; snap.Dimming = em.Dimming;
                snap.BrightnessOn = em.BrightnessOn; snap.DimmingOn = em.DimmingOn;
                if (em.Info != null)
                {
                    snap.Width = em.Info.Width; snap.Height = em.Info.Height;
                    snap.PosX = em.Info.PosX; snap.PosY = em.Info.PosY;
                }
                list.Add(snap);
            }
            return list;
        }

        private static void RestoreEditableSnapshot(List<EditableSnapshot> snapshot)
        {
            if (snapshot == null) return;
            foreach (EditableSnapshot s in snapshot)
            {
                EditableMonitor em = s.Monitor;
                if (em == null) continue;
                em.Mode = s.Mode; em.MirrorSource = s.MirrorSource; em.Primary = s.Primary; em.Enabled = s.Enabled;
                em.X = s.X; em.Y = s.Y; em.Freq = s.Freq; em.OrientIndex = s.OrientIndex; em.HasPosition = s.HasPosition;
                em.Brightness = s.Brightness; em.Dimming = s.Dimming; em.BrightnessOn = s.BrightnessOn; em.DimmingOn = s.DimmingOn;
                if (em.Info != null)
                {
                    em.Info.Width = s.Width; em.Info.Height = s.Height; em.Info.PosX = s.PosX; em.Info.PosY = s.PosY;
                }
            }
        }

        private static string ModeMirrorInvalid(List<string> errors)
        {
            return "mode=mirror invalid; user choose; no silent conversion; no mirrorSource remap; " +
                string.Join("; ", errors.ToArray());
        }

        private static string DescribeError(int result)
        {
            string name = "Win32Error=" + result;
            if (result == (int)ERROR_SUCCESS) return name + " ERROR_SUCCESS";
            if (result == (int)ERROR_INVALID_PARAMETER) return name + " ERROR_INVALID_PARAMETER";
            if (result == (int)ERROR_NOT_SUPPORTED) return name + " ERROR_NOT_SUPPORTED";
            if (result == (int)ERROR_GEN_FAILURE) return name + " ERROR_GEN_FAILURE";
            if (result == (int)ERROR_ACCESS_DENIED) return name + " ERROR_ACCESS_DENIED";
            if (result == (int)ERROR_BAD_CONFIGURATION) return name + " ERROR_BAD_CONFIGURATION";
            if (result == (int)ERROR_INSUFFICIENT_BUFFER) return name + " ERROR_INSUFFICIENT_BUFFER";
            if (result == (int)ERROR_INVALID_NAME) return name + " ERROR_INVALID_NAME";
            if (result == (int)ERROR_FILE_NOT_FOUND) return name + " ERROR_FILE_NOT_FOUND";
            return name;
        }
    }
}
