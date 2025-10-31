using ProductInventorySystem_Project4;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductInventorySystem_Project4
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Seed Product Data
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 95000, Quantity = 4 },
                new Product { Id = 2, Name = "Smartphone", Category = "Electronics", Price = 55000, Quantity = 8 },
                new Product { Id = 3, Name = "Jeans", Category = "Clothing", Price = 2500, Quantity = 3 },
                new Product { Id = 4, Name = "T-Shirt", Category = "Clothing", Price = 1200, Quantity = 10 },
                new Product { Id = 5, Name = "Bread", Category = "Groceries", Price = 50, Quantity = 20 },
                new Product { Id = 6, Name = "Milk", Category = "Groceries", Price = 40, Quantity = 2 },
                new Product { Id = 7, Name = "Refrigerator", Category = "Electronics", Price = 45000, Quantity = 1 },
                new Product { Id = 8, Name = "Shoes", Category = "Clothing", Price = 4000, Quantity = 6 },
                new Product { Id = 9, Name = "Rice", Category = "Groceries", Price = 2000, Quantity = 15 },
                new Product { Id = 10, Name = "TV", Category = "Electronics", Price = 70000, Quantity = 5 }
            };

            // Step 2: Filter – Products with Quantity < 5
            var lowStock = products.Where(p => p.Quantity < 5);
            Console.WriteLine("=== Products with Quantity < 5 ===");
            foreach (var p in lowStock)
                Console.WriteLine($"{p.Name,-15} | Qty: {p.Quantity,3} | Category: {p.Category}");

            Console.WriteLine();

            // Step 3: Order – Sort by Category, then Price (ascending)
            var orderedProducts = products
                .OrderBy(p => p.Category)
                .ThenBy(p => p.Price);

            Console.WriteLine("=== Products Sorted by Category then Price ===");
            foreach (var p in orderedProducts)
                Console.WriteLine($"{p.Category,-12} | {p.Name,-15} | Price: {p.Price,8:C} | Qty: {p.Quantity}");

            Console.WriteLine();

            // Step 4: Group – Total Stock Value (Price * Quantity) per Category
            var stockValueByCategory = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalStockValue = g.Sum(p => p.Price * p.Quantity)
                });

            Console.WriteLine("=== Total Stock Value by Category ===");
            foreach (var g in stockValueByCategory)
                Console.WriteLine($"{g.Category,-12} | Total Stock Value: {g.TotalStockValue,10:C}");

            Console.WriteLine();

            // Step 5: Aggregate – Most Expensive & Cheapest per Category
            var priceExtremes = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    MostExpensive = g.OrderByDescending(p => p.Price).First(),
                    Cheapest = g.OrderBy(p => p.Price).First()
                });

            Console.WriteLine("=== Price Extremes by Category ===");
            foreach (var item in priceExtremes)
            {
                Console.WriteLine($"{item.Category}:");
                Console.WriteLine($"  Most Expensive: {item.MostExpensive.Name} ({item.MostExpensive.Price:C})");
                Console.WriteLine($"  Cheapest: {item.Cheapest.Name} ({item.Cheapest.Price:C})");
            }
            Console.WriteLine();

            // Step 6: Join – Apply Discounts by Category
            var discounts = new List<(string Category, decimal DiscountPercent)>
            {
                ("Electronics", 10m),
                ("Groceries", 5m),
                ("Clothing", 15m)
            };

            var discountedProducts = from p in products
                                     join d in discounts on p.Category equals d.Category
                                     select new
                                     {
                                         p.Name,
                                         p.Category,
                                         OriginalPrice = p.Price,
                                         DiscountPercent = d.DiscountPercent,
                                         DiscountedPrice = p.Price - (p.Price * d.DiscountPercent / 100)
                                     };

            Console.WriteLine("=== Discounted Prices by Category ===");
            foreach (var dp in discountedProducts)
                Console.WriteLine($"{dp.Category,-12} | {dp.Name,-15} | Original: {dp.OriginalPrice,8:C} | Discount: {dp.DiscountPercent,4}% | After Discount: {dp.DiscountedPrice,8:C}");

            Console.WriteLine();

            // Step 7: Add Customers
            List<Customer> customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Alice Johnson", Email = "alice@example.com" },
                new Customer { Id = 2, Name = "Bob Smith", Email = "bob@example.com" },
                new Customer { Id = 3, Name = "Catherine Green", Email = "catherine@example.com" },
                new Customer { Id = 4, Name = "David Brown", Email = "david@example.com" },
                new Customer { Id = 5, Name = "Emily White", Email = "emily@example.com" }
            };

            Console.WriteLine("=== Customer List ===");
            foreach (var c in customers)
                Console.WriteLine($"{c.Id,2}. {c.Name,-20} | {c.Email}");

            Console.WriteLine("\n=== End of Report ===");
        }
    }
}
