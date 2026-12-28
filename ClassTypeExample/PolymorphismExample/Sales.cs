using System;
using System.Collections.Generic;
using System.Text;

namespace PolymorphismExample
{
    internal class Sales
    {
        public string AnotherMessage()
        {
            return "Another message from base class Sales!!!";
        }
        public virtual string Message()
        { 
        return "Message from Base class Sales";
            
        }

        public double SalesNetProfit(double cogs, double expense, double actualSales)
        {

            return actualSales - (cogs + expense);
        }
        public double SalesNetProfit(double cogs, double expense, double actualSales, int gstPercent)
            
        {
            double gstAmount = actualSales + gstPercent / 100;
            return actualSales - (cogs + expense + gstAmount);

        }
    }
}
