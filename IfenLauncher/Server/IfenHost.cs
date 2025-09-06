using Nancy;
using Nancy.Hosting.Self;
using System;
using System.Diagnostics;
using IfenLauncher.ProcessManager;
using System.Net;
using System.Net.Sockets;

namespace IfenLauncher.Server
{
    class IfenHost
    {
        HostConfiguration hostConfigs;
        NancyHost nancyHost;

        string url;
        bool serverStarted = false;

        public IfenHost() : this("http://localhost:3000/") { }

        public IfenHost(string url)
        {
            this.url = url;
            hostConfigs = new HostConfiguration
            {
                // Keep loopback-only unless you need external access
                RewriteLocalhost = false,
                UrlReservations = new UrlReservations { CreateAutomatically = true }
            };

            nancyHost = new NancyHost(hostConfigs, new Uri(this.url));
        }

        public void StartServer()
        {
            nancyHost.Start();
            Debug.WriteLine("Server started at: " + url);
            serverStarted = true;
        }

        public void StopServer()
        {
            nancyHost.Stop();
            Debug.WriteLine(url + " : server stopped");
            serverStarted = false;
        }

        public bool IsServerStarted()
        {
            return serverStarted;
        }
    }
}
