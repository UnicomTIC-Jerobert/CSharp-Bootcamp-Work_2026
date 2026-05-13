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

namespace Day1_Activity3_WPF_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // This flag is CRITICAL to prevent an infinite loop.
        private bool isUpdating = false;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CelsiusTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // If this change was caused by our own code, do nothing.
            if (isUpdating) return;

            // Use TryParse for safe conversion. It won't crash on bad input.
            if (double.TryParse(celsiusTextBox.Text, out double celsiusValue))
            {
                // Formula: F = (C * 9 / 5) + 32
                double fahrenheitValue = (celsiusValue * 9 / 5.0) + 32;

                // Set the flag to true before we programmatically change the other TextBox
                isUpdating = true;
                // Update the Fahrenheit TextBox, formatted to two decimal places
                fahrenheitTextBox.Text = fahrenheitValue.ToString("F2");
                // Unset the flag
                isUpdating = false;
            }
            else
            {
                // If input is not a valid number (e.g., empty or "abc"), clear the other box.
                fahrenheitTextBox.Text = string.Empty;
            }
        }

        private void FahrenheitTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // If this change was caused by our own code, do nothing.
            if (isUpdating) return;

            if (double.TryParse(fahrenheitTextBox.Text, out double fahrenheitValue))
            {
                // Formula: C = (F - 32) * 5 / 9
                double celsiusValue = (fahrenheitValue - 32) * 5 / 9.0;

                // Set the flag before updating the other TextBox
                isUpdating = true;
                // Update the Celsius TextBox
                celsiusTextBox.Text = celsiusValue.ToString("F2");
                // Unset the flag
                isUpdating = false;
            }
            else
            {
                // If input is not valid, clear the other box.
                celsiusTextBox.Text = string.Empty;
            }
        }
    }
}