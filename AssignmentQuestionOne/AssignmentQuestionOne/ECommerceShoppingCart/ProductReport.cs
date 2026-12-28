
using System;
using System.Collections.Generic;
using System.Linq;

namespace ECommerceShoppingCart
{
    public class ProductReport
    {
        // Products costing more than 1000
        public void ExpensiveProducts(List<Product> products)
        {
            var result = products.Where(p => p.Price > 1000);

            foreach (Product p in result)
            {
                Console.WriteLine(p.ProductName + " - " + p.Price);
            }
        }

        // Cheapest product
        public void CheapestProduct(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products available!");
                return;
            }

            var result = products.OrderBy(p => p.Price).First();

            Console.WriteLine("Cheapest Product: " + result.ProductName);
        }

        // Most expensive product
        public void CostliestProduct(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products available!");
                return;
            }

            var result = products.OrderByDescending(p => p.Price).First();

            Console.WriteLine("Most Expensive Product: " + result.ProductName);
        }

        // Group by category
        public void GroupByCategory(List<Product> products)
        {
            var result = products.GroupBy(p => p.Category);

            foreach (var group in result)
            {
                Console.WriteLine("\nCategory: " + group.Key);

                foreach (Product p in group)
                {
                    Console.WriteLine(p.ProductName);
                }
            }
        }

        // Sort products by price
        public void SortByPrice(List<Product> products)
        {
            var result = products.OrderBy(p => p.Price);

            foreach (Product p in result)
            {
                Console.WriteLine(p.ProductName + " - " + p.Price);
            }
        }

        // Products with stock below 5
        public void LowStockProducts(List<Product> products)
        {
            var result = products.Where(p => p.AvailableQuantity < 5);

            foreach (Product p in result)
            {
                Console.WriteLine(p.ProductName);
            }
        }

        // Total cart value
        public void TotalCartValue(List<Product> cart)
        {
            double total = cart.Sum(p => p.Price * p.AvailableQuantity);

            Console.WriteLine("Total Cart Value: " + total);
        }
    }
}
