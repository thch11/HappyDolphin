using System.Configuration;
using System.Data;
using System.IO;
using System.Text.Json;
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
            string appFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"HappyDolphin","JSON");
            Directory.CreateDirectory(appFolder);
            string loginFilePath = Path.Combine(appFolder,"Login.json");
            if (!File.Exists(loginFilePath))
            {
                File.WriteAllText(loginFilePath, "[  {\r\n    \"brugernavn\": \"Admin\",\r\n    \"adgangskode\": \"Admin\",\r\n    \"administratorbruger\": true\r\n  }, " +
                    "  {\r\n    \"brugernavn\": \"Morten\",\r\n    \"adgangskode\": \"123\",\r\n    \"administratorbruger\": false\r\n  }]");
            }

            restaurant.medarbejderLogpå = JsonSerializer.Deserialize<List<Medarbejder>>(System.IO.File.ReadAllText(loginFilePath));

            StartVindue startVindue = new StartVindue(restaurant);
            startVindue.Show();
        }
    }

}
