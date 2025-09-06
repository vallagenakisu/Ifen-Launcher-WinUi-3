using System;
using System.Diagnostics;
using System.IO;

namespace IfenLauncher.Installer
{
    class SensoxInstaller
    {
        string sensoxSetup = @"SensoX\setup.exe";
        string sensoxSetupFullPath;
        public string sensoxInstalledExeFullPath { get; }

        public SensoxInstaller(string sensoxSetup) : this()
        {
            this.sensoxSetup = sensoxSetup;
            sensoxSetupFullPath = Path.Combine(AppContext.BaseDirectory, "Assets", this.sensoxSetup);
        }

        public SensoxInstaller()
        {
            sensoxSetupFullPath = Path.Combine(AppContext.BaseDirectory, "Assets", sensoxSetup);

            sensoxInstalledExeFullPath = Environment.Is64BitOperatingSystem
                ? @"C:\Program Files (x86)\Sensox\SensoX.exe"
                : @"C:\Program Files\Sensox\SensoX.exe";
        }

        private bool IsInstalled() =>
            !string.IsNullOrEmpty(sensoxInstalledExeFullPath) && File.Exists(sensoxInstalledExeFullPath);

        private void RunInstaller()
        {
            if (!File.Exists(sensoxSetupFullPath))
            {
                Debug.WriteLine($"SensoX setup not found at {sensoxSetupFullPath}");
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = sensoxSetupFullPath,
                UseShellExecute = true
            });
        }

        private void RunProgram()
        {
            if (!File.Exists(sensoxInstalledExeFullPath))
            {
                Debug.WriteLine($"SensoX not installed at {sensoxInstalledExeFullPath}");
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = sensoxInstalledExeFullPath,
                UseShellExecute = true
            });
        }

        public void RunInstallerOrProgram()
        {
            if (!IsInstalled())
            {
                RunInstaller();
            }
            else
            {
                RunProgram();
            }
        }
    }
}