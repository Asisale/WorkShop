namespace task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int number = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for  (int  i=1 ; i <= number; i++)
            {
                sum += i;
            }

            Console.WriteLine("The sum of numbers from 1 to " + number + " is: " + sum);

            // Usin while loop  1to 20//
            int num = 1;
            Console.WriteLine("\n Using While Loop from 1 to 20:");

            while (num <= 20)
            {
                if (num == 15) 
                    break;

                if (num %4 == 0)
                {
                    num++;
                    continue;
                }
                Console.WriteLine(num);
                num++;
            }
            // sum of all elemenst in an array using foreach loop //

            Console.WriteLine("\n Sum of all elements in an array using foreach loop:");
            int size = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[size];

            Console.WriteLine("Enter " + size + " elements:");
            for (int i = 0; i < size; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            int total = 0;
            foreach (int element in arr)
            {
                total += element;
            }
            Console.WriteLine("The sum of all elements in the array is: " + total);
        }
    }
}
