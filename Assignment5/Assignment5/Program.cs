
using System;

class Program
{
    static void Main()
    {
        int a = 10, b = 20, temp;

        Console.WriteLine("Before Swapping:");
        Console.WriteLine("A = " + a);
        Console.WriteLine("B = " + b);

        temp = a;
        a = b;
        b = temp;

        Console.WriteLine("After Swapping:");
        Console.WriteLine("A = " + a);
        Console.WriteLine("B = " + b);
    }
}
