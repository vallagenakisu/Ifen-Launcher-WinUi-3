using IfenLauncher.Copier;
using IfenLauncher.FlashFileHandler;
using IfenLauncher.GameLoader;
using IfenLauncher.Installer;
using IfenLauncher.ProcessManager;
using IfenLauncher.Server;
using IfenLauncher.Services;
using IfenLauncher.SoftwareInfoTransfer;
using IfenLauncher.UpdateCenter;
using IfenLauncher.Utils;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;


namespace IfenLauncher
{
    public sealed partial class MainWindow : Window , IfenResourceLoaderCallback, IpDetectListener
    {
        IfenHost ifenHost;
        IfenWebSocket ifenWebSocket;
        IfenResourceLoader ifenResourceLoader;
        IFENFeedbackCopy ifenFeedbackCopy;
        MakeRoomCopy makeRoomCopy;
        ProtocolsFolderCopy folderCopy;
        CapitoInstaller capitoInstaller;
        SensoxInstaller sensoxInstaller;

        MyProcessManager processManager;
        IfenVrServer ifenVrServer;

        IpDetect ipDetect;

        GameUpdate gameUpdate;
        IfenDmsService ifenDmsService;
        Task backgroundTask;
        public ObservableCollection<GameItem> GameItems { get; } = new();

        public MainWindow()
        {
            KillDuplicateInstances();
            try { System.IO.Directory.SetCurrentDirectory(AppContext.BaseDirectory); } catch { }
            InitializeComponent();
            AppWindow.Resize(new Windows.Graphics.SizeInt32(1400, 900));

            // Populate placeholder items (empty assets)
            for (int i = 0; i < 10; i++)
            {
                GameItems.Add(new GameItem
                {
                    Id = i,
                    Title = "IFEN Game",
                    Version = "1.0" ,
                    CoverPath = "ms-appx:///Assets/spiderman.png"
                });
            }
            ifenDmsService = new IfenDmsService();
            try
            {
                backgroundTask = Task.Factory.StartNew(() =>
                {
                    ifenDmsService.fetchSoftwareDataCollection(OnLoadSoftwareDataCollection);
                    ifenDmsService.autoSendCustomerFormData(null);
                    ifenDmsService.fetchIfenLauncherLinks();
                });
            }
            catch { }


            ifenFeedbackCopy = new IFENFeedbackCopy();
            ifenFeedbackCopy.HandleBrainCellFile();

            makeRoomCopy = new MakeRoomCopy();
            makeRoomCopy.HandleMakeRoomFile();

            folderCopy = new ProtocolsFolderCopy();
            folderCopy.DoCopy();

            capitoInstaller = new CapitoInstaller();
            sensoxInstaller = new SensoxInstaller();

            ifenHost = new IfenHost();
            ifenWebSocket = IfenWebSocket.GetInstance();


            processManager = new MyProcessManager();
            processManager.KillBmAppMachine();
            // processManager.RegisterServerFlExitListener(OnServerFlashPlayerExited);

            ifenResourceLoader = new IfenResourceLoader(this);
            ifenResourceLoader.ProcessAllLaunchers();
            NetworkChange.NetworkAvailabilityChanged += OnNetworkAvailabilityChanged;
            ipDetect = new IpDetect(this);
            ipDetect.RefreshIpAddress();
            StartServer();

            //var updateCenter = new IfenGameUpdate();
            //updateCenter.fetch(OnFetchUpdate);
            DeleteOlderLauncherFiles();
           // RenderFormView(null);
            CopyWidevineFile();
            BuildCurrentPlatformButton();
            //ifenVrServer = new IfenVrServer(OnVrServerResponse);

        }
        private void Window_Activated(object sender, WindowActivatedEventArgs args)
        {
            // Optionally manage window activation visual changes
        }
        private void OnNetworkAvailabilityChanged(object sender, NetworkAvailabilityEventArgs e)
        {
            this.DispatcherQueue.TryEnqueue(() =>
            {
               // ButtonRefreshIP(null, null);
                //ipDetect.RefreshIpMatchesDG();
            });

            if (e.IsAvailable)
                Console.WriteLine("Network connected!");
            else
                Console.WriteLine("Network dis connected!");
        }

