
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a Number: ");
        int n = Convert.ToInt32(Console.ReadLine());

        bool prime = true;

        if (n <= 1)
            prime = false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
            {
                prime = false;
                break;
            }
        }

        if (prime)
            Console.WriteLine("Prime Number");
        else
            Console.WriteLine("Not a Prime Number");
    }
}
