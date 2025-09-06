using System;
using System.Collections.Generic;
using System.IO;

namespace IfenLauncher.Copier
{
    class AppPlayerCopy
    {
        string source_dir, dest_dir;
        string feedback_ifen_zip = @"\Feedback IFEN.zip";
        string app_machine_exe = @"\AppMachine.exe";
        List<string> Html5Games = new List<string>
        {
            "HTML5 BrainBoxes.zip", "HTML5 BrainCell.zip", "HTML5 BrainFish.zip", "HTML5 BrainCats.zip"
        };
        List<string> RemovableItems = new List<string>
        {
            "HTML5 Checkerboard.zip"
        };

        public AppPlayerCopy()
        {
            source_dir = Path.Combine(AppContext.BaseDirectory, "Assets", "AppPlayer");
            dest_dir = @"C:\Program Files (x86)\BrainMaster\Avatar\AppPlayer";
        }

        public void CopyFeedbackIfen()
        {
            File.Copy(source_dir + feedback_ifen_zip, dest_dir + feedback_ifen_zip, true);
        }

        public void CopyAppMachine()
        {
            Directory.CreateDirectory(dest_dir);
            File.Copy(source_dir + app_machine_exe, dest_dir + app_machine_exe);
        }

        public bool ShouldCopyFeedbackIfen()
        {
            FileInfo infoDest = new FileInfo(dest_dir + feedback_ifen_zip);
            FileInfo infoSrc = new FileInfo(source_dir + feedback_ifen_zip);
            if (infoDest.Exists && infoSrc.Exists)
            {
                return infoSrc.LastWriteTime > infoDest.LastWriteTime;
            }
            return true;
        }

        public bool IsAppMachineExists()
        {
            return File.Exists(dest_dir + app_machine_exe);
        }

        public void CopyAppMachineHtml5Games()
        {
            foreach (string file_name in Html5Games)
            {
                string fullDestinationPath = Path.Combine(dest_dir, file_name);
                string fullSourcePath = Path.Combine(source_dir, file_name);
                if (!File.Exists(fullDestinationPath))
                {
                    File.Copy(fullSourcePath, fullDestinationPath);
                }
            }

            foreach (string file_name in RemovableItems)
            {
                string fullDestinationPath = Path.Combine(dest_dir, file_name);
                if (File.Exists(fullDestinationPath))
                {
                    File.Delete(fullDestinationPath);
                }
            }
        }
    }
}