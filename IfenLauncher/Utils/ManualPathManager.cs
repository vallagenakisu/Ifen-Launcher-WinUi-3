using System;
using System.IO;

namespace IfenLauncher.Utils
{
    class ManualPathManager
    {
        private static readonly string manualPath =
            Path.Combine(AppContext.BaseDirectory, "Assets", "Manuals") + Path.DirectorySeparatorChar;

        public static string CAPITO_ENGLISH = manualPath + "CAPTIO USER MANUAL BASIC EN.pdf";
        public static string CAPITO_GERMAN = manualPath + "CAPTIO USER MANUAL DE.pdf";
        public static string MAKE_ROOM_ENGLISH = manualPath + "IFEN-Pinball-Manual-English.pdf";
        public static string MAKE_ROOM_GERMAN = manualPath + "IFEN-Pinball-Manual-German.pdf";
        public static string ADVANCED_DIMMER_EN = manualPath + "Advanced-Dimmer-Manual-EN.pdf";
        public static string ADVANCED_DIMMER_DE = manualPath + "Advanced-Dimmer-Manual-DE.pdf";
        public static string ADVANCED_DIMMER_ES = manualPath + "Advanced-Dimmer-Manual-ES.pdf";
        public static string ADVANCED_DIMMER_RO = manualPath + "Advanced-Dimmer-Manual-RO.pdf";
        public static string FLICKER_EN = manualPath + "IFEN-Flicker-Manual-EN.pdf";
        public static string FLICKER_DE = manualPath + "IFEN-Flicker-Manual-DE.pdf";
        public static string FLICKER_ES = manualPath + "IFEN-Flicker-Manual-ES.pdf";
        public static string FLICKER_RO = manualPath + "IFEN-Flicker-Manual-RO.pdf";
        public static string FLASH_FIX_EN = manualPath + "IFEN-Flash-Fix-Manual-EN.pdf";
        public static string FLASH_FIX_DE = manualPath + "IFEN-Flash-Fix-Manual-DE.pdf";
        public static string FLASH_FIX_ES = manualPath + "IFEN-Flash-Fix-Manual-ES.pdf";
        public static string FLASH_FIX_RO = manualPath + "IFEN-Flash-Fix-Manual-RO.pdf";
        public static string SWINGLE_ASSESSMENT_GERMAN = manualPath + "Swingle Assessment Manual DE.pdf";
        public static string SWINGLE_ASSESSMENT_ENGLISH = manualPath + "Swingle Assessment Manual EN.pdf";
        public static string SWINGLE_REPORT_GERMAN = manualPath + "Swingle Report Generator Manual DE.pdf";
        public static string SWINGLE_REPORT_ENGLISH = manualPath + "Swingle Report Generator Manual EN.pdf";
        public static string FREE_CAP_ENGLISH = manualPath + "Manual  Free-Cap - 3.21 EN.pdf";
        public static string FREE_CAP_GERMAN = manualPath + "Manual  Free-Cap - 3.21 DE.pdf";
        public static string SENSOX_GERMAN = manualPath + "SensoX-Manual-German.pdf";
        public static string VIBRO_TACTILE_EN = manualPath + "IFEN Vibro-Tactile Feedback Setup EN.pdf";
        public static string VIBRO_TACTILE_DE = manualPath + "IFEN Vibro-Tactile Feedback Setup DE.pdf";
        public static string VIBRO_TACTILE_ES = manualPath + "IFEN Vibro-Tactile Feedback Setup ES.pdf";
        public static string VIBRO_TACTILE_RO = manualPath + "IFEN Vibro-Tactile Feedback Setup RO.pdf";
    }
}