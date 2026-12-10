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

        //Simon
        //Håndterer logins, tjekker om brugernavn og adgangskode eksisterer i vores liste med medarbejderlogins. 
        private void LogPåKnap_Click(object sender, RoutedEventArgs e)
        {
            int i = 0;
            //Vi looper igennem vores liste med medarbejdere
            while (i < restaurant.medarbejderLogpå.Count)
            {
                //Hvis brugernavn og adgangskode er det samme som en bruger i listen, samt at brugeren er en administratorkonto så åbnes et administratorvindue.
                if (AdgangskodeTekstBoks.Text == restaurant.medarbejderLogpå[i].adgangskode 
                    && BrugerNavnTekstBoks.Text == restaurant.medarbejderLogpå[i].brugernavn 
                    && restaurant.medarbejderLogpå[i].administratorbruger == true)
                {
                    AdminVindue adminvindue = new AdminVindue(restaurant);
                    adminvindue.Show();
                    this.Close();
                    break;
                }
                //Ellers, hvis kun brugernavn og adgangskode er rigtigt, men det ikke er en admin så åbnes et medarbejdervindue. 
                else if (AdgangskodeTekstBoks.Text == restaurant.medarbejderLogpå[i].adgangskode 
                    && BrugerNavnTekstBoks.Text == restaurant.medarbejderLogpå[i].brugernavn)
                {
                    MedarbejderVindue medarbejderVindue = new MedarbejderVindue(restaurant);
                    medarbejderVindue.Show();
                    this.Close();
                    break;
                }
                i++;
                //Når vi har loopet hele listen igennem, uden at finde et match udskrives en fejlmeddelelse
                if (i == restaurant.medarbejderLogpå.Count)
                    System.Windows.MessageBox.Show("Forkert brugernavn eller adgangskode, prøv igen", "HappyDolphin");
            }
        }
    }
}