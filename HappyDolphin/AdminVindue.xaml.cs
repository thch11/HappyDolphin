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
    /// Interaction logic for AdminVindue.xaml
    /// </summary>
    public partial class AdminVindue : Window
    {
        Restaurant restaurant;
        public AdminVindue(Restaurant r)
        {
            InitializeComponent();
            this.restaurant = r;
        }

        //Thomas
        //Sender os tilbage til startvinduet, og sender restauranten med. 
        private void LogUdKnap_Click(object sender, RoutedEventArgs e)
        {
            StartVindue startVindue = new StartVindue(restaurant);
            startVindue.Show();
            this.Close();
        }

        //Simon
        //Opretter et medarbejder objekt med de to strings der er skrevet i tekstfelterne
        //Det bliver tilføjet til restaurantens medarbejderLogpå liste
        //Vi opdaterer vores JSON fil med den nye medarbejder. 
        private void TilføjBrugerKnap_Click(object sender, RoutedEventArgs e)
        {
            if (BrugerNavnTekstBoks.Text != "" && AdgangskodeTekstBoks.Text != "")
            {
                Medarbejder medarbejder = new Medarbejder(BrugerNavnTekstBoks.Text, AdgangskodeTekstBoks.Text, false);
                restaurant.medarbejderLogpå.Add(medarbejder);
                restaurant.OpdaterJSON();
                System.Windows.MessageBox.Show(BrugerNavnTekstBoks.Text + " er blevet tilføjet.", "HappyDolphin");
                BrugerNavnTekstBoks.Clear();
                AdgangskodeTekstBoks.Clear();
            }
            else
            {
                System.Windows.MessageBox.Show("Skriv venligst et nyt brugernavn og en adgangskode","HappyDolphin");
            }
        }
    }
}
