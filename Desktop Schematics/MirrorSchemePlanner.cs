using System;
using System.Collections.Generic;
using System.Linq;

namespace MonitorPresets
{
    // Этап 126 full mirror: чистая проверка схемы зеркалирования.
    // C#5, .NET Framework 4.8. Никаких native-вызовов и тихих подмен.
    public enum MonitorMode
    {
        Extend,
        Mirror
    }

    public class MirrorNode
    {
        public string Key = "";
        public string Mode = MirrorSchemePlanner.ExtendMode;   // extend / mirror; invalid is rejected, never coerced
        public bool Enabled = true;
        public bool Connected = true;
        public bool Removed = false;
        public bool TargetAvailable = true;
        public string MirrorSource;   // stable MonitorService.MonitorKey key on output B; null for extend
        public bool Primary = false;
    }

    public static class MirrorSchemePlanner
    {
        public const string ExtendMode = "extend";
        public const string MirrorMode = "mirror";
        public const string OffMode = "off";
        public const string FullMirrorNativeTopologyUnavailable = "full mirror native topology unavailable";
        public const string MirrorNotAppliedRollbackFailedPartial = "mode=mirror not applied; rollback failed/partial";

        static readonly StringComparer KeyComparer = StringComparer.OrdinalIgnoreCase;

        public static string NormalizeMode(string mode)
        {
            if (mode == null) return ExtendMode;
            string m = mode.Trim();
            if (m.Length == 0) return ExtendMode;
            if (m.Equals(ExtendMode, StringComparison.OrdinalIgnoreCase)) return ExtendMode;
            if (m.Equals(MirrorMode, StringComparison.OrdinalIgnoreCase)) return MirrorMode;
            if (m.Equals(OffMode, StringComparison.OrdinalIgnoreCase)) return OffMode;
            // Unknown values are preserved for validation; never silently mapped to extend.
            return m.ToLowerInvariant();
        }

        public static MonitorMode ModeOf(string mode)
        {
            string normalized = NormalizeMode(mode);
            if (normalized == MirrorMode) return MonitorMode.Mirror;
            if (normalized == ExtendMode || normalized == OffMode) return MonitorMode.Extend;
            throw new ArgumentException("mode invalid: " + mode, "mode");
        }

        public static string KeyOf(string monitorId, string shortId, string name)
        {
            return MonitorService.MonitorKey(monitorId ?? "", shortId ?? "", name ?? "") ?? "";
        }

        public static string KeyOf(MonitorInfo info)
        {
            if (info == null) return "";
            return KeyOf(info.MonitorId, info.ShortId, info.Name);
        }

        public static string KeyOf(EditableMonitor em)
        {
            return em == null ? "" : KeyOf(em.Info);
        }

        public static bool KeyEquals(string a, string b)
        {
            return KeyComparer.Equals(a ?? "", b ?? "");
        }

        public static MirrorNode Find(IEnumerable<MirrorNode> input, string key)
        {
            if (input == null || string.IsNullOrEmpty(key)) return null;
            foreach (MirrorNode node in input)
            {
                if (node == null) continue;
                if (KeyEquals(node.Key, key)) return node;
            }
            return null;
        }

        public static MirrorNode FindSource(IEnumerable<MirrorNode> input, string sourceKey)
        {
            return Find(input, sourceKey);
        }

        public static MirrorNode FindOutput(IEnumerable<MirrorNode> input, string outputKey)
        {
            return Find(input, outputKey);
        }

        public static MirrorNode FindMirrorSource(IEnumerable<MirrorNode> input, string outputKey)
        {
            MirrorNode output = FindOutput(input, outputKey);
            if (output == null) return null;
            return FindSource(input, output.MirrorSource);
        }

        public static bool IsMirror(string mode)
        {
            return NormalizeMode(mode) == MirrorMode;
        }

        public static bool IsExtend(string mode)
        {
            return NormalizeMode(mode) == ExtendMode;
        }

        public static bool IsValidSchemeMode(string mode)
        {
            string n = NormalizeMode(mode);
            return n == ExtendMode || n == MirrorMode || n == OffMode;
        }

