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

        [ScriptIgnore]
        public string DisplayName { get { return NameMarks.SchemeName(name); } }

        public Scheme()
        {
            name = "";
            created = "";
            order = -1;
            monitors = new List<MonitorRef>();
        }
    }
}
