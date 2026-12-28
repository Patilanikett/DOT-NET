namespace CollectionExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Strongly Typed Collections!!!");
            List<string> names = new List<string>();
            names.Add("One");
            names.Add("Two");
            names.Add("Three");
            names.Add("Four");

            foreach (string name in names) 
            {
                Console.WriteLine(name);

            }
            Console.WriteLine();
            Stack<string> books = new Stack<string>();
            books.Push("C# V-1");
            books.Push("C# V-2");
            books.Push("C# V-3");
            Console.WriteLine(books.Peek());
            foreach (string book in books)
            {
                Console.WriteLine(book);
            }
            Console.WriteLine();
            Queue<int> tickets = new Queue<int>();
            tickets.Enqueue(1);
            tickets.Enqueue(2);
            tickets.Enqueue(3);
            tickets.Enqueue(4);
            Console.WriteLine(tickets.Peek());
            foreach (int ticket in tickets)
            {
                Console.WriteLine(ticket);

            }
            Dictionary<int, string> employees = new Dictionary<int, string>();
            employees.Add(1, "Shivam Pawar.");
            employees.Add(2, "Atharv Atole.");
            employees.Add(3, "Vishesh Gour.");
            foreach (var emp in employees)
            {
                Console.WriteLine($"Employee Id is {emp.Key} and name is {emp.Value}");
            }

        }
    }
}
