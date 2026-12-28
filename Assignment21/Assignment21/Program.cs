
using System;

class Program
{
    static void Main()
    {
        int shape, operation;
        double area = 0, perimeter = 0;

        Console.WriteLine("1. Square");
        Console.WriteLine("2. Circle");
        Console.WriteLine("3. Rectangle");

        Console.Write("Select Shape: ");
        shape = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("1. Area");
        Console.WriteLine("2. Perimeter");
        Console.WriteLine("3. Both");

        Console.Write("Select Operation: ");
        operation = Convert.ToInt32(Console.ReadLine());

        switch (shape)
        {
            case 1:
                Console.Write("Enter Side: ");
                double side = Convert.ToDouble(Console.ReadLine());

                area = side * side;
                perimeter = 4 * side;
                break;

            case 2:
                Console.Write("Enter Radius: ");
                double radius = Convert.ToDouble(Console.ReadLine());

                area = Math.PI * radius * radius;
                perimeter = 2 * Math.PI * radius;
                break;

            case 3:
                Console.Write("Enter Length: ");
                double length = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Breadth: ");
                double breadth = Convert.ToDouble(Console.ReadLine());

                area = length * breadth;
                perimeter = 2 * (length + breadth);
                break;

            default:
                Console.WriteLine("Invalid Shape");
                return;
        }

        switch (operation)
        {
            case 1:
                Console.WriteLine("Area = " + area);
                break;

            case 2:
                Console.WriteLine("Perimeter = " + perimeter);
                break;

            case 3:
                Console.WriteLine("Area = " + area);
                Console.WriteLine("Perimeter = " + perimeter);
                break;

            default:
                Console.WriteLine("Invalid Operation");
                break;
        }
    }
}
