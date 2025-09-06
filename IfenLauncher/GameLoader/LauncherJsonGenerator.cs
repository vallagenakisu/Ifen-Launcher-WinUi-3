using IfenLauncher.UpdateCenter;
using IfenLauncher.Utils;
using IfenLauncher.Services; // for AppSettings
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;

namespace IfenLauncher.GameLoader
{
    class LauncherJsonGenerator
    {
        public static string LINK_BASE_URL = "https://ifen-applications.appspot.com/link/";

        private static string AssetPath(string fileName)
            => Path.Combine(AppContext.BaseDirectory, "Assets", fileName);

        public static LauncherJson GetSensoX(string exeLocation)
        {
            LauncherJson item = new LauncherJson();
            item.id = "sensox";
            item.category = "Tool";
            item.exeTitle = "SensoX by IFEN";
            item.exeLocation = exeLocation;
            item.description = "Developed by IFEN Neuroscience";
            item.name = "SensoX";
            item.logo = AssetPath("senso-x_7.jpg");
            item.buttonText = "Open";
            item.flag = "sensox";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>() {
                new Manual("German", ManualPathManager.SENSOX_GERMAN)
            };
            item.version = "Auditory Processing";
            return item;
        }

        public static LauncherJson GetMakeRoom()
        {
            LauncherJson makeRoom = new LauncherJson();
            makeRoom.category = "Game";
            makeRoom.exeTitle = "FlashPlayer";
            makeRoom.description = "Free with IFEN Neuroscience";
            makeRoom.name = "Make Room";
            makeRoom.logo = AssetPath("make_room_logo.png");
            makeRoom.buttonText = "Run Game";
            makeRoom.flag = "makeroom";
            makeRoom.manualBtnText = "Manuals";
            makeRoom.manuals = new List<Manual>() {
                new Manual("English", ManualPathManager.MAKE_ROOM_ENGLISH),
                new Manual("German", ManualPathManager.MAKE_ROOM_GERMAN)
            };
            makeRoom.version = "2.0";
            return makeRoom;
        }

        public static LauncherJson GetVibroTactileFeedbackSystem()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "ifen-vibro-tactile-buy";
            item.description = "Vibro Tactile Feedback";
            item.name = "Vibro Tactile Feedback";
            item.logo = AssetPath("vibro_tactile_logo.png");
            item.buttonText = "Order Now";
            item.manualBtnText = "Manuals";
            item.url = LINK_BASE_URL + "ifen-vibro-tactile-buy";
            item.flag = "purchase";
            item.manuals = new List<Manual>() {
                new Manual("English", ManualPathManager.VIBRO_TACTILE_EN),
                new Manual("German", ManualPathManager.VIBRO_TACTILE_DE),
                new Manual("Spanish", ManualPathManager.VIBRO_TACTILE_ES),
                new Manual("Romanian", ManualPathManager.VIBRO_TACTILE_RO),
            };
            item.version = "";
            return item;
        }

