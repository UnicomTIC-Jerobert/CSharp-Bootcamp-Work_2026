namespace Day1_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Shape Area Calculator ---");

            // --- Part 1: Rectangle Area ---
            Console.WriteLine("\n[1] Calculate the area of a Rectangle");
            Console.Write("Enter the width: ");
            // We use double to allow for fractional values like 10.5
            double width = double.Parse(Console.ReadLine());

            Console.Write("Enter the height: ");
            double height = double.Parse(Console.ReadLine());

            // Calculate the area
            double rectangleArea = width * height;

            // Display the result
            Console.WriteLine($"The area of a rectangle with width {width} and height {height} is {rectangleArea}.");

            // --- Part 2: Circle Area ---
            Console.WriteLine("\n------------------------------------");
            Console.WriteLine("\n[2] Calculate the area of a Circle");
            Console.Write("Enter the radius: ");
            double radius = double.Parse(Console.ReadLine());

            // Calculate the area using the Math.PI constant
            // Math.PI is a built-in, high-precision value for PI.
            double circleArea = Math.PI * radius * radius;
            // You could also use: double circleArea = Math.PI * Math.Pow(radius, 2);

            // Display the result, formatted to 2 decimal places for readability
            Console.WriteLine($"The area of a circle with radius {radius} is {circleArea:F2}.");

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}
