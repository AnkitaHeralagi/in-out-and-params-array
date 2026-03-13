using System;
class UtilityDemo
{
    public static void SalaryDetails(in string name, float salary, out float hra, out float tax)
    {
        hra = salary * 0.10f;
        tax = salary * 0.05f;
        Console.WriteLine("Employee Name: " + name);
    }
    public static void TryParseDemo(string input)
    {
        int number;
        if (int.TryParse(input, out number))
        {
            Console.WriteLine("Conversion successful: " + number);
        }
        else
        {
            Console.WriteLine("Invalid number");
        }
    }
    public static void TotalMarks(params int[] marks)
    {
        int total = 0;
        foreach (int m in marks)
        {
            total += m;
        }
        Console.WriteLine("Total Marks = " + total);
    }
}
