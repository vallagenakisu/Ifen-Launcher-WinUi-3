using System;
using System.Diagnostics;
using System.IO;

namespace IfenLauncher.FlashFileHandler
{
    class MakeRoomCopy : BaseFlashFileCopier
    {
        public override string GetFileName() => "IFEN Make Room v2.0.swf";

        public override string GetMyIfenGameDir() => @"C:\IFEN Games\Etc\MakeRoom";

        public void HandleMakeRoomFile()
        {
            try
            {
                // Ensure target folder exists
                Directory.CreateDirectory(GetMyIfenGameDir());

                // Clean any existing Make Room copies
                var di = new DirectoryInfo(GetMyIfenGameDir());
                foreach (var file in di.Exists ? di.GetFiles() : Array.Empty<FileInfo>())
                {
                    if (file.Name.Contains("IFEN Make Room", StringComparison.OrdinalIgnoreCase))
                        file.Delete();
                }

                // Copy SWF and logo from packaged Assets
                var baseDir = AppContext.BaseDirectory;
                var srcSwf = Path.Combine(baseDir, "Assets", GetFileName());
                var dstSwf = Path.Combine(GetMyIfenGameDir(), GetFileName());
                var srcLogo = Path.Combine(baseDir, "Assets", "make_room_logo.png");
                var dstLogo = Path.Combine(GetMyIfenGameDir(), "make_room_logo.png");

                if (!File.Exists(srcSwf))
                {
                    Debug.WriteLine($"MakeRoom SWF not found at {srcSwf}. Ensure it is included as Content in the project.");
                }
                else
                {
                    File.Copy(srcSwf, dstSwf, overwrite: true);
                }

                if (File.Exists(srcLogo))
                {
                    File.Copy(srcLogo, dstLogo, overwrite: true);
                }

                Debug.WriteLine("Make Room assets copied to IFEN Games folder.");
            }
            catch (Exception e)
            {
                Debug.WriteLine("Error: HandleMakeRoomFile(): " + e.Message);
            }
        }
    }
}