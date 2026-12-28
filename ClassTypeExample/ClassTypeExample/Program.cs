namespace ClassTypeExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ClassTypeExample!");
            PrimeCustomer customer = new PrimeCustomer();
            customer.ContactName = "Shivam C.";
            Employee employee = new Employee();
            employee.EmployeeId = 73482;
            employee.ContactName = "Omkar Mhaske-Patil";
            Order order = new Order();
            order.CustomerId = customer.CustomerId;
            order.EmployeeId = employee.EmployeeId;
            order.OrderId = 1234;
            order.OrderDate = DateTime.Now;
            order.Quantity = 10;

            var CustomerOrderInvoice = new { CustomerName = customer.ContactName, ProcessedBy = employee.ContactName, OrderDate = order.OrderDate };
            Console.WriteLine($"Customer {CustomerOrderInvoice.CustomerName} has placed order on {CustomerOrderInvoice.OrderDate} which has been processed by {CustomerOrderInvoice.ProcessedBy}!");
            Math math = new Math();
            Console.WriteLine(Counter.IncrementCounter());
            Console.WriteLine(Counter.IncrementCounter());
            Console.WriteLine(Counter.IncrementCounter());

        }
        }
    }

