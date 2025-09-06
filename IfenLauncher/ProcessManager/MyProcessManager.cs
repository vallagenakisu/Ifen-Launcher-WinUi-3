using IfenLauncher.Copier;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace IfenLauncher.ProcessManager
{
    class MyProcessManager
    {
        public enum GameDirName
        {
            MakeRoom
        }

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        string programFilesPath;

        ProcessStartInfo neuroGuideProcessStartInfo;

        string bmFlProcessName = "FlashPlayer";
        string bmAmProcessName = "AppMachine";

        private string[] possibleBrainAvatarProcessNames = new string[] { "Master40", "Brain Avatar Release", "Brain Avatar Beta" };
        public bool IsMultipleBAInstalled
        {
            get
            {
                return ProcessBAProcessNames() > 1;
            }
        }
        string defaultBAProcessName = null;
        string neuroGuideProcessName = "ng";
        string flashPlayerExePath;

        Process appMachineProcess;
        Process neuroGuideProcess;

        AppPlayerCopy appPlayerCopy;

        string tv_x64Path = @"C:\Program Files\TeamViewer\TeamViewer.exe";
        string tv_x86Path = @"C:\Program Files (x86)\TeamViewer\TeamViewer.exe";


        public MyProcessManager()
        {
            InitProgramFilesLocation();
            ProcessBAProcessNames();

            appPlayerCopy = new AppPlayerCopy();

            flashPlayerExePath = programFilesPath + @"\BrainMaster\Avatar\Flash Player\" + bmFlProcessName + ".exe";
            string appMachineExePathOld = programFilesPath + @"\BrainMaster\Avatar\AppPlayer\" + bmAmProcessName + ".exe";
            string appMachineExePathNew = programFilesPath + @"\BrainMaster\Avatar\Bin\" + bmAmProcessName + ".exe";

            appMachineProcess = new Process();
            //appMachineProcess.StartInfo.WorkingDirectory = @"C:\Users\User\Desktop\ifen\BMr HTML5 Games\HTML5 BrainBoxes";
            appMachineProcess.StartInfo.FileName = File.Exists(appMachineExePathNew) ? appMachineExePathNew : appMachineExePathOld;
            //appMachineProcess.StartInfo.WindowStyle = ProcessWindowStyle.Minimized;

            neuroGuideProcessStartInfo = new ProcessStartInfo();
            neuroGuideProcessStartInfo.WorkingDirectory = programFilesPath + @"\NeuroGuide";
            neuroGuideProcessStartInfo.FileName = programFilesPath + @"\NeuroGuide\" + neuroGuideProcessName + ".exe";
        }

        private void InitProgramFilesLocation()
        {
            if (Environment.Is64BitOperatingSystem)
            {
                programFilesPath = @"C:\Program Files (x86)";
            }
            else
            {
                programFilesPath = @"C:\Program Files";
            }
        }

        private int ProcessBAProcessNames()
        {
            int counter = 0;

            foreach (string item in possibleBrainAvatarProcessNames)
            {
                if (IsBrainAvatarInstalled(item))
                {
                    counter++;
                    if (defaultBAProcessName == null)
                    {
                        defaultBAProcessName = item;
                    }
                }
            }

            return counter;
        }

        public string GetFlashPlayerExePath()
        {
            return flashPlayerExePath;
        }

        public void RegisterServerFlExitListener(EventHandler exitHandler)
        {
            appMachineProcess.EnableRaisingEvents = true;
            appMachineProcess.Exited += exitHandler;
        }

        public void StartFlashPlayerFor(GameDirName gameDirName)
        {
            ProcessStartInfo processStartInfo = new ProcessStartInfo();
            processStartInfo.WorkingDirectory = @"C:\IFEN Games\Etc\" + gameDirName.ToString();
            processStartInfo.FileName = flashPlayerExePath;
            Process.Start(processStartInfo);
        }

        /*public void RunBmFlashPlayer(bool runMultiple)
        {
            if (!IsBrainAvatarInstalled()) return;

            if (runMultiple || !IsBmFlashPlayerRunning())
            {
                flashPlayerProcess = Process.Start(serverFlashPlayerProcessInfo);
            }
        }*/


        public bool RunAppMachine()
        {
            try
            {
                if (!IsDefaultBrainAvatarInstalled()) return false;
                Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\BrainMaster\AppMachine", true).SetValue("LastApp", "Feedback IFEN");
                if (!appPlayerCopy.IsAppMachineExists())
                {
                    appPlayerCopy.CopyAppMachine();
                }
                if (appPlayerCopy.ShouldCopyFeedbackIfen())
                {
                    appPlayerCopy.CopyFeedbackIfen();
                }

                appPlayerCopy.CopyAppMachineHtml5Games();

                appMachineProcess.Start();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine("feedback ifen error:- " + e.ToString());
                return false;
            }
        }

        public List<string> GetMultipleBAProcessNames()
        {
            List<string> processList = new List<string>();
            foreach (string item in possibleBrainAvatarProcessNames)
            {
                if (IsBrainAvatarInstalled(item))
                {
                    processList.Add(item);
                }
            }
            return processList;
        }

        public void RunBrainAvatar(string customProcessName)
        {
            if (!IsBrainAvatarInstalled(customProcessName)) return;

            if (!IsProcessRunning(customProcessName))
            {
                ProcessStartInfo customBAProcessStartInfo = new ProcessStartInfo();
                customBAProcessStartInfo.WorkingDirectory = programFilesPath + @"\BrainMaster\Avatar\Bin";
                customBAProcessStartInfo.FileName = programFilesPath + @"\BrainMaster\Avatar\Bin\" + customProcessName + ".exe";
                Process.Start(customBAProcessStartInfo);
            }
            else
            {
                Debug.WriteLine("BA already running");
            }
        }

        public void RunDefaultBrainAvatar()
        {
            RunBrainAvatar(defaultBAProcessName);
        }

        public void RunNeuroGuide(bool runMultiple)
        {
            if (!IsNeuroGuideInstalled()) return;

            if (runMultiple || !IsNeuroGuideRunning())
            {
                neuroGuideProcess = Process.Start(neuroGuideProcessStartInfo);
            }
        }

        public void KillBmAppMachine()
        {
            Process[] processes = Process.GetProcessesByName(bmAmProcessName);
            foreach (Process p in processes)
            {
                p.Kill();
            }
        }


        public bool IsBmAppMachineRunning()
        {
            return IsProcessRunning(bmAmProcessName);
        }
        public bool IsBmFlashPlayerRunning()
        {
            return IsProcessRunning(bmFlProcessName);
        }
        public bool IsBrainAvatarRunning()
        {
            return IsProcessRunning(defaultBAProcessName);
        }
        public bool IsNeuroGuideRunning()
        {
            return IsProcessRunning(neuroGuideProcessName);
        }

        public bool IsProcessRunning(string processName)
        {
            Process[] pname = Process.GetProcessesByName(processName);
            if (pname.Length > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsBrainAvatarInstalled(string customProcessName)
        {
            return File.Exists(programFilesPath + @"\BrainMaster\Avatar\Bin\" + customProcessName + ".exe");
        }

        public bool IsDefaultBrainAvatarInstalled()
        {
            return IsBrainAvatarInstalled(defaultBAProcessName);
        }

        public bool IsNeuroGuideInstalled()
        {
            return File.Exists(programFilesPath + @"\NeuroGuide\" + neuroGuideProcessName + ".exe");
        }

        public bool IsTeamViewerInstalled()
        {
            return File.Exists(tv_x64Path)
                || File.Exists(tv_x86Path);
        }

        public void RunTeamViewer()
        {
            if (File.Exists(tv_x86Path))
            {
                Process.Start(tv_x86Path);
            }
            else if (File.Exists(tv_x64Path))
            {
                Process.Start(tv_x64Path);
            }
        }
    }
}
