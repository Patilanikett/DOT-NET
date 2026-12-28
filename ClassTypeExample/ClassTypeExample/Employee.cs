using System;
using System.Collections.Generic;
using System.Text;

namespace ClassTypeExample
{
    internal class Employee : Person
    {
        public int EmployeeId { get; set; }
        public override bool ChangeAddress(string oldAddress, string newAddress)
        {
            throw new NotImplementedException();
        }
    }
}
