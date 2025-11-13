using System.Configuration;
using System.Data;
using System.Windows;

namespace LibraryDesktopApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            var clientInit = new ClientInit();
            clientInit.InitializeConnection();
            
            Current.Properties["ClientInit"] = clientInit;
        }
    }
}
