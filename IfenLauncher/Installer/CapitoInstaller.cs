using System;
using System.Diagnostics;
using System.IO;

namespace IfenLauncher.Installer
{
    class CapitoInstaller
    {
        string capitoSetup = "CAPiTO Setup 2.10.21.40.exe";
        string capitoSetupFullPath;
        string capitoInstalledExeFullPath;

        public CapitoInstaller(string capitoSetup) : this()
        {
            this.capitoSetup = capitoSetup;
            capitoSetupFullPath = Path.Combine(AppContext.BaseDirectory, "Assets", this.capitoSetup);
        }

        public CapitoInstaller()
        {
            capitoSetupFullPath = Path.Combine(AppContext.BaseDirectory, "Assets", capitoSetup);

            capitoInstalledExeFullPath = Environment.Is64BitOperatingSystem
                ? @"C:\Program Files (x86)\CAPiTO\CAPITO.exe"
                : @"C:\Program Files\CAPiTO\CAPITO.exe";
        }

        private bool IsInstalled() =>
            !string.IsNullOrEmpty(capitoInstalledExeFullPath) && File.Exists(capitoInstalledExeFullPath);

        private void RunInstaller()
        {
            if (!File.Exists(capitoSetupFullPath))
            {
                Debug.WriteLine($"CAPiTO setup not found at {capitoSetupFullPath}");
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = capitoSetupFullPath,
                UseShellExecute = true
            });
        }

        private void RunProgram()
        {
            if (!File.Exists(capitoInstalledExeFullPath))
            {
                Debug.WriteLine($"CAPiTO not installed at {capitoInstalledExeFullPath}");
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = capitoInstalledExeFullPath,
                UseShellExecute = true
            });
        }

        public void RunInstallerOrProgram()
        {
            if (!IsInstalled()) RunInstaller();
            else RunProgram();
        }
    }
}