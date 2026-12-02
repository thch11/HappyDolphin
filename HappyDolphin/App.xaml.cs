using System.Configuration;
using System.Data;
using System.Threading.Channels;
using System.Windows;

namespace HappyDolphin
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            Restaurant restaurant = new Restaurant();

            StartVindue startVindue = new StartVindue(restaurant);
            startVindue.Show();
        }
    }

}
