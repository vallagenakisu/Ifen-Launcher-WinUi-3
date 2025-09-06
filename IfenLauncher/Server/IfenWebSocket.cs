using SuperWebSocket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net.Http;

namespace IfenLauncher.Server
{
    class IfenWebSocket
    {
        private static bool isConnected = false;

        private WebSocketServer wsServer;
        private static HttpClient req;
        private static IfenWebSocket Instance;
        private static List<WebSocketSession> sessions = new List<WebSocketSession>();

        public static IfenWebSocket GetInstance()
        {
            if (Instance == null)
            {
                Instance = new IfenWebSocket();
                return Instance;
            }
            else return Instance;
        }

        private IfenWebSocket(): this(40510) { }

        private IfenWebSocket(int port)
        {
            wsServer = new WebSocketServer();
            wsServer.Setup(port);
            wsServer.NewSessionConnected += WsServer_NewSessionConnected;
            wsServer.NewMessageReceived += WsServer_NewMessageReceived;
            wsServer.NewDataReceived += WsServer_NewDataReceived;
            wsServer.SessionClosed += WsServer_SessionClosed;
            wsServer.Start();
            req = new HttpClient();
            Debug.WriteLine("Server is running on port " + port + ". Press ENTER to exit....");
        }

        private static void WsServer_SessionClosed(WebSocketSession session, SuperSocket.SocketBase.CloseReason value)
        {
            sessions.Remove(session);
            isConnected = false;
            session.Send("SessionClosed");
            Debug.WriteLine("SessionClosed");
        }

        private static void WsServer_NewDataReceived(WebSocketSession session, byte[] value)
        {
            Debug.WriteLine("NewDataReceived");
        }

        private static void WsServer_NewMessageReceived(WebSocketSession session, string value)
        {
            //Debug.WriteLine("NewMessageReceived: " + value);

            try
            {
                foreach (var s in sessions)
                {
                    s.Send(value);
                }
                req.GetAsync("http://localhost:3000/items/flash?" + value);
            } catch { }

            /*if (value == "Hello server")
            {
                session.Send("Hello client");
            }*/
        }

        private static void WsServer_NewSessionConnected(WebSocketSession session)
        {
            sessions.Add(session);
            isConnected = true;
            Debug.WriteLine("NewSessionConnected");
        }

        public bool IsConnected()
        {
            return isConnected;
        }

    }
}
