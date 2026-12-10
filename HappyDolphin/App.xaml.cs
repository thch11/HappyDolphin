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
        //Thomas
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            //Her oprettes vores restaurant
            Restaurant restaurant = new Restaurant();
            //Vi sætter stien til at være i appdata folderen
            string appFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"HappyDolphin","JSON");
            //Folderen oprettes hvis den ikke allerede findes
            Directory.CreateDirectory(appFolder);
            //Hvis filen inde i folderen ikke findes, så oprettes den med et basic Admin og Morten login.
            string loginFilePath = Path.Combine(appFolder,"Login.json");
            if (!File.Exists(loginFilePath))
            {
                File.WriteAllText(loginFilePath, "[  {\r\n    \"brugernavn\": \"Admin\",\r\n    \"adgangskode\": \"Admin\",\r\n    \"administratorbruger\": true\r\n  }, " +
                    "  {\r\n    \"brugernavn\": \"Morten\",\r\n    \"adgangskode\": \"123\",\r\n    \"administratorbruger\": false\r\n  }]");
            }

            //Til sidst loades vores medarbejderliste ind fra filen
            restaurant.medarbejderLogpå = JsonSerializer.Deserialize<List<Medarbejder>>(System.IO.File.ReadAllText(loginFilePath));

            //Vi sender den så med videre til vores startvindue
            StartVindue startVindue = new StartVindue(restaurant);
            startVindue.Show();
        }
    }

}
