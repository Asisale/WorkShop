namespace task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a numnber:");
            string input = Console.ReadLine();

            bool isValid = int.TryParse(input, out int num);

            if (isValid)
            {
                Console.WriteLine($"You entered:{num}");
            }
            else
            {
                Console.WriteLine("Invalid number format");
            }
            Console.WriteLine("Finished");


            //password validataion//
            Console.WriteLine("Enter password:");
            string password = Console.ReadLine();

            if (password.Length < 6)
            {
                Console.WriteLine("Password must be at least 6 characters long.");
            }
            else
            {
                Console.WriteLine("Password is valid.");

            }
        }
    }
}

