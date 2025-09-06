using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;

namespace IfenLauncher.Server
{
    public class IfenVrServer
    {
        public bool IsVrServerRunning = false;
        string vrServerPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "VR", "IFEN VR Server.exe");
        ProcessStartInfo vrServerProcessInfo = new ProcessStartInfo();
        Process vrServerProcess = null;
        /**
         * OnServerResponse(bool IsRunning);
         */
        Action<bool> OnServerResponse = null;

        public IfenVrServer(Action<bool> OnServerResponse)
        {
            vrServerProcessInfo.FileName = vrServerPath;
            vrServerProcessInfo.WindowStyle = ProcessWindowStyle.Hidden;
            IsVrServerRunning = false;
            this.OnServerResponse = OnServerResponse;
            this.OnServerResponse(false);
        }

        public void RunVrServer()
        {
            if (vrServerProcess != null)
            {
                vrServerProcess.Kill();
            }

            vrServerProcess = Process.Start(vrServerProcessInfo);
            vrServerProcess.EnableRaisingEvents = true;
            vrServerProcess.Exited += OnVrServerExited;
            IsVrServerRunning = true;
            OnServerResponse(true);
        }

        public void StopVrServer()
        {
            if (vrServerProcess != null)
            {
                vrServerProcess.Kill();
            }
        }

        private void OnVrServerExited(object sender, EventArgs e)
        {
            Debug.WriteLine("OnVrServerExited");
            IsVrServerRunning = false;
            OnServerResponse(false);
            vrServerProcess = null;
        }
    }
}
