
using System;

namespace ECommerceShoppingCart
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductManager manager = new ProductManager();

            ProductReport report = new ProductReport();

            // Event subscription
            manager.ProductAdded += () =>
            {
                Console.WriteLine("Notification: Product added successfully to cart!");
            };

            int choice = 0;

            do
            {
                Console.WriteLine("\n===== E-COMMERCE SHOPPING CART =====");

                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Display Products");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Add Product To Cart");
                Console.WriteLine("5. Remove Product From Cart");
                Console.WriteLine("6. Update Cart Quantity");
                Console.WriteLine("7. Display Cart");
                Console.WriteLine("8. Generate Bill");

                Console.WriteLine("\n===== PRODUCT REPORTS =====");

                Console.WriteLine("9. Products Above 1000");
                Console.WriteLine("10. Cheapest Product");
                Console.WriteLine("11. Most Expensive Product");
                Console.WriteLine("12. Group By Category");
                Console.WriteLine("13. Sort By Price");
                Console.WriteLine("14. Low Stock Products");
                Console.WriteLine("15. Total Cart Value");

                Console.WriteLine("16. Exit");

                Console.Write("\nEnter your choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        manager.AddProduct();
                        break;

                    case 2:
                        manager.DisplayProducts();
                        break;

                    case 3:
                        manager.SearchProduct();
                        break;

                    case 4:
                        manager.AddToCart();
                        break;

                    case 5:
                        manager.RemoveFromCart();
                        break;

                    case 6:
                        manager.UpdateCart();
                        break;

                    case 7:
                        manager.DisplayCart();
                        break;

                    case 8:
                        manager.GenerateBill();
                        break;

                    case 9:
                        report.ExpensiveProducts(manager.Products);
                        break;

                    case 10:
                        report.CheapestProduct(manager.Products);
                        break;

                    case 11:
                        report.CostliestProduct(manager.Products);
                        break;

                    case 12:
                        report.GroupByCategory(manager.Products);
                        break;

                    case 13:
                        report.SortByPrice(manager.Products);
                        break;

                    case 14:
                        report.LowStockProducts(manager.Products);
                        break;

                    case 15:
                        report.TotalCartValue(manager.Cart);
                        break;

                    case 16:
                        Console.WriteLine("Thank you!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 16);
        }
    }
}
