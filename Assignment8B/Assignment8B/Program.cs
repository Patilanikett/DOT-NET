
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter Year: ");
        int year = Convert.ToInt32(Console.ReadLine());

        string result = ((year % 4 == 0 && year % 100 != 0) ||
                         (year % 400 == 0))
                         ? "Leap Year" : "Not a Leap Year";

        Console.WriteLine(result);
    }
}
