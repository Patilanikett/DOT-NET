
using System;

class Program
{
    static void Main()
    {
        double basic, hra, da, gross, pf, net;

        Console.Write("Enter Basic Salary: ");
        basic = Convert.ToDouble(Console.ReadLine());

        hra = basic * 0.20;
        da = basic * 0.40;
        gross = basic + hra + da;
        pf = gross * 0.10;
        net = gross - pf;

        Console.WriteLine("HRA = " + hra);
        Console.WriteLine("DA = " + da);
        Console.WriteLine("Gross Salary = " + gross);
        Console.WriteLine("PF = " + pf);
        Console.WriteLine("Net Salary = " + net);
    }
}
