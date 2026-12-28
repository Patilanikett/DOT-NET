using System;

class Program
{
    static void Main()
    {
        int m1, m2, m3, m4, m5, sum;

        Console.WriteLine("Enter 5 marks:");

        m1 = Convert.ToInt32(Console.ReadLine());
        m2 = Convert.ToInt32(Console.ReadLine());
        m3 = Convert.ToInt32(Console.ReadLine());
        m4 = Convert.ToInt32(Console.ReadLine());
        m5 = Convert.ToInt32(Console.ReadLine());

        sum = m1 + m2 + m3 + m4 + m5;

        Console.WriteLine("Total Marks = " + sum);
    }
}
