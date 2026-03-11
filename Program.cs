using System;
class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        string input = Console.ReadLine()!;
        // TryParse()
        if (int.TryParse(input, out int number))
        {
            Console.WriteLine("Valid integer entered.");

            // IN parameter 
            UtilityDemo.ShowSquare(number);

            // OUT parameter 
            UtilityDemo.GetSumAndAverage(20, 30, out int sum, out double average);
            Console.WriteLine($"Sum: {sum}, Average: {average}");

            // PARAMS array 
            int total = UtilityDemo.AddNumbers(10, 20, 30, 40);
            Console.WriteLine($"Total using params array: {total}");

            // WriteLine() also uses params array
            Console.WriteLine("Console.WriteLine example: {0} {1} {2}", "Hello", "C#", "World");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }
}