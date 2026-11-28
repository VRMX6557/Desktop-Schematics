using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace MonitorPresets
{
    // Схема мониторов: независимый тип, хранится в schemes\*.scheme.json + .cfg.
    public class Scheme
    {
        public string name;
        public string created;
        public int order;
        public List<MonitorRef> monitors;
        // null означает совместимость со старыми схемами: применять оба значения.
        public bool? applyBrightness;
        public bool? applyDimming;

        [ScriptIgnore]
        public bool ApplyBrightness { get { return !applyBrightness.HasValue || applyBrightness.Value; } }

        [ScriptIgnore]
        public bool ApplyDimming { get { return !applyDimming.HasValue || applyDimming.Value; } }

        [ScriptIgnore]
        public MarkedName DisplayName { get { return NameMarks.SchemeName(name); } }

        public Scheme()
        {
            name = "";
            created = "";
            order = -1;
            monitors = new List<MonitorRef>();
        }
    }
}
