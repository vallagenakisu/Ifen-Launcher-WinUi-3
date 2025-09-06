using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace IfenLauncher.SoftwareInfoTransfer
{

    internal class SoftwareInfo
    {
        internal SoftwareInfo(string path, bool isExe)
        {
            try
            {
                this.isExe = isExe;
                this.path = path;
                dict = new Dictionary<string, object>();
                string[] arr = path.Split('\\');
                if (isExe)
                {
                    FileVersionInfo f = FileVersionInfo.GetVersionInfo(path);
                    dict.Add("Version", GetFileVersion(f));
                    dict.Add("Language", f.Language);
                    return;
                }

                if (arr.Length > 1)
                {
                    hkey = arr[1];
                    folderName = arr[arr.Length - 1];
                    if (arr.Length > 2)
                    {
                        relativePath = string.Join("\\", arr.Skip(2).ToArray());
                    }
                }
                else
                {
                    hkey = null;
                    folderName = null;
                }
            }
            catch { }
        }

        private string GetFileVersion(FileVersionInfo f)
        {
            try
            {
                return string.Format("{0}.{1}.{2}.{3}", f.FileMajorPart, f.FileMinorPart, f.FileBuildPart, f.FilePrivatePart);
            }
            catch { return null; }
        }

        public bool isExe;
        public string hkey;
        public string path;
        public string relativePath;
        public string folderName;
        public Dictionary<string, object> dict;

        override
        public string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }
    }
}
