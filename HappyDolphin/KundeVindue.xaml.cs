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
    public partial class KundeVindue : Window
    {
        Restaurant restaurant;
        Bord bord;
        public KundeVindue(Restaurant r, Bord b)
        {
            InitializeComponent();
            bord = b;
            BordPladsLabel.Content = "Bord " + bord.bordNummer;
            this.restaurant = r;

            MenuListBox.ItemsSource = bord.FyldMenuGUI();
            BestillingLabel.Content = "";
            PrisLabel.Content = "Pris: " + bord.RegningSum();
            BordRegning.Content = "Din regning: " + bord.regning;
        }
        private void AfslutBordKnap_Click(object sender, RoutedEventArgs e)
        {
            StartVindue startVindue = new StartVindue(restaurant);
            startVindue.Show();
            this.Close();
        }

        //Thomas
        //Vi tilføjer de valgte ting i listen og lægger dem ind i en bestillingsliste for bordet. 
        //De valgte ting vises i bestillingen til højre, og prisen opdateres løbende. 
        private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MenuListBox.SelectedItem != null)
            {
                StackPanel selectedItem = (StackPanel)MenuListBox.SelectedItem;
                Menu valgtTing = (Menu)selectedItem.Tag;
                if (valgtTing.pris != 0)
                {
                    //StackPanel selectedItem = (StackPanel)MenuListBox.SelectedItem;
                    //Menu valgtTing = (Menu)selectedItem.Tag;
                    bord.bestilling.Add(valgtTing);
                    BestillingLabel.Content = BestillingLabel.Content + valgtTing.beskrivelse + Environment.NewLine;
                    PrisLabel.Content = "Pris: " + bord.RegningSum();
                    MenuListBox.SelectedIndex = -1;
                }
            }
        }

        private void UdenFiskKnap_Click(object sender, RoutedEventArgs e)
        {
            MenuListBox.ItemsSource = bord.MenuUdenFisk();
            MenuListBox.Items.Refresh();
        }

        private void VegetariskKnap_Click(object sender, RoutedEventArgs e)
        {
            MenuListBox.ItemsSource = bord.MenuVegetarisk();
            MenuListBox.Items.Refresh();
        }

        private void HeleMenuKnap_Click(object sender, RoutedEventArgs e)
        {
            MenuListBox.ItemsSource = bord.FyldMenuGUI();
            MenuListBox.Items.Refresh();
        }

        private void DrikkevarerKnap_Click(object sender, RoutedEventArgs e)
        {
            MenuListBox.ItemsSource= bord.MenuDrikkevarer();
            MenuListBox.Items.Refresh();
        }
        private void BestilKnap_Click(object sender, RoutedEventArgs e)
        {
            restaurant.bestillinger.Add(new Bestilling(bord.bestilling, bord));
            bord.OptælRegning();
            bord.bestilling.Clear();
            BestillingLabel.Content = "";
            PrisLabel.Content = "Pris: " + bord.RegningSum();
            System.Windows.MessageBox.Show(restaurant.KvitteringBesked());
            BordRegning.Content = "Din regning: " + bord.regning + ",-";
        }
    }
}
