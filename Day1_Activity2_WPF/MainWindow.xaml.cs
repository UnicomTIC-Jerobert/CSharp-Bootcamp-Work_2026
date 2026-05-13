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

namespace Day1_Activity2_WPF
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

        private void btn_displayInfo_Click(object sender, RoutedEventArgs e)
        {
            String firstName=txt_firstName.Text;
            String lastName=txt_lastName.Text;
            String favColor=txt_favColor.Text;

            String userBio = $"User Bio : {firstName} {lastName}'s favourite Color is {favColor}";

            txtBlock_display.Text=userBio;
        }
    }
}