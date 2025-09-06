using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace IfenLauncher
{
    public class SettingsVariables
    {
        public static int DEFAULT_INPUT_INDEX = 4;
        public static int DEFAULT_CONDITION_INDEX = 0;
        public static float DEFAULT_THRESHOLD = 0.0f;

        public static List<string> inputs = new List<string>()
        {
            "In1", "In2", "In3", "In4", "In5", "In6", "In7", "In8", "Inkey"
        };

        public static List<string> conditions = new List<string>()
        {
            "GT", "LT", "GTE", "LTE", "EQ", "NEQ"
        };

        public static List<string> frequencies = new List<string>()
        {
            "1", "10", "20", "30", "40", "50"
        };

        public static List<Color> colors = new List<Color>()
        {
            Colors.Red, Colors.BlueViolet, Colors.Black, Colors.GreenYellow, Colors.Yellow, Colors.Pink
        };
    }
}