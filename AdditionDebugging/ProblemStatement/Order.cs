using System;
using System.Collections.Generic;
using System.Text;

namespace ProblemStatement
{
    internal class Order
    {
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }

    }
}