        private void CopyWidevineFile()
        {
            string[] roots = new[]
            {
                "C:\\Program Files (x86)\\Microsoft",
                "C:\\Program Files\\Google",
                "C:\\Program Files\\Mozilla Firefox",
                "C:\\Program Files\\Microsoft",
                "C:\\Program Files (x86)\\Google"
            };

            try
            {
                string? widevinePath = null;

                foreach (string startPath in roots)
                {
                    if (!Directory.Exists(startPath)) continue;
                    try
                    {
                        foreach (string file in Directory.EnumerateFiles(startPath, "widevinecdm.dll", SearchOption.AllDirectories))
                        {
                            widevinePath = file;
                            break;
                        }
                    }
                    catch { /* ignore access errors */ }

                    if (widevinePath != null) break;
                }

                if (string.IsNullOrEmpty(widevinePath))
                {
                    Console.WriteLine("widevine not found; skipping copy.");
                    return;
                }

                string dest = Path.Combine(AppContext.BaseDirectory, "Assets", "widevine", "widevinecdm.dll");
                Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                File.Copy(widevinePath, dest, overwrite: true);
                Console.WriteLine("widevine copy done");
            }
            catch (Exception ex)
            {
                Console.WriteLine("widevine copy error");
                Console.WriteLine(ex);
            }

        }
        private void DeleteOlderLauncherFiles()
        {
            try
            {
                List<string> fileNames = new List<string> { "IFEN Neuroscience.exe", "IFEN Neuroscience.exe.config", "IFEN Neuroscience.pdb" };
                foreach (string fn in fileNames)
                {
                    var path = Path.Combine(AppContext.BaseDirectory, fn);
                    FileFolderUtils.DeleteFile(path);
                }
            }
            catch { }
        }
        private void StartServer()
        {
            if (ifenHost == null)
            {
                ifenHost = new IfenHost();
            }

            try
            {
                ifenHost.StartServer();

                try
                {
                    if (AppSettings.SelectedPlatform == "BA")
                    {
                        bool isAppMachineStarted = processManager.RunAppMachine();
                        if (!isAppMachineStarted)
                        {
                            ChangePlatform("NG");
                        }
                    }
                }
                catch (Exception)
                {
                }
            }
            catch (Nancy.Hosting.Self.AutomaticUrlReservationCreationFailureException ex)
            {
                Debug.WriteLine("Failed to create URL reservation for http://localhost:3000. Run elevated once or pre-create the URL ACL.");
                Debug.WriteLine("Error: " + ex.Message);
            }
            catch (System.Net.HttpListenerException ex)
            {
                Debug.WriteLine("HTTP listener failed on PORT 3001");
                Debug.WriteLine("Error: " + ex.Message);
            }
        }
        private void ChangePlatform(string platform)
        {
            AppSettings.SelectedPlatform = platform;
            BuildCurrentPlatformButton();
        }
        private void BuildCurrentPlatformButton()
        {
            switch (AppSettings.SelectedPlatform)
            {
                // ui code to change the image of a specific image component
                //case "BA":
                //    imagePlatform.Source = new BitmapImage(new Uri(@"brain_avatar_icon.png", UriKind.RelativeOrAbsolute));
                //    break;
                //case "NG":
                //    imagePlatform.Source = new BitmapImage(new Uri(@"neuro_guide_icon.png", UriKind.RelativeOrAbsolute));
                //    break;
                //default:
                //    break;
            }
        }
        private void StopSerevr()
        {
            if (ifenHost != null)
            {
                ifenHost.StopServer();
                ifenHost = null;
            }

            try
            {
                processManager.KillBmAppMachine();
            }
            catch { }

        }

        public void GameMainDirectoryNotExists()
        {
            
        }

        public void GamesNotFound()
        {
           
        }

        public void IpAddressFound(string ipAddress)
        {
            // this is a function that gives ip to the ui 
            //textIpAddress.Text = ipAddress;
            //btnIpRefresh.IsEnabled = true;
        }

        public void IpAddressNotFound()
        {
            //if ip is not found this code inserts a messages in the ui 
            //textIpAddress.Text = "IP N/A";
            //btnIpRefresh.IsEnabled = true;
        }

        public void IpDefaultGatewayNotFound()
        {
            // ui function
            //textIpAddress.Text = "No Host";
            //btnIpRefresh.IsEnabled = true;
        }

