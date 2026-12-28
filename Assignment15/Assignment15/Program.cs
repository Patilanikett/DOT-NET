
using System;

class Program
{
    static void Main()
    {
        for (int i = 0; i <= 255; i++)
        {
            Console.Write(i + " = " + (char)i + "\t");

            if ((i + 1) % 10 == 0)
            {
                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }
}