        public static List<string> Validate(IEnumerable<MirrorNode> input)
        {
            var errors = new List<string>();
            var list = new List<MirrorNode>();
            if (input != null)
            {
                foreach (MirrorNode node in input)
                {
                    if (node != null) list.Add(node);
                }
            }

            var keys = new HashSet<string>(KeyComparer);
            foreach (MirrorNode node in list)
            {
                string key = (node.Key ?? "").Trim();
                if (key.Length == 0)
                    Add(errors, "mode=mirror + duplicates", "key nonempty required");
                else if (!keys.Add(key))
                {
                    Add(errors, "mode=mirror + duplicates", "duplicate output key " + key);
                    Add(errors, "mode=mirror + conflicts", key + ": scalar conflict / duplicate output key");
                }

                string nodeMode = NormalizeMode(node.Mode);
                if (nodeMode != ExtendMode && nodeMode != MirrorMode && nodeMode != OffMode)
                    Add(errors, "mode invalid", key + ": mode invalid " + node.Mode);
                if (nodeMode == MirrorMode && !node.Enabled)
                {
                    // Disabled output retains invalid/unknown last-known mirrorSource; no source validation,
                    // but Primary must remain false.
                    if (node.Primary)
                        Add(errors, "mode=mirror + Primary conflict reject", key + ": disabled output Primary=false");
                }
                if (!node.Enabled && node.Primary)
                    Add(errors, "mode=mirror + Primary conflict reject", key + ": disabled output Primary=false");
            }

            var enabledExtend = list.Where(m =>
                m.Enabled && !m.Removed && m.Connected && NormalizeMode(m.Mode) == ExtendMode).ToList();
            if (list.Count == 0)
                Add(errors, "mode=extend", "no outputs");
            else if (enabledExtend.Count == 0)
                Add(errors, "mode=extend", "at least one enabled connected mode=extend required");

            int primaryCount = list.Count(m => m.Primary);
            if (primaryCount != 1)
                Add(errors, "mode=mirror + Primary conflict reject", "Primary exactly one required; got " + primaryCount);
            foreach (MirrorNode node in list.Where(m => m.Primary))
            {
                string key = (node.Key ?? "").Trim();
                if (!node.Enabled || node.Removed || !node.Connected)
                    Add(errors, "mode=mirror + Primary conflict reject", key + ": Primary only on enabled connected output; disabled Primary=false");
                if (NormalizeMode(node.Mode) != ExtendMode)
                    Add(errors, "mode=mirror + Primary conflict reject", key + ": Primary only on mode=extend, not mode=mirror");
            }

            var activeMirrors = list.Where(m =>
                m.Enabled && !m.Removed && NormalizeMode(m.Mode) == MirrorMode).ToList();
            foreach (MirrorNode node in activeMirrors)
            {
                string outputKey = (node.Key ?? "").Trim();
                string outputName = outputKey.Length == 0 ? "(empty key)" : outputKey;
                if (!node.Connected) Add(errors, "mode=mirror output disconnected", outputName + ": output B connected required when applying");
                if (!node.TargetAvailable) Add(errors, "mode=mirror target unavailable", outputName + ": output B targetAvailable required when applying");
                string sourceKey = (node.MirrorSource ?? "").Trim();
                if (sourceKey.Length == 0)
                {
                    Add(errors, "mode=mirror + mirrorSource absent invalid", outputName + ": mirrorSource required");
                    Add(errors, "mode=mirror + mirrorSource required", outputName + ": mirrorSource required iff enabled mode=mirror");
                    continue;   // no invented source; no silent conversion
                }

                if (KeyEquals(sourceKey, outputKey))
                {
                    Add(errors, "mode=mirror + source=target", outputName + ": mirrorSource source=target self");
                    Add(errors, "mode=mirror + self", outputName + ": mirrorSource self reject");
                }

                MirrorNode source = Find(list, sourceKey);
                if (source == null)
                {
                    Add(errors, "mode=mirror + mirrorSource removed", outputName + ": mirrorSource unknown/removed " + sourceKey);
                    Add(errors, "mode=mirror + mirrorSource absent invalid", outputName + ": mirrorSource invalid unknown source " + sourceKey);
                    Add(errors, "mode=mirror + mirrorSource", outputName + ": mirrorSource unknown " + sourceKey);
                    continue;
                }
                if (KeyEquals(source.Key, outputKey))
                    Add(errors, "mode=mirror + source=target", outputName + ": source self");
                if (source.Removed)
                    Add(errors, "mode=mirror + mirrorSource removed", outputName + ": mirrorSource removed " + sourceKey);
                if (!source.Enabled)
                    Add(errors, "mode=mirror + mirrorSource disabled", outputName + ": mirrorSource disabled " + sourceKey);
                if (!source.Connected)
                    Add(errors, "mode=mirror + mirrorSource disconnected", outputName + ": mirrorSource disconnected " + sourceKey);
                if (NormalizeMode(source.Mode) == MirrorMode)
                    Add(errors, "mode=mirror + source mode=mirror", outputName + ": mirrorSource mode=mirror " + sourceKey);
                else if (NormalizeMode(source.Mode) != ExtendMode)
                    Add(errors, "mode=mirror + invalid source mode", outputName + ": source mode invalid");
                if (NormalizeMode(source.Mode) != ExtendMode || !source.Enabled || !source.Connected || source.Removed)
                    Add(errors, "mode=mirror + mirrorSource invalid", outputName + ": source output A must be mode=extend enabled connected not removed");
            }

            DetectCycleAndChain(list, errors);
            return errors;
        }

