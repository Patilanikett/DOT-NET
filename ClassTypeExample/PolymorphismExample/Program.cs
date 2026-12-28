namespace PolymorphismExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!!!");

            ForeignSales  sales = new ForeignSales();

            Console.WriteLine($"Sales Net Profit  without GST in INR{sales.SalesNetProfit(12000,13000,150000)}/-");
            Console.WriteLine($"Sales Net Profit with 18% GST is INR{sales.SalesNetProfit(12000,13000,150000,18)}/-");
            Console.WriteLine($"Sales Net Profit with 18% GST and Export Charges is INR{sales.SalesNetProfit(12000,13000,150000,18,2000)}/-");


            Sales s1 = new Sales();
            Console.WriteLine(s1.Message());
            Console.WriteLine(s1.AnotherMessage());
            ForeignSales s2 = new ForeignSales();
            Console.WriteLine(s2.Message());
            Console.WriteLine(s2.AnotherMessage());
            Sales s3 = new ForeignSales();
            Console.WriteLine(s3.Message());
            Console.WriteLine(s3.AnotherMessage());


        }
    }
}
