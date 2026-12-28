
using System;

class Program
{
    static void Main()
    {
        double basic, sales, rate = 0, commission, net;

        Console.Write("Enter Basic Salary: ");
        basic = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Sales Amount: ");
        sales = Convert.ToDouble(Console.ReadLine());

        if (sales >= 5000 && sales <= 7500)
            rate = 3;
        else if (sales <= 10500 && sales > 7500)
            rate = 8;
        else if (sales <= 15000 && sales > 10500)
            rate = 11;
        else if (sales > 15000)
            rate = 15;

        commission = sales * rate / 100;
        net = basic + commission;

        Console.WriteLine("Commission = " + commission);
        Console.WriteLine("Net Salary = " + net);
    }
}
