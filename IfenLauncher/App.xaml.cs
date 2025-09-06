using System;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;

namespace IfenLauncher
{
    public partial class App : Application
    {
        private Window? _window;

        public App()
        {
            InitializeComponent();

            // Global exception handlers
            UnhandledException += (_, e) =>
            {
                try { System.Diagnostics.Debug.WriteLine("UnhandledException: " + e.Exception); } catch { }
                e.Handled = true;
            };

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                try { System.Diagnostics.Debug.WriteLine("AppDomain.UnhandledException: " + e.ExceptionObject); } catch { }
            };

            TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                try { System.Diagnostics.Debug.WriteLine("UnobservedTaskException: " + e.Exception); } catch { }
                e.SetObserved();
            };
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }
    }
}
