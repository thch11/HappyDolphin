using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HappyDolphin
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class StartVindue : Window
    {
        Restaurant restaurant;
        public StartVindue(Restaurant r)
        {
            InitializeComponent();
            this.restaurant = r;
        }

        private void LogPåKnap_Click(object sender, RoutedEventArgs e)
        {
            int i = 0;
            while (i < restaurant.medarbejderLogpå.Count)
            {
                if (AdgangskodeTekstBoks.Text == restaurant.medarbejderLogpå[i].adgangskode 
                    && BrugerNavnTekstBoks.Text == restaurant.medarbejderLogpå[i].brugernavn 
                    && restaurant.medarbejderLogpå[i].administratorbruger == true)

                {
                    KøkkenVindue køkkenVindue = new KøkkenVindue(restaurant);
                    køkkenVindue.Show();
                    this.Close();
                    break;
                }
                else if (AdgangskodeTekstBoks.Text == restaurant.medarbejderLogpå[i].adgangskode 
                    && BrugerNavnTekstBoks.Text == restaurant.medarbejderLogpå[i].brugernavn)
                {
                    MedarbejderVindue medarbejderVindue = new MedarbejderVindue(restaurant);
                    medarbejderVindue.Show();
                    this.Close();
                    break;
                }
                i++;
                if (i == restaurant.medarbejderLogpå.Count)
                    System.Windows.MessageBox.Show("Forkert brugernavn eller adgangskode, prøv igen", "HappyDolphin");
            }
        }
    }
}