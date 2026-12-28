
using System;

class Program
{
    static void Main()
    {
        int a, b, c;

        Console.Write("Enter three numbers: ");
        a = Convert.ToInt32(Console.ReadLine());
        b = Convert.ToInt32(Console.ReadLine());
        c = Convert.ToInt32(Console.ReadLine());

        if (a >= b && a >= c)
            Console.WriteLine("Maximum = " + a);
        else if (b >= a && b >= c)
            Console.WriteLine("Maximum = " + b);
        else
            Console.WriteLine("Maximum = " + c);
    }
}
