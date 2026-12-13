using System;
using System.Collections.Generic;
using System.Linq;

namespace InventorySystemDemo
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class InvoiceService
    {
        private readonly List<Product> _products = new();

        public void AddProduct(Product product) => _products.Add(product);

        public void CreateInvoice(int customerId, List<(int productId, int qty)> items)
        {
            Console.WriteLine($"=== Invoice for Customer #{customerId} ===");
            decimal grandTotal = 0;

            foreach (var (productId, qty) in items)
            {
                var product = _products.FirstOrDefault(p => p.Id == productId);
                if (product == null)
                {
                    Console.WriteLine($"[Error] Product ID {productId} not found.");
                    continue;
                }

                if (product.Stock < qty)
                {
                    Console.WriteLine($"[Warning] Insufficient stock for {product.Name}. Available: {product.Stock}");
                    continue;
                }

                product.Stock -= qty;
                decimal lineTotal = product.Price * qty;
                grandTotal += lineTotal;

                Console.WriteLine($"- {product.Name} | Qty: {qty} | Unit: {product.Price:C} | Subtotal: {lineTotal:C} | Remaining Stock: {product.Stock}");
            }

            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Grand Total: {grandTotal:C}\n");
        }
    }

    class Program
    {
        static void Main()
        {
            var inventory = new InvoiceService();
            inventory.AddProduct(new Product { Id = 1, Name = "Mechanical Keyboard", Price = 1850m, Stock = 12 });
            inventory.AddProduct(new Product { Id = 2, Name = "USB-C Hub", Price = 750m, Stock = 5 });
            inventory.AddProduct(new Product { Id = 3, Name = "Monitor Arm", Price = 1400m, Stock = 2 });

            inventory.CreateInvoice(101, new List<(int, int)>
            {
                (1, 2),
                (2, 1),
                (3, 4)
            });
        }
    }
}