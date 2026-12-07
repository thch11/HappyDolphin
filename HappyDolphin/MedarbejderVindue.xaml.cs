using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HappyDolphin
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class MedarbejderVindue : Window
    {
        Restaurant restaurant;
        public MedarbejderVindue(Restaurant r)
        {
            InitializeComponent();
            this.restaurant = r;
            BordDropBoks.ItemsSource = restaurant.bordListe;
        }

        private void KøkkenOversigtKnap_Click(object sender, RoutedEventArgs e)
        {
            KøkkenVindue køkkenVindue = new KøkkenVindue(restaurant);
            køkkenVindue.Show();
            this.Close();
        }
        //Simon
        //Denne kode gør sådan, at når et bord bliver valgt i dropboksen, kan man reserver bordet.
        //Dette ændre status på valgte bord fra "Ledig" til "Booket".
        //Bordet bliver sendt med til KundeVindue og MedarbejderVindue bliver lukket.
        private void ReserverBordKnap_Click(object sender, RoutedEventArgs e)
        {
            Bord nuværendebord = (Bord)BordDropBoks.SelectedItem;
            if (nuværendebord != null && nuværendebord.bordStatus == "Ledig")
            {
                KundeVindue kundeVindue = new KundeVindue(restaurant, nuværendebord);
                nuværendebord.ÆndreStatus("Booket");
                kundeVindue.Show();
                this.Close();
            }
            else
            {
                System.Windows.MessageBox.Show("Du har ikke valgt et bord, eller bordet er ikke ledigt. Vælg et ledigt bord", "HappyDolphin");
            }
        }
        //Thomas
        //Tjekker om der er valgt et bord i drop down boksen.
        //Hvis der er og status på det valgte bord = Booket, så bliver bordet nulstillet(betalt).
        //Der er tilføjet et tjek for at være sikker på at man ikke betaler for et bord, der har igangværende bestillinger.
        private void BetalBord_Click(object sender, RoutedEventArgs e)
        {
            Bord nuværendebord = (Bord)BordDropBoks.SelectedItem;

            if (restaurant.HarBordIkkeBestillinger(nuværendebord.bordNummer))
            {
                if (nuværendebord != null && nuværendebord.bordStatus == "Booket")
                {
                    nuværendebord.NulstilBord();
                    BordDropBoks.Items.Refresh();
                    BordDropBoks.SelectedItem = null;
                }
                else
                {
                    System.Windows.MessageBox.Show("Du har ikke valgt et bord, eller bordet er ikke booket. Vælg et booket bord", "HappyDolphin");
                }
            }
            else
                System.Windows.MessageBox.Show("Bordet har igangværende bestillinger, det kan ikke afregnes endnu", "HappyDolphin");
        }
    }
}
