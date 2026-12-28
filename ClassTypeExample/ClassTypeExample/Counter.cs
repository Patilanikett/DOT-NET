using System;
using System.Collections.Generic;
using System.Text;

namespace ClassTypeExample
{
    internal  static class Counter
    {
        public static int count { get; set; } = 1;
        public static int IncrementCounter() {
            return count++;
        }
    }
}