        public void OnResouceProcessFinish(List<LauncherJson> launchers)
        {
            bool isPinball = false;
            bool isAirGame = false;
            bool isErpAnalyzer = false;
            bool isIfenRoads = false;
            bool isIfenRace = false;
            bool isIfenYogaMaster = false;
            bool isIfenSkyFly = false;
            bool isIfenMMP = false;
            bool isIfenPacman = false;
            bool isIfenHillClimb = false;
            bool isIfenInfinityGame = false;
            bool isIfenXWing = false;

            if (launchers.Count > 0)
            {
                foreach (var ln in launchers)
                {
                    switch (ln.id)
                    {
                        case "pinball-pc":
                            isPinball = true;
                            break;

                        case "ifen-airgame": // by mistake [actual: airgame-pc]
                            isAirGame = true;
                            break;

                        case "erp-analyzer":
                            isErpAnalyzer = true;
                            break;

                        case "ifen-roads":
                            isIfenRoads = true;
                            break;

                        case "ifen-race":
                            isIfenRace = true;
                            break;

                        case "ifen-yogamaster":
                            isIfenYogaMaster = true;
                            break;

                        case "ifen-skyfly":
                            isIfenSkyFly = true;
                            break;

                        case "ifen-mmp":
                            isIfenMMP = true;
                            break;

                        case "ifen-pacman":
                            isIfenPacman = true;
                            break;

                        case "ifen-hillclimb":
                            isIfenHillClimb = true;
                            break;

                        case "ifen-infinity-pc":
                            isIfenInfinityGame = true;
                            break;

                        case "ifen-xwing":
                            isIfenXWing = true;
                            break;

                        default:
                            break;
                    }
                }

            }

            var i = -1;
            launchers.Insert(++i, LauncherJsonGenerator.GetCapito());
            launchers.Insert(++i, LauncherJsonGenerator.GetCapitoXpert());
            launchers.Insert(++i, LauncherJsonGenerator.GetIfenErpAnalyzer());
            launchers.Insert(++i, LauncherJsonGenerator.GetSwingleAssessment());
            launchers.Insert(++i, LauncherJsonGenerator.GetAdvancedDimmer());
            launchers.Insert(++i, LauncherJsonGenerator.GetVibroTactileFeedbackSystem());
            launchers.Insert(++i, LauncherJsonGenerator.GetNeurofeedbackShop());
            launchers.Insert(++i, LauncherJsonGenerator.GetNeurofeedbackAcademy());
            launchers.Insert(++i, LauncherJsonGenerator.GetIfenYouTube());
            // launchers.Insert(++i, LauncherJsonGenerator.GetIfenFlicker());
            launchers.Insert(++i, LauncherJsonGenerator.GetIfenCheckerboard());
            launchers.Insert(++i, LauncherJsonGenerator.GetIfenUtilities());
            launchers.Insert(++i, LauncherJsonGenerator.GetIfenLinks());
            launchers.Insert(++i, LauncherJsonGenerator.GetFlashFixTool());
            launchers.Insert(++i, LauncherJsonGenerator.GetMakeRoom());


            if (!isIfenPacman)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenPacman());
            }

            if (!isIfenHillClimb)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenHillClimb());
            }

            if (!isIfenInfinityGame)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenInfinityGame());
            }

            if (!isIfenXWing)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenXWing());
            }

            if (!isIfenRoads)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenRoads());
            }

            if (!isPinball)
            {
                launchers.Add(LauncherJsonGenerator.GetPinball());
            }

            if (!isAirGame)
            {
                launchers.Add(LauncherJsonGenerator.GetAirgame());
            }

            if (!isIfenRace)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenRace());
            }

            if (!isIfenYogaMaster)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenYogaMaster());
            }

            if (!isIfenSkyFly)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenSkyFly());
            }

            if (!isIfenMMP)
            {
                launchers.Add(LauncherJsonGenerator.GetIfenMMP());
            }

            // launchers.Add(LauncherJsonGenerator.GetIfenFreeCap());
            launchers.Add(LauncherJsonGenerator.GetSensoX(sensoxInstaller.sensoxInstalledExeFullPath));
            launchers.Add(LauncherJsonGenerator.GetCapitoQR());

            // here the ui is initialized with a list 
            //mylist.ItemsSource = launchers;

            ifenResourceLoader.PrintLaunchersInfo(); // print in debug

            /**
             * Send launchers data to software data collection service
             */
            List<LauncherJson> customLaunchers = new List<LauncherJson>();
            customLaunchers.AddRange(launchers);
            customLaunchers.Add(LauncherJsonGenerator.GetIfenNeuroscienceLauncher());
            ifenDmsService.sendLauncherJsonData(customLaunchers, null);
            Console.WriteLine(JsonConvert.SerializeObject(customLaunchers));
        }

        private void KillDuplicateInstances()
        {
            Process current = Process.GetCurrentProcess();
            string processName = current.ProcessName;
            KillDuplicateInstancesByName(processName);

            KillDuplicateInstancesByName("IFEN VR Server");
        }

        private void KillDuplicateInstancesByName(string processName)
        {
            Process current = Process.GetCurrentProcess();
            Process[] processes = Process.GetProcessesByName(processName);
            foreach (Process p in processes)
            {
                if (p.Id != current.Id)
                {
                    p.Kill();
                    Console.WriteLine("Killed PID: " + p.Id);
                }
            }
        }

        private void OnLoadSoftwareDataCollection(DataCollection dataCollection)
        {
            IfenSoftwareProcess ifenSoftwareProcess = new IfenSoftwareProcess(dataCollection);
            ifenDmsService.sendRegistryData(ifenSoftwareProcess.GetAllSoftwareInfo(), null);
            ifenDmsService.sendWin32Data(ifenSoftwareProcess.GetAllManagementQueryInfo(), null);

        }
    }
}