        public static LauncherJson GetNeurofeedbackShop()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "nfp-shop";
            item.description = "Neurofeedback Shop";
            item.name = "Neurofeedback Shop";
            item.logo = AssetPath("nfp_shop.png");
            item.buttonText = "Visit Shop";
            item.manualBtnText = "Manuals";
            item.url = LINK_BASE_URL + "nfp-shop";
            item.flag = "purchase";
            item.manuals = new List<Manual>()
            {
            };
            item.version = "";
            return item;
        }

        public static LauncherJson GetNeurofeedbackAcademy()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "neurofeedback-academy";
            item.description = "IFEN Learning Portal";
            item.name = "IFEN Learning Portal";
            item.logo = AssetPath("neurofeedback_academy_logo.png");
            item.buttonText = "Visit Now";
            item.manualBtnText = "Manuals";
            item.url = LINK_BASE_URL + "neurofeedback-academy";
            item.flag = "purchase";
            item.manuals = new List<Manual>()
            {
            };
            item.version = "Neurofeedback Academy";
            return item;
        }

        public static LauncherJson GetIfenYouTube()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "ifen-youtube";
            item.description = "IFEN Neuroscience";
            item.name = "IFEN Neuroscience";
            item.logo = AssetPath("ifen_youtube_logo.png");
            item.buttonText = "Visit Now";
            item.manualBtnText = "Manuals";
            item.url = LINK_BASE_URL + "ifen-youtube";
            item.flag = "purchase";
            item.manuals = new List<Manual>()
            {
            };
            item.version = "YouTube Channel";
            return item;
        }

        public static LauncherJson GetPinball()
        {
            LauncherJson pinballBuy = new LauncherJson();
            pinballBuy.category = "Game";
            pinballBuy.description = "Download Brain Pinball 3D NOW!";
            pinballBuy.name = "Brain Pinball 3D";
            pinballBuy.logo = AssetPath("brain_pinball_3d_logo.png");
            pinballBuy.buttonText = "Download";
            pinballBuy.url = LINK_BASE_URL + "pinball-pc";
            pinballBuy.flag = "url";
            pinballBuy.manualBtnText = "Manuals";
            pinballBuy.manuals = new List<Manual>() {
                new Manual("English", ManualPathManager.MAKE_ROOM_ENGLISH),
                new Manual("German", ManualPathManager.MAKE_ROOM_GERMAN)
            };
            return pinballBuy;
        }

        public static LauncherJson GetIfenRoads()
        {
            LauncherJson ifenRoads = new LauncherJson();
            ifenRoads.category = "Game";
            ifenRoads.description = "Download IFEN Roads NOW!";
            ifenRoads.name = "IFEN Roads";
            ifenRoads.logo = AssetPath("ifen_roads_logo.png");
            ifenRoads.buttonText = "Download";
            ifenRoads.url = LINK_BASE_URL + "ifen-roads";
            ifenRoads.flag = "url";
            ifenRoads.manualBtnText = "Manuals";
            ifenRoads.manuals = new List<Manual>();
            return ifenRoads;
        }

        public static LauncherJson GetAirgame()
        {
            LauncherJson buy = new LauncherJson();
            buy.category = "Game";
            buy.description = "Download AirGame NOW!";
            buy.name = "IFEN AirGame";
            buy.logo = AssetPath("ifen_airgame_logo_trial.png");
            buy.buttonText = "Download";
            buy.url = LINK_BASE_URL + "airgame-pc";
            buy.flag = "url";
            buy.manualBtnText = "Manuals";
            buy.manuals = new List<Manual>();
            return buy;
        }

        public static LauncherJson GetIfenRace()
        {
            LauncherJson buy = new LauncherJson();
            buy.category = "Game";
            buy.description = "Download IFEN Race NOW!";
            buy.name = "IFEN Race";
            buy.logo = AssetPath("ifen_race_logo.png");
            buy.buttonText = "Download";
            buy.url = LINK_BASE_URL + "ifen-race";
            buy.flag = "url";
            buy.manualBtnText = "Manuals";
            buy.manuals = new List<Manual>();
            return buy;
        }

        public static LauncherJson GetIfenYogaMaster()
        {
            LauncherJson launcherJson = new LauncherJson();
            launcherJson.category = "Game";
            launcherJson.description = "YogaMaster developed by IFEN";
            launcherJson.name = "IFEN YogaMaster";
            launcherJson.logo = AssetPath("ifen_yogamaster_logo.png");
            launcherJson.buttonText = "Download";
            launcherJson.url = LINK_BASE_URL + "ifen-yogamaster";
            launcherJson.flag = "url";
            launcherJson.manualBtnText = "Manuals";
            launcherJson.manuals = new List<Manual>()
            {
            };
            return launcherJson;
        }

        public static LauncherJson GetAdvancedDimmer()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "advanced-dimmer";
            item.description = "Advanced Dimmer";
            item.name = "Advanced Dimmer";
            item.logo = AssetPath("dimmer_logo.jpg");
            item.buttonText = "Open";
            item.url = LINK_BASE_URL + "advanced-dimmer";
            item.flag = "advanceddimmer";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>() {
                new Manual("English", ManualPathManager.ADVANCED_DIMMER_EN),
                new Manual("German", ManualPathManager.ADVANCED_DIMMER_DE),
                new Manual("Spanish", ManualPathManager.ADVANCED_DIMMER_ES),
                new Manual("Romanian", ManualPathManager.ADVANCED_DIMMER_RO),
            };
            item.version = "2.6";
            item.licenseEmail = AppSettings.DimmerEmail;
            item.isExe = true;
            item.isLicensed = AppSettings.AdvancedDimmer;
            item.trialRemains = AppSettings.TrialCountAdvancedDimmer;
            return item;
        }

        public static LauncherJson GetIfenFlicker()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "ifen-flicker";
            item.description = "IFEN Flicker";
            item.name = "IFEN Flicker";
            item.logo = AssetPath("flicker_logo.png");
            item.buttonText = "Open";
            item.url = LINK_BASE_URL + "ifen-flicker";
            item.flag = "ifenflicker";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>() {
                new Manual("English", ManualPathManager.FLICKER_EN),
                new Manual("German", ManualPathManager.FLICKER_DE),
                new Manual("Spanish", ManualPathManager.FLICKER_ES),
                new Manual("Romanian", ManualPathManager.FLICKER_RO),
            };
            item.version = "1.3";
            item.licenseEmail = AppSettings.FlickerEmail;
            item.isExe = true;
            item.isLicensed = AppSettings.IfenFlicker;
            item.trialRemains = AppSettings.TrialCountIfenFlicker;
            return item;
        }

        public static LauncherJson GetIfenCheckerboard()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "ifen-checkerboard";
            item.description = "IFEN Checkerboard";
            item.name = "IFEN Checkerboard";
            item.logo = AssetPath("checkerboard_logo.png");
            item.buttonText = "Open";
            item.url = LINK_BASE_URL + "ifen-checkerboard";
            item.flag = "ifencheckerboard";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>() { };
            item.version = "1.0";
            item.licenseEmail = AppSettings.CheckerboardEmail;
            item.isExe = true;
            item.isLicensed = AppSettings.IfenCheckerboard;
            item.trialRemains = AppSettings.TrialCountIfenCheckerboard;
            return item;
        }

        public static LauncherJson GetIfenUtilities()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "ifen-utilities";
            item.description = "Utility tools for IFEN Neuroscience";
            item.name = "IFEN Utilities";
            item.logo = AssetPath("utilities_logo.png");
            item.buttonText = "Open";
            item.url = null;
            item.flag = "ifenutilities";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>();
            item.version = "1.2";
            item.serverNotRequired = true;
            item.isExe = true;
            return item;
        }

        public static LauncherJson GetIfenLinks()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "ifen-links";
            item.description = "Links for IFEN Neuroscience";
            item.name = "Links & Downloads";
            item.logo = AssetPath("ifen_links_logo.png");
            item.buttonText = "Open";
            item.url = null;
            item.flag = "ifenlinks";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>();
            item.version = "1.1";
            item.serverNotRequired = true;
            item.isExe = true;
            return item;
        }

        public static LauncherJson GetFlashFixTool()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "flash-fix-tool";
            item.description = "Flash Fix Tool";
            item.name = "Flash Fix Tool";
            item.logo = AssetPath("flash_fix_tool_icon.png");
            item.buttonText = "Open";
            item.url = LINK_BASE_URL + "flash-fix-tool";
            item.flag = "flashfixtool";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
                new Manual("English", ManualPathManager.FLASH_FIX_EN),
                new Manual("German", ManualPathManager.FLASH_FIX_DE),
                new Manual("Spanish", ManualPathManager.FLASH_FIX_ES),
                new Manual("Romanian", ManualPathManager.FLASH_FIX_RO),
            };
            item.version = "1.0";
            item.licenseEmail = AppSettings.FlashFixEmail;
            item.isLicensed = AppSettings.FlashFixTool;
            item.isExe = true;
            return item;
        }

        public static LauncherJson GetIfenSkyFly()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Game";
            item.id = "ifen-skyfly";
            item.description = "IFEN Sky Fly";
            item.name = "IFEN Sky Fly";
            item.logo = AssetPath("ifen_skyfly_logo.png");
            item.buttonText = "Download";
            item.url = LINK_BASE_URL + "ifen-skyfly";
            item.flag = "url";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
            };
            return item;
        }

        public static LauncherJson GetIfenMMP()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "ifen-mmp";
            item.description = "IFEN Multimedia Player";
            item.name = "IFEN MMP";
            item.logo = AssetPath("ifen_mmp_logo.png");
            item.buttonText = "Download";
            item.url = LINK_BASE_URL + "ifen-mmp";
            item.flag = "url";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
            };
            return item;
        }

        public static LauncherJson GetIfenPacman()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Game";
            item.id = "ifen-pacman";
            item.description = "IFEN Pacman 3D";
            item.name = "IFEN Pacman 3D";
            item.logo = AssetPath("ifen_pacman_logo.png");
            item.buttonText = "Download";
            item.url = LINK_BASE_URL + "ifen-pacman";
            item.flag = "url";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
            };
            return item;
        }

        public static LauncherJson GetIfenHillClimb()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Game";
            item.id = "ifen-hillclimb";
            item.description = "IFEN Hill Climb";
            item.name = "IFEN Hill Climb";
            item.logo = AssetPath("ifen_hillclimb_logo.png");
            item.buttonText = "Download";
            item.url = LINK_BASE_URL + "ifen-hillclimb";
            item.flag = "url";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
            };
            return item;
        }

        public static LauncherJson GetIfenInfinityGame()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Game";
            item.id = "ifen-infinity-pc";
            item.description = "IFEN Infinity Game";
            item.name = "IFEN Infinity Game";
            item.logo = AssetPath("ifen_infinity_games_logo.jpg");
            item.buttonText = "Download";
            item.url = LINK_BASE_URL + "ifen-infinity-pc";
            item.flag = "url";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
            };
            return item;
        }

        public static LauncherJson GetIfenXWing()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Game";
            item.id = "ifen-xwing";
            item.description = "IFEN X-Wing SCP";
            item.name = "IFEN X-Wing SCP";
            item.logo = AssetPath("ifen_xwing_logo.png");
            item.buttonText = "Download";
            item.url = LINK_BASE_URL + "ifen-xwing";
            item.flag = "url";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
            };
            return item;
        }

        public static LauncherJson GetIfenFreeCap()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "ifen-freecap-buy";
            item.description = "IFEN Free Cap";
            item.name = "IFEN Free Cap";
            item.logo = AssetPath("free-cap-19_021.jpg");
            item.buttonText = "Order Now";
            item.url = LINK_BASE_URL + "ifen-freecap-buy";
            item.flag = "purchase";
            item.version = "No paste, no gel";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
                new Manual("German", ManualPathManager.FREE_CAP_GERMAN),
                new Manual("English", ManualPathManager.FREE_CAP_ENGLISH),
            };
            return item;
        }

        public static LauncherJson GetCapitoQR()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "capito-qr";
            item.description = "Capito Mobile QR";
            item.name = "Capito Mobile QR";
            item.logo = AssetPath("capito_mobile_logo_3.png");
            item.buttonText = "Scan QR Code";
            item.url = LINK_BASE_URL + "capito-qr";
            item.flag = "capitoqr";
            item.version = "Scan QR Code & Download";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
            };
            return item;
        }

        public static LauncherJson GetIfenNeuroscienceLauncher()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = GameUtils.GAME_ID;
            item.version = GameUtils.GAME_VERSION.ToString();
            item.isExe = true;
            return item;
        }

        public static LauncherJson GetCapito()
        {
            LauncherJson capito = new LauncherJson();
            capito.category = "Tool";
            capito.id = "capito-basic";
            capito.description = "Developed by IFEN Neuroscience";
            capito.name = "Capito Basic";
            capito.logo = AssetPath("capito_logo.png");
            capito.buttonText = "Download";
            capito.url = LINK_BASE_URL + "capito-basic";
            capito.flag = "url";
            capito.manualBtnText = "Manuals";
            capito.manuals = new List<Manual>() {
                new Manual("English", ManualPathManager.CAPITO_ENGLISH)
            };
            capito.serverNotRequired = true;
            capito.rootDirName = @"C:\Program Files (x86)\CAPiTO";
            capito.exeTitle = "CAPITO";
            capito.exeLocation = @"C:\Program Files (x86)\CAPiTO\CAPITO.exe";
            capito.version = FileFolderUtils.GetFileVersion(capito.exeLocation);
            return GetProcessedLauncherJson(capito, "Open");
        }

        public static LauncherJson GetCapitoXpert()
        {
            LauncherJson item = new LauncherJson();
            item.category = "Tool";
            item.id = "capito-xpert";
            item.description = "Developed by IFEN Neuroscience";
            item.name = "Capito Xpert";
            item.logo = AssetPath("capito_xpert_logo.png");
            item.buttonText = "Download";
            item.url = LINK_BASE_URL + "capito-xpert";
            item.flag = "url";
            item.manualBtnText = "Manuals";
            item.manuals = new List<Manual>()
            {
            };
            item.serverNotRequired = true;
            item.rootDirName = @"C:\Program Files (x86)\CAPITO-XPERT";
            item.exeTitle = "CAPITO-XPERT";
            item.exeLocation = @"C:\Program Files (x86)\CAPITO-XPERT\CAPITO-XPERT.exe";
            item.version = FileFolderUtils.GetFileVersion(item.exeLocation);
            return GetProcessedLauncherJson(item, "Open");
        }

        public static LauncherJson GetIfenErpAnalyzer()
        {
            LauncherJson erpAnalyzer = new LauncherJson();
            erpAnalyzer.category = "Tool";
            erpAnalyzer.id = "erp-analyzer";
            erpAnalyzer.description = "IFEN ERP Analyzer";
            erpAnalyzer.name = "IFEN ERP Analyzer";
            erpAnalyzer.logo = AssetPath("erp_analyzer.png");
            erpAnalyzer.buttonText = "Download";
            erpAnalyzer.url = LINK_BASE_URL + "erp-analyzer";
            erpAnalyzer.flag = "url";
            erpAnalyzer.manualBtnText = "Manuals";
            erpAnalyzer.manuals = new List<Manual>();
            erpAnalyzer.serverNotRequired = true;
            erpAnalyzer.rootDirName = @"C:\IFEN\IFEN ERP Analyzer";
            erpAnalyzer.exeTitle = "IFEN ERP Analyzer";
            erpAnalyzer.exeLocation = @"C:\IFEN\IFEN ERP Analyzer\IFEN ERP Analyzer.exe";
            return GetProcessedLauncherJson(erpAnalyzer, "Open");
        }

        public static LauncherJson GetSwingleAssessment()
        {
            LauncherJson launcherJson = new LauncherJson();
            launcherJson.category = "Tool";
            launcherJson.id = "swingle-assessment-pc";
            launcherJson.description = "Swingle Assessment developed by IFEN";
            launcherJson.name = "Swingle Assessment";
            launcherJson.logo = AssetPath("swingle_assessment_logo.png");
            launcherJson.buttonText = "Download";
            launcherJson.url = LINK_BASE_URL + "swingle-assessment-pc";
            launcherJson.flag = "url";
            launcherJson.manualBtnText = "Manuals";
            launcherJson.manuals = new List<Manual>() {
                new Manual("Swingle Assessment Manual (DE)", ManualPathManager.SWINGLE_ASSESSMENT_GERMAN),
                new Manual("Swingle Assessment Manual (EN)", ManualPathManager.SWINGLE_ASSESSMENT_ENGLISH),
                new Manual("Swingle Report Manual (DE)", ManualPathManager.SWINGLE_REPORT_GERMAN),
                new Manual("Swingle Report Manual (EN)", ManualPathManager.SWINGLE_REPORT_ENGLISH),
            };
            launcherJson.serverNotRequired = true;
            launcherJson.rootDirName = @"C:\Program Files (x86)\BrainMaster\Swingle Assessment Report Generator";
            launcherJson.exeTitle = "Swingle Assessment Report Generator";
            string location1 = @"C:\Program Files (x86)\BrainMaster\Swingle Assessment Report Generator\Swingle Assessment Report Generator.exe";
            string location2 = @"C:\Program Files (x86)\BrainMaster\Swingle Assessment Report Generator\Swingle Assessment.exe";
            launcherJson.exeLocation = File.Exists(location1) ? location1 : location2;
            launcherJson.version = FileFolderUtils.GetFileVersion(launcherJson.exeLocation);
            return GetProcessedLauncherJson(launcherJson, "Run");
        }

        private static LauncherJson GetProcessedLauncherJson(LauncherJson launcherJson, string buttonText)
        {
            if (File.Exists(launcherJson.exeLocation))
            {
                launcherJson.flag = null;
                launcherJson.buttonText = buttonText;

                string launcherPath = launcherJson.rootDirName + @"\launcher.ifen";
                if (!File.Exists(launcherPath)) return launcherJson;

                try
                {
                    using (StreamReader file = File.OpenText(launcherPath))
                    using (JsonTextReader reader = new JsonTextReader(file))
                    {
                        JObject o2 = (JObject)JToken.ReadFrom(reader);
                        LauncherJson launcherJsonLocal = o2.ToObject<LauncherJson>();
                        launcherJsonLocal.rootDirName = launcherJson.rootDirName;
                        launcherJsonLocal.exeLocation = launcherJson.exeLocation;
                        launcherJsonLocal.logo = launcherJson.rootDirName + @"\" + launcherJsonLocal.logo;
                        if (launcherJsonLocal.buttonText == null)
                        {
                            launcherJsonLocal.buttonText = buttonText;
                        }

                        launcherJsonLocal.manualBtnText = "Manuals";

                        if (launcherJsonLocal.manuals != null)
                        {
                            foreach (Manual m in launcherJsonLocal.manuals)
                            {
                                m.fileOpenUrl = launcherJson.rootDirName + @"\Manuals\" + m.fileName;
                            }
                        }

                        return launcherJsonLocal;
                    }
                }
                catch { }
            }
            return launcherJson;
        }
    }
}