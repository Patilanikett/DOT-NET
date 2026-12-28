
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter Date (dd/MM/yy): ");
        DateTime date = DateTime.ParseExact(
            Console.ReadLine(),
            "dd/MM/yy",
            System.Globalization.CultureInfo.InvariantCulture
        );

        int days = DateTime.DaysInMonth(date.Year, date.Month);

        Console.WriteLine("Month = " + date.ToString("MMMM"));
        Console.WriteLine("Total Days = " + days);
    }
}
