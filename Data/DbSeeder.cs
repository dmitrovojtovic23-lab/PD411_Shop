using System;
using System.Collections.Generic;
using System.Linq;
using PD411_Shop.Models;

namespace PD411_Shop.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Categories.Any())
                return;

            var categoryNames = new List<string>
            {
                "Processors",
                "Graphics Cards",
                "Motherboards",
                "Memory (RAM)",
                "Storage",
                "Power Supplies",
                "Cases",
                "Cooling",
                "Monitors",
                "Peripherals"
            };

            var categories = new List<CategoryModel>();

            for (int c = 0; c < categoryNames.Count; c++)
            {
                var cat = new CategoryModel
                {
                    Name = categoryNames[c]
                };

                var products = new List<ProductModel>();
                for (int i = 1; i <= 20; i++)
                {
                    var priceBase = 30.0 + c * 15 + i * 2;
                    products.Add(new ProductModel
                    {
                        Name = $"{cat.Name} Model {i:D2}",
                        Description = $"{cat.Name} high-quality component model {i}.",
                        Price = Math.Round(priceBase, 2),
                        Amount = 5 + (i % 10),
                        Color = (i % 3 == 0) ? "Black" : "Gray",
                        Image = null,
                        CreatedDate = DateTime.UtcNow
                    });
                }

                cat.Products = products;
                categories.Add(cat);
            }

            context.Categories.AddRange(categories);
            context.SaveChanges();
        }
    }
}
