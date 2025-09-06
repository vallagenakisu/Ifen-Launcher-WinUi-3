using IfenLauncher.Utils;
using System;
using System.Collections.Generic;
using System.IO;

namespace IfenLauncher.Copier
{
    class ProtocolsFolderCopy
    {
        private readonly List<string> DeletableDirectories = new List<string>
        {
            "IFEN Pro-Z Discovery Atlantis",
            "IFEN Atlantis", "IFEN Discovery", "ISF Protocols", "IFEN Atlantis Pro Z", "IFEN Discovery Pro Z",
            "IFEN Atlantis Pro Z 1.2", "IFEN Discovery Pro Z 1.2", "IFEN Pro-Z v1-2 Freedom 24D",
            "IFEN Atlantis Pro Z 1.3", "IFEN Discovery Pro Z 1.3", "IFEN Pro-Z v1.3 Freedom 24D",
            "IFEN Pro-Z v1_4", "Swingle Atlantis", "Swingle Discovery", "Swingle Atlantis 2022", "Swingle Discovery 2022",
            "Swingle Clinical Q Atlantis 22", "Swingle Clinical Q Discovery 22"
        };

        private readonly List<string> DeletableFiles = new List<string>
        {
            "IFEN SCP [0.99].bdb2", "IFEN SCP SIM [0.99].bdb2"
        };

        private readonly string source_dir;
        private readonly string destination_dir;

        public ProtocolsFolderCopy(string source_dir, string destination_dir)
        {
            this.source_dir = source_dir;
            this.destination_dir = destination_dir;
        }

        public ProtocolsFolderCopy()
        {
            source_dir = Path.Combine(AppContext.BaseDirectory, "Assets", "Protocols");
            destination_dir = @"C:\ProgramData\BrainMaster\Settings";
        }

        private void DeleteDeletableDirectories()
        {
            foreach (string dir in DeletableDirectories)
            {
                string fullDirPath = Path.Combine(destination_dir, dir);
                if (Directory.Exists(fullDirPath))
                {
                    FileFolderUtils.DeleteDirectory(fullDirPath);
                    Console.WriteLine($"Deleted directory: {fullDirPath}");
                }
            }
        }

        private void DeleteDeletableFiles()
        {
            foreach (string file in DeletableFiles)
            {
                string fullFilePath = Path.Combine(destination_dir, file);
                if (File.Exists(fullFilePath))
                {
                    FileFolderUtils.DeleteFile(fullFilePath);
                    Console.WriteLine($"Deleted file: {fullFilePath}");
                }
            }
        }

        public void DoCopy()
        {
            if (!Directory.Exists(source_dir))
            {
                Console.WriteLine($"Source directory does not exist: {source_dir}");
                return;
            }

            // Create subdirectory structure in destination
            foreach (string dir in Directory.GetDirectories(source_dir, "*", SearchOption.AllDirectories))
            {
                string relativePath = dir.Substring(source_dir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                string destPath = Path.Combine(destination_dir, relativePath);
                Directory.CreateDirectory(destPath);
            }

            // Copy files
            foreach (string file_name in Directory.GetFiles(source_dir, "*", SearchOption.AllDirectories))
            {
                string relativePath = file_name.Substring(source_dir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                string des_file_path = Path.Combine(destination_dir, relativePath);

                if (!File.Exists(des_file_path))
                {
                    File.Copy(file_name, des_file_path);
                    Console.WriteLine($"Copied: {des_file_path}");
                }
                else
                {
                    Console.WriteLine($"Already Exists: {des_file_path}");
                }
            }

            try
            {
                DeleteDeletableDirectories();
                DeleteDeletableFiles();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting old protocols: {ex.Message}");
            }
        }
    }
}