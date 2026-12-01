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
        public KøkkenVindue()
        {
            InitializeComponent();
        }

        private void LogUdKnap_Click(object sender, RoutedEventArgs e)
        {
            StartVindue startVindue = new StartVindue();
            startVindue.Show();
            this.Close();
        }
    }
}
