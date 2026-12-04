using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HappyDolphin
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class KøkkenVindue : Window
    {
        Restaurant restaurant;

        public KøkkenVindue(Restaurant r)
        {
            InitializeComponent();
            this.restaurant = r;
            OpdaterUI();
        }

        //Thomas
        //Opdaterer vores UI
        public void OpdaterUI()
        {
            KøkkenListBoxModtaget.ItemsSource = restaurant.OpretStackPanelTilKøkken("Modtaget");
            KøkkenListBoxModtaget.Items.Refresh();
            KøkkenListBoxForberedes.ItemsSource = restaurant.OpretStackPanelTilKøkken("Forberedes");
            KøkkenListBoxForberedes.Items.Refresh();
        }

        private void LogUdKnap_Click(object sender, RoutedEventArgs e)
        {
            StartVindue startVindue = new StartVindue(restaurant);
            startVindue.Show();
            this.Close();
        }

        private void BestillingForberedesKnap_Click(object sender, RoutedEventArgs e)
        {
            if(KøkkenListBoxModtaget.SelectedItem != null)
            {
                StackPanel valgt = (StackPanel)KøkkenListBoxModtaget.SelectedItem;
                Bestilling valgtBestilling = (Bestilling)valgt.Tag;
                valgtBestilling.ÆndreStatus("Forberedes");
                OpdaterUI();
            }
        }

        private void BestillingKlarKnap_Click(object sender, RoutedEventArgs e)
        {
            if (KøkkenListBoxForberedes.SelectedItem != null)
            {
                StackPanel valgt = (StackPanel)KøkkenListBoxForberedes.SelectedItem;
                Bestilling valgtBestilling = (Bestilling)valgt.Tag;
                valgtBestilling.ÆndreStatus("Færdig");
                OpdaterUI();
            }
        }
    }
}
