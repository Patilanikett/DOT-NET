using System;
using System.Collections.Generic;
using System.Text;

namespace ClassTypeExample
{
    internal class Customer : Person
    {
        public Customer()
        {
            Console.WriteLine("Customer class Constructor Called");
        }
        public int CustomerId { get; set; }
        public override bool ChangeAddress(string oldAddress, string newAddress)
        {
            throw new NotImplementedException();
        }
        
    }
}
