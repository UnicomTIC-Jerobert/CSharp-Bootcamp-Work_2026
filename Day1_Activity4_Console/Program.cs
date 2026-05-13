namespace Day1_Activity4_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Simple Console Calculator ---");

            // --- Get First Number ---
            Console.Write("Enter the first number: ");
            string input1 = Console.ReadLine();
            int number1 = int.Parse(input1); // Convert string to integer

            // --- Get Second Number ---
            Console.Write("Enter the second number: ");
            string input2 = Console.ReadLine();
            int number2 = int.Parse(input2); // Convert string to integer

            // --- Perform Calculations ---
            int sum = number1 + number2;
            int difference = number1 - number2;
            int product = number1 * number2;

            // For the quotient, we must cast one of the numbers to a double
            // to ensure the result is a decimal, not an integer.
            // For example, 5 / 2 would be 2 with integer division, but 2.5 with double division.
            double quotient = (double)number1 / number2;

            // --- Display Results ---
            Console.WriteLine("\n--- Results ---");
            Console.WriteLine($"{number1} + {number2} = {sum}");
            Console.WriteLine($"{number1} - {number2} = {difference}");
            Console.WriteLine($"{number1} * {number2} = {product}");
            Console.WriteLine($"{number1} / {number2} = {quotient}");

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}
