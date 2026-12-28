
using System;

class Program
{
    static int Check(int n)
    {
        if (n > 0)
            return 1;
        else
            return 0;
    }

    static void Prime(int n)
    {
        if (Check(n) == 0)
        {
            Console.WriteLine("Please enter a positive number.");
            return;
        }

        bool prime = true;

        if (n == 1)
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
            Console.WriteLine(n + " is Prime");
        else
            Console.WriteLine(n + " is Not Prime");
    }

    static void Main()
    {
        int n;

        do
        {
            Console.Write("Enter a positive number: ");
            n = Convert.ToInt32(Console.ReadLine());

        } while (Check(n) == 0);

        Prime(n);
    }
}
