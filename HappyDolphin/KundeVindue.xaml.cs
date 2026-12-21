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
            BestillingListBox.ItemsSource = bord.bestilling;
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
            //Først tjekker vi om vi har valgt en ting på listen
            if (MenuListBox.SelectedItem != null)
            {
                StackPanel selectedItem = (StackPanel)MenuListBox.SelectedItem;
                Menu valgtTing = (Menu)selectedItem.Tag;
                //Derefter sikrer vi os at det ikke er en menu kategori ved at tjekke om prisen er anderledes end 0.
                //Hvis prisen ikke er 0 så bliver retten tilføjet til bestillingen.
                if (valgtTing.pris != 0)
                {
                    bord.bestilling.Add(valgtTing);
                    BestillingListBox.Items.Refresh();
                    PrisLabel.Content = "Pris: " + bord.RegningSum();
                    MenuListBox.SelectedIndex = -1;
                }
            }
        }

        //Simon
        //Sorterer vores menu, så den kun viser de retter der er uden fisk.
        private void UdenFiskKnap_Click(object sender, RoutedEventArgs e)
        {
            MenuListBox.ItemsSource = bord.MenuUdenFisk();
            MenuListBox.Items.Refresh();
        }

        //Simon
        //Sorterer vores menu, så den kun viser de retter der er vegetariske.
        private void VegetariskKnap_Click(object sender, RoutedEventArgs e)
        {
            MenuListBox.ItemsSource = bord.MenuVegetarisk();
            MenuListBox.Items.Refresh();
        }

        //Simon
        //Sorterer vores menu, så den igen viser hele vores menu.
        private void HeleMenuKnap_Click(object sender, RoutedEventArgs e)
        {
            MenuListBox.ItemsSource = bord.FyldMenuGUI();
            MenuListBox.Items.Refresh();
        }

        //Simon
        //Sorterer vores menu, så den kun viser drikkevarer.
        private void DrikkevarerKnap_Click(object sender, RoutedEventArgs e)
        {
            MenuListBox.ItemsSource = bord.MenuDrikkevarer();
            MenuListBox.Items.Refresh();
        }

        //Thomas
        private void BestilKnap_Click(object sender, RoutedEventArgs e)
        {
            if (bord.bestilling.Count != 0)
            {
                //Når der trykkes bestil oprettes der et nyt bestillings objekt med listen af menu objekter og det tilhørende bord objekt. 
                //Det tilføjes til listen af bestillinger i restauranten.
                restaurant.bestillinger.Add(new Bestilling(bord.bestilling, bord));
                //regning bliver talt op
                bord.OptælRegning();
                //Bordet sletter sin nuværende bestilling
                bord.bestilling.Clear();
                //Listboksen der viser vores bestilling refreshes, så den nu også er tom.
                BestillingListBox.Items.Refresh();
                //Prisen på vores bestilling genudregnes, men da den lige er blevet tømt, vil den være 0.
                PrisLabel.Content = "Pris: " + bord.RegningSum();
                //Vi skriver en besked til brugeren med hvad de har bestilt
                System.Windows.MessageBox.Show(restaurant.KvitteringBesked(), "HappyDolphin");
                //Vi opdaterer regningen, så kunden kan se deres regning løbende.
                BordRegning.Content = "Din regning: " + bord.regning + ",-";
            }
            else
            {
                System.Windows.MessageBox.Show("Du skal tilføje til bestilling", "HappyDolphin");
            }
        }

        private void BestillingListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BestillingListBox.SelectedItem != null)
            {
                //Vi gemmer vores valgte menu objekt i en variabel valgtTing
                Menu valgtTing = (Menu)BestillingListBox.SelectedItem;
                
                //Vi fjerner det valgte menuobjekt fra bestillingen
                bord.bestilling.Remove(valgtTing);
                //Vi opdaterer UI
                BestillingListBox.Items.Refresh();
                //Vi viser den nye pris
                PrisLabel.Content = "Pris: " + bord.RegningSum();
                //Vi unselecter vores listbox.
                BestillingListBox.SelectedIndex = -1;
            }
        }
    }
}
