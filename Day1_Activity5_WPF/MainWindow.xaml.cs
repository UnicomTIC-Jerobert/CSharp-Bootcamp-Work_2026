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

namespace Day1_Activity5_WPF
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

        private void CalculateRectangleButton_Click(object sender, RoutedEventArgs e)
        {
            // Use TryParse for safe conversion from text to numbers
            bool isWidthValid = double.TryParse(widthTextBox.Text, out double width);
            bool isHeightValid = double.TryParse(heightTextBox.Text, out double height);

            // Check if BOTH inputs were valid numbers
            if (isWidthValid && isHeightValid)
            {
                // Perform the calculation
                double area = width * height;
                // Update the shared TextBlock with the result, formatted to 2 decimal places
                resultTextBlock.Text = $"Rectangle Area: {area:F2}";
            }
            else
            {
                // If either input was invalid, show an error message
                resultTextBlock.Text = "Error: Please enter valid numbers for width and height.";
            }
        }

        private void CalculateCircleButton_Click(object sender, RoutedEventArgs e)
        {
            // Use TryParse for safe conversion
            bool isRadiusValid = double.TryParse(radiusTextBox.Text, out double radius);

            if (isRadiusValid)
            {
                // Use the built-in Math.PI constant for accuracy
                double area = Math.PI * radius * radius;
                // Update the shared TextBlock with the result
                resultTextBlock.Text = $"Circle Area: {area:F2}";
            }
            else
            {
                // If input was invalid, show an error
                resultTextBlock.Text = "Error: Please enter a valid number for the radius.";
            }
        }
    }
}