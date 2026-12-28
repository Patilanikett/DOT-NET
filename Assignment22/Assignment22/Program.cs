
using System;

class Program
{
    static DateTime getDate()
    {
        Console.Write("Enter Day: ");
        int day = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Month: ");
        int month = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Year: ");
        int year = Convert.ToInt32(Console.ReadLine());

        return new DateTime(year, month, day);
    }

    static void Main()
    {
        DateTime date = getDate();

        Console.WriteLine("Entered Date: " +
            date.ToString("dd/MM/yyyy"));
    }
}
