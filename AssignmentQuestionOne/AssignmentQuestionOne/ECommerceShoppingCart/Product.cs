
using System;
using System.Collections.Generic;
using System.Linq;

namespace ECommerceShoppingCart
{
    // Base class
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double Price { get; set; }
        public int AvailableQuantity { get; set; }

        // Virtual method for discount
        public virtual double CalculateDiscount()
        {
            return Price * 0.05;
        }
    }

    // Electronics class
    public class Electronics : Product
    {
        public override double CalculateDiscount()
        {
            return Price * 0.10;
        }
    }

    // Clothing class
    public class Clothing : Product
    {
        public override double CalculateDiscount()
        {
            return Price * 0.20;
        }
    }

    public class ProductManager
    {
        private List<Product> products = new List<Product>();

        private List<Product> cart = new List<Product>();

        // Event
        public event Action ProductAdded;

        // Add product
        public void AddProduct()
        {
            Console.Write("Enter Product ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            if (products.Any(p => p.ProductId == id))
            {
                Console.WriteLine("Product ID already exists!");
                return;
            }

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Category (Electronics/Clothing): ");
            string category = Console.ReadLine() ?? "";

            Console.Write("Enter Price: ");
            double price = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Available Quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            Product p;

            if (category.ToLower() == "electronics")
            {
                p = new Electronics();
            }
            else
            {
                p = new Clothing();
            }

            p.ProductId = id;
            p.ProductName = name;
            p.Category = category;
            p.Price = price;
            p.AvailableQuantity = quantity;

            products.Add(p);

            Console.WriteLine("Product added successfully!");
        }

        // Display products
        public void DisplayProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products available!");
                return;
            }

            foreach (Product p in products)
            {
                Console.WriteLine("\nProduct ID: " + p.ProductId);
                Console.WriteLine("Name: " + p.ProductName);
                Console.WriteLine("Category: " + p.Category);
                Console.WriteLine("Price: " + p.Price);
                Console.WriteLine("Quantity: " + p.AvailableQuantity);
            }
        }

        // Search product
        public void SearchProduct()
        {
            Console.Write("Enter Product ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Product p = products.FirstOrDefault(x => x.ProductId == id);

            if (p != null)
            {
                Console.WriteLine("Product Name: " + p.ProductName);
                Console.WriteLine("Price: " + p.Price);
            }
            else
            {
                Console.WriteLine("Product not found!");
            }
        }

        // Add to cart
        public void AddToCart()
        {
            Console.Write("Enter Product ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Product p = products.FirstOrDefault(x => x.ProductId == id);

            if (p == null)
            {
                Console.WriteLine("Product not found!");
                return;
            }

            Console.Write("Enter Quantity: ");
            int qty = Convert.ToInt32(Console.ReadLine());

            if (qty <= 0 || qty > p.AvailableQuantity)
            {
                Console.WriteLine("Invalid quantity or insufficient stock!");
                return;
            }

            Product cartProduct = cart.FirstOrDefault(x => x.ProductId == id);

            if (cartProduct != null)
            {
                // Increase existing cart quantity
                cartProduct.AvailableQuantity += qty;
            }
            else
            {
                // Create cart entry
                Product item;

                if (p is Electronics)
                    item = new Electronics();
                else
                    item = new Clothing();

                item.ProductId = p.ProductId;
                item.ProductName = p.ProductName;
                item.Category = p.Category;
                item.Price = p.Price;
                item.AvailableQuantity = qty;

                cart.Add(item);
            }

            p.AvailableQuantity -= qty;

            ProductAdded?.Invoke();

            Console.WriteLine("Product added successfully to cart!");
        }

        // Remove from cart
        public void RemoveFromCart()
        {
            Console.Write("Enter Product ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Product p = cart.FirstOrDefault(x => x.ProductId == id);

            if (p != null)
            {
                Product original = products.First(x => x.ProductId == id);

                original.AvailableQuantity += p.AvailableQuantity;

                cart.Remove(p);

                Console.WriteLine("Product removed from cart!");
            }
            else
            {
                Console.WriteLine("Product not found in cart!");
            }
        }

        // Update cart quantity
        public void UpdateCart()
        {
            Console.Write("Enter Product ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Product p = cart.FirstOrDefault(x => x.ProductId == id);

            if (p == null)
            {
                Console.WriteLine("Product not found in cart!");
                return;
            }

            Console.Write("Enter New Quantity: ");
            int qty = Convert.ToInt32(Console.ReadLine());

            Product original = products.First(x => x.ProductId == id);

            if (qty <= 0 || qty > p.AvailableQuantity + original.AvailableQuantity)
            {
                Console.WriteLine("Invalid quantity!");
                return;
            }

            original.AvailableQuantity += p.AvailableQuantity;
            original.AvailableQuantity -= qty;

            p.AvailableQuantity = qty;

            Console.WriteLine("Cart updated successfully!");
        }

        // Display cart
        public void DisplayCart()
        {
            foreach (Product p in cart)
            {
                Console.WriteLine(p.ProductName + " - Quantity: " + p.AvailableQuantity);
            }
        }

        // Generate bill
        public void GenerateBill()
        {
            double total = 0;
            double discount = 0;

            foreach (Product p in cart)
            {
                total += p.Price * p.AvailableQuantity;

                discount += p.CalculateDiscount() * p.AvailableQuantity;
            }

            Console.WriteLine("\nTotal Amount: " + total);
            Console.WriteLine("Total Discount: " + discount);
            Console.WriteLine("Final Amount: " + (total - discount));
        }

        // Access products and cart
        public List<Product> Products => products;
        public List<Product> Cart => cart;
    }
}
