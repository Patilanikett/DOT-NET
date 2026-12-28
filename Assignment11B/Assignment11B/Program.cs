
using System;

class Program
{
    static void Main()
    {
        int a = 10, b = 20, c = 30;

        int max = (a > b)
                  ? (a > c ? a : c)
                  : (b > c ? b : c);

        Console.WriteLine("Maximum = " + max);
    }
}
