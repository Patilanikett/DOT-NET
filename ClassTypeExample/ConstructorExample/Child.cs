using System;
using System.Collections.Generic;
using System.Text;

namespace ConstructorExample
{
    internal class Child : Parent
    {
        static Child()
        {
            Console.WriteLine("Static Child Constructor Executed!!!");
        }
        public Child()
        {
            Console.WriteLine("Default Child Constructor Executed!!!");
        }

        public Child(int a, int b) : base(a, b)
        {
            Console.WriteLine("Two Parameterized Child Constructor Executed!!!");

            A = a;
            B = b;
        }
        public Child(Child child)

        {
            Console.WriteLine("Copy Constructor od Child  Executed!!!");
            A = child.A;
            B = child.B;
        }



    }
}



