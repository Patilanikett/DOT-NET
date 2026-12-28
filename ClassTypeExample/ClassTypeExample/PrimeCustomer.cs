using System;
using System.Collections.Generic;
using System.Text;

namespace ClassTypeExample
{
    internal sealed class PrimeCustomer : Customer
    {
        public PrimeCustomer()
        {
            Console.WriteLine("PrimeCustomer class Constructor Called");
        }
        public double PrimeCharges { get; set; }
    }
}
