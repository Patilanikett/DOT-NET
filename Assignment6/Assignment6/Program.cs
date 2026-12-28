
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a character: ");
        char ch = Convert.ToChar(Console.ReadLine());

        int ascii = (int)ch;

        Console.WriteLine("ASCII Value = " + ascii);
    }
}
