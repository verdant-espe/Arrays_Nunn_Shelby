namespace Arrays_Nunn_Shelby
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Asks the user to input the number of elements in the array
            Console.WriteLine("Enter the number of elements in the array:");
            // User inputs a number that is then converted to an int
            int arraySize = Convert.ToInt32(Console.ReadLine());
            // Declares an int array
            int[] numbers = new int[arraySize];
            // Declares the sum as zero
            int sum = 0;

            // Loops the array to compare values
            for(int i = 0; i < numbers.Length; i++)
            {
                // Asks the user to enter a number
                Console.WriteLine("Enter element");
                // User inputs a number
                numbers[i] = Convert.ToInt32(Console.ReadLine());
                sum += numbers[i];
            }
            // Tells what the sum of the array is
            Console.WriteLine($"The sum of the array is {sum}");

            // Sorts the array
            Array.Sort(numbers);

            //Shows the user the arrays in ascending order
            Console.WriteLine("Sorted array in ascending order:");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
