
using System;

class Program
{
    static void Main()
    {
        int m1, m2, m3, m4, m5;
        double avg;

        Console.Write("Enter 5 marks: ");
        m1 = Convert.ToInt32(Console.ReadLine());
        m2 = Convert.ToInt32(Console.ReadLine());
        m3 = Convert.ToInt32(Console.ReadLine());
        m4 = Convert.ToInt32(Console.ReadLine());
        m5 = Convert.ToInt32(Console.ReadLine());

        avg = (m1 + m2 + m3 + m4 + m5) / 5.0;

        Console.WriteLine("Average = " + avg);
    }
}
