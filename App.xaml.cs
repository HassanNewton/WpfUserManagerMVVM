using System.Windows;

namespace WpfUserManagerMVVM
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Låt inte programmet stängas automatiskt när MainWindow stängs
            Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        }
    }
}
