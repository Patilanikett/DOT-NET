
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a Number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        int result = Math.Abs(num);

        Console.WriteLine("Absolute Value = " + result);
    }
}
