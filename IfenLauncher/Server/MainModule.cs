using Nancy;
using System.Diagnostics;

namespace IfenLauncher.Server
{

    public class MainModule : NancyModule
    {
        private float ProcessQueryFloat(string q)
        {
            try
            {
                string val = this.Request.Query[q];
                if (val != null)
                {
                    float numFloat = float.Parse(val, System.Globalization.CultureInfo.InvariantCulture);
                    return numFloat;
                }
                else
                {
                    return 0.0f;
                }
            } catch { }

            return 0.0f;
        }

        Input input = Input.GetInstance();
        public MainModule()
        {
            Get("/items/flash", parameters =>
            {
                input.In1 = ProcessQueryFloat("In1");
                input.In2 = ProcessQueryFloat("In2");
                input.In3 = ProcessQueryFloat("In3");
                input.In4 = ProcessQueryFloat("In4");
                input.In5 = ProcessQueryFloat("In5");
                input.In6 = ProcessQueryFloat("In6");
                input.In7 = ProcessQueryFloat("In7");
                input.In8 = ProcessQueryFloat("In8");

                input.In0a = ProcessQueryFloat("In0a");
                input.In0b = ProcessQueryFloat("In0b");
                input.In0f = ProcessQueryFloat("In0f");

                input.In1a = ProcessQueryFloat("In1a");
                input.In1b = ProcessQueryFloat("In1b");
                input.In1f = ProcessQueryFloat("In1f");

                input.In2a = ProcessQueryFloat("In2a");
                input.In2b = ProcessQueryFloat("In2b");
                input.In2f = ProcessQueryFloat("In2f");

                input.In3a = ProcessQueryFloat("In3a");
                input.In3b = ProcessQueryFloat("In3b");
                input.In3f = ProcessQueryFloat("In3f");

                input.In4a = ProcessQueryFloat("In4a");
                input.In4b = ProcessQueryFloat("In4b");
                input.In4f = ProcessQueryFloat("In4f");

                input.In5a = ProcessQueryFloat("In5a");
                input.In5b = ProcessQueryFloat("In5b");
                input.In5f = ProcessQueryFloat("In5f");

                input.In6a = ProcessQueryFloat("In6a");
                input.In6b = ProcessQueryFloat("In6b");
                input.In6f = ProcessQueryFloat("In6f");

                input.In7a = ProcessQueryFloat("In7a");
                input.In7b = ProcessQueryFloat("In7b");
                input.In7f = ProcessQueryFloat("In7f");

                input.In8a = ProcessQueryFloat("In8a");
                input.In8b = ProcessQueryFloat("In8b");
                input.In8f = ProcessQueryFloat("In8f");

                input.In9a = ProcessQueryFloat("In9a");
                input.In9b = ProcessQueryFloat("In9b");
                input.In9f = ProcessQueryFloat("In9f");

                input.In10a = ProcessQueryFloat("In10a");
                input.In10b = ProcessQueryFloat("In10b");
                input.In10f = ProcessQueryFloat("In10f");

                input.In11a = ProcessQueryFloat("In11a");
                input.In11b = ProcessQueryFloat("In11b");
                input.In11f = ProcessQueryFloat("In11f");

                input.In12a = ProcessQueryFloat("In12a");
                input.In12b = ProcessQueryFloat("In12b");
                input.In12f = ProcessQueryFloat("In12f");

                input.In13a = ProcessQueryFloat("In13a");
                input.In13b = ProcessQueryFloat("In13b");
                input.In13f = ProcessQueryFloat("In13f");

                input.In14a = ProcessQueryFloat("In14a");
                input.In14b = ProcessQueryFloat("In14b");
                input.In14f = ProcessQueryFloat("In14f");

                input.In15a = ProcessQueryFloat("In15a");
                input.In15b = ProcessQueryFloat("In15b");
                input.In15f = ProcessQueryFloat("In15f");

                input.In16a = ProcessQueryFloat("In16a");
                input.In16b = ProcessQueryFloat("In16b");
                input.In16f = ProcessQueryFloat("In16f");

                input.Inkey = ProcessQueryFloat("Inkey");
                input.lu = System.DateTime.Now.ToFileTime();
                return input.GetJson();
            });

            Get("/items/flash/values", parameters =>
            {
                return input.GetJson();
            });
        }
    }
}
