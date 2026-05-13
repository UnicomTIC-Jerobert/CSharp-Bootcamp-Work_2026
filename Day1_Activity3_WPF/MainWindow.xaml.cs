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

namespace Day1_Activity3_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnClick_Convert(object sender, RoutedEventArgs e)
        {
           
            String tempratureStr = txt_celcius.Text;
            double celcius = double.Parse(tempratureStr);
            double fareintheit = (celcius * 9 / 5) + 32;
            string strDisplay=$"{celcius}°C   is equal to {fareintheit}°F";
            txtBlock_fareintheit.Text = strDisplay;
        }
    }
}