namespace Day1_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a temperature in Celsius : ");
            String tempratureStr = Console.ReadLine();
            double celcius=double.Parse(tempratureStr);
            double fareintheit = (celcius * 9 / 5) + 32;
            Console.WriteLine($"{celcius}°C   is equal to {fareintheit}°F");
        }
    }
}
