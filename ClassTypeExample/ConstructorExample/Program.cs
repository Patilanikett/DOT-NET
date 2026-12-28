namespace ConstructorExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Constructor Called");
            Child child = new Child(10,20);
            Child child1 = new Child(10,20);
            Child child2 = new Child(10,20);

            Child grandChild = child;
            grandChild.A = 100;
            Console.WriteLine(child.A);
            Console.WriteLine(grandChild.A);




        }
    }
}
