using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;

namespace IfenLauncher.SoftwareInfoTransfer
{

    internal class IfenSoftwareProcess
    {
        /**
         * ["IFEN", "Zukor"]
         * ["Email", "Name", "Status", "ConditionIndex", "InputIndex", "ThresholdValue", "trialRemains", "total_run", "license" ]
         */
        private DataCollection dataCollection;
        public IfenSoftwareProcess(DataCollection dataCollection)
        {
            this.dataCollection = dataCollection;
        }

        private RegistryKey GetRegistryKey(string hkey)
        {
            RegistryKey registryKey = null;
            switch (hkey)
            {
                case "HKEY_CURRENT_USER":
                    registryKey = Registry.CurrentUser;
                    break;
                case "HKEY_LOCAL_MACHINE":
                    registryKey = Registry.LocalMachine;
                    break;
                case "HKEY_USERS":
                    registryKey = Registry.Users;
                    break;
                case "HKEY_CLASSES_ROOT":
                    registryKey = Registry.ClassesRoot;
                    break;
                case "HKEY_CURRENT_CONFIG":
                    registryKey = Registry.CurrentConfig;
                    break;
                default:
                    break;
            }
            return registryKey;
        }

        private SoftwareInfo ParseSoftwareInfo(string regPath)
        {
            try
            {
                SoftwareInfo softwareInfo = new SoftwareInfo(regPath, false);
                RegistryKey registryKey = GetRegistryKey(softwareInfo.hkey);
                string[] valueNames = registryKey.OpenSubKey(softwareInfo.relativePath)?.GetValueNames();
                if (valueNames == null) return softwareInfo;
                foreach (string k in valueNames)
                {
                    if (dataCollection.field_names.Any(a => a.Contains("*") ? k.ToLower().Contains(a.Split('*')[1].ToLower()) : k.Equals(a)))
                    {
                        softwareInfo.dict.Add(k, registryKey.OpenSubKey(softwareInfo.relativePath).GetValue(k));
                    }
                }
                return softwareInfo;
            }
            catch { return null; }
        }

        private string[] GetAllChildPaths(string path)
        {
            try
            {
                string[] arr = path.Split('\\');
                string parentName;
                string parentPath;
                string dirPattern;
                parentName = Regex.Split(path, arr[arr.Length - 2])[0];
                parentName = Regex.Split(parentName, arr[1])[1].Replace("\\", "");
                parentPath = Regex.Split(path, parentName)[0] + parentName;
                dirPattern = arr[arr.Length - 2];

                RegistryKey registryKey = GetRegistryKey(new SoftwareInfo(path, false).hkey);
                string[] childPaths = registryKey.OpenSubKey(parentName).GetSubKeyNames();
                List<string> selectedChildPaths = new List<string>();
                foreach (string cp in childPaths)
                {
                    if (cp.Contains(dirPattern))
                    {
                        string[] list = registryKey.OpenSubKey(parentName + "\\" + cp).GetSubKeyNames();
                        string folder = parentPath + "\\" + cp;
                        selectedChildPaths.Add(folder);
                        foreach (string l in list)
                        {
                            selectedChildPaths.Add(folder + "\\" + l);
                        }
                    }
                }
                return selectedChildPaths.ToArray();
            }
            catch { return null; }
        }

        public Dictionary<string, object> GetAllManagementQueryInfo()
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            try
            {
                foreach (ManagementQuery mq in dataCollection.management_queries)
                {
                    Dictionary<string, object> queryInfo = new Dictionary<string, object>();
                    SelectQuery selectQuery = new SelectQuery(mq.query);
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(selectQuery))
                    {
                        foreach (ManagementObject process in searcher.Get())
                        {
                            foreach (PropertyData prop in process.Properties)
                            {
                                queryInfo.Add(prop.Name, prop.Value);
                            }
                        }
                    }
                    result.Add(mq.key, queryInfo);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return result;
        }

        public List<SoftwareInfo> GetAllSoftwareInfo()
        {
            try
            {
                HashSet<string> finalRegPaths = new HashSet<string>();

                foreach (string path in dataCollection.reg_paths)
                {

                    if (path.Contains("*"))
                    {
                        string[] arr = GetAllChildPaths(path);
                        if (arr != null)
                        {
                            finalRegPaths.UnionWith(arr);
                        }
                    }
                    else
                    {
                        finalRegPaths.Add(path);
                    }

                }

                List<SoftwareInfo> softwareInfos = new List<SoftwareInfo>();
                foreach (string regPath in finalRegPaths)
                {
                    SoftwareInfo sInfo = ParseSoftwareInfo(regPath);
                    if (sInfo != null && sInfo.dict.Count > 0)
                    {
                        softwareInfos.Add(sInfo);
                    }
                }

                foreach (string path in dataCollection.exe_paths)
                {
                    SoftwareInfo sInfo = new SoftwareInfo(path, true);
                    if (sInfo != null && sInfo.dict.Count > 0)
                    {
                        softwareInfos.Add(sInfo);
                    }
                }

                return softwareInfos;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return null;
            }
        }
    }
}
