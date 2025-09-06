using System;
using Newtonsoft.Json;

namespace IfenLauncher.Server
{
    public class Input
    {
        public float In1 = -1000f;
        public float In2 = -1000f;
        public float In3 = -1000f;
        public float In4 = -1000f;
        public float In5 = -1000f;
        public float In6 = -1000f;
        public float In7 = -1000f;
        public float In8 = -1000f;
        public float Inkey = -1000f;

        public float In0a = -1000f;
        public float In0b = -1000f;
        public float In0f = -1000f;

        public float In1a = -1000f;
        public float In1b = -1000f;
        public float In1f = -1000f;

        public float In2a = -1000f;
        public float In2b = -1000f;
        public float In2f = -1000f;

        public float In3a = -1000f;
        public float In3b = -1000f;
        public float In3f = -1000f;

        public float In4a = -1000f;
        public float In4b = -1000f;
        public float In4f = -1000f;

        public float In5a = -1000f;
        public float In5b = -1000f;
        public float In5f = -1000f;

        public float In6a = -1000f;
        public float In6b = -1000f;
        public float In6f = -1000f;

        public float In7a = -1000f;
        public float In7b = -1000f;
        public float In7f = -1000f;

        public float In8a = -1000f;
        public float In8b = -1000f;
        public float In8f = -1000f;

        public float In9a = -1000f;
        public float In9b = -1000f;
        public float In9f = -1000f;

        public float In10a = -1000f;
        public float In10b = -1000f;
        public float In10f = -1000f;

        public float In11a = -1000f;
        public float In11b = -1000f;
        public float In11f = -1000f;

        public float In12a = -1000f;
        public float In12b = -1000f;
        public float In12f = -1000f;

        public float In13a = -1000f;
        public float In13b = -1000f;
        public float In13f = -1000f;

        public float In14a = -1000f;
        public float In14b = -1000f;
        public float In14f = -1000f;

        public float In15a = -1000f;
        public float In15b = -1000f;
        public float In15f = -1000f;

        public float In16a = -1000f;
        public float In16b = -1000f;
        public float In16f = -1000f;


        public long lu; // last update

        private static Input input = null;

        public static Input GetInstance()
        {
            if (input == null)
            {
                input = new Input();
                return input;
            }
            else return input;
        }

        private Input()
        {
            Console.WriteLine("Input Instantiated!");
        }

        public string GetJson()
        {
            var a = new JsonSerializerSettings();
            a.Culture = System.Globalization.CultureInfo.CurrentCulture;
            return JsonConvert.SerializeObject(this, a);
        }
    }

}
