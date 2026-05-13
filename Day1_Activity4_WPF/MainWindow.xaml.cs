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

namespace Day1_Activity4_WPF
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

        /// <summary>
        /// A helper method to parse the text from the input boxes.
        /// This avoids repeating the same code in every button click event.
        /// </summary>
        /// <param name="num1">The first number, passed by reference.</param>
        /// <param name="num2">The second number, passed by reference.</param>
        /// <returns>True if both inputs are valid numbers, otherwise False.</returns>
        private bool ParseInputs(out double num1, out double num2)
        {
            // Set default values
            num1 = 0;
            num2 = 0;

            bool isNum1Valid = double.TryParse(number1TextBox.Text, out num1);
            bool isNum2Valid = double.TryParse(number2TextBox.Text, out num2);

            if (isNum1Valid && isNum2Valid)
            {
                return true; // Success!
            }
            else
            {
                resultTextBlock.Text = "Error: Invalid input.";
                return false; // Failure
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ParseInputs(out double num1, out double num2))
            {
                double result = num1 + num2;
                resultTextBlock.Text = result.ToString();
            }
        }

        private void SubtractButton_Click(object sender, RoutedEventArgs e)
        {
            if (ParseInputs(out double num1, out double num2))
            {
                double result = num1 - num2;
                resultTextBlock.Text = result.ToString();
            }
        }

        private void MultiplyButton_Click(object sender, RoutedEventArgs e)
        {
            if (ParseInputs(out double num1, out double num2))
            {
                double result = num1 * num2;
                resultTextBlock.Text = result.ToString();
            }
        }

        private void DivideButton_Click(object sender, RoutedEventArgs e)
        {
            if (ParseInputs(out double num1, out double num2))
            {
                // Add a specific check for division by zero
                if (num2 == 0)
                {
                    resultTextBlock.Text = "Cannot divide by zero.";
                    return; // Stop the method here
                }

                double result = num1 / num2;
                resultTextBlock.Text = result.ToString();
            }
        }
    }
}