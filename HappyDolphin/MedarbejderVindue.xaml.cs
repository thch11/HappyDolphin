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
        public MedarbejderVindue()
        {
            InitializeComponent();
        }

        private void KøkkenOversigtKnap_Click(object sender, RoutedEventArgs e)
        {
            KøkkenVindue køkkenVindue = new KøkkenVindue();
            køkkenVindue.Show();
            this.Close();
        }

        private void ReserverBordKnap_Click(object sender, RoutedEventArgs e)
        {
            KundeVindue kundeVindue = new KundeVindue();
            kundeVindue.Show();
            this.Close();
        }
    }
}
