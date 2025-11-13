namespace task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter age:");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age<13)
            {
                Console.WriteLine("Child");
            }
            else if (age>=13 && age<20)
            {
                Console.WriteLine("Teenager");
            }
            else
            {
                Console.WriteLine("Adult");
            }
        }
    }
}
