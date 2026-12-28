
using System;

class Program
{
    static void Main()
    {
        double a, b;
        int choice;

        Console.Write("Enter First Number: ");
        a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        b = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");

        Console.Write("Enter Choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.WriteLine("Addition = " + (a + b));
                break;

            case 2:
                Console.WriteLine("Subtraction = " + (a - b));
                break;

            case 3:
                Console.WriteLine("Multiplication = " + (a * b));
                break;

            case 4:
                if (b != 0)
                    Console.WriteLine("Division = " + (a / b));
                else
                    Console.WriteLine("Cannot divide by zero");
                break;

            default:
                Console.WriteLine("Invalid Choice");
                break;
        }
    }
}
