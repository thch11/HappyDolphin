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
            MedarbejderVindue medarbejderVindue = new MedarbejderVindue(restaurant);
            medarbejderVindue.Show();
            this.Close();
        }
    }
}