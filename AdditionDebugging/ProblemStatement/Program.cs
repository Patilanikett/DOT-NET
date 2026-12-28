namespace ProblemStatement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Object Initializer!!!");
            var Query1 = from customer in GetAllCustomers() orderby customer.City descending, customer.ContactName select customer;

            foreach (var customer in Query1)
            {
                Console.WriteLine($"Customer Id {customer.customerId}, Name is {customer.ContactName} lives in city{customer.City}!");
            }
            Console.WriteLine(".....");
            var Query2 = from customer in GetAllCustomers()
                         join order in GetAllOrders() on customer.CustomerId equals order.CustomerId
                         select new

                         {
                             CustomerId = customer.CustomerId,
                             CustomerName = customer.Contactname,
                             Qty = order.Quantity,
                             OrderNo = order.OrderId,
                             OrderDate = order.OrderDate,

                         };
        }
    }
}
