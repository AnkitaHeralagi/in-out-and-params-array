using System;
class UtilityDemo
{
    // IN parameter
    public static void ShowSquare(in int number)
    {
        int result = number * number;
        Console.WriteLine($"Square of {number} is {result}");
    }
    //OUT parameter
    public static void GetSumAndAverage(int a, int b, out int sum, out double avg)
    {
        sum = a + b;
        avg = sum / 2.0;
    }
    // PARAMS array
    public static int AddNumbers(params int[] values)
    {
        int total = 0;

        foreach (int v in values)
        {
            total += v;
        }
        return total;
    }
}
