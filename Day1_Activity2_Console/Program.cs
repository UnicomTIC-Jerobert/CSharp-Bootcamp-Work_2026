namespace Day1_Activity2_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter your First Name : ");
            String firstName=Console.ReadLine();

            Console.WriteLine("Please Enter your Last Name : ");
            String lastName = Console.ReadLine();

            Console.WriteLine("Please Enter your Favourite Color : ");
            String favouriteColor = Console.ReadLine();

            Console.WriteLine("User Bio 1: "+ firstName +" "+ lastName + ", my favourite color is " +favouriteColor);

            Console.WriteLine($"User Bio 2: {firstName} {lastName}'s favorite color is {favouriteColor}.");
        }
    }
}
