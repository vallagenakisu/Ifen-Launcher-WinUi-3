using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IfenLauncher.Utils
{
    class FileFolderUtils
    {
        public static string GetFileVersion(string fullPath)
        {
            if (!File.Exists(fullPath)) return "";
            // Get the file version for the notepad.
            FileVersionInfo f = FileVersionInfo.GetVersionInfo(fullPath);

            return string.Format("{0}.{1}.{2}.{3}", f.FileMajorPart, f.FileMinorPart, f.FileBuildPart, f.FilePrivatePart);
        }

        public static void DeleteDirectory(string target_dir)
        {
            string[] files = Directory.GetFiles(target_dir);
            string[] dirs = Directory.GetDirectories(target_dir);

            foreach (string file in files)
            {
                File.SetAttributes(file, FileAttributes.Normal);
                File.Delete(file);
            }

            foreach (string dir in dirs)
            {
                DeleteDirectory(dir);
            }

            Directory.Delete(target_dir, false);
        }

        public static void DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
