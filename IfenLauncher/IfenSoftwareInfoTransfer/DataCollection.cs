using Newtonsoft.Json;
using System;

namespace IfenLauncher.SoftwareInfoTransfer
{
    [Serializable]
    internal class ManagementQuery
    {
        public string query;
        public string key;
    }

    [Serializable]
    internal class DataCollection
    {
        public string[] reg_paths;
        public string[] field_names;
        public string[] exe_paths;
        public ManagementQuery[] management_queries;

        public DataCollection()
        {
            reg_paths = new string[] { };
            field_names = new string[] { };
            exe_paths = new string[] { };
            management_queries = new ManagementQuery[] { };
        }

        public DataCollection(string[] reg_paths, string[] field_names, string[] exe_paths, ManagementQuery[] management_queries)
        {
            this.reg_paths = reg_paths;
            this.field_names = field_names;
            this.exe_paths = exe_paths;
            this.management_queries = management_queries;
        }

        override
        public string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }
    }
}
