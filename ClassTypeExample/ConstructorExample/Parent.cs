using System;
using System.Collections.Generic;
using System.Text;

namespace ConstructorExample
{
    internal class Parent
    {
        public Parent()
        {
            Console.WriteLine("Default Parent Constructor Executed!!!");
        }

        public Parent(int a, int b) : this() 
        {
            Console.WriteLine("Two Parameterized Parent Constructor Executed!!!");
            A = a;
            B = b;

        }

        public Parent(int c) : this()
        { 
        Console.WriteLine("One Parameterized  Parent Cosntructor Executed!!!");
            C = c;

        }
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }

    }
}
