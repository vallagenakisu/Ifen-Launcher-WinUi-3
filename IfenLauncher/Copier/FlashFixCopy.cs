using System;
using System.IO;

namespace IfenLauncher.Copier
{
    class FlashFixCopy
    {
        string source_dir, destination_dir;
        string file_name = @"\FlashFixIFEN.ocx";

        public FlashFixCopy(string source_dir, string destination_dir)
        {
            this.source_dir = source_dir;
            this.destination_dir = destination_dir;
        }

        public FlashFixCopy()
        {
            source_dir = Path.Combine(AppContext.BaseDirectory, "Assets");
            destination_dir = @"C:";
        }

        public void Copy()
        {
            Directory.CreateDirectory(destination_dir);
            File.Copy(source_dir + file_name, destination_dir + file_name, overwrite: true);
        }

        public bool IsExists() => File.Exists(destination_dir + file_name);

        public string GetDestinationPath() => destination_dir + file_name;
    }
}