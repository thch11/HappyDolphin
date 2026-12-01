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
        public StartVindue()
        {
            InitializeComponent();
        }

        private void LogPåKnap_Click(object sender, RoutedEventArgs e)
        {
            MedarbejderVindue medarbejderVindue = new MedarbejderVindue();
            medarbejderVindue.Show();
            this.Close();
        }
    }
}