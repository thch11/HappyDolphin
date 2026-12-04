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

            string projectDirectory = Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName;
            string folderPath = Path.Combine(projectDirectory, "JSON");
            string filepath = Path.Combine(folderPath, "Login.json");

            restaurant.medarbejderLogpå = JsonSerializer.Deserialize<List<Medarbejder>>(System.IO.File.ReadAllText(filepath));

            StartVindue startVindue = new StartVindue(restaurant);
            startVindue.Show();
        }
    }

}
