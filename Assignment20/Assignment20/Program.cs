
using System;

class Program
{
    static void Fibonacci(int n)
    {
        int a = 0, b = 1, c;

        for (int i = 1; i <= n; i++)
        {
            Console.Write(a + " ");

            c = a + b;
            a = b;
            b = c;
        }
    }

    static void Main()
    {
        Console.Write("Enter Number of Terms: ");
        int n = Convert.ToInt32(Console.ReadLine());

        Fibonacci(n);
    }
}
