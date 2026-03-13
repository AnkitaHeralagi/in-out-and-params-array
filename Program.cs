class Program
{
    static void Main()
    {
        float hra, tax;
        UtilityDemo.SalaryDetails("Ankita", 50000, out hra, out tax);
        Console.WriteLine("HRA: {0}", hra);
        Console.WriteLine("Tax: {0}", tax);
        Console.WriteLine();

        UtilityDemo.TryParseDemo("123");
        UtilityDemo.TryParseDemo("abc");
        Console.WriteLine();
        
        UtilityDemo.TotalMarks(80, 75, 90);
        UtilityDemo.TotalMarks(60, 70, 80, 90);
        UtilityDemo.TotalMarks(85, 95);

        Console.WriteLine("Name: {0}, Age: {1}", "Ankita", 21);
    }
}
