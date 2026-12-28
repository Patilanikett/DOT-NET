using System;
using System.Collections.Generic;
using System.Text;

namespace PolymorphismExample
{
    internal class ForeignSales : Sales
    {

        public new string AnotherMessage()

        {
            return "Another Message from foreign class!!!";
        }
        public override string Message()
        {
            return "Foreign Sales Class Message!!!";
        }
        public double SalesNetProfit(double cogs, double expense, double actualSales, int gstPercent, double exportCharges)
        {
            double gstAmount = actualSales * gstPercent / 100;
            return actualSales - (cogs + expense + gstAmount) + exportCharges;
        }

    }
}