        public static List<string> ValidateScheme(
            IEnumerable<EditableMonitor> mons,
            Func<MonitorInfo, bool> connected = null)
        {
            var errors = new List<string>();
            var nodes = new List<MirrorNode>();
            if (mons != null)
            {
                foreach (EditableMonitor em in mons)
                {
                    if (em == null) continue;
                    MonitorInfo info = em.Info;
                    bool connectedNow = info != null && !info.Disconnected;
                    if (connected != null && info != null) connectedNow = connected(info);
                    string key = KeyOf(info);
                    string mode = NormalizeMode(em.Mode);
                    string nodeMode = mode == MirrorMode ? MirrorMode :
                        (mode == ExtendMode || mode == OffMode ? ExtendMode : mode);   // invalid not silently converted
                    bool nodeEnabled = em.Enabled;
                    if (!IsValidSchemeMode(em.Mode))
                        errors.Add("mode invalid: " + key + " mode=" + em.Mode);
                    if (mode == OffMode) nodeEnabled = false;   // mode=off shorthand disabled
                    nodes.Add(new MirrorNode
                    {
                        Key = key,
                        Mode = nodeMode,
                        Enabled = nodeEnabled,
                        Connected = connectedNow,
                        Removed = info == null || info.Disconnected,
                        TargetAvailable = connectedNow,
                        MirrorSource = em.MirrorSource,
                        Primary = em.Primary && nodeEnabled
                    });
                }
            }
            errors.AddRange(Validate(nodes));
            return errors;
        }

        private static void Add(List<string> errors, string scenario, string message)
        {
            errors.Add(scenario + ": " + message);
        }

        private static bool IsActiveMirror(MirrorNode node)
        {
            return node != null && node.Enabled && !node.Removed && NormalizeMode(node.Mode) == MirrorMode;
        }

        private static void DetectCycleAndChain(List<MirrorNode> list, List<string> errors)
        {
            var map = new Dictionary<string, MirrorNode>(KeyComparer);
            foreach (MirrorNode node in list)
            {
                if (node == null) continue;
                string key = (node.Key ?? "").Trim();
                if (key.Length == 0 || map.ContainsKey(key)) continue;
                map[key] = node;
            }

            var reportedCycles = new HashSet<string>(KeyComparer);
            var reportedChains = new HashSet<string>(KeyComparer);
            foreach (MirrorNode start in list.Where(IsActiveMirror))
            {
                string startKey = (start.Key ?? "").Trim();
                if (startKey.Length == 0) continue;
                var path = new List<string>();
                var done = new HashSet<string>(KeyComparer);
                CheckChain(startKey, map, path, done, errors, reportedCycles, reportedChains);
            }
        }

        private static void CheckChain(
            string key,
            Dictionary<string, MirrorNode> map,
            List<string> path,
            HashSet<string> done,
            List<string> errors,
            HashSet<string> reportedCycles,
            HashSet<string> reportedChains)
        {
            MirrorNode cur;
            if (!map.TryGetValue(key, out cur) || cur == null || !IsActiveMirror(cur)) return;
            string curKey = (cur.Key ?? "").Trim();
            if (curKey.Length == 0) return;
            if (done.Contains(curKey)) return;

            string startKey = path.Count == 0 ? curKey : path[0];
            int existing = -1;
            for (int i = 0; i < path.Count; i++)
                if (KeyEquals(path[i], curKey)) { existing = i; break; }
            if (existing >= 0)
            {
                if (reportedCycles.Add(startKey))
                    Add(errors, "mode=mirror + cycles", startKey + ": DFS cycle rejected");
                return;
            }

            path.Add(curKey);
            string sourceKey = (cur.MirrorSource ?? "").Trim();
            if (sourceKey.Length > 0)
            {
                MirrorNode source;
                if (map.TryGetValue(sourceKey, out source) && IsActiveMirror(source))
                {
                    string sourceName = source.Key ?? sourceKey;
                    bool cycle = false;
                    foreach (string p in path)
                        if (KeyEquals(p, sourceName)) { cycle = true; break; }
                    if (cycle)
                    {
                        if (reportedCycles.Add(startKey))
                            Add(errors, "mode=mirror + cycles", startKey + ": DFS cycle rejected");
                    }
                    else if (reportedChains.Add(startKey))
                        Add(errors, "mode=mirror + chains", startKey + ": mirrorSource mode=mirror chain rejected");
                    CheckChain(sourceName, map, path, done, errors, reportedCycles, reportedChains);
                }
            }
            path.RemoveAt(path.Count - 1);
            done.Add(curKey);
        }
    }
}
