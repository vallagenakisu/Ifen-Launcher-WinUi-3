using System;
using Windows.Storage;

namespace IfenLauncher.Services
{
    public static class AppSettings
    {
        private static ApplicationDataContainer Settings => ApplicationData.Current.LocalSettings;

        public static bool AdvancedDimmer
        {
            get => Settings.Values.TryGetValue("advancedDimmer", out var v) ? Convert.ToBoolean(v) : false;
            set => Settings.Values["advancedDimmer"] = value;
        }

        public static double PosDotX
        {
            get => Settings.Values.TryGetValue("posDotX", out var v) ? Convert.ToDouble(v) : -1;
            set => Settings.Values["posDotX"] = value;
        }

        public static double PosDotY
        {
            get => Settings.Values.TryGetValue("posDotY", out var v) ? Convert.ToDouble(v) : -1;
            set => Settings.Values["posDotY"] = value;
        }

        public static double DimmerWidth
        {
            get => Settings.Values.TryGetValue("dimmerWidth", out var v) ? Convert.ToDouble(v) : -1;
            set => Settings.Values["dimmerWidth"] = value;
        }

        public static double DimmerHeight
        {
            get => Settings.Values.TryGetValue("dimmerHeight", out var v) ? Convert.ToDouble(v) : -1;
            set => Settings.Values["dimmerHeight"] = value;
        }

        public static int ConditionIndex
        {
            get => Settings.Values.TryGetValue("ConditionIndex", out var v) ? Convert.ToInt32(v) : 0;
            set => Settings.Values["ConditionIndex"] = value;
        }

        public static int InputIndex
        {
            get => Settings.Values.TryGetValue("InputIndex", out var v) ? Convert.ToInt32(v) : 4;
            set => Settings.Values["InputIndex"] = value;
        }

        public static float ThresholdValue
        {
            get => Settings.Values.TryGetValue("ThresholdValue", out var v) ? Convert.ToSingle(v) : 0f;
            set => Settings.Values["ThresholdValue"] = value;
        }

        public static bool IfenFlicker
        {
            get => Settings.Values.TryGetValue("ifenFlicker", out var v) ? Convert.ToBoolean(v) : false;
            set => Settings.Values["ifenFlicker"] = value;
        }

        public static int TrialCountIfenFlicker
        {
            get => Settings.Values.TryGetValue("trialCountIfenFlicker", out var v) ? Convert.ToInt32(v) : 5;
            set => Settings.Values["trialCountIfenFlicker"] = value;
        }

        public static int TrialCountAdvancedDimmer
        {
            get => Settings.Values.TryGetValue("trialCountAdvancedDimmer", out var v) ? Convert.ToInt32(v) : 5;
            set => Settings.Values["trialCountAdvancedDimmer"] = value;
        }

        public static bool FlashFixTool
        {
            get => Settings.Values.TryGetValue("flashFixTool", out var v) ? Convert.ToBoolean(v) : false;
            set => Settings.Values["flashFixTool"] = value;
        }

        public static int FlickerFrequency
        {
            get => Settings.Values.TryGetValue("flickerFrequency", out var v) ? Convert.ToInt32(v) : 40;
            set => Settings.Values["flickerFrequency"] = value;
        }

        public static int FrequencyIndex
        {
            get => Settings.Values.TryGetValue("FrequencyIndex", out var v) ? Convert.ToInt32(v) : 4;
            set => Settings.Values["FrequencyIndex"] = value;
        }

        public static string CustomerName
        {
            get => Settings.Values.TryGetValue("customerName", out var v) ? v as string ?? "" : "";
            set => Settings.Values["customerName"] = value;
        }

        public static string CustomerEmail
        {
            get => Settings.Values.TryGetValue("customerEmail", out var v) ? v as string ?? "" : "";
            set => Settings.Values["customerEmail"] = value;
        }

        public static string DeviceSn
        {
            get => Settings.Values.TryGetValue("deviceSn", out var v) ? v as string ?? "" : "";
            set => Settings.Values["deviceSn"] = value;
        }

        public static string Guid
        {
            get => Settings.Values.TryGetValue("guid", out var v) ? v as string ?? "" : "";
            set => Settings.Values["guid"] = value;
        }

        public static string DimmerEmail
        {
            get => Settings.Values.TryGetValue("dimmerEmail", out var v) ? v as string ?? "" : "";
            set => Settings.Values["dimmerEmail"] = value;
        }

        public static string FlickerEmail
        {
            get => Settings.Values.TryGetValue("flickerEmail", out var v) ? v as string ?? "" : "";
            set => Settings.Values["flickerEmail"] = value;
        }

        public static string FlashFixEmail
        {
            get => Settings.Values.TryGetValue("flashFixEmail", out var v) ? v as string ?? "" : "";
            set => Settings.Values["flashFixEmail"] = value;
        }

        public static string IfenLinksJson
        {
            get => Settings.Values.TryGetValue("ifenLinksJson", out var v) ? v as string ?? "" : "";
            set => Settings.Values["ifenLinksJson"] = value;
        }

        public static string SelectedPlatform
        {
            get => Settings.Values.TryGetValue("selectedPlatform", out var v) ? v as string ?? "BA" : "BA";
            set => Settings.Values["selectedPlatform"] = value;
        }

        public static int DimmerMinScalePercentage
        {
            get => Settings.Values.TryGetValue("dimmerMinScalePercentage", out var v) ? Convert.ToInt32(v) : 20;
            set => Settings.Values["dimmerMinScalePercentage"] = value;
        }

        public static int GridWidth
        {
            get => Settings.Values.TryGetValue("GridWidth", out var v) ? Convert.ToInt32(v) : 8;
            set => Settings.Values["GridWidth"] = value;
        }

        public static int GridHeight
        {
            get => Settings.Values.TryGetValue("GridHeight", out var v) ? Convert.ToInt32(v) : 8;
            set => Settings.Values["GridHeight"] = value;
        }

        public static double BlinkInterval
        {
            get => Settings.Values.TryGetValue("BlinkInterval", out var v) ? Convert.ToDouble(v) : 1;
            set => Settings.Values["BlinkInterval"] = value;
        }

        public static string CheckerboardEmail
        {
            get => Settings.Values.TryGetValue("checkerboardEmail", out var v) ? v as string ?? "" : "";
            set => Settings.Values["checkerboardEmail"] = value;
        }

        public static bool IfenCheckerboard
        {
            get => Settings.Values.TryGetValue("ifenCheckerboard", out var v) ? Convert.ToBoolean(v) : false;
            set => Settings.Values["ifenCheckerboard"] = value;
        }

        public static int TrialCountIfenCheckerboard
        {
            get => Settings.Values.TryGetValue("trialCountIfenCheckerboard", out var v) ? Convert.ToInt32(v) : 10;
            set => Settings.Values["trialCountIfenCheckerboard"] = value;
        }

        public static string CenterImagePath
        {
            get => Settings.Values.TryGetValue("CenterImagePath", out var v) ? v as string ?? "" : "";
            set => Settings.Values["CenterImagePath"] = value;
        }

        public static int CenterImageSize
        {
            get => Settings.Values.TryGetValue("CenterImageSize", out var v) ? Convert.ToInt32(v) : 0;
            set => Settings.Values["CenterImageSize"] = value;
        }

        public static double OverlayHideTime
        {
            get => Settings.Values.TryGetValue("OverlayHideTime", out var v) ? Convert.ToDouble(v) : 200;
            set => Settings.Values["OverlayHideTime"] = value;
        }
    }
}