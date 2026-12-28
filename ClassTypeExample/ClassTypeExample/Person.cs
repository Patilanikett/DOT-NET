using System;
using System.Collections.Generic;
using System.Text;

namespace ClassTypeExample
{
    internal  abstract class Person
    {
        protected Person()
        {

            Console.WriteLine("Person class Constructor Called");
        }
        protected int SocialId { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public abstract bool ChangeAddress(string oldAddress, string newAddress);
    }
}
