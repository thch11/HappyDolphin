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
        }
        private void AfslutBordKnap_Click(object sender, RoutedEventArgs e)
        {
            StartVindue startVindue = new StartVindue(restaurant);
            startVindue.Show();
            this.Close();
        }

    }
}
