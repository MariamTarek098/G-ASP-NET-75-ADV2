using static System.Net.Mime.MediaTypeNames;

namespace Assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
                List<Product> catalog = new()
              {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9,Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
               };

            // Task 1: Search Products

            List<Product> electronics = Search.SearchProducts(catalog,product => product.Category == "Electronics");
            List<Product> Under50 = Search.SearchProducts(catalog, product => product.Price < 50);
            List<Product> inStock = Search.SearchProducts(catalog, product => product.Stock > 0);
            List<Product> clothingUnder100 = Search.SearchProducts(catalog, product => product.Price < 100 && product.Category == "Clothing");

            // Print Electronics products
            Console.WriteLine("--- Electronics ---");

            foreach (Product test in electronics)
            {
                Console.WriteLine($"{test.Name} - ${test.Price} (Stock:{test.Stock})");

            }

            // Print products under $50
            Console.WriteLine();
            Console.WriteLine("--- Under $50 ---");

            foreach (Product test in Under50)
            {
                Console.WriteLine($"{test.Name} - ${test.Price} (Stock:{test.Stock})");

            }


            // Print products that are in stock
            Console.WriteLine();
            Console.WriteLine("--- In Stock ---");

            foreach (Product test in inStock)
            {
                Console.WriteLine($"{test.Name} - ${test.Price} (Stock:{test.Stock})");

            }

            // Print Clothing products under $100
            Console.WriteLine();
            Console.WriteLine("--- Under $100 ---");

            foreach (Product test in clothingUnder100)
            {
                Console.WriteLine($"{test.Name} - ${test.Price} (Stock:{test.Stock})");

            }

            // Task 3.1: Print Reports
            // Short Report
            Console.WriteLine();
            Console.WriteLine("--- Short Report---");

            Report.PrintReport(catalog, product => Console.WriteLine($"{product.Name} - ${product.Price}"));

            // Detailed Report
            Console.WriteLine();
            Console.WriteLine("--- Detailed Report---");
            Report.PrintReport(catalog, product => Console.WriteLine($"[{product.Category}] {product.Name} | Price: ${product.Price} | Stock:{product.Stock} "));

            // Task 3.2: Transform Products

            List<string> summaries = Report.TransformProducts(catalog, product => $"{product.Name} (${product.Price})");

            Console.WriteLine();
            Console.WriteLine("--- Summary List ---");

            foreach (string test in summaries)
            {
                Console.WriteLine(test);

            }


            List<string> labels = Report.TransformProducts(catalog,product => $"{product.Name}: {(product.Price > 100 ? "Expensive!" : "Affordable")}");

            Console.WriteLine();
            Console.WriteLine("--- Price Labels ---");

            foreach (string test in labels)
            {
                Console.WriteLine(test);

            }


            // Task 3.3: Filter Products

            List<Product> lowStock = Report.FilterProducts( catalog,product => product.Stock < 20);

            Console.WriteLine();
            Console.WriteLine("--- Low-Stock Alert ---");

            foreach (Product test in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {test.Name}: only {test.Stock} left!");

            }



        }

    }
}
